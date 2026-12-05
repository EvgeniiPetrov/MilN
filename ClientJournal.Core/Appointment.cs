using System.ComponentModel.DataAnnotations;

namespace ClientJournal.Core
{
    public enum AppointmentStatus
    {
        Planed,
        Completed,
        Cancel
    }

    public sealed class Appointment
    {
        public int? Id { get; set; }
        public int? ClientId { get; set; }
        public Client? Client { get; set; } = null;
        public DateTime StartAt {  get; set; }
        public int DurationMin { get; set; }
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Planed;
        [StringLength(500, ErrorMessage = "Длинна поля не более 500 символов")]
        public string? Notes { get; set; }
        public List<ReminderAttempt> ReminderAttempts { get; set; } = new();
    }
}
