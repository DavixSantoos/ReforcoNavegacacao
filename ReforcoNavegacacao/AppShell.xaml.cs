namespace ReforcoNavegacacao
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(SegundaTela), typeof(SegundaTela));
          
        }
    }
}
