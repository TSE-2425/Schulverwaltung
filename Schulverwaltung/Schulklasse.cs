using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Schulverwaltung
{
    internal class Schulklasse:Schueler
    {
        private List<Schueler> liSchueler;

        public Schulklasse()
        {
            liSchueler = new List<Schueler>();
        }



        public int AnzahlSchueler { get { return liSchueler.Count; } }

        public void AddSchueler(string aName, string aVorname, string aStrasse, string aHNr, string aPLZ, string aOrt, string aTelNr, DateTime aGebDatum)
        {
                        Schueler aSchueler = new Schueler(aName, aVorname, aStrasse, aHNr, aPLZ, aOrt, aTelNr, aGebDatum);
            liSchueler.Add(aSchueler);
        }

        public void DeleteSchueler(Schueler aSchueler)
        {
            if (liSchueler.Contains(aSchueler))
            {
                liSchueler.Remove(aSchueler);
            }
        }

        public void DeleteSchueler(int iIndex)
        {
            if (iIndex >= 0 && iIndex < liSchueler.Count)
            {
                liSchueler.RemoveAt(iIndex);
            }
        }

        public Schueler GetSchueler(int iIndex)
        {   if (iIndex >= 0 && iIndex < liSchueler.Count)
            {
                return liSchueler[iIndex];
            }
            else
            {
                return null;
            }
        }
    }
}
