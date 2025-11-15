namespace Eborda_Act2_FoodOrdering
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new MainPage()) { Title = "Eborda_Act2_FoodOrdering" };
        }
    }
}
