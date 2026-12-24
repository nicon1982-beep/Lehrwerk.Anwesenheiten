
namespace Lehrwerk.Anwesenheiten
{
    partial class MainForm
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.lstTeilnehmer = new System.Windows.Forms.ListBox();
            this.btnNeu = new System.Windows.Forms.Button();
            this.btnLoeschen = new System.Windows.Forms.Button();
            this.btnSpeichern = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtKursnummer = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnUebernehmen = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtKursName = new System.Windows.Forms.TextBox();
            this.btnPdf = new System.Windows.Forms.Button();
            this.btnPdfAlle = new System.Windows.Forms.Button();
            this.dgvMonat = new System.Windows.Forms.DataGridView();
            this.colDatum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWochentag = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.cmbMonat = new System.Windows.Forms.ComboBox();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.picBytey = new System.Windows.Forms.PictureBox();
            this.lblTitel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMonat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBytey)).BeginInit();
            this.SuspendLayout();
            // 
            // lstTeilnehmer
            // 
            this.lstTeilnehmer.FormattingEnabled = true;
            this.lstTeilnehmer.Location = new System.Drawing.Point(12, 104);
            this.lstTeilnehmer.Name = "lstTeilnehmer";
            this.lstTeilnehmer.Size = new System.Drawing.Size(120, 186);
            this.lstTeilnehmer.TabIndex = 0;
            this.lstTeilnehmer.SelectedIndexChanged += new System.EventHandler(this.lstTeilnehmer_SelectedIndexChanged);
            // 
            // btnNeu
            // 
            this.btnNeu.Location = new System.Drawing.Point(12, 296);
            this.btnNeu.Name = "btnNeu";
            this.btnNeu.Size = new System.Drawing.Size(75, 23);
            this.btnNeu.TabIndex = 1;
            this.btnNeu.Text = "Neu";
            this.btnNeu.UseVisualStyleBackColor = true;
            this.btnNeu.Click += new System.EventHandler(this.btnNeu_Click);
            // 
            // btnLoeschen
            // 
            this.btnLoeschen.Location = new System.Drawing.Point(98, 296);
            this.btnLoeschen.Name = "btnLoeschen";
            this.btnLoeschen.Size = new System.Drawing.Size(75, 23);
            this.btnLoeschen.TabIndex = 2;
            this.btnLoeschen.Text = "Löschen";
            this.btnLoeschen.UseVisualStyleBackColor = true;
            this.btnLoeschen.Click += new System.EventHandler(this.btnLoeschen_Click);
            // 
            // btnSpeichern
            // 
            this.btnSpeichern.Location = new System.Drawing.Point(179, 296);
            this.btnSpeichern.Name = "btnSpeichern";
            this.btnSpeichern.Size = new System.Drawing.Size(75, 23);
            this.btnSpeichern.TabIndex = 3;
            this.btnSpeichern.Text = "Speichern";
            this.btnSpeichern.UseVisualStyleBackColor = true;
            this.btnSpeichern.Click += new System.EventHandler(this.btnSpeichern_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(138, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Name";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(138, 120);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(236, 20);
            this.txtName.TabIndex = 6;
            // 
            // txtKursnummer
            // 
            this.txtKursnummer.Location = new System.Drawing.Point(138, 159);
            this.txtKursnummer.Name = "txtKursnummer";
            this.txtKursnummer.Size = new System.Drawing.Size(236, 20);
            this.txtKursnummer.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(138, 143);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = " Kursnummer";
            // 
            // btnUebernehmen
            // 
            this.btnUebernehmen.Location = new System.Drawing.Point(138, 228);
            this.btnUebernehmen.Name = "btnUebernehmen";
            this.btnUebernehmen.Size = new System.Drawing.Size(75, 23);
            this.btnUebernehmen.TabIndex = 9;
            this.btnUebernehmen.Text = "Übernehmen";
            this.btnUebernehmen.UseVisualStyleBackColor = true;
            this.btnUebernehmen.Click += new System.EventHandler(this.btnUebernehmen_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(139, 186);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 13);
            this.label1.TabIndex = 11;
            this.label1.Text = "Kursname";
            // 
            // txtKursName
            // 
            this.txtKursName.Location = new System.Drawing.Point(138, 202);
            this.txtKursName.Name = "txtKursName";
            this.txtKursName.Size = new System.Drawing.Size(236, 20);
            this.txtKursName.TabIndex = 10;
            // 
            // btnPdf
            // 
            this.btnPdf.Location = new System.Drawing.Point(12, 911);
            this.btnPdf.Name = "btnPdf";
            this.btnPdf.Size = new System.Drawing.Size(97, 46);
            this.btnPdf.TabIndex = 12;
            this.btnPdf.Text = " PDF erstellen";
            this.btnPdf.UseVisualStyleBackColor = true;
            this.btnPdf.Click += new System.EventHandler(this.btnPdf_Click);
            // 
            // btnPdfAlle
            // 
            this.btnPdfAlle.Location = new System.Drawing.Point(277, 911);
            this.btnPdfAlle.Name = "btnPdfAlle";
            this.btnPdfAlle.Size = new System.Drawing.Size(97, 46);
            this.btnPdfAlle.TabIndex = 13;
            this.btnPdfAlle.Text = "Alle PDFs";
            this.btnPdfAlle.UseVisualStyleBackColor = true;
            this.btnPdfAlle.Click += new System.EventHandler(this.btnPdfAlle_Click);
            // 
            // dgvMonat
            // 
            this.dgvMonat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMonat.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDatum,
            this.colWochentag,
            this.colStatus});
            this.dgvMonat.Location = new System.Drawing.Point(12, 352);
            this.dgvMonat.Name = "dgvMonat";
            this.dgvMonat.Size = new System.Drawing.Size(362, 553);
            this.dgvMonat.TabIndex = 3;
            // 
            // colDatum
            // 
            this.colDatum.HeaderText = "Datum";
            this.colDatum.Name = "colDatum";
            // 
            // colWochentag
            // 
            this.colWochentag.HeaderText = "Wochentag";
            this.colWochentag.Name = "colWochentag";
            // 
            // colStatus
            // 
            this.colStatus.HeaderText = "Status";
            this.colStatus.Items.AddRange(new object[] {
            "Anwesend",
            "Urlaub",
            "Krank",
            "Feiertag"});
            this.colStatus.Name = "colStatus";
            // 
            // cmbMonat
            // 
            this.cmbMonat.FormattingEnabled = true;
            this.cmbMonat.Location = new System.Drawing.Point(133, 325);
            this.cmbMonat.Name = "cmbMonat";
            this.cmbMonat.Size = new System.Drawing.Size(121, 21);
            this.cmbMonat.TabIndex = 4;
            this.cmbMonat.SelectedIndexChanged += new System.EventHandler(this.cmbMonat_SelectedIndexChanged);
            // 
            // picLogo
            // 
            this.picLogo.Image = ((System.Drawing.Image)(resources.GetObject("picLogo.Image")));
            this.picLogo.Location = new System.Drawing.Point(12, 9);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(120, 61);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picLogo.TabIndex = 14;
            this.picLogo.TabStop = false;
            // 
            // picBytey
            // 
            this.picBytey.Image = ((System.Drawing.Image)(resources.GetObject("picBytey.Image")));
            this.picBytey.Location = new System.Drawing.Point(260, 238);
            this.picBytey.Name = "picBytey";
            this.picBytey.Size = new System.Drawing.Size(114, 108);
            this.picBytey.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picBytey.TabIndex = 15;
            this.picBytey.TabStop = false;
            // 
            // lblTitel
            // 
            this.lblTitel.AutoSize = true;
            this.lblTitel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitel.Location = new System.Drawing.Point(129, 9);
            this.lblTitel.Name = "lblTitel";
            this.lblTitel.Size = new System.Drawing.Size(215, 20);
            this.lblTitel.TabIndex = 16;
            this.lblTitel.Text = "Lehrwerk Anwesenheitslisten";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(393, 963);
            this.Controls.Add(this.lblTitel);
            this.Controls.Add(this.picBytey);
            this.Controls.Add(this.picLogo);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvMonat);
            this.Controls.Add(this.txtKursName);
            this.Controls.Add(this.cmbMonat);
            this.Controls.Add(this.btnUebernehmen);
            this.Controls.Add(this.btnPdfAlle);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnPdf);
            this.Controls.Add(this.txtKursnummer);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.btnNeu);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnLoeschen);
            this.Controls.Add(this.lstTeilnehmer);
            this.Controls.Add(this.btnSpeichern);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.Text = "Anwesenheiten";
            ((System.ComponentModel.ISupportInitialize)(this.dgvMonat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picBytey)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lstTeilnehmer;
        private System.Windows.Forms.Button btnNeu;
        private System.Windows.Forms.Button btnLoeschen;
        private System.Windows.Forms.Button btnSpeichern;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtKursnummer;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnUebernehmen;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtKursName;
        private System.Windows.Forms.Button btnPdf;
        private System.Windows.Forms.Button btnPdfAlle;
        private System.Windows.Forms.DataGridView dgvMonat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDatum;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWochentag;
        private System.Windows.Forms.DataGridViewComboBoxColumn colStatus;
        private System.Windows.Forms.ComboBox cmbMonat;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.PictureBox picBytey;
        private System.Windows.Forms.Label lblTitel;
    }
}

