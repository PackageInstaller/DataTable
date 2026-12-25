using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Protocol;
using BlackJack.ToolUtil;
using FixMath.NET;
using Google.Protobuf;
using Google.Protobuf.Collections;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common.PBTransformers;

public static class PBTransformer
{
	private static readonly DateTime _0024hCb = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	public static AbyssReappearLevelInfo _0024Ewb(ProAbyssReappearLevelInfo p1)
	{
		return new AbyssReappearLevelInfo(p1.LevelId)
		{
			TopDamage = p1.TopDamage,
			RewardRelatedValue = p1.RewardRelatedValue,
			ClaimedTopRewardIndex = p1.ClaimedTopRewardIndex
		};
	}

	public static ProAbyssReappearLevelInfo _0024fwb(AbyssReappearLevelInfo p1)
	{
		return new ProAbyssReappearLevelInfo
		{
			LevelId = p1.LevelId,
			TopDamage = p1.TopDamage,
			RewardRelatedValue = p1.RewardRelatedValue,
			ClaimedTopRewardIndex = p1.ClaimedTopRewardIndex
		};
	}

	public static AbyssReappearLevelCompletedInfo _0024Fwb(ProAbyssReappearLevelCompletedInfo p1)
	{
		AbyssReappearLevelCompletedInfo abyssReappearLevelCompletedInfo = new AbyssReappearLevelCompletedInfo();
		foreach (ProCharSimpleInfo completedTopDamageCharInfo in p1.CompletedTopDamageCharInfos)
		{
			CharSimpleInfo item = _0024vyb(completedTopDamageCharInfo);
			abyssReappearLevelCompletedInfo.CompletedTopDamageCharInfos.Add(item);
		}
		return abyssReappearLevelCompletedInfo;
	}

	public static ProAbyssReappearLevelCompletedInfo _0024gwb(AbyssReappearLevelCompletedInfo p1)
	{
		ProAbyssReappearLevelCompletedInfo proAbyssReappearLevelCompletedInfo = new ProAbyssReappearLevelCompletedInfo();
		foreach (CharSimpleInfo completedTopDamageCharInfo in p1.CompletedTopDamageCharInfos)
		{
			ProCharSimpleInfo item = _0024Vyb(completedTopDamageCharInfo);
			proAbyssReappearLevelCompletedInfo.CompletedTopDamageCharInfos.Add(item);
		}
		return proAbyssReappearLevelCompletedInfo;
	}

	public static AbysslChallengeOpenLevelInfo _0024Gwb(ProAbysslChallengeOpenLevelInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		AbysslChallengeOpenLevelInfo abysslChallengeOpenLevelInfo = new AbysslChallengeOpenLevelInfo();
		abysslChallengeOpenLevelInfo.LevelId = p1.LevelId;
		abysslChallengeOpenLevelInfo.StartTime = new DateTime(p1.StartTime);
		abysslChallengeOpenLevelInfo.EndTime = new DateTime(p1.EndTime);
		abysslChallengeOpenLevelInfo.AffixIds.AddRange(p1.AffixIds);
		return abysslChallengeOpenLevelInfo;
	}

	public static ProAbysslChallengeOpenLevelInfo _0024hwb(AbysslChallengeOpenLevelInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProAbysslChallengeOpenLevelInfo proAbysslChallengeOpenLevelInfo = new ProAbysslChallengeOpenLevelInfo();
		proAbysslChallengeOpenLevelInfo.StartTime = p1.StartTime.Ticks;
		proAbysslChallengeOpenLevelInfo.EndTime = p1.EndTime.Ticks;
		proAbysslChallengeOpenLevelInfo.LevelId = p1.LevelId;
		proAbysslChallengeOpenLevelInfo.AffixIds.AddRange(p1.AffixIds);
		return proAbysslChallengeOpenLevelInfo;
	}

	public static AbysslChallengeLevelCompletedInfo _0024Hwb(ProAbysslChallengeLevelCompletedInfo p1)
	{
		AbysslChallengeLevelCompletedInfo abysslChallengeLevelCompletedInfo = new AbysslChallengeLevelCompletedInfo();
		foreach (ProCharSimpleInfo completedTopDamageCharInfo in p1.CompletedTopDamageCharInfos)
		{
			abysslChallengeLevelCompletedInfo.CompletedCharSimpleInfos.Add(_0024vyb(completedTopDamageCharInfo));
		}
		foreach (ProAbysslChallengeCompletedTopDamageCharInfos oldCompletedTopDamageCharInfo in p1.OldCompletedTopDamageCharInfos)
		{
			List<CharSimpleInfo> list = new List<CharSimpleInfo>();
			foreach (ProCharSimpleInfo charInfo in oldCompletedTopDamageCharInfo.CharInfos)
			{
				CharSimpleInfo item = _0024vyb(charInfo);
				list.Add(item);
			}
			abysslChallengeLevelCompletedInfo.OldCompletedCharSimpleInfos.set_Item(oldCompletedTopDamageCharInfo.RankIndex, list);
		}
		foreach (ProPlayerTeamBattleFormationReInforceItem reInforceSkill in p1.ReInforceSkills)
		{
			abysslChallengeLevelCompletedInfo.ReInforceSkills.Add(_0024ZWb(reInforceSkill));
		}
		foreach (ProAbysslChallengeCompletedTopDamageReInforceSkills oldReInforceSkill in p1.OldReInforceSkills)
		{
			List<PlayerTeamBattleFormationInfo.ReInforceItem> list2 = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
			foreach (ProPlayerTeamBattleFormationReInforceItem reInforceSkill2 in oldReInforceSkill.ReInforceSkills)
			{
				PlayerTeamBattleFormationInfo.ReInforceItem item2 = _0024ZWb(reInforceSkill2);
				list2.Add(item2);
			}
			abysslChallengeLevelCompletedInfo.OldReInforceSkills.set_Item(oldReInforceSkill.RankIndex, list2);
		}
		abysslChallengeLevelCompletedInfo.RankIndex = p1.RankIndex;
		return abysslChallengeLevelCompletedInfo;
	}

	public static ProAbysslChallengeLevelCompletedInfo _0024iwb(AbysslChallengeLevelCompletedInfo p1)
	{
		ProAbysslChallengeLevelCompletedInfo proAbysslChallengeLevelCompletedInfo = new ProAbysslChallengeLevelCompletedInfo();
		foreach (CharSimpleInfo completedCharSimpleInfo in p1.CompletedCharSimpleInfos)
		{
			proAbysslChallengeLevelCompletedInfo.CompletedTopDamageCharInfos.Add(_0024Vyb(completedCharSimpleInfo));
		}
		foreach (KeyValuePair<int, List<CharSimpleInfo>> oldCompletedCharSimpleInfo in p1.OldCompletedCharSimpleInfos)
		{
			ProAbysslChallengeCompletedTopDamageCharInfos proAbysslChallengeCompletedTopDamageCharInfos = new ProAbysslChallengeCompletedTopDamageCharInfos();
			proAbysslChallengeCompletedTopDamageCharInfos.RankIndex = oldCompletedCharSimpleInfo.Key;
			foreach (CharSimpleInfo item in oldCompletedCharSimpleInfo.Value)
			{
				proAbysslChallengeCompletedTopDamageCharInfos.CharInfos.Add(_0024Vyb(item));
			}
			proAbysslChallengeLevelCompletedInfo.OldCompletedTopDamageCharInfos.Add(proAbysslChallengeCompletedTopDamageCharInfos);
		}
		foreach (PlayerTeamBattleFormationInfo.ReInforceItem reInforceSkill in p1.ReInforceSkills)
		{
			proAbysslChallengeLevelCompletedInfo.ReInforceSkills.Add(_0024axb(reInforceSkill));
		}
		foreach (KeyValuePair<int, List<PlayerTeamBattleFormationInfo.ReInforceItem>> oldReInforceSkill in p1.OldReInforceSkills)
		{
			ProAbysslChallengeCompletedTopDamageReInforceSkills proAbysslChallengeCompletedTopDamageReInforceSkills = new ProAbysslChallengeCompletedTopDamageReInforceSkills();
			proAbysslChallengeCompletedTopDamageReInforceSkills.RankIndex = oldReInforceSkill.Key;
			foreach (PlayerTeamBattleFormationInfo.ReInforceItem item2 in oldReInforceSkill.Value)
			{
				proAbysslChallengeCompletedTopDamageReInforceSkills.ReInforceSkills.Add(_0024axb(item2));
			}
			proAbysslChallengeLevelCompletedInfo.OldReInforceSkills.Add(proAbysslChallengeCompletedTopDamageReInforceSkills);
		}
		proAbysslChallengeLevelCompletedInfo.RankIndex = p1.RankIndex;
		return proAbysslChallengeLevelCompletedInfo;
	}

	public static AbyssChallengeRoundGlobalInfo _0024Iwb(ProAbyssChallengeRoundGlobalInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		AbyssChallengeRoundGlobalInfo abyssChallengeRoundGlobalInfo = new AbyssChallengeRoundGlobalInfo();
		abyssChallengeRoundGlobalInfo.Round = p1.Round;
		abyssChallengeRoundGlobalInfo.IsLoopReset = p1.IsLoopReset;
		abyssChallengeRoundGlobalInfo.FirstHalfConfId = p1.FirstHalfConfId;
		abyssChallengeRoundGlobalInfo.FirstBattlePoolId = p1.FirstBattlePoolId;
		abyssChallengeRoundGlobalInfo.FirstRandomEffectIds.AddRange(p1.FirstRandomEffectIds);
		abyssChallengeRoundGlobalInfo.SecondHalfConfId = p1.SecondHalfConfId;
		abyssChallengeRoundGlobalInfo.SecondBattleSceneId = p1.SecondBattleSceneId;
		foreach (ProDictionary achievementRandomEffect in p1.AchievementRandomEffects)
		{
			abyssChallengeRoundGlobalInfo.AchievementRandomEffects.set_Item(achievementRandomEffect.Key, achievementRandomEffect.Value);
		}
		foreach (ProDictionary firstHalfRandomEffect in p1.FirstHalfRandomEffects)
		{
			abyssChallengeRoundGlobalInfo.FirstHalfRandomEffects.set_Item(firstHalfRandomEffect.Key, firstHalfRandomEffect.Value);
		}
		foreach (ProAbyssChallengePosEffectInfo secondPosEffect in p1.SecondPosEffects)
		{
			AbyssChallengePosEffectInfo item = new AbyssChallengePosEffectInfo
			{
				Sign = (ActorSign)secondPosEffect.Sign,
				Career = (CareerType)secondPosEffect.Career
			};
			abyssChallengeRoundGlobalInfo.SecondPosEffects.Add(item);
		}
		abyssChallengeRoundGlobalInfo.StartTime = new DateTime(p1.StartTime);
		abyssChallengeRoundGlobalInfo.EndTime = new DateTime(p1.EndTime);
		abyssChallengeRoundGlobalInfo.RankTypeP1 = p1.RankTypeP1;
		return abyssChallengeRoundGlobalInfo;
	}

	public static ProAbyssChallengeRoundGlobalInfo _0024jwb(AbyssChallengeRoundGlobalInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProAbyssChallengeRoundGlobalInfo proAbyssChallengeRoundGlobalInfo = new ProAbyssChallengeRoundGlobalInfo();
		proAbyssChallengeRoundGlobalInfo.Round = p1.Round;
		proAbyssChallengeRoundGlobalInfo.IsLoopReset = p1.IsLoopReset;
		proAbyssChallengeRoundGlobalInfo.FirstHalfConfId = p1.FirstHalfConfId;
		proAbyssChallengeRoundGlobalInfo.FirstBattlePoolId = p1.FirstBattlePoolId;
		proAbyssChallengeRoundGlobalInfo.FirstRandomEffectIds.AddRange(p1.FirstRandomEffectIds);
		proAbyssChallengeRoundGlobalInfo.SecondHalfConfId = p1.SecondHalfConfId;
		proAbyssChallengeRoundGlobalInfo.SecondBattleSceneId = p1.SecondBattleSceneId;
		foreach (KeyValuePair<int, int> achievementRandomEffect in p1.AchievementRandomEffects)
		{
			ProDictionary item = new ProDictionary
			{
				Key = achievementRandomEffect.Key,
				Value = achievementRandomEffect.Value
			};
			proAbyssChallengeRoundGlobalInfo.AchievementRandomEffects.Add(item);
		}
		foreach (KeyValuePair<int, int> firstHalfRandomEffect in p1.FirstHalfRandomEffects)
		{
			ProDictionary item2 = new ProDictionary
			{
				Key = firstHalfRandomEffect.Key,
				Value = firstHalfRandomEffect.Value
			};
			proAbyssChallengeRoundGlobalInfo.FirstHalfRandomEffects.Add(item2);
		}
		foreach (AbyssChallengePosEffectInfo secondPosEffect in p1.SecondPosEffects)
		{
			ProAbyssChallengePosEffectInfo item3 = new ProAbyssChallengePosEffectInfo
			{
				Sign = (int)secondPosEffect.Sign,
				Career = (int)secondPosEffect.Career
			};
			proAbyssChallengeRoundGlobalInfo.SecondPosEffects.Add(item3);
		}
		proAbyssChallengeRoundGlobalInfo.StartTime = p1.StartTime.Ticks;
		proAbyssChallengeRoundGlobalInfo.EndTime = p1.EndTime.Ticks;
		proAbyssChallengeRoundGlobalInfo.RankTypeP1 = p1.RankTypeP1;
		return proAbyssChallengeRoundGlobalInfo;
	}

	public static AbyssChallengeRoundInfo _0024Jwb(ProAbyssChallengeCurRoundInfo p1)
	{
		if (p1 == null || p1.BaseInfo == null)
		{
			return null;
		}
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = new AbyssChallengeRoundInfo();
		abyssChallengeRoundInfo.Round = p1.BaseInfo.Round;
		abyssChallengeRoundInfo.FirstHalfConfId = p1.BaseInfo.FirstHalfConfId;
		abyssChallengeRoundInfo.FirstBattlePoolId = p1.BaseInfo.FirstBattlePoolId;
		abyssChallengeRoundInfo.FirstRandomEffectIds.AddRange(p1.BaseInfo.FirstRandomEffectIds);
		abyssChallengeRoundInfo.SecondHalfConfId = p1.BaseInfo.SecondHalfConfId;
		abyssChallengeRoundInfo.SecondBattleSceneId = p1.BaseInfo.SecondBattleSceneId;
		foreach (ProDictionary achievementRandomEffect in p1.BaseInfo.AchievementRandomEffects)
		{
			abyssChallengeRoundInfo.AchievementRandomEffects.set_Item(achievementRandomEffect.Key, achievementRandomEffect.Value);
		}
		foreach (ProDictionary firstHalfRandomEffect in p1.BaseInfo.FirstHalfRandomEffects)
		{
			abyssChallengeRoundInfo.FirstHalfRandomEffects.set_Item(firstHalfRandomEffect.Key, firstHalfRandomEffect.Value);
		}
		foreach (ProAbyssChallengePosEffectInfo secondPosEffect in p1.BaseInfo.SecondPosEffects)
		{
			AbyssChallengePosEffectInfo item = new AbyssChallengePosEffectInfo
			{
				Sign = (ActorSign)secondPosEffect.Sign,
				Career = (CareerType)secondPosEffect.Career
			};
			abyssChallengeRoundInfo.SecondPosEffects.Add(item);
		}
		abyssChallengeRoundInfo.StartTime = new DateTime(p1.BaseInfo.StartTime);
		abyssChallengeRoundInfo.EndTime = new DateTime(p1.BaseInfo.EndTime);
		abyssChallengeRoundInfo.RankTypeP1 = p1.BaseInfo.RankTypeP1;
		abyssChallengeRoundInfo.FirstHalfPass = p1.FirstHalfPass;
		abyssChallengeRoundInfo.FirstHalfRewardGet = p1.FirstHalfRewardGet;
		foreach (ProCharSimpleInfo firstHalfCharSimpleInfo in p1.FirstHalfCharSimpleInfos)
		{
			CharSimpleInfo item2 = _0024vyb(firstHalfCharSimpleInfo);
			abyssChallengeRoundInfo.FirstHalfCharSimpleInfos.Add(item2);
		}
		abyssChallengeRoundInfo.FirstHalfAchievementIds.AddRange(p1.FirstHalfAchievementIds);
		abyssChallengeRoundInfo.SecondTopDamage = p1.SecondTopDamage;
		abyssChallengeRoundInfo.SecondFormationCharIds.AddRange(p1.SecondFormationCharIds);
		abyssChallengeRoundInfo.SecondCompetedInfo = _0024Kwb(p1.SecondCompetedInfo);
		abyssChallengeRoundInfo.WeekSweepTimes = p1.WeekSweepTimes;
		abyssChallengeRoundInfo.TotalSweepTimes = p1.TotalSweepTimes;
		abyssChallengeRoundInfo.SweepRewardNum = p1.SweepRewardNum;
		abyssChallengeRoundInfo.NextWeeklyRefreshTime = new DateTime(p1.NextWeeklyRefreshTime);
		return abyssChallengeRoundInfo;
	}

	public static ProAbyssChallengeCurRoundInfo _0024kwb(AbyssChallengeRoundInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProAbyssChallengeCurRoundInfo proAbyssChallengeCurRoundInfo = new ProAbyssChallengeCurRoundInfo();
		proAbyssChallengeCurRoundInfo.BaseInfo = _0024jwb(p1);
		proAbyssChallengeCurRoundInfo.FirstHalfPass = p1.FirstHalfPass;
		proAbyssChallengeCurRoundInfo.FirstHalfRewardGet = p1.FirstHalfRewardGet;
		foreach (CharSimpleInfo firstHalfCharSimpleInfo in p1.FirstHalfCharSimpleInfos)
		{
			ProCharSimpleInfo item = _0024Vyb(firstHalfCharSimpleInfo);
			proAbyssChallengeCurRoundInfo.FirstHalfCharSimpleInfos.Add(item);
		}
		proAbyssChallengeCurRoundInfo.FirstHalfAchievementIds.AddRange(p1.FirstHalfAchievementIds);
		proAbyssChallengeCurRoundInfo.SecondTopDamage = p1.SecondTopDamage;
		proAbyssChallengeCurRoundInfo.SecondFormationCharIds.AddRange(p1.SecondFormationCharIds);
		proAbyssChallengeCurRoundInfo.SecondCompetedInfo = _0024lwb(p1.SecondCompetedInfo);
		proAbyssChallengeCurRoundInfo.WeekSweepTimes = p1.WeekSweepTimes;
		proAbyssChallengeCurRoundInfo.TotalSweepTimes = p1.TotalSweepTimes;
		proAbyssChallengeCurRoundInfo.SweepRewardNum = p1.SweepRewardNum;
		proAbyssChallengeCurRoundInfo.NextWeeklyRefreshTime = p1.NextWeeklyRefreshTime.Ticks;
		return proAbyssChallengeCurRoundInfo;
	}

	public static AbysslChallengeNewHardCompletedInfo _0024Kwb(ProAbysslChallengeNewHardCompletedInfo p1)
	{
		AbysslChallengeNewHardCompletedInfo abysslChallengeNewHardCompletedInfo = new AbysslChallengeNewHardCompletedInfo();
		foreach (ProCharSimpleInfo charSimpleInfo in p1.CharSimpleInfos)
		{
			abysslChallengeNewHardCompletedInfo.CharSimpleInfos.Add(_0024vyb(charSimpleInfo));
		}
		foreach (ProPlayerTeamBattleFormationReInforceItem reInforceSkill in p1.ReInforceSkills)
		{
			abysslChallengeNewHardCompletedInfo.ReInforceSkills.Add(_0024ZWb(reInforceSkill));
		}
		return abysslChallengeNewHardCompletedInfo;
	}

	public static ProAbysslChallengeNewHardCompletedInfo _0024lwb(AbysslChallengeNewHardCompletedInfo p1)
	{
		ProAbysslChallengeNewHardCompletedInfo proAbysslChallengeNewHardCompletedInfo = new ProAbysslChallengeNewHardCompletedInfo();
		foreach (CharSimpleInfo charSimpleInfo in p1.CharSimpleInfos)
		{
			proAbysslChallengeNewHardCompletedInfo.CharSimpleInfos.Add(_0024Vyb(charSimpleInfo));
		}
		foreach (PlayerTeamBattleFormationInfo.ReInforceItem reInforceSkill in p1.ReInforceSkills)
		{
			proAbysslChallengeNewHardCompletedInfo.ReInforceSkills.Add(_0024axb(reInforceSkill));
		}
		return proAbysslChallengeNewHardCompletedInfo;
	}

	public static ActivityCampUnitInfo _0024Lwb(ProActivityCampInfo p1)
	{
		return new ActivityCampUnitInfo(p1.Id)
		{
			Exp = p1.Exp,
			Level = p1.Level,
			LastLevelRank = p1.LastLevelRank
		};
	}

	public static ProActivityCampInfo _0024mwb(ActivityCampUnitInfo p1)
	{
		return new ProActivityCampInfo
		{
			Id = p1.Id,
			Level = p1.Level,
			Exp = p1.Exp,
			LastLevelRank = p1.LastLevelRank
		};
	}

	public static ActivityOperationInCampInfo _0024Mwb(ProActivityOperationInfo p1)
	{
		return new ActivityOperationInCampInfo(p1.OperationId)
		{
			CharInCampId = p1.CharInCampId,
			SelectIndex = (sbyte)p1.SelectIndex
		};
	}

	public static ProActivityOperationInfo _0024nwb(ActivityOperationInCampInfo p1)
	{
		return new ProActivityOperationInfo
		{
			OperationId = p1.Id,
			CharInCampId = p1.CharInCampId,
			SelectIndex = p1.SelectIndex
		};
	}

	public static ArenaPlayerInfo _0024Nwb(ProArenaPlayerInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ArenaPlayerInfo arenaPlayerInfo = new ArenaPlayerInfo();
		arenaPlayerInfo.IsInitialized = p1.IsInitialized;
		arenaPlayerInfo.IsFirstRobotCompleted = p1.IsFirstRobotCompleted;
		arenaPlayerInfo.Season = p1.Season;
		arenaPlayerInfo.IsRoundRobin = p1.IsRoundRobin;
		arenaPlayerInfo.Round = p1.Round;
		arenaPlayerInfo.Level = p1.Level;
		arenaPlayerInfo.RewardReceivedLevel.AddRange(p1.RewardReceivedLevel);
		arenaPlayerInfo.Exp = p1.Exp;
		arenaPlayerInfo.BetCoin = p1.BetCoin;
		arenaPlayerInfo.OwnBattleMapIds.AddRange(p1.OwnBattleIds);
		arenaPlayerInfo.LevelId = p1.ArenaLevelId;
		arenaPlayerInfo.Points = (ushort)p1.ArenaPoints;
		arenaPlayerInfo.VictoryPoints = p1.VictoryPoints;
		arenaPlayerInfo.ReceivedVictoryPointsRewardIndexes.AddRange(p1.ReceivedVictoryPointsRewardIndexs);
		arenaPlayerInfo.ConsecutiveVictoryTimes = p1.ConsecutiveVictoryTimes;
		arenaPlayerInfo.ThisWeekTotalBattleTimes = p1.ThisWeekTotalBattleTimes;
		arenaPlayerInfo.ThisWeekVictoryTimes = p1.ThisWeekVictoryTimes;
		arenaPlayerInfo.NextFlushOpponentTime = new DateTime(p1.NextFlushOpponentTime);
		arenaPlayerInfo.TodaySweepCount = p1.TodaySweepCount;
		arenaPlayerInfo.TicketCount = p1.ArenaTicketCount;
		arenaPlayerInfo.ManualFlushOpponentTimes = p1.ManualFlushOpponentTimes;
		arenaPlayerInfo.BoughtTicketTimes = p1.BoughtTicketTimes;
		arenaPlayerInfo.CurDefensiveBattleMapId = p1.CurDefensiveBattleMapId;
		arenaPlayerInfo.DefendAchievementReceivedIds.AddRange(p1.DefendAchievementReceivedIds);
		arenaPlayerInfo.NextLevelRewardBattleMapIds.AddRange(p1.NextLevelRewardBattleMapIds);
		arenaPlayerInfo.SharedBattleRecordTimes = p1.SharedBattleRecordTimes;
		arenaPlayerInfo.DefendExp = p1.DefendExp;
		arenaPlayerInfo.MineRank = p1.MineRank;
		foreach (ProArenaCharActionInfo attackActionInfo in p1.AttackActionInfos)
		{
			arenaPlayerInfo.AttackCharActionInfos.Add(_0024Pwb(attackActionInfo));
		}
		arenaPlayerInfo.CompletedAchievementIds.AddRange(p1.CompletedAchievementIds);
		foreach (ProDictionary defendAchievementId2SuccessTime in p1.DefendAchievementId2SuccessTimes)
		{
			arenaPlayerInfo.DefendMapId2SuccessTimes.set_Item(defendAchievementId2SuccessTime.Key, defendAchievementId2SuccessTime.Value);
		}
		foreach (ProArenaDefensiveInfo defensiveInfo in p1.DefensiveInfos)
		{
			arenaPlayerInfo.BattleMap2Defensive.set_Item(defensiveInfo.ArenaBattleId, _0024Owb(defensiveInfo));
		}
		foreach (ProArenaPlayerSimpleInfo opponent in p1.Opponents)
		{
			arenaPlayerInfo.Opponents.Add(_0024swb(opponent));
		}
		return arenaPlayerInfo;
	}

	public static ProArenaPlayerInfo _0024owb(ArenaPlayerInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProArenaPlayerInfo proArenaPlayerInfo = new ProArenaPlayerInfo();
		proArenaPlayerInfo.IsInitialized = p1.IsInitialized;
		proArenaPlayerInfo.IsFirstRobotCompleted = p1.IsFirstRobotCompleted;
		proArenaPlayerInfo.Season = p1.Season;
		proArenaPlayerInfo.IsRoundRobin = p1.IsRoundRobin;
		proArenaPlayerInfo.Round = p1.Round;
		proArenaPlayerInfo.Level = p1.Level;
		proArenaPlayerInfo.RewardReceivedLevel.AddRange(p1.RewardReceivedLevel);
		proArenaPlayerInfo.Exp = p1.Exp;
		proArenaPlayerInfo.BetCoin = p1.BetCoin;
		proArenaPlayerInfo.OwnBattleIds.AddRange(p1.OwnBattleMapIds);
		proArenaPlayerInfo.ArenaLevelId = p1.LevelId;
		proArenaPlayerInfo.ArenaPoints = p1.Points;
		proArenaPlayerInfo.VictoryPoints = p1.VictoryPoints;
		proArenaPlayerInfo.ReceivedVictoryPointsRewardIndexs.AddRange(p1.ReceivedVictoryPointsRewardIndexes);
		proArenaPlayerInfo.ConsecutiveVictoryTimes = p1.ConsecutiveVictoryTimes;
		proArenaPlayerInfo.ThisWeekTotalBattleTimes = p1.ThisWeekTotalBattleTimes;
		proArenaPlayerInfo.ThisWeekVictoryTimes = p1.ThisWeekVictoryTimes;
		proArenaPlayerInfo.NextFlushOpponentTime = p1.NextFlushOpponentTime.Ticks;
		proArenaPlayerInfo.TodaySweepCount = p1.TodaySweepCount;
		proArenaPlayerInfo.ArenaTicketCount = p1.TicketCount;
		proArenaPlayerInfo.ManualFlushOpponentTimes = p1.ManualFlushOpponentTimes;
		proArenaPlayerInfo.BoughtTicketTimes = p1.BoughtTicketTimes;
		proArenaPlayerInfo.CurDefensiveBattleMapId = p1.CurDefensiveBattleMapId;
		proArenaPlayerInfo.DefendAchievementReceivedIds.AddRange(p1.DefendAchievementReceivedIds);
		proArenaPlayerInfo.NextLevelRewardBattleMapIds.AddRange(p1.NextLevelRewardBattleMapIds);
		proArenaPlayerInfo.SharedBattleRecordTimes = p1.SharedBattleRecordTimes;
		proArenaPlayerInfo.DefendExp = p1.DefendExp;
		proArenaPlayerInfo.MineRank = p1.MineRank;
		foreach (ArenaPlayerCharActionInfo attackCharActionInfo in p1.AttackCharActionInfos)
		{
			proArenaPlayerInfo.AttackActionInfos.Add(_0024qwb(attackCharActionInfo));
		}
		proArenaPlayerInfo.CompletedAchievementIds.AddRange(proArenaPlayerInfo.CompletedAchievementIds);
		foreach (KeyValuePair<int, int> defendMapId2SuccessTime in p1.DefendMapId2SuccessTimes)
		{
			ProDictionary item = new ProDictionary
			{
				Key = defendMapId2SuccessTime.Key,
				Value = defendMapId2SuccessTime.Value
			};
			proArenaPlayerInfo.DefendAchievementId2SuccessTimes.Add(item);
		}
		foreach (ArenaPlayerSimpleInfo opponent in p1.Opponents)
		{
			proArenaPlayerInfo.Opponents.Add(_0024Rwb(opponent));
		}
		foreach (KeyValuePair<int, ArenaDefensiveInfo> item2 in p1.BattleMap2Defensive)
		{
			proArenaPlayerInfo.DefensiveInfos.Add(_0024pwb(item2.Value));
		}
		return proArenaPlayerInfo;
	}

	public static ArenaDefensiveInfo _0024Owb(ProArenaDefensiveInfo p1)
	{
		ArenaDefensiveInfo arenaDefensiveInfo = new ArenaDefensiveInfo();
		arenaDefensiveInfo.ArenaBattleId = p1.ArenaBattleId;
		arenaDefensiveInfo.BattleAssistId = p1.BattleAssistId;
		foreach (ProArenaCharActionInfo defenderCharactere in p1.DefenderCharacteres)
		{
			arenaDefensiveInfo.CharActionInfos.Add(_0024Pwb(defenderCharactere));
		}
		return arenaDefensiveInfo;
	}

	public static ProArenaDefensiveInfo _0024pwb(ArenaDefensiveInfo p1)
	{
		ProArenaDefensiveInfo proArenaDefensiveInfo = new ProArenaDefensiveInfo();
		proArenaDefensiveInfo.ArenaBattleId = p1.ArenaBattleId;
		proArenaDefensiveInfo.BattleAssistId = p1.BattleAssistId;
		foreach (ArenaPlayerCharActionInfo charActionInfo in p1.CharActionInfos)
		{
			proArenaDefensiveInfo.DefenderCharacteres.Add(_0024qwb(charActionInfo));
		}
		return proArenaDefensiveInfo;
	}

	public static ArenaPlayerCharActionInfo _0024Pwb(ProArenaCharActionInfo p1)
	{
		ArenaPlayerCharActionInfo arenaPlayerCharActionInfo = new ArenaPlayerCharActionInfo();
		arenaPlayerCharActionInfo.CharId = p1.CharId;
		arenaPlayerCharActionInfo.ActionPositionIndex = p1.ActionPositionIndex;
		arenaPlayerCharActionInfo.ActionValue = p1.ActionValue;
		arenaPlayerCharActionInfo.SelectActiveSkills.AddRange(p1.SelectActiveSkills);
		arenaPlayerCharActionInfo.SelectPassiveSkills.AddRange(p1.SelectPassiveSkills);
		return arenaPlayerCharActionInfo;
	}

	public static ProArenaCharActionInfo _0024qwb(ArenaPlayerCharActionInfo p1)
	{
		ProArenaCharActionInfo proArenaCharActionInfo = new ProArenaCharActionInfo();
		proArenaCharActionInfo.CharId = p1.CharId;
		proArenaCharActionInfo.ActionPositionIndex = p1.ActionPositionIndex;
		proArenaCharActionInfo.ActionValue = p1.ActionValue;
		proArenaCharActionInfo.SelectActiveSkills.AddRange(p1.SelectActiveSkills);
		proArenaCharActionInfo.SelectPassiveSkills.AddRange(p1.SelectPassiveSkills);
		return proArenaCharActionInfo;
	}

	public static ArenaBattleInfo _0024Qwb(ProArenaBattleInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ArenaBattleInfo arenaBattleInfo = new ArenaBattleInfo();
		arenaBattleInfo.ExpiredTime = new DateTime(p1.BattleExpiredTime);
		arenaBattleInfo.Difficulty = (ArenaOpponentDifficulty)p1.OpponentIndex;
		arenaBattleInfo.Snapshot.ArenaBattleId = p1.ArenaBattleId;
		arenaBattleInfo.Snapshot.BattleAssistId = p1.BattleAssistId;
		arenaBattleInfo.Snapshot.PlayerInfo = _0024swb(p1.OpponentInfo);
		arenaBattleInfo.IsAutoBattle = p1.IsAutoBattle;
		arenaBattleInfo.Status = (ArenaBattleReportStatus)p1.Status;
		foreach (ProPlayerTeamBattleFormationMember member in p1.Members)
		{
			arenaBattleInfo.Snapshot.Members.Add(_0024vWb(member));
		}
		return arenaBattleInfo;
	}

	public static ProArenaBattleInfo _0024rwb(ArenaBattleInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProArenaBattleInfo proArenaBattleInfo = new ProArenaBattleInfo();
		proArenaBattleInfo.BattleExpiredTime = p1.ExpiredTime.Ticks;
		proArenaBattleInfo.OpponentIndex = (int)p1.Difficulty;
		proArenaBattleInfo.IsAutoBattle = p1.IsAutoBattle;
		proArenaBattleInfo.BattleAssistId = p1.Snapshot.BattleAssistId;
		proArenaBattleInfo.ArenaBattleId = p1.Snapshot.ArenaBattleId;
		proArenaBattleInfo.Status = (int)p1.Status;
		proArenaBattleInfo.OpponentInfo = _0024Rwb(p1.Snapshot.PlayerInfo);
		foreach (PlayerTeamBattleFormationInfo.Item member in p1.Snapshot.Members)
		{
			proArenaBattleInfo.Members.Add(_0024wWb(member));
		}
		return proArenaBattleInfo;
	}

	public static ProArenaPlayerSimpleInfo _0024Rwb(ArenaPlayerSimpleInfo p1)
	{
		ProArenaPlayerSimpleInfo proArenaPlayerSimpleInfo = new ProArenaPlayerSimpleInfo();
		proArenaPlayerSimpleInfo.SimpeInfo = new ProPlayerSimplestInfo();
		proArenaPlayerSimpleInfo.SimpeInfo.PlayerName = p1.Name;
		proArenaPlayerSimpleInfo.SimpeInfo.PlayerLevel = p1.Level;
		proArenaPlayerSimpleInfo.SimpeInfo.UserId = p1.UserId;
		proArenaPlayerSimpleInfo.SimpeInfo.HeadIcon = p1.HeadIcon;
		proArenaPlayerSimpleInfo.SimpeInfo.EquipTitleId = p1.EquipTitle;
		proArenaPlayerSimpleInfo.SimpeInfo.BattleShowIcon = p1.BattleShowIcon;
		proArenaPlayerSimpleInfo.ArenaPoints = p1.ArenaPoints;
		proArenaPlayerSimpleInfo.DefensiveBattlePower = p1.DefensiveBattlePower;
		return proArenaPlayerSimpleInfo;
	}

	public static ArenaPlayerSimpleInfo _0024swb(ProArenaPlayerSimpleInfo p1)
	{
		return new ArenaPlayerSimpleInfo
		{
			Name = p1.SimpeInfo.PlayerName,
			Level = p1.SimpeInfo.PlayerLevel,
			UserId = p1.SimpeInfo.UserId,
			HeadIcon = p1.SimpeInfo.HeadIcon,
			BattleShowIcon = p1.SimpeInfo.BattleShowIcon,
			EquipTitle = p1.SimpeInfo.EquipTitleId,
			ArenaPoints = (ushort)p1.ArenaPoints,
			DefensiveBattlePower = p1.DefensiveBattlePower
		};
	}

	public static ProArenaTopRankPlayer _0024Swb(ArenaTopRankPlayer p1)
	{
		ProArenaTopRankPlayer proArenaTopRankPlayer = new ProArenaTopRankPlayer();
		proArenaTopRankPlayer.SimpeInfo = new ProPlayerSimplestInfo();
		proArenaTopRankPlayer.SimpeInfo.PlayerName = p1.Name;
		proArenaTopRankPlayer.SimpeInfo.HeadIcon = p1.HeadIcon;
		proArenaTopRankPlayer.SimpeInfo.PlayerLevel = p1.Level;
		proArenaTopRankPlayer.SimpeInfo.BattleShowIcon = p1.BattleShowIcon;
		proArenaTopRankPlayer.ArenaLevel = p1.LevelId;
		proArenaTopRankPlayer.ArenaPoints = p1.ArenaPoints;
		return proArenaTopRankPlayer;
	}

	public static ArenaTopRankPlayer _0024twb(ProArenaTopRankPlayer p1)
	{
		return new ArenaTopRankPlayer
		{
			Name = p1.SimpeInfo.PlayerName,
			HeadIcon = p1.SimpeInfo.HeadIcon,
			Level = p1.SimpeInfo.PlayerLevel,
			LevelId = (byte)p1.ArenaLevel,
			ArenaPoints = (ushort)p1.ArenaPoints,
			BattleShowIcon = p1.SimpeInfo.BattleShowIcon
		};
	}

	public static ProArenaTopRankUserSummary _0024Twb(ArenaTopRankUserSummary p1)
	{
		return new ProArenaTopRankUserSummary
		{
			UserSummary = _0024VaB(p1.UserSummary),
			ArenaLevel = p1.LevelId,
			ArenaPoints = p1.ArenaPoints
		};
	}

	public static ArenaTopRankUserSummary _0024uwb(ProArenaTopRankUserSummary p1)
	{
		return new ArenaTopRankUserSummary
		{
			UserSummary = _0024waB(p1.UserSummary),
			LevelId = (byte)p1.ArenaLevel,
			ArenaPoints = (ushort)p1.ArenaPoints
		};
	}

	public static ArenaBattleReportInfo _0024Uwb(ProArenaBattleReportInfo p1)
	{
		return new ArenaBattleReportInfo
		{
			InstanceId = p1.InstanceId,
			IsFought = p1.IsFought,
			IsAutoBattle = p1.IsAutoBattle,
			ArenaBattleId = p1.ArenaBattleId,
			Status = (ArenaBattleReportStatus)p1.Status,
			Difficulty = (ArenaOpponentDifficulty)p1.Difficulty,
			CreateTime = p1.CreateTime,
			AttackerInfo = _0024wwb(p1.AttackerInfo),
			DefenderInfo = _0024wwb(p1.DefenderInfo),
			BattleReportVersion = p1.BattleReportVersion
		};
	}

	public static ProArenaBattleReportInfo _0024vwb(ArenaBattleReportInfo p1)
	{
		return new ProArenaBattleReportInfo
		{
			InstanceId = p1.InstanceId,
			IsFought = p1.IsFought,
			IsAutoBattle = p1.IsAutoBattle,
			ArenaBattleId = p1.ArenaBattleId,
			Status = (int)p1.Status,
			Difficulty = (int)p1.Difficulty,
			CreateTime = p1.CreateTime,
			AttackerInfo = _0024Vwb(p1.AttackerInfo),
			DefenderInfo = _0024Vwb(p1.DefenderInfo),
			BattleReportVersion = p1.BattleReportVersion
		};
	}

	public static ProArenaReportPlayerSimpleInfo _0024Vwb(ArenaReportPlayerSimpleInfo p1)
	{
		ProArenaReportPlayerSimpleInfo proArenaReportPlayerSimpleInfo = new ProArenaReportPlayerSimpleInfo();
		proArenaReportPlayerSimpleInfo.SimpleInfo = new ProPlayerSimplestInfo();
		proArenaReportPlayerSimpleInfo.SimpleInfo.UserId = p1.UserId;
		proArenaReportPlayerSimpleInfo.SimpleInfo.PlayerName = p1.Name;
		proArenaReportPlayerSimpleInfo.SimpleInfo.HeadIcon = p1.HeadIcon;
		proArenaReportPlayerSimpleInfo.SimpleInfo.PlayerLevel = p1.Level;
		proArenaReportPlayerSimpleInfo.SimpleInfo.EquipTitleId = p1.EquipTitle;
		proArenaReportPlayerSimpleInfo.GotArenaPoints = p1.GotArenaPoints;
		proArenaReportPlayerSimpleInfo.SimpleInfo.BattleShowIcon = p1.BattleShowIcon;
		return proArenaReportPlayerSimpleInfo;
	}

	public static ArenaReportPlayerSimpleInfo _0024wwb(ProArenaReportPlayerSimpleInfo p1)
	{
		return new ArenaReportPlayerSimpleInfo
		{
			UserId = p1.SimpleInfo.UserId,
			Name = p1.SimpleInfo.PlayerName,
			HeadIcon = p1.SimpleInfo.HeadIcon,
			Level = p1.SimpleInfo.PlayerLevel,
			EquipTitle = p1.SimpleInfo.EquipTitleId,
			GotArenaPoints = p1.GotArenaPoints,
			BattleShowIcon = p1.SimpleInfo.BattleShowIcon
		};
	}

	public static ProArenaHistoryInfo _0024Wwb(ArenaSeasonHistoryInfo p1)
	{
		return new ProArenaHistoryInfo
		{
			SeasonId = p1.SeasonId,
			Round = p1.Round,
			LevelId = p1.LevelId,
			ArenaPoints = p1.ArenaPoints
		};
	}

	public static ArenaSeasonHistoryInfo _0024xwb(ProArenaHistoryInfo p1)
	{
		return new ArenaSeasonHistoryInfo
		{
			SeasonId = p1.SeasonId,
			Round = p1.Round,
			LevelId = p1.LevelId,
			ArenaPoints = (ushort)p1.ArenaPoints
		};
	}

	public static BackFlowHeadlinesInfo _0024Xwb(ProBackFlowHeadlinesInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BackFlowHeadlinesInfo backFlowHeadlinesInfo = new BackFlowHeadlinesInfo();
		backFlowHeadlinesInfo.ActivityId = p1.ActivityId;
		backFlowHeadlinesInfo.ItemIds.AddRange(p1.ItemIds);
		backFlowHeadlinesInfo.ReceivedRewardItemIds.AddRange(p1.ReceivedRewardItemIds);
		return backFlowHeadlinesInfo;
	}

	public static ProBackFlowHeadlinesInfo _0024ywb(BackFlowHeadlinesInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProBackFlowHeadlinesInfo proBackFlowHeadlinesInfo = new ProBackFlowHeadlinesInfo();
		proBackFlowHeadlinesInfo.ActivityId = p1.ActivityId;
		proBackFlowHeadlinesInfo.ItemIds.AddRange(p1.ItemIds);
		proBackFlowHeadlinesInfo.ReceivedRewardItemIds.AddRange(p1.ReceivedRewardItemIds);
		return proBackFlowHeadlinesInfo;
	}

	public static BagItem _0024Ywb(ProBagItemInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ItemType itemType = (ItemType)p1.ItemType;
		BagItem bagItem;
		switch (itemType)
		{
		case ItemType.ItemType_Soul:
		{
			if (p1.SoulInfo == null)
			{
				DebugUtility._0024WDb("proInfo.SoulInfo null id:" + p1.ID);
				return new BagItem((ItemType)p1.ItemType, p1.ID, p1.Count);
			}
			SoulItemInfo soulItemInfo = new SoulItemInfo(itemType, p1.ID, p1.SoulInfo.InstanceId);
			soulItemInfo.Level = p1.SoulInfo.Level;
			soulItemInfo.Exp = p1.SoulInfo.Exp;
			soulItemInfo.PreDiscard = p1.SoulInfo.PreDiscard;
			soulItemInfo.Label = p1.SoulInfo.Label;
			soulItemInfo.m_redefineLockPropertyId = p1.SoulInfo.RedefineLockPropertyId;
			foreach (ProPropertyInfo advanceProperty in p1.SoulInfo.AdvanceProperties)
			{
				CommonPropertyInfo item = new CommonPropertyInfo
				{
					Id = (PropertiesId)advanceProperty.PropertyId,
					Value = advanceProperty.Value
				};
				soulItemInfo.AdvanceProperties.Add(item);
			}
			bagItem = soulItemInfo;
			break;
		}
		case ItemType.ItemType_EnchantmentScroll:
		case ItemType.ItemType_HomeSceneCustomizeObject:
		case ItemType.ItemType_FabaoLinbao:
			bagItem = new InstanceBagItem((ItemType)p1.ItemType, p1.ID, p1.InstanceInfo.InstanceId);
			break;
		case ItemType.ItemType_HuanShouCrystal:
			if (p1.SBSectHuanShouCrystalInfo == null)
			{
				DebugUtility._0024WDb("proInfo.SBSectHuanShouCrystalInfo null id:" + p1.ID);
				return new BagItem((ItemType)p1.ItemType, p1.ID, p1.Count);
			}
			bagItem = new SBSectHuanShouCrystalItemInfo(itemType, p1.ID, p1.SBSectHuanShouCrystalInfo.InstanceId)
			{
				InstanceInfo = _0024efB(p1.SBSectHuanShouCrystalInfo.InstanceInfo)
			};
			break;
		default:
			bagItem = new BagItem((ItemType)p1.ItemType, p1.ID, p1.Count);
			break;
		}
		bagItem.IsLocked = p1.IsLocked;
		return bagItem;
	}

	public static ProBagItemInfo _0024zwb(BagItem p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProBagItemInfo proBagItemInfo = new ProBagItemInfo();
		switch (p1.m_type)
		{
		case ItemType.ItemType_Soul:
		{
			SoulItemInfo soulItemInfo = p1 as SoulItemInfo;
			proBagItemInfo.SoulInfo = new ProSoulItemInfo();
			proBagItemInfo.SoulInfo.InstanceId = soulItemInfo.InstanceId;
			proBagItemInfo.SoulInfo.Level = soulItemInfo.Level;
			proBagItemInfo.SoulInfo.Exp = soulItemInfo.Exp;
			proBagItemInfo.SoulInfo.Label = soulItemInfo.Label;
			proBagItemInfo.SoulInfo.PreDiscard = soulItemInfo.PreDiscard;
			proBagItemInfo.SoulInfo.RedefineLockPropertyId = soulItemInfo.m_redefineLockPropertyId;
			ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(soulItemInfo.Level);
			for (int i = 0; i < soulItemInfo.AdvanceProperties.Count; i++)
			{
				CommonPropertyInfo commonPropertyInfo = soulItemInfo.AdvanceProperties.get_Item(i);
				int value = 0;
				if (configDataSoulLevelInfo.UnlockCount > i)
				{
					value = commonPropertyInfo.Value;
				}
				ProPropertyInfo item = new ProPropertyInfo
				{
					PropertyId = (int)commonPropertyInfo.Id,
					Value = value
				};
				proBagItemInfo.SoulInfo.AdvanceProperties.Add(item);
			}
			break;
		}
		case ItemType.ItemType_EnchantmentScroll:
		case ItemType.ItemType_HomeSceneCustomizeObject:
		case ItemType.ItemType_FabaoLinbao:
			proBagItemInfo.InstanceInfo = new ProInstanceBagItemInfo();
			proBagItemInfo.InstanceInfo.InstanceId = p1.InstanceId;
			break;
		case ItemType.ItemType_HuanShouCrystal:
		{
			SBSectHuanShouCrystalItemInfo sBSectHuanShouCrystalItemInfo = p1 as SBSectHuanShouCrystalItemInfo;
			proBagItemInfo.SBSectHuanShouCrystalInfo = new ProSBSectHuanShouCrystalItemInfo();
			proBagItemInfo.SBSectHuanShouCrystalInfo.InstanceId = p1.InstanceId;
			proBagItemInfo.SBSectHuanShouCrystalInfo.InstanceInfo = _0024EfB(sBSectHuanShouCrystalItemInfo.InstanceInfo);
			break;
		}
		}
		proBagItemInfo.ItemType = (int)p1.m_type;
		proBagItemInfo.ID = p1.m_itemId;
		proBagItemInfo.Count = p1.m_count;
		proBagItemInfo.IsLocked = p1.IsLocked;
		return proBagItemInfo;
	}

	public static List<BagItem> _0024Zwb(IEnumerable<ProBagItemInfo> p1)
	{
		List<BagItem> list = new List<BagItem>();
		foreach (ProBagItemInfo item in p1)
		{
			list.Add(_0024Ywb(item));
		}
		return list;
	}

	public static List<ProBagItemInfo> _0024aWb(IEnumerable<BagItem> p1)
	{
		List<ProBagItemInfo> list = new List<ProBagItemInfo>();
		foreach (BagItem item in p1)
		{
			list.Add(_0024zwb(item));
		}
		return list;
	}

	public static ProItemInfo _0024AWb(ItemInfo p1)
	{
		return new ProItemInfo
		{
			ItemType = (int)p1.ItemType,
			ID = p1.ItemId,
			Count = p1.Count
		};
	}

	public static List<ProItemInfo> _0024bWb(IEnumerable<ItemInfo> p1)
	{
		List<ProItemInfo> list = new List<ProItemInfo>();
		foreach (ItemInfo item in p1)
		{
			list.Add(_0024AWb(item));
		}
		return list;
	}

	public static ItemInfo _0024BWb(ProItemInfo p1)
	{
		return new ItemInfo
		{
			ItemType = (ItemType)p1.ItemType,
			ItemId = p1.ID,
			Count = p1.Count
		};
	}

	public static List<ItemInfo> _0024cWb(IEnumerable<ProItemInfo> p1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (ProItemInfo item in p1)
		{
			list.Add(_0024BWb(item));
		}
		return list;
	}

	public static ProBaoQingTianQuestionInfo _0024CWb(BaoQingTianQuestionInfo p1)
	{
		return new ProBaoQingTianQuestionInfo
		{
			Id = p1.Id,
			IsCompleted = p1.IsCompleted
		};
	}

	public static BaoQingTianQuestionInfo _0024dWb(ProBaoQingTianQuestionInfo p1)
	{
		return new BaoQingTianQuestionInfo
		{
			Id = p1.Id,
			IsCompleted = p1.IsCompleted
		};
	}

	public static ProBaoQingTianCaseInfo _0024DWb(BaoQingTianCaseInfo p1)
	{
		ProBaoQingTianCaseInfo proBaoQingTianCaseInfo = new ProBaoQingTianCaseInfo();
		proBaoQingTianCaseInfo.Id = p1.Id;
		proBaoQingTianCaseInfo.CaseDescriptIds.AddRange(p1.CaseDescriptIds);
		proBaoQingTianCaseInfo.NoteIds.AddRange(p1.NoteIds);
		proBaoQingTianCaseInfo.QuestionClueIds.AddRange(p1.QuestionClueIds);
		foreach (BaoQingTianQuestionInfo questionInfo in p1.QuestionInfos)
		{
			proBaoQingTianCaseInfo.QuestionInfos.Add(_0024CWb(questionInfo));
		}
		proBaoQingTianCaseInfo.IsCompletedCourtBattle = p1.IsCompletedCourtBattle;
		return proBaoQingTianCaseInfo;
	}

	public static BaoQingTianCaseInfo _0024eWb(ProBaoQingTianCaseInfo p1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = new BaoQingTianCaseInfo();
		baoQingTianCaseInfo.Id = p1.Id;
		baoQingTianCaseInfo.CaseDescriptIds.AddRange(p1.CaseDescriptIds);
		baoQingTianCaseInfo.NoteIds.AddRange(p1.NoteIds);
		baoQingTianCaseInfo.QuestionClueIds.AddRange(p1.QuestionClueIds);
		foreach (ProBaoQingTianQuestionInfo questionInfo in p1.QuestionInfos)
		{
			baoQingTianCaseInfo.QuestionInfos.Add(_0024dWb(questionInfo));
		}
		baoQingTianCaseInfo.IsCompletedCourtBattle = p1.IsCompletedCourtBattle;
		return baoQingTianCaseInfo;
	}

	public static IEnumerable<IBattleCommand> _0024EWb(IEnumerable<ProBattleCommand> p1)
	{
		List<IBattleCommand> list = new List<IBattleCommand>(p1.Count());
		foreach (ProBattleCommand item in p1)
		{
			list.Add(_0024FWb(item));
		}
		return list;
	}

	public static ProBattleCommand _0024fWb(IBattleCommand p1)
	{
		return new ProBattleCommand
		{
			StepNum = p1._0024sId(),
			rawBattleCommand = _0024gWb(p1._0024RId())
		};
	}

	public static IBattleCommand _0024FWb(ProBattleCommand p1)
	{
		return new BattleCommand(_0024GWb(p1.rawBattleCommand), p1.StepNum);
	}

	public static ProRawBattleCommand _0024gWb(IRawBattleCommand p1)
	{
		ProRawBattleCommand proRawBattleCommand = new ProRawBattleCommand();
		proRawBattleCommand.CommandId = (int)p1._0024rId();
		switch (p1._0024rId())
		{
		case BattleCommandType.SetPlayerActorInFormation:
		{
			RawBattleCommandSetPlayerActorInFormation rawBattleCommandSetPlayerActorInFormation = p1 as RawBattleCommandSetPlayerActorInFormation;
			ProRawBattleCommandSetActorInFormation proRawBattleCommandSetActorInFormation = new ProRawBattleCommandSetActorInFormation();
			proRawBattleCommandSetActorInFormation.ControllerId = (int)rawBattleCommandSetPlayerActorInFormation._0024QId();
			proRawBattleCommandSetActorInFormation.CharInstanceInfo = _0024Bxb(rawBattleCommandSetPlayerActorInFormation.CharInstanceInfo);
			proRawBattleCommandSetActorInFormation.Location = _0024RWb(rawBattleCommandSetPlayerActorInFormation.Location);
			proRawBattleCommand.CommandBody = proRawBattleCommandSetActorInFormation.ToByteArray();
			break;
		}
		case BattleCommandType.RemovePlayerActorInFormation:
		{
			RawBattleCommandRemovePlayerActorInFormation rawBattleCommandRemovePlayerActorInFormation = p1 as RawBattleCommandRemovePlayerActorInFormation;
			ProRawBattleCommandRemoveActorInFormation proRawBattleCommandRemoveActorInFormation = new ProRawBattleCommandRemoveActorInFormation();
			proRawBattleCommandRemoveActorInFormation.ControllerId = (int)rawBattleCommandRemovePlayerActorInFormation._0024QId();
			proRawBattleCommandRemoveActorInFormation.ActorId = rawBattleCommandRemovePlayerActorInFormation.ActorId;
			proRawBattleCommand.CommandBody = proRawBattleCommandRemoveActorInFormation.ToByteArray();
			break;
		}
		case BattleCommandType.MovePlayerActorInFormation:
		{
			RawBattleCommandMovePlayerActorInFormation rawBattleCommandMovePlayerActorInFormation = p1 as RawBattleCommandMovePlayerActorInFormation;
			ProRawBattleCommandMoveActorInFormation proRawBattleCommandMoveActorInFormation = new ProRawBattleCommandMoveActorInFormation();
			proRawBattleCommandMoveActorInFormation.ControllerId = (int)p1._0024QId();
			proRawBattleCommandMoveActorInFormation.ActorId = rawBattleCommandMovePlayerActorInFormation.ActorId;
			proRawBattleCommandMoveActorInFormation.Location = _0024RWb(rawBattleCommandMovePlayerActorInFormation.Location);
			proRawBattleCommand.CommandBody = proRawBattleCommandMoveActorInFormation.ToByteArray();
			break;
		}
		case BattleCommandType.FormationConfirm:
		{
			RawBattleCommandFormationConfirm rawBattleCommandFormationConfirm = p1 as RawBattleCommandFormationConfirm;
			ProRawBattleCommandFormationConfirm proRawBattleCommandFormationConfirm = new ProRawBattleCommandFormationConfirm();
			proRawBattleCommandFormationConfirm.ControllerId = (int)rawBattleCommandFormationConfirm._0024QId();
			proRawBattleCommandFormationConfirm.ExecuteTime = rawBattleCommandFormationConfirm.ExecuteTime;
			proRawBattleCommand.CommandBody = proRawBattleCommandFormationConfirm.ToByteArray();
			break;
		}
		case BattleCommandType.CancelFormationConfirm:
		{
			RawBattleCommandCancelFormationConfirm rawBattleCommandCancelFormationConfirm = p1 as RawBattleCommandCancelFormationConfirm;
			ProRawBattleCommandCancelFormationConfirm proRawBattleCommandCancelFormationConfirm = new ProRawBattleCommandCancelFormationConfirm();
			proRawBattleCommandCancelFormationConfirm.ControllerId = (int)rawBattleCommandCancelFormationConfirm._0024QId();
			proRawBattleCommand.CommandBody = proRawBattleCommandCancelFormationConfirm.ToByteArray();
			break;
		}
		case BattleCommandType.SelectSkill:
		{
			RawBattleCommandActorSelectSkill rawBattleCommandActorSelectSkill = p1 as RawBattleCommandActorSelectSkill;
			ProRawBattleCommandActorSelectSkill proRawBattleCommandActorSelectSkill = new ProRawBattleCommandActorSelectSkill();
			proRawBattleCommandActorSelectSkill.ControllerId = (int)rawBattleCommandActorSelectSkill._0024QId();
			proRawBattleCommandActorSelectSkill.ActorId = rawBattleCommandActorSelectSkill.ActorId;
			proRawBattleCommandActorSelectSkill.SkillType = (int)rawBattleCommandActorSelectSkill.SkillType;
			proRawBattleCommandActorSelectSkill.SkillId = rawBattleCommandActorSelectSkill.SkillId;
			proRawBattleCommandActorSelectSkill.IsSelect = rawBattleCommandActorSelectSkill.IsSelect;
			proRawBattleCommand.CommandBody = proRawBattleCommandActorSelectSkill.ToByteArray();
			break;
		}
		case BattleCommandType.CastSkill:
		{
			RawBattleCommandActorCastSkill rawBattleCommandActorCastSkill = p1 as RawBattleCommandActorCastSkill;
			ProRawBattleCommandCastSkill proRawBattleCommandCastSkill = new ProRawBattleCommandCastSkill();
			proRawBattleCommandCastSkill.ControllerId = (int)rawBattleCommandActorCastSkill._0024QId();
			proRawBattleCommandCastSkill.FightStep = rawBattleCommandActorCastSkill.FightStep;
			proRawBattleCommandCastSkill.ActorId = rawBattleCommandActorCastSkill.ActorId;
			proRawBattleCommandCastSkill.SkillId = rawBattleCommandActorCastSkill.SkillId;
			proRawBattleCommandCastSkill.MoveLocation = _0024RWb(rawBattleCommandActorCastSkill.MoveLocation);
			proRawBattleCommandCastSkill.CastLocation1 = _0024RWb(rawBattleCommandActorCastSkill.CastLocation1);
			proRawBattleCommandCastSkill.CastLocation2 = _0024RWb(rawBattleCommandActorCastSkill.CastLocation2);
			proRawBattleCommandCastSkill.UsedPublicInputTimeOut = rawBattleCommandActorCastSkill.UsedPublicInputTimeOut;
			proRawBattleCommandCastSkill.ExecuteTime = rawBattleCommandActorCastSkill.ExecuteTime;
			proRawBattleCommand.CommandBody = proRawBattleCommandCastSkill.ToByteArray();
			break;
		}
		case BattleCommandType.Wait:
		{
			RawBattleCommandActorWait rawBattleCommandActorWait = p1 as RawBattleCommandActorWait;
			ProRawBattleCommandWait proRawBattleCommandWait = new ProRawBattleCommandWait();
			proRawBattleCommandWait.FightStep = rawBattleCommandActorWait.FightStep;
			proRawBattleCommandWait.ControllerId = (int)rawBattleCommandActorWait._0024QId();
			proRawBattleCommandWait.ActorId = rawBattleCommandActorWait.ActorId;
			proRawBattleCommandWait.MoveLocation = _0024RWb(rawBattleCommandActorWait.MoveLocation);
			proRawBattleCommandWait.UsedPublicInputTimeOut = rawBattleCommandActorWait.UsedPublicInputTimeOut;
			proRawBattleCommandWait.ExecuteTime = rawBattleCommandActorWait.ExecuteTime;
			proRawBattleCommand.CommandBody = proRawBattleCommandWait.ToByteArray();
			break;
		}
		case BattleCommandType.SetTrusteeship:
		{
			RawBattleCommandSetTrusteeship rawBattleCommandSetTrusteeship = p1 as RawBattleCommandSetTrusteeship;
			ProRawBattleCommandSetTrusteeship proRawBattleCommandSetTrusteeship = new ProRawBattleCommandSetTrusteeship();
			proRawBattleCommandSetTrusteeship.ControllerId = (int)rawBattleCommandSetTrusteeship._0024QId();
			proRawBattleCommandSetTrusteeship.IsTrusteeship = rawBattleCommandSetTrusteeship.IsTrusteeship;
			proRawBattleCommand.CommandBody = proRawBattleCommandSetTrusteeship.ToByteArray();
			break;
		}
		case BattleCommandType.GiveUp:
		{
			RawBattleCommandGiveUp rawBattleCommandGiveUp = p1 as RawBattleCommandGiveUp;
			ProRawBattleCommandGiveUp proRawBattleCommandGiveUp = new ProRawBattleCommandGiveUp();
			proRawBattleCommandGiveUp.ControllerId = (int)rawBattleCommandGiveUp._0024QId();
			proRawBattleCommandGiveUp.GiveUpType = (int)rawBattleCommandGiveUp.GiveUpType;
			proRawBattleCommand.CommandBody = proRawBattleCommandGiveUp.ToByteArray();
			break;
		}
		case BattleCommandType.SetBattleAssist:
		{
			RawBattleCommandSetBattleAssist rawBattleCommandSetBattleAssist = p1 as RawBattleCommandSetBattleAssist;
			ProRawBattleCommandSetBattleAssist proRawBattleCommandSetBattleAssist = new ProRawBattleCommandSetBattleAssist();
			proRawBattleCommandSetBattleAssist.ControllerId = (int)rawBattleCommandSetBattleAssist._0024QId();
			proRawBattleCommandSetBattleAssist.BattleAssistId = rawBattleCommandSetBattleAssist.BattleAssistId;
			proRawBattleCommand.CommandBody = proRawBattleCommandSetBattleAssist.ToByteArray();
			break;
		}
		case BattleCommandType.ConnectStatusUpdate:
		{
			RawBattleCommandConnectStatusUpdate rawBattleCommandConnectStatusUpdate = p1 as RawBattleCommandConnectStatusUpdate;
			ProRawBattleCommandConnectStatusUpdate proRawBattleCommandConnectStatusUpdate = new ProRawBattleCommandConnectStatusUpdate();
			proRawBattleCommandConnectStatusUpdate.ControllerId = (int)rawBattleCommandConnectStatusUpdate._0024QId();
			proRawBattleCommandConnectStatusUpdate.IsConnected = rawBattleCommandConnectStatusUpdate.IsConnected;
			proRawBattleCommand.CommandBody = proRawBattleCommandConnectStatusUpdate.ToByteArray();
			break;
		}
		case BattleCommandType.StartTeamQuitVote:
		{
			RawBattleCommandStartTeamQuitVote rawBattleCommandStartTeamQuitVote = p1 as RawBattleCommandStartTeamQuitVote;
			ProRawBattleCommandStartTeamQuitVote proRawBattleCommandStartTeamQuitVote = new ProRawBattleCommandStartTeamQuitVote();
			proRawBattleCommandStartTeamQuitVote.ControllerId = (int)rawBattleCommandStartTeamQuitVote._0024QId();
			proRawBattleCommand.CommandBody = proRawBattleCommandStartTeamQuitVote.ToByteArray();
			break;
		}
		case BattleCommandType.JoinTeamQuitVote:
		{
			RawBattleCommandJoinTeamQuitVote rawBattleCommandJoinTeamQuitVote = p1 as RawBattleCommandJoinTeamQuitVote;
			ProRawBattleCommandJoinTeamQuitVote proRawBattleCommandJoinTeamQuitVote = new ProRawBattleCommandJoinTeamQuitVote();
			proRawBattleCommandJoinTeamQuitVote.ControllerId = (int)rawBattleCommandJoinTeamQuitVote._0024QId();
			proRawBattleCommandJoinTeamQuitVote.Status = (int)rawBattleCommandJoinTeamQuitVote.Status;
			proRawBattleCommand.CommandBody = proRawBattleCommandJoinTeamQuitVote.ToByteArray();
			break;
		}
		case BattleCommandType.GetReady:
		{
			RawBattleCommandGetReady rawBattleCommandGetReady = p1 as RawBattleCommandGetReady;
			ProRawBattleCommandGetReady proRawBattleCommandGetReady = new ProRawBattleCommandGetReady();
			proRawBattleCommandGetReady.ControllerId = (int)rawBattleCommandGetReady._0024QId();
			proRawBattleCommandGetReady.GetReadyTime = rawBattleCommandGetReady.GetReadyTime;
			proRawBattleCommand.CommandBody = proRawBattleCommandGetReady.ToByteArray();
			break;
		}
		case BattleCommandType.BanPick:
		{
			RawBattleCommandBanPick rawBattleCommandBanPick = p1 as RawBattleCommandBanPick;
			ProRawBattleCommandBanPick proRawBattleCommandBanPick = new ProRawBattleCommandBanPick
			{
				ControllerId = (int)rawBattleCommandBanPick._0024QId(),
				BanPickType = rawBattleCommandBanPick.BanPickType,
				UsedPublicBanPickTimeOut = rawBattleCommandBanPick.UsedPublicBanPickTimeOut
			};
			proRawBattleCommandBanPick.TargetCharIds.AddRange(rawBattleCommandBanPick.TargetCharIds);
			proRawBattleCommandBanPick.ExecuteTime = rawBattleCommandBanPick.ExecuteTime;
			foreach (CharInstanceInfo pickedCharInfo in rawBattleCommandBanPick.PickedCharInfos)
			{
				proRawBattleCommandBanPick.PickedCharInfos.Add(_0024Bxb(pickedCharInfo));
			}
			proRawBattleCommand.CommandBody = proRawBattleCommandBanPick.ToByteArray();
			break;
		}
		case BattleCommandType.SetFirstAction:
		{
			RawBattleCommandSetFirstAction rawBattleCommandSetFirstAction = p1 as RawBattleCommandSetFirstAction;
			ProRawBattleCommandSetFirstAction message = new ProRawBattleCommandSetFirstAction
			{
				ControllerId = (int)rawBattleCommandSetFirstAction._0024QId(),
				IsFirstAction = rawBattleCommandSetFirstAction.IsFirstAction,
				ExecuteTime = rawBattleCommandSetFirstAction.ExecuteTime
			};
			proRawBattleCommand.CommandBody = message.ToByteArray();
			break;
		}
		case BattleCommandType.UpdatePrepareTeam:
		{
			RawBattleCommandUpdatePrepareTeam rawBattleCommandUpdatePrepareTeam = p1 as RawBattleCommandUpdatePrepareTeam;
			ProRawBattleCommandUpdatePrepareTeam proRawBattleCommandUpdatePrepareTeam = new ProRawBattleCommandUpdatePrepareTeam
			{
				ControllerId = (int)rawBattleCommandUpdatePrepareTeam._0024QId(),
				ExecuteTime = rawBattleCommandUpdatePrepareTeam.ExecuteTime
			};
			proRawBattleCommandUpdatePrepareTeam.BoxCharIds.AddRange(rawBattleCommandUpdatePrepareTeam.BoxCharIds);
			proRawBattleCommand.CommandBody = proRawBattleCommandUpdatePrepareTeam.ToByteArray();
			break;
		}
		case BattleCommandType.CardExchangeHandCard:
		{
			RawBattleCommandCardExchangeHandCard rawBattleCommandCardExchangeHandCard = p1 as RawBattleCommandCardExchangeHandCard;
			ProRawBattleCommandCardExchangeHandCard proRawBattleCommandCardExchangeHandCard = new ProRawBattleCommandCardExchangeHandCard();
			proRawBattleCommandCardExchangeHandCard.ControllerId = (int)rawBattleCommandCardExchangeHandCard._0024QId();
			List<int> instanceCardIds = rawBattleCommandCardExchangeHandCard.InstanceCardIds;
			if (instanceCardIds != null && instanceCardIds.Count > 0)
			{
				proRawBattleCommandCardExchangeHandCard.InstanceCardIds.AddRange(instanceCardIds);
			}
			proRawBattleCommandCardExchangeHandCard.ExecuteTime = rawBattleCommandCardExchangeHandCard.ExecuteTime;
			proRawBattleCommand.CommandBody = proRawBattleCommandCardExchangeHandCard.ToByteArray();
			break;
		}
		case BattleCommandType.CardPlayCard:
		{
			RawBattleCommandCardPlayCard rawBattleCommandCardPlayCard = p1 as RawBattleCommandCardPlayCard;
			ProRawBattleCommandCardPlayCard proRawBattleCommandCardPlayCard = new ProRawBattleCommandCardPlayCard();
			proRawBattleCommandCardPlayCard.ControllerId = (int)rawBattleCommandCardPlayCard._0024QId();
			proRawBattleCommandCardPlayCard.Param1 = _0024RWb(rawBattleCommandCardPlayCard.Pos1);
			proRawBattleCommandCardPlayCard.Param2 = _0024RWb(rawBattleCommandCardPlayCard.Pos2);
			proRawBattleCommandCardPlayCard.CardInstanceId = rawBattleCommandCardPlayCard.CardInstanceId;
			proRawBattleCommandCardPlayCard.FightStep = rawBattleCommandCardPlayCard.FightStep;
			proRawBattleCommandCardPlayCard.ExtraIntParam = rawBattleCommandCardPlayCard.ExtraIntParam;
			proRawBattleCommand.CommandBody = proRawBattleCommandCardPlayCard.ToByteArray();
			break;
		}
		case BattleCommandType.CardEndTurn:
		{
			RawBattleCommandCardEndTurn rawBattleCommandCardEndTurn = p1 as RawBattleCommandCardEndTurn;
			ProRawBattleCommandCardEndTurn proRawBattleCommandCardEndTurn = new ProRawBattleCommandCardEndTurn();
			proRawBattleCommandCardEndTurn.ControllerId = (int)rawBattleCommandCardEndTurn._0024QId();
			proRawBattleCommandCardEndTurn.TeamId = rawBattleCommandCardEndTurn.TeamId;
			proRawBattleCommandCardEndTurn.FightStep = rawBattleCommandCardEndTurn.FightStep;
			proRawBattleCommandCardEndTurn.NextTurnInputTimeout = rawBattleCommandCardEndTurn.NextTurnInputTimeout;
			proRawBattleCommandCardEndTurn.ExecuteTime = rawBattleCommandCardEndTurn.ExecuteTime;
			proRawBattleCommand.CommandBody = proRawBattleCommandCardEndTurn.ToByteArray();
			break;
		}
		case BattleCommandType.CardCastMonsterRefinerSpell:
		{
			RawBattleCommandCardCastMonsterRefinerSpell rawBattleCommandCardCastMonsterRefinerSpell = p1 as RawBattleCommandCardCastMonsterRefinerSpell;
			ProRawBattleCommandCardCastMonsterRefinerSpell proRawBattleCommandCardCastMonsterRefinerSpell = new ProRawBattleCommandCardCastMonsterRefinerSpell();
			proRawBattleCommandCardCastMonsterRefinerSpell.ControllerId = (int)rawBattleCommandCardCastMonsterRefinerSpell._0024QId();
			proRawBattleCommandCardCastMonsterRefinerSpell.Param1 = _0024RWb(rawBattleCommandCardCastMonsterRefinerSpell.Pos1);
			proRawBattleCommandCardCastMonsterRefinerSpell.Param2 = _0024RWb(rawBattleCommandCardCastMonsterRefinerSpell.Pos2);
			proRawBattleCommandCardCastMonsterRefinerSpell.FightStep = rawBattleCommandCardCastMonsterRefinerSpell.FightStep;
			proRawBattleCommandCardCastMonsterRefinerSpell.ExtraIntParam = rawBattleCommandCardCastMonsterRefinerSpell.ExtraIntParam;
			proRawBattleCommand.CommandBody = proRawBattleCommandCardCastMonsterRefinerSpell.ToByteArray();
			break;
		}
		case BattleCommandType.GMCmd:
		{
			RawBattleCommandGMCmd rawBattleCommandGMCmd = p1 as RawBattleCommandGMCmd;
			ProRawBattleCommandGMCmd proRawBattleCommandGMCmd = new ProRawBattleCommandGMCmd();
			proRawBattleCommandGMCmd.ControllerId = (int)rawBattleCommandGMCmd._0024QId();
			proRawBattleCommandGMCmd.FightStep = rawBattleCommandGMCmd.FightStep;
			proRawBattleCommandGMCmd.StrCmd = rawBattleCommandGMCmd.StrCmd;
			proRawBattleCommand.CommandBody = proRawBattleCommandGMCmd.ToByteArray();
			break;
		}
		case BattleCommandType.SetReInforceActorInFormation:
		{
			RawBattleCommandSetReInforceActorInFormation rawBattleCommandSetReInforceActorInFormation = p1 as RawBattleCommandSetReInforceActorInFormation;
			ProRawBattleCommandSetReInforceActorInFormation proRawBattleCommandSetReInforceActorInFormation = new ProRawBattleCommandSetReInforceActorInFormation();
			proRawBattleCommandSetReInforceActorInFormation.ControllerId = (int)rawBattleCommandSetReInforceActorInFormation._0024QId();
			proRawBattleCommandSetReInforceActorInFormation.CharId = rawBattleCommandSetReInforceActorInFormation.CharId;
			proRawBattleCommandSetReInforceActorInFormation.SkillId = rawBattleCommandSetReInforceActorInFormation.SkillId;
			proRawBattleCommandSetReInforceActorInFormation.SkinId = rawBattleCommandSetReInforceActorInFormation.SkinId;
			proRawBattleCommandSetReInforceActorInFormation.Star = rawBattleCommandSetReInforceActorInFormation.Star;
			proRawBattleCommand.CommandBody = proRawBattleCommandSetReInforceActorInFormation.ToByteArray();
			break;
		}
		case BattleCommandType.RemoveReInforceActorInFormation:
		{
			RawBattleCommandRemoveReInforceActorInFormation rawBattleCommandRemoveReInforceActorInFormation = p1 as RawBattleCommandRemoveReInforceActorInFormation;
			ProRawBattleCommandRemoveReInforceActorInFormation proRawBattleCommandRemoveReInforceActorInFormation = new ProRawBattleCommandRemoveReInforceActorInFormation();
			proRawBattleCommandRemoveReInforceActorInFormation.ControllerId = (int)rawBattleCommandRemoveReInforceActorInFormation._0024QId();
			proRawBattleCommandRemoveReInforceActorInFormation.CharId = rawBattleCommandRemoveReInforceActorInFormation.CharId;
			proRawBattleCommandRemoveReInforceActorInFormation.SkillId = rawBattleCommandRemoveReInforceActorInFormation.SkillId;
			proRawBattleCommand.CommandBody = proRawBattleCommandRemoveReInforceActorInFormation.ToByteArray();
			break;
		}
		case BattleCommandType.MoveReInforceActorInFormation:
		{
			RawBattleCommandMoveReInforceActorInFormation rawBattleCommandMoveReInforceActorInFormation = p1 as RawBattleCommandMoveReInforceActorInFormation;
			ProRawBattleCommandMoveReInforceActorInFormation proRawBattleCommandMoveReInforceActorInFormation = new ProRawBattleCommandMoveReInforceActorInFormation();
			proRawBattleCommandMoveReInforceActorInFormation.ControllerId = (int)rawBattleCommandMoveReInforceActorInFormation._0024QId();
			proRawBattleCommandMoveReInforceActorInFormation.SkillId1 = rawBattleCommandMoveReInforceActorInFormation.SkillId1;
			proRawBattleCommandMoveReInforceActorInFormation.SkillId2 = rawBattleCommandMoveReInforceActorInFormation.SkillId2;
			proRawBattleCommand.CommandBody = proRawBattleCommandMoveReInforceActorInFormation.ToByteArray();
			break;
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
		return proRawBattleCommand;
	}

	public static IRawBattleCommand _0024GWb(ProRawBattleCommand p1)
	{
		try
		{
			BattleCommandType commandId = (BattleCommandType)p1.CommandId;
			switch (commandId)
			{
			case BattleCommandType.SetPlayerActorInFormation:
			{
				ProRawBattleCommandSetActorInFormation proRawBattleCommandSetActorInFormation = _0024HWb<ProRawBattleCommandSetActorInFormation>(p1.CommandBody);
				return new RawBattleCommandSetPlayerActorInFormation((ControllerId)proRawBattleCommandSetActorInFormation.ControllerId, _0024Cxb(proRawBattleCommandSetActorInFormation.CharInstanceInfo), _0024rWb(proRawBattleCommandSetActorInFormation.Location));
			}
			case BattleCommandType.MovePlayerActorInFormation:
			{
				ProRawBattleCommandMoveActorInFormation proRawBattleCommandMoveActorInFormation = _0024HWb<ProRawBattleCommandMoveActorInFormation>(p1.CommandBody);
				return new RawBattleCommandMovePlayerActorInFormation((ControllerId)proRawBattleCommandMoveActorInFormation.ControllerId, proRawBattleCommandMoveActorInFormation.ActorId, _0024rWb(proRawBattleCommandMoveActorInFormation.Location));
			}
			case BattleCommandType.RemovePlayerActorInFormation:
			{
				ProRawBattleCommandRemoveActorInFormation proRawBattleCommandRemoveActorInFormation = _0024HWb<ProRawBattleCommandRemoveActorInFormation>(p1.CommandBody);
				return new RawBattleCommandRemovePlayerActorInFormation((ControllerId)proRawBattleCommandRemoveActorInFormation.ControllerId, proRawBattleCommandRemoveActorInFormation.ActorId);
			}
			case BattleCommandType.SelectSkill:
			{
				ProRawBattleCommandActorSelectSkill proRawBattleCommandActorSelectSkill = _0024HWb<ProRawBattleCommandActorSelectSkill>(p1.CommandBody);
				return new RawBattleCommandActorSelectSkill((ControllerId)proRawBattleCommandActorSelectSkill.ControllerId, proRawBattleCommandActorSelectSkill.ActorId, (SkillTypeEnum)proRawBattleCommandActorSelectSkill.SkillType, proRawBattleCommandActorSelectSkill.SkillId, proRawBattleCommandActorSelectSkill.IsSelect);
			}
			case BattleCommandType.FormationConfirm:
			{
				ProRawBattleCommandFormationConfirm proRawBattleCommandFormationConfirm = _0024HWb<ProRawBattleCommandFormationConfirm>(p1.CommandBody);
				return new RawBattleCommandFormationConfirm((ControllerId)proRawBattleCommandFormationConfirm.ControllerId)
				{
					ExecuteTime = proRawBattleCommandFormationConfirm.ExecuteTime
				};
			}
			case BattleCommandType.CancelFormationConfirm:
				return new RawBattleCommandCancelFormationConfirm((ControllerId)_0024HWb<ProRawBattleCommandCancelFormationConfirm>(p1.CommandBody).ControllerId);
			case BattleCommandType.Wait:
			{
				ProRawBattleCommandWait proRawBattleCommandWait = _0024HWb<ProRawBattleCommandWait>(p1.CommandBody);
				return new RawBattleCommandActorWait((ControllerId)proRawBattleCommandWait.ControllerId, proRawBattleCommandWait.FightStep, proRawBattleCommandWait.ActorId, _0024rWb(proRawBattleCommandWait.MoveLocation), proRawBattleCommandWait.UsedPublicInputTimeOut)
				{
					ExecuteTime = proRawBattleCommandWait.ExecuteTime
				};
			}
			case BattleCommandType.CastSkill:
			{
				ProRawBattleCommandCastSkill proRawBattleCommandCastSkill = _0024HWb<ProRawBattleCommandCastSkill>(p1.CommandBody);
				return new RawBattleCommandActorCastSkill((ControllerId)proRawBattleCommandCastSkill.ControllerId, proRawBattleCommandCastSkill.FightStep, proRawBattleCommandCastSkill.ActorId, proRawBattleCommandCastSkill.SkillId, _0024rWb(proRawBattleCommandCastSkill.MoveLocation), _0024rWb(proRawBattleCommandCastSkill.CastLocation1), _0024rWb(proRawBattleCommandCastSkill.CastLocation2), proRawBattleCommandCastSkill.UsedPublicInputTimeOut)
				{
					ExecuteTime = proRawBattleCommandCastSkill.ExecuteTime
				};
			}
			case BattleCommandType.SetTrusteeship:
			{
				ProRawBattleCommandSetTrusteeship proRawBattleCommandSetTrusteeship = _0024HWb<ProRawBattleCommandSetTrusteeship>(p1.CommandBody);
				return new RawBattleCommandSetTrusteeship((ControllerId)proRawBattleCommandSetTrusteeship.ControllerId, proRawBattleCommandSetTrusteeship.IsTrusteeship);
			}
			case BattleCommandType.SetBattleAssist:
			{
				ProRawBattleCommandSetBattleAssist proRawBattleCommandSetBattleAssist = _0024HWb<ProRawBattleCommandSetBattleAssist>(p1.CommandBody);
				return new RawBattleCommandSetBattleAssist((ControllerId)proRawBattleCommandSetBattleAssist.ControllerId, proRawBattleCommandSetBattleAssist.BattleAssistId);
			}
			case BattleCommandType.ConnectStatusUpdate:
			{
				ProRawBattleCommandConnectStatusUpdate proRawBattleCommandConnectStatusUpdate = _0024HWb<ProRawBattleCommandConnectStatusUpdate>(p1.CommandBody);
				return new RawBattleCommandConnectStatusUpdate((ControllerId)proRawBattleCommandConnectStatusUpdate.ControllerId, proRawBattleCommandConnectStatusUpdate.IsConnected);
			}
			case BattleCommandType.GiveUp:
			{
				ProRawBattleCommandGiveUp proRawBattleCommandGiveUp = _0024HWb<ProRawBattleCommandGiveUp>(p1.CommandBody);
				return new RawBattleCommandGiveUp((ControllerId)proRawBattleCommandGiveUp.ControllerId, (GiveUpType)proRawBattleCommandGiveUp.GiveUpType);
			}
			case BattleCommandType.StartTeamQuitVote:
				return new RawBattleCommandStartTeamQuitVote((ControllerId)_0024HWb<ProRawBattleCommandStartTeamQuitVote>(p1.CommandBody).ControllerId);
			case BattleCommandType.JoinTeamQuitVote:
			{
				ProRawBattleCommandJoinTeamQuitVote proRawBattleCommandJoinTeamQuitVote = _0024HWb<ProRawBattleCommandJoinTeamQuitVote>(p1.CommandBody);
				return new RawBattleCommandJoinTeamQuitVote((ControllerId)proRawBattleCommandJoinTeamQuitVote.ControllerId, (TeamVoteStatus)proRawBattleCommandJoinTeamQuitVote.Status);
			}
			case BattleCommandType.GetReady:
			{
				ProRawBattleCommandGetReady proRawBattleCommandGetReady = _0024HWb<ProRawBattleCommandGetReady>(p1.CommandBody);
				return new RawBattleCommandGetReady((ControllerId)proRawBattleCommandGetReady.ControllerId, proRawBattleCommandGetReady.GetReadyTime);
			}
			case BattleCommandType.BanPick:
			{
				ProRawBattleCommandBanPick proRawBattleCommandBanPick = _0024HWb<ProRawBattleCommandBanPick>(p1.CommandBody);
				RawBattleCommandBanPick rawBattleCommandBanPick = new RawBattleCommandBanPick((ControllerId)proRawBattleCommandBanPick.ControllerId, proRawBattleCommandBanPick.BanPickType, proRawBattleCommandBanPick.TargetCharIds, proRawBattleCommandBanPick.UsedPublicBanPickTimeOut);
				rawBattleCommandBanPick.ExecuteTime = proRawBattleCommandBanPick.ExecuteTime;
				foreach (ProCharInstanceInfo pickedCharInfo in proRawBattleCommandBanPick.PickedCharInfos)
				{
					rawBattleCommandBanPick.PickedCharInfos.Add(_0024Cxb(pickedCharInfo));
				}
				return rawBattleCommandBanPick;
			}
			case BattleCommandType.SetFirstAction:
			{
				ProRawBattleCommandSetFirstAction proRawBattleCommandSetFirstAction = _0024HWb<ProRawBattleCommandSetFirstAction>(p1.CommandBody);
				return new RawBattleCommandSetFirstAction((ControllerId)proRawBattleCommandSetFirstAction.ControllerId, proRawBattleCommandSetFirstAction.IsFirstAction)
				{
					ExecuteTime = proRawBattleCommandSetFirstAction.ExecuteTime
				};
			}
			case BattleCommandType.UpdatePrepareTeam:
			{
				ProRawBattleCommandUpdatePrepareTeam proRawBattleCommandUpdatePrepareTeam = _0024HWb<ProRawBattleCommandUpdatePrepareTeam>(p1.CommandBody);
				return new RawBattleCommandUpdatePrepareTeam((ControllerId)proRawBattleCommandUpdatePrepareTeam.ControllerId, proRawBattleCommandUpdatePrepareTeam.BoxCharIds)
				{
					ExecuteTime = proRawBattleCommandUpdatePrepareTeam.ExecuteTime
				};
			}
			case BattleCommandType.CardExchangeHandCard:
			{
				ProRawBattleCommandCardExchangeHandCard proRawBattleCommandCardExchangeHandCard = _0024HWb<ProRawBattleCommandCardExchangeHandCard>(p1.CommandBody);
				return new RawBattleCommandCardExchangeHandCard((ControllerId)proRawBattleCommandCardExchangeHandCard.ControllerId, proRawBattleCommandCardExchangeHandCard.InstanceCardIds)
				{
					ExecuteTime = proRawBattleCommandCardExchangeHandCard.ExecuteTime
				};
			}
			case BattleCommandType.CardPlayCard:
			{
				ProRawBattleCommandCardPlayCard proRawBattleCommandCardPlayCard = _0024HWb<ProRawBattleCommandCardPlayCard>(p1.CommandBody);
				return new RawBattleCommandCardPlayCard((ControllerId)proRawBattleCommandCardPlayCard.ControllerId, proRawBattleCommandCardPlayCard.FightStep, _0024rWb(proRawBattleCommandCardPlayCard.Param1), _0024rWb(proRawBattleCommandCardPlayCard.Param2), proRawBattleCommandCardPlayCard.CardInstanceId, proRawBattleCommandCardPlayCard.ExtraIntParam);
			}
			case BattleCommandType.CardEndTurn:
			{
				ProRawBattleCommandCardEndTurn proRawBattleCommandCardEndTurn = _0024HWb<ProRawBattleCommandCardEndTurn>(p1.CommandBody);
				return new RawBattleCommandCardEndTurn((ControllerId)proRawBattleCommandCardEndTurn.ControllerId, proRawBattleCommandCardEndTurn.FightStep, proRawBattleCommandCardEndTurn.TeamId, proRawBattleCommandCardEndTurn.NextTurnInputTimeout)
				{
					ExecuteTime = proRawBattleCommandCardEndTurn.ExecuteTime
				};
			}
			case BattleCommandType.CardCastMonsterRefinerSpell:
			{
				ProRawBattleCommandCardCastMonsterRefinerSpell proRawBattleCommandCardCastMonsterRefinerSpell = _0024HWb<ProRawBattleCommandCardCastMonsterRefinerSpell>(p1.CommandBody);
				return new RawBattleCommandCardCastMonsterRefinerSpell((ControllerId)proRawBattleCommandCardCastMonsterRefinerSpell.ControllerId, proRawBattleCommandCardCastMonsterRefinerSpell.FightStep, _0024rWb(proRawBattleCommandCardCastMonsterRefinerSpell.Param1), _0024rWb(proRawBattleCommandCardCastMonsterRefinerSpell.Param2), proRawBattleCommandCardCastMonsterRefinerSpell.ExtraIntParam);
			}
			case BattleCommandType.GMCmd:
			{
				ProRawBattleCommandGMCmd proRawBattleCommandGMCmd = _0024HWb<ProRawBattleCommandGMCmd>(p1.CommandBody);
				return new RawBattleCommandGMCmd((ControllerId)proRawBattleCommandGMCmd.ControllerId, proRawBattleCommandGMCmd.FightStep, proRawBattleCommandGMCmd.StrCmd);
			}
			case BattleCommandType.SetReInforceActorInFormation:
			{
				ProRawBattleCommandSetReInforceActorInFormation proRawBattleCommandSetReInforceActorInFormation = _0024HWb<ProRawBattleCommandSetReInforceActorInFormation>(p1.CommandBody);
				return new RawBattleCommandSetReInforceActorInFormation((ControllerId)proRawBattleCommandSetReInforceActorInFormation.ControllerId, proRawBattleCommandSetReInforceActorInFormation.CharId, proRawBattleCommandSetReInforceActorInFormation.SkillId, proRawBattleCommandSetReInforceActorInFormation.SkinId, proRawBattleCommandSetReInforceActorInFormation.Star);
			}
			case BattleCommandType.RemoveReInforceActorInFormation:
			{
				ProRawBattleCommandRemoveReInforceActorInFormation proRawBattleCommandRemoveReInforceActorInFormation = _0024HWb<ProRawBattleCommandRemoveReInforceActorInFormation>(p1.CommandBody);
				return new RawBattleCommandRemoveReInforceActorInFormation((ControllerId)proRawBattleCommandRemoveReInforceActorInFormation.ControllerId, proRawBattleCommandRemoveReInforceActorInFormation.CharId, proRawBattleCommandRemoveReInforceActorInFormation.SkillId);
			}
			case BattleCommandType.MoveReInforceActorInFormation:
			{
				ProRawBattleCommandMoveReInforceActorInFormation proRawBattleCommandMoveReInforceActorInFormation = _0024HWb<ProRawBattleCommandMoveReInforceActorInFormation>(p1.CommandBody);
				return new RawBattleCommandMoveReInforceActorInFormation((ControllerId)proRawBattleCommandMoveReInforceActorInFormation.ControllerId, proRawBattleCommandMoveReInforceActorInFormation.SkillId1, proRawBattleCommandMoveReInforceActorInFormation.SkillId2);
			}
			default:
				throw new Exception("ParseRawBattleCommand fail commandType:" + commandId);
			}
		}
		catch (Exception ex)
		{
			throw new Exception("ParseRawBattleCommand fail " + ex);
		}
	}

	public static IRawBattleCommand _0024hWb(ByteString p1)
	{
		try
		{
			return _0024GWb(_0024HWb<ProRawBattleCommand>(p1));
		}
		catch (Exception ex)
		{
			DebugUtility._0024WDb("ParseRawBattleCommand fail " + ex);
			throw;
		}
	}

	public static T _0024HWb<T>(ByteString p1)
	{
		return ((T)ProtobufGoogleHelper.DeserializeMsgByType(typeof(T), p1)) ?? throw new Exception("DeserializeMsg fail");
	}

	public static BattleLocal _0024iWb(ProBattleLocal p1)
	{
		BattleLocal battleLocal = new BattleLocal();
		battleLocal.m_saveDateTime = new DateTime(p1.SaveDateTime);
		battleLocal.m_battleRecord = _0024kWb(p1.BattleRecord);
		battleLocal.m_battleType = (BattleType)p1.BattleType;
		if (p1.ArenaLocalParams != null)
		{
			battleLocal.m_arenaLocalParams = _0024jWb(p1.ArenaLocalParams);
		}
		return battleLocal;
	}

	public static ProBattleLocal _0024IWb(BattleLocal p1)
	{
		ProBattleLocal proBattleLocal = new ProBattleLocal();
		proBattleLocal.SaveDateTime = p1.m_saveDateTime.Ticks;
		proBattleLocal.BattleRecord = _0024KWb(p1.m_battleRecord);
		proBattleLocal.BattleType = (int)p1.m_battleType;
		if (p1.m_arenaLocalParams != null)
		{
			proBattleLocal.ArenaLocalParams = _0024JWb(p1.m_arenaLocalParams);
		}
		return proBattleLocal;
	}

	public static BattlePVE4ArenaLocalParams _0024jWb(ProBattlePVE4ArenaLocalParams p1)
	{
		return new BattlePVE4ArenaLocalParams
		{
			m_isAutoBattle = p1.IsAutoBattle
		};
	}

	public static ProBattlePVE4ArenaLocalParams _0024JWb(BattlePVE4ArenaLocalParams p1)
	{
		return new ProBattlePVE4ArenaLocalParams
		{
			IsAutoBattle = p1.m_isAutoBattle
		};
	}

	public static BattleRecord _0024kWb(ProBattleRecord p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BattleRecord battleRecord = ((p1.ReportInfo == null || p1.ReportInfo.InstanceId == 0) ? new BattleRecord() : new ArenaBattleReport
		{
			ReportInfo = _0024Uwb(p1.ReportInfo)
		});
		battleRecord.m_sign = p1.Sign;
		battleRecord.m_battleType = (BattleType)p1.BattleType;
		battleRecord.m_version = p1.Version;
		battleRecord.m_randomSeed = p1.RandomSeed;
		if (p1.WinTeamType != -1)
		{
			battleRecord.m_winTeam = (BattleTeamType)p1.WinTeamType;
		}
		battleRecord.m_isAllAlive = p1.IsAllAlive;
		battleRecord.m_battleSceneId = p1.BattleSceneId;
		battleRecord.m_star = p1.Star;
		battleRecord.m_treasureBoxIds.AddRange(p1.TreasureBoxIds);
		battleRecord.m_achievements.AddRange(p1.AchievementIds);
		battleRecord.m_attackerKillEnemyList.AddRange(p1.KillEnemys);
		battleRecord.m_isGiveUp = p1.IsGiveUp;
		battleRecord.m_battleCampOfGiveUp = (BattleCamp)p1.BattleCampOfGiveUp;
		battleRecord.m_battleState = p1.BattleState;
		foreach (ProPlayerTeamBattleFormationInfo playerTeamBattleFormation in p1.PlayerTeamBattleFormations)
		{
			battleRecord.m_playerFormationList.Add(_0024tWb(playerTeamBattleFormation));
		}
		foreach (ProFightCmd fightCmd in p1.FightCmdList)
		{
			battleRecord._0024Efb(_0024LWb(fightCmd));
		}
		battleRecord.m_controlTypes.Clear();
		foreach (int controlType in p1.ControlTypes)
		{
			battleRecord.m_controlTypes.Add((BattleControlType)controlType);
		}
		battleRecord.m_attackCampBattleAssist.AddRange(p1.AttackBattleAssist);
		battleRecord.m_defendCampBattleAssist.AddRange(p1.DefendBattleAssist);
		foreach (ProParticularBufInfo attckCampParticularBufInfo in p1.AttckCampParticularBufInfos)
		{
			battleRecord.m_attackCampParticularBufInfos.Add(_0024Ixb(attckCampParticularBufInfo));
		}
		foreach (ProParticularBufInfo defendCampParticularBufInfo in p1.DefendCampParticularBufInfos)
		{
			battleRecord.m_defendCampParticularBufInfos.Add(_0024Ixb(defendCampParticularBufInfo));
		}
		foreach (ProPlayerEnvironmentInfo playerEnvInfo in p1.PlayerEnvInfos)
		{
			battleRecord.m_playerEnvironmentInfos.Add(_0024Jxb(playerEnvInfo));
		}
		battleRecord.m_eventTriggerIds.AddRange(p1.EventTriggerIds);
		battleRecord.m_ctxParams.AddRange(p1.CtxPrarms);
		if (p1.ExtraInfoType == 1)
		{
			ProBattleRecordBanPickExtraInfo p2 = _0024HWb<ProBattleRecordBanPickExtraInfo>(p1.ExtraInfo);
			battleRecord.m_extraInfo = _0024dDB(p2);
		}
		else if (p1.ExtraInfoType == 2)
		{
			ProBattleRecordSBSectExtraInfo p3 = _0024HWb<ProBattleRecordSBSectExtraInfo>(p1.ExtraInfo);
			battleRecord.m_extraInfo = _0024nWb(p3);
		}
		else if (p1.ExtraInfoType == 3)
		{
			ProBattleRecordSouShenCardExtraInfo p4 = _0024HWb<ProBattleRecordSouShenCardExtraInfo>(p1.ExtraInfo);
			battleRecord.m_extraInfo = _0024DFB(p4);
		}
		else if (p1.ExtraInfoType == 4)
		{
			ProBattleRecordPVPGradeExtraInfo p5 = _0024HWb<ProBattleRecordPVPGradeExtraInfo>(p1.ExtraInfo);
			battleRecord.m_extraInfo = _0024cDB(p5);
		}
		else if (p1.ExtraInfoType == 5)
		{
			ProBattleRecordRelicExtraInfo p6 = _0024HWb<ProBattleRecordRelicExtraInfo>(p1.ExtraInfo);
			battleRecord.m_extraInfo = _0024MeB(p6);
		}
		else if (p1.ExtraInfoType == 6)
		{
			ProBattleRecordCTriditionalStyleExtraInfo p7 = _0024HWb<ProBattleRecordCTriditionalStyleExtraInfo>(p1.ExtraInfo);
			battleRecord.m_extraInfo = _0024oyb(p7);
		}
		else if (p1.ExtraInfoType == 7)
		{
			ProBattleRecordGDTribulationExtraInfo p8 = _0024HWb<ProBattleRecordGDTribulationExtraInfo>(p1.ExtraInfo);
			battleRecord.m_extraInfo = _0024LAB(p8);
		}
		else if (p1.ExtraInfoType == 8)
		{
			ProBattleRecordSixXuanXuExtraInfo p9 = _0024HWb<ProBattleRecordSixXuanXuExtraInfo>(p1.ExtraInfo);
			battleRecord.m_extraInfo = _0024pWb(p9);
		}
		else if (p1.ExtraInfoType == 9)
		{
			battleRecord.m_extraInfo = _0024oWb(_0024HWb<ProBattleRecordMajorBattleFieldExtraInfo>(p1.ExtraInfo));
		}
		foreach (ProDictionary item in p1.ActorId2HpRemainPercent)
		{
			battleRecord.m_actorId2HpRemainPercent.Add(item.Key, item.Value);
		}
		foreach (ProDictionary item2 in p1.CharId2HpRemainPercent)
		{
			battleRecord.m_charId2HpRemainPercent.Add(item2.Key, item2.Value);
		}
		foreach (ProDictionary item3 in p1.ActorId2HpRemainValue)
		{
			battleRecord.m_actorId2HpRemainValue.Add(item3.Key, item3.Value);
		}
		foreach (ProDictionary item4 in p1.CharId2HpRemainValue)
		{
			battleRecord.m_charId2HpRemainValue.Add(item4.Key, item4.Value);
		}
		battleRecord.m_playerControlNPCByGM = p1.PlayerControlNPCByGM;
		battleRecord.m_battleTurnCount = p1.BattleTurnCount;
		return battleRecord;
	}

	public static ProBattleRecord _0024KWb(BattleRecord p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProBattleRecord proBattleRecord = new ProBattleRecord();
		proBattleRecord.Sign = p1.m_sign;
		proBattleRecord.BattleType = (int)p1.m_battleType;
		proBattleRecord.Version = p1.m_version;
		proBattleRecord.RandomSeed = p1.m_randomSeed;
		proBattleRecord.WinTeamType = (int)(p1.m_winTeam.HasValue ? p1.m_winTeam.Value : ((BattleTeamType)(-1)));
		proBattleRecord.IsAllAlive = p1.m_isAllAlive;
		proBattleRecord.BattleCampOfGiveUp = (int)p1.m_battleCampOfGiveUp;
		proBattleRecord.BattleSceneId = p1.m_battleSceneId;
		proBattleRecord.Star = p1.m_star;
		proBattleRecord.TreasureBoxIds.AddRange(p1.m_treasureBoxIds);
		proBattleRecord.AchievementIds.AddRange(p1.m_achievements);
		proBattleRecord.KillEnemys.AddRange(p1.m_attackerKillEnemyList);
		foreach (PlayerTeamBattleFormationInfo playerFormation in p1.m_playerFormationList)
		{
			proBattleRecord.PlayerTeamBattleFormations.Add(_0024TWb(playerFormation));
		}
		foreach (FightCmd item in p1._0024ffb())
		{
			proBattleRecord.FightCmdList.Add(_0024lWb(item));
		}
		proBattleRecord.IsGiveUp = p1.m_isGiveUp;
		proBattleRecord.BattleState = p1.m_battleState;
		foreach (BattleControlType controlType in p1.m_controlTypes)
		{
			proBattleRecord.ControlTypes.Add((int)controlType);
		}
		proBattleRecord.AttackBattleAssist.AddRange(p1.m_attackCampBattleAssist);
		proBattleRecord.DefendBattleAssist.AddRange(p1.m_defendCampBattleAssist);
		foreach (ParticularBufInfo attackCampParticularBufInfo in p1.m_attackCampParticularBufInfos)
		{
			proBattleRecord.AttckCampParticularBufInfos.Add(_0024ixb(attackCampParticularBufInfo));
		}
		foreach (ParticularBufInfo defendCampParticularBufInfo in p1.m_defendCampParticularBufInfos)
		{
			proBattleRecord.DefendCampParticularBufInfos.Add(_0024ixb(defendCampParticularBufInfo));
		}
		foreach (PlayerEnvironmentInfo playerEnvironmentInfo in p1.m_playerEnvironmentInfos)
		{
			proBattleRecord.PlayerEnvInfos.Add(_0024jxb(playerEnvironmentInfo));
		}
		if (p1 is ArenaBattleReport)
		{
			ArenaBattleReport arenaBattleReport = p1 as ArenaBattleReport;
			proBattleRecord.ReportInfo = _0024vwb(arenaBattleReport.ReportInfo);
		}
		proBattleRecord.EventTriggerIds.AddRange(p1.m_eventTriggerIds);
		proBattleRecord.CtxPrarms.AddRange(p1.m_ctxParams);
		if (p1.m_extraInfo != null)
		{
			proBattleRecord.ExtraInfoType = p1.m_extraInfo._0024Gid();
			if (proBattleRecord.ExtraInfoType == 1)
			{
				ProBattleRecordBanPickExtraInfo proBattleRecordBanPickExtraInfo = _0024DDB(p1.m_extraInfo as BattleRecordBanPickExtraInfo);
				if (proBattleRecordBanPickExtraInfo != null)
				{
					proBattleRecord.ExtraInfo = proBattleRecordBanPickExtraInfo.ToByteArray();
				}
			}
			else if (proBattleRecord.ExtraInfoType == 2)
			{
				ProBattleRecordSBSectExtraInfo proBattleRecordSBSectExtraInfo = _0024NWb(p1.m_extraInfo as BattleRecordSBSectExtraInfo);
				if (proBattleRecordSBSectExtraInfo != null)
				{
					proBattleRecord.ExtraInfo = proBattleRecordSBSectExtraInfo.ToByteArray();
				}
			}
			else if (proBattleRecord.ExtraInfoType == 3)
			{
				ProBattleRecordSouShenCardExtraInfo proBattleRecordSouShenCardExtraInfo = _0024eFB(p1.m_extraInfo as BattleRecordSouShenCardExtraInfo);
				if (proBattleRecordSouShenCardExtraInfo != null)
				{
					proBattleRecord.ExtraInfo = proBattleRecordSouShenCardExtraInfo.ToByteArray();
				}
			}
			else if (proBattleRecord.ExtraInfoType == 4)
			{
				ProBattleRecordPVPGradeExtraInfo proBattleRecordPVPGradeExtraInfo = _0024CDB(p1.m_extraInfo as BattleRecordPVPGradeExtraInfo);
				if (proBattleRecordPVPGradeExtraInfo != null)
				{
					proBattleRecord.ExtraInfo = proBattleRecordPVPGradeExtraInfo.ToByteArray();
				}
			}
			else if (proBattleRecord.ExtraInfoType == 5)
			{
				ProBattleRecordRelicExtraInfo proBattleRecordRelicExtraInfo = _0024neB(p1.m_extraInfo as BattleRecordRelicExtraInfo);
				if (proBattleRecordRelicExtraInfo != null)
				{
					proBattleRecord.ExtraInfo = proBattleRecordRelicExtraInfo.ToByteArray();
				}
			}
			else if (proBattleRecord.ExtraInfoType == 6)
			{
				ProBattleRecordCTriditionalStyleExtraInfo proBattleRecordCTriditionalStyleExtraInfo = _0024Oyb(p1.m_extraInfo as BattleRecordCTriditionalStyleExtraInfo);
				if (proBattleRecordCTriditionalStyleExtraInfo != null)
				{
					proBattleRecord.ExtraInfo = proBattleRecordCTriditionalStyleExtraInfo.ToByteArray();
				}
			}
			else if (proBattleRecord.ExtraInfoType == 7)
			{
				ProBattleRecordGDTribulationExtraInfo proBattleRecordGDTribulationExtraInfo = _0024mAB(p1.m_extraInfo as BattleRecordGDTribulationExtraInfo);
				if (proBattleRecordGDTribulationExtraInfo != null)
				{
					proBattleRecord.ExtraInfo = proBattleRecordGDTribulationExtraInfo.ToByteArray();
				}
			}
			else if (proBattleRecord.ExtraInfoType == 8)
			{
				ProBattleRecordSixXuanXuExtraInfo proBattleRecordSixXuanXuExtraInfo = _0024PWb(p1.m_extraInfo as BattleRecordSixXuanXuExtraInfo);
				if (proBattleRecordSixXuanXuExtraInfo != null)
				{
					proBattleRecord.ExtraInfo = proBattleRecordSixXuanXuExtraInfo.ToByteArray();
				}
			}
			else if (proBattleRecord.ExtraInfoType == 9)
			{
				ProBattleRecordMajorBattleFieldExtraInfo proBattleRecordMajorBattleFieldExtraInfo = _0024OWb(p1.m_extraInfo as BattleRecordMajorBattleFieldExtraInfo);
				if (proBattleRecordMajorBattleFieldExtraInfo != null)
				{
					proBattleRecord.ExtraInfo = proBattleRecordMajorBattleFieldExtraInfo.ToByteArray();
				}
			}
		}
		foreach (KeyValuePair<int, int> item2 in p1.m_actorId2HpRemainPercent)
		{
			proBattleRecord.ActorId2HpRemainPercent.Add(_0024xzb(item2));
		}
		foreach (KeyValuePair<int, int> item3 in p1.m_charId2HpRemainPercent)
		{
			proBattleRecord.CharId2HpRemainPercent.Add(_0024xzb(item3));
		}
		foreach (KeyValuePair<int, int> item4 in p1.m_actorId2HpRemainValue)
		{
			proBattleRecord.ActorId2HpRemainValue.Add(_0024xzb(item4));
		}
		foreach (KeyValuePair<int, int> item5 in p1.m_charId2HpRemainValue)
		{
			proBattleRecord.CharId2HpRemainValue.Add(_0024xzb(item5));
		}
		proBattleRecord.PlayerControlNPCByGM = p1.m_playerControlNPCByGM;
		proBattleRecord.BattleTurnCount = p1.m_battleTurnCount;
		return proBattleRecord;
	}

	public static ProFightCmd _0024lWb(FightCmd p1)
	{
		ProFightCmd proFightCmd = new ProFightCmd();
		proFightCmd.ActorId = p1.m_actorId;
		proFightCmd.CmdType = (int)p1.m_cmdType;
		proFightCmd.MoveLocation = _0024RWb(p1.m_moveTo);
		proFightCmd.Param1 = p1.m_param1;
		proFightCmd.Param2 = p1.m_param2;
		proFightCmd.Param3 = p1.m_param3;
		proFightCmd.Param4 = p1.m_param4;
		proFightCmd.ParamList.AddRange(p1.m_paramList);
		proFightCmd.StrParam = p1.m_strParam;
		proFightCmd.ExtraInfo = _0024mWb(p1.m_extraInfo);
		return proFightCmd;
	}

	public static FightCmd _0024LWb(ProFightCmd p1)
	{
		FightCmd fightCmd = new FightCmd();
		fightCmd.m_actorId = p1.ActorId;
		fightCmd.m_cmdType = (FightCmdType)p1.CmdType;
		fightCmd.m_moveTo = _0024rWb(p1.MoveLocation);
		fightCmd.m_param1 = p1.Param1;
		fightCmd.m_param2 = p1.Param2;
		fightCmd.m_param3 = p1.Param3;
		fightCmd.m_param4 = p1.Param4;
		fightCmd.m_paramList.AddRange(p1.ParamList);
		fightCmd.m_strParam = p1.StrParam;
		fightCmd.m_extraInfo = _0024MWb(p1.ExtraInfo);
		return fightCmd;
	}

	public static ProFightCmdExtraInfo _0024mWb(FightCmdExtraInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProFightCmdExtraInfo
		{
			BattleTeamType = (int)p1.m_battleTeamType,
			CurTurn = p1.m_curTurn,
			IsForce = p1.m_isForce
		};
	}

	public static FightCmdExtraInfo _0024MWb(ProFightCmdExtraInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new FightCmdExtraInfo
		{
			m_battleTeamType = (BattleTeamType)p1.BattleTeamType,
			m_curTurn = p1.CurTurn,
			m_isForce = p1.IsForce
		};
	}

	public static BattleRecordSBSectExtraInfo _0024nWb(ProBattleRecordSBSectExtraInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BattleRecordSBSectExtraInfo battleRecordSBSectExtraInfo = new BattleRecordSBSectExtraInfo();
		if (p1.DefenceOrgans != null)
		{
			foreach (ProSBSectDefenceOrganInfo defenceOrgan in p1.DefenceOrgans)
			{
				battleRecordSBSectExtraInfo.m_defenceOrgans.Add(_0024NEB(defenceOrgan));
			}
		}
		return battleRecordSBSectExtraInfo;
	}

	public static ProBattleRecordSBSectExtraInfo _0024NWb(BattleRecordSBSectExtraInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProBattleRecordSBSectExtraInfo proBattleRecordSBSectExtraInfo = new ProBattleRecordSBSectExtraInfo();
		if (p1.m_defenceOrgans != null)
		{
			foreach (SBSectDefenceOrganInfo defenceOrgan in p1.m_defenceOrgans)
			{
				proBattleRecordSBSectExtraInfo.DefenceOrgans.Add(_0024oEB(defenceOrgan));
			}
		}
		return proBattleRecordSBSectExtraInfo;
	}

	public static BattleRecordMajorBattleFieldExtraInfo _0024oWb(ProBattleRecordMajorBattleFieldExtraInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new BattleRecordMajorBattleFieldExtraInfo
		{
			m_entryId = p1.EntryId,
			m_initialSupply = p1.InitialSupply,
			m_deputyCount = p1.DeputyCount,
			m_battleTurnSupplyCostDelta = p1.BattleTurnSupplyCostDelta,
			m_defendNpcInfos = p1.DefendNpcInfos.Select((ProBattleNpcInitInfo proBattleNpcInitInfo) => new BattleNpcInitInfo
			{
				CharId = proBattleNpcInitInfo.CharId,
				Level = proBattleNpcInitInfo.Level
			}).ToList()
		};
	}

	public static ProBattleRecordMajorBattleFieldExtraInfo _0024OWb(BattleRecordMajorBattleFieldExtraInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProBattleRecordMajorBattleFieldExtraInfo proBattleRecordMajorBattleFieldExtraInfo = new ProBattleRecordMajorBattleFieldExtraInfo();
		proBattleRecordMajorBattleFieldExtraInfo.EntryId = p1.m_entryId;
		proBattleRecordMajorBattleFieldExtraInfo.InitialSupply = p1.m_initialSupply;
		proBattleRecordMajorBattleFieldExtraInfo.DeputyCount = p1.m_deputyCount;
		proBattleRecordMajorBattleFieldExtraInfo.BattleTurnSupplyCostDelta = p1.m_battleTurnSupplyCostDelta;
		proBattleRecordMajorBattleFieldExtraInfo.DefendNpcInfos.AddRange(p1.m_defendNpcInfos.Select((BattleNpcInitInfo battleNpcInitInfo) => new ProBattleNpcInitInfo
		{
			CharId = battleNpcInitInfo.CharId,
			Level = battleNpcInitInfo.Level
		}));
		return proBattleRecordMajorBattleFieldExtraInfo;
	}

	public static BattleRecordSixXuanXuExtraInfo _0024pWb(ProBattleRecordSixXuanXuExtraInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BattleRecordSixXuanXuExtraInfo battleRecordSixXuanXuExtraInfo = new BattleRecordSixXuanXuExtraInfo();
		battleRecordSixXuanXuExtraInfo.m_entryId = p1.EntryId;
		battleRecordSixXuanXuExtraInfo.m_levelId = p1.LevelId;
		battleRecordSixXuanXuExtraInfo.m_talismanIds.AddRange(p1.TalismanIds);
		return battleRecordSixXuanXuExtraInfo;
	}

	public static ProBattleRecordSixXuanXuExtraInfo _0024PWb(BattleRecordSixXuanXuExtraInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProBattleRecordSixXuanXuExtraInfo proBattleRecordSixXuanXuExtraInfo = new ProBattleRecordSixXuanXuExtraInfo();
		proBattleRecordSixXuanXuExtraInfo.EntryId = p1.m_entryId;
		proBattleRecordSixXuanXuExtraInfo.LevelId = p1.m_levelId;
		proBattleRecordSixXuanXuExtraInfo.TalismanIds.AddRange(p1.m_talismanIds);
		return proBattleRecordSixXuanXuExtraInfo;
	}

	public static BattleBeginInfo _0024qWb(ProBattleBeginInfo p1)
	{
		return new BattleBeginInfo
		{
			m_randomSeed = p1.RandomSeed
		};
	}

	public static ProBattleBeginInfo _0024QWb(BattleBeginInfo p1)
	{
		return new ProBattleBeginInfo
		{
			RandomSeed = p1.m_randomSeed
		};
	}

	public static Grid2D _0024rWb(ProGrid2D p1)
	{
		return new Grid2D(p1.X, p1.Y);
	}

	public static ProGrid2D _0024RWb(Grid2D p1)
	{
		return new ProGrid2D
		{
			X = p1.m_x,
			Y = p1.m_y
		};
	}

	public static List<PlayerTeamBattleFormationInfo> _0024sWb(IEnumerable<ProPlayerTeamBattleFormationInfo> p1)
	{
		List<PlayerTeamBattleFormationInfo> list = new List<PlayerTeamBattleFormationInfo>(p1.Count());
		foreach (ProPlayerTeamBattleFormationInfo item in p1)
		{
			list.Add(_0024tWb(item));
		}
		return list;
	}

	public static IEnumerable<ProPlayerTeamBattleFormationInfo> _0024SWb(IEnumerable<PlayerTeamBattleFormationInfo> p1)
	{
		List<ProPlayerTeamBattleFormationInfo> list = new List<ProPlayerTeamBattleFormationInfo>(p1.Count());
		foreach (PlayerTeamBattleFormationInfo item in p1)
		{
			list.Add(_0024TWb(item));
		}
		return list;
	}

	public static PlayerTeamBattleFormationInfo _0024tWb(ProPlayerTeamBattleFormationInfo p1)
	{
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = new PlayerTeamBattleFormationInfo();
		playerTeamBattleFormationInfo.m_playerCtxKey = p1.PlayerCtxKey;
		foreach (ProPlayerTeamBattleFormationMember formationItem in p1.FormationItems)
		{
			playerTeamBattleFormationInfo.m_members.Add(_0024vWb(formationItem));
		}
		foreach (ProPlayerTeamBattleFormationFaBaoItem formationFaBaoItem in p1.FormationFaBaoItems)
		{
			playerTeamBattleFormationInfo.m_fabaoItems.Add(_0024xWb(formationFaBaoItem));
		}
		foreach (ProPlayerTeamBattleFormationReInforceItem formationReInforceItem in p1.FormationReInforceItems)
		{
			playerTeamBattleFormationInfo.m_reforceItems.Add(_0024ZWb(formationReInforceItem));
		}
		playerTeamBattleFormationInfo.m_huanShouItem = _0024yWb(p1.HuanShouItem);
		playerTeamBattleFormationInfo.m_cardGroupInfo = _0024WfB(p1.CardGroupInfo);
		playerTeamBattleFormationInfo.m_souShenNPCMonsterRefinerId = p1.SouShenNPCMonsterRefinerId;
		foreach (ProXiyouRelicInfo item2 in p1.XiyouRelicInfo)
		{
			XiyouRelicInfo item = _0024IHB(item2);
			playerTeamBattleFormationInfo.m_xiyouRelicInfos.Add(item);
		}
		playerTeamBattleFormationInfo.m_battleCamp = (BattleCamp)p1.BattleCamp;
		playerTeamBattleFormationInfo.m_controllerId = (ControllerId)p1.ControllerId;
		playerTeamBattleFormationInfo.m_playerInfo = _0024uWb(p1.PlayerInfo);
		playerTeamBattleFormationInfo.IsRealPlayer = p1.IsRealPlayer;
		playerTeamBattleFormationInfo.m_initBattleAssist = p1.InitBattleAssist;
		playerTeamBattleFormationInfo.m_fabaoRuleId = p1.FaBaoRuleId;
		playerTeamBattleFormationInfo.m_fabaoCarryId = p1.FabaoCarryId;
		playerTeamBattleFormationInfo.m_fabaoAttachEnergyId = p1.FabaoAttachEnergyId;
		foreach (ProDictionary item3 in p1.FabaoCustomized)
		{
			playerTeamBattleFormationInfo.m_fabaoCustomized.set_Item(item3.Key, item3.Value);
		}
		return playerTeamBattleFormationInfo;
	}

	public static ProPlayerTeamBattleFormationInfo _0024TWb(PlayerTeamBattleFormationInfo p1)
	{
		ProPlayerTeamBattleFormationInfo proPlayerTeamBattleFormationInfo = new ProPlayerTeamBattleFormationInfo();
		proPlayerTeamBattleFormationInfo.PlayerCtxKey = p1.m_playerCtxKey;
		foreach (PlayerTeamBattleFormationInfo.Item member in p1.m_members)
		{
			proPlayerTeamBattleFormationInfo.FormationItems.Add(_0024wWb(member));
		}
		foreach (PlayerTeamBattleFormationInfo.FaBaoItem fabaoItem in p1.m_fabaoItems)
		{
			proPlayerTeamBattleFormationInfo.FormationFaBaoItems.Add(_0024XWb(fabaoItem));
		}
		foreach (PlayerTeamBattleFormationInfo.ReInforceItem reforceItem in p1.m_reforceItems)
		{
			proPlayerTeamBattleFormationInfo.FormationReInforceItems.Add(_0024axb(reforceItem));
		}
		proPlayerTeamBattleFormationInfo.HuanShouItem = _0024YWb(p1.m_huanShouItem);
		proPlayerTeamBattleFormationInfo.CardGroupInfo = _0024xfB(p1.m_cardGroupInfo);
		proPlayerTeamBattleFormationInfo.SouShenNPCMonsterRefinerId = p1.m_souShenNPCMonsterRefinerId;
		foreach (XiyouRelicInfo xiyouRelicInfo in p1.m_xiyouRelicInfos)
		{
			ProXiyouRelicInfo item = _0024iHB(xiyouRelicInfo);
			proPlayerTeamBattleFormationInfo.XiyouRelicInfo.Add(item);
		}
		proPlayerTeamBattleFormationInfo.BattleCamp = (int)p1.m_battleCamp;
		proPlayerTeamBattleFormationInfo.ControllerId = (int)p1.m_controllerId;
		proPlayerTeamBattleFormationInfo.PlayerInfo = _0024UWb(p1.m_playerInfo);
		proPlayerTeamBattleFormationInfo.IsRealPlayer = p1.IsRealPlayer;
		proPlayerTeamBattleFormationInfo.InitBattleAssist = p1.m_initBattleAssist;
		proPlayerTeamBattleFormationInfo.FaBaoRuleId = p1.m_fabaoRuleId;
		proPlayerTeamBattleFormationInfo.FabaoCarryId = p1.m_fabaoCarryId;
		proPlayerTeamBattleFormationInfo.FabaoAttachEnergyId = p1.m_fabaoAttachEnergyId;
		foreach (KeyValuePair<int, int> item3 in p1.m_fabaoCustomized)
		{
			ProDictionary item2 = new ProDictionary
			{
				Key = item3.Key,
				Value = item3.Value
			};
			proPlayerTeamBattleFormationInfo.FabaoCustomized.Add(item2);
		}
		return proPlayerTeamBattleFormationInfo;
	}

	public static FormationPlayerInfo _0024uWb(ProFormationPlayerInfo p1)
	{
		FormationPlayerInfo formationPlayerInfo = new FormationPlayerInfo();
		formationPlayerInfo.UserId = p1.UserId;
		formationPlayerInfo.Name = p1.Name;
		formationPlayerInfo.Level = p1.Level;
		formationPlayerInfo.HeadIcon = p1.HeadIcon;
		formationPlayerInfo.EquipTitleId = p1.EquipTitleId;
		formationPlayerInfo.BattleShowIcon = p1.BattleShowIcon;
		formationPlayerInfo.AchieveTagIds.AddRange(p1.AchieveTagIds);
		return formationPlayerInfo;
	}

	public static ProFormationPlayerInfo _0024UWb(FormationPlayerInfo p1)
	{
		ProFormationPlayerInfo proFormationPlayerInfo = new ProFormationPlayerInfo();
		proFormationPlayerInfo.UserId = p1.UserId;
		proFormationPlayerInfo.Name = p1.Name;
		proFormationPlayerInfo.Level = p1.Level;
		proFormationPlayerInfo.HeadIcon = p1.HeadIcon;
		proFormationPlayerInfo.EquipTitleId = p1.EquipTitleId;
		proFormationPlayerInfo.BattleShowIcon = p1.BattleShowIcon;
		proFormationPlayerInfo.AchieveTagIds.AddRange(p1.AchieveTagIds);
		return proFormationPlayerInfo;
	}

	public static PlayerTeamBattleFormationInfo.Item _0024vWb(ProPlayerTeamBattleFormationMember p1)
	{
		PlayerTeamBattleFormationInfo.Item item = new PlayerTeamBattleFormationInfo.Item();
		item.m_actorId = p1.ActorId;
		item.m_charIntanceInfo = _0024Cxb(p1.CharInstanceInfo);
		if (p1.Location != null)
		{
			item.m_location = _0024rWb(p1.Location);
		}
		item.m_actionValue = p1.ActionValue;
		item.m_aiTacticId = p1.AiTacticId;
		return item;
	}

	public static List<PlayerTeamBattleFormationInfo.Item> _0024VWb(IEnumerable<ProPlayerTeamBattleFormationMember> p1)
	{
		List<PlayerTeamBattleFormationInfo.Item> list = new List<PlayerTeamBattleFormationInfo.Item>();
		foreach (ProPlayerTeamBattleFormationMember item in p1)
		{
			list.Add(_0024vWb(item));
		}
		return list;
	}

	public static ProPlayerTeamBattleFormationMember _0024wWb(PlayerTeamBattleFormationInfo.Item p1)
	{
		ProPlayerTeamBattleFormationMember proPlayerTeamBattleFormationMember = new ProPlayerTeamBattleFormationMember();
		proPlayerTeamBattleFormationMember.ActorId = p1.m_actorId;
		proPlayerTeamBattleFormationMember.CharInstanceInfo = _0024Bxb(p1.m_charIntanceInfo);
		if (p1.m_location.HasValue)
		{
			proPlayerTeamBattleFormationMember.Location = _0024RWb(p1.m_location.Value);
		}
		proPlayerTeamBattleFormationMember.ActionValue = p1.m_actionValue;
		proPlayerTeamBattleFormationMember.AiTacticId = p1.m_aiTacticId;
		return proPlayerTeamBattleFormationMember;
	}

	public static List<PlayerTeamBattleFormationInfo.FaBaoItem> _0024WWb(IEnumerable<ProPlayerTeamBattleFormationFaBaoItem> p1)
	{
		List<PlayerTeamBattleFormationInfo.FaBaoItem> list = new List<PlayerTeamBattleFormationInfo.FaBaoItem>();
		foreach (ProPlayerTeamBattleFormationFaBaoItem item in p1)
		{
			list.Add(_0024xWb(item));
		}
		return list;
	}

	public static PlayerTeamBattleFormationInfo.FaBaoItem _0024xWb(ProPlayerTeamBattleFormationFaBaoItem p1)
	{
		return new PlayerTeamBattleFormationInfo.FaBaoItem
		{
			m_actorId = p1.ActorId,
			m_slotId = p1.SlotId,
			m_faBaoInstanceInfo = _0024FaB(p1.FaBaoInstanceInfo)
		};
	}

	public static ProPlayerTeamBattleFormationFaBaoItem _0024XWb(PlayerTeamBattleFormationInfo.FaBaoItem p1)
	{
		return new ProPlayerTeamBattleFormationFaBaoItem
		{
			ActorId = p1.m_actorId,
			SlotId = p1.m_slotId,
			FaBaoInstanceInfo = _0024gaB(p1.m_faBaoInstanceInfo)
		};
	}

	public static PlayerTeamBattleFormationInfo.HuanShouItem _0024yWb(ProPlayerTeamBattleFormationHuanShouItem p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new PlayerTeamBattleFormationInfo.HuanShouItem
		{
			m_prefabIndex = p1.PrefabIndex,
			m_huanShouInstanceInfo = _0024jfB(p1.HuanShouInstanceInfo)
		};
	}

	public static ProPlayerTeamBattleFormationHuanShouItem _0024YWb(PlayerTeamBattleFormationInfo.HuanShouItem p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProPlayerTeamBattleFormationHuanShouItem
		{
			PrefabIndex = p1.m_prefabIndex,
			HuanShouInstanceInfo = _0024JfB(p1.m_huanShouInstanceInfo)
		};
	}

	public static List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024zWb(IEnumerable<ProPlayerTeamBattleFormationReInforceItem> p1)
	{
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
		foreach (ProPlayerTeamBattleFormationReInforceItem item in p1)
		{
			list.Add(_0024ZWb(item));
		}
		return list;
	}

	public static PlayerTeamBattleFormationInfo.ReInforceItem _0024ZWb(ProPlayerTeamBattleFormationReInforceItem p1)
	{
		return new PlayerTeamBattleFormationInfo.ReInforceItem
		{
			m_charId = p1.CharId,
			m_skinId = p1.SkinId,
			m_star = p1.Star,
			m_skillId = p1.SkillId
		};
	}

	public static ProPlayerTeamBattleFormationReInforceItem _0024axb(PlayerTeamBattleFormationInfo.ReInforceItem p1)
	{
		return new ProPlayerTeamBattleFormationReInforceItem
		{
			CharId = p1.m_charId,
			SkinId = p1.m_skinId,
			Star = p1.m_star,
			SkillId = p1.m_skillId
		};
	}

	public static ProCharacterStargazingStepInstanceInfo _0024Axb(CharacterStargazingStepInfo p1)
	{
		return new ProCharacterStargazingStepInstanceInfo
		{
			StepId = p1.StepId,
			Level = p1.Level
		};
	}

	public static CharacterStargazingStepInfo _0024bxb(ProCharacterStargazingStepInstanceInfo p1)
	{
		return new CharacterStargazingStepInfo
		{
			StepId = p1.StepId,
			Level = p1.Level
		};
	}

	public static ProCharInstanceInfo _0024Bxb(CharInstanceInfo p1)
	{
		ProCharInstanceInfo proCharInstanceInfo = new ProCharInstanceInfo();
		proCharInstanceInfo.BtName = p1.m_btName;
		proCharInstanceInfo.CharId = p1.m_charId;
		proCharInstanceInfo.HpPercent = p1.m_hpPercent;
		proCharInstanceInfo.HpValue = p1.m_hpValue;
		proCharInstanceInfo.Level = p1.m_level;
		proCharInstanceInfo.Star = p1.m_star;
		proCharInstanceInfo.CurrentKillEffectId = p1.m_currentKillEffectId;
		proCharInstanceInfo.CurrentSkinId = p1.m_currentSkin;
		proCharInstanceInfo.CurrentSkillEffectId = p1.m_currentSkillEffectId;
		proCharInstanceInfo.BattlePower = p1.m_battlePower;
		proCharInstanceInfo.InnerPowerMain = p1.m_innerPowerInfo.Branch2Level.get_Item(InnerPowerBranch.InnerPowerBranch_Main);
		proCharInstanceInfo.InnerPowerSupport1 = p1.m_innerPowerInfo.Branch2Level.get_Item(InnerPowerBranch.InnerPowerBranch_Support1);
		proCharInstanceInfo.InnerPowerSupport2 = p1.m_innerPowerInfo.Branch2Level.get_Item(InnerPowerBranch.InnerPowerBranch_Support2);
		proCharInstanceInfo.InnerForceInfo = _0024yxb(p1.m_innerPowerInfo.InnerForceInfo);
		proCharInstanceInfo.SkillIds.AddRange(p1.m_selectedSkillIds);
		proCharInstanceInfo.PassiveSkillIds.AddRange(p1.m_selectedPassiveSkillIds);
		proCharInstanceInfo.ReInforceIds.AddRange(p1.m_reinforceIds);
		if (p1.m_weapon != null)
		{
			proCharInstanceInfo.Weapon = _0024Dxb(p1.m_weapon);
		}
		if (p1.m_equips != null)
		{
			foreach (CharacterEquipInstanceInfo equip in p1.m_equips)
			{
				ProCharacterEquipInstanceInfo item = _0024Exb(equip);
				proCharInstanceInfo.Equips.Add(item);
			}
		}
		proCharInstanceInfo.StargazingInfos.AddRange(p1.m_stargazingInfos.Select((CharacterStargazingStepInfo characterStargazingStepInfo) => new ProCharacterStargazingStepInstanceInfo
		{
			StepId = characterStargazingStepInfo.StepId,
			Level = characterStargazingStepInfo.Level
		}));
		proCharInstanceInfo.BigStarStepInfos.AddRange(p1.m_bigStarStepInfos.Select((CharacterStargazingStepInfo characterStargazingStepInfo) => new ProCharacterStargazingStepInstanceInfo
		{
			StepId = characterStargazingStepInfo.StepId,
			Level = characterStargazingStepInfo.Level
		}));
		proCharInstanceInfo.SelectBigStarStepId = p1.m_selectBigStarStepId;
		foreach (CharacterFetterInfo fettersInfo in p1.m_fettersInfos)
		{
			ProCharacterFetterInfo proCharacterFetterInfo = new ProCharacterFetterInfo
			{
				FetterGroupId = fettersInfo.FetterGroupId
			};
			proCharacterFetterInfo.StarIndex = fettersInfo.StarIndex;
			proCharacterFetterInfo.StargazingIndex = fettersInfo.StargazingIndex;
			proCharInstanceInfo.FetterInfos.Add(proCharacterFetterInfo);
		}
		proCharInstanceInfo.StarCrystalInfo = _0024vxb(p1.m_starCrystalInfo);
		proCharInstanceInfo.DivineWeaponUnitInfos.AddRange(_0024wxb(p1.m_divineWeaponUnitInfo));
		proCharInstanceInfo.IsBasicInfo = p1.m_isBasicInfo;
		proCharInstanceInfo.GodDemonInfo = _0024aXb(p1.GodDemonInfo);
		proCharInstanceInfo.SourceFrom = (int)p1.SourceFrom;
		proCharInstanceInfo.PVPBloodTitleId = p1.PVPBloodTitleId;
		return proCharInstanceInfo;
	}

	public static ProCharInstanceInfo _0024cxb(CharInstanceInfo p1)
	{
		return new ProCharInstanceInfo
		{
			CharId = p1.m_charId,
			Level = p1.m_level,
			CurrentSkinId = p1.m_currentSkin,
			CurrentKillEffectId = p1.m_currentKillEffectId,
			CurrentSkillEffectId = p1.m_currentSkillEffectId,
			Star = p1.m_star,
			IsBasicInfo = true,
			SourceFrom = (int)p1.SourceFrom,
			PVPBloodTitleId = p1.PVPBloodTitleId,
			GodDemonInfo = _0024aXb(p1.GodDemonInfo)
		};
	}

	public static CharInstanceInfo _0024Cxb(ProCharInstanceInfo p1)
	{
		CharInstanceInfo charInstanceInfo = new CharInstanceInfo();
		charInstanceInfo.m_btName = p1.BtName;
		charInstanceInfo.m_charId = p1.CharId;
		charInstanceInfo.m_hpPercent = p1.HpPercent;
		charInstanceInfo.m_hpValue = p1.HpValue;
		charInstanceInfo.m_level = p1.Level;
		charInstanceInfo.m_star = p1.Star;
		charInstanceInfo.m_currentKillEffectId = p1.CurrentKillEffectId;
		charInstanceInfo.m_currentSkin = p1.CurrentSkinId;
		charInstanceInfo.m_currentSkillEffectId = p1.CurrentSkillEffectId;
		charInstanceInfo.m_battlePower = p1.BattlePower;
		charInstanceInfo.m_selectedSkillIds.AddRange(p1.SkillIds);
		charInstanceInfo.m_selectedPassiveSkillIds.AddRange(p1.PassiveSkillIds);
		charInstanceInfo.m_reinforceIds.AddRange(p1.ReInforceIds);
		if (p1.Weapon != null)
		{
			charInstanceInfo.m_weapon = _0024dxb(p1.Weapon);
		}
		charInstanceInfo.m_innerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Main, p1.InnerPowerMain);
		charInstanceInfo.m_innerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Support1, p1.InnerPowerSupport1);
		charInstanceInfo.m_innerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Support2, p1.InnerPowerSupport2);
		if (p1.InnerForceInfo != null)
		{
			charInstanceInfo.m_innerPowerInfo.InnerForceInfo = _0024Yxb(p1.InnerForceInfo);
		}
		if (p1.Equips != null)
		{
			foreach (ProCharacterEquipInstanceInfo equip in p1.Equips)
			{
				CharacterEquipInstanceInfo item = _0024exb(equip);
				charInstanceInfo.m_equips.Add(item);
			}
		}
		if (p1.StargazingInfos != null)
		{
			charInstanceInfo.m_stargazingInfos.AddRange(p1.StargazingInfos.Select((ProCharacterStargazingStepInstanceInfo proCharacterStargazingStepInstanceInfo) => new CharacterStargazingStepInfo
			{
				StepId = proCharacterStargazingStepInstanceInfo.StepId,
				Level = proCharacterStargazingStepInstanceInfo.Level
			}));
		}
		if (p1.BigStarStepInfos != null)
		{
			charInstanceInfo.m_bigStarStepInfos.AddRange(p1.BigStarStepInfos.Select((ProCharacterStargazingStepInstanceInfo proCharacterStargazingStepInstanceInfo) => new CharacterStargazingStepInfo
			{
				StepId = proCharacterStargazingStepInstanceInfo.StepId,
				Level = proCharacterStargazingStepInstanceInfo.Level
			}));
		}
		charInstanceInfo.m_selectBigStarStepId = p1.SelectBigStarStepId;
		foreach (ProCharacterFetterInfo fetterInfo in p1.FetterInfos)
		{
			CharacterFetterInfo characterFetterInfo = new CharacterFetterInfo
			{
				FetterGroupId = fetterInfo.FetterGroupId
			};
			characterFetterInfo.StarIndex = fetterInfo.StarIndex;
			characterFetterInfo.StargazingIndex = fetterInfo.StargazingIndex;
			charInstanceInfo.m_fettersInfos.Add(characterFetterInfo);
		}
		if (p1.StarCrystalInfo != null)
		{
			charInstanceInfo.m_starCrystalInfo = _0024Vxb(p1.StarCrystalInfo);
		}
		if (p1.DivineWeaponUnitInfos != null)
		{
			charInstanceInfo.m_divineWeaponUnitInfo = _0024Wxb(p1.DivineWeaponUnitInfos);
		}
		charInstanceInfo.m_isBasicInfo = p1.IsBasicInfo;
		charInstanceInfo.GodDemonInfo = _0024AXb(p1.GodDemonInfo);
		charInstanceInfo.SourceFrom = (CharInstanceSourceFrom)p1.SourceFrom;
		charInstanceInfo.PVPBloodTitleId = p1.PVPBloodTitleId;
		return charInstanceInfo;
	}

	public static WeaponInstanceInfo _0024dxb(ProWeaponInstanceInfo p1)
	{
		WeaponInstanceInfo weaponInstanceInfo = new WeaponInstanceInfo(p1.Charid);
		weaponInstanceInfo.WeaponId = p1.WeaponId;
		weaponInstanceInfo.EnhanceLevel = p1.EnhanceLevel;
		weaponInstanceInfo.SoulItemInfos[0] = _0024Ywb(p1.Soul1) as SoulItemInfo;
		weaponInstanceInfo.SoulItemInfos[1] = _0024Ywb(p1.Soul2) as SoulItemInfo;
		weaponInstanceInfo.SoulItemInfos[2] = _0024Ywb(p1.Soul3) as SoulItemInfo;
		weaponInstanceInfo.Grade = p1.Grade;
		if (p1.OutSideEnhanceInfo != null)
		{
			weaponInstanceInfo.OutSideEnhance = new WeaponOutSideEnhanceInstanceInfo
			{
				Source = (GameFunctionType)p1.OutSideEnhanceInfo.Source
			};
			foreach (ProDictionary item in p1.OutSideEnhanceInfo.SourceExtInfo)
			{
				weaponInstanceInfo.OutSideEnhance.SourceExtInfo.Add(item.Key, item.Value);
			}
			if (p1.OutSideEnhanceInfo.BufIds.Count > 0)
			{
				weaponInstanceInfo.OutSideEnhance.BufIds.AddRange(p1.OutSideEnhanceInfo.BufIds);
			}
		}
		return weaponInstanceInfo;
	}

	public static ProWeaponInstanceInfo _0024Dxb(WeaponInstanceInfo p1)
	{
		ProWeaponInstanceInfo proWeaponInstanceInfo = new ProWeaponInstanceInfo();
		proWeaponInstanceInfo.Charid = p1.CharId;
		proWeaponInstanceInfo.WeaponId = p1.WeaponId;
		proWeaponInstanceInfo.EnhanceLevel = p1.EnhanceLevel;
		proWeaponInstanceInfo.Soul1 = _0024zwb(p1.SoulItemInfos[0]);
		proWeaponInstanceInfo.Soul2 = _0024zwb(p1.SoulItemInfos[1]);
		proWeaponInstanceInfo.Soul3 = _0024zwb(p1.SoulItemInfos[2]);
		proWeaponInstanceInfo.Grade = p1.Grade;
		if (p1.OutSideEnhance != null)
		{
			proWeaponInstanceInfo.OutSideEnhanceInfo = new ProWeaponOutSideEnhanceInfo
			{
				Source = (int)p1.OutSideEnhance.Source
			};
			foreach (KeyValuePair<int, int> item2 in p1.OutSideEnhance.SourceExtInfo)
			{
				ProDictionary item = new ProDictionary
				{
					Key = item2.Key,
					Value = item2.Value
				};
				proWeaponInstanceInfo.OutSideEnhanceInfo.SourceExtInfo.Add(item);
			}
			if (p1.OutSideEnhance.BufIds.Count > 0)
			{
				proWeaponInstanceInfo.OutSideEnhanceInfo.BufIds.AddRange(p1.OutSideEnhance.BufIds);
			}
		}
		return proWeaponInstanceInfo;
	}

	public static CharacterEquipInstanceInfo _0024exb(ProCharacterEquipInstanceInfo p1)
	{
		return new CharacterEquipInstanceInfo(p1.CharId, (CharacterEquipType)p1.EquipType)
		{
			m_scrollInfo = (_0024Ywb(p1.ScrollInfo) as InstanceBagItem),
			m_section = p1.Section
		};
	}

	public static ProCharacterEquipInstanceInfo _0024Exb(CharacterEquipInstanceInfo p1)
	{
		return new ProCharacterEquipInstanceInfo
		{
			CharId = p1.m_charId,
			EquipType = (int)p1.m_equipType,
			Section = p1.m_section,
			ScrollInfo = _0024zwb(p1.m_scrollInfo)
		};
	}

	public static ProBattleProcessInfo _0024fxb(BattleProcessInfo p1)
	{
		ProBattleProcessInfo proBattleProcessInfo = new ProBattleProcessInfo();
		proBattleProcessInfo.BattleType = (int)p1.m_battleType;
		for (int i = 0; i < p1.m_params.Length; i++)
		{
			proBattleProcessInfo.Params.Add(p1.m_params[i]);
		}
		proBattleProcessInfo.RandomSeed = p1.m_randomSeed;
		proBattleProcessInfo.ControllerId = (int)p1.m_controllerId;
		if (p1.m_friendAidBattleInfo != null)
		{
			proBattleProcessInfo.FriendAidBattleInfo = _0024gxb(p1.m_friendAidBattleInfo);
		}
		if (p1.m_botGameAidBattleInfo != null)
		{
			foreach (BotGameAidBattleInfo item in p1.m_botGameAidBattleInfo)
			{
				ProBotGameAidBattleInfo proBotGameAidBattleInfo = _0024fyb(item);
				if (proBotGameAidBattleInfo != null)
				{
					proBattleProcessInfo.BotGameAidBattleInfos.Add(proBotGameAidBattleInfo);
				}
			}
		}
		return proBattleProcessInfo;
	}

	public static BattleProcessInfo _0024Fxb(ProBattleProcessInfo p1)
	{
		BattleProcessInfo battleProcessInfo = new BattleProcessInfo();
		battleProcessInfo.m_battleType = (BattleType)p1.BattleType;
		for (int i = 0; i < p1.Params.Count; i++)
		{
			if (i < battleProcessInfo.m_params.Length)
			{
				battleProcessInfo.m_params[i] = p1.Params.get_Item(i);
			}
		}
		battleProcessInfo.m_randomSeed = p1.RandomSeed;
		battleProcessInfo.m_controllerId = (ControllerId)p1.ControllerId;
		if (p1.FriendAidBattleInfo != null)
		{
			battleProcessInfo.m_friendAidBattleInfo = _0024Gxb(p1.FriendAidBattleInfo);
		}
		if (p1.BotGameAidBattleInfos != null && p1.BotGameAidBattleInfos.Count > 0)
		{
			if (battleProcessInfo.m_botGameAidBattleInfo == null)
			{
				battleProcessInfo.m_botGameAidBattleInfo = new List<BotGameAidBattleInfo>();
			}
			foreach (ProBotGameAidBattleInfo botGameAidBattleInfo2 in p1.BotGameAidBattleInfos)
			{
				BotGameAidBattleInfo botGameAidBattleInfo = _0024Fyb(botGameAidBattleInfo2);
				if (botGameAidBattleInfo != null)
				{
					battleProcessInfo.m_botGameAidBattleInfo.Add(botGameAidBattleInfo);
				}
			}
		}
		return battleProcessInfo;
	}

	public static ProFriendAidBattleInfo _0024gxb(FriendAidBattleInfo p1)
	{
		ProFriendAidBattleInfo proFriendAidBattleInfo = new ProFriendAidBattleInfo
		{
			UserId = p1.m_userId,
			UserName = p1.m_userName,
			IsFriend = p1.m_isFriend,
			HeadIcon = p1.m_headIcon,
			IsConfirm = p1.m_isConfirm
		};
		if (p1.m_charInfo != null)
		{
			proFriendAidBattleInfo.CharInfo = _0024Bxb(p1.m_charInfo);
		}
		return proFriendAidBattleInfo;
	}

	public static FriendAidBattleInfo _0024Gxb(ProFriendAidBattleInfo p1)
	{
		FriendAidBattleInfo friendAidBattleInfo = new FriendAidBattleInfo
		{
			m_userId = p1.UserId,
			m_userName = p1.UserName,
			m_isFriend = p1.IsFriend,
			m_headIcon = p1.HeadIcon,
			m_isConfirm = p1.IsConfirm
		};
		if (p1.CharInfo != null)
		{
			friendAidBattleInfo.m_charInfo = _0024Cxb(p1.CharInfo);
		}
		return friendAidBattleInfo;
	}

	public static ProBattleFormationArchiveInfo _0024hxb(BattleFormationArchiveInfo p1)
	{
		ProBattleFormationArchiveInfo proBattleFormationArchiveInfo = new ProBattleFormationArchiveInfo();
		proBattleFormationArchiveInfo.ArchType = (int)p1.m_archiveType;
		proBattleFormationArchiveInfo.BattleAssistId = p1.m_battleAssistId;
		proBattleFormationArchiveInfo.FormationCharIds.AddRange(p1.m_formationCharIds);
		proBattleFormationArchiveInfo.ForceActionOrderCharIds.AddRange(p1.m_forceActionOrderCharIds);
		foreach (PlayerTeamBattleFormationInfo.ReInforceItem reforceItem in p1.m_reforceItems)
		{
			proBattleFormationArchiveInfo.FormationReInforceItems.Add(_0024axb(reforceItem));
		}
		return proBattleFormationArchiveInfo;
	}

	public static BattleFormationArchiveInfo _0024Hxb(ProBattleFormationArchiveInfo p1)
	{
		BattleFormationArchiveInfo battleFormationArchiveInfo = new BattleFormationArchiveInfo();
		battleFormationArchiveInfo.m_archiveType = (BattleFormationArchiveType)p1.ArchType;
		battleFormationArchiveInfo.m_formationCharIds.AddRange(p1.FormationCharIds);
		battleFormationArchiveInfo.m_battleAssistId = p1.BattleAssistId;
		battleFormationArchiveInfo.m_forceActionOrderCharIds.AddRange(p1.ForceActionOrderCharIds);
		foreach (ProPlayerTeamBattleFormationReInforceItem formationReInforceItem in p1.FormationReInforceItems)
		{
			battleFormationArchiveInfo.m_reforceItems.Add(_0024ZWb(formationReInforceItem));
		}
		return battleFormationArchiveInfo;
	}

	public static ProParticularBufInfo _0024ixb(ParticularBufInfo p1)
	{
		return new ProParticularBufInfo
		{
			CharId = p1.CharId,
			BufId = p1.BufId,
			BufSrcType = (int)p1.BufSrcType
		};
	}

	public static ParticularBufInfo _0024Ixb(ProParticularBufInfo p1)
	{
		return new ParticularBufInfo
		{
			CharId = p1.CharId,
			BufId = p1.BufId,
			BufSrcType = (BufSrcType)p1.BufSrcType
		};
	}

	public static ProPlayerEnvironmentInfo _0024jxb(PlayerEnvironmentInfo p1)
	{
		ProPlayerEnvironmentInfo proPlayerEnvironmentInfo = new ProPlayerEnvironmentInfo
		{
			PlayerCtxKey = p1.UserId
		};
		foreach (PlayerEnvironmentInfo.BuffInfo envBuff in p1.EnvBuffs)
		{
			proPlayerEnvironmentInfo.EnvBuffs.Add(new ProPlayerEnvironmentInfo.Types.ProBuffInfo
			{
				BuffId = envBuff.BuffId,
				BufSrcType = (int)envBuff.SrcType
			});
		}
		proPlayerEnvironmentInfo.HXSkins.AddRange(p1.HXSkins);
		foreach (KeyValuePair<PlayerEnvExtType, int> extParam in p1.ExtParams)
		{
			proPlayerEnvironmentInfo.ExtParams.Add((int)extParam.Key, extParam.Value);
		}
		return proPlayerEnvironmentInfo;
	}

	public static PlayerEnvironmentInfo _0024Jxb(ProPlayerEnvironmentInfo p1)
	{
		PlayerEnvironmentInfo playerEnvironmentInfo = new PlayerEnvironmentInfo
		{
			UserId = p1.PlayerCtxKey
		};
		foreach (ProPlayerEnvironmentInfo.Types.ProBuffInfo envBuff in p1.EnvBuffs)
		{
			playerEnvironmentInfo.EnvBuffs.Add(new PlayerEnvironmentInfo.BuffInfo
			{
				BuffId = envBuff.BuffId,
				SrcType = (BufSrcType)envBuff.BufSrcType
			});
		}
		playerEnvironmentInfo.HXSkins.AddRange(p1.HXSkins);
		foreach (KeyValuePair<int, int> extParam in p1.ExtParams)
		{
			playerEnvironmentInfo.ExtParams.set_Item((PlayerEnvExtType)extParam.Key, extParam.Value);
		}
		return playerEnvironmentInfo;
	}

	public static ProCharacterBattleStatistics _0024kxb(CharacterBattleStatistics p1)
	{
		ProCharacterBattleStatistics proCharacterBattleStatistics = new ProCharacterBattleStatistics();
		proCharacterBattleStatistics.CharId = p1.CharId;
		proCharacterBattleStatistics.ActorId = p1.ActorId;
		proCharacterBattleStatistics.AttackFast = p1.AttackFast;
		proCharacterBattleStatistics.BeDamaged = p1.BeDamaged;
		proCharacterBattleStatistics.CurTurnBeDamaged = p1.CurTurnBeDamaged;
		proCharacterBattleStatistics.LastTurnBeDamaged = p1.LastTurnBeDamaged;
		proCharacterBattleStatistics.ChasingStrike = p1.ChasingStrike;
		proCharacterBattleStatistics.CooperateAttack = p1.CooperateAttack;
		proCharacterBattleStatistics.Critical = p1.Critical;
		proCharacterBattleStatistics.Damage = p1.Damage;
		proCharacterBattleStatistics.BossDamage = p1.BossDamgage;
		proCharacterBattleStatistics.DoubleAttack = p1.DoubleAttack;
		proCharacterBattleStatistics.Dodge = p1.Dodge;
		proCharacterBattleStatistics.Heal = p1.Heal;
		proCharacterBattleStatistics.HealNum = p1.HealNum;
		proCharacterBattleStatistics.Guard = p1.Guard;
		proCharacterBattleStatistics.TreasureBoxes = p1.TreasureBoxes;
		foreach (KeyValuePair<int, int> item in p1.UseSkill)
		{
			proCharacterBattleStatistics.UseSkill.Add(item.Key, item.Value);
		}
		proCharacterBattleStatistics.KillEnemies = p1.KillEnemies;
		proCharacterBattleStatistics.KillCharacterEnemies = p1.KillCharacterEnemies;
		proCharacterBattleStatistics.KillerId = p1.KillerId;
		proCharacterBattleStatistics.DeadTurn = p1.DeadTurn;
		proCharacterBattleStatistics.MaxDamage = p1.MaxDamage;
		proCharacterBattleStatistics.MaxDamageSource = _0024lxb(p1.MaxDamageSource);
		foreach (KeyValuePair<int, int> item2 in p1.Turn2KillEnemyCount)
		{
			proCharacterBattleStatistics.Turn2KillEnemyCount.Add(item2.Key, item2.Value);
		}
		proCharacterBattleStatistics.SkinId = p1.SkinId;
		proCharacterBattleStatistics.Star = p1.Star;
		proCharacterBattleStatistics.Level = p1.Level;
		proCharacterBattleStatistics.MasterCharId = p1.MasterCharId;
		return proCharacterBattleStatistics;
	}

	public static CharacterBattleStatistics _0024Kxb(ProCharacterBattleStatistics p1)
	{
		CharacterBattleStatistics characterBattleStatistics = new CharacterBattleStatistics();
		characterBattleStatistics.CharId = p1.CharId;
		characterBattleStatistics.ActorId = p1.ActorId;
		characterBattleStatistics.AttackFast = p1.AttackFast;
		characterBattleStatistics.BeDamaged = p1.BeDamaged;
		characterBattleStatistics.LastTurnBeDamaged = p1.LastTurnBeDamaged;
		characterBattleStatistics.CurTurnBeDamaged = p1.CurTurnBeDamaged;
		characterBattleStatistics.ChasingStrike = p1.ChasingStrike;
		characterBattleStatistics.CooperateAttack = p1.CooperateAttack;
		characterBattleStatistics.Critical = p1.Critical;
		characterBattleStatistics.Damage = p1.Damage;
		characterBattleStatistics.BossDamgage = p1.BossDamage;
		characterBattleStatistics.DoubleAttack = p1.DoubleAttack;
		characterBattleStatistics.Dodge = p1.Dodge;
		characterBattleStatistics.Heal = p1.Heal;
		characterBattleStatistics.HealNum = p1.HealNum;
		characterBattleStatistics.Guard = p1.Guard;
		characterBattleStatistics.TreasureBoxes = p1.TreasureBoxes;
		foreach (KeyValuePair<int, int> item in p1.UseSkill)
		{
			characterBattleStatistics.UseSkill.Add(item.Key, item.Value);
		}
		characterBattleStatistics.KillEnemies = p1.KillEnemies;
		characterBattleStatistics.KillCharacterEnemies = p1.KillCharacterEnemies;
		characterBattleStatistics.KillerId = p1.KillerId;
		characterBattleStatistics.DeadTurn = p1.DeadTurn;
		characterBattleStatistics.MaxDamage = p1.MaxDamage;
		characterBattleStatistics.MaxDamageSource = _0024Lxb(p1.MaxDamageSource);
		foreach (KeyValuePair<int, int> item2 in p1.Turn2KillEnemyCount)
		{
			characterBattleStatistics.Turn2KillEnemyCount.Add(item2.Key, item2.Value);
		}
		characterBattleStatistics.SkinId = p1.SkinId;
		characterBattleStatistics.Star = p1.Star;
		characterBattleStatistics.Level = p1.Level;
		characterBattleStatistics.MasterCharId = p1.MasterCharId;
		return characterBattleStatistics;
	}

	public static ProDamageSourceInfo _0024lxb(DamageSourceInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProDamageSourceInfo
		{
			SrcType = (int)p1.m_srcType,
			SrcParam1 = p1.m_srcParam1
		};
	}

	public static DamageSourceInfo _0024Lxb(ProDamageSourceInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new DamageSourceInfo
		{
			m_srcType = (DamageSourceType)p1.SrcType,
			m_srcParam1 = p1.SrcParam1
		};
	}

	public static ProPlayerBattleStatistics _0024mxb(PlayerBattleStatistics p1)
	{
		ProPlayerBattleStatistics proPlayerBattleStatistics = new ProPlayerBattleStatistics();
		foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in p1.ChacterBattleStatisticsInfos)
		{
			proPlayerBattleStatistics.CharStatisticsInfos.Add(_0024kxb(chacterBattleStatisticsInfo));
		}
		return proPlayerBattleStatistics;
	}

	public static PlayerBattleStatistics _0024Mxb(ProPlayerBattleStatistics p1)
	{
		PlayerBattleStatistics playerBattleStatistics = new PlayerBattleStatistics();
		foreach (ProCharacterBattleStatistics charStatisticsInfo in p1.CharStatisticsInfos)
		{
			playerBattleStatistics.ChacterBattleStatisticsInfos.Add(_0024Kxb(charStatisticsInfo));
		}
		return playerBattleStatistics;
	}

	public static ProNpcBattleStatistics _0024nxb(NpcBattleStatistics p1)
	{
		ProNpcBattleStatistics proNpcBattleStatistics = new ProNpcBattleStatistics();
		foreach (CharacterBattleStatistics characterBattleStatisticsInfo in p1.CharacterBattleStatisticsInfos)
		{
			proNpcBattleStatistics.CharStatisticsInfos.Add(_0024kxb(characterBattleStatisticsInfo));
		}
		return proNpcBattleStatistics;
	}

	public static NpcBattleStatistics _0024Nxb(ProNpcBattleStatistics p1)
	{
		NpcBattleStatistics npcBattleStatistics = new NpcBattleStatistics();
		foreach (ProCharacterBattleStatistics charStatisticsInfo in p1.CharStatisticsInfos)
		{
			npcBattleStatistics.CharacterBattleStatisticsInfos.Add(_0024Kxb(charStatisticsInfo));
		}
		return npcBattleStatistics;
	}

	public static ProBattleResultStatInfo _0024oxb(BattleResultStatInfo p1)
	{
		ProBattleResultStatInfo proBattleResultStatInfo = new ProBattleResultStatInfo();
		proBattleResultStatInfo.BattleSceneId = p1.m_battleSceneId;
		proBattleResultStatInfo.BattleTurnCount = p1.m_battleTurnCount;
		proBattleResultStatInfo.Grade = p1.m_grade;
		proBattleResultStatInfo.ActionCount = p1.m_actionCount;
		proBattleResultStatInfo.SixXuanXuMaxBattleRate = p1.m_sixXuanXuMaxBattleRate;
		proBattleResultStatInfo.MajorBattleFieldRemainingSupply = p1.m_majorBattleFieldRemainingSupply;
		if (p1.m_attackerKillEnemyList != null)
		{
			proBattleResultStatInfo.AttackerKillEnemyList.AddRange(p1.m_attackerKillEnemyList);
		}
		foreach (KeyValuePair<string, PlayerBattleStatistics> userId2BattleStatistic in p1.m_userId2BattleStatistics)
		{
			ProPlayerBattleStatistics value = _0024mxb(userId2BattleStatistic.Value);
			proBattleResultStatInfo.UserId2BattleStatistics.Add(userId2BattleStatistic.Key, value);
		}
		foreach (KeyValuePair<int, NpcBattleStatistics> npcCharId2BattleStatistic in p1.m_npcCharId2BattleStatistics)
		{
			proBattleResultStatInfo.NpcCharId2BattleStatistics.Add(npcCharId2BattleStatistic.Key, _0024nxb(npcCharId2BattleStatistic.Value));
		}
		if (p1.m_completedAchievementIds != null)
		{
			proBattleResultStatInfo.CompletedAchievementIds.AddRange(p1.m_completedAchievementIds);
		}
		if (p1.m_deadAttackerCharIds != null)
		{
			proBattleResultStatInfo.DeadAttackerCharIds.AddRange(p1.m_deadAttackerCharIds);
		}
		if (p1.m_gainedTreasureBoxIds != null)
		{
			proBattleResultStatInfo.GainedTreasureBoxIds.AddRange(p1.m_gainedTreasureBoxIds);
		}
		foreach (KeyValuePair<string, List<int>> userId2FormationCharId in p1.m_userId2FormationCharIds)
		{
			ProInt32List value2 = _0024yzb(userId2FormationCharId.Value);
			proBattleResultStatInfo.UserId2FormationCharIds.Add(userId2FormationCharId.Key, value2);
		}
		foreach (ActorHpRemainWhenBattleEnd actorHpRemainWhenBattleEndInfo in p1.m_actorHpRemainWhenBattleEndInfos)
		{
			proBattleResultStatInfo.ActorHpRemainWhenBattleEndInfos.Add(_0024xxb(actorHpRemainWhenBattleEndInfo));
		}
		proBattleResultStatInfo.StatWithCondInfo = _0024rxb(p1.m_statWithCondInfos);
		foreach (KeyValuePair<string, PlayerSouShenCardStatistics> item in p1.m_souShenCardStat)
		{
			ProPlayerSouShenCardStatistics proPlayerSouShenCardStatistics = _0024txb(item.Value);
			proPlayerSouShenCardStatistics.UserId = item.Key;
			proBattleResultStatInfo.PlayerSouShenCardStat.Add(proPlayerSouShenCardStatistics);
		}
		proBattleResultStatInfo.CTriditionalStyleStatisticsInfo = _0024qxb(p1.m_cTriditionalStyleStatisticsInfo);
		return proBattleResultStatInfo;
	}

	public static BattleResultStatInfo _0024Oxb(ProBattleResultStatInfo p1)
	{
		BattleResultStatInfo battleResultStatInfo = new BattleResultStatInfo();
		battleResultStatInfo.m_battleSceneId = p1.BattleSceneId;
		battleResultStatInfo.m_battleTurnCount = p1.BattleTurnCount;
		battleResultStatInfo.m_grade = p1.Grade;
		battleResultStatInfo.m_actionCount = p1.ActionCount;
		battleResultStatInfo.m_sixXuanXuMaxBattleRate = p1.SixXuanXuMaxBattleRate;
		battleResultStatInfo.m_majorBattleFieldRemainingSupply = p1.MajorBattleFieldRemainingSupply;
		if (battleResultStatInfo.m_attackerKillEnemyList == null)
		{
			battleResultStatInfo.m_attackerKillEnemyList = new List<int>();
		}
		battleResultStatInfo.m_attackerKillEnemyList.AddRange(p1.AttackerKillEnemyList);
		foreach (KeyValuePair<string, ProPlayerBattleStatistics> userId2BattleStatistic in p1.UserId2BattleStatistics)
		{
			PlayerBattleStatistics value = _0024Mxb(userId2BattleStatistic.Value);
			battleResultStatInfo.m_userId2BattleStatistics.Add(userId2BattleStatistic.Key, value);
		}
		foreach (KeyValuePair<int, ProNpcBattleStatistics> npcCharId2BattleStatistic in p1.NpcCharId2BattleStatistics)
		{
			battleResultStatInfo.m_npcCharId2BattleStatistics.Add(npcCharId2BattleStatistic.Key, _0024Nxb(npcCharId2BattleStatistic.Value));
		}
		if (battleResultStatInfo.m_completedAchievementIds == null)
		{
			battleResultStatInfo.m_completedAchievementIds = new List<int>();
		}
		battleResultStatInfo.m_completedAchievementIds.AddRange(p1.CompletedAchievementIds);
		if (battleResultStatInfo.m_deadAttackerCharIds == null)
		{
			battleResultStatInfo.m_deadAttackerCharIds = new List<int>();
		}
		battleResultStatInfo.m_deadAttackerCharIds.AddRange(p1.DeadAttackerCharIds);
		if (battleResultStatInfo.m_gainedTreasureBoxIds == null)
		{
			battleResultStatInfo.m_gainedTreasureBoxIds = new List<int>();
		}
		battleResultStatInfo.m_gainedTreasureBoxIds.AddRange(p1.GainedTreasureBoxIds);
		foreach (KeyValuePair<string, ProInt32List> userId2FormationCharId in p1.UserId2FormationCharIds)
		{
			List<int> value2 = _0024Yzb(userId2FormationCharId.Value);
			battleResultStatInfo.m_userId2FormationCharIds.Add(userId2FormationCharId.Key, value2);
		}
		foreach (ProActorHpRemainWhenBattleEnd actorHpRemainWhenBattleEndInfo in p1.ActorHpRemainWhenBattleEndInfos)
		{
			battleResultStatInfo.m_actorHpRemainWhenBattleEndInfos.Add(_0024Xxb(actorHpRemainWhenBattleEndInfo));
		}
		battleResultStatInfo.m_statWithCondInfos.AddRange(_0024Rxb(p1.StatWithCondInfo));
		foreach (ProPlayerSouShenCardStatistics item in p1.PlayerSouShenCardStat)
		{
			PlayerSouShenCardStatistics value3 = _0024Txb(item);
			battleResultStatInfo.m_souShenCardStat.set_Item(item.UserId, value3);
		}
		battleResultStatInfo.m_cTriditionalStyleStatisticsInfo = _0024Qxb(p1.CTriditionalStyleStatisticsInfo);
		return battleResultStatInfo;
	}

	public static BattleStatisticsInfo _0024pxb(ProBattleStatisticsInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BattleStatisticsInfo battleStatisticsInfo = new BattleStatisticsInfo
		{
			BattleTurnCount = p1.BattleTurnCount,
			MajorBattleFieldRemainingSupply = p1.MajorBattleFieldRemainingSupply
		};
		foreach (KeyValuePair<string, ProPlayerBattleStatistics> playerStatisticsInfo in p1.PlayerStatisticsInfos)
		{
			battleStatisticsInfo.PlayerStatisticsInfos.Add(playerStatisticsInfo.Key, _0024Mxb(playerStatisticsInfo.Value));
		}
		foreach (KeyValuePair<int, ProNpcBattleStatistics> npcStatisticsInfo in p1.NpcStatisticsInfos)
		{
			battleStatisticsInfo.NpcStatisticsInfos.Add(npcStatisticsInfo.Key, _0024Nxb(npcStatisticsInfo.Value));
		}
		foreach (KeyValuePair<string, ProPlayerSouShenCardStatistics> souShenCardStat in p1.SouShenCardStats)
		{
			battleStatisticsInfo.SouShenCardStats.Add(souShenCardStat.Key, _0024Txb(souShenCardStat.Value));
		}
		foreach (KeyValuePair<int, ProBattleActorSnapshotStatistics> actorSnapshotInfo in p1.ActorSnapshotInfos)
		{
			battleStatisticsInfo.ActorSnapshotInfos.Add(actorSnapshotInfo.Key, _0024Zxb(actorSnapshotInfo.Value));
		}
		battleStatisticsInfo.CTriditionalStyleStatisticsInfo = _0024Qxb(p1.CTriditionalStyleStatisticsInfo);
		return battleStatisticsInfo;
	}

	public static ProBattleStatisticsInfo _0024Pxb(BattleStatisticsInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProBattleStatisticsInfo proBattleStatisticsInfo = new ProBattleStatisticsInfo
		{
			BattleTurnCount = p1.BattleTurnCount,
			MajorBattleFieldRemainingSupply = p1.MajorBattleFieldRemainingSupply
		};
		foreach (KeyValuePair<string, PlayerBattleStatistics> playerStatisticsInfo in p1.PlayerStatisticsInfos)
		{
			proBattleStatisticsInfo.PlayerStatisticsInfos.Add(playerStatisticsInfo.Key, _0024mxb(playerStatisticsInfo.Value));
		}
		foreach (KeyValuePair<int, NpcBattleStatistics> npcStatisticsInfo in p1.NpcStatisticsInfos)
		{
			proBattleStatisticsInfo.NpcStatisticsInfos.Add(npcStatisticsInfo.Key, _0024nxb(npcStatisticsInfo.Value));
		}
		foreach (KeyValuePair<string, PlayerSouShenCardStatistics> souShenCardStat in p1.SouShenCardStats)
		{
			proBattleStatisticsInfo.SouShenCardStats.Add(souShenCardStat.Key, _0024txb(souShenCardStat.Value));
		}
		foreach (KeyValuePair<int, BattleActorSnapshotStatistics> actorSnapshotInfo in p1.ActorSnapshotInfos)
		{
			proBattleStatisticsInfo.ActorSnapshotInfos.Add(actorSnapshotInfo.Key, _0024zxb(actorSnapshotInfo.Value));
		}
		proBattleStatisticsInfo.CTriditionalStyleStatisticsInfo = _0024qxb(p1.CTriditionalStyleStatisticsInfo);
		return proBattleStatisticsInfo;
	}

	public static ProCTriditionalStyleStatisticsInfo _0024qxb(CTriditionalStyleStatisticsInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProCTriditionalStyleStatisticsInfo
		{
			TotalWave = p1.TotalWave,
			ExploreLevel = p1.ExploreLevel,
			WeaponBufNum = p1.WeaponBufNum,
			SecretItemBufNum = p1.SecretItemBufNum,
			HighLevelBufNum = p1.HighLevelBufNum,
			TotalScore = p1.TotalScore
		};
	}

	public static CTriditionalStyleStatisticsInfo _0024Qxb(ProCTriditionalStyleStatisticsInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new CTriditionalStyleStatisticsInfo
		{
			TotalWave = p1.TotalWave,
			ExploreLevel = p1.ExploreLevel,
			WeaponBufNum = p1.WeaponBufNum,
			SecretItemBufNum = p1.SecretItemBufNum,
			HighLevelBufNum = p1.HighLevelBufNum,
			TotalScore = p1.TotalScore
		};
	}

	public static ProBattleStatWithCondInfo _0024rxb(IEnumerable<IBattleStatWithCondInfo> p1)
	{
		if (!p1.Any())
		{
			return null;
		}
		ProBattleStatWithCondInfo proBattleStatWithCondInfo = new ProBattleStatWithCondInfo();
		foreach (IBattleStatWithCondInfo item in p1)
		{
			if (item is BattleStatWithCondForActorInfo)
			{
				proBattleStatWithCondInfo.ActorInfos.Add(_0024sxb(item as BattleStatWithCondForActorInfo));
			}
		}
		return proBattleStatWithCondInfo;
	}

	public static IEnumerable<IBattleStatWithCondInfo> _0024Rxb(ProBattleStatWithCondInfo p1)
	{
		List<IBattleStatWithCondInfo> list = new List<IBattleStatWithCondInfo>();
		if (p1 == null)
		{
			return list;
		}
		foreach (ProBattleStatWithCondForActorInfo actorInfo in p1.ActorInfos)
		{
			list.Add(_0024Sxb(actorInfo));
		}
		return list;
	}

	public static ProBattleStatWithCondForActorInfo _0024sxb(BattleStatWithCondForActorInfo p1)
	{
		return new ProBattleStatWithCondForActorInfo
		{
			CondId = p1.m_conditionId,
			CharacterId = p1.m_characterId,
			ActorId = p1.m_actorId,
			Turn = p1.m_turn,
			Location = p1.m_location._0024eFb(),
			FacilitieState = p1.m_facilitieState
		};
	}

	public static BattleStatWithCondForActorInfo _0024Sxb(ProBattleStatWithCondForActorInfo p1)
	{
		return new BattleStatWithCondForActorInfo(p1.CondId)
		{
			m_characterId = p1.CharacterId,
			m_actorId = p1.ActorId,
			m_turn = p1.Turn,
			m_location = new Grid2D(p1.Location),
			m_facilitieState = p1.FacilitieState
		};
	}

	public static ProPlayerSouShenCardStatistics _0024txb(PlayerSouShenCardStatistics p1)
	{
		ProPlayerSouShenCardStatistics proPlayerSouShenCardStatistics = new ProPlayerSouShenCardStatistics();
		proPlayerSouShenCardStatistics.RemainLibCardCount = p1.RemainLibCardCount;
		proPlayerSouShenCardStatistics.MonsterRefinerId = p1.MonsterRefinerId;
		proPlayerSouShenCardStatistics.MonsterRefinerCharId = p1.MonsterRefinerCharId;
		proPlayerSouShenCardStatistics.MonsterRefinerHpPercent = p1.MonsterRefinerHpPercent;
		proPlayerSouShenCardStatistics.MonsterRefinerSpellUseCount = p1.MonsterRefinerSpellUseCount;
		proPlayerSouShenCardStatistics.MillingCardCount = p1.MillingCardCount;
		foreach (SouShenCardStat cardStat in p1.CardStats)
		{
			proPlayerSouShenCardStatistics.CardStats.Add(_0024uxb(cardStat));
		}
		foreach (KeyValuePair<int, int> item in p1.SkillId2Damage)
		{
			proPlayerSouShenCardStatistics.SkillId2Damage.set_Item(item.Key, item.Value);
		}
		proPlayerSouShenCardStatistics.MaxSummonedExistCount = p1.MaxSummonActorExistCount;
		proPlayerSouShenCardStatistics.PlaceFacilityCount = p1.PlaceFacilityCount;
		proPlayerSouShenCardStatistics.GuardAttackTriggerTimesOneTurn = p1.GuardAttackTriggerTimesOneTurn;
		proPlayerSouShenCardStatistics.CoDefendTriggerTimes = p1.CoDefendTriggerTimes;
		proPlayerSouShenCardStatistics.TotalAbsoluteDamage = p1.TotalAbsoluteDamage;
		proPlayerSouShenCardStatistics.TotalHeal = p1.TotalHeal;
		foreach (KeyValuePair<int, int> item2 in p1.TeammateAccBuffTotalLayerMap)
		{
			proPlayerSouShenCardStatistics.TeamAccBuffLayer.Add(item2.Key, item2.Value);
		}
		if (p1.MonsterRefinerKillSourceInfo != null)
		{
			proPlayerSouShenCardStatistics.MonsterRefinerKillSourceInfo = new ProDamageSourceInfo
			{
				SrcType = (int)p1.MonsterRefinerKillSourceInfo.m_srcType,
				SrcParam1 = p1.MonsterRefinerKillSourceInfo.m_srcParam1
			};
		}
		return proPlayerSouShenCardStatistics;
	}

	public static PlayerSouShenCardStatistics _0024Txb(ProPlayerSouShenCardStatistics p1)
	{
		PlayerSouShenCardStatistics playerSouShenCardStatistics = new PlayerSouShenCardStatistics();
		playerSouShenCardStatistics.RemainLibCardCount = p1.RemainLibCardCount;
		playerSouShenCardStatistics.MonsterRefinerId = p1.MonsterRefinerId;
		playerSouShenCardStatistics.MonsterRefinerCharId = p1.MonsterRefinerCharId;
		playerSouShenCardStatistics.MonsterRefinerHpPercent = p1.MonsterRefinerHpPercent;
		playerSouShenCardStatistics.MonsterRefinerSpellUseCount = p1.MonsterRefinerSpellUseCount;
		playerSouShenCardStatistics.MillingCardCount = p1.MillingCardCount;
		foreach (ProSouShenCardStat cardStat in p1.CardStats)
		{
			playerSouShenCardStatistics.CardStats.Add(_0024Uxb(cardStat));
		}
		foreach (KeyValuePair<int, int> item in p1.SkillId2Damage)
		{
			playerSouShenCardStatistics.SkillId2Damage.set_Item(item.Key, item.Value);
		}
		playerSouShenCardStatistics.MaxSummonActorExistCount = p1.MaxSummonedExistCount;
		playerSouShenCardStatistics.PlaceFacilityCount = p1.PlaceFacilityCount;
		playerSouShenCardStatistics.GuardAttackTriggerTimesOneTurn = p1.GuardAttackTriggerTimesOneTurn;
		playerSouShenCardStatistics.CoDefendTriggerTimes = p1.CoDefendTriggerTimes;
		playerSouShenCardStatistics.TotalAbsoluteDamage = p1.TotalAbsoluteDamage;
		playerSouShenCardStatistics.TotalHeal = p1.TotalHeal;
		foreach (KeyValuePair<int, int> item2 in p1.TeamAccBuffLayer)
		{
			playerSouShenCardStatistics.TeammateAccBuffTotalLayerMap.set_Item(item2.Key, item2.Value);
		}
		if (p1.MonsterRefinerKillSourceInfo != null)
		{
			playerSouShenCardStatistics.MonsterRefinerKillSourceInfo = new DamageSourceInfo
			{
				m_srcType = (DamageSourceType)p1.MonsterRefinerKillSourceInfo.SrcType,
				m_srcParam1 = p1.MonsterRefinerKillSourceInfo.SrcParam1
			};
		}
		return playerSouShenCardStatistics;
	}

	public static ProSouShenCardStat _0024uxb(SouShenCardStat p1)
	{
		return new ProSouShenCardStat
		{
			ControllerId = (int)p1.ControllerId,
			CardInstanceId = p1.CardInstanceId,
			PlayedTurn = p1.PlayedTurn,
			CardId = p1.CardId,
			CardType = (int)p1.CardType,
			CharId = p1.CharId,
			KilledTurn = p1.KilledTurn,
			ManaCost = p1.ManaCost
		};
	}

	public static SouShenCardStat _0024Uxb(ProSouShenCardStat p1)
	{
		return new SouShenCardStat
		{
			ControllerId = (ControllerId)p1.ControllerId,
			CardInstanceId = p1.CardInstanceId,
			PlayedTurn = p1.PlayedTurn,
			CardId = p1.CardId,
			CardType = (SouShenCardType)p1.CardType,
			CharId = p1.CharId,
			KilledTurn = p1.KilledTurn,
			ManaCost = p1.ManaCost
		};
	}

	public static ProCharInstanceStarCrystalInfo _0024vxb(CharInstanceStarCrystalInfo p1)
	{
		ProCharInstanceStarCrystalInfo proCharInstanceStarCrystalInfo = new ProCharInstanceStarCrystalInfo();
		foreach (KeyValuePair<int, int> item in p1.StarCrystalSlot)
		{
			proCharInstanceStarCrystalInfo.StarCrystalSlot.Add(_0024xzb(item));
		}
		return proCharInstanceStarCrystalInfo;
	}

	public static CharInstanceStarCrystalInfo _0024Vxb(ProCharInstanceStarCrystalInfo p1)
	{
		CharInstanceStarCrystalInfo charInstanceStarCrystalInfo = new CharInstanceStarCrystalInfo();
		foreach (ProDictionary item in p1.StarCrystalSlot)
		{
			charInstanceStarCrystalInfo.StarCrystalSlot.Add(item.Key, item.Value);
		}
		return charInstanceStarCrystalInfo;
	}

	public static List<ProDivineWeaponEnhanceUnitInfo> _0024wxb(CharInstanceDivineWeaponInfo p1)
	{
		List<ProDivineWeaponEnhanceUnitInfo> list = new List<ProDivineWeaponEnhanceUnitInfo>();
		foreach (CharacterDivineWeaponEnhanceUnitInfo unitInfo in p1.UnitInfos)
		{
			ProDivineWeaponEnhanceUnitInfo proDivineWeaponEnhanceUnitInfo = new ProDivineWeaponEnhanceUnitInfo();
			proDivineWeaponEnhanceUnitInfo.UnitId = unitInfo.UnitId;
			proDivineWeaponEnhanceUnitInfo.Level = unitInfo.Level;
			list.Add(proDivineWeaponEnhanceUnitInfo);
		}
		return list;
	}

	public static CharInstanceDivineWeaponInfo _0024Wxb(List<ProDivineWeaponEnhanceUnitInfo> p1)
	{
		CharInstanceDivineWeaponInfo charInstanceDivineWeaponInfo = new CharInstanceDivineWeaponInfo();
		foreach (ProDivineWeaponEnhanceUnitInfo item in p1)
		{
			charInstanceDivineWeaponInfo.UnitInfos.Add(new CharacterDivineWeaponEnhanceUnitInfo(item.UnitId, item.Level));
		}
		return charInstanceDivineWeaponInfo;
	}

	public static ProActorHpRemainWhenBattleEnd _0024xxb(ActorHpRemainWhenBattleEnd p1)
	{
		return new ProActorHpRemainWhenBattleEnd
		{
			ActorId = p1.ActorId,
			CharId = p1.CharId,
			HpRemainPercent = p1.HpRemainPercent,
			HpRemainValue = p1.HpRemainValue,
			SourceType = p1.SourceType,
			BattleTeamType = p1.BattleTeamType
		};
	}

	public static ActorHpRemainWhenBattleEnd _0024Xxb(ProActorHpRemainWhenBattleEnd p1)
	{
		return new ActorHpRemainWhenBattleEnd
		{
			ActorId = p1.ActorId,
			CharId = p1.CharId,
			HpRemainPercent = p1.HpRemainPercent,
			HpRemainValue = p1.HpRemainValue,
			SourceType = p1.SourceType,
			BattleTeamType = p1.BattleTeamType
		};
	}

	public static ProCharacterInnerForceInstanceInfo _0024yxb(CharInstanceInnerForceInfo p1)
	{
		ProCharacterInnerForceInstanceInfo proCharacterInnerForceInstanceInfo = new ProCharacterInnerForceInstanceInfo();
		foreach (KeyValuePair<PropertiesId, int> totalProperty in p1.TotalProperties)
		{
			proCharacterInnerForceInstanceInfo.TotalProperties.Add(new ProDictionary
			{
				Key = (int)totalProperty.Key,
				Value = totalProperty.Value
			});
		}
		proCharacterInnerForceInstanceInfo.ActiveArcaneSkillIds.AddRange(p1.ActiveArcaneSkillIds);
		proCharacterInnerForceInstanceInfo.PassiveArcaneSkillIds.AddRange(p1.PassiveArcaneSkillIds);
		proCharacterInnerForceInstanceInfo.Point = p1.Point;
		return proCharacterInnerForceInstanceInfo;
	}

	public static CharInstanceInnerForceInfo _0024Yxb(ProCharacterInnerForceInstanceInfo p1)
	{
		CharInstanceInnerForceInfo charInstanceInnerForceInfo = new CharInstanceInnerForceInfo();
		foreach (ProDictionary totalProperty in p1.TotalProperties)
		{
			charInstanceInnerForceInfo.TotalProperties.Add((PropertiesId)totalProperty.Key, totalProperty.Value);
		}
		charInstanceInnerForceInfo.ActiveArcaneSkillIds.AddRange(p1.ActiveArcaneSkillIds);
		charInstanceInnerForceInfo.PassiveArcaneSkillIds.AddRange(p1.PassiveArcaneSkillIds);
		charInstanceInnerForceInfo.Point = p1.Point;
		return charInstanceInnerForceInfo;
	}

	public static ProBattleActorSnapshotStatistics _0024zxb(BattleActorSnapshotStatistics p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProBattleActorSnapshotStatistics
		{
			CharId = p1.CharId,
			ActorId = p1.ActorId,
			Hp = p1.Hp,
			Shield = p1.Shield,
			Location = p1.Location._0024eFb()
		};
	}

	public static BattleActorSnapshotStatistics _0024Zxb(ProBattleActorSnapshotStatistics p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new BattleActorSnapshotStatistics
		{
			CharId = p1.CharId,
			ActorId = p1.ActorId,
			Hp = p1.Hp,
			Shield = p1.Shield,
			Location = new Grid2D(p1.Location)
		};
	}

	public static ProCharInstanceGodDemonRefInfo _0024aXb(CharInstanceGodDemonRefInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProCharInstanceGodDemonRefInfo proCharInstanceGodDemonRefInfo = new ProCharInstanceGodDemonRefInfo();
		if (p1.GodDemonAttackLinks != null)
		{
			foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonAttackLink in p1.GodDemonAttackLinks)
			{
				ProCharInstanceGodDemonSlotInfo proCharInstanceGodDemonSlotInfo = _0024bXb(godDemonAttackLink.Value);
				if (proCharInstanceGodDemonSlotInfo != null)
				{
					proCharInstanceGodDemonRefInfo.GodDemonAttackLinks.Add(proCharInstanceGodDemonSlotInfo);
				}
			}
		}
		if (p1.GodDemonDefendLinks != null)
		{
			foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonDefendLink in p1.GodDemonDefendLinks)
			{
				ProCharInstanceGodDemonSlotInfo proCharInstanceGodDemonSlotInfo2 = _0024bXb(godDemonDefendLink.Value);
				if (proCharInstanceGodDemonSlotInfo2 != null)
				{
					proCharInstanceGodDemonRefInfo.GodDemonDefendLinks.Add(proCharInstanceGodDemonSlotInfo2);
				}
			}
		}
		return proCharInstanceGodDemonRefInfo;
	}

	public static CharInstanceGodDemonRefInfo _0024AXb(ProCharInstanceGodDemonRefInfo p1)
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = new CharInstanceGodDemonRefInfo();
		if (p1 == null)
		{
			return charInstanceGodDemonRefInfo;
		}
		if (p1.GodDemonAttackLinks != null && p1.GodDemonAttackLinks.Count > 0)
		{
			charInstanceGodDemonRefInfo.GodDemonAttackLinks = new Dictionary<int, CharInstanceGodDemonSlotInfo>();
			foreach (ProCharInstanceGodDemonSlotInfo godDemonAttackLink in p1.GodDemonAttackLinks)
			{
				CharInstanceGodDemonSlotInfo charInstanceGodDemonSlotInfo = _0024BXb(godDemonAttackLink);
				if (charInstanceGodDemonSlotInfo != null)
				{
					charInstanceGodDemonRefInfo.GodDemonAttackLinks.set_Item(charInstanceGodDemonSlotInfo.SlotId, charInstanceGodDemonSlotInfo);
				}
			}
		}
		if (p1.GodDemonDefendLinks != null && p1.GodDemonDefendLinks.Count > 0)
		{
			charInstanceGodDemonRefInfo.GodDemonDefendLinks = new Dictionary<int, CharInstanceGodDemonSlotInfo>();
			foreach (ProCharInstanceGodDemonSlotInfo godDemonDefendLink in p1.GodDemonDefendLinks)
			{
				CharInstanceGodDemonSlotInfo charInstanceGodDemonSlotInfo2 = _0024BXb(godDemonDefendLink);
				if (charInstanceGodDemonSlotInfo2 != null)
				{
					charInstanceGodDemonRefInfo.GodDemonDefendLinks.set_Item(charInstanceGodDemonSlotInfo2.SlotId, charInstanceGodDemonSlotInfo2);
				}
			}
		}
		return charInstanceGodDemonRefInfo;
	}

	public static ProCharInstanceGodDemonSlotInfo _0024bXb(CharInstanceGodDemonSlotInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProCharInstanceGodDemonSlotInfo
		{
			SlotId = p1.SlotId,
			JoinCharId = p1.JoinCharId,
			SlotRatioId = p1.SlotRatioId,
			DisplayOrder = p1.DisplayOrder
		};
	}

	public static CharInstanceGodDemonSlotInfo _0024BXb(ProCharInstanceGodDemonSlotInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new CharInstanceGodDemonSlotInfo
		{
			SlotId = p1.SlotId,
			JoinCharId = p1.JoinCharId,
			SlotRatioId = p1.SlotRatioId,
			DisplayOrder = p1.DisplayOrder
		};
	}

	public static ProBattleReportWallDailyInfo _0024cXb(BattleReportWallDailyOneDayInfo p1, string p2, int p3)
	{
		ProBattleReportWallDailyInfo proBattleReportWallDailyInfo = new ProBattleReportWallDailyInfo();
		proBattleReportWallDailyInfo.DailyDate = p1.DayTime.Ticks;
		int count = p1.DataInfos.Count;
		if (count <= p3)
		{
			foreach (BattleReportWallDataInfo dataInfo in p1.DataInfos)
			{
				proBattleReportWallDailyInfo.Infos.Add(_0024dXb(dataInfo, p2));
			}
		}
		else
		{
			for (int i = count - p3; i < count; i++)
			{
				proBattleReportWallDailyInfo.Infos.Add(_0024dXb(p1.DataInfos.get_Item(i), p2));
			}
		}
		return proBattleReportWallDailyInfo;
	}

	public static ProBattleReportWallWeeklyInfo _0024CXb(BattleReportWallWeeklyInfo p1, string p2)
	{
		ProBattleReportWallWeeklyInfo proBattleReportWallWeeklyInfo = new ProBattleReportWallWeeklyInfo();
		proBattleReportWallWeeklyInfo.LastRefreshSuccTime = p1.LastRefreshSuccTime.Ticks;
		foreach (BattleReportWallDataInfo dataInfo in p1.DataInfos)
		{
			proBattleReportWallWeeklyInfo.Infos.Add(_0024dXb(dataInfo, p2));
		}
		return proBattleReportWallWeeklyInfo;
	}

	public static ProBattleReportWallShowInfo _0024dXb(BattleReportWallDataInfo p1, string p2)
	{
		ProBattleReportWallShowInfo proBattleReportWallShowInfo = new ProBattleReportWallShowInfo();
		proBattleReportWallShowInfo.InstanceId = p1.CacheInfo.InstanceId;
		proBattleReportWallShowInfo.WinCharIds.AddRange(p1.CacheInfo.WinCharIds);
		proBattleReportWallShowInfo.LoseCharIds.AddRange(p1.CacheInfo.LoseCharIds);
		proBattleReportWallShowInfo.Tags.AddRange(p1.CacheInfo.Tags);
		proBattleReportWallShowInfo.CreatedTime = p1.CacheInfo.CreatedTime;
		proBattleReportWallShowInfo.WatchCount = p1.StorageInfo.WatchCount;
		proBattleReportWallShowInfo.IsLike = p1.StorageInfo.UserIdToLikeNum.ContainsKey(p2);
		proBattleReportWallShowInfo.LikeCount = p1.StorageInfo.LikeCount;
		return proBattleReportWallShowInfo;
	}

	public static BattleReportWallDailyOneDayShowInfo _0024DXb(ProBattleReportWallDailyInfo p1)
	{
		BattleReportWallDailyOneDayShowInfo battleReportWallDailyOneDayShowInfo = new BattleReportWallDailyOneDayShowInfo();
		battleReportWallDailyOneDayShowInfo.DayTime = new DateTime(p1.DailyDate);
		foreach (ProBattleReportWallShowInfo info in p1.Infos)
		{
			battleReportWallDailyOneDayShowInfo.Infos.Add(_0024EXb(info));
		}
		return battleReportWallDailyOneDayShowInfo;
	}

	public static BattleReportWallWeeklyShowInfo _0024eXb(ProBattleReportWallWeeklyInfo p1)
	{
		BattleReportWallWeeklyShowInfo battleReportWallWeeklyShowInfo = new BattleReportWallWeeklyShowInfo();
		battleReportWallWeeklyShowInfo.LastRefreshSuccTime = new DateTime(p1.LastRefreshSuccTime);
		foreach (ProBattleReportWallShowInfo info in p1.Infos)
		{
			battleReportWallWeeklyShowInfo.Infos.Add(_0024EXb(info));
		}
		return battleReportWallWeeklyShowInfo;
	}

	public static BattleReportWallShowInfo _0024EXb(ProBattleReportWallShowInfo p1)
	{
		BattleReportWallShowInfo battleReportWallShowInfo = new BattleReportWallShowInfo();
		battleReportWallShowInfo.InstanceId = p1.InstanceId;
		battleReportWallShowInfo.WinCharIds.AddRange(p1.WinCharIds);
		battleReportWallShowInfo.LoseCharIds.AddRange(p1.LoseCharIds);
		battleReportWallShowInfo.Tags.AddRange(p1.Tags);
		battleReportWallShowInfo.CreatedTime = p1.CreatedTime;
		battleReportWallShowInfo.WatchCount = p1.WatchCount;
		battleReportWallShowInfo.IsLike = p1.IsLike;
		battleReportWallShowInfo.LikeCount = p1.LikeCount;
		return battleReportWallShowInfo;
	}

	public static ProBossChallengeExResultScoreInfo _0024fXb(BossChallengeExResultScoreInfo p1)
	{
		return new ProBossChallengeExResultScoreInfo
		{
			Difficulty = p1.Difficulty,
			RoundCount = p1.RoundCount
		};
	}

	public static BossChallengeExResultScoreInfo _0024FXb(ProBossChallengeExResultScoreInfo p1)
	{
		return new BossChallengeExResultScoreInfo
		{
			Difficulty = p1.Difficulty,
			RoundCount = p1.RoundCount
		};
	}

	public static ProBossChallengeExResultLevelInfo _0024gXb(BossChallengeExResultLevelInfo p1)
	{
		ProBossChallengeExResultLevelInfo proBossChallengeExResultLevelInfo = new ProBossChallengeExResultLevelInfo
		{
			Id = p1.Id,
			RoundCount = p1.RoundCount
		};
		foreach (CharSimpleInfo usedCharSimpleInfo in p1.UsedCharSimpleInfos)
		{
			proBossChallengeExResultLevelInfo.UsedCharSimpleInfos.Add(_0024Vyb(usedCharSimpleInfo));
		}
		return proBossChallengeExResultLevelInfo;
	}

	public static BossChallengeExResultLevelInfo _0024GXb(ProBossChallengeExResultLevelInfo p1)
	{
		BossChallengeExResultLevelInfo bossChallengeExResultLevelInfo = new BossChallengeExResultLevelInfo
		{
			Id = p1.Id,
			RoundCount = p1.RoundCount
		};
		foreach (ProCharSimpleInfo usedCharSimpleInfo in p1.UsedCharSimpleInfos)
		{
			bossChallengeExResultLevelInfo.UsedCharSimpleInfos.Add(_0024vyb(usedCharSimpleInfo));
		}
		return bossChallengeExResultLevelInfo;
	}

	public static ProBossChallengeExResultInfo _0024hXb(BossChallengeExResultInfo p1)
	{
		ProBossChallengeExResultInfo proBossChallengeExResultInfo = new ProBossChallengeExResultInfo
		{
			ScoreInfo = _0024fXb(p1.ScoreInfo)
		};
		foreach (BossChallengeExResultLevelInfo levelInfo in p1.LevelInfos)
		{
			proBossChallengeExResultInfo.LevelInfos.Add(_0024gXb(levelInfo));
		}
		return proBossChallengeExResultInfo;
	}

	public static BossChallengeExResultInfo _0024HXb(ProBossChallengeExResultInfo p1)
	{
		BossChallengeExResultInfo bossChallengeExResultInfo = new BossChallengeExResultInfo
		{
			ScoreInfo = _0024FXb(p1.ScoreInfo)
		};
		foreach (ProBossChallengeExResultLevelInfo levelInfo in p1.LevelInfos)
		{
			bossChallengeExResultInfo.LevelInfos.Add(_0024GXb(levelInfo));
		}
		return bossChallengeExResultInfo;
	}

	public static ProBossChallengeExLevelInfo _0024iXb(BossChallengeExLevelInfo p1)
	{
		ProBossChallengeExLevelInfo proBossChallengeExLevelInfo = new ProBossChallengeExLevelInfo
		{
			Id = p1.Id,
			RoundNum = p1.RoundNum,
			State = (int)p1.State
		};
		foreach (CharSimpleInfo usedCharSimpleInfo in p1.UsedCharSimpleInfos)
		{
			proBossChallengeExLevelInfo.UsedCharSimpleInfos.Add(_0024Vyb(usedCharSimpleInfo));
		}
		return proBossChallengeExLevelInfo;
	}

	public static BossChallengeExLevelInfo _0024IXb(ProBossChallengeExLevelInfo p1)
	{
		BossChallengeExLevelInfo bossChallengeExLevelInfo = new BossChallengeExLevelInfo
		{
			Id = p1.Id,
			RoundNum = p1.RoundNum,
			State = (BossChallengeExLevelSate)p1.State
		};
		foreach (ProCharSimpleInfo usedCharSimpleInfo in p1.UsedCharSimpleInfos)
		{
			bossChallengeExLevelInfo.UsedCharSimpleInfos.Add(_0024vyb(usedCharSimpleInfo));
		}
		return bossChallengeExLevelInfo;
	}

	public static ProBossChallengeExEntryInfo _0024jXb(BossChallengeExEntryInfo p1)
	{
		ProBossChallengeExEntryInfo proBossChallengeExEntryInfo = new ProBossChallengeExEntryInfo
		{
			Id = p1.Id,
			SweepTimes = p1.SweepTimes,
			NormalBestResult = _0024hXb(p1.NormalBestResult),
			ChallengeBestResult = _0024hXb(p1.ChallengeBestResult)
		};
		foreach (KeyValuePair<int, BossChallengeExLevelInfo> levelInfo in p1.LevelInfos)
		{
			proBossChallengeExEntryInfo.LevelInfos.Add(_0024iXb(levelInfo.Value));
		}
		return proBossChallengeExEntryInfo;
	}

	public static BossChallengeExEntryInfo _0024JXb(ProBossChallengeExEntryInfo p1)
	{
		BossChallengeExEntryInfo bossChallengeExEntryInfo = new BossChallengeExEntryInfo
		{
			Id = p1.Id,
			SweepTimes = p1.SweepTimes,
			NormalBestResult = _0024HXb(p1.NormalBestResult),
			ChallengeBestResult = _0024HXb(p1.ChallengeBestResult)
		};
		foreach (ProBossChallengeExLevelInfo levelInfo in p1.LevelInfos)
		{
			bossChallengeExEntryInfo.LevelInfos.Add(levelInfo.Id, _0024IXb(levelInfo));
		}
		return bossChallengeExEntryInfo;
	}

	public static ProBossChallengeExtSignFormationsInfo _0024kXb(ActorSign p1, BossChallengeExSignFormationInfo p2)
	{
		if (p2 == null)
		{
			return null;
		}
		ProBossChallengeExtSignFormationsInfo proBossChallengeExtSignFormationsInfo = new ProBossChallengeExtSignFormationsInfo();
		proBossChallengeExtSignFormationsInfo.Sign = (int)p1;
		foreach (KeyValuePair<int, List<int>> indexFormationInfo in p2.IndexFormationInfos)
		{
			ProBossChallengeExtFormationInfo proBossChallengeExtFormationInfo = new ProBossChallengeExtFormationInfo();
			proBossChallengeExtFormationInfo.Index = indexFormationInfo.Key;
			if (indexFormationInfo.Value != null)
			{
				proBossChallengeExtFormationInfo.CharIds.AddRange(indexFormationInfo.Value);
			}
			proBossChallengeExtSignFormationsInfo.FormationInfos.Add(proBossChallengeExtFormationInfo);
		}
		return proBossChallengeExtSignFormationsInfo;
	}

	public static BossChallengeExSignFormationInfo _0024KXb(ProBossChallengeExtSignFormationsInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BossChallengeExSignFormationInfo bossChallengeExSignFormationInfo = new BossChallengeExSignFormationInfo();
		foreach (ProBossChallengeExtFormationInfo formationInfo in p1.FormationInfos)
		{
			List<int> list = new List<int>();
			list.AddRange(formationInfo.CharIds);
			bossChallengeExSignFormationInfo.IndexFormationInfos.set_Item(formationInfo.Index, list);
		}
		return bossChallengeExSignFormationInfo;
	}

	public static BossChallengeEntryInfo _0024lXb(ProBossChallengeEntryInfo p1)
	{
		List<BossChallengeNodeInfo> list = new List<BossChallengeNodeInfo>();
		foreach (ProBossChallengeNodeInfo nodeInfo in p1.NodeInfos)
		{
			list.Add(_0024mXb(nodeInfo));
		}
		return new BossChallengeEntryInfo(p1.EntryId, p1.HistoryMaxScore, list);
	}

	public static ProBossChallengeEntryInfo _0024LXb(BossChallengeEntryInfo p1)
	{
		ProBossChallengeEntryInfo proBossChallengeEntryInfo = new ProBossChallengeEntryInfo
		{
			EntryId = p1.EntryId,
			HistoryMaxScore = p1.HistoryMaxScore
		};
		foreach (KeyValuePair<int, BossChallengeNodeInfo> nodeInfo in p1.NodeInfos)
		{
			proBossChallengeEntryInfo.NodeInfos.Add(_0024MXb(nodeInfo.Value));
		}
		return proBossChallengeEntryInfo;
	}

	public static BossChallengeNodeInfo _0024mXb(ProBossChallengeNodeInfo p1)
	{
		return new BossChallengeNodeInfo(p1.NodeId, p1.NodeScore, p1.UsedCharIds);
	}

	public static ProBossChallengeNodeInfo _0024MXb(BossChallengeNodeInfo p1)
	{
		ProBossChallengeNodeInfo proBossChallengeNodeInfo = new ProBossChallengeNodeInfo
		{
			NodeId = p1.NodeId,
			NodeScore = p1.NodeScore
		};
		foreach (int usedCharId in p1.UsedCharIds)
		{
			proBossChallengeNodeInfo.UsedCharIds.Add(usedCharId);
		}
		return proBossChallengeNodeInfo;
	}

	public static ProBotGameBattleDisplayCharInfo _0024nXb(BotGameBattleDisplayCharInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProBotGameBattleDisplayCharInfo
		{
			CharId = p1.CharId,
			Damage = p1.Damage,
			BeDamaged = p1.BeDamaged,
			Heal = p1.Heal
		};
	}

	public static BotGameBattleDisplayCharInfo _0024NXb(ProBotGameBattleDisplayCharInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new BotGameBattleDisplayCharInfo
		{
			CharId = p1.CharId,
			Damage = p1.Damage,
			BeDamaged = p1.BeDamaged,
			Heal = p1.Heal
		};
	}

	public static ProBotGameBattleDisplayInfo _0024oXb(BotGameBattleDisplayInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProBotGameBattleDisplayInfo proBotGameBattleDisplayInfo = new ProBotGameBattleDisplayInfo
		{
			TotalDamage = p1.TotalDamage,
			TotalBeDamaged = p1.TotalBeDamaged,
			TotalHeal = p1.TotalHeal
		};
		if (p1.CharInfos != null)
		{
			foreach (BotGameBattleDisplayCharInfo charInfo in p1.CharInfos)
			{
				ProBotGameBattleDisplayCharInfo proBotGameBattleDisplayCharInfo = _0024nXb(charInfo);
				if (proBotGameBattleDisplayCharInfo != null)
				{
					proBotGameBattleDisplayInfo.CharInfos.Add(proBotGameBattleDisplayCharInfo);
				}
			}
		}
		return proBotGameBattleDisplayInfo;
	}

	public static BotGameBattleDisplayInfo _0024OXb(ProBotGameBattleDisplayInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BotGameBattleDisplayInfo botGameBattleDisplayInfo = new BotGameBattleDisplayInfo
		{
			TotalDamage = p1.TotalDamage,
			TotalBeDamaged = p1.TotalBeDamaged,
			TotalHeal = p1.TotalHeal
		};
		foreach (ProBotGameBattleDisplayCharInfo charInfo in p1.CharInfos)
		{
			BotGameBattleDisplayCharInfo botGameBattleDisplayCharInfo = _0024NXb(charInfo);
			if (botGameBattleDisplayCharInfo != null)
			{
				botGameBattleDisplayInfo.CharInfos.Add(botGameBattleDisplayCharInfo);
			}
		}
		return botGameBattleDisplayInfo;
	}

	public static ProBotGameJoinModeInfo _0024pXb(BotGameJoinModeInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProBotGameJoinModeInfo proBotGameJoinModeInfo = new ProBotGameJoinModeInfo();
		if (p1.P0Rank != null)
		{
			foreach (KeyValuePair<int, int> item in p1.P0Rank)
			{
				proBotGameJoinModeInfo.P0Rank.Add(item.Key, item.Value);
			}
		}
		if (p1.P0Weight != null)
		{
			foreach (KeyValuePair<int, int> item2 in p1.P0Weight)
			{
				proBotGameJoinModeInfo.P0Weight.Add(item2.Key, item2.Value);
			}
		}
		proBotGameJoinModeInfo.Id = p1.Id;
		return proBotGameJoinModeInfo;
	}

	public static BotGameJoinModeInfo _0024PXb(ProBotGameJoinModeInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BotGameJoinModeInfo botGameJoinModeInfo = new BotGameJoinModeInfo();
		if (p1.P0Rank != null)
		{
			botGameJoinModeInfo.P0Rank = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> item in p1.P0Rank)
			{
				botGameJoinModeInfo.P0Rank.Add(item.Key, item.Value);
			}
		}
		if (p1.P0Weight != null)
		{
			botGameJoinModeInfo.P0Weight = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> item2 in p1.P0Weight)
			{
				botGameJoinModeInfo.P0Weight.Add(item2.Key, item2.Value);
			}
		}
		botGameJoinModeInfo.Id = p1.Id;
		return botGameJoinModeInfo;
	}

	public static ProBotGameBottedInfo _0024qXb(BotGameBottedInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProBotGameBottedInfo proBotGameBottedInfo = new ProBotGameBottedInfo();
		if (p1.BotUserInfos != null)
		{
			foreach (KeyValuePair<string, int> botUserInfo in p1.BotUserInfos)
			{
				proBotGameBottedInfo.BotUserInfos.Add(botUserInfo.Key, botUserInfo.Value);
			}
		}
		if (p1.BeBottedUserInfos != null)
		{
			foreach (KeyValuePair<string, int> beBottedUserInfo in p1.BeBottedUserInfos)
			{
				proBotGameBottedInfo.BottedUserInfos.Add(beBottedUserInfo.Key, beBottedUserInfo.Value);
			}
		}
		proBotGameBottedInfo.BeBottedPointTotal = p1.BeBottedPointTotal;
		proBotGameBottedInfo.BeBottedScoreMaxUserId = p1.BeBottedScoreMaxUserId;
		proBotGameBottedInfo.BeBottedScoreMax = p1.BeBottedScoreMax;
		proBotGameBottedInfo.MyReportId = p1.MyReportId;
		return proBotGameBottedInfo;
	}

	public static BotGameBottedInfo _0024QXb(ProBotGameBottedInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BotGameBottedInfo botGameBottedInfo = new BotGameBottedInfo();
		if (p1.BotUserInfos != null)
		{
			botGameBottedInfo.BotUserInfos = new Dictionary<string, int>();
			foreach (KeyValuePair<string, int> botUserInfo in p1.BotUserInfos)
			{
				botGameBottedInfo.BotUserInfos.Add(botUserInfo.Key, botUserInfo.Value);
			}
		}
		if (p1.BottedUserInfos != null)
		{
			botGameBottedInfo.BeBottedUserInfos = new Dictionary<string, int>();
			foreach (KeyValuePair<string, int> bottedUserInfo in p1.BottedUserInfos)
			{
				botGameBottedInfo.BeBottedUserInfos.Add(bottedUserInfo.Key, bottedUserInfo.Value);
			}
		}
		botGameBottedInfo.BeBottedPointTotal = p1.BeBottedPointTotal;
		botGameBottedInfo.BeBottedScoreMaxUserId = p1.BeBottedScoreMaxUserId;
		botGameBottedInfo.BeBottedScoreMax = p1.BeBottedScoreMax;
		botGameBottedInfo.MyReportId = p1.MyReportId;
		return botGameBottedInfo;
	}

	public static ProBotGameDisplayInfo _0024rXb(BotGameDisplayInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProBotGameDisplayInfo proBotGameDisplayInfo = new ProBotGameDisplayInfo();
		if (p1.HiddenCharIds != null)
		{
			proBotGameDisplayInfo.HiddenCharIds.AddRange(p1.HiddenCharIds);
		}
		if (p1.MissionTitles != null)
		{
			foreach (int missionTitle in p1.MissionTitles)
			{
				proBotGameDisplayInfo.MissionTitles.Add(missionTitle);
			}
		}
		if (p1.JoinModeInfos != null)
		{
			foreach (KeyValuePair<int, BotGameJoinModeInfo> joinModeInfo in p1.JoinModeInfos)
			{
				proBotGameDisplayInfo.JoinModeInfos.Add(joinModeInfo.Key, _0024pXb(joinModeInfo.Value));
			}
		}
		if (p1.FormationPosInfos != null)
		{
			foreach (CharSimplestInfo formationPosInfo in p1.FormationPosInfos)
			{
				proBotGameDisplayInfo.FormationPosInfos.Add(_0024Wyb(formationPosInfo));
			}
		}
		proBotGameDisplayInfo.UserId = p1.UserId;
		proBotGameDisplayInfo.JoinModeWeight = p1.JoinModeWeight;
		return proBotGameDisplayInfo;
	}

	public static BotGameDisplayInfo _0024RXb(ProBotGameDisplayInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BotGameDisplayInfo botGameDisplayInfo = new BotGameDisplayInfo();
		botGameDisplayInfo.HiddenCharIds.AddRange(p1.HiddenCharIds);
		if (p1.MissionTitles != null)
		{
			botGameDisplayInfo.MissionTitles = new List<int>();
			foreach (int missionTitle in p1.MissionTitles)
			{
				botGameDisplayInfo.MissionTitles.Add(missionTitle);
			}
		}
		if (p1.JoinModeInfos != null)
		{
			botGameDisplayInfo.JoinModeInfos = new Dictionary<int, BotGameJoinModeInfo>();
			foreach (KeyValuePair<int, ProBotGameJoinModeInfo> joinModeInfo in p1.JoinModeInfos)
			{
				botGameDisplayInfo.JoinModeInfos.Add(joinModeInfo.Key, _0024PXb(joinModeInfo.Value));
			}
		}
		if (p1.FormationPosInfos != null)
		{
			botGameDisplayInfo.FormationPosInfos = new List<CharSimplestInfo>();
			foreach (ProCharSimplestInfo formationPosInfo in p1.FormationPosInfos)
			{
				botGameDisplayInfo.FormationPosInfos.Add(_0024wyb(formationPosInfo));
			}
		}
		botGameDisplayInfo.UserId = p1.UserId;
		botGameDisplayInfo.JoinModeWeight = p1.JoinModeWeight;
		return botGameDisplayInfo;
	}

	public static ProBotGameMissionRedisInfo _0024sXb(BotGameMissionRedisInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProBotGameMissionRedisInfo proBotGameMissionRedisInfo = new ProBotGameMissionRedisInfo();
		if (p1.UserIds != null)
		{
			foreach (string userId in p1.UserIds)
			{
				proBotGameMissionRedisInfo.UserIds.Add(userId);
			}
		}
		proBotGameMissionRedisInfo.Id = p1.Id;
		proBotGameMissionRedisInfo.IsComplete = p1.IsComplete;
		proBotGameMissionRedisInfo.TotalUsers = p1.TotalUsers;
		return proBotGameMissionRedisInfo;
	}

	public static BotGameMissionRedisInfo _0024SXb(ProBotGameMissionRedisInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BotGameMissionRedisInfo botGameMissionRedisInfo = new BotGameMissionRedisInfo();
		if (p1.UserIds != null)
		{
			botGameMissionRedisInfo.UserIds = new List<string>();
			foreach (string userId in p1.UserIds)
			{
				botGameMissionRedisInfo.UserIds.Add(userId);
			}
		}
		botGameMissionRedisInfo.Id = p1.Id;
		botGameMissionRedisInfo.IsComplete = p1.IsComplete;
		botGameMissionRedisInfo.TotalUsers = p1.TotalUsers;
		return botGameMissionRedisInfo;
	}

	public static ProBotGameBattleMissionRedisInfo _0024tXb(BotGameBattleMissionRedisInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProBotGameBattleMissionRedisInfo proBotGameBattleMissionRedisInfo = new ProBotGameBattleMissionRedisInfo();
		if (p1.UserIds != null)
		{
			foreach (string userId in p1.UserIds)
			{
				proBotGameBattleMissionRedisInfo.UserIds.Add(userId);
			}
		}
		proBotGameBattleMissionRedisInfo.Id = p1.Id;
		proBotGameBattleMissionRedisInfo.IsComplete = p1.IsComplete;
		return proBotGameBattleMissionRedisInfo;
	}

	public static BotGameBattleMissionRedisInfo _0024TXb(ProBotGameBattleMissionRedisInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BotGameBattleMissionRedisInfo botGameBattleMissionRedisInfo = new BotGameBattleMissionRedisInfo();
		if (p1.UserIds != null)
		{
			botGameBattleMissionRedisInfo.UserIds = new List<string>();
			foreach (string userId in p1.UserIds)
			{
				botGameBattleMissionRedisInfo.UserIds.Add(userId);
			}
		}
		botGameBattleMissionRedisInfo.Id = p1.Id;
		botGameBattleMissionRedisInfo.IsComplete = p1.IsComplete;
		return botGameBattleMissionRedisInfo;
	}

	public static ProBotGameGSEntryInfo _0024uXb(BotGameGSEntryInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProBotGameGSEntryInfo proBotGameGSEntryInfo = new ProBotGameGSEntryInfo();
		if (p1.MissionRewardGet != null)
		{
			foreach (KeyValuePair<int, bool> item in p1.MissionRewardGet)
			{
				proBotGameGSEntryInfo.MissionRewardGet.Add(item.Key, item.Value);
			}
		}
		if (p1.BattleMissionRewardGet != null)
		{
			foreach (KeyValuePair<int, bool> item2 in p1.BattleMissionRewardGet)
			{
				proBotGameGSEntryInfo.BattleMissionRewardGet.Add(item2.Key, item2.Value);
			}
		}
		proBotGameGSEntryInfo.DisplayInfo = _0024rXb(p1.DisplayInfo);
		proBotGameGSEntryInfo.EntryId = p1.EntryId;
		proBotGameGSEntryInfo.IsJoin = p1.IsJoin;
		proBotGameGSEntryInfo.IsSyncInstance = p1.IsSyncInstance;
		proBotGameGSEntryInfo.BattleRewardScore = p1.BattleRewardScore;
		proBotGameGSEntryInfo.HisBattleScore = p1.HisBattleScore;
		proBotGameGSEntryInfo.HisReportId = p1.HisReportId;
		proBotGameGSEntryInfo.MatchStartTime = p1.MatchStartTime.Ticks;
		proBotGameGSEntryInfo.SeasonEndTime = p1.SeasonEndTime.Ticks;
		return proBotGameGSEntryInfo;
	}

	public static BotGameGSEntryInfo _0024UXb(ProBotGameGSEntryInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BotGameGSEntryInfo botGameGSEntryInfo = new BotGameGSEntryInfo(p1.EntryId);
		if (p1.MissionRewardGet != null)
		{
			botGameGSEntryInfo.MissionRewardGet = new Dictionary<int, bool>();
			foreach (KeyValuePair<int, bool> item in p1.MissionRewardGet)
			{
				botGameGSEntryInfo.MissionRewardGet.Add(item.Key, item.Value);
			}
		}
		if (p1.BattleMissionRewardGet != null)
		{
			botGameGSEntryInfo.BattleMissionRewardGet = new Dictionary<int, bool>();
			foreach (KeyValuePair<int, bool> item2 in p1.BattleMissionRewardGet)
			{
				botGameGSEntryInfo.BattleMissionRewardGet.Add(item2.Key, item2.Value);
			}
		}
		botGameGSEntryInfo.DisplayInfo = _0024RXb(p1.DisplayInfo);
		botGameGSEntryInfo.IsJoin = p1.IsJoin;
		botGameGSEntryInfo.IsSyncInstance = p1.IsSyncInstance;
		botGameGSEntryInfo.BattleRewardScore = p1.BattleRewardScore;
		botGameGSEntryInfo.HisBattleScore = p1.HisBattleScore;
		botGameGSEntryInfo.HisReportId = p1.HisReportId;
		botGameGSEntryInfo.MatchStartTime = new DateTime(p1.MatchStartTime);
		botGameGSEntryInfo.SeasonEndTime = new DateTime(p1.SeasonEndTime);
		return botGameGSEntryInfo;
	}

	public static ProBotGameSeasonRedisInfo _0024vXb(BotGameSeasonRedisInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProBotGameSeasonRedisInfo proBotGameSeasonRedisInfo = new ProBotGameSeasonRedisInfo();
		if (p1.GlobalMissionInfs != null)
		{
			foreach (KeyValuePair<int, BotGameMissionRedisInfo> globalMissionInf in p1.GlobalMissionInfs)
			{
				proBotGameSeasonRedisInfo.GlobalMissionInfs.Add(globalMissionInf.Key, _0024sXb(globalMissionInf.Value));
			}
		}
		if (p1.BattleMissionInfos != null)
		{
			foreach (KeyValuePair<int, BotGameBattleMissionRedisInfo> battleMissionInfo in p1.BattleMissionInfos)
			{
				proBotGameSeasonRedisInfo.BattleMissionInfos.Add(battleMissionInfo.Key, _0024tXb(battleMissionInfo.Value));
			}
		}
		proBotGameSeasonRedisInfo.EntryId = p1.EntryId;
		proBotGameSeasonRedisInfo.TotalBotPoints = p1.TotalBotPoints;
		return proBotGameSeasonRedisInfo;
	}

	public static BotGameSeasonRedisInfo _0024VXb(ProBotGameSeasonRedisInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BotGameSeasonRedisInfo botGameSeasonRedisInfo = new BotGameSeasonRedisInfo();
		if (p1.GlobalMissionInfs != null)
		{
			botGameSeasonRedisInfo.GlobalMissionInfs = new Dictionary<int, BotGameMissionRedisInfo>();
			foreach (KeyValuePair<int, ProBotGameMissionRedisInfo> globalMissionInf in p1.GlobalMissionInfs)
			{
				botGameSeasonRedisInfo.GlobalMissionInfs.Add(globalMissionInf.Key, _0024SXb(globalMissionInf.Value));
			}
		}
		if (p1.BattleMissionInfos != null)
		{
			botGameSeasonRedisInfo.BattleMissionInfos = new Dictionary<int, BotGameBattleMissionRedisInfo>();
			foreach (KeyValuePair<int, ProBotGameBattleMissionRedisInfo> battleMissionInfo in p1.BattleMissionInfos)
			{
				botGameSeasonRedisInfo.BattleMissionInfos.Add(battleMissionInfo.Key, _0024TXb(battleMissionInfo.Value));
			}
		}
		botGameSeasonRedisInfo.EntryId = p1.EntryId;
		botGameSeasonRedisInfo.TotalBotPoints = p1.TotalBotPoints;
		return botGameSeasonRedisInfo;
	}

	public static ProBotGamePlayerRedisInfo _0024wXb(BotGamePlayerRedisInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProBotGamePlayerRedisInfo
		{
			DisplayInfo = _0024rXb(p1.DisplayInfo),
			UserId = p1.UserId,
			BottedInfo = _0024qXb(p1.BottedInfo)
		};
	}

	public static BotGamePlayerRedisInfo _0024WXb(ProBotGamePlayerRedisInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new BotGamePlayerRedisInfo
		{
			DisplayInfo = _0024RXb(p1.DisplayInfo),
			UserId = p1.UserId,
			BottedInfo = _0024QXb(p1.BottedInfo)
		};
	}

	public static ProBotGameCSSPlayerInfo _0024xXb(BotGameCSSPlayerInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProBotGameCSSPlayerInfo
		{
			DisplayInfo = _0024rXb(p1.DisplayInfo),
			EntryId = p1.EntryId,
			IsJoin = p1.IsJoin,
			JoinTime = p1.JoinTime.Ticks,
			UserId = p1.UserId,
			BottedInfo = _0024qXb(p1.BottedInfo),
			BestBattleDisplayInfo = _0024oXb(p1.BestBattleDisplayInfo)
		};
	}

	public static BotGameCSSPlayerInfo _0024XXb(ProBotGameCSSPlayerInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new BotGameCSSPlayerInfo
		{
			DisplayInfo = _0024RXb(p1.DisplayInfo),
			EntryId = p1.EntryId,
			IsJoin = p1.IsJoin,
			JoinTime = new DateTime(p1.JoinTime),
			UserId = p1.UserId,
			BottedInfo = _0024QXb(p1.BottedInfo),
			BestBattleDisplayInfo = _0024OXb(p1.BestBattleDisplayInfo)
		};
	}

	public static ProBotGameCSSMissionInfo _0024yXb(BotGameCSSMissionInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProBotGameCSSMissionInfo proBotGameCSSMissionInfo = new ProBotGameCSSMissionInfo();
		if (p1.UserIds != null)
		{
			foreach (string userId in p1.UserIds)
			{
				proBotGameCSSMissionInfo.UserIds.Add(userId);
			}
		}
		if (p1.DisplayUserIds != null)
		{
			foreach (string displayUserId in p1.DisplayUserIds)
			{
				proBotGameCSSMissionInfo.DisplayUserIds.Add(displayUserId);
			}
		}
		proBotGameCSSMissionInfo.Id = p1.Id;
		proBotGameCSSMissionInfo.IsComplete = p1.IsComplete;
		return proBotGameCSSMissionInfo;
	}

	public static BotGameCSSMissionInfo _0024YXb(ProBotGameCSSMissionInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BotGameCSSMissionInfo botGameCSSMissionInfo = new BotGameCSSMissionInfo();
		if (p1.UserIds != null)
		{
			botGameCSSMissionInfo.UserIds = new HashSet<string>();
			foreach (string userId in p1.UserIds)
			{
				botGameCSSMissionInfo.UserIds.Add(userId);
			}
		}
		if (p1.DisplayUserIds != null)
		{
			botGameCSSMissionInfo.DisplayUserIds = new List<string>();
			foreach (string displayUserId in p1.DisplayUserIds)
			{
				botGameCSSMissionInfo.DisplayUserIds.Add(displayUserId);
			}
		}
		botGameCSSMissionInfo.Id = p1.Id;
		botGameCSSMissionInfo.IsComplete = p1.IsComplete;
		return botGameCSSMissionInfo;
	}

	public static ProBotGameCSSBattleMissionInfo _0024zXb(BotGameCSSBattleMissionInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProBotGameCSSBattleMissionInfo proBotGameCSSBattleMissionInfo = new ProBotGameCSSBattleMissionInfo();
		if (p1.UserIds != null)
		{
			foreach (string userId in p1.UserIds)
			{
				proBotGameCSSBattleMissionInfo.UserIds.Add(userId);
			}
		}
		if (p1.UserScores != null)
		{
			foreach (KeyValuePair<string, int> userScore in p1.UserScores)
			{
				proBotGameCSSBattleMissionInfo.UserScores.set_Item(userScore.Key, userScore.Value);
			}
		}
		proBotGameCSSBattleMissionInfo.Id = p1.Id;
		proBotGameCSSBattleMissionInfo.IsComplete = p1.IsComplete;
		return proBotGameCSSBattleMissionInfo;
	}

	public static BotGameCSSBattleMissionInfo _0024ZXb(ProBotGameCSSBattleMissionInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BotGameCSSBattleMissionInfo botGameCSSBattleMissionInfo = new BotGameCSSBattleMissionInfo();
		if (p1.UserIds != null)
		{
			botGameCSSBattleMissionInfo.UserIds = new List<string>();
			foreach (string userId in p1.UserIds)
			{
				botGameCSSBattleMissionInfo.UserIds.Add(userId);
			}
		}
		if (p1.UserScores != null)
		{
			foreach (KeyValuePair<string, int> userScore in p1.UserScores)
			{
				botGameCSSBattleMissionInfo.UserScores.set_Item(userScore.Key, userScore.Value);
			}
		}
		botGameCSSBattleMissionInfo.Id = p1.Id;
		botGameCSSBattleMissionInfo.IsComplete = p1.IsComplete;
		return botGameCSSBattleMissionInfo;
	}

	public static ProBotGameCSSSeasonInfo _0024ayb(BotGameCSSSeasonInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProBotGameCSSSeasonInfo proBotGameCSSSeasonInfo = new ProBotGameCSSSeasonInfo();
		if (p1.GlobalMissionInfos != null)
		{
			foreach (KeyValuePair<int, BotGameCSSMissionInfo> globalMissionInfo in p1.GlobalMissionInfos)
			{
				proBotGameCSSSeasonInfo.GlobalMissionInfos.Add(globalMissionInfo.Key, _0024yXb(globalMissionInfo.Value));
			}
		}
		if (p1.BattleMissionInfos != null)
		{
			foreach (KeyValuePair<int, BotGameCSSBattleMissionInfo> battleMissionInfo in p1.BattleMissionInfos)
			{
				proBotGameCSSSeasonInfo.BattleMissionInfos.Add(battleMissionInfo.Key, _0024zXb(battleMissionInfo.Value));
			}
		}
		proBotGameCSSSeasonInfo.EntryId = p1.EntryId;
		proBotGameCSSSeasonInfo.CurStage = (int)p1.CurStage;
		proBotGameCSSSeasonInfo.MatchStartTime = p1.MatchStartTime.Ticks;
		proBotGameCSSSeasonInfo.SeasonEndTime = p1.SeasonEndTime.Ticks;
		proBotGameCSSSeasonInfo.TotalBotPoints = p1.TotalBotPoints;
		proBotGameCSSSeasonInfo.SeasonReward = p1.SeasonReward;
		return proBotGameCSSSeasonInfo;
	}

	public static BotGameCSSSeasonInfo _0024Ayb(ProBotGameCSSSeasonInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BotGameCSSSeasonInfo botGameCSSSeasonInfo = new BotGameCSSSeasonInfo(p1.EntryId);
		if (p1.GlobalMissionInfos != null)
		{
			botGameCSSSeasonInfo.GlobalMissionInfos = new Dictionary<int, BotGameCSSMissionInfo>();
			foreach (KeyValuePair<int, ProBotGameCSSMissionInfo> globalMissionInfo in p1.GlobalMissionInfos)
			{
				botGameCSSSeasonInfo.GlobalMissionInfos.Add(globalMissionInfo.Key, _0024YXb(globalMissionInfo.Value));
			}
		}
		if (p1.BattleMissionInfos != null)
		{
			botGameCSSSeasonInfo.BattleMissionInfos = new Dictionary<int, BotGameCSSBattleMissionInfo>();
			foreach (KeyValuePair<int, ProBotGameCSSBattleMissionInfo> battleMissionInfo in p1.BattleMissionInfos)
			{
				botGameCSSSeasonInfo.BattleMissionInfos.Add(battleMissionInfo.Key, _0024ZXb(battleMissionInfo.Value));
			}
		}
		botGameCSSSeasonInfo.CurStage = (BotGameSeasonStage)p1.CurStage;
		botGameCSSSeasonInfo.MatchStartTime = new DateTime(p1.MatchStartTime);
		botGameCSSSeasonInfo.SeasonEndTime = new DateTime(p1.SeasonEndTime);
		botGameCSSSeasonInfo.TotalBotPoints = p1.TotalBotPoints;
		botGameCSSSeasonInfo.SeasonReward = p1.SeasonReward;
		return botGameCSSSeasonInfo;
	}

	public static ProBotGamePreviewBotItemInfo _0024byb(BotGamePreviewBotItemInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProBotGamePreviewBotItemInfo
		{
			DisplayInfo = _0024rXb(p1.DisplayInfo),
			Rank = p1.Rank,
			Score = p1.Score,
			BeBotPoints = p1.BeBotPoints,
			GetBotBonus = p1.GetBotBonus
		};
	}

	public static BotGamePreviewBotItemInfo _0024Byb(ProBotGamePreviewBotItemInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new BotGamePreviewBotItemInfo
		{
			DisplayInfo = _0024RXb(p1.DisplayInfo),
			Rank = p1.Rank,
			Score = p1.Score,
			BeBotPoints = p1.BeBotPoints,
			GetBotBonus = p1.GetBotBonus
		};
	}

	public static ProBotGameChampionRedisInfo _0024cyb(BotGameChampionRedisInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProBotGameChampionRedisInfo proBotGameChampionRedisInfo = new ProBotGameChampionRedisInfo();
		proBotGameChampionRedisInfo.EntryId = p1.EntryId;
		proBotGameChampionRedisInfo.Level = p1.Level;
		proBotGameChampionRedisInfo.HeadIcon = p1.HeadIcon;
		proBotGameChampionRedisInfo.Score = p1.Score;
		proBotGameChampionRedisInfo.UserId = p1.UserId;
		proBotGameChampionRedisInfo.Name = p1.Name;
		proBotGameChampionRedisInfo.EquipTitleId = p1.EquipTitleId;
		proBotGameChampionRedisInfo.BattleDisplayInfo = _0024oXb(p1.BattleDisplayInfo);
		if (p1.FormationPosInfos != null)
		{
			foreach (CharSimplestInfo formationPosInfo in p1.FormationPosInfos)
			{
				proBotGameChampionRedisInfo.FormationPosInfos.Add(_0024Wyb(formationPosInfo));
			}
		}
		if (p1.JoinModeInfos != null)
		{
			foreach (BotGameJoinModeInfo joinModeInfo in p1.JoinModeInfos)
			{
				proBotGameChampionRedisInfo.JoinModeInfos.Add(_0024pXb(joinModeInfo));
			}
		}
		return proBotGameChampionRedisInfo;
	}

	public static BotGameChampionRedisInfo _0024Cyb(ProBotGameChampionRedisInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BotGameChampionRedisInfo botGameChampionRedisInfo = new BotGameChampionRedisInfo();
		botGameChampionRedisInfo.EntryId = p1.EntryId;
		botGameChampionRedisInfo.Level = p1.Level;
		botGameChampionRedisInfo.HeadIcon = p1.HeadIcon;
		botGameChampionRedisInfo.Score = p1.Score;
		botGameChampionRedisInfo.UserId = p1.UserId;
		botGameChampionRedisInfo.Name = p1.Name;
		botGameChampionRedisInfo.EquipTitleId = p1.EquipTitleId;
		botGameChampionRedisInfo.BattleDisplayInfo = _0024OXb(p1.BattleDisplayInfo);
		if (p1.FormationPosInfos != null && p1.FormationPosInfos.Count > 0)
		{
			botGameChampionRedisInfo.FormationPosInfos = new List<CharSimplestInfo>();
			foreach (ProCharSimplestInfo formationPosInfo in p1.FormationPosInfos)
			{
				botGameChampionRedisInfo.FormationPosInfos.Add(_0024wyb(formationPosInfo));
			}
		}
		if (p1.JoinModeInfos != null && p1.JoinModeInfos.Count > 0)
		{
			botGameChampionRedisInfo.JoinModeInfos = new List<BotGameJoinModeInfo>();
			foreach (ProBotGameJoinModeInfo joinModeInfo in p1.JoinModeInfos)
			{
				botGameChampionRedisInfo.JoinModeInfos.Add(_0024PXb(joinModeInfo));
			}
		}
		return botGameChampionRedisInfo;
	}

	public static ProBotGameAssistUserInfo _0024dyb(BotGameAssistUserInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProBotGameAssistUserInfo
		{
			DisplayInfo = _0024rXb(p1.DisplayInfo),
			Rank = p1.Rank,
			UserInfoRT = _0024VaB(p1.UserInfoRT)
		};
	}

	public static BotGameAssistUserInfo _0024Dyb(ProBotGameAssistUserInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BotGameAssistUserInfo botGameAssistUserInfo = new BotGameAssistUserInfo();
		botGameAssistUserInfo.DisplayInfo = _0024RXb(p1.DisplayInfo);
		if (botGameAssistUserInfo.DisplayInfo == null)
		{
			return null;
		}
		botGameAssistUserInfo.Rank = p1.Rank;
		botGameAssistUserInfo.UserInfoRT = _0024waB(p1.UserInfoRT);
		return botGameAssistUserInfo;
	}

	public static ProBotGameAssistCharInfo _0024eyb(BotGameAssistCharInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProBotGameAssistCharInfo
		{
			UserId = p1.UserId,
			CharInfo = _0024Bxb(p1.CharInfo)
		};
	}

	public static BotGameAssistCharInfo _0024Eyb(ProBotGameAssistCharInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BotGameAssistCharInfo botGameAssistCharInfo = new BotGameAssistCharInfo();
		botGameAssistCharInfo.UserId = p1.UserId;
		botGameAssistCharInfo.CharInfo = _0024Cxb(p1.CharInfo);
		if (botGameAssistCharInfo.CharInfo == null)
		{
			return null;
		}
		return botGameAssistCharInfo;
	}

	public static ProBotGameAidBattleInfo _0024fyb(BotGameAidBattleInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProBotGameAidBattleInfo
		{
			UserId = p1.UserId,
			CharInfo = _0024Bxb(p1.CharInfo),
			IsConfirm = p1.IsConfirm
		};
	}

	public static BotGameAidBattleInfo _0024Fyb(ProBotGameAidBattleInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new BotGameAidBattleInfo
		{
			UserId = p1.UserId,
			CharInfo = _0024Cxb(p1.CharInfo),
			IsConfirm = p1.IsConfirm
		};
	}

	public static ProBotGameAidLogInfo _0024gyb(BotGameAidLogInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProBotGameAidLogInfo proBotGameAidLogInfo = new ProBotGameAidLogInfo();
		proBotGameAidLogInfo.Id = p1.Id;
		proBotGameAidLogInfo.ProviderUserId = p1.ProviderUserId;
		proBotGameAidLogInfo.AidUserId = p1.AidUserId;
		proBotGameAidLogInfo.AidUserLevel = p1.AidUserLevel;
		proBotGameAidLogInfo.AidUserName = p1.AidUserName;
		if (p1.AidCharId != null)
		{
			foreach (int item in p1.AidCharId)
			{
				proBotGameAidLogInfo.AidCharId.Add(item);
			}
		}
		proBotGameAidLogInfo.BattleSceneId = p1.BattleSceneId;
		proBotGameAidLogInfo.BattleType = p1.BattleType;
		proBotGameAidLogInfo.LogTime = p1.LogTime.Ticks;
		return proBotGameAidLogInfo;
	}

	public static BotGameAidLogInfo _0024Gyb(ProBotGameAidLogInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BotGameAidLogInfo botGameAidLogInfo = new BotGameAidLogInfo();
		botGameAidLogInfo.Id = p1.Id;
		botGameAidLogInfo.ProviderUserId = p1.ProviderUserId;
		botGameAidLogInfo.AidUserId = p1.AidUserId;
		botGameAidLogInfo.AidUserLevel = p1.AidUserLevel;
		botGameAidLogInfo.AidUserName = p1.AidUserName;
		if (p1.AidCharId != null)
		{
			botGameAidLogInfo.AidCharId = new List<int>();
			foreach (int item in p1.AidCharId)
			{
				botGameAidLogInfo.AidCharId.Add(item);
			}
		}
		botGameAidLogInfo.BattleSceneId = p1.BattleSceneId;
		botGameAidLogInfo.BattleType = p1.BattleType;
		botGameAidLogInfo.LogTime = new DateTime(p1.LogTime);
		return botGameAidLogInfo;
	}

	public static ProBotGamePopularityWinnerInfo _0024xHB(BotGamePopularityWinnerInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProBotGamePopularityWinnerInfo
		{
			EntryId = p1.EntryId,
			HeadIcon = p1.HeadIcon,
			UserId = (p1.UserId ?? string.Empty),
			Name = (p1.Name ?? string.Empty),
			EquipTitleId = p1.EquipTitleId
		};
	}

	public static BotGamePopularityWinnerInfo _0024XHB(ProBotGamePopularityWinnerInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new BotGamePopularityWinnerInfo
		{
			EntryId = p1.EntryId,
			HeadIcon = p1.HeadIcon,
			UserId = (p1.UserId ?? string.Empty),
			Name = (p1.Name ?? string.Empty),
			EquipTitleId = p1.EquipTitleId
		};
	}

	public static BuddhaLevelInfo _0024hyb(ProBuddhaLevelInfo p1)
	{
		BuddhaLevelInfo buddhaLevelInfo = new BuddhaLevelInfo(p1.Id);
		buddhaLevelInfo.HighestDifficulty = p1.HighestDifficulty;
		buddhaLevelInfo.Score = p1.Score;
		buddhaLevelInfo.CurSelectedEnemyAffixIds.AddRange(p1.CurSelectedEnemyAffixIds);
		buddhaLevelInfo.CurSelectedOurAffixIds.AddRange(p1.CurSelectedOurAffixIds);
		return buddhaLevelInfo;
	}

	public static ProBuddhaLevelInfo _0024Hyb(BuddhaLevelInfo p1)
	{
		ProBuddhaLevelInfo proBuddhaLevelInfo = new ProBuddhaLevelInfo();
		proBuddhaLevelInfo.Id = p1.Id;
		proBuddhaLevelInfo.HighestDifficulty = p1.HighestDifficulty;
		proBuddhaLevelInfo.Score = p1.Score;
		proBuddhaLevelInfo.CurSelectedOurAffixIds.AddRange(p1.CurSelectedOurAffixIds);
		proBuddhaLevelInfo.CurSelectedEnemyAffixIds.AddRange(p1.CurSelectedEnemyAffixIds);
		return proBuddhaLevelInfo;
	}

	public static BuddhaLevelGroupInfo _0024iyb(ProBuddhaLevelGroupInfo p1)
	{
		BuddhaLevelGroupInfo buddhaLevelGroupInfo = new BuddhaLevelGroupInfo(p1.Id);
		foreach (ProBuddhaLevelInfo levelInfo in p1.LevelInfos)
		{
			buddhaLevelGroupInfo.LevelId2Infos.set_Item(levelInfo.Id, _0024hyb(levelInfo));
		}
		return buddhaLevelGroupInfo;
	}

	public static ProBuddhaLevelGroupInfo _0024Iyb(BuddhaLevelGroupInfo p1)
	{
		ProBuddhaLevelGroupInfo proBuddhaLevelGroupInfo = new ProBuddhaLevelGroupInfo();
		proBuddhaLevelGroupInfo.Id = p1.Id;
		foreach (KeyValuePair<int, BuddhaLevelInfo> levelId2Info in p1.LevelId2Infos)
		{
			proBuddhaLevelGroupInfo.LevelInfos.Add(_0024Hyb(levelId2Info.Value));
		}
		return proBuddhaLevelGroupInfo;
	}

	public static BuddhaUnitInfo _0024jyb(ProBuddhaUnitInfo p1)
	{
		BuddhaUnitInfo buddhaUnitInfo = new BuddhaUnitInfo(p1.Id);
		buddhaUnitInfo.SupportPoint = p1.SupportPoint;
		buddhaUnitInfo.NextRefreshTime = new DateTime(p1.NextRefreshTime);
		buddhaUnitInfo.TodayDailyLevelId = p1.TodayDailyLevelId;
		buddhaUnitInfo.BoughtAffixIds.AddRange(p1.BoughtAffixIds);
		foreach (ProBuddhaLevelGroupInfo levelGroupInfo in p1.LevelGroupInfos)
		{
			buddhaUnitInfo.LevelGroupId2Infos.set_Item(levelGroupInfo.Id, _0024iyb(levelGroupInfo));
		}
		return buddhaUnitInfo;
	}

	public static ProBuddhaUnitInfo _0024Jyb(BuddhaUnitInfo p1)
	{
		ProBuddhaUnitInfo proBuddhaUnitInfo = new ProBuddhaUnitInfo();
		proBuddhaUnitInfo.Id = p1.Id;
		proBuddhaUnitInfo.SupportPoint = p1.SupportPoint;
		proBuddhaUnitInfo.NextRefreshTime = p1.NextRefreshTime.Ticks;
		proBuddhaUnitInfo.TodayDailyLevelId = p1.TodayDailyLevelId;
		proBuddhaUnitInfo.BoughtAffixIds.AddRange(p1.BoughtAffixIds);
		foreach (KeyValuePair<int, BuddhaLevelGroupInfo> levelGroupId2Info in p1.LevelGroupId2Infos)
		{
			proBuddhaUnitInfo.LevelGroupInfos.Add(_0024Iyb(levelGroupId2Info.Value));
		}
		return proBuddhaUnitInfo;
	}

	public static BuddhaHighestInfo _0024kyb(ProBuddhaHighestInfo p1)
	{
		BuddhaHighestInfo buddhaHighestInfo = new BuddhaHighestInfo((OldRegionCopyBattleType)p1.Type);
		buddhaHighestInfo.Difficulty = p1.Difficulty;
		buddhaHighestInfo.BattleAchievementIndexes.AddRange(p1.BattleAchievementIndexes);
		buddhaHighestInfo.MissionIndexes.AddRange(p1.MissionIndexes);
		return buddhaHighestInfo;
	}

	public static ProBuddhaHighestInfo _0024Kyb(BuddhaHighestInfo p1)
	{
		ProBuddhaHighestInfo proBuddhaHighestInfo = new ProBuddhaHighestInfo();
		proBuddhaHighestInfo.Type = (int)p1.Type;
		proBuddhaHighestInfo.Difficulty = p1.Difficulty;
		proBuddhaHighestInfo.BattleAchievementIndexes.AddRange(p1.BattleAchievementIndexes);
		proBuddhaHighestInfo.MissionIndexes.AddRange(p1.MissionIndexes);
		return proBuddhaHighestInfo;
	}

	public static ProCTriditionalStyleEntryInfo _0024lyb(CTriditionalStyleEntryInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProCTriditionalStyleEntryInfo proCTriditionalStyleEntryInfo = new ProCTriditionalStyleEntryInfo();
		proCTriditionalStyleEntryInfo.Id = p1.Id;
		foreach (KeyValuePair<int, CTriditionalStyleLevelInfo> levelInfo in p1.LevelInfos)
		{
			ProCTriditionalStyleLevelInfo proCTriditionalStyleLevelInfo = _0024myb(levelInfo.Value);
			if (proCTriditionalStyleLevelInfo != null)
			{
				proCTriditionalStyleEntryInfo.LevelInfos.Add(proCTriditionalStyleLevelInfo);
			}
		}
		proCTriditionalStyleEntryInfo.InfinitTopDamage = p1.InfinitTopDamage;
		foreach (KeyValuePair<int, int> totalProp in p1.TotalProps)
		{
			ProDictionary item = new ProDictionary
			{
				Key = totalProp.Key,
				Value = totalProp.Value
			};
			proCTriditionalStyleEntryInfo.TotalProps.Add(item);
		}
		proCTriditionalStyleEntryInfo.StartTime = p1.StartTime.Ticks;
		foreach (KeyValuePair<int, int> item3 in p1.ExtInfTopDamage)
		{
			ProDictionary item2 = new ProDictionary
			{
				Key = item3.Key,
				Value = item3.Value
			};
			proCTriditionalStyleEntryInfo.ExtInfTopDamage.Add(item2);
		}
		proCTriditionalStyleEntryInfo.ExtRewardRank = p1.ExtRewardRank;
		return proCTriditionalStyleEntryInfo;
	}

	public static CTriditionalStyleEntryInfo _0024Lyb(ProCTriditionalStyleEntryInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = new CTriditionalStyleEntryInfo(p1.Id);
		foreach (ProCTriditionalStyleLevelInfo levelInfo in p1.LevelInfos)
		{
			CTriditionalStyleLevelInfo cTriditionalStyleLevelInfo = _0024Myb(levelInfo);
			if (cTriditionalStyleLevelInfo != null)
			{
				cTriditionalStyleEntryInfo.LevelInfos.set_Item(cTriditionalStyleLevelInfo.LevelId, cTriditionalStyleLevelInfo);
			}
		}
		cTriditionalStyleEntryInfo.InfinitTopDamage = p1.InfinitTopDamage;
		foreach (ProDictionary totalProp in p1.TotalProps)
		{
			cTriditionalStyleEntryInfo.TotalProps.set_Item(totalProp.Key, totalProp.Value);
		}
		cTriditionalStyleEntryInfo.StartTime = new DateTime(p1.StartTime);
		foreach (ProDictionary item in p1.ExtInfTopDamage)
		{
			cTriditionalStyleEntryInfo.ExtInfTopDamage.set_Item(item.Key, item.Value);
		}
		cTriditionalStyleEntryInfo.ExtRewardRank = p1.ExtRewardRank;
		return cTriditionalStyleEntryInfo;
	}

	public static ProCTriditionalStyleLevelInfo _0024myb(CTriditionalStyleLevelInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProCTriditionalStyleLevelInfo proCTriditionalStyleLevelInfo = new ProCTriditionalStyleLevelInfo();
		proCTriditionalStyleLevelInfo.LevelId = p1.LevelId;
		proCTriditionalStyleLevelInfo.FirstPass = p1.FirstPass;
		foreach (KeyValuePair<int, int> hisTopProp in p1.HisTopProps)
		{
			ProDictionary item = new ProDictionary
			{
				Key = hisTopProp.Key,
				Value = hisTopProp.Value
			};
			proCTriditionalStyleLevelInfo.HisTopProps.Add(item);
		}
		return proCTriditionalStyleLevelInfo;
	}

	public static CTriditionalStyleLevelInfo _0024Myb(ProCTriditionalStyleLevelInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		CTriditionalStyleLevelInfo cTriditionalStyleLevelInfo = new CTriditionalStyleLevelInfo(p1.LevelId);
		cTriditionalStyleLevelInfo.FirstPass = p1.FirstPass;
		foreach (ProDictionary hisTopProp in p1.HisTopProps)
		{
			cTriditionalStyleLevelInfo.HisTopProps.set_Item(hisTopProp.Key, hisTopProp.Value);
		}
		return cTriditionalStyleLevelInfo;
	}

	public static ProCTriditionalStyleCompletedInfo _0024nyb(CTriditionalStyleCompletedInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProCTriditionalStyleCompletedInfo proCTriditionalStyleCompletedInfo = new ProCTriditionalStyleCompletedInfo();
		proCTriditionalStyleCompletedInfo.EntryId = p1.EntryId;
		foreach (CharSimpleInfo charInfo in p1.CharInfos)
		{
			ProCharSimpleInfo proCharSimpleInfo = _0024Vyb(charInfo);
			if (proCharSimpleInfo != null)
			{
				proCTriditionalStyleCompletedInfo.CharInfos.Add(proCharSimpleInfo);
			}
		}
		return proCTriditionalStyleCompletedInfo;
	}

	public static CTriditionalStyleCompletedInfo _0024Nyb(ProCTriditionalStyleCompletedInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		CTriditionalStyleCompletedInfo cTriditionalStyleCompletedInfo = new CTriditionalStyleCompletedInfo(p1.EntryId);
		foreach (ProCharSimpleInfo charInfo in p1.CharInfos)
		{
			CharSimpleInfo charSimpleInfo = _0024vyb(charInfo);
			if (charSimpleInfo != null)
			{
				cTriditionalStyleCompletedInfo.CharInfos.Add(charSimpleInfo);
			}
		}
		return cTriditionalStyleCompletedInfo;
	}

	public static BattleRecordCTriditionalStyleExtraInfo _0024oyb(ProBattleRecordCTriditionalStyleExtraInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new BattleRecordCTriditionalStyleExtraInfo
		{
			m_entryId = p1.EntryId,
			m_levelId = p1.LevelId,
			m_initSecretId = p1.InitSecretId
		};
	}

	public static ProBattleRecordCTriditionalStyleExtraInfo _0024Oyb(BattleRecordCTriditionalStyleExtraInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProBattleRecordCTriditionalStyleExtraInfo
		{
			EntryId = p1.m_entryId,
			LevelId = p1.m_levelId,
			InitSecretId = p1.m_initSecretId
		};
	}

	public static ProCTriditionalStyleExtCompletedInfo _0024pyb(CTriditionalStyleExtCompletedInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProCTriditionalStyleExtCompletedInfo proCTriditionalStyleExtCompletedInfo = new ProCTriditionalStyleExtCompletedInfo();
		if (p1.CharInfos != null)
		{
			foreach (CharSimpleInfo charInfo in p1.CharInfos)
			{
				proCTriditionalStyleExtCompletedInfo.CharInfos.Add(_0024Vyb(charInfo));
			}
		}
		proCTriditionalStyleExtCompletedInfo.EntryId = p1.EntryId;
		proCTriditionalStyleExtCompletedInfo.SubCat = p1.SubCat;
		return proCTriditionalStyleExtCompletedInfo;
	}

	public static CTriditionalStyleExtCompletedInfo _0024Pyb(ProCTriditionalStyleExtCompletedInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		CTriditionalStyleExtCompletedInfo cTriditionalStyleExtCompletedInfo = new CTriditionalStyleExtCompletedInfo(p1.EntryId, p1.SubCat);
		if (p1.CharInfos != null)
		{
			foreach (ProCharSimpleInfo charInfo in p1.CharInfos)
			{
				cTriditionalStyleExtCompletedInfo.CharInfos.Add(_0024vyb(charInfo));
			}
		}
		return cTriditionalStyleExtCompletedInfo;
	}

	public static ProCelebrityStoryEntryInfo _0024qyb(CelebrityStoryEntryInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProCelebrityStoryEntryInfo proCelebrityStoryEntryInfo = new ProCelebrityStoryEntryInfo();
		if (p1.UnlockOriginIds != null)
		{
			foreach (int unlockOriginId in p1.UnlockOriginIds)
			{
				proCelebrityStoryEntryInfo.UnlockOriginIds.Add(unlockOriginId);
			}
		}
		if (p1.EndingTimes != null)
		{
			foreach (KeyValuePair<int, int> endingTime in p1.EndingTimes)
			{
				proCelebrityStoryEntryInfo.EndingTimes.Add(endingTime.Key, endingTime.Value);
			}
		}
		proCelebrityStoryEntryInfo.GameTimes = p1.GameTimes;
		if (p1.HisHighScore != null)
		{
			foreach (KeyValuePair<int, int> item in p1.HisHighScore)
			{
				proCelebrityStoryEntryInfo.HisHighScore.Add(item.Key, item.Value);
			}
		}
		proCelebrityStoryEntryInfo.EntryId = p1.EntryId;
		proCelebrityStoryEntryInfo.CurGameInfo = _0024tyb(p1.CurGameInfo);
		return proCelebrityStoryEntryInfo;
	}

	public static CelebrityStoryEntryInfo _0024Qyb(ProCelebrityStoryEntryInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		CelebrityStoryEntryInfo celebrityStoryEntryInfo = new CelebrityStoryEntryInfo();
		if (p1.UnlockOriginIds != null)
		{
			celebrityStoryEntryInfo.UnlockOriginIds = new HashSet<int>();
			foreach (int unlockOriginId in p1.UnlockOriginIds)
			{
				celebrityStoryEntryInfo.UnlockOriginIds.Add(unlockOriginId);
			}
		}
		if (p1.EndingTimes != null)
		{
			celebrityStoryEntryInfo.EndingTimes = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> endingTime in p1.EndingTimes)
			{
				celebrityStoryEntryInfo.EndingTimes.Add(endingTime.Key, endingTime.Value);
			}
		}
		celebrityStoryEntryInfo.GameTimes = p1.GameTimes;
		if (p1.HisHighScore != null)
		{
			celebrityStoryEntryInfo.HisHighScore = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> item in p1.HisHighScore)
			{
				celebrityStoryEntryInfo.HisHighScore.Add(item.Key, item.Value);
			}
		}
		celebrityStoryEntryInfo.EntryId = p1.EntryId;
		celebrityStoryEntryInfo.CurGameInfo = _0024Tyb(p1.CurGameInfo);
		return celebrityStoryEntryInfo;
	}

	public static ProCelebrityStoryEventInfo _0024ryb(CelebrityStoryEventInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProCelebrityStoryEventInfo proCelebrityStoryEventInfo = new ProCelebrityStoryEventInfo();
		if (p1.DoneEffectIds != null)
		{
			foreach (int doneEffectId in p1.DoneEffectIds)
			{
				proCelebrityStoryEventInfo.DoneEffectIds.Add(doneEffectId);
			}
		}
		proCelebrityStoryEventInfo.StartAge = p1.StartAge;
		proCelebrityStoryEventInfo.EndAge = p1.EndAge;
		proCelebrityStoryEventInfo.RealEndAge = p1.RealEndAge;
		proCelebrityStoryEventInfo.EventId = p1.EventId;
		proCelebrityStoryEventInfo.RandomSeed = p1.RandomSeed;
		return proCelebrityStoryEventInfo;
	}

	public static CelebrityStoryEventInfo _0024Ryb(ProCelebrityStoryEventInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		CelebrityStoryEventInfo celebrityStoryEventInfo = new CelebrityStoryEventInfo();
		if (p1.DoneEffectIds != null)
		{
			celebrityStoryEventInfo.DoneEffectIds = new List<int>();
			foreach (int doneEffectId in p1.DoneEffectIds)
			{
				celebrityStoryEventInfo.DoneEffectIds.Add(doneEffectId);
			}
		}
		celebrityStoryEventInfo.StartAge = p1.StartAge;
		celebrityStoryEventInfo.EndAge = p1.EndAge;
		celebrityStoryEventInfo.RealEndAge = p1.RealEndAge;
		celebrityStoryEventInfo.EventId = p1.EventId;
		celebrityStoryEventInfo.RandomSeed = p1.RandomSeed;
		return celebrityStoryEventInfo;
	}

	public static ProCelebrityStoryBattleCompletedInfo _0024syb(CelebrityStoryBattleCompletedInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProCelebrityStoryBattleCompletedInfo proCelebrityStoryBattleCompletedInfo = new ProCelebrityStoryBattleCompletedInfo();
		if (p1.CelebrityProps != null)
		{
			foreach (KeyValuePair<int, int> celebrityProp in p1.CelebrityProps)
			{
				proCelebrityStoryBattleCompletedInfo.CelebrityProps.Add(celebrityProp.Key, celebrityProp.Value);
			}
		}
		proCelebrityStoryBattleCompletedInfo.EntryId = p1.EntryId;
		proCelebrityStoryBattleCompletedInfo.SubRank = p1.SubRank;
		proCelebrityStoryBattleCompletedInfo.BackgroupPic = p1.BackgroupPic;
		proCelebrityStoryBattleCompletedInfo.CurAge = p1.CurAge;
		proCelebrityStoryBattleCompletedInfo.SpineId = p1.SpineId;
		return proCelebrityStoryBattleCompletedInfo;
	}

	public static CelebrityStoryBattleCompletedInfo _0024Syb(ProCelebrityStoryBattleCompletedInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		CelebrityStoryBattleCompletedInfo celebrityStoryBattleCompletedInfo = new CelebrityStoryBattleCompletedInfo();
		if (p1.CelebrityProps != null)
		{
			celebrityStoryBattleCompletedInfo.CelebrityProps = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> celebrityProp in p1.CelebrityProps)
			{
				celebrityStoryBattleCompletedInfo.CelebrityProps.Add(celebrityProp.Key, celebrityProp.Value);
			}
		}
		celebrityStoryBattleCompletedInfo.EntryId = p1.EntryId;
		celebrityStoryBattleCompletedInfo.SubRank = p1.SubRank;
		celebrityStoryBattleCompletedInfo.BackgroupPic = p1.BackgroupPic;
		celebrityStoryBattleCompletedInfo.CurAge = p1.CurAge;
		celebrityStoryBattleCompletedInfo.SpineId = p1.SpineId;
		return celebrityStoryBattleCompletedInfo;
	}

	public static ProCelebrityStoryGameInfo _0024tyb(CelebrityStoryGameInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProCelebrityStoryGameInfo proCelebrityStoryGameInfo = new ProCelebrityStoryGameInfo();
		if (p1.OriginIds != null)
		{
			foreach (int originId in p1.OriginIds)
			{
				proCelebrityStoryGameInfo.OriginIds.Add(originId);
			}
		}
		if (p1.OriginProps != null)
		{
			foreach (KeyValuePair<int, int> originProp in p1.OriginProps)
			{
				proCelebrityStoryGameInfo.OriginProps.Add(originProp.Key, originProp.Value);
			}
		}
		if (p1.EventHisInfos != null)
		{
			foreach (CelebrityStoryEventInfo eventHisInfo in p1.EventHisInfos)
			{
				proCelebrityStoryGameInfo.EventHisInfos.Add(_0024ryb(eventHisInfo));
			}
		}
		if (p1.CelebrityProps != null)
		{
			foreach (KeyValuePair<int, int> celebrityProp in p1.CelebrityProps)
			{
				proCelebrityStoryGameInfo.CelebrityProps.Add(celebrityProp.Key, celebrityProp.Value);
			}
		}
		if (p1.EventRates != null)
		{
			foreach (KeyValuePair<int, int> eventRate in p1.EventRates)
			{
				proCelebrityStoryGameInfo.EventRates.Add(eventRate.Key, eventRate.Value);
			}
		}
		if (p1.EventGroupRates != null)
		{
			foreach (KeyValuePair<int, int> eventGroupRate in p1.EventGroupRates)
			{
				proCelebrityStoryGameInfo.EventGroupRates.Add(eventGroupRate.Key, eventGroupRate.Value);
			}
		}
		if (p1.AgeForceEvents != null)
		{
			foreach (KeyValuePair<int, int> ageForceEvent in p1.AgeForceEvents)
			{
				proCelebrityStoryGameInfo.AgeForceEvents.Add(ageForceEvent.Key, ageForceEvent.Value);
			}
		}
		proCelebrityStoryGameInfo.BackgroupPic = p1.BackgroupPic;
		proCelebrityStoryGameInfo.SpineId = p1.SpineId;
		proCelebrityStoryGameInfo.SpineGroupId = p1.SpineGroupId;
		proCelebrityStoryGameInfo.CurAge = p1.CurAge;
		proCelebrityStoryGameInfo.LastEndId = p1.LastEndId;
		proCelebrityStoryGameInfo.IsGameOver = p1.IsGameOver;
		return proCelebrityStoryGameInfo;
	}

	public static CelebrityStoryGameInfo _0024Tyb(ProCelebrityStoryGameInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		CelebrityStoryGameInfo celebrityStoryGameInfo = new CelebrityStoryGameInfo();
		if (p1.OriginIds != null)
		{
			celebrityStoryGameInfo.OriginIds = new List<int>();
			foreach (int originId in p1.OriginIds)
			{
				celebrityStoryGameInfo.OriginIds.Add(originId);
			}
		}
		if (p1.OriginProps != null)
		{
			celebrityStoryGameInfo.OriginProps = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> originProp in p1.OriginProps)
			{
				celebrityStoryGameInfo.OriginProps.Add(originProp.Key, originProp.Value);
			}
		}
		if (p1.EventHisInfos != null)
		{
			celebrityStoryGameInfo.EventHisInfos = new List<CelebrityStoryEventInfo>();
			foreach (ProCelebrityStoryEventInfo eventHisInfo in p1.EventHisInfos)
			{
				celebrityStoryGameInfo.EventHisInfos.Add(_0024Ryb(eventHisInfo));
			}
		}
		if (p1.CelebrityProps != null)
		{
			celebrityStoryGameInfo.CelebrityProps = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> celebrityProp in p1.CelebrityProps)
			{
				celebrityStoryGameInfo.CelebrityProps.Add(celebrityProp.Key, celebrityProp.Value);
			}
		}
		if (p1.EventRates != null)
		{
			celebrityStoryGameInfo.EventRates = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> eventRate in p1.EventRates)
			{
				celebrityStoryGameInfo.EventRates.Add(eventRate.Key, eventRate.Value);
			}
		}
		if (p1.EventGroupRates != null)
		{
			celebrityStoryGameInfo.EventGroupRates = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> eventGroupRate in p1.EventGroupRates)
			{
				celebrityStoryGameInfo.EventGroupRates.Add(eventGroupRate.Key, eventGroupRate.Value);
			}
		}
		if (p1.AgeForceEvents != null)
		{
			celebrityStoryGameInfo.AgeForceEvents = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> ageForceEvent in p1.AgeForceEvents)
			{
				celebrityStoryGameInfo.AgeForceEvents.Add(ageForceEvent.Key, ageForceEvent.Value);
			}
		}
		celebrityStoryGameInfo.BackgroupPic = p1.BackgroupPic;
		celebrityStoryGameInfo.SpineId = p1.SpineId;
		celebrityStoryGameInfo.SpineGroupId = p1.SpineGroupId;
		celebrityStoryGameInfo.CurAge = p1.CurAge;
		celebrityStoryGameInfo.LastEndId = p1.LastEndId;
		celebrityStoryGameInfo.IsGameOver = p1.IsGameOver;
		return celebrityStoryGameInfo;
	}

	private static Property _0024uyb(ProProperty p1)
	{
		return new Property
		{
			HpMaxBase = p1.HpMaxBase,
			PhysicDefendBase = p1.PhysicDefendBase,
			MagicDefendBase = p1.MagicDefendBase,
			AttackBase = p1.AttackBase,
			SpiritBase = p1.SpiritBase,
			CriticalRateBase = p1.CriticalRateBase,
			HpMax = p1.HpMax,
			PhysicDefend = p1.PhysicDefend,
			MagicDefend = p1.MagicDefend,
			Attack = p1.Attack,
			Spirit = p1.Spirit,
			CriticalRate = p1.CriticalRate
		};
	}

	private static ProProperty _0024Uyb(Property p1)
	{
		return new ProProperty
		{
			HpMaxBase = p1.HpMaxBase,
			PhysicDefendBase = p1.PhysicDefendBase,
			MagicDefendBase = p1.MagicDefendBase,
			AttackBase = p1.AttackBase,
			SpiritBase = p1.SpiritBase,
			CriticalRateBase = p1.CriticalRateBase,
			HpMax = p1.HpMax,
			PhysicDefend = p1.PhysicDefend,
			MagicDefend = p1.MagicDefend,
			Attack = p1.Attack,
			Spirit = p1.Spirit,
			CriticalRate = p1.CriticalRate
		};
	}

	public static CharSimpleInfo _0024vyb(ProCharSimpleInfo p1)
	{
		CharSimpleInfo charSimpleInfo = new CharSimpleInfo
		{
			CharId = p1.CharId,
			SkinId = p1.SkinId,
			CharLevel = p1.CharLevel,
			Star = p1.Star,
			BattlePower = p1.BattlePower
		};
		charSimpleInfo.SelectedActiveSkillIds.AddRange(p1.SelectedActiveSkillIds);
		charSimpleInfo.SelectedPassiveSkillIds.AddRange(p1.SelectedPassiveSkillIds);
		charSimpleInfo.TalentSkillId = p1.TalentSkillId;
		charSimpleInfo.Property = _0024uyb(p1.Property);
		charSimpleInfo.WeaponInstanceInfo = _0024dxb(p1.WeaponInstanceInfo);
		foreach (ProCharacterEquipInfo equipInfo in p1.EquipInfos)
		{
			charSimpleInfo.EquipInfos.set_Item((CharacterEquipType)equipInfo.EquipType, _0024zyb(equipInfo));
		}
		charSimpleInfo.CharInstanceStarCrystalInfo = _0024Vxb(p1.StarCrystalInfo);
		charSimpleInfo.DivineWeaponSimpleInfo = _0024xyb(p1.DivineWeaponSimpleInfo);
		charSimpleInfo.HaveInnerForceArcaneSkill = p1.HaveInnerForceArcaneSkill;
		charSimpleInfo.GodDemonInfo = _0024AXb(p1.GodDemonInfo);
		return charSimpleInfo;
	}

	public static ProCharSimpleInfo _0024Vyb(CharSimpleInfo p1)
	{
		ProCharSimpleInfo proCharSimpleInfo = new ProCharSimpleInfo
		{
			CharId = p1.CharId,
			SkinId = p1.SkinId,
			CharLevel = p1.CharLevel,
			Star = p1.Star,
			BattlePower = p1.BattlePower
		};
		proCharSimpleInfo.SelectedActiveSkillIds.AddRange(p1.SelectedActiveSkillIds);
		proCharSimpleInfo.SelectedPassiveSkillIds.AddRange(p1.SelectedPassiveSkillIds);
		proCharSimpleInfo.TalentSkillId = p1.TalentSkillId;
		proCharSimpleInfo.Property = _0024Uyb(p1.Property);
		proCharSimpleInfo.WeaponInstanceInfo = _0024Dxb(p1.WeaponInstanceInfo);
		foreach (KeyValuePair<CharacterEquipType, CharacterEquipInfo> equipInfo in p1.EquipInfos)
		{
			proCharSimpleInfo.EquipInfos.Add(_0024Zyb(equipInfo.Value));
		}
		proCharSimpleInfo.StarCrystalInfo = _0024vxb(p1.CharInstanceStarCrystalInfo);
		proCharSimpleInfo.DivineWeaponSimpleInfo = _0024Xyb(p1.DivineWeaponSimpleInfo);
		proCharSimpleInfo.HaveInnerForceArcaneSkill = p1.HaveInnerForceArcaneSkill;
		proCharSimpleInfo.GodDemonInfo = _0024aXb(p1.GodDemonInfo);
		return proCharSimpleInfo;
	}

	public static CharSimplestInfo _0024wyb(ProCharSimplestInfo p1)
	{
		return new CharSimplestInfo
		{
			CharId = p1.CharId,
			SkinId = p1.SkinId,
			BattlePower = p1.BattlePower,
			WeaponGrade = p1.WeaponGrade,
			Star = p1.Star
		};
	}

	public static ProCharSimplestInfo _0024Wyb(CharSimplestInfo p1)
	{
		return new ProCharSimplestInfo
		{
			CharId = p1.CharId,
			SkinId = p1.SkinId,
			BattlePower = p1.BattlePower,
			WeaponGrade = p1.WeaponGrade,
			Star = p1.Star
		};
	}

	public static CharDivineWeaponSimpleInfo _0024xyb(ProDivineWeaponSimpleInfo p1)
	{
		CharDivineWeaponSimpleInfo charDivineWeaponSimpleInfo = new CharDivineWeaponSimpleInfo(p1.SkillUnitId, p1.SkillUnitLevel);
		charDivineWeaponSimpleInfo.UnitIdsForUnlockStarCrystalSlot.AddRange(p1.UnitIdsForUnlockStarCrystalSlot);
		return charDivineWeaponSimpleInfo;
	}

	public static ProDivineWeaponSimpleInfo _0024Xyb(CharDivineWeaponSimpleInfo p1)
	{
		ProDivineWeaponSimpleInfo proDivineWeaponSimpleInfo = new ProDivineWeaponSimpleInfo();
		proDivineWeaponSimpleInfo.SkillUnitId = p1.SkillUnitId;
		proDivineWeaponSimpleInfo.SkillUnitLevel = p1.SkillUnitLevel;
		proDivineWeaponSimpleInfo.UnitIdsForUnlockStarCrystalSlot.AddRange(p1.UnitIdsForUnlockStarCrystalSlot);
		return proDivineWeaponSimpleInfo;
	}

	public static CharacterInfo _0024yyb(ProCharacterInfo p1)
	{
		CharacterInfo info = new CharacterInfo(p1.CharId);
		info.Level = p1.Level;
		info.Star = p1.Star;
		info.Exp = p1.Exp;
		info.OugiSkillId = p1.OugiSkillId;
		info.BattlePower = p1.BattlePower;
		info.CurrentKillEffectId = p1.CurrentKillEffectId;
		info.CurrentSkin = p1.CurrentSkinId;
		p1.OwnedSkin.ForEach((int item) =>
		{
			info.OwnedSkin.Add(item);
		});
		info.CurrentSkillEffectId = p1.CurrentSkillEffectId;
		p1.OwnedSkillEffect.ForEach((int item) =>
		{
			info.OwnedSkillEffect.Add(item);
		});
		info.SelectedActiveSkillIds.AddRange(p1.SelectedActiveSkillIds);
		info.SelectedPassiveSkillIds.AddRange(p1.SelectedPassiveSkillIds);
		info.ReInforceIds.AddRange(p1.ReInforceIds);
		info.Weapon = _0024BYb(p1.Weapon);
		foreach (ProCharacterEquipInfo equipInfo in p1.EquipInfos)
		{
			info.EquipInfos.Add((CharacterEquipType)equipInfo.EquipType, _0024zyb(equipInfo));
		}
		info.InnerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Main, p1.InnerPowerMain);
		info.InnerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Support1, p1.InnerPowerSupport1);
		info.InnerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Support2, p1.InnerPowerSupport2);
		info.InnerPowerInfo.UseCommonPoint = p1.UseCommonInnerPowerPointCount;
		info.InnerPowerInfo.InnerForceInfo = _0024JYb(p1.InnerForceInfo);
		info.m_listStarInfo = _0024DYb(p1.ListStarInfo);
		info.m_divineWeaponInfo = _0024FYb(p1.CharId, p1.DivineWeaponUnitInfos);
		info.m_starCrystalInfo = _0024GYb(p1.StarCrystalInfo);
		info.GodDemonInfo = _0024mYb(p1.GodDemonInfo);
		info.PVPBloodTitleId = p1.PVPBloodTitleId;
		return info;
	}

	public static ProCharacterInfo _0024Yyb(CharacterInfo p1)
	{
		ProCharacterInfo proCharacterInfo = new ProCharacterInfo();
		proCharacterInfo.CharId = p1.CharId;
		proCharacterInfo.Level = p1.Level;
		proCharacterInfo.Star = p1.Star;
		proCharacterInfo.Exp = p1.Exp;
		proCharacterInfo.OugiSkillId = p1.OugiSkillId;
		proCharacterInfo.BattlePower = p1.BattlePower;
		proCharacterInfo.CurrentKillEffectId = p1.CurrentKillEffectId;
		proCharacterInfo.CurrentSkinId = p1.CurrentSkin;
		proCharacterInfo.OwnedSkin.AddRange(p1.OwnedSkin);
		proCharacterInfo.CurrentSkillEffectId = p1.CurrentSkillEffectId;
		proCharacterInfo.OwnedSkillEffect.AddRange(p1.OwnedSkillEffect);
		proCharacterInfo.SelectedActiveSkillIds.AddRange(p1.SelectedActiveSkillIds);
		proCharacterInfo.SelectedPassiveSkillIds.AddRange(p1.SelectedPassiveSkillIds);
		proCharacterInfo.ReInforceIds.AddRange(p1.ReInforceIds);
		proCharacterInfo.Weapon = _0024bYb(p1.Weapon);
		foreach (CharacterEquipInfo value in p1.EquipInfos.Values)
		{
			proCharacterInfo.EquipInfos.Add(_0024Zyb(value));
		}
		proCharacterInfo.InnerPowerMain = p1.InnerPowerInfo.Branch2Level.get_Item(InnerPowerBranch.InnerPowerBranch_Main);
		proCharacterInfo.InnerPowerSupport1 = p1.InnerPowerInfo.Branch2Level.get_Item(InnerPowerBranch.InnerPowerBranch_Support1);
		proCharacterInfo.InnerPowerSupport2 = p1.InnerPowerInfo.Branch2Level.get_Item(InnerPowerBranch.InnerPowerBranch_Support2);
		proCharacterInfo.UseCommonInnerPowerPointCount = p1.InnerPowerInfo.UseCommonPoint;
		proCharacterInfo.InnerForceInfo = _0024jYb(p1.InnerPowerInfo.InnerForceInfo);
		proCharacterInfo.ListStarInfo = _0024dYb(p1.m_listStarInfo);
		proCharacterInfo.DivineWeaponUnitInfos.AddRange(_0024fYb(p1.m_divineWeaponInfo));
		proCharacterInfo.StarCrystalInfo = _0024gYb(p1.m_starCrystalInfo);
		proCharacterInfo.GodDemonInfo = _0024MYb(p1.GodDemonInfo);
		proCharacterInfo.PVPBloodTitleId = p1.PVPBloodTitleId;
		return proCharacterInfo;
	}

	public static CharacterEquipInfo _0024zyb(ProCharacterEquipInfo p1)
	{
		return new CharacterEquipInfo(p1.CharId, (CharacterEquipType)p1.EquipType)
		{
			Section = p1.Section,
			ScrollInstanceId = p1.ScrollInstanceId,
			ScrollId = p1.ScrollId
		};
	}

	public static ProCharacterEquipInfo _0024Zyb(CharacterEquipInfo p1)
	{
		return new ProCharacterEquipInfo
		{
			CharId = p1.CharId,
			EquipType = (int)p1.EquipType,
			Section = p1.Section,
			ScrollInstanceId = p1.ScrollInstanceId,
			ScrollId = p1.ScrollId
		};
	}

	public static CommonPropertyInfo _0024aYb(ProPropertyInfo p1)
	{
		return new CommonPropertyInfo
		{
			Id = (PropertiesId)p1.PropertyId,
			Value = p1.Value
		};
	}

	public static ProPropertyInfo _0024AYb(CommonPropertyInfo p1)
	{
		return new ProPropertyInfo
		{
			PropertyId = (int)p1.Id,
			Value = p1.Value
		};
	}

	public static ProWeaponInfo _0024bYb(WeaponInfo p1)
	{
		ProWeaponInfo proWeaponInfo = new ProWeaponInfo();
		proWeaponInfo.CharId = p1.CharacterId;
		proWeaponInfo.Grade = p1.Grade;
		proWeaponInfo.EnhanceLevel = p1.EnhanceLevel;
		proWeaponInfo.SoulStoneInstanceIds.AddRange(p1.SoulStoneInstanceIds);
		if (p1.OutSideEnhance != null)
		{
			proWeaponInfo.OutSideEnhanceInfo = new ProWeaponOutSideEnhanceInfo
			{
				Source = (int)p1.OutSideEnhance.Source
			};
			foreach (KeyValuePair<int, int> item2 in p1.OutSideEnhance.SourceExtInfo)
			{
				ProDictionary item = new ProDictionary
				{
					Key = item2.Key,
					Value = item2.Value
				};
				proWeaponInfo.OutSideEnhanceInfo.SourceExtInfo.Add(item);
			}
			if (p1.OutSideEnhance.BufIds.Count > 0)
			{
				proWeaponInfo.OutSideEnhanceInfo.BufIds.AddRange(p1.OutSideEnhance.BufIds);
			}
		}
		return proWeaponInfo;
	}

	public static WeaponInfo _0024BYb(ProWeaponInfo p1)
	{
		WeaponInfo weaponInfo = new WeaponInfo(p1.CharId);
		weaponInfo.EnhanceLevel = p1.EnhanceLevel;
		weaponInfo.Grade = p1.Grade;
		for (int i = 0; i < weaponInfo.SoulStoneInstanceIds.Length; i++)
		{
			weaponInfo.SoulStoneInstanceIds[i] = p1.SoulStoneInstanceIds.get_Item(i);
		}
		if (p1.OutSideEnhanceInfo != null)
		{
			weaponInfo.OutSideEnhance = new WeaponOutSideEnhanceInfo((GameFunctionType)p1.OutSideEnhanceInfo.Source);
			foreach (ProDictionary item in p1.OutSideEnhanceInfo.SourceExtInfo)
			{
				weaponInfo.OutSideEnhance.SourceExtInfo.Add(item.Key, item.Value);
			}
			if (p1.OutSideEnhanceInfo.BufIds.Count > 0)
			{
				weaponInfo.OutSideEnhance.BufIds.AddRange(p1.OutSideEnhanceInfo.BufIds);
			}
		}
		return weaponInfo;
	}

	public static ProCharacterStargazingStepInfo _0024cYb(CharacterStargazingStepInfo p1)
	{
		return new ProCharacterStargazingStepInfo
		{
			Level = p1.Level,
			StepId = p1.StepId
		};
	}

	public static CharacterStargazingStepInfo _0024CYb(ProCharacterStargazingStepInfo p1)
	{
		return new CharacterStargazingStepInfo
		{
			Level = p1.Level,
			StepId = p1.StepId
		};
	}

	public static ProCharacterListStarInfo _0024dYb(CharacterListStarInfo p1)
	{
		ProCharacterListStarInfo proCharacterListStarInfo = new ProCharacterListStarInfo();
		foreach (CharacterStargazingStepInfo stargazingInfo in p1.StargazingInfos)
		{
			proCharacterListStarInfo.StargazingInfos.Add(_0024cYb(stargazingInfo));
		}
		foreach (CharacterAchievementInfo achievementInfo in p1.AchievementInfos)
		{
			proCharacterListStarInfo.AchievementInfos.Add(_0024eYb(achievementInfo));
		}
		proCharacterListStarInfo.CollectionReward = p1.CollectReward;
		proCharacterListStarInfo.Footprint = p1.Footprint;
		foreach (KeyValuePair<int, bool> item in p1.StargazingLevelRewardStatus)
		{
			proCharacterListStarInfo.StargazingLevelRewardStatus.Add(_0024Xzb(item));
		}
		proCharacterListStarInfo.BigStarStepInfos.AddRange(p1.BigStarStepInfos.Select((CharacterStargazingStepInfo characterStargazingStepInfo) => new ProCharacterStargazingStepInfo
		{
			Level = characterStargazingStepInfo.Level,
			StepId = characterStargazingStepInfo.StepId
		}));
		proCharacterListStarInfo.SelectBigStarStepId = p1.SelectBigStarStepId;
		return proCharacterListStarInfo;
	}

	public static CharacterListStarInfo _0024DYb(ProCharacterListStarInfo p1)
	{
		CharacterListStarInfo characterListStarInfo = new CharacterListStarInfo();
		foreach (ProCharacterStargazingStepInfo stargazingInfo in p1.StargazingInfos)
		{
			characterListStarInfo.StargazingInfos.Add(_0024CYb(stargazingInfo));
		}
		foreach (ProCharacterAchievementInfo achievementInfo in p1.AchievementInfos)
		{
			characterListStarInfo.AchievementInfos.Add(_0024EYb(achievementInfo));
		}
		characterListStarInfo.CollectReward = p1.CollectionReward;
		characterListStarInfo.Footprint = p1.Footprint;
		foreach (ProInt2BoolPair item in p1.StargazingLevelRewardStatus)
		{
			characterListStarInfo.StargazingLevelRewardStatus.Add(item.Key, item.Value);
		}
		characterListStarInfo.SelectBigStarStepId = p1.SelectBigStarStepId;
		characterListStarInfo.BigStarStepInfos.AddRange(p1.BigStarStepInfos.Select((ProCharacterStargazingStepInfo proCharacterStargazingStepInfo) => new CharacterStargazingStepInfo
		{
			Level = proCharacterStargazingStepInfo.Level,
			StepId = proCharacterStargazingStepInfo.StepId
		}));
		return characterListStarInfo;
	}

	public static ProCharacterAchievementInfo _0024eYb(CharacterAchievementInfo p1)
	{
		return new ProCharacterAchievementInfo
		{
			AchievementId = p1.AchievementId,
			IsGetReward = p1.IsGetReward,
			IsCompleted = p1.IsCompleted,
			Progress = p1.Progress,
			ParentAchievementId = p1.ParentAchievementId
		};
	}

	public static CharacterAchievementInfo _0024EYb(ProCharacterAchievementInfo p1)
	{
		return new CharacterAchievementInfo
		{
			AchievementId = p1.AchievementId,
			IsGetReward = p1.IsGetReward,
			IsCompleted = p1.IsCompleted,
			Progress = p1.Progress,
			ParentAchievementId = p1.ParentAchievementId
		};
	}

	public static List<ProDivineWeaponEnhanceUnitInfo> _0024fYb(CharacterDivineWeaponInfo p1)
	{
		List<ProDivineWeaponEnhanceUnitInfo> list = new List<ProDivineWeaponEnhanceUnitInfo>();
		if (p1 == null)
		{
			return list;
		}
		foreach (CharacterDivineWeaponEnhanceUnitInfo enhancedUnitInfo in p1.GetEnhancedUnitInfos())
		{
			ProDivineWeaponEnhanceUnitInfo proDivineWeaponEnhanceUnitInfo = new ProDivineWeaponEnhanceUnitInfo();
			proDivineWeaponEnhanceUnitInfo.UnitId = enhancedUnitInfo.UnitId;
			proDivineWeaponEnhanceUnitInfo.Level = enhancedUnitInfo.Level;
			list.Add(proDivineWeaponEnhanceUnitInfo);
		}
		return list;
	}

	public static CharacterDivineWeaponInfo _0024FYb(int p1, List<ProDivineWeaponEnhanceUnitInfo> p2)
	{
		ConfigDataDivineWeaponInfo configDataDivineWeaponInfo = null;
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1);
		if (configDataCharacterBaseInfo != null)
		{
			configDataDivineWeaponInfo = configDataCharacterBaseInfo.Weapon.DivineWeaponInfo;
		}
		CharacterDivineWeaponInfo characterDivineWeaponInfo = new CharacterDivineWeaponInfo(configDataDivineWeaponInfo);
		if (configDataDivineWeaponInfo == null)
		{
			return characterDivineWeaponInfo;
		}
		Dictionary<int, ProDivineWeaponEnhanceUnitInfo> dictionary = new Dictionary<int, ProDivineWeaponEnhanceUnitInfo>();
		foreach (ProDivineWeaponEnhanceUnitInfo item in p2)
		{
			dictionary.set_Item(item.UnitId, item);
		}
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> item2 in configDataDivineWeaponInfo.EnhanceGroupInfoDic)
		{
			List<CharacterDivineWeaponEnhanceUnitInfo> list = new List<CharacterDivineWeaponEnhanceUnitInfo>();
			characterDivineWeaponInfo.GroupTypeUnitInfosDict.set_Item(item2.Key, list);
			ProDivineWeaponEnhanceUnitInfo value = null;
			for (int i = 0; i < item2.Value.Count; i++)
			{
				int iD = item2.Value.get_Item(i).ID;
				int p3 = 0;
				if (dictionary.TryGetValue(iD, out value))
				{
					p3 = value.Level;
				}
				list.Add(new CharacterDivineWeaponEnhanceUnitInfo(iD, p3));
			}
		}
		return characterDivineWeaponInfo;
	}

	public static ProCharacterStarCrystalInfo _0024gYb(CharacterStarCrystalInfo p1)
	{
		ProCharacterStarCrystalInfo proCharacterStarCrystalInfo = new ProCharacterStarCrystalInfo();
		foreach (KeyValuePair<int, int> item in p1.StarCrystalSlot)
		{
			proCharacterStarCrystalInfo.StarCrystalSlot.Add(_0024xzb(item));
		}
		foreach (KeyValuePair<int, int> item2 in p1.StarCrystalSlotRandomResult)
		{
			proCharacterStarCrystalInfo.StarCrystalSlotRandomResult.Add(_0024xzb(item2));
		}
		foreach (KeyValuePair<int, int> item3 in p1.StarCrystalSparkleStep)
		{
			proCharacterStarCrystalInfo.StarCrystalSparkleStep.Add(_0024xzb(item3));
		}
		return proCharacterStarCrystalInfo;
	}

	public static CharacterStarCrystalInfo _0024GYb(ProCharacterStarCrystalInfo p1)
	{
		CharacterStarCrystalInfo characterStarCrystalInfo = new CharacterStarCrystalInfo();
		foreach (ProDictionary item in p1.StarCrystalSlot)
		{
			characterStarCrystalInfo.StarCrystalSlot.Add(item.Key, item.Value);
		}
		foreach (ProDictionary item2 in p1.StarCrystalSlotRandomResult)
		{
			characterStarCrystalInfo.StarCrystalSlotRandomResult.Add(item2.Key, item2.Value);
		}
		foreach (ProDictionary item3 in p1.StarCrystalSparkleStep)
		{
			characterStarCrystalInfo.StarCrystalSparkleStep.Add(item3.Key, item3.Value);
		}
		return characterStarCrystalInfo;
	}

	public static ProInnerForceRefinedUnitInfo _0024hYb(InnerForceRefinedUnitInfo p1)
	{
		return new ProInnerForceRefinedUnitInfo
		{
			SlotId = p1.SlotId,
			IsEmpty = p1.IsEmpty,
			Id = p1.Id,
			IsLight = p1.IsLight,
			SuccessPercentage = p1.SuccessPercentage
		};
	}

	public static InnerForceRefinedUnitInfo _0024HYb(ProInnerForceRefinedUnitInfo p1)
	{
		return new InnerForceRefinedUnitInfo
		{
			SlotId = p1.SlotId,
			IsEmpty = p1.IsEmpty,
			Id = p1.Id,
			IsLight = p1.IsLight,
			SuccessPercentage = p1.SuccessPercentage
		};
	}

	public static ProInnerForceRefinedInfo _0024iYb(InnerForceRefinedInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProInnerForceRefinedInfo proInnerForceRefinedInfo = new ProInnerForceRefinedInfo();
		proInnerForceRefinedInfo.InstanceId = p1.InstanceId;
		proInnerForceRefinedInfo.TempStageConfId = p1.TempStageConfId;
		proInnerForceRefinedInfo.TotalCount = p1.TotalCount;
		proInnerForceRefinedInfo.CurrCount = p1.CurrCount;
		foreach (InnerForceRefinedUnitInfo unitInfo in p1.UnitInfos)
		{
			proInnerForceRefinedInfo.UnitInfos.Add(_0024hYb(unitInfo));
		}
		foreach (KeyValuePair<PropertiesId, int> item in p1.TotalPropertiesSnap)
		{
			proInnerForceRefinedInfo.TotalPropertiesSnap.Add((int)item.Key, item.Value);
		}
		proInnerForceRefinedInfo.PointSnap = p1.PointSnap;
		return proInnerForceRefinedInfo;
	}

	public static InnerForceRefinedInfo _0024IYb(ProInnerForceRefinedInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		InnerForceRefinedInfo innerForceRefinedInfo = new InnerForceRefinedInfo();
		innerForceRefinedInfo.InstanceId = p1.InstanceId;
		innerForceRefinedInfo.TempStageConfId = p1.TempStageConfId;
		innerForceRefinedInfo.TotalCount = p1.TotalCount;
		innerForceRefinedInfo.CurrCount = p1.CurrCount;
		foreach (ProInnerForceRefinedUnitInfo unitInfo in p1.UnitInfos)
		{
			innerForceRefinedInfo.UnitInfos.Add(_0024HYb(unitInfo));
		}
		foreach (KeyValuePair<int, int> item in p1.TotalPropertiesSnap)
		{
			innerForceRefinedInfo.TotalPropertiesSnap.Add((PropertiesId)item.Key, item.Value);
		}
		innerForceRefinedInfo.PointSnap = p1.PointSnap;
		return innerForceRefinedInfo;
	}

	public static ProCharacterInnerForceInfo _0024jYb(CharacterInnerForceInfo p1)
	{
		ProCharacterInnerForceInfo proCharacterInnerForceInfo = new ProCharacterInnerForceInfo();
		foreach (KeyValuePair<PropertiesId, int> totalProperty in p1.TotalProperties)
		{
			proCharacterInnerForceInfo.TotalProperties.Add(new ProDictionary
			{
				Key = (int)totalProperty.Key,
				Value = totalProperty.Value
			});
		}
		proCharacterInnerForceInfo.ActiveArcaneSkillIds.AddRange(p1.ActiveArcaneSkillIds);
		proCharacterInnerForceInfo.PassiveArcaneSkillIds.AddRange(p1.PassiveArcaneSkillIds);
		proCharacterInnerForceInfo.Point = p1.Point;
		proCharacterInnerForceInfo.RefinedInfo = _0024iYb(p1.RefinedInfo);
		return proCharacterInnerForceInfo;
	}

	public static CharacterInnerForceInfo _0024JYb(ProCharacterInnerForceInfo p1)
	{
		CharacterInnerForceInfo characterInnerForceInfo = new CharacterInnerForceInfo();
		foreach (ProDictionary totalProperty in p1.TotalProperties)
		{
			characterInnerForceInfo.TotalProperties.Add((PropertiesId)totalProperty.Key, totalProperty.Value);
		}
		characterInnerForceInfo.ActiveArcaneSkillIds.AddRange(p1.ActiveArcaneSkillIds);
		characterInnerForceInfo.PassiveArcaneSkillIds.AddRange(p1.PassiveArcaneSkillIds);
		characterInnerForceInfo.Point = p1.Point;
		characterInnerForceInfo.RefinedInfo = _0024IYb(p1.RefinedInfo);
		return characterInnerForceInfo;
	}

	public static ProCharacterExclusiveMaterialExchangeInfo _0024kYb(CharacterExclusiveMaterialExchangeInfo p1)
	{
		return new ProCharacterExclusiveMaterialExchangeInfo
		{
			CharId = p1.CharId,
			InnerPowerMaterialExchangeCount = p1.InnerPowerMaterialExchangeCount,
			DivineWeaponMaterialExchangeCount = p1.DivineWeaponMaterialExchangeCount,
			InnerForceMaterialExchangeCount = p1.InnerForceMaterialExchangeCount,
			ArcaneSkillMaterialExchangeCount = p1.ArcaneSkillMaterialExchangeCount,
			StarCrystalAttackExchangeCount = p1.StarCrystalAttackExchangeCount,
			StarCrystalDefendExchangeCount = p1.StarCrystalDefendExchangeCount,
			StarCrystalHpExchangeCount = p1.StarCrystalHpExchangeCount
		};
	}

	public static CharacterExclusiveMaterialExchangeInfo _0024KYb(ProCharacterExclusiveMaterialExchangeInfo p1)
	{
		return new CharacterExclusiveMaterialExchangeInfo
		{
			CharId = p1.CharId,
			InnerPowerMaterialExchangeCount = p1.InnerPowerMaterialExchangeCount,
			DivineWeaponMaterialExchangeCount = p1.DivineWeaponMaterialExchangeCount,
			InnerForceMaterialExchangeCount = p1.InnerForceMaterialExchangeCount,
			ArcaneSkillMaterialExchangeCount = p1.ArcaneSkillMaterialExchangeCount,
			StarCrystalAttackExchangeCount = p1.StarCrystalAttackExchangeCount,
			StarCrystalDefendExchangeCount = p1.StarCrystalDefendExchangeCount,
			StarCrystalHpExchangeCount = p1.StarCrystalHpExchangeCount
		};
	}

	public static KillEffectInfo _0024lYb(ProKillEffectInfo p1)
	{
		return new KillEffectInfo(p1.KillEffectId)
		{
			KillCount = p1.KillCount,
			SlotCount = p1.SlotCount
		};
	}

	public static ProKillEffectInfo _0024LYb(KillEffectInfo p1)
	{
		return new ProKillEffectInfo
		{
			KillEffectId = p1.KillEffectId,
			KillCount = p1.KillCount,
			SlotCount = p1.SlotCount
		};
	}

	public static CharacterGodDemonRefInfo _0024mYb(ProCharacterGodDemonRefInfo p1)
	{
		CharacterGodDemonRefInfo characterGodDemonRefInfo = new CharacterGodDemonRefInfo();
		if (p1 == null)
		{
			return characterGodDemonRefInfo;
		}
		if (p1.GodDemonAttackLinks != null && p1.GodDemonAttackLinks.Count > 0)
		{
			characterGodDemonRefInfo.GodDemonAttackLinks = new Dictionary<int, CharacterGodDemonSlotInfo>();
			foreach (ProCharacterGodDemonSlotInfo godDemonAttackLink in p1.GodDemonAttackLinks)
			{
				CharacterGodDemonSlotInfo characterGodDemonSlotInfo = _0024nYb(godDemonAttackLink);
				if (characterGodDemonSlotInfo != null)
				{
					characterGodDemonRefInfo.GodDemonAttackLinks.set_Item(characterGodDemonSlotInfo.SlotId, characterGodDemonSlotInfo);
				}
			}
		}
		if (p1.GodDemonDefendLinks != null && p1.GodDemonDefendLinks.Count > 0)
		{
			characterGodDemonRefInfo.GodDemonDefendLinks = new Dictionary<int, CharacterGodDemonSlotInfo>();
			foreach (ProCharacterGodDemonSlotInfo godDemonDefendLink in p1.GodDemonDefendLinks)
			{
				CharacterGodDemonSlotInfo characterGodDemonSlotInfo2 = _0024nYb(godDemonDefendLink);
				if (characterGodDemonSlotInfo2 != null)
				{
					characterGodDemonRefInfo.GodDemonDefendLinks.set_Item(characterGodDemonSlotInfo2.SlotId, characterGodDemonSlotInfo2);
				}
			}
		}
		return characterGodDemonRefInfo;
	}

	public static ProCharacterGodDemonRefInfo _0024MYb(CharacterGodDemonRefInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProCharacterGodDemonRefInfo proCharacterGodDemonRefInfo = new ProCharacterGodDemonRefInfo();
		if (p1.GodDemonAttackLinks != null)
		{
			foreach (KeyValuePair<int, CharacterGodDemonSlotInfo> godDemonAttackLink in p1.GodDemonAttackLinks)
			{
				ProCharacterGodDemonSlotInfo proCharacterGodDemonSlotInfo = _0024NYb(godDemonAttackLink.Value);
				if (proCharacterGodDemonSlotInfo != null)
				{
					proCharacterGodDemonRefInfo.GodDemonAttackLinks.Add(proCharacterGodDemonSlotInfo);
				}
			}
		}
		if (p1.GodDemonDefendLinks != null)
		{
			foreach (KeyValuePair<int, CharacterGodDemonSlotInfo> godDemonDefendLink in p1.GodDemonDefendLinks)
			{
				ProCharacterGodDemonSlotInfo proCharacterGodDemonSlotInfo2 = _0024NYb(godDemonDefendLink.Value);
				if (proCharacterGodDemonSlotInfo2 != null)
				{
					proCharacterGodDemonRefInfo.GodDemonDefendLinks.Add(proCharacterGodDemonSlotInfo2);
				}
			}
		}
		return proCharacterGodDemonRefInfo;
	}

	public static CharacterGodDemonSlotInfo _0024nYb(ProCharacterGodDemonSlotInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new CharacterGodDemonSlotInfo(p1.SlotId)
		{
			JoinCharId = p1.JoinCharId,
			SlotRatioId = p1.SlotRatioId,
			DisplayOrder = p1.DisplayOrder
		};
	}

	public static ProCharacterGodDemonSlotInfo _0024NYb(CharacterGodDemonSlotInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProCharacterGodDemonSlotInfo
		{
			SlotId = p1.SlotId,
			JoinCharId = p1.JoinCharId,
			SlotRatioId = p1.SlotRatioId,
			DisplayOrder = p1.DisplayOrder
		};
	}

	public static ProSelfChasmInfo _0024oYb(SelfChasmInfo p1)
	{
		ProSelfChasmInfo proSelfChasmInfo = new ProSelfChasmInfo();
		proSelfChasmInfo.NodeGetRewards.AddRange(p1.m_nodeGetRewards);
		return proSelfChasmInfo;
	}

	public static SelfChasmInfo _0024OYb(ProSelfChasmInfo p1)
	{
		SelfChasmInfo selfChasmInfo = new SelfChasmInfo();
		selfChasmInfo.m_nodeGetRewards.AddRange(p1.NodeGetRewards);
		return selfChasmInfo;
	}

	public static ProChasmSubmitInfo _0024pYb(ChasmSubmitInfo p1)
	{
		return new ProChasmSubmitInfo
		{
			Name = p1.SubmitPlayerName,
			SubmitItemCount = p1.SubmitItemCount,
			UserId = p1.UserId
		};
	}

	public static ChasmSubmitInfo _0024PYb(ProChasmSubmitInfo p1)
	{
		return new ChasmSubmitInfo
		{
			SubmitItemCount = p1.SubmitItemCount,
			SubmitPlayerName = p1.Name,
			UserId = p1.UserId
		};
	}

	public static ChatReportEntry _0024qYb(ProChatReportEntry p1)
	{
		return new ChatReportEntry
		{
			UserId = p1.UserId,
			ReportItem = p1.ReportItem,
			ReportReason = p1.ReportReason,
			ReportTime = new DateTime(p1.ReportTime)
		};
	}

	public static ProChatReportEntry _0024QYb(ChatReportEntry p1)
	{
		return new ProChatReportEntry
		{
			UserId = p1.UserId,
			ReportItem = p1.ReportItem,
			ReportReason = p1.ReportReason,
			ReportTime = p1.ReportTime.Ticks
		};
	}

	public static ProChatContentText _0024rYb(ChatContentText p1)
	{
		ProChatContentText proChatContentText = new ProChatContentText
		{
			Text = p1.m_text,
			StringId = p1.m_stringId
		};
		foreach (FormatStringParamInfo formatStrParam in p1.m_formatStrParamList)
		{
			proChatContentText.FormatStrParamList.Add(_0024YCB(formatStrParam));
		}
		return proChatContentText;
	}

	public static ChatContentText _0024RYb(ProChatContentText p1)
	{
		ChatContentText chatContentText = new ChatContentText
		{
			m_text = p1.Text,
			m_stringId = p1.StringId
		};
		foreach (ProFormatStringParamInfo formatStrParam in p1.FormatStrParamList)
		{
			chatContentText.m_formatStrParamList.Add(_0024yCB(formatStrParam));
		}
		return chatContentText;
	}

	public static ProChatContentGuildDelegateMission _0024sYb(ChatContentGuildDelegateMission p1)
	{
		return new ProChatContentGuildDelegateMission
		{
			DelegateMissionId = p1.DelegateMissionId
		};
	}

	public static ChatContentGuildDelegateMission _0024SYb(ProChatContentGuildDelegateMission p1)
	{
		return new ChatContentGuildDelegateMission
		{
			DelegateMissionId = p1.DelegateMissionId
		};
	}

	public static ProChatContentGuildHelpDelegateMission _0024tYb(ChatContentGuildHelpDelegateMission p1)
	{
		return new ProChatContentGuildHelpDelegateMission
		{
			DelegateMissionId = p1.DelegateMissionId,
			TargetName = p1.TargetName
		};
	}

	public static ChatContentGuildHelpDelegateMission _0024TYb(ProChatContentGuildHelpDelegateMission p1)
	{
		return new ChatContentGuildHelpDelegateMission
		{
			DelegateMissionId = p1.DelegateMissionId,
			TargetName = p1.TargetName
		};
	}

	public static ProChatContentArenaSharedReport _0024uYb(ChatContentArenaSharedReport p1)
	{
		return new ProChatContentArenaSharedReport
		{
			TargetName = p1.TargetName,
			ReportInstanceId = p1.ReportInstanceId,
			RecordType = (int)p1.RecordType
		};
	}

	public static ChatContentArenaSharedReport _0024UYb(ProChatContentArenaSharedReport p1)
	{
		return new ChatContentArenaSharedReport
		{
			TargetName = p1.TargetName,
			ReportInstanceId = p1.ReportInstanceId,
			RecordType = (BattleRecordType)p1.RecordType
		};
	}

	public static ProChatContentVoiceFile _0024vYb(ChatContentVoiceFile p1)
	{
		return new ProChatContentVoiceFile
		{
			Text = p1.m_text,
			FileUrl = p1.m_fileUrl,
			Duration = p1.m_duration
		};
	}

	public static ChatContentVoiceFile _0024VYb(ProChatContentVoiceFile p1)
	{
		return new ChatContentVoiceFile
		{
			m_text = p1.Text,
			m_fileUrl = p1.FileUrl,
			m_duration = p1.Duration
		};
	}

	public static ProChatContentGuildRecruit _0024wYb(ChatContentGuildRecruit p1)
	{
		return new ProChatContentGuildRecruit
		{
			GuildId = p1.GuildId,
			GuildName = p1.GuildName
		};
	}

	public static ChatContentGuildRecruit _0024WYb(ProChatContentGuildRecruit p1)
	{
		return new ChatContentGuildRecruit
		{
			GuildId = p1.GuildId,
			GuildName = p1.GuildName
		};
	}

	public static ProChatInfo _0024xYb(ChatInfo p1)
	{
		ChatContentType contentType = p1.m_contentType;
		ProChatInfo proChatInfo = new ProChatInfo
		{
			ChatContentType = (int)p1.m_contentType,
			ChatSrcType = (int)p1.m_srcType
		};
		proChatInfo.SendTime = p1.m_sendTime.Ticks;
		if (p1.m_playerInfo != null)
		{
			proChatInfo.ProPlayerInfo = _0024VaB(p1.m_playerInfo);
		}
		proChatInfo.Content = new ProChatCententInfo();
		switch (contentType)
		{
		case ChatContentType.Text:
			proChatInfo.Content.ChatContentText = _0024rYb(p1 as ChatContentText);
			break;
		case ChatContentType.GuildDelegateMission:
			proChatInfo.Content.ChatContentGuildDelegateMission = _0024sYb(p1 as ChatContentGuildDelegateMission);
			break;
		case ChatContentType.GuildHelpDelegateMission:
			proChatInfo.Content.ChatContentGuildHelpDelegateMission = _0024tYb(p1 as ChatContentGuildHelpDelegateMission);
			break;
		case ChatContentType.SharedArenaReport:
			proChatInfo.Content.ChatContentArenaSharedReport = _0024uYb(p1 as ChatContentArenaSharedReport);
			break;
		case ChatContentType.VoiceFile:
			proChatInfo.Content.ChatContentVoiceFile = _0024vYb(p1 as ChatContentVoiceFile);
			break;
		case ChatContentType.GuildRecruit:
			proChatInfo.Content.ChatContentGuildRecruit = _0024wYb(p1 as ChatContentGuildRecruit);
			break;
		case ChatContentType.SharedBattleReportCommon:
			proChatInfo.Content.ChatContentSharedBattleReportCommon = new ProChatContentSharedBattleReportCommon
			{
				Report = _0024jBB((p1 as ChatContentSharedBattleReportCommon).Report)
			};
			break;
		}
		return proChatInfo;
	}

	public static ChatInfo _0024XYb(ProChatInfo p1)
	{
		ChatContentType chatContentType = (ChatContentType)p1.ChatContentType;
		ChatInfo chatInfo = null;
		switch (chatContentType)
		{
		case ChatContentType.Text:
			chatInfo = _0024RYb(p1.Content.ChatContentText);
			break;
		case ChatContentType.GuildDelegateMission:
			chatInfo = _0024SYb(p1.Content.ChatContentGuildDelegateMission);
			break;
		case ChatContentType.GuildHelpDelegateMission:
			chatInfo = _0024TYb(p1.Content.ChatContentGuildHelpDelegateMission);
			break;
		case ChatContentType.SharedArenaReport:
			chatInfo = _0024UYb(p1.Content.ChatContentArenaSharedReport);
			break;
		case ChatContentType.VoiceFile:
			chatInfo = _0024VYb(p1.Content.ChatContentVoiceFile);
			break;
		case ChatContentType.GuildRecruit:
			chatInfo = _0024WYb(p1.Content.ChatContentGuildRecruit);
			break;
		case ChatContentType.SharedBattleReportCommon:
			chatInfo = new ChatContentSharedBattleReportCommon
			{
				Report = _0024IBB(p1.Content.ChatContentSharedBattleReportCommon.Report)
			};
			break;
		}
		if (chatInfo != null)
		{
			chatInfo.m_contentType = chatContentType;
			chatInfo.m_srcType = (ChatSrcType)p1.ChatSrcType;
			chatInfo.m_sendTime = new DateTime(p1.SendTime);
			if (p1.ProPlayerInfo != null)
			{
				chatInfo.m_playerInfo = _0024waB(p1.ProPlayerInfo);
			}
		}
		return chatInfo;
	}

	public static ProClimbTowerEventInfo _0024yYb(ClimbTowerEventInfo p1)
	{
		ProClimbTowerEventInfo proClimbTowerEventInfo = new ProClimbTowerEventInfo();
		proClimbTowerEventInfo.EventId = p1.EventId;
		proClimbTowerEventInfo.IsEventCompleted = p1.IsCompleted;
		proClimbTowerEventInfo.TreasureCardDropCards.AddRange(p1.TreasureCardDropCards);
		proClimbTowerEventInfo.TreasureCardStoreItems.AddRange(p1.TreasureCardStoreItems);
		proClimbTowerEventInfo.TreasureCardStoreItemsForSale.AddRange(p1.TreasureCardStoreItemsForSale);
		return proClimbTowerEventInfo;
	}

	public static ClimbTowerEventInfo _0024YYb(ProClimbTowerEventInfo p1)
	{
		ClimbTowerEventInfo climbTowerEventInfo = new ClimbTowerEventInfo();
		climbTowerEventInfo.EventId = p1.EventId;
		climbTowerEventInfo.IsCompleted = p1.IsEventCompleted;
		climbTowerEventInfo.TreasureCardDropCards.AddRange(p1.TreasureCardDropCards);
		climbTowerEventInfo.TreasureCardStoreItems.AddRange(p1.TreasureCardStoreItems);
		climbTowerEventInfo.TreasureCardStoreItemsForSale.AddRange(p1.TreasureCardStoreItemsForSale);
		return climbTowerEventInfo;
	}

	public static ProClimbTowerWayPointInitInfo _0024zYb(ClimbTowerWayPointInitInfo p1)
	{
		return new ProClimbTowerWayPointInitInfo
		{
			WayPointId = p1.WayPointId,
			InitEventId = p1.InitEventId
		};
	}

	public static ClimbTowerWayPointInitInfo _0024ZYb(ProClimbTowerWayPointInitInfo p1)
	{
		return new ClimbTowerWayPointInitInfo
		{
			WayPointId = p1.WayPointId,
			InitEventId = p1.InitEventId
		};
	}

	public static ProClimbTowerTreasureCardInfo _0024azb(ClimbTowerTreasureCardInfo p1)
	{
		return new ProClimbTowerTreasureCardInfo
		{
			TreasureId = p1.TreasureId,
			TreasureCount = p1.TreasureCount
		};
	}

	public static ClimbTowerTreasureCardInfo _0024Azb(ProClimbTowerTreasureCardInfo p1)
	{
		return new ClimbTowerTreasureCardInfo
		{
			TreasureId = p1.TreasureId,
			TreasureCount = p1.TreasureCount
		};
	}

	public static ProClimbTowerSingleGameInfo _0024bzb(ClimbTowerSingleGameInfo p1)
	{
		ProClimbTowerSingleGameInfo proClimbTowerSingleGameInfo = new ProClimbTowerSingleGameInfo
		{
			TowerId = p1.TowerId
		};
		proClimbTowerSingleGameInfo.Difficulty = p1.Difficulty;
		proClimbTowerSingleGameInfo.CurrWayPointId = p1.CurrWayPointId;
		proClimbTowerSingleGameInfo.DeadCharIds.AddRange(p1.DeadCharIds);
		proClimbTowerSingleGameInfo.FormationCharIds.AddRange(p1.FormationCharIds);
		proClimbTowerSingleGameInfo.CompletedEventIds.AddRange(p1.CompletedEventIds);
		foreach (KeyValuePair<CurrencyType, int> currency in p1.Currencies)
		{
			proClimbTowerSingleGameInfo.Currencies.Add((int)currency.Key, currency.Value);
		}
		foreach (KeyValuePair<int, int> displayItem in p1.DisplayItems)
		{
			proClimbTowerSingleGameInfo.DisplayItems.Add(displayItem.Key, displayItem.Value);
		}
		foreach (ClimbTowerTreasureCardInfo treasureCardInfo in p1.TreasureCardInfos)
		{
			proClimbTowerSingleGameInfo.TreasureCardInfos.Add(_0024azb(treasureCardInfo));
		}
		proClimbTowerSingleGameInfo.WayPointRoute.AddRange(p1.WayPointRoute);
		foreach (ClimbTowerWayPointInitInfo nextFloorWayPointInitInfo in p1.NextFloorWayPointInitInfos)
		{
			proClimbTowerSingleGameInfo.NextFloorWayPointInitInfos.Add(_0024zYb(nextFloorWayPointInitInfo));
		}
		if (p1.CurrEventInfo != null)
		{
			proClimbTowerSingleGameInfo.CurrEventInfo = _0024yYb(p1.CurrEventInfo);
		}
		proClimbTowerSingleGameInfo.BattleCount = p1.BattleCount;
		proClimbTowerSingleGameInfo.UsedLimitators.AddRange(p1.UsedLimitators);
		proClimbTowerSingleGameInfo.TreasureCardDropRefreshCount = p1.TreasureCardDropRefreshCount;
		return proClimbTowerSingleGameInfo;
	}

	public static ClimbTowerSingleGameInfo _0024Bzb(ProClimbTowerSingleGameInfo p1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = new ClimbTowerSingleGameInfo
		{
			TowerId = p1.TowerId
		};
		climbTowerSingleGameInfo.Difficulty = p1.Difficulty;
		climbTowerSingleGameInfo.CurrWayPointId = p1.CurrWayPointId;
		climbTowerSingleGameInfo.DeadCharIds.AddRange(p1.DeadCharIds);
		climbTowerSingleGameInfo.FormationCharIds.AddRange(p1.FormationCharIds);
		climbTowerSingleGameInfo.CompletedEventIds.AddRange(p1.CompletedEventIds);
		foreach (KeyValuePair<int, int> currency in p1.Currencies)
		{
			climbTowerSingleGameInfo.Currencies.Add((CurrencyType)currency.Key, currency.Value);
		}
		foreach (KeyValuePair<int, int> displayItem in p1.DisplayItems)
		{
			climbTowerSingleGameInfo.DisplayItems.Add(displayItem.Key, displayItem.Value);
		}
		foreach (ProClimbTowerTreasureCardInfo treasureCardInfo in p1.TreasureCardInfos)
		{
			climbTowerSingleGameInfo.TreasureCardInfos.Add(_0024Azb(treasureCardInfo));
		}
		climbTowerSingleGameInfo.WayPointRoute.AddRange(p1.WayPointRoute);
		foreach (ProClimbTowerWayPointInitInfo nextFloorWayPointInitInfo in p1.NextFloorWayPointInitInfos)
		{
			climbTowerSingleGameInfo.NextFloorWayPointInitInfos.Add(_0024ZYb(nextFloorWayPointInitInfo));
		}
		if (p1.CurrEventInfo != null)
		{
			climbTowerSingleGameInfo.CurrEventInfo = _0024YYb(p1.CurrEventInfo);
		}
		climbTowerSingleGameInfo.BattleCount = p1.BattleCount;
		climbTowerSingleGameInfo.UsedLimitators.AddRange(p1.UsedLimitators);
		climbTowerSingleGameInfo.TreasureCardDropRefreshCount = p1.TreasureCardDropRefreshCount;
		return climbTowerSingleGameInfo;
	}

	public static ProClimbTowerBattleEventParam _0024czb(ClimbTowerBattleEventParam p1)
	{
		ProClimbTowerBattleEventParam proClimbTowerBattleEventParam = new ProClimbTowerBattleEventParam();
		if (p1.BattleReport != null)
		{
			proClimbTowerBattleEventParam.BattleReport = _0024KWb(p1.BattleReport);
		}
		if (p1.StatisticsInfo != null)
		{
			proClimbTowerBattleEventParam.StatisticsInfo = _0024Pxb(p1.StatisticsInfo);
		}
		return proClimbTowerBattleEventParam;
	}

	public static ClimbTowerBattleEventParam _0024Czb(ProClimbTowerBattleEventParam p1)
	{
		ClimbTowerBattleEventParam climbTowerBattleEventParam = new ClimbTowerBattleEventParam();
		if (p1.BattleReport != null)
		{
			climbTowerBattleEventParam.BattleReport = _0024kWb(p1.BattleReport);
		}
		if (p1.StatisticsInfo != null)
		{
			climbTowerBattleEventParam.StatisticsInfo = _0024pxb(p1.StatisticsInfo);
		}
		return climbTowerBattleEventParam;
	}

	public static ProClimbTowerTreasureCardDropEventParam _0024dzb(ClimbTowerTreasureCardDropEventParam p1)
	{
		return new ProClimbTowerTreasureCardDropEventParam
		{
			TreasureCardId = p1.TreasureCardId
		};
	}

	public static ClimbTowerTreasureCardDropEventParam _0024Dzb(ProClimbTowerTreasureCardDropEventParam p1)
	{
		return new ClimbTowerTreasureCardDropEventParam
		{
			TreasureCardId = p1.TreasureCardId
		};
	}

	public static ProClimbTowerChooseEventParam _0024ezb(ClimbTowerChooseEventParam p1)
	{
		return new ProClimbTowerChooseEventParam
		{
			OptionIndex = p1.OptionIndex
		};
	}

	public static ClimbTowerBattleEventResult _0024Ezb(ProClimbTowerBattleEventResult p1)
	{
		ClimbTowerBattleEventResult climbTowerBattleEventResult = new ClimbTowerBattleEventResult();
		climbTowerBattleEventResult.IsWin = p1.IsWin;
		climbTowerBattleEventResult.CompletedRewards.AddRange(_0024Zwb(p1.CompletedRewards));
		return climbTowerBattleEventResult;
	}

	public static ProClimbTowerBattleEventResult _0024fzb(ClimbTowerBattleEventResult p1)
	{
		ProClimbTowerBattleEventResult proClimbTowerBattleEventResult = new ProClimbTowerBattleEventResult();
		proClimbTowerBattleEventResult.IsWin = p1.IsWin;
		proClimbTowerBattleEventResult.CompletedRewards.AddRange(_0024aWb(p1.CompletedRewards));
		return proClimbTowerBattleEventResult;
	}

	public static ClimbTowerChooseEventParam _0024Fzb(ProClimbTowerChooseEventParam p1)
	{
		return new ClimbTowerChooseEventParam
		{
			OptionIndex = p1.OptionIndex
		};
	}

	public static ProClimbTowerChooseEventResult _0024gzb(ClimbTowerChooseEventResult p1)
	{
		return new ProClimbTowerChooseEventResult
		{
			OptionIndex = p1.OptionIndex,
			ReviveCharId = p1.ReviveCharId
		};
	}

	public static ClimbTowerChooseEventResult _0024Gzb(ProClimbTowerChooseEventResult p1)
	{
		return new ClimbTowerChooseEventResult
		{
			OptionIndex = p1.OptionIndex,
			ReviveCharId = p1.ReviveCharId
		};
	}

	public static ProClimbTowerTreaureBoxEventResult _0024hzb(ClimbTowerTreaureBoxEventResult p1)
	{
		ProClimbTowerTreaureBoxEventResult proClimbTowerTreaureBoxEventResult = new ProClimbTowerTreaureBoxEventResult();
		proClimbTowerTreaureBoxEventResult.CompletedRewards.AddRange(_0024aWb(p1.CompletedRewards));
		return proClimbTowerTreaureBoxEventResult;
	}

	public static ClimbTowerTreaureBoxEventResult _0024Hzb(ProClimbTowerTreaureBoxEventResult p1)
	{
		ClimbTowerTreaureBoxEventResult climbTowerTreaureBoxEventResult = new ClimbTowerTreaureBoxEventResult();
		climbTowerTreaureBoxEventResult.CompletedRewards.AddRange(_0024Zwb(p1.CompletedRewards));
		return climbTowerTreaureBoxEventResult;
	}

	public static ProClimbTowerTreasureCardDropEventResult _0024izb(ClimbTowerTreasureCardDropEventResult p1)
	{
		return new ProClimbTowerTreasureCardDropEventResult
		{
			TreasureCardId = p1.TreasureCardId
		};
	}

	public static ClimbTowerTreasureCardDropEventResult _0024Izb(ProClimbTowerTreasureCardDropEventResult p1)
	{
		return new ClimbTowerTreasureCardDropEventResult
		{
			TreasureCardId = p1.TreasureCardId
		};
	}

	public static ProClimbTowerGlobalGameInfo _0024jzb(ClimbTowerGlobalGameInfo p1)
	{
		ProClimbTowerGlobalGameInfo proClimbTowerGlobalGameInfo = new ProClimbTowerGlobalGameInfo
		{
			TowerId = p1.TowerId,
			UnlockedDifficulty = p1.UnlockedDifficulty,
			DailyChallengeCount = p1.DailyChallengeCount,
			FinishCount = p1.FinishCount
		};
		foreach (KeyValuePair<int, int> item in p1.EventCompletedCountRecord)
		{
			proClimbTowerGlobalGameInfo.EventCompletedCountRecord.Add(item.Key, item.Value);
		}
		return proClimbTowerGlobalGameInfo;
	}

	public static ClimbTowerGlobalGameInfo _0024Jzb(ProClimbTowerGlobalGameInfo p1)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = new ClimbTowerGlobalGameInfo
		{
			TowerId = p1.TowerId,
			UnlockedDifficulty = p1.UnlockedDifficulty,
			DailyChallengeCount = p1.DailyChallengeCount,
			FinishCount = p1.FinishCount
		};
		foreach (KeyValuePair<int, int> item in p1.EventCompletedCountRecord)
		{
			climbTowerGlobalGameInfo.EventCompletedCountRecord.Add(item.Key, item.Value);
		}
		return climbTowerGlobalGameInfo;
	}

	public static ProClimbTowerTalentInfo _0024kzb(ClimbTowerTalentInfo p1)
	{
		ProClimbTowerTalentInfo proClimbTowerTalentInfo = new ProClimbTowerTalentInfo();
		proClimbTowerTalentInfo.TalentPoints = p1.TalentPoints;
		proClimbTowerTalentInfo.UsedTalentPoints = p1.UsedTalentPoints;
		proClimbTowerTalentInfo.UnlockedIds.AddRange(p1.UnlockedIds);
		return proClimbTowerTalentInfo;
	}

	public static ClimbTowerTalentInfo _0024Kzb(ProClimbTowerTalentInfo p1)
	{
		ClimbTowerTalentInfo climbTowerTalentInfo = new ClimbTowerTalentInfo
		{
			TalentPoints = p1.TalentPoints,
			UsedTalentPoints = p1.UsedTalentPoints
		};
		foreach (int unlockedId in p1.UnlockedIds)
		{
			climbTowerTalentInfo.UnlockedIds.Add(unlockedId);
		}
		return climbTowerTalentInfo;
	}

	public static CliqueChallengeEventInfo _0024lzb(ProCliqueChallengeEventInfo p1)
	{
		CliqueChallengeEventInfo cliqueChallengeEventInfo = new CliqueChallengeEventInfo();
		cliqueChallengeEventInfo.CliqueType = (CliqueChallengeCliqueType)p1.CliqueType;
		cliqueChallengeEventInfo.LevelId = p1.LevelId;
		cliqueChallengeEventInfo.IsComplete = p1.IsComplete;
		if (p1.CharIds != null)
		{
			cliqueChallengeEventInfo.CharIds.AddRange(p1.CharIds);
		}
		return cliqueChallengeEventInfo;
	}

	public static ProCliqueChallengeEventInfo _0024Lzb(CliqueChallengeEventInfo p1)
	{
		ProCliqueChallengeEventInfo proCliqueChallengeEventInfo = new ProCliqueChallengeEventInfo();
		proCliqueChallengeEventInfo.CliqueType = (int)p1.CliqueType;
		proCliqueChallengeEventInfo.LevelId = p1.LevelId;
		proCliqueChallengeEventInfo.IsComplete = p1.IsComplete;
		proCliqueChallengeEventInfo.CharIds.AddRange(p1.CharIds);
		return proCliqueChallengeEventInfo;
	}

	public static CliqueChallengeLevelInfo _0024mzb(ProCliqueChallengeLevelInfo p1)
	{
		if (p1 == null)
		{
			DebugUtility._0024WDb("ProCliqueChallengeLevelInfo is null");
			return null;
		}
		CliqueChallengeLevelInfo cliqueChallengeLevelInfo = new CliqueChallengeLevelInfo
		{
			Id = p1.Id,
			RoundNum = p1.RoundCount
		};
		foreach (ProCharSimpleInfo charInfo in p1.CharInfos)
		{
			cliqueChallengeLevelInfo.UsedCharSimpleInfos.Add(_0024vyb(charInfo));
		}
		return cliqueChallengeLevelInfo;
	}

	public static CliqueChallengeScoreInfoSummary _0024Mzb(ProCliqueChallengeScoreInfoSummary p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new CliqueChallengeScoreInfoSummary
		{
			HighestPassLevelId = p1.LastPassLevelId,
			AccumulateRoundCount = p1.AccumulateRoundCount
		};
	}

	public static CliqueChallengeScoreInfoFacade _0024nzb(ProCliqueChallengeScoreInfoFacade p1)
	{
		if (p1.SummaryScoreInfo.LastPassLevelId == 0)
		{
			return null;
		}
		CliqueChallengeScoreInfoFacade cliqueChallengeScoreInfoFacade = new CliqueChallengeScoreInfoFacade();
		cliqueChallengeScoreInfoFacade.Summary = _0024Mzb(p1.SummaryScoreInfo);
		foreach (ProCliqueChallengeLevelInfo levelInfo in p1.LevelInfos)
		{
			cliqueChallengeScoreInfoFacade.ChallengeHighestScoreLevelInfos.Add(_0024mzb(levelInfo));
		}
		return cliqueChallengeScoreInfoFacade;
	}

	public static ProCliqueChallengeScoreInfoSummary _0024Nzb(CliqueChallengeScoreInfoSummary p1)
	{
		if (p1 == null)
		{
			DebugUtility._0024WDb("CliqueChallengeScoreInfoSummary is null");
			return null;
		}
		return new ProCliqueChallengeScoreInfoSummary
		{
			LastPassLevelId = p1.HighestPassLevelId,
			AccumulateRoundCount = p1.AccumulateRoundCount
		};
	}

	public static ProCliqueChallengeLevelInfo _0024ozb(CliqueChallengeLevelInfo p1)
	{
		if (p1 == null)
		{
			DebugUtility._0024WDb("CliqueChallengeLevelInfo is null");
			return null;
		}
		ProCliqueChallengeLevelInfo proCliqueChallengeLevelInfo = new ProCliqueChallengeLevelInfo
		{
			Id = p1.Id,
			RoundCount = p1.RoundNum
		};
		foreach (CharSimpleInfo usedCharSimpleInfo in p1.UsedCharSimpleInfos)
		{
			proCliqueChallengeLevelInfo.CharInfos.Add(_0024Vyb(usedCharSimpleInfo));
		}
		return proCliqueChallengeLevelInfo;
	}

	public static ProCliqueChallengeScoreInfoFacade _0024Ozb(CliqueChallengeScoreInfoFacade p1)
	{
		if (p1 == null)
		{
			DebugUtility._0024WDb("CliqueChallengeScoreInfoFacade is null");
			return null;
		}
		ProCliqueChallengeScoreInfoFacade proCliqueChallengeScoreInfoFacade = new ProCliqueChallengeScoreInfoFacade
		{
			SummaryScoreInfo = _0024Nzb(p1.Summary)
		};
		foreach (CliqueChallengeLevelInfo challengeHighestScoreLevelInfo in p1.ChallengeHighestScoreLevelInfos)
		{
			proCliqueChallengeScoreInfoFacade.LevelInfos.Add(_0024ozb(challengeHighestScoreLevelInfo));
		}
		return proCliqueChallengeScoreInfoFacade;
	}

	public static ProCliqueChallengeEntryInfo _0024pzb(CliqueChallengeEntryInfo p1)
	{
		ProCliqueChallengeEntryInfo proCliqueChallengeEntryInfo = new ProCliqueChallengeEntryInfo();
		if (p1 == null)
		{
			DebugUtility._0024WDb("CliqueChallengeEntryInfo is null");
			return proCliqueChallengeEntryInfo;
		}
		proCliqueChallengeEntryInfo.Id = p1.Id;
		proCliqueChallengeEntryInfo.BestResult = _0024Ozb(p1.BestResult);
		proCliqueChallengeEntryInfo.EnergyBestResult = _0024Ozb(p1.EnergyBestResult);
		List<ProCliqueChallengeLevelInfo> list = new List<ProCliqueChallengeLevelInfo>();
		foreach (KeyValuePair<int, CliqueChallengeLevelInfo> levelInfo in p1.LevelInfos)
		{
			list.Add(new ProCliqueChallengeLevelInfo
			{
				Id = levelInfo.Value.Id,
				RoundCount = levelInfo.Value.RoundNum
			});
		}
		proCliqueChallengeEntryInfo.LevelInfos.AddRange(list);
		return proCliqueChallengeEntryInfo;
	}

	public static CliqueChallengeEntryInfo _0024Pzb(ProCliqueChallengeEntryInfo p1)
	{
		if (p1 == null)
		{
			DebugUtility._0024WDb("ProCliqueChallengeEntryInfo is null");
			return null;
		}
		CliqueChallengeEntryInfo cliqueChallengeEntryInfo = new CliqueChallengeEntryInfo
		{
			Id = p1.Id,
			BestResult = _0024nzb(p1.BestResult),
			EnergyBestResult = _0024nzb(p1.EnergyBestResult)
		};
		foreach (ProCliqueChallengeLevelInfo levelInfo in p1.LevelInfos)
		{
			cliqueChallengeEntryInfo.LevelInfos.set_Item(levelInfo.Id, _0024mzb(levelInfo));
		}
		return cliqueChallengeEntryInfo;
	}

	public static CliqueChallengeSparringMatchInfo _0024qzb(ProCliqueChallengeSparringMatchInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		CliqueChallengeSparringMatchInfo cliqueChallengeSparringMatchInfo = new CliqueChallengeSparringMatchInfo();
		cliqueChallengeSparringMatchInfo.RacingRewardIndex = p1.RacingRewardIndex;
		cliqueChallengeSparringMatchInfo.RacingPassTime = new DateTime(p1.RacingPassTime);
		foreach (KeyValuePair<int, int> item in p1.RacingFastPassInfo)
		{
			cliqueChallengeSparringMatchInfo.RacingFastPassInfo.set_Item(item.Key, item.Value);
		}
		return cliqueChallengeSparringMatchInfo;
	}

	public static ProCliqueChallengeSparringMatchInfo _0024Qzb(CliqueChallengeSparringMatchInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProCliqueChallengeSparringMatchInfo proCliqueChallengeSparringMatchInfo = new ProCliqueChallengeSparringMatchInfo();
		proCliqueChallengeSparringMatchInfo.RacingRewardIndex = p1.RacingRewardIndex;
		proCliqueChallengeSparringMatchInfo.RacingPassTime = p1.RacingPassTime.Ticks;
		foreach (KeyValuePair<int, int> item in p1.RacingFastPassInfo)
		{
			proCliqueChallengeSparringMatchInfo.RacingFastPassInfo.set_Item(item.Key, item.Value);
		}
		return proCliqueChallengeSparringMatchInfo;
	}

	public static CliqueChallengeSMatchChallengeInfo _0024rzb(ProCliqueChallengeSMatchChallengeInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		CliqueChallengeSMatchChallengeInfo cliqueChallengeSMatchChallengeInfo = new CliqueChallengeSMatchChallengeInfo();
		foreach (KeyValuePair<int, int> challengeReward in p1.ChallengeRewards)
		{
			cliqueChallengeSMatchChallengeInfo.ChallengeRewards.set_Item(challengeReward.Key, challengeReward.Value);
		}
		return cliqueChallengeSMatchChallengeInfo;
	}

	public static ProCliqueChallengeSMatchChallengeInfo _0024Rzb(CliqueChallengeSMatchChallengeInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProCliqueChallengeSMatchChallengeInfo proCliqueChallengeSMatchChallengeInfo = new ProCliqueChallengeSMatchChallengeInfo();
		foreach (KeyValuePair<int, int> challengeReward in p1.ChallengeRewards)
		{
			proCliqueChallengeSMatchChallengeInfo.ChallengeRewards.set_Item(challengeReward.Key, challengeReward.Value);
		}
		return proCliqueChallengeSMatchChallengeInfo;
	}

	public static ProCliqueChallengeCollectLimitOpenInfo _0024szb(CliqueChallengeCollectLimitOpenInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProCliqueChallengeCollectLimitOpenInfo
		{
			CliqueType = (int)p1.CliqueType,
			StartDate = p1.StartDate.Ticks,
			EndDate = p1.EndDate.Ticks,
			Source = p1.Source
		};
	}

	public static CliqueChallengeCollectLimitOpenInfo _0024Szb(ProCliqueChallengeCollectLimitOpenInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new CliqueChallengeCollectLimitOpenInfo((CliqueChallengeCliqueType)p1.CliqueType, new DateTime(p1.StartDate), new DateTime(p1.EndDate), p1.Source);
	}

	public static CliqueMissionInfo _0024tzb(ProCliqueMissionInfo p1)
	{
		return new CliqueMissionInfo(p1.Id, (CliqueMissionState)p1.State);
	}

	public static ProCliqueMissionInfo _0024Tzb(CliqueMissionInfo p1)
	{
		return new ProCliqueMissionInfo
		{
			Id = p1.Id,
			State = (int)p1.State
		};
	}

	public static ProCloudGalleryEntryInfo _0024uzb(CloudGalleryEntryInfo p1)
	{
		ProCloudGalleryEntryInfo proCloudGalleryEntryInfo = new ProCloudGalleryEntryInfo();
		proCloudGalleryEntryInfo.EntryId = p1.EntryId;
		proCloudGalleryEntryInfo.DifficultyId = p1.DifficultyId;
		foreach (CloudGalleryLevelInfo levelInfo in p1.LevelInfoList)
		{
			ProCloudGalleryLevelInfo item = _0024vzb(levelInfo);
			proCloudGalleryEntryInfo.LevelInfoList.Add(item);
		}
		proCloudGalleryEntryInfo.CompletedDifficultyIdList.AddRange(p1.CompletedDifficultyIdList);
		proCloudGalleryEntryInfo.ClaimedTopScoreRewardId = p1.ClaimedTopScoreRewardId;
		proCloudGalleryEntryInfo.TotalScore = p1.TotalScore;
		return proCloudGalleryEntryInfo;
	}

	public static CloudGalleryEntryInfo _0024Uzb(ProCloudGalleryEntryInfo p1)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = new CloudGalleryEntryInfo(p1.EntryId);
		cloudGalleryEntryInfo.DifficultyId = p1.DifficultyId;
		foreach (ProCloudGalleryLevelInfo levelInfo in p1.LevelInfoList)
		{
			CloudGalleryLevelInfo item = _0024Vzb(levelInfo);
			cloudGalleryEntryInfo.LevelInfoList.Add(item);
		}
		cloudGalleryEntryInfo.CompletedDifficultyIdList.AddRange(p1.CompletedDifficultyIdList);
		cloudGalleryEntryInfo.ClaimedTopScoreRewardId = p1.ClaimedTopScoreRewardId;
		cloudGalleryEntryInfo.TotalScore = p1.TotalScore;
		return cloudGalleryEntryInfo;
	}

	public static ProCloudGalleryLevelInfo _0024vzb(CloudGalleryLevelInfo p1)
	{
		ProCloudGalleryLevelInfo proCloudGalleryLevelInfo = new ProCloudGalleryLevelInfo();
		proCloudGalleryLevelInfo.LevelId = p1.LevelId;
		proCloudGalleryLevelInfo.ObtainedScore = p1.ObtainedScore;
		proCloudGalleryLevelInfo.CompleteCharIdList.AddRange(p1.CompleteCharIdList);
		return proCloudGalleryLevelInfo;
	}

	public static CloudGalleryLevelInfo _0024Vzb(ProCloudGalleryLevelInfo p1)
	{
		CloudGalleryLevelInfo cloudGalleryLevelInfo = new CloudGalleryLevelInfo(p1.LevelId);
		cloudGalleryLevelInfo.ObtainedScore = p1.ObtainedScore;
		cloudGalleryLevelInfo.CompleteCharIdList.AddRange(p1.CompleteCharIdList);
		return cloudGalleryLevelInfo;
	}

	public static CharCommentEntry _0024wzb(ProCharCommentEntry p1)
	{
		return new CharCommentEntry
		{
			InstanceId = p1.InstanceId,
			Content = p1.Content,
			UserId = p1.UserId,
			Name = p1.Name,
			Level = p1.Level,
			LikeNums = p1.LikeNums,
			CommentTime = new DateTime(p1.CommentTime)
		};
	}

	public static ProCharCommentEntry _0024Wzb(CharCommentEntry p1)
	{
		return new ProCharCommentEntry
		{
			InstanceId = p1.InstanceId,
			Content = p1.Content,
			UserId = p1.UserId,
			Name = p1.Name,
			Level = p1.Level,
			LikeNums = p1.LikeNums,
			CommentTime = p1.CommentTime.Ticks
		};
	}

	public static ProDictionary _0024xzb(KeyValuePair<int, int> p1)
	{
		return new ProDictionary
		{
			Key = p1.Key,
			Value = p1.Value
		};
	}

	public static ProInt2BoolPair _0024Xzb(KeyValuePair<int, bool> p1)
	{
		return new ProInt2BoolPair
		{
			Key = p1.Key,
			Value = p1.Value
		};
	}

	public static ProInt32List _0024yzb(List<int> p1)
	{
		ProInt32List proInt32List = new ProInt32List();
		proInt32List.Values.AddRange(p1);
		return proInt32List;
	}

	public static List<int> _0024Yzb(ProInt32List p1)
	{
		List<int> list = new List<int>();
		list.AddRange(p1.Values);
		return list;
	}

	public static PlayerSimpleInfo _0024zzb(ProPlayerSimplestInfo p1)
	{
		return new PlayerSimpleInfo
		{
			UserId = p1.UserId,
			Name = p1.PlayerName,
			Level = p1.PlayerLevel,
			HeadIcon = p1.HeadIcon,
			EquipTitle = p1.EquipTitleId,
			BattleShowIcon = p1.BattleShowIcon
		};
	}

	public static void _0024Zzb(ProPlayerSimplestInfo p1, PlayerSimpleInfo p2)
	{
		p2.UserId = p1.UserId;
		p2.Name = p1.PlayerName;
		p2.Level = p1.PlayerLevel;
		p2.HeadIcon = p1.HeadIcon;
		p2.EquipTitle = p1.EquipTitleId;
		p2.BattleShowIcon = p1.BattleShowIcon;
	}

	public static ProPlayerSimplestInfo _0024aZb(PlayerSimpleInfo p1)
	{
		return new ProPlayerSimplestInfo
		{
			UserId = p1.UserId,
			PlayerName = p1.Name,
			PlayerLevel = p1.Level,
			HeadIcon = p1.HeadIcon,
			EquipTitleId = p1.EquipTitle,
			BattleShowIcon = p1.BattleShowIcon
		};
	}

	public static AddCurrencyRule _0024AZb(ProAddCurrencyRule p1)
	{
		return new AddCurrencyRule
		{
			Currency = (CurrencyType)p1.Currency,
			CanExceedDailyLimit = p1.CanExceedDailyLimit
		};
	}

	public static ProAddCurrencyRule _0024bZb(AddCurrencyRule p1)
	{
		return new ProAddCurrencyRule
		{
			Currency = (int)p1.Currency,
			CanExceedDailyLimit = p1.CanExceedDailyLimit
		};
	}

	public static FriendAidRewardInfo _0024BZb(ProFriendAidRewardInfo p1)
	{
		return new FriendAidRewardInfo
		{
			Reputation = p1.Reputation,
			FriendUserId = p1.FriendUserId,
			FriendUserName = p1.FriendUserName,
			IsFriend = p1.IsFriend,
			CharId = p1.CharId,
			CharLevel = p1.CharLevel,
			HeadIcon = p1.HeadIcon
		};
	}

	public static ProFriendAidRewardInfo _0024cZb(FriendAidRewardInfo p1)
	{
		return new ProFriendAidRewardInfo
		{
			Reputation = p1.Reputation,
			FriendUserId = p1.FriendUserId,
			FriendUserName = p1.FriendUserName,
			IsFriend = p1.IsFriend,
			CharId = p1.CharId,
			CharLevel = p1.CharLevel,
			HeadIcon = p1.HeadIcon
		};
	}

	public static Dictionary<int, int> _0024CZb(MapField<int, int> p1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> item in p1)
		{
			dictionary.Add(item.Key, item.Value);
		}
		return dictionary;
	}

	public static CustomizedCharacterInfo _0024dZb(ProCustomizedCharacterInfo p1)
	{
		CustomizedCharacterInfo customizedCharacterInfo = new CustomizedCharacterInfo
		{
			CharId = p1.CharId
		};
		if (p1.SelectedActiveSkillIds.Count > 0)
		{
			customizedCharacterInfo.SelectedActiveSkillIds.AddRange(p1.SelectedActiveSkillIds);
		}
		if (p1.SelectedPassiveSkillIds.Count > 0)
		{
			customizedCharacterInfo.SelectedPassiveSkillIds.AddRange(p1.SelectedPassiveSkillIds);
		}
		for (int i = 0; i < customizedCharacterInfo.SoulStoneInstanceIds.Length; i++)
		{
			if (i < p1.SoulStoneInstanceIds.Count)
			{
				customizedCharacterInfo.SoulStoneInstanceIds[i] = p1.SoulStoneInstanceIds.get_Item(i);
			}
		}
		foreach (ProCustomizedCharacterEquipInfo equipInfo in p1.EquipInfos)
		{
			customizedCharacterInfo.EquipInfos.set_Item((CharacterEquipType)equipInfo.EquipType, equipInfo.ScrollInstanceId);
		}
		return customizedCharacterInfo;
	}

	public static ProCustomizedCharacterInfo _0024DZb(CustomizedCharacterInfo p1)
	{
		ProCustomizedCharacterInfo proCustomizedCharacterInfo = new ProCustomizedCharacterInfo();
		proCustomizedCharacterInfo.CharId = p1.CharId;
		if (p1.SelectedActiveSkillIds.Count > 0)
		{
			proCustomizedCharacterInfo.SelectedActiveSkillIds.AddRange(p1.SelectedActiveSkillIds);
		}
		if (p1.SelectedPassiveSkillIds.Count > 0)
		{
			proCustomizedCharacterInfo.SelectedPassiveSkillIds.AddRange(p1.SelectedPassiveSkillIds);
		}
		proCustomizedCharacterInfo.SoulStoneInstanceIds.AddRange(p1.SoulStoneInstanceIds);
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in p1.EquipInfos)
		{
			ProCustomizedCharacterEquipInfo proCustomizedCharacterEquipInfo = new ProCustomizedCharacterEquipInfo();
			proCustomizedCharacterEquipInfo.EquipType = (int)equipInfo.Key;
			proCustomizedCharacterEquipInfo.ScrollInstanceId = equipInfo.Value;
			proCustomizedCharacterInfo.EquipInfos.Add(proCustomizedCharacterEquipInfo);
		}
		return proCustomizedCharacterInfo;
	}

	private static DanmakuEntry _0024eZb(ProDanmakuEntry p1)
	{
		return new DanmakuEntry
		{
			UserId = p1.UserId,
			Content = p1.Content
		};
	}

	private static ProDanmakuEntry _0024EZb(DanmakuEntry p1)
	{
		return new ProDanmakuEntry
		{
			UserId = p1.UserId,
			Content = p1.Content
		};
	}

	private static TurnDanmaku _0024fZb(ProTurnDanmaku p1)
	{
		TurnDanmaku turnDanmaku = new TurnDanmaku
		{
			Turn = p1.Turn
		};
		foreach (ProDanmakuEntry entry in p1.Entries)
		{
			DanmakuEntry value = _0024eZb(entry);
			turnDanmaku.Entries.AddLast(value);
		}
		return turnDanmaku;
	}

	private static ProTurnDanmaku _0024FZb(TurnDanmaku p1)
	{
		ProTurnDanmaku proTurnDanmaku = new ProTurnDanmaku
		{
			Turn = p1.Turn
		};
		foreach (DanmakuEntry entry in p1.Entries)
		{
			ProDanmakuEntry item = _0024EZb(entry);
			proTurnDanmaku.Entries.Add(item);
		}
		return proTurnDanmaku;
	}

	public static LevelDanmaku _0024gZb(ProLevelDanmaku p1)
	{
		LevelDanmaku levelDanmaku = new LevelDanmaku();
		foreach (ProTurnDanmaku turnDanmaku in p1.TurnDanmakus)
		{
			TurnDanmaku item = _0024fZb(turnDanmaku);
			levelDanmaku.TurnDanmakus.Add(item);
		}
		return levelDanmaku;
	}

	public static ProLevelDanmaku _0024GZb(LevelDanmaku p1)
	{
		ProLevelDanmaku proLevelDanmaku = new ProLevelDanmaku();
		foreach (TurnDanmaku turnDanmaku in p1.TurnDanmakus)
		{
			ProTurnDanmaku item = _0024FZb(turnDanmaku);
			proLevelDanmaku.TurnDanmakus.Add(item);
		}
		return proLevelDanmaku;
	}

	public static PostDanmakuEntry _0024hZb(ProPostDanmakuEntry p1)
	{
		return new PostDanmakuEntry
		{
			Turn = p1.Turn,
			Content = p1.Content
		};
	}

	public static ProPostDanmakuEntry _0024HZb(PostDanmakuEntry p1)
	{
		return new ProPostDanmakuEntry
		{
			Turn = p1.Turn,
			Content = p1.Content
		};
	}

	public static DelegateMissionGuildSharedInfo _0024iZb(ProDelegateMissionGuildSharedInfo p1)
	{
		DelegateMissionGuildSharedInfo delegateMissionGuildSharedInfo = new DelegateMissionGuildSharedInfo();
		delegateMissionGuildSharedInfo.Seq = p1.Seq;
		delegateMissionGuildSharedInfo.NextAskSharedTime = new DateTime(p1.NextAskSharedTime);
		delegateMissionGuildSharedInfo.SharedAssistUsers.AddRange(p1.SharedAssistUsers);
		return delegateMissionGuildSharedInfo;
	}

	public static ProDelegateMissionGuildSharedInfo _0024IZb(DelegateMissionGuildSharedInfo p1)
	{
		ProDelegateMissionGuildSharedInfo proDelegateMissionGuildSharedInfo = new ProDelegateMissionGuildSharedInfo();
		proDelegateMissionGuildSharedInfo.Seq = p1.Seq;
		proDelegateMissionGuildSharedInfo.NextAskSharedTime = p1.NextAskSharedTime.Ticks;
		proDelegateMissionGuildSharedInfo.SharedAssistUsers.AddRange(p1.SharedAssistUsers);
		return proDelegateMissionGuildSharedInfo;
	}

	public static DelegateMissionGuildCooperateInfo _0024jZb(ProDelegateMissionGuildCooperateInfo p1)
	{
		return new DelegateMissionGuildCooperateInfo
		{
			Seq = p1.Seq,
			CooperateAssistName = p1.CooperateAssistName
		};
	}

	public static ProDelegateMissionGuildCooperateInfo _0024JZb(DelegateMissionGuildCooperateInfo p1)
	{
		return new ProDelegateMissionGuildCooperateInfo
		{
			Seq = p1.Seq,
			CooperateAssistName = p1.CooperateAssistName
		};
	}

	public static PendingDelegateMissionInfo _0024kZb(ProPendingDelegateMissionInfo p1)
	{
		PendingDelegateMissionInfo pendingDelegateMissionInfo = new PendingDelegateMissionInfo
		{
			Id = p1.Id,
			ReduceTimeSecond = p1.ReduceTimeSecond
		};
		pendingDelegateMissionInfo.Characters.AddRange(p1.Characters);
		if (p1.GuildSharedInfo != null)
		{
			pendingDelegateMissionInfo.GuildSharedInfo = _0024iZb(p1.GuildSharedInfo);
		}
		return pendingDelegateMissionInfo;
	}

	public static ProPendingDelegateMissionInfo _0024KZb(PendingDelegateMissionInfo p1)
	{
		ProPendingDelegateMissionInfo proPendingDelegateMissionInfo = new ProPendingDelegateMissionInfo
		{
			Id = p1.Id,
			ReduceTimeSecond = p1.ReduceTimeSecond
		};
		proPendingDelegateMissionInfo.Characters.AddRange(p1.Characters);
		if (p1.GuildSharedInfo != null)
		{
			proPendingDelegateMissionInfo.GuildSharedInfo = _0024IZb(p1.GuildSharedInfo);
		}
		return proPendingDelegateMissionInfo;
	}

	public static ProcessingDelegateMissionInfo _0024lZb(ProProcessingDelegateMissionInfo p1)
	{
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = new ProcessingDelegateMissionInfo
		{
			m_id = p1.Id,
			m_endTime = new DateTime(p1.EndTime),
			m_startTime = new DateTime(p1.StartTime),
			m_isCompleted = p1.IsCompleted,
			m_isPendingTransformed = p1.IsPendingTransformed
		};
		processingDelegateMissionInfo.m_characters.AddRange(p1.Characters);
		if (p1.GuildSharedInfo != null)
		{
			processingDelegateMissionInfo.m_guildSharedInfo = _0024iZb(p1.GuildSharedInfo);
		}
		if (p1.GuildCooperateInfo != null)
		{
			processingDelegateMissionInfo.m_guildCooperateInfo = _0024jZb(p1.GuildCooperateInfo);
		}
		return processingDelegateMissionInfo;
	}

	public static ProProcessingDelegateMissionInfo _0024LZb(ProcessingDelegateMissionInfo p1)
	{
		ProProcessingDelegateMissionInfo proProcessingDelegateMissionInfo = new ProProcessingDelegateMissionInfo
		{
			Id = p1.m_id,
			StartTime = p1.m_startTime.Ticks,
			EndTime = p1.m_endTime.Ticks,
			IsCompleted = p1.m_isCompleted,
			IsPendingTransformed = p1.m_isPendingTransformed
		};
		proProcessingDelegateMissionInfo.Characters.AddRange(p1.m_characters);
		if (p1.m_guildSharedInfo != null)
		{
			proProcessingDelegateMissionInfo.GuildSharedInfo = _0024IZb(p1.m_guildSharedInfo);
		}
		if (p1.m_guildCooperateInfo != null)
		{
			proProcessingDelegateMissionInfo.GuildCooperateInfo = _0024JZb(p1.m_guildCooperateInfo);
		}
		return proProcessingDelegateMissionInfo;
	}

	public static WaitCooperateDelegateMissionInfo _0024mZb(ProWaitCooperateDelegateMissionInfo p1)
	{
		WaitCooperateDelegateMissionInfo waitCooperateDelegateMissionInfo = new WaitCooperateDelegateMissionInfo();
		waitCooperateDelegateMissionInfo.m_id = p1.Id;
		waitCooperateDelegateMissionInfo.m_guildSeq = p1.GuildSeq;
		waitCooperateDelegateMissionInfo.m_characters.AddRange(p1.Characters);
		return waitCooperateDelegateMissionInfo;
	}

	public static ProWaitCooperateDelegateMissionInfo _0024MZb(WaitCooperateDelegateMissionInfo p1)
	{
		ProWaitCooperateDelegateMissionInfo proWaitCooperateDelegateMissionInfo = new ProWaitCooperateDelegateMissionInfo();
		proWaitCooperateDelegateMissionInfo.Id = p1.m_id;
		proWaitCooperateDelegateMissionInfo.GuildSeq = p1.m_guildSeq;
		proWaitCooperateDelegateMissionInfo.Characters.AddRange(p1.m_characters);
		return proWaitCooperateDelegateMissionInfo;
	}

	public static ProDunHuangMuralInfo _0024nZb(DunHuangMuralInfo p1)
	{
		ProDunHuangMuralInfo proDunHuangMuralInfo = new ProDunHuangMuralInfo();
		proDunHuangMuralInfo.UnlockedColors.AddRange(p1.UnlockedColors);
		foreach (DunHuangMuralRegionInfo paintRegionInfo in p1.PaintRegionInfos)
		{
			proDunHuangMuralInfo.PaintRegionInfos.Add(_0024oZb(paintRegionInfo));
		}
		proDunHuangMuralInfo.SharedMuralIds.AddRange(p1.SharedMuralIds);
		return proDunHuangMuralInfo;
	}

	public static DunHuangMuralInfo _0024NZb(ProDunHuangMuralInfo p1)
	{
		DunHuangMuralInfo dunHuangMuralInfo = new DunHuangMuralInfo();
		dunHuangMuralInfo.UnlockedColors.AddRange(p1.UnlockedColors);
		foreach (ProDunHuangMuralRegionInfo paintRegionInfo in p1.PaintRegionInfos)
		{
			dunHuangMuralInfo.PaintRegionInfos.Add(_0024OZb(paintRegionInfo));
		}
		dunHuangMuralInfo.SharedMuralIds.AddRange(p1.SharedMuralIds);
		return dunHuangMuralInfo;
	}

	public static ProDunHuangMuralRegionInfo _0024oZb(DunHuangMuralRegionInfo p1)
	{
		return new ProDunHuangMuralRegionInfo
		{
			RegionId = p1.RegionId,
			SelectedColorId = p1.SelectedColorId,
			CurrentColor = _0024qZb(p1.CurrentColor)
		};
	}

	public static DunHuangMuralRegionInfo _0024OZb(ProDunHuangMuralRegionInfo p1)
	{
		return new DunHuangMuralRegionInfo
		{
			RegionId = p1.RegionId,
			SelectedColorId = p1.SelectedColorId,
			CurrentColor = _0024QZb(p1.CurrentColor)
		};
	}

	public static List<ProDunHuangMuralRegionInfo> _0024pZb(IEnumerable<DunHuangMuralRegionInfo> p1)
	{
		List<ProDunHuangMuralRegionInfo> list = new List<ProDunHuangMuralRegionInfo>();
		foreach (DunHuangMuralRegionInfo item in p1)
		{
			list.Add(_0024oZb(item));
		}
		return list;
	}

	public static List<DunHuangMuralRegionInfo> _0024PZb(IEnumerable<ProDunHuangMuralRegionInfo> p1)
	{
		List<DunHuangMuralRegionInfo> list = new List<DunHuangMuralRegionInfo>();
		foreach (ProDunHuangMuralRegionInfo item in p1)
		{
			list.Add(_0024OZb(item));
		}
		return list;
	}

	public static ProDunHuangPaintColorRGBInfo _0024qZb(DunHuangPaintColorRGBInfo p1)
	{
		return new ProDunHuangPaintColorRGBInfo
		{
			P1 = p1.P1,
			P2 = p1.P2,
			P3 = p1.P3,
			P4 = p1.P4
		};
	}

	public static DunHuangPaintColorRGBInfo _0024QZb(ProDunHuangPaintColorRGBInfo p1)
	{
		return new DunHuangPaintColorRGBInfo
		{
			P1 = p1.P1,
			P2 = p1.P2,
			P3 = p1.P3,
			P4 = p1.P4
		};
	}

	public static EightDiagramFightRecord _0024rZb(ProEightDiagramFightRecord p1)
	{
		return new EightDiagramFightRecord
		{
			LevelId = p1.LevelId,
			UsedAssistId = p1.UsedAssistId
		};
	}

	public static ProEightDiagramFightRecord _0024RZb(EightDiagramFightRecord p1)
	{
		return new ProEightDiagramFightRecord
		{
			LevelId = p1.LevelId,
			UsedAssistId = p1.UsedAssistId
		};
	}

	public static EightDiagramRewardInfo _0024sZb(ProEightDiagramRewardInfo p1)
	{
		return new EightDiagramRewardInfo
		{
			LevelId = p1.LevelId,
			GotNormalReward = p1.GotNormalReward,
			GotHardReward = p1.GotHardReward
		};
	}

	public static ProEightDiagramRewardInfo _0024SZb(EightDiagramRewardInfo p1)
	{
		return new ProEightDiagramRewardInfo
		{
			LevelId = p1.LevelId,
			GotNormalReward = p1.GotNormalReward,
			GotHardReward = p1.GotHardReward
		};
	}

	public static EquipSeparatorEntityInfo _0024tZb(ProEquipSeparatorEntityInfo p1)
	{
		EquipSeparatorEntityInfo equipSeparatorEntityInfo = new EquipSeparatorEntityInfo((EquipSeparatorType)p1.ESType);
		equipSeparatorEntityInfo.NewCharacterIds.AddRange(p1.NewCharacterIds);
		equipSeparatorEntityInfo.ReInforceItems.AddRange(_0024zWb(p1.ReInforceItems));
		foreach (ProEquipSeparatorCharacterInfo allCharacter in p1.AllCharacters)
		{
			EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024uZb(allCharacter);
			equipSeparatorEntityInfo.AllCharacters.set_Item(equipSeparatorCharacterInfo.CharId, equipSeparatorCharacterInfo);
		}
		return equipSeparatorEntityInfo;
	}

	public static ProEquipSeparatorEntityInfo _0024TZb(EquipSeparatorEntityInfo p1)
	{
		ProEquipSeparatorEntityInfo proEquipSeparatorEntityInfo = new ProEquipSeparatorEntityInfo();
		proEquipSeparatorEntityInfo.ESType = (int)p1.ESType;
		proEquipSeparatorEntityInfo.NewCharacterIds.AddRange(p1.NewCharacterIds);
		foreach (PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem in p1.ReInforceItems)
		{
			proEquipSeparatorEntityInfo.ReInforceItems.Add(_0024axb(reInforceItem));
		}
		foreach (EquipSeparatorCharacterInfo value in p1.AllCharacters.Values)
		{
			ProEquipSeparatorCharacterInfo item = _0024UZb(value);
			proEquipSeparatorEntityInfo.AllCharacters.Add(item);
		}
		return proEquipSeparatorEntityInfo;
	}

	public static EquipSeparatorCharacterInfo _0024uZb(ProEquipSeparatorCharacterInfo p1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = new EquipSeparatorCharacterInfo(p1.CharId);
		if (p1.ActiveSkillIds.Count > 0)
		{
			equipSeparatorCharacterInfo.ActiveSkillIds.AddRange(p1.ActiveSkillIds);
		}
		if (p1.PassiveSkillIds.Count > 0)
		{
			equipSeparatorCharacterInfo.PassiveSkillIds.AddRange(p1.PassiveSkillIds);
		}
		for (int i = 0; i < equipSeparatorCharacterInfo.SoulInstanceIds.Length; i++)
		{
			if (i < p1.SoulInstanceIds.Count)
			{
				equipSeparatorCharacterInfo.SoulInstanceIds[i] = p1.SoulInstanceIds.get_Item(i);
			}
		}
		foreach (ProEquipSeparatorEquipInfo equipInfo in p1.EquipInfos)
		{
			equipSeparatorCharacterInfo.EquipInfos.set_Item((CharacterEquipType)equipInfo.EquipType, equipInfo.ScrollInstanceId);
		}
		equipSeparatorCharacterInfo.EnhanceFabaoId = p1.EnhanceFabaoId;
		equipSeparatorCharacterInfo.EnhanceSlot = p1.EnhanceSlot;
		equipSeparatorCharacterInfo.BigStarStepId = p1.BigStarStepId;
		equipSeparatorCharacterInfo.GodDemonInfo = _0024mYb(p1.GodDemonInfo);
		return equipSeparatorCharacterInfo;
	}

	public static ProEquipSeparatorCharacterInfo _0024UZb(EquipSeparatorCharacterInfo p1)
	{
		ProEquipSeparatorCharacterInfo proEquipSeparatorCharacterInfo = new ProEquipSeparatorCharacterInfo();
		proEquipSeparatorCharacterInfo.CharId = p1.CharId;
		if (p1.ActiveSkillIds.Count > 0)
		{
			proEquipSeparatorCharacterInfo.ActiveSkillIds.AddRange(p1.ActiveSkillIds);
		}
		if (p1.PassiveSkillIds.Count > 0)
		{
			proEquipSeparatorCharacterInfo.PassiveSkillIds.AddRange(p1.PassiveSkillIds);
		}
		proEquipSeparatorCharacterInfo.SoulInstanceIds.AddRange(p1.SoulInstanceIds);
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in p1.EquipInfos)
		{
			ProEquipSeparatorEquipInfo proEquipSeparatorEquipInfo = new ProEquipSeparatorEquipInfo();
			proEquipSeparatorEquipInfo.EquipType = (int)equipInfo.Key;
			proEquipSeparatorEquipInfo.ScrollInstanceId = equipInfo.Value;
			proEquipSeparatorCharacterInfo.EquipInfos.Add(proEquipSeparatorEquipInfo);
		}
		proEquipSeparatorCharacterInfo.EnhanceFabaoId = p1.EnhanceFabaoId;
		proEquipSeparatorCharacterInfo.EnhanceSlot = p1.EnhanceSlot;
		proEquipSeparatorCharacterInfo.BigStarStepId = p1.BigStarStepId;
		proEquipSeparatorCharacterInfo.GodDemonInfo = _0024MYb(p1.GodDemonInfo);
		return proEquipSeparatorCharacterInfo;
	}

	public static ProExchangeStoreInfo _0024vZb(ExchangeStore p1)
	{
		ProExchangeStoreInfo proExchangeStoreInfo = new ProExchangeStoreInfo();
		proExchangeStoreInfo.StoreId = p1._0024Aib();
		foreach (ExchangeStoreItem item in p1._0024bib())
		{
			proExchangeStoreInfo.ExchangeStoreItems.Add(_0024wZb(item));
		}
		return proExchangeStoreInfo;
	}

	public static ExchangeStore _0024VZb(ProExchangeStoreInfo p1)
	{
		ExchangeStore exchangeStore = new ExchangeStore(p1.StoreId);
		foreach (ProExchangeStoreItemInfo exchangeStoreItem2 in p1.ExchangeStoreItems)
		{
			ExchangeStoreItem exchangeStoreItem = _0024WZb(exchangeStoreItem2);
			if (exchangeStoreItem != null)
			{
				exchangeStore._0024aib(exchangeStoreItem);
			}
		}
		return exchangeStore;
	}

	public static ProExchangeStoreItemInfo _0024wZb(ExchangeStoreItem p1)
	{
		return new ProExchangeStoreItemInfo
		{
			StoreItemId = p1._0024nHb(),
			SellNum = p1._0024pHb()
		};
	}

	public static ExchangeStoreItem _0024WZb(ProExchangeStoreItemInfo p1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataExchangeStoreItemInfo(p1.StoreItemId) != null)
		{
			return new ExchangeStoreItem(p1.StoreItemId, p1.SellNum);
		}
		return null;
	}

	public static FaBaoChallengeDifficultyInfo _0024xZb(ProFaBaoChallengeDifficultyInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new FaBaoChallengeDifficultyInfo
		{
			LevelDifficulty = p1.LevelDifficulty,
			HighestNumber = p1.HighestNumber,
			FaBaoLevel = p1.FaBaoLevel
		};
	}

	public static ProFaBaoChallengeDifficultyInfo _0024XZb(FaBaoChallengeDifficultyInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProFaBaoChallengeDifficultyInfo
		{
			LevelDifficulty = p1.LevelDifficulty,
			HighestNumber = p1.HighestNumber,
			FaBaoLevel = p1.FaBaoLevel
		};
	}

	public static FaBaoInfo _0024yZb(ProFaBaoInfo p1)
	{
		FaBaoInfo faBaoInfo = new FaBaoInfo();
		faBaoInfo.FaBaoId = p1.FaBaoId;
		faBaoInfo.FaBaoUnLock = p1.UnLock;
		faBaoInfo.Points = p1.Points;
		if (p1.CurLevel != null)
		{
			faBaoInfo.CurLevel = _0024ZZb(p1.CurLevel);
		}
		if (p1.SoulSlotInfos != null && p1.SoulSlotInfos.Any())
		{
			Dictionary<int, FaBaoSoulSlotInfo> dictionary = (faBaoInfo.SoulSlotInfos = new Dictionary<int, FaBaoSoulSlotInfo>());
			foreach (ProFaBaoSoulSlotInfo soulSlotInfo in p1.SoulSlotInfos)
			{
				FaBaoSoulSlotInfo faBaoSoulSlotInfo = _0024BaB(soulSlotInfo);
				dictionary.Add(faBaoSoulSlotInfo.SlotId, faBaoSoulSlotInfo);
			}
		}
		if (p1.EnchantSlotInfos != null && p1.EnchantSlotInfos.Any())
		{
			Dictionary<int, FaBaoEnchantSlotInfo> dictionary3 = (faBaoInfo.EnchantSlotInfos = new Dictionary<int, FaBaoEnchantSlotInfo>());
			foreach (ProFaBaoEnchantSlotInfo enchantSlotInfo in p1.EnchantSlotInfos)
			{
				FaBaoEnchantSlotInfo faBaoEnchantSlotInfo = _0024CaB(enchantSlotInfo);
				dictionary3.Add(faBaoEnchantSlotInfo.SlotId, faBaoEnchantSlotInfo);
			}
		}
		return faBaoInfo;
	}

	public static List<FaBaoInfo> _0024YZb(List<ProFaBaoInfo> p1)
	{
		List<FaBaoInfo> list = new List<FaBaoInfo>();
		foreach (ProFaBaoInfo item2 in p1)
		{
			FaBaoInfo item = _0024yZb(item2);
			list.Add(item);
		}
		return list;
	}

	public static ProFaBaoInfo _0024zZb(FaBaoInfo p1)
	{
		ProFaBaoInfo proFaBaoInfo = new ProFaBaoInfo();
		proFaBaoInfo.FaBaoId = p1.FaBaoId;
		proFaBaoInfo.UnLock = p1.FaBaoUnLock;
		proFaBaoInfo.Points = p1.Points;
		if (p1.CurLevel != null)
		{
			proFaBaoInfo.CurLevel = _0024aaB(p1.CurLevel);
		}
		if (p1.SoulSlotInfos != null)
		{
			foreach (FaBaoSoulSlotInfo value in p1.SoulSlotInfos.Values)
			{
				ProFaBaoSoulSlotInfo item = _0024caB(value);
				proFaBaoInfo.SoulSlotInfos.Add(item);
			}
		}
		if (p1.EnchantSlotInfos != null)
		{
			foreach (FaBaoEnchantSlotInfo value2 in p1.EnchantSlotInfos.Values)
			{
				ProFaBaoEnchantSlotInfo item2 = _0024daB(value2);
				proFaBaoInfo.EnchantSlotInfos.Add(item2);
			}
		}
		return proFaBaoInfo;
	}

	public static FaBaoLevelInfo _0024ZZb(ProFaBaoLevelInfo p1)
	{
		FaBaoLevelInfo faBaoLevelInfo = new FaBaoLevelInfo();
		faBaoLevelInfo.Level = p1.Level;
		Dictionary<int, FaBaoForgeSlotInfo> dictionary = (faBaoLevelInfo.ForgeSlotInfos = new Dictionary<int, FaBaoForgeSlotInfo>());
		if (p1.ForgeSlotInfos != null)
		{
			foreach (ProFaBaoForgeSlotInfo forgeSlotInfo in p1.ForgeSlotInfos)
			{
				FaBaoForgeSlotInfo faBaoForgeSlotInfo = _0024AaB(forgeSlotInfo);
				dictionary.Add(faBaoForgeSlotInfo.SlotId, faBaoForgeSlotInfo);
			}
		}
		return faBaoLevelInfo;
	}

	public static ProFaBaoLevelInfo _0024aaB(FaBaoLevelInfo p1)
	{
		ProFaBaoLevelInfo proFaBaoLevelInfo = new ProFaBaoLevelInfo();
		proFaBaoLevelInfo.Level = p1.Level;
		if (p1.ForgeSlotInfos != null)
		{
			foreach (FaBaoForgeSlotInfo value in p1.ForgeSlotInfos.Values)
			{
				ProFaBaoForgeSlotInfo item = _0024baB(value);
				proFaBaoLevelInfo.ForgeSlotInfos.Add(item);
			}
		}
		return proFaBaoLevelInfo;
	}

	public static FaBaoForgeSlotInfo _0024AaB(ProFaBaoForgeSlotInfo p1)
	{
		return new FaBaoForgeSlotInfo
		{
			SlotId = p1.SlotId,
			Actived = p1.Actived
		};
	}

	public static ProFaBaoForgeSlotInfo _0024baB(FaBaoForgeSlotInfo p1)
	{
		return new ProFaBaoForgeSlotInfo
		{
			SlotId = p1.SlotId,
			Actived = p1.Actived
		};
	}

	public static FaBaoSoulSlotInfo _0024BaB(ProFaBaoSoulSlotInfo p1)
	{
		return new FaBaoSoulSlotInfo
		{
			SlotId = p1.SlotId,
			Unlock = p1.Unlock,
			LinbaoId = p1.LinbaoId,
			LinbaoHandBookId = p1.LinbaoHandBookId,
			PointLevel = p1.PointLevel
		};
	}

	public static ProFaBaoSoulSlotInfo _0024caB(FaBaoSoulSlotInfo p1)
	{
		return new ProFaBaoSoulSlotInfo
		{
			SlotId = p1.SlotId,
			Unlock = p1.Unlock,
			LinbaoId = p1.LinbaoId,
			LinbaoHandBookId = p1.LinbaoHandBookId,
			PointLevel = p1.PointLevel
		};
	}

	public static FaBaoEnchantSlotInfo _0024CaB(ProFaBaoEnchantSlotInfo p1)
	{
		return new FaBaoEnchantSlotInfo
		{
			SlotId = p1.SlotId,
			CharacterId = p1.CharacterId
		};
	}

	public static ProFaBaoEnchantSlotInfo _0024daB(FaBaoEnchantSlotInfo p1)
	{
		return new ProFaBaoEnchantSlotInfo
		{
			SlotId = p1.SlotId,
			CharacterId = p1.CharacterId
		};
	}

	public static FaBaoLinbaoHandBookInfo _0024DaB(ProFaBaoLinbaoHandbookInfo p1)
	{
		return new FaBaoLinbaoHandBookInfo(p1.LinbaoHandBookId, p1.LinbaoId)
		{
			FaBaoId = p1.FaBaoId
		};
	}

	public static ProFaBaoLinbaoHandbookInfo _0024eaB(FaBaoLinbaoHandBookInfo p1)
	{
		return new ProFaBaoLinbaoHandbookInfo
		{
			LinbaoHandBookId = p1.LinbaoHandBookId,
			LinbaoId = p1.LinbaoId,
			FaBaoId = p1.FaBaoId
		};
	}

	public static FaBaoCarryInfo _0024EaB(ProFaBaoCarryInfo p1)
	{
		FaBaoCarryInfo faBaoCarryInfo = new FaBaoCarryInfo();
		faBaoCarryInfo.CarryId = p1.CarryId;
		faBaoCarryInfo.FaBaoIds.AddRange(p1.FaBaoIds);
		return faBaoCarryInfo;
	}

	public static ProFaBaoCarryInfo _0024faB(FaBaoCarryInfo p1)
	{
		ProFaBaoCarryInfo proFaBaoCarryInfo = new ProFaBaoCarryInfo();
		proFaBaoCarryInfo.CarryId = p1.CarryId;
		if (p1.FaBaoIds != null)
		{
			proFaBaoCarryInfo.FaBaoIds.AddRange(p1.FaBaoIds);
		}
		return proFaBaoCarryInfo;
	}

	public static FaBaoInstanceInfo _0024FaB(ProFaBaoInstanceInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		FaBaoInstanceInfo faBaoInstanceInfo = new FaBaoInstanceInfo
		{
			FaBaoId = p1.FaBaoId,
			Points = p1.Points
		};
		if (p1.CurLevel != null)
		{
			faBaoInstanceInfo.CurLevel = _0024ZZb(p1.CurLevel);
		}
		if (p1.SoulSlotInfos != null)
		{
			faBaoInstanceInfo.SoulSlotInfos = new Dictionary<int, FaBaoSoulSlotInfo>();
			foreach (ProFaBaoSoulSlotInfo soulSlotInfo in p1.SoulSlotInfos)
			{
				FaBaoSoulSlotInfo faBaoSoulSlotInfo = _0024BaB(soulSlotInfo);
				faBaoInstanceInfo.SoulSlotInfos.Add(faBaoSoulSlotInfo.SlotId, faBaoSoulSlotInfo);
			}
		}
		if (p1.EnchantSlotInfos != null)
		{
			faBaoInstanceInfo.EnchantSlotInfos = new Dictionary<int, FaBaoEnchantSlotInfo>();
			foreach (ProFaBaoEnchantSlotInfo enchantSlotInfo in p1.EnchantSlotInfos)
			{
				FaBaoEnchantSlotInfo faBaoEnchantSlotInfo = _0024CaB(enchantSlotInfo);
				faBaoInstanceInfo.EnchantSlotInfos.Add(faBaoEnchantSlotInfo.SlotId, faBaoEnchantSlotInfo);
			}
		}
		return faBaoInstanceInfo;
	}

	public static ProFaBaoInstanceInfo _0024gaB(FaBaoInstanceInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProFaBaoInstanceInfo proFaBaoInstanceInfo = new ProFaBaoInstanceInfo
		{
			FaBaoId = p1.FaBaoId,
			Points = p1.Points
		};
		if (p1.CurLevel != null)
		{
			proFaBaoInstanceInfo.CurLevel = _0024aaB(p1.CurLevel);
		}
		if (p1.SoulSlotInfos != null)
		{
			foreach (FaBaoSoulSlotInfo value in p1.SoulSlotInfos.Values)
			{
				proFaBaoInstanceInfo.SoulSlotInfos.Add(_0024caB(value));
			}
		}
		if (p1.EnchantSlotInfos != null)
		{
			foreach (FaBaoEnchantSlotInfo value2 in p1.EnchantSlotInfos.Values)
			{
				proFaBaoInstanceInfo.EnchantSlotInfos.Add(_0024daB(value2));
			}
		}
		return proFaBaoInstanceInfo;
	}

	public static FaBaoModeLimitOpenInfo _0024GaB(ProFaBaoModeLimitOpenInfo p1)
	{
		return new FaBaoModeLimitOpenInfo(p1.LimitModeId, new DateTime(p1.StartDate), new DateTime(p1.EndDate), p1.SourceFrom);
	}

	public static ProFaBaoModeLimitOpenInfo _0024haB(FaBaoModeLimitOpenInfo p1)
	{
		return new ProFaBaoModeLimitOpenInfo
		{
			LimitModeId = p1.LimitModeId,
			StartDate = p1.StartDate.Ticks,
			EndDate = p1.EndDate.Ticks,
			SourceFrom = p1.SourceFrom
		};
	}

	public static FengShenRoundInfo _0024HaB(ProFengShenRoundInfo p1)
	{
		FengShenRoundInfo fengShenRoundInfo = new FengShenRoundInfo();
		fengShenRoundInfo.Round = p1.Round;
		fengShenRoundInfo.Loop = p1.Loop;
		fengShenRoundInfo.Schedule = p1.Schedule;
		fengShenRoundInfo.ChiefId = p1.ChiefId;
		fengShenRoundInfo.AssistId = p1.AssistId;
		fengShenRoundInfo.TeamLevel = p1.TeamLevel;
		fengShenRoundInfo.Exp = p1.Exp;
		fengShenRoundInfo.IsBattleWin = p1.IsBattleWin;
		foreach (ProFengShenActorInfo actor in p1.Actors)
		{
			FengShenActorInfo fengShenActorInfo = _0024KaB(actor);
			fengShenRoundInfo.Actors.Add(fengShenActorInfo.CharId, fengShenActorInfo);
		}
		fengShenRoundInfo.SelectedFaBao.AddRange(p1.SelectedFaBao);
		foreach (int item in p1.GainedFaBao)
		{
			fengShenRoundInfo.GainedFaBao.Add(item);
		}
		foreach (int learnedPracticeNode in p1.LearnedPracticeNodes)
		{
			fengShenRoundInfo.LearnedPracticeNodes.Add(learnedPracticeNode);
		}
		fengShenRoundInfo.Gold = p1.Gold;
		fengShenRoundInfo.DailyExtraAddGoldInfos.AddRange(_0024LaB(p1.DailyExtraAddGoldInfos));
		if (p1.TrainingInfo != null)
		{
			fengShenRoundInfo.TrainingInfo = _0024JaB(p1.TrainingInfo);
		}
		fengShenRoundInfo.MapEvents.AddRange(_0024QaB(p1.MapEvents));
		foreach (ProFengShenBattleScheduleInfo battleScheduleEvent in p1.BattleScheduleEvents)
		{
			FengShenBattleScheduleInfo fengShenBattleScheduleInfo = _0024IaB(battleScheduleEvent);
			if (fengShenBattleScheduleInfo != null)
			{
				fengShenRoundInfo.BattleScheduleEvents.Add(fengShenBattleScheduleInfo);
			}
		}
		fengShenRoundInfo.SelectedAssists.AddRange(p1.SelectedAssists);
		return fengShenRoundInfo;
	}

	public static ProFengShenRoundInfo _0024iaB(FengShenRoundInfo p1)
	{
		ProFengShenRoundInfo proFengShenRoundInfo = new ProFengShenRoundInfo();
		proFengShenRoundInfo.Round = p1.Round;
		proFengShenRoundInfo.Loop = p1.Loop;
		proFengShenRoundInfo.Schedule = p1.Schedule;
		proFengShenRoundInfo.ChiefId = p1.ChiefId;
		proFengShenRoundInfo.AssistId = p1.AssistId;
		proFengShenRoundInfo.TeamLevel = p1.TeamLevel;
		proFengShenRoundInfo.Exp = p1.Exp;
		proFengShenRoundInfo.IsBattleWin = p1.IsBattleWin;
		foreach (FengShenActorInfo value in p1.Actors.Values)
		{
			proFengShenRoundInfo.Actors.Add(_0024laB(value));
		}
		proFengShenRoundInfo.SelectedFaBao.AddRange(p1.SelectedFaBao);
		foreach (int item in p1.GainedFaBao)
		{
			proFengShenRoundInfo.GainedFaBao.Add(item);
		}
		foreach (int learnedPracticeNode in p1.LearnedPracticeNodes)
		{
			proFengShenRoundInfo.LearnedPracticeNodes.Add(learnedPracticeNode);
		}
		proFengShenRoundInfo.Gold = p1.Gold;
		proFengShenRoundInfo.DailyExtraAddGoldInfos.AddRange(_0024maB(p1.DailyExtraAddGoldInfos));
		if (p1.TrainingInfo != null)
		{
			proFengShenRoundInfo.TrainingInfo = _0024kaB(p1.TrainingInfo);
		}
		proFengShenRoundInfo.MapEvents.AddRange(_0024raB(p1.MapEvents));
		foreach (FengShenBattleScheduleInfo battleScheduleEvent in p1.BattleScheduleEvents)
		{
			ProFengShenBattleScheduleInfo proFengShenBattleScheduleInfo = _0024jaB(battleScheduleEvent);
			if (proFengShenBattleScheduleInfo != null)
			{
				proFengShenRoundInfo.BattleScheduleEvents.Add(proFengShenBattleScheduleInfo);
			}
		}
		proFengShenRoundInfo.SelectedAssists.AddRange(p1.SelectedAssists);
		return proFengShenRoundInfo;
	}

	public static FengShenBattleScheduleInfo _0024IaB(ProFengShenBattleScheduleInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new FengShenBattleScheduleInfo(p1.EffectId)
		{
			LifeTime = p1.LifeTime,
			EffectGroupId = p1.EffectGroupId
		};
	}

	public static ProFengShenBattleScheduleInfo _0024jaB(FengShenBattleScheduleInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProFengShenBattleScheduleInfo
		{
			EffectId = p1.EffectId,
			LifeTime = p1.LifeTime,
			EffectGroupId = p1.EffectGroupId
		};
	}

	public static FengShenTrainingInfo _0024JaB(ProFengShenTrainingInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		FengShenTrainingInfo fengShenTrainingInfo = new FengShenTrainingInfo();
		foreach (KeyValuePair<int, int> property in p1.Properties)
		{
			fengShenTrainingInfo.Properties.Add((FengShenTrainingPropertyType)property.Key, property.Value);
		}
		foreach (KeyValuePair<int, int> item in p1.PropertiesDailyBase)
		{
			fengShenTrainingInfo.PropertiesDailyBase.Add((FengShenTrainingPropertyType)item.Key, item.Value);
		}
		foreach (ProFengShenTrainingInstructionInfo instructionInfo in p1.InstructionInfos)
		{
			fengShenTrainingInfo.InstructionInfos.Add(_0024MaB(instructionInfo));
		}
		foreach (ProFengShenTrainingExecInstructionInfo execInstructionInfo in p1.ExecInstructionInfos)
		{
			fengShenTrainingInfo.ExecInstructionInfos.Add(_0024NaB(execInstructionInfo));
		}
		fengShenTrainingInfo.TrainingEventCD = p1.TrainingEventCD;
		fengShenTrainingInfo.TrainingSkillIds.AddRange(p1.TrainingBufIds);
		fengShenTrainingInfo.UsedTrainingSkillId = p1.UsedTrainingBufId;
		foreach (ProFengShenTrainingBufInfo eventBuf in p1.EventBufs)
		{
			fengShenTrainingInfo.EventEffectGroups.Add(_0024OaB(eventBuf));
		}
		return fengShenTrainingInfo;
	}

	public static ProFengShenTrainingInfo _0024kaB(FengShenTrainingInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProFengShenTrainingInfo proFengShenTrainingInfo = new ProFengShenTrainingInfo();
		foreach (KeyValuePair<FengShenTrainingPropertyType, int> property in p1.Properties)
		{
			proFengShenTrainingInfo.Properties.Add((int)property.Key, property.Value);
		}
		foreach (KeyValuePair<FengShenTrainingPropertyType, int> item in p1.PropertiesDailyBase)
		{
			proFengShenTrainingInfo.PropertiesDailyBase.Add((int)item.Key, item.Value);
		}
		foreach (FengShenTrainingInstructionInfo instructionInfo in p1.InstructionInfos)
		{
			proFengShenTrainingInfo.InstructionInfos.Add(_0024naB(instructionInfo));
		}
		foreach (FengShenTrainingExecInstructionInfo execInstructionInfo in p1.ExecInstructionInfos)
		{
			proFengShenTrainingInfo.ExecInstructionInfos.Add(_0024oaB(execInstructionInfo));
		}
		proFengShenTrainingInfo.TrainingEventCD = p1.TrainingEventCD;
		proFengShenTrainingInfo.TrainingBufIds.AddRange(p1.TrainingSkillIds);
		proFengShenTrainingInfo.UsedTrainingBufId = p1.UsedTrainingSkillId;
		foreach (FengShenEffectGroupInfo eventEffectGroup in p1.EventEffectGroups)
		{
			proFengShenTrainingInfo.EventBufs.Add(_0024paB(eventEffectGroup));
		}
		return proFengShenTrainingInfo;
	}

	public static FengShenActorInfo _0024KaB(ProFengShenActorInfo p1)
	{
		FengShenActorInfo fengShenActorInfo = new FengShenActorInfo();
		fengShenActorInfo.CharId = p1.CharId;
		foreach (int skill in p1.Skills)
		{
			fengShenActorInfo.Skills.Add(skill);
		}
		foreach (int passiveSkill in p1.PassiveSkills)
		{
			fengShenActorInfo.PassiveSkills.Add(passiveSkill);
		}
		return fengShenActorInfo;
	}

	public static ProFengShenActorInfo _0024laB(FengShenActorInfo p1)
	{
		ProFengShenActorInfo proFengShenActorInfo = new ProFengShenActorInfo();
		proFengShenActorInfo.CharId = p1.CharId;
		foreach (int skill in p1.Skills)
		{
			proFengShenActorInfo.Skills.Add(skill);
		}
		foreach (int passiveSkill in p1.PassiveSkills)
		{
			proFengShenActorInfo.PassiveSkills.Add(passiveSkill);
		}
		return proFengShenActorInfo;
	}

	public static IEnumerable<FengShenDailyExtraAddGoldEffectInfo> _0024LaB(List<ProFengShenDailyExtraAddGoldEffectInfo> p1)
	{
		foreach (ProFengShenDailyExtraAddGoldEffectInfo item in p1)
		{
			FengShenDailyExtraAddGoldEffectInfo fengShenDailyExtraAddGoldEffectInfo = new FengShenDailyExtraAddGoldEffectInfo();
			fengShenDailyExtraAddGoldEffectInfo.Value = item.Value;
			fengShenDailyExtraAddGoldEffectInfo.LeftTime = item.LeftTime;
			yield return fengShenDailyExtraAddGoldEffectInfo;
		}
	}

	public static IEnumerable<ProFengShenDailyExtraAddGoldEffectInfo> _0024maB(List<FengShenDailyExtraAddGoldEffectInfo> p1)
	{
		foreach (FengShenDailyExtraAddGoldEffectInfo item in p1)
		{
			ProFengShenDailyExtraAddGoldEffectInfo proFengShenDailyExtraAddGoldEffectInfo = new ProFengShenDailyExtraAddGoldEffectInfo();
			proFengShenDailyExtraAddGoldEffectInfo.Value = item.Value;
			proFengShenDailyExtraAddGoldEffectInfo.LeftTime = item.LeftTime;
			yield return proFengShenDailyExtraAddGoldEffectInfo;
		}
	}

	public static FengShenTrainingInstructionInfo _0024MaB(ProFengShenTrainingInstructionInfo p1)
	{
		return new FengShenTrainingInstructionInfo
		{
			Id = p1.Id,
			LifeTime = p1.LifeTime
		};
	}

	public static ProFengShenTrainingInstructionInfo _0024naB(FengShenTrainingInstructionInfo p1)
	{
		return new ProFengShenTrainingInstructionInfo
		{
			Id = p1.Id,
			LifeTime = p1.LifeTime
		};
	}

	public static FengShenTrainingExecInstructionInfo _0024NaB(ProFengShenTrainingExecInstructionInfo p1)
	{
		return new FengShenTrainingExecInstructionInfo
		{
			Id = p1.Id,
			Index = p1.Index,
			IsTrainingEvent = p1.IsTrainingEvent
		};
	}

	public static ProFengShenTrainingExecInstructionInfo _0024oaB(FengShenTrainingExecInstructionInfo p1)
	{
		return new ProFengShenTrainingExecInstructionInfo
		{
			Id = p1.Id,
			Index = p1.Index,
			IsTrainingEvent = p1.IsTrainingEvent
		};
	}

	public static FengShenEffectGroupInfo _0024OaB(ProFengShenTrainingBufInfo p1)
	{
		return new FengShenEffectGroupInfo
		{
			GroupId = p1.Id,
			LifeTime = p1.LifeTime
		};
	}

	public static ProFengShenTrainingBufInfo _0024paB(FengShenEffectGroupInfo p1)
	{
		return new ProFengShenTrainingBufInfo
		{
			Id = p1.GroupId,
			LifeTime = p1.LifeTime
		};
	}

	public static FengShenMapEventInfo _0024PaB(ProFengShenMapEventInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new FengShenMapEventInfo
		{
			Id = p1.Id,
			Location = p1.Location,
			IsFinished = p1.IsFinished
		};
	}

	public static ProFengShenMapEventInfo _0024qaB(FengShenMapEventInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProFengShenMapEventInfo
		{
			Id = p1.Id,
			Location = p1.Location,
			IsFinished = p1.IsFinished
		};
	}

	public static IEnumerable<FengShenMapEventInfo> _0024QaB(IEnumerable<ProFengShenMapEventInfo> p1)
	{
		return p1?.Select((ProFengShenMapEventInfo proFengShenMapEventInfo) => (proFengShenMapEventInfo == null) ? null : new FengShenMapEventInfo
		{
			Id = proFengShenMapEventInfo.Id,
			Location = proFengShenMapEventInfo.Location,
			IsFinished = proFengShenMapEventInfo.IsFinished
		});
	}

	public static IEnumerable<ProFengShenMapEventInfo> _0024raB(IEnumerable<FengShenMapEventInfo> p1)
	{
		return p1?.Select((FengShenMapEventInfo fengShenMapEventInfo) => (fengShenMapEventInfo == null) ? null : new ProFengShenMapEventInfo
		{
			Id = fengShenMapEventInfo.Id,
			Location = fengShenMapEventInfo.Location,
			IsFinished = fengShenMapEventInfo.IsFinished
		});
	}

	public static ProFixedStoreInfo _0024RaB(FixedStore p1)
	{
		ProFixedStoreInfo proFixedStoreInfo = new ProFixedStoreInfo();
		proFixedStoreInfo.StoreId = p1._0024PIb();
		foreach (FixedStoreItem item in p1._0024qIb())
		{
			proFixedStoreInfo.FixedStoreItems.Add(_0024SaB(item));
		}
		return proFixedStoreInfo;
	}

	public static FixedStore _0024saB(ProFixedStoreInfo p1)
	{
		FixedStore fixedStore = new FixedStore(p1.StoreId);
		foreach (ProFixedStoreItemInfo fixedStoreItem2 in p1.FixedStoreItems)
		{
			FixedStoreItem fixedStoreItem = _0024taB(fixedStoreItem2);
			if (fixedStoreItem != null)
			{
				fixedStore._0024pIb(fixedStoreItem);
			}
		}
		return fixedStore;
	}

	public static ProFixedStoreItemInfo _0024SaB(FixedStoreItem p1)
	{
		return new ProFixedStoreItemInfo
		{
			StoreItemId = p1._0024sib(),
			NextRefreshTime = p1._0024eIb().Ticks,
			SellNum = p1._0024Zib()
		};
	}

	public static FixedStoreItem _0024taB(ProFixedStoreItemInfo p1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataFixedStoreItemInfo(p1.StoreItemId) != null)
		{
			return new FixedStoreItem(p1.StoreItemId, p1.SellNum, new DateTime(p1.NextRefreshTime));
		}
		return null;
	}

	public static ProUserSocialRelationInfo _0024TaB(UserSocialRelationInfo p1)
	{
		ProUserSocialRelationInfo proUserSocialRelationInfo = new ProUserSocialRelationInfo();
		proUserSocialRelationInfo.Flag = (int)p1.Flag;
		foreach (UserSummary friend in p1.Friends)
		{
			proUserSocialRelationInfo.Friends.Add(_0024VaB(friend));
		}
		foreach (UserSummary block in p1.Blocks)
		{
			proUserSocialRelationInfo.Blacklist.Add(_0024VaB(block));
		}
		foreach (UserSummary invited in p1.Inviteds)
		{
			proUserSocialRelationInfo.Invited.Add(_0024VaB(invited));
		}
		return proUserSocialRelationInfo;
	}

	public static UserSocialRelationInfo _0024uaB(ProUserSocialRelationInfo p1)
	{
		UserSocialRelationInfo userSocialRelationInfo = new UserSocialRelationInfo();
		userSocialRelationInfo.Flag = (FriendSocialRelationFlag)p1.Flag;
		foreach (ProUserSummary friend in p1.Friends)
		{
			userSocialRelationInfo.Friends.Add(_0024waB(friend));
		}
		foreach (ProUserSummary item in p1.Blacklist)
		{
			userSocialRelationInfo.Blocks.Add(_0024waB(item));
		}
		foreach (ProUserSummary item2 in p1.Invited)
		{
			userSocialRelationInfo.Inviteds.Add(_0024waB(item2));
		}
		return userSocialRelationInfo;
	}

	public static ProRawUserSocialRelationInfo _0024UaB(RawUserSocialRelationInfo p1)
	{
		ProRawUserSocialRelationInfo proRawUserSocialRelationInfo = new ProRawUserSocialRelationInfo();
		proRawUserSocialRelationInfo.Flag = (int)p1.Flag;
		foreach (string friend in p1.Friends)
		{
			proRawUserSocialRelationInfo.Friends.Add(friend);
		}
		foreach (string block in p1.Blocks)
		{
			proRawUserSocialRelationInfo.Blacklist.Add(block);
		}
		foreach (string invited in p1.Inviteds)
		{
			proRawUserSocialRelationInfo.Invited.Add(invited);
		}
		return proRawUserSocialRelationInfo;
	}

	public static RawUserSocialRelationInfo _0024vaB(ProRawUserSocialRelationInfo p1)
	{
		RawUserSocialRelationInfo rawUserSocialRelationInfo = new RawUserSocialRelationInfo();
		rawUserSocialRelationInfo.Flag = (FriendSocialRelationFlag)p1.Flag;
		foreach (string friend in p1.Friends)
		{
			rawUserSocialRelationInfo.Friends.Add(friend);
		}
		foreach (string item in p1.Blacklist)
		{
			rawUserSocialRelationInfo.Blocks.Add(item);
		}
		foreach (string item2 in p1.Invited)
		{
			rawUserSocialRelationInfo.Inviteds.Add(item2);
		}
		return rawUserSocialRelationInfo;
	}

	public static ProUserSummary _0024VaB(UserSummary p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProUserSummary proUserSummary = new ProUserSummary
		{
			UserId = p1.UserId,
			HeadIcon = p1.HeadIcon,
			Level = p1.Level,
			LogoutTime = p1.LogoutTime.Ticks,
			Name = p1.Name,
			Online = p1.Online,
			ChampionCharId = p1.ChampionCharId,
			AllCharBattlePower = p1.AllCharBattlePower,
			CurrChannelId = p1.CurrChannelId,
			GuildName = p1.GuildName,
			PeakArenaPlayOffRank = p1.PeakArenaPlayOffRank,
			EquipTitleId = p1.EquipTitleId,
			SBSectPlaqueStyleId = p1.SBSectPlaqueStyleId,
			BattleShowIcon = p1.BattleShowIcon
		};
		proUserSummary.PeakArenaFlag.AddRange(p1.PeakArenaFlag.Bits);
		foreach (KeyValuePair<CharacterShowSwitchType, bool> item in p1.CharacterShowSwitchState)
		{
			proUserSummary.CharacterShowSwitchStates.Add(new ProInt2BoolPair
			{
				Key = (int)item.Key,
				Value = item.Value
			});
		}
		return proUserSummary;
	}

	public static UserSummary _0024waB(ProUserSummary p1)
	{
		if (p1 == null)
		{
			return null;
		}
		UserSummary userSummary = new UserSummary
		{
			UserId = p1.UserId,
			HeadIcon = p1.HeadIcon,
			Level = p1.Level,
			LogoutTime = new DateTime(p1.LogoutTime),
			Name = p1.Name,
			Online = p1.Online,
			ChampionCharId = p1.ChampionCharId,
			AllCharBattlePower = p1.AllCharBattlePower,
			CurrChannelId = p1.CurrChannelId,
			GuildName = p1.GuildName,
			PeakArenaPlayOffRank = p1.PeakArenaPlayOffRank,
			EquipTitleId = p1.EquipTitleId,
			SBSectPlaqueStyleId = p1.SBSectPlaqueStyleId,
			BattleShowIcon = p1.BattleShowIcon
		};
		userSummary.PeakArenaFlag.Bits.AddRange(p1.PeakArenaFlag);
		foreach (ProInt2BoolPair characterShowSwitchState in p1.CharacterShowSwitchStates)
		{
			userSummary.CharacterShowSwitchState.set_Item((CharacterShowSwitchType)characterShowSwitchState.Key, characterShowSwitchState.Value);
		}
		return userSummary;
	}

	public static ProTeamSummary _0024WaB(TeamSummary p1)
	{
		return new ProTeamSummary
		{
			Summary = _0024VaB(p1.Sumamry),
			ShowCharId = p1.ShowCharId,
			WeaponId = p1.WeaponId,
			WeaponGrade = p1.WeaponGrade,
			HaveSecretsBuff = p1.HaveSecretsBuff
		};
	}

	public static TeamSummary _0024xaB(ProTeamSummary p1)
	{
		return new TeamSummary
		{
			Sumamry = _0024waB(p1.Summary),
			ShowCharId = p1.ShowCharId,
			WeaponId = p1.WeaponId,
			WeaponGrade = p1.WeaponGrade,
			HaveSecretsBuff = p1.HaveSecretsBuff
		};
	}

	public static ProBusinessCardInfoSet _0024XaB(BusinessCardInfoSet p1)
	{
		ProBusinessCardInfoSet proBusinessCardInfoSet = new ProBusinessCardInfoSet();
		proBusinessCardInfoSet.Desc = p1.Desc;
		foreach (KeyValuePair<BusinessCardDisPlayCharacterSite, int> item in p1.DisplayCharacterIdDic)
		{
			proBusinessCardInfoSet.Site2DisplayCharacterMap.Add((int)item.Key, item.Value);
		}
		return proBusinessCardInfoSet;
	}

	public static BusinessCardInfoSet _0024yaB(ProBusinessCardInfoSet p1)
	{
		BusinessCardInfoSet businessCardInfoSet = new BusinessCardInfoSet();
		businessCardInfoSet.Desc = p1.Desc;
		foreach (KeyValuePair<int, int> item in p1.Site2DisplayCharacterMap)
		{
			businessCardInfoSet.DisplayCharacterIdDic.Add((BusinessCardDisPlayCharacterSite)item.Key, item.Value);
		}
		return businessCardInfoSet;
	}

	public static ProPlayerDetailInfo _0024YaB(PlayerBusinessCardInfo p1)
	{
		ProPlayerDetailInfo proPlayerDetailInfo = new ProPlayerDetailInfo
		{
			BattlePower = p1.BattlePower,
			CardInfoSet = _0024XaB(p1.CardInfoSet),
			RiftStars = p1.RiftStars,
			RiftAchievementCount = p1.RiftAchievementCount,
			MissionAchievementCount = p1.MissionAchievementCount
		};
		foreach (CharSimplestInfo character in p1.Characters)
		{
			proPlayerDetailInfo.Characters.Add(_0024Wyb(character));
		}
		foreach (KeyValuePair<BusinessCardDisPlayCharacterSite, CharSimplestInfo> item in p1.DisplayCharacterDic)
		{
			proPlayerDetailInfo.Site2DisplayCharacterMap.Add((int)item.Key, _0024Wyb(item.Value));
		}
		foreach (PeakArenaInfo peakArenaInfo in p1.PeakArenaInfos)
		{
			proPlayerDetailInfo.PeakArenaInfos.Add(_0024zaB(peakArenaInfo));
		}
		proPlayerDetailInfo.SelectedPeakArenaIndex = p1.SelectedPeakArenaIndex;
		foreach (KeyValuePair<int, DateTime> equipBadge in p1.EquipBadges)
		{
			proPlayerDetailInfo.EquipBadgeIds.Add(equipBadge.Key);
			proPlayerDetailInfo.EquipBadgeGainTime.Add(equipBadge.Value.Ticks);
		}
		foreach (KeyValuePair<Rarity, int> item2 in p1.UnlockTrophiesRarityAndCount)
		{
			proPlayerDetailInfo.PrizeTypeAndCount.Add((int)item2.Key, item2.Value);
		}
		proPlayerDetailInfo.UnlockBadgeCount = p1.UnlockBadgeCount;
		return proPlayerDetailInfo;
	}

	public static ProPeakArenaInfo _0024zaB(PeakArenaInfo p1)
	{
		return new ProPeakArenaInfo
		{
			SeasonId = p1.SeasonId,
			Grade = p1.Grade,
			Score = p1.Score,
			Wins = p1.Wins,
			PlayOffRank = p1.PlayOffRank
		};
	}

	public static PeakArenaInfo _0024ZaB(ProPeakArenaInfo p1)
	{
		return new PeakArenaInfo
		{
			SeasonId = p1.SeasonId,
			Grade = p1.Grade,
			Score = p1.Score,
			Wins = p1.Wins,
			PlayOffRank = p1.PlayOffRank
		};
	}

	public static PlayerBusinessCardInfo _0024aAB(ProPlayerDetailInfo p1)
	{
		PlayerBusinessCardInfo playerBusinessCardInfo = new PlayerBusinessCardInfo
		{
			BattlePower = p1.BattlePower,
			CardInfoSet = _0024yaB(p1.CardInfoSet),
			RiftStars = p1.RiftStars,
			RiftAchievementCount = p1.RiftAchievementCount,
			MissionAchievementCount = p1.MissionAchievementCount
		};
		foreach (ProCharSimplestInfo character in p1.Characters)
		{
			playerBusinessCardInfo.Characters.Add(_0024wyb(character));
		}
		foreach (KeyValuePair<int, ProCharSimplestInfo> item in p1.Site2DisplayCharacterMap)
		{
			playerBusinessCardInfo.DisplayCharacterDic.Add((BusinessCardDisPlayCharacterSite)item.Key, _0024wyb(item.Value));
		}
		foreach (ProPeakArenaInfo peakArenaInfo in p1.PeakArenaInfos)
		{
			playerBusinessCardInfo.PeakArenaInfos.Add(_0024ZaB(peakArenaInfo));
		}
		playerBusinessCardInfo.SelectedPeakArenaIndex = p1.SelectedPeakArenaIndex;
		playerBusinessCardInfo.EquipBadges.Clear();
		for (int i = 0; i < Enumerable.Count(p1.EquipBadgeIds) && i < Enumerable.Count(p1.EquipBadgeGainTime); i++)
		{
			playerBusinessCardInfo.EquipBadges.Add(new KeyValuePair<int, DateTime>(p1.EquipBadgeIds.get_Item(i), new DateTime(p1.EquipBadgeGainTime.get_Item(i))));
		}
		playerBusinessCardInfo.UnlockTrophiesRarityAndCount = p1.PrizeTypeAndCount.ToDictionary((KeyValuePair<int, int> keyValuePair) => (Rarity)keyValuePair.Key, (KeyValuePair<int, int> keyValuePair) => keyValuePair.Value);
		playerBusinessCardInfo.UnlockBadgeCount = p1.UnlockBadgeCount;
		return playerBusinessCardInfo;
	}

	public static ProBusinessCard _0024AAB(BusinessCard p1)
	{
		return new ProBusinessCard
		{
			Summary = _0024VaB(p1.Summary),
			DetailInfo = _0024YaB(p1.CardInfo)
		};
	}

	public static BusinessCard _0024bAB(ProBusinessCard p1)
	{
		return new BusinessCard
		{
			Summary = _0024waB(p1.Summary),
			CardInfo = _0024aAB(p1.DetailInfo)
		};
	}

	public static ProCoupletsInfo _0024BAB(CoupletsInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProCoupletsInfo proCoupletsInfo = new ProCoupletsInfo();
		proCoupletsInfo.CoupletsId = p1.m_coupletsId;
		proCoupletsInfo.IsReceiveReward = p1.m_isReceiveReward;
		foreach (KeyValuePair<CoupletsScrollType, List<int>> item in p1.m_scrollType2FillWordIndexsDic)
		{
			ProInt32List proInt32List = new ProInt32List();
			proInt32List.Values.AddRange(item.Value);
			proCoupletsInfo.ScrollType2FillWordIndexsMap.set_Item((int)item.Key, proInt32List);
		}
		return proCoupletsInfo;
	}

	public static CoupletsInfo _0024cAB(ProCoupletsInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		CoupletsInfo coupletsInfo = new CoupletsInfo();
		coupletsInfo.m_coupletsId = p1.CoupletsId;
		coupletsInfo.m_isReceiveReward = p1.IsReceiveReward;
		foreach (KeyValuePair<int, ProInt32List> item in p1.ScrollType2FillWordIndexsMap)
		{
			coupletsInfo.m_scrollType2FillWordIndexsDic.get_Item((CoupletsScrollType)item.Key).AddRange(item.Value.Values);
		}
		return coupletsInfo;
	}

	public static ProReceiveWordInfo _0024CAB(ReceiveWordInfo p1)
	{
		return new ProReceiveWordInfo
		{
			ReceiveWordSource = (int)p1.m_source,
			FriendUserId = p1.m_friendUserId,
			WordId = p1.m_wordId
		};
	}

	public static ReceiveWordInfo _0024dAB(ProReceiveWordInfo p1)
	{
		return new ReceiveWordInfo
		{
			m_wordId = p1.WordId,
			m_source = (ReceiveWordSource)p1.ReceiveWordSource,
			m_friendUserId = p1.FriendUserId
		};
	}

	public static ProAskWordInfo _0024DAB(AskWordInfo p1)
	{
		ProAskWordInfo proAskWordInfo = new ProAskWordInfo();
		proAskWordInfo.PlayerUserId = p1.m_playerUserId;
		proAskWordInfo.AskWordId = p1.m_askWordId;
		if (p1.m_userSummary != null)
		{
			proAskWordInfo.UserSummary = _0024VaB(p1.m_userSummary);
		}
		return proAskWordInfo;
	}

	public static AskWordInfo _0024eAB(ProAskWordInfo p1)
	{
		AskWordInfo askWordInfo = new AskWordInfo();
		askWordInfo.m_playerUserId = p1.PlayerUserId;
		askWordInfo.m_askWordId = p1.AskWordId;
		if (p1.UserSummary != null)
		{
			askWordInfo.m_userSummary = _0024waB(p1.UserSummary);
		}
		return askWordInfo;
	}

	public static ProWordsAuspiciousInfo _0024EAB(WordsAuspiciousInfo p1)
	{
		ProWordsAuspiciousInfo proWordsAuspiciousInfo = new ProWordsAuspiciousInfo();
		foreach (KeyValuePair<int, int> item in p1.m_wordId2CountDic)
		{
			proWordsAuspiciousInfo.WordId2CountMap.Add(item.Key, item.Value);
		}
		proWordsAuspiciousInfo.ActivityId = p1.m_activityId;
		proWordsAuspiciousInfo.Friend4PlayerGiveWordList.AddRange(p1.m_friend4PlayerGiveWordList);
		proWordsAuspiciousInfo.ProcessingCoupletsInfo = _0024BAB(p1.m_processingCoupletsInfo);
		proWordsAuspiciousInfo.CompletedCoupletsList.AddRange(p1.m_completedCoupletsList);
		proWordsAuspiciousInfo.WordConfirmCount = p1.m_wordConfirmCount;
		proWordsAuspiciousInfo.ReceiveWordFromSystemList.AddRange(p1.m_receiveWordFromSystemList);
		return proWordsAuspiciousInfo;
	}

	public static WordsAuspiciousInfo _0024fAB(ProWordsAuspiciousInfo p1)
	{
		WordsAuspiciousInfo wordsAuspiciousInfo = new WordsAuspiciousInfo();
		if (p1.WordId2CountMap != null)
		{
			foreach (KeyValuePair<int, int> item in p1.WordId2CountMap)
			{
				wordsAuspiciousInfo.m_wordId2CountDic.set_Item(item.Key, item.Value);
			}
		}
		wordsAuspiciousInfo.m_activityId = p1.ActivityId;
		wordsAuspiciousInfo.m_processingCoupletsInfo = _0024cAB(p1.ProcessingCoupletsInfo);
		wordsAuspiciousInfo.m_completedCoupletsList.AddRange(p1.CompletedCoupletsList);
		wordsAuspiciousInfo.m_friend4PlayerGiveWordList.AddRange(p1.Friend4PlayerGiveWordList);
		wordsAuspiciousInfo.m_wordConfirmCount = p1.WordConfirmCount;
		wordsAuspiciousInfo.m_receiveWordFromSystemList.AddRange(p1.ReceiveWordFromSystemList);
		return wordsAuspiciousInfo;
	}

	public static ProFriendAidCharSimpleInfo _0024FAB(FriendAidCharSimpleInfo p1)
	{
		return new ProFriendAidCharSimpleInfo
		{
			UserId = p1.UserId,
			UserName = p1.UserName,
			IsFriend = p1.IsFriend,
			LogoutTime = p1.LogoutTime.Ticks,
			Online = p1.Online,
			CharSimpleInfo = _0024Vyb(p1.CharSimpleInfo),
			EquipTitleId = p1.EquipTitleId
		};
	}

	public static FriendAidCharSimpleInfo _0024gAB(ProFriendAidCharSimpleInfo p1)
	{
		FriendAidCharSimpleInfo friendAidCharSimpleInfo = new FriendAidCharSimpleInfo
		{
			UserId = p1.UserId,
			UserName = p1.UserName,
			IsFriend = p1.IsFriend,
			LogoutTime = new DateTime(p1.LogoutTime),
			Online = p1.Online,
			CharSimpleInfo = _0024vyb(p1.CharSimpleInfo),
			EquipTitleId = p1.EquipTitleId
		};
		if (friendAidCharSimpleInfo.CharSimpleInfo != null)
		{
			friendAidCharSimpleInfo.CharId = friendAidCharSimpleInfo.CharSimpleInfo.CharId;
			friendAidCharSimpleInfo.BattlePower = friendAidCharSimpleInfo.CharSimpleInfo.BattlePower;
		}
		return friendAidCharSimpleInfo;
	}

	public static ProFundInfo _0024GAB(FundInfo p1)
	{
		ProFundInfo proFundInfo = new ProFundInfo();
		proFundInfo.Id = p1.Id;
		proFundInfo.IsActive = p1.IsActive;
		proFundInfo.SignDayCount = p1.SignDayCount;
		foreach (int alreadyGotRewardId in p1.AlreadyGotRewardIds)
		{
			proFundInfo.AlreadyGotRewardIds.Add(alreadyGotRewardId);
		}
		return proFundInfo;
	}

	public static FundInfo _0024hAB(ProFundInfo p1)
	{
		FundInfo fundInfo = new FundInfo();
		fundInfo.Id = p1.Id;
		fundInfo.IsActive = p1.IsActive;
		fundInfo.SignDayCount = p1.SignDayCount;
		foreach (int alreadyGotRewardId in p1.AlreadyGotRewardIds)
		{
			fundInfo.AlreadyGotRewardIds.Add(alreadyGotRewardId);
		}
		return fundInfo;
	}

	public static ProGDTribulationEntryInfo _0024HAB(GDTribulationEntryInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProGDTribulationEntryInfo proGDTribulationEntryInfo = new ProGDTribulationEntryInfo();
		proGDTribulationEntryInfo.Id = p1.Id;
		proGDTribulationEntryInfo.ResidentConverted = p1.ResidentConverted;
		foreach (KeyValuePair<int, GDTribulationLevelInfo> levelInfo in p1.LevelInfos)
		{
			ProGDTribulationLevelInfo proGDTribulationLevelInfo = _0024IAB(levelInfo.Value);
			if (proGDTribulationLevelInfo != null)
			{
				proGDTribulationEntryInfo.LevelInfos.Add(proGDTribulationLevelInfo);
			}
		}
		proGDTribulationEntryInfo.BossBattleTotleScoreMax = p1.BossBattleTotalScoreMax;
		proGDTribulationEntryInfo.BossBattleGetCreditStage = p1.BossBattleGetCreditStage;
		foreach (KeyValuePair<int, GDTribulationSPCharInfo> sPCharInfo in p1.SPCharInfos)
		{
			ProGDTribulationSPCharInfo proGDTribulationSPCharInfo = _0024JAB(sPCharInfo.Value);
			if (proGDTribulationSPCharInfo != null)
			{
				proGDTribulationEntryInfo.SPCharInfos.Add(proGDTribulationSPCharInfo);
			}
		}
		proGDTribulationEntryInfo.UnlockFaBaoSlotIds.AddRange(p1.UnlockFaBaoSlotIds);
		proGDTribulationEntryInfo.FaBaoPointTotal = p1.FaBaoPointTotal;
		proGDTribulationEntryInfo.FaBaoPointUsed = p1.FaBaoPointUsed;
		proGDTribulationEntryInfo.StartTime = p1.StartTime.Ticks;
		proGDTribulationEntryInfo.FaBaoPointLastFreshTime = p1.FaBaoPointLastFreshTime.Ticks;
		proGDTribulationEntryInfo.FaBaoPointGiveTimes = p1.FaBaoPointGiveTimes;
		proGDTribulationEntryInfo.FaBaoLevel = p1.FaBaoLevel;
		proGDTribulationEntryInfo.LeaderCharId = p1.LeaderCharId;
		foreach (KeyValuePair<int, int> strengthLevelInfo in p1.StrengthLevelInfos)
		{
			ProDictionary item = new ProDictionary
			{
				Key = strengthLevelInfo.Key,
				Value = strengthLevelInfo.Value
			};
			proGDTribulationEntryInfo.StrengthLevelInfos.Add(item);
		}
		return proGDTribulationEntryInfo;
	}

	public static GDTribulationEntryInfo _0024iAB(ProGDTribulationEntryInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = new GDTribulationEntryInfo(p1.Id);
		gDTribulationEntryInfo.ResidentConverted = p1.ResidentConverted;
		foreach (ProGDTribulationLevelInfo levelInfo in p1.LevelInfos)
		{
			GDTribulationLevelInfo gDTribulationLevelInfo = _0024jAB(levelInfo);
			if (gDTribulationLevelInfo != null)
			{
				gDTribulationEntryInfo.LevelInfos.set_Item(gDTribulationLevelInfo.LevelID, gDTribulationLevelInfo);
			}
		}
		gDTribulationEntryInfo.BossBattleTotalScoreMax = p1.BossBattleTotleScoreMax;
		gDTribulationEntryInfo.BossBattleGetCreditStage = p1.BossBattleGetCreditStage;
		foreach (ProGDTribulationSPCharInfo sPCharInfo in p1.SPCharInfos)
		{
			GDTribulationSPCharInfo gDTribulationSPCharInfo = _0024kAB(sPCharInfo);
			if (gDTribulationSPCharInfo != null)
			{
				gDTribulationEntryInfo.SPCharInfos.set_Item(gDTribulationSPCharInfo.CharId, gDTribulationSPCharInfo);
			}
		}
		gDTribulationEntryInfo.UnlockFaBaoSlotIds.AddRange(p1.UnlockFaBaoSlotIds);
		gDTribulationEntryInfo.FaBaoPointTotal = p1.FaBaoPointTotal;
		gDTribulationEntryInfo.FaBaoPointUsed = p1.FaBaoPointUsed;
		gDTribulationEntryInfo.StartTime = new DateTime(p1.StartTime);
		gDTribulationEntryInfo.FaBaoPointLastFreshTime = new DateTime(p1.FaBaoPointLastFreshTime);
		gDTribulationEntryInfo.FaBaoPointGiveTimes = p1.FaBaoPointGiveTimes;
		gDTribulationEntryInfo.FaBaoLevel = p1.FaBaoLevel;
		gDTribulationEntryInfo.LeaderCharId = p1.LeaderCharId;
		foreach (ProDictionary strengthLevelInfo in p1.StrengthLevelInfos)
		{
			gDTribulationEntryInfo.StrengthLevelInfos.set_Item(strengthLevelInfo.Key, strengthLevelInfo.Value);
		}
		return gDTribulationEntryInfo;
	}

	public static ProGDTribulationLevelInfo _0024IAB(GDTribulationLevelInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProGDTribulationLevelInfo proGDTribulationLevelInfo = new ProGDTribulationLevelInfo();
		proGDTribulationLevelInfo.LevelID = p1.LevelID;
		proGDTribulationLevelInfo.FirstPass = p1.FirstPass;
		foreach (KeyValuePair<int, bool> limitTreasureInfo in p1.LimitTreasureInfos)
		{
			ProInt2BoolPair proInt2BoolPair = new ProInt2BoolPair();
			proInt2BoolPair.Key = limitTreasureInfo.Key;
			proInt2BoolPair.Value = limitTreasureInfo.Value;
			proGDTribulationLevelInfo.LimitTreasureInfos.Add(proInt2BoolPair);
		}
		foreach (GDTribulationBattleRecordInfo battleRecordInfo in p1.BattleRecordInfos)
		{
			ProGDTribulationBattleRecordInfo proGDTribulationBattleRecordInfo = _0024KAB(battleRecordInfo);
			if (proGDTribulationBattleRecordInfo != null)
			{
				proGDTribulationLevelInfo.BattleRecordInfos.Add(proGDTribulationBattleRecordInfo);
			}
		}
		return proGDTribulationLevelInfo;
	}

	public static GDTribulationLevelInfo _0024jAB(ProGDTribulationLevelInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		GDTribulationLevelInfo gDTribulationLevelInfo = new GDTribulationLevelInfo(p1.LevelID);
		gDTribulationLevelInfo.FirstPass = p1.FirstPass;
		foreach (ProInt2BoolPair limitTreasureInfo in p1.LimitTreasureInfos)
		{
			gDTribulationLevelInfo.LimitTreasureInfos.set_Item(limitTreasureInfo.Key, limitTreasureInfo.Value);
		}
		foreach (ProGDTribulationBattleRecordInfo battleRecordInfo in p1.BattleRecordInfos)
		{
			GDTribulationBattleRecordInfo gDTribulationBattleRecordInfo = _0024lAB(battleRecordInfo);
			if (gDTribulationBattleRecordInfo != null)
			{
				gDTribulationLevelInfo.BattleRecordInfos.Add(gDTribulationBattleRecordInfo);
			}
		}
		return gDTribulationLevelInfo;
	}

	public static ProGDTribulationSPCharInfo _0024JAB(GDTribulationSPCharInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProGDTribulationSPCharInfo proGDTribulationSPCharInfo = new ProGDTribulationSPCharInfo();
		proGDTribulationSPCharInfo.CharId = p1.CharId;
		proGDTribulationSPCharInfo.UpInnerCosts = p1.UpInnerCosts;
		proGDTribulationSPCharInfo.Study3CActiveSkillIds.AddRange(p1.Study3CActiveSkillIds);
		proGDTribulationSPCharInfo.Study3CPassiveSkillIds.AddRange(p1.Study3CPassiveSkillIds);
		proGDTribulationSPCharInfo.TreasureIdEquiped = p1.TreasureIdEquiped;
		return proGDTribulationSPCharInfo;
	}

	public static GDTribulationSPCharInfo _0024kAB(ProGDTribulationSPCharInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		GDTribulationSPCharInfo gDTribulationSPCharInfo = new GDTribulationSPCharInfo(p1.CharId);
		gDTribulationSPCharInfo.UpInnerCosts = p1.UpInnerCosts;
		gDTribulationSPCharInfo.Study3CActiveSkillIds.AddRange(p1.Study3CActiveSkillIds);
		gDTribulationSPCharInfo.Study3CPassiveSkillIds.AddRange(p1.Study3CPassiveSkillIds);
		gDTribulationSPCharInfo.TreasureIdEquiped = p1.TreasureIdEquiped;
		return gDTribulationSPCharInfo;
	}

	public static ProGDTribulationBattleRecordInfo _0024KAB(GDTribulationBattleRecordInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProGDTribulationBattleRecordInfo proGDTribulationBattleRecordInfo = new ProGDTribulationBattleRecordInfo();
		foreach (CharSimpleInfo charInfo in p1.CharInfos)
		{
			ProCharSimpleInfo proCharSimpleInfo = _0024Vyb(charInfo);
			if (proCharSimpleInfo != null)
			{
				proGDTribulationBattleRecordInfo.CharInfos.Add(proCharSimpleInfo);
			}
		}
		foreach (PlayerTeamBattleFormationInfo.ReInforceItem reInforceSkill in p1.ReInforceSkills)
		{
			ProPlayerTeamBattleFormationReInforceItem proPlayerTeamBattleFormationReInforceItem = _0024axb(reInforceSkill);
			if (proPlayerTeamBattleFormationReInforceItem != null)
			{
				proGDTribulationBattleRecordInfo.ReInforceSkills.Add(proPlayerTeamBattleFormationReInforceItem);
			}
		}
		proGDTribulationBattleRecordInfo.Difficulty = p1.Difficulty;
		foreach (KeyValuePair<int, int> sPCharId in p1.SPCharIds)
		{
			ProDictionary proDictionary = new ProDictionary();
			proDictionary.Key = sPCharId.Key;
			proDictionary.Value = sPCharId.Value;
			proGDTribulationBattleRecordInfo.SPCharIds.Add(proDictionary);
		}
		proGDTribulationBattleRecordInfo.Score = p1.Score;
		proGDTribulationBattleRecordInfo.TurnCount = p1.TurnCount;
		proGDTribulationBattleRecordInfo.DiedCharNum = p1.DiedCharNum;
		return proGDTribulationBattleRecordInfo;
	}

	public static GDTribulationBattleRecordInfo _0024lAB(ProGDTribulationBattleRecordInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		GDTribulationBattleRecordInfo gDTribulationBattleRecordInfo = new GDTribulationBattleRecordInfo();
		foreach (ProCharSimpleInfo charInfo in p1.CharInfos)
		{
			CharSimpleInfo charSimpleInfo = _0024vyb(charInfo);
			if (charSimpleInfo != null)
			{
				gDTribulationBattleRecordInfo.CharInfos.Add(charSimpleInfo);
			}
		}
		foreach (ProPlayerTeamBattleFormationReInforceItem reInforceSkill in p1.ReInforceSkills)
		{
			PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem = _0024ZWb(reInforceSkill);
			if (reInforceItem != null)
			{
				gDTribulationBattleRecordInfo.ReInforceSkills.Add(reInforceItem);
			}
		}
		gDTribulationBattleRecordInfo.Difficulty = p1.Difficulty;
		foreach (ProDictionary sPCharId in p1.SPCharIds)
		{
			gDTribulationBattleRecordInfo.SPCharIds.set_Item(sPCharId.Key, sPCharId.Value);
		}
		gDTribulationBattleRecordInfo.Score = p1.Score;
		gDTribulationBattleRecordInfo.TurnCount = p1.TurnCount;
		gDTribulationBattleRecordInfo.DiedCharNum = p1.DiedCharNum;
		return gDTribulationBattleRecordInfo;
	}

	public static BattleRecordGDTribulationExtraInfo _0024LAB(ProBattleRecordGDTribulationExtraInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new BattleRecordGDTribulationExtraInfo
		{
			m_entryId = p1.EntryId,
			m_levelId = p1.LevelId,
			m_leaderCharId = p1.LeaderCharId
		};
	}

	public static ProBattleRecordGDTribulationExtraInfo _0024mAB(BattleRecordGDTribulationExtraInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProBattleRecordGDTribulationExtraInfo
		{
			EntryId = p1.m_entryId,
			LevelId = p1.m_levelId,
			LeaderCharId = p1.m_leaderCharId
		};
	}

	public static ProGDTribulationBossBattleCompletedInfo _0024MAB(GDTribulationBossBattleCompletedInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProGDTribulationBossBattleCompletedInfo proGDTribulationBossBattleCompletedInfo = new ProGDTribulationBossBattleCompletedInfo();
		foreach (KeyValuePair<int, List<GDTribulationBattleRecordInfo>> levelRecordInfo in p1.LevelRecordInfos)
		{
			List<GDTribulationBattleRecordInfo> value = levelRecordInfo.Value;
			if (value == null || value.Count <= 0)
			{
				continue;
			}
			ProGDTribulationLevelSampleInfo proGDTribulationLevelSampleInfo = new ProGDTribulationLevelSampleInfo();
			proGDTribulationLevelSampleInfo.LevelID = levelRecordInfo.Key;
			foreach (GDTribulationBattleRecordInfo item in value)
			{
				ProGDTribulationBattleRecordInfo proGDTribulationBattleRecordInfo = _0024KAB(item);
				if (proGDTribulationBattleRecordInfo != null)
				{
					proGDTribulationLevelSampleInfo.BattleRecordInfos.Add(proGDTribulationBattleRecordInfo);
				}
			}
			if (proGDTribulationLevelSampleInfo.BattleRecordInfos.Count > 0)
			{
				proGDTribulationBossBattleCompletedInfo.LevelRecordInfos.Add(proGDTribulationLevelSampleInfo);
			}
		}
		return proGDTribulationBossBattleCompletedInfo;
	}

	public static GDTribulationBossBattleCompletedInfo _0024nAB(ProGDTribulationBossBattleCompletedInfo p1, int p2, string p3)
	{
		if (p1 == null)
		{
			return null;
		}
		GDTribulationBossBattleCompletedInfo gDTribulationBossBattleCompletedInfo = new GDTribulationBossBattleCompletedInfo();
		gDTribulationBossBattleCompletedInfo.EntryId = p2;
		gDTribulationBossBattleCompletedInfo.UserId = p3;
		foreach (ProGDTribulationLevelSampleInfo levelRecordInfo in p1.LevelRecordInfos)
		{
			if (levelRecordInfo == null || levelRecordInfo.BattleRecordInfos.Count <= 0)
			{
				continue;
			}
			List<GDTribulationBattleRecordInfo> list = new List<GDTribulationBattleRecordInfo>();
			foreach (ProGDTribulationBattleRecordInfo battleRecordInfo in levelRecordInfo.BattleRecordInfos)
			{
				GDTribulationBattleRecordInfo gDTribulationBattleRecordInfo = _0024lAB(battleRecordInfo);
				if (gDTribulationBattleRecordInfo != null)
				{
					list.Add(gDTribulationBattleRecordInfo);
				}
			}
			if (list.Count > 0)
			{
				gDTribulationBossBattleCompletedInfo.LevelRecordInfos.set_Item(levelRecordInfo.LevelID, list);
			}
		}
		return gDTribulationBossBattleCompletedInfo;
	}

	public static GDTribulationChallengeActInfo _0024NAB(ProGDTribulationChallengeActInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new GDTribulationChallengeActInfo
		{
			RewardGet = p1.RewardGet,
			HisTurnCount = p1.HisTurnCount,
			PassOne = p1.PassOne
		};
	}

	public static ProGDTribulationChallengeActInfo _0024oAB(GDTribulationChallengeActInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProGDTribulationChallengeActInfo
		{
			RewardGet = p1.RewardGet,
			HisTurnCount = p1.HisTurnCount,
			PassOne = p1.PassOne
		};
	}

	public static ProGameSessionInitInfo _0024OAB(GameSessionInitInfo p1, bool p2 = false)
	{
		ProGameSessionInitInfo proGameSessionInitInfo = new ProGameSessionInitInfo();
		proGameSessionInitInfo.BattleType = (int)p1.BattleType;
		proGameSessionInitInfo.BattleParams.AddRange(p1.BattleParams);
		proGameSessionInitInfo.BattleSceneId = p1.BattleSceneId;
		proGameSessionInitInfo.BattleRandomSeed = p1.BattleRandomSeed;
		proGameSessionInitInfo.FormationInfos.AddRange(_0024SWb(p1.Formations));
		proGameSessionInitInfo.ControllerInfos.AddRange(_0024QAB(p1.ControllerInfos, p2));
		proGameSessionInitInfo.PublicBoxPlayerCount = p1.PublicBoxPlayerCount;
		foreach (PlayerEnvironmentInfo playerEnvInfo in p1.PlayerEnvInfos)
		{
			proGameSessionInitInfo.PlayerEnvInfos.Add(_0024jxb(playerEnvInfo));
		}
		proGameSessionInitInfo.TeamType = (int)p1.TeamType;
		proGameSessionInitInfo.TeamId = p1.TeamId;
		if (p1.AttackBattleAssistIds != null && p1.AttackBattleAssistIds.Count > 0)
		{
			proGameSessionInitInfo.AttackBattleAssistIds.AddRange(p1.AttackBattleAssistIds);
		}
		if (p1.DefendBattleAssistIds != null && p1.DefendBattleAssistIds.Count > 0)
		{
			proGameSessionInitInfo.DefendBattleAssistIds.AddRange(p1.DefendBattleAssistIds);
		}
		if (p1.BattleParamExts != null)
		{
			foreach (KeyValuePair<GameInitParamType, int> battleParamExt in p1.BattleParamExts)
			{
				proGameSessionInitInfo.BattleParamExts.set_Item((int)battleParamExt.Key, battleParamExt.Value);
			}
		}
		return proGameSessionInitInfo;
	}

	public static GameSessionInitInfo _0024pAB(ProGameSessionInitInfo p1)
	{
		GameSessionInitInfo gameSessionInitInfo = new GameSessionInitInfo();
		gameSessionInitInfo.BattleType = (BattleType)p1.BattleType;
		gameSessionInitInfo.BattleParams.AddRange(p1.BattleParams);
		gameSessionInitInfo.BattleSceneId = p1.BattleSceneId;
		gameSessionInitInfo.BattleRandomSeed = p1.BattleRandomSeed;
		gameSessionInitInfo.Formations = _0024sWb(p1.FormationInfos);
		gameSessionInitInfo.ControllerInfos = _0024rAB(p1.ControllerInfos);
		gameSessionInitInfo.PlayerEnvInfos = new List<PlayerEnvironmentInfo>();
		foreach (ProPlayerEnvironmentInfo playerEnvInfo in p1.PlayerEnvInfos)
		{
			gameSessionInitInfo.PlayerEnvInfos.Add(_0024Jxb(playerEnvInfo));
		}
		gameSessionInitInfo.TeamType = (TeamType)p1.TeamType;
		gameSessionInitInfo.TeamId = p1.TeamId;
		gameSessionInitInfo.PublicBoxPlayerCount = p1.PublicBoxPlayerCount;
		if (p1.AttackBattleAssistIds != null && p1.AttackBattleAssistIds.Count > 0)
		{
			gameSessionInitInfo.AttackBattleAssistIds = new List<int>();
			gameSessionInitInfo.AttackBattleAssistIds.AddRange(p1.AttackBattleAssistIds);
		}
		if (p1.DefendBattleAssistIds != null && p1.DefendBattleAssistIds.Count > 0)
		{
			gameSessionInitInfo.DefendBattleAssistIds = new List<int>();
			gameSessionInitInfo.DefendBattleAssistIds.AddRange(p1.DefendBattleAssistIds);
		}
		foreach (KeyValuePair<int, int> battleParamExt in p1.BattleParamExts)
		{
			gameSessionInitInfo.BattleParamExts.set_Item((GameInitParamType)battleParamExt.Key, battleParamExt.Value);
		}
		return gameSessionInitInfo;
	}

	public static ProGameSessionControllerBasicInfo _0024PAB(GameSessionControllerBasicInfo p1)
	{
		return new ProGameSessionControllerBasicInfo
		{
			ControllerId = (int)p1.ControllerId,
			IsRobot = p1.IsRobot,
			HeadIcon = p1.HeadIcon,
			Level = p1.Level,
			Name = p1.Name,
			UserId = p1.UserId,
			EquipTitleId = p1.EquipTitleId,
			BattleShowIcon = p1.BattleShowIcon
		};
	}

	public static GameSessionControllerBasicInfo _0024qAB(ProGameSessionControllerBasicInfo p1)
	{
		return new GameSessionControllerBasicInfo
		{
			ControllerId = (ControllerId)p1.ControllerId,
			IsRobot = p1.IsRobot,
			HeadIcon = p1.HeadIcon,
			Level = p1.Level,
			Name = p1.Name,
			UserId = p1.UserId,
			EquipTitleId = p1.EquipTitleId,
			BattleShowIcon = p1.BattleShowIcon
		};
	}

	public static IEnumerable<ProGameSessionControllerInfo> _0024QAB(IEnumerable<GameSessionControllerInfo> p1, bool p2)
	{
		List<ProGameSessionControllerInfo> list = new List<ProGameSessionControllerInfo>(p1.Count());
		foreach (GameSessionControllerInfo item in p1)
		{
			list.Add(_0024RAB(item, p2));
		}
		return list;
	}

	public static List<GameSessionControllerInfo> _0024rAB(IEnumerable<ProGameSessionControllerInfo> p1)
	{
		List<GameSessionControllerInfo> list = new List<GameSessionControllerInfo>(p1.Count());
		foreach (ProGameSessionControllerInfo item in p1)
		{
			list.Add(_0024sAB(item));
		}
		return list;
	}

	public static ProGameSessionControllerInfo _0024RAB(GameSessionControllerInfo p1, bool p2)
	{
		ProGameSessionControllerInfo proGameSessionControllerInfo = new ProGameSessionControllerInfo();
		proGameSessionControllerInfo.BasicInfo = _0024PAB(p1.BasicInfo);
		proGameSessionControllerInfo.ExtraInfoType = p1.ExtraInfoType;
		if (p1.ExtraInfoType == 1)
		{
			RawPeakArenaExtraInfo rawPeakArenaExtraInfo = p1.ExtraInfo as RawPeakArenaExtraInfo;
			ProRawPeakArenaExtraInfo proExtraInfo = new ProRawPeakArenaExtraInfo
			{
				Rank = rawPeakArenaExtraInfo.Rank,
				Grade = rawPeakArenaExtraInfo.Grade,
				Score = rawPeakArenaExtraInfo.Score,
				Star = rawPeakArenaExtraInfo.Star,
				WaitingTime = rawPeakArenaExtraInfo.WaitingTime,
				MatchWinCount = rawPeakArenaExtraInfo.MatchWinCount
			};
			if (rawPeakArenaExtraInfo.AchieveTagIds != null)
			{
				proExtraInfo.AchieveTagIds.AddRange(rawPeakArenaExtraInfo.AchieveTagIds);
			}
			if (p2)
			{
				rawPeakArenaExtraInfo.SelfPlayerBox.ForEach((CharInstanceInfo p3) =>
				{
					proExtraInfo.SelfPlayerBox.Add(_0024cxb(p3));
				});
				rawPeakArenaExtraInfo.PublicPlayerBox.ForEach((CharInstanceInfo p3) =>
				{
					proExtraInfo.PublicPlayerBox.Add(_0024cxb(p3));
				});
				rawPeakArenaExtraInfo.PrepareTeamBox.ForEach((CharInstanceInfo p3) =>
				{
					proExtraInfo.PrepareTeamBox.Add(_0024cxb(p3));
				});
			}
			else
			{
				rawPeakArenaExtraInfo.SelfPlayerBox.ForEach((CharInstanceInfo p3) =>
				{
					proExtraInfo.SelfPlayerBox.Add(_0024Bxb(p3));
				});
				rawPeakArenaExtraInfo.PublicPlayerBox.ForEach((CharInstanceInfo p3) =>
				{
					proExtraInfo.PublicPlayerBox.Add(_0024Bxb(p3));
				});
				rawPeakArenaExtraInfo.PrepareTeamBox.ForEach((CharInstanceInfo p3) =>
				{
					proExtraInfo.PrepareTeamBox.Add(_0024Bxb(p3));
				});
			}
			rawPeakArenaExtraInfo.AllPublicPlayerBox.ForEach((CharInstanceInfo p3) =>
			{
				proExtraInfo.AllPublicPlayerBox.Add(_0024Bxb(p3));
			});
			proExtraInfo.InitSelfCharIds.AddRange(rawPeakArenaExtraInfo.InitSelfCharIds);
			proExtraInfo.InitPublicCharIds.AddRange(rawPeakArenaExtraInfo.InitPublicCharIds);
			proExtraInfo.InitPrepareCharIds.AddRange(rawPeakArenaExtraInfo.InitPrepareCharIds);
			proGameSessionControllerInfo.ExtraInfo = proExtraInfo.ToByteArray();
		}
		else if (p1.ExtraInfoType == 2)
		{
			RawPeakArenaLobbyExtraInfo rawPeakArenaLobbyExtraInfo = p1.ExtraInfo as RawPeakArenaLobbyExtraInfo;
			ProRawPeakArenaLobbyExtraInfo proExtraInfo2 = new ProRawPeakArenaLobbyExtraInfo();
			if (rawPeakArenaLobbyExtraInfo.AchieveTagIds != null)
			{
				proExtraInfo2.AchieveTagIds.AddRange(rawPeakArenaLobbyExtraInfo.AchieveTagIds);
			}
			proExtraInfo2.Grade = rawPeakArenaLobbyExtraInfo.Grade;
			proExtraInfo2.Score = rawPeakArenaLobbyExtraInfo.Score;
			proExtraInfo2.Star = rawPeakArenaLobbyExtraInfo.Star;
			if (p2)
			{
				rawPeakArenaLobbyExtraInfo.SelfPlayerBox.ForEach((CharInstanceInfo p3) =>
				{
					proExtraInfo2.SelfPlayerBox.Add(_0024cxb(p3));
				});
			}
			else
			{
				rawPeakArenaLobbyExtraInfo.SelfPlayerBox.ForEach((CharInstanceInfo p3) =>
				{
					proExtraInfo2.SelfPlayerBox.Add(_0024Bxb(p3));
				});
			}
			if (rawPeakArenaLobbyExtraInfo.IgnoreCharIds != null)
			{
				proExtraInfo2.IgnoreCharIds.AddRange(rawPeakArenaLobbyExtraInfo.IgnoreCharIds);
			}
			proGameSessionControllerInfo.ExtraInfo = proExtraInfo2.ToByteArray();
		}
		return proGameSessionControllerInfo;
	}

	public static GameSessionControllerInfo _0024sAB(ProGameSessionControllerInfo p1)
	{
		GameSessionControllerInfo gameSessionControllerInfo = new GameSessionControllerInfo();
		gameSessionControllerInfo.BasicInfo = _0024qAB(p1.BasicInfo);
		gameSessionControllerInfo.ExtraInfoType = p1.ExtraInfoType;
		if (gameSessionControllerInfo.ExtraInfoType == 1)
		{
			ProRawPeakArenaExtraInfo proRawPeakArenaExtraInfo = _0024HWb<ProRawPeakArenaExtraInfo>(p1.ExtraInfo);
			RawPeakArenaExtraInfo extraInfo = new RawPeakArenaExtraInfo
			{
				Rank = proRawPeakArenaExtraInfo.Rank,
				Grade = proRawPeakArenaExtraInfo.Grade,
				Score = proRawPeakArenaExtraInfo.Score,
				Star = proRawPeakArenaExtraInfo.Star,
				WaitingTime = proRawPeakArenaExtraInfo.WaitingTime,
				MatchWinCount = proRawPeakArenaExtraInfo.MatchWinCount
			};
			extraInfo.AchieveTagIds.AddRange(proRawPeakArenaExtraInfo.AchieveTagIds);
			proRawPeakArenaExtraInfo.SelfPlayerBox.ForEach((ProCharInstanceInfo p2) =>
			{
				extraInfo.SelfPlayerBox.Add(_0024Cxb(p2));
			});
			proRawPeakArenaExtraInfo.PublicPlayerBox.ForEach((ProCharInstanceInfo p2) =>
			{
				extraInfo.PublicPlayerBox.Add(_0024Cxb(p2));
			});
			proRawPeakArenaExtraInfo.PrepareTeamBox.ForEach((ProCharInstanceInfo p2) =>
			{
				extraInfo.PrepareTeamBox.Add(_0024Cxb(p2));
			});
			proRawPeakArenaExtraInfo.AllPublicPlayerBox.ForEach((ProCharInstanceInfo p2) =>
			{
				extraInfo.AllPublicPlayerBox.Add(_0024Cxb(p2));
			});
			extraInfo.InitSelfCharIds.AddRange(proRawPeakArenaExtraInfo.InitSelfCharIds);
			extraInfo.InitPublicCharIds.AddRange(proRawPeakArenaExtraInfo.InitPublicCharIds);
			extraInfo.InitPrepareCharIds.AddRange(proRawPeakArenaExtraInfo.InitPrepareCharIds);
			gameSessionControllerInfo.ExtraInfo = extraInfo;
		}
		else if (gameSessionControllerInfo.ExtraInfoType == 2)
		{
			ProRawPeakArenaLobbyExtraInfo proRawPeakArenaLobbyExtraInfo = _0024HWb<ProRawPeakArenaLobbyExtraInfo>(p1.ExtraInfo);
			RawPeakArenaLobbyExtraInfo extraInfo2 = new RawPeakArenaLobbyExtraInfo();
			extraInfo2.AchieveTagIds.AddRange(proRawPeakArenaLobbyExtraInfo.AchieveTagIds);
			extraInfo2.Grade = proRawPeakArenaLobbyExtraInfo.Grade;
			extraInfo2.Score = proRawPeakArenaLobbyExtraInfo.Score;
			extraInfo2.Star = proRawPeakArenaLobbyExtraInfo.Star;
			extraInfo2.IgnoreCharIds.AddRange(proRawPeakArenaLobbyExtraInfo.IgnoreCharIds);
			proRawPeakArenaLobbyExtraInfo.SelfPlayerBox.ForEach((ProCharInstanceInfo p2) =>
			{
				extraInfo2.SelfPlayerBox.Add(_0024Cxb(p2));
			});
			gameSessionControllerInfo.ExtraInfo = extraInfo2;
		}
		return gameSessionControllerInfo;
	}

	public static ProGiftStoreItem _0024SAB(GiftStoreItem p1)
	{
		return new ProGiftStoreItem
		{
			BoughtNums = p1.BoughtNum,
			GoodsId = p1.Id,
			NextFlushTime = p1.NextRefreshTime.Ticks,
			BoughtTime = p1.BoughtTime.Ticks
		};
	}

	public static GiftStoreItem _0024tAB(ProGiftStoreItem p1)
	{
		return new GiftStoreItem
		{
			BoughtNum = p1.BoughtNums,
			Id = p1.GoodsId,
			NextRefreshTime = new DateTime(p1.NextFlushTime),
			BoughtTime = new DateTime(p1.BoughtTime)
		};
	}

	public static ProOrderReward _0024TAB(OrderReward p1)
	{
		ProOrderReward proOrderReward = new ProOrderReward();
		proOrderReward.OrderId = p1.Id;
		proOrderReward.Rewards.AddRange(_0024bWb(p1.Rewards));
		return proOrderReward;
	}

	public static OrderReward _0024uAB(ProOrderReward p1)
	{
		OrderReward orderReward = new OrderReward
		{
			Id = p1.OrderId
		};
		foreach (ProItemInfo reward in p1.Rewards)
		{
			ItemInfo item = new ItemInfo
			{
				ItemType = (ItemType)reward.ItemType,
				ItemId = reward.ID,
				Count = reward.Count
			};
			orderReward.Rewards.Add(item);
		}
		return orderReward;
	}

	public static GlobalMissionInfo _0024UAB(ProGlobalMissionInfo p1)
	{
		return new GlobalMissionInfo
		{
			Id = p1.Id,
			Progress = p1.Progress
		};
	}

	public static ProGlobalMissionInfo _0024vAB(GlobalMissionInfo p1)
	{
		return new ProGlobalMissionInfo
		{
			Id = p1.Id,
			Progress = p1.Progress
		};
	}

	public static GuildBattleEntityBasicInfo _0024VAB(ProGuildBattleEntityBasicInfo p1)
	{
		GuildBattleEntityBasicInfo guildBattleEntityBasicInfo = new GuildBattleEntityBasicInfo();
		guildBattleEntityBasicInfo.GuildInfo = _0024FeB(p1.GuildInfo);
		guildBattleEntityBasicInfo.GradeScore = p1.GradeScore;
		guildBattleEntityBasicInfo._0024Tjb(p1.Version);
		return guildBattleEntityBasicInfo;
	}

	public static ProGuildBattleEntityBasicInfo _0024wAB(GuildBattleEntityBasicInfo p1)
	{
		return new ProGuildBattleEntityBasicInfo
		{
			Version = p1.Version,
			GuildInfo = _0024geB(p1.GuildInfo),
			GradeScore = p1.GradeScore
		};
	}

	public static GuildBattleEntityApplyInfo _0024WAB(ProGuildBattleEntityApplyInfo p1)
	{
		GuildBattleEntityApplyInfo guildBattleEntityApplyInfo = new GuildBattleEntityApplyInfo();
		guildBattleEntityApplyInfo.IsApply = p1.IsApply;
		guildBattleEntityApplyInfo.IsAutoApply = p1.IsAutoApply;
		guildBattleEntityApplyInfo._0024Tjb(p1.Version);
		return guildBattleEntityApplyInfo;
	}

	public static ProGuildBattleEntityApplyInfo _0024xAB(GuildBattleEntityApplyInfo p1)
	{
		return new ProGuildBattleEntityApplyInfo
		{
			IsApply = p1.IsApply,
			IsAutoApply = p1.IsAutoApply,
			Version = p1.Version
		};
	}

	public static GuildBattleEntityBalanceInfo _0024XAB(ProGuildBattleEntityBalanceInfo p1)
	{
		GuildBattleEntityBalanceInfo guildBattleEntityBalanceInfo = new GuildBattleEntityBalanceInfo();
		guildBattleEntityBalanceInfo.LastSeasonRank = p1.LastSeasonRank;
		guildBattleEntityBalanceInfo.LastSeasonGradeScore = p1.LastSeasonGradeScore;
		guildBattleEntityBalanceInfo.GetRewardState = (GuildBattleGetRewardState)p1.GetRewardState;
		guildBattleEntityBalanceInfo.GradeProtectUseTimes = p1.GradeProtectUseTimes;
		guildBattleEntityBalanceInfo._0024Tjb(p1.Version);
		return guildBattleEntityBalanceInfo;
	}

	public static ProGuildBattleEntityBalanceInfo _0024yAB(GuildBattleEntityBalanceInfo p1)
	{
		return new ProGuildBattleEntityBalanceInfo
		{
			Version = p1.Version,
			LastSeasonRank = p1.LastSeasonRank,
			LastSeasonGradeScore = p1.LastSeasonGradeScore,
			GetRewardState = (int)p1.GetRewardState,
			GradeProtectUseTimes = p1.GradeProtectUseTimes
		};
	}

	public static GuildBattleEntityStaticInfo _0024YAB(ProGuildBattleEntityStaticInfo p1)
	{
		GuildBattleEntityStaticInfo guildBattleEntityStaticInfo = new GuildBattleEntityStaticInfo();
		if (p1.BasicInfo != null)
		{
			guildBattleEntityStaticInfo.BasicInfo = _0024VAB(p1.BasicInfo);
		}
		if (p1.ApplyInfo != null)
		{
			guildBattleEntityStaticInfo.ApplyInfo = _0024WAB(p1.ApplyInfo);
		}
		if (p1.BalanceInfo != null)
		{
			guildBattleEntityStaticInfo.BalanceInfo = _0024XAB(p1.BalanceInfo);
		}
		return guildBattleEntityStaticInfo;
	}

	public static ProGuildBattleEntityStaticInfo _0024zAB(GuildBattleEntityStaticInfo p1)
	{
		ProGuildBattleEntityStaticInfo proGuildBattleEntityStaticInfo = new ProGuildBattleEntityStaticInfo();
		if (p1.BasicInfo != null)
		{
			proGuildBattleEntityStaticInfo.BasicInfo = _0024wAB(p1.BasicInfo);
		}
		if (p1.ApplyInfo != null)
		{
			proGuildBattleEntityStaticInfo.ApplyInfo = _0024xAB(p1.ApplyInfo);
		}
		return proGuildBattleEntityStaticInfo;
	}

	public static GuildBattleEntitySeasonInfo _0024ZAB(ProGuildBattleEntitySeasonInfo p1)
	{
		GuildBattleEntitySeasonInfo guildBattleEntitySeasonInfo = new GuildBattleEntitySeasonInfo();
		guildBattleEntitySeasonInfo.ConfigId = p1.ConfigId;
		guildBattleEntitySeasonInfo.Stage = (GuildBattleStage)p1.Stage;
		guildBattleEntitySeasonInfo._0024Tjb(p1.Version);
		return guildBattleEntitySeasonInfo;
	}

	public static ProGuildBattleEntitySeasonInfo _0024abB(GuildBattleEntitySeasonInfo p1)
	{
		return new ProGuildBattleEntitySeasonInfo
		{
			Version = p1.Version,
			ConfigId = p1.ConfigId,
			Stage = (int)p1.Stage
		};
	}

	public static GuildBattleEntityScoreInfo _0024AbB(ProGuildBattleEntityScoreInfo p1)
	{
		GuildBattleEntityScoreInfo guildBattleEntityScoreInfo = new GuildBattleEntityScoreInfo();
		guildBattleEntityScoreInfo.Score = p1.Score;
		guildBattleEntityScoreInfo.Distance = p1.Distance;
		guildBattleEntityScoreInfo.LastScoreUpdateTime = new DateTime(p1.LastScoreUpdateTime);
		guildBattleEntityScoreInfo.ReachDestinationTime = new DateTime(p1.ReachDestinationTime);
		guildBattleEntityScoreInfo.LastBattleStageRank = p1.LastBattleStageRank;
		guildBattleEntityScoreInfo.LastBattleStageDistanceAddByFormation = p1.LastBattleStageDistanceAddByFormation;
		guildBattleEntityScoreInfo.SeasonTotalScore = p1.SeasonTotalScore;
		guildBattleEntityScoreInfo._0024Tjb(p1.Version);
		return guildBattleEntityScoreInfo;
	}

	public static ProGuildBattleEntityScoreInfo _0024bbB(GuildBattleEntityScoreInfo p1)
	{
		return new ProGuildBattleEntityScoreInfo
		{
			Version = p1.Version,
			Score = p1.Score,
			Distance = p1.Distance,
			LastScoreUpdateTime = p1.LastScoreUpdateTime.Ticks,
			ReachDestinationTime = p1.ReachDestinationTime.Ticks,
			LastBattleStageRank = p1.LastBattleStageRank,
			LastBattleStageDistanceAddByFormation = p1.LastBattleStageDistanceAddByFormation,
			SeasonTotalScore = p1.SeasonTotalScore
		};
	}

	public static GuildBattleEntityGroupInfo.EntitySummary _0024BbB(ProGuildBattleEntitySummary p1)
	{
		return new GuildBattleEntityGroupInfo.EntitySummary
		{
			GuildInfo = _0024FeB(p1.GuildInfo),
			IsRobot = p1.IsRobot,
			GradeScore = p1.GradeScore,
			Score = p1.Score,
			Distance = p1.Distance,
			LastScoreUpdateTime = new DateTime(p1.LastScoreUpdateTime),
			ReachDestinationTime = new DateTime(p1.ReachDestinationTime),
			DefFormationIndexBreakCount = p1.DefFormationIndexBreakCount,
			SeasonTotalScore = p1.SeasonTotalScore
		};
	}

	public static GuildBattleEntityAttackInstructionInfo _0024cbB(ProGuildBattleEntityAttackInstructionInfo p1)
	{
		GuildBattleEntityAttackInstructionInfo guildBattleEntityAttackInstructionInfo = new GuildBattleEntityAttackInstructionInfo();
		guildBattleEntityAttackInstructionInfo._0024Tjb(p1.Version);
		foreach (KeyValuePair<ulong, int> instruction in p1.Instructions)
		{
			guildBattleEntityAttackInstructionInfo.Instructions.Add(instruction.Key, instruction.Value);
		}
		return guildBattleEntityAttackInstructionInfo;
	}

	public static ProGuildBattleEntityAttackInstructionInfo _0024CbB(GuildBattleEntityAttackInstructionInfo p1)
	{
		ProGuildBattleEntityAttackInstructionInfo proGuildBattleEntityAttackInstructionInfo = new ProGuildBattleEntityAttackInstructionInfo();
		proGuildBattleEntityAttackInstructionInfo.Version = p1.Version;
		foreach (KeyValuePair<ulong, int> instruction in p1.Instructions)
		{
			proGuildBattleEntityAttackInstructionInfo.Instructions.Add(instruction.Key, instruction.Value);
		}
		return proGuildBattleEntityAttackInstructionInfo;
	}

	public static GuildBattleDefFormationSimpleInfo _0024dbB(ProGuildBattleDefFormationSimpleInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		GuildBattleDefFormationSimpleInfo guildBattleDefFormationSimpleInfo = new GuildBattleDefFormationSimpleInfo();
		guildBattleDefFormationSimpleInfo.Index = p1.Index;
		guildBattleDefFormationSimpleInfo.DeployerSummary = _0024waB(p1.DeployerSummary);
		guildBattleDefFormationSimpleInfo.BattlePower = p1.BattlePower;
		guildBattleDefFormationSimpleInfo.CharacterIds.AddRange(p1.CharacterIds);
		guildBattleDefFormationSimpleInfo.DefendTimes = p1.DefendTimes;
		return guildBattleDefFormationSimpleInfo;
	}

	public static ProGuildBattleDefFormationSimpleInfo _0024DbB(GuildBattleDefFormationSimpleInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProGuildBattleDefFormationSimpleInfo proGuildBattleDefFormationSimpleInfo = new ProGuildBattleDefFormationSimpleInfo();
		proGuildBattleDefFormationSimpleInfo.Index = p1.Index;
		proGuildBattleDefFormationSimpleInfo.DeployerSummary = _0024VaB(p1.DeployerSummary);
		proGuildBattleDefFormationSimpleInfo.BattlePower = p1.BattlePower;
		proGuildBattleDefFormationSimpleInfo.CharacterIds.AddRange(p1.CharacterIds);
		proGuildBattleDefFormationSimpleInfo.DefendTimes = p1.DefendTimes;
		return proGuildBattleDefFormationSimpleInfo;
	}

	public static List<GuildBattleDefFormationSimpleInfo> _0024ebB(List<ProGuildBattleDefFormationSimpleInfo> p1)
	{
		List<GuildBattleDefFormationSimpleInfo> list = new List<GuildBattleDefFormationSimpleInfo>();
		int i = 0;
		foreach (ProGuildBattleDefFormationSimpleInfo item in p1)
		{
			GuildBattleDefFormationSimpleInfo guildBattleDefFormationSimpleInfo;
			for (guildBattleDefFormationSimpleInfo = _0024dbB(item); i < guildBattleDefFormationSimpleInfo.Index; i++)
			{
				list.Add(null);
			}
			list.Add(guildBattleDefFormationSimpleInfo);
			i++;
		}
		for (; i < ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildBattleDefFormationCount); i++)
		{
			list.Add(null);
		}
		return list;
	}

	public static List<ProGuildBattleDefFormationSimpleInfo> _0024EbB(List<GuildBattleDefFormationSimpleInfo> p1)
	{
		List<ProGuildBattleDefFormationSimpleInfo> list = new List<ProGuildBattleDefFormationSimpleInfo>();
		foreach (GuildBattleDefFormationSimpleInfo item in p1)
		{
			if (item != null)
			{
				list.Add(_0024DbB(item));
			}
		}
		return list;
	}

	public static GuildBattleDefFormationDetailInfo _0024fbB(ProGuildBattleDefFormationDetailInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		GuildBattleDefFormationDetailInfo guildBattleDefFormationDetailInfo = new GuildBattleDefFormationDetailInfo();
		if (p1.SimpleInfo != null)
		{
			guildBattleDefFormationDetailInfo.SimpleInfo = _0024dbB(p1.SimpleInfo);
		}
		guildBattleDefFormationDetailInfo.BattleAssistId = p1.BattleAssistId;
		foreach (ProPlayerTeamBattleFormationMember actorDetailInfo in p1.ActorDetailInfos)
		{
			guildBattleDefFormationDetailInfo.ActorDetailInfos.Add(_0024vWb(actorDetailInfo));
		}
		return guildBattleDefFormationDetailInfo;
	}

	public static ProGuildBattleDefFormationDetailInfo _0024FbB(GuildBattleDefFormationDetailInfo p1)
	{
		ProGuildBattleDefFormationDetailInfo proGuildBattleDefFormationDetailInfo = new ProGuildBattleDefFormationDetailInfo();
		if (p1 == null)
		{
			return proGuildBattleDefFormationDetailInfo;
		}
		if (p1.SimpleInfo != null)
		{
			proGuildBattleDefFormationDetailInfo.SimpleInfo = _0024DbB(p1.SimpleInfo);
		}
		proGuildBattleDefFormationDetailInfo.BattleAssistId = p1.BattleAssistId;
		foreach (PlayerTeamBattleFormationInfo.Item actorDetailInfo in p1.ActorDetailInfos)
		{
			if (actorDetailInfo != null)
			{
				proGuildBattleDefFormationDetailInfo.ActorDetailInfos.Add(_0024wWb(actorDetailInfo));
			}
		}
		return proGuildBattleDefFormationDetailInfo;
	}

	public static ProGuildBattleSetDefFormationActorInfo _0024gbB(GuildBattleSetDefFormationActorInfo p1)
	{
		ProGuildBattleSetDefFormationActorInfo proGuildBattleSetDefFormationActorInfo = new ProGuildBattleSetDefFormationActorInfo();
		proGuildBattleSetDefFormationActorInfo.CharacterId = p1.CharacterId;
		proGuildBattleSetDefFormationActorInfo.ActionPositionIndex = p1.ActionPositionIndex;
		proGuildBattleSetDefFormationActorInfo.ActionValue = p1.ActionValue;
		proGuildBattleSetDefFormationActorInfo.SelectActiveSkills.AddRange(p1.SelectActiveSkills);
		proGuildBattleSetDefFormationActorInfo.SelectPassiveSkills.AddRange(p1.SelectPassiveSkills);
		return proGuildBattleSetDefFormationActorInfo;
	}

	public static GuildBattleSetDefFormationActorInfo _0024GbB(ProGuildBattleSetDefFormationActorInfo p1)
	{
		GuildBattleSetDefFormationActorInfo guildBattleSetDefFormationActorInfo = new GuildBattleSetDefFormationActorInfo();
		guildBattleSetDefFormationActorInfo.CharacterId = p1.CharacterId;
		guildBattleSetDefFormationActorInfo.ActionPositionIndex = p1.ActionPositionIndex;
		guildBattleSetDefFormationActorInfo.ActionValue = p1.ActionValue;
		guildBattleSetDefFormationActorInfo.SelectActiveSkills.AddRange(p1.SelectActiveSkills);
		guildBattleSetDefFormationActorInfo.SelectPassiveSkills.AddRange(p1.SelectPassiveSkills);
		return guildBattleSetDefFormationActorInfo;
	}

	public static ProGuildBattleSetDefFormationInfo _0024hbB(GuildBattleSetDefFormationInfo p1)
	{
		ProGuildBattleSetDefFormationInfo proGuildBattleSetDefFormationInfo = new ProGuildBattleSetDefFormationInfo();
		proGuildBattleSetDefFormationInfo.BattleAssistId = p1.BattleAssistId;
		if (p1.Actors != null)
		{
			foreach (GuildBattleSetDefFormationActorInfo actor in p1.Actors)
			{
				proGuildBattleSetDefFormationInfo.Actors.Add(_0024gbB(actor));
			}
		}
		return proGuildBattleSetDefFormationInfo;
	}

	public static GuildBattleSetDefFormationInfo _0024HbB(ProGuildBattleSetDefFormationInfo p1)
	{
		GuildBattleSetDefFormationInfo guildBattleSetDefFormationInfo = new GuildBattleSetDefFormationInfo();
		guildBattleSetDefFormationInfo.BattleAssistId = p1.BattleAssistId;
		if (p1.Actors != null)
		{
			foreach (ProGuildBattleSetDefFormationActorInfo actor in p1.Actors)
			{
				guildBattleSetDefFormationInfo.Actors.Add(_0024GbB(actor));
			}
		}
		return guildBattleSetDefFormationInfo;
	}

	public static GuildBattleAttackIndexInfo _0024ibB(ProGuildBattleAttackIndexInfo p1)
	{
		GuildBattleAttackIndexInfo guildBattleAttackIndexInfo = new GuildBattleAttackIndexInfo();
		guildBattleAttackIndexInfo.AttackIdx = p1.AttackIdx;
		guildBattleAttackIndexInfo.AttackTimes = p1.AttackTimes;
		guildBattleAttackIndexInfo.AttackGuildId = p1.AttackGuildId;
		guildBattleAttackIndexInfo.AttackUserId = p1.AttackUserId;
		guildBattleAttackIndexInfo.AttackUserName = p1.AttackUserName;
		guildBattleAttackIndexInfo.LastRecordInstanceId = p1.LastRecordInstanceId;
		guildBattleAttackIndexInfo.AttackCrystalLostHpPercentList.Clear();
		guildBattleAttackIndexInfo.AttackCrystalLostHpPercentList.AddRange(p1.AttackCrystalLostHpPercentList);
		foreach (int item in p1.AttackCharacterKilledSet)
		{
			guildBattleAttackIndexInfo.AttackCharacterKilledSet.Add(item);
		}
		return guildBattleAttackIndexInfo;
	}

	public static ProGuildBattleAttackIndexInfo _0024IbB(GuildBattleAttackIndexInfo p1)
	{
		ProGuildBattleAttackIndexInfo proGuildBattleAttackIndexInfo = new ProGuildBattleAttackIndexInfo();
		proGuildBattleAttackIndexInfo.AttackIdx = p1.AttackIdx;
		proGuildBattleAttackIndexInfo.AttackTimes = p1.AttackTimes;
		proGuildBattleAttackIndexInfo.AttackGuildId = p1.AttackGuildId;
		proGuildBattleAttackIndexInfo.AttackUserId = p1.AttackUserId;
		proGuildBattleAttackIndexInfo.AttackUserName = p1.AttackUserName;
		proGuildBattleAttackIndexInfo.LastRecordInstanceId = p1.LastRecordInstanceId;
		proGuildBattleAttackIndexInfo.AttackCrystalLostHpPercentList.AddRange(p1.AttackCrystalLostHpPercentList);
		foreach (int item in p1.AttackCharacterKilledSet)
		{
			proGuildBattleAttackIndexInfo.AttackCharacterKilledSet.Add(item);
		}
		return proGuildBattleAttackIndexInfo;
	}

	public static GuildBattleEntityAttackInfo _0024jbB(ProGuildBattleEntityAttackInfo p1)
	{
		GuildBattleEntityAttackInfo guildBattleEntityAttackInfo = new GuildBattleEntityAttackInfo();
		guildBattleEntityAttackInfo._0024Tjb(p1.Version);
		guildBattleEntityAttackInfo.AttackIndexInfo = _0024ibB(p1.AttackIndexInfo);
		return guildBattleEntityAttackInfo;
	}

	public static ProGuildBattleEntityAttackInfo _0024JbB(GuildBattleEntityAttackInfo p1)
	{
		return new ProGuildBattleEntityAttackInfo
		{
			Version = p1.Version,
			AttackIndexInfo = _0024IbB(p1.AttackIndexInfo)
		};
	}

	public static GuildBattleAttackBattleInfo _0024kbB(ProGuildBattleAttackBattleInfo p1)
	{
		GuildBattleAttackBattleInfo guildBattleAttackBattleInfo = new GuildBattleAttackBattleInfo();
		guildBattleAttackBattleInfo.TargetGuildId = p1.TargetGuildId;
		guildBattleAttackBattleInfo.BattleExpiredTime = new DateTime(p1.BattleExpiredTime);
		guildBattleAttackBattleInfo.FormationInfo = _0024fbB(p1.FormationInfo);
		guildBattleAttackBattleInfo.AttackIndexInfo = _0024ibB(p1.AttackIndexInfo);
		guildBattleAttackBattleInfo.TalentTriggers.AddRange(p1.TalentTriggers);
		guildBattleAttackBattleInfo.TalentExtraDropIds.AddRange(p1.TalentExtraDropIds);
		return guildBattleAttackBattleInfo;
	}

	public static ProGuildBattleAttackBattleInfo _0024KbB(GuildBattleAttackBattleInfo p1)
	{
		ProGuildBattleAttackBattleInfo proGuildBattleAttackBattleInfo = new ProGuildBattleAttackBattleInfo();
		proGuildBattleAttackBattleInfo.TargetGuildId = p1.TargetGuildId;
		proGuildBattleAttackBattleInfo.BattleExpiredTime = p1.BattleExpiredTime.Ticks;
		proGuildBattleAttackBattleInfo.FormationInfo = _0024FbB(p1.FormationInfo);
		proGuildBattleAttackBattleInfo.AttackIndexInfo = _0024IbB(p1.AttackIndexInfo);
		proGuildBattleAttackBattleInfo.TalentTriggers.AddRange(p1.TalentTriggers);
		proGuildBattleAttackBattleInfo.TalentExtraDropIds.AddRange(p1.TalentExtraDropIds);
		return proGuildBattleAttackBattleInfo;
	}

	public static GuildExpeditionTeamInfo _0024lbB(ProGuildMemberExpeditionTeamInfo p1)
	{
		GuildExpeditionTeamInfo guildExpeditionTeamInfo = new GuildExpeditionTeamInfo();
		guildExpeditionTeamInfo.ColdState = p1.ColdState;
		guildExpeditionTeamInfo.CharIds.AddRange(p1.CharIds);
		return guildExpeditionTeamInfo;
	}

	public static ProGuildMemberExpeditionTeamInfo _0024LbB(GuildExpeditionTeamInfo p1)
	{
		ProGuildMemberExpeditionTeamInfo proGuildMemberExpeditionTeamInfo = new ProGuildMemberExpeditionTeamInfo();
		proGuildMemberExpeditionTeamInfo.ColdState = p1.ColdState;
		proGuildMemberExpeditionTeamInfo.CharIds.AddRange(p1.CharIds);
		return proGuildMemberExpeditionTeamInfo;
	}

	public static GuildBattlePVEBattleInfo _0024mbB(ProGuildBattlePVEBattleInfo p1)
	{
		GuildBattlePVEBattleInfo guildBattlePVEBattleInfo = new GuildBattlePVEBattleInfo();
		guildBattlePVEBattleInfo.StartSeasonId = p1.StartSeasonId;
		guildBattlePVEBattleInfo.StartStage = p1.StartStage;
		guildBattlePVEBattleInfo.LibraryId = p1.LibraryId;
		guildBattlePVEBattleInfo.LevelGroupId = p1.LevelGroupId;
		guildBattlePVEBattleInfo.LevelId = p1.LevelId;
		guildBattlePVEBattleInfo.HeroInfoId = p1.HeroInfoId;
		foreach (ProPlayerTeamBattleFormationMember actorDetailInfo in p1.ActorDetailInfos)
		{
			if (actorDetailInfo != null)
			{
				guildBattlePVEBattleInfo.ActorDetailInfos.Add(_0024vWb(actorDetailInfo));
			}
		}
		guildBattlePVEBattleInfo.EnvBufIds.AddRange(p1.EnvBufIds);
		guildBattlePVEBattleInfo.TalentTriggers.AddRange(p1.TalentTriggers);
		guildBattlePVEBattleInfo.TalentExtraDropIds.AddRange(p1.TalentExtraDropIds);
		return guildBattlePVEBattleInfo;
	}

	public static ProGuildBattlePVEBattleInfo _0024MbB(GuildBattlePVEBattleInfo p1)
	{
		ProGuildBattlePVEBattleInfo proGuildBattlePVEBattleInfo = new ProGuildBattlePVEBattleInfo();
		proGuildBattlePVEBattleInfo.StartSeasonId = p1.StartSeasonId;
		proGuildBattlePVEBattleInfo.StartStage = p1.StartStage;
		proGuildBattlePVEBattleInfo.LibraryId = p1.LibraryId;
		proGuildBattlePVEBattleInfo.LevelGroupId = p1.LevelGroupId;
		proGuildBattlePVEBattleInfo.LevelId = p1.LevelId;
		proGuildBattlePVEBattleInfo.HeroInfoId = p1.HeroInfoId;
		foreach (PlayerTeamBattleFormationInfo.Item actorDetailInfo in p1.ActorDetailInfos)
		{
			if (actorDetailInfo != null)
			{
				proGuildBattlePVEBattleInfo.ActorDetailInfos.Add(_0024wWb(actorDetailInfo));
			}
		}
		proGuildBattlePVEBattleInfo.EnvBufIds.AddRange(p1.EnvBufIds);
		proGuildBattlePVEBattleInfo.TalentTriggers.AddRange(p1.TalentTriggers);
		proGuildBattlePVEBattleInfo.TalentExtraDropIds.AddRange(p1.TalentExtraDropIds);
		return proGuildBattlePVEBattleInfo;
	}

	public static ProGuildBattlePveGlobalInfo _0024nbB(GuildBattlePveGlobalInfo p1)
	{
		ProGuildBattlePveGlobalInfo proGuildBattlePveGlobalInfo = new ProGuildBattlePveGlobalInfo();
		for (int i = 0; i < p1.Library1.Length; i++)
		{
			proGuildBattlePveGlobalInfo.LevelGroupInfo.Add(new ProGuildBattleLevelGroupInfo
			{
				LevelGroupId = p1.Library1[i].LevelGroupId,
				PveHeroCfgId = p1.Library1[i].PveHeroCfgId
			});
		}
		for (int j = 0; j < p1.Library2.Length; j++)
		{
			proGuildBattlePveGlobalInfo.LevelGroupInfo.Add(new ProGuildBattleLevelGroupInfo
			{
				LevelGroupId = p1.Library2[j].LevelGroupId,
				PveHeroCfgId = p1.Library2[j].PveHeroCfgId
			});
		}
		return proGuildBattlePveGlobalInfo;
	}

	public static GuildMemberInfo _0024NbB(ProGuildMemberInfo p1)
	{
		GuildMemberInfo guildMemberInfo = new GuildMemberInfo
		{
			EnergyConsume = p1.EnergyConsume,
			Title = (GuildTitle)p1.Title,
			UserId = p1.UserId,
			JoinTime = new DateTime(p1.JoinTime),
			WeekDonationCrystal = p1.WeekDonationCrystal,
			WeekDonationItem = p1.WeekDonationItem,
			GuildBattleWeekScore = p1.GuildBattleWeekScore,
			GuildBattleSeasonScore = p1.GuildBattleSeasonScore,
			GuildBattleStageBattleTimes = p1.GuildBattleStageBattleTimes,
			GuildBattleSeasonBattleTimes = p1.GuildBattleSeasonBattleTimes,
			IsJoinCurrentStage = p1.IsJoinCurrentStage,
			IsUrgeAttack = p1.IsUrgeAttack
		};
		if (p1.Summary != null)
		{
			guildMemberInfo.Summary = _0024waB(p1.Summary);
		}
		return guildMemberInfo;
	}

	public static ProGuildMemberInfo _0024obB(GuildMemberInfo p1)
	{
		ProGuildMemberInfo proGuildMemberInfo = new ProGuildMemberInfo
		{
			UserId = p1.UserId,
			EnergyConsume = p1.EnergyConsume,
			Title = (int)p1.Title,
			JoinTime = p1.JoinTime.Ticks,
			WeekDonationCrystal = p1.WeekDonationCrystal,
			WeekDonationItem = p1.WeekDonationItem,
			GuildBattleWeekScore = p1.GuildBattleWeekScore,
			GuildBattleSeasonScore = p1.GuildBattleSeasonScore,
			GuildBattleStageBattleTimes = p1.GuildBattleStageBattleTimes,
			GuildBattleSeasonBattleTimes = p1.GuildBattleSeasonBattleTimes,
			IsJoinCurrentStage = p1.IsJoinCurrentStage,
			IsUrgeAttack = p1.IsUrgeAttack
		};
		if (p1.Summary != null)
		{
			proGuildMemberInfo.Summary = _0024VaB(p1.Summary);
		}
		return proGuildMemberInfo;
	}

	public static GuildBasicInfo _0024ObB(ProGuildBasicInfo p1)
	{
		return new GuildBasicInfo
		{
			GuildId = p1.GuildId,
			GuildName = p1.GuildName,
			Announcement = p1.Announcement,
			IsInDemiseProcess = p1.IsInDemiseProcess,
			DemiseTargetUserId = p1.DemiseTargetUserId,
			NextDemiseTime = new DateTime(p1.NextDemiseTime),
			ApplyDemiseTime = new DateTime(p1.ApplyDemiseTime),
			IsInImpeachProcess = p1.IsInImpeachProcess,
			NextImpeachTime = new DateTime(p1.NextImpeachTime),
			ApplyImpeachTime = new DateTime(p1.ApplyImpeachTime),
			AutoJoin = p1.AutoJoin,
			TotalActivityPoint = p1.TotalActivityPoint,
			RecruitCount = p1.RecruitCount,
			NextRecruitTime = new DateTime(p1.NextRecruitTime),
			ChangeNameEndTime = new DateTime(p1.ChangeNameEndTime),
			LastWeekMemberActivity = p1.LastWeekMemberActivity,
			LastRecruitTime = new DateTime(p1.LastRecruitTime)
		};
	}

	public static ProGuildBasicInfo _0024pbB(GuildBasicInfo p1)
	{
		return new ProGuildBasicInfo
		{
			GuildId = p1.GuildId,
			GuildName = p1.GuildName,
			Announcement = p1.Announcement,
			IsInDemiseProcess = p1.IsInDemiseProcess,
			DemiseTargetUserId = p1.DemiseTargetUserId,
			NextDemiseTime = p1.NextDemiseTime.Ticks,
			ApplyDemiseTime = p1.ApplyDemiseTime.Ticks,
			IsInImpeachProcess = p1.IsInImpeachProcess,
			NextImpeachTime = p1.NextImpeachTime.Ticks,
			ApplyImpeachTime = p1.ApplyImpeachTime.Ticks,
			AutoJoin = p1.AutoJoin,
			TotalActivityPoint = p1.TotalActivityPoint,
			RecruitCount = p1.RecruitCount,
			NextRecruitTime = p1.NextRecruitTime.Ticks,
			ChangeNameEndTime = p1.ChangeNameEndTime.Ticks,
			LastWeekMemberActivity = p1.LastWeekMemberActivity,
			LastRecruitTime = p1.LastRecruitTime.Ticks
		};
	}

	public static GuildSummaryInfo _0024PbB(ProGuildSummaryInfo p1)
	{
		return new GuildSummaryInfo
		{
			GuildId = p1.GuildId,
			GuildName = p1.GuildName,
			Announcement = p1.Announcement,
			Chairman = _0024NbB(p1.Chairman),
			MemberCount = p1.MemberCount,
			AutoJoin = p1.AutoJoin,
			LastWeekActivities = p1.LastWeekActivities,
			Fight = p1.Fight,
			HaveSendJoinReq = p1.HaveSendJoinReq,
			IsMemberFlowFrequently = p1.IsMemberFlowFrequently,
			LastWeekMemberActivity = p1.LastWeekMemberActivity,
			LastRecruitTime = new DateTime(p1.LastRecruitTime),
			CompleteExpeditionCount = p1.CompleteExpeditionCount,
			GuildBattleGradeScore = p1.GuildBattleGradeScore
		};
	}

	public static ProGuildSummaryInfo _0024qbB(GuildSummaryInfo p1)
	{
		return new ProGuildSummaryInfo
		{
			GuildId = p1.GuildId,
			GuildName = p1.GuildName,
			Announcement = p1.Announcement,
			Chairman = _0024obB(p1.Chairman),
			MemberCount = p1.MemberCount,
			AutoJoin = p1.AutoJoin,
			LastWeekActivities = p1.LastWeekActivities,
			Fight = p1.Fight,
			HaveSendJoinReq = p1.HaveSendJoinReq,
			IsMemberFlowFrequently = p1.IsMemberFlowFrequently,
			LastWeekMemberActivity = p1.LastWeekMemberActivity,
			LastRecruitTime = p1.LastRecruitTime.Ticks,
			CompleteExpeditionCount = p1.CompleteExpeditionCount,
			GuildBattleGradeScore = p1.GuildBattleGradeScore
		};
	}

	public static GuildMomentInfo _0024QbB(ProGuildMomentInfo p1)
	{
		GuildMomentInfo guildMomentInfo = null;
		if (p1.MomentType == 1)
		{
			ProMomentOfCooperateDelegateMission proMomentOfCooperateDelegateMission = _0024HWb<ProMomentOfCooperateDelegateMission>(p1.MomentInfo);
			guildMomentInfo = new MomentOfCooperateDelegateMission
			{
				DelegateMissionId = proMomentOfCooperateDelegateMission.DelegateMissionId,
				AssistUser = proMomentOfCooperateDelegateMission.AssistUser
			};
		}
		else if (p1.MomentType == 2)
		{
			ProMomentOfAssistDelegateMission proMomentOfAssistDelegateMission = _0024HWb<ProMomentOfAssistDelegateMission>(p1.MomentInfo);
			MomentOfAssistDelegateMission momentOfAssistDelegateMission = new MomentOfAssistDelegateMission();
			momentOfAssistDelegateMission.DelegateMissionId = proMomentOfAssistDelegateMission.DelegateMissionId;
			momentOfAssistDelegateMission.IsPending = proMomentOfAssistDelegateMission.IsPending;
			momentOfAssistDelegateMission.AssistMembers.AddRange(proMomentOfAssistDelegateMission.AssistMembers);
			guildMomentInfo = momentOfAssistDelegateMission;
		}
		else if (p1.MomentType == 4)
		{
			ProMomentOfSystemLog proMomentOfSystemLog = _0024HWb<ProMomentOfSystemLog>(p1.MomentInfo);
			guildMomentInfo = new MomentOfSystemLog
			{
				LogInfo = _0024SbB(proMomentOfSystemLog.LogInfo)
			};
		}
		else if (p1.MomentType == 3)
		{
			ProMomentOfSharedArenaBattle proMomentOfSharedArenaBattle = _0024HWb<ProMomentOfSharedArenaBattle>(p1.MomentInfo);
			guildMomentInfo = new MomentOfSharedArenaBattle
			{
				ReportInfo = _0024Uwb(proMomentOfSharedArenaBattle.ReportInfo)
			};
		}
		else if (p1.MomentType == 5)
		{
			ProMomentOfSharedPeakArenaBattle proMomentOfSharedPeakArenaBattle = _0024HWb<ProMomentOfSharedPeakArenaBattle>(p1.MomentInfo);
			guildMomentInfo = new MomentOfSharedPeakArenaBattle
			{
				ReportInfo = _0024ndB(proMomentOfSharedPeakArenaBattle.ReportInfo)
			};
		}
		else if (p1.MomentType == 6)
		{
			ProMomentOfSharedBattleReportCommon proMomentOfSharedBattleReportCommon = _0024HWb<ProMomentOfSharedBattleReportCommon>(p1.MomentInfo);
			guildMomentInfo = new MomentOfSharedBattleReportCommon
			{
				ReportInfo = _0024IBB(proMomentOfSharedBattleReportCommon.ReportInfo)
			};
		}
		guildMomentInfo.UserId = p1.UserId;
		guildMomentInfo.SendTime = new DateTime(p1.SendTime);
		guildMomentInfo.Seq = p1.Seq;
		guildMomentInfo.MomentType = (GuildMomentType)p1.MomentType;
		return guildMomentInfo;
	}

	public static ProGuildMomentInfo _0024rbB(GuildMomentInfo p1)
	{
		ProGuildMomentInfo proGuildMomentInfo = new ProGuildMomentInfo();
		proGuildMomentInfo.UserId = p1.UserId;
		proGuildMomentInfo.MomentType = (int)p1.MomentType;
		proGuildMomentInfo.SendTime = p1.SendTime.Ticks;
		proGuildMomentInfo.Seq = p1.Seq;
		proGuildMomentInfo.MomentType = (int)p1.MomentType;
		switch (p1.MomentType)
		{
		case GuildMomentType.CooperateDelegateMission:
		{
			MomentOfCooperateDelegateMission momentOfCooperateDelegateMission = p1 as MomentOfCooperateDelegateMission;
			ProMomentOfCooperateDelegateMission message5 = new ProMomentOfCooperateDelegateMission
			{
				DelegateMissionId = momentOfCooperateDelegateMission.DelegateMissionId,
				AssistUser = momentOfCooperateDelegateMission.AssistUser
			};
			proGuildMomentInfo.MomentInfo = message5.ToByteArray();
			break;
		}
		case GuildMomentType.AssistDelegateMission:
		{
			MomentOfAssistDelegateMission momentOfAssistDelegateMission = p1 as MomentOfAssistDelegateMission;
			ProMomentOfAssistDelegateMission proMomentOfAssistDelegateMission = new ProMomentOfAssistDelegateMission
			{
				DelegateMissionId = momentOfAssistDelegateMission.DelegateMissionId,
				IsPending = momentOfAssistDelegateMission.IsPending
			};
			proMomentOfAssistDelegateMission.AssistMembers.AddRange(momentOfAssistDelegateMission.AssistMembers);
			proGuildMomentInfo.MomentInfo = proMomentOfAssistDelegateMission.ToByteArray();
			break;
		}
		case GuildMomentType.ArenaBattleShared:
		{
			MomentOfSharedArenaBattle momentOfSharedArenaBattle = p1 as MomentOfSharedArenaBattle;
			ProMomentOfSharedArenaBattle message4 = new ProMomentOfSharedArenaBattle
			{
				ReportInfo = _0024vwb(momentOfSharedArenaBattle.ReportInfo)
			};
			proGuildMomentInfo.MomentInfo = message4.ToByteArray();
			break;
		}
		case GuildMomentType.SystemLog:
		{
			MomentOfSystemLog momentOfSystemLog = p1 as MomentOfSystemLog;
			ProMomentOfSystemLog message3 = new ProMomentOfSystemLog
			{
				LogInfo = _0024tbB(momentOfSystemLog.LogInfo)
			};
			proGuildMomentInfo.MomentInfo = message3.ToByteArray();
			break;
		}
		case GuildMomentType.PeakArenaBattleShared:
		{
			MomentOfSharedPeakArenaBattle momentOfSharedPeakArenaBattle = p1 as MomentOfSharedPeakArenaBattle;
			ProMomentOfSharedPeakArenaBattle message2 = new ProMomentOfSharedPeakArenaBattle
			{
				ReportInfo = _0024NdB(momentOfSharedPeakArenaBattle.ReportInfo)
			};
			proGuildMomentInfo.MomentInfo = message2.ToByteArray();
			break;
		}
		case GuildMomentType.CommonBattleReportShared:
		{
			MomentOfSharedBattleReportCommon momentOfSharedBattleReportCommon = p1 as MomentOfSharedBattleReportCommon;
			ProMomentOfSharedBattleReportCommon message = new ProMomentOfSharedBattleReportCommon
			{
				ReportInfo = _0024jBB(momentOfSharedBattleReportCommon.ReportInfo)
			};
			proGuildMomentInfo.MomentInfo = message.ToByteArray();
			break;
		}
		}
		return proGuildMomentInfo;
	}

	public static GuildMissionInfo _0024RbB(ProGuildMissionInfo p1)
	{
		GuildMissionInfo guildMissionInfo = new GuildMissionInfo();
		guildMissionInfo.MissionId = p1.MissionId;
		guildMissionInfo.EndTime = new DateTime(p1.EndTime);
		guildMissionInfo.IsCompleted = p1.IsCompleted;
		guildMissionInfo.FromScheduleId = p1.FromScheduleId;
		guildMissionInfo.CompleteCondProgress.AddRange(p1.CompleteCondProgress);
		guildMissionInfo.GetRewardMembers.AddRange(p1.GetRewardMembers);
		return guildMissionInfo;
	}

	public static ProGuildMissionInfo _0024sbB(GuildMissionInfo p1)
	{
		ProGuildMissionInfo proGuildMissionInfo = new ProGuildMissionInfo();
		proGuildMissionInfo.MissionId = p1.MissionId;
		proGuildMissionInfo.EndTime = p1.EndTime.Ticks;
		proGuildMissionInfo.IsCompleted = p1.IsCompleted;
		proGuildMissionInfo.FromScheduleId = p1.FromScheduleId;
		proGuildMissionInfo.CompleteCondProgress.AddRange(p1.CompleteCondProgress);
		proGuildMissionInfo.GetRewardMembers.AddRange(p1.GetRewardMembers);
		return proGuildMissionInfo;
	}

	public static GuildLogInfo _0024SbB(ProGuildLogInfo p1)
	{
		GuildLogInfo guildLogInfo = new GuildLogInfo();
		guildLogInfo.m_modeId = p1.ModeId;
		guildLogInfo.m_time = new DateTime(p1.Time);
		guildLogInfo.m_params.AddRange(p1.Params);
		return guildLogInfo;
	}

	public static ProGuildLogInfo _0024tbB(GuildLogInfo p1)
	{
		ProGuildLogInfo proGuildLogInfo = new ProGuildLogInfo();
		proGuildLogInfo.ModeId = p1.m_modeId;
		proGuildLogInfo.Time = p1.m_time.Ticks;
		proGuildLogInfo.Params.AddRange(p1.m_params);
		return proGuildLogInfo;
	}

	public static GuildExpeditionFightInfo _0024TbB(ProGuildExpeditionFightInfo p1)
	{
		GuildExpeditionFightInfo guildExpeditionFightInfo = new GuildExpeditionFightInfo();
		guildExpeditionFightInfo.Fight = p1.Fight;
		guildExpeditionFightInfo.UserId = p1.UserId;
		guildExpeditionFightInfo.Characters.AddRange(p1.Characters);
		return guildExpeditionFightInfo;
	}

	public static ProGuildExpeditionFightInfo _0024ubB(GuildExpeditionFightInfo p1)
	{
		ProGuildExpeditionFightInfo proGuildExpeditionFightInfo = new ProGuildExpeditionFightInfo();
		proGuildExpeditionFightInfo.Fight = p1.Fight;
		proGuildExpeditionFightInfo.UserId = p1.UserId;
		proGuildExpeditionFightInfo.Characters.AddRange(p1.Characters);
		return proGuildExpeditionFightInfo;
	}

	public static ExpeditionBossInfo _0024UbB(ProExpeditionInfo p1)
	{
		ExpeditionBossInfo expeditionBossInfo = new ExpeditionBossInfo
		{
			BossId = p1.BossId,
			Fight = p1.Fight,
			FightStartTime = new DateTime(p1.FightStartTime)
		};
		expeditionBossInfo.GetRewardMembers.AddRange(p1.GetRewardMembers);
		expeditionBossInfo.FightMemebers.AddRange(p1.FightMemebers);
		foreach (ProGuildExpeditionFightInfo item in p1.Record)
		{
			expeditionBossInfo.ExpeditionFightRecords.Add(_0024TbB(item));
		}
		return expeditionBossInfo;
	}

	public static ProExpeditionInfo _0024vbB(ExpeditionBossInfo p1)
	{
		ProExpeditionInfo proExpeditionInfo = new ProExpeditionInfo
		{
			BossId = p1.BossId,
			Fight = p1.Fight,
			FightStartTime = p1.FightStartTime.Ticks
		};
		proExpeditionInfo.GetRewardMembers.AddRange(p1.GetRewardMembers);
		proExpeditionInfo.FightMemebers.AddRange(p1.FightMemebers);
		foreach (GuildExpeditionFightInfo expeditionFightRecord in p1.ExpeditionFightRecords)
		{
			proExpeditionInfo.Record.Add(_0024ubB(expeditionFightRecord));
		}
		return proExpeditionInfo;
	}

	public static GuildExpeditionActivityInfo _0024VbB(ProGuildExpeditionActivityInfo p1)
	{
		GuildExpeditionActivityInfo guildExpeditionActivityInfo = new GuildExpeditionActivityInfo();
		foreach (ProExpeditionInfo expedtionInfo in p1.ExpedtionInfos)
		{
			guildExpeditionActivityInfo.ExpedtionInfos.Add(_0024UbB(expedtionInfo));
		}
		guildExpeditionActivityInfo.BossGroupId = p1.BossGroupId;
		guildExpeditionActivityInfo.BossLevelId = p1.BossLevelId;
		return guildExpeditionActivityInfo;
	}

	public static ProGuildExpeditionActivityInfo _0024wbB(GuildExpeditionActivityInfo p1)
	{
		ProGuildExpeditionActivityInfo proGuildExpeditionActivityInfo = new ProGuildExpeditionActivityInfo();
		foreach (ExpeditionBossInfo expedtionInfo in p1.ExpedtionInfos)
		{
			proGuildExpeditionActivityInfo.ExpedtionInfos.Add(_0024vbB(expedtionInfo));
		}
		proGuildExpeditionActivityInfo.BossGroupId = p1.BossGroupId;
		proGuildExpeditionActivityInfo.BossLevelId = p1.BossLevelId;
		return proGuildExpeditionActivityInfo;
	}

	public static GuildActivityInfo _0024WbB(ProGuildActivityInfo p1)
	{
		GuildActivityInfo guildActivityInfo = null;
		if (p1.ExpeditionInfo != null)
		{
			guildActivityInfo = _0024VbB(p1.ExpeditionInfo);
		}
		guildActivityInfo.ActivityId = p1.ActivityId;
		guildActivityInfo.StartTime = new DateTime(p1.StartTime);
		guildActivityInfo.EndTime = new DateTime(p1.EndTime);
		guildActivityInfo.ActivityType = (GuildActivityType)p1.ActivityType;
		guildActivityInfo.InstanceId = p1.InstanceId;
		return guildActivityInfo;
	}

	public static ProGuildActivityInfo _0024xbB(GuildActivityInfo p1)
	{
		ProGuildActivityInfo proGuildActivityInfo = new ProGuildActivityInfo();
		proGuildActivityInfo.ActivityType = (int)p1.ActivityType;
		proGuildActivityInfo.ActivityId = p1.ActivityId;
		proGuildActivityInfo.StartTime = p1.StartTime.Ticks;
		proGuildActivityInfo.EndTime = p1.EndTime.Ticks;
		proGuildActivityInfo.InstanceId = p1.InstanceId;
		if (p1.ActivityType == GuildActivityType.GuildActivityType_ExpeditionFight)
		{
			GuildExpeditionActivityInfo p2 = p1 as GuildExpeditionActivityInfo;
			proGuildActivityInfo.ExpeditionInfo = _0024wbB(p2);
		}
		return proGuildActivityInfo;
	}

	public static GuildRedPointInfo _0024XbB(ProGuildRedPointInfo p1)
	{
		GuildRedPointInfo guildRedPointInfo = null;
		guildRedPointInfo = ((p1.RedPointType != 3) ? new GuildRedPointInfo() : _0024YbB(p1.MissionInfo));
		guildRedPointInfo.RedPointType = (GuildRedPointType)p1.RedPointType;
		guildRedPointInfo.DataSectionId = (GuildDataSectionId)p1.GuildDataSectionId;
		return guildRedPointInfo;
	}

	public static ProGuildRedPointInfo _0024ybB(GuildRedPointInfo p1)
	{
		ProGuildRedPointInfo proGuildRedPointInfo = new ProGuildRedPointInfo
		{
			RedPointType = (int)p1.RedPointType,
			GuildDataSectionId = (int)p1.DataSectionId
		};
		switch (p1.RedPointType)
		{
		case GuildRedPointType.PushlishDelegateMission:
			proGuildRedPointInfo.MissionInfo = _0024zbB(p1 as GuildRedPointPushlishDelegateMissionInfo);
			break;
		}
		return proGuildRedPointInfo;
	}

	public static GuildRedPointPushlishDelegateMissionInfo _0024YbB(ProGuildRedPointPushlishDelegateMissionInfo p1)
	{
		return new GuildRedPointPushlishDelegateMissionInfo
		{
			DelegateMissionId = p1.DelegateMissionId,
			PushlishUserId = p1.PushlishUserId
		};
	}

	public static ProGuildRedPointPushlishDelegateMissionInfo _0024zbB(GuildRedPointPushlishDelegateMissionInfo p1)
	{
		return new ProGuildRedPointPushlishDelegateMissionInfo
		{
			DelegateMissionId = p1.DelegateMissionId,
			PushlishUserId = p1.PushlishUserId
		};
	}

	public static GuildInviteInfo _0024ZbB(ProGuildInviteInfo p1)
	{
		return new GuildInviteInfo
		{
			GuildId = p1.GuildId,
			ExpiredTime = new DateTime(p1.ExpiredTime)
		};
	}

	public static ProGuildInviteInfo _0024aBB(GuildInviteInfo p1)
	{
		return new ProGuildInviteInfo
		{
			GuildId = p1.GuildId,
			ExpiredTime = p1.ExpiredTime.Ticks
		};
	}

	public static GuildConveneOperationalActivityInfo _0024ABB(ProGuildConveneOperationalActivityInfo p1)
	{
		return new GuildConveneOperationalActivityInfo
		{
			ActivityId = p1.ActivityId,
			ActivityInsId = p1.ActivityInsId,
			Contribution = p1.Contribution
		};
	}

	public static ProGuildConveneOperationalActivityInfo _0024bBB(GuildConveneOperationalActivityInfo p1)
	{
		return new ProGuildConveneOperationalActivityInfo
		{
			ActivityId = p1.ActivityId,
			ActivityInsId = p1.ActivityInsId,
			Contribution = p1.Contribution
		};
	}

	public static GuildTalentStatusInfo _0024BBB(ProGuildTalentStatusInfo p1)
	{
		return new GuildTalentStatusInfo
		{
			m_talentId = p1.TalentID,
			m_level = p1.Level,
			m_experience = p1.Experience
		};
	}

	public static ProGuildTalentStatusInfo _0024cBB(GuildTalentStatusInfo p1)
	{
		return new ProGuildTalentStatusInfo
		{
			TalentID = p1.m_talentId,
			Level = p1.m_level,
			Experience = p1.m_experience
		};
	}

	public static GuildBattleReportAttackerInfo _0024CBB(ProGuildBattleReportAttackerInfo p1)
	{
		GuildBattleReportAttackerInfo guildBattleReportAttackerInfo = new GuildBattleReportAttackerInfo();
		_0024Zzb(p1.SimpleInfo, guildBattleReportAttackerInfo);
		guildBattleReportAttackerInfo.Score = p1.Score;
		return guildBattleReportAttackerInfo;
	}

	public static ProGuildBattleReportAttackerInfo _0024dBB(GuildBattleReportAttackerInfo p1)
	{
		return new ProGuildBattleReportAttackerInfo
		{
			SimpleInfo = _0024aZb(p1),
			Score = p1.Score
		};
	}

	public static GuildBattleReportInfo _0024DBB(ProGuildBattleReportInfo p1)
	{
		return new GuildBattleReportInfo
		{
			InstanceId = p1.InstanceId,
			CreateTime = p1.CreateTime,
			BattleReportVersion = p1.BattleReportVersion,
			GuildId = p1.GuildId,
			BattleType = (GuildBattleReportBattleType)p1.BattleType,
			BattleSceneId = p1.BattleSceneId,
			AttackerInfo = _0024CBB(p1.AttackerInfo),
			DefenderName = p1.DefenderName,
			DefenderGuildName = p1.DefenderGuildName
		};
	}

	public static ProGuildBattleReportInfo _0024eBB(GuildBattleReportInfo p1)
	{
		return new ProGuildBattleReportInfo
		{
			InstanceId = p1.InstanceId,
			CreateTime = p1.CreateTime,
			BattleReportVersion = p1.BattleReportVersion,
			GuildId = p1.GuildId,
			BattleType = (int)p1.BattleType,
			BattleSceneId = p1.BattleSceneId,
			AttackerInfo = _0024dBB(p1.AttackerInfo),
			DefenderName = p1.DefenderName,
			DefenderGuildName = p1.DefenderGuildName
		};
	}

	public static GuildBattleSeasonRecordGuildInfo _0024EBB(ProGuildBattleSeasonRecordGuildInfo p1)
	{
		return new GuildBattleSeasonRecordGuildInfo
		{
			GuildId = p1.GuildId,
			GuildName = p1.GuildName,
			Distance = p1.Distance,
			Chairman = _0024zzb(p1.Chairman)
		};
	}

	public static ProGuildBattleSeasonRecordGuildInfo _0024fBB(GuildBattleSeasonRecordGuildInfo p1)
	{
		return new ProGuildBattleSeasonRecordGuildInfo
		{
			GuildId = p1.GuildId,
			GuildName = p1.GuildName,
			Distance = p1.Distance,
			Chairman = _0024aZb(p1.Chairman)
		};
	}

	public static GuildBattleSeasonRecord _0024FBB(ProGuildBattleSeasonRecord p1)
	{
		GuildBattleSeasonRecord guildBattleSeasonRecord = new GuildBattleSeasonRecord();
		guildBattleSeasonRecord.SeasonId = p1.SeasonId;
		guildBattleSeasonRecord.SeasonStartDate = p1.SeasonStartDate;
		foreach (ProGuildBattleSeasonRecordGuildInfo guildInfo in p1.GuildInfos)
		{
			guildBattleSeasonRecord.GuildInfos.Add(_0024EBB(guildInfo));
		}
		return guildBattleSeasonRecord;
	}

	public static ProGuildBattleSeasonRecord _0024gBB(GuildBattleSeasonRecord p1)
	{
		ProGuildBattleSeasonRecord proGuildBattleSeasonRecord = new ProGuildBattleSeasonRecord();
		proGuildBattleSeasonRecord.SeasonId = p1.SeasonId;
		proGuildBattleSeasonRecord.SeasonStartDate = p1.SeasonStartDate;
		foreach (GuildBattleSeasonRecordGuildInfo guildInfo in p1.GuildInfos)
		{
			proGuildBattleSeasonRecord.GuildInfos.Add(_0024fBB(guildInfo));
		}
		return proGuildBattleSeasonRecord;
	}

	public static GuildBattleStageRecordGuildInfo _0024GBB(ProGuildBattleStageRecordGuildInfo p1)
	{
		return new GuildBattleStageRecordGuildInfo
		{
			GuildId = p1.GuildId,
			GuildName = p1.GuildName,
			Chairman = _0024zzb(p1.Chairman),
			Score = p1.Score,
			Distance = p1.Distance,
			LastDistance = p1.LastDistance
		};
	}

	public static ProGuildBattleStageRecordGuildInfo _0024hBB(GuildBattleStageRecordGuildInfo p1)
	{
		return new ProGuildBattleStageRecordGuildInfo
		{
			GuildId = p1.GuildId,
			GuildName = p1.GuildName,
			Chairman = _0024aZb(p1.Chairman),
			Score = p1.Score,
			Distance = p1.Distance,
			LastDistance = p1.LastDistance
		};
	}

	public static GuildBattleStageRecordInfo _0024HBB(ProGuildBattleStageRecordInfo p1)
	{
		GuildBattleStageRecordInfo guildBattleStageRecordInfo = new GuildBattleStageRecordInfo();
		guildBattleStageRecordInfo.Stage = (GuildBattleStage)p1.Stage;
		foreach (ProGuildBattleStageRecordGuildInfo guildInfo in p1.GuildInfos)
		{
			guildBattleStageRecordInfo.GuildInfos.Add(_0024GBB(guildInfo));
		}
		return guildBattleStageRecordInfo;
	}

	public static ProGuildBattleStageRecordInfo _0024iBB(GuildBattleStageRecordInfo p1)
	{
		ProGuildBattleStageRecordInfo proGuildBattleStageRecordInfo = new ProGuildBattleStageRecordInfo();
		proGuildBattleStageRecordInfo.Stage = (int)p1.Stage;
		foreach (GuildBattleStageRecordGuildInfo guildInfo in p1.GuildInfos)
		{
			proGuildBattleStageRecordInfo.GuildInfos.Add(_0024hBB(guildInfo));
		}
		return proGuildBattleStageRecordInfo;
	}

	public static BattleReportSharedCommonInfo _0024IBB(ProBattleReportSharedCommonInfo p1)
	{
		return new BattleReportSharedCommonInfo
		{
			InstanceId = p1.InstanceId,
			CreateTime = p1.CreateTime,
			BattleReportVersion = p1.BattleReportVersion,
			AttackerInfo = _0024zzb(p1.AttackerInfo),
			DefenderInfo = _0024zzb(p1.DefenderInfo),
			BattleType = (BattleType)p1.BattleType,
			WinnerUserId = p1.WinnerUserId
		};
	}

	public static ProBattleReportSharedCommonInfo _0024jBB(BattleReportSharedCommonInfo p1)
	{
		return new ProBattleReportSharedCommonInfo
		{
			InstanceId = p1.InstanceId,
			CreateTime = p1.CreateTime,
			BattleReportVersion = p1.BattleReportVersion,
			AttackerInfo = _0024aZb(p1.AttackerInfo),
			DefenderInfo = _0024aZb(p1.DefenderInfo),
			BattleType = (int)p1.BattleType,
			WinnerUserId = p1.WinnerUserId
		};
	}

	private static T _0024JBB<T>(ProHomeBuilding p1) where T : HomeBuilding, new()
	{
		T val = new T();
		val.InitFromGenerics(p1.Id, p1.Level, new DateTime(p1.LevelUpEndTime));
		return val;
	}

	private static ProFlowerPoolInfo _0024kBB(FlowerPoolHomeBuilding p1)
	{
		ProFlowerPoolInfo proFlowerPoolInfo = new ProFlowerPoolInfo();
		proFlowerPoolInfo.ProcessingUnlockNode = p1.ProcessingUnlockNode;
		proFlowerPoolInfo.UnlockEndTime = p1.ProcessingUnlockNodeEndTime.Ticks;
		proFlowerPoolInfo.UnlockNodes.AddRange(p1.UnlockNodes);
		return proFlowerPoolInfo;
	}

	private static FlowerPoolHomeBuilding _0024KBB(ProHomeBuilding p1, ProFlowerPoolInfo p2)
	{
		FlowerPoolHomeBuilding flowerPoolHomeBuilding = new FlowerPoolHomeBuilding(p1.Id, p1.Level, new DateTime(p1.LevelUpEndTime));
		flowerPoolHomeBuilding.InitSelfData(p2.ProcessingUnlockNode, new DateTime(p2.UnlockEndTime), p2.UnlockNodes);
		return flowerPoolHomeBuilding;
	}

	private static ProCookingInfo _0024lBB(CookingHomeBuilding p1)
	{
		ProCookingInfo proCookingInfo = new ProCookingInfo();
		foreach (FoodInfo foodInfo in p1.FoodInfos)
		{
			ProFoodInfo proFoodInfo = new ProFoodInfo
			{
				Id = foodInfo.Id,
				KnackCount = foodInfo.KnackCount,
				IsPreviousUnlockedDelicious = foodInfo.IsPreviousUnlockedDelicious
			};
			foreach (HomeCookingSeasoningType correctSelectSeasoning in p1.GetCorrectSelectSeasonings(foodInfo.Id))
			{
				proFoodInfo.CorrectSelectSeasoningIds.Add((int)correctSelectSeasoning);
			}
			proCookingInfo.FoodInfos.Add(proFoodInfo);
		}
		proCookingInfo.UnlockFoodIds.AddRange(p1.UnlockFoodIds);
		foreach (HomeCookingSeasoningType item in p1.GetAllUnlockSeasoning())
		{
			proCookingInfo.UnlockSeasonings.Add((int)item);
		}
		proCookingInfo.DailyCookingDeliciousCount = p1.GetDailyCookingDeliciousCount();
		return proCookingInfo;
	}

	private static CookingHomeBuilding _0024LBB(ProHomeBuilding p1, ProCookingInfo p2)
	{
		CookingHomeBuilding cookingHomeBuilding = new CookingHomeBuilding(p1.Id, p1.Level, new DateTime(p1.LevelUpEndTime));
		List<FoodInfo> list = new List<FoodInfo>();
		List<HomeCookingSeasoningType> list2 = new List<HomeCookingSeasoningType>();
		foreach (ProFoodInfo foodInfo2 in p2.FoodInfos)
		{
			list2.Clear();
			FoodInfo foodInfo = new FoodInfo
			{
				Id = foodInfo2.Id,
				KnackCount = foodInfo2.KnackCount,
				IsPreviousUnlockedDelicious = foodInfo2.IsPreviousUnlockedDelicious
			};
			list2.AddRange(foodInfo2.CorrectSelectSeasoningIds.Select((int result) => (HomeCookingSeasoningType)result));
			foodInfo.CorrectSelectSeasonings.InsertRange(0, list2);
			list.Add(foodInfo);
		}
		List<HomeCookingSeasoningType> unlockSeasonings = new List<HomeCookingSeasoningType>();
		p1.CookingInfo.UnlockSeasonings.ForEach((int item) =>
		{
			unlockSeasonings.Add((HomeCookingSeasoningType)item);
		});
		cookingHomeBuilding.InitSelfData(list, p2.UnlockFoodIds, unlockSeasonings, p2.DailyCookingDeliciousCount, DateTime.MaxValue);
		return cookingHomeBuilding;
	}

	private static ProHomeBuildingPlantInfo _0024mBB(PlantHomeBuilding p1)
	{
		ProHomeBuildingPlantInfo proHomeBuildingPlantInfo = new ProHomeBuildingPlantInfo();
		proHomeBuildingPlantInfo.PlantInfos.AddRange(_0024pBB(p1.GetPlants()));
		proHomeBuildingPlantInfo.SeedEvents.AddRange(_0024nBB(p1.GetSeedEventInfos()));
		return proHomeBuildingPlantInfo;
	}

	private static PlantHomeBuilding _0024MBB(ProHomeBuilding p1, ProHomeBuildingPlantInfo p2)
	{
		PlantHomeBuilding plantHomeBuilding = new PlantHomeBuilding(p1.Id, p1.Level, new DateTime(p1.LevelUpEndTime));
		plantHomeBuilding.InitPlantsData(_0024qBB(p2.PlantInfos));
		plantHomeBuilding.AddSeedEvent(_0024NBB(p2.SeedEvents));
		return plantHomeBuilding;
	}

	public static IEnumerable<ProHomePlantSeedEventInfo> _0024nBB(IEnumerable<PlantSeedEventInfo> p1)
	{
		List<ProHomePlantSeedEventInfo> list = new List<ProHomePlantSeedEventInfo>();
		foreach (PlantSeedEventInfo item in p1)
		{
			ProHomePlantSeedEventInfo proHomePlantSeedEventInfo = new ProHomePlantSeedEventInfo();
			proHomePlantSeedEventInfo.Index = item.Index;
			proHomePlantSeedEventInfo.SeedId = item.SeedId;
			proHomePlantSeedEventInfo.EventId = item.EventId;
			proHomePlantSeedEventInfo.StartTime = item.StartTime.Ticks;
			proHomePlantSeedEventInfo.EndTime = item.EndTime.Ticks;
			proHomePlantSeedEventInfo.IsComplete = item.IsComplete;
			list.Add(proHomePlantSeedEventInfo);
		}
		return list;
	}

	public static IEnumerable<PlantSeedEventInfo> _0024NBB(IEnumerable<ProHomePlantSeedEventInfo> p1)
	{
		List<PlantSeedEventInfo> list = new List<PlantSeedEventInfo>();
		foreach (ProHomePlantSeedEventInfo item in p1)
		{
			PlantSeedEventInfo plantSeedEventInfo = new PlantSeedEventInfo();
			plantSeedEventInfo.Index = item.Index;
			plantSeedEventInfo.SeedId = item.SeedId;
			plantSeedEventInfo.EventId = item.EventId;
			plantSeedEventInfo.StartTime = new DateTime(item.StartTime);
			plantSeedEventInfo.EndTime = new DateTime(item.EndTime);
			plantSeedEventInfo.IsComplete = item.IsComplete;
			list.Add(plantSeedEventInfo);
		}
		return list;
	}

	public static ProHomeBuilding _0024oBB(HomeBuilding p1)
	{
		ProHomeBuilding proHomeBuilding = new ProHomeBuilding
		{
			Id = p1.Id,
			BuildingType = (int)p1.GetBuildingType(),
			Level = p1.Level,
			LevelUpEndTime = p1.LevelUpEndTime.Ticks
		};
		switch (p1.BuildingType)
		{
		case HomeBuildingType.HomeBuildingType_FlowerPool:
			proHomeBuilding.FlowerPoolInfo = _0024kBB(p1 as FlowerPoolHomeBuilding);
			break;
		case HomeBuildingType.HomeBuildingType_Plant:
			proHomeBuilding.PlantInfo = _0024mBB(p1 as PlantHomeBuilding);
			break;
		case HomeBuildingType.HomeBuildingType_Cook:
			proHomeBuilding.CookingInfo = _0024lBB(p1 as CookingHomeBuilding);
			break;
		case HomeBuildingType.HomeBuildingType_Travel:
			proHomeBuilding.TravelInfo = _0024TBB(p1 as TravelHomeBuilding);
			break;
		default:
			DebugUtility._0024WDb("HomePBTransformer ToPB failed, type={0}, not found", p1.BuildingType);
			break;
		case HomeBuildingType.HomeBuildingType_WareHouse:
		case HomeBuildingType.HomeBuildingType_Store:
		case HomeBuildingType.HomeBuildingType_Regret:
		case HomeBuildingType.HomeBuildingType_SecretsDailySweep:
		case HomeBuildingType.HomeBuildingType_DelegateMission:
		case HomeBuildingType.HomeBuildingType_Prestige:
		case HomeBuildingType.HomeBuildingType_Mountain:
			break;
		}
		return proHomeBuilding;
	}

	public static HomeBuilding _0024OBB(ProHomeBuilding p1)
	{
		HomeBuilding result = null;
		HomeBuildingType buildingType = (HomeBuildingType)p1.BuildingType;
		switch (buildingType)
		{
		case HomeBuildingType.HomeBuildingType_FlowerPool:
			result = _0024KBB(p1, p1.FlowerPoolInfo);
			break;
		case HomeBuildingType.HomeBuildingType_Plant:
			result = _0024MBB(p1, p1.PlantInfo);
			break;
		case HomeBuildingType.HomeBuildingType_Cook:
			result = _0024LBB(p1, p1.CookingInfo);
			break;
		case HomeBuildingType.HomeBuildingType_WareHouse:
			result = _0024JBB<WareHouseHomeBuilding>(p1);
			break;
		case HomeBuildingType.HomeBuildingType_Store:
			result = _0024JBB<StoreHomeBuilding>(p1);
			break;
		case HomeBuildingType.HomeBuildingType_Regret:
			result = _0024JBB<RegretHomeBuilding>(p1);
			break;
		case HomeBuildingType.HomeBuildingType_SecretsDailySweep:
			result = _0024JBB<SecretsDailySweepHomeBuilding>(p1);
			break;
		case HomeBuildingType.HomeBuildingType_DelegateMission:
			result = _0024JBB<DelegateMissionHomeBuilding>(p1);
			break;
		case HomeBuildingType.HomeBuildingType_Prestige:
			result = _0024JBB<PrestigeHomeBuilding>(p1);
			break;
		case HomeBuildingType.HomeBuildingType_Mountain:
			result = _0024JBB<MountainHomeBuilding>(p1);
			break;
		case HomeBuildingType.HomeBuildingType_Travel:
			result = _0024uBB(p1, p1.TravelInfo);
			break;
		default:
			DebugUtility._0024WDb("HomePBTransformer fromPB failed, type={0}, not found", buildingType);
			break;
		case HomeBuildingType.HomeBuildingType_None:
			break;
		}
		return result;
	}

	public static IEnumerable<ProHomePlantInfo> _0024pBB(IEnumerable<PlantInfo> p1)
	{
		List<ProHomePlantInfo> list = new List<ProHomePlantInfo>();
		foreach (PlantInfo item2 in p1)
		{
			ProHomePlantInfo item = _0024PBB(item2);
			list.Add(item);
		}
		return list;
	}

	public static ProHomePlantInfo _0024PBB(PlantInfo p1)
	{
		ProHomePlantInfo proHomePlantInfo = new ProHomePlantInfo();
		proHomePlantInfo.BuildingId = p1.BuildingId;
		proHomePlantInfo.Index = p1.Index;
		proHomePlantInfo.SeedId = p1.SeedId;
		proHomePlantInfo.StartTime = p1.StartTime;
		proHomePlantInfo.RipenTime = p1.RipenTime;
		proHomePlantInfo.AssistMembers.AddRange(p1.AssistMembers);
		return proHomePlantInfo;
	}

	public static List<PlantInfo> _0024qBB(List<ProHomePlantInfo> p1)
	{
		List<PlantInfo> list = new List<PlantInfo>();
		foreach (ProHomePlantInfo item in p1)
		{
			PlantInfo plantInfo = new PlantInfo(item.BuildingId, item.Index, item.SeedId, new DateTime(item.StartTime), new DateTime(item.RipenTime));
			plantInfo.AssistMembers.AddRange(item.AssistMembers);
			list.Add(plantInfo);
		}
		return list;
	}

	public static ProHomeSceneCustsomizeObjectInfo _0024QBB(HomeSceneCustsomizeObjectInfo p1)
	{
		return new ProHomeSceneCustsomizeObjectInfo
		{
			CustomizeObjectType = (int)p1.CustomizeObjectType,
			CustomizeObjectId = p1.CustomizeObjectId,
			HasGift = p1.HasGift
		};
	}

	public static HomeSceneCustsomizeObjectInfo _0024rBB(ProHomeSceneCustsomizeObjectInfo p1)
	{
		return new HomeSceneCustsomizeObjectInfo
		{
			CustomizeObjectType = (HomeSceneCustsomizeObjectType)p1.CustomizeObjectType,
			CustomizeObjectId = p1.CustomizeObjectId,
			HasGift = p1.HasGift
		};
	}

	public static ProMusicGameSongPlayResult _0024RBB(MusicGameSongPlayResult p1)
	{
		return new ProMusicGameSongPlayResult
		{
			SongConfId = p1.SongId,
			BatterCount = p1.BatterCount,
			BlowCount = p1.BlowCount,
			Evaluation = p1.Evaluation,
			Score = p1.Score
		};
	}

	public static MusicGameSongPlayResult _0024sBB(ProMusicGameSongPlayResult p1)
	{
		return new MusicGameSongPlayResult
		{
			SongId = p1.SongConfId,
			BatterCount = p1.BatterCount,
			BlowCount = p1.BlowCount,
			Evaluation = p1.Evaluation,
			Score = p1.Score
		};
	}

	public static ProMusicGameSongInfo _0024SBB(MusicGameSongInfo p1)
	{
		return new ProMusicGameSongInfo
		{
			SongId = p1.SongId,
			CurrScore = p1.CurrScore,
			HighestScore = p1.HighestScore
		};
	}

	public static MusicGameSongInfo _0024tBB(ProMusicGameSongInfo p1)
	{
		return new MusicGameSongInfo
		{
			SongId = p1.SongId,
			CurrScore = p1.CurrScore,
			HighestScore = p1.HighestScore
		};
	}

	public static ProHomeBuildingTravelInfo _0024TBB(TravelHomeBuilding p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProHomeBuildingTravelInfo proHomeBuildingTravelInfo = new ProHomeBuildingTravelInfo();
		foreach (HomeTravelInfo travelInfo in p1.GetTravelInfos())
		{
			proHomeBuildingTravelInfo.Travels.Add(_0024UBB(travelInfo));
		}
		proHomeBuildingTravelInfo.Characters.AddRange(_0024WBB(p1.GetCharacterInfos()));
		proHomeBuildingTravelInfo.Citys.AddRange(_0024XBB(p1.GetCityInfos()));
		proHomeBuildingTravelInfo.Notes.AddRange(_0024YBB(p1.GetNoteInfos()));
		proHomeBuildingTravelInfo.AchievementInfos.AddRange(_0024ZBB(p1.GetAchievementInfos()));
		foreach (HomeTravelHistoryInfo travelHistory in p1.m_travelHistorys)
		{
			proHomeBuildingTravelInfo.TravelHistorys.Add(_0024AcB(travelHistory));
		}
		return proHomeBuildingTravelInfo;
	}

	public static TravelHomeBuilding _0024uBB(ProHomeBuilding p1, ProHomeBuildingTravelInfo p2)
	{
		if (p2 == null)
		{
			return null;
		}
		TravelHomeBuilding travelHomeBuilding = new TravelHomeBuilding(p1.Id, p1.Level, new DateTime(p1.LevelUpEndTime));
		foreach (ProHomeTravelInfo travel in p2.Travels)
		{
			travelHomeBuilding.m_delegates.Add(_0024vBB(travel));
		}
		travelHomeBuilding.m_characters.AddRange(_0024xBB(p2.Characters));
		travelHomeBuilding.m_citys.AddRange(_0024yBB(p2.Citys));
		travelHomeBuilding.m_notes.AddRange(_0024zBB(p2.Notes));
		travelHomeBuilding.m_achievements.AddRange(_0024acB(p2.AchievementInfos));
		foreach (ProHomeTravelHistoryInfo travelHistory in p2.TravelHistorys)
		{
			travelHomeBuilding.m_travelHistorys.Add(_0024bcB(travelHistory));
		}
		return travelHomeBuilding;
	}

	public static ProHomeTravelInfo _0024UBB(HomeTravelInfo p1)
	{
		ProHomeTravelInfo proHomeTravelInfo = new ProHomeTravelInfo();
		proHomeTravelInfo.CityId = p1.CityId;
		proHomeTravelInfo.CharacterIds.AddRange(p1.CharacterIds);
		proHomeTravelInfo.StartTime = p1.StartTime.Ticks;
		proHomeTravelInfo.EndTime = p1.EndTime.Ticks;
		proHomeTravelInfo.EventIds.AddRange(p1.EventIds);
		proHomeTravelInfo.EventTextProcesses.AddRange(_0024VBB(p1.EventTextProcesses));
		foreach (KeyValuePair<int, bool> completeAchievementId in p1.CompleteAchievementIds)
		{
			proHomeTravelInfo.CompleteAchievementIds.Add(_0024Xzb(completeAchievementId));
		}
		proHomeTravelInfo.CustomId = p1.CustomId;
		proHomeTravelInfo.FoodIds.AddRange(p1.FoodIds);
		return proHomeTravelInfo;
	}

	public static HomeTravelInfo _0024vBB(ProHomeTravelInfo p1)
	{
		HomeTravelInfo homeTravelInfo = new HomeTravelInfo();
		homeTravelInfo.CityId = p1.CityId;
		homeTravelInfo.CharacterIds.AddRange(p1.CharacterIds);
		homeTravelInfo.StartTime = new DateTime(p1.StartTime);
		homeTravelInfo.EndTime = new DateTime(p1.EndTime);
		homeTravelInfo.EventIds.AddRange(p1.EventIds);
		homeTravelInfo.EventTextProcesses.AddRange(_0024wBB(p1.EventTextProcesses));
		foreach (ProInt2BoolPair completeAchievementId in p1.CompleteAchievementIds)
		{
			homeTravelInfo.CompleteAchievementIds.Add(completeAchievementId.Key, completeAchievementId.Value);
		}
		homeTravelInfo.CustomId = p1.CustomId;
		homeTravelInfo.FoodIds.AddRange(p1.FoodIds);
		return homeTravelInfo;
	}

	public static IEnumerable<ProHomeTravelEventTextProcessInfo> _0024VBB(IEnumerable<HomeTravelEventTextProcess> p1)
	{
		List<ProHomeTravelEventTextProcessInfo> list = new List<ProHomeTravelEventTextProcessInfo>();
		foreach (HomeTravelEventTextProcess item in p1)
		{
			ProHomeTravelEventTextProcessInfo proHomeTravelEventTextProcessInfo = new ProHomeTravelEventTextProcessInfo();
			proHomeTravelEventTextProcessInfo.TextId = item.TextId;
			proHomeTravelEventTextProcessInfo.EndTime = item.EndTime.Ticks;
			proHomeTravelEventTextProcessInfo.IsCompleted = item.IsCompleted;
			list.Add(proHomeTravelEventTextProcessInfo);
		}
		return list;
	}

	public static IEnumerable<HomeTravelEventTextProcess> _0024wBB(IEnumerable<ProHomeTravelEventTextProcessInfo> p1)
	{
		List<HomeTravelEventTextProcess> list = new List<HomeTravelEventTextProcess>();
		foreach (ProHomeTravelEventTextProcessInfo item in p1)
		{
			HomeTravelEventTextProcess homeTravelEventTextProcess = new HomeTravelEventTextProcess();
			homeTravelEventTextProcess.TextId = item.TextId;
			homeTravelEventTextProcess.EndTime = new DateTime(item.EndTime);
			homeTravelEventTextProcess.IsCompleted = item.IsCompleted;
			list.Add(homeTravelEventTextProcess);
		}
		return list;
	}

	public static IEnumerable<ProHomeTravelCharacterInfo> _0024WBB(IEnumerable<HomeTravelCharacterInfo> p1)
	{
		List<ProHomeTravelCharacterInfo> list = new List<ProHomeTravelCharacterInfo>();
		foreach (HomeTravelCharacterInfo item in p1)
		{
			ProHomeTravelCharacterInfo proHomeTravelCharacterInfo = new ProHomeTravelCharacterInfo();
			proHomeTravelCharacterInfo.CharacterId = item.CharacterId;
			proHomeTravelCharacterInfo.Level = item.Level;
			proHomeTravelCharacterInfo.Exp = item.Exp;
			proHomeTravelCharacterInfo.DailyMission = item.DailyMission;
			proHomeTravelCharacterInfo.DailyReceivedGiftCount = item.DailyReceivedGiftCount;
			foreach (KeyValuePair<int, int> item2 in item.ReceivedGiftStatisticalInfo)
			{
				proHomeTravelCharacterInfo.ReceivedGiftStatisticalInfo.Add(_0024xzb(item2));
			}
			proHomeTravelCharacterInfo.ReceivedLevelRewards.AddRange(item.ReceivedLevelRewards);
			list.Add(proHomeTravelCharacterInfo);
		}
		return list;
	}

	public static IEnumerable<HomeTravelCharacterInfo> _0024xBB(IEnumerable<ProHomeTravelCharacterInfo> p1)
	{
		List<HomeTravelCharacterInfo> list = new List<HomeTravelCharacterInfo>();
		foreach (ProHomeTravelCharacterInfo item in p1)
		{
			HomeTravelCharacterInfo homeTravelCharacterInfo = new HomeTravelCharacterInfo();
			homeTravelCharacterInfo.CharacterId = item.CharacterId;
			homeTravelCharacterInfo.Level = item.Level;
			homeTravelCharacterInfo.Exp = item.Exp;
			homeTravelCharacterInfo.DailyMission = item.DailyMission;
			homeTravelCharacterInfo.DailyReceivedGiftCount = item.DailyReceivedGiftCount;
			foreach (ProDictionary item2 in item.ReceivedGiftStatisticalInfo)
			{
				homeTravelCharacterInfo.ReceivedGiftStatisticalInfo.Add(item2.Key, item2.Value);
			}
			homeTravelCharacterInfo.ReceivedLevelRewards.AddRange(item.ReceivedLevelRewards);
			list.Add(homeTravelCharacterInfo);
		}
		return list;
	}

	public static IEnumerable<ProHomeTravelCityInfo> _0024XBB(IEnumerable<HomeTravelCityInfo> p1)
	{
		List<ProHomeTravelCityInfo> list = new List<ProHomeTravelCityInfo>();
		foreach (HomeTravelCityInfo item in p1)
		{
			ProHomeTravelCityInfo proHomeTravelCityInfo = new ProHomeTravelCityInfo();
			proHomeTravelCityInfo.CityId = item.CityId;
			proHomeTravelCityInfo.Level = item.Level;
			proHomeTravelCityInfo.Exp = item.Exp;
			list.Add(proHomeTravelCityInfo);
		}
		return list;
	}

	public static IEnumerable<HomeTravelCityInfo> _0024yBB(IEnumerable<ProHomeTravelCityInfo> p1)
	{
		List<HomeTravelCityInfo> list = new List<HomeTravelCityInfo>();
		foreach (ProHomeTravelCityInfo item in p1)
		{
			HomeTravelCityInfo homeTravelCityInfo = new HomeTravelCityInfo();
			homeTravelCityInfo.CityId = item.CityId;
			homeTravelCityInfo.Level = item.Level;
			homeTravelCityInfo.Exp = item.Exp;
			list.Add(homeTravelCityInfo);
		}
		return list;
	}

	public static IEnumerable<ProHomeTravelNoteInfo> _0024YBB(IEnumerable<HomeTravelNoteInfo> p1)
	{
		List<ProHomeTravelNoteInfo> list = new List<ProHomeTravelNoteInfo>();
		foreach (HomeTravelNoteInfo item in p1)
		{
			ProHomeTravelNoteInfo proHomeTravelNoteInfo = new ProHomeTravelNoteInfo();
			proHomeTravelNoteInfo.NoteId = item.NoteId;
			proHomeTravelNoteInfo.IsReceiveReward = item.IsReceiveReward;
			list.Add(proHomeTravelNoteInfo);
		}
		return list;
	}

	public static IEnumerable<HomeTravelNoteInfo> _0024zBB(IEnumerable<ProHomeTravelNoteInfo> p1)
	{
		List<HomeTravelNoteInfo> list = new List<HomeTravelNoteInfo>();
		foreach (ProHomeTravelNoteInfo item in p1)
		{
			HomeTravelNoteInfo homeTravelNoteInfo = new HomeTravelNoteInfo();
			homeTravelNoteInfo.NoteId = item.NoteId;
			homeTravelNoteInfo.IsReceiveReward = item.IsReceiveReward;
			list.Add(homeTravelNoteInfo);
		}
		return list;
	}

	public static IEnumerable<ProHomeTravelNoteAchievementInfo> _0024ZBB(IEnumerable<HomeTravelNoteAchievementInfo> p1)
	{
		List<ProHomeTravelNoteAchievementInfo> list = new List<ProHomeTravelNoteAchievementInfo>();
		foreach (HomeTravelNoteAchievementInfo item in p1)
		{
			ProHomeTravelNoteAchievementInfo proHomeTravelNoteAchievementInfo = new ProHomeTravelNoteAchievementInfo();
			proHomeTravelNoteAchievementInfo.AchievementId = item.AchievementId;
			proHomeTravelNoteAchievementInfo.CharacterId = item.CharacterId;
			proHomeTravelNoteAchievementInfo.CompleteTime = item.CompleteTime.Ticks;
			proHomeTravelNoteAchievementInfo.IsComplete = item.IsComplete;
			proHomeTravelNoteAchievementInfo.IsReceiveReward = item.IsReceiveReward;
			list.Add(proHomeTravelNoteAchievementInfo);
		}
		return list;
	}

	public static IEnumerable<HomeTravelNoteAchievementInfo> _0024acB(IEnumerable<ProHomeTravelNoteAchievementInfo> p1)
	{
		List<HomeTravelNoteAchievementInfo> list = new List<HomeTravelNoteAchievementInfo>();
		foreach (ProHomeTravelNoteAchievementInfo item in p1)
		{
			HomeTravelNoteAchievementInfo homeTravelNoteAchievementInfo = new HomeTravelNoteAchievementInfo();
			homeTravelNoteAchievementInfo.AchievementId = item.AchievementId;
			homeTravelNoteAchievementInfo.CharacterId = item.CharacterId;
			homeTravelNoteAchievementInfo.CompleteTime = new DateTime(item.CompleteTime);
			homeTravelNoteAchievementInfo.IsComplete = item.IsComplete;
			homeTravelNoteAchievementInfo.IsReceiveReward = item.IsReceiveReward;
			list.Add(homeTravelNoteAchievementInfo);
		}
		return list;
	}

	public static ProHomeTravelHistoryInfo _0024AcB(HomeTravelHistoryInfo p1)
	{
		ProHomeTravelHistoryInfo proHomeTravelHistoryInfo = new ProHomeTravelHistoryInfo();
		proHomeTravelHistoryInfo.CityId = p1.CityId;
		proHomeTravelHistoryInfo.StartTime = p1.StartTime.Ticks;
		proHomeTravelHistoryInfo.EndTime = p1.EndTime.Ticks;
		proHomeTravelHistoryInfo.CityExp = p1.CityExp;
		proHomeTravelHistoryInfo.CharacterExp = p1.CharacterExp;
		proHomeTravelHistoryInfo.CharacterIds.AddRange(p1.CharacterIds);
		proHomeTravelHistoryInfo.CityReward.AddRange(_0024bWb(p1.CityReward));
		proHomeTravelHistoryInfo.EventTextInfos.AddRange(_0024BcB(p1.EventTextInfos));
		proHomeTravelHistoryInfo.CitySpecialReward.AddRange(_0024bWb(p1.CitySpecialReward));
		proHomeTravelHistoryInfo.CustomId = p1.CustomId;
		proHomeTravelHistoryInfo.FoodIds.AddRange(p1.FoodIds);
		return proHomeTravelHistoryInfo;
	}

	public static HomeTravelHistoryInfo _0024bcB(ProHomeTravelHistoryInfo p1)
	{
		HomeTravelHistoryInfo homeTravelHistoryInfo = new HomeTravelHistoryInfo();
		homeTravelHistoryInfo.CityId = p1.CityId;
		homeTravelHistoryInfo.StartTime = new DateTime(p1.StartTime);
		homeTravelHistoryInfo.EndTime = new DateTime(p1.EndTime);
		homeTravelHistoryInfo.CityExp = p1.CityExp;
		homeTravelHistoryInfo.CharacterExp = p1.CharacterExp;
		homeTravelHistoryInfo.CharacterIds.AddRange(p1.CharacterIds);
		homeTravelHistoryInfo.CityReward.AddRange(_0024cWb(p1.CityReward));
		homeTravelHistoryInfo.EventTextInfos.AddRange(_0024ccB(p1.EventTextInfos));
		homeTravelHistoryInfo.CitySpecialReward.AddRange(_0024cWb(p1.CitySpecialReward));
		homeTravelHistoryInfo.CustomId = p1.CustomId;
		homeTravelHistoryInfo.FoodIds.AddRange(p1.FoodIds);
		return homeTravelHistoryInfo;
	}

	public static IEnumerable<ProHomeTravelEventTextHistoryInfo> _0024BcB(IEnumerable<HomeTravelEventTextHistoryInfo> p1)
	{
		List<ProHomeTravelEventTextHistoryInfo> list = new List<ProHomeTravelEventTextHistoryInfo>();
		foreach (HomeTravelEventTextHistoryInfo item in p1)
		{
			ProHomeTravelEventTextHistoryInfo proHomeTravelEventTextHistoryInfo = new ProHomeTravelEventTextHistoryInfo();
			proHomeTravelEventTextHistoryInfo.TextId = item.TextId;
			proHomeTravelEventTextHistoryInfo.AchievementId = item.AchievementId;
			proHomeTravelEventTextHistoryInfo.IsNewAchievement = item.IsNewAchievement;
			proHomeTravelEventTextHistoryInfo.Reward.AddRange(_0024bWb(item.Reward));
			list.Add(proHomeTravelEventTextHistoryInfo);
		}
		return list;
	}

	public static IEnumerable<HomeTravelEventTextHistoryInfo> _0024ccB(IEnumerable<ProHomeTravelEventTextHistoryInfo> p1)
	{
		List<HomeTravelEventTextHistoryInfo> list = new List<HomeTravelEventTextHistoryInfo>();
		foreach (ProHomeTravelEventTextHistoryInfo item in p1)
		{
			HomeTravelEventTextHistoryInfo homeTravelEventTextHistoryInfo = new HomeTravelEventTextHistoryInfo();
			homeTravelEventTextHistoryInfo.TextId = item.TextId;
			homeTravelEventTextHistoryInfo.AchievementId = item.AchievementId;
			homeTravelEventTextHistoryInfo.IsNewAchievement = item.IsNewAchievement;
			homeTravelEventTextHistoryInfo.Reward.AddRange(_0024cWb(item.Reward));
			list.Add(homeTravelEventTextHistoryInfo);
		}
		return list;
	}

	public static ProHomeAutoTravelData _0024CcB(HomeAutoTravelData p1)
	{
		ProHomeAutoTravelData proHomeAutoTravelData = new ProHomeAutoTravelData();
		proHomeAutoTravelData.CityId = p1.CityId;
		proHomeAutoTravelData.CharacterIds.AddRange(p1.CharacterIds);
		return proHomeAutoTravelData;
	}

	public static HomeAutoTravelData _0024dcB(ProHomeAutoTravelData p1)
	{
		HomeAutoTravelData homeAutoTravelData = new HomeAutoTravelData();
		homeAutoTravelData.CityId = p1.CityId;
		homeAutoTravelData.CharacterIds.AddRange(p1.CharacterIds);
		return homeAutoTravelData;
	}

	public static ProHomeAutoData _0024DcB(HomeAutoData p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProHomeAutoData proHomeAutoData = new ProHomeAutoData();
		proHomeAutoData.IsAuto = p1.IsAuto;
		proHomeAutoData.StartTime = p1.StartTime.Ticks;
		proHomeAutoData.FoodId = p1.FoodId;
		foreach (HomeAutoTravelData travelData in p1.TravelDatas)
		{
			proHomeAutoData.TravelDatas.Add(_0024CcB(travelData));
		}
		return proHomeAutoData;
	}

	public static HomeAutoData _0024ecB(ProHomeAutoData p1)
	{
		if (p1 == null)
		{
			return null;
		}
		HomeAutoData homeAutoData = new HomeAutoData();
		homeAutoData.IsAuto = p1.IsAuto;
		homeAutoData.StartTime = new DateTime(p1.StartTime);
		homeAutoData.FoodId = p1.FoodId;
		foreach (ProHomeAutoTravelData travelData in p1.TravelDatas)
		{
			homeAutoData.TravelDatas.Add(_0024dcB(travelData));
		}
		return homeAutoData;
	}

	public static HotSpringRoleInfo _0024EcB(ProHotSpringRoleInfo p1)
	{
		HotSpringRoleInfo hotSpringRoleInfo = new HotSpringRoleInfo();
		hotSpringRoleInfo.RoleId = p1.RoleId;
		hotSpringRoleInfo.MeetCount = p1.MeetCount;
		hotSpringRoleInfo.HeartCount = p1.HeartCount;
		hotSpringRoleInfo.FinishWishCount = p1.FinishWishCount;
		hotSpringRoleInfo.FinishTimeLimitWishCount = p1.FinishTimeLimitWishCount;
		hotSpringRoleInfo.Feeling = p1.Feeling;
		foreach (int feelingRewardRecord in p1.FeelingRewardRecords)
		{
			hotSpringRoleInfo.FeelingRewardRecords.Add(feelingRewardRecord);
		}
		return hotSpringRoleInfo;
	}

	public static ProHotSpringRoleInfo _0024fcB(HotSpringRoleInfo p1)
	{
		ProHotSpringRoleInfo proHotSpringRoleInfo = new ProHotSpringRoleInfo();
		proHotSpringRoleInfo.RoleId = p1.RoleId;
		proHotSpringRoleInfo.MeetCount = p1.MeetCount;
		proHotSpringRoleInfo.HeartCount = p1.HeartCount;
		proHotSpringRoleInfo.FinishWishCount = p1.FinishWishCount;
		proHotSpringRoleInfo.FinishTimeLimitWishCount = p1.FinishTimeLimitWishCount;
		proHotSpringRoleInfo.Feeling = p1.Feeling;
		proHotSpringRoleInfo.FeelingRewardRecords.AddRange(p1.FeelingRewardRecords);
		return proHotSpringRoleInfo;
	}

	public static HotSpringRoleInteractInfo _0024FcB(ProHotSpringRoleInteractInfo p1)
	{
		return new HotSpringRoleInteractInfo
		{
			RoleId = p1.RoleId,
			HeartCount = p1.HeartCount,
			FinishWishCount = p1.FinishWishCount,
			FinishTimeLimitWishCount = p1.FinishTimeLimitWishCount,
			Feeling = p1.Feeling
		};
	}

	public static ProHotSpringRoleInteractInfo _0024gcB(HotSpringRoleInteractInfo p1)
	{
		return new ProHotSpringRoleInteractInfo
		{
			RoleId = p1.RoleId,
			HeartCount = p1.HeartCount,
			FinishWishCount = p1.FinishWishCount,
			FinishTimeLimitWishCount = p1.FinishTimeLimitWishCount,
			Feeling = p1.Feeling
		};
	}

	public static HotSpringGameStatisticInfo _0024GcB(ProHotSpringGameStatisticInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		HotSpringGameStatisticInfo hotSpringGameStatisticInfo = new HotSpringGameStatisticInfo();
		hotSpringGameStatisticInfo.Score = p1.Score;
		foreach (ProHotSpringRoleInteractInfo roleInfo in p1.RoleInfos)
		{
			if (roleInfo != null)
			{
				hotSpringGameStatisticInfo.RoleInfos.Add(_0024FcB(roleInfo));
			}
		}
		return hotSpringGameStatisticInfo;
	}

	public static ProHotSpringGameStatisticInfo _0024hcB(HotSpringGameStatisticInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProHotSpringGameStatisticInfo proHotSpringGameStatisticInfo = new ProHotSpringGameStatisticInfo();
		proHotSpringGameStatisticInfo.Score = p1.Score;
		foreach (HotSpringRoleInteractInfo roleInfo in p1.RoleInfos)
		{
			if (roleInfo != null)
			{
				proHotSpringGameStatisticInfo.RoleInfos.Add(_0024gcB(roleInfo));
			}
		}
		return proHotSpringGameStatisticInfo;
	}

	public static List<HotSpringBroadcastInfo> _0024HcB(List<ProHotSpringBroadcastInfo> p1)
	{
		List<HotSpringBroadcastInfo> list = new List<HotSpringBroadcastInfo>();
		foreach (ProHotSpringBroadcastInfo item2 in p1)
		{
			HotSpringBroadcastInfo item = new HotSpringBroadcastInfo
			{
				UserId = item2.UserId,
				Name = item2.Name,
				Score = item2.Score
			};
			list.Add(item);
		}
		return list;
	}

	public static IEnumerable<ProHotSpringBroadcastInfo> _0024icB(List<HotSpringBroadcastInfo> p1)
	{
		foreach (HotSpringBroadcastInfo item in p1)
		{
			yield return new ProHotSpringBroadcastInfo
			{
				UserId = item.UserId,
				Name = item.Name,
				Score = item.Score
			};
		}
	}

	public static JewelryPlanInfo _0024IcB(ProJewelryPlanInfo p1)
	{
		return new JewelryPlanInfo
		{
			m_charId = p1.CharId,
			m_index = p1.Index,
			m_name = p1.Name,
			m_jewelryIds = p1.JewelryIds.ToArray()
		};
	}

	public static ProJewelryPlanInfo _0024jcB(JewelryPlanInfo p1)
	{
		ProJewelryPlanInfo proJewelryPlanInfo = new ProJewelryPlanInfo();
		proJewelryPlanInfo.CharId = p1.m_charId;
		proJewelryPlanInfo.Index = p1.m_index;
		proJewelryPlanInfo.Name = p1.m_name;
		proJewelryPlanInfo.JewelryIds.AddRange(p1.m_jewelryIds);
		return proJewelryPlanInfo;
	}

	public static ProJiuRuProEntryInfo _0024JcB(JiuRuProEntryInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProJiuRuProEntryInfo proJiuRuProEntryInfo = new ProJiuRuProEntryInfo();
		if (p1.SelectAffixIds != null)
		{
			foreach (int selectAffixId in p1.SelectAffixIds)
			{
				proJiuRuProEntryInfo.SelectAffixIds.Add(selectAffixId);
			}
		}
		proJiuRuProEntryInfo.EntryId = p1.EntryId;
		proJiuRuProEntryInfo.TopLevel = p1.TopLevel;
		proJiuRuProEntryInfo.BattleHeighLevel = p1.BattleHeighLevel;
		proJiuRuProEntryInfo.BattleHeighLevelRound = p1.BattleHeighLevelRound;
		proJiuRuProEntryInfo.TotalBattleNum = p1.TotalBattleNum;
		proJiuRuProEntryInfo.GetRankReward = p1.GetRankReward;
		proJiuRuProEntryInfo.StartTime = p1.StartTime.Ticks;
		proJiuRuProEntryInfo.EndTime = p1.EndTime.Ticks;
		return proJiuRuProEntryInfo;
	}

	public static JiuRuProEntryInfo _0024kcB(ProJiuRuProEntryInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		JiuRuProEntryInfo jiuRuProEntryInfo = new JiuRuProEntryInfo();
		if (p1.SelectAffixIds != null)
		{
			foreach (int selectAffixId in p1.SelectAffixIds)
			{
				jiuRuProEntryInfo.SelectAffixIds.Add(selectAffixId);
			}
		}
		jiuRuProEntryInfo.EntryId = p1.EntryId;
		jiuRuProEntryInfo.TopLevel = p1.TopLevel;
		jiuRuProEntryInfo.BattleHeighLevel = p1.BattleHeighLevel;
		jiuRuProEntryInfo.BattleHeighLevelRound = p1.BattleHeighLevelRound;
		jiuRuProEntryInfo.TotalBattleNum = p1.TotalBattleNum;
		jiuRuProEntryInfo.GetRankReward = p1.GetRankReward;
		jiuRuProEntryInfo.StartTime = new DateTime(p1.StartTime);
		jiuRuProEntryInfo.EndTime = new DateTime(p1.EndTime);
		return jiuRuProEntryInfo;
	}

	public static ProJiuRuProBattleCompletedInfo _0024KcB(JiuRuProBattleCompletedInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProJiuRuProBattleCompletedInfo proJiuRuProBattleCompletedInfo = new ProJiuRuProBattleCompletedInfo();
		if (p1.CharInfos != null)
		{
			foreach (CharSimpleInfo charInfo in p1.CharInfos)
			{
				proJiuRuProBattleCompletedInfo.CharInfos.Add(_0024Vyb(charInfo));
			}
		}
		proJiuRuProBattleCompletedInfo.EntryId = p1.EntryId;
		return proJiuRuProBattleCompletedInfo;
	}

	public static JiuRuProBattleCompletedInfo _0024lcB(ProJiuRuProBattleCompletedInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		JiuRuProBattleCompletedInfo jiuRuProBattleCompletedInfo = new JiuRuProBattleCompletedInfo();
		if (p1.CharInfos != null)
		{
			foreach (ProCharSimpleInfo charInfo in p1.CharInfos)
			{
				jiuRuProBattleCompletedInfo.CharInfos.Add(_0024vyb(charInfo));
			}
		}
		jiuRuProBattleCompletedInfo.EntryId = p1.EntryId;
		return jiuRuProBattleCompletedInfo;
	}

	public static JiuruCompanionEnterInfo _0024LcB(ProJiuruCompanionEnterInfo p1)
	{
		return new JiuruCompanionEnterInfo
		{
			EnterType = p1.EnterType,
			Grade = p1.Grade,
			DifficultyLevel = p1.DifficultyLevel
		};
	}

	public static ProJiuruCompanionEnterInfo _0024mcB(JiuruCompanionEnterInfo p1)
	{
		return new ProJiuruCompanionEnterInfo
		{
			EnterType = p1.EnterType,
			Grade = p1.Grade,
			DifficultyLevel = p1.DifficultyLevel
		};
	}

	public static JiuruTowerFormationInfo _0024McB(ProJiuruTowerFormationInfo p1)
	{
		JiuruTowerFormationInfo jiuruTowerFormationInfo = new JiuruTowerFormationInfo(p1.SubLevelId);
		foreach (int formation in p1.Formations)
		{
			jiuruTowerFormationInfo.Formations.Add(formation);
		}
		return jiuruTowerFormationInfo;
	}

	public static ProJiuruTowerFormationInfo _0024ncB(JiuruTowerFormationInfo p1)
	{
		ProJiuruTowerFormationInfo proJiuruTowerFormationInfo = new ProJiuruTowerFormationInfo();
		proJiuruTowerFormationInfo.SubLevelId = p1.SubLevelId;
		proJiuruTowerFormationInfo.Formations.AddRange(p1.Formations);
		return proJiuruTowerFormationInfo;
	}

	public static LockGameFuncParam _0024NcB(ProLockGameFuncParam p1)
	{
		LockGameFuncParam lockGameFuncParam = new LockGameFuncParam();
		lockGameFuncParam.P1 = p1.P1;
		lockGameFuncParam.P2.AddRange(p1.P2);
		return lockGameFuncParam;
	}

	public static ProLockGameFuncParam _0024ocB(LockGameFuncParam p1)
	{
		ProLockGameFuncParam proLockGameFuncParam = new ProLockGameFuncParam();
		proLockGameFuncParam.P1 = p1.P1;
		proLockGameFuncParam.P2.AddRange(p1.P2);
		return proLockGameFuncParam;
	}

	public static ProMail _0024OcB(Mail p1)
	{
		ProMail pbMail = new ProMail();
		if (p1.MailType == MailType.MailType_Custom)
		{
			CustomMail customMail = p1 as CustomMail;
			pbMail.CustomInfo = new ProCustomMailInfo();
			pbMail.CustomInfo.ExpiredTime = customMail.ExpiredTime;
			pbMail.CustomInfo.ReadExpiredTime = customMail.ReadExpiredTime;
			pbMail.CustomInfo.Title = customMail.Title;
			pbMail.CustomInfo.Content = customMail.Content;
			pbMail.CustomInfo.GotDeleted = customMail.GotDeleted;
			pbMail.CustomInfo.JumpFuncType = (int)customMail.JumpFuncType;
			if (customMail.Attachments.Count > 0)
			{
				customMail.Attachments.ForEach((ItemInfo p2) =>
				{
					pbMail.CustomInfo.Attachments.Add(_0024AWb(p2));
				});
			}
		}
		else
		{
			TemplateMail templateMail = p1 as TemplateMail;
			pbMail.TemplateInfo = new ProTemplateMailInfo();
			pbMail.TemplateInfo.ContentParams.AddRange(templateMail.ContentParams);
			pbMail.TemplateInfo.TemplateId = templateMail.Config.ID;
		}
		pbMail.MailType = (int)p1.MailType;
		pbMail.InstanceId = p1.InstanceId;
		pbMail.Status = (int)p1.Status;
		pbMail.SendTime = p1.SendTime.Ticks;
		pbMail.ReadedOrGotAttachmentTime = p1.ReadTime.Ticks;
		pbMail.ExtParams = string.Copy(p1._0024vJb());
		return pbMail;
	}

	public static List<ProMail> _0024pcB(List<Mail> p1)
	{
		List<ProMail> list = new List<ProMail>();
		foreach (Mail item in p1)
		{
			list.Add(_0024OcB(item));
		}
		return list;
	}

	public static Mail _0024PcB(ProMail p1)
	{
		Mail mail = null;
		if (p1.MailType == 1)
		{
			CustomMail info = new CustomMail();
			info.ExpiredTime = p1.CustomInfo.ExpiredTime;
			info.ReadExpiredTime = p1.CustomInfo.ReadExpiredTime;
			info.Title = p1.CustomInfo.Title;
			info.Content = p1.CustomInfo.Content;
			info.GotDeleted = p1.CustomInfo.GotDeleted;
			info.JumpFuncType = (GameFunctionType)p1.CustomInfo.JumpFuncType;
			if (p1.CustomInfo.Attachments.Count > 0)
			{
				p1.CustomInfo.Attachments.ForEach((ProItemInfo p2) =>
				{
					info.Attachments.Add(_0024BWb(p2));
				});
			}
			mail = info;
		}
		else
		{
			mail = new TemplateMail(p1.TemplateInfo.TemplateId, p1.TemplateInfo.ContentParams);
		}
		mail.MailType = (MailType)p1.MailType;
		mail.InstanceId = p1.InstanceId;
		mail.Status = (MailStatus)p1.Status;
		mail.SendTime = new DateTime(p1.SendTime);
		mail.ReadTime = new DateTime(p1.ReadedOrGotAttachmentTime);
		mail._0024UJb(p1.ExtParams);
		return mail;
	}

	public static List<Mail> _0024qcB(List<ProMail> p1)
	{
		List<Mail> list = new List<Mail>();
		foreach (ProMail item in p1)
		{
			list.Add(_0024PcB(item));
		}
		return list;
	}

	public static MailAttachmentInfo _0024QcB(ProMailAttachmentInfo p1)
	{
		MailAttachmentInfo mailAttachmentInfo = new MailAttachmentInfo();
		mailAttachmentInfo.InstanceId = p1.InstanceId;
		mailAttachmentInfo.Attachment = _0024Zwb(p1.Attachment);
		foreach (ProAddCurrencyRule addCurrencyRule in p1.AddCurrencyRules)
		{
			mailAttachmentInfo.AddCurrencyRules.Add(_0024AZb(addCurrencyRule));
		}
		return mailAttachmentInfo;
	}

	public static ProMailAttachmentInfo _0024rcB(MailAttachmentInfo p1)
	{
		ProMailAttachmentInfo proMailAttachmentInfo = new ProMailAttachmentInfo();
		proMailAttachmentInfo.InstanceId = p1.InstanceId;
		proMailAttachmentInfo.Attachment.AddRange(_0024aWb(p1.Attachment));
		foreach (AddCurrencyRule addCurrencyRule in p1.AddCurrencyRules)
		{
			proMailAttachmentInfo.AddCurrencyRules.Add(_0024bZb(addCurrencyRule));
		}
		return proMailAttachmentInfo;
	}

	public static ProMajorBattleFieldPlayerInfo _0024RcB(Dictionary<int, MajorBattleFieldEntryInfo> p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProMajorBattleFieldPlayerInfo proMajorBattleFieldPlayerInfo = new ProMajorBattleFieldPlayerInfo();
		foreach (KeyValuePair<int, MajorBattleFieldEntryInfo> item in p1.OrderBy((KeyValuePair<int, MajorBattleFieldEntryInfo> keyValuePair) => keyValuePair.Key))
		{
			proMajorBattleFieldPlayerInfo.Entries.Add(item.Key, _0024ScB(item.Value));
		}
		return proMajorBattleFieldPlayerInfo;
	}

	public static Dictionary<int, MajorBattleFieldEntryInfo> _0024scB(ProMajorBattleFieldPlayerInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		Dictionary<int, MajorBattleFieldEntryInfo> dictionary = new Dictionary<int, MajorBattleFieldEntryInfo>();
		foreach (KeyValuePair<int, ProMajorBattleFieldEntryInfo> item in p1.Entries.OrderBy((KeyValuePair<int, ProMajorBattleFieldEntryInfo> keyValuePair) => keyValuePair.Key))
		{
			dictionary.Add(item.Key, _0024tcB(item.Value));
		}
		return dictionary;
	}

	public static ProMajorBattleFieldEntryInfo _0024ScB(MajorBattleFieldEntryInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProMajorBattleFieldEntryInfo proMajorBattleFieldEntryInfo = new ProMajorBattleFieldEntryInfo();
		proMajorBattleFieldEntryInfo.EntryId = p1.EntryId;
		proMajorBattleFieldEntryInfo.IsCompleted = p1.IsCompleted;
		foreach (KeyValuePair<int, bool> item in p1.AnecdoteRewardStates.OrderBy((KeyValuePair<int, bool> keyValuePair) => keyValuePair.Key))
		{
			proMajorBattleFieldEntryInfo.AnecdoteRewardStates.Add(item.Key, item.Value);
		}
		foreach (KeyValuePair<int, bool> item2 in p1.PerformanceRewardStates.OrderBy((KeyValuePair<int, bool> keyValuePair) => keyValuePair.Key))
		{
			proMajorBattleFieldEntryInfo.PerformanceRewardStates.Add(item2.Key, item2.Value);
		}
		proMajorBattleFieldEntryInfo.CurrentRun = _0024TcB(p1.CurrentRun);
		return proMajorBattleFieldEntryInfo;
	}

	public static MajorBattleFieldEntryInfo _0024tcB(ProMajorBattleFieldEntryInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		MajorBattleFieldEntryInfo majorBattleFieldEntryInfo = new MajorBattleFieldEntryInfo();
		majorBattleFieldEntryInfo.EntryId = p1.EntryId;
		majorBattleFieldEntryInfo.IsCompleted = p1.IsCompleted;
		foreach (KeyValuePair<int, bool> item in p1.AnecdoteRewardStates.OrderBy((KeyValuePair<int, bool> keyValuePair) => keyValuePair.Key))
		{
			majorBattleFieldEntryInfo.AnecdoteRewardStates.Add(item.Key, item.Value);
		}
		foreach (KeyValuePair<int, bool> item2 in p1.PerformanceRewardStates.OrderBy((KeyValuePair<int, bool> keyValuePair) => keyValuePair.Key))
		{
			majorBattleFieldEntryInfo.PerformanceRewardStates.Add(item2.Key, item2.Value);
		}
		majorBattleFieldEntryInfo.CurrentRun = _0024ucB(p1.CurrentRun);
		return majorBattleFieldEntryInfo;
	}

	public static ProMajorBattleFieldRunInfo _0024TcB(MajorBattleFieldRunInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProMajorBattleFieldRunInfo proMajorBattleFieldRunInfo = new ProMajorBattleFieldRunInfo();
		proMajorBattleFieldRunInfo.EntryId = p1.EntryId;
		proMajorBattleFieldRunInfo.IsFinish = p1.IsFinish;
		proMajorBattleFieldRunInfo.Day = p1.Day;
		proMajorBattleFieldRunInfo.Supply = p1.Supply;
		proMajorBattleFieldRunInfo.MaxSupply = p1.MaxSupply;
		proMajorBattleFieldRunInfo.Difficulty = p1.Difficulty;
		proMajorBattleFieldRunInfo.CommanderCharIds.AddRange(p1.CommanderCharIds);
		proMajorBattleFieldRunInfo.DeputyCharIds.AddRange(p1.DeputyCharIds);
		foreach (KeyValuePair<int, MajorBattleFieldTeamInfo> item in p1.Teams.OrderBy((KeyValuePair<int, MajorBattleFieldTeamInfo> keyValuePair) => keyValuePair.Key))
		{
			proMajorBattleFieldRunInfo.Teams.Add(item.Key, _0024UcB(item.Value));
		}
		foreach (KeyValuePair<int, MajorBattleFieldGridInfo> item2 in p1.Grids.OrderBy((KeyValuePair<int, MajorBattleFieldGridInfo> keyValuePair) => keyValuePair.Key))
		{
			proMajorBattleFieldRunInfo.Grids.Add(item2.Key, _0024VcB(item2.Value));
		}
		foreach (KeyValuePair<int, MajorBattleFieldRouteConnectivityConfig> item3 in p1.Routes.OrderBy((KeyValuePair<int, MajorBattleFieldRouteConnectivityConfig> keyValuePair) => keyValuePair.Key))
		{
			proMajorBattleFieldRunInfo.Routes.Add(item3.Key, (int)item3.Value);
		}
		foreach (KeyValuePair<int, MajorBattleFieldEnemyInfo> item4 in p1.Enemies.OrderBy((KeyValuePair<int, MajorBattleFieldEnemyInfo> keyValuePair) => keyValuePair.Key))
		{
			proMajorBattleFieldRunInfo.Enemies.Add(item4.Key, _0024XcB(item4.Value));
		}
		proMajorBattleFieldRunInfo.CompletedEventIds.AddRange(p1.CompletedEventIds.OrderBy((int result) => result));
		return proMajorBattleFieldRunInfo;
	}

	public static MajorBattleFieldRunInfo _0024ucB(ProMajorBattleFieldRunInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = new MajorBattleFieldRunInfo();
		majorBattleFieldRunInfo.EntryId = p1.EntryId;
		majorBattleFieldRunInfo.IsFinish = p1.IsFinish;
		majorBattleFieldRunInfo.Day = p1.Day;
		majorBattleFieldRunInfo.Supply = p1.Supply;
		majorBattleFieldRunInfo.MaxSupply = p1.MaxSupply;
		majorBattleFieldRunInfo.Difficulty = p1.Difficulty;
		majorBattleFieldRunInfo.CommanderCharIds.AddRange(p1.CommanderCharIds);
		majorBattleFieldRunInfo.DeputyCharIds.AddRange(p1.DeputyCharIds);
		foreach (KeyValuePair<int, ProMajorBattleFieldTeamInfo> item in p1.Teams.OrderBy((KeyValuePair<int, ProMajorBattleFieldTeamInfo> keyValuePair) => keyValuePair.Key))
		{
			majorBattleFieldRunInfo.Teams.Add(item.Key, _0024vcB(item.Value));
		}
		foreach (KeyValuePair<int, ProMajorBattleFieldGridInfo> item2 in p1.Grids.OrderBy((KeyValuePair<int, ProMajorBattleFieldGridInfo> keyValuePair) => keyValuePair.Key))
		{
			majorBattleFieldRunInfo.Grids.Add(item2.Key, _0024wcB(item2.Value));
		}
		foreach (KeyValuePair<int, int> item3 in p1.Routes.OrderBy((KeyValuePair<int, int> keyValuePair) => keyValuePair.Key))
		{
			if (item3.Key <= 0 || !Enum.IsDefined(typeof(MajorBattleFieldRouteConnectivityConfig), item3.Value) || item3.Value == 0)
			{
				throw new ArgumentException("Invalid MajorBattleField route", "source");
			}
			majorBattleFieldRunInfo.Routes.Add(item3.Key, (MajorBattleFieldRouteConnectivityConfig)item3.Value);
		}
		foreach (KeyValuePair<int, ProMajorBattleFieldEnemyInfo> item4 in p1.Enemies.OrderBy((KeyValuePair<int, ProMajorBattleFieldEnemyInfo> keyValuePair) => keyValuePair.Key))
		{
			majorBattleFieldRunInfo.Enemies.Add(item4.Key, _0024ycB(item4.Value));
		}
		majorBattleFieldRunInfo.CompletedEventIds.AddRange(p1.CompletedEventIds.OrderBy((int result) => result));
		return majorBattleFieldRunInfo;
	}

	public static ProMajorBattleFieldTeamInfo _0024UcB(MajorBattleFieldTeamInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProMajorBattleFieldTeamInfo proMajorBattleFieldTeamInfo = new ProMajorBattleFieldTeamInfo();
		proMajorBattleFieldTeamInfo.TeamId = p1.TeamId;
		proMajorBattleFieldTeamInfo.DeputyCharIds.AddRange(p1.DeputyCharIds);
		proMajorBattleFieldTeamInfo.IsDeployed = p1.IsDeployed;
		proMajorBattleFieldTeamInfo.GridId = p1.GridId;
		proMajorBattleFieldTeamInfo.ActionCountUsed = p1.ActionCountUsed;
		proMajorBattleFieldTeamInfo.BattleWinCount = p1.BattleWinCount;
		proMajorBattleFieldTeamInfo.BattleInfo = _0024YcB(p1.BattleInfo);
		proMajorBattleFieldTeamInfo.ExtraMoveCost = p1.ExtraMoveCost;
		proMajorBattleFieldTeamInfo.ExtraDailyActionCount = p1.ExtraDailyActionCount;
		proMajorBattleFieldTeamInfo.LastReturnDay = p1.LastReturnDay;
		foreach (KeyValuePair<int, int> item in p1.CharHpRemainPercent.OrderBy((KeyValuePair<int, int> keyValuePair) => keyValuePair.Key))
		{
			proMajorBattleFieldTeamInfo.CharHpRemainPercent.Add(item.Key, item.Value);
		}
		return proMajorBattleFieldTeamInfo;
	}

	public static MajorBattleFieldTeamInfo _0024vcB(ProMajorBattleFieldTeamInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		MajorBattleFieldTeamInfo majorBattleFieldTeamInfo = new MajorBattleFieldTeamInfo();
		majorBattleFieldTeamInfo.TeamId = p1.TeamId;
		majorBattleFieldTeamInfo.DeputyCharIds.AddRange(p1.DeputyCharIds);
		majorBattleFieldTeamInfo.IsDeployed = p1.IsDeployed;
		majorBattleFieldTeamInfo.GridId = p1.GridId;
		majorBattleFieldTeamInfo.ActionCountUsed = p1.ActionCountUsed;
		majorBattleFieldTeamInfo.BattleWinCount = p1.BattleWinCount;
		majorBattleFieldTeamInfo.BattleInfo = _0024zcB(p1.BattleInfo);
		majorBattleFieldTeamInfo.ExtraMoveCost = p1.ExtraMoveCost;
		majorBattleFieldTeamInfo.ExtraDailyActionCount = p1.ExtraDailyActionCount;
		majorBattleFieldTeamInfo.LastReturnDay = p1.LastReturnDay;
		foreach (KeyValuePair<int, int> item in p1.CharHpRemainPercent.OrderBy((KeyValuePair<int, int> keyValuePair) => keyValuePair.Key))
		{
			majorBattleFieldTeamInfo.CharHpRemainPercent.Add(item.Key, item.Value);
		}
		return majorBattleFieldTeamInfo;
	}

	public static ProMajorBattleFieldGridInfo _0024VcB(MajorBattleFieldGridInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProMajorBattleFieldGridInfo proMajorBattleFieldGridInfo = new ProMajorBattleFieldGridInfo();
		proMajorBattleFieldGridInfo.GridId = p1.GridId;
		proMajorBattleFieldGridInfo.Owner = (int)p1.Owner;
		proMajorBattleFieldGridInfo.BattleSceneOverrideConfId = p1.BattleSceneOverrideConfId;
		proMajorBattleFieldGridInfo.StaticEffectIds.AddRange(p1.StaticEffectIds);
		proMajorBattleFieldGridInfo.DynamicEffects.AddRange(p1.DynamicEffects.Select((MajorBattleFieldGridEffectStateInfo majorBattleFieldGridEffectStateInfo) => (majorBattleFieldGridEffectStateInfo == null) ? null : new ProMajorBattleFieldGridEffectStateInfo
		{
			SourceGridId = majorBattleFieldGridEffectStateInfo.SourceGridId,
			GridEffectConfId = majorBattleFieldGridEffectStateInfo.GridEffectConfId,
			ActivationOrder = majorBattleFieldGridEffectStateInfo.ActivationOrder
		}));
		return proMajorBattleFieldGridInfo;
	}

	public static MajorBattleFieldGridInfo _0024wcB(ProMajorBattleFieldGridInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		MajorBattleFieldGridInfo majorBattleFieldGridInfo = new MajorBattleFieldGridInfo();
		majorBattleFieldGridInfo.GridId = p1.GridId;
		majorBattleFieldGridInfo.Owner = (MajorBattleFieldInitialOwner)p1.Owner;
		majorBattleFieldGridInfo.BattleSceneOverrideConfId = p1.BattleSceneOverrideConfId;
		majorBattleFieldGridInfo.StaticEffectIds.AddRange(p1.StaticEffectIds);
		majorBattleFieldGridInfo.DynamicEffects.AddRange(p1.DynamicEffects.Select((ProMajorBattleFieldGridEffectStateInfo proMajorBattleFieldGridEffectStateInfo) => (proMajorBattleFieldGridEffectStateInfo == null) ? null : new MajorBattleFieldGridEffectStateInfo
		{
			SourceGridId = proMajorBattleFieldGridEffectStateInfo.SourceGridId,
			GridEffectConfId = proMajorBattleFieldGridEffectStateInfo.GridEffectConfId,
			ActivationOrder = proMajorBattleFieldGridEffectStateInfo.ActivationOrder
		}));
		return majorBattleFieldGridInfo;
	}

	public static ProMajorBattleFieldGridEffectStateInfo _0024WcB(MajorBattleFieldGridEffectStateInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProMajorBattleFieldGridEffectStateInfo
		{
			SourceGridId = p1.SourceGridId,
			GridEffectConfId = p1.GridEffectConfId,
			ActivationOrder = p1.ActivationOrder
		};
	}

	public static MajorBattleFieldGridEffectStateInfo _0024xcB(ProMajorBattleFieldGridEffectStateInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new MajorBattleFieldGridEffectStateInfo
		{
			SourceGridId = p1.SourceGridId,
			GridEffectConfId = p1.GridEffectConfId,
			ActivationOrder = p1.ActivationOrder
		};
	}

	public static ProMajorBattleFieldEnemyInfo _0024XcB(MajorBattleFieldEnemyInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProMajorBattleFieldEnemyInfo
		{
			EnemyId = p1.EnemyId,
			GridId = p1.GridId,
			IsDefeated = p1.IsDefeated
		};
	}

	public static MajorBattleFieldEnemyInfo _0024ycB(ProMajorBattleFieldEnemyInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new MajorBattleFieldEnemyInfo
		{
			EnemyId = p1.EnemyId,
			GridId = p1.GridId,
			IsDefeated = p1.IsDefeated
		};
	}

	public static ProMajorBattleFieldTeamBattleInfo _0024YcB(MajorBattleFieldTeamBattleInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProMajorBattleFieldTeamBattleInfo proMajorBattleFieldTeamBattleInfo = new ProMajorBattleFieldTeamBattleInfo();
		proMajorBattleFieldTeamBattleInfo.FromGridId = p1.FromGridId;
		proMajorBattleFieldTeamBattleInfo.TargetGridId = p1.TargetGridId;
		proMajorBattleFieldTeamBattleInfo.PathGridIds.AddRange(p1.PathGridIds);
		return proMajorBattleFieldTeamBattleInfo;
	}

	public static MajorBattleFieldTeamBattleInfo _0024zcB(ProMajorBattleFieldTeamBattleInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		MajorBattleFieldTeamBattleInfo majorBattleFieldTeamBattleInfo = new MajorBattleFieldTeamBattleInfo();
		majorBattleFieldTeamBattleInfo.FromGridId = p1.FromGridId;
		majorBattleFieldTeamBattleInfo.TargetGridId = p1.TargetGridId;
		majorBattleFieldTeamBattleInfo.PathGridIds.AddRange(p1.PathGridIds);
		return majorBattleFieldTeamBattleInfo;
	}

	public static ProcessingMissionInfo _0024ZcB(ProProcessingMissionInfo p1)
	{
		return new ProcessingMissionInfo
		{
			m_id = p1.Id,
			m_completedWaitConfirm = p1.CompletedWaitConfirm,
			m_progress = p1.Progress,
			m_rewardLockTime = new DateTime(p1.RewardLockTime)
		};
	}

	public static ProProcessingMissionInfo _0024aCB(ProcessingMissionInfo p1)
	{
		return new ProProcessingMissionInfo
		{
			Id = p1.m_id,
			CompletedWaitConfirm = p1.m_completedWaitConfirm,
			Progress = p1.m_progress,
			RewardLockTime = p1.m_rewardLockTime.Ticks
		};
	}

	public static NoviceMissionInfo _0024ACB(ProNoviceMissionInfo p1)
	{
		NoviceMissionInfo noviceMissionInfo = new NoviceMissionInfo
		{
			m_noviceScore = p1.NoviceScore,
			m_groupId = p1.GroupId
		};
		foreach (ProNoviceMissionInfo.Types.NoviceStageInfo item in p1.RewardStatus)
		{
			noviceMissionInfo.m_rewardStatus.Add(item.StageId, item.Status);
		}
		foreach (int extraReward in p1.ExtraRewards)
		{
			noviceMissionInfo.m_extraRewards.Add(extraReward);
		}
		return noviceMissionInfo;
	}

	public static ProNoviceMissionInfo _0024bCB(NoviceMissionInfo p1)
	{
		ProNoviceMissionInfo proNoviceMissionInfo = new ProNoviceMissionInfo
		{
			NoviceScore = p1.m_noviceScore,
			GroupId = p1.m_groupId
		};
		foreach (KeyValuePair<int, bool> item in p1.m_rewardStatus)
		{
			proNoviceMissionInfo.RewardStatus.Add(new ProNoviceMissionInfo.Types.NoviceStageInfo
			{
				StageId = item.Key,
				Status = item.Value
			});
		}
		proNoviceMissionInfo.ExtraRewards.AddRange(p1.m_extraRewards);
		return proNoviceMissionInfo;
	}

	public static NoviceLevelMissionInfo _0024BCB(ProNoviceLevelMissionInfo p1)
	{
		NoviceLevelMissionInfo noviceLevelMissionInfo = new NoviceLevelMissionInfo
		{
			Status = (NoviceLevelMissionStatus)p1.Status,
			IsCharged = p1.IsCharged,
			Score = p1.Score
		};
		noviceLevelMissionInfo.OpenTime = new DateTime(p1.OpenTime);
		foreach (int freeReward in p1.FreeRewards)
		{
			noviceLevelMissionInfo.FreeRewards.Add(freeReward);
		}
		foreach (int chargeReward in p1.ChargeRewards)
		{
			noviceLevelMissionInfo.ChargeRewards.Add(chargeReward);
		}
		return noviceLevelMissionInfo;
	}

	public static ProNoviceLevelMissionInfo _0024cCB(NoviceLevelMissionInfo p1)
	{
		ProNoviceLevelMissionInfo proNoviceLevelMissionInfo = new ProNoviceLevelMissionInfo();
		proNoviceLevelMissionInfo.Status = (int)p1.Status;
		proNoviceLevelMissionInfo.OpenTime = p1.OpenTime.Ticks;
		proNoviceLevelMissionInfo.IsCharged = p1.IsCharged;
		proNoviceLevelMissionInfo.Score = p1.Score;
		proNoviceLevelMissionInfo.FreeRewards.AddRange(p1.FreeRewards);
		proNoviceLevelMissionInfo.ChargeRewards.AddRange(p1.ChargeRewards);
		return proNoviceLevelMissionInfo;
	}

	public static MotseTheoryUnit _0024CCB(ProMotseTheoryUnit p1)
	{
		MotseTheoryUnit info = new MotseTheoryUnit();
		info.Id = p1.Id;
		info.GotHighestScore = p1.GotHighestScore;
		info.Complete2ScenarioId = p1.Complete2ScenarioId;
		info.DailyChallengeTimes = p1.DailyChallengeTimes;
		info.MissionScores = p1.MissionScores;
		p1.ReceivedRewardIds.ForEach((int item) =>
		{
			info.ReceivedRewardIds.Add(item);
		});
		p1.ReceivedMissionScoreRewardIds.ForEach((int item) =>
		{
			info.ReceivedMissionScoreRewardIds.Add(item);
		});
		return info;
	}

	public static ProMotseTheoryUnit _0024dCB(MotseTheoryUnit p1)
	{
		ProMotseTheoryUnit proMotseTheoryUnit = new ProMotseTheoryUnit();
		proMotseTheoryUnit.Id = p1.Id;
		proMotseTheoryUnit.GotHighestScore = p1.GotHighestScore;
		proMotseTheoryUnit.Complete2ScenarioId = p1.Complete2ScenarioId;
		proMotseTheoryUnit.DailyChallengeTimes = p1.DailyChallengeTimes;
		proMotseTheoryUnit.ReceivedRewardIds.AddRange(p1.ReceivedRewardIds);
		proMotseTheoryUnit.ReceivedMissionScoreRewardIds.AddRange(p1.ReceivedMissionScoreRewardIds);
		proMotseTheoryUnit.MissionScores = p1.MissionScores;
		return proMotseTheoryUnit;
	}

	public static MountainBattleNodeInfo _0024DCB(ProMountainBattleNodeInfo p1)
	{
		return new MountainBattleNodeInfo
		{
			NodeType = MountainNodeType.MountainNodeType_Battle,
			NodeId = p1.Node,
			BattleAssistId = p1.BattleAssistId,
			BattleId = p1.BattleId
		};
	}

	public static ProMountainBattleNodeInfo _0024eCB(MountainBattleNodeInfo p1)
	{
		return new ProMountainBattleNodeInfo
		{
			Node = p1.NodeId,
			BattleAssistId = p1.BattleAssistId,
			BattleId = p1.BattleId
		};
	}

	public static MountainEventNodeInfo _0024ECB(ProMountainEventNodeInfo p1)
	{
		MountainEventNodeInfo info = new MountainEventNodeInfo();
		info.NodeId = p1.Node;
		p1.EventInfos.ForEach((ProMountainEventInfo p2) =>
		{
			info.EventInfos.Add(_0024FCB(p2));
		});
		return info;
	}

	public static ProMountainEventNodeInfo _0024fCB(MountainEventNodeInfo p1)
	{
		ProMountainEventNodeInfo pbInfo = new ProMountainEventNodeInfo();
		pbInfo.Node = p1.NodeId;
		p1.EventInfos.ForEach((MountainEventInfo p2) =>
		{
			pbInfo.EventInfos.Add(_0024gCB(p2));
		});
		return pbInfo;
	}

	public static MountainEventInfo _0024FCB(ProMountainEventInfo p1)
	{
		MountainEventInfo info = new MountainEventInfo();
		info.EventType = (MountainEventNodeType)p1.EventType;
		info.EventId = p1.EventId;
		info.PrayBuffId = p1.PrayBuffId;
		info.ShopItemIndexes.AddRange(p1.ShopItemIndexes);
		p1.DialogRewardIndexes.ForEach((int num) =>
		{
			info.DialogRewardIndexes.Add((sbyte)num);
		});
		return info;
	}

	public static ProMountainEventInfo _0024gCB(MountainEventInfo p1)
	{
		ProMountainEventInfo pbInfo = new ProMountainEventInfo();
		pbInfo.EventType = (int)p1.EventType;
		pbInfo.EventId = p1.EventId;
		pbInfo.PrayBuffId = p1.PrayBuffId;
		pbInfo.ShopItemIndexes.AddRange(p1.ShopItemIndexes);
		p1.DialogRewardIndexes.ForEach((sbyte item) =>
		{
			pbInfo.DialogRewardIndexes.Add(item);
		});
		return pbInfo;
	}

	public static ProOldRegionCopyInfo _0024GCB(OldRegionCopyInfo p1)
	{
		return new ProOldRegionCopyInfo
		{
			Id = p1.Id,
			Score = p1.Score
		};
	}

	public static OldRegionCopyInfo _0024hCB(ProOldRegionCopyInfo p1)
	{
		return new OldRegionCopyInfo
		{
			Id = p1.Id,
			Score = p1.Score
		};
	}

	public static ProOldRegionLevelInfo _0024HCB(OldRegionLevelInfo p1)
	{
		return new ProOldRegionLevelInfo
		{
			Id = p1.Id,
			Score = p1.Score
		};
	}

	public static OldRegionLevelInfo _0024iCB(ProOldRegionLevelInfo p1)
	{
		return new OldRegionLevelInfo
		{
			Id = p1.Id,
			Score = p1.Score
		};
	}

	public static ProOldRegionHighestInfo _0024ICB(OldRegionHighestInfo p1)
	{
		ProOldRegionHighestInfo proOldRegionHighestInfo = new ProOldRegionHighestInfo();
		proOldRegionHighestInfo.Type = (int)p1.Type;
		proOldRegionHighestInfo.Score = p1.Score;
		proOldRegionHighestInfo.BattleAchievementIndexes.AddRange(p1.BattleAchievementIndexes);
		return proOldRegionHighestInfo;
	}

	public static OldRegionHighestInfo _0024jCB(ProOldRegionHighestInfo p1)
	{
		OldRegionHighestInfo oldRegionHighestInfo = new OldRegionHighestInfo((OldRegionCopyBattleType)p1.Type);
		oldRegionHighestInfo.Score = p1.Score;
		oldRegionHighestInfo.BattleAchievementIndexes.AddRange(p1.BattleAchievementIndexes);
		return oldRegionHighestInfo;
	}

	public static OperationalActivityEmbedMission _0024JCB(ProOperationalActivityEmbedMission p1)
	{
		return new OperationalActivityEmbedMission
		{
			Progress = p1.Progress,
			Status = (OperationalActivityMissionStatus)p1.Status
		};
	}

	public static ProOperationalActivityEmbedMission _0024kCB(OperationalActivityEmbedMission p1)
	{
		return new ProOperationalActivityEmbedMission
		{
			Progress = p1.Progress,
			Status = (int)p1.Status
		};
	}

	private static ProPrayerInfo _0024KCB(PrayerInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProPrayerInfo proPrayerInfo = new ProPrayerInfo
		{
			IsPrayerBoxRewarded = p1.IsPrayerBoxRewarded
		};
		foreach (KeyValuePair<int, List<int>> acceptedMission in p1.AcceptedMissions)
		{
			foreach (int item in acceptedMission.Value)
			{
				proPrayerInfo.AllAcceptPrayerMissionIds.Add(new ProAcceptPrayerMapField
				{
					Days = acceptedMission.Key,
					MissionId = item
				});
			}
		}
		return proPrayerInfo;
	}

	private static ProDecorateHouseInfo _0024lCB(DecorateHouseInfo p1)
	{
		return new ProDecorateHouseInfo
		{
			FestiveValue = p1.FestiveValue,
			FestiveLevel = p1.FestiveLevel
		};
	}

	private static DecorateHouseInfo _0024LCB(ProDecorateHouseInfo p1)
	{
		return new DecorateHouseInfo
		{
			FestiveValue = p1.FestiveValue,
			FestiveLevel = p1.FestiveLevel
		};
	}

	private static ProLionDanceInfo _0024mCB(LionDanceInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProLionDanceInfo proLionDanceInfo = new ProLionDanceInfo
		{
			TodayPlayTimes = p1.TodayLionDanceTimes,
			AccumulateCompletedCount = p1.AccumulateCompletedCount
		};
		foreach (LionDanceSongInfo lionDanceSongInfo in p1.LionDanceSongInfos)
		{
			proLionDanceInfo.LionDanceSongs.Add(new ProLionDanceSongInfo
			{
				SongConfId = lionDanceSongInfo.SongConfId,
				HighestScore = lionDanceSongInfo.HighestScore
			});
		}
		return proLionDanceInfo;
	}

	private static LionDanceInfo _0024MCB(ProLionDanceInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		LionDanceInfo lionDanceInfo = new LionDanceInfo
		{
			AccumulateCompletedCount = p1.AccumulateCompletedCount,
			TodayLionDanceTimes = p1.TodayPlayTimes
		};
		foreach (ProLionDanceSongInfo lionDanceSong in p1.LionDanceSongs)
		{
			lionDanceInfo.LionDanceSongInfos.Add(new LionDanceSongInfo
			{
				HighestScore = lionDanceSong.HighestScore,
				SongConfId = lionDanceSong.SongConfId
			});
		}
		return lionDanceInfo;
	}

	private static ProMakeMoneyInfo _0024nCB(MakeMoneyInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProMakeMoneyInfo proMakeMoneyInfo = new ProMakeMoneyInfo
		{
			Exp = p1.Exp,
			Level = p1.Level,
			HighScore = p1.HighestScore,
			TodayPlayTimes = p1.TodayMakeMoneyTimes,
			AccumulateCompletedCount = p1.AccumulateCompletedCount
		};
		foreach (KeyValuePair<int, int> item in p1.AccumulateKillMonsterCount)
		{
			if (!proMakeMoneyInfo.AccumulateKillMonsterCount.ContainsKey(item.Key))
			{
				proMakeMoneyInfo.AccumulateKillMonsterCount.Add(item.Key, item.Value);
			}
		}
		return proMakeMoneyInfo;
	}

	private static PrayerInfo _0024NCB(ProPrayerInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		PrayerInfo prayerInfo = new PrayerInfo
		{
			IsPrayerBoxRewarded = p1.IsPrayerBoxRewarded
		};
		foreach (ProAcceptPrayerMapField allAcceptPrayerMissionId in p1.AllAcceptPrayerMissionIds)
		{
			if (!prayerInfo.AcceptedMissions.ContainsKey(allAcceptPrayerMissionId.Days))
			{
				prayerInfo.AcceptedMissions.Add(allAcceptPrayerMissionId.Days, new List<int> { allAcceptPrayerMissionId.MissionId });
			}
			else
			{
				prayerInfo.AcceptedMissions.get_Item(allAcceptPrayerMissionId.Days).Add(allAcceptPrayerMissionId.MissionId);
			}
		}
		return prayerInfo;
	}

	private static MakeMoneyInfo _0024oCB(ProMakeMoneyInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		MakeMoneyInfo makeMoneyInfo = new MakeMoneyInfo
		{
			Exp = p1.Exp,
			Level = p1.Level,
			HighestScore = p1.HighScore,
			TodayMakeMoneyTimes = p1.TodayPlayTimes,
			AccumulateCompletedCount = p1.AccumulateCompletedCount
		};
		foreach (KeyValuePair<int, int> item in p1.AccumulateKillMonsterCount)
		{
			if (!makeMoneyInfo.AccumulateKillMonsterCount.ContainsKey(item.Key))
			{
				makeMoneyInfo.AccumulateKillMonsterCount.Add(item.Key, item.Value);
			}
		}
		return makeMoneyInfo;
	}

	public static OperationalActivityInfoBase _0024OCB(ProOperationalActivityInfo p1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = null;
		if (p1.MissionInfo != null)
		{
			MissionOperationalActivityInfo missionOperationalActivityInfo = new MissionOperationalActivityInfo();
			foreach (ProOperationalActivityEmbedMission mission in p1.MissionInfo.Missions)
			{
				missionOperationalActivityInfo.Missions.Add(_0024JCB(mission));
			}
			operationalActivityInfoBase = missionOperationalActivityInfo;
		}
		else if (p1.ExchangeInfo != null)
		{
			operationalActivityInfoBase = new ExchangeOperationalActivityInfo
			{
				Test1 = p1.ExchangeInfo.Test1
			};
		}
		else if (p1.TurntableInfo != null)
		{
			TurntableOperationalActivityInfo turntableOperationalActivityInfo = new TurntableOperationalActivityInfo();
			turntableOperationalActivityInfo.AccLotteryTimes = p1.TurntableInfo.AccLotteryTimes;
			turntableOperationalActivityInfo.RewardIds.AddRange(p1.TurntableInfo.RewardIds);
			operationalActivityInfoBase = turntableOperationalActivityInfo;
		}
		else if (p1.ShowInfo != null)
		{
			operationalActivityInfoBase = new ShowOperationalActivityInfo();
		}
		else if (p1.RechargeBenefitInfo != null)
		{
			operationalActivityInfoBase = new RechargeBenefitOperationActivityInfo
			{
				LinkInfo = 
				{
					IsCanGet = p1.RechargeBenefitInfo.IsCanGet,
					RechargeMoneyCount = p1.RechargeBenefitInfo.RechargeMoneyCount,
					Rewards = _0024cWb(p1.RechargeBenefitInfo.Rewards)
				}
			};
		}
		else if (p1.ShareInfo != null)
		{
			operationalActivityInfoBase = new ShareOperationalActivityInfo
			{
				IsAlreadyShared = p1.ShareInfo.IsAlreadyShared
			};
		}
		else if (p1.BackFlowInfo != null)
		{
			BackFlowOperationalActivityInfo backFlowOperationalActivityInfo = new BackFlowOperationalActivityInfo();
			backFlowOperationalActivityInfo.BackFlowInfo.LastLoginDate = new DateTime(p1.BackFlowInfo.LastLoginTime);
			backFlowOperationalActivityInfo.BackFlowInfo.RewardClaim.AddRange(p1.BackFlowInfo.RewardClaims);
			backFlowOperationalActivityInfo.BackFlowInfo.ExtRewardClaim.AddRange(p1.BackFlowInfo.ExtRewardClaims);
			backFlowOperationalActivityInfo.BackFlowInfo.LoginDays = p1.BackFlowInfo.LoginDays;
			backFlowOperationalActivityInfo.BackFlowInfo.MissionScore = p1.BackFlowInfo.MissionScore;
			backFlowOperationalActivityInfo.BackFlowInfo.MissionRewardClaim.AddRange(p1.BackFlowInfo.MissionRewardClaims);
			backFlowOperationalActivityInfo.BackFlowInfo.OfflineDays = p1.BackFlowInfo.OfflineDays;
			operationalActivityInfoBase = backFlowOperationalActivityInfo;
		}
		else if (p1.SpringFestivalInfo != null)
		{
			ProSpringFestivalOperationalActivityInfo springFestivalInfo = p1.SpringFestivalInfo;
			operationalActivityInfoBase = new SpringFestivalActivityInfo
			{
				DecorateHouseInfo = _0024LCB(springFestivalInfo.DecorateHouse),
				PrayerInfo = _0024NCB(springFestivalInfo.PrayerInfo)
			};
		}
		else if (p1.MakeMoneyInfo != null)
		{
			operationalActivityInfoBase = _0024oCB(p1.MakeMoneyInfo);
		}
		else if (p1.LionDanceInfo != null)
		{
			operationalActivityInfoBase = _0024MCB(p1.LionDanceInfo);
		}
		else if (p1.EnchantmentScrollSelectInfo != null)
		{
			EnchantmentScrollSelectActivityInfo enchantmentScrollSelectActivityInfo = new EnchantmentScrollSelectActivityInfo();
			enchantmentScrollSelectActivityInfo.FreeTimes = p1.EnchantmentScrollSelectInfo.FreeTimes;
			enchantmentScrollSelectActivityInfo.SelectTimes = p1.EnchantmentScrollSelectInfo.SelectTimes;
			enchantmentScrollSelectActivityInfo.SelectTimesRewardIndexes.AddRange(p1.EnchantmentScrollSelectInfo.SelectTimesRewardIndexes);
			operationalActivityInfoBase = enchantmentScrollSelectActivityInfo;
		}
		else if (p1.ConveneInfo != null)
		{
			operationalActivityInfoBase = new ConveneOperationalActivityInfo
			{
				ReceiveRewardIndexes = p1.ConveneInfo.ReceiveRewardIndexes,
				PlayerContribution = p1.ConveneInfo.PlayerContribution
			};
		}
		else if (p1.FreeTenSelectInfo != null)
		{
			operationalActivityInfoBase = new FreeTenSelectOperationalActivityInfo
			{
				LastSelectDateTime = new DateTime(p1.FreeTenSelectInfo.LastSelectDateTime),
				SelectedTimes = p1.FreeTenSelectInfo.SelectedTimes
			};
		}
		else if (p1.RechargeSignInfo != null)
		{
			RechargeSignOperationalActivityInfo rechargeSignOperationalActivityInfo = new RechargeSignOperationalActivityInfo();
			foreach (ProRechargeSignActivityInfo signInfo in p1.RechargeSignInfo.SignInfos)
			{
				rechargeSignOperationalActivityInfo.SignInfos.Add(_0024SCB(signInfo));
			}
			operationalActivityInfoBase = rechargeSignOperationalActivityInfo;
		}
		else if (p1.LinearGiftInfo != null)
		{
			LinearGiftOperationalActivityInfo linearGiftOperationalActivityInfo = new LinearGiftOperationalActivityInfo();
			if (p1.LinearGiftInfo.BoughtItems != null)
			{
				linearGiftOperationalActivityInfo.BoughtItems.AddRange(p1.LinearGiftInfo.BoughtItems);
			}
			operationalActivityInfoBase = linearGiftOperationalActivityInfo;
		}
		else if (p1.AccumulateSelectCard != null)
		{
			AccumulateSelectCardActivityInfo accumulateSelectCardActivityInfo = new AccumulateSelectCardActivityInfo();
			foreach (ProAccumulateSelectCardPhaseInfo phaseInfo in p1.AccumulateSelectCard.PhaseInfos)
			{
				accumulateSelectCardActivityInfo.PhaseInfos.Add(_0024TCB(phaseInfo));
			}
			operationalActivityInfoBase = accumulateSelectCardActivityInfo;
		}
		else if (p1.SelectWishJewelryInfo != null)
		{
			operationalActivityInfoBase = new SelectWishJewelryActivityInfo
			{
				UsedExtSelectTime = p1.SelectWishJewelryInfo.UsedExtSelectTime,
				GiftItemsClaimed = p1.SelectWishJewelryInfo.GiftItemsClaimed
			};
		}
		else if (p1.CharacterSkinReClaimInfo != null)
		{
			operationalActivityInfoBase = new CharacterSkinReClaimActivityInfo
			{
				Claimed = p1.CharacterSkinReClaimInfo.Claimed
			};
		}
		operationalActivityInfoBase.ActivityId = p1.OperationalActivityBasInfo.ActivityId;
		operationalActivityInfoBase.InstanceId = p1.OperationalActivityBasInfo.InstanceId;
		operationalActivityInfoBase.OperationShowTime = new DateTime(p1.OperationalActivityBasInfo.OperationShowTime);
		operationalActivityInfoBase.OperationStartTime = new DateTime(p1.OperationalActivityBasInfo.OperationStartTime);
		operationalActivityInfoBase.OperationEndTime = new DateTime(p1.OperationalActivityBasInfo.OperationEndTime);
		operationalActivityInfoBase.GainRewardEndTime = new DateTime(p1.OperationalActivityBasInfo.GainRewardEndTime);
		operationalActivityInfoBase.IsGMTLock = p1.OperationalActivityBasInfo.IsGMTLock;
		operationalActivityInfoBase.IsOpen = p1.OperationalActivityBasInfo.IsOpen;
		operationalActivityInfoBase.TriggerStatus = (OperationalActivityEventTriggerStatus)p1.OperationalActivityBasInfo.TriggerStatus;
		return operationalActivityInfoBase;
	}

	public static RechargeBenefitLinkInfo _0024pCB(ProRechargeBenefitOperationalActivityInfo p1)
	{
		return new RechargeBenefitLinkInfo
		{
			IsCanGet = p1.IsCanGet,
			RechargeMoneyCount = p1.RechargeMoneyCount,
			Rewards = _0024cWb(p1.Rewards)
		};
	}

	public static ProOperationalActivityBasInfo _0024PCB(OperationalActivityInfoBase p1)
	{
		return new ProOperationalActivityBasInfo
		{
			ActivityId = p1.ActivityId,
			InstanceId = p1.InstanceId,
			OperationShowTime = p1.OperationShowTime.Ticks,
			OperationStartTime = p1.OperationStartTime.Ticks,
			OperationEndTime = p1.OperationEndTime.Ticks,
			GainRewardEndTime = p1.GainRewardEndTime.Ticks,
			IsGMTLock = p1.IsGMTLock,
			IsOpen = p1.IsOpen,
			TriggerStatus = (int)p1.TriggerStatus
		};
	}

	public static ProOperationalActivityInfo _0024qCB(OperationalActivityInfoBase p1)
	{
		ProOperationalActivityInfo proOperationalActivityInfo = new ProOperationalActivityInfo();
		proOperationalActivityInfo.OperationalActivityBasInfo = _0024PCB(p1);
		MissionOperationalActivityInfo missionOperationalActivityInfo = p1 as MissionOperationalActivityInfo;
		ExchangeOperationalActivityInfo exchangeOperationalActivityInfo = p1 as ExchangeOperationalActivityInfo;
		TurntableOperationalActivityInfo turntableOperationalActivityInfo = p1 as TurntableOperationalActivityInfo;
		ShowOperationalActivityInfo showOperationalActivityInfo = p1 as ShowOperationalActivityInfo;
		RechargeBenefitOperationActivityInfo rechargeBenefitOperationActivityInfo = p1 as RechargeBenefitOperationActivityInfo;
		ShareOperationalActivityInfo shareOperationalActivityInfo = p1 as ShareOperationalActivityInfo;
		BackFlowOperationalActivityInfo backFlowOperationalActivityInfo = p1 as BackFlowOperationalActivityInfo;
		SpringFestivalActivityInfo springFestivalActivityInfo = p1 as SpringFestivalActivityInfo;
		LionDanceInfo lionDanceInfo = p1 as LionDanceInfo;
		MakeMoneyInfo makeMoneyInfo = p1 as MakeMoneyInfo;
		EnchantmentScrollSelectActivityInfo enchantmentScrollSelectActivityInfo = p1 as EnchantmentScrollSelectActivityInfo;
		ConveneOperationalActivityInfo conveneOperationalActivityInfo = p1 as ConveneOperationalActivityInfo;
		FreeTenSelectOperationalActivityInfo freeTenSelectOperationalActivityInfo = p1 as FreeTenSelectOperationalActivityInfo;
		RechargeSignOperationalActivityInfo rechargeSignOperationalActivityInfo = p1 as RechargeSignOperationalActivityInfo;
		LinearGiftOperationalActivityInfo linearGiftOperationalActivityInfo = p1 as LinearGiftOperationalActivityInfo;
		AccumulateSelectCardActivityInfo accumulateSelectCardActivityInfo = p1 as AccumulateSelectCardActivityInfo;
		SelectWishJewelryActivityInfo selectWishJewelryActivityInfo = p1 as SelectWishJewelryActivityInfo;
		CharacterSkinReClaimActivityInfo characterSkinReClaimActivityInfo = p1 as CharacterSkinReClaimActivityInfo;
		if (missionOperationalActivityInfo != null)
		{
			proOperationalActivityInfo.MissionInfo = new ProMissionOperationalActivityInfo();
			foreach (OperationalActivityEmbedMission mission in missionOperationalActivityInfo.Missions)
			{
				proOperationalActivityInfo.MissionInfo.Missions.Add(_0024kCB(mission));
			}
		}
		else if (exchangeOperationalActivityInfo != null)
		{
			proOperationalActivityInfo.ExchangeInfo = new ProExchangeOperationalActivityInfo
			{
				Test1 = exchangeOperationalActivityInfo.Test1
			};
		}
		else if (turntableOperationalActivityInfo != null)
		{
			proOperationalActivityInfo.TurntableInfo = new ProTurntableOperationalActivityInfo
			{
				AccLotteryTimes = turntableOperationalActivityInfo.AccLotteryTimes
			};
			proOperationalActivityInfo.TurntableInfo.RewardIds.AddRange(turntableOperationalActivityInfo.RewardIds);
		}
		else if (showOperationalActivityInfo != null)
		{
			proOperationalActivityInfo.ShowInfo = new ProShowOperationalActivityInfo();
		}
		else if (rechargeBenefitOperationActivityInfo != null)
		{
			proOperationalActivityInfo.RechargeBenefitInfo = _0024QCB(rechargeBenefitOperationActivityInfo.LinkInfo);
		}
		else if (shareOperationalActivityInfo != null)
		{
			proOperationalActivityInfo.ShareInfo = new ProShareOperationalActivity();
			proOperationalActivityInfo.ShareInfo.IsAlreadyShared = shareOperationalActivityInfo.IsAlreadyShared;
		}
		else if (backFlowOperationalActivityInfo != null)
		{
			proOperationalActivityInfo.BackFlowInfo = new ProBackFlowOperationalActivity();
			proOperationalActivityInfo.BackFlowInfo.LoginDays = backFlowOperationalActivityInfo.BackFlowInfo.LoginDays;
			proOperationalActivityInfo.BackFlowInfo.LastLoginTime = backFlowOperationalActivityInfo.BackFlowInfo.LastLoginDate.Ticks;
			proOperationalActivityInfo.BackFlowInfo.RewardClaims.AddRange(backFlowOperationalActivityInfo.BackFlowInfo.RewardClaim);
			proOperationalActivityInfo.BackFlowInfo.ExtRewardClaims.AddRange(backFlowOperationalActivityInfo.BackFlowInfo.ExtRewardClaim);
			proOperationalActivityInfo.BackFlowInfo.MissionScore = backFlowOperationalActivityInfo.BackFlowInfo.MissionScore;
			proOperationalActivityInfo.BackFlowInfo.MissionRewardClaims.AddRange(backFlowOperationalActivityInfo.BackFlowInfo.MissionRewardClaim);
			proOperationalActivityInfo.BackFlowInfo.OfflineDays = backFlowOperationalActivityInfo.BackFlowInfo.OfflineDays;
		}
		else if (springFestivalActivityInfo != null)
		{
			proOperationalActivityInfo.SpringFestivalInfo = new ProSpringFestivalOperationalActivityInfo
			{
				DecorateHouse = _0024lCB(springFestivalActivityInfo.DecorateHouseInfo),
				PrayerInfo = _0024KCB(springFestivalActivityInfo.PrayerInfo)
			};
		}
		else if (lionDanceInfo != null)
		{
			proOperationalActivityInfo.LionDanceInfo = _0024mCB(lionDanceInfo);
		}
		else if (makeMoneyInfo != null)
		{
			proOperationalActivityInfo.MakeMoneyInfo = _0024nCB(makeMoneyInfo);
		}
		else if (enchantmentScrollSelectActivityInfo != null)
		{
			proOperationalActivityInfo.EnchantmentScrollSelectInfo = new ProEnchantmentScrollSelectActivityInfo();
			proOperationalActivityInfo.EnchantmentScrollSelectInfo.FreeTimes = enchantmentScrollSelectActivityInfo.FreeTimes;
			proOperationalActivityInfo.EnchantmentScrollSelectInfo.SelectTimes = enchantmentScrollSelectActivityInfo.SelectTimes;
			proOperationalActivityInfo.EnchantmentScrollSelectInfo.SelectTimesRewardIndexes.AddRange(enchantmentScrollSelectActivityInfo.SelectTimesRewardIndexes);
		}
		else if (conveneOperationalActivityInfo != null)
		{
			proOperationalActivityInfo.ConveneInfo = new ProConveneOperationalActivityInfo();
			proOperationalActivityInfo.ConveneInfo.ReceiveRewardIndexes = conveneOperationalActivityInfo.ReceiveRewardIndexes;
			proOperationalActivityInfo.ConveneInfo.PlayerContribution = conveneOperationalActivityInfo.PlayerContribution;
		}
		else if (freeTenSelectOperationalActivityInfo != null)
		{
			proOperationalActivityInfo.FreeTenSelectInfo = new ProFreeTenSelectOperationalActivityInfo();
			proOperationalActivityInfo.FreeTenSelectInfo.LastSelectDateTime = freeTenSelectOperationalActivityInfo.LastSelectDateTime.Ticks;
			proOperationalActivityInfo.FreeTenSelectInfo.SelectedTimes = freeTenSelectOperationalActivityInfo.SelectedTimes;
		}
		else if (rechargeSignOperationalActivityInfo != null)
		{
			proOperationalActivityInfo.RechargeSignInfo = new ProRechargeSignOperationalActivityInfo();
			foreach (RechargeSignActivityInfo signInfo in rechargeSignOperationalActivityInfo.SignInfos)
			{
				ProRechargeSignActivityInfo proRechargeSignActivityInfo = _0024sCB(signInfo);
				if (proRechargeSignActivityInfo != null)
				{
					proOperationalActivityInfo.RechargeSignInfo.SignInfos.Add(proRechargeSignActivityInfo);
				}
			}
		}
		else if (linearGiftOperationalActivityInfo != null)
		{
			proOperationalActivityInfo.LinearGiftInfo = new ProLinearGiftOperationalActivityInfo();
			proOperationalActivityInfo.LinearGiftInfo.BoughtItems.AddRange(linearGiftOperationalActivityInfo.BoughtItems);
		}
		else if (accumulateSelectCardActivityInfo != null)
		{
			proOperationalActivityInfo.AccumulateSelectCard = new ProAccumulateSelectCardOperationalActivityInfo();
			foreach (AccumulateSelectCardPhaseInfo phaseInfo in accumulateSelectCardActivityInfo.PhaseInfos)
			{
				proOperationalActivityInfo.AccumulateSelectCard.PhaseInfos.Add(_0024tCB(phaseInfo));
			}
		}
		else if (selectWishJewelryActivityInfo != null)
		{
			proOperationalActivityInfo.SelectWishJewelryInfo = new ProSelectWishJewelryActivityInfo();
			proOperationalActivityInfo.SelectWishJewelryInfo.UsedExtSelectTime = selectWishJewelryActivityInfo.UsedExtSelectTime;
			proOperationalActivityInfo.SelectWishJewelryInfo.GiftItemsClaimed = selectWishJewelryActivityInfo.GiftItemsClaimed;
		}
		else if (characterSkinReClaimActivityInfo != null)
		{
			proOperationalActivityInfo.CharacterSkinReClaimInfo = new ProCharacterSkinReClaimActivityInfo();
			proOperationalActivityInfo.CharacterSkinReClaimInfo.Claimed = characterSkinReClaimActivityInfo.Claimed;
		}
		return proOperationalActivityInfo;
	}

	public static ProRechargeBenefitOperationalActivityInfo _0024QCB(RechargeBenefitLinkInfo p1)
	{
		ProRechargeBenefitOperationalActivityInfo proRechargeBenefitOperationalActivityInfo = new ProRechargeBenefitOperationalActivityInfo();
		proRechargeBenefitOperationalActivityInfo.IsCanGet = p1.IsCanGet;
		proRechargeBenefitOperationalActivityInfo.RechargeMoneyCount = p1.RechargeMoneyCount;
		proRechargeBenefitOperationalActivityInfo.Rewards.AddRange(_0024bWb(p1.Rewards));
		return proRechargeBenefitOperationalActivityInfo;
	}

	public static ProWebInfoShowControl _0024rCB(WebInfoShowControl p1)
	{
		return new ProWebInfoShowControl
		{
			BeginTime = p1.BeginTime.Ticks,
			EndTime = p1.EndTime.Ticks
		};
	}

	public static WebInfoShowControl _0024RCB(ProWebInfoShowControl p1)
	{
		WebInfoShowControl webInfoShowControl = new WebInfoShowControl();
		DateTime beginTime = new DateTime(p1.BeginTime);
		DateTime endTime = new DateTime(p1.EndTime);
		webInfoShowControl.BeginTime = beginTime;
		webInfoShowControl.EndTime = endTime;
		return webInfoShowControl;
	}

	public static ProRechargeSignActivityInfo _0024sCB(RechargeSignActivityInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProRechargeSignActivityInfo proRechargeSignActivityInfo = new ProRechargeSignActivityInfo();
		proRechargeSignActivityInfo.Id = p1.Id;
		proRechargeSignActivityInfo.IsActive = p1.IsActive;
		proRechargeSignActivityInfo.ActiveTime = p1.ActiveTime.Ticks;
		proRechargeSignActivityInfo.SignedDays = p1.SignedDays;
		proRechargeSignActivityInfo.LastSignTime = p1.LastSignTime.Ticks;
		proRechargeSignActivityInfo.GetRewardsDays.AddRange(p1.GetRewardsDays);
		return proRechargeSignActivityInfo;
	}

	public static RechargeSignActivityInfo _0024SCB(ProRechargeSignActivityInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		RechargeSignActivityInfo rechargeSignActivityInfo = new RechargeSignActivityInfo();
		rechargeSignActivityInfo.Id = p1.Id;
		rechargeSignActivityInfo.IsActive = p1.IsActive;
		rechargeSignActivityInfo.ActiveTime = new DateTime(p1.ActiveTime);
		rechargeSignActivityInfo.SignedDays = p1.SignedDays;
		rechargeSignActivityInfo.LastSignTime = new DateTime(p1.LastSignTime);
		rechargeSignActivityInfo.GetRewardsDays.AddRange(p1.GetRewardsDays);
		return rechargeSignActivityInfo;
	}

	private static ProAccumulateSelectCardPhaseInfo _0024tCB(AccumulateSelectCardPhaseInfo p1)
	{
		ProAccumulateSelectCardPhaseInfo proAccumulateSelectCardPhaseInfo = new ProAccumulateSelectCardPhaseInfo();
		proAccumulateSelectCardPhaseInfo.PhaseId = p1.PhaseId;
		proAccumulateSelectCardPhaseInfo.PhaseCompleteTime = p1.PhaseLastSelectCardTime.Ticks;
		foreach (AccumulateSelectCardMilestoneInfo milestoneInfo in p1.MilestoneInfos)
		{
			proAccumulateSelectCardPhaseInfo.MilestoneInfos.Add(_0024uCB(milestoneInfo));
		}
		proAccumulateSelectCardPhaseInfo.PhaseSelectCardCount = p1.PhaseSelectCardCount;
		proAccumulateSelectCardPhaseInfo.HasClaimedPhaseReward = p1.HasClaimedPhaseReward;
		return proAccumulateSelectCardPhaseInfo;
	}

	public static AccumulateSelectCardPhaseInfo _0024TCB(ProAccumulateSelectCardPhaseInfo p1)
	{
		AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = new AccumulateSelectCardPhaseInfo(p1.PhaseId);
		accumulateSelectCardPhaseInfo.PhaseLastSelectCardTime = new DateTime(p1.PhaseCompleteTime);
		foreach (ProAccumulateSelectCardMilestoneInfo milestoneInfo in p1.MilestoneInfos)
		{
			accumulateSelectCardPhaseInfo.MilestoneInfos.Add(_0024UCB(milestoneInfo));
		}
		accumulateSelectCardPhaseInfo.PhaseSelectCardCount = p1.PhaseSelectCardCount;
		accumulateSelectCardPhaseInfo.HasClaimedPhaseReward = p1.HasClaimedPhaseReward;
		return accumulateSelectCardPhaseInfo;
	}

	public static ProAccumulateSelectCardMilestoneInfo _0024uCB(AccumulateSelectCardMilestoneInfo p1)
	{
		return new ProAccumulateSelectCardMilestoneInfo
		{
			MilestoneId = p1.MilestoneId,
			ClaimedTopRewardIndex = p1.ClaimedTopRewardIndex,
			HasClaimedMilestoneReward = p1.HasClaimedMilestoneReward
		};
	}

	public static AccumulateSelectCardMilestoneInfo _0024UCB(ProAccumulateSelectCardMilestoneInfo p1)
	{
		return new AccumulateSelectCardMilestoneInfo(p1.MilestoneId)
		{
			ClaimedTopRewardIndex = p1.ClaimedTopRewardIndex,
			HasClaimedMilestoneReward = p1.HasClaimedMilestoneReward
		};
	}

	public static RiftChapterInfo _0024vCB(ProRiftChapterInfo p1)
	{
		RiftChapterInfo riftChapterInfo = new RiftChapterInfo();
		riftChapterInfo.m_id = p1.ChapterId;
		riftChapterInfo.m_gainedRewardIndexes.AddRange(p1.GainedRewardIndexes);
		return riftChapterInfo;
	}

	public static ProRiftChapterInfo _0024VCB(RiftChapterInfo p1)
	{
		ProRiftChapterInfo proRiftChapterInfo = new ProRiftChapterInfo();
		proRiftChapterInfo.ChapterId = p1.m_id;
		proRiftChapterInfo.GainedRewardIndexes.AddRange(p1.m_gainedRewardIndexes);
		return proRiftChapterInfo;
	}

	public static RiftBattleLevelInfo _0024wCB(ProRiftSectionLevelInfo p1)
	{
		return new RiftBattleLevelInfo(p1.SeciontId)
		{
			m_grade = (RiftSectionGradeType)p1.Grade,
			m_challengeNums = p1.ChallengeNums
		};
	}

	public static ProRiftSectionLevelInfo _0024WCB(RiftBattleLevelInfo p1)
	{
		return new ProRiftSectionLevelInfo
		{
			SeciontId = p1.m_sectionId,
			Grade = (int)p1.m_grade,
			ChallengeNums = p1.m_challengeNums
		};
	}

	public static ProMarquee _0024xCB(Marquee p1)
	{
		return new ProMarquee
		{
			SendTime = p1.SendTime.Ticks,
			Title = p1.Title,
			Content = p1.Content
		};
	}

	public static Marquee _0024XCB(ProMarquee p1)
	{
		return new Marquee
		{
			SendTime = new DateTime(p1.SendTime),
			Title = p1.Title,
			Content = p1.Content
		};
	}

	public static FormatStringParamInfo _0024yCB(ProFormatStringParamInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new FormatStringParamInfo
		{
			Index = p1.Index,
			P1 = p1.P1,
			P2 = p1.P2,
			P3 = p1.P3
		};
	}

	public static ProFormatStringParamInfo _0024YCB(FormatStringParamInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProFormatStringParamInfo
		{
			Index = p1.Index,
			P1 = p1.P1,
			P2 = p1.P2,
			P3 = p1.P3
		};
	}

	public static PVPLobbyBattleReportInfo _0024zCB(ProPVPLobbyBattleReportInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		PVPLobbyBattleReportInfo pVPLobbyBattleReportInfo = new PVPLobbyBattleReportInfo();
		pVPLobbyBattleReportInfo.InstanceId = p1.InstanceId;
		pVPLobbyBattleReportInfo.BattleMode = (PVPLobbyBattleModeType)p1.BattleMode;
		pVPLobbyBattleReportInfo.ReportName = p1.ReportName;
		pVPLobbyBattleReportInfo.CreateTime = p1.CreateTime;
		pVPLobbyBattleReportInfo.AttackerInfo = _0024AdB(p1.AttackerInfo);
		pVPLobbyBattleReportInfo.DefenderInfo = _0024AdB(p1.DefenderInfo);
		pVPLobbyBattleReportInfo.BattleReportVersion = p1.BattleReportVersion;
		pVPLobbyBattleReportInfo.BattleLastMillisecond = p1.BattleLastMillisecond;
		pVPLobbyBattleReportInfo.WinUserId = p1.WinUserId;
		foreach (KeyValuePair<int, int> battleParamExt in p1.BattleParamExts)
		{
			pVPLobbyBattleReportInfo.BattleParamExt.set_Item((GameInitParamType)battleParamExt.Key, battleParamExt.Value);
		}
		return pVPLobbyBattleReportInfo;
	}

	public static ProPVPLobbyBattleReportInfo _0024ZCB(PVPLobbyBattleReportInfo p1)
	{
		ProPVPLobbyBattleReportInfo proPVPLobbyBattleReportInfo = new ProPVPLobbyBattleReportInfo();
		proPVPLobbyBattleReportInfo.InstanceId = p1.InstanceId;
		proPVPLobbyBattleReportInfo.BattleMode = (int)p1.BattleMode;
		proPVPLobbyBattleReportInfo.ReportName = p1.ReportName;
		proPVPLobbyBattleReportInfo.CreateTime = p1.CreateTime;
		proPVPLobbyBattleReportInfo.AttackerInfo = _0024adB(p1.AttackerInfo);
		proPVPLobbyBattleReportInfo.DefenderInfo = _0024adB(p1.DefenderInfo);
		proPVPLobbyBattleReportInfo.BattleReportVersion = p1.BattleReportVersion;
		proPVPLobbyBattleReportInfo.BattleLastMillisecond = p1.BattleLastMillisecond;
		proPVPLobbyBattleReportInfo.WinUserId = p1.WinUserId;
		foreach (KeyValuePair<GameInitParamType, int> item in p1.BattleParamExt)
		{
			proPVPLobbyBattleReportInfo.BattleParamExts.set_Item((int)item.Key, item.Value);
		}
		return proPVPLobbyBattleReportInfo;
	}

	public static ProPVPLobbyPlayerSimpleInfo _0024adB(PVPLobbyPlayerSimpleInfo p1)
	{
		ProPVPLobbyPlayerSimpleInfo proPVPLobbyPlayerSimpleInfo = new ProPVPLobbyPlayerSimpleInfo();
		proPVPLobbyPlayerSimpleInfo.SimpleInfo = new ProPlayerSimplestInfo();
		proPVPLobbyPlayerSimpleInfo.SimpleInfo.UserId = p1.UserId;
		proPVPLobbyPlayerSimpleInfo.SimpleInfo.PlayerName = p1.Name;
		proPVPLobbyPlayerSimpleInfo.SimpleInfo.HeadIcon = p1.HeadIcon;
		proPVPLobbyPlayerSimpleInfo.SimpleInfo.PlayerLevel = p1.Level;
		proPVPLobbyPlayerSimpleInfo.SimpleInfo.EquipTitleId = p1.EquipTitle;
		proPVPLobbyPlayerSimpleInfo.SimpleInfo.BattleShowIcon = p1.BattleShowIcon;
		proPVPLobbyPlayerSimpleInfo.Grade = p1.Grade;
		proPVPLobbyPlayerSimpleInfo.Score = p1.Score;
		proPVPLobbyPlayerSimpleInfo.Star = p1.Star;
		if (p1.AchieveTagIds != null)
		{
			proPVPLobbyPlayerSimpleInfo.AchieveTagIds.AddRange(p1.AchieveTagIds);
		}
		return proPVPLobbyPlayerSimpleInfo;
	}

	public static PVPLobbyPlayerSimpleInfo _0024AdB(ProPVPLobbyPlayerSimpleInfo p1)
	{
		PVPLobbyPlayerSimpleInfo pVPLobbyPlayerSimpleInfo = new PVPLobbyPlayerSimpleInfo();
		pVPLobbyPlayerSimpleInfo.UserId = p1.SimpleInfo.UserId;
		pVPLobbyPlayerSimpleInfo.Name = p1.SimpleInfo.PlayerName;
		pVPLobbyPlayerSimpleInfo.HeadIcon = p1.SimpleInfo.HeadIcon;
		pVPLobbyPlayerSimpleInfo.BattleShowIcon = p1.SimpleInfo.BattleShowIcon;
		pVPLobbyPlayerSimpleInfo.Level = p1.SimpleInfo.PlayerLevel;
		pVPLobbyPlayerSimpleInfo.EquipTitle = p1.SimpleInfo.EquipTitleId;
		pVPLobbyPlayerSimpleInfo.Grade = p1.Grade;
		pVPLobbyPlayerSimpleInfo.Score = p1.Score;
		pVPLobbyPlayerSimpleInfo.Star = p1.Star;
		pVPLobbyPlayerSimpleInfo.AchieveTagIds.AddRange(p1.AchieveTagIds);
		return pVPLobbyPlayerSimpleInfo;
	}

	public static ProPVPLobbyRoomInitInfo _0024bdB(PVPLobbyRoomInitInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProPVPLobbyRoomInitInfo proPVPLobbyRoomInitInfo = new ProPVPLobbyRoomInitInfo();
		if (p1.GameInitParams != null)
		{
			foreach (KeyValuePair<GameInitParamType, int> gameInitParam in p1.GameInitParams)
			{
				proPVPLobbyRoomInitInfo.GameInitParams.Add((int)gameInitParam.Key, gameInitParam.Value);
			}
		}
		if (p1.IgnoreCharIds != null)
		{
			foreach (int ignoreCharId in p1.IgnoreCharIds)
			{
				proPVPLobbyRoomInitInfo.IgnoreCharIds.Add(ignoreCharId);
			}
		}
		proPVPLobbyRoomInitInfo.RoomName = p1.RoomName;
		proPVPLobbyRoomInitInfo.RoomType = (int)p1.RoomType;
		proPVPLobbyRoomInitInfo.RoomPwd = p1.RoomPwd;
		proPVPLobbyRoomInitInfo.DanAtLeast = p1.DanAtLeast;
		proPVPLobbyRoomInitInfo.BattleSceneId = p1.BattleSceneId;
		return proPVPLobbyRoomInitInfo;
	}

	public static PVPLobbyRoomInitInfo _0024BdB(ProPVPLobbyRoomInitInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		PVPLobbyRoomInitInfo pVPLobbyRoomInitInfo = new PVPLobbyRoomInitInfo();
		if (p1.GameInitParams != null)
		{
			pVPLobbyRoomInitInfo.GameInitParams = new Dictionary<GameInitParamType, int>();
			foreach (KeyValuePair<int, int> gameInitParam in p1.GameInitParams)
			{
				pVPLobbyRoomInitInfo.GameInitParams.Add((GameInitParamType)gameInitParam.Key, gameInitParam.Value);
			}
		}
		if (p1.IgnoreCharIds != null)
		{
			pVPLobbyRoomInitInfo.IgnoreCharIds = new List<int>();
			foreach (int ignoreCharId in p1.IgnoreCharIds)
			{
				pVPLobbyRoomInitInfo.IgnoreCharIds.Add(ignoreCharId);
			}
		}
		pVPLobbyRoomInitInfo.RoomName = p1.RoomName;
		pVPLobbyRoomInitInfo.RoomType = (PVPLobbyRoomType)p1.RoomType;
		pVPLobbyRoomInitInfo.RoomPwd = p1.RoomPwd;
		pVPLobbyRoomInitInfo.DanAtLeast = p1.DanAtLeast;
		pVPLobbyRoomInitInfo.BattleSceneId = p1.BattleSceneId;
		return pVPLobbyRoomInitInfo;
	}

	public static ProPVPLobbyRoomBaseInfo _0024cdB(PVPLobbyRoomBaseInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProPVPLobbyRoomBaseInfo proPVPLobbyRoomBaseInfo = new ProPVPLobbyRoomBaseInfo();
		proPVPLobbyRoomBaseInfo.InitInfo = _0024bdB(p1.InitInfo);
		if (p1.PlayerInfos != null)
		{
			foreach (KeyValuePair<string, PVPLobbyRoomPlayerBaseInfo> playerInfo in p1.PlayerInfos)
			{
				proPVPLobbyRoomBaseInfo.PlayerInfos.Add(playerInfo.Key, _0024ddB(playerInfo.Value));
			}
		}
		proPVPLobbyRoomBaseInfo.HostUserId = p1.HostUserId;
		foreach (KeyValuePair<string, bool> item in p1.PlayerState)
		{
			proPVPLobbyRoomBaseInfo.PlayerState.set_Item(item.Key, item.Value);
		}
		foreach (string disconnectUserId in p1.DisconnectUserIds)
		{
			proPVPLobbyRoomBaseInfo.DisconnectUserIds.Add(disconnectUserId);
		}
		proPVPLobbyRoomBaseInfo.RoomId = p1.RoomId;
		proPVPLobbyRoomBaseInfo.RoomSession = p1.RoomSession;
		proPVPLobbyRoomBaseInfo.GameSessionId = p1.GameSessionId;
		proPVPLobbyRoomBaseInfo.RoomState = (int)p1.RoomState;
		proPVPLobbyRoomBaseInfo.CreateTime = p1.CreateTime.Ticks;
		return proPVPLobbyRoomBaseInfo;
	}

	public static PVPLobbyRoomBaseInfo _0024CdB(ProPVPLobbyRoomBaseInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		PVPLobbyRoomBaseInfo pVPLobbyRoomBaseInfo = new PVPLobbyRoomBaseInfo();
		pVPLobbyRoomBaseInfo.InitInfo = _0024BdB(p1.InitInfo);
		if (p1.PlayerInfos != null)
		{
			pVPLobbyRoomBaseInfo.PlayerInfos = new Dictionary<string, PVPLobbyRoomPlayerBaseInfo>();
			foreach (KeyValuePair<string, ProPVPLobbyRoomPlayerBaseInfo> playerInfo in p1.PlayerInfos)
			{
				pVPLobbyRoomBaseInfo.PlayerInfos.Add(playerInfo.Key, _0024DdB(playerInfo.Value));
			}
		}
		pVPLobbyRoomBaseInfo.HostUserId = p1.HostUserId;
		foreach (KeyValuePair<string, bool> item in p1.PlayerState)
		{
			pVPLobbyRoomBaseInfo.PlayerState.set_Item(item.Key, item.Value);
		}
		foreach (string disconnectUserId in p1.DisconnectUserIds)
		{
			pVPLobbyRoomBaseInfo.DisconnectUserIds.Add(disconnectUserId);
		}
		pVPLobbyRoomBaseInfo.RoomId = p1.RoomId;
		pVPLobbyRoomBaseInfo.RoomSession = p1.RoomSession;
		pVPLobbyRoomBaseInfo.GameSessionId = p1.GameSessionId;
		pVPLobbyRoomBaseInfo.RoomState = (PVPLobbyRoomState)p1.RoomState;
		pVPLobbyRoomBaseInfo.CreateTime = new DateTime(p1.CreateTime);
		return pVPLobbyRoomBaseInfo;
	}

	public static ProPVPLobbyRoomPlayerBaseInfo _0024ddB(PVPLobbyRoomPlayerBaseInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProPVPLobbyRoomPlayerBaseInfo proPVPLobbyRoomPlayerBaseInfo = new ProPVPLobbyRoomPlayerBaseInfo();
		if (p1.AchieveTagIds != null)
		{
			foreach (int achieveTagId in p1.AchieveTagIds)
			{
				proPVPLobbyRoomPlayerBaseInfo.AchieveTagIds.Add(achieveTagId);
			}
		}
		proPVPLobbyRoomPlayerBaseInfo.BaseInfo = _0024aZb(p1.BaseInfo);
		proPVPLobbyRoomPlayerBaseInfo.Grade = p1.Grade;
		proPVPLobbyRoomPlayerBaseInfo.Score = p1.Score;
		proPVPLobbyRoomPlayerBaseInfo.Star = p1.Star;
		return proPVPLobbyRoomPlayerBaseInfo;
	}

	public static PVPLobbyRoomPlayerBaseInfo _0024DdB(ProPVPLobbyRoomPlayerBaseInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		PVPLobbyRoomPlayerBaseInfo pVPLobbyRoomPlayerBaseInfo = new PVPLobbyRoomPlayerBaseInfo();
		if (p1.AchieveTagIds != null)
		{
			pVPLobbyRoomPlayerBaseInfo.AchieveTagIds = new List<int>();
			foreach (int achieveTagId in p1.AchieveTagIds)
			{
				pVPLobbyRoomPlayerBaseInfo.AchieveTagIds.Add(achieveTagId);
			}
		}
		pVPLobbyRoomPlayerBaseInfo.BaseInfo = _0024zzb(p1.BaseInfo);
		pVPLobbyRoomPlayerBaseInfo.Grade = p1.Grade;
		pVPLobbyRoomPlayerBaseInfo.Score = p1.Score;
		pVPLobbyRoomPlayerBaseInfo.Star = p1.Star;
		return pVPLobbyRoomPlayerBaseInfo;
	}

	public static ProGSPVPLobbyInfo _0024edB(GSPVPLobbyInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProGSPVPLobbyInfo proGSPVPLobbyInfo = new ProGSPVPLobbyInfo();
		proGSPVPLobbyInfo.CurRoomInfo = _0024cdB(p1.CurRoomInfo);
		if (p1.TeamBoxInfos != null)
		{
			foreach (KeyValuePair<int, List<int>> teamBoxInfo in p1.TeamBoxInfos)
			{
				ProInt32List proInt32List = new ProInt32List();
				proInt32List.Values.AddRange(teamBoxInfo.Value);
				proGSPVPLobbyInfo.TeamBoxInfos.set_Item(teamBoxInfo.Key, proInt32List);
			}
		}
		if (p1.TeamBoxReInforceIds != null)
		{
			foreach (KeyValuePair<int, List<int>> teamBoxReInforceId in p1.TeamBoxReInforceIds)
			{
				ProInt32List proInt32List2 = new ProInt32List();
				proInt32List2.Values.AddRange(teamBoxReInforceId.Value);
				proGSPVPLobbyInfo.TeamBoxReInforceInfos.set_Item(teamBoxReInforceId.Key, proInt32List2);
			}
		}
		return proGSPVPLobbyInfo;
	}

	public static GSPVPLobbyInfo _0024EdB(ProGSPVPLobbyInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = new GSPVPLobbyInfo();
		gSPVPLobbyInfo.CurRoomInfo = _0024CdB(p1.CurRoomInfo);
		foreach (KeyValuePair<int, ProInt32List> teamBoxInfo in p1.TeamBoxInfos)
		{
			List<int> list = new List<int>();
			list.AddRange(teamBoxInfo.Value.Values);
			if (list.Count > 0)
			{
				gSPVPLobbyInfo.TeamBoxInfos.set_Item(teamBoxInfo.Key, list);
			}
		}
		foreach (KeyValuePair<int, ProInt32List> teamBoxReInforceInfo in p1.TeamBoxReInforceInfos)
		{
			List<int> list2 = new List<int>();
			list2.AddRange(teamBoxReInforceInfo.Value.Values);
			if (list2.Count > 0)
			{
				gSPVPLobbyInfo.TeamBoxReInforceIds.set_Item(teamBoxReInforceInfo.Key, list2);
			}
		}
		return gSPVPLobbyInfo;
	}

	public static ProPVPLobbyRoomUpdateState _0024fdB(PVPLobbyRoomUpdateState p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProPVPLobbyRoomUpdateState proPVPLobbyRoomUpdateState = new ProPVPLobbyRoomUpdateState();
		proPVPLobbyRoomUpdateState.RoomId = p1.RoomId;
		proPVPLobbyRoomUpdateState.RoomSession = p1.RoomSession;
		proPVPLobbyRoomUpdateState.RoomState = (int)p1.RoomState;
		proPVPLobbyRoomUpdateState.HostUserId = p1.HostUserId;
		proPVPLobbyRoomUpdateState.RoomClosed = p1.RoomClosed;
		if (p1.PlayerState != null)
		{
			foreach (KeyValuePair<string, bool> item in p1.PlayerState)
			{
				proPVPLobbyRoomUpdateState.PlayerState.Add(item.Key, item.Value);
			}
		}
		if (p1.DisconnectUserIds != null)
		{
			foreach (string disconnectUserId in p1.DisconnectUserIds)
			{
				proPVPLobbyRoomUpdateState.DisconnectUserIds.Add(disconnectUserId);
			}
		}
		proPVPLobbyRoomUpdateState.InitInfo = _0024bdB(p1.InitInfo);
		proPVPLobbyRoomUpdateState.RemoveUserId = p1.RemoveUserId;
		proPVPLobbyRoomUpdateState.AddUserInfo = _0024ddB(p1.AddUserInfo);
		proPVPLobbyRoomUpdateState.GameSessionId = p1.GameSessionId;
		return proPVPLobbyRoomUpdateState;
	}

	public static PVPLobbyRoomUpdateState _0024FdB(ProPVPLobbyRoomUpdateState p1)
	{
		if (p1 == null)
		{
			return null;
		}
		PVPLobbyRoomUpdateState pVPLobbyRoomUpdateState = new PVPLobbyRoomUpdateState();
		pVPLobbyRoomUpdateState.RoomId = p1.RoomId;
		pVPLobbyRoomUpdateState.RoomSession = p1.RoomSession;
		pVPLobbyRoomUpdateState.RoomState = (PVPLobbyRoomState)p1.RoomState;
		pVPLobbyRoomUpdateState.HostUserId = p1.HostUserId;
		pVPLobbyRoomUpdateState.RoomClosed = p1.RoomClosed;
		if (p1.PlayerState != null && p1.PlayerState.Count > 0)
		{
			pVPLobbyRoomUpdateState.PlayerState = new Dictionary<string, bool>();
			foreach (KeyValuePair<string, bool> item in p1.PlayerState)
			{
				pVPLobbyRoomUpdateState.PlayerState.Add(item.Key, item.Value);
			}
		}
		if (p1.DisconnectUserIds != null && p1.DisconnectUserIds.Count > 0)
		{
			pVPLobbyRoomUpdateState.DisconnectUserIds = new List<string>();
			pVPLobbyRoomUpdateState.DisconnectUserIds.AddRange(p1.DisconnectUserIds);
		}
		pVPLobbyRoomUpdateState.InitInfo = _0024BdB(p1.InitInfo);
		pVPLobbyRoomUpdateState.RemoveUserId = p1.RemoveUserId;
		pVPLobbyRoomUpdateState.AddUserInfo = _0024DdB(p1.AddUserInfo);
		pVPLobbyRoomUpdateState.GameSessionId = p1.GameSessionId;
		return pVPLobbyRoomUpdateState;
	}

	public static PassLevelRecordCharInfo _0024gdB(ProPassLevelRecordCharInfo p1)
	{
		return new PassLevelRecordCharInfo
		{
			CharId = p1.CharId,
			Level = p1.Level,
			SkinId = p1.SkinId,
			Rarity = (Rarity)p1.Rarity
		};
	}

	public static ProPassLevelRecordCharInfo _0024GdB(PassLevelRecordCharInfo p1)
	{
		return new ProPassLevelRecordCharInfo
		{
			CharId = p1.CharId,
			Level = p1.Level,
			SkinId = p1.SkinId,
			Rarity = (int)p1.Rarity
		};
	}

	public static PassLevelRecordSummaryInfo _0024hdB(ProPassLevelRecordSummaryInfo p1)
	{
		PassLevelRecordSummaryInfo passLevelRecordSummaryInfo = new PassLevelRecordSummaryInfo
		{
			TurnCount = p1.TurnCount,
			BattlePower = p1.BattlePower,
			InstanceId = p1.InstanceId
		};
		foreach (ProPassLevelRecordCharInfo charInfo in p1.CharInfoList)
		{
			if (charInfo != null)
			{
				passLevelRecordSummaryInfo.CharInfoList.Add(_0024gdB(charInfo));
			}
		}
		return passLevelRecordSummaryInfo;
	}

	public static ProPassLevelRecordSummaryInfo _0024HdB(PassLevelRecordSummaryInfo p1)
	{
		ProPassLevelRecordSummaryInfo proPassLevelRecordSummaryInfo = new ProPassLevelRecordSummaryInfo
		{
			TurnCount = p1.TurnCount,
			BattlePower = p1.BattlePower,
			InstanceId = p1.InstanceId
		};
		foreach (PassLevelRecordCharInfo charInfo in p1.CharInfoList)
		{
			if (charInfo != null)
			{
				proPassLevelRecordSummaryInfo.CharInfoList.Add(_0024GdB(charInfo));
			}
		}
		return proPassLevelRecordSummaryInfo;
	}

	public static PeakArenaMatchStats _0024idB(ProPeakArenaMatchStats p1)
	{
		if (p1 == null)
		{
			return null;
		}
		PeakArenaMatchStats peakArenaMatchStats = new PeakArenaMatchStats();
		peakArenaMatchStats.Matches = p1.Matches;
		peakArenaMatchStats.RecentMatchResults.AddRange(p1.RecentMatchResults);
		peakArenaMatchStats.IgnorePlayers.AddRange(p1.IgnorePlayers);
		peakArenaMatchStats.ConsecutiveWins = p1.ConsecutiveWins;
		peakArenaMatchStats.Wins = p1.Wins;
		return peakArenaMatchStats;
	}

	public static ProPeakArenaMatchStats _0024IdB(PeakArenaMatchStats p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProPeakArenaMatchStats proPeakArenaMatchStats = new ProPeakArenaMatchStats();
		proPeakArenaMatchStats.Matches = p1.Matches;
		proPeakArenaMatchStats.RecentMatchResults.AddRange(p1.RecentMatchResults);
		proPeakArenaMatchStats.IgnorePlayers.AddRange(p1.IgnorePlayers);
		proPeakArenaMatchStats.ConsecutiveWins = p1.ConsecutiveWins;
		proPeakArenaMatchStats.Wins = p1.Wins;
		return proPeakArenaMatchStats;
	}

	public static PeakArenaSeasonInfo _0024jdB(ProPeakArenaSeasonInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		PeakArenaSeasonInfo peakArenaSeasonInfo = new PeakArenaSeasonInfo();
		peakArenaSeasonInfo.WeekFirstWinDate = new DateTime(p1.WeekFirstWinDate);
		peakArenaSeasonInfo.WeekFirstWinRewardStatus = p1.WeekFirstWinRewardStatus;
		peakArenaSeasonInfo.ReachGradeRewardAcquired.AddRange(p1.ReachGradeRewardAcquired);
		peakArenaSeasonInfo.WeekGradeRewardAcquired.AddRange(p1.WeekGradeRewardAcquired);
		peakArenaSeasonInfo.RankingMatch = _0024idB(p1.RankingMatch);
		peakArenaSeasonInfo.LeisureMatch = _0024idB(p1.LeisureMatch);
		foreach (ProDictionary historicalScoreInfo in p1.HistoricalScoreInfos)
		{
			peakArenaSeasonInfo.HistoricalScoreInfos.Add(historicalScoreInfo.Key, historicalScoreInfo.Value);
		}
		peakArenaSeasonInfo.BetInfo = _0024fDB(p1.BetInfo);
		peakArenaSeasonInfo.ProtectItemUseCount = p1.ProtectItemUseCount;
		return peakArenaSeasonInfo;
	}

	public static ProPeakArenaSeasonInfo _0024JdB(PeakArenaSeasonInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProPeakArenaSeasonInfo proPeakArenaSeasonInfo = new ProPeakArenaSeasonInfo();
		proPeakArenaSeasonInfo.WeekFirstWinRewardStatus = p1.WeekFirstWinRewardStatus;
		proPeakArenaSeasonInfo.WeekFirstWinDate = p1.WeekFirstWinDate.Ticks;
		proPeakArenaSeasonInfo.ReachGradeRewardAcquired.AddRange(p1.ReachGradeRewardAcquired);
		proPeakArenaSeasonInfo.WeekGradeRewardAcquired.AddRange(p1.WeekGradeRewardAcquired);
		proPeakArenaSeasonInfo.LeisureMatch = _0024IdB(p1.LeisureMatch);
		proPeakArenaSeasonInfo.RankingMatch = _0024IdB(p1.RankingMatch);
		foreach (KeyValuePair<int, int> historicalScoreInfo in p1.HistoricalScoreInfos)
		{
			proPeakArenaSeasonInfo.HistoricalScoreInfos.Add(_0024xzb(historicalScoreInfo));
		}
		proPeakArenaSeasonInfo.BetInfo = _0024FDB(p1.BetInfo);
		proPeakArenaSeasonInfo.ProtectItemUseCount = p1.ProtectItemUseCount;
		return proPeakArenaSeasonInfo;
	}

	public static PeakArenaPlayerInfo _0024kdB(ProPeakArenaPlayerInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		PeakArenaPlayerInfo info = new PeakArenaPlayerInfo();
		info.Score = p1.Score;
		info.PreRankingScore = p1.PreRankingScore;
		info.Grade = p1.Grade;
		info.Hot = p1.Hot;
		info.Star = p1.Star;
		info.TodaysQuickLeavingCount = p1.TodaysQuickLeavingCount;
		info.MatchmakingBannedTime = new DateTime(p1.MatchmakingBannedTime);
		info.SharedBattleRecordTimes = p1.SharedBattleRecordTimes;
		info.UseProtectItemType = p1.UseProtectItemType;
		info.ActivityProtectItemCount = p1.ActivityProtectItemCount;
		info.IsInherit = p1.IsInherit;
		if (p1.SelectedPublicBoxCharInfos.Count > 0)
		{
			info.SelectedPublicBoxCharInfos.AddRange(p1.SelectedPublicBoxCharInfos);
		}
		if (p1.SelectedSelfBoxCharInfos.Count > 0)
		{
			info.SelectedSelfBoxCharInfos.AddRange(p1.SelectedSelfBoxCharInfos);
		}
		if (p1.PublicBoxCharInfos.Count > 0)
		{
			p1.PublicBoxCharInfos.ForEach((ProPeakArenaSelectedPublicBoxCharacterInfo p2) =>
			{
				info.PublicBoxCharInfos.Add(_0024pdB(p2));
			});
		}
		if (p1.SelfPreparedCharInfos.Count > 0)
		{
			info.SelfPreparedCharInfos.AddRange(p1.SelfPreparedCharInfos);
		}
		if (p1.SelectedReInforceIds.Count > 0)
		{
			info.SelectedReInforceIds.AddRange(p1.SelectedReInforceIds);
		}
		if (p1.SelectedSelfBoxCharInfosOfPlus.Count > 0)
		{
			info.SelectedSelfBoxCharInfosOfPlus.AddRange(p1.SelectedSelfBoxCharInfosOfPlus);
		}
		if (p1.SelectedReInforceIdsOfPlus.Count > 0)
		{
			info.SelectedReInforceIdsOfPlus.AddRange(p1.SelectedReInforceIdsOfPlus);
		}
		if (p1.SelectedSelfBoxCharInfosOfOldWorld.Count > 0)
		{
			info.SelectedSelfBoxCharInfosOfOldWorld.AddRange(p1.SelectedSelfBoxCharInfosOfOldWorld);
		}
		if (p1.PublicBoxCharCustomInfos.Count > 0)
		{
			foreach (ProPeakArenaPublicBoxCharacterCustomInfo publicBoxCharCustomInfo in p1.PublicBoxCharCustomInfos)
			{
				PeakArenaPublicBoxCharacterCustomInfo peakArenaPublicBoxCharacterCustomInfo = _0024qdB(publicBoxCharCustomInfo);
				if (peakArenaPublicBoxCharacterCustomInfo != null)
				{
					info.PublicBoxCharCustomInfos.set_Item(peakArenaPublicBoxCharacterCustomInfo.CharId, peakArenaPublicBoxCharacterCustomInfo);
				}
			}
		}
		return info;
	}

	public static ProPeakArenaPlayerInfo _0024KdB(PeakArenaPlayerInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProPeakArenaPlayerInfo pbInfo = new ProPeakArenaPlayerInfo();
		pbInfo.Score = p1.Score;
		pbInfo.PreRankingScore = p1.PreRankingScore;
		pbInfo.Grade = p1.Grade;
		pbInfo.Hot = p1.Hot;
		pbInfo.Star = p1.Star;
		pbInfo.TodaysQuickLeavingCount = p1.TodaysQuickLeavingCount;
		pbInfo.MatchmakingBannedTime = p1.MatchmakingBannedTime.Ticks;
		pbInfo.SharedBattleRecordTimes = p1.SharedBattleRecordTimes;
		pbInfo.UseProtectItemType = p1.UseProtectItemType;
		pbInfo.ActivityProtectItemCount = p1.ActivityProtectItemCount;
		pbInfo.IsInherit = p1.IsInherit;
		if (p1.SelectedPublicBoxCharInfos.Count > 0)
		{
			pbInfo.SelectedPublicBoxCharInfos.AddRange(p1.SelectedPublicBoxCharInfos);
		}
		if (p1.SelectedSelfBoxCharInfos.Count > 0)
		{
			pbInfo.SelectedSelfBoxCharInfos.AddRange(p1.SelectedSelfBoxCharInfos);
		}
		if (p1.PublicBoxCharInfos.Count > 0)
		{
			p1.PublicBoxCharInfos.ForEach((PeakArenaSelectedPublicBoxCharacterInfo p2) =>
			{
				pbInfo.PublicBoxCharInfos.Add(_0024PdB(p2));
			});
		}
		if (p1.SelfPreparedCharInfos.Count > 0)
		{
			pbInfo.SelfPreparedCharInfos.AddRange(p1.SelfPreparedCharInfos);
		}
		if (p1.SelectedReInforceIds.Count > 0)
		{
			pbInfo.SelectedReInforceIds.AddRange(p1.SelectedReInforceIds);
		}
		if (p1.SelectedSelfBoxCharInfosOfPlus.Count > 0)
		{
			pbInfo.SelectedSelfBoxCharInfosOfPlus.AddRange(p1.SelectedSelfBoxCharInfosOfPlus);
		}
		if (p1.SelectedReInforceIdsOfPlus.Count > 0)
		{
			pbInfo.SelectedReInforceIdsOfPlus.AddRange(p1.SelectedReInforceIdsOfPlus);
		}
		if (p1.SelectedSelfBoxCharInfosOfOldWorld.Count > 0)
		{
			pbInfo.SelectedSelfBoxCharInfosOfOldWorld.AddRange(p1.SelectedSelfBoxCharInfosOfOldWorld);
		}
		foreach (KeyValuePair<int, PeakArenaPublicBoxCharacterCustomInfo> publicBoxCharCustomInfo in p1.PublicBoxCharCustomInfos)
		{
			ProPeakArenaPublicBoxCharacterCustomInfo proPeakArenaPublicBoxCharacterCustomInfo = _0024QdB(publicBoxCharCustomInfo.Value);
			if (proPeakArenaPublicBoxCharacterCustomInfo != null)
			{
				pbInfo.PublicBoxCharCustomInfos.Add(proPeakArenaPublicBoxCharacterCustomInfo);
			}
		}
		return pbInfo;
	}

	public static PeakArenaRankListPlayerInfo _0024ldB(ProPeakArenaRankListPlayerInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new PeakArenaRankListPlayerInfo
		{
			Grade = p1.Grade,
			HeadIcon = p1.HeadIcon,
			Name = p1.Name,
			Score = p1.Score,
			Star = p1.Star,
			Level = p1.Level
		};
	}

	public static ProPeakArenaRankListPlayerInfo _0024LdB(PeakArenaRankListPlayerInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProPeakArenaRankListPlayerInfo
		{
			Grade = p1.Grade,
			HeadIcon = p1.HeadIcon,
			Name = p1.Name,
			Score = p1.Score,
			Star = p1.Star,
			Level = p1.Level
		};
	}

	public static PeakArenaRankListUserSummary _0024mdB(ProPeakArenaRankListUserSummary p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new PeakArenaRankListUserSummary
		{
			UserSummary = _0024waB(p1.UserSummary),
			Score = p1.Score,
			Star = p1.Star,
			Grade = p1.Grade
		};
	}

	public static ProPeakArenaRankListUserSummary _0024MdB(PeakArenaRankListUserSummary p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProPeakArenaRankListUserSummary
		{
			UserSummary = _0024VaB(p1.UserSummary),
			Score = p1.Score,
			Star = p1.Star,
			Grade = p1.Grade
		};
	}

	public static PeakArenaBattleReportInfo _0024ndB(ProPeakArenaBattleReportInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new PeakArenaBattleReportInfo
		{
			InstanceId = p1.InstanceId,
			BattleMode = p1.BattleMode,
			BattleIndex = p1.BattleIndex,
			BattleType = p1.BattleType,
			ReportName = p1.ReportName,
			CreateTime = p1.CreateTime,
			AttackerInfo = _0024OdB(p1.AttackerInfo),
			DefenderInfo = _0024OdB(p1.DefenderInfo),
			BattleReportVersion = p1.BattleReportVersion,
			BattleLastMillisecond = p1.BattleLastMillisecond,
			WinUserId = p1.WinUserId
		};
	}

	public static ProPeakArenaBattleReportInfo _0024NdB(PeakArenaBattleReportInfo p1)
	{
		return new ProPeakArenaBattleReportInfo
		{
			InstanceId = p1.InstanceId,
			BattleMode = p1.BattleMode,
			BattleIndex = p1.BattleIndex,
			BattleType = p1.BattleType,
			ReportName = p1.ReportName,
			CreateTime = p1.CreateTime,
			AttackerInfo = _0024odB(p1.AttackerInfo),
			DefenderInfo = _0024odB(p1.DefenderInfo),
			BattleReportVersion = p1.BattleReportVersion,
			BattleLastMillisecond = p1.BattleLastMillisecond,
			WinUserId = p1.WinUserId
		};
	}

	public static ProPeakArenaReportPlayerSimpleInfo _0024odB(PeakArenaPlayerSimpleInfo p1)
	{
		ProPeakArenaReportPlayerSimpleInfo proPeakArenaReportPlayerSimpleInfo = new ProPeakArenaReportPlayerSimpleInfo();
		proPeakArenaReportPlayerSimpleInfo.SimpleInfo = new ProPlayerSimplestInfo();
		proPeakArenaReportPlayerSimpleInfo.SimpleInfo.UserId = p1.UserId;
		proPeakArenaReportPlayerSimpleInfo.SimpleInfo.PlayerName = p1.Name;
		proPeakArenaReportPlayerSimpleInfo.SimpleInfo.HeadIcon = p1.HeadIcon;
		proPeakArenaReportPlayerSimpleInfo.SimpleInfo.PlayerLevel = p1.Level;
		proPeakArenaReportPlayerSimpleInfo.SimpleInfo.EquipTitleId = p1.EquipTitle;
		proPeakArenaReportPlayerSimpleInfo.SimpleInfo.BattleShowIcon = p1.BattleShowIcon;
		proPeakArenaReportPlayerSimpleInfo.Grade = p1.Grade;
		proPeakArenaReportPlayerSimpleInfo.Score = p1.Score;
		proPeakArenaReportPlayerSimpleInfo.TotalDamage = p1.TotalDamage;
		proPeakArenaReportPlayerSimpleInfo.Star = p1.Star;
		proPeakArenaReportPlayerSimpleInfo.MatchWinCount = p1.MatchWinCount;
		if (p1.AchieveTagIds != null)
		{
			proPeakArenaReportPlayerSimpleInfo.AchieveTagIds.AddRange(p1.AchieveTagIds);
		}
		return proPeakArenaReportPlayerSimpleInfo;
	}

	public static PeakArenaPlayerSimpleInfo _0024OdB(ProPeakArenaReportPlayerSimpleInfo p1)
	{
		PeakArenaPlayerSimpleInfo peakArenaPlayerSimpleInfo = new PeakArenaPlayerSimpleInfo();
		peakArenaPlayerSimpleInfo.UserId = p1.SimpleInfo.UserId;
		peakArenaPlayerSimpleInfo.Name = p1.SimpleInfo.PlayerName;
		peakArenaPlayerSimpleInfo.HeadIcon = p1.SimpleInfo.HeadIcon;
		peakArenaPlayerSimpleInfo.BattleShowIcon = p1.SimpleInfo.BattleShowIcon;
		peakArenaPlayerSimpleInfo.Level = p1.SimpleInfo.PlayerLevel;
		peakArenaPlayerSimpleInfo.EquipTitle = p1.SimpleInfo.EquipTitleId;
		peakArenaPlayerSimpleInfo.Grade = p1.Grade;
		peakArenaPlayerSimpleInfo.Score = p1.Score;
		peakArenaPlayerSimpleInfo.TotalDamage = p1.TotalDamage;
		peakArenaPlayerSimpleInfo.Star = p1.Star;
		peakArenaPlayerSimpleInfo.MatchWinCount = p1.MatchWinCount;
		peakArenaPlayerSimpleInfo.AchieveTagIds.AddRange(p1.AchieveTagIds);
		return peakArenaPlayerSimpleInfo;
	}

	public static PeakArenaSelectedPublicBoxCharacterInfo _0024pdB(ProPeakArenaSelectedPublicBoxCharacterInfo p1)
	{
		return new PeakArenaSelectedPublicBoxCharacterInfo
		{
			UserId = p1.UserId,
			CharInstance = _0024Cxb(p1.CharInstance)
		};
	}

	public static ProPeakArenaSelectedPublicBoxCharacterInfo _0024PdB(PeakArenaSelectedPublicBoxCharacterInfo p1)
	{
		return new ProPeakArenaSelectedPublicBoxCharacterInfo
		{
			UserId = p1.UserId,
			CharInstance = _0024Bxb(p1.CharInstance)
		};
	}

	public static PeakArenaPublicBoxCharacterCustomInfo _0024qdB(ProPeakArenaPublicBoxCharacterCustomInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		PeakArenaPublicBoxCharacterCustomInfo peakArenaPublicBoxCharacterCustomInfo = new PeakArenaPublicBoxCharacterCustomInfo(p1.CharId);
		peakArenaPublicBoxCharacterCustomInfo.SelectedActiveSkillIds.AddRange(p1.SelectedActiveSkillIds);
		peakArenaPublicBoxCharacterCustomInfo.SelectedPassiveSkillIds.AddRange(p1.SelectedPassiveSkillIds);
		return peakArenaPublicBoxCharacterCustomInfo;
	}

	public static ProPeakArenaPublicBoxCharacterCustomInfo _0024QdB(PeakArenaPublicBoxCharacterCustomInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProPeakArenaPublicBoxCharacterCustomInfo proPeakArenaPublicBoxCharacterCustomInfo = new ProPeakArenaPublicBoxCharacterCustomInfo();
		proPeakArenaPublicBoxCharacterCustomInfo.CharId = p1.CharId;
		proPeakArenaPublicBoxCharacterCustomInfo.SelectedActiveSkillIds.AddRange(p1.SelectedActiveSkillIds);
		proPeakArenaPublicBoxCharacterCustomInfo.SelectedPassiveSkillIds.AddRange(p1.SelectedPassiveSkillIds);
		return proPeakArenaPublicBoxCharacterCustomInfo;
	}

	public static BanPickInfo _0024rdB(ProBanPickInfo p1)
	{
		BanPickInfo banPickInfo = new BanPickInfo();
		banPickInfo.m_playerCtxKey = p1.UserId;
		banPickInfo.m_banPickType = p1.BanPickType;
		banPickInfo.m_round = p1.Round;
		banPickInfo.m_targetIds.AddRange(p1.TargetIds);
		return banPickInfo;
	}

	public static ProBanPickInfo _0024RdB(BanPickInfo p1)
	{
		ProBanPickInfo proBanPickInfo = new ProBanPickInfo();
		proBanPickInfo.UserId = p1.m_playerCtxKey;
		proBanPickInfo.BanPickType = p1.m_banPickType;
		proBanPickInfo.Round = p1.m_round;
		proBanPickInfo.TargetIds.AddRange(p1.m_targetIds);
		return proBanPickInfo;
	}

	public static ProPeakArenaBattleTeam _0024sdB(PlayerPeakArenaBattleTeam p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProPeakArenaBattleTeam proPeakArenaBattleTeam = new ProPeakArenaBattleTeam();
		proPeakArenaBattleTeam.SelfCharIds.AddRange(p1.SelfCharIds);
		proPeakArenaBattleTeam.SelfPreparedCharIds.AddRange(p1.SelfPreparedCharIds);
		proPeakArenaBattleTeam.PublicBoxCharIds.AddRange(p1.PublicBoxCharIds);
		return proPeakArenaBattleTeam;
	}

	public static PlayerPeakArenaBattleTeam _0024SdB(ProPeakArenaBattleTeam p1)
	{
		if (p1 == null)
		{
			return null;
		}
		PlayerPeakArenaBattleTeam playerPeakArenaBattleTeam = new PlayerPeakArenaBattleTeam();
		playerPeakArenaBattleTeam.SelfCharIds.AddRange(p1.SelfCharIds);
		playerPeakArenaBattleTeam.SelfPreparedCharIds.AddRange(p1.SelfPreparedCharIds);
		playerPeakArenaBattleTeam.PublicBoxCharIds.AddRange(p1.PublicBoxCharIds);
		return playerPeakArenaBattleTeam;
	}

	public static ProPeakArenaPlayOffPlayerInfo _0024tdB(PeakArenaPlayOffPlayerInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProPeakArenaPlayOffPlayerInfo
		{
			UserId = p1.UserId,
			Jetton = p1.Jetton,
			BattleTeam = _0024sdB(p1.BattleTeam)
		};
	}

	public static PeakArenaPlayOffPlayerInfo _0024TdB(ProPeakArenaPlayOffPlayerInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new PeakArenaPlayOffPlayerInfo
		{
			UserId = p1.UserId,
			Jetton = p1.Jetton,
			BattleTeam = _0024SdB(p1.BattleTeam)
		};
	}

	public static ProPeakArenaPlayOffBattleInfo _0024udB(PeakArenaPlayOffBattleInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProPeakArenaPlayOffBattleInfo
		{
			PlayerOnLeftReady = p1.PlayerOnLeftReady,
			PlayerOnRightReady = p1.PlayerOnRightReady,
			WinnerId = p1.WinnerId,
			BattleEndTime = p1.BattleEndTime.Ticks,
			BattleId = p1.BattleId,
			BattleReportId = p1.BattleReportId
		};
	}

	public static PeakArenaPlayOffBattleInfo _0024UdB(ProPeakArenaPlayOffBattleInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new PeakArenaPlayOffBattleInfo
		{
			PlayerOnLeftReady = p1.PlayerOnLeftReady,
			PlayerOnRightReady = p1.PlayerOnRightReady,
			WinnerId = p1.WinnerId,
			BattleEndTime = new DateTime(p1.BattleEndTime),
			BattleId = p1.BattleId,
			BattleReportId = p1.BattleReportId
		};
	}

	public static ProPeakArenaPlayOffMatchupInfo _0024vdB(PeakArenaPlayOffMatchupInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProPeakArenaPlayOffMatchupInfo pbInfo = new ProPeakArenaPlayOffMatchupInfo
		{
			Round = p1.Round,
			MatchupId = p1.MatchupId,
			PlayerOnLeft = _0024tdB(p1.PlayerOnLeft),
			PlayerOnRight = _0024tdB(p1.PlayerOnRight),
			WinnerId = p1.WinnerId,
			NextMatchupId = p1.NextMatchupId,
			PrevLeftMatchupId = p1.PrevLeftMatchupId,
			PrevRightMatchupId = p1.PrevRightMatchupId
		};
		p1.BattleInfos.ForEach((PeakArenaPlayOffBattleInfo p2) =>
		{
			pbInfo.BattleInfos.Add(_0024udB(p2));
		});
		return pbInfo;
	}

	public static PeakArenaPlayOffMatchupInfo _0024VdB(ProPeakArenaPlayOffMatchupInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		PeakArenaPlayOffMatchupInfo info = new PeakArenaPlayOffMatchupInfo
		{
			Round = p1.Round,
			MatchupId = p1.MatchupId,
			PlayerOnLeft = _0024TdB(p1.PlayerOnLeft),
			PlayerOnRight = _0024TdB(p1.PlayerOnRight),
			WinnerId = p1.WinnerId,
			NextMatchupId = p1.NextMatchupId,
			PrevLeftMatchupId = p1.PrevLeftMatchupId,
			PrevRightMatchupId = p1.PrevRightMatchupId
		};
		p1.BattleInfos.ForEach((ProPeakArenaPlayOffBattleInfo p2) =>
		{
			info.BattleInfos.Add(_0024UdB(p2));
		});
		return info;
	}

	public static ProPeakArenaGlobalSeasonInfo _0024wdB(PeakArenaGlobalSeasonInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProPeakArenaGlobalSeasonInfo pbInfo = new ProPeakArenaGlobalSeasonInfo
		{
			Season = p1.Season,
			SeasonEndTime = p1.SeasonEndTime.Ticks
		};
		p1.MatchupInfos.ForEach((PeakArenaPlayOffMatchupInfo p2) =>
		{
			pbInfo.MatchupInfos.Add(_0024vdB(p2));
		});
		return pbInfo;
	}

	public static PeakArenaGlobalSeasonInfo _0024WdB(ProPeakArenaGlobalSeasonInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		PeakArenaGlobalSeasonInfo info = new PeakArenaGlobalSeasonInfo
		{
			Season = p1.Season,
			SeasonEndTime = new DateTime(p1.SeasonEndTime)
		};
		p1.MatchupInfos.ForEach((ProPeakArenaPlayOffMatchupInfo p2) =>
		{
			info.MatchupInfos.Add(_0024VdB(p2));
		});
		return info;
	}

	public static PeakArenaPlayerPlayOffInfo _0024xdB(ProPlayerPlayOffInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new PeakArenaPlayerPlayOffInfo
		{
			UserId = p1.UserId,
			UpdatePrepareTeamTime = p1.UpdatePrepareTeamTime,
			MatchupId = p1.MatchupId,
			IsSelectFirstAction = p1.IsSelectFirstAction
		};
	}

	public static ProPlayerPlayOffInfo _0024XdB(PeakArenaPlayerPlayOffInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProPlayerPlayOffInfo
		{
			UserId = p1.UserId,
			UpdatePrepareTeamTime = p1.UpdatePrepareTeamTime,
			MatchupId = p1.MatchupId,
			IsSelectFirstAction = p1.IsSelectFirstAction
		};
	}

	public static BanPickCmd _0024ydB(ProBanPickCmd p1)
	{
		BanPickCmd banPickCmd = new BanPickCmd();
		banPickCmd.m_cmdType = (BanPickCmdType)p1.CmdType;
		banPickCmd.m_controllerId = (ControllerId)p1.ControllerId;
		banPickCmd.m_paramList.AddRange(p1.ParamList);
		return banPickCmd;
	}

	public static ProBanPickCmd _0024YdB(BanPickCmd p1)
	{
		ProBanPickCmd proBanPickCmd = new ProBanPickCmd();
		proBanPickCmd.CmdType = (int)p1.m_cmdType;
		proBanPickCmd.ControllerId = (int)p1.m_controllerId;
		proBanPickCmd.ParamList.AddRange(p1.m_paramList);
		return proBanPickCmd;
	}

	public static BanPickSimpleCharInfo _0024zdB(ProBanPickSimpleCharInfo p1)
	{
		return new BanPickSimpleCharInfo
		{
			m_charType = (CharInstanceInfoType)p1.CharType,
			m_charId = p1.CharId,
			m_star = p1.Star,
			m_level = p1.Level,
			m_currentSkin = p1.CurrentSkin
		};
	}

	public static ProBanPickSimpleCharInfo _0024ZdB(BanPickSimpleCharInfo p1)
	{
		return new ProBanPickSimpleCharInfo
		{
			CharType = (int)p1.m_charType,
			CharId = p1.m_charId,
			Star = p1.m_star,
			Level = p1.m_level,
			CurrentSkin = p1.m_currentSkin
		};
	}

	public static BiPVPRoudInfo _0024aDB(ProBiPVPRoudInfo p1)
	{
		return new BiPVPRoudInfo
		{
			Round = p1.Round,
			RoundTime = p1.RoundTime,
			RoundHurt = p1.RoundHurt,
			RoundDamage = p1.RoundDamage,
			AutoFight = p1.AutoFight,
			AutoTime = p1.AutoTime
		};
	}

	public static ProBiPVPRoudInfo _0024ADB(BiPVPRoudInfo p1)
	{
		return new ProBiPVPRoudInfo
		{
			Round = p1.Round,
			RoundTime = p1.RoundTime,
			RoundHurt = p1.RoundHurt,
			RoundDamage = p1.RoundDamage,
			AutoFight = p1.AutoFight,
			AutoTime = p1.AutoTime
		};
	}

	public static BiPVPGradeInfo _0024bDB(ProBiPVPGradeInfo p1)
	{
		BiPVPGradeInfo biPVPGradeInfo = new BiPVPGradeInfo();
		biPVPGradeInfo.Adjustment = p1.Adjustment;
		foreach (ProBiPVPRoudInfo biRoundInfo in p1.BiRoundInfos)
		{
			BiPVPRoudInfo item = _0024aDB(biRoundInfo);
			biPVPGradeInfo.BiRoundInfos.Add(item);
		}
		return biPVPGradeInfo;
	}

	public static ProBiPVPGradeInfo _0024BDB(BiPVPGradeInfo p1)
	{
		ProBiPVPGradeInfo proBiPVPGradeInfo = new ProBiPVPGradeInfo();
		proBiPVPGradeInfo.Adjustment = p1.Adjustment;
		foreach (BiPVPRoudInfo biRoundInfo in p1.BiRoundInfos)
		{
			proBiPVPGradeInfo.BiRoundInfos.Add(_0024ADB(biRoundInfo));
		}
		return proBiPVPGradeInfo;
	}

	public static BattleRecordPVPGradeExtraInfo _0024cDB(ProBattleRecordPVPGradeExtraInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BattleRecordPVPGradeExtraInfo battleRecordPVPGradeExtraInfo = new BattleRecordPVPGradeExtraInfo();
		foreach (ProBiPVPGradeInfo gradeInfo in p1.GradeInfos)
		{
			BiPVPGradeInfo value = _0024bDB(gradeInfo);
			battleRecordPVPGradeExtraInfo.PlayerBiGradeInfos.set_Item(gradeInfo.UserId, value);
		}
		return battleRecordPVPGradeExtraInfo;
	}

	public static ProBattleRecordPVPGradeExtraInfo _0024CDB(BattleRecordPVPGradeExtraInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProBattleRecordPVPGradeExtraInfo proBattleRecordPVPGradeExtraInfo = new ProBattleRecordPVPGradeExtraInfo();
		foreach (KeyValuePair<string, BiPVPGradeInfo> playerBiGradeInfo in p1.PlayerBiGradeInfos)
		{
			ProBiPVPGradeInfo proBiPVPGradeInfo = _0024BDB(playerBiGradeInfo.Value);
			proBiPVPGradeInfo.UserId = playerBiGradeInfo.Key;
			proBattleRecordPVPGradeExtraInfo.GradeInfos.Add(proBiPVPGradeInfo);
		}
		return proBattleRecordPVPGradeExtraInfo;
	}

	public static BattleRecordBanPickExtraInfo _0024dDB(ProBattleRecordBanPickExtraInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BattleRecordBanPickExtraInfo battleRecordBanPickExtraInfo = new BattleRecordBanPickExtraInfo();
		foreach (ProPlayerBanPickCharInfo playerCharInfo in p1.PlayerCharInfoList)
		{
			ControllerId controllerId = (ControllerId)playerCharInfo.ControllerId;
			List<BanPickSimpleCharInfo> charList = new List<BanPickSimpleCharInfo>();
			playerCharInfo.CharInfoList.ForEach((ProBanPickSimpleCharInfo p2) =>
			{
				charList.Add(_0024zdB(p2));
			});
			battleRecordBanPickExtraInfo.m_playerCharInfos.Add(controllerId, charList);
		}
		foreach (ProBanPickCmd banPickCmd in p1.BanPickCmdList)
		{
			battleRecordBanPickExtraInfo.m_banPickCmdList.Add(_0024ydB(banPickCmd));
		}
		if (p1.GradeInfos != null)
		{
			foreach (ProBiPVPGradeInfo gradeInfo in p1.GradeInfos)
			{
				BiPVPGradeInfo value = _0024bDB(gradeInfo);
				battleRecordBanPickExtraInfo.PlayerBiGradeInfos.set_Item(gradeInfo.UserId, value);
			}
		}
		return battleRecordBanPickExtraInfo;
	}

	public static ProBattleRecordBanPickExtraInfo _0024DDB(BattleRecordBanPickExtraInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProBattleRecordBanPickExtraInfo proBattleRecordBanPickExtraInfo = new ProBattleRecordBanPickExtraInfo();
		foreach (KeyValuePair<ControllerId, List<BanPickSimpleCharInfo>> playerCharInfo in p1.m_playerCharInfos)
		{
			ProPlayerBanPickCharInfo pbPlayerCharInfo = new ProPlayerBanPickCharInfo
			{
				ControllerId = (int)playerCharInfo.Key
			};
			playerCharInfo.Value.ForEach((BanPickSimpleCharInfo p2) =>
			{
				pbPlayerCharInfo.CharInfoList.Add(_0024ZdB(p2));
			});
			proBattleRecordBanPickExtraInfo.PlayerCharInfoList.Add(pbPlayerCharInfo);
		}
		foreach (BanPickCmd banPickCmd in p1.m_banPickCmdList)
		{
			proBattleRecordBanPickExtraInfo.BanPickCmdList.Add(_0024YdB(banPickCmd));
		}
		foreach (KeyValuePair<string, BiPVPGradeInfo> playerBiGradeInfo in p1.PlayerBiGradeInfos)
		{
			ProBiPVPGradeInfo proBiPVPGradeInfo = _0024BDB(playerBiGradeInfo.Value);
			proBiPVPGradeInfo.UserId = playerBiGradeInfo.Key;
			proBattleRecordBanPickExtraInfo.GradeInfos.Add(proBiPVPGradeInfo);
		}
		return proBattleRecordBanPickExtraInfo;
	}

	public static PeakArenaMatchupBet _0024eDB(ProPeakArenaMatchupBet p1)
	{
		return new PeakArenaMatchupBet
		{
			MatchupId = p1.MatchupId,
			UserId = p1.UserId,
			Jetton = p1.Jetton,
			Settled = p1.Settled
		};
	}

	public static ProPeakArenaMatchupBet _0024EDB(PeakArenaMatchupBet p1)
	{
		return new ProPeakArenaMatchupBet
		{
			MatchupId = p1.MatchupId,
			UserId = p1.UserId,
			Jetton = p1.Jetton,
			Settled = p1.Settled
		};
	}

	public static PeakArenaBetInfo _0024fDB(ProPeakArenaBetInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		PeakArenaBetInfo peakArenaBetInfo = new PeakArenaBetInfo
		{
			SeasonId = p1.SeasonId,
			TodayBetJettonNums = p1.TodayBetJettonNums,
			TodayBuyJettonNums = p1.TodayBuyJettonNums
		};
		foreach (ProPeakArenaMatchupBet bet in p1.Bets)
		{
			peakArenaBetInfo.Bets.Add(_0024eDB(bet));
		}
		return peakArenaBetInfo;
	}

	public static ProPeakArenaBetInfo _0024FDB(PeakArenaBetInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProPeakArenaBetInfo proPeakArenaBetInfo = new ProPeakArenaBetInfo
		{
			SeasonId = p1.SeasonId,
			TodayBetJettonNums = p1.TodayBetJettonNums,
			TodayBuyJettonNums = p1.TodayBuyJettonNums
		};
		foreach (PeakArenaMatchupBet bet in p1.Bets)
		{
			proPeakArenaBetInfo.Bets.Add(_0024EDB(bet));
		}
		return proPeakArenaBetInfo;
	}

	public static ProPeakArenaPlayerSeasonInfo _0024gDB(PeakArenaPlayerSeasonInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProPeakArenaPlayerSeasonInfo proPeakArenaPlayerSeasonInfo = new ProPeakArenaPlayerSeasonInfo();
		if (p1.CharInfos != null)
		{
			foreach (KeyValuePair<int, PeakArenaCharacterSeasonInfo> charInfo in p1.CharInfos)
			{
				proPeakArenaPlayerSeasonInfo.CharInfos.Add(charInfo.Key, _0024hDB(charInfo.Value));
			}
		}
		if (p1.MapInfos != null)
		{
			foreach (KeyValuePair<int, PeakArenaBattleMapInfo> mapInfo in p1.MapInfos)
			{
				proPeakArenaPlayerSeasonInfo.MapInfos.Add(mapInfo.Key, _0024iDB(mapInfo.Value));
			}
		}
		proPeakArenaPlayerSeasonInfo.SeasonId = p1.SeasonId;
		proPeakArenaPlayerSeasonInfo.Grade = p1.Grade;
		proPeakArenaPlayerSeasonInfo.Score = p1.Score;
		proPeakArenaPlayerSeasonInfo.Wins = p1.Wins;
		proPeakArenaPlayerSeasonInfo.PlayOffRank = p1.PlayOffRank;
		proPeakArenaPlayerSeasonInfo.WinStreakMax = p1.WinStreakMax;
		proPeakArenaPlayerSeasonInfo.WinStreaks = p1.WinStreaks;
		proPeakArenaPlayerSeasonInfo.TotalBattles = p1.TotalBattles;
		return proPeakArenaPlayerSeasonInfo;
	}

	public static PeakArenaPlayerSeasonInfo _0024GDB(ProPeakArenaPlayerSeasonInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo = new PeakArenaPlayerSeasonInfo();
		if (p1.CharInfos != null)
		{
			peakArenaPlayerSeasonInfo.CharInfos = new Dictionary<int, PeakArenaCharacterSeasonInfo>();
			foreach (KeyValuePair<int, ProPeakArenaCharacterSeasonInfo> charInfo in p1.CharInfos)
			{
				peakArenaPlayerSeasonInfo.CharInfos.Add(charInfo.Key, _0024HDB(charInfo.Value));
			}
		}
		if (p1.MapInfos != null)
		{
			peakArenaPlayerSeasonInfo.MapInfos = new Dictionary<int, PeakArenaBattleMapInfo>();
			foreach (KeyValuePair<int, ProPeakArenaBattleMapInfo> mapInfo in p1.MapInfos)
			{
				peakArenaPlayerSeasonInfo.MapInfos.Add(mapInfo.Key, _0024IDB(mapInfo.Value));
			}
		}
		peakArenaPlayerSeasonInfo.SeasonId = p1.SeasonId;
		peakArenaPlayerSeasonInfo.Grade = p1.Grade;
		peakArenaPlayerSeasonInfo.Score = p1.Score;
		peakArenaPlayerSeasonInfo.Wins = p1.Wins;
		peakArenaPlayerSeasonInfo.PlayOffRank = p1.PlayOffRank;
		peakArenaPlayerSeasonInfo.WinStreakMax = p1.WinStreakMax;
		peakArenaPlayerSeasonInfo.WinStreaks = p1.WinStreaks;
		peakArenaPlayerSeasonInfo.TotalBattles = p1.TotalBattles;
		return peakArenaPlayerSeasonInfo;
	}

	public static ProPeakArenaCharacterSeasonInfo _0024hDB(PeakArenaCharacterSeasonInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProPeakArenaCharacterSeasonInfo proPeakArenaCharacterSeasonInfo = new ProPeakArenaCharacterSeasonInfo();
		if (p1.StatisticDatas != null)
		{
			foreach (KeyValuePair<PACharStatisticSeasonSaveType, int> statisticData in p1.StatisticDatas)
			{
				proPeakArenaCharacterSeasonInfo.StatisticDatas.Add((int)statisticData.Key, statisticData.Value);
			}
		}
		proPeakArenaCharacterSeasonInfo.CharId = p1.CharId;
		return proPeakArenaCharacterSeasonInfo;
	}

	public static PeakArenaCharacterSeasonInfo _0024HDB(ProPeakArenaCharacterSeasonInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		PeakArenaCharacterSeasonInfo peakArenaCharacterSeasonInfo = new PeakArenaCharacterSeasonInfo();
		if (p1.StatisticDatas != null)
		{
			peakArenaCharacterSeasonInfo.StatisticDatas = new Dictionary<PACharStatisticSeasonSaveType, int>();
			foreach (KeyValuePair<int, int> statisticData in p1.StatisticDatas)
			{
				peakArenaCharacterSeasonInfo.StatisticDatas.Add((PACharStatisticSeasonSaveType)statisticData.Key, statisticData.Value);
			}
		}
		peakArenaCharacterSeasonInfo.CharId = p1.CharId;
		return peakArenaCharacterSeasonInfo;
	}

	public static ProPeakArenaBattleMapInfo _0024iDB(PeakArenaBattleMapInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProPeakArenaBattleMapInfo
		{
			MapId = p1.MapId,
			BattleNum = p1.BattleNum,
			WinNum = p1.WinNum
		};
	}

	public static PeakArenaBattleMapInfo _0024IDB(ProPeakArenaBattleMapInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new PeakArenaBattleMapInfo
		{
			MapId = p1.MapId,
			BattleNum = p1.BattleNum,
			WinNum = p1.WinNum
		};
	}

	public static ProPeakArenaCharacterTotalInfo _0024jDB(PeakArenaCharacterTotalInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProPeakArenaCharacterTotalInfo proPeakArenaCharacterTotalInfo = new ProPeakArenaCharacterTotalInfo();
		if (p1.EliteStatisticDatas != null)
		{
			foreach (KeyValuePair<PACharStatisticTotalSaveType, int> eliteStatisticData in p1.EliteStatisticDatas)
			{
				proPeakArenaCharacterTotalInfo.EliteStatisticDatas.Add((int)eliteStatisticData.Key, eliteStatisticData.Value);
			}
		}
		if (p1.EliteTaskRewards != null)
		{
			foreach (KeyValuePair<int, int> eliteTaskReward in p1.EliteTaskRewards)
			{
				proPeakArenaCharacterTotalInfo.EliteTaskRewards.Add(eliteTaskReward.Key, eliteTaskReward.Value);
			}
		}
		proPeakArenaCharacterTotalInfo.UnlockBloodTitleId = p1.UnlockBloodTitleId;
		proPeakArenaCharacterTotalInfo.CharId = p1.CharId;
		proPeakArenaCharacterTotalInfo.ElitePoints = p1.ElitePoints;
		return proPeakArenaCharacterTotalInfo;
	}

	public static PeakArenaCharacterTotalInfo _0024JDB(ProPeakArenaCharacterTotalInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		PeakArenaCharacterTotalInfo peakArenaCharacterTotalInfo = new PeakArenaCharacterTotalInfo();
		if (p1.EliteStatisticDatas != null)
		{
			foreach (KeyValuePair<int, int> eliteStatisticData in p1.EliteStatisticDatas)
			{
				peakArenaCharacterTotalInfo.EliteStatisticDatas.Add((PACharStatisticTotalSaveType)eliteStatisticData.Key, eliteStatisticData.Value);
			}
		}
		if (p1.EliteTaskRewards != null)
		{
			foreach (KeyValuePair<int, int> eliteTaskReward in p1.EliteTaskRewards)
			{
				peakArenaCharacterTotalInfo.EliteTaskRewards.set_Item(eliteTaskReward.Key, eliteTaskReward.Value);
			}
		}
		peakArenaCharacterTotalInfo.UnlockBloodTitleId = p1.UnlockBloodTitleId;
		peakArenaCharacterTotalInfo.CharId = p1.CharId;
		peakArenaCharacterTotalInfo.ElitePoints = p1.ElitePoints;
		return peakArenaCharacterTotalInfo;
	}

	public static ProPeakArenaAchieveInfo _0024kDB(PeakArenaAchieveInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProPeakArenaAchieveInfo proPeakArenaAchieveInfo = new ProPeakArenaAchieveInfo();
		if (p1.UnlockAchIds != null)
		{
			foreach (int unlockAchId in p1.UnlockAchIds)
			{
				proPeakArenaAchieveInfo.UnlockAchIds.Add(unlockAchId);
			}
		}
		if (p1.AchieveTagIds != null)
		{
			foreach (int achieveTagId in p1.AchieveTagIds)
			{
				proPeakArenaAchieveInfo.AchieveTagIds.Add(achieveTagId);
			}
		}
		if (p1.GradeDatInfos != null)
		{
			foreach (KeyValuePair<int, PeakArenaAchieveGradeDataInfo> gradeDatInfo in p1.GradeDatInfos)
			{
				proPeakArenaAchieveInfo.GradeDatInfos.Add(gradeDatInfo.Key, _0024lDB(gradeDatInfo.Value));
			}
		}
		return proPeakArenaAchieveInfo;
	}

	public static PeakArenaAchieveInfo _0024KDB(ProPeakArenaAchieveInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		PeakArenaAchieveInfo peakArenaAchieveInfo = new PeakArenaAchieveInfo();
		if (p1.UnlockAchIds != null)
		{
			foreach (int unlockAchId in p1.UnlockAchIds)
			{
				peakArenaAchieveInfo.UnlockAchIds.Add(unlockAchId);
			}
		}
		if (p1.AchieveTagIds != null)
		{
			foreach (int achieveTagId in p1.AchieveTagIds)
			{
				peakArenaAchieveInfo.AchieveTagIds.Add(achieveTagId);
			}
		}
		if (p1.GradeDatInfos != null)
		{
			foreach (KeyValuePair<int, ProPeakArenaAchieveGradeDataInfo> gradeDatInfo in p1.GradeDatInfos)
			{
				peakArenaAchieveInfo.GradeDatInfos.Add(gradeDatInfo.Key, _0024LDB(gradeDatInfo.Value));
			}
		}
		return peakArenaAchieveInfo;
	}

	public static ProPeakArenaAchieveGradeDataInfo _0024lDB(PeakArenaAchieveGradeDataInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProPeakArenaAchieveGradeDataInfo
		{
			Grade = p1.Grade,
			WinStreak = p1.WinStreak,
			WinStreakMax = p1.WinStreakMax,
			FailStreak = p1.FailStreak,
			FailStreakMax = p1.FailStreakMax
		};
	}

	public static PeakArenaAchieveGradeDataInfo _0024LDB(ProPeakArenaAchieveGradeDataInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new PeakArenaAchieveGradeDataInfo
		{
			Grade = p1.Grade,
			WinStreak = p1.WinStreak,
			WinStreakMax = p1.WinStreakMax,
			FailStreak = p1.FailStreak,
			FailStreakMax = p1.FailStreakMax
		};
	}

	public static ProPeakArenaMvpInfo _0024mDB(PeakArenaMvpInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProPeakArenaMvpInfo proPeakArenaMvpInfo = new ProPeakArenaMvpInfo();
		proPeakArenaMvpInfo.UserId = ((!string.IsNullOrEmpty(p1.UserId)) ? p1.UserId : string.Empty);
		proPeakArenaMvpInfo.MvpCharId = p1.MvpCharId;
		proPeakArenaMvpInfo.MvpSkinId = p1.MvpSkinId;
		proPeakArenaMvpInfo.MvpType = (int)p1.MvpType;
		proPeakArenaMvpInfo.MvpScore = p1.MvpScore;
		proPeakArenaMvpInfo.DamageRatio = p1.DamageRatio;
		proPeakArenaMvpInfo.DefendRatio = p1.DefendRatio;
		proPeakArenaMvpInfo.KillNum = p1.KillNum;
		proPeakArenaMvpInfo.Star = p1.Star;
		proPeakArenaMvpInfo.UserName = ((!string.IsNullOrEmpty(p1.UserName)) ? p1.UserName : string.Empty);
		proPeakArenaMvpInfo.HeadIcon = p1.HeadIcon;
		proPeakArenaMvpInfo.Level = p1.Level;
		proPeakArenaMvpInfo.Nameplate = p1.Nameplate;
		if (p1.KilledCharIds != null)
		{
			proPeakArenaMvpInfo.KilledCharIds.AddRange(p1.KilledCharIds);
		}
		if (p1.AchievementIds != null)
		{
			proPeakArenaMvpInfo.AchievementIds.AddRange(p1.AchievementIds);
		}
		return proPeakArenaMvpInfo;
	}

	public static PeakArenaMvpInfo _0024MDB(ProPeakArenaMvpInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new PeakArenaMvpInfo
		{
			UserId = p1.UserId,
			MvpCharId = p1.MvpCharId,
			MvpSkinId = p1.MvpSkinId,
			MvpType = (PeakArenaMvpType)p1.MvpType,
			MvpScore = p1.MvpScore,
			DamageRatio = p1.DamageRatio,
			DefendRatio = p1.DefendRatio,
			KillNum = p1.KillNum,
			Star = p1.Star,
			UserName = p1.UserName,
			HeadIcon = p1.HeadIcon,
			Level = p1.Level,
			Nameplate = p1.Nameplate,
			KilledCharIds = new List<int>(p1.KilledCharIds),
			AchievementIds = new List<int>(p1.AchievementIds)
		};
	}

	public static ProPeakArenaTeamCharInfo _0024nDB(PeakArenaTeamCharInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProPeakArenaTeamCharInfo
		{
			CharId = p1.CharId,
			SkinId = p1.SkinId,
			KillNum = p1.KillNum,
			SpecialTag = (int)p1.SpecialTag
		};
	}

	public static PeakArenaTeamCharInfo _0024NDB(ProPeakArenaTeamCharInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new PeakArenaTeamCharInfo
		{
			CharId = p1.CharId,
			SkinId = p1.SkinId,
			KillNum = p1.KillNum,
			SpecialTag = (PeakArenaSpecialTag)p1.SpecialTag
		};
	}

	public static ProPeakArenaSideCharInfo _0024oDB(PeakArenaSideCharInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProPeakArenaSideCharInfo
		{
			CharId = p1.CharId,
			SkinId = p1.SkinId,
			Level = p1.Level,
			Star = p1.Star,
			Damage = p1.Damage,
			Heal = p1.Heal,
			DefendDamage = p1.DefendDamage,
			KillNum = p1.KillNum
		};
	}

	public static PeakArenaSideCharInfo _0024ODB(ProPeakArenaSideCharInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new PeakArenaSideCharInfo
		{
			CharId = p1.CharId,
			SkinId = p1.SkinId,
			Level = p1.Level,
			Star = p1.Star,
			Damage = p1.Damage,
			Heal = p1.Heal,
			DefendDamage = p1.DefendDamage,
			KillNum = p1.KillNum
		};
	}

	public static ProPeakArenaSideDetailInfo _0024pDB(PeakArenaSideDetailInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProPeakArenaSideDetailInfo proPeakArenaSideDetailInfo = new ProPeakArenaSideDetailInfo();
		proPeakArenaSideDetailInfo.UserId = ((!string.IsNullOrEmpty(p1.UserId)) ? p1.UserId : string.Empty);
		proPeakArenaSideDetailInfo.UserName = ((!string.IsNullOrEmpty(p1.UserName)) ? p1.UserName : string.Empty);
		proPeakArenaSideDetailInfo.HeadIcon = p1.HeadIcon;
		proPeakArenaSideDetailInfo.Level = p1.Level;
		proPeakArenaSideDetailInfo.Nameplate = p1.Nameplate;
		if (p1.CharInfos != null)
		{
			foreach (PeakArenaSideCharInfo charInfo in p1.CharInfos)
			{
				proPeakArenaSideDetailInfo.CharInfos.Add(_0024oDB(charInfo));
			}
		}
		return proPeakArenaSideDetailInfo;
	}

	public static PeakArenaSideDetailInfo _0024PDB(ProPeakArenaSideDetailInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		PeakArenaSideDetailInfo peakArenaSideDetailInfo = new PeakArenaSideDetailInfo();
		peakArenaSideDetailInfo.UserId = p1.UserId;
		peakArenaSideDetailInfo.UserName = p1.UserName;
		peakArenaSideDetailInfo.HeadIcon = p1.HeadIcon;
		peakArenaSideDetailInfo.Level = p1.Level;
		peakArenaSideDetailInfo.Nameplate = p1.Nameplate;
		foreach (ProPeakArenaSideCharInfo charInfo in p1.CharInfos)
		{
			peakArenaSideDetailInfo.CharInfos.Add(_0024ODB(charInfo));
		}
		return peakArenaSideDetailInfo;
	}

	public static ProPeakArenaBattleDataInfo _0024qDB(PeakArenaBattleDataInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProPeakArenaBattleDataInfo proPeakArenaBattleDataInfo = new ProPeakArenaBattleDataInfo();
		foreach (Dictionary<PeakArenaBattleCharStatisticType, int> charData in p1.CharDatas)
		{
			ProPeakArenaBattleDateItemInfo proPeakArenaBattleDateItemInfo = new ProPeakArenaBattleDateItemInfo();
			foreach (KeyValuePair<PeakArenaBattleCharStatisticType, int> item in charData)
			{
				proPeakArenaBattleDateItemInfo.Datas.Add((int)item.Key, item.Value);
			}
			proPeakArenaBattleDataInfo.CharDatas.Add(proPeakArenaBattleDateItemInfo);
		}
		proPeakArenaBattleDataInfo.ReportId = p1.ReportId;
		proPeakArenaBattleDataInfo.SeasonId = p1.SeasonId;
		proPeakArenaBattleDataInfo.IsWin = p1.IsWin;
		proPeakArenaBattleDataInfo.IsPlayOff = p1.IsPlayOff;
		proPeakArenaBattleDataInfo.MapId = p1.MapId;
		proPeakArenaBattleDataInfo.OldGrade = p1.OldGrade;
		proPeakArenaBattleDataInfo.TurnRound = p1.TurnRound;
		proPeakArenaBattleDataInfo.AliveChars = p1.AliveChars;
		if (p1.ArenaInfo != null)
		{
			proPeakArenaBattleDataInfo.ArenaInfo = _0024zaB(p1.ArenaInfo);
		}
		if (p1.MvpInfo != null)
		{
			proPeakArenaBattleDataInfo.MvpInfo = _0024mDB(p1.MvpInfo);
		}
		if (p1.TeamCharInfos != null)
		{
			foreach (PeakArenaTeamCharInfo teamCharInfo in p1.TeamCharInfos)
			{
				proPeakArenaBattleDataInfo.TeamCharInfos.Add(_0024nDB(teamCharInfo));
			}
		}
		if (p1.SideDetailInfos != null)
		{
			foreach (PeakArenaSideDetailInfo sideDetailInfo in p1.SideDetailInfos)
			{
				proPeakArenaBattleDataInfo.SideDetailInfos.Add(_0024pDB(sideDetailInfo));
			}
		}
		return proPeakArenaBattleDataInfo;
	}

	public static PeakArenaBattleDataInfo _0024QDB(ProPeakArenaBattleDataInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		PeakArenaBattleDataInfo peakArenaBattleDataInfo = new PeakArenaBattleDataInfo();
		foreach (ProPeakArenaBattleDateItemInfo charData in p1.CharDatas)
		{
			Dictionary<PeakArenaBattleCharStatisticType, int> dictionary = new Dictionary<PeakArenaBattleCharStatisticType, int>();
			foreach (KeyValuePair<int, int> data in charData.Datas)
			{
				dictionary.set_Item((PeakArenaBattleCharStatisticType)data.Key, data.Value);
			}
			peakArenaBattleDataInfo.CharDatas.Add(dictionary);
		}
		peakArenaBattleDataInfo.ReportId = p1.ReportId;
		peakArenaBattleDataInfo.SeasonId = p1.SeasonId;
		peakArenaBattleDataInfo.IsWin = p1.IsWin;
		peakArenaBattleDataInfo.IsPlayOff = p1.IsPlayOff;
		peakArenaBattleDataInfo.MapId = p1.MapId;
		peakArenaBattleDataInfo.OldGrade = p1.OldGrade;
		peakArenaBattleDataInfo.TurnRound = p1.TurnRound;
		peakArenaBattleDataInfo.AliveChars = p1.AliveChars;
		if (p1.ArenaInfo != null)
		{
			peakArenaBattleDataInfo.ArenaInfo = _0024ZaB(p1.ArenaInfo);
		}
		if (p1.MvpInfo != null)
		{
			peakArenaBattleDataInfo.MvpInfo = _0024MDB(p1.MvpInfo);
		}
		foreach (ProPeakArenaTeamCharInfo teamCharInfo in p1.TeamCharInfos)
		{
			peakArenaBattleDataInfo.TeamCharInfos.Add(_0024NDB(teamCharInfo));
		}
		foreach (ProPeakArenaSideDetailInfo sideDetailInfo in p1.SideDetailInfos)
		{
			peakArenaBattleDataInfo.SideDetailInfos.Add(_0024PDB(sideDetailInfo));
		}
		return peakArenaBattleDataInfo;
	}

	public static NoviceSpeedBuffInfo _0024rDB(ProNoviceSpeedBuffInfo p1)
	{
		return new NoviceSpeedBuffInfo
		{
			SrcActivityId = p1.SrcActivityId,
			StartTime = new DateTime(p1.StartTime),
			EndTime = new DateTime(p1.EndTime)
		};
	}

	public static ProNoviceSpeedBuffInfo _0024RDB(NoviceSpeedBuffInfo p1)
	{
		return new ProNoviceSpeedBuffInfo
		{
			SrcActivityId = p1.SrcActivityId,
			StartTime = p1.StartTime.Ticks,
			EndTime = p1.EndTime.Ticks
		};
	}

	public static NoviceSpeedInfo _0024sDB(ProNoviceSpeedInfo p1)
	{
		NoviceSpeedInfo noviceSpeedInfo = new NoviceSpeedInfo();
		if (p1.CurrBuffInfo != null)
		{
			noviceSpeedInfo.CurrBuffInfo = _0024rDB(p1.CurrBuffInfo);
		}
		noviceSpeedInfo.HistoryBuffIds.AddRange(p1.HistoryBuffIds);
		return noviceSpeedInfo;
	}

	public static ProNoviceSpeedInfo _0024SDB(NoviceSpeedInfo p1)
	{
		ProNoviceSpeedInfo proNoviceSpeedInfo = new ProNoviceSpeedInfo();
		if (p1.CurrBuffInfo != null)
		{
			proNoviceSpeedInfo.CurrBuffInfo = _0024RDB(p1.CurrBuffInfo);
		}
		proNoviceSpeedInfo.HistoryBuffIds.AddRange(p1.HistoryBuffIds);
		return proNoviceSpeedInfo;
	}

	public static ProPlayerRedPointInfo _0024tDB(PlayerBasicRedPointInfo p1)
	{
		ProPlayerRedPointInfo proPlayerRedPointInfo = new ProPlayerRedPointInfo();
		proPlayerRedPointInfo.Inited = false;
		if (p1 == null)
		{
			return proPlayerRedPointInfo;
		}
		proPlayerRedPointInfo.Inited = p1.Inited;
		proPlayerRedPointInfo.RedPoints.AddRange(p1.RedPoints);
		return proPlayerRedPointInfo;
	}

	public static PlayerBasicRedPointInfo _0024TDB(ProPlayerRedPointInfo p1)
	{
		PlayerBasicRedPointInfo playerBasicRedPointInfo = new PlayerBasicRedPointInfo();
		if (p1 == null)
		{
			return playerBasicRedPointInfo;
		}
		playerBasicRedPointInfo.Inited = p1.Inited;
		foreach (int redPoint in p1.RedPoints)
		{
			playerBasicRedPointInfo.RedPoints.Add(redPoint);
		}
		return playerBasicRedPointInfo;
	}

	public static PlayerBasicInfo _0024uDB(ProPlayerBasicInfo p1)
	{
		PlayerBasicInfo p2 = new PlayerBasicInfo();
		_0024UDB(p1, ref p2);
		return p2;
	}

	public static void _0024UDB(ProPlayerBasicInfo p1, ref PlayerBasicInfo p2)
	{
		p2.UserId = p1.UserId;
		p2.PlayerName = p1.PlayerName;
		p2.BanNameChangeEndTime = new DateTime(p1.BanNameChangeEndTime);
		p2.Gender = p1.Gender;
		p2.Level = p1.PlayerLevel;
		p2.Exp = p1.Exp;
		p2.UnLockedHeadFrameIds.AddRange(p1.UnlockedHeadFrameIds);
		p2.HeadIcon = p1.HeadIcon;
		p2.HeadBattleShow = p1.HeadBattleShow;
		p2.UnlockedHeadIconIds.AddRange(p1.UnlockedHeadIconIds);
		p2.Energy = p1.Energy;
		p2.BoxEnergy = p1.BoxEnergy;
		p2.GuideCompleteFlag.Bits.Clear();
		p2.GuideCompleteFlag.Bits.AddRange(p1.GuideCompleteFlags);
		p2.BuyEnergyTimesDaily = p1.BuyEnergyTimesDaily;
		p2.EnergyFlushTime = new DateTime(p1.EnergyFlushTime);
		p2.BoxEnergyFlush = p1.BoxEnergyFlush;
		p2.BoxEnergyInit = p1.BoxEnergyInit;
		for (int i = 0; i < p1.Currencies.Count; i += 2)
		{
			p2.Currencies.Add((CurrencyType)p1.Currencies.get_Item(i), p1.Currencies.get_Item(i + 1));
		}
		p2.CreateTime = new DateTime(p1.CreateTime);
		p2.LogoutTime = new DateTime(p1.LogoutTime);
		p2.BackFlowTime = new DateTime(p1.BackFlowTime);
		p2.HasGuideChangeName = p1.HasGuideChangeName;
		p2.FuncOpenFlag.Bits.Clear();
		p2.FuncOpenFlag.Bits.AddRange(p1.FuncOpenFlags);
		p2.UnLockedPetIds.AddRange(p1.UnlockedPetIds);
		p2.PetId = p1.PetId;
		p2.RechargeRMBCount = p1.RechargeRMBCount;
		p2.ArenaBattleInvitationFlag = p1.ArenaBattleInvitationFlag;
		p2.UnlockedTitles.AddRange(p1.UnlockedTitleIds);
		if (p1.TimeoutTitleIds != null)
		{
			foreach (int timeoutTitleId in p1.TimeoutTitleIds)
			{
				p2.TimeoutTitles.Add(timeoutTitleId);
			}
		}
		p2.EquipedBadges.Clear();
		for (int j = 0; j < p1.EquipBadgeIds.Count && j < p1.EquipBadgeGainDateTimes.Count; j++)
		{
			p2.EquipedBadges.Add(new KeyValuePair<int, DateTime>(p1.EquipBadgeIds.get_Item(j), new DateTime(p1.EquipBadgeGainDateTimes.get_Item(j))));
		}
		foreach (KeyValuePair<int, int> item in p1.UnlockTrophyRarityAndCount)
		{
			p2.UnlockedTrophiesRarityAndCount.get_Item((Rarity)item.Key) += item.Value;
		}
		foreach (KeyValuePair<int, long> item2 in p1.UnlockedBadgeAndDateTime)
		{
			p2.UnlockedBadgeAndTime.Add(item2.Key, new DateTime(item2.Value));
		}
		for (int k = 0; k < p1.DailyGotLimitCurrencies.Count; k += 2)
		{
			p2.DailyGotLimitCurrencies.set_Item((CurrencyType)p1.DailyGotLimitCurrencies.get_Item(k), p1.DailyGotLimitCurrencies.get_Item(k + 1));
		}
		for (int l = 0; l < p1.WeeklyGotLimitCurrencies.Count; l += 2)
		{
			p2.WeeklyGotLimitCurrencies.set_Item((CurrencyType)p1.WeeklyGotLimitCurrencies.get_Item(l), p1.WeeklyGotLimitCurrencies.get_Item(l + 1));
		}
		p2.ServerCreateTime = new DateTime(p1.ServerCreateTime);
		if (p1.NoviceSpeedInfo != null)
		{
			p2.NoviceSpeedInfo = _0024sDB(p1.NoviceSpeedInfo);
		}
		p2.PeakArenaFlag.Bits.Clear();
		p2.PeakArenaFlag.Bits.AddRange(p1.PeakArenaFlag);
		p2.EquipTitleId = p1.EquipTitleId;
		p2.VoucherNum = p1.VoucherNum;
		if (p1.RetrievalInfo != null)
		{
			p2.RetrievalInfo.TriggerTime = new DateTime(p1.RetrievalInfo.TriggerTime);
			p2.RetrievalInfo.LostDayCount = p1.RetrievalInfo.LostDayCount;
			p2.RetrievalInfo.CommonRetrieval = p1.RetrievalInfo.CommonRetrieval;
			p2.RetrievalInfo.PaidRetrieval = p1.RetrievalInfo.PaidRetrieval;
		}
		if (p1.CharacterShowSwitchStates == null)
		{
			return;
		}
		foreach (ProInt2BoolPair characterShowSwitchState in p1.CharacterShowSwitchStates)
		{
			p2.CharacterShowSwitchStates.set_Item((CharacterShowSwitchType)characterShowSwitchState.Key, characterShowSwitchState.Value);
		}
	}

	public static ProPlayerBasicInfo _0024vDB(PlayerBasicInfo p1)
	{
		ProPlayerBasicInfo proPlayerBasicInfo = new ProPlayerBasicInfo();
		proPlayerBasicInfo.UserId = p1.UserId;
		proPlayerBasicInfo.PlayerName = p1.PlayerName;
		proPlayerBasicInfo.BanNameChangeEndTime = p1.BanNameChangeEndTime.Ticks;
		proPlayerBasicInfo.Gender = p1.Gender;
		proPlayerBasicInfo.PlayerLevel = p1.Level;
		proPlayerBasicInfo.Exp = p1.Exp;
		proPlayerBasicInfo.UnlockedHeadFrameIds.AddRange(p1.UnLockedHeadFrameIds);
		proPlayerBasicInfo.UnlockedHeadIconIds.AddRange(p1.UnlockedHeadIconIds);
		proPlayerBasicInfo.HeadIcon = p1.HeadIcon;
		proPlayerBasicInfo.HeadBattleShow = p1.HeadBattleShow;
		proPlayerBasicInfo.Energy = p1.Energy;
		proPlayerBasicInfo.BoxEnergy = p1.BoxEnergy;
		proPlayerBasicInfo.BuyEnergyTimesDaily = p1.BuyEnergyTimesDaily;
		proPlayerBasicInfo.EnergyFlushTime = p1.EnergyFlushTime.Ticks;
		proPlayerBasicInfo.BoxEnergyFlush = p1.BoxEnergyFlush;
		proPlayerBasicInfo.BoxEnergyInit = p1.BoxEnergyInit;
		proPlayerBasicInfo.GuideCompleteFlags.AddRange(p1.GuideCompleteFlag.Bits);
		proPlayerBasicInfo.UnlockedTitleIds.AddRange(p1.UnlockedTitles);
		proPlayerBasicInfo.TimeoutTitleIds.AddRange(p1.TimeoutTitles);
		foreach (KeyValuePair<int, DateTime> item in p1.UnlockedBadgeAndTime)
		{
			proPlayerBasicInfo.UnlockedBadgeAndDateTime.Add(item.Key, item.Value.Ticks);
		}
		foreach (KeyValuePair<int, DateTime> equipedBadge in p1.EquipedBadges)
		{
			proPlayerBasicInfo.EquipBadgeIds.Add(equipedBadge.Key);
			proPlayerBasicInfo.EquipBadgeGainDateTimes.Add(equipedBadge.Value.Ticks);
		}
		foreach (KeyValuePair<Rarity, int> item2 in p1.UnlockedTrophiesRarityAndCount)
		{
			proPlayerBasicInfo.UnlockTrophyRarityAndCount.Add((int)item2.Key, item2.Value);
		}
		foreach (KeyValuePair<CurrencyType, long> currency in p1.Currencies)
		{
			proPlayerBasicInfo.Currencies.Add((long)currency.Key);
			proPlayerBasicInfo.Currencies.Add(currency.Value);
		}
		proPlayerBasicInfo.CreateTime = p1.CreateTime.Ticks;
		proPlayerBasicInfo.LogoutTime = p1.LogoutTime.Ticks;
		proPlayerBasicInfo.BackFlowTime = p1.BackFlowTime.Ticks;
		proPlayerBasicInfo.HasGuideChangeName = p1.HasGuideChangeName;
		proPlayerBasicInfo.FuncOpenFlags.AddRange(p1.FuncOpenFlag.Bits);
		proPlayerBasicInfo.UnlockedPetIds.AddRange(p1.UnLockedPetIds);
		proPlayerBasicInfo.PetId = p1.PetId;
		proPlayerBasicInfo.RechargeRMBCount = p1.RechargeRMBCount;
		proPlayerBasicInfo.ArenaBattleInvitationFlag = p1.ArenaBattleInvitationFlag;
		foreach (KeyValuePair<CurrencyType, long> dailyGotLimitCurrency in p1.DailyGotLimitCurrencies)
		{
			proPlayerBasicInfo.DailyGotLimitCurrencies.Add((long)dailyGotLimitCurrency.Key);
			proPlayerBasicInfo.DailyGotLimitCurrencies.Add(dailyGotLimitCurrency.Value);
		}
		foreach (KeyValuePair<CurrencyType, long> weeklyGotLimitCurrency in p1.WeeklyGotLimitCurrencies)
		{
			proPlayerBasicInfo.WeeklyGotLimitCurrencies.Add((long)weeklyGotLimitCurrency.Key);
			proPlayerBasicInfo.WeeklyGotLimitCurrencies.Add(weeklyGotLimitCurrency.Value);
		}
		proPlayerBasicInfo.ServerCreateTime = p1.ServerCreateTime.Ticks;
		if (p1.NoviceSpeedInfo != null)
		{
			proPlayerBasicInfo.NoviceSpeedInfo = _0024SDB(p1.NoviceSpeedInfo);
		}
		proPlayerBasicInfo.PeakArenaFlag.AddRange(p1.PeakArenaFlag.Bits);
		proPlayerBasicInfo.EquipTitleId = p1.EquipTitleId;
		proPlayerBasicInfo.VoucherNum = p1.VoucherNum;
		proPlayerBasicInfo.RetrievalInfo = new ProPlayerLostRewardRetrievalInfo();
		proPlayerBasicInfo.RetrievalInfo.TriggerTime = p1.RetrievalInfo.TriggerTime.Ticks;
		proPlayerBasicInfo.RetrievalInfo.LostDayCount = p1.RetrievalInfo.LostDayCount;
		proPlayerBasicInfo.RetrievalInfo.CommonRetrieval = p1.RetrievalInfo.CommonRetrieval;
		proPlayerBasicInfo.RetrievalInfo.PaidRetrieval = p1.RetrievalInfo.PaidRetrieval;
		foreach (KeyValuePair<CharacterShowSwitchType, bool> characterShowSwitchState in p1.CharacterShowSwitchStates)
		{
			proPlayerBasicInfo.CharacterShowSwitchStates.Add(new ProInt2BoolPair
			{
				Key = (int)characterShowSwitchState.Key,
				Value = characterShowSwitchState.Value
			});
		}
		return proPlayerBasicInfo;
	}

	public static DistrictPrestigeInfo _0024VDB(ProDistrictPrestigeInfo p1)
	{
		return new DistrictPrestigeInfo
		{
			m_districtType = (DistrictType)p1.DistrictType,
			m_exp = p1.Exp
		};
	}

	public static ProDistrictPrestigeInfo _0024wDB(DistrictPrestigeInfo p1)
	{
		return new ProDistrictPrestigeInfo
		{
			Exp = p1.m_exp,
			DistrictType = (int)p1.m_districtType
		};
	}

	public static ProgressRewardInfo _0024WDB(ProProgressRewardInfo p1)
	{
		ProgressRewardInfo progressRewardInfo = new ProgressRewardInfo();
		progressRewardInfo.Id = p1.Id;
		progressRewardInfo.ReceivedProgressList.AddRange(p1.ReceivedProgressList);
		return progressRewardInfo;
	}

	public static ProProgressRewardInfo _0024xDB(ProgressRewardInfo p1)
	{
		ProProgressRewardInfo proProgressRewardInfo = new ProProgressRewardInfo();
		proProgressRewardInfo.Id = p1.Id;
		proProgressRewardInfo.ReceivedProgressList.AddRange(p1.ReceivedProgressList);
		return proProgressRewardInfo;
	}

	public static ProMachinePrizePool _0024XDB(PinBallPrizePool p1)
	{
		ProMachinePrizePool proMachinePrizePool = new ProMachinePrizePool
		{
			Id = p1.Id
		};
		proMachinePrizePool.AlreadyGetGrandPrizeIdAndCount.Add(p1.AlreadyGetGrandPrizeIdAndCount);
		proMachinePrizePool.AlreadyGetNormalPrizeIdAndCount.Add(p1.AlreadyGetNormalPrizeIdAndCount);
		foreach (PrizeRecord prizeRecord in p1.PrizeRecords)
		{
			proMachinePrizePool.PrizeRecords.Add(new ProPrizeRecord
			{
				Id = prizeRecord.Id,
				GetTime = prizeRecord.GetTime.Ticks
			});
		}
		return proMachinePrizePool;
	}

	public static ProPinBallMachine _0024yDB(PinBallSlotMachine p1)
	{
		ProPinBallMachine pb = new ProPinBallMachine
		{
			Id = p1.MachineId,
			AffiliatedActivityId = p1.AffiliatedActivityId
		};
		p1.PinBallPrizePools.ForEach((PinBallPrizePool p2) =>
		{
			pb.PrizePools.Add(_0024XDB(p2));
		});
		return pb;
	}

	public static ProRaffle _0024YDB(Raffle p1)
	{
		ProRaffle pb = new ProRaffle();
		p1.PinBallSlotMachines.ForEach((PinBallSlotMachine p2) =>
		{
			pb.PinBallMachines.Add(_0024yDB(p2));
		});
		return pb;
	}

	public static PinBallPrizePool _0024zDB(ProMachinePrizePool p1)
	{
		List<PrizeRecord> list = new List<PrizeRecord>();
		foreach (ProPrizeRecord prizeRecord in p1.PrizeRecords)
		{
			list.Add(new PrizeRecord
			{
				Id = prizeRecord.Id,
				GetTime = new DateTime(prizeRecord.GetTime)
			});
		}
		return new PinBallPrizePool(p1.Id, p1.AlreadyGetNormalPrizeIdAndCount, p1.AlreadyGetGrandPrizeIdAndCount, list);
	}

	public static PinBallSlotMachine _0024ZDB(ProPinBallMachine p1)
	{
		List<PinBallPrizePool> prizePools = new List<PinBallPrizePool>();
		p1.PrizePools.ForEach((ProMachinePrizePool p2) =>
		{
			prizePools.Add(_0024zDB(p2));
		});
		return new PinBallSlotMachine(p1.Id, p1.AffiliatedActivityId, prizePools);
	}

	public static Raffle _0024aeB(ProRaffle p1)
	{
		List<PinBallSlotMachine> machines = new List<PinBallSlotMachine>();
		p1.PinBallMachines.ForEach((ProPinBallMachine p2) =>
		{
			machines.Add(_0024ZDB(p2));
		});
		return new Raffle(machines);
	}

	public static ProRandomStore _0024AeB(RandomStore p1)
	{
		ProRandomStore proRandomStore = new ProRandomStore
		{
			StoreId = p1.Id,
			NextRefreshTime = p1.NextRefreshTime.Ticks,
			ManualRefreshNums = p1.ManualRefreshNums
		};
		foreach (RandomStoreItem item in p1.Items)
		{
			proRandomStore.Items.Add(_0024CeB(item));
		}
		return proRandomStore;
	}

	public static List<ProRandomStore> _0024beB(List<RandomStore> p1)
	{
		List<ProRandomStore> list = new List<ProRandomStore>();
		foreach (RandomStore item in p1)
		{
			list.Add(_0024AeB(item));
		}
		return list;
	}

	public static RandomStore _0024BeB(ProRandomStore p1)
	{
		RandomStore randomStore = new RandomStore
		{
			Id = p1.StoreId,
			NextRefreshTime = new DateTime(p1.NextRefreshTime),
			ManualRefreshNums = p1.ManualRefreshNums
		};
		foreach (ProRandomStoreItem item in p1.Items)
		{
			RandomStoreItem randomStoreItem = _0024deB(item);
			if (randomStoreItem != null)
			{
				randomStore.Items.Add(randomStoreItem);
			}
		}
		return randomStore;
	}

	public static List<RandomStore> _0024ceB(List<ProRandomStore> p1)
	{
		List<RandomStore> list = new List<RandomStore>();
		foreach (ProRandomStore item in p1)
		{
			list.Add(_0024BeB(item));
		}
		return list;
	}

	public static ProRandomStoreItem _0024CeB(RandomStoreItem p1)
	{
		return new ProRandomStoreItem
		{
			Id = p1.Id,
			Bought = p1.Bought
		};
	}

	public static RandomStoreItem _0024deB(ProRandomStoreItem p1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataRandomStoreItemInfo(p1.Id) != null)
		{
			return new RandomStoreItem
			{
				Id = p1.Id,
				Bought = p1.Bought
			};
		}
		return null;
	}

	public static ProRankingListInfo _0024DeB(RankingListInfo p1)
	{
		ProRankingListInfo proRankingListInfo = new ProRankingListInfo
		{
			RankingListType = (int)p1.RankingListType,
			Score = p1.Score,
			CurrRank = p1.CurrRank,
			LastRank = p1.LastRank,
			P1 = p1.P1,
			RankCount = p1.RankCount
		};
		if (p1.PlayerList != null)
		{
			foreach (RankingListPlayerInfo player in p1.PlayerList)
			{
				proRankingListInfo.PlayerList.Add(_0024eeB(player));
			}
		}
		if (p1.GuildList != null)
		{
			foreach (GuildSimpleInfo guild in p1.GuildList)
			{
				proRankingListInfo.GuildList.Add(_0024geB(guild));
			}
		}
		return proRankingListInfo;
	}

	private static ProRankingListPlayerInfo _0024eeB(RankingListPlayerInfo p1)
	{
		return new ProRankingListPlayerInfo
		{
			UserSummary = _0024VaB(p1.UserSummary),
			Score = p1.Score
		};
	}

	public static RankingListInfo _0024EeB(ProRankingListInfo p1)
	{
		RankingListInfo rankingListInfo = new RankingListInfo
		{
			RankingListType = (RankingListType)p1.RankingListType,
			Score = p1.Score,
			CurrRank = p1.CurrRank,
			LastRank = p1.LastRank,
			P1 = p1.P1,
			PlayerList = new List<RankingListPlayerInfo>(),
			GuildList = new List<GuildSimpleInfo>(),
			RankCount = p1.RankCount
		};
		foreach (ProRankingListPlayerInfo player in p1.PlayerList)
		{
			rankingListInfo.PlayerList.Add(_0024feB(player));
		}
		foreach (ProGuildSimpleInfo guild in p1.GuildList)
		{
			rankingListInfo.GuildList.Add(_0024FeB(guild));
		}
		return rankingListInfo;
	}

	private static RankingListPlayerInfo _0024feB(ProRankingListPlayerInfo p1)
	{
		return new RankingListPlayerInfo
		{
			UserSummary = _0024waB(p1.UserSummary),
			Score = p1.Score
		};
	}

	public static GuildSimpleInfo _0024FeB(ProGuildSimpleInfo p1)
	{
		return new GuildSimpleInfo
		{
			GuildId = p1.GuildId,
			GuildName = p1.GuildName,
			Fight = p1.Fight,
			Chairman = _0024waB(p1.Chairman)
		};
	}

	public static ProGuildSimpleInfo _0024geB(GuildSimpleInfo p1)
	{
		return new ProGuildSimpleInfo
		{
			GuildId = p1.GuildId,
			GuildName = p1.GuildName,
			Fight = p1.Fight,
			Chairman = _0024VaB(p1.Chairman)
		};
	}

	public static ProRedPointCharSetUpInfo _0024GeB(RedPointCharSetUpInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProRedPointCharSetUpInfo proRedPointCharSetUpInfo = new ProRedPointCharSetUpInfo();
		proRedPointCharSetUpInfo.CloseAllCharsRedPoint = p1.CloseAllCharsRedPoint;
		if (p1.SpecialCharsRedPoint != null)
		{
			foreach (KeyValuePair<int, bool> item in p1.SpecialCharsRedPoint)
			{
				proRedPointCharSetUpInfo.SpecialCharsRedPoint.Add(item.Key, item.Value);
			}
		}
		if (p1.CharSetupInfo != null)
		{
			foreach (KeyValuePair<int, Dictionary<int, bool>> item2 in p1.CharSetupInfo)
			{
				ProInt2BoolInternalMap proInt2BoolInternalMap = new ProInt2BoolInternalMap();
				foreach (KeyValuePair<int, bool> item3 in item2.Value)
				{
					proInt2BoolInternalMap.Values.set_Item(item3.Key, item3.Value);
				}
				proRedPointCharSetUpInfo.CharSetupInfo.Add(item2.Key, proInt2BoolInternalMap);
			}
		}
		return proRedPointCharSetUpInfo;
	}

	public static RedPointCharSetUpInfo _0024heB(ProRedPointCharSetUpInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		RedPointCharSetUpInfo redPointCharSetUpInfo = new RedPointCharSetUpInfo();
		redPointCharSetUpInfo.CloseAllCharsRedPoint = p1.CloseAllCharsRedPoint;
		if (p1.SpecialCharsRedPoint != null)
		{
			foreach (KeyValuePair<int, bool> item in p1.SpecialCharsRedPoint)
			{
				redPointCharSetUpInfo.SpecialCharsRedPoint.Add(item.Key, item.Value);
			}
		}
		if (p1.CharSetupInfo != null)
		{
			foreach (KeyValuePair<int, ProInt2BoolInternalMap> item2 in p1.CharSetupInfo)
			{
				Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
				foreach (KeyValuePair<int, bool> value in item2.Value.Values)
				{
					dictionary.set_Item(value.Key, value.Value);
				}
				redPointCharSetUpInfo.CharSetupInfo.set_Item(item2.Key, dictionary);
			}
		}
		return redPointCharSetUpInfo;
	}

	public static ProRedPointSystemInfo _0024HeB(RedPointSystemInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProRedPointSystemInfo
		{
			CharsSetUpInfo = _0024GeB(p1.CharsSetUpInfo),
			CharSetupInited = p1.CharSetupInited
		};
	}

	public static RedPointSystemInfo _0024ieB(ProRedPointSystemInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new RedPointSystemInfo
		{
			CharsSetUpInfo = _0024heB(p1.CharsSetUpInfo),
			CharSetupInited = p1.CharSetupInited
		};
	}

	public static ProRelicBattleEntryInfo _0024IeB(RelicBattleEntryInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProRelicBattleEntryInfo proRelicBattleEntryInfo = new ProRelicBattleEntryInfo();
		proRelicBattleEntryInfo.Id = p1.Id;
		foreach (KeyValuePair<int, RelicBattleLevelInfo> levelInfo in p1.LevelInfos)
		{
			ProRelicBattleLevelInfo proRelicBattleLevelInfo = _0024JeB(levelInfo.Value);
			if (proRelicBattleLevelInfo != null)
			{
				proRelicBattleEntryInfo.LevelInfos.Add(proRelicBattleLevelInfo);
			}
		}
		foreach (KeyValuePair<int, int> item4 in p1.HisTotalDamage)
		{
			ProDictionary item = new ProDictionary
			{
				Key = item4.Key,
				Value = item4.Value
			};
			proRelicBattleEntryInfo.HisTotalDamage.Add(item);
		}
		proRelicBattleEntryInfo.HisTotalDamageRank = p1.HisTotalDamageRank;
		foreach (KeyValuePair<int, int> item5 in p1.HisDamage)
		{
			ProDictionary item2 = new ProDictionary
			{
				Key = item5.Key,
				Value = item5.Value
			};
			proRelicBattleEntryInfo.HisDamage.Add(item2);
		}
		proRelicBattleEntryInfo.HisDamageRank = p1.HisDamageRank;
		proRelicBattleEntryInfo.HisDamageRankCharId = p1.HisDamageRankCharId;
		foreach (KeyValuePair<int, int> item6 in p1.HisSkillDamage)
		{
			ProDictionary item3 = new ProDictionary
			{
				Key = item6.Key,
				Value = item6.Value
			};
			proRelicBattleEntryInfo.HisSkillDamage.Add(item3);
		}
		proRelicBattleEntryInfo.HisSkillRank = p1.HisSkillRank;
		proRelicBattleEntryInfo.HisSkillRankCharId = p1.HisSkillRankCharId;
		proRelicBattleEntryInfo.StartTime = p1.StartTime.Ticks;
		proRelicBattleEntryInfo.EndTime = p1.EndTime.Ticks;
		return proRelicBattleEntryInfo;
	}

	public static RelicBattleEntryInfo _0024jeB(ProRelicBattleEntryInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		RelicBattleEntryInfo relicBattleEntryInfo = new RelicBattleEntryInfo(p1.Id);
		foreach (ProRelicBattleLevelInfo levelInfo in p1.LevelInfos)
		{
			RelicBattleLevelInfo relicBattleLevelInfo = _0024keB(levelInfo);
			if (relicBattleLevelInfo != null)
			{
				relicBattleEntryInfo.LevelInfos.set_Item(relicBattleLevelInfo.LevelId, relicBattleLevelInfo);
			}
		}
		foreach (ProDictionary item in p1.HisTotalDamage)
		{
			relicBattleEntryInfo.HisTotalDamage.set_Item(item.Key, item.Value);
		}
		relicBattleEntryInfo.HisTotalDamageRank = p1.HisTotalDamageRank;
		foreach (ProDictionary item2 in p1.HisDamage)
		{
			relicBattleEntryInfo.HisDamage.set_Item(item2.Key, item2.Value);
		}
		relicBattleEntryInfo.HisDamageRank = p1.HisDamageRank;
		relicBattleEntryInfo.HisDamageRankCharId = p1.HisDamageRankCharId;
		foreach (ProDictionary item3 in p1.HisSkillDamage)
		{
			relicBattleEntryInfo.HisSkillDamage.set_Item(item3.Key, item3.Value);
		}
		relicBattleEntryInfo.HisSkillRank = p1.HisSkillRank;
		relicBattleEntryInfo.HisSkillRankCharId = p1.HisSkillRankCharId;
		relicBattleEntryInfo.StartTime = new DateTime(p1.StartTime);
		relicBattleEntryInfo.EndTime = new DateTime(p1.EndTime);
		return relicBattleEntryInfo;
	}

	public static ProRelicBattleLevelInfo _0024JeB(RelicBattleLevelInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProRelicBattleLevelInfo proRelicBattleLevelInfo = new ProRelicBattleLevelInfo();
		proRelicBattleLevelInfo.LevelId = p1.LevelId;
		proRelicBattleLevelInfo.FirstPass = p1.FirstPass;
		if (p1.BattleRecordInfo != null)
		{
			ProRelicBattleLevelRecordInfo proRelicBattleLevelRecordInfo = _0024KeB(p1.BattleRecordInfo);
			if (proRelicBattleLevelRecordInfo != null)
			{
				proRelicBattleLevelInfo.BattleRecordInfo = proRelicBattleLevelRecordInfo;
			}
		}
		return proRelicBattleLevelInfo;
	}

	public static RelicBattleLevelInfo _0024keB(ProRelicBattleLevelInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		RelicBattleLevelInfo relicBattleLevelInfo = new RelicBattleLevelInfo(p1.LevelId);
		relicBattleLevelInfo.FirstPass = p1.FirstPass;
		if (p1.BattleRecordInfo != null)
		{
			RelicBattleLevelRecordInfo relicBattleLevelRecordInfo = _0024leB(p1.BattleRecordInfo);
			if (relicBattleLevelRecordInfo != null)
			{
				relicBattleLevelInfo.BattleRecordInfo = relicBattleLevelRecordInfo;
			}
		}
		return relicBattleLevelInfo;
	}

	public static ProRelicBattleLevelRecordInfo _0024KeB(RelicBattleLevelRecordInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProRelicBattleLevelRecordInfo proRelicBattleLevelRecordInfo = new ProRelicBattleLevelRecordInfo();
		proRelicBattleLevelRecordInfo.LevelId = p1.LevelId;
		foreach (CharSimpleInfo charInfo in p1.CharInfos)
		{
			ProCharSimpleInfo proCharSimpleInfo = _0024Vyb(charInfo);
			if (proCharSimpleInfo != null)
			{
				proRelicBattleLevelRecordInfo.CharInfos.Add(proCharSimpleInfo);
			}
		}
		proRelicBattleLevelRecordInfo.RelicId = p1.RelicId;
		proRelicBattleLevelRecordInfo.RelicCharId = p1.RelicCharId;
		proRelicBattleLevelRecordInfo.Damage = p1.Damage;
		proRelicBattleLevelRecordInfo.SkillId = p1.SkillId;
		proRelicBattleLevelRecordInfo.SkillDamage = p1.SkillDamage;
		proRelicBattleLevelRecordInfo.CompleteAchIds.AddRange(p1.CompleteAchIds);
		return proRelicBattleLevelRecordInfo;
	}

	public static RelicBattleLevelRecordInfo _0024leB(ProRelicBattleLevelRecordInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		RelicBattleLevelRecordInfo relicBattleLevelRecordInfo = new RelicBattleLevelRecordInfo(p1.LevelId);
		foreach (ProCharSimpleInfo charInfo in p1.CharInfos)
		{
			CharSimpleInfo charSimpleInfo = _0024vyb(charInfo);
			if (charSimpleInfo != null)
			{
				relicBattleLevelRecordInfo.CharInfos.Add(charSimpleInfo);
			}
		}
		relicBattleLevelRecordInfo.RelicId = p1.RelicId;
		relicBattleLevelRecordInfo.RelicCharId = p1.RelicCharId;
		relicBattleLevelRecordInfo.Damage = p1.Damage;
		relicBattleLevelRecordInfo.SkillId = p1.SkillId;
		relicBattleLevelRecordInfo.SkillDamage = p1.SkillDamage;
		relicBattleLevelRecordInfo.CompleteAchIds.AddRange(p1.CompleteAchIds);
		return relicBattleLevelRecordInfo;
	}

	public static ProRelicBattleCompletedInfo _0024LeB(RelicBattleCompletedInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProRelicBattleCompletedInfo proRelicBattleCompletedInfo = new ProRelicBattleCompletedInfo();
		proRelicBattleCompletedInfo.EntryId = p1.EntryId;
		proRelicBattleCompletedInfo.UserId = p1.UserId;
		if (p1.RecordInfos != null)
		{
			foreach (RelicBattleLevelRecordInfo recordInfo in p1.RecordInfos)
			{
				ProRelicBattleLevelRecordInfo proRelicBattleLevelRecordInfo = _0024KeB(recordInfo);
				if (proRelicBattleLevelRecordInfo != null)
				{
					proRelicBattleCompletedInfo.RecordInfos.Add(proRelicBattleLevelRecordInfo);
				}
			}
		}
		return proRelicBattleCompletedInfo;
	}

	public static RelicBattleCompletedInfo _0024meB(ProRelicBattleCompletedInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		RelicBattleCompletedInfo relicBattleCompletedInfo = new RelicBattleCompletedInfo(p1.EntryId);
		relicBattleCompletedInfo.UserId = p1.UserId;
		if (p1.RecordInfos != null)
		{
			foreach (ProRelicBattleLevelRecordInfo recordInfo in p1.RecordInfos)
			{
				RelicBattleLevelRecordInfo relicBattleLevelRecordInfo = _0024leB(recordInfo);
				if (relicBattleLevelRecordInfo != null)
				{
					relicBattleCompletedInfo.RecordInfos.Add(relicBattleLevelRecordInfo);
				}
			}
		}
		return relicBattleCompletedInfo;
	}

	public static BattleRecordRelicExtraInfo _0024MeB(ProBattleRecordRelicExtraInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new BattleRecordRelicExtraInfo
		{
			m_entryId = p1.EntryId,
			m_levelId = p1.LevelId,
			m_relicId = p1.RelicId
		};
	}

	public static ProBattleRecordRelicExtraInfo _0024neB(BattleRecordRelicExtraInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProBattleRecordRelicExtraInfo
		{
			EntryId = p1.m_entryId,
			LevelId = p1.m_levelId,
			RelicId = p1.m_relicId
		};
	}

	public static RelicBattleEntryRankInfo _0024NeB(ProRelicBattleEntryRankInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new RelicBattleEntryRankInfo
		{
			EntryId = p1.EntryId,
			HisTotalDamageRank = p1.HisTotalDamageRank,
			HisDamageRank = p1.HisDamageRank,
			HisSkillRank = p1.HisSkillRank
		};
	}

	public static ProRelicBattleEntryRankInfo _0024oeB(RelicBattleEntryRankInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProRelicBattleEntryRankInfo
		{
			EntryId = p1.EntryId,
			HisTotalDamageRank = p1.HisTotalDamageRank,
			HisDamageRank = p1.HisDamageRank,
			HisSkillRank = p1.HisSkillRank
		};
	}

	public static ProMonthCard _0024OeB(MonthCard p1)
	{
		return new ProMonthCard
		{
			MonthCardId = p1.CardId,
			ExpiredTime = p1.ExpiredTime.Ticks
		};
	}

	public static MonthCard _0024peB(ProMonthCard p1)
	{
		return new MonthCard
		{
			CardId = p1.MonthCardId,
			ExpiredTime = new DateTime(p1.ExpiredTime)
		};
	}

	public static ProRiftReviewSectionInfo _0024PeB(RiftReviewSectionInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProRiftReviewSectionInfo proRiftReviewSectionInfo = new ProRiftReviewSectionInfo
		{
			SectionId = p1.m_sectionId
		};
		foreach (ItemInfo getReward in p1.m_getRewards)
		{
			proRiftReviewSectionInfo.GetRewards.Add(_0024AWb(getReward));
		}
		return proRiftReviewSectionInfo;
	}

	public static RiftReviewSectionInfo _0024qeB(ProRiftReviewSectionInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		RiftReviewSectionInfo riftReviewSectionInfo = new RiftReviewSectionInfo
		{
			m_sectionId = p1.SectionId
		};
		foreach (ProItemInfo getReward in p1.GetRewards)
		{
			riftReviewSectionInfo.m_getRewards.Add(_0024BWb(getReward));
		}
		return riftReviewSectionInfo;
	}

	public static List<ProRiftReviewSectionInfo> _0024QeB(IEnumerable<RiftReviewSectionInfo> p1)
	{
		List<ProRiftReviewSectionInfo> list = new List<ProRiftReviewSectionInfo>();
		foreach (RiftReviewSectionInfo item in p1)
		{
			list.Add(_0024PeB(item));
		}
		return list;
	}

	public static List<RiftReviewSectionInfo> _0024reB(IEnumerable<ProRiftReviewSectionInfo> p1)
	{
		List<RiftReviewSectionInfo> list = new List<RiftReviewSectionInfo>();
		foreach (ProRiftReviewSectionInfo item in p1)
		{
			list.Add(_0024qeB(item));
		}
		return list;
	}

	public static ProRiftReviewAchievementDialogueInfo _0024ReB(RiftReviewAchievementDialogueInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProRiftReviewAchievementDialogueInfo proRiftReviewAchievementDialogueInfo = new ProRiftReviewAchievementDialogueInfo();
		proRiftReviewAchievementDialogueInfo.RiftReviewInfoId = p1.m_riftReviewInfoId;
		proRiftReviewAchievementDialogueInfo.AchievementDialogueIds.AddRange(p1.m_achievementDialogueIds);
		return proRiftReviewAchievementDialogueInfo;
	}

	public static RiftReviewAchievementDialogueInfo _0024seB(ProRiftReviewAchievementDialogueInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		RiftReviewAchievementDialogueInfo riftReviewAchievementDialogueInfo = new RiftReviewAchievementDialogueInfo();
		riftReviewAchievementDialogueInfo.m_riftReviewInfoId = p1.RiftReviewInfoId;
		riftReviewAchievementDialogueInfo.m_achievementDialogueIds.AddRange(p1.AchievementDialogueIds);
		return riftReviewAchievementDialogueInfo;
	}

	public static List<ProRiftReviewAchievementDialogueInfo> _0024SeB(IEnumerable<RiftReviewAchievementDialogueInfo> p1)
	{
		List<ProRiftReviewAchievementDialogueInfo> list = new List<ProRiftReviewAchievementDialogueInfo>();
		foreach (RiftReviewAchievementDialogueInfo item in p1)
		{
			list.Add(_0024ReB(item));
		}
		return list;
	}

	public static List<RiftReviewAchievementDialogueInfo> _0024teB(IEnumerable<ProRiftReviewAchievementDialogueInfo> p1)
	{
		List<RiftReviewAchievementDialogueInfo> list = new List<RiftReviewAchievementDialogueInfo>();
		foreach (ProRiftReviewAchievementDialogueInfo item in p1)
		{
			list.Add(_0024seB(item));
		}
		return list;
	}

	public static ArrestWarrantInfo _0024TeB(ProArrestWarrantInfo p1)
	{
		ArrestWarrantInfo arrestWarrantInfo = new ArrestWarrantInfo();
		foreach (ProDictionary historyGold in p1.HistoryGolds)
		{
			arrestWarrantInfo.m_historyGoldNums.Add(historyGold.Key, historyGold.Value);
		}
		return arrestWarrantInfo;
	}

	public static ProArrestWarrantInfo _0024ueB(ArrestWarrantInfo p1)
	{
		ProArrestWarrantInfo proArrestWarrantInfo = new ProArrestWarrantInfo();
		foreach (KeyValuePair<int, int> historyGoldNum in p1.m_historyGoldNums)
		{
			proArrestWarrantInfo.HistoryGolds.Add(new ProDictionary
			{
				Key = historyGoldNum.Key,
				Value = historyGoldNum.Value
			});
		}
		return proArrestWarrantInfo;
	}

	public static SecretsDailyCopyInfo _0024UeB(ProSecretsDailyCopyInfo p1)
	{
		SecretsDailyCopyInfo secretsDailyCopyInfo = new SecretsDailyCopyInfo
		{
			m_copyType = (SecretsCopyType)p1.CopyType,
			m_dailyRewardTimes = p1.DailyCompletedTimes,
			m_dailyChallengeTimes = p1.DailyChallengeTimes,
			m_dailyRewardTimesNeverExpires = p1.DailyRewardTimesNeverExpires
		};
		foreach (int completedSection in p1.CompletedSections)
		{
			secretsDailyCopyInfo.m_completedSections.Add(completedSection);
		}
		if (p1.ArrestWarrantInfo != null)
		{
			secretsDailyCopyInfo.m_arrestWarrantInfo = _0024TeB(p1.ArrestWarrantInfo);
		}
		return secretsDailyCopyInfo;
	}

	public static ProSecretsDailyCopyInfo _0024veB(SecretsDailyCopyInfo p1)
	{
		ProSecretsDailyCopyInfo proSecretsDailyCopyInfo = new ProSecretsDailyCopyInfo
		{
			CopyType = (int)p1.m_copyType,
			DailyCompletedTimes = p1.m_dailyRewardTimes,
			DailyChallengeTimes = p1.m_dailyChallengeTimes,
			DailyRewardTimesNeverExpires = p1.m_dailyRewardTimesNeverExpires
		};
		foreach (int completedSection in p1.m_completedSections)
		{
			proSecretsDailyCopyInfo.CompletedSections.Add(completedSection);
		}
		if (p1.m_arrestWarrantInfo != null)
		{
			proSecretsDailyCopyInfo.ArrestWarrantInfo = _0024ueB(p1.m_arrestWarrantInfo);
		}
		return proSecretsDailyCopyInfo;
	}

	public static ProSelectedCardUnit _0024VeB(SelectedCardUnit p1)
	{
		ProSelectedCardUnit proSelectedCardUnit = new ProSelectedCardUnit();
		proSelectedCardUnit.PoolId = p1.m_cardPoolId;
		proSelectedCardUnit.Times = p1.m_times;
		proSelectedCardUnit.TenGuarantee = p1.m_isTenGuarantee;
		proSelectedCardUnit.SelectedGroupId = p1.m_selectedGroupId;
		proSelectedCardUnit.SelectCardItemsId = p1.m_selectedCardItemsId;
		foreach (KeyValuePair<int, int> groupId2Rate in p1.m_groupId2Rates)
		{
			proSelectedCardUnit.GroupId2Rates.Add(groupId2Rate.Key);
			proSelectedCardUnit.GroupId2Rates.Add(groupId2Rate.Value);
		}
		foreach (KeyValuePair<int, int> cardItemsId2Rate in p1.m_cardItemsId2Rates)
		{
			proSelectedCardUnit.CardItemsId2Rates.Add(cardItemsId2Rate.Key);
			proSelectedCardUnit.CardItemsId2Rates.Add(cardItemsId2Rate.Value);
		}
		return proSelectedCardUnit;
	}

	public static SelectedCardUnit _0024weB(ProSelectedCardUnit p1)
	{
		SelectedCardUnit selectedCardUnit = new SelectedCardUnit(p1.PoolId);
		selectedCardUnit.m_times = p1.Times;
		selectedCardUnit.m_isTenGuarantee = p1.TenGuarantee;
		selectedCardUnit.m_selectedGroupId = p1.SelectedGroupId;
		selectedCardUnit.m_selectedCardItemsId = p1.SelectCardItemsId;
		for (int i = 0; i < p1.GroupId2Rates.Count; i += 2)
		{
			selectedCardUnit.m_groupId2Rates.set_Item(p1.GroupId2Rates.get_Item(i), p1.GroupId2Rates.get_Item(i + 1));
		}
		for (int j = 0; j < p1.CardItemsId2Rates.Count; j += 2)
		{
			selectedCardUnit.m_cardItemsId2Rates.set_Item(p1.CardItemsId2Rates.get_Item(j), p1.CardItemsId2Rates.get_Item(j + 1));
		}
		return selectedCardUnit;
	}

	public static ProSelectedPoolStatistics _0024WeB(SelectedPoolStatistics p1)
	{
		ProSelectedPoolStatistics proSelectedPoolStatistics = new ProSelectedPoolStatistics();
		proSelectedPoolStatistics.PoolId = p1.m_poolId;
		proSelectedPoolStatistics.TotalTimes = p1.m_times;
		foreach (KeyValuePair<int, int> groupId2Time in p1.m_groupId2Times)
		{
			proSelectedPoolStatistics.GroupId2Times.Add(groupId2Time.Key);
			proSelectedPoolStatistics.GroupId2Times.Add(groupId2Time.Value);
		}
		foreach (KeyValuePair<int, int> cardItemsId2Time in p1.m_cardItemsId2Times)
		{
			proSelectedPoolStatistics.CardItemsId2Times.Add(cardItemsId2Time.Key);
			proSelectedPoolStatistics.CardItemsId2Times.Add(cardItemsId2Time.Value);
		}
		return proSelectedPoolStatistics;
	}

	public static SelectedPoolStatistics _0024xeB(ProSelectedPoolStatistics p1)
	{
		SelectedPoolStatistics selectedPoolStatistics = new SelectedPoolStatistics(p1.PoolId);
		selectedPoolStatistics.m_times = p1.TotalTimes;
		for (int i = 0; i < p1.GroupId2Times.Count; i += 2)
		{
			selectedPoolStatistics.m_groupId2Times.set_Item(p1.GroupId2Times.get_Item(i), p1.GroupId2Times.get_Item(i + 1));
		}
		for (int j = 0; j < p1.CardItemsId2Times.Count; j += 2)
		{
			selectedPoolStatistics.m_cardItemsId2Times.set_Item(p1.CardItemsId2Times.get_Item(j), p1.CardItemsId2Times.get_Item(j + 1));
		}
		return selectedPoolStatistics;
	}

	public static ProCardPoolInfo _0024XeB(CardPoolInfo p1)
	{
		ProCardPoolInfo proCardPoolInfo = new ProCardPoolInfo();
		proCardPoolInfo.PoolId = p1.Id;
		proCardPoolInfo.SingleSeletedTimes = p1.SingleSelectedTimes;
		proCardPoolInfo.TenSelectedTimes = p1.TenSelectedTimes;
		proCardPoolInfo.IsSummonRareCharacter = p1.IsSummonRareCharacter;
		proCardPoolInfo.NoExchangeSelectTimesInCurOpen = p1.NoExchangeSelectTimesInCurOpen;
		proCardPoolInfo.LastSelectTime = p1.LastSelectTime.Ticks;
		foreach (KeyValuePair<int, int> exchangeId2Time in p1.ExchangeId2Times)
		{
			proCardPoolInfo.ExchangeId2Times.Add(new ProDictionary
			{
				Key = exchangeId2Time.Key,
				Value = exchangeId2Time.Value
			});
		}
		proCardPoolInfo.CustomCardIds.AddRange(p1.CustomCardIds);
		proCardPoolInfo.CustomResetTimes = p1.CustomResetTimes;
		foreach (SelectCardExchangeInfo newExchangeTime in p1.NewExchangeTimes)
		{
			ProSelectCardExchangeInfo proSelectCardExchangeInfo = _0024BEB(newExchangeTime);
			if (proSelectCardExchangeInfo != null)
			{
				proCardPoolInfo.NewExchangeTimes.Add(proSelectCardExchangeInfo);
			}
		}
		return proCardPoolInfo;
	}

	public static CardPoolInfo _0024yeB(ProCardPoolInfo p1)
	{
		CardPoolInfo cardPoolInfo = new CardPoolInfo(p1.PoolId);
		cardPoolInfo.SingleSelectedTimes = p1.SingleSeletedTimes;
		cardPoolInfo.TenSelectedTimes = p1.TenSelectedTimes;
		cardPoolInfo.IsSummonRareCharacter = p1.IsSummonRareCharacter;
		cardPoolInfo.NoExchangeSelectTimesInCurOpen = p1.NoExchangeSelectTimesInCurOpen;
		cardPoolInfo.LastSelectTime = new DateTime(p1.LastSelectTime);
		foreach (ProDictionary exchangeId2Time in p1.ExchangeId2Times)
		{
			cardPoolInfo.ExchangeId2Times.set_Item(exchangeId2Time.Key, exchangeId2Time.Value);
		}
		cardPoolInfo.CustomCardIds.AddRange(p1.CustomCardIds);
		cardPoolInfo.CustomResetTimes = p1.CustomResetTimes;
		foreach (ProSelectCardExchangeInfo newExchangeTime in p1.NewExchangeTimes)
		{
			SelectCardExchangeInfo selectCardExchangeInfo = _0024cEB(newExchangeTime);
			if (selectCardExchangeInfo != null)
			{
				cardPoolInfo.NewExchangeTimes.Add(selectCardExchangeInfo);
			}
		}
		return cardPoolInfo;
	}

	public static CardGuaranteeTimesInfo _0024YeB(ProCardGuaranteeTimesInfo p1)
	{
		return new CardGuaranteeTimesInfo
		{
			GuaranteedId = p1.GuaranteeTimesId,
			GuaranteedTimes = p1.GuaranteedTimes,
			LoopTimes = p1.LoopTimes,
			CurSelectedTimes = p1.CurSelectedTimes
		};
	}

	public static ProCardGuaranteeTimesInfo _0024zeB(CardGuaranteeTimesInfo p1)
	{
		return new ProCardGuaranteeTimesInfo
		{
			GuaranteeTimesId = p1.GuaranteedId,
			GuaranteedTimes = p1.GuaranteedTimes,
			LoopTimes = p1.LoopTimes,
			CurSelectedTimes = p1.CurSelectedTimes
		};
	}

	public static SelectCardCostTypeResult _0024ZeB(ProSelectCardCostTypeResultInfo p1)
	{
		return new SelectCardCostTypeResult
		{
			CanSelect = p1.CanSelect,
			CostType = (SelectCardCostType)p1.CostType,
			GiftId = p1.GiftId,
			SpecialTicketId = p1.SpecialTicketId,
			LeftFreeTimes = p1.LeftFreeTimes
		};
	}

	public static ProSelectCardCostTypeResultInfo _0024aEB(SelectCardCostTypeResult p1)
	{
		return new ProSelectCardCostTypeResultInfo
		{
			CanSelect = p1.CanSelect,
			CostType = (int)p1.CostType,
			GiftId = p1.GiftId,
			SpecialTicketId = p1.SpecialTicketId,
			LeftFreeTimes = p1.LeftFreeTimes
		};
	}

	public static CondCardPoolUnlockInfo _0024AEB(ProCondCardPoolUnlockInfo p1)
	{
		if (p1 == null)
		{
			return new CondCardPoolUnlockInfo();
		}
		return new CondCardPoolUnlockInfo
		{
			StartTime = new DateTime(p1.StartTime),
			EndTime = new DateTime(p1.EndTime)
		};
	}

	public static ProCondCardPoolUnlockInfo _0024bEB(CondCardPoolUnlockInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProCondCardPoolUnlockInfo
		{
			StartTime = p1.StartTime.Ticks,
			EndTime = p1.EndTime.Ticks
		};
	}

	public static ProSelectCardExchangeInfo _0024BEB(SelectCardExchangeInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProSelectCardExchangeInfo
		{
			ExchangeId = p1.ExchangeId,
			FromId = p1.FromId,
			ToId = p1.ToId,
			Times = p1.Times
		};
	}

	public static SelectCardExchangeInfo _0024cEB(ProSelectCardExchangeInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new SelectCardExchangeInfo
		{
			ExchangeId = p1.ExchangeId,
			FromId = p1.FromId,
			ToId = p1.ToId,
			Times = p1.Times
		};
	}

	public static WishJewelrySelectResultInfo _0024CEB(ProWishJewelrySelectResultInfo p1, int p2, int p3, bool p4, int p5)
	{
		WishJewelrySelectResultInfo wishJewelrySelectResultInfo = new WishJewelrySelectResultInfo(p2, p3, p4, p5);
		if (p1 == null)
		{
			return wishJewelrySelectResultInfo;
		}
		wishJewelrySelectResultInfo.CurGuaranteedTimes = p1.CurGuaranteedTimes;
		wishJewelrySelectResultInfo.DoneGetTrackTimes = p1.DoneGetTrackTimes;
		wishJewelrySelectResultInfo.CurTrackSSRTimes = p1.CurTrackSSRTimes;
		wishJewelrySelectResultInfo.IncSelectedCoreItemIds.AddRange(p1.IncSelectedCoreItemIds);
		wishJewelrySelectResultInfo.IncSelectedTrackItemIds.AddRange(p1.IncSelectedTrackItemIds);
		wishJewelrySelectResultInfo.IncSelectedFillItemIds.AddRange(p1.IncSelectedFillItemIds);
		foreach (ProWishJewelrySelectRecordInfo incSelectedRecordInfo in p1.IncSelectedRecordInfos)
		{
			WishJewelrySelectRecordInfo wishJewelrySelectRecordInfo = _0024EEB(incSelectedRecordInfo);
			if (wishJewelrySelectRecordInfo != null)
			{
				wishJewelrySelectResultInfo.IncSelectedRecordInfos.Add(wishJewelrySelectRecordInfo);
			}
		}
		wishJewelrySelectResultInfo.IsClosed = p1.IsClosed;
		wishJewelrySelectResultInfo.LastSelectedTime = new DateTime(p1.LastSelectedTime);
		foreach (ProBagItemInfo getItem in p1.GetItems)
		{
			BagItem bagItem = _0024Ywb(getItem);
			if (bagItem != null)
			{
				wishJewelrySelectResultInfo.GetItems.Add(bagItem);
			}
		}
		return wishJewelrySelectResultInfo;
	}

	public static ProWishJewelrySelectResultInfo _0024dEB(WishJewelrySelectResultInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProWishJewelrySelectResultInfo proWishJewelrySelectResultInfo = new ProWishJewelrySelectResultInfo();
		proWishJewelrySelectResultInfo.CurGuaranteedTimes = p1.CurGuaranteedTimes;
		proWishJewelrySelectResultInfo.DoneGetTrackTimes = p1.DoneGetTrackTimes;
		proWishJewelrySelectResultInfo.CurTrackSSRTimes = p1.CurTrackSSRTimes;
		proWishJewelrySelectResultInfo.IncSelectedCoreItemIds.AddRange(p1.IncSelectedCoreItemIds);
		proWishJewelrySelectResultInfo.IncSelectedTrackItemIds.AddRange(p1.IncSelectedTrackItemIds);
		proWishJewelrySelectResultInfo.IncSelectedFillItemIds.AddRange(p1.IncSelectedFillItemIds);
		foreach (WishJewelrySelectRecordInfo incSelectedRecordInfo in p1.IncSelectedRecordInfos)
		{
			ProWishJewelrySelectRecordInfo proWishJewelrySelectRecordInfo = _0024fEB(incSelectedRecordInfo);
			if (proWishJewelrySelectRecordInfo != null)
			{
				proWishJewelrySelectResultInfo.IncSelectedRecordInfos.Add(proWishJewelrySelectRecordInfo);
			}
		}
		proWishJewelrySelectResultInfo.IsClosed = p1.IsClosed;
		proWishJewelrySelectResultInfo.LastSelectedTime = p1.LastSelectedTime.Ticks;
		foreach (BagItem getItem in p1.GetItems)
		{
			ProBagItemInfo proBagItemInfo = _0024zwb(getItem);
			if (proBagItemInfo != null)
			{
				proWishJewelrySelectResultInfo.GetItems.Add(proBagItemInfo);
			}
		}
		return proWishJewelrySelectResultInfo;
	}

	public static WishJewelryPoolInfo _0024DEB(ProWishJewelryPoolInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		WishJewelryPoolInfo wishJewelryPoolInfo = new WishJewelryPoolInfo(p1.Id);
		wishJewelryPoolInfo.SingleSelectedTimes = p1.SingleSelectedTimes;
		wishJewelryPoolInfo.FiveSelectedTimes = p1.FiveSelectedTimes;
		wishJewelryPoolInfo.CurGuaranteedTimes = p1.CurGuaranteedTimes;
		wishJewelryPoolInfo.DoneGetTrackTimes = p1.DoneGetTrackTimes;
		wishJewelryPoolInfo.CurTrackItemId = p1.CurTrackItemId;
		wishJewelryPoolInfo.CurTrackSSRTimes = p1.CurTrackSSRTimes;
		wishJewelryPoolInfo.SelectedCoreItemIds.AddRange(p1.SelectedCoreItemIds);
		wishJewelryPoolInfo.SelectedTrackItemIds.AddRange(p1.SelectedTrackItemIds);
		foreach (ProWishJewelrySelectRecordInfo selectedRecordInfo in p1.SelectedRecordInfos)
		{
			WishJewelrySelectRecordInfo wishJewelrySelectRecordInfo = _0024EEB(selectedRecordInfo);
			if (wishJewelrySelectRecordInfo != null)
			{
				wishJewelryPoolInfo.SelectedRecordInfos.Add(wishJewelrySelectRecordInfo);
			}
		}
		wishJewelryPoolInfo.LastSelectedTime = new DateTime(p1.LastSelectedTime);
		wishJewelryPoolInfo.IsClosed = wishJewelryPoolInfo.IsClosed;
		return wishJewelryPoolInfo;
	}

	public static ProWishJewelryPoolInfo _0024eEB(WishJewelryPoolInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProWishJewelryPoolInfo proWishJewelryPoolInfo = new ProWishJewelryPoolInfo();
		proWishJewelryPoolInfo.Id = p1.Id;
		proWishJewelryPoolInfo.SingleSelectedTimes = p1.SingleSelectedTimes;
		proWishJewelryPoolInfo.FiveSelectedTimes = p1.FiveSelectedTimes;
		proWishJewelryPoolInfo.CurGuaranteedTimes = p1.CurGuaranteedTimes;
		proWishJewelryPoolInfo.DoneGetTrackTimes = p1.DoneGetTrackTimes;
		proWishJewelryPoolInfo.CurTrackItemId = p1.CurTrackItemId;
		proWishJewelryPoolInfo.CurTrackSSRTimes = p1.CurTrackSSRTimes;
		if (p1.SelectedCoreItemIds != null)
		{
			proWishJewelryPoolInfo.SelectedCoreItemIds.AddRange(p1.SelectedCoreItemIds);
		}
		if (p1.SelectedTrackItemIds != null)
		{
			proWishJewelryPoolInfo.SelectedTrackItemIds.AddRange(p1.SelectedTrackItemIds);
		}
		if (p1.SelectedRecordInfos != null)
		{
			foreach (WishJewelrySelectRecordInfo selectedRecordInfo in p1.SelectedRecordInfos)
			{
				ProWishJewelrySelectRecordInfo proWishJewelrySelectRecordInfo = _0024fEB(selectedRecordInfo);
				if (proWishJewelrySelectRecordInfo != null)
				{
					proWishJewelryPoolInfo.SelectedRecordInfos.Add(proWishJewelrySelectRecordInfo);
				}
			}
		}
		proWishJewelryPoolInfo.LastSelectedTime = p1.LastSelectedTime.Ticks;
		proWishJewelryPoolInfo.IsClosed = p1.IsClosed;
		return proWishJewelryPoolInfo;
	}

	public static WishJewelrySelectRecordInfo _0024EEB(ProWishJewelrySelectRecordInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new WishJewelrySelectRecordInfo
		{
			WishJewelryItemId = p1.WishJewelryItemId,
			GroupId = p1.GroupId,
			SelectedTime = new DateTime(p1.SelectedTime)
		};
	}

	public static ProWishJewelrySelectRecordInfo _0024fEB(WishJewelrySelectRecordInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProWishJewelrySelectRecordInfo
		{
			WishJewelryItemId = p1.WishJewelryItemId,
			GroupId = p1.GroupId,
			SelectedTime = p1.SelectedTime.Ticks
		};
	}

	public static SBSectCustomizedActorInfo _0024FEB(ProSBSectCustomizedActorInfo p1)
	{
		SBSectCustomizedActorInfo sBSectCustomizedActorInfo = new SBSectCustomizedActorInfo();
		sBSectCustomizedActorInfo.Level = p1.Level;
		sBSectCustomizedActorInfo.Star = p1.Star;
		sBSectCustomizedActorInfo.WeaponLevel = p1.WeaponLevel;
		sBSectCustomizedActorInfo.WeaponGradeLevel = p1.WeaponGradeLevel;
		sBSectCustomizedActorInfo.InnerMainLevel = p1.InnerMainLevel;
		sBSectCustomizedActorInfo.InnerForcePoint = p1.InnerForcePoint;
		sBSectCustomizedActorInfo.EquipSectionLevel = p1.EquipSectionLevel;
		sBSectCustomizedActorInfo.StargazingLevel = p1.StargazingLevel;
		sBSectCustomizedActorInfo.DivineWeaponLevel = p1.DivineWeaponLevel;
		foreach (ProDictionary item in p1.DivineWeapon)
		{
			sBSectCustomizedActorInfo.DivineWeapon.Add((DivineWeaponEnhanceGroupType)item.Key, item.Value);
		}
		if (p1.StarCrystal.Count > 0)
		{
			for (int i = 0; i < p1.StarCrystal.Count && i < sBSectCustomizedActorInfo.StarCrystal.Length; i++)
			{
				sBSectCustomizedActorInfo.StarCrystal[i] = p1.StarCrystal.get_Item(i);
			}
		}
		foreach (ProDictionary item2 in p1.InnerForceRefined)
		{
			sBSectCustomizedActorInfo.InnerForceRefined.Add((PropertiesId)item2.Key, item2.Value);
		}
		if (p1.InnerArcaneSkills.Count > 0)
		{
			sBSectCustomizedActorInfo.InnerArcaneSkills.AddRange(p1.InnerArcaneSkills);
		}
		return sBSectCustomizedActorInfo;
	}

	public static ProSBSectCustomizedActorInfo _0024gEB(SBSectCustomizedActorInfo p1)
	{
		ProSBSectCustomizedActorInfo proSBSectCustomizedActorInfo = new ProSBSectCustomizedActorInfo();
		proSBSectCustomizedActorInfo.Level = p1.Level;
		proSBSectCustomizedActorInfo.Star = p1.Star;
		proSBSectCustomizedActorInfo.WeaponLevel = p1.WeaponLevel;
		proSBSectCustomizedActorInfo.WeaponGradeLevel = p1.WeaponGradeLevel;
		proSBSectCustomizedActorInfo.InnerMainLevel = p1.InnerMainLevel;
		proSBSectCustomizedActorInfo.InnerForcePoint = p1.InnerForcePoint;
		proSBSectCustomizedActorInfo.EquipSectionLevel = p1.EquipSectionLevel;
		proSBSectCustomizedActorInfo.StargazingLevel = p1.StargazingLevel;
		proSBSectCustomizedActorInfo.DivineWeaponLevel = p1.DivineWeaponLevel;
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, int> item in p1.DivineWeapon)
		{
			ProDictionary proDictionary = new ProDictionary();
			proDictionary.Key = (int)item.Key;
			proDictionary.Value = item.Value;
			proSBSectCustomizedActorInfo.DivineWeapon.Add(proDictionary);
		}
		proSBSectCustomizedActorInfo.StarCrystal.AddRange(p1.StarCrystal);
		foreach (KeyValuePair<PropertiesId, int> item2 in p1.InnerForceRefined)
		{
			ProDictionary proDictionary2 = new ProDictionary();
			proDictionary2.Key = (int)item2.Key;
			proDictionary2.Value = item2.Value;
			proSBSectCustomizedActorInfo.InnerForceRefined.Add(proDictionary2);
		}
		if (p1.InnerArcaneSkills.Count > 0)
		{
			proSBSectCustomizedActorInfo.InnerArcaneSkills.AddRange(p1.InnerArcaneSkills);
		}
		return proSBSectCustomizedActorInfo;
	}

	public static SBSectCharacterInfo _0024GEB(ProSBSectCharacterInfo p1)
	{
		SBSectCharacterInfo sBSectCharacterInfo = new SBSectCharacterInfo
		{
			CharId = p1.CharId
		};
		if (p1.SelectedActiveSkillIds.Count > 0)
		{
			sBSectCharacterInfo.SelectedActiveSkillIds.AddRange(p1.SelectedActiveSkillIds);
		}
		if (p1.SelectedPassiveSkillIds.Count > 0)
		{
			sBSectCharacterInfo.SelectedPassiveSkillIds.AddRange(p1.SelectedPassiveSkillIds);
		}
		for (int i = 0; i < sBSectCharacterInfo.SoulStoneInstanceIds.Length; i++)
		{
			if (i < p1.SoulStoneInstanceIds.Count)
			{
				sBSectCharacterInfo.SoulStoneInstanceIds[i] = p1.SoulStoneInstanceIds.get_Item(i);
			}
		}
		foreach (ProSBSectCharacterEquipInfo equipInfo in p1.EquipInfos)
		{
			sBSectCharacterInfo.EquipInfos.set_Item((CharacterEquipType)equipInfo.EquipType, equipInfo.ScrollInstanceId);
		}
		return sBSectCharacterInfo;
	}

	public static ProSBSectCharacterInfo _0024hEB(SBSectCharacterInfo p1)
	{
		ProSBSectCharacterInfo proSBSectCharacterInfo = new ProSBSectCharacterInfo();
		proSBSectCharacterInfo.CharId = p1.CharId;
		if (p1.SelectedActiveSkillIds.Count > 0)
		{
			proSBSectCharacterInfo.SelectedActiveSkillIds.AddRange(p1.SelectedActiveSkillIds);
		}
		if (p1.SelectedPassiveSkillIds.Count > 0)
		{
			proSBSectCharacterInfo.SelectedPassiveSkillIds.AddRange(p1.SelectedPassiveSkillIds);
		}
		proSBSectCharacterInfo.SoulStoneInstanceIds.AddRange(p1.SoulStoneInstanceIds);
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in p1.EquipInfos)
		{
			ProSBSectCharacterEquipInfo proSBSectCharacterEquipInfo = new ProSBSectCharacterEquipInfo();
			proSBSectCharacterEquipInfo.EquipType = (int)equipInfo.Key;
			proSBSectCharacterEquipInfo.ScrollInstanceId = equipInfo.Value;
			proSBSectCharacterInfo.EquipInfos.Add(proSBSectCharacterEquipInfo);
		}
		return proSBSectCharacterInfo;
	}

	public static ProSBSectSeasonInfo _0024HEB(SBSectSeasonInfo p1)
	{
		ProSBSectSeasonInfo proSBSectSeasonInfo = new ProSBSectSeasonInfo();
		proSBSectSeasonInfo.SeasonId = p1.SeasonId;
		proSBSectSeasonInfo.IsJoinSeason = p1.IsJoinSeason;
		_ = p1.JoinSeasonDate;
		proSBSectSeasonInfo.JoinSeasonDate = p1.JoinSeasonDate.Ticks;
		proSBSectSeasonInfo.CurChallengeNum = p1.CurChallengeNum;
		_ = p1.ChallengeRestoreDay;
		proSBSectSeasonInfo.ChallengeRestoreDay = p1.ChallengeRestoreDay.Ticks;
		proSBSectSeasonInfo.GiveUpChallengeNum = p1.GiveUpChallengeNum;
		_ = p1.ChallengeCoolDownEnd;
		proSBSectSeasonInfo.ChallengeCoolDownEnd = p1.ChallengeCoolDownEnd.Ticks;
		foreach (SBSectCityInfo value in p1.CityInfos.Values)
		{
			proSBSectSeasonInfo.CityInfos.Add(_0024jEB(value));
		}
		proSBSectSeasonInfo.HasGotDefenceReward = p1.HasGotDefenceReward;
		if (p1.FormationCharacters.Count > 0)
		{
			foreach (KeyValuePair<int, int> formationCharacter in p1.FormationCharacters)
			{
				ProDictionary item = new ProDictionary
				{
					Key = formationCharacter.Key,
					Value = formationCharacter.Value
				};
				proSBSectSeasonInfo.FormationCharacters.Add(item);
			}
		}
		if (p1.DefenceInfo != null)
		{
			proSBSectSeasonInfo.DefenceInfo = _0024sEB(p1.DefenceInfo);
		}
		proSBSectSeasonInfo.FirstMatch = p1.FirstMatch;
		proSBSectSeasonInfo.ForceReachMatchRobotNum = p1.ForceReachMatchRobotNum;
		proSBSectSeasonInfo.ForceBattleFailRobotNum = p1.ForceBattleFailRobotNum;
		proSBSectSeasonInfo.BattleFailForceRange = p1.BattleFailForceRange;
		proSBSectSeasonInfo.BattleFailNumOfForceRange = p1.BattleFailNumOfForceRange;
		if (p1.RepeatMatchIgnore != null && p1.RepeatMatchIgnore.Count > 0)
		{
			foreach (KeyValuePair<string, int> item2 in p1.RepeatMatchIgnore)
			{
				ProStr2IntPair proStr2IntPair = new ProStr2IntPair();
				proStr2IntPair.Key = item2.Key;
				proStr2IntPair.Value = item2.Value;
				proSBSectSeasonInfo.RepeatMatchIgnore.Add(proStr2IntPair);
			}
		}
		if (p1.RepeatBattleIgnore != null && p1.RepeatBattleIgnore.Count > 0)
		{
			foreach (KeyValuePair<string, int> item3 in p1.RepeatBattleIgnore)
			{
				ProStr2IntPair proStr2IntPair2 = new ProStr2IntPair();
				proStr2IntPair2.Key = item3.Key;
				proStr2IntPair2.Value = item3.Value;
				proSBSectSeasonInfo.RepeatBattleIgnore.Add(proStr2IntPair2);
			}
		}
		if (p1.ChallengeInfo != null)
		{
			proSBSectSeasonInfo.ChallengeInfo = _0024uEB(p1.ChallengeInfo);
		}
		if (p1.HuanShouSeasonInfo != null)
		{
			proSBSectSeasonInfo.HuanShouSeasonInfo = _0024HfB(p1.HuanShouSeasonInfo);
		}
		proSBSectSeasonInfo.ReportIds.AddRange(p1.ReportIds);
		proSBSectSeasonInfo.LastReportUpdateTime = p1.LastReportUpdateTime.Ticks;
		proSBSectSeasonInfo.ReportTodaySharedNum = p1.ReportTodaySharedNum;
		return proSBSectSeasonInfo;
	}

	public static SBSectSeasonInfo _0024iEB(ProSBSectSeasonInfo p1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = new SBSectSeasonInfo();
		sBSectSeasonInfo.SeasonId = p1.SeasonId;
		sBSectSeasonInfo.IsJoinSeason = p1.IsJoinSeason;
		if (p1.JoinSeasonDate > 0)
		{
			sBSectSeasonInfo.JoinSeasonDate = new DateTime(p1.JoinSeasonDate);
		}
		sBSectSeasonInfo.CurChallengeNum = p1.CurChallengeNum;
		if (p1.ChallengeRestoreDay > 0)
		{
			sBSectSeasonInfo.ChallengeRestoreDay = new DateTime(p1.ChallengeRestoreDay);
		}
		sBSectSeasonInfo.GiveUpChallengeNum = p1.GiveUpChallengeNum;
		if (p1.ChallengeCoolDownEnd > 0)
		{
			sBSectSeasonInfo.ChallengeCoolDownEnd = new DateTime(p1.ChallengeCoolDownEnd);
		}
		foreach (ProSBSectCityInfo cityInfo in p1.CityInfos)
		{
			SBSectCityInfo sBSectCityInfo = _0024IEB(cityInfo);
			sBSectSeasonInfo.CityInfos.Add(sBSectCityInfo.Id, sBSectCityInfo);
		}
		sBSectSeasonInfo.HasGotDefenceReward = p1.HasGotDefenceReward;
		foreach (ProDictionary formationCharacter in p1.FormationCharacters)
		{
			sBSectSeasonInfo.FormationCharacters.Add(formationCharacter.Key, formationCharacter.Value);
		}
		if (p1.DefenceInfo != null)
		{
			sBSectSeasonInfo.DefenceInfo = _0024REB(p1.DefenceInfo);
		}
		sBSectSeasonInfo.FirstMatch = p1.FirstMatch;
		sBSectSeasonInfo.ForceReachMatchRobotNum = p1.ForceReachMatchRobotNum;
		sBSectSeasonInfo.ForceBattleFailRobotNum = p1.ForceBattleFailRobotNum;
		sBSectSeasonInfo.BattleFailForceRange = p1.BattleFailForceRange;
		sBSectSeasonInfo.BattleFailNumOfForceRange = p1.BattleFailNumOfForceRange;
		if (p1.RepeatMatchIgnore != null && p1.RepeatMatchIgnore.Count > 0)
		{
			if (sBSectSeasonInfo.RepeatMatchIgnore == null)
			{
				sBSectSeasonInfo.RepeatMatchIgnore = new Dictionary<string, int>();
			}
			foreach (ProStr2IntPair item in p1.RepeatMatchIgnore)
			{
				sBSectSeasonInfo.RepeatMatchIgnore.set_Item(item.Key, item.Value);
			}
		}
		if (p1.RepeatBattleIgnore != null && p1.RepeatBattleIgnore.Count > 0)
		{
			if (sBSectSeasonInfo.RepeatBattleIgnore == null)
			{
				sBSectSeasonInfo.RepeatBattleIgnore = new Dictionary<string, int>();
			}
			foreach (ProStr2IntPair item2 in p1.RepeatBattleIgnore)
			{
				sBSectSeasonInfo.RepeatBattleIgnore.set_Item(item2.Key, item2.Value);
			}
		}
		if (p1.ChallengeInfo != null)
		{
			sBSectSeasonInfo.ChallengeInfo = _0024TEB(p1.ChallengeInfo);
		}
		if (p1.HuanShouSeasonInfo != null)
		{
			sBSectSeasonInfo.HuanShouSeasonInfo = _0024hfB(p1.HuanShouSeasonInfo);
		}
		sBSectSeasonInfo.ReportIds.AddRange(p1.ReportIds);
		sBSectSeasonInfo.LastReportUpdateTime = new DateTime(p1.LastReportUpdateTime);
		sBSectSeasonInfo.ReportTodaySharedNum = p1.ReportTodaySharedNum;
		return sBSectSeasonInfo;
	}

	public static SBSectCityInfo _0024IEB(ProSBSectCityInfo p1)
	{
		return new SBSectCityInfo
		{
			Id = p1.Id,
			Level = p1.Level
		};
	}

	public static ProSBSectCityInfo _0024jEB(SBSectCityInfo p1)
	{
		return new ProSBSectCityInfo
		{
			Id = p1.Id,
			Level = p1.Level
		};
	}

	public static SBSectDefencePlayerInfo _0024JEB(ProSBSectDefencePlayerInfo p1)
	{
		return new SBSectDefencePlayerInfo
		{
			UserId = p1.UserId,
			IsRobot = p1.IsRobot,
			ChiefId = p1.ChiefId,
			ChiefSkinId = p1.ChiefSkinId,
			HomeStyleId = p1.HomeStyleId,
			PlaqueStyleId = p1.PlaqueStyleId,
			Force = p1.Force
		};
	}

	public static ProSBSectDefencePlayerInfo _0024kEB(SBSectDefencePlayerInfo p1)
	{
		return new ProSBSectDefencePlayerInfo
		{
			UserId = p1.UserId,
			IsRobot = p1.IsRobot,
			ChiefId = p1.ChiefId,
			ChiefSkinId = p1.ChiefSkinId,
			HomeStyleId = p1.HomeStyleId,
			PlaqueStyleId = p1.PlaqueStyleId,
			Force = p1.Force
		};
	}

	public static SBSectDefencePlayerSummaryInfo _0024KEB(ProSBSectDefencePlayerSummaryInfo p1)
	{
		return new SBSectDefencePlayerSummaryInfo
		{
			Name = p1.Name,
			Level = p1.Level,
			HeadIcon = p1.HeadIcon,
			EquipTitleId = p1.EquipTitleId,
			BattleShowIcon = p1.BattleShowIcon
		};
	}

	public static ProSBSectDefencePlayerSummaryInfo _0024lEB(SBSectDefencePlayerSummaryInfo p1)
	{
		return new ProSBSectDefencePlayerSummaryInfo
		{
			Name = p1.Name,
			Level = p1.Level,
			HeadIcon = p1.HeadIcon,
			EquipTitleId = p1.EquipTitleId,
			BattleShowIcon = p1.BattleShowIcon
		};
	}

	public static SBSectDefenceCharInfo _0024LEB(ProSBSectDefenceCharInfo p1)
	{
		SBSectDefenceCharInfo sBSectDefenceCharInfo = new SBSectDefenceCharInfo();
		if (p1.InstanceInfo != null)
		{
			sBSectDefenceCharInfo.InstanceInfo = _0024Cxb(p1.InstanceInfo);
		}
		sBSectDefenceCharInfo.Position = ((p1.Position == null) ? Grid2D.Null : _0024rWb(p1.Position));
		sBSectDefenceCharInfo.ActionValue = p1.ActionValue;
		sBSectDefenceCharInfo.AiTacticId = p1.AiTacticId;
		return sBSectDefenceCharInfo;
	}

	public static ProSBSectDefenceCharInfo _0024mEB(SBSectDefenceCharInfo p1)
	{
		ProSBSectDefenceCharInfo proSBSectDefenceCharInfo = new ProSBSectDefenceCharInfo();
		if (p1.InstanceInfo != null)
		{
			proSBSectDefenceCharInfo.InstanceInfo = _0024Bxb(p1.InstanceInfo);
		}
		if (Grid2D._0024HFb(p1.Position, Grid2D.Null))
		{
			proSBSectDefenceCharInfo.Position = _0024RWb(p1.Position);
		}
		proSBSectDefenceCharInfo.ActionValue = p1.ActionValue;
		proSBSectDefenceCharInfo.AiTacticId = p1.AiTacticId;
		return proSBSectDefenceCharInfo;
	}

	public static SBSectDefenceCharSimpleInfo _0024MEB(ProSBSectDefenceCharSimpleInfo p1)
	{
		return new SBSectDefenceCharSimpleInfo
		{
			CharId = p1.CharId,
			Position = ((p1.Position == null) ? Grid2D.Null : _0024rWb(p1.Position)),
			ActionValue = p1.ActionValue,
			AiTacticId = p1.AiTacticId
		};
	}

	public static ProSBSectDefenceCharSimpleInfo _0024nEB(SBSectDefenceCharSimpleInfo p1)
	{
		ProSBSectDefenceCharSimpleInfo proSBSectDefenceCharSimpleInfo = new ProSBSectDefenceCharSimpleInfo();
		proSBSectDefenceCharSimpleInfo.CharId = p1.CharId;
		if (Grid2D._0024HFb(p1.Position, Grid2D.Null))
		{
			proSBSectDefenceCharSimpleInfo.Position = _0024RWb(p1.Position);
		}
		proSBSectDefenceCharSimpleInfo.ActionValue = p1.ActionValue;
		proSBSectDefenceCharSimpleInfo.AiTacticId = p1.AiTacticId;
		return proSBSectDefenceCharSimpleInfo;
	}

	public static SBSectDefenceOrganInfo _0024NEB(ProSBSectDefenceOrganInfo p1)
	{
		return new SBSectDefenceOrganInfo
		{
			Id = p1.Id,
			Level = p1.Level,
			Position = ((p1.Position == null) ? Grid2D.Null : _0024rWb(p1.Position)),
			ActorId = p1.ActorId
		};
	}

	public static ProSBSectDefenceOrganInfo _0024oEB(SBSectDefenceOrganInfo p1)
	{
		ProSBSectDefenceOrganInfo proSBSectDefenceOrganInfo = new ProSBSectDefenceOrganInfo();
		proSBSectDefenceOrganInfo.Id = p1.Id;
		proSBSectDefenceOrganInfo.Level = p1.Level;
		if (Grid2D._0024HFb(p1.Position, Grid2D.Null))
		{
			proSBSectDefenceOrganInfo.Position = _0024RWb(p1.Position);
		}
		proSBSectDefenceOrganInfo.ActorId = p1.ActorId;
		return proSBSectDefenceOrganInfo;
	}

	public static SBSectDefenceOrganSimpleInfo _0024OEB(ProSBSectDefenceOrganSimpleInfo p1)
	{
		return new SBSectDefenceOrganSimpleInfo
		{
			Id = p1.Id,
			Position = ((p1.Position == null) ? Grid2D.Null : _0024rWb(p1.Position))
		};
	}

	public static ProSBSectDefenceOrganSimpleInfo _0024pEB(SBSectDefenceOrganSimpleInfo p1)
	{
		ProSBSectDefenceOrganSimpleInfo proSBSectDefenceOrganSimpleInfo = new ProSBSectDefenceOrganSimpleInfo();
		proSBSectDefenceOrganSimpleInfo.Id = p1.Id;
		if (Grid2D._0024HFb(p1.Position, Grid2D.Null))
		{
			proSBSectDefenceOrganSimpleInfo.Position = _0024RWb(p1.Position);
		}
		return proSBSectDefenceOrganSimpleInfo;
	}

	public static SBSectCityDefenceInfo _0024PEB(ProSBSectCityDefenceInfo p1)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = new SBSectCityDefenceInfo();
		sBSectCityDefenceInfo.Id = p1.Id;
		sBSectCityDefenceInfo.Level = p1.Level;
		sBSectCityDefenceInfo.Strategy = p1.Strategy;
		sBSectCityDefenceInfo.BattleAssistId = p1.BattleAssistId;
		foreach (ProSBSectDefenceCharInfo charInfo in p1.CharInfos)
		{
			SBSectDefenceCharInfo sBSectDefenceCharInfo = _0024LEB(charInfo);
			if (sBSectDefenceCharInfo.InstanceInfo != null)
			{
				sBSectCityDefenceInfo.CharInfos.Add(sBSectDefenceCharInfo);
			}
		}
		foreach (ProSBSectDefenceOrganInfo organInfo in p1.OrganInfos)
		{
			sBSectCityDefenceInfo.OrganInfos.Add(_0024NEB(organInfo));
		}
		return sBSectCityDefenceInfo;
	}

	public static ProSBSectCityDefenceInfo _0024qEB(SBSectCityDefenceInfo p1)
	{
		ProSBSectCityDefenceInfo proSBSectCityDefenceInfo = new ProSBSectCityDefenceInfo();
		proSBSectCityDefenceInfo.Id = p1.Id;
		proSBSectCityDefenceInfo.Level = p1.Level;
		proSBSectCityDefenceInfo.Strategy = p1.Strategy;
		proSBSectCityDefenceInfo.BattleAssistId = p1.BattleAssistId;
		foreach (SBSectDefenceCharInfo charInfo in p1.CharInfos)
		{
			proSBSectCityDefenceInfo.CharInfos.Add(_0024mEB(charInfo));
		}
		foreach (SBSectDefenceOrganInfo organInfo in p1.OrganInfos)
		{
			proSBSectCityDefenceInfo.OrganInfos.Add(_0024oEB(organInfo));
		}
		return proSBSectCityDefenceInfo;
	}

	public static SBSectCityDefenceSimpleInfo _0024QEB(ProSBSectCityDefenceSimpleInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		SBSectCityDefenceSimpleInfo sBSectCityDefenceSimpleInfo = new SBSectCityDefenceSimpleInfo();
		sBSectCityDefenceSimpleInfo.Id = p1.Id;
		sBSectCityDefenceSimpleInfo.Strategy = p1.Strategy;
		sBSectCityDefenceSimpleInfo.BattleAssistId = p1.BattleAssistId;
		foreach (ProSBSectDefenceCharSimpleInfo charSimpleInfo in p1.CharSimpleInfos)
		{
			sBSectCityDefenceSimpleInfo.CharSimpleInfos.Add(_0024MEB(charSimpleInfo));
		}
		foreach (ProSBSectDefenceOrganSimpleInfo organSimpleInfo in p1.OrganSimpleInfos)
		{
			sBSectCityDefenceSimpleInfo.OrganSimpleInfos.Add(_0024OEB(organSimpleInfo));
		}
		return sBSectCityDefenceSimpleInfo;
	}

	public static ProSBSectCityDefenceSimpleInfo _0024rEB(SBSectCityDefenceSimpleInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProSBSectCityDefenceSimpleInfo proSBSectCityDefenceSimpleInfo = new ProSBSectCityDefenceSimpleInfo();
		proSBSectCityDefenceSimpleInfo.Id = p1.Id;
		proSBSectCityDefenceSimpleInfo.Strategy = p1.Strategy;
		proSBSectCityDefenceSimpleInfo.BattleAssistId = p1.BattleAssistId;
		foreach (SBSectDefenceCharSimpleInfo charSimpleInfo in p1.CharSimpleInfos)
		{
			proSBSectCityDefenceSimpleInfo.CharSimpleInfos.Add(_0024nEB(charSimpleInfo));
		}
		foreach (SBSectDefenceOrganSimpleInfo organSimpleInfo in p1.OrganSimpleInfos)
		{
			proSBSectCityDefenceSimpleInfo.OrganSimpleInfos.Add(_0024pEB(organSimpleInfo));
		}
		return proSBSectCityDefenceSimpleInfo;
	}

	public static SBSectDefenceInfo _0024REB(ProSBSectDefenceInfo p1)
	{
		SBSectDefenceInfo sBSectDefenceInfo = new SBSectDefenceInfo();
		if (p1.PlayerInfo != null)
		{
			sBSectDefenceInfo.PlayerInfo = _0024JEB(p1.PlayerInfo);
		}
		foreach (ProSBSectCityDefenceInfo cityDefenceInfo in p1.CityDefenceInfos)
		{
			SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024PEB(cityDefenceInfo);
			sBSectDefenceInfo.CityDefenceInfos.Add(sBSectCityDefenceInfo.Id, sBSectCityDefenceInfo);
		}
		return sBSectDefenceInfo;
	}

	public static ProSBSectDefenceInfo _0024sEB(SBSectDefenceInfo p1)
	{
		ProSBSectDefenceInfo proSBSectDefenceInfo = new ProSBSectDefenceInfo();
		if (p1.PlayerInfo != null)
		{
			proSBSectDefenceInfo.PlayerInfo = _0024kEB(p1.PlayerInfo);
		}
		foreach (SBSectCityDefenceInfo value in p1.CityDefenceInfos.Values)
		{
			proSBSectDefenceInfo.CityDefenceInfos.Add(_0024qEB(value));
		}
		return proSBSectDefenceInfo;
	}

	public static SBSectCityChallengeInfo _0024SEB(ProSBSectCityChallengeInfo p1)
	{
		SBSectCityChallengeInfo sBSectCityChallengeInfo = new SBSectCityChallengeInfo();
		sBSectCityChallengeInfo.Id = p1.Id;
		sBSectCityChallengeInfo.Status = (SBSectCityChallengeStatus)p1.Status;
		sBSectCityChallengeInfo.Reputation = p1.Reputation;
		foreach (int gainAchievement in p1.GainAchievements)
		{
			sBSectCityChallengeInfo.GainAchievements.Add(gainAchievement);
		}
		return sBSectCityChallengeInfo;
	}

	public static ProSBSectCityChallengeInfo _0024tEB(SBSectCityChallengeInfo p1)
	{
		ProSBSectCityChallengeInfo proSBSectCityChallengeInfo = new ProSBSectCityChallengeInfo();
		proSBSectCityChallengeInfo.Id = p1.Id;
		proSBSectCityChallengeInfo.Status = (int)p1.Status;
		proSBSectCityChallengeInfo.Reputation = p1.Reputation;
		proSBSectCityChallengeInfo.GainAchievements.AddRange(p1.GainAchievements);
		return proSBSectCityChallengeInfo;
	}

	public static SBSectChallengeInfo _0024TEB(ProSBSectChallengeInfo p1)
	{
		SBSectChallengeInfo sBSectChallengeInfo = new SBSectChallengeInfo();
		sBSectChallengeInfo.InstanceId = p1.InstanceId;
		if (p1.DefenderInfo != null)
		{
			sBSectChallengeInfo.DefenderInfo = _0024REB(p1.DefenderInfo);
		}
		if (p1.DefenderSummaryInfo != null)
		{
			sBSectChallengeInfo.DefenderSummaryInfo = _0024KEB(p1.DefenderSummaryInfo);
		}
		sBSectChallengeInfo.Status = (SBSectChallengeStatus)p1.Status;
		sBSectChallengeInfo.StatusTimeoutTime = new DateTime(p1.StatusTimeoutTime);
		sBSectChallengeInfo.MyForce = p1.MyForce;
		sBSectChallengeInfo.OtherForce = p1.OtherForce;
		sBSectChallengeInfo.FromRevengeId = p1.FromRevengeId;
		sBSectChallengeInfo.BattleTimes = p1.BattleTimes;
		sBSectChallengeInfo.GetTotalMorale = p1.GetTotalMorale;
		sBSectChallengeInfo.GetTotalReputation = p1.GetTotalReputation;
		foreach (int deadCharId in p1.DeadCharIds)
		{
			sBSectChallengeInfo.DeadCharIds.Add(deadCharId);
		}
		foreach (ProSBSectCityChallengeInfo cityChallengeInfo in p1.CityChallengeInfos)
		{
			SBSectCityChallengeInfo sBSectCityChallengeInfo = _0024SEB(cityChallengeInfo);
			sBSectChallengeInfo.CityChallengeInfos.Add(sBSectCityChallengeInfo.Id, sBSectCityChallengeInfo);
		}
		foreach (ProBagItemInfo rewardRecord in p1.RewardRecords)
		{
			sBSectChallengeInfo.RewardRecords.Add(_0024Ywb(rewardRecord));
		}
		return sBSectChallengeInfo;
	}

	public static ProSBSectChallengeInfo _0024uEB(SBSectChallengeInfo p1)
	{
		ProSBSectChallengeInfo proSBSectChallengeInfo = new ProSBSectChallengeInfo();
		proSBSectChallengeInfo.InstanceId = p1.InstanceId;
		if (p1.DefenderInfo != null)
		{
			proSBSectChallengeInfo.DefenderInfo = _0024sEB(p1.DefenderInfo);
		}
		if (p1.DefenderSummaryInfo != null)
		{
			proSBSectChallengeInfo.DefenderSummaryInfo = _0024lEB(p1.DefenderSummaryInfo);
		}
		proSBSectChallengeInfo.Status = (int)p1.Status;
		proSBSectChallengeInfo.StatusTimeoutTime = p1.StatusTimeoutTime.Ticks;
		proSBSectChallengeInfo.MyForce = p1.MyForce;
		proSBSectChallengeInfo.OtherForce = p1.OtherForce;
		proSBSectChallengeInfo.FromRevengeId = p1.FromRevengeId;
		proSBSectChallengeInfo.BattleTimes = p1.BattleTimes;
		proSBSectChallengeInfo.GetTotalMorale = p1.GetTotalMorale;
		proSBSectChallengeInfo.GetTotalReputation = p1.GetTotalReputation;
		proSBSectChallengeInfo.DeadCharIds.AddRange(p1.DeadCharIds);
		foreach (SBSectCityChallengeInfo value in p1.CityChallengeInfos.Values)
		{
			proSBSectChallengeInfo.CityChallengeInfos.Add(_0024tEB(value));
		}
		foreach (BagItem rewardRecord in p1.RewardRecords)
		{
			proSBSectChallengeInfo.RewardRecords.Add(_0024zwb(rewardRecord));
		}
		return proSBSectChallengeInfo;
	}

	public static SBSectAttackCityBattleResult _0024UEB(ProSBSectAttackCityBattleResult p1)
	{
		return new SBSectAttackCityBattleResult
		{
			IsWin = p1.IsWin,
			IsTimeout = p1.IsTimeout,
			AddMorale = p1.AddMorale,
			AddReputation = p1.AddReputation,
			GetReputation = p1.GetReputation,
			Rewards = _0024Zwb(p1.Rewards)
		};
	}

	public static ProSBSectAttackCityBattleResult _0024vEB(SBSectAttackCityBattleResult p1)
	{
		ProSBSectAttackCityBattleResult proSBSectAttackCityBattleResult = new ProSBSectAttackCityBattleResult();
		proSBSectAttackCityBattleResult.IsWin = p1.IsWin;
		proSBSectAttackCityBattleResult.IsTimeout = p1.IsTimeout;
		proSBSectAttackCityBattleResult.AddMorale = p1.AddMorale;
		proSBSectAttackCityBattleResult.AddReputation = p1.AddReputation;
		proSBSectAttackCityBattleResult.GetReputation = p1.GetReputation;
		if (p1.Rewards != null)
		{
			proSBSectAttackCityBattleResult.Rewards.AddRange(_0024aWb(p1.Rewards));
		}
		return proSBSectAttackCityBattleResult;
	}

	public static SBSectOrganSurgeryInfo _0024VEB(ProSBSectOrganSurgeryInfo p1)
	{
		return new SBSectOrganSurgeryInfo
		{
			Id = p1.Id,
			State = (SBSectOrganSurgeryState)p1.State
		};
	}

	public static ProSBSectOrganSurgeryInfo _0024wEB(SBSectOrganSurgeryInfo p1)
	{
		return new ProSBSectOrganSurgeryInfo
		{
			Id = p1.Id,
			State = (int)p1.State
		};
	}

	public static SBSectOrganInfo _0024WEB(ProSBSectOrganInfo p1)
	{
		return new SBSectOrganInfo
		{
			Id = p1.Id,
			Level = p1.Level
		};
	}

	public static ProSBSectOrganInfo _0024xEB(SBSectOrganInfo p1)
	{
		return new ProSBSectOrganInfo
		{
			Id = p1.Id,
			Level = p1.Level
		};
	}

	public static List<SBSectRankListUserSummaryInfo> _0024XEB(IEnumerable<ProSBSectRankListUserSummary> p1)
	{
		List<SBSectRankListUserSummaryInfo> list = new List<SBSectRankListUserSummaryInfo>();
		foreach (ProSBSectRankListUserSummary item2 in p1)
		{
			SBSectRankListUserSummaryInfo item = new SBSectRankListUserSummaryInfo
			{
				Force = item2.Force,
				UserSummary = _0024waB(item2.UserSummary)
			};
			list.Add(item);
		}
		return list;
	}

	public static SBSectDefenceInfo4Export _0024yEB(ProSBSectDefenceInfo4Export p1)
	{
		SBSectDefenceInfo4Export sBSectDefenceInfo4Export = new SBSectDefenceInfo4Export();
		sBSectDefenceInfo4Export.SeasonId = p1.SeasonId;
		sBSectDefenceInfo4Export.CityId = p1.CityId;
		sBSectDefenceInfo4Export.BattleAssistId = p1.BattleAssistId;
		sBSectDefenceInfo4Export.StrategyId = p1.StrategyId;
		foreach (ProSBSectDenfenseCharInfo4Export charExportInfo in p1.CharExportInfos)
		{
			SBSectDenfenseCharInfo4Export sBSectDenfenseCharInfo4Export = new SBSectDenfenseCharInfo4Export();
			sBSectDenfenseCharInfo4Export.CharId = charExportInfo.CharId;
			sBSectDenfenseCharInfo4Export.Level = charExportInfo.Level;
			sBSectDenfenseCharInfo4Export.Star = charExportInfo.Star;
			sBSectDenfenseCharInfo4Export.Position = _0024rWb(charExportInfo.Position);
			sBSectDenfenseCharInfo4Export.ActionValue = charExportInfo.ActionValue;
			sBSectDenfenseCharInfo4Export.TacticId = charExportInfo.TacticId;
			sBSectDefenceInfo4Export.CharExportInfos.Add(sBSectDenfenseCharInfo4Export);
		}
		foreach (ProSBSectDenfenseOrganInfo4Export organExportInfo in p1.OrganExportInfos)
		{
			SBSectDenfenseOrganInfo4Export sBSectDenfenseOrganInfo4Export = new SBSectDenfenseOrganInfo4Export();
			sBSectDenfenseOrganInfo4Export.Id = organExportInfo.Id;
			sBSectDenfenseOrganInfo4Export.Position = _0024rWb(organExportInfo.Position);
			sBSectDenfenseOrganInfo4Export.Level = organExportInfo.Level;
			sBSectDefenceInfo4Export.OrganExportInfos.Add(sBSectDenfenseOrganInfo4Export);
		}
		return sBSectDefenceInfo4Export;
	}

	public static ProSBSectDefenceInfo4Export _0024YEB(SBSectDefenceInfo4Export p1)
	{
		ProSBSectDefenceInfo4Export proSBSectDefenceInfo4Export = new ProSBSectDefenceInfo4Export();
		proSBSectDefenceInfo4Export.SeasonId = p1.SeasonId;
		proSBSectDefenceInfo4Export.CityId = p1.CityId;
		proSBSectDefenceInfo4Export.BattleAssistId = p1.BattleAssistId;
		proSBSectDefenceInfo4Export.StrategyId = p1.StrategyId;
		foreach (SBSectDenfenseCharInfo4Export charExportInfo in p1.CharExportInfos)
		{
			ProSBSectDenfenseCharInfo4Export proSBSectDenfenseCharInfo4Export = new ProSBSectDenfenseCharInfo4Export();
			proSBSectDenfenseCharInfo4Export.CharId = charExportInfo.CharId;
			proSBSectDenfenseCharInfo4Export.Level = charExportInfo.Level;
			proSBSectDenfenseCharInfo4Export.Star = charExportInfo.Star;
			proSBSectDenfenseCharInfo4Export.Position = _0024RWb(charExportInfo.Position);
			proSBSectDenfenseCharInfo4Export.ActionValue = charExportInfo.ActionValue;
			proSBSectDenfenseCharInfo4Export.TacticId = charExportInfo.TacticId;
			proSBSectDefenceInfo4Export.CharExportInfos.Add(proSBSectDenfenseCharInfo4Export);
		}
		foreach (SBSectDenfenseOrganInfo4Export organExportInfo in p1.OrganExportInfos)
		{
			ProSBSectDenfenseOrganInfo4Export proSBSectDenfenseOrganInfo4Export = new ProSBSectDenfenseOrganInfo4Export();
			proSBSectDenfenseOrganInfo4Export.Id = organExportInfo.Id;
			proSBSectDenfenseOrganInfo4Export.Position = _0024RWb(organExportInfo.Position);
			proSBSectDenfenseOrganInfo4Export.Level = organExportInfo.Level;
			proSBSectDefenceInfo4Export.OrganExportInfos.Add(proSBSectDenfenseOrganInfo4Export);
		}
		return proSBSectDefenceInfo4Export;
	}

	public static SBSectChallengeReportInfo _0024zEB(ProSBSectChallengeReportInfo p1)
	{
		SBSectChallengeReportInfo sBSectChallengeReportInfo = new SBSectChallengeReportInfo();
		sBSectChallengeReportInfo.Id = p1.InstanceId;
		sBSectChallengeReportInfo.ChallengeId = p1.ChallengeId;
		sBSectChallengeReportInfo.SeasonId = p1.SeasonId;
		sBSectChallengeReportInfo.AttackPlayer = _0024bfB(p1.AttackPlayer);
		sBSectChallengeReportInfo.DefencePlayer = _0024bfB(p1.DefencePlayer);
		sBSectChallengeReportInfo.IsRobot = p1.IsRobot;
		sBSectChallengeReportInfo.BeginTime = new DateTime(p1.BeginTime);
		sBSectChallengeReportInfo.EndTime = new DateTime(p1.EndTime);
		sBSectChallengeReportInfo.IsWin = p1.IsWin;
		sBSectChallengeReportInfo.ChangeForce = p1.ChangeForce;
		sBSectChallengeReportInfo.IsRevenged = p1.IsRevenged;
		sBSectChallengeReportInfo.FromRevengeId = p1.FromRevengeId;
		if (p1.CityReports.Count > 0)
		{
			sBSectChallengeReportInfo.CityReports = new List<SBSectChallengeReportCityInfo>();
			foreach (ProSBSectChallengeReportCityInfo cityReport in p1.CityReports)
			{
				sBSectChallengeReportInfo.CityReports.Add(_0024afB(cityReport));
			}
		}
		return sBSectChallengeReportInfo;
	}

	public static ProSBSectChallengeReportInfo _0024ZEB(SBSectChallengeReportInfo p1)
	{
		ProSBSectChallengeReportInfo proSBSectChallengeReportInfo = new ProSBSectChallengeReportInfo();
		proSBSectChallengeReportInfo.InstanceId = p1.Id;
		proSBSectChallengeReportInfo.ChallengeId = p1.ChallengeId;
		proSBSectChallengeReportInfo.SeasonId = p1.SeasonId;
		proSBSectChallengeReportInfo.AttackPlayer = _0024BfB(p1.AttackPlayer);
		proSBSectChallengeReportInfo.DefencePlayer = _0024BfB(p1.DefencePlayer);
		proSBSectChallengeReportInfo.IsRobot = p1.IsRobot;
		proSBSectChallengeReportInfo.BeginTime = p1.BeginTime.Ticks;
		proSBSectChallengeReportInfo.EndTime = p1.EndTime.Ticks;
		proSBSectChallengeReportInfo.IsWin = p1.IsWin;
		proSBSectChallengeReportInfo.ChangeForce = p1.ChangeForce;
		proSBSectChallengeReportInfo.IsRevenged = p1.IsRevenged;
		proSBSectChallengeReportInfo.FromRevengeId = p1.FromRevengeId;
		if (p1.CityReports != null && p1.CityReports.Count > 0)
		{
			foreach (SBSectChallengeReportCityInfo cityReport in p1.CityReports)
			{
				proSBSectChallengeReportInfo.CityReports.Add(_0024AfB(cityReport));
			}
		}
		return proSBSectChallengeReportInfo;
	}

	public static SBSectChallengeReportCityInfo _0024afB(ProSBSectChallengeReportCityInfo p1)
	{
		return new SBSectChallengeReportCityInfo
		{
			CityId = p1.CityId,
			IsWin = p1.IsWin,
			BattleReportId = p1.BattleReportId
		};
	}

	public static ProSBSectChallengeReportCityInfo _0024AfB(SBSectChallengeReportCityInfo p1)
	{
		return new ProSBSectChallengeReportCityInfo
		{
			CityId = p1.CityId,
			IsWin = p1.IsWin,
			BattleReportId = p1.BattleReportId
		};
	}

	public static SBSectPlayerSimpleInfo _0024bfB(ProSBSectPlayerSimpleInfo p1)
	{
		SBSectPlayerSimpleInfo sBSectPlayerSimpleInfo = new SBSectPlayerSimpleInfo();
		_0024Zzb(p1.SimpeInfo, sBSectPlayerSimpleInfo);
		sBSectPlayerSimpleInfo.PlaqueStyleId = p1.PlaqueStyleId;
		return sBSectPlayerSimpleInfo;
	}

	public static ProSBSectPlayerSimpleInfo _0024BfB(SBSectPlayerSimpleInfo p1)
	{
		return new ProSBSectPlayerSimpleInfo
		{
			SimpeInfo = _0024aZb(p1),
			PlaqueStyleId = p1.PlaqueStyleId
		};
	}

	public static SBSectHuanShouCrystalTermInfo _0024cfB(ProSBSectHuanShouCrystalTermInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new SBSectHuanShouCrystalTermInfo
		{
			SlotIdx = p1.SlotIdx,
			TermType = p1.TermType,
			Rarity = (SBSectHuanShouCrystalTermRarity)p1.Rarity,
			CachedValue = p1.CachedValue
		};
	}

	public static ProSBSectHuanShouCrystalTermInfo _0024CfB(SBSectHuanShouCrystalTermInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProSBSectHuanShouCrystalTermInfo
		{
			SlotIdx = p1.SlotIdx,
			TermType = p1.TermType,
			Rarity = (int)p1.Rarity,
			CachedValue = p1.CachedValue
		};
	}

	public static SBSectHuanShouCrystalPlanInfo _0024dfB(ProSBSectHuanShouCrystalPlanInfo p1)
	{
		SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = new SBSectHuanShouCrystalPlanInfo();
		sBSectHuanShouCrystalPlanInfo.PlanIdx = p1.PlanIdx;
		sBSectHuanShouCrystalPlanInfo.Name = p1.Name;
		sBSectHuanShouCrystalPlanInfo.PlateId = p1.CrystalPlateId;
		sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.AddRange(p1.SlotCrystalIds);
		return sBSectHuanShouCrystalPlanInfo;
	}

	public static ProSBSectHuanShouCrystalPlanInfo _0024DfB(SBSectHuanShouCrystalPlanInfo p1)
	{
		ProSBSectHuanShouCrystalPlanInfo proSBSectHuanShouCrystalPlanInfo = new ProSBSectHuanShouCrystalPlanInfo();
		proSBSectHuanShouCrystalPlanInfo.PlanIdx = p1.PlanIdx;
		proSBSectHuanShouCrystalPlanInfo.Name = p1.Name;
		proSBSectHuanShouCrystalPlanInfo.CrystalPlateId = p1.PlateId;
		proSBSectHuanShouCrystalPlanInfo.SlotCrystalIds.AddRange(p1.SlotCrystalIdList);
		return proSBSectHuanShouCrystalPlanInfo;
	}

	public static SBSectHuanShouCrystalInfo _0024efB(ProSBSectHuanShouCrystalInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		SBSectHuanShouCrystalInfo sBSectHuanShouCrystalInfo = new SBSectHuanShouCrystalInfo();
		sBSectHuanShouCrystalInfo.CrystalId = p1.CrystalId;
		sBSectHuanShouCrystalInfo.TotalExp = p1.TotalExp;
		sBSectHuanShouCrystalInfo.IsReset = p1.IsReset;
		sBSectHuanShouCrystalInfo.EvolveTimes = p1.EvolveTimes;
		sBSectHuanShouCrystalInfo.OriginElement = (ActorSign)p1.OriginElem;
		foreach (ProSBSectHuanShouCrystalTermInfo term in p1.Terms)
		{
			SBSectHuanShouCrystalTermInfo item = _0024cfB(term);
			sBSectHuanShouCrystalInfo.TermList.Add(item);
		}
		sBSectHuanShouCrystalInfo.ReforgeTerm = _0024cfB(p1.ReforgeTerm);
		sBSectHuanShouCrystalInfo.RemovedTermTypes.AddRange(p1.RemovedTermTypes);
		return sBSectHuanShouCrystalInfo;
	}

	public static ProSBSectHuanShouCrystalInfo _0024EfB(SBSectHuanShouCrystalInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProSBSectHuanShouCrystalInfo proSBSectHuanShouCrystalInfo = new ProSBSectHuanShouCrystalInfo();
		proSBSectHuanShouCrystalInfo.CrystalId = p1.CrystalId;
		proSBSectHuanShouCrystalInfo.TotalExp = p1.TotalExp;
		proSBSectHuanShouCrystalInfo.IsReset = p1.IsReset;
		proSBSectHuanShouCrystalInfo.EvolveTimes = p1.EvolveTimes;
		proSBSectHuanShouCrystalInfo.OriginElem = (int)p1.OriginElement;
		foreach (SBSectHuanShouCrystalTermInfo term in p1.TermList)
		{
			ProSBSectHuanShouCrystalTermInfo proSBSectHuanShouCrystalTermInfo = _0024CfB(term);
			if (proSBSectHuanShouCrystalTermInfo != null)
			{
				proSBSectHuanShouCrystalInfo.Terms.Add(proSBSectHuanShouCrystalTermInfo);
			}
		}
		proSBSectHuanShouCrystalInfo.ReforgeTerm = _0024CfB(p1.ReforgeTerm);
		proSBSectHuanShouCrystalInfo.RemovedTermTypes.AddRange(p1.RemovedTermTypes);
		return proSBSectHuanShouCrystalInfo;
	}

	public static SBSectHuanShouPrefabInfo _0024ffB(ProSBSectHuanShouPrefabInfo p1)
	{
		return new SBSectHuanShouPrefabInfo(p1.PrefabIdx)
		{
			PrefabName = p1.Name,
			HuanShouId = p1.HuanShouId,
			CrystalPlanIdx = p1.CrystalPlanIdx,
			IsSavedAsPrefab = p1.IsSavedAsPrefab
		};
	}

	public static ProSBSectHuanShouPrefabInfo _0024FfB(SBSectHuanShouPrefabInfo p1)
	{
		return new ProSBSectHuanShouPrefabInfo
		{
			PrefabIdx = p1.PrefabIdx,
			Name = p1.PrefabName,
			HuanShouId = p1.HuanShouId,
			CrystalPlanIdx = p1.CrystalPlanIdx,
			IsSavedAsPrefab = p1.IsSavedAsPrefab
		};
	}

	public static SBSectHuanShouSnapshotInfo _0024gfB(ProSBSectHuanShouSnapshotInfo p1)
	{
		SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo = new SBSectHuanShouSnapshotInfo();
		sBSectHuanShouSnapshotInfo.CrystalPlateId = p1.CrystalPlateId;
		sBSectHuanShouSnapshotInfo.HuanShouId = p1.HuanShouId;
		sBSectHuanShouSnapshotInfo.SavedSeason = p1.SavedSeason;
		foreach (ProSBSectHuanShouCrystalSlotInfo crystalSlotSnapshot in p1.CrystalSlotSnapshots)
		{
			SBSectHuanShouCrystalInfo value = _0024efB(crystalSlotSnapshot.CrystalInfo);
			if (sBSectHuanShouSnapshotInfo.CrystalSlotSnapshots.Count <= crystalSlotSnapshot.SlotIdx)
			{
				int num = crystalSlotSnapshot.SlotIdx - sBSectHuanShouSnapshotInfo.CrystalSlotSnapshots.Count + 1;
				for (int i = 0; i < num; i++)
				{
					sBSectHuanShouSnapshotInfo.CrystalSlotSnapshots.Add(null);
				}
			}
			sBSectHuanShouSnapshotInfo.CrystalSlotSnapshots.set_Item(crystalSlotSnapshot.SlotIdx, value);
		}
		return sBSectHuanShouSnapshotInfo;
	}

	public static ProSBSectHuanShouSnapshotInfo _0024GfB(SBSectHuanShouSnapshotInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProSBSectHuanShouSnapshotInfo proSBSectHuanShouSnapshotInfo = new ProSBSectHuanShouSnapshotInfo();
		proSBSectHuanShouSnapshotInfo.CrystalPlateId = p1.CrystalPlateId;
		proSBSectHuanShouSnapshotInfo.HuanShouId = p1.HuanShouId;
		proSBSectHuanShouSnapshotInfo.SavedSeason = p1.SavedSeason;
		for (int i = 0; i < p1.CrystalSlotSnapshots.Count; i++)
		{
			ProSBSectHuanShouCrystalInfo crystalInfo = _0024EfB(p1.CrystalSlotSnapshots.get_Item(i));
			proSBSectHuanShouSnapshotInfo.CrystalSlotSnapshots.Add(new ProSBSectHuanShouCrystalSlotInfo
			{
				SlotIdx = i,
				CrystalInfo = crystalInfo
			});
		}
		return proSBSectHuanShouSnapshotInfo;
	}

	public static SBSectHuanShouSeasonInfo _0024hfB(ProSBSectHuanShouSeasonInfo p1)
	{
		SBSectHuanShouSeasonInfo sBSectHuanShouSeasonInfo = new SBSectHuanShouSeasonInfo();
		if (p1.CrystalPlanList != null)
		{
			foreach (ProSBSectHuanShouCrystalPlanInfo crystalPlan in p1.CrystalPlanList)
			{
				if (crystalPlan != null)
				{
					sBSectHuanShouSeasonInfo.CrystalPlanInfoSlots.set_Item(crystalPlan.PlanIdx, _0024dfB(crystalPlan));
				}
			}
		}
		if (p1.HuanShouPrefabList != null)
		{
			for (int i = 0; i < p1.HuanShouPrefabList.Count; i++)
			{
				sBSectHuanShouSeasonInfo.HuanShouPrefabInfoSlots.set_Item(p1.HuanShouPrefabList.get_Item(i).PrefabIdx, _0024ffB(p1.HuanShouPrefabList.get_Item(i)));
			}
		}
		if (p1.ResourcePointStartProduceTsInfos != null)
		{
			for (int j = 0; j < p1.ResourcePointStartProduceTsInfos.Count; j++)
			{
				sBSectHuanShouSeasonInfo.ResourcePointProduceStartTs.set_Item(p1.ResourcePointStartProduceTsInfos.get_Item(j).Key, new DateTime(p1.ResourcePointStartProduceTsInfos.get_Item(j).Value));
			}
		}
		sBSectHuanShouSeasonInfo.DailyPrayTime = p1.DailyPrayTime;
		sBSectHuanShouSeasonInfo.FormationPrefabIndex = p1.FormationPrefabIndex;
		return sBSectHuanShouSeasonInfo;
	}

	public static ProSBSectHuanShouSeasonInfo _0024HfB(SBSectHuanShouSeasonInfo p1)
	{
		ProSBSectHuanShouSeasonInfo proSBSectHuanShouSeasonInfo = new ProSBSectHuanShouSeasonInfo();
		if (p1.CrystalPlanInfoSlots != null)
		{
			foreach (KeyValuePair<int, SBSectHuanShouCrystalPlanInfo> crystalPlanInfoSlot in p1.CrystalPlanInfoSlots)
			{
				proSBSectHuanShouSeasonInfo.CrystalPlanList.Add(_0024DfB(crystalPlanInfoSlot.Value));
			}
		}
		if (p1.HuanShouPrefabInfoSlots != null)
		{
			foreach (KeyValuePair<int, SBSectHuanShouPrefabInfo> huanShouPrefabInfoSlot in p1.HuanShouPrefabInfoSlots)
			{
				proSBSectHuanShouSeasonInfo.HuanShouPrefabList.Add(_0024FfB(huanShouPrefabInfoSlot.Value));
			}
		}
		if (p1.ResourcePointProduceStartTs != null)
		{
			foreach (KeyValuePair<int, DateTime> resourcePointProduceStartT in p1.ResourcePointProduceStartTs)
			{
				proSBSectHuanShouSeasonInfo.ResourcePointStartProduceTsInfos.Add(new ProInt2LongPair
				{
					Key = resourcePointProduceStartT.Key,
					Value = resourcePointProduceStartT.Value.Ticks
				});
			}
		}
		proSBSectHuanShouSeasonInfo.DailyPrayTime = p1.DailyPrayTime;
		proSBSectHuanShouSeasonInfo.FormationPrefabIndex = p1.FormationPrefabIndex;
		return proSBSectHuanShouSeasonInfo;
	}

	public static SBSectHuanShouCommonInfo _0024ifB(ProSBSectHuanShouCommonInfo p1)
	{
		SBSectHuanShouCommonInfo sBSectHuanShouCommonInfo = new SBSectHuanShouCommonInfo();
		if (p1.HuanShouSnapshotList != null)
		{
			foreach (ProSBSectHuanShouSnapshotInfo huanShouSnapshot in p1.HuanShouSnapshotList)
			{
				SBSectHuanShouSnapshotInfo value = _0024gfB(huanShouSnapshot);
				if (sBSectHuanShouCommonInfo.SnapshotList.Count <= huanShouSnapshot.SnapshotIdx)
				{
					int num = huanShouSnapshot.SnapshotIdx - sBSectHuanShouCommonInfo.SnapshotList.Count + 1;
					for (int i = 0; i < num; i++)
					{
						sBSectHuanShouCommonInfo.SnapshotList.Add(null);
					}
				}
				sBSectHuanShouCommonInfo.SnapshotList.set_Item(huanShouSnapshot.SnapshotIdx, value);
			}
		}
		if (p1.GainedFragRewardList != null)
		{
			sBSectHuanShouCommonInfo.GainedFragRewardList.AddRange(p1.GainedFragRewardList);
		}
		return sBSectHuanShouCommonInfo;
	}

	public static ProSBSectHuanShouCommonInfo _0024IfB(SBSectHuanShouCommonInfo p1)
	{
		ProSBSectHuanShouCommonInfo proSBSectHuanShouCommonInfo = new ProSBSectHuanShouCommonInfo();
		if (p1.SnapshotList != null)
		{
			for (int i = 0; i < p1.SnapshotList.Count; i++)
			{
				ProSBSectHuanShouSnapshotInfo proSBSectHuanShouSnapshotInfo = _0024GfB(p1.SnapshotList.get_Item(i));
				if (proSBSectHuanShouSnapshotInfo != null)
				{
					proSBSectHuanShouSnapshotInfo.SnapshotIdx = i;
					proSBSectHuanShouCommonInfo.HuanShouSnapshotList.Add(proSBSectHuanShouSnapshotInfo);
				}
			}
		}
		if (p1.GainedFragRewardList != null)
		{
			proSBSectHuanShouCommonInfo.GainedFragRewardList.AddRange(p1.GainedFragRewardList);
		}
		return proSBSectHuanShouCommonInfo;
	}

	public static SBSectHuanShouBattleInstanceInfo _0024jfB(ProSBSectHuanShouBattleInstanceInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		SBSectHuanShouBattleInstanceInfo sBSectHuanShouBattleInstanceInfo = new SBSectHuanShouBattleInstanceInfo
		{
			HuanShouId = p1.HuanShouId,
			Level = p1.Level
		};
		foreach (ProDictionary item in p1.PropertyInfo)
		{
			sBSectHuanShouBattleInstanceInfo.PropertyInfo.Add((PropertiesId)item.Key, new Fix64(item.Value));
		}
		foreach (ProDictionary item2 in p1.ElementInfo)
		{
			sBSectHuanShouBattleInstanceInfo.ElementInfo.Add((ActorSign)item2.Key, item2.Value);
		}
		sBSectHuanShouBattleInstanceInfo.CrystalTermBuffList.AddRange(p1.CrystalTermBuffList);
		sBSectHuanShouBattleInstanceInfo.CrystalPlateBuffList.AddRange(p1.CrystalPlateBuffList);
		return sBSectHuanShouBattleInstanceInfo;
	}

	public static ProSBSectHuanShouBattleInstanceInfo _0024JfB(SBSectHuanShouBattleInstanceInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProSBSectHuanShouBattleInstanceInfo proSBSectHuanShouBattleInstanceInfo = new ProSBSectHuanShouBattleInstanceInfo
		{
			HuanShouId = p1.HuanShouId,
			Level = p1.Level
		};
		foreach (KeyValuePair<PropertiesId, Fix64> item in p1.PropertyInfo)
		{
			proSBSectHuanShouBattleInstanceInfo.PropertyInfo.Add(new ProDictionary
			{
				Key = (int)item.Key,
				Value = (int)(long)item.Value
			});
		}
		foreach (KeyValuePair<ActorSign, int> item2 in p1.ElementInfo)
		{
			proSBSectHuanShouBattleInstanceInfo.ElementInfo.Add(new ProDictionary
			{
				Key = (int)item2.Key,
				Value = item2.Value
			});
		}
		proSBSectHuanShouBattleInstanceInfo.CrystalTermBuffList.AddRange(p1.CrystalTermBuffList);
		proSBSectHuanShouBattleInstanceInfo.CrystalPlateBuffList.AddRange(p1.CrystalPlateBuffList);
		return proSBSectHuanShouBattleInstanceInfo;
	}

	public static ProSimulationGameTuneTitleInfo _0024kfB(SimulationGameTuneTitleInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProSimulationGameTuneTitleInfo proSimulationGameTuneTitleInfo = new ProSimulationGameTuneTitleInfo();
		proSimulationGameTuneTitleInfo.TuneTitleId = p1.TuneTitleId;
		if (p1.JoinActorIds != null)
		{
			foreach (int joinActorId in p1.JoinActorIds)
			{
				proSimulationGameTuneTitleInfo.JoinActorIds.Add(joinActorId);
			}
		}
		proSimulationGameTuneTitleInfo.PlayCount = p1.PlayCount;
		return proSimulationGameTuneTitleInfo;
	}

	public static SimulationGameTuneTitleInfo _0024KfB(ProSimulationGameTuneTitleInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		SimulationGameTuneTitleInfo simulationGameTuneTitleInfo = new SimulationGameTuneTitleInfo(p1.TuneTitleId);
		if (p1.JoinActorIds != null)
		{
			foreach (int joinActorId in p1.JoinActorIds)
			{
				simulationGameTuneTitleInfo.JoinActorIds.Add(joinActorId);
			}
		}
		simulationGameTuneTitleInfo.PlayCount = p1.PlayCount;
		return simulationGameTuneTitleInfo;
	}

	public static ProSimulationGameHallTechInfo _0024lfB(SimulationGameHallTechInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProSimulationGameHallTechInfo
		{
			TechId = p1.TechId,
			CurTech = p1.CurTech
		};
	}

	public static SimulationGameHallTechInfo _0024LfB(ProSimulationGameHallTechInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new SimulationGameHallTechInfo(p1.CurTech);
	}

	public static ProSimulationGameInfo _0024mfB(SimulationGameInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProSimulationGameInfo proSimulationGameInfo = new ProSimulationGameInfo();
		proSimulationGameInfo.EntryId = p1.EntryId;
		if (p1.HallTechs != null)
		{
			foreach (KeyValuePair<int, SimulationGameHallTechInfo> hallTech in p1.HallTechs)
			{
				proSimulationGameInfo.HallTechs.Add(hallTech.Key, _0024lfB(hallTech.Value));
			}
		}
		if (p1.UnlockedTuneTitles != null)
		{
			foreach (KeyValuePair<int, SimulationGameTuneTitleInfo> unlockedTuneTitle in p1.UnlockedTuneTitles)
			{
				proSimulationGameInfo.UnlockedTuneTitles.Add(unlockedTuneTitle.Key, _0024kfB(unlockedTuneTitle.Value));
			}
		}
		if (p1.UnlockedActorIds != null)
		{
			foreach (int unlockedActorId in p1.UnlockedActorIds)
			{
				proSimulationGameInfo.UnlockedActorIds.Add(unlockedActorId);
			}
		}
		if (p1.RecuritActorIds != null)
		{
			foreach (int recuritActorId in p1.RecuritActorIds)
			{
				proSimulationGameInfo.RecuritActorIds.Add(recuritActorId);
			}
		}
		if (p1.UnlockComments != null)
		{
			foreach (KeyValuePair<int, bool> unlockComment in p1.UnlockComments)
			{
				proSimulationGameInfo.UnlockComments.Add(unlockComment.Key, unlockComment.Value);
			}
		}
		proSimulationGameInfo.CurFameInfo = p1.CurFameInfo;
		proSimulationGameInfo.CurDay = p1.CurDay;
		proSimulationGameInfo.CurFamePoints = p1.CurFamePoints;
		proSimulationGameInfo.CurInComes = p1.CurInComes;
		return proSimulationGameInfo;
	}

	public static SimulationGameInfo _0024MfB(ProSimulationGameInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		SimulationGameInfo simulationGameInfo = new SimulationGameInfo(p1.EntryId);
		if (p1.HallTechs != null)
		{
			foreach (KeyValuePair<int, ProSimulationGameHallTechInfo> hallTech in p1.HallTechs)
			{
				simulationGameInfo.HallTechs.Add(hallTech.Key, _0024LfB(hallTech.Value));
			}
		}
		if (p1.UnlockedTuneTitles != null)
		{
			foreach (KeyValuePair<int, ProSimulationGameTuneTitleInfo> unlockedTuneTitle in p1.UnlockedTuneTitles)
			{
				simulationGameInfo.UnlockedTuneTitles.Add(unlockedTuneTitle.Key, _0024KfB(unlockedTuneTitle.Value));
			}
		}
		if (p1.UnlockedActorIds != null)
		{
			foreach (int unlockedActorId in p1.UnlockedActorIds)
			{
				simulationGameInfo.UnlockedActorIds.Add(unlockedActorId);
			}
		}
		if (p1.RecuritActorIds != null)
		{
			foreach (int recuritActorId in p1.RecuritActorIds)
			{
				simulationGameInfo.RecuritActorIds.Add(recuritActorId);
			}
		}
		if (p1.UnlockComments != null)
		{
			foreach (KeyValuePair<int, bool> unlockComment in p1.UnlockComments)
			{
				simulationGameInfo.UnlockComments.Add(unlockComment.Key, unlockComment.Value);
			}
		}
		simulationGameInfo.CurFameInfo = p1.CurFameInfo;
		simulationGameInfo.CurDay = p1.CurDay;
		simulationGameInfo.CurFamePoints = p1.CurFamePoints;
		simulationGameInfo.CurInComes = p1.CurInComes;
		return simulationGameInfo;
	}

	public static ProSimulationGameOperateInfo _0024nfB(SimulationGameOperateInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProSimulationGameOperateInfo proSimulationGameOperateInfo = new ProSimulationGameOperateInfo();
		proSimulationGameOperateInfo.CurDays = p1.CurDays;
		proSimulationGameOperateInfo.ToFameInfo = p1.ToFameInfo;
		proSimulationGameOperateInfo.IncFamePoints = p1.IncFamePoints;
		proSimulationGameOperateInfo.InComeFromFame = p1.InComeFromFame;
		if (p1.GiftInComes != null)
		{
			foreach (int giftInCome in p1.GiftInComes)
			{
				proSimulationGameOperateInfo.GiftInComes.Add(giftInCome);
			}
		}
		if (p1.NewUnlockActorIds != null)
		{
			foreach (int newUnlockActorId in p1.NewUnlockActorIds)
			{
				proSimulationGameOperateInfo.NewUnlockActorIds.Add(newUnlockActorId);
			}
		}
		if (p1.NewTuneTitles != null)
		{
			foreach (KeyValuePair<int, SimulationGameTuneTitleInfo> newTuneTitle in p1.NewTuneTitles)
			{
				proSimulationGameOperateInfo.NewTuneTitles.Add(newTuneTitle.Key, _0024kfB(newTuneTitle.Value));
			}
		}
		if (p1.NewUnlockCommentIds != null)
		{
			foreach (int newUnlockCommentId in p1.NewUnlockCommentIds)
			{
				proSimulationGameOperateInfo.NewUnlockCommentIds.Add(newUnlockCommentId);
			}
		}
		if (p1.PlayedTuneTitleIds != null)
		{
			foreach (int playedTuneTitleId in p1.PlayedTuneTitleIds)
			{
				proSimulationGameOperateInfo.PlayedTuneTitleIds.Add(playedTuneTitleId);
			}
		}
		return proSimulationGameOperateInfo;
	}

	public static SimulationGameOperateInfo _0024NfB(ProSimulationGameOperateInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		SimulationGameOperateInfo simulationGameOperateInfo = new SimulationGameOperateInfo();
		simulationGameOperateInfo.CurDays = p1.CurDays;
		simulationGameOperateInfo.ToFameInfo = p1.ToFameInfo;
		simulationGameOperateInfo.IncFamePoints = p1.IncFamePoints;
		simulationGameOperateInfo.InComeFromFame = p1.InComeFromFame;
		if (p1.GiftInComes != null)
		{
			foreach (int giftInCome in p1.GiftInComes)
			{
				simulationGameOperateInfo.GiftInComes.Add(giftInCome);
			}
		}
		if (p1.NewUnlockActorIds != null)
		{
			foreach (int newUnlockActorId in p1.NewUnlockActorIds)
			{
				simulationGameOperateInfo.NewUnlockActorIds.Add(newUnlockActorId);
			}
		}
		if (p1.NewTuneTitles != null)
		{
			foreach (KeyValuePair<int, ProSimulationGameTuneTitleInfo> newTuneTitle in p1.NewTuneTitles)
			{
				simulationGameOperateInfo.NewTuneTitles.Add(newTuneTitle.Key, _0024KfB(newTuneTitle.Value));
			}
		}
		if (p1.NewUnlockCommentIds != null)
		{
			foreach (int newUnlockCommentId in p1.NewUnlockCommentIds)
			{
				simulationGameOperateInfo.NewUnlockCommentIds.Add(newUnlockCommentId);
			}
		}
		if (p1.PlayedTuneTitleIds != null)
		{
			foreach (int playedTuneTitleId in p1.PlayedTuneTitleIds)
			{
				simulationGameOperateInfo.PlayedTuneTitleIds.Add(playedTuneTitleId);
			}
		}
		return simulationGameOperateInfo;
	}

	public static ProSixXuanXuEntryInfo _0024ofB(SixXuanXuEntryInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProSixXuanXuEntryInfo proSixXuanXuEntryInfo = new ProSixXuanXuEntryInfo();
		proSixXuanXuEntryInfo.EntryId = p1.EntryId;
		proSixXuanXuEntryInfo.CompletedLevelIds.AddRange(p1.CompletedLevelIds);
		proSixXuanXuEntryInfo.UnlockedTalismanIds.AddRange(p1.UnlockedTalismanIds);
		proSixXuanXuEntryInfo.EquippedTalismanIds.AddRange(p1.EquippedTalismanIds);
		proSixXuanXuEntryInfo.ClaimedDamageRewardStageIds.AddRange(p1.ClaimedDamageRewardStageIds);
		proSixXuanXuEntryInfo.LastRankScore = p1.LastRankScore;
		foreach (SixXuanXuLevelRecordInfo value in p1.LevelRecords.Values)
		{
			proSixXuanXuEntryInfo.LevelRecords.Add(_0024qfB(value));
		}
		return proSixXuanXuEntryInfo;
	}

	public static SixXuanXuEntryInfo _0024OfB(ProSixXuanXuEntryInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		SixXuanXuEntryInfo sixXuanXuEntryInfo = new SixXuanXuEntryInfo();
		sixXuanXuEntryInfo.EntryId = p1.EntryId;
		sixXuanXuEntryInfo.LastRankScore = p1.LastRankScore;
		foreach (int completedLevelId in p1.CompletedLevelIds)
		{
			sixXuanXuEntryInfo.CompletedLevelIds.Add(completedLevelId);
		}
		foreach (int unlockedTalismanId in p1.UnlockedTalismanIds)
		{
			sixXuanXuEntryInfo.UnlockedTalismanIds.Add(unlockedTalismanId);
		}
		foreach (int equippedTalismanId in p1.EquippedTalismanIds)
		{
			sixXuanXuEntryInfo.EquippedTalismanIds.Add(equippedTalismanId);
		}
		foreach (int claimedDamageRewardStageId in p1.ClaimedDamageRewardStageIds)
		{
			sixXuanXuEntryInfo.ClaimedDamageRewardStageIds.Add(claimedDamageRewardStageId);
		}
		foreach (ProSixXuanXuLevelRecordInfo levelRecord in p1.LevelRecords)
		{
			SixXuanXuLevelRecordInfo sixXuanXuLevelRecordInfo = _0024QfB(levelRecord);
			if (sixXuanXuLevelRecordInfo != null)
			{
				sixXuanXuEntryInfo.LevelRecords.set_Item(sixXuanXuLevelRecordInfo.LevelId, sixXuanXuLevelRecordInfo);
			}
		}
		return sixXuanXuEntryInfo;
	}

	public static ProSixXuanXuChallengeRecordInfo _0024pfB(SixXuanXuChallengeRecordInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProSixXuanXuChallengeRecordInfo proSixXuanXuChallengeRecordInfo = new ProSixXuanXuChallengeRecordInfo();
		proSixXuanXuChallengeRecordInfo.Damage = p1.Damage;
		foreach (CharSimpleInfo charInfo in p1.CharInfos)
		{
			proSixXuanXuChallengeRecordInfo.CharInfos.Add(_0024Vyb(charInfo));
		}
		proSixXuanXuChallengeRecordInfo.EquippedTalismanIds.AddRange(p1.EquippedTalismanIds);
		return proSixXuanXuChallengeRecordInfo;
	}

	public static SixXuanXuChallengeRecordInfo _0024PfB(ProSixXuanXuChallengeRecordInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		SixXuanXuChallengeRecordInfo sixXuanXuChallengeRecordInfo = new SixXuanXuChallengeRecordInfo();
		sixXuanXuChallengeRecordInfo.Damage = p1.Damage;
		foreach (ProCharSimpleInfo charInfo in p1.CharInfos)
		{
			sixXuanXuChallengeRecordInfo.CharInfos.Add(_0024vyb(charInfo));
		}
		foreach (int equippedTalismanId in p1.EquippedTalismanIds)
		{
			sixXuanXuChallengeRecordInfo.EquippedTalismanIds.Add(equippedTalismanId);
		}
		return sixXuanXuChallengeRecordInfo;
	}

	public static ProSixXuanXuLevelRecordInfo _0024qfB(SixXuanXuLevelRecordInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProSixXuanXuLevelRecordInfo
		{
			LevelId = p1.LevelId,
			Completed = p1.Completed,
			ChallengeRecord = _0024pfB(p1.ChallengeRecord)
		};
	}

	public static SixXuanXuLevelRecordInfo _0024QfB(ProSixXuanXuLevelRecordInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new SixXuanXuLevelRecordInfo
		{
			LevelId = p1.LevelId,
			Completed = p1.Completed,
			ChallengeRecord = _0024PfB(p1.ChallengeRecord)
		};
	}

	public static ProSixXuanXuRankDetailInfo _0024rfB(SixXuanXuRankDetailInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProSixXuanXuRankDetailInfo proSixXuanXuRankDetailInfo = new ProSixXuanXuRankDetailInfo();
		proSixXuanXuRankDetailInfo.EntryId = p1.EntryId;
		proSixXuanXuRankDetailInfo.UserId = p1.UserId;
		proSixXuanXuRankDetailInfo.TotalDamage = p1.TotalDamage;
		foreach (KeyValuePair<int, SixXuanXuChallengeRecordInfo> challengeRecord in p1.ChallengeRecords)
		{
			proSixXuanXuRankDetailInfo.ChallengeRecords.Add(new ProSixXuanXuChallengeRecordItem
			{
				LevelId = challengeRecord.Key,
				Record = _0024pfB(challengeRecord.Value)
			});
		}
		return proSixXuanXuRankDetailInfo;
	}

	public static SixXuanXuRankDetailInfo _0024RfB(ProSixXuanXuRankDetailInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		SixXuanXuRankDetailInfo sixXuanXuRankDetailInfo = new SixXuanXuRankDetailInfo();
		sixXuanXuRankDetailInfo.EntryId = p1.EntryId;
		sixXuanXuRankDetailInfo.UserId = p1.UserId;
		sixXuanXuRankDetailInfo.TotalDamage = p1.TotalDamage;
		foreach (ProSixXuanXuChallengeRecordItem challengeRecord in p1.ChallengeRecords)
		{
			if (challengeRecord != null)
			{
				sixXuanXuRankDetailInfo.ChallengeRecords.set_Item(challengeRecord.LevelId, _0024PfB(challengeRecord.Record));
			}
		}
		return sixXuanXuRankDetailInfo;
	}

	public static SixXuanXuBattleFinishResult _0024sfB(SixXuanXuBattleFinishAck p1)
	{
		if (p1 == null)
		{
			return null;
		}
		SixXuanXuBattleFinishResult sixXuanXuBattleFinishResult = new SixXuanXuBattleFinishResult();
		sixXuanXuBattleFinishResult.ErrCode = p1.Result;
		sixXuanXuBattleFinishResult.EntryId = p1.EntryId;
		sixXuanXuBattleFinishResult.LevelId = p1.LevelId;
		sixXuanXuBattleFinishResult.IsFirstComplete = p1.IsFirstComplete;
		sixXuanXuBattleFinishResult.IsRecordUpdated = p1.IsRecordUpdated;
		sixXuanXuBattleFinishResult.RankScore = p1.RankScore;
		sixXuanXuBattleFinishResult.Rewards.AddRange(_0024Zwb(p1.Rewards));
		sixXuanXuBattleFinishResult.UnlockedTalismanIds.AddRange(p1.UnlockedTalismanIds);
		sixXuanXuBattleFinishResult.ClaimedDamageRewardStageIds.AddRange(p1.ClaimedDamageRewardStageIds);
		sixXuanXuBattleFinishResult.UpdatedLevelRecord = _0024QfB(p1.LevelRecord);
		return sixXuanXuBattleFinishResult;
	}

	public static SouShenSelectCardInfo _0024SfB(ProSouShenSelectCardInfo p1)
	{
		SouShenSelectCardInfo souShenSelectCardInfo = new SouShenSelectCardInfo();
		foreach (ProSouShenCardPoolInfo cardPool in p1.CardPools)
		{
			SouShenCardPoolInfo souShenCardPoolInfo = _0024TfB(cardPool);
			souShenSelectCardInfo.CardPools.set_Item(souShenCardPoolInfo.Id, souShenCardPoolInfo);
		}
		foreach (ProDictionary item in p1.ContinuousSelectTimesWithoutRare)
		{
			souShenSelectCardInfo.ContinuousSelectTimesWithoutRare.set_Item((SouShenSelectCardPoolType)item.Key, item.Value);
		}
		return souShenSelectCardInfo;
	}

	public static ProSouShenSelectCardInfo _0024tfB(SouShenSelectCardInfo p1)
	{
		ProSouShenSelectCardInfo proSouShenSelectCardInfo = new ProSouShenSelectCardInfo();
		foreach (KeyValuePair<int, SouShenCardPoolInfo> cardPool in p1.CardPools)
		{
			ProSouShenCardPoolInfo item = _0024ufB(cardPool.Value);
			proSouShenSelectCardInfo.CardPools.Add(item);
		}
		foreach (KeyValuePair<SouShenSelectCardPoolType, int> item2 in p1.ContinuousSelectTimesWithoutRare)
		{
			ProDictionary proDictionary = new ProDictionary();
			proDictionary.Key = (int)item2.Key;
			proDictionary.Value = item2.Value;
			proSouShenSelectCardInfo.ContinuousSelectTimesWithoutRare.Add(proDictionary);
		}
		return proSouShenSelectCardInfo;
	}

	public static SouShenCardPoolInfo _0024TfB(ProSouShenCardPoolInfo p1)
	{
		return new SouShenCardPoolInfo(p1.PoolId)
		{
			SelectedTimes = p1.SelectedTimes,
			IsRareSelected = p1.IsRareSelected,
			LastSelectTime = new DateTime(p1.LastSelectTime)
		};
	}

	public static ProSouShenCardPoolInfo _0024ufB(SouShenCardPoolInfo p1)
	{
		return new ProSouShenCardPoolInfo
		{
			PoolId = p1.Id,
			SelectedTimes = p1.SelectedTimes,
			IsRareSelected = p1.IsRareSelected,
			LastSelectTime = p1.LastSelectTime.Ticks
		};
	}

	public static SouShenActiveTaskInfo _0024UfB(ProSouShenActiveTaskInfo p1)
	{
		return new SouShenActiveTaskInfo
		{
			GetActiveTaskTime = new DateTime(p1.GetActiveTaskTime),
			ActiveNumWhenGetReward = p1.ActiveNumWhenGetReward
		};
	}

	public static ProSouShenActiveTaskInfo _0024vfB(SouShenActiveTaskInfo p1)
	{
		return new ProSouShenActiveTaskInfo
		{
			GetActiveTaskTime = p1.GetActiveTaskTime.Ticks,
			ActiveNumWhenGetReward = p1.ActiveNumWhenGetReward
		};
	}

	public static SouShenGuildHallInfo _0024VfB(ProSouShenGuildHallInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		SouShenGuildHallInfo souShenGuildHallInfo = new SouShenGuildHallInfo();
		souShenGuildHallInfo.ResourceInited = p1.ResourceInited;
		if (p1.DLCTime > 0)
		{
			souShenGuildHallInfo.DLCTime = new SouShenTimeInfo(p1.DLCTime);
		}
		foreach (ProDictionary monsterCardId in p1.MonsterCardIds)
		{
			souShenGuildHallInfo.MonsterCardIds.set_Item(monsterCardId.Key, monsterCardId.Value);
		}
		foreach (ProDictionary spellCardId in p1.SpellCardIds)
		{
			souShenGuildHallInfo.SpellCardIds.set_Item(spellCardId.Key, spellCardId.Value);
		}
		foreach (ProSouShenCardGroupInfo cardGroup in p1.CardGroups)
		{
			SouShenCardGroupInfo souShenCardGroupInfo = _0024WfB(cardGroup);
			souShenGuildHallInfo.CardGroups.set_Item(souShenCardGroupInfo.GroupId, souShenCardGroupInfo);
		}
		foreach (ProSouShenGuildHallMonsterRefinerInfo onlinedMonsterRefiner in p1.OnlinedMonsterRefiners)
		{
			SouShenGuildHallMonsterRefinerInfo souShenGuildHallMonsterRefinerInfo = _0024ZfB(onlinedMonsterRefiner);
			souShenGuildHallInfo.OnlinedMonsterRefiners.set_Item(souShenGuildHallMonsterRefinerInfo.ID, souShenGuildHallMonsterRefinerInfo);
		}
		foreach (ProSouShenGuildHallMonsterRefinerInfo canOnlinedMonsterRefiner in p1.CanOnlinedMonsterRefiners)
		{
			SouShenGuildHallMonsterRefinerInfo souShenGuildHallMonsterRefinerInfo2 = _0024ZfB(canOnlinedMonsterRefiner);
			souShenGuildHallInfo.WaitOnlinedMonsterRefiners.set_Item(souShenGuildHallMonsterRefinerInfo2.ID, souShenGuildHallMonsterRefinerInfo2);
		}
		souShenGuildHallInfo.GuildHallMonsterRefinerLastFresh = new DateTime(p1.GuildHallMonsterRefinerLastFresh);
		foreach (ProSouShenBossChallengeInfo bossChallenge in p1.BossChallenges)
		{
			SouShenBossChallengeInfo souShenBossChallengeInfo = _0024AFB(bossChallenge);
			souShenGuildHallInfo.BossChallenges.set_Item(souShenBossChallengeInfo.Id, souShenBossChallengeInfo);
		}
		foreach (ProSouShenMissionNPCInfo missionNPC in p1.MissionNPCs)
		{
			SouShenMissionNPCInfo souShenMissionNPCInfo = _0024BFB(missionNPC);
			souShenGuildHallInfo.MissionNPCs.set_Item(souShenMissionNPCInfo.ID, souShenMissionNPCInfo);
		}
		souShenGuildHallInfo.BattleSelectCardGroupId = p1.BattleSelectCardGroupId;
		if (p1.PVPInfo != null)
		{
			souShenGuildHallInfo.PVPInfo.WeekFirstWinState = p1.PVPInfo.WeekFirstWinState;
			souShenGuildHallInfo.PVPInfo.WeekFirstWinDate = new DateTime(p1.PVPInfo.WeekFirstWinDate);
			foreach (ProSouShenPVPBattleReportInfo battleReport in p1.PVPInfo.BattleReports)
			{
				SouShenPVPBattleReportInfo item = _0024JFB(battleReport);
				souShenGuildHallInfo.PVPInfo.BattleReports.Add(item);
			}
		}
		return souShenGuildHallInfo;
	}

	public static ProSouShenGuildHallInfo _0024wfB(SouShenGuildHallInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProSouShenGuildHallInfo proSouShenGuildHallInfo = new ProSouShenGuildHallInfo();
		proSouShenGuildHallInfo.ResourceInited = p1.ResourceInited;
		if (p1.DLCTime != null)
		{
			proSouShenGuildHallInfo.DLCTime = p1.DLCTime._0024Hmb();
		}
		foreach (KeyValuePair<int, int> monsterCardId in p1.MonsterCardIds)
		{
			ProDictionary item = new ProDictionary
			{
				Key = monsterCardId.Key,
				Value = monsterCardId.Value
			};
			proSouShenGuildHallInfo.MonsterCardIds.Add(item);
		}
		foreach (KeyValuePair<int, int> spellCardId in p1.SpellCardIds)
		{
			ProDictionary item2 = new ProDictionary
			{
				Key = spellCardId.Key,
				Value = spellCardId.Value
			};
			proSouShenGuildHallInfo.SpellCardIds.Add(item2);
		}
		foreach (KeyValuePair<int, SouShenCardGroupInfo> cardGroup in p1.CardGroups)
		{
			ProSouShenCardGroupInfo item3 = _0024xfB(cardGroup.Value);
			proSouShenGuildHallInfo.CardGroups.Add(item3);
		}
		foreach (KeyValuePair<int, SouShenGuildHallMonsterRefinerInfo> onlinedMonsterRefiner in p1.OnlinedMonsterRefiners)
		{
			ProSouShenGuildHallMonsterRefinerInfo item4 = _0024aFB(onlinedMonsterRefiner.Value);
			proSouShenGuildHallInfo.OnlinedMonsterRefiners.Add(item4);
		}
		foreach (KeyValuePair<int, SouShenGuildHallMonsterRefinerInfo> waitOnlinedMonsterRefiner in p1.WaitOnlinedMonsterRefiners)
		{
			ProSouShenGuildHallMonsterRefinerInfo item5 = _0024aFB(waitOnlinedMonsterRefiner.Value);
			proSouShenGuildHallInfo.CanOnlinedMonsterRefiners.Add(item5);
		}
		proSouShenGuildHallInfo.GuildHallMonsterRefinerLastFresh = p1.GuildHallMonsterRefinerLastFresh.Ticks;
		foreach (KeyValuePair<int, SouShenBossChallengeInfo> bossChallenge in p1.BossChallenges)
		{
			ProSouShenBossChallengeInfo item6 = _0024bFB(bossChallenge.Value);
			proSouShenGuildHallInfo.BossChallenges.Add(item6);
		}
		foreach (KeyValuePair<int, SouShenMissionNPCInfo> missionNPC in p1.MissionNPCs)
		{
			ProSouShenMissionNPCInfo item7 = _0024cFB(missionNPC.Value);
			proSouShenGuildHallInfo.MissionNPCs.Add(item7);
		}
		proSouShenGuildHallInfo.BattleSelectCardGroupId = p1.BattleSelectCardGroupId;
		if (p1.PVPInfo != null)
		{
			if (proSouShenGuildHallInfo.PVPInfo == null)
			{
				proSouShenGuildHallInfo.PVPInfo = new ProSouShenPVPInfo();
			}
			proSouShenGuildHallInfo.PVPInfo.WeekFirstWinState = p1.PVPInfo.WeekFirstWinState;
			proSouShenGuildHallInfo.PVPInfo.WeekFirstWinDate = p1.PVPInfo.WeekFirstWinDate.Ticks;
			foreach (SouShenPVPBattleReportInfo battleReport in p1.PVPInfo.BattleReports)
			{
				ProSouShenPVPBattleReportInfo item8 = _0024kFB(battleReport);
				proSouShenGuildHallInfo.PVPInfo.BattleReports.Add(item8);
			}
		}
		return proSouShenGuildHallInfo;
	}

	public static SouShenCardGroupInfo _0024WfB(ProSouShenCardGroupInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = new SouShenCardGroupInfo();
		souShenCardGroupInfo.GroupId = p1.GroupId;
		souShenCardGroupInfo.GroupName = p1.GroupName;
		souShenCardGroupInfo.SortId = p1.SortId;
		souShenCardGroupInfo.MonsterRefinerId = p1.MonsterRefinerId;
		souShenCardGroupInfo.ReplaceMonsterRefinerId = p1.ReplaceMonsterRefinerId;
		souShenCardGroupInfo.MonsterRefinerSkinId = p1.MonsterRefinerSkinId;
		souShenCardGroupInfo.MonsterRefinerSkillIds.AddRange(p1.MonsterRefinerSkillIds);
		souShenCardGroupInfo.IsFixedCardSequence = p1.IsFixedCardSequence;
		foreach (ProSouShenCardGroupCharacterInfo characterCard in p1.CharacterCards)
		{
			SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = _0024XfB(characterCard);
			souShenCardGroupInfo.CharacterCards.set_Item(souShenCardGroupCharacterInfo.Id, souShenCardGroupCharacterInfo);
		}
		foreach (ProDictionary monsterCardId in p1.MonsterCardIds)
		{
			souShenCardGroupInfo.MonsterCardIds.set_Item(monsterCardId.Key, monsterCardId.Value);
		}
		foreach (ProDictionary spellCardId in p1.SpellCardIds)
		{
			souShenCardGroupInfo.SpellCardIds.set_Item(spellCardId.Key, spellCardId.Value);
		}
		return souShenCardGroupInfo;
	}

	public static ProSouShenCardGroupInfo _0024xfB(SouShenCardGroupInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProSouShenCardGroupInfo proSouShenCardGroupInfo = new ProSouShenCardGroupInfo();
		proSouShenCardGroupInfo.GroupId = p1.GroupId;
		proSouShenCardGroupInfo.GroupName = p1.GroupName;
		proSouShenCardGroupInfo.SortId = p1.SortId;
		proSouShenCardGroupInfo.MonsterRefinerId = p1.MonsterRefinerId;
		proSouShenCardGroupInfo.ReplaceMonsterRefinerId = p1.ReplaceMonsterRefinerId;
		proSouShenCardGroupInfo.MonsterRefinerSkillIds.AddRange(p1.MonsterRefinerSkillIds);
		proSouShenCardGroupInfo.MonsterRefinerSkinId = p1.MonsterRefinerSkinId;
		proSouShenCardGroupInfo.IsFixedCardSequence = p1.IsFixedCardSequence;
		foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in p1.CharacterCards)
		{
			ProSouShenCardGroupCharacterInfo item = _0024yfB(characterCard.Value);
			proSouShenCardGroupInfo.CharacterCards.Add(item);
		}
		foreach (KeyValuePair<int, int> monsterCardId in p1.MonsterCardIds)
		{
			ProDictionary item2 = new ProDictionary
			{
				Key = monsterCardId.Key,
				Value = monsterCardId.Value
			};
			proSouShenCardGroupInfo.MonsterCardIds.Add(item2);
		}
		foreach (KeyValuePair<int, int> spellCardId in p1.SpellCardIds)
		{
			ProDictionary item3 = new ProDictionary
			{
				Key = spellCardId.Key,
				Value = spellCardId.Value
			};
			proSouShenCardGroupInfo.SpellCardIds.Add(item3);
		}
		return proSouShenCardGroupInfo;
	}

	public static SouShenCardGroupCharacterInfo _0024XfB(ProSouShenCardGroupCharacterInfo p1)
	{
		SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = new SouShenCardGroupCharacterInfo();
		souShenCardGroupCharacterInfo.Id = p1.Id;
		souShenCardGroupCharacterInfo.ActiveSkillIds.AddRange(p1.ActiveSkillIds);
		souShenCardGroupCharacterInfo.PassiveSkillIds.AddRange(p1.PassiveSkillIds);
		souShenCardGroupCharacterInfo.SkinId = p1.SkinId;
		return souShenCardGroupCharacterInfo;
	}

	public static ProSouShenCardGroupCharacterInfo _0024yfB(SouShenCardGroupCharacterInfo p1)
	{
		ProSouShenCardGroupCharacterInfo proSouShenCardGroupCharacterInfo = new ProSouShenCardGroupCharacterInfo();
		proSouShenCardGroupCharacterInfo.Id = p1.Id;
		proSouShenCardGroupCharacterInfo.ActiveSkillIds.AddRange(p1.ActiveSkillIds);
		proSouShenCardGroupCharacterInfo.PassiveSkillIds.AddRange(p1.PassiveSkillIds);
		proSouShenCardGroupCharacterInfo.SkinId = p1.SkinId;
		return proSouShenCardGroupCharacterInfo;
	}

	public static SouShenCardGroupExportInfo _0024YfB(ProSouShenCardGroupExportInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		SouShenCardGroupExportInfo souShenCardGroupExportInfo = new SouShenCardGroupExportInfo();
		souShenCardGroupExportInfo.MonsterRefinerId = p1.MonsterRefinerId;
		souShenCardGroupExportInfo.MonsterRefinerSkillIds.AddRange(p1.MonsterRefinerSkillIds);
		foreach (ProSouShenCardGroupCharacterInfo characterCard in p1.CharacterCards)
		{
			SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = _0024XfB(characterCard);
			souShenCardGroupExportInfo.CharacterCards.set_Item(souShenCardGroupCharacterInfo.Id, souShenCardGroupCharacterInfo);
		}
		foreach (ProDictionary monsterCardId in p1.MonsterCardIds)
		{
			souShenCardGroupExportInfo.MonsterCardIds.set_Item(monsterCardId.Key, monsterCardId.Value);
		}
		foreach (ProDictionary spellCardId in p1.SpellCardIds)
		{
			souShenCardGroupExportInfo.SpellCardIds.set_Item(spellCardId.Key, spellCardId.Value);
		}
		return souShenCardGroupExportInfo;
	}

	public static ProSouShenCardGroupExportInfo _0024zfB(SouShenCardGroupExportInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProSouShenCardGroupExportInfo proSouShenCardGroupExportInfo = new ProSouShenCardGroupExportInfo();
		proSouShenCardGroupExportInfo.MonsterRefinerId = p1.MonsterRefinerId;
		proSouShenCardGroupExportInfo.MonsterRefinerSkillIds.AddRange(p1.MonsterRefinerSkillIds);
		foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in p1.CharacterCards)
		{
			ProSouShenCardGroupCharacterInfo item = _0024yfB(characterCard.Value);
			proSouShenCardGroupExportInfo.CharacterCards.Add(item);
		}
		foreach (KeyValuePair<int, int> monsterCardId in p1.MonsterCardIds)
		{
			ProDictionary item2 = new ProDictionary
			{
				Key = monsterCardId.Key,
				Value = monsterCardId.Value
			};
			proSouShenCardGroupExportInfo.MonsterCardIds.Add(item2);
		}
		foreach (KeyValuePair<int, int> spellCardId in p1.SpellCardIds)
		{
			ProDictionary item3 = new ProDictionary
			{
				Key = spellCardId.Key,
				Value = spellCardId.Value
			};
			proSouShenCardGroupExportInfo.SpellCardIds.Add(item3);
		}
		return proSouShenCardGroupExportInfo;
	}

	public static SouShenGuildHallMonsterRefinerInfo _0024ZfB(ProSouShenGuildHallMonsterRefinerInfo p1)
	{
		SouShenGuildHallMonsterRefinerInfo souShenGuildHallMonsterRefinerInfo = new SouShenGuildHallMonsterRefinerInfo(p3: new DateTime(p1.WeightRestoreTime), p1: p1.Id, p2: p1.RolledCardIds);
		if (souShenGuildHallMonsterRefinerInfo.GuildHallMonsterRefinerConf == null)
		{
			return null;
		}
		return souShenGuildHallMonsterRefinerInfo;
	}

	public static ProSouShenGuildHallMonsterRefinerInfo _0024aFB(SouShenGuildHallMonsterRefinerInfo p1)
	{
		ProSouShenGuildHallMonsterRefinerInfo proSouShenGuildHallMonsterRefinerInfo = new ProSouShenGuildHallMonsterRefinerInfo();
		proSouShenGuildHallMonsterRefinerInfo.Id = p1.ID;
		proSouShenGuildHallMonsterRefinerInfo.RolledCardIds.AddRange(p1.RolledCardIds);
		proSouShenGuildHallMonsterRefinerInfo.WeightRestoreTime = p1.WeightRestoreTime.Ticks;
		return proSouShenGuildHallMonsterRefinerInfo;
	}

	public static SouShenBossChallengeInfo _0024AFB(ProSouShenBossChallengeInfo p1)
	{
		SouShenBossChallengeInfo souShenBossChallengeInfo = new SouShenBossChallengeInfo(p1.Id, p1.Unlocked, p1.DamageMax);
		if (souShenBossChallengeInfo.BossChallengeInfoConf == null)
		{
			return null;
		}
		return souShenBossChallengeInfo;
	}

	public static ProSouShenBossChallengeInfo _0024bFB(SouShenBossChallengeInfo p1)
	{
		return new ProSouShenBossChallengeInfo
		{
			Id = p1.Id,
			Unlocked = p1.Unlocked,
			DamageMax = p1.DamageMax
		};
	}

	public static SouShenMissionNPCInfo _0024BFB(ProSouShenMissionNPCInfo p1)
	{
		return new SouShenMissionNPCInfo(p1.Id)
		{
			UnLocked = p1.Unlocked,
			Completed = p1.Completed
		};
	}

	public static ProSouShenMissionNPCInfo _0024cFB(SouShenMissionNPCInfo p1)
	{
		return new ProSouShenMissionNPCInfo
		{
			Id = p1.ID,
			Unlocked = p1.UnLocked,
			Completed = p1.Completed
		};
	}

	public static SouShenBattleResultInfo _0024CFB(ProSouShenBattleResultInfo p1)
	{
		SouShenBattleResultInfo souShenBattleResultInfo = new SouShenBattleResultInfo();
		souShenBattleResultInfo.FromGuildHall = p1.FromGuildHall;
		souShenBattleResultInfo.Param1 = p1.Param1;
		souShenBattleResultInfo.Param2 = p1.Param2;
		souShenBattleResultInfo.IsWin = p1.IsWin;
		souShenBattleResultInfo.BattleDamage = p1.BattleDamage;
		if (p1.DamageRewards.Count > 0)
		{
			souShenBattleResultInfo.DamageRewards.AddRange(p1.DamageRewards);
		}
		foreach (ProBagItemInfo reward in p1.Rewards)
		{
			BagItem bagItem = _0024Ywb(reward);
			if (bagItem != null)
			{
				souShenBattleResultInfo.Rewards.Add(bagItem);
			}
		}
		if (p1.RollCardIds.Count > 0)
		{
			souShenBattleResultInfo.RollCardIds.AddRange(p1.RollCardIds);
		}
		if (p1.GainAchievementIds.Count > 0)
		{
			souShenBattleResultInfo.GainAchievementIds.AddRange(p1.GainAchievementIds);
		}
		return souShenBattleResultInfo;
	}

	public static ProSouShenBattleResultInfo _0024dFB(SouShenBattleResultInfo p1)
	{
		ProSouShenBattleResultInfo proSouShenBattleResultInfo = new ProSouShenBattleResultInfo();
		proSouShenBattleResultInfo.FromGuildHall = p1.FromGuildHall;
		proSouShenBattleResultInfo.Param1 = p1.Param1;
		proSouShenBattleResultInfo.Param2 = p1.Param2;
		proSouShenBattleResultInfo.IsWin = p1.IsWin;
		proSouShenBattleResultInfo.BattleDamage = p1.BattleDamage;
		if (p1.DamageRewards.Count > 0)
		{
			proSouShenBattleResultInfo.DamageRewards.AddRange(p1.DamageRewards);
		}
		foreach (BagItem reward in p1.Rewards)
		{
			ProBagItemInfo proBagItemInfo = _0024zwb(reward);
			if (proBagItemInfo != null)
			{
				proSouShenBattleResultInfo.Rewards.Add(proBagItemInfo);
			}
		}
		if (p1.RollCardIds.Count > 0)
		{
			proSouShenBattleResultInfo.RollCardIds.AddRange(p1.RollCardIds);
		}
		if (p1.GainAchievementIds.Count > 0)
		{
			proSouShenBattleResultInfo.GainAchievementIds.AddRange(p1.GainAchievementIds);
		}
		return proSouShenBattleResultInfo;
	}

	public static BattleRecordSouShenCardExtraInfo _0024DFB(ProBattleRecordSouShenCardExtraInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BattleRecordSouShenCardExtraInfo battleRecordSouShenCardExtraInfo = new BattleRecordSouShenCardExtraInfo();
		foreach (ProSouShenCardRecord playerCardRecord in p1.PlayerCardRecords)
		{
			battleRecordSouShenCardExtraInfo.m_playerCardRecords.Add(_0024EFB(playerCardRecord));
		}
		return battleRecordSouShenCardExtraInfo;
	}

	public static ProBattleRecordSouShenCardExtraInfo _0024eFB(BattleRecordSouShenCardExtraInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProBattleRecordSouShenCardExtraInfo proBattleRecordSouShenCardExtraInfo = new ProBattleRecordSouShenCardExtraInfo();
		foreach (BattleRecordSouShenCardExtraInfo.SouShenCardRecord playerCardRecord in p1.m_playerCardRecords)
		{
			proBattleRecordSouShenCardExtraInfo.PlayerCardRecords.Add(_0024fFB(playerCardRecord));
		}
		return proBattleRecordSouShenCardExtraInfo;
	}

	public static BattleRecordSouShenCardExtraInfo.SouShenCardRecord _0024EFB(ProSouShenCardRecord p1)
	{
		BattleRecordSouShenCardExtraInfo.SouShenCardRecord souShenCardRecord = new BattleRecordSouShenCardExtraInfo.SouShenCardRecord();
		souShenCardRecord.ControllerId = (ControllerId)p1.ControllerId;
		souShenCardRecord.ExchangeCardList.AddRange(p1.ExchangeCardList);
		souShenCardRecord.InitHandCardList.AddRange(p1.InitHandCardList);
		souShenCardRecord.AfterExchangeHandCardList.AddRange(p1.AfterExchangeHandCardList);
		foreach (ProSouShenCardTurnRecord eachTurnCardRecord in p1.EachTurnCardRecordList)
		{
			souShenCardRecord.EachTurnCardRecordList.Add(_0024FFB(eachTurnCardRecord));
		}
		return souShenCardRecord;
	}

	public static ProSouShenCardRecord _0024fFB(BattleRecordSouShenCardExtraInfo.SouShenCardRecord p1)
	{
		ProSouShenCardRecord proSouShenCardRecord = new ProSouShenCardRecord();
		proSouShenCardRecord.ControllerId = (int)p1.ControllerId;
		proSouShenCardRecord.ExchangeCardList.AddRange(p1.ExchangeCardList);
		proSouShenCardRecord.InitHandCardList.AddRange(p1.InitHandCardList);
		proSouShenCardRecord.AfterExchangeHandCardList.AddRange(p1.AfterExchangeHandCardList);
		foreach (BattleRecordSouShenCardExtraInfo.SouShenCardTurnRecord eachTurnCardRecord in p1.EachTurnCardRecordList)
		{
			proSouShenCardRecord.EachTurnCardRecordList.Add(_0024gFB(eachTurnCardRecord));
		}
		return proSouShenCardRecord;
	}

	public static BattleRecordSouShenCardExtraInfo.SouShenCardTurnRecord _0024FFB(ProSouShenCardTurnRecord p1)
	{
		BattleRecordSouShenCardExtraInfo.SouShenCardTurnRecord souShenCardTurnRecord = new BattleRecordSouShenCardExtraInfo.SouShenCardTurnRecord();
		souShenCardTurnRecord.Turn = p1.Turn;
		souShenCardTurnRecord.RemainMana = p1.RemainMana;
		souShenCardTurnRecord.GetCards.AddRange(p1.GetCards);
		souShenCardTurnRecord.PlayCards.AddRange(p1.PlayCards);
		return souShenCardTurnRecord;
	}

	public static ProSouShenCardTurnRecord _0024gFB(BattleRecordSouShenCardExtraInfo.SouShenCardTurnRecord p1)
	{
		ProSouShenCardTurnRecord proSouShenCardTurnRecord = new ProSouShenCardTurnRecord();
		proSouShenCardTurnRecord.Turn = p1.Turn;
		proSouShenCardTurnRecord.RemainMana = p1.RemainMana;
		proSouShenCardTurnRecord.GetCards.AddRange(p1.GetCards);
		proSouShenCardTurnRecord.PlayCards.AddRange(p1.PlayCards);
		return proSouShenCardTurnRecord;
	}

	public static SouShenAchievementTypeInfo _0024GFB(ProSouShenAchieveTypeInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new SouShenAchievementTypeInfo
		{
			AchievementType = (SouShenAchieveType)p1.AchieveType,
			AchievementPoint = p1.AchievementPoint,
			IsRewardGained = p1.IsRewardGained
		};
	}

	public static ProSouShenAchieveTypeInfo _0024hFB(SouShenAchievementTypeInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProSouShenAchieveTypeInfo
		{
			AchieveType = (int)p1.AchievementType,
			AchievementPoint = p1.AchievementPoint,
			IsRewardGained = p1.IsRewardGained
		};
	}

	public static SouShenExploreClientData _0024HFB(ProSouShenExploreClientData p1)
	{
		return new SouShenExploreClientData
		{
			AreaId = p1.AreaId,
			PlaceId = p1.PlaceId,
			X = p1.X,
			Y = p1.Y,
			Z = p1.Z,
			Time = p1.Time
		};
	}

	public static ProSouShenExploreClientData _0024iFB(SouShenExploreClientData p1)
	{
		return new ProSouShenExploreClientData
		{
			AreaId = p1.AreaId,
			PlaceId = p1.PlaceId,
			X = p1.X,
			Y = p1.Y,
			Z = p1.Z,
			Time = p1.Time
		};
	}

	public static SouShenPVPAlterEffectInfo _0024IFB(ProSouShenPVPAlterEffectInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new SouShenPVPAlterEffectInfo(p2: new DateTime(p1.EndTime), p1: p1.Id);
	}

	public static ProSouShenPVPAlterEffectInfo _0024jFB(SouShenPVPAlterEffectInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProSouShenPVPAlterEffectInfo
		{
			Id = p1.EffectId,
			EndTime = p1.EndDate.Ticks
		};
	}

	public static SouShenPVPBattleReportInfo _0024JFB(ProSouShenPVPBattleReportInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new SouShenPVPBattleReportInfo
		{
			InstanceId = p1.InstanceId,
			CreateTime = p1.CreateTime,
			BattleReportVersion = p1.BattleReportVersion,
			BattleType = (BattleType)p1.BattleType,
			AttackerInfo = _0024lFB(p1.AttackerInfo),
			DefenderInfo = _0024lFB(p1.DefenderInfo),
			WinUserId = p1.WinUserId,
			BattleSceneId = p1.BattleSceneId
		};
	}

	public static ProSouShenPVPBattleReportInfo _0024kFB(SouShenPVPBattleReportInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProSouShenPVPBattleReportInfo
		{
			InstanceId = p1.InstanceId,
			CreateTime = p1.CreateTime,
			BattleReportVersion = p1.BattleReportVersion,
			BattleType = (int)p1.BattleType,
			AttackerInfo = _0024KFB(p1.AttackerInfo),
			DefenderInfo = _0024KFB(p1.DefenderInfo),
			WinUserId = p1.WinUserId,
			BattleSceneId = p1.BattleSceneId
		};
	}

	public static ProSouShenPVPPlayerSimpleInfo _0024KFB(SouShenPVPPlayerSimpleInfo p1)
	{
		ProSouShenPVPPlayerSimpleInfo proSouShenPVPPlayerSimpleInfo = new ProSouShenPVPPlayerSimpleInfo();
		proSouShenPVPPlayerSimpleInfo.SimpleInfo = new ProPlayerSimplestInfo();
		proSouShenPVPPlayerSimpleInfo.SimpleInfo.UserId = p1.UserId;
		proSouShenPVPPlayerSimpleInfo.SimpleInfo.PlayerName = p1.Name;
		proSouShenPVPPlayerSimpleInfo.SimpleInfo.HeadIcon = p1.HeadIcon;
		proSouShenPVPPlayerSimpleInfo.SimpleInfo.BattleShowIcon = p1.BattleShowIcon;
		proSouShenPVPPlayerSimpleInfo.SimpleInfo.PlayerLevel = p1.Level;
		proSouShenPVPPlayerSimpleInfo.SimpleInfo.EquipTitleId = p1.EquipTitle;
		return proSouShenPVPPlayerSimpleInfo;
	}

	public static SouShenPVPPlayerSimpleInfo _0024lFB(ProSouShenPVPPlayerSimpleInfo p1)
	{
		return new SouShenPVPPlayerSimpleInfo
		{
			UserId = p1.SimpleInfo.UserId,
			Name = p1.SimpleInfo.PlayerName,
			HeadIcon = p1.SimpleInfo.HeadIcon,
			BattleShowIcon = p1.SimpleInfo.BattleShowIcon,
			Level = p1.SimpleInfo.PlayerLevel,
			EquipTitle = p1.SimpleInfo.EquipTitleId
		};
	}

	public static SoulPlanInfo _0024LFB(ProSoulPlanInfo p1)
	{
		SoulPlanInfo soulPlanInfo = new SoulPlanInfo();
		soulPlanInfo.m_instanceId = p1.InstanceId;
		soulPlanInfo.m_name = p1.Name;
		for (int i = 0; i < soulPlanInfo.m_soulInstanceIds.Length && i < p1.SoulInstanceIds.Count; i++)
		{
			soulPlanInfo.m_soulInstanceIds[i] = p1.SoulInstanceIds.get_Item(i);
		}
		soulPlanInfo.m_soulInstanceIds = p1.SoulInstanceIds.ToArray();
		soulPlanInfo.m_isTop = p1.IsTop;
		return soulPlanInfo;
	}

	public static ProSoulPlanInfo _0024mFB(SoulPlanInfo p1)
	{
		ProSoulPlanInfo proSoulPlanInfo = new ProSoulPlanInfo();
		proSoulPlanInfo.InstanceId = p1.m_instanceId;
		proSoulPlanInfo.Name = p1.m_name;
		proSoulPlanInfo.SoulInstanceIds.AddRange(p1.m_soulInstanceIds);
		proSoulPlanInfo.IsTop = p1.m_isTop;
		return proSoulPlanInfo;
	}

	public static SoulFilterPlanInfo _0024MFB(ProSoulFilterPlanInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		SoulFilterPlanInfo soulFilterPlanInfo = new SoulFilterPlanInfo();
		soulFilterPlanInfo.Name = ((p1.Name != null) ? p1.Name.Trim() : null);
		soulFilterPlanInfo.NameIds.AddRange(p1.NameIds.Distinct());
		foreach (KeyValuePair<uint, int> filterInfo in p1.FilterInfos)
		{
			soulFilterPlanInfo.FilterInfos.Add(filterInfo.Key, (byte)filterInfo.Value);
		}
		return soulFilterPlanInfo;
	}

	public static ProSoulFilterPlanInfo _0024nFB(SoulFilterPlanInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProSoulFilterPlanInfo proSoulFilterPlanInfo = new ProSoulFilterPlanInfo();
		proSoulFilterPlanInfo.Name = p1.Name;
		proSoulFilterPlanInfo.NameIds.AddRange(p1.NameIds);
		foreach (KeyValuePair<uint, byte> filterInfo in p1.FilterInfos)
		{
			proSoulFilterPlanInfo.FilterInfos.Add(filterInfo.Key, filterInfo.Value);
		}
		return proSoulFilterPlanInfo;
	}

	public static ActorSignCultivateInfo _0024NFB(ProActorSignCultivateInfo p1)
	{
		ActorSignCultivateInfo.Builder builder = new ActorSignCultivateInfo.Builder(p1.ActorSign);
		builder._0024TMb(p1.Level)._0024uMb(p1.WeaponLevel)._0024UMb(p1.WeaponGrade)
			._0024vMb(p1.InnerPowerInfos)
			._0024VMb(p1.EquipInfos)
			._0024wMb(p1.StargazingInfos)
			._0024WMb(p1.BigStarStepInfos);
		return builder.ActorSignCultivateInfo;
	}

	public static ProActorSignCultivateInfo _0024oFB(ActorSignCultivateInfo p1)
	{
		ProActorSignCultivateInfo proActorSignCultivateInfo = new ProActorSignCultivateInfo();
		proActorSignCultivateInfo.ActorSign = p1.ActorSign;
		proActorSignCultivateInfo.Level = p1.Level;
		proActorSignCultivateInfo.WeaponLevel = p1.WeaponLevel;
		proActorSignCultivateInfo.WeaponGrade = p1.WeaponGrade;
		foreach (KeyValuePair<int, int> innerPowerInfo in p1.InnerPowerInfos)
		{
			proActorSignCultivateInfo.InnerPowerInfos.Add(innerPowerInfo.Key, innerPowerInfo.Value);
		}
		foreach (KeyValuePair<int, int> equipInfo in p1.EquipInfos)
		{
			proActorSignCultivateInfo.EquipInfos.Add(equipInfo.Key, equipInfo.Value);
		}
		proActorSignCultivateInfo.StargazingInfos.AddRange(p1.StargazingInfos);
		proActorSignCultivateInfo.BigStarStepInfos.AddRange(p1.BigStarStepInfos);
		return proActorSignCultivateInfo;
	}

	public static ProStorySummarySpecialItemInfo _0024OFB(StorySummarySpecialItemInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProStorySummarySpecialItemInfo
		{
			ItemId = p1.ItemId,
			TotalNums = p1.TotalNums,
			GotNums = p1.GotNums
		};
	}

	public static StorySummarySpecialItemInfo _0024pFB(ProStorySummarySpecialItemInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new StorySummarySpecialItemInfo
		{
			ItemId = p1.ItemId,
			TotalNums = p1.TotalNums,
			GotNums = p1.GotNums
		};
	}

	public static ProStorySummaryItemOfClientInfo _0024PFB(StorySummaryItemOfClientInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProStorySummaryItemOfClientInfo proStorySummaryItemOfClientInfo = new ProStorySummaryItemOfClientInfo();
		proStorySummaryItemOfClientInfo.ItemId = p1.ItemId;
		if (p1.SpecialItemInfos != null)
		{
			foreach (KeyValuePair<int, StorySummarySpecialItemInfo> specialItemInfo in p1.SpecialItemInfos)
			{
				ProStorySummarySpecialItemInfo proStorySummarySpecialItemInfo = _0024OFB(specialItemInfo.Value);
				if (proStorySummarySpecialItemInfo != null)
				{
					proStorySummaryItemOfClientInfo.SpecialItemInfos.Add(proStorySummarySpecialItemInfo);
				}
			}
		}
		proStorySummaryItemOfClientInfo.LevelTotals = p1.LevelTotals;
		proStorySummaryItemOfClientInfo.CompleteLevels = p1.CompleteLevels;
		return proStorySummaryItemOfClientInfo;
	}

	public static StorySummaryItemOfClientInfo _0024qFB(ProStorySummaryItemOfClientInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		StorySummaryItemOfClientInfo storySummaryItemOfClientInfo = new StorySummaryItemOfClientInfo(p1.ItemId);
		if (p1.SpecialItemInfos != null)
		{
			foreach (ProStorySummarySpecialItemInfo specialItemInfo in p1.SpecialItemInfos)
			{
				StorySummarySpecialItemInfo storySummarySpecialItemInfo = _0024pFB(specialItemInfo);
				if (storySummarySpecialItemInfo != null)
				{
					storySummaryItemOfClientInfo.SpecialItemInfos.set_Item(storySummarySpecialItemInfo.ItemId, storySummarySpecialItemInfo);
				}
			}
		}
		storySummaryItemOfClientInfo.LevelTotals = p1.LevelTotals;
		storySummaryItemOfClientInfo.CompleteLevels = p1.CompleteLevels;
		return storySummaryItemOfClientInfo;
	}

	public static Survey _0024QFB(ProSurvey p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new Survey
		{
			Id = p1.Id,
			Status = (SurveyStatus)p1.Status,
			StartTime = new DateTime(p1.StartTime),
			EndTime = new DateTime(p1.EndTime),
			StartLevel = p1.StartLevel,
			EndLevel = p1.EndLevel,
			IsHide = p1.IsHide
		};
	}

	public static ProSurvey _0024rFB(Survey p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProSurvey
		{
			Id = p1.Id,
			Status = (int)p1.Status,
			StartTime = p1.StartTime.Ticks,
			EndTime = p1.EndTime.Ticks,
			StartLevel = p1.StartLevel,
			EndLevel = p1.EndLevel,
			IsHide = p1.IsHide
		};
	}

	public static SwordCompetitionChapterInfo _0024RFB(ProSwordCompetitionChapterInfo p1)
	{
		SwordCompetitionChapterInfo swordCompetitionChapterInfo = new SwordCompetitionChapterInfo();
		swordCompetitionChapterInfo.ChapterId = p1.ChapterId;
		swordCompetitionChapterInfo.FinishedPointIds.AddRange(p1.FinishedPointIds);
		return swordCompetitionChapterInfo;
	}

	public static ProSwordCompetitionChapterInfo _0024sFB(SwordCompetitionChapterInfo p1)
	{
		ProSwordCompetitionChapterInfo proSwordCompetitionChapterInfo = new ProSwordCompetitionChapterInfo();
		proSwordCompetitionChapterInfo.ChapterId = p1.ChapterId;
		proSwordCompetitionChapterInfo.FinishedPointIds.AddRange(p1.FinishedPointIds);
		return proSwordCompetitionChapterInfo;
	}

	public static ProTaiWuXiShuaiEntryInfo _0024SFB(TaiWuXiShuaiEntryInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProTaiWuXiShuaiEntryInfo proTaiWuXiShuaiEntryInfo = new ProTaiWuXiShuaiEntryInfo();
		proTaiWuXiShuaiEntryInfo.EntryId = p1.EntryId;
		proTaiWuXiShuaiEntryInfo.CricketLuck = p1.CricketLuck;
		proTaiWuXiShuaiEntryInfo.CricketUidSeed = p1.CricketUidSeed;
		proTaiWuXiShuaiEntryInfo.HandbookRewardOfNum = p1.HandbookRewardOfNum;
		foreach (TaiWuXiShuaiCatchNodeState value in p1.CatchNodeStates.Values)
		{
			proTaiWuXiShuaiEntryInfo.CatchNodeStates.Add(_0024UFB(value));
		}
		foreach (TaiWuXiShuaiCricketInfo value2 in p1.CricketInfos.Values)
		{
			proTaiWuXiShuaiEntryInfo.CricketInfos.Add(_0024VFB(value2));
		}
		proTaiWuXiShuaiEntryInfo.CommonCricketUids.AddRange(p1.CommonCricketUids);
		foreach (TaiWuXiShuaiHandbookInfo handbookInfo in p1.HandbookInfos)
		{
			proTaiWuXiShuaiEntryInfo.HandbookInfos.Add(_0024WFB(handbookInfo));
		}
		foreach (KeyValuePair<int, int> toolInfo in p1.ToolInfos)
		{
			if (toolInfo.Key > 0 && toolInfo.Value > 0)
			{
				proTaiWuXiShuaiEntryInfo.ToolInfos.Add(_0024XFB(toolInfo.Key, toolInfo.Value));
			}
		}
		foreach (KeyValuePair<int, bool> passedMasterNodeId in p1.PassedMasterNodeIds)
		{
			proTaiWuXiShuaiEntryInfo.PassedMasterNodeIds.Add(new ProTaiWuXiShuaiMasterNodeState
			{
				MasterNodeId = passedMasterNodeId.Key,
				Passed = passedMasterNodeId.Value
			});
		}
		proTaiWuXiShuaiEntryInfo.ReceivedTreasureNodeIds.AddRange(p1.ReceivedTreasureNodeIds);
		proTaiWuXiShuaiEntryInfo.CurCaptureSeason = _0024TFB(p1.CurCaptureSeason);
		return proTaiWuXiShuaiEntryInfo;
	}

	public static TaiWuXiShuaiEntryInfo _0024tFB(ProTaiWuXiShuaiEntryInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = new TaiWuXiShuaiEntryInfo();
		taiWuXiShuaiEntryInfo.EntryId = p1.EntryId;
		taiWuXiShuaiEntryInfo.CricketLuck = p1.CricketLuck;
		taiWuXiShuaiEntryInfo.CricketUidSeed = p1.CricketUidSeed;
		taiWuXiShuaiEntryInfo.HandbookRewardOfNum = p1.HandbookRewardOfNum;
		foreach (ProTaiWuXiShuaiCatchNodeState catchNodeState in p1.CatchNodeStates)
		{
			TaiWuXiShuaiCatchNodeState taiWuXiShuaiCatchNodeState = _0024vFB(catchNodeState);
			if (taiWuXiShuaiCatchNodeState != null)
			{
				taiWuXiShuaiEntryInfo.CatchNodeStates.set_Item(taiWuXiShuaiCatchNodeState.CatchNodeId, taiWuXiShuaiCatchNodeState);
			}
		}
		foreach (ProTaiWuXiShuaiCricketInfo cricketInfo in p1.CricketInfos)
		{
			TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = _0024wFB(cricketInfo);
			if (taiWuXiShuaiCricketInfo != null)
			{
				taiWuXiShuaiEntryInfo.CricketInfos.set_Item(taiWuXiShuaiCricketInfo.CricketUid, taiWuXiShuaiCricketInfo);
			}
		}
		taiWuXiShuaiEntryInfo.CommonCricketUids.Clear();
		taiWuXiShuaiEntryInfo.CommonCricketUids.AddRange(p1.CommonCricketUids);
		foreach (ProTaiWuXiShuaiHandbookInfo handbookInfo in p1.HandbookInfos)
		{
			taiWuXiShuaiEntryInfo.HandbookInfos.Add(_0024xFB(handbookInfo));
		}
		foreach (ProTaiWuXiShuaiToolInfo toolInfo in p1.ToolInfos)
		{
			if (toolInfo != null && toolInfo.ToolId > 0 && toolInfo.Count > 0)
			{
				taiWuXiShuaiEntryInfo.ToolInfos.set_Item(toolInfo.ToolId, toolInfo.Count);
			}
		}
		foreach (ProTaiWuXiShuaiMasterNodeState passedMasterNodeId in p1.PassedMasterNodeIds)
		{
			if (passedMasterNodeId != null && passedMasterNodeId.MasterNodeId > 0)
			{
				taiWuXiShuaiEntryInfo.PassedMasterNodeIds.set_Item(passedMasterNodeId.MasterNodeId, passedMasterNodeId.Passed);
			}
		}
		foreach (int receivedTreasureNodeId in p1.ReceivedTreasureNodeIds)
		{
			taiWuXiShuaiEntryInfo.ReceivedTreasureNodeIds.Add(receivedTreasureNodeId);
		}
		taiWuXiShuaiEntryInfo.CurCaptureSeason = _0024uFB(p1.CurCaptureSeason);
		return taiWuXiShuaiEntryInfo;
	}

	public static ProTaiWuXiShuaiCaptureSessionInfo _0024TFB(TaiWuXiShuaiCaptureSessionInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProTaiWuXiShuaiCaptureSessionInfo proTaiWuXiShuaiCaptureSessionInfo = new ProTaiWuXiShuaiCaptureSessionInfo
		{
			SessionId = p1.SessionId,
			EntryId = p1.EntryId,
			MapId = p1.MapId,
			CatchNodeId = p1.CatchNodeId,
			StartTime = p1.StartTime,
			EndTime = p1.EndTime,
			State = (int)p1.State,
			SettledGridIndex = p1.SettledGridIndex
		};
		if (p1.GridInfos != null)
		{
			foreach (TaiWuXiShuaiCaptureGridInfo gridInfo in p1.GridInfos)
			{
				proTaiWuXiShuaiCaptureSessionInfo.GridInfos.Add(_0024yFB(gridInfo));
			}
		}
		if (p1.UsedToolCounts != null)
		{
			foreach (KeyValuePair<int, int> usedToolCount in p1.UsedToolCounts)
			{
				proTaiWuXiShuaiCaptureSessionInfo.UsedToolInfos.Add(new ProTaiWuXiShuaiCaptureToolUseInfo
				{
					ToolId = usedToolCount.Key,
					Count = usedToolCount.Value
				});
			}
		}
		return proTaiWuXiShuaiCaptureSessionInfo;
	}

	public static TaiWuXiShuaiCaptureSessionInfo _0024uFB(ProTaiWuXiShuaiCaptureSessionInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		TaiWuXiShuaiCaptureSessionInfo taiWuXiShuaiCaptureSessionInfo = new TaiWuXiShuaiCaptureSessionInfo
		{
			SessionId = p1.SessionId,
			EntryId = p1.EntryId,
			MapId = p1.MapId,
			CatchNodeId = p1.CatchNodeId,
			StartTime = p1.StartTime,
			EndTime = p1.EndTime,
			State = (TaiWuXiShuaiCaptureSessionState)p1.State,
			SettledGridIndex = p1.SettledGridIndex
		};
		foreach (ProTaiWuXiShuaiCaptureGridInfo gridInfo in p1.GridInfos)
		{
			TaiWuXiShuaiCaptureGridInfo taiWuXiShuaiCaptureGridInfo = _0024YFB(gridInfo);
			if (taiWuXiShuaiCaptureGridInfo != null)
			{
				taiWuXiShuaiCaptureSessionInfo.GridInfos.Add(taiWuXiShuaiCaptureGridInfo);
			}
		}
		foreach (ProTaiWuXiShuaiCaptureToolUseInfo usedToolInfo in p1.UsedToolInfos)
		{
			if (usedToolInfo != null && usedToolInfo.ToolId > 0 && usedToolInfo.Count > 0)
			{
				taiWuXiShuaiCaptureSessionInfo.UsedToolCounts.set_Item(usedToolInfo.ToolId, usedToolInfo.Count);
			}
		}
		return taiWuXiShuaiCaptureSessionInfo;
	}

	public static ProTaiWuXiShuaiCatchNodeState _0024UFB(TaiWuXiShuaiCatchNodeState p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProTaiWuXiShuaiCatchNodeState
		{
			CatchNodeId = p1.CatchNodeId,
			CurrentCount = p1.CurrentCount,
			LastRecoverTime = p1.LastRecoverTime
		};
	}

	public static TaiWuXiShuaiCatchNodeState _0024vFB(ProTaiWuXiShuaiCatchNodeState p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new TaiWuXiShuaiCatchNodeState
		{
			CatchNodeId = p1.CatchNodeId,
			CurrentCount = p1.CurrentCount,
			LastRecoverTime = p1.LastRecoverTime
		};
	}

	public static ProTaiWuXiShuaiCricketInfo _0024VFB(TaiWuXiShuaiCricketInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProTaiWuXiShuaiCricketInfo
		{
			CricketUid = p1.CricketUid,
			CricketType = (int)p1.CricketType,
			ColorId = p1.ColorId,
			PartId = p1.PartId,
			SpecialId = p1.SpecialId,
			Grade = p1.Grade,
			Identified = p1.Identified,
			GotTime = _0024cgB(p1.GotTime),
			FromCatchNodeId = p1.FromCatchNodeId,
			FromCatchPointId = p1.FromCatchPointId
		};
	}

	public static TaiWuXiShuaiCricketInfo _0024wFB(ProTaiWuXiShuaiCricketInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new TaiWuXiShuaiCricketInfo
		{
			CricketUid = p1.CricketUid,
			CricketType = (TaiWuXiShuaiCricketType)p1.CricketType,
			ColorId = p1.ColorId,
			PartId = p1.PartId,
			SpecialId = p1.SpecialId,
			Grade = p1.Grade,
			Identified = p1.Identified,
			GotTime = _0024CgB(p1.GotTime),
			FromCatchNodeId = p1.FromCatchNodeId,
			FromCatchPointId = p1.FromCatchPointId
		};
	}

	public static ProTaiWuXiShuaiHandbookInfo _0024WFB(TaiWuXiShuaiHandbookInfo p1)
	{
		return new ProTaiWuXiShuaiHandbookInfo
		{
			CricketType = (int)p1.CricketType,
			ColorId = p1.ColorId,
			PartId = p1.PartId,
			SpecialId = p1.SpecialId,
			Count = p1.Count,
			Grade = p1.Grade,
			FirstGotTime = p1.FirstGotTime
		};
	}

	public static TaiWuXiShuaiHandbookInfo _0024xFB(ProTaiWuXiShuaiHandbookInfo p1)
	{
		if (p1 == null)
		{
			return default;
		}
		return new TaiWuXiShuaiHandbookInfo
		{
			CricketType = (TaiWuXiShuaiCricketType)p1.CricketType,
			ColorId = p1.ColorId,
			PartId = p1.PartId,
			SpecialId = p1.SpecialId,
			Count = p1.Count,
			Grade = p1.Grade,
			FirstGotTime = p1.FirstGotTime
		};
	}

	private static ProTaiWuXiShuaiToolInfo _0024XFB(int p1, int p2)
	{
		return new ProTaiWuXiShuaiToolInfo
		{
			ToolId = p1,
			Count = p2
		};
	}

	public static ProTaiWuXiShuaiCaptureGridInfo _0024yFB(TaiWuXiShuaiCaptureGridInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProTaiWuXiShuaiCaptureGridInfo
		{
			GridIndex = p1.GridIndex,
			CatchPointId = p1.CatchPointId,
			IsKingGrid = p1.IsKingGrid,
			CricketInfo = _0024VFB(p1.CricketInfo),
			ColorRevealed = p1.ColorRevealed,
			BestRevealed = p1.BestRevealed
		};
	}

	public static TaiWuXiShuaiCaptureGridInfo _0024YFB(ProTaiWuXiShuaiCaptureGridInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new TaiWuXiShuaiCaptureGridInfo
		{
			GridIndex = p1.GridIndex,
			CatchPointId = p1.CatchPointId,
			IsKingGrid = p1.IsKingGrid,
			CricketInfo = _0024wFB(p1.CricketInfo),
			ColorRevealed = p1.ColorRevealed,
			BestRevealed = p1.BestRevealed
		};
	}

	public static ProTaiWuXiShuaiBattleSettlementResult _0024zFB(TaiWuXiShuaiBattleSettlementResult p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProTaiWuXiShuaiBattleSettlementResult proTaiWuXiShuaiBattleSettlementResult = new ProTaiWuXiShuaiBattleSettlementResult
		{
			IsWin = p1.IsWin,
			SelfWinCount = p1.SelfWinCount,
			EnemyWinCount = p1.EnemyWinCount,
			CompletedMatchCount = p1.CompletedMatchCount
		};
		foreach (TaiWuXiShuaiBattleSettlementMatchInfo matchInfo in p1.MatchInfos)
		{
			proTaiWuXiShuaiBattleSettlementResult.MatchInfos.Add(_0024ZFB(matchInfo));
		}
		return proTaiWuXiShuaiBattleSettlementResult;
	}

	public static ProTaiWuXiShuaiBattleSettlementMatchInfo _0024ZFB(TaiWuXiShuaiBattleSettlementMatchInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProTaiWuXiShuaiBattleSettlementMatchInfo
		{
			MatchIndex = p1.MatchIndex,
			SelfCricketUid = p1.SelfCricketUid,
			EnemyCricketIndex = p1.EnemyCricketIndex,
			IsSelfWin = p1.IsSelfWin,
			EndReason = (int)p1.EndReason
		};
	}

	public static TaiWuXiShuaiBattleSettlementResult _0024agB(ProTaiWuXiShuaiBattleSettlementResult p1)
	{
		if (p1 == null)
		{
			return null;
		}
		TaiWuXiShuaiBattleSettlementResult taiWuXiShuaiBattleSettlementResult = new TaiWuXiShuaiBattleSettlementResult
		{
			IsWin = p1.IsWin,
			SelfWinCount = p1.SelfWinCount,
			EnemyWinCount = p1.EnemyWinCount,
			CompletedMatchCount = p1.CompletedMatchCount
		};
		foreach (ProTaiWuXiShuaiBattleSettlementMatchInfo matchInfo in p1.MatchInfos)
		{
			taiWuXiShuaiBattleSettlementResult.MatchInfos.Add(_0024AgB(matchInfo));
		}
		return taiWuXiShuaiBattleSettlementResult;
	}

	public static TaiWuXiShuaiBattleSettlementMatchInfo _0024AgB(ProTaiWuXiShuaiBattleSettlementMatchInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new TaiWuXiShuaiBattleSettlementMatchInfo
		{
			MatchIndex = p1.MatchIndex,
			SelfCricketUid = p1.SelfCricketUid,
			EnemyCricketIndex = p1.EnemyCricketIndex,
			IsSelfWin = p1.IsSelfWin,
			EndReason = (TaiWuXiShuaiBattleEndReason)p1.EndReason
		};
	}

	public static ProTaiWuXiShuaiBattleCalcResult _0024bgB(TaiWuXiShuaiBattleCalcResult p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProTaiWuXiShuaiBattleCalcResult proTaiWuXiShuaiBattleCalcResult = new ProTaiWuXiShuaiBattleCalcResult();
		if (p1.SettlementResult != null)
		{
			proTaiWuXiShuaiBattleCalcResult.SettlementResult = _0024zFB(p1.SettlementResult);
		}
		if (p1.ReplayResult != null && p1.ReplayResult.SelfCrickets != null)
		{
			foreach (TaiWuXiShuaiBattleCricketSnapshot selfCricket in p1.ReplayResult.SelfCrickets)
			{
				if (selfCricket != null)
				{
					proTaiWuXiShuaiBattleCalcResult.SelfCricketUids.Add(selfCricket.CricketUid);
				}
			}
		}
		return proTaiWuXiShuaiBattleCalcResult;
	}

	public static TaiWuXiShuaiBattleCalcResult _0024BgB(ProTaiWuXiShuaiBattleCalcResult p1)
	{
		if (p1 == null)
		{
			return null;
		}
		TaiWuXiShuaiBattleCalcResult taiWuXiShuaiBattleCalcResult = new TaiWuXiShuaiBattleCalcResult
		{
			SettlementResult = _0024agB(p1.SettlementResult)
		};
		foreach (long selfCricketUid in p1.SelfCricketUids)
		{
			taiWuXiShuaiBattleCalcResult.ReplayResult.SelfCrickets.Add(new TaiWuXiShuaiBattleCricketSnapshot
			{
				CricketUid = selfCricketUid
			});
		}
		return taiWuXiShuaiBattleCalcResult;
	}

	private static int _0024cgB(DateTime p1)
	{
		if (p1 == default(DateTime))
		{
			return 0;
		}
		return (int)(((p1.Kind == DateTimeKind.Utc) ? p1 : p1.ToUniversalTime()) - _0024hCb).TotalSeconds;
	}

	private static DateTime _0024CgB(int p1)
	{
		if (p1 > 0)
		{
			return _0024hCb.AddSeconds(p1);
		}
		return default;
	}

	public static TeamSetting _0024dgB(ProTeamSetting p1)
	{
		return new TeamSetting
		{
			JoinMaxLevel = p1.JoinMaxLevel,
			JoinMinLevel = p1.JoinMinLevel,
			Authority = (TeamAuthority)p1.Authority,
			GuildId = p1.GuildId
		};
	}

	public static ProTeamSetting _0024DgB(TeamSetting p1)
	{
		return new ProTeamSetting
		{
			JoinMaxLevel = p1.JoinMaxLevel,
			JoinMinLevel = p1.JoinMinLevel,
			Authority = (int)p1.Authority,
			GuildId = p1.GuildId
		};
	}

	public static JoinTeamInfo _0024egB(ProJoinTeamInfo p1)
	{
		JoinTeamInfo joinTeamInfo = new JoinTeamInfo();
		joinTeamInfo.GuildId = p1.GuildId;
		joinTeamInfo.PlayerLevel = p1.PlayerLevel;
		joinTeamInfo.FriendList.AddRange(p1.Friends);
		return joinTeamInfo;
	}

	public static ProJoinTeamInfo _0024EgB(JoinTeamInfo p1)
	{
		ProJoinTeamInfo proJoinTeamInfo = new ProJoinTeamInfo();
		proJoinTeamInfo.GuildId = p1.GuildId;
		proJoinTeamInfo.PlayerLevel = p1.PlayerLevel;
		proJoinTeamInfo.Friends.AddRange(p1.FriendList);
		return proJoinTeamInfo;
	}

	public static SectionTeamMember _0024fgB(ProTeamMember p1)
	{
		return new SectionTeamMember
		{
			Summary = _0024xaB(p1.Summary),
			Position = p1.Position,
			IsReady = p1.IsReady
		};
	}

	public static ProTeamMember _0024FgB(ISectionTeamMember p1)
	{
		return new ProTeamMember
		{
			Summary = _0024WaB(p1.Summary),
			Position = p1.Position,
			IsReady = p1.IsReady
		};
	}

	public static TeamMemberPositionInfo _0024ggB(ProTeamMemberPositionInfo p1)
	{
		return new TeamMemberPositionInfo
		{
			Position = p1.Position,
			UserId = p1.UserId
		};
	}

	public static ProTeamMemberPositionInfo _0024GgB(TeamMemberPositionInfo p1)
	{
		return new ProTeamMemberPositionInfo
		{
			Position = p1.Position,
			UserId = p1.UserId
		};
	}

	public static TeamInviteInfo _0024hgB(ProTeamInviteInfo p1)
	{
		return new TeamInviteInfo
		{
			Inviter = _0024fgB(p1.Inviter),
			SectionId = p1.SectionId,
			TeamInstanceId = p1.TeamInstanceId,
			GameFunctionType = (GameFunctionType)p1.GameFunctionType,
			TimeOut = new DateTime(p1.TimeOut)
		};
	}

	public static ProTeamInviteInfo _0024HgB(TeamInviteInfo p1)
	{
		return new ProTeamInviteInfo
		{
			Inviter = _0024FgB(p1.Inviter),
			SectionId = p1.SectionId,
			TeamInstanceId = p1.TeamInstanceId,
			GameFunctionType = (int)p1.GameFunctionType,
			TimeOut = p1.TimeOut.Ticks
		};
	}

	public static SectionTeam _0024igB(ProTeam p1)
	{
		int p2 = 3;
		SectionTeam sectionTeam = new SectionTeam(p1.TeamInstanceId, p2, (GameFunctionType)p1.GameFunctionType, p1.SectionId);
		foreach (ProTeamMember member in p1.Members)
		{
			sectionTeam._0024bjd(_0024fgB(member));
		}
		sectionTeam.Setting = _0024dgB(p1.Setting);
		sectionTeam._0024ljd(p1.LeaderUserId, p2: false);
		sectionTeam.LeaderKickOutTime = new DateTime(p1.LeaderKickOutTime);
		return sectionTeam;
	}

	public static ProTeam _0024IgB(ISectionTeam p1)
	{
		ProTeam proTeam = new ProTeam
		{
			GameFunctionType = (int)p1.FunctionType,
			SectionId = p1.SectionId,
			TeamInstanceId = p1.InstanceId,
			LeaderUserId = p1._0024Ljd().UserId,
			LeaderKickOutTime = p1.LeaderKickOutTime.Ticks
		};
		proTeam.Setting = _0024DgB(p1.Setting);
		foreach (ISectionTeamMember item in p1._0024Djd())
		{
			proTeam.Members.Add(_0024FgB(item as SectionTeamMember));
		}
		return proTeam;
	}

	public static TearlessGateGameInfo _0024jgB(ProTearlessGateGameInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		TearlessGateGameInfo tearlessGateGameInfo = new TearlessGateGameInfo
		{
			GameConfId = p1.GameConfId,
			CurLevelIndex = p1.CurLevelIndex,
			Level = p1.Level,
			TotalLevel = p1.TotalLevel,
			FatigueValue = p1.FatigueValue,
			MaxFatigueValue = p1.MaxFatigueValue,
			StatInfo = _0024kgB(p1.StatInfo),
			ResidentShopInfo = _0024mgB(p1.ResidentShopInfo),
			FabaoEnergy = p1.FabaoEnergy
		};
		if (p1.LevelInfos != null && p1.LevelInfos.Count > 0)
		{
			foreach (ProTearlessGateLevelInfo levelInfo in p1.LevelInfos)
			{
				if (levelInfo == null)
				{
					break;
				}
				tearlessGateGameInfo.LevelInfos.Add(_0024lgB(levelInfo));
			}
		}
		foreach (int deadCharId in p1.DeadCharIds)
		{
			tearlessGateGameInfo.DeadCharIds.Add(deadCharId);
		}
		tearlessGateGameInfo.UsedBattleActiveItems.AddRange(p1.UsedBattleActiveItems);
		foreach (KeyValuePair<int, ProTearlessGateStatInfo> item in p1.LevelStatInfo)
		{
			if (item.Value != null)
			{
				tearlessGateGameInfo.LevelStatInfo.Add(item.Key, _0024kgB(item.Value));
			}
		}
		tearlessGateGameInfo.UsedFaBaoList.AddRange(p1.UsedFaBaoList);
		return tearlessGateGameInfo;
	}

	public static ProTearlessGateGameInfo _0024JgB(TearlessGateGameInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProTearlessGateGameInfo proTearlessGateGameInfo = new ProTearlessGateGameInfo
		{
			GameConfId = p1.GameConfId,
			CurLevelIndex = p1.CurLevelIndex,
			Level = p1.Level,
			TotalLevel = p1.TotalLevel,
			FatigueValue = p1.FatigueValue,
			MaxFatigueValue = p1.MaxFatigueValue,
			StatInfo = _0024KgB(p1.StatInfo),
			ResidentShopInfo = _0024MgB(p1.ResidentShopInfo),
			FabaoEnergy = p1.FabaoEnergy
		};
		if (p1.LevelInfos != null && p1.LevelInfos.Count > 0)
		{
			foreach (TearlessGateLevelInfo levelInfo in p1.LevelInfos)
			{
				if (levelInfo == null)
				{
					break;
				}
				proTearlessGateGameInfo.LevelInfos.Add(_0024LgB(levelInfo));
			}
		}
		proTearlessGateGameInfo.DeadCharIds.AddRange(p1.DeadCharIds);
		proTearlessGateGameInfo.UsedBattleActiveItems.AddRange(p1.UsedBattleActiveItems);
		foreach (KeyValuePair<int, TearlessGateStatInfo> item in p1.LevelStatInfo)
		{
			if (item.Value != null)
			{
				proTearlessGateGameInfo.LevelStatInfo.Add(item.Key, _0024KgB(item.Value));
			}
		}
		proTearlessGateGameInfo.UsedFaBaoList.AddRange(p1.UsedFaBaoList);
		return proTearlessGateGameInfo;
	}

	public static TearlessGateStatInfo _0024kgB(ProTearlessGateStatInfo p1)
	{
		if (p1 == null)
		{
			return new TearlessGateStatInfo();
		}
		TearlessGateStatInfo tearlessGateStatInfo = new TearlessGateStatInfo();
		if (p1.SingleData != null)
		{
			foreach (KeyValuePair<int, int> singleDatum in p1.SingleData)
			{
				tearlessGateStatInfo.SingleData.Add((TearlessGateStatType)singleDatum.Key, singleDatum.Value);
			}
		}
		if (p1.KeyValueData != null)
		{
			foreach (KeyValuePair<int, ProTearlessGateStatDictionary> keyValueDatum in p1.KeyValueData)
			{
				if (keyValueDatum.Value == null || keyValueDatum.Value.KeyValuePair == null)
				{
					continue;
				}
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				foreach (KeyValuePair<int, int> item in keyValueDatum.Value.KeyValuePair)
				{
					dictionary.Add(item.Key, item.Value);
				}
				tearlessGateStatInfo.KeyValueData.Add((TearlessGateStatType)keyValueDatum.Key, dictionary);
			}
		}
		return tearlessGateStatInfo;
	}

	public static ProTearlessGateStatInfo _0024KgB(TearlessGateStatInfo p1)
	{
		if (p1 == null)
		{
			return new ProTearlessGateStatInfo();
		}
		ProTearlessGateStatInfo proTearlessGateStatInfo = new ProTearlessGateStatInfo();
		if (p1.SingleData != null)
		{
			foreach (KeyValuePair<TearlessGateStatType, int> singleDatum in p1.SingleData)
			{
				proTearlessGateStatInfo.SingleData.Add((int)singleDatum.Key, singleDatum.Value);
			}
		}
		if (p1.KeyValueData != null)
		{
			foreach (KeyValuePair<TearlessGateStatType, Dictionary<int, int>> keyValueDatum in p1.KeyValueData)
			{
				if (keyValueDatum.Value == null)
				{
					continue;
				}
				ProTearlessGateStatDictionary proTearlessGateStatDictionary = new ProTearlessGateStatDictionary();
				foreach (KeyValuePair<int, int> item in keyValueDatum.Value)
				{
					proTearlessGateStatDictionary.KeyValuePair.Add(item.Key, item.Value);
				}
				proTearlessGateStatInfo.KeyValueData.Add((int)keyValueDatum.Key, proTearlessGateStatDictionary);
			}
		}
		return proTearlessGateStatInfo;
	}

	public static TearlessGateLevelInfo _0024lgB(ProTearlessGateLevelInfo p1)
	{
		ConfigDataTearlessGateLevelGenInfo configDataTearlessGateLevelGenInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateLevelGenInfo(p1.LevelGenConfId);
		if (configDataTearlessGateLevelGenInfo == null)
		{
			return null;
		}
		ConfigDataTearlessGateLevelGroundInfo configDataTearlessGateLevelGroundInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateLevelGroundInfo(configDataTearlessGateLevelGenInfo.GroundId);
		if (((configDataTearlessGateLevelGroundInfo != null && configDataTearlessGateLevelGroundInfo.RowCount * configDataTearlessGateLevelGroundInfo.ColumnCount != 0) ? 1 : 0) <= (false ? 1 : 0))
		{
			return null;
		}
		TearlessGateLevelInfo tearlessGateLevelInfo = new TearlessGateLevelInfo(p1.LevelConfId, p1.LevelGenConfId, configDataTearlessGateLevelGroundInfo.RowCount, configDataTearlessGateLevelGroundInfo.ColumnCount);
		foreach (ProTearlessGateGridInfo grid in p1.Grids)
		{
			if (grid != null && grid.Pos != null)
			{
				tearlessGateLevelInfo.GridInfos[grid.Pos.X, grid.Pos.Y] = _0024ngB(grid);
			}
		}
		for (int i = 0; i < configDataTearlessGateLevelGroundInfo.RowCount; i++)
		{
			for (int j = 0; j < configDataTearlessGateLevelGroundInfo.ColumnCount; j++)
			{
				if (tearlessGateLevelInfo.GridInfos[i, j] == null)
				{
					tearlessGateLevelInfo.GridInfos[i, j] = new TearlessGateGridInfo
					{
						Pos = new Grid2D(i, j),
						EventId = -1,
						GridType = TearlessGateGridType.Invalid
					};
				}
			}
		}
		tearlessGateLevelInfo.BufIds.AddRange(p1.BufIds);
		return tearlessGateLevelInfo;
	}

	public static ProTearlessGateLevelInfo _0024LgB(TearlessGateLevelInfo p1)
	{
		ProTearlessGateLevelInfo proTearlessGateLevelInfo = new ProTearlessGateLevelInfo
		{
			LevelConfId = p1.LevelConfId,
			LevelGenConfId = p1.GenConfId
		};
		TearlessGateGridInfo[,] gridInfos = p1.GridInfos;
		foreach (TearlessGateGridInfo tearlessGateGridInfo in gridInfos)
		{
			if (tearlessGateGridInfo != null && tearlessGateGridInfo.GridState >= TearlessGateGridState.Reveal)
			{
				proTearlessGateLevelInfo.Grids.Add(_0024NgB(tearlessGateGridInfo));
			}
		}
		proTearlessGateLevelInfo.BufIds.AddRange(p1.BufIds);
		return proTearlessGateLevelInfo;
	}

	public static TearlessGateResidentShopInfo _0024mgB(ProTearlessGateResidentShopInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		TearlessGateResidentShopInfo tearlessGateResidentShopInfo = new TearlessGateResidentShopInfo
		{
			RandomRuleId = p1.RandomRuleId,
			RefreshNum = p1.RefreshNum
		};
		if (p1.StoreItems != null)
		{
			foreach (ProTearlessGateStoreItemInfo storeItem in p1.StoreItems)
			{
				tearlessGateResidentShopInfo.StoreItems.Add(_0024dGB(storeItem));
			}
		}
		return tearlessGateResidentShopInfo;
	}

	public static ProTearlessGateResidentShopInfo _0024MgB(TearlessGateResidentShopInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProTearlessGateResidentShopInfo proTearlessGateResidentShopInfo = new ProTearlessGateResidentShopInfo
		{
			RandomRuleId = p1.RandomRuleId,
			RefreshNum = p1.RefreshNum
		};
		if (p1.StoreItems != null)
		{
			foreach (TearlessGateStoreItem storeItem in p1.StoreItems)
			{
				proTearlessGateResidentShopInfo.StoreItems.Add(_0024DGB(storeItem));
			}
		}
		return proTearlessGateResidentShopInfo;
	}

	public static TearlessGateGridInfo _0024ngB(ProTearlessGateGridInfo p1)
	{
		TearlessGateGridInfo tearlessGateGridInfo;
		if (p1.BattleGridInfo == null)
		{
			if (p1.ShopGridInfo != null)
			{
				tearlessGateGridInfo = _0024cGB(p1.ShopGridInfo);
			}
			else
			{
				tearlessGateGridInfo = ((p1.ChooseGridInfo == null) ? new TearlessGateGridInfo() : new TearlessGateChooseGridInfo
				{
					ChosenIdx = p1.ChooseGridInfo.ChosenIdx
				});
			}
		}
		else
		{
			TearlessGateBattleGridInfo tearlessGateBattleGridInfo = new TearlessGateBattleGridInfo();
			tearlessGateBattleGridInfo.MonsterId = p1.BattleGridInfo.MonsterId;
			tearlessGateBattleGridInfo.MaxHp = p1.BattleGridInfo.MaxHp;
			tearlessGateBattleGridInfo.Hp = p1.BattleGridInfo.Hp;
			tearlessGateBattleGridInfo.BufIds.AddRange(p1.BattleGridInfo.BufIds);
			tearlessGateGridInfo = tearlessGateBattleGridInfo;
		}
		tearlessGateGridInfo.Pos = ((p1.Pos == null) ? Grid2D.Null : _0024rWb(p1.Pos));
		tearlessGateGridInfo.EventId = p1.EventId;
		tearlessGateGridInfo.GridState = (TearlessGateGridState)p1.GridState;
		tearlessGateGridInfo.StateParam = p1.StateParam;
		tearlessGateGridInfo.GridType = (TearlessGateGridType)p1.GridType;
		tearlessGateGridInfo.GridFlag = (TearlessGateGridFlag)p1.GridFlag;
		return tearlessGateGridInfo;
	}

	public static ProTearlessGateGridInfo _0024NgB(TearlessGateGridInfo p1)
	{
		ProTearlessGateGridInfo proTearlessGateGridInfo = new ProTearlessGateGridInfo
		{
			Pos = _0024RWb(p1.Pos),
			EventId = p1.EventId,
			GridState = (int)p1.GridState,
			StateParam = p1.StateParam,
			GridType = (int)p1.GridType,
			GridFlag = (int)p1.GridFlag
		};
		if (p1 is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
		{
			proTearlessGateGridInfo.BattleGridInfo = new ProTearlessGateBattleGridInfo
			{
				MonsterId = tearlessGateBattleGridInfo.MonsterId,
				MaxHp = tearlessGateBattleGridInfo.MaxHp,
				Hp = tearlessGateBattleGridInfo.Hp
			};
			proTearlessGateGridInfo.BattleGridInfo.BufIds.AddRange(tearlessGateBattleGridInfo.BufIds);
		}
		if (p1 is TearlessGateRandomShopGridInfo p2)
		{
			proTearlessGateGridInfo.ShopGridInfo = _0024CGB(p2);
		}
		if (p1 is TearlessGateChooseGridInfo tearlessGateChooseGridInfo)
		{
			proTearlessGateGridInfo.ChooseGridInfo = new ProTearlessGateChooseGridInfo
			{
				ChosenIdx = tearlessGateChooseGridInfo.ChosenIdx
			};
		}
		return proTearlessGateGridInfo;
	}

	public static TearlessGateResultInfo _0024ogB(ProTearlessGateResultInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		Grid2D p2 = ((p1.Pos == null) ? Grid2D.Null : _0024rWb(p1.Pos));
		return new TearlessGateResultInfo((TearlessGateResultType)p1.ResultType, p2);
	}

	public static ProTearlessGateResultInfo _0024OgB(TearlessGateResultInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProTearlessGateResultInfo
		{
			ResultType = (int)p1.ResultType,
			Pos = _0024RWb(p1.Pos)
		};
	}

	public static TearlessGateEventResultInfo _0024pgB(ProTearlessGateEventResultInfo p1)
	{
		if (p1 == null || p1.BasicResultInfo == null)
		{
			return null;
		}
		Grid2D p2 = ((p1.BasicResultInfo.Pos == null) ? Grid2D.Null : _0024rWb(p1.BasicResultInfo.Pos));
		return new TearlessGateEventResultInfo((TearlessGateResultType)p1.BasicResultInfo.ResultType, p2, p1.EventId);
	}

	public static ProTearlessGateEventResultInfo _0024PgB(TearlessGateEventResultInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProTearlessGateEventResultInfo
		{
			EventId = p1.EventId,
			BasicResultInfo = _0024OgB(p1)
		};
	}

	public static TearlessGateDestinationEventResultInfo _0024qgB(ProTearlessGateDestinationEventResultInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		TearlessGateEventResultInfo tearlessGateEventResultInfo = _0024pgB(p1.BasicEventResultInfo);
		return new TearlessGateDestinationEventResultInfo(tearlessGateEventResultInfo.Pos, tearlessGateEventResultInfo.EventId, p1.NextLevelGroupConfId, (p1.NextLevelInfo == null) ? null : _0024lgB(p1.NextLevelInfo), _0024mgB(p1.ResidentShopInfo));
	}

	public static ProTearlessGateDestinationEventResultInfo _0024QgB(TearlessGateDestinationEventResultInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProTearlessGateDestinationEventResultInfo
		{
			BasicEventResultInfo = _0024PgB(p1),
			NextLevelGroupConfId = p1.NextLevelGroupConfId,
			NextLevelInfo = ((p1.NextLevelInfo == null) ? null : _0024LgB(p1.NextLevelInfo)),
			ResidentShopInfo = _0024MgB(p1.ResidentShopInfo)
		};
	}

	public static TearlessGateDropEventResultInfo _0024rgB(ProTearlessGateDropEventResultInfo p1)
	{
		if (p1 == null || p1.BasicEventResultInfo == null)
		{
			return null;
		}
		TearlessGateEventResultInfo tearlessGateEventResultInfo = _0024pgB(p1.BasicEventResultInfo);
		TearlessGateDropEventResultInfo tearlessGateDropEventResultInfo = new TearlessGateDropEventResultInfo(tearlessGateEventResultInfo.Pos, tearlessGateEventResultInfo.EventId);
		foreach (ProBagItemInfo dropItem in p1.DropItems)
		{
			if (dropItem != null)
			{
				tearlessGateDropEventResultInfo.DropItems.Add(_0024Ywb(dropItem));
			}
		}
		return tearlessGateDropEventResultInfo;
	}

	public static ProTearlessGateDropEventResultInfo _0024RgB(TearlessGateDropEventResultInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProTearlessGateDropEventResultInfo proTearlessGateDropEventResultInfo = new ProTearlessGateDropEventResultInfo
		{
			BasicEventResultInfo = _0024PgB(p1)
		};
		foreach (BagItem dropItem in p1.DropItems)
		{
			if (dropItem != null)
			{
				proTearlessGateDropEventResultInfo.DropItems.Add(_0024zwb(dropItem));
			}
		}
		return proTearlessGateDropEventResultInfo;
	}

	public static TearlessGateRevealGridEventResultInfo _0024sgB(ProTearlessGateRevealGridEventResultInfo p1)
	{
		if (p1 == null || p1.BasicEventResultInfo == null)
		{
			return null;
		}
		TearlessGateEventResultInfo tearlessGateEventResultInfo = _0024pgB(p1.BasicEventResultInfo);
		TearlessGateRevealGridEventResultInfo tearlessGateRevealGridEventResultInfo = new TearlessGateRevealGridEventResultInfo(tearlessGateEventResultInfo.Pos, tearlessGateEventResultInfo.EventId);
		foreach (ProTearlessGateGridInfo revealedGridInfo in p1.RevealedGridInfos)
		{
			if (revealedGridInfo != null)
			{
				tearlessGateRevealGridEventResultInfo.RevealedGridInfos.Add(_0024ngB(revealedGridInfo));
			}
		}
		return tearlessGateRevealGridEventResultInfo;
	}

	public static ProTearlessGateRevealGridEventResultInfo _0024SgB(TearlessGateRevealGridEventResultInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProTearlessGateRevealGridEventResultInfo proTearlessGateRevealGridEventResultInfo = new ProTearlessGateRevealGridEventResultInfo
		{
			BasicEventResultInfo = _0024PgB(p1)
		};
		foreach (TearlessGateGridInfo revealedGridInfo in p1.RevealedGridInfos)
		{
			if (revealedGridInfo != null)
			{
				proTearlessGateRevealGridEventResultInfo.RevealedGridInfos.Add(_0024NgB(revealedGridInfo));
			}
		}
		return proTearlessGateRevealGridEventResultInfo;
	}

	public static TearlessGatePerfectExplorationEventResultInfo _0024tgB(ProTearlessGatePerfectExplorationEventResultInfo p1)
	{
		if (p1 == null || p1.BasicEventResultInfo == null)
		{
			return null;
		}
		TearlessGateEventResultInfo tearlessGateEventResultInfo = _0024pgB(p1.BasicEventResultInfo);
		TearlessGatePerfectExplorationEventResultInfo tearlessGatePerfectExplorationEventResultInfo = new TearlessGatePerfectExplorationEventResultInfo(tearlessGateEventResultInfo.Pos, tearlessGateEventResultInfo.EventId);
		foreach (ProTearlessGateGridInfo revealedGridInfo in p1.RevealedGridInfos)
		{
			if (revealedGridInfo != null)
			{
				tearlessGatePerfectExplorationEventResultInfo.RevealedGridInfos.Add(_0024ngB(revealedGridInfo));
			}
		}
		foreach (ProBagItemInfo rewardItem in p1.RewardItems)
		{
			if (rewardItem != null)
			{
				tearlessGatePerfectExplorationEventResultInfo.RewardItems.Add(_0024Ywb(rewardItem));
			}
		}
		return tearlessGatePerfectExplorationEventResultInfo;
	}

	public static ProTearlessGatePerfectExplorationEventResultInfo _0024TgB(TearlessGatePerfectExplorationEventResultInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProTearlessGatePerfectExplorationEventResultInfo proTearlessGatePerfectExplorationEventResultInfo = new ProTearlessGatePerfectExplorationEventResultInfo
		{
			BasicEventResultInfo = _0024PgB(p1)
		};
		foreach (TearlessGateGridInfo revealedGridInfo in p1.RevealedGridInfos)
		{
			if (revealedGridInfo != null)
			{
				proTearlessGatePerfectExplorationEventResultInfo.RevealedGridInfos.Add(_0024NgB(revealedGridInfo));
			}
		}
		foreach (BagItem rewardItem in p1.RewardItems)
		{
			if (rewardItem != null)
			{
				proTearlessGatePerfectExplorationEventResultInfo.RewardItems.Add(_0024zwb(rewardItem));
			}
		}
		return proTearlessGatePerfectExplorationEventResultInfo;
	}

	public static TearlessGateReviveCharacterEventResultInfo _0024ugB(ProTearlessGateReviveCharacterEventResultInfo p1)
	{
		if (p1 == null || p1.BasicEventResultInfo == null)
		{
			return null;
		}
		TearlessGateEventResultInfo tearlessGateEventResultInfo = _0024pgB(p1.BasicEventResultInfo);
		TearlessGateReviveCharacterEventResultInfo tearlessGateReviveCharacterEventResultInfo = new TearlessGateReviveCharacterEventResultInfo(tearlessGateEventResultInfo.Pos, tearlessGateEventResultInfo.EventId);
		if (p1.ReviveCharIdList != null)
		{
			tearlessGateReviveCharacterEventResultInfo.ReviveCharIdList.AddRange(p1.ReviveCharIdList);
		}
		return tearlessGateReviveCharacterEventResultInfo;
	}

	public static ProTearlessGateReviveCharacterEventResultInfo _0024UgB(TearlessGateReviveCharacterEventResultInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProTearlessGateReviveCharacterEventResultInfo proTearlessGateReviveCharacterEventResultInfo = new ProTearlessGateReviveCharacterEventResultInfo
		{
			BasicEventResultInfo = _0024PgB(p1)
		};
		if (p1.ReviveCharIdList != null)
		{
			proTearlessGateReviveCharacterEventResultInfo.ReviveCharIdList.AddRange(p1.ReviveCharIdList);
		}
		return proTearlessGateReviveCharacterEventResultInfo;
	}

	public static TearlessGateBattleEventResultInfo _0024vgB(ProTearlessGateBattleEventResultInfo p1)
	{
		if (p1 == null || p1.BasicEventResultInfo == null)
		{
			return null;
		}
		TearlessGateEventResultInfo tearlessGateEventResultInfo = _0024pgB(p1.BasicEventResultInfo);
		TearlessGateBattleEventResultInfo tearlessGateBattleEventResultInfo = new TearlessGateBattleEventResultInfo(tearlessGateEventResultInfo.Pos, tearlessGateEventResultInfo.EventId);
		foreach (ProBagItemInfo rewardItem in p1.RewardItems)
		{
			if (rewardItem != null)
			{
				tearlessGateBattleEventResultInfo.RewardItems.Add(_0024Ywb(rewardItem));
			}
		}
		return tearlessGateBattleEventResultInfo;
	}

	public static ProTearlessGateBattleEventResultInfo _0024VgB(TearlessGateBattleEventResultInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProTearlessGateBattleEventResultInfo proTearlessGateBattleEventResultInfo = new ProTearlessGateBattleEventResultInfo
		{
			BasicEventResultInfo = _0024PgB(p1)
		};
		foreach (BagItem rewardItem in p1.RewardItems)
		{
			if (rewardItem != null)
			{
				proTearlessGateBattleEventResultInfo.RewardItems.Add(_0024zwb(rewardItem));
			}
		}
		return proTearlessGateBattleEventResultInfo;
	}

	public static TearlessGatePlaceEventEventResultInfo _0024wgB(ProTearlessGatePlaceEventEventResultInfo p1)
	{
		if (p1 == null || p1.BasicEventResultInfo == null)
		{
			return null;
		}
		TearlessGateEventResultInfo tearlessGateEventResultInfo = _0024pgB(p1.BasicEventResultInfo);
		TearlessGateGridInfo p2 = ((p1.PlacedGridInfo == null) ? null : _0024ngB(p1.PlacedGridInfo));
		return new TearlessGatePlaceEventEventResultInfo(tearlessGateEventResultInfo.Pos, tearlessGateEventResultInfo.EventId, p2);
	}

	public static ProTearlessGatePlaceEventEventResultInfo _0024WgB(TearlessGatePlaceEventEventResultInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProTearlessGatePlaceEventEventResultInfo proTearlessGatePlaceEventEventResultInfo = new ProTearlessGatePlaceEventEventResultInfo
		{
			BasicEventResultInfo = _0024PgB(p1)
		};
		if (p1.PlacedGridInfo != null)
		{
			proTearlessGatePlaceEventEventResultInfo.PlacedGridInfo = _0024NgB(p1.PlacedGridInfo);
		}
		return proTearlessGatePlaceEventEventResultInfo;
	}

	public static TearlessGateChangeItemRarityEventResultInfo _0024xgB(ProTearlessGateChangeItemRarityEventResultInfo p1)
	{
		if (p1 == null || p1.BasicEventResultInfo == null)
		{
			return null;
		}
		TearlessGateEventResultInfo tearlessGateEventResultInfo = _0024pgB(p1.BasicEventResultInfo);
		TearlessGateChangeItemRarityEventResultInfo tearlessGateChangeItemRarityEventResultInfo = new TearlessGateChangeItemRarityEventResultInfo(tearlessGateEventResultInfo.Pos, tearlessGateEventResultInfo.EventId);
		tearlessGateChangeItemRarityEventResultInfo.FromItemIdList.AddRange(p1.FromItemIdList);
		tearlessGateChangeItemRarityEventResultInfo.ToItemList.AddRange(_0024Zwb(p1.ToItemList));
		return tearlessGateChangeItemRarityEventResultInfo;
	}

	public static ProTearlessGateChangeItemRarityEventResultInfo _0024XgB(TearlessGateChangeItemRarityEventResultInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProTearlessGateChangeItemRarityEventResultInfo proTearlessGateChangeItemRarityEventResultInfo = new ProTearlessGateChangeItemRarityEventResultInfo();
		proTearlessGateChangeItemRarityEventResultInfo.BasicEventResultInfo = _0024PgB(p1);
		proTearlessGateChangeItemRarityEventResultInfo.FromItemIdList.AddRange(p1.FromItemIdList);
		proTearlessGateChangeItemRarityEventResultInfo.ToItemList.AddRange(_0024aWb(p1.ToItemList));
		return proTearlessGateChangeItemRarityEventResultInfo;
	}

	public static TearlessGateGameStartResultInfo _0024ygB(ProTearlessGateGameStartResultInfo p1)
	{
		if (p1 == null || p1.GameInfo == null)
		{
			return null;
		}
		return new TearlessGateGameStartResultInfo(_0024jgB(p1.GameInfo));
	}

	public static ProTearlessGateGameStartResultInfo _0024YgB(TearlessGateGameStartResultInfo p1)
	{
		if (p1 == null || p1.GameInfo == null)
		{
			return null;
		}
		return new ProTearlessGateGameStartResultInfo
		{
			GameInfo = _0024JgB(p1.GameInfo)
		};
	}

	public static TearlessGateEnterHiddenLevelResultInfo _0024zgB(ProTearlessGateEnterHiddenLevelResultInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new TearlessGateEnterHiddenLevelResultInfo((p1.LevelInfo == null) ? null : _0024lgB(p1.LevelInfo));
	}

	public static ProTearlessGateEnterHiddenLevelResultInfo _0024ZgB(TearlessGateEnterHiddenLevelResultInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProTearlessGateEnterHiddenLevelResultInfo proTearlessGateEnterHiddenLevelResultInfo = new ProTearlessGateEnterHiddenLevelResultInfo();
		if (p1.LevelInfo != null)
		{
			proTearlessGateEnterHiddenLevelResultInfo.LevelInfo = _0024LgB(p1.LevelInfo);
		}
		return proTearlessGateEnterHiddenLevelResultInfo;
	}

	public static TearlessGateReplaceGridResultInfo _0024aGB(ProTearlessGateReplaceGridResultInfo p1)
	{
		if (p1 == null || p1.BasicResultInfo == null)
		{
			return null;
		}
		TearlessGateResultInfo tearlessGateResultInfo = _0024ogB(p1.BasicResultInfo);
		return new TearlessGateReplaceGridResultInfo(p2: (p1.GridInfo == null) ? null : _0024ngB(p1.GridInfo), p1: tearlessGateResultInfo.Pos);
	}

	public static ProTearlessGateReplaceGridResultInfo _0024AGB(TearlessGateReplaceGridResultInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProTearlessGateReplaceGridResultInfo
		{
			BasicResultInfo = _0024OgB(p1),
			GridInfo = ((p1.GridInfo == null) ? null : _0024NgB(p1.GridInfo))
		};
	}

	public static TearlessGateResultInfo _0024bGB(ProTearlessGateCommonResultInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		TearlessGateResultInfo result = null;
		if (p1.CommonResultInfo != null)
		{
			result = _0024ogB(p1.CommonResultInfo);
		}
		else if (p1.CommonEventResultInfo != null)
		{
			result = _0024pgB(p1.CommonEventResultInfo);
		}
		else if (p1.DestinationResultInfo != null)
		{
			result = _0024qgB(p1.DestinationResultInfo);
		}
		else if (p1.DropResultInfo != null)
		{
			result = _0024rgB(p1.DropResultInfo);
		}
		else if (p1.RevealGridResultInfo != null)
		{
			result = _0024sgB(p1.RevealGridResultInfo);
		}
		else if (p1.ReviveCharacterEventResultInfo != null)
		{
			result = _0024ugB(p1.ReviveCharacterEventResultInfo);
		}
		else if (p1.PerfectExplorationResultInfo != null)
		{
			result = _0024tgB(p1.PerfectExplorationResultInfo);
		}
		else if (p1.BattleEventResultInfo != null)
		{
			result = _0024vgB(p1.BattleEventResultInfo);
		}
		else if (p1.PlaceEventEventResultInfo != null)
		{
			result = _0024wgB(p1.PlaceEventEventResultInfo);
		}
		else if (p1.ReplaceGridResultInfo != null)
		{
			result = _0024aGB(p1.ReplaceGridResultInfo);
		}
		else if (p1.DamageUnitResultInfo != null)
		{
			result = _0024fGB(p1.DamageUnitResultInfo);
		}
		else if (p1.HealResultInfo != null)
		{
			result = _0024iGB(p1.HealResultInfo);
		}
		else if (p1.GameStartResultInfo != null)
		{
			result = _0024ygB(p1.GameStartResultInfo);
		}
		else if (p1.EnterHiddenLevelResultInfo != null)
		{
			result = _0024zgB(p1.EnterHiddenLevelResultInfo);
		}
		else if (p1.MonsterBufChangeResultInfo != null)
		{
			result = _0024lGB(p1.MonsterBufChangeResultInfo);
		}
		else if (p1.CurLevelBufChangeResultInfo != null)
		{
			result = _0024mGB(p1.CurLevelBufChangeResultInfo);
		}
		else if (p1.ChangeItemRarityEventResultInfo != null)
		{
			result = _0024xgB(p1.ChangeItemRarityEventResultInfo);
		}
		return result;
	}

	public static ProTearlessGateCommonResultInfo _0024BGB(TearlessGateResultInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProTearlessGateCommonResultInfo proTearlessGateCommonResultInfo = new ProTearlessGateCommonResultInfo();
		switch (p1.ResultType)
		{
		case TearlessGateResultType.Destination:
			proTearlessGateCommonResultInfo.DestinationResultInfo = _0024QgB(p1 as TearlessGateDestinationEventResultInfo);
			break;
		case TearlessGateResultType.Drop:
			proTearlessGateCommonResultInfo.DropResultInfo = _0024RgB(p1 as TearlessGateDropEventResultInfo);
			break;
		case TearlessGateResultType.RevealGrid:
			proTearlessGateCommonResultInfo.RevealGridResultInfo = _0024SgB(p1 as TearlessGateRevealGridEventResultInfo);
			break;
		case TearlessGateResultType.ReviveCharacter:
			proTearlessGateCommonResultInfo.ReviveCharacterEventResultInfo = _0024UgB(p1 as TearlessGateReviveCharacterEventResultInfo);
			break;
		case TearlessGateResultType.PerfectExploration:
			proTearlessGateCommonResultInfo.PerfectExplorationResultInfo = _0024TgB(p1 as TearlessGatePerfectExplorationEventResultInfo);
			break;
		case TearlessGateResultType.ReplaceGrid:
			proTearlessGateCommonResultInfo.ReplaceGridResultInfo = _0024AGB(p1 as TearlessGateReplaceGridResultInfo);
			break;
		case TearlessGateResultType.Damage:
			proTearlessGateCommonResultInfo.DamageUnitResultInfo = _0024FGB(p1 as TearlessGateDamageUnitResultInfo);
			break;
		case TearlessGateResultType.Heal:
			proTearlessGateCommonResultInfo.HealResultInfo = _0024IGB(p1 as TearlessGateHealResultInfo);
			break;
		case TearlessGateResultType.Battle:
			proTearlessGateCommonResultInfo.BattleEventResultInfo = _0024VgB(p1 as TearlessGateBattleEventResultInfo);
			break;
		case TearlessGateResultType.PlaceEvent:
			proTearlessGateCommonResultInfo.PlaceEventEventResultInfo = _0024WgB(p1 as TearlessGatePlaceEventEventResultInfo);
			break;
		case TearlessGateResultType.GameStart:
			proTearlessGateCommonResultInfo.GameStartResultInfo = _0024YgB(p1 as TearlessGateGameStartResultInfo);
			break;
		case TearlessGateResultType.EnterHiddenLevel:
			proTearlessGateCommonResultInfo.EnterHiddenLevelResultInfo = _0024ZgB(p1 as TearlessGateEnterHiddenLevelResultInfo);
			break;
		case TearlessGateResultType.MonsterBuf:
			proTearlessGateCommonResultInfo.MonsterBufChangeResultInfo = _0024LGB(p1 as TearlessGateMonsterBufChangeResultInfo);
			break;
		case TearlessGateResultType.CurLevelBuf:
			proTearlessGateCommonResultInfo.CurLevelBufChangeResultInfo = _0024MGB(p1 as TearlessGateCurLevelBufChangeResultInfo);
			break;
		case TearlessGateResultType.ChangeItemRarity:
			proTearlessGateCommonResultInfo.ChangeItemRarityEventResultInfo = _0024XgB(p1 as TearlessGateChangeItemRarityEventResultInfo);
			break;
		case TearlessGateResultType.Dialog:
		case TearlessGateResultType.Shop:
		case TearlessGateResultType.Choose:
		case TearlessGateResultType.Cost:
		case TearlessGateResultType.ChangeFatigue:
		case TearlessGateResultType.KillMonster:
		case TearlessGateResultType.Chain:
		case TearlessGateResultType.ChangeFabaoEnergy:
			proTearlessGateCommonResultInfo.CommonEventResultInfo = _0024PgB(p1 as TearlessGateEventResultInfo);
			break;
		default:
			return null;
		}
		return proTearlessGateCommonResultInfo;
	}

	public static TearlessGateRandomShopGridInfo _0024cGB(ProTearlessGateRandomShopGridInfo p1)
	{
		TearlessGateRandomShopGridInfo tearlessGateRandomShopGridInfo = new TearlessGateRandomShopGridInfo
		{
			RandomRuleId = p1.RandomRuleId
		};
		foreach (ProTearlessGateStoreItemInfo storeItem in p1.StoreItems)
		{
			tearlessGateRandomShopGridInfo.StoreItems.Add(_0024dGB(storeItem));
		}
		return tearlessGateRandomShopGridInfo;
	}

	public static ProTearlessGateRandomShopGridInfo _0024CGB(TearlessGateRandomShopGridInfo p1)
	{
		ProTearlessGateRandomShopGridInfo proTearlessGateRandomShopGridInfo = new ProTearlessGateRandomShopGridInfo();
		proTearlessGateRandomShopGridInfo.RandomRuleId = p1.RandomRuleId;
		foreach (TearlessGateStoreItem storeItem in p1.StoreItems)
		{
			ProTearlessGateStoreItemInfo item = _0024DGB(storeItem);
			proTearlessGateRandomShopGridInfo.StoreItems.Add(item);
		}
		return proTearlessGateRandomShopGridInfo;
	}

	public static TearlessGateStoreItem _0024dGB(ProTearlessGateStoreItemInfo p1)
	{
		return new TearlessGateStoreItem
		{
			Id = p1.Id,
			StoreId = p1.StoreItemId,
			SellNum = p1.SellNum
		};
	}

	public static ProTearlessGateStoreItemInfo _0024DGB(TearlessGateStoreItem p1)
	{
		return new ProTearlessGateStoreItemInfo
		{
			Id = p1.Id,
			StoreItemId = p1.StoreId,
			SellNum = p1.SellNum
		};
	}

	public static TearlessGateDamageInfo _0024eGB(ProTearlessGateDamageInfo p1)
	{
		return new TearlessGateDamageInfo
		{
			Damage = p1.Damage,
			ReduceMaxHp = p1.ReduceMaxHp,
			Target = _0024rWb(p1.Target),
			DamageFlag = p1.DamageFlag
		};
	}

	public static ProTearlessGateDamageInfo _0024EGB(TearlessGateDamageInfo p1)
	{
		return new ProTearlessGateDamageInfo
		{
			Damage = p1.Damage,
			ReduceMaxHp = p1.ReduceMaxHp,
			Target = _0024RWb(p1.Target),
			DamageFlag = p1.DamageFlag
		};
	}

	public static TearlessGateDamageUnitResultInfo _0024fGB(ProTearlessGateDamageUnitResultInfo p1)
	{
		TearlessGateDamageUnitResultInfo tearlessGateDamageUnitResultInfo = new TearlessGateDamageUnitResultInfo();
		tearlessGateDamageUnitResultInfo.ResultType = (TearlessGateResultType)p1.BasicResultInfo.ResultType;
		tearlessGateDamageUnitResultInfo.Pos = _0024rWb(p1.BasicResultInfo.Pos);
		tearlessGateDamageUnitResultInfo.DamageId = p1.DamageId;
		foreach (ProTearlessGateDamageViewInfo damageViewInfo in p1.DamageViewInfos)
		{
			tearlessGateDamageUnitResultInfo.DamageViewInfos.Add(_0024gGB(damageViewInfo));
		}
		return tearlessGateDamageUnitResultInfo;
	}

	public static ProTearlessGateDamageUnitResultInfo _0024FGB(TearlessGateDamageUnitResultInfo p1)
	{
		ProTearlessGateDamageUnitResultInfo proTearlessGateDamageUnitResultInfo = new ProTearlessGateDamageUnitResultInfo();
		proTearlessGateDamageUnitResultInfo.BasicResultInfo = _0024OgB(p1);
		proTearlessGateDamageUnitResultInfo.DamageId = p1.DamageId;
		foreach (TearlessGateDamageViewInfo damageViewInfo in p1.DamageViewInfos)
		{
			proTearlessGateDamageUnitResultInfo.DamageViewInfos.Add(_0024GGB(damageViewInfo));
		}
		return proTearlessGateDamageUnitResultInfo;
	}

	public static TearlessGateDamageViewInfo _0024gGB(ProTearlessGateDamageViewInfo p1)
	{
		return new TearlessGateDamageViewInfo
		{
			Damage = _0024eGB(p1.Damage),
			CurrHp = p1.CurrHp,
			MaxHp = p1.MaxHp
		};
	}

	public static ProTearlessGateDamageViewInfo _0024GGB(TearlessGateDamageViewInfo p1)
	{
		return new ProTearlessGateDamageViewInfo
		{
			Damage = _0024EGB(p1.Damage),
			CurrHp = p1.CurrHp,
			MaxHp = p1.MaxHp
		};
	}

	public static TearlessGateHealInfo _0024hGB(ProTearlessGateHealInfo p1)
	{
		return new TearlessGateHealInfo
		{
			HealHp = p1.HealHp,
			HealMaxHp = p1.HealMaxHp,
			SrcGrid = _0024rWb(p1.SrcGrid),
			DestGrid = _0024rWb(p1.DestGrid)
		};
	}

	public static ProTearlessGateHealInfo _0024HGB(TearlessGateHealInfo p1)
	{
		return new ProTearlessGateHealInfo
		{
			HealHp = p1.HealHp,
			HealMaxHp = p1.HealMaxHp,
			SrcGrid = _0024RWb(p1.SrcGrid),
			DestGrid = _0024RWb(p1.DestGrid)
		};
	}

	public static TearlessGateHealResultInfo _0024iGB(ProTearlessGateHealResultInfo p1)
	{
		TearlessGateHealResultInfo tearlessGateHealResultInfo = new TearlessGateHealResultInfo();
		tearlessGateHealResultInfo.ResultType = (TearlessGateResultType)p1.BasicResultInfo.ResultType;
		tearlessGateHealResultInfo.Pos = _0024rWb(p1.BasicResultInfo.Pos);
		foreach (ProTearlessGateHealViewInfo healViewInfo in p1.HealViewInfos)
		{
			tearlessGateHealResultInfo.HealViewInfos.Add(_0024jGB(healViewInfo));
		}
		return tearlessGateHealResultInfo;
	}

	public static ProTearlessGateHealResultInfo _0024IGB(TearlessGateHealResultInfo p1)
	{
		ProTearlessGateHealResultInfo proTearlessGateHealResultInfo = new ProTearlessGateHealResultInfo();
		proTearlessGateHealResultInfo.BasicResultInfo = _0024OgB(p1);
		foreach (TearlessGateHealViewInfo healViewInfo in p1.HealViewInfos)
		{
			proTearlessGateHealResultInfo.HealViewInfos.Add(_0024JGB(healViewInfo));
		}
		return proTearlessGateHealResultInfo;
	}

	public static TearlessGateHealViewInfo _0024jGB(ProTearlessGateHealViewInfo p1)
	{
		return new TearlessGateHealViewInfo
		{
			HealInfo = _0024hGB(p1.HealInfo),
			Hp = p1.Hp,
			MaxHp = p1.MaxHp
		};
	}

	public static ProTearlessGateHealViewInfo _0024JGB(TearlessGateHealViewInfo p1)
	{
		return new ProTearlessGateHealViewInfo
		{
			HealInfo = _0024HGB(p1.HealInfo),
			Hp = p1.Hp,
			MaxHp = p1.MaxHp
		};
	}

	public static TearlessGateFinishStatInfo _0024kGB(ProTearlessGateFinishStatInfo p1)
	{
		return new TearlessGateFinishStatInfo
		{
			TotalScore = p1.TotalScore,
			HighestLevelScore = p1.HighestLevelScore,
			KillMonsterScore = p1.KillMonsterScore,
			KillBossScore = p1.KillBossScore,
			CompleteEventScore = p1.CompleteEventScore,
			GotCurrencyScore = p1.GotCurrencyScore
		};
	}

	public static ProTearlessGateFinishStatInfo _0024KGB(TearlessGateFinishStatInfo p1)
	{
		return new ProTearlessGateFinishStatInfo
		{
			TotalScore = p1.TotalScore,
			HighestLevelScore = p1.HighestLevelScore,
			KillMonsterScore = p1.KillMonsterScore,
			KillBossScore = p1.KillBossScore,
			CompleteEventScore = p1.CompleteEventScore,
			GotCurrencyScore = p1.GotCurrencyScore
		};
	}

	public static TearlessGateMonsterBufChangeResultInfo _0024lGB(ProTearlessGateMonsterBufChangeResultInfo p1)
	{
		return new TearlessGateMonsterBufChangeResultInfo(_0024rWb(p1.BasicResultInfo.Pos))
		{
			IsAdd = p1.IsAdd,
			BufId = p1.BufId
		};
	}

	public static ProTearlessGateMonsterBufChangeResultInfo _0024LGB(TearlessGateMonsterBufChangeResultInfo p1)
	{
		return new ProTearlessGateMonsterBufChangeResultInfo
		{
			BasicResultInfo = _0024OgB(p1),
			IsAdd = p1.IsAdd,
			BufId = p1.BufId
		};
	}

	public static TearlessGateCurLevelBufChangeResultInfo _0024mGB(ProTearlessGateCurLevelBufChangeResultInfo p1)
	{
		return new TearlessGateCurLevelBufChangeResultInfo
		{
			IsAdd = p1.IsAdd,
			BufId = p1.BufId
		};
	}

	public static ProTearlessGateCurLevelBufChangeResultInfo _0024MGB(TearlessGateCurLevelBufChangeResultInfo p1)
	{
		return new ProTearlessGateCurLevelBufChangeResultInfo
		{
			IsAdd = p1.IsAdd,
			BufId = p1.BufId
		};
	}

	public static TianDiJourneyMilestoneItem _0024nGB(ProTianDiJourneyMilestoneItemInfo p1)
	{
		TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = null;
		switch (p1.MilestoneItemType)
		{
		case 2:
		{
			ProTianDiJourneyMilestoneOfArena proTianDiJourneyMilestoneOfArena = _0024HWb<ProTianDiJourneyMilestoneOfArena>(p1.ExtraInfo);
			tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem_ArenaRecord
			{
				SeasonId = proTianDiJourneyMilestoneOfArena.SeasonId,
				Round = proTianDiJourneyMilestoneOfArena.Round,
				Rank = proTianDiJourneyMilestoneOfArena.Rank,
				Score = proTianDiJourneyMilestoneOfArena.Score
			};
			break;
		}
		case 4:
		{
			ProTianDiJourneyMilestoneOfPeakArenaRank proTianDiJourneyMilestoneOfPeakArenaRank = _0024HWb<ProTianDiJourneyMilestoneOfPeakArenaRank>(p1.ExtraInfo);
			tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem_PeakArenaRank
			{
				Grade = proTianDiJourneyMilestoneOfPeakArenaRank.Grade,
				Score = proTianDiJourneyMilestoneOfPeakArenaRank.Score
			};
			break;
		}
		case 6:
		{
			ProTianDiJourneyMilestoneOfPeakArenaPlayoff proTianDiJourneyMilestoneOfPeakArenaPlayoff = _0024HWb<ProTianDiJourneyMilestoneOfPeakArenaPlayoff>(p1.ExtraInfo);
			tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem_PeakArenaPlayOff
			{
				Rank = proTianDiJourneyMilestoneOfPeakArenaPlayoff.Rank
			};
			break;
		}
		case 7:
		case 8:
		case 9:
		case 10:
		case 11:
		case 12:
		case 13:
		case 14:
		{
			ProTianDiJourneyMilestoneOfColloect proTianDiJourneyMilestoneOfColloect = _0024HWb<ProTianDiJourneyMilestoneOfColloect>(p1.ExtraInfo);
			tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem_Collect
			{
				CollectCount = proTianDiJourneyMilestoneOfColloect.CollectCount
			};
			break;
		}
		case 18:
		{
			ProTianDiJourneyMilestoneOfCliqueChallenge proTianDiJourneyMilestoneOfCliqueChallenge = _0024HWb<ProTianDiJourneyMilestoneOfCliqueChallenge>(p1.ExtraInfo);
			tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem_CliqueChallenge
			{
				CliqueType = proTianDiJourneyMilestoneOfCliqueChallenge.CliqueType,
				Mode = proTianDiJourneyMilestoneOfCliqueChallenge.Mode
			};
			break;
		}
		case 35:
		{
			ProTianDiJourneyMilestoneOfBotGame proTianDiJourneyMilestoneOfBotGame = _0024HWb<ProTianDiJourneyMilestoneOfBotGame>(p1.ExtraInfo);
			tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem_BotGameSeason
			{
				Rank = proTianDiJourneyMilestoneOfBotGame.Rank,
				Score = proTianDiJourneyMilestoneOfBotGame.Score,
				StartTime = new DateTime(proTianDiJourneyMilestoneOfBotGame.StartTime),
				EndTime = new DateTime(proTianDiJourneyMilestoneOfBotGame.EndTime)
			};
			break;
		}
		default:
			tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem();
			break;
		}
		tianDiJourneyMilestoneItem.MilestoneItemType = (TianDiJourneyMilestoneType)p1.MilestoneItemType;
		tianDiJourneyMilestoneItem.ReachTime = new DateTime(p1.ReachTime);
		tianDiJourneyMilestoneItem.KeyId = p1.KeyId;
		tianDiJourneyMilestoneItem.Value = p1.Value;
		return tianDiJourneyMilestoneItem;
	}

	public static ProTianDiJourneyMilestoneItemInfo _0024NGB(TianDiJourneyMilestoneItem p1)
	{
		ProTianDiJourneyMilestoneItemInfo proTianDiJourneyMilestoneItemInfo = new ProTianDiJourneyMilestoneItemInfo();
		proTianDiJourneyMilestoneItemInfo.MilestoneItemType = (int)p1.MilestoneItemType;
		proTianDiJourneyMilestoneItemInfo.ReachTime = p1.ReachTime.Ticks;
		proTianDiJourneyMilestoneItemInfo.KeyId = p1.KeyId;
		proTianDiJourneyMilestoneItemInfo.Value = p1.Value;
		switch (p1.MilestoneItemType)
		{
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Arena_SeasonRecord:
		{
			TianDiJourneyMilestoneItem_ArenaRecord tianDiJourneyMilestoneItem_ArenaRecord = (TianDiJourneyMilestoneItem_ArenaRecord)p1;
			ProTianDiJourneyMilestoneOfArena message6 = new ProTianDiJourneyMilestoneOfArena
			{
				SeasonId = tianDiJourneyMilestoneItem_ArenaRecord.SeasonId,
				Round = tianDiJourneyMilestoneItem_ArenaRecord.Round,
				Rank = tianDiJourneyMilestoneItem_ArenaRecord.Rank,
				Score = tianDiJourneyMilestoneItem_ArenaRecord.Score
			};
			proTianDiJourneyMilestoneItemInfo.ExtraInfo = message6.ToByteArray();
			break;
		}
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_PeakArenaRank_SeasonRecord:
		{
			TianDiJourneyMilestoneItem_PeakArenaRank tianDiJourneyMilestoneItem_PeakArenaRank = (TianDiJourneyMilestoneItem_PeakArenaRank)p1;
			ProTianDiJourneyMilestoneOfPeakArenaRank message5 = new ProTianDiJourneyMilestoneOfPeakArenaRank
			{
				Grade = tianDiJourneyMilestoneItem_PeakArenaRank.Grade,
				Score = tianDiJourneyMilestoneItem_PeakArenaRank.Score
			};
			proTianDiJourneyMilestoneItemInfo.ExtraInfo = message5.ToByteArray();
			break;
		}
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_PeakArenaPlayOff_SeasonRecord:
		{
			TianDiJourneyMilestoneItem_PeakArenaPlayOff tianDiJourneyMilestoneItem_PeakArenaPlayOff = (TianDiJourneyMilestoneItem_PeakArenaPlayOff)p1;
			ProTianDiJourneyMilestoneOfPeakArenaPlayoff message4 = new ProTianDiJourneyMilestoneOfPeakArenaPlayoff
			{
				Rank = tianDiJourneyMilestoneItem_PeakArenaPlayOff.Rank
			};
			proTianDiJourneyMilestoneItemInfo.ExtraInfo = message4.ToByteArray();
			break;
		}
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_FirstGain:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_Star6:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_GainSkin:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_DivineWeaponEnhance:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_Jewelry:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_HeadFrame:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_Pet:
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_MingPai:
		{
			TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = (TianDiJourneyMilestoneItem_Collect)p1;
			ProTianDiJourneyMilestoneOfColloect message3 = new ProTianDiJourneyMilestoneOfColloect
			{
				CollectCount = tianDiJourneyMilestoneItem_Collect.CollectCount
			};
			proTianDiJourneyMilestoneItemInfo.ExtraInfo = message3.ToByteArray();
			break;
		}
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GamePlay_Clique:
		{
			TianDiJourneyMilestoneItem_CliqueChallenge tianDiJourneyMilestoneItem_CliqueChallenge = (TianDiJourneyMilestoneItem_CliqueChallenge)p1;
			ProTianDiJourneyMilestoneOfCliqueChallenge message2 = new ProTianDiJourneyMilestoneOfCliqueChallenge
			{
				CliqueType = tianDiJourneyMilestoneItem_CliqueChallenge.CliqueType,
				Mode = tianDiJourneyMilestoneItem_CliqueChallenge.Mode
			};
			proTianDiJourneyMilestoneItemInfo.ExtraInfo = message2.ToByteArray();
			break;
		}
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_BotGame:
		{
			TianDiJourneyMilestoneItem_BotGameSeason tianDiJourneyMilestoneItem_BotGameSeason = (TianDiJourneyMilestoneItem_BotGameSeason)p1;
			ProTianDiJourneyMilestoneOfBotGame message = new ProTianDiJourneyMilestoneOfBotGame
			{
				Rank = tianDiJourneyMilestoneItem_BotGameSeason.Rank,
				Score = tianDiJourneyMilestoneItem_BotGameSeason.Score,
				StartTime = tianDiJourneyMilestoneItem_BotGameSeason.StartTime.Ticks,
				EndTime = tianDiJourneyMilestoneItem_BotGameSeason.EndTime.Ticks
			};
			proTianDiJourneyMilestoneItemInfo.ExtraInfo = message.ToByteArray();
			break;
		}
		}
		return proTianDiJourneyMilestoneItemInfo;
	}

	public static TianDiJourneyMilestoneRankQueryItem _0024oGB(ProTianDiJourneyMilestoneRankQueryItem p1)
	{
		return new TianDiJourneyMilestoneRankQueryItem
		{
			RankingListType = p1.RankingListType,
			KeyList = p1.KeyList,
			RetList = p1.RetList
		};
	}

	public static ProTianDiJourneyMilestoneRankQueryItem _0024OGB(TianDiJourneyMilestoneRankQueryItem p1)
	{
		return new ProTianDiJourneyMilestoneRankQueryItem
		{
			RankingListType = p1.RankingListType,
			KeyList = p1.KeyList,
			RetList = p1.RetList
		};
	}

	public static TianDiJourneyOperationalActivityHistory _0024pGB(ProTianDiJourneyActivityHistory p1)
	{
		return new TianDiJourneyOperationalActivityHistory
		{
			ActivityId = p1.ActivityId,
			StartTime = new DateTime(p1.StartTime),
			EndTime = new DateTime(p1.EndTime)
		};
	}

	public static ProTianDiJourneyActivityHistory _0024PGB(TianDiJourneyOperationalActivityHistory p1)
	{
		return new ProTianDiJourneyActivityHistory
		{
			ActivityId = p1.ActivityId,
			StartTime = p1.StartTime.Ticks,
			EndTime = p1.EndTime.Ticks
		};
	}

	public static TianDiJourneyClimbTowerRecord _0024qGB(ProTianDiJourneyClimbTowerRecord p1)
	{
		return new TianDiJourneyClimbTowerRecord
		{
			TowerId = p1.TowerId,
			MaxDifficulty = p1.MaxDifficulty
		};
	}

	public static ProTianDiJourneyClimbTowerRecord _0024QGB(TianDiJourneyClimbTowerRecord p1)
	{
		return new ProTianDiJourneyClimbTowerRecord
		{
			TowerId = p1.TowerId,
			MaxDifficulty = p1.MaxDifficulty
		};
	}

	public static TianDiJourneyAbyssChallengeHardItem _0024rGB(ProTianDiJourneyAbyssChallengeHardItem p1)
	{
		return new TianDiJourneyAbyssChallengeHardItem
		{
			IsNewHard = p1.IsNewHard,
			Round = p1.Round,
			LevelId = p1.LevelId,
			StartTime = new DateTime(p1.StartTime),
			EndTime = new DateTime(p1.EndTime),
			Score = p1.Score,
			Rank = p1.Rank
		};
	}

	public static ProTianDiJourneyAbyssChallengeHardItem _0024RGB(TianDiJourneyAbyssChallengeHardItem p1)
	{
		return new ProTianDiJourneyAbyssChallengeHardItem
		{
			IsNewHard = p1.IsNewHard,
			Round = p1.Round,
			LevelId = p1.LevelId,
			StartTime = p1.StartTime.Ticks,
			EndTime = p1.EndTime.Ticks,
			Score = p1.Score,
			Rank = p1.Rank
		};
	}

	public static TianDiJourneySBSectSeasonRecord _0024sGB(ProTianDiJourneySBSectSeasonRecord p1)
	{
		return new TianDiJourneySBSectSeasonRecord
		{
			Force = p1.Force,
			Rank = p1.Rank
		};
	}

	public static ProTianDiJourneySBSectSeasonRecord _0024SGB(TianDiJourneySBSectSeasonRecord p1)
	{
		return new ProTianDiJourneySBSectSeasonRecord
		{
			Force = p1.Force,
			Rank = p1.Rank
		};
	}

	public static TianDiJourneyGDTribulationBossRecord _0024tGB(ProTianDiJourneyGDTribulationBossRecord p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new TianDiJourneyGDTribulationBossRecord
		{
			EntryId = p1.EntryId,
			Score = p1.Score,
			Rank = p1.Rank,
			StartTime = new DateTime(p1.StartTime),
			EndTime = new DateTime(p1.EndTime)
		};
	}

	public static ProTianDiJourneyGDTribulationBossRecord _0024TGB(TianDiJourneyGDTribulationBossRecord p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProTianDiJourneyGDTribulationBossRecord
		{
			EntryId = p1.EntryId,
			Score = p1.Score,
			Rank = p1.Rank,
			StartTime = p1.StartTime.Ticks,
			EndTime = p1.EndTime.Ticks
		};
	}

	public static ProTianDiZhanJiEntryInfo _0024uGB(TianDiZhanJiEntryInfo p1)
	{
		return new ProTianDiZhanJiEntryInfo
		{
			Id = p1.Id,
			HistoryMaxScore = p1.HistoryMaxScore
		};
	}

	public static TianDiZhanJiEntryInfo _0024UGB(ProTianDiZhanJiEntryInfo p1)
	{
		return new TianDiZhanJiEntryInfo
		{
			Id = p1.Id,
			HistoryMaxScore = p1.HistoryMaxScore
		};
	}

	public static ProTianDiZhanJiChallengeLevelInfo _0024vGB(TianDiZhanJiChallengeLevelInfo p1)
	{
		ProTianDiZhanJiChallengeLevelInfo proTianDiZhanJiChallengeLevelInfo = new ProTianDiZhanJiChallengeLevelInfo();
		proTianDiZhanJiChallengeLevelInfo.Id = p1.Id;
		proTianDiZhanJiChallengeLevelInfo.Score = p1.Score;
		foreach (int affixId in p1.AffixIds)
		{
			proTianDiZhanJiChallengeLevelInfo.PickAffixIds.Add(affixId);
		}
		proTianDiZhanJiChallengeLevelInfo.BattleSceneLevel = p1.BattleSceneLevel;
		proTianDiZhanJiChallengeLevelInfo.DetailScoreInfo = _0024xGB(p1.DetailScoreInfo);
		return proTianDiZhanJiChallengeLevelInfo;
	}

	public static TianDiZhanJiChallengeLevelInfo _0024VGB(ProTianDiZhanJiChallengeLevelInfo p1)
	{
		TianDiZhanJiChallengeLevelInfo tianDiZhanJiChallengeLevelInfo = new TianDiZhanJiChallengeLevelInfo();
		tianDiZhanJiChallengeLevelInfo.Id = p1.Id;
		tianDiZhanJiChallengeLevelInfo.Score = p1.Score;
		foreach (int pickAffixId in p1.PickAffixIds)
		{
			tianDiZhanJiChallengeLevelInfo.AffixIds.Add(pickAffixId);
		}
		tianDiZhanJiChallengeLevelInfo.BattleSceneLevel = p1.BattleSceneLevel;
		tianDiZhanJiChallengeLevelInfo.DetailScoreInfo = _0024XGB(p1.DetailScoreInfo);
		return tianDiZhanJiChallengeLevelInfo;
	}

	public static ProTianDiZhanJiChallengeLevelCharacterScoreInfo _0024wGB(TianDiZhanJiChallengeLevelCharacterScoreInfo p1)
	{
		return new ProTianDiZhanJiChallengeLevelCharacterScoreInfo
		{
			CharacterId = p1.CharacterId,
			Turn = p1.Turn,
			Score = p1.Score
		};
	}

	public static TianDiZhanJiChallengeLevelCharacterScoreInfo _0024WGB(ProTianDiZhanJiChallengeLevelCharacterScoreInfo p1)
	{
		return new TianDiZhanJiChallengeLevelCharacterScoreInfo
		{
			CharacterId = p1.CharacterId,
			Turn = p1.Turn,
			Score = p1.Score
		};
	}

	public static ProTianDiZhanJiChallengeLevelDetailScoreInfo _0024xGB(TianDiZhanJiChallengeLevelDetailScoreInfo p1)
	{
		ProTianDiZhanJiChallengeLevelDetailScoreInfo proTianDiZhanJiChallengeLevelDetailScoreInfo = new ProTianDiZhanJiChallengeLevelDetailScoreInfo();
		foreach (TianDiZhanJiChallengeLevelCharacterScoreInfo characterScoreInfo in p1.CharacterScoreInfos)
		{
			proTianDiZhanJiChallengeLevelDetailScoreInfo.CharacterScoreInfos.Add(_0024wGB(characterScoreInfo));
		}
		proTianDiZhanJiChallengeLevelDetailScoreInfo.KillMonsterScore = p1.KillMonsterScore;
		proTianDiZhanJiChallengeLevelDetailScoreInfo.PickUpItemScore = p1.PickUpItemScore;
		return proTianDiZhanJiChallengeLevelDetailScoreInfo;
	}

	public static TianDiZhanJiChallengeLevelDetailScoreInfo _0024XGB(ProTianDiZhanJiChallengeLevelDetailScoreInfo p1)
	{
		TianDiZhanJiChallengeLevelDetailScoreInfo tianDiZhanJiChallengeLevelDetailScoreInfo = new TianDiZhanJiChallengeLevelDetailScoreInfo();
		foreach (ProTianDiZhanJiChallengeLevelCharacterScoreInfo characterScoreInfo in p1.CharacterScoreInfos)
		{
			tianDiZhanJiChallengeLevelDetailScoreInfo.CharacterScoreInfos.Add(_0024WGB(characterScoreInfo));
		}
		tianDiZhanJiChallengeLevelDetailScoreInfo.KillMonsterScore = p1.KillMonsterScore;
		tianDiZhanJiChallengeLevelDetailScoreInfo.PickUpItemScore = p1.PickUpItemScore;
		return tianDiZhanJiChallengeLevelDetailScoreInfo;
	}

	public static ULRBoxInfo _0024ohB(ProULRBoxInfo p1)
	{
		return new ULRBoxInfo(p2: new DateTime(p1.UnlockDate), p1: p1.BoxId, p3: p1.ULRVersion);
	}

	public static ProULRBoxInfo _0024OhB(ULRBoxInfo p1)
	{
		return new ProULRBoxInfo
		{
			BoxId = p1.BoxId,
			UnlockDate = p1.UnlockDate.Ticks,
			ULRVersion = p1.ULRVersion
		};
	}

	public static ProVoteEntryInfo _0024phB(VoteEntryInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProVoteEntryInfo
		{
			Id = p1.Id,
			HasVotePoint = p1.HasVotePoint,
			VoteTime = p1.VoteTime
		};
	}

	public static VoteEntryInfo _0024PhB(ProVoteEntryInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new VoteEntryInfo
		{
			Id = p1.Id,
			HasVotePoint = p1.HasVotePoint,
			VoteTime = p1.VoteTime
		};
	}

	public static ProVoteResultInfo _0024qhB(VoteResultInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProVoteResultInfo proVoteResultInfo = new ProVoteResultInfo();
		if (p1.Options != null)
		{
			foreach (KeyValuePair<int, int> option in p1.Options)
			{
				proVoteResultInfo.Tions.Add(option.Key, option.Value);
			}
		}
		proVoteResultInfo.VoteId = p1.VoteId;
		return proVoteResultInfo;
	}

	public static VoteResultInfo _0024QhB(ProVoteResultInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		VoteResultInfo voteResultInfo = new VoteResultInfo();
		if (p1.Tions != null)
		{
			voteResultInfo.Options = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> tion in p1.Tions)
			{
				voteResultInfo.Options.Add(tion.Key, tion.Value);
			}
		}
		voteResultInfo.VoteId = p1.VoteId;
		return voteResultInfo;
	}

	public static RandomEvent _0024rhB(ProRandomEvent p1)
	{
		return new RandomEvent(p1.EventId)
		{
			WayPointId = p1.WayPointId,
			ExpiredTime = p1.ExpiredTime
		};
	}

	public static ProRandomEvent _0024RhB(RandomEvent p1)
	{
		return new ProRandomEvent
		{
			EventId = p1.EventId,
			WayPointId = p1.WayPointId,
			ExpiredTime = p1.ExpiredTime
		};
	}

	public static ProWorldInfo _0024shB(WorldInfo p1)
	{
		return new ProWorldInfo
		{
			Id = p1.m_id,
			PlayerStayWayPointId = p1.m_playerStayWayPointId
		};
	}

	public static WorldInfo _0024ShB(ProWorldInfo p1)
	{
		return new WorldInfo(p1.Id)
		{
			m_playerStayWayPointId = p1.PlayerStayWayPointId
		};
	}

	public static WayPointChapterInfo _0024thB(ProWayPointChapterInfo p1)
	{
		return new WayPointChapterInfo
		{
			ChapterId = p1.ChapterId,
			IsCompleted = p1.IsCompleted,
			IsRewardReceived = p1.IsRewardReceived,
			OnceUnlock = p1.OnceUnlock
		};
	}

	public static ProWayPointChapterInfo _0024ThB(WayPointChapterInfo p1)
	{
		return new ProWayPointChapterInfo
		{
			ChapterId = p1.ChapterId,
			IsCompleted = p1.IsCompleted,
			IsRewardReceived = p1.IsRewardReceived,
			OnceUnlock = p1.OnceUnlock
		};
	}

	public static WorldWayPointEventInfo _0024uhB(ProWorldWayPointEventInfo p1)
	{
		return new WorldWayPointEventInfo(p1.EventId)
		{
			LastSelectIndex = (byte)p1.LastSelectIndex,
			SelectIndexMask = (byte)p1.SelectIndexMask,
			TotalCompletedTimes = p1.TotalCompletedTimes,
			DailyCompleteTimes = p1.DailyCompletesTimes,
			LastCompleteTime = new DateTime(p1.LastCompleteTime)
		};
	}

	public static ProWorldWayPointEventInfo _0024UhB(WorldWayPointEventInfo p1)
	{
		return new ProWorldWayPointEventInfo
		{
			EventId = p1.EventId,
			LastSelectIndex = p1.LastSelectIndex,
			SelectIndexMask = p1.SelectIndexMask,
			TotalCompletedTimes = p1.TotalCompletedTimes,
			DailyCompletesTimes = p1.DailyCompleteTimes,
			LastCompleteTime = p1.LastCompleteTime.Ticks
		};
	}

	public static WuDaoCupSectPassRecord _0024vhB(ProWuDaoCupSectPassRecord p1)
	{
		return new WuDaoCupSectPassRecord
		{
			SectId = p1.SectId,
			Difficulty = p1.Difficulty,
			ProsperityLevel = p1.ProsperityLevel
		};
	}

	public static ProWuDaoCupSectPassRecord _0024VhB(WuDaoCupSectPassRecord p1)
	{
		return new ProWuDaoCupSectPassRecord
		{
			SectId = p1.SectId,
			Difficulty = p1.Difficulty,
			ProsperityLevel = p1.ProsperityLevel
		};
	}

	public static RewardSlotKey _0024whB(ProWuDaoCupRewardSlot p1)
	{
		return new RewardSlotKey
		{
			Difficulty = p1.Difficulty,
			ProsperityId = p1.ProsperityId
		};
	}

	public static ProWuDaoCupRewardSlot _0024WhB(RewardSlotKey p1)
	{
		return new ProWuDaoCupRewardSlot
		{
			Difficulty = p1.Difficulty,
			ProsperityId = p1.ProsperityId
		};
	}

	public static XiyouEventInfo _0024xhB(ProXiyouCommonEventInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		XiyouEventInfo result = null;
		switch ((XiyouEventType)p1.EventType)
		{
		case XiyouEventType.XiyouEventType_Choose:
		{
			ProXiyouChooseEventInfo chooseEventInfo = p1.ChooseEventInfo;
			if (chooseEventInfo == null)
			{
				break;
			}
			XiyouChooseEventInfo xiyouChooseEventInfo = new XiyouChooseEventInfo(chooseEventInfo.BaseInfo.EventId);
			foreach (ProXiyouChooseEffectExtraInfo effectExtraInfo2 in chooseEventInfo.EffectExtraInfos)
			{
				XiyouChooseEventInfo.EffectExtraInfo effectExtraInfo = new XiyouChooseEventInfo.EffectExtraInfo
				{
					Index = effectExtraInfo2.Index,
					EffectIndex = effectExtraInfo2.EffectIndex,
					Relic = _0024IHB(effectExtraInfo2.Relic)
				};
				effectExtraInfo.IntParams.AddRange(effectExtraInfo2.IntParams);
				xiyouChooseEventInfo.EffectExtraInfos.Add(effectExtraInfo);
			}
			result = xiyouChooseEventInfo;
			break;
		}
		case XiyouEventType.XiyouEventType_Shop:
		{
			ProXiyouShopEventInfo shopEventInfo = p1.ShopEventInfo;
			if (shopEventInfo == null)
			{
				break;
			}
			XiyouShopEventInfo xiyouShopEventInfo = new XiyouShopEventInfo(shopEventInfo.BaseInfo.EventId);
			foreach (ProXiyouShopEventItemInfo shopItem in shopEventInfo.ShopItems)
			{
				xiyouShopEventInfo.ShopItems.Add(new XiyouShopEventInfo.ShopItem
				{
					Id = shopItem.Id,
					Price = shopItem.Price,
					BuyTimes = shopItem.BuyTimes,
					BuyTimesMax = shopItem.BuyTimesMax,
					Relic = _0024IHB(shopItem.Relic)
				});
			}
			result = xiyouShopEventInfo;
			break;
		}
		case XiyouEventType.XiyouEventType_Reward:
		{
			ProXiyouRewardEventInfo rewardEventInfo = p1.RewardEventInfo;
			if (rewardEventInfo == null)
			{
				break;
			}
			XiyouRewardEventInfo xiyouRewardEventInfo = new XiyouRewardEventInfo(rewardEventInfo.BaseInfo.EventId);
			foreach (ProXiyouRewardEventItemInfo rewardItem2 in rewardEventInfo.RewardItems)
			{
				XiyouRewardEventInfo.RewardItem rewardItem = new XiyouRewardEventInfo.RewardItem
				{
					Type = (XiyouRewardType)rewardItem2.Type,
					Id = rewardItem2.Id,
					Count = rewardItem2.Count,
					IsSelect = rewardItem2.IsSelect
				};
				foreach (ProXiyouRelicInfo relic in rewardItem2.Relics)
				{
					rewardItem.Relics.Add(_0024IHB(relic));
				}
				xiyouRewardEventInfo.RewardItems.Add(rewardItem);
			}
			result = xiyouRewardEventInfo;
			break;
		}
		case XiyouEventType.XiyouEventType_NormalBattle:
		case XiyouEventType.XiyouEventType_EliteBattle:
		case XiyouEventType.XiyouEventType_BossBattle:
		{
			ProXiyouBattleEventInfo battleEventInfo = p1.BattleEventInfo;
			if (battleEventInfo != null)
			{
				result = new XiyouBattleEventInfo(battleEventInfo.BaseInfo.EventId, (XiyouEventType)battleEventInfo.BaseInfo.EventType)
				{
					State = (XiyouBattleEventInfo.EventState)battleEventInfo.State,
					ExtraInfoId = battleEventInfo.ExtraInfoId
				};
			}
			break;
		}
		}
		return result;
	}

	public static ProXiyouCommonEventInfo _0024XhB(XiyouEventInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProXiyouCommonEventInfo proXiyouCommonEventInfo = new ProXiyouCommonEventInfo
		{
			EventType = (int)p1.EventType
		};
		ProXiyouEventInfo baseInfo = new ProXiyouEventInfo
		{
			EventId = p1.EventId,
			EventType = (int)p1.EventType
		};
		switch (p1.EventType)
		{
		case XiyouEventType.XiyouEventType_NormalBattle:
		case XiyouEventType.XiyouEventType_EliteBattle:
		case XiyouEventType.XiyouEventType_BossBattle:
			if (p1 is XiyouBattleEventInfo xiyouBattleEventInfo)
			{
				proXiyouCommonEventInfo.BattleEventInfo = new ProXiyouBattleEventInfo
				{
					BaseInfo = baseInfo,
					State = (int)xiyouBattleEventInfo.State,
					ExtraInfoId = xiyouBattleEventInfo.ExtraInfoId
				};
			}
			break;
		case XiyouEventType.XiyouEventType_Choose:
			if (!(p1 is XiyouChooseEventInfo xiyouChooseEventInfo))
			{
				break;
			}
			proXiyouCommonEventInfo.ChooseEventInfo = new ProXiyouChooseEventInfo
			{
				BaseInfo = baseInfo
			};
			foreach (XiyouChooseEventInfo.EffectExtraInfo effectExtraInfo in xiyouChooseEventInfo.EffectExtraInfos)
			{
				ProXiyouChooseEffectExtraInfo proXiyouChooseEffectExtraInfo = new ProXiyouChooseEffectExtraInfo
				{
					Index = effectExtraInfo.Index,
					EffectIndex = effectExtraInfo.EffectIndex,
					Relic = _0024iHB(effectExtraInfo.Relic)
				};
				proXiyouChooseEffectExtraInfo.IntParams.AddRange(effectExtraInfo.IntParams);
				proXiyouCommonEventInfo.ChooseEventInfo.EffectExtraInfos.Add(proXiyouChooseEffectExtraInfo);
			}
			break;
		case XiyouEventType.XiyouEventType_Shop:
			if (!(p1 is XiyouShopEventInfo xiyouShopEventInfo))
			{
				break;
			}
			proXiyouCommonEventInfo.ShopEventInfo = new ProXiyouShopEventInfo
			{
				BaseInfo = baseInfo
			};
			foreach (XiyouShopEventInfo.ShopItem shopItem in xiyouShopEventInfo.ShopItems)
			{
				proXiyouCommonEventInfo.ShopEventInfo.ShopItems.Add(new ProXiyouShopEventItemInfo
				{
					Id = shopItem.Id,
					Price = shopItem.Price,
					BuyTimes = shopItem.BuyTimes,
					BuyTimesMax = shopItem.BuyTimesMax,
					Relic = _0024iHB(shopItem.Relic)
				});
			}
			break;
		case XiyouEventType.XiyouEventType_Reward:
			if (!(p1 is XiyouRewardEventInfo xiyouRewardEventInfo))
			{
				break;
			}
			proXiyouCommonEventInfo.RewardEventInfo = new ProXiyouRewardEventInfo
			{
				BaseInfo = baseInfo
			};
			foreach (XiyouRewardEventInfo.RewardItem rewardItem in xiyouRewardEventInfo.RewardItems)
			{
				ProXiyouRewardEventItemInfo proXiyouRewardEventItemInfo = new ProXiyouRewardEventItemInfo
				{
					Type = (int)rewardItem.Type,
					Id = rewardItem.Id,
					Count = rewardItem.Count,
					IsSelect = rewardItem.IsSelect
				};
				foreach (XiyouRelicInfo relic in rewardItem.Relics)
				{
					proXiyouRewardEventItemInfo.Relics.Add(_0024iHB(relic));
				}
				proXiyouCommonEventInfo.RewardEventInfo.RewardItems.Add(proXiyouRewardEventItemInfo);
			}
			break;
		}
		return proXiyouCommonEventInfo;
	}

	public static XiyouWayPointInfo _0024yhB(ProXiyouWayPointInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new XiyouWayPointInfo
		{
			ConfId = p1.ConfId,
			Index = p1.Index,
			Type = (XiyouWayPointType)p1.Type,
			IsLevelPostEventComplete = p1.IsLevelPostEventComplete,
			EventInfo = _0024xhB(p1.CommonEventInfo)
		};
	}

	public static ProXiyouWayPointInfo _0024YhB(XiyouWayPointInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new ProXiyouWayPointInfo
		{
			ConfId = p1.ConfId,
			Index = p1.Index,
			Type = (int)p1.Type,
			IsLevelPostEventComplete = p1.IsLevelPostEventComplete,
			CommonEventInfo = _0024XhB(p1.EventInfo)
		};
	}

	public static XiyouMapInfo _0024zhB(ProXiyouMapInfo p1)
	{
		XiyouMapInfo xiyouMapInfo = new XiyouMapInfo();
		foreach (ProInt32List linkInfo in p1.LinkInfoList)
		{
			xiyouMapInfo.LinkInfoList.Add(_0024Yzb(linkInfo));
		}
		foreach (ProInt32List wayPointGroupConfId in p1.WayPointGroupConfIdList)
		{
			xiyouMapInfo.WayPointGroupConfIdList.Add(_0024Yzb(wayPointGroupConfId));
		}
		return xiyouMapInfo;
	}

	public static ProXiyouMapInfo _0024ZhB(XiyouMapInfo p1)
	{
		ProXiyouMapInfo proXiyouMapInfo = new ProXiyouMapInfo();
		foreach (List<int> linkInfo in p1.LinkInfoList)
		{
			proXiyouMapInfo.LinkInfoList.Add(_0024yzb(linkInfo));
		}
		foreach (List<int> wayPointGroupConfId in p1.WayPointGroupConfIdList)
		{
			proXiyouMapInfo.WayPointGroupConfIdList.Add(_0024yzb(wayPointGroupConfId));
		}
		return proXiyouMapInfo;
	}

	public static XiyouCardShopInfo _0024aHB(ProXiyouCardShopInfo p1)
	{
		XiyouCardShopInfo xiyouCardShopInfo = new XiyouCardShopInfo
		{
			OpenedPackInfo = _0024cHB(p1.OpenedPackInfo),
			PackCoinCount = p1.PackCoinCount,
			CustomizeCardTimes = p1.CustomizeCardTimes
		};
		foreach (KeyValuePair<int, int> item in p1.PackId2Count)
		{
			xiyouCardShopInfo.PackId2Count.Add(item.Key, item.Value);
		}
		return xiyouCardShopInfo;
	}

	public static ProXiyouCardShopInfo _0024AHB(XiyouCardShopInfo p1)
	{
		ProXiyouCardShopInfo proXiyouCardShopInfo = new ProXiyouCardShopInfo
		{
			OpenedPackInfo = _0024CHB(p1.OpenedPackInfo),
			PackCoinCount = p1.PackCoinCount,
			CustomizeCardTimes = p1.CustomizeCardTimes
		};
		foreach (KeyValuePair<int, int> item in p1.PackId2Count)
		{
			proXiyouCardShopInfo.PackId2Count.Add(item.Key, item.Value);
		}
		return proXiyouCardShopInfo;
	}

	public static XiyouGameInfo _0024bHB(ProXiyouGameInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		XiyouGameInfo xiyouGameInfo = new XiyouGameInfo
		{
			GameConfId = p1.GameConfId,
			DifficultyConfId = p1.DifficultyConfId,
			Level = p1.Level,
			Gold = p1.Gold,
			IsFinish = p1.IsFinish,
			MonsterRefinerId = p1.MonsterRefinerId,
			CardGroupInfo = _0024WfB(p1.CardGroupInfo),
			CurWayPoint = _0024yhB(p1.CurWayPoint),
			MapInfo = _0024zhB(p1.MapInfo),
			CardShopInfo = _0024aHB(p1.CardShopInfo),
			RandomSeed = p1.RandomSeed,
			MosterRefinerCurHp = p1.MosterRefinerCurHp,
			MosterRefinerHpMax = p1.MosterRefinerHpMax
		};
		foreach (ProXiyouRelicInfo relicInfo in p1.RelicInfos)
		{
			xiyouGameInfo.RelicInfos.Add(_0024IHB(relicInfo));
		}
		xiyouGameInfo.FacultyIds.AddRange(p1.FacultyIds);
		xiyouGameInfo.SelectedWayPointIdxList.AddRange(p1.SelectedWayPointIdxList);
		xiyouGameInfo.CompletedWayPointIdList.AddRange(p1.CompletedWayPointIdList);
		foreach (int completeEventId in p1.CompleteEventIds)
		{
			xiyouGameInfo.CompleteEventIds.Add(completeEventId);
		}
		return xiyouGameInfo;
	}

	public static ProXiyouGameInfo _0024BHB(XiyouGameInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProXiyouGameInfo proXiyouGameInfo = new ProXiyouGameInfo
		{
			GameConfId = p1.GameConfId,
			DifficultyConfId = p1.DifficultyConfId,
			Level = p1.Level,
			Gold = p1.Gold,
			IsFinish = p1.IsFinish,
			MonsterRefinerId = p1.MonsterRefinerId,
			CardGroupInfo = _0024xfB(p1.CardGroupInfo),
			CurWayPoint = _0024YhB(p1.CurWayPoint),
			MapInfo = _0024ZhB(p1.MapInfo),
			CardShopInfo = _0024AHB(p1.CardShopInfo),
			RandomSeed = p1.RandomSeed,
			MosterRefinerCurHp = p1.MosterRefinerCurHp,
			MosterRefinerHpMax = p1.MosterRefinerHpMax
		};
		foreach (XiyouRelicInfo relicInfo in p1.RelicInfos)
		{
			proXiyouGameInfo.RelicInfos.Add(_0024iHB(relicInfo));
		}
		proXiyouGameInfo.FacultyIds.AddRange(p1.FacultyIds);
		proXiyouGameInfo.SelectedWayPointIdxList.AddRange(p1.SelectedWayPointIdxList);
		proXiyouGameInfo.CompletedWayPointIdList.AddRange(p1.CompletedWayPointIdList);
		foreach (int completeEventId in p1.CompleteEventIds)
		{
			proXiyouGameInfo.CompleteEventIds.Add(completeEventId);
		}
		return proXiyouGameInfo;
	}

	public static XiyouOpenedCardPackInfo _0024cHB(ProXiyouOpenedCardPackInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		XiyouOpenedCardPackInfo xiyouOpenedCardPackInfo = new XiyouOpenedCardPackInfo();
		xiyouOpenedCardPackInfo.PackId = p1.PackId;
		xiyouOpenedCardPackInfo.SelectCount = p1.SelectCount;
		xiyouOpenedCardPackInfo.IsLucky = p1.IsLucky;
		xiyouOpenedCardPackInfo.PackCards.AddRange(p1.PackCards);
		return xiyouOpenedCardPackInfo;
	}

	public static ProXiyouOpenedCardPackInfo _0024CHB(XiyouOpenedCardPackInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProXiyouOpenedCardPackInfo proXiyouOpenedCardPackInfo = new ProXiyouOpenedCardPackInfo();
		proXiyouOpenedCardPackInfo.PackId = p1.PackId;
		proXiyouOpenedCardPackInfo.SelectCount = p1.SelectCount;
		proXiyouOpenedCardPackInfo.IsLucky = p1.IsLucky;
		proXiyouOpenedCardPackInfo.PackCards.AddRange(p1.PackCards);
		return proXiyouOpenedCardPackInfo;
	}

	public static ProXiyouWayPointBattleResultInfo _0024dHB(XiyouWayPointBattleResultInfo p1)
	{
		ProXiyouWayPointBattleResultInfo proXiyouWayPointBattleResultInfo = new ProXiyouWayPointBattleResultInfo();
		proXiyouWayPointBattleResultInfo.EventId = p1.EventId;
		proXiyouWayPointBattleResultInfo.IsWin = p1.IsWin;
		proXiyouWayPointBattleResultInfo.Rewards.AddRange(_0024aWb(p1.Rewards));
		proXiyouWayPointBattleResultInfo.AchievementIds.AddRange(p1.AchievementIds);
		proXiyouWayPointBattleResultInfo.MosterRefinerCurHp = p1.MosterRefinerCurHp;
		return proXiyouWayPointBattleResultInfo;
	}

	public static XiyouWayPointBattleResultInfo _0024DHB(ProXiyouWayPointBattleResultInfo p1)
	{
		XiyouWayPointBattleResultInfo xiyouWayPointBattleResultInfo = new XiyouWayPointBattleResultInfo();
		xiyouWayPointBattleResultInfo.EventId = p1.EventId;
		xiyouWayPointBattleResultInfo.IsWin = p1.IsWin;
		xiyouWayPointBattleResultInfo.Rewards.AddRange(_0024Zwb(p1.Rewards));
		xiyouWayPointBattleResultInfo.AchievementIds.AddRange(p1.AchievementIds);
		xiyouWayPointBattleResultInfo.MosterRefinerCurHp = p1.MosterRefinerCurHp;
		return xiyouWayPointBattleResultInfo;
	}

	public static ProXiyouBossBattleResultInfo _0024eHB(XiyouBossBattleResultInfo p1)
	{
		ProXiyouBossBattleResultInfo proXiyouBossBattleResultInfo = new ProXiyouBossBattleResultInfo();
		proXiyouBossBattleResultInfo.GameRecordId = p1.GameRecordId;
		proXiyouBossBattleResultInfo.IsWin = p1.IsWin;
		proXiyouBossBattleResultInfo.Rewards.AddRange(_0024aWb(p1.Rewards));
		proXiyouBossBattleResultInfo.BattleDamage = p1.BattleDamage;
		proXiyouBossBattleResultInfo.DamageRewardId.AddRange(p1.DamageRewards);
		proXiyouBossBattleResultInfo.AchievementIds.AddRange(p1.AchievementIds);
		return proXiyouBossBattleResultInfo;
	}

	public static XiyouBossBattleResultInfo _0024EHB(ProXiyouBossBattleResultInfo p1)
	{
		XiyouBossBattleResultInfo xiyouBossBattleResultInfo = new XiyouBossBattleResultInfo();
		xiyouBossBattleResultInfo.GameRecordId = p1.GameRecordId;
		xiyouBossBattleResultInfo.IsWin = p1.IsWin;
		xiyouBossBattleResultInfo.Rewards.AddRange(_0024Zwb(p1.Rewards));
		xiyouBossBattleResultInfo.BattleDamage = p1.BattleDamage;
		xiyouBossBattleResultInfo.DamageRewards.AddRange(p1.DamageRewardId);
		xiyouBossBattleResultInfo.AchievementIds.AddRange(p1.AchievementIds);
		return xiyouBossBattleResultInfo;
	}

	public static ProXiyouBossBattleInfo _0024fHB(XiyouBossBattleInfo p1)
	{
		return new ProXiyouBossBattleInfo
		{
			Id = p1.Id,
			DamageMax = p1.DamageMax
		};
	}

	public static XiyouBossBattleInfo _0024FHB(ProXiyouBossBattleInfo p1)
	{
		return new XiyouBossBattleInfo(p1.Id, p1.DamageMax);
	}

	public static ProXiyouBossInfo _0024gHB(XiyouBossInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProXiyouBossInfo proXiyouBossInfo = new ProXiyouBossInfo();
		proXiyouBossInfo.UnlockTime = p1.UnlockTime.Ticks;
		foreach (XiyouBossBattleInfo value in p1.BossBattleInfos.Values)
		{
			ProXiyouBossBattleInfo item = _0024fHB(value);
			proXiyouBossInfo.BossBattleInfos.Add(item);
		}
		return proXiyouBossInfo;
	}

	public static XiyouBossInfo _0024GHB(ProXiyouBossInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		XiyouBossInfo xiyouBossInfo = new XiyouBossInfo();
		xiyouBossInfo.UnlockTime = new DateTime(p1.UnlockTime);
		foreach (ProXiyouBossBattleInfo bossBattleInfo in p1.BossBattleInfos)
		{
			XiyouBossBattleInfo xiyouBossBattleInfo = _0024FHB(bossBattleInfo);
			xiyouBossInfo.BossBattleInfos.set_Item(xiyouBossBattleInfo.Id, xiyouBossBattleInfo);
		}
		return xiyouBossInfo;
	}

	public static ProXiyouGameRecordSaveInfo _0024hHB(XiyouGameRecordInfo p1)
	{
		ProXiyouGameRecordSaveInfo proXiyouGameRecordSaveInfo = new ProXiyouGameRecordSaveInfo();
		proXiyouGameRecordSaveInfo.DifficultyConfId = p1.DifficultyConfId;
		proXiyouGameRecordSaveInfo.GameConfId = p1.GameConfId;
		proXiyouGameRecordSaveInfo.CardGroup = _0024xfB(p1.CardGroupInfo);
		foreach (XiyouRelicInfo relicInfo in p1.RelicInfos)
		{
			proXiyouGameRecordSaveInfo.RelicInfos.Add(_0024iHB(relicInfo));
		}
		return proXiyouGameRecordSaveInfo;
	}

	public static XiyouGameRecordInfo _0024HHB(ProXiyouGameRecordSaveInfo p1)
	{
		XiyouGameRecordInfo xiyouGameRecordInfo = new XiyouGameRecordInfo(_0024WfB(p1.CardGroup));
		xiyouGameRecordInfo.DifficultyConfId = p1.DifficultyConfId;
		xiyouGameRecordInfo.GameConfId = p1.GameConfId;
		foreach (ProXiyouRelicInfo relicInfo in p1.RelicInfos)
		{
			xiyouGameRecordInfo.RelicInfos.Add(_0024IHB(relicInfo));
		}
		return xiyouGameRecordInfo;
	}

	public static ProXiyouRelicInfo _0024iHB(XiyouRelicInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProXiyouRelicInfo proXiyouRelicInfo = new ProXiyouRelicInfo();
		proXiyouRelicInfo.Id = p1.m_id;
		proXiyouRelicInfo.InsId = p1.m_insId;
		proXiyouRelicInfo.ParamsInt.AddRange(p1.m_paramsInt);
		return proXiyouRelicInfo;
	}

	public static XiyouRelicInfo _0024IHB(ProXiyouRelicInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		XiyouRelicInfo xiyouRelicInfo = new XiyouRelicInfo(p1.Id, p1.InsId);
		xiyouRelicInfo.m_paramsInt.AddRange(p1.ParamsInt);
		return xiyouRelicInfo;
	}

	public static XiyouGlobalInfo _0024jHB(ProXiyouGlobalInfo p1)
	{
		XiyouGlobalInfo xiyouGlobalInfo = new XiyouGlobalInfo();
		xiyouGlobalInfo.GameConfId = p1.GameConfId;
		xiyouGlobalInfo.HighestPassedLevel = p1.HighestPassedLevel;
		xiyouGlobalInfo.UnlockedInitRelicIds.AddRange(p1.UnlockedInitRelicIds);
		xiyouGlobalInfo.UnlockedInitMonsterRefinerIds.AddRange(p1.UnlockedInitMonsterRefinerIds);
		xiyouGlobalInfo.UnlockedCanByCardPackIds.AddRange(p1.UnlockedCanByCardPackIds);
		return xiyouGlobalInfo;
	}

	public static ProXiyouGlobalInfo _0024JHB(XiyouGlobalInfo p1)
	{
		ProXiyouGlobalInfo proXiyouGlobalInfo = new ProXiyouGlobalInfo();
		proXiyouGlobalInfo.GameConfId = p1.GameConfId;
		proXiyouGlobalInfo.HighestPassedLevel = p1.HighestPassedLevel;
		proXiyouGlobalInfo.UnlockedInitRelicIds.AddRange(p1.UnlockedInitRelicIds);
		proXiyouGlobalInfo.UnlockedInitMonsterRefinerIds.AddRange(p1.UnlockedInitMonsterRefinerIds);
		proXiyouGlobalInfo.UnlockedCanByCardPackIds.AddRange(p1.UnlockedCanByCardPackIds);
		return proXiyouGlobalInfo;
	}

	public static ProYunShanEntryInfo _0024kHB(YunShanEntryInfo p1)
	{
		ProYunShanEntryInfo proYunShanEntryInfo = new ProYunShanEntryInfo();
		proYunShanEntryInfo.Id = p1.Id;
		proYunShanEntryInfo.Level = p1.Level;
		proYunShanEntryInfo.Exp = p1.Exp;
		proYunShanEntryInfo.InstanceGeneratorId = p1.InstanceGeneratorId;
		proYunShanEntryInfo.ReceivedRewardAreas.AddRange(p1.ReceivedRewardAreas);
		foreach (KeyValuePair<int, YunShanActorInfo> actor in p1.Actors)
		{
			proYunShanEntryInfo.Actors.Add(_0024lHB(actor.Value));
		}
		foreach (KeyValuePair<int, YunShanGuardInfo> guard in p1.Guards)
		{
			proYunShanEntryInfo.Guards.Add(_0024mHB(guard.Value));
		}
		proYunShanEntryInfo.FinishedEvents.AddRange(p1.FinishedEvents);
		proYunShanEntryInfo.FinishedRepeats.AddRange(p1.FinishedRepeats);
		proYunShanEntryInfo.RefineDemonInfo = _0024pHB(p1.RefineDemonInfo);
		proYunShanEntryInfo.ClientData = _0024rHB(p1.ClientData);
		return proYunShanEntryInfo;
	}

	public static YunShanEntryInfo _0024KHB(ProYunShanEntryInfo p1)
	{
		YunShanEntryInfo yunShanEntryInfo = new YunShanEntryInfo();
		yunShanEntryInfo.Id = p1.Id;
		yunShanEntryInfo.Level = p1.Level;
		yunShanEntryInfo.Exp = p1.Exp;
		yunShanEntryInfo.InstanceGeneratorId = p1.InstanceGeneratorId;
		foreach (int receivedRewardArea in p1.ReceivedRewardAreas)
		{
			yunShanEntryInfo.ReceivedRewardAreas.Add(receivedRewardArea);
		}
		foreach (ProYunShanActorInfo actor in p1.Actors)
		{
			YunShanActorInfo yunShanActorInfo = _0024LHB(actor);
			yunShanEntryInfo.Actors.Add(yunShanActorInfo.CharId, yunShanActorInfo);
		}
		foreach (ProYunShanGuardInfo guard in p1.Guards)
		{
			YunShanGuardInfo yunShanGuardInfo = _0024MHB(guard);
			yunShanEntryInfo.Guards.Add(yunShanGuardInfo.InstanceId, yunShanGuardInfo);
		}
		foreach (int finishedEvent in p1.FinishedEvents)
		{
			yunShanEntryInfo.FinishedEvents.Add(finishedEvent);
		}
		foreach (int finishedRepeat in p1.FinishedRepeats)
		{
			yunShanEntryInfo.FinishedRepeats.Add(finishedRepeat);
		}
		if (p1.RefineDemonInfo != null)
		{
			yunShanEntryInfo.RefineDemonInfo = _0024PHB(p1.RefineDemonInfo);
		}
		if (p1.ClientData != null)
		{
			yunShanEntryInfo.ClientData = _0024RHB(p1.ClientData);
		}
		return yunShanEntryInfo;
	}

	public static ProYunShanActorInfo _0024lHB(YunShanActorInfo p1)
	{
		ProYunShanActorInfo proYunShanActorInfo = new ProYunShanActorInfo();
		proYunShanActorInfo.CharId = p1.CharId;
		proYunShanActorInfo.CanUse = p1.CanUse;
		proYunShanActorInfo.Skills.AddRange(p1.Skills);
		proYunShanActorInfo.PassiveSkills.AddRange(p1.PassiveSkills);
		proYunShanActorInfo.Guards.AddRange(p1._0024Bob());
		return proYunShanActorInfo;
	}

	public static YunShanActorInfo _0024LHB(ProYunShanActorInfo p1)
	{
		YunShanActorInfo yunShanActorInfo = new YunShanActorInfo();
		yunShanActorInfo.CharId = p1.CharId;
		yunShanActorInfo.CanUse = p1.CanUse;
		yunShanActorInfo.Skills.AddRange(p1.Skills);
		yunShanActorInfo.PassiveSkills.AddRange(p1.PassiveSkills);
		yunShanActorInfo._0024bob(p1.Guards);
		return yunShanActorInfo;
	}

	public static ProYunShanGuardInfo _0024mHB(YunShanGuardInfo p1)
	{
		return new ProYunShanGuardInfo
		{
			InstanceId = p1.InstanceId,
			ItemId = p1.ItemId
		};
	}

	public static YunShanGuardInfo _0024MHB(ProYunShanGuardInfo p1)
	{
		return new YunShanGuardInfo
		{
			InstanceId = p1.InstanceId,
			ItemId = p1.ItemId
		};
	}

	public static ProYunShanEventBattleParam _0024nHB(YunShanEventBattleParam p1)
	{
		return new ProYunShanEventBattleParam
		{
			Record = _0024KWb(p1.Record),
			StatisticsInfo = _0024Pxb(p1.StatisticsInfo)
		};
	}

	public static YunShanEventBattleParam _0024NHB(ProYunShanEventBattleParam p1)
	{
		return new YunShanEventBattleParam
		{
			Record = _0024kWb(p1.Record),
			StatisticsInfo = _0024pxb(p1.StatisticsInfo)
		};
	}

	public static ProYunShanEventBattleResult _0024oHB(YunShanEventBattleResult p1)
	{
		return new ProYunShanEventBattleResult
		{
			IsWin = p1.IsWin
		};
	}

	public static YunShanEventBattleResult _0024OHB(ProYunShanEventBattleResult p1)
	{
		return new YunShanEventBattleResult
		{
			IsWin = p1.IsWin
		};
	}

	public static ProYunShanRefineDemonInfo _0024pHB(YunShanRefineDemonInfo p1)
	{
		ProYunShanRefineDemonInfo proYunShanRefineDemonInfo = new ProYunShanRefineDemonInfo();
		proYunShanRefineDemonInfo.BestRecordScore = p1.BestRecordScore;
		if (p1.CompletedFixOrders != null)
		{
			foreach (int completedFixOrder in p1.CompletedFixOrders)
			{
				proYunShanRefineDemonInfo.CompletedFixOrders.Add(completedFixOrder);
			}
		}
		return proYunShanRefineDemonInfo;
	}

	public static YunShanRefineDemonInfo _0024PHB(ProYunShanRefineDemonInfo p1)
	{
		YunShanRefineDemonInfo yunShanRefineDemonInfo = new YunShanRefineDemonInfo();
		yunShanRefineDemonInfo.BestRecordScore = p1.BestRecordScore;
		if (p1.CompletedFixOrders != null)
		{
			foreach (int completedFixOrder in p1.CompletedFixOrders)
			{
				yunShanRefineDemonInfo.CompletedFixOrders.Add(completedFixOrder);
			}
		}
		return yunShanRefineDemonInfo;
	}

	public static ProYunShanRefineDemonSingleGameStatistic _0024qHB(YunShanRefineDemonSingleGameStatistic p1)
	{
		if (p1 == null)
		{
			return null;
		}
		ProYunShanRefineDemonSingleGameStatistic proYunShanRefineDemonSingleGameStatistic = new ProYunShanRefineDemonSingleGameStatistic();
		proYunShanRefineDemonSingleGameStatistic.Score = p1.Score;
		proYunShanRefineDemonSingleGameStatistic.BonusOrderCount = p1.BonusOrderCount;
		proYunShanRefineDemonSingleGameStatistic.RandomOrderCount = p1.RandomOrderCount;
		if (p1.FixOrderList != null)
		{
			proYunShanRefineDemonSingleGameStatistic.CompleteFixOrders.AddRange(p1.FixOrderList);
		}
		return proYunShanRefineDemonSingleGameStatistic;
	}

	public static YunShanRefineDemonSingleGameStatistic _0024QHB(ProYunShanRefineDemonSingleGameStatistic p1)
	{
		if (p1 == null)
		{
			return null;
		}
		YunShanRefineDemonSingleGameStatistic yunShanRefineDemonSingleGameStatistic = new YunShanRefineDemonSingleGameStatistic();
		yunShanRefineDemonSingleGameStatistic.Score = p1.Score;
		yunShanRefineDemonSingleGameStatistic.BonusOrderCount = p1.BonusOrderCount;
		yunShanRefineDemonSingleGameStatistic.RandomOrderCount = p1.RandomOrderCount;
		if (p1.CompleteFixOrders != null)
		{
			yunShanRefineDemonSingleGameStatistic.FixOrderList.AddRange(p1.CompleteFixOrders);
		}
		return yunShanRefineDemonSingleGameStatistic;
	}

	public static ProYunShanClientData _0024rHB(YunShanClientData p1)
	{
		ProYunShanClientData proYunShanClientData = new ProYunShanClientData();
		proYunShanClientData.TeamLevel = p1.TeamLevel;
		proYunShanClientData.TeamExp = p1.TeamExp;
		proYunShanClientData.TeamMemberList.AddRange(p1.TeamMemberList);
		return proYunShanClientData;
	}

	public static YunShanClientData _0024RHB(ProYunShanClientData p1)
	{
		if (p1 == null)
		{
			return null;
		}
		YunShanClientData yunShanClientData = new YunShanClientData();
		yunShanClientData.TeamLevel = p1.TeamLevel;
		yunShanClientData.TeamExp = p1.TeamExp;
		yunShanClientData.TeamMemberList.AddRange(p1.TeamMemberList);
		return yunShanClientData;
	}
}
