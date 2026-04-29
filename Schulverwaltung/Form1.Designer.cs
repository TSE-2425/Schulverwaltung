namespace Schulverwaltung
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.bnSchuelerLoeschen = new System.Windows.Forms.Button();
            this.Klasse = new System.Windows.Forms.ListView();
            this.liName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.liVorname = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.liStrasseHNr = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.liPLZ = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.liOrt = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.liTelefonNr = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.liGebDatum = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.bnDatenUebernehmen = new System.Windows.Forms.Button();
            this.bnSchuelerAnlegen = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.tbName = new System.Windows.Forms.TextBox();
            this.tbVorname = new System.Windows.Forms.TextBox();
            this.tbStrasse = new System.Windows.Forms.TextBox();
            this.tbHNr = new System.Windows.Forms.TextBox();
            this.tbPLZ = new System.Windows.Forms.TextBox();
            this.tbOrt = new System.Windows.Forms.TextBox();
            this.tbTelefonNr = new System.Windows.Forms.TextBox();
            this.tbGebDatum = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // bnSchuelerLoeschen
            // 
            this.bnSchuelerLoeschen.Location = new System.Drawing.Point(820, 87);
            this.bnSchuelerLoeschen.Name = "bnSchuelerLoeschen";
            this.bnSchuelerLoeschen.Size = new System.Drawing.Size(277, 70);
            this.bnSchuelerLoeschen.TabIndex = 0;
            this.bnSchuelerLoeschen.Text = "Schüler löschen";
            this.bnSchuelerLoeschen.UseVisualStyleBackColor = true;
            this.bnSchuelerLoeschen.Click += new System.EventHandler(this.bnSchuelerLoeschen_Click);
            // 
            // Klasse
            // 
            this.Klasse.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.liName,
            this.liVorname,
            this.liStrasseHNr,
            this.liPLZ,
            this.liOrt,
            this.liTelefonNr,
            this.liGebDatum});
            this.Klasse.FullRowSelect = true;
            this.Klasse.GridLines = true;
            this.Klasse.HideSelection = false;
            this.Klasse.Location = new System.Drawing.Point(40, 573);
            this.Klasse.MultiSelect = false;
            this.Klasse.Name = "Klasse";
            this.Klasse.Size = new System.Drawing.Size(1410, 402);
            this.Klasse.TabIndex = 1;
            this.Klasse.UseCompatibleStateImageBehavior = false;
            this.Klasse.View = System.Windows.Forms.View.Details;
            this.Klasse.SelectedIndexChanged += new System.EventHandler(this.Klasse_SelectedIndexChanged);
            // 
            // liName
            // 
            this.liName.Text = "Name";
            this.liName.Width = 100;
            // 
            // liVorname
            // 
            this.liVorname.Text = "Vorname";
            this.liVorname.Width = 100;
            // 
            // liStrasseHNr
            // 
            this.liStrasseHNr.Text = "Straße/HNr";
            this.liStrasseHNr.Width = 100;
            // 
            // liPLZ
            // 
            this.liPLZ.Text = "PLZ";
            this.liPLZ.Width = 100;
            // 
            // liOrt
            // 
            this.liOrt.Text = "Ort";
            this.liOrt.Width = 100;
            // 
            // liTelefonNr
            // 
            this.liTelefonNr.Text = "TelefonNr";
            this.liTelefonNr.Width = 100;
            // 
            // liGebDatum
            // 
            this.liGebDatum.Text = "Geb.-Datum";
            this.liGebDatum.Width = 100;
            // 
            // bnDatenUebernehmen
            // 
            this.bnDatenUebernehmen.Location = new System.Drawing.Point(820, 280);
            this.bnDatenUebernehmen.Name = "bnDatenUebernehmen";
            this.bnDatenUebernehmen.Size = new System.Drawing.Size(277, 70);
            this.bnDatenUebernehmen.TabIndex = 2;
            this.bnDatenUebernehmen.Text = "Daten übernehmen";
            this.bnDatenUebernehmen.UseVisualStyleBackColor = true;
            this.bnDatenUebernehmen.Click += new System.EventHandler(this.bnDatenUebernehmen_Click);
            // 
            // bnSchuelerAnlegen
            // 
            this.bnSchuelerAnlegen.Location = new System.Drawing.Point(820, 468);
            this.bnSchuelerAnlegen.Name = "bnSchuelerAnlegen";
            this.bnSchuelerAnlegen.Size = new System.Drawing.Size(277, 70);
            this.bnSchuelerAnlegen.TabIndex = 3;
            this.bnSchuelerAnlegen.Text = "Neuen Schüler anlegen";
            this.bnSchuelerAnlegen.UseVisualStyleBackColor = true;
            this.bnSchuelerAnlegen.Click += new System.EventHandler(this.bnSchuelerAnlegen_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(247, 25);
            this.label1.TabIndex = 4;
            this.label1.Text = "Schülerdaten bearbeiten";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(64, 94);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 25);
            this.label2.TabIndex = 5;
            this.label2.Text = "Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(64, 153);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 25);
            this.label3.TabIndex = 6;
            this.label3.Text = "Vorname";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(64, 210);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 25);
            this.label4.TabIndex = 7;
            this.label4.Text = "Straße";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(64, 268);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(49, 25);
            this.label5.TabIndex = 8;
            this.label5.Text = "HNr";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(64, 325);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 25);
            this.label6.TabIndex = 9;
            this.label6.Text = "PLZ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(64, 386);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(41, 25);
            this.label7.TabIndex = 10;
            this.label7.Text = "Ort";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(64, 451);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(106, 25);
            this.label8.TabIndex = 11;
            this.label8.Text = "TelefonNr";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(64, 510);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(121, 25);
            this.label9.TabIndex = 12;
            this.label9.Text = "Geb-Datum";
            // 
            // tbName
            // 
            this.tbName.Location = new System.Drawing.Point(360, 91);
            this.tbName.Name = "tbName";
            this.tbName.Size = new System.Drawing.Size(301, 31);
            this.tbName.TabIndex = 13;
            this.tbName.Text = "Brexl";
            // 
            // tbVorname
            // 
            this.tbVorname.Location = new System.Drawing.Point(360, 150);
            this.tbVorname.Name = "tbVorname";
            this.tbVorname.Size = new System.Drawing.Size(301, 31);
            this.tbVorname.TabIndex = 14;
            this.tbVorname.Text = "Moritz";
            // 
            // tbStrasse
            // 
            this.tbStrasse.Location = new System.Drawing.Point(360, 207);
            this.tbStrasse.Name = "tbStrasse";
            this.tbStrasse.Size = new System.Drawing.Size(301, 31);
            this.tbStrasse.TabIndex = 15;
            this.tbStrasse.Text = "Hofstraße";
            // 
            // tbHNr
            // 
            this.tbHNr.Location = new System.Drawing.Point(360, 265);
            this.tbHNr.Name = "tbHNr";
            this.tbHNr.Size = new System.Drawing.Size(301, 31);
            this.tbHNr.TabIndex = 16;
            this.tbHNr.Text = "3";
            // 
            // tbPLZ
            // 
            this.tbPLZ.Location = new System.Drawing.Point(360, 322);
            this.tbPLZ.Name = "tbPLZ";
            this.tbPLZ.Size = new System.Drawing.Size(301, 31);
            this.tbPLZ.TabIndex = 17;
            this.tbPLZ.Text = "97267";
            // 
            // tbOrt
            // 
            this.tbOrt.Location = new System.Drawing.Point(360, 383);
            this.tbOrt.Name = "tbOrt";
            this.tbOrt.Size = new System.Drawing.Size(301, 31);
            this.tbOrt.TabIndex = 18;
            this.tbOrt.Text = "Himmelstadt";
            // 
            // tbTelefonNr
            // 
            this.tbTelefonNr.Location = new System.Drawing.Point(360, 448);
            this.tbTelefonNr.Name = "tbTelefonNr";
            this.tbTelefonNr.Size = new System.Drawing.Size(301, 31);
            this.tbTelefonNr.TabIndex = 19;
            this.tbTelefonNr.Text = "0151/28274697";
            // 
            // tbGebDatum
            // 
            this.tbGebDatum.Location = new System.Drawing.Point(360, 507);
            this.tbGebDatum.Name = "tbGebDatum";
            this.tbGebDatum.Size = new System.Drawing.Size(301, 31);
            this.tbGebDatum.TabIndex = 20;
            this.tbGebDatum.Text = "21.12.1995";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2177, 1032);
            this.Controls.Add(this.tbGebDatum);
            this.Controls.Add(this.tbTelefonNr);
            this.Controls.Add(this.tbOrt);
            this.Controls.Add(this.tbPLZ);
            this.Controls.Add(this.tbHNr);
            this.Controls.Add(this.tbStrasse);
            this.Controls.Add(this.tbVorname);
            this.Controls.Add(this.tbName);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.bnSchuelerAnlegen);
            this.Controls.Add(this.bnDatenUebernehmen);
            this.Controls.Add(this.Klasse);
            this.Controls.Add(this.bnSchuelerLoeschen);
            this.Name = "Form1";
            this.Text = "Form1";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button bnSchuelerLoeschen;
        private System.Windows.Forms.ListView Klasse;
        private System.Windows.Forms.ColumnHeader liName;
        private System.Windows.Forms.ColumnHeader liVorname;
        private System.Windows.Forms.ColumnHeader liStrasseHNr;
        private System.Windows.Forms.ColumnHeader liPLZ;
        private System.Windows.Forms.ColumnHeader liOrt;
        private System.Windows.Forms.ColumnHeader liTelefonNr;
        private System.Windows.Forms.ColumnHeader liGebDatum;
        private System.Windows.Forms.Button bnDatenUebernehmen;
        private System.Windows.Forms.Button bnSchuelerAnlegen;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox tbName;
        private System.Windows.Forms.TextBox tbVorname;
        private System.Windows.Forms.TextBox tbStrasse;
        private System.Windows.Forms.TextBox tbHNr;
        private System.Windows.Forms.TextBox tbPLZ;
        private System.Windows.Forms.TextBox tbOrt;
        private System.Windows.Forms.TextBox tbTelefonNr;
        private System.Windows.Forms.TextBox tbGebDatum;
    }
}

