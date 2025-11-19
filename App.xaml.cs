namespace ExamenSQLite23020058
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Aquí se le dice a la App que inicie con la estructura de navegación de AppShell
            return new Window(new AppShell());
        }
    }
}