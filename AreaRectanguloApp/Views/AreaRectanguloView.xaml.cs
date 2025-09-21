using AreaRectanguloApp.ViewModels;

namespace AreaRectanguloApp.Views
{
    public partial class AreaRectanguloView : ContentPage
    {
        public AreaRectanguloView()
        {
            InitializeComponent();
            BindingContext = new AreaRectanguloViewModel();
        }
    }
}