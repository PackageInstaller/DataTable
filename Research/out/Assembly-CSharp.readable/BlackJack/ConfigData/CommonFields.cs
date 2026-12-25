using Google.Protobuf.Collections;

namespace BlackJack.ConfigData;

public static class CommonFields
{
	public static readonly RepeatedField<int> DefaultInts = new RepeatedField<int>();

	public static RepeatedField<int> TempInts = new RepeatedField<int>();

	public static readonly RepeatedField<ActorSign> DefaultActorSigns = new RepeatedField<ActorSign>();

	public static RepeatedField<ActorSign> TempActorSigns = new RepeatedField<ActorSign>();

	public static readonly RepeatedField<ConditionInfo> DefaultConditionInfos = new RepeatedField<ConditionInfo>();

	public static RepeatedField<ConditionInfo> TempConditionInfos = new RepeatedField<ConditionInfo>();

	public static readonly RepeatedField<SweepRewardInfo> DefaultSweepRewardInfos = new RepeatedField<SweepRewardInfo>();

	public static RepeatedField<SweepRewardInfo> TempSweepRewardInfos = new RepeatedField<SweepRewardInfo>();

	public static readonly RepeatedField<ACNHDropSoalPreInfo> DefaultACNHDropSoalPreInfos = new RepeatedField<ACNHDropSoalPreInfo>();

	public static RepeatedField<ACNHDropSoalPreInfo> TempACNHDropSoalPreInfos = new RepeatedField<ACNHDropSoalPreInfo>();

	public static readonly RepeatedField<SHalfPosInfo> DefaultSHalfPosInfos = new RepeatedField<SHalfPosInfo>();

	public static RepeatedField<SHalfPosInfo> TempSHalfPosInfos = new RepeatedField<SHalfPosInfo>();

	public static readonly RepeatedField<AbysslLevelOpenInfo> DefaultAbysslLevelOpenInfos = new RepeatedField<AbysslLevelOpenInfo>();

	public static RepeatedField<AbysslLevelOpenInfo> TempAbysslLevelOpenInfos = new RepeatedField<AbysslLevelOpenInfo>();

	public static readonly RepeatedField<WeekDropInfo> DefaultWeekDropInfos = new RepeatedField<WeekDropInfo>();

	public static RepeatedField<WeekDropInfo> TempWeekDropInfos = new RepeatedField<WeekDropInfo>();

	public static readonly RepeatedField<MCardWeekExtDropInfo> DefaultMCardWeekExtDropInfos = new RepeatedField<MCardWeekExtDropInfo>();

	public static RepeatedField<MCardWeekExtDropInfo> TempMCardWeekExtDropInfos = new RepeatedField<MCardWeekExtDropInfo>();

	public static readonly RepeatedField<DamageStage> DefaultDamageStages = new RepeatedField<DamageStage>();

	public static RepeatedField<DamageStage> TempDamageStages = new RepeatedField<DamageStage>();

	public static readonly RepeatedField<AbyssReappearCondInfo> DefaultAbyssReappearCondInfos = new RepeatedField<AbyssReappearCondInfo>();

	public static RepeatedField<AbyssReappearCondInfo> TempAbyssReappearCondInfos = new RepeatedField<AbyssReappearCondInfo>();

	public static readonly RepeatedField<AbyssReappearDamageReward> DefaultAbyssReappearDamageRewards = new RepeatedField<AbyssReappearDamageReward>();

	public static RepeatedField<AbyssReappearDamageReward> TempAbyssReappearDamageRewards = new RepeatedField<AbyssReappearDamageReward>();

	public static readonly RepeatedField<AccumulateSelectCardReward> DefaultAccumulateSelectCardRewards = new RepeatedField<AccumulateSelectCardReward>();

	public static RepeatedField<AccumulateSelectCardReward> TempAccumulateSelectCardRewards = new RepeatedField<AccumulateSelectCardReward>();

	public static readonly RepeatedField<Conds> DefaultCondss = new RepeatedField<Conds>();

	public static RepeatedField<Conds> TempCondss = new RepeatedField<Conds>();

	public static readonly RepeatedField<string> DefaultStrings = new RepeatedField<string>();

	public static RepeatedField<string> TempStrings = new RepeatedField<string>();

	public static readonly RepeatedField<ActivityCampOperationFuncInfo> DefaultActivityCampOperationFuncInfos = new RepeatedField<ActivityCampOperationFuncInfo>();

	public static RepeatedField<ActivityCampOperationFuncInfo> TempActivityCampOperationFuncInfos = new RepeatedField<ActivityCampOperationFuncInfo>();

	public static readonly RepeatedField<CommonPropertyInfo> DefaultCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();

	public static RepeatedField<CommonPropertyInfo> TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();

	public static readonly RepeatedField<FightLogicFlag> DefaultFightLogicFlags = new RepeatedField<FightLogicFlag>();

	public static RepeatedField<FightLogicFlag> TempFightLogicFlags = new RepeatedField<FightLogicFlag>();

	public static readonly RepeatedField<BufCategory> DefaultBufCategorys = new RepeatedField<BufCategory>();

	public static RepeatedField<BufCategory> TempBufCategorys = new RepeatedField<BufCategory>();

	public static readonly RepeatedField<BufTargetFilterTargetType> DefaultBufTargetFilterTargetTypes = new RepeatedField<BufTargetFilterTargetType>();

	public static RepeatedField<BufTargetFilterTargetType> TempBufTargetFilterTargetTypes = new RepeatedField<BufTargetFilterTargetType>();

	public static readonly RepeatedField<ActorGender> DefaultActorGenders = new RepeatedField<ActorGender>();

	public static RepeatedField<ActorGender> TempActorGenders = new RepeatedField<ActorGender>();

	public static readonly RepeatedField<EthnicType> DefaultEthnicTypes = new RepeatedField<EthnicType>();

	public static RepeatedField<EthnicType> TempEthnicTypes = new RepeatedField<EthnicType>();

	public static readonly RepeatedField<CareerType> DefaultCareerTypes = new RepeatedField<CareerType>();

	public static RepeatedField<CareerType> TempCareerTypes = new RepeatedField<CareerType>();

	public static readonly RepeatedField<CliqueType> DefaultCliqueTypes = new RepeatedField<CliqueType>();

	public static RepeatedField<CliqueType> TempCliqueTypes = new RepeatedField<CliqueType>();

	public static readonly RepeatedField<AppointDropPair> DefaultAppointDropPairs = new RepeatedField<AppointDropPair>();

	public static RepeatedField<AppointDropPair> TempAppointDropPairs = new RepeatedField<AppointDropPair>();

	public static readonly RepeatedField<ArenaSeasonInfoCopreationTaskList> DefaultArenaSeasonInfoCopreationTaskLists = new RepeatedField<ArenaSeasonInfoCopreationTaskList>();

	public static RepeatedField<ArenaSeasonInfoCopreationTaskList> TempArenaSeasonInfoCopreationTaskLists = new RepeatedField<ArenaSeasonInfoCopreationTaskList>();

	public static readonly RepeatedField<ActivityParam> DefaultActivityParams = new RepeatedField<ActivityParam>();

	public static RepeatedField<ActivityParam> TempActivityParams = new RepeatedField<ActivityParam>();

	public static readonly RepeatedField<BFBlessCondInfo> DefaultBFBlessCondInfos = new RepeatedField<BFBlessCondInfo>();

	public static RepeatedField<BFBlessCondInfo> TempBFBlessCondInfos = new RepeatedField<BFBlessCondInfo>();

	public static readonly RepeatedField<CharConditionInfo> DefaultCharConditionInfos = new RepeatedField<CharConditionInfo>();

	public static RepeatedField<CharConditionInfo> TempCharConditionInfos = new RepeatedField<CharConditionInfo>();

	public static readonly RepeatedField<BackFlowRecommendTag> DefaultBackFlowRecommendTags = new RepeatedField<BackFlowRecommendTag>();

	public static RepeatedField<BackFlowRecommendTag> TempBackFlowRecommendTags = new RepeatedField<BackFlowRecommendTag>();

	public static readonly RepeatedField<BadgeType> DefaultBadgeTypes = new RepeatedField<BadgeType>();

	public static RepeatedField<BadgeType> TempBadgeTypes = new RepeatedField<BadgeType>();

	public static readonly RepeatedField<GridPosition> DefaultGridPositions = new RepeatedField<GridPosition>();

	public static RepeatedField<GridPosition> TempGridPositions = new RepeatedField<GridPosition>();

	public static readonly RepeatedField<BattleRewardInfo> DefaultBattleRewardInfos = new RepeatedField<BattleRewardInfo>();

	public static RepeatedField<BattleRewardInfo> TempBattleRewardInfos = new RepeatedField<BattleRewardInfo>();

	public static readonly RepeatedField<BattleAssistEffectInfo> DefaultBattleAssistEffectInfos = new RepeatedField<BattleAssistEffectInfo>();

	public static RepeatedField<BattleAssistEffectInfo> TempBattleAssistEffectInfos = new RepeatedField<BattleAssistEffectInfo>();

	public static readonly RepeatedField<BattleGridInfo> DefaultBattleGridInfos = new RepeatedField<BattleGridInfo>();

	public static RepeatedField<BattleGridInfo> TempBattleGridInfos = new RepeatedField<BattleGridInfo>();

	public static readonly RepeatedField<MapActorPose> DefaultMapActorPoses = new RepeatedField<MapActorPose>();

	public static RepeatedField<MapActorPose> TempMapActorPoses = new RepeatedField<MapActorPose>();

	public static readonly RepeatedField<BattleSceneObjectInfo> DefaultBattleSceneObjectInfos = new RepeatedField<BattleSceneObjectInfo>();

	public static RepeatedField<BattleSceneObjectInfo> TempBattleSceneObjectInfos = new RepeatedField<BattleSceneObjectInfo>();

	public static readonly RepeatedField<BattleSceneFaciliteActorSetupInfo> DefaultBattleSceneFaciliteActorSetupInfos = new RepeatedField<BattleSceneFaciliteActorSetupInfo>();

	public static RepeatedField<BattleSceneFaciliteActorSetupInfo> TempBattleSceneFaciliteActorSetupInfos = new RepeatedField<BattleSceneFaciliteActorSetupInfo>();

	public static readonly RepeatedField<ItemInfo> DefaultItemInfos = new RepeatedField<ItemInfo>();

