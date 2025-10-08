namespace imc.Gui
{
    public partial class MainPage : ContentPage
    {


        public MainPage()
        {
            InitializeComponent();
            PesoEntry.Text = string.Empty;
            AlturaEntry.Text = string.Empty;
            ImcLabel.Text = string.Empty;
            SituacionNutricionalLabel.Text = string.Empty;
        }

        private void OnCalcularButtonClicked(object sender, EventArgs e)
        {
            decimal peso = Convert.ToDecimal(PesoEntry.Text);
            decimal altura = Convert.ToDecimal(AlturaEntry.Text);
            decimal IMC = IndiceDeMasaCorporal(peso, altura);
            ImcLabel.Text = IMC.ToString("G6");
            SituacionNutricionalLabel.Text = DetEstSal(IMC);
        }

        private void OnClearButton_Clicked(object sender, EventArgs e)
        {
            PesoEntry.Text = string.Empty;
            AlturaEntry.Text = string.Empty;
            ImcLabel.Text = string.Empty;
            SituacionNutricionalLabel.Text = string.Empty;
        }

        private decimal IndiceDeMasaCorporal(decimal peso, decimal estatura)
        {
            return peso / (estatura * estatura);
        }
        private string DetEstSal(decimal imc)
        {
            if (imc < 18.25m)
            {
                return "Peso bajo";
            }
            if (imc < 25m)
            {
                return "Peso normal";
            }
            if (imc < 30m)
            {
                return "Sobrepeso";
            }
            if (imc < 40m)
            {
                return "Obesidad";
            }

            return "SUPERSOBREPESO";

        }

    }
}
