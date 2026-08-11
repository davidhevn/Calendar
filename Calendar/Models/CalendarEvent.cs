using System;
using System.Runtime.Serialization;

namespace Calendar.Models
{
    [DataContract]
    public class CalendarEvent
    {
        [DataMember]
        public Guid Id { get; set; } = Guid.NewGuid();

        [DataMember]
        public string Title { get; set; } = string.Empty;

        [DataMember]
        public DateTime Date { get; set; }

        [DataMember]
        public string StartTime { get; set; }

        [DataMember]
        public string EndTime { get; set; }

        [DataMember]
        public bool IsCompleted { get; set; }

        [DataMember]
        public bool IsMuted { get; set; }

        public string TimeDisplay
        {
            get
            {
                if (string.IsNullOrWhiteSpace(StartTime) && string.IsNullOrWhiteSpace(EndTime))
                    return "All day";

                if (string.IsNullOrWhiteSpace(EndTime))
                    return StartTime;

                return $"{StartTime} - {EndTime}";
            }
        }
    }
}
