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

	private GameEventIdDefine _0024Xnb;

	private List<GameEventIdDefine> _0024ynb;

	protected IGamePlayerEnvBase m_gamePlayerEnvBase;

	protected IGamePlayerCompMissionBase m_owner;

	public LBGamePlayerProcessingMissionBase(ProcessingMissionInfo _1, IGamePlayerCompMissionBase _1, IGamePlayerEnvBase _1)
	{
		m_owner = _1;
		m_gamePlayerEnvBase = _1;
		m_config = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1.m_id);
		m_readOnlyInfo = _1;
		_0024aCc();
	}

	protected bool _0024Kbc()
	{
		if (!_0024Ncc())
		{
			return true;
		}
		if (_0024SBc())
		{
			return true;
		}
		if (m_gamePlayerEnvBase._0024NTd() >= m_config.EndTime)
		{
			return true;
		}
		return false;
	}

	protected int _0024lbc(int _1, MissionCompleteCondInfo _1)
	{
		switch (_1.CondType)
		{
		case MissionCompleteCondType.MissionCompleteCondType_TimeOut:
			if (UnnaturalTimeCalculator._0024wMb(m_gamePlayerEnvBase._0024NTd()) >= _1.P1)
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_TimeSection:
		{
			int num11 = UnnaturalTimeCalculator._0024wMb(m_gamePlayerEnvBase._0024NTd());
			if (num11 < _1.P1 || num11 >= _1.P2)
			{
				return 0;
			}
			return 1;
		}
		case MissionCompleteCondType.MissionCompleteCondType_PlayerLevel:
			return m_gamePlayerEnvBase._0024uiD();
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
			return m_gamePlayerEnvBase._0024TxD((Rarity)_1.P2, _1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_ArenaPoints:
			return m_gamePlayerEnvBase._0024rGD();
		case MissionCompleteCondType.MissionCompleteCondType_CompleteRiftChapter:
			if (!m_gamePlayerEnvBase._0024qWD(_1.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteWayPointEvent:
			if (!m_gamePlayerEnvBase._0024dWD(_1.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_BattleAchievement:
			if (!m_gamePlayerEnvBase._0024wJd(_1.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteRiftSection:
			if (!m_gamePlayerEnvBase._0024RWD(_1.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteSecretsSection:
			if (!m_gamePlayerEnvBase._0024YXD((SecretsCopyType)_1.P1, _1.P2))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_JoinGuild:
			if (!m_gamePlayerEnvBase._0024qyD())
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteAllDailyMission:
			return _0024sBc();
		case MissionCompleteCondType.MissionCompleteCondType_AccRiftWinTimes:
			if (_1.P1 == 0)
			{
				return (int)m_gamePlayerEnvBase._0024MPD(StatisticalDataType.RiftWin, -1);
			}
			if (_1.P1 == 1)
			{
				return (int)m_gamePlayerEnvBase._0024MPD(StatisticalDataType.RiftWin, 0);
			}
			if (_1.P1 == 2)
			{
				return (int)m_gamePlayerEnvBase._0024MPD(StatisticalDataType.RiftWin, 1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_AccSelectCard:
			if (_1.P1 == 0)
			{
				return (int)m_gamePlayerEnvBase._0024MPD(StatisticalDataType.SelectCard, -1);
			}
			if (_1.P1 == 1)
			{
				return (int)m_gamePlayerEnvBase._0024MPD(StatisticalDataType.SelectCard, 1);
			}
			if (_1.P1 == 2)
			{
				return (int)m_gamePlayerEnvBase._0024MPD(StatisticalDataType.SelectCard, 2);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_AccSelectCardRatiyCharacter:
			return (int)m_gamePlayerEnvBase._0024MPD(StatisticalDataType.SelectCardCharacter, _1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_AccPlayerLoginDays:
			return (int)m_gamePlayerEnvBase._0024mPD(StatisticalDataType.PlayerLoginDay);
		case MissionCompleteCondType.MissionCompleteCondType_AccConsumeCrystal:
			return (int)m_gamePlayerEnvBase._0024MPD(StatisticalDataType.CurrencyConsume, 2);
		case MissionCompleteCondType.MissionCompleteCondType_AccConsumeGold:
			return (int)m_gamePlayerEnvBase._0024MPD(StatisticalDataType.CurrencyConsume, 1);
		case MissionCompleteCondType.MissionCompleteCondType_AccConsumeEnergy:
			return (int)m_gamePlayerEnvBase._0024mPD(StatisticalDataType.EnergyConsume);
		case MissionCompleteCondType.MissionCompleteCondType_AccCrystalBuyEngeryTimes:
			return (int)m_gamePlayerEnvBase._0024mPD(StatisticalDataType.EnergyBuy);
		case MissionCompleteCondType.MissionCompleteCondType_AccFriendInviteNums:
			return (int)m_gamePlayerEnvBase._0024mPD(StatisticalDataType.FriendInvite);
		case MissionCompleteCondType.MissionCompleteCondType_FriendNums:
			return m_gamePlayerEnvBase._0024aFD();
		case MissionCompleteCondType.MissionCompleteCondType_AccArenaWinTimes:
			return (int)m_gamePlayerEnvBase._0024mPD(StatisticalDataType.ArenaWin);
		case MissionCompleteCondType.MissionCompleteCondType_AccArenaConsecutiveWin:
			return (int)m_gamePlayerEnvBase._0024mPD(StatisticalDataType.ArenaConsecutiveVictory);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterLearnSkill:
			return 0;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterLevelNums:
			return m_gamePlayerEnvBase._0024WwD((IStaticActor staticActor) => staticActor._0024bFC() >= _1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStarNums:
			return m_gamePlayerEnvBase._0024WwD((IStaticActor staticActor) => staticActor._0024BFC() >= _1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterNums:
			return m_gamePlayerEnvBase._0024WwD();
		case MissionCompleteCondType.MissionCompleteCondType_CharacterRatiyNums:
			return m_gamePlayerEnvBase._0024WwD((IStaticActor staticActor) => staticActor._0024EFC() == (Rarity)_1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterRatiyCareerNums:
			return m_gamePlayerEnvBase._0024WwD((IStaticActor staticActor) => staticActor._0024eFC() == (CareerType)_1.P1 && staticActor._0024EFC() == (Rarity)_1.P2);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerMaxGradeNums:
			return m_gamePlayerEnvBase._0024WwD((IStaticActor staticActor) => staticActor._0024zLd());
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerGrade:
			return 0;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipSectionNums:
			return m_gamePlayerEnvBase._0024XwD(_1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingNums:
			return m_gamePlayerEnvBase._0024xwD(_1.P1, _1.P2);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingTotalLevelNums:
			return m_gamePlayerEnvBase._0024WwD((IStaticActor staticActor) => staticActor._0024VKd() >= _1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_AccCharacterJoinBattle:
			return (int)m_gamePlayerEnvBase._0024pPD(_1.P1, CharStatisticalDataType.JoinBattle);
		case MissionCompleteCondType.MissionCompleteCondType_DistrictPrestigeLevelNums:
			return m_gamePlayerEnvBase._0024QxD((PrestigeLevel)_1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_DistrictPrestigeLevel:
			if ((int)m_gamePlayerEnvBase._0024IxD((DistrictType)_1.P1) < _1.P2)
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_AccCharacterUseAddExpItem:
			return (int)m_gamePlayerEnvBase._0024mPD(StatisticalDataType.CharacterExpItemUse);
		case MissionCompleteCondType.MissionCompleteCondType_HaveItem:
			return (int)m_gamePlayerEnvBase._0024AGe(_1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CompleteCreateLifeLvSections:
			if (!m_gamePlayerEnvBase._0024LXD(SecretsCopyType.SecretsCopyType_CreateLife, _1.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteSpiritLvSections:
			if (!m_gamePlayerEnvBase._0024LXD(SecretsCopyType.SecretsCopyType_SpiritLight, _1.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_AccArrestWarrantDefeatNums:
			return (int)m_gamePlayerEnvBase._0024mPD(StatisticalDataType.ArrestWarrantDefeat);
		case MissionCompleteCondType.MissionCompleteCondType_AccBattleAchievementNums:
			return m_gamePlayerEnvBase._0024mXD();
		case MissionCompleteCondType.MissionCompleteCondType_AccWayPointEventFortuitousTimes:
		{
			int num16 = (int)m_gamePlayerEnvBase._0024MPD(StatisticalDataType.WayPointEvent, 3);
			if (num16 <= m_readOnlyInfo.m_progress)
			{
				return m_readOnlyInfo.m_progress;
			}
			return num16;
		}
		case MissionCompleteCondType.MissionCompleteCondType_AccCompleteDelegateMissionNums:
			return (int)m_gamePlayerEnvBase._0024MPD(StatisticalDataType.DelegateMission, -1);
		case MissionCompleteCondType.MissionCompleteCondType_AccCompleteQualityDelegateMissionNums:
		{
			long num14 = 0L;
			for (int num15 = _1.P1; num15 <= 4; num15++)
			{
				num14 += m_gamePlayerEnvBase._0024MPD(StatisticalDataType.QualityDelegateMission, num15);
			}
			return (int)num14;
		}
		case MissionCompleteCondType.MissionCompleteCondType_AccCompleteDelegateMissionById:
		{
			int p6 = _1.P1;
			return (int)m_gamePlayerEnvBase._0024MPD(StatisticalDataType.DelegateMission, p6);
		}
		case MissionCompleteCondType.MissionCompleteCondType_AccArenaTimes:
			return (int)m_gamePlayerEnvBase._0024mPD(StatisticalDataType.ArenaBattle);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponLevelNums:
			return m_gamePlayerEnvBase._0024WwD((IStaticActor staticActor) => staticActor._0024QiC() >= _1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGrade:
			if (m_gamePlayerEnvBase._0024qmD(_1.P1) == null)
			{
				return 0;
			}
			return m_gamePlayerEnvBase._0024qmD(_1.P1)._0024RiC();
		case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGradeNums:
			return m_gamePlayerEnvBase._0024WwD((IStaticActor staticActor) => staticActor._0024RiC() + 1 >= _1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterLevel:
			if (m_gamePlayerEnvBase._0024qmD(_1.P1) == null)
			{
				return 0;
			}
			return m_gamePlayerEnvBase._0024qmD(_1.P1)._0024bFC();
		case MissionCompleteCondType.MissionCompleteCondType_AccSelectRecipeNums:
			return (int)m_gamePlayerEnvBase._0024mPD(StatisticalDataType.SelectRecipe);
		case MissionCompleteCondType.MissionCompleteCondType_AccComposeItemNums:
			Debug.Assert(_1: false, $"AccComposeItemNums枚举不能使用, 任务ID: {m_config.ID}");
			return (int)m_gamePlayerEnvBase._0024mPD(StatisticalDataType.ComposeItem);
		case MissionCompleteCondType.MissionCompleteCondType_AccDecomposeItemHeavenDustCount:
			return (int)m_gamePlayerEnvBase._0024MPD(StatisticalDataType.DecomposeItemCurrency, 7);
		case MissionCompleteCondType.MissionCompleteCondType_RiftChapterStarNums:
			return m_gamePlayerEnvBase._0024QWD(_1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_AccGuildSharedAssistNums:
			return (int)m_gamePlayerEnvBase._0024mPD(StatisticalDataType.AssistSharedDelegateMission);
		case MissionCompleteCondType.MissionCompleteCondType_AccJoinGuildExpeditionNums:
			return (int)m_gamePlayerEnvBase._0024mPD(StatisticalDataType.JoinGuildExpedition);
		case MissionCompleteCondType.MissionCompleteCondType_AccSoulStoneUpTimes:
			return (int)m_gamePlayerEnvBase._0024MPD(StatisticalDataType.SoulAddExp, _1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerGradeNums:
			return m_gamePlayerEnvBase._0024wwD(_1.P2);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterStarRirityNums:
			return m_gamePlayerEnvBase._0024WwD((IStaticActor staticActor) => staticActor._0024EFC() == (Rarity)_1.P2 && staticActor._0024BFC() >= _1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CompleteMissionSet:
			return _0024tBc(_1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_AccCompleteOldRegionTimes:
			switch (_1.P2)
			{
			case 0:
				return (int)m_gamePlayerEnvBase._0024MPD(StatisticalDataType.OldRegionCompletedTimes, _1.P1);
			case 1:
				return (int)m_gamePlayerEnvBase._0024MPD(StatisticalDataType.OldRegionDailyFirstCompletedTimes, _1.P1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_InMonthCardValid:
			if (!m_gamePlayerEnvBase._0024AZD(_1.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_SingleCharacterStar:
			return m_gamePlayerEnvBase._0024WwD((IStaticActor staticActor) => staticActor._0024MIC() == _1.P1 && staticActor._0024BFC() >= _1.P2);
		case MissionCompleteCondType.MissionCompleteCondType_CompleteMountainSeason:
			if (!m_gamePlayerEnvBase._0024CZD())
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteJiuruTowerLevel:
			return m_gamePlayerEnvBase._0024YwD((JiuruTowerType)_1.P1);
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
			if (m_gamePlayerEnvBase._0024cae(p) >= p2)
			{
				return 1;
			}
			return 0;
		}
		case MissionCompleteCondType.MissionCompleteCondType_HasSkin:
			if (m_gamePlayerEnvBase._0024CMD(_1.P1))
			{
				return 1;
			}
			return 0;
		case MissionCompleteCondType.MissionCompleteCondType_HomeCookingUnlockSpecialFood:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_AccHomeCookingAllEnergyCount:
			return (int)m_gamePlayerEnvBase._0024mPD(StatisticalDataType.HomeCookingAccHomeCookingAllEnergyCount);
		case MissionCompleteCondType.MissionCompleteCondType_AccHomeCookingFoodCompletedCount:
			return (int)m_gamePlayerEnvBase._0024mPD(StatisticalDataType.HomeCookingAccHomeCookingFoodCompletedCount);
		case MissionCompleteCondType.MissionCompleteCondType_AccHomeCookingUnlockAutoFoodCount:
			return (int)m_gamePlayerEnvBase._0024mPD(StatisticalDataType.HomeCookingAccHomeCookingUnlockAutoFoodCount);
		case MissionCompleteCondType.MissionCompleteCondType_AccHomeCookingUnlockSpecialFoodCount:
			return (int)m_gamePlayerEnvBase._0024mPD(StatisticalDataType.HomeCookingAccHomeCookingUnlockSpecialFoodCount);
		case MissionCompleteCondType.MissionCompleteCondType_StarAndRarityCharacterNum:
			if (_1.P2 == -1)
			{
				if (_1.P3 == -1)
				{
					return m_gamePlayerEnvBase._0024WwD();
				}
				if (_1.P3 != -1)
				{
					return m_gamePlayerEnvBase._0024WwD((IStaticActor staticActor) => staticActor._0024EFC() == (Rarity)_1.P3);
				}
			}
			if (_1.P2 != -1)
			{
				if (_1.P3 == -1)
				{
					int needStar = _1.P2;
					return m_gamePlayerEnvBase._0024WwD((IStaticActor staticActor) => staticActor._0024BFC() >= needStar);
				}
				if (_1.P3 != -1)
				{
					int needStar2 = _1.P2;
					Rarity needRarity = (Rarity)_1.P3;
					return m_gamePlayerEnvBase._0024WwD((IStaticActor staticActor) => staticActor._0024BFC() >= needStar2 && staticActor._0024EFC() == needRarity);
				}
			}
			return 0;
		case MissionCompleteCondType.MissionCompleteCondType_OwnEnhancedShenBingNum:
			return m_gamePlayerEnvBase._0024WwD((IStaticActor staticActor) => staticActor._0024wld() && staticActor._0024xld());
		case MissionCompleteCondType.MissionCompleteCondType_TypeAndRarityEnchantmentScrollNum:
			return m_gamePlayerEnvBase._0024UxD(_1.P2);
		case MissionCompleteCondType.MissionCompleteCondType_CompletedMainChapterNumb:
		{
			RepeatedField<int> containerChapterIds = ConfigDataLoader.Instance.GetAllConfigDataCampaignRuleInfo().FirstOrDefault().Value.ContainerChapterIds;
			Predicate<WayPointChapterInfo> predicate = (WayPointChapterInfo wayPointChapterInfo) => wayPointChapterInfo.IsCompleted && containerChapterIds.Contains(wayPointChapterInfo.ChapterId);
			return Enumerable.Intersect(second: from wayPointChapterInfo in m_gamePlayerEnvBase._0024vxD(predicate)
				select wayPointChapterInfo.ChapterId, first: containerChapterIds).Count();
		}
		case MissionCompleteCondType.MissionCompleteCondType_TypeAndCompletdRiftChapterNumb:
			return m_gamePlayerEnvBase._0024VxD(_1.P2);
		case MissionCompleteCondType.MissionCompleteCondType_CompletedRiftTypeStarNumb:
			return m_gamePlayerEnvBase._0024jXD(_1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CompletedRiftBattleAchieveNumb:
			return m_gamePlayerEnvBase._0024JXD();
		case MissionCompleteCondType.MissionCompleteCondType_CompletedSwordCompetitionChapterNumb:
			return m_gamePlayerEnvBase._0024kXD();
		case MissionCompleteCondType.MissionCompleteCondType_TypeAndCompletedCliqueChallengeLevelNumb:
			return m_gamePlayerEnvBase._0024KXD(_1.P1, _1.P2);
		case MissionCompleteCondType.MissionCompleteCondType_HistoryPeakArenaGrade:
			return m_gamePlayerEnvBase._0024XxD();
		case MissionCompleteCondType.MissionCompleteCondType_CharacterOwnSkinNumb:
		{
			List<int> list3 = (from bagItem in m_gamePlayerEnvBase._0024uxD((BagItem bagItem) => bagItem != null && bagItem.ItemConfig != null && bagItem.ItemConfig.ItemType == ItemType.ItemType_CharacterSkin)
				select bagItem.ItemConfig.FunParams.First()).ToList();
			IEnumerable<IStaticActor> enumerable3;
			if (_1.P1 == -1)
			{
				enumerable3 = m_gamePlayerEnvBase._0024xxD((IStaticActor staticActor) => staticActor._0024Lld().Count > 1);
				List<int> _2 = new List<int>();
				foreach (IStaticActor item in enumerable3)
				{
					_2.AddRange(item._0024Lld());
				}
				ConfigDataLoader.Instance.GetCharacterSkinExcludeGroupSkinIds(ref _2);
				return Enumerable.Count(_2) + Enumerable.Count(list3) - enumerable3.Count();
			}
			enumerable3 = m_gamePlayerEnvBase._0024xxD((IStaticActor staticActor) => staticActor._0024MIC() == _1.P1 && staticActor._0024Lld().Count > 1);
			if (!enumerable3.Any())
			{
				return 0;
			}
			List<int> _3 = new List<int>();
			_3.AddRange(enumerable3.First()._0024Lld());
			_3.AddRange(list3);
			ConfigDataLoader.Instance.GetCharacterSkinExcludeGroupSkinIds(ref _3);
			return Enumerable.Count(_3) - 1 + Enumerable.Count(list3);
		}
		case MissionCompleteCondType.MissionCompleteCondType_OwnHeadIconNumb:
			return m_gamePlayerEnvBase._0024wxD() - 1;
		case MissionCompleteCondType.MissionCompleteCondType_OwnPetNumb:
			return m_gamePlayerEnvBase._0024WxD();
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
				return num20 + list2.Distinct().Sum((MissionType missionType) => m_gamePlayerEnvBase._0024lXD(missionType));
			}
			RepeatedField<MissionType> missionTypes = ConfigDataLoader.Instance.GetConfigDataCollectionBadgeRuleInfo(_1.P1).MissionTypes;
			return num20 + missionTypes.Sum((MissionType missionType) => m_gamePlayerEnvBase._0024lXD(missionType));
		}
		case MissionCompleteCondType.MissionCompleteCondType_JoinActivityNumb:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_HomeCharacterLevelNums:
		{
			int num19 = 0;
			foreach (HomeTravelCharacterInfo item3 in m_gamePlayerEnvBase._0024OBe())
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
			return m_gamePlayerEnvBase._0024DxD(_1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_CharacterTotalBigStarNums:
			return m_gamePlayerEnvBase._0024exD(_1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_BattleAssistCount:
			return m_gamePlayerEnvBase._0024WwD((IStaticActor staticActor) => staticActor._0024WJC());
		case MissionCompleteCondType.MissionCompleteCondType_CharacterDivineWeaponLevelNums:
		{
			int num18 = 0;
			foreach (IStaticActor item4 in m_gamePlayerEnvBase._0024QmD())
			{
				if (item4._0024coC() >= _1.P1)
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
			foreach (IStaticActor item5 in m_gamePlayerEnvBase._0024QmD())
			{
				if (item5._0024Yld((DivineWeaponEnhanceGroupType)_1.P1, _1.P2 - 1))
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
			return m_gamePlayerEnvBase._0024buD();
		case MissionCompleteCondType.MissionCompleteCondType_RefineDemonUnlockAllMaterial:
			if (!m_gamePlayerEnvBase._0024yFe(_1.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_RefineDemonUnlockMaterial:
			if (!m_gamePlayerEnvBase._0024UFe(_1.P1, _1.P2))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_RefineDemonCompleteCertainOrder:
			if (!m_gamePlayerEnvBase._0024XFe(_1.P1, _1.P2))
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
			return m_gamePlayerEnvBase._0024Jde((SBSectOrganInfo sBSectOrganInfo) => sBSectOrganInfo.Level >= _1.P2);
		case MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouCrystalLevel:
			return m_gamePlayerEnvBase._0024BGe();
		case MissionCompleteCondType.MissionCompleteCondType_SBSectHasHuanShouCrystalCount:
			return m_gamePlayerEnvBase._0024bGe((SBSectHuanShouCrystalItemInfo sBSectHuanShouCrystalItemInfo) => SBSectHuanShouCrystalInstance._0024shc(sBSectHuanShouCrystalItemInfo) >= _1.P2);
		case MissionCompleteCondType.MissionCompleteCondType_SBSectEmbattleTotalUseOrganCount:
			return m_gamePlayerEnvBase._0024lde(0, (SBSectDefenceOrganInfo sBSectDefenceOrganInfo) => sBSectDefenceOrganInfo.Level >= _1.P2);
		case MissionCompleteCondType.MissionCompleteCondType_SBSectEmbattleSingleUseOrganCount:
		{
			int num12 = 0;
			{
				foreach (KeyValuePair<int, ConfigDataSelfBuildSectCityInfo> item6 in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectCityInfo())
				{
					if ((_1.P2 != 1 || item6.Key == 1) && (_1.P2 != 2 || item6.Key != 1))
					{
						int num13 = m_gamePlayerEnvBase._0024lde(item6.Value.ID, (SBSectDefenceOrganInfo sBSectDefenceOrganInfo) => (_1.P3 == 0 || sBSectDefenceOrganInfo._0024qlb().Type == (SBSectOrganType)_1.P3) ? true : false);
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
			return m_gamePlayerEnvBase._0024Lde();
		case MissionCompleteCondType.MissionCompleteCondType_SBSectSetTuDiCount:
			return m_gamePlayerEnvBase._0024mde();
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
				if (!m_gamePlayerEnvBase._0024qEe(p3))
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
				if (m_gamePlayerEnvBase._0024qEe(item7))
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
					if (item8.Value.CharacterId != 0 && m_gamePlayerEnvBase._0024qmD(item8.Value.CharacterId) != null)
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
			IEnumerable<SouShenCardGroupInfo> enumerable2 = m_gamePlayerEnvBase._0024QEe();
			int num7 = 0;
			{
				foreach (SouShenCardGroupInfo item9 in enumerable2)
				{
					if (!flag3 || item9._0024iLb())
					{
						num7++;
					}
				}
				return num7;
			}
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenAnyCardGroupWithCardCount:
		{
			IEnumerable<SouShenCardGroupInfo> enumerable = m_gamePlayerEnvBase._0024QEe();
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(_1.P2);
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			if (configDataMissionCompleteCondExtendParamInfo != null)
			{
				if (configDataMissionCompleteCondExtendParamInfo.ExtendListParam.Count != 3)
				{
					DebugUtility._0024qdb("LBGamePlayerProcessingMissionBase::MissionCompleteCondType_SoushenAnyCardGroupWithCardCount, param error.");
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
							int num6 = value._0024DLb() * 100;
							if (_0024Acc(value.Id, num2, num3, list, num6))
							{
								num5++;
							}
						}
					}
					if (num == 0 || num == 2)
					{
						foreach (KeyValuePair<int, int> monsterCardId in item10.MonsterCardIds)
						{
							if (_0024Acc(monsterCardId.Key, num2, num3, list))
							{
								num5 += monsterCardId.Value;
							}
						}
					}
					if (num == 0 || num == 3)
					{
						foreach (KeyValuePair<int, int> spellCardId in item10.SpellCardIds)
						{
							if (_0024Acc(spellCardId.Key, num2, num3, list))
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
			return m_gamePlayerEnvBase._0024rEe();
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
			if (!m_gamePlayerEnvBase._0024YXD(SecretsCopyType.SecretsCopyType_CreateLife, _1.P1))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_CompleteJiuruTowerSpecialLv:
			if (!m_gamePlayerEnvBase._0024ywD((JiuruTowerType)_1.P1, _1.P2))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_FaBaoChallengeStarNums:
			return m_gamePlayerEnvBase._0024SSD(_1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_FengShenTrainingPropReachAt:
		{
			bool flag2 = false;
			IEnumerable<FengShenTrainingPropertyType> source2 = m_gamePlayerEnvBase._0024NtD(_1.P2);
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
			IEnumerable<int> source = m_gamePlayerEnvBase._0024otD(_1.P2);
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
			return m_gamePlayerEnvBase._0024Wce(_1.P1);
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringGetFeelingSpecifiedRole:
			return m_gamePlayerEnvBase._0024xce(_1.P2);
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
			return m_gamePlayerEnvBase._0024Yce(_1.P1, _1.P2);
		case MissionCompleteCondType.MissionCompleteCondType_PKAchieveEffectSingle:
		case MissionCompleteCondType.MissionCompleteCondType_PKAchieveKillOrDieTotal:
		case MissionCompleteCondType.MissionCompleteCondType_PKAchieveWinTotal:
		case MissionCompleteCondType.MissionCompleteCondType_PKAchieveKillNumOneRound:
		case MissionCompleteCondType.MissionCompleteCondType_PKAchieveRoundSingle:
		case MissionCompleteCondType.MissionCompleteCondType_PKAchieveWinWhenLeftChars:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_PKAchieveWinStreak:
			if (m_gamePlayerEnvBase._0024Zce(_1.P3, _1.P2 == 1) < _1.P1)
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
			if (!m_gamePlayerEnvBase._0024Ree(_1.P1, _1.P2))
			{
				return 0;
			}
			return 1;
		case MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiGetHandbook:
			return m_gamePlayerEnvBase._0024cfe(_1.P2, _1.P3, _1.P4);
		case MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiMasterWin:
			return m_gamePlayerEnvBase._0024Cfe(_1.P2);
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
			return m_gamePlayerEnvBase._0024kee();
		case MissionCompleteCondType.MissionCompleteCondType_SimulationGameGetInComes:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_SimulationGameFamePoints:
			return m_gamePlayerEnvBase._0024Kee();
		case MissionCompleteCondType.MissionCompleteCondType_SimulationGameRecuitActors:
			return m_readOnlyInfo.m_progress;
		case MissionCompleteCondType.MissionCompleteCondType_SimulationGameShowTunes:
			return m_gamePlayerEnvBase._0024Lee();
		default:
			DebugUtility._0024rdb("GetCondProgress Not Set, type={0}", _1.CondType);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_CharacterAchievementPointsNums:
			break;
		}
		return 0;
	}

	protected void _0024Lbc(GameEvent _1)
	{
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.PlayerLoginDay:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_PlayerLoginDays);
			break;
		case GameEventIdDefine.AddItem:
			_0024nbc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CharacterInnerPowerGradeUp:
			_0024obc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CharacterEquipEnhance:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnhanceTimes);
			break;
		case GameEventIdDefine.CompleteMission:
			_0024Obc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.MissionWaitForConfirm:
			_0024pbc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CharacterLevelUp:
			_0024Pbc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CharacterWeaponLevelUp:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponEnhanceNum);
			break;
		case GameEventIdDefine.CharacterWeaponGradeUp:
			if (m_config.CompleteCondList.Count > 0)
			{
				MissionCompleteCondType condType = m_config.CompleteCondList.get_Item(0).CondType;
				if (condType == MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGradeTimes)
				{
					_0024Mbc(condType);
				}
			}
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_ComposeItemNums);
			break;
		case GameEventIdDefine.DivineWeaponEnhanceUpgrade:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_CharacterDivineWeaponEnhance);
			break;
		case GameEventIdDefine.CharacterInnerForceRefineOne:
		{
			GameEventDefault gameEventDefault11 = _1 as GameEventDefault;
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_CharacterInnerForceRefineLightNum, gameEventDefault11.m_p2);
			break;
		}
		case GameEventIdDefine.CharacterEquipEnchantment:
			_0024wbc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.DelegateMissionCompleted:
			_0024Vbc(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.RiftSectionPass:
			_0024Rbc(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.CurrencyChange:
			_0024qbc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SelectCard:
			_0024rbc(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.EnergyChange:
			_0024Qbc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.FriendInvite:
		{
			GameEventDefault gameEventDefault10 = _1 as GameEventDefault;
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_FriendInviteNums, gameEventDefault10.m_p1);
			break;
		}
		case GameEventIdDefine.ArenaBattle:
			_0024Sbc(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.CharacterStargazingLevelUp:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingLevelUpTimes);
			break;
		case GameEventIdDefine.CharacterUseAddExpItem:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_CharacterUseAddExpItem);
			break;
		case GameEventIdDefine.CompleteBattleAchievement:
			_0024vbc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SecretsVictory:
			_0024sbc(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.CompleteWayPointEvent:
			_0024Wbc(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.Mozi:
			_0024xbc(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.TripodSelect:
		{
			GameEventDefault gameEventDefault9 = _1 as GameEventDefault;
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_SelectRecipeNums, gameEventDefault9.m_p1);
			break;
		}
		case GameEventIdDefine.ComposeSoul:
		case GameEventIdDefine.ComposeSpecial:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_ComposeItemNums);
			break;
		case GameEventIdDefine.SoulAddExp:
			_0024ABc(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.ArenaMysteryBattle:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_ArenaChallengeMysteryNums);
			break;
		case GameEventIdDefine.BattleWinWithinTurn:
			_0024Xbc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.JoinGuildExpedition:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_JoinGuildExpeditionNums);
			break;
		case GameEventIdDefine.AssistSharedDelegateMission:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_GuildSharedAssistNums);
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_DelegateGuidAssist);
			break;
		case GameEventIdDefine.ComposeSeal:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_ComposeItemNums);
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_ComposeSeal);
			break;
		case GameEventIdDefine.CompleteMountainChapter:
			_0024ybc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CompletedCliqueMission:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueMission);
			break;
		case GameEventIdDefine.HalloweenBattleFinish:
			_0024Ybc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.HalloweenBattleNewGroupComplete:
			_0024zbc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.OldRegionBattle:
			_0024Zbc(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.BuddhaChallengeComplete:
			_0024aBc(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.ShrineFinishTribute:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_TributeShrineNum);
			break;
		case GameEventIdDefine.BuyItemFromFixedStore:
			_0024bBc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.PlayerRecharge:
			_0024BBc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CharacterAchievementGetReward:
			_0024cBc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.Share:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_ShareNum);
			break;
		case GameEventIdDefine.BattleWithTeam:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_BattleWithTeamNum);
			break;
		case GameEventIdDefine.ShilipoGameLevelUp:
			_0024CBc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.PeakArenaCompleteBattle:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_CompletePeakArenaBattle);
			break;
		case GameEventIdDefine.PeakArenaPlusCompleteBattle:
			if ((_1 as GameEventDefault).m_p1 == 1)
			{
				_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_PeakArenaPlusWinTimes);
			}
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_PeakArenaPlusCompleteTimes);
			break;
		case GameEventIdDefine.PeakArenaOldWorldCompleteBattle:
			if ((_1 as GameEventDefault).m_p1 == 1)
			{
				_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_PeakArenaOldWorldWinTimes);
			}
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_PeakArenaOldWorldCompleteTimes);
			break;
		case GameEventIdDefine.ShilipoGameComplete:
			_0024dBc(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.ShilipoGameHighestKillCountChange:
			_0024DBc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.ClimbTowerEventCompleted:
			_0024eBc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.ClimbTowerFinish:
			_0024EBc(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.JiuruTowerVictory:
		case GameEventIdDefine.JiuruTowerSweepFinished:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_CompleteJiuruTowerNum);
			break;
		case GameEventIdDefine.StarCrystalCondense:
		{
			GameEventDefault gameEventDefault8 = _1 as GameEventDefault;
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_CondenseStarCrystal, gameEventDefault8.m_p1);
			break;
		}
		case GameEventIdDefine.LionDanceCompleted:
			_0024PBc(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.MakeMoneyCompleted:
			_0024MBc(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.HomeMusicGameSongComplete:
			_0024TBc(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.HomeCookingComplete:
			_0024lBc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.HomeDailyMissionCompleted:
			_0024mBc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.BossChallengeExClearLevel:
			_0024uBc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CliqueChallengeSweepFinished:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueChallengeSweepNum);
			break;
		case GameEventIdDefine.UnrealSeaSectionComplete:
			_0024UBc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SoulRedefine:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_SoulRedefineCount);
			break;
		case GameEventIdDefine.SoulRemake:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_SoulRemakeCount);
			break;
		case GameEventIdDefine.GuildBattleUseTeam:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_GuildWarJoinCount);
			break;
		case GameEventIdDefine.OperationalActivityAdded:
			if ((from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataTianDiJourneyMilestoneActivityInfo()
				select keyValuePair.Key).ToList().Contains((_1 as GameEventDefault).m_p1))
			{
				_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_JoinActivityNumb);
			}
			break;
		case GameEventIdDefine.AddActivityActiveValue:
		{
			GameEventDefault gameEventDefault7 = _1 as GameEventDefault;
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_ActivityActiveValue, gameEventDefault7.m_p1);
			break;
		}
		case GameEventIdDefine.DrawPinBallMachine:
		{
			GameEventDefault gameEventDefault6 = _1 as GameEventDefault;
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_PinBallMachineNum, gameEventDefault6.m_p1);
			break;
		}
		case GameEventIdDefine.AcceptCharacterDelegateMission:
		{
			GameEventDefault gameEventDefault5 = _1 as GameEventDefault;
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_CharacterDelegateMissionNum, gameEventDefault5.m_p1);
			break;
		}
		case GameEventIdDefine.TearlessGateCompleteEvent:
			_0024fBc(_1 as GameEventDefault);
			_0024FBc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.TearlessGateCompleteLevel:
			_0024gBc(_1 as EnumableGameEvent);
			_0024GBc(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.TearlessGateCompleteGame:
			_0024hBc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.TearlessGateUseItem:
			_0024HBc(_1 as EnumableGameEvent);
			_0024iBc(_1 as EnumableGameEvent);
			break;
		case GameEventIdDefine.TearlessGateUseFaBao:
			_0024IBc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.TearlessGateCostItem:
			_0024jBc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.FishGameFinished:
			_0024JBc(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.YunShanRefineDemonMiniGameFinish:
		{
			ObjectGameEvent objectGameEvent = _1 as ObjectGameEvent;
			_0024kBc(objectGameEvent);
			break;
		}
		case GameEventIdDefine.FriendAidUseComplete:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_FriendAidUseComplete);
			break;
		case GameEventIdDefine.HomeTravelEnd:
			_0024vBc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.AbysslChallengeBattleFinish:
			_0024VBc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.AbysslChallengeSweepFinish:
			_0024wBc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.AbysslChallengeNewSweepFinish:
			_0024WBc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SBSectChallenge:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_SBSectChallengeCount);
			break;
		case GameEventIdDefine.SBSectDefendSuccess:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_SBSectDefendCount);
			break;
		case GameEventIdDefine.SBSectOrganUpgrade:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_SBSectOrganUpgradeCount);
			break;
		case GameEventIdDefine.SBSectOrganSurgeryStudy:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_SBSectOrganSurgeryStudy);
			break;
		case GameEventIdDefine.SBSectChallengeSuccess:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_SBSectChallengeSuccessCount);
			break;
		case GameEventIdDefine.SBSectKillOrganAccum:
		{
			GameEventDefault gameEventDefault4 = _1 as GameEventDefault;
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_SBSectKillOrganAccumCount, gameEventDefault4.m_p1);
			break;
		}
		case GameEventIdDefine.SBSectKillCharAccum:
		{
			GameEventDefault gameEventDefault3 = _1 as GameEventDefault;
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_SBSectKillCharAccumCount, gameEventDefault3.m_p1);
			break;
		}
		case GameEventIdDefine.SBSectForceHighestScoreUpdate:
			_0024yBc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SBSectKillSpecialOrgan:
			_0024YBc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SBSectBattleSuccess:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_SBSectBattleSuccessCount);
			break;
		case GameEventIdDefine.SBSectDefendEmbattle:
			_0024zBc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SBSectKillBuilding:
		{
			GameEventDefault gameEventDefault2 = _1 as GameEventDefault;
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_SBSectKillBuildingCount, gameEventDefault2.m_p1);
			break;
		}
		case GameEventIdDefine.SBSectKillTrap:
		{
			GameEventDefault gameEventDefault = _1 as GameEventDefault;
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_SBSectKillTrapCount, gameEventDefault.m_p1);
			break;
		}
		case GameEventIdDefine.SBSectWinWithEnemyAlive:
			_0024acc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SBSectKillAllAndMainCity3Star:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_SBSectKillAllAndMainCity3Star);
			break;
		case GameEventIdDefine.SBSectKillAllAndWinLittleCity:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_SBSectKillAllAndWinLittleCity);
			break;
		case GameEventIdDefine.SBSectOnlyWinMainCityAnd3Star:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_SBSectOnlyWinMainCityAnd3Star);
			break;
		case GameEventIdDefine.SBSectOnlyWinLittleCityAnd3Star:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_SBSectOnlyWinLittleCityAnd3Star);
			break;
		case GameEventIdDefine.SBSectWinWithoutHuanShou:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_SBSectWinWithoutHuanShou);
			break;
		case GameEventIdDefine.SBSectWinAndAllCharacterAlive:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_SBSectWinAndAllCharacterAlive);
			break;
		case GameEventIdDefine.SBSectHuanShouCrystalEvolve:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouCrystalEvolveTimes);
			break;
		case GameEventIdDefine.SBSectHuanShouCrystalReforge:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouCrystalReforgeTimes);
			break;
		case GameEventIdDefine.SBSectHuanShouEnhance:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouEnhance);
			break;
		case GameEventIdDefine.BattleStatistics:
			_0024bcc(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.SouShenBattleFinish:
			_0024Ecc(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.SouShenGetOriginalCard:
			_0024fcc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SouShenExploreEventComplete:
			_0024Fcc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SouShenPVPFastCompleteBattle:
			_0024gcc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CliqueChallengeVictory:
			_0024xBc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SwordCompetitionPointCompleted:
			_0024XBc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.AppointCompleted:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_CompleteAppointTimes);
			break;
		case GameEventIdDefine.DailyMissionScoreChange:
			_0024Gcc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.XiyouOpenCardPackage:
			_0024hcc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.XiyouStudyFaculty:
			_0024Hcc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.XiyouUseGold:
			_0024icc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.XiyouCompleteEvent:
			_0024Icc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.XiyouFinishGame:
			_0024jcc(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.XiyouFinishBattle:
			_0024Jcc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.XiyouBossBattleFinish:
			_0024kcc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.FengShenTrainingInstructionExec:
			_0024rcc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.FengShenPractice:
			_0024Rcc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.FengShenMapEventComplete:
			_0024scc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.FengShenBattleFinish:
			_0024Scc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.HotSpringStartGame:
			_0024Mbc(MissionCompleteCondType.MissionCompleteCondType_HotSpringStartGame);
			break;
		case GameEventIdDefine.HotSpringFinishGame:
			_0024Kcc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.ItemRemove:
			_0024Nbc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.Suhun:
			_0024lcc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.RelicBattleFinished:
			_0024tcc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CTriditionalStyleFinished:
			_0024Tcc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.PeakArenaDataShow:
			_0024ucc(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.JiuRuProBattleFinished:
			_0024Ucc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SixXuanXuProgress:
			_0024vcc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.TaiWuXiShuaiProgress:
			_0024wcc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.CelebrityGameFinish:
			_0024Wcc(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.OldWorldClassisWeeklyCurrencyGet:
			_0024xcc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.FriendGiveReputation:
			_0024Xcc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.OldWorldClassisTreasureBoxGet:
			_0024ycc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.AssistCooperateDelegateMission:
			_0024Ycc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SimulationOperate:
			_0024zcc(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.SimulationRecuitActor:
			_0024Zcc(_1 as GameEventDefault);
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

	protected DateTime _0024mbc()
	{
		return m_gamePlayerEnvBase._0024NTd();
	}

	private void _0024Mbc(MissionCompleteCondType _1, int _1 = 1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			if (m_config.CompleteCondList.get_Item(i).CondType == _1)
			{
				_0024mcc(i, _1);
			}
		}
	}

	private void _0024nbc(GameEventDefault _1)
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
					_0024mcc(i, _1.m_p2);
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
					_0024mcc(i, _1.m_p2);
				}
			}
		}
	}

	private void _0024Nbc(GameEventDefault _1)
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
				_0024mcc(i, p2);
			}
		}
	}

	private void _0024obc(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CharacterInnerLevelTimes && (missionCompleteCondInfo.P1 == 0 || missionCompleteCondInfo.P1 == _1.m_p1))
			{
				_0024mcc(i, 1);
			}
		}
	}

	private void _0024Obc(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteMission && missionCompleteCondInfo.P1 == _1.m_p1)
			{
				_0024Mcc(i, 1);
			}
		}
	}

	private void _0024pbc(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteAllDailyMissionNum)
			{
				if (ConfigDataLoader.Instance.GetPlayerDailyMissionCompleteTaskList().Contains(_1.m_p1) && _0024sBc() == 1)
				{
					_0024mcc(i, 1);
				}
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteMissionNumWhenWaitConfirm && _1.m_p1 == missionCompleteCondInfo.P1)
			{
				_0024mcc(i, 1);
			}
		}
	}

	private void _0024Pbc(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			m_config.CompleteCondList.get_Item(i);
		}
	}

	private void _0024qbc(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (_1.m_p2 < 0 && (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ConsumeGold || missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ConsumeCrystal))
			{
				_0024mcc(i, -_1.m_p2);
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ConsumeCurrency && _1.m_p1 == missionCompleteCondInfo.P1 && _1.m_p2 < 0)
			{
				_0024mcc(i, -_1.m_p2);
			}
		}
	}

	private void _0024Qbc(GameEventDefault _1)
	{
		GameFunctionType p = (GameFunctionType)_1.m_p2;
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (_1.m_p1 < 0)
			{
				if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ConsumeEnergy)
				{
					_0024mcc(i, -_1.m_p1);
				}
			}
			else if (_1.m_p1 > 0 && missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CrystalBuyEngeryTimes && p == GameFunctionType.GameFunctionType_BuyEnergy)
			{
				_0024mcc(i, 1);
			}
		}
	}

	private void _0024rbc(EnumableGameEvent _1)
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
					_0024mcc(i, _1.m_p3);
				}
				else if ((configDataCardPoolInfo.PoolType == CardPoolType.CardPoolType_Free && missionCompleteCondInfo.P1 == 1) || (configDataCardPoolInfo.PoolType == CardPoolType.CardPoolType_Crystal && missionCompleteCondInfo.P1 == 2))
				{
					_0024mcc(i, _1.m_p3);
				}
			}
		}
	}

	private void _0024Rbc(EnumableGameEvent _1)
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
				_0024mcc(i, 1);
				continue;
			}
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1.m_p1);
			if (configDataRiftSectionInfo != null && ((missionCompleteCondInfo.P1 == 1 && configDataRiftSectionInfo.ChapterInfo.Hard == RiftChapterDifficult.RiftChapterDifficult_Normal) || (missionCompleteCondInfo.P2 == 2 && configDataRiftSectionInfo.ChapterInfo.Hard == RiftChapterDifficult.RiftChapterDifficult_Hard)))
			{
				_0024mcc(i, 1);
			}
		}
	}

	private void _0024sbc(EnumableGameEvent _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SecretsVictoryTimes && _1.m_p1 == missionCompleteCondInfo.P1)
			{
				_0024mcc(i, 1);
			}
		}
	}

	private void _0024Sbc(EnumableGameEvent _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ArenaTimes)
		{
			_0024mcc(num, 1);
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
				_0024mcc(num, 1);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesWithoutCareer:
				if (param != null && param.Count > 0)
				{
					_0024tbc((CareerType)missionCompleteCondInfo.P1, param, num);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesOnlyRarity:
				if (param != null && param.Count > 0)
				{
					_0024Tbc((Rarity)missionCompleteCondInfo.P1, param, num);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesWithoutRarity:
				if (param != null && param.Count > 0)
				{
					_0024ubc((Rarity)missionCompleteCondInfo.P1, param, num);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesWithoutActorSign:
				if (param != null && param.Count > 0)
				{
					_0024Ubc((ActorSign)missionCompleteCondInfo.P1, param, num);
				}
				break;
			}
		}
		else if (_1.m_p1 == 0 && missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ArenaConsecutiveWin)
		{
			_0024Mcc(num, 0);
		}
		DebugUtility._0024qdb("LBGamePlayerProcessingMissionBase::OnArenaBattle, isWin={0}", _1.m_p1);
	}

	private void _0024tbc(CareerType _1, List<int> _1, int _1)
	{
		foreach (int item in _1)
		{
			IStaticActor staticActor = m_gamePlayerEnvBase._0024qmD(item);
			if (staticActor == null || staticActor._0024eFC() == _1)
			{
				return;
			}
		}
		_0024mcc(_1, 1);
	}

	private void _0024Tbc(Rarity _1, List<int> _1, int _1)
	{
		foreach (int item in _1)
		{
			IStaticActor staticActor = m_gamePlayerEnvBase._0024qmD(item);
			if (staticActor == null || staticActor._0024EFC() != _1)
			{
				return;
			}
		}
		_0024mcc(_1, 1);
	}

	private void _0024ubc(Rarity _1, List<int> _1, int _1)
	{
		foreach (int item in _1)
		{
			IStaticActor staticActor = m_gamePlayerEnvBase._0024qmD(item);
			if (staticActor == null || staticActor._0024EFC() == _1)
			{
				return;
			}
		}
		_0024mcc(_1, 1);
	}

	private void _0024Ubc(ActorSign _1, List<int> _1, int _1)
	{
		foreach (int item in _1)
		{
			IStaticActor staticActor = m_gamePlayerEnvBase._0024qmD(item);
			if (staticActor == null || staticActor._0024cFC() == _1)
			{
				return;
			}
		}
		_0024mcc(_1, 1);
	}

	private void _0024vbc(GameEventDefault _1)
	{
	}

	private void _0024Vbc(EnumableGameEvent _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteDelegateMission && missionCompleteCondInfo.P1 == _1.m_p1)
			{
				_0024Mcc(i, 1);
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteDelegateMissionNums)
			{
				_0024mcc(i, 1);
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteQualityDelegateMissionNums)
			{
				ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1.m_p1);
				if (configDataDelegateMissionInfo != null && (int)configDataDelegateMissionInfo.Quality >= missionCompleteCondInfo.P1)
				{
					_0024mcc(i, 1);
				}
			}
		}
	}

	private void _0024wbc(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnchantmentTimes)
			{
				_0024mcc(i, 1);
				continue;
			}
			_ = missionCompleteCondInfo.CondType;
			_ = 79;
		}
	}

	private void _0024Wbc(EnumableGameEvent _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo condInfo = m_config.CompleteCondList.get_Item(i);
			if (condInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_WayPointEventFortuitousTimes)
			{
				ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1.m_p1);
				if (configDataWayPointEventInfo != null && configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous)
				{
					_0024mcc(i, 1);
				}
			}
			else if (condInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SpecialWayPointEventFortuitousTimes)
			{
				ConfigDataWayPointEventInfo configDataWayPointEventInfo2 = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1.m_p1);
				if (configDataWayPointEventInfo2 != null && configDataWayPointEventInfo2.EventType == WayPointEventType.WayPointEventType_Fortuitous && configDataWayPointEventInfo2.RandomEventCategoryInfo != null && configDataWayPointEventInfo2.RandomEventCategoryInfo.Exists((ConfigDataRandomEventCategoryInfo configDataRandomEventCategoryInfo) => configDataRandomEventCategoryInfo.ID == condInfo.P1))
				{
					_0024mcc(i, 1);
				}
			}
			else if (condInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteWayPointTimes || condInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteWayPoint)
			{
				ConfigDataMissionWayPointListInfo configDataMissionWayPointListInfo = ConfigDataLoader.Instance.GetConfigDataMissionWayPointListInfo(condInfo.P1);
				if (configDataMissionWayPointListInfo != null && configDataMissionWayPointListInfo.WayPointList.Contains(_1.m_p1))
				{
					DebugUtility._0024qdb("WayPoint Activity Mission {0} SUCCESS with condInfo :{1} and {2}", _0024SHe(), condInfo.P1, _1.m_p1);
					_0024mcc(i, 1);
				}
			}
			else if (condInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompletedDangerFortuitousNum)
			{
				ConfigDataWayPointEventInfo configDataWayPointEventInfo3 = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1.m_p1);
				if (configDataWayPointEventInfo3 != null && configDataWayPointEventInfo3.EventType == WayPointEventType.WayPointEventType_Fortuitous && configDataWayPointEventInfo3.IsDanger)
				{
					_0024mcc(i, 1);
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
				_0024mcc(i, 1);
			}
		}
	}

	private void _0024xbc(ObjectGameEvent _1)
	{
		BattleRecord battleRecord = _1._0024Bhb<BattleRecord>(0);
		BattleStatisticsInfo battleStatisticsInfo = _1._0024Bhb<BattleStatisticsInfo>(1);
		int num = _1._0024Bhb<int>(2);
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			switch (missionCompleteCondInfo.CondType)
			{
			case MissionCompleteCondType.MissionCompleteCondType_MoziBattleScene:
				if (missionCompleteCondInfo.P1 == num && battleRecord.m_battleSceneId == missionCompleteCondInfo.P2)
				{
					_0024mcc(i, 1);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_MoziBattleGroup:
				if (missionCompleteCondInfo.P1 == num)
				{
					ConfigDataMoziBattleGroupInfo configDataMoziBattleGroupInfo2 = ConfigDataLoader.Instance.GetConfigDataMoziBattleGroupInfo(missionCompleteCondInfo.P2);
					if (configDataMoziBattleGroupInfo2 != null && configDataMoziBattleGroupInfo2.BattleSceneList.Contains(battleRecord.m_battleSceneId))
					{
						_0024mcc(i, 1);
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
						_0024mcc(i, 1);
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
						_0024mcc(i, 1);
					}
				}
				break;
			default:
				DebugUtility._0024qdb("Unknown Mozi Activity Mission with {0} and condInfoType :{1}", _0024SHe(), missionCompleteCondInfo.CondType);
				break;
			}
		}
	}

	private void _0024Xbc(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_BattleWinWithinTurn && missionCompleteCondInfo.P1 == _1.m_p1 && missionCompleteCondInfo.P2 >= _1.m_p2)
			{
				_0024Mcc(i, 1);
			}
		}
	}

	private void _0024ybc(GameEventDefault _1)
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
				_0024mcc(i, 1);
			}
			else if (missionCompleteCondInfo.P1 > 0)
			{
				ConfigDataMountainInfo configDataMountainInfo = ConfigDataLoader.Instance.GetConfigDataMountainInfo(_1.m_p1);
				if (configDataMountainInfo != null && configDataMountainInfo.Level == missionCompleteCondInfo.P1)
				{
					_0024mcc(i, 1);
				}
			}
		}
	}

	private void _0024Ybc(GameEventDefault _1)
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
				_0024mcc(i, 1);
			}
			else if (missionCompleteCondInfo.P1 > 0)
			{
				ConfigDataHalloweenLevel configDataHalloweenLevel = ConfigDataLoader.Instance.GetConfigDataHalloweenLevel(_1.m_p1);
				if (configDataHalloweenLevel != null && configDataHalloweenLevel.GroupId == missionCompleteCondInfo.P1)
				{
					_0024mcc(i, 1);
				}
			}
		}
	}

	private void _0024zbc(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			if (m_config.CompleteCondList.get_Item(i).CondType == MissionCompleteCondType.MissionCompleteCondType_CompletedHalloweenGroupNums)
			{
				_0024mcc(i, 1);
			}
		}
	}

	private void _0024Zbc(EnumableGameEvent _1)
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
					_0024mcc(i, 1);
				}
				else if ((missionCompleteCondInfo.P2 == 1) & flag2)
				{
					_0024mcc(i, 1);
				}
			}
		}
	}

	private void _0024aBc(ObjectGameEvent _1)
	{
		_1._0024Bhb<int>(0);
		List<int> list = _1._0024Bhb<List<int>>(1);
		List<int> collection = _1._0024Bhb<List<int>>(2);
		int num = _1._0024Bhb<int>(3);
		int num2 = _1._0024Bhb<int>(4);
		int num3 = _1._0024Bhb<int>(5);
		int num4 = _1._0024Bhb<int>(6);
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithAliveCount)
			{
				if (num2 >= missionCompleteCondInfo.P1 && num3 >= missionCompleteCondInfo.P2 && num4 == missionCompleteCondInfo.P3)
				{
					_0024mcc(i, 1);
				}
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithBattleTurn)
			{
				if (num <= missionCompleteCondInfo.P1 && num3 >= missionCompleteCondInfo.P2 && (missionCompleteCondInfo.P3 == 0 || num4 == missionCompleteCondInfo.P3))
				{
					_0024mcc(i, 1);
				}
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithSupportAffixCount)
			{
				if (list.Count <= missionCompleteCondInfo.P1 && num3 >= missionCompleteCondInfo.P2 && num4 == missionCompleteCondInfo.P3)
				{
					_0024mcc(i, 1);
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
						_0024mcc(i, 1);
					}
				}
				else
				{
					DebugUtility._0024rdb("GetConfigDataMissionCompleteCondExtendParamInfo failed, missionId={0} extendId={1}", _0024SHe(), missionCompleteCondInfo.P1);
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
						_0024mcc(i, 1);
					}
				}
				else
				{
					DebugUtility._0024rdb("GetConfigDataMissionCompleteCondExtendParamInfo failed, missionId={0} extendId={1}", _0024SHe(), missionCompleteCondInfo.P1);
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
						_0024mcc(i, 1);
					}
				}
				else
				{
					DebugUtility._0024rdb("GetConfigDataMissionCompleteCondExtendParamInfo failed, missionId={0} extendId1={1} extendId1={2}", _0024SHe(), missionCompleteCondInfo.P1, missionCompleteCondInfo.P2);
				}
			}
		}
	}

	private void _0024ABc(ObjectGameEvent _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SoulStoneUpTimes)
			{
				int num = _1._0024Bhb<int>(3);
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(num);
				if (configDataItemInfo == null)
				{
					break;
				}
				if (missionCompleteCondInfo.P1 == 0 || configDataItemInfo.Rarity == (Rarity)missionCompleteCondInfo.P2)
				{
					_0024mcc(i, 1);
				}
			}
		}
	}

	private void _0024bBc(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_BuyItemFromFixedStore)
			{
				if (_1.m_p1 == missionCompleteCondInfo.P1)
				{
					_0024Mcc(i, 1);
				}
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_BuyItemFromFixedStoreNums && _1.m_p1 == missionCompleteCondInfo.P1)
			{
				_0024mcc(i, _1.m_p3);
			}
		}
	}

	private void _0024BBc(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			if (m_config.CompleteCondList.get_Item(i).CondType == MissionCompleteCondType.MissionCompleteCondType_Recharge)
			{
				_0024Mcc(i, 1);
			}
		}
	}

	private void _0024cBc(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			if (m_config.CompleteCondList.get_Item(i).CondType == MissionCompleteCondType.MissionCompleteCondType_GetFootprint)
			{
				int footprint = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1.m_p2).Footprint;
				if (footprint > 0)
				{
					_0024mcc(i, footprint);
				}
			}
		}
	}

	private void _0024CBc(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ShilipoGameLevel && _1.m_p1 >= missionCompleteCondInfo.P1)
			{
				_0024Mcc(i, 1);
			}
		}
	}

	private void _0024dBc(ObjectGameEvent _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ShilipoGameCompletedNum)
			{
				_0024mcc(i, 1);
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_KillShilipoGameBuffMonster)
			{
				Dictionary<int, int> dictionary = _1._0024Bhb<Dictionary<int, int>>(0);
				if (dictionary == null)
				{
					continue;
				}
				foreach (KeyValuePair<int, int> item in dictionary)
				{
					ConfigDataXianJianGameEnemyInfo configDataXianJianGameEnemyInfo = ConfigDataLoader.Instance.GetConfigDataXianJianGameEnemyInfo(item.Key);
					if (configDataXianJianGameEnemyInfo.XianJianKilledEffectType == XianJianKilledEffectType.XianJianKilledEffectType_Buff_A || configDataXianJianGameEnemyInfo.XianJianKilledEffectType == XianJianKilledEffectType.XianJianKilledEffectType_Buff_B || configDataXianJianGameEnemyInfo.XianJianKilledEffectType == XianJianKilledEffectType.XianJianKilledEffectType_Buff_C || configDataXianJianGameEnemyInfo.XianJianKilledEffectType == XianJianKilledEffectType.XianJianKilledEffectType_Buff_D)
					{
						_0024mcc(i, item.Value);
					}
				}
			}
			else
			{
				if (missionCompleteCondInfo.CondType != MissionCompleteCondType.MissionCompleteCondType_KillShilipoGameMonster)
				{
					continue;
				}
				Dictionary<int, int> dictionary2 = _1._0024Bhb<Dictionary<int, int>>(0);
				if (dictionary2 == null)
				{
					continue;
				}
				foreach (KeyValuePair<int, int> item2 in dictionary2)
				{
					if (item2.Key == missionCompleteCondInfo.P1)
					{
						_0024mcc(i, item2.Value);
					}
				}
			}
		}
	}

	private void _0024DBc(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_ShilipoGameHighestKillNum && _1.m_p1 >= missionCompleteCondInfo.P1)
			{
				_0024Mcc(i, 1);
			}
		}
	}

	private void _0024eBc(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteClimbTowerEvent && _1.m_p1 == missionCompleteCondInfo.P1 && _1.m_p2 == missionCompleteCondInfo.P2)
			{
				_0024Mcc(i, 1);
			}
		}
	}

	private void _0024EBc(ObjectGameEvent _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_FinishClimbTower)
			{
				int num = _1._0024Bhb<int>(0);
				bool flag = _1._0024Bhb<List<int>>(1)?.Contains(missionCompleteCondInfo.P2) ?? false;
				if ((num == missionCompleteCondInfo.P1) & flag)
				{
					_0024Mcc(i, 1);
				}
			}
		}
	}

	private void _0024fBc(GameEventDefault _1)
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
					_0024Mcc(i, 1);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateEventTimes:
				if (p2 == missionCompleteCondInfo.P1)
				{
					_0024mcc(i, 1);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateEventTimesSpecificType:
				if (configDataTearlessGateEventInfo.EventType == (TearlessGateEventType)missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P3 == 0 || configDataTearlessGateEventInfo.SourceType == (TearlessGateEventSourceType)missionCompleteCondInfo.P3))
				{
					_0024mcc(i, 1);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateBattleEventTimes:
				if (configDataTearlessGateEventInfo.BattleEventInfo != null && configDataTearlessGateEventInfo.BattleEventInfo.MonsterType == (TearlessGateMonsterType)missionCompleteCondInfo.P1)
				{
					_0024mcc(i, 1);
				}
				break;
			}
		}
	}

	private void _0024FBc(GameEventDefault _1)
	{
		int p = _1.m_p2;
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyCompleteEvent && p == missionCompleteCondInfo.P1)
			{
				_0024mcc(i, 1);
			}
		}
	}

	private void _0024gBc(EnumableGameEvent _1)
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
				_0024Mcc(i, 1);
			}
			else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateLevelTimesWithFabao && _1.m_p2 == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P3 == 0 || _1.m_param.Contains(missionCompleteCondInfo.P3)))
			{
				_0024mcc(i, 1);
			}
		}
	}

	private void _0024GBc(EnumableGameEvent _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyThroughLayer && _1.m_p2 >= missionCompleteCondInfo.P2 && _1.m_param.Contains(missionCompleteCondInfo.P1))
			{
				_0024mcc(i, 1);
			}
		}
	}

	private void _0024hBc(GameEventDefault _1)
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
				_0024mcc(i, 1);
			}
		}
	}

	private void _0024HBc(EnumableGameEvent _1)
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
				_0024mcc(i, 1);
			}
		}
	}

	private void _0024iBc(EnumableGameEvent _1)
	{
		int p = _1.m_p2;
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			int p2 = missionCompleteCondInfo.P1;
			int p3 = missionCompleteCondInfo.P3;
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyUseItemCount && _1.m_param.Contains(p2) && ConfigDataLoader.Instance.GetConfigDataTearlessGateItemGroupInfo(p3).Items.Contains(p))
			{
				_0024mcc(i, 1);
			}
		}
	}

	private void _0024IBc(GameEventDefault _1)
	{
		int p = _1.m_p2;
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyUseFaBaoCount && missionCompleteCondInfo.P1 == p)
			{
				_0024mcc(i, 1);
			}
		}
	}

	private void _0024jBc(GameEventDefault _1)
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
				_0024mcc(i, _1.m_p3);
			}
		}
	}

	private void _0024JBc(ObjectGameEvent _1)
	{
		if (_1 == null)
		{
			return;
		}
		int num = _1._0024Bhb<int>(0);
		int num2 = _1._0024Bhb<int>(1);
		List<int> list = _1._0024Bhb<List<int>>(2);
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
						_0024Mcc(i, 1);
					}
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_JoinFishLevel:
				if (num == missionCompleteCondInfo.P1)
				{
					_0024Mcc(i, 1);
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
					_0024mcc(i, num3);
				}
				break;
			}
			case MissionCompleteCondType.MissionCompleteCondType_AccCatchFishCount:
				_0024mcc(i, list.Count);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FishLevelCompleteScore:
				if (num == missionCompleteCondInfo.P1 && num2 >= missionCompleteCondInfo.P2)
				{
					_0024Mcc(i, 1);
				}
				break;
			}
		}
	}

	private void _0024kBc(ObjectGameEvent _1)
	{
		int num = _1._0024Bhb<int>(0);
		int num2 = _1._0024Bhb<int>(1);
		_1._0024Bhb<int>(2);
		int num3 = _1._0024Bhb<int>(3);
		int num4 = _1._0024Bhb<int>(4);
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			switch (missionCompleteCondInfo.CondType)
			{
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonSingleGameReachScore:
				if (num == missionCompleteCondInfo.P1)
				{
					int num7 = _0024pcc(i);
					if (num2 > num7)
					{
						_0024Mcc(i, num2);
					}
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonSingleGameCompleteBonusOrder:
				if (num == missionCompleteCondInfo.P1)
				{
					int num6 = _0024pcc(i);
					if (num4 > num6)
					{
						_0024Mcc(i, num4);
					}
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonSingleGameCompleteOrder:
				if (num == missionCompleteCondInfo.P1)
				{
					int num5 = _0024pcc(i);
					if (num3 > num5)
					{
						_0024Mcc(i, num3);
					}
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccRefineDemonCompleteOrder:
				if (num == missionCompleteCondInfo.P1)
				{
					_0024mcc(i, num3);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccRefineDemonCompleteBonusOrder:
				if (num == missionCompleteCondInfo.P1)
				{
					_0024mcc(i, num4);
				}
				break;
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonFinishTimes:
				if (num == missionCompleteCondInfo.P1)
				{
					_0024mcc(i, 1);
				}
				break;
			}
		}
	}

	private int _0024KBc(MissionCompleteCondInfo _1)
	{
		List<BagItem> list = new List<BagItem>();
		if (_1.P2 == -1)
		{
			foreach (BagItem item in m_gamePlayerEnvBase._0024uxD((BagItem bagItem) => bagItem.ItemConfig.ItemType == ItemType.ItemType_EnchantmentScroll))
			{
				if (!list.Exists((BagItem bagItem) => bagItem.ItemConfig.ID == item.ItemConfig.ID))
				{
					list.Add(item);
				}
			}
			return list.Count;
		}
		Rarity needRarity = (Rarity)_1.P2;
		foreach (BagItem item2 in m_gamePlayerEnvBase._0024uxD((BagItem bagItem) => bagItem.ItemConfig.Rarity == needRarity && bagItem.ItemConfig.ItemType == ItemType.ItemType_EnchantmentScroll))
		{
			if (!list.Exists((BagItem bagItem) => bagItem.ItemConfig.ID == item2.ItemConfig.ID))
			{
				list.Add(item2);
			}
		}
		return Enumerable.Count(list);
	}

	private void _0024lBc(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_HomeCookingUnlockSpecialFood)
			{
				_0024LBc(missionCompleteCondInfo, i, _1);
				break;
			}
		}
	}

	private void _0024LBc(MissionCompleteCondInfo _1, int _1, GameEventDefault _1)
	{
		int p = _1.m_p1;
		bool flag = _1.m_p5 == 1;
		if ((_1.P1 == p) & flag)
		{
			_0024mcc(_1, 1);
		}
	}

	private void _0024mBc(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			if (m_config.CompleteCondList.get_Item(i).CondType == MissionCompleteCondType.MissionCompleteCondType_CharacterHomeAchievementCompletedCount)
			{
				_0024mcc(i, 1);
				break;
			}
		}
	}

	private void _0024MBc(ObjectGameEvent _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			switch (missionCompleteCondInfo.CondType)
			{
			case MissionCompleteCondType.MissionCompleteCondType_MakeMoneyGameLevel:
				_0024pBc(_1, i);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_MakeMoneyGameCompletedCount:
				_0024mcc(i, 1);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_MakeMoneyGameHighestScore:
				_0024OBc(_1, missionCompleteCondInfo, i);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_KillMakeMoneyGameMonsterSignalGame:
				_0024oBc(_1, missionCompleteCondInfo, i);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_KillMakeMoneyGameMonsterAllGame:
				_0024NBc(_1, missionCompleteCondInfo, i);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_NotKillMakeMoneyGameMonster:
				_0024nBc(_1, missionCompleteCondInfo, i);
				break;
			}
		}
	}

	private void _0024nBc(ObjectGameEvent _1, MissionCompleteCondInfo _1, int _1)
	{
		if (!_1._0024Bhb<Dictionary<int, int>>(2).ContainsKey(_1.P1))
		{
			_0024mcc(_1, 1);
		}
	}

	private void _0024NBc(ObjectGameEvent _1, MissionCompleteCondInfo _1, int _1)
	{
		Dictionary<int, int> dictionary = _1._0024Bhb<Dictionary<int, int>>(2);
		if (dictionary.ContainsKey(_1.P1))
		{
			_0024mcc(_1, dictionary.get_Item(_1.P1));
		}
	}

	private void _0024oBc(ObjectGameEvent _1, MissionCompleteCondInfo _1, int _1)
	{
		Dictionary<int, int> dictionary = _1._0024Bhb<Dictionary<int, int>>(2);
		if (dictionary.ContainsKey(_1.P1) && dictionary.get_Item(_1.P1) >= _1.P2)
		{
			_0024mcc(_1, 1);
		}
	}

	private void _0024OBc(ObjectGameEvent _1, MissionCompleteCondInfo _1, int _1)
	{
		if (_1._0024Bhb<int>(1) >= _1.P1)
		{
			_0024mcc(_1, 1);
		}
	}

	private void _0024pBc(ObjectGameEvent _1, int _1)
	{
		int num = _1._0024Bhb<int>(0);
		if (num > 0)
		{
			_0024mcc(_1, num);
		}
	}

	private void _0024PBc(ObjectGameEvent _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			switch (missionCompleteCondInfo.CondType)
			{
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceCount:
				_0024mcc(i, 1);
				return;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceSong:
				_0024RBc(_1, missionCompleteCondInfo, i);
				return;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceAllSongAllMode:
				_0024qBc(_1, i);
				return;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceSongMoreThanBatterCount:
				_0024rBc(_1, missionCompleteCondInfo, i);
				return;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceSongMoreThanBlowCount:
				_0024QBc(_1, missionCompleteCondInfo, i);
				return;
			}
		}
	}

	private void _0024qBc(ObjectGameEvent _1, int _1)
	{
		if (_1._0024Bhb<bool>(4))
		{
			_0024mcc(_1, 1);
		}
	}

	private void _0024QBc(ObjectGameEvent _1, MissionCompleteCondInfo _1, int _1)
	{
		int num = _1._0024Bhb<int>(0);
		int num2 = _1._0024Bhb<int>(3);
		if (num == _1.P1 && num2 >= _1.P2)
		{
			_0024mcc(_1, 1);
		}
	}

	private void _0024rBc(ObjectGameEvent _1, MissionCompleteCondInfo _1, int _1)
	{
		int num = _1._0024Bhb<int>(0);
		int num2 = _1._0024Bhb<int>(2);
		if (num == _1.P1 && num2 >= _1.P2)
		{
			_0024mcc(_1, 1);
		}
	}

	private void _0024RBc(ObjectGameEvent _1, MissionCompleteCondInfo _1, int _1)
	{
		int num = _1._0024Bhb<int>(0);
		int num2 = _1._0024Bhb<int>(1);
		if (_1.P1 == num && _1.P2 <= num2)
		{
			_0024mcc(_1, 1);
		}
	}

	protected int _0024sBc()
	{
		foreach (int playerDailyMissionCompleteTask in ConfigDataLoader.Instance.GetPlayerDailyMissionCompleteTaskList())
		{
			if (m_gamePlayerEnvBase._0024SxD(playerDailyMissionCompleteTask, out var _) && !m_gamePlayerEnvBase._0024rxD(playerDailyMissionCompleteTask) && !m_gamePlayerEnvBase._0024sxD(playerDailyMissionCompleteTask))
			{
				return 0;
			}
		}
		return 1;
	}

	protected bool _0024SBc()
	{
		if (!MissionHelper._0024Qjb(_0024RHe().MissionType))
		{
			return false;
		}
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			if (!_0024Occ(i))
			{
				return true;
			}
		}
		return false;
	}

	protected int _0024tBc(int _1)
	{
		ConfigDataMissionSetInfo configDataMissionSetInfo = ConfigDataLoader.Instance.GetConfigDataMissionSetInfo(_1);
		if (configDataMissionSetInfo == null || configDataMissionSetInfo.MissionList.Count == 0)
		{
			return 0;
		}
		foreach (int mission in configDataMissionSetInfo.MissionList)
		{
			if (!m_gamePlayerEnvBase._0024rxD(mission) && !m_gamePlayerEnvBase._0024sxD(mission))
			{
				return 0;
			}
		}
		return 1;
	}

	protected void _0024TBc(ObjectGameEvent _1)
	{
		MusicGameSongPlayResult musicGameSongPlayResult = _1._0024Bhb<MusicGameSongPlayResult>(0);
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
				_0024Mcc(i, 1);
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
						_0024Mcc(i, 1);
					}
				}
				else
				{
					DebugUtility._0024rdb("Invalid mission CompletedHomeMusicGameSong extend, missionId={0} extendId={1}", _0024SHe(), missionCompleteCondInfo.P2);
				}
			}
		}
	}

	private void _0024uBc(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_FinishBossChallengeExNum && _1.m_p1 != 0 && missionCompleteCondInfo.P1 == _1.m_p2)
		{
			_0024mcc(num, 1);
		}
	}

	private void _0024UBc(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteUnrealSeaSection && missionCompleteCondInfo.P1 == _1.m_p1)
		{
			_0024Mcc(num, 1);
		}
	}

	protected void _0024vBc(GameEventDefault _1)
	{
		if (m_config.CompleteCondList.get_Item(0).CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteHomeTravelTimes)
		{
			_0024mcc(0, 1);
		}
	}

	protected void _0024VBc(GameEventDefault _1)
	{
		if (m_config.CompleteCondList.get_Item(0).CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteAbyssChallengeBattleTimes)
		{
			_0024mcc(0, 1);
		}
	}

	protected void _0024wBc(GameEventDefault _1)
	{
		if (m_config.CompleteCondList.get_Item(0).CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteAbyssChallengeBattleTimes)
		{
			_0024mcc(0, 1);
		}
	}

	protected void _0024WBc(GameEventDefault _1)
	{
		if (m_config.CompleteCondList.get_Item(0).CondType == MissionCompleteCondType.MissionCompleteCondType_AbysslChallengeNewSweepFinish)
		{
			_0024mcc(0, 1);
		}
	}

	private void _0024xBc(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueChallengeTimes && (missionCompleteCondInfo.P1 == -1 || missionCompleteCondInfo.P1 == _1.m_p1))
		{
			_0024mcc(num, 1);
		}
	}

	private void _0024XBc(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteSwordCompetitionPointTimes && (missionCompleteCondInfo.P1 == -1 || missionCompleteCondInfo.P1 == _1.m_p1))
		{
			_0024mcc(num, 1);
		}
	}

	protected void _0024yBc(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SBSectForceHighestScore)
			{
				int num = Math.Min(_1.m_p1, missionCompleteCondInfo.P1);
				int num2 = _0024pcc(i);
				if (num > num2)
				{
					_0024Mcc(i, num);
				}
			}
		}
	}

	protected void _0024YBc(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SBSectKillSpecialOrganCount && missionCompleteCondInfo.P2 == _1.m_p1)
			{
				_0024mcc(i, _1.m_p2);
			}
		}
	}

	protected void _0024zBc(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SBSectEmbattleCount && (missionCompleteCondInfo.P2 == 0 || _1.m_p1 == missionCompleteCondInfo.P2))
			{
				_0024mcc(i, 1);
			}
		}
	}

	protected void _0024ZBc(ObjectGameEvent _1)
	{
		foreach (SBSectChallengeReportCityInfo cityReport in _1._0024Bhb<SBSectChallengeReportInfo>(0).CityReports)
		{
			_ = cityReport;
		}
	}

	protected void _0024acc(GameEventDefault _1)
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SBSectWinWithEnemyAlive && _1.m_p1 >= missionCompleteCondInfo.P2)
			{
				_0024mcc(i, 1);
			}
		}
	}

	protected bool _0024Acc(int _1, int _1, int _1, List<int> _1 = null, int _1 = 0)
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

	protected void _0024bcc(ObjectGameEvent _1)
	{
		_1._0024Bhb<int>(0);
		BattleStatisticsInfo battleStatisticsInfo = _1._0024Bhb<BattleStatisticsInfo>(1);
		BattleRecord battleRecord = _1._0024Bhb<BattleRecord>(2);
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
			_0024mcc(0, num9);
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
			if (!battleStatisticsInfo.SouShenCardStats.TryGetValue(m_gamePlayerEnvBase._0024ojD(), out var value3))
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
			if (PropertyCompare._0024Mf(p8, num8, p7))
			{
				_0024mcc(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleRefinerLeftHpPercentCheck:
		{
			bool flag2 = missionCompleteCondInfo.P1 == 0;
			PropertyCompare.CompareOperator p15 = (PropertyCompare.CompareOperator)missionCompleteCondInfo.P2;
			int p16 = missionCompleteCondInfo.P3;
			string text2 = null;
			text2 = ((!flag2) ? "0" : m_gamePlayerEnvBase._0024ojD());
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(text2, out var value8))
			{
				int monsterRefinerHpPercent = value8.MonsterRefinerHpPercent;
				if (PropertyCompare._0024Mf(p15, monsterRefinerHpPercent, p16))
				{
					_0024mcc(0, 1);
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
			text = ((!flag) ? "0" : m_gamePlayerEnvBase._0024ojD());
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(text, out var value2))
			{
				int remainLibCardCount = value2.RemainLibCardCount;
				if (PropertyCompare._0024Mf(p5, remainLibCardCount, p6))
				{
					_0024mcc(0, 1);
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
			text5 = ((!flag6) ? "0" : m_gamePlayerEnvBase._0024ojD());
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(text5, out var cardStatistics) && battleStatisticsInfo.PlayerStatisticsInfos.TryGetValue(text5, out var value16))
			{
				CharacterBattleStatistics characterBattleStatistics = value16.ChacterBattleStatisticsInfos.Find((CharacterBattleStatistics characterBattleStatistics2) => characterBattleStatistics2.CharId == cardStatistics.MonsterRefinerCharId && characterBattleStatistics2.MasterCharId == 0);
				int num12 = 0;
				if (characterBattleStatistics != null)
				{
					num12 = characterBattleStatistics.BeDamaged;
				}
				if (PropertyCompare._0024Mf(p28, num12, p29))
				{
					_0024mcc(0, 1);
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
			text3 = ((!flag3) ? "0" : m_gamePlayerEnvBase._0024ojD());
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(text3, out var value10) && value10.TeammateAccBuffTotalLayerMap.TryGetValue(p18, out var value11) && value11 >= p19)
			{
				_0024mcc(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleSummonerSameTime:
		{
			int p17 = missionCompleteCondInfo.P1;
			string key4 = m_gamePlayerEnvBase._0024ojD();
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(key4, out var value9) && value9.MaxSummonActorExistCount >= p17)
			{
				_0024mcc(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleRefinerKilledBy:
		{
			bool flag4 = missionCompleteCondInfo.P1 == 0;
			int p21 = missionCompleteCondInfo.P2;
			int p22 = missionCompleteCondInfo.P3;
			string text4 = null;
			text4 = ((!flag4) ? "0" : m_gamePlayerEnvBase._0024ojD());
			if (!battleStatisticsInfo.SouShenCardStats.TryGetValue(text4, out var value13) || value13.MonsterRefinerKillSourceInfo == null)
			{
				break;
			}
			switch (p21)
			{
			case 1:
				if (value13.MonsterRefinerKillSourceInfo.m_srcType == DamageSourceType.Buff && value13.MonsterRefinerKillSourceInfo.m_srcParam1 == p22)
				{
					_0024mcc(0, 1);
				}
				break;
			case 2:
				if (value13.MonsterRefinerKillSourceInfo.m_srcType == DamageSourceType.Skill && value13.MonsterRefinerKillSourceInfo.m_srcParam1 == p22)
				{
					_0024mcc(0, 1);
				}
				break;
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleAbsoluteDamageCause:
		{
			int p11 = missionCompleteCondInfo.P1;
			string key2 = m_gamePlayerEnvBase._0024ojD();
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(key2, out var value5) && (int)((value5.TotalAbsoluteDamage > int.MaxValue) ? int.MaxValue : value5.TotalAbsoluteDamage) >= p11)
			{
				_0024mcc(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleHealCause:
		{
			int p20 = missionCompleteCondInfo.P1;
			string key5 = m_gamePlayerEnvBase._0024ojD();
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(key5, out var value12) && (int)((value12.TotalHeal > int.MaxValue) ? int.MaxValue : value12.TotalHeal) >= p20)
			{
				_0024mcc(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleCauseDamageTotal:
		{
			int p30 = missionCompleteCondInfo.P1;
			int p31 = missionCompleteCondInfo.P2;
			int p32 = missionCompleteCondInfo.P3;
			string key7 = m_gamePlayerEnvBase._0024ojD();
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(key7, out var value17) && p31 == 2 && value17.SkillId2Damage.TryGetValue(p32, out var value18) && value18 >= p30)
			{
				_0024mcc(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleCoDefendTriggerNum:
		{
			int p33 = missionCompleteCondInfo.P1;
			string key8 = m_gamePlayerEnvBase._0024ojD();
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(key8, out var value19) && value19.CoDefendTriggerTimes >= p33)
			{
				_0024mcc(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattlePlaceFacilityCount:
		{
			int p14 = missionCompleteCondInfo.P1;
			string key3 = m_gamePlayerEnvBase._0024ojD();
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(key3, out var value7) && value7.PlaceFacilityCount >= p14)
			{
				_0024mcc(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleGuardTriggerNum:
		{
			int p10 = missionCompleteCondInfo.P1;
			string key = m_gamePlayerEnvBase._0024ojD();
			if (battleStatisticsInfo.SouShenCardStats.TryGetValue(key, out var value4) && value4.GuardAttackTriggerTimesOneTurn >= p10)
			{
				_0024mcc(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleUseCardCountAcc:
		{
			if (!battleStatisticsInfo.SouShenCardStats.TryGetValue(m_gamePlayerEnvBase._0024ojD(), out var value14))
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
				_0024mcc(0, num10);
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
			string key6 = m_gamePlayerEnvBase._0024ojD();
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
				_0024mcc(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_SoushenBattleWithCardGroup:
		{
			PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = battleRecord.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2) => playerTeamBattleFormationInfo2.m_playerCtxKey == m_gamePlayerEnvBase._0024ojD());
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
					int num2 = value._0024DLb() * 100;
					if (_0024Acc(value.Id, p3, p4, null, num2))
					{
						num++;
					}
				}
			}
			if (p2 == 0 || p2 == 2)
			{
				foreach (KeyValuePair<int, int> monsterCardId in playerTeamBattleFormationInfo.m_cardGroupInfo.MonsterCardIds)
				{
					if (_0024Acc(monsterCardId.Key, p3, p4))
					{
						num += monsterCardId.Value;
					}
				}
			}
			if (p2 == 0 || p2 == 3)
			{
				foreach (KeyValuePair<int, int> spellCardId in playerTeamBattleFormationInfo.m_cardGroupInfo.SpellCardIds)
				{
					if (_0024Acc(spellCardId.Key, p3, p4))
					{
						num += spellCardId.Value;
					}
				}
			}
			if (num > p)
			{
				_0024mcc(0, 1);
			}
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_XiyouBattleUseCardTimes:
			_0024dcc(_1);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_XiyouBattleMillingCount:
			_0024Dcc(_1);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_XiyouBattleUseCardInTurn:
			_0024ecc(_1);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuBattleRate:
			_0024ccc(_1);
			break;
		}
	}

	private BattleResultSixXuanXuExtraInfo _0024Bcc(ObjectGameEvent _1)
	{
		if (_1._0024Chb() < 4)
		{
			return null;
		}
		BattleResultExtraInfo battleResultExtraInfo = _1._0024Bhb<BattleResultExtraInfo>(3);
		if (battleResultExtraInfo == null || battleResultExtraInfo._0024ihd() != BattleResultExtraInfoType.SixXuanXu)
		{
			return null;
		}
		return battleResultExtraInfo as BattleResultSixXuanXuExtraInfo;
	}

	private void _0024ccc(ObjectGameEvent _1)
	{
		BattleResultSixXuanXuExtraInfo battleResultSixXuanXuExtraInfo = _0024Bcc(_1);
		if (battleResultSixXuanXuExtraInfo != null)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
			if (battleResultSixXuanXuExtraInfo.EntryId == missionCompleteCondInfo.P2 && battleResultSixXuanXuExtraInfo.MaxBattleRate >= missionCompleteCondInfo.P1)
			{
				_0024Mcc(0, 1);
			}
		}
	}

	private BattleResultXiyouExtraInfo _0024Ccc(ObjectGameEvent _1)
	{
		if (_1._0024Chb() < 4)
		{
			return null;
		}
		BattleResultExtraInfo battleResultExtraInfo = _1._0024Bhb<BattleResultExtraInfo>(3);
		if (battleResultExtraInfo == null || battleResultExtraInfo._0024ihd() != BattleResultExtraInfoType.Xiyou)
		{
			return null;
		}
		return battleResultExtraInfo as BattleResultXiyouExtraInfo;
	}

	private void _0024dcc(ObjectGameEvent _1)
	{
		BattleResultXiyouExtraInfo battleResultXiyouExtraInfo = _0024Ccc(_1);
		if (battleResultXiyouExtraInfo == null)
		{
			return;
		}
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
		if (battleResultXiyouExtraInfo.GameConfId != missionCompleteCondInfo.P1 || (missionCompleteCondInfo.P4 != -1 && battleResultXiyouExtraInfo.DifficultyLevel < missionCompleteCondInfo.P4))
		{
			return;
		}
		BattleStatisticsInfo battleStatisticsInfo = _1._0024Bhb<BattleStatisticsInfo>(1);
		string key = m_gamePlayerEnvBase._0024ojD();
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
			_0024mcc(0, 1);
		}
	}

	private void _0024Dcc(ObjectGameEvent _1)
	{
		BattleResultXiyouExtraInfo battleResultXiyouExtraInfo = _0024Ccc(_1);
		if (battleResultXiyouExtraInfo == null)
		{
			return;
		}
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
		if (battleResultXiyouExtraInfo.GameConfId != missionCompleteCondInfo.P1 || (missionCompleteCondInfo.P3 != -1 && battleResultXiyouExtraInfo.DifficultyLevel < missionCompleteCondInfo.P3))
		{
			return;
		}
		BattleStatisticsInfo battleStatisticsInfo = _1._0024Bhb<BattleStatisticsInfo>(1);
		string key = m_gamePlayerEnvBase._0024ojD();
		if (battleStatisticsInfo.SouShenCardStats.TryGetValue(key, out var value))
		{
			int p = missionCompleteCondInfo.P2;
			if (value.MillingCardCount >= p)
			{
				_0024mcc(0, 1);
			}
		}
	}

	private void _0024ecc(ObjectGameEvent _1)
	{
		BattleResultXiyouExtraInfo battleResultXiyouExtraInfo = _0024Ccc(_1);
		if (battleResultXiyouExtraInfo == null)
		{
			return;
		}
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
		if (battleResultXiyouExtraInfo.GameConfId != missionCompleteCondInfo.P1 || (missionCompleteCondInfo.P4 != -1 && battleResultXiyouExtraInfo.DifficultyLevel < missionCompleteCondInfo.P4))
		{
			return;
		}
		BattleStatisticsInfo battleStatisticsInfo = _1._0024Bhb<BattleStatisticsInfo>(1);
		string key = m_gamePlayerEnvBase._0024ojD();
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
				_0024mcc(0, 1);
				break;
			}
		}
	}

	protected void _0024Ecc(ObjectGameEvent _1)
	{
		int num = _1._0024Bhb<int>(0);
		bool flag = _1._0024Bhb<int>(2) > 0;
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
			_0024mcc(0, 1);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_SouShenGuildBattle:
			if (flag && _1._0024Bhb<int>(3) == 2 && (missionCompleteCondInfo.P2 == -1 || missionCompleteCondInfo.P2 == _1._0024Bhb<int>(4)))
			{
				_0024mcc(0, 1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_SouShenBossBattle:
			if (flag && _1._0024Bhb<int>(3) == 1 && (missionCompleteCondInfo.P2 == -1 || missionCompleteCondInfo.P2 == _1._0024Bhb<int>(4)))
			{
				_0024mcc(0, 1);
			}
			break;
		}
	}

	protected void _0024fcc(GameEventDefault _1)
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
					DebugUtility._0024qdb("LBGamePlayerProcessingMissionBase::OnSouShenGetOriginalCard, param error.");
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
			if (configDataSouShenCardInfo != null && (num == 0 || configDataSouShenCardInfo.CardType == (SouShenCardType)num) && _0024Acc(p, num2, num3, list) && (p4 == 0 || p3 == p4))
			{
				_0024mcc(0, p2);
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
					DebugUtility._0024qdb("LBGamePlayerProcessingMissionBase::OnSouShenGetOriginalCard, param error.");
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
				_0024mcc(0, p2);
			}
		}
	}

	protected void _0024Fcc(GameEventDefault _1)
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
				_0024mcc(0, 1);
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
				DebugUtility._0024rdb("mission config error, missionId={0} type:{1}", _0024SHe(), missionCompleteCondInfo.CondType);
				return;
			}
			ConfigDataMissionCompleteCondExtendParamInfo configDataMissionCompleteCondExtendParamInfo = ConfigDataLoader.Instance.GetConfigDataMissionCompleteCondExtendParamInfo(p6);
			if (configDataMissionCompleteCondExtendParamInfo == null)
			{
				DebugUtility._0024rdb("mission config error, missionId={0} type:{1}", _0024SHe(), missionCompleteCondInfo.CondType);
			}
			else if (configDataMissionCompleteCondExtendParamInfo.ExtendListParam.Contains(p))
			{
				_0024mcc(0, 1);
			}
		}
	}

	protected void _0024gcc(GameEventDefault _1)
	{
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SouShenPVPBattle && (missionCompleteCondInfo.P2 == -1 || missionCompleteCondInfo.P2 == _1.m_p1))
		{
			_0024mcc(0, 1);
		}
	}

	private void _0024Gcc(GameEventDefault _1)
	{
		int num = 0;
		if (m_config.CompleteCondList.get_Item(num).CondType == MissionCompleteCondType.MissionCompleteCondType_GainDailyMissionScore)
		{
			_0024mcc(num, _1.m_p1);
		}
	}

	private void _0024hcc(GameEventDefault _1)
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
					_0024mcc(num, 1);
				}
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_OpenXiyouCardPack2 && p == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P3 == -1 || p2 >= missionCompleteCondInfo.P3))
		{
			_0024mcc(num, 1);
		}
	}

	private void _0024Hcc(GameEventDefault _1)
	{
		int num = 0;
		if (m_config.CompleteCondList.get_Item(num).CondType == MissionCompleteCondType.MissionCompleteCondType_StudyXiyouFaculty)
		{
			_0024mcc(num, 1);
		}
	}

	private void _0024icc(GameEventDefault _1)
	{
		int p = _1.m_p1;
		int p2 = _1.m_p2;
		int p3 = _1.m_p3;
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_UseXiyouGold && p == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P3 == -1 || p2 >= missionCompleteCondInfo.P3))
		{
			_0024mcc(num, p3);
		}
	}

	private void _0024Icc(GameEventDefault _1)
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
				_0024Mcc(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteXiyouEvent2 && p == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P2 == -1 || missionCompleteCondInfo.P2 == p3) && (missionCompleteCondInfo.P3 == -1 || p2 >= missionCompleteCondInfo.P3))
		{
			_0024mcc(num, 1);
		}
	}

	private void _0024jcc(ObjectGameEvent _1)
	{
		int num = _1._0024Bhb<int>(0);
		int num2 = _1._0024Bhb<int>(1);
		bool flag = _1._0024Bhb<bool>(8);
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
			int num5 = _1._0024Bhb<int>(2);
			if (missionCompleteCondInfo.P2 == -1 || num5 == missionCompleteCondInfo.P2)
			{
				int num6 = _1._0024Bhb<int>(3);
				if (missionCompleteCondInfo.P4 == -1 || num6 >= missionCompleteCondInfo.P4)
				{
					_0024Mcc(num3, 1);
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
			HashSet<int> hashSet = _1._0024Bhb<HashSet<int>>(4);
			foreach (int item in configDataMissionCompleteCondExtendParamInfo.ExtendListParam)
			{
				if (!hashSet.Contains(item))
				{
					return;
				}
			}
			_0024Mcc(num3, 1);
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
			Dictionary<int, int> dictionary = _1._0024Bhb<Dictionary<int, int>>(7);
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
			_0024Mcc(num3, 1);
			break;
		}
		case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGameLimitCardCount:
			if (flag && num == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P3 == -1 || num2 >= missionCompleteCondInfo.P3) && _1._0024Bhb<int>(5) <= missionCompleteCondInfo.P2)
			{
				_0024Mcc(num3, 1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGameLimitRelicCount:
			if (flag && num == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P3 == -1 || num2 >= missionCompleteCondInfo.P3) && _1._0024Bhb<int>(6) <= missionCompleteCondInfo.P2)
			{
				_0024Mcc(num3, 1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGame2:
			if (flag && num == missionCompleteCondInfo.P1 && (missionCompleteCondInfo.P2 == -1 || num2 >= missionCompleteCondInfo.P2))
			{
				int num4 = _1._0024Bhb<int>(9);
				if (missionCompleteCondInfo.P4 == -1 || num4 == missionCompleteCondInfo.P4)
				{
					_0024mcc(num3, 1);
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

	private void _0024Jcc(GameEventDefault _1)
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
				_0024Mcc(num, 1);
			}
		}
	}

	private void _0024kcc(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_XiyouBossBattle && (missionCompleteCondInfo.P2 == -1 || missionCompleteCondInfo.P2 == _1.m_p1))
		{
			_0024mcc(num, 1);
		}
	}

	private void _0024Kcc(GameEventDefault _1)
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
				_0024mcc(num, 1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringFinishSpecifiedLevelAndScore:
			if ((missionCompleteCondInfo.P1 == -1 || p == missionCompleteCondInfo.P1) && p2 >= missionCompleteCondInfo.P2)
			{
				_0024Mcc(num, 1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringFinishSpecifiedLevelAndWishCount:
			if ((missionCompleteCondInfo.P1 == -1 || p == missionCompleteCondInfo.P1) && p3 >= missionCompleteCondInfo.P2)
			{
				_0024Mcc(num, 1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringTotalCollectFeeling:
			if (p4 > 0)
			{
				_0024mcc(num, p4);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringTotalFinishWishCount:
			if (p3 > 0)
			{
				_0024mcc(num, p3);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringGetFeelingRoleNums:
		case MissionCompleteCondType.MissionCompleteCondType_HotSpringGetFeelingSpecifiedRole:
			break;
		}
	}

	private void _0024lcc(GameEventDefault _1)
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
			_0024mcc(num, 1);
		}
	}

	protected void _0024Lcc(GameEventIdDefine _1)
	{
		if (_0024Xnb == GameEventIdDefine.None)
		{
			_0024Xnb = _1;
			return;
		}
		if (_0024ynb == null)
		{
			_0024ynb = new List<GameEventIdDefine>();
		}
		_0024ynb.AddUnique(_1);
	}

	protected void _0024mcc(int _1, int _1)
	{
		if (_1 != 0)
		{
			DebugUtility._0024rdb("invalid mission, missionId={0} condIndex={1} addValue={2}", _0024SHe(), _1, _1);
		}
		else
		{
			int progress = _0024ncc().m_progress;
			progress += _1;
			m_owner._0024DHe(this, progress);
		}
	}

	protected void _0024Mcc(int _1, int _1)
	{
		if (_1 != 0)
		{
			DebugUtility._0024rdb("invalid mission, missionId={0} condIndex={1} addValue={2}", _0024SHe(), _1, _1);
		}
		else
		{
			m_owner._0024DHe(this, _1);
		}
	}

	protected ProcessingMissionInfo _0024ncc()
	{
		return m_readOnlyInfo;
	}

	public void _0024wHe()
	{
		if (!_0024tHe() && (m_config.CompleteCondList.Count <= 0 || _0024occ(0)))
		{
			m_owner._0024dHe(this);
		}
	}

	public bool _0024Ncc()
	{
		if (_0024tHe())
		{
			return true;
		}
		if (m_config.CompleteCondList.Count > 0)
		{
			m_config.CompleteCondList.get_Item(0);
			if (!_0024Occ(0))
			{
				return false;
			}
		}
		return true;
	}

	protected bool _0024occ(int _1)
	{
		return _0024pcc(_1) >= _0024Pcc(_1);
	}

	protected bool _0024Occ(int _1)
	{
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(_1);
		return missionCompleteCondInfo.CondType switch
		{
			MissionCompleteCondType.MissionCompleteCondType_TimeOut => UnnaturalTimeCalculator._0024wMb(_0024mbc()) < missionCompleteCondInfo.P1, 
			MissionCompleteCondType.MissionCompleteCondType_TimeSection => UnnaturalTimeCalculator._0024wMb(_0024mbc()) < missionCompleteCondInfo.P2, 
			_ => true, 
		};
	}

	protected int _0024pcc(int _1)
	{
		if (_1 < 0 || _1 >= m_config.CompleteCondList.Count)
		{
			DebugUtility._0024rdb("GetCompleteCondProgress, id={0} condindex={1}", _0024SHe(), _1);
			return 0;
		}
		if (_0024tHe())
		{
			return _0024Pcc(_1);
		}
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(_1);
		return _0024lbc(_1, missionCompleteCondInfo);
	}

	protected virtual void _0024xHe()
	{
	}

	protected int _0024Pcc(int _1)
	{
		return m_config._0024tjb(_1);
	}

	protected bool _0024qcc()
	{
		switch (m_config.MissionType)
		{
		case MissionType.MissionType_ShilipoGame:
			return m_gamePlayerEnvBase._0024BZD(OperationalActivityType.OperationalActivityType_ShilipoGame);
		case MissionType.MissionType_SpringFestivalPrayer:
			return m_gamePlayerEnvBase._0024BZD(OperationalActivityType.OperationalActivityType_SpringFestival);
		case MissionType.MissionType_SpringFestivalLionDance:
			return m_gamePlayerEnvBase._0024BZD(OperationalActivityType.OperationalActivityType_SpringFestivalLionDance);
		case MissionType.MissionType_SpringFestivalWordsAuspicious:
			return m_gamePlayerEnvBase._0024BZD(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious);
		case MissionType.MissionType_SpringFestivalMakeMoneyInfo:
			return m_gamePlayerEnvBase._0024BZD(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney);
		case MissionType.MissionType_BattlePassDaily:
		case MissionType.MissionType_BattlePassWeekly:
		case MissionType.MissionType_BattlePass:
		{
			if (!ConfigDataBattlePassInfo.MissionId2OperationalActivityIdDic.TryGetValue(m_config.ID, out var value2))
			{
				return false;
			}
			return m_gamePlayerEnvBase._0024cZD(value2);
		}
		case MissionType.MissionType_GuildConvene:
		{
			if (!ConfigDataGuildConveneInfo.MissionId2ActivityIdDic.TryGetValue(m_config.ID, out var value))
			{
				return false;
			}
			return m_gamePlayerEnvBase._0024cZD(value);
		}
		default:
			if (m_config.RelatedActivityId > 0)
			{
				return m_gamePlayerEnvBase._0024cZD(m_config.RelatedActivityId);
			}
			return true;
		}
	}

	protected bool _0024Qcc()
	{
		if (m_config.MissionType == MissionType.MissionType_GlobalBossChallengeEx)
		{
			return m_gamePlayerEnvBase._0024BZD(OperationalActivityType.OperationalActivityType_BossChallengeEx);
		}
		return false;
	}

	private void _0024rcc(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_FengShenDoInstructionTimes)
		{
			if (_1.m_p2 != 1)
			{
				_0024mcc(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_FengShenDynamicInstructionTimes && _1.m_p2 == 1)
		{
			_0024mcc(num, 1);
		}
	}

	private void _0024Rcc(GameEventDefault _1)
	{
		int num = 0;
		if (m_config.CompleteCondList.get_Item(num).CondType == MissionCompleteCondType.MissionCompleteCondType_FengShenPracticeNodeNum)
		{
			_0024mcc(num, 1);
		}
	}

	private void _0024scc(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_FengShenCompleteMapEvent && missionCompleteCondInfo.P1 == _1.m_p1)
		{
			_0024mcc(num, 1);
		}
	}

	private void _0024Scc(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_FengShenBattleFinish && missionCompleteCondInfo.P1 == _1.m_p1)
		{
			_0024mcc(num, 1);
		}
	}

	private void _0024tcc(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_RelicBattleComplete && m_gamePlayerEnvBase._0024Xce(missionCompleteCondInfo.P1, missionCompleteCondInfo.P2, missionCompleteCondInfo.P3) >= missionCompleteCondInfo.P4)
		{
			_0024mcc(num, 1);
		}
	}

	private void _0024Tcc(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CTriditionalStyleStatisticData)
		{
			if (m_gamePlayerEnvBase._0024yce(_1.m_p1, missionCompleteCondInfo.P1, missionCompleteCondInfo.P2, missionCompleteCondInfo.P3))
			{
				_0024mcc(num, 1);
			}
		}
		else
		{
			if (missionCompleteCondInfo.CondType != MissionCompleteCondType.MissionCompleteCondType_CTriditionalStyleLevelFinish || !m_gamePlayerEnvBase._0024zce(_1.m_p1, missionCompleteCondInfo.P1))
			{
				return;
			}
			if (missionCompleteCondInfo.P2 > 0)
			{
				if (_1.m_p3 == missionCompleteCondInfo.P2)
				{
					_0024mcc(num, 1);
				}
			}
			else
			{
				_0024mcc(num, 1);
			}
		}
	}

	private void _0024ucc(ObjectGameEvent _1)
	{
		PeakArenaBattleDataInfo peakArenaBattleDataInfo = _1._0024Bhb<PeakArenaBattleDataInfo>(0);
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
				if (peakArenaBattleDataInfo._0024yJb(PeakArenaBattleCharStatisticType.KillNum) >= missionCompleteCondInfo.P1)
				{
					_0024mcc(num, 1);
				}
			}
			else if (missionCompleteCondInfo.P2 == 2)
			{
				if (peakArenaBattleDataInfo._0024yJb(PeakArenaBattleCharStatisticType.AttackDamage) >= missionCompleteCondInfo.P1)
				{
					_0024mcc(num, 1);
				}
			}
			else if (missionCompleteCondInfo.P2 == 3)
			{
				if (peakArenaBattleDataInfo._0024yJb(PeakArenaBattleCharStatisticType.DefendDamage) >= missionCompleteCondInfo.P1)
				{
					_0024mcc(num, 1);
				}
			}
			else if (missionCompleteCondInfo.P2 == 4 && peakArenaBattleDataInfo._0024yJb(PeakArenaBattleCharStatisticType.Hp) >= missionCompleteCondInfo.P1)
			{
				_0024mcc(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_PKAchieveKillNumOneRound)
		{
			if (peakArenaBattleDataInfo.OldGrade >= missionCompleteCondInfo.P2 && peakArenaBattleDataInfo._0024yJb(PeakArenaBattleCharStatisticType.KillOneRound) >= missionCompleteCondInfo.P1)
			{
				_0024mcc(num, 1);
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
					_0024mcc(num, 1);
				}
			}
			else if (missionCompleteCondInfo.P2 == 2 && peakArenaBattleDataInfo.TurnRound > 0 && peakArenaBattleDataInfo.TurnRound <= missionCompleteCondInfo.P1)
			{
				_0024mcc(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_PKAchieveWinWhenLeftChars)
		{
			if (peakArenaBattleDataInfo.OldGrade >= missionCompleteCondInfo.P2 && peakArenaBattleDataInfo.IsWin && peakArenaBattleDataInfo.AliveChars >= missionCompleteCondInfo.P1)
			{
				_0024mcc(num, 1);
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
				int num2 = peakArenaBattleDataInfo._0024XJb(PeakArenaBattleCharStatisticType.KillNum);
				_0024mcc(num, num2);
			}
			else if (missionCompleteCondInfo.P2 == 2)
			{
				int num3 = peakArenaBattleDataInfo.CharDatas.Count - peakArenaBattleDataInfo.AliveChars;
				if (num3 > 0)
				{
					_0024mcc(num, num3);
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
					_0024mcc(num, 1);
				}
			}
			else if (missionCompleteCondInfo.P2 == 2 && !peakArenaBattleDataInfo.IsWin)
			{
				_0024mcc(num, 1);
			}
		}
	}

	private void _0024Ucc(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_JiuRuProBattleFinish && _1.m_p2 >= missionCompleteCondInfo.P1)
		{
			_0024mcc(num, 1);
		}
	}

	private void _0024vcc(GameEventDefault _1)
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
			_0024Mcc(num, _1.m_p3);
			break;
		case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuLevelPass:
			if (missionCompleteCondInfo.P1 == _1.m_p4)
			{
				_0024mcc(num, 1);
			}
			break;
		case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuBattleRate:
			break;
		}
	}

	private void _0024wcc(GameEventDefault _1)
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
				_0024Mcc(num, _0024lbc(num, missionCompleteCondInfo));
			}
		}
	}

	private void _0024Wcc(ObjectGameEvent _1)
	{
		CelebrityStoryEntryInfo celebrityStoryEntryInfo = _1._0024Bhb<CelebrityStoryEntryInfo>(0);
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
			int num3 = _0024pcc(num);
			if (num2 - num3 > 0)
			{
				_0024mcc(num, num2 - num3);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryFinishEnding)
		{
			if (curGameInfo.LastEndId == missionCompleteCondInfo.P1)
			{
				_0024mcc(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryLongLive)
		{
			if (curGameInfo.CurAge >= missionCompleteCondInfo.P1)
			{
				_0024mcc(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryFinishEvent && curGameInfo._0024iFb(missionCompleteCondInfo.P1))
		{
			_0024mcc(num, 1);
		}
	}

	private void _0024xcc(GameEventDefault _1)
	{
		int num = 0;
		if (m_config.CompleteCondList.get_Item(num).CondType == MissionCompleteCondType.MissionCompleteCondType_OldWorldClassisWeeklyCurrencyGet)
		{
			_0024mcc(num, 1);
		}
	}

	private void _0024Xcc(GameEventDefault _1)
	{
		int num = 0;
		if (m_config.CompleteCondList.get_Item(num).CondType == MissionCompleteCondType.MissionCompleteCondType_FriendGiveReputation && _1.m_p2 > 0)
		{
			_0024mcc(num, _1.m_p2);
		}
	}

	private void _0024ycc(GameEventDefault _1)
	{
		int num = 0;
		MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(num);
		if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_OldWorldClassisTreasureBoxGet)
		{
			if (_1.m_p1 == missionCompleteCondInfo.P1)
			{
				_0024mcc(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompleteMountainChapterTimes)
		{
			if (_1.m_p1 == 121)
			{
				_0024mcc(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_WayPointEventFortuitousTimes || missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_CompletedDangerFortuitousNum || missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_SpecialWayPointEventFortuitousTimes)
		{
			if (_1.m_p1 == 102)
			{
				_0024mcc(num, 1);
			}
		}
		else if (missionCompleteCondInfo.CondType == MissionCompleteCondType.MissionCompleteCondType_AccWayPointEventFortuitousTimes && _1.m_p1 == 102)
		{
			if (_0024ncc().m_progress <= 0)
			{
				int num2 = (int)m_gamePlayerEnvBase._0024MPD(StatisticalDataType.WayPointEvent, 3);
				_0024mcc(num, num2 + 1);
			}
			else
			{
				_0024mcc(num, 1);
			}
		}
	}

	private void _0024Ycc(GameEventDefault _1)
	{
		int num = 0;
		if (m_config.CompleteCondList.get_Item(num).CondType == MissionCompleteCondType.MissionCompleteCondType_DelegateGuidAssist)
		{
			_0024mcc(num, 1);
		}
	}

	private void _0024zcc(GameEventDefault _1)
	{
		int num = 0;
		if (m_config.CompleteCondList.get_Item(num).CondType == MissionCompleteCondType.MissionCompleteCondType_SimulationGameGetInComes && _1.m_p2 > 0)
		{
			_0024mcc(num, _1.m_p2);
		}
	}

	private void _0024Zcc(GameEventDefault _1)
	{
		int num = 0;
		if (m_config.CompleteCondList.get_Item(num).CondType == MissionCompleteCondType.MissionCompleteCondType_SimulationGameRecuitActors)
		{
			_0024mcc(num, 1);
		}
	}

	protected void _0024aCc()
	{
		if (m_config.CompleteCondList.Count != 0)
		{
			MissionCompleteCondInfo missionCompleteCondInfo = m_config.CompleteCondList.get_Item(0);
			switch (missionCompleteCondInfo.CondType)
			{
			case MissionCompleteCondType.MissionCompleteCondType_ConsumeCrystal:
			case MissionCompleteCondType.MissionCompleteCondType_ConsumeGold:
			case MissionCompleteCondType.MissionCompleteCondType_ConsumeCurrency:
				_0024Lcc(GameEventIdDefine.CurrencyChange);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccConsumeCrystal:
			case MissionCompleteCondType.MissionCompleteCondType_AccConsumeGold:
				_0024Lcc(GameEventIdDefine.AccCurrencyConsume);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_PlayerLevel:
				_0024Lcc(GameEventIdDefine.PlayerLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteRiftSection:
			case MissionCompleteCondType.MissionCompleteCondType_RiftWinTimes:
			case MissionCompleteCondType.MissionCompleteCondType_RiftChapterStarNums:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteRiftChapter:
				_0024Lcc(GameEventIdDefine.RiftSectionPass);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccRiftWinTimes:
				_0024Lcc(GameEventIdDefine.AccRiftWin);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SelectCard:
				_0024Lcc(GameEventIdDefine.SelectCard);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccSelectCard:
				_0024Lcc(GameEventIdDefine.AccSelectCard);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccSelectCardRatiyCharacter:
				_0024Lcc(GameEventIdDefine.AccSelectCardCharacter);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterLearnSkill:
				_0024Lcc(GameEventIdDefine.CharacterLearnSkill);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterLevelNums:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterLevel:
				_0024Lcc(GameEventIdDefine.CharacterLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterStarNums:
			case MissionCompleteCondType.MissionCompleteCondType_SingleCharacterStar:
				_0024Lcc(GameEventIdDefine.CharacterStarUp);
				_0024Lcc(GameEventIdDefine.CharacterAdd);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterNums:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterRatiyNums:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterRatiyCareerNums:
				_0024Lcc(GameEventIdDefine.CharacterStarUp);
				_0024Lcc(GameEventIdDefine.CharacterAdd);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerMaxGradeNums:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerGrade:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerLevelTimes:
			case MissionCompleteCondType.MissionCompleteCondType_BattleAssistCount:
				_0024Lcc(GameEventIdDefine.CharacterInnerPowerGradeUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerGradeNums:
				_0024Lcc(GameEventIdDefine.AccCharacterInnerGradeUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccConsumeEnergy:
				_0024Lcc(GameEventIdDefine.AccEnergyConsume);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccCrystalBuyEngeryTimes:
				_0024Lcc(GameEventIdDefine.AccCrystalBuyEngeryTimes);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ConsumeEnergy:
			case MissionCompleteCondType.MissionCompleteCondType_CrystalBuyEngeryTimes:
				_0024Lcc(GameEventIdDefine.EnergyChange);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccPlayerLoginDays:
				_0024Lcc(GameEventIdDefine.AccPlayerLoginDay);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipSectionNums:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnhanceTimes:
				_0024Lcc(GameEventIdDefine.CharacterEquipEnhance);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccFriendInviteNums:
				_0024Lcc(GameEventIdDefine.AccFriendInvaite);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FriendNums:
				_0024Lcc(GameEventIdDefine.FriendChange);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FriendInviteNums:
				_0024Lcc(GameEventIdDefine.FriendInvite);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccArenaTimes:
				_0024Lcc(GameEventIdDefine.AccArenaBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccArenaWinTimes:
				_0024Lcc(GameEventIdDefine.AccArenaWin);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccArenaConsecutiveWin:
				_0024Lcc(GameEventIdDefine.AccArenaConsecutiveWin);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimes:
			case MissionCompleteCondType.MissionCompleteCondType_ArenaConsecutiveWin:
			case MissionCompleteCondType.MissionCompleteCondType_ArenaTimes:
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesWithoutCareer:
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesOnlyRarity:
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesWithoutRarity:
			case MissionCompleteCondType.MissionCompleteCondType_ArenaWinTimesWithoutActorSign:
				_0024Lcc(GameEventIdDefine.ArenaBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ArenaPoints:
				_0024Lcc(GameEventIdDefine.ArenaBattlePointsChange);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingNums:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingLevelUpTimes:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingTotalLevelNums:
				_0024Lcc(GameEventIdDefine.CharacterStargazingLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccCharacterJoinBattle:
				_0024Lcc(GameEventIdDefine.AccCharacterBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterUseAddExpItem:
				_0024Lcc(GameEventIdDefine.CharacterUseAddExpItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccCharacterUseAddExpItem:
				_0024Lcc(GameEventIdDefine.AccCharacterUseAddExpItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteAllDailyMission:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteAllDailyMissionNum:
				_0024Lcc(GameEventIdDefine.MissionWaitForConfirm);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteMission:
				_0024Lcc(GameEventIdDefine.CompleteMission);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_DistrictPrestigeLevelNums:
			case MissionCompleteCondType.MissionCompleteCondType_DistrictPrestigeLevel:
				_0024Lcc(GameEventIdDefine.DistrictPrestigeLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_BattleAchievement:
			case MissionCompleteCondType.MissionCompleteCondType_AccBattleAchievementNums:
				_0024Lcc(GameEventIdDefine.CompleteBattleAchievement);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_HaveItem:
			case MissionCompleteCondType.MissionCompleteCondType_HaveSeal:
				_0024Lcc(GameEventIdDefine.AddItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteDelegateMission:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteDelegateMissionNums:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteQualityDelegateMissionNums:
				_0024Lcc(GameEventIdDefine.DelegateMissionCompleted);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnchantmentTimes:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterEquipEnchantment:
				_0024Lcc(GameEventIdDefine.CharacterEquipEnchantment);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteSecretsSection:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteCreateLifeLvSections:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteSpiritLvSections:
			case MissionCompleteCondType.MissionCompleteCondType_SecretsVictoryTimes:
				_0024Lcc(GameEventIdDefine.SecretsVictory);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccArrestWarrantDefeatNums:
				_0024Lcc(GameEventIdDefine.AccArrestWarrantDefect);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_WayPointEventFortuitousTimes:
			case MissionCompleteCondType.MissionCompleteCondType_SpecialWayPointEventFortuitousTimes:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedDangerFortuitousNum:
				_0024Lcc(GameEventIdDefine.CompleteWayPointEvent);
				_0024Lcc(GameEventIdDefine.OldWorldClassisTreasureBoxGet);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteWayPointEvent:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteWayPointTimes:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteWayPoint:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteSpecificWorldWayPointTimes:
				_0024Lcc(GameEventIdDefine.CompleteWayPointEvent);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_MoziBattleScene:
			case MissionCompleteCondType.MissionCompleteCondType_MoziBattleGroup:
			case MissionCompleteCondType.MissionCompleteCondType_MoziBattleAchievement:
			case MissionCompleteCondType.MissionCompleteCondType_MoziRoundTurn:
				_0024Lcc(GameEventIdDefine.Mozi);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccWayPointEventFortuitousTimes:
				_0024Lcc(GameEventIdDefine.AccWayPointEventTimes);
				_0024Lcc(GameEventIdDefine.OldWorldClassisTreasureBoxGet);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccCompleteDelegateMissionNums:
			case MissionCompleteCondType.MissionCompleteCondType_AccCompleteQualityDelegateMissionNums:
			case MissionCompleteCondType.MissionCompleteCondType_AccCompleteDelegateMissionById:
				_0024Lcc(GameEventIdDefine.AccDelegateMissionNums);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ArenaChallengeMysteryNums:
				_0024Lcc(GameEventIdDefine.ArenaMysteryBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SoulStoneUpTimes:
				_0024Lcc(GameEventIdDefine.SoulAddExp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_HaveSoulStone:
				_0024Lcc(GameEventIdDefine.SoulAddExp);
				_0024Lcc(GameEventIdDefine.AddItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccSoulStoneUpTimes:
				_0024Lcc(GameEventIdDefine.AccSoulLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponLevelNums:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponEnhanceNum:
				_0024Lcc(GameEventIdDefine.CharacterWeaponLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGrade:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGradeNums:
			case MissionCompleteCondType.MissionCompleteCondType_CharacterWeaponGradeTimes:
				_0024Lcc(GameEventIdDefine.CharacterWeaponGradeUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterInnerForceRefineLightNum:
				_0024Lcc(GameEventIdDefine.CharacterInnerForceRefineOne);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterDivineWeaponEnhance:
				_0024Lcc(GameEventIdDefine.DivineWeaponEnhanceUpgrade);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SelectRecipeNums:
				_0024Lcc(GameEventIdDefine.TripodSelect);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ComposeItemNums:
				_0024Lcc(GameEventIdDefine.ComposeSpecial);
				_0024Lcc(GameEventIdDefine.ComposeSeal);
				_0024Lcc(GameEventIdDefine.ComposeSoul);
				_0024Lcc(GameEventIdDefine.CharacterWeaponGradeUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccSelectRecipeNums:
				_0024Lcc(GameEventIdDefine.AccSelectRecipe);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccComposeItemNums:
				_0024Lcc(GameEventIdDefine.AccComposeItem);
				Debug.Assert(_1: false, $"AccComposeItemNums枚举不能使用, 任务ID: {m_config.ID}");
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccDecomposeItemHeavenDustCount:
				_0024Lcc(GameEventIdDefine.AccDecomposeItemCurrency);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterAchievementPointsNums:
			case MissionCompleteCondType.MissionCompleteCondType_GetFootprint:
				_0024Lcc(GameEventIdDefine.CharacterAchievementGetReward);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_BattleWinWithinTurn:
				_0024Lcc(GameEventIdDefine.BattleWinWithinTurn);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_JoinGuild:
				_0024Lcc(GameEventIdDefine.JoinGuild);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_GuildSharedAssistNums:
				_0024Lcc(GameEventIdDefine.AssistSharedDelegateMission);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccGuildSharedAssistNums:
				_0024Lcc(GameEventIdDefine.AccAssistSharedDelegateMission);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_JoinGuildExpeditionNums:
				_0024Lcc(GameEventIdDefine.JoinGuildExpedition);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccJoinGuildExpeditionNums:
				_0024Lcc(GameEventIdDefine.AccJoinGuildExpedition);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteMountainChapterTimes:
				_0024Lcc(GameEventIdDefine.CompleteMountainChapter);
				_0024Lcc(GameEventIdDefine.OldWorldClassisTreasureBoxGet);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteMountainSeason:
				_0024Lcc(GameEventIdDefine.CompleteMountainChapter);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueMission:
				_0024Lcc(GameEventIdDefine.CompletedCliqueMission);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ComposeSeal:
				_0024Lcc(GameEventIdDefine.ComposeSeal);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedHalloweenNums:
				_0024Lcc(GameEventIdDefine.HalloweenBattleFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedHalloweenGroupNums:
				_0024Lcc(GameEventIdDefine.HalloweenBattleNewGroupComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterStarRirityNums:
				_0024Lcc(GameEventIdDefine.CharacterAdd);
				_0024Lcc(GameEventIdDefine.CharacterStarUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteMissionSet:
				_0024Lcc(GameEventIdDefine.MissionWaitForConfirm);
				_0024Lcc(GameEventIdDefine.CompleteMission);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteOldRegionTimes:
				_0024Lcc(GameEventIdDefine.OldRegionBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccCompleteOldRegionTimes:
				_0024Lcc(GameEventIdDefine.AccOldRegionBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithBattleTurn:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithAliveCount:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithSupportAffixCount:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithSpecialAffix:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaWithoutSpecialAffix:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedBuddhaTwoWaySpecialAffix:
				_0024Lcc(GameEventIdDefine.BuddhaChallengeComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TributeShrineNum:
				_0024Lcc(GameEventIdDefine.ShrineFinishTribute);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_BuyItemFromFixedStore:
			case MissionCompleteCondType.MissionCompleteCondType_BuyItemFromFixedStoreNums:
				_0024Lcc(GameEventIdDefine.BuyItemFromFixedStore);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_Recharge:
				_0024Lcc(GameEventIdDefine.PlayerRecharge);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_InMonthCardValid:
				_0024Lcc(GameEventIdDefine.BuyItemFromGiftStore);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ShareNum:
				_0024Lcc(GameEventIdDefine.Share);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_PlayerLoginDays:
				_0024Lcc(GameEventIdDefine.PlayerLoginDay);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_BattleWithTeamNum:
				_0024Lcc(GameEventIdDefine.BattleWithTeam);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ShilipoGameLevel:
				_0024Lcc(GameEventIdDefine.ShilipoGameLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletePeakArenaBattle:
				_0024Lcc(GameEventIdDefine.PeakArenaCompleteBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_KillShilipoGameMonster:
			case MissionCompleteCondType.MissionCompleteCondType_KillShilipoGameBuffMonster:
			case MissionCompleteCondType.MissionCompleteCondType_ShilipoGameCompletedNum:
				_0024Lcc(GameEventIdDefine.ShilipoGameComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ShilipoGameHighestKillNum:
				_0024Lcc(GameEventIdDefine.ShilipoGameHighestKillCountChange);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteClimbTowerEvent:
				_0024Lcc(GameEventIdDefine.ClimbTowerEventCompleted);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FinishClimbTower:
				_0024Lcc(GameEventIdDefine.ClimbTowerFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteJiuruTowerNum:
				_0024Lcc(GameEventIdDefine.JiuruTowerVictory);
				_0024Lcc(GameEventIdDefine.JiuruTowerSweepFinished);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CondenseStarCrystal:
				_0024Lcc(GameEventIdDefine.StarCrystalCondense);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteJiuruTowerLevel:
				_0024Lcc(GameEventIdDefine.JiuruTowerVictory);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_MakeMoneyGameHighestScore:
			case MissionCompleteCondType.MissionCompleteCondType_MakeMoneyGameLevel:
			case MissionCompleteCondType.MissionCompleteCondType_MakeMoneyGameCompletedCount:
			case MissionCompleteCondType.MissionCompleteCondType_KillMakeMoneyGameMonsterSignalGame:
			case MissionCompleteCondType.MissionCompleteCondType_KillMakeMoneyGameMonsterAllGame:
			case MissionCompleteCondType.MissionCompleteCondType_NotKillMakeMoneyGameMonster:
				_0024Lcc(GameEventIdDefine.MakeMoneyCompleted);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceSong:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceCount:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceAllSongAllMode:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceSongMoreThanBatterCount:
			case MissionCompleteCondType.MissionCompleteCondType_CompletedLionDanceSongMoreThanBlowCount:
				_0024Lcc(GameEventIdDefine.LionDanceCompleted);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_HasSkin:
				_0024Lcc(GameEventIdDefine.CharAddSkin);
				_0024Lcc(GameEventIdDefine.AddItem);
				_0024Lcc(GameEventIdDefine.CharacterAdd);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedHomeMusicGameSong:
				_0024Lcc(GameEventIdDefine.HomeMusicGameSongComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccHomeCookingFoodCompletedCount:
			case MissionCompleteCondType.MissionCompleteCondType_AccHomeCookingAllEnergyCount:
			case MissionCompleteCondType.MissionCompleteCondType_AccHomeCookingUnlockAutoFoodCount:
			case MissionCompleteCondType.MissionCompleteCondType_AccHomeCookingUnlockSpecialFoodCount:
				_0024Lcc(GameEventIdDefine.AccHomeCookingComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_HomeCookingUnlockSpecialFood:
				_0024Lcc(GameEventIdDefine.HomeCookingComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FinishBossChallengeExNum:
				_0024Lcc(GameEventIdDefine.BossChallengeExClearLevel);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterHomeAchievementCompletedCount:
				_0024Lcc(GameEventIdDefine.HomeDailyMissionCompleted);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_HomeCharacterLevelNums:
				_0024Lcc(GameEventIdDefine.HomeCharacterAddExp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueChallengeSweepNum:
				_0024Lcc(GameEventIdDefine.CliqueChallengeSweepFinished);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteUnrealSeaSection:
				_0024Lcc(GameEventIdDefine.UnrealSeaSectionComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_GuildWarJoinCount:
				_0024Lcc(GameEventIdDefine.GuildBattleUseTeam);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterDivineWeaponLevelNums:
				_0024Lcc(GameEventIdDefine.DivineWeaponSkillLevelChange);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterDivineWeaponUnitTypeIndexNums:
				_0024Lcc(GameEventIdDefine.DivineWeaponEnhance);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SoulRemakeCount:
				_0024Lcc(GameEventIdDefine.SoulRemake);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SoulRedefineCount:
				_0024Lcc(GameEventIdDefine.SoulRedefine);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterStargazingLevelWithBigStarNums:
				_0024Lcc(GameEventIdDefine.CharacterStargazingLevelUp);
				_0024Lcc(GameEventIdDefine.CharacterBigStarStargazingLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterTotalBigStarNums:
				_0024Lcc(GameEventIdDefine.CharacterBigStarStargazingLevelUp);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_StarAndRarityCharacterNum:
				_0024Lcc(GameEventIdDefine.CharacterUpdate);
				_0024Lcc(GameEventIdDefine.CharacterStarUp);
				_0024Lcc(GameEventIdDefine.CharacterAdd);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_OwnEnhancedShenBingNum:
				_0024Lcc(GameEventIdDefine.DivineWeaponSkillLevelChange);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TypeAndRarityEnchantmentScrollNum:
				_0024Lcc(GameEventIdDefine.AddItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedMainChapterNumb:
				_0024Lcc(GameEventIdDefine.CompleteWayPointEvent);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TypeAndCompletdRiftChapterNumb:
				_0024Lcc(GameEventIdDefine.RiftSectionPass);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedRiftTypeStarNumb:
				_0024Lcc(GameEventIdDefine.RiftSectionPass);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedRiftBattleAchieveNumb:
				_0024Lcc(GameEventIdDefine.RiftSectionPass);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompletedSwordCompetitionChapterNumb:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteSwordCompetitionPointTimes:
				_0024Lcc(GameEventIdDefine.SwordCompetitionPointCompleted);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TypeAndCompletedCliqueChallengeLevelNumb:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteCliqueChallengeTimes:
				_0024Lcc(GameEventIdDefine.CliqueChallengeVictory);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_HistoryPeakArenaGrade:
				_0024Lcc(GameEventIdDefine.PeakArenaCompleteBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterOwnSkinNumb:
				_0024Lcc(GameEventIdDefine.CharAddSkin);
				_0024Lcc(GameEventIdDefine.AddItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_OwnHeadIconNumb:
				_0024Lcc(GameEventIdDefine.AddHeadFrame);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_OwnPetNumb:
				_0024Lcc(GameEventIdDefine.AddPet);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TypeAndCompletedAndWaitConfirmMissionNumb:
				_0024Lcc(GameEventIdDefine.MissionWaitForConfirm);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_JoinActivityNumb:
				_0024Lcc(GameEventIdDefine.OperationalActivityAdded);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ActivityActiveValue:
				_0024Lcc(GameEventIdDefine.AddActivityActiveValue);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_PinBallMachineNum:
				_0024Lcc(GameEventIdDefine.DrawPinBallMachine);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CharacterDelegateMissionNum:
				_0024Lcc(GameEventIdDefine.AcceptCharacterDelegateMission);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateLevel:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateLevelTimesWithFabao:
			case MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyThroughLayer:
				_0024Lcc(GameEventIdDefine.TearlessGateCompleteLevel);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateEvent:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateEventTimes:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateEventTimesSpecificType:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateBattleEventTimes:
			case MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyCompleteEvent:
				_0024Lcc(GameEventIdDefine.TearlessGateCompleteEvent);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteTearlessGateLevelTimes:
				_0024Lcc(GameEventIdDefine.TearlessGateCompleteGame);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_UseTearlessGateItemTimesSpecificType:
			case MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyUseItemCount:
				_0024Lcc(GameEventIdDefine.TearlessGateUseItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TearlessGateFaBaoFacultyUseFaBaoCount:
				_0024Lcc(GameEventIdDefine.TearlessGateUseFaBao);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CostTearlessGateItemTimes:
				_0024Lcc(GameEventIdDefine.TearlessGateCostItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteFishLevel:
			case MissionCompleteCondType.MissionCompleteCondType_FishTotalScore:
			case MissionCompleteCondType.MissionCompleteCondType_JoinFishLevel:
			case MissionCompleteCondType.MissionCompleteCondType_AccCatchFishCount:
			case MissionCompleteCondType.MissionCompleteCondType_AccCatchFishCountWithType:
			case MissionCompleteCondType.MissionCompleteCondType_FishLevelCompleteScore:
				_0024Lcc(GameEventIdDefine.FishGameFinished);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AccRefineDemonCompleteBonusOrder:
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonSingleGameCompleteOrder:
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonSingleGameCompleteBonusOrder:
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonCompleteCertainOrder:
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonFinishTimes:
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonSingleGameReachScore:
			case MissionCompleteCondType.MissionCompleteCondType_AccRefineDemonCompleteOrder:
				_0024Lcc(GameEventIdDefine.YunShanRefineDemonMiniGameFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonUnlockAllMaterial:
			case MissionCompleteCondType.MissionCompleteCondType_RefineDemonUnlockMaterial:
				_0024Lcc(GameEventIdDefine.YunShanEventFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FriendAidUseComplete:
				_0024Lcc(GameEventIdDefine.FriendAidUseComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteHomeTravelTimes:
				_0024Lcc(GameEventIdDefine.HomeTravelEnd);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteAbyssChallengeBattleTimes:
				_0024Lcc(GameEventIdDefine.AbysslChallengeBattleFinish);
				_0024Lcc(GameEventIdDefine.AbysslChallengeSweepFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_AbysslChallengeNewSweepFinish:
				_0024Lcc(GameEventIdDefine.AbysslChallengeNewSweepFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouEnhance:
				_0024Lcc(GameEventIdDefine.SBSectHuanShouEnhance);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectChallengeCount:
				_0024Lcc(GameEventIdDefine.SBSectChallenge);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectDefendCount:
				_0024Lcc(GameEventIdDefine.SBSectDefendSuccess);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectOrganUpgradeCount:
				_0024Lcc(GameEventIdDefine.SBSectOrganUpgrade);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectOrganSurgeryStudy:
				_0024Lcc(GameEventIdDefine.SBSectOrganSurgeryStudy);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectHasOrganCount:
				_0024Lcc(GameEventIdDefine.SBSectOrganUpgrade);
				_0024Lcc(GameEventIdDefine.SBSectGetOrgan);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouCrystalLevel:
				_0024Lcc(GameEventIdDefine.SBSectHuanShouEnhance);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectHasHuanShouCrystalCount:
				_0024Lcc(GameEventIdDefine.SBSectHuanShouEnhance);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectChallengeSuccessCount:
				_0024Lcc(GameEventIdDefine.SBSectChallengeSuccess);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectEmbattleTotalUseOrganCount:
				_0024Lcc(GameEventIdDefine.SBSectDefendEmbattle);
				_0024Lcc(GameEventIdDefine.SBSectOrganUpgrade);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectEmbattleCount:
			case MissionCompleteCondType.MissionCompleteCondType_SBSectEmbattleSingleUseOrganCount:
				_0024Lcc(GameEventIdDefine.SBSectDefendEmbattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectSetShiFuCount:
				_0024Lcc(GameEventIdDefine.SBSectSetShiFu);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectSetTuDiCount:
				_0024Lcc(GameEventIdDefine.SBSectSetTuDi);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectForceHighestScore:
				_0024Lcc(GameEventIdDefine.SBSectForceHighestScoreUpdate);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectKillOrganAccumCount:
				_0024Lcc(GameEventIdDefine.SBSectKillOrganAccum);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectKillCharAccumCount:
				_0024Lcc(GameEventIdDefine.SBSectKillCharAccum);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectKillSpecialOrganCount:
				_0024Lcc(GameEventIdDefine.SBSectKillSpecialOrgan);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectBattleSuccessCount:
				_0024Lcc(GameEventIdDefine.SBSectBattleSuccess);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectKillBuildingCount:
				_0024Lcc(GameEventIdDefine.SBSectKillBuilding);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectKillTrapCount:
				_0024Lcc(GameEventIdDefine.SBSectKillTrap);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectWinWithEnemyAlive:
				_0024Lcc(GameEventIdDefine.SBSectWinWithEnemyAlive);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectKillAllAndMainCity3Star:
				_0024Lcc(GameEventIdDefine.SBSectKillAllAndMainCity3Star);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectKillAllAndWinLittleCity:
				_0024Lcc(GameEventIdDefine.SBSectKillAllAndWinLittleCity);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectOnlyWinMainCityAnd3Star:
				_0024Lcc(GameEventIdDefine.SBSectOnlyWinMainCityAnd3Star);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectOnlyWinLittleCityAnd3Star:
				_0024Lcc(GameEventIdDefine.SBSectOnlyWinLittleCityAnd3Star);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectWinWithoutHuanShou:
				_0024Lcc(GameEventIdDefine.SBSectWinWithoutHuanShou);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectWinAndAllCharacterAlive:
				_0024Lcc(GameEventIdDefine.SBSectWinAndAllCharacterAlive);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouCrystalEvolveTimes:
				_0024Lcc(GameEventIdDefine.SBSectHuanShouCrystalEvolve);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SBSectHuanShouCrystalReforgeTimes:
				_0024Lcc(GameEventIdDefine.SBSectHuanShouCrystalReforge);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SouShenFinishExploreEvent:
			case MissionCompleteCondType.MissionCompleteCondType_SouShenFinishEventCount:
			case MissionCompleteCondType.MissionCompleteCondType_SouShenFinishExploreEvent2:
				_0024Lcc(GameEventIdDefine.SouShenExploreEventComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SoushenFinishBattleCount:
			case MissionCompleteCondType.MissionCompleteCondType_SouShenGuildBattle:
			case MissionCompleteCondType.MissionCompleteCondType_SouShenBossBattle:
				_0024Lcc(GameEventIdDefine.SouShenBattleFinish);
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
				_0024Lcc(GameEventIdDefine.BattleStatistics);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SoushenOwnRefinerCount:
				_0024Lcc(GameEventIdDefine.CharacterAdd);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SoushenOwnCardGroupCount:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenAnyCardGroupWithCardCount:
				_0024Lcc(GameEventIdDefine.SouShenCardGroupSave);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SoushenGainCardCount:
			case MissionCompleteCondType.MissionCompleteCondType_SoushenGainCardCount2:
				_0024Lcc(GameEventIdDefine.SouShenGetOriginalCard);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SouShenFengYaoUnlockCount:
				_0024Lcc(GameEventIdDefine.SouShenExploreEventComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SouShenRefinerCampUnlockCount:
				_0024Lcc(GameEventIdDefine.SouShenGuildHallMonsterRefinerUnlock);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SouShenGainItemCount:
				_0024Lcc(GameEventIdDefine.AddItem);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteAppointTimes:
				_0024Lcc(GameEventIdDefine.AppointCompleted);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_GainDailyMissionScore:
				_0024Lcc(GameEventIdDefine.DailyMissionScoreChange);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteMissionNumWhenWaitConfirm:
				_0024Lcc(GameEventIdDefine.MissionWaitForConfirm);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CompleteXiyouEvent:
			case MissionCompleteCondType.MissionCompleteCondType_CompleteXiyouEvent2:
				_0024Lcc(GameEventIdDefine.XiyouCompleteEvent);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGame:
			case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGameWithRelic:
			case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGameLimitWayPointType:
			case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGameLimitCardCount:
			case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGameLimitRelicCount:
			case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouGame2:
				_0024Lcc(GameEventIdDefine.XiyouFinishGame);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_StudyXiyouFaculty:
				_0024Lcc(GameEventIdDefine.XiyouStudyFaculty);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_OpenXiyouCardPack:
			case MissionCompleteCondType.MissionCompleteCondType_OpenXiyouCardPack2:
				_0024Lcc(GameEventIdDefine.XiyouOpenCardPackage);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_UseXiyouGold:
				_0024Lcc(GameEventIdDefine.XiyouUseGold);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FinishXiyouBattleLimitTurnCount:
				_0024Lcc(GameEventIdDefine.XiyouFinishBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SouShenPVPBattle:
				_0024Lcc(GameEventIdDefine.SouShenPVPFastCompleteBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_XiyouBossBattle:
				_0024Lcc(GameEventIdDefine.XiyouBossBattleFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FaBaoChallengeStarNums:
				_0024Lcc(GameEventIdDefine.FaBaoChallengeBattleFinished);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FengShenDoInstructionTimes:
			case MissionCompleteCondType.MissionCompleteCondType_FengShenDynamicInstructionTimes:
				_0024Lcc(GameEventIdDefine.FengShenTrainingInstructionExec);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FengShenPracticeNodeNum:
				_0024Lcc(GameEventIdDefine.FengShenPractice);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FengShenCompleteMapEvent:
				_0024Lcc(GameEventIdDefine.FengShenMapEventComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FengShenBattleFinish:
				_0024Lcc(GameEventIdDefine.FengShenBattleFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FengShenTrainingPropReachAt:
				_0024Lcc(GameEventIdDefine.FengShenTrainingInstructionExec);
				_0024Lcc(GameEventIdDefine.FengShenMapEventComplete);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FengShenTrainingInstructionAt:
				_0024Lcc(GameEventIdDefine.FengShenTrainingInstructionUpgrade);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_HotSpringStartGame:
				_0024Lcc(GameEventIdDefine.HotSpringStartGame);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_HotSpringFinishGame:
			case MissionCompleteCondType.MissionCompleteCondType_HotSpringFinishSpecifiedLevelAndScore:
			case MissionCompleteCondType.MissionCompleteCondType_HotSpringFinishSpecifiedLevelAndWishCount:
			case MissionCompleteCondType.MissionCompleteCondType_HotSpringTotalCollectFeeling:
			case MissionCompleteCondType.MissionCompleteCondType_HotSpringGetFeelingRoleNums:
			case MissionCompleteCondType.MissionCompleteCondType_HotSpringGetFeelingSpecifiedRole:
			case MissionCompleteCondType.MissionCompleteCondType_HotSpringTotalFinishWishCount:
				_0024Lcc(GameEventIdDefine.HotSpringFinishGame);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_ConsumeItem:
				_0024Lcc(GameEventIdDefine.ItemRemove);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SuhunTimes:
				_0024Lcc(GameEventIdDefine.Suhun);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_PeakArenaPlusWinTimes:
			case MissionCompleteCondType.MissionCompleteCondType_PeakArenaPlusCompleteTimes:
				_0024Lcc(GameEventIdDefine.PeakArenaPlusCompleteBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_PeakArenaOldWorldWinTimes:
			case MissionCompleteCondType.MissionCompleteCondType_PeakArenaOldWorldCompleteTimes:
				_0024Lcc(GameEventIdDefine.PeakArenaOldWorldCompleteBattle);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_RelicBattleComplete:
				_0024Lcc(GameEventIdDefine.RelicBattleFinished);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CTriditionalStyleStatisticData:
			case MissionCompleteCondType.MissionCompleteCondType_CTriditionalStyleLevelFinish:
			case MissionCompleteCondType.MissionCompleteCondType_CTriditionalStyleStatisticData2:
				_0024Lcc(GameEventIdDefine.CTriditionalStyleFinished);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_PKAchieveEffectSingle:
			case MissionCompleteCondType.MissionCompleteCondType_PKAchieveKillOrDieTotal:
			case MissionCompleteCondType.MissionCompleteCondType_PKAchieveWinTotal:
			case MissionCompleteCondType.MissionCompleteCondType_PKAchieveKillNumOneRound:
			case MissionCompleteCondType.MissionCompleteCondType_PKAchieveRoundSingle:
			case MissionCompleteCondType.MissionCompleteCondType_PKAchieveWinWhenLeftChars:
			case MissionCompleteCondType.MissionCompleteCondType_PKAchieveWinStreak:
				_0024Lcc(GameEventIdDefine.PeakArenaDataShow);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_JiuRuProBattleFinish:
				_0024Lcc(GameEventIdDefine.JiuRuProBattleFinished);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuEquipTalismans:
			case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuLevelPass:
			case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuChallengeLevelTotalDamge:
			case MissionCompleteCondType.MissionCompleteCondType_SixXuanXuBigLevelBattleAchievements:
				_0024Lcc(GameEventIdDefine.SixXuanXuProgress);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiGetHandbook:
			case MissionCompleteCondType.MissionCompleteCondType_TaiWuXiShuaiMasterWin:
				_0024Lcc(GameEventIdDefine.TaiWuXiShuaiProgress);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryEndingTimes:
			case MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryFinishEnding:
			case MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryLongLive:
			case MissionCompleteCondType.MissionCompleteCondType_CelebrityStoryFinishEvent:
				_0024Lcc(GameEventIdDefine.CelebrityGameFinish);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_OldWorldClassisWeeklyCurrencyGet:
				_0024Lcc(GameEventIdDefine.OldWorldClassisWeeklyCurrencyGet);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_FriendGiveReputation:
				_0024Lcc(GameEventIdDefine.FriendGiveReputation);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_OldWorldClassisTreasureBoxGet:
				_0024Lcc(GameEventIdDefine.OldWorldClassisTreasureBoxGet);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_DelegateGuidAssist:
				_0024Lcc(GameEventIdDefine.AssistCooperateDelegateMission);
				_0024Lcc(GameEventIdDefine.AssistSharedDelegateMission);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SimulationGameDays:
			case MissionCompleteCondType.MissionCompleteCondType_SimulationGameGetInComes:
			case MissionCompleteCondType.MissionCompleteCondType_SimulationGameFamePoints:
			case MissionCompleteCondType.MissionCompleteCondType_SimulationGameShowTunes:
				_0024Lcc(GameEventIdDefine.SimulationOperate);
				break;
			case MissionCompleteCondType.MissionCompleteCondType_SimulationGameRecuitActors:
				_0024Lcc(GameEventIdDefine.SimulationRecuitActor);
				break;
			default:
				DebugUtility._0024Qdb("InitGameEvent Not Set, Type={0}", missionCompleteCondInfo.CondType);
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
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		List<GameEventIdDefine> list = new List<GameEventIdDefine>();
		if (_0024Xnb != GameEventIdDefine.None)
		{
			list.Add(_0024Xnb);
		}
		if (_0024ynb != null && _0024ynb.Count > 0)
		{
			list.AddRange(_0024ynb);
		}
		return list;
	}

	public void OnEvent(GameEvent _1)
	{
		if (!_0024tHe() && _0024XHe(_1) && _0024qcc())
		{
			if (m_config.IsGlobalMission() && !_0024Qcc())
			{
				DebugUtility._0024Qdb("update global mission progress is invalid, userid={0} missionId={1}", m_gamePlayerEnvBase._0024ojD(), _0024SHe());
			}
			else
			{
				_0024Lbc(_1);
				_0024wHe();
			}
		}
	}

	protected virtual bool _0024XHe(GameEvent _1)
	{
		if (_0024Xnb == _1.m_eventId)
		{
			return true;
		}
		if (_0024ynb != null && _0024ynb.Contains(_1.m_eventId))
		{
			return true;
		}
		return false;
	}

	public ConfigDataMissionInfo _0024RHe()
	{
		return m_config;
	}

	public int _0024sHe()
	{
		return m_owner._0024SXD(_0024SHe());
	}

	public int _0024SHe()
	{
		return m_readOnlyInfo.m_id;
	}

	public bool _0024tHe()
	{
		return m_readOnlyInfo.m_completedWaitConfirm;
	}

	public int _0024THe()
	{
		return _0024pcc(0);
	}

	public int _0024uHe()
	{
		return _0024Pcc(0);
	}

	public bool _0024UHe()
	{
		return _0024THe() >= _0024uHe();
	}

	public virtual bool _0024vHe()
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

	public void _0024VHe()
	{
		_0024wHe();
		if (_0024Kbc())
		{
			m_owner._0024eHe(this);
		}
		_0024xHe();
	}

	public bool _0024WHe(DateTime _1)
	{
		if (m_readOnlyInfo.m_rewardLockTime != DateTime.MinValue)
		{
			return m_readOnlyInfo.m_rewardLockTime > _1;
		}
		return false;
	}
}
