using Lehrwerk.Anwesenheiten.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace Lehrwerk.Anwesenheiten.Services
{
    public class PdfService
    {
        private static byte[] LadeBildressource(string name)
        {
            var resources = new ComponentResourceManager(typeof(MainForm));
            var image = resources.GetObject(name) as Image;

            if (image == null)
            {
                throw new InvalidOperationException($"Die Bildressource '{name}' wurde nicht gefunden.");
            }

            using (var stream = new MemoryStream())
            {
                image.Save(stream, ImageFormat.Png);
                return stream.ToArray();
            }
        }

        public void ErzeugePdf(
            Teilnehmer teilnehmer,
            string monat,
            List<(string Datum, string Wochentag, string Status)> daten)
        {
            byte[] logo = LadeBildressource("picLogo.Image");
            byte[] bytey = LadeBildressource("picBytey.Image");

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.MarginLeft(60);
                    page.MarginRight(20);
                    page.MarginTop(20);
                    page.MarginBottom(20);

                    page.Header()
                       .Row(row =>
                       {
                           row.ConstantItem(120)
                              .Height(40)
                              .Image(logo);

                           row.RelativeItem()
                              .AlignMiddle()
                              .AlignCenter()
                              .Text("Anwesenheitsliste")
                              .FontSize(18)
                              .Bold();
                       });
                    page.Content()
                        .Column(col =>
                        {
                            col.Item().PaddingTop(15);
                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(100);
                                    columns.RelativeColumn();
                                });

                                void Zeile(string label, string wert)
                                {
                                    table.Cell()
                                        .Border(1)
                                        .Background(Colors.Grey.Lighten2)
                                        .Padding(3)
                                        .Text(label)
                                        .Bold();

                                    table.Cell()
                                        .Border(1)
                                        .Padding(3)
                                        .Text(wert);
                                }


                                Zeile("Teilnehmer", teilnehmer.Name);
                                Zeile("Kursnummer", teilnehmer.Kursnummer);
                                Zeile("Kursname", teilnehmer.KursName);
                                Zeile("Monat", monat);
                            });

                            col.Item().PaddingBottom(30);

                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(80);   // Datum
                                    columns.ConstantColumn(120);  // Wochentag
                                    columns.RelativeColumn();     // Gekommen
                                    columns.RelativeColumn();     // Gegangen
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Border(1)
                                        .Background(Colors.Grey.Lighten2)
                                        .Padding(5)
                                        .Text("Datum").Bold();

                                    header.Cell().Border(1)
                                        .Background(Colors.Grey.Lighten2)
                                        .Padding(5)
                                        .Text("Wochentag").Bold();

                                    header.Cell().Border(1)
                                        .Background(Colors.Grey.Lighten2)
                                        .Padding(5)
                                        .Text("Gekommen").Bold();

                                    header.Cell().Border(1)
                                        .Background(Colors.Grey.Lighten2)
                                        .Padding(5)
                                        .Text("Gegangen").Bold();
                                });

                                foreach (var zeile in daten)
                                {
                                    string gekommen = "";
                                    string gegangen = "";

                                    if (zeile.Status != "Anwesend")
                                    {
                                        gekommen = zeile.Status;
                                    }

                                    DateTime datum = DateTime.Parse(zeile.Datum);

                                    int unten = datum.DayOfWeek == DayOfWeek.Friday
                                        ? 3
                                        : 1;

                                    table.Cell()
    .BorderTop(1)
    .BorderLeft(1)
    .BorderRight(1)
    .BorderBottom(unten)
    .Padding(3)
    .Text(zeile.Datum);

                                    table.Cell()
    .BorderTop(1)
    .BorderLeft(1)
    .BorderRight(1)
    .BorderBottom(unten)
    .Padding(3)
    .Text(zeile.Wochentag);

                                    table.Cell()
                                        .BorderTop(1)
                                        .BorderLeft(1)
                                        .BorderRight(1)
                                        .BorderBottom(unten)
                                        .Padding(3)
                                        .AlignCenter()
                                        .Text(gekommen);

                                    table.Cell()
                                        .BorderTop(1)
                                        .BorderLeft(1)
                                        .BorderRight(1)
                                        .BorderBottom(unten)
                                        .Padding(3)
                                        .AlignCenter()
                                        .Text(gegangen);

                                }
                            });
                        });
                    page.Footer()
    .AlignRight()
    .Width(50)
    .Image(bytey);
                });
            })
            .GeneratePdf("Anwesenheitsliste.pdf");
            System.Diagnostics.Process.Start(
    new System.Diagnostics.ProcessStartInfo
    {
        FileName = "Anwesenheitsliste.pdf",
        UseShellExecute = true
    });

        }
        public void ErzeugePdfAlle(
    List<Teilnehmer> teilnehmerListe,
    string monat,
    List<(string Datum, string Wochentag, string Status)> daten)
        {
            byte[] logo = LadeBildressource("picLogo.Image");
            byte[] bytey = LadeBildressource("picBytey.Image");

            Document.Create(container =>
            {
                foreach (var teilnehmer in teilnehmerListe)
                {
                    container.Page(page =>
                    {
                        page.MarginLeft(60);
                        page.MarginRight(20);
                        page.MarginTop(20);
                        page.MarginBottom(20);

                        page.Header()
                           .Row(row =>
                           {
                               row.ConstantItem(120)
                                  .Height(40)
                                  .Image(logo);

                               row.RelativeItem()
                                  .AlignMiddle()
                                  .AlignCenter()
                                  .Text("Anwesenheitsliste")
                                  .FontSize(18)
                                  .Bold();
                           });
                        page.Content()
                            .Column(col =>
                            {
                                col.Item().PaddingTop(15);
                                col.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.ConstantColumn(100);
                                        columns.RelativeColumn();
                                    });

                                    void Zeile(string label, string wert)
                                    {
                                        table.Cell()
                                            .Border(1)
                                            .Background(Colors.Grey.Lighten2)
                                            .Padding(3)
                                            .Text(label)
                                            .Bold();

                                        table.Cell()
                                            .Border(1)
                                            .Padding(3)
                                            .Text(wert);
                                    }


                                    Zeile("Teilnehmer", teilnehmer.Name);
                                    Zeile("Kursnummer", teilnehmer.Kursnummer);
                                    Zeile("Kursname", teilnehmer.KursName);
                                    Zeile("Monat", monat);
                                });

                                col.Item().PaddingBottom(30);

                                col.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.ConstantColumn(80);   // Datum
                                        columns.ConstantColumn(120);  // Wochentag
                                        columns.RelativeColumn();     // Gekommen
                                        columns.RelativeColumn();     // Gegangen
                                    });

                                    table.Header(header =>
                                    {
                                        header.Cell().Border(1)
                                            .Background(Colors.Grey.Lighten2)
                                            .Padding(5)
                                            .Text("Datum").Bold();

                                        header.Cell().Border(1)
                                            .Background(Colors.Grey.Lighten2)
                                            .Padding(5)
                                            .Text("Wochentag").Bold();

                                        header.Cell().Border(1)
                                            .Background(Colors.Grey.Lighten2)
                                            .Padding(5)
                                            .Text("Gekommen").Bold();

                                        header.Cell().Border(1)
                                            .Background(Colors.Grey.Lighten2)
                                            .Padding(5)
                                            .Text("Gegangen").Bold();
                                    });

                                    foreach (var zeile in daten)
                                    {
                                        string gekommen = "";
                                        string gegangen = "";

                                        if (zeile.Status != "Anwesend")
                                        {
                                            gekommen = zeile.Status;
                                        }

                                        DateTime datum = DateTime.Parse(zeile.Datum);

                                        int unten = datum.DayOfWeek == DayOfWeek.Friday
                                            ? 3
                                            : 1;

                                        table.Cell()
        .BorderTop(1)
        .BorderLeft(1)
        .BorderRight(1)
        .BorderBottom(unten)
        .Padding(3)
        .Text(zeile.Datum);

                                        table.Cell()
        .BorderTop(1)
        .BorderLeft(1)
        .BorderRight(1)
        .BorderBottom(unten)
        .Padding(3)
        .Text(zeile.Wochentag);

                                        table.Cell()
                                            .BorderTop(1)
                                            .BorderLeft(1)
                                            .BorderRight(1)
                                            .BorderBottom(unten)
                                            .Padding(3)
                                            .AlignCenter()
                                            .Text(gekommen);

                                        table.Cell()
                                            .BorderTop(1)
                                            .BorderLeft(1)
                                            .BorderRight(1)
                                            .BorderBottom(unten)
                                            .Padding(3)
                                            .AlignCenter()
                                            .Text(gegangen);

                                    }
                                });
                            });
                        page.Footer()
    .AlignRight()
    .Width(50)
    .Image(bytey);
                    });
                }
            })
            .GeneratePdf("Anwesenheitslisten.pdf");
            System.Diagnostics.Process.Start(
    new System.Diagnostics.ProcessStartInfo
    {
        FileName = "Anwesenheitslisten.pdf",
        UseShellExecute = true
    });
        }

    }
}