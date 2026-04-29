using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Schulverwaltung
{
    internal class Schueler
    {
        private string sName;
        public string Name { get { return sName; } set { sName = value; } }


        private string sVorname;
        public string Vorname { get { return sVorname; } set { sVorname = value; } }


        private string sStrasse;
        public string Strasse { get { return sStrasse; } set { sStrasse = value; } }   
        

        private string sHNr;
        public string Hausnummer { get { return sHNr; } set { sHNr = value; } }


        private string sPLZ;
        public string PLZ { get { return sPLZ; } set { sPLZ = value; } }


        private string sOrt;
        public string Ort { get { return sOrt; } set { sOrt = value; } }


        private string sTelefon;
        public string Telefon { get { return sTelefon; } set { sTelefon = value; } }


        private DateTime dtGebDatum;
        public DateTime GebDatum { get { return dtGebDatum; } set { dtGebDatum = value; } }



        //Konstruktor
        public Schueler() { }
        public Schueler(string aName, string aVorname, string aStrasse, string aHNr, string aPLZ, string aOrt, string aTelefon, DateTime aGebDatum)
        {
            this.sName = aName;
            this.sVorname = aVorname;
            this.sStrasse = aStrasse;
            this.sHNr = aHNr;
            this.sPLZ = aPLZ;
            this.sOrt = aOrt;
            this.sTelefon = aTelefon;
            this.dtGebDatum = aGebDatum;
        }
    }
}
