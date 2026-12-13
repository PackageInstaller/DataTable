using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.UtilityTools;
using Google.Protobuf.Collections;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBGamePlayerProcessingMissionBase : IGameEventPipeListener, ILBGamePlayerProcessingMissionBase
{
	protected ProcessingMissionInfo m_readOnlyInfo;

	protected ConfigDataMissionInfo m_config;

	private GameEventIdDefine _0024xKb;

	private List<GameEventIdDefine> _0024XKb;

	protected IGamePlayerEnvBase m_gamePlayerEnvBase;

	protected IGamePlayerCompMissionBase m_owner;

	public LBGamePlayerProcessingMissionBase(ProcessingMissionInfo _1, IGamePlayerCompMissionBase _1, IGamePlayerEnvBase _1)
	{
		m_owner = _1;
		m_gamePlayerEnvBase = _1;
		m_config = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1.m_id);
		m_readOnlyInfo = _1;
		_0024Aac();
	}

	protected bool _0024LYB()
	{
		if (!_0024OZB())
		{
			return true;
		}
		if (_0024TzB())
		{
			return true;
		}
		if (m_gamePlayerEnvBase._0024Jpd() >= m_config.EndTime)
		{
			return true;
		}
		return false;
	}

	protected int _0024mYB(int _1, MissionCompleteCondInfo _1)
	{
		switch (_1.CondType)
		{
		case MissionCompleteCondType.MissionCompleteCondType_TimeOut:
			if (UnnaturalTimeCalculator._0024SMb(m_gamePlayerEnvBase._0024Jpd()) >= _1.P1)
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_TimeSection:
		{
			int num11 = UnnaturalTimeCalculator._0024SMb(m_gamePlayerEnvBase._0024Jpd());
			if (num11 < _1.P1 || num11 >= _1.P2)
			{
				return 0;
			}
			return 1;
		}
		case MissionCompleteCondType.MissionCompleteCondType_PlayerLevel:
			return m_gamePlayerEnvBase._0024VdD();
		case MissionCompleteCondType.MissionCompleteCondType_RiftWinTimes:
		case MissionCompleteCondType.MissionCompleteCondType_SelectCard:
		case MissionCompleteCondType.MissionCompleteCondType_ConsumeCrystal:
		case MissionCompleteCondType.MissionCompleteCondType_ConsumeGold:
		case MissionCompleteCondType.MissionCompleteCondType_ConsumeEnergy:
		case MissionCompleteCondType.MissionCompleteCondType_CrystalBuyEngeryTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnchantmentTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingLevelUpTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterUseAddExpItem:
		case MissionCompleteCondType.MissionCompleteCondType_FriendInviteNums:
		case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimes:
		case MissionCompleteCondType.MissionCompleteCondType_ArenaConsecutiveWin:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteDelegateMission:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteMission:
		case MissionCompleteCondType.MissionCompleteCondType_SecretsVictoryTimes:
		case MissionCompleteCondType.MissionCompleteCondType_WayPointEventFortuitousTimes:
		case MissionCompleteCondType.MissionCompleteCondType_SpecialWayPointEventFortuitousTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerLevelTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteDelegateMissionNums:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteQualityDelegateMissionNums:
		case MissionCompleteCondType.MissionCompleteCondType_ArenaTimes:
		case MissionCompleteCondType.MissionCompleteCondType_ArenaChallengeMysteryNums:
		case MissionCompleteCondType.MissionCompleteCondType_SoulStoneUpTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnhanceTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnchantment:
		case MissionCompleteCondType.MissionCompleteCondType_SelectRecipeNums:
		case MissionCompleteCondType.MissionCompleteCondType_ComposeItemNums:
		case MissionCompleteCondType.MissionCompleteCondType_ResetSkillNums:
		case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesWithoutCareer:
		case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesOnlyRarity:
		case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesWithoutRarity:
		case MissionCompleteCondType.MissionCompleteCondType_BattleWinWithinTurn:
		case MissionCompleteCondType.MissionCompleteCondType_JoinGuildExpeditionNums:
		case MissionCompleteCondType.MissionCompleteCondType_GuildSharedAssistNums:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteMountainChapterTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueMission:
		case MissionCompleteCondType.MissionCompleteCondType_ComposeSeal:
		case MissionCompleteCondType.MissionCompleteCondType_HaveSeal:
		case MissionCompleteCondType.MissionCompleteCondType_CompletedHalloweenNums:
		case MissionCompleteCondType.MissionCompleteCondType_CompletedHalloweenGroupNums:
		case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesWithoutActorSign:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteOldRegionTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithBattleTurn:
		case MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithAliveCount:
		case MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithSupportAffixCount:
		case MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithSpecialAffix:
		case MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithoutSpecialAffix:
		case MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaTwoWaySpecialAffix:
		case MissionCompleteCondType.MissionCompleteCondType_PlayerLoginDays:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponEnhanceNum:
		case MissionCompleteCondType.MissionCompleteCondType_CompletedDangerFortuitousNum:
		case MissionCompleteCondType.MissionCompleteCondType_TributeShrineNum:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteAllDailyMissionNum:
		case MissionCompleteCondType.MissionCompleteCondType_Recharge:
		case MissionCompleteCondType.MissionCompleteCondType_BuyItemFromFixedStore:
		case MissionCompleteCondType.MissionCompleteCondType_BattleWithTeamNum:
		case MissionCompleteCondType.MissionCompleteCondType_ShareNum:
		case MissionCompleteCondType.MissionCompleteCondType_GetFootprint:
		case MissionCompleteCondType.MissionCompleteCondType_ShilipoGameLevel:
		case MissionCompleteCondType.MissionCompleteCondType_CompletePeakArenaBattle:
		case MissionCompleteCondType.MissionCompleteCondType_KillShilipoGameMonster:
		case MissionCompleteCondType.MissionCompleteCondType_KillShilipoGameBuffMonster:
		case MissionCompleteCondType.MissionCompleteCondType_ShilipoGameHighestKillNum:
		case MissionCompleteCondType.MissionCompleteCondType_ShilipoGameCompletedNum:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteClimbTowerEvent:
		case MissionCompleteCondType.MissionCompleteCondType_FinishClimbTower:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteJiuruTowerNum:
		case MissionCompleteCondType.MissionCompleteCondType_CondenseStarCrystal:
		case MissionCompleteCondType.MissionCompleteCondType_ConsumeCurrency:
		case MissionCompleteCondType.MissionCompleteCondType_CompletedHomeMusicGameSong:
		case MissionCompleteCondType.MissionCompleteCondType_FinishBossChallengeExNum:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueChallengeSweepNum:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteUnrealSeaSection:
		case MissionCompleteCondType.MissionCompleteCondType_BuyItemFromFixedStoreNums:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterHomeAchievementCompletedCount:
		case MissionCompleteCondType.MissionCompleteCondType_GuildWarJoinCount:
		case MissionCompleteCondType.MissionCompleteCondType_SoulRemakeCount:
		case MissionCompleteCondType.MissionCompleteCondType_SoulRedefineCount:
		case MissionCompleteCondType.MissionCompleteCondType_ActivityActiveValue:
		case MissionCompleteCondType.MissionCompleteCondType_PinBallMachineNum:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterDelegateMissionNum:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateEvent:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateLevel:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateEventTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateEventTimesSpecificType:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateBattleEventTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateLevelTimes:
		case MissionCompleteCondType.MissionCompleteCondType_UseTearlessGateItemTimesSpecificType:
		case MissionCompleteCondType.MissionCompleteCondType_CostTearlessGateItemTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AccRefineDemonCompleteBonusOrder:
		case MissionCompleteCondType.MissionCompleteCondType_RefineDemonSingleGameCompleteOrder:
		case MissionCompleteCondType.MissionCompleteCondType_RefineDemonSingleGameCompleteBonusOrder:
		case MissionCompleteCondType.MissionCompleteCondType_RefineDemonFinishTimes:
		case MissionCompleteCondType.MissionCompleteCondType_RefineDemonSingleGameReachScore:
		case MissionCompleteCondType.MissionCompleteCondType_AccRefineDemonCompleteOrder:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateLevelTimesWithFabao:
		case MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyUseItemCount:
		case MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyUseFaBaoCount:
		case MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyThroughLayer:
		case MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyCompleteEvent:
		case MissionCompleteCondType.MissionCompleteCondType_FriendAidUseComplete:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteHomeTravelTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteAbyssChallengeBattleTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueChallengeTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteAppointTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteSwordCompetitionPointTimes:
		case MissionCompleteCondType.MissionCompleteCondType_GainDailyMissionScore:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteMissionNumWhenWaitConfirm:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteSpecificWorldWayPointTimes:
		case MissionCompleteCondType.MissionCompleteCondType_AbysslChallengeNewSweepFinish:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteWayPointTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteWayPoint:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_MoziBattleScene:
		case MissionCompleteCondType.MissionCompleteCondType_MoziBattleGroup:
		case MissionCompleteCondType.MissionCompleteCondType_MoziBattleAchievement:
		case MissionCompleteCondType.MissionCompleteCondType_MoziRoundTurn:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_HaveSoulStone:
			return m_gamePlayerEnvBase._0024csD((Rarity)_1.P2, _1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_ArenaPoints:
			return m_gamePlayerEnvBase._0024SBD();
		case MissionCompleteCondType.MissionCompleteCondType_CompleteRiftChapter:
			if (!m_gamePlayerEnvBase._0024YrD(_1.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteWayPointEvent:
			if (!m_gamePlayerEnvBase._0024LrD(_1.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_BattleAchievement:
			if (!m_gamePlayerEnvBase._0024ufd(_1.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteRiftSection:
			if (!m_gamePlayerEnvBase._0024aRD(_1.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteSecretsSection:
			if (!m_gamePlayerEnvBase._0024hSD((SecretsCopyType)_1.P1, _1.P2))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_JoinGuild:
			if (!m_gamePlayerEnvBase._0024YSD())
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteAllDailyMission:
			return _0024tzB();
		case MissionCompleteCondType.MissionCompleteCondType_AccRiftWinTimes:
			if (_1.P1 == 0)
			{
				return (int)m_gamePlayerEnvBase._0024WkD(StatisticalDataType.RiftWin, -1);
			}
			if (_1.P1 == 1)
			{
				return (int)m_gamePlayerEnvBase._0024WkD(StatisticalDataType.RiftWin, 0);
			}
			if (_1.P1 == 2)
			{
				return (int)m_gamePlayerEnvBase._0024WkD(StatisticalDataType.RiftWin, 1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_AccSelectCard:
			if (_1.P1 == 0)
			{
				return (int)m_gamePlayerEnvBase._0024WkD(StatisticalDataType.SelectCard, -1);
			}
			if (_1.P1 == 1)
			{
				return (int)m_gamePlayerEnvBase._0024WkD(StatisticalDataType.SelectCard, 1);
			}
			if (_1.P1 == 2)
			{
				return (int)m_gamePlayerEnvBase._0024WkD(StatisticalDataType.SelectCard, 2);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_AccSelectCardRatiyCharacter:
			return (int)m_gamePlayerEnvBase._0024WkD(StatisticalDataType.SelectCardCharacter, _1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_AccPlayerLoginDays:
			return (int)m_gamePlayerEnvBase._0024wkD(StatisticalDataType.PlayerLoginDay);
		case MissionCompleteCondType.MissionCompleteCondType_AccConsumeCrystal:
			return (int)m_gamePlayerEnvBase._0024WkD(StatisticalDataType.CurrencyConsume, 2);
		case MissionCompleteCondType.MissionCompleteCondType_AccConsumeGold:
			return (int)m_gamePlayerEnvBase._0024WkD(StatisticalDataType.CurrencyConsume, 1);
		case MissionCompleteCondType.MissionCompleteCondType_AccConsumeEnergy:
			return (int)m_gamePlayerEnvBase._0024wkD(StatisticalDataType.EnergyConsume);
		case MissionCompleteCondType.MissionCompleteCondType_AccCrystalBuyEngeryTimes:
			return (int)m_gamePlayerEnvBase._0024wkD(StatisticalDataType.EnergyBuy);
		case MissionCompleteCondType.MissionCompleteCondType_AccFriendInviteNums:
			return (int)m_gamePlayerEnvBase._0024wkD(StatisticalDataType.FriendInvite);
		case MissionCompleteCondType.MissionCompleteCondType_FriendNums:
			return m_gamePlayerEnvBase._0024BAD();
		case MissionCompleteCondType.MissionCompleteCondType_AccArenaWinTimes:
			return (int)m_gamePlayerEnvBase._0024wkD(StatisticalDataType.ArenaWin);
		case MissionCompleteCondType.MissionCompleteCondType_AccArenaConsecutiveWin:
			return (int)m_gamePlayerEnvBase._0024wkD(StatisticalDataType.ArenaConsecutiveVictory);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterLearnSkill:
			return 0;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterLevelNums:
			return m_gamePlayerEnvBase._0024frD((IStaticActor staticActor) => staticActor._0024fbC() >= _1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStarNums:
			return m_gamePlayerEnvBase._0024frD((IStaticActor staticActor) => staticActor._0024FbC() >= _1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterNums:
			return m_gamePlayerEnvBase._0024frD();
		case MissionCompleteCondType.MissionCompleteCondType_CharacterRatiyNums:
			return m_gamePlayerEnvBase._0024frD((IStaticActor staticActor) => staticActor._0024IbC() == (Rarity)_1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterRatiyCareerNums:
			return m_gamePlayerEnvBase._0024frD((IStaticActor staticActor) => staticActor._0024ibC() == (CareerType)_1.P1 && staticActor._0024IbC() == (Rarity)_1.P2);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerMaxGradeNums:
			return m_gamePlayerEnvBase._0024frD((IStaticActor staticActor) => staticActor._0024Whd());
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerGrade:
			return 0;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipSectionNums:
			return m_gamePlayerEnvBase._0024grD(_1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingNums:
			return m_gamePlayerEnvBase._0024FrD(_1.P1, _1.P2);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingTotalLevelNums:
			return m_gamePlayerEnvBase._0024frD((IStaticActor staticActor) => staticActor._0024tgd() >= _1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_AccCharacterJoinBattle:
			return (int)m_gamePlayerEnvBase._0024zkD(_1.P1, CharStatisticalDataType.JoinBattle);
		case MissionCompleteCondType.MissionCompleteCondType_DistrictPrestigeLevelNums:
			return m_gamePlayerEnvBase._0024zRD((PrestigeLevel)_1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_DistrictPrestigeLevel:
			if ((int)m_gamePlayerEnvBase._0024rRD((DistrictType)_1.P1) < _1.P2)
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_AccCharacterUseAddExpItem:
			return (int)m_gamePlayerEnvBase._0024wkD(StatisticalDataType.CharacterExpItemUse);
		case MissionCompleteCondType.MissionCompleteCondType_HaveItem:
			return (int)m_gamePlayerEnvBase._0024dAe(_1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CompleteCreateLifeLvSections:
			if (!m_gamePlayerEnvBase._0024usD(SecretsCopyType.SecretsCopyType_CreateLife, _1.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteSpiritLvSections:
			if (!m_gamePlayerEnvBase._0024usD(SecretsCopyType.SecretsCopyType_SpiritLight, _1.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_AccArrestWarrantDefeatNums:
			return (int)m_gamePlayerEnvBase._0024wkD(StatisticalDataType.ArrestWarrantDefeat);
		case MissionCompleteCondType.MissionCompleteCondType_AccBattleAchievementNums:
			return m_gamePlayerEnvBase._0024UsD();
		case MissionCompleteCondType.MissionCompleteCondType_AccWayPointEventFortuitousTimes:
		{
			int num16 = (int)m_gamePlayerEnvBase._0024WkD(StatisticalDataType.WayPointEvent, 3);
			if (num16 <= m_readOnlyInfo.m_progress)
			{
				return m_readOnlyInfo.m_progress;
			}
			return num16;
		}
		case MissionCompleteCondType.MissionCompleteCondType_AccCompleteDelegateMissionNums:
			return (int)m_gamePlayerEnvBase._0024WkD(StatisticalDataType.DelegateMission, -1);
		case MissionCompleteCondType.MissionCompleteCondType_AccCompleteQualityDelegateMissionNums:
		{
			long num14 = 0L;
			for (int num15 = _1.P1; num15 <= 4; num15++)
			{
				num14 += m_gamePlayerEnvBase._0024WkD(StatisticalDataType.QualityDelegateMission, num15);
			}
			return (int)num14;
		}
		case MissionCompleteCondType.MissionCompleteCondType_AccCompleteDelegateMissionById:
		{
			int p6 = _1.P1;
			return (int)m_gamePlayerEnvBase._0024WkD(StatisticalDataType.DelegateMission, p6);
		}
		case MissionCompleteCondType.MissionCompleteCondType_AccArenaTimes:
			return (int)m_gamePlayerEnvBase._0024wkD(StatisticalDataType.ArenaBattle);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponLevelNums:
			return m_gamePlayerEnvBase._0024frD((IStaticActor staticActor) => staticActor._0024vDC() >= _1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGrade:
			if (m_gamePlayerEnvBase._0024ahD(_1.P1) == null)
			{
				return 0;
			}
			return m_gamePlayerEnvBase._0024ahD(_1.P1)._0024wDC();
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGradeNums:
			return m_gamePlayerEnvBase._0024frD((IStaticActor staticActor) => staticActor._0024wDC() + 1 >= _1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterLevel:
			if (m_gamePlayerEnvBase._0024ahD(_1.P1) == null)
			{
				return 0;
			}
			return m_gamePlayerEnvBase._0024ahD(_1.P1)._0024fbC();
		case MissionCompleteCondType.MissionCompleteCondType_AccSelectRecipeNums:
			return (int)m_gamePlayerEnvBase._0024wkD(StatisticalDataType.SelectRecipe);
		case MissionCompleteCondType.MissionCompleteCondType_AccComposeItemNums:
			Debug.Assert(_1: false, $"AccComposeItemNums枚举不能使用, 任务ID: {m_config.ID}");
			return (int)m_gamePlayerEnvBase._0024wkD(StatisticalDataType.ComposeItem);
		case MissionCompleteCondType.MissionCompleteCondType_AccDecomposeItemHeavenDustCount:
			return (int)m_gamePlayerEnvBase._0024WkD(StatisticalDataType.DecomposeItemCurrency, 7);
		case MissionCompleteCondType.MissionCompleteCondType_RiftChapterStarNums:
			return m_gamePlayerEnvBase._0024zrD(_1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_AccGuildSharedAssistNums:
			return (int)m_gamePlayerEnvBase._0024wkD(StatisticalDataType.AssistSharedDelegateMission);
		case MissionCompleteCondType.MissionCompleteCondType_AccJoinGuildExpeditionNums:
			return (int)m_gamePlayerEnvBase._0024wkD(StatisticalDataType.JoinGuildExpedition);
		case MissionCompleteCondType.MissionCompleteCondType_AccSoulStoneUpTimes:
			return (int)m_gamePlayerEnvBase._0024WkD(StatisticalDataType.SoulAddExp, _1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerGradeNums:
			return m_gamePlayerEnvBase._0024ErD(_1.P2);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStarRirityNums:
			return m_gamePlayerEnvBase._0024frD((IStaticActor staticActor) => staticActor._0024IbC() == (Rarity)_1.P2 && staticActor._0024FbC() >= _1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CompleteMissionSet:
			return _0024uzB(_1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_AccCompleteOldRegionTimes:
			switch (_1.P2)
			{
			case 0:
				return (int)m_gamePlayerEnvBase._0024WkD(StatisticalDataType.OldRegionCompletedTimes, _1.P1);
			case 1:
				return (int)m_gamePlayerEnvBase._0024WkD(StatisticalDataType.OldRegionDailyFirstCompletedTimes, _1.P1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_InMonthCardValid:
			if (!m_gamePlayerEnvBase._0024juD(_1.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_SingleCharacterStar:
			return m_gamePlayerEnvBase._0024frD((IStaticActor staticActor) => staticActor._0024QeC() == _1.P1 && staticActor._0024FbC() >= _1.P2);
		case MissionCompleteCondType.MissionCompleteCondType_CompleteMountainSeason:
			if (!m_gamePlayerEnvBase._0024luD())
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteJiuruTowerLevel:
			return m_gamePlayerEnvBase._0024hrD((JiuruTowerType)_1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_MakeMoneyGameHighestScore:
		case MissionCompleteCondType.MissionCompleteCondType_MakeMoneyGameLevel:
		case MissionCompleteCondType.MissionCompleteCondType_MakeMoneyGameCompletedCount:
		case MissionCompleteCondType.MissionCompleteCondType_KillMakeMoneyGameMonsterSignalGame:
		case MissionCompleteCondType.MissionCompleteCondType_KillMakeMoneyGameMonsterAllGame:
		case MissionCompleteCondType.MissionCompleteCondType_NotKillMakeMoneyGameMonster:
		case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceSong:
		case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceCount:
		case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceAllSongAllMode:
		case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceSongMoreThanBatterCount:
		case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceSongMoreThanBlowCount:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_PeakArenaGrade:
		{
			int p = _1.P1;
			int p2 = _1.P2;
			if (m_gamePlayerEnvBase._0024KUD(p) >= p2)
			{
				return 1;
			}
			return 0;
		}
		case MissionCompleteCondType.MissionCompleteCondType_HasSkin:
			if (m_gamePlayerEnvBase._0024MhD(_1.P1))
			{
				return 1;
			}
			return 0;
		case MissionCompleteCondType.MissionCompleteCondType_HomeCookingUnlockSpecialFood:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_AccHomeCookingAllEnergyCount:
			return (int)m_gamePlayerEnvBase._0024wkD(StatisticalDataType.HomeCookingAccHomeCookingAllEnergyCount);
		case MissionCompleteCondType.MissionCompleteCondType_AccHomeCookingFoodCompletedCount:
			return (int)m_gamePlayerEnvBase._0024wkD(StatisticalDataType.HomeCookingAccHomeCookingFoodCompletedCount);
		case MissionCompleteCondType.MissionCompleteCondType_AccHomeCookingUnlockAutoFoodCount:
			return (int)m_gamePlayerEnvBase._0024wkD(StatisticalDataType.HomeCookingAccHomeCookingUnlockAutoFoodCount);
		case MissionCompleteCondType.MissionCompleteCondType_AccHomeCookingUnlockSpecialFoodCount:
			return (int)m_gamePlayerEnvBase._0024wkD(StatisticalDataType.HomeCookingAccHomeCookingUnlockSpecialFoodCount);
		case MissionCompleteCondType.MissionCompleteCondType_StarAndRarityCharacterNum:
			if (_1.P2 == -1)
			{
				if (_1.P3 == -1)
				{
					return m_gamePlayerEnvBase._0024frD();
				}
				if (_1.P3 != -1)
				{
					return m_gamePlayerEnvBase._0024frD((IStaticActor staticActor) => staticActor._0024IbC() == (Rarity)_1.P3);
				}
			}
			if (_1.P2 != -1)
			{
				if (_1.P3 == -1)
				{
					int needStar = _1.P2;
					return m_gamePlayerEnvBase._0024frD((IStaticActor staticActor) => staticActor._0024FbC() >= needStar);
				}
				if (_1.P3 != -1)
				{
					int needStar2 = _1.P2;
					Rarity needRarity = (Rarity)_1.P3;
					return m_gamePlayerEnvBase._0024frD((IStaticActor staticActor) => staticActor._0024FbC() >= needStar2 && staticActor._0024IbC() == needRarity);
				}
			}
			return 0;
		case MissionCompleteCondType.MissionCompleteCondType_OwnEnhancedShenBingNum:
			return m_gamePlayerEnvBase._0024frD((IStaticActor staticActor) => staticActor._0024TGd() && staticActor._0024UGd());
		case MissionCompleteCondType.MissionCompleteCondType_TypeAndRarityEnchantmentScrollNum:
			return m_gamePlayerEnvBase._0024dsD(_1.P2);
		case MissionCompleteCondType.MissionCompleteCondType_CompletedMainChapterNumb:
		{
			RepeatedField<int> containerChapterIds = ConfigDataLoader.Instance.GetAllConfigDataCampaignRuleInfo().FirstOrDefault().Value.ContainerChapterIds;
			Predicate<WayPointChapterInfo> predicate = (WayPointChapterInfo wayPointChapterInfo) => wayPointChapterInfo.IsCompleted && containerChapterIds.Contains(wayPointChapterInfo.ChapterId);
			return Enumerable.Intersect(second: from wayPointChapterInfo in m_gamePlayerEnvBase._0024DsD(predicate)
				select wayPointChapterInfo.ChapterId, first: containerChapterIds).Count();
		}
		case MissionCompleteCondType.MissionCompleteCondType_TypeAndCompletdRiftChapterNumb:
			return m_gamePlayerEnvBase._0024esD(_1.P2);
		case MissionCompleteCondType.MissionCompleteCondType_CompletedRiftTypeStarNumb:
			return m_gamePlayerEnvBase._0024RsD(_1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CompletedRiftBattleAchieveNumb:
			return m_gamePlayerEnvBase._0024ssD();
		case MissionCompleteCondType.MissionCompleteCondType_CompletedSwordCompetitionChapterNumb:
			return m_gamePlayerEnvBase._0024SsD();
		case MissionCompleteCondType.MissionCompleteCondType_TypeAndCompletedCliqueChallengeLevelNumb:
			return m_gamePlayerEnvBase._0024tsD(_1.P1, _1.P2);
		case MissionCompleteCondType.MissionCompleteCondType_HistoryPeakArenaGrade:
			return m_gamePlayerEnvBase._0024gsD();
		case MissionCompleteCondType.MissionCompleteCondType_CharacterOwnSkinNumb:
		{
			List<int> list3 = (from bagItem in m_gamePlayerEnvBase._0024CsD((BagItem bagItem) => bagItem != null && bagItem.ItemConfig != null && bagItem.ItemConfig.ItemType == ItemType.ItemType_CharacterSkin)
				select bagItem.ItemConfig.FunParams.First()).ToList();
			IEnumerable<IStaticActor> enumerable3;
			if (_1.P1 == -1)
			{
				enumerable3 = m_gamePlayerEnvBase._0024FsD((IStaticActor staticActor) => staticActor._0024jGd().Count > 1);
				List<int> _2 = new List<int>();
				foreach (IStaticActor item in enumerable3)
				{
					_2.AddRange(item._0024jGd());
				}
				ConfigDataLoader.Instance.GetCharacterSkinExcludeGroupSkinIds(ref _2);
				return Enumerable.Count(_2) + Enumerable.Count(list3) - enumerable3.Count();
			}
			enumerable3 = m_gamePlayerEnvBase._0024FsD((IStaticActor staticActor) => staticActor._0024QeC() == _1.P1 && staticActor._0024jGd().Count > 1);
			if (!enumerable3.Any())
			{
				return 0;
			}
			List<int> _3 = new List<int>();
			_3.AddRange(enumerable3.First()._0024jGd());
			_3.AddRange(list3);
			ConfigDataLoader.Instance.GetCharacterSkinExcludeGroupSkinIds(ref _3);
			return Enumerable.Count(_3) - 1 + Enumerable.Count(list3);
		}
		case MissionCompleteCondType.MissionCompleteCondType_OwnHeadIconNumb:
			return m_gamePlayerEnvBase._0024EsD() - 1;
		case MissionCompleteCondType.MissionCompleteCondType_OwnPetNumb:
			return m_gamePlayerEnvBase._0024fsD();
		case MissionCompleteCondType.MissionCompleteCondType_TypeAndCompletedAndWaitConfirmMissionNumb:
		{
			int num20 = 0;
			if (_1.P1 == -1)
			{
				Dictionary<int, ConfigDataCollectionBadgeRuleInfo> allConfigDataCollectionBadgeRuleInfo = ConfigDataLoader.Instance.GetAllConfigDataCollectionBadgeRuleInfo();
				List<MissionType> list2 = new List<MissionType>();
				foreach (KeyValuePair<int, ConfigDataCollectionBadgeRuleInfo> item2 in allConfigDataCollectionBadgeRuleInfo)
				{
					list2.AddRange(item2.Value.MissionTypes);
				}
				return num20 + list2.Distinct().Sum((MissionType missionType) => m_gamePlayerEnvBase._0024TsD(missionType));
			}
			RepeatedField<MissionType> missionTypes = ConfigDataLoader.Instance.GetConfigDataCollectionBadgeRuleInfo(_1.P1).MissionTypes;
			return num20 + missionTypes.Sum((MissionType missionType) => m_gamePlayerEnvBase._0024TsD(missionType));
		}
		case MissionCompleteCondType.MissionCompleteCondType_JoinActivityNumb:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_HomeCharacterLevelNums:
		{
			int num19 = 0;
			foreach (HomeTravelCharacterInfo item3 in m_gamePlayerEnvBase._0024xwD())
			{
				if (item3.Level >= _1.P2)
				{
					num19++;
				}
				if (num19 >= _1.P1)
				{
					break;
				}
			}
			return num19;
		}
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingLevelWithBigStarNums:
			return m_gamePlayerEnvBase._0024mRD(_1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterTotalBigStarNums:
			return m_gamePlayerEnvBase._0024MRD(_1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_BattleAssistCount:
			return m_gamePlayerEnvBase._0024frD((IStaticActor staticActor) => staticActor._0024aFC());
		case MissionCompleteCondType.MissionCompleteCondType_CharacterDivineWeaponLevelNums:
		{
			int num18 = 0;
			foreach (IStaticActor item4 in m_gamePlayerEnvBase._0024AhD())
			{
				if (item4._0024FJC() >= _1.P1)
				{
					num18++;
				}
				if (num18 >= _1.P2)
				{
					break;
				}
			}
			return num18;
		}
		case MissionCompleteCondType.MissionCompleteCondType_CharacterDivineWeaponUnitTypeIndexNums:
		{
			int num17 = 0;
			foreach (IStaticActor item5 in m_gamePlayerEnvBase._0024AhD())
			{
				if (item5._0024wGd((DivineWeaponEnhanceGroupType)_1.P1, _1.P2 - 1))
				{
					num17++;
				}
				if (num17 >= _1.P3)
				{
					break;
				}
			}
			return num17;
		}
		case MissionCompleteCondType.MissionCompleteCondType_CharacterDivineWeaponEnhance:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGradeTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerForceRefineLightNum:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteFishLevel:
		case MissionCompleteCondType.MissionCompleteCondType_JoinFishLevel:
		case MissionCompleteCondType.MissionCompleteCondType_AccCatchFishCount:
		case MissionCompleteCondType.MissionCompleteCondType_AccCatchFishCountWithType:
		case MissionCompleteCondType.MissionCompleteCondType_FishLevelCompleteScore:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_FishTotalScore:
			return m_gamePlayerEnvBase._0024lOD();
		case MissionCompleteCondType.MissionCompleteCondType_RefineDemonUnlockAllMaterial:
			if (!m_gamePlayerEnvBase._0024bae(_1.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_RefineDemonUnlockMaterial:
			if (!m_gamePlayerEnvBase._0024XZD(_1.P1, _1.P2))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_RefineDemonCompleteCertainOrder:
			if (!m_gamePlayerEnvBase._0024Aae(_1.P1, _1.P2))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouEnhance:
		case MissionCompleteCondType.MissionCompleteCondType_SBSectChallengeCount:
		case MissionCompleteCondType.MissionCompleteCondType_SBSectDefendCount:
		case MissionCompleteCondType.MissionCompleteCondType_SBSectOrganUpgradeCount:
		case MissionCompleteCondType.MissionCompleteCondType_SBSectOrganSurgeryStudy:
		case MissionCompleteCondType.MissionCompleteCondType_SBSectChallengeSuccessCount:
		case MissionCompleteCondType.MissionCompleteCondType_SBSectForceHighestScore:
		case MissionCompleteCondType.MissionCompleteCondType_SBSectKillOrganAccumCount:
		case MissionCompleteCondType.MissionCompleteCondType_SBSectKillCharAccumCount:
		case MissionCompleteCondType.MissionCompleteCondType_SBSectKillSpecialOrganCount:
		case MissionCompleteCondType.MissionCompleteCondType_SBSectBattleSuccessCount:
		case MissionCompleteCondType.MissionCompleteCondType_SBSectEmbattleCount:
		case MissionCompleteCondType.MissionCompleteCondType_SBSectKillBuildingCount:
		case MissionCompleteCondType.MissionCompleteCondType_SBSectKillTrapCount:
		case MissionCompleteCondType.MissionCompleteCondType_SBSectWinWithEnemyAlive:
		case MissionCompleteCondType.MissionCompleteCondType_SBSectKillAllAndMainCity3Star:
		case MissionCompleteCondType.MissionCompleteCondType_SBSectKillAllAndWinLittleCity:
		case MissionCompleteCondType.MissionCompleteCondType_SBSectOnlyWinMainCityAnd3Star:
		case MissionCompleteCondType.MissionCompleteCondType_SBSectOnlyWinLittleCityAnd3Star:
		case MissionCompleteCondType.MissionCompleteCondType_SBSectWinWithoutHuanShou:
		case MissionCompleteCondType.MissionCompleteCondType_SBSectWinAndAllCharacterAlive:
		case MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouCrystalEvolveTimes:
		case MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouCrystalReforgeTimes:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_SBSectHasOrganCount:
			return m_gamePlayerEnvBase._0024LXD((SBSectOrganInfo sBSectOrganInfo) => sBSectOrganInfo.Level >= _1.P2);
		case MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouCrystalLevel:
			return m_gamePlayerEnvBase._0024eAe();
		case MissionCompleteCondType.MissionCompleteCondType_SBSectHasHuanShouCrystalCount:
			return m_gamePlayerEnvBase._0024DAe((SBSectHuanShouCrystalItemInfo sBSectHuanShouCrystalItemInfo) => SBSectHuanShouCrystalInstance._0024SEc(sBSectHuanShouCrystalItemInfo) >= _1.P2);
		case MissionCompleteCondType.MissionCompleteCondType_SBSectEmbattleTotalUseOrganCount:
			return m_gamePlayerEnvBase._0024nXD(0, (SBSectDefenceOrganInfo sBSectDefenceOrganInfo) => sBSectDefenceOrganInfo.Level >= _1.P2);
		case MissionCompleteCondType.MissionCompleteCondType_SBSectEmbattleSingleUseOrganCount:
		{
			int num12 = 0;
			{
				foreach (KeyValuePair<int, ConfigDataSelfBuildSectCityInfo> item6 in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectCityInfo())
				{
					if ((_1.P2 != 1 || item6.Key == 1) && (_1.P2 != 2 || item6.Key != 1))
					{
						int num13 = m_gamePlayerEnvBase._0024nXD(item6.Value.ID, (SBSectDefenceOrganInfo sBSectDefenceOrganInfo) => (_1.P3 == 0 || sBSectDefenceOrganInfo._0024Mlb().Type == (SBSectOrganType)_1.P3) ? true : false);
						if (num13 > num12)
						{
							num12 = num13;
						}
					}
				}
				return num12;
			}
		}
		case MissionCompleteCondType.MissionCompleteCondType_SBSectSetShiFuCount:
			return m_gamePlayerEnvBase._0024NXD();
		case MissionCompleteCondType.MissionCompleteCondType_SBSectSetTuDiCount:
			return m_gamePlayerEnvBase._0024oXD();
		case MissionCompleteCondType.MissionCompleteCondType_SouShenFinishEventCount:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenFinishBattleCount:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenGainCardCount:
		case MissionCompleteCondType.MissionCompleteCondType_SouShenGainItemCount:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenGainCardCount2:
		case MissionCompleteCondType.MissionCompleteCondType_SouShenFinishExploreEvent2:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleKillCardAcc:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleUseCardCountCheck:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleRefinerTakeDamageCheck:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleLibCardRemainCheck:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleSummonerSameTime:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleTeamAccBuffLevel:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleCauseDamageTotal:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleRefinerLeftHpPercentCheck:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleRefinerKilledBy:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleAbsoluteDamageCause:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleHealCause:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleGuardTriggerNum:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleCoDefendTriggerNum:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleUseSpellTimes:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattlePlaceFacilityCount:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleBuffMaxLevel:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleKillCardTotal:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleKillCardOneTurn:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleCopyCardNum:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleRobCardNum:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleWithCardGroup:
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleUseCardCountAcc:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_SouShenFinishExploreEvent:
		{
			int p3 = _1.P1;
			if (p3 != 0)
			{
				if (!m_gamePlayerEnvBase._0024szD(p3))
				{
					return 0;
				}
				return 1;
			}
			int p4 = _1.P2;
			int p5 = _1.P3;
			if (p4 == 0 || p5 <= 0)
			{
				return 0;
			}
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo3 = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(p4);
			if (configDataMissionCompleteCondExtendParamInfo3 == null)
			{
				return 0;
			}
			int num9 = 0;
			int num10 = 0;
			foreach (int item7 in configDataMissionCompleteCondExtendParamInfo3.ExtendListParam)
			{
				num10++;
				if (m_gamePlayerEnvBase._0024szD(item7))
				{
					num9++;
				}
			}
			if (num9 < p5)
			{
				return 0;
			}
			return 1;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenOwnRefinerCount:
		{
			int num8 = 0;
			{
				foreach (KeyValuePair<int, ConfigDataSouShenMonsterRefinerInfo> item8 in ConfigDataLoader.Instance.GetAllConfigDataSouShenMonsterRefinerInfo())
				{
					if (item8.Value.CharacterId != 0 && m_gamePlayerEnvBase._0024ahD(item8.Value.CharacterId) != null)
					{
						num8++;
					}
				}
				return num8;
			}
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenOwnCardGroupCount:
		{
			bool flag3 = _1.P2 > 0;
			IEnumerable<SouShenCardGroupInfo> enumerable2 = m_gamePlayerEnvBase._0024SzD();
			int num7 = 0;
			{
				foreach (SouShenCardGroupInfo item9 in enumerable2)
				{
					if (!flag3 || item9._0024ELb())
					{
						num7++;
					}
				}
				return num7;
			}
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenAnyCardGroupWithCardCount:
		{
			IEnumerable<SouShenCardGroupInfo> enumerable = m_gamePlayerEnvBase._0024SzD();
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(_1.P2);
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			if (configDataMissionCompleteCondExtendParamInfo != null)
			{
				if (configDataMissionCompleteCondExtendParamInfo.ExtendListParam.Count != 3)
				{
					DebugUtility._0024Odb("LBGamePlayerProcessingMissionBase::MissionCompleteCondType_SoushenAnyCardGroupWithCardCount, param error.");
					return 0;
				}
				num = configDataMissionCompleteCondExtendParamInfo.ExtendListParam.get_Item(0);
				num2 = configDataMissionCompleteCondExtendParamInfo.ExtendListParam.get_Item(1);
				num3 = configDataMissionCompleteCondExtendParamInfo.ExtendListParam.get_Item(2);
			}
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo2 = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(_1.P3);
			List<int> list = null;
			if (configDataMissionCompleteCondExtendParamInfo2 != null)
			{
				list = configDataMissionCompleteCondExtendParamInfo2.ExtendListParam;
			}
			int num4 = 0;
			{
				foreach (SouShenCardGroupInfo item10 in enumerable)
				{
					int num5 = 0;
					if (num == 0 || num == 1)
					{
						foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in item10.CharacterCards)
						{
							SouShenCardGroupCharacterInfo value = characterCard.Value;
							int num6 = value._0024aLb() * 100;
							if (_0024BZB(value.Id, num2, num3, list, num6))
							{
								num5++;
							}
						}
					}
					if (num == 0 || num == 2)
					{
						foreach (KeyValuePair<int, int> monsterCardId in item10.MonsterCardIds)
						{
							if (_0024BZB(monsterCardId.Key, num2, num3, list))
							{
								num5 += monsterCardId.Value;
							}
						}
					}
					if (num == 0 || num == 3)
					{
						foreach (KeyValuePair<int, int> spellCardId in item10.SpellCardIds)
						{
							if (_0024BZB(spellCardId.Key, num2, num3, list))
							{
								num5 += spellCardId.Value;
							}
						}
					}
					if (num5 > num4)
					{
						num4 = num5;
					}
				}
				return num4;
			}
		}
		case MissionCompleteCondType.MissionCompleteCondType_SouShenFengYaoUnlockCount:
			return m_gamePlayerEnvBase._0024tzD();
		case MissionCompleteCondType.MissionCompleteCondType_CompleteXiyouEvent:
		case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGame:
		case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGameWithRelic:
		case MissionCompleteCondType.MissionCompleteCondType_StudyXiyouFaculty:
		case MissionCompleteCondType.MissionCompleteCondType_OpenXiyouCardPack:
		case MissionCompleteCondType.MissionCompleteCondType_UseXiyouGold:
		case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGameLimitWayPointType:
		case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouBattleLimitTurnCount:
		case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGameLimitCardCount:
		case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGameLimitRelicCount:
		case MissionCompleteCondType.MissionCompleteCondType_XiyouBattleUseCardTimes:
		case MissionCompleteCondType.MissionCompleteCondType_XiyouBattleMillingCount:
		case MissionCompleteCondType.MissionCompleteCondType_XiyouBattleUseCardInTurn:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteXiyouEvent2:
		case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGame2:
		case MissionCompleteCondType.MissionCompleteCondType_SouShenGuildBattle:
		case MissionCompleteCondType.MissionCompleteCondType_SouShenBossBattle:
		case MissionCompleteCondType.MissionCompleteCondType_SouShenPVPBattle:
		case MissionCompleteCondType.MissionCompleteCondType_XiyouBossBattle:
		case MissionCompleteCondType.MissionCompleteCondType_OpenXiyouCardPack2:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteCreateLifeSpecialLv:
			if (!m_gamePlayerEnvBase._0024hSD(SecretsCopyType.SecretsCopyType_CreateLife, _1.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteJiuruTowerSpecialLv:
			if (!m_gamePlayerEnvBase._0024GrD((JiuruTowerType)_1.P1, _1.P2))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_FaBaoChallengeStarNums:
			return m_gamePlayerEnvBase._0024CND(_1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_FengShenTrainingPropReachAt:
		{
			bool flag2 = false;
			IEnumerable<FengShenTrainingPropertyType> source2 = m_gamePlayerEnvBase._0024XND(_1.P2);
			if (_1.P1 == -1)
			{
				if (source2.Count() > 0)
				{
					flag2 = true;
				}
			}
			else if (source2.Contains((FengShenTrainingPropertyType)_1.P1))
			{
				flag2 = true;
			}
			if (!flag2)
			{
				return 0;
			}
			return 1;
		}
		case MissionCompleteCondType.MissionCompleteCondType_FengShenTrainingInstructionAt:
		{
			bool flag = false;
			IEnumerable<int> source = m_gamePlayerEnvBase._0024yND(_1.P2);
			if (_1.P1 == -1)
			{
				if (source.Count() > 0)
				{
					flag = true;
				}
			}
			else if (source.Contains(_1.P1))
			{
				flag = true;
			}
			if (!flag)
			{
				return 0;
			}
			return 1;
		}
		case MissionCompleteCondType.MissionCompleteCondType_FengShenDoInstructionTimes:
		case MissionCompleteCondType.MissionCompleteCondType_FengShenPracticeNodeNum:
		case MissionCompleteCondType.MissionCompleteCondType_FengShenCompleteMapEvent:
		case MissionCompleteCondType.MissionCompleteCondType_FengShenDynamicInstructionTimes:
		case MissionCompleteCondType.MissionCompleteCondType_FengShenBattleFinish:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringStartGame:
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringFinishGame:
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringFinishSpecifiedLevelAndScore:
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringFinishSpecifiedLevelAndWishCount:
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringTotalCollectFeeling:
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringTotalFinishWishCount:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringGetFeelingRoleNums:
			return m_gamePlayerEnvBase._0024fxD(_1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringGetFeelingSpecifiedRole:
			return m_gamePlayerEnvBase._0024FxD(_1.P2);
		case MissionCompleteCondType.MissionCompleteCondType_ConsumeItem:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_SuhunTimes:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_PeakArenaPlusWinTimes:
		case MissionCompleteCondType.MissionCompleteCondType_PeakArenaPlusCompleteTimes:
		case MissionCompleteCondType.MissionCompleteCondType_PeakArenaOldWorldWinTimes:
		case MissionCompleteCondType.MissionCompleteCondType_PeakArenaOldWorldCompleteTimes:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_RelicBattleComplete:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_CTriditionalStyleStatisticData:
		case MissionCompleteCondType.MissionCompleteCondType_CTriditionalStyleLevelFinish:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_CTriditionalStyleStatisticData2:
			return m_gamePlayerEnvBase._0024hxD(_1.P1, _1.P2);
		case MissionCompleteCondType.MissionCompleteCondType_PKAchieveEffectSingle:
		case MissionCompleteCondType.MissionCompleteCondType_PKAchieveKillOrDieTotal:
		case MissionCompleteCondType.MissionCompleteCondType_PKAchieveWinTotal:
		case MissionCompleteCondType.MissionCompleteCondType_PKAchieveKillNumOneRound:
		case MissionCompleteCondType.MissionCompleteCondType_PKAchieveRoundSingle:
		case MissionCompleteCondType.MissionCompleteCondType_PKAchieveWinWhenLeftChars:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_PKAchieveWinStreak:
			if (m_gamePlayerEnvBase._0024ixD(_1.P3, _1.P2 == 1) < _1.P1)
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_JiuRuProBattleFinish:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuEquipTalismans:
		case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuBattleRate:
		case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuChallengeLevelTotalDamge:
		case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuBigLevelBattleAchievements:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuLevelPass:
			if (!m_gamePlayerEnvBase._0024TYD(_1.P1, _1.P2))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiGetHandbook:
			return m_gamePlayerEnvBase._0024eZD(_1.P2, _1.P3, _1.P4);
		case MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiMasterWin:
			return m_gamePlayerEnvBase._0024EZD(_1.P2);
		case MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryEndingTimes:
		case MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryFinishEnding:
		case MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryLongLive:
		case MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryFinishEvent:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_OldWorldClassisWeeklyCurrencyGet:
		case MissionCompleteCondType.MissionCompleteCondType_FriendGiveReputation:
		case MissionCompleteCondType.MissionCompleteCondType_DelegateGuidAssist:
		case MissionCompleteCondType.MissionCompleteCondType_OldWorldClassisTreasureBoxGet:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_SimulationGameDays:
			return m_gamePlayerEnvBase._0024mYD();
		case MissionCompleteCondType.MissionCompleteCondType_SimulationGameGetInComes:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_SimulationGameFamePoints:
			return m_gamePlayerEnvBase._0024MYD();
		case MissionCompleteCondType.MissionCompleteCondType_SimulationGameRecuitActors:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_SimulationGameShowTunes:
			return m_gamePlayerEnvBase._0024NYD();
		default:
			DebugUtility._0024Pdb("GetCondProgress Not Set, type={0}", _1.CondType);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterAchievementPointsNums:
			break;
		}
		return 0;
	}

	protected void _0024MYB(GameEvent _1)
	{
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.PlayerLoginDay:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_PlayerLoginDays);
			break;
		case GameEventIdDefine.AddItem:
			_0024oYB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CharacterInnerPowerGradeUp:
			_0024pYB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CharacterEquipEnhance:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnhanceTimes);
			break;
		case GameEventIdDefine.CompleteMission:
			_0024PYB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.MissionWaitForConfirm:
			_0024qYB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CharacterLevelUp:
			_0024QYB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CharacterWeaponLevelUp:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponEnhanceNum);
			break;
		case GameEventIdDefine.CharacterWeaponGradeUp:
			if (m_config.CompleteCondList.Count > 0)
			{
				MissionCompleteCondType condType = m_config.CompleteCondList.get_Item(0).CondType;
				if (condType == MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGradeTimes)
				{
					_0024NYB(condType);
				}
			}
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_ComposeItemNums);
			break;
		case GameEventIdDefine.DivineWeaponEnhanceUpgrade:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_CharacterDivineWeaponEnhance);
			break;
		case GameEventIdDefine.CharacterInnerForceRefineOne:
		{
			GameEventDefault gameEventDefault11 = _1 as GameEventDefault;
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_CharacterInnerForceRefineLightNum, gameEventDefault11.m_p2);
			break;
		}
		case GameEventIdDefine.CharacterEquipEnchantment:
			_0024xYB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.DelegateMissionCompleted:
			_0024WYB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.RiftSectionPass:
			_0024SYB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.CurrencyChange:
			_0024rYB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SelectCard:
			_0024sYB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.EnergyChange:
			_0024RYB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.FriendInvite:
		{
			GameEventDefault gameEventDefault10 = _1 as GameEventDefault;
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_FriendInviteNums, gameEventDefault10.m_p1);
			break;
		}
		case GameEventIdDefine.ArenaBattle:
			_0024TYB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.CharacterStargazingLevelUp:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingLevelUpTimes);
			break;
		case GameEventIdDefine.CharacterUseAddExpItem:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_CharacterUseAddExpItem);
			break;
		case GameEventIdDefine.CompleteBattleAchievement:
			_0024wYB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SecretsVictory:
			_0024tYB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.CompleteWayPointEvent:
			_0024XYB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.Mozi:
			_0024yYB(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.TripodSelect:
		{
			GameEventDefault gameEventDefault9 = _1 as GameEventDefault;
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_SelectRecipeNums, gameEventDefault9.m_p1);
			break;
		}
		case GameEventIdDefine.ComposeSoul:
		case GameEventIdDefine.ComposeSpecial:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_ComposeItemNums);
			break;
		case GameEventIdDefine.SoulAddExp:
			_0024BzB(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.ArenaMysteryBattle:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_ArenaChallengeMysteryNums);
			break;
		case GameEventIdDefine.BattleWinWithinTurn:
			_0024YYB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.JoinGuildExpedition:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_JoinGuildExpeditionNums);
			break;
		case GameEventIdDefine.AssistSharedDelegateMission:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_GuildSharedAssistNums);
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_DelegateGuidAssist);
			break;
		case GameEventIdDefine.ComposeSeal:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_ComposeItemNums);
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_ComposeSeal);
			break;
		case GameEventIdDefine.CompleteMountainChapter:
			_0024zYB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CompletedCliqueMission:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueMission);
			break;
		case GameEventIdDefine.HalloweenBattleFinish:
			_0024ZYB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.HalloweenBattleNewGroupComplete:
			_0024azB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.OldRegionBattle:
			_0024AzB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.BuddhaChallengeComplete:
			_0024bzB(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.ShrineFinishTribute:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_TributeShrineNum);
			break;
		case GameEventIdDefine.BuyItemFromFixedStore:
			_0024czB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.PlayerRecharge:
			_0024CzB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CharacterAchievementGetReward:
			_0024dzB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.Share:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_ShareNum);
			break;
		case GameEventIdDefine.BattleWithTeam:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_BattleWithTeamNum);
			break;
		case GameEventIdDefine.ShilipoGameLevelUp:
			_0024DzB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.PeakArenaCompleteBattle:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_CompletePeakArenaBattle);
			break;
		case GameEventIdDefine.PeakArenaPlusCompleteBattle:
			if ((_1 as GameEventDefault).m_p1 == 1)
			{
				_0024NYB(MissionCompleteCondType.MissionCompleteCondType_PeakArenaPlusWinTimes);
			}
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_PeakArenaPlusCompleteTimes);
			break;
		case GameEventIdDefine.PeakArenaOldWorldCompleteBattle:
			if ((_1 as GameEventDefault).m_p1 == 1)
			{
				_0024NYB(MissionCompleteCondType.MissionCompleteCondType_PeakArenaOldWorldWinTimes);
			}
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_PeakArenaOldWorldCompleteTimes);
			break;
		case GameEventIdDefine.ShilipoGameComplete:
			_0024ezB(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.ShilipoGameHighestKillCountChange:
			_0024EzB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.ClimbTowerEventCompleted:
			_0024fzB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.ClimbTowerFinish:
			_0024FzB(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.JiuruTowerVictory:
		case GameEventIdDefine.JiuruTowerSweepFinished:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_CompleteJiuruTowerNum);
			break;
		case GameEventIdDefine.StarCrystalCondense:
		{
			GameEventDefault gameEventDefault8 = _1 as GameEventDefault;
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_CondenseStarCrystal, gameEventDefault8.m_p1);
			break;
		}
		case GameEventIdDefine.LionDanceCompleted:
			_0024QzB(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.MakeMoneyCompleted:
			_0024NzB(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.HomeMusicGameSongComplete:
			_0024UzB(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.HomeCookingComplete:
			_0024mzB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.HomeDailyMissionCompleted:
			_0024nzB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.BossChallengeExClearLevel:
			_0024vzB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CliqueChallengeSweepFinished:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueChallengeSweepNum);
			break;
		case GameEventIdDefine.UnrealSeaSectionComplete:
			_0024VzB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SoulRedefine:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_SoulRedefineCount);
			break;
		case GameEventIdDefine.SoulRemake:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_SoulRemakeCount);
			break;
		case GameEventIdDefine.GuildBattleUseTeam:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_GuildWarJoinCount);
			break;
		case GameEventIdDefine.OperationalActivityAdded:
			if ((from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataTianDiJourneyMilestoneActivityInfo()
				select keyValuePair.Key).ToList().Contains((_1 as GameEventDefault).m_p1))
			{
				_0024NYB(MissionCompleteCondType.MissionCompleteCondType_JoinActivityNumb);
			}
			break;
		case GameEventIdDefine.AddActivityActiveValue:
		{
			GameEventDefault gameEventDefault7 = _1 as GameEventDefault;
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_ActivityActiveValue, gameEventDefault7.m_p1);
			break;
		}
		case GameEventIdDefine.DrawPinBallMachine:
		{
			GameEventDefault gameEventDefault6 = _1 as GameEventDefault;
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_PinBallMachineNum, gameEventDefault6.m_p1);
			break;
		}
		case GameEventIdDefine.AcceptCharacterDelegateMission:
		{
			GameEventDefault gameEventDefault5 = _1 as GameEventDefault;
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_CharacterDelegateMissionNum, gameEventDefault5.m_p1);
			break;
		}
		case GameEventIdDefine.TearlessGateCompleteEvent:
			_0024gzB(_1 as GameEventDefault);
			_0024GzB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.TearlessGateCompleteLevel:
			_0024hzB(_1 as EnumableGameEvent);
			_0024HzB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.TearlessGateCompleteGame:
			_0024izB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.TearlessGateUseItem:
			_0024IzB(_1 as EnumableGameEvent);
			_0024jzB(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.TearlessGateUseFaBao:
			_0024JzB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.TearlessGateCostItem:
			_0024kzB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.FishGameFinished:
			_0024KzB(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.YunShanRefineDemonMiniGameFinish:
		{
			ObjectGameEvent objectGameEvent = _1 as ObjectGameEvent;
			_0024lzB(objectGameEvent);
			break;
		}
		case GameEventIdDefine.FriendAidUseComplete:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_FriendAidUseComplete);
			break;
		case GameEventIdDefine.HomeTravelEnd:
			_0024wzB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.AbysslChallengeBattleFinish:
			_0024WzB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.AbysslChallengeSweepFinish:
			_0024xzB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.AbysslChallengeNewSweepFinish:
			_0024XzB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SBSectChallenge:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_SBSectChallengeCount);
			break;
		case GameEventIdDefine.SBSectDefendSuccess:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_SBSectDefendCount);
			break;
		case GameEventIdDefine.SBSectOrganUpgrade:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_SBSectOrganUpgradeCount);
			break;
		case GameEventIdDefine.SBSectOrganSurgeryStudy:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_SBSectOrganSurgeryStudy);
			break;
		case GameEventIdDefine.SBSectChallengeSuccess:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_SBSectChallengeSuccessCount);
			break;
		case GameEventIdDefine.SBSectKillOrganAccum:
		{
			GameEventDefault gameEventDefault4 = _1 as GameEventDefault;
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_SBSectKillOrganAccumCount, gameEventDefault4.m_p1);
			break;
		}
		case GameEventIdDefine.SBSectKillCharAccum:
		{
			GameEventDefault gameEventDefault3 = _1 as GameEventDefault;
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_SBSectKillCharAccumCount, gameEventDefault3.m_p1);
			break;
		}
		case GameEventIdDefine.SBSectForceHighestScoreUpdate:
			_0024zzB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SBSectKillSpecialOrgan:
			_0024ZzB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SBSectBattleSuccess:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_SBSectBattleSuccessCount);
			break;
		case GameEventIdDefine.SBSectDefendEmbattle:
			_0024aZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SBSectKillBuilding:
		{
			GameEventDefault gameEventDefault2 = _1 as GameEventDefault;
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_SBSectKillBuildingCount, gameEventDefault2.m_p1);
			break;
		}
		case GameEventIdDefine.SBSectKillTrap:
		{
			GameEventDefault gameEventDefault = _1 as GameEventDefault;
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_SBSectKillTrapCount, gameEventDefault.m_p1);
			break;
		}
		case GameEventIdDefine.SBSectWinWithEnemyAlive:
			_0024bZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SBSectKillAllAndMainCity3Star:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_SBSectKillAllAndMainCity3Star);
			break;
		case GameEventIdDefine.SBSectKillAllAndWinLittleCity:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_SBSectKillAllAndWinLittleCity);
			break;
		case GameEventIdDefine.SBSectOnlyWinMainCityAnd3Star:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_SBSectOnlyWinMainCityAnd3Star);
			break;
		case GameEventIdDefine.SBSectOnlyWinLittleCityAnd3Star:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_SBSectOnlyWinLittleCityAnd3Star);
			break;
		case GameEventIdDefine.SBSectWinWithoutHuanShou:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_SBSectWinWithoutHuanShou);
			break;
		case GameEventIdDefine.SBSectWinAndAllCharacterAlive:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_SBSectWinAndAllCharacterAlive);
			break;
		case GameEventIdDefine.SBSectHuanShouCrystalEvolve:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouCrystalEvolveTimes);
			break;
		case GameEventIdDefine.SBSectHuanShouCrystalReforge:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouCrystalReforgeTimes);
			break;
		case GameEventIdDefine.SBSectHuanShouEnhance:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouEnhance);
			break;
		case GameEventIdDefine.BattleStatistics:
			_0024cZB(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.SouShenBattleFinish:
			_0024FZB(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.SouShenGetOriginalCard:
			_0024gZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SouShenExploreEventComplete:
			_0024GZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SouShenPVPFastCompleteBattle:
			_0024hZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CliqueChallengeVictory:
			_0024yzB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SwordCompetitionPointCompleted:
			_0024YzB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.AppointCompleted:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_CompleteAppointTimes);
			break;
		case GameEventIdDefine.DailyMissionScoreChange:
			_0024HZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.XiyouOpenCardPackage:
			_0024iZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.XiyouStudyFaculty:
			_0024IZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.XiyouUseGold:
			_0024jZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.XiyouCompleteEvent:
			_0024JZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.XiyouFinishGame:
			_0024kZB(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.XiyouFinishBattle:
			_0024KZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.XiyouBossBattleFinish:
			_0024lZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.FengShenTrainingInstructionExec:
			_0024sZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.FengShenPractice:
			_0024SZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.FengShenMapEventComplete:
			_0024tZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.FengShenBattleFinish:
			_0024TZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.HotSpringStartGame:
			_0024NYB(MissionCompleteCondType.MissionCompleteCondType_HotSpringStartGame);
			break;
		case GameEventIdDefine.HotSpringFinishGame:
			_0024LZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.ItemRemove:
			_0024OYB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.Suhun:
			_0024mZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.RelicBattleFinished:
			_0024uZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CTriditionalStyleFinished:
			_0024UZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.PeakArenaDataShow:
			_0024vZB(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.JiuRuProBattleFinished:
			_0024VZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SixXuanXuProgress:
			_0024wZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.TaiWuXiShuaiProgress:
			_0024WZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CelebrityGameFinish:
			_0024xZB(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.OldWorldClassisWeeklyCurrencyGet:
			_0024XZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.FriendGiveReputation:
			_0024yZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.OldWorldClassisTreasureBoxGet:
			_0024YZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.AssistCooperateDelegateMission:
			_0024zZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SimulationOperate:
			_0024ZZB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SimulationRecuitActor:
			_0024aac(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CharacterBattlePowerUp:
		case GameEventIdDefine.CharacterLevelUpToLevel:
		case GameEventIdDefine.CharacterStarUp:
		case GameEventIdDefine.CharacterEquipActiveSkill:
		case GameEventIdDefine.CharacterEquipPassiveSkill:
		case GameEventIdDefine.CharacterInnerPointChange:
		case GameEventIdDefine.CharacterAdd:
		case GameEventIdDefine.CharacterLearnSkill:
		case GameEventIdDefine.CharacterBigStarStargazingLevelUp:
		case GameEventIdDefine.CharacterBattle:
		case GameEventIdDefine.CharacterAchievementReached:
		case GameEventIdDefine.CharacterUnequipActiveSkill:
		case GameEventIdDefine.CharacterUnequipPassiveSkill:
		case GameEventIdDefine.CharacterTakeDownSoul:
		case GameEventIdDefine.CharacterInlaySoul:
		case GameEventIdDefine.CharacterBattleStatistics:
		case GameEventIdDefine.TopFiveBattlePowerUpdate:
		case GameEventIdDefine.TopFifteenBattlePowerUpdate:
		case GameEventIdDefine.ChampionCharBattlePowerUpdate:
		case GameEventIdDefine.CharacterUpdate:
		case GameEventIdDefine.CharacterFetterGroupUp:
		case GameEventIdDefine.CharSkinChange:
		case GameEventIdDefine.CharAddSkin:
		case GameEventIdDefine.CharSkillEffectChange:
		case GameEventIdDefine.PlayerLevelUp:
		case GameEventIdDefine.BoxEnergyChange:
		case GameEventIdDefine.DistrictPrestigeLevelUp:
		case GameEventIdDefine.HeadIconUpdate:
		case GameEventIdDefine.ChangeName:
		case GameEventIdDefine.ArrestWarrantDefeat:
		case GameEventIdDefine.PlayerLogout:
		case GameEventIdDefine.PlayerLogin:
		case GameEventIdDefine.PlayerEnterGameEnd:
		case GameEventIdDefine.DecomposeItemCurrencyCount:
		case GameEventIdDefine.ReceiveFriendLikes:
		case GameEventIdDefine.BusinessCardSet:
		case GameEventIdDefine.WeChatOfficialAccountsFollow:
		case GameEventIdDefine.SurveyCommit:
		case GameEventIdDefine.BuyItemFromGiftStore:
		case GameEventIdDefine.CharacterTakeDownJewelry:
		case GameEventIdDefine.FriendChange:
		case GameEventIdDefine.ArenaBattlePointsChange:
		case GameEventIdDefine.OperationalActivityRemoved:
		case GameEventIdDefine.OperationalActivityStarted:
		case GameEventIdDefine.UserSummaryUpdate:
		case GameEventIdDefine.AddGuildConveneContribution:
		case GameEventIdDefine.AddPet:
		case GameEventIdDefine.AddHeadFrame:
		case GameEventIdDefine.AddTitleId:
		case GameEventIdDefine.AddBadge:
		case GameEventIdDefine.SetCharacterShowSwitch:
		case GameEventIdDefine.AccCurrencyConsume:
		case GameEventIdDefine.AccEnergyConsume:
		case GameEventIdDefine.AccPlayerLoginDay:
		case GameEventIdDefine.AccSelectCard:
		case GameEventIdDefine.AccRiftWin:
		case GameEventIdDefine.AccCrystalBuyEngeryTimes:
		case GameEventIdDefine.AccCharacterUseAddExpItem:
		case GameEventIdDefine.AccArenaWin:
		case GameEventIdDefine.AccArenaConsecutiveWin:
		case GameEventIdDefine.AccFriendInvaite:
		case GameEventIdDefine.AccSelectCardCharacter:
		case GameEventIdDefine.AccSecretsVictory:
		case GameEventIdDefine.AccArrestWarrantDefect:
		case GameEventIdDefine.AccWayPointEventTimes:
		case GameEventIdDefine.AccBattleAchievementNums:
		case GameEventIdDefine.AccDelegateMissionNums:
		case GameEventIdDefine.AccArenaBattle:
		case GameEventIdDefine.AccSelectRecipe:
		case GameEventIdDefine.AccComposeItem:
		case GameEventIdDefine.AccDecomposeItemCurrency:
		case GameEventIdDefine.AccAssistSharedDelegateMission:
		case GameEventIdDefine.AccJoinGuildExpedition:
		case GameEventIdDefine.AccSoulLevelUp:
		case GameEventIdDefine.AccCharacterBattle:
		case GameEventIdDefine.AccCharacterDelegateMission:
		case GameEventIdDefine.AccCharacterRiftWin:
		case GameEventIdDefine.AccCharacterArenaWin:
		case GameEventIdDefine.AccCharacterSecretsWin:
		case GameEventIdDefine.AccCharacterWayPointEvent:
		case GameEventIdDefine.AccCharacterAssociationBattleWin:
		case GameEventIdDefine.AccCharacterGuard:
		case GameEventIdDefine.AccCharacterDoubleAttack:
		case GameEventIdDefine.AccCharacterChasingStrike:
		case GameEventIdDefine.AccCharacterAttackFast:
		case GameEventIdDefine.AccCharacterDodge:
		case GameEventIdDefine.AccCharacterCritical:
		case GameEventIdDefine.AccCharacterCooperateAttack:
		case GameEventIdDefine.AccCharacterDamage:
		case GameEventIdDefine.AccCharacterBeDamaged:
		case GameEventIdDefine.AccCharacterHeal:
		case GameEventIdDefine.AccCharacterUseSkill:
		case GameEventIdDefine.AccCharacterTreasureBoxes:
		case GameEventIdDefine.AccCharacterInnerGradeUp:
		case GameEventIdDefine.RechargeCurrency:
		case GameEventIdDefine.DailyRiftWin:
		case GameEventIdDefine.DailyDelegate:
		case GameEventIdDefine.DailyArenaWin:
		case GameEventIdDefine.DailyEnergyConsume:
		case GameEventIdDefine.DailySecretsVictory:
		case GameEventIdDefine.CampDialogComplete:
		case GameEventIdDefine.CampPlayerLevelUp:
		case GameEventIdDefine.RiftTotalStarCountUp:
		case GameEventIdDefine.RiftTotalAchievementCountUp:
		case GameEventIdDefine.RiftChapterUnlock:
		case GameEventIdDefine.PublishCooperateDelegateMission:
		case GameEventIdDefine.PublishSharedDelegateMission:
		case GameEventIdDefine.GuildExpeditionBossFightStart:
		case GameEventIdDefine.JoinGuild:
		case GameEventIdDefine.QuitGuild:
		case GameEventIdDefine.GuildAppoint:
		case GameEventIdDefine.GuildImpeach:
		case GameEventIdDefine.ChairmanTransfer:
		case GameEventIdDefine.GuildExpeditionBossRewardStart:
		case GameEventIdDefine.GuildDisappoint:
		case GameEventIdDefine.GuildDisband:
		case GameEventIdDefine.GuildMemberActivityPointAdd:
		case GameEventIdDefine.KickOutGuild:
		case GameEventIdDefine.PictureAlbumUnLock:
		case GameEventIdDefine.CampDiaryScenarioGroupUnlock:
		case GameEventIdDefine.BuyDecreaseMissionTime:
		case GameEventIdDefine.RefreshWeeklyMission:
		case GameEventIdDefine.UnrealSeaBattleLevelCompelte:
		case GameEventIdDefine.ArenaSeasonRefresh:
		case GameEventIdDefine.MoziStoryComplete:
		case GameEventIdDefine.MoziBossComplete:
		case GameEventIdDefine.MoziTotalScoreChanged:
		case GameEventIdDefine.ChasmGlobalEventListUpdate:
		case GameEventIdDefine.ChasmBegin:
		case GameEventIdDefine.ChasmEnd:
		case GameEventIdDefine.OldRegionCopyScore:
		case GameEventIdDefine.OldRegionLevelScore:
		case GameEventIdDefine.AccOldRegionBattle:
		case GameEventIdDefine.BuddhaChallengeLevelGroupHighestDifficultyUp:
		case GameEventIdDefine.BuddhaChallengeLevelGroupHighestScoreUp:
		case GameEventIdDefine.ActivityCampDialogComplete:
		case GameEventIdDefine.ActivityCampLevelUp:
		case GameEventIdDefine.BossChallengeEntryHistoryMaxScore:
		case GameEventIdDefine.PeakArenaGradeUp:
		case GameEventIdDefine.PeakArenaFlagSet:
		case GameEventIdDefine.PeakArenaFlagClear:
		case GameEventIdDefine.PeakArenaInfoUpdate:
		case GameEventIdDefine.PeakArenaIndexUpdate:
		case GameEventIdDefine.BattlePassStart:
		case GameEventIdDefine.TearlessGateVictory:
		case GameEventIdDefine.DivineWeaponEnhance:
		case GameEventIdDefine.DivineWeaponAchievementBattleFinished:
		case GameEventIdDefine.DivineWeaponAchievementDialogComplete:
		case GameEventIdDefine.DivineWeaponSkillLevelChange:
		case GameEventIdDefine.CardPoolOpen:
		case GameEventIdDefine.FundIdChanged:
		case GameEventIdDefine.ReceiveAllFundRewards:
		case GameEventIdDefine.GuildBattleAttackVictory:
		case GameEventIdDefine.GuildBattlePVEVictory:
		case GameEventIdDefine.HomeBuildingUpgrade:
		case GameEventIdDefine.HomeStoreLevelUpgrade:
		case GameEventIdDefine.HomeFlowerPoolNodeUnlock:
		case GameEventIdDefine.AccHomeCookingComplete:
		case GameEventIdDefine.HomePlantComplete:
		case GameEventIdDefine.HomeTravelStart:
		case GameEventIdDefine.GiveGift:
		case GameEventIdDefine.RecoverItem:
		case GameEventIdDefine.HomeCharacterAddExp:
		case GameEventIdDefine.BossChallengeExBestResult:
		case GameEventIdDefine.CliqueChallengeCollectFinished:
		case GameEventIdDefine.CliqueChallengeVictorySMatch:
		case GameEventIdDefine.AbysslChallengeTopDamage:
		case GameEventIdDefine.AbysslChallengeNewTopDamage:
		case GameEventIdDefine.AbysslChallengeNewBattleFinish:
		case GameEventIdDefine.TianDiZhanJiEntryHistoryMaxScore:
		case GameEventIdDefine.EquipBadge:
		case GameEventIdDefine.TrophyAdd:
		case GameEventIdDefine.YunShanEventFinish:
		case GameEventIdDefine.FaBaoLevelUp:
		case GameEventIdDefine.FaBaoCarryUpgrage:
		case GameEventIdDefine.SBSectPlaqueStyleChange:
		case GameEventIdDefine.SBSectGetOrgan:
		case GameEventIdDefine.SBSectSetShiFu:
		case GameEventIdDefine.SBSectSetTuDi:
		case GameEventIdDefine.PreviewLevelBattleVictory:
		case GameEventIdDefine.SouShenDayPeriodChange:
		case GameEventIdDefine.SouShenCardGroupSave:
		case GameEventIdDefine.SouShenGuildHallMonsterRefinerUnlock:
		case GameEventIdDefine.StarShiftCharacterLevelUp:
		case GameEventIdDefine.ULRBoxUpgrade:
		case GameEventIdDefine.FaBaoChallengeBattleFinished:
		case GameEventIdDefine.AbyssReappearTopDamage:
		case GameEventIdDefine.AbyssReappearBattleFinish:
		case GameEventIdDefine.FengShenTrainingInstructionUpgrade:
		case GameEventIdDefine.GDTribulationBattleFinished:
		case GameEventIdDefine.GDTribulationChallengeBattleFirstPass:
		case GameEventIdDefine.EquipSeparator_Reset:
		case GameEventIdDefine.EquipSeparator_CharChanged:
		case GameEventIdDefine.ReInforceUnlock:
			break;
		}
	}

	protected DateTime _0024nYB()
	{
		return m_gamePlayerEnvBase._0024Jpd();
	}

	private void _0024NYB(MissionCompleteCondType _1, int _1 = 1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			if (m_config.CompleteCondList.get_Item(i).CondType == _1)
			{
				_0024nZB(i, _1);
			}
		}
	}

	private void _0024oYB(GameEventDefault _1)
	{
		int p = _1.m_p1;
		int p2 = _1.m_p2;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.m_p1);
		if (configDataItemInfo == null)
		{
			return;
		}
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_HaveSeal)
			{
				if (configDataItemInfo.ItemType == ItemType.ItemType_Recipe && (missionCompleteCondInfo.P1 == 0 || configDataItemInfo.Rarity == (Rarity)missionCompleteCondInfo.P1))
				{
					_0024nZB(i, _1.m_p2);
				}
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SouShenGainItemCount)
			{
				int p3 = missionCompleteCondInfo.P2;
				int p4 = missionCompleteCondInfo.P3;
				if (p3 != p || p4 != (int)configDataItemInfo.ItemType)
				{
					break;
				}
				if (p2 > 0)
				{
					_0024nZB(i, _1.m_p2);
				}
			}
		}
	}

	private void _0024OYB(GameEventDefault _1)
	{
		int p = _1.m_p1;
		int p2 = _1.m_p2;
		if (ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.m_p1) == null)
		{
			return;
		}
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ConsumeItem && missionCompleteCondInfo.P1 == p)
			{
				_0024nZB(i, p2);
			}
		}
	}

	private void _0024pYB(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CharacterInnerLevelTimes && (missionCompleteCondInfo.P1 == 0 || missionCompleteCondInfo.P1 == _1.m_p1))
			{
				_0024nZB(i, 1);
			}
		}
	}

	private void _0024PYB(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteMission && missionCompleteCondInfo.P1 == _1.m_p1)
			{
				_0024NZB(i, 1);
			}
		}
	}

	private void _0024qYB(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteAllDailyMissionNum)
			{
				if (ConfigDataLoader.Instance.GetPlayerDailyMissionCompleteTaskList().Contains(_1.m_p1) && _0024tzB() == 1)
				{
					_0024nZB(i, 1);
				}
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteMissionNumWhenWaitConfirm && _1.m_p1 == missionCompleteCondInfo.P1)
			{
				_0024nZB(i, 1);
			}
		}
	}

	private void _0024QYB(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			m_config.CompleteCondList.get_Item(i);
		}
	}

	private void _0024rYB(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (_1.m_p2 < 0 && (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ConsumeGold || missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ConsumeCrystal))
			{
				_0024nZB(i, -_1.m_p2);
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ConsumeCurrency && _1.m_p1 == missionCompleteCondInfo.P1 && _1.m_p2 < 0)
			{
				_0024nZB(i, -_1.m_p2);
			}
		}
	}

	private void _0024RYB(GameEventDefault _1)
	{
		GameFunctionType p = (GameFunctionType)_1.m_p2;
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (_1.m_p1 < 0)
			{
				if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ConsumeEnergy)
				{
					_0024nZB(i, -_1.m_p1);
				}
			}
			else if (_1.m_p1 > 0 && missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CrystalBuyEngeryTimes && p == GameFunctionType.GameFunctionType_BuyEnergy)
			{
				_0024nZB(i, 1);
			}
		}
	}

	private void _0024sYB(EnumableGameEvent _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType != MissionCompleteCondType.MissionCompleteCondType_SelectCard)
			{
				continue;
			}
			ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(_1.m_p1);
			if (configDataCardPoolInfo != null)
			{
				if (missionCompleteCondInfo.P1 == 0)
				{
					_0024nZB(i, _1.m_p3);
				}
				else if ((configDataCardPoolInfo.PoolType == CardPoolType.CardPoolType_Free && missionCompleteCondInfo.P1 == 1) || (configDataCardPoolInfo.PoolType == CardPoolType.CardPoolType_Crystal && missionCompleteCondInfo.P1 == 2))
				{
					_0024nZB(i, _1.m_p3);
				}
			}
		}
	}

	private void _0024SYB(EnumableGameEvent _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType != MissionCompleteCondType.MissionCompleteCondType_RiftWinTimes)
			{
				continue;
			}
			if (missionCompleteCondInfo.P1 == 0)
			{
				_0024nZB(i, 1);
				continue;
			}
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1.m_p1);
			if (configDataRiftSectionInfo != null && ((missionCompleteCondInfo.P1 == 1 && configDataRiftSectionInfo.ChapterInfo.Hard == RiftChapterDifficult.RiftChapterDifficult_Normal) || (missionCompleteCondInfo.P2 == 2 && configDataRiftSectionInfo.ChapterInfo.Hard == RiftChapterDifficult.RiftChapterDifficult_Hard)))
			{
				_0024nZB(i, 1);
			}
		}
	}

	private void _0024tYB(EnumableGameEvent _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SecretsVictoryTimes && _1.m_p1 == missionCompleteCondInfo.P1)
			{
				_0024nZB(i, 1);
			}
		}
	}

	private void _0024TYB(EnumableGameEvent _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ArenaTimes)
		{
			_0024nZB(num, 1);
		}
		else
		{
			_ = missionCompleteCondInfo.CondType;
			_ = 71;
		}
		if (_1.m_p1 == 1)
		{
			List<int> param = _1.m_param;
			switch (missionCompleteCondInfo.CondType)
			{
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimes:
			case MissionCompleteCondType.MissionCompleteCondType_ArenaConsecutiveWin:
				_0024nZB(num, 1);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesWithoutCareer:
				if (param != null && param.Count > 0)
				{
					_0024uYB((CareerType)missionCompleteCondInfo.P1, param, num);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesOnlyRarity:
				if (param != null && param.Count > 0)
				{
					_0024UYB((Rarity)missionCompleteCondInfo.P1, param, num);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesWithoutRarity:
				if (param != null && param.Count > 0)
				{
					_0024vYB((Rarity)missionCompleteCondInfo.P1, param, num);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesWithoutActorSign:
				if (param != null && param.Count > 0)
				{
					_0024VYB((ActorSign)missionCompleteCondInfo.P1, param, num);
				}
				break;
			}
		}
		else if (_1.m_p1 == 0 && missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ArenaConsecutiveWin)
		{
			_0024NZB(num, 0);
		}
		DebugUtility._0024Odb("LBGamePlayerProcessingMissionBase::OnArenaBattle, isWin={0}", _1.m_p1);
	}

	private void _0024uYB(CareerType _1, List<int> _1, int _1)
	{
		foreach (int item in _1)
		{
			IStaticActor staticActor = m_gamePlayerEnvBase._0024ahD(item);
			if (staticActor == null || staticActor._0024ibC() == _1)
			{
				return;
			}
		}
		_0024nZB(_1, 1);
	}

	private void _0024UYB(Rarity _1, List<int> _1, int _1)
	{
		foreach (int item in _1)
		{
			IStaticActor staticActor = m_gamePlayerEnvBase._0024ahD(item);
			if (staticActor == null || staticActor._0024IbC() != _1)
			{
				return;
			}
		}
		_0024nZB(_1, 1);
	}

	private void _0024vYB(Rarity _1, List<int> _1, int _1)
	{
		foreach (int item in _1)
		{
			IStaticActor staticActor = m_gamePlayerEnvBase._0024ahD(item);
			if (staticActor == null || staticActor._0024IbC() == _1)
			{
				return;
			}
		}
		_0024nZB(_1, 1);
	}

	private void _0024VYB(ActorSign _1, List<int> _1, int _1)
	{
		foreach (int item in _1)
		{
			IStaticActor staticActor = m_gamePlayerEnvBase._0024ahD(item);
			if (staticActor == null || staticActor._0024gbC() == _1)
			{
				return;
			}
		}
		_0024nZB(_1, 1);
	}

	private void _0024wYB(GameEventDefault _1)
	{
	}

	private void _0024WYB(EnumableGameEvent _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteDelegateMission && missionCompleteCondInfo.P1 == _1.m_p1)
			{
				_0024NZB(i, 1);
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteDelegateMissionNums)
			{
				_0024nZB(i, 1);
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteQualityDelegateMissionNums)
			{
				ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1.m_p1);
				if (configDataDelegateMissionInfo != null && (int)configDataDelegateMissionInfo.Quality >= missionCompleteCondInfo.P1)
				{
					_0024nZB(i, 1);
				}
			}
		}
	}

	private void _0024xYB(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnchantmentTimes)
			{
				_0024nZB(i, 1);
				continue;
			}
			_ = missionCompleteCondInfo.CondType;
			_ = 79;
		}
	}

	private void _0024XYB(EnumableGameEvent _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo condInfo = m_config.CompleteCondList.get_Item(i);
			if (condInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_WayPointEventFortuitousTimes)
			{
				ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1.m_p1);
				if (configDataWayPointEventInfo != null && configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous)
				{
					_0024nZB(i, 1);
				}
			}
			else if (condInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SpecialWayPointEventFortuitousTimes)
			{
				ConfigDataWayPointEventInfo configDataWayPointEventInfo2 = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1.m_p1);
				if (configDataWayPointEventInfo2 != null && configDataWayPointEventInfo2.EventType == WayPointEventType.WayPointEventType_Fortuitous && configDataWayPointEventInfo2.RandomEventCategoryInfo != null && configDataWayPointEventInfo2.RandomEventCategoryInfo.Exists((ConfigDataRandomEventCategoryInfo configDataRandomEventCategoryInfo) => configDataRandomEventCategoryInfo.ID == condInfo.P1))
				{
					_0024nZB(i, 1);
				}
			}
			else if (condInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteWayPointTimes || condInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteWayPoint)
			{
				ConfigDataMissionWayPointListInfo configDataMissionWayPointListInfo = ConfigDataLoader.Instance.GetConfigDataMissionWayPointListInfo(condInfo.P1);
				if (configDataMissionWayPointListInfo != null && configDataMissionWayPointListInfo.WayPointList.Contains(_1.m_p1))
				{
					DebugUtility._0024Odb("WayPoint Activity Mission {0} SUCCESS with condInfo :{1} and {2}", _0024GBe(), condInfo.P1, _1.m_p1);
					_0024nZB(i, 1);
				}
			}
			else if (condInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompletedDangerFortuitousNum)
			{
				ConfigDataWayPointEventInfo configDataWayPointEventInfo3 = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1.m_p1);
				if (configDataWayPointEventInfo3 != null && configDataWayPointEventInfo3.EventType == WayPointEventType.WayPointEventType_Fortuitous && configDataWayPointEventInfo3.IsDanger)
				{
					_0024nZB(i, 1);
				}
			}
			else if (condInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteSpecificWorldWayPointTimes)
			{
				ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(_1.m_p4);
				if (configDataWorldMapInfo == null)
				{
					break;
				}
				ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(condInfo.P2);
				if (configDataMissionCompleteCondExtendParamInfo == null || !configDataMissionCompleteCondExtendParamInfo.ExtendListParam.Contains((int)configDataWorldMapInfo.Type))
				{
					break;
				}
				ConfigDataWayPointEventInfo configDataWayPointEventInfo4 = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1.m_p1);
				if (configDataWayPointEventInfo4 == null || configDataWayPointEventInfo4.EventType == WayPointEventType.WayPointEventType_Fortuitous)
				{
					break;
				}
				_0024nZB(i, 1);
			}
		}
	}

	private void _0024yYB(ObjectGameEvent _1)
	{
		BattleRecord battleRecord = _1._0024zGb<BattleRecord>(0);
		BattleStatisticsInfo battleStatisticsInfo = _1._0024zGb<BattleStatisticsInfo>(1);
		int num = _1._0024zGb<int>(2);
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			switch (missionCompleteCondInfo.CondType)
			{
			case MissionCompleteCondType.MissionCompleteCondType_MoziBattleScene:
				if (missionCompleteCondInfo.P1 == num && battleRecord.m_battleSceneId == missionCompleteCondInfo.P2)
				{
					_0024nZB(i, 1);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_MoziBattleGroup:
				if (missionCompleteCondInfo.P1 == num)
				{
					ConfigDataMoziBattleGroupInfo configDataMoziBattleGroupInfo2 = ConfigDataLoader.Instance.GetConfigDataMoziBattleGroupInfo(missionCompleteCondInfo.P2);
					if (configDataMoziBattleGroupInfo2 != null && configDataMoziBattleGroupInfo2.BattleSceneList.Contains(battleRecord.m_battleSceneId))
					{
						_0024nZB(i, 1);
					}
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_MoziBattleAchievement:
			{
				if (missionCompleteCondInfo.P1 != num)
				{
					break;
				}
				ConfigDataMoziBattleAchievementGroupInfo configDataMoziBattleAchievementGroupInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleAchievementGroupInfo(missionCompleteCondInfo.P2);
				if (battleRecord.m_achievements == null || configDataMoziBattleAchievementGroupInfo == null || configDataMoziBattleAchievementGroupInfo.BattleAchievementList == null)
				{
					break;
				}
				foreach (int achievement in battleRecord.m_achievements)
				{
					if (configDataMoziBattleAchievementGroupInfo.BattleAchievementList.Contains(achievement))
					{
						_0024nZB(i, 1);
						break;
					}
				}
				break;
			}
			case MissionCompleteCondType.MissionCompleteCondType_MoziRoundTurn:
				if (missionCompleteCondInfo.P1 == num)
				{
					ConfigDataMoziBattleGroupInfo configDataMoziBattleGroupInfo = ConfigDataLoader.Instance.GetConfigDataMoziBattleGroupInfo(missionCompleteCondInfo.P2);
					if (configDataMoziBattleGroupInfo != null && configDataMoziBattleGroupInfo.BattleSceneList != null && configDataMoziBattleGroupInfo.BattleSceneList.Contains(battleRecord.m_battleSceneId) && battleStatisticsInfo.BattleTurnCount <= missionCompleteCondInfo.P3)
					{
						_0024nZB(i, 1);
					}
				}
				break;
			default:
				DebugUtility._0024Odb("Unknown Mozi Activity Mission with {0} and condInfoType :{1}", _0024GBe(), missionCompleteCondInfo.CondType);
				break;
			}
		}
	}

	private void _0024YYB(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_BattleWinWithinTurn && missionCompleteCondInfo.P1 == _1.m_p1 && missionCompleteCondInfo.P2 >= _1.m_p2)
			{
				_0024NZB(i, 1);
			}
		}
	}

	private void _0024zYB(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType != MissionCompleteCondType.MissionCompleteCondType_CompleteMountainChapterTimes)
			{
				continue;
			}
			if (missionCompleteCondInfo.P1 == 0)
			{
				_0024nZB(i, 1);
			}
			else if (missionCompleteCondInfo.P1 > 0)
			{
				ConfigDataMountainInfo configDataMountainInfo = ConfigDataLoader.Instance.GetConfigDataMountainInfo(_1.m_p1);
				if (configDataMountainInfo != null && configDataMountainInfo.Level == missionCompleteCondInfo.P1)
				{
					_0024nZB(i, 1);
				}
			}
		}
	}

	private void _0024ZYB(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType != MissionCompleteCondType.MissionCompleteCondType_CompletedHalloweenNums)
			{
				continue;
			}
			if (missionCompleteCondInfo.P1 == 0)
			{
				_0024nZB(i, 1);
			}
			else if (missionCompleteCondInfo.P1 > 0)
			{
				ConfigDataHalloweenLevel configDataHalloweenLevel = ConfigDataLoader.Instance.GetConfigDataHalloweenLevel(_1.m_p1);
				if (configDataHalloweenLevel != null && configDataHalloweenLevel.GroupId == missionCompleteCondInfo.P1)
				{
					_0024nZB(i, 1);
				}
			}
		}
	}

	private void _0024azB(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			if (m_config.CompleteCondList.get_Item(i).CondType == MissionCompleteCondType.MissionCompleteCondType_CompletedHalloweenGroupNums)
			{
				_0024nZB(i, 1);
			}
		}
	}

	private void _0024AzB(EnumableGameEvent _1)
	{
		bool flag = _1.m_p1 == 1;
		bool flag2 = _1.m_p4 == 1;
		OldRegionCopyType p = (OldRegionCopyType)_1.m_p2;
		_ = _1.m_p3;
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (((missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteOldRegionTimes) & flag) && missionCompleteCondInfo.P1 == (int)p)
			{
				if (missionCompleteCondInfo.P2 == 0)
				{
					_0024nZB(i, 1);
				}
				else if ((missionCompleteCondInfo.P2 == 1) & flag2)
				{
					_0024nZB(i, 1);
				}
			}
		}
	}

	private void _0024bzB(ObjectGameEvent _1)
	{
		_1._0024zGb<int>(0);
		List<int> list = _1._0024zGb<List<int>>(1);
		List<int> collection = _1._0024zGb<List<int>>(2);
		int num = _1._0024zGb<int>(3);
		int num2 = _1._0024zGb<int>(4);
		int num3 = _1._0024zGb<int>(5);
		int num4 = _1._0024zGb<int>(6);
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithAliveCount)
			{
				if (num2 >= missionCompleteCondInfo.P1 && num3 >= missionCompleteCondInfo.P2 && num4 == missionCompleteCondInfo.P3)
				{
					_0024nZB(i, 1);
				}
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithBattleTurn)
			{
				if (num <= missionCompleteCondInfo.P1 && num3 >= missionCompleteCondInfo.P2 && (missionCompleteCondInfo.P3 == 0 || num4 == missionCompleteCondInfo.P3))
				{
					_0024nZB(i, 1);
				}
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithSupportAffixCount)
			{
				if (list.Count <= missionCompleteCondInfo.P1 && num3 >= missionCompleteCondInfo.P2 && num4 == missionCompleteCondInfo.P3)
				{
					_0024nZB(i, 1);
				}
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithSpecialAffix)
			{
				ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(missionCompleteCondInfo.P1);
				if (configDataMissionCompleteCondExtendParamInfo != null)
				{
					List<int> list2 = new List<int>();
					list2.AddRange(list);
					list2.AddRange(collection);
					if (list2._0024af(configDataMissionCompleteCondExtendParamInfo.ExtendListParam) && num3 >= missionCompleteCondInfo.P2 && num4 == missionCompleteCondInfo.P3)
					{
						_0024nZB(i, 1);
					}
				}
				else
				{
					DebugUtility._0024Pdb("GetConfigDataMissionCompleteCondExtendParamInfo failed, missionId={0} extendId={1}", _0024GBe(), missionCompleteCondInfo.P1);
				}
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithoutSpecialAffix)
			{
				ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo2 = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(missionCompleteCondInfo.P1);
				if (configDataMissionCompleteCondExtendParamInfo2 != null)
				{
					List<int> list3 = new List<int>();
					list3.AddRange(list);
					list3.AddRange(collection);
					if (list3._0024Af(configDataMissionCompleteCondExtendParamInfo2.ExtendListParam) && num3 >= missionCompleteCondInfo.P2 && num4 == missionCompleteCondInfo.P3)
					{
						_0024nZB(i, 1);
					}
				}
				else
				{
					DebugUtility._0024Pdb("GetConfigDataMissionCompleteCondExtendParamInfo failed, missionId={0} extendId={1}", _0024GBe(), missionCompleteCondInfo.P1);
				}
			}
			else
			{
				if (missionCompleteCondInfo.CondType != MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaTwoWaySpecialAffix)
				{
					continue;
				}
				List<int> list4 = new List<int>();
				list4.AddRange(list);
				list4.AddRange(collection);
				ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo3 = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(missionCompleteCondInfo.P1);
				ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo4 = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(missionCompleteCondInfo.P2);
				if (configDataMissionCompleteCondExtendParamInfo3 != null && configDataMissionCompleteCondExtendParamInfo4 != null)
				{
					if (list4._0024af(configDataMissionCompleteCondExtendParamInfo3.ExtendListParam) && list4._0024Af(configDataMissionCompleteCondExtendParamInfo4.ExtendListParam) && num3 >= missionCompleteCondInfo.P3 && num4 == missionCompleteCondInfo.P4)
					{
						_0024nZB(i, 1);
					}
				}
				else
				{
					DebugUtility._0024Pdb("GetConfigDataMissionCompleteCondExtendParamInfo failed, missionId={0} extendId1={1} extendId1={2}", _0024GBe(), missionCompleteCondInfo.P1, missionCompleteCondInfo.P2);
				}
			}
		}
	}

	private void _0024BzB(ObjectGameEvent _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SoulStoneUpTimes)
			{
				int num = _1._0024zGb<int>(3);
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(num);
				if (configDataItemInfo == null)
				{
					break;
				}
				if (missionCompleteCondInfo.P1 == 0 || configDataItemInfo.Rarity == (Rarity)missionCompleteCondInfo.P2)
				{
					_0024nZB(i, 1);
				}
			}
		}
	}

	private void _0024czB(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_BuyItemFromFixedStore)
			{
				if (_1.m_p1 == missionCompleteCondInfo.P1)
				{
					_0024NZB(i, 1);
				}
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_BuyItemFromFixedStoreNums && _1.m_p1 == missionCompleteCondInfo.P1)
			{
				_0024nZB(i, _1.m_p3);
			}
		}
	}

	private void _0024CzB(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			if (m_config.CompleteCondList.get_Item(i).CondType == MissionCompleteCondType.MissionCompleteCondType_Recharge)
			{
				_0024NZB(i, 1);
			}
		}
	}

	private void _0024dzB(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			if (m_config.CompleteCondList.get_Item(i).CondType == MissionCompleteCondType.MissionCompleteCondType_GetFootprint)
			{
				int footprint = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1.m_p2).Footprint;
				if (footprint > 0)
				{
					_0024nZB(i, footprint);
				}
			}
		}
	}

	private void _0024DzB(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ShilipoGameLevel && _1.m_p1 >= missionCompleteCondInfo.P1)
			{
				_0024NZB(i, 1);
			}
		}
	}

	private void _0024ezB(ObjectGameEvent _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ShilipoGameCompletedNum)
			{
				_0024nZB(i, 1);
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_KillShilipoGameBuffMonster)
			{
				Dictionary<int, int> dictionary = _1._0024zGb<Dictionary<int, int>>(0);
				if (dictionary == null)
				{
					continue;
				}
				foreach (KeyValuePair<int, int> item in dictionary)
				{
					ConfigDataXianJianGameEnemyInfo configDataXianJianGameEnemyInfo = ConfigDataLoader.Instance.GetConfigDataXianJianGameEnemyInfo(item.Key);
					if (configDataXianJianGameEnemyInfo.XianJianKilledEffectType == XianJianKilledEffectType.XianJianKilledEffectType_Buff_A || configDataXianJianGameEnemyInfo.XianJianKilledEffectType == XianJianKilledEffectType.XianJianKilledEffectType_Buff_B || configDataXianJianGameEnemyInfo.XianJianKilledEffectType == XianJianKilledEffectType.XianJianKilledEffectType_Buff_C || configDataXianJianGameEnemyInfo.XianJianKilledEffectType == XianJianKilledEffectType.XianJianKilledEffectType_Buff_D)
					{
						_0024nZB(i, item.Value);
					}
				}
			}
			else
			{
				if (missionCompleteCondInfo.CondType != MissionCompleteCondType.MissionCompleteCondType_KillShilipoGameMonster)
				{
					continue;
				}
				Dictionary<int, int> dictionary2 = _1._0024zGb<Dictionary<int, int>>(0);
				if (dictionary2 == null)
				{
					continue;
				}
				foreach (KeyValuePair<int, int> item2 in dictionary2)
				{
					if (item2.Key == missionCompleteCondInfo.P1)
					{
						_0024nZB(i, item2.Value);
					}
				}
			}
		}
	}

	private void _0024EzB(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ShilipoGameHighestKillNum && _1.m_p1 >= missionCompleteCondInfo.P1)
			{
				_0024NZB(i, 1);
			}
		}
	}

	private void _0024fzB(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteClimbTowerEvent && _1.m_p1 == missionCompleteCondInfo.P1 && _1.m_p2 == missionCompleteCondInfo.P2)
			{
				_0024NZB(i, 1);
			}
		}
	}

	private void _0024FzB(ObjectGameEvent _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_FinishClimbTower)
			{
				int num = _1._0024zGb<int>(0);
				bool flag = _1._0024zGb<List<int>>(1)?.Contains(missionCompleteCondInfo.P2) ?? false;
				if ((num == missionCompleteCondInfo.P1) & flag)
				{
					_0024NZB(i, 1);
				}
			}
		}
	}

	private void _0024gzB(GameEventDefault _1)
	{
		int p = _1.m_p1;
		ConfigDataTearlessGateGameInfo configDataTearlessGateGameInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateGameInfo(p);
		if (configDataTearlessGateGameInfo == null || !configDataTearlessGateGameInfo.MissionList.Contains(m_config.ID))
		{
			return;
		}
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			int p2 = _1.m_p2;
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(p2);
			if (configDataTearlessGateEventInfo == null)
			{
				continue;
			}
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			switch (missionCompleteCondInfo.CondType)
			{
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateEvent:
				if (p2 == missionCompleteCondInfo.P1)
				{
					_0024NZB(i, 1);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateEventTimes:
				if (p2 == missionCompleteCondInfo.P1)
				{
					_0024nZB(i, 1);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateEventTimesSpecificType:
				if (configDataTearlessGateEventInfo.EventType == (TearlessGateEventType)missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P3 == 0 || configDataTearlessGateEventInfo.SourceType == (TearlessGateEventSourceType)missionCompleteCondInfo.P3))
				{
					_0024nZB(i, 1);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateBattleEventTimes:
				if (configDataTearlessGateEventInfo.BattleEventInfo != null && configDataTearlessGateEventInfo.BattleEventInfo.MonsterType == (TearlessGateMonsterType)missionCompleteCondInfo.P1)
				{
					_0024nZB(i, 1);
				}
				break;
			}
		}
	}

	private void _0024GzB(GameEventDefault _1)
	{
		int p = _1.m_p2;
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyCompleteEvent && p == missionCompleteCondInfo.P1)
			{
				_0024nZB(i, 1);
			}
		}
	}

	private void _0024hzB(EnumableGameEvent _1)
	{
		int p = _1.m_p1;
		ConfigDataTearlessGateGameInfo configDataTearlessGateGameInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateGameInfo(p);
		if (configDataTearlessGateGameInfo == null || !configDataTearlessGateGameInfo.MissionList.Contains(m_config.ID))
		{
			return;
		}
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateLevel && _1.m_p2 >= missionCompleteCondInfo.P1)
			{
				_0024NZB(i, 1);
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateLevelTimesWithFabao && _1.m_p2 == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P3 == 0 || _1.m_param.Contains(missionCompleteCondInfo.P3)))
			{
				_0024nZB(i, 1);
			}
		}
	}

	private void _0024HzB(EnumableGameEvent _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyThroughLayer && _1.m_p2 >= missionCompleteCondInfo.P2 && _1.m_param.Contains(missionCompleteCondInfo.P1))
			{
				_0024nZB(i, 1);
			}
		}
	}

	private void _0024izB(GameEventDefault _1)
	{
		int p = _1.m_p1;
		ConfigDataTearlessGateGameInfo configDataTearlessGateGameInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateGameInfo(p);
		if (configDataTearlessGateGameInfo == null || !configDataTearlessGateGameInfo.MissionList.Contains(m_config.ID))
		{
			return;
		}
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateLevelTimes && _1.m_p2 >= missionCompleteCondInfo.P1)
			{
				_0024nZB(i, 1);
			}
		}
	}

	private void _0024IzB(EnumableGameEvent _1)
	{
		int p = _1.m_p1;
		ConfigDataTearlessGateGameInfo configDataTearlessGateGameInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateGameInfo(p);
		if (configDataTearlessGateGameInfo == null || !configDataTearlessGateGameInfo.MissionList.Contains(m_config.ID))
		{
			return;
		}
		int p2 = _1.m_p2;
		ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(p2);
		if (configDataTearlessGateItemInfo == null)
		{
			return;
		}
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_UseTearlessGateItemTimesSpecificType && configDataTearlessGateItemInfo.ItemType == (TearlessGateItemType)missionCompleteCondInfo.P1)
			{
				_0024nZB(i, 1);
			}
		}
	}

	private void _0024jzB(EnumableGameEvent _1)
	{
		int p = _1.m_p2;
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			int p2 = missionCompleteCondInfo.P1;
			int p3 = missionCompleteCondInfo.P3;
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyUseItemCount && _1.m_param.Contains(p2) && ConfigDataLoader.Instance.GetConfigDataTearlessGateItemGroupInfo(p3).Items.Contains(p))
			{
				_0024nZB(i, 1);
			}
		}
	}

	private void _0024JzB(GameEventDefault _1)
	{
		int p = _1.m_p2;
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyUseFaBaoCount && missionCompleteCondInfo.P1 == p)
			{
				_0024nZB(i, 1);
			}
		}
	}

	private void _0024kzB(GameEventDefault _1)
	{
		int p = _1.m_p1;
		ConfigDataTearlessGateGameInfo configDataTearlessGateGameInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateGameInfo(p);
		if (configDataTearlessGateGameInfo == null || !configDataTearlessGateGameInfo.MissionList.Contains(m_config.ID))
		{
			return;
		}
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CostTearlessGateItemTimes && _1.m_p2 == missionCompleteCondInfo.P1)
			{
				_0024nZB(i, _1.m_p3);
			}
		}
	}

	private void _0024KzB(ObjectGameEvent _1)
	{
		if (_1 == null)
		{
			return;
		}
		int num = _1._0024zGb<int>(0);
		int num2 = _1._0024zGb<int>(1);
		List<int> list = _1._0024zGb<List<int>>(2);
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			switch (missionCompleteCondInfo.CondType)
			{
			case MissionCompleteCondType.MissionCompleteCondType_CompleteFishLevel:
				if (num == missionCompleteCondInfo.P1)
				{
					ConfigDataFishLevelInfo configDataFishLevelInfo = ConfigDataLoader.Instance.GetConfigDataFishLevelInfo(num);
					if (configDataFishLevelInfo != null && num2 >= configDataFishLevelInfo.AimScore)
					{
						_0024NZB(i, 1);
					}
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_JoinFishLevel:
				if (num == missionCompleteCondInfo.P1)
				{
					_0024NZB(i, 1);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccCatchFishCountWithType:
			{
				int num3 = 0;
				foreach (int item in list)
				{
					if (item == missionCompleteCondInfo.P1)
					{
						num3++;
					}
				}
				if (num3 > 0)
				{
					_0024nZB(i, num3);
				}
				break;
			}
			case MissionCompleteCondType.MissionCompleteCondType_AccCatchFishCount:
				_0024nZB(i, list.Count);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FishLevelCompleteScore:
				if (num == missionCompleteCondInfo.P1 && num2 >= missionCompleteCondInfo.P2)
				{
					_0024NZB(i, 1);
				}
				break;
			}
		}
	}

	private void _0024lzB(ObjectGameEvent _1)
	{
		int num = _1._0024zGb<int>(0);
		int num2 = _1._0024zGb<int>(1);
		_1._0024zGb<int>(2);
		int num3 = _1._0024zGb<int>(3);
		int num4 = _1._0024zGb<int>(4);
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			switch (missionCompleteCondInfo.CondType)
			{
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonSingleGameReachScore:
				if (num == missionCompleteCondInfo.P1)
				{
					int num7 = _0024qZB(i);
					if (num2 > num7)
					{
						_0024NZB(i, num2);
					}
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonSingleGameCompleteBonusOrder:
				if (num == missionCompleteCondInfo.P1)
				{
					int num6 = _0024qZB(i);
					if (num4 > num6)
					{
						_0024NZB(i, num4);
					}
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonSingleGameCompleteOrder:
				if (num == missionCompleteCondInfo.P1)
				{
					int num5 = _0024qZB(i);
					if (num3 > num5)
					{
						_0024NZB(i, num3);
					}
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccRefineDemonCompleteOrder:
				if (num == missionCompleteCondInfo.P1)
				{
					_0024nZB(i, num3);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccRefineDemonCompleteBonusOrder:
				if (num == missionCompleteCondInfo.P1)
				{
					_0024nZB(i, num4);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonFinishTimes:
				if (num == missionCompleteCondInfo.P1)
				{
					_0024nZB(i, 1);
				}
				break;
			}
		}
	}

	private int _0024LzB(MissionCompleteCondInfo _1)
	{
		List<BagItem> list = new List<BagItem>();
		if (_1.P2 == -1)
		{
			foreach (BagItem item in m_gamePlayerEnvBase._0024CsD((BagItem bagItem) => bagItem.ItemConfig.ItemType == ItemType.ItemType_EnchantmentScroll))
			{
				if (!list.Exists((BagItem bagItem) => bagItem.ItemConfig.ID == item.ItemConfig.ID))
				{
					list.Add(item);
				}
			}
			return list.Count;
		}
		Rarity needRarity = (Rarity)_1.P2;
		foreach (BagItem item2 in m_gamePlayerEnvBase._0024CsD((BagItem bagItem) => bagItem.ItemConfig.Rarity == needRarity && bagItem.ItemConfig.ItemType == ItemType.ItemType_EnchantmentScroll))
		{
			if (!list.Exists((BagItem bagItem) => bagItem.ItemConfig.ID == item2.ItemConfig.ID))
			{
				list.Add(item2);
			}
		}
		return Enumerable.Count(list);
	}

	private void _0024mzB(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_HomeCookingUnlockSpecialFood)
			{
				_0024MzB(missionCompleteCondInfo, i, _1);
				break;
			}
		}
	}

	private void _0024MzB(MissionCompleteCondInfo _1, int _1, GameEventDefault _1)
	{
		int p = _1.m_p1;
		bool flag = _1.m_p5 == 1;
		if ((_1.P1 == p) & flag)
		{
			_0024nZB(_1, 1);
		}
	}

	private void _0024nzB(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			if (m_config.CompleteCondList.get_Item(i).CondType == MissionCompleteCondType.MissionCompleteCondType_CharacterHomeAchievementCompletedCount)
			{
				_0024nZB(i, 1);
				break;
			}
		}
	}

	private void _0024NzB(ObjectGameEvent _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			switch (missionCompleteCondInfo.CondType)
			{
			case MissionCompleteCondType.MissionCompleteCondType_MakeMoneyGameLevel:
				_0024qzB(_1, i);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_MakeMoneyGameCompletedCount:
				_0024nZB(i, 1);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_MakeMoneyGameHighestScore:
				_0024PzB(_1, missionCompleteCondInfo, i);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_KillMakeMoneyGameMonsterSignalGame:
				_0024pzB(_1, missionCompleteCondInfo, i);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_KillMakeMoneyGameMonsterAllGame:
				_0024OzB(_1, missionCompleteCondInfo, i);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_NotKillMakeMoneyGameMonster:
				_0024ozB(_1, missionCompleteCondInfo, i);
				break;
			}
		}
	}

	private void _0024ozB(ObjectGameEvent _1, MissionCompleteCondInfo _1, int _1)
	{
		if (!_1._0024zGb<Dictionary<int, int>>(2).ContainsKey(_1.P1))
		{
			_0024nZB(_1, 1);
		}
	}

	private void _0024OzB(ObjectGameEvent _1, MissionCompleteCondInfo _1, int _1)
	{
		Dictionary<int, int> dictionary = _1._0024zGb<Dictionary<int, int>>(2);
		if (dictionary.ContainsKey(_1.P1))
		{
			_0024nZB(_1, dictionary.get_Item(_1.P1));
		}
	}

	private void _0024pzB(ObjectGameEvent _1, MissionCompleteCondInfo _1, int _1)
	{
		Dictionary<int, int> dictionary = _1._0024zGb<Dictionary<int, int>>(2);
		if (dictionary.ContainsKey(_1.P1) && dictionary.get_Item(_1.P1) >= _1.P2)
		{
			_0024nZB(_1, 1);
		}
	}

	private void _0024PzB(ObjectGameEvent _1, MissionCompleteCondInfo _1, int _1)
	{
		if (_1._0024zGb<int>(1) >= _1.P1)
		{
			_0024nZB(_1, 1);
		}
	}

	private void _0024qzB(ObjectGameEvent _1, int _1)
	{
		int num = _1._0024zGb<int>(0);
		if (num > 0)
		{
			_0024nZB(_1, num);
		}
	}

	private void _0024QzB(ObjectGameEvent _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			switch (missionCompleteCondInfo.CondType)
			{
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceCount:
				_0024nZB(i, 1);
				return;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceSong:
				_0024SzB(_1, missionCompleteCondInfo, i);
				return;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceAllSongAllMode:
				_0024rzB(_1, i);
				return;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceSongMoreThanBatterCount:
				_0024szB(_1, missionCompleteCondInfo, i);
				return;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceSongMoreThanBlowCount:
				_0024RzB(_1, missionCompleteCondInfo, i);
				return;
			}
		}
	}

	private void _0024rzB(ObjectGameEvent _1, int _1)
	{
		if (_1._0024zGb<bool>(4))
		{
			_0024nZB(_1, 1);
		}
	}

	private void _0024RzB(ObjectGameEvent _1, MissionCompleteCondInfo _1, int _1)
	{
		int num = _1._0024zGb<int>(0);
		int num2 = _1._0024zGb<int>(3);
		if (num == _1.P1 && num2 >= _1.P2)
		{
			_0024nZB(_1, 1);
		}
	}

	private void _0024szB(ObjectGameEvent _1, MissionCompleteCondInfo _1, int _1)
	{
		int num = _1._0024zGb<int>(0);
		int num2 = _1._0024zGb<int>(2);
		if (num == _1.P1 && num2 >= _1.P2)
		{
			_0024nZB(_1, 1);
		}
	}

	private void _0024SzB(ObjectGameEvent _1, MissionCompleteCondInfo _1, int _1)
	{
		int num = _1._0024zGb<int>(0);
		int num2 = _1._0024zGb<int>(1);
		if (_1.P1 == num && _1.P2 <= num2)
		{
			_0024nZB(_1, 1);
		}
	}

	protected int _0024tzB()
	{
		foreach (int playerDailyMissionCompleteTask in ConfigDataLoader.Instance.GetPlayerDailyMissionCompleteTaskList())
		{
			if (m_gamePlayerEnvBase._0024bsD(playerDailyMissionCompleteTask, out var _) && !m_gamePlayerEnvBase._0024ZRD(playerDailyMissionCompleteTask) && !m_gamePlayerEnvBase._0024AsD(playerDailyMissionCompleteTask))
			{
				return 0;
			}
		}
		return 1;
	}

	protected bool _0024TzB()
	{
		if (!MissionHelper._0024njb(_0024FBe().MissionType))
		{
			return false;
		}
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			if (!_0024PZB(i))
			{
				return true;
			}
		}
		return false;
	}

	protected int _0024uzB(int _1)
	{
		ConfigDataMissionSetInfo configDataMissionSetInfo = ConfigDataLoader.Instance.GetConfigDataMissionSetInfo(_1);
		if (configDataMissionSetInfo == null || configDataMissionSetInfo.MissionList.Count == 0)
		{
			return 0;
		}
		foreach (int mission in configDataMissionSetInfo.MissionList)
		{
			if (!m_gamePlayerEnvBase._0024ZRD(mission) && !m_gamePlayerEnvBase._0024AsD(mission))
			{
				return 0;
			}
		}
		return 1;
	}

	protected void _0024UzB(ObjectGameEvent _1)
	{
		MusicGameSongPlayResult musicGameSongPlayResult = _1._0024zGb<MusicGameSongPlayResult>(0);
		int songId = musicGameSongPlayResult.SongId;
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType != MissionCompleteCondType.MissionCompleteCondType_CompletedHomeMusicGameSong || missionCompleteCondInfo.P1 != songId)
			{
				continue;
			}
			if (missionCompleteCondInfo.P2 == 0)
			{
				_0024NZB(i, 1);
			}
			else
			{
				if (missionCompleteCondInfo.P2 <= 0)
				{
					continue;
				}
				ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(missionCompleteCondInfo.P2);
				if (configDataMissionCompleteCondExtendParamInfo != null && configDataMissionCompleteCondExtendParamInfo.ExtendListParam.Count == 3)
				{
					if (musicGameSongPlayResult.Evaluation >= configDataMissionCompleteCondExtendParamInfo.ExtendListParam.get_Item(0) && musicGameSongPlayResult.BatterCount >= configDataMissionCompleteCondExtendParamInfo.ExtendListParam.get_Item(1) && musicGameSongPlayResult.BlowCount >= configDataMissionCompleteCondExtendParamInfo.ExtendListParam.get_Item(2))
					{
						_0024NZB(i, 1);
					}
				}
				else
				{
					DebugUtility._0024Pdb("Invalid mission CompletedHomeMusicGameSong extend, missionId={0} extendId={1}", _0024GBe(), missionCompleteCondInfo.P2);
				}
			}
		}
	}

	private void _0024vzB(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_FinishBossChallengeExNum && _1.m_p1 != 0 && missionCompleteCondInfo.P1 == _1.m_p2)
		{
			_0024nZB(num, 1);
		}
	}

	private void _0024VzB(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteUnrealSeaSection && missionCompleteCondInfo.P1 == _1.m_p1)
		{
			_0024NZB(num, 1);
		}
	}

	protected void _0024wzB(GameEventDefault _1)
	{
		if (m_config.CompleteCondList.get_Item(0).CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteHomeTravelTimes)
		{
			_0024nZB(0, 1);
		}
	}

	protected void _0024WzB(GameEventDefault _1)
	{
		if (m_config.CompleteCondList.get_Item(0).CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteAbyssChallengeBattleTimes)
		{
			_0024nZB(0, 1);
		}
	}

	protected void _0024xzB(GameEventDefault _1)
	{
		if (m_config.CompleteCondList.get_Item(0).CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteAbyssChallengeBattleTimes)
		{
			_0024nZB(0, 1);
		}
	}

	protected void _0024XzB(GameEventDefault _1)
	{
		if (m_config.CompleteCondList.get_Item(0).CondType == MissionCompleteCondType.MissionCompleteCondType_AbysslChallengeNewSweepFinish)
		{
			_0024nZB(0, 1);
		}
	}

	private void _0024yzB(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueChallengeTimes && (missionCompleteCondInfo.P1 == -1 || missionCompleteCondInfo.P1 == _1.m_p1))
		{
			_0024nZB(num, 1);
		}
	}

	private void _0024YzB(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteSwordCompetitionPointTimes && (missionCompleteCondInfo.P1 == -1 || missionCompleteCondInfo.P1 == _1.m_p1))
		{
			_0024nZB(num, 1);
		}
	}

	protected void _0024zzB(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SBSectForceHighestScore)
			{
				int num = Math.Min(_1.m_p1, missionCompleteCondInfo.P1);
				int num2 = _0024qZB(i);
				if (num > num2)
				{
					_0024NZB(i, num);
				}
			}
		}
	}

	protected void _0024ZzB(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SBSectKillSpecialOrganCount && missionCompleteCondInfo.P2 == _1.m_p1)
			{
				_0024nZB(i, _1.m_p2);
			}
		}
	}

	protected void _0024aZB(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SBSectEmbattleCount && (missionCompleteCondInfo.P2 == 0 || _1.m_p1 == missionCompleteCondInfo.P2))
			{
				_0024nZB(i, 1);
			}
		}
	}

	protected void _0024AZB(ObjectGameEvent _1)
	{
		foreach (SBSectChallengeReportCityInfo cityReport in _1._0024zGb<SBSectChallengeReportInfo>(0).CityReports)
		{
			_ = cityReport;
		}
	}

	protected void _0024bZB(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SBSectWinWithEnemyAlive && _1.m_p1 >= missionCompleteCondInfo.P2)
			{
				_0024nZB(i, 1);
			}
		}
	}

	protected bool _0024BZB(int _1, int _1, int _1, List<int> _1 = null, int _1 = 0)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		if (configDataSouShenCardInfo == null)
		{
			return false;
		}
		if (_1 != 0 && (int)configDataSouShenCardInfo.Rarity < _1)
		{
			return false;
		}
		int num = configDataSouShenCardInfo.InitCost + _1;
		if (_1 != 0 && num < _1)
		{
			return false;
		}
		if (_1 != null)
		{
			bool flag = false;
			foreach (int item in _1)
			{
				if (configDataSouShenCardInfo.Tags.Contains((SouShenTag)item))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	protected void _0024cZB(ObjectGameEvent _1)
	{
		_1._0024zGb<int>(0);
		BattleStatisticsInfo battleStatisticsInfo = _1._0024zGb<BattleStatisticsInfo>(1);
		BattleRecord battleRecord = _1._0024zGb<BattleRecord>(2);
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
		switch (missionCompleteCondInfo.CondType)
		{
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleKillCardAcc:
		{
			int p12 = missionCompleteCondInfo.P2;
			int p13 = missionCompleteCondInfo.P3;
			if (!battleStatisticsInfo.SouShenCardStats.TryGetValue("0", out var value6) || value6.CardStats == null)
			{
				break;
			}
			int num9 = 0;
			foreach (SouShenCardStat cardStat in value6.CardStats)
			{
				if (p12 == 0 || cardStat.CardType == (SouShenCardType)p12)
				{
					ConfigDataSouShenCardInfo configDataSouShenCardInfo2 = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(cardStat.CardId);
					if (configDataSouShenCardInfo2 != null && (p13 < 0 || configDataSouShenCardInfo2.InitCost >= p13 * 100))
					{
						num9++;
					}
				}
			}
			_0024nZB(0, num9);
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleUseCardCountCheck:
		{
			int p7 = missionCompleteCondInfo.P1;
			PropertyCompare.CompareOperator p8 = (PropertyCompare.CompareOperator)missionCompleteCondInfo.P2;
			int p9 = missionCompleteCondInfo.P3;
			List<int> list = null;
			if (p9 != 0)
			{
				ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(p9);
				if (configDataMissionCompleteCondExtendParamInfo != null)
				{
					list = configDataMissionCompleteCondExtendParamInfo.ExtendListParam;
				}
			}
			int num3 = 0;
			int num4 = 0;
			int num5 = int.MaxValue;
			int num6 = 0;
			int num7 = int.MaxValue;
			if (list != null)
			{
				if (list.Count >= 1)
				{
					num3 = list.get_Item(0);
				}
				if (list.Count >= 2)
				{
					num4 = list.get_Item(1) * 100;
				}
				if (list.Count >= 3)
				{
					num5 = list.get_Item(2) * 100;
				}
				if (list.Count >= 4)
				{
					num6 = list.get_Item(3);
				}
				if (list.Count >= 5)
				{
					num7 = list.get_Item(4);
				}
			}
			if (!battleStatisticsInfo.SouShenCardStats.TryGetValue(m_gamePlayerEnvBase._0024PeD(), out var value3))
			{
				break;
			}
			int num8 = 0;
			foreach (SouShenCardStat cardStat2 in value3.CardStats)
			{
				ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(cardStat2.CardId);
				if (configDataSouShenCardInfo != null && (num3 == 0 || configDataSouShenCardInfo.CardType == (SouShenCardType)num3) && cardStat2.ManaCost * 100 >= num4 && cardStat2.ManaCost * 100 <= num5 && (int)configDataSouShenCardInfo.Rarity >= num6 && (int)configDataSouShenCardInfo.Rarity <= num7)
				{
					num8++;
				}
			}
			if (PropertyCompare._0024mf(p8, num8, p7))
			{
				_0024nZB(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleRefinerLeftHpPercentCheck:
		{
			bool flag2 = missionCompleteCondInfo.P1 == 0;
			PropertyCompare.CompareOperator p15 = (PropertyCompare.CompareOperator)missionCompleteCondInfo.P2;
			int p16 = missionCompleteCondInfo.P3;
			string text2 = null;
			text2 = ((!flag2) ? "0" : m_gamePlayerEnvBase._0024PeD());
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(text2, out var value8))
			{
				int monsterRefinerHpPercent = value8.MonsterRefinerHpPercent;
				if (PropertyCompare._0024mf(p15, monsterRefinerHpPercent, p16))
				{
					_0024nZB(0, 1);
				}
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleLibCardRemainCheck:
		{
			bool flag = missionCompleteCondInfo.P1 == 0;
			PropertyCompare.CompareOperator p5 = (PropertyCompare.CompareOperator)missionCompleteCondInfo.P2;
			int p6 = missionCompleteCondInfo.P3;
			string text = null;
			text = ((!flag) ? "0" : m_gamePlayerEnvBase._0024PeD());
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(text, out var value2))
			{
				int remainLibCardCount = value2.RemainLibCardCount;
				if (PropertyCompare._0024mf(p5, remainLibCardCount, p6))
				{
					_0024nZB(0, 1);
				}
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleRefinerTakeDamageCheck:
		{
			bool flag6 = missionCompleteCondInfo.P1 == 0;
			PropertyCompare.CompareOperator p28 = (PropertyCompare.CompareOperator)missionCompleteCondInfo.P2;
			int p29 = missionCompleteCondInfo.P3;
			string text5 = null;
			text5 = ((!flag6) ? "0" : m_gamePlayerEnvBase._0024PeD());
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(text5, out var cardStatistics) && battleStatisticsInfo.PlayerStatisticsInfos.TryGetValue(text5, out var value16))
			{
				CharacterBattleStatistics characterBattleStatistics = value16.ChacterBattleStatisticsInfos.Find((CharacterBattleStatistics characterBattleStatistics2) => characterBattleStatistics2.CharId == cardStatistics.MonsterRefinerCharId && characterBattleStatistics2.MasterCharId == 0);
				int num12 = 0;
				if (characterBattleStatistics != null)
				{
					num12 = characterBattleStatistics.BeDamaged;
				}
				if (PropertyCompare._0024mf(p28, num12, p29))
				{
					_0024nZB(0, 1);
				}
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleTeamAccBuffLevel:
		{
			bool flag3 = missionCompleteCondInfo.P1 == 0;
			int p18 = missionCompleteCondInfo.P2;
			int p19 = missionCompleteCondInfo.P3;
			string text3 = null;
			text3 = ((!flag3) ? "0" : m_gamePlayerEnvBase._0024PeD());
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(text3, out var value10) && value10.TeammateAccBuffTotalLayerMap.TryGetValue(p18, out var value11) && value11 >= p19)
			{
				_0024nZB(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleSummonerSameTime:
		{
			int p17 = missionCompleteCondInfo.P1;
			string key4 = m_gamePlayerEnvBase._0024PeD();
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(key4, out var value9) && value9.MaxSummonActorExistCount >= p17)
			{
				_0024nZB(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleRefinerKilledBy:
		{
			bool flag4 = missionCompleteCondInfo.P1 == 0;
			int p21 = missionCompleteCondInfo.P2;
			int p22 = missionCompleteCondInfo.P3;
			string text4 = null;
			text4 = ((!flag4) ? "0" : m_gamePlayerEnvBase._0024PeD());
			if (!battleStatisticsInfo.SouShenCardStats.TryGetValue(text4, out var value13) || value13.MonsterRefinerKillSourceInfo == null)
			{
				break;
			}
			switch (p21)
			{
			case 1:
				if (value13.MonsterRefinerKillSourceInfo.m_srcType == DamageSourceType.Buff && value13.MonsterRefinerKillSourceInfo.m_srcParam1 == p22)
				{
					_0024nZB(0, 1);
				}
				break;
			case 2:
				if (value13.MonsterRefinerKillSourceInfo.m_srcType == DamageSourceType.Skill && value13.MonsterRefinerKillSourceInfo.m_srcParam1 == p22)
				{
					_0024nZB(0, 1);
				}
				break;
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleAbsoluteDamageCause:
		{
			int p11 = missionCompleteCondInfo.P1;
			string key2 = m_gamePlayerEnvBase._0024PeD();
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(key2, out var value5) && (int)((value5.TotalAbsoluteDamage > int.MaxValue) ? int.MaxValue : value5.TotalAbsoluteDamage) >= p11)
			{
				_0024nZB(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleHealCause:
		{
			int p20 = missionCompleteCondInfo.P1;
			string key5 = m_gamePlayerEnvBase._0024PeD();
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(key5, out var value12) && (int)((value12.TotalHeal > int.MaxValue) ? int.MaxValue : value12.TotalHeal) >= p20)
			{
				_0024nZB(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleCauseDamageTotal:
		{
			int p30 = missionCompleteCondInfo.P1;
			int p31 = missionCompleteCondInfo.P2;
			int p32 = missionCompleteCondInfo.P3;
			string key7 = m_gamePlayerEnvBase._0024PeD();
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(key7, out var value17) && p31 == 2 && value17.SkillId2Damage.TryGetValue(p32, out var value18) && value18 >= p30)
			{
				_0024nZB(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleCoDefendTriggerNum:
		{
			int p33 = missionCompleteCondInfo.P1;
			string key8 = m_gamePlayerEnvBase._0024PeD();
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(key8, out var value19) && value19.CoDefendTriggerTimes >= p33)
			{
				_0024nZB(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattlePlaceFacilityCount:
		{
			int p14 = missionCompleteCondInfo.P1;
			string key3 = m_gamePlayerEnvBase._0024PeD();
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(key3, out var value7) && value7.PlaceFacilityCount >= p14)
			{
				_0024nZB(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleGuardTriggerNum:
		{
			int p10 = missionCompleteCondInfo.P1;
			string key = m_gamePlayerEnvBase._0024PeD();
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(key, out var value4) && value4.GuardAttackTriggerTimesOneTurn >= p10)
			{
				_0024nZB(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleUseCardCountAcc:
		{
			if (!battleStatisticsInfo.SouShenCardStats.TryGetValue(m_gamePlayerEnvBase._0024PeD(), out var value14))
			{
				break;
			}
			int p23 = missionCompleteCondInfo.P2;
			int p24 = missionCompleteCondInfo.P3;
			int num10 = 0;
			if (p23 != 0)
			{
				ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo2 = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(p23);
				if (configDataMissionCompleteCondExtendParamInfo2 != null)
				{
					foreach (SouShenCardStat cardStat3 in value14.CardStats)
					{
						if (configDataMissionCompleteCondExtendParamInfo2.ExtendListParam.Contains(cardStat3.CardId))
						{
							num10++;
						}
					}
				}
			}
			if (p24 != 0)
			{
				ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo3 = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(p24);
				if (configDataMissionCompleteCondExtendParamInfo3 != null)
				{
					foreach (int spellEffect in ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(value14.MonsterRefinerId).SpellEffects)
					{
						if (configDataMissionCompleteCondExtendParamInfo3.ExtendListParam.Contains(spellEffect))
						{
							num10 += value14.MonsterRefinerSpellUseCount;
							break;
						}
					}
				}
			}
			if (num10 > 0)
			{
				_0024nZB(0, num10);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleUseSpellTimes:
		{
			int p25 = missionCompleteCondInfo.P1;
			int p26 = missionCompleteCondInfo.P2;
			int p27 = missionCompleteCondInfo.P3;
			List<int> list2 = null;
			List<int> list3 = null;
			if (p26 != 0)
			{
				ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo4 = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(p26);
				if (configDataMissionCompleteCondExtendParamInfo4 != null)
				{
					list2 = configDataMissionCompleteCondExtendParamInfo4.ExtendListParam;
				}
			}
			if (p27 != 0)
			{
				ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo5 = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(p27);
				if (configDataMissionCompleteCondExtendParamInfo5 != null)
				{
					list3 = configDataMissionCompleteCondExtendParamInfo5.ExtendListParam;
				}
			}
			string key6 = m_gamePlayerEnvBase._0024PeD();
			if (!battleStatisticsInfo.SouShenCardStats.TryGetValue(key6, out var value15))
			{
				break;
			}
			int num11 = 0;
			if (list2 != null)
			{
				foreach (SouShenCardStat cardStat4 in value15.CardStats)
				{
					if (list2.Contains(cardStat4.CardId))
					{
						num11++;
					}
				}
			}
			if (list3 != null)
			{
				ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(value15.MonsterRefinerId);
				bool flag5 = false;
				foreach (int spellEffect2 in configDataSouShenMonsterRefinerInfo.SpellEffects)
				{
					if (list3.Contains(spellEffect2))
					{
						flag5 = true;
					}
				}
				if (flag5)
				{
					num11 += value15.MonsterRefinerSpellUseCount;
				}
			}
			if (num11 >= p25)
			{
				_0024nZB(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleWithCardGroup:
		{
			PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = battleRecord.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_playerCtxKey == m_gamePlayerEnvBase._0024PeD());
			if (playerTeamBattleFormationInfo == null || playerTeamBattleFormationInfo.m_cardGroupInfo == null)
			{
				break;
			}
			int p = missionCompleteCondInfo.P1;
			int p2 = missionCompleteCondInfo.P2;
			int p3 = missionCompleteCondInfo.P3;
			int p4 = missionCompleteCondInfo.P4;
			int num = 0;
			if (p2 == 0 || p2 == 1)
			{
				foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in playerTeamBattleFormationInfo.m_cardGroupInfo.CharacterCards)
				{
					SouShenCardGroupCharacterInfo value = characterCard.Value;
					int num2 = value._0024aLb() * 100;
					if (_0024BZB(value.Id, p3, p4, null, num2))
					{
						num++;
					}
				}
			}
			if (p2 == 0 || p2 == 2)
			{
				foreach (KeyValuePair<int, int> monsterCardId in playerTeamBattleFormationInfo.m_cardGroupInfo.MonsterCardIds)
				{
					if (_0024BZB(monsterCardId.Key, p3, p4))
					{
						num += monsterCardId.Value;
					}
				}
			}
			if (p2 == 0 || p2 == 3)
			{
				foreach (KeyValuePair<int, int> spellCardId in playerTeamBattleFormationInfo.m_cardGroupInfo.SpellCardIds)
				{
					if (_0024BZB(spellCardId.Key, p3, p4))
					{
						num += spellCardId.Value;
					}
				}
			}
			if (num > p)
			{
				_0024nZB(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_XiyouBattleUseCardTimes:
			_0024eZB(_1);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_XiyouBattleMillingCount:
			_0024EZB(_1);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_XiyouBattleUseCardInTurn:
			_0024fZB(_1);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuBattleRate:
			_0024dZB(_1);
			break;
		}
	}

	private BattleResultSixXuanXuExtraInfo _0024CZB(ObjectGameEvent _1)
	{
		if (_1._0024ahb() < 4)
		{
			return null;
		}
		BattleResultExtraInfo battleResultExtraInfo = _1._0024zGb<BattleResultExtraInfo>(3);
		if (battleResultExtraInfo == null || battleResultExtraInfo._0024gCd() != BattleResultExtraInfoType.SixXuanXu)
		{
			return null;
		}
		return battleResultExtraInfo as BattleResultSixXuanXuExtraInfo;
	}

	private void _0024dZB(ObjectGameEvent _1)
	{
		BattleResultSixXuanXuExtraInfo battleResultSixXuanXuExtraInfo = _0024CZB(_1);
		if (battleResultSixXuanXuExtraInfo != null)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
			if (battleResultSixXuanXuExtraInfo.EntryId == missionCompleteCondInfo.P2 && battleResultSixXuanXuExtraInfo.MaxBattleRate >= missionCompleteCondInfo.P1)
			{
				_0024NZB(0, 1);
			}
		}
	}

	private BattleResultXiyouExtraInfo _0024DZB(ObjectGameEvent _1)
	{
		if (_1._0024ahb() < 4)
		{
			return null;
		}
		BattleResultExtraInfo battleResultExtraInfo = _1._0024zGb<BattleResultExtraInfo>(3);
		if (battleResultExtraInfo == null || battleResultExtraInfo._0024gCd() != BattleResultExtraInfoType.Xiyou)
		{
			return null;
		}
		return battleResultExtraInfo as BattleResultXiyouExtraInfo;
	}

	private void _0024eZB(ObjectGameEvent _1)
	{
		BattleResultXiyouExtraInfo battleResultXiyouExtraInfo = _0024DZB(_1);
		if (battleResultXiyouExtraInfo == null)
		{
			return;
		}
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
		if (battleResultXiyouExtraInfo.GameConfId != missionCompleteCondInfo.P1 || (missionCompleteCondInfo.P4 != -1 && battleResultXiyouExtraInfo.DifficultyLevel < missionCompleteCondInfo.P4))
		{
			return;
		}
		BattleStatisticsInfo battleStatisticsInfo = _1._0024zGb<BattleStatisticsInfo>(1);
		string key = m_gamePlayerEnvBase._0024PeD();
		if (!battleStatisticsInfo.SouShenCardStats.TryGetValue(key, out var value))
		{
			return;
		}
		int num = 0;
		int p = missionCompleteCondInfo.P2;
		List<int> list = null;
		if (p != 0)
		{
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(p);
			if (configDataMissionCompleteCondExtendParamInfo != null)
			{
				list = configDataMissionCompleteCondExtendParamInfo.ExtendListParam;
			}
		}
		foreach (SouShenCardStat cardStat in value.CardStats)
		{
			if (list == null || list.Contains(cardStat.CardId))
			{
				num++;
			}
		}
		int p2 = missionCompleteCondInfo.P3;
		if (num >= p2)
		{
			_0024nZB(0, 1);
		}
	}

	private void _0024EZB(ObjectGameEvent _1)
	{
		BattleResultXiyouExtraInfo battleResultXiyouExtraInfo = _0024DZB(_1);
		if (battleResultXiyouExtraInfo == null)
		{
			return;
		}
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
		if (battleResultXiyouExtraInfo.GameConfId != missionCompleteCondInfo.P1 || (missionCompleteCondInfo.P3 != -1 && battleResultXiyouExtraInfo.DifficultyLevel < missionCompleteCondInfo.P3))
		{
			return;
		}
		BattleStatisticsInfo battleStatisticsInfo = _1._0024zGb<BattleStatisticsInfo>(1);
		string key = m_gamePlayerEnvBase._0024PeD();
		if (battleStatisticsInfo.SouShenCardStats.TryGetValue(key, out var value))
		{
			int p = missionCompleteCondInfo.P2;
			if (value.MillingCardCount >= p)
			{
				_0024nZB(0, 1);
			}
		}
	}

	private void _0024fZB(ObjectGameEvent _1)
	{
		BattleResultXiyouExtraInfo battleResultXiyouExtraInfo = _0024DZB(_1);
		if (battleResultXiyouExtraInfo == null)
		{
			return;
		}
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
		if (battleResultXiyouExtraInfo.GameConfId != missionCompleteCondInfo.P1 || (missionCompleteCondInfo.P4 != -1 && battleResultXiyouExtraInfo.DifficultyLevel < missionCompleteCondInfo.P4))
		{
			return;
		}
		BattleStatisticsInfo battleStatisticsInfo = _1._0024zGb<BattleStatisticsInfo>(1);
		string key = m_gamePlayerEnvBase._0024PeD();
		if (!battleStatisticsInfo.SouShenCardStats.TryGetValue(key, out var value))
		{
			return;
		}
		int p = missionCompleteCondInfo.P3;
		List<int> list = null;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (p != 0)
		{
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(p);
			if (configDataMissionCompleteCondExtendParamInfo != null)
			{
				list = configDataMissionCompleteCondExtendParamInfo.ExtendListParam;
			}
		}
		foreach (SouShenCardStat cardStat in value.CardStats)
		{
			if (list == null || list.Contains(cardStat.CardId))
			{
				int playedTurn = cardStat.PlayedTurn;
				if (dictionary.TryGetValue(playedTurn, out var value2))
				{
					dictionary.set_Item(playedTurn, value2 + 1);
				}
				else
				{
					dictionary.Add(playedTurn, 1);
				}
			}
		}
		int p2 = missionCompleteCondInfo.P2;
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			if (item.Value >= p2)
			{
				_0024nZB(0, 1);
				break;
			}
		}
	}

	protected void _0024FZB(ObjectGameEvent _1)
	{
		int num = _1._0024zGb<int>(0);
		bool flag = _1._0024zGb<int>(2) > 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
		switch (missionCompleteCondInfo.CondType)
		{
		case MissionCompleteCondType.MissionCompleteCondType_SoushenFinishBattleCount:
			if (missionCompleteCondInfo.P2 != 0)
			{
				switch (missionCompleteCondInfo.P2)
				{
				default:
					return;
				case 1:
					if (num != 46)
					{
						return;
					}
					break;
				case 2:
					if (num != 45)
					{
						return;
					}
					break;
				case 3:
					if (num != 47)
					{
						return;
					}
					break;
				}
			}
			if (missionCompleteCondInfo.P3 != 0)
			{
				switch (missionCompleteCondInfo.P3)
				{
				default:
					return;
				case 1:
					if (!flag)
					{
						return;
					}
					break;
				case 2:
					if (flag)
					{
						return;
					}
					break;
				}
			}
			_0024nZB(0, 1);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_SouShenGuildBattle:
			if (flag && _1._0024zGb<int>(3) == 2 && (missionCompleteCondInfo.P2 == -1 || missionCompleteCondInfo.P2 == _1._0024zGb<int>(4)))
			{
				_0024nZB(0, 1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_SouShenBossBattle:
			if (flag && _1._0024zGb<int>(3) == 1 && (missionCompleteCondInfo.P2 == -1 || missionCompleteCondInfo.P2 == _1._0024zGb<int>(4)))
			{
				_0024nZB(0, 1);
			}
			break;
		}
	}

	protected void _0024gZB(GameEventDefault _1)
	{
		int p = _1.m_p1;
		int p2 = _1.m_p2;
		int p3 = _1.m_p3;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SoushenGainCardCount)
		{
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(missionCompleteCondInfo.P2);
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			if (configDataMissionCompleteCondExtendParamInfo != null)
			{
				if (configDataMissionCompleteCondExtendParamInfo.ExtendListParam.Count != 3)
				{
					DebugUtility._0024Odb("LBGamePlayerProcessingMissionBase::OnSouShenGetOriginalCard, param error.");
					return;
				}
				num = configDataMissionCompleteCondExtendParamInfo.ExtendListParam.get_Item(0);
				num2 = configDataMissionCompleteCondExtendParamInfo.ExtendListParam.get_Item(1);
				num3 = configDataMissionCompleteCondExtendParamInfo.ExtendListParam.get_Item(2);
			}
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo2 = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(missionCompleteCondInfo.P3);
			int p4 = missionCompleteCondInfo.P4;
			List<int> list = null;
			if (configDataMissionCompleteCondExtendParamInfo2 != null)
			{
				list = configDataMissionCompleteCondExtendParamInfo2.ExtendListParam;
			}
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p);
			if (configDataSouShenCardInfo != null && (num == 0 || configDataSouShenCardInfo.CardType == (SouShenCardType)num) && _0024BZB(p, num2, num3, list) && (p4 == 0 || p3 == p4))
			{
				_0024nZB(0, p2);
			}
		}
		else
		{
			if (missionCompleteCondInfo.CondType != MissionCompleteCondType.MissionCompleteCondType_SoushenGainCardCount2)
			{
				return;
			}
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo3 = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(missionCompleteCondInfo.P2);
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			if (configDataMissionCompleteCondExtendParamInfo3 != null)
			{
				if (configDataMissionCompleteCondExtendParamInfo3.ExtendListParam.Count != 3)
				{
					DebugUtility._0024Odb("LBGamePlayerProcessingMissionBase::OnSouShenGetOriginalCard, param error.");
					return;
				}
				num4 = configDataMissionCompleteCondExtendParamInfo3.ExtendListParam.get_Item(0);
				num5 = configDataMissionCompleteCondExtendParamInfo3.ExtendListParam.get_Item(1);
				num6 = configDataMissionCompleteCondExtendParamInfo3.ExtendListParam.get_Item(2);
			}
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo4 = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(missionCompleteCondInfo.P3);
			int p5 = missionCompleteCondInfo.P4;
			List<int> list2 = null;
			if (configDataMissionCompleteCondExtendParamInfo4 != null)
			{
				list2 = configDataMissionCompleteCondExtendParamInfo4.ExtendListParam;
			}
			ConfigDataSouShenCardInfo configDataSouShenCardInfo2 = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p);
			if (configDataSouShenCardInfo2 == null || (num4 != 0 && configDataSouShenCardInfo2.CardType != (SouShenCardType)num4) || (num5 != 0 && configDataSouShenCardInfo2.Rarity != (Rarity)num5) || (num6 != 0 && configDataSouShenCardInfo2.InitCost != num6))
			{
				return;
			}
			if (list2 != null)
			{
				bool flag = false;
				foreach (int item in list2)
				{
					if (configDataSouShenCardInfo2.Tags.Contains((SouShenTag)item))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return;
				}
			}
			if (p5 == 0 || p3 == p5)
			{
				_0024nZB(0, p2);
			}
		}
	}

	protected void _0024GZB(GameEventDefault _1)
	{
		int p = _1.m_p1;
		int p2 = _1.m_p2;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SouShenFinishEventCount)
		{
			int p3 = missionCompleteCondInfo.P2;
			int p4 = missionCompleteCondInfo.P3;
			int p5 = missionCompleteCondInfo.P4;
			ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(p);
			if (configDataSouShenExploreEventInfo != null && (p3 == 0 || configDataSouShenExploreEventInfo.Area == p3) && (p4 == 0 || configDataSouShenExploreEventInfo.TriggerType == (SouShenExploreEventTriggerType)p4) && (p5 == 0 || p2 == p5))
			{
				_0024nZB(0, 1);
			}
		}
		else
		{
			if (missionCompleteCondInfo.CondType != MissionCompleteCondType.MissionCompleteCondType_SouShenFinishExploreEvent2)
			{
				return;
			}
			int p6 = missionCompleteCondInfo.P2;
			if (p6 == 0)
			{
				DebugUtility._0024Pdb("mission config error, missionId={0} type:{1}", _0024GBe(), missionCompleteCondInfo.CondType);
				return;
			}
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(p6);
			if (configDataMissionCompleteCondExtendParamInfo == null)
			{
				DebugUtility._0024Pdb("mission config error, missionId={0} type:{1}", _0024GBe(), missionCompleteCondInfo.CondType);
			}
			else if (configDataMissionCompleteCondExtendParamInfo.ExtendListParam.Contains(p))
			{
				_0024nZB(0, 1);
			}
		}
	}

	protected void _0024hZB(GameEventDefault _1)
	{
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SouShenPVPBattle && (missionCompleteCondInfo.P2 == -1 || missionCompleteCondInfo.P2 == _1.m_p1))
		{
			_0024nZB(0, 1);
		}
	}

	private void _0024HZB(GameEventDefault _1)
	{
		int num = 0;
		if (m_config.CompleteCondList.get_Item(num).CondType == MissionCompleteCondType.MissionCompleteCondType_GainDailyMissionScore)
		{
			_0024nZB(num, _1.m_p1);
		}
	}

	private void _0024iZB(GameEventDefault _1)
	{
		int p = _1.m_p1;
		int p2 = _1.m_p2;
		int p3 = _1.m_p3;
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_OpenXiyouCardPack)
		{
			if (p == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P4 == -1 || p2 >= missionCompleteCondInfo.P4))
			{
				ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(missionCompleteCondInfo.P3);
				if (configDataMissionCompleteCondExtendParamInfo != null && configDataMissionCompleteCondExtendParamInfo.ExtendListParam.Contains(p3))
				{
					_0024nZB(num, 1);
				}
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_OpenXiyouCardPack2 && p == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P3 == -1 || p2 >= missionCompleteCondInfo.P3))
		{
			_0024nZB(num, 1);
		}
	}

	private void _0024IZB(GameEventDefault _1)
	{
		int num = 0;
		if (m_config.CompleteCondList.get_Item(num).CondType == MissionCompleteCondType.MissionCompleteCondType_StudyXiyouFaculty)
		{
			_0024nZB(num, 1);
		}
	}

	private void _0024jZB(GameEventDefault _1)
	{
		int p = _1.m_p1;
		int p2 = _1.m_p2;
		int p3 = _1.m_p3;
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_UseXiyouGold && p == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P3 == -1 || p2 >= missionCompleteCondInfo.P3))
		{
			_0024nZB(num, p3);
		}
	}

	private void _0024JZB(GameEventDefault _1)
	{
		int p = _1.m_p1;
		int p2 = _1.m_p2;
		int p3 = _1.m_p3;
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteXiyouEvent)
		{
			if (p == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P3 == -1 || p2 >= missionCompleteCondInfo.P3) && missionCompleteCondInfo.P2 == p3)
			{
				_0024NZB(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteXiyouEvent2 && p == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P2 == -1 || missionCompleteCondInfo.P2 == p3) && (missionCompleteCondInfo.P3 == -1 || p2 >= missionCompleteCondInfo.P3))
		{
			_0024nZB(num, 1);
		}
	}

	private void _0024kZB(ObjectGameEvent _1)
	{
		int num = _1._0024zGb<int>(0);
		int num2 = _1._0024zGb<int>(1);
		bool flag = _1._0024zGb<bool>(8);
		int num3 = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num3);
		switch (missionCompleteCondInfo.CondType)
		{
		case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGame:
		{
			if (!flag || num != missionCompleteCondInfo.P1 || (missionCompleteCondInfo.P3 != -1 && num2 < missionCompleteCondInfo.P3))
			{
				break;
			}
			int num5 = _1._0024zGb<int>(2);
			if (missionCompleteCondInfo.P2 == -1 || num5 == missionCompleteCondInfo.P2)
			{
				int num6 = _1._0024zGb<int>(3);
				if (missionCompleteCondInfo.P4 == -1 || num6 >= missionCompleteCondInfo.P4)
				{
					_0024NZB(num3, 1);
				}
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGameWithRelic:
		{
			if (!flag || num != missionCompleteCondInfo.P1 || (missionCompleteCondInfo.P3 != -1 && num2 < missionCompleteCondInfo.P3))
			{
				break;
			}
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(missionCompleteCondInfo.P2);
			if (configDataMissionCompleteCondExtendParamInfo == null)
			{
				break;
			}
			HashSet<int> hashSet = _1._0024zGb<HashSet<int>>(4);
			foreach (int item in configDataMissionCompleteCondExtendParamInfo.ExtendListParam)
			{
				if (!hashSet.Contains(item))
				{
					return;
				}
			}
			_0024NZB(num3, 1);
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGameLimitWayPointType:
		{
			if (!flag || num != missionCompleteCondInfo.P1 || (missionCompleteCondInfo.P3 != -1 && num2 < missionCompleteCondInfo.P3))
			{
				break;
			}
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo2 = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(missionCompleteCondInfo.P2);
			if (configDataMissionCompleteCondExtendParamInfo2 == null)
			{
				break;
			}
			Dictionary<int, int> dictionary = _1._0024zGb<Dictionary<int, int>>(7);
			int num7 = 0;
			foreach (KeyValuePair<int, int> item2 in dictionary)
			{
				if (configDataMissionCompleteCondExtendParamInfo2.ExtendListParam.Contains(item2.Key))
				{
					num7 += item2.Value;
					if (num7 > missionCompleteCondInfo.P4)
					{
						return;
					}
				}
			}
			_0024NZB(num3, 1);
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGameLimitCardCount:
			if (flag && num == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P3 == -1 || num2 >= missionCompleteCondInfo.P3) && _1._0024zGb<int>(5) <= missionCompleteCondInfo.P2)
			{
				_0024NZB(num3, 1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGameLimitRelicCount:
			if (flag && num == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P3 == -1 || num2 >= missionCompleteCondInfo.P3) && _1._0024zGb<int>(6) <= missionCompleteCondInfo.P2)
			{
				_0024NZB(num3, 1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGame2:
			if (flag && num == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P2 == -1 || num2 >= missionCompleteCondInfo.P2))
			{
				int num4 = _1._0024zGb<int>(9);
				if (missionCompleteCondInfo.P4 == -1 || num4 == missionCompleteCondInfo.P4)
				{
					_0024nZB(num3, 1);
				}
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_StudyXiyouFaculty:
		case MissionCompleteCondType.MissionCompleteCondType_OpenXiyouCardPack:
		case MissionCompleteCondType.MissionCompleteCondType_UseXiyouGold:
		case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouBattleLimitTurnCount:
		case MissionCompleteCondType.MissionCompleteCondType_CompleteXiyouEvent2:
			break;
		}
	}

	private void _0024KZB(GameEventDefault _1)
	{
		int p = _1.m_p1;
		int p2 = _1.m_p2;
		int p3 = _1.m_p3;
		int p4 = _1.m_p4;
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_FinishXiyouBattleLimitTurnCount && p == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P4 == -1 || p2 >= missionCompleteCondInfo.P4) && p3 <= missionCompleteCondInfo.P2)
		{
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(missionCompleteCondInfo.P3);
			if (configDataMissionCompleteCondExtendParamInfo != null && configDataMissionCompleteCondExtendParamInfo.ExtendListParam.Contains(p4))
			{
				_0024NZB(num, 1);
			}
		}
	}

	private void _0024lZB(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_XiyouBossBattle && (missionCompleteCondInfo.P2 == -1 || missionCompleteCondInfo.P2 == _1.m_p1))
		{
			_0024nZB(num, 1);
		}
	}

	private void _0024LZB(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		int p = _1.m_p1;
		int p2 = _1.m_p2;
		int p3 = _1.m_p3;
		int p4 = _1.m_p4;
		switch (missionCompleteCondInfo.CondType)
		{
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringFinishGame:
			if (p2 >= missionCompleteCondInfo.P2)
			{
				_0024nZB(num, 1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringFinishSpecifiedLevelAndScore:
			if ((missionCompleteCondInfo.P1 == -1 || p == missionCompleteCondInfo.P1) && p2 >= missionCompleteCondInfo.P2)
			{
				_0024NZB(num, 1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringFinishSpecifiedLevelAndWishCount:
			if ((missionCompleteCondInfo.P1 == -1 || p == missionCompleteCondInfo.P1) && p3 >= missionCompleteCondInfo.P2)
			{
				_0024NZB(num, 1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringTotalCollectFeeling:
			if (p4 > 0)
			{
				_0024nZB(num, p4);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringTotalFinishWishCount:
			if (p3 > 0)
			{
				_0024nZB(num, p3);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringGetFeelingRoleNums:
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringGetFeelingSpecifiedRole:
			break;
		}
	}

	private void _0024mZB(GameEventDefault _1)
	{
		int p = _1.m_p1;
		int p2 = _1.m_p2;
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(p);
		if (configDataSoulStoneInfo == null)
		{
			return;
		}
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo == null || missionCompleteCondInfo.CondType != MissionCompleteCondType.MissionCompleteCondType_SuhunTimes)
		{
			return;
		}
		int p3 = missionCompleteCondInfo.P1;
		if (p3 != 0)
		{
			ConfigDataSoulSuitListInfo configDataSoulSuitListInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitListInfo(p3);
			if (configDataSoulSuitListInfo == null || !configDataSoulSuitListInfo.SoulSuitIds.Contains(configDataSoulStoneInfo.SuitGroupId))
			{
				return;
			}
		}
		int p4 = missionCompleteCondInfo.P2;
		if (p4 == 0 || p2 >= p4)
		{
			_0024nZB(num, 1);
		}
	}

	protected void _0024MZB(GameEventIdDefine _1)
	{
		if (_0024xKb == GameEventIdDefine.None)
		{
			_0024xKb = _1;
			return;
		}
		if (_0024XKb == null)
		{
			_0024XKb = new List<GameEventIdDefine>();
		}
		_0024XKb.AddUnique(_1);
	}

	protected void _0024nZB(int _1, int _1)
	{
		if (_1 != 0)
		{
			DebugUtility._0024Pdb("invalid mission, missionId={0} condIndex={1} addValue={2}", _0024GBe(), _1, _1);
		}
		else
		{
			int progress = _0024oZB().m_progress;
			progress += _1;
			m_owner._0024Rbe(this, progress);
		}
	}

	protected void _0024NZB(int _1, int _1)
	{
		if (_1 != 0)
		{
			DebugUtility._0024Pdb("invalid mission, missionId={0} condIndex={1} addValue={2}", _0024GBe(), _1, _1);
		}
		else
		{
			m_owner._0024Rbe(this, _1);
		}
	}

	protected ProcessingMissionInfo _0024oZB()
	{
		return m_readOnlyInfo;
	}

	public void _0024kBe()
	{
		if (!_0024hBe() && (m_config.CompleteCondList.Count <= 0 || _0024pZB(0)))
		{
			m_owner._0024rbe(this);
		}
	}

	public bool _0024OZB()
	{
		if (_0024hBe())
		{
			return true;
		}
		if (m_config.CompleteCondList.Count > 0)
		{
			m_config.CompleteCondList.get_Item(0);
			if (!_0024PZB(0))
			{
				return false;
			}
		}
		return true;
	}

	protected bool _0024pZB(int _1)
	{
		return _0024qZB(_1) >= _0024QZB(_1);
	}

	protected bool _0024PZB(int _1)
	{
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(_1);
		return missionCompleteCondInfo.CondType switch
		{
			MissionCompleteCondType.MissionCompleteCondType_TimeOut => UnnaturalTimeCalculator._0024SMb(_0024nYB()) < missionCompleteCondInfo.P1, 
			MissionCompleteCondType.MissionCompleteCondType_TimeSection => UnnaturalTimeCalculator._0024SMb(_0024nYB()) < missionCompleteCondInfo.P2, 
			_ => true, 
		};
	}

	protected int _0024qZB(int _1)
	{
		if (_1 < 0 || _1 >= m_config.CompleteCondList.Count)
		{
			DebugUtility._0024Pdb("GetCompleteCondProgress, id={0} condindex={1}", _0024GBe(), _1);
			return 0;
		}
		if (_0024hBe())
		{
			return _0024QZB(_1);
		}
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(_1);
		return _0024mYB(_1, missionCompleteCondInfo);
	}

	protected virtual void _0024lBe()
	{
	}

	protected int _0024QZB(int _1)
	{
		return m_config._0024Pjb(_1);
	}

	protected bool _0024rZB()
	{
		switch (m_config.MissionType)
		{
		case MissionType.MissionType_ShilipoGame:
			return m_gamePlayerEnvBase._0024kuD(OperationalActivityType.OperationalActivityType_ShilipoGame);
		case MissionType.MissionType_SpringFestivalPrayer:
			return m_gamePlayerEnvBase._0024kuD(OperationalActivityType.OperationalActivityType_SpringFestival);
		case MissionType.MissionType_SpringFestivalLionDance:
			return m_gamePlayerEnvBase._0024kuD(OperationalActivityType.OperationalActivityType_SpringFestivalLionDance);
		case MissionType.MissionType_SpringFestivalWordsAuspicious:
			return m_gamePlayerEnvBase._0024kuD(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious);
		case MissionType.MissionType_SpringFestivalMakeMoneyInfo:
			return m_gamePlayerEnvBase._0024kuD(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney);
		case MissionType.MissionType_BattlePassDaily:
		case MissionType.MissionType_BattlePassWeekly:
		case MissionType.MissionType_BattlePass:
		{
			if (!ConfigDataBattlePassInfo.MissionId2OperationalActivityIdDic.TryGetValue(m_config.ID, out var value2))
			{
				return false;
			}
			return m_gamePlayerEnvBase._0024KuD(value2);
		}
		case MissionType.MissionType_GuildConvene:
		{
			if (!ConfigDataGuildConveneInfo.MissionId2ActivityIdDic.TryGetValue(m_config.ID, out var value))
			{
				return false;
			}
			return m_gamePlayerEnvBase._0024KuD(value);
		}
		default:
			if (m_config.RelatedActivityId > 0)
			{
				return m_gamePlayerEnvBase._0024KuD(m_config.RelatedActivityId);
			}
			return true;
		}
	}

	protected bool _0024RZB()
	{
		if (m_config.MissionType == MissionType.MissionType_GlobalBossChallengeEx)
		{
			return m_gamePlayerEnvBase._0024kuD(OperationalActivityType.OperationalActivityType_BossChallengeEx);
		}
		return false;
	}

	private void _0024sZB(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_FengShenDoInstructionTimes)
		{
			if (_1.m_p2 != 1)
			{
				_0024nZB(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_FengShenDynamicInstructionTimes && _1.m_p2 == 1)
		{
			_0024nZB(num, 1);
		}
	}

	private void _0024SZB(GameEventDefault _1)
	{
		int num = 0;
		if (m_config.CompleteCondList.get_Item(num).CondType == MissionCompleteCondType.MissionCompleteCondType_FengShenPracticeNodeNum)
		{
			_0024nZB(num, 1);
		}
	}

	private void _0024tZB(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_FengShenCompleteMapEvent && missionCompleteCondInfo.P1 == _1.m_p1)
		{
			_0024nZB(num, 1);
		}
	}

	private void _0024TZB(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_FengShenBattleFinish && missionCompleteCondInfo.P1 == _1.m_p1)
		{
			_0024nZB(num, 1);
		}
	}

	private void _0024uZB(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_RelicBattleComplete && m_gamePlayerEnvBase._0024gxD(missionCompleteCondInfo.P1, missionCompleteCondInfo.P2, missionCompleteCondInfo.P3) >= missionCompleteCondInfo.P4)
		{
			_0024nZB(num, 1);
		}
	}

	private void _0024UZB(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CTriditionalStyleStatisticData)
		{
			if (m_gamePlayerEnvBase._0024GxD(_1.m_p1, missionCompleteCondInfo.P1, missionCompleteCondInfo.P2, missionCompleteCondInfo.P3))
			{
				_0024nZB(num, 1);
			}
		}
		else
		{
			if (missionCompleteCondInfo.CondType != MissionCompleteCondType.MissionCompleteCondType_CTriditionalStyleLevelFinish || !m_gamePlayerEnvBase._0024HxD(_1.m_p1, missionCompleteCondInfo.P1))
			{
				return;
			}
			if (missionCompleteCondInfo.P2 > 0)
			{
				if (_1.m_p3 == missionCompleteCondInfo.P2)
				{
					_0024nZB(num, 1);
				}
			}
			else
			{
				_0024nZB(num, 1);
			}
		}
	}

	private void _0024vZB(ObjectGameEvent _1)
	{
		PeakArenaBattleDataInfo peakArenaBattleDataInfo = _1._0024zGb<PeakArenaBattleDataInfo>(0);
		if (peakArenaBattleDataInfo == null)
		{
			return;
		}
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_PKAchieveEffectSingle)
		{
			if (peakArenaBattleDataInfo.OldGrade < missionCompleteCondInfo.P3)
			{
				return;
			}
			if (missionCompleteCondInfo.P2 == 1)
			{
				if (peakArenaBattleDataInfo._0024UJb(PeakArenaBattleCharStatisticType.KillNum) >= missionCompleteCondInfo.P1)
				{
					_0024nZB(num, 1);
				}
			}
			else if (missionCompleteCondInfo.P2 == 2)
			{
				if (peakArenaBattleDataInfo._0024UJb(PeakArenaBattleCharStatisticType.AttackDamage) >= missionCompleteCondInfo.P1)
				{
					_0024nZB(num, 1);
				}
			}
			else if (missionCompleteCondInfo.P2 == 3)
			{
				if (peakArenaBattleDataInfo._0024UJb(PeakArenaBattleCharStatisticType.DefendDamage) >= missionCompleteCondInfo.P1)
				{
					_0024nZB(num, 1);
				}
			}
			else if (missionCompleteCondInfo.P2 == 4 && peakArenaBattleDataInfo._0024UJb(PeakArenaBattleCharStatisticType.Hp) >= missionCompleteCondInfo.P1)
			{
				_0024nZB(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_PKAchieveKillNumOneRound)
		{
			if (peakArenaBattleDataInfo.OldGrade >= missionCompleteCondInfo.P2 && peakArenaBattleDataInfo._0024UJb(PeakArenaBattleCharStatisticType.KillOneRound) >= missionCompleteCondInfo.P1)
			{
				_0024nZB(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_PKAchieveRoundSingle)
		{
			if (peakArenaBattleDataInfo.OldGrade < missionCompleteCondInfo.P3 || !peakArenaBattleDataInfo.IsWin)
			{
				return;
			}
			if (missionCompleteCondInfo.P2 == 1)
			{
				if (peakArenaBattleDataInfo.TurnRound > 0 && peakArenaBattleDataInfo.TurnRound >= missionCompleteCondInfo.P1)
				{
					_0024nZB(num, 1);
				}
			}
			else if (missionCompleteCondInfo.P2 == 2 && peakArenaBattleDataInfo.TurnRound > 0 && peakArenaBattleDataInfo.TurnRound <= missionCompleteCondInfo.P1)
			{
				_0024nZB(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_PKAchieveWinWhenLeftChars)
		{
			if (peakArenaBattleDataInfo.OldGrade >= missionCompleteCondInfo.P2 && peakArenaBattleDataInfo.IsWin && peakArenaBattleDataInfo.AliveChars >= missionCompleteCondInfo.P1)
			{
				_0024nZB(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_PKAchieveKillOrDieTotal)
		{
			if (peakArenaBattleDataInfo.OldGrade < missionCompleteCondInfo.P3)
			{
				return;
			}
			if (missionCompleteCondInfo.P2 == 1)
			{
				int num2 = peakArenaBattleDataInfo._0024uJb(PeakArenaBattleCharStatisticType.KillNum);
				_0024nZB(num, num2);
			}
			else if (missionCompleteCondInfo.P2 == 2)
			{
				int num3 = peakArenaBattleDataInfo.CharDatas.Count - peakArenaBattleDataInfo.AliveChars;
				if (num3 > 0)
				{
					_0024nZB(num, num3);
				}
			}
		}
		else
		{
			if (missionCompleteCondInfo.CondType != MissionCompleteCondType.MissionCompleteCondType_PKAchieveWinTotal || peakArenaBattleDataInfo.OldGrade < missionCompleteCondInfo.P3)
			{
				return;
			}
			if (missionCompleteCondInfo.P2 == 1)
			{
				if (peakArenaBattleDataInfo.IsWin)
				{
					_0024nZB(num, 1);
				}
			}
			else if (missionCompleteCondInfo.P2 == 2 && !peakArenaBattleDataInfo.IsWin)
			{
				_0024nZB(num, 1);
			}
		}
	}

	private void _0024VZB(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_JiuRuProBattleFinish && _1.m_p2 >= missionCompleteCondInfo.P1)
		{
			_0024nZB(num, 1);
		}
	}

	private void _0024wZB(GameEventDefault _1)
	{
		if (_1 == null)
		{
			return;
		}
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType != (MissionCompleteCondType)_1.m_p1 || missionCompleteCondInfo.P2 != _1.m_p2)
		{
			return;
		}
		switch (missionCompleteCondInfo.CondType)
		{
		case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuEquipTalismans:
		case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuChallengeLevelTotalDamge:
		case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuBigLevelBattleAchievements:
			_0024NZB(num, _1.m_p3);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuLevelPass:
			if (missionCompleteCondInfo.P1 == _1.m_p4)
			{
				_0024nZB(num, 1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuBattleRate:
			break;
		}
	}

	private void _0024WZB(GameEventDefault _1)
	{
		if (_1 == null)
		{
			return;
		}
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == (MissionCompleteCondType)_1.m_p1 && missionCompleteCondInfo.P2 == _1.m_p2)
		{
			MissionCompleteCondType condType = missionCompleteCondInfo.CondType;
			if ((uint)(condType - 387) <= 1u)
			{
				_0024NZB(num, _0024mYB(num, missionCompleteCondInfo));
			}
		}
	}

	private void _0024xZB(ObjectGameEvent _1)
	{
		CelebrityStoryEntryInfo celebrityStoryEntryInfo = _1._0024zGb<CelebrityStoryEntryInfo>(0);
		if (celebrityStoryEntryInfo == null || celebrityStoryEntryInfo.CurGameInfo == null)
		{
			return;
		}
		CelebrityStoryGameInfo curGameInfo = celebrityStoryEntryInfo.CurGameInfo;
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryEndingTimes)
		{
			int num2 = 0;
			foreach (KeyValuePair<int, int> endingTime in celebrityStoryEntryInfo.EndingTimes)
			{
				int key = endingTime.Key;
				if (endingTime.Value <= 0)
				{
					continue;
				}
				if (missionCompleteCondInfo.P2 > 0)
				{
					ConfigDataCelebrifyStoryEndInfo configDataCelebrifyStoryEndInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEndInfo(key);
					if (configDataCelebrifyStoryEndInfo == null || configDataCelebrifyStoryEndInfo.EndLevel < missionCompleteCondInfo.P2)
					{
						continue;
					}
					if (missionCompleteCondInfo.P3 > 0)
					{
						if (configDataCelebrifyStoryEndInfo.EndLevel <= missionCompleteCondInfo.P3)
						{
							num2++;
						}
					}
					else
					{
						num2++;
					}
				}
				else
				{
					num2++;
				}
			}
			int num3 = _0024qZB(num);
			if (num2 - num3 > 0)
			{
				_0024nZB(num, num2 - num3);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryFinishEnding)
		{
			if (curGameInfo.LastEndId == missionCompleteCondInfo.P1)
			{
				_0024nZB(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryLongLive)
		{
			if (curGameInfo.CurAge >= missionCompleteCondInfo.P1)
			{
				_0024nZB(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryFinishEvent && curGameInfo._0024GFb(missionCompleteCondInfo.P1))
		{
			_0024nZB(num, 1);
		}
	}

	private void _0024XZB(GameEventDefault _1)
	{
		int num = 0;
		if (m_config.CompleteCondList.get_Item(num).CondType == MissionCompleteCondType.MissionCompleteCondType_OldWorldClassisWeeklyCurrencyGet)
		{
			_0024nZB(num, 1);
		}
	}

	private void _0024yZB(GameEventDefault _1)
	{
		int num = 0;
		if (m_config.CompleteCondList.get_Item(num).CondType == MissionCompleteCondType.MissionCompleteCondType_FriendGiveReputation && _1.m_p2 > 0)
		{
			_0024nZB(num, _1.m_p2);
		}
	}

	private void _0024YZB(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_OldWorldClassisTreasureBoxGet)
		{
			if (_1.m_p1 == missionCompleteCondInfo.P1)
			{
				_0024nZB(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteMountainChapterTimes)
		{
			if (_1.m_p1 == 121)
			{
				_0024nZB(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_WayPointEventFortuitousTimes || missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompletedDangerFortuitousNum || missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SpecialWayPointEventFortuitousTimes)
		{
			if (_1.m_p1 == 102)
			{
				_0024nZB(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_AccWayPointEventFortuitousTimes && _1.m_p1 == 102)
		{
			if (_0024oZB().m_progress <= 0)
			{
				int num2 = (int)m_gamePlayerEnvBase._0024WkD(StatisticalDataType.WayPointEvent, 3);
				_0024nZB(num, num2 + 1);
			}
			else
			{
				_0024nZB(num, 1);
			}
		}
	}

	private void _0024zZB(GameEventDefault _1)
	{
		int num = 0;
		if (m_config.CompleteCondList.get_Item(num).CondType == MissionCompleteCondType.MissionCompleteCondType_DelegateGuidAssist)
		{
			_0024nZB(num, 1);
		}
	}

	private void _0024ZZB(GameEventDefault _1)
	{
		int num = 0;
		if (m_config.CompleteCondList.get_Item(num).CondType == MissionCompleteCondType.MissionCompleteCondType_SimulationGameGetInComes && _1.m_p2 > 0)
		{
			_0024nZB(num, _1.m_p2);
		}
	}

	private void _0024aac(GameEventDefault _1)
	{
		int num = 0;
		if (m_config.CompleteCondList.get_Item(num).CondType == MissionCompleteCondType.MissionCompleteCondType_SimulationGameRecuitActors)
		{
			_0024nZB(num, 1);
		}
	}

	protected void _0024Aac()
	{
		if (m_config.CompleteCondList.Count != 0)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
			switch (missionCompleteCondInfo.CondType)
			{
			case MissionCompleteCondType.MissionCompleteCondType_ConsumeCrystal:
			case MissionCompleteCondType.MissionCompleteCondType_ConsumeGold:
			case MissionCompleteCondType.MissionCompleteCondType_ConsumeCurrency:
				_0024MZB(GameEventIdDefine.CurrencyChange);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccConsumeCrystal:
			case MissionCompleteCondType.MissionCompleteCondType_AccConsumeGold:
				_0024MZB(GameEventIdDefine.AccCurrencyConsume);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_PlayerLevel:
				_0024MZB(GameEventIdDefine.PlayerLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteRiftSection:
			case MissionCompleteCondType.MissionCompleteCondType_RiftWinTimes:
			case MissionCompleteCondType.MissionCompleteCondType_RiftChapterStarNums:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteRiftChapter:
				_0024MZB(GameEventIdDefine.RiftSectionPass);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccRiftWinTimes:
				_0024MZB(GameEventIdDefine.AccRiftWin);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SelectCard:
				_0024MZB(GameEventIdDefine.SelectCard);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccSelectCard:
				_0024MZB(GameEventIdDefine.AccSelectCard);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccSelectCardRatiyCharacter:
				_0024MZB(GameEventIdDefine.AccSelectCardCharacter);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterLearnSkill:
				_0024MZB(GameEventIdDefine.CharacterLearnSkill);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterLevelNums:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterLevel:
				_0024MZB(GameEventIdDefine.CharacterLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterStarNums:
			case MissionCompleteCondType.MissionCompleteCondType_SingleCharacterStar:
				_0024MZB(GameEventIdDefine.CharacterStarUp);
				_0024MZB(GameEventIdDefine.CharacterAdd);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterNums:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterRatiyNums:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterRatiyCareerNums:
				_0024MZB(GameEventIdDefine.CharacterStarUp);
				_0024MZB(GameEventIdDefine.CharacterAdd);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerMaxGradeNums:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerGrade:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerLevelTimes:
			case MissionCompleteCondType.MissionCompleteCondType_BattleAssistCount:
				_0024MZB(GameEventIdDefine.CharacterInnerPowerGradeUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerGradeNums:
				_0024MZB(GameEventIdDefine.AccCharacterInnerGradeUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccConsumeEnergy:
				_0024MZB(GameEventIdDefine.AccEnergyConsume);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccCrystalBuyEngeryTimes:
				_0024MZB(GameEventIdDefine.AccCrystalBuyEngeryTimes);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ConsumeEnergy:
			case MissionCompleteCondType.MissionCompleteCondType_CrystalBuyEngeryTimes:
				_0024MZB(GameEventIdDefine.EnergyChange);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccPlayerLoginDays:
				_0024MZB(GameEventIdDefine.AccPlayerLoginDay);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipSectionNums:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnhanceTimes:
				_0024MZB(GameEventIdDefine.CharacterEquipEnhance);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccFriendInviteNums:
				_0024MZB(GameEventIdDefine.AccFriendInvaite);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FriendNums:
				_0024MZB(GameEventIdDefine.FriendChange);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FriendInviteNums:
				_0024MZB(GameEventIdDefine.FriendInvite);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccArenaTimes:
				_0024MZB(GameEventIdDefine.AccArenaBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccArenaWinTimes:
				_0024MZB(GameEventIdDefine.AccArenaWin);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccArenaConsecutiveWin:
				_0024MZB(GameEventIdDefine.AccArenaConsecutiveWin);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimes:
			case MissionCompleteCondType.MissionCompleteCondType_ArenaConsecutiveWin:
			case MissionCompleteCondType.MissionCompleteCondType_ArenaTimes:
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesWithoutCareer:
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesOnlyRarity:
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesWithoutRarity:
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesWithoutActorSign:
				_0024MZB(GameEventIdDefine.ArenaBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ArenaPoints:
				_0024MZB(GameEventIdDefine.ArenaBattlePointsChange);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingNums:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingLevelUpTimes:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingTotalLevelNums:
				_0024MZB(GameEventIdDefine.CharacterStargazingLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccCharacterJoinBattle:
				_0024MZB(GameEventIdDefine.AccCharacterBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterUseAddExpItem:
				_0024MZB(GameEventIdDefine.CharacterUseAddExpItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccCharacterUseAddExpItem:
				_0024MZB(GameEventIdDefine.AccCharacterUseAddExpItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteAllDailyMission:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteAllDailyMissionNum:
				_0024MZB(GameEventIdDefine.MissionWaitForConfirm);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteMission:
				_0024MZB(GameEventIdDefine.CompleteMission);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_DistrictPrestigeLevelNums:
			case MissionCompleteCondType.MissionCompleteCondType_DistrictPrestigeLevel:
				_0024MZB(GameEventIdDefine.DistrictPrestigeLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_BattleAchievement:
			case MissionCompleteCondType.MissionCompleteCondType_AccBattleAchievementNums:
				_0024MZB(GameEventIdDefine.CompleteBattleAchievement);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_HaveItem:
			case MissionCompleteCondType.MissionCompleteCondType_HaveSeal:
				_0024MZB(GameEventIdDefine.AddItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteDelegateMission:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteDelegateMissionNums:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteQualityDelegateMissionNums:
				_0024MZB(GameEventIdDefine.DelegateMissionCompleted);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnchantmentTimes:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnchantment:
				_0024MZB(GameEventIdDefine.CharacterEquipEnchantment);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteSecretsSection:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteCreateLifeLvSections:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteSpiritLvSections:
			case MissionCompleteCondType.MissionCompleteCondType_SecretsVictoryTimes:
				_0024MZB(GameEventIdDefine.SecretsVictory);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccArrestWarrantDefeatNums:
				_0024MZB(GameEventIdDefine.AccArrestWarrantDefect);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_WayPointEventFortuitousTimes:
			case MissionCompleteCondType.MissionCompleteCondType_SpecialWayPointEventFortuitousTimes:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedDangerFortuitousNum:
				_0024MZB(GameEventIdDefine.CompleteWayPointEvent);
				_0024MZB(GameEventIdDefine.OldWorldClassisTreasureBoxGet);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteWayPointEvent:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteWayPointTimes:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteWayPoint:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteSpecificWorldWayPointTimes:
				_0024MZB(GameEventIdDefine.CompleteWayPointEvent);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_MoziBattleScene:
			case MissionCompleteCondType.MissionCompleteCondType_MoziBattleGroup:
			case MissionCompleteCondType.MissionCompleteCondType_MoziBattleAchievement:
			case MissionCompleteCondType.MissionCompleteCondType_MoziRoundTurn:
				_0024MZB(GameEventIdDefine.Mozi);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccWayPointEventFortuitousTimes:
				_0024MZB(GameEventIdDefine.AccWayPointEventTimes);
				_0024MZB(GameEventIdDefine.OldWorldClassisTreasureBoxGet);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccCompleteDelegateMissionNums:
			case MissionCompleteCondType.MissionCompleteCondType_AccCompleteQualityDelegateMissionNums:
			case MissionCompleteCondType.MissionCompleteCondType_AccCompleteDelegateMissionById:
				_0024MZB(GameEventIdDefine.AccDelegateMissionNums);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ArenaChallengeMysteryNums:
				_0024MZB(GameEventIdDefine.ArenaMysteryBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SoulStoneUpTimes:
				_0024MZB(GameEventIdDefine.SoulAddExp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_HaveSoulStone:
				_0024MZB(GameEventIdDefine.SoulAddExp);
				_0024MZB(GameEventIdDefine.AddItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccSoulStoneUpTimes:
				_0024MZB(GameEventIdDefine.AccSoulLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponLevelNums:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponEnhanceNum:
				_0024MZB(GameEventIdDefine.CharacterWeaponLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGrade:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGradeNums:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGradeTimes:
				_0024MZB(GameEventIdDefine.CharacterWeaponGradeUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerForceRefineLightNum:
				_0024MZB(GameEventIdDefine.CharacterInnerForceRefineOne);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterDivineWeaponEnhance:
				_0024MZB(GameEventIdDefine.DivineWeaponEnhanceUpgrade);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SelectRecipeNums:
				_0024MZB(GameEventIdDefine.TripodSelect);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ComposeItemNums:
				_0024MZB(GameEventIdDefine.ComposeSpecial);
				_0024MZB(GameEventIdDefine.ComposeSeal);
				_0024MZB(GameEventIdDefine.ComposeSoul);
				_0024MZB(GameEventIdDefine.CharacterWeaponGradeUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccSelectRecipeNums:
				_0024MZB(GameEventIdDefine.AccSelectRecipe);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccComposeItemNums:
				_0024MZB(GameEventIdDefine.AccComposeItem);
				Debug.Assert(_1: false, $"AccComposeItemNums枚举不能使用, 任务ID: {m_config.ID}");
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccDecomposeItemHeavenDustCount:
				_0024MZB(GameEventIdDefine.AccDecomposeItemCurrency);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterAchievementPointsNums:
			case MissionCompleteCondType.MissionCompleteCondType_GetFootprint:
				_0024MZB(GameEventIdDefine.CharacterAchievementGetReward);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_BattleWinWithinTurn:
				_0024MZB(GameEventIdDefine.BattleWinWithinTurn);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_JoinGuild:
				_0024MZB(GameEventIdDefine.JoinGuild);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_GuildSharedAssistNums:
				_0024MZB(GameEventIdDefine.AssistSharedDelegateMission);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccGuildSharedAssistNums:
				_0024MZB(GameEventIdDefine.AccAssistSharedDelegateMission);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_JoinGuildExpeditionNums:
				_0024MZB(GameEventIdDefine.JoinGuildExpedition);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccJoinGuildExpeditionNums:
				_0024MZB(GameEventIdDefine.AccJoinGuildExpedition);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteMountainChapterTimes:
				_0024MZB(GameEventIdDefine.CompleteMountainChapter);
				_0024MZB(GameEventIdDefine.OldWorldClassisTreasureBoxGet);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteMountainSeason:
				_0024MZB(GameEventIdDefine.CompleteMountainChapter);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueMission:
				_0024MZB(GameEventIdDefine.CompletedCliqueMission);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ComposeSeal:
				_0024MZB(GameEventIdDefine.ComposeSeal);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedHalloweenNums:
				_0024MZB(GameEventIdDefine.HalloweenBattleFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedHalloweenGroupNums:
				_0024MZB(GameEventIdDefine.HalloweenBattleNewGroupComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterStarRirityNums:
				_0024MZB(GameEventIdDefine.CharacterAdd);
				_0024MZB(GameEventIdDefine.CharacterStarUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteMissionSet:
				_0024MZB(GameEventIdDefine.MissionWaitForConfirm);
				_0024MZB(GameEventIdDefine.CompleteMission);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteOldRegionTimes:
				_0024MZB(GameEventIdDefine.OldRegionBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccCompleteOldRegionTimes:
				_0024MZB(GameEventIdDefine.AccOldRegionBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithBattleTurn:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithAliveCount:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithSupportAffixCount:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithSpecialAffix:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithoutSpecialAffix:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaTwoWaySpecialAffix:
				_0024MZB(GameEventIdDefine.BuddhaChallengeComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TributeShrineNum:
				_0024MZB(GameEventIdDefine.ShrineFinishTribute);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_BuyItemFromFixedStore:
			case MissionCompleteCondType.MissionCompleteCondType_BuyItemFromFixedStoreNums:
				_0024MZB(GameEventIdDefine.BuyItemFromFixedStore);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_Recharge:
				_0024MZB(GameEventIdDefine.PlayerRecharge);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_InMonthCardValid:
				_0024MZB(GameEventIdDefine.BuyItemFromGiftStore);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ShareNum:
				_0024MZB(GameEventIdDefine.Share);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_PlayerLoginDays:
				_0024MZB(GameEventIdDefine.PlayerLoginDay);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_BattleWithTeamNum:
				_0024MZB(GameEventIdDefine.BattleWithTeam);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ShilipoGameLevel:
				_0024MZB(GameEventIdDefine.ShilipoGameLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletePeakArenaBattle:
				_0024MZB(GameEventIdDefine.PeakArenaCompleteBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_KillShilipoGameMonster:
			case MissionCompleteCondType.MissionCompleteCondType_KillShilipoGameBuffMonster:
			case MissionCompleteCondType.MissionCompleteCondType_ShilipoGameCompletedNum:
				_0024MZB(GameEventIdDefine.ShilipoGameComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ShilipoGameHighestKillNum:
				_0024MZB(GameEventIdDefine.ShilipoGameHighestKillCountChange);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteClimbTowerEvent:
				_0024MZB(GameEventIdDefine.ClimbTowerEventCompleted);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FinishClimbTower:
				_0024MZB(GameEventIdDefine.ClimbTowerFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteJiuruTowerNum:
				_0024MZB(GameEventIdDefine.JiuruTowerVictory);
				_0024MZB(GameEventIdDefine.JiuruTowerSweepFinished);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CondenseStarCrystal:
				_0024MZB(GameEventIdDefine.StarCrystalCondense);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteJiuruTowerLevel:
				_0024MZB(GameEventIdDefine.JiuruTowerVictory);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_MakeMoneyGameHighestScore:
			case MissionCompleteCondType.MissionCompleteCondType_MakeMoneyGameLevel:
			case MissionCompleteCondType.MissionCompleteCondType_MakeMoneyGameCompletedCount:
			case MissionCompleteCondType.MissionCompleteCondType_KillMakeMoneyGameMonsterSignalGame:
			case MissionCompleteCondType.MissionCompleteCondType_KillMakeMoneyGameMonsterAllGame:
			case MissionCompleteCondType.MissionCompleteCondType_NotKillMakeMoneyGameMonster:
				_0024MZB(GameEventIdDefine.MakeMoneyCompleted);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceSong:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceCount:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceAllSongAllMode:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceSongMoreThanBatterCount:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceSongMoreThanBlowCount:
				_0024MZB(GameEventIdDefine.LionDanceCompleted);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_HasSkin:
				_0024MZB(GameEventIdDefine.CharAddSkin);
				_0024MZB(GameEventIdDefine.AddItem);
				_0024MZB(GameEventIdDefine.CharacterAdd);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedHomeMusicGameSong:
				_0024MZB(GameEventIdDefine.HomeMusicGameSongComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccHomeCookingFoodCompletedCount:
			case MissionCompleteCondType.MissionCompleteCondType_AccHomeCookingAllEnergyCount:
			case MissionCompleteCondType.MissionCompleteCondType_AccHomeCookingUnlockAutoFoodCount:
			case MissionCompleteCondType.MissionCompleteCondType_AccHomeCookingUnlockSpecialFoodCount:
				_0024MZB(GameEventIdDefine.AccHomeCookingComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_HomeCookingUnlockSpecialFood:
				_0024MZB(GameEventIdDefine.HomeCookingComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FinishBossChallengeExNum:
				_0024MZB(GameEventIdDefine.BossChallengeExClearLevel);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterHomeAchievementCompletedCount:
				_0024MZB(GameEventIdDefine.HomeDailyMissionCompleted);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_HomeCharacterLevelNums:
				_0024MZB(GameEventIdDefine.HomeCharacterAddExp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueChallengeSweepNum:
				_0024MZB(GameEventIdDefine.CliqueChallengeSweepFinished);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteUnrealSeaSection:
				_0024MZB(GameEventIdDefine.UnrealSeaSectionComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_GuildWarJoinCount:
				_0024MZB(GameEventIdDefine.GuildBattleUseTeam);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterDivineWeaponLevelNums:
				_0024MZB(GameEventIdDefine.DivineWeaponSkillLevelChange);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterDivineWeaponUnitTypeIndexNums:
				_0024MZB(GameEventIdDefine.DivineWeaponEnhance);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SoulRemakeCount:
				_0024MZB(GameEventIdDefine.SoulRemake);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SoulRedefineCount:
				_0024MZB(GameEventIdDefine.SoulRedefine);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingLevelWithBigStarNums:
				_0024MZB(GameEventIdDefine.CharacterStargazingLevelUp);
				_0024MZB(GameEventIdDefine.CharacterBigStarStargazingLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterTotalBigStarNums:
				_0024MZB(GameEventIdDefine.CharacterBigStarStargazingLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_StarAndRarityCharacterNum:
				_0024MZB(GameEventIdDefine.CharacterUpdate);
				_0024MZB(GameEventIdDefine.CharacterStarUp);
				_0024MZB(GameEventIdDefine.CharacterAdd);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_OwnEnhancedShenBingNum:
				_0024MZB(GameEventIdDefine.DivineWeaponSkillLevelChange);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TypeAndRarityEnchantmentScrollNum:
				_0024MZB(GameEventIdDefine.AddItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedMainChapterNumb:
				_0024MZB(GameEventIdDefine.CompleteWayPointEvent);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TypeAndCompletdRiftChapterNumb:
				_0024MZB(GameEventIdDefine.RiftSectionPass);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedRiftTypeStarNumb:
				_0024MZB(GameEventIdDefine.RiftSectionPass);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedRiftBattleAchieveNumb:
				_0024MZB(GameEventIdDefine.RiftSectionPass);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedSwordCompetitionChapterNumb:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteSwordCompetitionPointTimes:
				_0024MZB(GameEventIdDefine.SwordCompetitionPointCompleted);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TypeAndCompletedCliqueChallengeLevelNumb:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueChallengeTimes:
				_0024MZB(GameEventIdDefine.CliqueChallengeVictory);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_HistoryPeakArenaGrade:
				_0024MZB(GameEventIdDefine.PeakArenaCompleteBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterOwnSkinNumb:
				_0024MZB(GameEventIdDefine.CharAddSkin);
				_0024MZB(GameEventIdDefine.AddItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_OwnHeadIconNumb:
				_0024MZB(GameEventIdDefine.AddHeadFrame);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_OwnPetNumb:
				_0024MZB(GameEventIdDefine.AddPet);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TypeAndCompletedAndWaitConfirmMissionNumb:
				_0024MZB(GameEventIdDefine.MissionWaitForConfirm);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_JoinActivityNumb:
				_0024MZB(GameEventIdDefine.OperationalActivityAdded);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ActivityActiveValue:
				_0024MZB(GameEventIdDefine.AddActivityActiveValue);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_PinBallMachineNum:
				_0024MZB(GameEventIdDefine.DrawPinBallMachine);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterDelegateMissionNum:
				_0024MZB(GameEventIdDefine.AcceptCharacterDelegateMission);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateLevel:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateLevelTimesWithFabao:
			case MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyThroughLayer:
				_0024MZB(GameEventIdDefine.TearlessGateCompleteLevel);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateEvent:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateEventTimes:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateEventTimesSpecificType:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateBattleEventTimes:
			case MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyCompleteEvent:
				_0024MZB(GameEventIdDefine.TearlessGateCompleteEvent);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateLevelTimes:
				_0024MZB(GameEventIdDefine.TearlessGateCompleteGame);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_UseTearlessGateItemTimesSpecificType:
			case MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyUseItemCount:
				_0024MZB(GameEventIdDefine.TearlessGateUseItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyUseFaBaoCount:
				_0024MZB(GameEventIdDefine.TearlessGateUseFaBao);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CostTearlessGateItemTimes:
				_0024MZB(GameEventIdDefine.TearlessGateCostItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteFishLevel:
			case MissionCompleteCondType.MissionCompleteCondType_FishTotalScore:
			case MissionCompleteCondType.MissionCompleteCondType_JoinFishLevel:
			case MissionCompleteCondType.MissionCompleteCondType_AccCatchFishCount:
			case MissionCompleteCondType.MissionCompleteCondType_AccCatchFishCountWithType:
			case MissionCompleteCondType.MissionCompleteCondType_FishLevelCompleteScore:
				_0024MZB(GameEventIdDefine.FishGameFinished);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccRefineDemonCompleteBonusOrder:
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonSingleGameCompleteOrder:
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonSingleGameCompleteBonusOrder:
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonCompleteCertainOrder:
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonFinishTimes:
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonSingleGameReachScore:
			case MissionCompleteCondType.MissionCompleteCondType_AccRefineDemonCompleteOrder:
				_0024MZB(GameEventIdDefine.YunShanRefineDemonMiniGameFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonUnlockAllMaterial:
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonUnlockMaterial:
				_0024MZB(GameEventIdDefine.YunShanEventFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FriendAidUseComplete:
				_0024MZB(GameEventIdDefine.FriendAidUseComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteHomeTravelTimes:
				_0024MZB(GameEventIdDefine.HomeTravelEnd);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteAbyssChallengeBattleTimes:
				_0024MZB(GameEventIdDefine.AbysslChallengeBattleFinish);
				_0024MZB(GameEventIdDefine.AbysslChallengeSweepFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AbysslChallengeNewSweepFinish:
				_0024MZB(GameEventIdDefine.AbysslChallengeNewSweepFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouEnhance:
				_0024MZB(GameEventIdDefine.SBSectHuanShouEnhance);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectChallengeCount:
				_0024MZB(GameEventIdDefine.SBSectChallenge);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectDefendCount:
				_0024MZB(GameEventIdDefine.SBSectDefendSuccess);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectOrganUpgradeCount:
				_0024MZB(GameEventIdDefine.SBSectOrganUpgrade);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectOrganSurgeryStudy:
				_0024MZB(GameEventIdDefine.SBSectOrganSurgeryStudy);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectHasOrganCount:
				_0024MZB(GameEventIdDefine.SBSectOrganUpgrade);
				_0024MZB(GameEventIdDefine.SBSectGetOrgan);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouCrystalLevel:
				_0024MZB(GameEventIdDefine.SBSectHuanShouEnhance);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectHasHuanShouCrystalCount:
				_0024MZB(GameEventIdDefine.SBSectHuanShouEnhance);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectChallengeSuccessCount:
				_0024MZB(GameEventIdDefine.SBSectChallengeSuccess);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectEmbattleTotalUseOrganCount:
				_0024MZB(GameEventIdDefine.SBSectDefendEmbattle);
				_0024MZB(GameEventIdDefine.SBSectOrganUpgrade);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectEmbattleCount:
			case MissionCompleteCondType.MissionCompleteCondType_SBSectEmbattleSingleUseOrganCount:
				_0024MZB(GameEventIdDefine.SBSectDefendEmbattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectSetShiFuCount:
				_0024MZB(GameEventIdDefine.SBSectSetShiFu);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectSetTuDiCount:
				_0024MZB(GameEventIdDefine.SBSectSetTuDi);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectForceHighestScore:
				_0024MZB(GameEventIdDefine.SBSectForceHighestScoreUpdate);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectKillOrganAccumCount:
				_0024MZB(GameEventIdDefine.SBSectKillOrganAccum);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectKillCharAccumCount:
				_0024MZB(GameEventIdDefine.SBSectKillCharAccum);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectKillSpecialOrganCount:
				_0024MZB(GameEventIdDefine.SBSectKillSpecialOrgan);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectBattleSuccessCount:
				_0024MZB(GameEventIdDefine.SBSectBattleSuccess);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectKillBuildingCount:
				_0024MZB(GameEventIdDefine.SBSectKillBuilding);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectKillTrapCount:
				_0024MZB(GameEventIdDefine.SBSectKillTrap);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectWinWithEnemyAlive:
				_0024MZB(GameEventIdDefine.SBSectWinWithEnemyAlive);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectKillAllAndMainCity3Star:
				_0024MZB(GameEventIdDefine.SBSectKillAllAndMainCity3Star);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectKillAllAndWinLittleCity:
				_0024MZB(GameEventIdDefine.SBSectKillAllAndWinLittleCity);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectOnlyWinMainCityAnd3Star:
				_0024MZB(GameEventIdDefine.SBSectOnlyWinMainCityAnd3Star);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectOnlyWinLittleCityAnd3Star:
				_0024MZB(GameEventIdDefine.SBSectOnlyWinLittleCityAnd3Star);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectWinWithoutHuanShou:
				_0024MZB(GameEventIdDefine.SBSectWinWithoutHuanShou);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectWinAndAllCharacterAlive:
				_0024MZB(GameEventIdDefine.SBSectWinAndAllCharacterAlive);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouCrystalEvolveTimes:
				_0024MZB(GameEventIdDefine.SBSectHuanShouCrystalEvolve);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouCrystalReforgeTimes:
				_0024MZB(GameEventIdDefine.SBSectHuanShouCrystalReforge);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SouShenFinishExploreEvent:
			case MissionCompleteCondType.MissionCompleteCondType_SouShenFinishEventCount:
			case MissionCompleteCondType.MissionCompleteCondType_SouShenFinishExploreEvent2:
				_0024MZB(GameEventIdDefine.SouShenExploreEventComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SoushenFinishBattleCount:
			case MissionCompleteCondType.MissionCompleteCondType_SouShenGuildBattle:
			case MissionCompleteCondType.MissionCompleteCondType_SouShenBossBattle:
				_0024MZB(GameEventIdDefine.SouShenBattleFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleKillCardAcc:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleUseCardCountCheck:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleRefinerTakeDamageCheck:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleLibCardRemainCheck:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleSummonerSameTime:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleTeamAccBuffLevel:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleCauseDamageTotal:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleRefinerLeftHpPercentCheck:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleRefinerKilledBy:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleAbsoluteDamageCause:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleHealCause:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleGuardTriggerNum:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleCoDefendTriggerNum:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleUseSpellTimes:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenBattlePlaceFacilityCount:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleBuffMaxLevel:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleKillCardTotal:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleKillCardOneTurn:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleCopyCardNum:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleRobCardNum:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleWithCardGroup:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleUseCardCountAcc:
			case MissionCompleteCondType.MissionCompleteCondType_XiyouBattleUseCardTimes:
			case MissionCompleteCondType.MissionCompleteCondType_XiyouBattleMillingCount:
			case MissionCompleteCondType.MissionCompleteCondType_XiyouBattleUseCardInTurn:
			case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuBattleRate:
				_0024MZB(GameEventIdDefine.BattleStatistics);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SoushenOwnRefinerCount:
				_0024MZB(GameEventIdDefine.CharacterAdd);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SoushenOwnCardGroupCount:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenAnyCardGroupWithCardCount:
				_0024MZB(GameEventIdDefine.SouShenCardGroupSave);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SoushenGainCardCount:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenGainCardCount2:
				_0024MZB(GameEventIdDefine.SouShenGetOriginalCard);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SouShenFengYaoUnlockCount:
				_0024MZB(GameEventIdDefine.SouShenExploreEventComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SouShenRefinerCampUnlockCount:
				_0024MZB(GameEventIdDefine.SouShenGuildHallMonsterRefinerUnlock);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SouShenGainItemCount:
				_0024MZB(GameEventIdDefine.AddItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteAppointTimes:
				_0024MZB(GameEventIdDefine.AppointCompleted);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_GainDailyMissionScore:
				_0024MZB(GameEventIdDefine.DailyMissionScoreChange);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteMissionNumWhenWaitConfirm:
				_0024MZB(GameEventIdDefine.MissionWaitForConfirm);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteXiyouEvent:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteXiyouEvent2:
				_0024MZB(GameEventIdDefine.XiyouCompleteEvent);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGame:
			case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGameWithRelic:
			case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGameLimitWayPointType:
			case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGameLimitCardCount:
			case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGameLimitRelicCount:
			case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGame2:
				_0024MZB(GameEventIdDefine.XiyouFinishGame);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_StudyXiyouFaculty:
				_0024MZB(GameEventIdDefine.XiyouStudyFaculty);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_OpenXiyouCardPack:
			case MissionCompleteCondType.MissionCompleteCondType_OpenXiyouCardPack2:
				_0024MZB(GameEventIdDefine.XiyouOpenCardPackage);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_UseXiyouGold:
				_0024MZB(GameEventIdDefine.XiyouUseGold);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouBattleLimitTurnCount:
				_0024MZB(GameEventIdDefine.XiyouFinishBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SouShenPVPBattle:
				_0024MZB(GameEventIdDefine.SouShenPVPFastCompleteBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_XiyouBossBattle:
				_0024MZB(GameEventIdDefine.XiyouBossBattleFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FaBaoChallengeStarNums:
				_0024MZB(GameEventIdDefine.FaBaoChallengeBattleFinished);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FengShenDoInstructionTimes:
			case MissionCompleteCondType.MissionCompleteCondType_FengShenDynamicInstructionTimes:
				_0024MZB(GameEventIdDefine.FengShenTrainingInstructionExec);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FengShenPracticeNodeNum:
				_0024MZB(GameEventIdDefine.FengShenPractice);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FengShenCompleteMapEvent:
				_0024MZB(GameEventIdDefine.FengShenMapEventComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FengShenBattleFinish:
				_0024MZB(GameEventIdDefine.FengShenBattleFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FengShenTrainingPropReachAt:
				_0024MZB(GameEventIdDefine.FengShenTrainingInstructionExec);
				_0024MZB(GameEventIdDefine.FengShenMapEventComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FengShenTrainingInstructionAt:
				_0024MZB(GameEventIdDefine.FengShenTrainingInstructionUpgrade);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_HotSpringStartGame:
				_0024MZB(GameEventIdDefine.HotSpringStartGame);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_HotSpringFinishGame:
			case MissionCompleteCondType.MissionCompleteCondType_HotSpringFinishSpecifiedLevelAndScore:
			case MissionCompleteCondType.MissionCompleteCondType_HotSpringFinishSpecifiedLevelAndWishCount:
			case MissionCompleteCondType.MissionCompleteCondType_HotSpringTotalCollectFeeling:
			case MissionCompleteCondType.MissionCompleteCondType_HotSpringGetFeelingRoleNums:
			case MissionCompleteCondType.MissionCompleteCondType_HotSpringGetFeelingSpecifiedRole:
			case MissionCompleteCondType.MissionCompleteCondType_HotSpringTotalFinishWishCount:
				_0024MZB(GameEventIdDefine.HotSpringFinishGame);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ConsumeItem:
				_0024MZB(GameEventIdDefine.ItemRemove);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SuhunTimes:
				_0024MZB(GameEventIdDefine.Suhun);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_PeakArenaPlusWinTimes:
			case MissionCompleteCondType.MissionCompleteCondType_PeakArenaPlusCompleteTimes:
				_0024MZB(GameEventIdDefine.PeakArenaPlusCompleteBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_PeakArenaOldWorldWinTimes:
			case MissionCompleteCondType.MissionCompleteCondType_PeakArenaOldWorldCompleteTimes:
				_0024MZB(GameEventIdDefine.PeakArenaOldWorldCompleteBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_RelicBattleComplete:
				_0024MZB(GameEventIdDefine.RelicBattleFinished);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CTriditionalStyleStatisticData:
			case MissionCompleteCondType.MissionCompleteCondType_CTriditionalStyleLevelFinish:
			case MissionCompleteCondType.MissionCompleteCondType_CTriditionalStyleStatisticData2:
				_0024MZB(GameEventIdDefine.CTriditionalStyleFinished);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_PKAchieveEffectSingle:
			case MissionCompleteCondType.MissionCompleteCondType_PKAchieveKillOrDieTotal:
			case MissionCompleteCondType.MissionCompleteCondType_PKAchieveWinTotal:
			case MissionCompleteCondType.MissionCompleteCondType_PKAchieveKillNumOneRound:
			case MissionCompleteCondType.MissionCompleteCondType_PKAchieveRoundSingle:
			case MissionCompleteCondType.MissionCompleteCondType_PKAchieveWinWhenLeftChars:
			case MissionCompleteCondType.MissionCompleteCondType_PKAchieveWinStreak:
				_0024MZB(GameEventIdDefine.PeakArenaDataShow);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_JiuRuProBattleFinish:
				_0024MZB(GameEventIdDefine.JiuRuProBattleFinished);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuEquipTalismans:
			case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuLevelPass:
			case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuChallengeLevelTotalDamge:
			case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuBigLevelBattleAchievements:
				_0024MZB(GameEventIdDefine.SixXuanXuProgress);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiGetHandbook:
			case MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiMasterWin:
				_0024MZB(GameEventIdDefine.TaiWuXiShuaiProgress);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryEndingTimes:
			case MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryFinishEnding:
			case MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryLongLive:
			case MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryFinishEvent:
				_0024MZB(GameEventIdDefine.CelebrityGameFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_OldWorldClassisWeeklyCurrencyGet:
				_0024MZB(GameEventIdDefine.OldWorldClassisWeeklyCurrencyGet);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FriendGiveReputation:
				_0024MZB(GameEventIdDefine.FriendGiveReputation);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_OldWorldClassisTreasureBoxGet:
				_0024MZB(GameEventIdDefine.OldWorldClassisTreasureBoxGet);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_DelegateGuidAssist:
				_0024MZB(GameEventIdDefine.AssistCooperateDelegateMission);
				_0024MZB(GameEventIdDefine.AssistSharedDelegateMission);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SimulationGameDays:
			case MissionCompleteCondType.MissionCompleteCondType_SimulationGameGetInComes:
			case MissionCompleteCondType.MissionCompleteCondType_SimulationGameFamePoints:
			case MissionCompleteCondType.MissionCompleteCondType_SimulationGameShowTunes:
				_0024MZB(GameEventIdDefine.SimulationOperate);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SimulationGameRecuitActors:
				_0024MZB(GameEventIdDefine.SimulationRecuitActor);
				break;
			default:
				DebugUtility._0024pdb("InitGameEvent Not Set, Type={0}", missionCompleteCondInfo.CondType);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TimeOut:
			case MissionCompleteCondType.MissionCompleteCondType_ResetSkillNums:
			case MissionCompleteCondType.MissionCompleteCondType_TimeSection:
				break;
			}
		}
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		List<GameEventIdDefine> list = new List<GameEventIdDefine>();
		if (_0024xKb != GameEventIdDefine.None)
		{
			list.Add(_0024xKb);
		}
		if (_0024XKb != null && _0024XKb.Count > 0)
		{
			list.AddRange(_0024XKb);
		}
		return list;
	}

	public void OnEvent(GameEvent _1)
	{
		if (!_0024hBe() && _0024LBe(_1) && _0024rZB())
		{
			if (m_config.IsGlobalMission() && !_0024RZB())
			{
				DebugUtility._0024pdb("update global mission progress is invalid, userid={0} missionId={1}", m_gamePlayerEnvBase._0024PeD(), _0024GBe());
			}
			else
			{
				_0024MYB(_1);
				_0024kBe();
			}
		}
	}

	protected virtual bool _0024LBe(GameEvent _1)
	{
		if (_0024xKb == _1.m_eventId)
		{
			return true;
		}
		if (_0024XKb != null && _0024XKb.Contains(_1.m_eventId))
		{
			return true;
		}
		return false;
	}

	public ConfigDataMissionInfo _0024FBe()
	{
		return m_config;
	}

	public int _0024gBe()
	{
		return m_owner._0024bSD(_0024GBe());
	}

	public int _0024GBe()
	{
		return m_readOnlyInfo.m_id;
	}

	public bool _0024hBe()
	{
		return m_readOnlyInfo.m_completedWaitConfirm;
	}

	public int _0024HBe()
	{
		return _0024qZB(0);
	}

	public int _0024iBe()
	{
		return _0024QZB(0);
	}

	public bool _0024IBe()
	{
		return _0024HBe() >= _0024iBe();
	}

	public virtual bool _0024jBe()
	{
		if (m_config != null)
		{
			foreach (MissionCompleteCondInfo completeCond in m_config.CompleteCondList)
			{
				if (completeCond.CondType == MissionCompleteCondType.MissionCompleteCondType_TimeOut || completeCond.CondType == MissionCompleteCondType.MissionCompleteCondType_TimeSection || completeCond.CondType == MissionCompleteCondType.MissionCompleteCondType_PeakArenaGrade)
				{
					return true;
				}
			}
			if (m_config.HasEndTime())
			{
				return true;
			}
		}
		return false;
	}

	public void _0024JBe()
	{
		_0024kBe();
		if (_0024LYB())
		{
			m_owner._0024sbe(this);
		}
		_0024lBe();
	}

	public bool _0024KBe(DateTime _1)
	{
		if (m_readOnlyInfo.m_rewardLockTime != DateTime.MinValue)
		{
			return m_readOnlyInfo.m_rewardLockTime > _1;
		}
		return false;
	}
}
