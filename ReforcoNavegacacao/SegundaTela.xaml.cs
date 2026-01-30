using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReforcoNavegacacao
{
       partial class SegundaTela
    {
        public SegundaTela()
        {
            InitializeComponent();

        }
        async void OnVoltarClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//MainPage");
        }

    }
}
