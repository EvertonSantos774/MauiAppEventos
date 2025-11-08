using ProjetoEventos.Models;

namespace ProjetoEventos.Views
{
    public partial class ResumoPage : ContentPage
    {
        public ResumoPage(Evento evento)
        {
            InitializeComponent();
            BindingContext = evento;
        }
    }
}
