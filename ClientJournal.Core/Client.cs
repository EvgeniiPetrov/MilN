using System.ComponentModel.DataAnnotations;

namespace ClientJournal.Core
{
    public sealed class Client
    {
        public int  Id { get; set; }
        [Required(ErrorMessage = "Данное поле обязательно для заполнения")]
        [StringLength(50,ErrorMessage = "Длинна поля не более 50 символов")]
        public required string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "Данное поле обязательно для заполнения")]
        [StringLength(20, ErrorMessage = "Длинна поля не более 20 символов")]
        public string PhoneNumber { get; set; } = string.Empty;
        [StringLength(500, ErrorMessage = "Длинна поля не более 500 символов")]
        public string? Notes { get; set; }
        public DateTime? DateOfBirth {  get; set; }
        public bool SmsConsent { get; set; }
        public List<Appointment> Appointments { get; set; } = new();

    }
}

