namespace AppValidacaoLogin
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void btnEntrar_Clicked(object sender, EventArgs e)
        {
            //vamos criar o método do luizadas aqui da MainPage par que, seja possível realizar
            //validação dos campos com base na estruura luizadas.
            Validation login = new Validation(ttxtlogin, lblValidationLogin);

            Validation senha = new Validation(txtSenha, lblValidationSenha);

            bool bsenha = ValidarSenha(senha);
            bool blogin = ValidarEmail(login);

            if (blogin && bsenha)
                DisplayAlert("Informação", "Login realizado com Sucesso!!", "OK");
           
        }
        public bool ValidarEmail(Validation login)
        {
            bool resultado = false;
            if (login.IsEmpty())
                login.SetValidation("Informe o Email.", true);
            else if (login.GetText().Length < 5)
                login.SetValidation("Informe o Email corretamente.", true);
            else if (!login.IsEqual("admin"))
                login.SetValidation("Email inválido.");

            else
            {
                resultado = true;
                login.HideValidation();
            }
            return resultado;
        }
        public bool ValidarSenha(Validation senha)
        {
            bool resultado = false;
            if (senha.IsEmpty())
                senha.SetValidation("Informe a Senha.", true);
            else if (senha.GetText().Length < 5)
                senha.SetValidation("Informe a Senha corretamente.", true);
            else if (!senha.IsEqual("admin"))
                senha.SetValidation("Senha inválida.");

            else
            {
                resultado = true;
                senha.HideValidation();
            }
            return resultado;
        }
        public async Task TremerEntry(Entry txtcampo)
        {
            uint tempo = 50;

            await txtcampo.TranslateTo(-15, 0, tempo);
            await txtcampo.TranslateTo(15, 0, tempo);
            await txtcampo.TranslateTo(-10, 0, tempo);
            await txtcampo.TranslateTo(10, 0, tempo);
            await txtcampo.TranslateTo(-5, 0, tempo);
            await txtcampo.TranslateTo(5, 0, tempo);
            txtcampo.TranslationX = 0;

        }

        void ValidarCampo(Entry txtcampo, Label lblValidation, string Valor)
        
        {
            if (string.IsNullOrEmpty(txtcampo.Text))
            {
                TremerEntry(txtcampo);
                lblValidation.IsVisible = true;
            }
            else if (txtcampo.Text != Valor)
            {
                TremerEntry(txtcampo);
                lblValidation.IsVisible = true;
            }
            else
                lblValidation.IsVisible = false;
        }
    }

}
