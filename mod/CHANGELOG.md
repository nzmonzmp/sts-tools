# STS Tools : suivi du mod

Ce qui reste à faire, puis ce qui est fait, par fonctionnalité. Les protocoles de test et les repères techniques sont
dans [PROTOCOLE.md](PROTOCOLE.md).

## À faire

Rien pour l'instant.

## Fait

### Stats des reliques

Sous la description de chaque relique possédée (survol), mises à jour en direct, les mêmes stats que les cartes
(dégâts, Block, énergie, cartes, or, soins, pouvoirs donnés et leurs effets), avec le total, la moyenne par combat, la
moyenne par tour et le combat en cours (part des dégâts et du Block du joueur pour les bonus).

Bonus indirects, pour les cartes comme pour les reliques : Block en plus (Dexterity, Pael's Legion), pioche du début de
tour, énergie (gains augmentés, énergie de chaque tour), or, PV perdus évités (Tungsten Rod), pouvoirs donnés en plus,
cartes rejouées. Effets à la prise d'une relique : PV max, or, cartes ajoutées, retirées, améliorées (deck ou combat),
transformées ou enchantées, potions et emplacements de potion. Aussi : énergie et étoiles économisées sur le coût des
cartes, ennemis étourdis, orbes évoquées, emplacements d'orbe, forge (Sovereign Blade), Block gardé d'un tour à l'autre
(Calipers, Barricade), mort évitée (Lizard Tail, avec ses PV rendus), cartes gardées en main (Runic Pyramid, seulement
celles qui auraient été défaussées), tour en plus, X augmenté (Chemical X), coups et déclenchements d'orbe en plus,
debuffs évités (Artifact), cartes améliorées ou enchantées en entrant dans le deck (œufs, Fresnel Lens), or économisé en
boutique, soins en plus au feu de camp, choix de cartes, récompenses et options de feu de camp en plus, potions
imposées, trésors sautés (Silver Crucible), cartes améliorées ou enchantées en vitrine puis achetées, articles remis en
stock (The Courier), salles inconnues sans combat (Juzu Bracelet, Golden Compass), déplacements libres (Winged Boots),
PV retirés aux ennemis (Fur Coat), valeur des orbes en plus (Focus…), salles du chemin doré (Golden Compass). Lignes
affichées selon le code de la carte ou de la relique, les autres à part.

### Stats de combat

- Onglet Combat (total du combat, ce tour, par tour) avec les mêmes stats que les cartes, pour les cartes du joueur,
  dont les dégâts bonus (Force, debuffs), les dégâts évités grâce à Weak et les soins ; dégâts subis et bloqués.
- Onglet Support (multijoueur seulement) : ce que chaque joueur a donné à ses alliés (énergie, cartes créées, cartes
  piochées par un effet, Block, buffs, PV rendus) par ses cartes, reliques, potions et les pouvoirs qu'il a donnés ;
  combat en cours, partie, moyenne par combat ; sauvegardé avec la partie. Dégâts bonus donnés aux alliés (Vulnerable
  posé sur un ennemi, Force donnée à un allié) et dégâts évités aux alliés (Weak posé sur un ennemi), partagés au
  prorata entre les joueurs qui ont donné le pouvoir. Orbes placées chez un allié (Ignition) et leurs effets. Vérifié
  dans une vraie partie à plusieurs.

### Aperçu des cartes jouées et des potions

GUI ouvert, en visant une créature (ou en entrant dans la zone de jeu pour une carte sans cible), un encadré à côté de
chaque créature concernée : dégâts, part qui passe le Block, coup fatal, étourdi, pouvoirs, Block, PV perdus (épines…),
énergie, pioche, orbes ; dégâts annoncés évités par monstre ; pour le joueur, dégâts évités jusqu'à l'attaque des
ennemis (fin de tour comprise : Plating, Burn, poison…) et bilan si la carte coûte des PV ; en multijoueur, la même
chose pour chaque allié (ennemi tué avant son attaque, Weak, Block donné…), les attaques calculées contre lui. Potions
aussi (au survol de la cible pour celles qui visent, au survol de l'emplacement pour les autres).

Calculé en jouant la carte à blanc avec le code du jeu (`PlaySimulation`) : écouteurs copiés, commandes interceptées,
hasard remis en place ; moyenne si le hasard intervient, fourchette si un choix du joueur intervient, effet combiné des
cartes choisies pendant un écran de choix (Sly, épuisement…).

Aussi : fin de tour séparée (« End of turn: »), cibles au hasard des cartes jouées par un effet (fourchette et
espérance), bouton de fin de tour (tête de mort si terminer le tour tue le joueur, tour supplémentaire de Pael's Eye),
Sandpit, réactions aux pouvoirs donnés (Vicious), tête de mort sur les monstres qui mourront sans rien faire (rouge :
avant d'agir ; violet : après, Doom) et sur ceux que la carte tue à coup sûr ; tête de mort rouge sur le joueur et sur
Osty quand terminer le tour les tuera (à chaque tirage si le hasard intervient). Têtes de mort sans ZIndex : sous la
main, les écrans de choix et les menus (elles passaient par-dessus les cartes). Lignes « Forge +n » (Regent), « Discard »
et « Sly played » (Survivor, Acrobatics…), « Ends your turn » (Void Form). Cartes créées séparées par type (« Attacks created »,
« Statuses created »…), comme dans les stats des cartes et l'onglet Combat. Réactions aux coups des ennemis qui font
perdre des PV, jouées après leurs attaques (Self-Forming Clay : Block au prochain tour, visible dans End turn et dans
l'effet d'une carte qui évite la perte de PV) ; ce qu'elles font aux ennemis arrive après leur attaque.
Fin de tour : les cartes Ethereal de la main sont épuisées comme dans le jeu (Ascender's Bane…), avant les cartes à
effet de fin de tour (épuisées elles aussi si elles sont Ethereal) : Feel No Pain et les autres réactions à
l'épuisement comptent (Block avant l'attaque des ennemis).

Corrigé : viser la Lagavulin Matriarch endormie fermait le jeu au deuxième aperçu. Le premier arrêtait pour de vrai ses
« Z » (effet libéré, que le champ du monstre remis après la simulation désignait encore) ; les arrêts d'effets visuels
(`Stop` des nœuds `Nodes.Vfx`) sont maintenant bloqués pendant les aperçus, comme les autres animations directes.
Reproduit puis vérifié corrigé en partie de test (rapport de plantage du 2026-11-22).

Corrigé : viser les Decimillipedes avec une attaque qui tue tous les segments faisait disparaître leurs intentions.
La mort du dernier segment (Reattach) cache les intentions de tous ; `NCreature.AnimHideIntent` et `SetIsInteractable`
sont maintenant bloqués pendant les aperçus.

Corrigé : Rain Shot (et Omnislice) annonçaient sur les autres ennemis les dégâts de la cible plus la Force (16 au lieu
de 14 avec 2 de Force). Le jeu leur inflige les dégâts déjà calculés avec seulement les plafonds (`ModifyDamageHookType.Cap`) ;
l'aperçu reprend maintenant ce paramètre de `CreatureCmd.Damage`. Vérifié en partie de test (20 annoncés et infligés aux
deux Cultistes).

Corrigé (tests de toutes les classes, 2026-11-23) : l'aperçu oubliait
- les réactions au Block gagné (`BeforeBlockGained`/`AfterBlockGained` : Juggernaut, Beacon of Hope) ;
- l'épuisement de la carte jouée elle-même (Exhaust, ou Corruption via `ModifyCardPlayResultLocation`) : Feel No Pain,
  Dark Embrace n'y réagissaient pas (Offering, Fiend Fire, Skills sous Corruption) ;
- les étoiles dépensées (`AfterStarsSpent` : Child of the Stars).
Chacun reproduit puis vérifié corrigé en partie de test (aperçu = résultat réel).

Fourchettes des quantités (dégâts, pioche, PV perdus…) ramenées à 0 au minimum : comparées à la fin de tour sans la
carte, elles pouvaient passer sous 0 (Dualcast qui retire une orbe Lightning : « Damage -1.5–14.5 », maintenant
« 0–14.5 »).

Corrigé : la fin de tour simulée restait dans le camp du joueur pendant le tour ennemi ; Inferno comptait donc les
dégâts des attaques ennemies comme s'ils étaient pris pendant le tour du joueur (6 dégâts annoncés sur chaque ennemi). La
simulation passe maintenant au camp ennemi au même moment que le jeu (`SwitchSides`), puis remet le camp réel. Ce
correctif s'applique aussi à Rupture et Demon Tongue. Vérifié en partie de test : l'aperçu n'annonce plus rien et le
Nibbit garde ses PV.

Corrigé : une carte qui tue le dernier ennemi annonçait encore ce que le jeu n'applique plus une fois le combat fini.
C'était le cas du Block d'Ornamental Fan sur la 3e attaque, et plus généralement de `AfterCardPlayed`, des rejeux, du
Block gagné et de la fin de tour. La simulation s'arrête maintenant comme le jeu (`CombatManager.IsEnding` : plus
d'ennemi principal en vie, sauf `ShouldStopCombatFromEnding`) et ne garde que les dégâts évités. Vérifié : la Strike
qui tue le dernier Nibbit n'annonce plus de Block.

Corrigé : un ennemi tué tout de suite par la carte n'est plus comparé à la fin de tour. Avant, Dualcast qui tuait
maintenant un ennemi que l'orbe Lightning aurait tué en fin de tour n'annonçait que « Damage 2 » ; il annonce maintenant
« Damage 8 », les dégâts de l'évocation. Vérifié en partie de test : contre un Nibbit à 3 PV, et contre trois slimes à
3 PV (chances de mort de 50 à 75 % pour chacun).

Pont de test : la partie de test n'est plus suivie après le retour au menu. Sinon, à la fermeture du jeu,
`run_card_stats.json` recevait les stats de la partie de test à la place de celles de la vraie partie.

### GUI

- Déplaçable (en-tête), hauteur réglable (poignée du bas, double-clic : automatique), toujours dans l'écran et sous la
  barre du haut, repliable (flèche, touche Collapse GUI).
- Bouton de la barre du haut (avant la carte) : icône de suivi de stats (barres crème et courbe orange montante,
  contours fins), agrandie autour de son centre au survol.
- Onglet Combat en deux sous-onglets : Stats (le contenu d'avant) et End turn, ce que donnerait la fin du tour
  maintenant, d'après la même simulation que le bouton de fin de tour et les têtes de mort : PV perdus et PV restants
  (mort, mort évitée), Osty, tour supplémentaire, attaque de chaque ennemi au moment d'attaquer (mort avant d'agir, ou
  après), effets de la fin de tour sur chaque créature (Block, Burn, poison, pouvoirs…), moyenne des tirages si le
  hasard intervient (jamais ceux du jeu). Équipe : PV de chaque joueur. Seulement pendant le tour des joueurs.
  Options : « Show the End turn sub-tab (Combat) » (caché, plus de barre de sous-onglets), et nouveau moment
  « When your turn starts » pour changer d'onglet automatiquement. Guide du mod mis à jour.

### Multijoueur

- Totaux par joueur (cartes, dégâts subis et bloqués, Osty, soins), sauvegardés pour chaque joueur ; dans le panneau,
  rangée des joueurs (toi, chaque coéquipier, l'équipe) pour les onglets Deck, Combat et Game ; infobulles des reliques
  des coéquipiers.
- Le mod ne change rien à l'état de la partie et déclare ne pas toucher au gameplay : les autres joueurs n'ont pas
  besoin de l'avoir. Vérifié dans une vraie partie avec un joueur sans aucun mod : pas de désynchronisation, noms des
  joueurs, sauvegarde et reprise.
- Dégâts annoncés par les ennemis pour chaque joueur dans l'onglet Combat (une ligne par joueur pour l'équipe),
  calculés contre ce joueur ; pendant le tour des joueurs, avec la fin de tour simulée.

### Carte : aperçu des salles

GUI ouvert, au survol d'une salle pas encore faite, un encadré dit ce qui peut y arriver, jamais ce qui va vraiment
arriver (rien n'est lu de la graine ni des listes tirées par le jeu en début d'acte) :
- combat, élite, boss : ennemis possibles (rencontres faciles ou difficiles selon le nombre de combats d'ici là, moins
  celles que le sac du jeu ne peut plus tirer), or (fourchette, avec Bowler Hat, Ectoplasm, Amethyst Aubergine,
  Poverty), chance de potion, récompenses de cartes (Prayer Wheel, White Star, Vintage) et rareté, reliques (Black Star,
  Lava Rock) et rareté ;
- « ? » : chance de chaque issue (événement, combat, marchand, trésor, élite) avec les règles du jeu (marchand exclu
  après un marchand ou avant des marchands seulement, Juzu Bracelet, Golden Compass, Lantern Key, Dowsing, première
  partie), puis les ennemis et gains d'un combat et d'un trésor ;
- trésor : or et relique ; feu de camp : soin ;
- marchand (et « Si marchand » d'un « ? ») : ce qu'il peut vendre et à quels prix, jamais ce qu'il vendra (tiré en
  entrant) : 5 cartes du personnage (rareté avec la chance courante du joueur et les combats d'ici là ; un type sans
  carte de la rareté tirée prend la suivante, comme le jeu ; une carte à moitié prix), 2 incolores, 2 reliques au
  hasard et 1 de boutique, 3 potions, retrait de carte (plus cher après chaque retrait, fourchette s'il peut y avoir
  des marchands d'ici là ; Hoarder : pas de retrait). Prix de base ±5 % (reliques ±15 %), réduits par Membership
  Card et The Courier (remise en stock) ; œufs et Fresnel Lens. Blitz : 6 offres, 3 choix.

Marchand en catégories (cartes, incolores, reliques, potions, services) et trois colonnes (nom, chance, prix). Une
icône par ligne et par titre de catégorie : la sienne (salles de la carte, or, potion, carte, relique, retrait, solde,
reliques possédées), sinon celle de la ligne ou du groupe dont elle dépend.

Chances moyennées sur tous les résultats possibles des salles d'ici là ; fourchette selon les chemins ; déplacement
libre (Winged Boots, Flight) pris en compte. Cartes proposées : Lasting Candy, amélioration à partir de l'acte 2,
Molten, Toxic et Frozen Egg, Lava Lamp, Silver Crucible, Glitter, Silken Tress, Fresnel Lens, Wing Charm ; Big Game
Hunter ; Wongo's Mystery Ticket. Petite image fixe des monstres à droite de chaque rencontre (`EncounterVisuals`, même
rendu que l'écran Stats), dans leur animation de départ.

Soins en entrant dans la salle (une ligne par relique) : Pantograph et Bath Robes au boss, Eternal Feather au feu de
camp (taille du deck actuel), Planisphere dans un « ? », Meal Ticket chez le marchand. Le marchand, qui n'avait pas
d'encadré, en a un quand une relique le soigne. Avant ce correctif, seul le soin du feu de camp était affiché ; il est
maintenant marqué « (rest) ».

Place de l'encadré : il ne se met plus à côté de la salle survolée, où il cachait les autres choix possibles. Il va
dans la marge à gauche ou à droite des salles, de préférence celle où il ne couvre pas le GUI ; si aucune marge n'est
assez large, il se met contre le bord gauche de l'écran. Les marges sont mesurées depuis le centre des icônes, car le
nœud d'une salle est plus large que son icône. Vérifié avec le GUI replié (marge de gauche) et déplié à gauche (marge
de droite).

### Carte : chercheur de chemins

Onglet « Path finder » du GUI, seulement quand la carte est ouverte. Classement « Importance » (▲ ▼) des types de salles
(marchands, élites, feux, « ? », combats), appliqué dans l'ordre sur tout l'acte : Max, Min, exactement n ou au moins n
(bouton ≥), respecté strictement (nombre impossible en rouge). Nombres proposés : ceux qui restent possibles une fois
les types au-dessus appliqués. Meilleurs chemins tracés sur la carte (couleur du premier type), tous ensemble (« Show
all ») ou un par un (◀ ▶) ; composition de l'acte en suivant le chemin ; sauts libres marqués d'un trait doré ; au-delà
de 300 chemins à égalité, « N+ ». Bouton « Draw » (solo et multijoueur) : dessine les chemins avec l'outil de dessin
du jeu ; ils restent sur la carte GUI fermé et, en multijoueur, les autres joueurs les voient même sans le mod. Choix
gardés dans les réglages. Vérifié contre une énumération brute (76 chemins sans saut, 266 131 avec 3 sauts).

Placement de chaque type du classement, au même rang que son nombre (appliqué juste après) : Early (étage moyen le
plus bas), Late (le plus haut), Grouped (le moins d'étages entre la première et la dernière salle), Spread (le plus
grand écart minimal entre deux salles qui se suivent), sur tout l'acte (salles faites comprises). Un clic sur le choix
le retire ; pas de placement pour les types Any. La recherche garde pour chaque suite de chemin, en plus de sa
composition, ce qu'il faut pour juger les placements choisis (temps noté dans le log au-delà de 200 ms).
Couleurs dans l'onglet : nom de chaque type dans sa couleur (celle du tracé), barre de sa couleur à gauche de ses
rangées « Count » et « Where », choix en surbrillance dans sa couleur (Any en cyan), types Any atténués, noms du tableau
de composition de l'acte colorés (coffres en or).

Deux options (onglet Mod, section Path finder, décochées par défaut), seulement quand le chercheur tourne (carte et GUI
ouverts, onglet affiché) : en clavier seul, focus sur la prochaine salle du chemin choisi (quand les chemins changent,
si le focus est sur la carte, et chaque fois que le jeu remet son focus par défaut) ; chemin suivi tout seul : seulement
quand la carte s'ouvre par Continuer (pas en l'ouvrant pour la regarder, même chez un marchand où le départ est permis
dès l'entrée, ni en sortant d'un Ancien), vote pour la prochaine salle du chemin choisi comme un clic, une fois par salle ;
en solo, le choix est sauté (départ aussitôt), à plusieurs le vote est immédiat (pas si le joueur a déjà voté, s'il
dessine, ni avant le tutoriel de la carte).

Chemin tracé à la main : bouton « Pick rooms », puis clic gauche sur les salles de la carte (pris avant le jeu : ni
vote ni déplacement tant que le mode est actif et l'onglet affiché). Une salle atteignable depuis la dernière choisie
est ajoutée ; plus loin, elle est reliée par l'un des meilleurs chemins s'il y passe (sinon le premier trouvé, sauts
libres compris) ; sinon reliée à une salle choisie plus tôt. Clic sur une salle choisie : retirée avec celles d'après ;
sur la salle actuelle (ou « Clear ») : tout est retiré. Les salles choisies commencent tous les chemins, la recherche
complète la suite (elles comptent comme faites pour le classement) ; jusqu'au boss, le chemin est affiché tel quel.
Trait crème par-dessus ; « Draw » les dessine aussi. Gardées pour la carte en cours, retirées une fois atteintes ;
sauvegardées (settings.json, avec la graine, le début de la partie et l'acte) : retrouvées après Save and Quit /
Continue ou un redémarrage du jeu, oubliées dans une autre partie ou à l'acte suivant.
En mode Pick, le clic droit maintenu sur la carte trace un trait du mod (doré, visible pendant le tracé, pas l'encre
du jeu : le crayon du jeu est coupé au clic droit tant que le mode est actif, les autres joueurs ne voient rien) ; au
relâchement, les salles à moins d'un demi-écart entre rangées disent de quelle rangée à quelle rangée il va ; sur ces
rangées, le chemin possible le plus proche du trait (somme des distances, un saut libre coûte un demi-écart) devient les
salles choisies, et le trait disparaît. Celles d'avant ces rangées sont gardées (le trait prolonge ou remplace la
suite), sauf si le trait suit mieux la carte en partant de plus bas (salle qu'elles ne permettent pas d'atteindre) ;
l'écart comblé de préférence par l'un des meilleurs chemins. Simple clic droit sur une salle : comme un clic gauche.
Hors du mode Pick, le clic droit reste le crayon du jeu, jamais lu.
Case « Pick rooms » aussi sur l'écran de la carte, à droite des outils de dessin du jeu (apparaît et disparaît avec
eux, carte ouverte, GUI ouvert ou non) : la même que celle de l'onglet ; cochée, elle ouvre le GUI déplié sur l'onglet
Path finder ; atténuée quand le mode est actif mais l'onglet pas affiché (les clics vont alors au jeu).

### Fast mode (combats, Save and Quit et Continue sans animations qui les rallongent)

Option « Fast mode » (onglet Mod des options du jeu, section Combat, décochée par défaut), sans rapport avec le GUI :
pendant un combat, la vitesse du jeu passe au mode Instant prévu par le jeu (sa commande de console « instant ») : plus
d'attente après les attaques, effets, intentions et tours des ennemis, cartes qui changent de pile presque
instantanées, pas d'attente des morts. Le réglage du joueur (Normal ou Fast) revient à la fin du combat ; c'est
toujours lui qui est écrit dans les préférences et montré par la case Fast mode des options du jeu, même ouvertes en
combat (changé en combat, il est gardé). Restent celles du réglage du joueur, car rien ne les attend : apparition des
barres de vie et du Block, effet de disparition des monstres morts. Ce que le combat attend encore, les déplacements de cartes
(pioche, défausse, carte jouée, épuisée, pouvoir, cartes de fin de tour comme Burn), va 10 fois plus vite : tweens
attendus avec la salle de combat pour propriétaire (les effets visuels attendent les leurs, avec eux-mêmes pour
propriétaire, et ne changent pas). Reste à la vitesse du jeu : l'effet de transformation d'une carte (rare en combat).
Aussi pendant « Save and Quit » (menu pause) et « Continue » (menu principal), du clic jusqu'au fondu d'entrée qui les
termine (menu principal, partie chargée ; secours : 20 s) : plus de fondu de sortie (0,8 s attendues) ni d'entrée
(menu : 2 s, partie : 0,8 s attendues), entrée dans la salle sans animation.

### Écran Stats (menu principal)

Bouton « Stats » sous Compendium : historique des parties (taux de victoire, cartes, reliques, défaites, rencontres avec
l'image des monstres) ; bouton « ? » aligné sur Reload et Close. Ligne survolée mise en évidence (fond clair), comme dans les tableaux
du GUI (Combat, Support, types de cartes), pour suivre une ligne d'un bout à l'autre.

### Options du jeu : onglet Mod

Onglet Mod des options (aussi depuis le menu principal), sous-onglets Options et Input (touches du mod, par mode de
contrôle). Lignes copiées de celles du jeu, séparées par ses traits ; gardées dans `settings.json`, appliquées tout de
suite :
- GUI : ouvert tout seul au lancement ou à la reprise d'une partie ; onglets visibles ; onglet et état à l'ouverture ;
  section « GUI at key moments » : au début d'un combat, au début du tour, à la fin du combat, chez un marchand et à
  l'ouverture de la carte (Path finder possible), GUI ouvert ou fermé tout seul (« No change » par défaut) et onglet choisi (« None » par défaut : rien n'est imposé) ;
- GUI : côté vers lequel il s'élargit quand son contenu est plus large (Left par défaut, bord droit fixe ; Right,
  bord gauche fixe ; None, largeur fixe et défilement horizontal) ;
- GUI ouvert : aperçu des cartes et des potions, têtes de mort, stats des reliques, aperçu des salles ; Path finder
  caché : chemins plus tracés ;
- Path finder : focus sur la prochaine salle en clavier seul, chemin suivi tout seul (décochées par défaut) ;
- « Simulations for random effects » : nombre de simulations moyennées quand le hasard intervient (aperçus, têtes de
  mort, dégâts annoncés) : 4, 8, 12 (par défaut), 16 ou 24 ; plus, c'est plus précis mais plus lent ;
- rapports de plantage : Ask, Always, Never ; rapports de bug : nom par défaut, logs et partie joints par défaut ;
- boutons « ? » du guide (GUI, Stats, onglet Mod).

### Menu principal

- Recentré : espace libre en hauteur réparti 3/4 au-dessus du logo, 1/8 entre le logo et la liste, 1/8 sous la liste.
- Boutons « Stats » et « Report a bug ».
- Logo Discord dans le coin en haut à droite (le bouton des notes de version et la version du jeu décalés d'un cran à
  gauche) : ouvre l'invitation https://discord.gg/wEB5NVwZPX.

### Guide du mod

Guide plein écran dans le style des options du jeu (pages GUI, Combat, Map, Stats, Settings ; icône du jeu par page ;
flèches de choix ; bouton retour). Ouvert tout seul au premier menu principal avec le mod (`GuideSeen`), puis par les
boutons « ? ». Gauche et droite changent de page, Échap le ferme sans fermer ce qu'il y a derrière.
Réécrit le 2026-11-22 pour être lu d'un coup d'œil : une idée par ligne, mot-clé en tête, détails retirés (ils
sont dans les infobulles et les options) ; couleurs des têtes de mort (rouge, violet) dans le texte.
Moins austère : chaque ligne en carte (fond arrondi, icône du jeu à gauche, liseré de la couleur de la page) ; une
couleur par page (GUI or, Combat rouge, Map aqua, Stats bleu, Settings orange), reprise par le titre.

### Rapports de bug et de plantage

- Journal de session (`user://StsTools/reports/session` : contexte, log du jeu, actions du mod, exceptions, trace de
  l'aperçu en cours, rapport de gel après 10 s sans image). Archivé au lancement suivant si le jeu a planté (pas après
  une fermeture normale, un SIGTERM ou une fin de session graphique (déconnexion, arrêt de l'ordinateur), sauf gel), et proposé à l'envoi au menu principal (Send, Always send, Don't send,
  Never ask).
- Bouton « Report a bug » (menu principal, menu pause) : description, nom, journal, log et partie en cours joints.
- Anti-spam (`ReportLimits`, `sent.json`) : 5 rapports de bug par heure, 60 s entre deux, pas deux fois la même
  description en 24 h ; 3 plantages par heure ; un plantage déjà signalé incrémente « Seen again: N times » sur le
  premier message au lieu d'en envoyer un autre.
- Relais (`relay/`, Cloudflare Worker `sts-tools-reports`) entre le mod et Discord : les webhooks ne sont plus dans la
  DLL ; le relais vérifie la forme, limite par joueur et par adresse IP, compte les doublons de tous les joueurs, fait
  un fil par joueur si le salon est un forum. Webhooks recréés depuis (les anciennes adresses étaient dans des DLL déjà
  données).
- Bug réglé : `tools/discord_reports.py delete <id>…` supprime ses rapports.

### Serveur Discord (2026-11-20)

Serveur public, en communauté Discord, invitation permanente https://discord.gg/wEB5NVwZPX, icône
`assets/icon.png` (`tools/make_icon.py`).
- INFO, lecture seule : welcome (règles, installation, overlay Steam, invitation), announcements.
- COMMUNITY : help (message épinglé : problèmes connus), suggestions (forum), discussion (messages système de Discord).
- REPORTS (PRIVATE) : crash-reports, bug-report, mod-updates ; invisibles pour les joueurs, lisibles par le bot.
- Rôle Moderator (messages, exclusions, bannissements, fils, journal d'audit) sans accès aux rapports.
- Vérification moyenne, filtre des médias explicites, notifications sur mentions, AutoMod (spam, mentions en masse).

### Steam Workshop (2026-11-20)

Item public https://steamcommunity.com/sharedfiles/filedetails/?id=3843151947 (id dans `workshop/item_id.txt`), avec
`dist/StsTools`, l'icône `assets/icon.png` et la description `workshop/description.txt`. `workshop/publish.sh
[public|friends|unlisted|private] ["note"]` reconstruit le mod et met l'item à jour par l'API Steam (SteamUGC) du client
connecté, sans identifiants ; Steam en snap : l'outil est lancé dans le snap (`snap run --shell steam`).
Vérifié : abonné à l'item et sans copie dans `mods/`, le jeu charge le mod depuis le dossier du Workshop, sans erreur.
Discord : messages welcome (Install) et help (épinglé) modifiés par le bot : Workshop d'abord, installation à la main
ensuite ; annonce de la 0.1.0 dans announcements (lien du Workshop), publiée aux serveurs qui suivent le salon.
Galerie (2026-11-21) : 7 captures dans `workshop/screenshots` (aperçu en combat, aperçu de salle, stats de relique,
Path finder, écran Stats, aperçu de potion, options), envoyées par `publish.sh` (retire les images déjà publiées).

### Mod donné aux joueurs

- Build normale (`dist/StsTools`) sans aucun outil de test : pont de test, commandes de console du mod (`allrelics`,
  nom d'une relique ou d'une carte pour la gagner) et parties de test (`test_history`) seulement dans la build de test.

### Corrigé

- 2027-01-01 : un aperçu pouvait poser pour de vrai les pouvoirs de la carte visée (jusqu'à la 0.1.11 comprise), puis la
  carte les posait encore : Accelerant ou énergie du tour suivant en double, poison sans icône (l'affichage est bloqué
  pendant une simulation). Les commandes du jeu n'étaient interceptées qu'au premier aperçu ; si beaucoup de cartes
  avaient déjà été jouées (GUI fermé), .NET avait recopié `PowerCmd.Apply` dans la méthode générique qui l'appelle, et
  cette copie échappait au patch. Interception posée maintenant au menu principal. Sécurité en plus : si un calcul
  (aperçu, ou fin de tour, qui n'était pas contrôlée) change la partie, tous les aperçus s'arrêtent jusqu'au prochain
  lancement du jeu et un avis le dit au joueur (`PreviewStopped`). Reproduit dans le jeu puis corrigé : voir
  PROTOCOLE.md, « Aperçu qui change la partie ».
- 2026-11-22 : orbes dans l'aperçu. Évoquer une orbe ne faisait rien (dégâts de Lightning ou de Dark absents) ;
  maintenant évocation (première ou dernière), passif déclenché par une carte, orbe placée qui évoque la première quand
  les places sont prises. Pendant la simulation, la vraie file d'orbes contient les orbes simulées (remise ensuite) :
  Consuming Shadow évoque l'orbe placée par la carte, la fin de tour ne déclenche plus une orbe évoquée.
- 2026-11-22 : pont de test : `fakemp` refuse de démarrer pendant une partie en cours ; son échec laissait les
  sauvegardes de la vraie partie bloquées.
- 2026-11-22 : un ennemi que Doom tue à la fin de son tour attaque quand même. Les attaques des ennemis étaient
  calculées après la fin de leur tour : l'aperçu montrait ses dégâts comme évités, et la tête de mort du joueur ou
  d'Osty pouvait manquer.
- 2026-11-21 : gel au début du tour (Fool avec Simpleton, contre un Wriggler), reproduit puis corrigé. La simulation de
  la fin de tour de l'onglet Combat (Simpleton joue Foolish Shot sur le Wriggler, qui change de coup) mettait à jour
  ses intentions, ce qui comptait comme un changement : redessin de l'onglet, nouvelle simulation… sans fin dans la
  même image (835 redessins par image dans le rapport de gel). Les intentions mises à jour et le redessin du GUI sont
  maintenant ignorés pendant une simulation.
- 2026-11-21 : rapport de gel plus précis : code du mod en cours au moment du gel (patchs et mises à jour, imbriqués),
  dernier fini, nombre d'appels de chacun depuis la dernière image (une boucle s'y voit), tour et camp du combat, action
  du jeu en cours.
- 2026-11-21 : le hasard n'est plus dévoilé. Les simulations (aperçus, fin de tour, têtes de mort, dégâts annoncés)
  utilisaient les vrais tirages à venir du jeu : la tête de mort montrait quel ennemi la carte jouée au hasard par
  Simpleton allait tuer. Elles ont maintenant toujours d'autres tirages que ceux du jeu ; si le hasard intervient en fin
  de tour, plusieurs tirages : tête de mort seulement si la mort arrive à chacun, dégâts moyens sinon.
- 2026-11-21 : aperçu quand la fin de tour sans la carte dépend du hasard (Simpleton, qui joue une carte au hasard
  parmi les moins chères de la main) : chaque tirage était comparé à la moyenne des tirages sans la carte, d'où des
  fourchettes trompeuses (Deep Stretch+ : « Damage prevented −4–12 », un tirage pire que la moyenne n'étant pas la
  faute de la carte). Ces écarts (Damage prevented, Block et pouvoirs de fin de tour, « End of turn: ») ne comptent
  plus que pour la moyenne ; la fourchette ne garde que ce que la carte fait elle-même selon le tirage.
- 2026-11-21 : aperçu de Simpleton+ : « End of turn: Simpleton +0.2 », Block et dégâts en trop. Le code du jeu qui
  parcourt une pile (Simpleton cherche la carte la moins chère de la main) voyait la vraie main, où la carte dont on
  voit l'aperçu est encore : Simpleton pouvait la rejouer en fin de tour. Pendant une simulation, le contenu des piles
  est maintenant celui de la simulation (cartes jouées, défaussées, épuisées retirées ; cartes ajoutées présentes).
- 2026-11-21 : lag au survol des cartes quand la fin de tour dépend du hasard (~100 ms par carte : 12 tirages sans la
  carte, 12 avec). La fin de tour sans la carte est calculée une fois par état du combat (onglet Combat, bouton de fin
  de tour et aperçus la partagent) et chaque aperçu (carte ou potion, cible) est gardé tant que le combat ne change
  pas (PV, Block, pouvoirs, énergie, piles, main, tour, historique, intentions, orbes).
- 2026-11-21 : aperçu des cartes du Fool : les mélodies gagnées (Wah, Cho, Ki jouées pour la première fois ce tour, par
  la carte ou par un effet comme Lost Lute) s'affichent, avec l'icône du jeu (« Melody Wah »…).
- 2026-11-21 : onglet Mod des options en clavier seul (et à la manette) : sous-onglets Options et Input et bouton
  « ? » du guide atteignables (gauche et droite entre eux, haut depuis la première ligne).
- 2026-11-21 : cartes qui invoquent Osty : l'aperçu ne montrait pas les dégâts évités (Osty invoqué ou renforcé
  encaisse les attaques à la place du joueur) ; les PV invoqués sont maintenant donnés à Osty dans la simulation.
- 2026-11-21 : Osty pris en compte dans les dégâts annoncés (onglet Combat, crâne du bouton de fin de tour, aperçu) :
  comme le jeu, après le Block du joueur il encaisse chaque attaque à sa place tant qu'il vit, et le surplus qui le
  tue passe au joueur. Nouvelle ligne « Osty's unblocked incoming damage » (« (dies) » s'il meurt) sous « Unblocked
  incoming damage », et dégâts évités à Osty dans l'aperçu des cartes (encadré à côté de lui).
- 2026-11-21 : cartes qui invoquent Osty (Bodyguard…) : rien dans l'aperçu (maintenant « Summon +N » sur le joueur),
  et leurs stats comptaient « Max HP gained » et « Healed » pour les PV d'Osty (le familier n'est plus compté : c'est
  l'invocation, déjà dans « Summoned »).
- 2026-11-21, rapport de gel d'un joueur (Vine Shambler) : « preview: listener VineShambler » était un reste de la
  prévision de fin de tour, terminée bien avant le gel. Elle est maintenant suivie comme activité du mod (« turn end
  prediction ») et son étape est effacée à la fin. Le gel venait sans doute de Booba-Necrobinder-Mod, qui n'est plus
  compatible avec le jeu (337 MissingMethodException dans la session).
- 2026-11-20 : gel au démarrage avant le menu (1 fois sur 5 environ) : c'est l'overlay Steam, pas le mod. Conseil aux
  joueurs : désactiver l'overlay pour le jeu (Propriétés → Général).
- 2026-11-19, acte 1 joué avec le pont : coup qui tue le dernier ennemi pas compté ; « HP healed » en décimales ; un tour
  de plus compté à la reprise d'une partie ; premier tour de chaque combat pas compté dans « Per turn » ; Path finder :
  nombres sur tout l'acte et classement d'importance pour les nombres choisis.
- 2026-11-19, retours de parties : Kaiser Crab (animations des pinces pendant l'aperçu), Hex (surcouche des cartes
  disparue), Void Form, Forge, cartes qui défaussent, flèches du rapport de bug qui partaient vers le menu pause.
- 2026-11-19 : blocage des sauvegardes des parties de test seulement à moitié posé (progression du profil écrite).
