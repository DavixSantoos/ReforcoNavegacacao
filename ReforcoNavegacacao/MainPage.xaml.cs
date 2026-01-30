namespace ReforcoNavegacacao
{
    public partial class MainPage : ContentPage
    {
      

        public MainPage()
        {
            InitializeComponent();
        }

        async void OnSegundaTelaButtonClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("SegundaTela");
        }
        

    }
}
