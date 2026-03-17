using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1
{
    internal class User
    {
        public string Fio {  get; set; }
        public string Sity { get; set; }
        public string Pol { get; set; }
        public string Language { get; set; }

        public User(string fio, string sity, string pol, string language)
        {
            Fio = fio;
            Sity = sity;
            Pol = pol;
            Language = language;
        }
        public override string ToString()
        {
            return $"ФИО: {Fio}\nГород: {Sity}\nПол: {Pol}\nЯзыки:\n{Language}\n";
        }
    }
}