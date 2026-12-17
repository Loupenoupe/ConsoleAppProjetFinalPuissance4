# Puissance 4 en console

Le classique Puissance 4, jouable à deux sur le même ordinateur, directement dans le terminal. Projet écrit en C# avec .NET 10.

- Grille de 6 lignes sur 7 colonnes, avec des pions en couleur
- Détection des alignements horizontaux, verticaux et diagonaux
- Menu avec les règles, le jeu et la sortie

## Installation

Le jeu fonctionne sur Windows, macOS et Linux.

### 1. Installer le SDK .NET 10

| Système | Méthode |
|---|---|
| Windows | `winget install Microsoft.DotNet.SDK.10` |
| macOS | Installateur depuis la [page officielle .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) |
| Ubuntu | `sudo apt update && sudo apt install dotnet-sdk-10.0` |
| Autre Linux | Instructions sur la [page officielle .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) |

Fermez puis rouvrez le terminal, et vérifiez l’installation :

```bash
dotnet --list-sdks
```

Une ligne commençant par `10.` doit apparaître.

### 2. Télécharger le jeu

Sur la page GitHub du projet, cliquez sur **Code** puis **Download ZIP**, et décompressez l’archive. Vous pouvez aussi utiliser `git clone` avec l’adresse du dépôt.

### 3. Lancer la partie

Ouvrez un terminal dans le dossier du projet (celui qui contient le fichier `.slnx`), puis tapez :

```bash
dotnet run --project ConsoleAppProjetFinalPuissance4
```

Avec Visual Studio 2026, vous pouvez aussi ouvrir `ConsoleAppProjetFinalPuissance4.slnx` et appuyer sur **F5**.

## Comment jouer

Au menu, tapez un chiffre puis **Entrée** :

| Choix | Action |
|---|---|
| `1` | Afficher les règles |
| `2` | Lancer une partie |
| `3` | Quitter |

1. Le joueur 1 (`X`, jaune) commence, puis le joueur 2 (`O`, rouge) joue à son tour.
2. À votre tour, tapez un numéro de colonne de **0 à 6**, puis **Entrée**.
3. Le pion tombe jusqu’à la case libre la plus basse.
4. Le premier qui aligne **4 pions** (horizontalement, verticalement ou en diagonale) gagne.

Si la colonne est pleine ou hors de la grille, le même joueur rejoue.

## Jouer sur un ordinateur sans .NET

Vous pouvez créer une version autonome sur un ordinateur équipé du SDK, puis la copier sur un autre. Remplacez `win-x64` selon l’ordinateur **de destination** :

```bash
dotnet publish ConsoleAppProjetFinalPuissance4 -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -o dist
```

| Ordinateur de destination | Valeur |
|---|---|
| Windows (Intel/AMD) | `win-x64` |
| Windows (ARM) | `win-arm64` |
| Mac Apple Silicon | `osx-arm64` |
| Mac Intel | `osx-x64` |
| Linux (Intel/AMD) | `linux-x64` |
| Linux (ARM 64 bits) | `linux-arm64` |

Le programme se trouve dans le dossier `dist`. Sous Windows, lancez le fichier `.exe`. Sous macOS et Linux, ouvrez un terminal dans le dossier où vous l’avez copié :

```bash
chmod +x ConsoleAppProjetFinalPuissance4
./ConsoleAppProjetFinalPuissance4
```

macOS peut bloquer un programme non signé copié depuis un autre ordinateur. Dans ce cas, autorisez-le dans **Réglages Système > Confidentialité et sécurité**.

## Limites connues

- Saisir une lettre ou valider une ligne vide ferme le jeu avec une erreur.
- En cas de match nul, le message de victoire s’affiche quand même.
- Le message de fin n’indique pas le nom du gagnant : c’est le joueur qui a posé le dernier pion.
