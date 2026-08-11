using System.Windows;
using System.Windows.Controls;
using FontAwesome.WPF;

namespace Calendar.UserControls
{
    public partial class MenuButton : UserControl
    {
        public event RoutedEventHandler Click;

        public MenuButton()
        {
            InitializeComponent();
            actionButton.Click += (s, e) => Click?.Invoke(this, e);
        }

        public string Caption
        {
            get { return (string)GetValue(CaptionProperty); }
            set { SetValue(CaptionProperty, value); }
        }

        public static readonly DependencyProperty CaptionProperty =
            DependencyProperty.Register(nameof(Caption), typeof(string), typeof(MenuButton));

        public FontAwesomeIcon Icon
        {
            get { return (FontAwesomeIcon)GetValue(IconProperty); }
            set { SetValue(IconProperty, value); }
        }

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.Register(nameof(Icon), typeof(FontAwesomeIcon), typeof(MenuButton));
    }
}
