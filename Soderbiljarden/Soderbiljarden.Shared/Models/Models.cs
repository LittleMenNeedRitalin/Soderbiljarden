using System.ComponentModel.DataAnnotations;

namespace Soderbiljarden.Shared.Models;

public enum Activity { Biljard, Dart, Shuffleboard, Flera }

public class BookingRequest
{
    public string Activity { get; set; } = "";

    [Range(0, 13)] public int Biljardbord { get; set; }
    public bool VipRum { get; set; }
    [Range(0, 10)] public int Dartbanor { get; set; }
    [Range(0, 2)] public int Shuffleboards { get; set; }

    [Required(ErrorMessage = "Välj ett datum")] public DateTime? Datum { get; set; }
    [Required(ErrorMessage = "Välj en tid")] public string? Tid { get; set; }
    [Range(1, 6)] public int Timmar { get; set; } = 2;

    [Required(ErrorMessage = "Ange ditt namn"), StringLength(100)]
    public string Namn { get; set; } = "";

    [Required(ErrorMessage = "Ange din e-postadress"), EmailAddress(ErrorMessage = "Ogiltig e-postadress"), StringLength(200)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Ange ditt telefonnummer"), Phone(ErrorMessage = "Ogiltigt telefonnummer"), StringLength(30)]
    public string Telefon { get; set; } = "";

    [StringLength(1000)] public string? Onskemal { get; set; }
}

public class ContactRequest
{
    [Required(ErrorMessage = "Ange ditt namn"), StringLength(100)]
    public string Namn { get; set; } = "";

    [Required(ErrorMessage = "Ange din e-postadress"), EmailAddress(ErrorMessage = "Ogiltig e-postadress"), StringLength(200)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Ange ditt telefonnummer"), Phone(ErrorMessage = "Ogiltigt telefonnummer"), StringLength(30)]
    public string Telefon { get; set; } = "";

    [Required(ErrorMessage = "Skriv ett meddelande"), StringLength(2000)]
    public string Meddelande { get; set; } = "";
}
