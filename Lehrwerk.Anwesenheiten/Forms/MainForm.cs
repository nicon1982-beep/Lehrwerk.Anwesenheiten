using Lehrwerk.Anwesenheiten.Models;
using Lehrwerk.Anwesenheiten.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Lehrwerk.Anwesenheiten
{
    public partial class MainForm : Form
    {
        private List<Teilnehmer> _teilnehmer;
        private JsonService _jsonService;
        public MainForm()
        {
            InitializeComponent();
            this.Text = "Lehrwerk Anwesenheitslisten";
            lblTitel.ForeColor = Color.FromArgb(135, 22, 35);
            lblTitel.Font = new Font("Segoe UI", 14, FontStyle.Bold);

            dgvMonat.EnableHeadersVisualStyles = false;

            dgvMonat.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(135, 22, 35);

            dgvMonat.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvMonat.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            Color lehrwerkRot = Color.FromArgb(135, 22, 35);
            btnPdf.BackColor = lehrwerkRot;
            btnPdf.ForeColor = Color.White;

            btnPdfAlle.BackColor = lehrwerkRot;
            btnPdfAlle.ForeColor = Color.White;

            btnSpeichern.BackColor = lehrwerkRot;
            btnSpeichern.ForeColor = Color.White;

            btnNeu.BackColor = lehrwerkRot;
            btnNeu.ForeColor = Color.White;

            btnLoeschen.BackColor = lehrwerkRot;
            btnLoeschen.ForeColor = Color.White;

            btnUebernehmen.BackColor = lehrwerkRot;
            btnUebernehmen.ForeColor = Color.White;

            _jsonService = new JsonService();
            _teilnehmer = _jsonService.LadeTeilnehmer();

            lstTeilnehmer.DataSource = _teilnehmer;
            lstTeilnehmer.DisplayMember = "Name";

            colStatus.DataSource =
                Enum.GetNames(typeof(StatusTyp));

            MonateLaden();
        }

        private int NeueId()
        {
            if (_teilnehmer.Count == 0)
            {
                return 1;
            }

            return _teilnehmer.Max(t => t.Id) + 1;
        }

        private void TeilnehmerListeAktualisieren()
        {
            lstTeilnehmer.DataSource = null;
            lstTeilnehmer.DataSource = _teilnehmer;
            lstTeilnehmer.DisplayMember = "Name";
        }

        private void btnNeu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Bitte einen Namen eingeben.");
                return;
            }
            else
            {
                _teilnehmer.Add(new Teilnehmer()
                {
                    Id = NeueId(),
                    Name = txtName.Text,
                    Kursnummer = txtKursnummer.Text,
                    KursName = txtKursName.Text
                });
            }


            TeilnehmerListeAktualisieren();
        }

        private void btnSpeichern_Click(object sender, EventArgs e)
        {
            _jsonService.SpeichereTeilnehmer(_teilnehmer);

            MessageBox.Show("Daten gespeichert.");
        }

        private void btnLoeschen_Click(object sender, EventArgs e)
        {
            if (lstTeilnehmer.SelectedItem == null)
                return;

            Teilnehmer teilnehmer = (Teilnehmer)lstTeilnehmer.SelectedItem;

            _teilnehmer.Remove(teilnehmer);

            TeilnehmerListeAktualisieren();
        }

        private void btnUebernehmen_Click(object sender, EventArgs e)
        {
            if (lstTeilnehmer.SelectedItem == null)
                return;

            Teilnehmer t = (Teilnehmer)lstTeilnehmer.SelectedItem;

            t.Name = txtName.Text;
            t.Kursnummer = txtKursnummer.Text;
            t.KursName = txtKursName.Text;

            TeilnehmerListeAktualisieren();
        }

        private void lstTeilnehmer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstTeilnehmer.SelectedItem == null)
                return;

            Teilnehmer t = (Teilnehmer)lstTeilnehmer.SelectedItem;

            txtName.Text = t.Name;
            txtKursnummer.Text = t.Kursnummer;
            txtKursName.Text = t.KursName;
        }

        private List<DateTime> ErzeugeWerktage(int monat, int jahr)
        {
            List<DateTime> werktage = new List<DateTime>();

            int tageImMonat = DateTime.DaysInMonth(jahr, monat);

            for (int tag = 1; tag <= tageImMonat; tag++)
            {
                DateTime datum = new DateTime(jahr, monat, tag);

                if (datum.DayOfWeek != DayOfWeek.Saturday &&
                    datum.DayOfWeek != DayOfWeek.Sunday)
                {
                    werktage.Add(datum);
                }
            }

            return werktage;
        }

        private void MonatAnzeigen()
        {
            if (cmbMonat.SelectedItem == null)
                return;

            MonatsEintrag monat =
                (MonatsEintrag)cmbMonat.SelectedItem;

            dgvMonat.Rows.Clear();

            List<DateTime> werktage =
                ErzeugeWerktage(
                    monat.Monat,
                    monat.Jahr);

            foreach (DateTime tag in werktage)
            {
                dgvMonat.Rows.Add(
                    tag.ToString("dd.MM.yyyy"),
                    tag.ToString("dddd"),
                    StatusTyp.Anwesend.ToString()
                );
            }
        }
        private void MonateLaden()
        {
            for (int jahr = DateTime.Now.Year - 1;
                 jahr <= DateTime.Now.Year + 2;
                 jahr++)
            {
                for (int monat = 1; monat <= 12; monat++)
                {
                    cmbMonat.Items.Add(
                        new MonatsEintrag()
                        {
                            Monat = monat,
                            Jahr = jahr
                        });
                }
            }

            for (int i = 0; i < cmbMonat.Items.Count; i++)
            {
                MonatsEintrag eintrag =
                    (MonatsEintrag)cmbMonat.Items[i];

                if (eintrag.Monat == DateTime.Today.Month &&
                    eintrag.Jahr == DateTime.Today.Year)
                {
                    cmbMonat.SelectedIndex = i;
                    break;
                }
            }
        }

        private void cmbMonat_SelectedIndexChanged(object sender, EventArgs e)
        {
            MonatAnzeigen();
        }

        private void btnPdf_Click(object sender, EventArgs e)
        {
            Teilnehmer teilnehmer =
                (Teilnehmer)lstTeilnehmer.SelectedItem;

            if (teilnehmer == null)
            {
                MessageBox.Show("Bitte einen Teilnehmer auswählen.");
                return;
            }

            MonatsEintrag monat =
                (MonatsEintrag)cmbMonat.SelectedItem;

            List<(string Datum,
                  string Wochentag,
                  string Status)> daten =
                new List<(string, string, string)>();

            foreach (DataGridViewRow row in dgvMonat.Rows)
            {
                if (row.IsNewRow)
                    continue;

                daten.Add(
                (
                    row.Cells[0].Value?.ToString() ?? "",
                    row.Cells[1].Value?.ToString() ?? "",
                    row.Cells[2].Value?.ToString() ?? ""
                ));
            }

            PdfService pdf = new PdfService();

            pdf.ErzeugePdf(
                teilnehmer,
                monat.ToString(),
                daten);

            MessageBox.Show("PDF erzeugt.");
        }

        private void btnPdfAlle_Click(object sender, EventArgs e)
        {
            MonatsEintrag monat =
                (MonatsEintrag)cmbMonat.SelectedItem;

            List<(string Datum,
                  string Wochentag,
                  string Status)> daten =
                new List<(string, string, string)>();

            foreach (DataGridViewRow row in dgvMonat.Rows)
            {
                if (row.IsNewRow)
                    continue;

                daten.Add(
                (
                    row.Cells[0].Value?.ToString() ?? "",
                    row.Cells[1].Value?.ToString() ?? "",
                    row.Cells[2].Value?.ToString() ?? ""
                ));
            }

            PdfService pdf = new PdfService();

            pdf.ErzeugePdfAlle(
                _teilnehmer,
                monat.ToString(),
                daten);

            MessageBox.Show("Sammel-PDF erzeugt.");
        }
    }
}
