public static class NetDef
{
	public static string RPC_GET_DIC_CONNECTORS = "version.logic_version.on_getDicConnectors";

	public static string RPC_REQUEST_CLIENT_RESPONSE = "connector.logic_responseServer.on_response";

	public const string RPC_LOG_EVENT = "logic_logout.on_netease_log_event";

	public const string RPC_LOG_PLAYER_ACTION = "main.logic_player_information.record_player_action";

	public const string RPC_3RD_LOGON = "logon.logic_3rd_account.on_logon";

	public const string RPC_LOGON = "logon.logic_logon.on_logon";

	public const string RPC_CREATE_ROLE = "main.logic_player.on_create";

	public const string RPC_ENTER_GAME = "main.logic_player.on_enter";

	public const string RPC_GET_PREAREA = "logon.logic_3rd_account.on_get_prepareArea";

	public const string RPC_TAPTAP_OAUTH = "logon.logic_taptap_oauth.tapTapOauthLogin";

	public const string RPC_BILIBILI_OAUTH = "logon.logic_bilibili_auth.sessionVerify";

	public const string RPC_BILIBILI_PAY_SIGN = "logon.pay_Bilibili.get_order_sign";

	public const string RPC_HAVE_REVIEWED = "main.logic_player.on_reviewed";

	public const string RPC_GET_WEEKLY_SHARE_REWARDS = "main.logic_player.on_get_weekly_share_rewards";

	public const string RPC_PLAYER_HEART_BEAT = "main.logic_player.on_recvPlayerHeart";

	public const string RPC_COLLECT_DATA = "main.logic_player.on_recvCollectData";

	public const string RPC_PLAYERINFO_GET_RANDNAME = "main.logic_player_information.on_randomName";

	public const string RPC_PLAYERINFO_ENTER = "main.logic_player_information.on_enter";

	public const string RPC_PLAYERINFO_UPDATE_INFO = "main.logic_player_information.on_updatePlayerInfo";

	public const string RPC_PLAYERINFO_CHANGE_NICKNAME_INFO = "main.logic_player_information.on_changeNickname";

	public const string RPC_PLAYERINFO_IS_SENSTIVITE = "main.logic_player_information.on_isSensitive";

	public const string RPC_SUPPERPLAYER = "main.logic_cheater.supperPlayer";

	public const string RPC_CARD_POTENTIAL_UP = "main.logic_card.on_payPoten";

	public const string RPC_CARD_LEVEL_UP = "main.logic_card.on_cardLevelUp";

	public const string RPC_CARD_MODEL_GEARS_UP = "main.logic_card.on_cardModelGearsUp";

	public const string RPC_CARD_ELITE_UP = "main.logic_card.on_cardEliteUp";

	public const string RPC_CARD_ACTIVE_SKILL_UP = "main.logic_card.on_cardActiveSkillUp";

	public const string RPC_CARD_SKILL_CHANGE = "main.logic_card.on_cardSkillChange";

	public const string RPC_CARD_TEST_SKILL_CHANGE = "main.logic_card.on_testSkillChange";

	public const string RPC_CARD_SKIN_CHANGE = "main.logic_card.on_cardSkinChange";

	public const string RPC_CARD_FIT_ADD_POINTS = "main.logic_card.on_cardFitAddPoints";

	public const string RPC_CARD_NEW_GET = "main.logic_card.on_updateNewGetCard";

	public const string RPC_CARD_UNLOCK_APPEND_SKILL = "main.logic_card.on_unlockAppendSkill";

	public const string RPC_ENTER_CARD_FILE = "main.logic_card.on_enterCardFile";

	public const string RPC_SET_SKIN_ACTIVE = "main.logic_card.on_setSkinActive";

	public const string RPC_CARD_ADD_SKIN = "main.logic_cheater.on_addCardSkin";

	public const string RPC_GET_CARD_REDPOINT = "main.logic_card.on_getCardRedPoint";

	public const string RPC_GET_ALL_REDPOINT = "main.logic_card.on_getAllRedPoint";

	public const string RPC_GET_CHANGE_POSITION_SCALE = "main.logic_card.on_changePositionScale";

	public const string RPC_GET_RESET_CUSTOM_PAINTING = "main.logic_card.on_resetCustomPainting";

	public const string RPC_REFRESH_CARD_KIT = "main.logic_card.on_refreshCardKit";

	public const string RPC_MAIN_SCENE_ENTER = "main.logic_main_scene.on_enterMainScene";

