using System.ComponentModel.DataAnnotations;

namespace ClientJournal.Core
{
    public enum AppointmentStatus
    {
        Planned,
        Completed,
        Canceled
    }

    public sealed class Appointment
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public required Client Client { get; set; }
        public DateTime StartAt {  get; set; }
        public int DurationMin { get; set; }
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Planned;
        [StringLength(500, ErrorMessage = "Длинна поля не более 500 символов")]
        public string? Notes { get; set; }
        public List<ReminderAttempt> ReminderAttempts { get; set; } = new();
    }
}