	public static RepeatedField<ItemInfo> TempItemInfos = new RepeatedField<ItemInfo>();

	public static readonly RepeatedField<ConfActorPose> DefaultConfActorPoses = new RepeatedField<ConfActorPose>();

	public static RepeatedField<ConfActorPose> TempConfActorPoses = new RepeatedField<ConfActorPose>();

	public static readonly RepeatedField<BattleSceneActorSetupInfo> DefaultBattleSceneActorSetupInfos = new RepeatedField<BattleSceneActorSetupInfo>();

	public static RepeatedField<BattleSceneActorSetupInfo> TempBattleSceneActorSetupInfos = new RepeatedField<BattleSceneActorSetupInfo>();

	public static readonly RepeatedField<BattleSceneGridBuffSetupInfo> DefaultBattleSceneGridBuffSetupInfos = new RepeatedField<BattleSceneGridBuffSetupInfo>();

	public static RepeatedField<BattleSceneGridBuffSetupInfo> TempBattleSceneGridBuffSetupInfos = new RepeatedField<BattleSceneGridBuffSetupInfo>();

	public static readonly RepeatedField<BattleSceneTriggerActorSetupInfo> DefaultBattleSceneTriggerActorSetupInfos = new RepeatedField<BattleSceneTriggerActorSetupInfo>();

	public static RepeatedField<BattleSceneTriggerActorSetupInfo> TempBattleSceneTriggerActorSetupInfos = new RepeatedField<BattleSceneTriggerActorSetupInfo>();

	public static readonly RepeatedField<TeamAIInfo> DefaultTeamAIInfos = new RepeatedField<TeamAIInfo>();

	public static RepeatedField<TeamAIInfo> TempTeamAIInfos = new RepeatedField<TeamAIInfo>();

	public static readonly RepeatedField<ChangeTeamIdByPositionInfo> DefaultChangeTeamIdByPositionInfos = new RepeatedField<ChangeTeamIdByPositionInfo>();

	public static RepeatedField<ChangeTeamIdByPositionInfo> TempChangeTeamIdByPositionInfos = new RepeatedField<ChangeTeamIdByPositionInfo>();

	public static readonly RepeatedField<BotBattleRewardInfo> DefaultBotBattleRewardInfos = new RepeatedField<BotBattleRewardInfo>();

	public static RepeatedField<BotBattleRewardInfo> TempBotBattleRewardInfos = new RepeatedField<BotBattleRewardInfo>();

	public static readonly RepeatedField<JoinModeRangeInfo> DefaultJoinModeRangeInfos = new RepeatedField<JoinModeRangeInfo>();

	public static RepeatedField<JoinModeRangeInfo> TempJoinModeRangeInfos = new RepeatedField<JoinModeRangeInfo>();

	public static readonly RepeatedField<RankingListType> DefaultRankingListTypes = new RepeatedField<RankingListType>();

	public static RepeatedField<RankingListType> TempRankingListTypes = new RepeatedField<RankingListType>();

	public static readonly RepeatedField<BotTitleCondInfo> DefaultBotTitleCondInfos = new RepeatedField<BotTitleCondInfo>();

	public static RepeatedField<BotTitleCondInfo> TempBotTitleCondInfos = new RepeatedField<BotTitleCondInfo>();

	public static readonly RepeatedField<CharActorList> DefaultCharActorLists = new RepeatedField<CharActorList>();

	public static RepeatedField<CharActorList> TempCharActorLists = new RepeatedField<CharActorList>();

	public static readonly RepeatedField<ActorBufActiveCondType> DefaultActorBufActiveCondTypes = new RepeatedField<ActorBufActiveCondType>();

	public static RepeatedField<ActorBufActiveCondType> TempActorBufActiveCondTypes = new RepeatedField<ActorBufActiveCondType>();

	public static readonly RepeatedField<BufRandomItem> DefaultBufRandomItems = new RepeatedField<BufRandomItem>();

	public static RepeatedField<BufRandomItem> TempBufRandomItems = new RepeatedField<BufRandomItem>();

	public static readonly RepeatedField<ConfigParams> DefaultConfigParamss = new RepeatedField<ConfigParams>();

	public static RepeatedField<ConfigParams> TempConfigParamss = new RepeatedField<ConfigParams>();

	public static readonly RepeatedField<GroupInfo> DefaultGroupInfos = new RepeatedField<GroupInfo>();

	public static RepeatedField<GroupInfo> TempGroupInfos = new RepeatedField<GroupInfo>();

	public static readonly RepeatedField<WPBGM> DefaultWPBGMs = new RepeatedField<WPBGM>();

	public static RepeatedField<WPBGM> TempWPBGMs = new RepeatedField<WPBGM>();

	public static readonly RepeatedField<IntPair> DefaultIntPairs = new RepeatedField<IntPair>();

	public static RepeatedField<IntPair> TempIntPairs = new RepeatedField<IntPair>();

	public static readonly RepeatedField<SpecialTicketInfo> DefaultSpecialTicketInfos = new RepeatedField<SpecialTicketInfo>();

	public static RepeatedField<SpecialTicketInfo> TempSpecialTicketInfos = new RepeatedField<SpecialTicketInfo>();

	public static readonly RepeatedField<CSPropCondInfo> DefaultCSPropCondInfos = new RepeatedField<CSPropCondInfo>();

	public static RepeatedField<CSPropCondInfo> TempCSPropCondInfos = new RepeatedField<CSPropCondInfo>();

	public static readonly RepeatedField<CSEventCondInfo> DefaultCSEventCondInfos = new RepeatedField<CSEventCondInfo>();

	public static RepeatedField<CSEventCondInfo> TempCSEventCondInfos = new RepeatedField<CSEventCondInfo>();

	public static readonly RepeatedField<CSOriginCondInfo> DefaultCSOriginCondInfos = new RepeatedField<CSOriginCondInfo>();

	public static RepeatedField<CSOriginCondInfo> TempCSOriginCondInfos = new RepeatedField<CSOriginCondInfo>();

	public static readonly RepeatedField<CStoryEffectInfo> DefaultCStoryEffectInfos = new RepeatedField<CStoryEffectInfo>();

	public static RepeatedField<CStoryEffectInfo> TempCStoryEffectInfos = new RepeatedField<CStoryEffectInfo>();

	public static readonly RepeatedField<CSEffectExtRateInfo> DefaultCSEffectExtRateInfos = new RepeatedField<CSEffectExtRateInfo>();

	public static RepeatedField<CSEffectExtRateInfo> TempCSEffectExtRateInfos = new RepeatedField<CSEffectExtRateInfo>();

	public static readonly RepeatedField<OriginPropMaxInfo> DefaultOriginPropMaxInfos = new RepeatedField<OriginPropMaxInfo>();

	public static RepeatedField<OriginPropMaxInfo> TempOriginPropMaxInfos = new RepeatedField<OriginPropMaxInfo>();

	public static readonly RepeatedField<CStoryAgeRangeInfo> DefaultCStoryAgeRangeInfos = new RepeatedField<CStoryAgeRangeInfo>();

	public static RepeatedField<CStoryAgeRangeInfo> TempCStoryAgeRangeInfos = new RepeatedField<CStoryAgeRangeInfo>();

	public static readonly RepeatedField<EventParam> DefaultEventParams = new RepeatedField<EventParam>();

	public static RepeatedField<EventParam> TempEventParams = new RepeatedField<EventParam>();

	public static readonly RepeatedField<Rarity> DefaultRaritys = new RepeatedField<Rarity>();

	public static RepeatedField<Rarity> TempRaritys = new RepeatedField<Rarity>();

	public static readonly RepeatedField<LinkExtInfo> DefaultLinkExtInfos = new RepeatedField<LinkExtInfo>();

	public static RepeatedField<LinkExtInfo> TempLinkExtInfos = new RepeatedField<LinkExtInfo>();

	public static readonly RepeatedField<CharacterPropertyInfo> DefaultCharacterPropertyInfos = new RepeatedField<CharacterPropertyInfo>();

	public static RepeatedField<CharacterPropertyInfo> TempCharacterPropertyInfos = new RepeatedField<CharacterPropertyInfo>();

	public static readonly RepeatedField<DivineWeaponProcessInfo> DefaultDivineWeaponProcessInfos = new RepeatedField<DivineWeaponProcessInfo>();

	public static RepeatedField<DivineWeaponProcessInfo> TempDivineWeaponProcessInfos = new RepeatedField<DivineWeaponProcessInfo>();

	public static readonly RepeatedField<FettersConditionInfo> DefaultFettersConditionInfos = new RepeatedField<FettersConditionInfo>();

	public static RepeatedField<FettersConditionInfo> TempFettersConditionInfos = new RepeatedField<FettersConditionInfo>();

	public static readonly RepeatedField<SummonOverrideShowInfo> DefaultSummonOverrideShowInfos = new RepeatedField<SummonOverrideShowInfo>();

	public static RepeatedField<SummonOverrideShowInfo> TempSummonOverrideShowInfos = new RepeatedField<SummonOverrideShowInfo>();

	public static readonly RepeatedField<GiftInfo> DefaultGiftInfos = new RepeatedField<GiftInfo>();

	public static RepeatedField<GiftInfo> TempGiftInfos = new RepeatedField<GiftInfo>();

	public static readonly RepeatedField<SpecifySkillVoiceInfo> DefaultSpecifySkillVoiceInfos = new RepeatedField<SpecifySkillVoiceInfo>();

	public static RepeatedField<SpecifySkillVoiceInfo> TempSpecifySkillVoiceInfos = new RepeatedField<SpecifySkillVoiceInfo>();

	public static readonly RepeatedField<SpecifyFormationVoiceInfo> DefaultSpecifyFormationVoiceInfos = new RepeatedField<SpecifyFormationVoiceInfo>();

	public static RepeatedField<SpecifyFormationVoiceInfo> TempSpecifyFormationVoiceInfos = new RepeatedField<SpecifyFormationVoiceInfo>();

	public static readonly RepeatedField<ReplaceStarStepRuleInfo> DefaultReplaceStarStepRuleInfos = new RepeatedField<ReplaceStarStepRuleInfo>();

	public static RepeatedField<ReplaceStarStepRuleInfo> TempReplaceStarStepRuleInfos = new RepeatedField<ReplaceStarStepRuleInfo>();

