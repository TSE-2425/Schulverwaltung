using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Schulverwaltung
{
    public partial class Form1 : Form
    {
        Schulklasse TSE2 = new Schulklasse();

        public Form1()
        {
            InitializeComponent();

        }


        private void ShowList()
        {
            for(int i = 0; i < TSE2.AnzahlSchueler; i++)
            {
                string StrHNr = Convert.ToString(TSE2.GetSchueler(i).Strasse) + " " + Convert.ToString(TSE2.GetSchueler(i).Hausnummer);
                ListViewItem locLvwItem = new ListViewItem(TSE2.GetSchueler(i).Name);
                locLvwItem.SubItems.Add(TSE2.GetSchueler(i).Vorname);
                locLvwItem.SubItems.Add(StrHNr);
                locLvwItem.SubItems.Add(TSE2.GetSchueler(i).PLZ);
                locLvwItem.SubItems.Add(TSE2.GetSchueler(i).Ort);
                locLvwItem.SubItems.Add(TSE2.GetSchueler(i).Telefon);
                locLvwItem.SubItems.Add(TSE2.GetSchueler(i).GebDatum.ToShortDateString());

                Klasse.Items.Add(locLvwItem);
            }
                
        }

        private void ShowList2() //Deschnervariante
        {
            Klasse.Items.Clear();
            for(int i = 0; i < TSE2.AnzahlSchueler; i++)
            { 
                Schueler EinSchueler = TSE2.GetSchueler(i);
                ListViewItem lwItem = new ListViewItem(EinSchueler.Name);
                lwItem.SubItems.Add(EinSchueler.Vorname);
                lwItem.SubItems.Add(EinSchueler.Strasse + " " + EinSchueler.Hausnummer);
                lwItem.SubItems.Add(EinSchueler.PLZ);
                lwItem.SubItems.Add(EinSchueler.Ort);
                lwItem.SubItems.Add(EinSchueler.Telefon);
                lwItem.SubItems.Add(EinSchueler.GebDatum.ToShortDateString());
                Klasse.Items.Add(lwItem);
            }
        }

        private void liwSchueler_Click()
        {
            if (Klasse.SelectedItems.Count == 0) return;
            tbName.Text = Klasse.SelectedItems[0].Text;
            tbVorname.Text = Klasse.SelectedItems[0].SubItems[1].Text;
            string[] Strasse = Klasse.SelectedItems[0].SubItems[2].Text.Split(' ');
            tbStrasse.Text = Strasse[0];
            tbHNr.Text = Strasse[1];
            tbPLZ.Text = Klasse.SelectedItems[0].SubItems[3].Text;
            tbOrt.Text = Klasse.SelectedItems[0].SubItems[4].Text;
            tbTelefonNr.Text = Klasse.SelectedItems[0].SubItems[5].Text;
            tbGebDatum.Text = Klasse.SelectedItems[0].SubItems[6].Text;
        }


        private void bnSchuelerLoeschen_Click(object sender, EventArgs e)
        {
            if (Klasse.SelectedItems.Count == 0) return;
            int iIndex = Klasse.SelectedIndices[0];
            TSE2.DeleteSchueler(iIndex);

            Klasse.Items.Clear();
            ShowList();
        }

        private void bnDatenUebernehmen_Click(object sender, EventArgs e)
        {
            if (Klasse.SelectedItems.Count == 0) return;
            int iIndex = Klasse.SelectedIndices[0];
            TSE2.DeleteSchueler(iIndex);


            string sName = tbName.Text;
            string sVorname = tbVorname.Text;
            string sStrasse = tbStrasse.Text;
            string sHNr = tbHNr.Text;
            string sPLZ = tbPLZ.Text;
            string sOrt = tbOrt.Text;
            string sTelefon = tbTelefonNr.Text;
            DateTime dtGebDatum = DateTime.Parse(tbGebDatum.Text);

            TSE2.AddSchueler(sName, sVorname, sStrasse, sHNr, sPLZ, sOrt, sTelefon, dtGebDatum);


            Klasse.Items.Clear();
            ShowList();
        }

        private void bnSchuelerAnlegen_Click(object sender, EventArgs e)
        {
            string sName = tbName.Text;
            string sVorname = tbVorname.Text;
            string sStrasse = tbStrasse.Text;
            string sHNr = tbHNr.Text;
            string sPLZ = tbPLZ.Text;
            string sOrt = tbOrt.Text;
            string sTelefon = tbTelefonNr.Text;
            DateTime dtGebDatum = DateTime.Parse(tbGebDatum.Text);

            TSE2.AddSchueler(sName, sVorname, sStrasse, sHNr, sPLZ, sOrt, sTelefon, dtGebDatum);
            

            Klasse.Items.Clear();
            ShowList();
        }

        private void Klasse_SelectedIndexChanged(object sender, EventArgs e)
        {
            liwSchueler_Click();  
        }
    }
}