	public const string RPC_MAIN_SCENE_GET_POWER = "main.logic_main_scene.on_getPowerInMain";

	public const string RPC_MAIN_SCENE_CHANGE_PAINTING_CARD = "main.logic_main_scene.on_changePaintingCard";

	public const string RPC_CARD_BOARD_CHANGE = "main.logic_main_scene.on_cardBoardChange";

	public const string RPC_RES_ADD = "main.logic_cheater.on_addRes";

	public const string RPC_RES_SUB = "main.logic_res.on_subRes";

	public const string RPC_RES_GET = "main.logic_cheater.on_get_res";

	public const string RPC_RES_AWZ_TO_DYQ = "main.logic_res.on_awz_dyq";

	public const string RPC_CHECK_CHAPTER = "main.logic_res.on_check_unlockChapter";

	public const string RPC_GET_RESINFO = "main.logic_res.on_get_resInfo";

	public const string RPC_GET_STRENGTH_TIPS = "main.logic_res.on_get_strength";

	public const string RPC_GET_KITRESINFO = "main.logic_res.on_get_kitResInfo";

	public const string RPC_GET_ON_FULL_DEGREE_GET_CARD = "main.logic_res.on_full_degree_get_Card";

	public const string RPC_CRAFT_RES = "main.logic_res.on_craftResource";

	public const string RPC_CHECK_RES_DATA_EXIST = "main.logic_res.on_checkResDataExist";

	public const string RPC_GET_CHAPTERS_BY_TYPE = "main.logic_chapter.on_getChaptersByType";

	public const string RPC_BATTLE_MAP = "main.logic_chapter.on_battle_Map";

	public const string RPC_GET_MAPS_BY_TYPE_CHAPTER = "main.logic_chapter.on_getMapsByTypeChapter";

	public const string RPC_GET_TRAIN_BY_TYPE = "main.logic_chapter.on_get_traincourse";

	public const string RPC_GET_TRAINTYPE = "main.logic_chapter.on_get_traintype";

	public const string RPC_GET_GET_RESOURSE_OPEN = "main.logic_chapter.on_get_resourse_open";

	public const string RPC_GET_CHECK_RESOURSE_OPEN = "main.logic_chapter.on_check_resourse_open";

	public const string RPC_GET_CHECK_BOSS_OPEN = "main.logic_chapter.on_check_boss_open";

	public const string RPC_GET_MAPDATA = "main.logic_chapter.on_get_mapData";

	public const string RPC_SEND_NETEASELOG_CHAPTER_BATTLE = "main.logic_chapter.on_send_neteaseLog_chapter_battle";

	public const string RPC_SEND_UPDATE_GUIDE_PROGRESS = "main.logic_chapter.on_update_guide_progress";

	public const string RPC_STAR_AWARDS = "main.logic_chapter.on_getStarAward";

	public const string RPC_ALL_STAR_AWARDS = "main.logic_chapter.on_getAllStarAward";

	public const string RPC_RAID_CHAPTER = "main.logic_chapter.on_getRaidChapters";

	public const string RPC_RAID_PROGRESS = "main.logic_chapter.on_getRaidProgressInfo";

	public const string RPC_GETBOSS_SELECT_SCENE_INFO = "main.logic_chapter.on_getBossSelectSceneInfo";

	public const string RPC_GET_ONE_BOSS_MAPS_INFO = "main.logic_chapter.on_getOneBossMapsInfo";

	public const string RPC_GET_ON_GET_BOSS_WEEK_AWARD = "main.logic_chapter.on_getBossWeekAward";

	public const string RPC_GET_ON_GET_BOSS_WEEK_ALL_AWARD = "main.logic_chapter.on_getBossWeekAllAward";

	public const string RPC_GET_ON_GET_BOSS_ONE_MAP_AWARD = "main.logic_chapter.on_getBossOneMapAward";

	public const string RPC_GET_ON_GET_BOSS_ONE_MAP_ALL_AWARD = "main.logic_chapter.on_getBossOneMapAllAward";

	public const string RPC_GET_ONE_RESHA_BOSS_MAPS_INFO = "main.logic_chapter.on_getReshaBossMapsInfo";

	public const string RPC_GET_RANK_LIST = "main.logic_chapter.on_getRankList";

	public const string RPC_GET_TRUNKEXTEND = "main.logic_chapter.on_getMapsTrunkExtend";

	public const string RPC_SAVE_STORY = "main.logic_chapter.on_saveStory";

	public const string RPC_GET_STORY = "main.logic_chapter.on_getStory";

