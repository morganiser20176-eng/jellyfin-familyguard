# FamilyGuard pour Jellyfin

[English](README.md) · Français

FamilyGuard est un flux local de validation parentale pour Jellyfin. Il permet à un administrateur de décider quels films et séries sont accessibles à chaque profil protégé, sans déplacer, supprimer, téléverser ou analyser les fichiers médias.

## Fonctionnalités

- Plusieurs profils protégés, chacun avec une étiquette autorisée et une étiquette « à vérifier ».
- Association facultative d’un profil à un compte Jellyfin, avec aperçu d’une mise à jour réversible de la politique native d’étiquettes autorisées. Une fois confirmée, cette protection est appliquée par le serveur à tous les clients authentifiés.
- Validation ou refus par lot depuis une file de revue.
- Préréglages d’âge explicables (3–4, 5–6, 7–9 et 10–12 ans) qui préremplissent des règles prudentes. Ce sont des points de départ, pas une autorité de classification.
- Règles prudentes, facultatives et déclenchées manuellement pour les médias récemment ajoutés, ainsi qu’une initialisation confirmée de la bibliothèque existante (limitée à 1 000 médias par passage).
- Journal local des 500 dernières décisions de marquage.
- Raccourci FamilyGuard dans l’administration Jellyfin.

FamilyGuard complète le contrôle parental natif de Jellyfin. Pour chaque compte enfant, conservez les restrictions natives et n'autorisez que l'**étiquette autorisée** configurée pour son profil.

La protection native est facultative. FamilyGuard affiche la politique avant/après et demande une seconde confirmation avant toute modification. Les autres étiquettes autorisées sont conservées et seul ce que FamilyGuard a ajouté peut être retiré par le plugin.

## Confidentialité et sécurité

- Aucun compte cloud, télémétrie, analyse, API externe ou classifieur distant.
- Aucun fichier média ni métadonnée de bibliothèque n'est transmis hors du serveur Jellyfin.
- FamilyGuard ne déplace, ne renomme et ne supprime aucun fichier média.
- Le plugin ne modifie que les étiquettes Jellyfin et sa propre configuration locale.
- Les décisions exigent une session Jellyfin administrateur avec élévation.

Consultez la [notice de confidentialité](PRIVACY.md) et la [politique de sécurité](SECURITY.md) avant l'utilisation pour un profil familial.

## Installation

Lorsqu'une version publique sera disponible, ajoutez cette adresse dans **Tableau de bord → Plugins → Gérer les dépôts → Ajouter** :

```text
https://github.com/morganiser20176-eng/jellyfin-familyguard/releases/latest/download/manifest.json
```

Redémarrez Jellyfin si demandé, puis ouvrez **Tableau de bord → Plugins → FamilyGuard**.

## Première configuration

1. Utilisez **Ajouter un profil enfant**, choisissez le compte enfant et un préréglage d’âge. Le profil reçoit des étiquettes FamilyGuard uniques.
2. Enregistrez, sélectionnez ce profil dans la file de validation, puis utilisez **Prévisualiser la politique** et **Activer la protection native**. Enregistrer un profil ne protège pas encore le compte.
3. Pour une bibliothèque existante, utilisez d’abord **Prévisualiser la bibliothèque existante**. L’initialisation confirmée n’ajoute que les étiquettes autorisée ou à vérifier du profil ; les genres bloquants restent non étiquetés et masqués.
4. Autorisez ou refusez la file de revue avec un compte administrateur. Utilisez le scan des médias récents pour les ajouts suivants.

## Compatibilité

La première version publique cible Jellyfin `10.11.11` et .NET 9. Les plugins Jellyfin dépendent de l'ABI : n'installez pas cette version sur un serveur en dehors de la plage déclarée.

## Communauté et retours

Les questions, rapports de compatibilité et propositions d'évolution sont les bienvenus dans les
[Discussions FamilyGuard](https://github.com/morganiser20176-eng/jellyfin-familyguard/discussions).
Indiquez la version de votre serveur Jellyfin lorsque vous signalez un problème.

## Licence

FamilyGuard est distribué sous [GNU GPL v3.0](LICENSE).
