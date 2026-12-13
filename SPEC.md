# DS4Windows Modern Edition – Product & Engineering Specification

**Status:** Entwurf / verbindliche Arbeitsgrundlage nach Freigabe  
**Stand:** 2026-12-13  
**Repository:** NoLifeHackerClanYT/DS4Windows  
**Zielbranch:** `feature/modern-ui`  
**Ausgangsstand:** Modern UI V2, Commit `4b2b32a60d7ab0e71b2a500cb48ffaa08f53d4b0`  
**Referenzen:** Pull Requests #1 (Advanced Macro Editor) und #2 (Modern UI); [Windows Preview Build #3](https://github.com/NoLifeHackerClanYT/DS4Windows/actions/runs/48977465456).

Diese SPEC beschreibt den Zielzustand und die noch offenen Arbeiten. Checkboxes markieren offene Aufgaben, keine bereits fertiggestellten Funktionen. Änderungen an dieser SPEC sind keine Implementierung der darin beschriebenen Features.

## 1. Produktziel und verbindliche Grundsätze

DS4Windows soll wie eine moderne, native Gaming-/Controller-Anwendung aussehen und sich auch bei komplexen Makros einfach bedienen lassen. Das Interface soll nicht nur umgefärbt, sondern strukturell verbessert werden.

- Weniger dauerhaft sichtbare Aktionen, dafür kontextbezogene Werkzeuge.
- Flache Informationshierarchie: Abstände, Typografie und Gruppenüberschriften statt verschachtelter Rahmen.
- Durchgängiges, kontrastreiches Dark- und Light-Theme, nicht nur einzelne modernisierte Seiten.
- Native Windows-Bedienung (Maus, Tastatur, DPI, Fokus, Dialoge); die bestehende DS4Windows-Funktionalität bleibt erhalten.
- Der normale Nutzer braucht keine Kenntnisse des numerischen Makroformats.
- Bestehende Nutzer können wie bei einem Update wechseln; keine erzwungene Neueinrichtung.
- Makro-Wiedergabe im normalen Controller-Mapping: **Play Once** oder **Repeat While Held**. Keine zusätzlichen Start/Stop-/Pause-Modi für die Wiedergabe. Start/Stop der *Aufnahme* im Editor und der globale DS4Windows-Service-Button sind davon getrennt und bleiben erhalten.
- Neue C#-Implementierungen verwenden Sprachfeatures aus C# 7.3. Das bestehende .NET-8-WPF-Projekt und bereits vorhandene neuere C#-Syntax werden nicht zwangsweise auf C# 7.3 umgestellt.
- Keine neue UI-Abhängigkeit ohne konkreten Nutzen. Vorhandenes WPF-Theming weiterverwenden. Costura.Fody ist kein UI-Framework; Assembly-Bundling ist ein separates, optionales Packaging-Thema.

## 2. Ausgangslage / Befunde

### 2.1 Bereits vorhanden (nicht neu entwickeln)

- Hauptnavigation links mit Icons und vorhandenen sechs Tabs.
- Dark-/Light-Paletten, modernisierte Buttons, ComboBoxes, Checkboxen, Radio-Buttons und Textfelder; erste flachere GroupBox-/Tab-Templates.
- Erster Advanced Macro Editor: Mehrfachauswahl, internes Copy/Paste, Duplizieren, Löschen, Verschieben, Drag & Drop, Undo/Redo, manuelles Einfügen von Eingabe- und Warteereignissen, Ersetzen einer Eingabe, Setzen mehrerer Wartezeiten, Teilaufnahme, Zeitstempel und Zusammenfassung.
- Numerisches Legacy-Makroformat und vorhandene Profil-/Wiedergabelogik.
- Windows-x64-Preview-Workflow; Build #3 und der gefilterte MacroParser-Testschritt waren erfolgreich. Das beweist keine vollständige UI- oder Hardware-Kompatibilität.

### 2.2 Screenshot-Befunde aus der Nutzer-Testversion

| Ansicht | Sichtbarer Befund | Ziel |
|---|---|---|
| Controller | Enge Tabellenzeile, viel ungenutzte Fläche, abgeschnittene ID; alter SplitButton mit separatem sichtbarem Dropdown-Inhalt | Gerätekarten, klarer Profilwechsel und Aktionsmenü |
| Profile | Alte Toolbar-Optik, große leere umrahmte Liste, alte Bitmap-Icons | Aufgeräumte Profilverwaltung mit primären und sekundären Aktionen |
| Automatische Profile | Enge Tabelle, alter Scrollbar-Look und dichte rechte Spalte | Master-/Detail-Layout mit flachen Formulargruppen |
| Profileditor | Grauer Controllerbereich, teilweise abgeschnittene Tab-Beschriftungen, dichte Einstellungsfelder | Saubere Unter-Navigation, klare Gruppen, besser genutzte Fläche |
| Lightbar | Weiße rechteckige Slider-Griffe und uneinheitliche Regler | Runde Griffe, konsistente Tracks, RGB-Farben erhalten |
| Controller Readings | Alte rechteckige Anzeigeelemente und weiße Regler | Moderne Live-Anzeige ohne Veränderung der Messwerte |
| Binding-/Tastenauswahl | Feste Tastatur-/Controller-Layouts, abgeschnittene Tastenbeschriftungen, alte Regler, helle Titelleiste | Lesbare, skalierbare Eingabeauswahl und konsistenter Dialog |
| Makro-Editor | Viele gleichrangige Buttons oben, riesige leere Fläche, kaum visuelle Struktur, wenig verständliche Ereignisbezeichnungen | Einfügen-Menü, kontextbezogener Inspector, kompakte Hauptleiste, verständliche Sequenz |