	public const string RPC_GET_EXTEND_SCENE_INFO = "main.logic_chapter.on_getExtendSceneInfo";

	public const string RPC_CARD_GROUP_SAVE_GROUP = "main.logic_card_group.on_saveGroup";

	public const string RPC_CARD_GROUP_UPDATE_GROUP = "main.logic_card_group.on_updateCardGroup";

	public const string RPC_CARD_GROUP_GET_SUPPORT_CARDS = "main.logic_support_card.select_support_card";

	public const string RPC_CARD_GROUP_GET_ONE_SUPPORT_CARD_INFO = "main.logic_support_card.get_one_support_card_info";

	public const string RPC_CARD_GROUP_SET_SUPPORT_CARD = "main.logic_support_card.set_map_support_card";

	public const string RPC_CARD_GROUP_GET_SUPPORT_CARD = "main.logic_support_card.get_map_support_card";

	public const string RPC_CARD_GROUP_CLEAR_SUPPORT_CARD = "main.logic_support_card.clear_map_support_card";

	public const string RPC_MISSION_UPDATE_PROGRESS_BATTLEEND = "main.logic_mission.on_battleComplete";

	public const string RPC_MISSION_GET_PLAYER_MISSION_INFO = "main.logic_mission.on_getPlayerMissionInfo";

	public const string RPC_MISSION_GET_AWARD = "main.logic_mission.on_getAward";

	public const string RPC_ACT_MISSION_GET_AWARD = "main.logic_activity.on_getActMissionAward";

	public const string RPC_MISSION_GET_ALL_NORMAL_AWARD = "main.logic_mission.on_getNormalAllAward";

	public const string RPC_MISSION_GET_ALL_TRUNK_DAILY_WEEKLY_AWARD = "main.logic_mission.on_getTrunkDailyWeeklyAllAward";

	public const string RPC_MISSION_GET_ALL_ADV_MONTHLY_CARD_AWARDS = "main.logic_mission.on_getAllAdvMonthlyCardAwards";

	public const string RPC_MISSION_GET_FREE_POWER_AWARD = "main.logic_mission.on_getFreePowerAward";

	public const string RPC_MISSION_GET_GUIDE_STAGE_AWARD = "main.logic_mission.on_getGuideStageAward";

	public const string RPC_MISSION_GET_ALL_GUIDE_AWARD = "main.logic_mission.on_getGuideAllAward";

	public const string RPC_MISSION_DELETE_TYPE_MISSION = "main.logic_mission.on_deleteTypeMission";

	public const string RPC_SHOW_PLAYER_TRAIN_MISSION_INFO = "main.logic_guide.on_getPlayerTrainMissionInfo";

	public const string RPC_GET_PLAYER_TRAIN_AWARDS = "main.logic_guide.on_get_new_trainer_awards";

	public const string RPC_GET_ALL_PLAYER_TRAIN_AWARDS = "main.logic_guide.on_get_all_new_trainer_awards";

	public const string RPC_GET_EXTRA_CHAPTER_MISSION_INFO = "main.logic_mission.on_getExtraChapterMissionInfo";

	public const string RPC_GET_EXTRA_CHAPTER_ALL_AWARD = "main.logic_mission.on_getExtraChapterAllAward";

	public const string RPC_ENTER_STRENGTHPANEL = "main.logic_mission.on_enterStrengthPanel";

	public const string RPC_CHEAT_FINISHGUIDEMISSION = "main.logic_cheater.on_finishGuideMission";

	public const string RPC_CHEAT_COMPLETEADVMONCARDALLMISSION = "main.logic_cheater.completeAdvMonCardAllMission";

	public const string RPC_GET_ACTIVITY_CHAPTER_ALL_AWARD = "main.logic_activity.on_getActivityChapterAllAward";

	public const string RPC_GET_ACTIVITY_CHAPTER_MISSION_INFO = "main.logic_activity.on_getActivityChapterMissionInfo";

	public const string RPC_GET_ACTIVITY_ENTERACTIVITYPANNEL = "main.logic_activity.on_enterActivityPannel";

	public const string RPC_GET_ACTIVITY_OPEN = "main.logic_activity.on_get_activity_open";

	public const string RPC_GET_GUIDE_SIGN_IN = "main.logic_activity.on_guide_sign_in";

	public const string RPC_GET_GUIDE_MISSION = "main.logic_activity.on_guide_mission";

	public const string RPC_CANCEL_ACTIVITY_POINT = "main.logic_activity.on_cancelActivityRedPoint";

