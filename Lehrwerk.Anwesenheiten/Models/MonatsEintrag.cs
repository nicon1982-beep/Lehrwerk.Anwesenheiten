using System;

namespace Lehrwerk.Anwesenheiten.Models
{
    public class MonatsEintrag
    {
        public int Monat { get; set; }

        public int Jahr { get; set; }

        public override string ToString()
        {
            return new DateTime(Jahr, Monat, 1)
                .ToString("MMMM yyyy");
        }
    }
}