namespace BlackJack.ConfigData;

public static class ConfigDataPreInitStaticCacheCleaner
{
	public static void ClearConfigDataCacheForGM()
	{
		ClearPreInitFlagForGM();
		ClearPreInitHelperCacheForGM();
		ClearPreInitStaticValueForGM();
	}

	private static void ClearPreInitHelperCacheForGM()
	{
		PropertiesHelper.Instance.ClearConfigDataCacheForGM();
		SkillRangeInfoHelper.ClearConfigDataCacheForGM();
		CharPropertiesTemplateHelper.ClearConfigDataCacheForGM();
		ConfigDataFixedStoreHelper.ClearConfigDataCacheForGM();
		ConfigDataExchangeStoreHelper.ClearConfigDataCacheForGM();
		ConfigDataOldRegionHelper.ClearConfigDataCacheForGM();
		ConfigDataDiceInfoHelper.ClearConfigDataCacheForGM();
		ConfigDataFestiveValueInfo.ClearConfigDataCacheForGM();
		ConfigDataSpringFestivalPrayer.ClearConfigDataCacheForGM();
		ConfigDataSoulSortWeightInfo.ClearConfigDataCacheForGM();
		ConfigDataSoulSuhunConstInfo.ClearConfigDataCacheForGM();
		ConfigDataSoulSuhunMaterialReplaceInfo.ClearConfigDataCacheForGM();
		ConfigDataFengShenRoundChiefRelationInfo.ClearConfigDataCacheForGM();
		ConfigDataFengShenScheduleInfo.ClearConfigDataCacheForGM();
		ConfigDataFengShenLevelInfo.ClearConfigDataCacheForGM();
		ConfigDataFengShenSkillInfo.ClearConfigDataCacheForGM();
		ConfigDataEquipSeparatorKongFuModuleInfo.ClearConfigDataCacheForGM();
		ConfigDataYunShanCharSkillInfo.ClearConfigDataCacheForGM();
		ConfigDataSouShenPVPAlterEffectInfo.ClearConfigDataCacheForGM();
		ConfigDataSouShenCharacterCardInfo.ClearConfigDataCacheForGM();
		ConfigDataSouShenGuildHallMonsterRefinerInfo.ClearConfigDataCacheForGM();
		ConfigDataSouShenMonsterRefinerInfo.ClearConfigDataCacheForGM();
		ConfigDataSouShenSelectCardPoolInfo.ClearConfigDataCacheForGM();
		ConfigDataSelfBuildSectCityInfo.ClearConfigDataCacheForGM();
		ConfigDataSelfBuildSectCityLevelInfo.ClearConfigDataCacheForGM();
		ConfigDataSelfBuildSectBattleSettlementRule.ClearConfigDataCacheForGM();
		ConfigDataWuDaoCupEntryInfo.ClearConfigDataCacheForGM();
		ConfigDataWuDaoCupSectInfo.ClearConfigDataCacheForGM();
		ConfigDataWuDaoCupLevelInfo.ClearConfigDataCacheForGM();
		ConfigDataWuDaoCupProsperityInfo.ClearConfigDataCacheForGM();
		ConfigDataWuDaoCupChampionBuffInfo.ClearConfigDataCacheForGM();
	}