	public const string RPC_GET_RHINETIGER_SIGN_IN = "main.logic_activity.on_guide_rhinetiger_sign_in";

	public const string RPC_ACTIVITY_SIGN_IN = "main.logic_activity.on_activity_sign_in";

	public const string RPC_GET_ACTIVITY_SIGN_IN = "main.logic_activity.on_activity_sign_in_get_awards";

	public const string RPC_GET_ONE_DAY_SIGN_IN = "main.logic_activity.on_one_day_sign_in";

	public const string RPC_GET_ONE_DAY_GET_AWARD = "main.logic_activity.on_one_day_sign_in_get_awards";

	public static string RPC_GET_ONE_DAY_SUMMER_REDPOINT = "main.logic_activity.on_get_summerActivity_redPoint";

	public const string RPC_SIX_TO_ONE = "main.logic_activity.on_six_choose_one_card";

	public const string RPC_GET_XIN_CHUN_ACTIVITY_SCENE_INFO = "main.logic_chapter.on_getXinChunActivitySceneInfo";

	public const string RPC_GET_ACTIVITY_UNLOCK_INFO = "main.logic_chapter.on_getActivityUnLockTypeInfo";

	public const string RPC_GET_ADVANCED_MONTHLY_CARD_INFO = "main.logic_activity.on_getAdvancedMonthlyCardInfo";

	public const string RPC_GET_SPEC_LV_ADV_MONTH_CARD_AWARD = "main.logic_activity.on_getSpecLvAdvMonthCardAward";

	public const string RPC_GET_ALL_ADV_MONTH_CARD_LV_AWARDS = "main.logic_activity.on_getAllAdvMonthCardLvAwards";

	public const string RPC_GET_ADVANCED_MONTHLY_CARD_INFO_GET_ALL_AWARD = "main.logic_activity.on_getAdvancedMonthlyCardInfoAndGetAllAward";

	public const string RPC_GET_ADV_MONTH_CARD_MISSION_INFO = "main.logic_activity.on_getAdvMonthCardMissionInfo";

	public const string RPC_GET_EMPIRICAL_VALUE = "main.logic_activity.on_getEmpiricalValue";

	public const string RPC_GUIDE_SIGN_IN = "main.logic_activity.on_guide_get_awards";

	public const string RPC_GUIDE_RHINETIGER_SIGN_IN = "main.logic_activity.on_guide_rhinetiger_get_awards";

	public const string RPC_DRAW_ONE_CARD_FROM_POOL = "main.logic_draw_card.on_getOneCard";

	public const string RPC_DRAW_TEN_CARD_FROM_POOL = "main.logic_draw_card.on_get10Card";

	public const string RPC_DRAW_TEN_CARD_FROM_POOL_COST = "main.logic_draw_card.on_costGet10Card";

	public const string RPC_DRAW_FROM_NEW_PLAYER_POOL = "main.logic_draw_card.on_get10CardFromNewPlayerPool";

	public const string RPC_DRAW_ONE_CARD_BY_LMB = "main.logic_draw_card.on_lmb_getOneCard";

	public const string RPC_DRAW_TEN_CARD_BY_LMB = "main.logic_draw_card.on_lmb_getTenCard";

	public const string RPC_DRAW_PROPDES_CARD = "main.logic_draw_card.on_propDesCard";

	public const string PRC_DRAW_INIT_COMMONCARDTIMES = "main.logic_draw_card.init_common_cardTimes";

	public const string PRC_DRAW_RESET_CARDTIMES = "main.logic_cheater.reset_cardTimes";

	public const string PRC_DRAW_CARD_RECORD = "main.logic_draw_card.get_draw_card_record";

	public const string PRC_DRAW_CONFIRMCARD = "main.logic_draw_card.on_confirmCard";

	public const string PRC_CONFIRM_TARGET_CARD = "main.logic_draw_card.on_confirmTargetCard";

	public const string RPC_DAILY_SIGN_IN = "main.logic_daily_sign_in.on_sign_in";

	public const string RPC_ENTER_DAILY_SIGN_IN = "main.logic_daily_sign_in.on_enter_sign_in";

	public const string RPC_BIND_AREA_SERVER = "logon.logic_selectArea.on_bindAreaServer";

	public const string RPC_GET_GET_ALL_AREA_INFO = "logon.logic_selectArea.on_getAllAreaSerInfos";

	public const string RPC_GET_AREA_INFO = "logon.logic_ServerLine.on_getAreaInfo";