	public static readonly RepeatedField<StargazingLevelRewardInfo> DefaultStargazingLevelRewardInfos = new RepeatedField<StargazingLevelRewardInfo>();

	public static RepeatedField<StargazingLevelRewardInfo> TempStargazingLevelRewardInfos = new RepeatedField<StargazingLevelRewardInfo>();

	public static readonly RepeatedField<ChasmNodeInfoChasmNodeOpenCond> DefaultChasmNodeInfoChasmNodeOpenConds = new RepeatedField<ChasmNodeInfoChasmNodeOpenCond>();

	public static RepeatedField<ChasmNodeInfoChasmNodeOpenCond> TempChasmNodeInfoChasmNodeOpenConds = new RepeatedField<ChasmNodeInfoChasmNodeOpenCond>();

	public static readonly RepeatedField<ClimbTowerAdjustTreasureCardCount> DefaultClimbTowerAdjustTreasureCardCounts = new RepeatedField<ClimbTowerAdjustTreasureCardCount>();

	public static RepeatedField<ClimbTowerAdjustTreasureCardCount> TempClimbTowerAdjustTreasureCardCounts = new RepeatedField<ClimbTowerAdjustTreasureCardCount>();

	public static readonly RepeatedField<ClimbTowerAdjustTreasureCardStorePrice> DefaultClimbTowerAdjustTreasureCardStorePrices = new RepeatedField<ClimbTowerAdjustTreasureCardStorePrice>();

	public static RepeatedField<ClimbTowerAdjustTreasureCardStorePrice> TempClimbTowerAdjustTreasureCardStorePrices = new RepeatedField<ClimbTowerAdjustTreasureCardStorePrice>();

	public static readonly RepeatedField<ChooseCondInfo> DefaultChooseCondInfos = new RepeatedField<ChooseCondInfo>();

	public static RepeatedField<ChooseCondInfo> TempChooseCondInfos = new RepeatedField<ChooseCondInfo>();

	public static readonly RepeatedField<CurrencyCost> DefaultCurrencyCosts = new RepeatedField<CurrencyCost>();

	public static RepeatedField<CurrencyCost> TempCurrencyCosts = new RepeatedField<CurrencyCost>();

	public static readonly RepeatedField<ClimbTowerInitCurrency> DefaultClimbTowerInitCurrencys = new RepeatedField<ClimbTowerInitCurrency>();

	public static RepeatedField<ClimbTowerInitCurrency> TempClimbTowerInitCurrencys = new RepeatedField<ClimbTowerInitCurrency>();

	public static readonly RepeatedField<ClimbTowerActorUnlockCondition> DefaultClimbTowerActorUnlockConditions = new RepeatedField<ClimbTowerActorUnlockCondition>();

	public static RepeatedField<ClimbTowerActorUnlockCondition> TempClimbTowerActorUnlockConditions = new RepeatedField<ClimbTowerActorUnlockCondition>();

	public static readonly RepeatedField<ClimbTowerTalentEffectParam> DefaultClimbTowerTalentEffectParams = new RepeatedField<ClimbTowerTalentEffectParam>();

	public static RepeatedField<ClimbTowerTalentEffectParam> TempClimbTowerTalentEffectParams = new RepeatedField<ClimbTowerTalentEffectParam>();

	public static readonly RepeatedField<CliqueChallengeCliqueType> DefaultCliqueChallengeCliqueTypes = new RepeatedField<CliqueChallengeCliqueType>();

	public static RepeatedField<CliqueChallengeCliqueType> TempCliqueChallengeCliqueTypes = new RepeatedField<CliqueChallengeCliqueType>();

	public static readonly RepeatedField<ChallengeRewardItem> DefaultChallengeRewardItems = new RepeatedField<ChallengeRewardItem>();

	public static RepeatedField<ChallengeRewardItem> TempChallengeRewardItems = new RepeatedField<ChallengeRewardItem>();

	public static readonly RepeatedField<RacingRewardItem> DefaultRacingRewardItems = new RepeatedField<RacingRewardItem>();

	public static RepeatedField<RacingRewardItem> TempRacingRewardItems = new RepeatedField<RacingRewardItem>();

	public static readonly RepeatedField<CliqueMissionTypeInfo> DefaultCliqueMissionTypeInfos = new RepeatedField<CliqueMissionTypeInfo>();

	public static RepeatedField<CliqueMissionTypeInfo> TempCliqueMissionTypeInfos = new RepeatedField<CliqueMissionTypeInfo>();

	public static readonly RepeatedField<CloudGalleryCondInfo> DefaultCloudGalleryCondInfos = new RepeatedField<CloudGalleryCondInfo>();

	public static RepeatedField<CloudGalleryCondInfo> TempCloudGalleryCondInfos = new RepeatedField<CloudGalleryCondInfo>();

	public static readonly RepeatedField<MissionType> DefaultMissionTypes = new RepeatedField<MissionType>();

	public static RepeatedField<MissionType> TempMissionTypes = new RepeatedField<MissionType>();

	public static readonly RepeatedField<BufFuncType> DefaultBufFuncTypes = new RepeatedField<BufFuncType>();

	public static RepeatedField<BufFuncType> TempBufFuncTypes = new RepeatedField<BufFuncType>();

	public static readonly RepeatedField<CrosswordAnswerInfo> DefaultCrosswordAnswerInfos = new RepeatedField<CrosswordAnswerInfo>();

	public static RepeatedField<CrosswordAnswerInfo> TempCrosswordAnswerInfos = new RepeatedField<CrosswordAnswerInfo>();

	public static readonly RepeatedField<CrosswordUnlockInfo> DefaultCrosswordUnlockInfos = new RepeatedField<CrosswordUnlockInfo>();

	public static RepeatedField<CrosswordUnlockInfo> TempCrosswordUnlockInfos = new RepeatedField<CrosswordUnlockInfo>();

	public static readonly RepeatedField<SpecialCharBufInfo> DefaultSpecialCharBufInfos = new RepeatedField<SpecialCharBufInfo>();

	public static RepeatedField<SpecialCharBufInfo> TempSpecialCharBufInfos = new RepeatedField<SpecialCharBufInfo>();

	public static readonly RepeatedField<BattleAssistTargetInfo> DefaultBattleAssistTargetInfos = new RepeatedField<BattleAssistTargetInfo>();

	public static RepeatedField<BattleAssistTargetInfo> TempBattleAssistTargetInfos = new RepeatedField<BattleAssistTargetInfo>();

	public static readonly RepeatedField<GetPathData> DefaultGetPathDatas = new RepeatedField<GetPathData>();

	public static RepeatedField<GetPathData> TempGetPathDatas = new RepeatedField<GetPathData>();

	public static readonly RepeatedField<DelegateUnlockCondInfo> DefaultDelegateUnlockCondInfos = new RepeatedField<DelegateUnlockCondInfo>();

	public static RepeatedField<DelegateUnlockCondInfo> TempDelegateUnlockCondInfos = new RepeatedField<DelegateUnlockCondInfo>();

	public static readonly RepeatedField<DelegateAcceptCondInfo> DefaultDelegateAcceptCondInfos = new RepeatedField<DelegateAcceptCondInfo>();

	public static RepeatedField<DelegateAcceptCondInfo> TempDelegateAcceptCondInfos = new RepeatedField<DelegateAcceptCondInfo>();

	public static readonly RepeatedField<DialogueShowTypeEnum> DefaultDialogueShowTypeEnums = new RepeatedField<DialogueShowTypeEnum>();

	public static RepeatedField<DialogueShowTypeEnum> TempDialogueShowTypeEnums = new RepeatedField<DialogueShowTypeEnum>();

	public static readonly RepeatedField<DivineWeaponEnhanceUnitUnlockCond> DefaultDivineWeaponEnhanceUnitUnlockConds = new RepeatedField<DivineWeaponEnhanceUnitUnlockCond>();

	public static RepeatedField<DivineWeaponEnhanceUnitUnlockCond> TempDivineWeaponEnhanceUnitUnlockConds = new RepeatedField<DivineWeaponEnhanceUnitUnlockCond>();

	public static readonly RepeatedField<WeaponType> DefaultWeaponTypes = new RepeatedField<WeaponType>();

	public static RepeatedField<WeaponType> TempWeaponTypes = new RepeatedField<WeaponType>();

	public static readonly RepeatedField<AttackAngleType> DefaultAttackAngleTypes = new RepeatedField<AttackAngleType>();

	public static RepeatedField<AttackAngleType> TempAttackAngleTypes = new RepeatedField<AttackAngleType>();

	public static readonly RepeatedField<AttackStrengthType> DefaultAttackStrengthTypes = new RepeatedField<AttackStrengthType>();

	public static RepeatedField<AttackStrengthType> TempAttackStrengthTypes = new RepeatedField<AttackStrengthType>();

	public static readonly RepeatedField<DunHuangPaintColorRGBInfo> DefaultDunHuangPaintColorRGBInfos = new RepeatedField<DunHuangPaintColorRGBInfo>();

	public static RepeatedField<DunHuangPaintColorRGBInfo> TempDunHuangPaintColorRGBInfos = new RepeatedField<DunHuangPaintColorRGBInfo>();

	public static readonly RepeatedField<DunHuangPaintUnlockInfo> DefaultDunHuangPaintUnlockInfos = new RepeatedField<DunHuangPaintUnlockInfo>();

	public static RepeatedField<DunHuangPaintUnlockInfo> TempDunHuangPaintUnlockInfos = new RepeatedField<DunHuangPaintUnlockInfo>();

	public static readonly RepeatedField<TrinketType> DefaultTrinketTypes = new RepeatedField<TrinketType>();

	public static RepeatedField<TrinketType> TempTrinketTypes = new RepeatedField<TrinketType>();

	public static readonly RepeatedField<SelectTimesRewardInfo> DefaultSelectTimesRewardInfos = new RepeatedField<SelectTimesRewardInfo>();

	public static RepeatedField<SelectTimesRewardInfo> TempSelectTimesRewardInfos = new RepeatedField<SelectTimesRewardInfo>();

	public static readonly RepeatedField<EnchantmentScrollSuitableCharacterList> DefaultEnchantmentScrollSuitableCharacterLists = new RepeatedField<EnchantmentScrollSuitableCharacterList>();

	public static RepeatedField<EnchantmentScrollSuitableCharacterList> TempEnchantmentScrollSuitableCharacterLists = new RepeatedField<EnchantmentScrollSuitableCharacterList>();

