using ExamenSQLite23020058.MVVM.ViewModels;

namespace ExamenSQLite23020058.MVVM.Views
{
    public partial class MainPage : ContentPage
    {
        // Inyección de dependencias en el constructor
        public MainPage(Alum23020058VM vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}