__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_Tutorial = readonly({
  ["Tutorial_120371_Desc_77ff52af#1"] = {
    Text = "Vous pouvez revenir à n'importe quel tour que vous avez déjà joué en combat."
  },
  ["Tutorial_120371_Title_6be6cf4f#1"] = {
    Text = "Inversion temporelle"
  },
  ["Tutorial_124999_Desc_1ca5bccb#1"] = {
    Text = "Avant le combat, le système sélectionnera au hasard une <TutorialHighlight:Relique>, qui sera active pendant le combat. En fonction de l'effet de la relique de chaque manche, il faut choisir à tour de rôle le Éveilleur, la Roue du Destin et le Décret Clé nécessaires parmi les options limitées du pool de cartes pour construire son escouade et affronter l'adversaire."
  },
  ["Tutorial_124999_Desc_21adc7b6#1"] = {
    Text = "En cliquant sur deux Éveilleurs, vous pouvez échanger de position afin d'ajuster la formation de votre équipe pendant le combat. Les positions sont disposées dans l'ordre de 1 à 4, de l'avant vers l'arrière."
  },
  ["Tutorial_124999_Desc_828d6d22#1"] = {
    Text = "Dans<TutorialHighlight:Échecs de Phase-Mode de sélection de roue>, cliquez sur «Commencer la correspondance» dans le coin inférieur droit de l'interface pour entrer dans la correspondance, sans avoir besoin de pré-groupe."
  },
  ["Tutorial_124999_Title_eae58fce#1"] = {
    Text = "Sélection de roue Escouade"
  },
  ["Tutorial_126878_Desc_97ff3ac9#1"] = {
    Text = "Après le déverrouillage de la « Règle finale » de l'Éveilleur, un message correspondant au communicateur exclusif de l'Éveilleur sera reçu. Veuillez vous souvenir de vérifier, Gardien."
  },
  ["Tutorial_126878_Desc_a9316472#1"] = {
    Text = "Lorsque la Personnalité approfondie d'un Éveilleur atteint +12, il obtient l'effet « Règle finale », qui améliore les capacités de l'Éveilleur."
  },
  ["Tutorial_126878_Title_1ff711f4#1"] = {
    Text = "Message exclusif"
  },
  ["Tutorial_126878_Title_3512e487#1"] = {
    Text = "Règle finale"
  },
  ["Tutorial_148475_Desc_5b5eb6ba#1"] = {
    Text = "Désormais, la Carte d'instruction de cet Éveilleur sera présentée de manière spéciale en combat et pourra être montrée aux autres Gardiens du secret lors d'interactions sociales."
  },
  ["Tutorial_148475_Desc_704feb73#1"] = {
    Text = "Une fois le Taux de synchronisation de l'Éveilleur atteint <TutorialHighlight:Lv20>, vous obtenez une <TutorialHighlight:Scintilla> exclusive."
  },
  ["Tutorial_148475_Desc_7eccde28#1"] = {
    Text = "La <TutorialHighlight:Scintilla> est la preuve de l'Union Sacrée entre vous et votre Éveilleur."
  },
  ["Tutorial_148475_Title_1127168b#1"] = {
    Text = "Union Sacrée"
  },
  ["Tutorial_17805_Desc_4f016a31#1"] = {
    Text = "Cliquez sur l'ennemi pour voir tous ses états. <TutorialHighlight:Avertissement> Les états nécessitent une attention particulière, ils représentent les mécanismes spéciaux de l'ennemi, souvent la raison pour laquelle les gardiens du secret échouent à mener à bien leurs enquêtes"
  },
  ["Tutorial_17805_Title_f193326e#1"] = {
    Text = "État de l'ennemi"
  },
  ["Tutorial_17806_Desc_9de8d505#1"] = {
    Text = "Après avoir vaincu les ennemis, vous pouvez choisir <TutorialHighlight:oraison>, ou dépenser <TutorialHighlight:marque noire> dans <TutorialHighlight:trace de fusion> pour acheter. <TutorialHighlight:oraison> permet à une carte désignée d'obtenir différents effets supplémentaires. Chaque carte désignée ne peut être marquée qu'une seule fois <TutorialHighlight:1>. Il est préférable de marquer les cartes d'instruction qui sont souvent jouées, ce qui peut augmenter les bénéfices des oraisons."
  },
  ["Tutorial_17806_Title_bb254c5e#1"] = {Text = "Oraison"},
  ["Tutorial_17807_Desc_5c481f4c#1"] = {
    Text = "Fournit diverses attributs au Corps éveillé. Des effets spéciaux sont déclenchés lors de la formation d'un <TutorialHighlight:ensemble>. Il y a un total de 6 parties, chacune avec des <TutorialHighlight:attributs principaux> différents. Le Taux Critique et les Dégâts Critiques apparaîtront sur les parties I, II, III ; le Niveau de recharge de fureur et le Niveau de charge de la clé d'argent apparaîtront sur les parties I, IV, V ; la Maîtrise de Royaume et les Sceaux Obtenus apparaîtront sur les parties II, IV, VI ; l'Amplification de Dégâts et la Résistance à la mort apparaîtront sur les parties III, V, VI."
  },
  ["Tutorial_17807_Title_cf14e8d1#1"] = {
    Text = "Concordance"
  },
  ["Tutorial_17808_Desc_b1e54477#1"] = {
    Text = "Dans le mode <TutorialHighlight:Plongée dans l'illusion>, chaque fois que vous relevez un défi de niveau, vous entrerez aléatoirement dans une carte. Après avoir réussi le défi, vous gagnerez des points correspondants en fonction de la difficulté du niveau, des Corps éveillés renforcés et des objets de notation dans le niveau. Chaque semaine, les défis proposeront différentes reliques initiales et des Corps éveillés renforcés."
  },
  ["Tutorial_17808_Desc_e533cd95#1"] = {
    Text = "La Plongée dans l'illusion met généralement à jour sa saison tous les 28 jours. Terminer la Plongée dans l'illusion une fois pendant une saison vous permet de participer au <TutorialHighlight:Classement de saison>. À la fin de la saison, les classements seront finalisés et les récompenses de classement seront envoyées par boîte aux lettres."
  },
  ["Tutorial_17808_Desc_f72e2a3d#1"] = {
    Text = "Les Archives de Plongée en eaux profondes comportent plusieurs objectifs, et des récompenses peuvent être obtenues une fois complétés. Chaque fois que vous terminez un objectif des « Archives de Plongée en eaux profondes » ou remportez un défi de Plongée dans l'illusion, vous pouvez gagner de l'<TutorialHighlight:Expérience de Plongée en eaux profondes>. Lorsque votre Expérience de Plongée en eaux profondes atteint une certaine valeur, votre <TutorialHighlight:Niveau de Plongée en eaux profondes> augmentera, vous permettant de recevoir diverses récompenses. Vous pouvez consulter vos « Archives de Plongée en eaux profondes » et votre « Niveau de Plongée en eaux profondes » dans le coin inférieur gauche de l'interface."
  },
  ["Tutorial_17808_Title_afda4e9e#1"] = {
    Text = "Plongée dans l'illusion"
  },
  ["Tutorial_17809_Desc_73b335dd#1"] = {
    Text = "À travers des événements, d-marque, on peut obtenir <TutorialHighlight:relique>, <TutorialHighlight:relique> peut renforcer la capacité de combat de notre équipe. Un bon gardien peut souvent choisir <TutorialHighlight:relique> qui correspond mieux aux besoins de l'équipe"
  },
  ["Tutorial_17809_Title_1f85e712#1"] = {Text = "Relique"},
  ["Tutorial_17810_Desc_9699c6d5#1"] = {
    Text = "Dissipez le brouillard, augmentez la visibilité sur la carte de <TutorialHighlight:2> cases, ce qui permet de mieux planifier les itinéraires"
  },
  ["Tutorial_17810_Title_7f9c9157#1"] = {Text = "projecteur"},
  ["Tutorial_17811_Desc_fcc66a95#1"] = {
    Text = "Les cibles en état de <TutorialHighlight:empoisonnement> subissent des dégâts égaux au nombre de couches de <TutorialHighlight:empoisonnement> à la fin du tour. Les dégâts de <TutorialHighlight:empoisonnement> <TutorialHighlight:ne peuvent pas être critiques>"
  },
  ["Tutorial_17811_Title_b635894a#1"] = {Text = "Poison"},
  ["Tutorial_17812_Desc_c9cba2d3#1"] = {
    Text = "Les cibles en état de <TutorialHighlight:vulnérable> subissent 50 % de dégâts supplémentaires et retirent automatiquement 1 couche de <TutorialHighlight:vulnérable> à la fin du tour. Profitez de l'état <TutorialHighlight:vulnérable> de l'ennemi pour infliger plus de dégâts."
  },
  ["Tutorial_17812_Title_c5a59cde#1"] = {
    Text = "Vulnérable"
  },
  ["Tutorial_17813_Desc_5f08e6ed#1"] = {
    Text = "Après avoir terminé les niveaux de « Ruines de la Fusion », « Interdit Recueil » et « Existence transcendantale », vous pouvez <TutorialHighlight:Reconstituer> les niveaux. Grâce à la <TutorialHighlight:Reconstitution>, vous pouvez rapidement obtenir des récompenses de niveau."
  },
  ["Tutorial_17813_Title_5ac8a09a#1"] = {Text = "Reproduire"},
  ["Tutorial_17814_Desc_a77fe663#1"] = {
    Text = "<TutorialHighlight:Bouclier> peut absorber des dégâts à la place des PV, à la fin du tour <TutorialHighlight:retirer automatiquement> tous les boucliers, la limite des boucliers est égale à la <TutorialHighlight:vie maximale> de l'équipe. Essayez autant que possible de <TutorialHighlight:rendre le bouclier égal au total des dégâts infligés par tous les ennemis ce tour>, obtenez la victoire en combat au moindre coût."
  },
  ["Tutorial_17814_Title_50f66b03#1"] = {Text = "Bouclier"},
  ["Tutorial_17815_Desc_6cd58b49#1"] = {
    Text = "Répéter l'obtention de l'Éveilleur le transformera en <TutorialHighlight:Fragment>. Consommer <TutorialHighlight:Fragment> pour améliorer le Niveau d'Éveil de l'Éveilleur, ce qui peut conférer des capacités spéciales supplémentaires aux compétences de l'Éveilleur. Lorsque le Niveau d'Éveil de l'Éveilleur est complet, toute obtention de fragments correspondants sera convertie en <TutorialHighlight:Fragment de Rétroaction d'Âme>."
  },
  ["Tutorial_17815_Title_01142cbd#1"] = {Text = "Fragment"},
  ["Tutorial_17816_Desc_18dfbfa7#1"] = {
    Text = "L'arithmétique est <TutorialHighlight:partagée par toute l'équipe>, jouer une carte nécessite de consommer <TutorialHighlight:arithmétique>. L'arithmétique sera <TutorialHighlight:automatiquement restaurée à son maximum> au début du tour et <TutorialHighlight:automatiquement réinitialisée> à la fin du tour. Pour améliorer l'efficacité de l'utilisation de l'arithmétique, veuillez essayer de <TutorialHighlight:consommer toute l'arithmétique avant de terminer le tour>."
  },
  ["Tutorial_17816_Title_e23d776c#1"] = {
    Text = "Arithmetica"
  },
  ["Tutorial_17817_Desc_01fa092b#1"] = {
    Text = "En vaincre les ennemis dans <TutorialHighlight:Existence transcendantale>, vous pouvez obtenir des matériaux d'amélioration de compétence <TutorialHighlight:Avancé>, avec une récompense disponible une fois par semaine. Divers matériaux peuvent également être synthétisés et échangés dans <TutorialHighlight:Salle de fusion>."
  },
  ["Tutorial_17817_Title_3e4d82f1#1"] = {
    Text = "Existence transcendantale"
  },
  ["Tutorial_17818_Desc_9cf126e2#1"] = {
    Text = "Obtenez après <TutorialHighlight: utilisation dans l'inventaire>, vous pourrez rapidement augmenter le niveau du réveilleur et le niveau de compétence selon les valeurs prédéfinies"
  },
  ["Tutorial_17818_Title_925e8b7c#1"] = {
    Text = "Amplificateur de Gnosis"
  },
  ["Tutorial_17819_Desc_c68e9db7#1"] = {
    Text = "Lorsque la folie de réveilleur atteint <TutorialHighlight:100>, il peut libérer <TutorialHighlight:exalter>. Les effets d'exalter varient selon les réveilleurs, une bonne utilisation peut <TutorialHighlight:faire avancer avec peu d'effort>"
  },
  ["Tutorial_17819_Title_96ba4839#1"] = {Text = "Exaltation"},
  ["Tutorial_17820_Desc_e75c90c2#1"] = {
    Text = "Les cibles en état de <TutorialHighlight:fragile> voient leurs boucliers réduits de 25% et 1 couche de <TutorialHighlight:fragile> est automatiquement retirée à la fin du tour. Si notre équipe est en état de <TutorialHighlight:fragile>, n'oubliez pas de trouver un moyen de dissiper l'état <TutorialHighlight:fragile> avant de défendre, ou changez de stratégie pour attaquer de toutes vos forces ce tour-ci."
  },
  ["Tutorial_17820_Title_9c9b4cfd#1"] = {Text = "Fragile"},
  ["Tutorial_17821_Desc_c314810f#1"] = {
    Text = "Équipez l'Éveillé avec une <TutorialHighlight:Roulette de Destin> pour améliorer ses attributs et obtenir des capacités spéciales"
  },
  ["Tutorial_17821_Title_90fb0b3a#1"] = {
    Text = "Roue du Destin"
  },
  ["Tutorial_17822_Desc_41ca388f#1"] = {
    Text = "Les cibles en état de <TutorialHighlight:saignement> subissent des dégâts égaux au nombre de couches de <TutorialHighlight:saignement> à la fin du tour, puis <TutorialHighlight:retire l'état de saignement>.\nLors de la <TutorialHighlight:régénération de PV>, retirez des couches de saignement équivalentes à <TutorialHighlight:la régénération multipliée par 2>. Les dégâts de saignement <TutorialHighlight:ne peuvent pas être critiques>."
  },
  ["Tutorial_17822_Title_12c9ea9b#1"] = {Text = "Saignement"},
  ["Tutorial_17823_Desc_134cb46a#1"] = {
    Text = "Le réveilleur du chaos peut <TutorialHighlight:dépasser les limites du royaume> et composer avec d'autres réveilleurs de royaume, entraînant différents effets symbiotiques. Si un réveilleur de chaos est présent dans une équipe, il peut obtenir 100% de résistance à la mort supplémentaire"
  },
  ["Tutorial_17823_Desc_6e65d26a#1"] = {
    Text = "Comparé aux équipes des autres royaumes, les équipes du royaume du chaos obtiennent l'énergie de clé plus rapidement, et lors de la deuxième utilisation du Décret Clé, elles peuvent choisir parmi tous les Décrets Clé, et le Décret choisi sera déclenché 2 fois. Ainsi, les équipes du royaume du chaos dépendent davantage de la coopération entre les Décrets Clé, et choisir le bon Décret Clé peut considérablement renforcer la puissance de l'équipe du royaume du chaos !"
  },
  ["Tutorial_17823_Title_e0984760#1"] = {Text = "Chaos"},
  ["Tutorial_17824_Desc_0aabdde8#1"] = {
    Text = "Pour chaque point de<TutorialHighlight:alerte>, chaque fois que vous obtenez un bouclier, obtenez 1 point de bouclier supplémentaires"
  },
  ["Tutorial_17824_Title_529c8069#1"] = {Text = "Alerte"},
  ["Tutorial_17825_Desc_c5ee1197#1"] = {
    Text = "Après avoir terminé pour la première fois une Mission d'enquête, vous pouvez obtenir <TutorialHighlight:matériaux d'activation de résonance>, qui peuvent être utilisés pour activer de puissantes <TutorialHighlight:résonance>, qui auront effet dans tous les niveaux de ce chapitre."
  },
  ["Tutorial_17825_Title_7c4a58ca#1"] = {Text = "Résonance"},
  ["Tutorial_17826_Desc_6b4370ab#1"] = {
    Text = "Lorsque notre équipe est en état de <TutorialHighlight:Sceau de folie>, il est impossible de libérer une exaltation. Avant que l'ennemi n'inflige un <TutorialHighlight:Sceau de folie>, il est possible de libérer une exaltation afin d'éviter de gaspiller la folie accumulée."
  },
  ["Tutorial_17826_Title_9133bd69#1"] = {
    Text = "Sceau de Fureur"
  },
  ["Tutorial_17827_Desc_c17aab8f#1"] = {
    Text = "La consommation d'<TutorialHighlight:Élixir de Sagesse> permet d'augmenter le niveau du réveilleur, ce qui améliorera ses attributs. Lorsque le niveau maximum est atteint, une Ascension doit être effectuée au préalable afin d'augmenter la limite de niveau du réveilleur."
  },
  ["Tutorial_17827_Title_d18f1fcc#1"] = {
    Text = "Élixir de Sagesse"
  },
  ["Tutorial_17828_Desc_2ee23a6a#1"] = {
    Text = "<TutorialHighlight: Pouvoir> Chaque réduction de 1 point réduit de 1 point les <TutorialHighlight: dégâts actifs> infligés"
  },
  ["Tutorial_17828_Title_5212f3b5#1"] = {
    Text = "Force réduite"
  },
  ["Tutorial_17829_Desc_28886e5f#1"] = {
    Text = "Avant chaque dégât reçu, immunise et retire 1 couche de <TutorialHighlight:Barrière>. Plus les dégâts sont élevés, plus le bénéfice de la <TutorialHighlight:Barrière> est grand"
  },
  ["Tutorial_17829_Title_f12b439f#1"] = {Text = "Barrière"},
  ["Tutorial_17830_Desc_2df19c9e#1"] = {
    Text = "Les cibles en état de <TutorialHighlight:faiblesse> subissent une réduction de 25 % des dégâts infligés et retirent automatiquement 1 couche de <TutorialHighlight:faiblesse> à la fin du tour. Si notre équipe est en état de <TutorialHighlight:faiblesse>, n'oubliez pas de trouver un moyen de dissiper l'état de <TutorialHighlight:faiblesse> avant d'attaquer, ou de changer de stratégie et de se défendre à fond pendant ce tour."
  },
  ["Tutorial_17830_Title_8e25e0de#1"] = {Text = "Faiblesse"},
  ["Tutorial_17831_Desc_516d041b#1"] = {
    Text = "En vaincre les ennemis dans <TutorialHighlight:l'Interdit Recueil> permet d'obtenir une <TutorialHighlight:Concordance> qui améliore les capacités du Corps éveillé. Chaque chapitre de l'histoire principale débloque de nouveaux niveaux de <TutorialHighlight:l'Interdit Recueil>. La Concordance peut également être échangée dans le magasin."
  },
  ["Tutorial_17831_Title_fdf0408a#1"] = {
    Text = "Interdit Recueil"
  },
  ["Tutorial_17832_Desc_b42847b2#1"] = {
    Text = "L'équipe hyperspatiale joue la première carte d'instruction temporairement copiée chaque tour dans <TutorialHighlight:espace hyperspatial> et déclenche un puissant effet de saut quantique. Lorsque l'espace hyperspatial atteint sa limite, obtenez un tour ultra supplémentaire, <TutorialHighlight:le tour ultra peut déclencher tous les effets de saut quantique>. Le secret de base pour bien jouer l'équipe hyperspatiale : planifiez soigneusement la première carte jouée chaque tour."
  },
  ["Tutorial_17832_Title_cda85704#1"] = {Text = "Ultra"},
  ["Tutorial_17833_Desc_c741aa00#1"] = {
    Text = "Lorsque les points de vie de notre équipe sont épuisés, vous pouvez activer <TutorialHighlight:Corps de Gnosis d'urgence> pour restaurer tous les états. Le Corps de Gnosis d'urgence se rétablit automatiquement <TutorialHighlight:1> fois par jour, avec un maximum de <TutorialHighlight:5> fois. Appliquez raisonnablement le Corps de Gnosis d'urgence dans les <TutorialHighlight:combats difficiles>, ne le gaspillez pas à la légère."
  },
  ["Tutorial_17833_Title_95c7643e#1"] = {
    Text = "Corps de Gnosis d'urgence"
  },
  ["Tutorial_17834_Desc_a3c9c987#1"] = {
    Text = "Cherche attentivement les points légèrement lumineux sur la carte, une enquête pourrait révéler des surprises"
  },
  ["Tutorial_17834_Title_cddb152b#1"] = {
    Text = "Point d'extraction"
  },
  ["Tutorial_17835_Desc_fbbcedff#1"] = {
    Text = "Représente le total des dégâts infligés par tous les ennemis ce tour. Un conseil simple et pratique pour les gardiens du secret : <TutorialHighlight:faites en sorte que le bouclier soit égal au total des dégâts ennemis>"
  },
  ["Tutorial_17835_Title_2bc0f099#1"] = {
    Text = "Dégâts totaux de l'ennemi"
  },
  ["Tutorial_17837_Desc_76c0dbbb#1"] = {
    Text = "Après chaque combat, accumulez une quantité de récupération équivalente à 5% des PV Max dans la Forge Écarlate. Si des <TutorialHighlight:«embryons»> non utilisés sont présents, chaque embryon accumulera également 5% des PV Max dans le fourneau. La Forge Écarlate peut être utilisée pour restaurer les PV de notre équipe, et chaque tour, le fourneau peut être transformé en vie une fois. Le Gardien doit planifier judicieusement le moment d'utilisation de la Forge Écarlate afin d'inverser le cours de la bataille."
  },
  ["Tutorial_17837_Desc_a14f8bc8#1"] = {
    Text = "Lorsque la <TutorialHighlight:Fusion d'Embryon> de l'équipe de Chair atteint sa limite, vous obtiendrez 1 <TutorialHighlight:« Embryon »>. Lâcher l'Exaltation consomme l'<TutorialHighlight:« Embryon »> pour déclencher un puissant effet <TutorialHighlight:Dévorer>. Il est donc conseillé de Lâcher l'Exaltation lorsque vous avez un <TutorialHighlight:« Embryon »> dans votre Main ; sinon, vous ne pourrez pas exploiter le plein potentiel de l'équipe de Chair."
  },
  ["Tutorial_17837_Title_51a03e21#1"] = {Text = "Chair"},
  ["Tutorial_17838_Desc_4220a0bf#1"] = {
    Text = "Au point de jonction, vous pouvez choisir de restaurer 50 % des vies perdues de notre équipe, ou de désigner 1 réveilleur. Lorsque la vie de notre équipe est faible, il est recommandé de choisir la restauration de la vie, sinon choisissez de réveiller un réveilleur"
  },
  ["Tutorial_17838_Title_5befd44f#1"] = {
    Text = "Point de contact"
  },
  ["Tutorial_17839_Desc_245ef617#1"] = {
    Text = "Lieu utilisé pour consommer des marques noires afin de renforcer notre équipe, il propose généralement 1 case d'oraison, 1 case de création en argent et 1 case de création en or. Si les objets nécessaires ne sont pas disponibles ici, vous pouvez cliquer sur le coin supérieur droit pour <TutorialHighlight:Rafraîchir>, la trace de fusion proposera de nouveaux objets."
  },
  ["Tutorial_17839_Title_de4754a3#1"] = {
    Text = "Trace de fusion"
  },
  ["Tutorial_17840_Desc_696f0ee5#1"] = {
    Text = "Forcer le passage <TutorialHighlight:illusion> infectera avec des \"symptômes\""
  },
  ["Tutorial_17840_Title_b7a9f699#1"] = {Text = "Illusion"},
  ["Tutorial_17841_Desc_9c06396e#1"] = {
    Text = "En utilisant la carte de commandement, on peut permettre au réveilleur d'obtenir <TutorialHighlight:aliemus>, plus le niveau de compétence de la carte de commandement est élevé, plus le aliemus obtenu est important"
  },
  ["Tutorial_17841_Title_795ba40a#1"] = {Text = "Fureur"},
  ["Tutorial_17842_Desc_35e9e711#1"] = {
    Text = "Dans la d-marque, vous pouvez dépenser <TutorialHighlight: le sigil noir> pour acheter des oraisons et des reliques, et cela peut aussi être utilisé pour éveiller les réveilleurs. Avant la bataille finale, essayez de dépenser tous les sigils noirs pour renforcer notre équipe"
  },
  ["Tutorial_17842_Desc_50a2da26#1"] = {
    Text = "En vaincre les ennemis et en enquêtant sur les événements, vous pouvez obtenir le <TutorialHighlight:le sigil noir>. La propriété de <TutorialHighlight:chute du sigil noir> du réveilleur peut augmenter le nombre de sigils obtenus"
  },
  ["Tutorial_17842_Title_0fea7e82#1"] = {
    Text = "Marque noire"
  },
  ["Tutorial_17843_Desc_1b9a4fd7#1"] = {
    Text = "Lors d'une attaque, infligez des dégâts équivalents au nombre de couches de <TutorialHighlight:contre-attaque> au contre-attaquant. Les dégâts de <TutorialHighlight:contre-attaque> <TutorialHighlight:ne peuvent pas être critiques>"
  },
  ["Tutorial_17843_Title_2331e693#1"] = {
    Text = "Contre-attaque"
  },
  ["Tutorial_17844_Desc_ca024be1#1"] = {
    Text = "Pour chaque point de<TutorialHighlight:pouvoir>, chaque fois que des dégâts actifs sont infligés, ajoutez 1 point de dégâts supplémentaires"
  },
  ["Tutorial_17844_Title_043b41ab#1"] = {Text = "Force"},
  ["Tutorial_17845_Desc_67c62e75#1"] = {
    Text = "Réveilleur en mission a complété une tâche de recherche, des récompenses correspondantes seront obtenues à l'issue. Plus le niveau total de réveilleur<TutorialHighlight:Niveau total> est élevé, plus les récompenses sont riches, calculées jusqu'à un maximum de 240 niveaux totaux"
  },
  ["Tutorial_17845_Title_6296ec05#1"] = {Text = "Envoyer"},
  ["Tutorial_17847_Desc_bc7f07d9#1"] = {
    Text = "Lorsqu'il subit des dégâts mortels, il y a <TutorialHighlight:probabilité équivalente à la résistance à la mort> d'immuniser ces dégâts et de garder 1 point de vie, <TutorialHighlight:après un déclenchement réussi, la résistance à la mort est réduite de moitié>. La résistance à la mort de l'équipe est équivalente à la somme de la résistance à la mort de tous les Éveilleurs, augmenter la résistance à la mort de l'équipe aide à améliorer le taux de tolérance aux erreurs en combat."
  },
  ["Tutorial_17847_Title_7a5487e1#1"] = {
    Text = "Résistance à la mort"
  },
  ["Tutorial_17848_Desc_987e3513#1"] = {
    Text = "Au début de la bataille, générez 1 <TutorialHighlight:tentacule> dans l'équipe Aequor. Le <TutorialHighlight:tentacule> attaque les ennemis de la ligne avant à la fin du tour. Vous pouvez comprendre les dégâts de tentacule actuels et le nombre d'attaques par la formule sous l'icône de tentacule. Certains Éveilleurs peuvent augmenter le nombre de tentacules et les dégâts des tentacules, infligeant ainsi des dommages considérables à la fin du tour."
  },
  ["Tutorial_17848_Title_e5a813fe#1"] = {Text = "Aequor"},
  ["Tutorial_17850_Desc_3c5a2aa5#1"] = {
    Text = "Pour jouer une carte en main, il faut consommer de l'arithmétique ; à la fin du tour, toutes les cartes en main iront dans la <TutorialHighlight:pile de défausse>. Planifier raisonnablement l'<TutorialHighlight:ordre de jeu> sera la clé de la victoire en bataille"
  },
  ["Tutorial_17850_Title_b2c6b4aa#1"] = {Text = "Main"},
  ["Tutorial_17851_Desc_59e22ab9#1"] = {
    Text = "Représenter les actions que l'ennemi prendra au prochain tour, utiliser <TutorialHighlight:intention> pour les décisions de ce tour est le cœur du gameplay de combat"
  },
  ["Tutorial_17851_Title_60da68c4#1"] = {
    Text = "Intention de l'ennemi"
  },
  ["Tutorial_17852_Desc_84b867e7#1"] = {
    Text = "<TutorialHighlight:Mise à niveau des compétences> permet d'améliorer les attributs du réveilleur et de renforcer l'effet des cartes de commandement. Dans l'interface des compétences du réveilleur, cliquez sur « Niveau supérieur » pour prévisualiser les effets après la mise à niveau."
  },
  ["Tutorial_17852_Desc_db33a792#1"] = {
    Text = "Des matériaux d'amélioration de compétence <TutorialHighlight:spécifiques> sont requis pour les éveillés de domaines différents."
  },
  ["Tutorial_17852_Title_1974b2fc#1"] = {
    Text = "Renforcement des compétences"
  },
  ["Tutorial_20768_Desc_1166e8b9#1"] = {
    Text = "Lorsque le corps éveillé dépense de l'Arithmetica, il peut obtenir <TutorialHighlight:Fragment de clé>. La propriété <TutorialHighlight:Régénération de Fragment de clé> du corps éveillé peut augmenter la quantité de <TutorialHighlight:Fragment de clé> obtenue."
  },
  ["Tutorial_20768_Title_5cc2912e#1"] = {
    Text = "Fragment de clé"
  },
  ["Tutorial_20769_Desc_90aa9511#1"] = {
    Text = "<TutorialHighlight:Porte rouillée> bloque d'importantes routes d'investigation, essayez de chercher un objet appelé <TutorialHighlight:Clé rouillée> sur la carte ; il peut être utilisé pour ouvrir la <TutorialHighlight:Porte rouillée>"
  },
  ["Tutorial_20769_Title_3bf6966e#1"] = {
    Text = "Porte rouillée"
  },
  ["Tutorial_20770_Desc_9af15572#1"] = {
    Text = "<TutorialHighlight:Clé rouillée> peut ouvrir la <TutorialHighlight:Porte rouillée> qui bloque votre chemin"
  },
  ["Tutorial_20770_Title_acb33453#1"] = {
    Text = "Clé rouillée"
  },
  ["Tutorial_20771_Desc_7f3f3a08#1"] = {
    Text = "Les étapes de transition entre les différents royaumes imposeront des exigences aux réveilleurs dans l'équipe d'enquête, seules les équipes qui <TutorialHighlight:satisfont les exigences> pourront mener l'enquête"
  },
  ["Tutorial_20771_Desc_835ce208#1"] = {
    Text = "<TutorialHighlight:Royaume sans lumière> comprend une série de niveaux de quatre royaumes. En les terminant, vous pouvez obtenir des récompenses telles que des Cœurs d'argent et des Élixirs de Sagesse. Une fois que le nombre d'étoiles accumulé atteint les exigences spécifiées, vous pouvez également obtenir des récompenses supplémentaires telles que des Cœurs d'argent et des Cœurs Immaculés !"
  },
  ["Tutorial_20771_Title_e745b6a8#1"] = {
    Text = "Royaume sans lumière"
  },
  ["Tutorial_20772_Desc_120b55e2#1"] = {
    Text = "Lorsque l'énergie en clé d'argent atteint <TutorialHighlight:1000>, vous pouvez libérer le <TutorialHighlight:Décret Clé> équipé. Vous pouvez libérer 2 Décrets Clé par tour, mais lors de la deuxième libération, vous devrez choisir 1 Décret Clé parmi 3 Décrets Clé aléatoires, et le Décret Clé choisi ne pourra pas être sélectionné à nouveau durant cette exploration. Choisissez les Décrets Clé appropriés pour votre équipe lors de la formation, cela rendra le processus d'enquête plus fluide."
  },
  ["Tutorial_20772_Title_061be83c#1"] = {
    Text = "Décret Clé"
  },
  ["Tutorial_20773_Desc_348caee2#1"] = {
    Text = "En utilisant une <TutorialHighlight:Roue du Destin> identique pour la Superposition, ou un <TutorialHighlight:Modèle en boucle> pour la Superposition d'une <TutorialHighlight:Roue du Destin SSR>, vous pouvez améliorer les attributs et les capacités spéciales de la <TutorialHighlight:Roue du Destin>. Lors de la Superposition de 1 à 3 fois, les effets de la Roue du Destin seront renforcés ; lors de la Superposition de 4 à 15 fois, ses attributs seront améliorés. Vous pouvez cliquer sur le bouton « Niveau suivant » dans l'interface de Superposition pour prévisualiser les changements après la Superposition.\nLorsque vous obtenez une Roue du Destin que vous possédez déjà par le Réveil ou par d'autres moyens, le système la superpose automatiquement avec celle que vous possédez. Aucune manipulation supplémentaire n'est nécessaire."
  },
  ["Tutorial_20773_Title_f9749d66#1"] = {
    Text = "Empilement de la roulette du destin"
  },
  ["Tutorial_22247_Desc_31711841#1"] = {
    Text = "<TutorialHighlight:Amélioration de la Concordance> peut augmenter la puissance des attributs de la Concordance, jusqu'au niveau 12. La décomposition de la Concordance permet d'obtenir le Remnant correspondant, et l'échange de matériaux dans les ressources peut donner un <TutorialHighlight:Sceau aux mille visages>. L'amélioration de la Concordance nécessite la consommation d'un <TutorialHighlight:Sceau aux mille visages>, et la décomposition d'une Concordance améliorée renvoie également la consommation d'un <TutorialHighlight:Sceau aux mille visages>."
  },
  ["Tutorial_22247_Title_1a246b75#1"] = {
    Text = "Amélioration du pacte secret"
  },
  ["Tutorial_22248_Desc_0ef45561#1"] = {
    Text = "Grâce à la transcription, le <TutorialHighlight:Concordance> peut obtenir des attributs de types et d'intensités aléatoires. Les attributs secondaires ne dépendent pas des parties et peuvent inclure l'un des 8 types suivants : Taux Critique, Dégâts Critiques, Niveau de recharge de fureur, Niveau de charge de la clé d'argent, Maîtrise de Royaume, Sceaux Obtenus, Amplification de Dégâts, Résistance à la mort. Lors de la transcription, si vous souhaitez garder un attribut particulier, vous pouvez choisir <TutorialHighlight:Verrouiller>, l'attribut verrouillé ne changera pas lors de la transcription."
  },
  ["Tutorial_22248_Title_1ef9452c#1"] = {
    Text = "Transcription du pacte secret"
  },
  ["Tutorial_23466_Desc_35d07a7c#1"] = {
    Text = "Avec l'augmentation du niveau du Gardien, la <TutorialHighlight:force des reliques et des oraisons> augmentera également, et l'impact de chaque point de Constitution de l'Éveilleur sur les PV de l'équipe <TutorialHighlight:augmentera également>. De nombreuses expériences de Gardien peuvent être obtenues grâce à des missions d'enquête et des interludes. Chaque consommation de 1 point de stamina rapportera 1 point d'expérience du Gardien des Secrets."
  },
  ["Tutorial_23466_Title_45300abe#1"] = {
    Text = "Niveau du Gardien du Secret"
  },
  ["Tutorial_47538_Desc_01d71ca2#1"] = {
    Text = "Dans la Zone Interdite de Catastrophe de Fusion, il existe des règles de restriction uniques : un même Éveilleur et Décret Clé, ainsi que des Roues du Destin portant le même nom, ne peuvent pas être déployés à nouveau. Le Gardien peut choisir de manière flexible l'équipe pour ce défi en fonction des Reliques initiales, des monstres et du Niveau recommandé, en adoptant la stratégie de la course de chevaux de Tian Ji pour obtenir le maximum de Points d'entraînement. Les Éveilleurs déployés par la méthode <TutorialHighlight:assistance> ne sont pas affectés par cette restriction."
  },
  ["Tutorial_47538_Desc_8c5bd8fb#1"] = {
    Text = "La zone de fusion est un système de jeu difficile. Les gardiens doivent former des équipes de défi flexibles pour obtenir le plus de points d'entraînement possible et ainsi plus de récompenses. En difficulté haute alerte, les ennemis sont plus forts et divers effets négatifs apparaissent"
  },
  ["Tutorial_47538_Title_a26bb30b#1"] = {
    Text = "Zone Interdite de Catastrophe de Fusion"
  },
  ["Tutorial_54390_Desc_1d41b196#1"] = {
    Text = "Dans le mode <TutorialHighlight:traphase>, les <TutorialHighlight:états> des réveilleurs adverses et alliés apparaîtront sous leur vie et leur aliemus sur l'interface de combat, en cliquant on peut voir les effets spécifiques"
  },
  ["Tutorial_54390_Desc_31ff351b#1"] = {
    Text = "Les États appartenant aux <TutorialHighlight:États positifs> sont les suivants (cliquez pour voir les détails) : <TauntKeywords:Provocation>, <PVPPowerIconKeywords:Force>, <EnergyStorageKeywords:Charge>, <PVPProtectiveKeywords:Barrière>, <PVPRetaliateIconKeywords:Contre-attaque>, <ReinforceKeywords:Forteresse>, <StrengthenKeywords:Renforcement>."
  },
  ["Tutorial_54390_Desc_ba7ba5d6#1"] = {
    Text = "Appartient aux <TutorialHighlight:états négatifs> suivants (cliquez pour plus de détails) : <PVPEntanglementKeywords:entrelacé>, <PVPVulnerabilityIconKeywords:vulnérable>, <PVPSlowKeywords:stagnation>, <ComaKeywords:pétrifier>, <DisarmKeywords:paralysie>, <PVPMethysisKeywords:poison>, <PVPEmptinessKeywords:vide>, <PVPBleedingKeywords:saignement>, <PVPSeriousInjuryKeywords:corruption>, <ComaKeywords:inconscient>."
  },
  ["Tutorial_54390_Title_62e951a6#1"] = {Text = "État"},
  ["Tutorial_54391_Desc_7a143083#1"] = {
    Text = "Dans le mode <TutorialHighlight:Échecs de Phase>, certaines cartes des éveilleurs auront différents effets <TutorialHighlight:Affixe>, que vous pouvez consulter dans le système <TutorialHighlight:collection> ou en maintenant enfoncée la carte pendant un combat. Les affixes incluent (cliquez pour plus de détails) : <PVPPenetrateKeywords:Perçant>, <PrepareKeywords:Prépare>, <PVPResurrectionKeywords:Résurrection>, <PVPHoldingKeywords:En Main>, <PhantomKeywords:Illusion>, <PVPRaidKeywords:Embuscade>."
  },
  ["Tutorial_54391_Title_59c504e4#1"] = {Text = "Affixe"},
  ["Tutorial_54392_Desc_2b718988#1"] = {
    Text = "Chaque saison, il y aura des <TutorialHighlight:Quêtes de Saison>. Complétez les Quêtes de Saison pour obtenir de riches récompenses. Les Quêtes de Saison seront réinitialisées lors du renouvellement de la saison."
  },
  ["Tutorial_54392_Desc_4ea77ef2#1"] = {
    Text = "Dans le mode <TutorialHighlight:Échecs de Phase>, les points de matchmaking seront réinitialisés à la fin de chaque saison et au début d'une nouvelle. Le nom de la saison et les informations sur sa durée peuvent être consultés sur le côté droit de l'interface. Lors de la réinitialisation des points, les joueurs ayant dépassé 1000 points lors de la saison précédente verront la partie excédentaire réduite de moitié."
  },
  ["Tutorial_54392_Title_ff2ad0e9#1"] = {Text = "Saison"},
  ["Tutorial_54393_Desc_0dc64079#1"] = {
    Text = "Dans le mode <TutorialHighlight:Échecs de Phase>, lorsque l'Éveilleur meurt, les cartes de sa main appartenant à cet Éveilleur se transforment en <TutorialHighlight:Illusion>. Équiper la <TutorialHighlight:Roue du Destin> à un Éveilleur décédé permet également de gagner 1 carte Illusion, tout en récupérant le coût en Arithmetica dépensé. Les Illusions peuvent également être fusionnées en <TutorialHighlight:Petit vœu> grâce à certains effets de la Roue du Destin."
  },
  ["Tutorial_54393_Title_b7a9f699#1"] = {Text = "Illusion"},
  ["Tutorial_54394_Desc_d1f2b346#1"] = {
    Text = "Dans le mode <TutorialHighlight:Échecs de Phase>, au premier tour, les deux joueurs commencent avec 3 points de <TutorialHighlight:Arithmetica> et une limite, le joueur en second reçoit une carte <TutorialHighlight:Contre-attaque> en compensation. Ensuite, au début de chaque tour, la limite d'arithmetica et la quantité de récupération augmenteront de 1 point jusqu'à atteindre 10 points. En plus de l'augmentation automatique, il existe d'autres moyens d'augmenter ou de réduire la limite d'arithmetica. Une fois que la limite d'arithmetica atteint 10, chaque point supplémentaire au-delà de la limite sera remplacé par le tirage d'une carte."
  },
  ["Tutorial_54394_Title_e23d776c#1"] = {
    Text = "Arithmetica"
  },
  ["Tutorial_54395_Desc_897b09d7#1"] = {
    Text = "Dans le mode <TutorialHighlight:Échecs de Phase>, chaque Éveilleur a également <TutorialHighlight:Fureur> et <TutorialHighlight:Exaltation>. On peut obtenir de la fureur en utilisant une carte <TutorialHighlight:Attaque> ou une carte <TutorialHighlight:compétence> spécifique, et on gagne aussi de la fureur en subissant des dommages (1 point de fureur pour chaque 2% de PV ou équivalent de bouclier perdu). Lorsque la fureur atteint 100, cliquez sur l'Éveilleur correspondant pour choisir de libérer l'exaltation."
  },
  ["Tutorial_54395_Title_795ba40a#1"] = {Text = "Fureur"},
  ["Tutorial_54396_Desc_8a1682b0#1"] = {
    Text = "Dans le mode <TutorialHighlight:Échecs de Phase>, en complétant les objectifs spécifiés dans les « Historique des matchs » pendant le matchmaking, vous pourrez recevoir les récompenses correspondantes. Cette récompense est unique et ne se réinitialise pas avec la saison. Vous pouvez la consulter dans « Historique des matchs » dans le coin inférieur gauche de l'interface."
  },
  ["Tutorial_54396_Title_62647db1#1"] = {
    Text = "Record d'échecs"
  },
  ["Tutorial_54397_Desc_60d10ef5#1"] = {
    Text = "Dans le mode <TutorialHighlight:traphase>, dans l'onglet « collection » à gauche de l'interface, vous pouvez parcourir toutes les informations concernant les réveilleurs, la roue du destin et les posse"
  },
  ["Tutorial_54397_Title_d07cee78#1"] = {Text = "Collection"},
  ["Tutorial_54398_Desc_8a42ac8a#1"] = {
    Text = "Dans le mode <TutorialHighlight:traphase>, chaque réveilleur a 2 cartes <TutorialHighlight:frapper> et 3 cartes <TutorialHighlight:compétence>. En général, les différentes cartes de compétence ont des coûts en arithmétique différents"
  },
  ["Tutorial_54398_Title_53da139b#1"] = {
    Text = "Compétence"
  },
  ["Tutorial_54399_Desc_dfc293a4#1"] = {
    Text = "Dans le mode <TutorialHighlight:Échecs de Phase>, le nombre de cartes piochées automatiquement par tour est également de 5, et la <TutorialHighlight:Limite Max de la Main> par défaut est de 10. Vous pouvez voir le nombre actuel de cartes en main et la limite en bas à droite de l'interface de combat, et la situation de l'adversaire en haut à droite. Il est possible de modifier le nombre de cartes piochées par tour et la limite de la main par d'autres moyens."
  },
  ["Tutorial_54399_Title_b2c6b4aa#1"] = {Text = "Main"},
  ["Tutorial_54400_Desc_0aa8d8d6#1"] = {
    Text = "Dans le mode <TutorialHighlight:Échecs de Phase>, différents éveilleurs ont des <TutorialHighlight:positions> différentes, au total 5. Ce sont respectivement <TutorialHighlight:Gardien>, <TutorialHighlight:lutte>, <TutorialHighlight:Luminis>, <TutorialHighlight:Étoile Maléfique> et <TutorialHighlight:Bénédiction>. Lors de la <TutorialHighlight:composition>, il est nécessaire de sélectionner 4 éveilleurs de positions différentes pour former une équipe."
  },
  ["Tutorial_54400_Title_84476c81#1"] = {
    Text = "Positionnement"
  },
  ["Tutorial_54401_Desc_886bbea5#1"] = {
    Text = "Dans le mode <TutorialHighlight:Échecs de Phase – Pré-groupe>, en cliquant sur « Commencer le matchmaking » dans le coin inférieur droit de l'interface, vous entrerez dans l'écran de composition. Vous pouvez également préparer votre équipe à l'avance dans le <TutorialHighlight:Pré-groupe> sur le côté gauche de l'interface."
  },
  ["Tutorial_54401_Desc_9d39fca9#1"] = {
    Text = "La composition d'équipe peut sauvegarder plusieurs ensembles. En haut à gauche, vous pouvez également éditer le nom de l'équipe, chaque équipe est composée de 4 réveilleurs, 4 roues du destin et 2 posses"
  },
  ["Tutorial_54401_Title_b4e61426#1"] = {Text = "Escouade"},
  ["Tutorial_54705_Desc_e90ae62f#1"] = {
    Text = "Dans le mode <TutorialHighlight:traphase>, en cliquant sur votre <TutorialHighlight:avatar>, choisissez l' <TutorialHighlight:expression de combat> que vous souhaitez envoyer, pour exprimer vos sentiments à votre adversaire !"
  },
  ["Tutorial_54705_Title_fecd6640#1"] = {Text = "expression"},
  ["Tutorial_54706_Desc_713cad62#1"] = {
    Text = "Vous pouvez gagner de l'<TutorialHighlight:Expérience de Pré-groupe> et de l'<TutorialHighlight:Expérience de Sélection de roue> grâce aux combats. Débloquez des <TutorialHighlight:Niveaux de Pré-groupe> et des <TutorialHighlight:Niveaux de Sélection de roue> plus élevés pour des <TutorialHighlight:Récompenses uniques> !"
  },
  ["Tutorial_54706_Desc_9c6b0fcc#1"] = {
    Text = "<TutorialHighlight:Traphase> est un jeu de contre, où chaque participant utilise son équipe pré-assemblée pour <TutorialHighlight:Matchmaker>, avec un appariement des adversaires équivalents à proximité lors des recherches"
  },
  ["Tutorial_54706_Desc_b206a306#1"] = {
    Text = "Chaque semaine, en fonction du classement des points, vous recevrez un <TutorialHighlight:Titre> et obtiendrez des Billets Rose Dorée le lendemain.\n Si vous participez à la fois à « Échecs de Phase » et à « Plongée dans l'illusion », le calcul des Billets Rose Dorée sera basé sur la récompense la plus élevée de ces deux modes de jeu."
  },
  ["Tutorial_54706_Title_33a88bbb#1"] = {
    Text = "Introduction to Dueling"
  },
  ["Tutorial_74798_Desc_4321afe2#1"] = {
    Text = "Des environnements différents de <TutorialHighlight:chapitres de niveau> peuvent largement modifier les règles générales et les effets des créations. Vous pouvez consulter les détails en cliquant sur l'onglet correspondant dans l'interface de chaque niveau."
  },
  ["Tutorial_74798_Title_e8eec8c1#1"] = {
    Text = "Chapitre de niveau"
  },
  ["Tutorial_81370_Desc_53b9d18c#1"] = {
    Text = "<TutorialHighlight:Révision de l'éveillé> permet de récupérer les différentes ressources utilisées pour l'évolution du réveilleur."
  },
  ["Tutorial_81370_Desc_9968603e#1"] = {
    Text = "<TutorialHighlight:Retour à la piscine noire> comprendra l'effet de « régression de développement », et réinitialisera également l'éveillé lui-même, le ramenant à un état non débloqué."
  },
  ["Tutorial_81370_Desc_9e96a7f1#1"] = {
    Text = "<TutorialHighlight:Réinitialisation de l'illumination> réinitialise l'état d'illumination du réveilleur ainsi que la limite de niveau apportée par l'illumination, et rembourse la totalité des matériaux consommés."
  },
  ["Tutorial_81370_Desc_a65b116c#1"] = {
    Text = "<TutorialHighlight:Rétroaction d'élevage> permet de réinitialiser le niveau, l'ascension, les compétences et l'état de profondeur de l'éveil du réveilleur, et tous les matériaux et bons dépensés seront entièrement remboursés."
  },
  ["Tutorial_81370_Title_f858f96c#1"] = {
    Text = "Révision de l'éveillé"
  },
  ["Tutorial_81371_Desc_a4b477f6#1"] = {
    Text = "<TutorialHighlight:Amélioration de l'Éveillé> est l'une des façons les plus rapides d'améliorer les attributs de l'Éveillé. En consommant des <TutorialHighlight:composés de savoir>, vous pouvez augmenter le niveau de l'Éveillé."
  },
  ["Tutorial_81371_Desc_f9345eca#1"] = {
    Text = "Lorsque l'éveillé atteint le niveau maximum, il est nécessaire d'utiliser <TutorialHighlight:Ascension> pour augmenter la limite de niveau. Les éveillés de différents domaines nécessitent des <TutorialHighlight:matériaux d'ascension> différents."
  },
  ["Tutorial_81371_Title_76e3e410#1"] = {
    Text = "Amélioration du corps éveillé"
  },
  ["Tutorial_81372_Desc_1b63f411#1"] = {
    Text = "<TutorialHighlight:Dégagement activé> peut grandement améliorer l'effet des cartes d'instruction de l'Éveilleur. Le niveau d'Éveil 7 débloque <TutorialHighlight:Sur-Exaltation>, permettant à l'Éveilleur d'obtenir des effets supplémentaires lors de l'exaltation. Les niveaux d'Éveil 11 et 15 peuvent augmenter la limite de niveau de l'Éveilleur de 5 niveaux"
  },
  ["Tutorial_81372_Title_025204f8#1"] = {
    Text = "Illuminer Activé"
  }
})
return Text_Tutorial
