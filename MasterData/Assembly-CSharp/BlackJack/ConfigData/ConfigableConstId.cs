using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ConfigableConstId
{
	[OriginalName("ConfigableConstId_Unknow")]
	ConfigableConstId_Unknow = 0,
	[OriginalName("ConfigableConstId_ChasingStrikeSpeedGap")]
	ConfigableConstId_ChasingStrikeSpeedGap = 1,
	[OriginalName("ConfigableConstId_ChasingStrikeFastSpeedGap")]
	ConfigableConstId_ChasingStrikeFastSpeedGap = 2,
	[OriginalName("ConfigableConstId_CameraFieldOfView")]
	ConfigableConstId_CameraFieldOfView = 3,
	[OriginalName("ConfigableConstId_FingerTapThresholdUnits")]
	ConfigableConstId_FingerTapThresholdUnits = 4,
	[OriginalName("ConfigableConstId_FingerTapThresholdSeconds")]
	ConfigableConstId_FingerTapThresholdSeconds = 5,
	[OriginalName("ConfigableConstId_FingerScaleThresholdUnits")]
	ConfigableConstId_FingerScaleThresholdUnits = 6,
	[OriginalName("ConfigableConstId_FingerMoveThresholdUnits")]
	ConfigableConstId_FingerMoveThresholdUnits = 7,
	[OriginalName("ConfigableConstId_FingerMoveSpeedFactor")]
	ConfigableConstId_FingerMoveSpeedFactor = 8,
	[OriginalName("ConfigableConstId_FingerZoomSpeedFactor")]
	ConfigableConstId_FingerZoomSpeedFactor = 9,
	[OriginalName("ConfigableConstId_CameraDefaultZoomValue")]
	ConfigableConstId_CameraDefaultZoomValue = 10,
	[OriginalName("ConfigableConstId_AnnounceEffectId")]
	ConfigableConstId_AnnounceEffectId = 11,
	[OriginalName("ConfigableConstId_ActorFootDustEffectId")]
	ConfigableConstId_ActorFootDustEffectId = 12,
	[OriginalName("ConfigableConstId_PlayerInitInfoTableId")]
	ConfigableConstId_PlayerInitInfoTableId = 13,
	[OriginalName("ConfigableConstId_LowerLimitOfPlayerNameLength")]
	ConfigableConstId_LowerLimitOfPlayerNameLength = 14,
	[OriginalName("ConfigableConstId_UpperLimitOfPlayerNameLength")]
	ConfigableConstId_UpperLimitOfPlayerNameLength = 15,
	[OriginalName("ConfigableConstId_ResetPoseConstEfxID")]
	ConfigableConstId_ResetPoseConstEfxID = 16,
	[OriginalName("ConfigableConstId_FormationConstEfxID")]
	ConfigableConstId_FormationConstEfxID = 17,
	[OriginalName("ConfigableConstId_EnergyMax")]
	ConfigableConstId_EnergyMax = 18,
	[OriginalName("ConfigableConstId_CharacterSkillPointCount")]
	ConfigableConstId_CharacterSkillPointCount = 19,
	[OriginalName("ConfigableConstId_ExtraMoveAnnounceFromBuf")]
	ConfigableConstId_ExtraMoveAnnounceFromBuf = 20,
	[OriginalName("ConfigableConstId_ExtraActionAnnounceFromBuf")]
	ConfigableConstId_ExtraActionAnnounceFromBuf = 21,
	[OriginalName("ConfigableConstId_OugiExtraActionAnnounceFromBuf")]
	ConfigableConstId_OugiExtraActionAnnounceFromBuf = 22,
	[OriginalName("ConfigableConstId_ChallengeNumsFlushTime")]
	ConfigableConstId_ChallengeNumsFlushTime = 23,
	[OriginalName("ConfigableConstId_EnergyRegainTimeInterval")]
	ConfigableConstId_EnergyRegainTimeInterval = 24,
	[OriginalName("ConfigableConstId_BusinessCardDescMaxLength")]
	ConfigableConstId_BusinessCardDescMaxLength = 25,
	[OriginalName("ConfigableConstId_BusinessCardHeroMaxNums")]
	ConfigableConstId_BusinessCardHeroMaxNums = 26,
	[OriginalName("ConfigableConstId_SendFriendShipPointsEverytime")]
	ConfigableConstId_SendFriendShipPointsEverytime = 27,
	[OriginalName("ConfigableConstId_SendFriendShipPointsMaxTimes")]
	ConfigableConstId_SendFriendShipPointsMaxTimes = 28,
	[OriginalName("ConfigableConstId_ReceiveFriendShipPointsMaxTimes")]
	ConfigableConstId_ReceiveFriendShipPointsMaxTimes = 29,
	[OriginalName("ConfigableConstId_PixelIntervalForVoice")]
	ConfigableConstId_PixelIntervalForVoice = 30,
	[OriginalName("ConfigableConstId_SearchUserByNameResultMax")]
	ConfigableConstId_SearchUserByNameResultMax = 31,
	[OriginalName("ConfigableConstId_MaxFriendsCount")]
	ConfigableConstId_MaxFriendsCount = 32,
	[OriginalName("ConfigableConstId_MaxBlacklist")]
	ConfigableConstId_MaxBlacklist = 33,
	[OriginalName("ConfigableConstId_DailyMaxSendInviteSize")]
	ConfigableConstId_DailyMaxSendInviteSize = 34,
	[OriginalName("ConfigableConstId_MaxInvitedListSize")]
	ConfigableConstId_MaxInvitedListSize = 35,
	[OriginalName("ConfigableConstId_MaxSuggestedUsers")]
	ConfigableConstId_MaxSuggestedUsers = 36,
	[OriginalName("ConfigableConstId_SuggestedUserLevelDiff")]
	ConfigableConstId_SuggestedUserLevelDiff = 37,
	[OriginalName("ConfigableConstId_MaxLevelDiffMultiply")]
	ConfigableConstId_MaxLevelDiffMultiply = 38,
	[OriginalName("ConfigableConstId_InviteExpireSeconds")]
	ConfigableConstId_InviteExpireSeconds = 39,
	[OriginalName("ConfigableConstId_RecentContactsMaxCount")]
	ConfigableConstId_RecentContactsMaxCount = 40,
	[OriginalName("ConfigableConstId_SuggestedPlayerLogoutMaxDays")]
	ConfigableConstId_SuggestedPlayerLogoutMaxDays = 41,
	[OriginalName("ConfigableConstId_SuggestedPlayerMinLevel")]
	ConfigableConstId_SuggestedPlayerMinLevel = 42,
	[OriginalName("ConfigableConstId_SuggestedPlayerCountPerLevel")]
	ConfigableConstId_SuggestedPlayerCountPerLevel = 43,
	[OriginalName("ConfigableConstId_FindFriendCD")]
	ConfigableConstId_FindFriendCD = 44,
	[OriginalName("ConfigableConstId_SuggestedFriendCD")]
	ConfigableConstId_SuggestedFriendCD = 45,
	[OriginalName("ConfigableConstId_ChangeNameCostNums")]
	ConfigableConstId_ChangeNameCostNums = 46,
	[OriginalName("ConfigableConstId_PlayerNameMaxLength")]
	ConfigableConstId_PlayerNameMaxLength = 47,
	[OriginalName("ConfigableConstId_ArenaOneTimeGiveTicketsNums")]
	ConfigableConstId_ArenaOneTimeGiveTicketsNums = 48,
	[OriginalName("ConfigableConstId_ArenaBattleReportMaxNums")]
	ConfigableConstId_ArenaBattleReportMaxNums = 49,
	[OriginalName("ConfigableConstId_ArenaRealWeekSettleDeltaTime")]
	ConfigableConstId_ArenaRealWeekSettleDeltaTime = 50,
	[OriginalName("ConfigableConstId_ArenaAddPlayerExp")]
	ConfigableConstId_ArenaAddPlayerExp = 51,
	[OriginalName("ConfigableConstId_ArenaAddCharacterExp")]
	ConfigableConstId_ArenaAddCharacterExp = 52,
	[OriginalName("ConfigableConstId_ArenaTopRankPlayerNums")]
	ConfigableConstId_ArenaTopRankPlayerNums = 53,
	[OriginalName("ConfigableConstId_ArenaDowngradeMinLevelId")]
	ConfigableConstId_ArenaDowngradeMinLevelId = 54,
	[OriginalName("ConfigableConstId_ArenaInitialPoints")]
	ConfigableConstId_ArenaInitialPoints = 55,
	[OriginalName("ConfigableConstId_ProbalityMax")]
	ConfigableConstId_ProbalityMax = 56,
	[OriginalName("ConfigableConstId_ArenaPointsParameter")]
	ConfigableConstId_ArenaPointsParameter = 57,
	[OriginalName("ConfigableConstId_ArenaFindOpponentOneDirectionMaxOpponentNums")]
	ConfigableConstId_ArenaFindOpponentOneDirectionMaxOpponentNums = 58,
	[OriginalName("ConfigableConstId_ArenaFindingOpponentDeltaLevel")]
	ConfigableConstId_ArenaFindingOpponentDeltaLevel = 59,
	[OriginalName("ConfigableConstId_ArenaNewbiePoints")]
	ConfigableConstId_ArenaNewbiePoints = 60,
	[OriginalName("ConfigableConstId_DefaultHeadFrameId")]
	ConfigableConstId_DefaultHeadFrameId = 61,
	[OriginalName("ConfigableConstId_ArenaFindOpponentExpandPecent")]
	ConfigableConstId_ArenaFindOpponentExpandPecent = 62,
	[OriginalName("ConfigableConstId_ArenaFlushOpponentDeltaTime")]
	ConfigableConstId_ArenaFlushOpponentDeltaTime = 63,
	[OriginalName("ConfigableConstId_ArenaOneTimeAttackUseTicketsNums")]
	ConfigableConstId_ArenaOneTimeAttackUseTicketsNums = 64,
	[OriginalName("ConfigableConstId_ArenaFightExpiredTimeInterval")]
	ConfigableConstId_ArenaFightExpiredTimeInterval = 65,
	[OriginalName("ConfigableConstId_ArenaAttackSuccessRandomDropRewardID")]
	ConfigableConstId_ArenaAttackSuccessRandomDropRewardID = 66,
	[OriginalName("ConfigableConstId_ArenaOpponentPointMaxZone")]
	ConfigableConstId_ArenaOpponentPointMaxZone = 67,
	[OriginalName("ConfigableConstId_ArenaVictoryPointsRewardMaxVictionaryPoints")]
	ConfigableConstId_ArenaVictoryPointsRewardMaxVictionaryPoints = 68,
	[OriginalName("ConfigableConstId_ArenaMailTemplateId")]
	ConfigableConstId_ArenaMailTemplateId = 69,
	[OriginalName("ConfigableConstId_ArenaGivenTicketMaxNums")]
	ConfigableConstId_ArenaGivenTicketMaxNums = 70,
	[OriginalName("ConfigableConstId_LearnPrimarySkillCostPointCount")]
	ConfigableConstId_LearnPrimarySkillCostPointCount = 71,
	[OriginalName("ConfigableConstId_LearnMidSkillCostPointCount")]
	ConfigableConstId_LearnMidSkillCostPointCount = 72,
	[OriginalName("ConfigableConstId_LearnHighSkillCostPointCount")]
	ConfigableConstId_LearnHighSkillCostPointCount = 73,
	[OriginalName("ConfigableConstId_ShieldBrokenEffectId")]
	ConfigableConstId_ShieldBrokenEffectId = 74,
	[OriginalName("ConfigableConstId_ArenaFlushOpponentPrice")]
	ConfigableConstId_ArenaFlushOpponentPrice = 75,
	[OriginalName("ConfigableConstId_DelegateMissionRewardValidRatio")]
	ConfigableConstId_DelegateMissionRewardValidRatio = 76,
	[OriginalName("ConfigableConstId_DailyMissionList")]
	ConfigableConstId_DailyMissionList = 77,
	[OriginalName("ConfigableConstId_HighSkillUnlockNeedMidSkillCount")]
	ConfigableConstId_HighSkillUnlockNeedMidSkillCount = 78,
	[OriginalName("ConfigableConstId_CanEquipSkillCountMax")]
	ConfigableConstId_CanEquipSkillCountMax = 79,
	[OriginalName("ConfigableConstId_TotalEquipSkillPointCount")]
	ConfigableConstId_TotalEquipSkillPointCount = 80,
	[OriginalName("ConfigableConstId_ResetSkillCurrencyType")]
	ConfigableConstId_ResetSkillCurrencyType = 81,
	[OriginalName("ConfigableConstId_ResetSkillCurrencyCount")]
	ConfigableConstId_ResetSkillCurrencyCount = 82,
	[OriginalName("ConfigableConstId_DefaultHeadPortraitId")]
	ConfigableConstId_DefaultHeadPortraitId = 83,
	[OriginalName("ConfigableConstId_RandomStoreManualRefreshNumMax")]
	ConfigableConstId_RandomStoreManualRefreshNumMax = 84,
	[OriginalName("ConfigableConstId_TimeEventMinCount")]
	ConfigableConstId_TimeEventMinCount = 85,
	[OriginalName("ConfigableConstId_TimeEventMaxCount")]
	ConfigableConstId_TimeEventMaxCount = 86,
	[OriginalName("ConfigableConstId_TimeEvenStartTime")]
	ConfigableConstId_TimeEvenStartTime = 87,
	[OriginalName("ConfigableConstId_TimeEventEndTime")]
	ConfigableConstId_TimeEventEndTime = 88,
	[OriginalName("ConfigableConstId_ActionEventMaxCount")]
	ConfigableConstId_ActionEventMaxCount = 89,
	[OriginalName("ConfigableConstId_SecretsDailySweepTimes")]
	ConfigableConstId_SecretsDailySweepTimes = 90,
	[OriginalName("ConfigableConstId_SelectRecipeCostWakan")]
	ConfigableConstId_SelectRecipeCostWakan = 91,
	[OriginalName("ConfigableConstId_MaxWakanNum")]
	ConfigableConstId_MaxWakanNum = 92,
	[OriginalName("ConfigableConstId_SelectRecipeBestSelectTimes")]
	ConfigableConstId_SelectRecipeBestSelectTimes = 93,
	[OriginalName("ConfigableConstId_AcquireWakanPerEnergy")]
	ConfigableConstId_AcquireWakanPerEnergy = 94,
	[OriginalName("ConfigableConstId_ChatMessageMaxLength")]
	ConfigableConstId_ChatMessageMaxLength = 95,
	[OriginalName("ConfigableConstId_WorldChatIntervalTime")]
	ConfigableConstId_WorldChatIntervalTime = 96,
	[OriginalName("ConfigableConstId_GuildChatIntervalTime")]
	ConfigableConstId_GuildChatIntervalTime = 97,
	[OriginalName("ConfigableConstId_TeamChatIntervalTime")]
	ConfigableConstId_TeamChatIntervalTime = 98,
	[OriginalName("ConfigableConstId_WisperChatIntervalTime")]
	ConfigableConstId_WisperChatIntervalTime = 99,
	[OriginalName("ConfigableConstId_WorldAllowChatPlayerLevel")]
	ConfigableConstId_WorldAllowChatPlayerLevel = 100,
	[OriginalName("ConfigableConstId_DeComposeMaxNum")]
	ConfigableConstId_DeComposeMaxNum = 101,
	[OriginalName("ConfigableConstId_BattleWinSound")]
	ConfigableConstId_BattleWinSound = 102,
	[OriginalName("ConfigableConstId_BattleFailSound")]
	ConfigableConstId_BattleFailSound = 103,
	[OriginalName("ConfigableConstId_StopBGM")]
	ConfigableConstId_StopBGM = 104,
	[OriginalName("ConfigableConstId_LoginBGM")]
	ConfigableConstId_LoginBGM = 105,
	[OriginalName("ConfigableConstId_SkillPredictLockActorEffect")]
	ConfigableConstId_SkillPredictLockActorEffect = 106,
	[OriginalName("ConfigableConstId_SkillPredictLockActorRangeEffect")]
	ConfigableConstId_SkillPredictLockActorRangeEffect = 107,
	[OriginalName("ConfigableConstId_SkillPredictGridEffect")]
	ConfigableConstId_SkillPredictGridEffect = 108,
	[OriginalName("ConfigableConstId_LoadingBGM")]
	ConfigableConstId_LoadingBGM = 109,
	[OriginalName("ConfigableConstId_CastSkillAnnounceEfxID")]
	ConfigableConstId_CastSkillAnnounceEfxID = 110,
	[OriginalName("ConfigableConstId_CommonSummonEffectId")]
	ConfigableConstId_CommonSummonEffectId = 111,
	[OriginalName("ConfigableConstId_CommonRetreatEffectId")]
	ConfigableConstId_CommonRetreatEffectId = 112,
	[OriginalName("ConfigableConstId_CurrencyBuyEnergyCurrencyType")]
	ConfigableConstId_CurrencyBuyEnergyCurrencyType = 113,
	[OriginalName("ConfigableConstId_CurrencyBuyEnergyCount")]
	ConfigableConstId_CurrencyBuyEnergyCount = 114,
	[OriginalName("ConfigableConstId_CurrencyBuyEnergyMaxTimes")]
	ConfigableConstId_CurrencyBuyEnergyMaxTimes = 115,
	[OriginalName("ConfigableConstId_ChatHistoryRecordStoreTimeLimit")]
	ConfigableConstId_ChatHistoryRecordStoreTimeLimit = 116,
	[OriginalName("ConfigableConstId_ChatHistoryRecordStoreMessageLengthLimit")]
	ConfigableConstId_ChatHistoryRecordStoreMessageLengthLimit = 117,
	[OriginalName("ConfigableConstId_ChatHistoryRecordSaveMessageLengthOnClear")]
	ConfigableConstId_ChatHistoryRecordSaveMessageLengthOnClear = 118,
	[OriginalName("ConfigableConstId_ChatPrivateChatRecentLinkPlayerCountLimit")]
	ConfigableConstId_ChatPrivateChatRecentLinkPlayerCountLimit = 119,
	[OriginalName("ConfigableConstId_ChatPrivateChatRecentLinkGroupCountLimit")]
	ConfigableConstId_ChatPrivateChatRecentLinkGroupCountLimit = 120,
	[OriginalName("ConfigableConstId_SmallBattleUIPrefabSoundConfig")]
	ConfigableConstId_SmallBattleUIPrefabSoundConfig = 121,
	[OriginalName("ConfigableConstId_ArenaOpponentManualFlushMaxNums")]
	ConfigableConstId_ArenaOpponentManualFlushMaxNums = 122,
	[OriginalName("ConfigableConstId_SelectCardBGM")]
	ConfigableConstId_SelectCardBGM = 123,
	[OriginalName("ConfigableConstId_StoreBGM")]
	ConfigableConstId_StoreBGM = 124,
	[OriginalName("ConfigableConstId_BattlebeginUIPrefabSoundConfig")]
	ConfigableConstId_BattlebeginUIPrefabSoundConfig = 125,
	[OriginalName("ConfigableConstId_ArenaTicketBuyNums")]
	ConfigableConstId_ArenaTicketBuyNums = 126,
	[OriginalName("ConfigableConstId_WorldMapEventWindowUIShowSound")]
	ConfigableConstId_WorldMapEventWindowUIShowSound = 127,
	[OriginalName("ConfigableConstId_WorldMapEventUIOpenSound")]
	ConfigableConstId_WorldMapEventUIOpenSound = 128,
	[OriginalName("ConfigableConstId_UseItemWindowUIShowSound")]
	ConfigableConstId_UseItemWindowUIShowSound = 129,
	[OriginalName("ConfigableConstId_GetItemUISound")]
	ConfigableConstId_GetItemUISound = 130,
	[OriginalName("ConfigableConstId_HuaXiangUISound")]
	ConfigableConstId_HuaXiangUISound = 131,
	[OriginalName("ConfigableConstId_RongLianUISound")]
	ConfigableConstId_RongLianUISound = 132,
	[OriginalName("ConfigableConstId_LianHuaUISound")]
	ConfigableConstId_LianHuaUISound = 133,
	[OriginalName("ConfigableConstId_HeroBreakUISound")]
	ConfigableConstId_HeroBreakUISound = 134,
	[OriginalName("ConfigableConstId_UseHeroExpItemSound")]
	ConfigableConstId_UseHeroExpItemSound = 135,
	[OriginalName("ConfigableConstId_UseWeaponExpItemSound")]
	ConfigableConstId_UseWeaponExpItemSound = 136,
	[OriginalName("ConfigableConstId_EquipUpgradeUISound")]
	ConfigableConstId_EquipUpgradeUISound = 137,
	[OriginalName("ConfigableConstId_CombatOnHitSoundEventName")]
	ConfigableConstId_CombatOnHitSoundEventName = 138,
	[OriginalName("ConfigableConstId_ArenaMysteryOpponentHero_1")]
	ConfigableConstId_ArenaMysteryOpponentHero_1 = 139,
	[OriginalName("ConfigableConstId_ArenaMysteryOpponentHero_2")]
	ConfigableConstId_ArenaMysteryOpponentHero_2 = 140,
	[OriginalName("ConfigableConstId_ArenaMysteryOpponentHero_3")]
	ConfigableConstId_ArenaMysteryOpponentHero_3 = 141,
	[OriginalName("ConfigableConstId_ArenaMysteryOpponentHero_4")]
	ConfigableConstId_ArenaMysteryOpponentHero_4 = 142,
	[OriginalName("ConfigableConstId_ArenaMysteryOpponentHero_5")]
	ConfigableConstId_ArenaMysteryOpponentHero_5 = 143,
	[OriginalName("ConfigableConstId_AppPauseTimeOut")]
	ConfigableConstId_AppPauseTimeOut = 144,
	[OriginalName("ConfigableConstId_MaxLevelDanmakuEntryLength")]
	ConfigableConstId_MaxLevelDanmakuEntryLength = 145,
	[OriginalName("ConfigableConstId_MaxLevelDanmakuEntryNumsPerTurn")]
	ConfigableConstId_MaxLevelDanmakuEntryNumsPerTurn = 146,
	[OriginalName("ConfigableConstId_DailyFriendLikeMaxCount")]
	ConfigableConstId_DailyFriendLikeMaxCount = 147,
	[OriginalName("ConfigableConstId_RankingListTargetCountMax")]
	ConfigableConstId_RankingListTargetCountMax = 148,
	[OriginalName("ConfigableConstId_WeekGiveArenaBetCoinNum")]
	ConfigableConstId_WeekGiveArenaBetCoinNum = 149,
	[OriginalName("ConfigableConstId_ArenaBetCoinPerBattleNum")]
	ConfigableConstId_ArenaBetCoinPerBattleNum = 150,
	[OriginalName("ConfigableConstId_ArenaBattleWinHighLVExp")]
	ConfigableConstId_ArenaBattleWinHighLVExp = 151,
	[OriginalName("ConfigableConstId_ArenaBattleWinMiddleLVExp")]
	ConfigableConstId_ArenaBattleWinMiddleLVExp = 152,
	[OriginalName("ConfigableConstId_ArenaBattleWinLowLVExp")]
	ConfigableConstId_ArenaBattleWinLowLVExp = 153,
	[OriginalName("ConfigableConstId_ArenaBattleFailExp")]
	ConfigableConstId_ArenaBattleFailExp = 154,
	[OriginalName("ConfigableConstId_ArenaBattleDefendWinExp")]
	ConfigableConstId_ArenaBattleDefendWinExp = 155,
	[OriginalName("ConfigableConstId_ArenaBattleDefendDefeatExp")]
	ConfigableConstId_ArenaBattleDefendDefeatExp = 156,
	[OriginalName("ConfigableConstId_SingleCharCommentMaxNums")]
	ConfigableConstId_SingleCharCommentMaxNums = 157,
	[OriginalName("ConfigableConstId_CharCommentMaxNums")]
	ConfigableConstId_CharCommentMaxNums = 158,
	[OriginalName("ConfigableConstId_CharCommentContentWordMax")]
	ConfigableConstId_CharCommentContentWordMax = 159,
	[OriginalName("ConfigableConstId_HotCharCommentShowNum")]
	ConfigableConstId_HotCharCommentShowNum = 160,
	[OriginalName("ConfigableConstId_LastestCharCommentShowNum")]
	ConfigableConstId_LastestCharCommentShowNum = 161,
	[OriginalName("ConfigableConstId_HotCharCommentLikeNum")]
	ConfigableConstId_HotCharCommentLikeNum = 162,
	[OriginalName("ConfigableConstId_GuildDemiseCD")]
	ConfigableConstId_GuildDemiseCD = 163,
	[OriginalName("ConfigableConstId_GuildApplyDemiseInterval")]
	ConfigableConstId_GuildApplyDemiseInterval = 164,
	[OriginalName("ConfigableConstId_GuildImpeachCD")]
	ConfigableConstId_GuildImpeachCD = 165,
	[OriginalName("ConfigableConstId_GuildApplyImpeachInterval")]
	ConfigableConstId_GuildApplyImpeachInterval = 166,
	[OriginalName("ConfigableConstId_GuildViceChairmanCountMax")]
	ConfigableConstId_GuildViceChairmanCountMax = 167,
	[OriginalName("ConfigableConstId_GuildImpeachChairmanOfflineTime")]
	ConfigableConstId_GuildImpeachChairmanOfflineTime = 168,
	[OriginalName("ConfigableConstId_TeamPublicLeaderKickOutTimeSeconds")]
	ConfigableConstId_TeamPublicLeaderKickOutTimeSeconds = 169,
	[OriginalName("ConfigableConstId_TeamNonPublicLeaderKickOutTimeSeconds")]
	ConfigableConstId_TeamNonPublicLeaderKickOutTimeSeconds = 170,
	[OriginalName("ConfigableConstId_TeamViewCD")]
	ConfigableConstId_TeamViewCD = 171,
	[OriginalName("ConfigableConstId_TeamViewMaxSize")]
	ConfigableConstId_TeamViewMaxSize = 172,
	[OriginalName("ConfigableConstId_InnerPowerInitialLevelUpperLimit")]
	ConfigableConstId_InnerPowerInitialLevelUpperLimit = 173,
	[OriginalName("ConfigableConstId_GuildMailTemplateId_VicePresident")]
	ConfigableConstId_GuildMailTemplateId_VicePresident = 174,
	[OriginalName("ConfigableConstId_GuildMailTemplateId_President")]
	ConfigableConstId_GuildMailTemplateId_President = 175,
	[OriginalName("ConfigableConstId_GuildMailTemplateId_Disband")]
	ConfigableConstId_GuildMailTemplateId_Disband = 176,
	[OriginalName("ConfigableConstId_GuildMailTemplateId_Fixed")]
	ConfigableConstId_GuildMailTemplateId_Fixed = 177,
	[OriginalName("ConfigableConstId_GuildMailTemplateId_Optional")]
	ConfigableConstId_GuildMailTemplateId_Optional = 178,
	[OriginalName("ConfigableConstId_GuildMemeberMax")]
	ConfigableConstId_GuildMemeberMax = 179,
	[OriginalName("ConfigableConstId_GuildApplyMax")]
	ConfigableConstId_GuildApplyMax = 180,
	[OriginalName("ConfigableConstId_GuildActivityExchangeRatio")]
	ConfigableConstId_GuildActivityExchangeRatio = 181,
	[OriginalName("ConfigableConstId_GuildPublishCooperateDelegateMissionCount")]
	ConfigableConstId_GuildPublishCooperateDelegateMissionCount = 182,
	[OriginalName("ConfigableConstId_GuildAssistCooperateDelegateMissionCount")]
	ConfigableConstId_GuildAssistCooperateDelegateMissionCount = 183,
	[OriginalName("ConfigableConstId_GuildQuitCD")]
	ConfigableConstId_GuildQuitCD = 184,
	[OriginalName("ConfigableConstId_GuildActivityEliteMemberCount")]
	ConfigableConstId_GuildActivityEliteMemberCount = 185,
	[OriginalName("ConfigableConstId_GuildCooperateDelegateMissionRewardDropId")]
	ConfigableConstId_GuildCooperateDelegateMissionRewardDropId = 186,
	[OriginalName("ConfigableConstId_GuildPublishSharedAssistDelegateMissionCount")]
	ConfigableConstId_GuildPublishSharedAssistDelegateMissionCount = 187,
	[OriginalName("ConfigableConstId_GuildAssistSharedDelegateMissionCount")]
	ConfigableConstId_GuildAssistSharedDelegateMissionCount = 188,
	[OriginalName("ConfigableConstId_GuildAssistSharedDelegateMissionDesTime")]
	ConfigableConstId_GuildAssistSharedDelegateMissionDesTime = 189,
	[OriginalName("ConfigableConstId_GuildAssistSharedDelegateMissionGuildGoldCount")]
	ConfigableConstId_GuildAssistSharedDelegateMissionGuildGoldCount = 190,
	[OriginalName("ConfigableConstId_GuildAssistSharedDelegateMissionLimitTime")]
	ConfigableConstId_GuildAssistSharedDelegateMissionLimitTime = 191,
	[OriginalName("ConfigableConstId_PlayerControllerFormationTimeOut")]
	ConfigableConstId_PlayerControllerFormationTimeOut = 192,
	[OriginalName("ConfigableConstId_PlayerControllerInputTimeOut")]
	ConfigableConstId_PlayerControllerInputTimeOut = 193,
	[OriginalName("ConfigableConstId_MockActorActionTimeOut")]
	ConfigableConstId_MockActorActionTimeOut = 194,
	[OriginalName("ConfigableConstId_GuildLogNumMax")]
	ConfigableConstId_GuildLogNumMax = 195,
	[OriginalName("ConfigableConstId_PictureAlbumShareTemplateId")]
	ConfigableConstId_PictureAlbumShareTemplateId = 200,
	[OriginalName("ConfigableConstId_MountainRefreshSeasonHour")]
	ConfigableConstId_MountainRefreshSeasonHour = 201,
	[OriginalName("ConfigableConstId_GuildAssistMaxCount")]
	ConfigableConstId_GuildAssistMaxCount = 202,
	[OriginalName("ConfigableConstId_GuildMomentMaxCount")]
	ConfigableConstId_GuildMomentMaxCount = 203,
	[OriginalName("ConfigableConstId_ItemOnCreateGuild")]
	ConfigableConstId_ItemOnCreateGuild = 204,
	[OriginalName("ConfigableConstId_ArenaShareBattleRecordTimesDaily")]
	ConfigableConstId_ArenaShareBattleRecordTimesDaily = 205,
	[OriginalName("ConfigableConstId_DialogTextPlaySpeed")]
	ConfigableConstId_DialogTextPlaySpeed = 206,
	[OriginalName("ConfigableConstId_DialogDelayExtraTime")]
	ConfigableConstId_DialogDelayExtraTime = 207,
	[OriginalName("ConfigableConstId_SoulExp2HeavenDustRatio")]
	ConfigableConstId_SoulExp2HeavenDustRatio = 208,
	[OriginalName("ConfigableConstId_SkillAngerAddEffect")]
	ConfigableConstId_SkillAngerAddEffect = 209,
	[OriginalName("ConfigableConstId_SkillAngerEffectDuration")]
	ConfigableConstId_SkillAngerEffectDuration = 210,
	[OriginalName("ConfigableConstId_WorldChatMsgQueueMaxSize")]
	ConfigableConstId_WorldChatMsgQueueMaxSize = 211,
	[OriginalName("ConfigableConstId_GuildChatMsgQueueMaxSize")]
	ConfigableConstId_GuildChatMsgQueueMaxSize = 212,
	[OriginalName("ConfigableConstId_TeamChatMsgQueueMaxSize")]
	ConfigableConstId_TeamChatMsgQueueMaxSize = 213,
	[OriginalName("ConfigableConstId_SystemChatMsgQueueMaxSize")]
	ConfigableConstId_SystemChatMsgQueueMaxSize = 214,
	[OriginalName("ConfigableConstId_WisperChatMsgQueueMaxSize")]
	ConfigableConstId_WisperChatMsgQueueMaxSize = 215,
	[OriginalName("ConfigableConstId_ArenaDefendRewardItemId")]
	ConfigableConstId_ArenaDefendRewardItemId = 216,
	[OriginalName("ConfigableConstId_GuildSearchShowSize")]
	ConfigableConstId_GuildSearchShowSize = 217,
	[OriginalName("ConfigableConstId_GuildRandomSuggestSize")]
	ConfigableConstId_GuildRandomSuggestSize = 218,
	[OriginalName("ConfigableConstId_GuildNameMaxLength")]
	ConfigableConstId_GuildNameMaxLength = 219,
	[OriginalName("ConfigableConstId_GuildAnnounceMaxLength")]
	ConfigableConstId_GuildAnnounceMaxLength = 220,
	[OriginalName("ConfigableConstId_DefaultPetId")]
	ConfigableConstId_DefaultPetId = 221,
	[OriginalName("ConfigableConstId_DelegateMissionAskCooperateTimePeriond")]
	ConfigableConstId_DelegateMissionAskCooperateTimePeriond = 222,
	[OriginalName("ConfigableConstId_DelegateMissionAskSharedTimePeriond")]
	ConfigableConstId_DelegateMissionAskSharedTimePeriond = 223,
	[OriginalName("ConfigableConstId_DelegateMissionBuyDecTimeCost")]
	ConfigableConstId_DelegateMissionBuyDecTimeCost = 224,
	[OriginalName("ConfigableConstId_DelegateMissionBuyDecTime")]
	ConfigableConstId_DelegateMissionBuyDecTime = 225,
	[OriginalName("ConfigableConstId_DelegateMissionBuyDecDailyLimit")]
	ConfigableConstId_DelegateMissionBuyDecDailyLimit = 226,
	[OriginalName("ConfigableConstId_ComplaintIntervalTime")]
	ConfigableConstId_ComplaintIntervalTime = 227,
	[OriginalName("ConfigableConstId_ComplaintReasonTextMaxCount")]
	ConfigableConstId_ComplaintReasonTextMaxCount = 228,
	[OriginalName("ConfigableConstId_BagTotalCapacity")]
	ConfigableConstId_BagTotalCapacity = 229,
	[OriginalName("ConfigableConstId_ArenaSkipBattleTurnNum")]
	ConfigableConstId_ArenaSkipBattleTurnNum = 230,
	[OriginalName("ConfigableConstId_FightHardRiftLevel")]
	ConfigableConstId_FightHardRiftLevel = 231,
	[OriginalName("ConfigableConstId_RegretTimesPreFight")]
	ConfigableConstId_RegretTimesPreFight = 232,
	[OriginalName("ConfigableConstId_CharacterOverViewVerticalUpYUp")]
	ConfigableConstId_CharacterOverViewVerticalUpYUp = 233,
	[OriginalName("ConfigableConstId_CharacterOverViewVerticalUpYDown")]
	ConfigableConstId_CharacterOverViewVerticalUpYDown = 234,
	[OriginalName("ConfigableConstId_CharacterOverViewVerticalUpXRight")]
	ConfigableConstId_CharacterOverViewVerticalUpXRight = 235,
	[OriginalName("ConfigableConstId_CharacterOverViewVerticalUpXLeft")]
	ConfigableConstId_CharacterOverViewVerticalUpXLeft = 236,
	[OriginalName("ConfigableConstId_CharacterOverViewHorizonYup")]
	ConfigableConstId_CharacterOverViewHorizonYup = 237,
	[OriginalName("ConfigableConstId_CharacterOverViewHorizonYDown")]
	ConfigableConstId_CharacterOverViewHorizonYDown = 238,
	[OriginalName("ConfigableConstId_CharacterOverViewHorizonXRight")]
	ConfigableConstId_CharacterOverViewHorizonXRight = 239,
	[OriginalName("ConfigableConstId_CharacterOverViewHorizonXLeft")]
	ConfigableConstId_CharacterOverViewHorizonXLeft = 240,
	[OriginalName("ConfigableConstId_ChangeGuildNameCostNum")]
	ConfigableConstId_ChangeGuildNameCostNum = 241,
	[OriginalName("ConfigableConstId_GuildMissionGetCD")]
	ConfigableConstId_GuildMissionGetCD = 242,
	[OriginalName("ConfigableConstId_ServerTolerateClientSpeedUpMaxNums")]
	ConfigableConstId_ServerTolerateClientSpeedUpMaxNums = 243,
	[OriginalName("ConfigableConstId_ServerCheckClientHeartBeatReachMinPeriod")]
	ConfigableConstId_ServerCheckClientHeartBeatReachMinPeriod = 244,
	[OriginalName("ConfigableConstId_CaveRaidBGM")]
	ConfigableConstId_CaveRaidBGM = 245,
	[OriginalName("ConfigableConstId_SoulGetPathItemID")]
	ConfigableConstId_SoulGetPathItemID = 246,
	[OriginalName("ConfigableConstId_ShowSoulAccessWayPlayerLevel")]
	ConfigableConstId_ShowSoulAccessWayPlayerLevel = 247,
	[OriginalName("ConfigableConstId_ShowSoulAccessWaySoulOwned")]
	ConfigableConstId_ShowSoulAccessWaySoulOwned = 248,
	[OriginalName("ConfigableConstId_VoiceMessageTimeMaxDuration")]
	ConfigableConstId_VoiceMessageTimeMaxDuration = 249,
	[OriginalName("ConfigableConstId_VoiceMessageTimeMinDuration")]
	ConfigableConstId_VoiceMessageTimeMinDuration = 250,
	[OriginalName("ConfigableConstId_PushTypeRewardDropID")]
	ConfigableConstId_PushTypeRewardDropID = 251,
	[OriginalName("ConfigableConstId_ItemOnCreateGuildStoreId")]
	ConfigableConstId_ItemOnCreateGuildStoreId = 252,
	[OriginalName("ConfigableConstId_ItemOnCreateGuildStoreGoodId")]
	ConfigableConstId_ItemOnCreateGuildStoreGoodId = 253,
	[OriginalName("ConfigableConstId_NewPlayerNamePrefix")]
	ConfigableConstId_NewPlayerNamePrefix = 254,
	[OriginalName("ConfigableConstId_DreamSealPetSfx")]
	ConfigableConstId_DreamSealPetSfx = 255,
	[OriginalName("ConfigableConstId_VoucherEmailID")]
	ConfigableConstId_VoucherEmailID = 256,
	[OriginalName("ConfigableConstId_GuideArena")]
	ConfigableConstId_GuideArena = 257,
	[OriginalName("ConfigableConstId_MonthCardExpireRemindMailDay")]
	ConfigableConstId_MonthCardExpireRemindMailDay = 258,
	[OriginalName("ConfigableConstId_StoreNPC")]
	ConfigableConstId_StoreNPC = 259,
	[OriginalName("ConfigableConstId_GuildExpeditionMaxCount")]
	ConfigableConstId_GuildExpeditionMaxCount = 260,
	[OriginalName("ConfigableConstId_DelegateMissionSpecialDropShow")]
	ConfigableConstId_DelegateMissionSpecialDropShow = 261,
	[OriginalName("ConfigableConstId_FortuitousEventTrigger")]
	ConfigableConstId_FortuitousEventTrigger = 262,
	[OriginalName("ConfigableConstId_MazeFirstDialogId")]
	ConfigableConstId_MazeFirstDialogId = 263,
	[OriginalName("ConfigableConstId_DelegateMissionAssistUpperLimit")]
	ConfigableConstId_DelegateMissionAssistUpperLimit = 264,
	[OriginalName("ConfigableConstId_SpiecalBGEvent1")]
	ConfigableConstId_SpiecalBGEvent1 = 265,
	[OriginalName("ConfigableConstId_SpiecalBGEvent2")]
	ConfigableConstId_SpiecalBGEvent2 = 266,
	[OriginalName("ConfigableConstId_SpiecalEventBG")]
	ConfigableConstId_SpiecalEventBG = 267,
	[OriginalName("ConfigableConstId_GoTipTimer")]
	ConfigableConstId_GoTipTimer = 268,
	[OriginalName("ConfigableConstId_GoTipWayPoint")]
	ConfigableConstId_GoTipWayPoint = 269,
	[OriginalName("ConfigableConstId_HeroRedDotShowLvDifference")]
	ConfigableConstId_HeroRedDotShowLvDifference = 270,
	[OriginalName("ConfigableConstId_GiveWeaponRecipeWhenCharLevelUp")]
	ConfigableConstId_GiveWeaponRecipeWhenCharLevelUp = 271,
	[OriginalName("ConfigableConstId_SpiecalPetIDlist")]
	ConfigableConstId_SpiecalPetIDlist = 272,
	[OriginalName("ConfigableConstId_GiveWeaponRecipeWhenCharLevelUp_Exception")]
	ConfigableConstId_GiveWeaponRecipeWhenCharLevelUp_Exception = 273,
	[OriginalName("ConfigableConstId_GetWorldChannelChatMsgCD")]
	ConfigableConstId_GetWorldChannelChatMsgCD = 274,
	[OriginalName("ConfigableConstId_GetWorldChannelMarqueeChatMsgCD")]
	ConfigableConstId_GetWorldChannelMarqueeChatMsgCD = 275,
	[OriginalName("ConfigableConstId_WorldChannelChatMsgMaxKeepCount")]
	ConfigableConstId_WorldChannelChatMsgMaxKeepCount = 276,
	[OriginalName("ConfigableConstId_WorldChannelChatPageMsgCount")]
	ConfigableConstId_WorldChannelChatPageMsgCount = 277,
	[OriginalName("ConfigableConstId_GuildMemeberFlowFrequentlyCount")]
	ConfigableConstId_GuildMemeberFlowFrequentlyCount = 288,
	[OriginalName("ConfigableConstId_ArenaBattleInviteDuration")]
	ConfigableConstId_ArenaBattleInviteDuration = 289,
	[OriginalName("ConfigableConstId_ArenaBattleSceneIds")]
	ConfigableConstId_ArenaBattleSceneIds = 290,
	[OriginalName("ConfigableConstId_WorldChatIntervalTimeLevelRange1")]
	ConfigableConstId_WorldChatIntervalTimeLevelRange1 = 291,
	[OriginalName("ConfigableConstId_WorldChatIntervalTimeLevelRange1Max")]
	ConfigableConstId_WorldChatIntervalTimeLevelRange1Max = 292,
	[OriginalName("ConfigableConstId_WorldChatIntervalTimeLevelRange2")]
	ConfigableConstId_WorldChatIntervalTimeLevelRange2 = 293,
	[OriginalName("ConfigableConstId_WorldChatIntervalTimeLevelRange2Max")]
	ConfigableConstId_WorldChatIntervalTimeLevelRange2Max = 294,
	[OriginalName("ConfigableConstId_WisperAllowChatPlayerLevel")]
	ConfigableConstId_WisperAllowChatPlayerLevel = 295,
	[OriginalName("ConfigableConstId_ExchangeStoreItemsRecycleMailId")]
	ConfigableConstId_ExchangeStoreItemsRecycleMailId = 296,
	[OriginalName("ConfigableConstId_ChairmanActiveLevel")]
	ConfigableConstId_ChairmanActiveLevel = 297,
	[OriginalName("ConfigableConstId_ChairmanContinueLessActiveLevelDays")]
	ConfigableConstId_ChairmanContinueLessActiveLevelDays = 298,
	[OriginalName("ConfigableConstId_OldRegionLevelBaseScore")]
	ConfigableConstId_OldRegionLevelBaseScore = 299,
	[OriginalName("ConfigableConstId_WorldMapChatInterval")]
	ConfigableConstId_WorldMapChatInterval = 300,
	[OriginalName("ConfigableConstId_TeamVoteTimeOut")]
	ConfigableConstId_TeamVoteTimeOut = 301,
	[OriginalName("ConfigableConstId_TeamQuitVoteCD")]
	ConfigableConstId_TeamQuitVoteCD = 302,
	[OriginalName("ConfigableConstId_PVPBigExpressionSendCD")]
	ConfigableConstId_PVPBigExpressionSendCD = 303,
	[OriginalName("ConfigableConstId_BuddhaHardScore")]
	ConfigableConstId_BuddhaHardScore = 304,
	[OriginalName("ConfigableConstId_MirrorWayPointId")]
	ConfigableConstId_MirrorWayPointId = 305,
	[OriginalName("ConfigableConstId_MirrorWayPointEventId1")]
	ConfigableConstId_MirrorWayPointEventId1 = 306,
	[OriginalName("ConfigableConstId_MirrorWayPointEventId2")]
	ConfigableConstId_MirrorWayPointEventId2 = 307,
	[OriginalName("ConfigableConstId_PeakArenaPlayerControllerInputTimeOut")]
	ConfigableConstId_PeakArenaPlayerControllerInputTimeOut = 309,
	[OriginalName("ConfigableConstId_PeakArenaPlayerControllerPublicInputTimeOut")]
	ConfigableConstId_PeakArenaPlayerControllerPublicInputTimeOut = 310,
	[OriginalName("ConfigableConstId_PeakArenaPlayerMaxOfflineTimeOut")]
	ConfigableConstId_PeakArenaPlayerMaxOfflineTimeOut = 311,
	[OriginalName("ConfigableConstId_PeakArenaShowDamageTurn")]
	ConfigableConstId_PeakArenaShowDamageTurn = 312,
	[OriginalName("ConfigableConstId_PeakArenaExpressionIntervalTime")]
	ConfigableConstId_PeakArenaExpressionIntervalTime = 313,
	[OriginalName("ConfigableConstId_GuildRecruitMaxNum")]
	ConfigableConstId_GuildRecruitMaxNum = 314,
	[OriginalName("ConfigableConstId_GuildRecruitCD")]
	ConfigableConstId_GuildRecruitCD = 315,
	[OriginalName("ConfigableConstId_PeakArenaEnterSceneTimeOut")]
	ConfigableConstId_PeakArenaEnterSceneTimeOut = 316,
	[OriginalName("ConfigableConstId_SoulPlanCountMax")]
	ConfigableConstId_SoulPlanCountMax = 317,
	[OriginalName("ConfigableConstId_GuildInviteMaxCount")]
	ConfigableConstId_GuildInviteMaxCount = 318,
	[OriginalName("ConfigableConstId_GuildInviteExpiredTime")]
	ConfigableConstId_GuildInviteExpiredTime = 319,
	[OriginalName("ConfigableConstId_BuddhaActivityLevelGroup")]
	ConfigableConstId_BuddhaActivityLevelGroup = 320,
	[OriginalName("ConfigableConstId_SoulPlanNameLengthUpperLimit")]
	ConfigableConstId_SoulPlanNameLengthUpperLimit = 321,
	[OriginalName("ConfigableConstId_PeakArenaFirstTurnExtraTime")]
	ConfigableConstId_PeakArenaFirstTurnExtraTime = 322,
	[OriginalName("ConfigableConstId_ShilipoGamePlayCountLimit")]
	ConfigableConstId_ShilipoGamePlayCountLimit = 323,
	[OriginalName("ConfigableConstId_ShilipoGameAttackRadius")]
	ConfigableConstId_ShilipoGameAttackRadius = 324,
	[OriginalName("ConfigableConstId_DiceDrawPrice")]
	ConfigableConstId_DiceDrawPrice = 325,
	[OriginalName("ConfigableConstId_DiceTenDrawPrice")]
	ConfigableConstId_DiceTenDrawPrice = 326,
	[OriginalName("ConfigableConstId_DiceDrawLuckyValue")]
	ConfigableConstId_DiceDrawLuckyValue = 327,
	[OriginalName("ConfigableConstId_DiceMaxLuckyValue")]
	ConfigableConstId_DiceMaxLuckyValue = 328,
	[OriginalName("ConfigableConstId_DiceFreeCount")]
	ConfigableConstId_DiceFreeCount = 329,
	[OriginalName("ConfigableConstId_DiceMaxValue")]
	ConfigableConstId_DiceMaxValue = 330,
	[OriginalName("ConfigableConstId_DiceHistoryMaxCount")]
	ConfigableConstId_DiceHistoryMaxCount = 331,
	[OriginalName("ConfigableConstId_ShilipoGameKillMax")]
	ConfigableConstId_ShilipoGameKillMax = 333,
	[OriginalName("ConfigableConstId_ShilipoGameUpgradeMax")]
	ConfigableConstId_ShilipoGameUpgradeMax = 334,
	[OriginalName("ConfigableConstId_ShiLiPoFrameDiff")]
	ConfigableConstId_ShiLiPoFrameDiff = 335,
	[OriginalName("ConfigableConstId_DiceDrawDailyCount")]
	ConfigableConstId_DiceDrawDailyCount = 336,
	[OriginalName("ConfigableConstId_FormaitonPlayerLevel_WeaponStoneNotEquipped")]
	ConfigableConstId_FormaitonPlayerLevel_WeaponStoneNotEquipped = 337,
	[OriginalName("ConfigableConstId_FormationPlayerLevel_EquipNotEquipped")]
	ConfigableConstId_FormationPlayerLevel_EquipNotEquipped = 338,
	[OriginalName("ConfigableConstId_FormationPlayerLevel_ShowEquipDetail")]
	ConfigableConstId_FormationPlayerLevel_ShowEquipDetail = 339,
	[OriginalName("ConfigableConstId_ContinuousBattleCountDownDuration")]
	ConfigableConstId_ContinuousBattleCountDownDuration = 340,
	[OriginalName("ConfigableConstId_Mirror2WayPointId")]
	ConfigableConstId_Mirror2WayPointId = 341,
	[OriginalName("ConfigableConstId_Mirror2WayPointEventId1")]
	ConfigableConstId_Mirror2WayPointEventId1 = 342,
	[OriginalName("ConfigableConstId_Mirror2WayPointEventId2")]
	ConfigableConstId_Mirror2WayPointEventId2 = 343,
	[OriginalName("ConfigableConstId_JiuruTowerMainTowerDailyTimes")]
	ConfigableConstId_JiuruTowerMainTowerDailyTimes = 344,
	[OriginalName("ConfigableConstId_JiuruTowerPropertyTowerDailyTimes")]
	ConfigableConstId_JiuruTowerPropertyTowerDailyTimes = 345,
	[OriginalName("ConfigableConstId_JiuruTowerSweepEnergyCost")]
	ConfigableConstId_JiuruTowerSweepEnergyCost = 346,
	[OriginalName("ConfigableConstId_JiuruTowerSweepPlayerExp")]
	ConfigableConstId_JiuruTowerSweepPlayerExp = 347,
	[OriginalName("ConfigableConstId_BattleTimeScaleMode1_1")]
	ConfigableConstId_BattleTimeScaleMode1_1 = 348,
	[OriginalName("ConfigableConstId_BattleTimeScaleMode1_2")]
	ConfigableConstId_BattleTimeScaleMode1_2 = 349,
	[OriginalName("ConfigableConstId_BattleTimeScaleMode1_3")]
	ConfigableConstId_BattleTimeScaleMode1_3 = 350,
	[OriginalName("ConfigableConstId_BattleTimeScaleMode2_1")]
	ConfigableConstId_BattleTimeScaleMode2_1 = 351,
	[OriginalName("ConfigableConstId_BattleTimeScaleMode2_2")]
	ConfigableConstId_BattleTimeScaleMode2_2 = 352,
	[OriginalName("ConfigableConstId_BattleTimeScaleMode2_3")]
	ConfigableConstId_BattleTimeScaleMode2_3 = 353,
	[OriginalName("ConfigableConstId_BattleTimeScaleMode3_1")]
	ConfigableConstId_BattleTimeScaleMode3_1 = 354,
	[OriginalName("ConfigableConstId_BattleTimeScaleMode3_2")]
	ConfigableConstId_BattleTimeScaleMode3_2 = 355,
	[OriginalName("ConfigableConstId_BattleTimeScaleMode3_3")]
	ConfigableConstId_BattleTimeScaleMode3_3 = 356,
	[OriginalName("ConfigableConstId_PeakArenaDisconnectWaitingTime")]
	ConfigableConstId_PeakArenaDisconnectWaitingTime = 357,
	[OriginalName("ConfigableConstId_PeakArenaBanPickInputTimeOut")]
	ConfigableConstId_PeakArenaBanPickInputTimeOut = 358,
	[OriginalName("ConfigableConstId_PeakArenaBanPickPublicInputTimeOut")]
	ConfigableConstId_PeakArenaBanPickPublicInputTimeOut = 359,
	[OriginalName("ConfigableConstId_PeakArenaMaxTeamMember")]
	ConfigableConstId_PeakArenaMaxTeamMember = 360,
	[OriginalName("ConfigableConstId_PeakArenaMaxBackupTeamMember")]
	ConfigableConstId_PeakArenaMaxBackupTeamMember = 361,
	[OriginalName("ConfigableConstId_PeakArenaMaxMercenary")]
	ConfigableConstId_PeakArenaMaxMercenary = 362,
	[OriginalName("ConfigableConstId_PeakArenaBPDelay")]
	ConfigableConstId_PeakArenaBPDelay = 363,
	[OriginalName("ConfigableConstId_FriendGainReputationValue")]
	ConfigableConstId_FriendGainReputationValue = 364,
	[OriginalName("ConfigableConstId_WeeklyMissionRefreshDayOfWeek")]
	ConfigableConstId_WeeklyMissionRefreshDayOfWeek = 366,
	[OriginalName("ConfigableConstId_PeakArenaPlayOffReadyTime")]
	ConfigableConstId_PeakArenaPlayOffReadyTime = 367,
	[OriginalName("ConfigableConstId_FriendReceiveEnergyCount")]
	ConfigableConstId_FriendReceiveEnergyCount = 368,
	[OriginalName("ConfigableConstId_FriendReceiveEnergyValue")]
	ConfigableConstId_FriendReceiveEnergyValue = 369,
	[OriginalName("ConfigableConstId_FriendGainReputationCount")]
	ConfigableConstId_FriendGainReputationCount = 370,
	[OriginalName("ConfigableConstId_EngeryFishItemId")]
	ConfigableConstId_EngeryFishItemId = 371,
	[OriginalName("ConfigableConstId_SkillPredictGridEffecFriend")]
	ConfigableConstId_SkillPredictGridEffecFriend = 372,
	[OriginalName("ConfigableConstId_SkillPredictGridEffecEnemy")]
	ConfigableConstId_SkillPredictGridEffecEnemy = 373,
	[OriginalName("ConfigableConstId_RankingListMotseChallengeTotalScoreLimit")]
	ConfigableConstId_RankingListMotseChallengeTotalScoreLimit = 374,
	[OriginalName("ConfigableConstId_MusicalHitBaseValue")]
	ConfigableConstId_MusicalHitBaseValue = 375,
	[OriginalName("ConfigableConstId_MusicalHitMaxClickCount")]
	ConfigableConstId_MusicalHitMaxClickCount = 376,
	[OriginalName("ConfigableConstId_BattleReportWallRefreshTime")]
	ConfigableConstId_BattleReportWallRefreshTime = 377,
	[OriginalName("ConfigableConstId_PeakArenaPlayOffChoseFirst")]
	ConfigableConstId_PeakArenaPlayOffChoseFirst = 378,
	[OriginalName("ConfigableConstId_PeakArenaPlayOffChangeBox")]
	ConfigableConstId_PeakArenaPlayOffChangeBox = 379,
	[OriginalName("ConfigableConstId_PeakArenaPlayOffMaxBattleTime")]
	ConfigableConstId_PeakArenaPlayOffMaxBattleTime = 380,
	[OriginalName("ConfigableConstId_BattleReportWallCharacterId")]
	ConfigableConstId_BattleReportWallCharacterId = 381,
	[OriginalName("ConfigableConstId_PeakArenaWaitForNextRoundMaxTime")]
	ConfigableConstId_PeakArenaWaitForNextRoundMaxTime = 382,
	[OriginalName("ConfigableConstId_PeakArenaObserveWaitTime")]
	ConfigableConstId_PeakArenaObserveWaitTime = 383,
	[OriginalName("ConfigableConstId_BattleReportWallTagCount")]
	ConfigableConstId_BattleReportWallTagCount = 384,
	[OriginalName("ConfigableConstId_BattleReportWallMaxChosenCount")]
	ConfigableConstId_BattleReportWallMaxChosenCount = 385,
	[OriginalName("ConfigableConstId_PlayOffPushSendBeforeTime")]
	ConfigableConstId_PlayOffPushSendBeforeTime = 386,
	[OriginalName("ConfigableConstId_ArenaBattleInviteBanPickInputTimeOut")]
	ConfigableConstId_ArenaBattleInviteBanPickInputTimeOut = 387,
	[OriginalName("ConfigableConstId_ArenaBattleInviteBanPickPublicInputTimeOut")]
	ConfigableConstId_ArenaBattleInviteBanPickPublicInputTimeOut = 388,
	[OriginalName("ConfigableConstId_ArenaBattleInviteControllerInputTimeOut")]
	ConfigableConstId_ArenaBattleInviteControllerInputTimeOut = 389,
	[OriginalName("ConfigableConstId_ArenaBattleInviteControllerPublicInputTimeOut")]
	ConfigableConstId_ArenaBattleInviteControllerPublicInputTimeOut = 390,
	[OriginalName("ConfigableConstId_GuildTalentDonateCurrencyType")]
	ConfigableConstId_GuildTalentDonateCurrencyType = 391,
	[OriginalName("ConfigableConstId_GuildTalentDonateCurrencyCount")]
	ConfigableConstId_GuildTalentDonateCurrencyCount = 392,
	[OriginalName("ConfigableConstId_GuildTalentDonateCurrencyGetExperience")]
	ConfigableConstId_GuildTalentDonateCurrencyGetExperience = 393,
	[OriginalName("ConfigableConstId_GuildTalentDonateCurrencyWeekTimes")]
	ConfigableConstId_GuildTalentDonateCurrencyWeekTimes = 394,
	[OriginalName("ConfigableConstId_GuildTalentDonateItemWeekTimes")]
	ConfigableConstId_GuildTalentDonateItemWeekTimes = 395,
	[OriginalName("ConfigableConstId_GuildMaxTeam")]
	ConfigableConstId_GuildMaxTeam = 396,
	[OriginalName("ConfigableConstId_GuildMaxTeamMember")]
	ConfigableConstId_GuildMaxTeamMember = 397,
	[OriginalName("ConfigableConstId_GuildBattleGuildCountPerGroup")]
	ConfigableConstId_GuildBattleGuildCountPerGroup = 398,
	[OriginalName("ConfigableConstId_GuildBattleDefFormationCount")]
	ConfigableConstId_GuildBattleDefFormationCount = 399,
	[OriginalName("ConfigableConstId_GuildBattleDefFormationCrystalCount")]
	ConfigableConstId_GuildBattleDefFormationCrystalCount = 400,
	[OriginalName("ConfigableConstId_GuildBattleDefFormationCrystalHpRecoverPercent")]
	ConfigableConstId_GuildBattleDefFormationCrystalHpRecoverPercent = 401,
	[OriginalName("ConfigableConstId_GuildBattleDefFormationCharCountPerCrystal")]
	ConfigableConstId_GuildBattleDefFormationCharCountPerCrystal = 402,
	[OriginalName("ConfigableConstId_GuildBattleDefFormationTotalCharCountPerFormation")]
	ConfigableConstId_GuildBattleDefFormationTotalCharCountPerFormation = 403,
	[OriginalName("ConfigableConstId_GuildBattleCalculateBattlePowerPlayerCount")]
	ConfigableConstId_GuildBattleCalculateBattlePowerPlayerCount = 404,
	[OriginalName("ConfigableConstId_GuildBattleDefendHighScore")]
	ConfigableConstId_GuildBattleDefendHighScore = 405,
	[OriginalName("ConfigableConstId_GuildBattleAttackBattleExpireSeconds")]
	ConfigableConstId_GuildBattleAttackBattleExpireSeconds = 406,
	[OriginalName("ConfigableConstId_GuildBattleAttackBattleExpireRedundantSeconds")]
	ConfigableConstId_GuildBattleAttackBattleExpireRedundantSeconds = 407,
	[OriginalName("ConfigableConstId_GuildBattleAttackBattleForbidStartSeconds")]
	ConfigableConstId_GuildBattleAttackBattleForbidStartSeconds = 408,
	[OriginalName("ConfigableConstId_GuildBattleRobotAddScoreIntervalSeconds")]
	ConfigableConstId_GuildBattleRobotAddScoreIntervalSeconds = 409,
	[OriginalName("ConfigableConstId_GuildBattleGetRewardFinishBattleCountLimit")]
	ConfigableConstId_GuildBattleGetRewardFinishBattleCountLimit = 410,
	[OriginalName("ConfigableConstId_GuildBattleGetRewardScoreLimit")]
	ConfigableConstId_GuildBattleGetRewardScoreLimit = 411,
	[OriginalName("ConfigableConstId_GuildBattleDeployBattleSceneId")]
	ConfigableConstId_GuildBattleDeployBattleSceneId = 412,
	[OriginalName("ConfigableConstId_GuildBattleChariotShow1")]
	ConfigableConstId_GuildBattleChariotShow1 = 413,
	[OriginalName("ConfigableConstId_GuildBattleChariotShow2")]
	ConfigableConstId_GuildBattleChariotShow2 = 414,
	[OriginalName("ConfigableConstId_GuildBattleChariotShow3")]
	ConfigableConstId_GuildBattleChariotShow3 = 415,
	[OriginalName("ConfigableConstId_GuildBattleChariotShow4")]
	ConfigableConstId_GuildBattleChariotShow4 = 416,
	[OriginalName("ConfigableConstId_GuildBattleChariotShow5")]
	ConfigableConstId_GuildBattleChariotShow5 = 417,
	[OriginalName("ConfigableConstId_GuildBattleRaceDistance")]
	ConfigableConstId_GuildBattleRaceDistance = 418,
	[OriginalName("ConfigableConstId_GuildBattleScoreShowItem")]
	ConfigableConstId_GuildBattleScoreShowItem = 419,
	[OriginalName("ConfigableConstId_GuildDeploySceneCameraDefaultPosX")]
	ConfigableConstId_GuildDeploySceneCameraDefaultPosX = 420,
	[OriginalName("ConfigableConstId_GuildDeploySceneCameraDefaultPosY")]
	ConfigableConstId_GuildDeploySceneCameraDefaultPosY = 421,
	[OriginalName("ConfigableConstId_GuildBattleCancelAutoApplySeasonCount")]
	ConfigableConstId_GuildBattleCancelAutoApplySeasonCount = 422,
	[OriginalName("ConfigableConstId_GuildBattleCancelAutoApplyFinishBattleCount")]
	ConfigableConstId_GuildBattleCancelAutoApplyFinishBattleCount = 423,
	[OriginalName("ConfigableConstId_Time_DecideFirstHand")]
	ConfigableConstId_Time_DecideFirstHand = 424,
	[OriginalName("ConfigableConstId_Time_AdjustHero")]
	ConfigableConstId_Time_AdjustHero = 425,
	[OriginalName("ConfigableConstId_Time_BanPick")]
	ConfigableConstId_Time_BanPick = 426,
	[OriginalName("ConfigableConstId_PlayOffPushSendBeforeTime_ForPlayer")]
	ConfigableConstId_PlayOffPushSendBeforeTime_ForPlayer = 427,
	[OriginalName("ConfigableConstId_BattleReportWallDailyStartTime")]
	ConfigableConstId_BattleReportWallDailyStartTime = 428,
	[OriginalName("ConfigableConstId_BattleReportWallDailyEndTime")]
	ConfigableConstId_BattleReportWallDailyEndTime = 429,
	[OriginalName("ConfigableConstId_BattleReportWallDailyIntervalTime")]
	ConfigableConstId_BattleReportWallDailyIntervalTime = 430,
	[OriginalName("ConfigableConstId_BattleReportWallRecommendWatchCoe")]
	ConfigableConstId_BattleReportWallRecommendWatchCoe = 431,
	[OriginalName("ConfigableConstId_BattleReportWallRecommendThumbCoe")]
	ConfigableConstId_BattleReportWallRecommendThumbCoe = 432,
	[OriginalName("ConfigableConstId_BattleReportWallRecommendMonCoe")]
	ConfigableConstId_BattleReportWallRecommendMonCoe = 433,
	[OriginalName("ConfigableConstId_BattleReportWallRecommendTuesCoe")]
	ConfigableConstId_BattleReportWallRecommendTuesCoe = 434,
	[OriginalName("ConfigableConstId_BattleReportWallRecommendWedCoe")]
	ConfigableConstId_BattleReportWallRecommendWedCoe = 435,
	[OriginalName("ConfigableConstId_BattleReportWallRecommendThurCoe")]
	ConfigableConstId_BattleReportWallRecommendThurCoe = 436,
	[OriginalName("ConfigableConstId_BattleReportWallRecommendFriCoe")]
	ConfigableConstId_BattleReportWallRecommendFriCoe = 437,
	[OriginalName("ConfigableConstId_BattleReportWallRecommendSatCoe")]
	ConfigableConstId_BattleReportWallRecommendSatCoe = 438,
	[OriginalName("ConfigableConstId_BattleReportWallRecommendSunCoe")]
	ConfigableConstId_BattleReportWallRecommendSunCoe = 439,
	[OriginalName("ConfigableConstId_PeakArenaAdjustHeroResultAutoShowTime")]
	ConfigableConstId_PeakArenaAdjustHeroResultAutoShowTime = 440,
	[OriginalName("ConfigableConstId_ArenaCirculationStartTime")]
	ConfigableConstId_ArenaCirculationStartTime = 441,
	[OriginalName("ConfigableConstId_ArenaCirculationDurationTime")]
	ConfigableConstId_ArenaCirculationDurationTime = 442,
	[OriginalName("ConfigableConstId_ArenaCirculationID")]
	ConfigableConstId_ArenaCirculationID = 443,
	[OriginalName("ConfigableConstId_BattleReportWallAttackerNameRandomSeed")]
	ConfigableConstId_BattleReportWallAttackerNameRandomSeed = 444,
	[OriginalName("ConfigableConstId_BattleReportWallDefenderNameRandomSeed")]
	ConfigableConstId_BattleReportWallDefenderNameRandomSeed = 445,
	[OriginalName("ConfigableConstId_BattleReportWallDailyIntervalMaxRefreshNumber")]
	ConfigableConstId_BattleReportWallDailyIntervalMaxRefreshNumber = 446,
	[OriginalName("ConfigableConstId_BattleReportWallDailyMaxShowNumber")]
	ConfigableConstId_BattleReportWallDailyMaxShowNumber = 447,
	[OriginalName("ConfigableConstId_BattleReportWallDailyMaxShowTabNumber")]
	ConfigableConstId_BattleReportWallDailyMaxShowTabNumber = 448,
	[OriginalName("ConfigableConstId_BattleReportWallWeeklySelectRank")]
	ConfigableConstId_BattleReportWallWeeklySelectRank = 449,
	[OriginalName("ConfigableConstId_BattleReportWallWeeklySelectDailyRank")]
	ConfigableConstId_BattleReportWallWeeklySelectDailyRank = 450,
	[OriginalName("ConfigableConstId_BattleReportWallWeeklyMaxShowNumber")]
	ConfigableConstId_BattleReportWallWeeklyMaxShowNumber = 451,
	[OriginalName("ConfigableConstId_BattleReportWallMaxDanmakuEntryLength")]
	ConfigableConstId_BattleReportWallMaxDanmakuEntryLength = 452,
	[OriginalName("ConfigableConstId_BattleReportWallMaxEntryNumsPerTurn")]
	ConfigableConstId_BattleReportWallMaxEntryNumsPerTurn = 453,
	[OriginalName("ConfigableConstId_BattleReportWallMaxLikeCount")]
	ConfigableConstId_BattleReportWallMaxLikeCount = 454,
	[OriginalName("ConfigableConstId_BattleReportWallMaxViewCount")]
	ConfigableConstId_BattleReportWallMaxViewCount = 455,
	[OriginalName("ConfigableConstId_BattleReportWallLikeIncreasingLower")]
	ConfigableConstId_BattleReportWallLikeIncreasingLower = 456,
	[OriginalName("ConfigableConstId_BattleReportWallLikeIncreasingUpper")]
	ConfigableConstId_BattleReportWallLikeIncreasingUpper = 457,
	[OriginalName("ConfigableConstId_UserGuideIDShizhixi")]
	ConfigableConstId_UserGuideIDShizhixi = 458,
	[OriginalName("ConfigableConstId_UserGuideIDYiwen")]
	ConfigableConstId_UserGuideIDYiwen = 459,
	[OriginalName("ConfigableConstId_UserGuideIDJiuyu")]
	ConfigableConstId_UserGuideIDJiuyu = 460,
	[OriginalName("ConfigableConstId_UserGuideIDZhuluzhengfeng")]
	ConfigableConstId_UserGuideIDZhuluzhengfeng = 461,
	[OriginalName("ConfigableConstId_UserGuideIDHuanjing")]
	ConfigableConstId_UserGuideIDHuanjing = 462,
	[OriginalName("ConfigableConstId_MaxDelegateMissionRewardCount")]
	ConfigableConstId_MaxDelegateMissionRewardCount = 463,
	[OriginalName("ConfigableConstId_HomeTravelMaxCount")]
	ConfigableConstId_HomeTravelMaxCount = 464,
	[OriginalName("ConfigableConstId_HomeTravelCharacterLevelLimit")]
	ConfigableConstId_HomeTravelCharacterLevelLimit = 465,
	[OriginalName("ConfigableConstId_HomeTravelHistoryCountLimit")]
	ConfigableConstId_HomeTravelHistoryCountLimit = 466,
	[OriginalName("ConfigableConstId_MaxDelegateMissionAddSlotCount")]
	ConfigableConstId_MaxDelegateMissionAddSlotCount = 467,
	[OriginalName("ConfigableConstId_PeakArenaPunishTime")]
	ConfigableConstId_PeakArenaPunishTime = 468,
	[OriginalName("ConfigableConstId_PeakArenaPunishCountTimer")]
	ConfigableConstId_PeakArenaPunishCountTimer = 469,
	[OriginalName("ConfigableConstId_PeakArenaPunishAggregateTimer")]
	ConfigableConstId_PeakArenaPunishAggregateTimer = 470,
	[OriginalName("ConfigableConstId_HomeTipBubbleDefault")]
	ConfigableConstId_HomeTipBubbleDefault = 471,
	[OriginalName("ConfigableConstId_HomeFlowerBubbleImg")]
	ConfigableConstId_HomeFlowerBubbleImg = 472,
	[OriginalName("ConfigableConstId_PeakArenaStakeItemId")]
	ConfigableConstId_PeakArenaStakeItemId = 473,
	[OriginalName("ConfigableConstId_PeakArenaStakeMailingTime")]
	ConfigableConstId_PeakArenaStakeMailingTime = 474,
	[OriginalName("ConfigableConstId_PeakArenaStakeStartTime")]
	ConfigableConstId_PeakArenaStakeStartTime = 475,
	[OriginalName("ConfigableConstId_PeakArenaStakeEndTime")]
	ConfigableConstId_PeakArenaStakeEndTime = 476,
	[OriginalName("ConfigableConstId_PeakArenaStakeExchangeTime")]
	ConfigableConstId_PeakArenaStakeExchangeTime = 477,
	[OriginalName("ConfigableConstId_PeakArenaStakeMailingCount")]
	ConfigableConstId_PeakArenaStakeMailingCount = 478,
	[OriginalName("ConfigableConstId_PeakArenaStakeItemToGold")]
	ConfigableConstId_PeakArenaStakeItemToGold = 479,
	[OriginalName("ConfigableConstId_PeakArenaStakeCountPerPurchase")]
	ConfigableConstId_PeakArenaStakeCountPerPurchase = 480,
	[OriginalName("ConfigableConstId_PeakArenaStakeMaxPurchaseCount")]
	ConfigableConstId_PeakArenaStakeMaxPurchaseCount = 481,
	[OriginalName("ConfigableConstId_PeakArenaStakeMaxCountPerDay")]
	ConfigableConstId_PeakArenaStakeMaxCountPerDay = 482,
	[OriginalName("ConfigableConstId_PeakArenaStakeStartRound")]
	ConfigableConstId_PeakArenaStakeStartRound = 483,
	[OriginalName("ConfigableConstId_GuildBattleCurrencyItemID")]
	ConfigableConstId_GuildBattleCurrencyItemID = 484,
	[OriginalName("ConfigableConstId_OmnipotentExchangeStoreID")]
	ConfigableConstId_OmnipotentExchangeStoreID = 485,
	[OriginalName("ConfigableConstId_PeakArenaStakeMaillingId")]
	ConfigableConstId_PeakArenaStakeMaillingId = 486,
	[OriginalName("ConfigableConstId_PeakArenaStakeWinMailingId")]
	ConfigableConstId_PeakArenaStakeWinMailingId = 487,
	[OriginalName("ConfigableConstId_PeakArenaStakeLoseMailingId")]
	ConfigableConstId_PeakArenaStakeLoseMailingId = 488,
	[OriginalName("ConfigableConstId_ClimbTowerBattleGotTalentPoints")]
	ConfigableConstId_ClimbTowerBattleGotTalentPoints = 489,
	[OriginalName("ConfigableConstId_ClimbTowerTotalTalentPoints")]
	ConfigableConstId_ClimbTowerTotalTalentPoints = 490,
	[OriginalName("ConfigableConstId_HomeTravelCompleteNoteExceptCount")]
	ConfigableConstId_HomeTravelCompleteNoteExceptCount = 491,
	[OriginalName("ConfigableConstId_HomeTravelCompleteNoteId")]
	ConfigableConstId_HomeTravelCompleteNoteId = 492,
	[OriginalName("ConfigableConstId_ClimbTowerMaxLimitatorsCount")]
	ConfigableConstId_ClimbTowerMaxLimitatorsCount = 493,
	[OriginalName("ConfigableConstId_ClimbTowerHideDescDifficulty")]
	ConfigableConstId_ClimbTowerHideDescDifficulty = 494,
	[OriginalName("ConfigableConstId_ClimbTowerTalentItemID")]
	ConfigableConstId_ClimbTowerTalentItemID = 495,
	[OriginalName("ConfigableConstId_GuildBattleRemindMailID")]
	ConfigableConstId_GuildBattleRemindMailID = 496,
	[OriginalName("ConfigableConstId_HomeSceneObjectRandGiftCount")]
	ConfigableConstId_HomeSceneObjectRandGiftCount = 497,
	[OriginalName("ConfigableConstId_HomeTimeLine")]
	ConfigableConstId_HomeTimeLine = 498,
	[OriginalName("ConfigableConstId_HomeIntroPV")]
	ConfigableConstId_HomeIntroPV = 499,
	[OriginalName("ConfigableConstId_HomeBuildUpgradeTime")]
	ConfigableConstId_HomeBuildUpgradeTime = 500,
	[OriginalName("ConfigableConstId_HomeBuildUpgradeEffId")]
	ConfigableConstId_HomeBuildUpgradeEffId = 501,
	[OriginalName("ConfigableConstId_PeakArenaStakeAbadonMailingId")]
	ConfigableConstId_PeakArenaStakeAbadonMailingId = 502,
	[OriginalName("ConfigableConstId_HomeDailyMissionCountLimit")]
	ConfigableConstId_HomeDailyMissionCountLimit = 503,
	[OriginalName("ConfigableConstId_HomeGiveGiftCountLimit")]
	ConfigableConstId_HomeGiveGiftCountLimit = 504,
	[OriginalName("ConfigableConstId_HomeTravelTimeCoe1")]
	ConfigableConstId_HomeTravelTimeCoe1 = 505,
	[OriginalName("ConfigableConstId_HomeTravelTimeCoe2")]
	ConfigableConstId_HomeTravelTimeCoe2 = 506,
	[OriginalName("ConfigableConstId_HomeTravelTimeCoe3")]
	ConfigableConstId_HomeTravelTimeCoe3 = 507,
	[OriginalName("ConfigableConstId_HomeGiftEffId")]
	ConfigableConstId_HomeGiftEffId = 508,
	[OriginalName("ConfigableConstId_HomeCookingDelicousDailyLimit")]
	ConfigableConstId_HomeCookingDelicousDailyLimit = 509,
	[OriginalName("ConfigableConstId_BaoQingTianFirstWayPointId")]
	ConfigableConstId_BaoQingTianFirstWayPointId = 510,
	[OriginalName("ConfigableConstId_CookingGameCDTime")]
	ConfigableConstId_CookingGameCDTime = 511,
	[OriginalName("ConfigableConstId_InnerForcePointMax")]
	ConfigableConstId_InnerForcePointMax = 512,
	[OriginalName("ConfigableConstId_CliqueChallengeSweepTimesDailyLimit")]
	ConfigableConstId_CliqueChallengeSweepTimesDailyLimit = 513,
	[OriginalName("ConfigableConstId_CliqueChallengeWinTimesDailyLimit")]
	ConfigableConstId_CliqueChallengeWinTimesDailyLimit = 514,
	[OriginalName("ConfigableConstId_InnerForceRefinedAnyPropertiesGuaranteeCount")]
	ConfigableConstId_InnerForceRefinedAnyPropertiesGuaranteeCount = 515,
	[OriginalName("ConfigableConstId_CommonCharacterFragItemId")]
	ConfigableConstId_CommonCharacterFragItemId = 516,
	[OriginalName("ConfigableConstId_CliqueAccumulateSweepRewardTimes")]
	ConfigableConstId_CliqueAccumulateSweepRewardTimes = 517,
	[OriginalName("ConfigableConstId_CliqueAccumulateSweepRewardDropId")]
	ConfigableConstId_CliqueAccumulateSweepRewardDropId = 518,
	[OriginalName("ConfigableConstId_CliqueChallengePVID")]
	ConfigableConstId_CliqueChallengePVID = 519,
	[OriginalName("ConfigableConstId_CliqueChallengeEventEditTimesWeeklyLimit")]
	ConfigableConstId_CliqueChallengeEventEditTimesWeeklyLimit = 520,
	[OriginalName("ConfigableConstId_GreenSnakeSpeicalNode1")]
	ConfigableConstId_GreenSnakeSpeicalNode1 = 521,
	[OriginalName("ConfigableConstId_GreenSnakeSpeicalNode2")]
	ConfigableConstId_GreenSnakeSpeicalNode2 = 522,
	[OriginalName("ConfigableConstId_GreenSnakeShowEffNode")]
	ConfigableConstId_GreenSnakeShowEffNode = 523,
	[OriginalName("ConfigableConstId_CatPickUpMainLayerResPath")]
	ConfigableConstId_CatPickUpMainLayerResPath = 524,
	[OriginalName("ConfigableConstId_RechargeSignMaxDay")]
	ConfigableConstId_RechargeSignMaxDay = 525,
	[OriginalName("ConfigableConstId_ArenaSweepDailyMaxCount")]
	ConfigableConstId_ArenaSweepDailyMaxCount = 526,
	[OriginalName("ConfigableConstId_OnlyForwardBackwardDefaultLimitEfxId")]
	ConfigableConstId_OnlyForwardBackwardDefaultLimitEfxId = 527,
	[OriginalName("ConfigableConstId_PlayerSettingGlobalSpeedUp")]
	ConfigableConstId_PlayerSettingGlobalSpeedUp = 528,
	[OriginalName("ConfigableConstId_TianDiZhanJiPlayerMoveSpeed")]
	ConfigableConstId_TianDiZhanJiPlayerMoveSpeed = 529,
	[OriginalName("ConfigableConstId_NoviceLevelMissionDuration")]
	ConfigableConstId_NoviceLevelMissionDuration = 530,
	[OriginalName("ConfigableConstId_NoviceLevelMissionRewardMailId")]
	ConfigableConstId_NoviceLevelMissionRewardMailId = 531,
	[OriginalName("ConfigableConstId_FriendAssistanceSettingLimit")]
	ConfigableConstId_FriendAssistanceSettingLimit = 532,
	[OriginalName("ConfigableConstId_FriendAssistanceListNumLimit")]
	ConfigableConstId_FriendAssistanceListNumLimit = 533,
	[OriginalName("ConfigableConstId_FriendAssistanceListFriendNum")]
	ConfigableConstId_FriendAssistanceListFriendNum = 534,
	[OriginalName("ConfigableConstId_FriendAssistanceListFriendHighForceNum")]
	ConfigableConstId_FriendAssistanceListFriendHighForceNum = 535,
	[OriginalName("ConfigableConstId_FriendAssistanceListRecommendedLevelAdd")]
	ConfigableConstId_FriendAssistanceListRecommendedLevelAdd = 536,
	[OriginalName("ConfigableConstId_FriendAssistanceFriendUsageLimit")]
	ConfigableConstId_FriendAssistanceFriendUsageLimit = 537,
	[OriginalName("ConfigableConstId_FriendAssistanceFriendPlayerUsageLimit")]
	ConfigableConstId_FriendAssistanceFriendPlayerUsageLimit = 538,
	[OriginalName("ConfigableConstId_FriendAssistanceFriendRefreshInterval")]
	ConfigableConstId_FriendAssistanceFriendRefreshInterval = 539,
	[OriginalName("ConfigableConstId_FriendAssistanceSelfRewardWithFriend")]
	ConfigableConstId_FriendAssistanceSelfRewardWithFriend = 540,
	[OriginalName("ConfigableConstId_FriendAssistanceSelfRewardWithStranger")]
	ConfigableConstId_FriendAssistanceSelfRewardWithStranger = 541,
	[OriginalName("ConfigableConstId_FriendAssistanceFriendReward")]
	ConfigableConstId_FriendAssistanceFriendReward = 542,
	[OriginalName("ConfigableConstId_FriendAssistanceStrangerReward")]
	ConfigableConstId_FriendAssistanceStrangerReward = 543,
	[OriginalName("ConfigableConstId_DefaultNameplate")]
	ConfigableConstId_DefaultNameplate = 544,
	[OriginalName("ConfigableConstId_BadgeEquipLimit")]
	ConfigableConstId_BadgeEquipLimit = 545,
	[OriginalName("ConfigableConstId_NoviceSpeedBattleBufId")]
	ConfigableConstId_NoviceSpeedBattleBufId = 546,
	[OriginalName("ConfigableConstId_CourseLimit")]
	ConfigableConstId_CourseLimit = 547,
	[OriginalName("ConfigableConstId_CourseMonthPart")]
	ConfigableConstId_CourseMonthPart = 548,
	[OriginalName("ConfigableConstId_TearlessGateShopCurrency")]
	ConfigableConstId_TearlessGateShopCurrency = 549,
	[OriginalName("ConfigableConstId_TearlessGateWeeklyPoint")]
	ConfigableConstId_TearlessGateWeeklyPoint = 550,
	[OriginalName("ConfigableConstId_TearlessGateFishCoin")]
	ConfigableConstId_TearlessGateFishCoin = 551,
	[OriginalName("ConfigableConstId_TearlessGateTalentMaterial")]
	ConfigableConstId_TearlessGateTalentMaterial = 552,
	[OriginalName("ConfigableConstId_TearlessGateRestrainedMult")]
	ConfigableConstId_TearlessGateRestrainedMult = 553,
	[OriginalName("ConfigableConstId_TearlessGateBeRestrainedMult")]
	ConfigableConstId_TearlessGateBeRestrainedMult = 554,
	[OriginalName("ConfigableConstId_TearlessGateFatigueValueChg")]
	ConfigableConstId_TearlessGateFatigueValueChg = 555,
	[OriginalName("ConfigableConstId_TearlessGateWeeklyRewardRuleGroup")]
	ConfigableConstId_TearlessGateWeeklyRewardRuleGroup = 556,
	[OriginalName("ConfigableConstId_LostRewardRetrievalMaxDayCount")]
	ConfigableConstId_LostRewardRetrievalMaxDayCount = 557,
	[OriginalName("ConfigableConstId_LostRewardRetrievalExpireHour")]
	ConfigableConstId_LostRewardRetrievalExpireHour = 558,
	[OriginalName("ConfigableConstId_LostRewardRetrievalTriggerPlayerLevel")]
	ConfigableConstId_LostRewardRetrievalTriggerPlayerLevel = 559,
	[OriginalName("ConfigableConstId_LostRewardRetrievalTriggerLostHour")]
	ConfigableConstId_LostRewardRetrievalTriggerLostHour = 560,
	[OriginalName("ConfigableConstId_DunHuangDrawTimeLimit")]
	ConfigableConstId_DunHuangDrawTimeLimit = 561,
	[OriginalName("ConfigableConstId_DunHuangDrawTimeOnce")]
	ConfigableConstId_DunHuangDrawTimeOnce = 562,
	[OriginalName("ConfigableConstId_RecycleCharacterFootprintGetItemId")]
	ConfigableConstId_RecycleCharacterFootprintGetItemId = 563,
	[OriginalName("ConfigableConstId_RecycleCharacterFootprintGetItemCount")]
	ConfigableConstId_RecycleCharacterFootprintGetItemCount = 564,
	[OriginalName("ConfigableConstId_DunHuangStageListBGDrawTimeLimit")]
	ConfigableConstId_DunHuangStageListBGDrawTimeLimit = 565,
	[OriginalName("ConfigableConstId_DunHuangStageListBGDrawTimeOnce")]
	ConfigableConstId_DunHuangStageListBGDrawTimeOnce = 566,
	[OriginalName("ConfigableConstId_OneKeyCompletionItemId1")]
	ConfigableConstId_OneKeyCompletionItemId1 = 567,
	[OriginalName("ConfigableConstId_OneKeyCompletionItemId2")]
	ConfigableConstId_OneKeyCompletionItemId2 = 568,
	[OriginalName("ConfigableConstId_OneKeyCompletionItemId3")]
	ConfigableConstId_OneKeyCompletionItemId3 = 569,
	[OriginalName("ConfigableConstId_DunHuangDrawMoveEffectiveLength")]
	ConfigableConstId_DunHuangDrawMoveEffectiveLength = 570,
	[OriginalName("ConfigableConstId_DouJiangYuReActivityId")]
	ConfigableConstId_DouJiangYuReActivityId = 571,
	[OriginalName("ConfigableConstId_OneKeyCompletionItemId4")]
	ConfigableConstId_OneKeyCompletionItemId4 = 572,
	[OriginalName("ConfigableConstId_StarCrystalSparkleStepMax")]
	ConfigableConstId_StarCrystalSparkleStepMax = 573,
	[OriginalName("ConfigableConstId_FishKingLevelId")]
	ConfigableConstId_FishKingLevelId = 574,
	[OriginalName("ConfigableConstId_FishKingShowMinScore")]
	ConfigableConstId_FishKingShowMinScore = 575,
	[OriginalName("ConfigableConstId_FishKingShowMaxScore")]
	ConfigableConstId_FishKingShowMaxScore = 576,
	[OriginalName("ConfigableConstId_FishMaxScore")]
	ConfigableConstId_FishMaxScore = 577,
	[OriginalName("ConfigableConstId_FishMaxFishCount")]
	ConfigableConstId_FishMaxFishCount = 578,
	[OriginalName("ConfigableConstId_FaBaoPublicCoolDown")]
	ConfigableConstId_FaBaoPublicCoolDown = 579,
	[OriginalName("ConfigableConstId_FaBaoEnergyPoolMaxBase")]
	ConfigableConstId_FaBaoEnergyPoolMaxBase = 580,
	[OriginalName("ConfigableConstId_FaBaoEnergyPoolInitBase")]
	ConfigableConstId_FaBaoEnergyPoolInitBase = 581,
	[OriginalName("ConfigableConstId_FaBaoEnergyRestoreBase")]
	ConfigableConstId_FaBaoEnergyRestoreBase = 582,
	[OriginalName("ConfigableConstId_FaBaoEnchantDivineWeaponLevel")]
	ConfigableConstId_FaBaoEnchantDivineWeaponLevel = 583,
	[OriginalName("ConfigableConstId_FaBaoMatPointId")]
	ConfigableConstId_FaBaoMatPointId = 584,
	[OriginalName("ConfigableConstId_FaBaoHpMax")]
	ConfigableConstId_FaBaoHpMax = 585,
	[OriginalName("ConfigableConstId_FaBaoPhysicAttackMax")]
	ConfigableConstId_FaBaoPhysicAttackMax = 586,
	[OriginalName("ConfigableConstId_FaBaoPhysicDefendMax")]
	ConfigableConstId_FaBaoPhysicDefendMax = 587,
	[OriginalName("ConfigableConstId_FaBaoMagicAttackMax")]
	ConfigableConstId_FaBaoMagicAttackMax = 588,
	[OriginalName("ConfigableConstId_FaBaoMagicDefendMax")]
	ConfigableConstId_FaBaoMagicDefendMax = 589,
	[OriginalName("ConfigableConstId_FaBaoCriticalMax")]
	ConfigableConstId_FaBaoCriticalMax = 590,
	[OriginalName("ConfigableConstId_CliqueChallengeCollectTimesDailyLimit")]
	ConfigableConstId_CliqueChallengeCollectTimesDailyLimit = 591,
	[OriginalName("ConfigableConstId_CliqueAccumulateCollectRewardTimes")]
	ConfigableConstId_CliqueAccumulateCollectRewardTimes = 592,
	[OriginalName("ConfigableConstId_CliqueAccumulateCollectRewardDropId")]
	ConfigableConstId_CliqueAccumulateCollectRewardDropId = 593,
	[OriginalName("ConfigableConstId_FaBaoVideo")]
	ConfigableConstId_FaBaoVideo = 594,
	[OriginalName("ConfigableConstId_PeakArenaProtectItemId")]
	ConfigableConstId_PeakArenaProtectItemId = 595,
	[OriginalName("ConfigableConstId_PlayOffBanPickInputTimeOut")]
	ConfigableConstId_PlayOffBanPickInputTimeOut = 596,
	[OriginalName("ConfigableConstId_PlayOffBanPickPublicInputTimeOut")]
	ConfigableConstId_PlayOffBanPickPublicInputTimeOut = 597,
	[OriginalName("ConfigableConstId_PlayOffPlayerControllerInputTimeOut")]
	ConfigableConstId_PlayOffPlayerControllerInputTimeOut = 598,
	[OriginalName("ConfigableConstId_PlayOffPlayerControllerPublicInputTimeOut")]
	ConfigableConstId_PlayOffPlayerControllerPublicInputTimeOut = 599,
	[OriginalName("ConfigableConstId_CliqueAccumulateCollectRewardShowDropId")]
	ConfigableConstId_CliqueAccumulateCollectRewardShowDropId = 600,
	[OriginalName("ConfigableConstId_LianYaoFireOverdoseTime")]
	ConfigableConstId_LianYaoFireOverdoseTime = 601,
	[OriginalName("ConfigableConstId_LianYaoSingleGameCD")]
	ConfigableConstId_LianYaoSingleGameCD = 602,
	[OriginalName("ConfigableConstId_CookingFoodCountLimit")]
	ConfigableConstId_CookingFoodCountLimit = 603,
	[OriginalName("ConfigableConstId_BackFlowHeadlinesItemCountLimit")]
	ConfigableConstId_BackFlowHeadlinesItemCountLimit = 604,
	[OriginalName("ConfigableConstId_BackFlowRecommendPowerActorCountMin")]
	ConfigableConstId_BackFlowRecommendPowerActorCountMin = 605,
	[OriginalName("ConfigableConstId_BackFlowRecommendPowerActorCountMax")]
	ConfigableConstId_BackFlowRecommendPowerActorCountMax = 606,
	[OriginalName("ConfigableConstId_TearlessGateGameFabaoCount")]
	ConfigableConstId_TearlessGateGameFabaoCount = 607,
	[OriginalName("ConfigableConstId_TearlessGateGameFaBaoEnergyMax")]
	ConfigableConstId_TearlessGateGameFaBaoEnergyMax = 608,
	[OriginalName("ConfigableConstId_LianYaoGuideInfoImage")]
	ConfigableConstId_LianYaoGuideInfoImage = 609,
	[OriginalName("ConfigableConstId_FaBaoCarryId")]
	ConfigableConstId_FaBaoCarryId = 610,
	[OriginalName("ConfigableConstId_FaBaoLinbaoDropId")]
	ConfigableConstId_FaBaoLinbaoDropId = 611,
	[OriginalName("ConfigableConstId_FaBaoLinbaoMaterialId")]
	ConfigableConstId_FaBaoLinbaoMaterialId = 612,
	[OriginalName("ConfigableConstId_FaBaoLinbaoPerExtractNum")]
	ConfigableConstId_FaBaoLinbaoPerExtractNum = 613,
	[OriginalName("ConfigableConstId_FaBaoLinbaoExtractMaxCount")]
	ConfigableConstId_FaBaoLinbaoExtractMaxCount = 614,
	[OriginalName("ConfigableConstId_MaxFishPerClick")]
	ConfigableConstId_MaxFishPerClick = 615,
	[OriginalName("ConfigableConstId_StarCrystalTreasureBoxItemIds")]
	ConfigableConstId_StarCrystalTreasureBoxItemIds = 616,
	[OriginalName("ConfigableConstId_TearlessGateBufSilencedTagBufId")]
	ConfigableConstId_TearlessGateBufSilencedTagBufId = 617,
	[OriginalName("ConfigableConstId_LostRewardRetrievalTriggerLostHour2")]
	ConfigableConstId_LostRewardRetrievalTriggerLostHour2 = 618,
	[OriginalName("ConfigableConstId_TearlessGateGameInitFaBaoEnergy")]
	ConfigableConstId_TearlessGateGameInitFaBaoEnergy = 619,
	[OriginalName("ConfigableConstId_PeakArenaProtectItemMaxUseCount")]
	ConfigableConstId_PeakArenaProtectItemMaxUseCount = 620,
	[OriginalName("ConfigableConstId_PeakArenaStakeSingleAbadonMailingId")]
	ConfigableConstId_PeakArenaStakeSingleAbadonMailingId = 621,
	[OriginalName("ConfigableConstId_SBSectChallengeRestoreEveryDay")]
	ConfigableConstId_SBSectChallengeRestoreEveryDay = 622,
	[OriginalName("ConfigableConstId_SBSectChallengeMax")]
	ConfigableConstId_SBSectChallengeMax = 623,
	[OriginalName("ConfigableConstId_SBSectSeasonForceInitVal")]
	ConfigableConstId_SBSectSeasonForceInitVal = 624,
	[OriginalName("ConfigableConstId_SBSectWeekRewardBegin")]
	ConfigableConstId_SBSectWeekRewardBegin = 625,
	[OriginalName("ConfigableConstId_SBSectSeasonLeadBoardShowMax")]
	ConfigableConstId_SBSectSeasonLeadBoardShowMax = 626,
	[OriginalName("ConfigableConstId_SBSectMatchLoopMax")]
	ConfigableConstId_SBSectMatchLoopMax = 627,
	[OriginalName("ConfigableConstId_SBSectKillCharReputation")]
	ConfigableConstId_SBSectKillCharReputation = 628,
	[OriginalName("ConfigableConstId_SBSectBattleWinReputation")]
	ConfigableConstId_SBSectBattleWinReputation = 629,
	[OriginalName("ConfigableConstId_SBSectBattleFailReputation")]
	ConfigableConstId_SBSectBattleFailReputation = 630,
	[OriginalName("ConfigableConstId_SBSectBattleChallengeTime")]
	ConfigableConstId_SBSectBattleChallengeTime = 631,
	[OriginalName("ConfigableConstId_SBSectSettleMaxForce")]
	ConfigableConstId_SBSectSettleMaxForce = 632,
	[OriginalName("ConfigableConstId_SBSectSettleMinForce")]
	ConfigableConstId_SBSectSettleMinForce = 633,
	[OriginalName("ConfigableConstId_SBSectSettleParam")]
	ConfigableConstId_SBSectSettleParam = 634,
	[OriginalName("ConfigableConstId_SBSectHuanShouPrefabSlotCount")]
	ConfigableConstId_SBSectHuanShouPrefabSlotCount = 635,
	[OriginalName("ConfigableConstId_SBSectHuanShouCrystalPlanIdMax")]
	ConfigableConstId_SBSectHuanShouCrystalPlanIdMax = 636,
	[OriginalName("ConfigableConstId_SBSectHuanShouNameMaxLength")]
	ConfigableConstId_SBSectHuanShouNameMaxLength = 637,
	[OriginalName("ConfigableConstId_SBSectHuanShouResourceProduceSeconds")]
	ConfigableConstId_SBSectHuanShouResourceProduceSeconds = 638,
	[OriginalName("ConfigableConstId_SBSectHuanShouDailyPrayTime")]
	ConfigableConstId_SBSectHuanShouDailyPrayTime = 639,
	[OriginalName("ConfigableConstId_SBSectHuanShouSavePeriod")]
	ConfigableConstId_SBSectHuanShouSavePeriod = 640,
	[OriginalName("ConfigableConstId_SBSectGetRankListSize")]
	ConfigableConstId_SBSectGetRankListSize = 641,
	[OriginalName("ConfigableConstId_SmallBannerInterval")]
	ConfigableConstId_SmallBannerInterval = 642,
	[OriginalName("ConfigableConstId_SmallBannerDuration")]
	ConfigableConstId_SmallBannerDuration = 643,
	[OriginalName("ConfigableConstId_SBSectMatchConfirmSec")]
	ConfigableConstId_SBSectMatchConfirmSec = 644,
	[OriginalName("ConfigableConstId_SBSectRepeatMatchIgnoreTimes")]
	ConfigableConstId_SBSectRepeatMatchIgnoreTimes = 645,
	[OriginalName("ConfigableConstId_SBSectRepeatBattleIgnoreTimes")]
	ConfigableConstId_SBSectRepeatBattleIgnoreTimes = 646,
	[OriginalName("ConfigableConstId_SBSectChallengeCanGetMaxReputation")]
	ConfigableConstId_SBSectChallengeCanGetMaxReputation = 647,
	[OriginalName("ConfigableConstId_CliqueChallengeSweepTimesDailyRecoverCount")]
	ConfigableConstId_CliqueChallengeSweepTimesDailyRecoverCount = 648,
	[OriginalName("ConfigableConstId_CliqueChallengeCollectTimesDailyRecoverCount")]
	ConfigableConstId_CliqueChallengeCollectTimesDailyRecoverCount = 649,
	[OriginalName("ConfigableConstId_SBSectCityDefenceExportSaveTime")]
	ConfigableConstId_SBSectCityDefenceExportSaveTime = 650,
	[OriginalName("ConfigableConstId_WebSurveyIdWorld")]
	ConfigableConstId_WebSurveyIdWorld = 651,
	[OriginalName("ConfigableConstId_CliqueChallengeCollectTimesDailyLimit2")]
	ConfigableConstId_CliqueChallengeCollectTimesDailyLimit2 = 652,
	[OriginalName("ConfigableConstId_SBSectCityReportDailySharedLimit")]
	ConfigableConstId_SBSectCityReportDailySharedLimit = 653,
	[OriginalName("ConfigableConstId_SBSectChallengeInit")]
	ConfigableConstId_SBSectChallengeInit = 654,
	[OriginalName("ConfigableConstId_SBSectHuanShouNameMinLength")]
	ConfigableConstId_SBSectHuanShouNameMinLength = 655,
	[OriginalName("ConfigableConstId_SBSectHuanShouCrystalFragId")]
	ConfigableConstId_SBSectHuanShouCrystalFragId = 658,
	[OriginalName("ConfigableConstId_XunTianJiActivityId")]
	ConfigableConstId_XunTianJiActivityId = 659,
	[OriginalName("ConfigableConstId_SBSectRankMatchNum")]
	ConfigableConstId_SBSectRankMatchNum = 660,
	[OriginalName("ConfigableConstId_SBSectMaxBattleTimes")]
	ConfigableConstId_SBSectMaxBattleTimes = 661,
	[OriginalName("ConfigableConstId_SBSectMaxMoraleForForceSettle")]
	ConfigableConstId_SBSectMaxMoraleForForceSettle = 662,
	[OriginalName("ConfigableConstId_SBSectHuanShouCrystalReforgeEvolveReq")]
	ConfigableConstId_SBSectHuanShouCrystalReforgeEvolveReq = 663,
	[OriginalName("ConfigableConstId_SBSectHuanShouCrystalMainBonus")]
	ConfigableConstId_SBSectHuanShouCrystalMainBonus = 664,
	[OriginalName("ConfigableConstId_SBSectHuanShouCrystalTipItemId")]
	ConfigableConstId_SBSectHuanShouCrystalTipItemId = 665,
	[OriginalName("ConfigableConstId_CliqueChallengeCollectTimesDailyRecoverCount2")]
	ConfigableConstId_CliqueChallengeCollectTimesDailyRecoverCount2 = 666,
	[OriginalName("ConfigableConstId_SBSectHuanShouCrystalSeasonRemoveItems")]
	ConfigableConstId_SBSectHuanShouCrystalSeasonRemoveItems = 667,
	[OriginalName("ConfigableConstId_MonthCardFreeSingleSelectExtraDropId")]
	ConfigableConstId_MonthCardFreeSingleSelectExtraDropId = 668,
	[OriginalName("ConfigableConstId_CardSkillPredictGridEffectFriend")]
	ConfigableConstId_CardSkillPredictGridEffectFriend = 669,
	[OriginalName("ConfigableConstId_CardSkillPredictGridEffectEnemy")]
	ConfigableConstId_CardSkillPredictGridEffectEnemy = 670,
	[OriginalName("ConfigableConstId_AppointMaxRound")]
	ConfigableConstId_AppointMaxRound = 671,
	[OriginalName("ConfigableConstId_AppointEnergyFishMaxAddCount")]
	ConfigableConstId_AppointEnergyFishMaxAddCount = 672,
	[OriginalName("ConfigableConstId_QuHaiActivityId")]
	ConfigableConstId_QuHaiActivityId = 673,
	[OriginalName("ConfigableConstId_MonsterHunheIcon")]
	ConfigableConstId_MonsterHunheIcon = 674,
	[OriginalName("ConfigableConstId_CallCard_Lan")]
	ConfigableConstId_CallCard_Lan = 675,
	[OriginalName("ConfigableConstId_CallCard_Hong")]
	ConfigableConstId_CallCard_Hong = 676,
	[OriginalName("ConfigableConstId_SoulFilterPlanMaxCount")]
	ConfigableConstId_SoulFilterPlanMaxCount = 677,
	[OriginalName("ConfigableConstId_SoulFilterPlanNameLength")]
	ConfigableConstId_SoulFilterPlanNameLength = 678,
	[OriginalName("ConfigableConstId_SoulFilterPlanMaxExportCount")]
	ConfigableConstId_SoulFilterPlanMaxExportCount = 679,
	[OriginalName("ConfigableConstId_PeakArenaPlayOffBanMatchTime")]
	ConfigableConstId_PeakArenaPlayOffBanMatchTime = 680,
	[OriginalName("ConfigableConstId_PeakArenaSkinUnlockItemRecycleMailBeforeTime")]
	ConfigableConstId_PeakArenaSkinUnlockItemRecycleMailBeforeTime = 681,
	[OriginalName("ConfigableConstId_PeakArenaSkinUnlockItemRecycleMailID")]
	ConfigableConstId_PeakArenaSkinUnlockItemRecycleMailID = 682,
	[OriginalName("ConfigableConstId_XiYouShowCloseId")]
	ConfigableConstId_XiYouShowCloseId = 683,
	[OriginalName("ConfigableConstId_XiYouShowCloseSpId")]
	ConfigableConstId_XiYouShowCloseSpId = 684,
	[OriginalName("ConfigableConstId_XiYouShowPv")]
	ConfigableConstId_XiYouShowPv = 685,
	[OriginalName("ConfigableConstId_XiYouShowBattleId")]
	ConfigableConstId_XiYouShowBattleId = 686,
	[OriginalName("ConfigableConstId_MountainSweepNeedHomeBuildingLevel")]
	ConfigableConstId_MountainSweepNeedHomeBuildingLevel = 687,
	[OriginalName("ConfigableConstId_MountainSweepNeedBattleTurnCount")]
	ConfigableConstId_MountainSweepNeedBattleTurnCount = 688,
	[OriginalName("ConfigableConstId_GuildBattleMaxSweepStorageCount")]
	ConfigableConstId_GuildBattleMaxSweepStorageCount = 689,
	[OriginalName("ConfigableConstId_GuildBattleSweepShowItem")]
	ConfigableConstId_GuildBattleSweepShowItem = 690,
	[OriginalName("ConfigableConstId_SouShenCardCurrency")]
	ConfigableConstId_SouShenCardCurrency = 691,
	[OriginalName("ConfigableConstId_SouShenDustCurrency")]
	ConfigableConstId_SouShenDustCurrency = 692,
	[OriginalName("ConfigableConstId_HomeAutoProductIntervalTime")]
	ConfigableConstId_HomeAutoProductIntervalTime = 693,
	[OriginalName("ConfigableConstId_HomeAutoFullHours")]
	ConfigableConstId_HomeAutoFullHours = 694,
	[OriginalName("ConfigableConstId_HomeAutoCharacterMissionIdForCity1")]
	ConfigableConstId_HomeAutoCharacterMissionIdForCity1 = 695,
	[OriginalName("ConfigableConstId_HomeAutoCharacterMissionIdForCity2")]
	ConfigableConstId_HomeAutoCharacterMissionIdForCity2 = 696,
	[OriginalName("ConfigableConstId_HomeAutoCharacterMissionIdForCity3")]
	ConfigableConstId_HomeAutoCharacterMissionIdForCity3 = 697,
	[OriginalName("ConfigableConstId_HomeAutoCharacterMissionIdForCity4")]
	ConfigableConstId_HomeAutoCharacterMissionIdForCity4 = 698,
	[OriginalName("ConfigableConstId_HomeAutoCharacterMissionIdForCity5")]
	ConfigableConstId_HomeAutoCharacterMissionIdForCity5 = 699,
	[OriginalName("ConfigableConstId_ResonanceMaterialItemId")]
	ConfigableConstId_ResonanceMaterialItemId = 700,
	[OriginalName("ConfigableConstId_RegretSelectDefault")]
	ConfigableConstId_RegretSelectDefault = 701,
	[OriginalName("ConfigableConstId_OneClickInnerForceRefinedPropertyIncreaseRatio")]
	ConfigableConstId_OneClickInnerForceRefinedPropertyIncreaseRatio = 702,
	[OriginalName("ConfigableConstId_HomeXianLinIgnoreId")]
	ConfigableConstId_HomeXianLinIgnoreId = 703,
	[OriginalName("ConfigableConstId_ULRGuideUnlockId")]
	ConfigableConstId_ULRGuideUnlockId = 704,
	[OriginalName("ConfigableConstId_NextInnerForceUnlockHeroCount")]
	ConfigableConstId_NextInnerForceUnlockHeroCount = 705,
	[OriginalName("ConfigableConstId_PeakArenaPlusMaxTeamMember")]
	ConfigableConstId_PeakArenaPlusMaxTeamMember = 706,
	[OriginalName("ConfigableConstId_CloudGalleryEventDialogId")]
	ConfigableConstId_CloudGalleryEventDialogId = 707,
	[OriginalName("ConfigableConstId_BattlePassMaxExpPerWeek")]
	ConfigableConstId_BattlePassMaxExpPerWeek = 708,
	[OriginalName("ConfigableConstId_HotSpringTowelWishTipIconPath")]
	ConfigableConstId_HotSpringTowelWishTipIconPath = 709,
	[OriginalName("ConfigableConstId_HotSpringZaoDouWishTipIconPath")]
	ConfigableConstId_HotSpringZaoDouWishTipIconPath = 710,
	[OriginalName("ConfigableConstId_HotSpringFlowerWishTipIconPath")]
	ConfigableConstId_HotSpringFlowerWishTipIconPath = 711,
	[OriginalName("ConfigableConstId_HotSpringLemonTealWishTipIconPath")]
	ConfigableConstId_HotSpringLemonTealWishTipIconPath = 712,
	[OriginalName("ConfigableConstId_HotSpringGreenTeaWishTipIconPath")]
	ConfigableConstId_HotSpringGreenTeaWishTipIconPath = 713,
	[OriginalName("ConfigableConstId_HotSpringFlowerTeaWishTipIconPath")]
	ConfigableConstId_HotSpringFlowerTeaWishTipIconPath = 714,
	[OriginalName("ConfigableConstId_HotSpringOolongTeaWishTipIconPath")]
	ConfigableConstId_HotSpringOolongTeaWishTipIconPath = 715,
	[OriginalName("ConfigableConstId_BillingVoucherSendEmailID")]
	ConfigableConstId_BillingVoucherSendEmailID = 716,
	[OriginalName("ConfigableConstId_YueLingFirstWayPointId")]
	ConfigableConstId_YueLingFirstWayPointId = 717,
	[OriginalName("ConfigableConstId_MonthCardArrestWarrantDailyTaskInc")]
	ConfigableConstId_MonthCardArrestWarrantDailyTaskInc = 718,
	[OriginalName("ConfigableConstId_LoginVideoForceChangeFlag")]
	ConfigableConstId_LoginVideoForceChangeFlag = 719,
	[OriginalName("ConfigableConstId_WorldRiftBattleTicketId")]
	ConfigableConstId_WorldRiftBattleTicketId = 720,
	[OriginalName("ConfigableConstId_StarArchTicketId")]
	ConfigableConstId_StarArchTicketId = 721,
	[OriginalName("ConfigableConstId_ComposeItemMax")]
	ConfigableConstId_ComposeItemMax = 722,
	[OriginalName("ConfigableConstId_BossChallengeExtFormationMax")]
	ConfigableConstId_BossChallengeExtFormationMax = 723,
	[OriginalName("ConfigableConstId_EnergyBoxRegainTimeInterval")]
	ConfigableConstId_EnergyBoxRegainTimeInterval = 724,
	[OriginalName("ConfigableConstId_AppointEnergyBoxMax")]
	ConfigableConstId_AppointEnergyBoxMax = 725,
	[OriginalName("ConfigableConstId_PvpYongBingHintMax")]
	ConfigableConstId_PvpYongBingHintMax = 726,
	[OriginalName("ConfigableConstId_BoxEnergyStartTime")]
	ConfigableConstId_BoxEnergyStartTime = 727,
	[OriginalName("ConfigableConstId_BoxEnergySingleMoveMax")]
	ConfigableConstId_BoxEnergySingleMoveMax = 728,
	[OriginalName("ConfigableConstId_ArenaSecondNewbiePoints")]
	ConfigableConstId_ArenaSecondNewbiePoints = 729,
	[OriginalName("ConfigableConstId_DamageHurtValue")]
	ConfigableConstId_DamageHurtValue = 730,
	[OriginalName("ConfigableConstId_DustOfTimeCurrencyExchangeBatchCount")]
	ConfigableConstId_DustOfTimeCurrencyExchangeBatchCount = 731,
	[OriginalName("ConfigableConstId_ArenaWinIgnoreTimes")]
	ConfigableConstId_ArenaWinIgnoreTimes = 732,
	[OriginalName("ConfigableConstId_ArenaLostIgnoreTimes")]
	ConfigableConstId_ArenaLostIgnoreTimes = 733,
	[OriginalName("ConfigableConstId_DustOfTimeItemID")]
	ConfigableConstId_DustOfTimeItemID = 734,
	[OriginalName("ConfigableConstId_ReInforceActorPublicCoolDown")]
	ConfigableConstId_ReInforceActorPublicCoolDown = 735,
	[OriginalName("ConfigableConstId_OldWorldClassizAssetMissionMail")]
	ConfigableConstId_OldWorldClassizAssetMissionMail = 736,
	[OriginalName("ConfigableConstId_OldWorldClassicCurrencyRefreshStartTime")]
	ConfigableConstId_OldWorldClassicCurrencyRefreshStartTime = 737
}