	public static readonly RepeatedField<LevelInfo> DefaultLevelInfos = new RepeatedField<LevelInfo>();

	public static RepeatedField<LevelInfo> TempLevelInfos = new RepeatedField<LevelInfo>();

	public static readonly RepeatedField<AddBufInfo> DefaultAddBufInfos = new RepeatedField<AddBufInfo>();

	public static RepeatedField<AddBufInfo> TempAddBufInfos = new RepeatedField<AddBufInfo>();

	public static readonly RepeatedField<CarrySlotPropInfo> DefaultCarrySlotPropInfos = new RepeatedField<CarrySlotPropInfo>();

	public static RepeatedField<CarrySlotPropInfo> TempCarrySlotPropInfos = new RepeatedField<CarrySlotPropInfo>();

	public static readonly RepeatedField<FaBaoCondInfo> DefaultFaBaoCondInfos = new RepeatedField<FaBaoCondInfo>();

	public static RepeatedField<FaBaoCondInfo> TempFaBaoCondInfos = new RepeatedField<FaBaoCondInfo>();

	public static readonly RepeatedField<FaBaoLinbaoType> DefaultFaBaoLinbaoTypes = new RepeatedField<FaBaoLinbaoType>();

	public static RepeatedField<FaBaoLinbaoType> TempFaBaoLinbaoTypes = new RepeatedField<FaBaoLinbaoType>();

	public static readonly RepeatedField<FastMatchingWaitingTimeInfo> DefaultFastMatchingWaitingTimeInfos = new RepeatedField<FastMatchingWaitingTimeInfo>();

	public static RepeatedField<FastMatchingWaitingTimeInfo> TempFastMatchingWaitingTimeInfos = new RepeatedField<FastMatchingWaitingTimeInfo>();

	public static readonly RepeatedField<FengShenTrainingPropertyInfo> DefaultFengShenTrainingPropertyInfos = new RepeatedField<FengShenTrainingPropertyInfo>();

	public static RepeatedField<FengShenTrainingPropertyInfo> TempFengShenTrainingPropertyInfos = new RepeatedField<FengShenTrainingPropertyInfo>();

	public static readonly RepeatedField<FengShenTrainingProperty> DefaultFengShenTrainingPropertys = new RepeatedField<FengShenTrainingProperty>();

	public static RepeatedField<FengShenTrainingProperty> TempFengShenTrainingPropertys = new RepeatedField<FengShenTrainingProperty>();

	public static readonly RepeatedField<FengShenPracticeTreeNode> DefaultFengShenPracticeTreeNodes = new RepeatedField<FengShenPracticeTreeNode>();

	public static RepeatedField<FengShenPracticeTreeNode> TempFengShenPracticeTreeNodes = new RepeatedField<FengShenPracticeTreeNode>();

	public static readonly RepeatedField<FengShenTrainingInstructionTag> DefaultFengShenTrainingInstructionTags = new RepeatedField<FengShenTrainingInstructionTag>();

	public static RepeatedField<FengShenTrainingInstructionTag> TempFengShenTrainingInstructionTags = new RepeatedField<FengShenTrainingInstructionTag>();

	public static readonly RepeatedField<Id2Char> DefaultId2Chars = new RepeatedField<Id2Char>();

	public static RepeatedField<Id2Char> TempId2Chars = new RepeatedField<Id2Char>();

	public static readonly RepeatedField<ShenMoActorInfo> DefaultShenMoActorInfos = new RepeatedField<ShenMoActorInfo>();

	public static RepeatedField<ShenMoActorInfo> TempShenMoActorInfos = new RepeatedField<ShenMoActorInfo>();

	public static readonly RepeatedField<FishBehavior> DefaultFishBehaviors = new RepeatedField<FishBehavior>();

	public static RepeatedField<FishBehavior> TempFishBehaviors = new RepeatedField<FishBehavior>();

	public static readonly RepeatedField<FishPointRandomInfo> DefaultFishPointRandomInfos = new RepeatedField<FishPointRandomInfo>();

	public static RepeatedField<FishPointRandomInfo> TempFishPointRandomInfos = new RepeatedField<FishPointRandomInfo>();

	public static readonly RepeatedField<GetFishInfo> DefaultGetFishInfos = new RepeatedField<GetFishInfo>();

	public static RepeatedField<GetFishInfo> TempGetFishInfos = new RepeatedField<GetFishInfo>();

	public static readonly RepeatedField<CondInfo> DefaultCondInfos = new RepeatedField<CondInfo>();

	public static RepeatedField<CondInfo> TempCondInfos = new RepeatedField<CondInfo>();

	public static readonly RepeatedField<NodeInfo> DefaultNodeInfos = new RepeatedField<NodeInfo>();

	public static RepeatedField<NodeInfo> TempNodeInfos = new RepeatedField<NodeInfo>();

	public static readonly RepeatedField<Count2EnergyVal> DefaultCount2EnergyVals = new RepeatedField<Count2EnergyVal>();

	public static RepeatedField<Count2EnergyVal> TempCount2EnergyVals = new RepeatedField<Count2EnergyVal>();

	public static readonly RepeatedField<HomeCookingSeasoningType> DefaultHomeCookingSeasoningTypes = new RepeatedField<HomeCookingSeasoningType>();

	public static RepeatedField<HomeCookingSeasoningType> TempHomeCookingSeasoningTypes = new RepeatedField<HomeCookingSeasoningType>();

	public static readonly RepeatedField<GDChallengeLevelInfo> DefaultGDChallengeLevelInfos = new RepeatedField<GDChallengeLevelInfo>();

	public static RepeatedField<GDChallengeLevelInfo> TempGDChallengeLevelInfos = new RepeatedField<GDChallengeLevelInfo>();

	public static readonly RepeatedField<LimitTreasureInfo> DefaultLimitTreasureInfos = new RepeatedField<LimitTreasureInfo>();

	public static RepeatedField<LimitTreasureInfo> TempLimitTreasureInfos = new RepeatedField<LimitTreasureInfo>();

	public static readonly RepeatedField<GDCRewardItem> DefaultGDCRewardItems = new RepeatedField<GDCRewardItem>();

	public static RepeatedField<GDCRewardItem> TempGDCRewardItems = new RepeatedField<GDCRewardItem>();

	public static readonly RepeatedField<GDTCloudUnlockInfo> DefaultGDTCloudUnlockInfos = new RepeatedField<GDTCloudUnlockInfo>();

	public static RepeatedField<GDTCloudUnlockInfo> TempGDTCloudUnlockInfos = new RepeatedField<GDTCloudUnlockInfo>();

	public static readonly RepeatedField<FaBaoStrengthLevelInfo> DefaultFaBaoStrengthLevelInfos = new RepeatedField<FaBaoStrengthLevelInfo>();

	public static RepeatedField<FaBaoStrengthLevelInfo> TempFaBaoStrengthLevelInfos = new RepeatedField<FaBaoStrengthLevelInfo>();

	public static readonly RepeatedField<SPEmptyVersionInfo> DefaultSPEmptyVersionInfos = new RepeatedField<SPEmptyVersionInfo>();

	public static RepeatedField<SPEmptyVersionInfo> TempSPEmptyVersionInfos = new RepeatedField<SPEmptyVersionInfo>();

	public static readonly RepeatedField<SkillPointUpInfo> DefaultSkillPointUpInfos = new RepeatedField<SkillPointUpInfo>();

	public static RepeatedField<SkillPointUpInfo> TempSkillPointUpInfos = new RepeatedField<SkillPointUpInfo>();

	public static readonly RepeatedField<FilterItem> DefaultFilterItems = new RepeatedField<FilterItem>();

	public static RepeatedField<FilterItem> TempFilterItems = new RepeatedField<FilterItem>();

	public static readonly RepeatedField<BattleGridActorAction> DefaultBattleGridActorActions = new RepeatedField<BattleGridActorAction>();

	public static RepeatedField<BattleGridActorAction> TempBattleGridActorActions = new RepeatedField<BattleGridActorAction>();

	public static readonly RepeatedField<GroundBufCategory> DefaultGroundBufCategorys = new RepeatedField<GroundBufCategory>();

	public static RepeatedField<GroundBufCategory> TempGroundBufCategorys = new RepeatedField<GroundBufCategory>();

	public static readonly RepeatedField<GuildBattleFetterAttrType> DefaultGuildBattleFetterAttrTypes = new RepeatedField<GuildBattleFetterAttrType>();

	public static RepeatedField<GuildBattleFetterAttrType> TempGuildBattleFetterAttrTypes = new RepeatedField<GuildBattleFetterAttrType>();

	public static readonly RepeatedField<GuildBattleHeroData> DefaultGuildBattleHeroDatas = new RepeatedField<GuildBattleHeroData>();

	public static RepeatedField<GuildBattleHeroData> TempGuildBattleHeroDatas = new RepeatedField<GuildBattleHeroData>();

	public static readonly RepeatedField<Level2ID> DefaultLevel2IDs = new RepeatedField<Level2ID>();

	public static RepeatedField<Level2ID> TempLevel2IDs = new RepeatedField<Level2ID>();

	public static readonly RepeatedField<GuildConveneContributionRewardInfo> DefaultGuildConveneContributionRewardInfos = new RepeatedField<GuildConveneContributionRewardInfo>();

	public static RepeatedField<GuildConveneContributionRewardInfo> TempGuildConveneContributionRewardInfos = new RepeatedField<GuildConveneContributionRewardInfo>();

	public static readonly RepeatedField<DonationData> DefaultDonationDatas = new RepeatedField<DonationData>();

	public static RepeatedField<DonationData> TempDonationDatas = new RepeatedField<DonationData>();

	public static readonly RepeatedField<ExpeditionCondInfo> DefaultExpeditionCondInfos = new RepeatedField<ExpeditionCondInfo>();

	public static RepeatedField<ExpeditionCondInfo> TempExpeditionCondInfos = new RepeatedField<ExpeditionCondInfo>();

	public static readonly RepeatedField<GuildMissionCompleteCondInfo> DefaultGuildMissionCompleteCondInfos = new RepeatedField<GuildMissionCompleteCondInfo>();

	public static RepeatedField<GuildMissionCompleteCondInfo> TempGuildMissionCompleteCondInfos = new RepeatedField<GuildMissionCompleteCondInfo>();

