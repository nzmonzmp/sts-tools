# sts-tools

Outils pour Slay the Spire 2 : analyse en ligne de commande de l'historique des parties (Python) et mod
du jeu STS Tools (C#). Dépôt public : ni donnée de joueur, ni secret, ni adresse de webhook dedans.

## Carte du dépôt

- Avant de toucher aux commandes d'analyse (`winrate`, `cards`, `relics`, `deaths`, `update-pools`) : lire
  `src/sts_tools/cli.py` et la section « Commandes » de `README.md`.
- Avant de toucher aux pools de cartes : lire `src/sts_tools/pools.py` ; `src/sts_tools/card_pools.json`
  est généré par `sts-tools update-pools` à partir de `sts2.dll`, ne pas l'éditer à la main.
- Avant de toucher au mod (`mod/src/`, `mod/StsTools.csproj`, `mod/StsTools.json`) : lire `mod/PROTOCOLE.md`
  (construire, installer, tester ; règles à respecter pour piloter le jeu) puis `mod/CHANGELOG.md` (reste
  à faire et fait, par fonctionnalité).
- Avant de piloter le jeu ou de lancer un test du mod : lire `mod/PROTOCOLE.md`, puis les outils de
  `mod/tools/` (`sts_test.py`, `sts_mp.sh`, `startup_loop.sh`), qui ont chacun leur usage en tête de fichier.
- Avant de toucher à l'envoi des rapports de bug et de plantage (`mod/src/Game/CrashUpload.cs`,
  `mod/src/Game/BugReport.cs`) : lire `relay/README.md` et `relay/worker.js` (le relais est entre le mod et
  Discord).
- Avant de lire ou supprimer des rapports : lire l'en-tête de `mod/tools/discord_reports.py`.
- Avant de publier le mod : lire l'en-tête de `mod/workshop/publish.sh` ; texte et images de la page dans
  `mod/workshop/description.txt` et `mod/workshop/screenshots/`.
- Avant de toucher aux tests : lire `tests/test_effets_exterieurs.py` ; les lancer par
  `python3 -m unittest discover tests`.
- `compendium.py` (racine) est un petit script d'essai de décompte des victoires, hors de l'outil installé.

## Ce qui ne se défait pas

- Les commandes d'analyse ne modifient jamais les sauvegardes du jeu : elles les lisent seulement.
- Une commande qui agit hors de la machine (suppression de messages Discord par
  `mod/tools/discord_reports.py delete`, publication par `mod/workshop/publish.sh`) demande confirmation
  et refuse de la sauter (`--yes`) hors d'un terminal ; ne pas contourner cette garde.
- Ce qui est propre à une machine ou secret reste hors du dépôt : `mod/StsTools.local.props` (chemin du
  jeu, adresses du relais et des webhooks, exclu par `mod/.gitignore`), jeton du bot Discord hors dépôt
  (voir l'en-tête de `discord_reports.py`), secrets du relais passés à `wrangler secret put`.
