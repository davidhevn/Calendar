using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Calendar.Models;
using Calendar.Services;
using Calendar.UserControls;

namespace Calendar
{
    public partial class MainWindow : Window
    {
        private readonly EventStore _store = new EventStore();
        private readonly ObservableCollection<CalendarEvent> _dayEvents = new ObservableCollection<CalendarEvent>();
        private readonly CultureInfo _culture = CultureInfo.GetCultureInfo("en-US");

        private DateTime _selectedDate;
        private int _centerYear;
        private Guid? _editingId;
        private bool _suppressCalendarCallback;

        public MainWindow()
        {
            InitializeComponent();
            _selectedDate = DateTime.Today;
            _centerYear = _selectedDate.Year;
            eventsList.ItemsSource = _dayEvents;
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshYearButtons();
            RefreshMonthButtons();
            SyncCalendarControl();
            RefreshDayPanel();
        }

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                DragMove();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void lblNote_MouseDown(object sender, MouseButtonEventArgs e)
        {
            txtNote.Focus();
        }

        private void txtNote_TextChanged(object sender, TextChangedEventArgs e)
        {
            lblNote.Visibility = string.IsNullOrEmpty(txtNote.Text)
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void lblTime_MouseDown(object sender, MouseButtonEventArgs e)
        {
            txtTime.Focus();
        }

        private void txtTime_TextChanged(object sender, TextChangedEventArgs e)
        {
            lblTime.Visibility = string.IsNullOrEmpty(txtTime.Text)
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void YearPrev_Click(object sender, RoutedEventArgs e)
        {
            _centerYear -= 5;
            RefreshYearButtons();
        }

        private void YearNext_Click(object sender, RoutedEventArgs e)
        {
            _centerYear += 5;
            RefreshYearButtons();
        }

        private void YearButton_Click(object sender, RoutedEventArgs e)
        {
            if (!(sender is Button button) || !(button.Tag is int year))
                return;

            SelectDate(new DateTime(year, _selectedDate.Month,
                Math.Min(_selectedDate.Day, DateTime.DaysInMonth(year, _selectedDate.Month))));
        }

        private void MonthButton_Click(object sender, RoutedEventArgs e)
        {
            if (!(sender is Button button) || !(button.Tag is int month))
                return;

            var year = _selectedDate.Year;
            SelectDate(new DateTime(year, month,
                Math.Min(_selectedDate.Day, DateTime.DaysInMonth(year, month))));
        }

        private void DayPrev_Click(object sender, RoutedEventArgs e)
        {
            SelectDate(_selectedDate.AddDays(-1));
        }

        private void DayNext_Click(object sender, RoutedEventArgs e)
        {
            SelectDate(_selectedDate.AddDays(1));
        }

        private void mainCalendar_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_suppressCalendarCallback)
                return;

            if (mainCalendar.SelectedDate.HasValue)
                SelectDate(mainCalendar.SelectedDate.Value, syncCalendar: false);
        }

