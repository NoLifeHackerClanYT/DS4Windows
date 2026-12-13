# DS4Windows Modern Edition – Build & Implementation Plan

**Stand:** 2026-12-13  
**Anforderungsbasis:** [SPEC.md](SPEC.md), Commit `83c427216d6905e79f4a465b399f40cea76f1e69`  
**Implementierungsbranch:** `feature/modern-ui` | [Draft PR #2](https://github.com/NoLifeHackerClanYT/DS4Windows/pull/2)  
**Baseline:** Modern UI V2, `4b2b32a60d7ab0e71b2a500cb48ffaa08f53d4b0`; Windows Preview #3 und MacroParser-Tests bestanden.  
**Status:** Geplant. Keine der folgenden Implementierungsaufgaben gilt durch das Schreiben dieses Plans als erledigt.

## 1. Vorgehensmodell

Die SPEC ist die Anforderungsquelle; dieser Plan definiert die technische Reihenfolge und die überprüfbaren Lieferpakete. Jede Build-Stufe liefert einen separaten Windows-x64-Preview-Build, sofern der Compile- und erforderliche Test-Gate erfolgreich ist. Bezeichnungen B00–B11 sind interne Plan-IDs, keine offiziellen Versionsnummern oder GitHub-Run-Nummern.

- Kleine, fachlich getrennte Commits. Jede Stufe muss auf der vorherigen stabilen Stufe aufbauen.
- Neue C#-Implementierungen mit C#-7.3-Sprachfeatures, bestehendes .NET-8-WPF-Projekt unverändert.
- Keine zusätzlichen Playback-Modi, keine Änderung des Legacy-Makroformats, keine Profil-/Settings-Migration als Teil des UI-Umbaus.
- Keine neuen UI-Pakete ohne separate Begründung; Costura ist nicht Teil dieses Plans.
- P0-Fehler unterbrechen die normale Reihenfolge. Fehlerbehebung vor weiteren darauf aufbauenden Änderungen.
- Automatisiert bestandener Build = technisch baubare Testversion, **nicht** automatisch visuell/hardwareseitig abgenommen.
- Keine direkte Änderung an main; keine Veröffentlichung als stabiler Release ohne Freigabe.
- Bei jeder Stufe SPEC-IDs, betroffene Dateien, Testbefehle/Ergebnisse, Commit, Run-Link und offene Abweichungen dokumentieren.

## 2. Abhängigkeiten und Build-Stufen

| Build | Inhalt | SPEC | Abhängigkeit | Ergebnis |
|---|---|---|---|---|
| B00 | Baseline und CI-Absicherung | QA-01, COMP-01, REL-01 | Modern UI V2 | Reproduzierbare Referenz |
| B01 | Ressourcen, Slider, Scrollbars, Tabs | DS-01/02/03 | B00 | Konsistente Regler und lesbare Navigation |
| B02 | Restliche Controls und flache Layouts | DS-04/05 | B01 | Design-System komplettiert |
| B03 | Makro-Dokument, Codec, Operationen | COMP-02/01/03 | B00; nach B02 integrieren | Testbare, formatkompatible Basis |
| B04 | Makro-Editor Layout und Einfügen | ME-01/02 | B02, B03 | Schlanke Toolbar und Einfügen-Menü |
| B05 | Inspector, Kontextaktionen und Aufnahme | ME-03/04/05/06 | B04 | Vollständig bedienbarer Editor |
| B06 | Controller-Dashboard und Profile | UI-01/02 | B02, B05 | Moderne Hauptansichten |
| B07 | AutoProfiles, Output, Settings und Log | UI-03 | B06 | Restliche Hauptnavigation |
| B08 | Profileditor, BindingWindow und Dialoge | UI-04/05 | B07 | Einheitliche Anwendung |
| B09 | Kompatibilität, QA und Release Candidate | COMP-01/03, QA-01/02, REL-01 | B08 | Geprüfter Upgrade-Kandidat |
| B10 | Blockansicht, Timeline, visuelle Eingabe | ME-07 | B09 | Erweiterte Editor-Ansichten |
| B11 | Optionale Metadaten/Engine-Erweiterungen | ME-07/08, COMP-02 | B10 + gesonderte Freigaben | Separat spezifizierte Erweiterungen |

B03 kann technisch unabhängig von B01/B02 entwickelt werden, wird aber erst nach B02 in die gemeinsame Preview-Linie integriert. P0-Kompatibilitäts- und Regressionstests laufen ab B00/B03 und nicht erst bei B09. B00–B09 sind die geplante erste vollständige Modern Edition; B10/B11 sind Folgeversionen. Keine zusätzliche Ausführungssemantik in B00–B10.

## 3. Arbeitspakete (in Ausführungsreihenfolge)

### B00 – Baseline, Build- und Test-Gates [P0]

**Ziel:** Bekannter, reproduzierbarer Ausgangspunkt mit einem sicheren Weg zu Test-ZIPs.

- [ ] Aktuellen Branch-Head und Baseline-Commit festhalten; vorhandenes Artifact #3 und dessen Hash dokumentieren, soweit verfügbar.
- [ ] Bestehenden Workflow auf vollständige Testsuite ergänzen. Zuerst Vollsuite auf unverändertem Programmstand ausführen; bestehende Fehler gesondert untersuchen, nicht stillschweigend ignorieren.
- [ ] Windows-Build mit unveränderten Projekt-/Plattformparametern reproduzieren; native DLLs, Ressourcen und Sprachdateien im Publish prüfen.
- [ ] Build-Metadaten (Commit-SHA, Run, Plattform, Runtime-Voraussetzung), Testberichte und Installations-/Rollback-Hinweis in Preview-Paket aufnehmen.
- [ ] Baseline-Fixtures für Profile, AppSettings, AutoProfiles, Legacy-Makros und Flags erstellen; ausschließlich synthetische oder freigegebene anonymisierte Kopien verwenden.
- [ ] Inventur aller XAML Controls und Fenster; Nutzer-Screenshot-Befunde den betroffenen Templates/Ansichten zuordnen.

**Dateien:** .github/workflows/advanced-macro-preview.yml, DS4WindowsTests/, ggf. neue TestFixtures und Preview-Dokumentation.

**Gate:** Release-Publish und Pflicht-Tests grün; vollständige Testsuite und bekannte Altfehler dokumentiert; Paket enthält DS4Windows.exe, Laufzeitkonfiguration, Ressourcen und benötigte DLLs. Kein fingierter Erfolg bei fehlendem Windows-Runner.

### B01 – Design-System: Slider, Scrollbars, Tabs [P0/P1]

**Ziel:** Die auffälligsten Probleme der Screenshots zuerst lösen.

- [ ] B01.1 Theme-Paletten/Control-Ressourcen inventarisieren; gemeinsame Dictionaries extrahieren, ohne bestehende Keys oder Theme-Wechsel zu brechen. Farbwerte, Abstände und Fokuszustände zentralisieren.
- [ ] B01.2 Slider mit horizontaler/vertikaler Vorlage, rundem Thumb, korrekter Track-Richtung, aktiver/inaktiver Fläche; lokale RGB-Background-Bindings und Messwert-Slider bewahren.
- [ ] B01.3 Scrollbars mit schlankem Track, runden Thumbs und funktionierenden Track-Kommandos; horizontale/vertikale Varianten, Wheel, Drag, Tastatur und ScrollViewer prüfen.
- [ ] B01.4 Abgeschnittene Tabs beheben. Lokale Height-/Margin-/Clip-Vorgaben im Profileditor und BindingWindow prüfen, nicht allein globale Templates ersetzen. Header-/ContentTemplate-Weitergabe, TabStripPlacement, bestehende Indizes und Events erhalten.
- [ ] B01.5 Seitenleiste für lange deutsche Bezeichnungen korrigieren; kompakte/fokussierte Zustände prüfen.

**Dateien:** DS4Windows/DS4Forms/Themes/{DarkTheme,DefaultTheme}.xaml, ggf. neue gemeinsame Dictionaries, App.xaml(.cs), MainWindow.xaml, ProfileEditor.xaml, BindingWindow.xaml, ControllerReadingsControl.xaml.

**Gate:** XAML kompiliert; Lightbar-RGB, vertikale Trigger-Slider, Gyro, Controller Readings, Scrollen und Unter-Tabs in Dark/Light korrekt. Keine abgeschnittenen Texte in DE/EN bei 100–150 % DPI. Bestehende Werte und Controller-Mappings unverändert. 200 % DPI in B09 mitprüfen.

### B02 – Design-System: übrige Controls und flache Flächen [P0/P1]

- [ ] B02.1 SplitButton im Controller-Bereich reproduzieren; sichtbares „Neues Profil“-Dropdown außerhalb des vorgesehenen Zustands beheben. Action und Popup getrennt korrekt auslösen.
- [ ] B02.2 Alle Xceed NumericUpDown-Typen und Spinner anpassen; korrekte PARTs, Dezimalkomma, Grenzwerte, Inkremente, deaktivierte Zustände und Tastatureingabe.
- [ ] B02.3 ComboBox/Popup und editierbare Varianten, CheckBox, RadioButton, ToggleButton, RepeatButton, Menu/ContextMenu, ToolTip, ProgressBar, Toolbar und Listen-/Tabellenheader prüfen und konsistent stylen.
- [ ] B02.4 Legacy-Bitmap-Icons und Gripper durch konsistente Glyphen/Vektoren ersetzen, soweit keine Controller-Grafik betroffen ist.
- [ ] B02.5 Box-in-Box entfernen: Seitengrundfläche, klare Abstände, Abschnittsüberschriften; Rahmen nur für tatsächliche Entitäten oder notwendige Eingabefelder.
- [ ] B02.6 Native dunkle Titelleiste mit OS-Fallback evaluieren; keine fragilen rahmenlosen Fenster. Falls nicht robust, explizit als zurückgestellt dokumentieren.

**Dateien:** Theme-Dictionaries, MainWindow.xaml, ProfileEditor.xaml, RecordBox.xaml, übrige betroffene Control-Templates.

**Gate:** keine fehlerhaften Popup-/Spinner-Zustände; Tastaturfokus sichtbar; keine neuen Bindungsfehler; Layout ohne abgeschnittene Controls; Windows-Publish und Pflicht-Tests. Beide Themes visuell prüfen.

### B03 – Testbarer Makro-Kern ohne Engine-Änderung [P0/P1]

**Geplante interne Typen** (Namen/Ordner nach bestehender Projektstruktur prüfen): MacroDocument, LegacyMacroCodec, MacroEditorOperations, MacroEditorHistory, MacroValidationResult. Das sind geplante Komponenten, keine bereits existierenden Dateien.

- [ ] B03.1 Legacy-Codes und Sonderfälle aus MacroParser und Mapping abgleichen; aktuelle Importvalidierung auf unbeabsichtigte Ablehnung alter gültiger Codes prüfen.
- [ ] B03.2 Kanonische numerische Sequenz plus abgeleitete Ansichtszeilen (Zeit, Typ, Name, Down/Up, Dauer); unbekannte Altwerte kontrolliert erhalten oder verständlich melden.
- [ ] B03.3 Insert/Delete/Move/Replace/BatchWait als UI-unabhängige Operationen mit Transaktionsgrenzen. Kein doppeltes Dokument und keine zwei konkurrierenden Zustände.
- [ ] B03.4 Undo/Redo als atomare Snapshots oder geprüfte reversible Operationen; no-op ändert Historie nicht; Redo wird bei neuer Änderung verworfen.
- [ ] B03.5 Vorhandene RecordBox-Handler schrittweise auf Kern umstellen, sichtbare Funktionen zunächst erhalten.
- [ ] B03.6 Tests: Legacy-Roundtrip, Wait-/Effektgrenzen, Toggle-Paare, überlappende Eingaben, Mehrfachoperationen, Randindizes, Undo/Redo, lange Makros und Sondercodes.
- [ ] B03.7 Export und Profil-/Shift-/ScanCode-/HoldMacro-Flags gegen Baseline prüfen. Mapping.cs bleibt unverändert.

**Dateien:** DS4Windows/DS4Control/MacroParser.cs, DS4Windows/DS4Forms/ViewModels/RecordBoxViewModel.cs, RecordBox.xaml.cs, neue Kernklassen, DS4WindowsTests/.

**Gate:** kein Editieren -> identische Sequenz und Flags; jede bearbeitbare Operation deterministisch und getestet; keine Engine-Änderung. Vorhandene Editor-Funktionen weiterhin erreichbar.

### B04 – Macro Editor: Layout und Schritt hinzufügen [P1]

- [ ] B04.1 Neue RecordBox-Struktur: Kopfzeile mit Speichern/Abbrechen; kompakte Toolbar mit Aufnehmen, + Schritt, Undo, Redo, Überlauf; zentrale Sequenz; rechter Inspector; Statusleiste unten.
- [ ] B04.2 Bestehende Aktionen in Overflow und passende Kontextbereiche verschieben; keine Entfernung von Funktionen, keine doppelten permanenten Button-Leisten.
- [ ] B04.3 „+ Schritt“ mit Tastendruck/Halten, Warten, digitalen Controller-Eingaben, Tastatur, Mausbuttons, Rumble, Lightbar/Reset. Gruppierte durchsuchbare Auswahl; Dauer und davor/danach; ohne Auswahl am Ende.
- [ ] B04.4 Benutzerfreundliche Zeilen: Zeit, Eingabe, Aktion, Dauer. Richtung und Aktion getrennt benennen (z. B. LS Down / loslassen).
- [ ] B04.5 Leerer Zustand, responsive bzw. einklappbare Inspector-Fläche und vollständige Tastaturbedienung.
- [ ] B04.6 DE-/EN-Ressourcen für alle neuen Texte. Noch nicht unterstützte analoge/bedingte Makrofunktionen nicht anzeigen.

**Dateien:** RecordBox.xaml(.cs), RecordBoxWindow.xaml, RecordBoxViewModel.cs, ggf. neue Einfügen-Dialoge und Ressourcen.

**Gate:** ein 100-ms-A-Tastendruck und 250-ms-Wartezeit lassen sich ohne Aufzeichnung erzeugen; keine Funktionslücke gegenüber bisheriger Version. Legacy-Export korrekt. Screenshot der leeren und befüllten Ansicht.

### B05 – Macro Editor: Inspector, Kontextmenü, Teilaufnahme [P0/P1]

- [ ] B05.1 Auswahlabhängiger Inspector: Wartezeit, Eingabe/Paar ersetzen, Rumble, Lightbar, Mehrfachauswahl; gemeinsame Wartezeiten ändern; Warnungen und Fehler klar trennen.
- [ ] B05.2 Rechtsklick mit davor/danach, Copy/Cut/Paste, Duplicate/Delete, Move, Replace und Teilaufnahme. Leere Auswahl und Mehrfachauswahl korrekt behandeln.
- [ ] B05.3 Shortcuts Ctrl+Z/Y/C/X/V/D/A und Delete; Textfelder und Aufnahme haben Vorrang. Drag & Drop mit Zielmarkierung und Auto-Scroll.
- [ ] B05.4 Aufnahme als Transaktion: Einfügeposition anzeigen, markierten zusammenhängenden Abschnitt ersetzen, bei Abbruch alte Daten zurückholen, verbleibende gehaltene Inputs und Segmentgrenzen prüfen.
- [ ] B05.5 Mehrere Controller, Aufnahmetiming, Auswahlzustand und UI-Thread-Verhalten testen. Keine versehentlich aufgezeichneten Editor-Aktionen.
- [ ] B05.6 Einfacher Standardmodus und erweiterte aufklappbare Eigenschaften; beide auf demselben Dokument. Wiedergabe nur Play Once/Repeat While Held; Aufnahme-Stop separat.
- [ ] B05.7 Preset-Import/Export, Alles leeren mit Bestätigung und Undo, verständliche Warnung bei gehaltenen Inputs.

**Dateien:** B03-Kern, RecordBox/RecordBoxViewModel, ggf. Inspector-ViewModel, neue Lokalisierungsressourcen und Tests.

**Gate:** 21-Schritte-Makro laden; Wartezeit und Eingabe in der Mitte ändern; Abschnitt aufnehmen und wieder rückgängig machen; Save/Cancel und Undo/Redo exakt. Bestehende Wiedergabemodi und Normal/Shift/Special Actions mit Baseline vergleichen. Hardware-/Update-Abnahme bleibt separat zu protokollieren.

### B06 – Controller-Dashboard und Profile [P1]

- [ ] Controller-Karten mit echten Daten aus vorhandenen ViewModels: Status, Akku, ID, Verbindung, Exklusivstatus, Profil, Link Profile/ID, Lightbar.
- [ ] Profil direkt wechseln, bearbeiten, neues Profil, Trennen (soweit bisher unterstützt) und weitere bisherige Aktionen erhalten; leerer Zustand bei 0 Geräten.
- [ ] Responsive Karten/Scroll-Verhalten für 0, 1, 2 und 8 unterstützte Geräte. Keine erfundenen Messwerte.
- [ ] Profilverwaltung: Neu/Importieren primär, Edit/Rename/Duplicate/Export/Delete kontextbezogen; sichere Löschbestätigung.
- [ ] Optionaler Suchfilter nach Profilname nur nach Stabilisierung (P2).

**Dateien:** MainWindow.xaml(.cs), vorhandene MainWindow-/Profil-ViewModels, ggf. ControllerCard-UserControl.

**Gate:** jede bisherige Tabellen-/Profilaktion erreichbar; Auswahl und aktive Profile korrekt; keine doppelt ausgeführten Aktionen oder Layoutüberläufe.

### B07 – AutoProfiles, Output Slots, Settings, Log [P1]

- [ ] AutoProfiles: Master/Detail, gut lesbare Programmpfade, klare Controller-Zuordnungen und Add/Save/Remove.
- [ ] Output Slots: Status/Typ/Zuordnung, Ein-/Ausstecken mit unverändertem Verhalten.
- [ ] Settings: Kategorien, vertikales Scrollen und flache Formularabschnitte; keine geänderten Defaults.
- [ ] Log: lesbare Zeit-/Textspalten, Auswahl, Export/Clear; Suche/Filter P2.
- [ ] DE/EN und dynamischer Theme-Wechsel, alle bestehenden Einstellungen vollständig erreichbar.

**Dateien:** AutoProfiles.xaml(.cs), OutputSlotManagerControl.xaml(.cs), MainWindow.xaml(.cs), zugehörige ViewModels.

**Gate:** bestehende Konfiguration laden, jede Seite bearbeiten und nach Neustart verifizieren. AutoProfile-Wechsel und Output-Slot-Aktionen wie Baseline; keine Datenverluste.

### B08 – Profileditor, Eingabeauswahl und Dialoge [P0/P1]

- [ ] Controller-Abbildung und Mapping-Liste integrieren, Hitboxen/Tooltips unverändert; grauen Hintergrund und Doppelrahmen reduzieren.
- [ ] Axis Config, Lightbar, Touchpad, Gyro, Other, Special Actions, Controller Readings sinnvoll ordnen; Werte/Einheiten und gespeicherte Einstellungen unverändert.
- [ ] Stick-/Trigger-/Gyro-Readings optisch modernisieren, Achsenrichtung und Aktualisierung erhalten.
- [ ] BindingWindow: F10–F12 und weitere Tasten komplett lesbar, Controller/Maus/Keyboard-Aktionen, Regular/Shift, Scan Code, Toggle, Extra und Makro-Zugang erhalten.
- [ ] Eigene Dialoge nach Inventur modernisieren (SPEC UI-05), Fokus/Modalität/Escape/Save/Cancel prüfen; native Dateidialoge dürfen bleiben.
- [ ] Übersetzungen und DPI/MinSize prüfen. Neue Controller-Bilder nur nach gesondertem Hitbox-Test.

**Gate:** alle Profil-Unterseiten, Eingabeauswahl und Dialoge ohne abgeschnittene Bedienelemente; vollständige Funktionsparität. Screenshot-Matrix ablegen.

### B09 – Release Candidate und Upgrade-Validierung [P0]

- [ ] Vollsuite, neue Regressionstests und Release-Publish auf Windows x64; keine offenen unbewerteten Pflicht-Testfehler.
- [ ] Visuelle Matrix: Dark/Light/System, Theme-Wechsel, DE/EN, 100/125/150/200 % DPI, minimale/typische/maximierte Fenster.
- [ ] Hardware: USB/Bluetooth, mehrere Controller, Recording, Play Once und Repeat While Held; Loslassen während eines Zyklus dokumentieren; Profilwechsel/Trennung/Ende auf gehaltene Inputs prüfen. Falls Engine-Bug: separater Fix/PR, keine ungeplante Semantikänderung.
- [ ] Update auf kopierten AppData-/Portable-Daten, bestehende Profile/Settings/Special Actions/AutoProfiles/Flags laden, speichern und alte Version mit Backup wiederherstellen.
- [ ] Baseline-Performance vergleichen; UI- und Recording-Reaktionsfähigkeit, keine neu eingeführten Polling-/Threading-Fehler.
- [ ] Updater-/Release-Pfade und Risiko des Upstream-Überschreibens prüfen; keine ungefragte Änderung des Update-Servers.
- [ ] Preview-ZIP verifizieren, Versions-/Commit-Metadaten, Runtime-Hinweis, Upgrade-/Rollback-Anleitung und Release Notes.
- [ ] Nutzerabnahme; erst danach PR #1 (Macro) und PR #2 (Modern UI) in korrekter Reihenfolge integrieren bzw. rebasen. Erneuter CI-Gate für integrierten Stand.
- [ ] Regulären Release mit dauerhaftem ZIP erst nach expliziter Freigabe veröffentlichen.

**Gate:** keine offenen P0-Blocker; alle verpflichtenden P1-Anforderungen der SPEC abgenommen. Offene P2/P3 sind transparent dokumentiert. Ohne Windows-GUI/echte Hardware bleibt RC ausdrücklich nicht vollständig abgenommen.

### B10 – Erweiterte Editor-Funktionen [P2; Folgeversion]

- [ ] Eindeutige Down/Wait/Up-Blöcke kompakt darstellen, bei überlappenden Inputs keine fehlerhafte Gruppierung.
- [ ] Timeline zunächst read-only (Zoom, Zeitachse, Spuren); danach Drag/Resize mit Undo und Legacy-Validierung.
- [ ] Gemeinsames Dokument für Liste/Block/Timeline; Auswahl und Zeitposition möglichst erhalten.
- [ ] Visuelle digitale Controller-Tastenauswahl; Suche/Filter, relative Delay-Skalierung und sichere Zwischenablage.
- [ ] Gruppen/Kommentare zunächst als Metadaten-Konzept ohne neue Legacy-Codes; persistente Variante nur mit gesondert freigegebenem Schema.
- [ ] Optional Makro-Bibliothek mit Vorschau.

**Gate:** Ansichtswechsel ohne Änderung der Legacy-Daten; überlappende Sequenzen, Warnungen und Undo/Redo getestet.

### B11 – Gesonderte technische Entscheidungen [P3]

Nicht Teil der ersten stabilen Modern Edition und keine automatische Freigabe durch diesen Plan:

- [ ] Metadaten-/Sidecar-Versionierung, Prüfsummen, Erkennung externer Profiländerungen und Rückwärtskompatibilität entwerfen.
- [ ] Analoge Stick-/Triggerwerte, Mausbewegung/Scrollrad, begrenzte Schleifen, Bedingungen und Debugging in separatem Engine-Design evaluieren.
- [ ] Feste Wiederholungsblöcke nur bei begrenzter deterministischer Legacy-Expansion.
- [ ] Theme-/Akzenteditor, Animationen und RGB-Verläufe separat priorisieren.
- [ ] Costura/Single-file/Self-contained/x86 und Installer getrennt entscheiden; native Bibliotheken und WPF-Ressourcen prüfen.

**Gate:** eigene SPEC-Ergänzung, Kompatibilitätskonzept, Freigabe, separater Branch bei neuer Wiedergabesemantik.

## 4. Build-Pipeline und konkrete Befehle

Bestehender Workflow: `.github/workflows/advanced-macro-preview.yml`. Er nutzt windows-latest, .NET SDK 8.0.x, framework-dependent win-x64 Release-Publish und derzeit einen auf MacroParserTests beschränkten Testschritt. Die automatische Erstellung einer Preview funktioniert bereits. B00 soll den Workflow ausbauen, nicht komplett neu erfinden.

Lokaler Referenzablauf auf Windows (PowerShell, Repo-Wurzel; .NET 8 SDK):

```powershell
dotnet restore .\DS4Windows\DS4WinWPF.csproj -p:Platform=x64 -r win-x64
dotnet publish .\DS4Windows\DS4WinWPF.csproj -c Release -p:Platform=x64 -r win-x64 --self-contained false -o .\preview\DS4Windows
dotnet test .\DS4WindowsTests\DS4WindowsTests.csproj -c Release -p:Platform=x64 --logger "trx;LogFileName=tests.trx"
Test-Path .\preview\DS4Windows\DS4Windows.exe
```

B00 bestätigt die Befehle auf dem tatsächlichen Runner. Jeder nicht erfolgreiche dotnet-Aufruf muss den Workflow stoppen; die Existenzprüfung ist in CI als hartes Gate umzusetzen.

Zielablauf:

```text
Checkout -> SDK 8 -> Restore -> Release Publish -> Pflicht-Tests
  -> Paketpruefung -> Build-Info + Upgrade-Hinweis -> Preview-Artifact
  -> manuelle UI-/Hardware-Abnahme -> naechste Stufe
```

- Artifact-Name künftig eindeutig, z. B. `DS4Windows-ModernUI-B01-<shortsha>-win-x64` (tatsächlicher Name erst nach Workflow-Änderung).
- TRX-Ergebnisse separat verfügbar machen, auch bei Testfehlern; keine fehlgeschlagenen Builds als installierbare Vorschau bewerben.
- B00: Vollsuite-Baseline erfassen; falls Altfehler vorliegen, konkrete Testnamen/Begründung dokumentieren und Pflicht-Gates explizit festlegen. Kein pauschales continue-on-error für Tests.
- Vorhandene Artifact-Retention: 30 Tage. Finaler dauerhafter Download erst im freigegebenen Release.
- Plan-/Dokumentationsänderungen künftig optional aus Push-Triggern ausschließen, damit reine Markdown-Commits keine unnötigen Builds auslösen; manueller Build bleibt möglich.
- Keine Release-Tags, Upstream-Release-Workflows oder automatische Merge-Aktionen durch diesen Plan.

## 5. Prüfmatrix pro Build

| Prüfung | B00–B03 | B04–B05 | B06–B08 | B09 |
|---|---|---|---|---|
| Windows Publish / Pflicht-Tests | Ja | Ja | Ja | Ja |
| Legacy-Makro-Roundtrip / Profil-Flags | Baseline + B03 | Ja | Regression | Vollständig |
| Dark/Light / DE/EN | bei UI-Änderungen | Macro Editor | jeweilige Seite | alle Seiten |
| DPI / Fenstergrößen | bei UI-Änderungen | Editor | jeweilige Seite | 100/125/150/200 % |
| USB/Bluetooth und mehrere Geräte | Baseline soweit verfügbar | Aufnahme/Wiedergabe | Dashboard/Profile | vollständige Matrix |
| AppData/Portable Upgrade | Fixtures/Baseline | Save/Cancel | Regression | vollständiger Test auf Kopien |
| Performance | Baseline | lange Makros | UI-Interaktion | Vergleich |
| Download / Rollback | Paketprüfung | Paketprüfung | Paketprüfung | vollständige Prüfung |

Automatisierte und manuelle Prüfergebnisse separat markieren: PASS / FAIL / BLOCKED / NOT RUN. „Nicht geprüft“ ist niemals „bestanden“.

## 6. Statusführung und Abnahme

| Stufe | Implementierung | CI | Visuell | Hardware/Upgrade | Commit / Run |
|---|---|---|---|---|---|
| B00 | Offen | Offen | Offen | Offen | – |
| B01 | Offen | Offen | Offen | Offen | – |
| B02 | Offen | Offen | Offen | Offen | – |
| B03 | Offen | Offen | Offen | Offen | – |
| B04 | Offen | Offen | Offen | Offen | – |
| B05 | Offen | Offen | Offen | Offen | – |
| B06 | Offen | Offen | Offen | Offen | – |
| B07 | Offen | Offen | Offen | Offen | – |
| B08 | Offen | Offen | Offen | Offen | – |
| B09 | Offen | Offen | Offen | Offen | – |
| B10 | Geplant (P2) | – | – | – | – |
| B11 | Freigabe erforderlich | – | – | – | – |

Pro Arbeitspaket abschließend:
- SPEC-Checkboxen nur bei nachgewiesener Erfüllung aktualisieren.
- Relevante Tests und deren tatsächliches Ergebnis dokumentieren; keine Checkbox nur wegen kompiliertem XAML abhaken.
- Bei UI-Fehlern Screenshot, Theme, DPI und Reproduktionsweg festhalten.
- Bei Fehlern vor nächster abhängiger Stufe reparieren oder als Blocker ausweisen.
- Nutzer erhält eindeutigen Link zum überprüften Build-Run und, sofern vorhanden, Artifact.

## 7. Startpunkt für die Umsetzung

Erster Arbeitsblock: B00 in kleinem Umfang (Build- und Test-Baseline, keine neue UI), dann B01 mit Fokus auf die im Screenshot sichtbaren Slider, Scrollbars und abgeschnittenen Tabs. B02 behebt die restlichen Legacy-Controls, insbesondere SplitButton und NumericUpDown. B03–B05 bauen den Makro-Editor anschließend funktional und ergonomisch neu auf.

Für diesen Plan wurden keine Laufzeitdateien geändert und keine Hardwaretests ausgeführt. Ob zusätzliche Altfehler in der Vollsuite oder Besonderheiten der aktuellen Nutzerinstallation vorliegen, ist noch offen.
