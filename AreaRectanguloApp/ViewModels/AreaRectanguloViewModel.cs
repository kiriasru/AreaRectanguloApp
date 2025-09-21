using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AreaRectanguloApp.Models;

namespace AreaRectanguloApp.ViewModels
{
    public partial class AreaRectanguloViewModel : ObservableObject
    {
        [ObservableProperty]
        private string baseRectangulo = string.Empty;

        [ObservableProperty]
        private string alturaRectangulo = string.Empty;

        [ObservableProperty]
        private string resultado = string.Empty;

        [ObservableProperty]
        private string mensajeError = string.Empty;

        [RelayCommand]
        private void CalcularArea()
        {
            MensajeError = string.Empty;

            if (!ValidarEntradas())
                return;

            if (double.TryParse(BaseRectangulo, out double baseValue) &&
                double.TryParse(AlturaRectangulo, out double alturaValue))
            {
                if (baseValue <= 0 || alturaValue <= 0)
                {
                    MensajeError = "Los valores deben ser mayores a cero";
                    return;
                }

                var rectangulo = new Rectangulo
                {
                    Base = baseValue,
                    Altura = alturaValue
                };

                Resultado = $"El área del rectángulo es: {rectangulo.Area:F2} unidades²";
            }
            else
            {
                MensajeError = "Por favor ingrese valores numéricos válidos";
            }
        }

        [RelayCommand]
        private void Limpiar()
        {
            BaseRectangulo = string.Empty;
            AlturaRectangulo = string.Empty;
            Resultado = string.Empty;
            MensajeError = string.Empty;
        }

        private bool ValidarEntradas()
        {
            if (string.IsNullOrWhiteSpace(BaseRectangulo))
            {
                MensajeError = "Por favor ingrese la base";
                return false;
            }

            if (string.IsNullOrWhiteSpace(AlturaRectangulo))
            {
                MensajeError = "Por favor ingrese la altura";
                return false;
            }

            return true;
        }
    }
}