	public static readonly RepeatedField<Prerequest> DefaultPrerequests = new RepeatedField<Prerequest>();

	public static RepeatedField<Prerequest> TempPrerequests = new RepeatedField<Prerequest>();

	public static readonly RepeatedField<HeadFrameRank2Id> DefaultHeadFrameRank2Ids = new RepeatedField<HeadFrameRank2Id>();

	public static RepeatedField<HeadFrameRank2Id> TempHeadFrameRank2Ids = new RepeatedField<HeadFrameRank2Id>();

	public static readonly RepeatedField<HomeBuildingFunctionInfo> DefaultHomeBuildingFunctionInfos = new RepeatedField<HomeBuildingFunctionInfo>();

	public static RepeatedField<HomeBuildingFunctionInfo> TempHomeBuildingFunctionInfos = new RepeatedField<HomeBuildingFunctionInfo>();

	public static readonly RepeatedField<HomeCharacterLevelRewardInfo> DefaultHomeCharacterLevelRewardInfos = new RepeatedField<HomeCharacterLevelRewardInfo>();

	public static RepeatedField<HomeCharacterLevelRewardInfo> TempHomeCharacterLevelRewardInfos = new RepeatedField<HomeCharacterLevelRewardInfo>();

	public static readonly RepeatedField<HomeTravelCharacterTagType> DefaultHomeTravelCharacterTagTypes = new RepeatedField<HomeTravelCharacterTagType>();

	public static RepeatedField<HomeTravelCharacterTagType> TempHomeTravelCharacterTagTypes = new RepeatedField<HomeTravelCharacterTagType>();

	public static readonly RepeatedField<EventPoolProbabilityInfo> DefaultEventPoolProbabilityInfos = new RepeatedField<EventPoolProbabilityInfo>();

	public static RepeatedField<EventPoolProbabilityInfo> TempEventPoolProbabilityInfos = new RepeatedField<EventPoolProbabilityInfo>();

	public static readonly RepeatedField<HomeTravelCharacterTagFixInfo> DefaultHomeTravelCharacterTagFixInfos = new RepeatedField<HomeTravelCharacterTagFixInfo>();

	public static RepeatedField<HomeTravelCharacterTagFixInfo> TempHomeTravelCharacterTagFixInfos = new RepeatedField<HomeTravelCharacterTagFixInfo>();

	public static readonly RepeatedField<ItemCountLimitFixInfo> DefaultItemCountLimitFixInfos = new RepeatedField<ItemCountLimitFixInfo>();

	public static RepeatedField<ItemCountLimitFixInfo> TempItemCountLimitFixInfos = new RepeatedField<ItemCountLimitFixInfo>();

	public static readonly RepeatedField<ComboProgressEffect> DefaultComboProgressEffects = new RepeatedField<ComboProgressEffect>();

	public static RepeatedField<ComboProgressEffect> TempComboProgressEffects = new RepeatedField<ComboProgressEffect>();

	public static readonly RepeatedField<WishSpawnWeight> DefaultWishSpawnWeights = new RepeatedField<WishSpawnWeight>();

	public static RepeatedField<WishSpawnWeight> TempWishSpawnWeights = new RepeatedField<WishSpawnWeight>();

	public static readonly RepeatedField<InnerForceSlotFixPropertiesPointInfo> DefaultInnerForceSlotFixPropertiesPointInfos = new RepeatedField<InnerForceSlotFixPropertiesPointInfo>();

	public static RepeatedField<InnerForceSlotFixPropertiesPointInfo> TempInnerForceSlotFixPropertiesPointInfos = new RepeatedField<InnerForceSlotFixPropertiesPointInfo>();

	public static readonly RepeatedField<InnerPowerSkillInfo> DefaultInnerPowerSkillInfos = new RepeatedField<InnerPowerSkillInfo>();

	public static RepeatedField<InnerPowerSkillInfo> TempInnerPowerSkillInfos = new RepeatedField<InnerPowerSkillInfo>();

	public static readonly RepeatedField<JumpInfo> DefaultJumpInfos = new RepeatedField<JumpInfo>();

	public static RepeatedField<JumpInfo> TempJumpInfos = new RepeatedField<JumpInfo>();

	public static readonly RepeatedField<BattleType> DefaultBattleTypes = new RepeatedField<BattleType>();

	public static RepeatedField<BattleType> TempBattleTypes = new RepeatedField<BattleType>();

	public static readonly RepeatedField<ItemExchangeInfo> DefaultItemExchangeInfos = new RepeatedField<ItemExchangeInfo>();

	public static RepeatedField<ItemExchangeInfo> TempItemExchangeInfos = new RepeatedField<ItemExchangeInfo>();

	public static readonly RepeatedField<JRProJumpRoundInfo> DefaultJRProJumpRoundInfos = new RepeatedField<JRProJumpRoundInfo>();

	public static RepeatedField<JRProJumpRoundInfo> TempJRProJumpRoundInfos = new RepeatedField<JRProJumpRoundInfo>();

	public static readonly RepeatedField<JRProJumpDiedInfo> DefaultJRProJumpDiedInfos = new RepeatedField<JRProJumpDiedInfo>();

	public static RepeatedField<JRProJumpDiedInfo> TempJRProJumpDiedInfos = new RepeatedField<JRProJumpDiedInfo>();

	public static readonly RepeatedField<RefreshInfo> DefaultRefreshInfos = new RepeatedField<RefreshInfo>();

	public static RepeatedField<RefreshInfo> TempRefreshInfos = new RepeatedField<RefreshInfo>();

	public static readonly RepeatedField<JiuRuProCharacterGroupType> DefaultJiuRuProCharacterGroupTypes = new RepeatedField<JiuRuProCharacterGroupType>();

	public static RepeatedField<JiuRuProCharacterGroupType> TempJiuRuProCharacterGroupTypes = new RepeatedField<JiuRuProCharacterGroupType>();

	public static readonly RepeatedField<MajorBattleFieldEventConditionItem> DefaultMajorBattleFieldEventConditionItems = new RepeatedField<MajorBattleFieldEventConditionItem>();

	public static RepeatedField<MajorBattleFieldEventConditionItem> TempMajorBattleFieldEventConditionItems = new RepeatedField<MajorBattleFieldEventConditionItem>();

	public static readonly RepeatedField<MajorBattleFieldEnemyMemberItem> DefaultMajorBattleFieldEnemyMemberItems = new RepeatedField<MajorBattleFieldEnemyMemberItem>();

	public static RepeatedField<MajorBattleFieldEnemyMemberItem> TempMajorBattleFieldEnemyMemberItems = new RepeatedField<MajorBattleFieldEnemyMemberItem>();

	public static readonly RepeatedField<SupplyExtraCostItem> DefaultSupplyExtraCostItems = new RepeatedField<SupplyExtraCostItem>();

	public static RepeatedField<SupplyExtraCostItem> TempSupplyExtraCostItems = new RepeatedField<SupplyExtraCostItem>();

	public static readonly RepeatedField<SupplyTurnCostItem> DefaultSupplyTurnCostItems = new RepeatedField<SupplyTurnCostItem>();

	public static RepeatedField<SupplyTurnCostItem> TempSupplyTurnCostItems = new RepeatedField<SupplyTurnCostItem>();

	public static readonly RepeatedField<MajorBattleFieldPresentationConditionItem> DefaultMajorBattleFieldPresentationConditionItems = new RepeatedField<MajorBattleFieldPresentationConditionItem>();

	public static RepeatedField<MajorBattleFieldPresentationConditionItem> TempMajorBattleFieldPresentationConditionItems = new RepeatedField<MajorBattleFieldPresentationConditionItem>();

	public static readonly RepeatedField<MissionAcceptCondInfo> DefaultMissionAcceptCondInfos = new RepeatedField<MissionAcceptCondInfo>();

	public static RepeatedField<MissionAcceptCondInfo> TempMissionAcceptCondInfos = new RepeatedField<MissionAcceptCondInfo>();

	public static readonly RepeatedField<MissionCompleteCondInfo> DefaultMissionCompleteCondInfos = new RepeatedField<MissionCompleteCondInfo>();

	public static RepeatedField<MissionCompleteCondInfo> TempMissionCompleteCondInfos = new RepeatedField<MissionCompleteCondInfo>();

	public static readonly RepeatedField<MissionPostEventInfo> DefaultMissionPostEventInfos = new RepeatedField<MissionPostEventInfo>();

	public static RepeatedField<MissionPostEventInfo> TempMissionPostEventInfos = new RepeatedField<MissionPostEventInfo>();

	public static readonly RepeatedField<MonthCardEffectInfo> DefaultMonthCardEffectInfos = new RepeatedField<MonthCardEffectInfo>();

	public static RepeatedField<MonthCardEffectInfo> TempMonthCardEffectInfos = new RepeatedField<MonthCardEffectInfo>();

	public static readonly RepeatedField<MoraleShowInfo> DefaultMoraleShowInfos = new RepeatedField<MoraleShowInfo>();

	public static RepeatedField<MoraleShowInfo> TempMoraleShowInfos = new RepeatedField<MoraleShowInfo>();

	public static readonly RepeatedField<ConfigMountainNodeInfo> DefaultConfigMountainNodeInfos = new RepeatedField<ConfigMountainNodeInfo>();

	public static RepeatedField<ConfigMountainNodeInfo> TempConfigMountainNodeInfos = new RepeatedField<ConfigMountainNodeInfo>();

	public static readonly RepeatedField<MountainDialogInfo> DefaultMountainDialogInfos = new RepeatedField<MountainDialogInfo>();

	public static RepeatedField<MountainDialogInfo> TempMountainDialogInfos = new RepeatedField<MountainDialogInfo>();

	public static readonly RepeatedField<MountainEventRandom> DefaultMountainEventRandoms = new RepeatedField<MountainEventRandom>();

	public static RepeatedField<MountainEventRandom> TempMountainEventRandoms = new RepeatedField<MountainEventRandom>();

	public static readonly RepeatedField<MountainBuffWithWeight> DefaultMountainBuffWithWeights = new RepeatedField<MountainBuffWithWeight>();

	public static RepeatedField<MountainBuffWithWeight> TempMountainBuffWithWeights = new RepeatedField<MountainBuffWithWeight>();

	public static readonly RepeatedField<ItemInfoWithWeight> DefaultItemInfoWithWeights = new RepeatedField<ItemInfoWithWeight>();

