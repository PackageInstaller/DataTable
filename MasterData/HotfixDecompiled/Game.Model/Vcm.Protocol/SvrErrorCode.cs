namespace Vcm.Protocol
{
	public enum SvrErrorCode
	{
		[OriginalName("SUCCESS")]
		Success = 0,
		[OriginalName("ERROR")]
		Error = -1,
		[OriginalName("COM_ERR_PARAM")]
		ComErrParam = -100001,
		[OriginalName("COM_ERR_SYSTEM")]
		ComErrSystem = -100002,
		[OriginalName("COM_ERR_PARSE")]
		ComErrParse = -100003,
		[OriginalName("COM_ERR_SERIALIZE")]
		ComErrSerialize = -100004,
		[OriginalName("COM_ERR_TIMEOUT")]
		ComErrTimeout = -100005,
		[OriginalName("COM_ERR_PBP_TRANSLATE")]
		ComErrPbpTranslate = -100006,
		[OriginalName("COM_ERR_L5_ADDRESS")]
		ComErrL5Address = -100007,
		[OriginalName("COM_ERR_CORO_PKG_NULL")]
		ComErrCoroPkgNull = -100101,
		[OriginalName("COM_ERR_CORO_TIMEOUT")]
		ComErrCoroTimeout = -100102,
		[OriginalName("COM_ERR_CORO_BUSAPI_NULL")]
		ComErrCoroBusapiNull = -100111,
		[OriginalName("COM_ERR_CORO_BUSAPI_SEND")]
		ComErrCoroBusapiSend = -100112,
		[OriginalName("COM_ERR_CORO_TCAPLUS_NULL")]
		ComErrCoroTcaplusNull = -100121,
		[OriginalName("COM_ERR_CORO_TCAPLUS_SEND")]
		ComErrCoroTcaplusSend = -100122,
		[OriginalName("COM_ERR_CORO_TCAPLUS_RESP")]
		ComErrCoroTcaplusResp = -100123,
		[OriginalName("COM_ERR_CORO_TCAPLUS_RESP_NULL")]
		ComErrCoroTcaplusRespNull = -100124,
		[OriginalName("COM_ERR_CORO_TCAPLUS_EMPTY")]
		ComErrCoroTcaplusEmpty = -100125,
		[OriginalName("COM_ERR_CORO_TCAPLUS_HAVE_MORE")]
		ComErrCoroTcaplusHaveMore = -100126,
		[OriginalName("COM_ERR_CORO_TCAPLUS_CHECK_COUNT")]
		ComErrCoroTcaplusCheckCount = -100127,
		[OriginalName("COM_ERR_CORO_TCAPLUS_EXIST")]
		ComErrCoroTcaplusExist = -100128,
		[OriginalName("COM_ERR_CORO_TCAPLUS_DATA_VERSION")]
		ComErrCoroTcaplusDataVersion = -100129,
		[OriginalName("COM_ERR_CORO_CURL_NULL")]
		ComErrCoroCurlNull = -100140,
		[OriginalName("COM_ERR_CORO_CURL_SEND")]
		ComErrCoroCurlSend = -100141,
		[OriginalName("COM_ERR_CORO_CURL_RESP")]
		ComErrCoroCurlResp = -100142,
		[OriginalName("COM_ERR_CORO_CURL_RESP_NULL")]
		ComErrCoroCurlRespNull = -100143,
		[OriginalName("ZONE_ERR_ZONE_CLOSE")]
		ZoneErrZoneClose = -300001,
		[OriginalName("ZONE_ERR_CACHE_SERIAL_LAG_TOO_MUCH")]
		ZoneErrCacheSerialLagTooMuch = -300002,
		[OriginalName("ZONE_ERR_FCM_NO_GET")]
		ZoneErrFcmNoGet = -300003,
		[OriginalName("ZONE_ERR_ZONE_PCU_FULL")]
		ZoneErrZonePcuFull = -300004,
		[OriginalName("ZONE_ERR_PLAYER_STATE")]
		ZoneErrPlayerState = -300011,
		[OriginalName("ZONE_ERR_PVE_CUR_STATE_CANNOT_FIGHT")]
		ZoneErrPveCurStateCannotFight = -300012,
		[OriginalName("ZONE_ERR_PLAYER_STATE_OPT")]
		ZoneErrPlayerStateOpt = -300013,
		[OriginalName("ZONE_ERR_TEAM_INVITE_STATE_ERR")]
		ZoneErrTeamInviteStateErr = -300014,
		[OriginalName("ZONE_ERR_AWARD_NOT_PROCESSED")]
		ZoneErrAwardNotProcessed = -300015,
		[OriginalName("ZONE_ERR_CONDITION_NOT_EXIST")]
		ZoneErrConditionNotExist = -300021,
		[OriginalName("ZONE_ERR_CONDITION_TIME_NOT_MATCH")]
		ZoneErrConditionTimeNotMatch = -300022,
		[OriginalName("ZONE_ERR_CONDITION_SYS_NOT_OPEN")]
		ZoneErrConditionSysNotOpen = -300023,
		[OriginalName("ZONE_ERR_CONDITION_ZONE_MISMATCH")]
		ZoneErrConditionZoneMismatch = -300024,
		[OriginalName("ZONE_ERR_LOGIN_NOT_REGIST")]
		ZoneErrLoginNotRegist = -300101,
		[OriginalName("ZONE_ERR_LUA_ERROR")]
		ZoneErrLuaError = -300102,
		[OriginalName("ZONE_ERR_BUSY")]
		ZoneErrBusy = -300103,
		[OriginalName("ZONE_ERR_LOGIN_STATE")]
		ZoneErrLoginState = -300104,
		[OriginalName("ZONE_ERR_OTHER_LOGIN")]
		ZoneErrOtherLogin = -300105,
		[OriginalName("ZONE_ERR_ROLE_DB")]
		ZoneErrRoleDb = -300106,
		[OriginalName("ZONE_ERR_PAY_TOKER_EXPIRE")]
		ZoneErrPayTokerExpire = -300107,
		[OriginalName("ZONE_ERR_ACCESS_TOKEN_EXPIRE")]
		ZoneErrAccessTokenExpire = -300108,
		[OriginalName("ZONE_ERR_CLIENT_VERSION")]
		ZoneErrClientVersion = -300109,
		[OriginalName("ZONE_ERR_CLIENT_VERSION_FALLBACK")]
		ZoneErrClientVersionFallback = -300110,
		[OriginalName("ZONE_ERR_REQ_TOO_SOON")]
		ZoneErrReqTooSoon = -300111,
		[OriginalName("ZONE_ERR_SYS_CLOSED")]
		ZoneErrSysClosed = -300112,
		[OriginalName("ZONE_ERR_KICK_OFF")]
		ZoneErrKickOff = -300113,
		[OriginalName("ZONE_ERR_LOGIN_KICK")]
		ZoneErrLoginKick = -300114,
		[OriginalName("ZONE_ERR_NOT_ALLOW_LOGIN")]
		ZoneErrNotAllowLogin = -300115,
		[OriginalName("ZONE_ERR_BAN")]
		ZoneErrBan = -300116,
		[OriginalName("ZONE_ERR_BAN_FIRST_LOGIN")]
		ZoneErrBanFirstLogin = -300117,
		[OriginalName("ZONE_ERR_LOGIN_MAX_PER_SEC")]
		ZoneErrLoginMaxPerSec = -300118,
		[OriginalName("ZONE_ERR_INVAILD_CHAR")]
		ZoneErrInvaildChar = -300119,
		[OriginalName("ZONE_ERR_NAME_LENGTH")]
		ZoneErrNameLength = -300120,
		[OriginalName("ZONE_ERR_MAX_ONLINE")]
		ZoneErrMaxOnline = -300121,
		[OriginalName("ZONE_ERR_FORBID_CHANGE_NAME")]
		ZoneErrForbidChangeName = -300122,
		[OriginalName("ZONE_ERR_CHECK_MGAIC")]
		ZoneErrCheckMgaic = -300123,
		[OriginalName("ZONE_ERR_SYS_NOT_OPEN")]
		ZoneErrSysNotOpen = -300124,
		[OriginalName("ZONE_ERR_SYS_URGENT_CLOSE")]
		ZoneErrSysUrgentClose = -300125,
		[OriginalName("ZONE_ERR_SYS_LATEST_VERSION")]
		ZoneErrSysLatestVersion = -300126,
		[OriginalName("ZONE_ERR_PHYSICAL_BUY_CNT_LIMIT")]
		ZoneErrPhysicalBuyCntLimit = -300127,
		[OriginalName("ZONE_ERR_SYSTEM_PHONE_TXT_LIMIT")]
		ZoneErrSystemPhoneTxtLimit = -300128,
		[OriginalName("ZONE_ERR_REWARD_ALREADY_GET")]
		ZoneErrRewardAlreadyGet = -300129,
		[OriginalName("ZONE_ERR_APP_VERSION_LOW")]
		ZoneErrAppVersionLow = -300130,
		[OriginalName("ZONE_ERR_RES_VERSION_LOW")]
		ZoneErrResVersionLow = -300131,
		[OriginalName("ZONE_ERR_MODULE_VERSION_LOW")]
		ZoneErrModuleVersionLow = -300132,
		[OriginalName("ZONE_ERR_MODULE_VERSION_HIGH")]
		ZoneErrModuleVersionHigh = -300133,
		[OriginalName("ZONE_ERR_CULTIVATE_NEED_POINTS")]
		ZoneErrCultivateNeedPoints = -300201,
		[OriginalName("ZONE_ERR_CULTIVATE_SHOP_CARD_FULL")]
		ZoneErrCultivateShopCardFull = -300202,
		[OriginalName("ZONE_ERR_CULTIVATE_PRESSURE_MAX")]
		ZoneErrCultivatePressureMax = -300203,
		[OriginalName("ZONE_ERR_CULTIVATE_INVALID_LIVE_ID")]
		ZoneErrCultivateInvalidLiveId = -300204,
		[OriginalName("ZONE_ERR_CULTIVATE_INVALID_TRAIN_ID")]
		ZoneErrCultivateInvalidTrainId = -300205,
		[OriginalName("ZONE_ERR_CULTIVATE_OVER_PRESSURE")]
		ZoneErrCultivateOverPressure = -300206,
		[OriginalName("ZONE_ERR_CULTIVATE_CELL_BOX_UNLOCK")]
		ZoneErrCultivateCellBoxUnlock = -300207,
		[OriginalName("ZONE_ERR_CULTIVATE_FORBID_SCHEDULE")]
		ZoneErrCultivateForbidSchedule = -300208,
		[OriginalName("ZONE_ERR_CULTIVATE_ARRANGE_CONFLICT")]
		ZoneErrCultivateArrangeConflict = -300209,
		[OriginalName("ZONE_ERR_CULTIVATE_ASSIST_LEVEL_MAX")]
		ZoneErrCultivateAssistLevelMax = -300210,
		[OriginalName("ZONE_ERR_CULTIVATE_ASSIST_STAR_MAX")]
		ZoneErrCultivateAssistStarMax = -300211,
		[OriginalName("ZONE_ERR_CULTIVATE_ASSIST_EXP_NUM")]
		ZoneErrCultivateAssistExpNum = -300212,
		[OriginalName("ZONE_ERR_CULTIVATE_NOT_IN_TEAM")]
		ZoneErrCultivateNotInTeam = -300213,
		[OriginalName("ZONE_ERR_CULTIVATE_TASK_NOT_COMPLETE")]
		ZoneErrCultivateTaskNotComplete = -300214,
		[OriginalName("ZONE_ERR_CULTIVATE_LIVE_MEMBER_LIMIT")]
		ZoneErrCultivateLiveMemberLimit = -300215,
		[OriginalName("ZONE_ERR_CULTIVATE_NEED_REFRESH_TIMES")]
		ZoneErrCultivateNeedRefreshTimes = -300216,
		[OriginalName("ZONE_ERR_CULTIVATE_REDUCE_PILL_MAX")]
		ZoneErrCultivateReducePillMax = -300217,
		[OriginalName("ZONE_ERR_CULTIVATE_ASSIST_COUNT_MAX")]
		ZoneErrCultivateAssistCountMax = -300218,
		[OriginalName("ZONE_ERR_CULTIVATE_MEMORY_CARD_NO_FOUND")]
		ZoneErrCultivateMemoryCardNoFound = -300219,
		[OriginalName("ZONE_ERR_CULTIVATE_REPEATED_SELECT")]
		ZoneErrCultivateRepeatedSelect = -300220,
		[OriginalName("ZONE_ERR_CULTIVATE_STORY_FIELD_ID")]
		ZoneErrCultivateStoryFieldId = -300221,
		[OriginalName("ZONE_ERR_CULTIVATE_STORY_FIELD_TYPE")]
		ZoneErrCultivateStoryFieldType = -300222,
		[OriginalName("ZONE_ERR_CULTIVATE_INQUIRY_NOT_DATA")]
		ZoneErrCultivateInquiryNotData = -300223,
		[OriginalName("ZONE_ERR_CULTIVATE_CARD_CFG_NOT_FOUND")]
		ZoneErrCultivateCardCfgNotFound = -300224,
		[OriginalName("ZONE_ERR_CULTIVATE_CHARACTER_UNLOCK")]
		ZoneErrCultivateCharacterUnlock = -300225,
		[OriginalName("ZONE_ERR_CULTIVATE_CHESS_CARD_FULL")]
		ZoneErrCultivateChessCardFull = -300226,
		[OriginalName("ZONE_ERR_CULTIVATE_MERCENARY_FULL")]
		ZoneErrCultivateMercenaryFull = -300227,
		[OriginalName("ZONE_ERR_CULTIVATE_MERCENARY_LAST_WEEK")]
		ZoneErrCultivateMercenaryLastWeek = -300228,
		[OriginalName("ZONE_ERR_CULTIVATE_SKIP_STAGE")]
		ZoneErrCultivateSkipStage = -300229,
		[OriginalName("ZONE_ERR_CULTIVATE_EQUIP_ASSIST_FULL")]
		ZoneErrCultivateEquipAssistFull = -300230,
		[OriginalName("ZONE_ERR_CULTIVATE_CHESS_BAG_UNLOCKED")]
		ZoneErrCultivateChessBagUnlocked = -300231,
		[OriginalName("ZONE_ERR_CULTIVATE_PHYSICAL_NOT_ENOUGH")]
		ZoneErrCultivatePhysicalNotEnough = -300232,
		[OriginalName("ZONE_ERR_CULTIVATE_SCRIPT_STATE_ERROR")]
		ZoneErrCultivateScriptStateError = -300233,
		[OriginalName("ZONE_ERR_CULTIVATE_ASSIST_NOT_MAX_LEVEL")]
		ZoneErrCultivateAssistNotMaxLevel = -300234,
		[OriginalName("ZONE_ERR_CULTIVATE_ASSIST_NOT_NOT_FOUND")]
		ZoneErrCultivateAssistNotNotFound = -300235,
		[OriginalName("ZONE_ERR_CULTIVATE_COST_NOT_ENOUGH")]
		ZoneErrCultivateCostNotEnough = -300236,
		[OriginalName("ZONE_ERR_CULTIVATE_STORY_COMPLETED")]
		ZoneErrCultivateStoryCompleted = -300237,
		[OriginalName("ZONE_ERR_CULTIVATE_GRAND_SLAM_MEMORY_CARD")]
		ZoneErrCultivateGrandSlamMemoryCard = -300238,
		[OriginalName("ZONE_ERR_CULTIVATE_STORY_MEMORY_CARD")]
		ZoneErrCultivateStoryMemoryCard = -300239,
		[OriginalName("ZONE_ERR_CULTIVATE_CHESS_BAG_NAME_TOO_LONG")]
		ZoneErrCultivateChessBagNameTooLong = -300240,
		[OriginalName("ZONE_ERR_CULTIVATE_NEWBIE_2_LIVE_ID")]
		ZoneErrCultivateNewbie2LiveId = -300241,
		[OriginalName("ZONE_ERR_CULTIVATE_CULTIVATION_MEMORY_CARD")]
		ZoneErrCultivateCultivationMemoryCard = -300242,
		[OriginalName("ZONE_ERR_ITEM_BAG_FULL")]
		ZoneErrItemBagFull = -300301,
		[OriginalName("ZONE_ERR_ITEM_COUNT")]
		ZoneErrItemCount = -300302,
		[OriginalName("ZONE_ERR_ITEM_NOT_EXIST")]
		ZoneErrItemNotExist = -300303,
		[OriginalName("ZONE_ERR_VIRTUAL_ITEM_OVER_LIMIT")]
		ZoneErrVirtualItemOverLimit = -300304,
		[OriginalName("ZONE_ERR_ITEM_CAN_NOT_USE")]
		ZoneErrItemCanNotUse = -300305,
		[OriginalName("ZONE_ERR_ITEM_PHYSICAL_ALREADY_FULL")]
		ZoneErrItemPhysicalAlreadyFull = -300306,
		[OriginalName("ZONE_ERR_ITEM_USE_EXPIRED")]
		ZoneErrItemUseExpired = -300307,
		[OriginalName("ZONE_ERR_ITEM_USE_OVER_LIMIT")]
		ZoneErrItemUseOverLimit = -300308,
		[OriginalName("ZONE_ERR_ITEM_USE_CONDITION_LIMIT")]
		ZoneErrItemUseConditionLimit = -300309,
		[OriginalName("ZONE_ERR_PVP_MATCH_TIMEOUT")]
		ZoneErrPvpMatchTimeout = -300401,
		[OriginalName("ZONE_ERR_PVP_MATCH_ERROR")]
		ZoneErrPvpMatchError = -300402,
		[OriginalName("ZONE_ERR_PVP_CAN_NOT_BEGIN_FIGHT")]
		ZoneErrPvpCanNotBeginFight = -300403,
		[OriginalName("ZONE_ERR_PVP_MATCH_VERION")]
		ZoneErrPvpMatchVerion = -300404,
		[OriginalName("ZONE_ERR_PVP_MATCH_CLOSED_TIME")]
		ZoneErrPvpMatchClosedTime = -300405,
		[OriginalName("ZONE_ERR_PVE_INVALID_DUNGEON")]
		ZoneErrPveInvalidDungeon = -300451,
		[OriginalName("ZONE_ERR_PVE_END_BATTLE_STATE_ERR")]
		ZoneErrPveEndBattleStateErr = -300452,
		[OriginalName("ZONE_ERR_PVE_END_CAN_NOT_GIVE_UP")]
		ZoneErrPveEndCanNotGiveUp = -300453,
		[OriginalName("ZONE_ERR_PVE_BATTLE_NOT_OVER")]
		ZoneErrPveBattleNotOver = -300454,
		[OriginalName("ZONE_ERR_PVE_BATTLE_NO_PRESETTLE")]
		ZoneErrPveBattleNoPresettle = -300455,
		[OriginalName("ZONE_ERR_VTUBER_ALREADY_UNLOCKED")]
		ZoneErrVtuberAlreadyUnlocked = -300601,
		[OriginalName("ZONE_ERR_VTUBER_LOCKED")]
		ZoneErrVtuberLocked = -300602,
		[OriginalName("ZONE_ERR_VTUBER_MAX_LEVEL")]
		ZoneErrVtuberMaxLevel = -300603,
		[OriginalName("ZONE_ERR_VTUBER_LEVEL_NOT_EXIST")]
		ZoneErrVtuberLevelNotExist = -300604,
		[OriginalName("ZONE_ERR_VTUBER_FAVOR_MAX_LEVEL")]
		ZoneErrVtuberFavorMaxLevel = -300605,
		[OriginalName("ZONE_ERR_VTUBER_REWARD_OWNED")]
		ZoneErrVtuberRewardOwned = -300606,
		[OriginalName("ZONE_ERR_VTUBER_REWARD_ALREADY_GET")]
		ZoneErrVtuberRewardAlreadyGet = -300607,
		[OriginalName("ZONE_ERR_VTUBER_STORY_LOCKED")]
		ZoneErrVtuberStoryLocked = -300608,
		[OriginalName("ZONE_ERR_VTUBER_BATTLE_LOCKED")]
		ZoneErrVtuberBattleLocked = -300609,
		[OriginalName("ZONE_ERR_VTUBER_FAVOR_REWARD_ALREADY_GET")]
		ZoneErrVtuberFavorRewardAlreadyGet = -300610,
		[OriginalName("ZONE_ERR_VTUBER_PERSONAL_STORY_LOCKED")]
		ZoneErrVtuberPersonalStoryLocked = -300611,
		[OriginalName("ZONE_ERR_VTUBER_PERSONAL_STORY_NO_CAN_GET")]
		ZoneErrVtuberPersonalStoryNoCanGet = -300612,
		[OriginalName("ZONE_ERR_VTUBER_PERSONAL_STORY_ALREADY_GET")]
		ZoneErrVtuberPersonalStoryAlreadyGet = -300613,
		[OriginalName("ZONE_ERR_VTUBER_PERSONAL_STORY_ALREADY_COMPLETE")]
		ZoneErrVtuberPersonalStoryAlreadyComplete = -300614,
		[OriginalName("ZONE_ERR_VTUBER_PERSONAL_STORY_NOT_CUR_SEQUENCE")]
		ZoneErrVtuberPersonalStoryNotCurSequence = -300615,
		[OriginalName("ZONE_ERR_ARENA_ATTR_POINT")]
		ZoneErrArenaAttrPoint = -300701,
		[OriginalName("ZONE_ERR_ARENA_ROUND_STYLE_REFRESH")]
		ZoneErrArenaRoundStyleRefresh = -300702,
		[OriginalName("ZONE_ERR_ARENA_SHOP_REFRESH_FULL")]
		ZoneErrArenaShopRefreshFull = -300703,
		[OriginalName("ZONE_ERR_ARENA_SHOP_REFRESH_TIMES")]
		ZoneErrArenaShopRefreshTimes = -300704,
		[OriginalName("ZONE_ERR_ACHIEVEMENT_NOT_COMPLETE")]
		ZoneErrAchievementNotComplete = -300801,
		[OriginalName("ZONE_ERR_ACHIEVEMENT_ID_NOT_EXIST")]
		ZoneErrAchievementIdNotExist = -300802,
		[OriginalName("ZONE_ERR_ACHIEVEMENT_REWARD_ALREADY_GET")]
		ZoneErrAchievementRewardAlreadyGet = -300803,
		[OriginalName("ZONE_ERR_ACHIEVEMENT_CUMULATIVE_CONDITION")]
		ZoneErrAchievementCumulativeCondition = -300804,
		[OriginalName("ZONE_ERR_FRIEND_SEARCH_EMPTY")]
		ZoneErrFriendSearchEmpty = -300901,
		[OriginalName("ZONE_ERR_CHAT_NOT_FRIEND")]
		ZoneErrChatNotFriend = -301001,
		[OriginalName("ZONE_ERR_CHAT_IN_BLACK_LIST")]
		ZoneErrChatInBlackList = -301002,
		[OriginalName("ZONE_ERR_CHAT_INVALID_CHAR")]
		ZoneErrChatInvalidChar = -301003,
		[OriginalName("ZONE_ERR_MEMORY_CARD_DURABILITY_NOT_ENOUGH")]
		ZoneErrMemoryCardDurabilityNotEnough = -301101,
		[OriginalName("ZONE_ERR_MEMORY_CARD_REPAIR_AMOUNT_INVALID")]
		ZoneErrMemoryCardRepairAmountInvalid = -301102,
		[OriginalName("ZONE_ERR_MEMORY_CARD_DURABILITY_COIN_NOT_ENOUGH")]
		ZoneErrMemoryCardDurabilityCoinNotEnough = -301103,
		[OriginalName("ZONE_ERR_MEMORY_CARD_ALREADY_FULL")]
		ZoneErrMemoryCardAlreadyFull = -301105,
		[OriginalName("ZONE_ERR_MEMORY_CARD_CONFIG_MISSING")]
		ZoneErrMemoryCardConfigMissing = -301106,
		[OriginalName("ZONE_ERR_MEMORY_CARD_NAME_TOO_LONG")]
		ZoneErrMemoryCardNameTooLong = -301107,
		[OriginalName("ZONE_ERR_MEMORY_CARD_NOT_FOUND")]
		ZoneErrMemoryCardNotFound = -301108,
		[OriginalName("ZONE_ERR_MEMORY_CARD_SCRIPT_FULL")]
		ZoneErrMemoryCardScriptFull = -301109,
		[OriginalName("ZONE_ERR_GLORY_MEMORY_SLOT_FULL")]
		ZoneErrGloryMemorySlotFull = -301201,
		[OriginalName("ZONE_ERR_GLORY_MEMORY_TEAM_NOT_FOUND")]
		ZoneErrGloryMemoryTeamNotFound = -301202,
		[OriginalName("ZONE_ERR_GLORY_MEMORY_NO_TEMP_SLOT")]
		ZoneErrGloryMemoryNoTempSlot = -301203,
		[OriginalName("ZONE_ERR_GLORY_MEMORY_BADGE_NOT_OWNED")]
		ZoneErrGloryMemoryBadgeNotOwned = -301204,
		[OriginalName("ZONE_ERR_GLORY_MEMORY_BADGE_DISPLAY_TOO_MANY")]
		ZoneErrGloryMemoryBadgeDisplayTooMany = -301205,
		[OriginalName("ZONE_ERR_GLORY_MEMORY_SLOT_NOT_FOUND")]
		ZoneErrGloryMemorySlotNotFound = -301206,
		[OriginalName("ZONE_ERR_GLORY_MEMORY_SLOT_TAG_TOO_MANY")]
		ZoneErrGloryMemorySlotTagTooMany = -301207,
		[OriginalName("ZONE_ERR_GLORY_MEMORY_SLOT_TAG_TOO_LONG")]
		ZoneErrGloryMemorySlotTagTooLong = -301208,
		[OriginalName("ZONE_ERR_GLORY_MEMORY_TEMP_SLOT_NOT_SAVED")]
		ZoneErrGloryMemoryTempSlotNotSaved = -301209,
		[OriginalName("ZONE_ERR_GLORY_MEMORY_BADGE_FULL")]
		ZoneErrGloryMemoryBadgeFull = -301210,
		[OriginalName("ZONE_ERR_CULTIVATE_COMMISSION_LOCKED")]
		ZoneErrCultivateCommissionLocked = -301301,
		[OriginalName("ZONE_ERR_CULTIVATE_COMMISSION_UNLOCK_NOT_MET")]
		ZoneErrCultivateCommissionUnlockNotMet = -301302,
		[OriginalName("ZONE_ERR_CULTIVATE_COMMISSION_ALREADY_RUNNING")]
		ZoneErrCultivateCommissionAlreadyRunning = -301303,
		[OriginalName("ZONE_ERR_CULTIVATE_COMMISSION_NOT_FOUND")]
		ZoneErrCultivateCommissionNotFound = -301304,
		[OriginalName("ZONE_ERR_CULTIVATE_COMMISSION_MEMORY_CARD_NOT_FOUND")]
		ZoneErrCultivateCommissionMemoryCardNotFound = -301305,
		[OriginalName("ZONE_ERR_CULTIVATE_COMMISSION_INVALID_STATUS")]
		ZoneErrCultivateCommissionInvalidStatus = -301306,
		[OriginalName("ZONE_ERR_CULTIVATE_COMMISSION_CHESS_BAG_FULL")]
		ZoneErrCultivateCommissionChessBagFull = -301307,
		[OriginalName("ZONE_ERR_CULTIVATE_COMMISSION_DIFFICULTY_INVALID")]
		ZoneErrCultivateCommissionDifficultyInvalid = -301308,
		[OriginalName("ZONE_ERR_CULTIVATE_COMMISSION_DIFFICULTY_NOT_MET")]
		ZoneErrCultivateCommissionDifficultyNotMet = -301309,
		[OriginalName("ZONE_ERR_IS_IN_ROOM")]
		ZoneErrIsInRoom = -301401,
		[OriginalName("ZONE_ERR_NOT_IN_ROOM")]
		ZoneErrNotInRoom = -301402,
		[OriginalName("ZONE_ERR_NOT_ROOM_OWNER")]
		ZoneErrNotRoomOwner = -301403,
		[OriginalName("ZONE_ERR_NOT_ROOM_GUEST")]
		ZoneErrNotRoomGuest = -301404,
		[OriginalName("ZONE_ERR_COACH_PRIVILEGE_USED")]
		ZoneErrCoachPrivilegeUsed = -301501,
		[OriginalName("ZONE_ERR_ACT_BLESS_MAX_NUM")]
		ZoneErrActBlessMaxNum = -301601,
		[OriginalName("ZONE_ERR_ACT_BLESS_PERSONAL_MAX_NUM")]
		ZoneErrActBlessPersonalMaxNum = -301602,
		[OriginalName("DBPROXY_ERR_REG_ROLE_EXIST")]
		DbproxyErrRegRoleExist = -700001,
		[OriginalName("DBPROXY_ERR_ZONE_REG_MAX")]
		DbproxyErrZoneRegMax = -700002,
		[OriginalName("DBPROXY_ERR_NAME_EXIST")]
		DbproxyErrNameExist = -700003,
		[OriginalName("DBPROXY_ERR_OTHER_LOAD")]
		DbproxyErrOtherLoad = -700004,
		[OriginalName("DBPROXY_ERR_REG_BAN")]
		DbproxyErrRegBan = -700005,
		[OriginalName("DBPROXY_ERR_WHITE_LIST")]
		DbproxyErrWhiteList = -700006,
		[OriginalName("DIR_ZONE_PCU_FULL")]
		DirZonePcuFull = -800001,
		[OriginalName("DIR_PHY_IP_NOT_MATCH")]
		DirPhyIpNotMatch = -800002,
		[OriginalName("DIR_SESSION_ERR")]
		DirSessionErr = -800003,
		[OriginalName("DIR_INVALID_ZONE_ID")]
		DirInvalidZoneId = -800004,
		[OriginalName("DIR_INVALID_ZONE_REG_TYPE")]
		DirInvalidZoneRegType = -800005,
		[OriginalName("DIR_NO_ZONE_VALID")]
		DirNoZoneValid = -800006,
		[OriginalName("DIR_CLIENT_VER_INVALID")]
		DirClientVerInvalid = -800007,
		[OriginalName("DIR_ZONE_REG_MAX")]
		DirZoneRegMax = -800008,
		[OriginalName("DIR_ACCOUNT_CLOSED")]
		DirAccountClosed = -800009,
		[OriginalName("DIR_NEWCOMER_UNAVAILABLE")]
		DirNewcomerUnavailable = -800010,
		[OriginalName("ROOMSVR_ERR_ADD_ROOM_FAIL")]
		RoomsvrErrAddRoomFail = -1000001,
		[OriginalName("ROOMSVR_ERR_ROOM_NOT_FOUND")]
		RoomsvrErrRoomNotFound = -1000002,
		[OriginalName("ROOMSVR_ERR_NOT_IN_ROOM")]
		RoomsvrErrNotInRoom = -1000003,
		[OriginalName("ROOMSVR_ERR_NOT_ROOM_OWNER")]
		RoomsvrErrNotRoomOwner = -1000004,
		[OriginalName("ROOMSVR_ERR_NO_ROOM_GUEST")]
		RoomsvrErrNoRoomGuest = -1000005,
		[OriginalName("ROOMSVR_ERR_ROOM_FULL")]
		RoomsvrErrRoomFull = -1000006,
		[OriginalName("ROOMSVR_ERR_ROOM_CAN_NOT_READY")]
		RoomsvrErrRoomCanNotReady = -1000007,
		[OriginalName("ROOMSVR_ERR_ROOM_CAN_NOT_SET_TEAM")]
		RoomsvrErrRoomCanNotSetTeam = -1000008,
		[OriginalName("ROOMSVR_ERR_ROOM_ALREADY_START")]
		RoomsvrErrRoomAlreadyStart = -1000009,
		[OriginalName("MATCHSVR_ERR_ROLE_NOT_FOUND")]
		MatchsvrErrRoleNotFound = -2800001,
		[OriginalName("MATCHSVR_ERR_ROLE_EXIST")]
		MatchsvrErrRoleExist = -2800002,
		[OriginalName("MATCHSVR_ERR_ADD_ROLE_FAIL")]
		MatchsvrErrAddRoleFail = -2800003,
		[OriginalName("MATCHSVR_ERR_MATCH_TYPE_INVAILD")]
		MatchsvrErrMatchTypeInvaild = -2800004,
		[OriginalName("MATCHSVR_ERR_MATCH_TIMEOUT")]
		MatchsvrErrMatchTimeout = -2800005,
		[OriginalName("PVPGAMESVR_ERR_RELIVE_TIMES_NOT_ENOUGH")]
		PvpgamesvrErrReliveTimesNotEnough = 2900001,
		[OriginalName("PVPGAMESVR_ERR_RELIVE_GOLD_NOT_ENOUGH")]
		PvpgamesvrErrReliveGoldNotEnough = 2900002,
		[OriginalName("PVPGAMESVR_ERR_MEDICINE_NOT_ENOUGH")]
		PvpgamesvrErrMedicineNotEnough = 2900003,
		[OriginalName("PVPGAMESVR_ERR_GAMEID")]
		PvpgamesvrErrGameid = -2900001,
		[OriginalName("PVPGAMESVR_ERR_RECORD_FILE")]
		PvpgamesvrErrRecordFile = -2900002,
		[OriginalName("MAIL_ERR_SERIAL_EXIST")]
		MailErrSerialExist = -1300001,
		[OriginalName("MAIL_ERR_COLLECT_FULL")]
		MailErrCollectFull = -1300002,
		[OriginalName("FRIENDSVR_ERR_FRIEND_CNT_LIMIT")]
		FriendsvrErrFriendCntLimit = -2600001,
		[OriginalName("FRIENDSVR_ERR_ADD_IN_BALCK_LIST")]
		FriendsvrErrAddInBalckList = -2600002,
		[OriginalName("FRIENDSVR_ERR_ALREADY_FRIEND")]
		FriendsvrErrAlreadyFriend = -2600003,
		[OriginalName("FRIENDSVR_ERR_ALREADY_ADD")]
		FriendsvrErrAlreadyAdd = -2600004,
		[OriginalName("FRIENDSVR_ERR_BLACK_LIST_FULL")]
		FriendsvrErrBlackListFull = -2600005,
		[OriginalName("INDEXSVR_ERR_ADD_CODE_FAIL")]
		IndexsvrErrAddCodeFail = -3500001,
		[OriginalName("INDEXSVR_ERR_VUPBI_HTTP")]
		IndexsvrErrVupbiHttp = -3500002,
		[OriginalName("INDEXSVR_ERR_VUPBI_PARSE")]
		IndexsvrErrVupbiParse = -3500003,
		[OriginalName("INDEXSVR_ERR_DB_BUILD_REQ")]
		IndexsvrErrDbBuildReq = -3500004,
		[OriginalName("INDEXSVR_ERR_DB_WRITE")]
		IndexsvrErrDbWrite = -3500005,
		[OriginalName("INDEXSVR_ERR_VUPBI_BIZ_CODE")]
		IndexsvrErrVupbiBizCode = -3500006,
		[OriginalName("INDEXSVR_ERR_VUPBI_SIGN_MISSING_SALT")]
		IndexsvrErrVupbiSignMissingSalt = -3500007,
		[OriginalName("INDEXSVR_ERR_MATCH_VERSION_ERR")]
		IndexsvrErrMatchVersionErr = -3500008,
		[OriginalName("ACE_ERR_FCM_SYSTEM")]
		AceErrFcmSystem = -3700001
	}
}
