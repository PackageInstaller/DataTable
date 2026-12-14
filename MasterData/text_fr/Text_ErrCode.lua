__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_ErrCode = readonly({
  ErrCode_CMD_UNDEFINED_Desc = {
    Text = "Commande inexistante"
  },
  ErrCode_ERR_ACTIVITY_FINISH_Desc = {
    Text = "Événement terminé"
  },
  ErrCode_ERR_ACTIVITY_LOGINDAILY_Desc = {
    Text = "Jours de connexion insuffisants, récompense non disponible"
  },
  ErrCode_ERR_ACTIVITY_NOT_CONDITION_Desc = {
    Text = "Conditions non remplies pour participer à l'événement"
  },
  ErrCode_ERR_ACTIVITY_NOT_FIND_Desc = {
    Text = "Activité inexistante"
  },
  ErrCode_ERR_ACTIVITY_NOT_HANDLE_CLASS_Desc = {
    Text = "Événement non développé"
  },
  ErrCode_ERR_ACTIVITY_NOT_OPEN_Desc = {
    Text = "Événement non commencé"
  },
  ErrCode_ERR_ACTIVITY_TASK_NOT_FINISH_Desc = {
    Text = "Événement non terminé"
  },
  ErrCode_ERR_ACTIVITY_TRIALSTAGE_FAIL_Desc = {
    Text = "Événement d'essai, les niveaux non terminés ne peuvent pas recevoir de récompenses"
  },
  ErrCode_ERR_ACTIVITY_TRIAL_NOT_STAGE_Desc = {
    Text = "Événement d'essai, niveau introuvable"
  },
  ErrCode_ERR_ASSISTED_ONCE_Desc = {
    Text = "Ce gardien a déjà fourni une assistance pour cette activité"
  },
  ErrCode_ERR_ASSIST_NEED_FOLLOW_EACHOTHER_Desc = {
    Text = "Seuls les gardiens mutuellement abonnés peuvent s'entraider dans cette activité"
  },
  ErrCode_ERR_ASSIST_STAR_LIMIT_Desc = {
    Text = "Le nombre d'assistance au combat courante du Gardien a atteint sa limite, veuillez ajuster la liste d'assistance au combat courante"
  },
  ErrCode_ERR_AWAKER_NOT_ARRIVED_LEVEL_Desc = {
    Text = "Conditions d'amélioration de compétence non remplies"
  },
  ErrCode_ERR_AWAKER_NOT_BREAKLEVEL_Desc = {
    Text = "Le grade du réveilleur n'est pas suffisant pour l'élévation"
  },
  ErrCode_ERR_AWAKER_START_DROP_DATE_Desc = {
    Text = "L'éveillé ne sera disponible qu'à partir de [date/heure]"
  },
  ErrCode_ERR_AWAKER_USED_Desc = {
    Text = "L'éveillé a déjà été utilisé"
  },
  ErrCode_ERR_AlREADY_BAN_Desc = {
    Text = "Ne pas bloquer à nouveau"
  },
  ErrCode_ERR_BANNED_Desc = {
    Text = "Vous avez été ajouté à la liste noire de l'adversaire, vous ne pouvez pas agir"
  },
  ErrCode_ERR_BANNED_FOLLOW_LIKE_Desc = {
    Text = "Tu as été mis sur la liste noire par l'autre personne, tu ne peux pas suivre ou aimer"
  },
  ErrCode_ERR_BAN_FOLLOW_LIKE_Desc = {
    Text = "Tu as mis l'autre personne sur la liste noire, tu ne peux pas aimer ou suivre"
  },
  ErrCode_ERR_BAN_NUM_LIMIT_Desc = {
    Text = "Nombre maximum de personnes bloquées atteint"
  },
  ErrCode_ERR_BATTLE_CREATE_FAILED_Desc = {
    Text = "Échec de la création du combat"
  },
  ErrCode_ERR_BATTLE_FINISH_Desc = {
    Text = "Le combat est terminé"
  },
  ErrCode_ERR_BP_BUYLEVEL_NOT_ENOUGH_Desc = {
    Text = "Les fonds nécessaires pour acheter le niveau de passe sont insuffisants"
  },
  ErrCode_ERR_BP_FAIL_Desc = {
    Text = "Échec de l'opération"
  },
  ErrCode_ERR_BP_NOT_CONFIG_PRIZE_Desc = {
    Text = "Prix des privilèges d'achat non configuré pour le pass"
  },
  ErrCode_ERR_BP_PRIVILEGELEVEL_MAX_Desc = {
    Text = "Niveau de privilège du pass déjà atteint, impossible de racheter à nouveau"
  },
  ErrCode_ERR_BP_PRIVILEGE_LEVEL_NOT_ENOUGH_Desc = {
    Text = "Niveau de privilège insuffisant, impossible de recevoir"
  },
  ErrCode_ERR_BP_REWARD_NOT_EXISTS_Desc = {
    Text = "Récompense inexistante"
  },
  ErrCode_ERR_BP_REWARD_RECEIVED_Desc = {
    Text = "Récompense reçue"
  },
  ErrCode_ERR_BUY_TICKET_NO_MONEY_Desc = {
    Text = "Liquide source de cœur d'argent insuffisant"
  },
  ErrCode_ERR_BUY_TICKET_NO_TIMES_Desc = {
    Text = "Nombre d'achats par preuve insuffisant"
  },
  ErrCode_ERR_CANT_ENCHANCE_RELIC_Desc = {
    Text = "Création ne peut pas être améliorée"
  },
  ErrCode_ERR_CARD_MAX_LEVEL_Desc = {
    Text = "Cette carte a atteint son niveau maximum, ne peut pas être renforcée"
  },
  ErrCode_ERR_CARD_NOT_UPDRADE_Desc = {
    Text = "Cette carte ne peut pas être renforcée"
  },
  ErrCode_ERR_CARD_REVIEW_CONTAINS_BLOCKED_WORD_Desc = {
    Text = "Contient des mots bloqués"
  },
  ErrCode_ERR_CARD_REVIEW_DUPLICATE_COMMENT_Desc = {
    Text = "Répéter le commentaire"
  },
  ErrCode_ERR_CARD_REVIEW_DUPLICATE_DELETE_Desc = {
    Text = "Suppression répétée"
  },
  ErrCode_ERR_CARD_REVIEW_DUPLICATE_LIKE_Desc = {
    Text = "Bien répété"
  },
  ErrCode_ERR_CARD_REVIEW_DUPLICATE_UNLIKE_Desc = {
    Text = "Annuler le like"
  },
  ErrCode_ERR_CARD_REVIEW_LENGTH_EXCEEDED_Desc = {
    Text = "Longueur dépassant la limite"
  },
  ErrCode_ERR_CARD_REVIEW_LIKE_ALREADY_DELETED_Desc = {
    Text = "Commentaire de J'aime supprimé"
  },
  ErrCode_ERR_CARD_REVIEW_TIMEOUT_Desc = {
    Text = "Temps écoulé pour les commentaires"
  },
  ErrCode_ERR_CARD_UPGRADE_NOT_NUMBER_Desc = {
    Text = "Pas de mise à niveau de la carte exclusive"
  },
  ErrCode_ERR_CHALLENGE_NOT_FIND_PLOT_Desc = {
    Text = "Ligne de scénario de défi de donjon non trouvée"
  },
  ErrCode_ERR_CHALLENGE_NOT_FIND_TASK_Desc = {
    Text = "Ligne de scénario de défi de donjon non trouvée"
  },
  ErrCode_ERR_CHALLENGE_NOT_IN_STAGEGROUP_Desc = {
    Text = "Mise à jour des données de la Plongée dans l'illusion. Veuillez réessayer plus tard."
  },
  ErrCode_ERR_CHALLENGE_TASK_FINISH_Desc = {
    Text = "Défi terminé, récompense non disponible"
  },
  ErrCode_ERR_CHALLENGE_TASK_RUNING_Desc = {
    Text = "Défi non terminé, récompense non disponible"
  },
  ErrCode_ERR_CHAPTER_PRIZE_CONDITION_Desc = {
    Text = "Récompense de chapitre non atteinte"
  },
  ErrCode_ERR_CHAPTER_PRIZE_FINISH_Desc = {
    Text = "Récompense de chapitre reçue"
  },
  ErrCode_ERR_CHOOSE_GEAR_NOT_FIND_Desc = {
    Text = "Sélection du nœud actuel introuvable"
  },
  ErrCode_ERR_CHREATE_ROLE_Desc = {
    Text = "Nom de personnage en double"
  },
  ErrCode_ERR_CLIENT_DATA_Desc = {
    Text = "Erreur de données du client"
  },
  ErrCode_ERR_CLOSE_GEAR_NOT_FIND_Desc = {
    Text = "Fermeture du nœud actuel impossible : nœud introuvable"
  },
  ErrCode_ERR_CONFIG_Desc = {
    Text = "Erreur de configuration"
  },
  ErrCode_ERR_COURSE_CREDIT_NOT_ENOUGH_Desc = {
    Text = "Impossible de recevoir la récompense"
  },
  ErrCode_ERR_COURSE_MODULE_NOT_FINISH_Desc = {
    Text = "Conditions de récompense non atteintes"
  },
  ErrCode_ERR_COURSE_NOT_BARRIES_DATA_Desc = {
    Text = "Pas de données de score de sujet pour le niveau"
  },
  ErrCode_ERR_COURSE_NOT_FIND_COPIES_Desc = {
    Text = "Pas de points de sujet pour ce donjon"
  },
  ErrCode_ERR_COURSE_NOT_FIND_MODULE_Desc = {
    Text = "Module du projet non trouvé"
  },
  ErrCode_ERR_COURSE_NOT_FIND_TASK_Desc = {
    Text = "Mission non trouvée"
  },
  ErrCode_ERR_COURSE_NOT_FIND_UNIT_Desc = {
    Text = "Données de l'unité de cours non trouvées"
  },
  ErrCode_ERR_COURSE_PRIZE_Desc = {
    Text = "Unité soumise, pas besoin de soumettre à nouveau"
  },
  ErrCode_ERR_COURSE_TASK_CONDITION_NOT_FINISH_Desc = {
    Text = "Sous-mission non terminée"
  },
  ErrCode_ERR_COURSE_TASK_FINISH_Desc = {
    Text = "Mission terminée"
  },
  ErrCode_ERR_COURSE_UNIT_NOT_FINISH_Desc = {
    Text = "Les tâches sous l'unité ne sont pas toutes terminées, impossible de soumettre"
  },
  ErrCode_ERR_CREATE_ROLE_CLOSE_Desc = {
    Text = "Inscription de nouveaux gardiens suspendue"
  },
  ErrCode_ERR_CREATE_ROLE_Desc = {
    Text = "Pas de personnage, besoin de créer"
  },
  ErrCode_ERR_CUSTOM_CMD_USE_LIMIT_Desc = {
    Text = "Nombre d'utilisations des commandes personnalisées atteint la limite"
  },
  ErrCode_ERR_ENCHANCE_RELIC_EXIST_Desc = {
    Text = "Création renforcée"
  },
  ErrCode_ERR_ENERGY_STORE_MAX_Desc = {
    Text = "Menophin suffisant, aucun complément nécessaire"
  },
  ErrCode_ERR_ENHANCE_RELIC_Desc = {
    Text = "Impossible de réaliser un rituel pour le moment"
  },
  ErrCode_ERR_EQUIP_NOT_FIND_Desc = {
    Text = "Accessoire inexistant"
  },
  ErrCode_ERR_EVENT_AREA_NOT_MATCH_Desc = {
    Text = "Erreur de zone d'événement"
  },
  ErrCode_ERR_EVENT_CHOOSE_CARD_DATA_Desc = {
    Text = "Carte de sélection d'événement inexistante"
  },
  ErrCode_ERR_EVENT_CHOOSE_CARD_NUM_MAX_Desc = {
    Text = "Nombre de cartes de sélection d'événement trop élevé"
  },
  ErrCode_ERR_EVENT_CHOOSE_RELIC_DATA_Desc = {
    Text = "Création de sélection d'événement inexistante"
  },
  ErrCode_ERR_EVENT_CHOOSE_RELIC_NUM_MAX_Desc = {
    Text = "Nombre de créations de sélection d'événement trop élevé"
  },
  ErrCode_ERR_EVENT_CONFIG_NOTYPE_Desc = {
    Text = "Erreur de type dans le tableau de configuration des événements de donjon"
  },
  ErrCode_ERR_EVENT_DATA_Desc = {
    Text = "Erreur de données d'événement"
  },
  ErrCode_ERR_EVENT_DROP_CARD_NO_REFRESH_NUM_Desc = {
    Text = "Pas de limite de carte de rafraîchissement lors des chutes de combat"
  },
  ErrCode_ERR_EVENT_DROP_RELIC_NO_REFRESH_NUM_Desc = {
    Text = "Pas de limite de raffraîchissement des reliques lors des chutes de combat"
  },
  ErrCode_ERR_EVENT_FINISH_Desc = {
    Text = "Événement de donjon terminé"
  },
  ErrCode_ERR_EVENT_NOT_FIND_Desc = {
    Text = "Événement de donjon inexistant"
  },
  ErrCode_ERR_EVENT_NOT_MONEY_ENOUGT_Desc = {
    Text = "Pas assez d'argent secret pour acheter"
  },
  ErrCode_ERR_EVENT_NOT_NODE_Desc = {
    Text = "Nœud d'événement introuvable"
  },
  ErrCode_ERR_EVENT_RANDOM_POND_Desc = {
    Text = "Pas de données dans le pool aléatoire d'événement"
  },
  ErrCode_ERR_EVENT_REST_FUNCLOCK_Desc = {
    Text = "La fonction de point de contact est verrouillée"
  },
  ErrCode_ERR_EVENT_REST_FUNC_SELECT_Desc = {
    Text = "Fonction du campement déjà sélectionnée, impossible de choisir à nouveau"
  },
  ErrCode_ERR_EVENT_REST_NOT_USENUM_Desc = {
    Text = "Fonction du campement épuisée"
  },
  ErrCode_ERR_EVENT_SHOP_NOT_REFRESH_NUM_Desc = {
    Text = "Pas de rafraîchissement disponible dans la boutique d'événements"
  },
  ErrCode_ERR_EVENT_SHOP_NOT_REMOVECARD_Desc = {
    Text = "Nombre de suppressions de cartes dans la boutique d'événements épuisé"
  },
  ErrCode_ERR_EVENT__CHOOSE_CARD_NUM_Desc = {
    Text = "Nombre de cartes de sélection d'événement insuffisant"
  },
  ErrCode_ERR_EVENT__CHOOSE_RELIC_NUM_Desc = {
    Text = "Nombre de créations de sélection d'événement insuffisant"
  },
  ErrCode_ERR_EXCLUSIVECARD_CARD_CONFIG_NOT_FOUND_Desc = {
    Text = "Carte exclusive introuvable"
  },
  ErrCode_ERR_EXCLUSIVECARD_ROLE_NOT_FOUND_Desc = {
    Text = "Aucun ID de personnage configuré pour la route de mise à niveau"
  },
  ErrCode_ERR_EXCLUSIVE_CARD_INVALID_Desc = {
    Text = "Carte exclusive non déverrouillée"
  },
  ErrCode_ERR_EXCLUSIVE_CARD_NOT_CHANGE_Desc = {
    Text = "Pas de changement de la carte exclusive, impossible de changer"
  },
  ErrCode_ERR_EXCLUSIVE_CARD_NOT_SWITCH_Desc = {
    Text = "Échec du changement de carte exclusive"
  },
  ErrCode_ERR_EXCLUSIVE_CARD_NOT_UPGRADE_SWITCH_Desc = {
    Text = "Pas de mise à niveau de la carte exclusive, impossible de changer"
  },
  ErrCode_ERR_EXCLUSIVE_CARD_UUID_NOT_FOUND_Desc = {
    Text = "UUID de la carte exclusive introuvable"
  },
  ErrCode_ERR_EXPIRED_SUPPORTLIST_Desc = {
    Text = "L'éveillé d'assistance au combat n'est plus valide. Veuillez actualiser la liste d'assistance et sélectionner à nouveau un éveillé d'assistance au combat."
  },
  ErrCode_ERR_FACTORY_COMPOSE_ITEM_LOCK_Desc = {
    Text = "Objet de synthèse non déverrouillé"
  },
  ErrCode_ERR_FACTORY_COMPOSE_NOT_CURRENCY_Desc = {
    Text = "Pas assez de monnaie pour composer un objet"
  },
  ErrCode_ERR_FACTORY_COMPOSE_NOT_ITEMS_Desc = {
    Text = "Pas assez d'objets nécessaires pour la synthèse"
  },
  ErrCode_ERR_FACTORY_EXIST_Desc = {
    Text = "Construction existante, impossible de reconstruire"
  },
  ErrCode_ERR_FACTORY_HAVE_ACTOR_Desc = {
    Text = "Position occupée par un éveillé, impossible de s'installer"
  },
  ErrCode_ERR_FACTORY_MAX_LEVEL_Desc = {
    Text = "Construction au niveau maximum"
  },
  ErrCode_ERR_FACTORY_NOT_EXIST_Desc = {
    Text = "Construction inexistante"
  },
  ErrCode_ERR_FACTORY_UPGRADE_CONDITION_Desc = {
    Text = "Conditions insuffisantes pour améliorer/construire le bâtiment"
  },
  ErrCode_ERR_FACTORY_UPGRADE_ITEMS_Desc = {
    Text = "Objets nécessaires pour améliorer/construire insuffisants"
  },
  ErrCode_ERR_GAIN_BATTLE_PRIZE_Desc = {
    Text = "Aucune récompense n'est disponible pour le nœud actuel"
  },
  ErrCode_ERR_GAMECOPY_CHALLENGETIMES_NOT_ENOUGH_Desc = {
    Text = "Pas de tentatives de défi"
  },
  ErrCode_ERR_GAMECOPY_ENERGY_NOT_ENOUGH_Desc = {
    Text = "Énergie actuelle trop basse, vous êtes en état de faiblesse"
  },
  ErrCode_ERR_GAMECOPY_MOPPING_LOCK_Desc = {
    Text = "Niveau d'exploration du donjon atteint 2, déverrouillé"
  },
  ErrCode_ERR_GAMECOPY_NOF_FINISH_Desc = {
    Text = ": Exploration instantanée après une exploration réussie"
  },
  ErrCode_ERR_GAMECOPY_NOT_Desc = {
    Text = "Erreur de donjon"
  },
  ErrCode_ERR_GAMECOPY_NOT_FIND_Desc = {
    Text = "Pas de donjon trouvé"
  },
  ErrCode_ERR_GEAR_BLOCK_Desc = {
    Text = "Nœud non déverrouillé"
  },
  ErrCode_ERR_GEAR_FINISH_Desc = {
    Text = "Nœud complété"
  },
  ErrCode_ERR_GEAR_NOT_FINISH_Desc = {
    Text = "Nœud non complété"
  },
  ErrCode_ERR_GEAR_NOT_NEIGHBORING_Desc = {
    Text = "Nœud non adjacent"
  },
  ErrCode_ERR_GEAR_SHOP_NOT_NUM_Desc = {
    Text = "Pas assez de rafraîchissements de magasin"
  },
  ErrCode_ERR_HOME_PLAYERLEVEL_LOCK_Desc = {
    Text = "Niveau du joueur insuffisant"
  },
  ErrCode_ERR_ILLEGAL_CHARACTER_Desc = {
    Text = ": La description contient des caractères illégaux, veuillez réessayer"
  },
  ErrCode_ERR_INOTHERBATTLE_Desc = {
    Text = "L'adversaire est en enquête ou dans un autre mode de jeu"
  },
  ErrCode_ERR_INVALID_INDEX_Desc = {
    Text = "Index erroné"
  },
  ErrCode_ERR_INVITE_EACH_Desc = {
    Text = "Vous êtes déjà l'invitant de l'autre partie"
  },
  ErrCode_ERR_INVITE_REPEAT_Desc = {
    Text = "Invitation existante"
  },
  ErrCode_ERR_IN_COPIES_Desc = {
    Text = "Erreur d'état du donjon, veuillez vous reconnecter"
  },
  ErrCode_ERR_IN_PVP_WATCH_Desc = {
    Text = "Vous êtes déjà en train de regarder le match."
  },
  ErrCode_ERR_ITEM_BAG_FULL_Desc = {
    Text = "Sac à dos plein"
  },
  ErrCode_ERR_ITEM_CHARGES_USEDUP_Desc = {
    Text = "Nombre maximum d'achats atteint aujourd'hui"
  },
  ErrCode_ERR_ITEM_HAS_BEEN_EQUIP_Desc = {
    Text = "Objet déjà équipé"
  },
  ErrCode_ERR_ITEM_HAS_LOCKED_Desc = {
    Text = "Objet verrouillé"
  },
  ErrCode_ERR_ITEM_HAS_UNLOCKED_Desc = {
    Text = "Objet non verrouillé"
  },
  ErrCode_ERR_ITEM_MAX_STAGE_Desc = {
    Text = "Objet au niveau maximum"
  },
  ErrCode_ERR_ITEM_NOT_ENOUGH_Desc = {
    Text = "Objets insuffisants"
  },
  ErrCode_ERR_ITEM_NOT_FIND_Desc = {
    Text = "Objet non trouvé"
  },
  ErrCode_ERR_ITEM_NOT_MATCH_Desc = {
    Text = "Objet non compatible"
  },
  ErrCode_ERR_ITEM_NOT_USE_Desc = {
    Text = "Objet inutilisable"
  },
  ErrCode_ERR_ITEM_REPEAT_Desc = {
    Text = "Objet en double"
  },
  ErrCode_ERR_ITEM_START_DROP_DATE_Desc = {
    Text = "La roue du destin ou la clé ne sont pas encore disponibles."
  },
  ErrCode_ERR_ITEM_SUB_NUM_FAULT_Desc = {
    Text = "Erreur de quantité d'objets"
  },
  ErrCode_ERR_ITEM_UNUSABLE_Desc = {
    Text = "Objet inutilisable"
  },
  ErrCode_ERR_LAST_GEAR_NOT_FIND_Desc = {
    Text = "Nœud déclenché précédent introuvable"
  },
  ErrCode_ERR_LEAVE_NOT_CONDITION_Desc = {
    Text = "Énergie insuffisante pour activer le portail, besoin de {s1} énergie"
  },
  ErrCode_ERR_LEVEL_MAX_Desc = {
    Text = "Niveau maximum atteint"
  },
  ErrCode_ERR_LOCKED_Desc = {
    Text = "Non déverrouillé"
  },
  ErrCode_ERR_LOCK_COPIESAREA_Desc = {
    Text = "Zone de donjon non débloquée"
  },
  ErrCode_ERR_LOCK_COPIESPLOTMOPPING_Desc = {
    Text = "Balayage de la ligne de scénario non débloqué"
  },
  ErrCode_ERR_LOCK_COPIES_Desc = {
    Text = "Le donjon choisi n'est pas débloqué"
  },
  ErrCode_ERR_LOCK_SROTYLINE_Desc = {
    Text = "La ligne de scénario choisie n'est pas débloquée"
  },
  ErrCode_ERR_LOGIN_SERVER_Desc = {
    Text = "Erreur de serveur"
  },
  ErrCode_ERR_MAIL_ITEM_GAIN_Desc = {
    Text = "Pièce jointe reçue"
  },
  ErrCode_ERR_MAIL_NOT_FIND_Desc = {
    Text = "Le courrier n'existe pas"
  },
  ErrCode_ERR_MATCH_FAIL_Desc = {
    Text = "Échec de la correspondance"
  },
  ErrCode_ERR_MAXSUMMONLIMIT_Desc = {
    Text = "Nombre maximum de réveils atteint !"
  },
  ErrCode_ERR_MONEYCHALLENGE_NOT_CHALLENGE_Desc = {
    Text = "Défi du donjon d'or désigné impossible"
  },
  ErrCode_ERR_MONEYCHALLENGE_NOT_CHOOSE_ROUSE_Desc = {
    Text = "Choisissez l'éveillé à déployer"
  },
  ErrCode_ERR_MONEYCHALLENGE_NOT_CONDITION_Desc = {
    Text = "Donjon d'or désigné non déverrouillé - veuillez compléter le donjon d'enquête désigné"
  },
  ErrCode_ERR_NAME_CHANGE_COOLTIME_Desc = {
    Text = "Le délai avant de pouvoir changer de nom à nouveau n'est pas encore écoulé, veuillez Attendre"
  },
  ErrCode_ERR_NAME_ILLEGAL_CHARACTER_Desc = {
    Text = "Le nom contient des caractères illégaux, veuillez réessayer"
  },
  ErrCode_ERR_NAME_NOT_LENGTH_Desc = {
    Text = "La longueur du nom est invalide, elle doit être de 2 à 4 caractères"
  },
  ErrCode_ERR_NOTE_LENGTH_LIMIT_Desc = {
    Text = "Caractères trop longs"
  },
  ErrCode_ERR_NOTE_LENGTH_SHORT_Desc = {
    Text = "Saisie trop courte"
  },
  ErrCode_ERR_NOT_ENOUGH_INTEGRAL_Desc = {
    Text = "Pas assez de points"
  },
  ErrCode_ERR_NOT_HAVE_ITEM_Desc = {
    Text = "Vous n'avez pas cet objet"
  },
  ErrCode_ERR_NOT_IN_PVP_Desc = {
    Text = "L'autre joueur a quitté le JcJ."
  },
  ErrCode_ERR_NOT_IN_PVP_WATCH_Desc = {
    Text = "Vous n'êtes plus en train de regarder le match."
  },
  ErrCode_ERR_NOT_MOVE_Desc = {Text = "Immobile"},
  ErrCode_ERR_NOT_OPEN_Desc = {
    Text = "Fonction non disponible"
  },
  ErrCode_ERR_NOT_PRIZE_CONDITION_Desc = {
    Text = "Conditions non remplies, impossible de recevoir la récompense"
  },
  ErrCode_ERR_NO_AWAKER_DETAIL_Desc = {
    Text = "Mise à jour du profil, veuillez vérifier plus tard."
  },
  ErrCode_ERR_NO_FRIEND_GAME_Desc = {
    Text = "Aucun match amical en cours"
  },
  ErrCode_ERR_NO_TRINKET_Desc = {
    Text = "Actuellement, aucun pacte inactif"
  },
  ErrCode_ERR_NPC_DATA_Desc = {
    Text = "Erreur de données NPC"
  },
  ErrCode_ERR_NPC_FINISH_Desc = {
    Text = "NPC déjà déclenché"
  },
  ErrCode_ERR_NPC_NOT_FIND_Desc = {
    Text = "NPC inexistant"
  },
  ErrCode_ERR_OFFLINE_Desc = {
    Text = "L'adversaire n'est pas en ligne"
  },
  ErrCode_ERR_PLAYERLEVEL_NOT_ENOUGH_Desc = {
    Text = "Niveau du joueur insuffisant"
  },
  ErrCode_ERR_PLOTMOP_STARLIMIT_Desc = {
    Text = "Étoiles de la ligne de scénario insuffisantes, balayage impossible"
  },
  ErrCode_ERR_PLOTSAY_NOT_END_Desc = {
    Text = "Aucun événement de dialogue narratif trouvé"
  },
  ErrCode_ERR_PLOT_BUY_TIMES_NOT_ENOUGH_Desc = {
    Text = "Nombre d'achats de défis de la ligne de scénario insuffisant"
  },
  ErrCode_ERR_PRIZE_GAIN_Desc = {
    Text = "Récompense reçue"
  },
  ErrCode_ERR_PRIZE_NOT_FIND_Desc = {
    Text = "Pas de récompense"
  },
  ErrCode_ERR_PUTENCHANT_FAIL_Desc = {
    Text = "Échec de l'incrustation de rune"
  },
  ErrCode_ERR_PVPCOLLECT_NOT_FIND_Desc = {
    Text = "Collection PVP non obtenue"
  },
  ErrCode_ERR_PVPTEAM_NEED_KEEPERSKILL_Desc = {
    Text = "Il n'y a pas assez de clés posées pour l'équipe de Traphase"
  },
  ErrCode_ERR_PVPTEAM_NEED_WEAPON_Desc = {
    Text = "Il n'y a pas assez de roues du destin alignées pour l'équipe de Traphase"
  },
  ErrCode_ERR_PVP_DRAFT_LOCK_Desc = {
    Text = "Conditions de déverrouillage du mode de sélection de roue non remplies"
  },
  ErrCode_ERR_PVP_NOT_COOLTIME_Desc = {
    Text = "Défi en cours de recharge"
  },
  ErrCode_ERR_PVP_NOT_COUNT_Desc = {
    Text = "Pas de tentatives de défi"
  },
  ErrCode_ERR_PVP_NOT_FIND_OTHER_Desc = {
    Text = "Pas d'adversaire à défier"
  },
  ErrCode_ERR_PVP_NOT_FIND_ROUSE_Desc = {
    Text = "Choisissez l'éveillé à déployer"
  },
  ErrCode_ERR_PVP_OverWinTime_Desc = {
    Text = "L'un des deux a déjà remporté deux victoires, impossible de rejouer"
  },
  ErrCode_ERR_PVP_QUIT_Desc = {
    Text = "L'adversaire a quitté"
  },
  ErrCode_ERR_PVP_ROOM_NOT_EXIST_Desc = {
    Text = "Combat de mot de passe n'existe pas ou a expiré"
  },
  ErrCode_ERR_RANK_OUT_OF_RANGE_Desc = {
    Text = "La consultation des informations de classement au-delà du rang 2000 n'est pas encore prise en charge."
  },
  ErrCode_ERR_RECHARGE_NOT_CONFIG_Desc = {
    Text = "Aucune configuration de recharge trouvée"
  },
  ErrCode_ERR_RECHARGE_NOT_FREE_Desc = {
    Text = "Recharge gratuite déjà effectuée, impossible de recharger à nouveau"
  },
  ErrCode_ERR_REFRESH_NUM_LIMIT_Desc = {
    Text = "Nombre de rafraîchissements des articles atteint la limite"
  },
  ErrCode_ERR_RELATION_Desc = {
    Text = "Pas d'abonnement mutuel avec l'autre partie"
  },
  ErrCode_ERR_RELIC_FULL_Desc = {
    Text = "Inventaire plein"
  },
  ErrCode_ERR_REQUEST_CD_Desc = {
    Text = "Trop de requêtes, veuillez réessayer plus tard"
  },
  ErrCode_ERR_ROLE_ADVANCE_NOT_ITEM_Desc = {
    Text = "Matériaux insuffisants pour l'élitisation"
  },
  ErrCode_ERR_ROLE_ADVANCE_NOT_MONEY_Desc = {
    Text = "Monnaie insuffisante pour l'amélioration du corps éveillé"
  },
  ErrCode_ERR_ROLE_DATA_Desc = {
    Text = "Erreur de données du personnage"
  },
  ErrCode_ERR_ROLE_ENERGY_FULL_Desc = {
    Text = "Le taux de descente du réveilleur est plein, impossible de continuer à s’élever"
  },
  ErrCode_ERR_ROLE_LEVEl_NOENOUGH_Desc = {
    Text = "Niveau de l'éveillé insuffisant"
  },
  ErrCode_ERR_ROLE_MAX_LEVEL_Desc = {
    Text = "L'éveillé a atteint le niveau maximum, impossible de monter de niveau"
  },
  ErrCode_ERR_ROLE_MONEY_NOT_ENOUGH_Desc = {
    Text = "Fonds insuffisants"
  },
  ErrCode_ERR_ROLE_NOT_ADVANCE_Desc = {
    Text = "Le réveilleur a atteint le niveau le plus élevé"
  },
  ErrCode_ERR_ROLE_NOT_ARRIVED_MAXLEVEL_Desc = {
    Text = "Pas au niveau maximum, impossible de progresser"
  },
  ErrCode_ERR_ROLE_NOT_FIND_Desc = {
    Text = "Pas de données d'éveillés trouvées"
  },
  ErrCode_ERR_ROLE_NOT_SKILL_Desc = {
    Text = "L'éveillé n'a pas de compétence"
  },
  ErrCode_ERR_ROLE_NOT_SLOTDATA_Desc = {
    Text = "Pas d'informations de slot"
  },
  ErrCode_ERR_ROLE_POTENCY_MAX_Desc = {
    Text = "Le potentiel de l'éveillé a atteint le niveau maximum"
  },
  ErrCode_ERR_ROLE_POTENCY_UPGRADE_NOT_ITEM_Desc = {
    Text = "Objets d'amélioration du potentiel de l'éveillé insuffisants"
  },
  ErrCode_ERR_ROLE_SKILL_LOCKED_Desc = {
    Text = "Compétence de l'éveillé non débloquée"
  },
  ErrCode_ERR_ROLE_SKILL_MAX_Desc = {
    Text = "Compétence au niveau maximum"
  },
  ErrCode_ERR_ROLE_SKILL_UPGRADE_NOT_ITEM_Desc = {
    Text = "Objets d'amélioration de compétence insuffisants"
  },
  ErrCode_ERR_ROLE_SKILL_UPGRADE_NOT_MONEY_Desc = {
    Text = "Monnaie d'amélioration de compétence insuffisante"
  },
  ErrCode_ERR_ROLE_SLOT_MAX_LEVEL_Desc = {
    Text = "Niveau maximum atteint"
  },
  ErrCode_ERR_ROLE_SLOT_UPGRADE_NOT_NUMBER_Desc = {
    Text = "Plus de tentatives de mise à niveau manuelle"
  },
  ErrCode_ERR_ROLE_STAGE_Desc = {
    Text = "Avancé, pas de nouvelle avancée possible"
  },
  ErrCode_ERR_ROLE_UPLEVEL_NOT_ITEM_Desc = {
    Text = "Objets insuffisants pour l'amélioration du corps éveillé"
  },
  ErrCode_ERR_ROLE_UPLEVEL_NOT_MONEY_Desc = {
    Text = "Monnaie insuffisante pour l'amélioration du corps éveillé"
  },
  ErrCode_ERR_SCHOOL_NOT_MATCH_Desc = {
    Text = "Domaine ne remplit pas les conditions"
  },
  ErrCode_ERR_SCHOOL_TOWN_AWAKER_REQUIREMENT_Desc = {
    Text = "Les éveils de la tour de domaine ne remplissent pas les conditions"
  },
  ErrCode_ERR_SCHOOL_TOWN_BATCH_MATCH_Desc = {
    Text = "Le niveau entré n'est pas parmi les niveaux actuellement ouverts"
  },
  ErrCode_ERR_SCHOOL_TOWN_SAME_AWAKER_Desc = {
    Text = "Même éveil non autorisé dans la tour de domaine"
  },
  ErrCode_ERR_SENIORMONEY_NOT_ENOUGH_Desc = {
    Text = "Noyau d'argent insuffisant"
  },
  ErrCode_ERR_SERVER_CLOSED_Desc = {
    Text = "Maintenance du campus en cours, veuillez patienter"
  },
  ErrCode_ERR_SERVER_NOT_START_Desc = {
    Text = "Service non démarré"
  },
  ErrCode_ERR_SHOP_BUY_Desc = {
    Text = "Article acheté"
  },
  ErrCode_ERR_SHOP_CUSTOM_CMD_Desc = {
    Text = "Impossible de capter une résonance pour le moment"
  },
  ErrCode_ERR_SHOP_GOODS_EXPIRE_Desc = {
    Text = "Article expiré, non échangeable"
  },
  ErrCode_ERR_SHOP_GOODS_NOT_ENGHOU_Desc = {
    Text = "L'article vendu est en rupture de stock"
  },
  ErrCode_ERR_SHOP_NOT_DATA_Desc = {
    Text = "Pas de données de magasin"
  },
  ErrCode_ERR_SHOP_NOT_Desc = {
    Text = "Pas de type de magasin"
  },
  ErrCode_ERR_SHOP_NOT_GOODS_Desc = {
    Text = "Pas de produit à vendre"
  },
  ErrCode_ERR_SHOP_NOT_GOODS_SELL_Desc = {
    Text = "Cet article n'est pas en vente dans le magasin"
  },
  ErrCode_ERR_SHOP_NOT_REFRESH_NUM_Desc = {
    Text = "Pas de tentatives de rafraîchissement"
  },
  ErrCode_ERR_SHOP_NOT_SELL_Desc = {
    Text = "Cet article n'est pas disponible dans le magasin"
  },
  ErrCode_ERR_SHOP_REFRESH_Desc = {
    Text = "Il ne s'agit actuellement pas d'un nœud de magasin, le rafraîchissement est impossible"
  },
  ErrCode_ERR_SOCIAL_NO_ROLE_Desc = {
    Text = "Ce joueur n'existe pas"
  },
  ErrCode_ERR_STAGE_GROUP_BAN_BY_TASK_Desc = {
    Text = "Tous les clones de « Vision primitive » ont été tués"
  },
  ErrCode_ERR_STAGE_GROUP_TYPE_BAN_BY_DAILY_WIN_COUNT_Desc = {
    Text = "Nombre de tentatives quotidiennes pour ce type de niveau atteint la limite"
  },
  ErrCode_ERR_SUMMON_CLICKTOOFAST_Desc = {
    Text = "Cliquez trop fréquemment, veuillez réessayer plus tard"
  },
  ErrCode_ERR_SUMMON_NOT_OPEN_Desc = {
    Text = "Fonction d'éveil non activée"
  },
  ErrCode_ERR_TALENT_ACTIVE_CONDITION_Desc = {
    Text = "Conditions d'activation insuffisantes"
  },
  ErrCode_ERR_TALENT_ACTIVE_Desc = {
    Text = "Résonance activée, pas besoin de réactiver"
  },
  ErrCode_ERR_TALENT_INIT_STATE_NOT_RESET_Desc = {
    Text = "L'état initial de résonance ne peut pas être réinitialisé"
  },
  ErrCode_ERR_TALENT_ITEM_NOT_ENOUGH_Desc = {
    Text = "Matériaux de résonance insuffisants"
  },
  ErrCode_ERR_TALENT_MAX_LEVEL_Desc = {
    Text = "Points de résonance au niveau maximum"
  },
  ErrCode_ERR_TALENT_NOT_COPIES_Desc = {
    Text = "Résonance non trouvée dans le donjon"
  },
  ErrCode_ERR_TALENT_NOT_FIND_Desc = {
    Text = "Pas de données de résonance trouvées"
  },
  ErrCode_ERR_TALENT_NOT_FIND_LEVEL_Desc = {
    Text = "Aucune donnée de niveau de résonance trouvée"
  },
  ErrCode_ERR_TALENT_NOT_RESET_NUM_Desc = {
    Text = "Pas de réinitialisations"
  },
  ErrCode_ERR_TALENT_UNLOCK_Desc = {
    Text = "L'effet de production de l'éveillé est débloqué, pas besoin de le débloquer à nouveau"
  },
  ErrCode_ERR_TASKMODULE_PRIZE_NOT_GAIN_Desc = {
    Text = "Récompense reçue"
  },
  ErrCode_ERR_TASK_APPOINT_TASK_FINISH_Desc = {
    Text = "Mission déléguée terminée, non révocable"
  },
  ErrCode_ERR_TASK_DELEGATE_NOT_COND_Desc = {
    Text = "Conditions de mission déléguée insuffisantes"
  },
  ErrCode_ERR_TASK_FINISH_Desc = {
    Text = "Mission terminée"
  },
  ErrCode_ERR_TASK_NOT_FIND_Desc = {
    Text = "Mission non trouvée"
  },
  ErrCode_ERR_TASK_NOT_GAINPRIZE_Desc = {
    Text = "Mission non terminée, récompense non disponible"
  },
  ErrCode_ERR_TEAM_NAME_ILLEGLE_Desc = {
    Text = "Nom de l'équipe ne peut contenir que des caractères chinois ou anglais"
  },
  ErrCode_ERR_TEAM_NAME_TOO_LONG_Desc = {
    Text = "Nom de l'équipe ne peut dépasser 8 caractères"
  },
  ErrCode_ERR_TEAM_NEED_4_AWAKER_Desc = {
    Text = "Il faut quatre membres éveillés pour entrer dans le niveau"
  },
  ErrCode_ERR_TEAM_NO_TEAM_Desc = {
    Text = "Configuration d'équipe introuvable"
  },
  ErrCode_ERR_TEAM_NO_WEAPON_SLOT_Desc = {
    Text = "Aucun Mandala n'est équipé pour les membres éveillés de l'équipe"
  },
  ErrCode_ERR_TEAM_SCHOOLMIX_Desc = {
    Text = "Il y a un conflit de royaume avec l'Éveilleur dans l'équipe, veuillez procéder à des ajustements"
  },
  ErrCode_ERR_TEAM_WEAPON_NOT_EXISTS_Desc = {
    Text = "Roulette du destin inexistante"
  },
  ErrCode_ERR_TICKET_NOT_ENOUGH_Desc = {
    Text = "Preuve insuffisante"
  },
  ErrCode_ERR_TOKEN_Desc = {
    Text = "Erreur de Token"
  },
  ErrCode_ERR_TRIGGER_NOT_FIND_Desc = {
    Text = "Nœud déclenché actuel introuvable"
  },
  ErrCode_ERR_TRINKET_NOT_TRAINING_Desc = {
    Text = "Accessoire non transcrit, impossible de remplacer les attributs"
  },
  ErrCode_ERR_UNATTEN_FIRST_Desc = {
    Text = "Annule d'abord le suivi avant de bloquer"
  },
  ErrCode_ERR_UNIT_USED_ONCE_Desc = {
    Text = "Le corps éveillé, la roue du destin ou le sceau a déjà été utilisé aujourd'hui dans ce mode de jeu."
  },
  ErrCode_ERR_UNLOCK_SUB_PLOT_AVAILABLE_Desc = {
    Text = "Échec du déverrouillage de la quête secondaire : quête disponible"
  },
  ErrCode_ERR_UNLOCK_SUB_PLOT_NOT_OPEN_Desc = {
    Text = "Échec du déverrouillage de la quête secondaire : quête non activée"
  },
  ErrCode_ERR_UNLOCK_SUB_PLOT_NO_UNLOCKITEM_Desc = {
    Text = "Échec du déverrouillage de la quête secondaire : pas besoin d'objet de déverrouillage"
  },
  ErrCode_ERR_UNLOCK_SUB_PLOT_UNLOCKED_Desc = {
    Text = "Échec du déverrouillage de la quête secondaire : quête déjà déverrouillée"
  },
  ErrCode_ERR_VERSION_TOO_OLD_Desc = {
    Text = "Version incompatible, veuillez mettre à jour le client ; si déjà fait, attendez la fin de la maintenance"
  },
  ErrCode_ERR_WATCH_FULL_Desc = {
    Text = "Il n'y a plus de place pour des spectateurs dans la partie de l'autre joueur."
  },
  ErrCode_ERR_WATCH_HIDE_Desc = {
    Text = "L'autre joueur a désactivé le mode spectateur."
  },
  ErrCode_ERR_WATCH_KICKED_Desc = {
    Text = "Vous avez été retiré de la liste des spectateurs de ce match et ne pouvez pas le rejoindre à nouveau."
  },
  ErrCode_FAILED_Desc = {Text = "Échec"},
  ErrCode_IS_CREATE_ROLE_Desc = {
    Text = "Personnage existant, pas besoin de recréer"
  },
  ErrCode_SUCCESS_Desc = {
    Text = "Opération réussie"
  }
})
return Text_ErrCode