	public const string RPC_MAIL_LIST = "main.logic_mail.on_getMailList";

	public const string RPC_MAIL_INFO = "main.logic_mail.on_getMailContent";

	public const string RPC_MAIL_OPERATE = "main.logic_mail.on_operateMail";

	public const string RPC_MAIL_GET_ALL = "main.logic_mail.on_getAllMailAward";

	public const string RPC_MAIL_DELETE_ALL = "main.logic_mail.on_deleteAllReadedMail";

	public const string RPC_NOTICE_LIST = "logon.logic_notice_netease.on_getList";

	public const string RPC_NOTICE_CONTENT = "logon.logic_notice_netease.on_getContent";

	public const string RPC_SIMULATE_RECHARGE = "logon.pay_simulate.callback";

	public const string RPC_SHOP_RECHARGE = "main.logic_shop.on_buyBefore";

	public const string RPC_SHOP_BUYGOODS = "main.logic_shop.on_buyGoods";

	public const string RPC_SHOP_REFLUSHGOODS = "main.logic_shop.on_reflushGoodsType";

	public const string RPC_SHOP_REFLUSHMATERIALS = "main.logic_shop.on_reflushMaterialInfo";

	public const string RPC_SHOP_REQ_BADGE_EXCHANGE_INFO = "main.logic_shop.on_reqBadgeExchangeInfo";

	public const string RPC_SHOP_BADGEEXCHANGE = "main.logic_shop.on_badgeExchange";

	public const string RPC_SHOP_REQ_EXTRA_CHAPTER_SHOP_INFO = "main.logic_shop.on_req_extra_chapter_shop_info";

	public const string RPC_SHOP_REQ_RHINE_TIGER_SHOP_INFO = "main.logic_shop.on_req_rhine_tiger_shop_info";

	public const string RPC_SHOP_REQ_LAST_STAR_SHOP_INFO = "main.logic_shop.on_req_last_star_shop_info";

	public const string RPC_SHOP_REQ_FIRST_STAR_SHOP_INFO = "main.logic_shop.on_req_first_star_shop_info";

	public const string RPC_SHOP_REQ_RESHA_KITCHEN_INFO = "main.logic_shop.on_req_resha_kitchen_info";

	public const string RPC_SHOP_CardDay = "main.logic_shop.GetMonthCardDay";

	public const string RPC_SHOP_SKINSHOP_INFO = "main.logic_shop.on_reqSkinShopInfo";

	public const string RPC_SHOP_GIFTBAG_INFO = "main.logic_shop.on_req_giftbag_info";

	public const string RPC_SHOP_DESIGN_GOOD_INFO = "main.logic_shop.on_getDesignatedGoodsInfo";

	public const string RPC_SHOP_ANTIMATTER_INFO = "main.logic_shop.on_getRechargeGoodsInfo";

	public const string RPC_REFRESH_SHOP = "main.logic_cheater.on_addRefreshCount";

	public const string RPC_SHOP_KIT_EXCHANGE_INFO = "main.logic_shop.on_reqKitExchangeInfo";

	public const string RPC_SHOP_KIT_EXCHANGE = "main.logic_shop.on_kitExchange";

	public const string RPC_SAVE_UNIT_POS = "main.logic_chapter.on_battle_start";

	public const string RPC_SETTLE_MAP = "main.logic_chapter.on_settle_Map";

	public const string RPC_BATTLE_QUIT = "main.logic_chapter.on_battle_quit";

	public const string RPC_MOP_UP_MAP = "main.logic_chapter.on_mopUp_Map";

	public const string RPC_PREPARE_MOP_UP = "main.logic_chapter.on_prepare_mopUp";

	public const string RPC_SETTLE_MOP_UP = "main.logic_chapter.on_settle_mopUp";

	public const string RPC_UPDATE_DRAWCARD_GUIDE_STEP = "main.logic_guide.on_update_draw_card_guide_step";

	public const string RPC_FINISH_FIRST_MAP_GUIDE = "main.logic_guide.on_finish_first_map_guide";

	public const string RPC_FINISH_DANGEROUS_MAP_GUIDE = "main.logic_guide.on_finish_dangerous_map_guide";

	public const string RPC_FINISH_SHOP_GUIDE = "main.logic_guide.on_finish_shop_guide";

	public const string RPC_FINISH_GOSSIP1_GUIDE = "main.logic_guide.on_finish_gossip1_guide";

	public const string RPC_FINISH_GUIDE_STEP = "main.logic_cheater.on_finishGuideStep";

