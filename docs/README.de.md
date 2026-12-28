[English](../README.md) · [Русский](README.ru.md) · **Deutsch** · [Français](README.fr.md) · [Español](README.es.md) · [Português](README.pt.md) · [简体中文](README.zh.md) · [日本語](README.ja.md)

# Turingmaschinen-Simulator

Eine Windows-Anwendung mit C#, WinUI 3 und .NET 10. Beobachten Sie den Kopf auf dem beidseitig erweiterbaren Band. Gehen Sie einen Schritt zurück, um die Wirkung der markierten Regel zu untersuchen.

![Eins addieren · Dunkel](screenshots/de-increment.png)

## Das erste Programm

1. Starten Sie `TuringMachineEmulator.exe` im Veröffentlichungsordner oder erstellen Sie das Projekt wie unten beschrieben.
2. Wählen Sie **Beispiele** → **Eins addieren**. Beim Öffnen beginnt die Maschine bei Schritt 0 im Zustand q0. Mit **Zurücksetzen** sehen Sie die Eingabe `1011`.
3. Wählen Sie **Schritt** oder **Start**. Der Kopf sucht das rechte Ende und überträgt eine Eins nach links. Das Ergebnis `1100` entspricht 12. **Zurück** stellt Band, Kopfposition und Zustand vor dem letzten Schritt wieder her.

Der Regler erlaubt 0,5 bis 32 Übergänge pro Sekunde. **+** öffnet eine weitere Maschine mit eigenem Band, eigenen Regeln, Tempo und Verlauf. Andere Tabs laufen im Hintergrund weiter.

## Beispiele

Jedes Beispiel besteht aus einem UTF-8-Band und einem bearbeitbaren Programm mit Übergangsregeln.

| Beispiel | Eingabe | Ergebnis | Dateien |
| --- | --- | --- | --- |
| Eins addieren | `1011` | `1100` | [Band](../Examples/01-Increment.txt) · [Regeln](../Examples/01-Increment.tm) |
| Bits umkehren | `01101` | `10010` | [Band](../Examples/02-Invert.txt) · [Regeln](../Examples/02-Invert.tm) |
| Unäre Summe | `111+11` | `11111` | [Band](../Examples/03-Unary.txt) · [Regeln](../Examples/03-Unary.tm) |
| Neues Bit | `111` | `1000` | [Band](../Examples/04-Overflow.txt) · [Regeln](../Examples/04-Overflow.tm) |
| Binärzähler | `00000000` | `11111111` | [Band](../Examples/05-Counter.txt) · [Regeln](../Examples/05-Counter.tm) |

Gleichnamige .txt- und .tm-Dateien in Examples ablegen und die Anwendung neu starten. Optional eine gleichnamige [.titles](../Examples/01-Increment.titles)-Datei mit einem Titel pro Zeile hinzufügen (de=Mein Beispiel). Über **?** neben dem Zahnrad öffnen Sie die Hilfe in einem separaten Fenster.

Leere Randfelder sind ausgelassen. Der Zähler durchläuft alle 256 Bytewerte und hält bei `FF`, ohne auf null zurückzuspringen. Lesen Sie die Werte im Zustand `add0` und den Endwert bei `HALT` ab. Eine Erhöhung kann mehrere Schritte erfordern.

![Binärzähler · FF · Hell](screenshots/de-counter.png)

## Eine eigene Maschine programmieren

Legen Sie zwei Dateien mit demselben Basisnamen im selben Ordner an. Wählen Sie über **Band öffnen…** die `.txt`-Datei. Fehlt die passende `.tm`-Datei, bleibt das Programm des Tabs aktiv.

### Banddatei

Speichern Sie die drei Felder `101` als `flip.txt`.

```text
1
0
1
```

Jede Zeile enthält ein Unicode-Zeichen. Eine leere Zeile oder `_` steht für ein leeres Feld. Leerraumzeichen und `#` sind reserviert. Der Kopf beginnt auf Feld 0. Das Band wächst in beide Richtungen.

### Übergangsregeln

Speichern Sie dieses Programm als `flip.tm`. Es wandelt `101` in `010` um.

```text
q0 0 1 R q0    # Null durch Eins ersetzen
q0 1 0 R q0    # Eins durch Null ersetzen
q0 _ _ S HALT  # Beim ersten leeren Feld anhalten
```

Eine Regel enthält fünf durch Leerzeichen getrennte Felder für Zustand, gelesenes Zeichen, zu schreibendes Zeichen, Bewegung und Folgezustand. Kommentare ab `#` sind optional. Start in `q0`, Ende bei `HALT`. `_` löscht das Zeichen. `L` bewegt den Kopf nach links, `R` nach rechts, `S` lässt ihn stehen.

Pro Zustand und Zeichen ist nur eine Regel zulässig. Fehlt ein Übergang, hält die Maschine mit einem Hinweis an. Mit **.tm öffnen** laden Sie ein Programm und mit **Ändern** ändern Sie Regeln. Beim Übernehmen werden Band und Verlauf zurückgesetzt.

## Ergebnisse speichern

Die Beispiele bleiben unverändert. Im Modus **Im Speicher** vor dem Schließen über **Speichern unter…** exportieren. Im Modus **In Datei** wird nach jedem Schritt, Rückschritt oder Zurücksetzen eine separate Kopie aktualisiert. Der Pfad steht im Tab.

**Speichern unter…** exportiert nur das Band ab dem am weitesten links erfassten Feld. Programm, Kopfposition und Verlauf werden nicht mitgespeichert.

## Einstellungen

Klicken Sie auf das Zahnrad neben dem Titel und wählen Sie **Sprache**. Die Vorgabe **Wie Windows** folgt Windows und verwendet bei nicht unterstützten Sprachen Englisch. Die Auswahl bleibt für alle Tabs gespeichert und setzt die Maschinen nicht zurück. Die acht Übersetzungen stehen in [Locales](../Locales).

Unter **Design** stehen **Wie Windows**, **Hell** und **Dunkel** zur Auswahl. Die Automatik übernimmt Änderungen in Windows sofort. Die manuelle Auswahl bleibt nach einem Neustart erhalten.

## Erstellen und starten

Unter Windows benötigen Sie ein SDK für .NET 10, das Windows SDK für 10.0.26100.0 und WinUI-Entwicklungstools. Öffnen Sie [TuringMachineEmulator.slnx](../TuringMachineEmulator.slnx) in Visual Studio, wählen Sie **x64** und starten Sie das Projekt.

Führen Sie für eine eigenständige x64-Version diese PowerShell-Befehle im Projektordner aus.

```powershell
dotnet publish .\TuringMachineEmulator.csproj -c Release -p:Platform=x64 -p:PublishProfile=FolderProfile --self-contained true -o .\Publish
.\Publish\TuringMachineEmulator.exe
```

Geben Sie den gesamten Ordner `Publish` mit Bibliotheken, Ressourcen und Beispielen weiter.

### Tests ausführen

```powershell
dotnet run --project .\Checks\Checks.csproj
```

Die Tests prüfen Beispiele, Rückschritte, Export, unabhängige Maschinen, ungültige Regeln, Sprachwahl und übersetzte Kommentare.
