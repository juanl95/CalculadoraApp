using CalculadoraApp.Models;

namespace CalculadoraApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        bool TryGetNumbers(out double a, out double b)
        {
            a = 0; b = 0;

            if (string.IsNullOrWhiteSpace(EntryNumero1.Text) ||
                string.IsNullOrWhiteSpace(EntryNumero2.Text))
            {
                DisplayAlert("Error", "Por favor ingresa ambos números.", "OK");
                return false;
            }

            if (!double.TryParse(EntryNumero1.Text.Replace(',', '.'), out a) ||
                !double.TryParse(EntryNumero2.Text.Replace(',', '.'), out b))
            {
                DisplayAlert("Error", "Formato de número inválido.", "OK");
                return false;
            }

            return true;
        }

        async void OnSumaClicked(object sender, EventArgs e)
        {
            if (!TryGetNumbers(out var a, out var b)) return;
            var resultado = MathOperations.Suma(a, b);
            await Navigation.PushAsync(new Views.ResultPage(resultado, "Suma"));
        }

        async void OnRestaClicked(object sender, EventArgs e)
        {
            if (!TryGetNumbers(out var a, out var b)) return;
            var resultado = MathOperations.Resta(a, b);
            await Navigation.PushAsync(new Views.ResultPage(resultado, "Resta"));
        }

        async void OnMultiplicacionClicked(object sender, EventArgs e)
        {
            if (!TryGetNumbers(out var a, out var b)) return;
            var resultado = MathOperations.Multiplicacion(a, b);
            await Navigation.PushAsync(new Views.ResultPage(resultado, "Multiplicación"));
        }

        async void OnDivisionClicked(object sender, EventArgs e)
        {
            if (!TryGetNumbers(out var a, out var b)) return;

            try
            {
                var resultado = MathOperations.Division(a, b);
                await Navigation.PushAsync(new Views.ResultPage(resultado, "División"));
            }
            catch (DivideByZeroException)
            {
                await DisplayAlert("Error", "No se puede dividir entre cero.", "OK");
            }
        }
    }
}
