using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public enum MSG_ID
{
	[OriginalName("MSG_NONE")]
	MsgNone = 0,
	[OriginalName("MSG_Min")]
	MsgMin = 1000,
	[OriginalName("MSG_Max")]
	MsgMax = 199999,
	[OriginalName("MSG_CS_DevLogin")]
	MsgCsDevLogin = 1001,
	[OriginalName("MSG_CS_Login")]
	MsgCsLogin = 1002,
	[OriginalName("MSG_SC_Login")]
	MsgScLogin = 1003,
	[OriginalName("MSG_CS_Register")]
	MsgCsRegister = 1004,
	[OriginalName("MSG_SC_Register")]
	MsgScRegister = 1005,
	[OriginalName("MSG_SC_Logout")]
	MsgScLogout = 1006,
	[OriginalName("MSG_CS_HeartBeat")]
	MsgCsHeartBeat = 1007,
	[OriginalName("MSG_SC_HeartBeat")]
	MsgScHeartBeat = 1008,
	[OriginalName("MSG_CS_GuessLogin")]
	MsgCsGuessLogin = 1009,
	[OriginalName("MSG_CS_AccountCheck")]
	MsgCsAccountCheck = 1010,
	[OriginalName("MSG_SC_AccountCheck")]
	MsgScAccountCheck = 1011,
	[OriginalName("MSG_CS_GuestBind")]
	MsgCsGuestBind = 1012,
	[OriginalName("MSG_SC_GuestBind")]
	MsgScGuestBind = 1013,
	[OriginalName("MSG_CS_GMCommand")]
	MsgCsGmcommand = 1113,
	[OriginalName("MSG_SC_GMCommand")]
	MsgScGmcommand = 1114,
	[OriginalName("MSG_SC_GMNotifyServerTime")]
	MsgScGmnotifyServerTime = 1115,
	[OriginalName("MSG_SC_UrgentNotice")]
	MsgScUrgentNotice = 1116,
	[OriginalName("MSG_SC_NotifyUpdateNotice")]
	MsgScNotifyUpdateNotice = 1117,
	[OriginalName("MSG_CS_ChangeNickname")]
	MsgCsChangeNickname = 1200,
	[OriginalName("MSG_SC_ChangeNickname")]
	MsgScChangeNickname = 1201,
	[OriginalName("MSG_CS_UserBase")]
	MsgCsUserBase = 1204,
	[OriginalName("MSG_SC_UserBase")]
	MsgScUserBase = 1205,
	[OriginalName("MSG_SC_UpdateUserBaseNotify")]
	MsgScUpdateUserBaseNotify = 1206,
	[OriginalName("MSG_CS_ChangeSignature")]
	MsgCsChangeSignature = 1207,
	[OriginalName("MSG_SC_ChangeSignature")]
	MsgScChangeSignature = 1208,
	[OriginalName("MSG_SC_UserLevelUp")]
	MsgScUserLevelUp = 1209,
	[OriginalName("MSG_SC_UserAddExp")]
	MsgScUserAddExp = 1210,
	[OriginalName("MSG_SC_NotifyDailyReset")]
	MsgScNotifyDailyReset = 1211,
	[OriginalName("MSG_SC_NotifyUserBaseInfo")]
	MsgScNotifyUserBaseInfo = 1212,
	[OriginalName("MSG_CS_GainLevelReward")]
	MsgCsGainLevelReward = 1213,
	[OriginalName("MSG_SC_GainLevelReward")]
	MsgScGainLevelReward = 1214,
	[OriginalName("MSG_SC_LevelRewardInfo")]
	MsgScLevelRewardInfo = 1215,
	[OriginalName("MSG_SC_CommonErrorCodeTips")]
	MsgScCommonErrorCodeTips = 1216,
	[OriginalName("MSG_CS_ItemUse")]
	MsgCsItemUse = 2100,
	[OriginalName("MSG_SC_ItemUse")]
	MsgScItemUse = 2101,
	[OriginalName("MSG_CS_ReadItems")]
	MsgCsReadItems = 2102,
	[OriginalName("MSG_SC_ReadItems")]
	MsgScReadItems = 2103,
	[OriginalName("MSG_SC_ItemUpdateNotify")]
	MsgScItemUpdateNotify = 2105,
	[OriginalName("MSG_SC_ItemLoginDataNotify")]
	MsgScItemLoginDataNotify = 2106,
	[OriginalName("MSG_CS_LockOrUnlockItem")]
	MsgCsLockOrUnlockItem = 2107,
	[OriginalName("MSG_SC_LockOrUnlockItem")]
	MsgScLockOrUnlockItem = 2108,
	[OriginalName("MSG_SC_NotifyExpireItem")]
	MsgScNotifyExpireItem = 2109,
	[OriginalName("MSG_SC_NotifyRewardCbsItem")]
	MsgScNotifyRewardCbsItem = 2110,
	[OriginalName("MSG_CS_ExchangeItem")]
	MsgCsExchangeItem = 2111,
	[OriginalName("MSG_SC_ExchangeItem")]
	MsgScExchangeItem = 2112,
	[OriginalName("MSG_SC_ParamNotify")]
	MsgScParamNotify = 2130,
	[OriginalName("MSG_SC_ParamLoginDataNotify")]
	MsgScParamLoginDataNotify = 2131,
	[OriginalName("MSG_CS_ParamGet")]
	MsgCsParamGet = 2132,
	[OriginalName("MSG_SC_ParamGet")]
	MsgScParamGet = 2133,
	[OriginalName("MSG_SC_SyncUserDecoration")]
	MsgScSyncUserDecoration = 2200,
	[OriginalName("MSG_SC_DecorationNotify")]
	MsgScDecorationNotify = 2201,
	[OriginalName("MSG_CS_ApplyDecoration")]
	MsgCsApplyDecoration = 2202,
	[OriginalName("MSG_SC_ApplyDecoration")]
	MsgScApplyDecoration = 2203,
	[OriginalName("MSG_CS_UpdateUserShowing")]
	MsgCsUpdateUserShowing = 2204,
	[OriginalName("MSG_SC_UpdateUserShowing")]
	MsgScUpdateUserShowing = 2205,
	[OriginalName("MSG_CS_LookDecoration")]
	MsgCsLookDecoration = 2206,
	[OriginalName("MSG_SC_NotifyExpireDecoration")]
	MsgScNotifyExpireDecoration = 2207,
	[OriginalName("MSG_CS_TakeOnRoleSkinShow")]
	MsgCsTakeOnRoleSkinShow = 2208,
	[OriginalName("MSG_SC_TakeOnRoleSkinShow")]
	MsgScTakeOnRoleSkinShow = 2209,
	[OriginalName("MSG_CS_PlayDecoration")]
	MsgCsPlayDecoration = 2210,
	[OriginalName("MSG_SC_PlayPersonalizedGesture")]
	MsgScPlayPersonalizedGesture = 2211,
	[OriginalName("MSG_CS_GainDownloadAllResReward")]
	MsgCsGainDownloadAllResReward = 2212,
	[OriginalName("MSG_SC_GainDownloadAllResReward")]
	MsgScGainDownloadAllResReward = 2213,
	[OriginalName("MSG_CS_PersonalityShowingLike")]
	MsgCsPersonalityShowingLike = 2214,
	[OriginalName("MSG_SC_PersonalityShowingLike")]
	MsgScPersonalityShowingLike = 2215,
	[OriginalName("MSG_CS_Pull_Mail_Request")]
	MsgCsPullMailRequest = 2353,
	[OriginalName("MSG_SC_Pull_Mail_Request")]
	MsgScPullMailRequest = 2354,
	[OriginalName("MSG_CS_Collect_Mail")]
	MsgCsCollectMail = 2355,
	[OriginalName("MSG_SC_Collect_Mail")]
	MsgScCollectMail = 2356,
	[OriginalName("MSG_CS_Read_Mail")]
	MsgCsReadMail = 2357,
	[OriginalName("MSG_SC_Read_Mail")]
	MsgScReadMail = 2358,
	[OriginalName("MSG_CS_Delete_Mail")]
	MsgCsDeleteMail = 2359,
	[OriginalName("MSG_SC_Delete_Mail")]
	MsgScDeleteMail = 2360,
	[OriginalName("MSG_CS_Receive_Reward")]
	MsgCsReceiveReward = 2361,
	[OriginalName("MSG_SC_Receive_Reward")]
	MsgScReceiveReward = 2362,
	[OriginalName("MSG_SC_New_Mail_Notify")]
	MsgScNewMailNotify = 2363,
	[OriginalName("MSG_CS_Delete_All_Mail")]
	MsgCsDeleteAllMail = 2366,
	[OriginalName("MSG_SC_Delete_All_Mail")]
	MsgScDeleteAllMail = 2367,
	[OriginalName("MSG_CS_Receive_All_Reward")]
	MsgCsReceiveAllReward = 2368,
	[OriginalName("MSG_SC_Receive_All_Reward")]
	MsgScReceiveAllReward = 2369,
	[OriginalName("MSG_SC_NotifyTip")]
	MsgScNotifyTip = 2405,
	[OriginalName("MSG_SC_NotifyRoleInfo")]
	MsgScNotifyRoleInfo = 2500,
	[OriginalName("MSG_SC_NotifyALLRoleInfo")]
	MsgScNotifyAllroleInfo = 2501,
	[OriginalName("MSG_CS_RoleGradeUp")]
	MsgCsRoleGradeUp = 2502,
	[OriginalName("MSG_SC_RoleGradeUp")]
	MsgScRoleGradeUp = 2503,
	[OriginalName("MSG_CS_GetRoleBuildPassiveSkillIdList")]
	MsgCsGetRoleBuildPassiveSkillIdList = 2504,
	[OriginalName("MSG_SC_GetRoleBuildPassiveSkillIdList")]
	MsgScGetRoleBuildPassiveSkillIdList = 2505,
	[OriginalName("MSG_SC_NotifyRoleBuildPassiveSkillId")]
	MsgScNotifyRoleBuildPassiveSkillId = 2506,
	[OriginalName("MSG_CS_LookUserRole")]
	MsgCsLookUserRole = 2507,
	[OriginalName("MSG_SC_NotifyExpireRole")]
	MsgScNotifyExpireRole = 2508,
	[OriginalName("MSG_CS_GetGradeReward")]
	MsgCsGetGradeReward = 2509,
	[OriginalName("MSG_SC_GetGradeReward")]
	MsgScGetGradeReward = 2510,
	[OriginalName("MSG_CS_RoleAddAffection")]
	MsgCsRoleAddAffection = 2511,
	[OriginalName("MSG_SC_RoleAddAffection")]
	MsgScRoleAddAffection = 2512,
	[OriginalName("MSG_CS_CreateBattleRoom")]
	MsgCsCreateBattleRoom = 2700,
	[OriginalName("MSG_SC_CreateBattleRoom")]
	MsgScCreateBattleRoom = 2701,
	[OriginalName("MSG_CS_StartBattle")]
	MsgCsStartBattle = 2702,
	[OriginalName("MSG_SC_StartBattle")]
	MsgScStartBattle = 2703,
	[OriginalName("MSG_CS_PrepareBattle")]
	MsgCsPrepareBattle = 2704,
	[OriginalName("MSG_SC_PrepareBattle")]
	MsgScPrepareBattle = 2705,
	[OriginalName("MSG_CS_CancelPrepareBattle")]
	MsgCsCancelPrepareBattle = 2706,
	[OriginalName("MSG_SC_CancelPrepareBattle")]
	MsgScCancelPrepareBattle = 2707,
	[OriginalName("MSG_SC_AllowJoinBattle")]
	MsgScAllowJoinBattle = 2708,
	[OriginalName("MSG_SC_UpdateBattleRoomUsers")]
	MsgScUpdateBattleRoomUsers = 2709,
	[OriginalName("MSG_SC_LoginBattleRoomInfo")]
	MsgScLoginBattleRoomInfo = 2710,
	[OriginalName("MSG_CS_ViewBattleRoom")]
	MsgCsViewBattleRoom = 2711,
	[OriginalName("MSG_SC_ViewBattleRoom")]
	MsgScViewBattleRoom = 2712,
	[OriginalName("MSG_CS_EnterBattleRoom")]
	MsgCsEnterBattleRoom = 2713,
	[OriginalName("MSG_SC_EnterBattleRoom")]
	MsgScEnterBattleRoom = 2714,
	[OriginalName("MSG_CS_LeaveBattleRoom")]
	MsgCsLeaveBattleRoom = 2715,
	[OriginalName("MSG_SC_LeaveBattleRoom")]
	MsgScLeaveBattleRoom = 2716,
	[OriginalName("MSG_SC_UpdateBattleRoom")]
	MsgScUpdateBattleRoom = 2717,
	[OriginalName("MSG_CS_ExchangeRoomPos")]
	MsgCsExchangeRoomPos = 2718,
	[OriginalName("MSG_SC_ExchangeRoomPos")]
	MsgScExchangeRoomPos = 2719,
	[OriginalName("MSG_CS_ConfirmExchangeRoomPos")]
	MsgCsConfirmExchangeRoomPos = 2720,
	[OriginalName("MSG_SC_ConfirmExchangeRoomPos")]
	MsgScConfirmExchangeRoomPos = 2721,
	[OriginalName("MSG_CS_ModifyBattleRoom")]
	MsgCsModifyBattleRoom = 2722,
	[OriginalName("MSG_SC_ModifyBattleRoom")]
	MsgScModifyBattleRoom = 2723,
	[OriginalName("MSG_CS_TickRoomMember")]
	MsgCsTickRoomMember = 2724,
	[OriginalName("MSG_SC_TickRoomMember")]
	MsgScTickRoomMember = 2725,
	[OriginalName("MSG_SC_RoomSettlement")]
	MsgScRoomSettlement = 2726,
	[OriginalName("MSG_CS_SettlementLike")]
	MsgCsSettlementLike = 2727,
	[OriginalName("MSG_SC_SettlementLike")]
	MsgScSettlementLike = 2728,
	[OriginalName("MSG_CS_ExitViewBattleRoom")]
	MsgCsExitViewBattleRoom = 2729,
	[OriginalName("MSG_SC_RemoveViewBattleRoom")]
	MsgScRemoveViewBattleRoom = 2730,
	[OriginalName("MSG_SC_UpdateViewBattleRoom")]
	MsgScUpdateViewBattleRoom = 2731,
	[OriginalName("MSG_CS_ReqLoginMsg")]
	MsgCsReqLoginMsg = 2732,
	[OriginalName("MSG_SC_NotifyUpdateClientLog")]
	MsgScNotifyUpdateClientLog = 2733,
	[OriginalName("MSG_CS_AllotRobot")]
	MsgCsAllotRobot = 2734,
	[OriginalName("MSG_SC_AllotRobot")]
	MsgScAllotRobot = 2735,
	[OriginalName("MSG_CS_RemoveAllotRobot")]
	MsgCsRemoveAllotRobot = 2736,
	[OriginalName("MSG_SC_RemoveAllotRobot")]
	MsgScRemoveAllotRobot = 2737,
	[OriginalName("MSG_CS_PassModeGuide")]
	MsgCsPassModeGuide = 2738,
	[OriginalName("MSG_CS_QueryPerformanceHistory")]
	MsgCsQueryPerformanceHistory = 2739,
	[OriginalName("MSG_SC_QueryPerformanceHistory")]
	MsgScQueryPerformanceHistory = 2740,
	[OriginalName("MSG_CS_QuerySettlementDetail")]
	MsgCsQuerySettlementDetail = 2741,
	[OriginalName("MSG_SC_QuerySettlementDetail")]
	MsgScQuerySettlementDetail = 2742,
	[OriginalName("MSG_CS_BattleSettleProhibitedView")]
	MsgCsBattleSettleProhibitedView = 2743,
	[OriginalName("MSG_SC_BattleSettleProhibitedView")]
	MsgScBattleSettleProhibitedView = 2744,
	[OriginalName("MSG_CS_EnterOfflineMode")]
	MsgCsEnterOfflineMode = 2745,
	[OriginalName("MSG_SC_EnterOfflineMode")]
	MsgScEnterOfflineMode = 2746,
	[OriginalName("MSG_CS_ExitOfflineMode")]
	MsgCsExitOfflineMode = 2747,
	[OriginalName("MSG_SC_SpectatorsRoomSettlement")]
	MsgScSpectatorsRoomSettlement = 2748,
	[OriginalName("MSG_CS_SetUserPowerLevel")]
	MsgCsSetUserPowerLevel = 2749,
	[OriginalName("MSG_SC_SetUserPowerLevel")]
	MsgScSetUserPowerLevel = 2750,
	[OriginalName("MSG_CS_UpdateUserDownloadMap")]
	MsgCsUpdateUserDownloadMap = 2751,
	[OriginalName("MSG_CS_CreateRobotBattleRoom")]
	MsgCsCreateRobotBattleRoom = 2752,
	[OriginalName("MSG_SC_CreateRobotBattleRoom")]
	MsgScCreateRobotBattleRoom = 2753,
	[OriginalName("MSG_SC_DownloadLobbyRes")]
	MsgScDownloadLobbyRes = 2754,
	[OriginalName("MSG_SC_BattleBanPickRoom")]
	MsgScBattleBanPickRoom = 2760,
	[OriginalName("MSG_SC_UpdateUserBanPickInfo")]
	MsgScUpdateUserBanPickInfo = 2761,
	[OriginalName("MSG_SC_ReadyToEnterGame")]
	MsgScReadyToEnterGame = 2762,
	[OriginalName("MSG_CS_PickBattleRole")]
	MsgCsPickBattleRole = 2763,
	[OriginalName("MSG_SC_PickBattleRole")]
	MsgScPickBattleRole = 2764,
	[OriginalName("MSG_CS_SaveSetting")]
	MsgCsSaveSetting = 2800,
	[OriginalName("MSG_SC_SaveSetting")]
	MsgScSaveSetting = 2801,
	[OriginalName("MSG_SC_SettingLoginData")]
	MsgScSettingLoginData = 2802,
	[OriginalName("MSG_SC_TroopLoginDataNotify")]
	MsgScTroopLoginDataNotify = 2820,
	[OriginalName("MSG_CS_ReplaceTroopMember")]
	MsgCsReplaceTroopMember = 2821,
	[OriginalName("MSG_SC_ReplaceTroopMember")]
	MsgScReplaceTroopMember = 2822,
	[OriginalName("MSG_SC_UpdateTroopData")]
	MsgScUpdateTroopData = 2823,
	[OriginalName("MSG_CS_RenameTroop")]
	MsgCsRenameTroop = 2824,
	[OriginalName("MSG_SC_RenameTroop")]
	MsgScRenameTroop = 2825,
	[OriginalName("MSG_CS_TroopOut")]
	MsgCsTroopOut = 2826,
	[OriginalName("MSG_SC_TroopOut")]
	MsgScTroopOut = 2827,
	[OriginalName("MSG_CS_BuyProduct")]
	MsgCsBuyProduct = 2900,
	[OriginalName("MSG_SC_BuyProduct")]
	MsgScBuyProduct = 2901,
	[OriginalName("MSG_CS_RefreshProduct")]
	MsgCsRefreshProduct = 2902,
	[OriginalName("MSG_SC_RefreshProduct")]
	MsgScRefreshProduct = 2903,
	[OriginalName("MSG_CS_RequestShopInfo")]
	MsgCsRequestShopInfo = 2904,
	[OriginalName("MSG_SC_RequestShopInfo")]
	MsgScRequestShopInfo = 2905,
	[OriginalName("MSG_CS_RefreshShop")]
	MsgCsRefreshShop = 2906,
	[OriginalName("MSG_SC_RefreshShop")]
	MsgScRefreshShop = 2907,
	[OriginalName("MSG_SC_NotifyAllShopId")]
	MsgScNotifyAllShopId = 2908,
	[OriginalName("MSG_SC_NotifyAddShopId")]
	MsgScNotifyAddShopId = 2909,
	[OriginalName("MSG_SC_NotifyDelShopId")]
	MsgScNotifyDelShopId = 2910,
	[OriginalName("MSG_SC_NotifyNewShopProduct")]
	MsgScNotifyNewShopProduct = 2911,
	[OriginalName("MSG_CS_LookShopProductInfo")]
	MsgCsLookShopProductInfo = 2912,
	[OriginalName("MSG_SC_LoginNotifyShopInfo")]
	MsgScLoginNotifyShopInfo = 2931,
	[OriginalName("MSG_CS_LoginNotifyShopInfo")]
	MsgCsLoginNotifyShopInfo = 2932,
	[OriginalName("MSG_SC_NotifyALLShop")]
	MsgScNotifyAllshop = 2933,
	[OriginalName("MSG_SC_NotifyShop")]
	MsgScNotifyShop = 2934,
	[OriginalName("MSG_SC_NotifyShopProduct")]
	MsgScNotifyShopProduct = 2935,
	[OriginalName("MSG_SC_NotifyTimerTreasureChest")]
	MsgScNotifyTimerTreasureChest = 2950,
	[OriginalName("MSG_CS_GetTimeTreasureReward")]
	MsgCsGetTimeTreasureReward = 2953,
	[OriginalName("MSG_SC_GetTimeTreasureReward")]
	MsgScGetTimeTreasureReward = 2954,
	[OriginalName("MSG_SC_NotifyTemporaryTimeTreasureId")]
	MsgScNotifyTemporaryTimeTreasureId = 2955,
	[OriginalName("MSG_CS_GetTemporaryTimeTreasureReward")]
	MsgCsGetTemporaryTimeTreasureReward = 2956,
	[OriginalName("MSG_CS_UnlockTimeTreasureSlot")]
	MsgCsUnlockTimeTreasureSlot = 2957,
	[OriginalName("MSG_SC_UnlockTimeTreasureSlot")]
	MsgScUnlockTimeTreasureSlot = 2958,
	[OriginalName("MSG_SC_NotifyTimeTreasureSlotTreasureId")]
	MsgScNotifyTimeTreasureSlotTreasureId = 2959,
	[OriginalName("MSG_SC_GetTemporaryTimeTreasure")]
	MsgScGetTemporaryTimeTreasure = 2960,
	[OriginalName("MSG_CS_SetTreasureSlotStartTime")]
	MsgCsSetTreasureSlotStartTime = 2961,
	[OriginalName("MSG_SC_SetTreasureSlotStartTime")]
	MsgScSetTreasureSlotStartTime = 2962,
	[OriginalName("MSG_CS_NextUnlockTimeTreasureSlot")]
	MsgCsNextUnlockTimeTreasureSlot = 2963,
	[OriginalName("MSG_SC_NextUnlockTimeTreasureSlot")]
	MsgScNextUnlockTimeTreasureSlot = 2964,
	[OriginalName("MSG_CS_UseTimeTreasureQuicken")]
	MsgCsUseTimeTreasureQuicken = 2965,
	[OriginalName("MSG_SC_UseTimeTreasureQuicken")]
	MsgScUseTimeTreasureQuicken = 2966,
	[OriginalName("MSG_CS_AbandonTemporaryTimeTreasure")]
	MsgCsAbandonTemporaryTimeTreasure = 2967,
	[OriginalName("MSG_SC_AbandonTemporaryTimeTreasure")]
	MsgScAbandonTemporaryTimeTreasure = 2968,
	[OriginalName("MSG_CS_GetUserSkin")]
	MsgCsGetUserSkin = 3000,
	[OriginalName("MSG_SC_GetUserSkin")]
	MsgScGetUserSkin = 3001,
	[OriginalName("MSG_SC_NotifyRoleSkin")]
	MsgScNotifyRoleSkin = 3002,
	[OriginalName("MSG_SC_NotifyWeaponSkin")]
	MsgScNotifyWeaponSkin = 3003,
	[OriginalName("MSG_CS_LookRoleSkin")]
	MsgCsLookRoleSkin = 3004,
	[OriginalName("MSG_CS_LookWeaponSkin")]
	MsgCsLookWeaponSkin = 3005,
	[OriginalName("MSG_CS_SwitchRoleSkin")]
	MsgCsSwitchRoleSkin = 3006,
	[OriginalName("MSG_SC_SwitchRoleSkin")]
	MsgScSwitchRoleSkin = 3007,
	[OriginalName("MSG_CS_SwitchWeaponSkin")]
	MsgCsSwitchWeaponSkin = 3008,
	[OriginalName("MSG_SC_SwitchWeaponSkin")]
	MsgScSwitchWeaponSkin = 3009,
	[OriginalName("MSG_SC_NotifyVariantWeaponSkin")]
	MsgScNotifyVariantWeaponSkin = 3010,
	[OriginalName("MSG_CS_ChoiceVariantWeaponSkin")]
	MsgCsChoiceVariantWeaponSkin = 3011,
	[OriginalName("MSG_SC_ChoiceVariantWeaponSkin")]
	MsgScChoiceVariantWeaponSkin = 3012,
	[OriginalName("MSG_CS_UseVariantWeaponSkin")]
	MsgCsUseVariantWeaponSkin = 3013,
	[OriginalName("MSG_SC_UseVariantWeaponSkin")]
	MsgScUseVariantWeaponSkin = 3014,
	[OriginalName("MSG_CS_WeaponSkinSynthesis")]
	MsgCsWeaponSkinSynthesis = 3015,
	[OriginalName("MSG_SC_WeaponSkinSynthesis")]
	MsgScWeaponSkinSynthesis = 3016,
	[OriginalName("MSG_SC_NotifyExpireSkin")]
	MsgScNotifyExpireSkin = 3017,
	[OriginalName("MSG_CS_RoleSkinSetBreaking")]
	MsgCsRoleSkinSetBreaking = 3018,
	[OriginalName("MSG_SC_RoleSkinSetBreaking")]
	MsgScRoleSkinSetBreaking = 3019,
	[OriginalName("MSG_CS_EquipTrailingEffect")]
	MsgCsEquipTrailingEffect = 3020,
	[OriginalName("MSG_SC_EquipTrailingEffect")]
	MsgScEquipTrailingEffect = 3021,
	[OriginalName("MSG_CS_UnequipTrailingEffect")]
	MsgCsUnequipTrailingEffect = 3022,
	[OriginalName("MSG_SC_UnequipTrailingEffect")]
	MsgScUnequipTrailingEffect = 3023,
	[OriginalName("MSG_SC_NotifyTrailingEffect")]
	MsgScNotifyTrailingEffect = 3024,
	[OriginalName("MSG_CS_LookTrailingEffect")]
	MsgCsLookTrailingEffect = 3025,
	[OriginalName("MSG_CS_ApplyFriend")]
	MsgCsApplyFriend = 3100,
	[OriginalName("MSG_SC_ApplyFriend")]
	MsgScApplyFriend = 3101,
	[OriginalName("MSG_CS_DealFriendApplication")]
	MsgCsDealFriendApplication = 3102,
	[OriginalName("MSG_SC_DealFriendApplication")]
	MsgScDealFriendApplication = 3103,
	[OriginalName("MSG_CS_DelFriend")]
	MsgCsDelFriend = 3104,
	[OriginalName("MSG_SC_DelFriend")]
	MsgScDelFriend = 3105,
	[OriginalName("MSG_SC_UpdateFriendBaseInfo")]
	MsgScUpdateFriendBaseInfo = 3106,
	[OriginalName("MSG_SC_FriendInfo")]
	MsgScFriendInfo = 3107,
	[OriginalName("MSG_SC_PendingApplications")]
	MsgScPendingApplications = 3108,
	[OriginalName("MSG_CS_RecommendFriends")]
	MsgCsRecommendFriends = 3109,
	[OriginalName("MSG_CS_InviteFriendToTeam")]
	MsgCsInviteFriendToTeam = 3110,
	[OriginalName("MSG_SC_InviteFriendToTeam")]
	MsgScInviteFriendToTeam = 3111,
	[OriginalName("MSG_SC_ReceiveTeamInvitation")]
	MsgScReceiveTeamInvitation = 3112,
	[OriginalName("MSG_CS_DealReceiveTeamInvitation")]
	MsgCsDealReceiveTeamInvitation = 3113,
	[OriginalName("MSG_SC_DealReceiveTeamInvitation")]
	MsgScDealReceiveTeamInvitation = 3114,
	[OriginalName("MSG_CS_BlackFriend")]
	MsgCsBlackFriend = 3115,
	[OriginalName("MSG_SC_BlackFriend")]
	MsgScBlackFriend = 3116,
	[OriginalName("MSG_CS_ViewFriend")]
	MsgCsViewFriend = 3117,
	[OriginalName("MSG_SC_ViewFriend")]
	MsgScViewFriend = 3118,
	[OriginalName("MSG_CS_DeleteBlackFriend")]
	MsgCsDeleteBlackFriend = 3119,
	[OriginalName("MSG_SC_DeleteBlackFriend")]
	MsgScDeleteBlackFriend = 3120,
	[OriginalName("MSG_SC_UpdateFriendOnlineState")]
	MsgScUpdateFriendOnlineState = 3121,
	[OriginalName("MSG_CS_SearchFriend")]
	MsgCsSearchFriend = 3122,
	[OriginalName("MSG_SC_SearchFriend")]
	MsgScSearchFriend = 3123,
	[OriginalName("MSG_CS_DealAllFriendApplication")]
	MsgCsDealAllFriendApplication = 3124,
	[OriginalName("MSG_SC_FriendViewListNew")]
	MsgScFriendViewListNew = 3125,
	[OriginalName("MSG_CS_InviteFriend")]
	MsgCsInviteFriend = 3126,
	[OriginalName("MSG_SC_InviteFriend")]
	MsgScInviteFriend = 3127,
	[OriginalName("MSG_SC_ReceiveInvitation")]
	MsgScReceiveInvitation = 3128,
	[OriginalName("MSG_CS_DealReceiveInvitation")]
	MsgCsDealReceiveInvitation = 3129,
	[OriginalName("MSG_SC_DealReceiveInvitation")]
	MsgScDealReceiveInvitation = 3130,
	[OriginalName("MSG_CS_FuzzySearchFriend")]
	MsgCsFuzzySearchFriend = 3131,
	[OriginalName("MSG_SC_FuzzySearchFriend")]
	MsgScFuzzySearchFriend = 3132,
	[OriginalName("MSG_CS_CreateMatchTeam")]
	MsgCsCreateMatchTeam = 3200,
	[OriginalName("MSG_SC_CreateMatchTeam")]
	MsgScCreateMatchTeam = 3201,
	[OriginalName("MSG_CS_CancelMatch")]
	MsgCsCancelMatch = 3202,
	[OriginalName("MSG_SC_CancelMatch")]
	MsgScCancelMatch = 3203,
	[OriginalName("MSG_CS_ModifyMatchTeam")]
	MsgCsModifyMatchTeam = 3204,
	[OriginalName("MSG_SC_ModifyMatchTeam")]
	MsgScModifyMatchTeam = 3205,
	[OriginalName("MSG_CS_PrepareTeam")]
	MsgCsPrepareTeam = 3206,
	[OriginalName("MSG_SC_PrepareTeam")]
	MsgScPrepareTeam = 3207,
	[OriginalName("MSG_SC_LoginMatchTeamInfo")]
	MsgScLoginMatchTeamInfo = 3208,
	[OriginalName("MSG_SC_UpdateMatchTeam")]
	MsgScUpdateMatchTeam = 3209,
	[OriginalName("MSG_SC_AddMatchTeamUser")]
	MsgScAddMatchTeamUser = 3210,
	[OriginalName("MSG_SC_RemoveMatchTeamUser")]
	MsgScRemoveMatchTeamUser = 3211,
	[OriginalName("MSG_CS_LeaveMatchTeam")]
	MsgCsLeaveMatchTeam = 3212,
	[OriginalName("MSG_SC_LeaveMatchTeam")]
	MsgScLeaveMatchTeam = 3213,
	[OriginalName("MSG_CS_TickTeamMember")]
	MsgCsTickTeamMember = 3214,
	[OriginalName("MSG_SC_TickTeamMember")]
	MsgScTickTeamMember = 3215,
	[OriginalName("MSG_CS_EnterMatchTeam")]
	MsgCsEnterMatchTeam = 3216,
	[OriginalName("MSG_SC_EnterMatchTeam")]
	MsgScEnterMatchTeam = 3217,
	[OriginalName("MSG_SC_UpdateMatchTeamUserState")]
	MsgScUpdateMatchTeamUserState = 3218,
	[OriginalName("MSG_SC_MatchResult")]
	MsgScMatchResult = 3219,
	[OriginalName("MSG_CS_StartMatch")]
	MsgCsStartMatch = 3220,
	[OriginalName("MSG_SC_StartMatch")]
	MsgScStartMatch = 3221,
	[OriginalName("MSG_CS_ExitViewPublishTeam")]
	MsgCsExitViewPublishTeam = 3222,
	[OriginalName("MSG_CS_GetPublishTeam")]
	MsgCsGetPublishTeam = 3223,
	[OriginalName("MSG_SC_GetPublishTeam")]
	MsgScGetPublishTeam = 3224,
	[OriginalName("MSG_SC_UpdateViewPublishTeam")]
	MsgScUpdateViewPublishTeam = 3225,
	[OriginalName("MSG_SC_DelViewPublishTeam")]
	MsgScDelViewPublishTeam = 3226,
	[OriginalName("MSG_CS_PublishTeam")]
	MsgCsPublishTeam = 3227,
	[OriginalName("MSG_SC_PublishTeam")]
	MsgScPublishTeam = 3228,
	[OriginalName("MSG_CS_PullOffTeam")]
	MsgCsPullOffTeam = 3229,
	[OriginalName("MSG_SC_PullOffTeam")]
	MsgScPullOffTeam = 3230,
	[OriginalName("MSG_CS_EnterTeamRecruitment")]
	MsgCsEnterTeamRecruitment = 3231,
	[OriginalName("MSG_CS_DsaPingServerList")]
	MsgCsDsaPingServerList = 3232,
	[OriginalName("MSG_SC_DsaPingServerList")]
	MsgScDsaPingServerList = 3233,
	[OriginalName("MSG_SC_NotifySignRewardList")]
	MsgScNotifySignRewardList = 3300,
	[OriginalName("MSG_CS_GetSignReward")]
	MsgCsGetSignReward = 3301,
	[OriginalName("MSG_SC_GetSignReward")]
	MsgScGetSignReward = 3302,
	[OriginalName("MSG_SC_NotifyRechargeSign")]
	MsgScNotifyRechargeSign = 3303,
	[OriginalName("MSG_SC_UserTowers")]
	MsgScUserTowers = 3351,
	[OriginalName("MSG_CS_WorldMainTowerInfo")]
	MsgCsWorldMainTowerInfo = 3352,
	[OriginalName("MSG_SC_WorldMainTowerInfo")]
	MsgScWorldMainTowerInfo = 3353,
	[OriginalName("MSG_SC_UpdateUserTowerLayer")]
	MsgScUpdateUserTowerLayer = 3354,
	[OriginalName("MSG_CS_GainTowerFloorFirstReward")]
	MsgCsGainTowerFloorFirstReward = 3355,
	[OriginalName("MSG_SC_GainTowerFloorFirstReward")]
	MsgScGainTowerFloorFirstReward = 3356,
	[OriginalName("MSG_CS_GainMainTowerFirstReward")]
	MsgCsGainMainTowerFirstReward = 3357,
	[OriginalName("MSG_SC_GainMainTowerFirstReward")]
	MsgScGainMainTowerFirstReward = 3358,
	[OriginalName("MSG_CS_GainDailyMainTowerReward")]
	MsgCsGainDailyMainTowerReward = 3359,
	[OriginalName("MSG_SC_GainDailyMainTowerReward")]
	MsgScGainDailyMainTowerReward = 3360,
	[OriginalName("MSG_CS_UserTowers")]
	MsgCsUserTowers = 3362,
	[OriginalName("MSG_SC_NotifyAchievementList")]
	MsgScNotifyAchievementList = 3400,
	[OriginalName("MSG_CS_LookAchievementList")]
	MsgCsLookAchievementList = 3403,
	[OriginalName("MSG_SC_LookAchievementList")]
	MsgScLookAchievementList = 3402,
	[OriginalName("MSG_CS_GetAchievementReward")]
	MsgCsGetAchievementReward = 3405,
	[OriginalName("MSG_SC_GetAchievementReward")]
	MsgScGetAchievementReward = 3401,
	[OriginalName("MSG_CS_GetBattlePassInfo")]
	MsgCsGetBattlePassInfo = 3450,
	[OriginalName("MSG_SC_GetBattlePassInfo")]
	MsgScGetBattlePassInfo = 3451,
	[OriginalName("MSG_CS_GetBattlePassTask")]
	MsgCsGetBattlePassTask = 3452,
	[OriginalName("MSG_SC_GetBattlePassTask")]
	MsgScGetBattlePassTask = 3453,
	[OriginalName("MSG_SC_NotifyBattlePass")]
	MsgScNotifyBattlePass = 3454,
	[OriginalName("MSG_CS_BattlePassReward")]
	MsgCsBattlePassReward = 3455,
	[OriginalName("MSG_SC_BattlePassReward")]
	MsgScBattlePassReward = 3456,
	[OriginalName("MSG_CS_BattlePassAllReward")]
	MsgCsBattlePassAllReward = 3457,
	[OriginalName("MSG_SC_BattlePassAllReward")]
	MsgScBattlePassAllReward = 3458,
	[OriginalName("MSG_CS_BattlePassBuy")]
	MsgCsBattlePassBuy = 3459,
	[OriginalName("MSG_SC_BattlePassBuy")]
	MsgScBattlePassBuy = 3460,
	[OriginalName("MSG_CS_BattlePassBuyLevel")]
	MsgCsBattlePassBuyLevel = 3461,
	[OriginalName("MSG_SC_BattlePassBuyLevel")]
	MsgScBattlePassBuyLevel = 3462,
	[OriginalName("MSG_CS_GetRank")]
	MsgCsGetRank = 3500,
	[OriginalName("MSG_SC_GetRank")]
	MsgScGetRank = 3501,
	[OriginalName("MSG_CS_GetHistoryRank")]
	MsgCsGetHistoryRank = 3502,
	[OriginalName("MSG_SC_GetHistoryRank")]
	MsgScGetHistoryRank = 3503,
	[OriginalName("MSG_CS_Friend_Chat_Send_Msg")]
	MsgCsFriendChatSendMsg = 3550,
	[OriginalName("MSG_SC_Friend_Chat_Send_Msg")]
	MsgScFriendChatSendMsg = 3551,
	[OriginalName("MSG_SC_Friend_Chat_Msg_Notify")]
	MsgScFriendChatMsgNotify = 3552,
	[OriginalName("MSG_CS_RoomChatSendMsgReq")]
	MsgCsRoomChatSendMsgReq = 3556,
	[OriginalName("MSG_SC_RoomChatSendMsgRsp")]
	MsgScRoomChatSendMsgRsp = 3557,
	[OriginalName("MSG_SC_RoomChatSendMsgNtf")]
	MsgScRoomChatSendMsgNtf = 3558,
	[OriginalName("MSG_CS_GetChatRoomInfoReq")]
	MsgCsGetChatRoomInfoReq = 3559,
	[OriginalName("MSG_SC_GetChatRoomInfoRsp")]
	MsgScGetChatRoomInfoRsp = 3560,
	[OriginalName("MSG_CS_JoinChatRoomInfoReq")]
	MsgCsJoinChatRoomInfoReq = 3561,
	[OriginalName("MSG_SC_JoinChatRoomInfoRsp")]
	MsgScJoinChatRoomInfoRsp = 3562,
	[OriginalName("MSG_SC_LeaveChatRoomNtf")]
	MsgScLeaveChatRoomNtf = 3563,
	[OriginalName("MSG_SC_ChatBanTimeNtf")]
	MsgScChatBanTimeNtf = 3564,
	[OriginalName("MSG_SC_NotifyAllActivityTable")]
	MsgScNotifyAllActivityTable = 3600,
	[OriginalName("MSG_SC_NotifyActivityTable")]
	MsgScNotifyActivityTable = 3601,
	[OriginalName("MSG_SC_NotifyActivityInfo")]
	MsgScNotifyActivityInfo = 3602,
	[OriginalName("MSG_SC_NotifyActivityTask")]
	MsgScNotifyActivityTask = 3603,
	[OriginalName("MSG_SC_NotifyActivityTaskStatus")]
	MsgScNotifyActivityTaskStatus = 3604,
	[OriginalName("MSG_SC_OnlineActivitiesInfo")]
	MsgScOnlineActivitiesInfo = 3605,
	[OriginalName("MSG_CS_GainOnlineReward")]
	MsgCsGainOnlineReward = 3606,
	[OriginalName("MSG_SC_GainOnlineReward")]
	MsgScGainOnlineReward = 3607,
	[OriginalName("MSG_CS_GetActivityTaskRewardByTaskIdList")]
	MsgCsGetActivityTaskRewardByTaskIdList = 3608,
	[OriginalName("MSG_SC_GetActivityTaskRewardByTaskIdList")]
	MsgScGetActivityTaskRewardByTaskIdList = 3609,
	[OriginalName("MSG_CS_GetActivityTaskRewardByGroupIdList")]
	MsgCsGetActivityTaskRewardByGroupIdList = 3610,
	[OriginalName("MSG_SC_GetActivityTaskRewardByGroupIdList")]
	MsgScGetActivityTaskRewardByGroupIdList = 3611,
	[OriginalName("MSG_CS_GetActivityGroupTaskRewardByActivityId")]
	MsgCsGetActivityGroupTaskRewardByActivityId = 3612,
	[OriginalName("MSG_SC_GetActivityGroupTaskRewardByActivityId")]
	MsgScGetActivityGroupTaskRewardByActivityId = 3613,
	[OriginalName("MSG_SC_NotifyAllActivityInfo")]
	MsgScNotifyAllActivityInfo = 3614,
	[OriginalName("MSG_SC_WeekMonthCardInfoNotify")]
	MsgScWeekMonthCardInfoNotify = 3616,
	[OriginalName("MSG_SC_WeekMonthCardInstantlyRewardNotify")]
	MsgScWeekMonthCardInstantlyRewardNotify = 3617,
	[OriginalName("MSG_SC_WeekMonthCardDailyRewardNotify")]
	MsgScWeekMonthCardDailyRewardNotify = 3618,
	[OriginalName("MSG_CS_SetWeekMonthCardInfo")]
	MsgCsSetWeekMonthCardInfo = 3619,
	[OriginalName("MSG_SC_SetWeekMonthCardInfo")]
	MsgScSetWeekMonthCardInfo = 3620,
	[OriginalName("MSG_CS_LookActivityRedPoint")]
	MsgCsLookActivityRedPoint = 3621,
	[OriginalName("MSG_CS_RechargeRebate")]
	MsgCsRechargeRebate = 3622,
	[OriginalName("MSG_SC_RechargeRebate")]
	MsgScRechargeRebate = 3623,
	[OriginalName("MSG_CS_LookActivityShow")]
	MsgCsLookActivityShow = 3624,
	[OriginalName("MSG_SC_NotifyAllMission")]
	MsgScNotifyAllMission = 3700,
	[OriginalName("MSG_SC_NotifyMissions")]
	MsgScNotifyMissions = 3701,
	[OriginalName("MSG_SC_FunctionsNotify")]
	MsgScFunctionsNotify = 3800,
	[OriginalName("MSG_SC_FunctionNotOpen")]
	MsgScFunctionNotOpen = 3801,
	[OriginalName("MSG_SC_NotifyGmClosedFunctions")]
	MsgScNotifyGmClosedFunctions = 3802,
	[OriginalName("MSG_CS_FunctionOpenTipped")]
	MsgCsFunctionOpenTipped = 3803,
	[OriginalName("MSG_SC_FunctionOpenTipped")]
	MsgScFunctionOpenTipped = 3804,
	[OriginalName("MSG_SC_NotifyAllLotteryTable")]
	MsgScNotifyAllLotteryTable = 3900,
	[OriginalName("MSG_SC_NotifyLotteryTable")]
	MsgScNotifyLotteryTable = 3901,
	[OriginalName("MSG_CS_DrawLotteryTable")]
	MsgCsDrawLotteryTable = 3902,
	[OriginalName("MSG_SC_DrawLotteryTable")]
	MsgScDrawLotteryTable = 3903,
	[OriginalName("MSG_SC_CloseLotteryTable")]
	MsgScCloseLotteryTable = 3904,
	[OriginalName("MSG_CS_ResetLotteryTable")]
	MsgCsResetLotteryTable = 3905,
	[OriginalName("MSG_SC_ResetLotteryTable")]
	MsgScResetLotteryTable = 3906,
	[OriginalName("MSG_CS_OpenLotteryTable")]
	MsgCsOpenLotteryTable = 3907,
	[OriginalName("MSG_SC_OpenLotteryTable")]
	MsgScOpenLotteryTable = 3908,
	[OriginalName("MSG_CS_CollectLotteryTableReward")]
	MsgCsCollectLotteryTableReward = 3909,
	[OriginalName("MSG_SC_CollectLotteryTableReward")]
	MsgScCollectLotteryTableReward = 3910,
	[OriginalName("MSG_CS_ProgressLotteryTableReward")]
	MsgCsProgressLotteryTableReward = 3911,
	[OriginalName("MSG_SC_ProgressLotteryTableReward")]
	MsgScProgressLotteryTableReward = 3912,
	[OriginalName("MSG_SC_ActivityBpLoginInfo")]
	MsgScActivityBpLoginInfo = 3950,
	[OriginalName("MSG_SC_UpdateActivityBp")]
	MsgScUpdateActivityBp = 3951,
	[OriginalName("MSG_CS_BuyBpExp")]
	MsgCsBuyBpExp = 3952,
	[OriginalName("MSG_SC_BuyBpExp")]
	MsgScBuyBpExp = 3953,
	[OriginalName("MSG_CS_GainBpLevelReward")]
	MsgCsGainBpLevelReward = 3954,
	[OriginalName("MSG_SC_GainBpLevelReward")]
	MsgScGainBpLevelReward = 3955,
	[OriginalName("MSG_CS_GainAllBpReward")]
	MsgCsGainAllBpReward = 3956,
	[OriginalName("MSG_SC_GainAllBpReward")]
	MsgScGainAllBpReward = 3957,
	[OriginalName("MSG_CS_UseCdKey")]
	MsgCsUseCdKey = 3970,
	[OriginalName("MSG_SC_UseCdKey")]
	MsgScUseCdKey = 3971,
	[OriginalName("MSG_SC_UserInfinitePoiInfo")]
	MsgScUserInfinitePoiInfo = 3980,
	[OriginalName("MSG_SC_UpdateUserExportLevel")]
	MsgScUpdateUserExportLevel = 3981,
	[OriginalName("MSG_CS_GainExportLevelReward")]
	MsgCsGainExportLevelReward = 3982,
	[OriginalName("MSG_SC_GainExportLevelReward")]
	MsgScGainExportLevelReward = 3983,
	[OriginalName("MSG_SC_NotifyAllAvatarDecoration")]
	MsgScNotifyAllAvatarDecoration = 4000,
	[OriginalName("MSG_SC_NotifyAddAvatarDecoration")]
	MsgScNotifyAddAvatarDecoration = 4001,
	[OriginalName("MSG_CS_WearAvatarDecoration")]
	MsgCsWearAvatarDecoration = 4002,
	[OriginalName("MSG_SC_WearAvatarDecoration")]
	MsgScWearAvatarDecoration = 4003,
	[OriginalName("MSG_CS_UnWearAvatarDecoration")]
	MsgCsUnWearAvatarDecoration = 4004,
	[OriginalName("MSG_SC_UnWearAvatarDecoration")]
	MsgScUnWearAvatarDecoration = 4005,
	[OriginalName("MSG_CS_ReplaceWearAvatarDecoration")]
	MsgCsReplaceWearAvatarDecoration = 4006,
	[OriginalName("MSG_SC_ReplaceWearAvatarDecoration")]
	MsgScReplaceWearAvatarDecoration = 4007,
	[OriginalName("MSG_CS_CancelAvatarDecorationRed")]
	MsgCsCancelAvatarDecorationRed = 4008,
	[OriginalName("MSG_SC_CancelAvatarDecorationRed")]
	MsgScCancelAvatarDecorationRed = 4009,
	[OriginalName("MSG_SC_NotifyExpireAvatarDecoration")]
	MsgScNotifyExpireAvatarDecoration = 4010,
	[OriginalName("MSG_CS_GetSeasonModeInfo")]
	MsgCsGetSeasonModeInfo = 4051,
	[OriginalName("MSG_SC_GetSeasonModeInfo")]
	MsgScGetSeasonModeInfo = 4052,
	[OriginalName("MSG_SC_SeasonModeLoginInfo")]
	MsgScSeasonModeLoginInfo = 4053,
	[OriginalName("MSG_SC_SeasonSettleInfo")]
	MsgScSeasonSettleInfo = 4054,
	[OriginalName("MSG_CS_GainLadderTierReward")]
	MsgCsGainLadderTierReward = 4055,
	[OriginalName("MSG_SC_GainLadderTierReward")]
	MsgScGainLadderTierReward = 4056,
	[OriginalName("MSG_CS_ConfirmSeasonSettlement")]
	MsgCsConfirmSeasonSettlement = 4057,
	[OriginalName("MSG_SC_ConfirmSeasonSettlement")]
	MsgScConfirmSeasonSettlement = 4058,
	[OriginalName("MSG_CS_QueryTargetSeasonStatistic")]
	MsgCsQueryTargetSeasonStatistic = 4059,
	[OriginalName("MSG_SC_QueryTargetSeasonStatistic")]
	MsgScQueryTargetSeasonStatistic = 4060,
	[OriginalName("MSG_CS_QueryRoleSeasonStatistic")]
	MsgCsQueryRoleSeasonStatistic = 4061,
	[OriginalName("MSG_SC_QueryRoleSeasonStatistic")]
	MsgScQueryRoleSeasonStatistic = 4062,
	[OriginalName("MSG_SC_NotifyAllMediaSubscribe")]
	MsgScNotifyAllMediaSubscribe = 4100,
	[OriginalName("MSG_CS_CompleteMediaSubscribe")]
	MsgCsCompleteMediaSubscribe = 4101,
	[OriginalName("MSG_SC_CompleteMediaSubscribe")]
	MsgScCompleteMediaSubscribe = 4102,
	[OriginalName("MSG_CS_GetMediaSubscribeReward")]
	MsgCsGetMediaSubscribeReward = 4103,
	[OriginalName("MSG_SC_GetMediaSubscribeReward")]
	MsgScGetMediaSubscribeReward = 4104,
	[OriginalName("MSG_CS_ReportReq")]
	MsgCsReportReq = 4130,
	[OriginalName("MSG_SC_ReportRsp")]
	MsgScReportRsp = 4131,
	[OriginalName("MSG_CS_AntiCheatReq")]
	MsgCsAntiCheatReq = 4132,
	[OriginalName("MSG_SC_AntiCheatRsp")]
	MsgScAntiCheatRsp = 4133,
	[OriginalName("MSG_CS_SdkPayCheck")]
	MsgCsSdkPayCheck = 4150,
	[OriginalName("MSG_SC_SdkPayCheck")]
	MsgScSdkPayCheck = 4151,
	[OriginalName("MSG_SC_RechargeSuccess")]
	MsgScRechargeSuccess = 4152,
	[OriginalName("MSG_SC_GachaPoolNotify")]
	MsgScGachaPoolNotify = 4160,
	[OriginalName("MSG_CS_GachaBoxDraw")]
	MsgCsGachaBoxDraw = 4161,
	[OriginalName("MSG_SC_GachaBoxDraw")]
	MsgScGachaBoxDraw = 4162,
	[OriginalName("MSG_CS_GachaBoxDrawItem")]
	MsgCsGachaBoxDrawItem = 4163,
	[OriginalName("MSG_SC_GachaBoxDrawItem")]
	MsgScGachaBoxDrawItem = 4164,
	[OriginalName("MSG_SC_NotifyAllPopUpPackage")]
	MsgScNotifyAllPopUpPackage = 4200,
	[OriginalName("MSG_SC_NotifyPopUpPackage")]
	MsgScNotifyPopUpPackage = 4201,
	[OriginalName("MSG_CS_BuyPopUpPackage")]
	MsgCsBuyPopUpPackage = 4202,
	[OriginalName("MSG_SC_BuyPopUpPackage")]
	MsgScBuyPopUpPackage = 4203,
	[OriginalName("MSG_CS_ReadPopUpPackage")]
	MsgCsReadPopUpPackage = 4204,
	[OriginalName("MSG_SC_AllBuffNotify")]
	MsgScAllBuffNotify = 4250,
	[OriginalName("MSG_SC_UpdateBuffNotify")]
	MsgScUpdateBuffNotify = 4251,
	[OriginalName("MSG_CS_BindInviteCode")]
	MsgCsBindInviteCode = 4300,
	[OriginalName("MSG_SC_BindInviteCode")]
	MsgScBindInviteCode = 4301,
	[OriginalName("MSG_SC_InviteCodeNotify")]
	MsgScInviteCodeNotify = 4302,
	[OriginalName("MSG_CS_QueryInviterInfoReq")]
	MsgCsQueryInviterInfoReq = 4303,
	[OriginalName("MSG_SC_QueryInviterInfoRsp")]
	MsgScQueryInviterInfoRsp = 4304,
	[OriginalName("MSG_CS_GainBinderRewardReq")]
	MsgCsGainBinderRewardReq = 4305,
	[OriginalName("MSG_SC_GainBinderRewardRsp")]
	MsgScGainBinderRewardRsp = 4306,
	[OriginalName("MSG_CS_ShareGame")]
	MsgCsShareGame = 4320,
	[OriginalName("MSG_SC_ShareGame")]
	MsgScShareGame = 4321,
	[OriginalName("MSG_CS_PresentCardReq")]
	MsgCsPresentCardReq = 4350,
	[OriginalName("MSG_SC_PresentCardRsp")]
	MsgScPresentCardRsp = 4351,
	[OriginalName("MSG_CS_GetPresentRecordsReq")]
	MsgCsGetPresentRecordsReq = 4352,
	[OriginalName("MSG_SC_GetPresentRecordsRsp")]
	MsgScGetPresentRecordsRsp = 4353,
	[OriginalName("MSG_CS_QueryUserCardInfoReq")]
	MsgCsQueryUserCardInfoReq = 4354,
	[OriginalName("MSG_SC_QueryUserCardInfoRsp")]
	MsgScQueryUserCardInfoRsp = 4355,
	[OriginalName("MSG_SC_UserCardInfoNotify")]
	MsgScUserCardInfoNotify = 4356,
	[OriginalName("MSG_CS_GainCollectCardRewardReq")]
	MsgCsGainCollectCardRewardReq = 4357,
	[OriginalName("MSG_SC_GainCollectCardRewardRsp")]
	MsgScGainCollectCardRewardRsp = 4358,
	[OriginalName("MSG_CS_SetPresentRecordsReq")]
	MsgCsSetPresentRecordsReq = 4359,
	[OriginalName("MSG_SC_SetPresentRecordsRsp")]
	MsgScSetPresentRecordsRsp = 4360,
	[OriginalName("MSG_SC_SyncAllBdUnlock")]
	MsgScSyncAllBdUnlock = 4400,
	[OriginalName("MSG_SC_UpdateBdUnlockLevel")]
	MsgScUpdateBdUnlockLevel = 4401,
	[OriginalName("MSG_SC_NotifyAllActivityBattleLimitDrop")]
	MsgScNotifyAllActivityBattleLimitDrop = 4450,
	[OriginalName("MSG_SC_UserSurvivalInfo")]
	MsgScUserSurvivalInfo = 4501,
	[OriginalName("MSG_SC_NotifyUserReputation")]
	MsgScNotifyUserReputation = 4520,
	[OriginalName("MSG_CS_QueryReputationBehavior")]
	MsgCsQueryReputationBehavior = 4521,
	[OriginalName("MSG_SC_QueryReputationBehavior")]
	MsgScQueryReputationBehavior = 4522,
	[OriginalName("MSG_SC_NotifyReputationBehavior")]
	MsgScNotifyReputationBehavior = 4523,
	[OriginalName("MSG_CS_GainReputationReward")]
	MsgCsGainReputationReward = 4524,
	[OriginalName("MSG_SC_GainReputationReward")]
	MsgScGainReputationReward = 4525,
	[OriginalName("MSG_CS_ReputationBehaviorAppeal")]
	MsgCsReputationBehaviorAppeal = 4526,
	[OriginalName("MSG_SC_ReputationBehaviorAppeal")]
	MsgScReputationBehaviorAppeal = 4527,
	[OriginalName("MSG_CS_ReadReputationBehavior")]
	MsgCsReadReputationBehavior = 4528
}
