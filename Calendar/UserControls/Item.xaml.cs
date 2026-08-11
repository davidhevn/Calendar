using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Calendar.Models;
using FontAwesome.WPF;

namespace Calendar.UserControls
{
    public partial class Item : UserControl
    {
        public event EventHandler CheckClicked;
        public event EventHandler MuteClicked;
        public event EventHandler EditClicked;
        public event EventHandler DeleteClicked;

        public Item()
        {
            InitializeComponent();
            DataContextChanged += Item_DataContextChanged;
            Loaded += Item_Loaded;
        }

        public CalendarEvent EventData => DataContext as CalendarEvent;

        public string Title
        {
            get { return (string)GetValue(TitleProperty); }
            set { SetValue(TitleProperty, value); }
        }

        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(nameof(Title), typeof(string), typeof(Item));

        public string Time
        {
            get { return (string)GetValue(TimeProperty); }
            set { SetValue(TimeProperty, value); }
        }

        public static readonly DependencyProperty TimeProperty =
            DependencyProperty.Register(nameof(Time), typeof(string), typeof(Item));

        public SolidColorBrush Color
        {
            get { return (SolidColorBrush)GetValue(ColorProperty); }
            set { SetValue(ColorProperty, value); }
        }

        public static readonly DependencyProperty ColorProperty =
            DependencyProperty.Register(nameof(Color), typeof(SolidColorBrush), typeof(Item));

        public FontAwesomeIcon Icon
        {
            get { return (FontAwesomeIcon)GetValue(IconProperty); }
            set { SetValue(IconProperty, value); }
        }

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.Register(nameof(Icon), typeof(FontAwesomeIcon), typeof(Item));

        public FontAwesomeIcon IconBell
        {
            get { return (FontAwesomeIcon)GetValue(IconBellProperty); }
            set { SetValue(IconBellProperty, value); }
        }

        public static readonly DependencyProperty IconBellProperty =
            DependencyProperty.Register(nameof(IconBell), typeof(FontAwesomeIcon), typeof(Item));

        private void Item_Loaded(object sender, RoutedEventArgs e)
        {
            ApplyFromEvent(EventData);
        }

        private void Item_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            ApplyFromEvent(e.NewValue as CalendarEvent);
        }

        public void ApplyFromEvent(CalendarEvent evt)
        {
            if (evt == null)
                return;

            Title = evt.Title;
            Time = evt.TimeDisplay;
            Color = new SolidColorBrush(
                (System.Windows.Media.Color)ColorConverter.ConvertFromString(evt.IsCompleted ? "#eba5bb" : "#f1f1f1"));
            Icon = evt.IsCompleted ? FontAwesomeIcon.CheckCircle : FontAwesomeIcon.CircleThin;
            IconBell = evt.IsMuted ? FontAwesomeIcon.BellSlash : FontAwesomeIcon.Bell;
            btnCheck.Caption = evt.IsCompleted ? "Uncheck" : "Check";
            btnMute.Caption = evt.IsMuted ? "Unmute" : "Mute";
            btnMute.Icon = evt.IsMuted ? FontAwesomeIcon.Bell : FontAwesomeIcon.BellSlash;
        }

        private void CloseMenu()
        {
            btnMenu.IsChecked = false;
        }

        private void btnCheck_Click(object sender, RoutedEventArgs e)
        {
            CloseMenu();
            CheckClicked?.Invoke(this, EventArgs.Empty);
        }

        private void btnMute_Click(object sender, RoutedEventArgs e)
        {
            CloseMenu();
            MuteClicked?.Invoke(this, EventArgs.Empty);
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            CloseMenu();
            EditClicked?.Invoke(this, EventArgs.Empty);
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            CloseMenu();
            DeleteClicked?.Invoke(this, EventArgs.Empty);
        }
    }
}
