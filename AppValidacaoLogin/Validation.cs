
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppValidacaoLogin
{
    public class Validation
    {
        private Entry entryCampo { get; set; }
        private Label labelValidation { get; set; }
        public Validation(Entry txtcampo, Label lblValidation)
        {
            entryCampo = txtcampo;
            labelValidation = lblValidation;
        }
        public string GetText()
        {
            return entryCampo.Text;
        }

        public bool IsEqual(string valor)
        {
            return entryCampo.Text == valor;
        }
        public bool IsEmpty()
        {
            return string.IsNullOrEmpty(entryCampo.Text);
        }
        public void SetValidation(string mensagem)
        {
            labelValidation.Text = mensagem;
            labelValidation.IsVisible = true;
        }
        public void SetValidation(string mensagem, bool istremer)
        {
            if (istremer)
                appValidationLogin.Tremer(entryCampo);
            SetValidation(mensagem);
        }
        public void HideValidation()
        {
            labelValidation.IsVisible = false;
        }

    }
}