        private void mainCalendar_DisplayDateChanged(object sender, CalendarDateChangedEventArgs e)
        {
            if (_suppressCalendarCallback)
                return;

            var display = mainCalendar.DisplayDate;
            if (display.Year != _selectedDate.Year || display.Month != _selectedDate.Month)
            {
                var day = Math.Min(_selectedDate.Day, DateTime.DaysInMonth(display.Year, display.Month));
                SelectDate(new DateTime(display.Year, display.Month, day), syncCalendar: false);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            var title = (txtNote.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Please enter a note title.", "Calendar",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                txtNote.Focus();
                return;
            }

            if (!TimeRangeParser.TryParse(txtTime.Text, out var start, out var end, out var error))
            {
                MessageBox.Show(error, "Calendar", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtTime.Focus();
                return;
            }

            if (_editingId.HasValue)
            {
                var existing = _store.Find(_editingId.Value);
                if (existing != null)
                {
                    existing.Title = title;
                    existing.Date = _selectedDate.Date;
                    existing.StartTime = start;
                    existing.EndTime = end;
                    _store.Update(existing);
                }
            }
            else
            {
                _store.Add(new CalendarEvent
                {
                    Title = title,
                    Date = _selectedDate.Date,
                    StartTime = start,
                    EndTime = end
                });
            }

            ClearEditor();
            RefreshDayPanel();
        }

        private void SelectDate(DateTime date, bool syncCalendar = true)
        {
            _selectedDate = date.Date;
            if (_selectedDate.Year < _centerYear - 2 || _selectedDate.Year > _centerYear + 2)
                _centerYear = _selectedDate.Year;

            RefreshYearButtons();
            RefreshMonthButtons();

            if (syncCalendar)
                SyncCalendarControl();

            RefreshDayPanel();
        }

        private void SyncCalendarControl()
        {
            _suppressCalendarCallback = true;
            try
            {
                mainCalendar.DisplayDate = new DateTime(_selectedDate.Year, _selectedDate.Month, 1);
                mainCalendar.SelectedDate = _selectedDate;
            }
            finally
            {
                _suppressCalendarCallback = false;
            }
        }

        private void RefreshYearButtons()
        {
            yearButtons.Children.Clear();

            var prev = CreateNavButton();
            prev.Content = CreateAngleIcon(true);
            prev.Click += YearPrev_Click;
            yearButtons.Children.Add(prev);

            for (var offset = -2; offset <= 2; offset++)
            {
                var year = _centerYear + offset;
                var button = new Button
                {
                    Content = year.ToString(),
                    Tag = year,
                    Style = (Style)FindResource("button")
                };

                if (year == _selectedDate.Year)
                {
                    button.FontSize = 24;
                    button.Foreground = new SolidColorBrush(
                        (System.Windows.Media.Color)ColorConverter.ConvertFromString("#c73f69"));
                }

                button.Click += YearButton_Click;
                yearButtons.Children.Add(button);
            }

            var next = CreateNavButton();
            next.Content = CreateAngleIcon(false);
            next.Click += YearNext_Click;
            yearButtons.Children.Add(next);
        }

        private void RefreshMonthButtons()
        {
            monthButtons.Children.Clear();
            for (var month = 1; month <= 12; month++)
            {
                var button = new Button
                {
                    Content = month.ToString(),
                    Tag = month,
                    Style = (Style)FindResource("buttonMonth")
                };

                if (month == _selectedDate.Month)
                {
                    button.Foreground = new SolidColorBrush(
                        (System.Windows.Media.Color)ColorConverter.ConvertFromString("#c73f69"));
                    button.FontWeight = FontWeights.SemiBold;
                }

                button.Click += MonthButton_Click;
                monthButtons.Children.Add(button);
            }

            txtMonthTitle.Text = _selectedDate.ToString("MMMM", _culture);
        }

        private void RefreshDayPanel()
        {
            txtDayNumber.Text = _selectedDate.Day.ToString();
            txtDayMonth.Text = _selectedDate.ToString("MMMM", _culture);
            txtDayWeekday.Text = _selectedDate.ToString("dddd", _culture);

            var total = _store.CountForDate(_selectedDate);
            var incomplete = _store.IncompleteCountForDate(_selectedDate);
            txtTaskSummary.Text = total == 0
                ? "No tasks"
                : $"{total} task{(total == 1 ? "" : "s")} - {incomplete} left";

            _dayEvents.Clear();
            foreach (var item in _store.GetForDate(_selectedDate))
                _dayEvents.Add(item);
        }

        private void EventItem_Loaded(object sender, RoutedEventArgs e)
        {
            if (!(sender is Item item))
                return;

            item.CheckClicked -= EventItem_CheckClicked;
            item.MuteClicked -= EventItem_MuteClicked;
            item.EditClicked -= EventItem_EditClicked;
            item.DeleteClicked -= EventItem_DeleteClicked;

            item.CheckClicked += EventItem_CheckClicked;
            item.MuteClicked += EventItem_MuteClicked;
            item.EditClicked += EventItem_EditClicked;
            item.DeleteClicked += EventItem_DeleteClicked;
            item.ApplyFromEvent(item.EventData);
        }

        private void EventItem_CheckClicked(object sender, EventArgs e)
        {
            var evt = (sender as Item)?.EventData;
            if (evt == null)
                return;

            evt.IsCompleted = !evt.IsCompleted;
            _store.Update(evt);
            RefreshDayPanel();
        }

        private void EventItem_MuteClicked(object sender, EventArgs e)
        {
            var evt = (sender as Item)?.EventData;
            if (evt == null)
                return;

            evt.IsMuted = !evt.IsMuted;
            _store.Update(evt);
            RefreshDayPanel();
        }

        private void EventItem_EditClicked(object sender, EventArgs e)
        {
            var evt = (sender as Item)?.EventData;
            if (evt == null)
                return;

            _editingId = evt.Id;
            txtNote.Text = evt.Title;
            if (string.IsNullOrWhiteSpace(evt.StartTime) && string.IsNullOrWhiteSpace(evt.EndTime))
                txtTime.Text = string.Empty;
            else if (string.IsNullOrWhiteSpace(evt.EndTime))
                txtTime.Text = evt.StartTime;
            else
                txtTime.Text = $"{evt.StartTime} - {evt.EndTime}";

            saveIcon.Icon = FontAwesome.WPF.FontAwesomeIcon.Save;
            txtNote.Focus();
        }

        private void EventItem_DeleteClicked(object sender, EventArgs e)
        {
            var evt = (sender as Item)?.EventData;
            if (evt == null)
                return;

            var result = MessageBox.Show(
                $"Delete \"{evt.Title}\"?",
                "Calendar",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            if (_editingId == evt.Id)
                ClearEditor();

            _store.Delete(evt.Id);
            RefreshDayPanel();
        }

        private void ClearEditor()
        {
            _editingId = null;
            txtNote.Text = string.Empty;
            txtTime.Text = string.Empty;
            saveIcon.Icon = FontAwesome.WPF.FontAwesomeIcon.PlusCircle;
        }

        private Button CreateNavButton()
        {
            return new Button { Style = (Style)FindResource("button") };
        }

        private UIElement CreateAngleIcon(bool left)
        {
            return new FontAwesome.WPF.ImageAwesome
            {
                Icon = left
                    ? FontAwesome.WPF.FontAwesomeIcon.AngleLeft
                    : FontAwesome.WPF.FontAwesomeIcon.AngleRight,
                Width = 13,
                Height = 13,
                Margin = new Thickness(0, 3, 0, 0),
                Foreground = new SolidColorBrush(
                    (System.Windows.Media.Color)ColorConverter.ConvertFromString("#bababa"))
            };
        }
    }
}
