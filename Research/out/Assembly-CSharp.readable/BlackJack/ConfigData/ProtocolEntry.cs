using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ProtocolEntry
{
	[OriginalName("ProtocolEntry_Unknow")]
	ProtocolEntry_Unknow = 0,
	[OriginalName("ProtocolEntry_LevelDanmakuPost")]
	ProtocolEntry_LevelDanmakuPost = 1,
	[OriginalName("ProtocolEntry_TeamAutoMatch")]
	ProtocolEntry_TeamAutoMatch = 2,
	[OriginalName("ProtocolEntry_TeamCreate")]
	ProtocolEntry_TeamCreate = 3,
	[OriginalName("ProtocolEntry_TeamInvite")]
	ProtocolEntry_TeamInvite = 4,
	[OriginalName("ProtocolEntry_TeamAuthorityChange")]
	ProtocolEntry_TeamAuthorityChange = 5,
	[OriginalName("ProtocolEntry_TeamMemberPositionChange")]
	ProtocolEntry_TeamMemberPositionChange = 6,
	[OriginalName("ProtocolEntry_TeamBattleStart")]
	ProtocolEntry_TeamBattleStart = 7,
	[OriginalName("ProtocolEntry_TeamJoin")]
	ProtocolEntry_TeamJoin = 8,
	[OriginalName("ProtocolEntry_GuildAnnounceModify")]
	ProtocolEntry_GuildAnnounceModify = 9,
	[OriginalName("ProtocolEntry_GuildCreate")]
	ProtocolEntry_GuildCreate = 10,
	[OriginalName("ProtocolEntry_GuildSettingModify")]
	ProtocolEntry_GuildSettingModify = 11,
	[OriginalName("ProtocolEntry_GuildQuit")]
	ProtocolEntry_GuildQuit = 12,
	[OriginalName("ProtocolEntry_GuildJoinApply")]
	ProtocolEntry_GuildJoinApply = 13,
	[OriginalName("ProtocolEntry_GuildApproveApply")]
	ProtocolEntry_GuildApproveApply = 14,
	[OriginalName("ProtocolEntry_GuildApproveAllApply")]
	ProtocolEntry_GuildApproveAllApply = 15,
	[OriginalName("ProtocolEntry_GuildRefuseApply")]
	ProtocolEntry_GuildRefuseApply = 16,
	[OriginalName("ProtocolEntry_GuildRefuseAllApply")]
	ProtocolEntry_GuildRefuseAllApply = 17,
	[OriginalName("ProtocolEntry_GuildKickOut")]
	ProtocolEntry_GuildKickOut = 18,
	[OriginalName("ProtocolEntry_GuildAppoint")]
	ProtocolEntry_GuildAppoint = 19,
	[OriginalName("ProtocolEntry_GuildDismiss")]
	ProtocolEntry_GuildDismiss = 20,
	[OriginalName("ProtocolEntry_GuildDemise")]
	ProtocolEntry_GuildDemise = 21,
	[OriginalName("ProtocolEntry_GuildImpeach")]
	ProtocolEntry_GuildImpeach = 22,
	[OriginalName("ProtocolEntry_GuildAssistCooperateDelegateMission")]
	ProtocolEntry_GuildAssistCooperateDelegateMission = 23,
	[OriginalName("ProtocolEntry_GuildAssistSharedDelegateMission")]
	ProtocolEntry_GuildAssistSharedDelegateMission = 24,
	[OriginalName("ProtocolEntry_GuildMissionGetReward")]
	ProtocolEntry_GuildMissionGetReward = 25,
	[OriginalName("ProtocolEntry_GuildExpedition")]
	ProtocolEntry_GuildExpedition = 26,
	[OriginalName("ProtocolEntry_GuildExpeditionGetReward")]
	ProtocolEntry_GuildExpeditionGetReward = 27,
	[OriginalName("ProtocolEntry_ChatInWorldChannel")]
	ProtocolEntry_ChatInWorldChannel = 28,
	[OriginalName("ProtocolEntry_ChatInGuildChannel")]
	ProtocolEntry_ChatInGuildChannel = 29,
	[OriginalName("ProtocolEntry_ChatInWisper")]
	ProtocolEntry_ChatInWisper = 30,
	[OriginalName("ProtocolEntry_ChatInTeamChannel")]
	ProtocolEntry_ChatInTeamChannel = 31,
	[OriginalName("ProtocolEntry_AcceptDelegateMission")]
	ProtocolEntry_AcceptDelegateMission = 32,
	[OriginalName("ProtocolEntry_CancelDelegateMission")]
	ProtocolEntry_CancelDelegateMission = 33,
	[OriginalName("ProtocolEntry_GetCompletedDelegateMissionReward")]
	ProtocolEntry_GetCompletedDelegateMissionReward = 34,
	[OriginalName("ProtocolEntry_FriendSuggested")]
	ProtocolEntry_FriendSuggested = 35,
	[OriginalName("ProtocolEntry_FriendDelete")]
	ProtocolEntry_FriendDelete = 36,
	[OriginalName("ProtocolEntry_FriendInviteAccept")]
	ProtocolEntry_FriendInviteAccept = 37,
	[OriginalName("ProtocolEntry_FriendInviteDecline")]
	ProtocolEntry_FriendInviteDecline = 38,
	[OriginalName("ProtocolEntry_FriendInvite")]
	ProtocolEntry_FriendInvite = 39,
	[OriginalName("ProtocolEntry_BusinessCardSelect")]
	ProtocolEntry_BusinessCardSelect = 40,
	[OriginalName("ProtocolEntry_BusinessCardSetDesc")]
	ProtocolEntry_BusinessCardSetDesc = 41,
	[OriginalName("ProtocolEntry_FriendBlock")]
	ProtocolEntry_FriendBlock = 42,
	[OriginalName("ProtocolEntry_FriendUnblock")]
	ProtocolEntry_FriendUnblock = 43,
	[OriginalName("ProtocolEntry_MissionCompletedConfirm")]
	ProtocolEntry_MissionCompletedConfirm = 44,
	[OriginalName("ProtocolEntry_NoviceMissionReceiveReward")]
	ProtocolEntry_NoviceMissionReceiveReward = 45,
	[OriginalName("ProtocolEntry_OperationalActivityGainReward")]
	ProtocolEntry_OperationalActivityGainReward = 46,
	[OriginalName("ProtocolEntry_SurveyCommit")]
	ProtocolEntry_SurveyCommit = 47,
	[OriginalName("ProtocolEntry_WeChatOfficialAccountsFollow")]
	ProtocolEntry_WeChatOfficialAccountsFollow = 48,
	[OriginalName("ProtocolEntry_SecretsDailyCopyStart")]
	ProtocolEntry_SecretsDailyCopyStart = 49,
	[OriginalName("ProtocolEntry_SecretsDailyCopySweep")]
	ProtocolEntry_SecretsDailyCopySweep = 50,
	[OriginalName("ProtocolEntry_AdsFilter")]
	ProtocolEntry_AdsFilter = 51,
	[OriginalName("ProtocolEntry_RandomStoreGetReq")]
	ProtocolEntry_RandomStoreGetReq = 52,
	[OriginalName("ProtocolEntry_RandomStoreRefreshReq")]
	ProtocolEntry_RandomStoreRefreshReq = 53,
	[OriginalName("ProtocolEntry_BuyItemFromRandomStoreReq")]
	ProtocolEntry_BuyItemFromRandomStoreReq = 54,
	[OriginalName("ProtocolEntry_BuyItemFromFixedStoreReq")]
	ProtocolEntry_BuyItemFromFixedStoreReq = 55,
	[OriginalName("ProtocolEntry_EveryDaySign")]
	ProtocolEntry_EveryDaySign = 56,
	[OriginalName("ProtocolEntry_PushInfoInit")]
	ProtocolEntry_PushInfoInit = 57,
	[OriginalName("ProtocolEntry_PushTypeAttention")]
	ProtocolEntry_PushTypeAttention = 58,
	[OriginalName("ProtocolEntry_PushTypeUnAttention")]
	ProtocolEntry_PushTypeUnAttention = 59,
	[OriginalName("ProtocolEntry_Tribute")]
	ProtocolEntry_Tribute = 60,
	[OriginalName("ProtocolEntry_GetShrineReward")]
	ProtocolEntry_GetShrineReward = 61,
	[OriginalName("ProtocolEntry_PictureAlbumShare")]
	ProtocolEntry_PictureAlbumShare = 62,
	[OriginalName("ProtocolEntry_RankingListInfoQuery")]
	ProtocolEntry_RankingListInfoQuery = 63,
	[OriginalName("ProtocolEntry_ArenaPlayerInfoGetReq")]
	ProtocolEntry_ArenaPlayerInfoGetReq = 70,
	[OriginalName("ProtocolEntry_ArenaOpponentAttackReq")]
	ProtocolEntry_ArenaOpponentAttackReq = 71,
	[OriginalName("ProtocolEntry_ArenaOpponentRevengeReq")]
	ProtocolEntry_ArenaOpponentRevengeReq = 72,
	[OriginalName("ProtocolEntry_ArenaTopRankPlayersGetReq")]
	ProtocolEntry_ArenaTopRankPlayersGetReq = 73,
	[OriginalName("ProtocolEntry_ArenaFlushOpponentsReq")]
	ProtocolEntry_ArenaFlushOpponentsReq = 74,
	[OriginalName("ProtocolEntry_ArenaReceiveLevelRewardReq")]
	ProtocolEntry_ArenaReceiveLevelRewardReq = 75,
	[OriginalName("ProtocolEntry_ArenaReceiveDefendRewardReq")]
	ProtocolEntry_ArenaReceiveDefendRewardReq = 76,
	[OriginalName("ProtocolEntry_ArenaReceiveDefendAchievementRewardReq")]
	ProtocolEntry_ArenaReceiveDefendAchievementRewardReq = 77,
	[OriginalName("ProtocolEntry_ArenaBattleReportBasicDataGetReq")]
	ProtocolEntry_ArenaBattleReportBasicDataGetReq = 78,
	[OriginalName("ProtocolEntry_ArenaBattleReportNtf")]
	ProtocolEntry_ArenaBattleReportNtf = 79,
	[OriginalName("ProtocolEntry_MountainGetNodesReq")]
	ProtocolEntry_MountainGetNodesReq = 80,
	[OriginalName("ProtocolEntry_CampPlayerLevelUpReq")]
	ProtocolEntry_CampPlayerLevelUpReq = 81,
	[OriginalName("ProtocolEntry_ComposeItemReq")]
	ProtocolEntry_ComposeItemReq = 82,
	[OriginalName("ProtocolEntry_TripodSelectReq")]
	ProtocolEntry_TripodSelectReq = 83,
	[OriginalName("ProtocolEntry_ShareBattleRecordReq")]
	ProtocolEntry_ShareBattleRecordReq = 84,
	[OriginalName("ProtocolEntry_GetBattleRecordReq")]
	ProtocolEntry_GetBattleRecordReq = 85,
	[OriginalName("ProtocolEntry_GetCliqueMissionRewardReq")]
	ProtocolEntry_GetCliqueMissionRewardReq = 86,
	[OriginalName("ProtocolEntry_DelegateMissionBuyDecreaseTimeReq")]
	ProtocolEntry_DelegateMissionBuyDecreaseTimeReq = 87,
	[OriginalName("ProtocolEntry_ChatReport")]
	ProtocolEntry_ChatReport = 88,
	[OriginalName("ProtocolEntry_PetSet")]
	ProtocolEntry_PetSet = 89,
	[OriginalName("ProtocolEntry_GetCharSimpleInfo")]
	ProtocolEntry_GetCharSimpleInfo = 90,
	[OriginalName("ProtocolEntry_RefreshSharedDelegateMissionReq")]
	ProtocolEntry_RefreshSharedDelegateMissionReq = 91,
	[OriginalName("ProtocolEntry_RefreshCooperateDelegateMissionReq")]
	ProtocolEntry_RefreshCooperateDelegateMissionReq = 92,
	[OriginalName("ProtocolEntry_GiftStoreItemBuyReq")]
	ProtocolEntry_GiftStoreItemBuyReq = 93,
	[OriginalName("ProtocolEntry_VoucherRechargeReq")]
	ProtocolEntry_VoucherRechargeReq = 94,
	[OriginalName("ProtocolEntry_UseItemReq")]
	ProtocolEntry_UseItemReq = 95,
	[OriginalName("ProtocolEntry_SoulAddExpReq")]
	ProtocolEntry_SoulAddExpReq = 96,
	[OriginalName("ProtocolEntry_LockItemReq")]
	ProtocolEntry_LockItemReq = 97,
	[OriginalName("ProtocolEntry_ComposeSoulReq")]
	ProtocolEntry_ComposeSoulReq = 98,
	[OriginalName("ProtocolEntry_RecycleCharacterFragmentsReq")]
	ProtocolEntry_RecycleCharacterFragmentsReq = 99,
	[OriginalName("ProtocolEntry_CampDialogReq")]
	ProtocolEntry_CampDialogReq = 100,
	[OriginalName("ProtocolEntry_PlayCampStageReq")]
	ProtocolEntry_PlayCampStageReq = 101,
	[OriginalName("ProtocolEntry_ReceiveCampGroupRewardReq")]
	ProtocolEntry_ReceiveCampGroupRewardReq = 102,
	[OriginalName("ProtocolEntry_ComposeCharacterReq")]
	ProtocolEntry_ComposeCharacterReq = 103,
	[OriginalName("ProtocolEntry_StarUpCharacterReq")]
	ProtocolEntry_StarUpCharacterReq = 104,
	[OriginalName("ProtocolEntry_UnequipActiveSkillReq")]
	ProtocolEntry_UnequipActiveSkillReq = 105,
	[OriginalName("ProtocolEntry_EquipActiveSkillReq")]
	ProtocolEntry_EquipActiveSkillReq = 106,
	[OriginalName("ProtocolEntry_UnequipPassiveSkillAck")]
	ProtocolEntry_UnequipPassiveSkillAck = 107,
	[OriginalName("ProtocolEntry_EquipPassiveSkillReq")]
	ProtocolEntry_EquipPassiveSkillReq = 108,
	[OriginalName("ProtocolEntry_WeaponEnhanceReq")]
	ProtocolEntry_WeaponEnhanceReq = 109,
	[OriginalName("ProtocolEntry_WeaponGradeUpReq")]
	ProtocolEntry_WeaponGradeUpReq = 110,
	[OriginalName("ProtocolEntry_CharacterEquipEnhanceReq")]
	ProtocolEntry_CharacterEquipEnhanceReq = 111,
	[OriginalName("ProtocolEntry_CharacterEquipEnchantmentReq")]
	ProtocolEntry_CharacterEquipEnchantmentReq = 112,
	[OriginalName("ProtocolEntry_WeaponInlaySoulReq")]
	ProtocolEntry_WeaponInlaySoulReq = 113,
	[OriginalName("ProtocolEntry_WeaponTakeDownSoulReq")]
	ProtocolEntry_WeaponTakeDownSoulReq = 114,
	[OriginalName("ProtocolEntry_LearnInnerPowerReq")]
	ProtocolEntry_LearnInnerPowerReq = 115,
	[OriginalName("ProtocolEntry_StargazingLevelUpReq")]
	ProtocolEntry_StargazingLevelUpReq = 116,
	[OriginalName("ProtocolEntry_GetCharacterAchievementRewardReq")]
	ProtocolEntry_GetCharacterAchievementRewardReq = 117,
	[OriginalName("ProtocolEntry_CharSkinChangeReq")]
	ProtocolEntry_CharSkinChangeReq = 118,
	[OriginalName("ProtocolEntry_GetCharacterCollectionRewardReq")]
	ProtocolEntry_GetCharacterCollectionRewardReq = 119,
	[OriginalName("ProtocolEntry_GetAllCharacterCollectionRewardReq")]
	ProtocolEntry_GetAllCharacterCollectionRewardReq = 120,
	[OriginalName("ProtocolEntry_GetCharacterStargazingLevelRewardReq")]
	ProtocolEntry_GetCharacterStargazingLevelRewardReq = 121,
	[OriginalName("ProtocolEntry_CharacterEquipTakeDownJewelryReq")]
	ProtocolEntry_CharacterEquipTakeDownJewelryReq = 122,
	[OriginalName("ProtocolEntry_DecomposeReq")]
	ProtocolEntry_DecomposeReq = 123,
	[OriginalName("ProtocolEntry_HalloweenReceiveGroupRewardReq")]
	ProtocolEntry_HalloweenReceiveGroupRewardReq = 124,
	[OriginalName("ProtocolEntry_HalloweenBattleStartReq")]
	ProtocolEntry_HalloweenBattleStartReq = 125,
	[OriginalName("ProtocolEntry_MailsGetReq")]
	ProtocolEntry_MailsGetReq = 126,
	[OriginalName("ProtocolEntry_MailReadReq")]
	ProtocolEntry_MailReadReq = 127,
	[OriginalName("ProtocolEntry_MailAttachmentGetReq")]
	ProtocolEntry_MailAttachmentGetReq = 128,
	[OriginalName("ProtocolEntry_MailAttachmentGetAllReq")]
	ProtocolEntry_MailAttachmentGetAllReq = 129,
	[OriginalName("ProtocolEntry_MailRemoveReq")]
	ProtocolEntry_MailRemoveReq = 130,
	[OriginalName("ProtocolEntry_MailRemoveAllReadReq")]
	ProtocolEntry_MailRemoveAllReadReq = 131,
	[OriginalName("ProtocolEntry_MountainShopBuyReq")]
	ProtocolEntry_MountainShopBuyReq = 132,
	[OriginalName("ProtocolEntry_MountainPrayReq")]
	ProtocolEntry_MountainPrayReq = 133,
	[OriginalName("ProtocolEntry_MountainLotteryReq")]
	ProtocolEntry_MountainLotteryReq = 134,
	[OriginalName("ProtocolEntry_MountainDialogEventReq")]
	ProtocolEntry_MountainDialogEventReq = 135,
	[OriginalName("ProtocolEntry_MountainBattleBeforeSelectReq")]
	ProtocolEntry_MountainBattleBeforeSelectReq = 136,
	[OriginalName("ProtocolEntry_MountainBattleStartReq")]
	ProtocolEntry_MountainBattleStartReq = 137,
	[OriginalName("ProtocolEntry_MountainEventNodeFinishReq")]
	ProtocolEntry_MountainEventNodeFinishReq = 138,
	[OriginalName("ProtocolEntry_RiftSectionStartReq")]
	ProtocolEntry_RiftSectionStartReq = 139,
	[OriginalName("ProtocolEntry_RiftBattleSectionRaidReq")]
	ProtocolEntry_RiftBattleSectionRaidReq = 140,
	[OriginalName("ProtocolEntry_RiftChapterRewardGainReq")]
	ProtocolEntry_RiftChapterRewardGainReq = 141,
	[OriginalName("ProtocolEntry_RiftRefreshChallengeNumsNtf")]
	ProtocolEntry_RiftRefreshChallengeNumsNtf = 142,
	[OriginalName("ProtocolEntry_SelectCardReq")]
	ProtocolEntry_SelectCardReq = 143,
	[OriginalName("ProtocolEntry_SelectCardTimesExchangeRewardReq")]
	ProtocolEntry_SelectCardTimesExchangeRewardReq = 144,
	[OriginalName("ProtocolEntry_UnrealSeaBattleSectionStartReq")]
	ProtocolEntry_UnrealSeaBattleSectionStartReq = 145,
	[OriginalName("ProtocolEntry_UnrealSeaDialogSectionReq")]
	ProtocolEntry_UnrealSeaDialogSectionReq = 146,
	[OriginalName("ProtocolEntry_UnrealSeaReceiveStarRewardReq")]
	ProtocolEntry_UnrealSeaReceiveStarRewardReq = 147,
	[OriginalName("ProtocolEntry_WorldMapPlayerWayPointMoveReq")]
	ProtocolEntry_WorldMapPlayerWayPointMoveReq = 148,
	[OriginalName("ProtocolEntry_WayPointEventStartReq")]
	ProtocolEntry_WayPointEventStartReq = 149,
	[OriginalName("ProtocolEntry_RandomEventNtf")]
	ProtocolEntry_RandomEventNtf = 150,
	[OriginalName("ProtocolEntry_WorldChapterCompleteNtf")]
	ProtocolEntry_WorldChapterCompleteNtf = 151,
	[OriginalName("ProtocolEntry_ChangeWorldMapReq")]
	ProtocolEntry_ChangeWorldMapReq = 152,
	[OriginalName("ProtocolEntry_ReceiveWorldChapterRewardReq")]
	ProtocolEntry_ReceiveWorldChapterRewardReq = 153,
	[OriginalName("ProtocolEntry_GetPushRewardReq")]
	ProtocolEntry_GetPushRewardReq = 154,
	[OriginalName("ProtocolEntry_MotseTheoryStoryBattleStartReq")]
	ProtocolEntry_MotseTheoryStoryBattleStartReq = 155,
	[OriginalName("ProtocolEntry_MotseTheoryBossBattleStartReq")]
	ProtocolEntry_MotseTheoryBossBattleStartReq = 156,
	[OriginalName("ProtocolEntry_MotseTheoryReceiveScoreRewardReq")]
	ProtocolEntry_MotseTheoryReceiveScoreRewardReq = 157,
	[OriginalName("ProtocolEntry_MotseTheoryReceiveMissionScoreRewardReq")]
	ProtocolEntry_MotseTheoryReceiveMissionScoreRewardReq = 158,
	[OriginalName("ProtocolEntry_GetChatMsgListReq")]
	ProtocolEntry_GetChatMsgListReq = 159,
	[OriginalName("ProtocolEntry_GetMarqueeChatMsgReq")]
	ProtocolEntry_GetMarqueeChatMsgReq = 160,
	[OriginalName("ProtocolEntry_ArenaBattleInviteReq")]
	ProtocolEntry_ArenaBattleInviteReq = 161,
	[OriginalName("ProtocolEntry_TurntableOperationalActivityLotteryReq")]
	ProtocolEntry_TurntableOperationalActivityLotteryReq = 162,
	[OriginalName("ProtocolEntry_WayPointEventSweepReq")]
	ProtocolEntry_WayPointEventSweepReq = 163,
	[OriginalName("ProtocolEntry_GetChasmNodeRewardReq")]
	ProtocolEntry_GetChasmNodeRewardReq = 164,
	[OriginalName("ProtocolEntry_GetGlobalEventOfChasmInfoReq")]
	ProtocolEntry_GetGlobalEventOfChasmInfoReq = 165,
	[OriginalName("ProtocolEntry_SubmitChasmItemReq")]
	ProtocolEntry_SubmitChasmItemReq = 166,
	[OriginalName("ProtocolEntry_BuyItemFromExchangeStoreReq")]
	ProtocolEntry_BuyItemFromExchangeStoreReq = 167,
	[OriginalName("ProtocolEntry_OldRegionBattleStartReq")]
	ProtocolEntry_OldRegionBattleStartReq = 168,
	[OriginalName("ProtocolEntry_OldRegionBattleFinishReq")]
	ProtocolEntry_OldRegionBattleFinishReq = 169,
	[OriginalName("ProtocolEntry_SoulDecomposeReq")]
	ProtocolEntry_SoulDecomposeReq = 170,
	[OriginalName("ProtocolEntry_GetAllCharacterAchievementRewardReq")]
	ProtocolEntry_GetAllCharacterAchievementRewardReq = 171,
	[OriginalName("ProtocolEntry_CharacterBatchEatExpReq")]
	ProtocolEntry_CharacterBatchEatExpReq = 172,
	[OriginalName("ProtocolEntry_BuddhaBuyAffixReq")]
	ProtocolEntry_BuddhaBuyAffixReq = 173,
	[OriginalName("ProtocolEntry_BuddhaBattleStartReq")]
	ProtocolEntry_BuddhaBattleStartReq = 174,
	[OriginalName("ProtocolEntry_BuddhaBattleFinishReq")]
	ProtocolEntry_BuddhaBattleFinishReq = 175,
	[OriginalName("ProtocolEntry_CardPoolExchangeReq")]
	ProtocolEntry_CardPoolExchangeReq = 176,
	[OriginalName("ProtocolEntry_GuildSendInviteReq")]
	ProtocolEntry_GuildSendInviteReq = 177,
	[OriginalName("ProtocolEntry_GetGuildSimpleInfoReq")]
	ProtocolEntry_GetGuildSimpleInfoReq = 178,
	[OriginalName("ProtocolEntry_GuildInviteAcceptReq")]
	ProtocolEntry_GuildInviteAcceptReq = 179,
	[OriginalName("ProtocolEntry_GuildInviteDeclinetReq")]
	ProtocolEntry_GuildInviteDeclinetReq = 180,
	[OriginalName("ProtocolEntry_SoulPlanUpdateReq")]
	ProtocolEntry_SoulPlanUpdateReq = 181,
	[OriginalName("ProtocolEntry_SoulPlanRemoveReq")]
	ProtocolEntry_SoulPlanRemoveReq = 182,
	[OriginalName("ProtocolEntry_SoulPlanApplyReq")]
	ProtocolEntry_SoulPlanApplyReq = 183,
	[OriginalName("ProtocolEntry_GuildRecruitReq")]
	ProtocolEntry_GuildRecruitReq = 184,
	[OriginalName("ProtocolEntry_PeakArenaWeekFirstWinReq")]
	ProtocolEntry_PeakArenaWeekFirstWinReq = 185,
	[OriginalName("ProtocolEntry_PeakArenaGradeRewardReq")]
	ProtocolEntry_PeakArenaGradeRewardReq = 186,
	[OriginalName("ProtocolEntry_PeakArenaMatchingReq")]
	ProtocolEntry_PeakArenaMatchingReq = 187,
	[OriginalName("ProtocolEntry_PeakArenaRankingListReq")]
	ProtocolEntry_PeakArenaRankingListReq = 188,
	[OriginalName("ProtocolEntry_PeakArenaGetBattleRecordReq")]
	ProtocolEntry_PeakArenaGetBattleRecordReq = 189,
	[OriginalName("ProtocolEntry_ActivityCampLevelUpReq")]
	ProtocolEntry_ActivityCampLevelUpReq = 190,
	[OriginalName("ProtocolEntry_ActivityCampOperateReq")]
	ProtocolEntry_ActivityCampOperateReq = 191,
	[OriginalName("ProtocolEntry_ActivityPlayCampTimelineReq")]
	ProtocolEntry_ActivityPlayCampTimelineReq = 192,
	[OriginalName("ProtocolEntry_ShilipoGameCompleteReq")]
	ProtocolEntry_ShilipoGameCompleteReq = 193,
	[OriginalName("ProtocolEntry_BossChallengeBattleStartReq")]
	ProtocolEntry_BossChallengeBattleStartReq = 194,
	[OriginalName("ProtocolEntry_BossChallengeBattleFinishReq")]
	ProtocolEntry_BossChallengeBattleFinishReq = 195,
	[OriginalName("ProtocolEntry_BossChallengeResetNodeInfoReq")]
	ProtocolEntry_BossChallengeResetNodeInfoReq = 196,
	[OriginalName("ProtocolEntry_ActivityCampReceiveCollectionRewardReq")]
	ProtocolEntry_ActivityCampReceiveCollectionRewardReq = 197,
	[OriginalName("ProtocolEntry_CatDiceTableRollReq")]
	ProtocolEntry_CatDiceTableRollReq = 198,
	[OriginalName("ProtocolEntry_CatDiceTableRoundRewardClaimReq")]
	ProtocolEntry_CatDiceTableRoundRewardClaimReq = 199,
	[OriginalName("ProtocolEntry_BattlePassBuyLevelReq")]
	ProtocolEntry_BattlePassBuyLevelReq = 200,
	[OriginalName("ProtocolEntry_BattlePassGetRewardReq")]
	ProtocolEntry_BattlePassGetRewardReq = 201,
	[OriginalName("ProtocolEntry_ClimbTowerStartTowerGameReq")]
	ProtocolEntry_ClimbTowerStartTowerGameReq = 202,
	[OriginalName("ProtocolEntry_ClimbTowerQuitTowerGameReq")]
	ProtocolEntry_ClimbTowerQuitTowerGameReq = 203,
	[OriginalName("ProtocolEntry_ClimbTowerEnterWayPointReq")]
	ProtocolEntry_ClimbTowerEnterWayPointReq = 204,
	[OriginalName("ProtocolEntry_ClimbTowerBattleStartReq")]
	ProtocolEntry_ClimbTowerBattleStartReq = 205,
	[OriginalName("ProtocolEntry_ClimbTowerBuyTreasureCardReq")]
	ProtocolEntry_ClimbTowerBuyTreasureCardReq = 206,
	[OriginalName("ProtocolEntry_ClimbTowerCompletedWayPointEventReq")]
	ProtocolEntry_ClimbTowerCompletedWayPointEventReq = 207,
	[OriginalName("ProtocolEntry_ClimbTowerReviveCharacterReq")]
	ProtocolEntry_ClimbTowerReviveCharacterReq = 208,
	[OriginalName("ProtocolEntry_SoulRemakeReq")]
	ProtocolEntry_SoulRemakeReq = 209,
	[OriginalName("ProtocolEntry_JiuruTowerBattleStartReq")]
	ProtocolEntry_JiuruTowerBattleStartReq = 210,
	[OriginalName("ProtocolEntry_JiuruTowerBattleFinishReq")]
	ProtocolEntry_JiuruTowerBattleFinishReq = 211,
	[OriginalName("ProtocolEntry_JiuruTowerResetSubLevelFormationReq")]
	ProtocolEntry_JiuruTowerResetSubLevelFormationReq = 212,
	[OriginalName("ProtocolEntry_JiuruTowerSweepReq")]
	ProtocolEntry_JiuruTowerSweepReq = 213,
	[OriginalName("ProtocolEntry_DivineWeaponEnhanceReq")]
	ProtocolEntry_DivineWeaponEnhanceReq = 214,
	[OriginalName("ProtocolEntry_DivineWeaponAchievementStartReq")]
	ProtocolEntry_DivineWeaponAchievementStartReq = 215,
	[OriginalName("ProtocolEntry_DivineWeaponAchievementBattleFinishReq")]
	ProtocolEntry_DivineWeaponAchievementBattleFinishReq = 216,
	[OriginalName("ProtocolEntry_CharacterStarCrystalCondenseReq")]
	ProtocolEntry_CharacterStarCrystalCondenseReq = 217,
	[OriginalName("ProtocolEntry_CharacterStarCrystalDropReq")]
	ProtocolEntry_CharacterStarCrystalDropReq = 218,
	[OriginalName("ProtocolEntry_CharacterStarCrystalReplaceReq")]
	ProtocolEntry_CharacterStarCrystalReplaceReq = 219,
	[OriginalName("ProtocolEntry_PeakArenaBoxSelectReq")]
	ProtocolEntry_PeakArenaBoxSelectReq = 220,
	[OriginalName("ProtocolEntry_PeakArenaPublicBoxUnequipSkillReq")]
	ProtocolEntry_PeakArenaPublicBoxUnequipSkillReq = 221,
	[OriginalName("ProtocolEntry_PeakArenaPublicBoxEquipSkillReq")]
	ProtocolEntry_PeakArenaPublicBoxEquipSkillReq = 222,
	[OriginalName("ProtocolEntry_CardPoolCustomSetReq")]
	ProtocolEntry_CardPoolCustomSetReq = 223,
	[OriginalName("ProtocolEntry_CardPoolCustomResetReq")]
	ProtocolEntry_CardPoolCustomResetReq = 224,
	[OriginalName("ProtocolEntry_FriendGiveReputationReq")]
	ProtocolEntry_FriendGiveReputationReq = 225,
	[OriginalName("ProtocolEntry_FriendAllGiveReputationReq")]
	ProtocolEntry_FriendAllGiveReputationReq = 226,
	[OriginalName("ProtocolEntry_FriendRecvReputationReq")]
	ProtocolEntry_FriendRecvReputationReq = 227,
	[OriginalName("ProtocolEntry_FriendAllRecvReputationReq")]
	ProtocolEntry_FriendAllRecvReputationReq = 228,
	[OriginalName("ProtocolEntry_SoulRemakeSelectedReq")]
	ProtocolEntry_SoulRemakeSelectedReq = 229,
	[OriginalName("ProtocolEntry_SoulRedefineLockPropertyReq")]
	ProtocolEntry_SoulRedefineLockPropertyReq = 230,
	[OriginalName("ProtocolEntry_SoulRedefineReq")]
	ProtocolEntry_SoulRedefineReq = 231,
	[OriginalName("ProtocolEntry_GuildNameModifyReq")]
	ProtocolEntry_GuildNameModifyReq = 232,
	[OriginalName("ProtocolEntry_GetSpringFestivalFestiveLevelRewardReq")]
	ProtocolEntry_GetSpringFestivalFestiveLevelRewardReq = 233,
	[OriginalName("ProtocolEntry_GetSpringFestivalDecorateBoxRewardReq")]
	ProtocolEntry_GetSpringFestivalDecorateBoxRewardReq = 234,
	[OriginalName("ProtocolEntry_WordsAuspiciousFillWordReq")]
	ProtocolEntry_WordsAuspiciousFillWordReq = 235,
	[OriginalName("ProtocolEntry_WordsAuspiciousRecieveRewardReq")]
	ProtocolEntry_WordsAuspiciousRecieveRewardReq = 236,
	[OriginalName("ProtocolEntry_WordsAuspiciousSetAskWordReq")]
	ProtocolEntry_WordsAuspiciousSetAskWordReq = 237,
	[OriginalName("ProtocolEntry_WordsAuspiciousGetAskWordOfFriendsReq")]
	ProtocolEntry_WordsAuspiciousGetAskWordOfFriendsReq = 238,
	[OriginalName("ProtocolEntry_WordsAuspiciousGiveWordReq")]
	ProtocolEntry_WordsAuspiciousGiveWordReq = 239,
	[OriginalName("ProtocolEntry_WordsAuspiciousConfirmWordReq")]
	ProtocolEntry_WordsAuspiciousConfirmWordReq = 240,
	[OriginalName("ProtocolEntry_CompletedLionDanceReq")]
	ProtocolEntry_CompletedLionDanceReq = 241,
	[OriginalName("ProtocolEntry_CompletedMakeMoneyReq")]
	ProtocolEntry_CompletedMakeMoneyReq = 242,
	[OriginalName("ProtocolEntry_GetBattleReportWallInfoReq")]
	ProtocolEntry_GetBattleReportWallInfoReq = 243,
	[OriginalName("ProtocolEntry_GetFundRewardReq")]
	ProtocolEntry_GetFundRewardReq = 244,
	[OriginalName("ProtocolEntry_PeakArenaBattleLiveRoomJoinReq")]
	ProtocolEntry_PeakArenaBattleLiveRoomJoinReq = 245,
	[OriginalName("ProtocolEntry_PeakArenaBattleLiveRoomQuitReq")]
	ProtocolEntry_PeakArenaBattleLiveRoomQuitReq = 246,
	[OriginalName("ProtocolEntry_PeakArenaBattleLiveRoomMatchInfoGetReq")]
	ProtocolEntry_PeakArenaBattleLiveRoomMatchInfoGetReq = 247,
	[OriginalName("ProtocolEntry_EnchantmentScrollSelectReq")]
	ProtocolEntry_EnchantmentScrollSelectReq = 248,
	[OriginalName("ProtocolEntry_EnchantmentScrollSelectReceiveRewardReq")]
	ProtocolEntry_EnchantmentScrollSelectReceiveRewardReq = 249,
	[OriginalName("ProtocolEntry_GetBattleReportWallBattleRecordReq")]
	ProtocolEntry_GetBattleReportWallBattleRecordReq = 250,
	[OriginalName("ProtocolEntry_GuildConveneReceiveContributionRewardReq")]
	ProtocolEntry_GuildConveneReceiveContributionRewardReq = 251,
	[OriginalName("ProtocolEntry_GuildTalentGetTodayItemReq")]
	ProtocolEntry_GuildTalentGetTodayItemReq = 252,
	[OriginalName("ProtocolEntry_GuildTalentDonateReq")]
	ProtocolEntry_GuildTalentDonateReq = 253,
	[OriginalName("ProtocolEntry_GuildTalentSetRecommendationReq")]
	ProtocolEntry_GuildTalentSetRecommendationReq = 254,
	[OriginalName("ProtocolEntry_GuildExpeditionTeamSaveReq")]
	ProtocolEntry_GuildExpeditionTeamSaveReq = 255,
	[OriginalName("ProtocolEntry_GuildBattleInfoGetReq")]
	ProtocolEntry_GuildBattleInfoGetReq = 256,
	[OriginalName("ProtocolEntry_GuildBattleApplyReq")]
	ProtocolEntry_GuildBattleApplyReq = 257,
	[OriginalName("ProtocolEntry_GuildBattleSetAutoApplyReq")]
	ProtocolEntry_GuildBattleSetAutoApplyReq = 258,
	[OriginalName("ProtocolEntry_GuildBattleSetDefFormationInfoReq")]
	ProtocolEntry_GuildBattleSetDefFormationInfoReq = 259,
	[OriginalName("ProtocolEntry_GuildBattleViewDefFormationInfoReq")]
	ProtocolEntry_GuildBattleViewDefFormationInfoReq = 260,
	[OriginalName("ProtocolEntry_GuildBattleResetDefFormationInfoReq")]
	ProtocolEntry_GuildBattleResetDefFormationInfoReq = 261,
	[OriginalName("ProtocolEntry_GuildBattleSwapDefFormationIndexReq")]
	ProtocolEntry_GuildBattleSwapDefFormationIndexReq = 262,
	[OriginalName("ProtocolEntry_GuildBattleOrderDefFormationReq")]
	ProtocolEntry_GuildBattleOrderDefFormationReq = 263,
	[OriginalName("ProtocolEntry_GuildBattleAttackFormationStartReq")]
	ProtocolEntry_GuildBattleAttackFormationStartReq = 264,
	[OriginalName("ProtocolEntry_GuildBattleAttackFormationFinishReq")]
	ProtocolEntry_GuildBattleAttackFormationFinishReq = 265,
	[OriginalName("ProtocolEntry_GuildBattleSimulateAttackFormationStartReq")]
	ProtocolEntry_GuildBattleSimulateAttackFormationStartReq = 266,
	[OriginalName("ProtocolEntry_GuildBattleSimulateAttackFormationFinishReq")]
	ProtocolEntry_GuildBattleSimulateAttackFormationFinishReq = 267,
	[OriginalName("ProtocolEntry_GuildBattlePveStartReq")]
	ProtocolEntry_GuildBattlePveStartReq = 268,
	[OriginalName("ProtocolEntry_GuildBattlePveFinishReq")]
	ProtocolEntry_GuildBattlePveFinishReq = 269,
	[OriginalName("ProtocolEntry_GuildBattleGetSeasonRewardReq")]
	ProtocolEntry_GuildBattleGetSeasonRewardReq = 270,
	[OriginalName("ProtocolEntry_GuildBattleGetBattleRecordReq")]
	ProtocolEntry_GuildBattleGetBattleRecordReq = 271,
	[OriginalName("ProtocolEntry_GuildBattleGetSeasonRecordReq")]
	ProtocolEntry_GuildBattleGetSeasonRecordReq = 272,
	[OriginalName("ProtocolEntry_GuildBattleGetStageRecordReq")]
	ProtocolEntry_GuildBattleGetStageRecordReq = 273,
	[OriginalName("ProtocolEntry_GuildAssistOneClickReq")]
	ProtocolEntry_GuildAssistOneClickReq = 274,
	[OriginalName("ProtocolEntry_LikeBattleReportWallBattleRecordReq")]
	ProtocolEntry_LikeBattleReportWallBattleRecordReq = 275,
	[OriginalName("ProtocolEntry_BattleReportWallBattleRecordLevelDanmakuPostReq")]
	ProtocolEntry_BattleReportWallBattleRecordLevelDanmakuPostReq = 276,
	[OriginalName("ProtocolEntry_HomeBuildingUpgradeReq")]
	ProtocolEntry_HomeBuildingUpgradeReq = 277,
	[OriginalName("ProtocolEntry_HomeBuildingUpgradeCompleteReq")]
	ProtocolEntry_HomeBuildingUpgradeCompleteReq = 278,
	[OriginalName("ProtocolEntry_HomeBuildingUpgradeCancelReq")]
	ProtocolEntry_HomeBuildingUpgradeCancelReq = 279,
	[OriginalName("ProtocolEntry_UnlockFlowerPoolNodeReq")]
	ProtocolEntry_UnlockFlowerPoolNodeReq = 280,
	[OriginalName("ProtocolEntry_CancelUnlockFlowerPoolNodeReq")]
	ProtocolEntry_CancelUnlockFlowerPoolNodeReq = 281,
	[OriginalName("ProtocolEntry_CompletedCookingReq")]
	ProtocolEntry_CompletedCookingReq = 282,
	[OriginalName("ProtocolEntry_AutoCookingFoodReq")]
	ProtocolEntry_AutoCookingFoodReq = 283,
	[OriginalName("ProtocolEntry_HomePlantSeedReq")]
	ProtocolEntry_HomePlantSeedReq = 284,
	[OriginalName("ProtocolEntry_HomePlantCompleteReq")]
	ProtocolEntry_HomePlantCompleteReq = 285,
	[OriginalName("ProtocolEntry_HomePlantCancelReq")]
	ProtocolEntry_HomePlantCancelReq = 286,
	[OriginalName("ProtocolEntry_PutOnHomeSceneCustomizeObjectReq")]
	ProtocolEntry_PutOnHomeSceneCustomizeObjectReq = 287,
	[OriginalName("ProtocolEntry_PutOffHomeSceneCustomizeObjectReq")]
	ProtocolEntry_PutOffHomeSceneCustomizeObjectReq = 288,
	[OriginalName("ProtocolEntry_HomeMusicSongCompletedReq")]
	ProtocolEntry_HomeMusicSongCompletedReq = 289,
	[OriginalName("ProtocolEntry_SetHomeBgmSongReq")]
	ProtocolEntry_SetHomeBgmSongReq = 290,
	[OriginalName("ProtocolEntry_HomeTravelStartReq")]
	ProtocolEntry_HomeTravelStartReq = 291,
	[OriginalName("ProtocolEntry_HomeTravelCompleteReq")]
	ProtocolEntry_HomeTravelCompleteReq = 292,
	[OriginalName("ProtocolEntry_HomeTravelCancelReq")]
	ProtocolEntry_HomeTravelCancelReq = 293,
	[OriginalName("ProtocolEntry_GetHomeTravelNoteFullCollectionRewardReq")]
	ProtocolEntry_GetHomeTravelNoteFullCollectionRewardReq = 294,
	[OriginalName("ProtocolEntry_GetHomeTravelAchievementRewardReq")]
	ProtocolEntry_GetHomeTravelAchievementRewardReq = 295,
	[OriginalName("ProtocolEntry_UpPendingDelegateMissionIndexReq")]
	ProtocolEntry_UpPendingDelegateMissionIndexReq = 296,
	[OriginalName("ProtocolEntry_JettonBuyReq")]
	ProtocolEntry_JettonBuyReq = 297,
	[OriginalName("ProtocolEntry_PeakArenaBetReq")]
	ProtocolEntry_PeakArenaBetReq = 298,
	[OriginalName("ProtocolEntry_ClimbTowerUnlockTalentReq")]
	ProtocolEntry_ClimbTowerUnlockTalentReq = 299,
	[OriginalName("ProtocolEntry_GuildBattleUrgeAttackReq")]
	ProtocolEntry_GuildBattleUrgeAttackReq = 300,
	[OriginalName("ProtocolEntry_GuildBattleAutoUrgeAttackReq")]
	ProtocolEntry_GuildBattleAutoUrgeAttackReq = 301,
	[OriginalName("ProtocolEntry_ClimbTowerRefreshTreasureCardDropReq")]
	ProtocolEntry_ClimbTowerRefreshTreasureCardDropReq = 302,
	[OriginalName("ProtocolEntry_ChangeWorldGroupReq")]
	ProtocolEntry_ChangeWorldGroupReq = 303,
	[OriginalName("ProtocolEntry_GetHomeSceneObjectGiftReq")]
	ProtocolEntry_GetHomeSceneObjectGiftReq = 304,
	[OriginalName("ProtocolEntry_HomePlantSeedEventCompleteReq")]
	ProtocolEntry_HomePlantSeedEventCompleteReq = 305,
	[OriginalName("ProtocolEntry_HomeRecoverItemReq")]
	ProtocolEntry_HomeRecoverItemReq = 306,
	[OriginalName("ProtocolEntry_ReceiveHomeDailyMissionRewardReq")]
	ProtocolEntry_ReceiveHomeDailyMissionRewardReq = 307,
	[OriginalName("ProtocolEntry_GiveHomeCharacterGiftReq")]
	ProtocolEntry_GiveHomeCharacterGiftReq = 308,
	[OriginalName("ProtocolEntry_ReceiveHomeCharacterLevelRewardReq")]
	ProtocolEntry_ReceiveHomeCharacterLevelRewardReq = 309,
	[OriginalName("ProtocolEntry_BigStarStepLevelUpReq")]
	ProtocolEntry_BigStarStepLevelUpReq = 310,
	[OriginalName("ProtocolEntry_BigStarStepSelectReq")]
	ProtocolEntry_BigStarStepSelectReq = 311,
	[OriginalName("ProtocolEntry_BaoQingTianQuestionCompleteReq")]
	ProtocolEntry_BaoQingTianQuestionCompleteReq = 312,
	[OriginalName("ProtocolEntry_BaoQingTianCourtBattleStartReq")]
	ProtocolEntry_BaoQingTianCourtBattleStartReq = 313,
	[OriginalName("ProtocolEntry_BaoQingTianCourtBattleFinishReq")]
	ProtocolEntry_BaoQingTianCourtBattleFinishReq = 314,
	[OriginalName("ProtocolEntry_BaoQingTianBookDialogueCompleteReq")]
	ProtocolEntry_BaoQingTianBookDialogueCompleteReq = 315,
	[OriginalName("ProtocolEntry_BossChallengeExBattleStartReq")]
	ProtocolEntry_BossChallengeExBattleStartReq = 316,
	[OriginalName("ProtocolEntry_BossChallengeExBattleFinishReq")]
	ProtocolEntry_BossChallengeExBattleFinishReq = 317,
	[OriginalName("ProtocolEntry_BossChallengeExResetLevelInfoReq")]
	ProtocolEntry_BossChallengeExResetLevelInfoReq = 318,
	[OriginalName("ProtocolEntry_HomePlantBatchCompleteReq")]
	ProtocolEntry_HomePlantBatchCompleteReq = 319,
	[OriginalName("ProtocolEntry_BossChallengeExRankResultInfoReq")]
	ProtocolEntry_BossChallengeExRankResultInfoReq = 320,
	[OriginalName("ProtocolEntry_HomePlantBatchSeedReq")]
	ProtocolEntry_HomePlantBatchSeedReq = 321,
	[OriginalName("ProtocolEntry_CharacterInnerPowerOneClickUpgradeReq")]
	ProtocolEntry_CharacterInnerPowerOneClickUpgradeReq = 322,
	[OriginalName("ProtocolEntry_CharacterEquipEnhanceOneClickReq")]
	ProtocolEntry_CharacterEquipEnhanceOneClickReq = 323,
	[OriginalName("ProtocolEntry_ResidentOperationalActivityOpenReq")]
	ProtocolEntry_ResidentOperationalActivityOpenReq = 324,
	[OriginalName("ProtocolEntry_InnerForceRefinedStartReq")]
	ProtocolEntry_InnerForceRefinedStartReq = 325,
	[OriginalName("ProtocolEntry_InnerForceRefinedUnitLightReq")]
	ProtocolEntry_InnerForceRefinedUnitLightReq = 326,
	[OriginalName("ProtocolEntry_LearnInnerForceArcaneSkillReq")]
	ProtocolEntry_LearnInnerForceArcaneSkillReq = 327,
	[OriginalName("ProtocolEntry_CliqueChallengeSweepReq")]
	ProtocolEntry_CliqueChallengeSweepReq = 328,
	[OriginalName("ProtocolEntry_CliqueChallengeBattleStartReq")]
	ProtocolEntry_CliqueChallengeBattleStartReq = 329,
	[OriginalName("ProtocolEntry_CliqueChallengeBattleFinishReq")]
	ProtocolEntry_CliqueChallengeBattleFinishReq = 330,
	[OriginalName("ProtocolEntry_CliqueChallengeCompleteEventReq")]
	ProtocolEntry_CliqueChallengeCompleteEventReq = 331,
	[OriginalName("ProtocolEntry_CliqueChallengeUpdateEventsReq")]
	ProtocolEntry_CliqueChallengeUpdateEventsReq = 332,
	[OriginalName("ProtocolEntry_CliqueEventLevelPassedReq")]
	ProtocolEntry_CliqueEventLevelPassedReq = 333,
	[OriginalName("ProtocolEntry_CliqueChallengeRankResultInfoReq")]
	ProtocolEntry_CliqueChallengeRankResultInfoReq = 334,
	[OriginalName("ProtocolEntry_AbysslChallengeBattleStartReq")]
	ProtocolEntry_AbysslChallengeBattleStartReq = 335,
	[OriginalName("ProtocolEntry_AbysslChallengeBattleFinishReq")]
	ProtocolEntry_AbysslChallengeBattleFinishReq = 336,
	[OriginalName("ProtocolEntry_AbysslChallengeSweepReq")]
	ProtocolEntry_AbysslChallengeSweepReq = 337,
	[OriginalName("ProtocolEntry_GetRechargeSignActivityRewardsReq")]
	ProtocolEntry_GetRechargeSignActivityRewardsReq = 338,
	[OriginalName("ProtocolEntry_BossChallengeExBattleSweepReq")]
	ProtocolEntry_BossChallengeExBattleSweepReq = 339,
	[OriginalName("ProtocolEntry_SwordCompetitionSelectChapterReq")]
	ProtocolEntry_SwordCompetitionSelectChapterReq = 340,
	[OriginalName("ProtocolEntry_SwordCompetitionPointStartReq")]
	ProtocolEntry_SwordCompetitionPointStartReq = 341,
	[OriginalName("ProtocolEntry_SwordCompetitionPointFinishReq")]
	ProtocolEntry_SwordCompetitionPointFinishReq = 342,
	[OriginalName("ProtocolEntry_DrawFromPinBallSlotMachineReq")]
	ProtocolEntry_DrawFromPinBallSlotMachineReq = 343,
	[OriginalName("ProtocolEntry_SwitchPinBallSlotMachineToNextPrizePoolReq")]
	ProtocolEntry_SwitchPinBallSlotMachineToNextPrizePoolReq = 344,
	[OriginalName("ProtocolEntry_JewelryPlanUpdateReq")]
	ProtocolEntry_JewelryPlanUpdateReq = 345,
	[OriginalName("ProtocolEntry_JewelryPlanRemoveReq")]
	ProtocolEntry_JewelryPlanRemoveReq = 346,
	[OriginalName("ProtocolEntry_JewelryPlanApplyReq")]
	ProtocolEntry_JewelryPlanApplyReq = 347,
	[OriginalName("ProtocolEntry_CampSelectReq")]
	ProtocolEntry_CampSelectReq = 348,
	[OriginalName("ProtocolEntry_TianDiZhanJiBattleStartReq")]
	ProtocolEntry_TianDiZhanJiBattleStartReq = 349,
	[OriginalName("ProtocolEntry_TianDiZhanJiBattleFinishReq")]
	ProtocolEntry_TianDiZhanJiBattleFinishReq = 350,
	[OriginalName("ProtocolEntry_TianDiZhanJiBattleSweepReq")]
	ProtocolEntry_TianDiZhanJiBattleSweepReq = 351,
	[OriginalName("ProtocolEntry_ArenaSweepReq")]
	ProtocolEntry_ArenaSweepReq = 352,
	[OriginalName("ProtocolEntry_UnrealSeaTreasureBoxSectionReq")]
	ProtocolEntry_UnrealSeaTreasureBoxSectionReq = 353,
	[OriginalName("ProtocolEntry_NoviceLevelMissionGetScoreRewardReq")]
	ProtocolEntry_NoviceLevelMissionGetScoreRewardReq = 354,
	[OriginalName("ProtocolEntry_FriendAidSetCharactersReq")]
	ProtocolEntry_FriendAidSetCharactersReq = 355,
	[OriginalName("ProtocolEntry_FriendAidGetCharacterListReq")]
	ProtocolEntry_FriendAidGetCharacterListReq = 356,
	[OriginalName("ProtocolEntry_FriendAidGetCharacterInstanceInfoReq")]
	ProtocolEntry_FriendAidGetCharacterInstanceInfoReq = 357,
	[OriginalName("ProtocolEntry_FriendAidSelectCharacterInstanceInfoReq")]
	ProtocolEntry_FriendAidSelectCharacterInstanceInfoReq = 358,
	[OriginalName("ProtocolEntry_FriendAidCharacterFormationConfirmReq")]
	ProtocolEntry_FriendAidCharacterFormationConfirmReq = 359,
	[OriginalName("ProtocolEntry_SweepFortuitousWayPointsReq")]
	ProtocolEntry_SweepFortuitousWayPointsReq = 360,
	[OriginalName("ProtocolEntry_ChangeEquipTitleReq")]
	ProtocolEntry_ChangeEquipTitleReq = 361,
	[OriginalName("ProtocolEntry_ChangeEquipBadgeReq")]
	ProtocolEntry_ChangeEquipBadgeReq = 362,
	[OriginalName("ProtocolEntry_OldRegionSweepReq")]
	ProtocolEntry_OldRegionSweepReq = 363,
	[OriginalName("ProtocolEntry_BuddhaQuickChallengeReq")]
	ProtocolEntry_BuddhaQuickChallengeReq = 364,
	[OriginalName("ProtocolEntry_TearlessGateGameStartReq")]
	ProtocolEntry_TearlessGateGameStartReq = 365,
	[OriginalName("ProtocolEntry_TearlessGateGameFinishReq")]
	ProtocolEntry_TearlessGateGameFinishReq = 366,
	[OriginalName("ProtocolEntry_TearlessGateRevealGridReq")]
	ProtocolEntry_TearlessGateRevealGridReq = 367,
	[OriginalName("ProtocolEntry_TearlessGateCompleteEventReq")]
	ProtocolEntry_TearlessGateCompleteEventReq = 368,
	[OriginalName("ProtocolEntry_TearlessGateBattleStartReq")]
	ProtocolEntry_TearlessGateBattleStartReq = 369,
	[OriginalName("ProtocolEntry_TearlessGateBattleFinishReq")]
	ProtocolEntry_TearlessGateBattleFinishReq = 370,
	[OriginalName("ProtocolEntry_TearlessGateEnterHiddenLevelReq")]
	ProtocolEntry_TearlessGateEnterHiddenLevelReq = 371,
	[OriginalName("ProtocolEntry_TearlessGateExitHiddenLevelReq")]
	ProtocolEntry_TearlessGateExitHiddenLevelReq = 372,
	[OriginalName("ProtocolEntry_TearlessGateGetRewardReq")]
	ProtocolEntry_TearlessGateGetRewardReq = 373,
	[OriginalName("ProtocolEntry_TearlessGateUseItemReq")]
	ProtocolEntry_TearlessGateUseItemReq = 374,
	[OriginalName("ProtocolEntry_TearlessGateFacultyStudyReq")]
	ProtocolEntry_TearlessGateFacultyStudyReq = 375,
	[OriginalName("ProtocolEntry_PlayerLostRewardRetrievalReq")]
	ProtocolEntry_PlayerLostRewardRetrievalReq = 376,
	[OriginalName("ProtocolEntry_DunHuangMuralRepairPaintInfoReq")]
	ProtocolEntry_DunHuangMuralRepairPaintInfoReq = 377,
	[OriginalName("ProtocolEntry_GrazingLevelUpOneClickReq")]
	ProtocolEntry_GrazingLevelUpOneClickReq = 378,
	[OriginalName("ProtocolEntry_RecycleCharacterFootprintReq")]
	ProtocolEntry_RecycleCharacterFootprintReq = 379,
	[OriginalName("ProtocolEntry_CharacterCollectReq")]
	ProtocolEntry_CharacterCollectReq = 380,
	[OriginalName("ProtocolEntry_DunHuangMuralShareReq")]
	ProtocolEntry_DunHuangMuralShareReq = 381,
	[OriginalName("ProtocolEntry_TearlessGateExchangeItemReq")]
	ProtocolEntry_TearlessGateExchangeItemReq = 382,
	[OriginalName("ProtocolEntry_TearlessGateLevelStoreExchangeItemReq")]
	ProtocolEntry_TearlessGateLevelStoreExchangeItemReq = 383,
	[OriginalName("ProtocolEntry_TearlessGateLevelStoreRefreshReq")]
	ProtocolEntry_TearlessGateLevelStoreRefreshReq = 384,
	[OriginalName("ProtocolEntry_TearlessGateHandbookItemRewardReceiveReq")]
	ProtocolEntry_TearlessGateHandbookItemRewardReceiveReq = 385,
	[OriginalName("ProtocolEntry_TearlessGateHandbookSeriesRewardReceiveReq")]
	ProtocolEntry_TearlessGateHandbookSeriesRewardReceiveReq = 386,
	[OriginalName("ProtocolEntry_TearlessGateHandbookChapterProgressRewardReceiveReq")]
	ProtocolEntry_TearlessGateHandbookChapterProgressRewardReceiveReq = 387,
	[OriginalName("ProtocolEntry_BuyItemFromExchangeStoreBatchReq")]
	ProtocolEntry_BuyItemFromExchangeStoreBatchReq = 388,
	[OriginalName("ProtocolEntry_SoulLabelReq")]
	ProtocolEntry_SoulLabelReq = 389,
	[OriginalName("ProtocolEntry_CharacterStarCrystalCondenseSparkleUpReq")]
	ProtocolEntry_CharacterStarCrystalCondenseSparkleUpReq = 390,
	[OriginalName("ProtocolEntry_FishGameFinishReq")]
	ProtocolEntry_FishGameFinishReq = 391,
	[OriginalName("ProtocolEntry_FishGetScoreInfoReq")]
	ProtocolEntry_FishGetScoreInfoReq = 392,
	[OriginalName("ProtocolEntry_FaBaoLevelUpReq")]
	ProtocolEntry_FaBaoLevelUpReq = 393,
	[OriginalName("ProtocolEntry_FaBaoSoulSlotUnlockReq")]
	ProtocolEntry_FaBaoSoulSlotUnlockReq = 394,
	[OriginalName("ProtocolEntry_FaBaoSoulSlotLevelUpReq")]
	ProtocolEntry_FaBaoSoulSlotLevelUpReq = 395,
	[OriginalName("ProtocolEntry_FaBaoSoulSlotLinbaoEquipReq")]
	ProtocolEntry_FaBaoSoulSlotLinbaoEquipReq = 396,
	[OriginalName("ProtocolEntry_FaBaoCarrySlotEquipReq")]
	ProtocolEntry_FaBaoCarrySlotEquipReq = 397,
	[OriginalName("ProtocolEntry_FaBaoLinbaoExtractReq")]
	ProtocolEntry_FaBaoLinbaoExtractReq = 398,
	[OriginalName("ProtocolEntry_FaBaoEnchantCharReq")]
	ProtocolEntry_FaBaoEnchantCharReq = 399,
	[OriginalName("ProtocolEntry_YunShanUnequipSkillReq")]
	ProtocolEntry_YunShanUnequipSkillReq = 401,
	[OriginalName("ProtocolEntry_YunShanEquipSkillReq")]
	ProtocolEntry_YunShanEquipSkillReq = 402,
	[OriginalName("ProtocolEntry_YunShanEnterIntoReq")]
	ProtocolEntry_YunShanEnterIntoReq = 403,
	[OriginalName("ProtocolEntry_YunShanAreaProgressRewardGetReq")]
	ProtocolEntry_YunShanAreaProgressRewardGetReq = 404,
	[OriginalName("ProtocolEntry_YunShanEventBattleStartReq")]
	ProtocolEntry_YunShanEventBattleStartReq = 405,
	[OriginalName("ProtocolEntry_YunShanEventFinishReq")]
	ProtocolEntry_YunShanEventFinishReq = 406,
	[OriginalName("ProtocolEntry_YunShanEquipGuardReq")]
	ProtocolEntry_YunShanEquipGuardReq = 407,
	[OriginalName("ProtocolEntry_YunShanUnequipGuardReq")]
	ProtocolEntry_YunShanUnequipGuardReq = 408,
	[OriginalName("ProtocolEntry_YunShanRepeatBattleStartReq")]
	ProtocolEntry_YunShanRepeatBattleStartReq = 409,
	[OriginalName("ProtocolEntry_YunShanRepeatBattleFinishReq")]
	ProtocolEntry_YunShanRepeatBattleFinishReq = 410,
	[OriginalName("ProtocolEntry_YunShanRepeatBattleSweepReq")]
	ProtocolEntry_YunShanRepeatBattleSweepReq = 411,
	[OriginalName("ProtocolEntry_YunShanRefineDemonSingleStartReq")]
	ProtocolEntry_YunShanRefineDemonSingleStartReq = 412,
	[OriginalName("ProtocolEntry_YunShanRefineDemonSingleFinishReq")]
	ProtocolEntry_YunShanRefineDemonSingleFinishReq = 413,
	[OriginalName("ProtocolEntry_GetRechargeBenefitInfoReq")]
	ProtocolEntry_GetRechargeBenefitInfoReq = 421,
	[OriginalName("ProtocolEntry_SharingActivityReq")]
	ProtocolEntry_SharingActivityReq = 422,
	[OriginalName("ProtocolEntry_BackFlowActivityDailySignReq")]
	ProtocolEntry_BackFlowActivityDailySignReq = 423,
	[OriginalName("ProtocolEntry_BackFlowActivityMissionRewardReq")]
	ProtocolEntry_BackFlowActivityMissionRewardReq = 424,
	[OriginalName("ProtocolEntry_TianDiJourneyMilestoneRankingQueryReq")]
	ProtocolEntry_TianDiJourneyMilestoneRankingQueryReq = 425,
	[OriginalName("ProtocolEntry_TianDiJourneyInfoFetchReq")]
	ProtocolEntry_TianDiJourneyInfoFetchReq = 426,
	[OriginalName("ProtocolEntry_HalloweenBattleFinishReq")]
	ProtocolEntry_HalloweenBattleFinishReq = 427,
	[OriginalName("ProtocolEntry_SetItemPreDiscardReq")]
	ProtocolEntry_SetItemPreDiscardReq = 428,
	[OriginalName("ProtocolEntry_WayPointEventBattleFinishedReq")]
	ProtocolEntry_WayPointEventBattleFinishedReq = 429,
	[OriginalName("ProtocolEntry_OpenSurveyReq")]
	ProtocolEntry_OpenSurveyReq = 430,
	[OriginalName("ProtocolEntry_GetSurveyRewardReq")]
	ProtocolEntry_GetSurveyRewardReq = 431,
	[OriginalName("ProtocolEntry_MountainEventNodeSelectIndexReq")]
	ProtocolEntry_MountainEventNodeSelectIndexReq = 432,
	[OriginalName("ProtocolEntry_SoulPlanSetTopStateReq")]
	ProtocolEntry_SoulPlanSetTopStateReq = 433,
	[OriginalName("ProtocolEntry_UnrealSeaBattleSectionFinish")]
	ProtocolEntry_UnrealSeaBattleSectionFinish = 434,
	[OriginalName("ProtocolEntry_DiceInfoReq")]
	ProtocolEntry_DiceInfoReq = 435,
	[OriginalName("ProtocolEntry_CharCommentGetReq")]
	ProtocolEntry_CharCommentGetReq = 436,
	[OriginalName("ProtocolEntry_CharCommentReq")]
	ProtocolEntry_CharCommentReq = 437,
	[OriginalName("ProtocolEntry_CharCommentEntryLikeReq")]
	ProtocolEntry_CharCommentEntryLikeReq = 438,
	[OriginalName("ProtocolEntry_BattleFormationArchiveUpdateReq")]
	ProtocolEntry_BattleFormationArchiveUpdateReq = 439,
	[OriginalName("ProtocolEntry_BattleCancelReq")]
	ProtocolEntry_BattleCancelReq = 440,
	[OriginalName("ProtocolEntry_CheckCharacterClientServerConsistencyReq")]
	ProtocolEntry_CheckCharacterClientServerConsistencyReq = 441,
	[OriginalName("ProtocolEntry_GiftStoreCancelBuyReq")]
	ProtocolEntry_GiftStoreCancelBuyReq = 442,
	[OriginalName("ProtocolEntry_PullOrderRewardReq")]
	ProtocolEntry_PullOrderRewardReq = 443,
	[OriginalName("ProtocolEntry_SecretsDailyCopyFinishedReq")]
	ProtocolEntry_SecretsDailyCopyFinishedReq = 444,
	[OriginalName("ProtocolEntry_PeakArenaExpressionReq")]
	ProtocolEntry_PeakArenaExpressionReq = 445,
	[OriginalName("ProtocolEntry_FriendGetSocialRelationReq")]
	ProtocolEntry_FriendGetSocialRelationReq = 446,
	[OriginalName("ProtocolEntry_FriendFindReq")]
	ProtocolEntry_FriendFindReq = 447,
	[OriginalName("ProtocolEntry_BusinessCardSelectReq")]
	ProtocolEntry_BusinessCardSelectReq = 448,
	[OriginalName("ProtocolEntry_FriendLikeReq")]
	ProtocolEntry_FriendLikeReq = 449,
	[OriginalName("ProtocolEntry_BusinessCardSetDisplayCharacterReq")]
	ProtocolEntry_BusinessCardSetDisplayCharacterReq = 450,
	[OriginalName("ProtocolEntry_UnrealSeaBattleSectionFinishReq")]
	ProtocolEntry_UnrealSeaBattleSectionFinishReq = 451,
	[OriginalName("ProtocolEntry_CliqueChallengeCollectReq")]
	ProtocolEntry_CliqueChallengeCollectReq = 400,
	[OriginalName("ProtocolEntry_GetPassLevelRecordSummaryInfoReq")]
	ProtocolEntry_GetPassLevelRecordSummaryInfoReq = 452,
	[OriginalName("ProtocolEntry_GetPassLevelRecordBattleRecordReq")]
	ProtocolEntry_GetPassLevelRecordBattleRecordReq = 453,
	[OriginalName("ProtocolEntry_BackFlowHeadlinesReceiveRewardReq")]
	ProtocolEntry_BackFlowHeadlinesReceiveRewardReq = 454,
	[OriginalName("ProtocolEntry_ActivityGetFreeLinearGiftRewardsReq")]
	ProtocolEntry_ActivityGetFreeLinearGiftRewardsReq = 455,
	[OriginalName("ProtocolEntry_TearlessGateUseFaBaoItemReq")]
	ProtocolEntry_TearlessGateUseFaBaoItemReq = 456,
	[OriginalName("ProtocolEntry_FaBaoUnlockReq")]
	ProtocolEntry_FaBaoUnlockReq = 457,
	[OriginalName("ProtocolEntry_FaBaoForgeActiveReq")]
	ProtocolEntry_FaBaoForgeActiveReq = 458,
	[OriginalName("ProtocolEntry_ProgressRewardReceiveReq")]
	ProtocolEntry_ProgressRewardReceiveReq = 459,
	[OriginalName("ProtocolEntry_CustomizedCharUnEquipSkillReq")]
	ProtocolEntry_CustomizedCharUnEquipSkillReq = 460,
	[OriginalName("ProtocolEntry_CustomizedCharEquipSkillReq")]
	ProtocolEntry_CustomizedCharEquipSkillReq = 461,
	[OriginalName("ProtocolEntry_CustomizedCharEquipScrollReq")]
	ProtocolEntry_CustomizedCharEquipScrollReq = 462,
	[OriginalName("ProtocolEntry_CustomizedCharUnEquipScrollReq")]
	ProtocolEntry_CustomizedCharUnEquipScrollReq = 463,
	[OriginalName("ProtocolEntry_CustomizedCharEquipSoulReq")]
	ProtocolEntry_CustomizedCharEquipSoulReq = 464,
	[OriginalName("ProtocolEntry_CustomizedCharUnEquipSoulReq")]
	ProtocolEntry_CustomizedCharUnEquipSoulReq = 465,
	[OriginalName("ProtocolEntry_CustomizedCharacterEnterReq")]
	ProtocolEntry_CustomizedCharacterEnterReq = 466,
	[OriginalName("ProtocolEntry_CustomizedCharacterLeaveReq")]
	ProtocolEntry_CustomizedCharacterLeaveReq = 467,
	[OriginalName("ProtocolEntry_CustomizedCharacterPlanCopyReq")]
	ProtocolEntry_CustomizedCharacterPlanCopyReq = 468,
	[OriginalName("ProtocolEntry_SBSectCharUnEquipSkillReq")]
	ProtocolEntry_SBSectCharUnEquipSkillReq = 469,
	[OriginalName("ProtocolEntry_SBSectCharEquipSkillReq")]
	ProtocolEntry_SBSectCharEquipSkillReq = 470,
	[OriginalName("ProtocolEntry_SBSectCharEquipScrollReq")]
	ProtocolEntry_SBSectCharEquipScrollReq = 471,
	[OriginalName("ProtocolEntry_SBSectCharUnEquipScrollReq")]
	ProtocolEntry_SBSectCharUnEquipScrollReq = 472,
	[OriginalName("ProtocolEntry_SBSectCharEquipSoulReq")]
	ProtocolEntry_SBSectCharEquipSoulReq = 473,
	[OriginalName("ProtocolEntry_SBSectCharUnEquipSoulReq")]
	ProtocolEntry_SBSectCharUnEquipSoulReq = 474,
	[OriginalName("ProtocolEntry_SBSectCharacterEnterReq")]
	ProtocolEntry_SBSectCharacterEnterReq = 475,
	[OriginalName("ProtocolEntry_SBSectCharacterLeaveReq")]
	ProtocolEntry_SBSectCharacterLeaveReq = 476,
	[OriginalName("ProtocolEntry_SBSectShiTuRelationReadyReq")]
	ProtocolEntry_SBSectShiTuRelationReadyReq = 477,
	[OriginalName("ProtocolEntry_SBSectTuDiChangeReq")]
	ProtocolEntry_SBSectTuDiChangeReq = 478,
	[OriginalName("ProtocolEntry_SBSectJoinSeasonReq")]
	ProtocolEntry_SBSectJoinSeasonReq = 479,
	[OriginalName("ProtocolEntry_SBSectBattleMatchReq")]
	ProtocolEntry_SBSectBattleMatchReq = 480,
	[OriginalName("ProtocolEntry_SBSectBattleMatchConfirmReq")]
	ProtocolEntry_SBSectBattleMatchConfirmReq = 481,
	[OriginalName("ProtocolEntry_SBSectOrganSurgeryStudyReq")]
	ProtocolEntry_SBSectOrganSurgeryStudyReq = 482,
	[OriginalName("ProtocolEntry_SBSectOrganUpgradeReq")]
	ProtocolEntry_SBSectOrganUpgradeReq = 483,
	[OriginalName("ProtocolEntry_SBSectClaimReputationRewardReq")]
	ProtocolEntry_SBSectClaimReputationRewardReq = 484,
	[OriginalName("ProtocolEntry_SBSectHuanShouCrystalStrengthenReq")]
	ProtocolEntry_SBSectHuanShouCrystalStrengthenReq = 490,
	[OriginalName("ProtocolEntry_SBSectHuanShouCrystalUpgradeReq")]
	ProtocolEntry_SBSectHuanShouCrystalUpgradeReq = 491,
	[OriginalName("ProtocolEntry_SBSectHuanShouCrystalReforgeReq")]
	ProtocolEntry_SBSectHuanShouCrystalReforgeReq = 492,
	[OriginalName("ProtocolEntry_SBSectHuanShouCrystalReforgeConfirmReq")]
	ProtocolEntry_SBSectHuanShouCrystalReforgeConfirmReq = 493,
	[OriginalName("ProtocolEntry_SBSectHuanShouPrefabChangeBaseReq")]
	ProtocolEntry_SBSectHuanShouPrefabChangeBaseReq = 494,
	[OriginalName("ProtocolEntry_SBSectHuanShouPrefabChangeCrystalPlanReq")]
	ProtocolEntry_SBSectHuanShouPrefabChangeCrystalPlanReq = 495,
	[OriginalName("ProtocolEntry_SBSectHuanShouPrefabChangeNameReq")]
	ProtocolEntry_SBSectHuanShouPrefabChangeNameReq = 496,
	[OriginalName("ProtocolEntry_SBSectHuanShouPrefabClearReq")]
	ProtocolEntry_SBSectHuanShouPrefabClearReq = 497,
	[OriginalName("ProtocolEntry_SBSectHuanShouCrystalPlanEquipCrystalReq")]
	ProtocolEntry_SBSectHuanShouCrystalPlanEquipCrystalReq = 498,
	[OriginalName("ProtocolEntry_SBSectHuanShouCrystalPlanUnequipCrystalReq")]
	ProtocolEntry_SBSectHuanShouCrystalPlanUnequipCrystalReq = 499,
	[OriginalName("ProtocolEntry_SBSectHuanShouCrystalPlanChangePlateReq")]
	ProtocolEntry_SBSectHuanShouCrystalPlanChangePlateReq = 500,
	[OriginalName("ProtocolEntry_SBSectHuanShouCrystalPlanChangeNameReq")]
	ProtocolEntry_SBSectHuanShouCrystalPlanChangeNameReq = 501,
	[OriginalName("ProtocolEntry_SBSectHuanShouCrystalPlanClearReq")]
	ProtocolEntry_SBSectHuanShouCrystalPlanClearReq = 502,
	[OriginalName("ProtocolEntry_SBSectHuanShouSaveSnapshotReq")]
	ProtocolEntry_SBSectHuanShouSaveSnapshotReq = 503,
	[OriginalName("ProtocolEntry_SBSectHuanShouTakeResourcePointReq")]
	ProtocolEntry_SBSectHuanShouTakeResourcePointReq = 504,
	[OriginalName("ProtocolEntry_SBSectHuanShouPrayReq")]
	ProtocolEntry_SBSectHuanShouPrayReq = 505,
	[OriginalName("ProtocolEntry_SBSectGetEmbattleRewardReq")]
	ProtocolEntry_SBSectGetEmbattleRewardReq = 506,
	[OriginalName("ProtocolEntry_SBSectSaveCityDefenceInfoReq")]
	ProtocolEntry_SBSectSaveCityDefenceInfoReq = 507,
	[OriginalName("ProtocolEntry_SBSectAttackCityStartReq")]
	ProtocolEntry_SBSectAttackCityStartReq = 508,
	[OriginalName("ProtocolEntry_SBSectAttackCityFinishReq")]
	ProtocolEntry_SBSectAttackCityFinishReq = 509,
	[OriginalName("ProtocolEntry_SBSectQuitChallengeReq")]
	ProtocolEntry_SBSectQuitChallengeReq = 510,
	[OriginalName("ProtocolEntry_SBSectRankListReq")]
	ProtocolEntry_SBSectRankListReq = 511,
	[OriginalName("ProtocolEntry_SBSectHomeStyleChangeReq")]
	ProtocolEntry_SBSectHomeStyleChangeReq = 512,
	[OriginalName("ProtocolEntry_SBSectPlaqueStyleChangeReq")]
	ProtocolEntry_SBSectPlaqueStyleChangeReq = 513,
	[OriginalName("ProtocolEntry_SBSectCityDefenceExportReq")]
	ProtocolEntry_SBSectCityDefenceExportReq = 514,
	[OriginalName("ProtocolEntry_SBSectCityDefenceGetReq")]
	ProtocolEntry_SBSectCityDefenceGetReq = 515,
	[OriginalName("ProtocolEntry_SBSectBattleRevengeReq")]
	ProtocolEntry_SBSectBattleRevengeReq = 516,
	[OriginalName("ProtocolEntry_SBSectHuanShouSaveFormationPrefabReq")]
	ProtocolEntry_SBSectHuanShouSaveFormationPrefabReq = 518,
	[OriginalName("ProtocolEntry_SBSectUserRankReq")]
	ProtocolEntry_SBSectUserRankReq = 517,
	[OriginalName("ProtocolEntry_SBSectHuanShouCrystalDecomposeReq")]
	ProtocolEntry_SBSectHuanShouCrystalDecomposeReq = 519,
	[OriginalName("ProtocolEntry_SBSectHuanShouCrystalGainFragRewardReq")]
	ProtocolEntry_SBSectHuanShouCrystalGainFragRewardReq = 520,
	[OriginalName("ProtocolEntry_ManualUnlockCardPoolReq")]
	ProtocolEntry_ManualUnlockCardPoolReq = 521,
	[OriginalName("ProtocolEntry_SBSectShareBattleRecordReq")]
	ProtocolEntry_SBSectShareBattleRecordReq = 522,
	[OriginalName("ProtocolEntry_SBSectGetAllChallengeReportReq")]
	ProtocolEntry_SBSectGetAllChallengeReportReq = 523,
	[OriginalName("ProtocolEntry_CommonBattleRecordGetReq")]
	ProtocolEntry_CommonBattleRecordGetReq = 524,
	[OriginalName("ProtocolEntry_SBSectDefenceTestBattleStartReq")]
	ProtocolEntry_SBSectDefenceTestBattleStartReq = 525,
	[OriginalName("ProtocolEntry_SBSectDefenceTestBattleFinishReq")]
	ProtocolEntry_SBSectDefenceTestBattleFinishReq = 526,
	[OriginalName("ProtocolEntry_PreviewLevelBattleStartReq")]
	ProtocolEntry_PreviewLevelBattleStartReq = 527,
	[OriginalName("ProtocolEntry_PreviewLevelBattleFinishReq")]
	ProtocolEntry_PreviewLevelBattleFinishReq = 528,
	[OriginalName("ProtocolEntry_GiftStoreItemExchangeReq")]
	ProtocolEntry_GiftStoreItemExchangeReq = 529,
	[OriginalName("ProtocolEntry_SouShenCardGroupSortReq")]
	ProtocolEntry_SouShenCardGroupSortReq = 530,
	[OriginalName("ProtocolEntry_SouShenSaveCardGroupReq")]
	ProtocolEntry_SouShenSaveCardGroupReq = 531,
	[OriginalName("ProtocolEntry_SouShenRenameCardGroupReq")]
	ProtocolEntry_SouShenRenameCardGroupReq = 532,
	[OriginalName("ProtocolEntry_SouShenDelCardGroupReq")]
	ProtocolEntry_SouShenDelCardGroupReq = 533,
	[OriginalName("ProtocolEntry_SouShenNewCardGroupReq")]
	ProtocolEntry_SouShenNewCardGroupReq = 534,
	[OriginalName("ProtocolEntry_SouShenCharCardEquipSkillReq")]
	ProtocolEntry_SouShenCharCardEquipSkillReq = 535,
	[OriginalName("ProtocolEntry_SouShenGuildHallRestReq")]
	ProtocolEntry_SouShenGuildHallRestReq = 536,
	[OriginalName("ProtocolEntry_SouShenCardComposeReq")]
	ProtocolEntry_SouShenCardComposeReq = 537,
	[OriginalName("ProtocolEntry_SouShenCardDecomposeReq")]
	ProtocolEntry_SouShenCardDecomposeReq = 538,
	[OriginalName("ProtocolEntry_SouShenCardGroupExportReq")]
	ProtocolEntry_SouShenCardGroupExportReq = 539,
	[OriginalName("ProtocolEntry_SouShenCardGroupExportGetReq")]
	ProtocolEntry_SouShenCardGroupExportGetReq = 540,
	[OriginalName("ProtocolEntry_SouShenBattleStartReq")]
	ProtocolEntry_SouShenBattleStartReq = 541,
	[OriginalName("ProtocolEntry_SouShenBattleFinishReq")]
	ProtocolEntry_SouShenBattleFinishReq = 542,
	[OriginalName("ProtocolEntry_SouShenCardGroupReplaceReq")]
	ProtocolEntry_SouShenCardGroupReplaceReq = 543,
	[OriginalName("ProtocolEntry_SouShenExploreNormalEventFinishReq")]
	ProtocolEntry_SouShenExploreNormalEventFinishReq = 544,
	[OriginalName("ProtocolEntry_SouShenMissionNPCCompleteReq")]
	ProtocolEntry_SouShenMissionNPCCompleteReq = 545,
	[OriginalName("ProtocolEntry_SouShenStoreSweepReq")]
	ProtocolEntry_SouShenStoreSweepReq = 546,
	[OriginalName("ProtocolEntry_SouShenAchievementGainRewardReq")]
	ProtocolEntry_SouShenAchievementGainRewardReq = 547,
	[OriginalName("ProtocolEntry_SouShenSaveExploreClientDataReq")]
	ProtocolEntry_SouShenSaveExploreClientDataReq = 548,
	[OriginalName("ProtocolEntry_SouShenPVPAlterEffectReq")]
	ProtocolEntry_SouShenPVPAlterEffectReq = 549,
	[OriginalName("ProtocolEntry_SouShenPVPGetWeekRewardReq")]
	ProtocolEntry_SouShenPVPGetWeekRewardReq = 550,
	[OriginalName("ProtocolEntry_SouShenPVPMatchingReq")]
	ProtocolEntry_SouShenPVPMatchingReq = 551,
	[OriginalName("ProtocolEntry_SouShenPVPCancelMatchingReq")]
	ProtocolEntry_SouShenPVPCancelMatchingReq = 552,
	[OriginalName("ProtocolEntry_SouShenCardGroupAddCharReq")]
	ProtocolEntry_SouShenCardGroupAddCharReq = 553,
	[OriginalName("ProtocolEntry_DailyMissionGetScoreRewardReq")]
	ProtocolEntry_DailyMissionGetScoreRewardReq = 554,
	[OriginalName("ProtocolEntry_AppointStartReq")]
	ProtocolEntry_AppointStartReq = 555,
	[OriginalName("ProtocolEntry_AppointCancelReq")]
	ProtocolEntry_AppointCancelReq = 556,
	[OriginalName("ProtocolEntry_AppointSetUseDailyRewardTimesReq")]
	ProtocolEntry_AppointSetUseDailyRewardTimesReq = 557,
	[OriginalName("ProtocolEntry_AppointSetPreferDailyRewardTimesReq")]
	ProtocolEntry_AppointSetPreferDailyRewardTimesReq = 558,
	[OriginalName("ProtocolEntry_AppointAddEngeryFishReq")]
	ProtocolEntry_AppointAddEngeryFishReq = 559,
	[OriginalName("ProtocolEntry_SouShenShareBattleRecordReq")]
	ProtocolEntry_SouShenShareBattleRecordReq = 560,
	[OriginalName("ProtocolEntry_SouShenSelectCardGroupReq")]
	ProtocolEntry_SouShenSelectCardGroupReq = 561,
	[OriginalName("ProtocolEntry_SoulFilterPlanAddReq")]
	ProtocolEntry_SoulFilterPlanAddReq = 562,
	[OriginalName("ProtocolEntry_SoulFilterPlanUpdateReq")]
	ProtocolEntry_SoulFilterPlanUpdateReq = 563,
	[OriginalName("ProtocolEntry_SoulFilterPlanRenameReq")]
	ProtocolEntry_SoulFilterPlanRenameReq = 564,
	[OriginalName("ProtocolEntry_SoulFilterPlanRemoveReq")]
	ProtocolEntry_SoulFilterPlanRemoveReq = 565,
	[OriginalName("ProtocolEntry_SoulFilterPlanExportReq")]
	ProtocolEntry_SoulFilterPlanExportReq = 566,
	[OriginalName("ProtocolEntry_SoulFilterPlanGetExportedInfoReq")]
	ProtocolEntry_SoulFilterPlanGetExportedInfoReq = 567,
	[OriginalName("ProtocolEntry_SoulFilterPlanImportReq")]
	ProtocolEntry_SoulFilterPlanImportReq = 568,
	[OriginalName("ProtocolEntry_AppointResetReq")]
	ProtocolEntry_AppointResetReq = 569,
	[OriginalName("ProtocolEntry_StoreSweepReq")]
	ProtocolEntry_StoreSweepReq = 570,
	[OriginalName("ProtocolEntry_XiyouBossBattleStartReq")]
	ProtocolEntry_XiyouBossBattleStartReq = 571,
	[OriginalName("ProtocolEntry_XiyouBossBattleFinishReq")]
	ProtocolEntry_XiyouBossBattleFinishReq = 572,
	[OriginalName("ProtocolEntry_XiyouGameRecordSaveReq")]
	ProtocolEntry_XiyouGameRecordSaveReq = 574,
	[OriginalName("ProtocolEntry_XiyouGameRecordDeleteReq")]
	ProtocolEntry_XiyouGameRecordDeleteReq = 575,
	[OriginalName("ProtocolEntry_XiyouFacultyStudyReq")]
	ProtocolEntry_XiyouFacultyStudyReq = 576,
	[OriginalName("ProtocolEntry_CharSkinUnlockReq")]
	ProtocolEntry_CharSkinUnlockReq = 577,
	[OriginalName("ProtocolEntry_XiyouStartGameReq")]
	ProtocolEntry_XiyouStartGameReq = 578,
	[OriginalName("ProtocolEntry_XiyouFinishGameReq")]
	ProtocolEntry_XiyouFinishGameReq = 579,
	[OriginalName("ProtocolEntry_XiyouSelectWayPointReq")]
	ProtocolEntry_XiyouSelectWayPointReq = 580,
	[OriginalName("ProtocolEntry_XiyouWayPointShopBuyReq")]
	ProtocolEntry_XiyouWayPointShopBuyReq = 581,
	[OriginalName("ProtocolEntry_XiyouWayPointGetRewardReq")]
	ProtocolEntry_XiyouWayPointGetRewardReq = 582,
	[OriginalName("ProtocolEntry_XiyouWayPointCompleteEventReq")]
	ProtocolEntry_XiyouWayPointCompleteEventReq = 583,
	[OriginalName("ProtocolEntry_XiyouOpenCardPackReq")]
	ProtocolEntry_XiyouOpenCardPackReq = 584,
	[OriginalName("ProtocolEntry_XiyouPackChooseCardReq")]
	ProtocolEntry_XiyouPackChooseCardReq = 585,
	[OriginalName("ProtocolEntry_XiyouWayPointBattleStartReq")]
	ProtocolEntry_XiyouWayPointBattleStartReq = 586,
	[OriginalName("ProtocolEntry_XiyouWayPointBattleFinishReq")]
	ProtocolEntry_XiyouWayPointBattleFinishReq = 587,
	[OriginalName("ProtocolEntry_SouShenSelectCardReq")]
	ProtocolEntry_SouShenSelectCardReq = 588,
	[OriginalName("ProtocolEntry_SouShenComposeCardReq")]
	ProtocolEntry_SouShenComposeCardReq = 589,
	[OriginalName("ProtocolEntry_SouShenActiveTaskRewardGetReq")]
	ProtocolEntry_SouShenActiveTaskRewardGetReq = 590,
	[OriginalName("ProtocolEntry_NoviceMissionReceiveExtraRewardReq")]
	ProtocolEntry_NoviceMissionReceiveExtraRewardReq = 591,
	[OriginalName("ProtocolEntry_MountainSweepReq")]
	ProtocolEntry_MountainSweepReq = 592,
	[OriginalName("ProtocolEntry_GuildBattleSetAttackInstructionReq")]
	ProtocolEntry_GuildBattleSetAttackInstructionReq = 593,
	[OriginalName("ProtocolEntry_GuildBattlePveSweepReq")]
	ProtocolEntry_GuildBattlePveSweepReq = 594,
	[OriginalName("ProtocolEntry_HomeAutoOpenReq")]
	ProtocolEntry_HomeAutoOpenReq = 595,
	[OriginalName("ProtocolEntry_HomeAutoCloseReq")]
	ProtocolEntry_HomeAutoCloseReq = 596,
	[OriginalName("ProtocolEntry_HomeAutoDataUpdateReq")]
	ProtocolEntry_HomeAutoDataUpdateReq = 597,
	[OriginalName("ProtocolEntry_HomeAutoGetRewardReq")]
	ProtocolEntry_HomeAutoGetRewardReq = 598,
	[OriginalName("ProtocolEntry_HomeTravelCancelAllReq")]
	ProtocolEntry_HomeTravelCancelAllReq = 599,
	[OriginalName("ProtocolEntry_EquipSeparatorEnterReq")]
	ProtocolEntry_EquipSeparatorEnterReq = 600,
	[OriginalName("ProtocolEntry_EquipSeparatorEquipSkillReq")]
	ProtocolEntry_EquipSeparatorEquipSkillReq = 601,
	[OriginalName("ProtocolEntry_EquipSeparatorEquipScrollReq")]
	ProtocolEntry_EquipSeparatorEquipScrollReq = 602,
	[OriginalName("ProtocolEntry_EquipSeparatorEquipSoulReq")]
	ProtocolEntry_EquipSeparatorEquipSoulReq = 603,
	[OriginalName("ProtocolEntry_EquipSeparatorEquipFabaoReq")]
	ProtocolEntry_EquipSeparatorEquipFabaoReq = 604,
	[OriginalName("ProtocolEntry_EquipSeparatorBigStarSelectReq")]
	ProtocolEntry_EquipSeparatorBigStarSelectReq = 605,
	[OriginalName("ProtocolEntry_EquipSeparatorSoulPlanApplyReq")]
	ProtocolEntry_EquipSeparatorSoulPlanApplyReq = 606,
	[OriginalName("ProtocolEntry_EquipSeparatorJewelryPlanApplyReq")]
	ProtocolEntry_EquipSeparatorJewelryPlanApplyReq = 607,
	[OriginalName("ProtocolEntry_EquipSeparatorEntitySyncReq")]
	ProtocolEntry_EquipSeparatorEntitySyncReq = 608,
	[OriginalName("ProtocolEntry_EquipSeparatorCharacterSyncReq")]
	ProtocolEntry_EquipSeparatorCharacterSyncReq = 609,
	[OriginalName("ProtocolEntry_RiftReviewSectionStartReq")]
	ProtocolEntry_RiftReviewSectionStartReq = 610,
	[OriginalName("ProtocolEntry_RiftReviewBattleSectionFinishedReq")]
	ProtocolEntry_RiftReviewBattleSectionFinishedReq = 611,
	[OriginalName("ProtocolEntry_CharacterExclusiveMaterialExchangeReq")]
	ProtocolEntry_CharacterExclusiveMaterialExchangeReq = 612,
	[OriginalName("ProtocolEntry_HomeAutoAllMutexPlantCancelReq")]
	ProtocolEntry_HomeAutoAllMutexPlantCancelReq = 613,
	[OriginalName("ProtocolEntry_JiuruCompanionBattleStartReq")]
	ProtocolEntry_JiuruCompanionBattleStartReq = 614,
	[OriginalName("ProtocolEntry_JiuruCompanionBattleFinishReq")]
	ProtocolEntry_JiuruCompanionBattleFinishReq = 615,
	[OriginalName("ProtocolEntry_JiuruCompanionResetReq")]
	ProtocolEntry_JiuruCompanionResetReq = 616,
	[OriginalName("ProtocolEntry_FriendAidCharacterFormationCancelReq")]
	ProtocolEntry_FriendAidCharacterFormationCancelReq = 617,
	[OriginalName("ProtocolEntry_InnerForceRefinedOneClickReq")]
	ProtocolEntry_InnerForceRefinedOneClickReq = 618,
	[OriginalName("ProtocolEntry_JiuruCompanionSweepReq")]
	ProtocolEntry_JiuruCompanionSweepReq = 619,
	[OriginalName("ProtocolEntry_KillEffectSkinChangeReq")]
	ProtocolEntry_KillEffectSkinChangeReq = 620,
	[OriginalName("ProtocolEntry_RiftReviewAchievementDialogueReq")]
	ProtocolEntry_RiftReviewAchievementDialogueReq = 621,
	[OriginalName("ProtocolEntry_FaBaoChallengeBattleStartReq")]
	ProtocolEntry_FaBaoChallengeBattleStartReq = 622,
	[OriginalName("ProtocolEntry_FaBaoChallengeBattleFinishReq")]
	ProtocolEntry_FaBaoChallengeBattleFinishReq = 623,
	[OriginalName("ProtocolEntry_EightDiagramBattleStartReq")]
	ProtocolEntry_EightDiagramBattleStartReq = 624,
	[OriginalName("ProtocolEntry_EightDiagramBattleFinishReq")]
	ProtocolEntry_EightDiagramBattleFinishReq = 625,
	[OriginalName("ProtocolEntry_EightDiagramLevelResetReq")]
	ProtocolEntry_EightDiagramLevelResetReq = 626,
	[OriginalName("ProtocolEntry_DivineWeaponEnhanceOneClickUpgradeReq")]
	ProtocolEntry_DivineWeaponEnhanceOneClickUpgradeReq = 627,
	[OriginalName("ProtocolEntry_CliqueChallengeLinBaoMatCollectReq")]
	ProtocolEntry_CliqueChallengeLinBaoMatCollectReq = 628,
	[OriginalName("ProtocolEntry_AbyssReappearBattleStartReq")]
	ProtocolEntry_AbyssReappearBattleStartReq = 629,
	[OriginalName("ProtocolEntry_AbyssReappearBattleFinishReq")]
	ProtocolEntry_AbyssReappearBattleFinishReq = 630,
	[OriginalName("ProtocolEntry_AbyssReappearReceiveDamageRewardReq")]
	ProtocolEntry_AbyssReappearReceiveDamageRewardReq = 631,
	[OriginalName("ProtocolEntry_AbyssReappearQueryTopDamageCompletedInfoReq")]
	ProtocolEntry_AbyssReappearQueryTopDamageCompletedInfoReq = 632,
	[OriginalName("ProtocolEntry_ItemTreasureBoxAutoDecomposeReq")]
	ProtocolEntry_ItemTreasureBoxAutoDecomposeReq = 633,
	[OriginalName("ProtocolEntry_FaBaoLinbaoFragmentExchangeReq")]
	ProtocolEntry_FaBaoLinbaoFragmentExchangeReq = 634,
	[OriginalName("ProtocolEntry_CloudGalleryBattleInitReq")]
	ProtocolEntry_CloudGalleryBattleInitReq = 635,
	[OriginalName("ProtocolEntry_CloudGalleryBattleStartReq")]
	ProtocolEntry_CloudGalleryBattleStartReq = 636,
	[OriginalName("ProtocolEntry_CloudGalleryBattleFinishReq")]
	ProtocolEntry_CloudGalleryBattleFinishReq = 637,
	[OriginalName("ProtocolEntry_CloudGalleryReceiveScoreRewardReq")]
	ProtocolEntry_CloudGalleryReceiveScoreRewardReq = 638,
	[OriginalName("ProtocolEntry_FengShenStartRoundReq")]
	ProtocolEntry_FengShenStartRoundReq = 639,
	[OriginalName("ProtocolEntry_FengShenGiveUpRoundReq")]
	ProtocolEntry_FengShenGiveUpRoundReq = 640,
	[OriginalName("ProtocolEntry_FengShenSelectAssistReq")]
	ProtocolEntry_FengShenSelectAssistReq = 641,
	[OriginalName("ProtocolEntry_FengShenEquipSkillReq")]
	ProtocolEntry_FengShenEquipSkillReq = 642,
	[OriginalName("ProtocolEntry_FengShenUnequipSkillReq")]
	ProtocolEntry_FengShenUnequipSkillReq = 643,
	[OriginalName("ProtocolEntry_FengShenPracticeReq")]
	ProtocolEntry_FengShenPracticeReq = 644,
	[OriginalName("ProtocolEntry_FengShenHandleEventReq")]
	ProtocolEntry_FengShenHandleEventReq = 645,
	[OriginalName("ProtocolEntry_FengShenIntoNextDayReq")]
	ProtocolEntry_FengShenIntoNextDayReq = 646,
	[OriginalName("ProtocolEntry_FengShenSelectFaBaoReq")]
	ProtocolEntry_FengShenSelectFaBaoReq = 647,
	[OriginalName("ProtocolEntry_FengShenStartBattleReq")]
	ProtocolEntry_FengShenStartBattleReq = 648,
	[OriginalName("ProtocolEntry_FengShenFinishBattleReq")]
	ProtocolEntry_FengShenFinishBattleReq = 649,
	[OriginalName("ProtocolEntry_CliqueChallengeSparringMatchGetRewardReq")]
	ProtocolEntry_CliqueChallengeSparringMatchGetRewardReq = 650,
	[OriginalName("ProtocolEntry_CloudGalleryBattleResetReq")]
	ProtocolEntry_CloudGalleryBattleResetReq = 651,
	[OriginalName("ProtocolEntry_FengShenTrainingInstructionUpgradeReq")]
	ProtocolEntry_FengShenTrainingInstructionUpgradeReq = 652,
	[OriginalName("ProtocolEntry_FengShenTrainingReq")]
	ProtocolEntry_FengShenTrainingReq = 653,
	[OriginalName("ProtocolEntry_HeadBattleShowSetReq")]
	ProtocolEntry_HeadBattleShowSetReq = 654,
	[OriginalName("ProtocolEntry_AccumulateSelectCardReceiveRewardsReq")]
	ProtocolEntry_AccumulateSelectCardReceiveRewardsReq = 655,
	[OriginalName("ProtocolEntry_CrosswordSentenceGameFinishReq")]
	ProtocolEntry_CrosswordSentenceGameFinishReq = 656,
	[OriginalName("ProtocolEntry_CrosswordBattleStartReq")]
	ProtocolEntry_CrosswordBattleStartReq = 657,
	[OriginalName("ProtocolEntry_CrosswordBattleFinishReq")]
	ProtocolEntry_CrosswordBattleFinishReq = 658,
	[OriginalName("ProtocolEntry_HotSpringStartGameReq")]
	ProtocolEntry_HotSpringStartGameReq = 659,
	[OriginalName("ProtocolEntry_HotSpringFinishGameReq")]
	ProtocolEntry_HotSpringFinishGameReq = 660,
	[OriginalName("ProtocolEntry_HotSpringCancelGameReq")]
	ProtocolEntry_HotSpringCancelGameReq = 661,
	[OriginalName("ProtocolEntry_HotSpringGetRoleFeelingRewardReq")]
	ProtocolEntry_HotSpringGetRoleFeelingRewardReq = 662,
	[OriginalName("ProtocolEntry_HotSpringGetBroadcastInfoReq")]
	ProtocolEntry_HotSpringGetBroadcastInfoReq = 663,
	[OriginalName("ProtocolEntry_AbysslChallengeNewHardBattleStartReq")]
	ProtocolEntry_AbysslChallengeNewHardBattleStartReq = 664,
	[OriginalName("ProtocolEntry_AbysslChallengeNewHardBattleFinishReq")]
	ProtocolEntry_AbysslChallengeNewHardBattleFinishReq = 665,
	[OriginalName("ProtocolEntry_AbysslChallengeNewHardSweepReq")]
	ProtocolEntry_AbysslChallengeNewHardSweepReq = 666,
	[OriginalName("ProtocolEntry_AbysslChallengeNewHardSetCharOfPosReq")]
	ProtocolEntry_AbysslChallengeNewHardSetCharOfPosReq = 667,
	[OriginalName("ProtocolEntry_AbysslChallengeNewHardSweepRewardReq")]
	ProtocolEntry_AbysslChallengeNewHardSweepRewardReq = 668,
	[OriginalName("ProtocolEntry_SoulSuhunReq")]
	ProtocolEntry_SoulSuhunReq = 669,
	[OriginalName("ProtocolEntry_AbysslChallengeNewHardTopDamageCompletedInfoReq")]
	ProtocolEntry_AbysslChallengeNewHardTopDamageCompletedInfoReq = 670,
	[OriginalName("ProtocolEntry_OperationalActivityGainRewardBatchReq")]
	ProtocolEntry_OperationalActivityGainRewardBatchReq = 671,
	[OriginalName("ProtocolEntry_CharacterGodDemonCharJoinReq")]
	ProtocolEntry_CharacterGodDemonCharJoinReq = 672,
	[OriginalName("ProtocolEntry_EquipSeparatorGodDemonCharJoinReq")]
	ProtocolEntry_EquipSeparatorGodDemonCharJoinReq = 673,
	[OriginalName("ProtocolEntry_SelectWishJewelryReq")]
	ProtocolEntry_SelectWishJewelryReq = 674,
	[OriginalName("ProtocolEntry_SelectWishJewelrySetTrackItemReq")]
	ProtocolEntry_SelectWishJewelrySetTrackItemReq = 675,
	[OriginalName("ProtocolEntry_CharacterAchievementUseTicketReq")]
	ProtocolEntry_CharacterAchievementUseTicketReq = 676,
	[OriginalName("ProtocolEntry_CharacterFragmentLockReq")]
	ProtocolEntry_CharacterFragmentLockReq = 677,
	[OriginalName("ProtocolEntry_BossChallengeExFormationSetReq")]
	ProtocolEntry_BossChallengeExFormationSetReq = 678,
	[OriginalName("ProtocolEntry_GDTribulationBattleStartReq")]
	ProtocolEntry_GDTribulationBattleStartReq = 679,
	[OriginalName("ProtocolEntry_GDTribulationBattleFinishReq")]
	ProtocolEntry_GDTribulationBattleFinishReq = 680,
	[OriginalName("ProtocolEntry_GDTribulationBattleRecordResetReq")]
	ProtocolEntry_GDTribulationBattleRecordResetReq = 681,
	[OriginalName("ProtocolEntry_GDTribulationLimitTreasureGetReq")]
	ProtocolEntry_GDTribulationLimitTreasureGetReq = 682,
	[OriginalName("ProtocolEntry_GDTribulationBossBattleCreditGetReq")]
	ProtocolEntry_GDTribulationBossBattleCreditGetReq = 683,
	[OriginalName("ProtocolEntry_GDTribulationFaBaoUnlockReq")]
	ProtocolEntry_GDTribulationFaBaoUnlockReq = 684,
	[OriginalName("ProtocolEntry_GDTribulationFaBaoEquipReq")]
	ProtocolEntry_GDTribulationFaBaoEquipReq = 685,
	[OriginalName("ProtocolEntry_GDTribulationFaBaoResetReq")]
	ProtocolEntry_GDTribulationFaBaoResetReq = 686,
	[OriginalName("ProtocolEntry_GDTribulationSPCharInnerUpReq")]
	ProtocolEntry_GDTribulationSPCharInnerUpReq = 687,
	[OriginalName("ProtocolEntry_GDTribulationSPCharStudy3CSkillReq")]
	ProtocolEntry_GDTribulationSPCharStudy3CSkillReq = 688,
	[OriginalName("ProtocolEntry_GDTribulationSPCharEquipTreasureReq")]
	ProtocolEntry_GDTribulationSPCharEquipTreasureReq = 689,
	[OriginalName("ProtocolEntry_GDTribulationSPCharResetReq")]
	ProtocolEntry_GDTribulationSPCharResetReq = 690,
	[OriginalName("ProtocolEntry_GDTribulationBossBattleRecordInfoReq")]
	ProtocolEntry_GDTribulationBossBattleRecordInfoReq = 691,
	[OriginalName("ProtocolEntry_BossChallengeExFormationResetReq")]
	ProtocolEntry_BossChallengeExFormationResetReq = 692,
	[OriginalName("ProtocolEntry_RelicBattleStartBattleReq")]
	ProtocolEntry_RelicBattleStartBattleReq = 693,
	[OriginalName("ProtocolEntry_RelicBattleFinishBattleReq")]
	ProtocolEntry_RelicBattleFinishBattleReq = 694,
	[OriginalName("ProtocolEntry_RelicBattleResetBattleReq")]
	ProtocolEntry_RelicBattleResetBattleReq = 695,
	[OriginalName("ProtocolEntry_RelicBattleRecordGetReq")]
	ProtocolEntry_RelicBattleRecordGetReq = 696,
	[OriginalName("ProtocolEntry_AppointAddBoxEnergyReq")]
	ProtocolEntry_AppointAddBoxEnergyReq = 697,
	[OriginalName("ProtocolEntry_EnergyBoxMoveReq")]
	ProtocolEntry_EnergyBoxMoveReq = 698,
	[OriginalName("ProtocolEntry_RelicBattleHisEntryGetRankReq")]
	ProtocolEntry_RelicBattleHisEntryGetRankReq = 699,
	[OriginalName("ProtocolEntry_GiftStoreClientTriggerItemUnlockReq")]
	ProtocolEntry_GiftStoreClientTriggerItemUnlockReq = 700,
	[OriginalName("ProtocolEntry_CTriditionalStyleBattleStartReq")]
	ProtocolEntry_CTriditionalStyleBattleStartReq = 701,
	[OriginalName("ProtocolEntry_CTriditionalStyleBattleFinishReq")]
	ProtocolEntry_CTriditionalStyleBattleFinishReq = 702,
	[OriginalName("ProtocolEntry_CTriditionalStyleRecordGetReq")]
	ProtocolEntry_CTriditionalStyleRecordGetReq = 703,
	[OriginalName("ProtocolEntry_GDTribulationStrengthLevelUpReq")]
	ProtocolEntry_GDTribulationStrengthLevelUpReq = 704,
	[OriginalName("ProtocolEntry_GDTribulationChallengeGetRewardReq")]
	ProtocolEntry_GDTribulationChallengeGetRewardReq = 705,
	[OriginalName("ProtocolEntry_BotGamePlayerJoinReq")]
	ProtocolEntry_BotGamePlayerJoinReq = 706,
	[OriginalName("ProtocolEntry_BotGameFormationUpdateReq")]
	ProtocolEntry_BotGameFormationUpdateReq = 707,
	[OriginalName("ProtocolEntry_BotGameGetBotListReq")]
	ProtocolEntry_BotGameGetBotListReq = 708,
	[OriginalName("ProtocolEntry_BotGameBotReq")]
	ProtocolEntry_BotGameBotReq = 709,
	[OriginalName("ProtocolEntry_BotGameGetSeasonReq")]
	ProtocolEntry_BotGameGetSeasonReq = 710,
	[OriginalName("ProtocolEntry_BotGameGetMissionRewardReq")]
	ProtocolEntry_BotGameGetMissionRewardReq = 711,
	[OriginalName("ProtocolEntry_BotGameBattleStartReq")]
	ProtocolEntry_BotGameBattleStartReq = 712,
	[OriginalName("ProtocolEntry_BotGameBattleFinishReq")]
	ProtocolEntry_BotGameBattleFinishReq = 713,
	[OriginalName("ProtocolEntry_BotGameGetMyBotInfoReq")]
	ProtocolEntry_BotGameGetMyBotInfoReq = 714,
	[OriginalName("ProtocolEntry_BotGameGetBattleMissionRewardReq")]
	ProtocolEntry_BotGameGetBattleMissionRewardReq = 715,
	[OriginalName("ProtocolEntry_BotGameBattleRewardGetReq")]
	ProtocolEntry_BotGameBattleRewardGetReq = 716,
	[OriginalName("ProtocolEntry_BotGamePlayerInfoGetReq")]
	ProtocolEntry_BotGamePlayerInfoGetReq = 717,
	[OriginalName("ProtocolEntry_BotGameRankQueryReq")]
	ProtocolEntry_BotGameRankQueryReq = 718,
	[OriginalName("ProtocolEntry_BotGameGetCompeteUsersReq")]
	ProtocolEntry_BotGameGetCompeteUsersReq = 719,
	[OriginalName("ProtocolEntry_DustOfTimeRecycleCharacterFragmentsReq")]
	ProtocolEntry_DustOfTimeRecycleCharacterFragmentsReq = 720,
	[OriginalName("ProtocolEntry_BotGamePreviewBotReq")]
	ProtocolEntry_BotGamePreviewBotReq = 721,
	[OriginalName("ProtocolEntry_VoteDoOnceReq")]
	ProtocolEntry_VoteDoOnceReq = 722,
	[OriginalName("ProtocolEntry_VoteQueryResultReq")]
	ProtocolEntry_VoteQueryResultReq = 723,
	[OriginalName("ProtocolEntry_VoteGetTicketReq")]
	ProtocolEntry_VoteGetTicketReq = 724,
	[OriginalName("ProtocolEntry_PeakArenaBloodTitleUnlockReq")]
	ProtocolEntry_PeakArenaBloodTitleUnlockReq = 726,
	[OriginalName("ProtocolEntry_PeakArenaAchieveTagSetReq")]
	ProtocolEntry_PeakArenaAchieveTagSetReq = 727,
	[OriginalName("ProtocolEntry_JiuRuProBattleStartReq")]
	ProtocolEntry_JiuRuProBattleStartReq = 728,
	[OriginalName("ProtocolEntry_JiuRuProBattleFinishReq")]
	ProtocolEntry_JiuRuProBattleFinishReq = 729,
	[OriginalName("ProtocolEntry_JiuRuProBattleRecordInfoReq")]
	ProtocolEntry_JiuRuProBattleRecordInfoReq = 730,
	[OriginalName("ProtocolEntry_BotGameGetChampionsReq")]
	ProtocolEntry_BotGameGetChampionsReq = 731,
	[OriginalName("ProtocolEntry_CelebrityStoryStartReq")]
	ProtocolEntry_CelebrityStoryStartReq = 732,
	[OriginalName("ProtocolEntry_CelebrityStoryCancelReq")]
	ProtocolEntry_CelebrityStoryCancelReq = 733,
	[OriginalName("ProtocolEntry_CelebrityStoryNextYearReq")]
	ProtocolEntry_CelebrityStoryNextYearReq = 734,
	[OriginalName("ProtocolEntry_CelebrityStoryBattleRecordInfoReq")]
	ProtocolEntry_CelebrityStoryBattleRecordInfoReq = 735,
	[OriginalName("ProtocolEntry_BotGameBattleRewardStartReq")]
	ProtocolEntry_BotGameBattleRewardStartReq = 736,
	[OriginalName("ProtocolEntry_BotGameBattleRewardFinishReq")]
	ProtocolEntry_BotGameBattleRewardFinishReq = 737,
	[OriginalName("ProtocolEntry_PVPLobbyRoomCreateReq")]
	ProtocolEntry_PVPLobbyRoomCreateReq = 738,
	[OriginalName("ProtocolEntry_PVPLobbyRoomModifyReq")]
	ProtocolEntry_PVPLobbyRoomModifyReq = 739,
	[OriginalName("ProtocolEntry_PVPLobbyRoomIgnoreCharReq")]
	ProtocolEntry_PVPLobbyRoomIgnoreCharReq = 740,
	[OriginalName("ProtocolEntry_PVPLobbyRoomJoinReq")]
	ProtocolEntry_PVPLobbyRoomJoinReq = 741,
	[OriginalName("ProtocolEntry_PVPLobbyRoomQuitReq")]
	ProtocolEntry_PVPLobbyRoomQuitReq = 742,
	[OriginalName("ProtocolEntry_PVPLobbyRoomReadyReq")]
	ProtocolEntry_PVPLobbyRoomReadyReq = 743,
	[OriginalName("ProtocolEntry_PVPLobbyTeamBoxSetReq")]
	ProtocolEntry_PVPLobbyTeamBoxSetReq = 744,
	[OriginalName("ProtocolEntry_PVPLobbyRoomQueryReq")]
	ProtocolEntry_PVPLobbyRoomQueryReq = 745,
	[OriginalName("ProtocolEntry_PVPLobbyRoomKickOffReq")]
	ProtocolEntry_PVPLobbyRoomKickOffReq = 746,
	[OriginalName("ProtocolEntry_PVPLobbyGetBattleRecordReq")]
	ProtocolEntry_PVPLobbyGetBattleRecordReq = 747,
	[OriginalName("ProtocolEntry_PVPLobbyChatReq")]
	ProtocolEntry_PVPLobbyChatReq = 748,
	[OriginalName("ProtocolEntry_BotGameAssistAllUsersGetReq")]
	ProtocolEntry_BotGameAssistAllUsersGetReq = 749,
	[OriginalName("ProtocolEntry_BotGameAssistGetCharsReq")]
	ProtocolEntry_BotGameAssistGetCharsReq = 750,
	[OriginalName("ProtocolEntry_BotGameAssistSelectCharReq")]
	ProtocolEntry_BotGameAssistSelectCharReq = 751,
	[OriginalName("ProtocolEntry_BotGameAssistCharConfirmReq")]
	ProtocolEntry_BotGameAssistCharConfirmReq = 752,
	[OriginalName("ProtocolEntry_CharacterSkinReClaimGetReq")]
	ProtocolEntry_CharacterSkinReClaimGetReq = 753,
	[OriginalName("ProtocolEntry_CharacterReInforceUnlockReq")]
	ProtocolEntry_CharacterReInforceUnlockReq = 754,
	[OriginalName("ProtocolEntry_UnrealSeaAnniversaryNewFinishReq")]
	ProtocolEntry_UnrealSeaAnniversaryNewFinishReq = 755,
	[OriginalName("ProtocolEntry_UnrealSeaAnniversaryActionFinishReq")]
	ProtocolEntry_UnrealSeaAnniversaryActionFinishReq = 756,
	[OriginalName("ProtocolEntry_OldWorldClassisWeeklyTreasureBoxGetReq")]
	ProtocolEntry_OldWorldClassisWeeklyTreasureBoxGetReq = 757,
	[OriginalName("ProtocolEntry_OldWorldClassisWeeklyCurrencyGetReq")]
	ProtocolEntry_OldWorldClassisWeeklyCurrencyGetReq = 758,
	[OriginalName("ProtocolEntry_CharacterFastUpgradeReq")]
	ProtocolEntry_CharacterFastUpgradeReq = 759,
	[OriginalName("ProtocolEntry_ShrineShowChangeReq")]
	ProtocolEntry_ShrineShowChangeReq = 760,
	[OriginalName("ProtocolEntry_SimulationGameOperateReq")]
	ProtocolEntry_SimulationGameOperateReq = 761,
	[OriginalName("ProtocolEntry_SimulationGameAssignActorReq")]
	ProtocolEntry_SimulationGameAssignActorReq = 762,
	[OriginalName("ProtocolEntry_SimulationGameRecruitActorReq")]
	ProtocolEntry_SimulationGameRecruitActorReq = 763,
	[OriginalName("ProtocolEntry_SimulationGameUpgradeTechReq")]
	ProtocolEntry_SimulationGameUpgradeTechReq = 764,
	[OriginalName("ProtocolEntry_SimulationGameLikeCommentReq")]
	ProtocolEntry_SimulationGameLikeCommentReq = 765,
	[OriginalName("ProtocolEntry_CharSkillEffectChangeReq")]
	ProtocolEntry_CharSkillEffectChangeReq = 766,
	[OriginalName("ProtocolEntry_SimulationGameGetExpectedIncomeReq")]
	ProtocolEntry_SimulationGameGetExpectedIncomeReq = 767,
	[OriginalName("ProtocolEntry_CampMusicSelectReq")]
	ProtocolEntry_CampMusicSelectReq = 768,
	[OriginalName("ProtocolEntry_GDTribulationChangeLeaderReq")]
	ProtocolEntry_GDTribulationChangeLeaderReq = 769,
	[OriginalName("ProtocolEntry_PeakArenaAllSeasonChampionsReq")]
	ProtocolEntry_PeakArenaAllSeasonChampionsReq = 770,
	[OriginalName("ProtocolEntry_WuDaoCupSelectDifficultyReq")]
	ProtocolEntry_WuDaoCupSelectDifficultyReq = 771,
	[OriginalName("ProtocolEntry_WuDaoCupBattleStartReq")]
	ProtocolEntry_WuDaoCupBattleStartReq = 772,
	[OriginalName("ProtocolEntry_WuDaoCupBattleFinishReq")]
	ProtocolEntry_WuDaoCupBattleFinishReq = 773,
	[OriginalName("ProtocolEntry_WuDaoCupSweepReq")]
	ProtocolEntry_WuDaoCupSweepReq = 774,
	[OriginalName("ProtocolEntry_WuDaoCupResetReq")]
	ProtocolEntry_WuDaoCupResetReq = 775,
	[OriginalName("ProtocolEntry_WuDaoCupSetChampionReq")]
	ProtocolEntry_WuDaoCupSetChampionReq = 776,
	[OriginalName("ProtocolEntry_TianYaoYiGeJourneyStartReq")]
	ProtocolEntry_TianYaoYiGeJourneyStartReq = 777,
	[OriginalName("ProtocolEntry_TianYaoYiGeJourneyGiveUpReq")]
	ProtocolEntry_TianYaoYiGeJourneyGiveUpReq = 778,
	[OriginalName("ProtocolEntry_TianYaoYiGeChapterEnterReq")]
	ProtocolEntry_TianYaoYiGeChapterEnterReq = 779,
	[OriginalName("ProtocolEntry_TianYaoYiGeEventEnterReq")]
	ProtocolEntry_TianYaoYiGeEventEnterReq = 780,
	[OriginalName("ProtocolEntry_TianYaoYiGeAdventureOptionSelectReq")]
	ProtocolEntry_TianYaoYiGeAdventureOptionSelectReq = 781,
	[OriginalName("ProtocolEntry_TianYaoYiGeRecruitRefreshReq")]
	ProtocolEntry_TianYaoYiGeRecruitRefreshReq = 782,
	[OriginalName("ProtocolEntry_TianYaoYiGeRecruitConfirmReq")]
	ProtocolEntry_TianYaoYiGeRecruitConfirmReq = 783,
	[OriginalName("ProtocolEntry_TianYaoYiGeRecruitGiveUpReq")]
	ProtocolEntry_TianYaoYiGeRecruitGiveUpReq = 784,
	[OriginalName("ProtocolEntry_TianYaoYiGeShopBuyReq")]
	ProtocolEntry_TianYaoYiGeShopBuyReq = 785,
	[OriginalName("ProtocolEntry_TianYaoYiGeBattleStartReq")]
	ProtocolEntry_TianYaoYiGeBattleStartReq = 786,
	[OriginalName("ProtocolEntry_TianYaoYiGeBattleFinishReq")]
	ProtocolEntry_TianYaoYiGeBattleFinishReq = 787,
	[OriginalName("ProtocolEntry_TianYaoYiGeHeroineJewelryEquipReq")]
	ProtocolEntry_TianYaoYiGeHeroineJewelryEquipReq = 788,
	[OriginalName("ProtocolEntry_TianYaoYiGeHeroineJewelryUnequipReq")]
	ProtocolEntry_TianYaoYiGeHeroineJewelryUnequipReq = 789,
	[OriginalName("ProtocolEntry_TianYaoYiGeHeroineKnowledgeLearnReq")]
	ProtocolEntry_TianYaoYiGeHeroineKnowledgeLearnReq = 790,
	[OriginalName("ProtocolEntry_TianYaoYiGeHeroineSkillForgetReq")]
	ProtocolEntry_TianYaoYiGeHeroineSkillForgetReq = 791,
	[OriginalName("ProtocolEntry_TianYaoYiGeHeroineSkillAffixSetReq")]
	ProtocolEntry_TianYaoYiGeHeroineSkillAffixSetReq = 792,
	[OriginalName("ProtocolEntry_TianYaoYiGeHeroineSkillSelectReq")]
	ProtocolEntry_TianYaoYiGeHeroineSkillSelectReq = 793,
	[OriginalName("ProtocolEntry_TianYaoYiGeCompanionSkillSelectReq")]
	ProtocolEntry_TianYaoYiGeCompanionSkillSelectReq = 794,
	[OriginalName("ProtocolEntry_TianYaoYiGeHandbookRewardReceiveReq")]
	ProtocolEntry_TianYaoYiGeHandbookRewardReceiveReq = 795,
	[OriginalName("ProtocolEntry_TianYaoYiGeReportDeleteReq")]
	ProtocolEntry_TianYaoYiGeReportDeleteReq = 797,
	[OriginalName("ProtocolEntry_SixXuanXuEquipTalismansReq")]
	ProtocolEntry_SixXuanXuEquipTalismansReq = 798,
	[OriginalName("ProtocolEntry_SixXuanXuBattleStartReq")]
	ProtocolEntry_SixXuanXuBattleStartReq = 799,
	[OriginalName("ProtocolEntry_SixXuanXuBattleFinishReq")]
	ProtocolEntry_SixXuanXuBattleFinishReq = 800,
	[OriginalName("ProtocolEntry_SixXuanXuChallengeResetReq")]
	ProtocolEntry_SixXuanXuChallengeResetReq = 801,
	[OriginalName("ProtocolEntry_SixXuanXuRankDetailQueryReq")]
	ProtocolEntry_SixXuanXuRankDetailQueryReq = 802,
	[OriginalName("ProtocolEntry_TianYaoYiGeEventFinishReq")]
	ProtocolEntry_TianYaoYiGeEventFinishReq = 803,
	[OriginalName("ProtocolEntry_TianYaoYiGeEventImmediateTriggerReq")]
	ProtocolEntry_TianYaoYiGeEventImmediateTriggerReq = 804,
	[OriginalName("ProtocolEntry_TianYaoYiGeHeroineSkillCreateReq")]
	ProtocolEntry_TianYaoYiGeHeroineSkillCreateReq = 805,
	[OriginalName("ProtocolEntry_TianYaoYiGeHeroineSkillTalentNameSetReq")]
	ProtocolEntry_TianYaoYiGeHeroineSkillTalentNameSetReq = 806,
	[OriginalName("ProtocolEntry_TianYaoYiGeHeroineSkillAffixClearReq")]
	ProtocolEntry_TianYaoYiGeHeroineSkillAffixClearReq = 807,
	[OriginalName("ProtocolEntry_TaiWuXiShuaiCaptureStartReq")]
	ProtocolEntry_TaiWuXiShuaiCaptureStartReq = 808,
	[OriginalName("ProtocolEntry_TaiWuXiShuaiCaptureCommitReq")]
	ProtocolEntry_TaiWuXiShuaiCaptureCommitReq = 809,
	[OriginalName("ProtocolEntry_TaiWuXiShuaiCaptureLeaveReq")]
	ProtocolEntry_TaiWuXiShuaiCaptureLeaveReq = 810,
	[OriginalName("ProtocolEntry_TaiWuXiShuaiCricketSellReq")]
	ProtocolEntry_TaiWuXiShuaiCricketSellReq = 811,
	[OriginalName("ProtocolEntry_TaiWuXiShuaiCricketBatchSellReq")]
	ProtocolEntry_TaiWuXiShuaiCricketBatchSellReq = 812,
	[OriginalName("ProtocolEntry_TaiWuXiShuaiCricketIdentifyReq")]
	ProtocolEntry_TaiWuXiShuaiCricketIdentifyReq = 813,
	[OriginalName("ProtocolEntry_TaiWuXiShuaiHandbookRewardReceiveReq")]
	ProtocolEntry_TaiWuXiShuaiHandbookRewardReceiveReq = 814,
	[OriginalName("ProtocolEntry_TaiWuXiShuaiMasterChallengeReq")]
	ProtocolEntry_TaiWuXiShuaiMasterChallengeReq = 815,
	[OriginalName("ProtocolEntry_TaiWuXiShuaiTreasureReceiveReq")]
	ProtocolEntry_TaiWuXiShuaiTreasureReceiveReq = 816,
	[OriginalName("ProtocolEntry_TaiWuXiShuaiToolBuyReq")]
	ProtocolEntry_TaiWuXiShuaiToolBuyReq = 817,
	[OriginalName("ProtocolEntry_TaiWuXiShuaiCaptureToolUseReq")]
	ProtocolEntry_TaiWuXiShuaiCaptureToolUseReq = 819,
	[OriginalName("ProtocolEntry_TianYaoYiGeBatchEatExpReq")]
	ProtocolEntry_TianYaoYiGeBatchEatExpReq = 820,
	[OriginalName("ProtocolEntry_CharacterStarCrystalReforgeReq")]
	ProtocolEntry_CharacterStarCrystalReforgeReq = 821,
	[OriginalName("ProtocolEntry_MajorBattleFieldRunStartReq")]
	ProtocolEntry_MajorBattleFieldRunStartReq = 822,
	[OriginalName("ProtocolEntry_MajorBattleFieldTeamDeployReq")]
	ProtocolEntry_MajorBattleFieldTeamDeployReq = 823,
	[OriginalName("ProtocolEntry_MajorBattleFieldTeamMoveReq")]
	ProtocolEntry_MajorBattleFieldTeamMoveReq = 824,
	[OriginalName("ProtocolEntry_MajorBattleFieldBattleStartReq")]
	ProtocolEntry_MajorBattleFieldBattleStartReq = 825,
	[OriginalName("ProtocolEntry_MajorBattleFieldBattleFinishReq")]
	ProtocolEntry_MajorBattleFieldBattleFinishReq = 826,
	[OriginalName("ProtocolEntry_MajorBattleFieldDayEndReq")]
	ProtocolEntry_MajorBattleFieldDayEndReq = 827,
	[OriginalName("ProtocolEntry_MajorBattleFieldDifficultyChangeReq")]
	ProtocolEntry_MajorBattleFieldDifficultyChangeReq = 828,
	[OriginalName("ProtocolEntry_MajorBattleFieldRunResetReq")]
	ProtocolEntry_MajorBattleFieldRunResetReq = 829,
	[OriginalName("ProtocolEntry_MajorBattleFieldAnecdoteRewardClaimReq")]
	ProtocolEntry_MajorBattleFieldAnecdoteRewardClaimReq = 830,
	[OriginalName("ProtocolEntry_MajorBattleFieldPerformanceRewardClaimReq")]
	ProtocolEntry_MajorBattleFieldPerformanceRewardClaimReq = 831,
	[OriginalName("ProtocolEntry_MajorBattleFieldTeamReturnReq")]
	ProtocolEntry_MajorBattleFieldTeamReturnReq = 832
}
