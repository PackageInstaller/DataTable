__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_CommonID = readonly({
  CommonID_Account_Desc = {Text = "Compte"},
  CommonID_AchieveCommemorativeData_Dmg_Desc = {
    Text = "Dégâts maximum"
  },
  CommonID_AchieveCommemorativeData_Poison_Desc = {
    Text = "Niveau le plus élevé"
  },
  CommonID_AchieveCommemorativeData_Time_Desc = {
    Text = "Temps de réalisation"
  },
  CommonID_AchieveType0_Desc = {
    Text = "Tous les succès"
  },
  CommonID_AchieveType1_Desc = {
    Text = ": Histoire de croissance"
  },
  CommonID_AchieveType2_Desc = {
    Text = "Marque d'enquête"
  },
  CommonID_AchieveType3_Desc = {
    Text = "Journal de combat"
  },
  CommonID_AchieveType4_Desc = {
    Text = "Carrière de gardien du secret"
  },
  CommonID_Add_State_Desc = {
    Text = ": Ajouter un état"
  },
  CommonID_All_Desc = {Text = "Tous"},
  CommonID_AnyAvgFirstTrigger_Desc = {
    Text = "Condition de réussite : déclencher un nœud de scénario"
  },
  CommonID_AnyEntryInGroupUnlock_Desc = {
    Text = "Condition de réussite : déverrouiller une entrée de l'encyclopédie"
  },
  CommonID_AnyEventFirstTrigger_Desc = {
    Text = "Condition de réussite : déclencher un événement"
  },
  CommonID_AnyItemFirstGet_Desc = {
    Text = "Condition de réussite : obtenir un objet"
  },
  CommonID_AnyNodeTypeFirstTrigger_Desc = {
    Text = "Condition de réussite : déclencher un type de nœud"
  },
  CommonID_AnyRelicFirstGet_Desc = {
    Text = "Condition de réussite : obtenir une création"
  },
  CommonID_AnyStageFirstClear_Desc = {
    Text = "Condition de réussite : terminer un niveau pour la première fois"
  },
  CommonID_AppointTaskRewardAdd_Desc = {
    Text = "Récompense de mission déléguée augmentée"
  },
  CommonID_Attr_Promote_Desc = {
    Text = "Amélioration des attributs"
  },
  CommonID_AwakerDied_Desc = {
    Text = "Réveilleur décédé"
  },
  CommonID_AwakerMonster_Desc = {
    Text = "Chef de l'éveil"
  },
  CommonID_BN_Desc = {
    Text = "Bengali (alpha)"
  },
  CommonID_BanBattlePos_Desc = {
    Text = "Non déployable"
  },
  CommonID_Battle_Desc = {Text = "Bataille"},
  CommonID_Blue_Desc = {Text = "Bleu"},
  CommonID_Boss_Desc = {Text = "Chef"},
  CommonID_BundleShortcutKey_Desc = {
    Text = "Configuration des touches"
  },
  CommonID_CN_Desc = {
    Text = ": Chinois simplifié"
  },
  CommonID_CardBorder_Desc = {
    Text = "Cosmétique de carte"
  },
  CommonID_CardSlots_LevelUp_Desc = {
    Text = "Emplacement de mise à niveau"
  },
  CommonID_Card_AdvancedImagery_Desc = {
    Text = "Imagerie avancée"
  },
  CommonID_Card_AttachPost_Desc = {Text = "Poursuite"},
  CommonID_Card_Awake_Desc = {Text = "Éveiller"},
  CommonID_Card_Curse_Desc = {
    Text = "Carte de symptôme"
  },
  CommonID_Card_Defend_Desc = {
    Text = "Carte de défense"
  },
  CommonID_Card_Developing_Desc = {
    Text = "En développement"
  },
  CommonID_Card_Extend_Desc = {
    Text = "Carte dérivée"
  },
  CommonID_Card_Fraud_Desc = {Text = "Fraude"},
  CommonID_Card_Imagery_Desc = {Text = "Imagerie"},
  CommonID_Card_Inscription_Desc = {
    Text = "Carte de glyphe"
  },
  CommonID_Card_KeeperSkill_Desc = {
    Text = "Carte de commande"
  },
  CommonID_Card_Potion_Desc = {
    Text = "Carte de potion"
  },
  CommonID_Card_Skill_Desc = {
    Text = "Carte de compétence"
  },
  CommonID_Card_StarSign_Desc = {
    Text = "Carte d’astérisme"
  },
  CommonID_Card_State_Desc = {
    Text = "Carte d'état"
  },
  CommonID_Card_Strike_Desc = {
    Text = "Carte de frappe"
  },
  CommonID_Card_Weapon_Desc = {
    Text = "Carte de la roulette du destin"
  },
  CommonID_CastSkillLevel_Desc = {
    Text = "Niveau de compétence de sort"
  },
  CommonID_Challenge_Desc = {
    Text = "Investigation"
  },
  CommonID_Change_Skill_Desc = {
    Text = "Remplacer la compétence"
  },
  CommonID_Chinese_Desc = {Text = "Chinois"},
  CommonID_ChooseHandCard_Desc = {
    Text = "Choisissez une carte en main"
  },
  CommonID_ClickToQuit_Desc = {
    Text = "Cliquez pour quitter"
  },
  CommonID_ClickToView_Desc = {
    Text = "Cliquez pour voir"
  },
  CommonID_Click_Desc = {
    Text = "Cliquez pour sauter"
  },
  CommonID_Close_Desc = {Text = "Fermer"},
  CommonID_ComingSoon_Desc = {Text = "À suivre"},
  CommonID_CommonAttr_Desc = {
    Text = "Bonus de caractéristiques générales"
  },
  CommonID_Common_Desc = {Text = "Ordinaire"},
  CommonID_ContinuousSound_Desc = {
    Text = "Lecture continue"
  },
  CommonID_CopperAchieve_Desc = {Text = "Cuivre"},
  CommonID_CountingStart_Desc = {
    Text = "Compte à rebours lancé pendant notre tour"
  },
  CommonID_Custom_Desc = {
    Text = "Personnalisation"
  },
  CommonID_DE_Desc = {
    Text = "Allemand (GPT beta)"
  },
  CommonID_DPS_Desc = {Text = "Assaut"},
  CommonID_DepressionHit_Desc = {
    Text = "Touché dépression"
  },
  CommonID_DisableKeeperSkill_Desc = {
    Text = "Désactiver les compétences du protagoniste"
  },
  CommonID_DisableTrinketSuitEffect_Desc = {
    Text = "Désactiver le pacte"
  },
  CommonID_DisableWeapon_Desc = {
    Text = "Désactiver la Roue du Destin"
  },
  CommonID_Display_Desc = {Text = "Écran"},
  CommonID_DropdownList_Desc = {
    Text = "Liste déroulante"
  },
  CommonID_EN_Desc = {
    Text = "Anglais (bêta)"
  },
  CommonID_ES_Desc = {
    Text = "Espagnol (GPT beta)"
  },
  CommonID_Elite_Desc = {Text = "Élite"},
  CommonID_EmojiType_10_Desc = {
    Text = "Mini Missaga"
  },
  CommonID_EmojiType_11_Desc = {
    Text = "Tour inverse"
  },
  CommonID_EmojiType_12_Desc = {
    Text = "Quotidien de Missaga"
  },
  CommonID_EmojiType_13_Desc = {
    Text = "Joyeuse Missaga"
  },
  CommonID_EmojiType_14_Desc = {
    Text = "Mécontent de Missaga"
  },
  CommonID_EmojiType_15_Desc = {
    Text = "Vie sur le campus"
  },
  CommonID_EmojiType_16_Desc = {
    Text = "Une journée paisible"
  },
  CommonID_EmojiType_17_Desc = {
    Text = "Temps libre scolaire"
  },
  CommonID_EmojiType_18_Desc = {
    Text = "Mizag avec amour"
  },
  CommonID_EmojiType_19_Desc = {
    Text = "Vacances de Mizag"
  },
  CommonID_EmojiType_1_Desc = {
    Text = "Missaga Douce"
  },
  CommonID_EmojiType_20_Desc = {
    Text = "Hiver Mizag"
  },
  CommonID_EmojiType_21_Desc = {
    Text = "Fête du pain d'épice"
  },
  CommonID_EmojiType_22_Desc = {
    Text = "Anecdotes de campus"
  },
  CommonID_EmojiType_23_Desc = {
    Text = "Enquêteur Mizag"
  },
  CommonID_EmojiType_24_Desc = {
    Text = "Interlude de Mizag"
  },
  CommonID_EmojiType_25_Desc = {
    Text = "Chant de Saya"
  },
  CommonID_EmojiType_2_Desc = {
    Text = "Veille de la fête"
  },
  CommonID_EmojiType_3_Desc = {
    Text = "Les mille facettes du monde"
  },
  CommonID_EmojiType_4_Desc = {
    Text = "Veille de l'oubli Q"
  },
  CommonID_EmojiType_5_Desc = {
    Text = "Communication de phase"
  },
  CommonID_EmojiType_6_Desc = {
    Text = "Brille Missaga"
  },
  CommonID_EmojiType_7_Desc = {
    Text = "Missaga folle"
  },
  CommonID_EmojiType_8_Desc = {
    Text = "Façon détendue de Missaga"
  },
  CommonID_EmojiType_9_Desc = {
    Text = "Sagesse de Missaga"
  },
  CommonID_Enchant_Desc = {Text = "Oraison"},
  CommonID_Entrance_Desc = {
    Text = "Entrée pop-up"
  },
  CommonID_FALSE_Desc = {Text = "Non"},
  CommonID_FR_Desc = {
    Text = "Français (GPT beta)"
  },
  CommonID_Forged_Desc = {
    Text = "Renforcement"
  },
  CommonID_FreeBattlePos_Desc = {
    Text = "Déploiement libre"
  },
  CommonID_FullScreen_Desc = {
    Text = "Plein écran"
  },
  CommonID_Gender_Boy_Desc = {Text = "Homme"},
  CommonID_Gender_Girl_Desc = {Text = "Femme"},
  CommonID_GetLikeLevel_Desc = {Text = "Fonction"},
  CommonID_GmaeVoice_Desc = {
    Text = "Voix du jeu"
  },
  CommonID_GoldAchieve_Desc = {Text = "Or"},
  CommonID_Hall_Desc = {Text = "Hall"},
  CommonID_HarvestAdd_Desc = {
    Text = "Récompense de foyer augmentée"
  },
  CommonID_HaveAwaker_Desc = {
    Text = "Condition de réussite : posséder un éveillé de la liste"
  },
  CommonID_HeadType_1_Desc = {
    Text = "Au nom de la Clé d'Argent"
  },
  CommonID_HeadType_2_Desc = {
    Text = "Photo de dossier mélancolique"
  },
  CommonID_HeadType_3_Desc = {
    Text = "Hier qui ne s'estompe pas"
  },
  CommonID_HeadType_4_Desc = {
    Text = "Collection de timbres"
  },
  CommonID_High_Desc = {Text = "Haut"},
  CommonID_Holy_Desc = {
    Text = "Sanctification"
  },
  CommonID_ID_Desc = {
    Text = "Indonésien (GPT beta)"
  },
  CommonID_IT_Desc = {
    Text = "Italien (alpha)"
  },
  CommonID_Image_Desc = {Text = "Image"},
  CommonID_Intent_AttackBuff_Desc = {
    Text = ": Intention du monstre d'attaquer et de renforcer"
  },
  CommonID_Intent_AttackDebuffD09Skill2_Desc = {
    Text = ": Intention du monstre d'attaquer et d'affaiblir"
  },
  CommonID_Intent_AttackDebuff_Desc = {
    Text = ": Intention du monstre d'attaquer et d'affaiblir"
  },
  CommonID_Intent_AttackDefence_Desc = {
    Text = "Le monstre a l'intention d'attaquer et de défendre"
  },
  CommonID_Intent_Attack_Desc = {
    Text = ": Intention du monstre d'attaquer"
  },
  CommonID_Intent_Buff_Desc = {
    Text = ": Intention du monstre de renforcer"
  },
  CommonID_Intent_Burst2_Desc = {
    Text = ": Intention du monstre de folie non-attaque"
  },
  CommonID_Intent_Burst3_Desc = {
    Text = "Le monstre a l'intention de super folie"
  },
  CommonID_Intent_Burst4_Desc = {
    Text = "Intention du monstre de provoquer la fin"
  },
  CommonID_Intent_Burst_Desc = {
    Text = ": Intention du monstre de folie"
  },
  CommonID_Intent_DCB022Buff_Desc = {
    Text = ": Intention du monstre de renforcer"
  },
  CommonID_Intent_DCB024Buff_Desc = {
    Text = ": Intention du monstre de renforcer"
  },
  CommonID_Intent_Debuff_Desc = {
    Text = ": Intention du monstre d'affaiblir"
  },
  CommonID_Intent_DefenceBuff_Desc = {
    Text = "Le monstre a l'intention de défendre et de renforcer"
  },
  CommonID_Intent_DefenceDebuff_Desc = {
    Text = "Le monstre a l'intention de défendre et de réduire"
  },
  CommonID_Intent_Defence_Desc = {
    Text = "Le monstre a l'intention de défendre"
  },
  CommonID_Intent_Dizzy_Desc = {
    Text = ": Intention du monstre d'étourdir"
  },
  CommonID_Intent_HeavyAttackDCB02_Desc = {
    Text = ": Intention du monstre d'attaque lourde"
  },
  CommonID_Intent_HeavyAttack_Desc = {
    Text = ": Intention du monstre d'attaque lourde"
  },
  CommonID_Intent_StrongBuff_Desc = {
    Text = ": Intention du monstre de renforcer fortement"
  },
  CommonID_Intent_StrongDebuff_Desc = {
    Text = ": Intention du monstre d'affaiblir fortement"
  },
  CommonID_Intent_Unknown1_Desc = {
    Text = ": Intention du monstre inconnue"
  },
  CommonID_Intent_Unknown2_Desc = {
    Text = ": Intention du monstre inconnue"
  },
  CommonID_Intent_Unknown3_Desc = {
    Text = ": Intention du monstre inconnue"
  },
  CommonID_Intent_Unknown4_Desc = {
    Text = ": Intention du monstre inconnue"
  },
  CommonID_Intent_Unknown5_Desc = {
    Text = ": Intention du monstre inconnue"
  },
  CommonID_Intent_Unknown6_Desc = {
    Text = ": Intention du monstre inconnue"
  },
  CommonID_Intent_Unknown_Desc = {
    Text = ": Intention du monstre inconnue"
  },
  CommonID_ItemManagement_Desc = {Text = "Objet"},
  CommonID_JP_Desc = {
    Text = "Japonais (GPT beta)"
  },
  CommonID_KR_Desc = {
    Text = "Coréen (GPT beta)"
  },
  CommonID_Keeper_Skill_Desc = {
    Text = "Compétences du héros"
  },
  CommonID_KeyType_1_Desc = {Text = "Oubli"},
  CommonID_KeyType_2_Desc = {
    Text = "Domaine du Chaos"
  },
  CommonID_KeyType_3_Desc = {
    Text = "Royaume des profondeurs"
  },
  CommonID_KeyType_4_Desc = {
    Text = "Royaume de Chair et de Sang"
  },
  CommonID_KeyType_5_Desc = {
    Text = "Ultra royaume"
  },
  CommonID_Key_Desc = {Text = "Bouton"},
  CommonID_Language_Desc = {Text = "Langue"},
  CommonID_LevelLimit_Promote_Desc = {
    Text = ": Limite de niveau augmentée"
  },
  CommonID_Low_Desc = {Text = "Bas"},
  CommonID_Management_Desc = {
    Text = "Aller gérer"
  },
  CommonID_ManiaHit_Desc = {
    Text = "Touché manie"
  },
  CommonID_MasterVolume_Desc = {
    Text = "Contrôle général"
  },
  CommonID_MaterialsReturn_Desc = {
    Text = "Récupérer les ressources consommées"
  },
  CommonID_MessagePush_Desc = {
    Text = "Notification"
  },
  CommonID_Message_Desc = {Text = "Message"},
  CommonID_Middle_Desc = {Text = "Moyen"},
  CommonID_Modify_Desc = {
    Text = "Cliquez pour modifier"
  },
  CommonID_MonsterGrade1_Desc = {
    Text = "Un petit monstre"
  },
  CommonID_MonsterGrade2_Desc = {
    Text = "Petit monstre de niveau 2"
  },
  CommonID_MotherTreeMonster_Desc = {
    Text = "L'arbre mère"
  },
  CommonID_MultiplierXP_Desc = {
    Text = "Renforcement d'expérience multipliée"
  },
  CommonID_Mute_Desc = {Text = "Silence"},
  CommonID_NotAwakerMonster_Desc = {
    Text = "Chef des non-réveillés"
  },
  CommonID_Open_Desc = {Text = "Ouvrir"},
  CommonID_OperationImpossible_Desc = {
    Text = "Le joueur ne peut pas effectuer d'actions (jouer des cartes, libérer l'exaltation) en raison de diverses raisons (puissance de calcul insuffisante, tour adverse, scellement, pétrification, etc.)."
  },
  CommonID_OperationStop_Desc = {
    Text = "La durée cumulée de réflexion pendant le tour allié a atteint sa valeur maximale (configurée dans la table des constantes)"
  },
  CommonID_Orange_Desc = {Text = "Or"},
  CommonID_PT_Desc = {
    Text = "Portugais (GPT beta)"
  },
  CommonID_PVP_Desc = {
    Text = "Échecs de Phase"
  },
  CommonID_PassiveSkill_Desc = {
    Text = "Compétence passive"
  },
  CommonID_PersonalProfile_Desc = {
    Text = "Dossier personnel"
  },
  CommonID_PlayerEnter_Desc = {
    Text = "Début du jeu, après que les joueurs aient choisi leurs cartes"
  },
  CommonID_PlayerFiles_Desc = {
    Text = "Dossier du Gardien"
  },
  CommonID_Potency_Desc = {
    Text = "Dégagement"
  },
  CommonID_Privacy_Desc = {
    Text = "Vie privée"
  },
  CommonID_Purple_Desc = {
    Text = "Pendule chronique"
  },
  CommonID_RU_Desc = {
    Text = "Russe (GPT beta)"
  },
  CommonID_RedGlow_Desc = {
    Text = "Effet de lumière rouge"
  },
  CommonID_Red_Desc = {
    Text = "malédiction"
  },
  CommonID_Redeem_Desc = {
    Text = "Aller échanger"
  },
  CommonID_ReletedAwakerInEnemies_Desc = {
    Text = "Dialogue entre l'éveillé adverse et les éveillés de notre équipe"
  },
  CommonID_Relic_Desc = {Text = "Relique"},
  CommonID_Repair_Desc = {
    Text = "Aller réparer"
  },
  CommonID_ResNeedReduce_Desc = {
    Text = "Réduction des ressources nécessaires"
  },
  CommonID_SUP_Desc = {Text = "Chœur"},
  CommonID_SellCard_Desc = {
    Text = "Vendre des cartes"
  },
  CommonID_ShortcutKey_Desc = {Text = "Raccourci"},
  CommonID_SilverAchieve_Desc = {Text = "Argent"},
  CommonID_Sin_Desc = {
    Text = "Péché originel"
  },
  CommonID_SkillReady_Desc = {
    Text = "Moment où la jauge de folie est pleine et peut être activée par un clic pour déclencher une exaltation"
  },
  CommonID_Skill_LevelUp_Desc = {
    Text = "Améliorer les compétences"
  },
  CommonID_Slider_Desc = {
    Text = "Curseur de valeur"
  },
  CommonID_SlotCardLevel_Desc = {
    Text = "Niveau de slot initial"
  },
  CommonID_SoundBalance_Desc = {
    Text = "Équilibre de la voix"
  },
  CommonID_SpecificCommunicateTrig_Desc = {
    Text = ": Tâche accomplie : conversation activée avec le terminal désigné"
  },
  CommonID_StageDropAdd_Desc = {
    Text = "Augmentation de la production de donjon"
  },
  CommonID_StageGroupAllClear_Desc = {
    Text = "Condition d’achèvement de mission : Terminer les niveaux dans la plage spécifiée d’un chapitre ; si aucun niveau n’est spécifié, le groupe de niveaux entier doit être terminé\nParamètre 1 : ID du groupe de niveaux\nParamètre 2 : Niveau.Séquence"
  },
  CommonID_Switch_Desc = {
    Text = "Interrupteur"
  },
  CommonID_System_Desc = {Text = "Système"},
  CommonID_TH_Desc = {
    Text = "Thaï (GPT beta)"
  },
  CommonID_TRUE_Desc = {Text = "Oui"},
  CommonID_TR_Desc = {
    Text = "Turc (alpha)"
  },
  CommonID_TW_Desc = {
    Text = "Chinois traditionnel"
  },
  CommonID_T_Desc = {Text = "Guardien"},
  CommonID_TaskCount_Desc = {Text = "Comptage"},
  CommonID_TaskInProgress_Desc = {Text = "En cours"},
  CommonID_TaweiMonster_Desc = {
    Text = "Tour sombre"
  },
  CommonID_Through1_Desc = {
    Text = "Compétence passive 1"
  },
  CommonID_Through2_Desc = {
    Text = "Compétence passive 2"
  },
  CommonID_Tips_Desc = {
    Text = "Avertissement"
  },
  CommonID_TranslationLabel_Desc = {
    Text = "Marqueur de progression de la traduction"
  },
  CommonID_Ulti_Skill_Desc = {Text = "Exaltation"},
  CommonID_UtlSkill_Promote_Desc = {
    Text = "Surexaltation de la folie"
  },
  CommonID_VN_Desc = {
    Text = "Vietnamien (GPT beta)"
  },
  CommonID_VeryHigh_Desc = {Text = "Très haut"},
  CommonID_VeryLow_Desc = {Text = "Très bas"},
  CommonID_View_Desc = {Text = "Aller voir"},
  CommonID_Voice_Desc = {Text = "Voix"},
  CommonID_Web_Desc = {
    Text = "Redirection de page"
  },
  CommonID_White_Desc = {Text = "Argent"},
  CommonID_WindowNotFocusVoice_Desc = {
    Text = "Effets sonores lorsque la fenêtre n'est pas active"
  },
  CommonID_Window_Desc = {Text = "Fenêtre"},
  CommonID_YellowGlow_Desc = {
    Text = "Effet lumineux jaune"
  }
})
return Text_CommonID