Die Screenshots sind visuelle Beobachtungen, keine vollständigen Reproduktionsprotokolle. Weitere Seiten müssen auf Windows separat inspiziert werden.

## 3. Prioritäten und Meilensteine

| Priorität | Bedeutung |
|---|---|
| P0 | Blocker, Datenverlust, Bedienfehler, Lesbarkeit, Build-/Update-Sicherheit |
| P1 | Muss für die nächste Modern-Edition-Testversion umgesetzt sein |
| P2 | Nach Stabilisierung: vollständige UX-Verbesserung und zusätzliche Editor-Funktionen |
| P3 | Optional / Erweiterungen; benötigt eigenes Design oder technische Entscheidung |

Reihenfolge: M1 Design-System → M2 Macro-Editor UX → M3 Hauptansichten/Dialogs → M4 Kompatibilitäts- und Release-Abnahme → M5 erweiterte Makrofunktionen. P0-Fehler haben unabhängig vom Meilenstein Vorrang. Ein abgeschlossener Meilenstein benötigt Tests, nicht nur einen Commit.

## 4. M1 – Einheitliches Design-System

### DS-01 – Gemeinsame Ressourcen [P1]
- [ ] Gemeinsame Controls und Design-Tokens in wiederverwendbare ResourceDictionaries auslagern; Light/Dark unterscheiden sich primär durch Brush-Ressourcen.
- [ ] Einheitliche Abstände (4/8/12/16/24 DIP), Schriftgrößen (12–14 DIP für Inhalt, 16–18 für Abschnitte, 22–26 für Seitentitel), dezente Rundungen (ca. 4–8 DIP).
- [ ] Flächenfarben, Text, sekundärer Text, Akzent, Warnung, Fehler, Erfolg, Fokus und Disabled konsistent definieren.
- [ ] Helle und dunkle System-/Theme-Auswahl beibehalten; dynamische Ressourcen und Theme-Wechsel auch in geöffneten Fenstern testen.
- [ ] Kontrast an normalen, deaktivierten, ausgewählten und fokussierten Elementen prüfen; Status nicht ausschließlich durch Farbe vermitteln.

### DS-02 – Slider / Scrollbars [P1]
- [ ] Globale Slider-Templates für horizontale UND vertikale Slider: schmaler Track, runder Thumb, dezenter Hover/Fokus, sichtbarer aktiver Bereich.
- [ ] RGB-Slider und andere individuell eingefärbte Tracks behalten ihre gebundenen Farbwerte; keine pauschale Überschreibung durch den Akzent.
- [ ] Controller-Readings: Darstellung von Werten und Read-only-Zuständen nicht mit editierbaren Reglern verwechseln.
- [ ] Scrollbars mit schlankem Track, runden Thumbs, ausreichend großer Hitbox und konsistenten Hover-/Drag-Zuständen.
- [ ] Native WPF-Interaktion beibehalten: Tastatur, Min/Max, Richtung, Ticks/Snap, Maus/Touch und bestehende Bindings.
- **Abnahme:** Lightbar, Gyro, Stick-Readings und BindingWindow funktionieren in beiden Themes; keine alten weißen Rechteck-Griffe oder grauen Legacy-Scrollbar-Pfeile in diesen Ansichten.

### DS-03 – Tabs / Navigation [P0/P1]
- [ ] Abgeschnittene Beschriftungen im Profileditor (z. B. Axis Config und Touchpad) beheben; feste Höhen, negative Margins und Clip-Verhalten prüfen.
- [ ] Hauptnavigation vollständig lesbar machen (z. B. Automatische Profile); Umbruch oder Tooltip bei beengtem Layout.
- [ ] Einheitliche Unter-Tabs: deutliche aktive Markierung, stabile Höhe, ausreichende Innenabstände, vollständige Texte, sinnvolle Overflow-/Wrap-Strategie.
- [ ] TabControl-Templates für vorhandene TabStripPlacement-Varianten und Tastaturnavigation prüfen. HeaderTemplate, SelectedContentTemplate und erforderliche Template-Parts respektieren.
- [ ] Bestehende Tab-Indizes, SelectionChanged-Handler und Disabled-Zustände beim Profileditor erhalten.
- **Abnahme:** alle Tabs in Deutsch und Englisch lesbar, unabhängig vom Theme; keine abgeschnittenen Texte bei 100–150 % DPI.

