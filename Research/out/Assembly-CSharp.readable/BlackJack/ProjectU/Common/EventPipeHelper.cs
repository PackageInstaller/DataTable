using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class EventPipeHelper
{
	private static EventPipeHelper _0024bfA;

	private Dictionary<GameEventIdDefine, EventCategory> _0024BfA = new Dictionary<GameEventIdDefine, EventCategory>(EqualityComparer.m_gameEventIdDefineComparer);

	public static EventPipeHelper _0024KHb()
	{
		if (_0024bfA == null)
		{
			_0024bfA = new EventPipeHelper();
		}
		return _0024bfA;
	}

	private EventPipeHelper()
	{
		_0024lHb();
		foreach (GameEventIdDefine value in Enum.GetValues(typeof(GameEventIdDefine)))
		{
			if (value != GameEventIdDefine.None && value != GameEventIdDefine.EventIdMax && !_0024BfA.ContainsKey(value))
			{
				throw new NotImplementedException($"event:{value} not regist to m_eventId2Category on the InitEventPipe");
			}
		}
	}

	private void _0024lHb()
	{
		_0024BfA.set_Item(GameEventIdDefine.None, EventCategory.Invalid);
		_0024BfA.set_Item(GameEventIdDefine.CharacterBattlePowerUp, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterLevelUp, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterLevelUpToLevel, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterStarUp, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterEquipActiveSkill, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterEquipPassiveSkill, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterEquipEnhance, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterEquipEnchantment, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterWeaponLevelUp, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterInnerPowerGradeUp, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterInnerForceRefineOne, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterInnerPointChange, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterAdd, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterLearnSkill, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterStargazingLevelUp, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterBigStarStargazingLevelUp, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterUseAddExpItem, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterBattle, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterAchievementReached, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterAchievementGetReward, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterUnequipActiveSkill, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterUnequipPassiveSkill, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterTakeDownSoul, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterInlaySoul, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterBattleStatistics, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.BattleStatistics, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.TopFiveBattlePowerUpdate, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.TopFifteenBattlePowerUpdate, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.ChampionCharBattlePowerUpdate, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterUpdate, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterWeaponGradeUp, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharacterFetterGroupUp, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharSkinChange, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharAddSkin, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CharSkillEffectChange, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.PlayerLevelUp, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.DelegateMissionCompleted, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.RiftSectionPass, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.CurrencyChange, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.SelectCard, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.EnergyChange, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.BoxEnergyChange, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.PlayerLoginDay, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.FriendInvite, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.ArenaBattle, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.CompleteMission, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.DailyMissionScoreChange, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.DistrictPrestigeLevelUp, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.CompleteBattleAchievement, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AddItem, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.ItemRemove, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.SecretsVictory, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.HeadIconUpdate, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.ChangeName, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.ArrestWarrantDefeat, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.PlayerLogout, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.PlayerLogin, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.PlayerEnterGameEnd, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.TripodSelect, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.DecomposeItemCurrencyCount, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.SoulAddExp, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.ArenaMysteryBattle, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.ReceiveFriendLikes, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.BusinessCardSet, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.WeChatOfficialAccountsFollow, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.SurveyCommit, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.MissionWaitForConfirm, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.PlayerRecharge, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.BuyItemFromGiftStore, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.BuyItemFromFixedStore, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.CharacterTakeDownJewelry, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.FriendChange, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.ArenaBattlePointsChange, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.OperationalActivityRemoved, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.OperationalActivityAdded, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.OperationalActivityStarted, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.UserSummaryUpdate, EventCategory.Guild);
		_0024BfA.set_Item(GameEventIdDefine.Share, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.BattleWithTeam, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AddGuildConveneContribution, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AddPet, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AddHeadFrame, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AddTitleId, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AddBadge, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AccCurrencyConsume, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AccEnergyConsume, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AccPlayerLoginDay, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AccSelectCard, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AccRiftWin, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AccCrystalBuyEngeryTimes, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AccCharacterUseAddExpItem, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.AccArenaWin, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AccArenaConsecutiveWin, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AccFriendInvaite, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AccSelectCardCharacter, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AccSecretsVictory, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AccArrestWarrantDefect, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AccWayPointEventTimes, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AccBattleAchievementNums, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AccDelegateMissionNums, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AccArenaBattle, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AccSelectRecipe, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AccComposeItem, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AccDecomposeItemCurrency, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AccAssistSharedDelegateMission, EventCategory.Guild);
		_0024BfA.set_Item(GameEventIdDefine.AccJoinGuildExpedition, EventCategory.Guild);
		_0024BfA.set_Item(GameEventIdDefine.AccSoulLevelUp, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AccCharacterBattle, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.AccCharacterDelegateMission, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.AccCharacterRiftWin, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.AccCharacterArenaWin, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.AccCharacterSecretsWin, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.AccCharacterWayPointEvent, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.AccCharacterAssociationBattleWin, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.AccCharacterGuard, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.AccCharacterDoubleAttack, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.AccCharacterChasingStrike, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.AccCharacterAttackFast, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.AccCharacterDodge, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.AccCharacterCritical, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.AccCharacterCooperateAttack, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.AccCharacterDamage, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.AccCharacterBeDamaged, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.AccCharacterHeal, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.AccCharacterUseSkill, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.AccCharacterTreasureBoxes, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.AccCharacterInnerGradeUp, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.RechargeCurrency, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.DailyRiftWin, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.DailyDelegate, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.DailyArenaWin, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.DailyEnergyConsume, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.DailySecretsVictory, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.CompleteWayPointEvent, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.CampDialogComplete, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.CampPlayerLevelUp, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.RiftTotalStarCountUp, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.RiftTotalAchievementCountUp, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.RiftChapterUnlock, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.PublishCooperateDelegateMission, EventCategory.Guild);
		_0024BfA.set_Item(GameEventIdDefine.AssistCooperateDelegateMission, EventCategory.Guild);
		_0024BfA.set_Item(GameEventIdDefine.PublishSharedDelegateMission, EventCategory.Guild);
		_0024BfA.set_Item(GameEventIdDefine.AssistSharedDelegateMission, EventCategory.Guild);
		_0024BfA.set_Item(GameEventIdDefine.JoinGuildExpedition, EventCategory.Guild);
		_0024BfA.set_Item(GameEventIdDefine.GuildExpeditionBossFightStart, EventCategory.Guild);
		_0024BfA.set_Item(GameEventIdDefine.JoinGuild, EventCategory.Guild);
		_0024BfA.set_Item(GameEventIdDefine.QuitGuild, EventCategory.Guild);
		_0024BfA.set_Item(GameEventIdDefine.GuildAppoint, EventCategory.Guild);
		_0024BfA.set_Item(GameEventIdDefine.GuildImpeach, EventCategory.Guild);
		_0024BfA.set_Item(GameEventIdDefine.ChairmanTransfer, EventCategory.Guild);
		_0024BfA.set_Item(GameEventIdDefine.GuildExpeditionBossRewardStart, EventCategory.Guild);
		_0024BfA.set_Item(GameEventIdDefine.GuildDisappoint, EventCategory.Guild);
		_0024BfA.set_Item(GameEventIdDefine.GuildDisband, EventCategory.Guild);
		_0024BfA.set_Item(GameEventIdDefine.GuildMemberActivityPointAdd, EventCategory.Guild);
		_0024BfA.set_Item(GameEventIdDefine.KickOutGuild, EventCategory.Guild);
		_0024BfA.set_Item(GameEventIdDefine.BattleWinWithinTurn, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.CompletedCliqueMission, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.CompleteMountainChapter, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.ComposeSeal, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.HalloweenBattleFinish, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.HalloweenBattleNewGroupComplete, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.ComposeSoul, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.ComposeSpecial, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.PictureAlbumUnLock, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.CampDiaryScenarioGroupUnlock, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.BuyDecreaseMissionTime, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.RefreshWeeklyMission, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.UnrealSeaSectionComplete, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.UnrealSeaBattleLevelCompelte, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.ArenaSeasonRefresh, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.Mozi, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.MoziStoryComplete, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.MoziBossComplete, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.MoziTotalScoreChanged, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.ChasmGlobalEventListUpdate, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.ChasmBegin, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.ChasmEnd, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.OldRegionBattle, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.OldRegionCopyScore, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.OldRegionLevelScore, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AccOldRegionBattle, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.BuddhaChallengeComplete, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.BuddhaChallengeLevelGroupHighestDifficultyUp, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.BuddhaChallengeLevelGroupHighestScoreUp, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.ShrineFinishTribute, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.ActivityCampDialogComplete, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.ActivityCampLevelUp, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.ShilipoGameLevelUp, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.ShilipoGameComplete, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.ShilipoGameHighestKillCountChange, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.BossChallengeEntryHistoryMaxScore, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.PeakArenaCompleteBattle, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.PeakArenaGradeUp, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.PeakArenaFlagSet, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.PeakArenaFlagClear, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.PeakArenaInfoUpdate, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.PeakArenaIndexUpdate, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.PeakArenaPlusCompleteBattle, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.PeakArenaOldWorldCompleteBattle, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.PeakArenaDataShow, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.ClimbTowerEventCompleted, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.ClimbTowerFinish, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.BattlePassStart, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.JiuruTowerVictory, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.JiuruTowerSweepFinished, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.TearlessGateVictory, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.TearlessGateCompleteEvent, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.TearlessGateCompleteLevel, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.TearlessGateCompleteGame, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.TearlessGateUseItem, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.TearlessGateUseFaBao, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.TearlessGateCostItem, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.DivineWeaponEnhance, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.DivineWeaponEnhanceUpgrade, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.DivineWeaponAchievementBattleFinished, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.DivineWeaponAchievementDialogComplete, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.DivineWeaponSkillLevelChange, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.CardPoolOpen, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.StarCrystalCondense, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.LionDanceCompleted, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.MakeMoneyCompleted, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.FundIdChanged, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.ReceiveAllFundRewards, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.GuildBattleAttackVictory, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.GuildBattlePVEVictory, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.GuildBattleUseTeam, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.HomeBuildingUpgrade, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.HomeStoreLevelUpgrade, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.HomeFlowerPoolNodeUnlock, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.HomeMusicGameSongComplete, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.HomeCookingComplete, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AccHomeCookingComplete, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.HomePlantComplete, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.HomeTravelStart, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.HomeTravelEnd, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.GiveGift, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.RecoverItem, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.HomeDailyMissionCompleted, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.HomeCharacterAddExp, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.BossChallengeExClearLevel, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.BossChallengeExBestResult, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.CliqueChallengeVictory, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.CliqueChallengeSweepFinished, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.CliqueChallengeCollectFinished, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.CliqueChallengeVictorySMatch, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AbysslChallengeTopDamage, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AbysslChallengeBattleFinish, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AbysslChallengeSweepFinish, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AbysslChallengeNewTopDamage, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AbysslChallengeNewBattleFinish, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AbysslChallengeNewSweepFinish, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.SwordCompetitionPointCompleted, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.TianDiZhanJiEntryHistoryMaxScore, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.SoulRedefine, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.SoulRemake, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AddActivityActiveValue, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.DrawPinBallMachine, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AcceptCharacterDelegateMission, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.EquipBadge, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.TrophyAdd, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.FishGameFinished, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.YunShanRefineDemonMiniGameFinish, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.YunShanEventFinish, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.SetCharacterShowSwitch, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.FriendAidUseComplete, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.FaBaoLevelUp, EventCategory.FaBao);
		_0024BfA.set_Item(GameEventIdDefine.FaBaoCarryUpgrage, EventCategory.FaBao);
		_0024BfA.set_Item(GameEventIdDefine.SBSectPlaqueStyleChange, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectHuanShouEnhance, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectChallenge, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectDefendSuccess, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectOrganUpgrade, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectOrganSurgeryStudy, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectGetOrgan, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectChallengeSuccess, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectDefendEmbattle, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectSetShiFu, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectSetTuDi, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectForceHighestScoreUpdate, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectKillOrganAccum, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectKillCharAccum, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectKillSpecialOrgan, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectBattleSuccess, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectKillBuilding, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectKillTrap, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectWinWithEnemyAlive, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectKillAllAndMainCity3Star, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectKillAllAndWinLittleCity, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectOnlyWinMainCityAnd3Star, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectOnlyWinLittleCityAnd3Star, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectWinWithoutHuanShou, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectWinAndAllCharacterAlive, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectHuanShouCrystalEvolve, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.SBSectHuanShouCrystalReforge, EventCategory.SBSect);
		_0024BfA.set_Item(GameEventIdDefine.PreviewLevelBattleVictory, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.SouShenDayPeriodChange, EventCategory.SouShen);
		_0024BfA.set_Item(GameEventIdDefine.SouShenExploreEventComplete, EventCategory.SouShen);
		_0024BfA.set_Item(GameEventIdDefine.SouShenBattleFinish, EventCategory.SouShen);
		_0024BfA.set_Item(GameEventIdDefine.SouShenGetOriginalCard, EventCategory.SouShen);
		_0024BfA.set_Item(GameEventIdDefine.SouShenCardGroupSave, EventCategory.SouShen);
		_0024BfA.set_Item(GameEventIdDefine.SouShenGuildHallMonsterRefinerUnlock, EventCategory.SouShen);
		_0024BfA.set_Item(GameEventIdDefine.SouShenPVPFastCompleteBattle, EventCategory.SouShen);
		_0024BfA.set_Item(GameEventIdDefine.AppointCompleted, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.XiyouBossBattleFinish, EventCategory.Xiyou);
		_0024BfA.set_Item(GameEventIdDefine.XiyouOpenCardPackage, EventCategory.Xiyou);
		_0024BfA.set_Item(GameEventIdDefine.XiyouStudyFaculty, EventCategory.Xiyou);
		_0024BfA.set_Item(GameEventIdDefine.XiyouUseGold, EventCategory.Xiyou);
		_0024BfA.set_Item(GameEventIdDefine.XiyouCompleteEvent, EventCategory.Xiyou);
		_0024BfA.set_Item(GameEventIdDefine.XiyouFinishGame, EventCategory.Xiyou);
		_0024BfA.set_Item(GameEventIdDefine.XiyouFinishBattle, EventCategory.Xiyou);
		_0024BfA.set_Item(GameEventIdDefine.StarShiftCharacterLevelUp, EventCategory.StarShift);
		_0024BfA.set_Item(GameEventIdDefine.ULRBoxUpgrade, EventCategory.StarShift);
		_0024BfA.set_Item(GameEventIdDefine.FaBaoChallengeBattleFinished, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AbyssReappearTopDamage, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.AbyssReappearBattleFinish, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.FengShenTrainingInstructionExec, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.FengShenPractice, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.FengShenMapEventComplete, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.FengShenBattleFinish, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.FengShenTrainingInstructionUpgrade, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.HotSpringStartGame, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.HotSpringFinishGame, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.Suhun, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.GDTribulationBattleFinished, EventCategory.GDTribulation);
		_0024BfA.set_Item(GameEventIdDefine.GDTribulationChallengeBattleFirstPass, EventCategory.GDTribulation);
		_0024BfA.set_Item(GameEventIdDefine.RelicBattleFinished, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.CTriditionalStyleFinished, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.EquipSeparator_Reset, EventCategory.EquipSeparator);
		_0024BfA.set_Item(GameEventIdDefine.EquipSeparator_CharChanged, EventCategory.EquipSeparator);
		_0024BfA.set_Item(GameEventIdDefine.JiuRuProBattleFinished, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.SixXuanXuProgress, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.TaiWuXiShuaiProgress, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.MajorBattleFieldTargetOccupied, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.MajorBattleFieldOccupiedGridCountChanged, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.MajorBattleFieldEnemyDefeated, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.MajorBattleFieldRunWon, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.CelebrityGameFinish, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.ReInforceUnlock, EventCategory.Character);
		_0024BfA.set_Item(GameEventIdDefine.OldWorldClassisWeeklyCurrencyGet, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.FriendGiveReputation, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.OldWorldClassisTreasureBoxGet, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.SimulationOperate, EventCategory.Basic);
		_0024BfA.set_Item(GameEventIdDefine.SimulationRecuitActor, EventCategory.Basic);
	}

	public List<EventCategory> _0024LHb(int p1)
	{
		List<EventCategory> list = new List<EventCategory>();
		int num = 1;
		for (int i = num; i <= 1023; i += num)
		{
			if ((num & p1) > 0)
			{
				EventCategory item = (EventCategory)num;
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
			num <<= 1;
		}
		return list;
	}

	public EventCategory _0024mHb(List<GameEventIdDefine> p1)
	{
		EventCategory eventCategory = EventCategory.Invalid;
		if (p1 == null || p1.Count == 0)
		{
			return eventCategory;
		}
		foreach (GameEventIdDefine item in p1)
		{
			EventCategory eventCategory2 = _0024MHb(item);
			if (eventCategory2 != EventCategory.Invalid)
			{
				eventCategory |= eventCategory2;
			}
		}
		return eventCategory;
	}

	public EventCategory _0024MHb(GameEventIdDefine p1)
	{
		if (!_0024BfA.TryGetValue(p1, out var value))
		{
			return EventCategory.Invalid;
		}
		return value;
	}
}
