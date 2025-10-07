using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppValidacaoLogin
{
    public static class appValidationLogin
    {
        static public async void Tremer(VisualElement element)
        {
            if (element == null)
                return;
            uint tempo = 50;

            var lista = new[] { -15, 15, -10, 10, -5, 5 };
            foreach(var deslocamento in lista)
            {
                await element.TranslateTo(deslocamento, 0, tempo);
            }
            element.TranslationX = 0;
        }
    }
}