	public static RepeatedField<ItemInfoWithWeight> TempItemInfoWithWeights = new RepeatedField<ItemInfoWithWeight>();

	public static readonly RepeatedField<MoziBossUnitUnlockInfo> DefaultMoziBossUnitUnlockInfos = new RepeatedField<MoziBossUnitUnlockInfo>();

	public static RepeatedField<MoziBossUnitUnlockInfo> TempMoziBossUnitUnlockInfos = new RepeatedField<MoziBossUnitUnlockInfo>();

	public static readonly RepeatedField<TurnScore> DefaultTurnScores = new RepeatedField<TurnScore>();

	public static RepeatedField<TurnScore> TempTurnScores = new RepeatedField<TurnScore>();

	public static readonly RepeatedField<SkillCountScore> DefaultSkillCountScores = new RepeatedField<SkillCountScore>();

	public static RepeatedField<SkillCountScore> TempSkillCountScores = new RepeatedField<SkillCountScore>();

	public static readonly RepeatedField<SurvivalCountScore> DefaultSurvivalCountScores = new RepeatedField<SurvivalCountScore>();

	public static RepeatedField<SurvivalCountScore> TempSurvivalCountScores = new RepeatedField<SurvivalCountScore>();

	public static readonly RepeatedField<CampOperationFuncInfo> DefaultCampOperationFuncInfos = new RepeatedField<CampOperationFuncInfo>();

	public static RepeatedField<CampOperationFuncInfo> TempCampOperationFuncInfos = new RepeatedField<CampOperationFuncInfo>();

	public static readonly RepeatedField<PeakArenaScoreDiff> DefaultPeakArenaScoreDiffs = new RepeatedField<PeakArenaScoreDiff>();

	public static RepeatedField<PeakArenaScoreDiff> TempPeakArenaScoreDiffs = new RepeatedField<PeakArenaScoreDiff>();

	public static readonly RepeatedField<PeakArenaConsecutiveWins> DefaultPeakArenaConsecutiveWinss = new RepeatedField<PeakArenaConsecutiveWins>();

	public static RepeatedField<PeakArenaConsecutiveWins> TempPeakArenaConsecutiveWinss = new RepeatedField<PeakArenaConsecutiveWins>();

	public static readonly RepeatedField<WaitingTimeInfo> DefaultWaitingTimeInfos = new RepeatedField<WaitingTimeInfo>();

	public static RepeatedField<WaitingTimeInfo> TempWaitingTimeInfos = new RepeatedField<WaitingTimeInfo>();

	public static readonly RepeatedField<PeakArenaConsecutiveWinsMatchmakingScoreInfo> DefaultPeakArenaConsecutiveWinsMatchmakingScoreInfos = new RepeatedField<PeakArenaConsecutiveWinsMatchmakingScoreInfo>();

	public static RepeatedField<PeakArenaConsecutiveWinsMatchmakingScoreInfo> TempPeakArenaConsecutiveWinsMatchmakingScoreInfos = new RepeatedField<PeakArenaConsecutiveWinsMatchmakingScoreInfo>();

	public static readonly RepeatedField<EquipInstanceInfo> DefaultEquipInstanceInfos = new RepeatedField<EquipInstanceInfo>();

	public static RepeatedField<EquipInstanceInfo> TempEquipInstanceInfos = new RepeatedField<EquipInstanceInfo>();

	public static readonly RepeatedField<SoulInstanceInfo> DefaultSoulInstanceInfos = new RepeatedField<SoulInstanceInfo>();

	public static RepeatedField<SoulInstanceInfo> TempSoulInstanceInfos = new RepeatedField<SoulInstanceInfo>();

	public static readonly RepeatedField<StargazingStepInfo> DefaultStargazingStepInfos = new RepeatedField<StargazingStepInfo>();

	public static RepeatedField<StargazingStepInfo> TempStargazingStepInfos = new RepeatedField<StargazingStepInfo>();

	public static readonly RepeatedField<FetterInfo> DefaultFetterInfos = new RepeatedField<FetterInfo>();

	public static RepeatedField<FetterInfo> TempFetterInfos = new RepeatedField<FetterInfo>();

	public static readonly RepeatedField<StarCrystalInfo> DefaultStarCrystalInfos = new RepeatedField<StarCrystalInfo>();

	public static RepeatedField<StarCrystalInfo> TempStarCrystalInfos = new RepeatedField<StarCrystalInfo>();

	public static readonly RepeatedField<DivineWeaponInfo> DefaultDivineWeaponInfos = new RepeatedField<DivineWeaponInfo>();

	public static RepeatedField<DivineWeaponInfo> TempDivineWeaponInfos = new RepeatedField<DivineWeaponInfo>();

	public static readonly RepeatedField<LinkSlotCharInfo> DefaultLinkSlotCharInfos = new RepeatedField<LinkSlotCharInfo>();

	public static RepeatedField<LinkSlotCharInfo> TempLinkSlotCharInfos = new RepeatedField<LinkSlotCharInfo>();

	public static readonly RepeatedField<OperationalActivityInfo> DefaultOperationalActivityInfos = new RepeatedField<OperationalActivityInfo>();

	public static RepeatedField<OperationalActivityInfo> TempOperationalActivityInfos = new RepeatedField<OperationalActivityInfo>();

	public static readonly RepeatedField<RecycleInfo> DefaultRecycleInfos = new RepeatedField<RecycleInfo>();

	public static RepeatedField<RecycleInfo> TempRecycleInfos = new RepeatedField<RecycleInfo>();

	public static readonly RepeatedField<PresentFormRewardInfo> DefaultPresentFormRewardInfos = new RepeatedField<PresentFormRewardInfo>();

	public static RepeatedField<PresentFormRewardInfo> TempPresentFormRewardInfos = new RepeatedField<PresentFormRewardInfo>();

	public static readonly RepeatedField<TagCondition> DefaultTagConditions = new RepeatedField<TagCondition>();

	public static RepeatedField<TagCondition> TempTagConditions = new RepeatedField<TagCondition>();

	public static readonly RepeatedField<PVPLobbyBattleModeType> DefaultPVPLobbyBattleModeTypes = new RepeatedField<PVPLobbyBattleModeType>();

	public static RepeatedField<PVPLobbyBattleModeType> TempPVPLobbyBattleModeTypes = new RepeatedField<PVPLobbyBattleModeType>();

	public static readonly RepeatedField<Settings> DefaultSettingss = new RepeatedField<Settings>();

	public static RepeatedField<Settings> TempSettingss = new RepeatedField<Settings>();

	public static readonly RepeatedField<WeightItem> DefaultWeightItems = new RepeatedField<WeightItem>();

	public static RepeatedField<WeightItem> TempWeightItems = new RepeatedField<WeightItem>();

	public static readonly RepeatedField<LeftTime2ScoreRate> DefaultLeftTime2ScoreRates = new RepeatedField<LeftTime2ScoreRate>();

	public static RepeatedField<LeftTime2ScoreRate> TempLeftTime2ScoreRates = new RepeatedField<LeftTime2ScoreRate>();

	public static readonly RepeatedField<RiftShowReward> DefaultRiftShowRewards = new RepeatedField<RiftShowReward>();

	public static RepeatedField<RiftShowReward> TempRiftShowRewards = new RepeatedField<RiftShowReward>();

	public static readonly RepeatedField<AchievementInfo> DefaultAchievementInfos = new RepeatedField<AchievementInfo>();

	public static RepeatedField<AchievementInfo> TempAchievementInfos = new RepeatedField<AchievementInfo>();

	public static readonly RepeatedField<AutoFormationInfo> DefaultAutoFormationInfos = new RepeatedField<AutoFormationInfo>();

	public static RepeatedField<AutoFormationInfo> TempAutoFormationInfos = new RepeatedField<AutoFormationInfo>();

	public static readonly RepeatedField<RemoveTermInfo> DefaultRemoveTermInfos = new RepeatedField<RemoveTermInfo>();

	public static RepeatedField<RemoveTermInfo> TempRemoveTermInfos = new RepeatedField<RemoveTermInfo>();

	public static readonly RepeatedField<ActiveCondition> DefaultActiveConditions = new RepeatedField<ActiveCondition>();

	public static RepeatedField<ActiveCondition> TempActiveConditions = new RepeatedField<ActiveCondition>();

	public static readonly RepeatedField<SBSectHuanShouCrystalTermGroupType> DefaultSBSectHuanShouCrystalTermGroupTypes = new RepeatedField<SBSectHuanShouCrystalTermGroupType>();

	public static RepeatedField<SBSectHuanShouCrystalTermGroupType> TempSBSectHuanShouCrystalTermGroupTypes = new RepeatedField<SBSectHuanShouCrystalTermGroupType>();

	public static readonly RepeatedField<SBSReputationUnlockInfo> DefaultSBSReputationUnlockInfos = new RepeatedField<SBSReputationUnlockInfo>();

	public static RepeatedField<SBSReputationUnlockInfo> TempSBSReputationUnlockInfos = new RepeatedField<SBSReputationUnlockInfo>();

	public static readonly RepeatedField<LevelPower> DefaultLevelPowers = new RepeatedField<LevelPower>();

	public static RepeatedField<LevelPower> TempLevelPowers = new RepeatedField<LevelPower>();

	public static readonly RepeatedField<DefenceActorInfo> DefaultDefenceActorInfos = new RepeatedField<DefenceActorInfo>();

	public static RepeatedField<DefenceActorInfo> TempDefenceActorInfos = new RepeatedField<DefenceActorInfo>();

	public static readonly RepeatedField<DefenceOrganInfo> DefaultDefenceOrganInfos = new RepeatedField<DefenceOrganInfo>();

	public static RepeatedField<DefenceOrganInfo> TempDefenceOrganInfos = new RepeatedField<DefenceOrganInfo>();

	public static readonly RepeatedField<AssistTargetInfo> DefaultAssistTargetInfos = new RepeatedField<AssistTargetInfo>();

	public static RepeatedField<AssistTargetInfo> TempAssistTargetInfos = new RepeatedField<AssistTargetInfo>();

	public static readonly RepeatedField<MatchExtendRule> DefaultMatchExtendRules = new RepeatedField<MatchExtendRule>();

	public static RepeatedField<MatchExtendRule> TempMatchExtendRules = new RepeatedField<MatchExtendRule>();

