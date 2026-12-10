using Kawai.Domain.Shared;

namespace Kawai.Domain.DTOs;

public class ConsumpUnschedule2Dto: DataTableDto
{
    public long? ConsumptionID { get; set; }
    public string ConsumpUser { get; set; }
    public DateTime? ConsumpDate { get; set; }
    public string WarehouseName { get; set; }
    public string WarehouseCode { get; set; }
    public string Remarks { get; set; }
    public string BarcodeNo { get; set; }
    public string ItemCode { get; set; }
    public string ItemName { get; set; }
    public decimal? QtyConsump { get; set; }
   
}
