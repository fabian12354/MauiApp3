using System;
using Microsoft.Maui.Controls;

namespace MauiApp3
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            PokazLiczbyPierwsze();
        }
        //metoda tworzaca i wyswietlajaca liczby
        private void PokazLiczbyPierwsze()
        {
            int n = 50;
            var pierwsze = SitoEratostenesa(n); //wywolanie sita

            string wynikTekst = $"Liczby pierwsze w przedziale 2..{n}:\n";
            foreach (var liczba in pierwsze)
            {
                wynikTekst += liczba + " "; //dodajemy kazda liczbe do tekstu
            }

            wynikLabel.Text = wynikTekst; //ustawiamy tekst
        }
        //zwracanie tablicy liczb pierwszych
        private int[] SitoEratostenesa(int n)
        {
            if (n <= 2)
                return Array.Empty<int>(); //jesli n<2 brak liczb 

            bool[] liczby = new bool[n];
            for (int i = 0; i < n; i++) 
                liczby[i] = true;

            liczby[0] = false; //0 nie jest pierwsza
            liczby[1] = false; //1 nie jest pierwsza

            int limit = (int)Math.Sqrt(n) + 1;


            for (int i = 2; i < limit; i++)
            {
                if (liczby[i])
                {
                    for (int j = i * i; j < n; j += i)
                    {
                        liczby[j] = false; //eleminujemy wielokrotnosci i
                    }
                }
            }

            var pierwszeList = new System.Collections.Generic.List<int>();
            for (int i = 2; i < n; i++)
            {
                if (liczby[i])
                    pierwszeList.Add(i); //dodajemy liczby pierwsze tablicy
            }

            return pierwszeList.ToArray(); //zwracamy tablice liczb pierwszych
        }
    }
}
