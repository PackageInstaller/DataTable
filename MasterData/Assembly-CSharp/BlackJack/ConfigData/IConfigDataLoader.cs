using System;
using System.Collections;
using System.Collections.Generic;

namespace BlackJack.ConfigData;

public interface IConfigDataLoader
{
	ConfigDataAbysslChallengeAchieveAssistInfo GetConfigDataAbysslChallengeAchieveAssistInfo(int p1);

	Dictionary<int, ConfigDataAbysslChallengeAchieveAssistInfo> GetAllConfigDataAbysslChallengeAchieveAssistInfo();

	IEnumerable GetAllConfigDataAbysslChallengeAchieveAssistInfoEx();

	ConfigDataAbysslChallengeAchievemntEffectInfo GetConfigDataAbysslChallengeAchievemntEffectInfo(int p1);

	Dictionary<int, ConfigDataAbysslChallengeAchievemntEffectInfo> GetAllConfigDataAbysslChallengeAchievemntEffectInfo();

	IEnumerable GetAllConfigDataAbysslChallengeAchievemntEffectInfoEx();

	ConfigDataAbysslChallengeBattlePoolInfo GetConfigDataAbysslChallengeBattlePoolInfo(int p1);

	Dictionary<int, ConfigDataAbysslChallengeBattlePoolInfo> GetAllConfigDataAbysslChallengeBattlePoolInfo();

	IEnumerable GetAllConfigDataAbysslChallengeBattlePoolInfoEx();

	ConfigDataAbysslChallengeBattlePosEffectInfo GetConfigDataAbysslChallengeBattlePosEffectInfo(int p1);

	Dictionary<int, ConfigDataAbysslChallengeBattlePosEffectInfo> GetAllConfigDataAbysslChallengeBattlePosEffectInfo();

	IEnumerable GetAllConfigDataAbysslChallengeBattlePosEffectInfoEx();

	ConfigDataAbysslChallengeBattleSceneInfo GetConfigDataAbysslChallengeBattleSceneInfo(int p1);

	Dictionary<int, ConfigDataAbysslChallengeBattleSceneInfo> GetAllConfigDataAbysslChallengeBattleSceneInfo();

	IEnumerable GetAllConfigDataAbysslChallengeBattleSceneInfoEx();

	ConfigDataAbysslChallengeDamageInfo GetConfigDataAbysslChallengeDamageInfo(int p1);

	Dictionary<int, ConfigDataAbysslChallengeDamageInfo> GetAllConfigDataAbysslChallengeDamageInfo();

	IEnumerable GetAllConfigDataAbysslChallengeDamageInfoEx();

	ConfigDataAbysslChallengeExTianDiJourney GetConfigDataAbysslChallengeExTianDiJourney(int p1);

	Dictionary<int, ConfigDataAbysslChallengeExTianDiJourney> GetAllConfigDataAbysslChallengeExTianDiJourney();

	IEnumerable GetAllConfigDataAbysslChallengeExTianDiJourneyEx();

	ConfigDataAbysslChallengeExtInfo GetConfigDataAbysslChallengeExtInfo(int p1);

	Dictionary<int, ConfigDataAbysslChallengeExtInfo> GetAllConfigDataAbysslChallengeExtInfo();

	IEnumerable GetAllConfigDataAbysslChallengeExtInfoEx();

	ConfigDataAbysslChallengeFormationSetInfo GetConfigDataAbysslChallengeFormationSetInfo(int p1);

	Dictionary<int, ConfigDataAbysslChallengeFormationSetInfo> GetAllConfigDataAbysslChallengeFormationSetInfo();

	IEnumerable GetAllConfigDataAbysslChallengeFormationSetInfoEx();

	ConfigDataAbysslChallengeHalfPartInfo GetConfigDataAbysslChallengeHalfPartInfo(int p1);

	Dictionary<int, ConfigDataAbysslChallengeHalfPartInfo> GetAllConfigDataAbysslChallengeHalfPartInfo();

	IEnumerable GetAllConfigDataAbysslChallengeHalfPartInfoEx();

	ConfigDataAbysslChallengeInfo GetConfigDataAbysslChallengeInfo(int p1);

	Dictionary<int, ConfigDataAbysslChallengeInfo> GetAllConfigDataAbysslChallengeInfo();

	IEnumerable GetAllConfigDataAbysslChallengeInfoEx();

	ConfigDataAbysslChallengeLevelInfo GetConfigDataAbysslChallengeLevelInfo(int p1);

	Dictionary<int, ConfigDataAbysslChallengeLevelInfo> GetAllConfigDataAbysslChallengeLevelInfo();

	IEnumerable GetAllConfigDataAbysslChallengeLevelInfoEx();

	ConfigDataAbysslChallengeRandomEffectInfo GetConfigDataAbysslChallengeRandomEffectInfo(int p1);

	Dictionary<int, ConfigDataAbysslChallengeRandomEffectInfo> GetAllConfigDataAbysslChallengeRandomEffectInfo();

	IEnumerable GetAllConfigDataAbysslChallengeRandomEffectInfoEx();

	ConfigDataAbysslChallengeRankInfo GetConfigDataAbysslChallengeRankInfo(int p1);

	Dictionary<int, ConfigDataAbysslChallengeRankInfo> GetAllConfigDataAbysslChallengeRankInfo();

	IEnumerable GetAllConfigDataAbysslChallengeRankInfoEx();

	ConfigDataAbysslChallengeSweepInfo GetConfigDataAbysslChallengeSweepInfo(int p1);

	Dictionary<int, ConfigDataAbysslChallengeSweepInfo> GetAllConfigDataAbysslChallengeSweepInfo();

	IEnumerable GetAllConfigDataAbysslChallengeSweepInfoEx();

	ConfigDataAbyssReappearContent GetConfigDataAbyssReappearContent(int p1);

	Dictionary<int, ConfigDataAbyssReappearContent> GetAllConfigDataAbyssReappearContent();

	IEnumerable GetAllConfigDataAbyssReappearContentEx();

	ConfigDataAbyssReappearLevelInfo GetConfigDataAbyssReappearLevelInfo(int p1);

	Dictionary<int, ConfigDataAbyssReappearLevelInfo> GetAllConfigDataAbyssReappearLevelInfo();

	IEnumerable GetAllConfigDataAbyssReappearLevelInfoEx();

	ConfigDataAbyssReappearUpCharacterInfo GetConfigDataAbyssReappearUpCharacterInfo(int p1);

	Dictionary<int, ConfigDataAbyssReappearUpCharacterInfo> GetAllConfigDataAbyssReappearUpCharacterInfo();

	IEnumerable GetAllConfigDataAbyssReappearUpCharacterInfoEx();

	ConfigDataAccumulateSelectCardActivityInfo GetConfigDataAccumulateSelectCardActivityInfo(int p1);

	Dictionary<int, ConfigDataAccumulateSelectCardActivityInfo> GetAllConfigDataAccumulateSelectCardActivityInfo();

	IEnumerable GetAllConfigDataAccumulateSelectCardActivityInfoEx();

	ConfigDataAccumulateSelectCardMilestoneInfo GetConfigDataAccumulateSelectCardMilestoneInfo(int p1);

	Dictionary<int, ConfigDataAccumulateSelectCardMilestoneInfo> GetAllConfigDataAccumulateSelectCardMilestoneInfo();

	IEnumerable GetAllConfigDataAccumulateSelectCardMilestoneInfoEx();

	ConfigDataAccumulateSelectCardPhaseInfo GetConfigDataAccumulateSelectCardPhaseInfo(int p1);

	Dictionary<int, ConfigDataAccumulateSelectCardPhaseInfo> GetAllConfigDataAccumulateSelectCardPhaseInfo();

	IEnumerable GetAllConfigDataAccumulateSelectCardPhaseInfoEx();

	ConfigDataAchievementActivityExtInfo GetConfigDataAchievementActivityExtInfo(int p1);

	Dictionary<int, ConfigDataAchievementActivityExtInfo> GetAllConfigDataAchievementActivityExtInfo();

	IEnumerable GetAllConfigDataAchievementActivityExtInfoEx();

	ConfigDataAchievementShowInfo GetConfigDataAchievementShowInfo(int p1);

	Dictionary<int, ConfigDataAchievementShowInfo> GetAllConfigDataAchievementShowInfo();

	IEnumerable GetAllConfigDataAchievementShowInfoEx();

	ConfigDataActivityBadgeInfo GetConfigDataActivityBadgeInfo(int p1);

	Dictionary<int, ConfigDataActivityBadgeInfo> GetAllConfigDataActivityBadgeInfo();

	IEnumerable GetAllConfigDataActivityBadgeInfoEx();

	ConfigDataActivityCampAnimation GetConfigDataActivityCampAnimation(int p1);

	Dictionary<int, ConfigDataActivityCampAnimation> GetAllConfigDataActivityCampAnimation();

	IEnumerable GetAllConfigDataActivityCampAnimationEx();

	ConfigDataActivityCampDreamShowOperation GetConfigDataActivityCampDreamShowOperation(int p1);

	Dictionary<int, ConfigDataActivityCampDreamShowOperation> GetAllConfigDataActivityCampDreamShowOperation();

	IEnumerable GetAllConfigDataActivityCampDreamShowOperationEx();

	ConfigDataActivityCampLevelInfo GetConfigDataActivityCampLevelInfo(int p1);

	Dictionary<int, ConfigDataActivityCampLevelInfo> GetAllConfigDataActivityCampLevelInfo();

	IEnumerable GetAllConfigDataActivityCampLevelInfoEx();

	ConfigDataActivityCampTimeLine GetConfigDataActivityCampTimeLine(int p1);

	Dictionary<int, ConfigDataActivityCampTimeLine> GetAllConfigDataActivityCampTimeLine();

	IEnumerable GetAllConfigDataActivityCampTimeLineEx();

	ConfigDataActivityCharacterInCamp GetConfigDataActivityCharacterInCamp(int p1);

	Dictionary<int, ConfigDataActivityCharacterInCamp> GetAllConfigDataActivityCharacterInCamp();

	IEnumerable GetAllConfigDataActivityCharacterInCampEx();

	ConfigDataActivityEndRemindInfo GetConfigDataActivityEndRemindInfo(int p1);

	Dictionary<int, ConfigDataActivityEndRemindInfo> GetAllConfigDataActivityEndRemindInfo();

	IEnumerable GetAllConfigDataActivityEndRemindInfoEx();

	ConfigDataActivityInteractAction GetConfigDataActivityInteractAction(int p1);

	Dictionary<int, ConfigDataActivityInteractAction> GetAllConfigDataActivityInteractAction();

	IEnumerable GetAllConfigDataActivityInteractActionEx();

	ConfigDataActivityOperationInCamp GetConfigDataActivityOperationInCamp(int p1);

	Dictionary<int, ConfigDataActivityOperationInCamp> GetAllConfigDataActivityOperationInCamp();

	IEnumerable GetAllConfigDataActivityOperationInCampEx();

	ConfigDataActivitySceneAction GetConfigDataActivitySceneAction(int p1);

	Dictionary<int, ConfigDataActivitySceneAction> GetAllConfigDataActivitySceneAction();

	IEnumerable GetAllConfigDataActivitySceneActionEx();

	ConfigDataActivitySceneEntryCharInfo GetConfigDataActivitySceneEntryCharInfo(int p1);

	Dictionary<int, ConfigDataActivitySceneEntryCharInfo> GetAllConfigDataActivitySceneEntryCharInfo();

	IEnumerable GetAllConfigDataActivitySceneEntryCharInfoEx();

	ConfigDataActivitySceneEntryInfo GetConfigDataActivitySceneEntryInfo(int p1);

	Dictionary<int, ConfigDataActivitySceneEntryInfo> GetAllConfigDataActivitySceneEntryInfo();

	IEnumerable GetAllConfigDataActivitySceneEntryInfoEx();

	ConfigDataActivitySmallBanner GetConfigDataActivitySmallBanner(int p1);

	Dictionary<int, ConfigDataActivitySmallBanner> GetAllConfigDataActivitySmallBanner();

	IEnumerable GetAllConfigDataActivitySmallBannerEx();

	ConfigDataActorAiInfo GetConfigDataActorAiInfo(int p1);

	Dictionary<int, ConfigDataActorAiInfo> GetAllConfigDataActorAiInfo();

	IEnumerable GetAllConfigDataActorAiInfoEx();

	ConfigDataActorBufInfo GetConfigDataActorBufInfo(int p1);

	Dictionary<int, ConfigDataActorBufInfo> GetAllConfigDataActorBufInfo();

	IEnumerable GetAllConfigDataActorBufInfoEx();

	ConfigDataActorBufTriggerCastBehaviourInfo GetConfigDataActorBufTriggerCastBehaviourInfo(int p1);

	Dictionary<int, ConfigDataActorBufTriggerCastBehaviourInfo> GetAllConfigDataActorBufTriggerCastBehaviourInfo();

	IEnumerable GetAllConfigDataActorBufTriggerCastBehaviourInfoEx();

	ConfigDataActorGenderInfo GetConfigDataActorGenderInfo(int p1);

	Dictionary<int, ConfigDataActorGenderInfo> GetAllConfigDataActorGenderInfo();

	IEnumerable GetAllConfigDataActorGenderInfoEx();

	ConfigDataActorMoveTypeInfo GetConfigDataActorMoveTypeInfo(int p1);

	Dictionary<int, ConfigDataActorMoveTypeInfo> GetAllConfigDataActorMoveTypeInfo();

	IEnumerable GetAllConfigDataActorMoveTypeInfoEx();

	ConfigDataActorSignCultivateInfo GetConfigDataActorSignCultivateInfo(int p1);

	Dictionary<int, ConfigDataActorSignCultivateInfo> GetAllConfigDataActorSignCultivateInfo();

	IEnumerable GetAllConfigDataActorSignCultivateInfoEx();

	ConfigDataActorSignInfo GetConfigDataActorSignInfo(int p1);

	Dictionary<int, ConfigDataActorSignInfo> GetAllConfigDataActorSignInfo();

	IEnumerable GetAllConfigDataActorSignInfoEx();

	ConfigDataActorSignRestrainedMultInfo GetConfigDataActorSignRestrainedMultInfo(int p1);

	Dictionary<int, ConfigDataActorSignRestrainedMultInfo> GetAllConfigDataActorSignRestrainedMultInfo();

	IEnumerable GetAllConfigDataActorSignRestrainedMultInfoEx();

	ConfigDataActorSignStormMultInfo GetConfigDataActorSignStormMultInfo(int p1);

	Dictionary<int, ConfigDataActorSignStormMultInfo> GetAllConfigDataActorSignStormMultInfo();

	IEnumerable GetAllConfigDataActorSignStormMultInfoEx();

	ConfigDataAdsReplaceEmocticonInfo GetConfigDataAdsReplaceEmocticonInfo(int p1);

	Dictionary<int, ConfigDataAdsReplaceEmocticonInfo> GetAllConfigDataAdsReplaceEmocticonInfo();

	IEnumerable GetAllConfigDataAdsReplaceEmocticonInfoEx();

	ConfigDataAdsReplaceNumberInfo GetConfigDataAdsReplaceNumberInfo(int p1);

	Dictionary<int, ConfigDataAdsReplaceNumberInfo> GetAllConfigDataAdsReplaceNumberInfo();

	IEnumerable GetAllConfigDataAdsReplaceNumberInfoEx();

	ConfigDataAdsReplacePunctuationInfo GetConfigDataAdsReplacePunctuationInfo(int p1);

	Dictionary<int, ConfigDataAdsReplacePunctuationInfo> GetAllConfigDataAdsReplacePunctuationInfo();

	IEnumerable GetAllConfigDataAdsReplacePunctuationInfoEx();

	ConfigDataAdsReplaceSignInfo GetConfigDataAdsReplaceSignInfo(int p1);

	Dictionary<int, ConfigDataAdsReplaceSignInfo> GetAllConfigDataAdsReplaceSignInfo();

	IEnumerable GetAllConfigDataAdsReplaceSignInfoEx();

	ConfigDataAdsReplaceWordInfo GetConfigDataAdsReplaceWordInfo(int p1);

	Dictionary<int, ConfigDataAdsReplaceWordInfo> GetAllConfigDataAdsReplaceWordInfo();

	IEnumerable GetAllConfigDataAdsReplaceWordInfoEx();

	ConfigDataAffixInfo GetConfigDataAffixInfo(int p1);

	Dictionary<int, ConfigDataAffixInfo> GetAllConfigDataAffixInfo();

	IEnumerable GetAllConfigDataAffixInfoEx();

	ConfigDataAIPriorityTargetInfo GetConfigDataAIPriorityTargetInfo(int p1);

	Dictionary<int, ConfigDataAIPriorityTargetInfo> GetAllConfigDataAIPriorityTargetInfo();

	IEnumerable GetAllConfigDataAIPriorityTargetInfoEx();

	ConfigDataAppointCharLevel GetConfigDataAppointCharLevel(int p1);

	Dictionary<int, ConfigDataAppointCharLevel> GetAllConfigDataAppointCharLevel();

	IEnumerable GetAllConfigDataAppointCharLevelEx();

	ConfigDataAppointDropInfo GetConfigDataAppointDropInfo(int p1);

	Dictionary<int, ConfigDataAppointDropInfo> GetAllConfigDataAppointDropInfo();

	IEnumerable GetAllConfigDataAppointDropInfoEx();

	ConfigDataAppointInfo GetConfigDataAppointInfo(int p1);

	Dictionary<int, ConfigDataAppointInfo> GetAllConfigDataAppointInfo();

	IEnumerable GetAllConfigDataAppointInfoEx();

	ConfigDataAppointRelatedFunctionInfo GetConfigDataAppointRelatedFunctionInfo(int p1);

	Dictionary<int, ConfigDataAppointRelatedFunctionInfo> GetAllConfigDataAppointRelatedFunctionInfo();

	IEnumerable GetAllConfigDataAppointRelatedFunctionInfoEx();

	ConfigDataArenaBadgeInfo GetConfigDataArenaBadgeInfo(int p1);

	Dictionary<int, ConfigDataArenaBadgeInfo> GetAllConfigDataArenaBadgeInfo();

	IEnumerable GetAllConfigDataArenaBadgeInfoEx();

	ConfigDataArenaBattleInfo GetConfigDataArenaBattleInfo(int p1);

	Dictionary<int, ConfigDataArenaBattleInfo> GetAllConfigDataArenaBattleInfo();

	IEnumerable GetAllConfigDataArenaBattleInfoEx();

	ConfigDataArenaBattlePracticeMapInfo GetConfigDataArenaBattlePracticeMapInfo(int p1);

	Dictionary<int, ConfigDataArenaBattlePracticeMapInfo> GetAllConfigDataArenaBattlePracticeMapInfo();

	IEnumerable GetAllConfigDataArenaBattlePracticeMapInfoEx();

	ConfigDataArenaDefendAchievementInfo GetConfigDataArenaDefendAchievementInfo(int p1);

	Dictionary<int, ConfigDataArenaDefendAchievementInfo> GetAllConfigDataArenaDefendAchievementInfo();

	IEnumerable GetAllConfigDataArenaDefendAchievementInfoEx();

	ConfigDataArenaLevelInfo GetConfigDataArenaLevelInfo(int p1);

	Dictionary<int, ConfigDataArenaLevelInfo> GetAllConfigDataArenaLevelInfo();

	IEnumerable GetAllConfigDataArenaLevelInfoEx();

	ConfigDataArenaOpponentPointZoneInfo GetConfigDataArenaOpponentPointZoneInfo(int p1);

	Dictionary<int, ConfigDataArenaOpponentPointZoneInfo> GetAllConfigDataArenaOpponentPointZoneInfo();

	IEnumerable GetAllConfigDataArenaOpponentPointZoneInfoEx();

	ConfigDataArenaRankRewardInfo GetConfigDataArenaRankRewardInfo(int p1);

	Dictionary<int, ConfigDataArenaRankRewardInfo> GetAllConfigDataArenaRankRewardInfo();

	IEnumerable GetAllConfigDataArenaRankRewardInfoEx();

	ConfigDataArenaRobotInfo GetConfigDataArenaRobotInfo(int p1);

	Dictionary<int, ConfigDataArenaRobotInfo> GetAllConfigDataArenaRobotInfo();

	IEnumerable GetAllConfigDataArenaRobotInfoEx();

	ConfigDataArenaSeasonInfo GetConfigDataArenaSeasonInfo(int p1);

	Dictionary<int, ConfigDataArenaSeasonInfo> GetAllConfigDataArenaSeasonInfo();

	IEnumerable GetAllConfigDataArenaSeasonInfoEx();

	ConfigDataArenaSeasonLevelInfo GetConfigDataArenaSeasonLevelInfo(int p1);

	Dictionary<int, ConfigDataArenaSeasonLevelInfo> GetAllConfigDataArenaSeasonLevelInfo();

	IEnumerable GetAllConfigDataArenaSeasonLevelInfoEx();

	ConfigDataArenaSettleTimeInfo GetConfigDataArenaSettleTimeInfo(int p1);

	Dictionary<int, ConfigDataArenaSettleTimeInfo> GetAllConfigDataArenaSettleTimeInfo();

	IEnumerable GetAllConfigDataArenaSettleTimeInfoEx();

	ConfigDataArenaTicketPriceInfo GetConfigDataArenaTicketPriceInfo(int p1);

	Dictionary<int, ConfigDataArenaTicketPriceInfo> GetAllConfigDataArenaTicketPriceInfo();

	IEnumerable GetAllConfigDataArenaTicketPriceInfoEx();

	ConfigDataArenaVictoryPointsRewardInfo GetConfigDataArenaVictoryPointsRewardInfo(int p1);

	Dictionary<int, ConfigDataArenaVictoryPointsRewardInfo> GetAllConfigDataArenaVictoryPointsRewardInfo();

	IEnumerable GetAllConfigDataArenaVictoryPointsRewardInfoEx();

	ConfigDataArrestWarrantLevelInfo GetConfigDataArrestWarrantLevelInfo(int p1);

	Dictionary<int, ConfigDataArrestWarrantLevelInfo> GetAllConfigDataArrestWarrantLevelInfo();

	IEnumerable GetAllConfigDataArrestWarrantLevelInfoEx();

	ConfigDataAudioBundleMapInfo GetConfigDataAudioBundleMapInfo(int p1);

	Dictionary<int, ConfigDataAudioBundleMapInfo> GetAllConfigDataAudioBundleMapInfo();

	IEnumerable GetAllConfigDataAudioBundleMapInfoEx();

	ConfigDataAvgInfo GetConfigDataAvgInfo(int p1);

	Dictionary<int, ConfigDataAvgInfo> GetAllConfigDataAvgInfo();

	IEnumerable GetAllConfigDataAvgInfoEx();

	ConfigDataBackFlowActivity GetConfigDataBackFlowActivity(int p1);

	Dictionary<int, ConfigDataBackFlowActivity> GetAllConfigDataBackFlowActivity();

	IEnumerable GetAllConfigDataBackFlowActivityEx();

	ConfigDataBackFlowActivityGroupInfo GetConfigDataBackFlowActivityGroupInfo(int p1);

	Dictionary<int, ConfigDataBackFlowActivityGroupInfo> GetAllConfigDataBackFlowActivityGroupInfo();

	IEnumerable GetAllConfigDataBackFlowActivityGroupInfoEx();

	ConfigDataBackFlowBlessInfo GetConfigDataBackFlowBlessInfo(int p1);

	Dictionary<int, ConfigDataBackFlowBlessInfo> GetAllConfigDataBackFlowBlessInfo();

	IEnumerable GetAllConfigDataBackFlowBlessInfoEx();

	ConfigDataBackFlowBlessItemInfo GetConfigDataBackFlowBlessItemInfo(int p1);

	Dictionary<int, ConfigDataBackFlowBlessItemInfo> GetAllConfigDataBackFlowBlessItemInfo();

	IEnumerable GetAllConfigDataBackFlowBlessItemInfoEx();

	ConfigDataBackFlowCardPoolGiftItemInfo GetConfigDataBackFlowCardPoolGiftItemInfo(int p1);

	Dictionary<int, ConfigDataBackFlowCardPoolGiftItemInfo> GetAllConfigDataBackFlowCardPoolGiftItemInfo();

	IEnumerable GetAllConfigDataBackFlowCardPoolGiftItemInfoEx();

	ConfigDataBackFlowHeadlinesItemInfo GetConfigDataBackFlowHeadlinesItemInfo(int p1);

	Dictionary<int, ConfigDataBackFlowHeadlinesItemInfo> GetAllConfigDataBackFlowHeadlinesItemInfo();

	IEnumerable GetAllConfigDataBackFlowHeadlinesItemInfoEx();

	ConfigDataBackFlowMissionRewardInfo GetConfigDataBackFlowMissionRewardInfo(int p1);

	Dictionary<int, ConfigDataBackFlowMissionRewardInfo> GetAllConfigDataBackFlowMissionRewardInfo();

	IEnumerable GetAllConfigDataBackFlowMissionRewardInfoEx();

	ConfigDataBackFlowRecommendItemInfo GetConfigDataBackFlowRecommendItemInfo(int p1);

	Dictionary<int, ConfigDataBackFlowRecommendItemInfo> GetAllConfigDataBackFlowRecommendItemInfo();

	IEnumerable GetAllConfigDataBackFlowRecommendItemInfoEx();

	ConfigDataBadgeInfo GetConfigDataBadgeInfo(int p1);

	Dictionary<int, ConfigDataBadgeInfo> GetAllConfigDataBadgeInfo();

	IEnumerable GetAllConfigDataBadgeInfoEx();

	ConfigDataBadgeTypeInfo GetConfigDataBadgeTypeInfo(int p1);

	Dictionary<int, ConfigDataBadgeTypeInfo> GetAllConfigDataBadgeTypeInfo();

	IEnumerable GetAllConfigDataBadgeTypeInfoEx();

	ConfigDataBagInfo GetConfigDataBagInfo(int p1);

	Dictionary<int, ConfigDataBagInfo> GetAllConfigDataBagInfo();

	IEnumerable GetAllConfigDataBagInfoEx();

	ConfigDataBanditInfo GetConfigDataBanditInfo(int p1);

	Dictionary<int, ConfigDataBanditInfo> GetAllConfigDataBanditInfo();

	IEnumerable GetAllConfigDataBanditInfoEx();

	ConfigDataBaoQingTianActivityInfo GetConfigDataBaoQingTianActivityInfo(int p1);

	Dictionary<int, ConfigDataBaoQingTianActivityInfo> GetAllConfigDataBaoQingTianActivityInfo();

	IEnumerable GetAllConfigDataBaoQingTianActivityInfoEx();

	ConfigDataBaoQingTianBookDialogueInfo GetConfigDataBaoQingTianBookDialogueInfo(int p1);

	Dictionary<int, ConfigDataBaoQingTianBookDialogueInfo> GetAllConfigDataBaoQingTianBookDialogueInfo();

	IEnumerable GetAllConfigDataBaoQingTianBookDialogueInfoEx();

	ConfigDataBaoQingTianCaseDescriptInfo GetConfigDataBaoQingTianCaseDescriptInfo(int p1);

	Dictionary<int, ConfigDataBaoQingTianCaseDescriptInfo> GetAllConfigDataBaoQingTianCaseDescriptInfo();

	IEnumerable GetAllConfigDataBaoQingTianCaseDescriptInfoEx();

	ConfigDataBaoQingTianCaseInfo GetConfigDataBaoQingTianCaseInfo(int p1);

	Dictionary<int, ConfigDataBaoQingTianCaseInfo> GetAllConfigDataBaoQingTianCaseInfo();

	IEnumerable GetAllConfigDataBaoQingTianCaseInfoEx();

	ConfigDataBaoQingTianCharacterInfo GetConfigDataBaoQingTianCharacterInfo(int p1);

	Dictionary<int, ConfigDataBaoQingTianCharacterInfo> GetAllConfigDataBaoQingTianCharacterInfo();

	IEnumerable GetAllConfigDataBaoQingTianCharacterInfoEx();

	ConfigDataBaoQingTianMapTitle GetConfigDataBaoQingTianMapTitle(int p1);

	Dictionary<int, ConfigDataBaoQingTianMapTitle> GetAllConfigDataBaoQingTianMapTitle();

	IEnumerable GetAllConfigDataBaoQingTianMapTitleEx();

	ConfigDataBaoQingTianNoteInfo GetConfigDataBaoQingTianNoteInfo(int p1);

	Dictionary<int, ConfigDataBaoQingTianNoteInfo> GetAllConfigDataBaoQingTianNoteInfo();

	IEnumerable GetAllConfigDataBaoQingTianNoteInfoEx();

	ConfigDataBaoQingTianQuestionClueInfo GetConfigDataBaoQingTianQuestionClueInfo(int p1);

	Dictionary<int, ConfigDataBaoQingTianQuestionClueInfo> GetAllConfigDataBaoQingTianQuestionClueInfo();

	IEnumerable GetAllConfigDataBaoQingTianQuestionClueInfoEx();

	ConfigDataBaoQingTianQuestionInfo GetConfigDataBaoQingTianQuestionInfo(int p1);

	Dictionary<int, ConfigDataBaoQingTianQuestionInfo> GetAllConfigDataBaoQingTianQuestionInfo();

	IEnumerable GetAllConfigDataBaoQingTianQuestionInfoEx();

	ConfigDataBattleAchievementCondition GetConfigDataBattleAchievementCondition(int p1);

	Dictionary<int, ConfigDataBattleAchievementCondition> GetAllConfigDataBattleAchievementCondition();

	IEnumerable GetAllConfigDataBattleAchievementConditionEx();

	ConfigDataBattleAchievementInfo GetConfigDataBattleAchievementInfo(int p1);

	Dictionary<int, ConfigDataBattleAchievementInfo> GetAllConfigDataBattleAchievementInfo();

	IEnumerable GetAllConfigDataBattleAchievementInfoEx();

	ConfigDataBattleActorRiderInfo GetConfigDataBattleActorRiderInfo(int p1);

	Dictionary<int, ConfigDataBattleActorRiderInfo> GetAllConfigDataBattleActorRiderInfo();

	IEnumerable GetAllConfigDataBattleActorRiderInfoEx();

	ConfigDataBattleActorShieldInfo GetConfigDataBattleActorShieldInfo(int p1);

	Dictionary<int, ConfigDataBattleActorShieldInfo> GetAllConfigDataBattleActorShieldInfo();

	IEnumerable GetAllConfigDataBattleActorShieldInfoEx();

	ConfigDataBattleAssistActiveCondGroupInfo GetConfigDataBattleAssistActiveCondGroupInfo(int p1);

	Dictionary<int, ConfigDataBattleAssistActiveCondGroupInfo> GetAllConfigDataBattleAssistActiveCondGroupInfo();

	IEnumerable GetAllConfigDataBattleAssistActiveCondGroupInfoEx();

	ConfigDataBattleAssistActiveCondInfo GetConfigDataBattleAssistActiveCondInfo(int p1);

	Dictionary<int, ConfigDataBattleAssistActiveCondInfo> GetAllConfigDataBattleAssistActiveCondInfo();

	IEnumerable GetAllConfigDataBattleAssistActiveCondInfoEx();

	ConfigDataBattleAssistInfo GetConfigDataBattleAssistInfo(int p1);

	Dictionary<int, ConfigDataBattleAssistInfo> GetAllConfigDataBattleAssistInfo();

	IEnumerable GetAllConfigDataBattleAssistInfoEx();

	ConfigDataBattleCareerExplainInfo GetConfigDataBattleCareerExplainInfo(int p1);

	Dictionary<int, ConfigDataBattleCareerExplainInfo> GetAllConfigDataBattleCareerExplainInfo();

	IEnumerable GetAllConfigDataBattleCareerExplainInfoEx();

	ConfigDataBattleCharacterPopupInfo GetConfigDataBattleCharacterPopupInfo(int p1);

	Dictionary<int, ConfigDataBattleCharacterPopupInfo> GetAllConfigDataBattleCharacterPopupInfo();

	IEnumerable GetAllConfigDataBattleCharacterPopupInfoEx();

	ConfigDataBattleEventTriggerInfo GetConfigDataBattleEventTriggerInfo(int p1);

	Dictionary<int, ConfigDataBattleEventTriggerInfo> GetAllConfigDataBattleEventTriggerInfo();

	IEnumerable GetAllConfigDataBattleEventTriggerInfoEx();

	ConfigDataBattleFormationCondition GetConfigDataBattleFormationCondition(int p1);

	Dictionary<int, ConfigDataBattleFormationCondition> GetAllConfigDataBattleFormationCondition();

	IEnumerable GetAllConfigDataBattleFormationConditionEx();

	ConfigDataBattleGridActorEvent GetConfigDataBattleGridActorEvent(int p1);

	Dictionary<int, ConfigDataBattleGridActorEvent> GetAllConfigDataBattleGridActorEvent();

	IEnumerable GetAllConfigDataBattleGridActorEventEx();

	ConfigDataBattleGridTypeInfo GetConfigDataBattleGridTypeInfo(int p1);

	Dictionary<int, ConfigDataBattleGridTypeInfo> GetAllConfigDataBattleGridTypeInfo();

	IEnumerable GetAllConfigDataBattleGridTypeInfoEx();

	ConfigDataBattleLevelGroupInfo GetConfigDataBattleLevelGroupInfo(int p1);

	Dictionary<int, ConfigDataBattleLevelGroupInfo> GetAllConfigDataBattleLevelGroupInfo();

	IEnumerable GetAllConfigDataBattleLevelGroupInfoEx();

	ConfigDataBattleLevelInfo GetConfigDataBattleLevelInfo(int p1);

	Dictionary<int, ConfigDataBattleLevelInfo> GetAllConfigDataBattleLevelInfo();

	IEnumerable GetAllConfigDataBattleLevelInfoEx();

	ConfigDataBattleMapInfo GetConfigDataBattleMapInfo(int p1);

	Dictionary<int, ConfigDataBattleMapInfo> GetAllConfigDataBattleMapInfo();

	IEnumerable GetAllConfigDataBattleMapInfoEx();

	ConfigDataBattleMapResInfo GetConfigDataBattleMapResInfo(int p1);

	Dictionary<int, ConfigDataBattleMapResInfo> GetAllConfigDataBattleMapResInfo();

	IEnumerable GetAllConfigDataBattleMapResInfoEx();

	ConfigDataBattleMapValidRange GetConfigDataBattleMapValidRange(int p1);

	Dictionary<int, ConfigDataBattleMapValidRange> GetAllConfigDataBattleMapValidRange();

	IEnumerable GetAllConfigDataBattleMapValidRangeEx();

	ConfigDataBattlePassActivationShowInfo GetConfigDataBattlePassActivationShowInfo(int p1);

	Dictionary<int, ConfigDataBattlePassActivationShowInfo> GetAllConfigDataBattlePassActivationShowInfo();

	IEnumerable GetAllConfigDataBattlePassActivationShowInfoEx();

	ConfigDataBattlePassInfo GetConfigDataBattlePassInfo(int p1);

	Dictionary<int, ConfigDataBattlePassInfo> GetAllConfigDataBattlePassInfo();

	IEnumerable GetAllConfigDataBattlePassInfoEx();

	ConfigDataBattlePassLevelInfo GetConfigDataBattlePassLevelInfo(int p1);

	Dictionary<int, ConfigDataBattlePassLevelInfo> GetAllConfigDataBattlePassLevelInfo();

	IEnumerable GetAllConfigDataBattlePassLevelInfoEx();

	ConfigDataBattlePowerCoefficientInfo GetConfigDataBattlePowerCoefficientInfo(int p1);

	Dictionary<int, ConfigDataBattlePowerCoefficientInfo> GetAllConfigDataBattlePowerCoefficientInfo();

	IEnumerable GetAllConfigDataBattlePowerCoefficientInfoEx();

	ConfigDataBattleRecordSaveRuleInfo GetConfigDataBattleRecordSaveRuleInfo(int p1);

	Dictionary<int, ConfigDataBattleRecordSaveRuleInfo> GetAllConfigDataBattleRecordSaveRuleInfo();

	IEnumerable GetAllConfigDataBattleRecordSaveRuleInfoEx();

	ConfigDataBattleReportWallAdvancedRule GetConfigDataBattleReportWallAdvancedRule(int p1);

	Dictionary<int, ConfigDataBattleReportWallAdvancedRule> GetAllConfigDataBattleReportWallAdvancedRule();

	IEnumerable GetAllConfigDataBattleReportWallAdvancedRuleEx();

	ConfigDataBattleReportWallPlayerName GetConfigDataBattleReportWallPlayerName(int p1);

	Dictionary<int, ConfigDataBattleReportWallPlayerName> GetAllConfigDataBattleReportWallPlayerName();

	IEnumerable GetAllConfigDataBattleReportWallPlayerNameEx();

	ConfigDataBattleSceneActionInfo GetConfigDataBattleSceneActionInfo(int p1);

	Dictionary<int, ConfigDataBattleSceneActionInfo> GetAllConfigDataBattleSceneActionInfo();

	IEnumerable GetAllConfigDataBattleSceneActionInfoEx();

	ConfigDataBattleSceneAiFindPathVersionInfo GetConfigDataBattleSceneAiFindPathVersionInfo(int p1);

	Dictionary<int, ConfigDataBattleSceneAiFindPathVersionInfo> GetAllConfigDataBattleSceneAiFindPathVersionInfo();

	IEnumerable GetAllConfigDataBattleSceneAiFindPathVersionInfoEx();

	ConfigDataBattleSceneExtInfo GetConfigDataBattleSceneExtInfo(int p1);

	Dictionary<int, ConfigDataBattleSceneExtInfo> GetAllConfigDataBattleSceneExtInfo();

	IEnumerable GetAllConfigDataBattleSceneExtInfoEx();

	ConfigDataBattleSceneInfo GetConfigDataBattleSceneInfo(int p1);

	Dictionary<int, ConfigDataBattleSceneInfo> GetAllConfigDataBattleSceneInfo();

	IEnumerable GetAllConfigDataBattleSceneInfoEx();

	ConfigDataBattleSceneMoraleInfo GetConfigDataBattleSceneMoraleInfo(int p1);

	Dictionary<int, ConfigDataBattleSceneMoraleInfo> GetAllConfigDataBattleSceneMoraleInfo();

	IEnumerable GetAllConfigDataBattleSceneMoraleInfoEx();

	ConfigDataBattleSceneRefreshInfo GetConfigDataBattleSceneRefreshInfo(int p1);

	Dictionary<int, ConfigDataBattleSceneRefreshInfo> GetAllConfigDataBattleSceneRefreshInfo();

	IEnumerable GetAllConfigDataBattleSceneRefreshInfoEx();

	ConfigDataBattleSceneStoreInfo GetConfigDataBattleSceneStoreInfo(int p1);

	Dictionary<int, ConfigDataBattleSceneStoreInfo> GetAllConfigDataBattleSceneStoreInfo();

	IEnumerable GetAllConfigDataBattleSceneStoreInfoEx();

	ConfigDataBattleStatCondInfo GetConfigDataBattleStatCondInfo(int p1);

	Dictionary<int, ConfigDataBattleStatCondInfo> GetAllConfigDataBattleStatCondInfo();

	IEnumerable GetAllConfigDataBattleStatCondInfoEx();

	ConfigDataBattleStoreInfo GetConfigDataBattleStoreInfo(int p1);

	Dictionary<int, ConfigDataBattleStoreInfo> GetAllConfigDataBattleStoreInfo();

	IEnumerable GetAllConfigDataBattleStoreInfoEx();

	ConfigDataBattleStoreItemInfo GetConfigDataBattleStoreItemInfo(int p1);

	Dictionary<int, ConfigDataBattleStoreItemInfo> GetAllConfigDataBattleStoreItemInfo();

	IEnumerable GetAllConfigDataBattleStoreItemInfoEx();

	ConfigDataBattleString GetConfigDataBattleString(int p1);

	Dictionary<int, ConfigDataBattleString> GetAllConfigDataBattleString();

	IEnumerable GetAllConfigDataBattleStringEx();

	ConfigDataBattleTypeFaBaoActivityModeTypeInfo GetConfigDataBattleTypeFaBaoActivityModeTypeInfo(int p1);

	Dictionary<int, ConfigDataBattleTypeFaBaoActivityModeTypeInfo> GetAllConfigDataBattleTypeFaBaoActivityModeTypeInfo();

	IEnumerable GetAllConfigDataBattleTypeFaBaoActivityModeTypeInfoEx();

	ConfigDataBattleTypeRelationshipWithBattleFormationArchiveType GetConfigDataBattleTypeRelationshipWithBattleFormationArchiveType(int p1);

	Dictionary<int, ConfigDataBattleTypeRelationshipWithBattleFormationArchiveType> GetAllConfigDataBattleTypeRelationshipWithBattleFormationArchiveType();

	IEnumerable GetAllConfigDataBattleTypeRelationshipWithBattleFormationArchiveTypeEx();

	ConfigDataBattleWinConditionInfo GetConfigDataBattleWinConditionInfo(int p1);

	Dictionary<int, ConfigDataBattleWinConditionInfo> GetAllConfigDataBattleWinConditionInfo();

	IEnumerable GetAllConfigDataBattleWinConditionInfoEx();

	ConfigDataBgmSongInfo GetConfigDataBgmSongInfo(int p1);

	Dictionary<int, ConfigDataBgmSongInfo> GetAllConfigDataBgmSongInfo();

	IEnumerable GetAllConfigDataBgmSongInfoEx();

	ConfigDataBigExpressionInfo GetConfigDataBigExpressionInfo(int p1);

	Dictionary<int, ConfigDataBigExpressionInfo> GetAllConfigDataBigExpressionInfo();

	IEnumerable GetAllConfigDataBigExpressionInfoEx();

	ConfigDataBossChallengeEntryInfo GetConfigDataBossChallengeEntryInfo(int p1);

	Dictionary<int, ConfigDataBossChallengeEntryInfo> GetAllConfigDataBossChallengeEntryInfo();

	IEnumerable GetAllConfigDataBossChallengeEntryInfoEx();

	ConfigDataBossChallengeExEntryInfo GetConfigDataBossChallengeExEntryInfo(int p1);

	Dictionary<int, ConfigDataBossChallengeExEntryInfo> GetAllConfigDataBossChallengeExEntryInfo();

	IEnumerable GetAllConfigDataBossChallengeExEntryInfoEx();

	ConfigDataBossChallengeExLevelInfo GetConfigDataBossChallengeExLevelInfo(int p1);

	Dictionary<int, ConfigDataBossChallengeExLevelInfo> GetAllConfigDataBossChallengeExLevelInfo();

	IEnumerable GetAllConfigDataBossChallengeExLevelInfoEx();

	ConfigDataBossChallengeExRankRewardInfo GetConfigDataBossChallengeExRankRewardInfo(int p1);

	Dictionary<int, ConfigDataBossChallengeExRankRewardInfo> GetAllConfigDataBossChallengeExRankRewardInfo();

	IEnumerable GetAllConfigDataBossChallengeExRankRewardInfoEx();

	ConfigDataBossChallengeInfo GetConfigDataBossChallengeInfo(int p1);

	Dictionary<int, ConfigDataBossChallengeInfo> GetAllConfigDataBossChallengeInfo();

	IEnumerable GetAllConfigDataBossChallengeInfoEx();

	ConfigDataBossChallengeLevelInfo GetConfigDataBossChallengeLevelInfo(int p1);

	Dictionary<int, ConfigDataBossChallengeLevelInfo> GetAllConfigDataBossChallengeLevelInfo();

	IEnumerable GetAllConfigDataBossChallengeLevelInfoEx();

	ConfigDataBossChallengeRewardInfo GetConfigDataBossChallengeRewardInfo(int p1);

	Dictionary<int, ConfigDataBossChallengeRewardInfo> GetAllConfigDataBossChallengeRewardInfo();

	IEnumerable GetAllConfigDataBossChallengeRewardInfoEx();

	ConfigDataBotGameBattleHelperSetupInfo GetConfigDataBotGameBattleHelperSetupInfo(int p1);

	Dictionary<int, ConfigDataBotGameBattleHelperSetupInfo> GetAllConfigDataBotGameBattleHelperSetupInfo();

	IEnumerable GetAllConfigDataBotGameBattleHelperSetupInfoEx();

	ConfigDataBotGameBattleMissionInfo GetConfigDataBotGameBattleMissionInfo(int p1);

	Dictionary<int, ConfigDataBotGameBattleMissionInfo> GetAllConfigDataBotGameBattleMissionInfo();

	IEnumerable GetAllConfigDataBotGameBattleMissionInfoEx();

	ConfigDataBotGameBotDistributeInfo GetConfigDataBotGameBotDistributeInfo(int p1);

	Dictionary<int, ConfigDataBotGameBotDistributeInfo> GetAllConfigDataBotGameBotDistributeInfo();

	IEnumerable GetAllConfigDataBotGameBotDistributeInfoEx();

	ConfigDataBotGameEntryInfo GetConfigDataBotGameEntryInfo(int p1);

	Dictionary<int, ConfigDataBotGameEntryInfo> GetAllConfigDataBotGameEntryInfo();

	IEnumerable GetAllConfigDataBotGameEntryInfoEx();

	ConfigDataBotGameJoinModeGroupInfo GetConfigDataBotGameJoinModeGroupInfo(int p1);

	Dictionary<int, ConfigDataBotGameJoinModeGroupInfo> GetAllConfigDataBotGameJoinModeGroupInfo();

	IEnumerable GetAllConfigDataBotGameJoinModeGroupInfoEx();

	ConfigDataBotGameJoinModeInfo GetConfigDataBotGameJoinModeInfo(int p1);

	Dictionary<int, ConfigDataBotGameJoinModeInfo> GetAllConfigDataBotGameJoinModeInfo();

	IEnumerable GetAllConfigDataBotGameJoinModeInfoEx();

	ConfigDataBotGameJoinModeResInfo GetConfigDataBotGameJoinModeResInfo(int p1);

	Dictionary<int, ConfigDataBotGameJoinModeResInfo> GetAllConfigDataBotGameJoinModeResInfo();

	IEnumerable GetAllConfigDataBotGameJoinModeResInfoEx();

	ConfigDataBotGameMissionInfo GetConfigDataBotGameMissionInfo(int p1);

	Dictionary<int, ConfigDataBotGameMissionInfo> GetAllConfigDataBotGameMissionInfo();

	IEnumerable GetAllConfigDataBotGameMissionInfoEx();

	ConfigDataBotGameRankRewardInfo GetConfigDataBotGameRankRewardInfo(int p1);

	Dictionary<int, ConfigDataBotGameRankRewardInfo> GetAllConfigDataBotGameRankRewardInfo();

	IEnumerable GetAllConfigDataBotGameRankRewardInfoEx();

	ConfigDataBotGameResidentRewardInfo GetConfigDataBotGameResidentRewardInfo(int p1);

	Dictionary<int, ConfigDataBotGameResidentRewardInfo> GetAllConfigDataBotGameResidentRewardInfo();

	IEnumerable GetAllConfigDataBotGameResidentRewardInfoEx();

	ConfigDataBtPsEnableTagInfo GetConfigDataBtPsEnableTagInfo(int p1);

	Dictionary<int, ConfigDataBtPsEnableTagInfo> GetAllConfigDataBtPsEnableTagInfo();

	IEnumerable GetAllConfigDataBtPsEnableTagInfoEx();

	ConfigDataBuddhaAffixEffectGroupInfo GetConfigDataBuddhaAffixEffectGroupInfo(int p1);

	Dictionary<int, ConfigDataBuddhaAffixEffectGroupInfo> GetAllConfigDataBuddhaAffixEffectGroupInfo();

	IEnumerable GetAllConfigDataBuddhaAffixEffectGroupInfoEx();

	ConfigDataBuddhaAffixLevelInfo GetConfigDataBuddhaAffixLevelInfo(int p1);

	Dictionary<int, ConfigDataBuddhaAffixLevelInfo> GetAllConfigDataBuddhaAffixLevelInfo();

	IEnumerable GetAllConfigDataBuddhaAffixLevelInfoEx();

	ConfigDataBuddhaAffixMutexGroupInfo GetConfigDataBuddhaAffixMutexGroupInfo(int p1);

	Dictionary<int, ConfigDataBuddhaAffixMutexGroupInfo> GetAllConfigDataBuddhaAffixMutexGroupInfo();

	IEnumerable GetAllConfigDataBuddhaAffixMutexGroupInfoEx();

	ConfigDataBuddhaAffixUnlockDependGroupInfo GetConfigDataBuddhaAffixUnlockDependGroupInfo(int p1);

	Dictionary<int, ConfigDataBuddhaAffixUnlockDependGroupInfo> GetAllConfigDataBuddhaAffixUnlockDependGroupInfo();

	IEnumerable GetAllConfigDataBuddhaAffixUnlockDependGroupInfoEx();

	ConfigDataBuddhaChallengeScoreInfo GetConfigDataBuddhaChallengeScoreInfo(int p1);

	Dictionary<int, ConfigDataBuddhaChallengeScoreInfo> GetAllConfigDataBuddhaChallengeScoreInfo();

	IEnumerable GetAllConfigDataBuddhaChallengeScoreInfoEx();

	ConfigDataBuddhaCityInfo GetConfigDataBuddhaCityInfo(int p1);

	Dictionary<int, ConfigDataBuddhaCityInfo> GetAllConfigDataBuddhaCityInfo();

	IEnumerable GetAllConfigDataBuddhaCityInfoEx();

	ConfigDataBuddhaLevelGroupInfo GetConfigDataBuddhaLevelGroupInfo(int p1);

	Dictionary<int, ConfigDataBuddhaLevelGroupInfo> GetAllConfigDataBuddhaLevelGroupInfo();

	IEnumerable GetAllConfigDataBuddhaLevelGroupInfoEx();

	ConfigDataBuddhaOurAffixIdsUnlockInfo GetConfigDataBuddhaOurAffixIdsUnlockInfo(int p1);

	Dictionary<int, ConfigDataBuddhaOurAffixIdsUnlockInfo> GetAllConfigDataBuddhaOurAffixIdsUnlockInfo();

	IEnumerable GetAllConfigDataBuddhaOurAffixIdsUnlockInfoEx();

	ConfigDataBufActiveCondTypeAttenationInfo GetConfigDataBufActiveCondTypeAttenationInfo(int p1);

	Dictionary<int, ConfigDataBufActiveCondTypeAttenationInfo> GetAllConfigDataBufActiveCondTypeAttenationInfo();

	IEnumerable GetAllConfigDataBufActiveCondTypeAttenationInfoEx();

	ConfigDataBufRandomGroupInfo GetConfigDataBufRandomGroupInfo(int p1);

	Dictionary<int, ConfigDataBufRandomGroupInfo> GetAllConfigDataBufRandomGroupInfo();

	IEnumerable GetAllConfigDataBufRandomGroupInfoEx();

	ConfigDataBufRangeToForm GetConfigDataBufRangeToForm(int p1);

	Dictionary<int, ConfigDataBufRangeToForm> GetAllConfigDataBufRangeToForm();

	IEnumerable GetAllConfigDataBufRangeToFormEx();

	ConfigDataBufRankGroupInfo GetConfigDataBufRankGroupInfo(int p1);

	Dictionary<int, ConfigDataBufRankGroupInfo> GetAllConfigDataBufRankGroupInfo();

	IEnumerable GetAllConfigDataBufRankGroupInfoEx();

	ConfigDataCameraShakeLevelConfig GetConfigDataCameraShakeLevelConfig(int p1);

	Dictionary<int, ConfigDataCameraShakeLevelConfig> GetAllConfigDataCameraShakeLevelConfig();

	IEnumerable GetAllConfigDataCameraShakeLevelConfigEx();

	ConfigDataCameraShakeSourceTypeInfo GetConfigDataCameraShakeSourceTypeInfo(int p1);

	Dictionary<int, ConfigDataCameraShakeSourceTypeInfo> GetAllConfigDataCameraShakeSourceTypeInfo();

	IEnumerable GetAllConfigDataCameraShakeSourceTypeInfoEx();

	ConfigDataCampaignBadgeInfo GetConfigDataCampaignBadgeInfo(int p1);

	Dictionary<int, ConfigDataCampaignBadgeInfo> GetAllConfigDataCampaignBadgeInfo();

	IEnumerable GetAllConfigDataCampaignBadgeInfoEx();

	ConfigDataCampaignCliqueRuleInfo GetConfigDataCampaignCliqueRuleInfo(int p1);

	Dictionary<int, ConfigDataCampaignCliqueRuleInfo> GetAllConfigDataCampaignCliqueRuleInfo();

	IEnumerable GetAllConfigDataCampaignCliqueRuleInfoEx();

	ConfigDataCampaignRuleInfo GetConfigDataCampaignRuleInfo(int p1);

	Dictionary<int, ConfigDataCampaignRuleInfo> GetAllConfigDataCampaignRuleInfo();

	IEnumerable GetAllConfigDataCampaignRuleInfoEx();

	ConfigDataCampAnimation GetConfigDataCampAnimation(int p1);

	Dictionary<int, ConfigDataCampAnimation> GetAllConfigDataCampAnimation();

	IEnumerable GetAllConfigDataCampAnimationEx();

	ConfigDataCampDiaryMemory GetConfigDataCampDiaryMemory(int p1);

	Dictionary<int, ConfigDataCampDiaryMemory> GetAllConfigDataCampDiaryMemory();

	IEnumerable GetAllConfigDataCampDiaryMemoryEx();

	ConfigDataCampDiaryScenarioGroup GetConfigDataCampDiaryScenarioGroup(int p1);

	Dictionary<int, ConfigDataCampDiaryScenarioGroup> GetAllConfigDataCampDiaryScenarioGroup();

	IEnumerable GetAllConfigDataCampDiaryScenarioGroupEx();

	ConfigDataCampInfo GetConfigDataCampInfo(int p1);

	Dictionary<int, ConfigDataCampInfo> GetAllConfigDataCampInfo();

	IEnumerable GetAllConfigDataCampInfoEx();

	ConfigDataCampMusicCategoryInfo GetConfigDataCampMusicCategoryInfo(int p1);

	Dictionary<int, ConfigDataCampMusicCategoryInfo> GetAllConfigDataCampMusicCategoryInfo();

	IEnumerable GetAllConfigDataCampMusicCategoryInfoEx();

	ConfigDataCampMusicInfo GetConfigDataCampMusicInfo(int p1);

	Dictionary<int, ConfigDataCampMusicInfo> GetAllConfigDataCampMusicInfo();

	IEnumerable GetAllConfigDataCampMusicInfoEx();

	ConfigDataCampSkinInfo GetConfigDataCampSkinInfo(int p1);

	Dictionary<int, ConfigDataCampSkinInfo> GetAllConfigDataCampSkinInfo();

	IEnumerable GetAllConfigDataCampSkinInfoEx();

	ConfigDataCampTimeLine GetConfigDataCampTimeLine(int p1);

	Dictionary<int, ConfigDataCampTimeLine> GetAllConfigDataCampTimeLine();

	IEnumerable GetAllConfigDataCampTimeLineEx();

	ConfigDataCardContentDescription GetConfigDataCardContentDescription(int p1);

	Dictionary<int, ConfigDataCardContentDescription> GetAllConfigDataCardContentDescription();

	IEnumerable GetAllConfigDataCardContentDescriptionEx();

	ConfigDataCardGuaranteeTimes GetConfigDataCardGuaranteeTimes(int p1);

	Dictionary<int, ConfigDataCardGuaranteeTimes> GetAllConfigDataCardGuaranteeTimes();

	IEnumerable GetAllConfigDataCardGuaranteeTimesEx();

	ConfigDataCardHeroPreview GetConfigDataCardHeroPreview(int p1);

	Dictionary<int, ConfigDataCardHeroPreview> GetAllConfigDataCardHeroPreview();

	IEnumerable GetAllConfigDataCardHeroPreviewEx();

	ConfigDataCardPoolExchangeInfo GetConfigDataCardPoolExchangeInfo(int p1);

	Dictionary<int, ConfigDataCardPoolExchangeInfo> GetAllConfigDataCardPoolExchangeInfo();

	IEnumerable GetAllConfigDataCardPoolExchangeInfoEx();

	ConfigDataCardPoolExchangeNewInfo GetConfigDataCardPoolExchangeNewInfo(int p1);

	Dictionary<int, ConfigDataCardPoolExchangeNewInfo> GetAllConfigDataCardPoolExchangeNewInfo();

	IEnumerable GetAllConfigDataCardPoolExchangeNewInfoEx();

	ConfigDataCardPoolGroupInfo GetConfigDataCardPoolGroupInfo(int p1);

	Dictionary<int, ConfigDataCardPoolGroupInfo> GetAllConfigDataCardPoolGroupInfo();

	IEnumerable GetAllConfigDataCardPoolGroupInfoEx();

	ConfigDataCardProbabilityDistribution GetConfigDataCardProbabilityDistribution(int p1);

	Dictionary<int, ConfigDataCardProbabilityDistribution> GetAllConfigDataCardProbabilityDistribution();

	IEnumerable GetAllConfigDataCardProbabilityDistributionEx();

	ConfigDataCareerInfo GetConfigDataCareerInfo(int p1);

	Dictionary<int, ConfigDataCareerInfo> GetAllConfigDataCareerInfo();

	IEnumerable GetAllConfigDataCareerInfoEx();

	ConfigDataCareerShowInfo GetConfigDataCareerShowInfo(int p1);

	Dictionary<int, ConfigDataCareerShowInfo> GetAllConfigDataCareerShowInfo();

	IEnumerable GetAllConfigDataCareerShowInfoEx();

	ConfigDataCelebrifyStoryBackGroupPicInfo GetConfigDataCelebrifyStoryBackGroupPicInfo(int p1);

	Dictionary<int, ConfigDataCelebrifyStoryBackGroupPicInfo> GetAllConfigDataCelebrifyStoryBackGroupPicInfo();

	IEnumerable GetAllConfigDataCelebrifyStoryBackGroupPicInfoEx();

	ConfigDataCelebrifyStoryConditionInfo GetConfigDataCelebrifyStoryConditionInfo(int p1);

	Dictionary<int, ConfigDataCelebrifyStoryConditionInfo> GetAllConfigDataCelebrifyStoryConditionInfo();

	IEnumerable GetAllConfigDataCelebrifyStoryConditionInfoEx();

	ConfigDataCelebrifyStoryDecorationInfo GetConfigDataCelebrifyStoryDecorationInfo(int p1);

	Dictionary<int, ConfigDataCelebrifyStoryDecorationInfo> GetAllConfigDataCelebrifyStoryDecorationInfo();

	IEnumerable GetAllConfigDataCelebrifyStoryDecorationInfoEx();

	ConfigDataCelebrifyStoryEffectInfo GetConfigDataCelebrifyStoryEffectInfo(int p1);

	Dictionary<int, ConfigDataCelebrifyStoryEffectInfo> GetAllConfigDataCelebrifyStoryEffectInfo();

	IEnumerable GetAllConfigDataCelebrifyStoryEffectInfoEx();

	ConfigDataCelebrifyStoryEndInfo GetConfigDataCelebrifyStoryEndInfo(int p1);

	Dictionary<int, ConfigDataCelebrifyStoryEndInfo> GetAllConfigDataCelebrifyStoryEndInfo();

	IEnumerable GetAllConfigDataCelebrifyStoryEndInfoEx();

	ConfigDataCelebrifyStoryEntryInfo GetConfigDataCelebrifyStoryEntryInfo(int p1);

	Dictionary<int, ConfigDataCelebrifyStoryEntryInfo> GetAllConfigDataCelebrifyStoryEntryInfo();

	IEnumerable GetAllConfigDataCelebrifyStoryEntryInfoEx();

	ConfigDataCelebrifyStoryEventGroupInfo GetConfigDataCelebrifyStoryEventGroupInfo(int p1);

	Dictionary<int, ConfigDataCelebrifyStoryEventGroupInfo> GetAllConfigDataCelebrifyStoryEventGroupInfo();

	IEnumerable GetAllConfigDataCelebrifyStoryEventGroupInfoEx();

	ConfigDataCelebrifyStoryEventInfo GetConfigDataCelebrifyStoryEventInfo(int p1);

	Dictionary<int, ConfigDataCelebrifyStoryEventInfo> GetAllConfigDataCelebrifyStoryEventInfo();

	IEnumerable GetAllConfigDataCelebrifyStoryEventInfoEx();

	ConfigDataCelebrifyStoryEventParams GetConfigDataCelebrifyStoryEventParams(int p1);

	Dictionary<int, ConfigDataCelebrifyStoryEventParams> GetAllConfigDataCelebrifyStoryEventParams();

	IEnumerable GetAllConfigDataCelebrifyStoryEventParamsEx();

	ConfigDataCelebrifyStoryOriginInfo GetConfigDataCelebrifyStoryOriginInfo(int p1);

	Dictionary<int, ConfigDataCelebrifyStoryOriginInfo> GetAllConfigDataCelebrifyStoryOriginInfo();

	IEnumerable GetAllConfigDataCelebrifyStoryOriginInfoEx();

	ConfigDataCelebrifyStorySoundInfo GetConfigDataCelebrifyStorySoundInfo(int p1);

	Dictionary<int, ConfigDataCelebrifyStorySoundInfo> GetAllConfigDataCelebrifyStorySoundInfo();

	IEnumerable GetAllConfigDataCelebrifyStorySoundInfoEx();

	ConfigDataCelebrifyStorySpineGroupInfo GetConfigDataCelebrifyStorySpineGroupInfo(int p1);

	Dictionary<int, ConfigDataCelebrifyStorySpineGroupInfo> GetAllConfigDataCelebrifyStorySpineGroupInfo();

	IEnumerable GetAllConfigDataCelebrifyStorySpineGroupInfoEx();

	ConfigDataCelebrifyStorySpineInfo GetConfigDataCelebrifyStorySpineInfo(int p1);

	Dictionary<int, ConfigDataCelebrifyStorySpineInfo> GetAllConfigDataCelebrifyStorySpineInfo();

	IEnumerable GetAllConfigDataCelebrifyStorySpineInfoEx();

	ConfigDataCharacterAchievementInfo GetConfigDataCharacterAchievementInfo(int p1);

	Dictionary<int, ConfigDataCharacterAchievementInfo> GetAllConfigDataCharacterAchievementInfo();

	IEnumerable GetAllConfigDataCharacterAchievementInfoEx();

	ConfigDataCharacterAtlasInfo GetConfigDataCharacterAtlasInfo(int p1);

	Dictionary<int, ConfigDataCharacterAtlasInfo> GetAllConfigDataCharacterAtlasInfo();

	IEnumerable GetAllConfigDataCharacterAtlasInfoEx();

	ConfigDataCharacterBaseGodDemonInfo GetConfigDataCharacterBaseGodDemonInfo(int p1);

	Dictionary<int, ConfigDataCharacterBaseGodDemonInfo> GetAllConfigDataCharacterBaseGodDemonInfo();

	IEnumerable GetAllConfigDataCharacterBaseGodDemonInfoEx();

	ConfigDataCharacterBaseInfo GetConfigDataCharacterBaseInfo(int p1);

	Dictionary<int, ConfigDataCharacterBaseInfo> GetAllConfigDataCharacterBaseInfo();

	IEnumerable GetAllConfigDataCharacterBaseInfoEx();

	ConfigDataCharacterEffectInfo GetConfigDataCharacterEffectInfo(int p1);

	Dictionary<int, ConfigDataCharacterEffectInfo> GetAllConfigDataCharacterEffectInfo();

	IEnumerable GetAllConfigDataCharacterEffectInfoEx();

	ConfigDataCharacterEquipEnhanceInfo GetConfigDataCharacterEquipEnhanceInfo(int p1);

	Dictionary<int, ConfigDataCharacterEquipEnhanceInfo> GetAllConfigDataCharacterEquipEnhanceInfo();

	IEnumerable GetAllConfigDataCharacterEquipEnhanceInfoEx();

	ConfigDataCharacterEquipInfo GetConfigDataCharacterEquipInfo(int p1);

	Dictionary<int, ConfigDataCharacterEquipInfo> GetAllConfigDataCharacterEquipInfo();

	IEnumerable GetAllConfigDataCharacterEquipInfoEx();

	ConfigDataCharacterEquipRarityInfo GetConfigDataCharacterEquipRarityInfo(int p1);

	Dictionary<int, ConfigDataCharacterEquipRarityInfo> GetAllConfigDataCharacterEquipRarityInfo();

	IEnumerable GetAllConfigDataCharacterEquipRarityInfoEx();

	ConfigDataCharacterEquipSuitInfo GetConfigDataCharacterEquipSuitInfo(int p1);

	Dictionary<int, ConfigDataCharacterEquipSuitInfo> GetAllConfigDataCharacterEquipSuitInfo();

	IEnumerable GetAllConfigDataCharacterEquipSuitInfoEx();

	ConfigDataCharacterEvaluateInfo GetConfigDataCharacterEvaluateInfo(int p1);

	Dictionary<int, ConfigDataCharacterEvaluateInfo> GetAllConfigDataCharacterEvaluateInfo();

	IEnumerable GetAllConfigDataCharacterEvaluateInfoEx();

	ConfigDataCharacterExclusiveMaterialInfo GetConfigDataCharacterExclusiveMaterialInfo(int p1);

	Dictionary<int, ConfigDataCharacterExclusiveMaterialInfo> GetAllConfigDataCharacterExclusiveMaterialInfo();

	IEnumerable GetAllConfigDataCharacterExclusiveMaterialInfoEx();

	ConfigDataCharacterFastUpgradeInfo GetConfigDataCharacterFastUpgradeInfo(int p1);

	Dictionary<int, ConfigDataCharacterFastUpgradeInfo> GetAllConfigDataCharacterFastUpgradeInfo();

	IEnumerable GetAllConfigDataCharacterFastUpgradeInfoEx();

	ConfigDataCharacterFettersGroupInfo GetConfigDataCharacterFettersGroupInfo(int p1);

	Dictionary<int, ConfigDataCharacterFettersGroupInfo> GetAllConfigDataCharacterFettersGroupInfo();

	IEnumerable GetAllConfigDataCharacterFettersGroupInfoEx();

	ConfigDataCharacterFootprintAchievementInfo GetConfigDataCharacterFootprintAchievementInfo(int p1);

	Dictionary<int, ConfigDataCharacterFootprintAchievementInfo> GetAllConfigDataCharacterFootprintAchievementInfo();

	IEnumerable GetAllConfigDataCharacterFootprintAchievementInfoEx();

	ConfigDataCharacterGroupSkinInfo GetConfigDataCharacterGroupSkinInfo(int p1);

	Dictionary<int, ConfigDataCharacterGroupSkinInfo> GetAllConfigDataCharacterGroupSkinInfo();

	IEnumerable GetAllConfigDataCharacterGroupSkinInfoEx();

	ConfigDataCharacterInCamp GetConfigDataCharacterInCamp(int p1);

	Dictionary<int, ConfigDataCharacterInCamp> GetAllConfigDataCharacterInCamp();

	IEnumerable GetAllConfigDataCharacterInCampEx();

	ConfigDataCharacterInfo GetConfigDataCharacterInfo(int p1);

	Dictionary<int, ConfigDataCharacterInfo> GetAllConfigDataCharacterInfo();

	IEnumerable GetAllConfigDataCharacterInfoEx();

	ConfigDataCharacterKillEffectInfo GetConfigDataCharacterKillEffectInfo(int p1);

	Dictionary<int, ConfigDataCharacterKillEffectInfo> GetAllConfigDataCharacterKillEffectInfo();

	IEnumerable GetAllConfigDataCharacterKillEffectInfoEx();

	ConfigDataCharacterLevelInfo GetConfigDataCharacterLevelInfo(int p1);

	Dictionary<int, ConfigDataCharacterLevelInfo> GetAllConfigDataCharacterLevelInfo();

	IEnumerable GetAllConfigDataCharacterLevelInfoEx();

	ConfigDataCharacterLifeData GetConfigDataCharacterLifeData(int p1);

	Dictionary<int, ConfigDataCharacterLifeData> GetAllConfigDataCharacterLifeData();

	IEnumerable GetAllConfigDataCharacterLifeDataEx();

	ConfigDataCharacterLocationData GetConfigDataCharacterLocationData(int p1);

	Dictionary<int, ConfigDataCharacterLocationData> GetAllConfigDataCharacterLocationData();

	IEnumerable GetAllConfigDataCharacterLocationDataEx();

	ConfigDataCharacterOriginData GetConfigDataCharacterOriginData(int p1);

	Dictionary<int, ConfigDataCharacterOriginData> GetAllConfigDataCharacterOriginData();

	IEnumerable GetAllConfigDataCharacterOriginDataEx();

	ConfigDataCharacterPerformanceInfo GetConfigDataCharacterPerformanceInfo(int p1);

	Dictionary<int, ConfigDataCharacterPerformanceInfo> GetAllConfigDataCharacterPerformanceInfo();

	IEnumerable GetAllConfigDataCharacterPerformanceInfoEx();

	ConfigDataCharacterPicture GetConfigDataCharacterPicture(int p1);

	Dictionary<int, ConfigDataCharacterPicture> GetAllConfigDataCharacterPicture();

	IEnumerable GetAllConfigDataCharacterPictureEx();

	ConfigDataCharacterPropertyQuality GetConfigDataCharacterPropertyQuality(int p1);

	Dictionary<int, ConfigDataCharacterPropertyQuality> GetAllConfigDataCharacterPropertyQuality();

	IEnumerable GetAllConfigDataCharacterPropertyQualityEx();

	ConfigDataCharacterRefreshInCamp GetConfigDataCharacterRefreshInCamp(int p1);

	Dictionary<int, ConfigDataCharacterRefreshInCamp> GetAllConfigDataCharacterRefreshInCamp();

	IEnumerable GetAllConfigDataCharacterRefreshInCampEx();

	ConfigDataCharacterReInforceInfo GetConfigDataCharacterReInforceInfo(int p1);

	Dictionary<int, ConfigDataCharacterReInforceInfo> GetAllConfigDataCharacterReInforceInfo();

	IEnumerable GetAllConfigDataCharacterReInforceInfoEx();

	ConfigDataCharacterRelationshipInfo GetConfigDataCharacterRelationshipInfo(int p1);

	Dictionary<int, ConfigDataCharacterRelationshipInfo> GetAllConfigDataCharacterRelationshipInfo();

	IEnumerable GetAllConfigDataCharacterRelationshipInfoEx();

	ConfigDataCharacterRiderInfo GetConfigDataCharacterRiderInfo(int p1);

	Dictionary<int, ConfigDataCharacterRiderInfo> GetAllConfigDataCharacterRiderInfo();

	IEnumerable GetAllConfigDataCharacterRiderInfoEx();

	ConfigDataCharacterSkillEffectInfo GetConfigDataCharacterSkillEffectInfo(int p1);

	Dictionary<int, ConfigDataCharacterSkillEffectInfo> GetAllConfigDataCharacterSkillEffectInfo();

	IEnumerable GetAllConfigDataCharacterSkillEffectInfoEx();

	ConfigDataCharacterSkillFixup GetConfigDataCharacterSkillFixup(int p1);

	Dictionary<int, ConfigDataCharacterSkillFixup> GetAllConfigDataCharacterSkillFixup();

	IEnumerable GetAllConfigDataCharacterSkillFixupEx();

	ConfigDataCharacterSkinInCamp GetConfigDataCharacterSkinInCamp(int p1);

	Dictionary<int, ConfigDataCharacterSkinInCamp> GetAllConfigDataCharacterSkinInCamp();

	IEnumerable GetAllConfigDataCharacterSkinInCampEx();

	ConfigDataCharacterStargazingInfo GetConfigDataCharacterStargazingInfo(int p1);

	Dictionary<int, ConfigDataCharacterStargazingInfo> GetAllConfigDataCharacterStargazingInfo();

	IEnumerable GetAllConfigDataCharacterStargazingInfoEx();

	ConfigDataCharacterStargazingLevelInfo GetConfigDataCharacterStargazingLevelInfo(int p1);

	Dictionary<int, ConfigDataCharacterStargazingLevelInfo> GetAllConfigDataCharacterStargazingLevelInfo();

	IEnumerable GetAllConfigDataCharacterStargazingLevelInfoEx();

	ConfigDataCharacterStargazingStepInfo GetConfigDataCharacterStargazingStepInfo(int p1);

	Dictionary<int, ConfigDataCharacterStargazingStepInfo> GetAllConfigDataCharacterStargazingStepInfo();

	IEnumerable GetAllConfigDataCharacterStargazingStepInfoEx();

	ConfigDataCharacterStarGrowInfo GetConfigDataCharacterStarGrowInfo(int p1);

	Dictionary<int, ConfigDataCharacterStarGrowInfo> GetAllConfigDataCharacterStarGrowInfo();

	IEnumerable GetAllConfigDataCharacterStarGrowInfoEx();

	ConfigDataCharacterTopLvFixInfo GetConfigDataCharacterTopLvFixInfo(int p1);

	Dictionary<int, ConfigDataCharacterTopLvFixInfo> GetAllConfigDataCharacterTopLvFixInfo();

	IEnumerable GetAllConfigDataCharacterTopLvFixInfoEx();

	ConfigDataCharacterWeaponInfo GetConfigDataCharacterWeaponInfo(int p1);

	Dictionary<int, ConfigDataCharacterWeaponInfo> GetAllConfigDataCharacterWeaponInfo();

	IEnumerable GetAllConfigDataCharacterWeaponInfoEx();

	ConfigDataCharAssociationInfo GetConfigDataCharAssociationInfo(int p1);

	Dictionary<int, ConfigDataCharAssociationInfo> GetAllConfigDataCharAssociationInfo();

	IEnumerable GetAllConfigDataCharAssociationInfoEx();

	ConfigDataCharBodyInfo GetConfigDataCharBodyInfo(int p1);

	Dictionary<int, ConfigDataCharBodyInfo> GetAllConfigDataCharBodyInfo();

	IEnumerable GetAllConfigDataCharBodyInfoEx();

	ConfigDataCharGodDemonLinkSlotInfo GetConfigDataCharGodDemonLinkSlotInfo(int p1);

	Dictionary<int, ConfigDataCharGodDemonLinkSlotInfo> GetAllConfigDataCharGodDemonLinkSlotInfo();

	IEnumerable GetAllConfigDataCharGodDemonLinkSlotInfoEx();

	ConfigDataCharImageInfo GetConfigDataCharImageInfo(int p1);

	Dictionary<int, ConfigDataCharImageInfo> GetAllConfigDataCharImageInfo();

	IEnumerable GetAllConfigDataCharImageInfoEx();

	ConfigDataChasmClientInfo GetConfigDataChasmClientInfo(int p1);

	Dictionary<int, ConfigDataChasmClientInfo> GetAllConfigDataChasmClientInfo();

	IEnumerable GetAllConfigDataChasmClientInfoEx();

	ConfigDataChasmInfo GetConfigDataChasmInfo(int p1);

	Dictionary<int, ConfigDataChasmInfo> GetAllConfigDataChasmInfo();

	IEnumerable GetAllConfigDataChasmInfoEx();

	ConfigDataChasmNodeInfo GetConfigDataChasmNodeInfo(int p1);

	Dictionary<int, ConfigDataChasmNodeInfo> GetAllConfigDataChasmNodeInfo();

	IEnumerable GetAllConfigDataChasmNodeInfoEx();

	ConfigDataChasmPointInfo GetConfigDataChasmPointInfo(int p1);

	Dictionary<int, ConfigDataChasmPointInfo> GetAllConfigDataChasmPointInfo();

	IEnumerable GetAllConfigDataChasmPointInfoEx();

	ConfigDataChasmRandPointInfo GetConfigDataChasmRandPointInfo(int p1);

	Dictionary<int, ConfigDataChasmRandPointInfo> GetAllConfigDataChasmRandPointInfo();

	IEnumerable GetAllConfigDataChasmRandPointInfoEx();

	ConfigDataChatGrid GetConfigDataChatGrid(int p1);

	Dictionary<int, ConfigDataChatGrid> GetAllConfigDataChatGrid();

	IEnumerable GetAllConfigDataChatGridEx();

	ConfigDataClimbTowerDifficultyInfo GetConfigDataClimbTowerDifficultyInfo(int p1);

	Dictionary<int, ConfigDataClimbTowerDifficultyInfo> GetAllConfigDataClimbTowerDifficultyInfo();

	IEnumerable GetAllConfigDataClimbTowerDifficultyInfoEx();

	ConfigDataClimbTowerEventInfo GetConfigDataClimbTowerEventInfo(int p1);

	Dictionary<int, ConfigDataClimbTowerEventInfo> GetAllConfigDataClimbTowerEventInfo();

	IEnumerable GetAllConfigDataClimbTowerEventInfoEx();

	ConfigDataClimbTowerGameInfo GetConfigDataClimbTowerGameInfo(int p1);

	Dictionary<int, ConfigDataClimbTowerGameInfo> GetAllConfigDataClimbTowerGameInfo();

	IEnumerable GetAllConfigDataClimbTowerGameInfoEx();

	ConfigDataClimbTowerLimitatorInfo GetConfigDataClimbTowerLimitatorInfo(int p1);

	Dictionary<int, ConfigDataClimbTowerLimitatorInfo> GetAllConfigDataClimbTowerLimitatorInfo();

	IEnumerable GetAllConfigDataClimbTowerLimitatorInfoEx();

	ConfigDataClimbTowerTalentInfo GetConfigDataClimbTowerTalentInfo(int p1);

	Dictionary<int, ConfigDataClimbTowerTalentInfo> GetAllConfigDataClimbTowerTalentInfo();

	IEnumerable GetAllConfigDataClimbTowerTalentInfoEx();

	ConfigDataClimbTowerTalentTreeNodeInfo GetConfigDataClimbTowerTalentTreeNodeInfo(int p1);

	Dictionary<int, ConfigDataClimbTowerTalentTreeNodeInfo> GetAllConfigDataClimbTowerTalentTreeNodeInfo();

	IEnumerable GetAllConfigDataClimbTowerTalentTreeNodeInfoEx();

	ConfigDataClimbTowerTriggerInfo GetConfigDataClimbTowerTriggerInfo(int p1);

	Dictionary<int, ConfigDataClimbTowerTriggerInfo> GetAllConfigDataClimbTowerTriggerInfo();

	IEnumerable GetAllConfigDataClimbTowerTriggerInfoEx();

	ConfigDataCliqueChallengeCliqueInfo GetConfigDataCliqueChallengeCliqueInfo(int p1);

	Dictionary<int, ConfigDataCliqueChallengeCliqueInfo> GetAllConfigDataCliqueChallengeCliqueInfo();

	IEnumerable GetAllConfigDataCliqueChallengeCliqueInfoEx();

	ConfigDataCliqueChallengeCollectActivityExtInfo GetConfigDataCliqueChallengeCollectActivityExtInfo(int p1);

	Dictionary<int, ConfigDataCliqueChallengeCollectActivityExtInfo> GetAllConfigDataCliqueChallengeCollectActivityExtInfo();

	IEnumerable GetAllConfigDataCliqueChallengeCollectActivityExtInfoEx();

	ConfigDataCliqueChallengeCollectLimitOpenInfo GetConfigDataCliqueChallengeCollectLimitOpenInfo(int p1);

	Dictionary<int, ConfigDataCliqueChallengeCollectLimitOpenInfo> GetAllConfigDataCliqueChallengeCollectLimitOpenInfo();

	IEnumerable GetAllConfigDataCliqueChallengeCollectLimitOpenInfoEx();

	ConfigDataCliqueChallengeEventCompleteInfo GetConfigDataCliqueChallengeEventCompleteInfo(int p1);

	Dictionary<int, ConfigDataCliqueChallengeEventCompleteInfo> GetAllConfigDataCliqueChallengeEventCompleteInfo();

	IEnumerable GetAllConfigDataCliqueChallengeEventCompleteInfoEx();

	ConfigDataCliqueChallengeEventInfo GetConfigDataCliqueChallengeEventInfo(int p1);

	Dictionary<int, ConfigDataCliqueChallengeEventInfo> GetAllConfigDataCliqueChallengeEventInfo();

	IEnumerable GetAllConfigDataCliqueChallengeEventInfoEx();

	ConfigDataCliqueChallengeLevelInfo GetConfigDataCliqueChallengeLevelInfo(int p1);

	Dictionary<int, ConfigDataCliqueChallengeLevelInfo> GetAllConfigDataCliqueChallengeLevelInfo();

	IEnumerable GetAllConfigDataCliqueChallengeLevelInfoEx();

	ConfigDataCliqueChallengeLinBaoMatCollectInfo GetConfigDataCliqueChallengeLinBaoMatCollectInfo(int p1);

	Dictionary<int, ConfigDataCliqueChallengeLinBaoMatCollectInfo> GetAllConfigDataCliqueChallengeLinBaoMatCollectInfo();

	IEnumerable GetAllConfigDataCliqueChallengeLinBaoMatCollectInfoEx();

	ConfigDataCliqueChallengeSMatchChallengeInfo GetConfigDataCliqueChallengeSMatchChallengeInfo(int p1);

	Dictionary<int, ConfigDataCliqueChallengeSMatchChallengeInfo> GetAllConfigDataCliqueChallengeSMatchChallengeInfo();

	IEnumerable GetAllConfigDataCliqueChallengeSMatchChallengeInfoEx();

	ConfigDataCliqueChallengeSMatchInfo GetConfigDataCliqueChallengeSMatchInfo(int p1);

	Dictionary<int, ConfigDataCliqueChallengeSMatchInfo> GetAllConfigDataCliqueChallengeSMatchInfo();

	IEnumerable GetAllConfigDataCliqueChallengeSMatchInfoEx();

	ConfigDataCliqueChallengeStarBonusInfo GetConfigDataCliqueChallengeStarBonusInfo(int p1);

	Dictionary<int, ConfigDataCliqueChallengeStarBonusInfo> GetAllConfigDataCliqueChallengeStarBonusInfo();

	IEnumerable GetAllConfigDataCliqueChallengeStarBonusInfoEx();

	ConfigDataCliqueCharacter GetConfigDataCliqueCharacter(int p1);

	Dictionary<int, ConfigDataCliqueCharacter> GetAllConfigDataCliqueCharacter();

	IEnumerable GetAllConfigDataCliqueCharacterEx();

	ConfigDataCliqueInfo GetConfigDataCliqueInfo(int p1);

	Dictionary<int, ConfigDataCliqueInfo> GetAllConfigDataCliqueInfo();

	IEnumerable GetAllConfigDataCliqueInfoEx();

	ConfigDataCliqueManual GetConfigDataCliqueManual(int p1);

	Dictionary<int, ConfigDataCliqueManual> GetAllConfigDataCliqueManual();

	IEnumerable GetAllConfigDataCliqueManualEx();

	ConfigDataCliqueMission GetConfigDataCliqueMission(int p1);

	Dictionary<int, ConfigDataCliqueMission> GetAllConfigDataCliqueMission();

	IEnumerable GetAllConfigDataCliqueMissionEx();

	ConfigDataCloudGalleryDifficultyInfo GetConfigDataCloudGalleryDifficultyInfo(int p1);

	Dictionary<int, ConfigDataCloudGalleryDifficultyInfo> GetAllConfigDataCloudGalleryDifficultyInfo();

	IEnumerable GetAllConfigDataCloudGalleryDifficultyInfoEx();

	ConfigDataCloudGalleryEntryInfo GetConfigDataCloudGalleryEntryInfo(int p1);

	Dictionary<int, ConfigDataCloudGalleryEntryInfo> GetAllConfigDataCloudGalleryEntryInfo();

	IEnumerable GetAllConfigDataCloudGalleryEntryInfoEx();

	ConfigDataCloudGalleryLevelInfo GetConfigDataCloudGalleryLevelInfo(int p1);

	Dictionary<int, ConfigDataCloudGalleryLevelInfo> GetAllConfigDataCloudGalleryLevelInfo();

	IEnumerable GetAllConfigDataCloudGalleryLevelInfoEx();

	ConfigDataCloudGalleryScoreRewardInfo GetConfigDataCloudGalleryScoreRewardInfo(int p1);

	Dictionary<int, ConfigDataCloudGalleryScoreRewardInfo> GetAllConfigDataCloudGalleryScoreRewardInfo();

	IEnumerable GetAllConfigDataCloudGalleryScoreRewardInfoEx();

	ConfigDataCollectionBadgeInfo GetConfigDataCollectionBadgeInfo(int p1);

	Dictionary<int, ConfigDataCollectionBadgeInfo> GetAllConfigDataCollectionBadgeInfo();

	IEnumerable GetAllConfigDataCollectionBadgeInfoEx();

	ConfigDataCollectionBadgeRuleInfo GetConfigDataCollectionBadgeRuleInfo(int p1);

	Dictionary<int, ConfigDataCollectionBadgeRuleInfo> GetAllConfigDataCollectionBadgeRuleInfo();

	IEnumerable GetAllConfigDataCollectionBadgeRuleInfoEx();

	ConfigDataCollectionInfo GetConfigDataCollectionInfo(int p1);

	Dictionary<int, ConfigDataCollectionInfo> GetAllConfigDataCollectionInfo();

	IEnumerable GetAllConfigDataCollectionInfoEx();

	ConfigDataCollectionParamInfo GetConfigDataCollectionParamInfo(int p1);

	Dictionary<int, ConfigDataCollectionParamInfo> GetAllConfigDataCollectionParamInfo();

	IEnumerable GetAllConfigDataCollectionParamInfoEx();

	ConfigDataCollectionUnlockInfo GetConfigDataCollectionUnlockInfo(int p1);

	Dictionary<int, ConfigDataCollectionUnlockInfo> GetAllConfigDataCollectionUnlockInfo();

	IEnumerable GetAllConfigDataCollectionUnlockInfoEx();

	ConfigDataColorWeakInfo GetConfigDataColorWeakInfo(int p1);

	Dictionary<int, ConfigDataColorWeakInfo> GetAllConfigDataColorWeakInfo();

	IEnumerable GetAllConfigDataColorWeakInfoEx();

	ConfigDataComboScoreInfo GetConfigDataComboScoreInfo(int p1);

	Dictionary<int, ConfigDataComboScoreInfo> GetAllConfigDataComboScoreInfo();

	IEnumerable GetAllConfigDataComboScoreInfoEx();

	ConfigDataCommonCharPropertiesTemplate GetConfigDataCommonCharPropertiesTemplate(int p1);

	Dictionary<int, ConfigDataCommonCharPropertiesTemplate> GetAllConfigDataCommonCharPropertiesTemplate();

	IEnumerable GetAllConfigDataCommonCharPropertiesTemplateEx();

	ConfigDataCommonEffectInfo GetConfigDataCommonEffectInfo(int p1);

	Dictionary<int, ConfigDataCommonEffectInfo> GetAllConfigDataCommonEffectInfo();

	IEnumerable GetAllConfigDataCommonEffectInfoEx();

	ConfigDataCommonPropertyGroupInfo GetConfigDataCommonPropertyGroupInfo(int p1);

	Dictionary<int, ConfigDataCommonPropertyGroupInfo> GetAllConfigDataCommonPropertyGroupInfo();

	IEnumerable GetAllConfigDataCommonPropertyGroupInfoEx();

	ConfigDataCondBufInfo GetConfigDataCondBufInfo(int p1);

	Dictionary<int, ConfigDataCondBufInfo> GetAllConfigDataCondBufInfo();

	IEnumerable GetAllConfigDataCondBufInfoEx();

	ConfigDataConfigableConst GetConfigDataConfigableConst(int p1);

	Dictionary<int, ConfigDataConfigableConst> GetAllConfigDataConfigableConst();

	IEnumerable GetAllConfigDataConfigableConstEx();

	ConfigDataConfigIDRangeInfo GetConfigDataConfigIDRangeInfo(int p1);

	Dictionary<int, ConfigDataConfigIDRangeInfo> GetAllConfigDataConfigIDRangeInfo();

	IEnumerable GetAllConfigDataConfigIDRangeInfoEx();

	ConfigDataConstColor GetConfigDataConstColor(int p1);

	Dictionary<int, ConfigDataConstColor> GetAllConfigDataConstColor();

	IEnumerable GetAllConfigDataConstColorEx();

	ConfigDataCookingGameJammingRate GetConfigDataCookingGameJammingRate(int p1);

	Dictionary<int, ConfigDataCookingGameJammingRate> GetAllConfigDataCookingGameJammingRate();

	IEnumerable GetAllConfigDataCookingGameJammingRateEx();

	ConfigDataCookingIngredientGenerateRule GetConfigDataCookingIngredientGenerateRule(int p1);

	Dictionary<int, ConfigDataCookingIngredientGenerateRule> GetAllConfigDataCookingIngredientGenerateRule();

	IEnumerable GetAllConfigDataCookingIngredientGenerateRuleEx();

	ConfigDataCookingSeasoningInfo GetConfigDataCookingSeasoningInfo(int p1);

	Dictionary<int, ConfigDataCookingSeasoningInfo> GetAllConfigDataCookingSeasoningInfo();

	IEnumerable GetAllConfigDataCookingSeasoningInfoEx();

	ConfigDataCooperateAttackPerformance GetConfigDataCooperateAttackPerformance(int p1);

	Dictionary<int, ConfigDataCooperateAttackPerformance> GetAllConfigDataCooperateAttackPerformance();

	IEnumerable GetAllConfigDataCooperateAttackPerformanceEx();

	ConfigDataCopySkillDeleteBufInfo GetConfigDataCopySkillDeleteBufInfo(int p1);

	Dictionary<int, ConfigDataCopySkillDeleteBufInfo> GetAllConfigDataCopySkillDeleteBufInfo();

	IEnumerable GetAllConfigDataCopySkillDeleteBufInfoEx();

	ConfigDataCopySkillInheritBufFilterInfo GetConfigDataCopySkillInheritBufFilterInfo(int p1);

	Dictionary<int, ConfigDataCopySkillInheritBufFilterInfo> GetAllConfigDataCopySkillInheritBufFilterInfo();

	IEnumerable GetAllConfigDataCopySkillInheritBufFilterInfoEx();

	ConfigDataCreateLifeInfo GetConfigDataCreateLifeInfo(int p1);

	Dictionary<int, ConfigDataCreateLifeInfo> GetAllConfigDataCreateLifeInfo();

	IEnumerable GetAllConfigDataCreateLifeInfoEx();

	ConfigDataCreateLifeLevelInfo GetConfigDataCreateLifeLevelInfo(int p1);

	Dictionary<int, ConfigDataCreateLifeLevelInfo> GetAllConfigDataCreateLifeLevelInfo();

	IEnumerable GetAllConfigDataCreateLifeLevelInfoEx();

	ConfigDataCrosswordActivityInfo GetConfigDataCrosswordActivityInfo(int p1);

	Dictionary<int, ConfigDataCrosswordActivityInfo> GetAllConfigDataCrosswordActivityInfo();

	IEnumerable GetAllConfigDataCrosswordActivityInfoEx();

	ConfigDataCrosswordAnswerInfo GetConfigDataCrosswordAnswerInfo(int p1);

	Dictionary<int, ConfigDataCrosswordAnswerInfo> GetAllConfigDataCrosswordAnswerInfo();

	IEnumerable GetAllConfigDataCrosswordAnswerInfoEx();

	ConfigDataCrosswordDictionaryInfo GetConfigDataCrosswordDictionaryInfo(int p1);

	Dictionary<int, ConfigDataCrosswordDictionaryInfo> GetAllConfigDataCrosswordDictionaryInfo();

	IEnumerable GetAllConfigDataCrosswordDictionaryInfoEx();

	ConfigDataCrosswordLevelInfo GetConfigDataCrosswordLevelInfo(int p1);

	Dictionary<int, ConfigDataCrosswordLevelInfo> GetAllConfigDataCrosswordLevelInfo();

	IEnumerable GetAllConfigDataCrosswordLevelInfoEx();

	ConfigDataCrosswordMapInfo GetConfigDataCrosswordMapInfo(int p1);

	Dictionary<int, ConfigDataCrosswordMapInfo> GetAllConfigDataCrosswordMapInfo();

	IEnumerable GetAllConfigDataCrosswordMapInfoEx();

	ConfigDataCrosswordMapNodeInfo GetConfigDataCrosswordMapNodeInfo(int p1);

	Dictionary<int, ConfigDataCrosswordMapNodeInfo> GetAllConfigDataCrosswordMapNodeInfo();

	IEnumerable GetAllConfigDataCrosswordMapNodeInfoEx();

	ConfigDataCrushingBlowBuf GetConfigDataCrushingBlowBuf(int p1);

	Dictionary<int, ConfigDataCrushingBlowBuf> GetAllConfigDataCrushingBlowBuf();

	IEnumerable GetAllConfigDataCrushingBlowBufEx();

	ConfigDataCTriditionalStyleBufDropInfo GetConfigDataCTriditionalStyleBufDropInfo(int p1);

	Dictionary<int, ConfigDataCTriditionalStyleBufDropInfo> GetAllConfigDataCTriditionalStyleBufDropInfo();

	IEnumerable GetAllConfigDataCTriditionalStyleBufDropInfoEx();

	ConfigDataCTriditionalStyleBufGroupInfo GetConfigDataCTriditionalStyleBufGroupInfo(int p1);

	Dictionary<int, ConfigDataCTriditionalStyleBufGroupInfo> GetAllConfigDataCTriditionalStyleBufGroupInfo();

	IEnumerable GetAllConfigDataCTriditionalStyleBufGroupInfoEx();

	ConfigDataCTriditionalStyleBufInfo GetConfigDataCTriditionalStyleBufInfo(int p1);

	Dictionary<int, ConfigDataCTriditionalStyleBufInfo> GetAllConfigDataCTriditionalStyleBufInfo();

	IEnumerable GetAllConfigDataCTriditionalStyleBufInfoEx();

	ConfigDataCTriditionalStyleCharacterExpInfo GetConfigDataCTriditionalStyleCharacterExpInfo(int p1);

	Dictionary<int, ConfigDataCTriditionalStyleCharacterExpInfo> GetAllConfigDataCTriditionalStyleCharacterExpInfo();

	IEnumerable GetAllConfigDataCTriditionalStyleCharacterExpInfoEx();

	ConfigDataCTriditionalStyleEntryExtInfo GetConfigDataCTriditionalStyleEntryExtInfo(int p1);

	Dictionary<int, ConfigDataCTriditionalStyleEntryExtInfo> GetAllConfigDataCTriditionalStyleEntryExtInfo();

	IEnumerable GetAllConfigDataCTriditionalStyleEntryExtInfoEx();

	ConfigDataCTriditionalStyleEntryInfo GetConfigDataCTriditionalStyleEntryInfo(int p1);

	Dictionary<int, ConfigDataCTriditionalStyleEntryInfo> GetAllConfigDataCTriditionalStyleEntryInfo();

	IEnumerable GetAllConfigDataCTriditionalStyleEntryInfoEx();

	ConfigDataCTriditionalStyleExploerLevelUpInfo GetConfigDataCTriditionalStyleExploerLevelUpInfo(int p1);

	Dictionary<int, ConfigDataCTriditionalStyleExploerLevelUpInfo> GetAllConfigDataCTriditionalStyleExploerLevelUpInfo();

	IEnumerable GetAllConfigDataCTriditionalStyleExploerLevelUpInfoEx();

	ConfigDataCTriditionalStyleExtCharsInfo GetConfigDataCTriditionalStyleExtCharsInfo(int p1);

	Dictionary<int, ConfigDataCTriditionalStyleExtCharsInfo> GetAllConfigDataCTriditionalStyleExtCharsInfo();

	IEnumerable GetAllConfigDataCTriditionalStyleExtCharsInfoEx();

	ConfigDataCTriditionalStyleExtInitEnvInfo GetConfigDataCTriditionalStyleExtInitEnvInfo(int p1);

	Dictionary<int, ConfigDataCTriditionalStyleExtInitEnvInfo> GetAllConfigDataCTriditionalStyleExtInitEnvInfo();

	IEnumerable GetAllConfigDataCTriditionalStyleExtInitEnvInfoEx();

	ConfigDataCTriditionalStyleExtLevelInfo GetConfigDataCTriditionalStyleExtLevelInfo(int p1);

	Dictionary<int, ConfigDataCTriditionalStyleExtLevelInfo> GetAllConfigDataCTriditionalStyleExtLevelInfo();

	IEnumerable GetAllConfigDataCTriditionalStyleExtLevelInfoEx();

	ConfigDataCTriditionalStyleLevelInfo GetConfigDataCTriditionalStyleLevelInfo(int p1);

	Dictionary<int, ConfigDataCTriditionalStyleLevelInfo> GetAllConfigDataCTriditionalStyleLevelInfo();

	IEnumerable GetAllConfigDataCTriditionalStyleLevelInfoEx();

	ConfigDataCTriditionalStyleWaveInfo GetConfigDataCTriditionalStyleWaveInfo(int p1);

	Dictionary<int, ConfigDataCTriditionalStyleWaveInfo> GetAllConfigDataCTriditionalStyleWaveInfo();

	IEnumerable GetAllConfigDataCTriditionalStyleWaveInfoEx();

	ConfigDataCurrencyInfo GetConfigDataCurrencyInfo(int p1);

	Dictionary<int, ConfigDataCurrencyInfo> GetAllConfigDataCurrencyInfo();

	IEnumerable GetAllConfigDataCurrencyInfoEx();

	ConfigDataCustomizedHeadInfo GetConfigDataCustomizedHeadInfo(int p1);

	Dictionary<int, ConfigDataCustomizedHeadInfo> GetAllConfigDataCustomizedHeadInfo();

	IEnumerable GetAllConfigDataCustomizedHeadInfoEx();

	ConfigDataCustomPeakArenaPublicHeroPoolInfo GetConfigDataCustomPeakArenaPublicHeroPoolInfo(int p1);

	Dictionary<int, ConfigDataCustomPeakArenaPublicHeroPoolInfo> GetAllConfigDataCustomPeakArenaPublicHeroPoolInfo();

	IEnumerable GetAllConfigDataCustomPeakArenaPublicHeroPoolInfoEx();

	ConfigDataCutInVideo GetConfigDataCutInVideo(int p1);

	Dictionary<int, ConfigDataCutInVideo> GetAllConfigDataCutInVideo();

	IEnumerable GetAllConfigDataCutInVideoEx();

	ConfigDataDailyMissionScoreRewardInfo GetConfigDataDailyMissionScoreRewardInfo(int p1);

	Dictionary<int, ConfigDataDailyMissionScoreRewardInfo> GetAllConfigDataDailyMissionScoreRewardInfo();

	IEnumerable GetAllConfigDataDailyMissionScoreRewardInfoEx();

	ConfigDataDanmuShowInfo GetConfigDataDanmuShowInfo(int p1);

	Dictionary<int, ConfigDataDanmuShowInfo> GetAllConfigDataDanmuShowInfo();

	IEnumerable GetAllConfigDataDanmuShowInfoEx();

	ConfigDataDelegateCondTypeInfo GetConfigDataDelegateCondTypeInfo(int p1);

	Dictionary<int, ConfigDataDelegateCondTypeInfo> GetAllConfigDataDelegateCondTypeInfo();

	IEnumerable GetAllConfigDataDelegateCondTypeInfoEx();

	ConfigDataDelegateMissionInfo GetConfigDataDelegateMissionInfo(int p1);

	Dictionary<int, ConfigDataDelegateMissionInfo> GetAllConfigDataDelegateMissionInfo();

	IEnumerable GetAllConfigDataDelegateMissionInfoEx();

	ConfigDataDelegateMissionSlotInfo GetConfigDataDelegateMissionSlotInfo(int p1);

	Dictionary<int, ConfigDataDelegateMissionSlotInfo> GetAllConfigDataDelegateMissionSlotInfo();

	IEnumerable GetAllConfigDataDelegateMissionSlotInfoEx();

	ConfigDataDeviceSetting GetConfigDataDeviceSetting(int p1);

	Dictionary<int, ConfigDataDeviceSetting> GetAllConfigDataDeviceSetting();

	IEnumerable GetAllConfigDataDeviceSettingEx();

	ConfigDataDialogBaomuInfo GetConfigDataDialogBaomuInfo(int p1);

	Dictionary<int, ConfigDataDialogBaomuInfo> GetAllConfigDataDialogBaomuInfo();

	IEnumerable GetAllConfigDataDialogBaomuInfoEx();

	ConfigDataDialogMonitorInfo GetConfigDataDialogMonitorInfo(int p1);

	Dictionary<int, ConfigDataDialogMonitorInfo> GetAllConfigDataDialogMonitorInfo();

	IEnumerable GetAllConfigDataDialogMonitorInfoEx();

	ConfigDataDialogueInfo GetConfigDataDialogueInfo(int p1);

	Dictionary<int, ConfigDataDialogueInfo> GetAllConfigDataDialogueInfo();

	IEnumerable GetAllConfigDataDialogueInfoEx();

	ConfigDataDialogueShowTypeGroup GetConfigDataDialogueShowTypeGroup(int p1);

	Dictionary<int, ConfigDataDialogueShowTypeGroup> GetAllConfigDataDialogueShowTypeGroup();

	IEnumerable GetAllConfigDataDialogueShowTypeGroupEx();

	ConfigDataDiceAroundRewardInfo GetConfigDataDiceAroundRewardInfo(int p1);

	Dictionary<int, ConfigDataDiceAroundRewardInfo> GetAllConfigDataDiceAroundRewardInfo();

	IEnumerable GetAllConfigDataDiceAroundRewardInfoEx();

	ConfigDataDiceTableRewardInfo GetConfigDataDiceTableRewardInfo(int p1);

	Dictionary<int, ConfigDataDiceTableRewardInfo> GetAllConfigDataDiceTableRewardInfo();

	IEnumerable GetAllConfigDataDiceTableRewardInfoEx();

	ConfigDataDiceTableSetting GetConfigDataDiceTableSetting(int p1);

	Dictionary<int, ConfigDataDiceTableSetting> GetAllConfigDataDiceTableSetting();

	IEnumerable GetAllConfigDataDiceTableSettingEx();

	ConfigDataDistrictInfo GetConfigDataDistrictInfo(int p1);

	Dictionary<int, ConfigDataDistrictInfo> GetAllConfigDataDistrictInfo();

	IEnumerable GetAllConfigDataDistrictInfoEx();

	ConfigDataDivineWeaponBattleInfo GetConfigDataDivineWeaponBattleInfo(int p1);

	Dictionary<int, ConfigDataDivineWeaponBattleInfo> GetAllConfigDataDivineWeaponBattleInfo();

	IEnumerable GetAllConfigDataDivineWeaponBattleInfoEx();

	ConfigDataDivineWeaponEnhanceGroupInfo GetConfigDataDivineWeaponEnhanceGroupInfo(int p1);

	Dictionary<int, ConfigDataDivineWeaponEnhanceGroupInfo> GetAllConfigDataDivineWeaponEnhanceGroupInfo();

	IEnumerable GetAllConfigDataDivineWeaponEnhanceGroupInfoEx();

	ConfigDataDivineWeaponEnhanceUnitInfo GetConfigDataDivineWeaponEnhanceUnitInfo(int p1);

	Dictionary<int, ConfigDataDivineWeaponEnhanceUnitInfo> GetAllConfigDataDivineWeaponEnhanceUnitInfo();

	IEnumerable GetAllConfigDataDivineWeaponEnhanceUnitInfoEx();

	ConfigDataDivineWeaponEnhanceUnitLevelInfo GetConfigDataDivineWeaponEnhanceUnitLevelInfo(int p1);

	Dictionary<int, ConfigDataDivineWeaponEnhanceUnitLevelInfo> GetAllConfigDataDivineWeaponEnhanceUnitLevelInfo();

	IEnumerable GetAllConfigDataDivineWeaponEnhanceUnitLevelInfoEx();

	ConfigDataDivineWeaponInfo GetConfigDataDivineWeaponInfo(int p1);

	Dictionary<int, ConfigDataDivineWeaponInfo> GetAllConfigDataDivineWeaponInfo();

	IEnumerable GetAllConfigDataDivineWeaponInfoEx();

	ConfigDataDivineWeaponSkillLevelInfo GetConfigDataDivineWeaponSkillLevelInfo(int p1);

	Dictionary<int, ConfigDataDivineWeaponSkillLevelInfo> GetAllConfigDataDivineWeaponSkillLevelInfo();

	IEnumerable GetAllConfigDataDivineWeaponSkillLevelInfoEx();

	ConfigDataDramaBehavior GetConfigDataDramaBehavior(int p1);

	Dictionary<int, ConfigDataDramaBehavior> GetAllConfigDataDramaBehavior();

	IEnumerable GetAllConfigDataDramaBehaviorEx();

	ConfigDataDreamSealItem GetConfigDataDreamSealItem(int p1);

	Dictionary<int, ConfigDataDreamSealItem> GetAllConfigDataDreamSealItem();

	IEnumerable GetAllConfigDataDreamSealItemEx();

	ConfigDataDropGroupInfo GetConfigDataDropGroupInfo(int p1);

	Dictionary<int, ConfigDataDropGroupInfo> GetAllConfigDataDropGroupInfo();

	IEnumerable GetAllConfigDataDropGroupInfoEx();

	ConfigDataDropRewardInfo GetConfigDataDropRewardInfo(int p1);

	Dictionary<int, ConfigDataDropRewardInfo> GetAllConfigDataDropRewardInfo();

	IEnumerable GetAllConfigDataDropRewardInfoEx();

	ConfigDataDunHuangMuralColorInfo GetConfigDataDunHuangMuralColorInfo(int p1);

	Dictionary<int, ConfigDataDunHuangMuralColorInfo> GetAllConfigDataDunHuangMuralColorInfo();

	IEnumerable GetAllConfigDataDunHuangMuralColorInfoEx();

	ConfigDataDunHuangMuralInfo GetConfigDataDunHuangMuralInfo(int p1);

	Dictionary<int, ConfigDataDunHuangMuralInfo> GetAllConfigDataDunHuangMuralInfo();

	IEnumerable GetAllConfigDataDunHuangMuralInfoEx();

	ConfigDataDunHuangMuralPaintInfo GetConfigDataDunHuangMuralPaintInfo(int p1);

	Dictionary<int, ConfigDataDunHuangMuralPaintInfo> GetAllConfigDataDunHuangMuralPaintInfo();

	IEnumerable GetAllConfigDataDunHuangMuralPaintInfoEx();

	ConfigDataDunHuangMuralRegionInfo GetConfigDataDunHuangMuralRegionInfo(int p1);

	Dictionary<int, ConfigDataDunHuangMuralRegionInfo> GetAllConfigDataDunHuangMuralRegionInfo();

	IEnumerable GetAllConfigDataDunHuangMuralRegionInfoEx();

	ConfigDataDunHuangUIComplement GetConfigDataDunHuangUIComplement(int p1);

	Dictionary<int, ConfigDataDunHuangUIComplement> GetAllConfigDataDunHuangUIComplement();

	IEnumerable GetAllConfigDataDunHuangUIComplementEx();

	ConfigDataEightDiagramAssistBufInfo GetConfigDataEightDiagramAssistBufInfo(int p1);

	Dictionary<int, ConfigDataEightDiagramAssistBufInfo> GetAllConfigDataEightDiagramAssistBufInfo();

	IEnumerable GetAllConfigDataEightDiagramAssistBufInfoEx();

	ConfigDataEightDiagramAssistInfo GetConfigDataEightDiagramAssistInfo(int p1);

	Dictionary<int, ConfigDataEightDiagramAssistInfo> GetAllConfigDataEightDiagramAssistInfo();

	IEnumerable GetAllConfigDataEightDiagramAssistInfoEx();

	ConfigDataEightDiagramEntryInfo GetConfigDataEightDiagramEntryInfo(int p1);

	Dictionary<int, ConfigDataEightDiagramEntryInfo> GetAllConfigDataEightDiagramEntryInfo();

	IEnumerable GetAllConfigDataEightDiagramEntryInfoEx();

	ConfigDataEightDiagramLevelInfo GetConfigDataEightDiagramLevelInfo(int p1);

	Dictionary<int, ConfigDataEightDiagramLevelInfo> GetAllConfigDataEightDiagramLevelInfo();

	IEnumerable GetAllConfigDataEightDiagramLevelInfoEx();

	ConfigDataEnchantmentScrollSelectInfo GetConfigDataEnchantmentScrollSelectInfo(int p1);

	Dictionary<int, ConfigDataEnchantmentScrollSelectInfo> GetAllConfigDataEnchantmentScrollSelectInfo();

	IEnumerable GetAllConfigDataEnchantmentScrollSelectInfoEx();

	ConfigDataEnclosureBufInfo GetConfigDataEnclosureBufInfo(int p1);

	Dictionary<int, ConfigDataEnclosureBufInfo> GetAllConfigDataEnclosureBufInfo();

	IEnumerable GetAllConfigDataEnclosureBufInfoEx();

	ConfigDataEnclosureBufLevelInfo GetConfigDataEnclosureBufLevelInfo(int p1);

	Dictionary<int, ConfigDataEnclosureBufLevelInfo> GetAllConfigDataEnclosureBufLevelInfo();

	IEnumerable GetAllConfigDataEnclosureBufLevelInfoEx();

	ConfigDataEnergyPriceInfo GetConfigDataEnergyPriceInfo(int p1);

	Dictionary<int, ConfigDataEnergyPriceInfo> GetAllConfigDataEnergyPriceInfo();

	IEnumerable GetAllConfigDataEnergyPriceInfoEx();

	ConfigDataEquipSeparatorKongFuModuleInfo GetConfigDataEquipSeparatorKongFuModuleInfo(int p1);

	Dictionary<int, ConfigDataEquipSeparatorKongFuModuleInfo> GetAllConfigDataEquipSeparatorKongFuModuleInfo();

	IEnumerable GetAllConfigDataEquipSeparatorKongFuModuleInfoEx();

	ConfigDataEquipSeparatorKongFuSetupInfo GetConfigDataEquipSeparatorKongFuSetupInfo(int p1);

	Dictionary<int, ConfigDataEquipSeparatorKongFuSetupInfo> GetAllConfigDataEquipSeparatorKongFuSetupInfo();

	IEnumerable GetAllConfigDataEquipSeparatorKongFuSetupInfoEx();

	ConfigDataEquipSeparatorTypeInfo GetConfigDataEquipSeparatorTypeInfo(int p1);

	Dictionary<int, ConfigDataEquipSeparatorTypeInfo> GetAllConfigDataEquipSeparatorTypeInfo();

	IEnumerable GetAllConfigDataEquipSeparatorTypeInfoEx();

	ConfigDataEventCompleteSequenceInfo GetConfigDataEventCompleteSequenceInfo(int p1);

	Dictionary<int, ConfigDataEventCompleteSequenceInfo> GetAllConfigDataEventCompleteSequenceInfo();

	IEnumerable GetAllConfigDataEventCompleteSequenceInfoEx();

	ConfigDataEverydaySignRewardInfo GetConfigDataEverydaySignRewardInfo(int p1);

	Dictionary<int, ConfigDataEverydaySignRewardInfo> GetAllConfigDataEverydaySignRewardInfo();

	IEnumerable GetAllConfigDataEverydaySignRewardInfoEx();

	ConfigDataExchangeStoreItemInfo GetConfigDataExchangeStoreItemInfo(int p1);

	Dictionary<int, ConfigDataExchangeStoreItemInfo> GetAllConfigDataExchangeStoreItemInfo();

	IEnumerable GetAllConfigDataExchangeStoreItemInfoEx();

	ConfigDataExclusiveMaterialReplaceInfo GetConfigDataExclusiveMaterialReplaceInfo(int p1);

	Dictionary<int, ConfigDataExclusiveMaterialReplaceInfo> GetAllConfigDataExclusiveMaterialReplaceInfo();

	IEnumerable GetAllConfigDataExclusiveMaterialReplaceInfoEx();

	ConfigDataExpInstanceLevelInfo GetConfigDataExpInstanceLevelInfo(int p1);

	Dictionary<int, ConfigDataExpInstanceLevelInfo> GetAllConfigDataExpInstanceLevelInfo();

	IEnumerable GetAllConfigDataExpInstanceLevelInfoEx();

	ConfigDataExtraHpBarCharacterInfo GetConfigDataExtraHpBarCharacterInfo(int p1);

	Dictionary<int, ConfigDataExtraHpBarCharacterInfo> GetAllConfigDataExtraHpBarCharacterInfo();

	IEnumerable GetAllConfigDataExtraHpBarCharacterInfoEx();

	ConfigDataExtraHpBarEfxShowInfo GetConfigDataExtraHpBarEfxShowInfo(int p1);

	Dictionary<int, ConfigDataExtraHpBarEfxShowInfo> GetAllConfigDataExtraHpBarEfxShowInfo();

	IEnumerable GetAllConfigDataExtraHpBarEfxShowInfoEx();

	ConfigDataExtraHpBarInfo GetConfigDataExtraHpBarInfo(int p1);

	Dictionary<int, ConfigDataExtraHpBarInfo> GetAllConfigDataExtraHpBarInfo();

	IEnumerable GetAllConfigDataExtraHpBarInfoEx();

	ConfigDataExtraHpBarShowCondInfo GetConfigDataExtraHpBarShowCondInfo(int p1);

	Dictionary<int, ConfigDataExtraHpBarShowCondInfo> GetAllConfigDataExtraHpBarShowCondInfo();

	IEnumerable GetAllConfigDataExtraHpBarShowCondInfoEx();

	ConfigDataExtraHpBarTriggerItem GetConfigDataExtraHpBarTriggerItem(int p1);

	Dictionary<int, ConfigDataExtraHpBarTriggerItem> GetAllConfigDataExtraHpBarTriggerItem();

	IEnumerable GetAllConfigDataExtraHpBarTriggerItemEx();

	ConfigDataFaBaoActivityConditionInfo GetConfigDataFaBaoActivityConditionInfo(int p1);

	Dictionary<int, ConfigDataFaBaoActivityConditionInfo> GetAllConfigDataFaBaoActivityConditionInfo();

	IEnumerable GetAllConfigDataFaBaoActivityConditionInfoEx();

	ConfigDataFaBaoAttachEnergyActivityInfo GetConfigDataFaBaoAttachEnergyActivityInfo(int p1);

	Dictionary<int, ConfigDataFaBaoAttachEnergyActivityInfo> GetAllConfigDataFaBaoAttachEnergyActivityInfo();

	IEnumerable GetAllConfigDataFaBaoAttachEnergyActivityInfoEx();

	ConfigDataFaBaoAttachEnergyInfo GetConfigDataFaBaoAttachEnergyInfo(int p1);

	Dictionary<int, ConfigDataFaBaoAttachEnergyInfo> GetAllConfigDataFaBaoAttachEnergyInfo();

	IEnumerable GetAllConfigDataFaBaoAttachEnergyInfoEx();

	ConfigDataFaBaoCarryInfo GetConfigDataFaBaoCarryInfo(int p1);

	Dictionary<int, ConfigDataFaBaoCarryInfo> GetAllConfigDataFaBaoCarryInfo();

	IEnumerable GetAllConfigDataFaBaoCarryInfoEx();

	ConfigDataFaBaoCarryProcessInfo GetConfigDataFaBaoCarryProcessInfo(int p1);

	Dictionary<int, ConfigDataFaBaoCarryProcessInfo> GetAllConfigDataFaBaoCarryProcessInfo();

	IEnumerable GetAllConfigDataFaBaoCarryProcessInfoEx();

	ConfigDataFaBaoChallengeActivityInfo GetConfigDataFaBaoChallengeActivityInfo(int p1);

	Dictionary<int, ConfigDataFaBaoChallengeActivityInfo> GetAllConfigDataFaBaoChallengeActivityInfo();

	IEnumerable GetAllConfigDataFaBaoChallengeActivityInfoEx();

	ConfigDataFaBaoChallengeFabaoLevelInfo GetConfigDataFaBaoChallengeFabaoLevelInfo(int p1);

	Dictionary<int, ConfigDataFaBaoChallengeFabaoLevelInfo> GetAllConfigDataFaBaoChallengeFabaoLevelInfo();

	IEnumerable GetAllConfigDataFaBaoChallengeFabaoLevelInfoEx();

	ConfigDataFaBaoChallengeLevelInfo GetConfigDataFaBaoChallengeLevelInfo(int p1);

	Dictionary<int, ConfigDataFaBaoChallengeLevelInfo> GetAllConfigDataFaBaoChallengeLevelInfo();

	IEnumerable GetAllConfigDataFaBaoChallengeLevelInfoEx();

	ConfigDataFaBaoEnchantSlotInfo GetConfigDataFaBaoEnchantSlotInfo(int p1);

	Dictionary<int, ConfigDataFaBaoEnchantSlotInfo> GetAllConfigDataFaBaoEnchantSlotInfo();

	IEnumerable GetAllConfigDataFaBaoEnchantSlotInfoEx();

	ConfigDataFaBaoEnergyRecoverRuleInfo GetConfigDataFaBaoEnergyRecoverRuleInfo(int p1);

	Dictionary<int, ConfigDataFaBaoEnergyRecoverRuleInfo> GetAllConfigDataFaBaoEnergyRecoverRuleInfo();

	IEnumerable GetAllConfigDataFaBaoEnergyRecoverRuleInfoEx();

	ConfigDataFaBaoForgeSlotInfo GetConfigDataFaBaoForgeSlotInfo(int p1);

	Dictionary<int, ConfigDataFaBaoForgeSlotInfo> GetAllConfigDataFaBaoForgeSlotInfo();

	IEnumerable GetAllConfigDataFaBaoForgeSlotInfoEx();

	ConfigDataFaBaoGlobalActivityConditionInfo GetConfigDataFaBaoGlobalActivityConditionInfo(int p1);

	Dictionary<int, ConfigDataFaBaoGlobalActivityConditionInfo> GetAllConfigDataFaBaoGlobalActivityConditionInfo();

	IEnumerable GetAllConfigDataFaBaoGlobalActivityConditionInfoEx();

	ConfigDataFaBaoInfo GetConfigDataFaBaoInfo(int p1);

	Dictionary<int, ConfigDataFaBaoInfo> GetAllConfigDataFaBaoInfo();

	IEnumerable GetAllConfigDataFaBaoInfoEx();

	ConfigDataFaBaoInitLinbao GetConfigDataFaBaoInitLinbao(int p1);

	Dictionary<int, ConfigDataFaBaoInitLinbao> GetAllConfigDataFaBaoInitLinbao();

	IEnumerable GetAllConfigDataFaBaoInitLinbaoEx();

	ConfigDataFaBaoLevelInfo GetConfigDataFaBaoLevelInfo(int p1);

	Dictionary<int, ConfigDataFaBaoLevelInfo> GetAllConfigDataFaBaoLevelInfo();

	IEnumerable GetAllConfigDataFaBaoLevelInfoEx();

	ConfigDataFaBaoLimitModeInfo GetConfigDataFaBaoLimitModeInfo(int p1);

	Dictionary<int, ConfigDataFaBaoLimitModeInfo> GetAllConfigDataFaBaoLimitModeInfo();

	IEnumerable GetAllConfigDataFaBaoLimitModeInfoEx();

	ConfigDataFaBaoLimitOpenInfo GetConfigDataFaBaoLimitOpenInfo(int p1);

	Dictionary<int, ConfigDataFaBaoLimitOpenInfo> GetAllConfigDataFaBaoLimitOpenInfo();

	IEnumerable GetAllConfigDataFaBaoLimitOpenInfoEx();

	ConfigDataFaBaoLinbaoFragmentExchangeInfo GetConfigDataFaBaoLinbaoFragmentExchangeInfo(int p1);

	Dictionary<int, ConfigDataFaBaoLinbaoFragmentExchangeInfo> GetAllConfigDataFaBaoLinbaoFragmentExchangeInfo();

	IEnumerable GetAllConfigDataFaBaoLinbaoFragmentExchangeInfoEx();

	ConfigDataFaBaoLinbaoHBInfo GetConfigDataFaBaoLinbaoHBInfo(int p1);

	Dictionary<int, ConfigDataFaBaoLinbaoHBInfo> GetAllConfigDataFaBaoLinbaoHBInfo();

	IEnumerable GetAllConfigDataFaBaoLinbaoHBInfoEx();

	ConfigDataFaBaoLinbaoInfo GetConfigDataFaBaoLinbaoInfo(int p1);

	Dictionary<int, ConfigDataFaBaoLinbaoInfo> GetAllConfigDataFaBaoLinbaoInfo();

	IEnumerable GetAllConfigDataFaBaoLinbaoInfoEx();

	ConfigDataFaBaoPropertyVal GetConfigDataFaBaoPropertyVal(int p1);

	Dictionary<int, ConfigDataFaBaoPropertyVal> GetAllConfigDataFaBaoPropertyVal();

	IEnumerable GetAllConfigDataFaBaoPropertyValEx();

	ConfigDataFaBaoRuleInfo GetConfigDataFaBaoRuleInfo(int p1);

	Dictionary<int, ConfigDataFaBaoRuleInfo> GetAllConfigDataFaBaoRuleInfo();

	IEnumerable GetAllConfigDataFaBaoRuleInfoEx();

	ConfigDataFaBaoSkillInfo GetConfigDataFaBaoSkillInfo(int p1);

	Dictionary<int, ConfigDataFaBaoSkillInfo> GetAllConfigDataFaBaoSkillInfo();

	IEnumerable GetAllConfigDataFaBaoSkillInfoEx();

	ConfigDataFaBaoSoulSlotExtInfo GetConfigDataFaBaoSoulSlotExtInfo(int p1);

	Dictionary<int, ConfigDataFaBaoSoulSlotExtInfo> GetAllConfigDataFaBaoSoulSlotExtInfo();

	IEnumerable GetAllConfigDataFaBaoSoulSlotExtInfoEx();

	ConfigDataFaBaoSoulSlotInfo GetConfigDataFaBaoSoulSlotInfo(int p1);

	Dictionary<int, ConfigDataFaBaoSoulSlotInfo> GetAllConfigDataFaBaoSoulSlotInfo();

	IEnumerable GetAllConfigDataFaBaoSoulSlotInfoEx();

	ConfigDataFacilitieSuppressRule GetConfigDataFacilitieSuppressRule(int p1);

	Dictionary<int, ConfigDataFacilitieSuppressRule> GetAllConfigDataFacilitieSuppressRule();

	IEnumerable GetAllConfigDataFacilitieSuppressRuleEx();

	ConfigDataFastMatchingArena GetConfigDataFastMatchingArena(int p1);

	Dictionary<int, ConfigDataFastMatchingArena> GetAllConfigDataFastMatchingArena();

	IEnumerable GetAllConfigDataFastMatchingArenaEx();

	ConfigDataFateTurntableLotteryCostInfo GetConfigDataFateTurntableLotteryCostInfo(int p1);

	Dictionary<int, ConfigDataFateTurntableLotteryCostInfo> GetAllConfigDataFateTurntableLotteryCostInfo();

	IEnumerable GetAllConfigDataFateTurntableLotteryCostInfoEx();

	ConfigDataFateTurntablePool GetConfigDataFateTurntablePool(int p1);

	Dictionary<int, ConfigDataFateTurntablePool> GetAllConfigDataFateTurntablePool();

	IEnumerable GetAllConfigDataFateTurntablePoolEx();

	ConfigDataFeiHuaLingInfo GetConfigDataFeiHuaLingInfo(int p1);

	Dictionary<int, ConfigDataFeiHuaLingInfo> GetAllConfigDataFeiHuaLingInfo();

	IEnumerable GetAllConfigDataFeiHuaLingInfoEx();

	ConfigDataFengShenAssistInfo GetConfigDataFengShenAssistInfo(int p1);

	Dictionary<int, ConfigDataFengShenAssistInfo> GetAllConfigDataFengShenAssistInfo();

	IEnumerable GetAllConfigDataFengShenAssistInfoEx();

	ConfigDataFengShenAssistListInfo GetConfigDataFengShenAssistListInfo(int p1);

	Dictionary<int, ConfigDataFengShenAssistListInfo> GetAllConfigDataFengShenAssistListInfo();

	IEnumerable GetAllConfigDataFengShenAssistListInfoEx();

	ConfigDataFengShenBattleSceneInfo GetConfigDataFengShenBattleSceneInfo(int p1);

	Dictionary<int, ConfigDataFengShenBattleSceneInfo> GetAllConfigDataFengShenBattleSceneInfo();

	IEnumerable GetAllConfigDataFengShenBattleSceneInfoEx();

	ConfigDataFengShenEffectGroupInfo GetConfigDataFengShenEffectGroupInfo(int p1);

	Dictionary<int, ConfigDataFengShenEffectGroupInfo> GetAllConfigDataFengShenEffectGroupInfo();

	IEnumerable GetAllConfigDataFengShenEffectGroupInfoEx();

	ConfigDataFengShenEffectInfo GetConfigDataFengShenEffectInfo(int p1);

	Dictionary<int, ConfigDataFengShenEffectInfo> GetAllConfigDataFengShenEffectInfo();

	IEnumerable GetAllConfigDataFengShenEffectInfoEx();

	ConfigDataFengShenEntryInfo GetConfigDataFengShenEntryInfo(int p1);

	Dictionary<int, ConfigDataFengShenEntryInfo> GetAllConfigDataFengShenEntryInfo();

	IEnumerable GetAllConfigDataFengShenEntryInfoEx();

	ConfigDataFengShenLevelInfo GetConfigDataFengShenLevelInfo(int p1);

	Dictionary<int, ConfigDataFengShenLevelInfo> GetAllConfigDataFengShenLevelInfo();

	IEnumerable GetAllConfigDataFengShenLevelInfoEx();

	ConfigDataFengShenMapEventInfo GetConfigDataFengShenMapEventInfo(int p1);

	Dictionary<int, ConfigDataFengShenMapEventInfo> GetAllConfigDataFengShenMapEventInfo();

	IEnumerable GetAllConfigDataFengShenMapEventInfoEx();

	ConfigDataFengShenMapEventPoolInfo GetConfigDataFengShenMapEventPoolInfo(int p1);

	Dictionary<int, ConfigDataFengShenMapEventPoolInfo> GetAllConfigDataFengShenMapEventPoolInfo();

	IEnumerable GetAllConfigDataFengShenMapEventPoolInfoEx();

	ConfigDataFengShenMapEventRandomInfo GetConfigDataFengShenMapEventRandomInfo(int p1);

	Dictionary<int, ConfigDataFengShenMapEventRandomInfo> GetAllConfigDataFengShenMapEventRandomInfo();

	IEnumerable GetAllConfigDataFengShenMapEventRandomInfoEx();

	ConfigDataFengShenPracticeNodeInfo GetConfigDataFengShenPracticeNodeInfo(int p1);

	Dictionary<int, ConfigDataFengShenPracticeNodeInfo> GetAllConfigDataFengShenPracticeNodeInfo();

	IEnumerable GetAllConfigDataFengShenPracticeNodeInfoEx();

	ConfigDataFengShenPracticeTree GetConfigDataFengShenPracticeTree(int p1);

	Dictionary<int, ConfigDataFengShenPracticeTree> GetAllConfigDataFengShenPracticeTree();

	IEnumerable GetAllConfigDataFengShenPracticeTreeEx();

	ConfigDataFengShenPropertyQuality GetConfigDataFengShenPropertyQuality(int p1);

	Dictionary<int, ConfigDataFengShenPropertyQuality> GetAllConfigDataFengShenPropertyQuality();

	IEnumerable GetAllConfigDataFengShenPropertyQualityEx();

	ConfigDataFengShenRelationInfo GetConfigDataFengShenRelationInfo(int p1);

	Dictionary<int, ConfigDataFengShenRelationInfo> GetAllConfigDataFengShenRelationInfo();

	IEnumerable GetAllConfigDataFengShenRelationInfoEx();

	ConfigDataFengShenRoundChiefRelationInfo GetConfigDataFengShenRoundChiefRelationInfo(int p1);

	Dictionary<int, ConfigDataFengShenRoundChiefRelationInfo> GetAllConfigDataFengShenRoundChiefRelationInfo();

	IEnumerable GetAllConfigDataFengShenRoundChiefRelationInfoEx();

	ConfigDataFengShenRoundInfo GetConfigDataFengShenRoundInfo(int p1);

	Dictionary<int, ConfigDataFengShenRoundInfo> GetAllConfigDataFengShenRoundInfo();

	IEnumerable GetAllConfigDataFengShenRoundInfoEx();

	ConfigDataFengShenScheduleInfo GetConfigDataFengShenScheduleInfo(int p1);

	Dictionary<int, ConfigDataFengShenScheduleInfo> GetAllConfigDataFengShenScheduleInfo();

	IEnumerable GetAllConfigDataFengShenScheduleInfoEx();

	ConfigDataFengShenSkillInfo GetConfigDataFengShenSkillInfo(int p1);

	Dictionary<int, ConfigDataFengShenSkillInfo> GetAllConfigDataFengShenSkillInfo();

	IEnumerable GetAllConfigDataFengShenSkillInfoEx();

	ConfigDataFengShenStoreUIComplement GetConfigDataFengShenStoreUIComplement(int p1);

	Dictionary<int, ConfigDataFengShenStoreUIComplement> GetAllConfigDataFengShenStoreUIComplement();

	IEnumerable GetAllConfigDataFengShenStoreUIComplementEx();

	ConfigDataFengShenTrainingEventPoolInfo GetConfigDataFengShenTrainingEventPoolInfo(int p1);

	Dictionary<int, ConfigDataFengShenTrainingEventPoolInfo> GetAllConfigDataFengShenTrainingEventPoolInfo();

	IEnumerable GetAllConfigDataFengShenTrainingEventPoolInfoEx();

	ConfigDataFengShenTrainingInstructionInfo GetConfigDataFengShenTrainingInstructionInfo(int p1);

	Dictionary<int, ConfigDataFengShenTrainingInstructionInfo> GetAllConfigDataFengShenTrainingInstructionInfo();

	IEnumerable GetAllConfigDataFengShenTrainingInstructionInfoEx();

	ConfigDataFengShenTrainingMoraleMultipleInfo GetConfigDataFengShenTrainingMoraleMultipleInfo(int p1);

	Dictionary<int, ConfigDataFengShenTrainingMoraleMultipleInfo> GetAllConfigDataFengShenTrainingMoraleMultipleInfo();

	IEnumerable GetAllConfigDataFengShenTrainingMoraleMultipleInfoEx();

	ConfigDataFengShenTrainingSkillPoolInfo GetConfigDataFengShenTrainingSkillPoolInfo(int p1);

	Dictionary<int, ConfigDataFengShenTrainingSkillPoolInfo> GetAllConfigDataFengShenTrainingSkillPoolInfo();

	IEnumerable GetAllConfigDataFengShenTrainingSkillPoolInfoEx();

	ConfigDataFestiveHotSpring GetConfigDataFestiveHotSpring(int p1);

	Dictionary<int, ConfigDataFestiveHotSpring> GetAllConfigDataFestiveHotSpring();

	IEnumerable GetAllConfigDataFestiveHotSpringEx();

	ConfigDataFestiveHotSpringCharGroup GetConfigDataFestiveHotSpringCharGroup(int p1);

	Dictionary<int, ConfigDataFestiveHotSpringCharGroup> GetAllConfigDataFestiveHotSpringCharGroup();

	IEnumerable GetAllConfigDataFestiveHotSpringCharGroupEx();

	ConfigDataFestiveHotSpringCharId GetConfigDataFestiveHotSpringCharId(int p1);

	Dictionary<int, ConfigDataFestiveHotSpringCharId> GetAllConfigDataFestiveHotSpringCharId();

	IEnumerable GetAllConfigDataFestiveHotSpringCharIdEx();

	ConfigDataFestiveHotSpringWayPoint GetConfigDataFestiveHotSpringWayPoint(int p1);

	Dictionary<int, ConfigDataFestiveHotSpringWayPoint> GetAllConfigDataFestiveHotSpringWayPoint();

	IEnumerable GetAllConfigDataFestiveHotSpringWayPointEx();

	ConfigDataFestiveShiTang GetConfigDataFestiveShiTang(int p1);

	Dictionary<int, ConfigDataFestiveShiTang> GetAllConfigDataFestiveShiTang();

	IEnumerable GetAllConfigDataFestiveShiTangEx();

	ConfigDataFestiveValueInfo GetConfigDataFestiveValueInfo(int p1);

	Dictionary<int, ConfigDataFestiveValueInfo> GetAllConfigDataFestiveValueInfo();

	IEnumerable GetAllConfigDataFestiveValueInfoEx();

	ConfigDataFishGameInfo GetConfigDataFishGameInfo(int p1);

	Dictionary<int, ConfigDataFishGameInfo> GetAllConfigDataFishGameInfo();

	IEnumerable GetAllConfigDataFishGameInfoEx();

	ConfigDataFishInfo GetConfigDataFishInfo(int p1);

	Dictionary<int, ConfigDataFishInfo> GetAllConfigDataFishInfo();

	IEnumerable GetAllConfigDataFishInfoEx();

	ConfigDataFishLevelInfo GetConfigDataFishLevelInfo(int p1);

	Dictionary<int, ConfigDataFishLevelInfo> GetAllConfigDataFishLevelInfo();

	IEnumerable GetAllConfigDataFishLevelInfoEx();

	ConfigDataFishMapInfo GetConfigDataFishMapInfo(int p1);

	Dictionary<int, ConfigDataFishMapInfo> GetAllConfigDataFishMapInfo();

	IEnumerable GetAllConfigDataFishMapInfoEx();

	ConfigDataFishMoveInfo GetConfigDataFishMoveInfo(int p1);

	Dictionary<int, ConfigDataFishMoveInfo> GetAllConfigDataFishMoveInfo();

	IEnumerable GetAllConfigDataFishMoveInfoEx();

	ConfigDataFishPointInfo GetConfigDataFishPointInfo(int p1);

	Dictionary<int, ConfigDataFishPointInfo> GetAllConfigDataFishPointInfo();

	IEnumerable GetAllConfigDataFishPointInfoEx();

	ConfigDataFixedStoreItemInfo GetConfigDataFixedStoreItemInfo(int p1);

	Dictionary<int, ConfigDataFixedStoreItemInfo> GetAllConfigDataFixedStoreItemInfo();

	IEnumerable GetAllConfigDataFixedStoreItemInfoEx();

	ConfigDataFixSoulStoneInfo GetConfigDataFixSoulStoneInfo(int p1);

	Dictionary<int, ConfigDataFixSoulStoneInfo> GetAllConfigDataFixSoulStoneInfo();

	IEnumerable GetAllConfigDataFixSoulStoneInfoEx();

	ConfigDataFlowerPooGroupInfo GetConfigDataFlowerPooGroupInfo(int p1);

	Dictionary<int, ConfigDataFlowerPooGroupInfo> GetAllConfigDataFlowerPooGroupInfo();

	IEnumerable GetAllConfigDataFlowerPooGroupInfoEx();

	ConfigDataFlowerPoolNodeInfo GetConfigDataFlowerPoolNodeInfo(int p1);

	Dictionary<int, ConfigDataFlowerPoolNodeInfo> GetAllConfigDataFlowerPoolNodeInfo();

	IEnumerable GetAllConfigDataFlowerPoolNodeInfoEx();

	ConfigDataFlyObjetInfo GetConfigDataFlyObjetInfo(int p1);

	Dictionary<int, ConfigDataFlyObjetInfo> GetAllConfigDataFlyObjetInfo();

	IEnumerable GetAllConfigDataFlyObjetInfoEx();

	ConfigDataFoodInfo GetConfigDataFoodInfo(int p1);

	Dictionary<int, ConfigDataFoodInfo> GetAllConfigDataFoodInfo();

	IEnumerable GetAllConfigDataFoodInfoEx();

	ConfigDataFootprintAchievementGroupInfo GetConfigDataFootprintAchievementGroupInfo(int p1);

	Dictionary<int, ConfigDataFootprintAchievementGroupInfo> GetAllConfigDataFootprintAchievementGroupInfo();

	IEnumerable GetAllConfigDataFootprintAchievementGroupInfoEx();

	ConfigDataFreeTenSelectTimesInfo GetConfigDataFreeTenSelectTimesInfo(int p1);

	Dictionary<int, ConfigDataFreeTenSelectTimesInfo> GetAllConfigDataFreeTenSelectTimesInfo();

	IEnumerable GetAllConfigDataFreeTenSelectTimesInfoEx();

	ConfigDataFunctionOpenComponent GetConfigDataFunctionOpenComponent(int p1);

	Dictionary<int, ConfigDataFunctionOpenComponent> GetAllConfigDataFunctionOpenComponent();

	IEnumerable GetAllConfigDataFunctionOpenComponentEx();

	ConfigDataFundDailySignRewardInfo GetConfigDataFundDailySignRewardInfo(int p1);

	Dictionary<int, ConfigDataFundDailySignRewardInfo> GetAllConfigDataFundDailySignRewardInfo();

	IEnumerable GetAllConfigDataFundDailySignRewardInfoEx();

	ConfigDataFundInfo GetConfigDataFundInfo(int p1);

	Dictionary<int, ConfigDataFundInfo> GetAllConfigDataFundInfo();

	IEnumerable GetAllConfigDataFundInfoEx();

	ConfigDataGameFunctionOpenInfo GetConfigDataGameFunctionOpenInfo(int p1);

	Dictionary<int, ConfigDataGameFunctionOpenInfo> GetAllConfigDataGameFunctionOpenInfo();

	IEnumerable GetAllConfigDataGameFunctionOpenInfoEx();

	ConfigDataGDTribulation3DSceneItemInfo GetConfigDataGDTribulation3DSceneItemInfo(int p1);

	Dictionary<int, ConfigDataGDTribulation3DSceneItemInfo> GetAllConfigDataGDTribulation3DSceneItemInfo();

	IEnumerable GetAllConfigDataGDTribulation3DSceneItemInfoEx();

	ConfigDataGDTribulationBossBattleInfo GetConfigDataGDTribulationBossBattleInfo(int p1);

	Dictionary<int, ConfigDataGDTribulationBossBattleInfo> GetAllConfigDataGDTribulationBossBattleInfo();

	IEnumerable GetAllConfigDataGDTribulationBossBattleInfoEx();

	ConfigDataGDTribulationChallengeBattleInfo GetConfigDataGDTribulationChallengeBattleInfo(int p1);

	Dictionary<int, ConfigDataGDTribulationChallengeBattleInfo> GetAllConfigDataGDTribulationChallengeBattleInfo();

	IEnumerable GetAllConfigDataGDTribulationChallengeBattleInfoEx();

	ConfigDataGDTribulationChallengeInfo GetConfigDataGDTribulationChallengeInfo(int p1);

	Dictionary<int, ConfigDataGDTribulationChallengeInfo> GetAllConfigDataGDTribulationChallengeInfo();

	IEnumerable GetAllConfigDataGDTribulationChallengeInfoEx();

	ConfigDataGDTribulationCreditRewardInfo GetConfigDataGDTribulationCreditRewardInfo(int p1);

	Dictionary<int, ConfigDataGDTribulationCreditRewardInfo> GetAllConfigDataGDTribulationCreditRewardInfo();

	IEnumerable GetAllConfigDataGDTribulationCreditRewardInfoEx();

	ConfigDataGDTribulationDialogInfo GetConfigDataGDTribulationDialogInfo(int p1);

	Dictionary<int, ConfigDataGDTribulationDialogInfo> GetAllConfigDataGDTribulationDialogInfo();

	IEnumerable GetAllConfigDataGDTribulationDialogInfoEx();

	ConfigDataGDTribulationEntryInfo GetConfigDataGDTribulationEntryInfo(int p1);

	Dictionary<int, ConfigDataGDTribulationEntryInfo> GetAllConfigDataGDTribulationEntryInfo();

	IEnumerable GetAllConfigDataGDTribulationEntryInfoEx();

	ConfigDataGDTribulationFaBaoCharExtInfo GetConfigDataGDTribulationFaBaoCharExtInfo(int p1);

	Dictionary<int, ConfigDataGDTribulationFaBaoCharExtInfo> GetAllConfigDataGDTribulationFaBaoCharExtInfo();

	IEnumerable GetAllConfigDataGDTribulationFaBaoCharExtInfoEx();

	ConfigDataGDTribulationFaBaoInfo GetConfigDataGDTribulationFaBaoInfo(int p1);

	Dictionary<int, ConfigDataGDTribulationFaBaoInfo> GetAllConfigDataGDTribulationFaBaoInfo();

	IEnumerable GetAllConfigDataGDTribulationFaBaoInfoEx();

	ConfigDataGDTribulationFaBaoSetupInfo GetConfigDataGDTribulationFaBaoSetupInfo(int p1);

	Dictionary<int, ConfigDataGDTribulationFaBaoSetupInfo> GetAllConfigDataGDTribulationFaBaoSetupInfo();

	IEnumerable GetAllConfigDataGDTribulationFaBaoSetupInfoEx();

	ConfigDataGDTribulationFabaoStrengthInfo GetConfigDataGDTribulationFabaoStrengthInfo(int p1);

	Dictionary<int, ConfigDataGDTribulationFabaoStrengthInfo> GetAllConfigDataGDTribulationFabaoStrengthInfo();

	IEnumerable GetAllConfigDataGDTribulationFabaoStrengthInfoEx();

	ConfigDataGDTribulationLeaderInfo GetConfigDataGDTribulationLeaderInfo(int p1);

	Dictionary<int, ConfigDataGDTribulationLeaderInfo> GetAllConfigDataGDTribulationLeaderInfo();

	IEnumerable GetAllConfigDataGDTribulationLeaderInfoEx();

	ConfigDataGDTribulationLeaderSkillInfo GetConfigDataGDTribulationLeaderSkillInfo(int p1);

	Dictionary<int, ConfigDataGDTribulationLeaderSkillInfo> GetAllConfigDataGDTribulationLeaderSkillInfo();

	IEnumerable GetAllConfigDataGDTribulationLeaderSkillInfoEx();

	ConfigDataGDTribulationLevelInfo GetConfigDataGDTribulationLevelInfo(int p1);

	Dictionary<int, ConfigDataGDTribulationLevelInfo> GetAllConfigDataGDTribulationLevelInfo();

	IEnumerable GetAllConfigDataGDTribulationLevelInfoEx();

	ConfigDataGDTribulationMapFxInfo GetConfigDataGDTribulationMapFxInfo(int p1);

	Dictionary<int, ConfigDataGDTribulationMapFxInfo> GetAllConfigDataGDTribulationMapFxInfo();

	IEnumerable GetAllConfigDataGDTribulationMapFxInfoEx();

	ConfigDataGDTribulationNormalBattleInfo GetConfigDataGDTribulationNormalBattleInfo(int p1);

	Dictionary<int, ConfigDataGDTribulationNormalBattleInfo> GetAllConfigDataGDTribulationNormalBattleInfo();

	IEnumerable GetAllConfigDataGDTribulationNormalBattleInfoEx();

	ConfigDataGDTribulationResidentRewardInfo GetConfigDataGDTribulationResidentRewardInfo(int p1);

	Dictionary<int, ConfigDataGDTribulationResidentRewardInfo> GetAllConfigDataGDTribulationResidentRewardInfo();

	IEnumerable GetAllConfigDataGDTribulationResidentRewardInfoEx();

	ConfigDataGDTribulationSeasonRankRewardInfo GetConfigDataGDTribulationSeasonRankRewardInfo(int p1);

	Dictionary<int, ConfigDataGDTribulationSeasonRankRewardInfo> GetAllConfigDataGDTribulationSeasonRankRewardInfo();

	IEnumerable GetAllConfigDataGDTribulationSeasonRankRewardInfoEx();

	ConfigDataGDTribulationSPCharSetupInfo GetConfigDataGDTribulationSPCharSetupInfo(int p1);

	Dictionary<int, ConfigDataGDTribulationSPCharSetupInfo> GetAllConfigDataGDTribulationSPCharSetupInfo();

	IEnumerable GetAllConfigDataGDTribulationSPCharSetupInfoEx();

	ConfigDataGDTribulationTreasureInfo GetConfigDataGDTribulationTreasureInfo(int p1);

	Dictionary<int, ConfigDataGDTribulationTreasureInfo> GetAllConfigDataGDTribulationTreasureInfo();

	IEnumerable GetAllConfigDataGDTribulationTreasureInfoEx();

	ConfigDataGenericIconInfo GetConfigDataGenericIconInfo(int p1);

	Dictionary<int, ConfigDataGenericIconInfo> GetAllConfigDataGenericIconInfo();

	IEnumerable GetAllConfigDataGenericIconInfoEx();

	ConfigDataGiftCDKeyInfo GetConfigDataGiftCDKeyInfo(int p1);

	Dictionary<int, ConfigDataGiftCDKeyInfo> GetAllConfigDataGiftCDKeyInfo();

	IEnumerable GetAllConfigDataGiftCDKeyInfoEx();

	ConfigDataGiftItemFilter GetConfigDataGiftItemFilter(int p1);

	Dictionary<int, ConfigDataGiftItemFilter> GetAllConfigDataGiftItemFilter();

	IEnumerable GetAllConfigDataGiftItemFilterEx();

	ConfigDataGlobalEventEffectInfo GetConfigDataGlobalEventEffectInfo(int p1);

	Dictionary<int, ConfigDataGlobalEventEffectInfo> GetAllConfigDataGlobalEventEffectInfo();

	IEnumerable GetAllConfigDataGlobalEventEffectInfoEx();

	ConfigDataGodDemonLinkSlotRatioInfo GetConfigDataGodDemonLinkSlotRatioInfo(int p1);

	Dictionary<int, ConfigDataGodDemonLinkSlotRatioInfo> GetAllConfigDataGodDemonLinkSlotRatioInfo();

	IEnumerable GetAllConfigDataGodDemonLinkSlotRatioInfoEx();

	ConfigDataGreenSnakeUIAction GetConfigDataGreenSnakeUIAction(int p1);

	Dictionary<int, ConfigDataGreenSnakeUIAction> GetAllConfigDataGreenSnakeUIAction();

	IEnumerable GetAllConfigDataGreenSnakeUIActionEx();

	ConfigDataGridActorEventHandlerInfo GetConfigDataGridActorEventHandlerInfo(int p1);

	Dictionary<int, ConfigDataGridActorEventHandlerInfo> GetAllConfigDataGridActorEventHandlerInfo();

	IEnumerable GetAllConfigDataGridActorEventHandlerInfoEx();

	ConfigDataGroundBufConvertRule GetConfigDataGroundBufConvertRule(int p1);

	Dictionary<int, ConfigDataGroundBufConvertRule> GetAllConfigDataGroundBufConvertRule();

	IEnumerable GetAllConfigDataGroundBufConvertRuleEx();

	ConfigDataGrowUpBadgeInfo GetConfigDataGrowUpBadgeInfo(int p1);

	Dictionary<int, ConfigDataGrowUpBadgeInfo> GetAllConfigDataGrowUpBadgeInfo();

	IEnumerable GetAllConfigDataGrowUpBadgeInfoEx();

	ConfigDataGuildActivityScheduleInfo GetConfigDataGuildActivityScheduleInfo(int p1);

	Dictionary<int, ConfigDataGuildActivityScheduleInfo> GetAllConfigDataGuildActivityScheduleInfo();

	IEnumerable GetAllConfigDataGuildActivityScheduleInfoEx();

	ConfigDataGuildBattleAttackInstructionInfo GetConfigDataGuildBattleAttackInstructionInfo(int p1);

	Dictionary<int, ConfigDataGuildBattleAttackInstructionInfo> GetAllConfigDataGuildBattleAttackInstructionInfo();

	IEnumerable GetAllConfigDataGuildBattleAttackInstructionInfoEx();

	ConfigDataGuildBattleBalanceInfo GetConfigDataGuildBattleBalanceInfo(int p1);

	Dictionary<int, ConfigDataGuildBattleBalanceInfo> GetAllConfigDataGuildBattleBalanceInfo();

	IEnumerable GetAllConfigDataGuildBattleBalanceInfoEx();

	ConfigDataGuildBattleDefFormationIndexInfo GetConfigDataGuildBattleDefFormationIndexInfo(int p1);

	Dictionary<int, ConfigDataGuildBattleDefFormationIndexInfo> GetAllConfigDataGuildBattleDefFormationIndexInfo();

	IEnumerable GetAllConfigDataGuildBattleDefFormationIndexInfoEx();

	ConfigDataGuildBattleFetterInfo GetConfigDataGuildBattleFetterInfo(int p1);

	Dictionary<int, ConfigDataGuildBattleFetterInfo> GetAllConfigDataGuildBattleFetterInfo();

	IEnumerable GetAllConfigDataGuildBattleFetterInfoEx();

	ConfigDataGuildBattleGradeInfo GetConfigDataGuildBattleGradeInfo(int p1);

	Dictionary<int, ConfigDataGuildBattleGradeInfo> GetAllConfigDataGuildBattleGradeInfo();

	IEnumerable GetAllConfigDataGuildBattleGradeInfoEx();

	ConfigDataGuildBattleHPInheritInfo GetConfigDataGuildBattleHPInheritInfo(int p1);

	Dictionary<int, ConfigDataGuildBattleHPInheritInfo> GetAllConfigDataGuildBattleHPInheritInfo();

	IEnumerable GetAllConfigDataGuildBattleHPInheritInfoEx();

	ConfigDataGuildBattleInfo GetConfigDataGuildBattleInfo(int p1);

	Dictionary<int, ConfigDataGuildBattleInfo> GetAllConfigDataGuildBattleInfo();

	IEnumerable GetAllConfigDataGuildBattleInfoEx();

	ConfigDataGuildBattleMatchGroupInfo GetConfigDataGuildBattleMatchGroupInfo(int p1);

	Dictionary<int, ConfigDataGuildBattleMatchGroupInfo> GetAllConfigDataGuildBattleMatchGroupInfo();

	IEnumerable GetAllConfigDataGuildBattleMatchGroupInfoEx();

	ConfigDataGuildBattleMatchInfo GetConfigDataGuildBattleMatchInfo(int p1);

	Dictionary<int, ConfigDataGuildBattleMatchInfo> GetAllConfigDataGuildBattleMatchInfo();

	IEnumerable GetAllConfigDataGuildBattleMatchInfoEx();

	ConfigDataGuildBattlePveAchieveInfo GetConfigDataGuildBattlePveAchieveInfo(int p1);

	Dictionary<int, ConfigDataGuildBattlePveAchieveInfo> GetAllConfigDataGuildBattlePveAchieveInfo();

	IEnumerable GetAllConfigDataGuildBattlePveAchieveInfoEx();

	ConfigDataGuildBattlePveHeroInfo GetConfigDataGuildBattlePveHeroInfo(int p1);

	Dictionary<int, ConfigDataGuildBattlePveHeroInfo> GetAllConfigDataGuildBattlePveHeroInfo();

	IEnumerable GetAllConfigDataGuildBattlePveHeroInfoEx();

	ConfigDataGuildBattlePveHeroPoolInfo GetConfigDataGuildBattlePveHeroPoolInfo(int p1);

	Dictionary<int, ConfigDataGuildBattlePveHeroPoolInfo> GetAllConfigDataGuildBattlePveHeroPoolInfo();

	IEnumerable GetAllConfigDataGuildBattlePveHeroPoolInfoEx();

	ConfigDataGuildBattlePveLevelGroupInfo GetConfigDataGuildBattlePveLevelGroupInfo(int p1);

	Dictionary<int, ConfigDataGuildBattlePveLevelGroupInfo> GetAllConfigDataGuildBattlePveLevelGroupInfo();

	IEnumerable GetAllConfigDataGuildBattlePveLevelGroupInfoEx();

	ConfigDataGuildBattlePveLevelInfo GetConfigDataGuildBattlePveLevelInfo(int p1);

	Dictionary<int, ConfigDataGuildBattlePveLevelInfo> GetAllConfigDataGuildBattlePveLevelInfo();

	IEnumerable GetAllConfigDataGuildBattlePveLevelInfoEx();

	ConfigDataGuildBattleRobotDefFormationInfo GetConfigDataGuildBattleRobotDefFormationInfo(int p1);

	Dictionary<int, ConfigDataGuildBattleRobotDefFormationInfo> GetAllConfigDataGuildBattleRobotDefFormationInfo();

	IEnumerable GetAllConfigDataGuildBattleRobotDefFormationInfoEx();

	ConfigDataGuildBattleRobotInfo GetConfigDataGuildBattleRobotInfo(int p1);

	Dictionary<int, ConfigDataGuildBattleRobotInfo> GetAllConfigDataGuildBattleRobotInfo();

	IEnumerable GetAllConfigDataGuildBattleRobotInfoEx();

	ConfigDataGuildBossGroupInfo GetConfigDataGuildBossGroupInfo(int p1);

	Dictionary<int, ConfigDataGuildBossGroupInfo> GetAllConfigDataGuildBossGroupInfo();

	IEnumerable GetAllConfigDataGuildBossGroupInfoEx();

	ConfigDataGuildConveneInfo GetConfigDataGuildConveneInfo(int p1);

	Dictionary<int, ConfigDataGuildConveneInfo> GetAllConfigDataGuildConveneInfo();

	IEnumerable GetAllConfigDataGuildConveneInfoEx();

	ConfigDataGuildDefendBattleInfo GetConfigDataGuildDefendBattleInfo(int p1);

	Dictionary<int, ConfigDataGuildDefendBattleInfo> GetAllConfigDataGuildDefendBattleInfo();

	IEnumerable GetAllConfigDataGuildDefendBattleInfoEx();

	ConfigDataGuildDonation GetConfigDataGuildDonation(int p1);

	Dictionary<int, ConfigDataGuildDonation> GetAllConfigDataGuildDonation();

	IEnumerable GetAllConfigDataGuildDonationEx();

	ConfigDataGuildExpeditionBossInfo GetConfigDataGuildExpeditionBossInfo(int p1);

	Dictionary<int, ConfigDataGuildExpeditionBossInfo> GetAllConfigDataGuildExpeditionBossInfo();

	IEnumerable GetAllConfigDataGuildExpeditionBossInfoEx();

	ConfigDataGuildExpeditionExchangeInfo GetConfigDataGuildExpeditionExchangeInfo(int p1);

	Dictionary<int, ConfigDataGuildExpeditionExchangeInfo> GetAllConfigDataGuildExpeditionExchangeInfo();

	IEnumerable GetAllConfigDataGuildExpeditionExchangeInfoEx();

	ConfigDataGuildExpeditionInfo GetConfigDataGuildExpeditionInfo(int p1);

	Dictionary<int, ConfigDataGuildExpeditionInfo> GetAllConfigDataGuildExpeditionInfo();

	IEnumerable GetAllConfigDataGuildExpeditionInfoEx();

	ConfigDataGuildFetterInfo GetConfigDataGuildFetterInfo(int p1);

	Dictionary<int, ConfigDataGuildFetterInfo> GetAllConfigDataGuildFetterInfo();

	IEnumerable GetAllConfigDataGuildFetterInfoEx();

	ConfigDataGuildMessage GetConfigDataGuildMessage(int p1);

	Dictionary<int, ConfigDataGuildMessage> GetAllConfigDataGuildMessage();

	IEnumerable GetAllConfigDataGuildMessageEx();

	ConfigDataGuildMissionGroupInfo GetConfigDataGuildMissionGroupInfo(int p1);

	Dictionary<int, ConfigDataGuildMissionGroupInfo> GetAllConfigDataGuildMissionGroupInfo();

	IEnumerable GetAllConfigDataGuildMissionGroupInfoEx();

	ConfigDataGuildMissionInfo GetConfigDataGuildMissionInfo(int p1);

	Dictionary<int, ConfigDataGuildMissionInfo> GetAllConfigDataGuildMissionInfo();

	IEnumerable GetAllConfigDataGuildMissionInfoEx();

	ConfigDataGuildMissionScheduleInfo GetConfigDataGuildMissionScheduleInfo(int p1);

	Dictionary<int, ConfigDataGuildMissionScheduleInfo> GetAllConfigDataGuildMissionScheduleInfo();

	IEnumerable GetAllConfigDataGuildMissionScheduleInfoEx();

	ConfigDataGuildTalentTree GetConfigDataGuildTalentTree(int p1);

	Dictionary<int, ConfigDataGuildTalentTree> GetAllConfigDataGuildTalentTree();

	IEnumerable GetAllConfigDataGuildTalentTreeEx();

	ConfigDataHalloweenLevel GetConfigDataHalloweenLevel(int p1);

	Dictionary<int, ConfigDataHalloweenLevel> GetAllConfigDataHalloweenLevel();

	IEnumerable GetAllConfigDataHalloweenLevelEx();

	ConfigDataHalloweenLevelGroup GetConfigDataHalloweenLevelGroup(int p1);

	Dictionary<int, ConfigDataHalloweenLevelGroup> GetAllConfigDataHalloweenLevelGroup();

	IEnumerable GetAllConfigDataHalloweenLevelGroupEx();

	ConfigDataHeadFrameGroup GetConfigDataHeadFrameGroup(int p1);

	Dictionary<int, ConfigDataHeadFrameGroup> GetAllConfigDataHeadFrameGroup();

	IEnumerable GetAllConfigDataHeadFrameGroupEx();

	ConfigDataHeadFrameInfo GetConfigDataHeadFrameInfo(int p1);

	Dictionary<int, ConfigDataHeadFrameInfo> GetAllConfigDataHeadFrameInfo();

	IEnumerable GetAllConfigDataHeadFrameInfoEx();

	ConfigDataHeadFrameNameplateSuitInfo GetConfigDataHeadFrameNameplateSuitInfo(int p1);

	Dictionary<int, ConfigDataHeadFrameNameplateSuitInfo> GetAllConfigDataHeadFrameNameplateSuitInfo();

	IEnumerable GetAllConfigDataHeadFrameNameplateSuitInfoEx();

	ConfigDataHeadFramePeakArenaFixInfo GetConfigDataHeadFramePeakArenaFixInfo(int p1);

	Dictionary<int, ConfigDataHeadFramePeakArenaFixInfo> GetAllConfigDataHeadFramePeakArenaFixInfo();

	IEnumerable GetAllConfigDataHeadFramePeakArenaFixInfoEx();

	ConfigDataHomeAutoProductFoodRate GetConfigDataHomeAutoProductFoodRate(int p1);

	Dictionary<int, ConfigDataHomeAutoProductFoodRate> GetAllConfigDataHomeAutoProductFoodRate();

	IEnumerable GetAllConfigDataHomeAutoProductFoodRateEx();

	ConfigDataHomeBuildingDescInfo GetConfigDataHomeBuildingDescInfo(int p1);

	Dictionary<int, ConfigDataHomeBuildingDescInfo> GetAllConfigDataHomeBuildingDescInfo();

	IEnumerable GetAllConfigDataHomeBuildingDescInfoEx();

	ConfigDataHomeBuildingInfo GetConfigDataHomeBuildingInfo(int p1);

	Dictionary<int, ConfigDataHomeBuildingInfo> GetAllConfigDataHomeBuildingInfo();

	IEnumerable GetAllConfigDataHomeBuildingInfoEx();

	ConfigDataHomeBuildingInitItemInfo GetConfigDataHomeBuildingInitItemInfo(int p1);

	Dictionary<int, ConfigDataHomeBuildingInitItemInfo> GetAllConfigDataHomeBuildingInitItemInfo();

	IEnumerable GetAllConfigDataHomeBuildingInitItemInfoEx();

	ConfigDataHomeBuildingLevelInfo GetConfigDataHomeBuildingLevelInfo(int p1);

	Dictionary<int, ConfigDataHomeBuildingLevelInfo> GetAllConfigDataHomeBuildingLevelInfo();

	IEnumerable GetAllConfigDataHomeBuildingLevelInfoEx();

	ConfigDataHomeBuildingPlantLevelInfo GetConfigDataHomeBuildingPlantLevelInfo(int p1);

	Dictionary<int, ConfigDataHomeBuildingPlantLevelInfo> GetAllConfigDataHomeBuildingPlantLevelInfo();

	IEnumerable GetAllConfigDataHomeBuildingPlantLevelInfoEx();

	ConfigDataHomeCharacterDailyMissionInfo GetConfigDataHomeCharacterDailyMissionInfo(int p1);

	Dictionary<int, ConfigDataHomeCharacterDailyMissionInfo> GetAllConfigDataHomeCharacterDailyMissionInfo();

	IEnumerable GetAllConfigDataHomeCharacterDailyMissionInfoEx();

	ConfigDataHomeCharacterGiveGiftInfo GetConfigDataHomeCharacterGiveGiftInfo(int p1);

	Dictionary<int, ConfigDataHomeCharacterGiveGiftInfo> GetAllConfigDataHomeCharacterGiveGiftInfo();

	IEnumerable GetAllConfigDataHomeCharacterGiveGiftInfoEx();

	ConfigDataHomeCharReplaceAni GetConfigDataHomeCharReplaceAni(int p1);

	Dictionary<int, ConfigDataHomeCharReplaceAni> GetAllConfigDataHomeCharReplaceAni();

	IEnumerable GetAllConfigDataHomeCharReplaceAniEx();

	ConfigDataHomeGiftInfo GetConfigDataHomeGiftInfo(int p1);

	Dictionary<int, ConfigDataHomeGiftInfo> GetAllConfigDataHomeGiftInfo();

	IEnumerable GetAllConfigDataHomeGiftInfoEx();

	ConfigDataHomeSceneCustsomizeObjectInfo GetConfigDataHomeSceneCustsomizeObjectInfo(int p1);

	Dictionary<int, ConfigDataHomeSceneCustsomizeObjectInfo> GetAllConfigDataHomeSceneCustsomizeObjectInfo();

	IEnumerable GetAllConfigDataHomeSceneCustsomizeObjectInfoEx();

	ConfigDataHomeSceneCustsomizePosInfo GetConfigDataHomeSceneCustsomizePosInfo(int p1);

	Dictionary<int, ConfigDataHomeSceneCustsomizePosInfo> GetAllConfigDataHomeSceneCustsomizePosInfo();

	IEnumerable GetAllConfigDataHomeSceneCustsomizePosInfoEx();

	ConfigDataHomeSeedEventInfo GetConfigDataHomeSeedEventInfo(int p1);

	Dictionary<int, ConfigDataHomeSeedEventInfo> GetAllConfigDataHomeSeedEventInfo();

	IEnumerable GetAllConfigDataHomeSeedEventInfoEx();

	ConfigDataHomeSeedInfo GetConfigDataHomeSeedInfo(int p1);

	Dictionary<int, ConfigDataHomeSeedInfo> GetAllConfigDataHomeSeedInfo();

	IEnumerable GetAllConfigDataHomeSeedInfoEx();

	ConfigDataHomeTravelAchievementInfo GetConfigDataHomeTravelAchievementInfo(int p1);

	Dictionary<int, ConfigDataHomeTravelAchievementInfo> GetAllConfigDataHomeTravelAchievementInfo();

	IEnumerable GetAllConfigDataHomeTravelAchievementInfoEx();

	ConfigDataHomeTravelCharacterLevelInfo GetConfigDataHomeTravelCharacterLevelInfo(int p1);

	Dictionary<int, ConfigDataHomeTravelCharacterLevelInfo> GetAllConfigDataHomeTravelCharacterLevelInfo();

	IEnumerable GetAllConfigDataHomeTravelCharacterLevelInfoEx();

	ConfigDataHomeTravelCharacterTagTextInfo GetConfigDataHomeTravelCharacterTagTextInfo(int p1);

	Dictionary<int, ConfigDataHomeTravelCharacterTagTextInfo> GetAllConfigDataHomeTravelCharacterTagTextInfo();

	IEnumerable GetAllConfigDataHomeTravelCharacterTagTextInfoEx();

	ConfigDataHomeTravelCityDailyEventInfo GetConfigDataHomeTravelCityDailyEventInfo(int p1);

	Dictionary<int, ConfigDataHomeTravelCityDailyEventInfo> GetAllConfigDataHomeTravelCityDailyEventInfo();

	IEnumerable GetAllConfigDataHomeTravelCityDailyEventInfoEx();

	ConfigDataHomeTravelCityInfo GetConfigDataHomeTravelCityInfo(int p1);

	Dictionary<int, ConfigDataHomeTravelCityInfo> GetAllConfigDataHomeTravelCityInfo();

	IEnumerable GetAllConfigDataHomeTravelCityInfoEx();

	ConfigDataHomeTravelCityLevelInfo GetConfigDataHomeTravelCityLevelInfo(int p1);

	Dictionary<int, ConfigDataHomeTravelCityLevelInfo> GetAllConfigDataHomeTravelCityLevelInfo();

	IEnumerable GetAllConfigDataHomeTravelCityLevelInfoEx();

	ConfigDataHomeTravelEventInfo GetConfigDataHomeTravelEventInfo(int p1);

	Dictionary<int, ConfigDataHomeTravelEventInfo> GetAllConfigDataHomeTravelEventInfo();

	IEnumerable GetAllConfigDataHomeTravelEventInfoEx();

	ConfigDataHomeTravelEventPoolChooseInfo GetConfigDataHomeTravelEventPoolChooseInfo(int p1);

	Dictionary<int, ConfigDataHomeTravelEventPoolChooseInfo> GetAllConfigDataHomeTravelEventPoolChooseInfo();

	IEnumerable GetAllConfigDataHomeTravelEventPoolChooseInfoEx();

	ConfigDataHomeTravelEventPoolWeightFixInfo GetConfigDataHomeTravelEventPoolWeightFixInfo(int p1);

	Dictionary<int, ConfigDataHomeTravelEventPoolWeightFixInfo> GetAllConfigDataHomeTravelEventPoolWeightFixInfo();

	IEnumerable GetAllConfigDataHomeTravelEventPoolWeightFixInfoEx();

	ConfigDataHomeTravelEventTextIcon GetConfigDataHomeTravelEventTextIcon(int p1);

	Dictionary<int, ConfigDataHomeTravelEventTextIcon> GetAllConfigDataHomeTravelEventTextIcon();

	IEnumerable GetAllConfigDataHomeTravelEventTextIconEx();

	ConfigDataHomeTravelFirstCustomInfo GetConfigDataHomeTravelFirstCustomInfo(int p1);

	Dictionary<int, ConfigDataHomeTravelFirstCustomInfo> GetAllConfigDataHomeTravelFirstCustomInfo();

	IEnumerable GetAllConfigDataHomeTravelFirstCustomInfoEx();

	ConfigDataHomeTravelFoodCountInfo GetConfigDataHomeTravelFoodCountInfo(int p1);

	Dictionary<int, ConfigDataHomeTravelFoodCountInfo> GetAllConfigDataHomeTravelFoodCountInfo();

	IEnumerable GetAllConfigDataHomeTravelFoodCountInfoEx();

	ConfigDataHomeTravelFoodFixInfo GetConfigDataHomeTravelFoodFixInfo(int p1);

	Dictionary<int, ConfigDataHomeTravelFoodFixInfo> GetAllConfigDataHomeTravelFoodFixInfo();

	IEnumerable GetAllConfigDataHomeTravelFoodFixInfoEx();

	ConfigDataHomeTravelNoteInfo GetConfigDataHomeTravelNoteInfo(int p1);

	Dictionary<int, ConfigDataHomeTravelNoteInfo> GetAllConfigDataHomeTravelNoteInfo();

	IEnumerable GetAllConfigDataHomeTravelNoteInfoEx();

	ConfigDataHomeWareHouseMaxCountFixInfo GetConfigDataHomeWareHouseMaxCountFixInfo(int p1);

	Dictionary<int, ConfigDataHomeWareHouseMaxCountFixInfo> GetAllConfigDataHomeWareHouseMaxCountFixInfo();

	IEnumerable GetAllConfigDataHomeWareHouseMaxCountFixInfoEx();

	ConfigDataHotSpringGameInfo GetConfigDataHotSpringGameInfo(int p1);

	Dictionary<int, ConfigDataHotSpringGameInfo> GetAllConfigDataHotSpringGameInfo();

	IEnumerable GetAllConfigDataHotSpringGameInfoEx();

	ConfigDataHotSpringLevelInfo GetConfigDataHotSpringLevelInfo(int p1);

	Dictionary<int, ConfigDataHotSpringLevelInfo> GetAllConfigDataHotSpringLevelInfo();

	IEnumerable GetAllConfigDataHotSpringLevelInfoEx();

	ConfigDataHotSpringLevelMapInfo GetConfigDataHotSpringLevelMapInfo(int p1);

	Dictionary<int, ConfigDataHotSpringLevelMapInfo> GetAllConfigDataHotSpringLevelMapInfo();

	IEnumerable GetAllConfigDataHotSpringLevelMapInfoEx();

	ConfigDataHotSpringRoleInfo GetConfigDataHotSpringRoleInfo(int p1);

	Dictionary<int, ConfigDataHotSpringRoleInfo> GetAllConfigDataHotSpringRoleInfo();

	IEnumerable GetAllConfigDataHotSpringRoleInfoEx();

	ConfigDataHuanShouSkillInfo GetConfigDataHuanShouSkillInfo(int p1);

	Dictionary<int, ConfigDataHuanShouSkillInfo> GetAllConfigDataHuanShouSkillInfo();

	IEnumerable GetAllConfigDataHuanShouSkillInfoEx();

	ConfigDataIngredientInfo GetConfigDataIngredientInfo(int p1);

	Dictionary<int, ConfigDataIngredientInfo> GetAllConfigDataIngredientInfo();

	IEnumerable GetAllConfigDataIngredientInfoEx();

	ConfigDataInheritPropertyGroupInfo GetConfigDataInheritPropertyGroupInfo(int p1);

	Dictionary<int, ConfigDataInheritPropertyGroupInfo> GetAllConfigDataInheritPropertyGroupInfo();

	IEnumerable GetAllConfigDataInheritPropertyGroupInfoEx();

	ConfigDataInitInfo GetConfigDataInitInfo(int p1);

	Dictionary<int, ConfigDataInitInfo> GetAllConfigDataInitInfo();

	IEnumerable GetAllConfigDataInitInfoEx();

	ConfigDataInnerForceArcaneSkillInfo GetConfigDataInnerForceArcaneSkillInfo(int p1);

	Dictionary<int, ConfigDataInnerForceArcaneSkillInfo> GetAllConfigDataInnerForceArcaneSkillInfo();

	IEnumerable GetAllConfigDataInnerForceArcaneSkillInfoEx();

	ConfigDataInnerForceCharacterInfo GetConfigDataInnerForceCharacterInfo(int p1);

	Dictionary<int, ConfigDataInnerForceCharacterInfo> GetAllConfigDataInnerForceCharacterInfo();

	IEnumerable GetAllConfigDataInnerForceCharacterInfoEx();

	ConfigDataInnerForcePropertiesPointInfo GetConfigDataInnerForcePropertiesPointInfo(int p1);

	Dictionary<int, ConfigDataInnerForcePropertiesPointInfo> GetAllConfigDataInnerForcePropertiesPointInfo();

	IEnumerable GetAllConfigDataInnerForcePropertiesPointInfoEx();

	ConfigDataInnerForceRefinedCountInfo GetConfigDataInnerForceRefinedCountInfo(int p1);

	Dictionary<int, ConfigDataInnerForceRefinedCountInfo> GetAllConfigDataInnerForceRefinedCountInfo();

	IEnumerable GetAllConfigDataInnerForceRefinedCountInfoEx();

	ConfigDataInnerForceRefinedProperties GetConfigDataInnerForceRefinedProperties(int p1);

	Dictionary<int, ConfigDataInnerForceRefinedProperties> GetAllConfigDataInnerForceRefinedProperties();

	IEnumerable GetAllConfigDataInnerForceRefinedPropertiesEx();

	ConfigDataInnerForceRefinedSlotInfo GetConfigDataInnerForceRefinedSlotInfo(int p1);

	Dictionary<int, ConfigDataInnerForceRefinedSlotInfo> GetAllConfigDataInnerForceRefinedSlotInfo();

	IEnumerable GetAllConfigDataInnerForceRefinedSlotInfoEx();

	ConfigDataInnerForceRefinedTemplateInfo GetConfigDataInnerForceRefinedTemplateInfo(int p1);

	Dictionary<int, ConfigDataInnerForceRefinedTemplateInfo> GetAllConfigDataInnerForceRefinedTemplateInfo();

	IEnumerable GetAllConfigDataInnerForceRefinedTemplateInfoEx();

	ConfigDataInnerForceRefinedTemplateStageInfo GetConfigDataInnerForceRefinedTemplateStageInfo(int p1);

	Dictionary<int, ConfigDataInnerForceRefinedTemplateStageInfo> GetAllConfigDataInnerForceRefinedTemplateStageInfo();

	IEnumerable GetAllConfigDataInnerForceRefinedTemplateStageInfoEx();

	ConfigDataInnerPowerInfo GetConfigDataInnerPowerInfo(int p1);

	Dictionary<int, ConfigDataInnerPowerInfo> GetAllConfigDataInnerPowerInfo();

	IEnumerable GetAllConfigDataInnerPowerInfoEx();

	ConfigDataInnerPowerLearnNeedItemInfo GetConfigDataInnerPowerLearnNeedItemInfo(int p1);

	Dictionary<int, ConfigDataInnerPowerLearnNeedItemInfo> GetAllConfigDataInnerPowerLearnNeedItemInfo();

	IEnumerable GetAllConfigDataInnerPowerLearnNeedItemInfoEx();

	ConfigDataIntegrationActivityFuncRed GetConfigDataIntegrationActivityFuncRed(int p1);

	Dictionary<int, ConfigDataIntegrationActivityFuncRed> GetAllConfigDataIntegrationActivityFuncRed();

	IEnumerable GetAllConfigDataIntegrationActivityFuncRedEx();

	ConfigDataIntegrationActivityJump GetConfigDataIntegrationActivityJump(int p1);

	Dictionary<int, ConfigDataIntegrationActivityJump> GetAllConfigDataIntegrationActivityJump();

	IEnumerable GetAllConfigDataIntegrationActivityJumpEx();

	ConfigDataInteractAction GetConfigDataInteractAction(int p1);

	Dictionary<int, ConfigDataInteractAction> GetAllConfigDataInteractAction();

	IEnumerable GetAllConfigDataInteractActionEx();

	ConfigDataIosDeviceSystemInfo GetConfigDataIosDeviceSystemInfo(int p1);

	Dictionary<int, ConfigDataIosDeviceSystemInfo> GetAllConfigDataIosDeviceSystemInfo();

	IEnumerable GetAllConfigDataIosDeviceSystemInfoEx();

	ConfigDataItemDecomposeInfo GetConfigDataItemDecomposeInfo(int p1);

	Dictionary<int, ConfigDataItemDecomposeInfo> GetAllConfigDataItemDecomposeInfo();

	IEnumerable GetAllConfigDataItemDecomposeInfoEx();

	ConfigDataItemInfo GetConfigDataItemInfo(int p1);

	Dictionary<int, ConfigDataItemInfo> GetAllConfigDataItemInfo();

	IEnumerable GetAllConfigDataItemInfoEx();

	ConfigDataItemTimeLimitInfo GetConfigDataItemTimeLimitInfo(int p1);

	Dictionary<int, ConfigDataItemTimeLimitInfo> GetAllConfigDataItemTimeLimitInfo();

	IEnumerable GetAllConfigDataItemTimeLimitInfoEx();

	ConfigDataItemType2BagType GetConfigDataItemType2BagType(int p1);

	Dictionary<int, ConfigDataItemType2BagType> GetAllConfigDataItemType2BagType();

	IEnumerable GetAllConfigDataItemType2BagTypeEx();

	ConfigDataJewelrySuitInfo GetConfigDataJewelrySuitInfo(int p1);

	Dictionary<int, ConfigDataJewelrySuitInfo> GetAllConfigDataJewelrySuitInfo();

	IEnumerable GetAllConfigDataJewelrySuitInfoEx();

	ConfigDataJinDanZengLiInfo GetConfigDataJinDanZengLiInfo(int p1);

	Dictionary<int, ConfigDataJinDanZengLiInfo> GetAllConfigDataJinDanZengLiInfo();

	IEnumerable GetAllConfigDataJinDanZengLiInfoEx();

	ConfigDataJiuruCompanionAffixInfo GetConfigDataJiuruCompanionAffixInfo(int p1);

	Dictionary<int, ConfigDataJiuruCompanionAffixInfo> GetAllConfigDataJiuruCompanionAffixInfo();

	IEnumerable GetAllConfigDataJiuruCompanionAffixInfoEx();

	ConfigDataJiuruCompanionDifficultyInfo GetConfigDataJiuruCompanionDifficultyInfo(int p1);

	Dictionary<int, ConfigDataJiuruCompanionDifficultyInfo> GetAllConfigDataJiuruCompanionDifficultyInfo();

	IEnumerable GetAllConfigDataJiuruCompanionDifficultyInfoEx();

	ConfigDataJiuruCompanionEnterInfo GetConfigDataJiuruCompanionEnterInfo(int p1);

	Dictionary<int, ConfigDataJiuruCompanionEnterInfo> GetAllConfigDataJiuruCompanionEnterInfo();

	IEnumerable GetAllConfigDataJiuruCompanionEnterInfoEx();

	ConfigDataJiuruCompanionGradeInfo GetConfigDataJiuruCompanionGradeInfo(int p1);

	Dictionary<int, ConfigDataJiuruCompanionGradeInfo> GetAllConfigDataJiuruCompanionGradeInfo();

	IEnumerable GetAllConfigDataJiuruCompanionGradeInfoEx();

	ConfigDataJiuruCompanionLevelInfo GetConfigDataJiuruCompanionLevelInfo(int p1);

	Dictionary<int, ConfigDataJiuruCompanionLevelInfo> GetAllConfigDataJiuruCompanionLevelInfo();

	IEnumerable GetAllConfigDataJiuruCompanionLevelInfoEx();

	ConfigDataJiuRuProAffixGroupInfo GetConfigDataJiuRuProAffixGroupInfo(int p1);

	Dictionary<int, ConfigDataJiuRuProAffixGroupInfo> GetAllConfigDataJiuRuProAffixGroupInfo();

	IEnumerable GetAllConfigDataJiuRuProAffixGroupInfoEx();

	ConfigDataJiuRuProAffixInfo GetConfigDataJiuRuProAffixInfo(int p1);

	Dictionary<int, ConfigDataJiuRuProAffixInfo> GetAllConfigDataJiuRuProAffixInfo();

	IEnumerable GetAllConfigDataJiuRuProAffixInfoEx();

	ConfigDataJiuRuProBattleSceneGroupInfo GetConfigDataJiuRuProBattleSceneGroupInfo(int p1);

	Dictionary<int, ConfigDataJiuRuProBattleSceneGroupInfo> GetAllConfigDataJiuRuProBattleSceneGroupInfo();

	IEnumerable GetAllConfigDataJiuRuProBattleSceneGroupInfoEx();

	ConfigDataJiuRuProBattleSceneInfo GetConfigDataJiuRuProBattleSceneInfo(int p1);

	Dictionary<int, ConfigDataJiuRuProBattleSceneInfo> GetAllConfigDataJiuRuProBattleSceneInfo();

	IEnumerable GetAllConfigDataJiuRuProBattleSceneInfoEx();

	ConfigDataJiuRuProCharacterGroupInfo GetConfigDataJiuRuProCharacterGroupInfo(int p1);

	Dictionary<int, ConfigDataJiuRuProCharacterGroupInfo> GetAllConfigDataJiuRuProCharacterGroupInfo();

	IEnumerable GetAllConfigDataJiuRuProCharacterGroupInfoEx();

	ConfigDataJiuRuProEntryInfo GetConfigDataJiuRuProEntryInfo(int p1);

	Dictionary<int, ConfigDataJiuRuProEntryInfo> GetAllConfigDataJiuRuProEntryInfo();

	IEnumerable GetAllConfigDataJiuRuProEntryInfoEx();

	ConfigDataJiuRuProFacilitieGroupInfo GetConfigDataJiuRuProFacilitieGroupInfo(int p1);

	Dictionary<int, ConfigDataJiuRuProFacilitieGroupInfo> GetAllConfigDataJiuRuProFacilitieGroupInfo();

	IEnumerable GetAllConfigDataJiuRuProFacilitieGroupInfoEx();

	ConfigDataJiuRuProLevelInfo GetConfigDataJiuRuProLevelInfo(int p1);

	Dictionary<int, ConfigDataJiuRuProLevelInfo> GetAllConfigDataJiuRuProLevelInfo();

	IEnumerable GetAllConfigDataJiuRuProLevelInfoEx();

	ConfigDataJiuRuProRankRewardInfo GetConfigDataJiuRuProRankRewardInfo(int p1);

	Dictionary<int, ConfigDataJiuRuProRankRewardInfo> GetAllConfigDataJiuRuProRankRewardInfo();

	IEnumerable GetAllConfigDataJiuRuProRankRewardInfoEx();

	ConfigDataJiuRuProRefreshRuleInfo GetConfigDataJiuRuProRefreshRuleInfo(int p1);

	Dictionary<int, ConfigDataJiuRuProRefreshRuleInfo> GetAllConfigDataJiuRuProRefreshRuleInfo();

	IEnumerable GetAllConfigDataJiuRuProRefreshRuleInfoEx();

	ConfigDataJiuruSubLevelInfo GetConfigDataJiuruSubLevelInfo(int p1);

	Dictionary<int, ConfigDataJiuruSubLevelInfo> GetAllConfigDataJiuruSubLevelInfo();

	IEnumerable GetAllConfigDataJiuruSubLevelInfoEx();

	ConfigDataJiuruTowerInfo GetConfigDataJiuruTowerInfo(int p1);

	Dictionary<int, ConfigDataJiuruTowerInfo> GetAllConfigDataJiuruTowerInfo();

	IEnumerable GetAllConfigDataJiuruTowerInfoEx();

	ConfigDataJiuruTowerLevelInfo GetConfigDataJiuruTowerLevelInfo(int p1);

	Dictionary<int, ConfigDataJiuruTowerLevelInfo> GetAllConfigDataJiuruTowerLevelInfo();

	IEnumerable GetAllConfigDataJiuruTowerLevelInfoEx();

	ConfigDataLiBaiCharGroup GetConfigDataLiBaiCharGroup(int p1);

	Dictionary<int, ConfigDataLiBaiCharGroup> GetAllConfigDataLiBaiCharGroup();

	IEnumerable GetAllConfigDataLiBaiCharGroupEx();

	ConfigDataLiBaiCharRes GetConfigDataLiBaiCharRes(int p1);

	Dictionary<int, ConfigDataLiBaiCharRes> GetAllConfigDataLiBaiCharRes();

	IEnumerable GetAllConfigDataLiBaiCharResEx();

	ConfigDataLiBaiSceneDramaInfo GetConfigDataLiBaiSceneDramaInfo(int p1);

	Dictionary<int, ConfigDataLiBaiSceneDramaInfo> GetAllConfigDataLiBaiSceneDramaInfo();

	IEnumerable GetAllConfigDataLiBaiSceneDramaInfoEx();

	ConfigDataListStarIgnoreWhiteListInfo GetConfigDataListStarIgnoreWhiteListInfo(int p1);

	Dictionary<int, ConfigDataListStarIgnoreWhiteListInfo> GetAllConfigDataListStarIgnoreWhiteListInfo();

	IEnumerable GetAllConfigDataListStarIgnoreWhiteListInfoEx();

	ConfigDataLostExpRetrievalInfo GetConfigDataLostExpRetrievalInfo(int p1);

	Dictionary<int, ConfigDataLostExpRetrievalInfo> GetAllConfigDataLostExpRetrievalInfo();

	IEnumerable GetAllConfigDataLostExpRetrievalInfoEx();

	ConfigDataLostRewardRetrievalInfo GetConfigDataLostRewardRetrievalInfo(int p1);

	Dictionary<int, ConfigDataLostRewardRetrievalInfo> GetAllConfigDataLostRewardRetrievalInfo();

	IEnumerable GetAllConfigDataLostRewardRetrievalInfoEx();

	ConfigDataMailInfo GetConfigDataMailInfo(int p1);

	Dictionary<int, ConfigDataMailInfo> GetAllConfigDataMailInfo();

	IEnumerable GetAllConfigDataMailInfoEx();

	ConfigDataMailTriggerInfo GetConfigDataMailTriggerInfo(int p1);

	Dictionary<int, ConfigDataMailTriggerInfo> GetAllConfigDataMailTriggerInfo();

	IEnumerable GetAllConfigDataMailTriggerInfoEx();

	ConfigDataMajorBattleFieldAnecdoteInfo GetConfigDataMajorBattleFieldAnecdoteInfo(int p1);

	Dictionary<int, ConfigDataMajorBattleFieldAnecdoteInfo> GetAllConfigDataMajorBattleFieldAnecdoteInfo();

	IEnumerable GetAllConfigDataMajorBattleFieldAnecdoteInfoEx();

	ConfigDataMajorBattleFieldCommanderEffectGroupInfo GetConfigDataMajorBattleFieldCommanderEffectGroupInfo(int p1);

	Dictionary<int, ConfigDataMajorBattleFieldCommanderEffectGroupInfo> GetAllConfigDataMajorBattleFieldCommanderEffectGroupInfo();

	IEnumerable GetAllConfigDataMajorBattleFieldCommanderEffectGroupInfoEx();

	ConfigDataMajorBattleFieldCommanderEffectInfo GetConfigDataMajorBattleFieldCommanderEffectInfo(int p1);

	Dictionary<int, ConfigDataMajorBattleFieldCommanderEffectInfo> GetAllConfigDataMajorBattleFieldCommanderEffectInfo();

	IEnumerable GetAllConfigDataMajorBattleFieldCommanderEffectInfoEx();

	ConfigDataMajorBattleFieldEnemyUnitInfo GetConfigDataMajorBattleFieldEnemyUnitInfo(int p1);

	Dictionary<int, ConfigDataMajorBattleFieldEnemyUnitInfo> GetAllConfigDataMajorBattleFieldEnemyUnitInfo();

	IEnumerable GetAllConfigDataMajorBattleFieldEnemyUnitInfoEx();

	ConfigDataMajorBattleFieldEntryInfo GetConfigDataMajorBattleFieldEntryInfo(int p1);

	Dictionary<int, ConfigDataMajorBattleFieldEntryInfo> GetAllConfigDataMajorBattleFieldEntryInfo();

	IEnumerable GetAllConfigDataMajorBattleFieldEntryInfoEx();

	ConfigDataMajorBattleFieldEventEffectInfo GetConfigDataMajorBattleFieldEventEffectInfo(int p1);

	Dictionary<int, ConfigDataMajorBattleFieldEventEffectInfo> GetAllConfigDataMajorBattleFieldEventEffectInfo();

	IEnumerable GetAllConfigDataMajorBattleFieldEventEffectInfoEx();

	ConfigDataMajorBattleFieldEventInfo GetConfigDataMajorBattleFieldEventInfo(int p1);

	Dictionary<int, ConfigDataMajorBattleFieldEventInfo> GetAllConfigDataMajorBattleFieldEventInfo();

	IEnumerable GetAllConfigDataMajorBattleFieldEventInfoEx();

	ConfigDataMajorBattleFieldFeaturedCharacterInfo GetConfigDataMajorBattleFieldFeaturedCharacterInfo(int p1);

	Dictionary<int, ConfigDataMajorBattleFieldFeaturedCharacterInfo> GetAllConfigDataMajorBattleFieldFeaturedCharacterInfo();

	IEnumerable GetAllConfigDataMajorBattleFieldFeaturedCharacterInfoEx();

	ConfigDataMajorBattleFieldGridEffectInfo GetConfigDataMajorBattleFieldGridEffectInfo(int p1);

	Dictionary<int, ConfigDataMajorBattleFieldGridEffectInfo> GetAllConfigDataMajorBattleFieldGridEffectInfo();

	IEnumerable GetAllConfigDataMajorBattleFieldGridEffectInfoEx();

	ConfigDataMajorBattleFieldGridIconInfo GetConfigDataMajorBattleFieldGridIconInfo(int p1);

	Dictionary<int, ConfigDataMajorBattleFieldGridIconInfo> GetAllConfigDataMajorBattleFieldGridIconInfo();

	IEnumerable GetAllConfigDataMajorBattleFieldGridIconInfoEx();

	ConfigDataMajorBattleFieldMapGridInfo GetConfigDataMajorBattleFieldMapGridInfo(int p1);

	Dictionary<int, ConfigDataMajorBattleFieldMapGridInfo> GetAllConfigDataMajorBattleFieldMapGridInfo();

	IEnumerable GetAllConfigDataMajorBattleFieldMapGridInfoEx();

	ConfigDataMajorBattleFieldMapInfo GetConfigDataMajorBattleFieldMapInfo(int p1);

	Dictionary<int, ConfigDataMajorBattleFieldMapInfo> GetAllConfigDataMajorBattleFieldMapInfo();

	IEnumerable GetAllConfigDataMajorBattleFieldMapInfoEx();

	ConfigDataMajorBattleFieldPerformanceInfo GetConfigDataMajorBattleFieldPerformanceInfo(int p1);

	Dictionary<int, ConfigDataMajorBattleFieldPerformanceInfo> GetAllConfigDataMajorBattleFieldPerformanceInfo();

	IEnumerable GetAllConfigDataMajorBattleFieldPerformanceInfoEx();

	ConfigDataMajorBattleFieldPresentationInfo GetConfigDataMajorBattleFieldPresentationInfo(int p1);

	Dictionary<int, ConfigDataMajorBattleFieldPresentationInfo> GetAllConfigDataMajorBattleFieldPresentationInfo();

	IEnumerable GetAllConfigDataMajorBattleFieldPresentationInfoEx();

	ConfigDataMajorBattleFieldPresentationTriggerInfo GetConfigDataMajorBattleFieldPresentationTriggerInfo(int p1);

	Dictionary<int, ConfigDataMajorBattleFieldPresentationTriggerInfo> GetAllConfigDataMajorBattleFieldPresentationTriggerInfo();

	IEnumerable GetAllConfigDataMajorBattleFieldPresentationTriggerInfoEx();

	ConfigDataMajorBattleFieldRouteInfo GetConfigDataMajorBattleFieldRouteInfo(int p1);

	Dictionary<int, ConfigDataMajorBattleFieldRouteInfo> GetAllConfigDataMajorBattleFieldRouteInfo();

	IEnumerable GetAllConfigDataMajorBattleFieldRouteInfoEx();

	ConfigDataMajorBattleFieldSceneOverrideInfo GetConfigDataMajorBattleFieldSceneOverrideInfo(int p1);

	Dictionary<int, ConfigDataMajorBattleFieldSceneOverrideInfo> GetAllConfigDataMajorBattleFieldSceneOverrideInfo();

	IEnumerable GetAllConfigDataMajorBattleFieldSceneOverrideInfoEx();

	ConfigDataMajorBattleFieldSupplyBattleEffectInfo GetConfigDataMajorBattleFieldSupplyBattleEffectInfo(int p1);

	Dictionary<int, ConfigDataMajorBattleFieldSupplyBattleEffectInfo> GetAllConfigDataMajorBattleFieldSupplyBattleEffectInfo();

	IEnumerable GetAllConfigDataMajorBattleFieldSupplyBattleEffectInfoEx();

	ConfigDataMazeInfo GetConfigDataMazeInfo(int p1);

	Dictionary<int, ConfigDataMazeInfo> GetAllConfigDataMazeInfo();

	IEnumerable GetAllConfigDataMazeInfoEx();

	ConfigDataMissionCompleteCondExtendParamInfo GetConfigDataMissionCompleteCondExtendParamInfo(int p1);

	Dictionary<int, ConfigDataMissionCompleteCondExtendParamInfo> GetAllConfigDataMissionCompleteCondExtendParamInfo();

	IEnumerable GetAllConfigDataMissionCompleteCondExtendParamInfoEx();

	ConfigDataMissionInfo GetConfigDataMissionInfo(int p1);

	Dictionary<int, ConfigDataMissionInfo> GetAllConfigDataMissionInfo();

	IEnumerable GetAllConfigDataMissionInfoEx();

	ConfigDataMissionLevelRewardInfo GetConfigDataMissionLevelRewardInfo(int p1);

	Dictionary<int, ConfigDataMissionLevelRewardInfo> GetAllConfigDataMissionLevelRewardInfo();

	IEnumerable GetAllConfigDataMissionLevelRewardInfoEx();

	ConfigDataMissionSetInfo GetConfigDataMissionSetInfo(int p1);

	Dictionary<int, ConfigDataMissionSetInfo> GetAllConfigDataMissionSetInfo();

	IEnumerable GetAllConfigDataMissionSetInfoEx();

	ConfigDataMissionWayPointListInfo GetConfigDataMissionWayPointListInfo(int p1);

	Dictionary<int, ConfigDataMissionWayPointListInfo> GetAllConfigDataMissionWayPointListInfo();

	IEnumerable GetAllConfigDataMissionWayPointListInfoEx();

	ConfigDataMonsterManual GetConfigDataMonsterManual(int p1);

	Dictionary<int, ConfigDataMonsterManual> GetAllConfigDataMonsterManual();

	IEnumerable GetAllConfigDataMonsterManualEx();

	ConfigDataMonsterRace GetConfigDataMonsterRace(int p1);

	Dictionary<int, ConfigDataMonsterRace> GetAllConfigDataMonsterRace();

	IEnumerable GetAllConfigDataMonsterRaceEx();

	ConfigDataMonthCardInfo GetConfigDataMonthCardInfo(int p1);

	Dictionary<int, ConfigDataMonthCardInfo> GetAllConfigDataMonthCardInfo();

	IEnumerable GetAllConfigDataMonthCardInfoEx();

	ConfigDataMoraleEffectInfo GetConfigDataMoraleEffectInfo(int p1);

	Dictionary<int, ConfigDataMoraleEffectInfo> GetAllConfigDataMoraleEffectInfo();

	IEnumerable GetAllConfigDataMoraleEffectInfoEx();

	ConfigDataMoraleEffectItemInfo GetConfigDataMoraleEffectItemInfo(int p1);

	Dictionary<int, ConfigDataMoraleEffectItemInfo> GetAllConfigDataMoraleEffectItemInfo();

	IEnumerable GetAllConfigDataMoraleEffectItemInfoEx();

	ConfigDataMountainBattleInfo GetConfigDataMountainBattleInfo(int p1);

	Dictionary<int, ConfigDataMountainBattleInfo> GetAllConfigDataMountainBattleInfo();

	IEnumerable GetAllConfigDataMountainBattleInfoEx();

	ConfigDataMountainBattleNodeInfo GetConfigDataMountainBattleNodeInfo(int p1);

	Dictionary<int, ConfigDataMountainBattleNodeInfo> GetAllConfigDataMountainBattleNodeInfo();

	IEnumerable GetAllConfigDataMountainBattleNodeInfoEx();

	ConfigDataMountainChapterInfo GetConfigDataMountainChapterInfo(int p1);

	Dictionary<int, ConfigDataMountainChapterInfo> GetAllConfigDataMountainChapterInfo();

	IEnumerable GetAllConfigDataMountainChapterInfoEx();

	ConfigDataMountainDialogEventInfo GetConfigDataMountainDialogEventInfo(int p1);

	Dictionary<int, ConfigDataMountainDialogEventInfo> GetAllConfigDataMountainDialogEventInfo();

	IEnumerable GetAllConfigDataMountainDialogEventInfoEx();

	ConfigDataMountainEventTypeInfo GetConfigDataMountainEventTypeInfo(int p1);

	Dictionary<int, ConfigDataMountainEventTypeInfo> GetAllConfigDataMountainEventTypeInfo();

	IEnumerable GetAllConfigDataMountainEventTypeInfoEx();

	ConfigDataMountainInfo GetConfigDataMountainInfo(int p1);

	Dictionary<int, ConfigDataMountainInfo> GetAllConfigDataMountainInfo();

	IEnumerable GetAllConfigDataMountainInfoEx();

	ConfigDataMountainItemInfo GetConfigDataMountainItemInfo(int p1);

	Dictionary<int, ConfigDataMountainItemInfo> GetAllConfigDataMountainItemInfo();

	IEnumerable GetAllConfigDataMountainItemInfoEx();

	ConfigDataMountainLotteryEventInfo GetConfigDataMountainLotteryEventInfo(int p1);

	Dictionary<int, ConfigDataMountainLotteryEventInfo> GetAllConfigDataMountainLotteryEventInfo();

	IEnumerable GetAllConfigDataMountainLotteryEventInfoEx();

	ConfigDataMountainModelInfo GetConfigDataMountainModelInfo(int p1);

	Dictionary<int, ConfigDataMountainModelInfo> GetAllConfigDataMountainModelInfo();

	IEnumerable GetAllConfigDataMountainModelInfoEx();

	ConfigDataMountainPrayEventInfo GetConfigDataMountainPrayEventInfo(int p1);

	Dictionary<int, ConfigDataMountainPrayEventInfo> GetAllConfigDataMountainPrayEventInfo();

	IEnumerable GetAllConfigDataMountainPrayEventInfoEx();

	ConfigDataMountainShopEventInfo GetConfigDataMountainShopEventInfo(int p1);

	Dictionary<int, ConfigDataMountainShopEventInfo> GetAllConfigDataMountainShopEventInfo();

	IEnumerable GetAllConfigDataMountainShopEventInfoEx();

	ConfigDataMoziBattleAchievementGroupInfo GetConfigDataMoziBattleAchievementGroupInfo(int p1);

	Dictionary<int, ConfigDataMoziBattleAchievementGroupInfo> GetAllConfigDataMoziBattleAchievementGroupInfo();

	IEnumerable GetAllConfigDataMoziBattleAchievementGroupInfoEx();

	ConfigDataMoziBattleGroupInfo GetConfigDataMoziBattleGroupInfo(int p1);

	Dictionary<int, ConfigDataMoziBattleGroupInfo> GetAllConfigDataMoziBattleGroupInfo();

	IEnumerable GetAllConfigDataMoziBattleGroupInfoEx();

	ConfigDataMoziBattleSectionInfo GetConfigDataMoziBattleSectionInfo(int p1);

	Dictionary<int, ConfigDataMoziBattleSectionInfo> GetAllConfigDataMoziBattleSectionInfo();

	IEnumerable GetAllConfigDataMoziBattleSectionInfoEx();

	ConfigDataMoziBossInfo GetConfigDataMoziBossInfo(int p1);

	Dictionary<int, ConfigDataMoziBossInfo> GetAllConfigDataMoziBossInfo();

	IEnumerable GetAllConfigDataMoziBossInfoEx();

	ConfigDataMoziBossRecommendCharacterInfo GetConfigDataMoziBossRecommendCharacterInfo(int p1);

	Dictionary<int, ConfigDataMoziBossRecommendCharacterInfo> GetAllConfigDataMoziBossRecommendCharacterInfo();

	IEnumerable GetAllConfigDataMoziBossRecommendCharacterInfoEx();

	ConfigDataMoziBossScore GetConfigDataMoziBossScore(int p1);

	Dictionary<int, ConfigDataMoziBossScore> GetAllConfigDataMoziBossScore();

	IEnumerable GetAllConfigDataMoziBossScoreEx();

	ConfigDataMoziContent GetConfigDataMoziContent(int p1);

	Dictionary<int, ConfigDataMoziContent> GetAllConfigDataMoziContent();

	IEnumerable GetAllConfigDataMoziContentEx();

	ConfigDataMoziContentBossFeatureInfo GetConfigDataMoziContentBossFeatureInfo(int p1);

	Dictionary<int, ConfigDataMoziContentBossFeatureInfo> GetAllConfigDataMoziContentBossFeatureInfo();

	IEnumerable GetAllConfigDataMoziContentBossFeatureInfoEx();

	ConfigDataMoziCoreUnit GetConfigDataMoziCoreUnit(int p1);

	Dictionary<int, ConfigDataMoziCoreUnit> GetAllConfigDataMoziCoreUnit();

	IEnumerable GetAllConfigDataMoziCoreUnitEx();

	ConfigDataMoziSkillUnit GetConfigDataMoziSkillUnit(int p1);

	Dictionary<int, ConfigDataMoziSkillUnit> GetAllConfigDataMoziSkillUnit();

	IEnumerable GetAllConfigDataMoziSkillUnitEx();

	ConfigDataMoziTaskRewardInfo GetConfigDataMoziTaskRewardInfo(int p1);

	Dictionary<int, ConfigDataMoziTaskRewardInfo> GetAllConfigDataMoziTaskRewardInfo();

	IEnumerable GetAllConfigDataMoziTaskRewardInfoEx();

	ConfigDataMultiDropInfo GetConfigDataMultiDropInfo(int p1);

	Dictionary<int, ConfigDataMultiDropInfo> GetAllConfigDataMultiDropInfo();

	IEnumerable GetAllConfigDataMultiDropInfoEx();

	ConfigDataMusicalEvaluateJudge GetConfigDataMusicalEvaluateJudge(int p1);

	Dictionary<int, ConfigDataMusicalEvaluateJudge> GetAllConfigDataMusicalEvaluateJudge();

	IEnumerable GetAllConfigDataMusicalEvaluateJudgeEx();

	ConfigDataMusicalNoteInfo GetConfigDataMusicalNoteInfo(int p1);

	Dictionary<int, ConfigDataMusicalNoteInfo> GetAllConfigDataMusicalNoteInfo();

	IEnumerable GetAllConfigDataMusicalNoteInfoEx();

	ConfigDataMusicalNoteScoreInfo GetConfigDataMusicalNoteScoreInfo(int p1);

	Dictionary<int, ConfigDataMusicalNoteScoreInfo> GetAllConfigDataMusicalNoteScoreInfo();

	IEnumerable GetAllConfigDataMusicalNoteScoreInfoEx();

	ConfigDataMusicalNoteSoundEffectVO GetConfigDataMusicalNoteSoundEffectVO(int p1);

	Dictionary<int, ConfigDataMusicalNoteSoundEffectVO> GetAllConfigDataMusicalNoteSoundEffectVO();

	IEnumerable GetAllConfigDataMusicalNoteSoundEffectVOEx();

	ConfigDataMusicalSongInfo GetConfigDataMusicalSongInfo(int p1);

	Dictionary<int, ConfigDataMusicalSongInfo> GetAllConfigDataMusicalSongInfo();

	IEnumerable GetAllConfigDataMusicalSongInfoEx();

	ConfigDataNameplateInfo GetConfigDataNameplateInfo(int p1);

	Dictionary<int, ConfigDataNameplateInfo> GetAllConfigDataNameplateInfo();

	IEnumerable GetAllConfigDataNameplateInfoEx();

	ConfigDataNotificationTemplate GetConfigDataNotificationTemplate(int p1);

	Dictionary<int, ConfigDataNotificationTemplate> GetAllConfigDataNotificationTemplate();

	IEnumerable GetAllConfigDataNotificationTemplateEx();

	ConfigDataNoviceLevelMissionInfo GetConfigDataNoviceLevelMissionInfo(int p1);

	Dictionary<int, ConfigDataNoviceLevelMissionInfo> GetAllConfigDataNoviceLevelMissionInfo();

	IEnumerable GetAllConfigDataNoviceLevelMissionInfoEx();

	ConfigDataNoviceLevelMissionRewardInfo GetConfigDataNoviceLevelMissionRewardInfo(int p1);

	Dictionary<int, ConfigDataNoviceLevelMissionRewardInfo> GetAllConfigDataNoviceLevelMissionRewardInfo();

	IEnumerable GetAllConfigDataNoviceLevelMissionRewardInfoEx();

	ConfigDataNoviceMissionInfo GetConfigDataNoviceMissionInfo(int p1);

	Dictionary<int, ConfigDataNoviceMissionInfo> GetAllConfigDataNoviceMissionInfo();

	IEnumerable GetAllConfigDataNoviceMissionInfoEx();

	ConfigDataNoviceMissionRewardInfo GetConfigDataNoviceMissionRewardInfo(int p1);

	Dictionary<int, ConfigDataNoviceMissionRewardInfo> GetAllConfigDataNoviceMissionRewardInfo();

	IEnumerable GetAllConfigDataNoviceMissionRewardInfoEx();

	ConfigDataNPCCharacterGodDemonLinkSlotInfo GetConfigDataNPCCharacterGodDemonLinkSlotInfo(int p1);

	Dictionary<int, ConfigDataNPCCharacterGodDemonLinkSlotInfo> GetAllConfigDataNPCCharacterGodDemonLinkSlotInfo();

	IEnumerable GetAllConfigDataNPCCharacterGodDemonLinkSlotInfoEx();

	ConfigDataNumberInfo GetConfigDataNumberInfo(int p1);

	Dictionary<int, ConfigDataNumberInfo> GetAllConfigDataNumberInfo();

	IEnumerable GetAllConfigDataNumberInfoEx();

	ConfigDataOldRegionCopyInfo GetConfigDataOldRegionCopyInfo(int p1);

	Dictionary<int, ConfigDataOldRegionCopyInfo> GetAllConfigDataOldRegionCopyInfo();

	IEnumerable GetAllConfigDataOldRegionCopyInfoEx();

	ConfigDataOldRegionInfo GetConfigDataOldRegionInfo(int p1);

	Dictionary<int, ConfigDataOldRegionInfo> GetAllConfigDataOldRegionInfo();

	IEnumerable GetAllConfigDataOldRegionInfoEx();

	ConfigDataOldRegionLevelInfo GetConfigDataOldRegionLevelInfo(int p1);

	Dictionary<int, ConfigDataOldRegionLevelInfo> GetAllConfigDataOldRegionLevelInfo();

	IEnumerable GetAllConfigDataOldRegionLevelInfoEx();

	ConfigDataOldWorldClassicWeeklyRewardInfo GetConfigDataOldWorldClassicWeeklyRewardInfo(int p1);

	Dictionary<int, ConfigDataOldWorldClassicWeeklyRewardInfo> GetAllConfigDataOldWorldClassicWeeklyRewardInfo();

	IEnumerable GetAllConfigDataOldWorldClassicWeeklyRewardInfoEx();

	ConfigDataOperationalActivityButtonInfo GetConfigDataOperationalActivityButtonInfo(int p1);

	Dictionary<int, ConfigDataOperationalActivityButtonInfo> GetAllConfigDataOperationalActivityButtonInfo();

	IEnumerable GetAllConfigDataOperationalActivityButtonInfoEx();

	ConfigDataOperationalActivityExtension GetConfigDataOperationalActivityExtension(int p1);

	Dictionary<int, ConfigDataOperationalActivityExtension> GetAllConfigDataOperationalActivityExtension();

	IEnumerable GetAllConfigDataOperationalActivityExtensionEx();

	ConfigDataOperationalActivityInfo GetConfigDataOperationalActivityInfo(int p1);

	Dictionary<int, ConfigDataOperationalActivityInfo> GetAllConfigDataOperationalActivityInfo();

	IEnumerable GetAllConfigDataOperationalActivityInfoEx();

	ConfigDataOperationalPanelParam GetConfigDataOperationalPanelParam(int p1);

	Dictionary<int, ConfigDataOperationalPanelParam> GetAllConfigDataOperationalPanelParam();

	IEnumerable GetAllConfigDataOperationalPanelParamEx();

	ConfigDataOptionalSkinTreasuresTag GetConfigDataOptionalSkinTreasuresTag(int p1);

	Dictionary<int, ConfigDataOptionalSkinTreasuresTag> GetAllConfigDataOptionalSkinTreasuresTag();

	IEnumerable GetAllConfigDataOptionalSkinTreasuresTagEx();

	ConfigDataPassiveSkillInfo GetConfigDataPassiveSkillInfo(int p1);

	Dictionary<int, ConfigDataPassiveSkillInfo> GetAllConfigDataPassiveSkillInfo();

	IEnumerable GetAllConfigDataPassiveSkillInfoEx();

	ConfigDataPeakArenaAchieveInfo GetConfigDataPeakArenaAchieveInfo(int p1);

	Dictionary<int, ConfigDataPeakArenaAchieveInfo> GetAllConfigDataPeakArenaAchieveInfo();

	IEnumerable GetAllConfigDataPeakArenaAchieveInfoEx();

	ConfigDataPeakArenaAchieveTagInfo GetConfigDataPeakArenaAchieveTagInfo(int p1);

	Dictionary<int, ConfigDataPeakArenaAchieveTagInfo> GetAllConfigDataPeakArenaAchieveTagInfo();

	IEnumerable GetAllConfigDataPeakArenaAchieveTagInfoEx();

	ConfigDataPeakArenaBanpickSequence GetConfigDataPeakArenaBanpickSequence(int p1);

	Dictionary<int, ConfigDataPeakArenaBanpickSequence> GetAllConfigDataPeakArenaBanpickSequence();

	IEnumerable GetAllConfigDataPeakArenaBanpickSequenceEx();

	ConfigDataPeakArenaBattleInfo GetConfigDataPeakArenaBattleInfo(int p1);

	Dictionary<int, ConfigDataPeakArenaBattleInfo> GetAllConfigDataPeakArenaBattleInfo();

	IEnumerable GetAllConfigDataPeakArenaBattleInfoEx();

	ConfigDataPeakArenaBattleTypeToBanpickGroupInfo GetConfigDataPeakArenaBattleTypeToBanpickGroupInfo(int p1);

	Dictionary<int, ConfigDataPeakArenaBattleTypeToBanpickGroupInfo> GetAllConfigDataPeakArenaBattleTypeToBanpickGroupInfo();

	IEnumerable GetAllConfigDataPeakArenaBattleTypeToBanpickGroupInfoEx();

	ConfigDataPeakArenaBloodTitleInfo GetConfigDataPeakArenaBloodTitleInfo(int p1);

	Dictionary<int, ConfigDataPeakArenaBloodTitleInfo> GetAllConfigDataPeakArenaBloodTitleInfo();

	IEnumerable GetAllConfigDataPeakArenaBloodTitleInfoEx();

	ConfigDataPeakArenaCharEliteTaskInfo GetConfigDataPeakArenaCharEliteTaskInfo(int p1);

	Dictionary<int, ConfigDataPeakArenaCharEliteTaskInfo> GetAllConfigDataPeakArenaCharEliteTaskInfo();

	IEnumerable GetAllConfigDataPeakArenaCharEliteTaskInfoEx();

	ConfigDataPeakArenaCharStatisticSetupInfo GetConfigDataPeakArenaCharStatisticSetupInfo(int p1);

	Dictionary<int, ConfigDataPeakArenaCharStatisticSetupInfo> GetAllConfigDataPeakArenaCharStatisticSetupInfo();

	IEnumerable GetAllConfigDataPeakArenaCharStatisticSetupInfoEx();

	ConfigDataPeakArenaDanInfo GetConfigDataPeakArenaDanInfo(int p1);

	Dictionary<int, ConfigDataPeakArenaDanInfo> GetAllConfigDataPeakArenaDanInfo();

	IEnumerable GetAllConfigDataPeakArenaDanInfoEx();

	ConfigDataPeakArenaDanRewardSettleTimeInfo GetConfigDataPeakArenaDanRewardSettleTimeInfo(int p1);

	Dictionary<int, ConfigDataPeakArenaDanRewardSettleTimeInfo> GetAllConfigDataPeakArenaDanRewardSettleTimeInfo();

	IEnumerable GetAllConfigDataPeakArenaDanRewardSettleTimeInfoEx();

	ConfigDataPeakArenaExtraScoreActivityInfo GetConfigDataPeakArenaExtraScoreActivityInfo(int p1);

	Dictionary<int, ConfigDataPeakArenaExtraScoreActivityInfo> GetAllConfigDataPeakArenaExtraScoreActivityInfo();

	IEnumerable GetAllConfigDataPeakArenaExtraScoreActivityInfoEx();

	ConfigDataPeakArenaFirstWeekWinRewardInfo GetConfigDataPeakArenaFirstWeekWinRewardInfo(int p1);

	Dictionary<int, ConfigDataPeakArenaFirstWeekWinRewardInfo> GetAllConfigDataPeakArenaFirstWeekWinRewardInfo();

	IEnumerable GetAllConfigDataPeakArenaFirstWeekWinRewardInfoEx();

	ConfigDataPeakArenaNewPublicHeroPoolInfo GetConfigDataPeakArenaNewPublicHeroPoolInfo(int p1);

	Dictionary<int, ConfigDataPeakArenaNewPublicHeroPoolInfo> GetAllConfigDataPeakArenaNewPublicHeroPoolInfo();

	IEnumerable GetAllConfigDataPeakArenaNewPublicHeroPoolInfoEx();

	ConfigDataPeakArenaOldWorldSeasonInfo GetConfigDataPeakArenaOldWorldSeasonInfo(int p1);

	Dictionary<int, ConfigDataPeakArenaOldWorldSeasonInfo> GetAllConfigDataPeakArenaOldWorldSeasonInfo();

	IEnumerable GetAllConfigDataPeakArenaOldWorldSeasonInfoEx();

	ConfigDataPeakArenaPlayOffMatchNotifyInfo GetConfigDataPeakArenaPlayOffMatchNotifyInfo(int p1);

	Dictionary<int, ConfigDataPeakArenaPlayOffMatchNotifyInfo> GetAllConfigDataPeakArenaPlayOffMatchNotifyInfo();

	IEnumerable GetAllConfigDataPeakArenaPlayOffMatchNotifyInfoEx();

	ConfigDataPeakArenaPlayOffRankingRewardInfo GetConfigDataPeakArenaPlayOffRankingRewardInfo(int p1);

	Dictionary<int, ConfigDataPeakArenaPlayOffRankingRewardInfo> GetAllConfigDataPeakArenaPlayOffRankingRewardInfo();

	IEnumerable GetAllConfigDataPeakArenaPlayOffRankingRewardInfoEx();

	ConfigDataPeakArenaPlusSeasonInfo GetConfigDataPeakArenaPlusSeasonInfo(int p1);

	Dictionary<int, ConfigDataPeakArenaPlusSeasonInfo> GetAllConfigDataPeakArenaPlusSeasonInfo();

	IEnumerable GetAllConfigDataPeakArenaPlusSeasonInfoEx();

	ConfigDataPeakArenaProtectStarActivityInfo GetConfigDataPeakArenaProtectStarActivityInfo(int p1);

	Dictionary<int, ConfigDataPeakArenaProtectStarActivityInfo> GetAllConfigDataPeakArenaProtectStarActivityInfo();

	IEnumerable GetAllConfigDataPeakArenaProtectStarActivityInfoEx();

	ConfigDataPeakArenaPublicHeroPoolGodDemonInfo GetConfigDataPeakArenaPublicHeroPoolGodDemonInfo(int p1);

	Dictionary<int, ConfigDataPeakArenaPublicHeroPoolGodDemonInfo> GetAllConfigDataPeakArenaPublicHeroPoolGodDemonInfo();

	IEnumerable GetAllConfigDataPeakArenaPublicHeroPoolGodDemonInfoEx();

	ConfigDataPeakArenaRankingRewardInfo GetConfigDataPeakArenaRankingRewardInfo(int p1);

	Dictionary<int, ConfigDataPeakArenaRankingRewardInfo> GetAllConfigDataPeakArenaRankingRewardInfo();

	IEnumerable GetAllConfigDataPeakArenaRankingRewardInfoEx();

	ConfigDataPeakArenaRobotCharacterInfo GetConfigDataPeakArenaRobotCharacterInfo(int p1);

	Dictionary<int, ConfigDataPeakArenaRobotCharacterInfo> GetAllConfigDataPeakArenaRobotCharacterInfo();

	IEnumerable GetAllConfigDataPeakArenaRobotCharacterInfoEx();

	ConfigDataPeakArenaRobotControllerInfo GetConfigDataPeakArenaRobotControllerInfo(int p1);

	Dictionary<int, ConfigDataPeakArenaRobotControllerInfo> GetAllConfigDataPeakArenaRobotControllerInfo();

	IEnumerable GetAllConfigDataPeakArenaRobotControllerInfoEx();

	ConfigDataPeakArenaRobotInfo GetConfigDataPeakArenaRobotInfo(int p1);

	Dictionary<int, ConfigDataPeakArenaRobotInfo> GetAllConfigDataPeakArenaRobotInfo();

	IEnumerable GetAllConfigDataPeakArenaRobotInfoEx();

	ConfigDataPeakArenaSeasonInfo GetConfigDataPeakArenaSeasonInfo(int p1);

	Dictionary<int, ConfigDataPeakArenaSeasonInfo> GetAllConfigDataPeakArenaSeasonInfo();

	IEnumerable GetAllConfigDataPeakArenaSeasonInfoEx();

	ConfigDataPeakArenaSetupInfo GetConfigDataPeakArenaSetupInfo(int p1);

	Dictionary<int, ConfigDataPeakArenaSetupInfo> GetAllConfigDataPeakArenaSetupInfo();

	IEnumerable GetAllConfigDataPeakArenaSetupInfoEx();

	ConfigDataPetInfo GetConfigDataPetInfo(int p1);

	Dictionary<int, ConfigDataPetInfo> GetAllConfigDataPetInfo();

	IEnumerable GetAllConfigDataPetInfoEx();

	ConfigDataPictureAlbumOpenInfo GetConfigDataPictureAlbumOpenInfo(int p1);

	Dictionary<int, ConfigDataPictureAlbumOpenInfo> GetAllConfigDataPictureAlbumOpenInfo();

	IEnumerable GetAllConfigDataPictureAlbumOpenInfoEx();

	ConfigDataPinballSlotMachineInfo GetConfigDataPinballSlotMachineInfo(int p1);

	Dictionary<int, ConfigDataPinballSlotMachineInfo> GetAllConfigDataPinballSlotMachineInfo();

	IEnumerable GetAllConfigDataPinballSlotMachineInfoEx();

	ConfigDataPlayerCampLevelInfo GetConfigDataPlayerCampLevelInfo(int p1);

	Dictionary<int, ConfigDataPlayerCampLevelInfo> GetAllConfigDataPlayerCampLevelInfo();

	IEnumerable GetAllConfigDataPlayerCampLevelInfoEx();

	ConfigDataPlayerLevelInfo GetConfigDataPlayerLevelInfo(int p1);

	Dictionary<int, ConfigDataPlayerLevelInfo> GetAllConfigDataPlayerLevelInfo();

	IEnumerable GetAllConfigDataPlayerLevelInfoEx();

	ConfigDataPrefabStateInfo GetConfigDataPrefabStateInfo(int p1);

	Dictionary<int, ConfigDataPrefabStateInfo> GetAllConfigDataPrefabStateInfo();

	IEnumerable GetAllConfigDataPrefabStateInfoEx();

	ConfigDataPresentFormInfo GetConfigDataPresentFormInfo(int p1);

	Dictionary<int, ConfigDataPresentFormInfo> GetAllConfigDataPresentFormInfo();

	IEnumerable GetAllConfigDataPresentFormInfoEx();

	ConfigDataPresentFormShareGroupInfo GetConfigDataPresentFormShareGroupInfo(int p1);

	Dictionary<int, ConfigDataPresentFormShareGroupInfo> GetAllConfigDataPresentFormShareGroupInfo();

	IEnumerable GetAllConfigDataPresentFormShareGroupInfoEx();

	ConfigDataPrestigeInfo GetConfigDataPrestigeInfo(int p1);

	Dictionary<int, ConfigDataPrestigeInfo> GetAllConfigDataPrestigeInfo();

	IEnumerable GetAllConfigDataPrestigeInfoEx();

	ConfigDataPrestigeLevelInfo GetConfigDataPrestigeLevelInfo(int p1);

	Dictionary<int, ConfigDataPrestigeLevelInfo> GetAllConfigDataPrestigeLevelInfo();

	IEnumerable GetAllConfigDataPrestigeLevelInfoEx();

	ConfigDataPreviewLevelGroupInfo GetConfigDataPreviewLevelGroupInfo(int p1);

	Dictionary<int, ConfigDataPreviewLevelGroupInfo> GetAllConfigDataPreviewLevelGroupInfo();

	IEnumerable GetAllConfigDataPreviewLevelGroupInfoEx();

	ConfigDataPreviewLevelInfo GetConfigDataPreviewLevelInfo(int p1);

	Dictionary<int, ConfigDataPreviewLevelInfo> GetAllConfigDataPreviewLevelInfo();

	IEnumerable GetAllConfigDataPreviewLevelInfoEx();

	ConfigDataPrizeInfo GetConfigDataPrizeInfo(int p1);

	Dictionary<int, ConfigDataPrizeInfo> GetAllConfigDataPrizeInfo();

	IEnumerable GetAllConfigDataPrizeInfoEx();

	ConfigDataPrizePoolInfo GetConfigDataPrizePoolInfo(int p1);

	Dictionary<int, ConfigDataPrizePoolInfo> GetAllConfigDataPrizePoolInfo();

	IEnumerable GetAllConfigDataPrizePoolInfoEx();

	ConfigDataProgressRewardInfo GetConfigDataProgressRewardInfo(int p1);

	Dictionary<int, ConfigDataProgressRewardInfo> GetAllConfigDataProgressRewardInfo();

	IEnumerable GetAllConfigDataProgressRewardInfoEx();

	ConfigDataPropertiesInfo GetConfigDataPropertiesInfo(int p1);

	Dictionary<int, ConfigDataPropertiesInfo> GetAllConfigDataPropertiesInfo();

	IEnumerable GetAllConfigDataPropertiesInfoEx();

	ConfigDataProtocolHandleCDInfo GetConfigDataProtocolHandleCDInfo(int p1);

	Dictionary<int, ConfigDataProtocolHandleCDInfo> GetAllConfigDataProtocolHandleCDInfo();

	IEnumerable GetAllConfigDataProtocolHandleCDInfoEx();

	ConfigDataPVPLobbyBattleModeInfo GetConfigDataPVPLobbyBattleModeInfo(int p1);

	Dictionary<int, ConfigDataPVPLobbyBattleModeInfo> GetAllConfigDataPVPLobbyBattleModeInfo();

	IEnumerable GetAllConfigDataPVPLobbyBattleModeInfoEx();

	ConfigDataPVPLobbyBattleSceneInfo GetConfigDataPVPLobbyBattleSceneInfo(int p1);

	Dictionary<int, ConfigDataPVPLobbyBattleSceneInfo> GetAllConfigDataPVPLobbyBattleSceneInfo();

	IEnumerable GetAllConfigDataPVPLobbyBattleSceneInfoEx();

	ConfigDataPVPLobbyBattleTeamInfo GetConfigDataPVPLobbyBattleTeamInfo(int p1);

	Dictionary<int, ConfigDataPVPLobbyBattleTeamInfo> GetAllConfigDataPVPLobbyBattleTeamInfo();

	IEnumerable GetAllConfigDataPVPLobbyBattleTeamInfoEx();

	ConfigDataPVPLobbyRoomTagColorInfo GetConfigDataPVPLobbyRoomTagColorInfo(int p1);

	Dictionary<int, ConfigDataPVPLobbyRoomTagColorInfo> GetAllConfigDataPVPLobbyRoomTagColorInfo();

	IEnumerable GetAllConfigDataPVPLobbyRoomTagColorInfoEx();

	ConfigDataPVPLobbyRoomTagInfo GetConfigDataPVPLobbyRoomTagInfo(int p1);

	Dictionary<int, ConfigDataPVPLobbyRoomTagInfo> GetAllConfigDataPVPLobbyRoomTagInfo();

	IEnumerable GetAllConfigDataPVPLobbyRoomTagInfoEx();

	ConfigDataPVPLobbySetupInfo GetConfigDataPVPLobbySetupInfo(int p1);

	Dictionary<int, ConfigDataPVPLobbySetupInfo> GetAllConfigDataPVPLobbySetupInfo();

	IEnumerable GetAllConfigDataPVPLobbySetupInfoEx();

	ConfigDataRandomEventCategoryInfo GetConfigDataRandomEventCategoryInfo(int p1);

	Dictionary<int, ConfigDataRandomEventCategoryInfo> GetAllConfigDataRandomEventCategoryInfo();

	IEnumerable GetAllConfigDataRandomEventCategoryInfoEx();

	ConfigDataRandomEventSweepRuleInfo GetConfigDataRandomEventSweepRuleInfo(int p1);

	Dictionary<int, ConfigDataRandomEventSweepRuleInfo> GetAllConfigDataRandomEventSweepRuleInfo();

	IEnumerable GetAllConfigDataRandomEventSweepRuleInfoEx();

	ConfigDataRandomStoreInfo GetConfigDataRandomStoreInfo(int p1);

	Dictionary<int, ConfigDataRandomStoreInfo> GetAllConfigDataRandomStoreInfo();

	IEnumerable GetAllConfigDataRandomStoreInfoEx();

	ConfigDataRandomStoreLevelZoneInfo GetConfigDataRandomStoreLevelZoneInfo(int p1);

	Dictionary<int, ConfigDataRandomStoreLevelZoneInfo> GetAllConfigDataRandomStoreLevelZoneInfo();

	IEnumerable GetAllConfigDataRandomStoreLevelZoneInfoEx();

	ConfigDataRandomThirdNameInfo GetConfigDataRandomThirdNameInfo(int p1);

	Dictionary<int, ConfigDataRandomThirdNameInfo> GetAllConfigDataRandomThirdNameInfo();

	IEnumerable GetAllConfigDataRandomThirdNameInfoEx();

	ConfigDataRankingListInfo GetConfigDataRankingListInfo(int p1);

	Dictionary<int, ConfigDataRankingListInfo> GetAllConfigDataRankingListInfo();

	IEnumerable GetAllConfigDataRankingListInfoEx();

	ConfigDataRankingListRewardInfo GetConfigDataRankingListRewardInfo(int p1);

	Dictionary<int, ConfigDataRankingListRewardInfo> GetAllConfigDataRankingListRewardInfo();

	IEnumerable GetAllConfigDataRankingListRewardInfoEx();

	ConfigDataRankingListScoreLimit GetConfigDataRankingListScoreLimit(int p1);

	Dictionary<int, ConfigDataRankingListScoreLimit> GetAllConfigDataRankingListScoreLimit();

	IEnumerable GetAllConfigDataRankingListScoreLimitEx();

	ConfigDataRarityInfo GetConfigDataRarityInfo(int p1);

	Dictionary<int, ConfigDataRarityInfo> GetAllConfigDataRarityInfo();

	IEnumerable GetAllConfigDataRarityInfoEx();

	ConfigDataRechargeRebatesMultiRewardsInfo GetConfigDataRechargeRebatesMultiRewardsInfo(int p1);

	Dictionary<int, ConfigDataRechargeRebatesMultiRewardsInfo> GetAllConfigDataRechargeRebatesMultiRewardsInfo();

	IEnumerable GetAllConfigDataRechargeRebatesMultiRewardsInfoEx();

	ConfigDataRechargeStoreItemInfo GetConfigDataRechargeStoreItemInfo(int p1);

	Dictionary<int, ConfigDataRechargeStoreItemInfo> GetAllConfigDataRechargeStoreItemInfo();

	IEnumerable GetAllConfigDataRechargeStoreItemInfoEx();

	ConfigDataRecipeInfo GetConfigDataRecipeInfo(int p1);

	Dictionary<int, ConfigDataRecipeInfo> GetAllConfigDataRecipeInfo();

	IEnumerable GetAllConfigDataRecipeInfoEx();

	ConfigDataRecommendCombineInfo GetConfigDataRecommendCombineInfo(int p1);

	Dictionary<int, ConfigDataRecommendCombineInfo> GetAllConfigDataRecommendCombineInfo();

	IEnumerable GetAllConfigDataRecommendCombineInfoEx();

	ConfigDataRedPointItemInfo GetConfigDataRedPointItemInfo(int p1);

	Dictionary<int, ConfigDataRedPointItemInfo> GetAllConfigDataRedPointItemInfo();

	IEnumerable GetAllConfigDataRedPointItemInfoEx();

	ConfigDataRedPointSetupInfo GetConfigDataRedPointSetupInfo(int p1);

	Dictionary<int, ConfigDataRedPointSetupInfo> GetAllConfigDataRedPointSetupInfo();

	IEnumerable GetAllConfigDataRedPointSetupInfoEx();

	ConfigDataRelicBattleAchieveEffectInfo GetConfigDataRelicBattleAchieveEffectInfo(int p1);

	Dictionary<int, ConfigDataRelicBattleAchieveEffectInfo> GetAllConfigDataRelicBattleAchieveEffectInfo();

	IEnumerable GetAllConfigDataRelicBattleAchieveEffectInfoEx();

	ConfigDataRelicBattleBufIconInfo GetConfigDataRelicBattleBufIconInfo(int p1);

	Dictionary<int, ConfigDataRelicBattleBufIconInfo> GetAllConfigDataRelicBattleBufIconInfo();

	IEnumerable GetAllConfigDataRelicBattleBufIconInfoEx();

	ConfigDataRelicBattleEntryInfo GetConfigDataRelicBattleEntryInfo(int p1);

	Dictionary<int, ConfigDataRelicBattleEntryInfo> GetAllConfigDataRelicBattleEntryInfo();

	IEnumerable GetAllConfigDataRelicBattleEntryInfoEx();

	ConfigDataRelicBattleLevelInfo GetConfigDataRelicBattleLevelInfo(int p1);

	Dictionary<int, ConfigDataRelicBattleLevelInfo> GetAllConfigDataRelicBattleLevelInfo();

	IEnumerable GetAllConfigDataRelicBattleLevelInfoEx();

	ConfigDataRelicBattleRelicInfo GetConfigDataRelicBattleRelicInfo(int p1);

	Dictionary<int, ConfigDataRelicBattleRelicInfo> GetAllConfigDataRelicBattleRelicInfo();

	IEnumerable GetAllConfigDataRelicBattleRelicInfoEx();

	ConfigDataReportItemInfo GetConfigDataReportItemInfo(int p1);

	Dictionary<int, ConfigDataReportItemInfo> GetAllConfigDataReportItemInfo();

	IEnumerable GetAllConfigDataReportItemInfoEx();

	ConfigDataRiftBookInfo GetConfigDataRiftBookInfo(int p1);

	Dictionary<int, ConfigDataRiftBookInfo> GetAllConfigDataRiftBookInfo();

	IEnumerable GetAllConfigDataRiftBookInfoEx();

	ConfigDataRiftChapterInfo GetConfigDataRiftChapterInfo(int p1);

	Dictionary<int, ConfigDataRiftChapterInfo> GetAllConfigDataRiftChapterInfo();

	IEnumerable GetAllConfigDataRiftChapterInfoEx();

	ConfigDataRiftLevelInfo GetConfigDataRiftLevelInfo(int p1);

	Dictionary<int, ConfigDataRiftLevelInfo> GetAllConfigDataRiftLevelInfo();

	IEnumerable GetAllConfigDataRiftLevelInfoEx();

	ConfigDataRiftReviewAchievementDialogue GetConfigDataRiftReviewAchievementDialogue(int p1);

	Dictionary<int, ConfigDataRiftReviewAchievementDialogue> GetAllConfigDataRiftReviewAchievementDialogue();

	IEnumerable GetAllConfigDataRiftReviewAchievementDialogueEx();

	ConfigDataRiftReviewDifficultyInfo GetConfigDataRiftReviewDifficultyInfo(int p1);

	Dictionary<int, ConfigDataRiftReviewDifficultyInfo> GetAllConfigDataRiftReviewDifficultyInfo();

	IEnumerable GetAllConfigDataRiftReviewDifficultyInfoEx();

	ConfigDataRiftReviewInfo GetConfigDataRiftReviewInfo(int p1);

	Dictionary<int, ConfigDataRiftReviewInfo> GetAllConfigDataRiftReviewInfo();

	IEnumerable GetAllConfigDataRiftReviewInfoEx();

	ConfigDataRiftReviewLevelInfo GetConfigDataRiftReviewLevelInfo(int p1);

	Dictionary<int, ConfigDataRiftReviewLevelInfo> GetAllConfigDataRiftReviewLevelInfo();

	IEnumerable GetAllConfigDataRiftReviewLevelInfoEx();

	ConfigDataRiftReviewSectionInfo GetConfigDataRiftReviewSectionInfo(int p1);

	Dictionary<int, ConfigDataRiftReviewSectionInfo> GetAllConfigDataRiftReviewSectionInfo();

	IEnumerable GetAllConfigDataRiftReviewSectionInfoEx();

	ConfigDataRiftSectionExtInfo GetConfigDataRiftSectionExtInfo(int p1);

	Dictionary<int, ConfigDataRiftSectionExtInfo> GetAllConfigDataRiftSectionExtInfo();

	IEnumerable GetAllConfigDataRiftSectionExtInfoEx();

	ConfigDataRiftUnrealSeaChapterInfo GetConfigDataRiftUnrealSeaChapterInfo(int p1);

	Dictionary<int, ConfigDataRiftUnrealSeaChapterInfo> GetAllConfigDataRiftUnrealSeaChapterInfo();

	IEnumerable GetAllConfigDataRiftUnrealSeaChapterInfoEx();

	ConfigDataRiftUnrealSeaInfo GetConfigDataRiftUnrealSeaInfo(int p1);

	Dictionary<int, ConfigDataRiftUnrealSeaInfo> GetAllConfigDataRiftUnrealSeaInfo();

	IEnumerable GetAllConfigDataRiftUnrealSeaInfoEx();

	ConfigDataSBSectActorAiTacticInfo GetConfigDataSBSectActorAiTacticInfo(int p1);

	Dictionary<int, ConfigDataSBSectActorAiTacticInfo> GetAllConfigDataSBSectActorAiTacticInfo();

	IEnumerable GetAllConfigDataSBSectActorAiTacticInfoEx();

	ConfigDataSBSectAutoFormationInfo GetConfigDataSBSectAutoFormationInfo(int p1);

	Dictionary<int, ConfigDataSBSectAutoFormationInfo> GetAllConfigDataSBSectAutoFormationInfo();

	IEnumerable GetAllConfigDataSBSectAutoFormationInfoEx();

	ConfigDataSBSectHuanShouBaseInfo GetConfigDataSBSectHuanShouBaseInfo(int p1);

	Dictionary<int, ConfigDataSBSectHuanShouBaseInfo> GetAllConfigDataSBSectHuanShouBaseInfo();

	IEnumerable GetAllConfigDataSBSectHuanShouBaseInfoEx();

	ConfigDataSBSectHuanShouCrystalComposeInfo GetConfigDataSBSectHuanShouCrystalComposeInfo(int p1);

	Dictionary<int, ConfigDataSBSectHuanShouCrystalComposeInfo> GetAllConfigDataSBSectHuanShouCrystalComposeInfo();

	IEnumerable GetAllConfigDataSBSectHuanShouCrystalComposeInfoEx();

	ConfigDataSBSectHuanShouCrystalDecomposeInfo GetConfigDataSBSectHuanShouCrystalDecomposeInfo(int p1);

	Dictionary<int, ConfigDataSBSectHuanShouCrystalDecomposeInfo> GetAllConfigDataSBSectHuanShouCrystalDecomposeInfo();

	IEnumerable GetAllConfigDataSBSectHuanShouCrystalDecomposeInfoEx();

	ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo GetConfigDataSBSectHuanShouCrystalEvolutionCommonInfo(int p1);

	Dictionary<int, ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo> GetAllConfigDataSBSectHuanShouCrystalEvolutionCommonInfo();

	IEnumerable GetAllConfigDataSBSectHuanShouCrystalEvolutionCommonInfoEx();

	ConfigDataSBSectHuanShouCrystalEvolutionInfo GetConfigDataSBSectHuanShouCrystalEvolutionInfo(int p1);

	Dictionary<int, ConfigDataSBSectHuanShouCrystalEvolutionInfo> GetAllConfigDataSBSectHuanShouCrystalEvolutionInfo();

	IEnumerable GetAllConfigDataSBSectHuanShouCrystalEvolutionInfoEx();

	ConfigDataSBSectHuanShouCrystalInfo GetConfigDataSBSectHuanShouCrystalInfo(int p1);

	Dictionary<int, ConfigDataSBSectHuanShouCrystalInfo> GetAllConfigDataSBSectHuanShouCrystalInfo();

	IEnumerable GetAllConfigDataSBSectHuanShouCrystalInfoEx();

	ConfigDataSBSectHuanShouCrystalPlateInfo GetConfigDataSBSectHuanShouCrystalPlateInfo(int p1);

	Dictionary<int, ConfigDataSBSectHuanShouCrystalPlateInfo> GetAllConfigDataSBSectHuanShouCrystalPlateInfo();

	IEnumerable GetAllConfigDataSBSectHuanShouCrystalPlateInfoEx();

	ConfigDataSBSectHuanShouCrystalStrengthenExpInfo GetConfigDataSBSectHuanShouCrystalStrengthenExpInfo(int p1);

	Dictionary<int, ConfigDataSBSectHuanShouCrystalStrengthenExpInfo> GetAllConfigDataSBSectHuanShouCrystalStrengthenExpInfo();

	IEnumerable GetAllConfigDataSBSectHuanShouCrystalStrengthenExpInfoEx();

	ConfigDataSBSectHuanShouCrystalStrengthenInfo GetConfigDataSBSectHuanShouCrystalStrengthenInfo(int p1);

	Dictionary<int, ConfigDataSBSectHuanShouCrystalStrengthenInfo> GetAllConfigDataSBSectHuanShouCrystalStrengthenInfo();

	IEnumerable GetAllConfigDataSBSectHuanShouCrystalStrengthenInfoEx();

	ConfigDataSBSectHuanShouCrystalTermEffectInfo GetConfigDataSBSectHuanShouCrystalTermEffectInfo(int p1);

	Dictionary<int, ConfigDataSBSectHuanShouCrystalTermEffectInfo> GetAllConfigDataSBSectHuanShouCrystalTermEffectInfo();

	IEnumerable GetAllConfigDataSBSectHuanShouCrystalTermEffectInfoEx();

	ConfigDataSBSectHuanShouCrystalTermInfo GetConfigDataSBSectHuanShouCrystalTermInfo(int p1);

	Dictionary<int, ConfigDataSBSectHuanShouCrystalTermInfo> GetAllConfigDataSBSectHuanShouCrystalTermInfo();

	IEnumerable GetAllConfigDataSBSectHuanShouCrystalTermInfoEx();

	ConfigDataSBSectHuanShouCrystalTermRandInfo GetConfigDataSBSectHuanShouCrystalTermRandInfo(int p1);

	Dictionary<int, ConfigDataSBSectHuanShouCrystalTermRandInfo> GetAllConfigDataSBSectHuanShouCrystalTermRandInfo();

	IEnumerable GetAllConfigDataSBSectHuanShouCrystalTermRandInfoEx();

	ConfigDataSBSectHuanShouCrystalTermSlotInfo GetConfigDataSBSectHuanShouCrystalTermSlotInfo(int p1);

	Dictionary<int, ConfigDataSBSectHuanShouCrystalTermSlotInfo> GetAllConfigDataSBSectHuanShouCrystalTermSlotInfo();

	IEnumerable GetAllConfigDataSBSectHuanShouCrystalTermSlotInfoEx();

	ConfigDataSBSectHuanShouInitItemsInfo GetConfigDataSBSectHuanShouInitItemsInfo(int p1);

	Dictionary<int, ConfigDataSBSectHuanShouInitItemsInfo> GetAllConfigDataSBSectHuanShouInitItemsInfo();

	IEnumerable GetAllConfigDataSBSectHuanShouInitItemsInfoEx();

	ConfigDataSBSectHuanShouPrayPointInfo GetConfigDataSBSectHuanShouPrayPointInfo(int p1);

	Dictionary<int, ConfigDataSBSectHuanShouPrayPointInfo> GetAllConfigDataSBSectHuanShouPrayPointInfo();

	IEnumerable GetAllConfigDataSBSectHuanShouPrayPointInfoEx();

	ConfigDataSBSectHuanShouResourcePointInfo GetConfigDataSBSectHuanShouResourcePointInfo(int p1);

	Dictionary<int, ConfigDataSBSectHuanShouResourcePointInfo> GetAllConfigDataSBSectHuanShouResourcePointInfo();

	IEnumerable GetAllConfigDataSBSectHuanShouResourcePointInfoEx();

	ConfigDataSBSectHuanShouResourcePointRewardInfo GetConfigDataSBSectHuanShouResourcePointRewardInfo(int p1);

	Dictionary<int, ConfigDataSBSectHuanShouResourcePointRewardInfo> GetAllConfigDataSBSectHuanShouResourcePointRewardInfo();

	IEnumerable GetAllConfigDataSBSectHuanShouResourcePointRewardInfoEx();

	ConfigDataSBSectMatchPunishInfo GetConfigDataSBSectMatchPunishInfo(int p1);

	Dictionary<int, ConfigDataSBSectMatchPunishInfo> GetAllConfigDataSBSectMatchPunishInfo();

	IEnumerable GetAllConfigDataSBSectMatchPunishInfoEx();

	ConfigDataSBSectReputationInfo GetConfigDataSBSectReputationInfo(int p1);

	Dictionary<int, ConfigDataSBSectReputationInfo> GetAllConfigDataSBSectReputationInfo();

	IEnumerable GetAllConfigDataSBSectReputationInfoEx();

	ConfigDataSBSectRobotCityInfo GetConfigDataSBSectRobotCityInfo(int p1);

	Dictionary<int, ConfigDataSBSectRobotCityInfo> GetAllConfigDataSBSectRobotCityInfo();

	IEnumerable GetAllConfigDataSBSectRobotCityInfoEx();

	ConfigDataSBSectStarCrystalFix GetConfigDataSBSectStarCrystalFix(int p1);

	Dictionary<int, ConfigDataSBSectStarCrystalFix> GetAllConfigDataSBSectStarCrystalFix();

	IEnumerable GetAllConfigDataSBSectStarCrystalFixEx();

	ConfigDataSceneObjectInfo GetConfigDataSceneObjectInfo(int p1);

	Dictionary<int, ConfigDataSceneObjectInfo> GetAllConfigDataSceneObjectInfo();

	IEnumerable GetAllConfigDataSceneObjectInfoEx();

	ConfigDataSDKError GetConfigDataSDKError(int p1);

	Dictionary<int, ConfigDataSDKError> GetAllConfigDataSDKError();

	IEnumerable GetAllConfigDataSDKErrorEx();

	ConfigDataSecretsCycleInfo GetConfigDataSecretsCycleInfo(int p1);

	Dictionary<int, ConfigDataSecretsCycleInfo> GetAllConfigDataSecretsCycleInfo();

	IEnumerable GetAllConfigDataSecretsCycleInfoEx();

	ConfigDataSecretsDailyInfo GetConfigDataSecretsDailyInfo(int p1);

	Dictionary<int, ConfigDataSecretsDailyInfo> GetAllConfigDataSecretsDailyInfo();

	IEnumerable GetAllConfigDataSecretsDailyInfoEx();

	ConfigDataSecretsInfo GetConfigDataSecretsInfo(int p1);

	Dictionary<int, ConfigDataSecretsInfo> GetAllConfigDataSecretsInfo();

	IEnumerable GetAllConfigDataSecretsInfoEx();

	ConfigDataSelectTimesExchangeInfo GetConfigDataSelectTimesExchangeInfo(int p1);

	Dictionary<int, ConfigDataSelectTimesExchangeInfo> GetAllConfigDataSelectTimesExchangeInfo();

	IEnumerable GetAllConfigDataSelectTimesExchangeInfoEx();

	ConfigDataSelfBuildSectAchieveMoraleInfo GetConfigDataSelfBuildSectAchieveMoraleInfo(int p1);

	Dictionary<int, ConfigDataSelfBuildSectAchieveMoraleInfo> GetAllConfigDataSelfBuildSectAchieveMoraleInfo();

	IEnumerable GetAllConfigDataSelfBuildSectAchieveMoraleInfoEx();

	ConfigDataSelfBuildSectBattleInfo GetConfigDataSelfBuildSectBattleInfo(int p1);

	Dictionary<int, ConfigDataSelfBuildSectBattleInfo> GetAllConfigDataSelfBuildSectBattleInfo();

	IEnumerable GetAllConfigDataSelfBuildSectBattleInfoEx();

	ConfigDataSelfBuildSectBattleSettlementRule GetConfigDataSelfBuildSectBattleSettlementRule(int p1);

	Dictionary<int, ConfigDataSelfBuildSectBattleSettlementRule> GetAllConfigDataSelfBuildSectBattleSettlementRule();

	IEnumerable GetAllConfigDataSelfBuildSectBattleSettlementRuleEx();

	ConfigDataSelfBuildSectCityInfo GetConfigDataSelfBuildSectCityInfo(int p1);

	Dictionary<int, ConfigDataSelfBuildSectCityInfo> GetAllConfigDataSelfBuildSectCityInfo();

	IEnumerable GetAllConfigDataSelfBuildSectCityInfoEx();

	ConfigDataSelfBuildSectCityLevelInfo GetConfigDataSelfBuildSectCityLevelInfo(int p1);

	Dictionary<int, ConfigDataSelfBuildSectCityLevelInfo> GetAllConfigDataSelfBuildSectCityLevelInfo();

	IEnumerable GetAllConfigDataSelfBuildSectCityLevelInfoEx();

	ConfigDataSelfBuildSectHomeStyleInfo GetConfigDataSelfBuildSectHomeStyleInfo(int p1);

	Dictionary<int, ConfigDataSelfBuildSectHomeStyleInfo> GetAllConfigDataSelfBuildSectHomeStyleInfo();

	IEnumerable GetAllConfigDataSelfBuildSectHomeStyleInfoEx();

	ConfigDataSelfBuildSectMatchInfo GetConfigDataSelfBuildSectMatchInfo(int p1);

	Dictionary<int, ConfigDataSelfBuildSectMatchInfo> GetAllConfigDataSelfBuildSectMatchInfo();

	IEnumerable GetAllConfigDataSelfBuildSectMatchInfoEx();

	ConfigDataSelfBuildSectOrganInfo GetConfigDataSelfBuildSectOrganInfo(int p1);

	Dictionary<int, ConfigDataSelfBuildSectOrganInfo> GetAllConfigDataSelfBuildSectOrganInfo();

	IEnumerable GetAllConfigDataSelfBuildSectOrganInfoEx();

	ConfigDataSelfBuildSectOrganLevelInfo GetConfigDataSelfBuildSectOrganLevelInfo(int p1);

	Dictionary<int, ConfigDataSelfBuildSectOrganLevelInfo> GetAllConfigDataSelfBuildSectOrganLevelInfo();

	IEnumerable GetAllConfigDataSelfBuildSectOrganLevelInfoEx();

	ConfigDataSelfBuildSectOrganRepelInfo GetConfigDataSelfBuildSectOrganRepelInfo(int p1);

	Dictionary<int, ConfigDataSelfBuildSectOrganRepelInfo> GetAllConfigDataSelfBuildSectOrganRepelInfo();

	IEnumerable GetAllConfigDataSelfBuildSectOrganRepelInfoEx();

	ConfigDataSelfBuildSectOrganSurgeryCategoryInfo GetConfigDataSelfBuildSectOrganSurgeryCategoryInfo(int p1);

	Dictionary<int, ConfigDataSelfBuildSectOrganSurgeryCategoryInfo> GetAllConfigDataSelfBuildSectOrganSurgeryCategoryInfo();

	IEnumerable GetAllConfigDataSelfBuildSectOrganSurgeryCategoryInfoEx();

	ConfigDataSelfBuildSectOrganSurgeryInfo GetConfigDataSelfBuildSectOrganSurgeryInfo(int p1);

	Dictionary<int, ConfigDataSelfBuildSectOrganSurgeryInfo> GetAllConfigDataSelfBuildSectOrganSurgeryInfo();

	IEnumerable GetAllConfigDataSelfBuildSectOrganSurgeryInfoEx();

	ConfigDataSelfBuildSectPlaqueStyleInfo GetConfigDataSelfBuildSectPlaqueStyleInfo(int p1);

	Dictionary<int, ConfigDataSelfBuildSectPlaqueStyleInfo> GetAllConfigDataSelfBuildSectPlaqueStyleInfo();

	IEnumerable GetAllConfigDataSelfBuildSectPlaqueStyleInfoEx();

	ConfigDataSelfBuildSectRecycleInfo GetConfigDataSelfBuildSectRecycleInfo(int p1);

	Dictionary<int, ConfigDataSelfBuildSectRecycleInfo> GetAllConfigDataSelfBuildSectRecycleInfo();

	IEnumerable GetAllConfigDataSelfBuildSectRecycleInfoEx();

	ConfigDataSelfBuildSectRobotDefenceInfo GetConfigDataSelfBuildSectRobotDefenceInfo(int p1);

	Dictionary<int, ConfigDataSelfBuildSectRobotDefenceInfo> GetAllConfigDataSelfBuildSectRobotDefenceInfo();

	IEnumerable GetAllConfigDataSelfBuildSectRobotDefenceInfoEx();

	ConfigDataSelfBuildSectSeasonInfo GetConfigDataSelfBuildSectSeasonInfo(int p1);

	Dictionary<int, ConfigDataSelfBuildSectSeasonInfo> GetAllConfigDataSelfBuildSectSeasonInfo();

	IEnumerable GetAllConfigDataSelfBuildSectSeasonInfoEx();

	ConfigDataSelfBuildSectSeasonRankRewardInfo GetConfigDataSelfBuildSectSeasonRankRewardInfo(int p1);

	Dictionary<int, ConfigDataSelfBuildSectSeasonRankRewardInfo> GetAllConfigDataSelfBuildSectSeasonRankRewardInfo();

	IEnumerable GetAllConfigDataSelfBuildSectSeasonRankRewardInfoEx();

	ConfigDataSelfBuildSectShiFuInfo GetConfigDataSelfBuildSectShiFuInfo(int p1);

	Dictionary<int, ConfigDataSelfBuildSectShiFuInfo> GetAllConfigDataSelfBuildSectShiFuInfo();

	IEnumerable GetAllConfigDataSelfBuildSectShiFuInfoEx();

	ConfigDataSelfBuildSectTuDiInfo GetConfigDataSelfBuildSectTuDiInfo(int p1);

	Dictionary<int, ConfigDataSelfBuildSectTuDiInfo> GetAllConfigDataSelfBuildSectTuDiInfo();

	IEnumerable GetAllConfigDataSelfBuildSectTuDiInfoEx();

	ConfigDataSelfBuildSectWeekRankRewardInfo GetConfigDataSelfBuildSectWeekRankRewardInfo(int p1);

	Dictionary<int, ConfigDataSelfBuildSectWeekRankRewardInfo> GetAllConfigDataSelfBuildSectWeekRankRewardInfo();

	IEnumerable GetAllConfigDataSelfBuildSectWeekRankRewardInfoEx();

	ConfigDataSelfSelectedBoxInfo GetConfigDataSelfSelectedBoxInfo(int p1);

	Dictionary<int, ConfigDataSelfSelectedBoxInfo> GetAllConfigDataSelfSelectedBoxInfo();

	IEnumerable GetAllConfigDataSelfSelectedBoxInfoEx();

	ConfigDataSensitiveWordInfo GetConfigDataSensitiveWordInfo(int p1);

	Dictionary<int, ConfigDataSensitiveWordInfo> GetAllConfigDataSensitiveWordInfo();

	IEnumerable GetAllConfigDataSensitiveWordInfoEx();

	ConfigDataSensitiveWordPlatformInfo GetConfigDataSensitiveWordPlatformInfo(int p1);

	Dictionary<int, ConfigDataSensitiveWordPlatformInfo> GetAllConfigDataSensitiveWordPlatformInfo();

	IEnumerable GetAllConfigDataSensitiveWordPlatformInfoEx();

	ConfigDataShareActivityInfo GetConfigDataShareActivityInfo(int p1);

	Dictionary<int, ConfigDataShareActivityInfo> GetAllConfigDataShareActivityInfo();

	IEnumerable GetAllConfigDataShareActivityInfoEx();

	ConfigDataShenlinjindanInfo GetConfigDataShenlinjindanInfo(int p1);

	Dictionary<int, ConfigDataShenlinjindanInfo> GetAllConfigDataShenlinjindanInfo();

	IEnumerable GetAllConfigDataShenlinjindanInfoEx();

	ConfigDataShenlinjindanTemplateInfo GetConfigDataShenlinjindanTemplateInfo(int p1);

	Dictionary<int, ConfigDataShenlinjindanTemplateInfo> GetAllConfigDataShenlinjindanTemplateInfo();

	IEnumerable GetAllConfigDataShenlinjindanTemplateInfoEx();

	ConfigDataShrineAccumulateReward GetConfigDataShrineAccumulateReward(int p1);

	Dictionary<int, ConfigDataShrineAccumulateReward> GetAllConfigDataShrineAccumulateReward();

	IEnumerable GetAllConfigDataShrineAccumulateRewardEx();

	ConfigDataShrineBonusReward GetConfigDataShrineBonusReward(int p1);

	Dictionary<int, ConfigDataShrineBonusReward> GetAllConfigDataShrineBonusReward();

	IEnumerable GetAllConfigDataShrineBonusRewardEx();

	ConfigDataShrineReward GetConfigDataShrineReward(int p1);

	Dictionary<int, ConfigDataShrineReward> GetAllConfigDataShrineReward();

	IEnumerable GetAllConfigDataShrineRewardEx();

	ConfigDataShrineShowInfo GetConfigDataShrineShowInfo(int p1);

	Dictionary<int, ConfigDataShrineShowInfo> GetAllConfigDataShrineShowInfo();

	IEnumerable GetAllConfigDataShrineShowInfoEx();

	ConfigDataShrineWords GetConfigDataShrineWords(int p1);

	Dictionary<int, ConfigDataShrineWords> GetAllConfigDataShrineWords();

	IEnumerable GetAllConfigDataShrineWordsEx();

	ConfigDataSimulationGameActorInfo GetConfigDataSimulationGameActorInfo(int p1);

	Dictionary<int, ConfigDataSimulationGameActorInfo> GetAllConfigDataSimulationGameActorInfo();

	IEnumerable GetAllConfigDataSimulationGameActorInfoEx();

	ConfigDataSimulationGameCommentInfo GetConfigDataSimulationGameCommentInfo(int p1);

	Dictionary<int, ConfigDataSimulationGameCommentInfo> GetAllConfigDataSimulationGameCommentInfo();

	IEnumerable GetAllConfigDataSimulationGameCommentInfoEx();

	ConfigDataSimulationGameEntryInfo GetConfigDataSimulationGameEntryInfo(int p1);

	Dictionary<int, ConfigDataSimulationGameEntryInfo> GetAllConfigDataSimulationGameEntryInfo();

	IEnumerable GetAllConfigDataSimulationGameEntryInfoEx();

	ConfigDataSimulationGameFameInfo GetConfigDataSimulationGameFameInfo(int p1);

	Dictionary<int, ConfigDataSimulationGameFameInfo> GetAllConfigDataSimulationGameFameInfo();

	IEnumerable GetAllConfigDataSimulationGameFameInfoEx();

	ConfigDataSimulationGameGiftHeadInfo GetConfigDataSimulationGameGiftHeadInfo(int p1);

	Dictionary<int, ConfigDataSimulationGameGiftHeadInfo> GetAllConfigDataSimulationGameGiftHeadInfo();

	IEnumerable GetAllConfigDataSimulationGameGiftHeadInfoEx();

	ConfigDataSimulationGameHallTechInfo GetConfigDataSimulationGameHallTechInfo(int p1);

	Dictionary<int, ConfigDataSimulationGameHallTechInfo> GetAllConfigDataSimulationGameHallTechInfo();

	IEnumerable GetAllConfigDataSimulationGameHallTechInfoEx();

	ConfigDataSimulationGameTuneTitleInfo GetConfigDataSimulationGameTuneTitleInfo(int p1);

	Dictionary<int, ConfigDataSimulationGameTuneTitleInfo> GetAllConfigDataSimulationGameTuneTitleInfo();

	IEnumerable GetAllConfigDataSimulationGameTuneTitleInfoEx();

	ConfigDataSimulationGameTuneWorldVoiceInfo GetConfigDataSimulationGameTuneWorldVoiceInfo(int p1);

	Dictionary<int, ConfigDataSimulationGameTuneWorldVoiceInfo> GetAllConfigDataSimulationGameTuneWorldVoiceInfo();

	IEnumerable GetAllConfigDataSimulationGameTuneWorldVoiceInfoEx();

	ConfigDataSixXuanXuAchievementInfo GetConfigDataSixXuanXuAchievementInfo(int p1);

	Dictionary<int, ConfigDataSixXuanXuAchievementInfo> GetAllConfigDataSixXuanXuAchievementInfo();

	IEnumerable GetAllConfigDataSixXuanXuAchievementInfoEx();

	ConfigDataSixXuanXuDamageRewardInfo GetConfigDataSixXuanXuDamageRewardInfo(int p1);

	Dictionary<int, ConfigDataSixXuanXuDamageRewardInfo> GetAllConfigDataSixXuanXuDamageRewardInfo();

	IEnumerable GetAllConfigDataSixXuanXuDamageRewardInfoEx();

	ConfigDataSixXuanXuEntryInfo GetConfigDataSixXuanXuEntryInfo(int p1);

	Dictionary<int, ConfigDataSixXuanXuEntryInfo> GetAllConfigDataSixXuanXuEntryInfo();

	IEnumerable GetAllConfigDataSixXuanXuEntryInfoEx();

	ConfigDataSixXuanXuLevelInfo GetConfigDataSixXuanXuLevelInfo(int p1);

	Dictionary<int, ConfigDataSixXuanXuLevelInfo> GetAllConfigDataSixXuanXuLevelInfo();

	IEnumerable GetAllConfigDataSixXuanXuLevelInfoEx();

	ConfigDataSixXuanXuMutationInfo GetConfigDataSixXuanXuMutationInfo(int p1);

	Dictionary<int, ConfigDataSixXuanXuMutationInfo> GetAllConfigDataSixXuanXuMutationInfo();

	IEnumerable GetAllConfigDataSixXuanXuMutationInfoEx();

	ConfigDataSixXuanXuTalismanInfo GetConfigDataSixXuanXuTalismanInfo(int p1);

	Dictionary<int, ConfigDataSixXuanXuTalismanInfo> GetAllConfigDataSixXuanXuTalismanInfo();

	IEnumerable GetAllConfigDataSixXuanXuTalismanInfoEx();

	ConfigDataSixXuanXuTalismanSlotInfo GetConfigDataSixXuanXuTalismanSlotInfo(int p1);

	Dictionary<int, ConfigDataSixXuanXuTalismanSlotInfo> GetAllConfigDataSixXuanXuTalismanSlotInfo();

	IEnumerable GetAllConfigDataSixXuanXuTalismanSlotInfoEx();

	ConfigDataSixXuanXuTalismanTaskInfo GetConfigDataSixXuanXuTalismanTaskInfo(int p1);

	Dictionary<int, ConfigDataSixXuanXuTalismanTaskInfo> GetAllConfigDataSixXuanXuTalismanTaskInfo();

	IEnumerable GetAllConfigDataSixXuanXuTalismanTaskInfoEx();

	ConfigDataSkillAngerRaiseCondInfo GetConfigDataSkillAngerRaiseCondInfo(int p1);

	Dictionary<int, ConfigDataSkillAngerRaiseCondInfo> GetAllConfigDataSkillAngerRaiseCondInfo();

	IEnumerable GetAllConfigDataSkillAngerRaiseCondInfoEx();

	ConfigDataSkillAngerSlotInfo GetConfigDataSkillAngerSlotInfo(int p1);

	Dictionary<int, ConfigDataSkillAngerSlotInfo> GetAllConfigDataSkillAngerSlotInfo();

	IEnumerable GetAllConfigDataSkillAngerSlotInfoEx();

	ConfigDataSkillAnnounce GetConfigDataSkillAnnounce(int p1);

	Dictionary<int, ConfigDataSkillAnnounce> GetAllConfigDataSkillAnnounce();

	IEnumerable GetAllConfigDataSkillAnnounceEx();

	ConfigDataSkillBatchChangeInfo GetConfigDataSkillBatchChangeInfo(int p1);

	Dictionary<int, ConfigDataSkillBatchChangeInfo> GetAllConfigDataSkillBatchChangeInfo();

	IEnumerable GetAllConfigDataSkillBatchChangeInfoEx();

	ConfigDataSkillExtInfo GetConfigDataSkillExtInfo(int p1);

	Dictionary<int, ConfigDataSkillExtInfo> GetAllConfigDataSkillExtInfo();

	IEnumerable GetAllConfigDataSkillExtInfoEx();

	ConfigDataSkillGroupInfo GetConfigDataSkillGroupInfo(int p1);

	Dictionary<int, ConfigDataSkillGroupInfo> GetAllConfigDataSkillGroupInfo();

	IEnumerable GetAllConfigDataSkillGroupInfoEx();

	ConfigDataSkillGroupSet GetConfigDataSkillGroupSet(int p1);

	Dictionary<int, ConfigDataSkillGroupSet> GetAllConfigDataSkillGroupSet();

	IEnumerable GetAllConfigDataSkillGroupSetEx();

	ConfigDataSkillInfo GetConfigDataSkillInfo(int p1);

	Dictionary<int, ConfigDataSkillInfo> GetAllConfigDataSkillInfo();

	IEnumerable GetAllConfigDataSkillInfoEx();

	ConfigDataSkillRangeInfo GetConfigDataSkillRangeInfo(int p1);

	Dictionary<int, ConfigDataSkillRangeInfo> GetAllConfigDataSkillRangeInfo();

	IEnumerable GetAllConfigDataSkillRangeInfoEx();

	ConfigDataSkillSummonParamInfo GetConfigDataSkillSummonParamInfo(int p1);

	Dictionary<int, ConfigDataSkillSummonParamInfo> GetAllConfigDataSkillSummonParamInfo();

	IEnumerable GetAllConfigDataSkillSummonParamInfoEx();

	ConfigDataSkillSwapCondInfo GetConfigDataSkillSwapCondInfo(int p1);

	Dictionary<int, ConfigDataSkillSwapCondInfo> GetAllConfigDataSkillSwapCondInfo();

	IEnumerable GetAllConfigDataSkillSwapCondInfoEx();

	ConfigDataSkillSwapInfo GetConfigDataSkillSwapInfo(int p1);

	Dictionary<int, ConfigDataSkillSwapInfo> GetAllConfigDataSkillSwapInfo();

	IEnumerable GetAllConfigDataSkillSwapInfoEx();

	ConfigDataSkipMessageInfo GetConfigDataSkipMessageInfo(int p1);

	Dictionary<int, ConfigDataSkipMessageInfo> GetAllConfigDataSkipMessageInfo();

	IEnumerable GetAllConfigDataSkipMessageInfoEx();

	ConfigDataSmallExpressionInfo GetConfigDataSmallExpressionInfo(int p1);

	Dictionary<int, ConfigDataSmallExpressionInfo> GetAllConfigDataSmallExpressionInfo();

	IEnumerable GetAllConfigDataSmallExpressionInfoEx();

	ConfigDataSoulExtraCapacityInfo GetConfigDataSoulExtraCapacityInfo(int p1);

	Dictionary<int, ConfigDataSoulExtraCapacityInfo> GetAllConfigDataSoulExtraCapacityInfo();

	IEnumerable GetAllConfigDataSoulExtraCapacityInfoEx();

	ConfigDataSoulLevelInfo GetConfigDataSoulLevelInfo(int p1);

	Dictionary<int, ConfigDataSoulLevelInfo> GetAllConfigDataSoulLevelInfo();

	IEnumerable GetAllConfigDataSoulLevelInfoEx();

	ConfigDataSoulPropertyGrowInfo GetConfigDataSoulPropertyGrowInfo(int p1);

	Dictionary<int, ConfigDataSoulPropertyGrowInfo> GetAllConfigDataSoulPropertyGrowInfo();

	IEnumerable GetAllConfigDataSoulPropertyGrowInfoEx();

	ConfigDataSoulRandomPropertyInfo GetConfigDataSoulRandomPropertyInfo(int p1);

	Dictionary<int, ConfigDataSoulRandomPropertyInfo> GetAllConfigDataSoulRandomPropertyInfo();

	IEnumerable GetAllConfigDataSoulRandomPropertyInfoEx();

	ConfigDataSoulRarityInfo GetConfigDataSoulRarityInfo(int p1);

	Dictionary<int, ConfigDataSoulRarityInfo> GetAllConfigDataSoulRarityInfo();

	IEnumerable GetAllConfigDataSoulRarityInfoEx();

	ConfigDataSoulRedefineInfo GetConfigDataSoulRedefineInfo(int p1);

	Dictionary<int, ConfigDataSoulRedefineInfo> GetAllConfigDataSoulRedefineInfo();

	IEnumerable GetAllConfigDataSoulRedefineInfoEx();

	ConfigDataSoulRemakeMaterialInfo GetConfigDataSoulRemakeMaterialInfo(int p1);

	Dictionary<int, ConfigDataSoulRemakeMaterialInfo> GetAllConfigDataSoulRemakeMaterialInfo();

	IEnumerable GetAllConfigDataSoulRemakeMaterialInfoEx();

	ConfigDataSoulSortWeightInfo GetConfigDataSoulSortWeightInfo(int p1);

	Dictionary<int, ConfigDataSoulSortWeightInfo> GetAllConfigDataSoulSortWeightInfo();

	IEnumerable GetAllConfigDataSoulSortWeightInfoEx();

	ConfigDataSoulStoneInfo GetConfigDataSoulStoneInfo(int p1);

	Dictionary<int, ConfigDataSoulStoneInfo> GetAllConfigDataSoulStoneInfo();

	IEnumerable GetAllConfigDataSoulStoneInfoEx();

	ConfigDataSoulStoneLabelInfo GetConfigDataSoulStoneLabelInfo(int p1);

	Dictionary<int, ConfigDataSoulStoneLabelInfo> GetAllConfigDataSoulStoneLabelInfo();

	IEnumerable GetAllConfigDataSoulStoneLabelInfoEx();

	ConfigDataSoulSuhunConstInfo GetConfigDataSoulSuhunConstInfo(int p1);

	Dictionary<int, ConfigDataSoulSuhunConstInfo> GetAllConfigDataSoulSuhunConstInfo();

	IEnumerable GetAllConfigDataSoulSuhunConstInfoEx();

	ConfigDataSoulSuhunLockMaterialInfo GetConfigDataSoulSuhunLockMaterialInfo(int p1);

	Dictionary<int, ConfigDataSoulSuhunLockMaterialInfo> GetAllConfigDataSoulSuhunLockMaterialInfo();

	IEnumerable GetAllConfigDataSoulSuhunLockMaterialInfoEx();

	ConfigDataSoulSuhunMaterialReplaceInfo GetConfigDataSoulSuhunMaterialReplaceInfo(int p1);

	Dictionary<int, ConfigDataSoulSuhunMaterialReplaceInfo> GetAllConfigDataSoulSuhunMaterialReplaceInfo();

	IEnumerable GetAllConfigDataSoulSuhunMaterialReplaceInfoEx();

	ConfigDataSoulSuhunSlimModeInfo GetConfigDataSoulSuhunSlimModeInfo(int p1);

	Dictionary<int, ConfigDataSoulSuhunSlimModeInfo> GetAllConfigDataSoulSuhunSlimModeInfo();

	IEnumerable GetAllConfigDataSoulSuhunSlimModeInfoEx();

	ConfigDataSoulSuitInfo GetConfigDataSoulSuitInfo(int p1);

	Dictionary<int, ConfigDataSoulSuitInfo> GetAllConfigDataSoulSuitInfo();

	IEnumerable GetAllConfigDataSoulSuitInfoEx();

	ConfigDataSoulSuitListInfo GetConfigDataSoulSuitListInfo(int p1);

	Dictionary<int, ConfigDataSoulSuitListInfo> GetAllConfigDataSoulSuitListInfo();

	IEnumerable GetAllConfigDataSoulSuitListInfoEx();

	ConfigDataSoulTypeInfo GetConfigDataSoulTypeInfo(int p1);

	Dictionary<int, ConfigDataSoulTypeInfo> GetAllConfigDataSoulTypeInfo();

	IEnumerable GetAllConfigDataSoulTypeInfoEx();

	ConfigDataSoundEffect GetConfigDataSoundEffect(int p1);

	Dictionary<int, ConfigDataSoundEffect> GetAllConfigDataSoundEffect();

	IEnumerable GetAllConfigDataSoundEffectEx();

	ConfigDataSouShenAchieveInfo GetConfigDataSouShenAchieveInfo(int p1);

	Dictionary<int, ConfigDataSouShenAchieveInfo> GetAllConfigDataSouShenAchieveInfo();

	IEnumerable GetAllConfigDataSouShenAchieveInfoEx();

	ConfigDataSouShenAchieveRarityTypeInfo GetConfigDataSouShenAchieveRarityTypeInfo(int p1);

	Dictionary<int, ConfigDataSouShenAchieveRarityTypeInfo> GetAllConfigDataSouShenAchieveRarityTypeInfo();

	IEnumerable GetAllConfigDataSouShenAchieveRarityTypeInfoEx();

	ConfigDataSouShenAchieveTypeInfo GetConfigDataSouShenAchieveTypeInfo(int p1);

	Dictionary<int, ConfigDataSouShenAchieveTypeInfo> GetAllConfigDataSouShenAchieveTypeInfo();

	IEnumerable GetAllConfigDataSouShenAchieveTypeInfoEx();

	ConfigDataSouShenAchieveTypeRewardInfo GetConfigDataSouShenAchieveTypeRewardInfo(int p1);

	Dictionary<int, ConfigDataSouShenAchieveTypeRewardInfo> GetAllConfigDataSouShenAchieveTypeRewardInfo();

	IEnumerable GetAllConfigDataSouShenAchieveTypeRewardInfoEx();

	ConfigDataSouShenActiveCondInfo GetConfigDataSouShenActiveCondInfo(int p1);

	Dictionary<int, ConfigDataSouShenActiveCondInfo> GetAllConfigDataSouShenActiveCondInfo();

	IEnumerable GetAllConfigDataSouShenActiveCondInfoEx();

	ConfigDataSouShenActiveTaskRewardInfo GetConfigDataSouShenActiveTaskRewardInfo(int p1);

	Dictionary<int, ConfigDataSouShenActiveTaskRewardInfo> GetAllConfigDataSouShenActiveTaskRewardInfo();

	IEnumerable GetAllConfigDataSouShenActiveTaskRewardInfoEx();

	ConfigDataSouShenAreaPlaceInfo GetConfigDataSouShenAreaPlaceInfo(int p1);

	Dictionary<int, ConfigDataSouShenAreaPlaceInfo> GetAllConfigDataSouShenAreaPlaceInfo();

	IEnumerable GetAllConfigDataSouShenAreaPlaceInfoEx();

	ConfigDataSouShenBattlePlayerCardActionInfo GetConfigDataSouShenBattlePlayerCardActionInfo(int p1);

	Dictionary<int, ConfigDataSouShenBattlePlayerCardActionInfo> GetAllConfigDataSouShenBattlePlayerCardActionInfo();

	IEnumerable GetAllConfigDataSouShenBattlePlayerCardActionInfoEx();

	ConfigDataSouShenBossChallengeInfo GetConfigDataSouShenBossChallengeInfo(int p1);

	Dictionary<int, ConfigDataSouShenBossChallengeInfo> GetAllConfigDataSouShenBossChallengeInfo();

	IEnumerable GetAllConfigDataSouShenBossChallengeInfoEx();

	ConfigDataSouShenBufInfo GetConfigDataSouShenBufInfo(int p1);

	Dictionary<int, ConfigDataSouShenBufInfo> GetAllConfigDataSouShenBufInfo();

	IEnumerable GetAllConfigDataSouShenBufInfoEx();

	ConfigDataSouShenCardCustomBuf GetConfigDataSouShenCardCustomBuf(int p1);

	Dictionary<int, ConfigDataSouShenCardCustomBuf> GetAllConfigDataSouShenCardCustomBuf();

	IEnumerable GetAllConfigDataSouShenCardCustomBufEx();

	ConfigDataSouShenCardGameRuleInfo GetConfigDataSouShenCardGameRuleInfo(int p1);

	Dictionary<int, ConfigDataSouShenCardGameRuleInfo> GetAllConfigDataSouShenCardGameRuleInfo();

	IEnumerable GetAllConfigDataSouShenCardGameRuleInfoEx();

	ConfigDataSouShenCardInfo GetConfigDataSouShenCardInfo(int p1);

	Dictionary<int, ConfigDataSouShenCardInfo> GetAllConfigDataSouShenCardInfo();

	IEnumerable GetAllConfigDataSouShenCardInfoEx();

	ConfigDataSouShenCardMixInfo GetConfigDataSouShenCardMixInfo(int p1);

	Dictionary<int, ConfigDataSouShenCardMixInfo> GetAllConfigDataSouShenCardMixInfo();

	IEnumerable GetAllConfigDataSouShenCardMixInfoEx();

	ConfigDataSouShenCardPoolInfo GetConfigDataSouShenCardPoolInfo(int p1);

	Dictionary<int, ConfigDataSouShenCardPoolInfo> GetAllConfigDataSouShenCardPoolInfo();

	IEnumerable GetAllConfigDataSouShenCardPoolInfoEx();

	ConfigDataSouShenCareerCardPoolInfo GetConfigDataSouShenCareerCardPoolInfo(int p1);

	Dictionary<int, ConfigDataSouShenCareerCardPoolInfo> GetAllConfigDataSouShenCareerCardPoolInfo();

	IEnumerable GetAllConfigDataSouShenCareerCardPoolInfoEx();

	ConfigDataSouShenCharacterCardInfo GetConfigDataSouShenCharacterCardInfo(int p1);

	Dictionary<int, ConfigDataSouShenCharacterCardInfo> GetAllConfigDataSouShenCharacterCardInfo();

	IEnumerable GetAllConfigDataSouShenCharacterCardInfoEx();

	ConfigDataSouShenCharCardPropertiesTemplate GetConfigDataSouShenCharCardPropertiesTemplate(int p1);

	Dictionary<int, ConfigDataSouShenCharCardPropertiesTemplate> GetAllConfigDataSouShenCharCardPropertiesTemplate();

	IEnumerable GetAllConfigDataSouShenCharCardPropertiesTemplateEx();

	ConfigDataSouShenConstInfo GetConfigDataSouShenConstInfo(int p1);

	Dictionary<int, ConfigDataSouShenConstInfo> GetAllConfigDataSouShenConstInfo();

	IEnumerable GetAllConfigDataSouShenConstInfoEx();

	ConfigDataSouShenEffectInfo GetConfigDataSouShenEffectInfo(int p1);

	Dictionary<int, ConfigDataSouShenEffectInfo> GetAllConfigDataSouShenEffectInfo();

	IEnumerable GetAllConfigDataSouShenEffectInfoEx();

	ConfigDataSouShenExploreAreaInfo GetConfigDataSouShenExploreAreaInfo(int p1);

	Dictionary<int, ConfigDataSouShenExploreAreaInfo> GetAllConfigDataSouShenExploreAreaInfo();

	IEnumerable GetAllConfigDataSouShenExploreAreaInfoEx();

	ConfigDataSouShenExploreEventInfo GetConfigDataSouShenExploreEventInfo(int p1);

	Dictionary<int, ConfigDataSouShenExploreEventInfo> GetAllConfigDataSouShenExploreEventInfo();

	IEnumerable GetAllConfigDataSouShenExploreEventInfoEx();

	ConfigDataSouShenFengYaoLuInfo GetConfigDataSouShenFengYaoLuInfo(int p1);

	Dictionary<int, ConfigDataSouShenFengYaoLuInfo> GetAllConfigDataSouShenFengYaoLuInfo();

	IEnumerable GetAllConfigDataSouShenFengYaoLuInfoEx();

	ConfigDataSouShenGuildHallMonsterRefinerInfo GetConfigDataSouShenGuildHallMonsterRefinerInfo(int p1);

	Dictionary<int, ConfigDataSouShenGuildHallMonsterRefinerInfo> GetAllConfigDataSouShenGuildHallMonsterRefinerInfo();

	IEnumerable GetAllConfigDataSouShenGuildHallMonsterRefinerInfoEx();

	ConfigDataSouShenMissionRefinerInfo GetConfigDataSouShenMissionRefinerInfo(int p1);

	Dictionary<int, ConfigDataSouShenMissionRefinerInfo> GetAllConfigDataSouShenMissionRefinerInfo();

	IEnumerable GetAllConfigDataSouShenMissionRefinerInfoEx();

	ConfigDataSouShenMonsterCardInfo GetConfigDataSouShenMonsterCardInfo(int p1);

	Dictionary<int, ConfigDataSouShenMonsterCardInfo> GetAllConfigDataSouShenMonsterCardInfo();

	IEnumerable GetAllConfigDataSouShenMonsterCardInfoEx();

	ConfigDataSouShenMonsterRefinerInfo GetConfigDataSouShenMonsterRefinerInfo(int p1);

	Dictionary<int, ConfigDataSouShenMonsterRefinerInfo> GetAllConfigDataSouShenMonsterRefinerInfo();

	IEnumerable GetAllConfigDataSouShenMonsterRefinerInfoEx();

	ConfigDataSouShenMonsterRefinerNPCInfo GetConfigDataSouShenMonsterRefinerNPCInfo(int p1);

	Dictionary<int, ConfigDataSouShenMonsterRefinerNPCInfo> GetAllConfigDataSouShenMonsterRefinerNPCInfo();

	IEnumerable GetAllConfigDataSouShenMonsterRefinerNPCInfoEx();

	ConfigDataSouShenNPCCardGroupCharInfo GetConfigDataSouShenNPCCardGroupCharInfo(int p1);

	Dictionary<int, ConfigDataSouShenNPCCardGroupCharInfo> GetAllConfigDataSouShenNPCCardGroupCharInfo();

	IEnumerable GetAllConfigDataSouShenNPCCardGroupCharInfoEx();

	ConfigDataSouShenNPCCardGroupInfo GetConfigDataSouShenNPCCardGroupInfo(int p1);

	Dictionary<int, ConfigDataSouShenNPCCardGroupInfo> GetAllConfigDataSouShenNPCCardGroupInfo();

	IEnumerable GetAllConfigDataSouShenNPCCardGroupInfoEx();

	ConfigDataSouShenOriginalCardPoolInfo GetConfigDataSouShenOriginalCardPoolInfo(int p1);

	Dictionary<int, ConfigDataSouShenOriginalCardPoolInfo> GetAllConfigDataSouShenOriginalCardPoolInfo();

	IEnumerable GetAllConfigDataSouShenOriginalCardPoolInfoEx();

	ConfigDataSouShenPVPAlterEffectInfo GetConfigDataSouShenPVPAlterEffectInfo(int p1);

	Dictionary<int, ConfigDataSouShenPVPAlterEffectInfo> GetAllConfigDataSouShenPVPAlterEffectInfo();

	IEnumerable GetAllConfigDataSouShenPVPAlterEffectInfoEx();

	ConfigDataSouShenPVPConstInfo GetConfigDataSouShenPVPConstInfo(int p1);

	Dictionary<int, ConfigDataSouShenPVPConstInfo> GetAllConfigDataSouShenPVPConstInfo();

	IEnumerable GetAllConfigDataSouShenPVPConstInfoEx();

	ConfigDataSouShenQuestInfo GetConfigDataSouShenQuestInfo(int p1);

	Dictionary<int, ConfigDataSouShenQuestInfo> GetAllConfigDataSouShenQuestInfo();

	IEnumerable GetAllConfigDataSouShenQuestInfoEx();

	ConfigDataSouShenSelectCardPoolGroupInfo GetConfigDataSouShenSelectCardPoolGroupInfo(int p1);

	Dictionary<int, ConfigDataSouShenSelectCardPoolGroupInfo> GetAllConfigDataSouShenSelectCardPoolGroupInfo();

	IEnumerable GetAllConfigDataSouShenSelectCardPoolGroupInfoEx();

	ConfigDataSouShenSelectCardPoolInfo GetConfigDataSouShenSelectCardPoolInfo(int p1);

	Dictionary<int, ConfigDataSouShenSelectCardPoolInfo> GetAllConfigDataSouShenSelectCardPoolInfo();

	IEnumerable GetAllConfigDataSouShenSelectCardPoolInfoEx();

	ConfigDataSouShenSelectCardPoolItemInfo GetConfigDataSouShenSelectCardPoolItemInfo(int p1);

	Dictionary<int, ConfigDataSouShenSelectCardPoolItemInfo> GetAllConfigDataSouShenSelectCardPoolItemInfo();

	IEnumerable GetAllConfigDataSouShenSelectCardPoolItemInfoEx();

	ConfigDataSouShenSpellCardInfo GetConfigDataSouShenSpellCardInfo(int p1);

	Dictionary<int, ConfigDataSouShenSpellCardInfo> GetAllConfigDataSouShenSpellCardInfo();

	IEnumerable GetAllConfigDataSouShenSpellCardInfoEx();

	ConfigDataSouShenStoreSweepInfo GetConfigDataSouShenStoreSweepInfo(int p1);

	Dictionary<int, ConfigDataSouShenStoreSweepInfo> GetAllConfigDataSouShenStoreSweepInfo();

	IEnumerable GetAllConfigDataSouShenStoreSweepInfoEx();

	ConfigDataSouShenTagDesc GetConfigDataSouShenTagDesc(int p1);

	Dictionary<int, ConfigDataSouShenTagDesc> GetAllConfigDataSouShenTagDesc();

	IEnumerable GetAllConfigDataSouShenTagDescEx();

	ConfigDataSouShenTriggerCondInfo GetConfigDataSouShenTriggerCondInfo(int p1);

	Dictionary<int, ConfigDataSouShenTriggerCondInfo> GetAllConfigDataSouShenTriggerCondInfo();

	IEnumerable GetAllConfigDataSouShenTriggerCondInfoEx();

	ConfigDataSpineInfo GetConfigDataSpineInfo(int p1);

	Dictionary<int, ConfigDataSpineInfo> GetAllConfigDataSpineInfo();

	IEnumerable GetAllConfigDataSpineInfoEx();

	ConfigDataSpinePerformanceInfo GetConfigDataSpinePerformanceInfo(int p1);

	Dictionary<int, ConfigDataSpinePerformanceInfo> GetAllConfigDataSpinePerformanceInfo();

	IEnumerable GetAllConfigDataSpinePerformanceInfoEx();

	ConfigDataSpiritLightInfo GetConfigDataSpiritLightInfo(int p1);

	Dictionary<int, ConfigDataSpiritLightInfo> GetAllConfigDataSpiritLightInfo();

	IEnumerable GetAllConfigDataSpiritLightInfoEx();

	ConfigDataSpiritLightLevelInfo GetConfigDataSpiritLightLevelInfo(int p1);

	Dictionary<int, ConfigDataSpiritLightLevelInfo> GetAllConfigDataSpiritLightLevelInfo();

	IEnumerable GetAllConfigDataSpiritLightLevelInfoEx();

	ConfigDataSpringFestivalInfo GetConfigDataSpringFestivalInfo(int p1);

	Dictionary<int, ConfigDataSpringFestivalInfo> GetAllConfigDataSpringFestivalInfo();

	IEnumerable GetAllConfigDataSpringFestivalInfoEx();

	ConfigDataSpringFestivalLionDanceInfo GetConfigDataSpringFestivalLionDanceInfo(int p1);

	Dictionary<int, ConfigDataSpringFestivalLionDanceInfo> GetAllConfigDataSpringFestivalLionDanceInfo();

	IEnumerable GetAllConfigDataSpringFestivalLionDanceInfoEx();

	ConfigDataSpringFestivalMakeMoneyInfo GetConfigDataSpringFestivalMakeMoneyInfo(int p1);

	Dictionary<int, ConfigDataSpringFestivalMakeMoneyInfo> GetAllConfigDataSpringFestivalMakeMoneyInfo();

	IEnumerable GetAllConfigDataSpringFestivalMakeMoneyInfoEx();

	ConfigDataSpringFestivalMisson GetConfigDataSpringFestivalMisson(int p1);

	Dictionary<int, ConfigDataSpringFestivalMisson> GetAllConfigDataSpringFestivalMisson();

	IEnumerable GetAllConfigDataSpringFestivalMissonEx();

	ConfigDataSpringFestivalPrayer GetConfigDataSpringFestivalPrayer(int p1);

	Dictionary<int, ConfigDataSpringFestivalPrayer> GetAllConfigDataSpringFestivalPrayer();

	IEnumerable GetAllConfigDataSpringFestivalPrayerEx();

	ConfigDataStarCrystalCondense GetConfigDataStarCrystalCondense(int p1);

	Dictionary<int, ConfigDataStarCrystalCondense> GetAllConfigDataStarCrystalCondense();

	IEnumerable GetAllConfigDataStarCrystalCondenseEx();

	ConfigDataStarCrystalReforgeInfo GetConfigDataStarCrystalReforgeInfo(int p1);

	Dictionary<int, ConfigDataStarCrystalReforgeInfo> GetAllConfigDataStarCrystalReforgeInfo();

	IEnumerable GetAllConfigDataStarCrystalReforgeInfoEx();

	ConfigDataStarStepTemplateInfo GetConfigDataStarStepTemplateInfo(int p1);

	Dictionary<int, ConfigDataStarStepTemplateInfo> GetAllConfigDataStarStepTemplateInfo();

	IEnumerable GetAllConfigDataStarStepTemplateInfoEx();

	ConfigDataStarUpExtInfo GetConfigDataStarUpExtInfo(int p1);

	Dictionary<int, ConfigDataStarUpExtInfo> GetAllConfigDataStarUpExtInfo();

	IEnumerable GetAllConfigDataStarUpExtInfoEx();

	ConfigDataStaticActorPoolInfo GetConfigDataStaticActorPoolInfo(int p1);

	Dictionary<int, ConfigDataStaticActorPoolInfo> GetAllConfigDataStaticActorPoolInfo();

	IEnumerable GetAllConfigDataStaticActorPoolInfoEx();

	ConfigDataStoreCatConsts GetConfigDataStoreCatConsts(int p1);

	Dictionary<int, ConfigDataStoreCatConsts> GetAllConfigDataStoreCatConsts();

	IEnumerable GetAllConfigDataStoreCatConstsEx();

	ConfigDataStoreCatDialogs GetConfigDataStoreCatDialogs(int p1);

	Dictionary<int, ConfigDataStoreCatDialogs> GetAllConfigDataStoreCatDialogs();

	IEnumerable GetAllConfigDataStoreCatDialogsEx();

	ConfigDataStoreInfo GetConfigDataStoreInfo(int p1);

	Dictionary<int, ConfigDataStoreInfo> GetAllConfigDataStoreInfo();

	IEnumerable GetAllConfigDataStoreInfoEx();

	ConfigDataStoreSweepInfo GetConfigDataStoreSweepInfo(int p1);

	Dictionary<int, ConfigDataStoreSweepInfo> GetAllConfigDataStoreSweepInfo();

	IEnumerable GetAllConfigDataStoreSweepInfoEx();

	ConfigDataStorySumCatalogInfo GetConfigDataStorySumCatalogInfo(int p1);

	Dictionary<int, ConfigDataStorySumCatalogInfo> GetAllConfigDataStorySumCatalogInfo();

	IEnumerable GetAllConfigDataStorySumCatalogInfoEx();

	ConfigDataStorySumEntryInfo GetConfigDataStorySumEntryInfo(int p1);

	Dictionary<int, ConfigDataStorySumEntryInfo> GetAllConfigDataStorySumEntryInfo();

	IEnumerable GetAllConfigDataStorySumEntryInfoEx();

	ConfigDataStorySumItemInfo GetConfigDataStorySumItemInfo(int p1);

	Dictionary<int, ConfigDataStorySumItemInfo> GetAllConfigDataStorySumItemInfo();

	IEnumerable GetAllConfigDataStorySumItemInfoEx();

	ConfigDataStrangeMazeInfo GetConfigDataStrangeMazeInfo(int p1);

	Dictionary<int, ConfigDataStrangeMazeInfo> GetAllConfigDataStrangeMazeInfo();

	IEnumerable GetAllConfigDataStrangeMazeInfoEx();

	ConfigDataStrategyContent GetConfigDataStrategyContent(int p1);

	Dictionary<int, ConfigDataStrategyContent> GetAllConfigDataStrategyContent();

	IEnumerable GetAllConfigDataStrategyContentEx();

	ConfigDataStrategyInfo GetConfigDataStrategyInfo(int p1);

	Dictionary<int, ConfigDataStrategyInfo> GetAllConfigDataStrategyInfo();

	IEnumerable GetAllConfigDataStrategyInfoEx();

	ConfigDataStringTable GetConfigDataStringTable(int p1);

	Dictionary<int, ConfigDataStringTable> GetAllConfigDataStringTable();

	IEnumerable GetAllConfigDataStringTableEx();

	ConfigDataSwordCompetitionBattleInfo GetConfigDataSwordCompetitionBattleInfo(int p1);

	Dictionary<int, ConfigDataSwordCompetitionBattleInfo> GetAllConfigDataSwordCompetitionBattleInfo();

	IEnumerable GetAllConfigDataSwordCompetitionBattleInfoEx();

	ConfigDataSwordCompetitionChapterInfo GetConfigDataSwordCompetitionChapterInfo(int p1);

	Dictionary<int, ConfigDataSwordCompetitionChapterInfo> GetAllConfigDataSwordCompetitionChapterInfo();

	IEnumerable GetAllConfigDataSwordCompetitionChapterInfoEx();

	ConfigDataSwordCompetitionCharacterInfo GetConfigDataSwordCompetitionCharacterInfo(int p1);

	Dictionary<int, ConfigDataSwordCompetitionCharacterInfo> GetAllConfigDataSwordCompetitionCharacterInfo();

	IEnumerable GetAllConfigDataSwordCompetitionCharacterInfoEx();

	ConfigDataSwordCompetitionPointInfo GetConfigDataSwordCompetitionPointInfo(int p1);

	Dictionary<int, ConfigDataSwordCompetitionPointInfo> GetAllConfigDataSwordCompetitionPointInfo();

	IEnumerable GetAllConfigDataSwordCompetitionPointInfoEx();

	ConfigDataSystemMessage GetConfigDataSystemMessage(int p1);

	Dictionary<int, ConfigDataSystemMessage> GetAllConfigDataSystemMessage();

	IEnumerable GetAllConfigDataSystemMessageEx();

	ConfigDataSystemPushInfo GetConfigDataSystemPushInfo(int p1);

	Dictionary<int, ConfigDataSystemPushInfo> GetAllConfigDataSystemPushInfo();

	IEnumerable GetAllConfigDataSystemPushInfoEx();

	ConfigDataTaiWuLinkageMapClientInfo GetConfigDataTaiWuLinkageMapClientInfo(int p1);

	Dictionary<int, ConfigDataTaiWuLinkageMapClientInfo> GetAllConfigDataTaiWuLinkageMapClientInfo();

	IEnumerable GetAllConfigDataTaiWuLinkageMapClientInfoEx();

	ConfigDataTaiWuLinkageMapEffectClientInfo GetConfigDataTaiWuLinkageMapEffectClientInfo(int p1);

	Dictionary<int, ConfigDataTaiWuLinkageMapEffectClientInfo> GetAllConfigDataTaiWuLinkageMapEffectClientInfo();

	IEnumerable GetAllConfigDataTaiWuLinkageMapEffectClientInfoEx();

	ConfigDataTaiWuUnrealSeaClientInfo GetConfigDataTaiWuUnrealSeaClientInfo(int p1);

	Dictionary<int, ConfigDataTaiWuUnrealSeaClientInfo> GetAllConfigDataTaiWuUnrealSeaClientInfo();

	IEnumerable GetAllConfigDataTaiWuUnrealSeaClientInfoEx();

	ConfigDataTaiWuUnrealSeaNodeClientInfo GetConfigDataTaiWuUnrealSeaNodeClientInfo(int p1);

	Dictionary<int, ConfigDataTaiWuUnrealSeaNodeClientInfo> GetAllConfigDataTaiWuUnrealSeaNodeClientInfo();

	IEnumerable GetAllConfigDataTaiWuUnrealSeaNodeClientInfoEx();

	ConfigDataTaiWuXiShuaiBattleConstInfo GetConfigDataTaiWuXiShuaiBattleConstInfo(int p1);

	Dictionary<int, ConfigDataTaiWuXiShuaiBattleConstInfo> GetAllConfigDataTaiWuXiShuaiBattleConstInfo();

	IEnumerable GetAllConfigDataTaiWuXiShuaiBattleConstInfoEx();

	ConfigDataTaiWuXiShuaiBattleInfo GetConfigDataTaiWuXiShuaiBattleInfo(int p1);

	Dictionary<int, ConfigDataTaiWuXiShuaiBattleInfo> GetAllConfigDataTaiWuXiShuaiBattleInfo();

	IEnumerable GetAllConfigDataTaiWuXiShuaiBattleInfoEx();

	ConfigDataTaiWuXiShuaiBattleSkillInfo GetConfigDataTaiWuXiShuaiBattleSkillInfo(int p1);

	Dictionary<int, ConfigDataTaiWuXiShuaiBattleSkillInfo> GetAllConfigDataTaiWuXiShuaiBattleSkillInfo();

	IEnumerable GetAllConfigDataTaiWuXiShuaiBattleSkillInfoEx();

	ConfigDataTaiWuXiShuaiCaptureSingInfo GetConfigDataTaiWuXiShuaiCaptureSingInfo(int p1);

	Dictionary<int, ConfigDataTaiWuXiShuaiCaptureSingInfo> GetAllConfigDataTaiWuXiShuaiCaptureSingInfo();

	IEnumerable GetAllConfigDataTaiWuXiShuaiCaptureSingInfoEx();

	ConfigDataTaiWuXiShuaiCatchNodeInfo GetConfigDataTaiWuXiShuaiCatchNodeInfo(int p1);

	Dictionary<int, ConfigDataTaiWuXiShuaiCatchNodeInfo> GetAllConfigDataTaiWuXiShuaiCatchNodeInfo();

	IEnumerable GetAllConfigDataTaiWuXiShuaiCatchNodeInfoEx();

	ConfigDataTaiWuXiShuaiCatchPointInfo GetConfigDataTaiWuXiShuaiCatchPointInfo(int p1);

	Dictionary<int, ConfigDataTaiWuXiShuaiCatchPointInfo> GetAllConfigDataTaiWuXiShuaiCatchPointInfo();

	IEnumerable GetAllConfigDataTaiWuXiShuaiCatchPointInfoEx();

	ConfigDataTaiWuXiShuaiCricketNormalColorInfo GetConfigDataTaiWuXiShuaiCricketNormalColorInfo(int p1);

	Dictionary<int, ConfigDataTaiWuXiShuaiCricketNormalColorInfo> GetAllConfigDataTaiWuXiShuaiCricketNormalColorInfo();

	IEnumerable GetAllConfigDataTaiWuXiShuaiCricketNormalColorInfoEx();

	ConfigDataTaiWuXiShuaiCricketPartInfo GetConfigDataTaiWuXiShuaiCricketPartInfo(int p1);

	Dictionary<int, ConfigDataTaiWuXiShuaiCricketPartInfo> GetAllConfigDataTaiWuXiShuaiCricketPartInfo();

	IEnumerable GetAllConfigDataTaiWuXiShuaiCricketPartInfoEx();

	ConfigDataTaiWuXiShuaiEntryInfo GetConfigDataTaiWuXiShuaiEntryInfo(int p1);

	Dictionary<int, ConfigDataTaiWuXiShuaiEntryInfo> GetAllConfigDataTaiWuXiShuaiEntryInfo();

	IEnumerable GetAllConfigDataTaiWuXiShuaiEntryInfoEx();

	ConfigDataTaiWuXiShuaiIdentifyInfo GetConfigDataTaiWuXiShuaiIdentifyInfo(int p1);

	Dictionary<int, ConfigDataTaiWuXiShuaiIdentifyInfo> GetAllConfigDataTaiWuXiShuaiIdentifyInfo();

	IEnumerable GetAllConfigDataTaiWuXiShuaiIdentifyInfoEx();

	ConfigDataTaiWuXiShuaiIGradeInfo GetConfigDataTaiWuXiShuaiIGradeInfo(int p1);

	Dictionary<int, ConfigDataTaiWuXiShuaiIGradeInfo> GetAllConfigDataTaiWuXiShuaiIGradeInfo();

	IEnumerable GetAllConfigDataTaiWuXiShuaiIGradeInfoEx();

	ConfigDataTaiWuXiShuaiMapInfo GetConfigDataTaiWuXiShuaiMapInfo(int p1);

	Dictionary<int, ConfigDataTaiWuXiShuaiMapInfo> GetAllConfigDataTaiWuXiShuaiMapInfo();

	IEnumerable GetAllConfigDataTaiWuXiShuaiMapInfoEx();

	ConfigDataTaiWuXiShuaiMasterNodeInfo GetConfigDataTaiWuXiShuaiMasterNodeInfo(int p1);

	Dictionary<int, ConfigDataTaiWuXiShuaiMasterNodeInfo> GetAllConfigDataTaiWuXiShuaiMasterNodeInfo();

	IEnumerable GetAllConfigDataTaiWuXiShuaiMasterNodeInfoEx();

	ConfigDataTaiWuXiShuaiNodeInfo GetConfigDataTaiWuXiShuaiNodeInfo(int p1);

	Dictionary<int, ConfigDataTaiWuXiShuaiNodeInfo> GetAllConfigDataTaiWuXiShuaiNodeInfo();

	IEnumerable GetAllConfigDataTaiWuXiShuaiNodeInfoEx();

	ConfigDataTaiWuXiShuaiRareCricketInfo GetConfigDataTaiWuXiShuaiRareCricketInfo(int p1);

	Dictionary<int, ConfigDataTaiWuXiShuaiRareCricketInfo> GetAllConfigDataTaiWuXiShuaiRareCricketInfo();

	IEnumerable GetAllConfigDataTaiWuXiShuaiRareCricketInfoEx();

	ConfigDataTaiWuXiShuaiToolInfo GetConfigDataTaiWuXiShuaiToolInfo(int p1);

	Dictionary<int, ConfigDataTaiWuXiShuaiToolInfo> GetAllConfigDataTaiWuXiShuaiToolInfo();

	IEnumerable GetAllConfigDataTaiWuXiShuaiToolInfoEx();

	ConfigDataTaiWuXiShuaiTreasureNodeInfo GetConfigDataTaiWuXiShuaiTreasureNodeInfo(int p1);

	Dictionary<int, ConfigDataTaiWuXiShuaiTreasureNodeInfo> GetAllConfigDataTaiWuXiShuaiTreasureNodeInfo();

	IEnumerable GetAllConfigDataTaiWuXiShuaiTreasureNodeInfoEx();

	ConfigDataTaiWuXiShuaiTrueColorCricketInfo GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(int p1);

	Dictionary<int, ConfigDataTaiWuXiShuaiTrueColorCricketInfo> GetAllConfigDataTaiWuXiShuaiTrueColorCricketInfo();

	IEnumerable GetAllConfigDataTaiWuXiShuaiTrueColorCricketInfoEx();

	ConfigDataTalismanEffectInfo GetConfigDataTalismanEffectInfo(int p1);

	Dictionary<int, ConfigDataTalismanEffectInfo> GetAllConfigDataTalismanEffectInfo();

	IEnumerable GetAllConfigDataTalismanEffectInfoEx();

	ConfigDataTearlessGateAssistGroupInfo GetConfigDataTearlessGateAssistGroupInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateAssistGroupInfo> GetAllConfigDataTearlessGateAssistGroupInfo();

	IEnumerable GetAllConfigDataTearlessGateAssistGroupInfoEx();

	ConfigDataTearlessGateBattleEventInfo GetConfigDataTearlessGateBattleEventInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateBattleEventInfo> GetAllConfigDataTearlessGateBattleEventInfo();

	IEnumerable GetAllConfigDataTearlessGateBattleEventInfoEx();

	ConfigDataTearlessGateBattleGridHpRuleInfo GetConfigDataTearlessGateBattleGridHpRuleInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateBattleGridHpRuleInfo> GetAllConfigDataTearlessGateBattleGridHpRuleInfo();

	IEnumerable GetAllConfigDataTearlessGateBattleGridHpRuleInfoEx();

	ConfigDataTearlessGateChainEventInfo GetConfigDataTearlessGateChainEventInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateChainEventInfo> GetAllConfigDataTearlessGateChainEventInfo();

	IEnumerable GetAllConfigDataTearlessGateChainEventInfoEx();

	ConfigDataTearlessGateChangeItemRarityPoolInfo GetConfigDataTearlessGateChangeItemRarityPoolInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateChangeItemRarityPoolInfo> GetAllConfigDataTearlessGateChangeItemRarityPoolInfo();

	IEnumerable GetAllConfigDataTearlessGateChangeItemRarityPoolInfoEx();

	ConfigDataTearlessGateChooseEventInfo GetConfigDataTearlessGateChooseEventInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateChooseEventInfo> GetAllConfigDataTearlessGateChooseEventInfo();

	IEnumerable GetAllConfigDataTearlessGateChooseEventInfoEx();

	ConfigDataTearlessGateCollectionBasicInfo GetConfigDataTearlessGateCollectionBasicInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateCollectionBasicInfo> GetAllConfigDataTearlessGateCollectionBasicInfo();

	IEnumerable GetAllConfigDataTearlessGateCollectionBasicInfoEx();

	ConfigDataTearlessGateCollectionGroup GetConfigDataTearlessGateCollectionGroup(int p1);

	Dictionary<int, ConfigDataTearlessGateCollectionGroup> GetAllConfigDataTearlessGateCollectionGroup();

	IEnumerable GetAllConfigDataTearlessGateCollectionGroupEx();

	ConfigDataTearlessGateCollectionItem GetConfigDataTearlessGateCollectionItem(int p1);

	Dictionary<int, ConfigDataTearlessGateCollectionItem> GetAllConfigDataTearlessGateCollectionItem();

	IEnumerable GetAllConfigDataTearlessGateCollectionItemEx();

	ConfigDataTearlessGateCollectionSeries GetConfigDataTearlessGateCollectionSeries(int p1);

	Dictionary<int, ConfigDataTearlessGateCollectionSeries> GetAllConfigDataTearlessGateCollectionSeries();

	IEnumerable GetAllConfigDataTearlessGateCollectionSeriesEx();

	ConfigDataTearlessGateCondInfo GetConfigDataTearlessGateCondInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateCondInfo> GetAllConfigDataTearlessGateCondInfo();

	IEnumerable GetAllConfigDataTearlessGateCondInfoEx();

	ConfigDataTearlessGateDamageInfo GetConfigDataTearlessGateDamageInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateDamageInfo> GetAllConfigDataTearlessGateDamageInfo();

	IEnumerable GetAllConfigDataTearlessGateDamageInfoEx();

	ConfigDataTearlessGateDestinationEventInfo GetConfigDataTearlessGateDestinationEventInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateDestinationEventInfo> GetAllConfigDataTearlessGateDestinationEventInfo();

	IEnumerable GetAllConfigDataTearlessGateDestinationEventInfoEx();

	ConfigDataTearlessGateEffectInfo GetConfigDataTearlessGateEffectInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateEffectInfo> GetAllConfigDataTearlessGateEffectInfo();

	IEnumerable GetAllConfigDataTearlessGateEffectInfoEx();

	ConfigDataTearlessGateEventInfo GetConfigDataTearlessGateEventInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateEventInfo> GetAllConfigDataTearlessGateEventInfo();

	IEnumerable GetAllConfigDataTearlessGateEventInfoEx();

	ConfigDataTearlessGateFaBaoFacultyInfo GetConfigDataTearlessGateFaBaoFacultyInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateFaBaoFacultyInfo> GetAllConfigDataTearlessGateFaBaoFacultyInfo();

	IEnumerable GetAllConfigDataTearlessGateFaBaoFacultyInfoEx();

	ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo GetConfigDataTearlessGateFaBaoFacultyMissionEffectInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo> GetAllConfigDataTearlessGateFaBaoFacultyMissionEffectInfo();

	IEnumerable GetAllConfigDataTearlessGateFaBaoFacultyMissionEffectInfoEx();

	ConfigDataTearlessGateFaBaoFacultyTotalLevelEffectInfo GetConfigDataTearlessGateFaBaoFacultyTotalLevelEffectInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateFaBaoFacultyTotalLevelEffectInfo> GetAllConfigDataTearlessGateFaBaoFacultyTotalLevelEffectInfo();

	IEnumerable GetAllConfigDataTearlessGateFaBaoFacultyTotalLevelEffectInfoEx();

	ConfigDataTearlessGateFaBaoLevelEffectInfo GetConfigDataTearlessGateFaBaoLevelEffectInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateFaBaoLevelEffectInfo> GetAllConfigDataTearlessGateFaBaoLevelEffectInfo();

	IEnumerable GetAllConfigDataTearlessGateFaBaoLevelEffectInfoEx();

	ConfigDataTearlessGateFacultyEffectInfo GetConfigDataTearlessGateFacultyEffectInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateFacultyEffectInfo> GetAllConfigDataTearlessGateFacultyEffectInfo();

	IEnumerable GetAllConfigDataTearlessGateFacultyEffectInfoEx();

	ConfigDataTearlessGateFacultyInfo GetConfigDataTearlessGateFacultyInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateFacultyInfo> GetAllConfigDataTearlessGateFacultyInfo();

	IEnumerable GetAllConfigDataTearlessGateFacultyInfoEx();

	ConfigDataTearlessGateFacultyLevelInfo GetConfigDataTearlessGateFacultyLevelInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateFacultyLevelInfo> GetAllConfigDataTearlessGateFacultyLevelInfo();

	IEnumerable GetAllConfigDataTearlessGateFacultyLevelInfoEx();

	ConfigDataTearlessGateFatigueCostRuleInfo GetConfigDataTearlessGateFatigueCostRuleInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateFatigueCostRuleInfo> GetAllConfigDataTearlessGateFatigueCostRuleInfo();

	IEnumerable GetAllConfigDataTearlessGateFatigueCostRuleInfoEx();

	ConfigDataTearlessGateFatigueRuleInfo GetConfigDataTearlessGateFatigueRuleInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateFatigueRuleInfo> GetAllConfigDataTearlessGateFatigueRuleInfo();

	IEnumerable GetAllConfigDataTearlessGateFatigueRuleInfoEx();

	ConfigDataTearlessGateGameInfo GetConfigDataTearlessGateGameInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateGameInfo> GetAllConfigDataTearlessGateGameInfo();

	IEnumerable GetAllConfigDataTearlessGateGameInfoEx();

	ConfigDataTearlessGateGridFilterInfo GetConfigDataTearlessGateGridFilterInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateGridFilterInfo> GetAllConfigDataTearlessGateGridFilterInfo();

	IEnumerable GetAllConfigDataTearlessGateGridFilterInfoEx();

	ConfigDataTearlessGateHandbookChapterInfo GetConfigDataTearlessGateHandbookChapterInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateHandbookChapterInfo> GetAllConfigDataTearlessGateHandbookChapterInfo();

	IEnumerable GetAllConfigDataTearlessGateHandbookChapterInfoEx();

	ConfigDataTearlessGateHandbookSeriesInfo GetConfigDataTearlessGateHandbookSeriesInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateHandbookSeriesInfo> GetAllConfigDataTearlessGateHandbookSeriesInfo();

	IEnumerable GetAllConfigDataTearlessGateHandbookSeriesInfoEx();

	ConfigDataTearlessGateItemGroupInfo GetConfigDataTearlessGateItemGroupInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateItemGroupInfo> GetAllConfigDataTearlessGateItemGroupInfo();

	IEnumerable GetAllConfigDataTearlessGateItemGroupInfoEx();

	ConfigDataTearlessGateItemInfo GetConfigDataTearlessGateItemInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateItemInfo> GetAllConfigDataTearlessGateItemInfo();

	IEnumerable GetAllConfigDataTearlessGateItemInfoEx();

	ConfigDataTearlessGateLevelGenInfo GetConfigDataTearlessGateLevelGenInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateLevelGenInfo> GetAllConfigDataTearlessGateLevelGenInfo();

	IEnumerable GetAllConfigDataTearlessGateLevelGenInfoEx();

	ConfigDataTearlessGateLevelGridBg GetConfigDataTearlessGateLevelGridBg(int p1);

	Dictionary<int, ConfigDataTearlessGateLevelGridBg> GetAllConfigDataTearlessGateLevelGridBg();

	IEnumerable GetAllConfigDataTearlessGateLevelGridBgEx();

	ConfigDataTearlessGateLevelGroundInfo GetConfigDataTearlessGateLevelGroundInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateLevelGroundInfo> GetAllConfigDataTearlessGateLevelGroundInfo();

	IEnumerable GetAllConfigDataTearlessGateLevelGroundInfoEx();

	ConfigDataTearlessGateLevelGroupInfo GetConfigDataTearlessGateLevelGroupInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateLevelGroupInfo> GetAllConfigDataTearlessGateLevelGroupInfo();

	IEnumerable GetAllConfigDataTearlessGateLevelGroupInfoEx();

	ConfigDataTearlessGateLevelInfo GetConfigDataTearlessGateLevelInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateLevelInfo> GetAllConfigDataTearlessGateLevelInfo();

	IEnumerable GetAllConfigDataTearlessGateLevelInfoEx();

	ConfigDataTearlessGateMonsterGroupInfo GetConfigDataTearlessGateMonsterGroupInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateMonsterGroupInfo> GetAllConfigDataTearlessGateMonsterGroupInfo();

	IEnumerable GetAllConfigDataTearlessGateMonsterGroupInfoEx();

	ConfigDataTearlessGateRandomStoreGroupInfo GetConfigDataTearlessGateRandomStoreGroupInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateRandomStoreGroupInfo> GetAllConfigDataTearlessGateRandomStoreGroupInfo();

	IEnumerable GetAllConfigDataTearlessGateRandomStoreGroupInfoEx();

	ConfigDataTearlessGateRandomStoreInitRuleInfo GetConfigDataTearlessGateRandomStoreInitRuleInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateRandomStoreInitRuleInfo> GetAllConfigDataTearlessGateRandomStoreInitRuleInfo();

	IEnumerable GetAllConfigDataTearlessGateRandomStoreInitRuleInfoEx();

	ConfigDataTearlessGateRandomStoreItemInfo GetConfigDataTearlessGateRandomStoreItemInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateRandomStoreItemInfo> GetAllConfigDataTearlessGateRandomStoreItemInfo();

	IEnumerable GetAllConfigDataTearlessGateRandomStoreItemInfoEx();

	ConfigDataTearlessGateTalentTreeUILevelLine GetConfigDataTearlessGateTalentTreeUILevelLine(int p1);

	Dictionary<int, ConfigDataTearlessGateTalentTreeUILevelLine> GetAllConfigDataTearlessGateTalentTreeUILevelLine();

	IEnumerable GetAllConfigDataTearlessGateTalentTreeUILevelLineEx();

	ConfigDataTearlessGateWeeklyRewardRuleInfo GetConfigDataTearlessGateWeeklyRewardRuleInfo(int p1);

	Dictionary<int, ConfigDataTearlessGateWeeklyRewardRuleInfo> GetAllConfigDataTearlessGateWeeklyRewardRuleInfo();

	IEnumerable GetAllConfigDataTearlessGateWeeklyRewardRuleInfoEx();

	ConfigDataTerrainBufInfo GetConfigDataTerrainBufInfo(int p1);

	Dictionary<int, ConfigDataTerrainBufInfo> GetAllConfigDataTerrainBufInfo();

	IEnumerable GetAllConfigDataTerrainBufInfoEx();

	ConfigDataTerrainEventHandlerInfo GetConfigDataTerrainEventHandlerInfo(int p1);

	Dictionary<int, ConfigDataTerrainEventHandlerInfo> GetAllConfigDataTerrainEventHandlerInfo();

	IEnumerable GetAllConfigDataTerrainEventHandlerInfoEx();

	ConfigDataTeXuanFengLiGroupInfo GetConfigDataTeXuanFengLiGroupInfo(int p1);

	Dictionary<int, ConfigDataTeXuanFengLiGroupInfo> GetAllConfigDataTeXuanFengLiGroupInfo();

	IEnumerable GetAllConfigDataTeXuanFengLiGroupInfoEx();

	ConfigDataTianDiCollectGodDemonStoryInfo GetConfigDataTianDiCollectGodDemonStoryInfo(int p1);

	Dictionary<int, ConfigDataTianDiCollectGodDemonStoryInfo> GetAllConfigDataTianDiCollectGodDemonStoryInfo();

	IEnumerable GetAllConfigDataTianDiCollectGodDemonStoryInfoEx();

	ConfigDataTianDiCollectInfo GetConfigDataTianDiCollectInfo(int p1);

	Dictionary<int, ConfigDataTianDiCollectInfo> GetAllConfigDataTianDiCollectInfo();

	IEnumerable GetAllConfigDataTianDiCollectInfoEx();

	ConfigDataTianDiCollectXunTianJiInfo GetConfigDataTianDiCollectXunTianJiInfo(int p1);

	Dictionary<int, ConfigDataTianDiCollectXunTianJiInfo> GetAllConfigDataTianDiCollectXunTianJiInfo();

	IEnumerable GetAllConfigDataTianDiCollectXunTianJiInfoEx();

	ConfigDataTianDiJourneyMilestoneActivityInfo GetConfigDataTianDiJourneyMilestoneActivityInfo(int p1);

	Dictionary<int, ConfigDataTianDiJourneyMilestoneActivityInfo> GetAllConfigDataTianDiJourneyMilestoneActivityInfo();

	IEnumerable GetAllConfigDataTianDiJourneyMilestoneActivityInfoEx();

	ConfigDataTianDiJourneyMilestoneTypeInfo GetConfigDataTianDiJourneyMilestoneTypeInfo(int p1);

	Dictionary<int, ConfigDataTianDiJourneyMilestoneTypeInfo> GetAllConfigDataTianDiJourneyMilestoneTypeInfo();

	IEnumerable GetAllConfigDataTianDiJourneyMilestoneTypeInfoEx();

	ConfigDataTianDiZhanJiActorKillScoreInfo GetConfigDataTianDiZhanJiActorKillScoreInfo(int p1);

	Dictionary<int, ConfigDataTianDiZhanJiActorKillScoreInfo> GetAllConfigDataTianDiZhanJiActorKillScoreInfo();

	IEnumerable GetAllConfigDataTianDiZhanJiActorKillScoreInfoEx();

	ConfigDataTianDiZhanJiAffixScoreInfo GetConfigDataTianDiZhanJiAffixScoreInfo(int p1);

	Dictionary<int, ConfigDataTianDiZhanJiAffixScoreInfo> GetAllConfigDataTianDiZhanJiAffixScoreInfo();

	IEnumerable GetAllConfigDataTianDiZhanJiAffixScoreInfoEx();

	ConfigDataTianDiZhanJiChallengeLevelInfo GetConfigDataTianDiZhanJiChallengeLevelInfo(int p1);

	Dictionary<int, ConfigDataTianDiZhanJiChallengeLevelInfo> GetAllConfigDataTianDiZhanJiChallengeLevelInfo();

	IEnumerable GetAllConfigDataTianDiZhanJiChallengeLevelInfoEx();

	ConfigDataTianDiZhanJiEntryInfo GetConfigDataTianDiZhanJiEntryInfo(int p1);

	Dictionary<int, ConfigDataTianDiZhanJiEntryInfo> GetAllConfigDataTianDiZhanJiEntryInfo();

	IEnumerable GetAllConfigDataTianDiZhanJiEntryInfoEx();

	ConfigDataTianDiZhanJiFacilitieTriggerScoreInfo GetConfigDataTianDiZhanJiFacilitieTriggerScoreInfo(int p1);

	Dictionary<int, ConfigDataTianDiZhanJiFacilitieTriggerScoreInfo> GetAllConfigDataTianDiZhanJiFacilitieTriggerScoreInfo();

	IEnumerable GetAllConfigDataTianDiZhanJiFacilitieTriggerScoreInfoEx();

	ConfigDataTianDiZhanJiLevelScoreInfo GetConfigDataTianDiZhanJiLevelScoreInfo(int p1);

	Dictionary<int, ConfigDataTianDiZhanJiLevelScoreInfo> GetAllConfigDataTianDiZhanJiLevelScoreInfo();

	IEnumerable GetAllConfigDataTianDiZhanJiLevelScoreInfoEx();

	ConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo GetConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo(int p1);

	Dictionary<int, ConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo> GetAllConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfo();

	IEnumerable GetAllConfigDataTianDiZhanJiPlayerActorReachPositionScoreInfoEx();

	ConfigDataTianDiZhanJiScene GetConfigDataTianDiZhanJiScene(int p1);

	Dictionary<int, ConfigDataTianDiZhanJiScene> GetAllConfigDataTianDiZhanJiScene();

	IEnumerable GetAllConfigDataTianDiZhanJiSceneEx();

	ConfigDataTianDiZhanJiScoreRewardInfo GetConfigDataTianDiZhanJiScoreRewardInfo(int p1);

	Dictionary<int, ConfigDataTianDiZhanJiScoreRewardInfo> GetAllConfigDataTianDiZhanJiScoreRewardInfo();

	IEnumerable GetAllConfigDataTianDiZhanJiScoreRewardInfoEx();

	ConfigDataTianDiZhanJiWaypoint GetConfigDataTianDiZhanJiWaypoint(int p1);

	Dictionary<int, ConfigDataTianDiZhanJiWaypoint> GetAllConfigDataTianDiZhanJiWaypoint();

	IEnumerable GetAllConfigDataTianDiZhanJiWaypointEx();

	ConfigDataTianLuNaCaiDropInfo GetConfigDataTianLuNaCaiDropInfo(int p1);

	Dictionary<int, ConfigDataTianLuNaCaiDropInfo> GetAllConfigDataTianLuNaCaiDropInfo();

	IEnumerable GetAllConfigDataTianLuNaCaiDropInfoEx();

	ConfigDataTianLuNaCaiGenerateEnemyRule GetConfigDataTianLuNaCaiGenerateEnemyRule(int p1);

	Dictionary<int, ConfigDataTianLuNaCaiGenerateEnemyRule> GetAllConfigDataTianLuNaCaiGenerateEnemyRule();

	IEnumerable GetAllConfigDataTianLuNaCaiGenerateEnemyRuleEx();

	ConfigDataTrackEvaluateJudge GetConfigDataTrackEvaluateJudge(int p1);

	Dictionary<int, ConfigDataTrackEvaluateJudge> GetAllConfigDataTrackEvaluateJudge();

	IEnumerable GetAllConfigDataTrackEvaluateJudgeEx();

	ConfigDataTreasureBoxAutoDecomposeInfo GetConfigDataTreasureBoxAutoDecomposeInfo(int p1);

	Dictionary<int, ConfigDataTreasureBoxAutoDecomposeInfo> GetAllConfigDataTreasureBoxAutoDecomposeInfo();

	IEnumerable GetAllConfigDataTreasureBoxAutoDecomposeInfoEx();

	ConfigDataTreasureBoxMaterialInfo GetConfigDataTreasureBoxMaterialInfo(int p1);

	Dictionary<int, ConfigDataTreasureBoxMaterialInfo> GetAllConfigDataTreasureBoxMaterialInfo();

	IEnumerable GetAllConfigDataTreasureBoxMaterialInfoEx();

	ConfigDataTreasureEventInfo GetConfigDataTreasureEventInfo(int p1);

	Dictionary<int, ConfigDataTreasureEventInfo> GetAllConfigDataTreasureEventInfo();

	IEnumerable GetAllConfigDataTreasureEventInfoEx();

	ConfigDataTripodDropGroupInfo GetConfigDataTripodDropGroupInfo(int p1);

	Dictionary<int, ConfigDataTripodDropGroupInfo> GetAllConfigDataTripodDropGroupInfo();

	IEnumerable GetAllConfigDataTripodDropGroupInfoEx();

	ConfigDataTripodSelectPoolInfo GetConfigDataTripodSelectPoolInfo(int p1);

	Dictionary<int, ConfigDataTripodSelectPoolInfo> GetAllConfigDataTripodSelectPoolInfo();

	IEnumerable GetAllConfigDataTripodSelectPoolInfoEx();

	ConfigDataULRBoxCardInfo GetConfigDataULRBoxCardInfo(int p1);

	Dictionary<int, ConfigDataULRBoxCardInfo> GetAllConfigDataULRBoxCardInfo();

	IEnumerable GetAllConfigDataULRBoxCardInfoEx();

	ConfigDataULRBoxCDVoiceInfo GetConfigDataULRBoxCDVoiceInfo(int p1);

	Dictionary<int, ConfigDataULRBoxCDVoiceInfo> GetAllConfigDataULRBoxCDVoiceInfo();

	IEnumerable GetAllConfigDataULRBoxCDVoiceInfoEx();

	ConfigDataULRBoxInfo GetConfigDataULRBoxInfo(int p1);

	Dictionary<int, ConfigDataULRBoxInfo> GetAllConfigDataULRBoxInfo();

	IEnumerable GetAllConfigDataULRBoxInfoEx();

	ConfigDataULRBoxOtherInfo GetConfigDataULRBoxOtherInfo(int p1);

	Dictionary<int, ConfigDataULRBoxOtherInfo> GetAllConfigDataULRBoxOtherInfo();

	IEnumerable GetAllConfigDataULRBoxOtherInfoEx();

	ConfigDataULRBoxStoryInfo GetConfigDataULRBoxStoryInfo(int p1);

	Dictionary<int, ConfigDataULRBoxStoryInfo> GetAllConfigDataULRBoxStoryInfo();

	IEnumerable GetAllConfigDataULRBoxStoryInfoEx();

	ConfigDataULRCollectUIComplement GetConfigDataULRCollectUIComplement(int p1);

	Dictionary<int, ConfigDataULRCollectUIComplement> GetAllConfigDataULRCollectUIComplement();

	IEnumerable GetAllConfigDataULRCollectUIComplementEx();

	ConfigDataUnchartedEntryInfo GetConfigDataUnchartedEntryInfo(int p1);

	Dictionary<int, ConfigDataUnchartedEntryInfo> GetAllConfigDataUnchartedEntryInfo();

	IEnumerable GetAllConfigDataUnchartedEntryInfoEx();

	ConfigDataUnLockWayPointNotification GetConfigDataUnLockWayPointNotification(int p1);

	Dictionary<int, ConfigDataUnLockWayPointNotification> GetAllConfigDataUnLockWayPointNotification();

	IEnumerable GetAllConfigDataUnLockWayPointNotificationEx();

	ConfigDataUnrealSeaAnniversaryActionInfo GetConfigDataUnrealSeaAnniversaryActionInfo(int p1);

	Dictionary<int, ConfigDataUnrealSeaAnniversaryActionInfo> GetAllConfigDataUnrealSeaAnniversaryActionInfo();

	IEnumerable GetAllConfigDataUnrealSeaAnniversaryActionInfoEx();

	ConfigDataUnrealSeaAnniversaryExtInfo GetConfigDataUnrealSeaAnniversaryExtInfo(int p1);

	Dictionary<int, ConfigDataUnrealSeaAnniversaryExtInfo> GetAllConfigDataUnrealSeaAnniversaryExtInfo();

	IEnumerable GetAllConfigDataUnrealSeaAnniversaryExtInfoEx();

	ConfigDataUnrealSeaAnniversaryNewsInfo GetConfigDataUnrealSeaAnniversaryNewsInfo(int p1);

	Dictionary<int, ConfigDataUnrealSeaAnniversaryNewsInfo> GetAllConfigDataUnrealSeaAnniversaryNewsInfo();

	IEnumerable GetAllConfigDataUnrealSeaAnniversaryNewsInfoEx();

	ConfigDataUnrealSeaAnniversaryVoiceInfo GetConfigDataUnrealSeaAnniversaryVoiceInfo(int p1);

	Dictionary<int, ConfigDataUnrealSeaAnniversaryVoiceInfo> GetAllConfigDataUnrealSeaAnniversaryVoiceInfo();

	IEnumerable GetAllConfigDataUnrealSeaAnniversaryVoiceInfoEx();

	ConfigDataUnrealSeaBattleSectionInfo GetConfigDataUnrealSeaBattleSectionInfo(int p1);

	Dictionary<int, ConfigDataUnrealSeaBattleSectionInfo> GetAllConfigDataUnrealSeaBattleSectionInfo();

	IEnumerable GetAllConfigDataUnrealSeaBattleSectionInfoEx();

	ConfigDataUnrealSeaBattleSectionInfoXYEx GetConfigDataUnrealSeaBattleSectionInfoXYEx(int p1);

	Dictionary<int, ConfigDataUnrealSeaBattleSectionInfoXYEx> GetAllConfigDataUnrealSeaBattleSectionInfoXYEx();

	IEnumerable GetAllConfigDataUnrealSeaBattleSectionInfoXYExEx();

	ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement GetConfigDataUnrealSeaCTriditionalStyleLevelUIComplement(int p1);

	Dictionary<int, ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement> GetAllConfigDataUnrealSeaCTriditionalStyleLevelUIComplement();

	IEnumerable GetAllConfigDataUnrealSeaCTriditionalStyleLevelUIComplementEx();

	ConfigDataUnrealSeaCTriditionalStyleMapFxInfo GetConfigDataUnrealSeaCTriditionalStyleMapFxInfo(int p1);

	Dictionary<int, ConfigDataUnrealSeaCTriditionalStyleMapFxInfo> GetAllConfigDataUnrealSeaCTriditionalStyleMapFxInfo();

	IEnumerable GetAllConfigDataUnrealSeaCTriditionalStyleMapFxInfoEx();

	ConfigDataUnrealSeaCTriditionalStyleMapPointInfo GetConfigDataUnrealSeaCTriditionalStyleMapPointInfo(int p1);

	Dictionary<int, ConfigDataUnrealSeaCTriditionalStyleMapPointInfo> GetAllConfigDataUnrealSeaCTriditionalStyleMapPointInfo();

	IEnumerable GetAllConfigDataUnrealSeaCTriditionalStyleMapPointInfoEx();

	ConfigDataUnrealSeaDialogSectionInfo GetConfigDataUnrealSeaDialogSectionInfo(int p1);

	Dictionary<int, ConfigDataUnrealSeaDialogSectionInfo> GetAllConfigDataUnrealSeaDialogSectionInfo();

	IEnumerable GetAllConfigDataUnrealSeaDialogSectionInfoEx();

	ConfigDataUnrealSeaDialogSectionInfoXYEx GetConfigDataUnrealSeaDialogSectionInfoXYEx(int p1);

	Dictionary<int, ConfigDataUnrealSeaDialogSectionInfoXYEx> GetAllConfigDataUnrealSeaDialogSectionInfoXYEx();

	IEnumerable GetAllConfigDataUnrealSeaDialogSectionInfoXYExEx();

	ConfigDataUnrealSeaInfo GetConfigDataUnrealSeaInfo(int p1);

	Dictionary<int, ConfigDataUnrealSeaInfo> GetAllConfigDataUnrealSeaInfo();

	IEnumerable GetAllConfigDataUnrealSeaInfoEx();

	ConfigDataUnrealSeaInfoUIComplement GetConfigDataUnrealSeaInfoUIComplement(int p1);

	Dictionary<int, ConfigDataUnrealSeaInfoUIComplement> GetAllConfigDataUnrealSeaInfoUIComplement();

	IEnumerable GetAllConfigDataUnrealSeaInfoUIComplementEx();

	ConfigDataUnrealSeaLevelInfo GetConfigDataUnrealSeaLevelInfo(int p1);

	Dictionary<int, ConfigDataUnrealSeaLevelInfo> GetAllConfigDataUnrealSeaLevelInfo();

	IEnumerable GetAllConfigDataUnrealSeaLevelInfoEx();

	ConfigDataUnrealSeaLineExtInfo GetConfigDataUnrealSeaLineExtInfo(int p1);

	Dictionary<int, ConfigDataUnrealSeaLineExtInfo> GetAllConfigDataUnrealSeaLineExtInfo();

	IEnumerable GetAllConfigDataUnrealSeaLineExtInfoEx();

	ConfigDataUnrealSeaSetting GetConfigDataUnrealSeaSetting(int p1);

	Dictionary<int, ConfigDataUnrealSeaSetting> GetAllConfigDataUnrealSeaSetting();

	IEnumerable GetAllConfigDataUnrealSeaSettingEx();

	ConfigDataUnrealSeaShenMoUIComplement GetConfigDataUnrealSeaShenMoUIComplement(int p1);

	Dictionary<int, ConfigDataUnrealSeaShenMoUIComplement> GetAllConfigDataUnrealSeaShenMoUIComplement();

	IEnumerable GetAllConfigDataUnrealSeaShenMoUIComplementEx();

	ConfigDataUnrealSeaStarRewardInfo GetConfigDataUnrealSeaStarRewardInfo(int p1);

	Dictionary<int, ConfigDataUnrealSeaStarRewardInfo> GetAllConfigDataUnrealSeaStarRewardInfo();

	IEnumerable GetAllConfigDataUnrealSeaStarRewardInfoEx();

	ConfigDataUnrealSeaTreasureBoxSectionInfo GetConfigDataUnrealSeaTreasureBoxSectionInfo(int p1);

	Dictionary<int, ConfigDataUnrealSeaTreasureBoxSectionInfo> GetAllConfigDataUnrealSeaTreasureBoxSectionInfo();

	IEnumerable GetAllConfigDataUnrealSeaTreasureBoxSectionInfoEx();

	ConfigDataUnrealSeaXiYouItem GetConfigDataUnrealSeaXiYouItem(int p1);

	Dictionary<int, ConfigDataUnrealSeaXiYouItem> GetAllConfigDataUnrealSeaXiYouItem();

	IEnumerable GetAllConfigDataUnrealSeaXiYouItemEx();

	ConfigDataUnrealSeaXiYouShow GetConfigDataUnrealSeaXiYouShow(int p1);

	Dictionary<int, ConfigDataUnrealSeaXiYouShow> GetAllConfigDataUnrealSeaXiYouShow();

	IEnumerable GetAllConfigDataUnrealSeaXiYouShowEx();

	ConfigDataUnrealSeaXiYouShowDialogue GetConfigDataUnrealSeaXiYouShowDialogue(int p1);

	Dictionary<int, ConfigDataUnrealSeaXiYouShowDialogue> GetAllConfigDataUnrealSeaXiYouShowDialogue();

	IEnumerable GetAllConfigDataUnrealSeaXiYouShowDialogueEx();

	ConfigDataUserGuideGroup GetConfigDataUserGuideGroup(int p1);

	Dictionary<int, ConfigDataUserGuideGroup> GetAllConfigDataUserGuideGroup();

	IEnumerable GetAllConfigDataUserGuideGroupEx();

	ConfigDataUserGuideTipStr GetConfigDataUserGuideTipStr(int p1);

	Dictionary<int, ConfigDataUserGuideTipStr> GetAllConfigDataUserGuideTipStr();

	IEnumerable GetAllConfigDataUserGuideTipStrEx();

	ConfigDataVersionInfo GetConfigDataVersionInfo(int p1);

	Dictionary<int, ConfigDataVersionInfo> GetAllConfigDataVersionInfo();

	IEnumerable GetAllConfigDataVersionInfoEx();

	ConfigDataVIPLevel GetConfigDataVIPLevel(int p1);

	Dictionary<int, ConfigDataVIPLevel> GetAllConfigDataVIPLevel();

	IEnumerable GetAllConfigDataVIPLevelEx();

	ConfigDataVoteEntryInfo GetConfigDataVoteEntryInfo(int p1);

	Dictionary<int, ConfigDataVoteEntryInfo> GetAllConfigDataVoteEntryInfo();

	IEnumerable GetAllConfigDataVoteEntryInfoEx();

	ConfigDataVoteItemInfo GetConfigDataVoteItemInfo(int p1);

	Dictionary<int, ConfigDataVoteItemInfo> GetAllConfigDataVoteItemInfo();

	IEnumerable GetAllConfigDataVoteItemInfoEx();

	ConfigDataVoucherInfo GetConfigDataVoucherInfo(int p1);

	Dictionary<int, ConfigDataVoucherInfo> GetAllConfigDataVoucherInfo();

	IEnumerable GetAllConfigDataVoucherInfoEx();

	ConfigDataWayPointChapterInfo GetConfigDataWayPointChapterInfo(int p1);

	Dictionary<int, ConfigDataWayPointChapterInfo> GetAllConfigDataWayPointChapterInfo();

	IEnumerable GetAllConfigDataWayPointChapterInfoEx();

	ConfigDataWayPointEventGroupInfo GetConfigDataWayPointEventGroupInfo(int p1);

	Dictionary<int, ConfigDataWayPointEventGroupInfo> GetAllConfigDataWayPointEventGroupInfo();

	IEnumerable GetAllConfigDataWayPointEventGroupInfoEx();

	ConfigDataWayPointEventInfo GetConfigDataWayPointEventInfo(int p1);

	Dictionary<int, ConfigDataWayPointEventInfo> GetAllConfigDataWayPointEventInfo();

	IEnumerable GetAllConfigDataWayPointEventInfoEx();

	ConfigDataWayPointEventLogicFuncInfo GetConfigDataWayPointEventLogicFuncInfo(int p1);

	Dictionary<int, ConfigDataWayPointEventLogicFuncInfo> GetAllConfigDataWayPointEventLogicFuncInfo();

	IEnumerable GetAllConfigDataWayPointEventLogicFuncInfoEx();

	ConfigDataWayPointInfo GetConfigDataWayPointInfo(int p1);

	Dictionary<int, ConfigDataWayPointInfo> GetAllConfigDataWayPointInfo();

	IEnumerable GetAllConfigDataWayPointInfoEx();

	ConfigDataWayPointSpecialShow GetConfigDataWayPointSpecialShow(int p1);

	Dictionary<int, ConfigDataWayPointSpecialShow> GetAllConfigDataWayPointSpecialShow();

	IEnumerable GetAllConfigDataWayPointSpecialShowEx();

	ConfigDataWeaponEnhanceInfo GetConfigDataWeaponEnhanceInfo(int p1);

	Dictionary<int, ConfigDataWeaponEnhanceInfo> GetAllConfigDataWeaponEnhanceInfo();

	IEnumerable GetAllConfigDataWeaponEnhanceInfoEx();

	ConfigDataWeaponGradeInfo GetConfigDataWeaponGradeInfo(int p1);

	Dictionary<int, ConfigDataWeaponGradeInfo> GetAllConfigDataWeaponGradeInfo();

	IEnumerable GetAllConfigDataWeaponGradeInfoEx();

	ConfigDataWeatherBufInfo GetConfigDataWeatherBufInfo(int p1);

	Dictionary<int, ConfigDataWeatherBufInfo> GetAllConfigDataWeatherBufInfo();

	IEnumerable GetAllConfigDataWeatherBufInfoEx();

	ConfigDataWeatherBufLevelInfo GetConfigDataWeatherBufLevelInfo(int p1);

	Dictionary<int, ConfigDataWeatherBufLevelInfo> GetAllConfigDataWeatherBufLevelInfo();

	IEnumerable GetAllConfigDataWeatherBufLevelInfoEx();

	ConfigDataWeekRechargeSignInfo GetConfigDataWeekRechargeSignInfo(int p1);

	Dictionary<int, ConfigDataWeekRechargeSignInfo> GetAllConfigDataWeekRechargeSignInfo();

	IEnumerable GetAllConfigDataWeekRechargeSignInfoEx();

	ConfigDataWinCondAndDesc GetConfigDataWinCondAndDesc(int p1);

	Dictionary<int, ConfigDataWinCondAndDesc> GetAllConfigDataWinCondAndDesc();

	IEnumerable GetAllConfigDataWinCondAndDescEx();

	ConfigDataWishJewelryGroupInfo GetConfigDataWishJewelryGroupInfo(int p1);

	Dictionary<int, ConfigDataWishJewelryGroupInfo> GetAllConfigDataWishJewelryGroupInfo();

	IEnumerable GetAllConfigDataWishJewelryGroupInfoEx();

	ConfigDataWishJewelryItemInfo GetConfigDataWishJewelryItemInfo(int p1);

	Dictionary<int, ConfigDataWishJewelryItemInfo> GetAllConfigDataWishJewelryItemInfo();

	IEnumerable GetAllConfigDataWishJewelryItemInfoEx();

	ConfigDataWishJewelryOperationalInfo GetConfigDataWishJewelryOperationalInfo(int p1);

	Dictionary<int, ConfigDataWishJewelryOperationalInfo> GetAllConfigDataWishJewelryOperationalInfo();

	IEnumerable GetAllConfigDataWishJewelryOperationalInfoEx();

	ConfigDataWishJewelryPoolInfo GetConfigDataWishJewelryPoolInfo(int p1);

	Dictionary<int, ConfigDataWishJewelryPoolInfo> GetAllConfigDataWishJewelryPoolInfo();

	IEnumerable GetAllConfigDataWishJewelryPoolInfoEx();

	ConfigDataWordsAuspiciousCoupletsInfo GetConfigDataWordsAuspiciousCoupletsInfo(int p1);

	Dictionary<int, ConfigDataWordsAuspiciousCoupletsInfo> GetAllConfigDataWordsAuspiciousCoupletsInfo();

	IEnumerable GetAllConfigDataWordsAuspiciousCoupletsInfoEx();

	ConfigDataWordsAuspiciousInfo GetConfigDataWordsAuspiciousInfo(int p1);

	Dictionary<int, ConfigDataWordsAuspiciousInfo> GetAllConfigDataWordsAuspiciousInfo();

	IEnumerable GetAllConfigDataWordsAuspiciousInfoEx();

	ConfigDataWorldGroupInfo GetConfigDataWorldGroupInfo(int p1);

	Dictionary<int, ConfigDataWorldGroupInfo> GetAllConfigDataWorldGroupInfo();

	IEnumerable GetAllConfigDataWorldGroupInfoEx();

	ConfigDataWorldMapInfo GetConfigDataWorldMapInfo(int p1);

	Dictionary<int, ConfigDataWorldMapInfo> GetAllConfigDataWorldMapInfo();

	IEnumerable GetAllConfigDataWorldMapInfoEx();

	ConfigDataWorldMapStageInfo GetConfigDataWorldMapStageInfo(int p1);

	Dictionary<int, ConfigDataWorldMapStageInfo> GetAllConfigDataWorldMapStageInfo();

	IEnumerable GetAllConfigDataWorldMapStageInfoEx();

	ConfigDataWuDaoCupAffixInfo GetConfigDataWuDaoCupAffixInfo(int p1);

	Dictionary<int, ConfigDataWuDaoCupAffixInfo> GetAllConfigDataWuDaoCupAffixInfo();

	IEnumerable GetAllConfigDataWuDaoCupAffixInfoEx();

	ConfigDataWuDaoCupChampionBuffInfo GetConfigDataWuDaoCupChampionBuffInfo(int p1);

	Dictionary<int, ConfigDataWuDaoCupChampionBuffInfo> GetAllConfigDataWuDaoCupChampionBuffInfo();

	IEnumerable GetAllConfigDataWuDaoCupChampionBuffInfoEx();

	ConfigDataWuDaoCupDifficultyInfo GetConfigDataWuDaoCupDifficultyInfo(int p1);

	Dictionary<int, ConfigDataWuDaoCupDifficultyInfo> GetAllConfigDataWuDaoCupDifficultyInfo();

	IEnumerable GetAllConfigDataWuDaoCupDifficultyInfoEx();

	ConfigDataWuDaoCupEntryInfo GetConfigDataWuDaoCupEntryInfo(int p1);

	Dictionary<int, ConfigDataWuDaoCupEntryInfo> GetAllConfigDataWuDaoCupEntryInfo();

	IEnumerable GetAllConfigDataWuDaoCupEntryInfoEx();

	ConfigDataWuDaoCupLevelInfo GetConfigDataWuDaoCupLevelInfo(int p1);

	Dictionary<int, ConfigDataWuDaoCupLevelInfo> GetAllConfigDataWuDaoCupLevelInfo();

	IEnumerable GetAllConfigDataWuDaoCupLevelInfoEx();

	ConfigDataWuDaoCupProsperityInfo GetConfigDataWuDaoCupProsperityInfo(int p1);

	Dictionary<int, ConfigDataWuDaoCupProsperityInfo> GetAllConfigDataWuDaoCupProsperityInfo();

	IEnumerable GetAllConfigDataWuDaoCupProsperityInfoEx();

	ConfigDataWuDaoCupSectInfo GetConfigDataWuDaoCupSectInfo(int p1);

	Dictionary<int, ConfigDataWuDaoCupSectInfo> GetAllConfigDataWuDaoCupSectInfo();

	IEnumerable GetAllConfigDataWuDaoCupSectInfoEx();

	ConfigDataXianJianGameEnemyInfo GetConfigDataXianJianGameEnemyInfo(int p1);

	Dictionary<int, ConfigDataXianJianGameEnemyInfo> GetAllConfigDataXianJianGameEnemyInfo();

	IEnumerable GetAllConfigDataXianJianGameEnemyInfoEx();

	ConfigDataXianJianGameInfo GetConfigDataXianJianGameInfo(int p1);

	Dictionary<int, ConfigDataXianJianGameInfo> GetAllConfigDataXianJianGameInfo();

	IEnumerable GetAllConfigDataXianJianGameInfoEx();

	ConfigDataXianJianGameLevelInfo GetConfigDataXianJianGameLevelInfo(int p1);

	Dictionary<int, ConfigDataXianJianGameLevelInfo> GetAllConfigDataXianJianGameLevelInfo();

	IEnumerable GetAllConfigDataXianJianGameLevelInfoEx();

	ConfigDataXianJianGenerateBuff GetConfigDataXianJianGenerateBuff(int p1);

	Dictionary<int, ConfigDataXianJianGenerateBuff> GetAllConfigDataXianJianGenerateBuff();

	IEnumerable GetAllConfigDataXianJianGenerateBuffEx();

	ConfigDataXianJianGenerateEnemy GetConfigDataXianJianGenerateEnemy(int p1);

	Dictionary<int, ConfigDataXianJianGenerateEnemy> GetAllConfigDataXianJianGenerateEnemy();

	IEnumerable GetAllConfigDataXianJianGenerateEnemyEx();

	ConfigDataXiyouBattleEventInfo GetConfigDataXiyouBattleEventInfo(int p1);

	Dictionary<int, ConfigDataXiyouBattleEventInfo> GetAllConfigDataXiyouBattleEventInfo();

	IEnumerable GetAllConfigDataXiyouBattleEventInfoEx();

	ConfigDataXiyouBattleEventLevelExtraInfo GetConfigDataXiyouBattleEventLevelExtraInfo(int p1);

	Dictionary<int, ConfigDataXiyouBattleEventLevelExtraInfo> GetAllConfigDataXiyouBattleEventLevelExtraInfo();

	IEnumerable GetAllConfigDataXiyouBattleEventLevelExtraInfoEx();

	ConfigDataXiyouBossChallengeInfo GetConfigDataXiyouBossChallengeInfo(int p1);

	Dictionary<int, ConfigDataXiyouBossChallengeInfo> GetAllConfigDataXiyouBossChallengeInfo();

	IEnumerable GetAllConfigDataXiyouBossChallengeInfoEx();

	ConfigDataXiyouCardInfo GetConfigDataXiyouCardInfo(int p1);

	Dictionary<int, ConfigDataXiyouCardInfo> GetAllConfigDataXiyouCardInfo();

	IEnumerable GetAllConfigDataXiyouCardInfoEx();

	ConfigDataXiyouCardPackInfo GetConfigDataXiyouCardPackInfo(int p1);

	Dictionary<int, ConfigDataXiyouCardPackInfo> GetAllConfigDataXiyouCardPackInfo();

	IEnumerable GetAllConfigDataXiyouCardPackInfoEx();

	ConfigDataXiyouChooseEffectInfo GetConfigDataXiyouChooseEffectInfo(int p1);

	Dictionary<int, ConfigDataXiyouChooseEffectInfo> GetAllConfigDataXiyouChooseEffectInfo();

	IEnumerable GetAllConfigDataXiyouChooseEffectInfoEx();

	ConfigDataXiyouChooseEventInfo GetConfigDataXiyouChooseEventInfo(int p1);

	Dictionary<int, ConfigDataXiyouChooseEventInfo> GetAllConfigDataXiyouChooseEventInfo();

	IEnumerable GetAllConfigDataXiyouChooseEventInfoEx();

	ConfigDataXiyouConstInfo GetConfigDataXiyouConstInfo(int p1);

	Dictionary<int, ConfigDataXiyouConstInfo> GetAllConfigDataXiyouConstInfo();

	IEnumerable GetAllConfigDataXiyouConstInfoEx();

	ConfigDataXiyouDifficultyEffectInfo GetConfigDataXiyouDifficultyEffectInfo(int p1);

	Dictionary<int, ConfigDataXiyouDifficultyEffectInfo> GetAllConfigDataXiyouDifficultyEffectInfo();

	IEnumerable GetAllConfigDataXiyouDifficultyEffectInfoEx();

	ConfigDataXiyouEffectInfo GetConfigDataXiyouEffectInfo(int p1);

	Dictionary<int, ConfigDataXiyouEffectInfo> GetAllConfigDataXiyouEffectInfo();

	IEnumerable GetAllConfigDataXiyouEffectInfoEx();

	ConfigDataXiyouEventInfo GetConfigDataXiyouEventInfo(int p1);

	Dictionary<int, ConfigDataXiyouEventInfo> GetAllConfigDataXiyouEventInfo();

	IEnumerable GetAllConfigDataXiyouEventInfoEx();

	ConfigDataXiyouEventVoiceInfo GetConfigDataXiyouEventVoiceInfo(int p1);

	Dictionary<int, ConfigDataXiyouEventVoiceInfo> GetAllConfigDataXiyouEventVoiceInfo();

	IEnumerable GetAllConfigDataXiyouEventVoiceInfoEx();

	ConfigDataXiyouFacultyGroupInfo GetConfigDataXiyouFacultyGroupInfo(int p1);

	Dictionary<int, ConfigDataXiyouFacultyGroupInfo> GetAllConfigDataXiyouFacultyGroupInfo();

	IEnumerable GetAllConfigDataXiyouFacultyGroupInfoEx();

	ConfigDataXiyouFacultyInfo GetConfigDataXiyouFacultyInfo(int p1);

	Dictionary<int, ConfigDataXiyouFacultyInfo> GetAllConfigDataXiyouFacultyInfo();

	IEnumerable GetAllConfigDataXiyouFacultyInfoEx();

	ConfigDataXiyouGameInfo GetConfigDataXiyouGameInfo(int p1);

	Dictionary<int, ConfigDataXiyouGameInfo> GetAllConfigDataXiyouGameInfo();

	IEnumerable GetAllConfigDataXiyouGameInfoEx();

	ConfigDataXiyouMonsterRefinerInfo GetConfigDataXiyouMonsterRefinerInfo(int p1);

	Dictionary<int, ConfigDataXiyouMonsterRefinerInfo> GetAllConfigDataXiyouMonsterRefinerInfo();

	IEnumerable GetAllConfigDataXiyouMonsterRefinerInfoEx();

	ConfigDataXiyouMonsterRefinerSkillInfo GetConfigDataXiyouMonsterRefinerSkillInfo(int p1);

	Dictionary<int, ConfigDataXiyouMonsterRefinerSkillInfo> GetAllConfigDataXiyouMonsterRefinerSkillInfo();

	IEnumerable GetAllConfigDataXiyouMonsterRefinerSkillInfoEx();

	ConfigDataXiyouRelicChestInfo GetConfigDataXiyouRelicChestInfo(int p1);

	Dictionary<int, ConfigDataXiyouRelicChestInfo> GetAllConfigDataXiyouRelicChestInfo();

	IEnumerable GetAllConfigDataXiyouRelicChestInfoEx();

	ConfigDataXiyouRelicsInfo GetConfigDataXiyouRelicsInfo(int p1);

	Dictionary<int, ConfigDataXiyouRelicsInfo> GetAllConfigDataXiyouRelicsInfo();

	IEnumerable GetAllConfigDataXiyouRelicsInfoEx();

	ConfigDataXiyouRewardEventInfo GetConfigDataXiyouRewardEventInfo(int p1);

	Dictionary<int, ConfigDataXiyouRewardEventInfo> GetAllConfigDataXiyouRewardEventInfo();

	IEnumerable GetAllConfigDataXiyouRewardEventInfoEx();

	ConfigDataXiyouRewardItemInfo GetConfigDataXiyouRewardItemInfo(int p1);

	Dictionary<int, ConfigDataXiyouRewardItemInfo> GetAllConfigDataXiyouRewardItemInfo();

	IEnumerable GetAllConfigDataXiyouRewardItemInfoEx();

	ConfigDataXiyouShopEventInfo GetConfigDataXiyouShopEventInfo(int p1);

	Dictionary<int, ConfigDataXiyouShopEventInfo> GetAllConfigDataXiyouShopEventInfo();

	IEnumerable GetAllConfigDataXiyouShopEventInfoEx();

	ConfigDataXiyouShopItemInfo GetConfigDataXiyouShopItemInfo(int p1);

	Dictionary<int, ConfigDataXiyouShopItemInfo> GetAllConfigDataXiyouShopItemInfo();

	IEnumerable GetAllConfigDataXiyouShopItemInfoEx();

	ConfigDataXiyouWayPointGroupInfo GetConfigDataXiyouWayPointGroupInfo(int p1);

	Dictionary<int, ConfigDataXiyouWayPointGroupInfo> GetAllConfigDataXiyouWayPointGroupInfo();

	IEnumerable GetAllConfigDataXiyouWayPointGroupInfoEx();

	ConfigDataXiyouWayPointInfo GetConfigDataXiyouWayPointInfo(int p1);

	Dictionary<int, ConfigDataXiyouWayPointInfo> GetAllConfigDataXiyouWayPointInfo();

	IEnumerable GetAllConfigDataXiyouWayPointInfoEx();

	ConfigDataXiyouWayPointLevelInfo GetConfigDataXiyouWayPointLevelInfo(int p1);

	Dictionary<int, ConfigDataXiyouWayPointLevelInfo> GetAllConfigDataXiyouWayPointLevelInfo();

	IEnumerable GetAllConfigDataXiyouWayPointLevelInfoEx();

	ConfigDataXiyouWayPointTypeInfo GetConfigDataXiyouWayPointTypeInfo(int p1);

	Dictionary<int, ConfigDataXiyouWayPointTypeInfo> GetAllConfigDataXiyouWayPointTypeInfo();

	IEnumerable GetAllConfigDataXiyouWayPointTypeInfoEx();

	ConfigDataZhongQiuUIComplement GetConfigDataZhongQiuUIComplement(int p1);

	Dictionary<int, ConfigDataZhongQiuUIComplement> GetAllConfigDataZhongQiuUIComplement();

	IEnumerable GetAllConfigDataZhongQiuUIComplementEx();

	ConfigDataZocInfo GetConfigDataZocInfo(int p1);

	Dictionary<int, ConfigDataZocInfo> GetAllConfigDataZocInfo();

	IEnumerable GetAllConfigDataZocInfoEx();

	ConfigDataBattleSceneActionGroup GetConfigDataBattleSceneActionGroup(int p1);

	Dictionary<int, ConfigDataBattleSceneActionGroup> GetAllConfigDataBattleSceneActionGroup();

	IEnumerable GetAllConfigDataBattleSceneActionGroupEx();

	ConfigDataClimbTowerTreasureCardInfo GetConfigDataClimbTowerTreasureCardInfo(int p1);

	Dictionary<int, ConfigDataClimbTowerTreasureCardInfo> GetAllConfigDataClimbTowerTreasureCardInfo();

	IEnumerable GetAllConfigDataClimbTowerTreasureCardInfoEx();

	ConfigDataRandomDropRewardInfo GetConfigDataRandomDropRewardInfo(int p1);

	Dictionary<int, ConfigDataRandomDropRewardInfo> GetAllConfigDataRandomDropRewardInfo();

	IEnumerable GetAllConfigDataRandomDropRewardInfoEx();

	ConfigDataST_CN GetConfigDataST_CN(int p1);

	Dictionary<int, ConfigDataST_CN> GetAllConfigDataST_CN();

	IEnumerable GetAllConfigDataST_CNEx();

	ConfigDataST_TW GetConfigDataST_TW(int p1);

	Dictionary<int, ConfigDataST_TW> GetAllConfigDataST_TW();

	IEnumerable GetAllConfigDataST_TWEx();

	ConfigDataFacilitieStateInfo GetConfigDataFacilitieStateInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataFacilitieStateInfo> GetAllConfigDataFacilitieStateInfo();

	IEnumerable GetAllConfigDataFacilitieStateInfoEx();

	ConfigDataStarCrystalInfo GetConfigDataStarCrystalInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataStarCrystalInfo> GetAllConfigDataStarCrystalInfo();

	IEnumerable GetAllConfigDataStarCrystalInfoEx();

	ConfigDataOperationInCamp GetConfigDataOperationInCamp(int p1, bool p2 = false);

	Dictionary<int, ConfigDataOperationInCamp> GetAllConfigDataOperationInCamp();

	IEnumerable GetAllConfigDataOperationInCampEx();

	ConfigDataCharPropertiesTemplate GetConfigDataCharPropertiesTemplate(int p1, bool p2 = false);

	Dictionary<int, ConfigDataCharPropertiesTemplate> GetAllConfigDataCharPropertiesTemplate();

	IEnumerable GetAllConfigDataCharPropertiesTemplateEx();

	ConfigDataCharacterShowInfo GetConfigDataCharacterShowInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataCharacterShowInfo> GetAllConfigDataCharacterShowInfo();

	IEnumerable GetAllConfigDataCharacterShowInfoEx();

	ConfigDataCharacterSkinInfo GetConfigDataCharacterSkinInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataCharacterSkinInfo> GetAllConfigDataCharacterSkinInfo();

	IEnumerable GetAllConfigDataCharacterSkinInfoEx();

	ConfigDataEnchantmentScrollInfo GetConfigDataEnchantmentScrollInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataEnchantmentScrollInfo> GetAllConfigDataEnchantmentScrollInfo();

	IEnumerable GetAllConfigDataEnchantmentScrollInfoEx();

	ConfigDataGiftStoreItemInfo GetConfigDataGiftStoreItemInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataGiftStoreItemInfo> GetAllConfigDataGiftStoreItemInfo();

	IEnumerable GetAllConfigDataGiftStoreItemInfoEx();

	ConfigDataExplainDescription GetConfigDataExplainDescription(int p1, bool p2 = false);

	Dictionary<int, ConfigDataExplainDescription> GetAllConfigDataExplainDescription();

	IEnumerable GetAllConfigDataExplainDescriptionEx();

	ConfigDataCardItemsInfo GetConfigDataCardItemsInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataCardItemsInfo> GetAllConfigDataCardItemsInfo();

	IEnumerable GetAllConfigDataCardItemsInfoEx();

	ConfigDataWeaponInfo GetConfigDataWeaponInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataWeaponInfo> GetAllConfigDataWeaponInfo();

	IEnumerable GetAllConfigDataWeaponInfoEx();

	ConfigDataCliqueSecret GetConfigDataCliqueSecret(int p1, bool p2 = false);

	Dictionary<int, ConfigDataCliqueSecret> GetAllConfigDataCliqueSecret();

	IEnumerable GetAllConfigDataCliqueSecretEx();

	ConfigDataInnerPowerUnitInfo GetConfigDataInnerPowerUnitInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataInnerPowerUnitInfo> GetAllConfigDataInnerPowerUnitInfo();

	IEnumerable GetAllConfigDataInnerPowerUnitInfoEx();

	ConfigDataOperationalActivityDescription GetConfigDataOperationalActivityDescription(int p1, bool p2 = false);

	Dictionary<int, ConfigDataOperationalActivityDescription> GetAllConfigDataOperationalActivityDescription();

	IEnumerable GetAllConfigDataOperationalActivityDescriptionEx();

	ConfigDataTimeLineInfo GetConfigDataTimeLineInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataTimeLineInfo> GetAllConfigDataTimeLineInfo();

	IEnumerable GetAllConfigDataTimeLineInfoEx();

	ConfigDataJiuruAffixInfo GetConfigDataJiuruAffixInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataJiuruAffixInfo> GetAllConfigDataJiuruAffixInfo();

	IEnumerable GetAllConfigDataJiuruAffixInfoEx();

	ConfigDataCardPoolInfo GetConfigDataCardPoolInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataCardPoolInfo> GetAllConfigDataCardPoolInfo();

	IEnumerable GetAllConfigDataCardPoolInfoEx();

	ConfigDataBuddhaAffixInfo GetConfigDataBuddhaAffixInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataBuddhaAffixInfo> GetAllConfigDataBuddhaAffixInfo();

	IEnumerable GetAllConfigDataBuddhaAffixInfoEx();

	ConfigDataBattleTreasureBoxInfo GetConfigDataBattleTreasureBoxInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataBattleTreasureBoxInfo> GetAllConfigDataBattleTreasureBoxInfo();

	IEnumerable GetAllConfigDataBattleTreasureBoxInfoEx();

	ConfigDataUserGuideStep GetConfigDataUserGuideStep(int p1, bool p2 = false);

	Dictionary<int, ConfigDataUserGuideStep> GetAllConfigDataUserGuideStep();

	IEnumerable GetAllConfigDataUserGuideStepEx();

	ConfigDataClimbTowerTreasureCardItemInfo GetConfigDataClimbTowerTreasureCardItemInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataClimbTowerTreasureCardItemInfo> GetAllConfigDataClimbTowerTreasureCardItemInfo();

	IEnumerable GetAllConfigDataClimbTowerTreasureCardItemInfoEx();

	ConfigDataClimbTowerActivityInfo GetConfigDataClimbTowerActivityInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataClimbTowerActivityInfo> GetAllConfigDataClimbTowerActivityInfo();

	IEnumerable GetAllConfigDataClimbTowerActivityInfoEx();

	ConfigDataClimbTowerBattleEventInfo GetConfigDataClimbTowerBattleEventInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataClimbTowerBattleEventInfo> GetAllConfigDataClimbTowerBattleEventInfo();

	IEnumerable GetAllConfigDataClimbTowerBattleEventInfoEx();

	ConfigDataClimbTowerChooseEffectInfo GetConfigDataClimbTowerChooseEffectInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataClimbTowerChooseEffectInfo> GetAllConfigDataClimbTowerChooseEffectInfo();

	IEnumerable GetAllConfigDataClimbTowerChooseEffectInfoEx();

	ConfigDataClimbTowerChooseEventInfo GetConfigDataClimbTowerChooseEventInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataClimbTowerChooseEventInfo> GetAllConfigDataClimbTowerChooseEventInfo();

	IEnumerable GetAllConfigDataClimbTowerChooseEventInfoEx();

	ConfigDataClimbTowerDialogEventInfo GetConfigDataClimbTowerDialogEventInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataClimbTowerDialogEventInfo> GetAllConfigDataClimbTowerDialogEventInfo();

	IEnumerable GetAllConfigDataClimbTowerDialogEventInfoEx();

	ConfigDataClimbTowerTreasureCardDropEventInfo GetConfigDataClimbTowerTreasureCardDropEventInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataClimbTowerTreasureCardDropEventInfo> GetAllConfigDataClimbTowerTreasureCardDropEventInfo();

	IEnumerable GetAllConfigDataClimbTowerTreasureCardDropEventInfoEx();

	ConfigDataClimbTowerTreasureCardStoreEventInfo GetConfigDataClimbTowerTreasureCardStoreEventInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataClimbTowerTreasureCardStoreEventInfo> GetAllConfigDataClimbTowerTreasureCardStoreEventInfo();

	IEnumerable GetAllConfigDataClimbTowerTreasureCardStoreEventInfoEx();

	ConfigDataClimbTowerTreasureCardUnlockCondInfo GetConfigDataClimbTowerTreasureCardUnlockCondInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataClimbTowerTreasureCardUnlockCondInfo> GetAllConfigDataClimbTowerTreasureCardUnlockCondInfo();

	IEnumerable GetAllConfigDataClimbTowerTreasureCardUnlockCondInfoEx();

	ConfigDataClimbTowerTreaureBoxEventInfo GetConfigDataClimbTowerTreaureBoxEventInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataClimbTowerTreaureBoxEventInfo> GetAllConfigDataClimbTowerTreaureBoxEventInfo();

	IEnumerable GetAllConfigDataClimbTowerTreaureBoxEventInfoEx();

	ConfigDataRiftSectionInfo GetConfigDataRiftSectionInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataRiftSectionInfo> GetAllConfigDataRiftSectionInfo();

	IEnumerable GetAllConfigDataRiftSectionInfoEx();

	ConfigDataMountainEventNodeInfo GetConfigDataMountainEventNodeInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataMountainEventNodeInfo> GetAllConfigDataMountainEventNodeInfo();

	IEnumerable GetAllConfigDataMountainEventNodeInfoEx();

	ConfigDataErrorCodeStringTable GetConfigDataErrorCodeStringTable(int p1, bool p2 = false);

	Dictionary<int, ConfigDataErrorCodeStringTable> GetAllConfigDataErrorCodeStringTable();

	IEnumerable GetAllConfigDataErrorCodeStringTableEx();

	ConfigDataWinCondAndGroupInfo GetConfigDataWinCondAndGroupInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataWinCondAndGroupInfo> GetAllConfigDataWinCondAndGroupInfo();

	IEnumerable GetAllConfigDataWinCondAndGroupInfoEx();

	ConfigDataSkillSoundInfo GetConfigDataSkillSoundInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataSkillSoundInfo> GetAllConfigDataSkillSoundInfo();

	IEnumerable GetAllConfigDataSkillSoundInfoEx();

	ConfigDataActorBufActiveCondInfo GetConfigDataActorBufActiveCondInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataActorBufActiveCondInfo> GetAllConfigDataActorBufActiveCondInfo();

	IEnumerable GetAllConfigDataActorBufActiveCondInfoEx();

	ConfigDataPerformanceInfo GetConfigDataPerformanceInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataPerformanceInfo> GetAllConfigDataPerformanceInfo();

	IEnumerable GetAllConfigDataPerformanceInfoEx();

	ConfigDataFacilitieInfo GetConfigDataFacilitieInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataFacilitieInfo> GetAllConfigDataFacilitieInfo();

	IEnumerable GetAllConfigDataFacilitieInfoEx();

	ConfigDataRandomStoreItemInfo GetConfigDataRandomStoreItemInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataRandomStoreItemInfo> GetAllConfigDataRandomStoreItemInfo();

	IEnumerable GetAllConfigDataRandomStoreItemInfoEx();

	ConfigDataBattleSceneActionSkipCondInfo GetConfigDataBattleSceneActionSkipCondInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataBattleSceneActionSkipCondInfo> GetAllConfigDataBattleSceneActionSkipCondInfo();

	IEnumerable GetAllConfigDataBattleSceneActionSkipCondInfoEx();

	ConfigDataNameForGetPathType GetConfigDataNameForGetPathType(int p1, bool p2 = false);

	Dictionary<int, ConfigDataNameForGetPathType> GetAllConfigDataNameForGetPathType();

	IEnumerable GetAllConfigDataNameForGetPathTypeEx();

	ConfigDataDanmuInfo GetConfigDataDanmuInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataDanmuInfo> GetAllConfigDataDanmuInfo();

	IEnumerable GetAllConfigDataDanmuInfoEx();

	ConfigDataActorBufTargetFilterInfo GetConfigDataActorBufTargetFilterInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataActorBufTargetFilterInfo> GetAllConfigDataActorBufTargetFilterInfo();

	IEnumerable GetAllConfigDataActorBufTargetFilterInfoEx();

	ConfigDataBattleMapZoneInfo GetConfigDataBattleMapZoneInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataBattleMapZoneInfo> GetAllConfigDataBattleMapZoneInfo();

	IEnumerable GetAllConfigDataBattleMapZoneInfoEx();

	ConfigDataHomeTravelEventTextInfo GetConfigDataHomeTravelEventTextInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataHomeTravelEventTextInfo> GetAllConfigDataHomeTravelEventTextInfo();

	IEnumerable GetAllConfigDataHomeTravelEventTextInfoEx();

	ConfigDataClimbTowerWayPointInfo GetConfigDataClimbTowerWayPointInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataClimbTowerWayPointInfo> GetAllConfigDataClimbTowerWayPointInfo();

	IEnumerable GetAllConfigDataClimbTowerWayPointInfoEx();

	ConfigDataBufCategorySetInfo GetConfigDataBufCategorySetInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataBufCategorySetInfo> GetAllConfigDataBufCategorySetInfo();

	IEnumerable GetAllConfigDataBufCategorySetInfoEx();

	ConfigDataFateTurntableRewardInfo GetConfigDataFateTurntableRewardInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataFateTurntableRewardInfo> GetAllConfigDataFateTurntableRewardInfo();

	IEnumerable GetAllConfigDataFateTurntableRewardInfoEx();

	ConfigDataTreasureBoxItemInfo GetConfigDataTreasureBoxItemInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataTreasureBoxItemInfo> GetAllConfigDataTreasureBoxItemInfo();

	IEnumerable GetAllConfigDataTreasureBoxItemInfoEx();

	ConfigDataBackgroundInfo GetConfigDataBackgroundInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataBackgroundInfo> GetAllConfigDataBackgroundInfo();

	IEnumerable GetAllConfigDataBackgroundInfoEx();

	ConfigDataBuddhaScoreRewardInfo GetConfigDataBuddhaScoreRewardInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataBuddhaScoreRewardInfo> GetAllConfigDataBuddhaScoreRewardInfo();

	IEnumerable GetAllConfigDataBuddhaScoreRewardInfoEx();

	ConfigDataDialogEffect GetConfigDataDialogEffect(int p1, bool p2 = false);

	Dictionary<int, ConfigDataDialogEffect> GetAllConfigDataDialogEffect();

	IEnumerable GetAllConfigDataDialogEffectEx();

	ConfigDataRandomFirstNameInfo GetConfigDataRandomFirstNameInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataRandomFirstNameInfo> GetAllConfigDataRandomFirstNameInfo();

	IEnumerable GetAllConfigDataRandomFirstNameInfoEx();

	ConfigDataMountainAssistCampInfo GetConfigDataMountainAssistCampInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataMountainAssistCampInfo> GetAllConfigDataMountainAssistCampInfo();

	IEnumerable GetAllConfigDataMountainAssistCampInfoEx();

	ConfigDataRandomSecondNameInfo GetConfigDataRandomSecondNameInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataRandomSecondNameInfo> GetAllConfigDataRandomSecondNameInfo();

	IEnumerable GetAllConfigDataRandomSecondNameInfoEx();

	ConfigDataTearlessGateBufInfo GetConfigDataTearlessGateBufInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataTearlessGateBufInfo> GetAllConfigDataTearlessGateBufInfo();

	IEnumerable GetAllConfigDataTearlessGateBufInfoEx();

	ConfigDataGuildBattleActorFetterInfo GetConfigDataGuildBattleActorFetterInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataGuildBattleActorFetterInfo> GetAllConfigDataGuildBattleActorFetterInfo();

	IEnumerable GetAllConfigDataGuildBattleActorFetterInfoEx();

	ConfigDataEnchantmentScrollSuitableCharacters GetConfigDataEnchantmentScrollSuitableCharacters(int p1, bool p2 = false);

	Dictionary<int, ConfigDataEnchantmentScrollSuitableCharacters> GetAllConfigDataEnchantmentScrollSuitableCharacters();

	IEnumerable GetAllConfigDataEnchantmentScrollSuitableCharactersEx();

	ConfigDataLoadingTextInfo GetConfigDataLoadingTextInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataLoadingTextInfo> GetAllConfigDataLoadingTextInfo();

	IEnumerable GetAllConfigDataLoadingTextInfoEx();

	ConfigDataTearlessGateEventGroupInfo GetConfigDataTearlessGateEventGroupInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataTearlessGateEventGroupInfo> GetAllConfigDataTearlessGateEventGroupInfo();

	IEnumerable GetAllConfigDataTearlessGateEventGroupInfoEx();

	ConfigDataDeviceSystemInfo GetConfigDataDeviceSystemInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataDeviceSystemInfo> GetAllConfigDataDeviceSystemInfo();

	IEnumerable GetAllConfigDataDeviceSystemInfoEx();

	ConfigDataUserGuideGraphicInfo GetConfigDataUserGuideGraphicInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataUserGuideGraphicInfo> GetAllConfigDataUserGuideGraphicInfo();

	IEnumerable GetAllConfigDataUserGuideGraphicInfoEx();

	ConfigDataHomeCharPopMsg GetConfigDataHomeCharPopMsg(int p1, bool p2 = false);

	Dictionary<int, ConfigDataHomeCharPopMsg> GetAllConfigDataHomeCharPopMsg();

	IEnumerable GetAllConfigDataHomeCharPopMsgEx();

	ConfigDataCharacterIntroduction GetConfigDataCharacterIntroduction(int p1, bool p2 = false);

	Dictionary<int, ConfigDataCharacterIntroduction> GetAllConfigDataCharacterIntroduction();

	IEnumerable GetAllConfigDataCharacterIntroductionEx();

	ConfigDataHomeTravelCharacterInfo GetConfigDataHomeTravelCharacterInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataHomeTravelCharacterInfo> GetAllConfigDataHomeTravelCharacterInfo();

	IEnumerable GetAllConfigDataHomeTravelCharacterInfoEx();

	ConfigDataCharacterCollectRewardInfo GetConfigDataCharacterCollectRewardInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataCharacterCollectRewardInfo> GetAllConfigDataCharacterCollectRewardInfo();

	IEnumerable GetAllConfigDataCharacterCollectRewardInfoEx();

	ConfigDataPeakArenaPublicHeroPoolInfo GetConfigDataPeakArenaPublicHeroPoolInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataPeakArenaPublicHeroPoolInfo> GetAllConfigDataPeakArenaPublicHeroPoolInfo();

	IEnumerable GetAllConfigDataPeakArenaPublicHeroPoolInfoEx();

	ConfigDataMoziScoreRewardInfo GetConfigDataMoziScoreRewardInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataMoziScoreRewardInfo> GetAllConfigDataMoziScoreRewardInfo();

	IEnumerable GetAllConfigDataMoziScoreRewardInfoEx();

	ConfigDataCharacterStargazingLevelRewardInfo GetConfigDataCharacterStargazingLevelRewardInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataCharacterStargazingLevelRewardInfo> GetAllConfigDataCharacterStargazingLevelRewardInfo();

	IEnumerable GetAllConfigDataCharacterStargazingLevelRewardInfoEx();

	ConfigDataGroundBufInfo GetConfigDataGroundBufInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataGroundBufInfo> GetAllConfigDataGroundBufInfo();

	IEnumerable GetAllConfigDataGroundBufInfoEx();

	ConfigDataTearlessGateChooseEventEffectInfo GetConfigDataTearlessGateChooseEventEffectInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataTearlessGateChooseEventEffectInfo> GetAllConfigDataTearlessGateChooseEventEffectInfo();

	IEnumerable GetAllConfigDataTearlessGateChooseEventEffectInfoEx();

	ConfigDataBattleLoadingUIInfo GetConfigDataBattleLoadingUIInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataBattleLoadingUIInfo> GetAllConfigDataBattleLoadingUIInfo();

	IEnumerable GetAllConfigDataBattleLoadingUIInfoEx();

	ConfigDataTianLuNaCaiLevelInfo GetConfigDataTianLuNaCaiLevelInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataTianLuNaCaiLevelInfo> GetAllConfigDataTianLuNaCaiLevelInfo();

	IEnumerable GetAllConfigDataTianLuNaCaiLevelInfoEx();

	ConfigDataYunShanEntryInfo GetConfigDataYunShanEntryInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataYunShanEntryInfo> GetAllConfigDataYunShanEntryInfo();

	IEnumerable GetAllConfigDataYunShanEntryInfoEx();

	ConfigDataYunShanAreaInfo GetConfigDataYunShanAreaInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataYunShanAreaInfo> GetAllConfigDataYunShanAreaInfo();

	IEnumerable GetAllConfigDataYunShanAreaInfoEx();

	ConfigDataYunShanEventInfo GetConfigDataYunShanEventInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataYunShanEventInfo> GetAllConfigDataYunShanEventInfo();

	IEnumerable GetAllConfigDataYunShanEventInfoEx();

	ConfigDataYunShanPuzzleInfo GetConfigDataYunShanPuzzleInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataYunShanPuzzleInfo> GetAllConfigDataYunShanPuzzleInfo();

	IEnumerable GetAllConfigDataYunShanPuzzleInfoEx();

	ConfigDataYunShanPuzzleOptionInfo GetConfigDataYunShanPuzzleOptionInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataYunShanPuzzleOptionInfo> GetAllConfigDataYunShanPuzzleOptionInfo();

	IEnumerable GetAllConfigDataYunShanPuzzleOptionInfoEx();

	ConfigDataYunShanRepeatInfo GetConfigDataYunShanRepeatInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataYunShanRepeatInfo> GetAllConfigDataYunShanRepeatInfo();

	IEnumerable GetAllConfigDataYunShanRepeatInfoEx();

	ConfigDataYunShanQuestInfo GetConfigDataYunShanQuestInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataYunShanQuestInfo> GetAllConfigDataYunShanQuestInfo();

	IEnumerable GetAllConfigDataYunShanQuestInfoEx();

	ConfigDataYunShanLevelInfo GetConfigDataYunShanLevelInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataYunShanLevelInfo> GetAllConfigDataYunShanLevelInfo();

	IEnumerable GetAllConfigDataYunShanLevelInfoEx();

	ConfigDataYunShanCharSkillInfo GetConfigDataYunShanCharSkillInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataYunShanCharSkillInfo> GetAllConfigDataYunShanCharSkillInfo();

	IEnumerable GetAllConfigDataYunShanCharSkillInfoEx();

	ConfigDataYunShanGuardInfo GetConfigDataYunShanGuardInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataYunShanGuardInfo> GetAllConfigDataYunShanGuardInfo();

	IEnumerable GetAllConfigDataYunShanGuardInfoEx();

	ConfigDataRefineDemonEntryInfo GetConfigDataRefineDemonEntryInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataRefineDemonEntryInfo> GetAllConfigDataRefineDemonEntryInfo();

	IEnumerable GetAllConfigDataRefineDemonEntryInfoEx();

	ConfigDataRefineDemonMaterialInfo GetConfigDataRefineDemonMaterialInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataRefineDemonMaterialInfo> GetAllConfigDataRefineDemonMaterialInfo();

	IEnumerable GetAllConfigDataRefineDemonMaterialInfoEx();

	ConfigDataRefineDemonOrderDispatchInfo GetConfigDataRefineDemonOrderDispatchInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataRefineDemonOrderDispatchInfo> GetAllConfigDataRefineDemonOrderDispatchInfo();

	IEnumerable GetAllConfigDataRefineDemonOrderDispatchInfoEx();

	ConfigDataRefineDemonOrderInfo GetConfigDataRefineDemonOrderInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataRefineDemonOrderInfo> GetAllConfigDataRefineDemonOrderInfo();

	IEnumerable GetAllConfigDataRefineDemonOrderInfoEx();

	ConfigDataRefineDemonOrderRecipeFireInfo GetConfigDataRefineDemonOrderRecipeFireInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataRefineDemonOrderRecipeFireInfo> GetAllConfigDataRefineDemonOrderRecipeFireInfo();

	IEnumerable GetAllConfigDataRefineDemonOrderRecipeFireInfoEx();

	ConfigDataRefineDemonFireLevelInfo GetConfigDataRefineDemonFireLevelInfo(int p1, bool p2 = false);

	Dictionary<int, ConfigDataRefineDemonFireLevelInfo> GetAllConfigDataRefineDemonFireLevelInfo();

	IEnumerable GetAllConfigDataRefineDemonFireLevelInfoEx();

	ConfigDataDialogChooseItem GetConfigDataDialogChooseItem(int p1, bool p2 = false);

	Dictionary<int, ConfigDataDialogChooseItem> GetAllConfigDataDialogChooseItem();

	IEnumerable GetAllConfigDataDialogChooseItemEx();

	ConfigDataST_EN GetConfigDataST_EN(int p1, bool p2 = false);

	Dictionary<int, ConfigDataST_EN> GetAllConfigDataST_EN();

	IEnumerable GetAllConfigDataST_ENEx();

	int UtilityInitialize();

	int GetConfigDataConfigableConstInt(ConfigableConstId p1);

	ConfigDataBagInfo GetBagInfoByType(BagType p1);

	ConfigDataWeaponGradeInfo GetWeaponGradeInfo(int p1);

	List<ConfigDataDelegateMissionInfo> GetUnlockDelegateMission(DelegateUnlockType p1);

	List<int> GetDelegateMissionIdsByDistrict(DistrictType p1);

	IEnumerable<int> GetDelegateMissionActivityIds();

	ConfigDataCharacterStargazingLevelInfo GetCharacterStargazingLevelInfo(int p1, int p2);

	Dictionary<int, ConfigDataCharacterStargazingLevelInfo> GetCharacterStargazingAllLevelInfo(int p1);

	List<ConfigDataMissionInfo> GetActivateMissionList();

	IEnumerable<ConfigDataMissionInfo> GetTimeActivateMissionList();

	List<ConfigDataMissionInfo> GetActivateMissionListByMissionType(MissionType p1);

	List<ConfigDataMissionInfo> GetActivateMissionListByAcceptCondType(MissionAcceptCondType p1);

	List<ConfigDataMissionInfo> GetAllMissionListByMissionType(MissionType p1);

	IEnumerable<ConfigDataMissionInfo> GetAllGlobalMissionConfigs();

	List<int> GetPlayerDailyMissionCompleteTaskList();

	List<int> GetAllWeeklyMissions();

	Dictionary<int, List<int>> GetAllRelatedActivityMissions();

	SignRewardDataInfo GetSignRewardDataInfo();

	ConfigDataSecretsDailyInfo GetSecretsDailyInfo(SecretsCopyType p1);

	ConfigDataCareerShowInfo GetCareerShowInfo(CareerType p1);

	List<int> GetExchangeTicketItemList();

	List<ItemInfo> GetItemGroupByItemDropDroupId(int p1);

	KeyValuePair<int, PrestigeLevel>[] GetPrestigeLimitedExp();

	List<ConfigDataDelegateMissionSlotInfo> GetDelegateMissionSlotInfo();

	List<ConfigDataCharacterFettersGroupInfo> GetCharacterFetterGroups(int p1);

	int GetGuildExpeditionFight(GuildExpeditionConditionType p1);

	int GetGuildActivityExchangeRatio();

	List<int> GetGuildBossIdsByLevel(int p1);

	List<ConfigDataGuildTalentTree> GetGuildTalentsFromEffectId(GuildTalentTreeEffectType p1);

	List<int> GetCharacterFootprintAchievementListByLevel(int p1, int p2);

	int GetMissionLevelRewardDropId(ConfigDataMissionLevelRewardInfo p1, int p2);

	List<int> GetArenaBattleScenes();

	DateTime GetArenaCirculationStartTime();

	List<KeyValuePair<int, int>> GetArenaSeasonMissionIds(int p1);

	List<int> GetCrushingBlowBufIdsByLevelDiff(int p1);

	int GetOldRegionCopyIdByType(OldRegionCopyType p1);

	Dictionary<int, List<int>> GetHomologySkillParentId2ChildIds();

	Dictionary<int, int> GetHomologySkillChildId2ParentId();

	int GetHomologySkillParentIdByChildId(int p1);

	List<int> GetHomologySkillChildIdsByParentId(int p1);

	bool IsHomologySkillParentId(int p1);

	bool IsHomologySkillChildId(int p1);

	bool IsHomologySkill(int p1);

	bool NeedBufTriggerCastBehaviour(int p1);

	List<int> GetPeakArenaBattleScenes();

	List<int> GetPeakArenaRobotPrepareTime();

	List<int> GetPeakArenaRobotActionTime();

	int GetPeakArenaMinScore();

	int GetPeakArenaMinGrade();

	int GetPeakArenaMaxGrade();

	int GetPeakArenaMatchPunishTime(int p1);

	List<int> GetCustomPeakArenaPublicHeroCharListByTime(int p1, DateTime p2);

	ConfigDataMusicalSongInfo GetMusicalSongInfoByTypeAndDifficulty(MusicalSongType p1, MusicalDifficultyType p2);

	ConfigDataJiuruTowerInfo GetJiuruTowerInfo(JiuruTowerType p1);

	ConfigDataJiuruTowerLevelInfo GetJiuruTowerLevelInfo(JiuruTowerType p1, int p2);

	int GetTotalJiuruTowerLevelCount();

	Dictionary<int, Dictionary<int, StarCrystalSlotType>> GetStarCrystalCharId2SlotInfoDict();

	List<int> GetStarCrystalSlotIdListByCharId(int p1);

	Dictionary<int, List<StarCrystalSlotType>> GetStarCrystalCharId2SlotTypeList();

	List<StarCrystalSlotType> GetStarCrystalSlotTypeListByCharId(int p1);

	Dictionary<StarCrystalSlotType, List<int>> GetStarCrystalSlotType2ConsumeItemId();

	ConfigDataStarCrystalCondense GetStarCrystalCondenseBySlotTypeAndConsumeItemId(StarCrystalSlotType p1, int p2);

	bool GetStarCrystalSlotTypeByCharIdAndSlotId(int p1, int p2, out StarCrystalSlotType p3);

	Dictionary<int, Dictionary<int, int>> GetGroupId2StarCrystalIds();

	bool IsSixXuanXuDeriveTalisman(int p1);

	ConfigDataMoziContent GetMoziContentByActivityId(int p1);

	ConfigDataGuildBattleGradeInfo GetGuildBattleGradeInfoByGrade(GuildBattleGrade p1);

	List<ConfigDataGuildBattleRobotInfo> GetGuildBattleRobotListByGrade(GuildBattleGrade p1);

	List<ConfigDataGuildBattleRobotDefFormationInfo> GetAllGuildBattleRobotDefFormationList();

	List<ConfigDataGuildBattlePveLevelGroupInfo> GetAllGuildBattlePveLevelGroupInfoByLibraryId(int p1);

	int GetGuildBattlePveGroupIdCount(int p1);

	int GetGuildBattlePveGroupId(int p1, int p2);

	int GetGuildBattlePveHeroIdCount();

	int GetGuildBattlePveHeroId(int p1);

	int GetGuildBattleCrystalIndex(int p1);

	Dictionary<GuildBattleFetterAttrType, List<ConfigDataGuildBattleFetterInfo>> GetFetterType2FetterInfoList();

	ConfigDataBackFlowActivity GetBackFlowActivityInfo(int p1, BackFlowType p2);

	ConfigDataCliqueChallengeLevelInfo GetCliqueChallengeNextLevelInfo(CliqueChallengeMode p1, CliqueChallengeCliqueType p2, int p3);

	IEnumerable<ConfigDataCliqueChallengeLevelInfo> GetAllChiqueNormalChallengeLevelInfo(CliqueChallengeCliqueType p1);

	int GetRankingListLowestScore(RankingListType p1);

	int GetSkinId(int p1);

	IEnumerable<int> GetSkinIds(IEnumerable<int> p1);

	IEnumerable<HomeBuildingFunctionInfo> GetHomeBuildingFunctionInfosByLevel(HomeBuildingType p1, int p2);

	IEnumerable<int> GetFlowerPoolCanUnlockNodesByLevel(int p1);

	IEnumerable<ConfigDataHomeTravelEventInfo> GetConfigDataHomeTravelEventInfos(HomeTravelEventPoolType p1);

	IEnumerable<ConfigDataHomeTravelEventInfo> GetConfigDataHomeTravelEventInfos(HomeTravelEventPoolType p1, HomeTravelEventType p2);

	IEnumerable<ConfigDataHomeTravelEventInfo> GetConfigDataHomeTravelEventInfos(HomeTravelEventPoolType p1, int p2);

	List<int> GetInnerForceRefinedNextSlots(int p1);

	int GetInnerForceTopLayerSlotId();

	int GetInnerForceArcaneSkillPreSkill(int p1);

	bool IsInnerForceArcaneSkill(int p1);

	ConfigDataInnerForceArcaneSkillInfo GetInnerForceArcaneSkillConf(int p1, int p2);

	ConfigDataInnerForceArcaneSkillInfo GetConfigDataInnerForceArcaneSkillInfo(int p1, int p2);

	IList<ConfigDataCliqueChallengeStarBonusInfo> GetCliqueChallengeAscSortedStarBonusInfosByGroupId(int p1);

	IEnumerable<int> GetAllPrizePoolConfIdsByPinBallConfId(int p1);

	IEnumerable<int> GetAllPrizesConfIdByPrizePoolConfId(int p1);

	IDictionary<int, int> GetPrizePoolPrizeIdAndCountByPrizePoolId(int p1);

	List<int> GetAllSwordCompetitionAchievements();

	List<ConfigDataTearlessGateGameInfo> GetAllTearlessGateGameInfo();

	ConfigDataTearlessGateBattleGridHpRuleInfo GetTearlessGateBattleGridHpRuleInfo(int p1, int p2);

	ConfigDataTearlessGateFatigueRuleInfo GetTearlessGateFatigueRuleInfo(int p1, int p2);

	int GetTearlessGateFatigueCost(int p1, int p2);

	List<ConfigDataTearlessGateWeeklyRewardRuleInfo> GetTearlessGateWeeklyRewardRuleInfos();

	ConfigDataJewelrySuitInfo JewelrySuitInfoGet(int p1);

	bool CanSelectCampId(int p1);

	Dictionary<int, int> GetActorBufRankInfo(int p1);

	bool GetDunHuangMuralItemUnlockColor(int p1, out int p2);

	IEnumerable<int> GetDunHuangMuralAllColors();

	IEnumerable<int> GetDunHuangGroupMuralIds(int p1);

	IEnumerable<int> GetDunHuangMuralIdsByActivity(int p1);

	int GetUnrealSeaSettingId(int p1);

	bool IsEyeCharacter(int p1);

	ConfigDataFaBaoCarry GetConfigDataFaBaoCarry(int p1);

	ConfigDataItemInfo GetConfigDataFabaoLinbaoDecomposeItem();

	int GetConfigDataFaBaoLinbaoDropId();

	int GetConfigDataFaBaoLinbaoExtractMaxCount();

	int GetConfigDataFaBaoLinbaoPerExtractNum();

	int GetConfigDataFaBaoEnergyPoolInitBase();

	int GetConfigDataFaBaoEnergyPoolRestoreBase();

	int GetConfigDataFaBaoEnergyPoolMax();

	int GetConfigDataFaBaoEnchantDivineWeaponLevel();

	ConfigDataBattleRecordSaveRuleInfo GetBattleRecordSaveRuleInfo(BattleType p1);

	List<GameFunctionType> GetAppointGameFunctionTypesSortedByPriority();

	ConfigDataAppointRelatedFunctionInfo GetAppointFunctionInfoByFunctionType(GameFunctionType p1);

	ulong GetAppointUniqueLevelId(GameFunctionType p1, int p2);

	bool IsLevelIdNeedSavePassRoundForAppoint(GameFunctionType p1, int p2);

	ConfigDataSouShenMonsterRefinerNPCInfo GetSouShenMonsterRefinerNPCInfo(int p1);

	List<int> GetSouShenCardMixIds(int p1);

	bool IsSouShenWeaponSkill(int p1);

	List<ConfigDataXiyouWayPointLevelInfo> GetXiyouWayPointLevelInfos(int p1, int p2);

	List<List<int>> GetAllXiyouLinkNodeInfos(int p1, int p2);

	List<int> GetXiyouBattleEventLevelExtraInfo(int p1, int p2);

	CharacterExclusiveMaterialRecycleInfo GetCharacterExclusiveMaterialRecycleInfo(int p1);

	ConfigDataBotGameEntryInfo BotGameGetCurEntry(DateTime p1);

	IEnumerable<int> BotGameGetHistEntry(DateTime p1);

	PeakArenaCharCategoryType GetPeakArenaCharCategory(int p1);

	List<ConfigDataPeakArenaBloodTitleInfo> GetPeakArenaBloodTitles(int p1);

	List<int> GetJiuRuProBattleSceneIds(int p1, int p2);

	List<int> GetJiuRuProBattleSceneIds(int p1);

	ConfigDataBattleSceneMoraleInfo GetMoraleInitConfig(int p1);

	int GetSkillEffectByCharId(int p1);
}
