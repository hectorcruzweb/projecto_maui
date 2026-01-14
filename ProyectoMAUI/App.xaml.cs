using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using WinRT.Interop;

namespace ProyectoMAUI
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new Views.Dashboard.DashboardPage())
            {
                Title = "ProyectoMAUI Desktop HC"
            };

#if WINDOWS
            window.Created += (_, _) =>
            {
                var hwnd = WindowNative.GetWindowHandle(window.Handler.PlatformView);
                var windowId = Win32Interop.GetWindowIdFromWindow(hwnd);
                var appWindow = AppWindow.GetFromWindowId(windowId);
                appWindow.SetPresenter(AppWindowPresenterKind.Overlapped);
                if (appWindow.Presenter is OverlappedPresenter presenter)
                {
                    presenter.PreferredMinimumWidth = 900;
                    presenter.PreferredMinimumHeight = 600;
                    //presenter.IsMinimizable = false;
                    //presenter.IsMaximizable = false;
                    //presenter.IsResizable = false; // optional (recommended for login)
                }
            };
#endif
            return window;
        }
    }
    }