### DS-04 – Formulare / Dropdowns / Spezialcontrols [P0/P1]
- [ ] ComboBox (editierbar/nicht editierbar, ausgewählt, leer, deaktiviert, große Listen) samt Popup, Fokus, Escape, Pfeiltasten und Suchverhalten prüfen.
- [ ] Xceed SplitButton modernisieren; sichtbares/falsch positioniertes „Neues Profil“-Dropdown im Controller-Screenshot gezielt reproduzieren und beheben.
- [ ] IntegerUpDown, DoubleUpDown, DecimalUpDown, SByteUpDown, UIntegerUpDown und Spinner-Buttons vereinheitlichen; insbesondere Legacy-Pfeile der Double-/Decimal-Felder beseitigen.
- [ ] Zahlenformate, Dezimalkomma, Min/Max, Inkrement, Tastatureingabe und bestehende DataBindings unverändert erhalten. Keine Umdeutung von Einheiten.
- [ ] Checkboxen/Radio-Buttons, ToggleButton, RepeatButton, ToolBar, ContextMenu/MenuItem, ToolTip, ProgressBar, ListView/GridViewColumnHeader, DataGrid (falls genutzt) konsistent stylen.
- [ ] Dateidialoge dürfen native OS-Dialoge bleiben; alle eigenen Dialoge erhalten identische Grundgestaltung.
- [ ] Icons durch konsistente Vektor-/Glyph-Assets ersetzen, wo keine Controller-Grafik erforderlich ist; Zugriffsnamen und Tooltips für Icon-only-Aktionen.
- [ ] Falls möglich: native dunkle Titelleiste über unterstützte Windows-API, mit Fallback und ohne Verlust von Resize, Systemmenü, Snap, DPI oder High-Contrast. Keine fragilen rahmenlosen Fenster als Pflicht.
- **Abnahme:** vollständige Control-Inventur, keine offensichtlichen Legacy-Templates in den Standardabläufen; alle relevanten Zustände in Light und Dark überprüft.

### DS-05 – Layout ohne Box-in-Box [P1]
- [ ] Eine Seite = eine klare Hauptfläche. Sektionen nur mit Abständen, Überschriften oder dezenten Trennlinien.
- [ ] Karten für eigenständige Entitäten (z. B. Controller), nicht für jeden einzelnen Eingabebereich.
- [ ] Tabellen, Listen und Toolbars ohne doppelte Rahmen; großzügige Zeilenabstände ohne unnötige Leerräume.
- [ ] Keine dekorative Animation, die Aufnahme, Eingabe oder Polling beeinträchtigt.
- [ ] Ressourcen- und XAML-Templates auditieren: keine doppelten Keys, keine ungültigen Template-Parts, kein Focus- oder Popup-Regressionsfehler.

## 5. M2 – Macro Editor: UX und Funktionsanforderungen

### 5.1 Zielaufbau (ME-01) [P1]

```text
+--------------------------------------------------------------------+
| Advanced Macro Editor                          Abbrechen  Speichern |
| [Aufnehmen] [+ Schritt] [Undo] [Redo] [ ... ]                       |
+---------------------------------------------+----------------------+
| Sequenz              Zeit / Aktion / Dauer | Eigenschaften        |
| 0 ms   LS Down        Druecken              | Ausgewaehlter Schritt|
| 0 ms   A              Druecken              | Typ: Warten          |
| 0 ms   Warten         25 ms                 | Dauer: [25] ms       |
| 25 ms  A              Loslassen             | [Aenderung anwenden] |
| ...                                         | -------------------- |
|                                             | Makro-Einstellungen  |
|                                             | ( ) Einmal           |
|                                             | ( ) Solange gehalten |
|                                             | Scan Code / Delays   |
+---------------------------------------------+----------------------+
| 21 Schritte  |  1.010 ms  |  1 markiert  |  Eingabepruefung         |
+--------------------------------------------------------------------+
```

Skizze, keine Pixelvorgabe. Ziel ist eine skalierbare WPF-Oberfläche mit sinnvoller Mindestgröße.

- [ ] Hauptleiste enthält nur Aufnehmen, + Schritt, Undo, Redo sowie ein Überlaufmenü. Speichern/Abbrechen bleiben eindeutig sichtbar.
- [ ] Selten verwendete Aktionen wie Preset laden/speichern, Alles leeren und erweiterte Bearbeitung im Überlaufmenü; Alles leeren mit Bestätigung und Undo.
- [ ] Kein zweites dauerhaftes Set identischer Buttons.
- [ ] Sequenz in der Mitte, Eigenschaften/Inspector rechts, Zusammenfassung unten.
- [ ] Bei wenig Platz kann der Inspector einklappen; die Sequenz bleibt bedienbar und wichtige Aktionen erreichbar.
- [ ] Leerer Zustand erklärt Aufnahme und manuelles Einfügen; keine automatisch erzeugten Beispieldaten.
- [ ] Erlaubte Aktionen dynamisch aktivieren/deaktivieren, nicht jede Aktion immer anzeigen.

