using TaskManager.ViewModels;

namespace TaskManager
{
    public partial class MainPage : ContentPage
    {
       

        public MainPage()
        {
            InitializeComponent();
            BindingContext = new TarefaViewModel();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            bottomSheet.IsOpen = true;
        }

        private void Button_Clicked_1(object sender, EventArgs e)
        {
            bottomSheet.IsOpen = false;
        }

        private void Button_Clicked_2(object sender, EventArgs e)
        {

        }
    }
}
