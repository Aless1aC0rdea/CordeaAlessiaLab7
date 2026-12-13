namespace CordeaAlessiaLab7;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        // pasul 32 - ListPage nu e in TabBar, deci ii inregistram ruta
        Routing.RegisterRoute(nameof(ListPage), typeof(ListPage));
    }
}
