using imd.Model;

namespace imc.Gui
{
    public partial class MainPage : ContentPage
    {


        public MainPage()
        {
            InitializeComponent();
            Limpiarinformacion();
        }

        private void OnCalcularButtonClicked(object sender, EventArgs e)
        {
            decimal peso = Convert.ToDecimal(PesoEntry.Text);
            decimal altura = Convert.ToDecimal(AlturaEntry.Text);
            decimal IMC = IndiceDeMasaCorporalLib.IndiceDeMasaCorporal(peso, altura);
            ImcLabel.Text = IMC.ToString("G6");

            SituacionNutricionalLabel.Text = IndiceDeMasaCorporalLib.DetEstSal(IMC);
        }

        private void OnClearButton_Clicked(object sender, EventArgs e)
        {
            Limpiarinformacion();
        }

        private void Limpiarinformacion()
        {
            PesoEntry.Text = string.Empty;
            AlturaEntry.Text = string.Empty;
            ImcLabel.Text = string.Empty;
            SituacionNutricionalLabel.Text = string.Empty;
        }

    }

    }

