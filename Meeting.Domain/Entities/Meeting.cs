using System;

namespace Meeting.Domain.Entities
{
    public class Meeting
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime ScheduledStartTime { get; set; }
        public DateTime ScheduledEndTime { get; set; }
        public string Organizer { get; set; }
        public DateTime CreatedAt { get; set; }

        public Meeting()
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
        }
    }
}
