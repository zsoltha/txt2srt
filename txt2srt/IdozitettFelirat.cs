using System;
using System.Collections.Generic;
using System.Text;

namespace txt2srt
{
    public class IdozitettFelirat
    {
        public string Idozites { get; set; }
        public string Felirat { get; set; }

        public IdozitettFelirat(string idozites, string felirat)
        {
            Idozites = idozites;
            Felirat = felirat;
        }


        public int SzavakSzama()
        {
            return Felirat.Split(' ').Length;
        }
        public string SrtIdozites()
        {
            string[] ido = Idozites.Split(" - ");

            string srtTol = Atalakit(ido[0]);
            string srtIg = Atalakit(ido[1]);

            return $"{srtTol} --> {srtIg}";
        }

        private string Atalakit(string ido)
        {
            string[] reszek = ido.Split(':');

            int perc = int.Parse(reszek[0]);
            int masodperc = int.Parse(reszek[1]);

            int ora = perc / 60;
            perc = perc % 60;

            return $"{ora:D2}:{perc:D2}:{masodperc:D2}";
        }




        //public string Srtidozites() 
        //{
        //    int tolora =0;
        //    int tolperc = 0;
        //    int tolmasodperc = 0;

        //    int igora = 0;
        //    int igperc = 0;
        //    int igmasodperc = 0;



        //    string[] ido = Idozites.Split(" - ");

        //    string[] tol = ido[0].Split(":");
        //    tolperc = Convert.ToInt32(tol[0]);
        //    tolmasodperc = Convert.ToInt32(tol[1]);

        //    if (tolperc >= 60)
        //    {
        //        tolora++;
        //        tolperc = tolperc - 60;
        //    }

        //    string ig = ido[1];
        //    igperc = Convert.ToInt32(ig[0]);
        //    igmasodperc = Convert.ToInt32(ig[1]);

        //    if (igperc >= 60)
        //    {
        //        igora++;
        //        igperc = igperc - 60;
        //    }

        //    return $"{tolora}:{tolperc}:{tolmasodperc} --> {igora}:{igperc}:{igmasodperc}";
        //}

    }
}
