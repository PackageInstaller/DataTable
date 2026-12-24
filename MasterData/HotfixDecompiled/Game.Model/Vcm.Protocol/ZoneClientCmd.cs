namespace Vcm.Protocol
{
	public enum ZoneClientCmd
	{
		[OriginalName("ZONE_CS_INVALID")]
		ZoneCsInvalid = 0,
		[OriginalName("ZONE_CS_LOGIN")]
		ZoneCsLogin = 51384321,
		[OriginalName("ZONE_CS_HEART_BEAT")]
		ZoneCsHeartBeat = 51384322,
		[OriginalName("ZONE_CS_INFO_CHANGE_NOTIFY")]
		ZoneCsInfoChangeNotify = 51384323,
		[OriginalName("ZONE_CS_SVR_NOTIFY")]
		ZoneCsSvrNotify = 51384324,
		[OriginalName("ZONE_CS_GM_CMD")]
		ZoneCsGmCmd = 51384325,
		[OriginalName("ZONE_CS_CHANGE_NAME")]
		ZoneCsChangeName = 51384326,
		[OriginalName("ZONE_CS_NEWBIE_GUIDE_SET")]
		ZoneCsNewbieGuideSet = 51384328,
		[OriginalName("ZONE_CS_LOGIN_ADV")]
		ZoneCsLoginAdv = 51384329,
		[OriginalName("ZONE_CS_BUY_PHYSICAL")]
		ZoneCsBuyPhysical = 51384330,
		[OriginalName("ZONE_CS_CLIENT_OSS_LOG")]
		ZoneCsClientOssLog = 51384331,
		[OriginalName("ZONE_CS_SYSTEM_STORY_INFO")]
		ZoneCsSystemStoryInfo = 51384332,
		[OriginalName("ZONE_CS_SYSTEM_STORY_SET_STATUS")]
		ZoneCsSystemStorySetStatus = 51384333,
		[OriginalName("ZONE_CS_PROLOGUE_FIGHT")]
		ZoneCsPrologueFight = 51384335,
		[OriginalName("ZONE_CS_ACE_JUDGE_TEXT")]
		ZoneCsAceJudgeText = 51384336,
		[OriginalName("ZONE_CS_FCM_JUDGE_PAY")]
		ZoneCsFcmJudgePay = 51384337,
		[OriginalName("ZONE_CS_SYSTEM_PHONE_TXT_INFO")]
		ZoneCsSystemPhoneTxtInfo = 51384339,
		[OriginalName("ZONE_CS_GET_SYSTEM_INFO")]
		ZoneCsGetSystemInfo = 51384340,
		[OriginalName("ZONE_CS_ANTI_DATA_REPORT")]
		ZoneCsAntiDataReport = 51384341,
		[OriginalName("ZONE_CS_SYSTEM_STORY_COMPLETE_STORY")]
		ZoneCsSystemStoryCompleteStory = 51384342,
		[OriginalName("ZONE_CS_COS_TMP_KEY")]
		ZoneCsCosTmpKey = 51384343,
		[OriginalName("ZONE_CS_FACE_PHOTO")]
		ZoneCsFacePhoto = 51384344,
		[OriginalName("ZONE_CS_BASIC_BANNER")]
		ZoneCsBasicBanner = 51384345,
		[OriginalName("ZONE_CS_CULTIVATE_INFO")]
		ZoneCsCultivateInfo = 51388417,
		[OriginalName("ZONE_CS_CULTIVATE_ARRANGE")]
		ZoneCsCultivateArrange = 51388419,
		[OriginalName("ZONE_CS_CULTIVATE_SETTLE")]
		ZoneCsCultivateSettle = 51388420,
		[OriginalName("ZONE_CS_CULTIVATE_SCHEDULE_WATCH")]
		ZoneCsCultivateScheduleWatch = 51388421,
		[OriginalName("ZONE_CS_CULTIVATE_UNLOCK_SCRIPT")]
		ZoneCsCultivateUnlockScript = 51388423,
		[OriginalName("ZONE_CS_CULTIVATE_CHANGE_NEXT_STAGE")]
		ZoneCsCultivateChangeNextStage = 51388424,
		[OriginalName("ZONE_CS_CULTIVATE_RED_POINT_CLEAR")]
		ZoneCsCultivateRedPointClear = 51388425,
		[OriginalName("ZONE_CS_CULTIVATE_INFO_BOARD")]
		ZoneCsCultivateInfoBoard = 51388432,
		[OriginalName("ZONE_CS_CULTIVATE_SHOP_INFO")]
		ZoneCsCultivateShopInfo = 51388433,
		[OriginalName("ZONE_CS_CULTIVATE_SHOP_REFRESH_ITEM")]
		ZoneCsCultivateShopRefreshItem = 51388434,
		[OriginalName("ZONE_CS_CULTIVATE_SHOP_TRADE")]
		ZoneCsCultivateShopTrade = 51388435,
		[OriginalName("ZONE_CS_CULTIVATE_UPGRADE_CHESS_CARD")]
		ZoneCsCultivateUpgradeChessCard = 51388436,
		[OriginalName("ZONE_CS_CULTIVATE_CELL_BOX_INFO")]
		ZoneCsCultivateCellBoxInfo = 51388449,
		[OriginalName("ZONE_CS_CULTIVATE_CELL_BOX_SET")]
		ZoneCsCultivateCellBoxSet = 51388450,
		[OriginalName("ZONE_CS_CULTIVATE_CELL_BOX_TEXT_INFO_SET")]
		ZoneCsCultivateCellBoxTextInfoSet = 51388453,
		[OriginalName("ZONE_CS_CULTIVATE_CELL_BOX_TASK_DATA_SET")]
		ZoneCsCultivateCellBoxTaskDataSet = 51388454,
		[OriginalName("ZONE_CS_CULTIVATE_BATTLE_OPPONENT_TEAM")]
		ZoneCsCultivateBattleOpponentTeam = 51388499,
		[OriginalName("ZONE_CS_CULTIVATE_PLOT_END")]
		ZoneCsCultivatePlotEnd = 51388513,
		[OriginalName("ZONE_CS_CULTIVATE_STORY_FIELD_INFO")]
		ZoneCsCultivateStoryFieldInfo = 51388514,
		[OriginalName("ZONE_CS_CULTIVATE_STORY_FIELD_SET")]
		ZoneCsCultivateStoryFieldSet = 51388515,
		[OriginalName("ZONE_CS_CULTIVATE_STORY_ACHIEVE")]
		ZoneCsCultivateStoryAchieve = 51388516,
		[OriginalName("ZONE_CS_CULTIVATE_EXPAND_LOGIC")]
		ZoneCsCultivateExpandLogic = 51388518,
		[OriginalName("ZONE_CS_CULTIVATE_COMPLETE_TXT_BUBBLE")]
		ZoneCsCultivateCompleteTxtBubble = 51388519,
		[OriginalName("ZONE_CS_CULTIVATE_PLOT_BEGIN")]
		ZoneCsCultivatePlotBegin = 51388520,
		[OriginalName("ZONE_CS_CULTIVATE_PHONE_GORUP_INFO")]
		ZoneCsCultivatePhoneGorupInfo = 51388521,
		[OriginalName("ZONE_CS_CULTIVATE_SCRIPT_INFO")]
		ZoneCsCultivateScriptInfo = 51388529,
		[OriginalName("ZONE_CS_CULTIVATE_SCRIPT_SELECT")]
		ZoneCsCultivateScriptSelect = 51388530,
		[OriginalName("ZONE_CS_CULTIVATE_SCRIPT_COMPLETE")]
		ZoneCsCultivateScriptComplete = 51388531,
		[OriginalName("ZONE_CS_CULTIVATE_SAVE_CHESS_CARD")]
		ZoneCsCultivateSaveChessCard = 51388532,
		[OriginalName("ZONE_CS_CULTIVATE_SCRIPT_FORFEIT")]
		ZoneCsCultivateScriptForfeit = 51388533,
		[OriginalName("ZONE_CS_CULTIVATE_LAST_USED_CHARACTER")]
		ZoneCsCultivateLastUsedCharacter = 51388535,
		[OriginalName("ZONE_CS_CULTIVATE_MAKEUP_PHYSICAL")]
		ZoneCsCultivateMakeupPhysical = 51388536,
		[OriginalName("ZONE_CS_CULTIVATE_DAY_SETTLE_STAGE_SHOW")]
		ZoneCsCultivateDaySettleStageShow = 51388545,
		[OriginalName("ZONE_CS_CULTIVATE_NIGHT_HEALTH_SHOW")]
		ZoneCsCultivateNightHealthShow = 51388546,
		[OriginalName("ZONE_CS_CULTIVATE_SET_NIGHT_HEALTH")]
		ZoneCsCultivateSetNightHealth = 51388547,
		[OriginalName("ZONE_CS_CULTIVATE_INQUIRY_TASK_INFO")]
		ZoneCsCultivateInquiryTaskInfo = 51388562,
		[OriginalName("ZONE_CS_CULTIVATE_INQUIRY_STORY_REWARD")]
		ZoneCsCultivateInquiryStoryReward = 51388565,
		[OriginalName("ZONE_CS_CULTIVATE_COMMISSION_START")]
		ZoneCsCultivateCommissionStart = 51388576,
		[OriginalName("ZONE_CS_CULTIVATE_COMMISSION_QUERY")]
		ZoneCsCultivateCommissionQuery = 51388577,
		[OriginalName("ZONE_CS_CULTIVATE_COMMISSION_CLAIM")]
		ZoneCsCultivateCommissionClaim = 51388578,
		[OriginalName("ZONE_CS_CULTIVATE_COMMISSION_CANCEL")]
		ZoneCsCultivateCommissionCancel = 51388579,
		[OriginalName("ZONE_CS_CULTIVATE_COMMISSION_CONFIRM")]
		ZoneCsCultivateCommissionConfirm = 51388580,
		[OriginalName("ZONE_CS_ITEM_CLEAR_RECENT")]
		ZoneCsItemClearRecent = 51392513,
		[OriginalName("ZONE_CS_ITEM_USE")]
		ZoneCsItemUse = 51392514,
		[OriginalName("ZONE_CS_ITEM_LIST")]
		ZoneCsItemList = 51392515,
		[OriginalName("ZONE_CS_FIGHT_PVP_START_MATCH")]
		ZoneCsFightPvpStartMatch = 51396609,
		[OriginalName("ZONE_CS_FIGHT_PVP_CANCEL_MATCH")]
		ZoneCsFightPvpCancelMatch = 51396610,
		[OriginalName("ZONE_CS_FIGHT_PVP_MATCH_NOTIFY")]
		ZoneCsFightPvpMatchNotify = 51396611,
		[OriginalName("ZONE_CS_FIGHT_PVP_GAME_BEGIN_NOTIFY")]
		ZoneCsFightPvpGameBeginNotify = 51396612,
		[OriginalName("ZONE_CS_FIGHT_PVP_GAME_END_NOTIFY")]
		ZoneCsFightPvpGameEndNotify = 51396613,
		[OriginalName("ZONE_CS_FIGHT_PVP_HISTORY_LIST")]
		ZoneCsFightPvpHistoryList = 51396614,
		[OriginalName("ZONE_CS_FIGHT_PVP_HISTORY_DETAIL")]
		ZoneCsFightPvpHistoryDetail = 51396615,
		[OriginalName("ZONE_CS_FIGHT_PVP_END")]
		ZoneCsFightPvpEnd = 51396616,
		[OriginalName("ZONE_CS_FIGHT_PVE_START_MATCH")]
		ZoneCsFightPveStartMatch = 51396865,
		[OriginalName("ZONE_CS_FIGHT_PVE_CANCEL_MATCH")]
		ZoneCsFightPveCancelMatch = 51396866,
		[OriginalName("ZONE_CS_FIGHT_PVE_MATCH_NOTIFY")]
		ZoneCsFightPveMatchNotify = 51396867,
		[OriginalName("ZONE_CS_FIGHT_PVE_GAME_BEGIN_NOTIFY")]
		ZoneCsFightPveGameBeginNotify = 51396868,
		[OriginalName("ZONE_CS_FIGHT_PVE_GAME_END_NOTIFY")]
		ZoneCsFightPveGameEndNotify = 51396869,
		[OriginalName("ZONE_CS_FIGHT_PVE_START")]
		ZoneCsFightPveStart = 51396881,
		[OriginalName("ZONE_CS_FIGHT_PVE_END")]
		ZoneCsFightPveEnd = 51396882,
		[OriginalName("ZONE_CS_FIGHT_PVE_BATTLE_FLOW")]
		ZoneCsFightPveBattleFlow = 51396883,
		[OriginalName("ZONE_CS_FIGHT_PVE_BATTLE_END")]
		ZoneCsFightPveBattleEnd = 51396884,
		[OriginalName("ZONE_CS_FIGHT_PVE_LOADING_END")]
		ZoneCsFightPveLoadingEnd = 51396885,
		[OriginalName("ZONE_CS_FIGHT_PVE_FRAME_DATA")]
		ZoneCsFightPveFrameData = 51396886,
		[OriginalName("ZONE_CS_FIGHT_PVE_PRE_SETTLE")]
		ZoneCsFightPvePreSettle = 51396887,
		[OriginalName("ZONE_CS_FIGHT_PVE_GET_OPPONENT")]
		ZoneCsFightPveGetOpponent = 51396888,
		[OriginalName("ZONE_CS_FIGHT_PVE_FIGHT_CONFIG")]
		ZoneCsFightPveFightConfig = 51396889,
		[OriginalName("ZONE_CS_FIGHT_PVE_FIGHT_PATCH_CONFIG")]
		ZoneCsFightPveFightPatchConfig = 51396896,
		[OriginalName("ZONE_CS_FIGHT_PVE_FIGHT_INFO")]
		ZoneCsFightPveFightInfo = 51396897,
		[OriginalName("ZONE_CS_FIGHT_PVE_BACKTRACK")]
		ZoneCsFightPveBacktrack = 51396898,
		[OriginalName("ZONE_CS_MAIL_GET_LIST")]
		ZoneCsMailGetList = 51400705,
		[OriginalName("ZONE_CS_MAIL_MODIFY_STATUS")]
		ZoneCsMailModifyStatus = 51400706,
		[OriginalName("ZONE_CS_MAIL_RECV_ATTACHMENTS")]
		ZoneCsMailRecvAttachments = 51400707,
		[OriginalName("ZONE_CS_MAIL_DELETE")]
		ZoneCsMailDelete = 51400708,
		[OriginalName("ZONE_CS_MAIL_GET_CNT")]
		ZoneCsMailGetCnt = 51400709,
		[OriginalName("ZONE_CS_MAIL_COLLECT")]
		ZoneCsMailCollect = 51400710,
		[OriginalName("ZONE_CS_VTUBER_RESIDENT")]
		ZoneCsVtuberResident = 51404801,
		[OriginalName("ZONE_CS_VTUBER_UNLOCKED_INFO")]
		ZoneCsVtuberUnlockedInfo = 51404802,
		[OriginalName("ZONE_CS_VTUBER_IPCHARACTER_UNLOCK")]
		ZoneCsVtuberIpcharacterUnlock = 51404803,
		[OriginalName("ZONE_CS_VTUBER_IPCHARACTER_UPGRADE")]
		ZoneCsVtuberIpcharacterUpgrade = 51404804,
		[OriginalName("ZONE_CS_VTUBER_UPGRADE_ATTRIBUTE")]
		ZoneCsVtuberUpgradeAttribute = 51404805,
		[OriginalName("ZONE_CS_VTUBER_IPCHARACTER_INFO")]
		ZoneCsVtuberIpcharacterInfo = 51404808,
		[OriginalName("ZONE_CS_VTUBER_SET_STORY_INFO")]
		ZoneCsVtuberSetStoryInfo = 51404809,
		[OriginalName("ZONE_CS_VTUBER_SET_BATTLE_INFO")]
		ZoneCsVtuberSetBattleInfo = 51404810,
		[OriginalName("ZONE_CS_VTUBER_IPCHARACTER_LIST_INFO")]
		ZoneCsVtuberIpcharacterListInfo = 51404814,
		[OriginalName("ZONE_CS_VTUBER_FAVOR_REWARD")]
		ZoneCsVtuberFavorReward = 51404815,
		[OriginalName("ZONE_CS_VTUBER_PERSONAL_STORY_COMPLETE_STORY")]
		ZoneCsVtuberPersonalStoryCompleteStory = 51404816,
		[OriginalName("ZONE_CS_ARENA_MAIN_INFO")]
		ZoneCsArenaMainInfo = 51408897,
		[OriginalName("ZONE_CS_ARENA_ENTER")]
		ZoneCsArenaEnter = 51408898,
		[OriginalName("ZONE_CS_ARENA_REFRESH_STYLE")]
		ZoneCsArenaRefreshStyle = 51408899,
		[OriginalName("ZONE_CS_ARENA_SELECT_STYLE")]
		ZoneCsArenaSelectStyle = 51408900,
		[OriginalName("ZONE_CS_ARENA_SELECT_CELL_BOX")]
		ZoneCsArenaSelectCellBox = 51408901,
		[OriginalName("ZONE_CS_ARENA_SET_CELL_BOX")]
		ZoneCsArenaSetCellBox = 51408902,
		[OriginalName("ZONE_CS_ARENA_SETTLE")]
		ZoneCsArenaSettle = 51408903,
		[OriginalName("ZONE_CS_ARENA_GET_ROUND_REWARD")]
		ZoneCsArenaGetRoundReward = 51408904,
		[OriginalName("ZONE_CS_ARENA_SHOP_INFO")]
		ZoneCsArenaShopInfo = 51408913,
		[OriginalName("ZONE_CS_ARENA_SHOP_REFRESH_ITEM")]
		ZoneCsArenaShopRefreshItem = 51408914,
		[OriginalName("ZONE_CS_ARENA_SHOP_TRADE")]
		ZoneCsArenaShopTrade = 51408915,
		[OriginalName("ZONE_CS_ARENA_UPGRADE_CHESS_CARD")]
		ZoneCsArenaUpgradeChessCard = 51408916,
		[OriginalName("ZONE_CS_ACHIEVEMENT_INFO")]
		ZoneCsAchievementInfo = 51412993,
		[OriginalName("ZONE_CS_ACHIEVEMENT_REWARD")]
		ZoneCsAchievementReward = 51412995,
		[OriginalName("ZONE_CS_FRIEND_GET_LIST")]
		ZoneCsFriendGetList = 51417089,
		[OriginalName("ZONE_CS_FRIEND_SEARCH")]
		ZoneCsFriendSearch = 51417090,
		[OriginalName("ZONE_CS_FRIEND_OPERATE")]
		ZoneCsFriendOperate = 51417091,
		[OriginalName("ZONE_CS_CHAT_SEND")]
		ZoneCsChatSend = 51421185,
		[OriginalName("ZONE_CS_CHESS_BAG_INFO")]
		ZoneCsChessBagInfo = 51425281,
		[OriginalName("ZONE_CS_CHESS_BAG_UNLOCK")]
		ZoneCsChessBagUnlock = 51425282,
		[OriginalName("ZONE_CS_CHESS_BAG_RENAME")]
		ZoneCsChessBagRename = 51425283,
		[OriginalName("ZONE_CS_ASSIST_CARD_INFO")]
		ZoneCsAssistCardInfo = 51429377,
		[OriginalName("ZONE_CS_ASSIST_CARD_UPGRADE")]
		ZoneCsAssistCardUpgrade = 51429378,
		[OriginalName("ZONE_CS_ASSIST_CARD_LEVEL_INFO")]
		ZoneCsAssistCardLevelInfo = 51429379,
		[OriginalName("ZONE_CS_ASSIST_CARD_EQUIP")]
		ZoneCsAssistCardEquip = 51429380,
		[OriginalName("ZONE_CS_ASSIST_CARD_UNLOCK_ENERGY_COUNT")]
		ZoneCsAssistCardUnlockEnergyCount = 51429381,
		[OriginalName("ZONE_CS_ASSIST_CARD_UNLOCK_ENERGY_COST")]
		ZoneCsAssistCardUnlockEnergyCost = 51429382,
		[OriginalName("ZONE_CS_MEMORY_CARD_INFO")]
		ZoneCsMemoryCardInfo = 51433473,
		[OriginalName("ZONE_CS_MEMORY_CARD_BRIEF_INFO")]
		ZoneCsMemoryCardBriefInfo = 51433474,
		[OriginalName("ZONE_CS_MEMORY_CARD_REPAIR")]
		ZoneCsMemoryCardRepair = 51433475,
		[OriginalName("ZONE_CS_MEMORY_CARD_RECYCLE")]
		ZoneCsMemoryCardRecycle = 51433476,
		[OriginalName("ZONE_CS_MEMORY_CARD_COLLECT")]
		ZoneCsMemoryCardCollect = 51433477,
		[OriginalName("ZONE_CS_MEMORY_CARD_RENAME")]
		ZoneCsMemoryCardRename = 51433478,
		[OriginalName("ZONE_CS_ROOM_CREATE")]
		ZoneCsRoomCreate = 51437569,
		[OriginalName("ZONE_CS_ROOM_INVITE_CODE")]
		ZoneCsRoomInviteCode = 51437570,
		[OriginalName("ZONE_CS_ROOM_JOIN_ROOM")]
		ZoneCsRoomJoinRoom = 51437571,
		[OriginalName("ZONE_CS_ROOM_SET_GLORY_MEMORY")]
		ZoneCsRoomSetGloryMemory = 51437572,
		[OriginalName("ZONE_CS_ROOM_SET_READY")]
		ZoneCsRoomSetReady = 51437573,
		[OriginalName("ZONE_CS_ROOM_SET_EXPLOSION_POINT")]
		ZoneCsRoomSetExplosionPoint = 51437575,
		[OriginalName("ZONE_CS_ROOM_SET_SHOW_SELF")]
		ZoneCsRoomSetShowSelf = 51437576,
		[OriginalName("ZONE_CS_ROOM_GET_ROOM_HISTORY")]
		ZoneCsRoomGetRoomHistory = 51437577,
		[OriginalName("ZONE_CS_ROOM_KICK_GUEST")]
		ZoneCsRoomKickGuest = 51437578,
		[OriginalName("ZONE_CS_ROOM_QUIT_ROOM")]
		ZoneCsRoomQuitRoom = 51437579,
		[OriginalName("ZONE_CS_ROOM_GET_ROOM_INFO")]
		ZoneCsRoomGetRoomInfo = 51437580,
		[OriginalName("ZONE_CS_ROOM_GET_ROOM_HISTORY_DETAIL")]
		ZoneCsRoomGetRoomHistoryDetail = 51437581,
		[OriginalName("ZONE_CS_GLORY_MEMORY_BRIEF_INFO")]
		ZoneCsGloryMemoryBriefInfo = 51441665,
		[OriginalName("ZONE_CS_GLORY_MEMORY_TEAM_DETAIL")]
		ZoneCsGloryMemoryTeamDetail = 51441666,
		[OriginalName("ZONE_CS_GLORY_MEMORY_BADGE_EDIT")]
		ZoneCsGloryMemoryBadgeEdit = 51441667,
		[OriginalName("ZONE_CS_GLORY_MEMORY_BADGE_CONDITION")]
		ZoneCsGloryMemoryBadgeCondition = 51441668,
		[OriginalName("ZONE_CS_GLORY_MEMORY_BACKGROUND_STORY")]
		ZoneCsGloryMemoryBackgroundStory = 51441669,
		[OriginalName("ZONE_CS_GLORY_MEMORY_SLOT_SAVE")]
		ZoneCsGloryMemorySlotSave = 51441670,
		[OriginalName("ZONE_CS_GLORY_MEMORY_CELL_BOX_EDIT")]
		ZoneCsGloryMemoryCellBoxEdit = 51441671,
		[OriginalName("ZONE_CS_GLORY_MEMORY_SLOT_EDIT_TAGS")]
		ZoneCsGloryMemorySlotEditTags = 51441672,
		[OriginalName("ZONE_CS_GLORY_MEMORY_CHAPTER_CLAIM")]
		ZoneCsGloryMemoryChapterClaim = 51441673,
		[OriginalName("ZONE_CS_MYIDOL_MAIN_INFO")]
		ZoneCsMyidolMainInfo = 51445761,
		[OriginalName("ZONE_CS_MYIDOL_FOLLOW")]
		ZoneCsMyidolFollow = 51445762,
		[OriginalName("ZONE_CS_MYIDOL_SEND_LETTER")]
		ZoneCsMyidolSendLetter = 51445763,
		[OriginalName("ZONE_CS_MYIDOL_WEAR_MEDAL")]
		ZoneCsMyidolWearMedal = 51445764,
		[OriginalName("ZONE_CS_MYIDOL_STREAMER_GET")]
		ZoneCsMyidolStreamerGet = 51445765,
		[OriginalName("ZONE_CS_MYIDOL_STREAMER_REWARD")]
		ZoneCsMyidolStreamerReward = 51445766,
		[OriginalName("ZONE_CS_MYIDOL_STREAMER_STATUS")]
		ZoneCsMyidolStreamerStatus = 51445767,
		[OriginalName("ZONE_CS_COACH_TOWER_MAIN_INFO")]
		ZoneCsCoachTowerMainInfo = 51449857,
		[OriginalName("ZONE_CS_COACH_TOWER_PRIVILEGE_SWITCH")]
		ZoneCsCoachTowerPrivilegeSwitch = 51449858,
		[OriginalName("ZONE_CS_COACH_TOWER_CLEAR_RED_POINT")]
		ZoneCsCoachTowerClearRedPoint = 51449859,
		[OriginalName("ZONE_CS_STORY_ARCHIVE_SCRIPT_UNLOCK_INFO")]
		ZoneCsStoryArchiveScriptUnlockInfo = 51458049,
		[OriginalName("ZONE_CS_STORY_ARCHIVE_PLOT_PROGRESS")]
		ZoneCsStoryArchivePlotProgress = 51458050,
		[OriginalName("ZONE_CS_STORY_ARCHIVE_TASK_REWARD")]
		ZoneCsStoryArchiveTaskReward = 51458051,
		[OriginalName("ZONE_CS_STORY_ARCHIVE_SAVE_STORY_DETAIL")]
		ZoneCsStoryArchiveSaveStoryDetail = 51458052,
		[OriginalName("ZONE_CS_STORY_ARCHIVE_LOAD_STORY_DETAIL")]
		ZoneCsStoryArchiveLoadStoryDetail = 51458053,
		[OriginalName("ZONE_CS_LADDER_SET_GLORY_MEMORY")]
		ZoneCsLadderSetGloryMemory = 51462145,
		[OriginalName("ZONE_CS_TASK_CLIENT_TRIGGER")]
		ZoneCsTaskClientTrigger = 51466241,
		[OriginalName("ZONE_CS_TASK_INFO")]
		ZoneCsTaskInfo = 51466242,
		[OriginalName("ZONE_CS_ACT_GET_LIST")]
		ZoneCsActGetList = 51470337,
		[OriginalName("ZONE_CS_ACT_GET_INFO")]
		ZoneCsActGetInfo = 51470338,
		[OriginalName("ZONE_CS_ACT_TASK_REWARD")]
		ZoneCsActTaskReward = 51470339,
		[OriginalName("ZONE_CS_ACT_RUN_CMD")]
		ZoneCsActRunCmd = 51470340,
		[OriginalName("ZONE_CS_ACT_3_BLESS_SEND")]
		ZoneCsAct3BlessSend = 51470353,
		[OriginalName("ZONE_CS_ACT_3_BLESS_LIKE")]
		ZoneCsAct3BlessLike = 51470354
	}
}
