using ClosedXML.Excel;
using Kawai.Api.Services;
using Kawai.Data.Repositories;
using Kawai.Domain.DTOs.Log;
using Kawai.Domain.Interfaces;
using Kawai.Domain.Models;
using Kawai.Domain.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kawai.Api.Controllers;

[Authorize]
[Route("api/inventory-report")]
[ApiController]
public class InventoryReportController : HahaController
{
    private readonly IInventoryReportRepository _InventoryReportRepository;
    private readonly DataLogger _logger;

    public InventoryReportController(IInventoryReportRepository InventoryReportRepository, DataLogger logger)
    {
        _InventoryReportRepository = InventoryReportRepository;
        _logger = logger;
    }

    [HttpPost("list")]
    public async Task<IActionResult> List([FromBody] RequestParameter parameter)
    {
        var results = await _InventoryReportRepository.GetAll(parameter);
        return DataTableResult(parameter, results);
    }

    [HttpPost("list-scan")]
    public async Task<IActionResult> ListScan([FromBody] RequestParameter parameter)
    {
        var results = await _InventoryReportRepository.GetListScan(parameter);
        return DataTableResult(parameter, results);
    }


    [HttpPost("export/excel")]
    public async Task<IActionResult> ExportExcel([FromBody] RequestParameter parameter)
    {
        var results = await _InventoryReportRepository.GetAll(parameter);
        if (results == null || !results.Any()) return NoContent();


        var resultheader = results.FirstOrDefault();

        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Data");

        int rowIdx = 1;

        
        // =========================
        // REPORT HEADER
        // =========================

        ws.Cell(rowIdx, 1).Value = "INVENTORY REPORT";
        ws.Range(rowIdx, 1, rowIdx, 14).Merge();
        ws.Cell(rowIdx, 1).Style.Font.Bold = true;
        ws.Cell(rowIdx, 1).Style.Font.FontSize = 16;
        ws.Cell(rowIdx, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        ws.Cell(rowIdx, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        ws.Row(rowIdx).Height = 30;

        ws.Range(rowIdx, 1, rowIdx, 14).Style.Fill.BackgroundColor = XLColor.NoColor;
        ws.Range(rowIdx, 1, rowIdx, 14).Style.Font.FontColor = XLColor.Black;

        rowIdx++;

        ws.Cell(rowIdx, 1).Value = "Period";
        ws.Cell(rowIdx, 2).Value = resultheader.Period ;
        ws.Cell(rowIdx, 1).Style.Font.Bold = true;
 
        rowIdx++;

        ws.Cell(rowIdx, 1).Value = "Warehouse";
        ws.Cell(rowIdx, 2).Value = resultheader.WarehouseCode + " - " +  resultheader.Warehouse;
        ws.Cell(rowIdx, 1).Style.Font.Bold = true;
        rowIdx++;

        List<string> headers = ["Warehouse", "Product Code", "Product Name",
                "Pre Month", "Receipt", "Supply", "Loss / Reject","Current Stock","Current Stock (Include Allocation)","Allocation","Inventory" ,"Qty Before Palletizer ","Remarks","User"];
        ExcelHelper.SetHeader(ws, rowIdx, headers);

        foreach (var result in results)
        {
            rowIdx++;
            var row = ws.Row(rowIdx);
            int colIdx = 1;

            ExcelHelper.SetCell(row, colIdx, result.Warehouse);
            colIdx++;
            ExcelHelper.SetCell(row, colIdx, result.ProductCode);
            colIdx++;
            ExcelHelper.SetCell(row, colIdx, result.ProductName);
            colIdx++;
            //ExcelHelper.SetCell(row, colIdx, result.LotNo); //14-07-2026 request summary data tanpa area & lotno
            //colIdx++;
            ExcelHelper.SetCell(row, colIdx, result.PreMonth);
            colIdx++;
            ExcelHelper.SetCell(row, colIdx, result.Receipt);
            colIdx++;
            ExcelHelper.SetCell(row, colIdx, result.Supply);
            colIdx++;
            ExcelHelper.SetCell(row, colIdx, result.LossReject);
            colIdx++;
            ExcelHelper.SetCell(row, colIdx, result.Current);
            colIdx++;
            ExcelHelper.SetCell(row, colIdx, result.AllocationFull);
            colIdx++;
            ExcelHelper.SetCell(row, colIdx, result.Allocation);
            colIdx++;
            ExcelHelper.SetCell(row, colIdx, result.Inventory);
            colIdx++;
            ExcelHelper.SetCell(row, colIdx, result.QtyPalletizer);
            colIdx++;
            ExcelHelper.SetCell(row, colIdx, result.Remarks);
            colIdx++;
            //ExcelHelper.SetCell(row, colIdx, result.LastUpdate.HasValue ? result.LastUpdate.Value.ToString("dd MMM yyyy HH:mm") : "");
            //colIdx++;
            ExcelHelper.SetCell(row, colIdx, result.LastUser);
        }

        ExcelHelper.AutofitColumns(ws, 1, headers.Count);

        var range = ws.Range(4, 1, rowIdx, headers.Count);
        ExcelHelper.SetBorders(range);

        using var ms = new MemoryStream();
        workbook.SaveAs(ms);
        var fileBytes = ms.ToArray();
        var base64File = Convert.ToBase64String(fileBytes);

        return Success(base64File);
    }
}