### 5.2 Ein einziges Einfügen-Menü (ME-02) [P1]
- [ ] „+ Schritt“ öffnet ein nach Eingabeart gegliedertes Menü mit Auswahl, Dauer und Einfügeposition.
- [ ] Unterstützte Legacy-Typen: Tastendruck (mit Haltedauer), einzelne Taste drücken/loslassen soweit im Toggle-Format darstellbar, Wartezeit, digitale Controller-Eingaben, Mausbuttons, Rumble, Lightbar / Reset.
- [ ] Eingabeauswahl durchsuchbar und nach Controller, Tastatur, Maus gruppiert; keine rohen VK-Zahlen als primäre UI.
- [ ] Neue Schritte standardmäßig nach Auswahl einfügen, ohne Auswahl am Ende; explizite Optionen „davor/danach“.
- [ ] „Tastendruck“ erzeugt die korrekten Legacy-Ereignisse Down/Wait/Up und verhindert ungültige Einfügepositionen bei bereits gehaltenem identischem Input.
- [ ] Erweitertes Einfügen (einzelnes Down/Up, Rumble, Lightbar) nur bei Bedarf sichtbar.
- **Abnahme:** Ein Nutzer kann ohne Aufnahme einen 100-ms-A-Tastendruck und 250-ms-Wartezeit erstellen und anschließend beide bearbeiten.

### 5.3 Sequenzliste / Inspector (ME-03) [P1]
- [ ] Spalten für Zeitstempel, Aktion/Typ, Eingabe, ggf. Dauer; stabile Ausrichtung und lesbare Icons mit Text.
- [ ] Drücken und Loslassen eindeutig unterscheiden, z. B. „LS Down – drücken“ vs. „LS Down – loslassen“ (Stick-Richtung ist nicht Ereignisrichtung).
- [ ] Inspector passt sich Auswahl an: leer = Makro-Übersicht; Wartezeit = Millisekunden; Eingabe = Eingabetyp, Name, Ereignis; Rumble = Heavy/Light; Lightbar = Farbe/Reset.
- [ ] Eingabe bearbeiten oder gepaarte Eingaben gemeinsam austauschen; Warnung bzw. Ablehnung bei Toggle-Konflikten. Aktionszustände müssen aus der tatsächlichen Legacy-Sequenz abgeleitet bleiben.
- [ ] Inline-Doppelklick für Wartezeit darf als Schnellweg bleiben; kein Widerspruch zum Inspector.
- [ ] Mehrfachauswahl: Anzahl, kombinierte Dauer, gemeinsame Wartezeiten setzen, relative Skalierung (P2), Kopieren, Löschen, Verschieben.
- [ ] Undo/Redo behandelt eine Benutzeraktion als Transaktion, inkl. Inspector-Änderung, Import, Teilaufnahme, Drag & Drop und Mehrfachänderung.
- [ ] Fehlerhafte/unvollständige Eingaben nicht stillschweigend übernehmen. Warnung für am Ende gehaltene Inputs, ungewöhnliche Dauer, widersprüchliche Änderungen.
- **Abnahme:** Bei einem vorhandenen 21-Schritte-Makro wie im Nutzer-Screenshot lassen sich einzelne Wartezeiten und Eingaben ändern, ohne Aufnahme der restlichen Sequenz.

### 5.4 Kontextaktionen und Shortcuts (ME-04) [P1]
- [ ] Rechtsklick auf Sequenz oder Auswahl: davor/danach einfügen, kopieren, ausschneiden, einfügen, duplizieren, löschen, nach oben/unten, Eingabe ersetzen, Abschnitt neu aufnehmen.
- [ ] Rechtsklick auf leere Fläche bietet Einfügen/Import; Aktionen ohne Auswahl sind deaktiviert.
- [ ] Strg+Z / Strg+Y, Strg+C / Strg+X / Strg+V, Strg+D, Entf, Strg+A; optional F2 für Bearbeitung.
- [ ] Shortcuts dürfen Texteingaben im Inspector nicht abfangen und dürfen während Aufnahme nicht als Editorbefehle wirken.
- [ ] Drag & Drop mit klarer Einfügemarkierung, Mehrfachauswahl, Auto-Scroll und sauberer Zielposition; keine versehentliche Neuanordnung beim einfachen Klick.
- [ ] Copy/Paste zunächst innerhalb des Editors erhalten; systemweite Zwischenablage mit versioniertem Textformat erst nach Validierung (P2).

### 5.5 Aufnahme / Teilaufnahme (ME-05) [P0/P1]
- [ ] Aufnahmestatus klar kennzeichnen; Aufnahme stoppen beendet nur die Aufzeichnung, nicht die Spiel-Makro-Wiedergabe.
- [ ] Eingabegerät korrekt verwenden, auch mit mehreren angeschlossenen Controllern.
- [ ] Bei markiertem Abschnitt zwischen „davor einfügen“ und „Auswahl ersetzen“ unterscheiden; Auswahl ersetzen erfordert zusammenhängenden Bereich.
- [ ] Einfügeposition sichtbar anzeigen, ursprünglichen Abschnitt bis zum Abschluss sicher aufbewahren. Abbruch stellt vorherigen Zustand wieder her.
- [ ] Aufnahmestopp gibt noch gehaltene Eingaben im aufgenommenen Segment korrekt frei; Randzustände zu angrenzenden Schritten prüfen.
- [ ] Zeitmessung und optional aufgenommene Delays erhalten; fixe Standard-Haltedauer bei deaktivierten Delays klar definieren und konfigurierbar machen (P2).
- [ ] Aufnahme darf keine UI-Shortcuts auslösen; keine Sammlungsausnahmen, verlorenen Events oder blockierenden UI-Aktionen.
- [ ] Undo einer Teilaufnahme stellt exakt die ursprüngliche Sequenz wieder her, Redo exakt die neue.
- [ ] Nicht speicherbare oder widersprüchliche Sequenzen deutlich kennzeichnen; Legacy-Sonderfälle nicht pauschal als ungültig ablehnen.

