using System.ComponentModel.DataAnnotations;

namespace ClientJournal.Core

{
    public enum ReminderState
    {
        Draft,
        ComposedOpen,
        ConfirmedSent,
        Skipped
    }
    
    public sealed class ReminderAttempt
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public Appointment Appointment { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        // Если номер или телефон сменятся, останется инфо, какое сообщение подготовлено
        [StringLength(20, ErrorMessage = "Длинна поля должна быть не более 20 символов")]
        public string PhoneSnapshot { get; set; } = string.Empty;
        [StringLength(100, ErrorMessage = "Длинна поля должна быть не более 100 символов")]
        public string MessageSnapshot { get; set; } = string.Empty;
        public ReminderState State { get; set; }
        public DateTime? UserConfirmedAt { get; set; }
    }    
}
