# FamilyGuard pour Jellyfin

[English](README.md) · Français

FamilyGuard est un flux local de validation parentale pour Jellyfin. Il permet à un administrateur de décider quels films et séries sont accessibles à chaque profil protégé, sans déplacer, supprimer, téléverser ou analyser les fichiers médias.

## Fonctionnalités

- Plusieurs profils protégés, chacun avec une étiquette autorisée et une étiquette « à vérifier ».
- Association facultative d’un profil à un compte Jellyfin, avec aperçu d’une mise à jour réversible de la politique native d’étiquettes autorisées. Une fois confirmée, cette protection est appliquée par le serveur à tous les clients authentifiés.
- Validation ou refus par lot depuis une file de revue.
- Préréglages d’âge explicables (3–4, 5–6, 7–9 et 10–12 ans) qui préremplissent des règles prudentes. Ce sont des points de départ, pas une autorité de classification.
- Réconciliation guidée et confirmée de la bibliothèque (limitée à 1 000 médias par passage) : elle utilise les genres déjà présents dans Jellyfin et ne place en validation que les médias correspondant au périmètre de l’enfant ; les autres restent non étiquetés et masqués.
- Analyse toutes les 10 minutes les nouveaux films et séries indexés pour chaque profil enfant actif. Une correspondance sûre n’est autorisée automatiquement que si ce choix est activé sur le profil ; sinon elle rejoint la file de validation parentale. La tâche planifiée ne lance jamais de réconciliation complète et ne retire jamais une autorisation parentale.
- Nettoyage des anciennes étiquettes « à vérifier » lors d'une réconciliation complète, sans jamais retirer un média déjà autorisé manuellement par un parent.
- Suppression sûre d’un profil enfant : seules ses étiquettes autorisée/à vérifier sont retirées des films et séries, et seule son étiquette autorisée est retirée du compte Jellyfin associé. Les autres profils sont préservés.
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

1. Utilisez **Ajouter ou modifier un profil enfant**, choisissez le compte enfant et un préréglage d’âge, puis enregistrez. FamilyGuard crée des étiquettes uniques pour ce profil.
2. Dans **Préparer la sélection enfant**, utilisez **Voir ce qui serait sélectionné**. Le résultat distingue clairement le périmètre enfant, les médias hors périmètre, les genres bloqués et les métadonnées incomplètes.
3. Confirmez **Mettre à jour la sélection**. Seuls les candidats du périmètre reçoivent l’étiquette « à vérifier ». Les anciennes étiquettes de médias hors périmètre sont retirées ; une autorisation parentale n’est jamais retirée automatiquement.
4. Dans **Valider les dessins animés proposés**, autorisez ou laissez masquée chaque sélection. Activez ensuite la protection du compte afin que Jellyfin applique l’étiquette autorisée sur tous les lecteurs.

Après la configuration, la tâche **FamilyGuard: scan new child media** apparaît dans Tableau de bord → Tâches planifiées. Son intervalle initial est de 10 minutes, modifiable à cet endroit. Elle ne vérifie que les médias nouvellement indexés dans la fenêtre récente configurée pour le profil ; utilisez l’action guidée de bibliothèque complète lorsque vous souhaitez volontairement réconcilier une bibliothèque existante.

FamilyGuard n’invente ni genres ni classifications d’âge. Si les métadonnées Jellyfin sont incomplètes, un média du périmètre reste dans la file parentale ; un média hors périmètre reste masqué.

Supprimer un profil protégé retire volontairement le filtre de son compte. L’enfant ne doit pas utiliser ce compte tant que son nouveau profil n’a pas été créé et que la protection native n’a pas été réactivée.

## Compatibilité

La première version publique cible Jellyfin `10.11.11` et .NET 9. Les plugins Jellyfin dépendent de l'ABI : n'installez pas cette version sur un serveur en dehors de la plage déclarée.

## Communauté et retours

Les questions, rapports de compatibilité et propositions d'évolution sont les bienvenus dans les
[Discussions FamilyGuard](https://github.com/morganiser20176-eng/jellyfin-familyguard/discussions).
Indiquez la version de votre serveur Jellyfin lorsque vous signalez un problème.

## Licence

FamilyGuard est distribué sous [GNU GPL v3.0](LICENSE).
