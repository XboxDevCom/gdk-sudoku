using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace Sudoku
{
    /// <summary>
    /// Stellt das anwendungsspezifische Verhalten bereit, um die Standardanwendungsklasse zu ergänzen.
    /// </summary>
    public sealed partial class App : Application
    {
        private Window? m_window;

        /// <summary>
        /// Initialisiert das Singleton-Anwendungsobjekt.
        /// </summary>
        public App()
        {
            this.InitializeComponent();
        }

        /// <summary>
        /// Wird aufgerufen, wenn die Anwendung vom Endbenutzer normal gestartet wird.
        /// </summary>
        /// <param name="args">Details über die Startanforderung und den Prozess.</param>
        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            m_window = new Window();
            m_window.Content = new MainPage();
            m_window.Activate();
        }
    }
}