	public const string RPC_NETEASE_SERVICE = "main.logic_netease.gmGetToken";

	public const string RPC_NETEASE_CDK = "main.logic_gift_code.getGiftCodeAwards";

	public const string RPC_ENTER_PLAYER_FRIENDS_FRIENDSINFO = "main.logic_player_friends.on_get_player_friends_friendsInfo";

	public const string RPC_ENTER_PLAYER_FRIENDS_RECOMMENDFRIENDS = "main.logic_player_friends.on_get_player_friends_recommendFriends";

	public const string RPC_ENTER_PLAYER_FRIENDS_APPLY_INFO = "main.logic_player_friends.on_get_player_friends_apply_info";

	public const string RPC_ENTER_PLAYER_FRIENDS_BLACKLIST = "main.logic_player_friends.on_get_player_blackList";

	public const string RPC_REFRESH_RECOMMEND_FRIENDS = "main.logic_player_friends.on_get_recommend_friends";

	public const string RPC_SEARCH_FRIENDS_BY_ID = "main.logic_player_friends.on_search_friends_by_id";

	public const string RPC_ACCEPT_FRIENDS_BY_ID = "main.logic_player_friends.on_accept_friend";

	public const string RPC_REFUSE_FRIENDS_BY_ID = "main.logic_player_friends.on_refuse_friend";

	public const string RPC_SEND_FRIENDS_APPLY = "main.logic_player_friends.on_send_friend_apply";

	public const string RPC_CANCEL_FRIENDS_APPLY = "main.logic_player_friends.on_cancel_friend_apply";

	public const string RPC_GET_FRIENDS_DETAIL = "main.logic_player_friends.on_get_friend_detail";

	public const string RPC_DEL_FRIENDS = "main.logic_player_friends.on_delete_friend";

	public const string RPC_BLOCK_FRIENDS = "main.logic_player_friends.on_block_friend";

	public const string RPC_REMOVE_BLOCK = "main.logic_player_friends.on_remove_block";

	public const string RPC_GET_REPORT_INFORMATION = "main.logic_player_information.get_report_information";

	public const string RPC_REPORT_PLAYER = "main.logic_player_information.reportPlayer";

	public const string RPC_GET_ALL_ROUTES = "main.logic_ship.on_getAllRouteInfos";

	public const string RPC_REFRESH_VOYAGE_PLAN = "main.logic_ship.on_refreshVoyagePlan";

	public const string RPC_STOP_VOYAGE_PLAN = "main.logic_ship.on_stopVoyagePlan";

	public const string RPC_GET_REWARD = "main.logic_ship.on_getVoyagePlanReward";

	public const string RPC_CANCEL_CARD = "main.logic_ship.on_cancelVoyagePlanCards";

	public const string RPC_GET_ALL_ACHIEVEMENT = "main.logic_achievement.on_getPlayerAchievementInfo";

	public const string RPC_GET_ACHIEVEMENT_AWARD = "main.logic_achievement.on_getAchievementAward";

	public const string RPC_GET_ALL_ACHIEVEMENT_AWARD = "main.logic_achievement.on_getAllAchievementAward";

	public const string RPC_GET_INFRASTRUCTURE_INFO = "main.logic_new_infrastructure.on_getPlayerInfrastructureInfo";

	public const string RPC_CHANGE_DUTYCARD = "main.logic_new_infrastructure.on_change_dutyCard";

	public const string RPC_UPGRADE_PLATFORM = "main.logic_new_infrastructure.on_upgrade_platform";

	public const string RPC_START_CHILD_WORK = "main.logic_new_infrastructure.on_start_child_work";

	public const string RPC_FINISH_CHILD_WORK = "main.logic_new_infrastructure.on_finish_child_work";

	public const string RPC_STOP_CHILD_WORK = "main.logic_new_infrastructure.on_stop_child_work";

	public const string RPC_GET_DORMITORY_CARD_QHD = "main.logic_new_infrastructure.on_dormitory_get_card_qhd";

	public const string RPC_GET_ALL_REWARD = "main.logic_new_infrastructure.on_get_all_reward";

	public const string RPC_SAVE_POS = "main.logic_infrastructure.on_savePlatformPos";

	public const string RPC_GET_OIL = "main.logic_infrastructure.on_getOil";

	public const string RPC_UPDATE_PLATFORM = "main.logic_infrastructure.on_updatePlatform";

	public const string RPC_REMOVE_PLATFORM = "main.logic_infrastructure.on_subPlatform";

