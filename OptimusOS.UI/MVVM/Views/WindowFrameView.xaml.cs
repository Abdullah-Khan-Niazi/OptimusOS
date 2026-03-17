using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using OptimusOS.UI.MVVM.Views.Apps;

namespace OptimusOS.UI.MVVM.Views;

/// <summary>
/// Interaction logic for WindowFrameView.xaml
/// Provides window-like behavior for OS application windows.
/// </summary>
public partial class WindowFrameView : UserControl
{
    private Point _dragStartPoint;
    private bool _isDragging;
    private bool _isResizing;
    private ResizeDirection _resizeDirection;
    private double _startWidth;
    private double _startHeight;
    private double _startLeft;
    private double _startTop;

    private enum ResizeDirection
    {
        None, Right, Bottom, BottomRight, Left, Top
    }

    public WindowFrameView()
    {
        InitializeComponent();
        DataContextChanged += WindowFrameView_DataContextChanged;
    }

    /// <summary>
    /// Loads the appropriate app view when DataContext changes.
    /// </summary>
    private void WindowFrameView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is ViewModels.WindowViewModel vm)
        {
            LoadAppContent(vm.AppName);
        }
    }

    /// <summary>
    /// Loads the appropriate UserControl based on app name.
    /// </summary>
    private void LoadAppContent(string appName)
    {
        UserControl? appView = appName.ToLowerInvariant() switch
        {
            "terminal" => new TerminalView { DataContext = DataContext },
            "calculator" => new CalculatorView(),
            "notepad" => new NotepadView { DataContext = DataContext },
            "file manager" => new FileManagerView { DataContext = DataContext },
            "system monitor" => new SystemMonitorView { DataContext = DataContext },
            "settings" => new SettingsView(),
            "browser" => new BrowserView(),
            "music player" => new MusicPlayerView(),
            "minesweeper" => new MinesweeperView(),
            "video player" => new VideoPlayerView(),
            "image viewer" => new ImageViewerView(),
            "calendar" => new CalendarView(),
            "clock" => new ClockView(),
            "antivirus" => new AntivirusView(),
            "compression tool" => new CompressionToolView(),
            _ => CreateDefaultAppView(appName)
        };

        AppContent.Content = appView;
    }

    /// <summary>
    /// Creates a default view for unknown apps.
    /// </summary>
    private UserControl CreateDefaultAppView(string appName)
    {
        var view = new UserControl
        {
            Content = new TextBlock
            {
                Text = $"🚧 {appName} - Coming Soon!",
                FontSize = 18,
                Foreground = System.Windows.Media.Brushes.Gray,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            }
        };
        return view;
    }

    /// <summary>
    /// Gets the MainViewModel from the MainWindow.
    /// </summary>
    private ViewModels.MainViewModel? GetMainViewModel()
    {
        var mainWindow = Window.GetWindow(this);
        return mainWindow?.DataContext as ViewModels.MainViewModel;
    }

    /// <summary>
    /// Handles the minimize button click.
    /// </summary>
    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        var mainVM = GetMainViewModel();
        var windowVM = DataContext as ViewModels.WindowViewModel;
        if (mainVM != null && windowVM != null)
        {
            mainVM.MinimizeWindowCommand.Execute(windowVM);
        }
    }

    /// <summary>
    /// Handles the maximize button click.
    /// </summary>
    private void MaximizeButton_Click(object sender, RoutedEventArgs e)
    {
        var mainVM = GetMainViewModel();
        var windowVM = DataContext as ViewModels.WindowViewModel;
        if (mainVM != null && windowVM != null)
        {
            mainVM.MaximizeWindowCommand.Execute(windowVM);
        }
    }

    /// <summary>
    /// Handles the close button click.
    /// </summary>
    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        var mainVM = GetMainViewModel();
        var windowVM = DataContext as ViewModels.WindowViewModel;
        if (mainVM != null && windowVM != null)
        {
            mainVM.CloseWindowCommand.Execute(windowVM);
        }
    }

    /// <summary>
    /// Handles mouse down on the title bar for window dragging.
    /// </summary>
    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        // Bring to front first
        BringToFront();
        
        if (e.ClickCount == 2)
        {
            // Double-click to maximize/restore
            MaximizeButton_Click(sender, e);
            return;
        }

        _isDragging = true;
        _dragStartPoint = e.GetPosition(this);
        ((UIElement)sender).CaptureMouse();
    }

    /// <summary>
    /// Handles PreviewMouseLeftButtonDown to bring window to front.
    /// Using Preview event to capture clicks before child controls handle them.
    /// </summary>
    private void Window_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        BringToFront();
        Focus();
    }

    /// <summary>
    /// Brings this window to the front by increasing its ZIndex.
    /// </summary>
    private void BringToFront()
    {
        var mainVM = GetMainViewModel();
        var windowVM = DataContext as ViewModels.WindowViewModel;
        if (mainVM != null && windowVM != null)
        {
            int maxZ = mainVM.OpenWindows.Count > 0 ? mainVM.OpenWindows.Max(w => w.ZIndex) : 0;
            if (windowVM.ZIndex <= maxZ)
            {
                windowVM.ZIndex = maxZ + 1;
            }
        }
    }

    #region Window Resizing

    private void ResizeRight_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        StartResize(ResizeDirection.Right, e);
    }

    private void ResizeBottom_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        StartResize(ResizeDirection.Bottom, e);
    }

    private void ResizeBottomRight_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        StartResize(ResizeDirection.BottomRight, e);
    }

    private void ResizeLeft_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        StartResize(ResizeDirection.Left, e);
    }

    private void ResizeTop_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        StartResize(ResizeDirection.Top, e);
    }

    private void StartResize(ResizeDirection direction, MouseButtonEventArgs e)
    {
        BringToFront();
        _isResizing = true;
        _resizeDirection = direction;
        _dragStartPoint = e.GetPosition(this.Parent as UIElement);
        
        if (DataContext is ViewModels.WindowViewModel vm)
        {
            _startWidth = vm.Width;
            _startHeight = vm.Height;
            _startLeft = vm.Left;
            _startTop = vm.Top;
        }
        
        ((UIElement)e.Source).CaptureMouse();
        e.Handled = true;
    }

    /// <summary>
    /// Handles mouse move for window dragging and resizing.
    /// </summary>
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);

        if (e.LeftButton != MouseButtonState.Pressed)
        {
            _isDragging = false;
            _isResizing = false;
            return;
        }

        var currentPosition = e.GetPosition(this.Parent as UIElement);
        
        if (_isResizing && DataContext is ViewModels.WindowViewModel vm)
        {
            double deltaX = currentPosition.X - _dragStartPoint.X;
            double deltaY = currentPosition.Y - _dragStartPoint.Y;
            
            switch (_resizeDirection)
            {
                case ResizeDirection.Right:
                    vm.Width = Math.Max(200, _startWidth + deltaX);
                    break;
                case ResizeDirection.Bottom:
                    vm.Height = Math.Max(150, _startHeight + deltaY);
                    break;
                case ResizeDirection.BottomRight:
                    vm.Width = Math.Max(200, _startWidth + deltaX);
                    vm.Height = Math.Max(150, _startHeight + deltaY);
                    break;
                case ResizeDirection.Left:
                    var newWidth = _startWidth - deltaX;
                    if (newWidth >= 200)
                    {
                        vm.Width = newWidth;
                        vm.Left = _startLeft + deltaX;
                    }
                    break;
                case ResizeDirection.Top:
                    var newHeight = _startHeight - deltaY;
                    if (newHeight >= 150)
                    {
                        vm.Height = newHeight;
                        vm.Top = _startTop + deltaY;
                    }
                    break;
            }
        }
        else if (_isDragging && DataContext is ViewModels.WindowViewModel vmDrag)
        {
            vmDrag.Left = currentPosition.X - _dragStartPoint.X;
            vmDrag.Top = currentPosition.Y - _dragStartPoint.Y;
        }
    }

    /// <summary>
    /// Handles mouse up to stop dragging and resizing.
    /// </summary>
    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        base.OnMouseLeftButtonUp(e);
        _isDragging = false;
        _isResizing = false;
        _resizeDirection = ResizeDirection.None;
        ReleaseMouseCapture();
    }

    #endregion
}
