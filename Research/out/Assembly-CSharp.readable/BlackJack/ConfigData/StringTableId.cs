using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum StringTableId
{
	[OriginalName("StringTableId_Unknow")]
	StringTableId_Unknow = 0,
	[OriginalName("StringTableId_NoOpen")]
	StringTableId_NoOpen = 1,
	[OriginalName("StringTableId_LevelUpTip")]
	StringTableId_LevelUpTip = 2,
	[OriginalName("StringTableId_StarTurnMax")]
	StringTableId_StarTurnMax = 3,
	[OriginalName("StringTableId_StarDeadMax")]
	StringTableId_StarDeadMax = 4,
	[OriginalName("StringTableId_TurnEnd")]
	StringTableId_TurnEnd = 5,
	[OriginalName("StringTableId_EndBattle")]
	StringTableId_EndBattle = 6,
	[OriginalName("StringTableId_BattleWinText")]
	StringTableId_BattleWinText = 7,
	[OriginalName("StringTableId_ChapterGradeUnder")]
	StringTableId_ChapterGradeUnder = 8,
	[OriginalName("StringTableId_GetItem")]
	StringTableId_GetItem = 9,
	[OriginalName("StringTableId_LevelStory_Text")]
	StringTableId_LevelStory_Text = 10,
	[OriginalName("StringTableId_LevelBattle_Text")]
	StringTableId_LevelBattle_Text = 11,
	[OriginalName("StringTableId_LevelDialog_Text")]
	StringTableId_LevelDialog_Text = 12,
	[OriginalName("StringTableId_LevelSecret_Text")]
	StringTableId_LevelSecret_Text = 13,
	[OriginalName("StringTableId_CharacterComposeSuccess")]
	StringTableId_CharacterComposeSuccess = 14,
	[OriginalName("StringTableId_CharacterStarUpSuccess")]
	StringTableId_CharacterStarUpSuccess = 15,
	[OriginalName("StringTableId_CharacterFullLevel")]
	StringTableId_CharacterFullLevel = 16,
	[OriginalName("StringTableId_EquiptCuirass")]
	StringTableId_EquiptCuirass = 17,
	[OriginalName("StringTableId_EquiptHelmet")]
	StringTableId_EquiptHelmet = 18,
	[OriginalName("StringTableId_EquiptHangings")]
	StringTableId_EquiptHangings = 19,
	[OriginalName("StringTableId_EquiptUtensil")]
	StringTableId_EquiptUtensil = 20,
	[OriginalName("StringTableId_EquiptSuit")]
	StringTableId_EquiptSuit = 21,
	[OriginalName("StringTableId_EquiptFullLevel")]
	StringTableId_EquiptFullLevel = 22,
	[OriginalName("StringTableId_None")]
	StringTableId_None = 23,
	[OriginalName("StringTableId_temporarilyNone")]
	StringTableId_temporarilyNone = 24,
	[OriginalName("StringTableId_ChangeCrystalToTicketTip")]
	StringTableId_ChangeCrystalToTicketTip = 25,
	[OriginalName("StringTableId_CharacterLevel")]
	StringTableId_CharacterLevel = 26,
	[OriginalName("StringTableId_Time_Day")]
	StringTableId_Time_Day = 27,
	[OriginalName("StringTableId_Time_Hour")]
	StringTableId_Time_Hour = 28,
	[OriginalName("StringTableId_Time_Minute")]
	StringTableId_Time_Minute = 29,
	[OriginalName("StringTableId_Time_Second")]
	StringTableId_Time_Second = 30,
	[OriginalName("StringTableId_Time_Point")]
	StringTableId_Time_Point = 31,
	[OriginalName("StringTableId_Time_InOneHour")]
	StringTableId_Time_InOneHour = 32,
	[OriginalName("StringTableId_Time_HoursAgo")]
	StringTableId_Time_HoursAgo = 33,
	[OriginalName("StringTableId_Time_DaysAgo")]
	StringTableId_Time_DaysAgo = 34,
	[OriginalName("StringTableId_Common_LessThan")]
	StringTableId_Common_LessThan = 35,
	[OriginalName("StringTableId_Common_Remain")]
	StringTableId_Common_Remain = 36,
	[OriginalName("StringTableId_Mail_IsExpired")]
	StringTableId_Mail_IsExpired = 37,
	[OriginalName("StringTableId_Mail_AttachmentHadGot")]
	StringTableId_Mail_AttachmentHadGot = 38,
	[OriginalName("StringTableId_Mail_NoMail")]
	StringTableId_Mail_NoMail = 39,
	[OriginalName("StringTableId_Friend_SearchFriendNameEmpty")]
	StringTableId_Friend_SearchFriendNameEmpty = 40,
	[OriginalName("StringTableId_Friend_SelectServerError")]
	StringTableId_Friend_SelectServerError = 41,
	[OriginalName("StringTableId_Friend_InviteFriendSuccess")]
	StringTableId_Friend_InviteFriendSuccess = 42,
	[OriginalName("StringTableId_Friend_ConfirmDeleteFriend")]
	StringTableId_Friend_ConfirmDeleteFriend = 43,
	[OriginalName("StringTableId_Friend_DeleteFriendSuccess")]
	StringTableId_Friend_DeleteFriendSuccess = 44,
	[OriginalName("StringTableId_Friend_ConfirmUnblockPlayer")]
	StringTableId_Friend_ConfirmUnblockPlayer = 45,
	[OriginalName("StringTableId_Friend_UnblockPlayerSuccess")]
	StringTableId_Friend_UnblockPlayerSuccess = 46,
	[OriginalName("StringTableId_Friend_PVPInviteNotify")]
	StringTableId_Friend_PVPInviteNotify = 47,
	[OriginalName("StringTableId_Friend_PVPInviteFail")]
	StringTableId_Friend_PVPInviteFail = 48,
	[OriginalName("StringTableId_Friend_InvitePlayerAtLeastTwo")]
	StringTableId_Friend_InvitePlayerAtLeastTwo = 49,
	[OriginalName("StringTableId_Friend_InvitePlayerCountZero")]
	StringTableId_Friend_InvitePlayerCountZero = 50,
	[OriginalName("StringTableId_Friend_SendFriendShipPointTopLimit")]
	StringTableId_Friend_SendFriendShipPointTopLimit = 51,
	[OriginalName("StringTableId_Friend_AlreadySendFriendShipPoint")]
	StringTableId_Friend_AlreadySendFriendShipPoint = 52,
	[OriginalName("StringTableId_Friend_AlreadyMaxInviteCount")]
	StringTableId_Friend_AlreadyMaxInviteCount = 53,
	[OriginalName("StringTableId_Friend_AlreadyInGroup")]
	StringTableId_Friend_AlreadyInGroup = 54,
	[OriginalName("StringTableId_Friend_OnlineCount")]
	StringTableId_Friend_OnlineCount = 55,
	[OriginalName("StringTableId_Friend_BlockSuccess")]
	StringTableId_Friend_BlockSuccess = 56,
	[OriginalName("StringTableId_Friend_ConfirmLeaveGroup")]
	StringTableId_Friend_ConfirmLeaveGroup = 57,
	[OriginalName("StringTableId_Friend_LeaveGroupSuccess")]
	StringTableId_Friend_LeaveGroupSuccess = 58,
	[OriginalName("StringTableId_Friend_ConfirmKickGroup")]
	StringTableId_Friend_ConfirmKickGroup = 59,
	[OriginalName("StringTableId_Friend_KickGroupSuccess")]
	StringTableId_Friend_KickGroupSuccess = 60,
	[OriginalName("StringTableId_Friend_SendFriendShipPointSuccess")]
	StringTableId_Friend_SendFriendShipPointSuccess = 61,
	[OriginalName("StringTableId_Friend_ReceiveFriendShipPoint")]
	StringTableId_Friend_ReceiveFriendShipPoint = 62,
	[OriginalName("StringTableId_Friend_FriendInviteAccept")]
	StringTableId_Friend_FriendInviteAccept = 63,
	[OriginalName("StringTableId_Friend_CreateGroupSuccess")]
	StringTableId_Friend_CreateGroupSuccess = 64,
	[OriginalName("StringTableId_Friend_GroupDissolved")]
	StringTableId_Friend_GroupDissolved = 65,
	[OriginalName("StringTableId_Friend_FriendIsFull")]
	StringTableId_Friend_FriendIsFull = 66,
	[OriginalName("StringTableId_Friend_AlreadyIsFriend")]
	StringTableId_Friend_AlreadyIsFriend = 67,
	[OriginalName("StringTableId_Friend_AlreadyBlock")]
	StringTableId_Friend_AlreadyBlock = 68,
	[OriginalName("StringTableId_Friend_BeBlockedInvite")]
	StringTableId_Friend_BeBlockedInvite = 69,
	[OriginalName("StringTableId_Friend_BeInvited")]
	StringTableId_Friend_BeInvited = 70,
	[OriginalName("StringTableId_Friend_BeBlockedFriend")]
	StringTableId_Friend_BeBlockedFriend = 71,
	[OriginalName("StringTableId_Friend_GroupMemberHaveRestCount")]
	StringTableId_Friend_GroupMemberHaveRestCount = 72,
	[OriginalName("StringTableId_Friend_GroupIsFull")]
	StringTableId_Friend_GroupIsFull = 73,
	[OriginalName("StringTableId_LearnHighSkill")]
	StringTableId_LearnHighSkill = 74,
	[OriginalName("StringTableId_LearnMiddleSkill")]
	StringTableId_LearnMiddleSkill = 75,
	[OriginalName("StringTableId_ChooseOneShill")]
	StringTableId_ChooseOneShill = 76,
	[OriginalName("StringTableId_Delegate_SlotUnlockLevel")]
	StringTableId_Delegate_SlotUnlockLevel = 77,
	[OriginalName("StringTableId_Character_All")]
	StringTableId_Character_All = 78,
	[OriginalName("StringTableId_Character_Level")]
	StringTableId_Character_Level = 79,
	[OriginalName("StringTableId_Character_StarLv")]
	StringTableId_Character_StarLv = 80,
	[OriginalName("StringTableId_Character_Rarity")]
	StringTableId_Character_Rarity = 81,
	[OriginalName("StringTableId_Character_Power")]
	StringTableId_Character_Power = 82,
	[OriginalName("StringTableId_Soul_insert_tip1")]
	StringTableId_Soul_insert_tip1 = 83,
	[OriginalName("StringTableId_Soul_insert_tip2")]
	StringTableId_Soul_insert_tip2 = 84,
	[OriginalName("StringTableId_Quality")]
	StringTableId_Quality = 85,
	[OriginalName("StringTableId_Delegate_Cancel")]
	StringTableId_Delegate_Cancel = 86,
	[OriginalName("StringTableId_Delegate_ConditionFit")]
	StringTableId_Delegate_ConditionFit = 87,
	[OriginalName("StringTableId_Delegate_ConditionFitValue")]
	StringTableId_Delegate_ConditionFitValue = 88,
	[OriginalName("StringTableId_Character_Inner_tip1")]
	StringTableId_Character_Inner_tip1 = 89,
	[OriginalName("StringTableId_Character_Inner_tip2")]
	StringTableId_Character_Inner_tip2 = 90,
	[OriginalName("StringTableId_PlayerChangeName_tip1")]
	StringTableId_PlayerChangeName_tip1 = 91,
	[OriginalName("StringTableId_Character_AddExp_tip1")]
	StringTableId_Character_AddExp_tip1 = 92,
	[OriginalName("StringTableId_Character_AddExp_tip2")]
	StringTableId_Character_AddExp_tip2 = 93,
	[OriginalName("StringTableId_Error")]
	StringTableId_Error = 94,
	[OriginalName("StringTableId_Store_DayBuyLimit")]
	StringTableId_Store_DayBuyLimit = 95,
	[OriginalName("StringTableId_Store_WeekBuyLimit")]
	StringTableId_Store_WeekBuyLimit = 96,
	[OriginalName("StringTableId_Store_MonthBuyLimit")]
	StringTableId_Store_MonthBuyLimit = 97,
	[OriginalName("StringTableId_Store_BuyLimit")]
	StringTableId_Store_BuyLimit = 98,
	[OriginalName("StringTableId_CrystalNotEnough")]
	StringTableId_CrystalNotEnough = 99,
	[OriginalName("StringTableId_LearnSkillSucceed")]
	StringTableId_LearnSkillSucceed = 100,
	[OriginalName("StringTableId_BagName")]
	StringTableId_BagName = 101,
	[OriginalName("StringTableId_NoAdventureEvent")]
	StringTableId_NoAdventureEvent = 102,
	[OriginalName("StringTableId_CopyUserIdTip")]
	StringTableId_CopyUserIdTip = 103,
	[OriginalName("StringTableId_SoulSlotNotOpen")]
	StringTableId_SoulSlotNotOpen = 104,
	[OriginalName("StringTableId_TurnTip")]
	StringTableId_TurnTip = 105,
	[OriginalName("StringTableId_CompleteScenario")]
	StringTableId_CompleteScenario = 106,
	[OriginalName("StringTableId_SeaArrestLevelUnlock")]
	StringTableId_SeaArrestLevelUnlock = 107,
	[OriginalName("StringTableId_ChangeHeadIconSucceed")]
	StringTableId_ChangeHeadIconSucceed = 108,
	[OriginalName("StringTableId_SelectCardBuyTicket")]
	StringTableId_SelectCardBuyTicket = 109,
	[OriginalName("StringTableId_SelectCardCrystalLack")]
	StringTableId_SelectCardCrystalLack = 110,
	[OriginalName("StringTableId_AskReconnectBattle")]
	StringTableId_AskReconnectBattle = 111,
	[OriginalName("StringTableId_WorldChannelChatCDTip")]
	StringTableId_WorldChannelChatCDTip = 112,
	[OriginalName("StringTableId_CannotBuyArenaTicketTip")]
	StringTableId_CannotBuyArenaTicketTip = 113,
	[OriginalName("StringTableId_InnerPower1")]
	StringTableId_InnerPower1 = 114,
	[OriginalName("StringTableId_InnerPower2")]
	StringTableId_InnerPower2 = 115,
	[OriginalName("StringTableId_InnerPower3")]
	StringTableId_InnerPower3 = 116,
	[OriginalName("StringTableId_InnerPower4")]
	StringTableId_InnerPower4 = 117,
	[OriginalName("StringTableId_InnerPower5")]
	StringTableId_InnerPower5 = 118,
	[OriginalName("StringTableId_InnerPower6")]
	StringTableId_InnerPower6 = 119,
	[OriginalName("StringTableId_InnerPower7")]
	StringTableId_InnerPower7 = 120,
	[OriginalName("StringTableId_InnerPower8")]
	StringTableId_InnerPower8 = 121,
	[OriginalName("StringTableId_InnerPower9")]
	StringTableId_InnerPower9 = 122,
	[OriginalName("StringTableId_InnerPower10")]
	StringTableId_InnerPower10 = 123,
	[OriginalName("StringTableId_InnerPower11")]
	StringTableId_InnerPower11 = 124,
	[OriginalName("StringTableId_CannotMoveActorPosition")]
	StringTableId_CannotMoveActorPosition = 125,
	[OriginalName("StringTableId_ArenaDefendFormationActorNumLessMin")]
	StringTableId_ArenaDefendFormationActorNumLessMin = 126,
	[OriginalName("StringTableId_FormationActorNumLessMin")]
	StringTableId_FormationActorNumLessMin = 127,
	[OriginalName("StringTableId_FormationActorNumLessMax")]
	StringTableId_FormationActorNumLessMax = 128,
	[OriginalName("StringTableId_FormationActorNumEnough")]
	StringTableId_FormationActorNumEnough = 129,
	[OriginalName("StringTableId_ArenaMaxReputationDesc")]
	StringTableId_ArenaMaxReputationDesc = 130,
	[OriginalName("StringTableId_Chat_EnemyMessage")]
	StringTableId_Chat_EnemyMessage = 131,
	[OriginalName("StringTableId_Chat_TextTooLong")]
	StringTableId_Chat_TextTooLong = 132,
	[OriginalName("StringTableId_Chat_PlayerMutedTip")]
	StringTableId_Chat_PlayerMutedTip = 133,
	[OriginalName("StringTableId_Chat_SelectPrivatePlayer")]
	StringTableId_Chat_SelectPrivatePlayer = 134,
	[OriginalName("StringTableId_Chat_UnavailableChannel")]
	StringTableId_Chat_UnavailableChannel = 135,
	[OriginalName("StringTableId_SkillPredictStartTip")]
	StringTableId_SkillPredictStartTip = 136,
	[OriginalName("StringTableId_CampToWorldBlock")]
	StringTableId_CampToWorldBlock = 137,
	[OriginalName("StringTableId_UnLockWayPointEventDesc")]
	StringTableId_UnLockWayPointEventDesc = 138,
	[OriginalName("StringTableId_ReViewWayPointEventTip")]
	StringTableId_ReViewWayPointEventTip = 139,
	[OriginalName("StringTableId_Forever")]
	StringTableId_Forever = 140,
	[OriginalName("StringTableId_PermanentBuffDescription")]
	StringTableId_PermanentBuffDescription = 141,
	[OriginalName("StringTableId_TurnLeftDescFormat")]
	StringTableId_TurnLeftDescFormat = 142,
	[OriginalName("StringTableId_LevelTip")]
	StringTableId_LevelTip = 143,
	[OriginalName("StringTableId_RiftChapterUnlockConditionType_PlayerLevel")]
	StringTableId_RiftChapterUnlockConditionType_PlayerLevel = 144,
	[OriginalName("StringTableId_RiftChapterUnlockConditionType_Scenario")]
	StringTableId_RiftChapterUnlockConditionType_Scenario = 145,
	[OriginalName("StringTableId_RiftChapterUnlockConditionType_ChapterGradeCount")]
	StringTableId_RiftChapterUnlockConditionType_ChapterGradeCount = 146,
	[OriginalName("StringTableId_RiftChapterUnlockConditionType_RiftScenario")]
	StringTableId_RiftChapterUnlockConditionType_RiftScenario = 147,
	[OriginalName("StringTableId_RiftSectionUnlockConditionType_Scenario")]
	StringTableId_RiftSectionUnlockConditionType_Scenario = 148,
	[OriginalName("StringTableId_RiftSectionUnlockConditionType_BattleAchievement")]
	StringTableId_RiftSectionUnlockConditionType_BattleAchievement = 149,
	[OriginalName("StringTableId_RiftSectionUnlockConditionType_Character")]
	StringTableId_RiftSectionUnlockConditionType_Character = 150,
	[OriginalName("StringTableId_RiftSectionUnlockConditionType_PlayerLevel")]
	StringTableId_RiftSectionUnlockConditionType_PlayerLevel = 151,
	[OriginalName("StringTableId_RiftSectionUnlockConditionType_BattleEvent")]
	StringTableId_RiftSectionUnlockConditionType_BattleEvent = 152,
	[OriginalName("StringTableId_RiftSectionUnlockConditionType_MissionAchievement")]
	StringTableId_RiftSectionUnlockConditionType_MissionAchievement = 153,
	[OriginalName("StringTableId_RiftBookErrorCodeText")]
	StringTableId_RiftBookErrorCodeText = 154,
	[OriginalName("StringTableId_Soul_insert_full")]
	StringTableId_Soul_insert_full = 155,
	[OriginalName("StringTableId_NeedLastUpgrade_1")]
	StringTableId_NeedLastUpgrade_1 = 156,
	[OriginalName("StringTableId_NeedLastUpgrade_2")]
	StringTableId_NeedLastUpgrade_2 = 157,
	[OriginalName("StringTableId_VarstrInfo_1")]
	StringTableId_VarstrInfo_1 = 158,
	[OriginalName("StringTableId_VarstrInfo_2")]
	StringTableId_VarstrInfo_2 = 159,
	[OriginalName("StringTableId_VarstrInfo_3")]
	StringTableId_VarstrInfo_3 = 160,
	[OriginalName("StringTableId_VarstrInfo_4")]
	StringTableId_VarstrInfo_4 = 161,
	[OriginalName("StringTableId_CharacterLevelNotEnough")]
	StringTableId_CharacterLevelNotEnough = 162,
	[OriginalName("StringTableId_KaoYuNotEnough")]
	StringTableId_KaoYuNotEnough = 163,
	[OriginalName("StringTableId_CampDiary_Tip1")]
	StringTableId_CampDiary_Tip1 = 164,
	[OriginalName("StringTableId_CampDiary_Tip2")]
	StringTableId_CampDiary_Tip2 = 165,
	[OriginalName("StringTableId_CampDiary_Tip3")]
	StringTableId_CampDiary_Tip3 = 166,
	[OriginalName("StringTableId_CampDiary_Tip4")]
	StringTableId_CampDiary_Tip4 = 167,
	[OriginalName("StringTableId_CampDiary_Tip5")]
	StringTableId_CampDiary_Tip5 = 168,
	[OriginalName("StringTableId_ArenaAutoBattleCannotCancel")]
	StringTableId_ArenaAutoBattleCannotCancel = 169,
	[OriginalName("StringTableId_WayPointCanNotReach")]
	StringTableId_WayPointCanNotReach = 170,
	[OriginalName("StringTableId_PhysicAttackDesc")]
	StringTableId_PhysicAttackDesc = 171,
	[OriginalName("StringTableId_PhysicDefendDesc")]
	StringTableId_PhysicDefendDesc = 172,
	[OriginalName("StringTableId_MagicAttackDesc")]
	StringTableId_MagicAttackDesc = 173,
	[OriginalName("StringTableId_MagicDefendDesc")]
	StringTableId_MagicDefendDesc = 174,
	[OriginalName("StringTableId_PrestigeLevelNoReach")]
	StringTableId_PrestigeLevelNoReach = 175,
	[OriginalName("StringTableId_BuffDescFormat")]
	StringTableId_BuffDescFormat = 176,
	[OriginalName("StringTableId_LevelUp")]
	StringTableId_LevelUp = 177,
	[OriginalName("StringTableId_LevelFull")]
	StringTableId_LevelFull = 178,
	[OriginalName("StringTableId_ArenaEndBattle")]
	StringTableId_ArenaEndBattle = 179,
	[OriginalName("StringTableId_ArenaresultCanNotBattle")]
	StringTableId_ArenaresultCanNotBattle = 180,
	[OriginalName("StringTableId_ArenaCanNotSetting")]
	StringTableId_ArenaCanNotSetting = 181,
	[OriginalName("StringTableId_ArenaReportTip_AttackerEscape")]
	StringTableId_ArenaReportTip_AttackerEscape = 182,
	[OriginalName("StringTableId_ArenaReportTip_DefenderEscape")]
	StringTableId_ArenaReportTip_DefenderEscape = 183,
	[OriginalName("StringTableId_CampLevelUp")]
	StringTableId_CampLevelUp = 184,
	[OriginalName("StringTableId_CampLevelFull")]
	StringTableId_CampLevelFull = 185,
	[OriginalName("StringTableId_SoulInsertSucceed")]
	StringTableId_SoulInsertSucceed = 186,
	[OriginalName("StringTableId_Mail_Expired")]
	StringTableId_Mail_Expired = 187,
	[OriginalName("StringTableId_N")]
	StringTableId_N = 188,
	[OriginalName("StringTableId_R")]
	StringTableId_R = 189,
	[OriginalName("StringTableId_SR")]
	StringTableId_SR = 190,
	[OriginalName("StringTableId_SSR")]
	StringTableId_SSR = 191,
	[OriginalName("StringTableId_WeaponTips1")]
	StringTableId_WeaponTips1 = 192,
	[OriginalName("StringTableId_ShareTile")]
	StringTableId_ShareTile = 193,
	[OriginalName("StringTableId_ShareContent")]
	StringTableId_ShareContent = 194,
	[OriginalName("StringTableId_ShareTitleUrl")]
	StringTableId_ShareTitleUrl = 195,
	[OriginalName("StringTableId_ShareSiteUrl")]
	StringTableId_ShareSiteUrl = 196,
	[OriginalName("StringTableId_ShareUrl")]
	StringTableId_ShareUrl = 197,
	[OriginalName("StringTableId_CanNotShareOnWindows")]
	StringTableId_CanNotShareOnWindows = 198,
	[OriginalName("StringTableId_UnLockFetter")]
	StringTableId_UnLockFetter = 199,
	[OriginalName("StringTableId_LevelFormat")]
	StringTableId_LevelFormat = 200,
	[OriginalName("StringTableId_RiftChapterNormal")]
	StringTableId_RiftChapterNormal = 201,
	[OriginalName("StringTableId_RiftChapterHard")]
	StringTableId_RiftChapterHard = 202,
	[OriginalName("StringTableId_RiftChapterDifficult")]
	StringTableId_RiftChapterDifficult = 203,
	[OriginalName("StringTableId_HalloweenTicket")]
	StringTableId_HalloweenTicket = 204,
	[OriginalName("StringTableId_DreamSealTitle")]
	StringTableId_DreamSealTitle = 205,
	[OriginalName("StringTableId_CaveRaidLotteryText")]
	StringTableId_CaveRaidLotteryText = 206,
	[OriginalName("StringTableId_CaveRaidSelectItemCompleted")]
	StringTableId_CaveRaidSelectItemCompleted = 207,
	[OriginalName("StringTableId_CaveRaidSelectItemLocked")]
	StringTableId_CaveRaidSelectItemLocked = 208,
	[OriginalName("StringTableId_ComposeSelectCardTip1")]
	StringTableId_ComposeSelectCardTip1 = 209,
	[OriginalName("StringTableId_SoulPropUnLock")]
	StringTableId_SoulPropUnLock = 210,
	[OriginalName("StringTableId_SoulExpFull")]
	StringTableId_SoulExpFull = 211,
	[OriginalName("StringTableId_SmeltBuyTicket")]
	StringTableId_SmeltBuyTicket = 212,
	[OriginalName("StringTableId_FetterLevel")]
	StringTableId_FetterLevel = 213,
	[OriginalName("StringTableId_CannotExchangeActorPosition")]
	StringTableId_CannotExchangeActorPosition = 214,
	[OriginalName("StringTableId_CharacterWeaponTip1")]
	StringTableId_CharacterWeaponTip1 = 215,
	[OriginalName("StringTableId_ComposeTip1")]
	StringTableId_ComposeTip1 = 216,
	[OriginalName("StringTableId_ComposeTip2")]
	StringTableId_ComposeTip2 = 217,
	[OriginalName("StringTableId_ComposeTip3")]
	StringTableId_ComposeTip3 = 218,
	[OriginalName("StringTableId_ChatOfNoGuide")]
	StringTableId_ChatOfNoGuide = 219,
	[OriginalName("StringTableId_ChatOfNoTeam")]
	StringTableId_ChatOfNoTeam = 220,
	[OriginalName("StringTableId_CancelAutoMatchNotify")]
	StringTableId_CancelAutoMatchNotify = 221,
	[OriginalName("StringTableId_TheDayth")]
	StringTableId_TheDayth = 222,
	[OriginalName("StringTableId_DaysAgo")]
	StringTableId_DaysAgo = 223,
	[OriginalName("StringTableId_HoursAgo")]
	StringTableId_HoursAgo = 224,
	[OriginalName("StringTableId_ArenaBattleReportShareMessage")]
	StringTableId_ArenaBattleReportShareMessage = 225,
	[OriginalName("StringTableId_ArenaBattleReportShareTimesNotEnoughTip")]
	StringTableId_ArenaBattleReportShareTimesNotEnoughTip = 226,
	[OriginalName("StringTableId_ArenaBattleReportShareSuccess")]
	StringTableId_ArenaBattleReportShareSuccess = 227,
	[OriginalName("StringTableId_SelectCardLimitTen")]
	StringTableId_SelectCardLimitTen = 228,
	[OriginalName("StringTableId_SelectCardLimitOne")]
	StringTableId_SelectCardLimitOne = 229,
	[OriginalName("StringTableId_ShrineRemainTimes")]
	StringTableId_ShrineRemainTimes = 230,
	[OriginalName("StringTableId_CaveRaidChapterEnter")]
	StringTableId_CaveRaidChapterEnter = 231,
	[OriginalName("StringTableId_CaveRaidChapterExit")]
	StringTableId_CaveRaidChapterExit = 232,
	[OriginalName("StringTableId_InnerTip1")]
	StringTableId_InnerTip1 = 233,
	[OriginalName("StringTableId_BattleTurn")]
	StringTableId_BattleTurn = 234,
	[OriginalName("StringTableId_SoulInLay")]
	StringTableId_SoulInLay = 235,
	[OriginalName("StringTableId_TeamInviteRefused")]
	StringTableId_TeamInviteRefused = 236,
	[OriginalName("StringTableId_CaveRaidEnhanceSuccess")]
	StringTableId_CaveRaidEnhanceSuccess = 237,
	[OriginalName("StringTableId_CaveRaidEnhanceErrorDead")]
	StringTableId_CaveRaidEnhanceErrorDead = 238,
	[OriginalName("StringTableId_CaveRaidEnhanceErrorDone")]
	StringTableId_CaveRaidEnhanceErrorDone = 239,
	[OriginalName("StringTableId_ShareSucceed")]
	StringTableId_ShareSucceed = 240,
	[OriginalName("StringTableId_ShareFailed")]
	StringTableId_ShareFailed = 241,
	[OriginalName("StringTableId_ShareCancel")]
	StringTableId_ShareCancel = 242,
	[OriginalName("StringTableId_TeamInviteTabNoGuild")]
	StringTableId_TeamInviteTabNoGuild = 243,
	[OriginalName("StringTableId_CampDiaryTip1")]
	StringTableId_CampDiaryTip1 = 244,
	[OriginalName("StringTableId_CampDiaryTip2")]
	StringTableId_CampDiaryTip2 = 245,
	[OriginalName("StringTableId_CampDiaryTip3")]
	StringTableId_CampDiaryTip3 = 246,
	[OriginalName("StringTableId_CampDiaryTip4")]
	StringTableId_CampDiaryTip4 = 247,
	[OriginalName("StringTableId_CampDiaryTip5")]
	StringTableId_CampDiaryTip5 = 248,
	[OriginalName("StringTableId_ComposeTip4")]
	StringTableId_ComposeTip4 = 249,
	[OriginalName("StringTableId_ComposeTip5")]
	StringTableId_ComposeTip5 = 250,
	[OriginalName("StringTableId_ComposeTip6")]
	StringTableId_ComposeTip6 = 251,
	[OriginalName("StringTableId_SoulInEquip")]
	StringTableId_SoulInEquip = 252,
	[OriginalName("StringTableId_SoulPreviewMaxLv")]
	StringTableId_SoulPreviewMaxLv = 253,
	[OriginalName("StringTableId_SoulTip1")]
	StringTableId_SoulTip1 = 254,
	[OriginalName("StringTableId_ComposeTip7")]
	StringTableId_ComposeTip7 = 255,
	[OriginalName("StringTableId_ComposeTip8")]
	StringTableId_ComposeTip8 = 256,
	[OriginalName("StringTableId_RankTypeAllChar")]
	StringTableId_RankTypeAllChar = 257,
	[OriginalName("StringTableId_RankTypeChampionChar")]
	StringTableId_RankTypeChampionChar = 258,
	[OriginalName("StringTableId_RankTypeTopFifteen")]
	StringTableId_RankTypeTopFifteen = 259,
	[OriginalName("StringTableId_RankTypeTopFive")]
	StringTableId_RankTypeTopFive = 260,
	[OriginalName("StringTableId_RankTypeRiftStar")]
	StringTableId_RankTypeRiftStar = 261,
	[OriginalName("StringTableId_RankTypeRiftAchievement")]
	StringTableId_RankTypeRiftAchievement = 262,
	[OriginalName("StringTableId_RankTypeCampsitePlayerLevel")]
	StringTableId_RankTypeCampsitePlayerLevel = 263,
	[OriginalName("StringTableId_OperationalAccumulateDaysLoginItem")]
	StringTableId_OperationalAccumulateDaysLoginItem = 264,
	[OriginalName("StringTableId_OperationalPlayerLevelUpItem")]
	StringTableId_OperationalPlayerLevelUpItem = 265,
	[OriginalName("StringTableId_OperationalItem")]
	StringTableId_OperationalItem = 266,
	[OriginalName("StringTableId_OperationalSurveyItem")]
	StringTableId_OperationalSurveyItem = 267,
	[OriginalName("StringTableId_OperationalCopyWechat")]
	StringTableId_OperationalCopyWechat = 268,
	[OriginalName("StringTableId_CharacterLifeNoIntroduce")]
	StringTableId_CharacterLifeNoIntroduce = 269,
	[OriginalName("StringTableId_CharacterLifeVoiceItem")]
	StringTableId_CharacterLifeVoiceItem = 270,
	[OriginalName("StringTableId_InnerNoConfig")]
	StringTableId_InnerNoConfig = 271,
	[OriginalName("StringTableId_InnerTypeShen")]
	StringTableId_InnerTypeShen = 272,
	[OriginalName("StringTableId_InnerTypeMo")]
	StringTableId_InnerTypeMo = 273,
	[OriginalName("StringTableId_InnerTypeXun")]
	StringTableId_InnerTypeXun = 274,
	[OriginalName("StringTableId_InnerTypeLie")]
	StringTableId_InnerTypeLie = 275,
	[OriginalName("StringTableId_InnerTypeHun")]
	StringTableId_InnerTypeHun = 276,
	[OriginalName("StringTableId_InnerPropertyExt")]
	StringTableId_InnerPropertyExt = 277,
	[OriginalName("StringTableId_InnerNeedCharLevel")]
	StringTableId_InnerNeedCharLevel = 278,
	[OriginalName("StringTableId_InnerNeedInnerLevel")]
	StringTableId_InnerNeedInnerLevel = 279,
	[OriginalName("StringTableId_InnerNeedInnerPoint")]
	StringTableId_InnerNeedInnerPoint = 280,
	[OriginalName("StringTableId_InnerUseCommonInnerPoint")]
	StringTableId_InnerUseCommonInnerPoint = 281,
	[OriginalName("StringTableId_InnerNotHint")]
	StringTableId_InnerNotHint = 282,
	[OriginalName("StringTableId_GuildOnline")]
	StringTableId_GuildOnline = 283,
	[OriginalName("StringTableId_GuildOffline")]
	StringTableId_GuildOffline = 284,
	[OriginalName("StringTableId_GuildExpeditPrepare")]
	StringTableId_GuildExpeditPrepare = 285,
	[OriginalName("StringTableId_GuildExpeditFight")]
	StringTableId_GuildExpeditFight = 286,
	[OriginalName("StringTableId_GuildExpeditTypeBattle")]
	StringTableId_GuildExpeditTypeBattle = 287,
	[OriginalName("StringTableId_GuildExpeditTypeCareer")]
	StringTableId_GuildExpeditTypeCareer = 288,
	[OriginalName("StringTableId_GuildExpeditTypeSign")]
	StringTableId_GuildExpeditTypeSign = 289,
	[OriginalName("StringTableId_GuildExpeditTypeCharacter")]
	StringTableId_GuildExpeditTypeCharacter = 290,
	[OriginalName("StringTableId_GuildExpeditNotMember")]
	StringTableId_GuildExpeditNotMember = 291,
	[OriginalName("StringTableId_GuildExpeditFightCharacter")]
	StringTableId_GuildExpeditFightCharacter = 292,
	[OriginalName("StringTableId_GuildTransfer")]
	StringTableId_GuildTransfer = 293,
	[OriginalName("StringTableId_GuildCancelTransfer")]
	StringTableId_GuildCancelTransfer = 294,
	[OriginalName("StringTableId_GuildAutoJoin")]
	StringTableId_GuildAutoJoin = 295,
	[OriginalName("StringTableId_GuildNotAutoJoin")]
	StringTableId_GuildNotAutoJoin = 296,
	[OriginalName("StringTableId_GuildArenaBattleShared")]
	StringTableId_GuildArenaBattleShared = 297,
	[OriginalName("StringTableId_GuildNetworkTypeError")]
	StringTableId_GuildNetworkTypeError = 298,
	[OriginalName("StringTableId_GuildDelegateSpeedSuccess")]
	StringTableId_GuildDelegateSpeedSuccess = 299,
	[OriginalName("StringTableId_GuildExpeditWillStartHint")]
	StringTableId_GuildExpeditWillStartHint = 300,
	[OriginalName("StringTableId_GuildExpeditLockHint")]
	StringTableId_GuildExpeditLockHint = 301,
	[OriginalName("StringTableId_GuildExpeditFightedHint")]
	StringTableId_GuildExpeditFightedHint = 302,
	[OriginalName("StringTableId_GuildExpeditCantFight")]
	StringTableId_GuildExpeditCantFight = 303,
	[OriginalName("StringTableId_GuildBeKickoutHint")]
	StringTableId_GuildBeKickoutHint = 304,
	[OriginalName("StringTableId_GuildCantDismiss")]
	StringTableId_GuildCantDismiss = 305,
	[OriginalName("StringTableId_GuildQuitForSure")]
	StringTableId_GuildQuitForSure = 306,
	[OriginalName("StringTableId_GuildQuitCDHint")]
	StringTableId_GuildQuitCDHint = 307,
	[OriginalName("StringTableId_GuildKickoutHint")]
	StringTableId_GuildKickoutHint = 308,
	[OriginalName("StringTableId_GuildKickoutSuccessHint")]
	StringTableId_GuildKickoutSuccessHint = 309,
	[OriginalName("StringTableId_GuildViceHint")]
	StringTableId_GuildViceHint = 310,
	[OriginalName("StringTableId_GuildCancelViceHint")]
	StringTableId_GuildCancelViceHint = 311,
	[OriginalName("StringTableId_GuildImpeachHint")]
	StringTableId_GuildImpeachHint = 312,
	[OriginalName("StringTableId_GuildImpeachSuccessHint")]
	StringTableId_GuildImpeachSuccessHint = 313,
	[OriginalName("StringTableId_GuildDemiseHint")]
	StringTableId_GuildDemiseHint = 314,
	[OriginalName("StringTableId_GuildCancelDemiseHint")]
	StringTableId_GuildCancelDemiseHint = 315,
	[OriginalName("StringTableId_GuildSearchNoGuild")]
	StringTableId_GuildSearchNoGuild = 316,
	[OriginalName("StringTableId_GuildSearchGuildNameNull")]
	StringTableId_GuildSearchGuildNameNull = 317,
	[OriginalName("StringTableId_GuildTitleChairman")]
	StringTableId_GuildTitleChairman = 318,
	[OriginalName("StringTableId_GuildTitleViceChairman")]
	StringTableId_GuildTitleViceChairman = 319,
	[OriginalName("StringTableId_GuildTitleElite")]
	StringTableId_GuildTitleElite = 320,
	[OriginalName("StringTableId_GuildTitleOrdinary")]
	StringTableId_GuildTitleOrdinary = 321,
	[OriginalName("StringTableId_ConditionCharacterLevelNotEnough")]
	StringTableId_ConditionCharacterLevelNotEnough = 322,
	[OriginalName("StringTableId_ConditionCampDialogDontComplete")]
	StringTableId_ConditionCampDialogDontComplete = 323,
	[OriginalName("StringTableId_GuildChangeAutoJoinHint")]
	StringTableId_GuildChangeAutoJoinHint = 324,
	[OriginalName("StringTableId_GuildChangeAnnouceHint")]
	StringTableId_GuildChangeAnnouceHint = 325,
	[OriginalName("StringTableId_RiftFightHardLevelHint")]
	StringTableId_RiftFightHardLevelHint = 326,
	[OriginalName("StringTableId_HeavenDustNotEnough")]
	StringTableId_HeavenDustNotEnough = 327,
	[OriginalName("StringTableId_SoulStoneUpWarning1")]
	StringTableId_SoulStoneUpWarning1 = 328,
	[OriginalName("StringTableId_SoulStoneUpWarning2")]
	StringTableId_SoulStoneUpWarning2 = 329,
	[OriginalName("StringTableId_CannotSwitchBattleAssist")]
	StringTableId_CannotSwitchBattleAssist = 330,
	[OriginalName("StringTableId_InnerNeedInnerPoinNumHint")]
	StringTableId_InnerNeedInnerPoinNumHint = 331,
	[OriginalName("StringTableId_DelegateNotReach")]
	StringTableId_DelegateNotReach = 332,
	[OriginalName("StringTableId_DelegateNoLeader")]
	StringTableId_DelegateNoLeader = 333,
	[OriginalName("StringTableId_SingleCanNotGoFight")]
	StringTableId_SingleCanNotGoFight = 334,
	[OriginalName("StringTableId_NotEnough")]
	StringTableId_NotEnough = 335,
	[OriginalName("StringTableId_CannotRemoveActorInTeamUpMode")]
	StringTableId_CannotRemoveActorInTeamUpMode = 336,
	[OriginalName("StringTableId_GuildExpeditBossIsNull")]
	StringTableId_GuildExpeditBossIsNull = 337,
	[OriginalName("StringTableId_TempBlockFunctionTip")]
	StringTableId_TempBlockFunctionTip = 338,
	[OriginalName("StringTableId_SettingQualityTip1")]
	StringTableId_SettingQualityTip1 = 339,
	[OriginalName("StringTableId_ArenaReportReplayExitTip")]
	StringTableId_ArenaReportReplayExitTip = 340,
	[OriginalName("StringTableId_SaveSucceed")]
	StringTableId_SaveSucceed = 341,
	[OriginalName("StringTableId_SaveFailed")]
	StringTableId_SaveFailed = 342,
	[OriginalName("StringTableId_RiftNormalChapterNotOpenHint")]
	StringTableId_RiftNormalChapterNotOpenHint = 343,
	[OriginalName("StringTableId_RiftHardChapterNotOpenHint")]
	StringTableId_RiftHardChapterNotOpenHint = 344,
	[OriginalName("StringTableId_RiftDifficultChapterNotOpenHint")]
	StringTableId_RiftDifficultChapterNotOpenHint = 345,
	[OriginalName("StringTableId_MazeTip1")]
	StringTableId_MazeTip1 = 346,
	[OriginalName("StringTableId_MazeTip2")]
	StringTableId_MazeTip2 = 347,
	[OriginalName("StringTableId_ImmuneEnemySelectTip")]
	StringTableId_ImmuneEnemySelectTip = 348,
	[OriginalName("StringTableId_RechargePayFailed")]
	StringTableId_RechargePayFailed = 349,
	[OriginalName("StringTableId_RechargePayCancel")]
	StringTableId_RechargePayCancel = 350,
	[OriginalName("StringTableId_RechargePaySuccess")]
	StringTableId_RechargePaySuccess = 351,
	[OriginalName("StringTableId_FirstBuyPresent")]
	StringTableId_FirstBuyPresent = 352,
	[OriginalName("StringTableId_ExtraBuyPresent")]
	StringTableId_ExtraBuyPresent = 353,
	[OriginalName("StringTableId_DreamSealReplay")]
	StringTableId_DreamSealReplay = 354,
	[OriginalName("StringTableId_BuyEnergyTip1")]
	StringTableId_BuyEnergyTip1 = 355,
	[OriginalName("StringTableId_BuyEnergyTip2")]
	StringTableId_BuyEnergyTip2 = 356,
	[OriginalName("StringTableId_FriendOnline")]
	StringTableId_FriendOnline = 357,
	[OriginalName("StringTableId_FriendTip1")]
	StringTableId_FriendTip1 = 358,
	[OriginalName("StringTableId_FriendTip2")]
	StringTableId_FriendTip2 = 359,
	[OriginalName("StringTableId_FriendTip3")]
	StringTableId_FriendTip3 = 360,
	[OriginalName("StringTableId_SignTip1")]
	StringTableId_SignTip1 = 371,
	[OriginalName("StringTableId_SignTip2")]
	StringTableId_SignTip2 = 372,
	[OriginalName("StringTableId_WeaponTips2")]
	StringTableId_WeaponTips2 = 373,
	[OriginalName("StringTableId_ArenaBuyTicketLimitTip")]
	StringTableId_ArenaBuyTicketLimitTip = 374,
	[OriginalName("StringTableId_ArenaCannotSelectSameDefendMapTip")]
	StringTableId_ArenaCannotSelectSameDefendMapTip = 375,
	[OriginalName("StringTableId_ArenaOpponentFlushSuccessTip")]
	StringTableId_ArenaOpponentFlushSuccessTip = 376,
	[OriginalName("StringTableId_GetRewardSuccessTip")]
	StringTableId_GetRewardSuccessTip = 377,
	[OriginalName("StringTableId_AlreadyGetRewardTip")]
	StringTableId_AlreadyGetRewardTip = 378,
	[OriginalName("StringTableId_CannotSendEmptyDanmakuTip")]
	StringTableId_CannotSendEmptyDanmakuTip = 379,
	[OriginalName("StringTableId_SkillInCDTip")]
	StringTableId_SkillInCDTip = 380,
	[OriginalName("StringTableId_SkillDisableByHpLessTip")]
	StringTableId_SkillDisableByHpLessTip = 381,
	[OriginalName("StringTableId_SkillAngerNotEnoughTip")]
	StringTableId_SkillAngerNotEnoughTip = 382,
	[OriginalName("StringTableId_SkillLockTip")]
	StringTableId_SkillLockTip = 383,
	[OriginalName("StringTableId_CannotChangeActorSkillTip")]
	StringTableId_CannotChangeActorSkillTip = 384,
	[OriginalName("StringTableId_InBattleCannotViewPlayerCardTip")]
	StringTableId_InBattleCannotViewPlayerCardTip = 385,
	[OriginalName("StringTableId_SoulLevelFull")]
	StringTableId_SoulLevelFull = 386,
	[OriginalName("StringTableId_EnchantSame")]
	StringTableId_EnchantSame = 387,
	[OriginalName("StringTableId_NeedJoinGuild")]
	StringTableId_NeedJoinGuild = 388,
	[OriginalName("StringTableId_CannotGetCurrecy")]
	StringTableId_CannotGetCurrecy = 389,
	[OriginalName("StringTableId_ChangeHeadFrameSucceed")]
	StringTableId_ChangeHeadFrameSucceed = 390,
	[OriginalName("StringTableId_WeaponTip1")]
	StringTableId_WeaponTip1 = 391,
	[OriginalName("StringTableId_WeaponTip2")]
	StringTableId_WeaponTip2 = 392,
	[OriginalName("StringTableId_WeaponTip3")]
	StringTableId_WeaponTip3 = 393,
	[OriginalName("StringTableId_PetTip1")]
	StringTableId_PetTip1 = 394,
	[OriginalName("StringTableId_ComposeEnchantTip1")]
	StringTableId_ComposeEnchantTip1 = 395,
	[OriginalName("StringTableId_ComposeEnchantTip2")]
	StringTableId_ComposeEnchantTip2 = 396,
	[OriginalName("StringTableId_MessageBoxSure")]
	StringTableId_MessageBoxSure = 397,
	[OriginalName("StringTableId_MessageBoxCancel")]
	StringTableId_MessageBoxCancel = 398,
	[OriginalName("StringTableId_ArenaReportCanRevengeText")]
	StringTableId_ArenaReportCanRevengeText = 399,
	[OriginalName("StringTableId_ArenaReportHasRevengeText")]
	StringTableId_ArenaReportHasRevengeText = 400,
	[OriginalName("StringTableId_ArenaReportTimeFormatText")]
	StringTableId_ArenaReportTimeFormatText = 401,
	[OriginalName("StringTableId_RiftTip1")]
	StringTableId_RiftTip1 = 402,
	[OriginalName("StringTableId_RiftTip2")]
	StringTableId_RiftTip2 = 403,
	[OriginalName("StringTableId_RiftTip3")]
	StringTableId_RiftTip3 = 404,
	[OriginalName("StringTableId_ComplaintSendSuccessTip")]
	StringTableId_ComplaintSendSuccessTip = 405,
	[OriginalName("StringTableId_AlreadyComplaintPlayerTip")]
	StringTableId_AlreadyComplaintPlayerTip = 406,
	[OriginalName("StringTableId_ComplaintSendFrequentlyTip")]
	StringTableId_ComplaintSendFrequentlyTip = 407,
	[OriginalName("StringTableId_ComplaintReasonIsNullTip")]
	StringTableId_ComplaintReasonIsNullTip = 408,
	[OriginalName("StringTableId_SoulStoneUpLevelLimit")]
	StringTableId_SoulStoneUpLevelLimit = 409,
	[OriginalName("StringTableId_SkipBattleConfirmTips")]
	StringTableId_SkipBattleConfirmTips = 410,
	[OriginalName("StringTableId_SelectForceMoveActorTip")]
	StringTableId_SelectForceMoveActorTip = 411,
	[OriginalName("StringTableId_EndBattleCostEnergy")]
	StringTableId_EndBattleCostEnergy = 412,
	[OriginalName("StringTableId_EndBattleCostTicket")]
	StringTableId_EndBattleCostTicket = 413,
	[OriginalName("StringTableId_SurePushLog")]
	StringTableId_SurePushLog = 414,
	[OriginalName("StringTableId_PushLogSuccess")]
	StringTableId_PushLogSuccess = 415,
	[OriginalName("StringTableId_OperationalRechargeRebates")]
	StringTableId_OperationalRechargeRebates = 416,
	[OriginalName("StringTableId_GoodStartSale")]
	StringTableId_GoodStartSale = 417,
	[OriginalName("StringTableId_CrystalName")]
	StringTableId_CrystalName = 418,
	[OriginalName("StringTableId_CombatBattleUIFireTip")]
	StringTableId_CombatBattleUIFireTip = 419,
	[OriginalName("StringTableId_CombatBattleUIDoubleHitTip")]
	StringTableId_CombatBattleUIDoubleHitTip = 420,
	[OriginalName("StringTableId_CombatBattleUIAttackFastTip")]
	StringTableId_CombatBattleUIAttackFastTip = 421,
	[OriginalName("StringTableId_CombatBattleUIChasingStrikeTip")]
	StringTableId_CombatBattleUIChasingStrikeTip = 422,
	[OriginalName("StringTableId_CombatBattleUIDodgeTip")]
	StringTableId_CombatBattleUIDodgeTip = 423,
	[OriginalName("StringTableId_DailyMissionGetReward_ArrestWarrantTicketFullTip")]
	StringTableId_DailyMissionGetReward_ArrestWarrantTicketFullTip = 424,
	[OriginalName("StringTableId_SweepUseSweepItemMsgBox")]
	StringTableId_SweepUseSweepItemMsgBox = 425,
	[OriginalName("StringTableId_ExpInstanceTitle")]
	StringTableId_ExpInstanceTitle = 426,
	[OriginalName("StringTableId_CharatcerAssistTip")]
	StringTableId_CharatcerAssistTip = 427,
	[OriginalName("StringTableId_NoMatchedSoul")]
	StringTableId_NoMatchedSoul = 428,
	[OriginalName("StringTableId_ExchangeSuccess")]
	StringTableId_ExchangeSuccess = 429,
	[OriginalName("StringTableId_CharacterPropQuaA")]
	StringTableId_CharacterPropQuaA = 430,
	[OriginalName("StringTableId_CharacterPropQuaB")]
	StringTableId_CharacterPropQuaB = 431,
	[OriginalName("StringTableId_CharacterPropQuaC")]
	StringTableId_CharacterPropQuaC = 432,
	[OriginalName("StringTableId_CharacterPropQuaD")]
	StringTableId_CharacterPropQuaD = 433,
	[OriginalName("StringTableId_SkinGetSucceed")]
	StringTableId_SkinGetSucceed = 434,
	[OriginalName("StringTableId_GiftCDKey_ParamError")]
	StringTableId_GiftCDKey_ParamError = 435,
	[OriginalName("StringTableId_GiftCDKey_Exception1")]
	StringTableId_GiftCDKey_Exception1 = 436,
	[OriginalName("StringTableId_GiftCDKey_SignError")]
	StringTableId_GiftCDKey_SignError = 437,
	[OriginalName("StringTableId_GiftCDKey_Empty")]
	StringTableId_GiftCDKey_Empty = 438,
	[OriginalName("StringTableId_GiftCDKey_Useable")]
	StringTableId_GiftCDKey_Useable = 439,
	[OriginalName("StringTableId_GiftCDKey_NotExist1")]
	StringTableId_GiftCDKey_NotExist1 = 440,
	[OriginalName("StringTableId_GiftCDKey_NotExist2")]
	StringTableId_GiftCDKey_NotExist2 = 441,
	[OriginalName("StringTableId_GiftCDKey_UnUsed1")]
	StringTableId_GiftCDKey_UnUsed1 = 442,
	[OriginalName("StringTableId_GiftCDKey_Used")]
	StringTableId_GiftCDKey_Used = 443,
	[OriginalName("StringTableId_GiftCDKey_NotExist3")]
	StringTableId_GiftCDKey_NotExist3 = 444,
	[OriginalName("StringTableId_GiftCDKey_UnUsed2")]
	StringTableId_GiftCDKey_UnUsed2 = 445,
	[OriginalName("StringTableId_GiftCDKey_NotOpen")]
	StringTableId_GiftCDKey_NotOpen = 446,
	[OriginalName("StringTableId_GiftCDKey_Invalid")]
	StringTableId_GiftCDKey_Invalid = 447,
	[OriginalName("StringTableId_GiftCDKey_TypeError")]
	StringTableId_GiftCDKey_TypeError = 448,
	[OriginalName("StringTableId_GiftCDKey_TypeUnUsed")]
	StringTableId_GiftCDKey_TypeUnUsed = 449,
	[OriginalName("StringTableId_GiftCDKey_SubTypeLimmited1")]
	StringTableId_GiftCDKey_SubTypeLimmited1 = 450,
	[OriginalName("StringTableId_GiftCDKey_SubTypeLimmited2")]
	StringTableId_GiftCDKey_SubTypeLimmited2 = 451,
	[OriginalName("StringTableId_GiftCDKey_UnUsed3")]
	StringTableId_GiftCDKey_UnUsed3 = 452,
	[OriginalName("StringTableId_GiftCDKey_UnUsed4")]
	StringTableId_GiftCDKey_UnUsed4 = 453,
	[OriginalName("StringTableId_GiftCDKey_OK")]
	StringTableId_GiftCDKey_OK = 454,
	[OriginalName("StringTableId_GiftCDKey_Exception2")]
	StringTableId_GiftCDKey_Exception2 = 455,
	[OriginalName("StringTableId_GiftCDKey_UseOver")]
	StringTableId_GiftCDKey_UseOver = 456,
	[OriginalName("StringTableId_EnchantReplaceItem")]
	StringTableId_EnchantReplaceItem = 457,
	[OriginalName("StringTableId_ArenaRankNum")]
	StringTableId_ArenaRankNum = 458,
	[OriginalName("StringTableId_CaveRaidSelectItemConfirm")]
	StringTableId_CaveRaidSelectItemConfirm = 459,
	[OriginalName("StringTableId_CaveRaidSelectItemRunning")]
	StringTableId_CaveRaidSelectItemRunning = 460,
	[OriginalName("StringTableId_DispatchDetailAssistInfo")]
	StringTableId_DispatchDetailAssistInfo = 461,
	[OriginalName("StringTableId_SoulIntensifyExpFull")]
	StringTableId_SoulIntensifyExpFull = 462,
	[OriginalName("StringTableId_SoulIntensifyExLoss")]
	StringTableId_SoulIntensifyExLoss = 463,
	[OriginalName("StringTableId_DispatchDetailShareInfo")]
	StringTableId_DispatchDetailShareInfo = 464,
	[OriginalName("StringTableId_DelegateLockCondPrestige")]
	StringTableId_DelegateLockCondPrestige = 465,
	[OriginalName("StringTableId_DelegateLockCondPlayerLevel")]
	StringTableId_DelegateLockCondPlayerLevel = 466,
	[OriginalName("StringTableId_MountainRiversShare")]
	StringTableId_MountainRiversShare = 467,
	[OriginalName("StringTableId_MountainRiversAssist")]
	StringTableId_MountainRiversAssist = 468,
	[OriginalName("StringTableId_ArenaShare")]
	StringTableId_ArenaShare = 469,
	[OriginalName("StringTableId_MountainRiversShare_Success")]
	StringTableId_MountainRiversShare_Success = 470,
	[OriginalName("StringTableId_MountainRiversAssist_Success")]
	StringTableId_MountainRiversAssist_Success = 471,
	[OriginalName("StringTableId_WithdrawTimeout")]
	StringTableId_WithdrawTimeout = 472,
	[OriginalName("StringTableId_WithdrawCannotUse")]
	StringTableId_WithdrawCannotUse = 473,
	[OriginalName("StringTableId_WithdrawFirstRoundUseTips")]
	StringTableId_WithdrawFirstRoundUseTips = 474,
	[OriginalName("StringTableId_MsgBox_BattleFailedAskWithdraw")]
	StringTableId_MsgBox_BattleFailedAskWithdraw = 475,
	[OriginalName("StringTableId_BattleFailedWithdrawTips")]
	StringTableId_BattleFailedWithdrawTips = 476,
	[OriginalName("StringTableId_Discount")]
	StringTableId_Discount = 477,
	[OriginalName("StringTableId_ShrineAccTimes")]
	StringTableId_ShrineAccTimes = 478,
	[OriginalName("StringTableId_ArrestSweepNameFormat")]
	StringTableId_ArrestSweepNameFormat = 479,
	[OriginalName("StringTableId_BuyAsk")]
	StringTableId_BuyAsk = 480,
	[OriginalName("StringTableId_MsgBox_LoginClearData")]
	StringTableId_MsgBox_LoginClearData = 481,
	[OriginalName("StringTableId_CaveraidOverridePray")]
	StringTableId_CaveraidOverridePray = 482,
	[OriginalName("StringTableId_CaveRaidDeadWinRestart")]
	StringTableId_CaveRaidDeadWinRestart = 483,
	[OriginalName("StringTableId_UnchartedActivityShowEndTime")]
	StringTableId_UnchartedActivityShowEndTime = 484,
	[OriginalName("StringTableId_UnchartedActivityRewardEndTime")]
	StringTableId_UnchartedActivityRewardEndTime = 485,
	[OriginalName("StringTableId_UnchartedActivityDateTimeFormat")]
	StringTableId_UnchartedActivityDateTimeFormat = 486,
	[OriginalName("StringTableId_UnLock")]
	StringTableId_UnLock = 487,
	[OriginalName("StringTableId_VoiceMessageTimeFormatStr")]
	StringTableId_VoiceMessageTimeFormatStr = 488,
	[OriginalName("StringTableId_VoiceMessageTimeShortTip")]
	StringTableId_VoiceMessageTimeShortTip = 489,
	[OriginalName("StringTableId_VoiceMessageTimeOutTip")]
	StringTableId_VoiceMessageTimeOutTip = 490,
	[OriginalName("StringTableId_SettingQualityTip2")]
	StringTableId_SettingQualityTip2 = 491,
	[OriginalName("StringTableId_ChangeSkinSuccess")]
	StringTableId_ChangeSkinSuccess = 492,
	[OriginalName("StringTableId_LevelTip1")]
	StringTableId_LevelTip1 = 493,
	[OriginalName("StringTableId_StriangeMazeTip1")]
	StringTableId_StriangeMazeTip1 = 494,
	[OriginalName("StringTableId_StriangeMazeTip2")]
	StringTableId_StriangeMazeTip2 = 495,
	[OriginalName("StringTableId_ComposeSelectCardTip2")]
	StringTableId_ComposeSelectCardTip2 = 496,
	[OriginalName("StringTableId_ActivityTime")]
	StringTableId_ActivityTime = 497,
	[OriginalName("StringTableId_RankTypeSingleChar")]
	StringTableId_RankTypeSingleChar = 498,
	[OriginalName("StringTableId_RechargeZLError_1")]
	StringTableId_RechargeZLError_1 = 499,
	[OriginalName("StringTableId_RechargeZLError_2")]
	StringTableId_RechargeZLError_2 = 500,
	[OriginalName("StringTableId_RechargeZLError_3")]
	StringTableId_RechargeZLError_3 = 501,
	[OriginalName("StringTableId_RechargeZLError_4")]
	StringTableId_RechargeZLError_4 = 502,
	[OriginalName("StringTableId_RechargeZLError_5")]
	StringTableId_RechargeZLError_5 = 503,
	[OriginalName("StringTableId_RechargeZLError_6")]
	StringTableId_RechargeZLError_6 = 504,
	[OriginalName("StringTableId_RechargeZLError_7")]
	StringTableId_RechargeZLError_7 = 505,
	[OriginalName("StringTableId_RechargeZLError_8")]
	StringTableId_RechargeZLError_8 = 506,
	[OriginalName("StringTableId_RechargeZLError_9")]
	StringTableId_RechargeZLError_9 = 507,
	[OriginalName("StringTableId_RechargeZLError_10")]
	StringTableId_RechargeZLError_10 = 508,
	[OriginalName("StringTableId_GuildDynamicSpeed_1")]
	StringTableId_GuildDynamicSpeed_1 = 509,
	[OriginalName("StringTableId_GuildDynamicSpeed_2")]
	StringTableId_GuildDynamicSpeed_2 = 510,
	[OriginalName("StringTableId_GuildDynamicSpeed_3")]
	StringTableId_GuildDynamicSpeed_3 = 511,
	[OriginalName("StringTableId_GuildDynamicSpeed_4")]
	StringTableId_GuildDynamicSpeed_4 = 512,
	[OriginalName("StringTableId_GuildDynamicDelegate_1")]
	StringTableId_GuildDynamicDelegate_1 = 513,
	[OriginalName("StringTableId_GuildDynamicDelegate_2")]
	StringTableId_GuildDynamicDelegate_2 = 514,
	[OriginalName("StringTableId_GuildDisbandNtf")]
	StringTableId_GuildDisbandNtf = 515,
	[OriginalName("StringTableId_GuildDisband")]
	StringTableId_GuildDisband = 516,
	[OriginalName("StringTableId_ActivityAppointment")]
	StringTableId_ActivityAppointment = 517,
	[OriginalName("StringTableId_GetBtnText")]
	StringTableId_GetBtnText = 518,
	[OriginalName("StringTableId_GotBtnText")]
	StringTableId_GotBtnText = 519,
	[OriginalName("StringTableId_ActivityTurnTableReward_1")]
	StringTableId_ActivityTurnTableReward_1 = 520,
	[OriginalName("StringTableId_ActivityTurnTableReward")]
	StringTableId_ActivityTurnTableReward = 521,
	[OriginalName("StringTableId_ActivityRebates")]
	StringTableId_ActivityRebates = 522,
	[OriginalName("StringTableId_CaveRaidDeadWinWithdraw")]
	StringTableId_CaveRaidDeadWinWithdraw = 523,
	[OriginalName("StringTableId_VoucherBuy")]
	StringTableId_VoucherBuy = 524,
	[OriginalName("StringTableId_Voucher")]
	StringTableId_Voucher = 525,
	[OriginalName("StringTableId_GuildDynamicDelegate_3")]
	StringTableId_GuildDynamicDelegate_3 = 526,
	[OriginalName("StringTableId_BuyEnergyTip3")]
	StringTableId_BuyEnergyTip3 = 527,
	[OriginalName("StringTableId_BuyEnergyTip4")]
	StringTableId_BuyEnergyTip4 = 528,
	[OriginalName("StringTableId_SelectScroll")]
	StringTableId_SelectScroll = 529,
	[OriginalName("StringTableId_CopyToClipboard")]
	StringTableId_CopyToClipboard = 530,
	[OriginalName("StringTableId_Withdrawhavenotusetips")]
	StringTableId_Withdrawhavenotusetips = 531,
	[OriginalName("StringTableId_GMTMissionLockTip")]
	StringTableId_GMTMissionLockTip = 532,
	[OriginalName("StringTableId_ScrollUnLoad")]
	StringTableId_ScrollUnLoad = 533,
	[OriginalName("StringTableId_WayPointLock")]
	StringTableId_WayPointLock = 534,
	[OriginalName("StringTableId_MailDelete")]
	StringTableId_MailDelete = 535,
	[OriginalName("StringTableId_ItemLock")]
	StringTableId_ItemLock = 536,
	[OriginalName("StringTableId_ItemUnLock")]
	StringTableId_ItemUnLock = 537,
	[OriginalName("StringTableId_SoulLock")]
	StringTableId_SoulLock = 538,
	[OriginalName("StringTableId_SoulUnlock")]
	StringTableId_SoulUnlock = 539,
	[OriginalName("StringTableId_SDKErrorDopayContinue")]
	StringTableId_SDKErrorDopayContinue = 540,
	[OriginalName("StringTableId_ArenaSeasonTimeText")]
	StringTableId_ArenaSeasonTimeText = 541,
	[OriginalName("StringTableId_GiftBuyGroup")]
	StringTableId_GiftBuyGroup = 542,
	[OriginalName("StringTableId_ConfirmDefaultSince")]
	StringTableId_ConfirmDefaultSince = 543,
	[OriginalName("StringTableId_MountainRiversTouchTips")]
	StringTableId_MountainRiversTouchTips = 544,
	[OriginalName("StringTableId_PCSaveSucceed")]
	StringTableId_PCSaveSucceed = 545,
	[OriginalName("StringTableId_NotEnoughToPay")]
	StringTableId_NotEnoughToPay = 546,
	[OriginalName("StringTableId_MountainRiversDelegateMissionShareSuccess")]
	StringTableId_MountainRiversDelegateMissionShareSuccess = 547,
	[OriginalName("StringTableId_MountainRiversDelegateMissionCooperateSuccess")]
	StringTableId_MountainRiversDelegateMissionCooperateSuccess = 548,
	[OriginalName("StringTableId_SkinTicketNotEnoughToPay")]
	StringTableId_SkinTicketNotEnoughToPay = 549,
	[OriginalName("StringTableId_GiftCDKey_Limit")]
	StringTableId_GiftCDKey_Limit = 550,
	[OriginalName("StringTableId_GiftCDKey_LimitOver")]
	StringTableId_GiftCDKey_LimitOver = 551,
	[OriginalName("StringTableId_ScrollInLayed")]
	StringTableId_ScrollInLayed = 552,
	[OriginalName("StringTableId_Chat_PlayerMutedTip2")]
	StringTableId_Chat_PlayerMutedTip2 = 553,
	[OriginalName("StringTableId_ScrollInFull")]
	StringTableId_ScrollInFull = 554,
	[OriginalName("StringTableId_NewYearChallgeLimit")]
	StringTableId_NewYearChallgeLimit = 555,
	[OriginalName("StringTableId_EventReviewTip1")]
	StringTableId_EventReviewTip1 = 556,
	[OriginalName("StringTableId_EventReviewTip2")]
	StringTableId_EventReviewTip2 = 557,
	[OriginalName("StringTableId_SaveArenaDefendMapSucceed")]
	StringTableId_SaveArenaDefendMapSucceed = 558,
	[OriginalName("StringTableId_StoreWayPointLock")]
	StringTableId_StoreWayPointLock = 559,
	[OriginalName("StringTableId_EventReviewTip3")]
	StringTableId_EventReviewTip3 = 560,
	[OriginalName("StringTableId_EventReviewTip4")]
	StringTableId_EventReviewTip4 = 561,
	[OriginalName("StringTableId_UnchartedActivityEnded")]
	StringTableId_UnchartedActivityEnded = 563,
	[OriginalName("StringTableId_ActivityUnLockAfterDays")]
	StringTableId_ActivityUnLockAfterDays = 564,
	[OriginalName("StringTableId_SystemTextSpeedUpPublish")]
	StringTableId_SystemTextSpeedUpPublish = 565,
	[OriginalName("StringTableId_SystemTextAssistPublish")]
	StringTableId_SystemTextAssistPublish = 566,
	[OriginalName("StringTableId_SystemTextMirrorPublish")]
	StringTableId_SystemTextMirrorPublish = 567,
	[OriginalName("StringTableId_SystemTextMySpeedUpReturn")]
	StringTableId_SystemTextMySpeedUpReturn = 568,
	[OriginalName("StringTableId_SystemTextMyAssistReturn")]
	StringTableId_SystemTextMyAssistReturn = 569,
	[OriginalName("StringTableId_SystemTextBeSpeedUpReturn")]
	StringTableId_SystemTextBeSpeedUpReturn = 570,
	[OriginalName("StringTableId_SystemTextBeAssistReturn")]
	StringTableId_SystemTextBeAssistReturn = 571,
	[OriginalName("StringTableId_StriangeMazeTip3")]
	StringTableId_StriangeMazeTip3 = 572,
	[OriginalName("StringTableId_UnLockChrAchieve")]
	StringTableId_UnLockChrAchieve = 573,
	[OriginalName("StringTableId_UnLockChrAchieveLvLimit")]
	StringTableId_UnLockChrAchieveLvLimit = 574,
	[OriginalName("StringTableId_SkipVideo")]
	StringTableId_SkipVideo = 575,
	[OriginalName("StringTableId_GuildExpeditPrepared")]
	StringTableId_GuildExpeditPrepared = 576,
	[OriginalName("StringTableId_GuildExpeditUnderway")]
	StringTableId_GuildExpeditUnderway = 577,
	[OriginalName("StringTableId_GuildExpeditEnd")]
	StringTableId_GuildExpeditEnd = 578,
	[OriginalName("StringTableId_InBattleBuyWithdrawTips")]
	StringTableId_InBattleBuyWithdrawTips = 579,
	[OriginalName("StringTableId_MoziEndTurn")]
	StringTableId_MoziEndTurn = 580,
	[OriginalName("StringTableId_MoziEndSurvive")]
	StringTableId_MoziEndSurvive = 581,
	[OriginalName("StringTableId_MoziNoCore")]
	StringTableId_MoziNoCore = 582,
	[OriginalName("StringTableId_MoziNoSkillEnum")]
	StringTableId_MoziNoSkillEnum = 583,
	[OriginalName("StringTableId_MoziChallengeLimit")]
	StringTableId_MoziChallengeLimit = 584,
	[OriginalName("StringTableId_MoziSkillInfo")]
	StringTableId_MoziSkillInfo = 585,
	[OriginalName("StringTableId_MoziSkillUnlockInfo")]
	StringTableId_MoziSkillUnlockInfo = 586,
	[OriginalName("StringTableId_MoziUnlockTipsInfo")]
	StringTableId_MoziUnlockTipsInfo = 587,
	[OriginalName("StringTableId_MoziNoTalentInfo")]
	StringTableId_MoziNoTalentInfo = 588,
	[OriginalName("StringTableId_CaveRaidReviveActor")]
	StringTableId_CaveRaidReviveActor = 589,
	[OriginalName("StringTableId_MoziUnlockTimeInfo")]
	StringTableId_MoziUnlockTimeInfo = 590,
	[OriginalName("StringTableId_MoziTaskInfo")]
	StringTableId_MoziTaskInfo = 591,
	[OriginalName("StringTableId_MoziUnlockTimeInfo1")]
	StringTableId_MoziUnlockTimeInfo1 = 592,
	[OriginalName("StringTableId_MoziUnlockTimeInfo2")]
	StringTableId_MoziUnlockTimeInfo2 = 593,
	[OriginalName("StringTableId_MoziUnlockTimeInfo3")]
	StringTableId_MoziUnlockTimeInfo3 = 594,
	[OriginalName("StringTableId_MoziUnlockTimeInfo4")]
	StringTableId_MoziUnlockTimeInfo4 = 595,
	[OriginalName("StringTableId_BackFlowInfo")]
	StringTableId_BackFlowInfo = 596,
	[OriginalName("StringTableId_CharacterGrowSetupTip1")]
	StringTableId_CharacterGrowSetupTip1 = 597,
	[OriginalName("StringTableId_CharacterGrowSetupTip2")]
	StringTableId_CharacterGrowSetupTip2 = 598,
	[OriginalName("StringTableId_CharacterGrowSetupTip3")]
	StringTableId_CharacterGrowSetupTip3 = 599,
	[OriginalName("StringTableId_CharacterGrowSetupTip4")]
	StringTableId_CharacterGrowSetupTip4 = 600,
	[OriginalName("StringTableId_CharacterGrowSetupTip5")]
	StringTableId_CharacterGrowSetupTip5 = 601,
	[OriginalName("StringTableId_CharacterGrowSetupTip6")]
	StringTableId_CharacterGrowSetupTip6 = 602,
	[OriginalName("StringTableId_ComposeTip9")]
	StringTableId_ComposeTip9 = 603,
	[OriginalName("StringTableId_LoginTip1")]
	StringTableId_LoginTip1 = 604,
	[OriginalName("StringTableId_TeamLeaderTip1")]
	StringTableId_TeamLeaderTip1 = 605,
	[OriginalName("StringTableId_ChatTip1")]
	StringTableId_ChatTip1 = 606,
	[OriginalName("StringTableId_CharacterFullLevelTip1")]
	StringTableId_CharacterFullLevelTip1 = 607,
	[OriginalName("StringTableId_BattleAssetNotActive")]
	StringTableId_BattleAssetNotActive = 608,
	[OriginalName("StringTableId_ComposeTip10")]
	StringTableId_ComposeTip10 = 609,
	[OriginalName("StringTableId_GuildJoinHint")]
	StringTableId_GuildJoinHint = 610,
	[OriginalName("StringTableId_PvpTip1")]
	StringTableId_PvpTip1 = 611,
	[OriginalName("StringTableId_PvpTip2")]
	StringTableId_PvpTip2 = 612,
	[OriginalName("StringTableId_CaveRaidSelectItemConfirmDanger")]
	StringTableId_CaveRaidSelectItemConfirmDanger = 613,
	[OriginalName("StringTableId_ArenaBattleReportVersionNotMatching")]
	StringTableId_ArenaBattleReportVersionNotMatching = 614,
	[OriginalName("StringTableId_DelegateMissionTimeOut")]
	StringTableId_DelegateMissionTimeOut = 615,
	[OriginalName("StringTableId_UnchartedMissionRequestMsgBox")]
	StringTableId_UnchartedMissionRequestMsgBox = 616,
	[OriginalName("StringTableId_ExchangeStoreTip1")]
	StringTableId_ExchangeStoreTip1 = 617,
	[OriginalName("StringTableId_ExchangeStoreTip2")]
	StringTableId_ExchangeStoreTip2 = 618,
	[OriginalName("StringTableId_OldRegionTip1")]
	StringTableId_OldRegionTip1 = 619,
	[OriginalName("StringTableId_Character_Property")]
	StringTableId_Character_Property = 620,
	[OriginalName("StringTableId_AchieveWinRestart")]
	StringTableId_AchieveWinRestart = 621,
	[OriginalName("StringTableId_AchieveWinWithdraw")]
	StringTableId_AchieveWinWithdraw = 622,
	[OriginalName("StringTableId_ChasmExchange")]
	StringTableId_ChasmExchange = 623,
	[OriginalName("StringTableId_ChasmScoreUnlock")]
	StringTableId_ChasmScoreUnlock = 624,
	[OriginalName("StringTableId_ChasmTimeUnlock")]
	StringTableId_ChasmTimeUnlock = 625,
	[OriginalName("StringTableId_ChasmSubmitItem")]
	StringTableId_ChasmSubmitItem = 626,
	[OriginalName("StringTableId_ChasmBossRewardHint")]
	StringTableId_ChasmBossRewardHint = 627,
	[OriginalName("StringTableId_SoulNeedUnLock")]
	StringTableId_SoulNeedUnLock = 628,
	[OriginalName("StringTableId_OldRegionRankLevelTitle")]
	StringTableId_OldRegionRankLevelTitle = 629,
	[OriginalName("StringTableId_OldRegionRankTotalTitle")]
	StringTableId_OldRegionRankTotalTitle = 630,
	[OriginalName("StringTableId_OldRegionRankGaodi")]
	StringTableId_OldRegionRankGaodi = 631,
	[OriginalName("StringTableId_OldRegionRankTianqian")]
	StringTableId_OldRegionRankTianqian = 632,
	[OriginalName("StringTableId_DissolveSoulTip1")]
	StringTableId_DissolveSoulTip1 = 633,
	[OriginalName("StringTableId_DissolveSoulTip2")]
	StringTableId_DissolveSoulTip2 = 634,
	[OriginalName("StringTableId_ChasmBossUnlock")]
	StringTableId_ChasmBossUnlock = 635,
	[OriginalName("StringTableId_ChasmBossUnlock2")]
	StringTableId_ChasmBossUnlock2 = 636,
	[OriginalName("StringTableId_ChasmBossUnlock3")]
	StringTableId_ChasmBossUnlock3 = 637,
	[OriginalName("StringTableId_ChasmDonate")]
	StringTableId_ChasmDonate = 638,
	[OriginalName("StringTableId_DissolveSoulTip3")]
	StringTableId_DissolveSoulTip3 = 639,
	[OriginalName("StringTableId_RankTypeGuildBattlePower")]
	StringTableId_RankTypeGuildBattlePower = 640,
	[OriginalName("StringTableId_GuildRankName")]
	StringTableId_GuildRankName = 641,
	[OriginalName("StringTableId_RankCharImage")]
	StringTableId_RankCharImage = 642,
	[OriginalName("StringTableId_RankCharName")]
	StringTableId_RankCharName = 643,
	[OriginalName("StringTableId_BagDisCardTip1")]
	StringTableId_BagDisCardTip1 = 644,
	[OriginalName("StringTableId_BagDisCardTip2")]
	StringTableId_BagDisCardTip2 = 645,
	[OriginalName("StringTableId_ArenaSeasonSettlement")]
	StringTableId_ArenaSeasonSettlement = 646,
	[OriginalName("StringTableId_CannotRemoveLastFormationActor")]
	StringTableId_CannotRemoveLastFormationActor = 647,
	[OriginalName("StringTableId_ArenaEnemyEscape")]
	StringTableId_ArenaEnemyEscape = 648,
	[OriginalName("StringTableId_BattleVote2Retreat")]
	StringTableId_BattleVote2Retreat = 649,
	[OriginalName("StringTableId_BattleForce2Retreat")]
	StringTableId_BattleForce2Retreat = 650,
	[OriginalName("StringTableId_BattleVoteOfRefuseText")]
	StringTableId_BattleVoteOfRefuseText = 651,
	[OriginalName("StringTableId_BuddhaTips1")]
	StringTableId_BuddhaTips1 = 652,
	[OriginalName("StringTableId_BuddhaTips2")]
	StringTableId_BuddhaTips2 = 653,
	[OriginalName("StringTableId_BuddhaTips3")]
	StringTableId_BuddhaTips3 = 654,
	[OriginalName("StringTableId_BuddhaTips4")]
	StringTableId_BuddhaTips4 = 655,
	[OriginalName("StringTableId_SoulLimitFull")]
	StringTableId_SoulLimitFull = 656,
	[OriginalName("StringTableId_MirrorTip1")]
	StringTableId_MirrorTip1 = 657,
	[OriginalName("StringTableId_BuddhaTips5")]
	StringTableId_BuddhaTips5 = 658,
	[OriginalName("StringTableId_MessageBox_DontShowThisLogin")]
	StringTableId_MessageBox_DontShowThisLogin = 659,
	[OriginalName("StringTableId_MirrorUnlockTip1")]
	StringTableId_MirrorUnlockTip1 = 660,
	[OriginalName("StringTableId_DissolveSoulTip4")]
	StringTableId_DissolveSoulTip4 = 661,
	[OriginalName("StringTableId_Confirm")]
	StringTableId_Confirm = 662,
	[OriginalName("StringTableId_FiringRange")]
	StringTableId_FiringRange = 663,
	[OriginalName("StringTableId_MoveXSteps")]
	StringTableId_MoveXSteps = 664,
	[OriginalName("StringTableId_DontShowThisLogin")]
	StringTableId_DontShowThisLogin = 665,
	[OriginalName("StringTableId_Default")]
	StringTableId_Default = 666,
	[OriginalName("StringTableId_Skip")]
	StringTableId_Skip = 667,
	[OriginalName("StringTableId_BattleType_OldRegionTeam")]
	StringTableId_BattleType_OldRegionTeam = 668,
	[OriginalName("StringTableId_BattleFormationSuccessful")]
	StringTableId_BattleFormationSuccessful = 669,
	[OriginalName("StringTableId_StageClear")]
	StringTableId_StageClear = 670,
	[OriginalName("StringTableId_SkillXActivated")]
	StringTableId_SkillXActivated = 671,
	[OriginalName("StringTableId_RemainXSecsBeforeBattle")]
	StringTableId_RemainXSecsBeforeBattle = 672,
	[OriginalName("StringTableId_UnreadXCountMsg")]
	StringTableId_UnreadXCountMsg = 673,
	[OriginalName("StringTableId_QConfirmToQuitGame")]
	StringTableId_QConfirmToQuitGame = 674,
	[OriginalName("StringTableId_LevelXIsNotOpenYet")]
	StringTableId_LevelXIsNotOpenYet = 675,
	[OriginalName("StringTableId_ExtraAddition")]
	StringTableId_ExtraAddition = 676,
	[OriginalName("StringTableId_Condition")]
	StringTableId_Condition = 677,
	[OriginalName("StringTableId_ExtraScore")]
	StringTableId_ExtraScore = 678,
	[OriginalName("StringTableId_CombatCapability")]
	StringTableId_CombatCapability = 679,
	[OriginalName("StringTableId_FalseDescription")]
	StringTableId_FalseDescription = 680,
	[OriginalName("StringTableId_QQuitWillLoseStonePrintResultConfirm")]
	StringTableId_QQuitWillLoseStonePrintResultConfirm = 681,
	[OriginalName("StringTableId_Unfinished")]
	StringTableId_Unfinished = 682,
	[OriginalName("StringTableId_NotUnlocked")]
	StringTableId_NotUnlocked = 683,
	[OriginalName("StringTableId_AlreadyFinished")]
	StringTableId_AlreadyFinished = 684,
	[OriginalName("StringTableId_Executing")]
	StringTableId_Executing = 685,
	[OriginalName("StringTableId_XYFormat_NoviceGuideIsExecutingID_X_Executing_Y")]
	StringTableId_XYFormat_NoviceGuideIsExecutingID_X_Executing_Y = 686,
	[OriginalName("StringTableId_DateFormat_MMMonthDDDay_HH_mm")]
	StringTableId_DateFormat_MMMonthDDDay_HH_mm = 687,
	[OriginalName("StringTableId_WhoIsIt")]
	StringTableId_WhoIsIt = 688,
	[OriginalName("StringTableId_InvalidLevel")]
	StringTableId_InvalidLevel = 689,
	[OriginalName("StringTableId_January")]
	StringTableId_January = 690,
	[OriginalName("StringTableId_February")]
	StringTableId_February = 691,
	[OriginalName("StringTableId_March")]
	StringTableId_March = 692,
	[OriginalName("StringTableId_April")]
	StringTableId_April = 693,
	[OriginalName("StringTableId_May")]
	StringTableId_May = 694,
	[OriginalName("StringTableId_June")]
	StringTableId_June = 695,
	[OriginalName("StringTableId_July")]
	StringTableId_July = 696,
	[OriginalName("StringTableId_August")]
	StringTableId_August = 697,
	[OriginalName("StringTableId_September")]
	StringTableId_September = 698,
	[OriginalName("StringTableId_October")]
	StringTableId_October = 699,
	[OriginalName("StringTableId_November")]
	StringTableId_November = 700,
	[OriginalName("StringTableId_December")]
	StringTableId_December = 701,
	[OriginalName("StringTableId_UnitMinute")]
	StringTableId_UnitMinute = 702,
	[OriginalName("StringTableId_QTryAgainReconnectAfterMultipleFailures")]
	StringTableId_QTryAgainReconnectAfterMultipleFailures = 703,
	[OriginalName("StringTableId_ThisAccountHasBeenBanned")]
	StringTableId_ThisAccountHasBeenBanned = 704,
	[OriginalName("StringTableId_XFormat_Reason_X")]
	StringTableId_XFormat_Reason_X = 705,
	[OriginalName("StringTableId_YFormat_RemainingTime_Y_Minutes")]
	StringTableId_YFormat_RemainingTime_Y_Minutes = 706,
	[OriginalName("StringTableId_XYFormat_X_Month_Y_Day")]
	StringTableId_XYFormat_X_Month_Y_Day = 707,
	[OriginalName("StringTableId_TeamLeader")]
	StringTableId_TeamLeader = 708,
	[OriginalName("StringTableId_TeamMember")]
	StringTableId_TeamMember = 709,
	[OriginalName("StringTableId_UnknownMountainRiverTask")]
	StringTableId_UnknownMountainRiverTask = 710,
	[OriginalName("StringTableId_DefaultIsMaxAndCannotModify")]
	StringTableId_DefaultIsMaxAndCannotModify = 711,
	[OriginalName("StringTableId_XFormat_X_Is_Executing")]
	StringTableId_XFormat_X_Is_Executing = 712,
	[OriginalName("StringTableId_FalseData")]
	StringTableId_FalseData = 713,
	[OriginalName("StringTableId_XFormat_X_Hour")]
	StringTableId_XFormat_X_Hour = 714,
	[OriginalName("StringTableId_XFormat_X_Day")]
	StringTableId_XFormat_X_Day = 715,
	[OriginalName("StringTableId_XFormat_X_Month")]
	StringTableId_XFormat_X_Month = 716,
	[OriginalName("StringTableId_DidNotFillIn")]
	StringTableId_DidNotFillIn = 717,
	[OriginalName("StringTableId_RefreshAfterwards")]
	StringTableId_RefreshAfterwards = 718,
	[OriginalName("StringTableId_QConfirmToOpenOpeningAnimation")]
	StringTableId_QConfirmToOpenOpeningAnimation = 719,
	[OriginalName("StringTableId_PeakArenaSeasonRemain")]
	StringTableId_PeakArenaSeasonRemain = 720,
	[OriginalName("StringTableId_PeakArenaSeasonEnd")]
	StringTableId_PeakArenaSeasonEnd = 721,
	[OriginalName("StringTableId_PeakArenaCommonTips_1")]
	StringTableId_PeakArenaCommonTips_1 = 722,
	[OriginalName("StringTableId_PeakArenaCommonTips_2")]
	StringTableId_PeakArenaCommonTips_2 = 723,
	[OriginalName("StringTableId_PeakArenaCommonTips_3")]
	StringTableId_PeakArenaCommonTips_3 = 724,
	[OriginalName("StringTableId_PeakArenaCommonTips_4")]
	StringTableId_PeakArenaCommonTips_4 = 725,
	[OriginalName("StringTableId_PeakArenaCommonTips_5")]
	StringTableId_PeakArenaCommonTips_5 = 726,
	[OriginalName("StringTableId_PeakArenaCommonTips_6")]
	StringTableId_PeakArenaCommonTips_6 = 727,
	[OriginalName("StringTableId_PeakArenaCommonTips_7")]
	StringTableId_PeakArenaCommonTips_7 = 728,
	[OriginalName("StringTableId_PeakArenaCommonTips_8")]
	StringTableId_PeakArenaCommonTips_8 = 729,
	[OriginalName("StringTableId_PeakArenaCommonTips_9")]
	StringTableId_PeakArenaCommonTips_9 = 730,
	[OriginalName("StringTableId_PeakArenaCommonTips_10")]
	StringTableId_PeakArenaCommonTips_10 = 731,
	[OriginalName("StringTableId_PeakArenaSeasonComingSoon")]
	StringTableId_PeakArenaSeasonComingSoon = 732,
	[OriginalName("StringTableId_NotInRank")]
	StringTableId_NotInRank = 733,
	[OriginalName("StringTableId_Select_Same_Soul")]
	StringTableId_Select_Same_Soul = 734,
	[OriginalName("StringTableId_CongratulationPeakArenaGradeUp")]
	StringTableId_CongratulationPeakArenaGradeUp = 735,
	[OriginalName("StringTableId_OOAPTip1")]
	StringTableId_OOAPTip1 = 736,
	[OriginalName("StringTableId_OOAPTip2")]
	StringTableId_OOAPTip2 = 737,
	[OriginalName("StringTableId_NoDailyLevel")]
	StringTableId_NoDailyLevel = 738,
	[OriginalName("StringTableId_GuildRecruitChatTip")]
	StringTableId_GuildRecruitChatTip = 739,
	[OriginalName("StringTableId_SoulSetTip1")]
	StringTableId_SoulSetTip1 = 740,
	[OriginalName("StringTableId_OldRegionTip2")]
	StringTableId_OldRegionTip2 = 741,
	[OriginalName("StringTableId_SoulSetTip2")]
	StringTableId_SoulSetTip2 = 742,
	[OriginalName("StringTableId_SoulSetTip3")]
	StringTableId_SoulSetTip3 = 743,
	[OriginalName("StringTableId_SoulSetTip4")]
	StringTableId_SoulSetTip4 = 744,
	[OriginalName("StringTableId_SoulSetTip5")]
	StringTableId_SoulSetTip5 = 745,
	[OriginalName("StringTableId_SoulSetTip6")]
	StringTableId_SoulSetTip6 = 746,
	[OriginalName("StringTableId_SoulSetTip7")]
	StringTableId_SoulSetTip7 = 747,
	[OriginalName("StringTableId_SoulSetTip8")]
	StringTableId_SoulSetTip8 = 748,
	[OriginalName("StringTableId_SoulSetTip9")]
	StringTableId_SoulSetTip9 = 749,
	[OriginalName("StringTableId_SoulSetTip10")]
	StringTableId_SoulSetTip10 = 750,
	[OriginalName("StringTableId_PeakArenaMatchTime")]
	StringTableId_PeakArenaMatchTime = 751,
	[OriginalName("StringTableId_GuildRecruitSuccess")]
	StringTableId_GuildRecruitSuccess = 752,
	[OriginalName("StringTableId_GuildInviteSuccess")]
	StringTableId_GuildInviteSuccess = 753,
	[OriginalName("StringTableId_EmptyInput")]
	StringTableId_EmptyInput = 754,
	[OriginalName("StringTableId_SoulSetTip11")]
	StringTableId_SoulSetTip11 = 755,
	[OriginalName("StringTableId_Save")]
	StringTableId_Save = 756,
	[OriginalName("StringTableId_New")]
	StringTableId_New = 757,
	[OriginalName("StringTableId_SoulSetDefName")]
	StringTableId_SoulSetDefName = 758,
	[OriginalName("StringTableId_PeakArenaBattleReportVersionNotMatching")]
	StringTableId_PeakArenaBattleReportVersionNotMatching = 759,
	[OriginalName("StringTableId_CharacterAddExpTip1")]
	StringTableId_CharacterAddExpTip1 = 760,
	[OriginalName("StringTableId_GuildInviteJumpHint")]
	StringTableId_GuildInviteJumpHint = 761,
	[OriginalName("StringTableId_NewPlayerNamePrefix")]
	StringTableId_NewPlayerNamePrefix = 762,
	[OriginalName("StringTableId_ActivityRewardTime")]
	StringTableId_ActivityRewardTime = 763,
	[OriginalName("StringTableId_ConfirmQuitShilipoGame")]
	StringTableId_ConfirmQuitShilipoGame = 764,
	[OriginalName("StringTableId_WaitActionEndUseWithdrawButton")]
	StringTableId_WaitActionEndUseWithdrawButton = 765,
	[OriginalName("StringTableId_ShilipoBuffA")]
	StringTableId_ShilipoBuffA = 766,
	[OriginalName("StringTableId_ShilipoBuffB")]
	StringTableId_ShilipoBuffB = 767,
	[OriginalName("StringTableId_ShilipoBuffC")]
	StringTableId_ShilipoBuffC = 768,
	[OriginalName("StringTableId_ShilipoBuffD")]
	StringTableId_ShilipoBuffD = 769,
	[OriginalName("StringTableId_ShilipoCanNotPlay")]
	StringTableId_ShilipoCanNotPlay = 770,
	[OriginalName("StringTableId_BattlePassPurchaseLevelTip")]
	StringTableId_BattlePassPurchaseLevelTip = 771,
	[OriginalName("StringTableId_NoActive")]
	StringTableId_NoActive = 772,
	[OriginalName("StringTableId_RealMoneySymbol")]
	StringTableId_RealMoneySymbol = 773,
	[OriginalName("StringTableId_BattlePassContainDescTip")]
	StringTableId_BattlePassContainDescTip = 774,
	[OriginalName("StringTableId_CharacterFragmentUnit")]
	StringTableId_CharacterFragmentUnit = 775,
	[OriginalName("StringTableId_DailyMissionTabStr")]
	StringTableId_DailyMissionTabStr = 776,
	[OriginalName("StringTableId_WeeklyMissionTabStr")]
	StringTableId_WeeklyMissionTabStr = 777,
	[OriginalName("StringTableId_ActivityMissionTabStr")]
	StringTableId_ActivityMissionTabStr = 778,
	[OriginalName("StringTableId_CatDiceCrystalNotEnough")]
	StringTableId_CatDiceCrystalNotEnough = 779,
	[OriginalName("StringTableId_CatDiceCrystalExchange")]
	StringTableId_CatDiceCrystalExchange = 780,
	[OriginalName("StringTableId_BossChallengeTip1")]
	StringTableId_BossChallengeTip1 = 781,
	[OriginalName("StringTableId_TimeEndTip")]
	StringTableId_TimeEndTip = 782,
	[OriginalName("StringTableId_ActivityNotOpen")]
	StringTableId_ActivityNotOpen = 783,
	[OriginalName("StringTableId_GiftBoughtTip")]
	StringTableId_GiftBoughtTip = 784,
	[OriginalName("StringTableId_BOSSChallengeUnlock")]
	StringTableId_BOSSChallengeUnlock = 785,
	[OriginalName("StringTableId_BOSSChallengePeriod")]
	StringTableId_BOSSChallengePeriod = 786,
	[OriginalName("StringTableId_BattlePassBagFullTip")]
	StringTableId_BattlePassBagFullTip = 787,
	[OriginalName("StringTableId_NoviceSpeedTime")]
	StringTableId_NoviceSpeedTime = 788,
	[OriginalName("StringTableId_NoviceSpeedLevel")]
	StringTableId_NoviceSpeedLevel = 789,
	[OriginalName("StringTableId_NoviceSpeedDetail")]
	StringTableId_NoviceSpeedDetail = 790,
	[OriginalName("StringTableId_XuanYuanDeadWinRestart")]
	StringTableId_XuanYuanDeadWinRestart = 791,
	[OriginalName("StringTableId_XuanYuanDeadWinWithdraw")]
	StringTableId_XuanYuanDeadWinWithdraw = 792,
	[OriginalName("StringTableId_XuanYuanTowerArea")]
	StringTableId_XuanYuanTowerArea = 793,
	[OriginalName("StringTableId_XuanYuanTowerResetTower")]
	StringTableId_XuanYuanTowerResetTower = 794,
	[OriginalName("StringTableId_XuanYuanTowerSelectCharacter")]
	StringTableId_XuanYuanTowerSelectCharacter = 795,
	[OriginalName("StringTableId_XuanYuanTowerReviveNone")]
	StringTableId_XuanYuanTowerReviveNone = 796,
	[OriginalName("StringTableId_XuanYuanTowerReviveTip")]
	StringTableId_XuanYuanTowerReviveTip = 797,
	[OriginalName("StringTableId_XuanYuanTowerReviveSuccess")]
	StringTableId_XuanYuanTowerReviveSuccess = 798,
	[OriginalName("StringTableId_FormationTip_WeaponStoneNotEquipped")]
	StringTableId_FormationTip_WeaponStoneNotEquipped = 799,
	[OriginalName("StringTableId_FormationTip_EquipNotEquipped")]
	StringTableId_FormationTip_EquipNotEquipped = 800,
	[OriginalName("StringTableId_FormationTip_WeaponStoneAndEquipNotEquipped")]
	StringTableId_FormationTip_WeaponStoneAndEquipNotEquipped = 801,
	[OriginalName("StringTableId_XuanYuanEnterAreaTip")]
	StringTableId_XuanYuanEnterAreaTip = 802,
	[OriginalName("StringTableId_SoulMergeLock")]
	StringTableId_SoulMergeLock = 803,
	[OriginalName("StringTableId_SoulMergeSuitNotMatch")]
	StringTableId_SoulMergeSuitNotMatch = 804,
	[OriginalName("StringTableId_SoulMergePropNotMatch")]
	StringTableId_SoulMergePropNotMatch = 805,
	[OriginalName("StringTableId_XuanYuanSwordChallgeLimit")]
	StringTableId_XuanYuanSwordChallgeLimit = 806,
	[OriginalName("StringTableId_ContinuousBattleCountDownTip")]
	StringTableId_ContinuousBattleCountDownTip = 807,
	[OriginalName("StringTableId_DustExchangeWarning")]
	StringTableId_DustExchangeWarning = 808,
	[OriginalName("StringTableId_MirrorTip2")]
	StringTableId_MirrorTip2 = 809,
	[OriginalName("StringTableId_WeeklyUnit")]
	StringTableId_WeeklyUnit = 810,
	[OriginalName("StringTableId_SundayTip")]
	StringTableId_SundayTip = 811,
	[OriginalName("StringTableId_JiuRuTowerMainTowerTip")]
	StringTableId_JiuRuTowerMainTowerTip = 812,
	[OriginalName("StringTableId_JiuRuTowerPropertyTowerTip")]
	StringTableId_JiuRuTowerPropertyTowerTip = 813,
	[OriginalName("StringTableId_ChallengeUnlockTip")]
	StringTableId_ChallengeUnlockTip = 814,
	[OriginalName("StringTableId_ChallengeRemainTimeTip")]
	StringTableId_ChallengeRemainTimeTip = 815,
	[OriginalName("StringTableId_LayerUnit")]
	StringTableId_LayerUnit = 816,
	[OriginalName("StringTableId_JiuRuTowerOpenTip")]
	StringTableId_JiuRuTowerOpenTip = 817,
	[OriginalName("StringTableId_StarCrystalAbandon")]
	StringTableId_StarCrystalAbandon = 818,
	[OriginalName("StringTableId_StarCrystalContinue")]
	StringTableId_StarCrystalContinue = 819,
	[OriginalName("StringTableId_JiuRuTowerSweepMaxEfficiencyTip")]
	StringTableId_JiuRuTowerSweepMaxEfficiencyTip = 820,
	[OriginalName("StringTableId_JiuRuTowerSweepIncreaseTip")]
	StringTableId_JiuRuTowerSweepIncreaseTip = 821,
	[OriginalName("StringTableId_JiuRuTowerSweepUnlockTip")]
	StringTableId_JiuRuTowerSweepUnlockTip = 822,
	[OriginalName("StringTableId_JiuRuTowerCondBuffUnlockTip")]
	StringTableId_JiuRuTowerCondBuffUnlockTip = 823,
	[OriginalName("StringTableId_WeaponDivineTip1")]
	StringTableId_WeaponDivineTip1 = 824,
	[OriginalName("StringTableId_WeaponDivineTip2")]
	StringTableId_WeaponDivineTip2 = 825,
	[OriginalName("StringTableId_WeaponDivineTip3")]
	StringTableId_WeaponDivineTip3 = 826,
	[OriginalName("StringTableId_WeaponDivineTip4")]
	StringTableId_WeaponDivineTip4 = 827,
	[OriginalName("StringTableId_CurProcessTip")]
	StringTableId_CurProcessTip = 828,
	[OriginalName("StringTableId_SoulMergeTip1")]
	StringTableId_SoulMergeTip1 = 829,
	[OriginalName("StringTableId_SoulMergeUI1")]
	StringTableId_SoulMergeUI1 = 830,
	[OriginalName("StringTableId_SoulPlanUI1")]
	StringTableId_SoulPlanUI1 = 831,
	[OriginalName("StringTableId_JiuRuTowerTowerUnlockTip")]
	StringTableId_JiuRuTowerTowerUnlockTip = 832,
	[OriginalName("StringTableId_JiuRuTowerGroupBuffTip")]
	StringTableId_JiuRuTowerGroupBuffTip = 833,
	[OriginalName("StringTableId_DiscountTitle")]
	StringTableId_DiscountTitle = 834,
	[OriginalName("StringTableId_DivineWeaponTip1")]
	StringTableId_DivineWeaponTip1 = 835,
	[OriginalName("StringTableId_DivineWeaponTip2")]
	StringTableId_DivineWeaponTip2 = 836,
	[OriginalName("StringTableId_DivineWeaponTip3")]
	StringTableId_DivineWeaponTip3 = 837,
	[OriginalName("StringTableId_DivineWeaponTip4")]
	StringTableId_DivineWeaponTip4 = 838,
	[OriginalName("StringTableId_DivineWeaponTip5")]
	StringTableId_DivineWeaponTip5 = 839,
	[OriginalName("StringTableId_JiuRuTowerAffixTitleValue")]
	StringTableId_JiuRuTowerAffixTitleValue = 840,
	[OriginalName("StringTableId_JiuRuTowerAffixTitlePattern")]
	StringTableId_JiuRuTowerAffixTitlePattern = 841,
	[OriginalName("StringTableId_HeroSortByPower")]
	StringTableId_HeroSortByPower = 842,
	[OriginalName("StringTableId_HeroSortByRarity")]
	StringTableId_HeroSortByRarity = 843,
	[OriginalName("StringTableId_HeroSortByLevel")]
	StringTableId_HeroSortByLevel = 844,
	[OriginalName("StringTableId_TeamIsFull")]
	StringTableId_TeamIsFull = 845,
	[OriginalName("StringTableId_AlreadyHasSameHero")]
	StringTableId_AlreadyHasSameHero = 846,
	[OriginalName("StringTableId_AlreadyInMyTeam")]
	StringTableId_AlreadyInMyTeam = 847,
	[OriginalName("StringTableId_AlreadyInSpareTeam")]
	StringTableId_AlreadyInSpareTeam = 848,
	[OriginalName("StringTableId_SaveSuccess")]
	StringTableId_SaveSuccess = 849,
	[OriginalName("StringTableId_CanntSaveForNotFull")]
	StringTableId_CanntSaveForNotFull = 850,
	[OriginalName("StringTableId_MercenaryMaxNum")]
	StringTableId_MercenaryMaxNum = 851,
	[OriginalName("StringTableId_MercenaryHasUpdate")]
	StringTableId_MercenaryHasUpdate = 852,
	[OriginalName("StringTableId_TeamNumFormatForOk")]
	StringTableId_TeamNumFormatForOk = 853,
	[OriginalName("StringTableId_TeamNumFormatForNotOk")]
	StringTableId_TeamNumFormatForNotOk = 854,
	[OriginalName("StringTableId_MercenaryCanntChangeSoulStone")]
	StringTableId_MercenaryCanntChangeSoulStone = 855,
	[OriginalName("StringTableId_MercenaryCanntChangeEquipment")]
	StringTableId_MercenaryCanntChangeEquipment = 856,
	[OriginalName("StringTableId_NeedSelectHero")]
	StringTableId_NeedSelectHero = 857,
	[OriginalName("StringTableId_CanntPickMore")]
	StringTableId_CanntPickMore = 858,
	[OriginalName("StringTableId_CanntBanMore")]
	StringTableId_CanntBanMore = 859,
	[OriginalName("StringTableId_CanntRemovePickedHero")]
	StringTableId_CanntRemovePickedHero = 860,
	[OriginalName("StringTableId_IPickHero")]
	StringTableId_IPickHero = 861,
	[OriginalName("StringTableId_IBanHero")]
	StringTableId_IBanHero = 862,
	[OriginalName("StringTableId_OpponentPickHero")]
	StringTableId_OpponentPickHero = 863,
	[OriginalName("StringTableId_OpponentBanHero")]
	StringTableId_OpponentBanHero = 864,
	[OriginalName("StringTableId_BluePick")]
	StringTableId_BluePick = 865,
	[OriginalName("StringTableId_BlueBan")]
	StringTableId_BlueBan = 866,
	[OriginalName("StringTableId_RedPick")]
	StringTableId_RedPick = 867,
	[OriginalName("StringTableId_RedBan")]
	StringTableId_RedBan = 868,
	[OriginalName("StringTableId_MyBannedHero")]
	StringTableId_MyBannedHero = 869,
	[OriginalName("StringTableId_OpponentBannedHero")]
	StringTableId_OpponentBannedHero = 870,
	[OriginalName("StringTableId_BlueBannedHero")]
	StringTableId_BlueBannedHero = 871,
	[OriginalName("StringTableId_RedBannedHero")]
	StringTableId_RedBannedHero = 872,
	[OriginalName("StringTableId_MaskOfOpponentPickHero")]
	StringTableId_MaskOfOpponentPickHero = 873,
	[OriginalName("StringTableId_MaskOfOpponentBanHero")]
	StringTableId_MaskOfOpponentBanHero = 874,
	[OriginalName("StringTableId_MaskOfBluePickHero")]
	StringTableId_MaskOfBluePickHero = 875,
	[OriginalName("StringTableId_MaskOfBlueBanHero")]
	StringTableId_MaskOfBlueBanHero = 876,
	[OriginalName("StringTableId_MaskOfRedPickHero")]
	StringTableId_MaskOfRedPickHero = 877,
	[OriginalName("StringTableId_MaskOfRedBanHero")]
	StringTableId_MaskOfRedBanHero = 878,
	[OriginalName("StringTableId_TagMyHero")]
	StringTableId_TagMyHero = 879,
	[OriginalName("StringTableId_TagOpponentHero")]
	StringTableId_TagOpponentHero = 880,
	[OriginalName("StringTableId_TagBlueHero")]
	StringTableId_TagBlueHero = 881,
	[OriginalName("StringTableId_TagRedHero")]
	StringTableId_TagRedHero = 882,
	[OriginalName("StringTableId_TitleReady")]
	StringTableId_TitleReady = 883,
	[OriginalName("StringTableId_TitleIAction")]
	StringTableId_TitleIAction = 884,
	[OriginalName("StringTableId_TitleOpponentAction")]
	StringTableId_TitleOpponentAction = 885,
	[OriginalName("StringTableId_TitleBlueAction")]
	StringTableId_TitleBlueAction = 886,
	[OriginalName("StringTableId_TitleRedAction")]
	StringTableId_TitleRedAction = 887,
	[OriginalName("StringTableId_TimeRefreshTip")]
	StringTableId_TimeRefreshTip = 888,
	[OriginalName("StringTableId_SelectCardWishResetTimeMax")]
	StringTableId_SelectCardWishResetTimeMax = 889,
	[OriginalName("StringTableId_SelectCardWishReset")]
	StringTableId_SelectCardWishReset = 890,
	[OriginalName("StringTableId_SelectCardWishSelect")]
	StringTableId_SelectCardWishSelect = 891,
	[OriginalName("StringTableId_SelectCardWishWarning1")]
	StringTableId_SelectCardWishWarning1 = 892,
	[OriginalName("StringTableId_GiveReputation")]
	StringTableId_GiveReputation = 893,
	[OriginalName("StringTableId_ReceiveReputation")]
	StringTableId_ReceiveReputation = 894,
	[OriginalName("StringTableId_SkinGiftTip1")]
	StringTableId_SkinGiftTip1 = 895,
	[OriginalName("StringTableId_StarCrystalWarningLv")]
	StringTableId_StarCrystalWarningLv = 896,
	[OriginalName("StringTableId_PeakArenaKOWaitOp")]
	StringTableId_PeakArenaKOWaitOp = 897,
	[OriginalName("StringTableId_PeakArenaKOWaitStart")]
	StringTableId_PeakArenaKOWaitStart = 898,
	[OriginalName("StringTableId_PeakArenaKONextRound")]
	StringTableId_PeakArenaKONextRound = 899,
	[OriginalName("StringTableId_PeakArenaUnknownEnemy")]
	StringTableId_PeakArenaUnknownEnemy = 900,
	[OriginalName("StringTableId_JiuRuLingNotEnoughTip")]
	StringTableId_JiuRuLingNotEnoughTip = 901,
	[OriginalName("StringTableId_JiuRuTowreChallengeTimeAddTip")]
	StringTableId_JiuRuTowreChallengeTimeAddTip = 902,
	[OriginalName("StringTableId_TimeTip")]
	StringTableId_TimeTip = 903,
	[OriginalName("StringTableId_ChallengeTip")]
	StringTableId_ChallengeTip = 904,
	[OriginalName("StringTableId_SoulPropRefineWarning1")]
	StringTableId_SoulPropRefineWarning1 = 905,
	[OriginalName("StringTableId_StarCrystalWarningShining")]
	StringTableId_StarCrystalWarningShining = 906,
	[OriginalName("StringTableId_SoulPropRefineWarning2")]
	StringTableId_SoulPropRefineWarning2 = 907,
	[OriginalName("StringTableId_SoulPropRefineWarning3")]
	StringTableId_SoulPropRefineWarning3 = 908,
	[OriginalName("StringTableId_RecommendSingleCharCapacity")]
	StringTableId_RecommendSingleCharCapacity = 909,
	[OriginalName("StringTableId_GuideRenameHint")]
	StringTableId_GuideRenameHint = 910,
	[OriginalName("StringTableId_SpringFestivalTip1")]
	StringTableId_SpringFestivalTip1 = 911,
	[OriginalName("StringTableId_SpringFestivalTip2")]
	StringTableId_SpringFestivalTip2 = 912,
	[OriginalName("StringTableId_SpringFestivalTip3")]
	StringTableId_SpringFestivalTip3 = 913,
	[OriginalName("StringTableId_SpringFestivalTip4")]
	StringTableId_SpringFestivalTip4 = 914,
	[OriginalName("StringTableId_BattleReportWallAttackerName")]
	StringTableId_BattleReportWallAttackerName = 915,
	[OriginalName("StringTableId_BattleReportWallDefenderName")]
	StringTableId_BattleReportWallDefenderName = 916,
	[OriginalName("StringTableId_PeakArenaKOGrade")]
	StringTableId_PeakArenaKOGrade = 917,
	[OriginalName("StringTableId_PeakArenaKOChampion")]
	StringTableId_PeakArenaKOChampion = 918,
	[OriginalName("StringTableId_PeakArenaKOSecond")]
	StringTableId_PeakArenaKOSecond = 919,
	[OriginalName("StringTableId_PeakArenaKOFinal")]
	StringTableId_PeakArenaKOFinal = 920,
	[OriginalName("StringTableId_PeakArenaKORound")]
	StringTableId_PeakArenaKORound = 921,
	[OriginalName("StringTableId_PeakArenaKOProcessing")]
	StringTableId_PeakArenaKOProcessing = 922,
	[OriginalName("StringTableId_PeakArenaKOEnd")]
	StringTableId_PeakArenaKOEnd = 923,
	[OriginalName("StringTableId_PeakArenaKOHFinal")]
	StringTableId_PeakArenaKOHFinal = 924,
	[OriginalName("StringTableId_PeakArenaKORace")]
	StringTableId_PeakArenaKORace = 925,
	[OriginalName("StringTableId_PeakArenaPlayOffBO1")]
	StringTableId_PeakArenaPlayOffBO1 = 926,
	[OriginalName("StringTableId_PeakArenaPlayOffBO3")]
	StringTableId_PeakArenaPlayOffBO3 = 927,
	[OriginalName("StringTableId_PeakArenaPlayOff256")]
	StringTableId_PeakArenaPlayOff256 = 928,
	[OriginalName("StringTableId_PeakArenaPlayOff128")]
	StringTableId_PeakArenaPlayOff128 = 929,
	[OriginalName("StringTableId_PeakArenaPlayOff64")]
	StringTableId_PeakArenaPlayOff64 = 930,
	[OriginalName("StringTableId_PeakArenaPlayOff32")]
	StringTableId_PeakArenaPlayOff32 = 931,
	[OriginalName("StringTableId_PeakArenaPlayOff16")]
	StringTableId_PeakArenaPlayOff16 = 932,
	[OriginalName("StringTableId_PeakArenaPlayOff8")]
	StringTableId_PeakArenaPlayOff8 = 933,
	[OriginalName("StringTableId_PeakArenaPlayOff4")]
	StringTableId_PeakArenaPlayOff4 = 934,
	[OriginalName("StringTableId_PeakArenaPlayOff2")]
	StringTableId_PeakArenaPlayOff2 = 935,
	[OriginalName("StringTableId_PeakArenaPlayOffSchedule")]
	StringTableId_PeakArenaPlayOffSchedule = 936,
	[OriginalName("StringTableId_PeakArenaPlayOffOnSchedule")]
	StringTableId_PeakArenaPlayOffOnSchedule = 937,
	[OriginalName("StringTableId_PeakArenaPlayOffMatchEnd")]
	StringTableId_PeakArenaPlayOffMatchEnd = 938,
	[OriginalName("StringTableId_SpringFestivalTip5")]
	StringTableId_SpringFestivalTip5 = 939,
	[OriginalName("StringTableId_SpringFestivalTip6")]
	StringTableId_SpringFestivalTip6 = 940,
	[OriginalName("StringTableId_SpringFestivalTip7")]
	StringTableId_SpringFestivalTip7 = 941,
	[OriginalName("StringTableId_SpringFestivalTip8")]
	StringTableId_SpringFestivalTip8 = 942,
	[OriginalName("StringTableId_SpringFestivalTip9")]
	StringTableId_SpringFestivalTip9 = 943,
	[OriginalName("StringTableId_PeakArenaKOWarningReady")]
	StringTableId_PeakArenaKOWarningReady = 944,
	[OriginalName("StringTableId_SpringFestivalTip10")]
	StringTableId_SpringFestivalTip10 = 945,
	[OriginalName("StringTableId_StringTable_SpareTeamCanntHaveMercenary")]
	StringTableId_StringTable_SpareTeamCanntHaveMercenary = 946,
	[OriginalName("StringTableId_StringTable_MyTeamAndSpareTeamCanntHasSameHero")]
	StringTableId_StringTable_MyTeamAndSpareTeamCanntHasSameHero = 947,
	[OriginalName("StringTableId_StringTable_IDecideFirstHand")]
	StringTableId_StringTable_IDecideFirstHand = 948,
	[OriginalName("StringTableId_StringTable_OpponentDecideFirstHand")]
	StringTableId_StringTable_OpponentDecideFirstHand = 949,
	[OriginalName("StringTableId_StringTable_AudienceWaitDecideFirstHand")]
	StringTableId_StringTable_AudienceWaitDecideFirstHand = 950,
	[OriginalName("StringTableId_StringTable_IAdjustHero")]
	StringTableId_StringTable_IAdjustHero = 951,
	[OriginalName("StringTableId_StringTable_OpponentAdjustHero")]
	StringTableId_StringTable_OpponentAdjustHero = 952,
	[OriginalName("StringTableId_StringTable_AudienceWaitAdjustHero")]
	StringTableId_StringTable_AudienceWaitAdjustHero = 953,
	[OriginalName("StringTableId_StringTable_IAdjustHeroResult")]
	StringTableId_StringTable_IAdjustHeroResult = 954,
	[OriginalName("StringTableId_StringTable_OpponentAdjustHeroResult")]
	StringTableId_StringTable_OpponentAdjustHeroResult = 955,
	[OriginalName("StringTableId_StringTable_BlueAdjustHeroResult")]
	StringTableId_StringTable_BlueAdjustHeroResult = 956,
	[OriginalName("StringTableId_StringTable_RedAdjustHeroResult")]
	StringTableId_StringTable_RedAdjustHeroResult = 957,
	[OriginalName("StringTableId_StringTable_WillTeamContainsSameHero")]
	StringTableId_StringTable_WillTeamContainsSameHero = 958,
	[OriginalName("StringTableId_StringTable_ConfirmAdjustHero")]
	StringTableId_StringTable_ConfirmAdjustHero = 959,
	[OriginalName("StringTableId_StringTable_NoNeedAdjustHero")]
	StringTableId_StringTable_NoNeedAdjustHero = 960,
	[OriginalName("StringTableId_MoziNonePutCoreOrSkillDetailInfo")]
	StringTableId_MoziNonePutCoreOrSkillDetailInfo = 961,
	[OriginalName("StringTableId_StringTable_DivideGroup")]
	StringTableId_StringTable_DivideGroup = 962,
	[OriginalName("StringTableId_CharacterGrowSetupTip7")]
	StringTableId_CharacterGrowSetupTip7 = 963,
	[OriginalName("StringTableId_CharacterGrowSetupTip8")]
	StringTableId_CharacterGrowSetupTip8 = 964,
	[OriginalName("StringTableId_BufDescTip1")]
	StringTableId_BufDescTip1 = 965,
	[OriginalName("StringTableId_BufDescTip2")]
	StringTableId_BufDescTip2 = 966,
	[OriginalName("StringTableId_BufDescTip3")]
	StringTableId_BufDescTip3 = 967,
	[OriginalName("StringTableId_BufDescTip4")]
	StringTableId_BufDescTip4 = 968,
	[OriginalName("StringTableId_BufDescTip5")]
	StringTableId_BufDescTip5 = 969,
	[OriginalName("StringTableId_BufDescTip6")]
	StringTableId_BufDescTip6 = 970,
	[OriginalName("StringTableId_BufDescTip7")]
	StringTableId_BufDescTip7 = 971,
	[OriginalName("StringTableId_BufDescTip8")]
	StringTableId_BufDescTip8 = 972,
	[OriginalName("StringTableId_BufDescTip9")]
	StringTableId_BufDescTip9 = 973,
	[OriginalName("StringTableId_MoziScoreboardCoreName")]
	StringTableId_MoziScoreboardCoreName = 974,
	[OriginalName("StringTableId_MoziScoreboardPartName")]
	StringTableId_MoziScoreboardPartName = 975,
	[OriginalName("StringTableId_AutoBattleSecondConfirmTips")]
	StringTableId_AutoBattleSecondConfirmTips = 976,
	[OriginalName("StringTableId_GuildBattleApplyNotHint")]
	StringTableId_GuildBattleApplyNotHint = 977,
	[OriginalName("StringTableId_GuildBattleApplyHint")]
	StringTableId_GuildBattleApplyHint = 978,
	[OriginalName("StringTableId_GuildBattleApplyCancelHint")]
	StringTableId_GuildBattleApplyCancelHint = 979,
	[OriginalName("StringTableId_GuildBattleApplyGo")]
	StringTableId_GuildBattleApplyGo = 980,
	[OriginalName("StringTableId_GuildBattleBattle")]
	StringTableId_GuildBattleBattle = 981,
	[OriginalName("StringTableId_GuildBattleMatch")]
	StringTableId_GuildBattleMatch = 982,
	[OriginalName("StringTableId_GuildBattleMiddleBalance")]
	StringTableId_GuildBattleMiddleBalance = 984,
	[OriginalName("StringTableId_GuildBattleBalance")]
	StringTableId_GuildBattleBalance = 985,
	[OriginalName("StringTableId_GuildBattleNextGuildHint")]
	StringTableId_GuildBattleNextGuildHint = 986,
	[OriginalName("StringTableId_GuildBattleAttackTitle")]
	StringTableId_GuildBattleAttackTitle = 987,
	[OriginalName("StringTableId_GuildBattleAttackWarningBeforeBattleTip")]
	StringTableId_GuildBattleAttackWarningBeforeBattleTip = 988,
	[OriginalName("StringTableId_ClickAndGetRewardTip")]
	StringTableId_ClickAndGetRewardTip = 989,
	[OriginalName("StringTableId_ClickAndContinueTip")]
	StringTableId_ClickAndContinueTip = 990,
	[OriginalName("StringTableId_DefendSettingStage")]
	StringTableId_DefendSettingStage = 991,
	[OriginalName("StringTableId_BattleStage")]
	StringTableId_BattleStage = 992,
	[OriginalName("StringTableId_GuildBattleStageEndTip")]
	StringTableId_GuildBattleStageEndTip = 993,
	[OriginalName("StringTableId_GuildBattleCanelDefendSettingTip")]
	StringTableId_GuildBattleCanelDefendSettingTip = 994,
	[OriginalName("StringTableId_GuildDefendFetter")]
	StringTableId_GuildDefendFetter = 995,
	[OriginalName("StringTableId_GuildBattleEnemyFetter")]
	StringTableId_GuildBattleEnemyFetter = 996,
	[OriginalName("StringTableId_GuildBattlePVEMaxTimeHint")]
	StringTableId_GuildBattlePVEMaxTimeHint = 997,
	[OriginalName("StringTableId_GuildBattleReplayGuildName")]
	StringTableId_GuildBattleReplayGuildName = 998,
	[OriginalName("StringTableId_GuildBattleReplayPVEName")]
	StringTableId_GuildBattleReplayPVEName = 999,
	[OriginalName("StringTableId_GuildBattleReplayDynamicHint")]
	StringTableId_GuildBattleReplayDynamicHint = 1000,
	[OriginalName("StringTableId_GuildBattleApplySuccessHint")]
	StringTableId_GuildBattleApplySuccessHint = 1001,
	[OriginalName("StringTableId_GuildBattleReportRankNone")]
	StringTableId_GuildBattleReportRankNone = 1002,
	[OriginalName("StringTableId_GuildBattleReportNone")]
	StringTableId_GuildBattleReportNone = 1003,
	[OriginalName("StringTableId_GuildBattleReportStage")]
	StringTableId_GuildBattleReportStage = 1004,
	[OriginalName("StringTableId_GuildBattleEmptyTeamTip")]
	StringTableId_GuildBattleEmptyTeamTip = 1005,
	[OriginalName("StringTableId_GuildBattleDeployStagePveTip")]
	StringTableId_GuildBattleDeployStagePveTip = 1006,
	[OriginalName("StringTableId_GuildBattleBattleStagePveTip")]
	StringTableId_GuildBattleBattleStagePveTip = 1007,
	[OriginalName("StringTableId_SkinTip1")]
	StringTableId_SkinTip1 = 1008,
	[OriginalName("StringTableId_GuilBattleSeasonRankDate")]
	StringTableId_GuilBattleSeasonRankDate = 1009,
	[OriginalName("StringTableId_PeakArenaReplayString")]
	StringTableId_PeakArenaReplayString = 1010,
	[OriginalName("StringTableId_PeakArenaReplayRound1")]
	StringTableId_PeakArenaReplayRound1 = 1011,
	[OriginalName("StringTableId_PeakArenaReplayRound2")]
	StringTableId_PeakArenaReplayRound2 = 1012,
	[OriginalName("StringTableId_PeakArenaReplayRound3")]
	StringTableId_PeakArenaReplayRound3 = 1013,
	[OriginalName("StringTableId_PeakArenaRankWinCongrate")]
	StringTableId_PeakArenaRankWinCongrate = 1014,
	[OriginalName("StringTableId_PeakArenaRankWinCongrate_1")]
	StringTableId_PeakArenaRankWinCongrate_1 = 1015,
	[OriginalName("StringTableId_PeakArenaRankLoseCongrateFormat")]
	StringTableId_PeakArenaRankLoseCongrateFormat = 1016,
	[OriginalName("StringTableId_PeakArenaRankLoseCongrate_2")]
	StringTableId_PeakArenaRankLoseCongrate_2 = 1017,
	[OriginalName("StringTableId_PeakArenaMatchOverTip")]
	StringTableId_PeakArenaMatchOverTip = 1018,
	[OriginalName("StringTableId_PeakArenaBattleReportReplay")]
	StringTableId_PeakArenaBattleReportReplay = 1019,
	[OriginalName("StringTableId_PeakArenaBattleReportWatch")]
	StringTableId_PeakArenaBattleReportWatch = 1020,
	[OriginalName("StringTableId_FreeTenDrawTip")]
	StringTableId_FreeTenDrawTip = 1021,
	[OriginalName("StringTableId_PeakArenaBattleReportIsWatching")]
	StringTableId_PeakArenaBattleReportIsWatching = 1022,
	[OriginalName("StringTableId_PeakArenaBattleReportIsOver")]
	StringTableId_PeakArenaBattleReportIsOver = 1023,
	[OriginalName("StringTableId_GuildBattleMainStageBattle")]
	StringTableId_GuildBattleMainStageBattle = 1024,
	[OriginalName("StringTableId_GuildBattleMainStageNotApply")]
	StringTableId_GuildBattleMainStageNotApply = 1025,
	[OriginalName("StringTableId_GuildBattleMainStageApply")]
	StringTableId_GuildBattleMainStageApply = 1026,
	[OriginalName("StringTableId_GuildBattleMainStageMatch")]
	StringTableId_GuildBattleMainStageMatch = 1027,
	[OriginalName("StringTableId_GuildBattleMainStageDeploy")]
	StringTableId_GuildBattleMainStageDeploy = 1028,
	[OriginalName("StringTableId_GuildBattleRankName")]
	StringTableId_GuildBattleRankName = 1029,
	[OriginalName("StringTableId_GuildBattleScoreRankName")]
	StringTableId_GuildBattleScoreRankName = 1030,
	[OriginalName("StringTableId_GuildBattleActivityRankName")]
	StringTableId_GuildBattleActivityRankName = 1031,
	[OriginalName("StringTableId_GuildBattleScoreRankScoreName")]
	StringTableId_GuildBattleScoreRankScoreName = 1032,
	[OriginalName("StringTableId_GuildBattleActivityRanScorekName")]
	StringTableId_GuildBattleActivityRanScorekName = 1033,
	[OriginalName("StringTableId_GuildBattleHaveSetDefendTip")]
	StringTableId_GuildBattleHaveSetDefendTip = 1034,
	[OriginalName("StringTableId_GuildBattleRobotGuildTip")]
	StringTableId_GuildBattleRobotGuildTip = 1035,
	[OriginalName("StringTableId_GuildBattleQuickFormationSetTip")]
	StringTableId_GuildBattleQuickFormationSetTip = 1036,
	[OriginalName("StringTableId_StringTable_AudienceWaitFormationSetupEnd")]
	StringTableId_StringTable_AudienceWaitFormationSetupEnd = 1037,
	[OriginalName("StringTableId_StringTable_PlaybackDecideFirstHand")]
	StringTableId_StringTable_PlaybackDecideFirstHand = 1038,
	[OriginalName("StringTableId_StringTable_PlaybackAdjustHero")]
	StringTableId_StringTable_PlaybackAdjustHero = 1039,
	[OriginalName("StringTableId_StringTable_PlaybackFormationSetup")]
	StringTableId_StringTable_PlaybackFormationSetup = 1040,
	[OriginalName("StringTableId_StringTable_MsgBoxAudienceExitWatch")]
	StringTableId_StringTable_MsgBoxAudienceExitWatch = 1041,
	[OriginalName("StringTableId_GuildBattleAttackDistanceDescTip")]
	StringTableId_GuildBattleAttackDistanceDescTip = 1042,
	[OriginalName("StringTableId_GuildBattleGradeCanNotDownTip")]
	StringTableId_GuildBattleGradeCanNotDownTip = 1043,
	[OriginalName("StringTableId_GuildBattleGradeCanNotUpTip")]
	StringTableId_GuildBattleGradeCanNotUpTip = 1044,
	[OriginalName("StringTableId_BagTip1")]
	StringTableId_BagTip1 = 1045,
	[OriginalName("StringTableId_GuildBattleMainGuildDefendHint")]
	StringTableId_GuildBattleMainGuildDefendHint = 1046,
	[OriginalName("StringTableId_OperationalActivityBigTypeLimit")]
	StringTableId_OperationalActivityBigTypeLimit = 1047,
	[OriginalName("StringTableId_OperationalActivityBigTypeHot")]
	StringTableId_OperationalActivityBigTypeHot = 1048,
	[OriginalName("StringTableId_OperationalActivityBigTypeBenefit")]
	StringTableId_OperationalActivityBigTypeBenefit = 1049,
	[OriginalName("StringTableId_OperationalActivityNotReachLevelHint")]
	StringTableId_OperationalActivityNotReachLevelHint = 1050,
	[OriginalName("StringTableId_OperationalActivityRemainTime")]
	StringTableId_OperationalActivityRemainTime = 1051,
	[OriginalName("StringTableId_GuildBattleStageReachTargetHint")]
	StringTableId_GuildBattleStageReachTargetHint = 1052,
	[OriginalName("StringTableId_GuildBattleApplyHint_Person")]
	StringTableId_GuildBattleApplyHint_Person = 1053,
	[OriginalName("StringTableId_GuildBattleOpponentFlushSuccessTip")]
	StringTableId_GuildBattleOpponentFlushSuccessTip = 1054,
	[OriginalName("StringTableId_PeakArenaNoBattleReplay")]
	StringTableId_PeakArenaNoBattleReplay = 1055,
	[OriginalName("StringTableId_PeakArenaInviteMyTeamNotOk")]
	StringTableId_PeakArenaInviteMyTeamNotOk = 1056,
	[OriginalName("StringTableId_PeakArenaBeInvited")]
	StringTableId_PeakArenaBeInvited = 1057,
	[OriginalName("StringTableId_ArenaBattleBeInvited")]
	StringTableId_ArenaBattleBeInvited = 1058,
	[OriginalName("StringTableId_MoziWeeklyMission")]
	StringTableId_MoziWeeklyMission = 1059,
	[OriginalName("StringTableId_MoziChallengeMission")]
	StringTableId_MoziChallengeMission = 1060,
	[OriginalName("StringTableId_GuildBattleQuitConfirm")]
	StringTableId_GuildBattleQuitConfirm = 1061,
	[OriginalName("StringTableId_GuildOneClickAssistNoAssist")]
	StringTableId_GuildOneClickAssistNoAssist = 1062,
	[OriginalName("StringTableId_MoziWeeklyMissionUpdateTime")]
	StringTableId_MoziWeeklyMissionUpdateTime = 1063,
	[OriginalName("StringTableId_StringTable_HomeWareMax1")]
	StringTableId_StringTable_HomeWareMax1 = 1064,
	[OriginalName("StringTableId_StringTable_HomeWareMax2")]
	StringTableId_StringTable_HomeWareMax2 = 1065,
	[OriginalName("StringTableId_StringTable_HomeCookingFoodAutoCookLocked")]
	StringTableId_StringTable_HomeCookingFoodAutoCookLocked = 1066,
	[OriginalName("StringTableId_StringTable_HomeCookingNoFoodRecipeUnlocked")]
	StringTableId_StringTable_HomeCookingNoFoodRecipeUnlocked = 1067,
	[OriginalName("StringTableId_StringTable_FarmCancelPlantTip")]
	StringTableId_StringTable_FarmCancelPlantTip = 1068,
	[OriginalName("StringTableId_HomeTravelLoc01")]
	StringTableId_HomeTravelLoc01 = 1069,
	[OriginalName("StringTableId_HomeTravelLoc02")]
	StringTableId_HomeTravelLoc02 = 1070,
	[OriginalName("StringTableId_HomeTravelLoc03")]
	StringTableId_HomeTravelLoc03 = 1071,
	[OriginalName("StringTableId_HomeTravelLoc04")]
	StringTableId_HomeTravelLoc04 = 1072,
	[OriginalName("StringTableId_HomeTravelLoc05")]
	StringTableId_HomeTravelLoc05 = 1073,
	[OriginalName("StringTableId_HomeTravelLoc06")]
	StringTableId_HomeTravelLoc06 = 1074,
	[OriginalName("StringTableId_HomeTravelLoc07")]
	StringTableId_HomeTravelLoc07 = 1075,
	[OriginalName("StringTableId_HomeTravelLoc08")]
	StringTableId_HomeTravelLoc08 = 1076,
	[OriginalName("StringTableId_HomeTravelLoc09")]
	StringTableId_HomeTravelLoc09 = 1077,
	[OriginalName("StringTableId_HomeTravelLoc10")]
	StringTableId_HomeTravelLoc10 = 1078,
	[OriginalName("StringTableId_HomeBGMLoc01")]
	StringTableId_HomeBGMLoc01 = 1079,
	[OriginalName("StringTableId_HomeMusicGameLoc01")]
	StringTableId_HomeMusicGameLoc01 = 1080,
	[OriginalName("StringTableId_HomeTip1")]
	StringTableId_HomeTip1 = 1081,
	[OriginalName("StringTableId_HomeTip2")]
	StringTableId_HomeTip2 = 1082,
	[OriginalName("StringTableId_HomeTip3")]
	StringTableId_HomeTip3 = 1083,
	[OriginalName("StringTableId_HomeTip4")]
	StringTableId_HomeTip4 = 1084,
	[OriginalName("StringTableId_HomeTip5")]
	StringTableId_HomeTip5 = 1085,
	[OriginalName("StringTableId_HomeTip6")]
	StringTableId_HomeTip6 = 1086,
	[OriginalName("StringTableId_HomeTip7")]
	StringTableId_HomeTip7 = 1087,
	[OriginalName("StringTableId_HomeTip8")]
	StringTableId_HomeTip8 = 1088,
	[OriginalName("StringTableId_MusicGameTitle1")]
	StringTableId_MusicGameTitle1 = 1089,
	[OriginalName("StringTableId_MusicGameTitle2")]
	StringTableId_MusicGameTitle2 = 1090,
	[OriginalName("StringTableId_PeakArenaFirstRwdWarning1")]
	StringTableId_PeakArenaFirstRwdWarning1 = 1091,
	[OriginalName("StringTableId_GuildBattleGottenSeasonRewardTip")]
	StringTableId_GuildBattleGottenSeasonRewardTip = 1092,
	[OriginalName("StringTableId_PeakArenaBanMatchWarning1")]
	StringTableId_PeakArenaBanMatchWarning1 = 1093,
	[OriginalName("StringTableId_HomeTravelLoc11")]
	StringTableId_HomeTravelLoc11 = 1094,
	[OriginalName("StringTableId_HomeTip9")]
	StringTableId_HomeTip9 = 1095,
	[OriginalName("StringTableId_HomeTravelLoc12")]
	StringTableId_HomeTravelLoc12 = 1096,
	[OriginalName("StringTableId_HomeStoreLevelWarning1")]
	StringTableId_HomeStoreLevelWarning1 = 1097,
	[OriginalName("StringTableId_XuanYuanSwordTalentUnlockTip")]
	StringTableId_XuanYuanSwordTalentUnlockTip = 1098,
	[OriginalName("StringTableId_HomeUpgradeHasCompleted")]
	StringTableId_HomeUpgradeHasCompleted = 1099,
	[OriginalName("StringTableId_SoildDishCountMaxWarning")]
	StringTableId_SoildDishCountMaxWarning = 1100,
	[OriginalName("StringTableId_PeakArenaStakeDailyLimitTip")]
	StringTableId_PeakArenaStakeDailyLimitTip = 1101,
	[OriginalName("StringTableId_PeakArenaStakeNoneTip")]
	StringTableId_PeakArenaStakeNoneTip = 1102,
	[OriginalName("StringTableId_XuanYuanSwordRestrictMaxHint")]
	StringTableId_XuanYuanSwordRestrictMaxHint = 1103,
	[OriginalName("StringTableId_XuanYuanSwordDifficultyAddHint1")]
	StringTableId_XuanYuanSwordDifficultyAddHint1 = 1104,
	[OriginalName("StringTableId_XuanYuanSwordDifficultyAddHint2")]
	StringTableId_XuanYuanSwordDifficultyAddHint2 = 1105,
	[OriginalName("StringTableId_GuildBattleChairmanDelDefFormTip")]
	StringTableId_GuildBattleChairmanDelDefFormTip = 1106,
	[OriginalName("StringTableId_ClimbTowerCharacterUnlockInfo")]
	StringTableId_ClimbTowerCharacterUnlockInfo = 1107,
	[OriginalName("StringTableId_XuanYuanSwordResultLimiterTitle")]
	StringTableId_XuanYuanSwordResultLimiterTitle = 1108,
	[OriginalName("StringTableId_XuanYuanSwordResultTreasureTitle")]
	StringTableId_XuanYuanSwordResultTreasureTitle = 1109,
	[OriginalName("StringTableId_XuanYuanSwordResultTalentTitle")]
	StringTableId_XuanYuanSwordResultTalentTitle = 1110,
	[OriginalName("StringTableId_XuanYuanSwordResultRewardTitle")]
	StringTableId_XuanYuanSwordResultRewardTitle = 1111,
	[OriginalName("StringTableId_XuanYuanSwordCanNotEnterTalentTreeTip")]
	StringTableId_XuanYuanSwordCanNotEnterTalentTreeTip = 1112,
	[OriginalName("StringTableId_XuanYuanSwordCardRefreshTimes")]
	StringTableId_XuanYuanSwordCardRefreshTimes = 1113,
	[OriginalName("StringTableId_WorldMapTimeTip1")]
	StringTableId_WorldMapTimeTip1 = 1114,
	[OriginalName("StringTableId_ShiZhiShaExchangeTip")]
	StringTableId_ShiZhiShaExchangeTip = 1115,
	[OriginalName("StringTableId_XuanYuanSwordDifficulty")]
	StringTableId_XuanYuanSwordDifficulty = 1116,
	[OriginalName("StringTableId_PeakArenaStakeSuccess")]
	StringTableId_PeakArenaStakeSuccess = 1117,
	[OriginalName("StringTableId_HomeTip10")]
	StringTableId_HomeTip10 = 1118,
	[OriginalName("StringTableId_HomeTip11")]
	StringTableId_HomeTip11 = 1119,
	[OriginalName("StringTableId_HomeTip12")]
	StringTableId_HomeTip12 = 1120,
	[OriginalName("StringTableId_HomeTip13")]
	StringTableId_HomeTip13 = 1121,
	[OriginalName("StringTableId_HomeTravelLoc13")]
	StringTableId_HomeTravelLoc13 = 1122,
	[OriginalName("StringTableId_BaoQingTianJudgeTip")]
	StringTableId_BaoQingTianJudgeTip = 1123,
	[OriginalName("StringTableId_PlayHeadTip1")]
	StringTableId_PlayHeadTip1 = 1124,
	[OriginalName("StringTableId_PlayHeadTip2")]
	StringTableId_PlayHeadTip2 = 1125,
	[OriginalName("StringTableId_GuildBuildTeamSwitchTip")]
	StringTableId_GuildBuildTeamSwitchTip = 1126,
	[OriginalName("StringTableId_HomeTip14")]
	StringTableId_HomeTip14 = 1127,
	[OriginalName("StringTableId_HomeTip15")]
	StringTableId_HomeTip15 = 1128,
	[OriginalName("StringTableId_PurchasePeakArenaStakeSuccess")]
	StringTableId_PurchasePeakArenaStakeSuccess = 1129,
	[OriginalName("StringTableId_PeakArenaStakeSuccessTip")]
	StringTableId_PeakArenaStakeSuccessTip = 1130,
	[OriginalName("StringTableId_PlayCardTip1")]
	StringTableId_PlayCardTip1 = 1131,
	[OriginalName("StringTableId_PlayCardTip2")]
	StringTableId_PlayCardTip2 = 1132,
	[OriginalName("StringTableId_HomeTip16")]
	StringTableId_HomeTip16 = 1133,
	[OriginalName("StringTableId_CustomGiftTip1")]
	StringTableId_CustomGiftTip1 = 1134,
	[OriginalName("StringTableId_HomeTip17")]
	StringTableId_HomeTip17 = 1135,
	[OriginalName("StringTableId_HomeTip18")]
	StringTableId_HomeTip18 = 1136,
	[OriginalName("StringTableId_HomeTip19")]
	StringTableId_HomeTip19 = 1137,
	[OriginalName("StringTableId_GoodSeldOut")]
	StringTableId_GoodSeldOut = 1138,
	[OriginalName("StringTableId_HomeNoCondition")]
	StringTableId_HomeNoCondition = 1139,
	[OriginalName("StringTableId_NewBossChallengeTip1")]
	StringTableId_NewBossChallengeTip1 = 1140,
	[OriginalName("StringTableId_NewBossChallengeTip2")]
	StringTableId_NewBossChallengeTip2 = 1141,
	[OriginalName("StringTableId_OpenTimeTip")]
	StringTableId_OpenTimeTip = 1142,
	[OriginalName("StringTableId_LockedTip")]
	StringTableId_LockedTip = 1143,
	[OriginalName("StringTableId_ActivityOpenTip")]
	StringTableId_ActivityOpenTip = 1144,
	[OriginalName("StringTableId_LimitTimeTip")]
	StringTableId_LimitTimeTip = 1145,
	[OriginalName("StringTableId_UnChartedPastActivityTip")]
	StringTableId_UnChartedPastActivityTip = 1146,
	[OriginalName("StringTableId_UnChartedPastActivityUnlockTip")]
	StringTableId_UnChartedPastActivityUnlockTip = 1147,
	[OriginalName("StringTableId_UnChartedPastActivityRewardTip")]
	StringTableId_UnChartedPastActivityRewardTip = 1148,
	[OriginalName("StringTableId_WayPointEventItemFullTip")]
	StringTableId_WayPointEventItemFullTip = 1149,
	[OriginalName("StringTableId_UnChartedPastActivityConfirmTip")]
	StringTableId_UnChartedPastActivityConfirmTip = 1150,
	[OriginalName("StringTableId_HomeExchangeGoodsDefaultLock")]
	StringTableId_HomeExchangeGoodsDefaultLock = 1151,
	[OriginalName("StringTableId_HomeExchangeGoodsBuildingLock")]
	StringTableId_HomeExchangeGoodsBuildingLock = 1152,
	[OriginalName("StringTableId_HomeExchangeGoodsDefaultLimit")]
	StringTableId_HomeExchangeGoodsDefaultLimit = 1153,
	[OriginalName("StringTableId_HomeExchangeGoodsDayLimit")]
	StringTableId_HomeExchangeGoodsDayLimit = 1154,
	[OriginalName("StringTableId_HomeExchangeGoodsWeekLimit")]
	StringTableId_HomeExchangeGoodsWeekLimit = 1155,
	[OriginalName("StringTableId_HomeExchangeGoodsMonthLimit")]
	StringTableId_HomeExchangeGoodsMonthLimit = 1156,
	[OriginalName("StringTableId_HomeMaterialNotEnough")]
	StringTableId_HomeMaterialNotEnough = 1157,
	[OriginalName("StringTableId_ExchangeStoreCurrencyNotEnough")]
	StringTableId_ExchangeStoreCurrencyNotEnough = 1158,
	[OriginalName("StringTableId_CommonCharFragTip1")]
	StringTableId_CommonCharFragTip1 = 1159,
	[OriginalName("StringTableId_JianghuSweepMaxEfficiencyTip")]
	StringTableId_JianghuSweepMaxEfficiencyTip = 1160,
	[OriginalName("StringTableId_JianghuSweepIncreaseTip")]
	StringTableId_JianghuSweepIncreaseTip = 1161,
	[OriginalName("StringTableId_JianghuSweepUnlockTip")]
	StringTableId_JianghuSweepUnlockTip = 1162,
	[OriginalName("StringTableId_InnerForceTip")]
	StringTableId_InnerForceTip = 1163,
	[OriginalName("StringTableId_InnerForceSkill0")]
	StringTableId_InnerForceSkill0 = 1164,
	[OriginalName("StringTableId_InnerForceSkill1")]
	StringTableId_InnerForceSkill1 = 1165,
	[OriginalName("StringTableId_InnerForceSkill2")]
	StringTableId_InnerForceSkill2 = 1166,
	[OriginalName("StringTableId_InnerForceSkillTip")]
	StringTableId_InnerForceSkillTip = 1167,
	[OriginalName("StringTableId_InnerForce")]
	StringTableId_InnerForce = 1168,
	[OriginalName("StringTableId_InnerForceHp")]
	StringTableId_InnerForceHp = 1169,
	[OriginalName("StringTableId_InnerForcePHY")]
	StringTableId_InnerForcePHY = 1170,
	[OriginalName("StringTableId_InnerForceMAG")]
	StringTableId_InnerForceMAG = 1171,
	[OriginalName("StringTableId_InnerForcePHYDefence")]
	StringTableId_InnerForcePHYDefence = 1172,
	[OriginalName("StringTableId_InnerForceMAGDefence")]
	StringTableId_InnerForceMAGDefence = 1173,
	[OriginalName("StringTableId_InnerForceSuccessRate")]
	StringTableId_InnerForceSuccessRate = 1174,
	[OriginalName("StringTableId_EventConditionsNotSatisfied")]
	StringTableId_EventConditionsNotSatisfied = 1175,
	[OriginalName("StringTableId_EventNotEnoughEditTimes")]
	StringTableId_EventNotEnoughEditTimes = 1176,
	[OriginalName("StringTableId_EventWontSaveChangeConfirm")]
	StringTableId_EventWontSaveChangeConfirm = 1177,
	[OriginalName("StringTableId_EventSaveChangeConfirm")]
	StringTableId_EventSaveChangeConfirm = 1178,
	[OriginalName("StringTableId_EventEditableNumFormat")]
	StringTableId_EventEditableNumFormat = 1179,
	[OriginalName("StringTableId_JianghuRankPassTeamLevelTip")]
	StringTableId_JianghuRankPassTeamLevelTip = 1180,
	[OriginalName("StringTableId_JianghuChallengeModeLockTip")]
	StringTableId_JianghuChallengeModeLockTip = 1181,
	[OriginalName("StringTableId_JianghuChallengeTip1")]
	StringTableId_JianghuChallengeTip1 = 1182,
	[OriginalName("StringTableId_JianghuLevelNotEnough")]
	StringTableId_JianghuLevelNotEnough = 1183,
	[OriginalName("StringTableId_JianghuEventHeroOccupied")]
	StringTableId_JianghuEventHeroOccupied = 1184,
	[OriginalName("StringTableId_JianghuEventReachedNumberLimit")]
	StringTableId_JianghuEventReachedNumberLimit = 1185,
	[OriginalName("StringTableId_JianghuEventSameHeroSelectionAfterEdit")]
	StringTableId_JianghuEventSameHeroSelectionAfterEdit = 1186,
	[OriginalName("StringTableId_SoulAbyssDamageUnit")]
	StringTableId_SoulAbyssDamageUnit = 1187,
	[OriginalName("StringTableId_QingSheReplayTips1")]
	StringTableId_QingSheReplayTips1 = 1188,
	[OriginalName("StringTableId_SoulAbyssLevelStartTimeTip")]
	StringTableId_SoulAbyssLevelStartTimeTip = 1189,
	[OriginalName("StringTableId_AlreadyHaveCountTip")]
	StringTableId_AlreadyHaveCountTip = 1190,
	[OriginalName("StringTableId_ThisStageCanNotSweep")]
	StringTableId_ThisStageCanNotSweep = 1191,
	[OriginalName("StringTableId_SweepTimesUseOut")]
	StringTableId_SweepTimesUseOut = 1192,
	[OriginalName("StringTableId_SweepTimesFull")]
	StringTableId_SweepTimesFull = 1193,
	[OriginalName("StringTableId_ItemNotEnough")]
	StringTableId_ItemNotEnough = 1194,
	[OriginalName("StringTableId_EnoughAddToLimit")]
	StringTableId_EnoughAddToLimit = 1195,
	[OriginalName("StringTableId_NotOpenTime")]
	StringTableId_NotOpenTime = 1196,
	[OriginalName("StringTableId_SoulAbyssLockTip")]
	StringTableId_SoulAbyssLockTip = 1197,
	[OriginalName("StringTableId_NotDataAvailable")]
	StringTableId_NotDataAvailable = 1198,
	[OriginalName("StringTableId_SoulAbyssChallengeRewardTip")]
	StringTableId_SoulAbyssChallengeRewardTip = 1199,
	[OriginalName("StringTableId_NotHintThisWeek")]
	StringTableId_NotHintThisWeek = 1200,
	[OriginalName("StringTableId_SweepTimesAlreadySupplement")]
	StringTableId_SweepTimesAlreadySupplement = 1201,
	[OriginalName("StringTableId_AbyssChallengeConditionStageLess")]
	StringTableId_AbyssChallengeConditionStageLess = 1202,
	[OriginalName("StringTableId_AbyssChallengeEndBattle")]
	StringTableId_AbyssChallengeEndBattle = 1203,
	[OriginalName("StringTableId_SummonGiftDrawTimes")]
	StringTableId_SummonGiftDrawTimes = 1204,
	[OriginalName("StringTableId_CatBoxRemainAmount")]
	StringTableId_CatBoxRemainAmount = 1205,
	[OriginalName("StringTableId_CatBoxReachMaxRemain")]
	StringTableId_CatBoxReachMaxRemain = 1206,
	[OriginalName("StringTableId_CatBoxPrizePoolLock")]
	StringTableId_CatBoxPrizePoolLock = 1207,
	[OriginalName("StringTableId_CatBoxPrizePoolUnlock")]
	StringTableId_CatBoxPrizePoolUnlock = 1208,
	[OriginalName("StringTableId_CatBoxCurrentPrizePoolEmpty")]
	StringTableId_CatBoxCurrentPrizePoolEmpty = 1209,
	[OriginalName("StringTableId_CatBoxDrawTimesOutOfLimit")]
	StringTableId_CatBoxDrawTimesOutOfLimit = 1210,
	[OriginalName("StringTableId_CatBoxGrandPrize")]
	StringTableId_CatBoxGrandPrize = 1211,
	[OriginalName("StringTableId_CatBoxSecondPrize")]
	StringTableId_CatBoxSecondPrize = 1212,
	[OriginalName("StringTableId_CatBoxSmallPrize")]
	StringTableId_CatBoxSmallPrize = 1213,
	[OriginalName("StringTableId_CatBoxMinimumLimit")]
	StringTableId_CatBoxMinimumLimit = 1214,
	[OriginalName("StringTableId_SuccessfulReplacement")]
	StringTableId_SuccessfulReplacement = 1215,
	[OriginalName("StringTableId_JewelryPlanApplyNoticeTip1")]
	StringTableId_JewelryPlanApplyNoticeTip1 = 1216,
	[OriginalName("StringTableId_JewelryPlanApplyNoticeTip2")]
	StringTableId_JewelryPlanApplyNoticeTip2 = 1217,
	[OriginalName("StringTableId_DiyCampSuccess")]
	StringTableId_DiyCampSuccess = 1218,
	[OriginalName("StringTableId_JewelryPlanApplyNoticeTip3")]
	StringTableId_JewelryPlanApplyNoticeTip3 = 1219,
	[OriginalName("StringTableId_SettingQualityChangeErrorTip")]
	StringTableId_SettingQualityChangeErrorTip = 1220,
	[OriginalName("StringTableId_TianDiZhanJiNeedCompleteStoryMode")]
	StringTableId_TianDiZhanJiNeedCompleteStoryMode = 1221,
	[OriginalName("StringTableId_TianDiZhanJiChallengeTimeLocked")]
	StringTableId_TianDiZhanJiChallengeTimeLocked = 1222,
	[OriginalName("StringTableId_TianDiZhanJiOpenRankAfterUnlockChallengeMode")]
	StringTableId_TianDiZhanJiOpenRankAfterUnlockChallengeMode = 1223,
	[OriginalName("StringTableId_TianDiZhanJiConfirmReview")]
	StringTableId_TianDiZhanJiConfirmReview = 1224,
	[OriginalName("StringTableId_TianDiZhanJiChallengeRecordTurn")]
	StringTableId_TianDiZhanJiChallengeRecordTurn = 1225,
	[OriginalName("StringTableId_TianDiZhanJiChallengeLevelDesc")]
	StringTableId_TianDiZhanJiChallengeLevelDesc = 1226,
	[OriginalName("StringTableId_TianDiZhanJiChallengeNoRecordTip")]
	StringTableId_TianDiZhanJiChallengeNoRecordTip = 1227,
	[OriginalName("StringTableId_TianDiZhanJiChallengeLockTip")]
	StringTableId_TianDiZhanJiChallengeLockTip = 1228,
	[OriginalName("StringTableId_TianDiZhanJiNeedCompleteEvent")]
	StringTableId_TianDiZhanJiNeedCompleteEvent = 1229,
	[OriginalName("StringTableId_TianDiZhanJiWaypointLocked")]
	StringTableId_TianDiZhanJiWaypointLocked = 1230,
	[OriginalName("StringTableId_JewelryPlanApplyNoticeTip4")]
	StringTableId_JewelryPlanApplyNoticeTip4 = 1231,
	[OriginalName("StringTableId_JewelryPlanApplyNoticeTip5")]
	StringTableId_JewelryPlanApplyNoticeTip5 = 1232,
	[OriginalName("StringTableId_LevelGiftStore1")]
	StringTableId_LevelGiftStore1 = 1233,
	[OriginalName("StringTableId_ShenlinTip1")]
	StringTableId_ShenlinTip1 = 1234,
	[OriginalName("StringTableId_ShenlinTip2")]
	StringTableId_ShenlinTip2 = 1235,
	[OriginalName("StringTableId_ShenlinTipHead")]
	StringTableId_ShenlinTipHead = 1236,
	[OriginalName("StringTableId_ShenlinTip4")]
	StringTableId_ShenlinTip4 = 1237,
	[OriginalName("StringTableId_ShenlinTip5")]
	StringTableId_ShenlinTip5 = 1238,
	[OriginalName("StringTableId_ShenlinTip6")]
	StringTableId_ShenlinTip6 = 1239,
	[OriginalName("StringTableId_ShenlinTip13")]
	StringTableId_ShenlinTip13 = 1241,
	[OriginalName("StringTableId_ShenlinTip7")]
	StringTableId_ShenlinTip7 = 1242,
	[OriginalName("StringTableId_ShenlinTip8")]
	StringTableId_ShenlinTip8 = 1243,
	[OriginalName("StringTableId_ShenlinTip9")]
	StringTableId_ShenlinTip9 = 1244,
	[OriginalName("StringTableId_ShenlinTip10")]
	StringTableId_ShenlinTip10 = 1245,
	[OriginalName("StringTableId_ShenlinTip11")]
	StringTableId_ShenlinTip11 = 1246,
	[OriginalName("StringTableId_ShenlinTipA")]
	StringTableId_ShenlinTipA = 1247,
	[OriginalName("StringTableId_ShenlinTipB")]
	StringTableId_ShenlinTipB = 1248,
	[OriginalName("StringTableId_ShenlinTipC")]
	StringTableId_ShenlinTipC = 1249,
	[OriginalName("StringTableId_ShenlinTipD")]
	StringTableId_ShenlinTipD = 1250,
	[OriginalName("StringTableId_ShenlinTipNoHero")]
	StringTableId_ShenlinTipNoHero = 1251,
	[OriginalName("StringTableId_NoAdventureEventCanSweep")]
	StringTableId_NoAdventureEventCanSweep = 1252,
	[OriginalName("StringTableId_WinCloseConfirmTitle")]
	StringTableId_WinCloseConfirmTitle = 1253,
	[OriginalName("StringTableId_WinCloseConfirmContent")]
	StringTableId_WinCloseConfirmContent = 1254,
	[OriginalName("StringTableId_BattleExceptionOccured")]
	StringTableId_BattleExceptionOccured = 1255,
	[OriginalName("StringTableId_Stranger")]
	StringTableId_Stranger = 1256,
	[OriginalName("StringTableId_StringTableId_PetTip1")]
	StringTableId_StringTableId_PetTip1 = 1257,
	[OriginalName("StringTableId_NoviceSpeedBuffLevelText")]
	StringTableId_NoviceSpeedBuffLevelText = 1258,
	[OriginalName("StringTableId_NoviceSpeedBuffDescText")]
	StringTableId_NoviceSpeedBuffDescText = 1259,
	[OriginalName("StringTableId_CourseArenaDuanweiOpen")]
	StringTableId_CourseArenaDuanweiOpen = 1260,
	[OriginalName("StringTableId_CourseArenaTaotaiOpen")]
	StringTableId_CourseArenaTaotaiOpen = 1261,
	[OriginalName("StringTableId_CourseArenaTaotai")]
	StringTableId_CourseArenaTaotai = 1262,
	[OriginalName("StringTableId_CourseArenaDuanwei")]
	StringTableId_CourseArenaDuanwei = 1263,
	[OriginalName("StringTableId_CourseArenaDuanweiRank")]
	StringTableId_CourseArenaDuanweiRank = 1264,
	[OriginalName("StringTableId_OneImmediateTip2")]
	StringTableId_OneImmediateTip2 = 1265,
	[OriginalName("StringTableId_XFormat_X_Year")]
	StringTableId_XFormat_X_Year = 1266,
	[OriginalName("StringTableId_FreeOneDrawTip")]
	StringTableId_FreeOneDrawTip = 1267,
	[OriginalName("StringTableId_NotCollected")]
	StringTableId_NotCollected = 1268,
	[OriginalName("StringTableId_RewardHasGot")]
	StringTableId_RewardHasGot = 1269,
	[OriginalName("StringTableId_QuShuiLiuShang1")]
	StringTableId_QuShuiLiuShang1 = 1270,
	[OriginalName("StringTableId_QuShuiLiuShang2")]
	StringTableId_QuShuiLiuShang2 = 1271,
	[OriginalName("StringTableId_TearlessGateTalentTree1")]
	StringTableId_TearlessGateTalentTree1 = 1272,
	[OriginalName("StringTableId_TearlessGateTalentTree2")]
	StringTableId_TearlessGateTalentTree2 = 1273,
	[OriginalName("StringTableId_TearlessGateTip1")]
	StringTableId_TearlessGateTip1 = 1275,
	[OriginalName("StringTableId_TearlessGateTip2")]
	StringTableId_TearlessGateTip2 = 1276,
	[OriginalName("StringTableId_TearlessGateTip3")]
	StringTableId_TearlessGateTip3 = 1277,
	[OriginalName("StringTableId_LostRewardRetrievalDesc")]
	StringTableId_LostRewardRetrievalDesc = 1278,
	[OriginalName("StringTableId_ScrollUnLoad2")]
	StringTableId_ScrollUnLoad2 = 1279,
	[OriginalName("StringTableId_HomeTravelLoc14")]
	StringTableId_HomeTravelLoc14 = 1280,
	[OriginalName("StringTableId_DunHuangMuralLockTip")]
	StringTableId_DunHuangMuralLockTip = 1281,
	[OriginalName("StringTableId_DunHuangcolorLockTip")]
	StringTableId_DunHuangcolorLockTip = 1282,
	[OriginalName("StringTableId_DunHuangShareStr1")]
	StringTableId_DunHuangShareStr1 = 1283,
	[OriginalName("StringTableId_DunHuangShareStr2")]
	StringTableId_DunHuangShareStr2 = 1284,
	[OriginalName("StringTableId_CollectHeroTip")]
	StringTableId_CollectHeroTip = 1285,
	[OriginalName("StringTableId_CanelCollectHeroTip")]
	StringTableId_CanelCollectHeroTip = 1286,
	[OriginalName("StringTableId_HomeTravelLoc15")]
	StringTableId_HomeTravelLoc15 = 1287,
	[OriginalName("StringTableId_CharacterFiltrateFailTip")]
	StringTableId_CharacterFiltrateFailTip = 1288,
	[OriginalName("StringTableId_JianghuSweepAddItemNotEnoughTip")]
	StringTableId_JianghuSweepAddItemNotEnoughTip = 1289,
	[OriginalName("StringTableId_JianghuSweepAddTimeTip")]
	StringTableId_JianghuSweepAddTimeTip = 1290,
	[OriginalName("StringTableId_DunHuangDrawColorLockTip")]
	StringTableId_DunHuangDrawColorLockTip = 1291,
	[OriginalName("StringTableId_SecretTreasureNotGet")]
	StringTableId_SecretTreasureNotGet = 1292,
	[OriginalName("StringTableId_GetDelegateMissionSucceed")]
	StringTableId_GetDelegateMissionSucceed = 1293,
	[OriginalName("StringTableId_TearlessGateShopRefreshTip")]
	StringTableId_TearlessGateShopRefreshTip = 1294,
	[OriginalName("StringTableId_TearlessGateItemNotGet")]
	StringTableId_TearlessGateItemNotGet = 1295,
	[OriginalName("StringTableId_TearlessGateMissionTip1")]
	StringTableId_TearlessGateMissionTip1 = 1296,
	[OriginalName("StringTableId_Format_Minute")]
	StringTableId_Format_Minute = 1297,
	[OriginalName("StringTableId_Format_HourMinute")]
	StringTableId_Format_HourMinute = 1298,
	[OriginalName("StringTableId_Format_DayHour")]
	StringTableId_Format_DayHour = 1299,
	[OriginalName("StringTableId_Format_DayHourMinute")]
	StringTableId_Format_DayHourMinute = 1300,
	[OriginalName("StringTableId_TearlessGateBagTip1")]
	StringTableId_TearlessGateBagTip1 = 1301,
	[OriginalName("StringTableId_SoulArrangeTip1")]
	StringTableId_SoulArrangeTip1 = 1302,
	[OriginalName("StringTableId_SoulArrangeTip2")]
	StringTableId_SoulArrangeTip2 = 1303,
	[OriginalName("StringTableId_SoulArrangeTip3")]
	StringTableId_SoulArrangeTip3 = 1304,
	[OriginalName("StringTableId_SoulArrangeTip5")]
	StringTableId_SoulArrangeTip5 = 1305,
	[OriginalName("StringTableId_SoulArrangeTip6")]
	StringTableId_SoulArrangeTip6 = 1306,
	[OriginalName("StringTableId_SoulArrangeTip7")]
	StringTableId_SoulArrangeTip7 = 1307,
	[OriginalName("StringTableId_SoulArrangeTip8")]
	StringTableId_SoulArrangeTip8 = 1308,
	[OriginalName("StringTableId_SoulArrangeTip9")]
	StringTableId_SoulArrangeTip9 = 1309,
	[OriginalName("StringTableId_SoulArrangeTip10")]
	StringTableId_SoulArrangeTip10 = 1310,
	[OriginalName("StringTableId_SoulArrangeTip11")]
	StringTableId_SoulArrangeTip11 = 1311,
	[OriginalName("StringTableId_SoulArrangeTip12")]
	StringTableId_SoulArrangeTip12 = 1312,
	[OriginalName("StringTableId_SoulArrangeTip13")]
	StringTableId_SoulArrangeTip13 = 1313,
	[OriginalName("StringTableId_SoulArrangeTip14")]
	StringTableId_SoulArrangeTip14 = 1314,
	[OriginalName("StringTableId_TearlessGateNoDamage")]
	StringTableId_TearlessGateNoDamage = 1315,
	[OriginalName("StringTableId_TearlessGateDeadWinRestart")]
	StringTableId_TearlessGateDeadWinRestart = 1316,
	[OriginalName("StringTableId_TearlessGateDeadWinWithdraw")]
	StringTableId_TearlessGateDeadWinWithdraw = 1317,
	[OriginalName("StringTableId_SoulArrangeTip15")]
	StringTableId_SoulArrangeTip15 = 1318,
	[OriginalName("StringTableId_TearlessGateRestart")]
	StringTableId_TearlessGateRestart = 1319,
	[OriginalName("StringTableId_StarCrystalSparkleMaterialEnough")]
	StringTableId_StarCrystalSparkleMaterialEnough = 1320,
	[OriginalName("StringTableId_StarCrystalSparkleMaterialNotEnough")]
	StringTableId_StarCrystalSparkleMaterialNotEnough = 1321,
	[OriginalName("StringTableId_StarCrystalWarningBatchShine")]
	StringTableId_StarCrystalWarningBatchShine = 1322,
	[OriginalName("StringTableId_ContinuousSweepNoEnoughSweepTime")]
	StringTableId_ContinuousSweepNoEnoughSweepTime = 1323,
	[OriginalName("StringTableId_ContinuousSweepNoSweepItem")]
	StringTableId_ContinuousSweepNoSweepItem = 1324,
	[OriginalName("StringTableId_ContinuousSweepNoEnergy")]
	StringTableId_ContinuousSweepNoEnergy = 1325,
	[OriginalName("StringTableId_ContinuousSweepSoulOverflow")]
	StringTableId_ContinuousSweepSoulOverflow = 1326,
	[OriginalName("StringTableId_ContinuousSweepInstanceCountNotEnough")]
	StringTableId_ContinuousSweepInstanceCountNotEnough = 1327,
	[OriginalName("StringTableId_HomeCookSpeicalTip1")]
	StringTableId_HomeCookSpeicalTip1 = 1328,
	[OriginalName("StringTableId_BatchSweepIndexTitle")]
	StringTableId_BatchSweepIndexTitle = 1329,
	[OriginalName("StringTableId_SupplementTimesToContinuousSweep")]
	StringTableId_SupplementTimesToContinuousSweep = 1330,
	[OriginalName("StringTableId_FishGamePopMsg")]
	StringTableId_FishGamePopMsg = 1331,
	[OriginalName("StringTableId_FishGameResultRecord1")]
	StringTableId_FishGameResultRecord1 = 1332,
	[OriginalName("StringTableId_FishGameResultRecord2")]
	StringTableId_FishGameResultRecord2 = 1333,
	[OriginalName("StringTableId_FishGameQuit")]
	StringTableId_FishGameQuit = 1334,
	[OriginalName("StringTableId_FaBaoLingBaoExtractMaterialNotEnough")]
	StringTableId_FaBaoLingBaoExtractMaterialNotEnough = 1335,
	[OriginalName("StringTableId_FaBaoFuMoNeedGotoWeaponUI")]
	StringTableId_FaBaoFuMoNeedGotoWeaponUI = 1336,
	[OriginalName("StringTableId_FaBaoFuMoSlotNeedLevel")]
	StringTableId_FaBaoFuMoSlotNeedLevel = 1337,
	[OriginalName("StringTableId_FaBaoFuMoConfirmUnuseFaBao")]
	StringTableId_FaBaoFuMoConfirmUnuseFaBao = 1338,
	[OriginalName("StringTableId_YunShanTeamLevelUp")]
	StringTableId_YunShanTeamLevelUp = 1339,
	[OriginalName("StringTableId_YunShanNewSkill")]
	StringTableId_YunShanNewSkill = 1340,
	[OriginalName("StringTableId_YunShanJoinTeam")]
	StringTableId_YunShanJoinTeam = 1341,
	[OriginalName("StringTableId_YunShanLeaveTeam")]
	StringTableId_YunShanLeaveTeam = 1342,
	[OriginalName("StringTableId_YunShanDistanceTooFar")]
	StringTableId_YunShanDistanceTooFar = 1343,
	[OriginalName("StringTableId_YunShanRespawnTips")]
	StringTableId_YunShanRespawnTips = 1344,
	[OriginalName("StringTableId_PlayerCardNameTip1")]
	StringTableId_PlayerCardNameTip1 = 1345,
	[OriginalName("StringTableId_FaBaoFuMoWrongCareer")]
	StringTableId_FaBaoFuMoWrongCareer = 1346,
	[OriginalName("StringTableId_CourseArenaInsufficientCard")]
	StringTableId_CourseArenaInsufficientCard = 1347,
	[OriginalName("StringTableId_CourseArenaNoneedCard")]
	StringTableId_CourseArenaNoneedCard = 1348,
	[OriginalName("StringTableId_CourseArenaCardProtected")]
	StringTableId_CourseArenaCardProtected = 1349,
	[OriginalName("StringTableId_CourseArenaCardAlreadyFull")]
	StringTableId_CourseArenaCardAlreadyFull = 1350,
	[OriginalName("StringTableId_JianghuCollectAddTimeTip")]
	StringTableId_JianghuCollectAddTimeTip = 1351,
	[OriginalName("StringTableId_JianghuCollectAddItemNotEnoughTip")]
	StringTableId_JianghuCollectAddItemNotEnoughTip = 1352,
	[OriginalName("StringTableId_FaBaoLevelUpGetNewSkill")]
	StringTableId_FaBaoLevelUpGetNewSkill = 1353,
	[OriginalName("StringTableId_FaBaoLevelUpGetNewFuMoBuff")]
	StringTableId_FaBaoLevelUpGetNewFuMoBuff = 1354,
	[OriginalName("StringTableId_FaBaoLevelUpGetNewFuMoSlot")]
	StringTableId_FaBaoLevelUpGetNewFuMoSlot = 1355,
	[OriginalName("StringTableId_LianYaoQuitInfo")]
	StringTableId_LianYaoQuitInfo = 1356,
	[OriginalName("StringTableId_FuncLocked")]
	StringTableId_FuncLocked = 1357,
	[OriginalName("StringTableId_FaBaoInstallFull")]
	StringTableId_FaBaoInstallFull = 1358,
	[OriginalName("StringTableId_RechargeRebatesProgress")]
	StringTableId_RechargeRebatesProgress = 1359,
	[OriginalName("StringTableId_FaBaoJuHuaNeedMaterial")]
	StringTableId_FaBaoJuHuaNeedMaterial = 1360,
	[OriginalName("StringTableId_FaBaoSkillInCDTip")]
	StringTableId_FaBaoSkillInCDTip = 1361,
	[OriginalName("StringTableId_SoulStoneMultipleChoose")]
	StringTableId_SoulStoneMultipleChoose = 1362,
	[OriginalName("StringTableId_RecommendActorInnerForce")]
	StringTableId_RecommendActorInnerForce = 1363,
	[OriginalName("StringTableId_RecommendActorEnhance")]
	StringTableId_RecommendActorEnhance = 1364,
	[OriginalName("StringTableId_RecommendActorUpgrade")]
	StringTableId_RecommendActorUpgrade = 1365,
	[OriginalName("StringTableId_RecommendActorUnlock")]
	StringTableId_RecommendActorUnlock = 1366,
	[OriginalName("StringTableId_RecommendActorActive")]
	StringTableId_RecommendActorActive = 1367,
	[OriginalName("StringTableId_RecommendActorWeaponDivine")]
	StringTableId_RecommendActorWeaponDivine = 1368,
	[OriginalName("StringTableId_Formation_HaveEmptyFaBaoSlotTip")]
	StringTableId_Formation_HaveEmptyFaBaoSlotTip = 1369,
	[OriginalName("StringTableId_FaBaoFuMoCantUsedByMoreHero")]
	StringTableId_FaBaoFuMoCantUsedByMoreHero = 1370,
	[OriginalName("StringTableId_FaBaoFuMoBuffNeedLevel")]
	StringTableId_FaBaoFuMoBuffNeedLevel = 1371,
	[OriginalName("StringTableId_FaBaoLingBaoExtractConfirm")]
	StringTableId_FaBaoLingBaoExtractConfirm = 1372,
	[OriginalName("StringTableId_PvpBuildPlanCopyConfirm")]
	StringTableId_PvpBuildPlanCopyConfirm = 1373,
	[OriginalName("StringTableId_FuTuChengTipsSortBtnDifficulty")]
	StringTableId_FuTuChengTipsSortBtnDifficulty = 1374,
	[OriginalName("StringTableId_YunShanHuJiaChangeConfirm")]
	StringTableId_YunShanHuJiaChangeConfirm = 1375,
	[OriginalName("StringTableId_YunShanAreaLockTip")]
	StringTableId_YunShanAreaLockTip = 1376,
	[OriginalName("StringTableId_FlopGameTip1")]
	StringTableId_FlopGameTip1 = 1377,
	[OriginalName("StringTableId_CourseArenaCardAlreadyEmpty")]
	StringTableId_CourseArenaCardAlreadyEmpty = 1378,
	[OriginalName("StringTableId_FuTuChengTipsSortBtnDefault")]
	StringTableId_FuTuChengTipsSortBtnDefault = 1379,
	[OriginalName("StringTableId_StartDoorWithoutFaBao")]
	StringTableId_StartDoorWithoutFaBao = 1380,
	[OriginalName("StringTableId_TearlessGateFaBaoLevelEffectLockTip")]
	StringTableId_TearlessGateFaBaoLevelEffectLockTip = 1381,
	[OriginalName("StringTableId_TearlessGateTip6")]
	StringTableId_TearlessGateTip6 = 1382,
	[OriginalName("StringTableId_TearlessGateTip7")]
	StringTableId_TearlessGateTip7 = 1383,
	[OriginalName("StringTableId_TearlessGateTip8")]
	StringTableId_TearlessGateTip8 = 1384,
	[OriginalName("StringTableId_TearlessGateTip9")]
	StringTableId_TearlessGateTip9 = 1385,
	[OriginalName("StringTableId_PeakArenaSearchCopyTip")]
	StringTableId_PeakArenaSearchCopyTip = 1386,
	[OriginalName("StringTableId_PeakArenaSearchIdError")]
	StringTableId_PeakArenaSearchIdError = 1387,
	[OriginalName("StringTableId_PeakArenaSearchNone")]
	StringTableId_PeakArenaSearchNone = 1388,
	[OriginalName("StringTableId_ChatWisperOfflineVoiceTip")]
	StringTableId_ChatWisperOfflineVoiceTip = 1389,
	[OriginalName("StringTableId_HuanShouResourcePointLockTip")]
	StringTableId_HuanShouResourcePointLockTip = 1390,
	[OriginalName("StringTableId_HuanShouPrayPointLockTip")]
	StringTableId_HuanShouPrayPointLockTip = 1391,
	[OriginalName("StringTableId_SBSectOrganLockTip")]
	StringTableId_SBSectOrganLockTip = 1392,
	[OriginalName("StringTableId_SBSectOrganUpgradeConditionTip")]
	StringTableId_SBSectOrganUpgradeConditionTip = 1393,
	[OriginalName("StringTableId_SBSectOrganSkillLockTip")]
	StringTableId_SBSectOrganSkillLockTip = 1394,
	[OriginalName("StringTableId_SBSectOrganSkillDetailLockTip")]
	StringTableId_SBSectOrganSkillDetailLockTip = 1395,
	[OriginalName("StringTableId_SBSectOrganFeatureLopTip")]
	StringTableId_SBSectOrganFeatureLopTip = 1396,
	[OriginalName("StringTableId_SBSectOrganLevelTip")]
	StringTableId_SBSectOrganLevelTip = 1397,
	[OriginalName("StringTableId_SBSectClearFormationTip")]
	StringTableId_SBSectClearFormationTip = 1398,
	[OriginalName("StringTableId_SBSectFormationNeedCharTip")]
	StringTableId_SBSectFormationNeedCharTip = 1399,
	[OriginalName("StringTableId_SBSectFormationSaveSuccessTip")]
	StringTableId_SBSectFormationSaveSuccessTip = 1400,
	[OriginalName("StringTableId_SBSectFormationWillLoseTip")]
	StringTableId_SBSectFormationWillLoseTip = 1401,
	[OriginalName("StringTableId_SBSectFormationPointExceedTip")]
	StringTableId_SBSectFormationPointExceedTip = 1402,
	[OriginalName("StringTableId_CampNewUnlockTip")]
	StringTableId_CampNewUnlockTip = 1403,
	[OriginalName("StringTableId_SBSectMemberSlotLock")]
	StringTableId_SBSectMemberSlotLock = 1404,
	[OriginalName("StringTableId_SBSectCantBeShiFu")]
	StringTableId_SBSectCantBeShiFu = 1405,
	[OriginalName("StringTableId_SBSectFormationTacticLoseTip")]
	StringTableId_SBSectFormationTacticLoseTip = 1406,
	[OriginalName("StringTableId_HuanShouPrayAddTimeTip")]
	StringTableId_HuanShouPrayAddTimeTip = 1407,
	[OriginalName("StringTableId_HuanShouResourcePointMaxTip")]
	StringTableId_HuanShouResourcePointMaxTip = 1408,
	[OriginalName("StringTableId_HuanShouCrystalTermUnlockTip")]
	StringTableId_HuanShouCrystalTermUnlockTip = 1409,
	[OriginalName("StringTableId_BackFlowCurrencyConvertTip")]
	StringTableId_BackFlowCurrencyConvertTip = 1410,
	[OriginalName("StringTableId_SBSectStrategyUnlockTip")]
	StringTableId_SBSectStrategyUnlockTip = 1411,
	[OriginalName("StringTableId_SBSectStrategyIsLockedTip")]
	StringTableId_SBSectStrategyIsLockedTip = 1412,
	[OriginalName("StringTableId_SBSectStrategyInUseTip")]
	StringTableId_SBSectStrategyInUseTip = 1413,
	[OriginalName("StringTableId_SBSectSeasonReward")]
	StringTableId_SBSectSeasonReward = 1414,
	[OriginalName("StringTableId_SBSectSeasonOff")]
	StringTableId_SBSectSeasonOff = 1415,
	[OriginalName("StringTableId_SBSectSeasonTip")]
	StringTableId_SBSectSeasonTip = 1416,
	[OriginalName("StringTableId_PeakArenaSearchCopyPattern")]
	StringTableId_PeakArenaSearchCopyPattern = 1417,
	[OriginalName("StringTableId_HuanShouTip1")]
	StringTableId_HuanShouTip1 = 1418,
	[OriginalName("StringTableId_HuanShouTip2")]
	StringTableId_HuanShouTip2 = 1419,
	[OriginalName("StringTableId_HuanShouTip3")]
	StringTableId_HuanShouTip3 = 1420,
	[OriginalName("StringTableId_HuanShouTip4")]
	StringTableId_HuanShouTip4 = 1421,
	[OriginalName("StringTableId_HuanShouTip5")]
	StringTableId_HuanShouTip5 = 1422,
	[OriginalName("StringTableId_HuanShouTip6")]
	StringTableId_HuanShouTip6 = 1423,
	[OriginalName("StringTableId_ManualUnlockCardPoolTip")]
	StringTableId_ManualUnlockCardPoolTip = 1424,
	[OriginalName("StringTableId_FaBaoActivityShowTip1")]
	StringTableId_FaBaoActivityShowTip1 = 1425,
	[OriginalName("StringTableId_FaBaoActivityShowTip2")]
	StringTableId_FaBaoActivityShowTip2 = 1426,
	[OriginalName("StringTableId_FaBaoActivityShowTip3")]
	StringTableId_FaBaoActivityShowTip3 = 1427,
	[OriginalName("StringTableId_SBSectNotInRank")]
	StringTableId_SBSectNotInRank = 1428,
	[OriginalName("StringTableId_SBSectCopied")]
	StringTableId_SBSectCopied = 1429,
	[OriginalName("StringTableId_SBSectShareCodeIsNull")]
	StringTableId_SBSectShareCodeIsNull = 1430,
	[OriginalName("StringTableId_SBSectShareCode")]
	StringTableId_SBSectShareCode = 1431,
	[OriginalName("StringTableId_SBSectShareCodeNotMatch")]
	StringTableId_SBSectShareCodeNotMatch = 1432,
	[OriginalName("StringTableId_SBSectDeployReward")]
	StringTableId_SBSectDeployReward = 1433,
	[OriginalName("StringTableId_SBSectPVPMatchGiveUp")]
	StringTableId_SBSectPVPMatchGiveUp = 1434,
	[OriginalName("StringTableId_SBSectSeasonRemain")]
	StringTableId_SBSectSeasonRemain = 1435,
	[OriginalName("StringTableId_SBSectBeastNotFound")]
	StringTableId_SBSectBeastNotFound = 1436,
	[OriginalName("StringTableId_SBSectGiveUpConfirm")]
	StringTableId_SBSectGiveUpConfirm = 1437,
	[OriginalName("StringTableId_SBSectBattleInvalidTimeTip")]
	StringTableId_SBSectBattleInvalidTimeTip = 1438,
	[OriginalName("StringTableId_SBSectPVPMatchTimeOut")]
	StringTableId_SBSectPVPMatchTimeOut = 1439,
	[OriginalName("StringTableId_SBSectMsg1")]
	StringTableId_SBSectMsg1 = 1440,
	[OriginalName("StringTableId_SBSectMsg2")]
	StringTableId_SBSectMsg2 = 1441,
	[OriginalName("StringTableId_SBSectMsg3")]
	StringTableId_SBSectMsg3 = 1442,
	[OriginalName("StringTableId_SBSectMsg4")]
	StringTableId_SBSectMsg4 = 1443,
	[OriginalName("StringTableId_FabaoLvTip1")]
	StringTableId_FabaoLvTip1 = 1444,
	[OriginalName("StringTableId_SBSectMsg5")]
	StringTableId_SBSectMsg5 = 1445,
	[OriginalName("StringTableId_SBSectMsg6")]
	StringTableId_SBSectMsg6 = 1446,
	[OriginalName("StringTableId_SBSectMsg7")]
	StringTableId_SBSectMsg7 = 1447,
	[OriginalName("StringTableId_SBSectMsg8")]
	StringTableId_SBSectMsg8 = 1448,
	[OriginalName("StringTableId_SBSectMsg9")]
	StringTableId_SBSectMsg9 = 1449,
	[OriginalName("StringTableId_SBSectMsg10")]
	StringTableId_SBSectMsg10 = 1450,
	[OriginalName("StringTableId_SBSectMsg12")]
	StringTableId_SBSectMsg12 = 1451,
	[OriginalName("StringTableId_SBSectMsg13")]
	StringTableId_SBSectMsg13 = 1452,
	[OriginalName("StringTableId_SBSectMsg14")]
	StringTableId_SBSectMsg14 = 1453,
	[OriginalName("StringTableId_SBSectMsg15")]
	StringTableId_SBSectMsg15 = 1454,
	[OriginalName("StringTableId_SBSectMsg16")]
	StringTableId_SBSectMsg16 = 1455,
	[OriginalName("StringTableId_SBSectMsg17")]
	StringTableId_SBSectMsg17 = 1456,
	[OriginalName("StringTableId_SBSectShareCode2")]
	StringTableId_SBSectShareCode2 = 1457,
	[OriginalName("StringTableId_SBSectReportShareTip1")]
	StringTableId_SBSectReportShareTip1 = 1458,
	[OriginalName("StringTableId_CardPoolBannerTag_ShiZhiSha")]
	StringTableId_CardPoolBannerTag_ShiZhiSha = 1459,
	[OriginalName("StringTableId_CardPoolBannerTag_TianXuanXingYao")]
	StringTableId_CardPoolBannerTag_TianXuanXingYao = 1460,
	[OriginalName("StringTableId_CardPoolBannerTag_XianShiWeiYi")]
	StringTableId_CardPoolBannerTag_XianShiWeiYi = 1461,
	[OriginalName("StringTableId_SBSectFormationFailedTip")]
	StringTableId_SBSectFormationFailedTip = 1462,
	[OriginalName("StringTableId_HuanShouCrystalLockTip")]
	StringTableId_HuanShouCrystalLockTip = 1463,
	[OriginalName("StringTableId_HuanShouCrystalUnlockTip")]
	StringTableId_HuanShouCrystalUnlockTip = 1464,
	[OriginalName("StringTableId_SBSectAttackBackTip")]
	StringTableId_SBSectAttackBackTip = 1465,
	[OriginalName("StringTableId_NotHintThisSBSectSeason")]
	StringTableId_NotHintThisSBSectSeason = 1466,
	[OriginalName("StringTableId_HuanShouTip7")]
	StringTableId_HuanShouTip7 = 1467,
	[OriginalName("StringTableId_HuanShouTip8")]
	StringTableId_HuanShouTip8 = 1468,
	[OriginalName("StringTableId_SBSectMemberDragTip")]
	StringTableId_SBSectMemberDragTip = 1469,
	[OriginalName("StringTableId_ShilipoBuffE")]
	StringTableId_ShilipoBuffE = 1470,
	[OriginalName("StringTableId_ShilipoBuffF")]
	StringTableId_ShilipoBuffF = 1471,
	[OriginalName("StringTableId_ChatWisperOfflineNotFriendTip")]
	StringTableId_ChatWisperOfflineNotFriendTip = 1472,
	[OriginalName("StringTableId_BossChallengeOpenTip")]
	StringTableId_BossChallengeOpenTip = 1473,
	[OriginalName("StringTableId_BossChallengeEndTip")]
	StringTableId_BossChallengeEndTip = 1474,
	[OriginalName("StringTableId_Time_Hour2")]
	StringTableId_Time_Hour2 = 1475,
	[OriginalName("StringTableId_SBSectDeployBonusNotEffect")]
	StringTableId_SBSectDeployBonusNotEffect = 1476,
	[OriginalName("StringTableId_SBSectMatchCooldownTip")]
	StringTableId_SBSectMatchCooldownTip = 1477,
	[OriginalName("StringTableId_SBSectBattleQuitConfirmTip")]
	StringTableId_SBSectBattleQuitConfirmTip = 1478,
	[OriginalName("StringTableId_SBSectReputationReachWeekLimit")]
	StringTableId_SBSectReputationReachWeekLimit = 1479,
	[OriginalName("StringTableId_SBSectReputationReachChallengeLimit")]
	StringTableId_SBSectReputationReachChallengeLimit = 1480,
	[OriginalName("StringTableId_HuanShouTip9")]
	StringTableId_HuanShouTip9 = 1481,
	[OriginalName("StringTableId_SBSectStrategyDescEmpty")]
	StringTableId_SBSectStrategyDescEmpty = 1482,
	[OriginalName("StringTableId_SBSectStrategyTitleEmpty")]
	StringTableId_SBSectStrategyTitleEmpty = 1483,
	[OriginalName("StringTableId_HuanShouCrystalLockDecompose")]
	StringTableId_HuanShouCrystalLockDecompose = 1484,
	[OriginalName("StringTableId_OptionalBagSkinConfirmTip")]
	StringTableId_OptionalBagSkinConfirmTip = 1485,
	[OriginalName("StringTableId_SBSectCityUnlockTip")]
	StringTableId_SBSectCityUnlockTip = 1486,
	[OriginalName("StringTableId_MonthCardBuyTip")]
	StringTableId_MonthCardBuyTip = 1487,
	[OriginalName("StringTableId_StoryLockTip")]
	StringTableId_StoryLockTip = 1488,
	[OriginalName("StringTableId_ChallengeLockTip")]
	StringTableId_ChallengeLockTip = 1489,
	[OriginalName("StringTableId_RepeatLockTip")]
	StringTableId_RepeatLockTip = 1490,
	[OriginalName("StringTableId_LevelLockTip")]
	StringTableId_LevelLockTip = 1491,
	[OriginalName("StringTableId_CombatSpeedLimitTip")]
	StringTableId_CombatSpeedLimitTip = 1492,
	[OriginalName("StringTableId_CombatSpeedCannotChange")]
	StringTableId_CombatSpeedCannotChange = 1493,
	[OriginalName("StringTableId_CombatAniModeCannotChange")]
	StringTableId_CombatAniModeCannotChange = 1494,
	[OriginalName("StringTableId_CombatAniModeLimitTip1")]
	StringTableId_CombatAniModeLimitTip1 = 1495,
	[OriginalName("StringTableId_CombatAniModeLimitTip2")]
	StringTableId_CombatAniModeLimitTip2 = 1496,
	[OriginalName("StringTableId_CombatAniModeLimitTip3")]
	StringTableId_CombatAniModeLimitTip3 = 1497,
	[OriginalName("StringTableId_SweepTip")]
	StringTableId_SweepTip = 1498,
	[OriginalName("StringTableId_FaBaoActivityShowTip4")]
	StringTableId_FaBaoActivityShowTip4 = 1499,
	[OriginalName("StringTableId_FaBaoActivityShowTip5")]
	StringTableId_FaBaoActivityShowTip5 = 1500,
	[OriginalName("StringTableId_SBSectShareInvalidTip")]
	StringTableId_SBSectShareInvalidTip = 1501,
	[OriginalName("StringTableId_SBSectQieCuoTimeOutTip1")]
	StringTableId_SBSectQieCuoTimeOutTip1 = 1502,
	[OriginalName("StringTableId_SBSectQieCuoTimeOutTip2")]
	StringTableId_SBSectQieCuoTimeOutTip2 = 1503,
	[OriginalName("StringTableId_SBSectHuanShouCrystalReforgeNeedEvolveStage")]
	StringTableId_SBSectHuanShouCrystalReforgeNeedEvolveStage = 1504,
	[OriginalName("StringTableId_SBSectImportNotSatisfyTip")]
	StringTableId_SBSectImportNotSatisfyTip = 1505,
	[OriginalName("StringTableId_HuanShouTip10")]
	StringTableId_HuanShouTip10 = 1506,
	[OriginalName("StringTableId_SBSectHuanShouCrystalDecomposeConfirmDialog")]
	StringTableId_SBSectHuanShouCrystalDecomposeConfirmDialog = 1507,
	[OriginalName("StringTableId_AdventureEventSweepItemFull")]
	StringTableId_AdventureEventSweepItemFull = 1508,
	[OriginalName("StringTableId_SBSectShareCodeExpire")]
	StringTableId_SBSectShareCodeExpire = 1509,
	[OriginalName("StringTableId_HuanShouTip11")]
	StringTableId_HuanShouTip11 = 1510,
	[OriginalName("StringTableId_HuanShouTip12")]
	StringTableId_HuanShouTip12 = 1511,
	[OriginalName("StringTableId_HuanShouTip13")]
	StringTableId_HuanShouTip13 = 1512,
	[OriginalName("StringTableId_HuanShouTip14")]
	StringTableId_HuanShouTip14 = 1513,
	[OriginalName("StringTableId_FreeBlessOneDrawTip")]
	StringTableId_FreeBlessOneDrawTip = 1514,
	[OriginalName("StringTableId_PeakArenaCommonTips_11")]
	StringTableId_PeakArenaCommonTips_11 = 1515,
	[OriginalName("StringTableId_SouShenCardDecompoundTip")]
	StringTableId_SouShenCardDecompoundTip = 1516,
	[OriginalName("StringTableId_FaBaoActivityShowTip6")]
	StringTableId_FaBaoActivityShowTip6 = 1517,
	[OriginalName("StringTableId_ShouShenTip1")]
	StringTableId_ShouShenTip1 = 1518,
	[OriginalName("StringTableId_ShouShenTip2")]
	StringTableId_ShouShenTip2 = 1519,
	[OriginalName("StringTableId_ShouShenTip3")]
	StringTableId_ShouShenTip3 = 1521,
	[OriginalName("StringTableId_ShouShenTip4")]
	StringTableId_ShouShenTip4 = 1522,
	[OriginalName("StringTableId_ShouShenTip5")]
	StringTableId_ShouShenTip5 = 1523,
	[OriginalName("StringTableId_ShouShenLotteryInfo")]
	StringTableId_ShouShenLotteryInfo = 1524,
	[OriginalName("StringTableId_SouShenMonsterCardCareerName")]
	StringTableId_SouShenMonsterCardCareerName = 1525,
	[OriginalName("StringTableId_SouShenCharacterCardSkillCostTip")]
	StringTableId_SouShenCharacterCardSkillCostTip = 1526,
	[OriginalName("StringTableId_MonthCardGetTip")]
	StringTableId_MonthCardGetTip = 1527,
	[OriginalName("StringTableId_FaBaoActivityShowTip7")]
	StringTableId_FaBaoActivityShowTip7 = 1528,
	[OriginalName("StringTableId_SouShenCardGroupEditTip1")]
	StringTableId_SouShenCardGroupEditTip1 = 1529,
	[OriginalName("StringTableId_SouShenCardGroupEditTip2")]
	StringTableId_SouShenCardGroupEditTip2 = 1530,
	[OriginalName("StringTableId_SouShenCardGroupEditTip3")]
	StringTableId_SouShenCardGroupEditTip3 = 1531,
	[OriginalName("StringTableId_SouShenCardGroupEditTip4")]
	StringTableId_SouShenCardGroupEditTip4 = 1532,
	[OriginalName("StringTableId_SouShenCardGroupEditTip5")]
	StringTableId_SouShenCardGroupEditTip5 = 1533,
	[OriginalName("StringTableId_SouShenCardGroupEditTip6")]
	StringTableId_SouShenCardGroupEditTip6 = 1534,
	[OriginalName("StringTableId_SouShenCardGroupEditTip7")]
	StringTableId_SouShenCardGroupEditTip7 = 1535,
	[OriginalName("StringTableId_SouShenCardGroupEditTip8")]
	StringTableId_SouShenCardGroupEditTip8 = 1536,
	[OriginalName("StringTableId_SouShenCardGroupEditTip9")]
	StringTableId_SouShenCardGroupEditTip9 = 1537,
	[OriginalName("StringTableId_SouShenCardGroupEditTip10")]
	StringTableId_SouShenCardGroupEditTip10 = 1538,
	[OriginalName("StringTableId_SouShenCardGroupEditTip11")]
	StringTableId_SouShenCardGroupEditTip11 = 1539,
	[OriginalName("StringTableId_SouShenCardGroupEditTip12")]
	StringTableId_SouShenCardGroupEditTip12 = 1540,
	[OriginalName("StringTableId_SouShenCardGroupEditTip13")]
	StringTableId_SouShenCardGroupEditTip13 = 1541,
	[OriginalName("StringTableId_SouShenMana")]
	StringTableId_SouShenMana = 1542,
	[OriginalName("StringTableId_SouShenManaTip")]
	StringTableId_SouShenManaTip = 1543,
	[OriginalName("StringTableId_SouShenNoCardHistory")]
	StringTableId_SouShenNoCardHistory = 1544,
	[OriginalName("StringTableId_SouShenCanDoActionsTip")]
	StringTableId_SouShenCanDoActionsTip = 1545,
	[OriginalName("StringTableId_SouShenCardGroupEditTip14")]
	StringTableId_SouShenCardGroupEditTip14 = 1546,
	[OriginalName("StringTableId_SouShenCardGroupEditTip15")]
	StringTableId_SouShenCardGroupEditTip15 = 1547,
	[OriginalName("StringTableId_SouShenCardGroupEditTip16")]
	StringTableId_SouShenCardGroupEditTip16 = 1548,
	[OriginalName("StringTableId_SouShenChangeCard")]
	StringTableId_SouShenChangeCard = 1549,
	[OriginalName("StringTableId_SouShenCardBattleGetTip")]
	StringTableId_SouShenCardBattleGetTip = 1550,
	[OriginalName("StringTableId_SouShenCanDoActionsTip1")]
	StringTableId_SouShenCanDoActionsTip1 = 1551,
	[OriginalName("StringTableId_DelegateFragmentOverstepTip")]
	StringTableId_DelegateFragmentOverstepTip = 1552,
	[OriginalName("StringTableId_SouShenShenBing")]
	StringTableId_SouShenShenBing = 1553,
	[OriginalName("StringTableId_SouShenHunHe")]
	StringTableId_SouShenHunHe = 1554,
	[OriginalName("StringTableId_SouShenPvpBattleReportModeName")]
	StringTableId_SouShenPvpBattleReportModeName = 1555,
	[OriginalName("StringTableId_BagSoulFullTip")]
	StringTableId_BagSoulFullTip = 1556,
	[OriginalName("StringTableId_BagFullTip")]
	StringTableId_BagFullTip = 1557,
	[OriginalName("StringTableId_BagSoulCountWarning")]
	StringTableId_BagSoulCountWarning = 1558,
	[OriginalName("StringTableId_BagSoulFullTipWithUnusedSoul")]
	StringTableId_BagSoulFullTipWithUnusedSoul = 1559,
	[OriginalName("StringTableId_SouShenCanDoActionsTip2")]
	StringTableId_SouShenCanDoActionsTip2 = 1560,
	[OriginalName("StringTableId_SouShenReportShareTip")]
	StringTableId_SouShenReportShareTip = 1561,
	[OriginalName("StringTableId_SoulFilterPlanTip1")]
	StringTableId_SoulFilterPlanTip1 = 1562,
	[OriginalName("StringTableId_SoulFilterPlanTip2")]
	StringTableId_SoulFilterPlanTip2 = 1563,
	[OriginalName("StringTableId_SoulFilterPlanTip3")]
	StringTableId_SoulFilterPlanTip3 = 1564,
	[OriginalName("StringTableId_SoulFilterPlanTip4")]
	StringTableId_SoulFilterPlanTip4 = 1565,
	[OriginalName("StringTableId_SoulFilterPlanTip5")]
	StringTableId_SoulFilterPlanTip5 = 1566,
	[OriginalName("StringTableId_SoulFilterPlanTip6")]
	StringTableId_SoulFilterPlanTip6 = 1567,
	[OriginalName("StringTableId_SoulFilterPlanTip7")]
	StringTableId_SoulFilterPlanTip7 = 1568,
	[OriginalName("StringTableId_SoulFilterPlanTip8")]
	StringTableId_SoulFilterPlanTip8 = 1569,
	[OriginalName("StringTableId_SoulFilterPlanTip9")]
	StringTableId_SoulFilterPlanTip9 = 1570,
	[OriginalName("StringTableId_AppointTip1")]
	StringTableId_AppointTip1 = 1571,
	[OriginalName("StringTableId_AppointTip2")]
	StringTableId_AppointTip2 = 1572,
	[OriginalName("StringTableId_AppointTip3")]
	StringTableId_AppointTip3 = 1573,
	[OriginalName("StringTableId_AppointTip4")]
	StringTableId_AppointTip4 = 1574,
	[OriginalName("StringTableId_AppointTip5")]
	StringTableId_AppointTip5 = 1575,
	[OriginalName("StringTableId_AppointTip6")]
	StringTableId_AppointTip6 = 1576,
	[OriginalName("StringTableId_BagSoulCountWarningTip")]
	StringTableId_BagSoulCountWarningTip = 1577,
	[OriginalName("StringTableId_SouShenSkillTitle")]
	StringTableId_SouShenSkillTitle = 1578,
	[OriginalName("StringTableId_SouShenPvpShareReportGuildTip")]
	StringTableId_SouShenPvpShareReportGuildTip = 1579,
	[OriginalName("StringTableId_XiyouTalentTotalLevelRequireTip")]
	StringTableId_XiyouTalentTotalLevelRequireTip = 1580,
	[OriginalName("StringTableId_XiYouBossChallengeUnlockTip")]
	StringTableId_XiYouBossChallengeUnlockTip = 1581,
	[OriginalName("StringTableId_XiYouGuardChallengeUnlockTip")]
	StringTableId_XiYouGuardChallengeUnlockTip = 1582,
	[OriginalName("StringTableId_XiyouFormationTip1")]
	StringTableId_XiyouFormationTip1 = 1583,
	[OriginalName("StringTableId_XiyouFormationTip2")]
	StringTableId_XiyouFormationTip2 = 1584,
	[OriginalName("StringTableId_XiyouBuyCardConfirmTip")]
	StringTableId_XiyouBuyCardConfirmTip = 1585,
	[OriginalName("StringTableId_XiyouRemoveCardConfirmTip")]
	StringTableId_XiyouRemoveCardConfirmTip = 1586,
	[OriginalName("StringTableId_XiyouChooseCardTip")]
	StringTableId_XiyouChooseCardTip = 1587,
	[OriginalName("StringTableId_XiyouChooseMaxCountTip")]
	StringTableId_XiyouChooseMaxCountTip = 1588,
	[OriginalName("StringTableId_XiyouBuyCardConfimTitle")]
	StringTableId_XiyouBuyCardConfimTitle = 1589,
	[OriginalName("StringTableId_XiyouRemoveCardConfimTitle")]
	StringTableId_XiyouRemoveCardConfimTitle = 1590,
	[OriginalName("StringTableId_SoulFilterPlanTip10")]
	StringTableId_SoulFilterPlanTip10 = 1591,
	[OriginalName("StringTableId_XiyouRogueStoreBuySuccess")]
	StringTableId_XiyouRogueStoreBuySuccess = 1592,
	[OriginalName("StringTableId_XiyouRogueStoreSkipTip")]
	StringTableId_XiyouRogueStoreSkipTip = 1593,
	[OriginalName("StringTableId_SpecialCollectionHeadFrame")]
	StringTableId_SpecialCollectionHeadFrame = 1594,
	[OriginalName("StringTableId_SpecialCollectionNameplate")]
	StringTableId_SpecialCollectionNameplate = 1595,
	[OriginalName("StringTableId_SpecialCollectionPet")]
	StringTableId_SpecialCollectionPet = 1596,
	[OriginalName("StringTableId_SpecialCollectionEnchantmentScroll")]
	StringTableId_SpecialCollectionEnchantmentScroll = 1597,
	[OriginalName("StringTableId_NewPlayerGiftBuyLevelTip")]
	StringTableId_NewPlayerGiftBuyLevelTip = 1598,
	[OriginalName("StringTableId_XiYouNoCardSelectToBuy")]
	StringTableId_XiYouNoCardSelectToBuy = 1599,
	[OriginalName("StringTableId_XiYouNoCardSelectToRemove")]
	StringTableId_XiYouNoCardSelectToRemove = 1600,
	[OriginalName("StringTableId_XiYouNoCardSelectToCopy")]
	StringTableId_XiYouNoCardSelectToCopy = 1601,
	[OriginalName("StringTableId_XiYouRogueGiveUpTip")]
	StringTableId_XiYouRogueGiveUpTip = 1602,
	[OriginalName("StringTableId_SouShenPuzzleFreezeTip")]
	StringTableId_SouShenPuzzleFreezeTip = 1603,
	[OriginalName("StringTableId_HallCanNotEnterTip")]
	StringTableId_HallCanNotEnterTip = 1604,
	[OriginalName("StringTableId_XiYouChooseCardLessTip")]
	StringTableId_XiYouChooseCardLessTip = 1605,
	[OriginalName("StringTableId_XiYouRogueSkipEventTip")]
	StringTableId_XiYouRogueSkipEventTip = 1606,
	[OriginalName("StringTableId_XiYouRogueCompeleteEventTip")]
	StringTableId_XiYouRogueCompeleteEventTip = 1607,
	[OriginalName("StringTableId_XiYouRogueUnlock")]
	StringTableId_XiYouRogueUnlock = 1608,
	[OriginalName("StringTableId_XiYouJumpCardErrorTip")]
	StringTableId_XiYouJumpCardErrorTip = 1609,
	[OriginalName("StringTableId_XiYouRogueStartErrorTip1")]
	StringTableId_XiYouRogueStartErrorTip1 = 1610,
	[OriginalName("StringTableId_SanTuChuanUnlock")]
	StringTableId_SanTuChuanUnlock = 1611,
	[OriginalName("StringTableId_SanTuChuanConfirm")]
	StringTableId_SanTuChuanConfirm = 1612,
	[OriginalName("StringTableId_HomeXLSetTip1")]
	StringTableId_HomeXLSetTip1 = 1613,
	[OriginalName("StringTableId_HomeXLSetTip2")]
	StringTableId_HomeXLSetTip2 = 1614,
	[OriginalName("StringTableId_HomeXLSetTip3")]
	StringTableId_HomeXLSetTip3 = 1615,
	[OriginalName("StringTableId_SouShenCanNotEnterHallTip")]
	StringTableId_SouShenCanNotEnterHallTip = 1616,
	[OriginalName("StringTableId_HomeXianLinAutoFoodLock")]
	StringTableId_HomeXianLinAutoFoodLock = 1617,
	[OriginalName("StringTableId_HomeTravelSetTip")]
	StringTableId_HomeTravelSetTip = 1618,
	[OriginalName("StringTableId_GuildBattleDeployStagePveTip1")]
	StringTableId_GuildBattleDeployStagePveTip1 = 1619,
	[OriginalName("StringTableId_GuildBattleBattleStagePveTip1")]
	StringTableId_GuildBattleBattleStagePveTip1 = 1620,
	[OriginalName("StringTableId_SouShenCardPoolOpenTimeTip")]
	StringTableId_SouShenCardPoolOpenTimeTip = 1621,
	[OriginalName("StringTableId_HomeTravelSetTip1")]
	StringTableId_HomeTravelSetTip1 = 1622,
	[OriginalName("StringTableId_HomeTravelSetTip2")]
	StringTableId_HomeTravelSetTip2 = 1623,
	[OriginalName("StringTableId_HomeTravelSetTip3")]
	StringTableId_HomeTravelSetTip3 = 1624,
	[OriginalName("StringTableId_HomeTravelSetTip4")]
	StringTableId_HomeTravelSetTip4 = 1625,
	[OriginalName("StringTableId_HomeTravelSetTip5")]
	StringTableId_HomeTravelSetTip5 = 1626,
	[OriginalName("StringTableId_HomeTravelSetTip6")]
	StringTableId_HomeTravelSetTip6 = 1627,
	[OriginalName("StringTableId_HomeTravelSetTip7")]
	StringTableId_HomeTravelSetTip7 = 1628,
	[OriginalName("StringTableId_SoulAbyssDamageUnit2")]
	StringTableId_SoulAbyssDamageUnit2 = 1629,
	[OriginalName("StringTableId_TimeLimitItemExpiredTip")]
	StringTableId_TimeLimitItemExpiredTip = 1630,
	[OriginalName("StringTableId_SpecificItemExchangeConfirmTip")]
	StringTableId_SpecificItemExchangeConfirmTip = 1631,
	[OriginalName("StringTableId_SpecificItemUseTip")]
	StringTableId_SpecificItemUseTip = 1632,
	[OriginalName("StringTableId_HomeTravelSetTip8")]
	StringTableId_HomeTravelSetTip8 = 1633,
	[OriginalName("StringTableId_HomeTravelSetTip9")]
	StringTableId_HomeTravelSetTip9 = 1634,
	[OriginalName("StringTableId_HomeTravelSetTip10")]
	StringTableId_HomeTravelSetTip10 = 1635,
	[OriginalName("StringTableId_EquipmentSeparationTip1")]
	StringTableId_EquipmentSeparationTip1 = 1636,
	[OriginalName("StringTableId_EquipmentSeparationTip2")]
	StringTableId_EquipmentSeparationTip2 = 1637,
	[OriginalName("StringTableId_JiuRuCompanionChangeLevelTip1")]
	StringTableId_JiuRuCompanionChangeLevelTip1 = 1638,
	[OriginalName("StringTableId_JiuRuCompanionChangeLevelTip2")]
	StringTableId_JiuRuCompanionChangeLevelTip2 = 1639,
	[OriginalName("StringTableId_HomeTravelSetTip11")]
	StringTableId_HomeTravelSetTip11 = 1640,
	[OriginalName("StringTableId_ExchangeMaterialFailed")]
	StringTableId_ExchangeMaterialFailed = 1641,
	[OriginalName("StringTableId_JiuRuCompanionResetTip")]
	StringTableId_JiuRuCompanionResetTip = 1642,
	[OriginalName("StringTableId_RiftReviewTip1")]
	StringTableId_RiftReviewTip1 = 1643,
	[OriginalName("StringTableId_RiftReviewTip2")]
	StringTableId_RiftReviewTip2 = 1645,
	[OriginalName("StringTableId_RiftReviewTip3")]
	StringTableId_RiftReviewTip3 = 1646,
	[OriginalName("StringTableId_OwnTextTip")]
	StringTableId_OwnTextTip = 1647,
	[OriginalName("StringTableId_EquipmentSeparationTip3")]
	StringTableId_EquipmentSeparationTip3 = 1648,
	[OriginalName("StringTableId_EquipmentSeparationTip4")]
	StringTableId_EquipmentSeparationTip4 = 1649,
	[OriginalName("StringTableId_EquipmentSeparationTip5")]
	StringTableId_EquipmentSeparationTip5 = 1650,
	[OriginalName("StringTableId_EquipmentSeparationTip6")]
	StringTableId_EquipmentSeparationTip6 = 1651,
	[OriginalName("StringTableId_MoziRecommendHeroTip")]
	StringTableId_MoziRecommendHeroTip = 1652,
	[OriginalName("StringTableId_URLCollectionTip1")]
	StringTableId_URLCollectionTip1 = 1653,
	[OriginalName("StringTableId_JiuRuCompanionSweepTip")]
	StringTableId_JiuRuCompanionSweepTip = 1654,
	[OriginalName("StringTableId_InnerUpgradePropertyReachLimitTip")]
	StringTableId_InnerUpgradePropertyReachLimitTip = 1655,
	[OriginalName("StringTableId_JiuRuCompanionAffixTitle")]
	StringTableId_JiuRuCompanionAffixTitle = 1656,
	[OriginalName("StringTableId_ItemCountNotEnough")]
	StringTableId_ItemCountNotEnough = 1657,
	[OriginalName("StringTableId_ULRBoxName")]
	StringTableId_ULRBoxName = 1658,
	[OriginalName("StringTableId_ULRSetUpName")]
	StringTableId_ULRSetUpName = 1659,
	[OriginalName("StringTableId_ULRHangUpName")]
	StringTableId_ULRHangUpName = 1660,
	[OriginalName("StringTableId_ULRClayName")]
	StringTableId_ULRClayName = 1661,
	[OriginalName("StringTableId_ULRCdName")]
	StringTableId_ULRCdName = 1662,
	[OriginalName("StringTableId_ULRBadgeName")]
	StringTableId_ULRBadgeName = 1663,
	[OriginalName("StringTableId_ULRHeroDisplayName")]
	StringTableId_ULRHeroDisplayName = 1664,
	[OriginalName("StringTableId_OperationalActivityBigTypeHotSale")]
	StringTableId_OperationalActivityBigTypeHotSale = 1665,
	[OriginalName("StringTableId_ULRSoundDiscName")]
	StringTableId_ULRSoundDiscName = 1666,
	[OriginalName("StringTableId_ULRGaidenTip")]
	StringTableId_ULRGaidenTip = 1667,
	[OriginalName("StringTableId_ULRSoundDiscLockTip")]
	StringTableId_ULRSoundDiscLockTip = 1668,
	[OriginalName("StringTableId_ULREntryBoxName")]
	StringTableId_ULREntryBoxName = 1669,
	[OriginalName("StringTableId_SelectCardPresentShareTip")]
	StringTableId_SelectCardPresentShareTip = 1670,
	[OriginalName("StringTableId_EffectKillTip1")]
	StringTableId_EffectKillTip1 = 1671,
	[OriginalName("StringTableId_EffectKillTip2")]
	StringTableId_EffectKillTip2 = 1672,
	[OriginalName("StringTableId_ULRTip1")]
	StringTableId_ULRTip1 = 1673,
	[OriginalName("StringTableId_EffectKillTip3")]
	StringTableId_EffectKillTip3 = 1674,
	[OriginalName("StringTableId_CommonUnlockTimeTip")]
	StringTableId_CommonUnlockTimeTip = 1675,
	[OriginalName("StringTableId_ULRSoundUnlockTip")]
	StringTableId_ULRSoundUnlockTip = 1676,
	[OriginalName("StringTableId_EffectKillTip4")]
	StringTableId_EffectKillTip4 = 1677,
	[OriginalName("StringTableId_EffectKillTip5")]
	StringTableId_EffectKillTip5 = 1678,
	[OriginalName("StringTableId_WangZhiYuanStage1")]
	StringTableId_WangZhiYuanStage1 = 1679,
	[OriginalName("StringTableId_WangZhiYuanStage2")]
	StringTableId_WangZhiYuanStage2 = 1680,
	[OriginalName("StringTableId_WangZhiYuanEndless")]
	StringTableId_WangZhiYuanEndless = 1681,
	[OriginalName("StringTableId_WangZhiYuanReBattle")]
	StringTableId_WangZhiYuanReBattle = 1682,
	[OriginalName("StringTableId_WangZhiYuanStartBattle")]
	StringTableId_WangZhiYuanStartBattle = 1683,
	[OriginalName("StringTableId_CommonEndTimeTip")]
	StringTableId_CommonEndTimeTip = 1684,
	[OriginalName("StringTableId_FaBaoTip1")]
	StringTableId_FaBaoTip1 = 1685,
	[OriginalName("StringTableId_WangZhiRecommendHeroTip")]
	StringTableId_WangZhiRecommendHeroTip = 1686,
	[OriginalName("StringTableId_BattleStoreNoCurrencyTip")]
	StringTableId_BattleStoreNoCurrencyTip = 1687,
	[OriginalName("StringTableId_BattleStoreNoRecipeTip")]
	StringTableId_BattleStoreNoRecipeTip = 1688,
	[OriginalName("StringTableId_BattleStoreCloseTip")]
	StringTableId_BattleStoreCloseTip = 1689,
	[OriginalName("StringTableId_EightDiagramAssistLockEffect")]
	StringTableId_EightDiagramAssistLockEffect = 1690,
	[OriginalName("StringTableId_BattleCardFatigueDamage")]
	StringTableId_BattleCardFatigueDamage = 1691,
	[OriginalName("StringTableId_BattleCardFatigueDamageDesc")]
	StringTableId_BattleCardFatigueDamageDesc = 1692,
	[OriginalName("StringTableId_BattleCardFatigueDamageDesc2")]
	StringTableId_BattleCardFatigueDamageDesc2 = 1693,
	[OriginalName("StringTableId_JianghuCallengeModeLockTip2")]
	StringTableId_JianghuCallengeModeLockTip2 = 1694,
	[OriginalName("StringTableId_EightDiagramTip1")]
	StringTableId_EightDiagramTip1 = 1695,
	[OriginalName("StringTableId_FaBaoActivityShowTip8")]
	StringTableId_FaBaoActivityShowTip8 = 1696,
	[OriginalName("StringTableId_FaBaoActivityShowTip9")]
	StringTableId_FaBaoActivityShowTip9 = 1697,
	[OriginalName("StringTableId_FaBaoJuLingActivityShowTip1")]
	StringTableId_FaBaoJuLingActivityShowTip1 = 1698,
	[OriginalName("StringTableId_PeakArenaRewardTip1")]
	StringTableId_PeakArenaRewardTip1 = 1699,
	[OriginalName("StringTableId_PeakArenaRewardTip2")]
	StringTableId_PeakArenaRewardTip2 = 1700,
	[OriginalName("StringTableId_FaBaoRankTip1")]
	StringTableId_FaBaoRankTip1 = 1701,
	[OriginalName("StringTableId_CloudGalleryGiveUpTip")]
	StringTableId_CloudGalleryGiveUpTip = 1702,
	[OriginalName("StringTableId_FengShenTip1")]
	StringTableId_FengShenTip1 = 1703,
	[OriginalName("StringTableId_FengShenTip2")]
	StringTableId_FengShenTip2 = 1704,
	[OriginalName("StringTableId_FengShenTip3")]
	StringTableId_FengShenTip3 = 1705,
	[OriginalName("StringTableId_FengShenTip4")]
	StringTableId_FengShenTip4 = 1706,
	[OriginalName("StringTableId_FengShenTip5")]
	StringTableId_FengShenTip5 = 1707,
	[OriginalName("StringTableId_FengShenTip6")]
	StringTableId_FengShenTip6 = 1708,
	[OriginalName("StringTableId_FaBaoRankTip2")]
	StringTableId_FaBaoRankTip2 = 1709,
	[OriginalName("StringTableId_FaBaoRankTip3")]
	StringTableId_FaBaoRankTip3 = 1710,
	[OriginalName("StringTableId_FaBaoRankTip4")]
	StringTableId_FaBaoRankTip4 = 1711,
	[OriginalName("StringTableId_FengShenLeaderShipTip")]
	StringTableId_FengShenLeaderShipTip = 1712,
	[OriginalName("StringTableId_FengShenCharmTip")]
	StringTableId_FengShenCharmTip = 1713,
	[OriginalName("StringTableId_FengShenIntelligenceTip")]
	StringTableId_FengShenIntelligenceTip = 1714,
	[OriginalName("StringTableId_FengShenForceTip")]
	StringTableId_FengShenForceTip = 1715,
	[OriginalName("StringTableId_FengShenMoraleTip")]
	StringTableId_FengShenMoraleTip = 1716,
	[OriginalName("StringTableId_FengShenTrainRecordRestTip")]
	StringTableId_FengShenTrainRecordRestTip = 1717,
	[OriginalName("StringTableId_FengShenTrainLackTrainCommandConfirmTip")]
	StringTableId_FengShenTrainLackTrainCommandConfirmTip = 1718,
	[OriginalName("StringTableId_FengShenTrainScheduleFillTip")]
	StringTableId_FengShenTrainScheduleFillTip = 1719,
	[OriginalName("StringTableId_FengShenPassiveSkillTip")]
	StringTableId_FengShenPassiveSkillTip = 1720,
	[OriginalName("StringTableId_FaBaoJuLingActivityShowTip2")]
	StringTableId_FaBaoJuLingActivityShowTip2 = 1721,
	[OriginalName("StringTableId_FengShenTip7")]
	StringTableId_FengShenTip7 = 1722,
	[OriginalName("StringTableId_FengShenTip8")]
	StringTableId_FengShenTip8 = 1723,
	[OriginalName("StringTableId_RewardGetRemainTip")]
	StringTableId_RewardGetRemainTip = 1724,
	[OriginalName("StringTableId_OPATJianghuRaceRankTip")]
	StringTableId_OPATJianghuRaceRankTip = 1725,
	[OriginalName("StringTableId_OPATJianghuRaceRankDescTip")]
	StringTableId_OPATJianghuRaceRankDescTip = 1726,
	[OriginalName("StringTableId_OPATJianghuFastRankTip")]
	StringTableId_OPATJianghuFastRankTip = 1727,
	[OriginalName("StringTableId_OPATJianghuRaceRankDescTip2")]
	StringTableId_OPATJianghuRaceRankDescTip2 = 1728,
	[OriginalName("StringTableId_FaBaoRankTip5")]
	StringTableId_FaBaoRankTip5 = 1729,
	[OriginalName("StringTableId_FaBaoRankTip6")]
	StringTableId_FaBaoRankTip6 = 1730,
	[OriginalName("StringTableId_FaBaoExchangeTip")]
	StringTableId_FaBaoExchangeTip = 1731,
	[OriginalName("StringTableId_FengShenTip9")]
	StringTableId_FengShenTip9 = 1732,
	[OriginalName("StringTableId_ShiQiZhiTip")]
	StringTableId_ShiQiZhiTip = 1733,
	[OriginalName("StringTableId_OPATJianghuDaXiaRankTip")]
	StringTableId_OPATJianghuDaXiaRankTip = 1734,
	[OriginalName("StringTableId_OPATJianghuChallangePanelTip")]
	StringTableId_OPATJianghuChallangePanelTip = 1735,
	[OriginalName("StringTableId_FengShenTrainRecordRestDescTip")]
	StringTableId_FengShenTrainRecordRestDescTip = 1736,
	[OriginalName("StringTableId_CloudGalleryNotPassHardTip")]
	StringTableId_CloudGalleryNotPassHardTip = 1737,
	[OriginalName("StringTableId_BattlePassExpOutOfLimitTip")]
	StringTableId_BattlePassExpOutOfLimitTip = 1738,
	[OriginalName("StringTableId_BattlePassOverMaxLevelTip")]
	StringTableId_BattlePassOverMaxLevelTip = 1739,
	[OriginalName("StringTableId_FengShenTrainAssistLockTip")]
	StringTableId_FengShenTrainAssistLockTip = 1740,
	[OriginalName("StringTableId_FaBaoJuLingActivityShowTip3")]
	StringTableId_FaBaoJuLingActivityShowTip3 = 1741,
	[OriginalName("StringTableId_FaBaoJuLingActivityShowTip4")]
	StringTableId_FaBaoJuLingActivityShowTip4 = 1742,
	[OriginalName("StringTableId_AllPropertyTip")]
	StringTableId_AllPropertyTip = 1743,
	[OriginalName("StringTableId_JianghuFaBaoTimeTip")]
	StringTableId_JianghuFaBaoTimeTip = 1744,
	[OriginalName("StringTableId_HotSpringGameComboEffect")]
	StringTableId_HotSpringGameComboEffect = 1745,
	[OriginalName("StringTableId_LiYuZhaoHuan")]
	StringTableId_LiYuZhaoHuan = 1746,
	[OriginalName("StringTableId_TeXuanFengLi")]
	StringTableId_TeXuanFengLi = 1747,
	[OriginalName("StringTableId_CrosswordGetLockWordTip")]
	StringTableId_CrosswordGetLockWordTip = 1748,
	[OriginalName("StringTableId_CrosswordWordLockTip")]
	StringTableId_CrosswordWordLockTip = 1749,
	[OriginalName("StringTableId_CrosswordRemoveWordTip")]
	StringTableId_CrosswordRemoveWordTip = 1750,
	[OriginalName("StringTableId_Win")]
	StringTableId_Win = 1751,
	[OriginalName("StringTableId_Lose")]
	StringTableId_Lose = 1752,
	[OriginalName("StringTableId_FaBaoJuLingActivityShowTip5")]
	StringTableId_FaBaoJuLingActivityShowTip5 = 1753,
	[OriginalName("StringTableId_FaBaoJuLingActivityShowTip6")]
	StringTableId_FaBaoJuLingActivityShowTip6 = 1754,
	[OriginalName("StringTableId_BattlePassMissionTipStr")]
	StringTableId_BattlePassMissionTipStr = 1755,
	[OriginalName("StringTableId_GiftStoreKillEffectAllUnLockTip")]
	StringTableId_GiftStoreKillEffectAllUnLockTip = 1756,
	[OriginalName("StringTableId_HotSpringGameCancelTip")]
	StringTableId_HotSpringGameCancelTip = 1757,
	[OriginalName("StringTableId_AccumulateSelectCardPhaseTip1")]
	StringTableId_AccumulateSelectCardPhaseTip1 = 1758,
	[OriginalName("StringTableId_AccumulateSelectCardPhaseTip2")]
	StringTableId_AccumulateSelectCardPhaseTip2 = 1759,
	[OriginalName("StringTableId_AccumulateSelectCardPhaseTip3")]
	StringTableId_AccumulateSelectCardPhaseTip3 = 1760,
	[OriginalName("StringTableId_AccumulateSelectCardPhaseTip4")]
	StringTableId_AccumulateSelectCardPhaseTip4 = 1761,
	[OriginalName("StringTableId_AccumulateSelectCardPhaseTip5")]
	StringTableId_AccumulateSelectCardPhaseTip5 = 1762,
	[OriginalName("StringTableId_BattlePassWeeklyMissionTipStr")]
	StringTableId_BattlePassWeeklyMissionTipStr = 1763,
	[OriginalName("StringTableId_HotSpringBroadcastTipFormat")]
	StringTableId_HotSpringBroadcastTipFormat = 1764,
	[OriginalName("StringTableId_CharacterSearchFail")]
	StringTableId_CharacterSearchFail = 1765,
	[OriginalName("StringTableId_CharacterSearchInputShort")]
	StringTableId_CharacterSearchInputShort = 1766,
	[OriginalName("StringTableId_CrossworRewardLockTip")]
	StringTableId_CrossworRewardLockTip = 1767,
	[OriginalName("StringTableId_CrosswordMapLockTip")]
	StringTableId_CrosswordMapLockTip = 1768,
	[OriginalName("StringTableId_ActivityUnLockAfterTip")]
	StringTableId_ActivityUnLockAfterTip = 1769,
	[OriginalName("StringTableId_VoucherUseTip")]
	StringTableId_VoucherUseTip = 1770,
	[OriginalName("StringTableId_SoulAbyssRecordChangeTip")]
	StringTableId_SoulAbyssRecordChangeTip = 1771,
	[OriginalName("StringTableId_SpringExperienceInfo0")]
	StringTableId_SpringExperienceInfo0 = 1772,
	[OriginalName("StringTableId_SpringExperienceInfo1")]
	StringTableId_SpringExperienceInfo1 = 1773,
	[OriginalName("StringTableId_SoulAbyssNewHardFirstHalfRepeatBattleTip")]
	StringTableId_SoulAbyssNewHardFirstHalfRepeatBattleTip = 1774,
	[OriginalName("StringTableId_SoulAbyssNewHardSecondHalfCanNotBattleTip")]
	StringTableId_SoulAbyssNewHardSecondHalfCanNotBattleTip = 1775,
	[OriginalName("StringTableId_SoulAbyssNewHardSecondHalfNotSetFormationTip")]
	StringTableId_SoulAbyssNewHardSecondHalfNotSetFormationTip = 1776,
	[OriginalName("StringTableId_AbyssChallengeCompletedInfoQueryNullTip")]
	StringTableId_AbyssChallengeCompletedInfoQueryNullTip = 1777,
	[OriginalName("StringTableId_SoulSuHunMaxPropCount")]
	StringTableId_SoulSuHunMaxPropCount = 1778,
	[OriginalName("StringTableId_AlreadyDeployHero")]
	StringTableId_AlreadyDeployHero = 1779,
	[OriginalName("StringTableId_SoulAbyssNewHardNeedPassFirstHalfTip")]
	StringTableId_SoulAbyssNewHardNeedPassFirstHalfTip = 1780,
	[OriginalName("StringTableId_DivineWeaponLevel1")]
	StringTableId_DivineWeaponLevel1 = 1781,
	[OriginalName("StringTableId_DivineWeaponLevel2")]
	StringTableId_DivineWeaponLevel2 = 1782,
	[OriginalName("StringTableId_DivineWeaponLevel3")]
	StringTableId_DivineWeaponLevel3 = 1783,
	[OriginalName("StringTableId_DivineWeaponLevel4")]
	StringTableId_DivineWeaponLevel4 = 1784,
	[OriginalName("StringTableId_DivineWeaponLevel5")]
	StringTableId_DivineWeaponLevel5 = 1785,
	[OriginalName("StringTableId_PeakArenaPlusModeName")]
	StringTableId_PeakArenaPlusModeName = 1786,
	[OriginalName("StringTableId_PeakArenaPlusBanPickIsPausing")]
	StringTableId_PeakArenaPlusBanPickIsPausing = 1787,
	[OriginalName("StringTableId_PeakArenaPlusBanTip1")]
	StringTableId_PeakArenaPlusBanTip1 = 1788,
	[OriginalName("StringTableId_PeakArenaPlusBanTip2")]
	StringTableId_PeakArenaPlusBanTip2 = 1789,
	[OriginalName("StringTableId_DuanHunConfirm1")]
	StringTableId_DuanHunConfirm1 = 1790,
	[OriginalName("StringTableId_DuanHunConfirm2")]
	StringTableId_DuanHunConfirm2 = 1791,
	[OriginalName("StringTableId_SoulDuanHunTip1")]
	StringTableId_SoulDuanHunTip1 = 1792,
	[OriginalName("StringTableId_SoulDuanHunTip2")]
	StringTableId_SoulDuanHunTip2 = 1793,
	[OriginalName("StringTableId_DuanHunConfirm3")]
	StringTableId_DuanHunConfirm3 = 1794,
	[OriginalName("StringTableId_DuanHunConfirm4")]
	StringTableId_DuanHunConfirm4 = 1795,
	[OriginalName("StringTableId_PeakArenaSeasonNumber")]
	StringTableId_PeakArenaSeasonNumber = 1796,
	[OriginalName("StringTableId_PeakArenaBuildTeamShenMoTip1")]
	StringTableId_PeakArenaBuildTeamShenMoTip1 = 1797,
	[OriginalName("StringTableId_PeakArenaBuildTeamShenMoTip2")]
	StringTableId_PeakArenaBuildTeamShenMoTip2 = 1798,
	[OriginalName("StringTableId_PeakArenaBuildTeamMyTeam")]
	StringTableId_PeakArenaBuildTeamMyTeam = 1799,
	[OriginalName("StringTableId_PeakArenaBuildTeamSpareTeam")]
	StringTableId_PeakArenaBuildTeamSpareTeam = 1800,
	[OriginalName("StringTableId_AbyssChallengeNewHardFirstHalfBattleRetreatTip")]
	StringTableId_AbyssChallengeNewHardFirstHalfBattleRetreatTip = 1801,
	[OriginalName("StringTableId_WeaponRefineUpgradeLevelTip")]
	StringTableId_WeaponRefineUpgradeLevelTip = 1802,
	[OriginalName("StringTableId_AbyssChallengeNewHardTimeUnlockTip")]
	StringTableId_AbyssChallengeNewHardTimeUnlockTip = 1803,
	[OriginalName("StringTableId_SelectHeroNotOpen")]
	StringTableId_SelectHeroNotOpen = 1804,
	[OriginalName("StringTableId_HeHun")]
	StringTableId_HeHun = 1805,
	[OriginalName("StringTableId_Duanhun")]
	StringTableId_Duanhun = 1806,
	[OriginalName("StringTableId_PeakArenaPlusBeInvited")]
	StringTableId_PeakArenaPlusBeInvited = 1807,
	[OriginalName("StringTableId_GodDemonUnlock")]
	StringTableId_GodDemonUnlock = 1808,
	[OriginalName("StringTableId_GodDemonFull")]
	StringTableId_GodDemonFull = 1809,
	[OriginalName("StringTableId_GodDemonChange")]
	StringTableId_GodDemonChange = 1810,
	[OriginalName("StringTableId_GodDemonConflict")]
	StringTableId_GodDemonConflict = 1811,
	[OriginalName("StringTableId_DestinyAchievementSkip1")]
	StringTableId_DestinyAchievementSkip1 = 1812,
	[OriginalName("StringTableId_DestinyAchievementSkip2")]
	StringTableId_DestinyAchievementSkip2 = 1813,
	[OriginalName("StringTableId_CouponMsg")]
	StringTableId_CouponMsg = 1814,
	[OriginalName("StringTableId_CharacterFragmentLockTip")]
	StringTableId_CharacterFragmentLockTip = 1815,
	[OriginalName("StringTableId_GodDemonNotFull")]
	StringTableId_GodDemonNotFull = 1816,
	[OriginalName("StringTableId_GodDemonEquipTip1")]
	StringTableId_GodDemonEquipTip1 = 1817,
	[OriginalName("StringTableId_WishJewelrySelectTip")]
	StringTableId_WishJewelrySelectTip = 1818,
	[OriginalName("StringTableId_WishJewelryTrackLeftTimeTip")]
	StringTableId_WishJewelryTrackLeftTimeTip = 1819,
	[OriginalName("StringTableId_ManualUnlockBaoQTCardPoolTip")]
	StringTableId_ManualUnlockBaoQTCardPoolTip = 1820,
	[OriginalName("StringTableId_WeiPaiGodDemonTip")]
	StringTableId_WeiPaiGodDemonTip = 1821,
	[OriginalName("StringTableId_GodDemonBattleConflict")]
	StringTableId_GodDemonBattleConflict = 1822,
	[OriginalName("StringTableId_GodDemonBattleFull")]
	StringTableId_GodDemonBattleFull = 1823,
	[OriginalName("StringTableId_RemainTimeTip")]
	StringTableId_RemainTimeTip = 1824,
	[OriginalName("StringTableId_JianghuCollectLimitDescTip")]
	StringTableId_JianghuCollectLimitDescTip = 1825,
	[OriginalName("StringTableId_PeakArenaPVPPlusEndTimeTip")]
	StringTableId_PeakArenaPVPPlusEndTimeTip = 1826,
	[OriginalName("StringTableId_DuanHunConfirm5")]
	StringTableId_DuanHunConfirm5 = 1827,
	[OriginalName("StringTableId_NewBossChallengeTeamBuildTip1")]
	StringTableId_NewBossChallengeTeamBuildTip1 = 1828,
	[OriginalName("StringTableId_NewBossChallengeTeamBuildTip2")]
	StringTableId_NewBossChallengeTeamBuildTip2 = 1829,
	[OriginalName("StringTableId_WishJewelryBuyDrawItemTip")]
	StringTableId_WishJewelryBuyDrawItemTip = 1830,
	[OriginalName("StringTableId_WishJewelryBuyDrawItemLackCrystalTip")]
	StringTableId_WishJewelryBuyDrawItemLackCrystalTip = 1831,
	[OriginalName("StringTableId_WishJewelryBuyDrawItemFromGiftStoreTip")]
	StringTableId_WishJewelryBuyDrawItemFromGiftStoreTip = 1832,
	[OriginalName("StringTableId_WishJewelryBuyDrawItemTip2")]
	StringTableId_WishJewelryBuyDrawItemTip2 = 1833,
	[OriginalName("StringTableId_WishJewelryBuyDrawItemLackCrystalTip2")]
	StringTableId_WishJewelryBuyDrawItemLackCrystalTip2 = 1834,
	[OriginalName("StringTableId_WishJewelryBuyDrawItemFromGiftStoreTip2")]
	StringTableId_WishJewelryBuyDrawItemFromGiftStoreTip2 = 1835,
	[OriginalName("StringTableId_ShanHeZhiYiDong")]
	StringTableId_ShanHeZhiYiDong = 1836,
	[OriginalName("StringTableId_ShanHeZhiHuanDong")]
	StringTableId_ShanHeZhiHuanDong = 1837,
	[OriginalName("StringTableId_WishJewelryBuyDrawItemCantFindGiftTip")]
	StringTableId_WishJewelryBuyDrawItemCantFindGiftTip = 1838,
	[OriginalName("StringTableId_AchievementInfo0")]
	StringTableId_AchievementInfo0 = 1839,
	[OriginalName("StringTableId_AchievementInfo1")]
	StringTableId_AchievementInfo1 = 1840,
	[OriginalName("StringTableId_CatPickUpBuyDrawItemTip")]
	StringTableId_CatPickUpBuyDrawItemTip = 1841,
	[OriginalName("StringTableId_CatPickUpTimeLackTip")]
	StringTableId_CatPickUpTimeLackTip = 1842,
	[OriginalName("StringTableId_HomeXianLinTip")]
	StringTableId_HomeXianLinTip = 1843,
	[OriginalName("StringTableId_GDBattleTip0")]
	StringTableId_GDBattleTip0 = 1844,
	[OriginalName("StringTableId_NewBossChallengeTeamBuildTip3")]
	StringTableId_NewBossChallengeTeamBuildTip3 = 1845,
	[OriginalName("StringTableId_YongBingMaxTip")]
	StringTableId_YongBingMaxTip = 1846,
	[OriginalName("StringTableId_GDTSpCharacterResetTip")]
	StringTableId_GDTSpCharacterResetTip = 1847,
	[OriginalName("StringTableId_GDTSpCharacterBuyEnergyTip")]
	StringTableId_GDTSpCharacterBuyEnergyTip = 1848,
	[OriginalName("StringTableId_GDTSpCharacterStudySkillTip")]
	StringTableId_GDTSpCharacterStudySkillTip = 1849,
	[OriginalName("StringTableId_CastSkillFail")]
	StringTableId_CastSkillFail = 1850,
	[OriginalName("StringTableId_GDTFaBaoExtAdd")]
	StringTableId_GDTFaBaoExtAdd = 1851,
	[OriginalName("StringTableId_GDTSpCharacterNull")]
	StringTableId_GDTSpCharacterNull = 1852,
	[OriginalName("StringTableId_GDTSpTreasure1")]
	StringTableId_GDTSpTreasure1 = 1853,
	[OriginalName("StringTableId_GDTSpTreasure2")]
	StringTableId_GDTSpTreasure2 = 1854,
	[OriginalName("StringTableId_GDTSpTreasure3")]
	StringTableId_GDTSpTreasure3 = 1855,
	[OriginalName("StringTableId_GDTSpTreasure4")]
	StringTableId_GDTSpTreasure4 = 1856,
	[OriginalName("StringTableId_HuanHaiYuanJiDropTip")]
	StringTableId_HuanHaiYuanJiDropTip = 1857,
	[OriginalName("StringTableId_BagNearlyFullTip")]
	StringTableId_BagNearlyFullTip = 1858,
	[OriginalName("StringTableId_BagFullTitle")]
	StringTableId_BagFullTitle = 1859,
	[OriginalName("StringTableId_BagNearlyFullTitle")]
	StringTableId_BagNearlyFullTitle = 1860,
	[OriginalName("StringTableId_TeamName")]
	StringTableId_TeamName = 1861,
	[OriginalName("StringTableId_GDTFaBaoPointResetTitle")]
	StringTableId_GDTFaBaoPointResetTitle = 1862,
	[OriginalName("StringTableId_GDTFaBaoPointResetContent")]
	StringTableId_GDTFaBaoPointResetContent = 1863,
	[OriginalName("StringTableId_TopArenaExtraScoreContent")]
	StringTableId_TopArenaExtraScoreContent = 1864,
	[OriginalName("StringTableId_TopArenaProtectLevelMessageBoxContent")]
	StringTableId_TopArenaProtectLevelMessageBoxContent = 1865,
	[OriginalName("StringTableId_TopArenaExtraScoreMessageBoxContent")]
	StringTableId_TopArenaExtraScoreMessageBoxContent = 1866,
	[OriginalName("StringTableId_GDTSpTreasureBuffer")]
	StringTableId_GDTSpTreasureBuffer = 1867,
	[OriginalName("StringTableId_JiangHuLimitCollectLockTip")]
	StringTableId_JiangHuLimitCollectLockTip = 1868,
	[OriginalName("StringTableId_GDTBattleRecordResetTip")]
	StringTableId_GDTBattleRecordResetTip = 1869,
	[OriginalName("StringTableId_GDTSpTreasureAssist")]
	StringTableId_GDTSpTreasureAssist = 1870,
	[OriginalName("StringTableId_GDTSpTreasureSkill")]
	StringTableId_GDTSpTreasureSkill = 1871,
	[OriginalName("StringTableId_GDTLevelTimeLockTIp")]
	StringTableId_GDTLevelTimeLockTIp = 1872,
	[OriginalName("StringTableId_GDTLevelCompTip")]
	StringTableId_GDTLevelCompTip = 1873,
	[OriginalName("StringTableId_InvalidTip")]
	StringTableId_InvalidTip = 1874,
	[OriginalName("StringTableId_FoodBoxEnergy")]
	StringTableId_FoodBoxEnergy = 1875,
	[OriginalName("StringTableId_GDTBattleTeamTip")]
	StringTableId_GDTBattleTeamTip = 1876,
	[OriginalName("StringTableId_RelicBattleNoRecordTip")]
	StringTableId_RelicBattleNoRecordTip = 1877,
	[OriginalName("StringTableId_RelicBattleResetRecordTip")]
	StringTableId_RelicBattleResetRecordTip = 1878,
	[OriginalName("StringTableId_RelicBattleSeasonTip")]
	StringTableId_RelicBattleSeasonTip = 1879,
	[OriginalName("StringTableId_RelicBattleRankNameTip")]
	StringTableId_RelicBattleRankNameTip = 1880,
	[OriginalName("StringTableId_GDTPathPointCannotReachTip")]
	StringTableId_GDTPathPointCannotReachTip = 1881,
	[OriginalName("StringTableId_FengShenTrainCommandFullTip")]
	StringTableId_FengShenTrainCommandFullTip = 1882,
	[OriginalName("StringTableId_FoodBoxEnergyExchangeResultTip")]
	StringTableId_FoodBoxEnergyExchangeResultTip = 1883,
	[OriginalName("StringTableId_FoodBoxEnergyExchangeFailTip")]
	StringTableId_FoodBoxEnergyExchangeFailTip = 1884,
	[OriginalName("StringTableId_ContinuousSweepNoEnoughEnergy")]
	StringTableId_ContinuousSweepNoEnoughEnergy = 1885,
	[OriginalName("StringTableId_RelicBattleRankNoRecordTip")]
	StringTableId_RelicBattleRankNoRecordTip = 1886,
	[OriginalName("StringTableId_NextFoodBoxRefreshTime")]
	StringTableId_NextFoodBoxRefreshTime = 1887,
	[OriginalName("StringTableId_FoodBoxEnergyRefreshTip")]
	StringTableId_FoodBoxEnergyRefreshTip = 1888,
	[OriginalName("StringTableId_FoodBoxEnergyRefreshTip2")]
	StringTableId_FoodBoxEnergyRefreshTip2 = 1889,
	[OriginalName("StringTableId_RelicBattleFormationTip")]
	StringTableId_RelicBattleFormationTip = 1890,
	[OriginalName("StringTableId_GDTribulationBossChallengeRankPercentTip")]
	StringTableId_GDTribulationBossChallengeRankPercentTip = 1891,
	[OriginalName("StringTableId_SelectBoxSkinNotGetTip")]
	StringTableId_SelectBoxSkinNotGetTip = 1892,
	[OriginalName("StringTableId_RelicBattleCommonSkillName")]
	StringTableId_RelicBattleCommonSkillName = 1893,
	[OriginalName("StringTableId_GDTSpTreasure5")]
	StringTableId_GDTSpTreasure5 = 1894,
	[OriginalName("StringTableId_GDTSpCharacterResetTip2")]
	StringTableId_GDTSpCharacterResetTip2 = 1895,
	[OriginalName("StringTableId_MaxExtraActionChance")]
	StringTableId_MaxExtraActionChance = 1896,
	[OriginalName("StringTableId_CommonLevelUnlockTip")]
	StringTableId_CommonLevelUnlockTip = 1897,
	[OriginalName("StringTableId_GDFabaoAttrAddition")]
	StringTableId_GDFabaoAttrAddition = 1898,
	[OriginalName("StringTableId_GDFabaoNextUpgradeTime")]
	StringTableId_GDFabaoNextUpgradeTime = 1899,
	[OriginalName("StringTableId_GDFabaoSkillDamageExtraNotEnable")]
	StringTableId_GDFabaoSkillDamageExtraNotEnable = 1900,
	[OriginalName("StringTableId_GDFabaoResetNotChooseTip")]
	StringTableId_GDFabaoResetNotChooseTip = 1901,
	[OriginalName("StringTableId_GDTurnCont")]
	StringTableId_GDTurnCont = 1902,
	[OriginalName("StringTableId_GDTBattleIdx")]
	StringTableId_GDTBattleIdx = 1903,
	[OriginalName("StringTableId_GDRankEndTime")]
	StringTableId_GDRankEndTime = 1904,
	[OriginalName("StringTableId_BotGameFormationSaveTip")]
	StringTableId_BotGameFormationSaveTip = 1905,
	[OriginalName("StringTableId_BotGameFormationCharNotEnoughTip")]
	StringTableId_BotGameFormationCharNotEnoughTip = 1906,
	[OriginalName("StringTableId_GDFabaoLevelUpDesc")]
	StringTableId_GDFabaoLevelUpDesc = 1907,
	[OriginalName("StringTableId_HeroPieceNotEnough")]
	StringTableId_HeroPieceNotEnough = 1908,
	[OriginalName("StringTableId_HeroPieceExchangeTip")]
	StringTableId_HeroPieceExchangeTip = 1909,
	[OriginalName("StringTableId_FengShenChapterNum")]
	StringTableId_FengShenChapterNum = 1910,
	[OriginalName("StringTableId_RankUnitTip")]
	StringTableId_RankUnitTip = 1911,
	[OriginalName("StringTableId_BotGameFormationJoinTip")]
	StringTableId_BotGameFormationJoinTip = 1912,
	[OriginalName("StringTableId_BotGameEditFormationConfimTip")]
	StringTableId_BotGameEditFormationConfimTip = 1913,
	[OriginalName("StringTableId_HavenotBetBefore")]
	StringTableId_HavenotBetBefore = 1914,
	[OriginalName("StringTableId_BotGameNotJoinMatchTip")]
	StringTableId_BotGameNotJoinMatchTip = 1915,
	[OriginalName("StringTableId_BotGameNotPassChallenge")]
	StringTableId_BotGameNotPassChallenge = 1916,
	[OriginalName("StringTableId_SoulMergeLockTip")]
	StringTableId_SoulMergeLockTip = 1917,
	[OriginalName("StringTableId_BotGameNotRankingListInfo")]
	StringTableId_BotGameNotRankingListInfo = 1918,
	[OriginalName("StringTableId_BotGameStageEndTip")]
	StringTableId_BotGameStageEndTip = 1919,
	[OriginalName("StringTableId_BotGameJoinMatchConditionTip")]
	StringTableId_BotGameJoinMatchConditionTip = 1920,
	[OriginalName("StringTableId_HeroPieceExchangeStarTip")]
	StringTableId_HeroPieceExchangeStarTip = 1921,
	[OriginalName("StringTableId_BotGameNotJoinAndNotBetTip")]
	StringTableId_BotGameNotJoinAndNotBetTip = 1922,
	[OriginalName("StringTableId_BotGameCompleteName1")]
	StringTableId_BotGameCompleteName1 = 1923,
	[OriginalName("StringTableId_BotGameCompleteName2")]
	StringTableId_BotGameCompleteName2 = 1924,
	[OriginalName("StringTableId_BotGameCompleteName3")]
	StringTableId_BotGameCompleteName3 = 1925,
	[OriginalName("StringTableId_BotGameCompleteName4")]
	StringTableId_BotGameCompleteName4 = 1926,
	[OriginalName("StringTableId_BotaGameExpectedRewardTitle")]
	StringTableId_BotaGameExpectedRewardTitle = 1927,
	[OriginalName("StringTableId_BotaGameGotRewardTitle")]
	StringTableId_BotaGameGotRewardTitle = 1928,
	[OriginalName("StringTableId_BotGameDamageRewardTip1")]
	StringTableId_BotGameDamageRewardTip1 = 1929,
	[OriginalName("StringTableId_BotGameDamageRewardTip2")]
	StringTableId_BotGameDamageRewardTip2 = 1930,
	[OriginalName("StringTableId_VoteTimeTip")]
	StringTableId_VoteTimeTip = 1931,
	[OriginalName("StringTableId_VoteCheckTimeTip")]
	StringTableId_VoteCheckTimeTip = 1932,
	[OriginalName("StringTableId_LevelReachTip")]
	StringTableId_LevelReachTip = 1933,
	[OriginalName("StringTableId_VoteTimeTip1")]
	StringTableId_VoteTimeTip1 = 1934,
	[OriginalName("StringTableId_VoteTimeTip2")]
	StringTableId_VoteTimeTip2 = 1935,
	[OriginalName("StringTableId_VoteTimeTip3")]
	StringTableId_VoteTimeTip3 = 1936,
	[OriginalName("StringTableId_BotGameRecordLockTip")]
	StringTableId_BotGameRecordLockTip = 1937,
	[OriginalName("StringTableId_RedPointSettingTip1")]
	StringTableId_RedPointSettingTip1 = 1938,
	[OriginalName("StringTableId_RedPointSettingTip2")]
	StringTableId_RedPointSettingTip2 = 1939,
	[OriginalName("StringTableId_JiuRuProActorSignLimitTip")]
	StringTableId_JiuRuProActorSignLimitTip = 1940,
	[OriginalName("StringTableId_JiuRuProAffixCountUnlockTip")]
	StringTableId_JiuRuProAffixCountUnlockTip = 1941,
	[OriginalName("StringTableId_JiuRuProAffixLevel1")]
	StringTableId_JiuRuProAffixLevel1 = 1942,
	[OriginalName("StringTableId_JiuRuProAffixLevel2")]
	StringTableId_JiuRuProAffixLevel2 = 1943,
	[OriginalName("StringTableId_QingSheCardPoolUnlockTip")]
	StringTableId_QingSheCardPoolUnlockTip = 1944,
	[OriginalName("StringTableId_RankRangeFromTo")]
	StringTableId_RankRangeFromTo = 1945,
	[OriginalName("StringTableId_BotGameDemoLevelTip")]
	StringTableId_BotGameDemoLevelTip = 1946,
	[OriginalName("StringTableId_JiuRuProBattleAffixSelectTip")]
	StringTableId_JiuRuProBattleAffixSelectTip = 1947,
	[OriginalName("StringTableId_BotGameStoreNotOpenTip")]
	StringTableId_BotGameStoreNotOpenTip = 1948,
	[OriginalName("StringTableId_PeakArenaSeasonDataTitle")]
	StringTableId_PeakArenaSeasonDataTitle = 1949,
	[OriginalName("StringTableId_PeakArenaCurrentSeason")]
	StringTableId_PeakArenaCurrentSeason = 1950,
	[OriginalName("StringTableId_PeakArenaHistorySeason")]
	StringTableId_PeakArenaHistorySeason = 1951,
	[OriginalName("StringTableId_CelebrifyStoryRemainingPoint")]
	StringTableId_CelebrifyStoryRemainingPoint = 1952,
	[OriginalName("StringTableId_PeakArenaStatistic_BattleTotal")]
	StringTableId_PeakArenaStatistic_BattleTotal = 1953,
	[OriginalName("StringTableId_PeakArenaStatistic_WinTotal")]
	StringTableId_PeakArenaStatistic_WinTotal = 1954,
	[OriginalName("StringTableId_PeakArenaStatistic_AttackDamageMax")]
	StringTableId_PeakArenaStatistic_AttackDamageMax = 1955,
	[OriginalName("StringTableId_PeakArenaStatistic_DefendDamageMax")]
	StringTableId_PeakArenaStatistic_DefendDamageMax = 1956,
	[OriginalName("StringTableId_PeakArenaStatistic_HpMax")]
	StringTableId_PeakArenaStatistic_HpMax = 1957,
	[OriginalName("StringTableId_PeakArenaStatistic_KillMax")]
	StringTableId_PeakArenaStatistic_KillMax = 1958,
	[OriginalName("StringTableId_PeakArenaStatistic_KillTotal")]
	StringTableId_PeakArenaStatistic_KillTotal = 1959,
	[OriginalName("StringTableId_PeakArenaStatistic_DefendMax")]
	StringTableId_PeakArenaStatistic_DefendMax = 1960,
	[OriginalName("StringTableId_PeakArenaStatistic_DefendTotal")]
	StringTableId_PeakArenaStatistic_DefendTotal = 1961,
	[OriginalName("StringTableId_PeakArenaStatistic_HealMax")]
	StringTableId_PeakArenaStatistic_HealMax = 1962,
	[OriginalName("StringTableId_PeakArenaStatistic_HealTotal")]
	StringTableId_PeakArenaStatistic_HealTotal = 1963,
	[OriginalName("StringTableId_PeakArenaStatistic_BattleRate")]
	StringTableId_PeakArenaStatistic_BattleRate = 1964,
	[OriginalName("StringTableId_PeakArenaStatistic_WinRate")]
	StringTableId_PeakArenaStatistic_WinRate = 1965,
	[OriginalName("StringTableId_CelebrifyStoryOriginTip")]
	StringTableId_CelebrifyStoryOriginTip = 1966,
	[OriginalName("StringTableId_CelebrifyStoryUnLockNewOrigin")]
	StringTableId_CelebrifyStoryUnLockNewOrigin = 1967,
	[OriginalName("StringTableId_CelebrifyStoryEventAgeDesc")]
	StringTableId_CelebrifyStoryEventAgeDesc = 1968,
	[OriginalName("StringTableId_CelebrifyStoryQuitGameTip")]
	StringTableId_CelebrifyStoryQuitGameTip = 1969,
	[OriginalName("StringTableId_BotGameReBattleTip1")]
	StringTableId_BotGameReBattleTip1 = 1970,
	[OriginalName("StringTableId_BotGameReBattleTip2")]
	StringTableId_BotGameReBattleTip2 = 1971,
	[OriginalName("StringTableId_CelebrifyStoryConflictIdTip")]
	StringTableId_CelebrifyStoryConflictIdTip = 1972,
	[OriginalName("StringTableId_CelebrifyStoryOriginCount")]
	StringTableId_CelebrifyStoryOriginCount = 1973,
	[OriginalName("StringTableId_CelebrifyStoryEndTip")]
	StringTableId_CelebrifyStoryEndTip = 1974,
	[OriginalName("StringTableId_SeasonDataAchieveTagSaveTip")]
	StringTableId_SeasonDataAchieveTagSaveTip = 1975,
	[OriginalName("StringTableId_BotGameSeason")]
	StringTableId_BotGameSeason = 1976,
	[OriginalName("StringTableId_peakPlusChallengeBlockTip")]
	StringTableId_peakPlusChallengeBlockTip = 1977,
	[OriginalName("StringTableId_CelebrifyStoryPorpGreenTip")]
	StringTableId_CelebrifyStoryPorpGreenTip = 1978,
	[OriginalName("StringTableId_CelebrifyStoryPorpRedTip")]
	StringTableId_CelebrifyStoryPorpRedTip = 1979,
	[OriginalName("StringTableId_CelebrifyStoryRemoveOriginTip")]
	StringTableId_CelebrifyStoryRemoveOriginTip = 1980,
	[OriginalName("StringTableId_PVPLobbyRoomQuit")]
	StringTableId_PVPLobbyRoomQuit = 1981,
	[OriginalName("StringTableId_PVPLobbyRoomTip1")]
	StringTableId_PVPLobbyRoomTip1 = 1982,
	[OriginalName("StringTableId_PVPLobbyRoomTip2")]
	StringTableId_PVPLobbyRoomTip2 = 1983,
	[OriginalName("StringTableId_PVPLobbyRoomTip3")]
	StringTableId_PVPLobbyRoomTip3 = 1984,
	[OriginalName("StringTableId_PVPLobbyRoomTip4")]
	StringTableId_PVPLobbyRoomTip4 = 1985,
	[OriginalName("StringTableId_PVPLobbyRoomTip5")]
	StringTableId_PVPLobbyRoomTip5 = 1986,
	[OriginalName("StringTableId_PVPLobbyRoomTip6")]
	StringTableId_PVPLobbyRoomTip6 = 1987,
	[OriginalName("StringTableId_PVPLobbyRoomTip7")]
	StringTableId_PVPLobbyRoomTip7 = 1988,
	[OriginalName("StringTableId_PVPLobbyRoomTip8")]
	StringTableId_PVPLobbyRoomTip8 = 1989,
	[OriginalName("StringTableId_PVPLobbyRoomTip9")]
	StringTableId_PVPLobbyRoomTip9 = 1990,
	[OriginalName("StringTableId_PVPLobbyRoomTip10")]
	StringTableId_PVPLobbyRoomTip10 = 1991,
	[OriginalName("StringTableId_PVPLobbyRoomTip11")]
	StringTableId_PVPLobbyRoomTip11 = 1992,
	[OriginalName("StringTableId_PVPLobbyRoomTip12")]
	StringTableId_PVPLobbyRoomTip12 = 1993,
	[OriginalName("StringTableId_PVPLobbyModeSetting")]
	StringTableId_PVPLobbyModeSetting = 1994,
	[OriginalName("StringTableId_PVPLobbyBPSetting")]
	StringTableId_PVPLobbyBPSetting = 1995,
	[OriginalName("StringTableId_PVPLobbyRoundSecondSetting")]
	StringTableId_PVPLobbyRoundSecondSetting = 1996,
	[OriginalName("StringTableId_PVPLobbyRoomNameSetting")]
	StringTableId_PVPLobbyRoomNameSetting = 1997,
	[OriginalName("StringTableId_PVPLobbyLobbyRefreshTip")]
	StringTableId_PVPLobbyLobbyRefreshTip = 1998,
	[OriginalName("StringTableId_PVPLobbyRoomNotExist")]
	StringTableId_PVPLobbyRoomNotExist = 1999,
	[OriginalName("StringTableId_DustOfTimeShopFullStarTip")]
	StringTableId_DustOfTimeShopFullStarTip = 2000,
	[OriginalName("StringTableId_DustOfTimeShopFullStarOverflowTip")]
	StringTableId_DustOfTimeShopFullStarOverflowTip = 2001,
	[OriginalName("StringTableId_DustOfTimeShopFullStarOverflowTip2")]
	StringTableId_DustOfTimeShopFullStarOverflowTip2 = 2002,
	[OriginalName("StringTableId_PeakArenaModeName")]
	StringTableId_PeakArenaModeName = 2003,
	[OriginalName("StringTableId_PVPLobbySettingModifyTip")]
	StringTableId_PVPLobbySettingModifyTip = 2004,
	[OriginalName("StringTableId_PVPLobbyRoomNameEmpty")]
	StringTableId_PVPLobbyRoomNameEmpty = 2005,
	[OriginalName("StringTableId_PVPLobbyRoomTip13")]
	StringTableId_PVPLobbyRoomTip13 = 2006,
	[OriginalName("StringTableId_PVPLobbyJoinPrivateRoomTip")]
	StringTableId_PVPLobbyJoinPrivateRoomTip = 2007,
	[OriginalName("StringTableId_CelebrifyStoryPropNameTiZhi")]
	StringTableId_CelebrifyStoryPropNameTiZhi = 2008,
	[OriginalName("StringTableId_CelebrifyStoryPropNameGenGu")]
	StringTableId_CelebrifyStoryPropNameGenGu = 2009,
	[OriginalName("StringTableId_CelebrifyStoryPropNameHuiShi")]
	StringTableId_CelebrifyStoryPropNameHuiShi = 2010,
	[OriginalName("StringTableId_CelebrifyStoryPropNameQiYun")]
	StringTableId_CelebrifyStoryPropNameQiYun = 2011,
	[OriginalName("StringTableId_CelebrifyStoryPropNameMeiLi")]
	StringTableId_CelebrifyStoryPropNameMeiLi = 2012,
	[OriginalName("StringTableId_PVPLobbyNoRank")]
	StringTableId_PVPLobbyNoRank = 2013,
	[OriginalName("StringTableId_PVPLobbyPwdError")]
	StringTableId_PVPLobbyPwdError = 2014,
	[OriginalName("StringTableId_PVPLobbyRoomTip14")]
	StringTableId_PVPLobbyRoomTip14 = 2015,
	[OriginalName("StringTableId_BotGameAssistNumLimitTip")]
	StringTableId_BotGameAssistNumLimitTip = 2016,
	[OriginalName("StringTableId_ActivityEndTip")]
	StringTableId_ActivityEndTip = 2017,
	[OriginalName("StringTableId_CTriditionalStyleMixRankTip")]
	StringTableId_CTriditionalStyleMixRankTip = 2018,
	[OriginalName("StringTableId_CTriditionalStyleRankFormat")]
	StringTableId_CTriditionalStyleRankFormat = 2019,
	[OriginalName("StringTableId_ReinforceTips0")]
	StringTableId_ReinforceTips0 = 2020,
	[OriginalName("StringTableId_ReinforceTips1")]
	StringTableId_ReinforceTips1 = 2021,
	[OriginalName("StringTableId_ReinforceTips2")]
	StringTableId_ReinforceTips2 = 2022,
	[OriginalName("StringTableId_ReinforceTips3")]
	StringTableId_ReinforceTips3 = 2023,
	[OriginalName("StringTableId_ReinforceTips4")]
	StringTableId_ReinforceTips4 = 2024,
	[OriginalName("StringTableId_ReinforceTips5")]
	StringTableId_ReinforceTips5 = 2025,
	[OriginalName("StringTableId_ReinforceTips6")]
	StringTableId_ReinforceTips6 = 2026,
	[OriginalName("StringTableId_ReinforceTips7")]
	StringTableId_ReinforceTips7 = 2027,
	[OriginalName("StringTableId_SpecialTreasureTip")]
	StringTableId_SpecialTreasureTip = 2028,
	[OriginalName("StringTableId_HeroStrengtheningTip")]
	StringTableId_HeroStrengtheningTip = 2029,
	[OriginalName("StringTableId_CTriditionalStyleCharBufUnlockTip")]
	StringTableId_CTriditionalStyleCharBufUnlockTip = 2030,
	[OriginalName("StringTableId_ReinforceTips8")]
	StringTableId_ReinforceTips8 = 2031,
	[OriginalName("StringTableId_ReinforceTips9")]
	StringTableId_ReinforceTips9 = 2032,
	[OriginalName("StringTableId_ReinforceTips10")]
	StringTableId_ReinforceTips10 = 2033,
	[OriginalName("StringTableId_ReinforceTips11")]
	StringTableId_ReinforceTips11 = 2034,
	[OriginalName("StringTableId_ReinforceTips12")]
	StringTableId_ReinforceTips12 = 2035,
	[OriginalName("StringTableId_ReinforceTips13")]
	StringTableId_ReinforceTips13 = 2036,
	[OriginalName("StringTableId_ReinforceTips14")]
	StringTableId_ReinforceTips14 = 2037,
	[OriginalName("StringTableId_ReinforceTips15")]
	StringTableId_ReinforceTips15 = 2038,
	[OriginalName("StringTableId_ReinforceTips16")]
	StringTableId_ReinforceTips16 = 2039,
	[OriginalName("StringTableId_ReinforceTips17")]
	StringTableId_ReinforceTips17 = 2040,
	[OriginalName("StringTableId_ReinforceTips18")]
	StringTableId_ReinforceTips18 = 2041,
	[OriginalName("StringTableId_CardPoolUnlock")]
	StringTableId_CardPoolUnlock = 2042,
	[OriginalName("StringTableId_CardPoolEnter")]
	StringTableId_CardPoolEnter = 2043,
	[OriginalName("StringTableId_DunHuangCardPoolUnlockTip")]
	StringTableId_DunHuangCardPoolUnlockTip = 2044,
	[OriginalName("StringTableId_GamePlotRewardStatisticNotReady")]
	StringTableId_GamePlotRewardStatisticNotReady = 2045,
	[OriginalName("StringTableId_GamePlotRewardCondTip")]
	StringTableId_GamePlotRewardCondTip = 2046,
	[OriginalName("StringTableId_WishSignNotInclude")]
	StringTableId_WishSignNotInclude = 2047,
	[OriginalName("StringTableId_BLZCGain1")]
	StringTableId_BLZCGain1 = 2048,
	[OriginalName("StringTableId_BLZCGain2")]
	StringTableId_BLZCGain2 = 2049,
	[OriginalName("StringTableId_GamePlotPlayerLevelLimit")]
	StringTableId_GamePlotPlayerLevelLimit = 2050,
	[OriginalName("StringTableId_GamePlotChapterUnlockTip")]
	StringTableId_GamePlotChapterUnlockTip = 2051,
	[OriginalName("StringTableId_BotGameAssistLogInfo")]
	StringTableId_BotGameAssistLogInfo = 2052,
	[OriginalName("StringTableId_SelfSkinBoxAlreadyGetTip")]
	StringTableId_SelfSkinBoxAlreadyGetTip = 2053,
	[OriginalName("StringTableId_AlreadyGetTip")]
	StringTableId_AlreadyGetTip = 2054,
	[OriginalName("StringTableId_ReinforceHasUsed")]
	StringTableId_ReinforceHasUsed = 2055,
	[OriginalName("StringTableId_OldWorldClassicFortuitousTip")]
	StringTableId_OldWorldClassicFortuitousTip = 2056,
	[OriginalName("StringTableId_OldWorldClassicMountainTip")]
	StringTableId_OldWorldClassicMountainTip = 2057,
	[OriginalName("StringTableId_CharFastUpgradeTipInner")]
	StringTableId_CharFastUpgradeTipInner = 2058,
	[OriginalName("StringTableId_CharFastUpgradeTipFull")]
	StringTableId_CharFastUpgradeTipFull = 2059,
	[OriginalName("StringTableId_ShrineFullInfo0")]
	StringTableId_ShrineFullInfo0 = 2060,
	[OriginalName("StringTableId_ShrineFullInfo1")]
	StringTableId_ShrineFullInfo1 = 2061,
	[OriginalName("StringTableId_SimulationGameTheDay")]
	StringTableId_SimulationGameTheDay = 2062,
	[OriginalName("StringTableId_SimulationGamePerDay")]
	StringTableId_SimulationGamePerDay = 2063,
	[OriginalName("StringTableId_SimulationGameOccupy")]
	StringTableId_SimulationGameOccupy = 2064,
	[OriginalName("StringTableId_SimulationGameMaxLevel")]
	StringTableId_SimulationGameMaxLevel = 2065,
	[OriginalName("StringTableId_DiscountInfo")]
	StringTableId_DiscountInfo = 2066,
	[OriginalName("StringTableId_SelectCardWishSelectForCustomActivePool1")]
	StringTableId_SelectCardWishSelectForCustomActivePool1 = 2067,
	[OriginalName("StringTableId_SelectCardWishSelectForCustomActivePool2")]
	StringTableId_SelectCardWishSelectForCustomActivePool2 = 2068,
	[OriginalName("StringTableId_XiyouCardPoolUnlockTip")]
	StringTableId_XiyouCardPoolUnlockTip = 2069,
	[OriginalName("StringTableId_OB69SoulDuanHunNoPropSlim")]
	StringTableId_OB69SoulDuanHunNoPropSlim = 2070,
	[OriginalName("StringTableId_OB69SoulDuanHunErrorProp")]
	StringTableId_OB69SoulDuanHunErrorProp = 2071,
	[OriginalName("StringTableId_OB69SoulDuanHunPropNum")]
	StringTableId_OB69SoulDuanHunPropNum = 2072,
	[OriginalName("StringTableId_OB69SoulDuanHunErrorPropFull")]
	StringTableId_OB69SoulDuanHunErrorPropFull = 2073,
	[OriginalName("StringTableId_OB69SoulDuanHunNoProp")]
	StringTableId_OB69SoulDuanHunNoProp = 2074,
	[OriginalName("StringTableId_SkillEffectEquipped")]
	StringTableId_SkillEffectEquipped = 2077,
	[OriginalName("StringTableId_SkillEffectUnequipped")]
	StringTableId_SkillEffectUnequipped = 2078,
	[OriginalName("StringTableId_CampMusicUnlock")]
	StringTableId_CampMusicUnlock = 2079,
	[OriginalName("StringTableId_CampMusicSetSuccess")]
	StringTableId_CampMusicSetSuccess = 2080,
	[OriginalName("StringTableId_CampMusicURLBoxMusic")]
	StringTableId_CampMusicURLBoxMusic = 2081,
	[OriginalName("StringTableId_CampMusicHomeBGM")]
	StringTableId_CampMusicHomeBGM = 2082,
	[OriginalName("StringTableId_JeweryFiltrateFailTip")]
	StringTableId_JeweryFiltrateFailTip = 2083,
	[OriginalName("StringTableId_PeakArenaOldWorldTip0")]
	StringTableId_PeakArenaOldWorldTip0 = 2084,
	[OriginalName("StringTableId_PeakArenaOldWorldTip1")]
	StringTableId_PeakArenaOldWorldTip1 = 2085,
	[OriginalName("StringTableId_BotGameOldeWorldTip0")]
	StringTableId_BotGameOldeWorldTip0 = 2086,
	[OriginalName("StringTableId_CurrentStageOver")]
	StringTableId_CurrentStageOver = 2087,
	[OriginalName("StringTableId_BotGameOldeWorldTip1")]
	StringTableId_BotGameOldeWorldTip1 = 2088,
	[OriginalName("StringTableId_PeakArenaPlusTitle")]
	StringTableId_PeakArenaPlusTitle = 2089,
	[OriginalName("StringTableId_PeakArenaOldWorldTitle")]
	StringTableId_PeakArenaOldWorldTitle = 2090,
	[OriginalName("StringTableId_PeakArenaOldWorldTitle1")]
	StringTableId_PeakArenaOldWorldTitle1 = 2091,
	[OriginalName("StringTableId_WuDaoCupTip0")]
	StringTableId_WuDaoCupTip0 = 2092,
	[OriginalName("StringTableId_QuickUseScrollNoTip")]
	StringTableId_QuickUseScrollNoTip = 2093,
	[OriginalName("StringTableId_QuickUseScrollUseTip")]
	StringTableId_QuickUseScrollUseTip = 2094,
	[OriginalName("StringTableId_WuDaoCupTip1")]
	StringTableId_WuDaoCupTip1 = 2095,
	[OriginalName("StringTableId_WuDaoCupTip2")]
	StringTableId_WuDaoCupTip2 = 2096,
	[OriginalName("StringTableId_WuDaoCupTip3")]
	StringTableId_WuDaoCupTip3 = 2097,
	[OriginalName("StringTableId_WuDaoCupTip4")]
	StringTableId_WuDaoCupTip4 = 2098,
	[OriginalName("StringTableId_WuDaoCupTip5")]
	StringTableId_WuDaoCupTip5 = 2099,
	[OriginalName("StringTableId_LottryWarnTip")]
	StringTableId_LottryWarnTip = 2100,
	[OriginalName("StringTableId_SixXuanXuTip0")]
	StringTableId_SixXuanXuTip0 = 2101,
	[OriginalName("StringTableId_SettingNoticeTitle0")]
	StringTableId_SettingNoticeTitle0 = 2102,
	[OriginalName("StringTableId_SettingNoticeTitle1")]
	StringTableId_SettingNoticeTitle1 = 2103,
	[OriginalName("StringTableId_FengShenCardPoolUnlockTip")]
	StringTableId_FengShenCardPoolUnlockTip = 2104,
	[OriginalName("StringTableId_TaiWuXiShuaiSellRareCricketConfirm")]
	StringTableId_TaiWuXiShuaiSellRareCricketConfirm = 2105,
	[OriginalName("StringTableId_TaiWuXiShuaiBatchSellConfirm")]
	StringTableId_TaiWuXiShuaiBatchSellConfirm = 2106,
	[OriginalName("StringTableId_TaiWuXiShuaiIdentifyMaxGradeTip")]
	StringTableId_TaiWuXiShuaiIdentifyMaxGradeTip = 2107,
	[OriginalName("StringTableId_TaiWuXiShuaiIdentifiedTip")]
	StringTableId_TaiWuXiShuaiIdentifiedTip = 2108,
	[OriginalName("StringTableId_TaiWuXiShuaiIdentifySuccessTip")]
	StringTableId_TaiWuXiShuaiIdentifySuccessTip = 2109,
	[OriginalName("StringTableId_TaiWuXiShuaiIdentifyFailTip")]
	StringTableId_TaiWuXiShuaiIdentifyFailTip = 2110,
	[OriginalName("StringTableId_TaiWuXiShuaiCricketSellSuccessTip")]
	StringTableId_TaiWuXiShuaiCricketSellSuccessTip = 2111,
	[OriginalName("StringTableId_TaiWuXiShuaiIdentifyConfirmTip")]
	StringTableId_TaiWuXiShuaiIdentifyConfirmTip = 2112,
	[OriginalName("StringTableId_TaiWuXiShuaiSwitchMap")]
	StringTableId_TaiWuXiShuaiSwitchMap = 2113,
	[OriginalName("StringTableId_TaiWuXiShuaiSelectSellCricketEmptyTip")]
	StringTableId_TaiWuXiShuaiSelectSellCricketEmptyTip = 2114,
	[OriginalName("StringTableId_TaiWuXiShuaiSingleSellConfirmTip")]
	StringTableId_TaiWuXiShuaiSingleSellConfirmTip = 2115,
	[OriginalName("StringTableId_TaiWuXiShuaiBatchSellRareCricketConfirm")]
	StringTableId_TaiWuXiShuaiBatchSellRareCricketConfirm = 2116,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg0")]
	StringTableId_TaiWuXiShuaiMsg0 = 2117,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg1")]
	StringTableId_TaiWuXiShuaiMsg1 = 2118,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg2")]
	StringTableId_TaiWuXiShuaiMsg2 = 2119,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg3")]
	StringTableId_TaiWuXiShuaiMsg3 = 2120,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg4")]
	StringTableId_TaiWuXiShuaiMsg4 = 2121,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg5")]
	StringTableId_TaiWuXiShuaiMsg5 = 2122,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg6")]
	StringTableId_TaiWuXiShuaiMsg6 = 2123,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg7")]
	StringTableId_TaiWuXiShuaiMsg7 = 2124,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg8")]
	StringTableId_TaiWuXiShuaiMsg8 = 2125,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg9")]
	StringTableId_TaiWuXiShuaiMsg9 = 2126,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg10")]
	StringTableId_TaiWuXiShuaiMsg10 = 2127,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg11")]
	StringTableId_TaiWuXiShuaiMsg11 = 2128,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg12")]
	StringTableId_TaiWuXiShuaiMsg12 = 2129,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg13")]
	StringTableId_TaiWuXiShuaiMsg13 = 2130,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg14")]
	StringTableId_TaiWuXiShuaiMsg14 = 2131,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg15")]
	StringTableId_TaiWuXiShuaiMsg15 = 2132,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg16")]
	StringTableId_TaiWuXiShuaiMsg16 = 2133,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg17")]
	StringTableId_TaiWuXiShuaiMsg17 = 2134,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg18")]
	StringTableId_TaiWuXiShuaiMsg18 = 2135,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg19")]
	StringTableId_TaiWuXiShuaiMsg19 = 2136,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg20")]
	StringTableId_TaiWuXiShuaiMsg20 = 2137,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg21")]
	StringTableId_TaiWuXiShuaiMsg21 = 2138,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg22")]
	StringTableId_TaiWuXiShuaiMsg22 = 2139,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg23")]
	StringTableId_TaiWuXiShuaiMsg23 = 2140,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg24")]
	StringTableId_TaiWuXiShuaiMsg24 = 2141,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg25")]
	StringTableId_TaiWuXiShuaiMsg25 = 2142,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg26")]
	StringTableId_TaiWuXiShuaiMsg26 = 2143,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg27")]
	StringTableId_TaiWuXiShuaiMsg27 = 2144,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg28")]
	StringTableId_TaiWuXiShuaiMsg28 = 2145,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg29")]
	StringTableId_TaiWuXiShuaiMsg29 = 2146,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg30")]
	StringTableId_TaiWuXiShuaiMsg30 = 2147,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg31")]
	StringTableId_TaiWuXiShuaiMsg31 = 2148,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg32")]
	StringTableId_TaiWuXiShuaiMsg32 = 2149,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg33")]
	StringTableId_TaiWuXiShuaiMsg33 = 2150,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg34")]
	StringTableId_TaiWuXiShuaiMsg34 = 2151,
	[OriginalName("StringTableId_BotGameStatistic_DamageThird")]
	StringTableId_BotGameStatistic_DamageThird = 2152,
	[OriginalName("StringTableId_BotGameStatistic_UnFormat")]
	StringTableId_BotGameStatistic_UnFormat = 2153,
	[OriginalName("StringTableId_BotGameStatistic_DamageSec")]
	StringTableId_BotGameStatistic_DamageSec = 2154,
	[OriginalName("StringTableId_PlayerInfoHeadSuitSelectPartTip")]
	StringTableId_PlayerInfoHeadSuitSelectPartTip = 2155,
	[OriginalName("StringTableId_PlayerInfoHeadSuitNotOwnedTip")]
	StringTableId_PlayerInfoHeadSuitNotOwnedTip = 2156,
	[OriginalName("StringTableId_TaiWuXiShuaiBattleSaveExitConfirmTip")]
	StringTableId_TaiWuXiShuaiBattleSaveExitConfirmTip = 2157,
	[OriginalName("StringTableId_TaiWuXiShuaiMsg35")]
	StringTableId_TaiWuXiShuaiMsg35 = 2158,
	[OriginalName("StringTableId_CrystalReforgeSuccessTip")]
	StringTableId_CrystalReforgeSuccessTip = 2159,
	[OriginalName("StringTableId_TianYaoYiGeSpatialParadoxTip")]
	StringTableId_TianYaoYiGeSpatialParadoxTip = 2160,
	[OriginalName("StringTableId_TianYaoYiGeCompanionNextExp")]
	StringTableId_TianYaoYiGeCompanionNextExp = 2161,
	[OriginalName("StringTableId_TianYaoYiGeJourneyGiveUpConfirm")]
	StringTableId_TianYaoYiGeJourneyGiveUpConfirm = 2162,
	[OriginalName("StringTableId_TianYaoYiGeNewJourney")]
	StringTableId_TianYaoYiGeNewJourney = 2163,
	[OriginalName("StringTableId_TianYaoYiGeContinueJourney")]
	StringTableId_TianYaoYiGeContinueJourney = 2164,
	[OriginalName("StringTableId_TianYaoYiGeRecruitGiveUpConfirm")]
	StringTableId_TianYaoYiGeRecruitGiveUpConfirm = 2165,
	[OriginalName("StringTableId_TianYaoYiGeShopExitConfirm")]
	StringTableId_TianYaoYiGeShopExitConfirm = 2166,
	[OriginalName("StringTableId_TianYaoYiGeLearnSkillConfirm")]
	StringTableId_TianYaoYiGeLearnSkillConfirm = 2167,
	[OriginalName("StringTableId_TianYaoYiGeLearnAffixConfirm")]
	StringTableId_TianYaoYiGeLearnAffixConfirm = 2168,
	[OriginalName("StringTableId_TianYaoYiGeReplaceSkillEffectConfirm")]
	StringTableId_TianYaoYiGeReplaceSkillEffectConfirm = 2169,
	[OriginalName("StringTableId_TianYaoYiGeUnlockAtStar")]
	StringTableId_TianYaoYiGeUnlockAtStar = 2170,
	[OriginalName("StringTableId_TianYaoYiGeResetForgeConfirm")]
	StringTableId_TianYaoYiGeResetForgeConfirm = 2171,
	[OriginalName("StringTableId_TianYaoYiGeMapExitConfirm")]
	StringTableId_TianYaoYiGeMapExitConfirm = 2172,
	[OriginalName("StringTableId_TianYaoYiGeBattleCancel")]
	StringTableId_TianYaoYiGeBattleCancel = 2173,
	[OriginalName("StringTableId_TianYaoYiGeRemainTime")]
	StringTableId_TianYaoYiGeRemainTime = 2174,
	[OriginalName("StringTableId_TianYaoYiGeAffixProperty")]
	StringTableId_TianYaoYiGeAffixProperty = 2175,
	[OriginalName("StringTableId_TianYaoYiGeAffixMechanism")]
	StringTableId_TianYaoYiGeAffixMechanism = 2176,
	[OriginalName("StringTableId_TianYaoYiGeAffixBeforeBattle")]
	StringTableId_TianYaoYiGeAffixBeforeBattle = 2177,
	[OriginalName("StringTableId_TianYaoYiGeAffixAfterBattle")]
	StringTableId_TianYaoYiGeAffixAfterBattle = 2178,
	[OriginalName("StringTableId_TianYaoYiGeAffixPassive")]
	StringTableId_TianYaoYiGeAffixPassive = 2179,
	[OriginalName("StringTableId_TianYaoYiGeInheritanceEmptyTip")]
	StringTableId_TianYaoYiGeInheritanceEmptyTip = 2180,
	[OriginalName("StringTableId_TianYaoYiGeEnterUrgentConfirm")]
	StringTableId_TianYaoYiGeEnterUrgentConfirm = 2181,
	[OriginalName("StringTableId_TianYaoYiGeDifficultyTip")]
	StringTableId_TianYaoYiGeDifficultyTip = 2182,
	[OriginalName("StringTableId_MajorBattleFieldPrepareCommanderCount")]
	StringTableId_MajorBattleFieldPrepareCommanderCount = 2183,
	[OriginalName("StringTableId_MajorBattleFieldPrepareDeputyCount")]
	StringTableId_MajorBattleFieldPrepareDeputyCount = 2184,
	[OriginalName("StringTableId_TianYaoYiGeCannotUpGradeTip")]
	StringTableId_TianYaoYiGeCannotUpGradeTip = 2185,
	[OriginalName("StringTableId_ReCrystalConfirmTip")]
	StringTableId_ReCrystalConfirmTip = 2186,
	[OriginalName("StringTableId_MajorBattleFieldDifficultyConfirm")]
	StringTableId_MajorBattleFieldDifficultyConfirm = 2187,
	[OriginalName("StringTableId_MajorBattleFieldResetConfirm")]
	StringTableId_MajorBattleFieldResetConfirm = 2188,
	[OriginalName("StringTableId_MajorBattleFieldDeployNotFullConfirm")]
	StringTableId_MajorBattleFieldDeployNotFullConfirm = 2189,
	[OriginalName("StringTableId_MajorBattleFieldTeamName")]
	StringTableId_MajorBattleFieldTeamName = 2190,
	[OriginalName("StringTableId_MajorBattleFieldEndDayActionConfirm")]
	StringTableId_MajorBattleFieldEndDayActionConfirm = 2191,
	[OriginalName("StringTableId_MajorBattleFieldEndDayDeployConfirm")]
	StringTableId_MajorBattleFieldEndDayDeployConfirm = 2192,
	[OriginalName("StringTableId_MajorBattleFieldEndDayBothConfirm")]
	StringTableId_MajorBattleFieldEndDayBothConfirm = 2193,
	[OriginalName("StringTableId_MajorBattleFieldDoNotRemind")]
	StringTableId_MajorBattleFieldDoNotRemind = 2194,
	[OriginalName("StringTableId_ZhaoYunCardPoolUnlockTip")]
	StringTableId_ZhaoYunCardPoolUnlockTip = 2195,
	[OriginalName("StringTableId_MajorBattleFieldTeamDeploySuccess")]
	StringTableId_MajorBattleFieldTeamDeploySuccess = 2196,
	[OriginalName("StringTableId_TianYaoYiGeTokenTip")]
	StringTableId_TianYaoYiGeTokenTip = 2197,
	[OriginalName("StringTableId_MajorBattleFieldTeamReturnConfirm")]
	StringTableId_MajorBattleFieldTeamReturnConfirm = 2198,
	[OriginalName("StringTableId_AccessoryRecommendWearSuccess")]
	StringTableId_AccessoryRecommendWearSuccess = 2199,
	[OriginalName("StringTableId_AccessoryRecommendWearEmpty")]
	StringTableId_AccessoryRecommendWearEmpty = 2200,
	[OriginalName("StringTableId_SoulRecommendWearSuccess")]
	StringTableId_SoulRecommendWearSuccess = 2201,
	[OriginalName("StringTableId_SoulRecommendWearEmpty")]
	StringTableId_SoulRecommendWearEmpty = 2202,
	[OriginalName("StringTableId_AllHideTip")]
	StringTableId_AllHideTip = 2203,
	[OriginalName("StringTableId_AllShowTip")]
	StringTableId_AllShowTip = 2204,
	[OriginalName("StringTableId_BotGameBetRewardTip0")]
	StringTableId_BotGameBetRewardTip0 = 2205,
	[OriginalName("StringTableId_BotGameBetRewardTip1")]
	StringTableId_BotGameBetRewardTip1 = 2206
}