	public const string RPC_ADD_PLATFORM = "main.logic_infrastructure.on_addPlatform";

	public const string RPC_START_OIL = "main.logic_infrastructure.on_startOil";

	public const string RPC_CHANGE_PLATFORM_CARD = "main.logic_infrastructure.on_changePlatformCards";

	public const string RPC_CHANGE_DORM_CARD = "main.logic_infrastructure.on_changeDormCards";

	public const string RPC_REFRESH_CARD_STRENGTH = "main.logic_infrastructure.on_refreshCardStrength";

	public const string RPC_SCHEDUL_ALL = "main.logic_infrastructure.on_schedulAll";

	public const string RPC_GET_ALL_PRODUCTION = "main.logic_infrastructure.on_getAllProduction";

	public const string RPC_DELETE_ALL_CARD = "main.logic_infrastructure.on_delteAllWorkCards";

	public const string RPC_START_REFINERY = "main.logic_infrastructure.on_startRefinery";

	public const string RPC_STOP_REFINERY = "main.logic_infrastructure.on_stopRefinery";

	public const string RPC_GET_REFINERY = "main.logic_infrastructure.on_getRefinery";

	public const string RPC_START_TRANSPORT = "main.logic_infrastructure.on_startTransport";

	public const string RPC_STOP_TRANSPORT = "main.logic_infrastructure.on_stopTransport";

	public const string RPC_GET_TRANSPORT = "main.logic_infrastructure.on_getTransport";

	public const string RPC_GET_ALL_AWARD = "main.logic_cheater.completeAllProduction";

	public const string RPC_GET_PLAYER_INFO = "main.logic_player_information.on_enter";

	public const string RPC_CHANGE_HEAD_IMAGE = "main.logic_player_information.on_change_head";

	public const string RPC_CHANGE_COMMANDER = "main.logic_player_information.on_change_commander";

	public const string RPC_CHANGE_TITLE = "main.logic_player_information.on_change_title";

	public const string RPC_CHANGE_BADGE_SHOW = "main.logic_player_information.on_change_badge";

	public const string RPC_CHANGE_THEME = "main.logic_player_information.on_change_theme";

	public const string RPC_CHANGE_SUPPORT_CARD = "main.logic_player_information.on_change_support_card";

	public const string RPC_GET_PLAYER_HEAD = "main.logic_player_information.on_get_haed";

	public const string RPC_UNLOCK_ALL_FEATRUE = "main.logic_cheater.on_unlock_all_featrue";

	public const string RPC_FINISH_GUIDE = "main.logic_unlock_function.on_finish_function_guide";

	public const string RPC_UNLOCK_FEATURE = "main.logic_unlock_function.on_lock_feature";

	public const string RPC_GET_BG_INFORMATION = "main.logic_player_information.get_bg_information";

	public const string RPC_ON_CHANGE_BG = "main.logic_player_information.on_change_bg";

	public const string RPC_PLAYER_ROGUE_INFO = "main.logic_rogue.on_getPlayerRogueInfo";

	public const string RPC_GET_ROGUE_START = "main.logic_rogue.on_getRogueStartInfo";

	public const string RPC_SAVE_ROGUE_START_CHOSE = "main.logic_rogue.on_saveRogueStartInfo";

	public const string RPC_USE_TICKET = "main.logic_rogue.on_useTicket";

	public const string RPC_REFRESH_STRART = "main.logic_rogue.on_RefreshStart";

	public const string RPC_CHANGE_BUFFER = "main.logic_cheater.on_changeCrossBuffer";

	public const string RPC_GET_STORY_TABLE = "main.logic_story.on_getStoryInfo";

	public const string RPC_GET_SHARE_CODE_INFO = "main.logic_sharecode.on_getShareCodeInfos";

	public const string RPC_GET_SHARE_CODE = "main.logic_sharecode.on_getShareCode";

	public const string RPC_BIND_SHARE_CODE = "main.logic_sharecode.on_bindCode";

	public const string RPC_GET_SHARE_CODE_REWARDS = "main.logic_sharecode.on_getSharecodeReward";

	public const string ERROR_VERSION = "ERROR_VERSION";

	public const string PID_CACHE_NULL = "PID_CACHE_NULL";

	public const string BLACK_LIST = "BLACK_LIST";

	public const string MAINTANCE = "MAINTANCE";

	public const string ANTIADDICTION = "ANTIADDICTION";

	public const string BROADCAST_UPDATE_HOT_RES = "UPDATE_HOT_RES";

