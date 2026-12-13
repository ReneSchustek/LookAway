<div align="center">

<img src="src/LookAway.App/Assets/LookAwayLogo.png" alt="LookAway" width="120" />

# LookAway

**Vous rappelle de faire des pauses d'écran, sans vous déranger.**

[![CI](https://github.com/ReneSchustek/LookAway/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/ReneSchustek/LookAway/actions/workflows/ci.yml)
[![Release](https://img.shields.io/github/v/release/ReneSchustek/LookAway?sort=semver)](https://github.com/ReneSchustek/LookAway/releases/latest)

[Deutsch](README.md) · [English](README.en.md) · **Français**

![Rappel de pause avec les actions « Pause starten », « 5 Min später » et « Überspringen »](docs/screenshots/reminder.png)

</div>

LookAway est une application Windows légère, logée dans la zone de notification, pour toutes celles et
tous ceux qui travaillent beaucoup à l'écran. Elle tourne en arrière-plan, rappelle une pause selon un
rythme réglable et assombrit calmement l'écran pendant la pause. Sept modèles de pause sont proposés, et
chaque utilisateur Windows configure le sien. Toutes les données restent sur votre propre ordinateur.

## Fonctionnalités

- **Sept modèles de pause :** Pomodoro, Pomodoro modifié, rythme ultradien, Physical Counter, pauses
  courtes, basé sur les tâches et recommandation légale, plus des intervalles personnalisés
- **Écran de pause assombri :** une surimpression plein écran affiche le compte à rebours et
  l'exercice, et se ferme à tout moment avec **ÉCHAP**. Au choix sur tous les écrans, dans la couleur de
  votre choix, avec votre propre image ou avec l'une des quatorze images fournies (forêt, animaux, mer, coucher
  de soleil, montagnes, lacs)
- **Discret :** se met en pause en cas d'inactivité, retient les rappels tant que des applications
  plein écran tournent et repart de zéro après une absence prolongée
- **Actions de pause :** assombrir l'écran (DDC/CI) et mettre la lecture multimédia en pause
- **Statistiques et export CSV :** pauses par jour, semaine et année
- **Raccourcis globaux :** démarrer la pause, l'ignorer, activer « Ne pas déranger », librement
  réattribuables
- **Apparence claire et sombre**, trilingue (allemand, anglais, français), commutable à chaud
- **Mises à jour signées :** chaque paquet est vérifié contre une signature avant son installation

## Captures d'écran

Les captures montrent l'interface en allemand avec des données d'exemple, non des données réelles.

![Modèles de pause en cartes avec recherche et filtres](docs/screenshots/break-models.png)

![Statistiques avec vues par jour, semaine et année](docs/screenshots/statistics.png)

D'autres vues (écran de pause, paramètres, raccourcis) se trouvent sous
[`docs/screenshots/`](docs/screenshots/).

## Prérequis

- Windows 10 (version 1809) ou plus récent, y compris Windows 11
- Pour le développement, en plus le SDK .NET 10, voir [Développement](#développement)

## Installation

Version actuelle : **[v1.6.0](https://github.com/ReneSchustek/LookAway/releases/latest)**. L'application prête à l'emploi se trouve sur la
[page des versions](https://github.com/ReneSchustek/LookAway/releases/latest), en **Setup.exe** et en
**ZIP portable**.

**Setup.exe**

1. Télécharger `LookAway-Setup-<version>.exe` et l'exécuter.
2. L'installateur demande les droits d'administrateur et installe dans `C:\Program Files\LookAway`,
   avec une entrée du menu Démarrer et un démarrage automatique facultatif. Il remplace une installation
   antérieure dans le profil utilisateur ; paramètres et historique sont conservés. La désinstallation
   se fait via « Applications et fonctionnalités ».

**Portable**

1. Télécharger `LookAway-Portable-<version>.zip` et l'extraire dans un dossier quelconque.
2. Lancer `LookAway.exe`. En mode portable, toutes les données se trouvent à côté de l'EXE, pratique
   pour une clé USB.

> Les versions ne sont pas signées avec un certificat d'autorité ; Windows SmartScreen peut donc avertir
> au premier lancement (« Informations complémentaires » → « Exécuter quand même »). Le texte de la
> version indique le SHA-256 de chaque fichier, ce qui permet de vérifier un téléchargement avant de le
> lancer : `Get-FileHash .\LookAway-Setup-<version>.exe -Algorithm SHA256`.

Au premier démarrage, un assistant guide en trois étapes : langue, modèle de pause et démarrage
automatique. Ensuite LookAway reste dans la zone de notification : un clic ouvre le menu, un double clic
ouvre les paramètres.

## Utilisation

### Modèles de pause

| Modèle | Travail | Pause | Recommandé pour |
|---|---|---|---|
| Pauses courtes | 60 min | 5 min | Longues phases de travail calmes |
| Pomodoro classique | 25 min | 5 min | Travail concentré par étapes |
| Pomodoro modifié | 50 min | 10 min | Blocs de concentration plus longs |
| Rythme ultradien | 90 min | 20 min | Travail en profondeur selon le rythme naturel |
| Physical Counter | 40 min | 2 min | Posture et micro-pauses |
| Basé sur les tâches | jusqu'à 120 min | 10 min | Travailler jusqu'à une étape |
| Recommandation légale | 120 min | 15 min | Travail sur écran selon la réglementation |

### Raccourcis (par défaut)

| Action | Combinaison |
|---|---|
| Démarrer la pause | `Ctrl + Alt + P` |
| Ignorer / Reporter | `Ctrl + Alt + S` |
| Activer « Ne pas déranger » | `Ctrl + Alt + D` |

L'attribution se modifie dans les paramètres. Pendant une pause, « Ignorer / Reporter » la termine ;
c'est, avec **ÉCHAP**, la seconde façon de quitter la surimpression plein écran.

### Mises à jour

Si la recherche de mises à jour est active et qu'une nouvelle version existe, la zone de notification
affiche l'entrée « Mise à jour ». Une copie installée télécharge le nouveau programme d'installation et le
lance au clic ; une copie portable remplace ses fichiers et redémarre. Setup et ZIP portent chacun une
signature que LookAway vérifie avant l'installation, et le téléchargement passe exclusivement par HTTPS
depuis GitHub.

## Confidentialité

LookAway fonctionne entièrement en local. Paramètres, historique des pauses et journal se trouvent
uniquement sur votre appareil, sous `%APPDATA%\LookAway` (à côté de l'EXE en mode portable). Aucune donnée
d'utilisation ni télémétrie n'est envoyée. La seule connexion réseau est la recherche facultative de mises à
jour auprès de l'API publique des GitHub Releases ; elle peut être désactivée.

## Développement

Il faut le SDK .NET 10 avec le Windows App SDK (WinUI 3).

```powershell
dotnet build LookAway.slnx
dotnet test
dotnet run --project src/LookAway.App
```

Une seule instance tourne par utilisateur. Quitter une instance installée de LookAway avant de démarrer
depuis les sources ; si le démarrage automatique est activé, chaque démarrage y inscrit son propre chemin,
il faut donc relancer ensuite une fois la version installée.

Le programme d'installation, le ZIP portable et le paquet MSIX se construisent localement avec les scripts
sous `tools\` (le programme d'installation requiert Inno Setup) :

```powershell
tools\publish.ps1                         # dossier du programme et Setup.exe
tools\publish-portable.ps1 -Version <version>
tools\publish-setup.ps1 -Version <version>
```

L'architecture, la publication, la signature et les mesures sont décrites dans
[`docs/DEVELOPMENT.md`](docs/DEVELOPMENT.md) (en allemand) ; l'historique des versions se trouve dans
[`CHANGELOG.fr.md`](CHANGELOG.fr.md).

## Reprendre le développement

Pour reprendre le projet :

1. Cloner le dépôt et lancer `dotnet build LookAway.slnx`. Les tests se lancent avec `dotnet test` ; un état
   propre se compile sans avertissement et réussit tous les tests.
2. Quitter l'instance installée de LookAway avant de démarrer depuis les sources (voir
   [Développement](#développement)).
3. L'architecture, la publication, la signature et les mesures sont décrites dans
   [`docs/DEVELOPMENT.md`](docs/DEVELOPMENT.md) (en allemand), l'historique dans
   [`CHANGELOG.fr.md`](CHANGELOG.fr.md). Les versions publiées se trouvent sur la
   [page des versions](https://github.com/ReneSchustek/LookAway/releases/latest) ; les copies installées s'y mettent à jour.

## Limites

- Windows uniquement ; LookAway ne fonctionne ni sous macOS ni sous Linux.
- La lecture multimédia ne peut être mise en pause que pour les lecteurs dotés des commandes multimédias de
  Windows (Spotify, application Musique, Chrome, Edge, Firefox). VLC n'est pas pris en charge.
- L'assombrissement de l'écran via DDC/CI suppose que le moniteur le prend en charge.
- Les versions sont auto-signées et non certifiées par une autorité ; SmartScreen peut donc avertir.

## Licence

Licence MIT, voir [LICENSE](LICENSE).

Les images d'arrière-plan fournies sont dans le domaine public ou sous CC0 ; la source, l'auteur et la licence de
chacune figurent dans [`docs/bildnachweis.md`](docs/bildnachweis.md).

Les polices **Roboto Flex** et **Roboto Mono** fournies avec l'application sont sous licence SIL Open Font
License 1.1 ; les textes de licence se trouvent à côté des fichiers de police sous
`src/LookAway.App/Assets/Fonts/` (`OFL-roboto-flex.txt`, `OFL-roboto-mono.txt`). À l'exécution, LookAway ne
charge aucune police depuis le réseau.
