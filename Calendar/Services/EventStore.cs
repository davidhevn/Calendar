using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using Calendar.Models;

namespace Calendar.Services
{
    public class EventStore
    {
        private readonly string _filePath;
        private List<CalendarEvent> _events = new List<CalendarEvent>();

        public EventStore()
        {
            var folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "CalendarApp");
            Directory.CreateDirectory(folder);
            _filePath = Path.Combine(folder, "events.json");
            Load();
        }

        public IReadOnlyList<CalendarEvent> All => _events;

        public IEnumerable<CalendarEvent> GetForDate(DateTime date)
        {
            return _events
                .Where(e => e.Date.Date == date.Date)
                .OrderBy(e => e.IsCompleted)
                .ThenBy(e => e.StartTime ?? "99:99")
                .ThenBy(e => e.Title);
        }

        public int CountForDate(DateTime date) =>
            _events.Count(e => e.Date.Date == date.Date);

        public int IncompleteCountForDate(DateTime date) =>
            _events.Count(e => e.Date.Date == date.Date && !e.IsCompleted);

        public bool HasEventsOn(DateTime date) =>
            _events.Any(e => e.Date.Date == date.Date);

        public void Add(CalendarEvent item)
        {
            if (item.Id == Guid.Empty)
                item.Id = Guid.NewGuid();

            _events.Add(item);
            Save();
        }

        public void Update(CalendarEvent item)
        {
            var index = _events.FindIndex(e => e.Id == item.Id);
            if (index < 0)
                return;

            _events[index] = item;
            Save();
        }

        public void Delete(Guid id)
        {
            _events.RemoveAll(e => e.Id == id);
            Save();
        }

        public CalendarEvent Find(Guid id) =>
            _events.FirstOrDefault(e => e.Id == id);

        private void Load()
        {
            if (!File.Exists(_filePath))
            {
                _events = new List<CalendarEvent>();
                return;
            }

            try
            {
                using (var stream = File.OpenRead(_filePath))
                {
                    var serializer = new DataContractJsonSerializer(typeof(List<CalendarEvent>));
                    _events = serializer.ReadObject(stream) as List<CalendarEvent>
                              ?? new List<CalendarEvent>();
                }
            }
            catch
            {
                _events = new List<CalendarEvent>();
            }
        }

        private void Save()
        {
            var serializer = new DataContractJsonSerializer(typeof(List<CalendarEvent>));
            using (var stream = File.Create(_filePath))
            {
                serializer.WriteObject(stream, _events);
            }
        }
    }
}
