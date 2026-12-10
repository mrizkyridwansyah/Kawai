using ClosedXML.Excel;
using Kawai.Api.Services;
using Kawai.Data;
using Kawai.Domain;
using Kawai.Domain.DTOs.Log;
using Kawai.Domain.Interfaces;
using Kawai.Domain.Models;
using Kawai.Domain.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Kawai.Api.Controllers;

[Authorize]
[Route("api/consumpunschedule")]
[ApiController]
public class ConsumpUnscheduleController : HahaController
{

    private readonly IConsumpUnscheduleRepository _consumpunscheduleRepository;
    private readonly DataLogger _logger;

    public ConsumpUnscheduleController(IConsumpUnscheduleRepository consumpunscheduleRepository, DataLogger logger)
    {
        _consumpunscheduleRepository = consumpunscheduleRepository;

        _logger = logger;
    }

    [HttpPost("list")]
    public async Task<IActionResult> List([FromBody] RequestParameter parameter)
    {
        var results = await _consumpunscheduleRepository.GetAll(parameter);
        return DataTableResult(parameter, results);
    }


    [HttpGet("detail")]
    public async Task<IActionResult> Get(string id)
    {
        var result = await _consumpunscheduleRepository.GetData(id);
        return Success(result);
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] ConsumpUnschedule model)
    {
        await _consumpunscheduleRepository.Create(model, Auth.User.UserID);

        var after = await _consumpunscheduleRepository.Capture(model.ConsumptionID.ToString());
        await _logger.SaveDataLog(new DataLogDto
        {
            DocumentType = "Consump Unschedule by Date",
            EntityId = model.BarcodeNo,
            ReferenceId = model.BarcodeNo,
            Before = null,
            After = after,
            Action = DataLogAction.Create
        });
        return Success(after);
    }

    [HttpPatch("update")]
    public async Task<IActionResult> Update([FromBody] ConsumpUnschedule model)
    {
        var before = await _consumpunscheduleRepository.Capture(model.ConsumptionID.ToString());
        await _consumpunscheduleRepository.Update(model, Auth.User.UserID);
        var after = await _consumpunscheduleRepository.Capture(model.ConsumptionID.ToString());

        await _logger.SaveDataLog(new DataLogDto
        {
            DocumentType = "Consump Unschedule by Date",
            EntityId = model.BarcodeNo,
            ReferenceId = model.BarcodeNo,
            Action = DataLogAction.Update,
            Before = before,
            After = after
        });
        return Success(after);
    }

    [HttpDelete("remove")]
    public async Task<IActionResult> Remove(string id)
    {
        var before = await _consumpunscheduleRepository.Capture(id);
        await _consumpunscheduleRepository.Remove(id, Auth.User.UserID);
        await _logger.SaveDataLog(new DataLogDto
        {
            DocumentType = "Consump Unschedule by Date",
            EntityId = id,
            ReferenceId = id,
            Action = DataLogAction.Delete,
            Before = before
        });

        return Success(before);
    }

    [HttpPost("export/excel")]
    public async Task<IActionResult> ExportExcel([FromBody] RequestParameter parameter)
    {
        var results = await _consumpunscheduleRepository.GetAll(parameter);
        if (results == null || !results.Any()) return NoContent();

        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Data");

        int rowIdx = 1;

        List<string> headers = ["Warehouse Code", "Warehouse Name", "Adm Group", "Adm Group Name", "Stock Cls", "NG Cls", "Use End Date", "Last Update", "Last User"];
        ExcelHelper.SetHeader(ws, rowIdx, headers);

        foreach (var result in results)
        {
            rowIdx++;
            var row = ws.Row(rowIdx);
            int colIdx = 1;

            ExcelHelper.SetCell(row, colIdx, result.WarehouseCode);
            colIdx++;
            ExcelHelper.SetCell(row, colIdx, result.WarehouseName);
            
             
        }

        ExcelHelper.AutofitColumns(ws, 1, headers.Count);

        var range = ws.Range(1, 1, rowIdx, headers.Count);
        ExcelHelper.SetBorders(range);

        using var ms = new MemoryStream();
        workbook.SaveAs(ms);
        var fileBytes = ms.ToArray();
        var base64File = Convert.ToBase64String(fileBytes);

        return Success(base64File);
    }

}
