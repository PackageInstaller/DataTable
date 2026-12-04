using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public enum ErrorCode
{
	[OriginalName("Success")]
	Success = 0,
	[OriginalName("None")]
	None = -1,
	[OriginalName("FunctionNotOpen")]
	FunctionNotOpen = -2,
	[OriginalName("FlowControl_Processing")]
	FlowControlProcessing = 6,
	[OriginalName("Register_ServerFull")]
	RegisterServerFull = 7,
	[OriginalName("UnRegister_NotInChannelList")]
	UnRegisterNotInChannelList = 8,
	[OriginalName("Login_Forbidden")]
	LoginForbidden = 9,
	[OriginalName("Register_Forbidden")]
	RegisterForbidden = 10,
	[OriginalName("Register_ServerMaintain")]
	RegisterServerMaintain = 11,
	[OriginalName("Register_UserBeBan")]
	RegisterUserBeBan = 12,
	[OriginalName("ReqInvalidParams")]
	ReqInvalidParams = 13,
	[OriginalName("Word_HaveBlockWord")]
	WordHaveBlockWord = 14,
	[OriginalName("Word_LengthOver")]
	WordLengthOver = 15,
	[OriginalName("Word_IsNull")]
	WordIsNull = 16,
	[OriginalName("ChangeNameErr_Duplicate")]
	ChangeNameErrDuplicate = 17,
	[OriginalName("ChangeNameErr_LengthError")]
	ChangeNameErrLengthError = 18,
	[OriginalName("ChangeNameErr_HasBlockWord")]
	ChangeNameErrHasBlockWord = 19,
	[OriginalName("Account_IsExist")]
	AccountIsExist = 21,
	[OriginalName("Account_NotGuest")]
	AccountNotGuest = 22,
	[OriginalName("Account_IsSame")]
	AccountIsSame = 23,
	[OriginalName("ChangeNameErr_ValidUserName")]
	ChangeNameErrValidUserName = 36,
	[OriginalName("CommonBlackError")]
	CommonBlackError = 69,
	[OriginalName("GMHttpInternalError")]
	GmhttpInternalError = -100,
	[OriginalName("GMHttpQueryTimeout")]
	GmhttpQueryTimeout = -101,
	[OriginalName("GMHttpParamInvalid")]
	GmhttpParamInvalid = -102,
	[OriginalName("GMHttpBatchCountTooMuch")]
	GmhttpBatchCountTooMuch = -103,
	[OriginalName("ProtocolUnpackInvalid")]
	ProtocolUnpackInvalid = -1001,
	[OriginalName("ProtocolMessageTooLong")]
	ProtocolMessageTooLong = -1002,
	[OriginalName("ProtocolOpenIdInvalid")]
	ProtocolOpenIdInvalid = -1003,
	[OriginalName("LoginSDKBusy")]
	LoginSdkbusy = 50,
	[OriginalName("LoginSDKResponeInvalid")]
	LoginSdkresponeInvalid = 51,
	[OriginalName("LoginSDKResponeNULL")]
	LoginSdkresponeNull = 52,
	[OriginalName("LoginSDKResponeError")]
	LoginSdkresponeError = 53,
	[OriginalName("LoginSDKResponeUnknown")]
	LoginSdkresponeUnknown = 54,
	[OriginalName("WaitQueueErr")]
	WaitQueueErr = 55,
	[OriginalName("Register_CharacterAlreadyExist")]
	RegisterCharacterAlreadyExist = 60,
	[OriginalName("Login_CharacterNotExist")]
	LoginCharacterNotExist = 61,
	[OriginalName("Config_NotExist")]
	ConfigNotExist = 62,
	[OriginalName("ClientNeedUpdate")]
	ClientNeedUpdate = 63,
	[OriginalName("Pay_OrderDuplicate")]
	PayOrderDuplicate = 65,
	[OriginalName("Pay_OrderProductIdNotExist")]
	PayOrderProductIdNotExist = 66,
	[OriginalName("Pay_OrderInsertError")]
	PayOrderInsertError = 67,
	[OriginalName("Pay_AccountNotExist")]
	PayAccountNotExist = 68,
	[OriginalName("Item_NotEnough")]
	ItemNotEnough = 100,
	[OriginalName("Item_NotFound")]
	ItemNotFound = 101,
	[OriginalName("Item_CanNotUse")]
	ItemCanNotUse = 102,
	[OriginalName("Item_CanNotLock")]
	ItemCanNotLock = 103,
	[OriginalName("Item_CanNotDismantle")]
	ItemCanNotDismantle = 104,
	[OriginalName("Item_Expired")]
	ItemExpired = 105,
	[OriginalName("Item_AllOverflowed")]
	ItemAllOverflowed = 106,
	[OriginalName("MailErr_NotExist")]
	MailErrNotExist = 120,
	[OriginalName("MailErr_AlreadyRewarded")]
	MailErrAlreadyRewarded = 121,
	[OriginalName("MailErr_ItemNumLimit")]
	MailErrItemNumLimit = 122,
	[OriginalName("MailErr_UserNotExist")]
	MailErrUserNotExist = 123,
	[OriginalName("MailErr_ReceiverBlackList")]
	MailErrReceiverBlackList = 124,
	[OriginalName("MailErr_IllegalCategory")]
	MailErrIllegalCategory = 125,
	[OriginalName("MailErr_NoReward")]
	MailErrNoReward = 126,
	[OriginalName("MailErr_MailExpired")]
	MailErrMailExpired = 127,
	[OriginalName("MailErr_TreasureChestFull")]
	MailErrTreasureChestFull = 128,
	[OriginalName("Decoration_NotOwn")]
	DecorationNotOwn = 150,
	[OriginalName("TroopErr_Rename_NameLengthIsZero")]
	TroopErrRenameNameLengthIsZero = 160,
	[OriginalName("TroopErr_Rename_NameLengthNotMatch")]
	TroopErrRenameNameLengthNotMatch = 161,
	[OriginalName("TroopErr_RoleNotExist")]
	TroopErrRoleNotExist = 162,
	[OriginalName("BattleRoom_RoomNotExist")]
	BattleRoomRoomNotExist = 200,
	[OriginalName("BattleRoom_StartDsFailed")]
	BattleRoomStartDsFailed = 201,
	[OriginalName("BattleRoom_MemberNotInPrepare_StartFailed")]
	BattleRoomMemberNotInPrepareStartFailed = 202,
	[OriginalName("BattleRoom_MemberInOtherRoom")]
	BattleRoomMemberInOtherRoom = 203,
	[OriginalName("BattleRoom_NotRoomOwner")]
	BattleRoomNotRoomOwner = 204,
	[OriginalName("BattleRoom_Full")]
	BattleRoomFull = 205,
	[OriginalName("BattleRoom_WaitingStart")]
	BattleRoomWaitingStart = 206,
	[OriginalName("BattleRoom_InExchanging")]
	BattleRoomInExchanging = 207,
	[OriginalName("BattleRoom_MemberNotInPrepare")]
	BattleRoomMemberNotInPrepare = 208,
	[OriginalName("BattleRoom_MemberInPrepare")]
	BattleRoomMemberInPrepare = 209,
	[OriginalName("BattleRoom_CantModifyRoomSetting")]
	BattleRoomCantModifyRoomSetting = 210,
	[OriginalName("BattleRoom_CantTick")]
	BattleRoomCantTick = 211,
	[OriginalName("BattleRoom_TargetInExchanging")]
	BattleRoomTargetInExchanging = 212,
	[OriginalName("BattleRoom_LackOutTroop")]
	BattleRoomLackOutTroop = 213,
	[OriginalName("BattleRoom_LikeTargetNotEXIST")]
	BattleRoomLikeTargetNotExist = 214,
	[OriginalName("BattleRoom_HAS_LIKED")]
	BattleRoomHasLiked = 215,
	[OriginalName("BattleRoom_LIKE_OVER_TIME")]
	BattleRoomLikeOverTime = 216,
	[OriginalName("BattleRoom_HAS_END")]
	BattleRoomHasEnd = 217,
	[OriginalName("BattleRoom_Cant_CutIn")]
	BattleRoomCantCutIn = 218,
	[OriginalName("BattleRoom_ENTRY_FORBIDDEN")]
	BattleRoomEntryForbidden = 219,
	[OriginalName("BattleRoom_DsVersion_Less")]
	BattleRoomDsVersionLess = 220,
	[OriginalName("BattleRoom_DsVersion_Over")]
	BattleRoomDsVersionOver = 221,
	[OriginalName("BattleRoom_In_Room")]
	BattleRoomInRoom = 222,
	[OriginalName("BattleRoom_CANT_SET_FRIEND_SEE")]
	BattleRoomCantSetFriendSee = 223,
	[OriginalName("BattleRoom_CANT_ENTER_BY_FRIEND")]
	BattleRoomCantEnterByFriend = 224,
	[OriginalName("BattleRoom_CANT_ENTER_BY_BEFORE_TICK")]
	BattleRoomCantEnterByBeforeTick = 225,
	[OriginalName("BattleRoom_SETTING_INVALID")]
	BattleRoomSettingInvalid = 226,
	[OriginalName("BattleRoom_AI_CANT_EXCHANGE")]
	BattleRoomAiCantExchange = 227,
	[OriginalName("BattleRoom_NewModeSpectatorsCountNotSuit")]
	BattleRoomNewModeSpectatorsCountNotSuit = 228,
	[OriginalName("BattleRoom_ALL_AI")]
	BattleRoomAllAi = 229,
	[OriginalName("BattleRoom_MemberLackOfMustMap")]
	BattleRoomMemberLackOfMustMap = 230,
	[OriginalName("Role_Already_Has")]
	RoleAlreadyHas = 301,
	[OriginalName("Role_Not_Have")]
	RoleNotHave = 302,
	[OriginalName("Role_Being_Experienced")]
	RoleBeingExperienced = 303,
	[OriginalName("Role_Grade_Max")]
	RoleGradeMax = 304,
	[OriginalName("Shop_InitError")]
	ShopInitError = 401,
	[OriginalName("Shop_NotOpen")]
	ShopNotOpen = 402,
	[OriginalName("Shop_NotProduct")]
	ShopNotProduct = 403,
	[OriginalName("Shop_Time_AlreadyLimit")]
	ShopTimeAlreadyLimit = 404,
	[OriginalName("Shop_NotEnough")]
	ShopNotEnough = 405,
	[OriginalName("Product_NotShelves")]
	ProductNotShelves = 406,
	[OriginalName("Shop_BlackIsClear")]
	ShopBlackIsClear = 407,
	[OriginalName("Product_ResourceAlreadyHave")]
	ProductResourceAlreadyHave = 408,
	[OriginalName("TimeTreasureChestSlot_Notfound")]
	TimeTreasureChestSlotNotfound = 450,
	[OriginalName("TimeTreasureChestSlot_IsAlreadyUnlock")]
	TimeTreasureChestSlotIsAlreadyUnlock = 451,
	[OriginalName("TimeTreasureChest_AlreadyHatched")]
	TimeTreasureChestAlreadyHatched = 452,
	[OriginalName("TimeTreasureChest_TemporaryNotfound")]
	TimeTreasureChestTemporaryNotfound = 453,
	[OriginalName("Skin_NotFound")]
	SkinNotFound = 500,
	[OriginalName("Skin_Role_NotFound")]
	SkinRoleNotFound = 501,
	[OriginalName("Skin_Variant_NotFound")]
	SkinVariantNotFound = 502,
	[OriginalName("Weapon_Skin_Haved")]
	WeaponSkinHaved = 503,
	[OriginalName("Skin_TrailingEffect_NOtFound")]
	SkinTrailingEffectNotFound = 504,
	[OriginalName("Skin_TrailingEffect_Equip_Error")]
	SkinTrailingEffectEquipError = 505,
	[OriginalName("Skin_TrailingEffect_Unequip_Error")]
	SkinTrailingEffectUnequipError = 506,
	[OriginalName("BattleMatch_OverTime")]
	BattleMatchOverTime = 600,
	[OriginalName("BattleMatch_ScoreExpendOverLimit")]
	BattleMatchScoreExpendOverLimit = 601,
	[OriginalName("BattleMatch_FailMatch_FailFillAi")]
	BattleMatchFailMatchFailFillAi = 602,
	[OriginalName("BattleMatch_CreateBattleFail")]
	BattleMatchCreateBattleFail = 603,
	[OriginalName("BattleMatch_MatchSuccess")]
	BattleMatchMatchSuccess = 604,
	[OriginalName("BattleMatch_MatchTeamDissolve")]
	BattleMatchMatchTeamDissolve = 605,
	[OriginalName("BattleMatch_HasInTeam")]
	BattleMatchHasInTeam = 606,
	[OriginalName("BattleMatch_TeamNotExist")]
	BattleMatchTeamNotExist = 607,
	[OriginalName("BattleMatch_UserNotInTeam")]
	BattleMatchUserNotInTeam = 608,
	[OriginalName("BattleMatch_UserNotTeamOwner")]
	BattleMatchUserNotTeamOwner = 609,
	[OriginalName("BattleMatch_TeamStateCantOp")]
	BattleMatchTeamStateCantOp = 610,
	[OriginalName("BattleMatch_NewModeMemberCountNotSuit")]
	BattleMatchNewModeMemberCountNotSuit = 612,
	[OriginalName("BattleMatch_SoloTeam")]
	BattleMatchSoloTeam = 613,
	[OriginalName("BattleMatch_TeamFull")]
	BattleMatchTeamFull = 614,
	[OriginalName("BattleMatch_DanNotMatch")]
	BattleMatchDanNotMatch = 618,
	[OriginalName("BattleMatch_NotInBanPickTime")]
	BattleMatchNotInBanPickTime = 619,
	[OriginalName("BattleMatch_TimeLimit")]
	BattleMatchTimeLimit = 620,
	[OriginalName("BattleMatchRecruit_HasRecruit")]
	BattleMatchRecruitHasRecruit = 650,
	[OriginalName("BattleMatchRecruit_RecruitOverTime")]
	BattleMatchRecruitRecruitOverTime = 651,
	[OriginalName("Friend_CantInvite_Offline")]
	FriendCantInviteOffline = 700,
	[OriginalName("Friend_CantInvite_Battle")]
	FriendCantInviteBattle = 701,
	[OriginalName("Friend_CantInvite_Match")]
	FriendCantInviteMatch = 702,
	[OriginalName("Friend_InTargetBlack")]
	FriendInTargetBlack = 703,
	[OriginalName("Friend_HasBeenFriend")]
	FriendHasBeenFriend = 704,
	[OriginalName("Friend_NotBeFriend")]
	FriendNotBeFriend = 705,
	[OriginalName("Friend_FriendCountLimit")]
	FriendFriendCountLimit = 706,
	[OriginalName("Friend_TargetFriendCountLimit")]
	FriendTargetFriendCountLimit = 707,
	[OriginalName("Friend_HasApplied")]
	FriendHasApplied = 708,
	[OriginalName("Friend_InSelfBlack")]
	FriendInSelfBlack = 709,
	[OriginalName("Friend_SearchTargetNotExist")]
	FriendSearchTargetNotExist = 710,
	[OriginalName("Friend_SearchSelf")]
	FriendSearchSelf = 711,
	[OriginalName("Friend_ProhibitedViewByOthers")]
	FriendProhibitedViewByOthers = 712,
	[OriginalName("Friend_CantFriendSelf")]
	FriendCantFriendSelf = 713,
	[OriginalName("Friend_BlackListLimit")]
	FriendBlackListLimit = 714,
	[OriginalName("SignIn_AlreadySign")]
	SignInAlreadySign = 800,
	[OriginalName("SignIn_NotReach")]
	SignInNotReach = 801,
	[OriginalName("SignIn_NotRecharge")]
	SignInNotRecharge = 802,
	[OriginalName("Achievement_NotFound")]
	AchievementNotFound = 850,
	[OriginalName("Achievement_NotRewarded")]
	AchievementNotRewarded = 851,
	[OriginalName("BattleTower_CurLayerUnlock")]
	BattleTowerCurLayerUnlock = 901,
	[OriginalName("BattleTower_CantInviteTarget")]
	BattleTowerCantInviteTarget = 902,
	[OriginalName("BattleTower_CantChangeMode")]
	BattleTowerCantChangeMode = 903,
	[OriginalName("BattleTower_CantChallengeNotInWeekday")]
	BattleTowerCantChallengeNotInWeekday = 904,
	[OriginalName("BattleTower_FuncClose")]
	BattleTowerFuncClose = 905,
	[OriginalName("BattleTower_LackOfDailyReward")]
	BattleTowerLackOfDailyReward = 906,
	[OriginalName("BattleTower_MainTowerLayersNotAllPassed")]
	BattleTowerMainTowerLayersNotAllPassed = 907,
	[OriginalName("BattleTower_TowerLayersNotPassed")]
	BattleTowerTowerLayersNotPassed = 908,
	[OriginalName("BattleTower_HasGainReward")]
	BattleTowerHasGainReward = 909,
	[OriginalName("Activity_NotFound")]
	ActivityNotFound = 950,
	[OriginalName("Activity_NotOpen")]
	ActivityNotOpen = 951,
	[OriginalName("Activity_InvalidParams")]
	ActivityInvalidParams = 952,
	[OriginalName("Activity_StartTimeTypeError")]
	ActivityStartTimeTypeError = 953,
	[OriginalName("Activity_StartTimeError")]
	ActivityStartTimeError = 954,
	[OriginalName("Activity_AlreadyOpen")]
	ActivityAlreadyOpen = 955,
	[OriginalName("LotteryTable_NotOpen")]
	LotteryTableNotOpen = 1150,
	[OriginalName("LotteryTable_FirstGiftAlready")]
	LotteryTableFirstGiftAlready = 1151,
	[OriginalName("LotteryTable_Closed")]
	LotteryTableClosed = 1152,
	[OriginalName("LotteryTable_NotMainReward")]
	LotteryTableNotMainReward = 1153,
	[OriginalName("LotteryTable_CollectAlready")]
	LotteryTableCollectAlready = 1154,
	[OriginalName("LotteryTable_NotEnoughProgress")]
	LotteryTableNotEnoughProgress = 1155,
	[OriginalName("Activity_Bp_LevelLimit")]
	ActivityBpLevelLimit = 1200,
	[OriginalName("Activity_Bp_CantGainCurLevelReward")]
	ActivityBpCantGainCurLevelReward = 1201,
	[OriginalName("Activity_Bp_BpNotBuy")]
	ActivityBpBpNotBuy = 1202,
	[OriginalName("Activity_Bp_LevelRewardHasGained")]
	ActivityBpLevelRewardHasGained = 1203,
	[OriginalName("Activity_Bp_NoReward")]
	ActivityBpNoReward = 1204,
	[OriginalName("Chat_In_CD")]
	ChatInCd = 1250,
	[OriginalName("Chat_Not_Friend")]
	ChatNotFriend = 1251,
	[OriginalName("Chat_Error_Param")]
	ChatErrorParam = 1252,
	[OriginalName("Chat_Room_Is_Full")]
	ChatRoomIsFull = 1253,
	[OriginalName("Chat_Emoji_Not_Owned")]
	ChatEmojiNotOwned = 1254,
	[OriginalName("Chat_Is_Banned")]
	ChatIsBanned = 1255,
	[OriginalName("AvatarDecoration_NotExists")]
	AvatarDecorationNotExists = 1300,
	[OriginalName("AvatarDecoration_NotEnough")]
	AvatarDecorationNotEnough = 1301,
	[OriginalName("AvatarDecoration_WearRuleFailed")]
	AvatarDecorationWearRuleFailed = 1302,
	[OriginalName("AvatarDecoration_UnWearFailed")]
	AvatarDecorationUnWearFailed = 1303,
	[OriginalName("AvatarDecoration_WearFailed")]
	AvatarDecorationWearFailed = 1304,
	[OriginalName("AvatarDecoration_NotWear")]
	AvatarDecorationNotWear = 1305,
	[OriginalName("MediaSubscribe_NotExist")]
	MediaSubscribeNotExist = 1350,
	[OriginalName("MediaSubscribe_AlreadyComplete")]
	MediaSubscribeAlreadyComplete = 1351,
	[OriginalName("MediaSubscribe_NotComplete")]
	MediaSubscribeNotComplete = 1352,
	[OriginalName("LevelReward_NotFound")]
	LevelRewardNotFound = 1400,
	[OriginalName("BattleSettlement_TargetHistoryViewProhibited")]
	BattleSettlementTargetHistoryViewProhibited = 1405,
	[OriginalName("CDKey_Expired")]
	CdkeyExpired = 1500,
	[OriginalName("CDKey_Exchanged")]
	CdkeyExchanged = 1501,
	[OriginalName("CDKey_KeyNotExist")]
	CdkeyKeyNotExist = 1502,
	[OriginalName("CDKey_SameGroupExchanged")]
	CdkeySameGroupExchanged = 1503,
	[OriginalName("CDK_NotYetEffective")]
	CdkNotYetEffective = 1504,
	[OriginalName("Week_Month_Card_Cfg_Not_Found")]
	WeekMonthCardCfgNotFound = 1550,
	[OriginalName("Week_Month_Card_Days_Reach_Limited")]
	WeekMonthCardDaysReachLimited = 1551,
	[OriginalName("Anti_Cheat_Check_Fail")]
	AntiCheatCheckFail = 1570,
	[OriginalName("GachaBox_NotExist")]
	GachaBoxNotExist = 1600,
	[OriginalName("GachaBox_NotOpen")]
	GachaBoxNotOpen = 1601,
	[OriginalName("PopUpPackage_NotRunning")]
	PopUpPackageNotRunning = 1650,
	[OriginalName("PopUpPackage_ExceedPurchaseTimes")]
	PopUpPackageExceedPurchaseTimes = 1651,
	[OriginalName("InviteBindTimeLimit")]
	InviteBindTimeLimit = 1700,
	[OriginalName("CannotBindSelfInviteCode")]
	CannotBindSelfInviteCode = 1701,
	[OriginalName("InviteCodeNotExist")]
	InviteCodeNotExist = 1702,
	[OriginalName("UserAlreadyBindInviteCode")]
	UserAlreadyBindInviteCode = 1703,
	[OriginalName("CanNotPresentToYourSelf")]
	CanNotPresentToYourSelf = 1720,
	[OriginalName("SEASON_NOT_OPEN")]
	SeasonNotOpen = 1750,
	[OriginalName("SEASON_REWARD_HAS_GAINED")]
	SeasonRewardHasGained = 1751,
	[OriginalName("SEASON_REWARD_LIMIT")]
	SeasonRewardLimit = 1752,
	[OriginalName("SEASON_TIER_NOT_OPEN")]
	SeasonTierNotOpen = 1753,
	[OriginalName("SEASON_USER_FUNC_NOT_OPEN")]
	SeasonUserFuncNotOpen = 1754,
	[OriginalName("UserNotFound")]
	UserNotFound = 10002,
	[OriginalName("GuessBindZoneNotRegister")]
	GuessBindZoneNotRegister = 20000,
	[OriginalName("GuessBindSignError")]
	GuessBindSignError = 20001,
	[OriginalName("GuessBindNewAccountHasRegister")]
	GuessBindNewAccountHasRegister = 20002,
	[OriginalName("UserZoneOpenIdNil")]
	UserZoneOpenIdNil = 20010,
	[OriginalName("UserZonePlatformIdNil")]
	UserZonePlatformIdNil = 20011,
	[OriginalName("UserZoneRawQueryTooLong")]
	UserZoneRawQueryTooLong = 20012,
	[OriginalName("UserZoneTimeStampError")]
	UserZoneTimeStampError = 20013,
	[OriginalName("CountryNotExist")]
	CountryNotExist = 30001,
	[OriginalName("ErrorMax")]
	ErrorMax = 9999999
}
