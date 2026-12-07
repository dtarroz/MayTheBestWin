# MayTheBestWin

FPS multijoueur en réseau développé sous **Unity** avec le framework **Mirror** (networking haut niveau pour Unity).

---

## Présentation

**MayTheBestWin** est un jeu de tir à la première personne (FPS) en arène où plusieurs joueurs s'affrontent en réseau local ou sur Internet. Un joueur crée une partie (hôte) et les autres s'y connectent via son adresse IP. Le plus efficace remporte la partie.

## Caractéristiques principales

| Fonctionnalité | Détail |
|---|---|
| **Multijoueur en réseau** | Architecture hôte/client avec [Mirror](https://mirror-networking.com/) (Unity) |
| **Joueurs simultanés** | Jusqu'à **9 joueurs** connectés par partie |
| **Arme** | Tir au laser (raycast) avec trail visuel de balle et sons |
| **Classement par couleurs** | Le corps du joueur change de couleur selon son rang (9 couleurs) |
| **Score** | Frags (éliminations) et décès affichés en temps réel |
| **Vie & respawn** | Vie liée au rang ; respawn aléatoire sur des points de la carte |
| **Cartes** | Arène "Arena" |
| **Paramètres de match** | Durée (ex: 20 min) et nombre de frags (ex: 100) configurables |
| **Menus** | Principal, Créer / Rejoindre une partie, Options (nom du joueur, volume) |
| **HUD** | Frags, rang, vie, nom de la cible visée |

---

## Classement des joueurs (couleurs)

Le classement est au cœur du jeu. À chaque élimination :

1. Le joueur qui tire gagne **+1 frag**, la victime gagne **+1 mort**.
2. Les joueurs sont re-classés par nombre de frags (décroissant), puis par position.
3. Chaque rang est associé à une **couleur** qui s'affiche sur le corps du joueur :

| Rang | Couleur |
|---|---|
| 1 | Jaune |
| 2 | Vert |
| 3 | Orange |
| 4 | Bleu |
| 5 | Violet |
| 6 | Gris |
| 7 | Rouge |
| 8 | Marron |
| 9 | Noir |

Le rang influence aussi :
- **Le délai entre deux tirs** (`shootDelay = 1 / rang`) : le temps de recharge varie selon votre position au classement.
- **La vie à la respawn** : quand un joueur meurt, il réapparaît avec une vie égale à son rang actuel.

Le joueur local est toujours mis en évidence en **orange (`#FF8C00`)** dans la liste des joueurs et le tableau des scores.

---

## Multijoueur

Le jeu utilise **Mirror** en mode hôte/client :

- **Créer une partie** : vous devenez l'hôte. Votre adresse IP publique s'affiche pour que vos amis puissent se connecter. Vous choisissez la carte, la durée et le nombre de frags, puis lancez la partie.
- **Rejoindre une partie** : saisissez l'adresse IP de l'hôte et connectez-vous.
- Jusqu'à 9 joueurs peuvent être connectés simultanément.
- Pendant la partie en cours, les nouvelles connexions sont refusées par le serveur.

---

## Menus et interface

- **Menu principal** : création de partie, rejoindre, options, quitter.
- **Créer / Rejoindre** : configuration de la partie (carte, temps, frags), liste des joueurs connectés avec indication de l'hôte.
- **Options** : nom du joueur et volume sonore (sauvegardés).
- **HUD (pendant la partie)** : frags max / votre frags, temps, votre rang / total, votre vie, nom de la cible visée.
- **Tableau des scores** (touche Score) : liste des joueurs, frags et décès.

---

## Contrôles (clavier/souris)

| Action | Touche |
|---|---|
| Se déplacer | ZQSD / Flèches |
| Regarder autour de soi | Souris |
| Tirer | Clic gauche / Fire1 |
| Afficher le score | Touche Score |

---

## Installation / Prérequis

- **Unity**
- Le projet utilise le package **Mirror** pour le réseau
- Ouvrez le dossier dans Unity Hub, puis ouvrez la scène `Assets/Main.unity`

---

## État du projet / À faire

Le projet est en développement actif. Quelques pistes depuis le fichier `Assets/A faire.txt` :

- Afficher l'IP du serveur uniquement sur le menu de création
- Limiter la taille des noms des joueurs
- Gérer la disparition du curseur après déconnexion/reconnexion
- Ajouter plus de points de respawn que de joueurs sur la carte
- Détection de mur pour les tirs (les tirs traversent actuellement les murs)
- D'autres cartes, modes en équipe, bonus
- Menu pause, image de démarrage, refonte du menu général

---

## Licence

Ce projet est distribué sous la licence MIT. Voir le fichier [LICENSE](LICENSE).

---

## Crédits

Assets audio utilisés :
- 3 Leaf Productions - Audio Pack
- CasualGameSounds
- SOUND ATELIER - Operation Sounds FREE
- Action SFX Vocals
- Minimal UI Sounds