### 5.6 Einfache und erweiterte Bedienung (ME-06) [P1/P2]
- [ ] Standard: Aufnahme, Tastendruck, Warten, Auswahl-/Inspector-Bearbeitung, Speichern und die zwei Wiedergabemodi.
- [ ] „Erweitert“ bzw. aufklappbare Eigenschaften zeigen zusätzliche Eingabeereignisse, Massenänderungen, Rumble/Lightbar und Sonderoptionen.
- [ ] Beide Modi bearbeiten dasselbe Makro; kein Konvertierungsdialog, keine getrennten Profile oder Funktionsverluste beim Umschalten.
- [ ] Kontextfunktionen bleiben auch im einfachen Modus über Rechtsklick/Shortcut verfügbar, wenn sinnvoll.

### 5.7 Erweiterte Editor-Ansichten (ME-07) [P2]
- [ ] Blockansicht: eindeutig gepaarte Down/Wait/Up-Folgen als kompakter Tastendruck mit Dauer; jederzeit aufklappbar zur Rohsequenz.
- [ ] Gleichzeitige Eingaben, überlappende Haltedauern und mehrdeutige Toggle-Paare nicht automatisch zu falschen Blöcken zusammenfassen.
- [ ] Grafische Timeline mit Zoom, Scrollen, Zeitachse und Eingabespuren; zunächst Anzeige, danach sichere Drag-/Resize-Bearbeitung mit Undo.
- [ ] List-, Block- und Timeline-Ansicht verwenden ein gemeinsames Dokumentmodell und erhalten Auswahl/Zeitposition soweit möglich.
- [ ] Visuelle Controller-Auswahl für die vom Legacy-Format unterstützten digitalen Eingaben (inkl. Stick-Richtungen und Trigger-Tasten).
- [ ] Suche/Filter nach Eingaben und Ereignistyp, Suchen/Ersetzen sowie optional Makro-Bibliothek mit Vorschau.
- [ ] Gruppen, Kommentare und benannte Abschnitte zunächst als Editor-Metadaten entwerfen (siehe Kapitel 7), nicht als neue Legacy-Codes.
- [ ] Kein Pflicht-Timeline-Editor für einfache Makros.

### 5.8 Neue Ausführungsfunktionen (ME-08) [P3 / separates Engine-Design]
- [ ] Echte analoge Stickpositionen, analoge Triggerwerte, Mausbewegung/Scrollrad, komplexe Schleifen und bedingte Verzweigungen technisch evaluieren.
- [ ] Feste Wiederholungsblöcke nur dann ins Legacy-Format exportieren, wenn die Expansion begrenzt, deterministisch und semantisch gleichwertig ist.
- [ ] Neue Ausführungssemantik, falls erforderlich, in einem separaten Engine-Branch spezifizieren und freigeben; erst dann implementieren.
- [ ] Keine UI-Option anbieten, die im aktuellen Wiedergabeformat nicht tatsächlich unterstützt wird.
- [ ] Optionales Playback-Debugging als Editor-Testfunktion, nicht als zusätzlicher Controller-Wiedergabemodus.

## 6. M3 – Vollständige Modernisierung der Anwendung

### UI-01 – Controller-Dashboard [P1]
- [ ] Bestehende Tabelle durch responsive Controller-Karten ersetzen (optional kompakte Listenansicht später).
- [ ] Controllername/ID vollständig erreichbar; Akku, Verbindungsart, Status, Exklusivstatus, aktives Profil, Link Profile/ID und Lightbar-Farbe erhalten.
- [ ] Profil direkt wechselbar, Bearbeiten als primäre Aktion, Neues Profil/Trennen in geeignetem Menü; bestehende Berechtigungs-/Controller-Zustände beachten.
- [ ] Akku- und Verbindungsdaten tatsächlich binden, keine erfundenen Latenz-/Polling-Daten.
- [ ] Kein Controller verbunden: klare Hilfestellung und bestehende Verbindungshinweise.
- **Abnahme:** 0, 1, 2 und 8 Controller (soweit unterstützt) ohne Überlappungen; alle bisherigen Tabellenaktionen erreichbar.

