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

	private GameEventIdDefine _0024vNb;

	private List<GameEventIdDefine> _0024VNb;

	protected IGamePlayerEnvBase m_gamePlayerEnvBase;

	protected IGamePlayerCompMissionBase m_owner;

	public LBGamePlayerProcessingMissionBase(ProcessingMissionInfo p1, IGamePlayerCompMissionBase p2, IGamePlayerEnvBase p3)
	{
		m_owner = p2;
		m_gamePlayerEnvBase = p3;
		m_config = ConfigDataLoader.Instance.GetConfigDataMissionInfo(p1.m_id);
		m_readOnlyInfo = p1;
		_0024odc();
	}

	protected bool _0024YBc()
	{
		if (!_0024Bdc())
		{
			return true;
		}
		if (_0024GCc())
		{
			return true;
		}
		if (m_gamePlayerEnvBase._0024PUd() >= m_config.EndTime)
		{
			return true;
		}
		return false;
	}

	protected int _0024zBc(int p1, MissionCompleteCondInfo p2)
	{
		switch (p2.CondType)
		{
		case MissionCompleteCondType.MissionCompleteCondType_TimeOut:
			if (UnnaturalTimeCalculator._0024cNb(m_gamePlayerEnvBase._0024PUd()) >= p2.P1)
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_TimeSection:
		{
			int num8 = UnnaturalTimeCalculator._0024cNb(m_gamePlayerEnvBase._0024PUd());
			if (num8 < p2.P1 || num8 >= p2.P2)
			{
				return 0;
			}
			return 1;
		}
		case MissionCompleteCondType.MissionCompleteCondType_PlayerLevel:
			return m_gamePlayerEnvBase._0024wjD();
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
			return m_gamePlayerEnvBase._0024VyD((Rarity)p2.P2, p2.P1);
		case MissionCompleteCondType.MissionCompleteCondType_ArenaPoints:
			return m_gamePlayerEnvBase._0024tHD();
		case MissionCompleteCondType.MissionCompleteCondType_CompleteRiftChapter:
			if (!m_gamePlayerEnvBase._0024sXD(p2.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteWayPointEvent:
			if (!m_gamePlayerEnvBase._0024fXD(p2.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_BattleAchievement:
			if (!m_gamePlayerEnvBase._0024yKd(p2.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteRiftSection:
			if (!m_gamePlayerEnvBase._0024TXD(p2.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteSecretsSection:
			if (!m_gamePlayerEnvBase._0024AzD((SecretsCopyType)p2.P1, p2.P2))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_JoinGuild:
			if (!m_gamePlayerEnvBase._0024szD())
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteAllDailyMission:
			return _0024gCc();
		case MissionCompleteCondType.MissionCompleteCondType_AccRiftWinTimes:
			if (p2.P1 == 0)
			{
				return (int)m_gamePlayerEnvBase._0024OQD(StatisticalDataType.RiftWin, -1);
			}
			if (p2.P1 == 1)
			{
				return (int)m_gamePlayerEnvBase._0024OQD(StatisticalDataType.RiftWin, 0);
			}
			if (p2.P1 == 2)
			{
				return (int)m_gamePlayerEnvBase._0024OQD(StatisticalDataType.RiftWin, 1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_AccSelectCard:
			if (p2.P1 == 0)
			{
				return (int)m_gamePlayerEnvBase._0024OQD(StatisticalDataType.SelectCard, -1);
			}
			if (p2.P1 == 1)
			{
				return (int)m_gamePlayerEnvBase._0024OQD(StatisticalDataType.SelectCard, 1);
			}
			if (p2.P1 == 2)
			{
				return (int)m_gamePlayerEnvBase._0024OQD(StatisticalDataType.SelectCard, 2);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_AccSelectCardRatiyCharacter:
			return (int)m_gamePlayerEnvBase._0024OQD(StatisticalDataType.SelectCardCharacter, p2.P1);
		case MissionCompleteCondType.MissionCompleteCondType_AccPlayerLoginDays:
			return (int)m_gamePlayerEnvBase._0024oQD(StatisticalDataType.PlayerLoginDay);
		case MissionCompleteCondType.MissionCompleteCondType_AccConsumeCrystal:
			return (int)m_gamePlayerEnvBase._0024OQD(StatisticalDataType.CurrencyConsume, 2);
		case MissionCompleteCondType.MissionCompleteCondType_AccConsumeGold:
			return (int)m_gamePlayerEnvBase._0024OQD(StatisticalDataType.CurrencyConsume, 1);
		case MissionCompleteCondType.MissionCompleteCondType_AccConsumeEnergy:
			return (int)m_gamePlayerEnvBase._0024oQD(StatisticalDataType.EnergyConsume);
		case MissionCompleteCondType.MissionCompleteCondType_AccCrystalBuyEngeryTimes:
			return (int)m_gamePlayerEnvBase._0024oQD(StatisticalDataType.EnergyBuy);
		case MissionCompleteCondType.MissionCompleteCondType_AccFriendInviteNums:
			return (int)m_gamePlayerEnvBase._0024oQD(StatisticalDataType.FriendInvite);
		case MissionCompleteCondType.MissionCompleteCondType_FriendNums:
			return m_gamePlayerEnvBase._0024cGD();
		case MissionCompleteCondType.MissionCompleteCondType_AccArenaWinTimes:
			return (int)m_gamePlayerEnvBase._0024oQD(StatisticalDataType.ArenaWin);
		case MissionCompleteCondType.MissionCompleteCondType_AccArenaConsecutiveWin:
			return (int)m_gamePlayerEnvBase._0024oQD(StatisticalDataType.ArenaConsecutiveVictory);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterLearnSkill:
			return 0;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterLevelNums:
			return m_gamePlayerEnvBase._0024YxD((IStaticActor staticActor) => staticActor._0024WgC() >= p2.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStarNums:
			return m_gamePlayerEnvBase._0024YxD((IStaticActor staticActor) => staticActor._0024xgC() >= p2.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterNums:
			return m_gamePlayerEnvBase._0024YxD();
		case MissionCompleteCondType.MissionCompleteCondType_CharacterRatiyNums:
			return m_gamePlayerEnvBase._0024YxD((IStaticActor staticActor) => staticActor._0024aGC() == (Rarity)p2.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterRatiyCareerNums:
			return m_gamePlayerEnvBase._0024YxD((IStaticActor staticActor) => staticActor._0024ZgC() == (CareerType)p2.P1 && staticActor._0024aGC() == (Rarity)p2.P2);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerMaxGradeNums:
			return m_gamePlayerEnvBase._0024YxD((IStaticActor staticActor) => staticActor._0024bnd());
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerGrade:
			return 0;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipSectionNums:
			return m_gamePlayerEnvBase._0024ZxD(p2.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingNums:
			return m_gamePlayerEnvBase._0024zxD(p2.P1, p2.P2);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingTotalLevelNums:
			return m_gamePlayerEnvBase._0024YxD((IStaticActor staticActor) => staticActor._0024XLd() >= p2.P1);
		case MissionCompleteCondType.MissionCompleteCondType_AccCharacterJoinBattle:
			return (int)m_gamePlayerEnvBase._0024rQD(p2.P1, CharStatisticalDataType.JoinBattle);
		case MissionCompleteCondType.MissionCompleteCondType_DistrictPrestigeLevelNums:
			return m_gamePlayerEnvBase._0024SyD((PrestigeLevel)p2.P1);
		case MissionCompleteCondType.MissionCompleteCondType_DistrictPrestigeLevel:
			if ((int)m_gamePlayerEnvBase._0024KyD((DistrictType)p2.P1) < p2.P2)
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_AccCharacterUseAddExpItem:
			return (int)m_gamePlayerEnvBase._0024oQD(StatisticalDataType.CharacterExpItemUse);
		case MissionCompleteCondType.MissionCompleteCondType_HaveItem:
			return (int)m_gamePlayerEnvBase._0024lHe(p2.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CompleteCreateLifeLvSections:
			if (!m_gamePlayerEnvBase._0024NYD(SecretsCopyType.SecretsCopyType_CreateLife, p2.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteSpiritLvSections:
			if (!m_gamePlayerEnvBase._0024NYD(SecretsCopyType.SecretsCopyType_SpiritLight, p2.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_AccArrestWarrantDefeatNums:
			return (int)m_gamePlayerEnvBase._0024oQD(StatisticalDataType.ArrestWarrantDefeat);
		case MissionCompleteCondType.MissionCompleteCondType_AccBattleAchievementNums:
			return m_gamePlayerEnvBase._0024oYD();
		case MissionCompleteCondType.MissionCompleteCondType_AccWayPointEventFortuitousTimes:
		{
			int num13 = (int)m_gamePlayerEnvBase._0024OQD(StatisticalDataType.WayPointEvent, 3);
			if (num13 <= m_readOnlyInfo.m_progress)
			{
				return m_readOnlyInfo.m_progress;
			}
			return num13;
		}
		case MissionCompleteCondType.MissionCompleteCondType_AccCompleteDelegateMissionNums:
			return (int)m_gamePlayerEnvBase._0024OQD(StatisticalDataType.DelegateMission, -1);
		case MissionCompleteCondType.MissionCompleteCondType_AccCompleteQualityDelegateMissionNums:
		{
			long num11 = 0L;
			for (int num12 = p2.P1; num12 <= 4; num12++)
			{
				num11 += m_gamePlayerEnvBase._0024OQD(StatisticalDataType.QualityDelegateMission, num12);
			}
			return (int)num11;
		}
		case MissionCompleteCondType.MissionCompleteCondType_AccCompleteDelegateMissionById:
		{
			int p12 = p2.P1;
			return (int)m_gamePlayerEnvBase._0024OQD(StatisticalDataType.DelegateMission, p12);
		}
		case MissionCompleteCondType.MissionCompleteCondType_AccArenaTimes:
			return (int)m_gamePlayerEnvBase._0024oQD(StatisticalDataType.ArenaBattle);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponLevelNums:
			return m_gamePlayerEnvBase._0024YxD((IStaticActor staticActor) => staticActor._0024MjC() >= p2.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGrade:
			if (m_gamePlayerEnvBase._0024snD(p2.P1) == null)
			{
				return 0;
			}
			return m_gamePlayerEnvBase._0024snD(p2.P1)._0024NjC();
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGradeNums:
			return m_gamePlayerEnvBase._0024YxD((IStaticActor staticActor) => staticActor._0024NjC() + 1 >= p2.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterLevel:
			if (m_gamePlayerEnvBase._0024snD(p2.P1) == null)
			{
				return 0;
			}
			return m_gamePlayerEnvBase._0024snD(p2.P1)._0024WgC();
		case MissionCompleteCondType.MissionCompleteCondType_AccSelectRecipeNums:
			return (int)m_gamePlayerEnvBase._0024oQD(StatisticalDataType.SelectRecipe);
		case MissionCompleteCondType.MissionCompleteCondType_AccComposeItemNums:
			Debug.Assert(p1: false, $"AccComposeItemNums枚举不能使用, 任务ID: {m_config.ID}");
			return (int)m_gamePlayerEnvBase._0024oQD(StatisticalDataType.ComposeItem);
		case MissionCompleteCondType.MissionCompleteCondType_AccDecomposeItemHeavenDustCount:
			return (int)m_gamePlayerEnvBase._0024OQD(StatisticalDataType.DecomposeItemCurrency, 7);
		case MissionCompleteCondType.MissionCompleteCondType_RiftChapterStarNums:
			return m_gamePlayerEnvBase._0024SXD(p2.P1);
		case MissionCompleteCondType.MissionCompleteCondType_AccGuildSharedAssistNums:
			return (int)m_gamePlayerEnvBase._0024oQD(StatisticalDataType.AssistSharedDelegateMission);
		case MissionCompleteCondType.MissionCompleteCondType_AccJoinGuildExpeditionNums:
			return (int)m_gamePlayerEnvBase._0024oQD(StatisticalDataType.JoinGuildExpedition);
		case MissionCompleteCondType.MissionCompleteCondType_AccSoulStoneUpTimes:
			return (int)m_gamePlayerEnvBase._0024OQD(StatisticalDataType.SoulAddExp, p2.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerGradeNums:
			return m_gamePlayerEnvBase._0024yxD(p2.P2);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStarRirityNums:
			return m_gamePlayerEnvBase._0024YxD((IStaticActor staticActor) => staticActor._0024aGC() == (Rarity)p2.P2 && staticActor._0024xgC() >= p2.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CompleteMissionSet:
			return _0024hCc(p2.P1);
		case MissionCompleteCondType.MissionCompleteCondType_AccCompleteOldRegionTimes:
			switch (p2.P2)
			{
			case 0:
				return (int)m_gamePlayerEnvBase._0024OQD(StatisticalDataType.OldRegionCompletedTimes, p2.P1);
			case 1:
				return (int)m_gamePlayerEnvBase._0024OQD(StatisticalDataType.OldRegionDailyFirstCompletedTimes, p2.P1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_InMonthCardValid:
			if (!m_gamePlayerEnvBase._0024CAe(p2.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_SingleCharacterStar:
			return m_gamePlayerEnvBase._0024YxD((IStaticActor staticActor) => staticActor._0024IJC() == p2.P1 && staticActor._0024xgC() >= p2.P2);
		case MissionCompleteCondType.MissionCompleteCondType_CompleteMountainSeason:
			if (!m_gamePlayerEnvBase._0024EAe())
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteJiuruTowerLevel:
			return m_gamePlayerEnvBase._0024AXD((JiuruTowerType)p2.P1);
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
			int p3 = p2.P1;
			int p4 = p2.P2;
			if (m_gamePlayerEnvBase._0024ebe(p3) >= p4)
			{
				return 1;
			}
			return 0;
		}
		case MissionCompleteCondType.MissionCompleteCondType_HasSkin:
			if (m_gamePlayerEnvBase._0024END(p2.P1))
			{
				return 1;
			}
			return 0;
		case MissionCompleteCondType.MissionCompleteCondType_HomeCookingUnlockSpecialFood:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_AccHomeCookingAllEnergyCount:
			return (int)m_gamePlayerEnvBase._0024oQD(StatisticalDataType.HomeCookingAccHomeCookingAllEnergyCount);
		case MissionCompleteCondType.MissionCompleteCondType_AccHomeCookingFoodCompletedCount:
			return (int)m_gamePlayerEnvBase._0024oQD(StatisticalDataType.HomeCookingAccHomeCookingFoodCompletedCount);
		case MissionCompleteCondType.MissionCompleteCondType_AccHomeCookingUnlockAutoFoodCount:
			return (int)m_gamePlayerEnvBase._0024oQD(StatisticalDataType.HomeCookingAccHomeCookingUnlockAutoFoodCount);
		case MissionCompleteCondType.MissionCompleteCondType_AccHomeCookingUnlockSpecialFoodCount:
			return (int)m_gamePlayerEnvBase._0024oQD(StatisticalDataType.HomeCookingAccHomeCookingUnlockSpecialFoodCount);
		case MissionCompleteCondType.MissionCompleteCondType_StarAndRarityCharacterNum:
			if (p2.P2 == -1)
			{
				if (p2.P3 == -1)
				{
					return m_gamePlayerEnvBase._0024YxD();
				}
				if (p2.P3 != -1)
				{
					return m_gamePlayerEnvBase._0024YxD((IStaticActor staticActor) => staticActor._0024aGC() == (Rarity)p2.P3);
				}
			}
			if (p2.P2 != -1)
			{
				if (p2.P3 == -1)
				{
					int needStar = p2.P2;
					return m_gamePlayerEnvBase._0024YxD((IStaticActor staticActor) => staticActor._0024xgC() >= needStar);
				}
				if (p2.P3 != -1)
				{
					int needStar2 = p2.P2;
					Rarity needRarity = (Rarity)p2.P3;
					return m_gamePlayerEnvBase._0024YxD((IStaticActor staticActor) => staticActor._0024xgC() >= needStar2 && staticActor._0024aGC() == needRarity);
				}
			}
			return 0;
		case MissionCompleteCondType.MissionCompleteCondType_OwnEnhancedShenBingNum:
			return m_gamePlayerEnvBase._0024YxD((IStaticActor staticActor) => staticActor._0024ymd() && staticActor._0024zmd());
		case MissionCompleteCondType.MissionCompleteCondType_TypeAndRarityEnchantmentScrollNum:
			return m_gamePlayerEnvBase._0024WyD(p2.P2);
		case MissionCompleteCondType.MissionCompleteCondType_CompletedMainChapterNumb:
		{
			RepeatedField<int> containerChapterIds = ConfigDataLoader.Instance.GetAllConfigDataCampaignRuleInfo().FirstOrDefault().Value.ContainerChapterIds;
			Predicate<WayPointChapterInfo> p15 = (WayPointChapterInfo wayPointChapterInfo) => wayPointChapterInfo.IsCompleted && containerChapterIds.Contains(wayPointChapterInfo.ChapterId);
			return Enumerable.Intersect(second: from wayPointChapterInfo in m_gamePlayerEnvBase._0024xyD(p15)
				select wayPointChapterInfo.ChapterId, first: containerChapterIds).Count();
		}
		case MissionCompleteCondType.MissionCompleteCondType_TypeAndCompletdRiftChapterNumb:
			return m_gamePlayerEnvBase._0024XyD(p2.P2);
		case MissionCompleteCondType.MissionCompleteCondType_CompletedRiftTypeStarNumb:
			return m_gamePlayerEnvBase._0024lYD(p2.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CompletedRiftBattleAchieveNumb:
			return m_gamePlayerEnvBase._0024LYD();
		case MissionCompleteCondType.MissionCompleteCondType_CompletedSwordCompetitionChapterNumb:
			return m_gamePlayerEnvBase._0024mYD();
		case MissionCompleteCondType.MissionCompleteCondType_TypeAndCompletedCliqueChallengeLevelNumb:
			return m_gamePlayerEnvBase._0024MYD(p2.P1, p2.P2);
		case MissionCompleteCondType.MissionCompleteCondType_HistoryPeakArenaGrade:
			return m_gamePlayerEnvBase._0024ZyD();
		case MissionCompleteCondType.MissionCompleteCondType_CharacterOwnSkinNumb:
		{
			List<int> list2 = (from bagItem in m_gamePlayerEnvBase._0024wyD((BagItem bagItem) => bagItem != null && bagItem.ItemConfig != null && bagItem.ItemConfig.ItemType == ItemType.ItemType_CharacterSkin)
				select bagItem.ItemConfig.FunParams.First()).ToList();
			IEnumerable<IStaticActor> enumerable3;
			if (p2.P1 == -1)
			{
				enumerable3 = m_gamePlayerEnvBase._0024zyD((IStaticActor staticActor) => staticActor._0024Nmd().Count > 1);
				List<int> p13 = new List<int>();
				foreach (IStaticActor item in enumerable3)
				{
					p13.AddRange(item._0024Nmd());
				}
				ConfigDataLoader.Instance.GetCharacterSkinExcludeGroupSkinIds(ref p13);
				return Enumerable.Count(p13) + Enumerable.Count(list2) - enumerable3.Count();
			}
			enumerable3 = m_gamePlayerEnvBase._0024zyD((IStaticActor staticActor) => staticActor._0024IJC() == p2.P1 && staticActor._0024Nmd().Count > 1);
			if (!enumerable3.Any())
			{
				return 0;
			}
			List<int> p14 = new List<int>();
			p14.AddRange(enumerable3.First()._0024Nmd());
			p14.AddRange(list2);
			ConfigDataLoader.Instance.GetCharacterSkinExcludeGroupSkinIds(ref p14);
			return Enumerable.Count(p14) - 1 + Enumerable.Count(list2);
		}
		case MissionCompleteCondType.MissionCompleteCondType_OwnHeadIconNumb:
			return m_gamePlayerEnvBase._0024yyD() - 1;
		case MissionCompleteCondType.MissionCompleteCondType_OwnPetNumb:
			return m_gamePlayerEnvBase._0024YyD();
		case MissionCompleteCondType.MissionCompleteCondType_TypeAndCompletedAndWaitConfirmMissionNumb:
		{
			int num17 = 0;
			if (p2.P1 == -1)
			{
				Dictionary<int, ConfigDataCollectionBadgeRuleInfo> allConfigDataCollectionBadgeRuleInfo = ConfigDataLoader.Instance.GetAllConfigDataCollectionBadgeRuleInfo();
				List<MissionType> list = new List<MissionType>();
				foreach (KeyValuePair<int, ConfigDataCollectionBadgeRuleInfo> item2 in allConfigDataCollectionBadgeRuleInfo)
				{
					list.AddRange(item2.Value.MissionTypes);
				}
				return num17 + list.Distinct().Sum((MissionType p16) => m_gamePlayerEnvBase._0024nYD(p16));
			}
			RepeatedField<MissionType> missionTypes = ConfigDataLoader.Instance.GetConfigDataCollectionBadgeRuleInfo(p2.P1).MissionTypes;
			return num17 + missionTypes.Sum((MissionType p16) => m_gamePlayerEnvBase._0024nYD(p16));
		}
		case MissionCompleteCondType.MissionCompleteCondType_JoinActivityNumb:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_HomeCharacterLevelNums:
		{
			int num16 = 0;
			foreach (HomeTravelCharacterInfo item3 in m_gamePlayerEnvBase._0024QCe())
			{
				if (item3.Level >= p2.P2)
				{
					num16++;
				}
				if (num16 >= p2.P1)
				{
					break;
				}
			}
			return num16;
		}
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingLevelWithBigStarNums:
			return m_gamePlayerEnvBase._0024FyD(p2.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterTotalBigStarNums:
			return m_gamePlayerEnvBase._0024gyD(p2.P1);
		case MissionCompleteCondType.MissionCompleteCondType_BattleAssistCount:
			return m_gamePlayerEnvBase._0024YxD((IStaticActor staticActor) => staticActor._0024uKC());
		case MissionCompleteCondType.MissionCompleteCondType_CharacterDivineWeaponLevelNums:
		{
			int num15 = 0;
			foreach (IStaticActor item4 in m_gamePlayerEnvBase._0024SnD())
			{
				if (item4._0024ApC() >= p2.P1)
				{
					num15++;
				}
				if (num15 >= p2.P2)
				{
					break;
				}
			}
			return num15;
		}
		case MissionCompleteCondType.MissionCompleteCondType_CharacterDivineWeaponUnitTypeIndexNums:
		{
			int num14 = 0;
			foreach (IStaticActor item5 in m_gamePlayerEnvBase._0024SnD())
			{
				if (item5._0024AMd((DivineWeaponEnhanceGroupType)p2.P1, p2.P2 - 1))
				{
					num14++;
				}
				if (num14 >= p2.P3)
				{
					break;
				}
			}
			return num14;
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
			return m_gamePlayerEnvBase._0024dvD();
		case MissionCompleteCondType.MissionCompleteCondType_RefineDemonUnlockAllMaterial:
			if (!m_gamePlayerEnvBase._0024Ihe(p2.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_RefineDemonUnlockMaterial:
			if (!m_gamePlayerEnvBase._0024fhe(p2.P1, p2.P2))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_RefineDemonCompleteCertainOrder:
			if (!m_gamePlayerEnvBase._0024ihe(p2.P1, p2.P2))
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
			return m_gamePlayerEnvBase._0024see((SBSectOrganInfo sBSectOrganInfo) => sBSectOrganInfo.Level >= p2.P2);
		case MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouCrystalLevel:
			return m_gamePlayerEnvBase._0024mHe();
		case MissionCompleteCondType.MissionCompleteCondType_SBSectHasHuanShouCrystalCount:
			return m_gamePlayerEnvBase._0024LHe((SBSectHuanShouCrystalItemInfo p16) => SBSectHuanShouCrystalInstance._0024gic(p16) >= p2.P2);
		case MissionCompleteCondType.MissionCompleteCondType_SBSectEmbattleTotalUseOrganCount:
			return m_gamePlayerEnvBase._0024Tee(0, (SBSectDefenceOrganInfo sBSectDefenceOrganInfo) => sBSectDefenceOrganInfo.Level >= p2.P2);
		case MissionCompleteCondType.MissionCompleteCondType_SBSectEmbattleSingleUseOrganCount:
		{
			int num9 = 0;
			{
				foreach (KeyValuePair<int, ConfigDataSelfBuildSectCityInfo> item6 in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectCityInfo())
				{
					if ((p2.P2 != 1 || item6.Key == 1) && (p2.P2 != 2 || item6.Key != 1))
					{
						int num10 = m_gamePlayerEnvBase._0024Tee(item6.Value.ID, (SBSectDefenceOrganInfo sBSectDefenceOrganInfo) => (p2.P3 == 0 || sBSectDefenceOrganInfo._0024wLb().Type == (SBSectOrganType)p2.P3) ? true : false);
						if (num10 > num9)
						{
							num9 = num10;
						}
					}
				}
				return num9;
			}
		}
		case MissionCompleteCondType.MissionCompleteCondType_SBSectSetShiFuCount:
			return m_gamePlayerEnvBase._0024uee();
		case MissionCompleteCondType.MissionCompleteCondType_SBSectSetTuDiCount:
			return m_gamePlayerEnvBase._0024Uee();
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
			int p9 = p2.P1;
			if (p9 != 0)
			{
				if (!m_gamePlayerEnvBase._0024YFe(p9))
				{
					return 0;
				}
				return 1;
			}
			int p10 = p2.P2;
			int p11 = p2.P3;
			if (p10 == 0 || p11 <= 0)
			{
				return 0;
			}
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo3 = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(p10);
			if (configDataMissionCompleteCondExtendParamInfo3 == null)
			{
				return 0;
			}
			int num6 = 0;
			int num7 = 0;
			foreach (int item7 in configDataMissionCompleteCondExtendParamInfo3.ExtendListParam)
			{
				num7++;
				if (m_gamePlayerEnvBase._0024YFe(item7))
				{
					num6++;
				}
			}
			if (num6 < p11)
			{
				return 0;
			}
			return 1;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenOwnRefinerCount:
		{
			int num5 = 0;
			{
				foreach (KeyValuePair<int, ConfigDataSouShenMonsterRefinerInfo> item8 in ConfigDataLoader.Instance.GetAllConfigDataSouShenMonsterRefinerInfo())
				{
					if (item8.Value.CharacterId != 0 && m_gamePlayerEnvBase._0024snD(item8.Value.CharacterId) != null)
					{
						num5++;
					}
				}
				return num5;
			}
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenOwnCardGroupCount:
		{
			bool flag3 = p2.P2 > 0;
			IEnumerable<SouShenCardGroupInfo> enumerable2 = m_gamePlayerEnvBase._0024zFe();
			int num4 = 0;
			{
				foreach (SouShenCardGroupInfo item9 in enumerable2)
				{
					if (!flag3 || item9._0024omb())
					{
						num4++;
					}
				}
				return num4;
			}
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenAnyCardGroupWithCardCount:
		{
			IEnumerable<SouShenCardGroupInfo> enumerable = m_gamePlayerEnvBase._0024zFe();
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(p2.P2);
			int num = 0;
			int p5 = 0;
			int p6 = 0;
			if (configDataMissionCompleteCondExtendParamInfo != null)
			{
				if (configDataMissionCompleteCondExtendParamInfo.ExtendListParam.Count != 3)
				{
					DebugUtility._0024VDb("LBGamePlayerProcessingMissionBase::MissionCompleteCondType_SoushenAnyCardGroupWithCardCount, param error.");
					return 0;
				}
				num = configDataMissionCompleteCondExtendParamInfo.ExtendListParam.get_Item(0);
				p5 = configDataMissionCompleteCondExtendParamInfo.ExtendListParam.get_Item(1);
				p6 = configDataMissionCompleteCondExtendParamInfo.ExtendListParam.get_Item(2);
			}
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo2 = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(p2.P3);
			List<int> p7 = null;
			if (configDataMissionCompleteCondExtendParamInfo2 != null)
			{
				p7 = configDataMissionCompleteCondExtendParamInfo2.ExtendListParam;
			}
			int num2 = 0;
			{
				foreach (SouShenCardGroupInfo item10 in enumerable)
				{
					int num3 = 0;
					if (num == 0 || num == 1)
					{
						foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in item10.CharacterCards)
						{
							SouShenCardGroupCharacterInfo value = characterCard.Value;
							int p8 = value._0024Jmb() * 100;
							if (_0024OCc(value.Id, p5, p6, p7, p8))
							{
								num3++;
							}
						}
					}
					if (num == 0 || num == 2)
					{
						foreach (KeyValuePair<int, int> monsterCardId in item10.MonsterCardIds)
						{
							if (_0024OCc(monsterCardId.Key, p5, p6, p7))
							{
								num3 += monsterCardId.Value;
							}
						}
					}
					if (num == 0 || num == 3)
					{
						foreach (KeyValuePair<int, int> spellCardId in item10.SpellCardIds)
						{
							if (_0024OCc(spellCardId.Key, p5, p6, p7))
							{
								num3 += spellCardId.Value;
							}
						}
					}
					if (num3 > num2)
					{
						num2 = num3;
					}
				}
				return num2;
			}
		}
		case MissionCompleteCondType.MissionCompleteCondType_SouShenFengYaoUnlockCount:
			return m_gamePlayerEnvBase._0024ZFe();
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
			if (!m_gamePlayerEnvBase._0024AzD(SecretsCopyType.SecretsCopyType_CreateLife, p2.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteJiuruTowerSpecialLv:
			if (!m_gamePlayerEnvBase._0024aXD((JiuruTowerType)p2.P1, p2.P2))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_FaBaoChallengeStarNums:
			return m_gamePlayerEnvBase._0024UTD(p2.P1);
		case MissionCompleteCondType.MissionCompleteCondType_FengShenTrainingPropReachAt:
		{
			bool flag2 = false;
			IEnumerable<FengShenTrainingPropertyType> source2 = m_gamePlayerEnvBase._0024PuD(p2.P2);
			if (p2.P1 == -1)
			{
				if (source2.Count() > 0)
				{
					flag2 = true;
				}
			}
			else if (source2.Contains((FengShenTrainingPropertyType)p2.P1))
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
			IEnumerable<int> source = m_gamePlayerEnvBase._0024quD(p2.P2);
			if (p2.P1 == -1)
			{
				if (source.Count() > 0)
				{
					flag = true;
				}
			}
			else if (source.Contains(p2.P1))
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
			return m_gamePlayerEnvBase._0024Yde(p2.P1);
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringGetFeelingSpecifiedRole:
			return m_gamePlayerEnvBase._0024zde(p2.P2);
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
			return m_gamePlayerEnvBase._0024ADe(p2.P1, p2.P2);
		case MissionCompleteCondType.MissionCompleteCondType_PKAchieveEffectSingle:
		case MissionCompleteCondType.MissionCompleteCondType_PKAchieveKillOrDieTotal:
		case MissionCompleteCondType.MissionCompleteCondType_PKAchieveWinTotal:
		case MissionCompleteCondType.MissionCompleteCondType_PKAchieveKillNumOneRound:
		case MissionCompleteCondType.MissionCompleteCondType_PKAchieveRoundSingle:
		case MissionCompleteCondType.MissionCompleteCondType_PKAchieveWinWhenLeftChars:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_PKAchieveWinStreak:
			if (m_gamePlayerEnvBase._0024BDe(p2.P3, p2.P2 == 1) < p2.P1)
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
			if (!m_gamePlayerEnvBase._0024aFe(p2.P1, p2.P2))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_MajorBattleFieldOccupyGrid:
		case MissionCompleteCondType.MissionCompleteCondType_MajorBattleFieldDefeatEnemy:
		case MissionCompleteCondType.MissionCompleteCondType_MajorBattleFieldCompleteRun:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_MajorBattleFieldOccupiedGridCount:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiGetHandbook:
			return m_gamePlayerEnvBase._0024Kge(p2.P2, p2.P3, p2.P4);
		case MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiMasterWin:
			return m_gamePlayerEnvBase._0024lge(p2.P2);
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
			return m_gamePlayerEnvBase._0024Sfe();
		case MissionCompleteCondType.MissionCompleteCondType_SimulationGameGetInComes:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_SimulationGameFamePoints:
			return m_gamePlayerEnvBase._0024tfe();
		case MissionCompleteCondType.MissionCompleteCondType_SimulationGameRecuitActors:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_SimulationGameShowTunes:
			return m_gamePlayerEnvBase._0024ufe();
		default:
			DebugUtility._0024WDb("GetCondProgress Not Set, type={0}", p2.CondType);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterAchievementPointsNums:
			break;
		}
		return 0;
	}

	protected void _0024ZBc(GameEvent p1)
	{
		switch (p1.m_eventId)
		{
		case GameEventIdDefine.PlayerLoginDay:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_PlayerLoginDays);
			break;
		case GameEventIdDefine.AddItem:
			_0024bcc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.CharacterInnerPowerGradeUp:
			_0024ccc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.CharacterEquipEnhance:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnhanceTimes);
			break;
		case GameEventIdDefine.CompleteMission:
			_0024Ccc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.MissionWaitForConfirm:
			_0024dcc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.CharacterLevelUp:
			_0024Dcc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.CharacterWeaponLevelUp:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponEnhanceNum);
			break;
		case GameEventIdDefine.CharacterWeaponGradeUp:
			if (m_config.CompleteCondList.Count > 0)
			{
				MissionCompleteCondType condType = m_config.CompleteCondList.get_Item(0).CondType;
				if (condType == MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGradeTimes)
				{
					_0024Acc(condType);
				}
			}
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_ComposeItemNums);
			break;
		case GameEventIdDefine.DivineWeaponEnhanceUpgrade:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_CharacterDivineWeaponEnhance);
			break;
		case GameEventIdDefine.CharacterInnerForceRefineOne:
		{
			GameEventDefault gameEventDefault11 = p1 as GameEventDefault;
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_CharacterInnerForceRefineLightNum, gameEventDefault11.m_p2);
			break;
		}
		case GameEventIdDefine.CharacterEquipEnchantment:
			_0024kcc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.DelegateMissionCompleted:
			_0024Jcc(p1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.RiftSectionPass:
			_0024Fcc(p1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.CurrencyChange:
			_0024ecc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.SelectCard:
			_0024fcc(p1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.EnergyChange:
			_0024Ecc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.FriendInvite:
		{
			GameEventDefault gameEventDefault10 = p1 as GameEventDefault;
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_FriendInviteNums, gameEventDefault10.m_p1);
			break;
		}
		case GameEventIdDefine.ArenaBattle:
			_0024Gcc(p1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.CharacterStargazingLevelUp:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingLevelUpTimes);
			break;
		case GameEventIdDefine.CharacterUseAddExpItem:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_CharacterUseAddExpItem);
			break;
		case GameEventIdDefine.CompleteBattleAchievement:
			_0024jcc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.SecretsVictory:
			_0024gcc(p1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.CompleteWayPointEvent:
			_0024Kcc(p1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.Mozi:
			_0024lcc(p1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.TripodSelect:
		{
			GameEventDefault gameEventDefault9 = p1 as GameEventDefault;
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_SelectRecipeNums, gameEventDefault9.m_p1);
			break;
		}
		case GameEventIdDefine.ComposeSoul:
		case GameEventIdDefine.ComposeSpecial:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_ComposeItemNums);
			break;
		case GameEventIdDefine.SoulAddExp:
			_0024Occ(p1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.ArenaMysteryBattle:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_ArenaChallengeMysteryNums);
			break;
		case GameEventIdDefine.BattleWinWithinTurn:
			_0024Lcc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.JoinGuildExpedition:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_JoinGuildExpeditionNums);
			break;
		case GameEventIdDefine.AssistSharedDelegateMission:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_GuildSharedAssistNums);
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_DelegateGuidAssist);
			break;
		case GameEventIdDefine.ComposeSeal:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_ComposeItemNums);
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_ComposeSeal);
			break;
		case GameEventIdDefine.CompleteMountainChapter:
			_0024mcc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.CompletedCliqueMission:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueMission);
			break;
		case GameEventIdDefine.HalloweenBattleFinish:
			_0024Mcc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.HalloweenBattleNewGroupComplete:
			_0024ncc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.OldRegionBattle:
			_0024Ncc(p1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.BuddhaChallengeComplete:
			_0024occ(p1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.ShrineFinishTribute:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_TributeShrineNum);
			break;
		case GameEventIdDefine.BuyItemFromFixedStore:
			_0024pcc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.PlayerRecharge:
			_0024Pcc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.CharacterAchievementGetReward:
			_0024qcc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.Share:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_ShareNum);
			break;
		case GameEventIdDefine.BattleWithTeam:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_BattleWithTeamNum);
			break;
		case GameEventIdDefine.ShilipoGameLevelUp:
			_0024Qcc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.PeakArenaCompleteBattle:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_CompletePeakArenaBattle);
			break;
		case GameEventIdDefine.PeakArenaPlusCompleteBattle:
			if ((p1 as GameEventDefault).m_p1 == 1)
			{
				_0024Acc(MissionCompleteCondType.MissionCompleteCondType_PeakArenaPlusWinTimes);
			}
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_PeakArenaPlusCompleteTimes);
			break;
		case GameEventIdDefine.PeakArenaOldWorldCompleteBattle:
			if ((p1 as GameEventDefault).m_p1 == 1)
			{
				_0024Acc(MissionCompleteCondType.MissionCompleteCondType_PeakArenaOldWorldWinTimes);
			}
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_PeakArenaOldWorldCompleteTimes);
			break;
		case GameEventIdDefine.ShilipoGameComplete:
			_0024rcc(p1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.ShilipoGameHighestKillCountChange:
			_0024Rcc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.ClimbTowerEventCompleted:
			_0024scc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.ClimbTowerFinish:
			_0024Scc(p1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.JiuruTowerVictory:
		case GameEventIdDefine.JiuruTowerSweepFinished:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_CompleteJiuruTowerNum);
			break;
		case GameEventIdDefine.StarCrystalCondense:
		{
			GameEventDefault gameEventDefault8 = p1 as GameEventDefault;
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_CondenseStarCrystal, gameEventDefault8.m_p1);
			break;
		}
		case GameEventIdDefine.LionDanceCompleted:
			_0024DCc(p1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.MakeMoneyCompleted:
			_0024ACc(p1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.HomeMusicGameSongComplete:
			_0024HCc(p1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.HomeCookingComplete:
			_0024zcc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.HomeDailyMissionCompleted:
			_0024aCc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.BossChallengeExClearLevel:
			_0024iCc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.CliqueChallengeSweepFinished:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueChallengeSweepNum);
			break;
		case GameEventIdDefine.UnrealSeaSectionComplete:
			_0024ICc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.SoulRedefine:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_SoulRedefineCount);
			break;
		case GameEventIdDefine.SoulRemake:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_SoulRemakeCount);
			break;
		case GameEventIdDefine.GuildBattleUseTeam:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_GuildWarJoinCount);
			break;
		case GameEventIdDefine.OperationalActivityAdded:
			if ((from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataTianDiJourneyMilestoneActivityInfo()
				select keyValuePair.Key).ToList().Contains((p1 as GameEventDefault).m_p1))
			{
				_0024Acc(MissionCompleteCondType.MissionCompleteCondType_JoinActivityNumb);
			}
			break;
		case GameEventIdDefine.AddActivityActiveValue:
		{
			GameEventDefault gameEventDefault7 = p1 as GameEventDefault;
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_ActivityActiveValue, gameEventDefault7.m_p1);
			break;
		}
		case GameEventIdDefine.DrawPinBallMachine:
		{
			GameEventDefault gameEventDefault6 = p1 as GameEventDefault;
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_PinBallMachineNum, gameEventDefault6.m_p1);
			break;
		}
		case GameEventIdDefine.AcceptCharacterDelegateMission:
		{
			GameEventDefault gameEventDefault5 = p1 as GameEventDefault;
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_CharacterDelegateMissionNum, gameEventDefault5.m_p1);
			break;
		}
		case GameEventIdDefine.TearlessGateCompleteEvent:
			_0024tcc(p1 as GameEventDefault);
			_0024Tcc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.TearlessGateCompleteLevel:
			_0024ucc(p1 as EnumableGameEvent);
			_0024Ucc(p1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.TearlessGateCompleteGame:
			_0024vcc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.TearlessGateUseItem:
			_0024Vcc(p1 as EnumableGameEvent);
			_0024wcc(p1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.TearlessGateUseFaBao:
			_0024Wcc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.TearlessGateCostItem:
			_0024xcc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.FishGameFinished:
			_0024Xcc(p1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.YunShanRefineDemonMiniGameFinish:
		{
			ObjectGameEvent p2 = p1 as ObjectGameEvent;
			_0024ycc(p2);
			break;
		}
		case GameEventIdDefine.FriendAidUseComplete:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_FriendAidUseComplete);
			break;
		case GameEventIdDefine.HomeTravelEnd:
			_0024jCc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.AbysslChallengeBattleFinish:
			_0024JCc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.AbysslChallengeSweepFinish:
			_0024kCc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.AbysslChallengeNewSweepFinish:
			_0024KCc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.SBSectChallenge:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_SBSectChallengeCount);
			break;
		case GameEventIdDefine.SBSectDefendSuccess:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_SBSectDefendCount);
			break;
		case GameEventIdDefine.SBSectOrganUpgrade:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_SBSectOrganUpgradeCount);
			break;
		case GameEventIdDefine.SBSectOrganSurgeryStudy:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_SBSectOrganSurgeryStudy);
			break;
		case GameEventIdDefine.SBSectChallengeSuccess:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_SBSectChallengeSuccessCount);
			break;
		case GameEventIdDefine.SBSectKillOrganAccum:
		{
			GameEventDefault gameEventDefault4 = p1 as GameEventDefault;
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_SBSectKillOrganAccumCount, gameEventDefault4.m_p1);
			break;
		}
		case GameEventIdDefine.SBSectKillCharAccum:
		{
			GameEventDefault gameEventDefault3 = p1 as GameEventDefault;
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_SBSectKillCharAccumCount, gameEventDefault3.m_p1);
			break;
		}
		case GameEventIdDefine.SBSectForceHighestScoreUpdate:
			_0024mCc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.SBSectKillSpecialOrgan:
			_0024MCc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.SBSectBattleSuccess:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_SBSectBattleSuccessCount);
			break;
		case GameEventIdDefine.SBSectDefendEmbattle:
			_0024nCc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.SBSectKillBuilding:
		{
			GameEventDefault gameEventDefault2 = p1 as GameEventDefault;
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_SBSectKillBuildingCount, gameEventDefault2.m_p1);
			break;
		}
		case GameEventIdDefine.SBSectKillTrap:
		{
			GameEventDefault gameEventDefault = p1 as GameEventDefault;
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_SBSectKillTrapCount, gameEventDefault.m_p1);
			break;
		}
		case GameEventIdDefine.SBSectWinWithEnemyAlive:
			_0024oCc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.SBSectKillAllAndMainCity3Star:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_SBSectKillAllAndMainCity3Star);
			break;
		case GameEventIdDefine.SBSectKillAllAndWinLittleCity:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_SBSectKillAllAndWinLittleCity);
			break;
		case GameEventIdDefine.SBSectOnlyWinMainCityAnd3Star:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_SBSectOnlyWinMainCityAnd3Star);
			break;
		case GameEventIdDefine.SBSectOnlyWinLittleCityAnd3Star:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_SBSectOnlyWinLittleCityAnd3Star);
			break;
		case GameEventIdDefine.SBSectWinWithoutHuanShou:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_SBSectWinWithoutHuanShou);
			break;
		case GameEventIdDefine.SBSectWinAndAllCharacterAlive:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_SBSectWinAndAllCharacterAlive);
			break;
		case GameEventIdDefine.SBSectHuanShouCrystalEvolve:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouCrystalEvolveTimes);
			break;
		case GameEventIdDefine.SBSectHuanShouCrystalReforge:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouCrystalReforgeTimes);
			break;
		case GameEventIdDefine.SBSectHuanShouEnhance:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouEnhance);
			break;
		case GameEventIdDefine.BattleStatistics:
			_0024pCc(p1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.SouShenBattleFinish:
			_0024SCc(p1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.SouShenGetOriginalCard:
			_0024tCc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.SouShenExploreEventComplete:
			_0024TCc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.SouShenPVPFastCompleteBattle:
			_0024uCc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.CliqueChallengeVictory:
			_0024lCc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.SwordCompetitionPointCompleted:
			_0024LCc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.AppointCompleted:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_CompleteAppointTimes);
			break;
		case GameEventIdDefine.DailyMissionScoreChange:
			_0024UCc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.XiyouOpenCardPackage:
			_0024vCc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.XiyouStudyFaculty:
			_0024VCc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.XiyouUseGold:
			_0024wCc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.XiyouCompleteEvent:
			_0024WCc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.XiyouFinishGame:
			_0024xCc(p1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.XiyouFinishBattle:
			_0024XCc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.XiyouBossBattleFinish:
			_0024yCc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.FengShenTrainingInstructionExec:
			_0024fdc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.FengShenPractice:
			_0024Fdc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.FengShenMapEventComplete:
			_0024gdc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.FengShenBattleFinish:
			_0024Gdc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.HotSpringStartGame:
			_0024Acc(MissionCompleteCondType.MissionCompleteCondType_HotSpringStartGame);
			break;
		case GameEventIdDefine.HotSpringFinishGame:
			_0024YCc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.ItemRemove:
			_0024Bcc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.Suhun:
			_0024zCc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.RelicBattleFinished:
			_0024hdc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.CTriditionalStyleFinished:
			_0024Hdc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.PeakArenaDataShow:
			_0024idc(p1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.JiuRuProBattleFinished:
			_0024Idc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.SixXuanXuProgress:
			_0024jdc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.MajorBattleFieldTargetOccupied:
		case GameEventIdDefine.MajorBattleFieldOccupiedGridCountChanged:
		case GameEventIdDefine.MajorBattleFieldEnemyDefeated:
		case GameEventIdDefine.MajorBattleFieldRunWon:
			_0024Jdc(p1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.TaiWuXiShuaiProgress:
			_0024kdc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.CelebrityGameFinish:
			_0024Kdc(p1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.OldWorldClassisWeeklyCurrencyGet:
			_0024ldc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.FriendGiveReputation:
			_0024Ldc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.OldWorldClassisTreasureBoxGet:
			_0024mdc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.AssistCooperateDelegateMission:
			_0024Mdc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.SimulationOperate:
			_0024ndc(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.SimulationRecuitActor:
			_0024Ndc(p1 as GameEventDefault);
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

	protected DateTime _0024acc()
	{
		return m_gamePlayerEnvBase._0024PUd();
	}

	private void _0024Acc(MissionCompleteCondType p1, int p2 = 1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			if (m_config.CompleteCondList.get_Item(i).CondType == p1)
			{
				_0024adc(i, p2);
			}
		}
	}

	private void _0024bcc(GameEventDefault p1)
	{
		int p2 = p1.m_p1;
		int p3 = p1.m_p2;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.m_p1);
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
					_0024adc(i, p1.m_p2);
				}
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SouShenGainItemCount)
			{
				int p4 = missionCompleteCondInfo.P2;
				int p5 = missionCompleteCondInfo.P3;
				if (p4 != p2 || p5 != (int)configDataItemInfo.ItemType)
				{
					break;
				}
				if (p3 > 0)
				{
					_0024adc(i, p1.m_p2);
				}
			}
		}
	}

	private void _0024Bcc(GameEventDefault p1)
	{
		int p2 = p1.m_p1;
		int p3 = p1.m_p2;
		if (ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.m_p1) == null)
		{
			return;
		}
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ConsumeItem && missionCompleteCondInfo.P1 == p2)
			{
				_0024adc(i, p3);
			}
		}
	}

	private void _0024ccc(GameEventDefault p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CharacterInnerLevelTimes && (missionCompleteCondInfo.P1 == 0 || missionCompleteCondInfo.P1 == p1.m_p1))
			{
				_0024adc(i, 1);
			}
		}
	}

	private void _0024Ccc(GameEventDefault p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteMission && missionCompleteCondInfo.P1 == p1.m_p1)
			{
				_0024Adc(i, 1);
			}
		}
	}

	private void _0024dcc(GameEventDefault p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteAllDailyMissionNum)
			{
				if (ConfigDataLoader.Instance.GetPlayerDailyMissionCompleteTaskList().Contains(p1.m_p1) && _0024gCc() == 1)
				{
					_0024adc(i, 1);
				}
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteMissionNumWhenWaitConfirm && p1.m_p1 == missionCompleteCondInfo.P1)
			{
				_0024adc(i, 1);
			}
		}
	}

	private void _0024Dcc(GameEventDefault p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			m_config.CompleteCondList.get_Item(i);
		}
	}

	private void _0024ecc(GameEventDefault p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (p1.m_p2 < 0 && (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ConsumeGold || missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ConsumeCrystal))
			{
				_0024adc(i, -p1.m_p2);
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ConsumeCurrency && p1.m_p1 == missionCompleteCondInfo.P1 && p1.m_p2 < 0)
			{
				_0024adc(i, -p1.m_p2);
			}
		}
	}

	private void _0024Ecc(GameEventDefault p1)
	{
		GameFunctionType p2 = (GameFunctionType)p1.m_p2;
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (p1.m_p1 < 0)
			{
				if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ConsumeEnergy)
				{
					_0024adc(i, -p1.m_p1);
				}
			}
			else if (p1.m_p1 > 0 && missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CrystalBuyEngeryTimes && p2 == GameFunctionType.GameFunctionType_BuyEnergy)
			{
				_0024adc(i, 1);
			}
		}
	}

	private void _0024fcc(EnumableGameEvent p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType != MissionCompleteCondType.MissionCompleteCondType_SelectCard)
			{
				continue;
			}
			ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p1.m_p1);
			if (configDataCardPoolInfo != null)
			{
				if (missionCompleteCondInfo.P1 == 0)
				{
					_0024adc(i, p1.m_p3);
				}
				else if ((configDataCardPoolInfo.PoolType == CardPoolType.CardPoolType_Free && missionCompleteCondInfo.P1 == 1) || (configDataCardPoolInfo.PoolType == CardPoolType.CardPoolType_Crystal && missionCompleteCondInfo.P1 == 2))
				{
					_0024adc(i, p1.m_p3);
				}
			}
		}
	}

	private void _0024Fcc(EnumableGameEvent p1)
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
				_0024adc(i, 1);
				continue;
			}
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p1.m_p1);
			if (configDataRiftSectionInfo != null && ((missionCompleteCondInfo.P1 == 1 && configDataRiftSectionInfo.ChapterInfo.Hard == RiftChapterDifficult.RiftChapterDifficult_Normal) || (missionCompleteCondInfo.P2 == 2 && configDataRiftSectionInfo.ChapterInfo.Hard == RiftChapterDifficult.RiftChapterDifficult_Hard)))
			{
				_0024adc(i, 1);
			}
		}
	}

	private void _0024gcc(EnumableGameEvent p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SecretsVictoryTimes && p1.m_p1 == missionCompleteCondInfo.P1)
			{
				_0024adc(i, 1);
			}
		}
	}

	private void _0024Gcc(EnumableGameEvent p1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ArenaTimes)
		{
			_0024adc(num, 1);
		}
		else
		{
			_ = missionCompleteCondInfo.CondType;
			_ = 71;
		}
		if (p1.m_p1 == 1)
		{
			List<int> param = p1.m_param;
			switch (missionCompleteCondInfo.CondType)
			{
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimes:
			case MissionCompleteCondType.MissionCompleteCondType_ArenaConsecutiveWin:
				_0024adc(num, 1);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesWithoutCareer:
				if (param != null && param.Count > 0)
				{
					_0024hcc((CareerType)missionCompleteCondInfo.P1, param, num);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesOnlyRarity:
				if (param != null && param.Count > 0)
				{
					_0024Hcc((Rarity)missionCompleteCondInfo.P1, param, num);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesWithoutRarity:
				if (param != null && param.Count > 0)
				{
					_0024icc((Rarity)missionCompleteCondInfo.P1, param, num);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesWithoutActorSign:
				if (param != null && param.Count > 0)
				{
					_0024Icc((ActorSign)missionCompleteCondInfo.P1, param, num);
				}
				break;
			}
		}
		else if (p1.m_p1 == 0 && missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ArenaConsecutiveWin)
		{
			_0024Adc(num, 0);
		}
		DebugUtility._0024VDb("LBGamePlayerProcessingMissionBase::OnArenaBattle, isWin={0}", p1.m_p1);
	}

	private void _0024hcc(CareerType p1, List<int> p2, int p3)
	{
		foreach (int item in p2)
		{
			IStaticActor staticActor = m_gamePlayerEnvBase._0024snD(item);
			if (staticActor == null || staticActor._0024ZgC() == p1)
			{
				return;
			}
		}
		_0024adc(p3, 1);
	}

	private void _0024Hcc(Rarity p1, List<int> p2, int p3)
	{
		foreach (int item in p2)
		{
			IStaticActor staticActor = m_gamePlayerEnvBase._0024snD(item);
			if (staticActor == null || staticActor._0024aGC() != p1)
			{
				return;
			}
		}
		_0024adc(p3, 1);
	}

	private void _0024icc(Rarity p1, List<int> p2, int p3)
	{
		foreach (int item in p2)
		{
			IStaticActor staticActor = m_gamePlayerEnvBase._0024snD(item);
			if (staticActor == null || staticActor._0024aGC() == p1)
			{
				return;
			}
		}
		_0024adc(p3, 1);
	}

	private void _0024Icc(ActorSign p1, List<int> p2, int p3)
	{
		foreach (int item in p2)
		{
			IStaticActor staticActor = m_gamePlayerEnvBase._0024snD(item);
			if (staticActor == null || staticActor._0024XgC() == p1)
			{
				return;
			}
		}
		_0024adc(p3, 1);
	}

	private void _0024jcc(GameEventDefault p1)
	{
	}

	private void _0024Jcc(EnumableGameEvent p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteDelegateMission && missionCompleteCondInfo.P1 == p1.m_p1)
			{
				_0024Adc(i, 1);
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteDelegateMissionNums)
			{
				_0024adc(i, 1);
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteQualityDelegateMissionNums)
			{
				ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1.m_p1);
				if (configDataDelegateMissionInfo != null && (int)configDataDelegateMissionInfo.Quality >= missionCompleteCondInfo.P1)
				{
					_0024adc(i, 1);
				}
			}
		}
	}

	private void _0024kcc(GameEventDefault p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnchantmentTimes)
			{
				_0024adc(i, 1);
				continue;
			}
			_ = missionCompleteCondInfo.CondType;
			_ = 79;
		}
	}

	private void _0024Kcc(EnumableGameEvent p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo condInfo = m_config.CompleteCondList.get_Item(i);
			if (condInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_WayPointEventFortuitousTimes)
			{
				ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p1.m_p1);
				if (configDataWayPointEventInfo != null && configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous)
				{
					_0024adc(i, 1);
				}
			}
			else if (condInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SpecialWayPointEventFortuitousTimes)
			{
				ConfigDataWayPointEventInfo configDataWayPointEventInfo2 = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p1.m_p1);
				if (configDataWayPointEventInfo2 != null && configDataWayPointEventInfo2.EventType == WayPointEventType.WayPointEventType_Fortuitous && configDataWayPointEventInfo2.RandomEventCategoryInfo != null && configDataWayPointEventInfo2.RandomEventCategoryInfo.Exists((ConfigDataRandomEventCategoryInfo configDataRandomEventCategoryInfo) => configDataRandomEventCategoryInfo.ID == condInfo.P1))
				{
					_0024adc(i, 1);
				}
			}
			else if (condInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteWayPointTimes || condInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteWayPoint)
			{
				ConfigDataMissionWayPointListInfo configDataMissionWayPointListInfo = ConfigDataLoader.Instance.GetConfigDataMissionWayPointListInfo(condInfo.P1);
				if (configDataMissionWayPointListInfo != null && configDataMissionWayPointListInfo.WayPointList.Contains(p1.m_p1))
				{
					DebugUtility._0024VDb("WayPoint Activity Mission {0} SUCCESS with condInfo :{1} and {2}", _0024Hje(), condInfo.P1, p1.m_p1);
					_0024adc(i, 1);
				}
			}
			else if (condInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompletedDangerFortuitousNum)
			{
				ConfigDataWayPointEventInfo configDataWayPointEventInfo3 = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p1.m_p1);
				if (configDataWayPointEventInfo3 != null && configDataWayPointEventInfo3.EventType == WayPointEventType.WayPointEventType_Fortuitous && configDataWayPointEventInfo3.IsDanger)
				{
					_0024adc(i, 1);
				}
			}
			else if (condInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteSpecificWorldWayPointTimes)
			{
				ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p1.m_p4);
				if (configDataWorldMapInfo == null)
				{
					break;
				}
				ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(condInfo.P2);
				if (configDataMissionCompleteCondExtendParamInfo == null || !configDataMissionCompleteCondExtendParamInfo.ExtendListParam.Contains((int)configDataWorldMapInfo.Type))
				{
					break;
				}
				ConfigDataWayPointEventInfo configDataWayPointEventInfo4 = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p1.m_p1);
				if (configDataWayPointEventInfo4 == null || configDataWayPointEventInfo4.EventType == WayPointEventType.WayPointEventType_Fortuitous)
				{
					break;
				}
				_0024adc(i, 1);
			}
		}
	}

	private void _0024lcc(ObjectGameEvent p1)
	{
		BattleRecord battleRecord = p1._0024HHb<BattleRecord>(0);
		BattleStatisticsInfo battleStatisticsInfo = p1._0024HHb<BattleStatisticsInfo>(1);
		int num = p1._0024HHb<int>(2);
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			switch (missionCompleteCondInfo.CondType)
			{
			case MissionCompleteCondType.MissionCompleteCondType_MoziBattleScene:
				if (missionCompleteCondInfo.P1 == num && battleRecord.m_battleSceneId == missionCompleteCondInfo.P2)
				{
					_0024adc(i, 1);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_MoziBattleGroup:
				if (missionCompleteCondInfo.P1 == num)
				{
					ConfigDataMoziBattleGroupInfo configDataMoziBattleGroupInfo2 = ConfigDataLoader.Instance.GetConfigDataMoziBattleGroupInfo(missionCompleteCondInfo.P2);
					if (configDataMoziBattleGroupInfo2 != null && configDataMoziBattleGroupInfo2.BattleSceneList.Contains(battleRecord.m_battleSceneId))
					{
						_0024adc(i, 1);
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
						_0024adc(i, 1);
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
						_0024adc(i, 1);
					}
				}
				break;
			default:
				DebugUtility._0024VDb("Unknown Mozi Activity Mission with {0} and condInfoType :{1}", _0024Hje(), missionCompleteCondInfo.CondType);
				break;
			}
		}
	}

	private void _0024Lcc(GameEventDefault p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_BattleWinWithinTurn && missionCompleteCondInfo.P1 == p1.m_p1 && missionCompleteCondInfo.P2 >= p1.m_p2)
			{
				_0024Adc(i, 1);
			}
		}
	}

	private void _0024mcc(GameEventDefault p1)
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
				_0024adc(i, 1);
			}
			else if (missionCompleteCondInfo.P1 > 0)
			{
				ConfigDataMountainInfo configDataMountainInfo = ConfigDataLoader.Instance.GetConfigDataMountainInfo(p1.m_p1);
				if (configDataMountainInfo != null && configDataMountainInfo.Level == missionCompleteCondInfo.P1)
				{
					_0024adc(i, 1);
				}
			}
		}
	}

	private void _0024Mcc(GameEventDefault p1)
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
				_0024adc(i, 1);
			}
			else if (missionCompleteCondInfo.P1 > 0)
			{
				ConfigDataHalloweenLevel configDataHalloweenLevel = ConfigDataLoader.Instance.GetConfigDataHalloweenLevel(p1.m_p1);
				if (configDataHalloweenLevel != null && configDataHalloweenLevel.GroupId == missionCompleteCondInfo.P1)
				{
					_0024adc(i, 1);
				}
			}
		}
	}

	private void _0024ncc(GameEventDefault p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			if (m_config.CompleteCondList.get_Item(i).CondType == MissionCompleteCondType.MissionCompleteCondType_CompletedHalloweenGroupNums)
			{
				_0024adc(i, 1);
			}
		}
	}

	private void _0024Ncc(EnumableGameEvent p1)
	{
		bool flag = p1.m_p1 == 1;
		bool flag2 = p1.m_p4 == 1;
		OldRegionCopyType p2 = (OldRegionCopyType)p1.m_p2;
		_ = p1.m_p3;
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (((missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteOldRegionTimes) & flag) && missionCompleteCondInfo.P1 == (int)p2)
			{
				if (missionCompleteCondInfo.P2 == 0)
				{
					_0024adc(i, 1);
				}
				else if ((missionCompleteCondInfo.P2 == 1) & flag2)
				{
					_0024adc(i, 1);
				}
			}
		}
	}

	private void _0024occ(ObjectGameEvent p1)
	{
		p1._0024HHb<int>(0);
		List<int> list = p1._0024HHb<List<int>>(1);
		List<int> collection = p1._0024HHb<List<int>>(2);
		int num = p1._0024HHb<int>(3);
		int num2 = p1._0024HHb<int>(4);
		int num3 = p1._0024HHb<int>(5);
		int num4 = p1._0024HHb<int>(6);
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithAliveCount)
			{
				if (num2 >= missionCompleteCondInfo.P1 && num3 >= missionCompleteCondInfo.P2 && num4 == missionCompleteCondInfo.P3)
				{
					_0024adc(i, 1);
				}
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithBattleTurn)
			{
				if (num <= missionCompleteCondInfo.P1 && num3 >= missionCompleteCondInfo.P2 && (missionCompleteCondInfo.P3 == 0 || num4 == missionCompleteCondInfo.P3))
				{
					_0024adc(i, 1);
				}
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithSupportAffixCount)
			{
				if (list.Count <= missionCompleteCondInfo.P1 && num3 >= missionCompleteCondInfo.P2 && num4 == missionCompleteCondInfo.P3)
				{
					_0024adc(i, 1);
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
					if (list2._0024Af(configDataMissionCompleteCondExtendParamInfo.ExtendListParam) && num3 >= missionCompleteCondInfo.P2 && num4 == missionCompleteCondInfo.P3)
					{
						_0024adc(i, 1);
					}
				}
				else
				{
					DebugUtility._0024WDb("GetConfigDataMissionCompleteCondExtendParamInfo failed, missionId={0} extendId={1}", _0024Hje(), missionCompleteCondInfo.P1);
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
					if (list3._0024bf(configDataMissionCompleteCondExtendParamInfo2.ExtendListParam) && num3 >= missionCompleteCondInfo.P2 && num4 == missionCompleteCondInfo.P3)
					{
						_0024adc(i, 1);
					}
				}
				else
				{
					DebugUtility._0024WDb("GetConfigDataMissionCompleteCondExtendParamInfo failed, missionId={0} extendId={1}", _0024Hje(), missionCompleteCondInfo.P1);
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
					if (list4._0024Af(configDataMissionCompleteCondExtendParamInfo3.ExtendListParam) && list4._0024bf(configDataMissionCompleteCondExtendParamInfo4.ExtendListParam) && num3 >= missionCompleteCondInfo.P3 && num4 == missionCompleteCondInfo.P4)
					{
						_0024adc(i, 1);
					}
				}
				else
				{
					DebugUtility._0024WDb("GetConfigDataMissionCompleteCondExtendParamInfo failed, missionId={0} extendId1={1} extendId1={2}", _0024Hje(), missionCompleteCondInfo.P1, missionCompleteCondInfo.P2);
				}
			}
		}
	}

	private void _0024Occ(ObjectGameEvent p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SoulStoneUpTimes)
			{
				int p2 = p1._0024HHb<int>(3);
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2);
				if (configDataItemInfo == null)
				{
					break;
				}
				if (missionCompleteCondInfo.P1 == 0 || configDataItemInfo.Rarity == (Rarity)missionCompleteCondInfo.P2)
				{
					_0024adc(i, 1);
				}
			}
		}
	}

	private void _0024pcc(GameEventDefault p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_BuyItemFromFixedStore)
			{
				if (p1.m_p1 == missionCompleteCondInfo.P1)
				{
					_0024Adc(i, 1);
				}
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_BuyItemFromFixedStoreNums && p1.m_p1 == missionCompleteCondInfo.P1)
			{
				_0024adc(i, p1.m_p3);
			}
		}
	}

	private void _0024Pcc(GameEventDefault p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			if (m_config.CompleteCondList.get_Item(i).CondType == MissionCompleteCondType.MissionCompleteCondType_Recharge)
			{
				_0024Adc(i, 1);
			}
		}
	}

	private void _0024qcc(GameEventDefault p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			if (m_config.CompleteCondList.get_Item(i).CondType == MissionCompleteCondType.MissionCompleteCondType_GetFootprint)
			{
				int footprint = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(p1.m_p2).Footprint;
				if (footprint > 0)
				{
					_0024adc(i, footprint);
				}
			}
		}
	}

	private void _0024Qcc(GameEventDefault p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ShilipoGameLevel && p1.m_p1 >= missionCompleteCondInfo.P1)
			{
				_0024Adc(i, 1);
			}
		}
	}

	private void _0024rcc(ObjectGameEvent p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ShilipoGameCompletedNum)
			{
				_0024adc(i, 1);
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_KillShilipoGameBuffMonster)
			{
				Dictionary<int, int> dictionary = p1._0024HHb<Dictionary<int, int>>(0);
				if (dictionary == null)
				{
					continue;
				}
				foreach (KeyValuePair<int, int> item in dictionary)
				{
					ConfigDataXianJianGameEnemyInfo configDataXianJianGameEnemyInfo = ConfigDataLoader.Instance.GetConfigDataXianJianGameEnemyInfo(item.Key);
					if (configDataXianJianGameEnemyInfo.XianJianKilledEffectType == XianJianKilledEffectType.XianJianKilledEffectType_Buff_A || configDataXianJianGameEnemyInfo.XianJianKilledEffectType == XianJianKilledEffectType.XianJianKilledEffectType_Buff_B || configDataXianJianGameEnemyInfo.XianJianKilledEffectType == XianJianKilledEffectType.XianJianKilledEffectType_Buff_C || configDataXianJianGameEnemyInfo.XianJianKilledEffectType == XianJianKilledEffectType.XianJianKilledEffectType_Buff_D)
					{
						_0024adc(i, item.Value);
					}
				}
			}
			else
			{
				if (missionCompleteCondInfo.CondType != MissionCompleteCondType.MissionCompleteCondType_KillShilipoGameMonster)
				{
					continue;
				}
				Dictionary<int, int> dictionary2 = p1._0024HHb<Dictionary<int, int>>(0);
				if (dictionary2 == null)
				{
					continue;
				}
				foreach (KeyValuePair<int, int> item2 in dictionary2)
				{
					if (item2.Key == missionCompleteCondInfo.P1)
					{
						_0024adc(i, item2.Value);
					}
				}
			}
		}
	}

	private void _0024Rcc(GameEventDefault p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ShilipoGameHighestKillNum && p1.m_p1 >= missionCompleteCondInfo.P1)
			{
				_0024Adc(i, 1);
			}
		}
	}

	private void _0024scc(GameEventDefault p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteClimbTowerEvent && p1.m_p1 == missionCompleteCondInfo.P1 && p1.m_p2 == missionCompleteCondInfo.P2)
			{
				_0024Adc(i, 1);
			}
		}
	}

	private void _0024Scc(ObjectGameEvent p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_FinishClimbTower)
			{
				int num = p1._0024HHb<int>(0);
				bool flag = p1._0024HHb<List<int>>(1)?.Contains(missionCompleteCondInfo.P2) ?? false;
				if ((num == missionCompleteCondInfo.P1) & flag)
				{
					_0024Adc(i, 1);
				}
			}
		}
	}

	private void _0024tcc(GameEventDefault p1)
	{
		int p2 = p1.m_p1;
		ConfigDataTearlessGateGameInfo configDataTearlessGateGameInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateGameInfo(p2);
		if (configDataTearlessGateGameInfo == null || !configDataTearlessGateGameInfo.MissionList.Contains(m_config.ID))
		{
			return;
		}
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			int p3 = p1.m_p2;
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(p3);
			if (configDataTearlessGateEventInfo == null)
			{
				continue;
			}
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			switch (missionCompleteCondInfo.CondType)
			{
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateEvent:
				if (p3 == missionCompleteCondInfo.P1)
				{
					_0024Adc(i, 1);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateEventTimes:
				if (p3 == missionCompleteCondInfo.P1)
				{
					_0024adc(i, 1);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateEventTimesSpecificType:
				if (configDataTearlessGateEventInfo.EventType == (TearlessGateEventType)missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P3 == 0 || configDataTearlessGateEventInfo.SourceType == (TearlessGateEventSourceType)missionCompleteCondInfo.P3))
				{
					_0024adc(i, 1);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateBattleEventTimes:
				if (configDataTearlessGateEventInfo.BattleEventInfo != null && configDataTearlessGateEventInfo.BattleEventInfo.MonsterType == (TearlessGateMonsterType)missionCompleteCondInfo.P1)
				{
					_0024adc(i, 1);
				}
				break;
			}
		}
	}

	private void _0024Tcc(GameEventDefault p1)
	{
		int p2 = p1.m_p2;
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyCompleteEvent && p2 == missionCompleteCondInfo.P1)
			{
				_0024adc(i, 1);
			}
		}
	}

	private void _0024ucc(EnumableGameEvent p1)
	{
		int p2 = p1.m_p1;
		ConfigDataTearlessGateGameInfo configDataTearlessGateGameInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateGameInfo(p2);
		if (configDataTearlessGateGameInfo == null || !configDataTearlessGateGameInfo.MissionList.Contains(m_config.ID))
		{
			return;
		}
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateLevel && p1.m_p2 >= missionCompleteCondInfo.P1)
			{
				_0024Adc(i, 1);
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateLevelTimesWithFabao && p1.m_p2 == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P3 == 0 || p1.m_param.Contains(missionCompleteCondInfo.P3)))
			{
				_0024adc(i, 1);
			}
		}
	}

	private void _0024Ucc(EnumableGameEvent p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyThroughLayer && p1.m_p2 >= missionCompleteCondInfo.P2 && p1.m_param.Contains(missionCompleteCondInfo.P1))
			{
				_0024adc(i, 1);
			}
		}
	}

	private void _0024vcc(GameEventDefault p1)
	{
		int p2 = p1.m_p1;
		ConfigDataTearlessGateGameInfo configDataTearlessGateGameInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateGameInfo(p2);
		if (configDataTearlessGateGameInfo == null || !configDataTearlessGateGameInfo.MissionList.Contains(m_config.ID))
		{
			return;
		}
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateLevelTimes && p1.m_p2 >= missionCompleteCondInfo.P1)
			{
				_0024adc(i, 1);
			}
		}
	}

	private void _0024Vcc(EnumableGameEvent p1)
	{
		int p2 = p1.m_p1;
		ConfigDataTearlessGateGameInfo configDataTearlessGateGameInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateGameInfo(p2);
		if (configDataTearlessGateGameInfo == null || !configDataTearlessGateGameInfo.MissionList.Contains(m_config.ID))
		{
			return;
		}
		int p3 = p1.m_p2;
		ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(p3);
		if (configDataTearlessGateItemInfo == null)
		{
			return;
		}
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_UseTearlessGateItemTimesSpecificType && configDataTearlessGateItemInfo.ItemType == (TearlessGateItemType)missionCompleteCondInfo.P1)
			{
				_0024adc(i, 1);
			}
		}
	}

	private void _0024wcc(EnumableGameEvent p1)
	{
		int p2 = p1.m_p2;
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			int p3 = missionCompleteCondInfo.P1;
			int p4 = missionCompleteCondInfo.P3;
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyUseItemCount && p1.m_param.Contains(p3) && ConfigDataLoader.Instance.GetConfigDataTearlessGateItemGroupInfo(p4).Items.Contains(p2))
			{
				_0024adc(i, 1);
			}
		}
	}

	private void _0024Wcc(GameEventDefault p1)
	{
		int p2 = p1.m_p2;
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyUseFaBaoCount && missionCompleteCondInfo.P1 == p2)
			{
				_0024adc(i, 1);
			}
		}
	}

	private void _0024xcc(GameEventDefault p1)
	{
		int p2 = p1.m_p1;
		ConfigDataTearlessGateGameInfo configDataTearlessGateGameInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateGameInfo(p2);
		if (configDataTearlessGateGameInfo == null || !configDataTearlessGateGameInfo.MissionList.Contains(m_config.ID))
		{
			return;
		}
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CostTearlessGateItemTimes && p1.m_p2 == missionCompleteCondInfo.P1)
			{
				_0024adc(i, p1.m_p3);
			}
		}
	}

	private void _0024Xcc(ObjectGameEvent p1)
	{
		if (p1 == null)
		{
			return;
		}
		int num = p1._0024HHb<int>(0);
		int num2 = p1._0024HHb<int>(1);
		List<int> list = p1._0024HHb<List<int>>(2);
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
						_0024Adc(i, 1);
					}
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_JoinFishLevel:
				if (num == missionCompleteCondInfo.P1)
				{
					_0024Adc(i, 1);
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
					_0024adc(i, num3);
				}
				break;
			}
			case MissionCompleteCondType.MissionCompleteCondType_AccCatchFishCount:
				_0024adc(i, list.Count);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FishLevelCompleteScore:
				if (num == missionCompleteCondInfo.P1 && num2 >= missionCompleteCondInfo.P2)
				{
					_0024Adc(i, 1);
				}
				break;
			}
		}
	}

	private void _0024ycc(ObjectGameEvent p1)
	{
		int num = p1._0024HHb<int>(0);
		int num2 = p1._0024HHb<int>(1);
		p1._0024HHb<int>(2);
		int num3 = p1._0024HHb<int>(3);
		int num4 = p1._0024HHb<int>(4);
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			switch (missionCompleteCondInfo.CondType)
			{
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonSingleGameReachScore:
				if (num == missionCompleteCondInfo.P1)
				{
					int num7 = _0024ddc(i);
					if (num2 > num7)
					{
						_0024Adc(i, num2);
					}
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonSingleGameCompleteBonusOrder:
				if (num == missionCompleteCondInfo.P1)
				{
					int num6 = _0024ddc(i);
					if (num4 > num6)
					{
						_0024Adc(i, num4);
					}
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonSingleGameCompleteOrder:
				if (num == missionCompleteCondInfo.P1)
				{
					int num5 = _0024ddc(i);
					if (num3 > num5)
					{
						_0024Adc(i, num3);
					}
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccRefineDemonCompleteOrder:
				if (num == missionCompleteCondInfo.P1)
				{
					_0024adc(i, num3);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccRefineDemonCompleteBonusOrder:
				if (num == missionCompleteCondInfo.P1)
				{
					_0024adc(i, num4);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonFinishTimes:
				if (num == missionCompleteCondInfo.P1)
				{
					_0024adc(i, 1);
				}
				break;
			}
		}
	}

	private int _0024Ycc(MissionCompleteCondInfo p1)
	{
		List<BagItem> list = new List<BagItem>();
		if (p1.P2 == -1)
		{
			foreach (BagItem item in m_gamePlayerEnvBase._0024wyD((BagItem bagItem) => bagItem.ItemConfig.ItemType == ItemType.ItemType_EnchantmentScroll))
			{
				if (!list.Exists((BagItem bagItem) => bagItem.ItemConfig.ID == item.ItemConfig.ID))
				{
					list.Add(item);
				}
			}
			return list.Count;
		}
		Rarity needRarity = (Rarity)p1.P2;
		foreach (BagItem item2 in m_gamePlayerEnvBase._0024wyD((BagItem bagItem) => bagItem.ItemConfig.Rarity == needRarity && bagItem.ItemConfig.ItemType == ItemType.ItemType_EnchantmentScroll))
		{
			if (!list.Exists((BagItem bagItem) => bagItem.ItemConfig.ID == item2.ItemConfig.ID))
			{
				list.Add(item2);
			}
		}
		return Enumerable.Count(list);
	}

	private void _0024zcc(GameEventDefault p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_HomeCookingUnlockSpecialFood)
			{
				_0024Zcc(missionCompleteCondInfo, i, p1);
				break;
			}
		}
	}

	private void _0024Zcc(MissionCompleteCondInfo p1, int p2, GameEventDefault p3)
	{
		int p4 = p3.m_p1;
		bool flag = p3.m_p5 == 1;
		if ((p1.P1 == p4) & flag)
		{
			_0024adc(p2, 1);
		}
	}

	private void _0024aCc(GameEventDefault p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			if (m_config.CompleteCondList.get_Item(i).CondType == MissionCompleteCondType.MissionCompleteCondType_CharacterHomeAchievementCompletedCount)
			{
				_0024adc(i, 1);
				break;
			}
		}
	}

	private void _0024ACc(ObjectGameEvent p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			switch (missionCompleteCondInfo.CondType)
			{
			case MissionCompleteCondType.MissionCompleteCondType_MakeMoneyGameLevel:
				_0024dCc(p1, i);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_MakeMoneyGameCompletedCount:
				_0024adc(i, 1);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_MakeMoneyGameHighestScore:
				_0024CCc(p1, missionCompleteCondInfo, i);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_KillMakeMoneyGameMonsterSignalGame:
				_0024cCc(p1, missionCompleteCondInfo, i);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_KillMakeMoneyGameMonsterAllGame:
				_0024BCc(p1, missionCompleteCondInfo, i);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_NotKillMakeMoneyGameMonster:
				_0024bCc(p1, missionCompleteCondInfo, i);
				break;
			}
		}
	}

	private void _0024bCc(ObjectGameEvent p1, MissionCompleteCondInfo p2, int p3)
	{
		if (!p1._0024HHb<Dictionary<int, int>>(2).ContainsKey(p2.P1))
		{
			_0024adc(p3, 1);
		}
	}

	private void _0024BCc(ObjectGameEvent p1, MissionCompleteCondInfo p2, int p3)
	{
		Dictionary<int, int> dictionary = p1._0024HHb<Dictionary<int, int>>(2);
		if (dictionary.ContainsKey(p2.P1))
		{
			_0024adc(p3, dictionary.get_Item(p2.P1));
		}
	}

	private void _0024cCc(ObjectGameEvent p1, MissionCompleteCondInfo p2, int p3)
	{
		Dictionary<int, int> dictionary = p1._0024HHb<Dictionary<int, int>>(2);
		if (dictionary.ContainsKey(p2.P1) && dictionary.get_Item(p2.P1) >= p2.P2)
		{
			_0024adc(p3, 1);
		}
	}

	private void _0024CCc(ObjectGameEvent p1, MissionCompleteCondInfo p2, int p3)
	{
		if (p1._0024HHb<int>(1) >= p2.P1)
		{
			_0024adc(p3, 1);
		}
	}

	private void _0024dCc(ObjectGameEvent p1, int p2)
	{
		int num = p1._0024HHb<int>(0);
		if (num > 0)
		{
			_0024adc(p2, num);
		}
	}

	private void _0024DCc(ObjectGameEvent p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			switch (missionCompleteCondInfo.CondType)
			{
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceCount:
				_0024adc(i, 1);
				return;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceSong:
				_0024FCc(p1, missionCompleteCondInfo, i);
				return;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceAllSongAllMode:
				_0024eCc(p1, i);
				return;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceSongMoreThanBatterCount:
				_0024fCc(p1, missionCompleteCondInfo, i);
				return;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceSongMoreThanBlowCount:
				_0024ECc(p1, missionCompleteCondInfo, i);
				return;
			}
		}
	}

	private void _0024eCc(ObjectGameEvent p1, int p2)
	{
		if (p1._0024HHb<bool>(4))
		{
			_0024adc(p2, 1);
		}
	}

	private void _0024ECc(ObjectGameEvent p1, MissionCompleteCondInfo p2, int p3)
	{
		int num = p1._0024HHb<int>(0);
		int num2 = p1._0024HHb<int>(3);
		if (num == p2.P1 && num2 >= p2.P2)
		{
			_0024adc(p3, 1);
		}
	}

	private void _0024fCc(ObjectGameEvent p1, MissionCompleteCondInfo p2, int p3)
	{
		int num = p1._0024HHb<int>(0);
		int num2 = p1._0024HHb<int>(2);
		if (num == p2.P1 && num2 >= p2.P2)
		{
			_0024adc(p3, 1);
		}
	}

	private void _0024FCc(ObjectGameEvent p1, MissionCompleteCondInfo p2, int p3)
	{
		int num = p1._0024HHb<int>(0);
		int num2 = p1._0024HHb<int>(1);
		if (p2.P1 == num && p2.P2 <= num2)
		{
			_0024adc(p3, 1);
		}
	}

	protected int _0024gCc()
	{
		foreach (int playerDailyMissionCompleteTask in ConfigDataLoader.Instance.GetPlayerDailyMissionCompleteTaskList())
		{
			if (m_gamePlayerEnvBase._0024UyD(playerDailyMissionCompleteTask, out var _) && !m_gamePlayerEnvBase._0024tyD(playerDailyMissionCompleteTask) && !m_gamePlayerEnvBase._0024uyD(playerDailyMissionCompleteTask))
			{
				return 0;
			}
		}
		return 1;
	}

	protected bool _0024GCc()
	{
		if (!MissionHelper._0024WJb(_0024Gje().MissionType))
		{
			return false;
		}
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			if (!_0024Cdc(i))
			{
				return true;
			}
		}
		return false;
	}

	protected int _0024hCc(int p1)
	{
		ConfigDataMissionSetInfo configDataMissionSetInfo = ConfigDataLoader.Instance.GetConfigDataMissionSetInfo(p1);
		if (configDataMissionSetInfo == null || configDataMissionSetInfo.MissionList.Count == 0)
		{
			return 0;
		}
		foreach (int mission in configDataMissionSetInfo.MissionList)
		{
			if (!m_gamePlayerEnvBase._0024tyD(mission) && !m_gamePlayerEnvBase._0024uyD(mission))
			{
				return 0;
			}
		}
		return 1;
	}

	protected void _0024HCc(ObjectGameEvent p1)
	{
		MusicGameSongPlayResult musicGameSongPlayResult = p1._0024HHb<MusicGameSongPlayResult>(0);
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
				_0024Adc(i, 1);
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
						_0024Adc(i, 1);
					}
				}
				else
				{
					DebugUtility._0024WDb("Invalid mission CompletedHomeMusicGameSong extend, missionId={0} extendId={1}", _0024Hje(), missionCompleteCondInfo.P2);
				}
			}
		}
	}

	private void _0024iCc(GameEventDefault p1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_FinishBossChallengeExNum && p1.m_p1 != 0 && missionCompleteCondInfo.P1 == p1.m_p2)
		{
			_0024adc(num, 1);
		}
	}

	private void _0024ICc(GameEventDefault p1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteUnrealSeaSection && missionCompleteCondInfo.P1 == p1.m_p1)
		{
			_0024Adc(num, 1);
		}
	}

	protected void _0024jCc(GameEventDefault p1)
	{
		if (m_config.CompleteCondList.get_Item(0).CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteHomeTravelTimes)
		{
			_0024adc(0, 1);
		}
	}

	protected void _0024JCc(GameEventDefault p1)
	{
		if (m_config.CompleteCondList.get_Item(0).CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteAbyssChallengeBattleTimes)
		{
			_0024adc(0, 1);
		}
	}

	protected void _0024kCc(GameEventDefault p1)
	{
		if (m_config.CompleteCondList.get_Item(0).CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteAbyssChallengeBattleTimes)
		{
			_0024adc(0, 1);
		}
	}

	protected void _0024KCc(GameEventDefault p1)
	{
		if (m_config.CompleteCondList.get_Item(0).CondType == MissionCompleteCondType.MissionCompleteCondType_AbysslChallengeNewSweepFinish)
		{
			_0024adc(0, 1);
		}
	}

	private void _0024lCc(GameEventDefault p1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueChallengeTimes && (missionCompleteCondInfo.P1 == -1 || missionCompleteCondInfo.P1 == p1.m_p1))
		{
			_0024adc(num, 1);
		}
	}

	private void _0024LCc(GameEventDefault p1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteSwordCompetitionPointTimes && (missionCompleteCondInfo.P1 == -1 || missionCompleteCondInfo.P1 == p1.m_p1))
		{
			_0024adc(num, 1);
		}
	}

	protected void _0024mCc(GameEventDefault p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SBSectForceHighestScore)
			{
				int num = Math.Min(p1.m_p1, missionCompleteCondInfo.P1);
				int num2 = _0024ddc(i);
				if (num > num2)
				{
					_0024Adc(i, num);
				}
			}
		}
	}

	protected void _0024MCc(GameEventDefault p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SBSectKillSpecialOrganCount && missionCompleteCondInfo.P2 == p1.m_p1)
			{
				_0024adc(i, p1.m_p2);
			}
		}
	}

	protected void _0024nCc(GameEventDefault p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SBSectEmbattleCount && (missionCompleteCondInfo.P2 == 0 || p1.m_p1 == missionCompleteCondInfo.P2))
			{
				_0024adc(i, 1);
			}
		}
	}

	protected void _0024NCc(ObjectGameEvent p1)
	{
		foreach (SBSectChallengeReportCityInfo cityReport in p1._0024HHb<SBSectChallengeReportInfo>(0).CityReports)
		{
			_ = cityReport;
		}
	}

	protected void _0024oCc(GameEventDefault p1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SBSectWinWithEnemyAlive && p1.m_p1 >= missionCompleteCondInfo.P2)
			{
				_0024adc(i, 1);
			}
		}
	}

	protected bool _0024OCc(int p1, int p2, int p3, List<int> p4 = null, int p5 = 0)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
		if (configDataSouShenCardInfo == null)
		{
			return false;
		}
		if (p2 != 0 && (int)configDataSouShenCardInfo.Rarity < p2)
		{
			return false;
		}
		int num = configDataSouShenCardInfo.InitCost + p5;
		if (p3 != 0 && num < p3)
		{
			return false;
		}
		if (p4 != null)
		{
			bool flag = false;
			foreach (int item in p4)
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

	protected void _0024pCc(ObjectGameEvent p1)
	{
		p1._0024HHb<int>(0);
		BattleStatisticsInfo battleStatisticsInfo = p1._0024HHb<BattleStatisticsInfo>(1);
		BattleRecord battleRecord = p1._0024HHb<BattleRecord>(2);
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
		switch (missionCompleteCondInfo.CondType)
		{
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleKillCardAcc:
		{
			int p14 = missionCompleteCondInfo.P2;
			int p15 = missionCompleteCondInfo.P3;
			if (!battleStatisticsInfo.SouShenCardStats.TryGetValue("0", out var value6) || value6.CardStats == null)
			{
				break;
			}
			int num8 = 0;
			foreach (SouShenCardStat cardStat in value6.CardStats)
			{
				if (p14 == 0 || cardStat.CardType == (SouShenCardType)p14)
				{
					ConfigDataSouShenCardInfo configDataSouShenCardInfo2 = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(cardStat.CardId);
					if (configDataSouShenCardInfo2 != null && (p15 < 0 || configDataSouShenCardInfo2.InitCost >= p15 * 100))
					{
						num8++;
					}
				}
			}
			_0024adc(0, num8);
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleUseCardCountCheck:
		{
			int p9 = missionCompleteCondInfo.P1;
			PropertyCompare.CompareOperator p10 = (PropertyCompare.CompareOperator)missionCompleteCondInfo.P2;
			int p11 = missionCompleteCondInfo.P3;
			List<int> list = null;
			if (p11 != 0)
			{
				ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(p11);
				if (configDataMissionCompleteCondExtendParamInfo != null)
				{
					list = configDataMissionCompleteCondExtendParamInfo.ExtendListParam;
				}
			}
			int num2 = 0;
			int num3 = 0;
			int num4 = int.MaxValue;
			int num5 = 0;
			int num6 = int.MaxValue;
			if (list != null)
			{
				if (list.Count >= 1)
				{
					num2 = list.get_Item(0);
				}
				if (list.Count >= 2)
				{
					num3 = list.get_Item(1) * 100;
				}
				if (list.Count >= 3)
				{
					num4 = list.get_Item(2) * 100;
				}
				if (list.Count >= 4)
				{
					num5 = list.get_Item(3);
				}
				if (list.Count >= 5)
				{
					num6 = list.get_Item(4);
				}
			}
			if (!battleStatisticsInfo.SouShenCardStats.TryGetValue(m_gamePlayerEnvBase._0024qkD(), out var value3))
			{
				break;
			}
			int num7 = 0;
			foreach (SouShenCardStat cardStat2 in value3.CardStats)
			{
				ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(cardStat2.CardId);
				if (configDataSouShenCardInfo != null && (num2 == 0 || configDataSouShenCardInfo.CardType == (SouShenCardType)num2) && cardStat2.ManaCost * 100 >= num3 && cardStat2.ManaCost * 100 <= num4 && (int)configDataSouShenCardInfo.Rarity >= num5 && (int)configDataSouShenCardInfo.Rarity <= num6)
				{
					num7++;
				}
			}
			if (PropertyCompare._0024Mf(p10, num7, p9))
			{
				_0024adc(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleRefinerLeftHpPercentCheck:
		{
			bool flag2 = missionCompleteCondInfo.P1 == 0;
			PropertyCompare.CompareOperator p17 = (PropertyCompare.CompareOperator)missionCompleteCondInfo.P2;
			int p18 = missionCompleteCondInfo.P3;
			string text2 = null;
			text2 = ((!flag2) ? "0" : m_gamePlayerEnvBase._0024qkD());
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(text2, out var value8))
			{
				int monsterRefinerHpPercent = value8.MonsterRefinerHpPercent;
				if (PropertyCompare._0024Mf(p17, monsterRefinerHpPercent, p18))
				{
					_0024adc(0, 1);
				}
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleLibCardRemainCheck:
		{
			bool flag = missionCompleteCondInfo.P1 == 0;
			PropertyCompare.CompareOperator p7 = (PropertyCompare.CompareOperator)missionCompleteCondInfo.P2;
			int p8 = missionCompleteCondInfo.P3;
			string text = null;
			text = ((!flag) ? "0" : m_gamePlayerEnvBase._0024qkD());
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(text, out var value2))
			{
				int remainLibCardCount = value2.RemainLibCardCount;
				if (PropertyCompare._0024Mf(p7, remainLibCardCount, p8))
				{
					_0024adc(0, 1);
				}
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleRefinerTakeDamageCheck:
		{
			bool flag6 = missionCompleteCondInfo.P1 == 0;
			PropertyCompare.CompareOperator p30 = (PropertyCompare.CompareOperator)missionCompleteCondInfo.P2;
			int p31 = missionCompleteCondInfo.P3;
			string text5 = null;
			text5 = ((!flag6) ? "0" : m_gamePlayerEnvBase._0024qkD());
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(text5, out var cardStatistics) && battleStatisticsInfo.PlayerStatisticsInfos.TryGetValue(text5, out var value16))
			{
				CharacterBattleStatistics characterBattleStatistics = value16.ChacterBattleStatisticsInfos.Find((CharacterBattleStatistics characterBattleStatistics2) => characterBattleStatistics2.CharId == cardStatistics.MonsterRefinerCharId && characterBattleStatistics2.MasterCharId == 0);
				int p32 = 0;
				if (characterBattleStatistics != null)
				{
					p32 = characterBattleStatistics.BeDamaged;
				}
				if (PropertyCompare._0024Mf(p30, p32, p31))
				{
					_0024adc(0, 1);
				}
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleTeamAccBuffLevel:
		{
			bool flag3 = missionCompleteCondInfo.P1 == 0;
			int p20 = missionCompleteCondInfo.P2;
			int p21 = missionCompleteCondInfo.P3;
			string text3 = null;
			text3 = ((!flag3) ? "0" : m_gamePlayerEnvBase._0024qkD());
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(text3, out var value10) && value10.TeammateAccBuffTotalLayerMap.TryGetValue(p20, out var value11) && value11 >= p21)
			{
				_0024adc(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleSummonerSameTime:
		{
			int p19 = missionCompleteCondInfo.P1;
			string key4 = m_gamePlayerEnvBase._0024qkD();
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(key4, out var value9) && value9.MaxSummonActorExistCount >= p19)
			{
				_0024adc(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleRefinerKilledBy:
		{
			bool flag4 = missionCompleteCondInfo.P1 == 0;
			int p23 = missionCompleteCondInfo.P2;
			int p24 = missionCompleteCondInfo.P3;
			string text4 = null;
			text4 = ((!flag4) ? "0" : m_gamePlayerEnvBase._0024qkD());
			if (!battleStatisticsInfo.SouShenCardStats.TryGetValue(text4, out var value13) || value13.MonsterRefinerKillSourceInfo == null)
			{
				break;
			}
			switch (p23)
			{
			case 1:
				if (value13.MonsterRefinerKillSourceInfo.m_srcType == DamageSourceType.Buff && value13.MonsterRefinerKillSourceInfo.m_srcParam1 == p24)
				{
					_0024adc(0, 1);
				}
				break;
			case 2:
				if (value13.MonsterRefinerKillSourceInfo.m_srcType == DamageSourceType.Skill && value13.MonsterRefinerKillSourceInfo.m_srcParam1 == p24)
				{
					_0024adc(0, 1);
				}
				break;
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleAbsoluteDamageCause:
		{
			int p13 = missionCompleteCondInfo.P1;
			string key2 = m_gamePlayerEnvBase._0024qkD();
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(key2, out var value5) && (int)((value5.TotalAbsoluteDamage > int.MaxValue) ? int.MaxValue : value5.TotalAbsoluteDamage) >= p13)
			{
				_0024adc(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleHealCause:
		{
			int p22 = missionCompleteCondInfo.P1;
			string key5 = m_gamePlayerEnvBase._0024qkD();
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(key5, out var value12) && (int)((value12.TotalHeal > int.MaxValue) ? int.MaxValue : value12.TotalHeal) >= p22)
			{
				_0024adc(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleCauseDamageTotal:
		{
			int p33 = missionCompleteCondInfo.P1;
			int p34 = missionCompleteCondInfo.P2;
			int p35 = missionCompleteCondInfo.P3;
			string key7 = m_gamePlayerEnvBase._0024qkD();
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(key7, out var value17) && p34 == 2 && value17.SkillId2Damage.TryGetValue(p35, out var value18) && value18 >= p33)
			{
				_0024adc(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleCoDefendTriggerNum:
		{
			int p36 = missionCompleteCondInfo.P1;
			string key8 = m_gamePlayerEnvBase._0024qkD();
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(key8, out var value19) && value19.CoDefendTriggerTimes >= p36)
			{
				_0024adc(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattlePlaceFacilityCount:
		{
			int p16 = missionCompleteCondInfo.P1;
			string key3 = m_gamePlayerEnvBase._0024qkD();
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(key3, out var value7) && value7.PlaceFacilityCount >= p16)
			{
				_0024adc(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleGuardTriggerNum:
		{
			int p12 = missionCompleteCondInfo.P1;
			string key = m_gamePlayerEnvBase._0024qkD();
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(key, out var value4) && value4.GuardAttackTriggerTimesOneTurn >= p12)
			{
				_0024adc(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleUseCardCountAcc:
		{
			if (!battleStatisticsInfo.SouShenCardStats.TryGetValue(m_gamePlayerEnvBase._0024qkD(), out var value14))
			{
				break;
			}
			int p25 = missionCompleteCondInfo.P2;
			int p26 = missionCompleteCondInfo.P3;
			int num9 = 0;
			if (p25 != 0)
			{
				ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo2 = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(p25);
				if (configDataMissionCompleteCondExtendParamInfo2 != null)
				{
					foreach (SouShenCardStat cardStat3 in value14.CardStats)
					{
						if (configDataMissionCompleteCondExtendParamInfo2.ExtendListParam.Contains(cardStat3.CardId))
						{
							num9++;
						}
					}
				}
			}
			if (p26 != 0)
			{
				ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo3 = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(p26);
				if (configDataMissionCompleteCondExtendParamInfo3 != null)
				{
					foreach (int spellEffect in ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(value14.MonsterRefinerId).SpellEffects)
					{
						if (configDataMissionCompleteCondExtendParamInfo3.ExtendListParam.Contains(spellEffect))
						{
							num9 += value14.MonsterRefinerSpellUseCount;
							break;
						}
					}
				}
			}
			if (num9 > 0)
			{
				_0024adc(0, num9);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleUseSpellTimes:
		{
			int p27 = missionCompleteCondInfo.P1;
			int p28 = missionCompleteCondInfo.P2;
			int p29 = missionCompleteCondInfo.P3;
			List<int> list2 = null;
			List<int> list3 = null;
			if (p28 != 0)
			{
				ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo4 = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(p28);
				if (configDataMissionCompleteCondExtendParamInfo4 != null)
				{
					list2 = configDataMissionCompleteCondExtendParamInfo4.ExtendListParam;
				}
			}
			if (p29 != 0)
			{
				ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo5 = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(p29);
				if (configDataMissionCompleteCondExtendParamInfo5 != null)
				{
					list3 = configDataMissionCompleteCondExtendParamInfo5.ExtendListParam;
				}
			}
			string key6 = m_gamePlayerEnvBase._0024qkD();
			if (!battleStatisticsInfo.SouShenCardStats.TryGetValue(key6, out var value15))
			{
				break;
			}
			int num10 = 0;
			if (list2 != null)
			{
				foreach (SouShenCardStat cardStat4 in value15.CardStats)
				{
					if (list2.Contains(cardStat4.CardId))
					{
						num10++;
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
					num10 += value15.MonsterRefinerSpellUseCount;
				}
			}
			if (num10 >= p27)
			{
				_0024adc(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleWithCardGroup:
		{
			PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = battleRecord.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_playerCtxKey == m_gamePlayerEnvBase._0024qkD());
			if (playerTeamBattleFormationInfo == null || playerTeamBattleFormationInfo.m_cardGroupInfo == null)
			{
				break;
			}
			int p2 = missionCompleteCondInfo.P1;
			int p3 = missionCompleteCondInfo.P2;
			int p4 = missionCompleteCondInfo.P3;
			int p5 = missionCompleteCondInfo.P4;
			int num = 0;
			if (p3 == 0 || p3 == 1)
			{
				foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in playerTeamBattleFormationInfo.m_cardGroupInfo.CharacterCards)
				{
					SouShenCardGroupCharacterInfo value = characterCard.Value;
					int p6 = value._0024Jmb() * 100;
					if (_0024OCc(value.Id, p4, p5, null, p6))
					{
						num++;
					}
				}
			}
			if (p3 == 0 || p3 == 2)
			{
				foreach (KeyValuePair<int, int> monsterCardId in playerTeamBattleFormationInfo.m_cardGroupInfo.MonsterCardIds)
				{
					if (_0024OCc(monsterCardId.Key, p4, p5))
					{
						num += monsterCardId.Value;
					}
				}
			}
			if (p3 == 0 || p3 == 3)
			{
				foreach (KeyValuePair<int, int> spellCardId in playerTeamBattleFormationInfo.m_cardGroupInfo.SpellCardIds)
				{
					if (_0024OCc(spellCardId.Key, p4, p5))
					{
						num += spellCardId.Value;
					}
				}
			}
			if (num > p2)
			{
				_0024adc(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_XiyouBattleUseCardTimes:
			_0024rCc(p1);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_XiyouBattleMillingCount:
			_0024RCc(p1);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_XiyouBattleUseCardInTurn:
			_0024sCc(p1);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuBattleRate:
			_0024qCc(p1);
			break;
		}
	}

	private BattleResultSixXuanXuExtraInfo _0024PCc(ObjectGameEvent p1)
	{
		if (p1._0024IHb() < 4)
		{
			return null;
		}
		BattleResultExtraInfo battleResultExtraInfo = p1._0024HHb<BattleResultExtraInfo>(3);
		if (battleResultExtraInfo == null || battleResultExtraInfo._0024kid() != BattleResultExtraInfoType.SixXuanXu)
		{
			return null;
		}
		return battleResultExtraInfo as BattleResultSixXuanXuExtraInfo;
	}

	private void _0024qCc(ObjectGameEvent p1)
	{
		BattleResultSixXuanXuExtraInfo battleResultSixXuanXuExtraInfo = _0024PCc(p1);
		if (battleResultSixXuanXuExtraInfo != null)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
			if (battleResultSixXuanXuExtraInfo.EntryId == missionCompleteCondInfo.P2 && battleResultSixXuanXuExtraInfo.MaxBattleRate >= missionCompleteCondInfo.P1)
			{
				_0024Adc(0, 1);
			}
		}
	}

	private BattleResultXiyouExtraInfo _0024QCc(ObjectGameEvent p1)
	{
		if (p1._0024IHb() < 4)
		{
			return null;
		}
		BattleResultExtraInfo battleResultExtraInfo = p1._0024HHb<BattleResultExtraInfo>(3);
		if (battleResultExtraInfo == null || battleResultExtraInfo._0024kid() != BattleResultExtraInfoType.Xiyou)
		{
			return null;
		}
		return battleResultExtraInfo as BattleResultXiyouExtraInfo;
	}

	private void _0024rCc(ObjectGameEvent p1)
	{
		BattleResultXiyouExtraInfo battleResultXiyouExtraInfo = _0024QCc(p1);
		if (battleResultXiyouExtraInfo == null)
		{
			return;
		}
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
		if (battleResultXiyouExtraInfo.GameConfId != missionCompleteCondInfo.P1 || (missionCompleteCondInfo.P4 != -1 && battleResultXiyouExtraInfo.DifficultyLevel < missionCompleteCondInfo.P4))
		{
			return;
		}
		BattleStatisticsInfo battleStatisticsInfo = p1._0024HHb<BattleStatisticsInfo>(1);
		string key = m_gamePlayerEnvBase._0024qkD();
		if (!battleStatisticsInfo.SouShenCardStats.TryGetValue(key, out var value))
		{
			return;
		}
		int num = 0;
		int p2 = missionCompleteCondInfo.P2;
		List<int> list = null;
		if (p2 != 0)
		{
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(p2);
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
		int p3 = missionCompleteCondInfo.P3;
		if (num >= p3)
		{
			_0024adc(0, 1);
		}
	}

	private void _0024RCc(ObjectGameEvent p1)
	{
		BattleResultXiyouExtraInfo battleResultXiyouExtraInfo = _0024QCc(p1);
		if (battleResultXiyouExtraInfo == null)
		{
			return;
		}
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
		if (battleResultXiyouExtraInfo.GameConfId != missionCompleteCondInfo.P1 || (missionCompleteCondInfo.P3 != -1 && battleResultXiyouExtraInfo.DifficultyLevel < missionCompleteCondInfo.P3))
		{
			return;
		}
		BattleStatisticsInfo battleStatisticsInfo = p1._0024HHb<BattleStatisticsInfo>(1);
		string key = m_gamePlayerEnvBase._0024qkD();
		if (battleStatisticsInfo.SouShenCardStats.TryGetValue(key, out var value))
		{
			int p2 = missionCompleteCondInfo.P2;
			if (value.MillingCardCount >= p2)
			{
				_0024adc(0, 1);
			}
		}
	}

	private void _0024sCc(ObjectGameEvent p1)
	{
		BattleResultXiyouExtraInfo battleResultXiyouExtraInfo = _0024QCc(p1);
		if (battleResultXiyouExtraInfo == null)
		{
			return;
		}
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
		if (battleResultXiyouExtraInfo.GameConfId != missionCompleteCondInfo.P1 || (missionCompleteCondInfo.P4 != -1 && battleResultXiyouExtraInfo.DifficultyLevel < missionCompleteCondInfo.P4))
		{
			return;
		}
		BattleStatisticsInfo battleStatisticsInfo = p1._0024HHb<BattleStatisticsInfo>(1);
		string key = m_gamePlayerEnvBase._0024qkD();
		if (!battleStatisticsInfo.SouShenCardStats.TryGetValue(key, out var value))
		{
			return;
		}
		int p2 = missionCompleteCondInfo.P3;
		List<int> list = null;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (p2 != 0)
		{
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(p2);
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
		int p3 = missionCompleteCondInfo.P2;
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			if (item.Value >= p3)
			{
				_0024adc(0, 1);
				break;
			}
		}
	}

	protected void _0024SCc(ObjectGameEvent p1)
	{
		int num = p1._0024HHb<int>(0);
		bool flag = p1._0024HHb<int>(2) > 0;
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
			_0024adc(0, 1);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_SouShenGuildBattle:
			if (flag && p1._0024HHb<int>(3) == 2 && (missionCompleteCondInfo.P2 == -1 || missionCompleteCondInfo.P2 == p1._0024HHb<int>(4)))
			{
				_0024adc(0, 1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_SouShenBossBattle:
			if (flag && p1._0024HHb<int>(3) == 1 && (missionCompleteCondInfo.P2 == -1 || missionCompleteCondInfo.P2 == p1._0024HHb<int>(4)))
			{
				_0024adc(0, 1);
			}
			break;
		}
	}

	protected void _0024tCc(GameEventDefault p1)
	{
		int p2 = p1.m_p1;
		int p3 = p1.m_p2;
		int p4 = p1.m_p3;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SoushenGainCardCount)
		{
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(missionCompleteCondInfo.P2);
			int num = 0;
			int p5 = 0;
			int p6 = 0;
			if (configDataMissionCompleteCondExtendParamInfo != null)
			{
				if (configDataMissionCompleteCondExtendParamInfo.ExtendListParam.Count != 3)
				{
					DebugUtility._0024VDb("LBGamePlayerProcessingMissionBase::OnSouShenGetOriginalCard, param error.");
					return;
				}
				num = configDataMissionCompleteCondExtendParamInfo.ExtendListParam.get_Item(0);
				p5 = configDataMissionCompleteCondExtendParamInfo.ExtendListParam.get_Item(1);
				p6 = configDataMissionCompleteCondExtendParamInfo.ExtendListParam.get_Item(2);
			}
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo2 = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(missionCompleteCondInfo.P3);
			int p7 = missionCompleteCondInfo.P4;
			List<int> p8 = null;
			if (configDataMissionCompleteCondExtendParamInfo2 != null)
			{
				p8 = configDataMissionCompleteCondExtendParamInfo2.ExtendListParam;
			}
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p2);
			if (configDataSouShenCardInfo != null && (num == 0 || configDataSouShenCardInfo.CardType == (SouShenCardType)num) && _0024OCc(p2, p5, p6, p8) && (p7 == 0 || p4 == p7))
			{
				_0024adc(0, p3);
			}
		}
		else
		{
			if (missionCompleteCondInfo.CondType != MissionCompleteCondType.MissionCompleteCondType_SoushenGainCardCount2)
			{
				return;
			}
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo3 = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(missionCompleteCondInfo.P2);
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			if (configDataMissionCompleteCondExtendParamInfo3 != null)
			{
				if (configDataMissionCompleteCondExtendParamInfo3.ExtendListParam.Count != 3)
				{
					DebugUtility._0024VDb("LBGamePlayerProcessingMissionBase::OnSouShenGetOriginalCard, param error.");
					return;
				}
				num2 = configDataMissionCompleteCondExtendParamInfo3.ExtendListParam.get_Item(0);
				num3 = configDataMissionCompleteCondExtendParamInfo3.ExtendListParam.get_Item(1);
				num4 = configDataMissionCompleteCondExtendParamInfo3.ExtendListParam.get_Item(2);
			}
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo4 = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(missionCompleteCondInfo.P3);
			int p9 = missionCompleteCondInfo.P4;
			List<int> list = null;
			if (configDataMissionCompleteCondExtendParamInfo4 != null)
			{
				list = configDataMissionCompleteCondExtendParamInfo4.ExtendListParam;
			}
			ConfigDataSouShenCardInfo configDataSouShenCardInfo2 = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p2);
			if (configDataSouShenCardInfo2 == null || (num2 != 0 && configDataSouShenCardInfo2.CardType != (SouShenCardType)num2) || (num3 != 0 && configDataSouShenCardInfo2.Rarity != (Rarity)num3) || (num4 != 0 && configDataSouShenCardInfo2.InitCost != num4))
			{
				return;
			}
			if (list != null)
			{
				bool flag = false;
				foreach (int item in list)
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
			if (p9 == 0 || p4 == p9)
			{
				_0024adc(0, p3);
			}
		}
	}

	protected void _0024TCc(GameEventDefault p1)
	{
		int p2 = p1.m_p1;
		int p3 = p1.m_p2;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SouShenFinishEventCount)
		{
			int p4 = missionCompleteCondInfo.P2;
			int p5 = missionCompleteCondInfo.P3;
			int p6 = missionCompleteCondInfo.P4;
			ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(p2);
			if (configDataSouShenExploreEventInfo != null && (p4 == 0 || configDataSouShenExploreEventInfo.Area == p4) && (p5 == 0 || configDataSouShenExploreEventInfo.TriggerType == (SouShenExploreEventTriggerType)p5) && (p6 == 0 || p3 == p6))
			{
				_0024adc(0, 1);
			}
		}
		else
		{
			if (missionCompleteCondInfo.CondType != MissionCompleteCondType.MissionCompleteCondType_SouShenFinishExploreEvent2)
			{
				return;
			}
			int p7 = missionCompleteCondInfo.P2;
			if (p7 == 0)
			{
				DebugUtility._0024WDb("mission config error, missionId={0} type:{1}", _0024Hje(), missionCompleteCondInfo.CondType);
				return;
			}
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(p7);
			if (configDataMissionCompleteCondExtendParamInfo == null)
			{
				DebugUtility._0024WDb("mission config error, missionId={0} type:{1}", _0024Hje(), missionCompleteCondInfo.CondType);
			}
			else if (configDataMissionCompleteCondExtendParamInfo.ExtendListParam.Contains(p2))
			{
				_0024adc(0, 1);
			}
		}
	}

	protected void _0024uCc(GameEventDefault p1)
	{
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SouShenPVPBattle && (missionCompleteCondInfo.P2 == -1 || missionCompleteCondInfo.P2 == p1.m_p1))
		{
			_0024adc(0, 1);
		}
	}

	private void _0024UCc(GameEventDefault p1)
	{
		int num = 0;
		if (m_config.CompleteCondList.get_Item(num).CondType == MissionCompleteCondType.MissionCompleteCondType_GainDailyMissionScore)
		{
			_0024adc(num, p1.m_p1);
		}
	}

	private void _0024vCc(GameEventDefault p1)
	{
		int p2 = p1.m_p1;
		int p3 = p1.m_p2;
		int p4 = p1.m_p3;
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_OpenXiyouCardPack)
		{
			if (p2 == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P4 == -1 || p3 >= missionCompleteCondInfo.P4))
			{
				ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(missionCompleteCondInfo.P3);
				if (configDataMissionCompleteCondExtendParamInfo != null && configDataMissionCompleteCondExtendParamInfo.ExtendListParam.Contains(p4))
				{
					_0024adc(num, 1);
				}
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_OpenXiyouCardPack2 && p2 == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P3 == -1 || p3 >= missionCompleteCondInfo.P3))
		{
			_0024adc(num, 1);
		}
	}

	private void _0024VCc(GameEventDefault p1)
	{
		int num = 0;
		if (m_config.CompleteCondList.get_Item(num).CondType == MissionCompleteCondType.MissionCompleteCondType_StudyXiyouFaculty)
		{
			_0024adc(num, 1);
		}
	}

	private void _0024wCc(GameEventDefault p1)
	{
		int p2 = p1.m_p1;
		int p3 = p1.m_p2;
		int p4 = p1.m_p3;
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_UseXiyouGold && p2 == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P3 == -1 || p3 >= missionCompleteCondInfo.P3))
		{
			_0024adc(num, p4);
		}
	}

	private void _0024WCc(GameEventDefault p1)
	{
		int p2 = p1.m_p1;
		int p3 = p1.m_p2;
		int p4 = p1.m_p3;
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteXiyouEvent)
		{
			if (p2 == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P3 == -1 || p3 >= missionCompleteCondInfo.P3) && missionCompleteCondInfo.P2 == p4)
			{
				_0024Adc(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteXiyouEvent2 && p2 == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P2 == -1 || missionCompleteCondInfo.P2 == p4) && (missionCompleteCondInfo.P3 == -1 || p3 >= missionCompleteCondInfo.P3))
		{
			_0024adc(num, 1);
		}
	}

	private void _0024xCc(ObjectGameEvent p1)
	{
		int num = p1._0024HHb<int>(0);
		int num2 = p1._0024HHb<int>(1);
		bool flag = p1._0024HHb<bool>(8);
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
			int num5 = p1._0024HHb<int>(2);
			if (missionCompleteCondInfo.P2 == -1 || num5 == missionCompleteCondInfo.P2)
			{
				int num6 = p1._0024HHb<int>(3);
				if (missionCompleteCondInfo.P4 == -1 || num6 >= missionCompleteCondInfo.P4)
				{
					_0024Adc(num3, 1);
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
			HashSet<int> hashSet = p1._0024HHb<HashSet<int>>(4);
			foreach (int item in configDataMissionCompleteCondExtendParamInfo.ExtendListParam)
			{
				if (!hashSet.Contains(item))
				{
					return;
				}
			}
			_0024Adc(num3, 1);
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
			Dictionary<int, int> dictionary = p1._0024HHb<Dictionary<int, int>>(7);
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
			_0024Adc(num3, 1);
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGameLimitCardCount:
			if (flag && num == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P3 == -1 || num2 >= missionCompleteCondInfo.P3) && p1._0024HHb<int>(5) <= missionCompleteCondInfo.P2)
			{
				_0024Adc(num3, 1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGameLimitRelicCount:
			if (flag && num == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P3 == -1 || num2 >= missionCompleteCondInfo.P3) && p1._0024HHb<int>(6) <= missionCompleteCondInfo.P2)
			{
				_0024Adc(num3, 1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGame2:
			if (flag && num == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P2 == -1 || num2 >= missionCompleteCondInfo.P2))
			{
				int num4 = p1._0024HHb<int>(9);
				if (missionCompleteCondInfo.P4 == -1 || num4 == missionCompleteCondInfo.P4)
				{
					_0024adc(num3, 1);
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

	private void _0024XCc(GameEventDefault p1)
	{
		int p2 = p1.m_p1;
		int p3 = p1.m_p2;
		int p4 = p1.m_p3;
		int p5 = p1.m_p4;
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_FinishXiyouBattleLimitTurnCount && p2 == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P4 == -1 || p3 >= missionCompleteCondInfo.P4) && p4 <= missionCompleteCondInfo.P2)
		{
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(missionCompleteCondInfo.P3);
			if (configDataMissionCompleteCondExtendParamInfo != null && configDataMissionCompleteCondExtendParamInfo.ExtendListParam.Contains(p5))
			{
				_0024Adc(num, 1);
			}
		}
	}

	private void _0024yCc(GameEventDefault p1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_XiyouBossBattle && (missionCompleteCondInfo.P2 == -1 || missionCompleteCondInfo.P2 == p1.m_p1))
		{
			_0024adc(num, 1);
		}
	}

	private void _0024YCc(GameEventDefault p1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		int p2 = p1.m_p1;
		int p3 = p1.m_p2;
		int p4 = p1.m_p3;
		int p5 = p1.m_p4;
		switch (missionCompleteCondInfo.CondType)
		{
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringFinishGame:
			if (p3 >= missionCompleteCondInfo.P2)
			{
				_0024adc(num, 1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringFinishSpecifiedLevelAndScore:
			if ((missionCompleteCondInfo.P1 == -1 || p2 == missionCompleteCondInfo.P1) && p3 >= missionCompleteCondInfo.P2)
			{
				_0024Adc(num, 1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringFinishSpecifiedLevelAndWishCount:
			if ((missionCompleteCondInfo.P1 == -1 || p2 == missionCompleteCondInfo.P1) && p4 >= missionCompleteCondInfo.P2)
			{
				_0024Adc(num, 1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringTotalCollectFeeling:
			if (p5 > 0)
			{
				_0024adc(num, p5);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringTotalFinishWishCount:
			if (p4 > 0)
			{
				_0024adc(num, p4);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringGetFeelingRoleNums:
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringGetFeelingSpecifiedRole:
			break;
		}
	}

	private void _0024zCc(GameEventDefault p1)
	{
		int p2 = p1.m_p1;
		int p3 = p1.m_p2;
		ConfigDataSoulStoneInfo configDataSoulStoneInfo = ConfigDataLoader.Instance.GetConfigDataSoulStoneInfo(p2);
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
		int p4 = missionCompleteCondInfo.P1;
		if (p4 != 0)
		{
			ConfigDataSoulSuitListInfo configDataSoulSuitListInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitListInfo(p4);
			if (configDataSoulSuitListInfo == null || !configDataSoulSuitListInfo.SoulSuitIds.Contains(configDataSoulStoneInfo.SuitGroupId))
			{
				return;
			}
		}
		int p5 = missionCompleteCondInfo.P2;
		if (p5 == 0 || p3 >= p5)
		{
			_0024adc(num, 1);
		}
	}

	protected void _0024ZCc(GameEventIdDefine p1)
	{
		if (_0024vNb == GameEventIdDefine.None)
		{
			_0024vNb = p1;
			return;
		}
		if (_0024VNb == null)
		{
			_0024VNb = new List<GameEventIdDefine>();
		}
		_0024VNb.AddUnique(p1);
	}

	protected void _0024adc(int p1, int p2)
	{
		if (p1 != 0)
		{
			DebugUtility._0024WDb("invalid mission, missionId={0} condIndex={1} addValue={2}", _0024Hje(), p1, p2);
		}
		else
		{
			int progress = _0024bdc().m_progress;
			progress += p2;
			m_owner._0024SIe(this, progress);
		}
	}

	protected void _0024Adc(int p1, int p2)
	{
		if (p1 != 0)
		{
			DebugUtility._0024WDb("invalid mission, missionId={0} condIndex={1} addValue={2}", _0024Hje(), p1, p2);
		}
		else
		{
			m_owner._0024SIe(this, p2);
		}
	}

	protected ProcessingMissionInfo _0024bdc()
	{
		return m_readOnlyInfo;
	}

	public void _0024lje()
	{
		if (!_0024ije() && (m_config.CompleteCondList.Count <= 0 || _0024cdc(0)))
		{
			m_owner._0024sIe(this);
		}
	}

	public bool _0024Bdc()
	{
		if (_0024ije())
		{
			return true;
		}
		if (m_config.CompleteCondList.Count > 0)
		{
			m_config.CompleteCondList.get_Item(0);
			if (!_0024Cdc(0))
			{
				return false;
			}
		}
		return true;
	}

	protected bool _0024cdc(int p1)
	{
		return _0024ddc(p1) >= _0024Ddc(p1);
	}

	protected bool _0024Cdc(int p1)
	{
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(p1);
		return missionCompleteCondInfo.CondType switch
		{
			MissionCompleteCondType.MissionCompleteCondType_TimeOut => UnnaturalTimeCalculator._0024cNb(_0024acc()) < missionCompleteCondInfo.P1, 
			MissionCompleteCondType.MissionCompleteCondType_TimeSection => UnnaturalTimeCalculator._0024cNb(_0024acc()) < missionCompleteCondInfo.P2, 
			_ => true, 
		};
	}

	protected int _0024ddc(int p1)
	{
		if (p1 < 0 || p1 >= m_config.CompleteCondList.Count)
		{
			DebugUtility._0024WDb("GetCompleteCondProgress, id={0} condindex={1}", _0024Hje(), p1);
			return 0;
		}
		if (_0024ije())
		{
			return _0024Ddc(p1);
		}
		MissionCompleteCondInfo p2 = m_config.CompleteCondList.get_Item(p1);
		return _0024zBc(p1, p2);
	}

	protected virtual void _0024mje()
	{
	}

	protected int _0024Ddc(int p1)
	{
		return m_config._0024zJb(p1);
	}

	protected bool _0024edc()
	{
		switch (m_config.MissionType)
		{
		case MissionType.MissionType_ShilipoGame:
			return m_gamePlayerEnvBase._0024DAe(OperationalActivityType.OperationalActivityType_ShilipoGame);
		case MissionType.MissionType_SpringFestivalPrayer:
			return m_gamePlayerEnvBase._0024DAe(OperationalActivityType.OperationalActivityType_SpringFestival);
		case MissionType.MissionType_SpringFestivalLionDance:
			return m_gamePlayerEnvBase._0024DAe(OperationalActivityType.OperationalActivityType_SpringFestivalLionDance);
		case MissionType.MissionType_SpringFestivalWordsAuspicious:
			return m_gamePlayerEnvBase._0024DAe(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious);
		case MissionType.MissionType_SpringFestivalMakeMoneyInfo:
			return m_gamePlayerEnvBase._0024DAe(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney);
		case MissionType.MissionType_BattlePassDaily:
		case MissionType.MissionType_BattlePassWeekly:
		case MissionType.MissionType_BattlePass:
		{
			if (!ConfigDataBattlePassInfo.MissionId2OperationalActivityIdDic.TryGetValue(m_config.ID, out var value2))
			{
				return false;
			}
			return m_gamePlayerEnvBase._0024eAe(value2);
		}
		case MissionType.MissionType_GuildConvene:
		{
			if (!ConfigDataGuildConveneInfo.MissionId2ActivityIdDic.TryGetValue(m_config.ID, out var value))
			{
				return false;
			}
			return m_gamePlayerEnvBase._0024eAe(value);
		}
		default:
			if (m_config.RelatedActivityId > 0)
			{
				return m_gamePlayerEnvBase._0024eAe(m_config.RelatedActivityId);
			}
			return true;
		}
	}

	protected bool _0024Edc()
	{
		if (m_config.MissionType == MissionType.MissionType_GlobalBossChallengeEx)
		{
			return m_gamePlayerEnvBase._0024DAe(OperationalActivityType.OperationalActivityType_BossChallengeEx);
		}
		return false;
	}

	private void _0024fdc(GameEventDefault p1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_FengShenDoInstructionTimes)
		{
			if (p1.m_p2 != 1)
			{
				_0024adc(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_FengShenDynamicInstructionTimes && p1.m_p2 == 1)
		{
			_0024adc(num, 1);
		}
	}

	private void _0024Fdc(GameEventDefault p1)
	{
		int num = 0;
		if (m_config.CompleteCondList.get_Item(num).CondType == MissionCompleteCondType.MissionCompleteCondType_FengShenPracticeNodeNum)
		{
			_0024adc(num, 1);
		}
	}

	private void _0024gdc(GameEventDefault p1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_FengShenCompleteMapEvent && missionCompleteCondInfo.P1 == p1.m_p1)
		{
			_0024adc(num, 1);
		}
	}

	private void _0024Gdc(GameEventDefault p1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_FengShenBattleFinish && missionCompleteCondInfo.P1 == p1.m_p1)
		{
			_0024adc(num, 1);
		}
	}

	private void _0024hdc(GameEventDefault p1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_RelicBattleComplete && m_gamePlayerEnvBase._0024Zde(missionCompleteCondInfo.P1, missionCompleteCondInfo.P2, missionCompleteCondInfo.P3) >= missionCompleteCondInfo.P4)
		{
			_0024adc(num, 1);
		}
	}

	private void _0024Hdc(GameEventDefault p1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CTriditionalStyleStatisticData)
		{
			if (m_gamePlayerEnvBase._0024aDe(p1.m_p1, missionCompleteCondInfo.P1, missionCompleteCondInfo.P2, missionCompleteCondInfo.P3))
			{
				_0024adc(num, 1);
			}
		}
		else
		{
			if (missionCompleteCondInfo.CondType != MissionCompleteCondType.MissionCompleteCondType_CTriditionalStyleLevelFinish || !m_gamePlayerEnvBase._0024bDe(p1.m_p1, missionCompleteCondInfo.P1))
			{
				return;
			}
			if (missionCompleteCondInfo.P2 > 0)
			{
				if (p1.m_p3 == missionCompleteCondInfo.P2)
				{
					_0024adc(num, 1);
				}
			}
			else
			{
				_0024adc(num, 1);
			}
		}
	}

	private void _0024idc(ObjectGameEvent p1)
	{
		PeakArenaBattleDataInfo peakArenaBattleDataInfo = p1._0024HHb<PeakArenaBattleDataInfo>(0);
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
				if (peakArenaBattleDataInfo._0024eKb(PeakArenaBattleCharStatisticType.KillNum) >= missionCompleteCondInfo.P1)
				{
					_0024adc(num, 1);
				}
			}
			else if (missionCompleteCondInfo.P2 == 2)
			{
				if (peakArenaBattleDataInfo._0024eKb(PeakArenaBattleCharStatisticType.AttackDamage) >= missionCompleteCondInfo.P1)
				{
					_0024adc(num, 1);
				}
			}
			else if (missionCompleteCondInfo.P2 == 3)
			{
				if (peakArenaBattleDataInfo._0024eKb(PeakArenaBattleCharStatisticType.DefendDamage) >= missionCompleteCondInfo.P1)
				{
					_0024adc(num, 1);
				}
			}
			else if (missionCompleteCondInfo.P2 == 4 && peakArenaBattleDataInfo._0024eKb(PeakArenaBattleCharStatisticType.Hp) >= missionCompleteCondInfo.P1)
			{
				_0024adc(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_PKAchieveKillNumOneRound)
		{
			if (peakArenaBattleDataInfo.OldGrade >= missionCompleteCondInfo.P2 && peakArenaBattleDataInfo._0024eKb(PeakArenaBattleCharStatisticType.KillOneRound) >= missionCompleteCondInfo.P1)
			{
				_0024adc(num, 1);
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
					_0024adc(num, 1);
				}
			}
			else if (missionCompleteCondInfo.P2 == 2 && peakArenaBattleDataInfo.TurnRound > 0 && peakArenaBattleDataInfo.TurnRound <= missionCompleteCondInfo.P1)
			{
				_0024adc(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_PKAchieveWinWhenLeftChars)
		{
			if (peakArenaBattleDataInfo.OldGrade >= missionCompleteCondInfo.P2 && peakArenaBattleDataInfo.IsWin && peakArenaBattleDataInfo.AliveChars >= missionCompleteCondInfo.P1)
			{
				_0024adc(num, 1);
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
				int p2 = peakArenaBattleDataInfo._0024DKb(PeakArenaBattleCharStatisticType.KillNum);
				_0024adc(num, p2);
			}
			else if (missionCompleteCondInfo.P2 == 2)
			{
				int num2 = peakArenaBattleDataInfo.CharDatas.Count - peakArenaBattleDataInfo.AliveChars;
				if (num2 > 0)
				{
					_0024adc(num, num2);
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
					_0024adc(num, 1);
				}
			}
			else if (missionCompleteCondInfo.P2 == 2 && !peakArenaBattleDataInfo.IsWin)
			{
				_0024adc(num, 1);
			}
		}
	}

	private void _0024Idc(GameEventDefault p1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_JiuRuProBattleFinish && p1.m_p2 >= missionCompleteCondInfo.P1)
		{
			_0024adc(num, 1);
		}
	}

	private void _0024jdc(GameEventDefault p1)
	{
		if (p1 == null)
		{
			return;
		}
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType != (MissionCompleteCondType)p1.m_p1 || missionCompleteCondInfo.P2 != p1.m_p2)
		{
			return;
		}
		switch (missionCompleteCondInfo.CondType)
		{
		case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuEquipTalismans:
		case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuChallengeLevelTotalDamge:
		case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuBigLevelBattleAchievements:
			_0024Adc(num, p1.m_p3);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuLevelPass:
			if (missionCompleteCondInfo.P1 == p1.m_p4)
			{
				_0024adc(num, 1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuBattleRate:
			break;
		}
	}

	private void _0024Jdc(ObjectGameEvent p1)
	{
		if (p1 == null || _0024ije() || m_config.CompleteCondList.Count != 1)
		{
			return;
		}
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
		if (p1._0024IHb() < 1 || missionCompleteCondInfo.P1 != p1._0024HHb<int>(0))
		{
			return;
		}
		int p2;
		switch (missionCompleteCondInfo.CondType)
		{
		default:
			return;
		case MissionCompleteCondType.MissionCompleteCondType_MajorBattleFieldOccupyGrid:
			if (p1.m_eventId != GameEventIdDefine.MajorBattleFieldTargetOccupied || p1._0024IHb() != 4 || missionCompleteCondInfo.P2 != p1._0024HHb<int>(1) || (missionCompleteCondInfo.P3 > 0 && p1._0024HHb<int>(3) < missionCompleteCondInfo.P3) || (missionCompleteCondInfo.P4 > 0 && p1._0024HHb<int>(2) > missionCompleteCondInfo.P4))
			{
				return;
			}
			p2 = 1;
			break;
		case MissionCompleteCondType.MissionCompleteCondType_MajorBattleFieldOccupiedGridCount:
			if (p1.m_eventId == GameEventIdDefine.MajorBattleFieldOccupiedGridCountChanged && p1._0024IHb() == 1)
			{
				_0024adc(0, 1);
			}
			return;
		case MissionCompleteCondType.MissionCompleteCondType_MajorBattleFieldDefeatEnemy:
			if (p1.m_eventId != GameEventIdDefine.MajorBattleFieldEnemyDefeated || p1._0024IHb() != 4 || missionCompleteCondInfo.P2 != p1._0024HHb<int>(1))
			{
				return;
			}
			p2 = 1;
			break;
		case MissionCompleteCondType.MissionCompleteCondType_MajorBattleFieldCompleteRun:
			if (p1.m_eventId != GameEventIdDefine.MajorBattleFieldRunWon || p1._0024IHb() != 3)
			{
				return;
			}
			p2 = 1;
			break;
		}
		_0024Adc(0, p2);
	}

	private void _0024kdc(GameEventDefault p1)
	{
		if (p1 == null)
		{
			return;
		}
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == (MissionCompleteCondType)p1.m_p1 && missionCompleteCondInfo.P2 == p1.m_p2)
		{
			MissionCompleteCondType condType = missionCompleteCondInfo.CondType;
			if ((uint)(condType - 387) <= 1u)
			{
				_0024Adc(num, _0024zBc(num, missionCompleteCondInfo));
			}
		}
	}

	private void _0024Kdc(ObjectGameEvent p1)
	{
		CelebrityStoryEntryInfo celebrityStoryEntryInfo = p1._0024HHb<CelebrityStoryEntryInfo>(0);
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
			int num3 = _0024ddc(num);
			if (num2 - num3 > 0)
			{
				_0024adc(num, num2 - num3);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryFinishEnding)
		{
			if (curGameInfo.LastEndId == missionCompleteCondInfo.P1)
			{
				_0024adc(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryLongLive)
		{
			if (curGameInfo.CurAge >= missionCompleteCondInfo.P1)
			{
				_0024adc(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryFinishEvent && curGameInfo._0024ogb(missionCompleteCondInfo.P1))
		{
			_0024adc(num, 1);
		}
	}

	private void _0024ldc(GameEventDefault p1)
	{
		int num = 0;
		if (m_config.CompleteCondList.get_Item(num).CondType == MissionCompleteCondType.MissionCompleteCondType_OldWorldClassisWeeklyCurrencyGet)
		{
			_0024adc(num, 1);
		}
	}

	private void _0024Ldc(GameEventDefault p1)
	{
		int num = 0;
		if (m_config.CompleteCondList.get_Item(num).CondType == MissionCompleteCondType.MissionCompleteCondType_FriendGiveReputation && p1.m_p2 > 0)
		{
			_0024adc(num, p1.m_p2);
		}
	}

	private void _0024mdc(GameEventDefault p1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_OldWorldClassisTreasureBoxGet)
		{
			if (p1.m_p1 == missionCompleteCondInfo.P1)
			{
				_0024adc(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteMountainChapterTimes)
		{
			if (p1.m_p1 == 121)
			{
				_0024adc(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_WayPointEventFortuitousTimes || missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompletedDangerFortuitousNum || missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SpecialWayPointEventFortuitousTimes)
		{
			if (p1.m_p1 == 102)
			{
				_0024adc(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_AccWayPointEventFortuitousTimes && p1.m_p1 == 102)
		{
			if (_0024bdc().m_progress <= 0)
			{
				int num2 = (int)m_gamePlayerEnvBase._0024OQD(StatisticalDataType.WayPointEvent, 3);
				_0024adc(num, num2 + 1);
			}
			else
			{
				_0024adc(num, 1);
			}
		}
	}

	private void _0024Mdc(GameEventDefault p1)
	{
		int num = 0;
		if (m_config.CompleteCondList.get_Item(num).CondType == MissionCompleteCondType.MissionCompleteCondType_DelegateGuidAssist)
		{
			_0024adc(num, 1);
		}
	}

	private void _0024ndc(GameEventDefault p1)
	{
		int num = 0;
		if (m_config.CompleteCondList.get_Item(num).CondType == MissionCompleteCondType.MissionCompleteCondType_SimulationGameGetInComes && p1.m_p2 > 0)
		{
			_0024adc(num, p1.m_p2);
		}
	}

	private void _0024Ndc(GameEventDefault p1)
	{
		int num = 0;
		if (m_config.CompleteCondList.get_Item(num).CondType == MissionCompleteCondType.MissionCompleteCondType_SimulationGameRecuitActors)
		{
			_0024adc(num, 1);
		}
	}

	protected void _0024odc()
	{
		if (m_config.CompleteCondList.Count != 0)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
			switch (missionCompleteCondInfo.CondType)
			{
			case MissionCompleteCondType.MissionCompleteCondType_ConsumeCrystal:
			case MissionCompleteCondType.MissionCompleteCondType_ConsumeGold:
			case MissionCompleteCondType.MissionCompleteCondType_ConsumeCurrency:
				_0024ZCc(GameEventIdDefine.CurrencyChange);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccConsumeCrystal:
			case MissionCompleteCondType.MissionCompleteCondType_AccConsumeGold:
				_0024ZCc(GameEventIdDefine.AccCurrencyConsume);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_PlayerLevel:
				_0024ZCc(GameEventIdDefine.PlayerLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteRiftSection:
			case MissionCompleteCondType.MissionCompleteCondType_RiftWinTimes:
			case MissionCompleteCondType.MissionCompleteCondType_RiftChapterStarNums:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteRiftChapter:
				_0024ZCc(GameEventIdDefine.RiftSectionPass);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccRiftWinTimes:
				_0024ZCc(GameEventIdDefine.AccRiftWin);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SelectCard:
				_0024ZCc(GameEventIdDefine.SelectCard);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccSelectCard:
				_0024ZCc(GameEventIdDefine.AccSelectCard);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccSelectCardRatiyCharacter:
				_0024ZCc(GameEventIdDefine.AccSelectCardCharacter);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterLearnSkill:
				_0024ZCc(GameEventIdDefine.CharacterLearnSkill);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterLevelNums:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterLevel:
				_0024ZCc(GameEventIdDefine.CharacterLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterStarNums:
			case MissionCompleteCondType.MissionCompleteCondType_SingleCharacterStar:
				_0024ZCc(GameEventIdDefine.CharacterStarUp);
				_0024ZCc(GameEventIdDefine.CharacterAdd);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterNums:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterRatiyNums:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterRatiyCareerNums:
				_0024ZCc(GameEventIdDefine.CharacterStarUp);
				_0024ZCc(GameEventIdDefine.CharacterAdd);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerMaxGradeNums:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerGrade:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerLevelTimes:
			case MissionCompleteCondType.MissionCompleteCondType_BattleAssistCount:
				_0024ZCc(GameEventIdDefine.CharacterInnerPowerGradeUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerGradeNums:
				_0024ZCc(GameEventIdDefine.AccCharacterInnerGradeUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccConsumeEnergy:
				_0024ZCc(GameEventIdDefine.AccEnergyConsume);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccCrystalBuyEngeryTimes:
				_0024ZCc(GameEventIdDefine.AccCrystalBuyEngeryTimes);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ConsumeEnergy:
			case MissionCompleteCondType.MissionCompleteCondType_CrystalBuyEngeryTimes:
				_0024ZCc(GameEventIdDefine.EnergyChange);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccPlayerLoginDays:
				_0024ZCc(GameEventIdDefine.AccPlayerLoginDay);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipSectionNums:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnhanceTimes:
				_0024ZCc(GameEventIdDefine.CharacterEquipEnhance);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccFriendInviteNums:
				_0024ZCc(GameEventIdDefine.AccFriendInvaite);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FriendNums:
				_0024ZCc(GameEventIdDefine.FriendChange);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FriendInviteNums:
				_0024ZCc(GameEventIdDefine.FriendInvite);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccArenaTimes:
				_0024ZCc(GameEventIdDefine.AccArenaBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccArenaWinTimes:
				_0024ZCc(GameEventIdDefine.AccArenaWin);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccArenaConsecutiveWin:
				_0024ZCc(GameEventIdDefine.AccArenaConsecutiveWin);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimes:
			case MissionCompleteCondType.MissionCompleteCondType_ArenaConsecutiveWin:
			case MissionCompleteCondType.MissionCompleteCondType_ArenaTimes:
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesWithoutCareer:
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesOnlyRarity:
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesWithoutRarity:
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesWithoutActorSign:
				_0024ZCc(GameEventIdDefine.ArenaBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ArenaPoints:
				_0024ZCc(GameEventIdDefine.ArenaBattlePointsChange);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingNums:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingLevelUpTimes:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingTotalLevelNums:
				_0024ZCc(GameEventIdDefine.CharacterStargazingLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccCharacterJoinBattle:
				_0024ZCc(GameEventIdDefine.AccCharacterBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterUseAddExpItem:
				_0024ZCc(GameEventIdDefine.CharacterUseAddExpItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccCharacterUseAddExpItem:
				_0024ZCc(GameEventIdDefine.AccCharacterUseAddExpItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteAllDailyMission:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteAllDailyMissionNum:
				_0024ZCc(GameEventIdDefine.MissionWaitForConfirm);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteMission:
				_0024ZCc(GameEventIdDefine.CompleteMission);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_DistrictPrestigeLevelNums:
			case MissionCompleteCondType.MissionCompleteCondType_DistrictPrestigeLevel:
				_0024ZCc(GameEventIdDefine.DistrictPrestigeLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_BattleAchievement:
			case MissionCompleteCondType.MissionCompleteCondType_AccBattleAchievementNums:
				_0024ZCc(GameEventIdDefine.CompleteBattleAchievement);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_HaveItem:
			case MissionCompleteCondType.MissionCompleteCondType_HaveSeal:
				_0024ZCc(GameEventIdDefine.AddItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteDelegateMission:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteDelegateMissionNums:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteQualityDelegateMissionNums:
				_0024ZCc(GameEventIdDefine.DelegateMissionCompleted);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnchantmentTimes:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnchantment:
				_0024ZCc(GameEventIdDefine.CharacterEquipEnchantment);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteSecretsSection:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteCreateLifeLvSections:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteSpiritLvSections:
			case MissionCompleteCondType.MissionCompleteCondType_SecretsVictoryTimes:
				_0024ZCc(GameEventIdDefine.SecretsVictory);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccArrestWarrantDefeatNums:
				_0024ZCc(GameEventIdDefine.AccArrestWarrantDefect);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_WayPointEventFortuitousTimes:
			case MissionCompleteCondType.MissionCompleteCondType_SpecialWayPointEventFortuitousTimes:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedDangerFortuitousNum:
				_0024ZCc(GameEventIdDefine.CompleteWayPointEvent);
				_0024ZCc(GameEventIdDefine.OldWorldClassisTreasureBoxGet);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteWayPointEvent:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteWayPointTimes:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteWayPoint:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteSpecificWorldWayPointTimes:
				_0024ZCc(GameEventIdDefine.CompleteWayPointEvent);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_MoziBattleScene:
			case MissionCompleteCondType.MissionCompleteCondType_MoziBattleGroup:
			case MissionCompleteCondType.MissionCompleteCondType_MoziBattleAchievement:
			case MissionCompleteCondType.MissionCompleteCondType_MoziRoundTurn:
				_0024ZCc(GameEventIdDefine.Mozi);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccWayPointEventFortuitousTimes:
				_0024ZCc(GameEventIdDefine.AccWayPointEventTimes);
				_0024ZCc(GameEventIdDefine.OldWorldClassisTreasureBoxGet);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccCompleteDelegateMissionNums:
			case MissionCompleteCondType.MissionCompleteCondType_AccCompleteQualityDelegateMissionNums:
			case MissionCompleteCondType.MissionCompleteCondType_AccCompleteDelegateMissionById:
				_0024ZCc(GameEventIdDefine.AccDelegateMissionNums);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ArenaChallengeMysteryNums:
				_0024ZCc(GameEventIdDefine.ArenaMysteryBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SoulStoneUpTimes:
				_0024ZCc(GameEventIdDefine.SoulAddExp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_HaveSoulStone:
				_0024ZCc(GameEventIdDefine.SoulAddExp);
				_0024ZCc(GameEventIdDefine.AddItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccSoulStoneUpTimes:
				_0024ZCc(GameEventIdDefine.AccSoulLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponLevelNums:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponEnhanceNum:
				_0024ZCc(GameEventIdDefine.CharacterWeaponLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGrade:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGradeNums:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGradeTimes:
				_0024ZCc(GameEventIdDefine.CharacterWeaponGradeUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerForceRefineLightNum:
				_0024ZCc(GameEventIdDefine.CharacterInnerForceRefineOne);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterDivineWeaponEnhance:
				_0024ZCc(GameEventIdDefine.DivineWeaponEnhanceUpgrade);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SelectRecipeNums:
				_0024ZCc(GameEventIdDefine.TripodSelect);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ComposeItemNums:
				_0024ZCc(GameEventIdDefine.ComposeSpecial);
				_0024ZCc(GameEventIdDefine.ComposeSeal);
				_0024ZCc(GameEventIdDefine.ComposeSoul);
				_0024ZCc(GameEventIdDefine.CharacterWeaponGradeUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccSelectRecipeNums:
				_0024ZCc(GameEventIdDefine.AccSelectRecipe);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccComposeItemNums:
				_0024ZCc(GameEventIdDefine.AccComposeItem);
				Debug.Assert(p1: false, $"AccComposeItemNums枚举不能使用, 任务ID: {m_config.ID}");
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccDecomposeItemHeavenDustCount:
				_0024ZCc(GameEventIdDefine.AccDecomposeItemCurrency);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterAchievementPointsNums:
			case MissionCompleteCondType.MissionCompleteCondType_GetFootprint:
				_0024ZCc(GameEventIdDefine.CharacterAchievementGetReward);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_BattleWinWithinTurn:
				_0024ZCc(GameEventIdDefine.BattleWinWithinTurn);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_JoinGuild:
				_0024ZCc(GameEventIdDefine.JoinGuild);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_GuildSharedAssistNums:
				_0024ZCc(GameEventIdDefine.AssistSharedDelegateMission);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccGuildSharedAssistNums:
				_0024ZCc(GameEventIdDefine.AccAssistSharedDelegateMission);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_JoinGuildExpeditionNums:
				_0024ZCc(GameEventIdDefine.JoinGuildExpedition);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccJoinGuildExpeditionNums:
				_0024ZCc(GameEventIdDefine.AccJoinGuildExpedition);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteMountainChapterTimes:
				_0024ZCc(GameEventIdDefine.CompleteMountainChapter);
				_0024ZCc(GameEventIdDefine.OldWorldClassisTreasureBoxGet);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteMountainSeason:
				_0024ZCc(GameEventIdDefine.CompleteMountainChapter);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueMission:
				_0024ZCc(GameEventIdDefine.CompletedCliqueMission);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ComposeSeal:
				_0024ZCc(GameEventIdDefine.ComposeSeal);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedHalloweenNums:
				_0024ZCc(GameEventIdDefine.HalloweenBattleFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedHalloweenGroupNums:
				_0024ZCc(GameEventIdDefine.HalloweenBattleNewGroupComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterStarRirityNums:
				_0024ZCc(GameEventIdDefine.CharacterAdd);
				_0024ZCc(GameEventIdDefine.CharacterStarUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteMissionSet:
				_0024ZCc(GameEventIdDefine.MissionWaitForConfirm);
				_0024ZCc(GameEventIdDefine.CompleteMission);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteOldRegionTimes:
				_0024ZCc(GameEventIdDefine.OldRegionBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccCompleteOldRegionTimes:
				_0024ZCc(GameEventIdDefine.AccOldRegionBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithBattleTurn:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithAliveCount:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithSupportAffixCount:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithSpecialAffix:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithoutSpecialAffix:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaTwoWaySpecialAffix:
				_0024ZCc(GameEventIdDefine.BuddhaChallengeComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TributeShrineNum:
				_0024ZCc(GameEventIdDefine.ShrineFinishTribute);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_BuyItemFromFixedStore:
			case MissionCompleteCondType.MissionCompleteCondType_BuyItemFromFixedStoreNums:
				_0024ZCc(GameEventIdDefine.BuyItemFromFixedStore);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_Recharge:
				_0024ZCc(GameEventIdDefine.PlayerRecharge);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_InMonthCardValid:
				_0024ZCc(GameEventIdDefine.BuyItemFromGiftStore);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ShareNum:
				_0024ZCc(GameEventIdDefine.Share);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_PlayerLoginDays:
				_0024ZCc(GameEventIdDefine.PlayerLoginDay);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_BattleWithTeamNum:
				_0024ZCc(GameEventIdDefine.BattleWithTeam);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ShilipoGameLevel:
				_0024ZCc(GameEventIdDefine.ShilipoGameLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletePeakArenaBattle:
				_0024ZCc(GameEventIdDefine.PeakArenaCompleteBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_KillShilipoGameMonster:
			case MissionCompleteCondType.MissionCompleteCondType_KillShilipoGameBuffMonster:
			case MissionCompleteCondType.MissionCompleteCondType_ShilipoGameCompletedNum:
				_0024ZCc(GameEventIdDefine.ShilipoGameComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ShilipoGameHighestKillNum:
				_0024ZCc(GameEventIdDefine.ShilipoGameHighestKillCountChange);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteClimbTowerEvent:
				_0024ZCc(GameEventIdDefine.ClimbTowerEventCompleted);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FinishClimbTower:
				_0024ZCc(GameEventIdDefine.ClimbTowerFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteJiuruTowerNum:
				_0024ZCc(GameEventIdDefine.JiuruTowerVictory);
				_0024ZCc(GameEventIdDefine.JiuruTowerSweepFinished);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CondenseStarCrystal:
				_0024ZCc(GameEventIdDefine.StarCrystalCondense);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteJiuruTowerLevel:
				_0024ZCc(GameEventIdDefine.JiuruTowerVictory);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_MakeMoneyGameHighestScore:
			case MissionCompleteCondType.MissionCompleteCondType_MakeMoneyGameLevel:
			case MissionCompleteCondType.MissionCompleteCondType_MakeMoneyGameCompletedCount:
			case MissionCompleteCondType.MissionCompleteCondType_KillMakeMoneyGameMonsterSignalGame:
			case MissionCompleteCondType.MissionCompleteCondType_KillMakeMoneyGameMonsterAllGame:
			case MissionCompleteCondType.MissionCompleteCondType_NotKillMakeMoneyGameMonster:
				_0024ZCc(GameEventIdDefine.MakeMoneyCompleted);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceSong:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceCount:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceAllSongAllMode:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceSongMoreThanBatterCount:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceSongMoreThanBlowCount:
				_0024ZCc(GameEventIdDefine.LionDanceCompleted);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_HasSkin:
				_0024ZCc(GameEventIdDefine.CharAddSkin);
				_0024ZCc(GameEventIdDefine.AddItem);
				_0024ZCc(GameEventIdDefine.CharacterAdd);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedHomeMusicGameSong:
				_0024ZCc(GameEventIdDefine.HomeMusicGameSongComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccHomeCookingFoodCompletedCount:
			case MissionCompleteCondType.MissionCompleteCondType_AccHomeCookingAllEnergyCount:
			case MissionCompleteCondType.MissionCompleteCondType_AccHomeCookingUnlockAutoFoodCount:
			case MissionCompleteCondType.MissionCompleteCondType_AccHomeCookingUnlockSpecialFoodCount:
				_0024ZCc(GameEventIdDefine.AccHomeCookingComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_HomeCookingUnlockSpecialFood:
				_0024ZCc(GameEventIdDefine.HomeCookingComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FinishBossChallengeExNum:
				_0024ZCc(GameEventIdDefine.BossChallengeExClearLevel);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterHomeAchievementCompletedCount:
				_0024ZCc(GameEventIdDefine.HomeDailyMissionCompleted);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_HomeCharacterLevelNums:
				_0024ZCc(GameEventIdDefine.HomeCharacterAddExp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueChallengeSweepNum:
				_0024ZCc(GameEventIdDefine.CliqueChallengeSweepFinished);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteUnrealSeaSection:
				_0024ZCc(GameEventIdDefine.UnrealSeaSectionComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_GuildWarJoinCount:
				_0024ZCc(GameEventIdDefine.GuildBattleUseTeam);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterDivineWeaponLevelNums:
				_0024ZCc(GameEventIdDefine.DivineWeaponSkillLevelChange);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterDivineWeaponUnitTypeIndexNums:
				_0024ZCc(GameEventIdDefine.DivineWeaponEnhance);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SoulRemakeCount:
				_0024ZCc(GameEventIdDefine.SoulRemake);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SoulRedefineCount:
				_0024ZCc(GameEventIdDefine.SoulRedefine);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingLevelWithBigStarNums:
				_0024ZCc(GameEventIdDefine.CharacterStargazingLevelUp);
				_0024ZCc(GameEventIdDefine.CharacterBigStarStargazingLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterTotalBigStarNums:
				_0024ZCc(GameEventIdDefine.CharacterBigStarStargazingLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_StarAndRarityCharacterNum:
				_0024ZCc(GameEventIdDefine.CharacterUpdate);
				_0024ZCc(GameEventIdDefine.CharacterStarUp);
				_0024ZCc(GameEventIdDefine.CharacterAdd);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_OwnEnhancedShenBingNum:
				_0024ZCc(GameEventIdDefine.DivineWeaponSkillLevelChange);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TypeAndRarityEnchantmentScrollNum:
				_0024ZCc(GameEventIdDefine.AddItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedMainChapterNumb:
				_0024ZCc(GameEventIdDefine.CompleteWayPointEvent);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TypeAndCompletdRiftChapterNumb:
				_0024ZCc(GameEventIdDefine.RiftSectionPass);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedRiftTypeStarNumb:
				_0024ZCc(GameEventIdDefine.RiftSectionPass);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedRiftBattleAchieveNumb:
				_0024ZCc(GameEventIdDefine.RiftSectionPass);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedSwordCompetitionChapterNumb:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteSwordCompetitionPointTimes:
				_0024ZCc(GameEventIdDefine.SwordCompetitionPointCompleted);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TypeAndCompletedCliqueChallengeLevelNumb:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueChallengeTimes:
				_0024ZCc(GameEventIdDefine.CliqueChallengeVictory);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_HistoryPeakArenaGrade:
				_0024ZCc(GameEventIdDefine.PeakArenaCompleteBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterOwnSkinNumb:
				_0024ZCc(GameEventIdDefine.CharAddSkin);
				_0024ZCc(GameEventIdDefine.AddItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_OwnHeadIconNumb:
				_0024ZCc(GameEventIdDefine.AddHeadFrame);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_OwnPetNumb:
				_0024ZCc(GameEventIdDefine.AddPet);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TypeAndCompletedAndWaitConfirmMissionNumb:
				_0024ZCc(GameEventIdDefine.MissionWaitForConfirm);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_JoinActivityNumb:
				_0024ZCc(GameEventIdDefine.OperationalActivityAdded);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ActivityActiveValue:
				_0024ZCc(GameEventIdDefine.AddActivityActiveValue);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_PinBallMachineNum:
				_0024ZCc(GameEventIdDefine.DrawPinBallMachine);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterDelegateMissionNum:
				_0024ZCc(GameEventIdDefine.AcceptCharacterDelegateMission);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateLevel:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateLevelTimesWithFabao:
			case MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyThroughLayer:
				_0024ZCc(GameEventIdDefine.TearlessGateCompleteLevel);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateEvent:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateEventTimes:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateEventTimesSpecificType:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateBattleEventTimes:
			case MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyCompleteEvent:
				_0024ZCc(GameEventIdDefine.TearlessGateCompleteEvent);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateLevelTimes:
				_0024ZCc(GameEventIdDefine.TearlessGateCompleteGame);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_UseTearlessGateItemTimesSpecificType:
			case MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyUseItemCount:
				_0024ZCc(GameEventIdDefine.TearlessGateUseItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyUseFaBaoCount:
				_0024ZCc(GameEventIdDefine.TearlessGateUseFaBao);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CostTearlessGateItemTimes:
				_0024ZCc(GameEventIdDefine.TearlessGateCostItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteFishLevel:
			case MissionCompleteCondType.MissionCompleteCondType_FishTotalScore:
			case MissionCompleteCondType.MissionCompleteCondType_JoinFishLevel:
			case MissionCompleteCondType.MissionCompleteCondType_AccCatchFishCount:
			case MissionCompleteCondType.MissionCompleteCondType_AccCatchFishCountWithType:
			case MissionCompleteCondType.MissionCompleteCondType_FishLevelCompleteScore:
				_0024ZCc(GameEventIdDefine.FishGameFinished);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccRefineDemonCompleteBonusOrder:
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonSingleGameCompleteOrder:
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonSingleGameCompleteBonusOrder:
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonCompleteCertainOrder:
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonFinishTimes:
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonSingleGameReachScore:
			case MissionCompleteCondType.MissionCompleteCondType_AccRefineDemonCompleteOrder:
				_0024ZCc(GameEventIdDefine.YunShanRefineDemonMiniGameFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonUnlockAllMaterial:
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonUnlockMaterial:
				_0024ZCc(GameEventIdDefine.YunShanEventFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FriendAidUseComplete:
				_0024ZCc(GameEventIdDefine.FriendAidUseComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteHomeTravelTimes:
				_0024ZCc(GameEventIdDefine.HomeTravelEnd);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteAbyssChallengeBattleTimes:
				_0024ZCc(GameEventIdDefine.AbysslChallengeBattleFinish);
				_0024ZCc(GameEventIdDefine.AbysslChallengeSweepFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AbysslChallengeNewSweepFinish:
				_0024ZCc(GameEventIdDefine.AbysslChallengeNewSweepFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouEnhance:
				_0024ZCc(GameEventIdDefine.SBSectHuanShouEnhance);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectChallengeCount:
				_0024ZCc(GameEventIdDefine.SBSectChallenge);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectDefendCount:
				_0024ZCc(GameEventIdDefine.SBSectDefendSuccess);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectOrganUpgradeCount:
				_0024ZCc(GameEventIdDefine.SBSectOrganUpgrade);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectOrganSurgeryStudy:
				_0024ZCc(GameEventIdDefine.SBSectOrganSurgeryStudy);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectHasOrganCount:
				_0024ZCc(GameEventIdDefine.SBSectOrganUpgrade);
				_0024ZCc(GameEventIdDefine.SBSectGetOrgan);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouCrystalLevel:
				_0024ZCc(GameEventIdDefine.SBSectHuanShouEnhance);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectHasHuanShouCrystalCount:
				_0024ZCc(GameEventIdDefine.SBSectHuanShouEnhance);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectChallengeSuccessCount:
				_0024ZCc(GameEventIdDefine.SBSectChallengeSuccess);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectEmbattleTotalUseOrganCount:
				_0024ZCc(GameEventIdDefine.SBSectDefendEmbattle);
				_0024ZCc(GameEventIdDefine.SBSectOrganUpgrade);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectEmbattleCount:
			case MissionCompleteCondType.MissionCompleteCondType_SBSectEmbattleSingleUseOrganCount:
				_0024ZCc(GameEventIdDefine.SBSectDefendEmbattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectSetShiFuCount:
				_0024ZCc(GameEventIdDefine.SBSectSetShiFu);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectSetTuDiCount:
				_0024ZCc(GameEventIdDefine.SBSectSetTuDi);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectForceHighestScore:
				_0024ZCc(GameEventIdDefine.SBSectForceHighestScoreUpdate);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectKillOrganAccumCount:
				_0024ZCc(GameEventIdDefine.SBSectKillOrganAccum);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectKillCharAccumCount:
				_0024ZCc(GameEventIdDefine.SBSectKillCharAccum);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectKillSpecialOrganCount:
				_0024ZCc(GameEventIdDefine.SBSectKillSpecialOrgan);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectBattleSuccessCount:
				_0024ZCc(GameEventIdDefine.SBSectBattleSuccess);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectKillBuildingCount:
				_0024ZCc(GameEventIdDefine.SBSectKillBuilding);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectKillTrapCount:
				_0024ZCc(GameEventIdDefine.SBSectKillTrap);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectWinWithEnemyAlive:
				_0024ZCc(GameEventIdDefine.SBSectWinWithEnemyAlive);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectKillAllAndMainCity3Star:
				_0024ZCc(GameEventIdDefine.SBSectKillAllAndMainCity3Star);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectKillAllAndWinLittleCity:
				_0024ZCc(GameEventIdDefine.SBSectKillAllAndWinLittleCity);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectOnlyWinMainCityAnd3Star:
				_0024ZCc(GameEventIdDefine.SBSectOnlyWinMainCityAnd3Star);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectOnlyWinLittleCityAnd3Star:
				_0024ZCc(GameEventIdDefine.SBSectOnlyWinLittleCityAnd3Star);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectWinWithoutHuanShou:
				_0024ZCc(GameEventIdDefine.SBSectWinWithoutHuanShou);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectWinAndAllCharacterAlive:
				_0024ZCc(GameEventIdDefine.SBSectWinAndAllCharacterAlive);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouCrystalEvolveTimes:
				_0024ZCc(GameEventIdDefine.SBSectHuanShouCrystalEvolve);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouCrystalReforgeTimes:
				_0024ZCc(GameEventIdDefine.SBSectHuanShouCrystalReforge);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SouShenFinishExploreEvent:
			case MissionCompleteCondType.MissionCompleteCondType_SouShenFinishEventCount:
			case MissionCompleteCondType.MissionCompleteCondType_SouShenFinishExploreEvent2:
				_0024ZCc(GameEventIdDefine.SouShenExploreEventComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SoushenFinishBattleCount:
			case MissionCompleteCondType.MissionCompleteCondType_SouShenGuildBattle:
			case MissionCompleteCondType.MissionCompleteCondType_SouShenBossBattle:
				_0024ZCc(GameEventIdDefine.SouShenBattleFinish);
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
				_0024ZCc(GameEventIdDefine.BattleStatistics);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SoushenOwnRefinerCount:
				_0024ZCc(GameEventIdDefine.CharacterAdd);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SoushenOwnCardGroupCount:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenAnyCardGroupWithCardCount:
				_0024ZCc(GameEventIdDefine.SouShenCardGroupSave);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SoushenGainCardCount:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenGainCardCount2:
				_0024ZCc(GameEventIdDefine.SouShenGetOriginalCard);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SouShenFengYaoUnlockCount:
				_0024ZCc(GameEventIdDefine.SouShenExploreEventComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SouShenRefinerCampUnlockCount:
				_0024ZCc(GameEventIdDefine.SouShenGuildHallMonsterRefinerUnlock);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SouShenGainItemCount:
				_0024ZCc(GameEventIdDefine.AddItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteAppointTimes:
				_0024ZCc(GameEventIdDefine.AppointCompleted);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_GainDailyMissionScore:
				_0024ZCc(GameEventIdDefine.DailyMissionScoreChange);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteMissionNumWhenWaitConfirm:
				_0024ZCc(GameEventIdDefine.MissionWaitForConfirm);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteXiyouEvent:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteXiyouEvent2:
				_0024ZCc(GameEventIdDefine.XiyouCompleteEvent);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGame:
			case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGameWithRelic:
			case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGameLimitWayPointType:
			case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGameLimitCardCount:
			case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGameLimitRelicCount:
			case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGame2:
				_0024ZCc(GameEventIdDefine.XiyouFinishGame);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_StudyXiyouFaculty:
				_0024ZCc(GameEventIdDefine.XiyouStudyFaculty);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_OpenXiyouCardPack:
			case MissionCompleteCondType.MissionCompleteCondType_OpenXiyouCardPack2:
				_0024ZCc(GameEventIdDefine.XiyouOpenCardPackage);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_UseXiyouGold:
				_0024ZCc(GameEventIdDefine.XiyouUseGold);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouBattleLimitTurnCount:
				_0024ZCc(GameEventIdDefine.XiyouFinishBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SouShenPVPBattle:
				_0024ZCc(GameEventIdDefine.SouShenPVPFastCompleteBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_XiyouBossBattle:
				_0024ZCc(GameEventIdDefine.XiyouBossBattleFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FaBaoChallengeStarNums:
				_0024ZCc(GameEventIdDefine.FaBaoChallengeBattleFinished);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FengShenDoInstructionTimes:
			case MissionCompleteCondType.MissionCompleteCondType_FengShenDynamicInstructionTimes:
				_0024ZCc(GameEventIdDefine.FengShenTrainingInstructionExec);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FengShenPracticeNodeNum:
				_0024ZCc(GameEventIdDefine.FengShenPractice);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FengShenCompleteMapEvent:
				_0024ZCc(GameEventIdDefine.FengShenMapEventComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FengShenBattleFinish:
				_0024ZCc(GameEventIdDefine.FengShenBattleFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FengShenTrainingPropReachAt:
				_0024ZCc(GameEventIdDefine.FengShenTrainingInstructionExec);
				_0024ZCc(GameEventIdDefine.FengShenMapEventComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FengShenTrainingInstructionAt:
				_0024ZCc(GameEventIdDefine.FengShenTrainingInstructionUpgrade);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_HotSpringStartGame:
				_0024ZCc(GameEventIdDefine.HotSpringStartGame);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_HotSpringFinishGame:
			case MissionCompleteCondType.MissionCompleteCondType_HotSpringFinishSpecifiedLevelAndScore:
			case MissionCompleteCondType.MissionCompleteCondType_HotSpringFinishSpecifiedLevelAndWishCount:
			case MissionCompleteCondType.MissionCompleteCondType_HotSpringTotalCollectFeeling:
			case MissionCompleteCondType.MissionCompleteCondType_HotSpringGetFeelingRoleNums:
			case MissionCompleteCondType.MissionCompleteCondType_HotSpringGetFeelingSpecifiedRole:
			case MissionCompleteCondType.MissionCompleteCondType_HotSpringTotalFinishWishCount:
				_0024ZCc(GameEventIdDefine.HotSpringFinishGame);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ConsumeItem:
				_0024ZCc(GameEventIdDefine.ItemRemove);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SuhunTimes:
				_0024ZCc(GameEventIdDefine.Suhun);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_PeakArenaPlusWinTimes:
			case MissionCompleteCondType.MissionCompleteCondType_PeakArenaPlusCompleteTimes:
				_0024ZCc(GameEventIdDefine.PeakArenaPlusCompleteBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_PeakArenaOldWorldWinTimes:
			case MissionCompleteCondType.MissionCompleteCondType_PeakArenaOldWorldCompleteTimes:
				_0024ZCc(GameEventIdDefine.PeakArenaOldWorldCompleteBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_RelicBattleComplete:
				_0024ZCc(GameEventIdDefine.RelicBattleFinished);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CTriditionalStyleStatisticData:
			case MissionCompleteCondType.MissionCompleteCondType_CTriditionalStyleLevelFinish:
			case MissionCompleteCondType.MissionCompleteCondType_CTriditionalStyleStatisticData2:
				_0024ZCc(GameEventIdDefine.CTriditionalStyleFinished);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_PKAchieveEffectSingle:
			case MissionCompleteCondType.MissionCompleteCondType_PKAchieveKillOrDieTotal:
			case MissionCompleteCondType.MissionCompleteCondType_PKAchieveWinTotal:
			case MissionCompleteCondType.MissionCompleteCondType_PKAchieveKillNumOneRound:
			case MissionCompleteCondType.MissionCompleteCondType_PKAchieveRoundSingle:
			case MissionCompleteCondType.MissionCompleteCondType_PKAchieveWinWhenLeftChars:
			case MissionCompleteCondType.MissionCompleteCondType_PKAchieveWinStreak:
				_0024ZCc(GameEventIdDefine.PeakArenaDataShow);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_JiuRuProBattleFinish:
				_0024ZCc(GameEventIdDefine.JiuRuProBattleFinished);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuEquipTalismans:
			case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuLevelPass:
			case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuChallengeLevelTotalDamge:
			case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuBigLevelBattleAchievements:
				_0024ZCc(GameEventIdDefine.SixXuanXuProgress);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_MajorBattleFieldOccupyGrid:
				_0024ZCc(GameEventIdDefine.MajorBattleFieldTargetOccupied);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_MajorBattleFieldOccupiedGridCount:
				_0024ZCc(GameEventIdDefine.MajorBattleFieldOccupiedGridCountChanged);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_MajorBattleFieldDefeatEnemy:
				_0024ZCc(GameEventIdDefine.MajorBattleFieldEnemyDefeated);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_MajorBattleFieldCompleteRun:
				_0024ZCc(GameEventIdDefine.MajorBattleFieldRunWon);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiGetHandbook:
			case MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiMasterWin:
				_0024ZCc(GameEventIdDefine.TaiWuXiShuaiProgress);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryEndingTimes:
			case MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryFinishEnding:
			case MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryLongLive:
			case MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryFinishEvent:
				_0024ZCc(GameEventIdDefine.CelebrityGameFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_OldWorldClassisWeeklyCurrencyGet:
				_0024ZCc(GameEventIdDefine.OldWorldClassisWeeklyCurrencyGet);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FriendGiveReputation:
				_0024ZCc(GameEventIdDefine.FriendGiveReputation);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_OldWorldClassisTreasureBoxGet:
				_0024ZCc(GameEventIdDefine.OldWorldClassisTreasureBoxGet);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_DelegateGuidAssist:
				_0024ZCc(GameEventIdDefine.AssistCooperateDelegateMission);
				_0024ZCc(GameEventIdDefine.AssistSharedDelegateMission);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SimulationGameDays:
			case MissionCompleteCondType.MissionCompleteCondType_SimulationGameGetInComes:
			case MissionCompleteCondType.MissionCompleteCondType_SimulationGameFamePoints:
			case MissionCompleteCondType.MissionCompleteCondType_SimulationGameShowTunes:
				_0024ZCc(GameEventIdDefine.SimulationOperate);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SimulationGameRecuitActors:
				_0024ZCc(GameEventIdDefine.SimulationRecuitActor);
				break;
			default:
				DebugUtility._0024wDb("InitGameEvent Not Set, Type={0}", missionCompleteCondInfo.CondType);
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
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		List<GameEventIdDefine> list = new List<GameEventIdDefine>();
		if (_0024vNb != GameEventIdDefine.None)
		{
			list.Add(_0024vNb);
		}
		if (_0024VNb != null && _0024VNb.Count > 0)
		{
			list.AddRange(_0024VNb);
		}
		return list;
	}

	public void OnEvent(GameEvent p1)
	{
		if (!_0024ije() && _0024Mje(p1) && _0024edc())
		{
			if (m_config.IsGlobalMission() && !_0024Edc())
			{
				DebugUtility._0024wDb("update global mission progress is invalid, userid={0} missionId={1}", m_gamePlayerEnvBase._0024qkD(), _0024Hje());
			}
			else
			{
				_0024ZBc(p1);
				_0024lje();
			}
		}
	}

	protected virtual bool _0024Mje(GameEvent p1)
	{
		if (_0024vNb == p1.m_eventId)
		{
			return true;
		}
		if (_0024VNb != null && _0024VNb.Contains(p1.m_eventId))
		{
			return true;
		}
		return false;
	}

	public ConfigDataMissionInfo _0024Gje()
	{
		return m_config;
	}

	public int _0024hje()
	{
		return m_owner._0024UYD(_0024Hje());
	}

	public int _0024Hje()
	{
		return m_readOnlyInfo.m_id;
	}

	public bool _0024ije()
	{
		return m_readOnlyInfo.m_completedWaitConfirm;
	}

	public int _0024Ije()
	{
		return _0024ddc(0);
	}

	public int _0024jje()
	{
		return _0024Ddc(0);
	}

	public bool _0024Jje()
	{
		return _0024Ije() >= _0024jje();
	}

	public virtual bool _0024kje()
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

	public void _0024Kje()
	{
		_0024lje();
		if (_0024YBc())
		{
			m_owner._0024tIe(this);
		}
		_0024mje();
	}

	public bool _0024Lje(DateTime p1)
	{
		if (m_readOnlyInfo.m_rewardLockTime != DateTime.MinValue)
		{
			return m_readOnlyInfo.m_rewardLockTime > p1;
		}
		return false;
	}
}
