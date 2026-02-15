using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Primov_algoritam
{
    class Graf
    {
        static public List<Grane> povezanost;
        static public char[] cvorovi;
        public Graf(List<Grane> pov, char[] cvor) 
        { 
            povezanost = pov;
            cvorovi = cvor;
        }
        static public bool da_li_pripada(int cvor, List<Grane> m_r_stablo)
        {
            foreach (var grana in m_r_stablo)
            {
                if (grana.od == cvor || grana.dokle == cvor) return true;
            }
            return false;
        }
        static public void min_razapinjuce_stablo(Grane min_grana)
        {
            int n = cvorovi.Length;
            HashSet<int> poseceniCvorovi = new HashSet<int>();
            List<Grane> m_r_stablo = new List<Grane>();
            m_r_stablo.Add(min_grana);
            poseceniCvorovi.Add(min_grana.od);
            poseceniCvorovi.Add(min_grana.dokle);
            while (poseceniCvorovi.Count < n)
            {
                Grane najboljaGrana = null;
                int najmanjaTezina = int.MaxValue;
                foreach (var grana in povezanost)
                {
                    bool pocetni = da_li_pripada(grana.od, m_r_stablo);
                    bool krajnji = da_li_pripada(grana.dokle, m_r_stablo);
                    if ((!pocetni & krajnji) || (pocetni & !krajnji))
                    {
                        if (grana.težina < najmanjaTezina)
                        {
                            najmanjaTezina = grana.težina;
                            najboljaGrana = grana;
                        }
                    }
                }
                if (najboljaGrana != null)
                {
                    m_r_stablo.Add(najboljaGrana);
                    poseceniCvorovi.Add(najboljaGrana.od);
                    poseceniCvorovi.Add(najboljaGrana.dokle);
                }
                else
                    break;
            }
            int ukupnaTezina = 0;
            Console.WriteLine("\nGrane u Minimalnom Razapinjućem Stablu:");
            foreach (var grana in m_r_stablo)
            {
                Console.WriteLine($"{cvorovi[grana.od]} - {cvorovi[grana.dokle]} : (Težina: {grana.težina})");
                ukupnaTezina += grana.težina;
            }
            Console.WriteLine($"Ukupna težina stabla: {ukupnaTezina}");
        }
    }
    class Grane
    {
        public int od;
        public int dokle;
        public int težina;
        public Grane(int ood, int dookle, int tez) 
        { 
            od = ood;
            dokle = dookle;
            težina = tez;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Unesite broj čvorova:");
            int n = Convert.ToInt32(Console.ReadLine());
            int[,] matrica_tezina = new int[n, n];
            List<Grane> listaPovezanosti = new List<Grane>();
            char[] imenaCvorova = new char[n];
            Grane najmanja_grana = new Grane(int.MaxValue, int.MaxValue, 0);
            for (int i = 0; i < n; i++) { Console.WriteLine("Unesite čvor:"); imenaCvorova[i] = Convert.ToChar(Console.ReadLine()); }
            Console.WriteLine("Unesite matricu težina (0 ako dati čvor nema granu sa drugim čvorom):");
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Unesite težine grana povezanih sa čvorom {imenaCvorova[i]}");
                for (int j = 0; j < n; j++)
                {
                    if (i == j)
                        matrica_tezina[i, j] = 0;
                    else
                    {
                        Console.WriteLine($"Unesite težinu grane:");
                        matrica_tezina[i, j] = Convert.ToInt32(Console.ReadLine());
                    }
                    if (matrica_tezina[i, j] > 0)
                    {
                        listaPovezanosti.Add(new Grane(i, j, matrica_tezina[i, j]));
                    }
                }
                Graf g = new Graf(listaPovezanosti, imenaCvorova);
                for (i = 0; i < listaPovezanosti.Count; i++)
                {
                    if (listaPovezanosti[i].težina < najmanja_grana.težina)
                    {
                        najmanja_grana.težina = listaPovezanosti[i].težina;
                        najmanja_grana.od = listaPovezanosti[i].od;
                        najmanja_grana.dokle = listaPovezanosti[i].dokle;
                    }
                }
                Graf.min_razapinjuce_stablo(najmanja_grana);
            }
        }
    }
}