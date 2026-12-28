[English](../README.md) · [Русский](README.ru.md) · [Deutsch](README.de.md) · **Français** · [Español](README.es.md) · [Português](README.pt.md) · [简体中文](README.zh.md) · [日本語](README.ja.md)

# Simulateur de machine de Turing

Cette application Windows écrite en C# avec WinUI 3 et .NET 10 permet de suivre la tête sur un ruban extensible des deux côtés. Observez la transition active et revenez au pas précédent pour comprendre son effet.

![Ajouter un · Sombre](screenshots/fr-increment.png)

## Premier essai

1. Lancez `TuringMachineEmulator.exe` depuis le dossier de publication ou compilez le projet en suivant les instructions ci-dessous.
2. Choisissez **Exemples** → **Ajouter un**. Le ruban s’ouvre au pas 0 dans l’état q0. Cliquez sur **Réinitialiser** pour retrouver la valeur initiale `1011`.
3. Cliquez sur **Pas** ou **Démarrer**. La tête repère la fin du nombre, puis propage la retenue vers la gauche. Le résultat `1100` vaut 12. **Retour** rétablit le ruban, la position de la tête et l’état précédents.

Le curseur règle la vitesse de 0,5 à 32 transitions par seconde. **+** ouvre une machine avec son propre ruban, ses règles, sa vitesse et son historique. Les autres onglets continuent en arrière-plan.

## Exemples

Chaque exemple associe un ruban en UTF-8 à un programme de transitions modifiable.

| Exemple | Entrée | Résultat | Fichiers |
| --- | --- | --- | --- |
| Ajouter un | `1011` | `1100` | [Ruban](../Examples/01-Increment.txt) · [Règles](../Examples/01-Increment.tm) |
| Inverser les bits | `01101` | `10010` | [Ruban](../Examples/02-Invert.txt) · [Règles](../Examples/02-Invert.tm) |
| Somme unaire | `111+11` | `11111` | [Ruban](../Examples/03-Unary.txt) · [Règles](../Examples/03-Unary.tm) |
| Bit supplémentaire | `111` | `1000` | [Ruban](../Examples/04-Overflow.txt) · [Règles](../Examples/04-Overflow.tm) |
| Compteur binaire | `00000000` | `11111111` | [Ruban](../Examples/05-Counter.txt) · [Règles](../Examples/05-Counter.tm) |

Ajoutez les fichiers .txt et .tm de même nom dans Examples puis redémarrez. Un fichier [.titles](../Examples/01-Increment.titles) du même nom permet de donner un titre par ligne (fr=Mon exemple). Cliquez sur **?** à côté de la roue dentée pour ouvrir l’aide dans une fenêtre séparée.

Le tableau omet les cases vides aux extrémités. Le compteur parcourt les 256 valeurs d’un octet et s’arrête à `FF` sans revenir à zéro. Lisez chaque valeur en `add0` et la dernière en `HALT`. Un incrément peut demander plusieurs transitions.

![Compteur binaire · FF · Clair](screenshots/fr-counter.png)

## Programmer sa propre machine

Créez deux fichiers de même nom avec des extensions différentes dans un dossier. Avec **Ouvrir le ruban…**, sélectionnez le fichier `.txt`. En l’absence du fichier `.tm` correspondant, l’onglet conserve son programme.

### Fichier du ruban

Enregistrez les trois cases `101` dans `flip.txt`.

```text
1
0
1
```

Chaque ligne contient un symbole Unicode. Une ligne vide ou `_` représente une case vide. Les espaces et `#` sont réservés. La tête commence à la case 0. Le ruban s’étend dans les deux sens.

### Fichier des transitions

Enregistrez ce programme dans `flip.tm`. Il transforme `101` en `010`.

```text
q0 0 1 R q0    # Remplacer zéro par un
q0 1 0 R q0    # Remplacer un par zéro
q0 _ _ S HALT  # Arrêt à la première case vide
```

Les cinq champs séparés par des espaces indiquent l’état actuel, le symbole lu, le symbole à écrire, le déplacement et l’état suivant. Un commentaire facultatif commence par `#`. La machine démarre en `q0` et s’arrête en `HALT`. Écrire `_` efface la case. `L` déplace la tête à gauche, `R` à droite et `S` la laisse sur place.

Chaque couple état et symbole admet une seule règle. Si elle manque, la machine s’arrête et indique pourquoi. Utilisez **Ouvrir .tm** pour charger un programme ou **Modifier** pour modifier les règles. Appliquer les changements réinitialise le ruban et efface l’historique.

## Enregistrer le résultat

Les exemples restent intacts. En mode **En mémoire**, utilisez **Enregistrer sous…** avant de fermer l’onglet. En mode **Dans un fichier**, la copie de travail est mise à jour après chaque pas, annulation ou réinitialisation. Son chemin apparaît dans l’onglet.

**Enregistrer sous…** exporte uniquement le ruban à partir de la case enregistrée la plus à gauche. Le programme, la position de la tête et l’historique restent séparés.

## Paramètres

Cliquez sur la roue dentée à côté du titre et choisissez **Langue**. Par défaut, **Langue de Windows** suit Windows et utilise l’anglais si la langue est indisponible. Le choix est mémorisé pour tous les onglets sans réinitialiser les machines. Les huit traductions figurent dans [Locales](../Locales).

Sous **Thème**, choisissez **Thème de Windows**, **Clair** ou **Sombre**. Le mode automatique suit les changements de Windows. Le choix manuel est conservé après redémarrage.

## Compilation et lancement

Sous Windows, installez un SDK compatible avec .NET 10, le SDK Windows pour la cible 10.0.26100.0 et les outils WinUI. Ouvrez [TuringMachineEmulator.slnx](../TuringMachineEmulator.slnx) dans Visual Studio, sélectionnez **x64** et lancez le projet.

Pour publier une version x64 autonome, exécutez ces commandes PowerShell dans le dossier du projet.

```powershell
dotnet publish .\TuringMachineEmulator.csproj -c Release -p:Platform=x64 -p:PublishProfile=FolderProfile --self-contained true -o .\Publish
.\Publish\TuringMachineEmulator.exe
```

Distribuez le dossier `Publish` entier avec ses bibliothèques, ressources et exemples.

### Exécuter les tests

```powershell
dotnet run --project .\Checks\Checks.csproj
```

Les tests vérifient les exemples, l’annulation, l’export, l’indépendance des machines, les règles incorrectes, le choix de la langue et les commentaires traduits.