### UI-02 – Profile [P1]
- [ ] Moderne Profil-Liste mit sinnvollen Abständen und Auswahlzuständen, Profilname gut lesbar.
- [ ] Neu/Importieren primär, Bearbeiten und weitere Aktionen kontextbezogen; Duplizieren, Umbenennen, Exportieren und Löschen weiterhin erreichbar.
- [ ] Löschen erfordert Bestätigung; aktive Profile/Dateien nicht versehentlich überschreiben.
- [ ] Profilname suchen/filtern (P2); optionaler Detailbereich nur wenn er echte Informationen enthält.
- [ ] Toolbar ohne alte Gripper, Legacy-Icons und doppelten Rahmen.

### UI-03 – Auto Profiles / Output Slots / Logs / Einstellungen [P1]
- [ ] Automatische Profile: Master-/Detail-Aufteilung, Pfade/Programmnamen gut lesbar, rechte Controller-Zuordnung übersichtlich gruppiert; Add/Save/Remove erhalten.
- [ ] Output Slots: Status/Typ/Zuordnung und Ein-/Ausstecken klar darstellen, vorhandene Aktionen unverändert.
- [ ] Einstellungen: Kategorien und scrollbare Formularabschnitte statt großer horizontalscrollender Boxen; vorhandene Optionen und Defaults erhalten.
- [ ] Protokoll: lesbare Zeit-/Textspalten, Auswahl, Export/Clear; optional Suche/Level-Filter (P2), ohne Logverlust.
- [ ] Keine entfernten Features, nur weil sie selten benötigt werden.

### UI-04 – Profileditor [P0/P1]
- [ ] Lesbare Unter-Navigation (Controls, Special Actions, Controller Readings, Axis Config, Lightbar, Touchpad, Gyro, Other).
- [ ] Controller-Fläche und Mapping-Liste optisch integrieren; keine große graue Hintergrundfläche mit zusätzlichem Listenrahmen.
- [ ] Originale Controller-Hitboxen, Ausrichtung, Hover, Mapping-Aktionen und Tooltips bewahren; neue Grafiken erst nach Overlay-/Hitbox-Test.
- [ ] Einstellungen logisch ordnen, konsistente Label-/Wertspalten und Einheiten, weniger horizontale Trennlinien.
- [ ] Controller Readings: modernisierte Achsenvisualisierung, Trigger-/Gyro-/Beschleunigungsanzeigen; Messwerte, Achsenrichtung, Aktualisierungsrate und Bindings beibehalten.
- [ ] Lightbar-Farben/RGB-Regler klar erkennbar, dynamische Vorschau und alle Modi erhalten.
- [ ] Save/Cancel/Apply/Presets und Keep Size funktional erhalten; Speichern und Zurücknavigieren ohne Datenverlust.

### UI-05 – BindingWindow und Dialoge [P0/P1]
- [ ] Tastatur-, Maus- und Controller-Auswahl übersichtlich, alle Tastenbeschriftungen vollständig (insbesondere F10–F12), vorhandene Eingabecodes unverändert.
- [ ] Mapping-Zustand, Regular/Shift Modifier, Scan Code, Toggle, Extra-Einstellungen sowie „Record A Macro“ klar anordnen.
- [ ] Rumble-Test, RGB/Lightbar, Flash Rate und Maus-Sensitivität modern stylen und vollständig zugänglich halten.
- [ ] Alle eigenen Dialoge inventarisieren: SpecialActionEditor, RecordBoxWindow, ColorPickerWindow, LightbarMacroCreator, StickCalibrationWindow, PresetOptionWindow, RenameProfileWindow, ControllerRegisterOptionsWindow, PluginOutDevWindow, UpdaterWindow, About, Welcome/FirstLaunch/SaveWhere und weitere XAML-Fenster.
- [ ] Fenstergrößen/DPI, Modalität, Fokus, Schließen/Abbrechen, Escape und Tastaturinteraktion prüfen.
- [ ] Neue UI-Texte in bestehende Lokalisierung integrieren (mindestens DE/EN, Fallback für weitere Sprachen); keine Mischung englischer und deutscher neuer Labels ohne bewusstes Fallback.

## 7. Architektur, Legacy-Kompatibilität und Daten

### COMP-01 – Update-Kompatibilität [P0]
- [ ] Profil-/AppSettings-/AutoProfile-Dateiformate, Makro-Codes, Dateinamen, Profilpfade und bestehende Speicherort-Auswahl unverändert lassen.
- [ ] AppData-Installation und portable Installation mit Kopien realer Daten testen; keine Änderung am Originalbestand bei Tests.
- [ ] Profile nur bei explizitem Speichern ändern, Abbrechen/Schließen ohne Save verändert keine persistenten Daten.
- [ ] Theme-Wahl, Fensterposition/-größe, Controller-Slots, verknüpfte Profile, Special Actions, Deadzones, Lightbar, Vibration, AutoProfiles und sämtliche weiteren bestehenden Einstellungen erhalten.
- [ ] Bei älteren/anderen Forks kompatible Eingabeversionen anhand realer Fixtures prüfen, nicht unbegrenzt Kompatibilität versprechen.
- [ ] Legacy-Makro laden und ohne Editieren speichern ergibt identische numerische Sequenz und bestehende KeyType-/ScanCode-/HoldMacro-Flags; Sonderaktionen separat prüfen.
- [ ] Bestehende Makro-Importe nicht durch eine zu enge neue Validierung beschädigen; unterstützte Legacy-Codes aus Parser UND Mapping ableiten und mit Fixtures absichern.
- [ ] Updater-/Release-Mechanik prüfen, damit ein Update nicht versehentlich die Mod durch eine inkompatible Upstream-Version ersetzt; keine automatische Änderung der Upstream-Quelle ohne Entscheidung.