	private static void ClearPreInitFlagForGM()
	{
		ConfigDataBattleEventTriggerInfo.AllHasInit = false;
		ConfigDataBattleSceneActionGroup.AllHasInit = false;
		ConfigDataWinCondAndGroupInfo.AllHasInit = false;
		ConfigDataBattleSceneInfo.AllHasInit = false;
		ConfigDataActorBufInfo.AllHasInit = false;
		ConfigDataBufRankGroupInfo.AllHasInit = false;
		ConfigDataSkillInfo.AllHasInit = false;
		ConfigDataBattleAchievementInfo.AllHasInit = false;
		ConfigDataDialogueInfo.AllHasInit = false;
		ConfigDataRiftSectionInfo.AllHasInit = false;
		ConfigDataCardPoolInfo.AllHasInit = false;
		ConfigDataWeaponGradeInfo.AllHasInit = false;
		ConfigDataOperationInCamp.AllHasInit = false;
		ConfigDataSoulExtraCapacityInfo.AllHasInit = false;
		ConfigDataDailyMissionScoreRewardInfo.AllHasInit = false;
		ConfigDataGiftStoreItemInfo.AllHasInit = false;
		ConfigDataClimbTowerDifficultyInfo.AllHasInit = false;
		ConfigDataClimbTowerTalentInfo.AllHasInit = false;
		ConfigDataClimbTowerEventInfo.AllHasInit = false;
		ConfigDataClimbTowerTreasureCardItemInfo.AllHasInit = false;
		ConfigDataXianJianGameLevelInfo.AllHasInit = false;
		ConfigDataWeatherBufInfo.AllHasInit = false;
		ConfigDataEnclosureBufInfo.AllHasInit = false;
		ConfigDataNoviceLevelMissionInfo.AllHasInit = false;
		ConfigDataYunShanEventInfo.AllHasInit = false;
		ConfigDataYunShanRepeatInfo.AllHasInit = false;
		ConfigDataYunShanCharSkillInfo.AllHasInit = false;
		ConfigDataRefineDemonEntryInfo.AllHasInit = false;
		ConfigDataSBSectHuanShouCrystalTermInfo.AllHasInit = false;
		ConfigDataSBSectHuanShouCrystalInfo.AllHasInit = false;
		ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo.AllHasInit = false;
		ConfigDataSBSectHuanShouCrystalStrengthenInfo.AllHasInit = false;
		ConfigDataSBSectHuanShouCrystalTermRandInfo.AllHasInit = false;
		ConfigDataSBSectHuanShouBaseInfo.AllHasInit = false;
		ConfigDataSBSectHuanShouCrystalPlateInfo.AllHasInit = false;
		ConfigDataSBSectHuanShouResourcePointInfo.AllHasInit = false;
		ConfigDataSBSectHuanShouPrayPointInfo.AllHasInit = false;
		ConfigDataSelfBuildSectCityInfo.AllHasInit = false;
		ConfigDataSelfBuildSectCityLevelInfo.AllHasInit = false;
		ConfigDataSelfBuildSectBattleSettlementRule.AllHasInit = false;
		ConfigDataJiuruCompanionDifficultyInfo.AllHasInit = false;
		ConfigDataEightDiagramEntryInfo.AllHasInit = false;
		ConfigDataCloudGalleryEntryInfo.AllHasInit = false;
		ConfigDataFengShenRoundChiefRelationInfo.AllHasInit = false;
		ConfigDataFengShenScheduleInfo.AllHasInit = false;
		ConfigDataFengShenLevelInfo.AllHasInit = false;
		ConfigDataFengShenSkillInfo.AllHasInit = false;
		ConfigDataFestiveValueInfo.AllHasInit = false;
		ConfigDataSpringFestivalPrayer.AllHasInit = false;
		ConfigDataAccumulateSelectCardPhaseInfo.AllHasInit = false;
		ConfigDataHotSpringLevelInfo.AllHasInit = false;
		ConfigDataSoulSuhunConstInfo.AllHasInit = false;
		ConfigDataSoulSuhunMaterialReplaceInfo.AllHasInit = false;
		ConfigDataWuDaoCupEntryInfo.AllHasInit = false;
		ConfigDataWuDaoCupSectInfo.AllHasInit = false;
		ConfigDataWuDaoCupLevelInfo.AllHasInit = false;
		ConfigDataWuDaoCupProsperityInfo.AllHasInit = false;
		ConfigDataWuDaoCupChampionBuffInfo.AllHasInit = false;
		ConfigDataFishLevelInfo.m_hasAllInit = false;
	}