	public static readonly RepeatedField<SBSectOrganRepelInfo> DefaultSBSectOrganRepelInfos = new RepeatedField<SBSectOrganRepelInfo>();

	public static RepeatedField<SBSectOrganRepelInfo> TempSBSectOrganRepelInfos = new RepeatedField<SBSectOrganRepelInfo>();

	public static readonly RepeatedField<ShenlinjindanUseCondInfo> DefaultShenlinjindanUseCondInfos = new RepeatedField<ShenlinjindanUseCondInfo>();

	public static RepeatedField<ShenlinjindanUseCondInfo> TempShenlinjindanUseCondInfos = new RepeatedField<ShenlinjindanUseCondInfo>();

	public static readonly RepeatedField<TransformInfo> DefaultTransformInfos = new RepeatedField<TransformInfo>();

	public static RepeatedField<TransformInfo> TempTransformInfos = new RepeatedField<TransformInfo>();

	public static readonly RepeatedField<SGUnLockCond> DefaultSGUnLockConds = new RepeatedField<SGUnLockCond>();

	public static RepeatedField<SGUnLockCond> TempSGUnLockConds = new RepeatedField<SGUnLockCond>();

	public static readonly RepeatedField<SimulationGameActorTagType> DefaultSimulationGameActorTagTypes = new RepeatedField<SimulationGameActorTagType>();

	public static RepeatedField<SimulationGameActorTagType> TempSimulationGameActorTagTypes = new RepeatedField<SimulationGameActorTagType>();

	public static readonly RepeatedField<RecuritFeeInfo> DefaultRecuritFeeInfos = new RepeatedField<RecuritFeeInfo>();

	public static RepeatedField<RecuritFeeInfo> TempRecuritFeeInfos = new RepeatedField<RecuritFeeInfo>();

	public static readonly RepeatedField<HallTechInfo> DefaultHallTechInfos = new RepeatedField<HallTechInfo>();

	public static RepeatedField<HallTechInfo> TempHallTechInfos = new RepeatedField<HallTechInfo>();

	public static readonly RepeatedField<SGShowCond> DefaultSGShowConds = new RepeatedField<SGShowCond>();

	public static RepeatedField<SGShowCond> TempSGShowConds = new RepeatedField<SGShowCond>();

	public static readonly RepeatedField<SixXuanXuCondition> DefaultSixXuanXuConditions = new RepeatedField<SixXuanXuCondition>();

	public static RepeatedField<SixXuanXuCondition> TempSixXuanXuConditions = new RepeatedField<SixXuanXuCondition>();

	public static readonly RepeatedField<RelationForSkillBatchChange> DefaultRelationForSkillBatchChanges = new RepeatedField<RelationForSkillBatchChange>();

	public static RepeatedField<RelationForSkillBatchChange> TempRelationForSkillBatchChanges = new RepeatedField<RelationForSkillBatchChange>();

	public static readonly RepeatedField<SkillGroup> DefaultSkillGroups = new RepeatedField<SkillGroup>();

	public static RepeatedField<SkillGroup> TempSkillGroups = new RepeatedField<SkillGroup>();

	public static readonly RepeatedField<SkillTargetGridSelectCondType> DefaultSkillTargetGridSelectCondTypes = new RepeatedField<SkillTargetGridSelectCondType>();

	public static RepeatedField<SkillTargetGridSelectCondType> TempSkillTargetGridSelectCondTypes = new RepeatedField<SkillTargetGridSelectCondType>();

	public static readonly RepeatedField<BufCategoryFilter> DefaultBufCategoryFilters = new RepeatedField<BufCategoryFilter>();

	public static RepeatedField<BufCategoryFilter> TempBufCategoryFilters = new RepeatedField<BufCategoryFilter>();

	public static readonly RepeatedField<SkillFormType> DefaultSkillFormTypes = new RepeatedField<SkillFormType>();

	public static RepeatedField<SkillFormType> TempSkillFormTypes = new RepeatedField<SkillFormType>();

	public static readonly RepeatedField<SoulSortPropertyWeightInfo> DefaultSoulSortPropertyWeightInfos = new RepeatedField<SoulSortPropertyWeightInfo>();

	public static RepeatedField<SoulSortPropertyWeightInfo> TempSoulSortPropertyWeightInfos = new RepeatedField<SoulSortPropertyWeightInfo>();

	public static readonly RepeatedField<ActiveRewardInfo> DefaultActiveRewardInfos = new RepeatedField<ActiveRewardInfo>();

	public static RepeatedField<ActiveRewardInfo> TempActiveRewardInfos = new RepeatedField<ActiveRewardInfo>();

	public static readonly RepeatedField<BossDamageRewardInfo> DefaultBossDamageRewardInfos = new RepeatedField<BossDamageRewardInfo>();

	public static RepeatedField<BossDamageRewardInfo> TempBossDamageRewardInfos = new RepeatedField<BossDamageRewardInfo>();

	public static readonly RepeatedField<SouShenTag> DefaultSouShenTags = new RepeatedField<SouShenTag>();

	public static RepeatedField<SouShenTag> TempSouShenTags = new RepeatedField<SouShenTag>();

	public static readonly RepeatedField<ComposeItemInfo> DefaultComposeItemInfos = new RepeatedField<ComposeItemInfo>();

	public static RepeatedField<ComposeItemInfo> TempComposeItemInfos = new RepeatedField<ComposeItemInfo>();

	public static readonly RepeatedField<DailyItemGrantInfo> DefaultDailyItemGrantInfos = new RepeatedField<DailyItemGrantInfo>();

	public static RepeatedField<DailyItemGrantInfo> TempDailyItemGrantInfos = new RepeatedField<DailyItemGrantInfo>();

	public static readonly RepeatedField<SouShenExploreEventUnlockCondition> DefaultSouShenExploreEventUnlockConditions = new RepeatedField<SouShenExploreEventUnlockCondition>();

	public static RepeatedField<SouShenExploreEventUnlockCondition> TempSouShenExploreEventUnlockConditions = new RepeatedField<SouShenExploreEventUnlockCondition>();

	public static readonly RepeatedField<SouShenDayPeriod> DefaultSouShenDayPeriods = new RepeatedField<SouShenDayPeriod>();

	public static RepeatedField<SouShenDayPeriod> TempSouShenDayPeriods = new RepeatedField<SouShenDayPeriod>();

	public static readonly RepeatedField<RewardCardInfo> DefaultRewardCardInfos = new RepeatedField<RewardCardInfo>();

	public static RepeatedField<RewardCardInfo> TempRewardCardInfos = new RepeatedField<RewardCardInfo>();

	public static readonly RepeatedField<NPCOriginalCardInfo> DefaultNPCOriginalCardInfos = new RepeatedField<NPCOriginalCardInfo>();

	public static RepeatedField<NPCOriginalCardInfo> TempNPCOriginalCardInfos = new RepeatedField<NPCOriginalCardInfo>();

	public static readonly RepeatedField<MatchTimeInfo> DefaultMatchTimeInfos = new RepeatedField<MatchTimeInfo>();

	public static RepeatedField<MatchTimeInfo> TempMatchTimeInfos = new RepeatedField<MatchTimeInfo>();

	public static readonly RepeatedField<CardItemInfo> DefaultCardItemInfos = new RepeatedField<CardItemInfo>();

	public static RepeatedField<CardItemInfo> TempCardItemInfos = new RepeatedField<CardItemInfo>();

	public static readonly RepeatedField<SouShenCardSelectGridType> DefaultSouShenCardSelectGridTypes = new RepeatedField<SouShenCardSelectGridType>();

	public static RepeatedField<SouShenCardSelectGridType> TempSouShenCardSelectGridTypes = new RepeatedField<SouShenCardSelectGridType>();

	public static readonly RepeatedField<SpellCardSelectTargetCondInfo> DefaultSpellCardSelectTargetCondInfos = new RepeatedField<SpellCardSelectTargetCondInfo>();

	public static RepeatedField<SpellCardSelectTargetCondInfo> TempSpellCardSelectTargetCondInfos = new RepeatedField<SpellCardSelectTargetCondInfo>();

	public static readonly RepeatedField<Id2Count> DefaultId2Counts = new RepeatedField<Id2Count>();

	public static RepeatedField<Id2Count> TempId2Counts = new RepeatedField<Id2Count>();

	public static readonly RepeatedField<StarCrystalWeight> DefaultStarCrystalWeights = new RepeatedField<StarCrystalWeight>();

	public static RepeatedField<StarCrystalWeight> TempStarCrystalWeights = new RepeatedField<StarCrystalWeight>();

	public static readonly RepeatedField<LevelUpWeight> DefaultLevelUpWeights = new RepeatedField<LevelUpWeight>();

	public static RepeatedField<LevelUpWeight> TempLevelUpWeights = new RepeatedField<LevelUpWeight>();

	public static readonly RepeatedField<StarCrystalReforgeLinkInfo> DefaultStarCrystalReforgeLinkInfos = new RepeatedField<StarCrystalReforgeLinkInfo>();

	public static RepeatedField<StarCrystalReforgeLinkInfo> TempStarCrystalReforgeLinkInfos = new RepeatedField<StarCrystalReforgeLinkInfo>();

	public static readonly RepeatedField<ExchangeItemInfo> DefaultExchangeItemInfos = new RepeatedField<ExchangeItemInfo>();

	public static RepeatedField<ExchangeItemInfo> TempExchangeItemInfos = new RepeatedField<ExchangeItemInfo>();

	public static readonly RepeatedField<CatalogRewardInfo> DefaultCatalogRewardInfos = new RepeatedField<CatalogRewardInfo>();

	public static RepeatedField<CatalogRewardInfo> TempCatalogRewardInfos = new RepeatedField<CatalogRewardInfo>();

	public static readonly RepeatedField<StoryJumpInfo> DefaultStoryJumpInfos = new RepeatedField<StoryJumpInfo>();

	public static RepeatedField<StoryJumpInfo> TempStoryJumpInfos = new RepeatedField<StoryJumpInfo>();

	public static readonly RepeatedField<SSItemParam> DefaultSSItemParams = new RepeatedField<SSItemParam>();

	public static RepeatedField<SSItemParam> TempSSItemParams = new RepeatedField<SSItemParam>();

	public static readonly RepeatedField<OffsetScale> DefaultOffsetScales = new RepeatedField<OffsetScale>();