### COMP-02 – Editor-Modell [P1/P2]
- [ ] EditorOperationen (Insert, Delete, Move, Replace, BatchEdit, Undo/Redo) aus RecordBox.xaml.cs in testbare, UI-unabhängige Klassen verschieben.
- [ ] Ein kanonisches Makro-Dokument; ViewModels für Liste, Inspector und später Timeline; XAML-Code-behind vor allem für UI-Events.
- [ ] Legacy-Codec kapseln: integerbasierte Eingabeereignisse sind Toggles, Wartezeiten und Effekt-Codes besitzen getrennte Wertebereiche.
- [ ] Nach strukturellen Änderungen Down/Up und Zeitstempel deterministisch neu berechnen; Warnungen getrennt von tatsächlichen Fehlern.
- [ ] Für Gruppen/Kommentare zunächst versionierte optionale Metadaten entwerfen, z. B. Sidecar mit Sequenz-Prüfsumme; alte Versionen müssen sie gefahrlos ignorieren können.
- [ ] Kein Sidecar-/Schema-Schreiben ohne vorherigen Entwurf, Versions-/Migrationsstrategie und Tests; bei externer Profiländerung veraltete Metadaten erkennen.
- [ ] Keine Änderung an Mapping.cs oder Wiedergabesemantik innerhalb des reinen UI-Refactors.

### COMP-03 – Playback-Regressionsschutz [P0]
- [ ] Play Once: einmaliger Trigger führt die vollständige Sequenz aus; Loslassen während eines einzelnen Durchlaufs beendet diesen nicht.
- [ ] Repeat While Held: nur solange Trigger gehalten wird erneut starten; Verhalten beim Loslassen mitten im Durchlauf zunächst mit bestehender Engine vergleichen und dokumentieren. Kein manuelles Wiedergabe-Toggle.
- [ ] Normal/Shift, Controller-Mapping und Special Actions auf Unterschiede prüfen; bestehende Special-Action-Funktionen nicht entfernen.
- [ ] Keine hängen gebliebenen Eingaben bei Profilwechsel, Controller-Trennung oder Programmende. Falls der bestehende Engine-Code das nicht garantiert, als separat priorisierten Bug behandeln.
- [ ] Keine neuen Polling-/Threading-Regressionsfehler; Aufnahme-Timer und Sequenz-Collection auf UI-Thread-Last prüfen.

## 8. Quellcode-Zuordnung

| Bereich | Relevante bestehende Dateien / geplante Komponenten |
|---|---|
| Design-System | DS4Windows/DS4Forms/Themes/DarkTheme.xaml, DefaultTheme.xaml; ggf. neue gemeinsame ResourceDictionaries |
| Theme-Lifecycle | DS4Windows/App.xaml, App.xaml.cs |
| Hauptnavigation / Dashboard | DS4Windows/DS4Forms/MainWindow.xaml und .xaml.cs, zugehörige ViewModels |
| Profileditor | DS4Windows/DS4Forms/ProfileEditor.xaml und .xaml.cs, ControllerReadingsControl.xaml, ProfileSettingsViewModel.cs |
| AutoProfiles / Output Slots | AutoProfiles.xaml, OutputSlotManagerControl.xaml |
| Binding/Dialogs | BindingWindow.xaml, SpecialActionEditor.xaml und weitere in UI-05 |
| Macro-UX | RecordBox.xaml, RecordBox.xaml.cs, RecordBoxWindow.xaml, ViewModels/RecordBoxViewModel.cs |
| Macro-Daten | DS4Windows/DS4Control/MacroParser.cs; geplante UI-unabhängige EditorOperations/History/Document-Modelle |
| Regression | DS4WindowsTests/MacroParserTests.cs, LightbarMacroTests.cs, MappingTests.cs, ProfileTests.cs, ProfileMigrationTests.cs, AppSettingsTests.cs |
| Packaging | .github/workflows/advanced-macro-preview.yml, DS4Windows/DS4WinWPF.csproj |

## 9. M4 – Testplan und Release-Abnahme

### QA-01 – Automatisierte Tests [P0]
- [ ] Windows .NET 8 x64 Release publish; vollständige Testsuite zusätzlich zum bisherigen MacroParser-Filter ausführen und bekannte Altfehler getrennt dokumentieren.
- [ ] Neue Tests für Legacy-Roundtrip, Wait-/Effektgrenzen, Toggle-Paare, Mehrfachauswahl, Move/Drag-Drop-Indexberechnung, Ersetzen, Undo/Redo und Teilaufnahme.
- [ ] Leeres, kurzes, langes (z. B. 1.000+ Ereignisse), überlappendes und ungültiges Makro; Spezialcodes und importierte Presets abdecken.
- [ ] Profil-/Settings-Fixtures der Ausgangsversion und mindestens eine reale anonymisierte Kopie, falls vom Nutzer bereitgestellt.
- [ ] Build bei XAML-/Compilerfehlern oder fehlgeschlagenen erforderlichen Tests nicht als Release markieren.

