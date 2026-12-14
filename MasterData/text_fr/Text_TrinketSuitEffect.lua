__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_TrinketSuitEffect = readonly({
  TrinketSuitEffect_18335_Name = {
    Text = "Avril en hommage"
  },
  TrinketSuitEffect_18335_SuitEffectDesc_1 = {
    Text = "Dégâts critiques +7,2%"
  },
  TrinketSuitEffect_18335_SuitEffectDesc_2 = {
    Text = "<TeamUnique: Équipe Unique> : Au début du tour, si les PV totaux des ennemis sont supérieurs à 75%, le Taux de coup critique temporaire et les Dégâts Critiques du porteur augmentent de 35%."
  },
  TrinketSuitEffect_18336_Name = {
    Text = "Poème circulaire (inachevé)"
  },
  TrinketSuitEffect_18336_SuitEffectDesc_1 = {
    Text = "Résistance à la mort +16.8%"
  },
  TrinketSuitEffect_18336_SuitEffectDesc_2 = {
    Text = "Après le début des tours pairs, réduisez la consommation de calcul d'une carte en main aléatoire de 1"
  },
  TrinketSuitEffect_18337_Name = {
    Text = "Ligne de retour à la mer"
  },
  TrinketSuitEffect_18337_SuitEffectDesc_1 = {
    Text = "Maîtrise des domaines +12"
  },
  TrinketSuitEffect_18337_SuitEffectDesc_2 = {
    Text = "<TeamUnique:Équipe Unique> : au début du combat, le Porteur gagne un montant de FOR égal à 12 % de sa propre Attaque. Si le Royaume actuel est Aequor, il obtient à la place l'effet suivant : « Au début de chaque tour, il y a (50 + 0.25 × la Maîtrise de Royaume de l'équipe) % de chances d'obtenir 1 charge d'Assemblage de tentacules. Si ces chances dépassent 100 %, plusieurs charges peuvent être obtenues. Ces chances sont doublées lors des Combats de Chef. »"
  },
  TrinketSuitEffect_18338_Name = {
    Text = "Lapin maudit"
  },
  TrinketSuitEffect_18338_SuitEffectDesc_1 = {
    Text = "Maîtrise des domaines +12"
  },
  TrinketSuitEffect_18338_SuitEffectDesc_2 = {
    Text = "Les boucliers et la régénération de vie infligés par le porteur augmentent de 12%"
  },
  TrinketSuitEffect_18339_Name = {Text = "Antinomie"},
  TrinketSuitEffect_18339_SuitEffectDesc_1 = {
    Text = "Niveau de recharge de clé en argent +7.2"
  },
  TrinketSuitEffect_18339_SuitEffectDesc_2 = {
    Text = "<TeamUnique:Équipe Unique> : Augmente l'Aliemus de base du porteur de 20. Augmente le Taux Critique, les Dégâts Critiques, le Bouclier du personnage et la Régénération de PV des Cartes d'instruction du porteur de 20%."
  },
  TrinketSuitEffect_18340_Name = {
    Text = "Forme organique"
  },
  TrinketSuitEffect_18340_SuitEffectDesc_1 = {
    Text = "Chute de signes +3,6%"
  },
  TrinketSuitEffect_18340_SuitEffectDesc_2 = {
    Text = "<TeamUnique: Équipe Unique>. Au début de l'exploration, réduit jusqu'à 100% de Résistance à la mort. Pour chaque 1% réduit, augmente l'Aliemus du porteur de 0,15%."
  },
  TrinketSuitEffect_18341_Name = {
    Text = "Frisson Écarlate"
  },
  TrinketSuitEffect_18341_SuitEffectDesc_1 = {
    Text = "Dégâts critiques +7,2%"
  },
  TrinketSuitEffect_18341_SuitEffectDesc_2 = {
    Text = "Après avoir libéré la clé, le porteur obtient 30 % de taux critique temporaire"
  },
  TrinketSuitEffect_18342_Name = {
    Text = "Standard Concordance SSR"
  },
  TrinketSuitEffect_18342_SuitEffectDesc_1 = {
    Text = "Résistance à la mort +16.8%"
  },
  TrinketSuitEffect_18342_SuitEffectDesc_2 = {
    Text = "L'augmentation des dégâts, guérison et bouclier causés par l'équipementeur de 15%"
  },
  TrinketSuitEffect_18343_Name = {
    Text = "Pacte standard R"
  },
  TrinketSuitEffect_18343_SuitEffectDesc_1 = {
    Text = "Résistance à la mort +16.8%"
  },
  TrinketSuitEffect_18343_SuitEffectDesc_2 = {
    Text = "L'augmentation des dégâts, guérison et bouclier causés par l'équipementeur de 15%"
  },
  TrinketSuitEffect_18344_Name = {
    Text = "Appel mécanique"
  },
  TrinketSuitEffect_18344_SuitEffectDesc_1 = {
    Text = "Maîtrise des domaines +12"
  },
  TrinketSuitEffect_18344_SuitEffectDesc_2 = {
    Text = "Au premier tour de chaque combat, obtenez 1 point d'arithmétique, et en combat de boss, obtenez 1 point d'arithmétique supplémentaire tous les 4 tours"
  },
  TrinketSuitEffect_18345_Name = {
    Text = "Cérémonie de Photosynthèse"
  },
  TrinketSuitEffect_18345_SuitEffectDesc_1 = {
    Text = "Amplification de Dégâts +7.2%"
  },
  TrinketSuitEffect_18345_SuitEffectDesc_2 = {
    Text = "<TeamUnique: Équipe Unique> : Après que la Carte d'instruction du porteur entre dans l'Espace Hyperspatial, Fusion d'Embryon +25~50. Plus les PV actuels sont bas, plus la Fusion d'Embryon gagnée est élevée."
  },
  TrinketSuitEffect_18346_Name = {
    Text = "Évolution supplémentaire"
  },
  TrinketSuitEffect_18346_SuitEffectDesc_1 = {
    Text = "Niveau de recharge de folie +2.4"
  },
  TrinketSuitEffect_18346_SuitEffectDesc_2 = {
    Text = "<TeamUnique:Équipe Unique> : Au début de l'exploration, gagnez 35 Aliemus. Après avoir utilisé l'Exaltation dans ce combat, gagnez 2 Aliemus à la fin du tour. Cet effet peut se cumuler jusqu'à 3 fois."
  },
  TrinketSuitEffect_18347_Name = {
    Text = "Vitalité Drainée"
  },
  TrinketSuitEffect_18347_SuitEffectDesc_1 = {
    Text = "Niveau de recharge de clé en argent +7.2"
  },
  TrinketSuitEffect_18347_SuitEffectDesc_2 = {
    Text = "<TeamUnique: Équipe Unique> : À la fin du tour, gagnez un Fragment de clé équivalent à 200% de la Régénération de Fragment de clé du porteur. Si le Royaume actuel est «Chair», l'Effet devient : pour chaque 5 points de Régénération de Fragment de clé, Fusion d'Embryon +1."
  },
  TrinketSuitEffect_18348_Name = {
    Text = "Rêve médicinal"
  },
  TrinketSuitEffect_18348_SuitEffectDesc_1 = {
    Text = "Dégâts fort +4.8%"
  },
  TrinketSuitEffect_18348_SuitEffectDesc_2 = {
    Text = "<TeamUnique:Équipe Unique>: Perd 8 Marques noires à la fin du combat. Au début du combat, mélange une copie originale de chacune des Cartes d'instruction innées du porteur (à l'exception d'Attaque et de Défense) dans la Pioche."
  },
  TrinketSuitEffect_18349_Name = {Text = "Slime Doux"},
  TrinketSuitEffect_18349_SuitEffectDesc_1 = {
    Text = "Résistance à la mort +25.2%"
  },
  TrinketSuitEffect_18349_SuitEffectDesc_2 = {
    Text = "<TeamUnique:Équipe Unique>. Si « Annihilation » est déclenchée et que la Posture de tentacule est changée dans le même tour, le Bouclier du personnage, les Répondre et les Dégâts Finaux du porteur +25% ce tour-ci, avec un temps de recharge de 3 tours."
  },
  TrinketSuitEffect_18350_Name = {
    Text = "Chat du théâtre (inachevé)"
  },
  TrinketSuitEffect_18350_SuitEffectDesc_1 = {
    Text = "Résistance à la mort +16.8%"
  },
  TrinketSuitEffect_18350_SuitEffectDesc_2 = {
    Text = "L'équipement inflige toujours des critiques aux ennemis avec plus de 75% de vie"
  },
  TrinketSuitEffect_18351_Name = {
    Text = "Anneau des 36 Salles"
  },
  TrinketSuitEffect_18351_SuitEffectDesc_1 = {
    Text = "Niveau de recharge de folie +2.4"
  },
  TrinketSuitEffect_18351_SuitEffectDesc_2 = {
    Text = "<TeamUnique: Équipe Unique>. La limite de Fragment de clé et le coût en Fragment de clé du Décret Clé augmentent de +200. Le Taux Critique, les Dégâts Critiques, le Bouclier et la Régénération de PV de l'Exaltation augmentent de 30%."
  },
  TrinketSuitEffect_18352_Name = {
    Text = "Jumeaux Distordus·Blanc"
  },
  TrinketSuitEffect_18352_SuitEffectDesc_1 = {
    Text = "Résistance à la mort +16.8%"
  },
  TrinketSuitEffect_18352_SuitEffectDesc_2 = {
    Text = "Après le début des tours pairs, ajoutez la \"défense\" d'un porteur équipé de <NothingnessIconKeywords:illusion> et <DepleteIconKeywords:épuiser> à votre main"
  },
  TrinketSuitEffect_18353_Name = {
    Text = "Étreinte écarlate"
  },
  TrinketSuitEffect_18353_SuitEffectDesc_1 = {
    Text = "Taux critique +4,8 %"
  },
  TrinketSuitEffect_18353_SuitEffectDesc_2 = {
    Text = "Lorsque l'équipementeur cause des dégâts, il obtient 35 points de s-énergie, si des dégâts critiques sont infligés, il obtient plutôt 70 points de s-énergie, déclenche maximum 3 fois par tour"
  },
  TrinketSuitEffect_18354_Name = {
    Text = "Pacte standard SR"
  },
  TrinketSuitEffect_18354_SuitEffectDesc_1 = {
    Text = "Résistance à la mort +16.8%"
  },
  TrinketSuitEffect_18354_SuitEffectDesc_2 = {
    Text = "L'augmentation des dégâts, guérison et bouclier causés par l'équipementeur de 15%"
  },
  TrinketSuitEffect_18355_Name = {
    Text = "Apocalypse Immaculé"
  },
  TrinketSuitEffect_18355_SuitEffectDesc_1 = {
    Text = "Niveau de recharge de clé en argent +7.2"
  },
  TrinketSuitEffect_18355_SuitEffectDesc_2 = {
    Text = "<TeamUnique: Équipe Unique>: Après avoir utilisé le Décret Clé, récupère des PV équivalents à 12% de la Constitution du porteur, l'effet augmente en fonction du pourcentage de Points de vie perdus, pour un maximum de 24% de la Constitution du porteur."
  },
  TrinketSuitEffect_18356_Name = {
    Text = "Loup des steppes"
  },
  TrinketSuitEffect_18356_SuitEffectDesc_1 = {
    Text = "Dégâts fort +4.8%"
  },
  TrinketSuitEffect_18356_SuitEffectDesc_2 = {
    Text = "L'attaquant augmente les dégâts de base de 20%, et le <IntoxicationIconKeywords:poison> et le <RetaliateIconKeywords:comptoir> causés augmentent de 10%"
  },
  TrinketSuitEffect_18357_Name = {
    Text = "Fête Éloignée"
  },
  TrinketSuitEffect_18357_SuitEffectDesc_1 = {
    Text = "Chute de signes +3,6%"
  },
  TrinketSuitEffect_18357_SuitEffectDesc_2 = {
    Text = "Au début de l'exploration, obtenez 10 sigils noirs. L'équipement « défense » du porteur augmente de 60% les boucliers"
  },
  TrinketSuitEffect_18358_Name = {
    Text = "Jumeaux Distordus·noir"
  },
  TrinketSuitEffect_18358_SuitEffectDesc_1 = {
    Text = "Taux critique +4,8 %"
  },
  TrinketSuitEffect_18358_SuitEffectDesc_2 = {
    Text = "Après le début du tour impair, ajoutez une carte « frappe » au joueur avec ajout de <NothingnessIconKeywords:illusion> et <DepleteIconKeywords:épuiser>"
  },
  TrinketSuitEffect_18359_Name = {
    Text = "Chrysalis de la jeune fille"
  },
  TrinketSuitEffect_18359_SuitEffectDesc_1 = {
    Text = "Taux Critique +7.2%"
  },
  TrinketSuitEffect_18359_SuitEffectDesc_2 = {
    Text = "<TeamUnique:Équipe Unique>. Le porteur obtient 8% de Dommages critiques temporaires pour chaque Tentacule après avoir consommé un Embryon pour la première fois chaque tour, jusqu'à 80%."
  },
  TrinketSuitEffect_18360_Name = {
    Text = "Chuchotements du Lieu de Sépulture"
  },
  TrinketSuitEffect_18360_SuitEffectDesc_1 = {
    Text = "Résistance à la mort +16.8%"
  },
  TrinketSuitEffect_18360_SuitEffectDesc_2 = {
    Text = "Au début du niveau, <DeathResistanceIconKeywords:résistance à la mort> augmente de 25%. Après avoir déclenché la résistance à la mort, le porteur gagne 50 points de folie"
  },
  TrinketSuitEffect_99234_Name = {Text = "humus"},
  TrinketSuitEffect_99234_SuitEffectDesc_1 = {
    Text = "Texte temporaire"
  },
  TrinketSuitEffect_99234_SuitEffectDesc_2 = {
    Text = "Texte temporaire"
  },
  TrinketSuitEffect_99235_Name = {Text = "Ascension"},
  TrinketSuitEffect_99235_SuitEffectDesc_1 = {
    Text = "Texte temporaire"
  },
  TrinketSuitEffect_99235_SuitEffectDesc_2 = {
    Text = "Texte temporaire"
  },
  TrinketSuitEffect_99236_Name = {Text = "Styx"},
  TrinketSuitEffect_99236_SuitEffectDesc_1 = {
    Text = "Texte temporaire"
  },
  TrinketSuitEffect_99236_SuitEffectDesc_2 = {
    Text = "Texte temporaire"
  }
})
return Text_TrinketSuitEffect