	public static RepeatedField<OffsetScale> TempOffsetScales = new RepeatedField<OffsetScale>();

	public static readonly RepeatedField<WayAndEventId> DefaultWayAndEventIds = new RepeatedField<WayAndEventId>();

	public static RepeatedField<WayAndEventId> TempWayAndEventIds = new RepeatedField<WayAndEventId>();

	public static readonly RepeatedField<TaiWuXSColorInfo> DefaultTaiWuXSColorInfos = new RepeatedField<TaiWuXSColorInfo>();

	public static RepeatedField<TaiWuXSColorInfo> TempTaiWuXSColorInfos = new RepeatedField<TaiWuXSColorInfo>();

	public static readonly RepeatedField<TaiWuXSHandBookInfo> DefaultTaiWuXSHandBookInfos = new RepeatedField<TaiWuXSHandBookInfo>();

	public static RepeatedField<TaiWuXSHandBookInfo> TempTaiWuXSHandBookInfos = new RepeatedField<TaiWuXSHandBookInfo>();

	public static readonly RepeatedField<TaiWuXSInitIteminfo> DefaultTaiWuXSInitIteminfos = new RepeatedField<TaiWuXSInitIteminfo>();

	public static RepeatedField<TaiWuXSInitIteminfo> TempTaiWuXSInitIteminfos = new RepeatedField<TaiWuXSInitIteminfo>();

	public static readonly RepeatedField<TaiWuXSKingGridInfo> DefaultTaiWuXSKingGridInfos = new RepeatedField<TaiWuXSKingGridInfo>();

	public static RepeatedField<TaiWuXSKingGridInfo> TempTaiWuXSKingGridInfos = new RepeatedField<TaiWuXSKingGridInfo>();

	public static readonly RepeatedField<TaiWuXSInitCricketInfo> DefaultTaiWuXSInitCricketInfos = new RepeatedField<TaiWuXSInitCricketInfo>();

	public static RepeatedField<TaiWuXSInitCricketInfo> TempTaiWuXSInitCricketInfos = new RepeatedField<TaiWuXSInitCricketInfo>();

	public static readonly RepeatedField<TaiWuXSBattleCricketInfo> DefaultTaiWuXSBattleCricketInfos = new RepeatedField<TaiWuXSBattleCricketInfo>();

	public static RepeatedField<TaiWuXSBattleCricketInfo> TempTaiWuXSBattleCricketInfos = new RepeatedField<TaiWuXSBattleCricketInfo>();

	public static readonly RepeatedField<TaiWuXSToolEffectInfo> DefaultTaiWuXSToolEffectInfos = new RepeatedField<TaiWuXSToolEffectInfo>();

	public static RepeatedField<TaiWuXSToolEffectInfo> TempTaiWuXSToolEffectInfos = new RepeatedField<TaiWuXSToolEffectInfo>();

	public static readonly RepeatedField<TalismanEffectCond> DefaultTalismanEffectConds = new RepeatedField<TalismanEffectCond>();

	public static RepeatedField<TalismanEffectCond> TempTalismanEffectConds = new RepeatedField<TalismanEffectCond>();

	public static readonly RepeatedField<BattleEffect> DefaultBattleEffects = new RepeatedField<BattleEffect>();

	public static RepeatedField<BattleEffect> TempBattleEffects = new RepeatedField<BattleEffect>();

	public static readonly RepeatedField<BattleEffectCoef> DefaultBattleEffectCoefs = new RepeatedField<BattleEffectCoef>();

	public static RepeatedField<BattleEffectCoef> TempBattleEffectCoefs = new RepeatedField<BattleEffectCoef>();

	public static readonly RepeatedField<BattleEffectCond> DefaultBattleEffectConds = new RepeatedField<BattleEffectCond>();

	public static RepeatedField<BattleEffectCond> TempBattleEffectConds = new RepeatedField<BattleEffectCond>();

	public static readonly RepeatedField<TalismanTriggerTime> DefaultTalismanTriggerTimes = new RepeatedField<TalismanTriggerTime>();

	public static RepeatedField<TalismanTriggerTime> TempTalismanTriggerTimes = new RepeatedField<TalismanTriggerTime>();

	public static readonly RepeatedField<EventRandomInfo> DefaultEventRandomInfos = new RepeatedField<EventRandomInfo>();

	public static RepeatedField<EventRandomInfo> TempEventRandomInfos = new RepeatedField<EventRandomInfo>();

	public static readonly RepeatedField<ArrangeInfo> DefaultArrangeInfos = new RepeatedField<ArrangeInfo>();

	public static RepeatedField<ArrangeInfo> TempArrangeInfos = new RepeatedField<ArrangeInfo>();

	public static readonly RepeatedField<TearlessGateCondInfo> DefaultTearlessGateCondInfos = new RepeatedField<TearlessGateCondInfo>();

	public static RepeatedField<TearlessGateCondInfo> TempTearlessGateCondInfos = new RepeatedField<TearlessGateCondInfo>();

	public static readonly RepeatedField<KeyValueInfo> DefaultKeyValueInfos = new RepeatedField<KeyValueInfo>();

	public static RepeatedField<KeyValueInfo> TempKeyValueInfos = new RepeatedField<KeyValueInfo>();

	public static readonly RepeatedField<GridMatInfo> DefaultGridMatInfos = new RepeatedField<GridMatInfo>();

	public static RepeatedField<GridMatInfo> TempGridMatInfos = new RepeatedField<GridMatInfo>();

	public static readonly RepeatedField<LockedGridInfo> DefaultLockedGridInfos = new RepeatedField<LockedGridInfo>();

	public static RepeatedField<LockedGridInfo> TempLockedGridInfos = new RepeatedField<LockedGridInfo>();

	public static readonly RepeatedField<RuleInfo> DefaultRuleInfos = new RepeatedField<RuleInfo>();

	public static RepeatedField<RuleInfo> TempRuleInfos = new RepeatedField<RuleInfo>();

	public static readonly RepeatedField<GridType> DefaultGridTypes = new RepeatedField<GridType>();

	public static RepeatedField<GridType> TempGridTypes = new RepeatedField<GridType>();

	public static readonly RepeatedField<TerrainAction> DefaultTerrainActions = new RepeatedField<TerrainAction>();

	public static RepeatedField<TerrainAction> TempTerrainActions = new RepeatedField<TerrainAction>();

	public static readonly RepeatedField<TripodGroupLevelInfo> DefaultTripodGroupLevelInfos = new RepeatedField<TripodGroupLevelInfo>();

	public static RepeatedField<TripodGroupLevelInfo> TempTripodGroupLevelInfos = new RepeatedField<TripodGroupLevelInfo>();

	public static readonly RepeatedField<UnLockWayPointIfno> DefaultUnLockWayPointIfnos = new RepeatedField<UnLockWayPointIfno>();

	public static RepeatedField<UnLockWayPointIfno> TempUnLockWayPointIfnos = new RepeatedField<UnLockWayPointIfno>();

	public static readonly RepeatedField<LineSectionInfo> DefaultLineSectionInfos = new RepeatedField<LineSectionInfo>();

	public static RepeatedField<LineSectionInfo> TempLineSectionInfos = new RepeatedField<LineSectionInfo>();

	public static readonly RepeatedField<SectionShow> DefaultSectionShows = new RepeatedField<SectionShow>();

	public static RepeatedField<SectionShow> TempSectionShows = new RepeatedField<SectionShow>();

	public static readonly RepeatedField<UserGuideTriggerConditionInfo> DefaultUserGuideTriggerConditionInfos = new RepeatedField<UserGuideTriggerConditionInfo>();

	public static RepeatedField<UserGuideTriggerConditionInfo> TempUserGuideTriggerConditionInfos = new RepeatedField<UserGuideTriggerConditionInfo>();

	public static readonly RepeatedField<PoolUnlockInfo> DefaultPoolUnlockInfos = new RepeatedField<PoolUnlockInfo>();

	public static RepeatedField<PoolUnlockInfo> TempPoolUnlockInfos = new RepeatedField<PoolUnlockInfo>();

	public static readonly RepeatedField<WordFillInfo> DefaultWordFillInfos = new RepeatedField<WordFillInfo>();

	public static RepeatedField<WordFillInfo> TempWordFillInfos = new RepeatedField<WordFillInfo>();

	public static readonly RepeatedField<WDCPropRewardInfo> DefaultWDCPropRewardInfos = new RepeatedField<WDCPropRewardInfo>();

	public static RepeatedField<WDCPropRewardInfo> TempWDCPropRewardInfos = new RepeatedField<WDCPropRewardInfo>();

	public static readonly RepeatedField<XianJianGenerateBuff> DefaultXianJianGenerateBuffs = new RepeatedField<XianJianGenerateBuff>();

	public static RepeatedField<XianJianGenerateBuff> TempXianJianGenerateBuffs = new RepeatedField<XianJianGenerateBuff>();

	public static readonly RepeatedField<XianJianGenerateEnemy> DefaultXianJianGenerateEnemys = new RepeatedField<XianJianGenerateEnemy>();

	public static RepeatedField<XianJianGenerateEnemy> TempXianJianGenerateEnemys = new RepeatedField<XianJianGenerateEnemy>();

	public static readonly RepeatedField<DamageRewardInfo> DefaultDamageRewardInfos = new RepeatedField<DamageRewardInfo>();

	public static RepeatedField<DamageRewardInfo> TempDamageRewardInfos = new RepeatedField<DamageRewardInfo>();

	public static readonly RepeatedField<XiyouWeightItem> DefaultXiyouWeightItems = new RepeatedField<XiyouWeightItem>();

	public static RepeatedField<XiyouWeightItem> TempXiyouWeightItems = new RepeatedField<XiyouWeightItem>();

	public static readonly RepeatedField<XiyouConditionInfo> DefaultXiyouConditionInfos = new RepeatedField<XiyouConditionInfo>();

	public static RepeatedField<XiyouConditionInfo> TempXiyouConditionInfos = new RepeatedField<XiyouConditionInfo>();

	public static readonly RepeatedField<XiyouChooseEffectItemInfo> DefaultXiyouChooseEffectItemInfos = new RepeatedField<XiyouChooseEffectItemInfo>();

	public static RepeatedField<XiyouChooseEffectItemInfo> TempXiyouChooseEffectItemInfos = new RepeatedField<XiyouChooseEffectItemInfo>();
}