	private static void ClearPreInitStaticValueForGM()
	{
		ConfigDataCardGuaranteeRateGroupInfo.Group2Rate.Clear();
		ConfigDataFundInfo.OperationalActivityId2FundId.Clear();
		ConfigDataTianDiZhanJiEntryInfo.Activity2Info.Clear();
		ConfigDataStrangeMazeInfo.Activity2Info.Clear();
		ConfigDataBagInfo.CharFragmentID2CharID.Clear();
		ConfigDataSoulStoneInfo.MaxSoulNameId = 0;
		ConfigDataSoulRarityInfo.Rarity2Info.Clear();
		ConfigDataCharacterStarGrowInfo.frag2CharIds.Clear();
		ConfigDataArenaOpponentPointZoneInfo.Index2ZoneInfos.Clear();
		ConfigDataWeaponEnhanceInfo.WeaponEnhanceMaxLv = 0;
		ConfigDataArenaSeasonInfo.SeasonSortedByEndTime.Clear();
		ConfigDataCurrencyInfo.Type2Data.Clear();
		ConfigDataUnrealSeaSetting.Activity2Setting.Clear();
		ConfigDataZiLongVoucher.ZiLongVoucherId2ItemId.Clear();
		ConfigDataVIPLevel.MaxVIPLevel = 0;
		ConfigDataPeakArenaPlayOffRankingRewardInfo.RankRewardInfos.Clear();
		ConfigDataPVPLobbySetupInfo.Default = null;
		ConfigDataBossChallengeEntryHelper.EntryId2NodeIds.Clear();
		ConfigDataBossChallengeExRankRewardInfoHelper.entryId2RankRewardMailIds.Clear();
		ConfigDataBattlePassInfo.MissionId2OperationalActivityIdDic.Clear();
		ConfigDataBattlePassInfo.OperationalActivityId2BattlePassIdDic.Clear();
		ConfigDataBattlePassLevelInfo.BattlePassId2LevelInfoMap.Clear();
		ConfigDataGuildConveneInfo.MissionId2ActivityIdDic.Clear();
		ConfigDataXianJianGameLevelInfo.GroupLevel2ConfigDic.Clear();
		ConfigDataBattleReportWallAdvancedRule.Groups.Clear();
		ConfigDataWordsAuspiciousInfo.FillableWordIdList.Clear();
		ConfigDataAbysslChallengeInfo.Default = null;
		ConfigDataAbysslChallengeExtInfo.Default = null;
		ConfigDataSelfBuildSectHomeStyleInfo.DefaultHomeStyleId = 0;
		ConfigDataSBSectReputationInfo.ReputationSeasonId2SeasonInfoMap.Clear();
		ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo.s_CommonEvolutionInfoDict.Clear();
		ConfigDataSBSectHuanShouCrystalStrengthenInfo.s_Level2ConfDict.Clear();
		ConfigDataSBSectHuanShouCrystalStrengthenInfo.s_LevelNeedAccumulateExpDict.Clear();
		ConfigDataSBSectHuanShouCrystalStrengthenInfo.MaxLevel = 1;
		ConfigDataSBSectHuanShouBaseInfo.s_SeasonHuanShouBaseList.Clear();
		ConfigDataSBSectHuanShouCrystalPlateInfo.s_SeasonHuanShouCrystalPlateList.Clear();
		ConfigDataSBSectHuanShouResourcePointInfo.s_SeasonHuanShouResourcePointList.Clear();
		ConfigDataSBSectHuanShouPrayPointInfo.s_SeasonHuanShouPrayPoinList.Clear();
		ConfigDataSouShenConstInfo.ConstValue = null;
		ConfigDataSouShenCardGameRuleInfo.Instance = null;
		ConfigDataSouShenPVPConstInfo.ConstValue = null;
		ConfigDataXiyouConstInfo.ConstValue = null;
		ConfigDataEquipSeparatorTypeInfo.PVPConst = null;
		ConfigDataEquipSeparatorTypeInfo.PVPOldWorldConst = null;
		ConfigDataCharacterKillEffectInfo.s_unlockItemId2EffectIdDict.Clear();
		ConfigDataAbyssReappearContent.ActivityId2ContentDict.Clear();
		ConfigDataCloudGalleryEntryInfo.ActivityId2EntryInfoDict.Clear();
		ConfigDataCliqueChallengeSMatchInfo.ActivityId2ContentDict.Clear();
		ConfigDataCliqueChallengeSMatchChallengeInfo.ActivityId2ContentDict.Clear();
		ConfigDataGDTribulationChallengeInfo.ActivityId2ContentDict.Clear();
		ConfigDataBotGameBattleHelperSetupInfo.Setup = null;
	}
}