### QA-02 – Visuelle und manuelle Matrix [P0/P1]
- [ ] Screenshots vor/nach Umbau für Controller, Profile, AutoProfiles, Output Slots, Einstellungen, Log, Profileditor (alle Unterseiten), BindingWindow, Macro-Editor (leer, ausgewählt, Mehrfachauswahl, Aufnahme) und wichtige Dialoge.
- [ ] Dark, Light, System-Theme; Wechsel bei geöffneten Fenstern.
- [ ] DE/EN; 100 %, 125 %, 150 %, 200 % DPI; Mindestgröße, maximiertes und normales Fenster; tatsächliche Bildschirmgröße berücksichtigen.
- [ ] Maus-/Tastaturbedienung, Tastatur-Fokus und Dropdown-/Kontextmenü-Verhalten.
- [ ] Controller per USB/Bluetooth; mehrere Geräte und Gerätewechsel; Recording, Play Once und Repeat While Held mit echter Hardware.
- [ ] Baseline-Performance vergleichen: Fenster bleibt reaktionsfähig, kein merklicher UI-bedingter Input-Lag oder Speicheranstieg bei längerer Nutzung.
- [ ] Eine erfolgreiche Kompilierung ersetzt weder visuelle Prüfung noch Hardware-/Update-Test.

### REL-01 – Build, Download und sichere Aktualisierung [P0]
- [ ] Windows x64 als Preview-ZIP mit vollständigem lauffähigem Publish-Output inkl. benötigter Ressourcen und nativer DLLs; .NET-8-Desktop-Runtime-Voraussetzung klar benennen (framework-dependent Build).
- [ ] Version/Commit-SHA im Build oder Begleittext nachvollziehbar; Release Notes mit Änderungen, bekannten Einschränkungen und Upgrade-Hinweisen.
- [ ] Test-Artifact über GitHub Actions; erst nach Abnahme einen regulären Release mit dauerhaftem ZIP-Download veröffentlichen.
- [ ] Installationsanleitung: DS4Windows beenden, Sicherung der vorhandenen Programm- und Datenordner, Dateien austauschen ohne Profile/Settings zu löschen, gleiche Speicherort-Wahl, Smoke-Test, Rollback mit Backup.
- [ ] AppData und Portable-Update testen; keine stillschweigende Migration.
- [ ] x86- oder Self-contained-Paket optional nach Bedarf separat testen; kein Costura-Bundling ohne Nachweis, dass native DLLs, WPF-Ressourcen und Runtime-Laden funktionieren.
- [ ] Main bleibt bis zur freigegebenen Abnahme unverändert. PR #2 weiterhin auf dem Macro-Branch; Merge-Reihenfolge/Integration vor endgültiger Veröffentlichung prüfen.

## 10. Offene Entscheidungen (nicht ungefragt implementieren)

| Thema | Vorgabe für jetzt |
|---|---|
| Theme-/Akzenteditor, RGB-Verläufe | P3, optionale Erweiterung; dezente Standardfarben, keine erzwungenen Animationen |
| Externe UI-Bibliothek | Nicht notwendig für nächste Version; nur bei nachweisbarem Mehrwert |
| Analoge Makros / Bedingungen / Schleifen | Separates Engine-Design, erst nach Legacy-kompatibler Editor-Abnahme |
| Persistente Gruppen/Kommentare | Metadaten-Entwurf erforderlich, keine unvereinbaren Legacy-Codes |
| Wiederholung beim Loslassen während eines Zyklus | Vorhandenes Verhalten beibehalten und testen; abweichende Semantik gesondert entscheiden |
| Installer / Single-File / Costura | Separates Packaging-Thema; Preview-ZIP ist zunächst ausreichend |
| Controller-Grafiken | Erst nach visueller Auswahl und nachgewiesener Hitbox-Kompatibilität ersetzen |

## 11. Definition of Done

Eine Aufgabe ist erst abgeschlossen, wenn:

1. die vorgesehenen Benutzeraktionen funktionieren und alte Funktionen weiterhin erreichbar sind;
2. UI in Dark/Light, DE/EN und unterschiedlichen Fenstergrößen nicht abgeschnitten ist;
3. relevante automatisierte Tests bestanden sind und ein Windows-Build erzeugt wurde;
4. bestehende Einstellungen/Legacy-Makros nicht ungewollt verändert werden;
5. erforderliche manuelle bzw. Hardware-Tests dokumentiert wurden;
6. Code in einem Review-Branch nachvollziehbar committed ist und offene Abweichungen im PR stehen.

**Nächster konkreter Sprint:** DS-02, DS-03, DS-04 (insbesondere SplitButton und NumericUpDown) sowie ME-01 bis ME-04. Danach M2-Aufnahme/Kompatibilität stabilisieren, bevor zusätzliche Makrotypen eingeführt werden.
