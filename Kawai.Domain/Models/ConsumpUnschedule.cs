using Kawai.Domain.Shared;
using System.ComponentModel.DataAnnotations;

namespace Kawai.Domain.Models;

public class ConsumpUnschedule
{

    public long? ConsumptionID { get; set; }
    
    [Required(ErrorMessage = "Consump Date tidak boleh kosong")]
    public DateTime? ConsumpDate { get; set; }

    [Required(ErrorMessage = "Barcode No tidak boleh kosong")]
    [MaxLength(50, ErrorMessage = "Barcode No Code tidak boleh lebih dari 50 karakter")]
    public string BarcodeNo { get; set; }

    public decimal? QtyConsump { get; set; }

    [Required(ErrorMessage = "Remarks tidak boleh kosong")]
    [MaxLength(200, ErrorMessage = "Remarks tidak boleh lebih dari 200 karakter")]
    public string Remarks { get; set; }

    public string? RegisterBy { get; set; }



}

 
