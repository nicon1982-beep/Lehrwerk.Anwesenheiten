# Lehrwerk Anwesenheitslisten

Eine Windows-Forms-Anwendung zur Verwaltung von Teilnehmerstammdaten und zur Erstellung von monatlichen Anwesenheitslisten als PDF. Entwickelt im Umfeld der Lehrwerk GmbH.

## Funktionen

- Teilnehmer anlegen, bearbeiten, löschen und als JSON speichern
- Name, Kursnummer und Kursname verwalten
- Monat und Jahr auswählen; Werktage (Montag bis Freitag) automatisch erzeugen
- Tagesstatus auswählen: Anwesend, Urlaub, Krank oder Feiertag
- Einzelne Anwesenheitsliste oder Sammel-PDF für alle erfassten Teilnehmer erstellen
- Lehrwerk-Logo und Bytey in der Oberfläche und den PDF-Ausgaben anzeigen

## Technik

- C# und Windows Forms
- .NET Framework 4.7.2
- Newtonsoft.Json 13.0.4
- QuestPDF 2026.7.1
- Visual-Studio-Projektmappe: `Lehrwerk.Anwesenheiten.sln`

## Projekt lokal öffnen

1. Repository klonen oder herunterladen.
2. `Lehrwerk.Anwesenheiten.sln` in einer geeigneten Visual-Studio-Installation öffnen.
3. NuGet-Pakete wiederherstellen.
4. Projekt erstellen und starten.

**Hinweis zur Signierung:** Die Projektdatei enthält noch ClickOnce-Einstellungen für eine lokale temporäre `.pfx`-Schlüsseldatei. Der Schlüssel gehört bewusst nicht ins Repository. Auf einem anderen Rechner müssen die Manifest-Signierungseinstellungen gegebenenfalls angepasst werden, bevor ein Build gelingt.

## Daten und Datenschutz

Die Anwendung liest und schreibt `daten.json` relativ zum aktuellen Arbeitsverzeichnis. Diese Datei ist von Git ausgeschlossen und darf bei realen Teilnehmerdaten nicht eingecheckt werden. Die produktiven Daten sind nicht Bestandteil dieses Repositorys.

Die in der WinForms-Oberfläche verwendeten Bilder sind in `Forms/MainForm.resx` eingebettet. Die PDF-Erstellung nutzt diese Ressourcen ebenfalls; separate `logo.png`- und `bytey.png`-Dateien werden dafür nicht benötigt.

## Projektstatus

Version 1.0: bestehendes, funktionsfähiges Werkzeug. Die Einzel- und Sammel-PDF-Funktionen sind implementiert. Die Sammel-PDF-Ausgabe mit eingebettetem Logo und Bytey wurde nach der Ressourcenanpassung praktisch getestet.

## Nutzung und Rechte

Der selbst entwickelte Programmquellcode ist unter der **MIT-Lizenz** freigegeben. **Nicht mitlizenziert** sind der Name und die Kennzeichen der Lehrwerk GmbH, das Lehrwerk-Logo, Bytey sowie sonstige eingebettete Bilder und Icons. Diese Elemente dürfen nicht ohne gesonderte Berechtigung für andere Projekte übernommen werden. Wer das Programm weiterverwendet, muss sie durch eigene Bilder und Kennzeichen ersetzen oder eine gesonderte Erlaubnis einholen.

**Drittanbieter:** QuestPDF besitzt eigene Lizenzbedingungen (Community-/Professional-/Enterprise-Modell), die unabhängig von unserer MIT-Lizenz gelten. Auch für Newtonsoft.Json gelten dessen eigene Bedingungen. Details und vollständiger MIT-Text: [LICENSE.md](LICENSE.md).

Siehe [CHANGELOG.md](CHANGELOG.md) und [LICENSE.md](LICENSE.md).
