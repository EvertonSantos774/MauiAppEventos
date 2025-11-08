using ProjetoEventos.Models;

namespace ProjetoEventos.Views
{
    public partial class MainPage : ContentPage
    {
        private Evento evento;

        public MainPage()
        {
            InitializeComponent();
            evento = new Evento();
            BindingContext = evento;
        }

        private async void OnCadastrarEventoClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ResumoPage(evento));
        }
    }
}
