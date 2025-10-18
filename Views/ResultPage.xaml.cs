namespace CalculadoraApp.Views
{
    public partial class ResultPage : ContentPage
    {
        public ResultPage(double resultado, string operacion)
        {
            InitializeComponent();

            LabelOperacion.Text = $"Operación: {operacion}";
            LabelResultado.Text = $"Resultado: {resultado}";
        }

        async void OnVolverClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
