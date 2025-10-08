namespace imc.Gui
{
    public partial class MainPage : ContentPage
    {
        

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCalcularButtonClicked(object sender, EventArgs e)
        {
            decimal peso = Convert.ToDecimal(PesoEntry.Text);
            decimal altura = Convert.ToDecimal(AlturaEntry.Text);
            decimal IMC = peso / (altura*altura);
            ImcLabel.Text = IMC.ToString("G6");
        }

        private void OnClearButton_Clicked(object sender, EventArgs e)
        {

        }

        private decimal IndiceDeMasaCorporal(decimal peso, decimal estatura)
        {
            return peso / (estatura*estatura);
        }
    }
}