	public const string BROADCAST_UPDATE_STATIC_RES = "UPDATE_STATIC_RES";

	public const string BROADCAST_KICKOUT_OFFLINE = "KICKOUT_OFFLINE";

	public const string BROADCAST_SERVER_MAINTANCE = "SERVER_MAINTANCE";

	public const string BROADCAST_LOGIN_AGAIN = "LOGIN_AGAIN";

	public const string BROADCAST_RECHARGE_DELIVERY = "rechargeCMD";

	public const string BROADCAST_NEW_EMAIL = "NEW_EMAIL";

	public const string BROADCAST_ROLLNOTICE = "rollNotice";

	public const string BROADCAST_MAIL_AWARDS = "MAIL_AWARDS";

	public const string BROADCAST_ACHIEVEMENT_NAMW = "ACHIEVEMENT_NAMW";

	public const string BROADCAST_FRIEND_ACCEPT = "FRIEND_ACCEPT";

	public const string BROADCAST_FRIEND_REFUSE = "FRIEND_REFUSE";

	public const string BROADCAST_FRIEND_APPLY = "FRIEND_APPLY";

	public const string BROADCAST_FRIEND_CANCEL_APPLY = "FRIEND_CANCEL_APPLY";

	public const string BROADCAST_FRIEND_DELETE = "FRIEND_DELETE";

	public const string BROADCAST_REFRESH_BIG_MONTH_CARD_DAILY_MISSION = "RFH_BIG_MON_CARD_DAY_MIS";

	public const string BROADCAST_REFRESH_BIG_MONTH_CARD_WEEKLY_MISSION = "RFH_BIG_MON_CARD_WEEK_MIS";

	public const string BROADCAST_REFRESH_GUIDE_STEP = "refreshGuideStepCMD";

	public const string BROADCAST_REFRESH_UNLOCK_FEATURE = "refreshUnlockFeatureCMD";

	public const string BROADCAST_REFRESH_DAILY_MISSION = "RFH_DAY_MIS";

	public const string BROADCAST_REFRESH_WEEKLY_MISSION = "RFH_WEEK_MIS";

	public const string BROADCAST_REFRESH_ONLINE_TIME = "UPDATE_ONLINE_TIME";

	public const string BROADCAST_UPDATE_DRAWCARD_COUNT = "UPDATE_DRAWCARD_COUNT";

	public const string BROADCAST_UPDATE_DEFEAT_ENEMY_COUNT = "UPDATE_DEFEAT_ENEMY_COUNT";

	public const string BROADCAST_REFRESH_RESHA_DECISION = "REFRESH_RESHA_DECISION";

	public const string BROADCAST_REFRESH_DAILY_FIVE_TIME = "REFRESH_DAILY_FIVE_TIME";

	public const string REFRESH_ACTIVITY_DOUBLE_TIMES = "REFRESH_ACTIVITY_DOUBLE_TIMES";

	public const string ON_ENTER_RESHAJIANGJUNDECISIONSCENE = "main.logic_activity.on_enter_reshaJiangJunDecisionScene";

	public const string ON_SELECT_RESHAJIANGJUNDECISION = "main.logic_activity.on_select_reshaJiangJunDecision";

	public const string ON_ENTER_RESHADECISIONAWARDPANEL = "main.logic_activity.on_enter_reshaDecisionAwardPanel";

	public const string ON_GET_RESHADECISIONAWARD = "main.logic_activity.on_get_reshaDecisionAward";

	public const string ON_GET_RESHADECISIONALLAWARD = "main.logic_activity.on_get_reshaDecisionAllAward";

	public const string ON_GET_RESHADECIOUSFOODMISSIONINFO = "main.logic_mission.on_getReshaDeciousFoodMissionInfo";

	public const string ON_GET_RESHAFOODMISSIONAWARD = "main.logic_mission.on_getReShaFoodMissionAward";

	public const string ON_ENTER_TIGERSCENE = "main.logic_chapter.on_getRhineTigerActivitySceneInfo";

	public const string ON_GET_RHINETIGERDECLASSIFICATIONINFO = "main.logic_mission.on_getRhineTigerDeclassificationInfo";

	public const string ON_GET_RHINETIGERDECLASSIFICATIONMISSIONAWARD = "main.logic_mission.on_getRhineTigerDeclassificationMissionAward";

	public const string ON_ENTER_DRAWAWARDPOOL = "main.logic_draw_award.on_enter_award_pool";

	public const string ON_DRAW_AWARD = "main.logic_draw_award.on_draw_award";
}
