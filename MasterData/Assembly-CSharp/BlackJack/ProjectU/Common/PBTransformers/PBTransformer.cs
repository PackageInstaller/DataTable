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
	private static readonly DateTime _0024oab = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	public static AbyssReappearLevelInfo _0024Svb(ProAbyssReappearLevelInfo _1)
	{
		return new AbyssReappearLevelInfo(_1.LevelId)
		{
			TopDamage = _1.TopDamage,
			RewardRelatedValue = _1.RewardRelatedValue,
			ClaimedTopRewardIndex = _1.ClaimedTopRewardIndex
		};
	}

	public static ProAbyssReappearLevelInfo _0024tvb(AbyssReappearLevelInfo _1)
	{
		return new ProAbyssReappearLevelInfo
		{
			LevelId = _1.LevelId,
			TopDamage = _1.TopDamage,
			RewardRelatedValue = _1.RewardRelatedValue,
			ClaimedTopRewardIndex = _1.ClaimedTopRewardIndex
		};
	}

	public static AbyssReappearLevelCompletedInfo _0024Tvb(ProAbyssReappearLevelCompletedInfo _1)
	{
		AbyssReappearLevelCompletedInfo abyssReappearLevelCompletedInfo = new AbyssReappearLevelCompletedInfo();
		foreach (ProCharSimpleInfo completedTopDamageCharInfo in _1.CompletedTopDamageCharInfos)
		{
			CharSimpleInfo item = _0024iXb(completedTopDamageCharInfo);
			abyssReappearLevelCompletedInfo.CompletedTopDamageCharInfos.Add(item);
		}
		return abyssReappearLevelCompletedInfo;
	}

	public static ProAbyssReappearLevelCompletedInfo _0024uvb(AbyssReappearLevelCompletedInfo _1)
	{
		ProAbyssReappearLevelCompletedInfo proAbyssReappearLevelCompletedInfo = new ProAbyssReappearLevelCompletedInfo();
		foreach (CharSimpleInfo completedTopDamageCharInfo in _1.CompletedTopDamageCharInfos)
		{
			ProCharSimpleInfo item = _0024IXb(completedTopDamageCharInfo);
			proAbyssReappearLevelCompletedInfo.CompletedTopDamageCharInfos.Add(item);
		}
		return proAbyssReappearLevelCompletedInfo;
	}

	public static AbysslChallengeOpenLevelInfo _0024Uvb(ProAbysslChallengeOpenLevelInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		AbysslChallengeOpenLevelInfo abysslChallengeOpenLevelInfo = new AbysslChallengeOpenLevelInfo();
		abysslChallengeOpenLevelInfo.LevelId = _1.LevelId;
		abysslChallengeOpenLevelInfo.StartTime = new DateTime(_1.StartTime);
		abysslChallengeOpenLevelInfo.EndTime = new DateTime(_1.EndTime);
		abysslChallengeOpenLevelInfo.AffixIds.AddRange(_1.AffixIds);
		return abysslChallengeOpenLevelInfo;
	}

	public static ProAbysslChallengeOpenLevelInfo _0024vvb(AbysslChallengeOpenLevelInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProAbysslChallengeOpenLevelInfo proAbysslChallengeOpenLevelInfo = new ProAbysslChallengeOpenLevelInfo();
		proAbysslChallengeOpenLevelInfo.StartTime = _1.StartTime.Ticks;
		proAbysslChallengeOpenLevelInfo.EndTime = _1.EndTime.Ticks;
		proAbysslChallengeOpenLevelInfo.LevelId = _1.LevelId;
		proAbysslChallengeOpenLevelInfo.AffixIds.AddRange(_1.AffixIds);
		return proAbysslChallengeOpenLevelInfo;
	}

	public static AbysslChallengeLevelCompletedInfo _0024Vvb(ProAbysslChallengeLevelCompletedInfo _1)
	{
		AbysslChallengeLevelCompletedInfo abysslChallengeLevelCompletedInfo = new AbysslChallengeLevelCompletedInfo();
		foreach (ProCharSimpleInfo completedTopDamageCharInfo in _1.CompletedTopDamageCharInfos)
		{
			abysslChallengeLevelCompletedInfo.CompletedCharSimpleInfos.Add(_0024iXb(completedTopDamageCharInfo));
		}
		foreach (ProAbysslChallengeCompletedTopDamageCharInfos oldCompletedTopDamageCharInfo in _1.OldCompletedTopDamageCharInfos)
		{
			List<CharSimpleInfo> list = new List<CharSimpleInfo>();
			foreach (ProCharSimpleInfo charInfo in oldCompletedTopDamageCharInfo.CharInfos)
			{
				CharSimpleInfo item = _0024iXb(charInfo);
				list.Add(item);
			}
			abysslChallengeLevelCompletedInfo.OldCompletedCharSimpleInfos.set_Item(oldCompletedTopDamageCharInfo.RankIndex, list);
		}
		foreach (ProPlayerTeamBattleFormationReInforceItem reInforceSkill in _1.ReInforceSkills)
		{
			abysslChallengeLevelCompletedInfo.ReInforceSkills.Add(_0024Mwb(reInforceSkill));
		}
		foreach (ProAbysslChallengeCompletedTopDamageReInforceSkills oldReInforceSkill in _1.OldReInforceSkills)
		{
			List<PlayerTeamBattleFormationInfo.ReInforceItem> list2 = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
			foreach (ProPlayerTeamBattleFormationReInforceItem reInforceSkill2 in oldReInforceSkill.ReInforceSkills)
			{
				PlayerTeamBattleFormationInfo.ReInforceItem item2 = _0024Mwb(reInforceSkill2);
				list2.Add(item2);
			}
			abysslChallengeLevelCompletedInfo.OldReInforceSkills.set_Item(oldReInforceSkill.RankIndex, list2);
		}
		abysslChallengeLevelCompletedInfo.RankIndex = _1.RankIndex;
		return abysslChallengeLevelCompletedInfo;
	}

	public static ProAbysslChallengeLevelCompletedInfo _0024wvb(AbysslChallengeLevelCompletedInfo _1)
	{
		ProAbysslChallengeLevelCompletedInfo proAbysslChallengeLevelCompletedInfo = new ProAbysslChallengeLevelCompletedInfo();
		foreach (CharSimpleInfo completedCharSimpleInfo in _1.CompletedCharSimpleInfos)
		{
			proAbysslChallengeLevelCompletedInfo.CompletedTopDamageCharInfos.Add(_0024IXb(completedCharSimpleInfo));
		}
		foreach (KeyValuePair<int, List<CharSimpleInfo>> oldCompletedCharSimpleInfo in _1.OldCompletedCharSimpleInfos)
		{
			ProAbysslChallengeCompletedTopDamageCharInfos proAbysslChallengeCompletedTopDamageCharInfos = new ProAbysslChallengeCompletedTopDamageCharInfos();
			proAbysslChallengeCompletedTopDamageCharInfos.RankIndex = oldCompletedCharSimpleInfo.Key;
			foreach (CharSimpleInfo item in oldCompletedCharSimpleInfo.Value)
			{
				proAbysslChallengeCompletedTopDamageCharInfos.CharInfos.Add(_0024IXb(item));
			}
			proAbysslChallengeLevelCompletedInfo.OldCompletedTopDamageCharInfos.Add(proAbysslChallengeCompletedTopDamageCharInfos);
		}
		foreach (PlayerTeamBattleFormationInfo.ReInforceItem reInforceSkill in _1.ReInforceSkills)
		{
			proAbysslChallengeLevelCompletedInfo.ReInforceSkills.Add(_0024nwb(reInforceSkill));
		}
		foreach (KeyValuePair<int, List<PlayerTeamBattleFormationInfo.ReInforceItem>> oldReInforceSkill in _1.OldReInforceSkills)
		{
			ProAbysslChallengeCompletedTopDamageReInforceSkills proAbysslChallengeCompletedTopDamageReInforceSkills = new ProAbysslChallengeCompletedTopDamageReInforceSkills();
			proAbysslChallengeCompletedTopDamageReInforceSkills.RankIndex = oldReInforceSkill.Key;
			foreach (PlayerTeamBattleFormationInfo.ReInforceItem item2 in oldReInforceSkill.Value)
			{
				proAbysslChallengeCompletedTopDamageReInforceSkills.ReInforceSkills.Add(_0024nwb(item2));
			}
			proAbysslChallengeLevelCompletedInfo.OldReInforceSkills.Add(proAbysslChallengeCompletedTopDamageReInforceSkills);
		}
		proAbysslChallengeLevelCompletedInfo.RankIndex = _1.RankIndex;
		return proAbysslChallengeLevelCompletedInfo;
	}

	public static AbyssChallengeRoundGlobalInfo _0024Wvb(ProAbyssChallengeRoundGlobalInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		AbyssChallengeRoundGlobalInfo abyssChallengeRoundGlobalInfo = new AbyssChallengeRoundGlobalInfo();
		abyssChallengeRoundGlobalInfo.Round = _1.Round;
		abyssChallengeRoundGlobalInfo.IsLoopReset = _1.IsLoopReset;
		abyssChallengeRoundGlobalInfo.FirstHalfConfId = _1.FirstHalfConfId;
		abyssChallengeRoundGlobalInfo.FirstBattlePoolId = _1.FirstBattlePoolId;
		abyssChallengeRoundGlobalInfo.FirstRandomEffectIds.AddRange(_1.FirstRandomEffectIds);
		abyssChallengeRoundGlobalInfo.SecondHalfConfId = _1.SecondHalfConfId;
		abyssChallengeRoundGlobalInfo.SecondBattleSceneId = _1.SecondBattleSceneId;
		foreach (ProDictionary achievementRandomEffect in _1.AchievementRandomEffects)
		{
			abyssChallengeRoundGlobalInfo.AchievementRandomEffects.set_Item(achievementRandomEffect.Key, achievementRandomEffect.Value);
		}
		foreach (ProDictionary firstHalfRandomEffect in _1.FirstHalfRandomEffects)
		{
			abyssChallengeRoundGlobalInfo.FirstHalfRandomEffects.set_Item(firstHalfRandomEffect.Key, firstHalfRandomEffect.Value);
		}
		foreach (ProAbyssChallengePosEffectInfo secondPosEffect in _1.SecondPosEffects)
		{
			AbyssChallengePosEffectInfo item = new AbyssChallengePosEffectInfo
			{
				Sign = (ActorSign)secondPosEffect.Sign,
				Career = (CareerType)secondPosEffect.Career
			};
			abyssChallengeRoundGlobalInfo.SecondPosEffects.Add(item);
		}
		abyssChallengeRoundGlobalInfo.StartTime = new DateTime(_1.StartTime);
		abyssChallengeRoundGlobalInfo.EndTime = new DateTime(_1.EndTime);
		abyssChallengeRoundGlobalInfo.RankTypeP1 = _1.RankTypeP1;
		return abyssChallengeRoundGlobalInfo;
	}

	public static ProAbyssChallengeRoundGlobalInfo _0024xvb(AbyssChallengeRoundGlobalInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProAbyssChallengeRoundGlobalInfo proAbyssChallengeRoundGlobalInfo = new ProAbyssChallengeRoundGlobalInfo();
		proAbyssChallengeRoundGlobalInfo.Round = _1.Round;
		proAbyssChallengeRoundGlobalInfo.IsLoopReset = _1.IsLoopReset;
		proAbyssChallengeRoundGlobalInfo.FirstHalfConfId = _1.FirstHalfConfId;
		proAbyssChallengeRoundGlobalInfo.FirstBattlePoolId = _1.FirstBattlePoolId;
		proAbyssChallengeRoundGlobalInfo.FirstRandomEffectIds.AddRange(_1.FirstRandomEffectIds);
		proAbyssChallengeRoundGlobalInfo.SecondHalfConfId = _1.SecondHalfConfId;
		proAbyssChallengeRoundGlobalInfo.SecondBattleSceneId = _1.SecondBattleSceneId;
		foreach (KeyValuePair<int, int> achievementRandomEffect in _1.AchievementRandomEffects)
		{
			ProDictionary item = new ProDictionary
			{
				Key = achievementRandomEffect.Key,
				Value = achievementRandomEffect.Value
			};
			proAbyssChallengeRoundGlobalInfo.AchievementRandomEffects.Add(item);
		}
		foreach (KeyValuePair<int, int> firstHalfRandomEffect in _1.FirstHalfRandomEffects)
		{
			ProDictionary item2 = new ProDictionary
			{
				Key = firstHalfRandomEffect.Key,
				Value = firstHalfRandomEffect.Value
			};
			proAbyssChallengeRoundGlobalInfo.FirstHalfRandomEffects.Add(item2);
		}
		foreach (AbyssChallengePosEffectInfo secondPosEffect in _1.SecondPosEffects)
		{
			ProAbyssChallengePosEffectInfo item3 = new ProAbyssChallengePosEffectInfo
			{
				Sign = (int)secondPosEffect.Sign,
				Career = (int)secondPosEffect.Career
			};
			proAbyssChallengeRoundGlobalInfo.SecondPosEffects.Add(item3);
		}
		proAbyssChallengeRoundGlobalInfo.StartTime = _1.StartTime.Ticks;
		proAbyssChallengeRoundGlobalInfo.EndTime = _1.EndTime.Ticks;
		proAbyssChallengeRoundGlobalInfo.RankTypeP1 = _1.RankTypeP1;
		return proAbyssChallengeRoundGlobalInfo;
	}

	public static AbyssChallengeRoundInfo _0024Xvb(ProAbyssChallengeCurRoundInfo _1)
	{
		if (_1 == null || _1.BaseInfo == null)
		{
			return null;
		}
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = new AbyssChallengeRoundInfo();
		abyssChallengeRoundInfo.Round = _1.BaseInfo.Round;
		abyssChallengeRoundInfo.FirstHalfConfId = _1.BaseInfo.FirstHalfConfId;
		abyssChallengeRoundInfo.FirstBattlePoolId = _1.BaseInfo.FirstBattlePoolId;
		abyssChallengeRoundInfo.FirstRandomEffectIds.AddRange(_1.BaseInfo.FirstRandomEffectIds);
		abyssChallengeRoundInfo.SecondHalfConfId = _1.BaseInfo.SecondHalfConfId;
		abyssChallengeRoundInfo.SecondBattleSceneId = _1.BaseInfo.SecondBattleSceneId;
		foreach (ProDictionary achievementRandomEffect in _1.BaseInfo.AchievementRandomEffects)
		{
			abyssChallengeRoundInfo.AchievementRandomEffects.set_Item(achievementRandomEffect.Key, achievementRandomEffect.Value);
		}
		foreach (ProDictionary firstHalfRandomEffect in _1.BaseInfo.FirstHalfRandomEffects)
		{
			abyssChallengeRoundInfo.FirstHalfRandomEffects.set_Item(firstHalfRandomEffect.Key, firstHalfRandomEffect.Value);
		}
		foreach (ProAbyssChallengePosEffectInfo secondPosEffect in _1.BaseInfo.SecondPosEffects)
		{
			AbyssChallengePosEffectInfo item = new AbyssChallengePosEffectInfo
			{
				Sign = (ActorSign)secondPosEffect.Sign,
				Career = (CareerType)secondPosEffect.Career
			};
			abyssChallengeRoundInfo.SecondPosEffects.Add(item);
		}
		abyssChallengeRoundInfo.StartTime = new DateTime(_1.BaseInfo.StartTime);
		abyssChallengeRoundInfo.EndTime = new DateTime(_1.BaseInfo.EndTime);
		abyssChallengeRoundInfo.RankTypeP1 = _1.BaseInfo.RankTypeP1;
		abyssChallengeRoundInfo.FirstHalfPass = _1.FirstHalfPass;
		abyssChallengeRoundInfo.FirstHalfRewardGet = _1.FirstHalfRewardGet;
		foreach (ProCharSimpleInfo firstHalfCharSimpleInfo in _1.FirstHalfCharSimpleInfos)
		{
			CharSimpleInfo item2 = _0024iXb(firstHalfCharSimpleInfo);
			abyssChallengeRoundInfo.FirstHalfCharSimpleInfos.Add(item2);
		}
		abyssChallengeRoundInfo.FirstHalfAchievementIds.AddRange(_1.FirstHalfAchievementIds);
		abyssChallengeRoundInfo.SecondTopDamage = _1.SecondTopDamage;
		abyssChallengeRoundInfo.SecondFormationCharIds.AddRange(_1.SecondFormationCharIds);
		abyssChallengeRoundInfo.SecondCompetedInfo = _0024Yvb(_1.SecondCompetedInfo);
		abyssChallengeRoundInfo.WeekSweepTimes = _1.WeekSweepTimes;
		abyssChallengeRoundInfo.TotalSweepTimes = _1.TotalSweepTimes;
		abyssChallengeRoundInfo.SweepRewardNum = _1.SweepRewardNum;
		abyssChallengeRoundInfo.NextWeeklyRefreshTime = new DateTime(_1.NextWeeklyRefreshTime);
		return abyssChallengeRoundInfo;
	}

	public static ProAbyssChallengeCurRoundInfo _0024yvb(AbyssChallengeRoundInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProAbyssChallengeCurRoundInfo proAbyssChallengeCurRoundInfo = new ProAbyssChallengeCurRoundInfo();
		proAbyssChallengeCurRoundInfo.BaseInfo = _0024xvb(_1);
		proAbyssChallengeCurRoundInfo.FirstHalfPass = _1.FirstHalfPass;
		proAbyssChallengeCurRoundInfo.FirstHalfRewardGet = _1.FirstHalfRewardGet;
		foreach (CharSimpleInfo firstHalfCharSimpleInfo in _1.FirstHalfCharSimpleInfos)
		{
			ProCharSimpleInfo item = _0024IXb(firstHalfCharSimpleInfo);
			proAbyssChallengeCurRoundInfo.FirstHalfCharSimpleInfos.Add(item);
		}
		proAbyssChallengeCurRoundInfo.FirstHalfAchievementIds.AddRange(_1.FirstHalfAchievementIds);
		proAbyssChallengeCurRoundInfo.SecondTopDamage = _1.SecondTopDamage;
		proAbyssChallengeCurRoundInfo.SecondFormationCharIds.AddRange(_1.SecondFormationCharIds);
		proAbyssChallengeCurRoundInfo.SecondCompetedInfo = _0024zvb(_1.SecondCompetedInfo);
		proAbyssChallengeCurRoundInfo.WeekSweepTimes = _1.WeekSweepTimes;
		proAbyssChallengeCurRoundInfo.TotalSweepTimes = _1.TotalSweepTimes;
		proAbyssChallengeCurRoundInfo.SweepRewardNum = _1.SweepRewardNum;
		proAbyssChallengeCurRoundInfo.NextWeeklyRefreshTime = _1.NextWeeklyRefreshTime.Ticks;
		return proAbyssChallengeCurRoundInfo;
	}

	public static AbysslChallengeNewHardCompletedInfo _0024Yvb(ProAbysslChallengeNewHardCompletedInfo _1)
	{
		AbysslChallengeNewHardCompletedInfo abysslChallengeNewHardCompletedInfo = new AbysslChallengeNewHardCompletedInfo();
		foreach (ProCharSimpleInfo charSimpleInfo in _1.CharSimpleInfos)
		{
			abysslChallengeNewHardCompletedInfo.CharSimpleInfos.Add(_0024iXb(charSimpleInfo));
		}
		foreach (ProPlayerTeamBattleFormationReInforceItem reInforceSkill in _1.ReInforceSkills)
		{
			abysslChallengeNewHardCompletedInfo.ReInforceSkills.Add(_0024Mwb(reInforceSkill));
		}
		return abysslChallengeNewHardCompletedInfo;
	}

	public static ProAbysslChallengeNewHardCompletedInfo _0024zvb(AbysslChallengeNewHardCompletedInfo _1)
	{
		ProAbysslChallengeNewHardCompletedInfo proAbysslChallengeNewHardCompletedInfo = new ProAbysslChallengeNewHardCompletedInfo();
		foreach (CharSimpleInfo charSimpleInfo in _1.CharSimpleInfos)
		{
			proAbysslChallengeNewHardCompletedInfo.CharSimpleInfos.Add(_0024IXb(charSimpleInfo));
		}
		foreach (PlayerTeamBattleFormationInfo.ReInforceItem reInforceSkill in _1.ReInforceSkills)
		{
			proAbysslChallengeNewHardCompletedInfo.ReInforceSkills.Add(_0024nwb(reInforceSkill));
		}
		return proAbysslChallengeNewHardCompletedInfo;
	}

	public static ActivityCampUnitInfo _0024Zvb(ProActivityCampInfo _1)
	{
		return new ActivityCampUnitInfo(_1.Id)
		{
			Exp = _1.Exp,
			Level = _1.Level,
			LastLevelRank = _1.LastLevelRank
		};
	}

	public static ProActivityCampInfo _0024aVb(ActivityCampUnitInfo _1)
	{
		return new ProActivityCampInfo
		{
			Id = _1.Id,
			Level = _1.Level,
			Exp = _1.Exp,
			LastLevelRank = _1.LastLevelRank
		};
	}

	public static ActivityOperationInCampInfo _0024AVb(ProActivityOperationInfo _1)
	{
		return new ActivityOperationInCampInfo(_1.OperationId)
		{
			CharInCampId = _1.CharInCampId,
			SelectIndex = (sbyte)_1.SelectIndex
		};
	}

	public static ProActivityOperationInfo _0024bVb(ActivityOperationInCampInfo _1)
	{
		return new ProActivityOperationInfo
		{
			OperationId = _1.Id,
			CharInCampId = _1.CharInCampId,
			SelectIndex = _1.SelectIndex
		};
	}

	public static ArenaPlayerInfo _0024BVb(ProArenaPlayerInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ArenaPlayerInfo arenaPlayerInfo = new ArenaPlayerInfo();
		arenaPlayerInfo.IsInitialized = _1.IsInitialized;
		arenaPlayerInfo.IsFirstRobotCompleted = _1.IsFirstRobotCompleted;
		arenaPlayerInfo.Season = _1.Season;
		arenaPlayerInfo.IsRoundRobin = _1.IsRoundRobin;
		arenaPlayerInfo.Round = _1.Round;
		arenaPlayerInfo.Level = _1.Level;
		arenaPlayerInfo.RewardReceivedLevel.AddRange(_1.RewardReceivedLevel);
		arenaPlayerInfo.Exp = _1.Exp;
		arenaPlayerInfo.BetCoin = _1.BetCoin;
		arenaPlayerInfo.OwnBattleMapIds.AddRange(_1.OwnBattleIds);
		arenaPlayerInfo.LevelId = _1.ArenaLevelId;
		arenaPlayerInfo.Points = (ushort)_1.ArenaPoints;
		arenaPlayerInfo.VictoryPoints = _1.VictoryPoints;
		arenaPlayerInfo.ReceivedVictoryPointsRewardIndexes.AddRange(_1.ReceivedVictoryPointsRewardIndexs);
		arenaPlayerInfo.ConsecutiveVictoryTimes = _1.ConsecutiveVictoryTimes;
		arenaPlayerInfo.ThisWeekTotalBattleTimes = _1.ThisWeekTotalBattleTimes;
		arenaPlayerInfo.ThisWeekVictoryTimes = _1.ThisWeekVictoryTimes;
		arenaPlayerInfo.NextFlushOpponentTime = new DateTime(_1.NextFlushOpponentTime);
		arenaPlayerInfo.TodaySweepCount = _1.TodaySweepCount;
		arenaPlayerInfo.TicketCount = _1.ArenaTicketCount;
		arenaPlayerInfo.ManualFlushOpponentTimes = _1.ManualFlushOpponentTimes;
		arenaPlayerInfo.BoughtTicketTimes = _1.BoughtTicketTimes;
		arenaPlayerInfo.CurDefensiveBattleMapId = _1.CurDefensiveBattleMapId;
		arenaPlayerInfo.DefendAchievementReceivedIds.AddRange(_1.DefendAchievementReceivedIds);
		arenaPlayerInfo.NextLevelRewardBattleMapIds.AddRange(_1.NextLevelRewardBattleMapIds);
		arenaPlayerInfo.SharedBattleRecordTimes = _1.SharedBattleRecordTimes;
		arenaPlayerInfo.DefendExp = _1.DefendExp;
		arenaPlayerInfo.MineRank = _1.MineRank;
		foreach (ProArenaCharActionInfo attackActionInfo in _1.AttackActionInfos)
		{
			arenaPlayerInfo.AttackCharActionInfos.Add(_0024DVb(attackActionInfo));
		}
		arenaPlayerInfo.CompletedAchievementIds.AddRange(_1.CompletedAchievementIds);
		foreach (ProDictionary defendAchievementId2SuccessTime in _1.DefendAchievementId2SuccessTimes)
		{
			arenaPlayerInfo.DefendMapId2SuccessTimes.set_Item(defendAchievementId2SuccessTime.Key, defendAchievementId2SuccessTime.Value);
		}
		foreach (ProArenaDefensiveInfo defensiveInfo in _1.DefensiveInfos)
		{
			arenaPlayerInfo.BattleMap2Defensive.set_Item(defensiveInfo.ArenaBattleId, _0024CVb(defensiveInfo));
		}
		foreach (ProArenaPlayerSimpleInfo opponent in _1.Opponents)
		{
			arenaPlayerInfo.Opponents.Add(_0024gVb(opponent));
		}
		return arenaPlayerInfo;
	}

	public static ProArenaPlayerInfo _0024cVb(ArenaPlayerInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProArenaPlayerInfo proArenaPlayerInfo = new ProArenaPlayerInfo();
		proArenaPlayerInfo.IsInitialized = _1.IsInitialized;
		proArenaPlayerInfo.IsFirstRobotCompleted = _1.IsFirstRobotCompleted;
		proArenaPlayerInfo.Season = _1.Season;
		proArenaPlayerInfo.IsRoundRobin = _1.IsRoundRobin;
		proArenaPlayerInfo.Round = _1.Round;
		proArenaPlayerInfo.Level = _1.Level;
		proArenaPlayerInfo.RewardReceivedLevel.AddRange(_1.RewardReceivedLevel);
		proArenaPlayerInfo.Exp = _1.Exp;
		proArenaPlayerInfo.BetCoin = _1.BetCoin;
		proArenaPlayerInfo.OwnBattleIds.AddRange(_1.OwnBattleMapIds);
		proArenaPlayerInfo.ArenaLevelId = _1.LevelId;
		proArenaPlayerInfo.ArenaPoints = _1.Points;
		proArenaPlayerInfo.VictoryPoints = _1.VictoryPoints;
		proArenaPlayerInfo.ReceivedVictoryPointsRewardIndexs.AddRange(_1.ReceivedVictoryPointsRewardIndexes);
		proArenaPlayerInfo.ConsecutiveVictoryTimes = _1.ConsecutiveVictoryTimes;
		proArenaPlayerInfo.ThisWeekTotalBattleTimes = _1.ThisWeekTotalBattleTimes;
		proArenaPlayerInfo.ThisWeekVictoryTimes = _1.ThisWeekVictoryTimes;
		proArenaPlayerInfo.NextFlushOpponentTime = _1.NextFlushOpponentTime.Ticks;
		proArenaPlayerInfo.TodaySweepCount = _1.TodaySweepCount;
		proArenaPlayerInfo.ArenaTicketCount = _1.TicketCount;
		proArenaPlayerInfo.ManualFlushOpponentTimes = _1.ManualFlushOpponentTimes;
		proArenaPlayerInfo.BoughtTicketTimes = _1.BoughtTicketTimes;
		proArenaPlayerInfo.CurDefensiveBattleMapId = _1.CurDefensiveBattleMapId;
		proArenaPlayerInfo.DefendAchievementReceivedIds.AddRange(_1.DefendAchievementReceivedIds);
		proArenaPlayerInfo.NextLevelRewardBattleMapIds.AddRange(_1.NextLevelRewardBattleMapIds);
		proArenaPlayerInfo.SharedBattleRecordTimes = _1.SharedBattleRecordTimes;
		proArenaPlayerInfo.DefendExp = _1.DefendExp;
		proArenaPlayerInfo.MineRank = _1.MineRank;
		foreach (ArenaPlayerCharActionInfo attackCharActionInfo in _1.AttackCharActionInfos)
		{
			proArenaPlayerInfo.AttackActionInfos.Add(_0024eVb(attackCharActionInfo));
		}
		proArenaPlayerInfo.CompletedAchievementIds.AddRange(proArenaPlayerInfo.CompletedAchievementIds);
		foreach (KeyValuePair<int, int> defendMapId2SuccessTime in _1.DefendMapId2SuccessTimes)
		{
			ProDictionary item = new ProDictionary
			{
				Key = defendMapId2SuccessTime.Key,
				Value = defendMapId2SuccessTime.Value
			};
			proArenaPlayerInfo.DefendAchievementId2SuccessTimes.Add(item);
		}
		foreach (ArenaPlayerSimpleInfo opponent in _1.Opponents)
		{
			proArenaPlayerInfo.Opponents.Add(_0024FVb(opponent));
		}
		foreach (KeyValuePair<int, ArenaDefensiveInfo> item2 in _1.BattleMap2Defensive)
		{
			proArenaPlayerInfo.DefensiveInfos.Add(_0024dVb(item2.Value));
		}
		return proArenaPlayerInfo;
	}

	public static ArenaDefensiveInfo _0024CVb(ProArenaDefensiveInfo _1)
	{
		ArenaDefensiveInfo arenaDefensiveInfo = new ArenaDefensiveInfo();
		arenaDefensiveInfo.ArenaBattleId = _1.ArenaBattleId;
		arenaDefensiveInfo.BattleAssistId = _1.BattleAssistId;
		foreach (ProArenaCharActionInfo defenderCharactere in _1.DefenderCharacteres)
		{
			arenaDefensiveInfo.CharActionInfos.Add(_0024DVb(defenderCharactere));
		}
		return arenaDefensiveInfo;
	}

	public static ProArenaDefensiveInfo _0024dVb(ArenaDefensiveInfo _1)
	{
		ProArenaDefensiveInfo proArenaDefensiveInfo = new ProArenaDefensiveInfo();
		proArenaDefensiveInfo.ArenaBattleId = _1.ArenaBattleId;
		proArenaDefensiveInfo.BattleAssistId = _1.BattleAssistId;
		foreach (ArenaPlayerCharActionInfo charActionInfo in _1.CharActionInfos)
		{
			proArenaDefensiveInfo.DefenderCharacteres.Add(_0024eVb(charActionInfo));
		}
		return proArenaDefensiveInfo;
	}

	public static ArenaPlayerCharActionInfo _0024DVb(ProArenaCharActionInfo _1)
	{
		ArenaPlayerCharActionInfo arenaPlayerCharActionInfo = new ArenaPlayerCharActionInfo();
		arenaPlayerCharActionInfo.CharId = _1.CharId;
		arenaPlayerCharActionInfo.ActionPositionIndex = _1.ActionPositionIndex;
		arenaPlayerCharActionInfo.ActionValue = _1.ActionValue;
		arenaPlayerCharActionInfo.SelectActiveSkills.AddRange(_1.SelectActiveSkills);
		arenaPlayerCharActionInfo.SelectPassiveSkills.AddRange(_1.SelectPassiveSkills);
		return arenaPlayerCharActionInfo;
	}

	public static ProArenaCharActionInfo _0024eVb(ArenaPlayerCharActionInfo _1)
	{
		ProArenaCharActionInfo proArenaCharActionInfo = new ProArenaCharActionInfo();
		proArenaCharActionInfo.CharId = _1.CharId;
		proArenaCharActionInfo.ActionPositionIndex = _1.ActionPositionIndex;
		proArenaCharActionInfo.ActionValue = _1.ActionValue;
		proArenaCharActionInfo.SelectActiveSkills.AddRange(_1.SelectActiveSkills);
		proArenaCharActionInfo.SelectPassiveSkills.AddRange(_1.SelectPassiveSkills);
		return proArenaCharActionInfo;
	}

	public static ArenaBattleInfo _0024EVb(ProArenaBattleInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ArenaBattleInfo arenaBattleInfo = new ArenaBattleInfo();
		arenaBattleInfo.ExpiredTime = new DateTime(_1.BattleExpiredTime);
		arenaBattleInfo.Difficulty = (ArenaOpponentDifficulty)_1.OpponentIndex;
		arenaBattleInfo.Snapshot.ArenaBattleId = _1.ArenaBattleId;
		arenaBattleInfo.Snapshot.BattleAssistId = _1.BattleAssistId;
		arenaBattleInfo.Snapshot.PlayerInfo = _0024gVb(_1.OpponentInfo);
		arenaBattleInfo.IsAutoBattle = _1.IsAutoBattle;
		arenaBattleInfo.Status = (ArenaBattleReportStatus)_1.Status;
		foreach (ProPlayerTeamBattleFormationMember member in _1.Members)
		{
			arenaBattleInfo.Snapshot.Members.Add(_0024iwb(member));
		}
		return arenaBattleInfo;
	}

	public static ProArenaBattleInfo _0024fVb(ArenaBattleInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProArenaBattleInfo proArenaBattleInfo = new ProArenaBattleInfo();
		proArenaBattleInfo.BattleExpiredTime = _1.ExpiredTime.Ticks;
		proArenaBattleInfo.OpponentIndex = (int)_1.Difficulty;
		proArenaBattleInfo.IsAutoBattle = _1.IsAutoBattle;
		proArenaBattleInfo.BattleAssistId = _1.Snapshot.BattleAssistId;
		proArenaBattleInfo.ArenaBattleId = _1.Snapshot.ArenaBattleId;
		proArenaBattleInfo.Status = (int)_1.Status;
		proArenaBattleInfo.OpponentInfo = _0024FVb(_1.Snapshot.PlayerInfo);
		foreach (PlayerTeamBattleFormationInfo.Item member in _1.Snapshot.Members)
		{
			proArenaBattleInfo.Members.Add(_0024jwb(member));
		}
		return proArenaBattleInfo;
	}

	public static ProArenaPlayerSimpleInfo _0024FVb(ArenaPlayerSimpleInfo _1)
	{
		ProArenaPlayerSimpleInfo proArenaPlayerSimpleInfo = new ProArenaPlayerSimpleInfo();
		proArenaPlayerSimpleInfo.SimpeInfo = new ProPlayerSimplestInfo();
		proArenaPlayerSimpleInfo.SimpeInfo.PlayerName = _1.Name;
		proArenaPlayerSimpleInfo.SimpeInfo.PlayerLevel = _1.Level;
		proArenaPlayerSimpleInfo.SimpeInfo.UserId = _1.UserId;
		proArenaPlayerSimpleInfo.SimpeInfo.HeadIcon = _1.HeadIcon;
		proArenaPlayerSimpleInfo.SimpeInfo.EquipTitleId = _1.EquipTitle;
		proArenaPlayerSimpleInfo.SimpeInfo.BattleShowIcon = _1.BattleShowIcon;
		proArenaPlayerSimpleInfo.ArenaPoints = _1.ArenaPoints;
		proArenaPlayerSimpleInfo.DefensiveBattlePower = _1.DefensiveBattlePower;
		return proArenaPlayerSimpleInfo;
	}

	public static ArenaPlayerSimpleInfo _0024gVb(ProArenaPlayerSimpleInfo _1)
	{
		return new ArenaPlayerSimpleInfo
		{
			Name = _1.SimpeInfo.PlayerName,
			Level = _1.SimpeInfo.PlayerLevel,
			UserId = _1.SimpeInfo.UserId,
			HeadIcon = _1.SimpeInfo.HeadIcon,
			BattleShowIcon = _1.SimpeInfo.BattleShowIcon,
			EquipTitle = _1.SimpeInfo.EquipTitleId,
			ArenaPoints = (ushort)_1.ArenaPoints,
			DefensiveBattlePower = _1.DefensiveBattlePower
		};
	}

	public static ProArenaTopRankPlayer _0024GVb(ArenaTopRankPlayer _1)
	{
		ProArenaTopRankPlayer proArenaTopRankPlayer = new ProArenaTopRankPlayer();
		proArenaTopRankPlayer.SimpeInfo = new ProPlayerSimplestInfo();
		proArenaTopRankPlayer.SimpeInfo.PlayerName = _1.Name;
		proArenaTopRankPlayer.SimpeInfo.HeadIcon = _1.HeadIcon;
		proArenaTopRankPlayer.SimpeInfo.PlayerLevel = _1.Level;
		proArenaTopRankPlayer.SimpeInfo.BattleShowIcon = _1.BattleShowIcon;
		proArenaTopRankPlayer.ArenaLevel = _1.LevelId;
		proArenaTopRankPlayer.ArenaPoints = _1.ArenaPoints;
		return proArenaTopRankPlayer;
	}

	public static ArenaTopRankPlayer _0024hVb(ProArenaTopRankPlayer _1)
	{
		return new ArenaTopRankPlayer
		{
			Name = _1.SimpeInfo.PlayerName,
			HeadIcon = _1.SimpeInfo.HeadIcon,
			Level = _1.SimpeInfo.PlayerLevel,
			LevelId = (byte)_1.ArenaLevel,
			ArenaPoints = (ushort)_1.ArenaPoints,
			BattleShowIcon = _1.SimpeInfo.BattleShowIcon
		};
	}

	public static ProArenaTopRankUserSummary _0024HVb(ArenaTopRankUserSummary _1)
	{
		return new ProArenaTopRankUserSummary
		{
			UserSummary = _0024IZb(_1.UserSummary),
			ArenaLevel = _1.LevelId,
			ArenaPoints = _1.ArenaPoints
		};
	}

	public static ArenaTopRankUserSummary _0024iVb(ProArenaTopRankUserSummary _1)
	{
		return new ArenaTopRankUserSummary
		{
			UserSummary = _0024jZb(_1.UserSummary),
			LevelId = (byte)_1.ArenaLevel,
			ArenaPoints = (ushort)_1.ArenaPoints
		};
	}

	public static ArenaBattleReportInfo _0024IVb(ProArenaBattleReportInfo _1)
	{
		return new ArenaBattleReportInfo
		{
			InstanceId = _1.InstanceId,
			IsFought = _1.IsFought,
			IsAutoBattle = _1.IsAutoBattle,
			ArenaBattleId = _1.ArenaBattleId,
			Status = (ArenaBattleReportStatus)_1.Status,
			Difficulty = (ArenaOpponentDifficulty)_1.Difficulty,
			CreateTime = _1.CreateTime,
			AttackerInfo = _0024kVb(_1.AttackerInfo),
			DefenderInfo = _0024kVb(_1.DefenderInfo),
			BattleReportVersion = _1.BattleReportVersion
		};
	}

	public static ProArenaBattleReportInfo _0024jVb(ArenaBattleReportInfo _1)
	{
		return new ProArenaBattleReportInfo
		{
			InstanceId = _1.InstanceId,
			IsFought = _1.IsFought,
			IsAutoBattle = _1.IsAutoBattle,
			ArenaBattleId = _1.ArenaBattleId,
			Status = (int)_1.Status,
			Difficulty = (int)_1.Difficulty,
			CreateTime = _1.CreateTime,
			AttackerInfo = _0024JVb(_1.AttackerInfo),
			DefenderInfo = _0024JVb(_1.DefenderInfo),
			BattleReportVersion = _1.BattleReportVersion
		};
	}

	public static ProArenaReportPlayerSimpleInfo _0024JVb(ArenaReportPlayerSimpleInfo _1)
	{
		ProArenaReportPlayerSimpleInfo proArenaReportPlayerSimpleInfo = new ProArenaReportPlayerSimpleInfo();
		proArenaReportPlayerSimpleInfo.SimpleInfo = new ProPlayerSimplestInfo();
		proArenaReportPlayerSimpleInfo.SimpleInfo.UserId = _1.UserId;
		proArenaReportPlayerSimpleInfo.SimpleInfo.PlayerName = _1.Name;
		proArenaReportPlayerSimpleInfo.SimpleInfo.HeadIcon = _1.HeadIcon;
		proArenaReportPlayerSimpleInfo.SimpleInfo.PlayerLevel = _1.Level;
		proArenaReportPlayerSimpleInfo.SimpleInfo.EquipTitleId = _1.EquipTitle;
		proArenaReportPlayerSimpleInfo.GotArenaPoints = _1.GotArenaPoints;
		proArenaReportPlayerSimpleInfo.SimpleInfo.BattleShowIcon = _1.BattleShowIcon;
		return proArenaReportPlayerSimpleInfo;
	}

	public static ArenaReportPlayerSimpleInfo _0024kVb(ProArenaReportPlayerSimpleInfo _1)
	{
		return new ArenaReportPlayerSimpleInfo
		{
			UserId = _1.SimpleInfo.UserId,
			Name = _1.SimpleInfo.PlayerName,
			HeadIcon = _1.SimpleInfo.HeadIcon,
			Level = _1.SimpleInfo.PlayerLevel,
			EquipTitle = _1.SimpleInfo.EquipTitleId,
			GotArenaPoints = _1.GotArenaPoints,
			BattleShowIcon = _1.SimpleInfo.BattleShowIcon
		};
	}

	public static ProArenaHistoryInfo _0024KVb(ArenaSeasonHistoryInfo _1)
	{
		return new ProArenaHistoryInfo
		{
			SeasonId = _1.SeasonId,
			Round = _1.Round,
			LevelId = _1.LevelId,
			ArenaPoints = _1.ArenaPoints
		};
	}

	public static ArenaSeasonHistoryInfo _0024lVb(ProArenaHistoryInfo _1)
	{
		return new ArenaSeasonHistoryInfo
		{
			SeasonId = _1.SeasonId,
			Round = _1.Round,
			LevelId = _1.LevelId,
			ArenaPoints = (ushort)_1.ArenaPoints
		};
	}

	public static BackFlowHeadlinesInfo _0024LVb(ProBackFlowHeadlinesInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BackFlowHeadlinesInfo backFlowHeadlinesInfo = new BackFlowHeadlinesInfo();
		backFlowHeadlinesInfo.ActivityId = _1.ActivityId;
		backFlowHeadlinesInfo.ItemIds.AddRange(_1.ItemIds);
		backFlowHeadlinesInfo.ReceivedRewardItemIds.AddRange(_1.ReceivedRewardItemIds);
		return backFlowHeadlinesInfo;
	}

	public static ProBackFlowHeadlinesInfo _0024mVb(BackFlowHeadlinesInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProBackFlowHeadlinesInfo proBackFlowHeadlinesInfo = new ProBackFlowHeadlinesInfo();
		proBackFlowHeadlinesInfo.ActivityId = _1.ActivityId;
		proBackFlowHeadlinesInfo.ItemIds.AddRange(_1.ItemIds);
		proBackFlowHeadlinesInfo.ReceivedRewardItemIds.AddRange(_1.ReceivedRewardItemIds);
		return proBackFlowHeadlinesInfo;
	}

	public static BagItem _0024MVb(ProBagItemInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ItemType itemType = (ItemType)_1.ItemType;
		BagItem bagItem;
		switch (itemType)
		{
		case ItemType.ItemType_Soul:
		{
			if (_1.SoulInfo == null)
			{
				DebugUtility._0024Pdb("proInfo.SoulInfo null id:" + _1.ID);
				return new BagItem((ItemType)_1.ItemType, _1.ID, _1.Count);
			}
			SoulItemInfo soulItemInfo = new SoulItemInfo(itemType, _1.ID, _1.SoulInfo.InstanceId);
			soulItemInfo.Level = _1.SoulInfo.Level;
			soulItemInfo.Exp = _1.SoulInfo.Exp;
			soulItemInfo.PreDiscard = _1.SoulInfo.PreDiscard;
			soulItemInfo.Label = _1.SoulInfo.Label;
			soulItemInfo.m_redefineLockPropertyId = _1.SoulInfo.RedefineLockPropertyId;
			foreach (ProPropertyInfo advanceProperty in _1.SoulInfo.AdvanceProperties)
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
			bagItem = new InstanceBagItem((ItemType)_1.ItemType, _1.ID, _1.InstanceInfo.InstanceId);
			break;
		case ItemType.ItemType_HuanShouCrystal:
			if (_1.SBSectHuanShouCrystalInfo == null)
			{
				DebugUtility._0024Pdb("proInfo.SBSectHuanShouCrystalInfo null id:" + _1.ID);
				return new BagItem((ItemType)_1.ItemType, _1.ID, _1.Count);
			}
			bagItem = new SBSectHuanShouCrystalItemInfo(itemType, _1.ID, _1.SBSectHuanShouCrystalInfo.InstanceId)
			{
				InstanceInfo = _0024jeB(_1.SBSectHuanShouCrystalInfo.InstanceInfo)
			};
			break;
		default:
			bagItem = new BagItem((ItemType)_1.ItemType, _1.ID, _1.Count);
			break;
		}
		bagItem.IsLocked = _1.IsLocked;
		return bagItem;
	}

	public static ProBagItemInfo _0024nVb(BagItem _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProBagItemInfo proBagItemInfo = new ProBagItemInfo();
		switch (_1.m_type)
		{
		case ItemType.ItemType_Soul:
		{
			SoulItemInfo soulItemInfo = _1 as SoulItemInfo;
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
			proBagItemInfo.InstanceInfo.InstanceId = _1.InstanceId;
			break;
		case ItemType.ItemType_HuanShouCrystal:
		{
			SBSectHuanShouCrystalItemInfo sBSectHuanShouCrystalItemInfo = _1 as SBSectHuanShouCrystalItemInfo;
			proBagItemInfo.SBSectHuanShouCrystalInfo = new ProSBSectHuanShouCrystalItemInfo();
			proBagItemInfo.SBSectHuanShouCrystalInfo.InstanceId = _1.InstanceId;
			proBagItemInfo.SBSectHuanShouCrystalInfo.InstanceInfo = _0024JeB(sBSectHuanShouCrystalItemInfo.InstanceInfo);
			break;
		}
		}
		proBagItemInfo.ItemType = (int)_1.m_type;
		proBagItemInfo.ID = _1.m_itemId;
		proBagItemInfo.Count = _1.m_count;
		proBagItemInfo.IsLocked = _1.IsLocked;
		return proBagItemInfo;
	}

	public static List<BagItem> _0024NVb(IEnumerable<ProBagItemInfo> _1)
	{
		List<BagItem> list = new List<BagItem>();
		foreach (ProBagItemInfo item in _1)
		{
			list.Add(_0024MVb(item));
		}
		return list;
	}

	public static List<ProBagItemInfo> _0024oVb(IEnumerable<BagItem> _1)
	{
		List<ProBagItemInfo> list = new List<ProBagItemInfo>();
		foreach (BagItem item in _1)
		{
			list.Add(_0024nVb(item));
		}
		return list;
	}

	public static ProItemInfo _0024OVb(ItemInfo _1)
	{
		return new ProItemInfo
		{
			ItemType = (int)_1.ItemType,
			ID = _1.ItemId,
			Count = _1.Count
		};
	}

	public static List<ProItemInfo> _0024pVb(IEnumerable<ItemInfo> _1)
	{
		List<ProItemInfo> list = new List<ProItemInfo>();
		foreach (ItemInfo item in _1)
		{
			list.Add(_0024OVb(item));
		}
		return list;
	}

	public static ItemInfo _0024PVb(ProItemInfo _1)
	{
		return new ItemInfo
		{
			ItemType = (ItemType)_1.ItemType,
			ItemId = _1.ID,
			Count = _1.Count
		};
	}

	public static List<ItemInfo> _0024qVb(IEnumerable<ProItemInfo> _1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (ProItemInfo item in _1)
		{
			list.Add(_0024PVb(item));
		}
		return list;
	}

	public static ProBaoQingTianQuestionInfo _0024QVb(BaoQingTianQuestionInfo _1)
	{
		return new ProBaoQingTianQuestionInfo
		{
			Id = _1.Id,
			IsCompleted = _1.IsCompleted
		};
	}

	public static BaoQingTianQuestionInfo _0024rVb(ProBaoQingTianQuestionInfo _1)
	{
		return new BaoQingTianQuestionInfo
		{
			Id = _1.Id,
			IsCompleted = _1.IsCompleted
		};
	}

	public static ProBaoQingTianCaseInfo _0024RVb(BaoQingTianCaseInfo _1)
	{
		ProBaoQingTianCaseInfo proBaoQingTianCaseInfo = new ProBaoQingTianCaseInfo();
		proBaoQingTianCaseInfo.Id = _1.Id;
		proBaoQingTianCaseInfo.CaseDescriptIds.AddRange(_1.CaseDescriptIds);
		proBaoQingTianCaseInfo.NoteIds.AddRange(_1.NoteIds);
		proBaoQingTianCaseInfo.QuestionClueIds.AddRange(_1.QuestionClueIds);
		foreach (BaoQingTianQuestionInfo questionInfo in _1.QuestionInfos)
		{
			proBaoQingTianCaseInfo.QuestionInfos.Add(_0024QVb(questionInfo));
		}
		proBaoQingTianCaseInfo.IsCompletedCourtBattle = _1.IsCompletedCourtBattle;
		return proBaoQingTianCaseInfo;
	}

	public static BaoQingTianCaseInfo _0024sVb(ProBaoQingTianCaseInfo _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = new BaoQingTianCaseInfo();
		baoQingTianCaseInfo.Id = _1.Id;
		baoQingTianCaseInfo.CaseDescriptIds.AddRange(_1.CaseDescriptIds);
		baoQingTianCaseInfo.NoteIds.AddRange(_1.NoteIds);
		baoQingTianCaseInfo.QuestionClueIds.AddRange(_1.QuestionClueIds);
		foreach (ProBaoQingTianQuestionInfo questionInfo in _1.QuestionInfos)
		{
			baoQingTianCaseInfo.QuestionInfos.Add(_0024rVb(questionInfo));
		}
		baoQingTianCaseInfo.IsCompletedCourtBattle = _1.IsCompletedCourtBattle;
		return baoQingTianCaseInfo;
	}

	public static IEnumerable<IBattleCommand> _0024SVb(IEnumerable<ProBattleCommand> _1)
	{
		List<IBattleCommand> list = new List<IBattleCommand>(_1.Count());
		foreach (ProBattleCommand item in _1)
		{
			list.Add(_0024TVb(item));
		}
		return list;
	}

	public static ProBattleCommand _0024tVb(IBattleCommand _1)
	{
		return new ProBattleCommand
		{
			StepNum = _1._0024odd(),
			rawBattleCommand = _0024uVb(_1._0024Ndd())
		};
	}

	public static IBattleCommand _0024TVb(ProBattleCommand _1)
	{
		return new BattleCommand(_0024UVb(_1.rawBattleCommand), _1.StepNum);
	}

	public static ProRawBattleCommand _0024uVb(IRawBattleCommand _1)
	{
		ProRawBattleCommand proRawBattleCommand = new ProRawBattleCommand();
		proRawBattleCommand.CommandId = (int)_1._0024ndd();
		switch (_1._0024ndd())
		{
		case BattleCommandType.SetPlayerActorInFormation:
		{
			RawBattleCommandSetPlayerActorInFormation rawBattleCommandSetPlayerActorInFormation = _1 as RawBattleCommandSetPlayerActorInFormation;
			ProRawBattleCommandSetActorInFormation proRawBattleCommandSetActorInFormation = new ProRawBattleCommandSetActorInFormation();
			proRawBattleCommandSetActorInFormation.ControllerId = (int)rawBattleCommandSetPlayerActorInFormation._0024Mdd();
			proRawBattleCommandSetActorInFormation.CharInstanceInfo = _0024Owb(rawBattleCommandSetPlayerActorInFormation.CharInstanceInfo);
			proRawBattleCommandSetActorInFormation.Location = _0024Ewb(rawBattleCommandSetPlayerActorInFormation.Location);
			proRawBattleCommand.CommandBody = proRawBattleCommandSetActorInFormation.ToByteArray();
			break;
		}
		case BattleCommandType.RemovePlayerActorInFormation:
		{
			RawBattleCommandRemovePlayerActorInFormation rawBattleCommandRemovePlayerActorInFormation = _1 as RawBattleCommandRemovePlayerActorInFormation;
			ProRawBattleCommandRemoveActorInFormation proRawBattleCommandRemoveActorInFormation = new ProRawBattleCommandRemoveActorInFormation();
			proRawBattleCommandRemoveActorInFormation.ControllerId = (int)rawBattleCommandRemovePlayerActorInFormation._0024Mdd();
			proRawBattleCommandRemoveActorInFormation.ActorId = rawBattleCommandRemovePlayerActorInFormation.ActorId;
			proRawBattleCommand.CommandBody = proRawBattleCommandRemoveActorInFormation.ToByteArray();
			break;
		}
		case BattleCommandType.MovePlayerActorInFormation:
		{
			RawBattleCommandMovePlayerActorInFormation rawBattleCommandMovePlayerActorInFormation = _1 as RawBattleCommandMovePlayerActorInFormation;
			ProRawBattleCommandMoveActorInFormation proRawBattleCommandMoveActorInFormation = new ProRawBattleCommandMoveActorInFormation();
			proRawBattleCommandMoveActorInFormation.ControllerId = (int)_1._0024Mdd();
			proRawBattleCommandMoveActorInFormation.ActorId = rawBattleCommandMovePlayerActorInFormation.ActorId;
			proRawBattleCommandMoveActorInFormation.Location = _0024Ewb(rawBattleCommandMovePlayerActorInFormation.Location);
			proRawBattleCommand.CommandBody = proRawBattleCommandMoveActorInFormation.ToByteArray();
			break;
		}
		case BattleCommandType.FormationConfirm:
		{
			RawBattleCommandFormationConfirm rawBattleCommandFormationConfirm = _1 as RawBattleCommandFormationConfirm;
			ProRawBattleCommandFormationConfirm proRawBattleCommandFormationConfirm = new ProRawBattleCommandFormationConfirm();
			proRawBattleCommandFormationConfirm.ControllerId = (int)rawBattleCommandFormationConfirm._0024Mdd();
			proRawBattleCommandFormationConfirm.ExecuteTime = rawBattleCommandFormationConfirm.ExecuteTime;
			proRawBattleCommand.CommandBody = proRawBattleCommandFormationConfirm.ToByteArray();
			break;
		}
		case BattleCommandType.CancelFormationConfirm:
		{
			RawBattleCommandCancelFormationConfirm rawBattleCommandCancelFormationConfirm = _1 as RawBattleCommandCancelFormationConfirm;
			ProRawBattleCommandCancelFormationConfirm proRawBattleCommandCancelFormationConfirm = new ProRawBattleCommandCancelFormationConfirm();
			proRawBattleCommandCancelFormationConfirm.ControllerId = (int)rawBattleCommandCancelFormationConfirm._0024Mdd();
			proRawBattleCommand.CommandBody = proRawBattleCommandCancelFormationConfirm.ToByteArray();
			break;
		}
		case BattleCommandType.SelectSkill:
		{
			RawBattleCommandActorSelectSkill rawBattleCommandActorSelectSkill = _1 as RawBattleCommandActorSelectSkill;
			ProRawBattleCommandActorSelectSkill proRawBattleCommandActorSelectSkill = new ProRawBattleCommandActorSelectSkill();
			proRawBattleCommandActorSelectSkill.ControllerId = (int)rawBattleCommandActorSelectSkill._0024Mdd();
			proRawBattleCommandActorSelectSkill.ActorId = rawBattleCommandActorSelectSkill.ActorId;
			proRawBattleCommandActorSelectSkill.SkillType = (int)rawBattleCommandActorSelectSkill.SkillType;
			proRawBattleCommandActorSelectSkill.SkillId = rawBattleCommandActorSelectSkill.SkillId;
			proRawBattleCommandActorSelectSkill.IsSelect = rawBattleCommandActorSelectSkill.IsSelect;
			proRawBattleCommand.CommandBody = proRawBattleCommandActorSelectSkill.ToByteArray();
			break;
		}
		case BattleCommandType.CastSkill:
		{
			RawBattleCommandActorCastSkill rawBattleCommandActorCastSkill = _1 as RawBattleCommandActorCastSkill;
			ProRawBattleCommandCastSkill proRawBattleCommandCastSkill = new ProRawBattleCommandCastSkill();
			proRawBattleCommandCastSkill.ControllerId = (int)rawBattleCommandActorCastSkill._0024Mdd();
			proRawBattleCommandCastSkill.FightStep = rawBattleCommandActorCastSkill.FightStep;
			proRawBattleCommandCastSkill.ActorId = rawBattleCommandActorCastSkill.ActorId;
			proRawBattleCommandCastSkill.SkillId = rawBattleCommandActorCastSkill.SkillId;
			proRawBattleCommandCastSkill.MoveLocation = _0024Ewb(rawBattleCommandActorCastSkill.MoveLocation);
			proRawBattleCommandCastSkill.CastLocation1 = _0024Ewb(rawBattleCommandActorCastSkill.CastLocation1);
			proRawBattleCommandCastSkill.CastLocation2 = _0024Ewb(rawBattleCommandActorCastSkill.CastLocation2);
			proRawBattleCommandCastSkill.UsedPublicInputTimeOut = rawBattleCommandActorCastSkill.UsedPublicInputTimeOut;
			proRawBattleCommandCastSkill.ExecuteTime = rawBattleCommandActorCastSkill.ExecuteTime;
			proRawBattleCommand.CommandBody = proRawBattleCommandCastSkill.ToByteArray();
			break;
		}
		case BattleCommandType.Wait:
		{
			RawBattleCommandActorWait rawBattleCommandActorWait = _1 as RawBattleCommandActorWait;
			ProRawBattleCommandWait proRawBattleCommandWait = new ProRawBattleCommandWait();
			proRawBattleCommandWait.FightStep = rawBattleCommandActorWait.FightStep;
			proRawBattleCommandWait.ControllerId = (int)rawBattleCommandActorWait._0024Mdd();
			proRawBattleCommandWait.ActorId = rawBattleCommandActorWait.ActorId;
			proRawBattleCommandWait.MoveLocation = _0024Ewb(rawBattleCommandActorWait.MoveLocation);
			proRawBattleCommandWait.UsedPublicInputTimeOut = rawBattleCommandActorWait.UsedPublicInputTimeOut;
			proRawBattleCommandWait.ExecuteTime = rawBattleCommandActorWait.ExecuteTime;
			proRawBattleCommand.CommandBody = proRawBattleCommandWait.ToByteArray();
			break;
		}
		case BattleCommandType.SetTrusteeship:
		{
			RawBattleCommandSetTrusteeship rawBattleCommandSetTrusteeship = _1 as RawBattleCommandSetTrusteeship;
			ProRawBattleCommandSetTrusteeship proRawBattleCommandSetTrusteeship = new ProRawBattleCommandSetTrusteeship();
			proRawBattleCommandSetTrusteeship.ControllerId = (int)rawBattleCommandSetTrusteeship._0024Mdd();
			proRawBattleCommandSetTrusteeship.IsTrusteeship = rawBattleCommandSetTrusteeship.IsTrusteeship;
			proRawBattleCommand.CommandBody = proRawBattleCommandSetTrusteeship.ToByteArray();
			break;
		}
		case BattleCommandType.GiveUp:
		{
			RawBattleCommandGiveUp rawBattleCommandGiveUp = _1 as RawBattleCommandGiveUp;
			ProRawBattleCommandGiveUp proRawBattleCommandGiveUp = new ProRawBattleCommandGiveUp();
			proRawBattleCommandGiveUp.ControllerId = (int)rawBattleCommandGiveUp._0024Mdd();
			proRawBattleCommandGiveUp.GiveUpType = (int)rawBattleCommandGiveUp.GiveUpType;
			proRawBattleCommand.CommandBody = proRawBattleCommandGiveUp.ToByteArray();
			break;
		}
		case BattleCommandType.SetBattleAssist:
		{
			RawBattleCommandSetBattleAssist rawBattleCommandSetBattleAssist = _1 as RawBattleCommandSetBattleAssist;
			ProRawBattleCommandSetBattleAssist proRawBattleCommandSetBattleAssist = new ProRawBattleCommandSetBattleAssist();
			proRawBattleCommandSetBattleAssist.ControllerId = (int)rawBattleCommandSetBattleAssist._0024Mdd();
			proRawBattleCommandSetBattleAssist.BattleAssistId = rawBattleCommandSetBattleAssist.BattleAssistId;
			proRawBattleCommand.CommandBody = proRawBattleCommandSetBattleAssist.ToByteArray();
			break;
		}
		case BattleCommandType.ConnectStatusUpdate:
		{
			RawBattleCommandConnectStatusUpdate rawBattleCommandConnectStatusUpdate = _1 as RawBattleCommandConnectStatusUpdate;
			ProRawBattleCommandConnectStatusUpdate proRawBattleCommandConnectStatusUpdate = new ProRawBattleCommandConnectStatusUpdate();
			proRawBattleCommandConnectStatusUpdate.ControllerId = (int)rawBattleCommandConnectStatusUpdate._0024Mdd();
			proRawBattleCommandConnectStatusUpdate.IsConnected = rawBattleCommandConnectStatusUpdate.IsConnected;
			proRawBattleCommand.CommandBody = proRawBattleCommandConnectStatusUpdate.ToByteArray();
			break;
		}
		case BattleCommandType.StartTeamQuitVote:
		{
			RawBattleCommandStartTeamQuitVote rawBattleCommandStartTeamQuitVote = _1 as RawBattleCommandStartTeamQuitVote;
			ProRawBattleCommandStartTeamQuitVote proRawBattleCommandStartTeamQuitVote = new ProRawBattleCommandStartTeamQuitVote();
			proRawBattleCommandStartTeamQuitVote.ControllerId = (int)rawBattleCommandStartTeamQuitVote._0024Mdd();
			proRawBattleCommand.CommandBody = proRawBattleCommandStartTeamQuitVote.ToByteArray();
			break;
		}
		case BattleCommandType.JoinTeamQuitVote:
		{
			RawBattleCommandJoinTeamQuitVote rawBattleCommandJoinTeamQuitVote = _1 as RawBattleCommandJoinTeamQuitVote;
			ProRawBattleCommandJoinTeamQuitVote proRawBattleCommandJoinTeamQuitVote = new ProRawBattleCommandJoinTeamQuitVote();
			proRawBattleCommandJoinTeamQuitVote.ControllerId = (int)rawBattleCommandJoinTeamQuitVote._0024Mdd();
			proRawBattleCommandJoinTeamQuitVote.Status = (int)rawBattleCommandJoinTeamQuitVote.Status;
			proRawBattleCommand.CommandBody = proRawBattleCommandJoinTeamQuitVote.ToByteArray();
			break;
		}
		case BattleCommandType.GetReady:
		{
			RawBattleCommandGetReady rawBattleCommandGetReady = _1 as RawBattleCommandGetReady;
			ProRawBattleCommandGetReady proRawBattleCommandGetReady = new ProRawBattleCommandGetReady();
			proRawBattleCommandGetReady.ControllerId = (int)rawBattleCommandGetReady._0024Mdd();
			proRawBattleCommandGetReady.GetReadyTime = rawBattleCommandGetReady.GetReadyTime;
			proRawBattleCommand.CommandBody = proRawBattleCommandGetReady.ToByteArray();
			break;
		}
		case BattleCommandType.BanPick:
		{
			RawBattleCommandBanPick rawBattleCommandBanPick = _1 as RawBattleCommandBanPick;
			ProRawBattleCommandBanPick proRawBattleCommandBanPick = new ProRawBattleCommandBanPick
			{
				ControllerId = (int)rawBattleCommandBanPick._0024Mdd(),
				BanPickType = rawBattleCommandBanPick.BanPickType,
				UsedPublicBanPickTimeOut = rawBattleCommandBanPick.UsedPublicBanPickTimeOut
			};
			proRawBattleCommandBanPick.TargetCharIds.AddRange(rawBattleCommandBanPick.TargetCharIds);
			proRawBattleCommandBanPick.ExecuteTime = rawBattleCommandBanPick.ExecuteTime;
			foreach (CharInstanceInfo pickedCharInfo in rawBattleCommandBanPick.PickedCharInfos)
			{
				proRawBattleCommandBanPick.PickedCharInfos.Add(_0024Owb(pickedCharInfo));
			}
			proRawBattleCommand.CommandBody = proRawBattleCommandBanPick.ToByteArray();
			break;
		}
		case BattleCommandType.SetFirstAction:
		{
			RawBattleCommandSetFirstAction rawBattleCommandSetFirstAction = _1 as RawBattleCommandSetFirstAction;
			ProRawBattleCommandSetFirstAction message = new ProRawBattleCommandSetFirstAction
			{
				ControllerId = (int)rawBattleCommandSetFirstAction._0024Mdd(),
				IsFirstAction = rawBattleCommandSetFirstAction.IsFirstAction,
				ExecuteTime = rawBattleCommandSetFirstAction.ExecuteTime
			};
			proRawBattleCommand.CommandBody = message.ToByteArray();
			break;
		}
		case BattleCommandType.UpdatePrepareTeam:
		{
			RawBattleCommandUpdatePrepareTeam rawBattleCommandUpdatePrepareTeam = _1 as RawBattleCommandUpdatePrepareTeam;
			ProRawBattleCommandUpdatePrepareTeam proRawBattleCommandUpdatePrepareTeam = new ProRawBattleCommandUpdatePrepareTeam
			{
				ControllerId = (int)rawBattleCommandUpdatePrepareTeam._0024Mdd(),
				ExecuteTime = rawBattleCommandUpdatePrepareTeam.ExecuteTime
			};
			proRawBattleCommandUpdatePrepareTeam.BoxCharIds.AddRange(rawBattleCommandUpdatePrepareTeam.BoxCharIds);
			proRawBattleCommand.CommandBody = proRawBattleCommandUpdatePrepareTeam.ToByteArray();
			break;
		}
		case BattleCommandType.CardExchangeHandCard:
		{
			RawBattleCommandCardExchangeHandCard rawBattleCommandCardExchangeHandCard = _1 as RawBattleCommandCardExchangeHandCard;
			ProRawBattleCommandCardExchangeHandCard proRawBattleCommandCardExchangeHandCard = new ProRawBattleCommandCardExchangeHandCard();
			proRawBattleCommandCardExchangeHandCard.ControllerId = (int)rawBattleCommandCardExchangeHandCard._0024Mdd();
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
			RawBattleCommandCardPlayCard rawBattleCommandCardPlayCard = _1 as RawBattleCommandCardPlayCard;
			ProRawBattleCommandCardPlayCard proRawBattleCommandCardPlayCard = new ProRawBattleCommandCardPlayCard();
			proRawBattleCommandCardPlayCard.ControllerId = (int)rawBattleCommandCardPlayCard._0024Mdd();
			proRawBattleCommandCardPlayCard.Param1 = _0024Ewb(rawBattleCommandCardPlayCard.Pos1);
			proRawBattleCommandCardPlayCard.Param2 = _0024Ewb(rawBattleCommandCardPlayCard.Pos2);
			proRawBattleCommandCardPlayCard.CardInstanceId = rawBattleCommandCardPlayCard.CardInstanceId;
			proRawBattleCommandCardPlayCard.FightStep = rawBattleCommandCardPlayCard.FightStep;
			proRawBattleCommandCardPlayCard.ExtraIntParam = rawBattleCommandCardPlayCard.ExtraIntParam;
			proRawBattleCommand.CommandBody = proRawBattleCommandCardPlayCard.ToByteArray();
			break;
		}
		case BattleCommandType.CardEndTurn:
		{
			RawBattleCommandCardEndTurn rawBattleCommandCardEndTurn = _1 as RawBattleCommandCardEndTurn;
			ProRawBattleCommandCardEndTurn proRawBattleCommandCardEndTurn = new ProRawBattleCommandCardEndTurn();
			proRawBattleCommandCardEndTurn.ControllerId = (int)rawBattleCommandCardEndTurn._0024Mdd();
			proRawBattleCommandCardEndTurn.TeamId = rawBattleCommandCardEndTurn.TeamId;
			proRawBattleCommandCardEndTurn.FightStep = rawBattleCommandCardEndTurn.FightStep;
			proRawBattleCommandCardEndTurn.NextTurnInputTimeout = rawBattleCommandCardEndTurn.NextTurnInputTimeout;
			proRawBattleCommandCardEndTurn.ExecuteTime = rawBattleCommandCardEndTurn.ExecuteTime;
			proRawBattleCommand.CommandBody = proRawBattleCommandCardEndTurn.ToByteArray();
			break;
		}
		case BattleCommandType.CardCastMonsterRefinerSpell:
		{
			RawBattleCommandCardCastMonsterRefinerSpell rawBattleCommandCardCastMonsterRefinerSpell = _1 as RawBattleCommandCardCastMonsterRefinerSpell;
			ProRawBattleCommandCardCastMonsterRefinerSpell proRawBattleCommandCardCastMonsterRefinerSpell = new ProRawBattleCommandCardCastMonsterRefinerSpell();
			proRawBattleCommandCardCastMonsterRefinerSpell.ControllerId = (int)rawBattleCommandCardCastMonsterRefinerSpell._0024Mdd();
			proRawBattleCommandCardCastMonsterRefinerSpell.Param1 = _0024Ewb(rawBattleCommandCardCastMonsterRefinerSpell.Pos1);
			proRawBattleCommandCardCastMonsterRefinerSpell.Param2 = _0024Ewb(rawBattleCommandCardCastMonsterRefinerSpell.Pos2);
			proRawBattleCommandCardCastMonsterRefinerSpell.FightStep = rawBattleCommandCardCastMonsterRefinerSpell.FightStep;
			proRawBattleCommandCardCastMonsterRefinerSpell.ExtraIntParam = rawBattleCommandCardCastMonsterRefinerSpell.ExtraIntParam;
			proRawBattleCommand.CommandBody = proRawBattleCommandCardCastMonsterRefinerSpell.ToByteArray();
			break;
		}
		case BattleCommandType.GMCmd:
		{
			RawBattleCommandGMCmd rawBattleCommandGMCmd = _1 as RawBattleCommandGMCmd;
			ProRawBattleCommandGMCmd proRawBattleCommandGMCmd = new ProRawBattleCommandGMCmd();
			proRawBattleCommandGMCmd.ControllerId = (int)rawBattleCommandGMCmd._0024Mdd();
			proRawBattleCommandGMCmd.FightStep = rawBattleCommandGMCmd.FightStep;
			proRawBattleCommandGMCmd.StrCmd = rawBattleCommandGMCmd.StrCmd;
			proRawBattleCommand.CommandBody = proRawBattleCommandGMCmd.ToByteArray();
			break;
		}
		case BattleCommandType.SetReInforceActorInFormation:
		{
			RawBattleCommandSetReInforceActorInFormation rawBattleCommandSetReInforceActorInFormation = _1 as RawBattleCommandSetReInforceActorInFormation;
			ProRawBattleCommandSetReInforceActorInFormation proRawBattleCommandSetReInforceActorInFormation = new ProRawBattleCommandSetReInforceActorInFormation();
			proRawBattleCommandSetReInforceActorInFormation.ControllerId = (int)rawBattleCommandSetReInforceActorInFormation._0024Mdd();
			proRawBattleCommandSetReInforceActorInFormation.CharId = rawBattleCommandSetReInforceActorInFormation.CharId;
			proRawBattleCommandSetReInforceActorInFormation.SkillId = rawBattleCommandSetReInforceActorInFormation.SkillId;
			proRawBattleCommandSetReInforceActorInFormation.SkinId = rawBattleCommandSetReInforceActorInFormation.SkinId;
			proRawBattleCommandSetReInforceActorInFormation.Star = rawBattleCommandSetReInforceActorInFormation.Star;
			proRawBattleCommand.CommandBody = proRawBattleCommandSetReInforceActorInFormation.ToByteArray();
			break;
		}
		case BattleCommandType.RemoveReInforceActorInFormation:
		{
			RawBattleCommandRemoveReInforceActorInFormation rawBattleCommandRemoveReInforceActorInFormation = _1 as RawBattleCommandRemoveReInforceActorInFormation;
			ProRawBattleCommandRemoveReInforceActorInFormation proRawBattleCommandRemoveReInforceActorInFormation = new ProRawBattleCommandRemoveReInforceActorInFormation();
			proRawBattleCommandRemoveReInforceActorInFormation.ControllerId = (int)rawBattleCommandRemoveReInforceActorInFormation._0024Mdd();
			proRawBattleCommandRemoveReInforceActorInFormation.CharId = rawBattleCommandRemoveReInforceActorInFormation.CharId;
			proRawBattleCommandRemoveReInforceActorInFormation.SkillId = rawBattleCommandRemoveReInforceActorInFormation.SkillId;
			proRawBattleCommand.CommandBody = proRawBattleCommandRemoveReInforceActorInFormation.ToByteArray();
			break;
		}
		case BattleCommandType.MoveReInforceActorInFormation:
		{
			RawBattleCommandMoveReInforceActorInFormation rawBattleCommandMoveReInforceActorInFormation = _1 as RawBattleCommandMoveReInforceActorInFormation;
			ProRawBattleCommandMoveReInforceActorInFormation proRawBattleCommandMoveReInforceActorInFormation = new ProRawBattleCommandMoveReInforceActorInFormation();
			proRawBattleCommandMoveReInforceActorInFormation.ControllerId = (int)rawBattleCommandMoveReInforceActorInFormation._0024Mdd();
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

	public static IRawBattleCommand _0024UVb(ProRawBattleCommand _1)
	{
		try
		{
			BattleCommandType commandId = (BattleCommandType)_1.CommandId;
			switch (commandId)
			{
			case BattleCommandType.SetPlayerActorInFormation:
			{
				ProRawBattleCommandSetActorInFormation proRawBattleCommandSetActorInFormation = _0024VVb<ProRawBattleCommandSetActorInFormation>(_1.CommandBody);
				return new RawBattleCommandSetPlayerActorInFormation((ControllerId)proRawBattleCommandSetActorInFormation.ControllerId, _0024Pwb(proRawBattleCommandSetActorInFormation.CharInstanceInfo), _0024ewb(proRawBattleCommandSetActorInFormation.Location));
			}
			case BattleCommandType.MovePlayerActorInFormation:
			{
				ProRawBattleCommandMoveActorInFormation proRawBattleCommandMoveActorInFormation = _0024VVb<ProRawBattleCommandMoveActorInFormation>(_1.CommandBody);
				return new RawBattleCommandMovePlayerActorInFormation((ControllerId)proRawBattleCommandMoveActorInFormation.ControllerId, proRawBattleCommandMoveActorInFormation.ActorId, _0024ewb(proRawBattleCommandMoveActorInFormation.Location));
			}
			case BattleCommandType.RemovePlayerActorInFormation:
			{
				ProRawBattleCommandRemoveActorInFormation proRawBattleCommandRemoveActorInFormation = _0024VVb<ProRawBattleCommandRemoveActorInFormation>(_1.CommandBody);
				return new RawBattleCommandRemovePlayerActorInFormation((ControllerId)proRawBattleCommandRemoveActorInFormation.ControllerId, proRawBattleCommandRemoveActorInFormation.ActorId);
			}
			case BattleCommandType.SelectSkill:
			{
				ProRawBattleCommandActorSelectSkill proRawBattleCommandActorSelectSkill = _0024VVb<ProRawBattleCommandActorSelectSkill>(_1.CommandBody);
				return new RawBattleCommandActorSelectSkill((ControllerId)proRawBattleCommandActorSelectSkill.ControllerId, proRawBattleCommandActorSelectSkill.ActorId, (SkillTypeEnum)proRawBattleCommandActorSelectSkill.SkillType, proRawBattleCommandActorSelectSkill.SkillId, proRawBattleCommandActorSelectSkill.IsSelect);
			}
			case BattleCommandType.FormationConfirm:
			{
				ProRawBattleCommandFormationConfirm proRawBattleCommandFormationConfirm = _0024VVb<ProRawBattleCommandFormationConfirm>(_1.CommandBody);
				return new RawBattleCommandFormationConfirm((ControllerId)proRawBattleCommandFormationConfirm.ControllerId)
				{
					ExecuteTime = proRawBattleCommandFormationConfirm.ExecuteTime
				};
			}
			case BattleCommandType.CancelFormationConfirm:
				return new RawBattleCommandCancelFormationConfirm((ControllerId)_0024VVb<ProRawBattleCommandCancelFormationConfirm>(_1.CommandBody).ControllerId);
			case BattleCommandType.Wait:
			{
				ProRawBattleCommandWait proRawBattleCommandWait = _0024VVb<ProRawBattleCommandWait>(_1.CommandBody);
				return new RawBattleCommandActorWait((ControllerId)proRawBattleCommandWait.ControllerId, proRawBattleCommandWait.FightStep, proRawBattleCommandWait.ActorId, _0024ewb(proRawBattleCommandWait.MoveLocation), proRawBattleCommandWait.UsedPublicInputTimeOut)
				{
					ExecuteTime = proRawBattleCommandWait.ExecuteTime
				};
			}
			case BattleCommandType.CastSkill:
			{
				ProRawBattleCommandCastSkill proRawBattleCommandCastSkill = _0024VVb<ProRawBattleCommandCastSkill>(_1.CommandBody);
				return new RawBattleCommandActorCastSkill((ControllerId)proRawBattleCommandCastSkill.ControllerId, proRawBattleCommandCastSkill.FightStep, proRawBattleCommandCastSkill.ActorId, proRawBattleCommandCastSkill.SkillId, _0024ewb(proRawBattleCommandCastSkill.MoveLocation), _0024ewb(proRawBattleCommandCastSkill.CastLocation1), _0024ewb(proRawBattleCommandCastSkill.CastLocation2), proRawBattleCommandCastSkill.UsedPublicInputTimeOut)
				{
					ExecuteTime = proRawBattleCommandCastSkill.ExecuteTime
				};
			}
			case BattleCommandType.SetTrusteeship:
			{
				ProRawBattleCommandSetTrusteeship proRawBattleCommandSetTrusteeship = _0024VVb<ProRawBattleCommandSetTrusteeship>(_1.CommandBody);
				return new RawBattleCommandSetTrusteeship((ControllerId)proRawBattleCommandSetTrusteeship.ControllerId, proRawBattleCommandSetTrusteeship.IsTrusteeship);
			}
			case BattleCommandType.SetBattleAssist:
			{
				ProRawBattleCommandSetBattleAssist proRawBattleCommandSetBattleAssist = _0024VVb<ProRawBattleCommandSetBattleAssist>(_1.CommandBody);
				return new RawBattleCommandSetBattleAssist((ControllerId)proRawBattleCommandSetBattleAssist.ControllerId, proRawBattleCommandSetBattleAssist.BattleAssistId);
			}
			case BattleCommandType.ConnectStatusUpdate:
			{
				ProRawBattleCommandConnectStatusUpdate proRawBattleCommandConnectStatusUpdate = _0024VVb<ProRawBattleCommandConnectStatusUpdate>(_1.CommandBody);
				return new RawBattleCommandConnectStatusUpdate((ControllerId)proRawBattleCommandConnectStatusUpdate.ControllerId, proRawBattleCommandConnectStatusUpdate.IsConnected);
			}
			case BattleCommandType.GiveUp:
			{
				ProRawBattleCommandGiveUp proRawBattleCommandGiveUp = _0024VVb<ProRawBattleCommandGiveUp>(_1.CommandBody);
				return new RawBattleCommandGiveUp((ControllerId)proRawBattleCommandGiveUp.ControllerId, (GiveUpType)proRawBattleCommandGiveUp.GiveUpType);
			}
			case BattleCommandType.StartTeamQuitVote:
				return new RawBattleCommandStartTeamQuitVote((ControllerId)_0024VVb<ProRawBattleCommandStartTeamQuitVote>(_1.CommandBody).ControllerId);
			case BattleCommandType.JoinTeamQuitVote:
			{
				ProRawBattleCommandJoinTeamQuitVote proRawBattleCommandJoinTeamQuitVote = _0024VVb<ProRawBattleCommandJoinTeamQuitVote>(_1.CommandBody);
				return new RawBattleCommandJoinTeamQuitVote((ControllerId)proRawBattleCommandJoinTeamQuitVote.ControllerId, (TeamVoteStatus)proRawBattleCommandJoinTeamQuitVote.Status);
			}
			case BattleCommandType.GetReady:
			{
				ProRawBattleCommandGetReady proRawBattleCommandGetReady = _0024VVb<ProRawBattleCommandGetReady>(_1.CommandBody);
				return new RawBattleCommandGetReady((ControllerId)proRawBattleCommandGetReady.ControllerId, proRawBattleCommandGetReady.GetReadyTime);
			}
			case BattleCommandType.BanPick:
			{
				ProRawBattleCommandBanPick proRawBattleCommandBanPick = _0024VVb<ProRawBattleCommandBanPick>(_1.CommandBody);
				RawBattleCommandBanPick rawBattleCommandBanPick = new RawBattleCommandBanPick((ControllerId)proRawBattleCommandBanPick.ControllerId, proRawBattleCommandBanPick.BanPickType, proRawBattleCommandBanPick.TargetCharIds, proRawBattleCommandBanPick.UsedPublicBanPickTimeOut);
				rawBattleCommandBanPick.ExecuteTime = proRawBattleCommandBanPick.ExecuteTime;
				foreach (ProCharInstanceInfo pickedCharInfo in proRawBattleCommandBanPick.PickedCharInfos)
				{
					rawBattleCommandBanPick.PickedCharInfos.Add(_0024Pwb(pickedCharInfo));
				}
				return rawBattleCommandBanPick;
			}
			case BattleCommandType.SetFirstAction:
			{
				ProRawBattleCommandSetFirstAction proRawBattleCommandSetFirstAction = _0024VVb<ProRawBattleCommandSetFirstAction>(_1.CommandBody);
				return new RawBattleCommandSetFirstAction((ControllerId)proRawBattleCommandSetFirstAction.ControllerId, proRawBattleCommandSetFirstAction.IsFirstAction)
				{
					ExecuteTime = proRawBattleCommandSetFirstAction.ExecuteTime
				};
			}
			case BattleCommandType.UpdatePrepareTeam:
			{
				ProRawBattleCommandUpdatePrepareTeam proRawBattleCommandUpdatePrepareTeam = _0024VVb<ProRawBattleCommandUpdatePrepareTeam>(_1.CommandBody);
				return new RawBattleCommandUpdatePrepareTeam((ControllerId)proRawBattleCommandUpdatePrepareTeam.ControllerId, proRawBattleCommandUpdatePrepareTeam.BoxCharIds)
				{
					ExecuteTime = proRawBattleCommandUpdatePrepareTeam.ExecuteTime
				};
			}
			case BattleCommandType.CardExchangeHandCard:
			{
				ProRawBattleCommandCardExchangeHandCard proRawBattleCommandCardExchangeHandCard = _0024VVb<ProRawBattleCommandCardExchangeHandCard>(_1.CommandBody);
				return new RawBattleCommandCardExchangeHandCard((ControllerId)proRawBattleCommandCardExchangeHandCard.ControllerId, proRawBattleCommandCardExchangeHandCard.InstanceCardIds)
				{
					ExecuteTime = proRawBattleCommandCardExchangeHandCard.ExecuteTime
				};
			}
			case BattleCommandType.CardPlayCard:
			{
				ProRawBattleCommandCardPlayCard proRawBattleCommandCardPlayCard = _0024VVb<ProRawBattleCommandCardPlayCard>(_1.CommandBody);
				return new RawBattleCommandCardPlayCard((ControllerId)proRawBattleCommandCardPlayCard.ControllerId, proRawBattleCommandCardPlayCard.FightStep, _0024ewb(proRawBattleCommandCardPlayCard.Param1), _0024ewb(proRawBattleCommandCardPlayCard.Param2), proRawBattleCommandCardPlayCard.CardInstanceId, proRawBattleCommandCardPlayCard.ExtraIntParam);
			}
			case BattleCommandType.CardEndTurn:
			{
				ProRawBattleCommandCardEndTurn proRawBattleCommandCardEndTurn = _0024VVb<ProRawBattleCommandCardEndTurn>(_1.CommandBody);
				return new RawBattleCommandCardEndTurn((ControllerId)proRawBattleCommandCardEndTurn.ControllerId, proRawBattleCommandCardEndTurn.FightStep, proRawBattleCommandCardEndTurn.TeamId, proRawBattleCommandCardEndTurn.NextTurnInputTimeout)
				{
					ExecuteTime = proRawBattleCommandCardEndTurn.ExecuteTime
				};
			}
			case BattleCommandType.CardCastMonsterRefinerSpell:
			{
				ProRawBattleCommandCardCastMonsterRefinerSpell proRawBattleCommandCardCastMonsterRefinerSpell = _0024VVb<ProRawBattleCommandCardCastMonsterRefinerSpell>(_1.CommandBody);
				return new RawBattleCommandCardCastMonsterRefinerSpell((ControllerId)proRawBattleCommandCardCastMonsterRefinerSpell.ControllerId, proRawBattleCommandCardCastMonsterRefinerSpell.FightStep, _0024ewb(proRawBattleCommandCardCastMonsterRefinerSpell.Param1), _0024ewb(proRawBattleCommandCardCastMonsterRefinerSpell.Param2), proRawBattleCommandCardCastMonsterRefinerSpell.ExtraIntParam);
			}
			case BattleCommandType.GMCmd:
			{
				ProRawBattleCommandGMCmd proRawBattleCommandGMCmd = _0024VVb<ProRawBattleCommandGMCmd>(_1.CommandBody);
				return new RawBattleCommandGMCmd((ControllerId)proRawBattleCommandGMCmd.ControllerId, proRawBattleCommandGMCmd.FightStep, proRawBattleCommandGMCmd.StrCmd);
			}
			case BattleCommandType.SetReInforceActorInFormation:
			{
				ProRawBattleCommandSetReInforceActorInFormation proRawBattleCommandSetReInforceActorInFormation = _0024VVb<ProRawBattleCommandSetReInforceActorInFormation>(_1.CommandBody);
				return new RawBattleCommandSetReInforceActorInFormation((ControllerId)proRawBattleCommandSetReInforceActorInFormation.ControllerId, proRawBattleCommandSetReInforceActorInFormation.CharId, proRawBattleCommandSetReInforceActorInFormation.SkillId, proRawBattleCommandSetReInforceActorInFormation.SkinId, proRawBattleCommandSetReInforceActorInFormation.Star);
			}
			case BattleCommandType.RemoveReInforceActorInFormation:
			{
				ProRawBattleCommandRemoveReInforceActorInFormation proRawBattleCommandRemoveReInforceActorInFormation = _0024VVb<ProRawBattleCommandRemoveReInforceActorInFormation>(_1.CommandBody);
				return new RawBattleCommandRemoveReInforceActorInFormation((ControllerId)proRawBattleCommandRemoveReInforceActorInFormation.ControllerId, proRawBattleCommandRemoveReInforceActorInFormation.CharId, proRawBattleCommandRemoveReInforceActorInFormation.SkillId);
			}
			case BattleCommandType.MoveReInforceActorInFormation:
			{
				ProRawBattleCommandMoveReInforceActorInFormation proRawBattleCommandMoveReInforceActorInFormation = _0024VVb<ProRawBattleCommandMoveReInforceActorInFormation>(_1.CommandBody);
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

	public static IRawBattleCommand _0024vVb(ByteString _1)
	{
		try
		{
			return _0024UVb(_0024VVb<ProRawBattleCommand>(_1));
		}
		catch (Exception ex)
		{
			DebugUtility._0024Pdb("ParseRawBattleCommand fail " + ex);
			throw;
		}
	}

	public static T _0024VVb<T>(ByteString _1)
	{
		return ((T)ProtobufGoogleHelper.DeserializeMsgByType(typeof(T), _1)) ?? throw new Exception("DeserializeMsg fail");
	}

	public static BattleLocal _0024wVb(ProBattleLocal _1)
	{
		BattleLocal battleLocal = new BattleLocal();
		battleLocal.m_saveDateTime = new DateTime(_1.SaveDateTime);
		battleLocal.m_battleRecord = _0024yVb(_1.BattleRecord);
		battleLocal.m_battleType = (BattleType)_1.BattleType;
		if (_1.ArenaLocalParams != null)
		{
			battleLocal.m_arenaLocalParams = _0024xVb(_1.ArenaLocalParams);
		}
		return battleLocal;
	}

	public static ProBattleLocal _0024WVb(BattleLocal _1)
	{
		ProBattleLocal proBattleLocal = new ProBattleLocal();
		proBattleLocal.SaveDateTime = _1.m_saveDateTime.Ticks;
		proBattleLocal.BattleRecord = _0024YVb(_1.m_battleRecord);
		proBattleLocal.BattleType = (int)_1.m_battleType;
		if (_1.m_arenaLocalParams != null)
		{
			proBattleLocal.ArenaLocalParams = _0024XVb(_1.m_arenaLocalParams);
		}
		return proBattleLocal;
	}

	public static BattlePVE4ArenaLocalParams _0024xVb(ProBattlePVE4ArenaLocalParams _1)
	{
		return new BattlePVE4ArenaLocalParams
		{
			m_isAutoBattle = _1.IsAutoBattle
		};
	}

	public static ProBattlePVE4ArenaLocalParams _0024XVb(BattlePVE4ArenaLocalParams _1)
	{
		return new ProBattlePVE4ArenaLocalParams
		{
			IsAutoBattle = _1.m_isAutoBattle
		};
	}

	public static BattleRecord _0024yVb(ProBattleRecord _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BattleRecord battleRecord = ((_1.ReportInfo == null || _1.ReportInfo.InstanceId == 0) ? new BattleRecord() : new ArenaBattleReport
		{
			ReportInfo = _0024IVb(_1.ReportInfo)
		});
		battleRecord.m_sign = _1.Sign;
		battleRecord.m_battleType = (BattleType)_1.BattleType;
		battleRecord.m_version = _1.Version;
		battleRecord.m_randomSeed = _1.RandomSeed;
		if (_1.WinTeamType != -1)
		{
			battleRecord.m_winTeam = (BattleTeamType)_1.WinTeamType;
		}
		battleRecord.m_isAllAlive = _1.IsAllAlive;
		battleRecord.m_battleSceneId = _1.BattleSceneId;
		battleRecord.m_star = _1.Star;
		battleRecord.m_treasureBoxIds.AddRange(_1.TreasureBoxIds);
		battleRecord.m_achievements.AddRange(_1.AchievementIds);
		battleRecord.m_attackerKillEnemyList.AddRange(_1.KillEnemys);
		battleRecord.m_isGiveUp = _1.IsGiveUp;
		battleRecord.m_battleCampOfGiveUp = (BattleCamp)_1.BattleCampOfGiveUp;
		battleRecord.m_battleState = _1.BattleState;
		foreach (ProPlayerTeamBattleFormationInfo playerTeamBattleFormation in _1.PlayerTeamBattleFormations)
		{
			battleRecord.m_playerFormationList.Add(_0024gwb(playerTeamBattleFormation));
		}
		foreach (ProFightCmd fightCmd in _1.FightCmdList)
		{
			battleRecord._0024xeb(_0024ZVb(fightCmd));
		}
		battleRecord.m_controlTypes.Clear();
		foreach (int controlType in _1.ControlTypes)
		{
			battleRecord.m_controlTypes.Add((BattleControlType)controlType);
		}
		battleRecord.m_attackCampBattleAssist.AddRange(_1.AttackBattleAssist);
		battleRecord.m_defendCampBattleAssist.AddRange(_1.DefendBattleAssist);
		foreach (ProParticularBufInfo attckCampParticularBufInfo in _1.AttckCampParticularBufInfos)
		{
			battleRecord.m_attackCampParticularBufInfos.Add(_0024Vwb(attckCampParticularBufInfo));
		}
		foreach (ProParticularBufInfo defendCampParticularBufInfo in _1.DefendCampParticularBufInfos)
		{
			battleRecord.m_defendCampParticularBufInfos.Add(_0024Vwb(defendCampParticularBufInfo));
		}
		foreach (ProPlayerEnvironmentInfo playerEnvInfo in _1.PlayerEnvInfos)
		{
			battleRecord.m_playerEnvironmentInfos.Add(_0024Wwb(playerEnvInfo));
		}
		battleRecord.m_eventTriggerIds.AddRange(_1.EventTriggerIds);
		battleRecord.m_ctxParams.AddRange(_1.CtxPrarms);
		if (_1.ExtraInfoType == 1)
		{
			ProBattleRecordBanPickExtraInfo proBattleRecordBanPickExtraInfo = _0024VVb<ProBattleRecordBanPickExtraInfo>(_1.ExtraInfo);
			battleRecord.m_extraInfo = _0024iCB(proBattleRecordBanPickExtraInfo);
		}
		else if (_1.ExtraInfoType == 2)
		{
			ProBattleRecordSBSectExtraInfo proBattleRecordSBSectExtraInfo = _0024VVb<ProBattleRecordSBSectExtraInfo>(_1.ExtraInfo);
			battleRecord.m_extraInfo = _0024bwb(proBattleRecordSBSectExtraInfo);
		}
		else if (_1.ExtraInfoType == 3)
		{
			ProBattleRecordSouShenCardExtraInfo proBattleRecordSouShenCardExtraInfo = _0024VVb<ProBattleRecordSouShenCardExtraInfo>(_1.ExtraInfo);
			battleRecord.m_extraInfo = _0024IEB(proBattleRecordSouShenCardExtraInfo);
		}
		else if (_1.ExtraInfoType == 4)
		{
			ProBattleRecordPVPGradeExtraInfo proBattleRecordPVPGradeExtraInfo = _0024VVb<ProBattleRecordPVPGradeExtraInfo>(_1.ExtraInfo);
			battleRecord.m_extraInfo = _0024hCB(proBattleRecordPVPGradeExtraInfo);
		}
		else if (_1.ExtraInfoType == 5)
		{
			ProBattleRecordRelicExtraInfo proBattleRecordRelicExtraInfo = _0024VVb<ProBattleRecordRelicExtraInfo>(_1.ExtraInfo);
			battleRecord.m_extraInfo = _0024RdB(proBattleRecordRelicExtraInfo);
		}
		else if (_1.ExtraInfoType == 6)
		{
			ProBattleRecordCTriditionalStyleExtraInfo proBattleRecordCTriditionalStyleExtraInfo = _0024VVb<ProBattleRecordCTriditionalStyleExtraInfo>(_1.ExtraInfo);
			battleRecord.m_extraInfo = _0024bXb(proBattleRecordCTriditionalStyleExtraInfo);
		}
		else if (_1.ExtraInfoType == 7)
		{
			ProBattleRecordGDTribulationExtraInfo proBattleRecordGDTribulationExtraInfo = _0024VVb<ProBattleRecordGDTribulationExtraInfo>(_1.ExtraInfo);
			battleRecord.m_extraInfo = _0024YZb(proBattleRecordGDTribulationExtraInfo);
		}
		else if (_1.ExtraInfoType == 8)
		{
			ProBattleRecordSixXuanXuExtraInfo proBattleRecordSixXuanXuExtraInfo = _0024VVb<ProBattleRecordSixXuanXuExtraInfo>(_1.ExtraInfo);
			battleRecord.m_extraInfo = _0024cwb(proBattleRecordSixXuanXuExtraInfo);
		}
		foreach (ProDictionary item in _1.ActorId2HpRemainPercent)
		{
			battleRecord.m_actorId2HpRemainPercent.Add(item.Key, item.Value);
		}
		foreach (ProDictionary item2 in _1.CharId2HpRemainPercent)
		{
			battleRecord.m_charId2HpRemainPercent.Add(item2.Key, item2.Value);
		}
		foreach (ProDictionary item3 in _1.ActorId2HpRemainValue)
		{
			battleRecord.m_actorId2HpRemainValue.Add(item3.Key, item3.Value);
		}
		foreach (ProDictionary item4 in _1.CharId2HpRemainValue)
		{
			battleRecord.m_charId2HpRemainValue.Add(item4.Key, item4.Value);
		}
		battleRecord.m_playerControlNPCByGM = _1.PlayerControlNPCByGM;
		battleRecord.m_battleTurnCount = _1.BattleTurnCount;
		return battleRecord;
	}

	public static ProBattleRecord _0024YVb(BattleRecord _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProBattleRecord proBattleRecord = new ProBattleRecord();
		proBattleRecord.Sign = _1.m_sign;
		proBattleRecord.BattleType = (int)_1.m_battleType;
		proBattleRecord.Version = _1.m_version;
		proBattleRecord.RandomSeed = _1.m_randomSeed;
		proBattleRecord.WinTeamType = (int)(_1.m_winTeam.HasValue ? _1.m_winTeam.Value : ((BattleTeamType)(-1)));
		proBattleRecord.IsAllAlive = _1.m_isAllAlive;
		proBattleRecord.BattleCampOfGiveUp = (int)_1.m_battleCampOfGiveUp;
		proBattleRecord.BattleSceneId = _1.m_battleSceneId;
		proBattleRecord.Star = _1.m_star;
		proBattleRecord.TreasureBoxIds.AddRange(_1.m_treasureBoxIds);
		proBattleRecord.AchievementIds.AddRange(_1.m_achievements);
		proBattleRecord.KillEnemys.AddRange(_1.m_attackerKillEnemyList);
		foreach (PlayerTeamBattleFormationInfo playerFormation in _1.m_playerFormationList)
		{
			proBattleRecord.PlayerTeamBattleFormations.Add(_0024Gwb(playerFormation));
		}
		foreach (FightCmd item in _1._0024Xeb())
		{
			proBattleRecord.FightCmdList.Add(_0024zVb(item));
		}
		proBattleRecord.IsGiveUp = _1.m_isGiveUp;
		proBattleRecord.BattleState = _1.m_battleState;
		foreach (BattleControlType controlType in _1.m_controlTypes)
		{
			proBattleRecord.ControlTypes.Add((int)controlType);
		}
		proBattleRecord.AttackBattleAssist.AddRange(_1.m_attackCampBattleAssist);
		proBattleRecord.DefendBattleAssist.AddRange(_1.m_defendCampBattleAssist);
		foreach (ParticularBufInfo attackCampParticularBufInfo in _1.m_attackCampParticularBufInfos)
		{
			proBattleRecord.AttckCampParticularBufInfos.Add(_0024vwb(attackCampParticularBufInfo));
		}
		foreach (ParticularBufInfo defendCampParticularBufInfo in _1.m_defendCampParticularBufInfos)
		{
			proBattleRecord.DefendCampParticularBufInfos.Add(_0024vwb(defendCampParticularBufInfo));
		}
		foreach (PlayerEnvironmentInfo playerEnvironmentInfo in _1.m_playerEnvironmentInfos)
		{
			proBattleRecord.PlayerEnvInfos.Add(_0024wwb(playerEnvironmentInfo));
		}
		if (_1 is ArenaBattleReport)
		{
			ArenaBattleReport arenaBattleReport = _1 as ArenaBattleReport;
			proBattleRecord.ReportInfo = _0024jVb(arenaBattleReport.ReportInfo);
		}
		proBattleRecord.EventTriggerIds.AddRange(_1.m_eventTriggerIds);
		proBattleRecord.CtxPrarms.AddRange(_1.m_ctxParams);
		if (_1.m_extraInfo != null)
		{
			proBattleRecord.ExtraInfoType = _1.m_extraInfo._0024CCd();
			if (proBattleRecord.ExtraInfoType == 1)
			{
				ProBattleRecordBanPickExtraInfo proBattleRecordBanPickExtraInfo = _0024ICB(_1.m_extraInfo as BattleRecordBanPickExtraInfo);
				if (proBattleRecordBanPickExtraInfo != null)
				{
					proBattleRecord.ExtraInfo = proBattleRecordBanPickExtraInfo.ToByteArray();
				}
			}
			else if (proBattleRecord.ExtraInfoType == 2)
			{
				ProBattleRecordSBSectExtraInfo proBattleRecordSBSectExtraInfo = _0024Bwb(_1.m_extraInfo as BattleRecordSBSectExtraInfo);
				if (proBattleRecordSBSectExtraInfo != null)
				{
					proBattleRecord.ExtraInfo = proBattleRecordSBSectExtraInfo.ToByteArray();
				}
			}
			else if (proBattleRecord.ExtraInfoType == 3)
			{
				ProBattleRecordSouShenCardExtraInfo proBattleRecordSouShenCardExtraInfo = _0024jEB(_1.m_extraInfo as BattleRecordSouShenCardExtraInfo);
				if (proBattleRecordSouShenCardExtraInfo != null)
				{
					proBattleRecord.ExtraInfo = proBattleRecordSouShenCardExtraInfo.ToByteArray();
				}
			}
			else if (proBattleRecord.ExtraInfoType == 4)
			{
				ProBattleRecordPVPGradeExtraInfo proBattleRecordPVPGradeExtraInfo = _0024HCB(_1.m_extraInfo as BattleRecordPVPGradeExtraInfo);
				if (proBattleRecordPVPGradeExtraInfo != null)
				{
					proBattleRecord.ExtraInfo = proBattleRecordPVPGradeExtraInfo.ToByteArray();
				}
			}
			else if (proBattleRecord.ExtraInfoType == 5)
			{
				ProBattleRecordRelicExtraInfo proBattleRecordRelicExtraInfo = _0024sdB(_1.m_extraInfo as BattleRecordRelicExtraInfo);
				if (proBattleRecordRelicExtraInfo != null)
				{
					proBattleRecord.ExtraInfo = proBattleRecordRelicExtraInfo.ToByteArray();
				}
			}
			else if (proBattleRecord.ExtraInfoType == 6)
			{
				ProBattleRecordCTriditionalStyleExtraInfo proBattleRecordCTriditionalStyleExtraInfo = _0024BXb(_1.m_extraInfo as BattleRecordCTriditionalStyleExtraInfo);
				if (proBattleRecordCTriditionalStyleExtraInfo != null)
				{
					proBattleRecord.ExtraInfo = proBattleRecordCTriditionalStyleExtraInfo.ToByteArray();
				}
			}
			else if (proBattleRecord.ExtraInfoType == 7)
			{
				ProBattleRecordGDTribulationExtraInfo proBattleRecordGDTribulationExtraInfo = _0024zZb(_1.m_extraInfo as BattleRecordGDTribulationExtraInfo);
				if (proBattleRecordGDTribulationExtraInfo != null)
				{
					proBattleRecord.ExtraInfo = proBattleRecordGDTribulationExtraInfo.ToByteArray();
				}
			}
			else if (proBattleRecord.ExtraInfoType == 8)
			{
				ProBattleRecordSixXuanXuExtraInfo proBattleRecordSixXuanXuExtraInfo = _0024Cwb(_1.m_extraInfo as BattleRecordSixXuanXuExtraInfo);
				if (proBattleRecordSixXuanXuExtraInfo != null)
				{
					proBattleRecord.ExtraInfo = proBattleRecordSixXuanXuExtraInfo.ToByteArray();
				}
			}
		}
		foreach (KeyValuePair<int, int> item2 in _1.m_actorId2HpRemainPercent)
		{
			proBattleRecord.ActorId2HpRemainPercent.Add(_0024kYb(item2));
		}
		foreach (KeyValuePair<int, int> item3 in _1.m_charId2HpRemainPercent)
		{
			proBattleRecord.CharId2HpRemainPercent.Add(_0024kYb(item3));
		}
		foreach (KeyValuePair<int, int> item4 in _1.m_actorId2HpRemainValue)
		{
			proBattleRecord.ActorId2HpRemainValue.Add(_0024kYb(item4));
		}
		foreach (KeyValuePair<int, int> item5 in _1.m_charId2HpRemainValue)
		{
			proBattleRecord.CharId2HpRemainValue.Add(_0024kYb(item5));
		}
		proBattleRecord.PlayerControlNPCByGM = _1.m_playerControlNPCByGM;
		proBattleRecord.BattleTurnCount = _1.m_battleTurnCount;
		return proBattleRecord;
	}

	public static ProFightCmd _0024zVb(FightCmd _1)
	{
		ProFightCmd proFightCmd = new ProFightCmd();
		proFightCmd.ActorId = _1.m_actorId;
		proFightCmd.CmdType = (int)_1.m_cmdType;
		proFightCmd.MoveLocation = _0024Ewb(_1.m_moveTo);
		proFightCmd.Param1 = _1.m_param1;
		proFightCmd.Param2 = _1.m_param2;
		proFightCmd.Param3 = _1.m_param3;
		proFightCmd.Param4 = _1.m_param4;
		proFightCmd.ParamList.AddRange(_1.m_paramList);
		proFightCmd.StrParam = _1.m_strParam;
		proFightCmd.ExtraInfo = _0024awb(_1.m_extraInfo);
		return proFightCmd;
	}

	public static FightCmd _0024ZVb(ProFightCmd _1)
	{
		FightCmd fightCmd = new FightCmd();
		fightCmd.m_actorId = _1.ActorId;
		fightCmd.m_cmdType = (FightCmdType)_1.CmdType;
		fightCmd.m_moveTo = _0024ewb(_1.MoveLocation);
		fightCmd.m_param1 = _1.Param1;
		fightCmd.m_param2 = _1.Param2;
		fightCmd.m_param3 = _1.Param3;
		fightCmd.m_param4 = _1.Param4;
		fightCmd.m_paramList.AddRange(_1.ParamList);
		fightCmd.m_strParam = _1.StrParam;
		fightCmd.m_extraInfo = _0024Awb(_1.ExtraInfo);
		return fightCmd;
	}

	public static ProFightCmdExtraInfo _0024awb(FightCmdExtraInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProFightCmdExtraInfo
		{
			BattleTeamType = (int)_1.m_battleTeamType,
			CurTurn = _1.m_curTurn,
			IsForce = _1.m_isForce
		};
	}

	public static FightCmdExtraInfo _0024Awb(ProFightCmdExtraInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new FightCmdExtraInfo
		{
			m_battleTeamType = (BattleTeamType)_1.BattleTeamType,
			m_curTurn = _1.CurTurn,
			m_isForce = _1.IsForce
		};
	}

	public static BattleRecordSBSectExtraInfo _0024bwb(ProBattleRecordSBSectExtraInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BattleRecordSBSectExtraInfo battleRecordSBSectExtraInfo = new BattleRecordSBSectExtraInfo();
		if (_1.DefenceOrgans != null)
		{
			foreach (ProSBSectDefenceOrganInfo defenceOrgan in _1.DefenceOrgans)
			{
				battleRecordSBSectExtraInfo.m_defenceOrgans.Add(_0024SDB(defenceOrgan));
			}
		}
		return battleRecordSBSectExtraInfo;
	}

	public static ProBattleRecordSBSectExtraInfo _0024Bwb(BattleRecordSBSectExtraInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProBattleRecordSBSectExtraInfo proBattleRecordSBSectExtraInfo = new ProBattleRecordSBSectExtraInfo();
		if (_1.m_defenceOrgans != null)
		{
			foreach (SBSectDefenceOrganInfo defenceOrgan in _1.m_defenceOrgans)
			{
				proBattleRecordSBSectExtraInfo.DefenceOrgans.Add(_0024tDB(defenceOrgan));
			}
		}
		return proBattleRecordSBSectExtraInfo;
	}

	public static BattleRecordSixXuanXuExtraInfo _0024cwb(ProBattleRecordSixXuanXuExtraInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BattleRecordSixXuanXuExtraInfo battleRecordSixXuanXuExtraInfo = new BattleRecordSixXuanXuExtraInfo();
		battleRecordSixXuanXuExtraInfo.m_entryId = _1.EntryId;
		battleRecordSixXuanXuExtraInfo.m_levelId = _1.LevelId;
		battleRecordSixXuanXuExtraInfo.m_talismanIds.AddRange(_1.TalismanIds);
		return battleRecordSixXuanXuExtraInfo;
	}

	public static ProBattleRecordSixXuanXuExtraInfo _0024Cwb(BattleRecordSixXuanXuExtraInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProBattleRecordSixXuanXuExtraInfo proBattleRecordSixXuanXuExtraInfo = new ProBattleRecordSixXuanXuExtraInfo();
		proBattleRecordSixXuanXuExtraInfo.EntryId = _1.m_entryId;
		proBattleRecordSixXuanXuExtraInfo.LevelId = _1.m_levelId;
		proBattleRecordSixXuanXuExtraInfo.TalismanIds.AddRange(_1.m_talismanIds);
		return proBattleRecordSixXuanXuExtraInfo;
	}

	public static BattleBeginInfo _0024dwb(ProBattleBeginInfo _1)
	{
		return new BattleBeginInfo
		{
			m_randomSeed = _1.RandomSeed
		};
	}

	public static ProBattleBeginInfo _0024Dwb(BattleBeginInfo _1)
	{
		return new ProBattleBeginInfo
		{
			RandomSeed = _1.m_randomSeed
		};
	}

	public static Grid2D _0024ewb(ProGrid2D _1)
	{
		return new Grid2D(_1.X, _1.Y);
	}

	public static ProGrid2D _0024Ewb(Grid2D _1)
	{
		return new ProGrid2D
		{
			X = _1.m_x,
			Y = _1.m_y
		};
	}

	public static List<PlayerTeamBattleFormationInfo> _0024fwb(IEnumerable<ProPlayerTeamBattleFormationInfo> _1)
	{
		List<PlayerTeamBattleFormationInfo> list = new List<PlayerTeamBattleFormationInfo>(_1.Count());
		foreach (ProPlayerTeamBattleFormationInfo item in _1)
		{
			list.Add(_0024gwb(item));
		}
		return list;
	}

	public static IEnumerable<ProPlayerTeamBattleFormationInfo> _0024Fwb(IEnumerable<PlayerTeamBattleFormationInfo> _1)
	{
		List<ProPlayerTeamBattleFormationInfo> list = new List<ProPlayerTeamBattleFormationInfo>(_1.Count());
		foreach (PlayerTeamBattleFormationInfo item in _1)
		{
			list.Add(_0024Gwb(item));
		}
		return list;
	}

	public static PlayerTeamBattleFormationInfo _0024gwb(ProPlayerTeamBattleFormationInfo _1)
	{
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = new PlayerTeamBattleFormationInfo();
		playerTeamBattleFormationInfo.m_playerCtxKey = _1.PlayerCtxKey;
		foreach (ProPlayerTeamBattleFormationMember formationItem in _1.FormationItems)
		{
			playerTeamBattleFormationInfo.m_members.Add(_0024iwb(formationItem));
		}
		foreach (ProPlayerTeamBattleFormationFaBaoItem formationFaBaoItem in _1.FormationFaBaoItems)
		{
			playerTeamBattleFormationInfo.m_fabaoItems.Add(_0024kwb(formationFaBaoItem));
		}
		foreach (ProPlayerTeamBattleFormationReInforceItem formationReInforceItem in _1.FormationReInforceItems)
		{
			playerTeamBattleFormationInfo.m_reforceItems.Add(_0024Mwb(formationReInforceItem));
		}
		playerTeamBattleFormationInfo.m_huanShouItem = _0024lwb(_1.HuanShouItem);
		playerTeamBattleFormationInfo.m_cardGroupInfo = _0024BEB(_1.CardGroupInfo);
		playerTeamBattleFormationInfo.m_souShenNPCMonsterRefinerId = _1.SouShenNPCMonsterRefinerId;
		foreach (ProXiyouRelicInfo item2 in _1.XiyouRelicInfo)
		{
			XiyouRelicInfo item = _0024XgB(item2);
			playerTeamBattleFormationInfo.m_xiyouRelicInfos.Add(item);
		}
		playerTeamBattleFormationInfo.m_battleCamp = (BattleCamp)_1.BattleCamp;
		playerTeamBattleFormationInfo.m_controllerId = (ControllerId)_1.ControllerId;
		playerTeamBattleFormationInfo.m_playerInfo = _0024hwb(_1.PlayerInfo);
		playerTeamBattleFormationInfo.IsRealPlayer = _1.IsRealPlayer;
		playerTeamBattleFormationInfo.m_initBattleAssist = _1.InitBattleAssist;
		playerTeamBattleFormationInfo.m_fabaoRuleId = _1.FaBaoRuleId;
		playerTeamBattleFormationInfo.m_fabaoCarryId = _1.FabaoCarryId;
		playerTeamBattleFormationInfo.m_fabaoAttachEnergyId = _1.FabaoAttachEnergyId;
		foreach (ProDictionary item3 in _1.FabaoCustomized)
		{
			playerTeamBattleFormationInfo.m_fabaoCustomized.set_Item(item3.Key, item3.Value);
		}
		return playerTeamBattleFormationInfo;
	}

	public static ProPlayerTeamBattleFormationInfo _0024Gwb(PlayerTeamBattleFormationInfo _1)
	{
		ProPlayerTeamBattleFormationInfo proPlayerTeamBattleFormationInfo = new ProPlayerTeamBattleFormationInfo();
		proPlayerTeamBattleFormationInfo.PlayerCtxKey = _1.m_playerCtxKey;
		foreach (PlayerTeamBattleFormationInfo.Item member in _1.m_members)
		{
			proPlayerTeamBattleFormationInfo.FormationItems.Add(_0024jwb(member));
		}
		foreach (PlayerTeamBattleFormationInfo.FaBaoItem fabaoItem in _1.m_fabaoItems)
		{
			proPlayerTeamBattleFormationInfo.FormationFaBaoItems.Add(_0024Kwb(fabaoItem));
		}
		foreach (PlayerTeamBattleFormationInfo.ReInforceItem reforceItem in _1.m_reforceItems)
		{
			proPlayerTeamBattleFormationInfo.FormationReInforceItems.Add(_0024nwb(reforceItem));
		}
		proPlayerTeamBattleFormationInfo.HuanShouItem = _0024Lwb(_1.m_huanShouItem);
		proPlayerTeamBattleFormationInfo.CardGroupInfo = _0024cEB(_1.m_cardGroupInfo);
		proPlayerTeamBattleFormationInfo.SouShenNPCMonsterRefinerId = _1.m_souShenNPCMonsterRefinerId;
		foreach (XiyouRelicInfo xiyouRelicInfo in _1.m_xiyouRelicInfos)
		{
			ProXiyouRelicInfo item = _0024xgB(xiyouRelicInfo);
			proPlayerTeamBattleFormationInfo.XiyouRelicInfo.Add(item);
		}
		proPlayerTeamBattleFormationInfo.BattleCamp = (int)_1.m_battleCamp;
		proPlayerTeamBattleFormationInfo.ControllerId = (int)_1.m_controllerId;
		proPlayerTeamBattleFormationInfo.PlayerInfo = _0024Hwb(_1.m_playerInfo);
		proPlayerTeamBattleFormationInfo.IsRealPlayer = _1.IsRealPlayer;
		proPlayerTeamBattleFormationInfo.InitBattleAssist = _1.m_initBattleAssist;
		proPlayerTeamBattleFormationInfo.FaBaoRuleId = _1.m_fabaoRuleId;
		proPlayerTeamBattleFormationInfo.FabaoCarryId = _1.m_fabaoCarryId;
		proPlayerTeamBattleFormationInfo.FabaoAttachEnergyId = _1.m_fabaoAttachEnergyId;
		foreach (KeyValuePair<int, int> item3 in _1.m_fabaoCustomized)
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

	public static FormationPlayerInfo _0024hwb(ProFormationPlayerInfo _1)
	{
		FormationPlayerInfo formationPlayerInfo = new FormationPlayerInfo();
		formationPlayerInfo.UserId = _1.UserId;
		formationPlayerInfo.Name = _1.Name;
		formationPlayerInfo.Level = _1.Level;
		formationPlayerInfo.HeadIcon = _1.HeadIcon;
		formationPlayerInfo.EquipTitleId = _1.EquipTitleId;
		formationPlayerInfo.BattleShowIcon = _1.BattleShowIcon;
		formationPlayerInfo.AchieveTagIds.AddRange(_1.AchieveTagIds);
		return formationPlayerInfo;
	}

	public static ProFormationPlayerInfo _0024Hwb(FormationPlayerInfo _1)
	{
		ProFormationPlayerInfo proFormationPlayerInfo = new ProFormationPlayerInfo();
		proFormationPlayerInfo.UserId = _1.UserId;
		proFormationPlayerInfo.Name = _1.Name;
		proFormationPlayerInfo.Level = _1.Level;
		proFormationPlayerInfo.HeadIcon = _1.HeadIcon;
		proFormationPlayerInfo.EquipTitleId = _1.EquipTitleId;
		proFormationPlayerInfo.BattleShowIcon = _1.BattleShowIcon;
		proFormationPlayerInfo.AchieveTagIds.AddRange(_1.AchieveTagIds);
		return proFormationPlayerInfo;
	}

	public static PlayerTeamBattleFormationInfo.Item _0024iwb(ProPlayerTeamBattleFormationMember _1)
	{
		PlayerTeamBattleFormationInfo.Item item = new PlayerTeamBattleFormationInfo.Item();
		item.m_actorId = _1.ActorId;
		item.m_charIntanceInfo = _0024Pwb(_1.CharInstanceInfo);
		if (_1.Location != null)
		{
			item.m_location = _0024ewb(_1.Location);
		}
		item.m_actionValue = _1.ActionValue;
		item.m_aiTacticId = _1.AiTacticId;
		return item;
	}

	public static List<PlayerTeamBattleFormationInfo.Item> _0024Iwb(IEnumerable<ProPlayerTeamBattleFormationMember> _1)
	{
		List<PlayerTeamBattleFormationInfo.Item> list = new List<PlayerTeamBattleFormationInfo.Item>();
		foreach (ProPlayerTeamBattleFormationMember item in _1)
		{
			list.Add(_0024iwb(item));
		}
		return list;
	}

	public static ProPlayerTeamBattleFormationMember _0024jwb(PlayerTeamBattleFormationInfo.Item _1)
	{
		ProPlayerTeamBattleFormationMember proPlayerTeamBattleFormationMember = new ProPlayerTeamBattleFormationMember();
		proPlayerTeamBattleFormationMember.ActorId = _1.m_actorId;
		proPlayerTeamBattleFormationMember.CharInstanceInfo = _0024Owb(_1.m_charIntanceInfo);
		if (_1.m_location.HasValue)
		{
			proPlayerTeamBattleFormationMember.Location = _0024Ewb(_1.m_location.Value);
		}
		proPlayerTeamBattleFormationMember.ActionValue = _1.m_actionValue;
		proPlayerTeamBattleFormationMember.AiTacticId = _1.m_aiTacticId;
		return proPlayerTeamBattleFormationMember;
	}

	public static List<PlayerTeamBattleFormationInfo.FaBaoItem> _0024Jwb(IEnumerable<ProPlayerTeamBattleFormationFaBaoItem> _1)
	{
		List<PlayerTeamBattleFormationInfo.FaBaoItem> list = new List<PlayerTeamBattleFormationInfo.FaBaoItem>();
		foreach (ProPlayerTeamBattleFormationFaBaoItem item in _1)
		{
			list.Add(_0024kwb(item));
		}
		return list;
	}

	public static PlayerTeamBattleFormationInfo.FaBaoItem _0024kwb(ProPlayerTeamBattleFormationFaBaoItem _1)
	{
		return new PlayerTeamBattleFormationInfo.FaBaoItem
		{
			m_actorId = _1.ActorId,
			m_slotId = _1.SlotId,
			m_faBaoInstanceInfo = _0024Szb(_1.FaBaoInstanceInfo)
		};
	}

	public static ProPlayerTeamBattleFormationFaBaoItem _0024Kwb(PlayerTeamBattleFormationInfo.FaBaoItem _1)
	{
		return new ProPlayerTeamBattleFormationFaBaoItem
		{
			ActorId = _1.m_actorId,
			SlotId = _1.m_slotId,
			FaBaoInstanceInfo = _0024tzb(_1.m_faBaoInstanceInfo)
		};
	}

	public static PlayerTeamBattleFormationInfo.HuanShouItem _0024lwb(ProPlayerTeamBattleFormationHuanShouItem _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new PlayerTeamBattleFormationInfo.HuanShouItem
		{
			m_prefabIndex = _1.PrefabIndex,
			m_huanShouInstanceInfo = _0024oeB(_1.HuanShouInstanceInfo)
		};
	}

	public static ProPlayerTeamBattleFormationHuanShouItem _0024Lwb(PlayerTeamBattleFormationInfo.HuanShouItem _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProPlayerTeamBattleFormationHuanShouItem
		{
			PrefabIndex = _1.m_prefabIndex,
			HuanShouInstanceInfo = _0024OeB(_1.m_huanShouInstanceInfo)
		};
	}

	public static List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024mwb(IEnumerable<ProPlayerTeamBattleFormationReInforceItem> _1)
	{
		List<PlayerTeamBattleFormationInfo.ReInforceItem> list = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
		foreach (ProPlayerTeamBattleFormationReInforceItem item in _1)
		{
			list.Add(_0024Mwb(item));
		}
		return list;
	}

	public static PlayerTeamBattleFormationInfo.ReInforceItem _0024Mwb(ProPlayerTeamBattleFormationReInforceItem _1)
	{
		return new PlayerTeamBattleFormationInfo.ReInforceItem
		{
			m_charId = _1.CharId,
			m_skinId = _1.SkinId,
			m_star = _1.Star,
			m_skillId = _1.SkillId
		};
	}

	public static ProPlayerTeamBattleFormationReInforceItem _0024nwb(PlayerTeamBattleFormationInfo.ReInforceItem _1)
	{
		return new ProPlayerTeamBattleFormationReInforceItem
		{
			CharId = _1.m_charId,
			SkinId = _1.m_skinId,
			Star = _1.m_star,
			SkillId = _1.m_skillId
		};
	}

	public static ProCharacterStargazingStepInstanceInfo _0024Nwb(CharacterStargazingStepInfo _1)
	{
		return new ProCharacterStargazingStepInstanceInfo
		{
			StepId = _1.StepId,
			Level = _1.Level
		};
	}

	public static CharacterStargazingStepInfo _0024owb(ProCharacterStargazingStepInstanceInfo _1)
	{
		return new CharacterStargazingStepInfo
		{
			StepId = _1.StepId,
			Level = _1.Level
		};
	}

	public static ProCharInstanceInfo _0024Owb(CharInstanceInfo _1)
	{
		ProCharInstanceInfo proCharInstanceInfo = new ProCharInstanceInfo();
		proCharInstanceInfo.BtName = _1.m_btName;
		proCharInstanceInfo.CharId = _1.m_charId;
		proCharInstanceInfo.HpPercent = _1.m_hpPercent;
		proCharInstanceInfo.HpValue = _1.m_hpValue;
		proCharInstanceInfo.Level = _1.m_level;
		proCharInstanceInfo.Star = _1.m_star;
		proCharInstanceInfo.CurrentKillEffectId = _1.m_currentKillEffectId;
		proCharInstanceInfo.CurrentSkinId = _1.m_currentSkin;
		proCharInstanceInfo.CurrentSkillEffectId = _1.m_currentSkillEffectId;
		proCharInstanceInfo.BattlePower = _1.m_battlePower;
		proCharInstanceInfo.InnerPowerMain = _1.m_innerPowerInfo.Branch2Level.get_Item(InnerPowerBranch.InnerPowerBranch_Main);
		proCharInstanceInfo.InnerPowerSupport1 = _1.m_innerPowerInfo.Branch2Level.get_Item(InnerPowerBranch.InnerPowerBranch_Support1);
		proCharInstanceInfo.InnerPowerSupport2 = _1.m_innerPowerInfo.Branch2Level.get_Item(InnerPowerBranch.InnerPowerBranch_Support2);
		proCharInstanceInfo.InnerForceInfo = _0024lWb(_1.m_innerPowerInfo.InnerForceInfo);
		proCharInstanceInfo.SkillIds.AddRange(_1.m_selectedSkillIds);
		proCharInstanceInfo.PassiveSkillIds.AddRange(_1.m_selectedPassiveSkillIds);
		proCharInstanceInfo.ReInforceIds.AddRange(_1.m_reinforceIds);
		if (_1.m_weapon != null)
		{
			proCharInstanceInfo.Weapon = _0024Qwb(_1.m_weapon);
		}
		if (_1.m_equips != null)
		{
			foreach (CharacterEquipInstanceInfo equip in _1.m_equips)
			{
				ProCharacterEquipInstanceInfo item = _0024Rwb(equip);
				proCharInstanceInfo.Equips.Add(item);
			}
		}
		proCharInstanceInfo.StargazingInfos.AddRange(_1.m_stargazingInfos.Select((CharacterStargazingStepInfo characterStargazingStepInfo) => new ProCharacterStargazingStepInstanceInfo
		{
			StepId = characterStargazingStepInfo.StepId,
			Level = characterStargazingStepInfo.Level
		}));
		proCharInstanceInfo.BigStarStepInfos.AddRange(_1.m_bigStarStepInfos.Select((CharacterStargazingStepInfo characterStargazingStepInfo) => new ProCharacterStargazingStepInstanceInfo
		{
			StepId = characterStargazingStepInfo.StepId,
			Level = characterStargazingStepInfo.Level
		}));
		proCharInstanceInfo.SelectBigStarStepId = _1.m_selectBigStarStepId;
		foreach (CharacterFetterInfo fettersInfo in _1.m_fettersInfos)
		{
			ProCharacterFetterInfo proCharacterFetterInfo = new ProCharacterFetterInfo
			{
				FetterGroupId = fettersInfo.FetterGroupId
			};
			proCharacterFetterInfo.StarIndex = fettersInfo.StarIndex;
			proCharacterFetterInfo.StargazingIndex = fettersInfo.StargazingIndex;
			proCharInstanceInfo.FetterInfos.Add(proCharacterFetterInfo);
		}
		proCharInstanceInfo.StarCrystalInfo = _0024iWb(_1.m_starCrystalInfo);
		proCharInstanceInfo.DivineWeaponUnitInfos.AddRange(_0024jWb(_1.m_divineWeaponUnitInfo));
		proCharInstanceInfo.IsBasicInfo = _1.m_isBasicInfo;
		proCharInstanceInfo.GodDemonInfo = _0024nWb(_1.GodDemonInfo);
		proCharInstanceInfo.SourceFrom = (int)_1.SourceFrom;
		proCharInstanceInfo.PVPBloodTitleId = _1.PVPBloodTitleId;
		return proCharInstanceInfo;
	}

	public static ProCharInstanceInfo _0024pwb(CharInstanceInfo _1)
	{
		return new ProCharInstanceInfo
		{
			CharId = _1.m_charId,
			Level = _1.m_level,
			CurrentSkinId = _1.m_currentSkin,
			CurrentKillEffectId = _1.m_currentKillEffectId,
			CurrentSkillEffectId = _1.m_currentSkillEffectId,
			Star = _1.m_star,
			IsBasicInfo = true,
			SourceFrom = (int)_1.SourceFrom,
			PVPBloodTitleId = _1.PVPBloodTitleId,
			GodDemonInfo = _0024nWb(_1.GodDemonInfo)
		};
	}

	public static CharInstanceInfo _0024Pwb(ProCharInstanceInfo _1)
	{
		CharInstanceInfo charInstanceInfo = new CharInstanceInfo();
		charInstanceInfo.m_btName = _1.BtName;
		charInstanceInfo.m_charId = _1.CharId;
		charInstanceInfo.m_hpPercent = _1.HpPercent;
		charInstanceInfo.m_hpValue = _1.HpValue;
		charInstanceInfo.m_level = _1.Level;
		charInstanceInfo.m_star = _1.Star;
		charInstanceInfo.m_currentKillEffectId = _1.CurrentKillEffectId;
		charInstanceInfo.m_currentSkin = _1.CurrentSkinId;
		charInstanceInfo.m_currentSkillEffectId = _1.CurrentSkillEffectId;
		charInstanceInfo.m_battlePower = _1.BattlePower;
		charInstanceInfo.m_selectedSkillIds.AddRange(_1.SkillIds);
		charInstanceInfo.m_selectedPassiveSkillIds.AddRange(_1.PassiveSkillIds);
		charInstanceInfo.m_reinforceIds.AddRange(_1.ReInforceIds);
		if (_1.Weapon != null)
		{
			charInstanceInfo.m_weapon = _0024qwb(_1.Weapon);
		}
		charInstanceInfo.m_innerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Main, _1.InnerPowerMain);
		charInstanceInfo.m_innerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Support1, _1.InnerPowerSupport1);
		charInstanceInfo.m_innerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Support2, _1.InnerPowerSupport2);
		if (_1.InnerForceInfo != null)
		{
			charInstanceInfo.m_innerPowerInfo.InnerForceInfo = _0024LWb(_1.InnerForceInfo);
		}
		if (_1.Equips != null)
		{
			foreach (ProCharacterEquipInstanceInfo equip in _1.Equips)
			{
				CharacterEquipInstanceInfo item = _0024rwb(equip);
				charInstanceInfo.m_equips.Add(item);
			}
		}
		if (_1.StargazingInfos != null)
		{
			charInstanceInfo.m_stargazingInfos.AddRange(_1.StargazingInfos.Select((ProCharacterStargazingStepInstanceInfo proCharacterStargazingStepInstanceInfo) => new CharacterStargazingStepInfo
			{
				StepId = proCharacterStargazingStepInstanceInfo.StepId,
				Level = proCharacterStargazingStepInstanceInfo.Level
			}));
		}
		if (_1.BigStarStepInfos != null)
		{
			charInstanceInfo.m_bigStarStepInfos.AddRange(_1.BigStarStepInfos.Select((ProCharacterStargazingStepInstanceInfo proCharacterStargazingStepInstanceInfo) => new CharacterStargazingStepInfo
			{
				StepId = proCharacterStargazingStepInstanceInfo.StepId,
				Level = proCharacterStargazingStepInstanceInfo.Level
			}));
		}
		charInstanceInfo.m_selectBigStarStepId = _1.SelectBigStarStepId;
		foreach (ProCharacterFetterInfo fetterInfo in _1.FetterInfos)
		{
			CharacterFetterInfo characterFetterInfo = new CharacterFetterInfo
			{
				FetterGroupId = fetterInfo.FetterGroupId
			};
			characterFetterInfo.StarIndex = fetterInfo.StarIndex;
			characterFetterInfo.StargazingIndex = fetterInfo.StargazingIndex;
			charInstanceInfo.m_fettersInfos.Add(characterFetterInfo);
		}
		if (_1.StarCrystalInfo != null)
		{
			charInstanceInfo.m_starCrystalInfo = _0024IWb(_1.StarCrystalInfo);
		}
		if (_1.DivineWeaponUnitInfos != null)
		{
			charInstanceInfo.m_divineWeaponUnitInfo = _0024JWb(_1.DivineWeaponUnitInfos);
		}
		charInstanceInfo.m_isBasicInfo = _1.IsBasicInfo;
		charInstanceInfo.GodDemonInfo = _0024NWb(_1.GodDemonInfo);
		charInstanceInfo.SourceFrom = (CharInstanceSourceFrom)_1.SourceFrom;
		charInstanceInfo.PVPBloodTitleId = _1.PVPBloodTitleId;
		return charInstanceInfo;
	}

	public static WeaponInstanceInfo _0024qwb(ProWeaponInstanceInfo _1)
	{
		WeaponInstanceInfo weaponInstanceInfo = new WeaponInstanceInfo(_1.Charid);
		weaponInstanceInfo.WeaponId = _1.WeaponId;
		weaponInstanceInfo.EnhanceLevel = _1.EnhanceLevel;
		weaponInstanceInfo.SoulItemInfos[0] = _0024MVb(_1.Soul1) as SoulItemInfo;
		weaponInstanceInfo.SoulItemInfos[1] = _0024MVb(_1.Soul2) as SoulItemInfo;
		weaponInstanceInfo.SoulItemInfos[2] = _0024MVb(_1.Soul3) as SoulItemInfo;
		weaponInstanceInfo.Grade = _1.Grade;
		if (_1.OutSideEnhanceInfo != null)
		{
			weaponInstanceInfo.OutSideEnhance = new WeaponOutSideEnhanceInstanceInfo
			{
				Source = (GameFunctionType)_1.OutSideEnhanceInfo.Source
			};
			foreach (ProDictionary item in _1.OutSideEnhanceInfo.SourceExtInfo)
			{
				weaponInstanceInfo.OutSideEnhance.SourceExtInfo.Add(item.Key, item.Value);
			}
			if (_1.OutSideEnhanceInfo.BufIds.Count > 0)
			{
				weaponInstanceInfo.OutSideEnhance.BufIds.AddRange(_1.OutSideEnhanceInfo.BufIds);
			}
		}
		return weaponInstanceInfo;
	}

	public static ProWeaponInstanceInfo _0024Qwb(WeaponInstanceInfo _1)
	{
		ProWeaponInstanceInfo proWeaponInstanceInfo = new ProWeaponInstanceInfo();
		proWeaponInstanceInfo.Charid = _1.CharId;
		proWeaponInstanceInfo.WeaponId = _1.WeaponId;
		proWeaponInstanceInfo.EnhanceLevel = _1.EnhanceLevel;
		proWeaponInstanceInfo.Soul1 = _0024nVb(_1.SoulItemInfos[0]);
		proWeaponInstanceInfo.Soul2 = _0024nVb(_1.SoulItemInfos[1]);
		proWeaponInstanceInfo.Soul3 = _0024nVb(_1.SoulItemInfos[2]);
		proWeaponInstanceInfo.Grade = _1.Grade;
		if (_1.OutSideEnhance != null)
		{
			proWeaponInstanceInfo.OutSideEnhanceInfo = new ProWeaponOutSideEnhanceInfo
			{
				Source = (int)_1.OutSideEnhance.Source
			};
			foreach (KeyValuePair<int, int> item2 in _1.OutSideEnhance.SourceExtInfo)
			{
				ProDictionary item = new ProDictionary
				{
					Key = item2.Key,
					Value = item2.Value
				};
				proWeaponInstanceInfo.OutSideEnhanceInfo.SourceExtInfo.Add(item);
			}
			if (_1.OutSideEnhance.BufIds.Count > 0)
			{
				proWeaponInstanceInfo.OutSideEnhanceInfo.BufIds.AddRange(_1.OutSideEnhance.BufIds);
			}
		}
		return proWeaponInstanceInfo;
	}

	public static CharacterEquipInstanceInfo _0024rwb(ProCharacterEquipInstanceInfo _1)
	{
		return new CharacterEquipInstanceInfo(_1.CharId, (CharacterEquipType)_1.EquipType)
		{
			m_scrollInfo = (_0024MVb(_1.ScrollInfo) as InstanceBagItem),
			m_section = _1.Section
		};
	}

	public static ProCharacterEquipInstanceInfo _0024Rwb(CharacterEquipInstanceInfo _1)
	{
		return new ProCharacterEquipInstanceInfo
		{
			CharId = _1.m_charId,
			EquipType = (int)_1.m_equipType,
			Section = _1.m_section,
			ScrollInfo = _0024nVb(_1.m_scrollInfo)
		};
	}

	public static ProBattleProcessInfo _0024swb(BattleProcessInfo _1)
	{
		ProBattleProcessInfo proBattleProcessInfo = new ProBattleProcessInfo();
		proBattleProcessInfo.BattleType = (int)_1.m_battleType;
		for (int i = 0; i < _1.m_params.Length; i++)
		{
			proBattleProcessInfo.Params.Add(_1.m_params[i]);
		}
		proBattleProcessInfo.RandomSeed = _1.m_randomSeed;
		proBattleProcessInfo.ControllerId = (int)_1.m_controllerId;
		if (_1.m_friendAidBattleInfo != null)
		{
			proBattleProcessInfo.FriendAidBattleInfo = _0024twb(_1.m_friendAidBattleInfo);
		}
		if (_1.m_botGameAidBattleInfo != null)
		{
			foreach (BotGameAidBattleInfo item in _1.m_botGameAidBattleInfo)
			{
				ProBotGameAidBattleInfo proBotGameAidBattleInfo = _0024sxb(item);
				if (proBotGameAidBattleInfo != null)
				{
					proBattleProcessInfo.BotGameAidBattleInfos.Add(proBotGameAidBattleInfo);
				}
			}
		}
		return proBattleProcessInfo;
	}

	public static BattleProcessInfo _0024Swb(ProBattleProcessInfo _1)
	{
		BattleProcessInfo battleProcessInfo = new BattleProcessInfo();
		battleProcessInfo.m_battleType = (BattleType)_1.BattleType;
		for (int i = 0; i < _1.Params.Count; i++)
		{
			if (i < battleProcessInfo.m_params.Length)
			{
				battleProcessInfo.m_params[i] = _1.Params.get_Item(i);
			}
		}
		battleProcessInfo.m_randomSeed = _1.RandomSeed;
		battleProcessInfo.m_controllerId = (ControllerId)_1.ControllerId;
		if (_1.FriendAidBattleInfo != null)
		{
			battleProcessInfo.m_friendAidBattleInfo = _0024Twb(_1.FriendAidBattleInfo);
		}
		if (_1.BotGameAidBattleInfos != null && _1.BotGameAidBattleInfos.Count > 0)
		{
			if (battleProcessInfo.m_botGameAidBattleInfo == null)
			{
				battleProcessInfo.m_botGameAidBattleInfo = new List<BotGameAidBattleInfo>();
			}
			foreach (ProBotGameAidBattleInfo botGameAidBattleInfo2 in _1.BotGameAidBattleInfos)
			{
				BotGameAidBattleInfo botGameAidBattleInfo = _0024Sxb(botGameAidBattleInfo2);
				if (botGameAidBattleInfo != null)
				{
					battleProcessInfo.m_botGameAidBattleInfo.Add(botGameAidBattleInfo);
				}
			}
		}
		return battleProcessInfo;
	}

	public static ProFriendAidBattleInfo _0024twb(FriendAidBattleInfo _1)
	{
		ProFriendAidBattleInfo proFriendAidBattleInfo = new ProFriendAidBattleInfo
		{
			UserId = _1.m_userId,
			UserName = _1.m_userName,
			IsFriend = _1.m_isFriend,
			HeadIcon = _1.m_headIcon,
			IsConfirm = _1.m_isConfirm
		};
		if (_1.m_charInfo != null)
		{
			proFriendAidBattleInfo.CharInfo = _0024Owb(_1.m_charInfo);
		}
		return proFriendAidBattleInfo;
	}

	public static FriendAidBattleInfo _0024Twb(ProFriendAidBattleInfo _1)
	{
		FriendAidBattleInfo friendAidBattleInfo = new FriendAidBattleInfo
		{
			m_userId = _1.UserId,
			m_userName = _1.UserName,
			m_isFriend = _1.IsFriend,
			m_headIcon = _1.HeadIcon,
			m_isConfirm = _1.IsConfirm
		};
		if (_1.CharInfo != null)
		{
			friendAidBattleInfo.m_charInfo = _0024Pwb(_1.CharInfo);
		}
		return friendAidBattleInfo;
	}

	public static ProBattleFormationArchiveInfo _0024uwb(BattleFormationArchiveInfo _1)
	{
		ProBattleFormationArchiveInfo proBattleFormationArchiveInfo = new ProBattleFormationArchiveInfo();
		proBattleFormationArchiveInfo.ArchType = (int)_1.m_archiveType;
		proBattleFormationArchiveInfo.BattleAssistId = _1.m_battleAssistId;
		proBattleFormationArchiveInfo.FormationCharIds.AddRange(_1.m_formationCharIds);
		proBattleFormationArchiveInfo.ForceActionOrderCharIds.AddRange(_1.m_forceActionOrderCharIds);
		foreach (PlayerTeamBattleFormationInfo.ReInforceItem reforceItem in _1.m_reforceItems)
		{
			proBattleFormationArchiveInfo.FormationReInforceItems.Add(_0024nwb(reforceItem));
		}
		return proBattleFormationArchiveInfo;
	}

	public static BattleFormationArchiveInfo _0024Uwb(ProBattleFormationArchiveInfo _1)
	{
		BattleFormationArchiveInfo battleFormationArchiveInfo = new BattleFormationArchiveInfo();
		battleFormationArchiveInfo.m_archiveType = (BattleFormationArchiveType)_1.ArchType;
		battleFormationArchiveInfo.m_formationCharIds.AddRange(_1.FormationCharIds);
		battleFormationArchiveInfo.m_battleAssistId = _1.BattleAssistId;
		battleFormationArchiveInfo.m_forceActionOrderCharIds.AddRange(_1.ForceActionOrderCharIds);
		foreach (ProPlayerTeamBattleFormationReInforceItem formationReInforceItem in _1.FormationReInforceItems)
		{
			battleFormationArchiveInfo.m_reforceItems.Add(_0024Mwb(formationReInforceItem));
		}
		return battleFormationArchiveInfo;
	}

	public static ProParticularBufInfo _0024vwb(ParticularBufInfo _1)
	{
		return new ProParticularBufInfo
		{
			CharId = _1.CharId,
			BufId = _1.BufId,
			BufSrcType = (int)_1.BufSrcType
		};
	}

	public static ParticularBufInfo _0024Vwb(ProParticularBufInfo _1)
	{
		return new ParticularBufInfo
		{
			CharId = _1.CharId,
			BufId = _1.BufId,
			BufSrcType = (BufSrcType)_1.BufSrcType
		};
	}

	public static ProPlayerEnvironmentInfo _0024wwb(PlayerEnvironmentInfo _1)
	{
		ProPlayerEnvironmentInfo proPlayerEnvironmentInfo = new ProPlayerEnvironmentInfo
		{
			PlayerCtxKey = _1.UserId
		};
		foreach (PlayerEnvironmentInfo.BuffInfo envBuff in _1.EnvBuffs)
		{
			proPlayerEnvironmentInfo.EnvBuffs.Add(new ProPlayerEnvironmentInfo.Types.ProBuffInfo
			{
				BuffId = envBuff.BuffId,
				BufSrcType = (int)envBuff.SrcType
			});
		}
		proPlayerEnvironmentInfo.HXSkins.AddRange(_1.HXSkins);
		foreach (KeyValuePair<PlayerEnvExtType, int> extParam in _1.ExtParams)
		{
			proPlayerEnvironmentInfo.ExtParams.Add((int)extParam.Key, extParam.Value);
		}
		return proPlayerEnvironmentInfo;
	}

	public static PlayerEnvironmentInfo _0024Wwb(ProPlayerEnvironmentInfo _1)
	{
		PlayerEnvironmentInfo playerEnvironmentInfo = new PlayerEnvironmentInfo
		{
			UserId = _1.PlayerCtxKey
		};
		foreach (ProPlayerEnvironmentInfo.Types.ProBuffInfo envBuff in _1.EnvBuffs)
		{
			playerEnvironmentInfo.EnvBuffs.Add(new PlayerEnvironmentInfo.BuffInfo
			{
				BuffId = envBuff.BuffId,
				SrcType = (BufSrcType)envBuff.BufSrcType
			});
		}
		playerEnvironmentInfo.HXSkins.AddRange(_1.HXSkins);
		foreach (KeyValuePair<int, int> extParam in _1.ExtParams)
		{
			playerEnvironmentInfo.ExtParams.set_Item((PlayerEnvExtType)extParam.Key, extParam.Value);
		}
		return playerEnvironmentInfo;
	}

	public static ProCharacterBattleStatistics _0024xwb(CharacterBattleStatistics _1)
	{
		ProCharacterBattleStatistics proCharacterBattleStatistics = new ProCharacterBattleStatistics();
		proCharacterBattleStatistics.CharId = _1.CharId;
		proCharacterBattleStatistics.ActorId = _1.ActorId;
		proCharacterBattleStatistics.AttackFast = _1.AttackFast;
		proCharacterBattleStatistics.BeDamaged = _1.BeDamaged;
		proCharacterBattleStatistics.CurTurnBeDamaged = _1.CurTurnBeDamaged;
		proCharacterBattleStatistics.LastTurnBeDamaged = _1.LastTurnBeDamaged;
		proCharacterBattleStatistics.ChasingStrike = _1.ChasingStrike;
		proCharacterBattleStatistics.CooperateAttack = _1.CooperateAttack;
		proCharacterBattleStatistics.Critical = _1.Critical;
		proCharacterBattleStatistics.Damage = _1.Damage;
		proCharacterBattleStatistics.BossDamage = _1.BossDamgage;
		proCharacterBattleStatistics.DoubleAttack = _1.DoubleAttack;
		proCharacterBattleStatistics.Dodge = _1.Dodge;
		proCharacterBattleStatistics.Heal = _1.Heal;
		proCharacterBattleStatistics.HealNum = _1.HealNum;
		proCharacterBattleStatistics.Guard = _1.Guard;
		proCharacterBattleStatistics.TreasureBoxes = _1.TreasureBoxes;
		foreach (KeyValuePair<int, int> item in _1.UseSkill)
		{
			proCharacterBattleStatistics.UseSkill.Add(item.Key, item.Value);
		}
		proCharacterBattleStatistics.KillEnemies = _1.KillEnemies;
		proCharacterBattleStatistics.KillCharacterEnemies = _1.KillCharacterEnemies;
		proCharacterBattleStatistics.KillerId = _1.KillerId;
		proCharacterBattleStatistics.DeadTurn = _1.DeadTurn;
		proCharacterBattleStatistics.MaxDamage = _1.MaxDamage;
		proCharacterBattleStatistics.MaxDamageSource = _0024ywb(_1.MaxDamageSource);
		foreach (KeyValuePair<int, int> item2 in _1.Turn2KillEnemyCount)
		{
			proCharacterBattleStatistics.Turn2KillEnemyCount.Add(item2.Key, item2.Value);
		}
		proCharacterBattleStatistics.SkinId = _1.SkinId;
		proCharacterBattleStatistics.Star = _1.Star;
		proCharacterBattleStatistics.Level = _1.Level;
		proCharacterBattleStatistics.MasterCharId = _1.MasterCharId;
		return proCharacterBattleStatistics;
	}

	public static CharacterBattleStatistics _0024Xwb(ProCharacterBattleStatistics _1)
	{
		CharacterBattleStatistics characterBattleStatistics = new CharacterBattleStatistics();
		characterBattleStatistics.CharId = _1.CharId;
		characterBattleStatistics.ActorId = _1.ActorId;
		characterBattleStatistics.AttackFast = _1.AttackFast;
		characterBattleStatistics.BeDamaged = _1.BeDamaged;
		characterBattleStatistics.LastTurnBeDamaged = _1.LastTurnBeDamaged;
		characterBattleStatistics.CurTurnBeDamaged = _1.CurTurnBeDamaged;
		characterBattleStatistics.ChasingStrike = _1.ChasingStrike;
		characterBattleStatistics.CooperateAttack = _1.CooperateAttack;
		characterBattleStatistics.Critical = _1.Critical;
		characterBattleStatistics.Damage = _1.Damage;
		characterBattleStatistics.BossDamgage = _1.BossDamage;
		characterBattleStatistics.DoubleAttack = _1.DoubleAttack;
		characterBattleStatistics.Dodge = _1.Dodge;
		characterBattleStatistics.Heal = _1.Heal;
		characterBattleStatistics.HealNum = _1.HealNum;
		characterBattleStatistics.Guard = _1.Guard;
		characterBattleStatistics.TreasureBoxes = _1.TreasureBoxes;
		foreach (KeyValuePair<int, int> item in _1.UseSkill)
		{
			characterBattleStatistics.UseSkill.Add(item.Key, item.Value);
		}
		characterBattleStatistics.KillEnemies = _1.KillEnemies;
		characterBattleStatistics.KillCharacterEnemies = _1.KillCharacterEnemies;
		characterBattleStatistics.KillerId = _1.KillerId;
		characterBattleStatistics.DeadTurn = _1.DeadTurn;
		characterBattleStatistics.MaxDamage = _1.MaxDamage;
		characterBattleStatistics.MaxDamageSource = _0024Ywb(_1.MaxDamageSource);
		foreach (KeyValuePair<int, int> item2 in _1.Turn2KillEnemyCount)
		{
			characterBattleStatistics.Turn2KillEnemyCount.Add(item2.Key, item2.Value);
		}
		characterBattleStatistics.SkinId = _1.SkinId;
		characterBattleStatistics.Star = _1.Star;
		characterBattleStatistics.Level = _1.Level;
		characterBattleStatistics.MasterCharId = _1.MasterCharId;
		return characterBattleStatistics;
	}

	public static ProDamageSourceInfo _0024ywb(DamageSourceInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProDamageSourceInfo
		{
			SrcType = (int)_1.m_srcType,
			SrcParam1 = _1.m_srcParam1
		};
	}

	public static DamageSourceInfo _0024Ywb(ProDamageSourceInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new DamageSourceInfo
		{
			m_srcType = (DamageSourceType)_1.SrcType,
			m_srcParam1 = _1.SrcParam1
		};
	}

	public static ProPlayerBattleStatistics _0024zwb(PlayerBattleStatistics _1)
	{
		ProPlayerBattleStatistics proPlayerBattleStatistics = new ProPlayerBattleStatistics();
		foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in _1.ChacterBattleStatisticsInfos)
		{
			proPlayerBattleStatistics.CharStatisticsInfos.Add(_0024xwb(chacterBattleStatisticsInfo));
		}
		return proPlayerBattleStatistics;
	}

	public static PlayerBattleStatistics _0024Zwb(ProPlayerBattleStatistics _1)
	{
		PlayerBattleStatistics playerBattleStatistics = new PlayerBattleStatistics();
		foreach (ProCharacterBattleStatistics charStatisticsInfo in _1.CharStatisticsInfos)
		{
			playerBattleStatistics.ChacterBattleStatisticsInfos.Add(_0024Xwb(charStatisticsInfo));
		}
		return playerBattleStatistics;
	}

	public static ProNpcBattleStatistics _0024aWb(NpcBattleStatistics _1)
	{
		ProNpcBattleStatistics proNpcBattleStatistics = new ProNpcBattleStatistics();
		foreach (CharacterBattleStatistics characterBattleStatisticsInfo in _1.CharacterBattleStatisticsInfos)
		{
			proNpcBattleStatistics.CharStatisticsInfos.Add(_0024xwb(characterBattleStatisticsInfo));
		}
		return proNpcBattleStatistics;
	}

	public static NpcBattleStatistics _0024AWb(ProNpcBattleStatistics _1)
	{
		NpcBattleStatistics npcBattleStatistics = new NpcBattleStatistics();
		foreach (ProCharacterBattleStatistics charStatisticsInfo in _1.CharStatisticsInfos)
		{
			npcBattleStatistics.CharacterBattleStatisticsInfos.Add(_0024Xwb(charStatisticsInfo));
		}
		return npcBattleStatistics;
	}

	public static ProBattleResultStatInfo _0024bWb(BattleResultStatInfo _1)
	{
		ProBattleResultStatInfo proBattleResultStatInfo = new ProBattleResultStatInfo();
		proBattleResultStatInfo.BattleSceneId = _1.m_battleSceneId;
		proBattleResultStatInfo.BattleTurnCount = _1.m_battleTurnCount;
		proBattleResultStatInfo.Grade = _1.m_grade;
		proBattleResultStatInfo.ActionCount = _1.m_actionCount;
		proBattleResultStatInfo.SixXuanXuMaxBattleRate = _1.m_sixXuanXuMaxBattleRate;
		if (_1.m_attackerKillEnemyList != null)
		{
			proBattleResultStatInfo.AttackerKillEnemyList.AddRange(_1.m_attackerKillEnemyList);
		}
		foreach (KeyValuePair<string, PlayerBattleStatistics> userId2BattleStatistic in _1.m_userId2BattleStatistics)
		{
			ProPlayerBattleStatistics value = _0024zwb(userId2BattleStatistic.Value);
			proBattleResultStatInfo.UserId2BattleStatistics.Add(userId2BattleStatistic.Key, value);
		}
		foreach (KeyValuePair<int, NpcBattleStatistics> npcCharId2BattleStatistic in _1.m_npcCharId2BattleStatistics)
		{
			proBattleResultStatInfo.NpcCharId2BattleStatistics.Add(npcCharId2BattleStatistic.Key, _0024aWb(npcCharId2BattleStatistic.Value));
		}
		if (_1.m_completedAchievementIds != null)
		{
			proBattleResultStatInfo.CompletedAchievementIds.AddRange(_1.m_completedAchievementIds);
		}
		if (_1.m_deadAttackerCharIds != null)
		{
			proBattleResultStatInfo.DeadAttackerCharIds.AddRange(_1.m_deadAttackerCharIds);
		}
		if (_1.m_gainedTreasureBoxIds != null)
		{
			proBattleResultStatInfo.GainedTreasureBoxIds.AddRange(_1.m_gainedTreasureBoxIds);
		}
		foreach (KeyValuePair<string, List<int>> userId2FormationCharId in _1.m_userId2FormationCharIds)
		{
			ProInt32List value2 = _0024lYb(userId2FormationCharId.Value);
			proBattleResultStatInfo.UserId2FormationCharIds.Add(userId2FormationCharId.Key, value2);
		}
		foreach (ActorHpRemainWhenBattleEnd actorHpRemainWhenBattleEndInfo in _1.m_actorHpRemainWhenBattleEndInfos)
		{
			proBattleResultStatInfo.ActorHpRemainWhenBattleEndInfos.Add(_0024kWb(actorHpRemainWhenBattleEndInfo));
		}
		proBattleResultStatInfo.StatWithCondInfo = _0024eWb(_1.m_statWithCondInfos);
		foreach (KeyValuePair<string, PlayerSouShenCardStatistics> item in _1.m_souShenCardStat)
		{
			ProPlayerSouShenCardStatistics proPlayerSouShenCardStatistics = _0024gWb(item.Value);
			proPlayerSouShenCardStatistics.UserId = item.Key;
			proBattleResultStatInfo.PlayerSouShenCardStat.Add(proPlayerSouShenCardStatistics);
		}
		proBattleResultStatInfo.CTriditionalStyleStatisticsInfo = _0024dWb(_1.m_cTriditionalStyleStatisticsInfo);
		return proBattleResultStatInfo;
	}

	public static BattleResultStatInfo _0024BWb(ProBattleResultStatInfo _1)
	{
		BattleResultStatInfo battleResultStatInfo = new BattleResultStatInfo();
		battleResultStatInfo.m_battleSceneId = _1.BattleSceneId;
		battleResultStatInfo.m_battleTurnCount = _1.BattleTurnCount;
		battleResultStatInfo.m_grade = _1.Grade;
		battleResultStatInfo.m_actionCount = _1.ActionCount;
		battleResultStatInfo.m_sixXuanXuMaxBattleRate = _1.SixXuanXuMaxBattleRate;
		if (battleResultStatInfo.m_attackerKillEnemyList == null)
		{
			battleResultStatInfo.m_attackerKillEnemyList = new List<int>();
		}
		battleResultStatInfo.m_attackerKillEnemyList.AddRange(_1.AttackerKillEnemyList);
		foreach (KeyValuePair<string, ProPlayerBattleStatistics> userId2BattleStatistic in _1.UserId2BattleStatistics)
		{
			PlayerBattleStatistics value = _0024Zwb(userId2BattleStatistic.Value);
			battleResultStatInfo.m_userId2BattleStatistics.Add(userId2BattleStatistic.Key, value);
		}
		foreach (KeyValuePair<int, ProNpcBattleStatistics> npcCharId2BattleStatistic in _1.NpcCharId2BattleStatistics)
		{
			battleResultStatInfo.m_npcCharId2BattleStatistics.Add(npcCharId2BattleStatistic.Key, _0024AWb(npcCharId2BattleStatistic.Value));
		}
		if (battleResultStatInfo.m_completedAchievementIds == null)
		{
			battleResultStatInfo.m_completedAchievementIds = new List<int>();
		}
		battleResultStatInfo.m_completedAchievementIds.AddRange(_1.CompletedAchievementIds);
		if (battleResultStatInfo.m_deadAttackerCharIds == null)
		{
			battleResultStatInfo.m_deadAttackerCharIds = new List<int>();
		}
		battleResultStatInfo.m_deadAttackerCharIds.AddRange(_1.DeadAttackerCharIds);
		if (battleResultStatInfo.m_gainedTreasureBoxIds == null)
		{
			battleResultStatInfo.m_gainedTreasureBoxIds = new List<int>();
		}
		battleResultStatInfo.m_gainedTreasureBoxIds.AddRange(_1.GainedTreasureBoxIds);
		foreach (KeyValuePair<string, ProInt32List> userId2FormationCharId in _1.UserId2FormationCharIds)
		{
			List<int> value2 = _0024LYb(userId2FormationCharId.Value);
			battleResultStatInfo.m_userId2FormationCharIds.Add(userId2FormationCharId.Key, value2);
		}
		foreach (ProActorHpRemainWhenBattleEnd actorHpRemainWhenBattleEndInfo in _1.ActorHpRemainWhenBattleEndInfos)
		{
			battleResultStatInfo.m_actorHpRemainWhenBattleEndInfos.Add(_0024KWb(actorHpRemainWhenBattleEndInfo));
		}
		battleResultStatInfo.m_statWithCondInfos.AddRange(_0024EWb(_1.StatWithCondInfo));
		foreach (ProPlayerSouShenCardStatistics item in _1.PlayerSouShenCardStat)
		{
			PlayerSouShenCardStatistics value3 = _0024GWb(item);
			battleResultStatInfo.m_souShenCardStat.set_Item(item.UserId, value3);
		}
		battleResultStatInfo.m_cTriditionalStyleStatisticsInfo = _0024DWb(_1.CTriditionalStyleStatisticsInfo);
		return battleResultStatInfo;
	}

	public static BattleStatisticsInfo _0024cWb(ProBattleStatisticsInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BattleStatisticsInfo battleStatisticsInfo = new BattleStatisticsInfo
		{
			BattleTurnCount = _1.BattleTurnCount
		};
		foreach (KeyValuePair<string, ProPlayerBattleStatistics> playerStatisticsInfo in _1.PlayerStatisticsInfos)
		{
			battleStatisticsInfo.PlayerStatisticsInfos.Add(playerStatisticsInfo.Key, _0024Zwb(playerStatisticsInfo.Value));
		}
		foreach (KeyValuePair<int, ProNpcBattleStatistics> npcStatisticsInfo in _1.NpcStatisticsInfos)
		{
			battleStatisticsInfo.NpcStatisticsInfos.Add(npcStatisticsInfo.Key, _0024AWb(npcStatisticsInfo.Value));
		}
		foreach (KeyValuePair<string, ProPlayerSouShenCardStatistics> souShenCardStat in _1.SouShenCardStats)
		{
			battleStatisticsInfo.SouShenCardStats.Add(souShenCardStat.Key, _0024GWb(souShenCardStat.Value));
		}
		foreach (KeyValuePair<int, ProBattleActorSnapshotStatistics> actorSnapshotInfo in _1.ActorSnapshotInfos)
		{
			battleStatisticsInfo.ActorSnapshotInfos.Add(actorSnapshotInfo.Key, _0024MWb(actorSnapshotInfo.Value));
		}
		battleStatisticsInfo.CTriditionalStyleStatisticsInfo = _0024DWb(_1.CTriditionalStyleStatisticsInfo);
		return battleStatisticsInfo;
	}

	public static ProBattleStatisticsInfo _0024CWb(BattleStatisticsInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProBattleStatisticsInfo proBattleStatisticsInfo = new ProBattleStatisticsInfo
		{
			BattleTurnCount = _1.BattleTurnCount
		};
		foreach (KeyValuePair<string, PlayerBattleStatistics> playerStatisticsInfo in _1.PlayerStatisticsInfos)
		{
			proBattleStatisticsInfo.PlayerStatisticsInfos.Add(playerStatisticsInfo.Key, _0024zwb(playerStatisticsInfo.Value));
		}
		foreach (KeyValuePair<int, NpcBattleStatistics> npcStatisticsInfo in _1.NpcStatisticsInfos)
		{
			proBattleStatisticsInfo.NpcStatisticsInfos.Add(npcStatisticsInfo.Key, _0024aWb(npcStatisticsInfo.Value));
		}
		foreach (KeyValuePair<string, PlayerSouShenCardStatistics> souShenCardStat in _1.SouShenCardStats)
		{
			proBattleStatisticsInfo.SouShenCardStats.Add(souShenCardStat.Key, _0024gWb(souShenCardStat.Value));
		}
		foreach (KeyValuePair<int, BattleActorSnapshotStatistics> actorSnapshotInfo in _1.ActorSnapshotInfos)
		{
			proBattleStatisticsInfo.ActorSnapshotInfos.Add(actorSnapshotInfo.Key, _0024mWb(actorSnapshotInfo.Value));
		}
		proBattleStatisticsInfo.CTriditionalStyleStatisticsInfo = _0024dWb(_1.CTriditionalStyleStatisticsInfo);
		return proBattleStatisticsInfo;
	}

	public static ProCTriditionalStyleStatisticsInfo _0024dWb(CTriditionalStyleStatisticsInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProCTriditionalStyleStatisticsInfo
		{
			TotalWave = _1.TotalWave,
			ExploreLevel = _1.ExploreLevel,
			WeaponBufNum = _1.WeaponBufNum,
			SecretItemBufNum = _1.SecretItemBufNum,
			HighLevelBufNum = _1.HighLevelBufNum,
			TotalScore = _1.TotalScore
		};
	}

	public static CTriditionalStyleStatisticsInfo _0024DWb(ProCTriditionalStyleStatisticsInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new CTriditionalStyleStatisticsInfo
		{
			TotalWave = _1.TotalWave,
			ExploreLevel = _1.ExploreLevel,
			WeaponBufNum = _1.WeaponBufNum,
			SecretItemBufNum = _1.SecretItemBufNum,
			HighLevelBufNum = _1.HighLevelBufNum,
			TotalScore = _1.TotalScore
		};
	}

	public static ProBattleStatWithCondInfo _0024eWb(IEnumerable<IBattleStatWithCondInfo> _1)
	{
		if (!_1.Any())
		{
			return null;
		}
		ProBattleStatWithCondInfo proBattleStatWithCondInfo = new ProBattleStatWithCondInfo();
		foreach (IBattleStatWithCondInfo item in _1)
		{
			if (item is BattleStatWithCondForActorInfo)
			{
				proBattleStatWithCondInfo.ActorInfos.Add(_0024fWb(item as BattleStatWithCondForActorInfo));
			}
		}
		return proBattleStatWithCondInfo;
	}

	public static IEnumerable<IBattleStatWithCondInfo> _0024EWb(ProBattleStatWithCondInfo _1)
	{
		List<IBattleStatWithCondInfo> list = new List<IBattleStatWithCondInfo>();
		if (_1 == null)
		{
			return list;
		}
		foreach (ProBattleStatWithCondForActorInfo actorInfo in _1.ActorInfos)
		{
			list.Add(_0024FWb(actorInfo));
		}
		return list;
	}

	public static ProBattleStatWithCondForActorInfo _0024fWb(BattleStatWithCondForActorInfo _1)
	{
		return new ProBattleStatWithCondForActorInfo
		{
			CondId = _1.m_conditionId,
			CharacterId = _1.m_characterId,
			ActorId = _1.m_actorId,
			Turn = _1.m_turn,
			Location = _1.m_location._0024WEb(),
			FacilitieState = _1.m_facilitieState
		};
	}

	public static BattleStatWithCondForActorInfo _0024FWb(ProBattleStatWithCondForActorInfo _1)
	{
		return new BattleStatWithCondForActorInfo(_1.CondId)
		{
			m_characterId = _1.CharacterId,
			m_actorId = _1.ActorId,
			m_turn = _1.Turn,
			m_location = new Grid2D(_1.Location),
			m_facilitieState = _1.FacilitieState
		};
	}

	public static ProPlayerSouShenCardStatistics _0024gWb(PlayerSouShenCardStatistics _1)
	{
		ProPlayerSouShenCardStatistics proPlayerSouShenCardStatistics = new ProPlayerSouShenCardStatistics();
		proPlayerSouShenCardStatistics.RemainLibCardCount = _1.RemainLibCardCount;
		proPlayerSouShenCardStatistics.MonsterRefinerId = _1.MonsterRefinerId;
		proPlayerSouShenCardStatistics.MonsterRefinerCharId = _1.MonsterRefinerCharId;
		proPlayerSouShenCardStatistics.MonsterRefinerHpPercent = _1.MonsterRefinerHpPercent;
		proPlayerSouShenCardStatistics.MonsterRefinerSpellUseCount = _1.MonsterRefinerSpellUseCount;
		proPlayerSouShenCardStatistics.MillingCardCount = _1.MillingCardCount;
		foreach (SouShenCardStat cardStat in _1.CardStats)
		{
			proPlayerSouShenCardStatistics.CardStats.Add(_0024hWb(cardStat));
		}
		foreach (KeyValuePair<int, int> item in _1.SkillId2Damage)
		{
			proPlayerSouShenCardStatistics.SkillId2Damage.set_Item(item.Key, item.Value);
		}
		proPlayerSouShenCardStatistics.MaxSummonedExistCount = _1.MaxSummonActorExistCount;
		proPlayerSouShenCardStatistics.PlaceFacilityCount = _1.PlaceFacilityCount;
		proPlayerSouShenCardStatistics.GuardAttackTriggerTimesOneTurn = _1.GuardAttackTriggerTimesOneTurn;
		proPlayerSouShenCardStatistics.CoDefendTriggerTimes = _1.CoDefendTriggerTimes;
		proPlayerSouShenCardStatistics.TotalAbsoluteDamage = _1.TotalAbsoluteDamage;
		proPlayerSouShenCardStatistics.TotalHeal = _1.TotalHeal;
		foreach (KeyValuePair<int, int> item2 in _1.TeammateAccBuffTotalLayerMap)
		{
			proPlayerSouShenCardStatistics.TeamAccBuffLayer.Add(item2.Key, item2.Value);
		}
		if (_1.MonsterRefinerKillSourceInfo != null)
		{
			proPlayerSouShenCardStatistics.MonsterRefinerKillSourceInfo = new ProDamageSourceInfo
			{
				SrcType = (int)_1.MonsterRefinerKillSourceInfo.m_srcType,
				SrcParam1 = _1.MonsterRefinerKillSourceInfo.m_srcParam1
			};
		}
		return proPlayerSouShenCardStatistics;
	}

	public static PlayerSouShenCardStatistics _0024GWb(ProPlayerSouShenCardStatistics _1)
	{
		PlayerSouShenCardStatistics playerSouShenCardStatistics = new PlayerSouShenCardStatistics();
		playerSouShenCardStatistics.RemainLibCardCount = _1.RemainLibCardCount;
		playerSouShenCardStatistics.MonsterRefinerId = _1.MonsterRefinerId;
		playerSouShenCardStatistics.MonsterRefinerCharId = _1.MonsterRefinerCharId;
		playerSouShenCardStatistics.MonsterRefinerHpPercent = _1.MonsterRefinerHpPercent;
		playerSouShenCardStatistics.MonsterRefinerSpellUseCount = _1.MonsterRefinerSpellUseCount;
		playerSouShenCardStatistics.MillingCardCount = _1.MillingCardCount;
		foreach (ProSouShenCardStat cardStat in _1.CardStats)
		{
			playerSouShenCardStatistics.CardStats.Add(_0024HWb(cardStat));
		}
		foreach (KeyValuePair<int, int> item in _1.SkillId2Damage)
		{
			playerSouShenCardStatistics.SkillId2Damage.set_Item(item.Key, item.Value);
		}
		playerSouShenCardStatistics.MaxSummonActorExistCount = _1.MaxSummonedExistCount;
		playerSouShenCardStatistics.PlaceFacilityCount = _1.PlaceFacilityCount;
		playerSouShenCardStatistics.GuardAttackTriggerTimesOneTurn = _1.GuardAttackTriggerTimesOneTurn;
		playerSouShenCardStatistics.CoDefendTriggerTimes = _1.CoDefendTriggerTimes;
		playerSouShenCardStatistics.TotalAbsoluteDamage = _1.TotalAbsoluteDamage;
		playerSouShenCardStatistics.TotalHeal = _1.TotalHeal;
		foreach (KeyValuePair<int, int> item2 in _1.TeamAccBuffLayer)
		{
			playerSouShenCardStatistics.TeammateAccBuffTotalLayerMap.set_Item(item2.Key, item2.Value);
		}
		if (_1.MonsterRefinerKillSourceInfo != null)
		{
			playerSouShenCardStatistics.MonsterRefinerKillSourceInfo = new DamageSourceInfo
			{
				m_srcType = (DamageSourceType)_1.MonsterRefinerKillSourceInfo.SrcType,
				m_srcParam1 = _1.MonsterRefinerKillSourceInfo.SrcParam1
			};
		}
		return playerSouShenCardStatistics;
	}

	public static ProSouShenCardStat _0024hWb(SouShenCardStat _1)
	{
		return new ProSouShenCardStat
		{
			ControllerId = (int)_1.ControllerId,
			CardInstanceId = _1.CardInstanceId,
			PlayedTurn = _1.PlayedTurn,
			CardId = _1.CardId,
			CardType = (int)_1.CardType,
			CharId = _1.CharId,
			KilledTurn = _1.KilledTurn,
			ManaCost = _1.ManaCost
		};
	}

	public static SouShenCardStat _0024HWb(ProSouShenCardStat _1)
	{
		return new SouShenCardStat
		{
			ControllerId = (ControllerId)_1.ControllerId,
			CardInstanceId = _1.CardInstanceId,
			PlayedTurn = _1.PlayedTurn,
			CardId = _1.CardId,
			CardType = (SouShenCardType)_1.CardType,
			CharId = _1.CharId,
			KilledTurn = _1.KilledTurn,
			ManaCost = _1.ManaCost
		};
	}

	public static ProCharInstanceStarCrystalInfo _0024iWb(CharInstanceStarCrystalInfo _1)
	{
		ProCharInstanceStarCrystalInfo proCharInstanceStarCrystalInfo = new ProCharInstanceStarCrystalInfo();
		foreach (KeyValuePair<int, int> item in _1.StarCrystalSlot)
		{
			proCharInstanceStarCrystalInfo.StarCrystalSlot.Add(_0024kYb(item));
		}
		return proCharInstanceStarCrystalInfo;
	}

	public static CharInstanceStarCrystalInfo _0024IWb(ProCharInstanceStarCrystalInfo _1)
	{
		CharInstanceStarCrystalInfo charInstanceStarCrystalInfo = new CharInstanceStarCrystalInfo();
		foreach (ProDictionary item in _1.StarCrystalSlot)
		{
			charInstanceStarCrystalInfo.StarCrystalSlot.Add(item.Key, item.Value);
		}
		return charInstanceStarCrystalInfo;
	}

	public static List<ProDivineWeaponEnhanceUnitInfo> _0024jWb(CharInstanceDivineWeaponInfo _1)
	{
		List<ProDivineWeaponEnhanceUnitInfo> list = new List<ProDivineWeaponEnhanceUnitInfo>();
		foreach (CharacterDivineWeaponEnhanceUnitInfo unitInfo in _1.UnitInfos)
		{
			ProDivineWeaponEnhanceUnitInfo proDivineWeaponEnhanceUnitInfo = new ProDivineWeaponEnhanceUnitInfo();
			proDivineWeaponEnhanceUnitInfo.UnitId = unitInfo.UnitId;
			proDivineWeaponEnhanceUnitInfo.Level = unitInfo.Level;
			list.Add(proDivineWeaponEnhanceUnitInfo);
		}
		return list;
	}

	public static CharInstanceDivineWeaponInfo _0024JWb(List<ProDivineWeaponEnhanceUnitInfo> _1)
	{
		CharInstanceDivineWeaponInfo charInstanceDivineWeaponInfo = new CharInstanceDivineWeaponInfo();
		foreach (ProDivineWeaponEnhanceUnitInfo item in _1)
		{
			charInstanceDivineWeaponInfo.UnitInfos.Add(new CharacterDivineWeaponEnhanceUnitInfo(item.UnitId, item.Level));
		}
		return charInstanceDivineWeaponInfo;
	}

	public static ProActorHpRemainWhenBattleEnd _0024kWb(ActorHpRemainWhenBattleEnd _1)
	{
		return new ProActorHpRemainWhenBattleEnd
		{
			ActorId = _1.ActorId,
			CharId = _1.CharId,
			HpRemainPercent = _1.HpRemainPercent,
			HpRemainValue = _1.HpRemainValue,
			SourceType = _1.SourceType,
			BattleTeamType = _1.BattleTeamType
		};
	}

	public static ActorHpRemainWhenBattleEnd _0024KWb(ProActorHpRemainWhenBattleEnd _1)
	{
		return new ActorHpRemainWhenBattleEnd
		{
			ActorId = _1.ActorId,
			CharId = _1.CharId,
			HpRemainPercent = _1.HpRemainPercent,
			HpRemainValue = _1.HpRemainValue,
			SourceType = _1.SourceType,
			BattleTeamType = _1.BattleTeamType
		};
	}

	public static ProCharacterInnerForceInstanceInfo _0024lWb(CharInstanceInnerForceInfo _1)
	{
		ProCharacterInnerForceInstanceInfo proCharacterInnerForceInstanceInfo = new ProCharacterInnerForceInstanceInfo();
		foreach (KeyValuePair<PropertiesId, int> totalProperty in _1.TotalProperties)
		{
			proCharacterInnerForceInstanceInfo.TotalProperties.Add(new ProDictionary
			{
				Key = (int)totalProperty.Key,
				Value = totalProperty.Value
			});
		}
		proCharacterInnerForceInstanceInfo.ActiveArcaneSkillIds.AddRange(_1.ActiveArcaneSkillIds);
		proCharacterInnerForceInstanceInfo.PassiveArcaneSkillIds.AddRange(_1.PassiveArcaneSkillIds);
		proCharacterInnerForceInstanceInfo.Point = _1.Point;
		return proCharacterInnerForceInstanceInfo;
	}

	public static CharInstanceInnerForceInfo _0024LWb(ProCharacterInnerForceInstanceInfo _1)
	{
		CharInstanceInnerForceInfo charInstanceInnerForceInfo = new CharInstanceInnerForceInfo();
		foreach (ProDictionary totalProperty in _1.TotalProperties)
		{
			charInstanceInnerForceInfo.TotalProperties.Add((PropertiesId)totalProperty.Key, totalProperty.Value);
		}
		charInstanceInnerForceInfo.ActiveArcaneSkillIds.AddRange(_1.ActiveArcaneSkillIds);
		charInstanceInnerForceInfo.PassiveArcaneSkillIds.AddRange(_1.PassiveArcaneSkillIds);
		charInstanceInnerForceInfo.Point = _1.Point;
		return charInstanceInnerForceInfo;
	}

	public static ProBattleActorSnapshotStatistics _0024mWb(BattleActorSnapshotStatistics _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProBattleActorSnapshotStatistics
		{
			CharId = _1.CharId,
			ActorId = _1.ActorId,
			Hp = _1.Hp,
			Shield = _1.Shield,
			Location = _1.Location._0024WEb()
		};
	}

	public static BattleActorSnapshotStatistics _0024MWb(ProBattleActorSnapshotStatistics _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new BattleActorSnapshotStatistics
		{
			CharId = _1.CharId,
			ActorId = _1.ActorId,
			Hp = _1.Hp,
			Shield = _1.Shield,
			Location = new Grid2D(_1.Location)
		};
	}

	public static ProCharInstanceGodDemonRefInfo _0024nWb(CharInstanceGodDemonRefInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProCharInstanceGodDemonRefInfo proCharInstanceGodDemonRefInfo = new ProCharInstanceGodDemonRefInfo();
		if (_1.GodDemonAttackLinks != null)
		{
			foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonAttackLink in _1.GodDemonAttackLinks)
			{
				ProCharInstanceGodDemonSlotInfo proCharInstanceGodDemonSlotInfo = _0024oWb(godDemonAttackLink.Value);
				if (proCharInstanceGodDemonSlotInfo != null)
				{
					proCharInstanceGodDemonRefInfo.GodDemonAttackLinks.Add(proCharInstanceGodDemonSlotInfo);
				}
			}
		}
		if (_1.GodDemonDefendLinks != null)
		{
			foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonDefendLink in _1.GodDemonDefendLinks)
			{
				ProCharInstanceGodDemonSlotInfo proCharInstanceGodDemonSlotInfo2 = _0024oWb(godDemonDefendLink.Value);
				if (proCharInstanceGodDemonSlotInfo2 != null)
				{
					proCharInstanceGodDemonRefInfo.GodDemonDefendLinks.Add(proCharInstanceGodDemonSlotInfo2);
				}
			}
		}
		return proCharInstanceGodDemonRefInfo;
	}

	public static CharInstanceGodDemonRefInfo _0024NWb(ProCharInstanceGodDemonRefInfo _1)
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = new CharInstanceGodDemonRefInfo();
		if (_1 == null)
		{
			return charInstanceGodDemonRefInfo;
		}
		if (_1.GodDemonAttackLinks != null && _1.GodDemonAttackLinks.Count > 0)
		{
			charInstanceGodDemonRefInfo.GodDemonAttackLinks = new Dictionary<int, CharInstanceGodDemonSlotInfo>();
			foreach (ProCharInstanceGodDemonSlotInfo godDemonAttackLink in _1.GodDemonAttackLinks)
			{
				CharInstanceGodDemonSlotInfo charInstanceGodDemonSlotInfo = _0024OWb(godDemonAttackLink);
				if (charInstanceGodDemonSlotInfo != null)
				{
					charInstanceGodDemonRefInfo.GodDemonAttackLinks.set_Item(charInstanceGodDemonSlotInfo.SlotId, charInstanceGodDemonSlotInfo);
				}
			}
		}
		if (_1.GodDemonDefendLinks != null && _1.GodDemonDefendLinks.Count > 0)
		{
			charInstanceGodDemonRefInfo.GodDemonDefendLinks = new Dictionary<int, CharInstanceGodDemonSlotInfo>();
			foreach (ProCharInstanceGodDemonSlotInfo godDemonDefendLink in _1.GodDemonDefendLinks)
			{
				CharInstanceGodDemonSlotInfo charInstanceGodDemonSlotInfo2 = _0024OWb(godDemonDefendLink);
				if (charInstanceGodDemonSlotInfo2 != null)
				{
					charInstanceGodDemonRefInfo.GodDemonDefendLinks.set_Item(charInstanceGodDemonSlotInfo2.SlotId, charInstanceGodDemonSlotInfo2);
				}
			}
		}
		return charInstanceGodDemonRefInfo;
	}

	public static ProCharInstanceGodDemonSlotInfo _0024oWb(CharInstanceGodDemonSlotInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProCharInstanceGodDemonSlotInfo
		{
			SlotId = _1.SlotId,
			JoinCharId = _1.JoinCharId,
			SlotRatioId = _1.SlotRatioId,
			DisplayOrder = _1.DisplayOrder
		};
	}

	public static CharInstanceGodDemonSlotInfo _0024OWb(ProCharInstanceGodDemonSlotInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new CharInstanceGodDemonSlotInfo
		{
			SlotId = _1.SlotId,
			JoinCharId = _1.JoinCharId,
			SlotRatioId = _1.SlotRatioId,
			DisplayOrder = _1.DisplayOrder
		};
	}

	public static ProBattleReportWallDailyInfo _0024pWb(BattleReportWallDailyOneDayInfo _1, string _1, int _1)
	{
		ProBattleReportWallDailyInfo proBattleReportWallDailyInfo = new ProBattleReportWallDailyInfo();
		proBattleReportWallDailyInfo.DailyDate = _1.DayTime.Ticks;
		int count = _1.DataInfos.Count;
		if (count <= _1)
		{
			foreach (BattleReportWallDataInfo dataInfo in _1.DataInfos)
			{
				proBattleReportWallDailyInfo.Infos.Add(_0024qWb(dataInfo, _1));
			}
		}
		else
		{
			for (int i = count - _1; i < count; i++)
			{
				proBattleReportWallDailyInfo.Infos.Add(_0024qWb(_1.DataInfos.get_Item(i), _1));
			}
		}
		return proBattleReportWallDailyInfo;
	}

	public static ProBattleReportWallWeeklyInfo _0024PWb(BattleReportWallWeeklyInfo _1, string _1)
	{
		ProBattleReportWallWeeklyInfo proBattleReportWallWeeklyInfo = new ProBattleReportWallWeeklyInfo();
		proBattleReportWallWeeklyInfo.LastRefreshSuccTime = _1.LastRefreshSuccTime.Ticks;
		foreach (BattleReportWallDataInfo dataInfo in _1.DataInfos)
		{
			proBattleReportWallWeeklyInfo.Infos.Add(_0024qWb(dataInfo, _1));
		}
		return proBattleReportWallWeeklyInfo;
	}

	public static ProBattleReportWallShowInfo _0024qWb(BattleReportWallDataInfo _1, string _1)
	{
		ProBattleReportWallShowInfo proBattleReportWallShowInfo = new ProBattleReportWallShowInfo();
		proBattleReportWallShowInfo.InstanceId = _1.CacheInfo.InstanceId;
		proBattleReportWallShowInfo.WinCharIds.AddRange(_1.CacheInfo.WinCharIds);
		proBattleReportWallShowInfo.LoseCharIds.AddRange(_1.CacheInfo.LoseCharIds);
		proBattleReportWallShowInfo.Tags.AddRange(_1.CacheInfo.Tags);
		proBattleReportWallShowInfo.CreatedTime = _1.CacheInfo.CreatedTime;
		proBattleReportWallShowInfo.WatchCount = _1.StorageInfo.WatchCount;
		proBattleReportWallShowInfo.IsLike = _1.StorageInfo.UserIdToLikeNum.ContainsKey(_1);
		proBattleReportWallShowInfo.LikeCount = _1.StorageInfo.LikeCount;
		return proBattleReportWallShowInfo;
	}

	public static BattleReportWallDailyOneDayShowInfo _0024QWb(ProBattleReportWallDailyInfo _1)
	{
		BattleReportWallDailyOneDayShowInfo battleReportWallDailyOneDayShowInfo = new BattleReportWallDailyOneDayShowInfo();
		battleReportWallDailyOneDayShowInfo.DayTime = new DateTime(_1.DailyDate);
		foreach (ProBattleReportWallShowInfo info in _1.Infos)
		{
			battleReportWallDailyOneDayShowInfo.Infos.Add(_0024RWb(info));
		}
		return battleReportWallDailyOneDayShowInfo;
	}

	public static BattleReportWallWeeklyShowInfo _0024rWb(ProBattleReportWallWeeklyInfo _1)
	{
		BattleReportWallWeeklyShowInfo battleReportWallWeeklyShowInfo = new BattleReportWallWeeklyShowInfo();
		battleReportWallWeeklyShowInfo.LastRefreshSuccTime = new DateTime(_1.LastRefreshSuccTime);
		foreach (ProBattleReportWallShowInfo info in _1.Infos)
		{
			battleReportWallWeeklyShowInfo.Infos.Add(_0024RWb(info));
		}
		return battleReportWallWeeklyShowInfo;
	}

	public static BattleReportWallShowInfo _0024RWb(ProBattleReportWallShowInfo _1)
	{
		BattleReportWallShowInfo battleReportWallShowInfo = new BattleReportWallShowInfo();
		battleReportWallShowInfo.InstanceId = _1.InstanceId;
		battleReportWallShowInfo.WinCharIds.AddRange(_1.WinCharIds);
		battleReportWallShowInfo.LoseCharIds.AddRange(_1.LoseCharIds);
		battleReportWallShowInfo.Tags.AddRange(_1.Tags);
		battleReportWallShowInfo.CreatedTime = _1.CreatedTime;
		battleReportWallShowInfo.WatchCount = _1.WatchCount;
		battleReportWallShowInfo.IsLike = _1.IsLike;
		battleReportWallShowInfo.LikeCount = _1.LikeCount;
		return battleReportWallShowInfo;
	}

	public static ProBossChallengeExResultScoreInfo _0024sWb(BossChallengeExResultScoreInfo _1)
	{
		return new ProBossChallengeExResultScoreInfo
		{
			Difficulty = _1.Difficulty,
			RoundCount = _1.RoundCount
		};
	}

	public static BossChallengeExResultScoreInfo _0024SWb(ProBossChallengeExResultScoreInfo _1)
	{
		return new BossChallengeExResultScoreInfo
		{
			Difficulty = _1.Difficulty,
			RoundCount = _1.RoundCount
		};
	}

	public static ProBossChallengeExResultLevelInfo _0024tWb(BossChallengeExResultLevelInfo _1)
	{
		ProBossChallengeExResultLevelInfo proBossChallengeExResultLevelInfo = new ProBossChallengeExResultLevelInfo
		{
			Id = _1.Id,
			RoundCount = _1.RoundCount
		};
		foreach (CharSimpleInfo usedCharSimpleInfo in _1.UsedCharSimpleInfos)
		{
			proBossChallengeExResultLevelInfo.UsedCharSimpleInfos.Add(_0024IXb(usedCharSimpleInfo));
		}
		return proBossChallengeExResultLevelInfo;
	}

	public static BossChallengeExResultLevelInfo _0024TWb(ProBossChallengeExResultLevelInfo _1)
	{
		BossChallengeExResultLevelInfo bossChallengeExResultLevelInfo = new BossChallengeExResultLevelInfo
		{
			Id = _1.Id,
			RoundCount = _1.RoundCount
		};
		foreach (ProCharSimpleInfo usedCharSimpleInfo in _1.UsedCharSimpleInfos)
		{
			bossChallengeExResultLevelInfo.UsedCharSimpleInfos.Add(_0024iXb(usedCharSimpleInfo));
		}
		return bossChallengeExResultLevelInfo;
	}

	public static ProBossChallengeExResultInfo _0024uWb(BossChallengeExResultInfo _1)
	{
		ProBossChallengeExResultInfo proBossChallengeExResultInfo = new ProBossChallengeExResultInfo
		{
			ScoreInfo = _0024sWb(_1.ScoreInfo)
		};
		foreach (BossChallengeExResultLevelInfo levelInfo in _1.LevelInfos)
		{
			proBossChallengeExResultInfo.LevelInfos.Add(_0024tWb(levelInfo));
		}
		return proBossChallengeExResultInfo;
	}

	public static BossChallengeExResultInfo _0024UWb(ProBossChallengeExResultInfo _1)
	{
		BossChallengeExResultInfo bossChallengeExResultInfo = new BossChallengeExResultInfo
		{
			ScoreInfo = _0024SWb(_1.ScoreInfo)
		};
		foreach (ProBossChallengeExResultLevelInfo levelInfo in _1.LevelInfos)
		{
			bossChallengeExResultInfo.LevelInfos.Add(_0024TWb(levelInfo));
		}
		return bossChallengeExResultInfo;
	}

	public static ProBossChallengeExLevelInfo _0024vWb(BossChallengeExLevelInfo _1)
	{
		ProBossChallengeExLevelInfo proBossChallengeExLevelInfo = new ProBossChallengeExLevelInfo
		{
			Id = _1.Id,
			RoundNum = _1.RoundNum,
			State = (int)_1.State
		};
		foreach (CharSimpleInfo usedCharSimpleInfo in _1.UsedCharSimpleInfos)
		{
			proBossChallengeExLevelInfo.UsedCharSimpleInfos.Add(_0024IXb(usedCharSimpleInfo));
		}
		return proBossChallengeExLevelInfo;
	}

	public static BossChallengeExLevelInfo _0024VWb(ProBossChallengeExLevelInfo _1)
	{
		BossChallengeExLevelInfo bossChallengeExLevelInfo = new BossChallengeExLevelInfo
		{
			Id = _1.Id,
			RoundNum = _1.RoundNum,
			State = (BossChallengeExLevelSate)_1.State
		};
		foreach (ProCharSimpleInfo usedCharSimpleInfo in _1.UsedCharSimpleInfos)
		{
			bossChallengeExLevelInfo.UsedCharSimpleInfos.Add(_0024iXb(usedCharSimpleInfo));
		}
		return bossChallengeExLevelInfo;
	}

	public static ProBossChallengeExEntryInfo _0024wWb(BossChallengeExEntryInfo _1)
	{
		ProBossChallengeExEntryInfo proBossChallengeExEntryInfo = new ProBossChallengeExEntryInfo
		{
			Id = _1.Id,
			SweepTimes = _1.SweepTimes,
			NormalBestResult = _0024uWb(_1.NormalBestResult),
			ChallengeBestResult = _0024uWb(_1.ChallengeBestResult)
		};
		foreach (KeyValuePair<int, BossChallengeExLevelInfo> levelInfo in _1.LevelInfos)
		{
			proBossChallengeExEntryInfo.LevelInfos.Add(_0024vWb(levelInfo.Value));
		}
		return proBossChallengeExEntryInfo;
	}

	public static BossChallengeExEntryInfo _0024WWb(ProBossChallengeExEntryInfo _1)
	{
		BossChallengeExEntryInfo bossChallengeExEntryInfo = new BossChallengeExEntryInfo
		{
			Id = _1.Id,
			SweepTimes = _1.SweepTimes,
			NormalBestResult = _0024UWb(_1.NormalBestResult),
			ChallengeBestResult = _0024UWb(_1.ChallengeBestResult)
		};
		foreach (ProBossChallengeExLevelInfo levelInfo in _1.LevelInfos)
		{
			bossChallengeExEntryInfo.LevelInfos.Add(levelInfo.Id, _0024VWb(levelInfo));
		}
		return bossChallengeExEntryInfo;
	}

	public static ProBossChallengeExtSignFormationsInfo _0024xWb(ActorSign _1, BossChallengeExSignFormationInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProBossChallengeExtSignFormationsInfo proBossChallengeExtSignFormationsInfo = new ProBossChallengeExtSignFormationsInfo();
		proBossChallengeExtSignFormationsInfo.Sign = (int)_1;
		foreach (KeyValuePair<int, List<int>> indexFormationInfo in _1.IndexFormationInfos)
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

	public static BossChallengeExSignFormationInfo _0024XWb(ProBossChallengeExtSignFormationsInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BossChallengeExSignFormationInfo bossChallengeExSignFormationInfo = new BossChallengeExSignFormationInfo();
		foreach (ProBossChallengeExtFormationInfo formationInfo in _1.FormationInfos)
		{
			List<int> list = new List<int>();
			list.AddRange(formationInfo.CharIds);
			bossChallengeExSignFormationInfo.IndexFormationInfos.set_Item(formationInfo.Index, list);
		}
		return bossChallengeExSignFormationInfo;
	}

	public static BossChallengeEntryInfo _0024yWb(ProBossChallengeEntryInfo _1)
	{
		List<BossChallengeNodeInfo> list = new List<BossChallengeNodeInfo>();
		foreach (ProBossChallengeNodeInfo nodeInfo in _1.NodeInfos)
		{
			list.Add(_0024zWb(nodeInfo));
		}
		return new BossChallengeEntryInfo(_1.EntryId, _1.HistoryMaxScore, list);
	}

	public static ProBossChallengeEntryInfo _0024YWb(BossChallengeEntryInfo _1)
	{
		ProBossChallengeEntryInfo proBossChallengeEntryInfo = new ProBossChallengeEntryInfo
		{
			EntryId = _1.EntryId,
			HistoryMaxScore = _1.HistoryMaxScore
		};
		foreach (KeyValuePair<int, BossChallengeNodeInfo> nodeInfo in _1.NodeInfos)
		{
			proBossChallengeEntryInfo.NodeInfos.Add(_0024ZWb(nodeInfo.Value));
		}
		return proBossChallengeEntryInfo;
	}

	public static BossChallengeNodeInfo _0024zWb(ProBossChallengeNodeInfo _1)
	{
		return new BossChallengeNodeInfo(_1.NodeId, _1.NodeScore, _1.UsedCharIds);
	}

	public static ProBossChallengeNodeInfo _0024ZWb(BossChallengeNodeInfo _1)
	{
		ProBossChallengeNodeInfo proBossChallengeNodeInfo = new ProBossChallengeNodeInfo
		{
			NodeId = _1.NodeId,
			NodeScore = _1.NodeScore
		};
		foreach (int usedCharId in _1.UsedCharIds)
		{
			proBossChallengeNodeInfo.UsedCharIds.Add(usedCharId);
		}
		return proBossChallengeNodeInfo;
	}

	public static ProBotGameBattleDisplayCharInfo _0024axb(BotGameBattleDisplayCharInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProBotGameBattleDisplayCharInfo
		{
			CharId = _1.CharId,
			Damage = _1.Damage,
			BeDamaged = _1.BeDamaged,
			Heal = _1.Heal
		};
	}

	public static BotGameBattleDisplayCharInfo _0024Axb(ProBotGameBattleDisplayCharInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new BotGameBattleDisplayCharInfo
		{
			CharId = _1.CharId,
			Damage = _1.Damage,
			BeDamaged = _1.BeDamaged,
			Heal = _1.Heal
		};
	}

	public static ProBotGameBattleDisplayInfo _0024bxb(BotGameBattleDisplayInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProBotGameBattleDisplayInfo proBotGameBattleDisplayInfo = new ProBotGameBattleDisplayInfo
		{
			TotalDamage = _1.TotalDamage,
			TotalBeDamaged = _1.TotalBeDamaged,
			TotalHeal = _1.TotalHeal
		};
		if (_1.CharInfos != null)
		{
			foreach (BotGameBattleDisplayCharInfo charInfo in _1.CharInfos)
			{
				ProBotGameBattleDisplayCharInfo proBotGameBattleDisplayCharInfo = _0024axb(charInfo);
				if (proBotGameBattleDisplayCharInfo != null)
				{
					proBotGameBattleDisplayInfo.CharInfos.Add(proBotGameBattleDisplayCharInfo);
				}
			}
		}
		return proBotGameBattleDisplayInfo;
	}

	public static BotGameBattleDisplayInfo _0024Bxb(ProBotGameBattleDisplayInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BotGameBattleDisplayInfo botGameBattleDisplayInfo = new BotGameBattleDisplayInfo
		{
			TotalDamage = _1.TotalDamage,
			TotalBeDamaged = _1.TotalBeDamaged,
			TotalHeal = _1.TotalHeal
		};
		foreach (ProBotGameBattleDisplayCharInfo charInfo in _1.CharInfos)
		{
			BotGameBattleDisplayCharInfo botGameBattleDisplayCharInfo = _0024Axb(charInfo);
			if (botGameBattleDisplayCharInfo != null)
			{
				botGameBattleDisplayInfo.CharInfos.Add(botGameBattleDisplayCharInfo);
			}
		}
		return botGameBattleDisplayInfo;
	}

	public static ProBotGameJoinModeInfo _0024cxb(BotGameJoinModeInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProBotGameJoinModeInfo proBotGameJoinModeInfo = new ProBotGameJoinModeInfo();
		if (_1.P0Rank != null)
		{
			foreach (KeyValuePair<int, int> item in _1.P0Rank)
			{
				proBotGameJoinModeInfo.P0Rank.Add(item.Key, item.Value);
			}
		}
		if (_1.P0Weight != null)
		{
			foreach (KeyValuePair<int, int> item2 in _1.P0Weight)
			{
				proBotGameJoinModeInfo.P0Weight.Add(item2.Key, item2.Value);
			}
		}
		proBotGameJoinModeInfo.Id = _1.Id;
		return proBotGameJoinModeInfo;
	}

	public static BotGameJoinModeInfo _0024Cxb(ProBotGameJoinModeInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BotGameJoinModeInfo botGameJoinModeInfo = new BotGameJoinModeInfo();
		if (_1.P0Rank != null)
		{
			botGameJoinModeInfo.P0Rank = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> item in _1.P0Rank)
			{
				botGameJoinModeInfo.P0Rank.Add(item.Key, item.Value);
			}
		}
		if (_1.P0Weight != null)
		{
			botGameJoinModeInfo.P0Weight = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> item2 in _1.P0Weight)
			{
				botGameJoinModeInfo.P0Weight.Add(item2.Key, item2.Value);
			}
		}
		botGameJoinModeInfo.Id = _1.Id;
		return botGameJoinModeInfo;
	}

	public static ProBotGameBottedInfo _0024dxb(BotGameBottedInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProBotGameBottedInfo proBotGameBottedInfo = new ProBotGameBottedInfo();
		if (_1.BotUserInfos != null)
		{
			foreach (KeyValuePair<string, int> botUserInfo in _1.BotUserInfos)
			{
				proBotGameBottedInfo.BotUserInfos.Add(botUserInfo.Key, botUserInfo.Value);
			}
		}
		if (_1.BeBottedUserInfos != null)
		{
			foreach (KeyValuePair<string, int> beBottedUserInfo in _1.BeBottedUserInfos)
			{
				proBotGameBottedInfo.BottedUserInfos.Add(beBottedUserInfo.Key, beBottedUserInfo.Value);
			}
		}
		proBotGameBottedInfo.BeBottedPointTotal = _1.BeBottedPointTotal;
		proBotGameBottedInfo.BeBottedScoreMaxUserId = _1.BeBottedScoreMaxUserId;
		proBotGameBottedInfo.BeBottedScoreMax = _1.BeBottedScoreMax;
		proBotGameBottedInfo.MyReportId = _1.MyReportId;
		return proBotGameBottedInfo;
	}

	public static BotGameBottedInfo _0024Dxb(ProBotGameBottedInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BotGameBottedInfo botGameBottedInfo = new BotGameBottedInfo();
		if (_1.BotUserInfos != null)
		{
			botGameBottedInfo.BotUserInfos = new Dictionary<string, int>();
			foreach (KeyValuePair<string, int> botUserInfo in _1.BotUserInfos)
			{
				botGameBottedInfo.BotUserInfos.Add(botUserInfo.Key, botUserInfo.Value);
			}
		}
		if (_1.BottedUserInfos != null)
		{
			botGameBottedInfo.BeBottedUserInfos = new Dictionary<string, int>();
			foreach (KeyValuePair<string, int> bottedUserInfo in _1.BottedUserInfos)
			{
				botGameBottedInfo.BeBottedUserInfos.Add(bottedUserInfo.Key, bottedUserInfo.Value);
			}
		}
		botGameBottedInfo.BeBottedPointTotal = _1.BeBottedPointTotal;
		botGameBottedInfo.BeBottedScoreMaxUserId = _1.BeBottedScoreMaxUserId;
		botGameBottedInfo.BeBottedScoreMax = _1.BeBottedScoreMax;
		botGameBottedInfo.MyReportId = _1.MyReportId;
		return botGameBottedInfo;
	}

	public static ProBotGameDisplayInfo _0024exb(BotGameDisplayInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProBotGameDisplayInfo proBotGameDisplayInfo = new ProBotGameDisplayInfo();
		if (_1.MissionTitles != null)
		{
			foreach (int missionTitle in _1.MissionTitles)
			{
				proBotGameDisplayInfo.MissionTitles.Add(missionTitle);
			}
		}
		if (_1.JoinModeInfos != null)
		{
			foreach (KeyValuePair<int, BotGameJoinModeInfo> joinModeInfo in _1.JoinModeInfos)
			{
				proBotGameDisplayInfo.JoinModeInfos.Add(joinModeInfo.Key, _0024cxb(joinModeInfo.Value));
			}
		}
		if (_1.FormationPosInfos != null)
		{
			foreach (CharSimplestInfo formationPosInfo in _1.FormationPosInfos)
			{
				proBotGameDisplayInfo.FormationPosInfos.Add(_0024JXb(formationPosInfo));
			}
		}
		proBotGameDisplayInfo.UserId = _1.UserId;
		proBotGameDisplayInfo.JoinModeWeight = _1.JoinModeWeight;
		return proBotGameDisplayInfo;
	}

	public static BotGameDisplayInfo _0024Exb(ProBotGameDisplayInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BotGameDisplayInfo botGameDisplayInfo = new BotGameDisplayInfo();
		if (_1.MissionTitles != null)
		{
			botGameDisplayInfo.MissionTitles = new List<int>();
			foreach (int missionTitle in _1.MissionTitles)
			{
				botGameDisplayInfo.MissionTitles.Add(missionTitle);
			}
		}
		if (_1.JoinModeInfos != null)
		{
			botGameDisplayInfo.JoinModeInfos = new Dictionary<int, BotGameJoinModeInfo>();
			foreach (KeyValuePair<int, ProBotGameJoinModeInfo> joinModeInfo in _1.JoinModeInfos)
			{
				botGameDisplayInfo.JoinModeInfos.Add(joinModeInfo.Key, _0024Cxb(joinModeInfo.Value));
			}
		}
		if (_1.FormationPosInfos != null)
		{
			botGameDisplayInfo.FormationPosInfos = new List<CharSimplestInfo>();
			foreach (ProCharSimplestInfo formationPosInfo in _1.FormationPosInfos)
			{
				botGameDisplayInfo.FormationPosInfos.Add(_0024jXb(formationPosInfo));
			}
		}
		botGameDisplayInfo.UserId = _1.UserId;
		botGameDisplayInfo.JoinModeWeight = _1.JoinModeWeight;
		return botGameDisplayInfo;
	}

	public static ProBotGameMissionRedisInfo _0024fxb(BotGameMissionRedisInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProBotGameMissionRedisInfo proBotGameMissionRedisInfo = new ProBotGameMissionRedisInfo();
		if (_1.UserIds != null)
		{
			foreach (string userId in _1.UserIds)
			{
				proBotGameMissionRedisInfo.UserIds.Add(userId);
			}
		}
		proBotGameMissionRedisInfo.Id = _1.Id;
		proBotGameMissionRedisInfo.IsComplete = _1.IsComplete;
		proBotGameMissionRedisInfo.TotalUsers = _1.TotalUsers;
		return proBotGameMissionRedisInfo;
	}

	public static BotGameMissionRedisInfo _0024Fxb(ProBotGameMissionRedisInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BotGameMissionRedisInfo botGameMissionRedisInfo = new BotGameMissionRedisInfo();
		if (_1.UserIds != null)
		{
			botGameMissionRedisInfo.UserIds = new List<string>();
			foreach (string userId in _1.UserIds)
			{
				botGameMissionRedisInfo.UserIds.Add(userId);
			}
		}
		botGameMissionRedisInfo.Id = _1.Id;
		botGameMissionRedisInfo.IsComplete = _1.IsComplete;
		botGameMissionRedisInfo.TotalUsers = _1.TotalUsers;
		return botGameMissionRedisInfo;
	}

	public static ProBotGameBattleMissionRedisInfo _0024gxb(BotGameBattleMissionRedisInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProBotGameBattleMissionRedisInfo proBotGameBattleMissionRedisInfo = new ProBotGameBattleMissionRedisInfo();
		if (_1.UserIds != null)
		{
			foreach (string userId in _1.UserIds)
			{
				proBotGameBattleMissionRedisInfo.UserIds.Add(userId);
			}
		}
		proBotGameBattleMissionRedisInfo.Id = _1.Id;
		proBotGameBattleMissionRedisInfo.IsComplete = _1.IsComplete;
		return proBotGameBattleMissionRedisInfo;
	}

	public static BotGameBattleMissionRedisInfo _0024Gxb(ProBotGameBattleMissionRedisInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BotGameBattleMissionRedisInfo botGameBattleMissionRedisInfo = new BotGameBattleMissionRedisInfo();
		if (_1.UserIds != null)
		{
			botGameBattleMissionRedisInfo.UserIds = new List<string>();
			foreach (string userId in _1.UserIds)
			{
				botGameBattleMissionRedisInfo.UserIds.Add(userId);
			}
		}
		botGameBattleMissionRedisInfo.Id = _1.Id;
		botGameBattleMissionRedisInfo.IsComplete = _1.IsComplete;
		return botGameBattleMissionRedisInfo;
	}

	public static ProBotGameGSEntryInfo _0024hxb(BotGameGSEntryInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProBotGameGSEntryInfo proBotGameGSEntryInfo = new ProBotGameGSEntryInfo();
		if (_1.MissionRewardGet != null)
		{
			foreach (KeyValuePair<int, bool> item in _1.MissionRewardGet)
			{
				proBotGameGSEntryInfo.MissionRewardGet.Add(item.Key, item.Value);
			}
		}
		if (_1.BattleMissionRewardGet != null)
		{
			foreach (KeyValuePair<int, bool> item2 in _1.BattleMissionRewardGet)
			{
				proBotGameGSEntryInfo.BattleMissionRewardGet.Add(item2.Key, item2.Value);
			}
		}
		proBotGameGSEntryInfo.DisplayInfo = _0024exb(_1.DisplayInfo);
		proBotGameGSEntryInfo.EntryId = _1.EntryId;
		proBotGameGSEntryInfo.IsJoin = _1.IsJoin;
		proBotGameGSEntryInfo.IsSyncInstance = _1.IsSyncInstance;
		proBotGameGSEntryInfo.BattleRewardScore = _1.BattleRewardScore;
		proBotGameGSEntryInfo.HisBattleScore = _1.HisBattleScore;
		proBotGameGSEntryInfo.HisReportId = _1.HisReportId;
		proBotGameGSEntryInfo.MatchStartTime = _1.MatchStartTime.Ticks;
		proBotGameGSEntryInfo.SeasonEndTime = _1.SeasonEndTime.Ticks;
		return proBotGameGSEntryInfo;
	}

	public static BotGameGSEntryInfo _0024Hxb(ProBotGameGSEntryInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BotGameGSEntryInfo botGameGSEntryInfo = new BotGameGSEntryInfo(_1.EntryId);
		if (_1.MissionRewardGet != null)
		{
			botGameGSEntryInfo.MissionRewardGet = new Dictionary<int, bool>();
			foreach (KeyValuePair<int, bool> item in _1.MissionRewardGet)
			{
				botGameGSEntryInfo.MissionRewardGet.Add(item.Key, item.Value);
			}
		}
		if (_1.BattleMissionRewardGet != null)
		{
			botGameGSEntryInfo.BattleMissionRewardGet = new Dictionary<int, bool>();
			foreach (KeyValuePair<int, bool> item2 in _1.BattleMissionRewardGet)
			{
				botGameGSEntryInfo.BattleMissionRewardGet.Add(item2.Key, item2.Value);
			}
		}
		botGameGSEntryInfo.DisplayInfo = _0024Exb(_1.DisplayInfo);
		botGameGSEntryInfo.IsJoin = _1.IsJoin;
		botGameGSEntryInfo.IsSyncInstance = _1.IsSyncInstance;
		botGameGSEntryInfo.BattleRewardScore = _1.BattleRewardScore;
		botGameGSEntryInfo.HisBattleScore = _1.HisBattleScore;
		botGameGSEntryInfo.HisReportId = _1.HisReportId;
		botGameGSEntryInfo.MatchStartTime = new DateTime(_1.MatchStartTime);
		botGameGSEntryInfo.SeasonEndTime = new DateTime(_1.SeasonEndTime);
		return botGameGSEntryInfo;
	}

	public static ProBotGameSeasonRedisInfo _0024ixb(BotGameSeasonRedisInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProBotGameSeasonRedisInfo proBotGameSeasonRedisInfo = new ProBotGameSeasonRedisInfo();
		if (_1.GlobalMissionInfs != null)
		{
			foreach (KeyValuePair<int, BotGameMissionRedisInfo> globalMissionInf in _1.GlobalMissionInfs)
			{
				proBotGameSeasonRedisInfo.GlobalMissionInfs.Add(globalMissionInf.Key, _0024fxb(globalMissionInf.Value));
			}
		}
		if (_1.BattleMissionInfos != null)
		{
			foreach (KeyValuePair<int, BotGameBattleMissionRedisInfo> battleMissionInfo in _1.BattleMissionInfos)
			{
				proBotGameSeasonRedisInfo.BattleMissionInfos.Add(battleMissionInfo.Key, _0024gxb(battleMissionInfo.Value));
			}
		}
		proBotGameSeasonRedisInfo.EntryId = _1.EntryId;
		proBotGameSeasonRedisInfo.TotalBotPoints = _1.TotalBotPoints;
		return proBotGameSeasonRedisInfo;
	}

	public static BotGameSeasonRedisInfo _0024Ixb(ProBotGameSeasonRedisInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BotGameSeasonRedisInfo botGameSeasonRedisInfo = new BotGameSeasonRedisInfo();
		if (_1.GlobalMissionInfs != null)
		{
			botGameSeasonRedisInfo.GlobalMissionInfs = new Dictionary<int, BotGameMissionRedisInfo>();
			foreach (KeyValuePair<int, ProBotGameMissionRedisInfo> globalMissionInf in _1.GlobalMissionInfs)
			{
				botGameSeasonRedisInfo.GlobalMissionInfs.Add(globalMissionInf.Key, _0024Fxb(globalMissionInf.Value));
			}
		}
		if (_1.BattleMissionInfos != null)
		{
			botGameSeasonRedisInfo.BattleMissionInfos = new Dictionary<int, BotGameBattleMissionRedisInfo>();
			foreach (KeyValuePair<int, ProBotGameBattleMissionRedisInfo> battleMissionInfo in _1.BattleMissionInfos)
			{
				botGameSeasonRedisInfo.BattleMissionInfos.Add(battleMissionInfo.Key, _0024Gxb(battleMissionInfo.Value));
			}
		}
		botGameSeasonRedisInfo.EntryId = _1.EntryId;
		botGameSeasonRedisInfo.TotalBotPoints = _1.TotalBotPoints;
		return botGameSeasonRedisInfo;
	}

	public static ProBotGamePlayerRedisInfo _0024jxb(BotGamePlayerRedisInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProBotGamePlayerRedisInfo
		{
			DisplayInfo = _0024exb(_1.DisplayInfo),
			UserId = _1.UserId,
			BottedInfo = _0024dxb(_1.BottedInfo)
		};
	}

	public static BotGamePlayerRedisInfo _0024Jxb(ProBotGamePlayerRedisInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new BotGamePlayerRedisInfo
		{
			DisplayInfo = _0024Exb(_1.DisplayInfo),
			UserId = _1.UserId,
			BottedInfo = _0024Dxb(_1.BottedInfo)
		};
	}

	public static ProBotGameCSSPlayerInfo _0024kxb(BotGameCSSPlayerInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProBotGameCSSPlayerInfo
		{
			DisplayInfo = _0024exb(_1.DisplayInfo),
			EntryId = _1.EntryId,
			IsJoin = _1.IsJoin,
			JoinTime = _1.JoinTime.Ticks,
			UserId = _1.UserId,
			BottedInfo = _0024dxb(_1.BottedInfo),
			BestBattleDisplayInfo = _0024bxb(_1.BestBattleDisplayInfo)
		};
	}

	public static BotGameCSSPlayerInfo _0024Kxb(ProBotGameCSSPlayerInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new BotGameCSSPlayerInfo
		{
			DisplayInfo = _0024Exb(_1.DisplayInfo),
			EntryId = _1.EntryId,
			IsJoin = _1.IsJoin,
			JoinTime = new DateTime(_1.JoinTime),
			UserId = _1.UserId,
			BottedInfo = _0024Dxb(_1.BottedInfo),
			BestBattleDisplayInfo = _0024Bxb(_1.BestBattleDisplayInfo)
		};
	}

	public static ProBotGameCSSMissionInfo _0024lxb(BotGameCSSMissionInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProBotGameCSSMissionInfo proBotGameCSSMissionInfo = new ProBotGameCSSMissionInfo();
		if (_1.UserIds != null)
		{
			foreach (string userId in _1.UserIds)
			{
				proBotGameCSSMissionInfo.UserIds.Add(userId);
			}
		}
		if (_1.DisplayUserIds != null)
		{
			foreach (string displayUserId in _1.DisplayUserIds)
			{
				proBotGameCSSMissionInfo.DisplayUserIds.Add(displayUserId);
			}
		}
		proBotGameCSSMissionInfo.Id = _1.Id;
		proBotGameCSSMissionInfo.IsComplete = _1.IsComplete;
		return proBotGameCSSMissionInfo;
	}

	public static BotGameCSSMissionInfo _0024Lxb(ProBotGameCSSMissionInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BotGameCSSMissionInfo botGameCSSMissionInfo = new BotGameCSSMissionInfo();
		if (_1.UserIds != null)
		{
			botGameCSSMissionInfo.UserIds = new HashSet<string>();
			foreach (string userId in _1.UserIds)
			{
				botGameCSSMissionInfo.UserIds.Add(userId);
			}
		}
		if (_1.DisplayUserIds != null)
		{
			botGameCSSMissionInfo.DisplayUserIds = new List<string>();
			foreach (string displayUserId in _1.DisplayUserIds)
			{
				botGameCSSMissionInfo.DisplayUserIds.Add(displayUserId);
			}
		}
		botGameCSSMissionInfo.Id = _1.Id;
		botGameCSSMissionInfo.IsComplete = _1.IsComplete;
		return botGameCSSMissionInfo;
	}

	public static ProBotGameCSSBattleMissionInfo _0024mxb(BotGameCSSBattleMissionInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProBotGameCSSBattleMissionInfo proBotGameCSSBattleMissionInfo = new ProBotGameCSSBattleMissionInfo();
		if (_1.UserIds != null)
		{
			foreach (string userId in _1.UserIds)
			{
				proBotGameCSSBattleMissionInfo.UserIds.Add(userId);
			}
		}
		if (_1.UserScores != null)
		{
			foreach (KeyValuePair<string, int> userScore in _1.UserScores)
			{
				proBotGameCSSBattleMissionInfo.UserScores.set_Item(userScore.Key, userScore.Value);
			}
		}
		proBotGameCSSBattleMissionInfo.Id = _1.Id;
		proBotGameCSSBattleMissionInfo.IsComplete = _1.IsComplete;
		return proBotGameCSSBattleMissionInfo;
	}

	public static BotGameCSSBattleMissionInfo _0024Mxb(ProBotGameCSSBattleMissionInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BotGameCSSBattleMissionInfo botGameCSSBattleMissionInfo = new BotGameCSSBattleMissionInfo();
		if (_1.UserIds != null)
		{
			botGameCSSBattleMissionInfo.UserIds = new List<string>();
			foreach (string userId in _1.UserIds)
			{
				botGameCSSBattleMissionInfo.UserIds.Add(userId);
			}
		}
		if (_1.UserScores != null)
		{
			foreach (KeyValuePair<string, int> userScore in _1.UserScores)
			{
				botGameCSSBattleMissionInfo.UserScores.set_Item(userScore.Key, userScore.Value);
			}
		}
		botGameCSSBattleMissionInfo.Id = _1.Id;
		botGameCSSBattleMissionInfo.IsComplete = _1.IsComplete;
		return botGameCSSBattleMissionInfo;
	}

	public static ProBotGameCSSSeasonInfo _0024nxb(BotGameCSSSeasonInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProBotGameCSSSeasonInfo proBotGameCSSSeasonInfo = new ProBotGameCSSSeasonInfo();
		if (_1.GlobalMissionInfos != null)
		{
			foreach (KeyValuePair<int, BotGameCSSMissionInfo> globalMissionInfo in _1.GlobalMissionInfos)
			{
				proBotGameCSSSeasonInfo.GlobalMissionInfos.Add(globalMissionInfo.Key, _0024lxb(globalMissionInfo.Value));
			}
		}
		if (_1.BattleMissionInfos != null)
		{
			foreach (KeyValuePair<int, BotGameCSSBattleMissionInfo> battleMissionInfo in _1.BattleMissionInfos)
			{
				proBotGameCSSSeasonInfo.BattleMissionInfos.Add(battleMissionInfo.Key, _0024mxb(battleMissionInfo.Value));
			}
		}
		proBotGameCSSSeasonInfo.EntryId = _1.EntryId;
		proBotGameCSSSeasonInfo.CurStage = (int)_1.CurStage;
		proBotGameCSSSeasonInfo.MatchStartTime = _1.MatchStartTime.Ticks;
		proBotGameCSSSeasonInfo.SeasonEndTime = _1.SeasonEndTime.Ticks;
		proBotGameCSSSeasonInfo.TotalBotPoints = _1.TotalBotPoints;
		proBotGameCSSSeasonInfo.SeasonReward = _1.SeasonReward;
		return proBotGameCSSSeasonInfo;
	}

	public static BotGameCSSSeasonInfo _0024Nxb(ProBotGameCSSSeasonInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BotGameCSSSeasonInfo botGameCSSSeasonInfo = new BotGameCSSSeasonInfo(_1.EntryId);
		if (_1.GlobalMissionInfos != null)
		{
			botGameCSSSeasonInfo.GlobalMissionInfos = new Dictionary<int, BotGameCSSMissionInfo>();
			foreach (KeyValuePair<int, ProBotGameCSSMissionInfo> globalMissionInfo in _1.GlobalMissionInfos)
			{
				botGameCSSSeasonInfo.GlobalMissionInfos.Add(globalMissionInfo.Key, _0024Lxb(globalMissionInfo.Value));
			}
		}
		if (_1.BattleMissionInfos != null)
		{
			botGameCSSSeasonInfo.BattleMissionInfos = new Dictionary<int, BotGameCSSBattleMissionInfo>();
			foreach (KeyValuePair<int, ProBotGameCSSBattleMissionInfo> battleMissionInfo in _1.BattleMissionInfos)
			{
				botGameCSSSeasonInfo.BattleMissionInfos.Add(battleMissionInfo.Key, _0024Mxb(battleMissionInfo.Value));
			}
		}
		botGameCSSSeasonInfo.CurStage = (BotGameSeasonStage)_1.CurStage;
		botGameCSSSeasonInfo.MatchStartTime = new DateTime(_1.MatchStartTime);
		botGameCSSSeasonInfo.SeasonEndTime = new DateTime(_1.SeasonEndTime);
		botGameCSSSeasonInfo.TotalBotPoints = _1.TotalBotPoints;
		botGameCSSSeasonInfo.SeasonReward = _1.SeasonReward;
		return botGameCSSSeasonInfo;
	}

	public static ProBotGamePreviewBotItemInfo _0024oxb(BotGamePreviewBotItemInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProBotGamePreviewBotItemInfo
		{
			DisplayInfo = _0024exb(_1.DisplayInfo),
			Rank = _1.Rank,
			Score = _1.Score,
			BeBotPoints = _1.BeBotPoints,
			GetBotBonus = _1.GetBotBonus
		};
	}

	public static BotGamePreviewBotItemInfo _0024Oxb(ProBotGamePreviewBotItemInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new BotGamePreviewBotItemInfo
		{
			DisplayInfo = _0024Exb(_1.DisplayInfo),
			Rank = _1.Rank,
			Score = _1.Score,
			BeBotPoints = _1.BeBotPoints,
			GetBotBonus = _1.GetBotBonus
		};
	}

	public static ProBotGameChampionRedisInfo _0024pxb(BotGameChampionRedisInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProBotGameChampionRedisInfo proBotGameChampionRedisInfo = new ProBotGameChampionRedisInfo();
		proBotGameChampionRedisInfo.EntryId = _1.EntryId;
		proBotGameChampionRedisInfo.Level = _1.Level;
		proBotGameChampionRedisInfo.HeadIcon = _1.HeadIcon;
		proBotGameChampionRedisInfo.Score = _1.Score;
		proBotGameChampionRedisInfo.UserId = _1.UserId;
		proBotGameChampionRedisInfo.Name = _1.Name;
		proBotGameChampionRedisInfo.EquipTitleId = _1.EquipTitleId;
		proBotGameChampionRedisInfo.BattleDisplayInfo = _0024bxb(_1.BattleDisplayInfo);
		if (_1.FormationPosInfos != null)
		{
			foreach (CharSimplestInfo formationPosInfo in _1.FormationPosInfos)
			{
				proBotGameChampionRedisInfo.FormationPosInfos.Add(_0024JXb(formationPosInfo));
			}
		}
		if (_1.JoinModeInfos != null)
		{
			foreach (BotGameJoinModeInfo joinModeInfo in _1.JoinModeInfos)
			{
				proBotGameChampionRedisInfo.JoinModeInfos.Add(_0024cxb(joinModeInfo));
			}
		}
		return proBotGameChampionRedisInfo;
	}

	public static BotGameChampionRedisInfo _0024Pxb(ProBotGameChampionRedisInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BotGameChampionRedisInfo botGameChampionRedisInfo = new BotGameChampionRedisInfo();
		botGameChampionRedisInfo.EntryId = _1.EntryId;
		botGameChampionRedisInfo.Level = _1.Level;
		botGameChampionRedisInfo.HeadIcon = _1.HeadIcon;
		botGameChampionRedisInfo.Score = _1.Score;
		botGameChampionRedisInfo.UserId = _1.UserId;
		botGameChampionRedisInfo.Name = _1.Name;
		botGameChampionRedisInfo.EquipTitleId = _1.EquipTitleId;
		botGameChampionRedisInfo.BattleDisplayInfo = _0024Bxb(_1.BattleDisplayInfo);
		if (_1.FormationPosInfos != null && _1.FormationPosInfos.Count > 0)
		{
			botGameChampionRedisInfo.FormationPosInfos = new List<CharSimplestInfo>();
			foreach (ProCharSimplestInfo formationPosInfo in _1.FormationPosInfos)
			{
				botGameChampionRedisInfo.FormationPosInfos.Add(_0024jXb(formationPosInfo));
			}
		}
		if (_1.JoinModeInfos != null && _1.JoinModeInfos.Count > 0)
		{
			botGameChampionRedisInfo.JoinModeInfos = new List<BotGameJoinModeInfo>();
			foreach (ProBotGameJoinModeInfo joinModeInfo in _1.JoinModeInfos)
			{
				botGameChampionRedisInfo.JoinModeInfos.Add(_0024Cxb(joinModeInfo));
			}
		}
		return botGameChampionRedisInfo;
	}

	public static ProBotGameAssistUserInfo _0024qxb(BotGameAssistUserInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProBotGameAssistUserInfo
		{
			DisplayInfo = _0024exb(_1.DisplayInfo),
			Rank = _1.Rank,
			UserInfoRT = _0024IZb(_1.UserInfoRT)
		};
	}

	public static BotGameAssistUserInfo _0024Qxb(ProBotGameAssistUserInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BotGameAssistUserInfo botGameAssistUserInfo = new BotGameAssistUserInfo();
		botGameAssistUserInfo.DisplayInfo = _0024Exb(_1.DisplayInfo);
		if (botGameAssistUserInfo.DisplayInfo == null)
		{
			return null;
		}
		botGameAssistUserInfo.Rank = _1.Rank;
		botGameAssistUserInfo.UserInfoRT = _0024jZb(_1.UserInfoRT);
		return botGameAssistUserInfo;
	}

	public static ProBotGameAssistCharInfo _0024rxb(BotGameAssistCharInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProBotGameAssistCharInfo
		{
			UserId = _1.UserId,
			CharInfo = _0024Owb(_1.CharInfo)
		};
	}

	public static BotGameAssistCharInfo _0024Rxb(ProBotGameAssistCharInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BotGameAssistCharInfo botGameAssistCharInfo = new BotGameAssistCharInfo();
		botGameAssistCharInfo.UserId = _1.UserId;
		botGameAssistCharInfo.CharInfo = _0024Pwb(_1.CharInfo);
		if (botGameAssistCharInfo.CharInfo == null)
		{
			return null;
		}
		return botGameAssistCharInfo;
	}

	public static ProBotGameAidBattleInfo _0024sxb(BotGameAidBattleInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProBotGameAidBattleInfo
		{
			UserId = _1.UserId,
			CharInfo = _0024Owb(_1.CharInfo),
			IsConfirm = _1.IsConfirm
		};
	}

	public static BotGameAidBattleInfo _0024Sxb(ProBotGameAidBattleInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new BotGameAidBattleInfo
		{
			UserId = _1.UserId,
			CharInfo = _0024Pwb(_1.CharInfo),
			IsConfirm = _1.IsConfirm
		};
	}

	public static ProBotGameAidLogInfo _0024txb(BotGameAidLogInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProBotGameAidLogInfo proBotGameAidLogInfo = new ProBotGameAidLogInfo();
		proBotGameAidLogInfo.Id = _1.Id;
		proBotGameAidLogInfo.ProviderUserId = _1.ProviderUserId;
		proBotGameAidLogInfo.AidUserId = _1.AidUserId;
		proBotGameAidLogInfo.AidUserLevel = _1.AidUserLevel;
		proBotGameAidLogInfo.AidUserName = _1.AidUserName;
		if (_1.AidCharId != null)
		{
			foreach (int item in _1.AidCharId)
			{
				proBotGameAidLogInfo.AidCharId.Add(item);
			}
		}
		proBotGameAidLogInfo.BattleSceneId = _1.BattleSceneId;
		proBotGameAidLogInfo.BattleType = _1.BattleType;
		proBotGameAidLogInfo.LogTime = _1.LogTime.Ticks;
		return proBotGameAidLogInfo;
	}

	public static BotGameAidLogInfo _0024Txb(ProBotGameAidLogInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BotGameAidLogInfo botGameAidLogInfo = new BotGameAidLogInfo();
		botGameAidLogInfo.Id = _1.Id;
		botGameAidLogInfo.ProviderUserId = _1.ProviderUserId;
		botGameAidLogInfo.AidUserId = _1.AidUserId;
		botGameAidLogInfo.AidUserLevel = _1.AidUserLevel;
		botGameAidLogInfo.AidUserName = _1.AidUserName;
		if (_1.AidCharId != null)
		{
			botGameAidLogInfo.AidCharId = new List<int>();
			foreach (int item in _1.AidCharId)
			{
				botGameAidLogInfo.AidCharId.Add(item);
			}
		}
		botGameAidLogInfo.BattleSceneId = _1.BattleSceneId;
		botGameAidLogInfo.BattleType = _1.BattleType;
		botGameAidLogInfo.LogTime = new DateTime(_1.LogTime);
		return botGameAidLogInfo;
	}

	public static BuddhaLevelInfo _0024uxb(ProBuddhaLevelInfo _1)
	{
		BuddhaLevelInfo buddhaLevelInfo = new BuddhaLevelInfo(_1.Id);
		buddhaLevelInfo.HighestDifficulty = _1.HighestDifficulty;
		buddhaLevelInfo.Score = _1.Score;
		buddhaLevelInfo.CurSelectedEnemyAffixIds.AddRange(_1.CurSelectedEnemyAffixIds);
		buddhaLevelInfo.CurSelectedOurAffixIds.AddRange(_1.CurSelectedOurAffixIds);
		return buddhaLevelInfo;
	}

	public static ProBuddhaLevelInfo _0024Uxb(BuddhaLevelInfo _1)
	{
		ProBuddhaLevelInfo proBuddhaLevelInfo = new ProBuddhaLevelInfo();
		proBuddhaLevelInfo.Id = _1.Id;
		proBuddhaLevelInfo.HighestDifficulty = _1.HighestDifficulty;
		proBuddhaLevelInfo.Score = _1.Score;
		proBuddhaLevelInfo.CurSelectedOurAffixIds.AddRange(_1.CurSelectedOurAffixIds);
		proBuddhaLevelInfo.CurSelectedEnemyAffixIds.AddRange(_1.CurSelectedEnemyAffixIds);
		return proBuddhaLevelInfo;
	}

	public static BuddhaLevelGroupInfo _0024vxb(ProBuddhaLevelGroupInfo _1)
	{
		BuddhaLevelGroupInfo buddhaLevelGroupInfo = new BuddhaLevelGroupInfo(_1.Id);
		foreach (ProBuddhaLevelInfo levelInfo in _1.LevelInfos)
		{
			buddhaLevelGroupInfo.LevelId2Infos.set_Item(levelInfo.Id, _0024uxb(levelInfo));
		}
		return buddhaLevelGroupInfo;
	}

	public static ProBuddhaLevelGroupInfo _0024Vxb(BuddhaLevelGroupInfo _1)
	{
		ProBuddhaLevelGroupInfo proBuddhaLevelGroupInfo = new ProBuddhaLevelGroupInfo();
		proBuddhaLevelGroupInfo.Id = _1.Id;
		foreach (KeyValuePair<int, BuddhaLevelInfo> levelId2Info in _1.LevelId2Infos)
		{
			proBuddhaLevelGroupInfo.LevelInfos.Add(_0024Uxb(levelId2Info.Value));
		}
		return proBuddhaLevelGroupInfo;
	}

	public static BuddhaUnitInfo _0024wxb(ProBuddhaUnitInfo _1)
	{
		BuddhaUnitInfo buddhaUnitInfo = new BuddhaUnitInfo(_1.Id);
		buddhaUnitInfo.SupportPoint = _1.SupportPoint;
		buddhaUnitInfo.NextRefreshTime = new DateTime(_1.NextRefreshTime);
		buddhaUnitInfo.TodayDailyLevelId = _1.TodayDailyLevelId;
		buddhaUnitInfo.BoughtAffixIds.AddRange(_1.BoughtAffixIds);
		foreach (ProBuddhaLevelGroupInfo levelGroupInfo in _1.LevelGroupInfos)
		{
			buddhaUnitInfo.LevelGroupId2Infos.set_Item(levelGroupInfo.Id, _0024vxb(levelGroupInfo));
		}
		return buddhaUnitInfo;
	}

	public static ProBuddhaUnitInfo _0024Wxb(BuddhaUnitInfo _1)
	{
		ProBuddhaUnitInfo proBuddhaUnitInfo = new ProBuddhaUnitInfo();
		proBuddhaUnitInfo.Id = _1.Id;
		proBuddhaUnitInfo.SupportPoint = _1.SupportPoint;
		proBuddhaUnitInfo.NextRefreshTime = _1.NextRefreshTime.Ticks;
		proBuddhaUnitInfo.TodayDailyLevelId = _1.TodayDailyLevelId;
		proBuddhaUnitInfo.BoughtAffixIds.AddRange(_1.BoughtAffixIds);
		foreach (KeyValuePair<int, BuddhaLevelGroupInfo> levelGroupId2Info in _1.LevelGroupId2Infos)
		{
			proBuddhaUnitInfo.LevelGroupInfos.Add(_0024Vxb(levelGroupId2Info.Value));
		}
		return proBuddhaUnitInfo;
	}

	public static BuddhaHighestInfo _0024xxb(ProBuddhaHighestInfo _1)
	{
		BuddhaHighestInfo buddhaHighestInfo = new BuddhaHighestInfo((OldRegionCopyBattleType)_1.Type);
		buddhaHighestInfo.Difficulty = _1.Difficulty;
		buddhaHighestInfo.BattleAchievementIndexes.AddRange(_1.BattleAchievementIndexes);
		buddhaHighestInfo.MissionIndexes.AddRange(_1.MissionIndexes);
		return buddhaHighestInfo;
	}

	public static ProBuddhaHighestInfo _0024Xxb(BuddhaHighestInfo _1)
	{
		ProBuddhaHighestInfo proBuddhaHighestInfo = new ProBuddhaHighestInfo();
		proBuddhaHighestInfo.Type = (int)_1.Type;
		proBuddhaHighestInfo.Difficulty = _1.Difficulty;
		proBuddhaHighestInfo.BattleAchievementIndexes.AddRange(_1.BattleAchievementIndexes);
		proBuddhaHighestInfo.MissionIndexes.AddRange(_1.MissionIndexes);
		return proBuddhaHighestInfo;
	}

	public static ProCTriditionalStyleEntryInfo _0024yxb(CTriditionalStyleEntryInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProCTriditionalStyleEntryInfo proCTriditionalStyleEntryInfo = new ProCTriditionalStyleEntryInfo();
		proCTriditionalStyleEntryInfo.Id = _1.Id;
		foreach (KeyValuePair<int, CTriditionalStyleLevelInfo> levelInfo in _1.LevelInfos)
		{
			ProCTriditionalStyleLevelInfo proCTriditionalStyleLevelInfo = _0024zxb(levelInfo.Value);
			if (proCTriditionalStyleLevelInfo != null)
			{
				proCTriditionalStyleEntryInfo.LevelInfos.Add(proCTriditionalStyleLevelInfo);
			}
		}
		proCTriditionalStyleEntryInfo.InfinitTopDamage = _1.InfinitTopDamage;
		foreach (KeyValuePair<int, int> totalProp in _1.TotalProps)
		{
			ProDictionary item = new ProDictionary
			{
				Key = totalProp.Key,
				Value = totalProp.Value
			};
			proCTriditionalStyleEntryInfo.TotalProps.Add(item);
		}
		proCTriditionalStyleEntryInfo.StartTime = _1.StartTime.Ticks;
		foreach (KeyValuePair<int, int> item3 in _1.ExtInfTopDamage)
		{
			ProDictionary item2 = new ProDictionary
			{
				Key = item3.Key,
				Value = item3.Value
			};
			proCTriditionalStyleEntryInfo.ExtInfTopDamage.Add(item2);
		}
		proCTriditionalStyleEntryInfo.ExtRewardRank = _1.ExtRewardRank;
		return proCTriditionalStyleEntryInfo;
	}

	public static CTriditionalStyleEntryInfo _0024Yxb(ProCTriditionalStyleEntryInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = new CTriditionalStyleEntryInfo(_1.Id);
		foreach (ProCTriditionalStyleLevelInfo levelInfo in _1.LevelInfos)
		{
			CTriditionalStyleLevelInfo cTriditionalStyleLevelInfo = _0024Zxb(levelInfo);
			if (cTriditionalStyleLevelInfo != null)
			{
				cTriditionalStyleEntryInfo.LevelInfos.set_Item(cTriditionalStyleLevelInfo.LevelId, cTriditionalStyleLevelInfo);
			}
		}
		cTriditionalStyleEntryInfo.InfinitTopDamage = _1.InfinitTopDamage;
		foreach (ProDictionary totalProp in _1.TotalProps)
		{
			cTriditionalStyleEntryInfo.TotalProps.set_Item(totalProp.Key, totalProp.Value);
		}
		cTriditionalStyleEntryInfo.StartTime = new DateTime(_1.StartTime);
		foreach (ProDictionary item in _1.ExtInfTopDamage)
		{
			cTriditionalStyleEntryInfo.ExtInfTopDamage.set_Item(item.Key, item.Value);
		}
		cTriditionalStyleEntryInfo.ExtRewardRank = _1.ExtRewardRank;
		return cTriditionalStyleEntryInfo;
	}

	public static ProCTriditionalStyleLevelInfo _0024zxb(CTriditionalStyleLevelInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProCTriditionalStyleLevelInfo proCTriditionalStyleLevelInfo = new ProCTriditionalStyleLevelInfo();
		proCTriditionalStyleLevelInfo.LevelId = _1.LevelId;
		proCTriditionalStyleLevelInfo.FirstPass = _1.FirstPass;
		foreach (KeyValuePair<int, int> hisTopProp in _1.HisTopProps)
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

	public static CTriditionalStyleLevelInfo _0024Zxb(ProCTriditionalStyleLevelInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		CTriditionalStyleLevelInfo cTriditionalStyleLevelInfo = new CTriditionalStyleLevelInfo(_1.LevelId);
		cTriditionalStyleLevelInfo.FirstPass = _1.FirstPass;
		foreach (ProDictionary hisTopProp in _1.HisTopProps)
		{
			cTriditionalStyleLevelInfo.HisTopProps.set_Item(hisTopProp.Key, hisTopProp.Value);
		}
		return cTriditionalStyleLevelInfo;
	}

	public static ProCTriditionalStyleCompletedInfo _0024aXb(CTriditionalStyleCompletedInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProCTriditionalStyleCompletedInfo proCTriditionalStyleCompletedInfo = new ProCTriditionalStyleCompletedInfo();
		proCTriditionalStyleCompletedInfo.EntryId = _1.EntryId;
		foreach (CharSimpleInfo charInfo in _1.CharInfos)
		{
			ProCharSimpleInfo proCharSimpleInfo = _0024IXb(charInfo);
			if (proCharSimpleInfo != null)
			{
				proCTriditionalStyleCompletedInfo.CharInfos.Add(proCharSimpleInfo);
			}
		}
		return proCTriditionalStyleCompletedInfo;
	}

	public static CTriditionalStyleCompletedInfo _0024AXb(ProCTriditionalStyleCompletedInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		CTriditionalStyleCompletedInfo cTriditionalStyleCompletedInfo = new CTriditionalStyleCompletedInfo(_1.EntryId);
		foreach (ProCharSimpleInfo charInfo in _1.CharInfos)
		{
			CharSimpleInfo charSimpleInfo = _0024iXb(charInfo);
			if (charSimpleInfo != null)
			{
				cTriditionalStyleCompletedInfo.CharInfos.Add(charSimpleInfo);
			}
		}
		return cTriditionalStyleCompletedInfo;
	}

	public static BattleRecordCTriditionalStyleExtraInfo _0024bXb(ProBattleRecordCTriditionalStyleExtraInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new BattleRecordCTriditionalStyleExtraInfo
		{
			m_entryId = _1.EntryId,
			m_levelId = _1.LevelId,
			m_initSecretId = _1.InitSecretId
		};
	}

	public static ProBattleRecordCTriditionalStyleExtraInfo _0024BXb(BattleRecordCTriditionalStyleExtraInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProBattleRecordCTriditionalStyleExtraInfo
		{
			EntryId = _1.m_entryId,
			LevelId = _1.m_levelId,
			InitSecretId = _1.m_initSecretId
		};
	}

	public static ProCTriditionalStyleExtCompletedInfo _0024cXb(CTriditionalStyleExtCompletedInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProCTriditionalStyleExtCompletedInfo proCTriditionalStyleExtCompletedInfo = new ProCTriditionalStyleExtCompletedInfo();
		if (_1.CharInfos != null)
		{
			foreach (CharSimpleInfo charInfo in _1.CharInfos)
			{
				proCTriditionalStyleExtCompletedInfo.CharInfos.Add(_0024IXb(charInfo));
			}
		}
		proCTriditionalStyleExtCompletedInfo.EntryId = _1.EntryId;
		proCTriditionalStyleExtCompletedInfo.SubCat = _1.SubCat;
		return proCTriditionalStyleExtCompletedInfo;
	}

	public static CTriditionalStyleExtCompletedInfo _0024CXb(ProCTriditionalStyleExtCompletedInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		CTriditionalStyleExtCompletedInfo cTriditionalStyleExtCompletedInfo = new CTriditionalStyleExtCompletedInfo(_1.EntryId, _1.SubCat);
		if (_1.CharInfos != null)
		{
			foreach (ProCharSimpleInfo charInfo in _1.CharInfos)
			{
				cTriditionalStyleExtCompletedInfo.CharInfos.Add(_0024iXb(charInfo));
			}
		}
		return cTriditionalStyleExtCompletedInfo;
	}

	public static ProCelebrityStoryEntryInfo _0024dXb(CelebrityStoryEntryInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProCelebrityStoryEntryInfo proCelebrityStoryEntryInfo = new ProCelebrityStoryEntryInfo();
		if (_1.UnlockOriginIds != null)
		{
			foreach (int unlockOriginId in _1.UnlockOriginIds)
			{
				proCelebrityStoryEntryInfo.UnlockOriginIds.Add(unlockOriginId);
			}
		}
		if (_1.EndingTimes != null)
		{
			foreach (KeyValuePair<int, int> endingTime in _1.EndingTimes)
			{
				proCelebrityStoryEntryInfo.EndingTimes.Add(endingTime.Key, endingTime.Value);
			}
		}
		proCelebrityStoryEntryInfo.GameTimes = _1.GameTimes;
		if (_1.HisHighScore != null)
		{
			foreach (KeyValuePair<int, int> item in _1.HisHighScore)
			{
				proCelebrityStoryEntryInfo.HisHighScore.Add(item.Key, item.Value);
			}
		}
		proCelebrityStoryEntryInfo.EntryId = _1.EntryId;
		proCelebrityStoryEntryInfo.CurGameInfo = _0024gXb(_1.CurGameInfo);
		return proCelebrityStoryEntryInfo;
	}

	public static CelebrityStoryEntryInfo _0024DXb(ProCelebrityStoryEntryInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		CelebrityStoryEntryInfo celebrityStoryEntryInfo = new CelebrityStoryEntryInfo();
		if (_1.UnlockOriginIds != null)
		{
			celebrityStoryEntryInfo.UnlockOriginIds = new HashSet<int>();
			foreach (int unlockOriginId in _1.UnlockOriginIds)
			{
				celebrityStoryEntryInfo.UnlockOriginIds.Add(unlockOriginId);
			}
		}
		if (_1.EndingTimes != null)
		{
			celebrityStoryEntryInfo.EndingTimes = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> endingTime in _1.EndingTimes)
			{
				celebrityStoryEntryInfo.EndingTimes.Add(endingTime.Key, endingTime.Value);
			}
		}
		celebrityStoryEntryInfo.GameTimes = _1.GameTimes;
		if (_1.HisHighScore != null)
		{
			celebrityStoryEntryInfo.HisHighScore = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> item in _1.HisHighScore)
			{
				celebrityStoryEntryInfo.HisHighScore.Add(item.Key, item.Value);
			}
		}
		celebrityStoryEntryInfo.EntryId = _1.EntryId;
		celebrityStoryEntryInfo.CurGameInfo = _0024GXb(_1.CurGameInfo);
		return celebrityStoryEntryInfo;
	}

	public static ProCelebrityStoryEventInfo _0024eXb(CelebrityStoryEventInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProCelebrityStoryEventInfo proCelebrityStoryEventInfo = new ProCelebrityStoryEventInfo();
		if (_1.DoneEffectIds != null)
		{
			foreach (int doneEffectId in _1.DoneEffectIds)
			{
				proCelebrityStoryEventInfo.DoneEffectIds.Add(doneEffectId);
			}
		}
		proCelebrityStoryEventInfo.StartAge = _1.StartAge;
		proCelebrityStoryEventInfo.EndAge = _1.EndAge;
		proCelebrityStoryEventInfo.RealEndAge = _1.RealEndAge;
		proCelebrityStoryEventInfo.EventId = _1.EventId;
		proCelebrityStoryEventInfo.RandomSeed = _1.RandomSeed;
		return proCelebrityStoryEventInfo;
	}

	public static CelebrityStoryEventInfo _0024EXb(ProCelebrityStoryEventInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		CelebrityStoryEventInfo celebrityStoryEventInfo = new CelebrityStoryEventInfo();
		if (_1.DoneEffectIds != null)
		{
			celebrityStoryEventInfo.DoneEffectIds = new List<int>();
			foreach (int doneEffectId in _1.DoneEffectIds)
			{
				celebrityStoryEventInfo.DoneEffectIds.Add(doneEffectId);
			}
		}
		celebrityStoryEventInfo.StartAge = _1.StartAge;
		celebrityStoryEventInfo.EndAge = _1.EndAge;
		celebrityStoryEventInfo.RealEndAge = _1.RealEndAge;
		celebrityStoryEventInfo.EventId = _1.EventId;
		celebrityStoryEventInfo.RandomSeed = _1.RandomSeed;
		return celebrityStoryEventInfo;
	}

	public static ProCelebrityStoryBattleCompletedInfo _0024fXb(CelebrityStoryBattleCompletedInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProCelebrityStoryBattleCompletedInfo proCelebrityStoryBattleCompletedInfo = new ProCelebrityStoryBattleCompletedInfo();
		if (_1.CelebrityProps != null)
		{
			foreach (KeyValuePair<int, int> celebrityProp in _1.CelebrityProps)
			{
				proCelebrityStoryBattleCompletedInfo.CelebrityProps.Add(celebrityProp.Key, celebrityProp.Value);
			}
		}
		proCelebrityStoryBattleCompletedInfo.EntryId = _1.EntryId;
		proCelebrityStoryBattleCompletedInfo.SubRank = _1.SubRank;
		proCelebrityStoryBattleCompletedInfo.BackgroupPic = _1.BackgroupPic;
		proCelebrityStoryBattleCompletedInfo.CurAge = _1.CurAge;
		proCelebrityStoryBattleCompletedInfo.SpineId = _1.SpineId;
		return proCelebrityStoryBattleCompletedInfo;
	}

	public static CelebrityStoryBattleCompletedInfo _0024FXb(ProCelebrityStoryBattleCompletedInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		CelebrityStoryBattleCompletedInfo celebrityStoryBattleCompletedInfo = new CelebrityStoryBattleCompletedInfo();
		if (_1.CelebrityProps != null)
		{
			celebrityStoryBattleCompletedInfo.CelebrityProps = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> celebrityProp in _1.CelebrityProps)
			{
				celebrityStoryBattleCompletedInfo.CelebrityProps.Add(celebrityProp.Key, celebrityProp.Value);
			}
		}
		celebrityStoryBattleCompletedInfo.EntryId = _1.EntryId;
		celebrityStoryBattleCompletedInfo.SubRank = _1.SubRank;
		celebrityStoryBattleCompletedInfo.BackgroupPic = _1.BackgroupPic;
		celebrityStoryBattleCompletedInfo.CurAge = _1.CurAge;
		celebrityStoryBattleCompletedInfo.SpineId = _1.SpineId;
		return celebrityStoryBattleCompletedInfo;
	}

	public static ProCelebrityStoryGameInfo _0024gXb(CelebrityStoryGameInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProCelebrityStoryGameInfo proCelebrityStoryGameInfo = new ProCelebrityStoryGameInfo();
		if (_1.OriginIds != null)
		{
			foreach (int originId in _1.OriginIds)
			{
				proCelebrityStoryGameInfo.OriginIds.Add(originId);
			}
		}
		if (_1.OriginProps != null)
		{
			foreach (KeyValuePair<int, int> originProp in _1.OriginProps)
			{
				proCelebrityStoryGameInfo.OriginProps.Add(originProp.Key, originProp.Value);
			}
		}
		if (_1.EventHisInfos != null)
		{
			foreach (CelebrityStoryEventInfo eventHisInfo in _1.EventHisInfos)
			{
				proCelebrityStoryGameInfo.EventHisInfos.Add(_0024eXb(eventHisInfo));
			}
		}
		if (_1.CelebrityProps != null)
		{
			foreach (KeyValuePair<int, int> celebrityProp in _1.CelebrityProps)
			{
				proCelebrityStoryGameInfo.CelebrityProps.Add(celebrityProp.Key, celebrityProp.Value);
			}
		}
		if (_1.EventRates != null)
		{
			foreach (KeyValuePair<int, int> eventRate in _1.EventRates)
			{
				proCelebrityStoryGameInfo.EventRates.Add(eventRate.Key, eventRate.Value);
			}
		}
		if (_1.EventGroupRates != null)
		{
			foreach (KeyValuePair<int, int> eventGroupRate in _1.EventGroupRates)
			{
				proCelebrityStoryGameInfo.EventGroupRates.Add(eventGroupRate.Key, eventGroupRate.Value);
			}
		}
		if (_1.AgeForceEvents != null)
		{
			foreach (KeyValuePair<int, int> ageForceEvent in _1.AgeForceEvents)
			{
				proCelebrityStoryGameInfo.AgeForceEvents.Add(ageForceEvent.Key, ageForceEvent.Value);
			}
		}
		proCelebrityStoryGameInfo.BackgroupPic = _1.BackgroupPic;
		proCelebrityStoryGameInfo.SpineId = _1.SpineId;
		proCelebrityStoryGameInfo.SpineGroupId = _1.SpineGroupId;
		proCelebrityStoryGameInfo.CurAge = _1.CurAge;
		proCelebrityStoryGameInfo.LastEndId = _1.LastEndId;
		proCelebrityStoryGameInfo.IsGameOver = _1.IsGameOver;
		return proCelebrityStoryGameInfo;
	}

	public static CelebrityStoryGameInfo _0024GXb(ProCelebrityStoryGameInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		CelebrityStoryGameInfo celebrityStoryGameInfo = new CelebrityStoryGameInfo();
		if (_1.OriginIds != null)
		{
			celebrityStoryGameInfo.OriginIds = new List<int>();
			foreach (int originId in _1.OriginIds)
			{
				celebrityStoryGameInfo.OriginIds.Add(originId);
			}
		}
		if (_1.OriginProps != null)
		{
			celebrityStoryGameInfo.OriginProps = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> originProp in _1.OriginProps)
			{
				celebrityStoryGameInfo.OriginProps.Add(originProp.Key, originProp.Value);
			}
		}
		if (_1.EventHisInfos != null)
		{
			celebrityStoryGameInfo.EventHisInfos = new List<CelebrityStoryEventInfo>();
			foreach (ProCelebrityStoryEventInfo eventHisInfo in _1.EventHisInfos)
			{
				celebrityStoryGameInfo.EventHisInfos.Add(_0024EXb(eventHisInfo));
			}
		}
		if (_1.CelebrityProps != null)
		{
			celebrityStoryGameInfo.CelebrityProps = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> celebrityProp in _1.CelebrityProps)
			{
				celebrityStoryGameInfo.CelebrityProps.Add(celebrityProp.Key, celebrityProp.Value);
			}
		}
		if (_1.EventRates != null)
		{
			celebrityStoryGameInfo.EventRates = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> eventRate in _1.EventRates)
			{
				celebrityStoryGameInfo.EventRates.Add(eventRate.Key, eventRate.Value);
			}
		}
		if (_1.EventGroupRates != null)
		{
			celebrityStoryGameInfo.EventGroupRates = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> eventGroupRate in _1.EventGroupRates)
			{
				celebrityStoryGameInfo.EventGroupRates.Add(eventGroupRate.Key, eventGroupRate.Value);
			}
		}
		if (_1.AgeForceEvents != null)
		{
			celebrityStoryGameInfo.AgeForceEvents = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> ageForceEvent in _1.AgeForceEvents)
			{
				celebrityStoryGameInfo.AgeForceEvents.Add(ageForceEvent.Key, ageForceEvent.Value);
			}
		}
		celebrityStoryGameInfo.BackgroupPic = _1.BackgroupPic;
		celebrityStoryGameInfo.SpineId = _1.SpineId;
		celebrityStoryGameInfo.SpineGroupId = _1.SpineGroupId;
		celebrityStoryGameInfo.CurAge = _1.CurAge;
		celebrityStoryGameInfo.LastEndId = _1.LastEndId;
		celebrityStoryGameInfo.IsGameOver = _1.IsGameOver;
		return celebrityStoryGameInfo;
	}

	private static Property _0024hXb(ProProperty _1)
	{
		return new Property
		{
			HpMaxBase = _1.HpMaxBase,
			PhysicDefendBase = _1.PhysicDefendBase,
			MagicDefendBase = _1.MagicDefendBase,
			AttackBase = _1.AttackBase,
			SpiritBase = _1.SpiritBase,
			CriticalRateBase = _1.CriticalRateBase,
			HpMax = _1.HpMax,
			PhysicDefend = _1.PhysicDefend,
			MagicDefend = _1.MagicDefend,
			Attack = _1.Attack,
			Spirit = _1.Spirit,
			CriticalRate = _1.CriticalRate
		};
	}

	private static ProProperty _0024HXb(Property _1)
	{
		return new ProProperty
		{
			HpMaxBase = _1.HpMaxBase,
			PhysicDefendBase = _1.PhysicDefendBase,
			MagicDefendBase = _1.MagicDefendBase,
			AttackBase = _1.AttackBase,
			SpiritBase = _1.SpiritBase,
			CriticalRateBase = _1.CriticalRateBase,
			HpMax = _1.HpMax,
			PhysicDefend = _1.PhysicDefend,
			MagicDefend = _1.MagicDefend,
			Attack = _1.Attack,
			Spirit = _1.Spirit,
			CriticalRate = _1.CriticalRate
		};
	}

	public static CharSimpleInfo _0024iXb(ProCharSimpleInfo _1)
	{
		CharSimpleInfo charSimpleInfo = new CharSimpleInfo
		{
			CharId = _1.CharId,
			SkinId = _1.SkinId,
			CharLevel = _1.CharLevel,
			Star = _1.Star,
			BattlePower = _1.BattlePower
		};
		charSimpleInfo.SelectedActiveSkillIds.AddRange(_1.SelectedActiveSkillIds);
		charSimpleInfo.SelectedPassiveSkillIds.AddRange(_1.SelectedPassiveSkillIds);
		charSimpleInfo.TalentSkillId = _1.TalentSkillId;
		charSimpleInfo.Property = _0024hXb(_1.Property);
		charSimpleInfo.WeaponInstanceInfo = _0024qwb(_1.WeaponInstanceInfo);
		foreach (ProCharacterEquipInfo equipInfo in _1.EquipInfos)
		{
			charSimpleInfo.EquipInfos.set_Item((CharacterEquipType)equipInfo.EquipType, _0024mXb(equipInfo));
		}
		charSimpleInfo.CharInstanceStarCrystalInfo = _0024IWb(_1.StarCrystalInfo);
		charSimpleInfo.DivineWeaponSimpleInfo = _0024kXb(_1.DivineWeaponSimpleInfo);
		charSimpleInfo.HaveInnerForceArcaneSkill = _1.HaveInnerForceArcaneSkill;
		charSimpleInfo.GodDemonInfo = _0024NWb(_1.GodDemonInfo);
		return charSimpleInfo;
	}

	public static ProCharSimpleInfo _0024IXb(CharSimpleInfo _1)
	{
		ProCharSimpleInfo proCharSimpleInfo = new ProCharSimpleInfo
		{
			CharId = _1.CharId,
			SkinId = _1.SkinId,
			CharLevel = _1.CharLevel,
			Star = _1.Star,
			BattlePower = _1.BattlePower
		};
		proCharSimpleInfo.SelectedActiveSkillIds.AddRange(_1.SelectedActiveSkillIds);
		proCharSimpleInfo.SelectedPassiveSkillIds.AddRange(_1.SelectedPassiveSkillIds);
		proCharSimpleInfo.TalentSkillId = _1.TalentSkillId;
		proCharSimpleInfo.Property = _0024HXb(_1.Property);
		proCharSimpleInfo.WeaponInstanceInfo = _0024Qwb(_1.WeaponInstanceInfo);
		foreach (KeyValuePair<CharacterEquipType, CharacterEquipInfo> equipInfo in _1.EquipInfos)
		{
			proCharSimpleInfo.EquipInfos.Add(_0024MXb(equipInfo.Value));
		}
		proCharSimpleInfo.StarCrystalInfo = _0024iWb(_1.CharInstanceStarCrystalInfo);
		proCharSimpleInfo.DivineWeaponSimpleInfo = _0024KXb(_1.DivineWeaponSimpleInfo);
		proCharSimpleInfo.HaveInnerForceArcaneSkill = _1.HaveInnerForceArcaneSkill;
		proCharSimpleInfo.GodDemonInfo = _0024nWb(_1.GodDemonInfo);
		return proCharSimpleInfo;
	}

	public static CharSimplestInfo _0024jXb(ProCharSimplestInfo _1)
	{
		return new CharSimplestInfo
		{
			CharId = _1.CharId,
			SkinId = _1.SkinId,
			BattlePower = _1.BattlePower,
			WeaponGrade = _1.WeaponGrade,
			Star = _1.Star
		};
	}

	public static ProCharSimplestInfo _0024JXb(CharSimplestInfo _1)
	{
		return new ProCharSimplestInfo
		{
			CharId = _1.CharId,
			SkinId = _1.SkinId,
			BattlePower = _1.BattlePower,
			WeaponGrade = _1.WeaponGrade,
			Star = _1.Star
		};
	}

	public static CharDivineWeaponSimpleInfo _0024kXb(ProDivineWeaponSimpleInfo _1)
	{
		CharDivineWeaponSimpleInfo charDivineWeaponSimpleInfo = new CharDivineWeaponSimpleInfo(_1.SkillUnitId, _1.SkillUnitLevel);
		charDivineWeaponSimpleInfo.UnitIdsForUnlockStarCrystalSlot.AddRange(_1.UnitIdsForUnlockStarCrystalSlot);
		return charDivineWeaponSimpleInfo;
	}

	public static ProDivineWeaponSimpleInfo _0024KXb(CharDivineWeaponSimpleInfo _1)
	{
		ProDivineWeaponSimpleInfo proDivineWeaponSimpleInfo = new ProDivineWeaponSimpleInfo();
		proDivineWeaponSimpleInfo.SkillUnitId = _1.SkillUnitId;
		proDivineWeaponSimpleInfo.SkillUnitLevel = _1.SkillUnitLevel;
		proDivineWeaponSimpleInfo.UnitIdsForUnlockStarCrystalSlot.AddRange(_1.UnitIdsForUnlockStarCrystalSlot);
		return proDivineWeaponSimpleInfo;
	}

	public static CharacterInfo _0024lXb(ProCharacterInfo _1)
	{
		CharacterInfo info = new CharacterInfo(_1.CharId);
		info.Level = _1.Level;
		info.Star = _1.Star;
		info.Exp = _1.Exp;
		info.OugiSkillId = _1.OugiSkillId;
		info.BattlePower = _1.BattlePower;
		info.CurrentKillEffectId = _1.CurrentKillEffectId;
		info.CurrentSkin = _1.CurrentSkinId;
		_1.OwnedSkin.ForEach((int item) =>
		{
			info.OwnedSkin.Add(item);
		});
		info.CurrentSkillEffectId = _1.CurrentSkillEffectId;
		_1.OwnedSkillEffect.ForEach((int item) =>
		{
			info.OwnedSkillEffect.Add(item);
		});
		info.SelectedActiveSkillIds.AddRange(_1.SelectedActiveSkillIds);
		info.SelectedPassiveSkillIds.AddRange(_1.SelectedPassiveSkillIds);
		info.ReInforceIds.AddRange(_1.ReInforceIds);
		info.Weapon = _0024OXb(_1.Weapon);
		foreach (ProCharacterEquipInfo equipInfo in _1.EquipInfos)
		{
			info.EquipInfos.Add((CharacterEquipType)equipInfo.EquipType, _0024mXb(equipInfo));
		}
		info.InnerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Main, _1.InnerPowerMain);
		info.InnerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Support1, _1.InnerPowerSupport1);
		info.InnerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Support2, _1.InnerPowerSupport2);
		info.InnerPowerInfo.UseCommonPoint = _1.UseCommonInnerPowerPointCount;
		info.InnerPowerInfo.InnerForceInfo = _0024WXb(_1.InnerForceInfo);
		info.m_listStarInfo = _0024QXb(_1.ListStarInfo);
		info.m_divineWeaponInfo = _0024SXb(_1.CharId, _1.DivineWeaponUnitInfos);
		info.m_starCrystalInfo = _0024TXb(_1.StarCrystalInfo);
		info.GodDemonInfo = _0024zXb(_1.GodDemonInfo);
		info.PVPBloodTitleId = _1.PVPBloodTitleId;
		return info;
	}

	public static ProCharacterInfo _0024LXb(CharacterInfo _1)
	{
		ProCharacterInfo proCharacterInfo = new ProCharacterInfo();
		proCharacterInfo.CharId = _1.CharId;
		proCharacterInfo.Level = _1.Level;
		proCharacterInfo.Star = _1.Star;
		proCharacterInfo.Exp = _1.Exp;
		proCharacterInfo.OugiSkillId = _1.OugiSkillId;
		proCharacterInfo.BattlePower = _1.BattlePower;
		proCharacterInfo.CurrentKillEffectId = _1.CurrentKillEffectId;
		proCharacterInfo.CurrentSkinId = _1.CurrentSkin;
		proCharacterInfo.OwnedSkin.AddRange(_1.OwnedSkin);
		proCharacterInfo.CurrentSkillEffectId = _1.CurrentSkillEffectId;
		proCharacterInfo.OwnedSkillEffect.AddRange(_1.OwnedSkillEffect);
		proCharacterInfo.SelectedActiveSkillIds.AddRange(_1.SelectedActiveSkillIds);
		proCharacterInfo.SelectedPassiveSkillIds.AddRange(_1.SelectedPassiveSkillIds);
		proCharacterInfo.ReInforceIds.AddRange(_1.ReInforceIds);
		proCharacterInfo.Weapon = _0024oXb(_1.Weapon);
		foreach (CharacterEquipInfo value in _1.EquipInfos.Values)
		{
			proCharacterInfo.EquipInfos.Add(_0024MXb(value));
		}
		proCharacterInfo.InnerPowerMain = _1.InnerPowerInfo.Branch2Level.get_Item(InnerPowerBranch.InnerPowerBranch_Main);
		proCharacterInfo.InnerPowerSupport1 = _1.InnerPowerInfo.Branch2Level.get_Item(InnerPowerBranch.InnerPowerBranch_Support1);
		proCharacterInfo.InnerPowerSupport2 = _1.InnerPowerInfo.Branch2Level.get_Item(InnerPowerBranch.InnerPowerBranch_Support2);
		proCharacterInfo.UseCommonInnerPowerPointCount = _1.InnerPowerInfo.UseCommonPoint;
		proCharacterInfo.InnerForceInfo = _0024wXb(_1.InnerPowerInfo.InnerForceInfo);
		proCharacterInfo.ListStarInfo = _0024qXb(_1.m_listStarInfo);
		proCharacterInfo.DivineWeaponUnitInfos.AddRange(_0024sXb(_1.m_divineWeaponInfo));
		proCharacterInfo.StarCrystalInfo = _0024tXb(_1.m_starCrystalInfo);
		proCharacterInfo.GodDemonInfo = _0024ZXb(_1.GodDemonInfo);
		proCharacterInfo.PVPBloodTitleId = _1.PVPBloodTitleId;
		return proCharacterInfo;
	}

	public static CharacterEquipInfo _0024mXb(ProCharacterEquipInfo _1)
	{
		return new CharacterEquipInfo(_1.CharId, (CharacterEquipType)_1.EquipType)
		{
			Section = _1.Section,
			ScrollInstanceId = _1.ScrollInstanceId,
			ScrollId = _1.ScrollId
		};
	}

	public static ProCharacterEquipInfo _0024MXb(CharacterEquipInfo _1)
	{
		return new ProCharacterEquipInfo
		{
			CharId = _1.CharId,
			EquipType = (int)_1.EquipType,
			Section = _1.Section,
			ScrollInstanceId = _1.ScrollInstanceId,
			ScrollId = _1.ScrollId
		};
	}

	public static CommonPropertyInfo _0024nXb(ProPropertyInfo _1)
	{
		return new CommonPropertyInfo
		{
			Id = (PropertiesId)_1.PropertyId,
			Value = _1.Value
		};
	}

	public static ProPropertyInfo _0024NXb(CommonPropertyInfo _1)
	{
		return new ProPropertyInfo
		{
			PropertyId = (int)_1.Id,
			Value = _1.Value
		};
	}

	public static ProWeaponInfo _0024oXb(WeaponInfo _1)
	{
		ProWeaponInfo proWeaponInfo = new ProWeaponInfo();
		proWeaponInfo.CharId = _1.CharacterId;
		proWeaponInfo.Grade = _1.Grade;
		proWeaponInfo.EnhanceLevel = _1.EnhanceLevel;
		proWeaponInfo.SoulStoneInstanceIds.AddRange(_1.SoulStoneInstanceIds);
		if (_1.OutSideEnhance != null)
		{
			proWeaponInfo.OutSideEnhanceInfo = new ProWeaponOutSideEnhanceInfo
			{
				Source = (int)_1.OutSideEnhance.Source
			};
			foreach (KeyValuePair<int, int> item2 in _1.OutSideEnhance.SourceExtInfo)
			{
				ProDictionary item = new ProDictionary
				{
					Key = item2.Key,
					Value = item2.Value
				};
				proWeaponInfo.OutSideEnhanceInfo.SourceExtInfo.Add(item);
			}
			if (_1.OutSideEnhance.BufIds.Count > 0)
			{
				proWeaponInfo.OutSideEnhanceInfo.BufIds.AddRange(_1.OutSideEnhance.BufIds);
			}
		}
		return proWeaponInfo;
	}

	public static WeaponInfo _0024OXb(ProWeaponInfo _1)
	{
		WeaponInfo weaponInfo = new WeaponInfo(_1.CharId);
		weaponInfo.EnhanceLevel = _1.EnhanceLevel;
		weaponInfo.Grade = _1.Grade;
		for (int i = 0; i < weaponInfo.SoulStoneInstanceIds.Length; i++)
		{
			weaponInfo.SoulStoneInstanceIds[i] = _1.SoulStoneInstanceIds.get_Item(i);
		}
		if (_1.OutSideEnhanceInfo != null)
		{
			weaponInfo.OutSideEnhance = new WeaponOutSideEnhanceInfo((GameFunctionType)_1.OutSideEnhanceInfo.Source);
			foreach (ProDictionary item in _1.OutSideEnhanceInfo.SourceExtInfo)
			{
				weaponInfo.OutSideEnhance.SourceExtInfo.Add(item.Key, item.Value);
			}
			if (_1.OutSideEnhanceInfo.BufIds.Count > 0)
			{
				weaponInfo.OutSideEnhance.BufIds.AddRange(_1.OutSideEnhanceInfo.BufIds);
			}
		}
		return weaponInfo;
	}

	public static ProCharacterStargazingStepInfo _0024pXb(CharacterStargazingStepInfo _1)
	{
		return new ProCharacterStargazingStepInfo
		{
			Level = _1.Level,
			StepId = _1.StepId
		};
	}

	public static CharacterStargazingStepInfo _0024PXb(ProCharacterStargazingStepInfo _1)
	{
		return new CharacterStargazingStepInfo
		{
			Level = _1.Level,
			StepId = _1.StepId
		};
	}

	public static ProCharacterListStarInfo _0024qXb(CharacterListStarInfo _1)
	{
		ProCharacterListStarInfo proCharacterListStarInfo = new ProCharacterListStarInfo();
		foreach (CharacterStargazingStepInfo stargazingInfo in _1.StargazingInfos)
		{
			proCharacterListStarInfo.StargazingInfos.Add(_0024pXb(stargazingInfo));
		}
		foreach (CharacterAchievementInfo achievementInfo in _1.AchievementInfos)
		{
			proCharacterListStarInfo.AchievementInfos.Add(_0024rXb(achievementInfo));
		}
		proCharacterListStarInfo.CollectionReward = _1.CollectReward;
		proCharacterListStarInfo.Footprint = _1.Footprint;
		foreach (KeyValuePair<int, bool> item in _1.StargazingLevelRewardStatus)
		{
			proCharacterListStarInfo.StargazingLevelRewardStatus.Add(_0024KYb(item));
		}
		proCharacterListStarInfo.BigStarStepInfos.AddRange(_1.BigStarStepInfos.Select((CharacterStargazingStepInfo characterStargazingStepInfo) => new ProCharacterStargazingStepInfo
		{
			Level = characterStargazingStepInfo.Level,
			StepId = characterStargazingStepInfo.StepId
		}));
		proCharacterListStarInfo.SelectBigStarStepId = _1.SelectBigStarStepId;
		return proCharacterListStarInfo;
	}

	public static CharacterListStarInfo _0024QXb(ProCharacterListStarInfo _1)
	{
		CharacterListStarInfo characterListStarInfo = new CharacterListStarInfo();
		foreach (ProCharacterStargazingStepInfo stargazingInfo in _1.StargazingInfos)
		{
			characterListStarInfo.StargazingInfos.Add(_0024PXb(stargazingInfo));
		}
		foreach (ProCharacterAchievementInfo achievementInfo in _1.AchievementInfos)
		{
			characterListStarInfo.AchievementInfos.Add(_0024RXb(achievementInfo));
		}
		characterListStarInfo.CollectReward = _1.CollectionReward;
		characterListStarInfo.Footprint = _1.Footprint;
		foreach (ProInt2BoolPair item in _1.StargazingLevelRewardStatus)
		{
			characterListStarInfo.StargazingLevelRewardStatus.Add(item.Key, item.Value);
		}
		characterListStarInfo.SelectBigStarStepId = _1.SelectBigStarStepId;
		characterListStarInfo.BigStarStepInfos.AddRange(_1.BigStarStepInfos.Select((ProCharacterStargazingStepInfo proCharacterStargazingStepInfo) => new CharacterStargazingStepInfo
		{
			Level = proCharacterStargazingStepInfo.Level,
			StepId = proCharacterStargazingStepInfo.StepId
		}));
		return characterListStarInfo;
	}

	public static ProCharacterAchievementInfo _0024rXb(CharacterAchievementInfo _1)
	{
		return new ProCharacterAchievementInfo
		{
			AchievementId = _1.AchievementId,
			IsGetReward = _1.IsGetReward,
			IsCompleted = _1.IsCompleted,
			Progress = _1.Progress,
			ParentAchievementId = _1.ParentAchievementId
		};
	}

	public static CharacterAchievementInfo _0024RXb(ProCharacterAchievementInfo _1)
	{
		return new CharacterAchievementInfo
		{
			AchievementId = _1.AchievementId,
			IsGetReward = _1.IsGetReward,
			IsCompleted = _1.IsCompleted,
			Progress = _1.Progress,
			ParentAchievementId = _1.ParentAchievementId
		};
	}

	public static List<ProDivineWeaponEnhanceUnitInfo> _0024sXb(CharacterDivineWeaponInfo _1)
	{
		List<ProDivineWeaponEnhanceUnitInfo> list = new List<ProDivineWeaponEnhanceUnitInfo>();
		if (_1 == null)
		{
			return list;
		}
		foreach (CharacterDivineWeaponEnhanceUnitInfo enhancedUnitInfo in _1.GetEnhancedUnitInfos())
		{
			ProDivineWeaponEnhanceUnitInfo proDivineWeaponEnhanceUnitInfo = new ProDivineWeaponEnhanceUnitInfo();
			proDivineWeaponEnhanceUnitInfo.UnitId = enhancedUnitInfo.UnitId;
			proDivineWeaponEnhanceUnitInfo.Level = enhancedUnitInfo.Level;
			list.Add(proDivineWeaponEnhanceUnitInfo);
		}
		return list;
	}

	public static CharacterDivineWeaponInfo _0024SXb(int _1, List<ProDivineWeaponEnhanceUnitInfo> _1)
	{
		ConfigDataDivineWeaponInfo configDataDivineWeaponInfo = null;
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1);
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
		foreach (ProDivineWeaponEnhanceUnitInfo item in _1)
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
				int num = 0;
				if (dictionary.TryGetValue(iD, out value))
				{
					num = value.Level;
				}
				list.Add(new CharacterDivineWeaponEnhanceUnitInfo(iD, num));
			}
		}
		return characterDivineWeaponInfo;
	}

	public static ProCharacterStarCrystalInfo _0024tXb(CharacterStarCrystalInfo _1)
	{
		ProCharacterStarCrystalInfo proCharacterStarCrystalInfo = new ProCharacterStarCrystalInfo();
		foreach (KeyValuePair<int, int> item in _1.StarCrystalSlot)
		{
			proCharacterStarCrystalInfo.StarCrystalSlot.Add(_0024kYb(item));
		}
		foreach (KeyValuePair<int, int> item2 in _1.StarCrystalSlotRandomResult)
		{
			proCharacterStarCrystalInfo.StarCrystalSlotRandomResult.Add(_0024kYb(item2));
		}
		foreach (KeyValuePair<int, int> item3 in _1.StarCrystalSparkleStep)
		{
			proCharacterStarCrystalInfo.StarCrystalSparkleStep.Add(_0024kYb(item3));
		}
		return proCharacterStarCrystalInfo;
	}

	public static CharacterStarCrystalInfo _0024TXb(ProCharacterStarCrystalInfo _1)
	{
		CharacterStarCrystalInfo characterStarCrystalInfo = new CharacterStarCrystalInfo();
		foreach (ProDictionary item in _1.StarCrystalSlot)
		{
			characterStarCrystalInfo.StarCrystalSlot.Add(item.Key, item.Value);
		}
		foreach (ProDictionary item2 in _1.StarCrystalSlotRandomResult)
		{
			characterStarCrystalInfo.StarCrystalSlotRandomResult.Add(item2.Key, item2.Value);
		}
		foreach (ProDictionary item3 in _1.StarCrystalSparkleStep)
		{
			characterStarCrystalInfo.StarCrystalSparkleStep.Add(item3.Key, item3.Value);
		}
		return characterStarCrystalInfo;
	}

	public static ProInnerForceRefinedUnitInfo _0024uXb(InnerForceRefinedUnitInfo _1)
	{
		return new ProInnerForceRefinedUnitInfo
		{
			SlotId = _1.SlotId,
			IsEmpty = _1.IsEmpty,
			Id = _1.Id,
			IsLight = _1.IsLight,
			SuccessPercentage = _1.SuccessPercentage
		};
	}

	public static InnerForceRefinedUnitInfo _0024UXb(ProInnerForceRefinedUnitInfo _1)
	{
		return new InnerForceRefinedUnitInfo
		{
			SlotId = _1.SlotId,
			IsEmpty = _1.IsEmpty,
			Id = _1.Id,
			IsLight = _1.IsLight,
			SuccessPercentage = _1.SuccessPercentage
		};
	}

	public static ProInnerForceRefinedInfo _0024vXb(InnerForceRefinedInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProInnerForceRefinedInfo proInnerForceRefinedInfo = new ProInnerForceRefinedInfo();
		proInnerForceRefinedInfo.InstanceId = _1.InstanceId;
		proInnerForceRefinedInfo.TempStageConfId = _1.TempStageConfId;
		proInnerForceRefinedInfo.TotalCount = _1.TotalCount;
		proInnerForceRefinedInfo.CurrCount = _1.CurrCount;
		foreach (InnerForceRefinedUnitInfo unitInfo in _1.UnitInfos)
		{
			proInnerForceRefinedInfo.UnitInfos.Add(_0024uXb(unitInfo));
		}
		foreach (KeyValuePair<PropertiesId, int> item in _1.TotalPropertiesSnap)
		{
			proInnerForceRefinedInfo.TotalPropertiesSnap.Add((int)item.Key, item.Value);
		}
		proInnerForceRefinedInfo.PointSnap = _1.PointSnap;
		return proInnerForceRefinedInfo;
	}

	public static InnerForceRefinedInfo _0024VXb(ProInnerForceRefinedInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		InnerForceRefinedInfo innerForceRefinedInfo = new InnerForceRefinedInfo();
		innerForceRefinedInfo.InstanceId = _1.InstanceId;
		innerForceRefinedInfo.TempStageConfId = _1.TempStageConfId;
		innerForceRefinedInfo.TotalCount = _1.TotalCount;
		innerForceRefinedInfo.CurrCount = _1.CurrCount;
		foreach (ProInnerForceRefinedUnitInfo unitInfo in _1.UnitInfos)
		{
			innerForceRefinedInfo.UnitInfos.Add(_0024UXb(unitInfo));
		}
		foreach (KeyValuePair<int, int> item in _1.TotalPropertiesSnap)
		{
			innerForceRefinedInfo.TotalPropertiesSnap.Add((PropertiesId)item.Key, item.Value);
		}
		innerForceRefinedInfo.PointSnap = _1.PointSnap;
		return innerForceRefinedInfo;
	}

	public static ProCharacterInnerForceInfo _0024wXb(CharacterInnerForceInfo _1)
	{
		ProCharacterInnerForceInfo proCharacterInnerForceInfo = new ProCharacterInnerForceInfo();
		foreach (KeyValuePair<PropertiesId, int> totalProperty in _1.TotalProperties)
		{
			proCharacterInnerForceInfo.TotalProperties.Add(new ProDictionary
			{
				Key = (int)totalProperty.Key,
				Value = totalProperty.Value
			});
		}
		proCharacterInnerForceInfo.ActiveArcaneSkillIds.AddRange(_1.ActiveArcaneSkillIds);
		proCharacterInnerForceInfo.PassiveArcaneSkillIds.AddRange(_1.PassiveArcaneSkillIds);
		proCharacterInnerForceInfo.Point = _1.Point;
		proCharacterInnerForceInfo.RefinedInfo = _0024vXb(_1.RefinedInfo);
		return proCharacterInnerForceInfo;
	}

	public static CharacterInnerForceInfo _0024WXb(ProCharacterInnerForceInfo _1)
	{
		CharacterInnerForceInfo characterInnerForceInfo = new CharacterInnerForceInfo();
		foreach (ProDictionary totalProperty in _1.TotalProperties)
		{
			characterInnerForceInfo.TotalProperties.Add((PropertiesId)totalProperty.Key, totalProperty.Value);
		}
		characterInnerForceInfo.ActiveArcaneSkillIds.AddRange(_1.ActiveArcaneSkillIds);
		characterInnerForceInfo.PassiveArcaneSkillIds.AddRange(_1.PassiveArcaneSkillIds);
		characterInnerForceInfo.Point = _1.Point;
		characterInnerForceInfo.RefinedInfo = _0024VXb(_1.RefinedInfo);
		return characterInnerForceInfo;
	}

	public static ProCharacterExclusiveMaterialExchangeInfo _0024xXb(CharacterExclusiveMaterialExchangeInfo _1)
	{
		return new ProCharacterExclusiveMaterialExchangeInfo
		{
			CharId = _1.CharId,
			InnerPowerMaterialExchangeCount = _1.InnerPowerMaterialExchangeCount,
			DivineWeaponMaterialExchangeCount = _1.DivineWeaponMaterialExchangeCount,
			InnerForceMaterialExchangeCount = _1.InnerForceMaterialExchangeCount,
			ArcaneSkillMaterialExchangeCount = _1.ArcaneSkillMaterialExchangeCount,
			StarCrystalAttackExchangeCount = _1.StarCrystalAttackExchangeCount,
			StarCrystalDefendExchangeCount = _1.StarCrystalDefendExchangeCount,
			StarCrystalHpExchangeCount = _1.StarCrystalHpExchangeCount
		};
	}

	public static CharacterExclusiveMaterialExchangeInfo _0024XXb(ProCharacterExclusiveMaterialExchangeInfo _1)
	{
		return new CharacterExclusiveMaterialExchangeInfo
		{
			CharId = _1.CharId,
			InnerPowerMaterialExchangeCount = _1.InnerPowerMaterialExchangeCount,
			DivineWeaponMaterialExchangeCount = _1.DivineWeaponMaterialExchangeCount,
			InnerForceMaterialExchangeCount = _1.InnerForceMaterialExchangeCount,
			ArcaneSkillMaterialExchangeCount = _1.ArcaneSkillMaterialExchangeCount,
			StarCrystalAttackExchangeCount = _1.StarCrystalAttackExchangeCount,
			StarCrystalDefendExchangeCount = _1.StarCrystalDefendExchangeCount,
			StarCrystalHpExchangeCount = _1.StarCrystalHpExchangeCount
		};
	}

	public static KillEffectInfo _0024yXb(ProKillEffectInfo _1)
	{
		return new KillEffectInfo(_1.KillEffectId)
		{
			KillCount = _1.KillCount,
			SlotCount = _1.SlotCount
		};
	}

	public static ProKillEffectInfo _0024YXb(KillEffectInfo _1)
	{
		return new ProKillEffectInfo
		{
			KillEffectId = _1.KillEffectId,
			KillCount = _1.KillCount,
			SlotCount = _1.SlotCount
		};
	}

	public static CharacterGodDemonRefInfo _0024zXb(ProCharacterGodDemonRefInfo _1)
	{
		CharacterGodDemonRefInfo characterGodDemonRefInfo = new CharacterGodDemonRefInfo();
		if (_1 == null)
		{
			return characterGodDemonRefInfo;
		}
		if (_1.GodDemonAttackLinks != null && _1.GodDemonAttackLinks.Count > 0)
		{
			characterGodDemonRefInfo.GodDemonAttackLinks = new Dictionary<int, CharacterGodDemonSlotInfo>();
			foreach (ProCharacterGodDemonSlotInfo godDemonAttackLink in _1.GodDemonAttackLinks)
			{
				CharacterGodDemonSlotInfo characterGodDemonSlotInfo = _0024ayb(godDemonAttackLink);
				if (characterGodDemonSlotInfo != null)
				{
					characterGodDemonRefInfo.GodDemonAttackLinks.set_Item(characterGodDemonSlotInfo.SlotId, characterGodDemonSlotInfo);
				}
			}
		}
		if (_1.GodDemonDefendLinks != null && _1.GodDemonDefendLinks.Count > 0)
		{
			characterGodDemonRefInfo.GodDemonDefendLinks = new Dictionary<int, CharacterGodDemonSlotInfo>();
			foreach (ProCharacterGodDemonSlotInfo godDemonDefendLink in _1.GodDemonDefendLinks)
			{
				CharacterGodDemonSlotInfo characterGodDemonSlotInfo2 = _0024ayb(godDemonDefendLink);
				if (characterGodDemonSlotInfo2 != null)
				{
					characterGodDemonRefInfo.GodDemonDefendLinks.set_Item(characterGodDemonSlotInfo2.SlotId, characterGodDemonSlotInfo2);
				}
			}
		}
		return characterGodDemonRefInfo;
	}

	public static ProCharacterGodDemonRefInfo _0024ZXb(CharacterGodDemonRefInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProCharacterGodDemonRefInfo proCharacterGodDemonRefInfo = new ProCharacterGodDemonRefInfo();
		if (_1.GodDemonAttackLinks != null)
		{
			foreach (KeyValuePair<int, CharacterGodDemonSlotInfo> godDemonAttackLink in _1.GodDemonAttackLinks)
			{
				ProCharacterGodDemonSlotInfo proCharacterGodDemonSlotInfo = _0024Ayb(godDemonAttackLink.Value);
				if (proCharacterGodDemonSlotInfo != null)
				{
					proCharacterGodDemonRefInfo.GodDemonAttackLinks.Add(proCharacterGodDemonSlotInfo);
				}
			}
		}
		if (_1.GodDemonDefendLinks != null)
		{
			foreach (KeyValuePair<int, CharacterGodDemonSlotInfo> godDemonDefendLink in _1.GodDemonDefendLinks)
			{
				ProCharacterGodDemonSlotInfo proCharacterGodDemonSlotInfo2 = _0024Ayb(godDemonDefendLink.Value);
				if (proCharacterGodDemonSlotInfo2 != null)
				{
					proCharacterGodDemonRefInfo.GodDemonDefendLinks.Add(proCharacterGodDemonSlotInfo2);
				}
			}
		}
		return proCharacterGodDemonRefInfo;
	}

	public static CharacterGodDemonSlotInfo _0024ayb(ProCharacterGodDemonSlotInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new CharacterGodDemonSlotInfo(_1.SlotId)
		{
			JoinCharId = _1.JoinCharId,
			SlotRatioId = _1.SlotRatioId,
			DisplayOrder = _1.DisplayOrder
		};
	}

	public static ProCharacterGodDemonSlotInfo _0024Ayb(CharacterGodDemonSlotInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProCharacterGodDemonSlotInfo
		{
			SlotId = _1.SlotId,
			JoinCharId = _1.JoinCharId,
			SlotRatioId = _1.SlotRatioId,
			DisplayOrder = _1.DisplayOrder
		};
	}

	public static ProSelfChasmInfo _0024byb(SelfChasmInfo _1)
	{
		ProSelfChasmInfo proSelfChasmInfo = new ProSelfChasmInfo();
		proSelfChasmInfo.NodeGetRewards.AddRange(_1.m_nodeGetRewards);
		return proSelfChasmInfo;
	}

	public static SelfChasmInfo _0024Byb(ProSelfChasmInfo _1)
	{
		SelfChasmInfo selfChasmInfo = new SelfChasmInfo();
		selfChasmInfo.m_nodeGetRewards.AddRange(_1.NodeGetRewards);
		return selfChasmInfo;
	}

	public static ProChasmSubmitInfo _0024cyb(ChasmSubmitInfo _1)
	{
		return new ProChasmSubmitInfo
		{
			Name = _1.SubmitPlayerName,
			SubmitItemCount = _1.SubmitItemCount,
			UserId = _1.UserId
		};
	}

	public static ChasmSubmitInfo _0024Cyb(ProChasmSubmitInfo _1)
	{
		return new ChasmSubmitInfo
		{
			SubmitItemCount = _1.SubmitItemCount,
			SubmitPlayerName = _1.Name,
			UserId = _1.UserId
		};
	}

	public static ChatReportEntry _0024dyb(ProChatReportEntry _1)
	{
		return new ChatReportEntry
		{
			UserId = _1.UserId,
			ReportItem = _1.ReportItem,
			ReportReason = _1.ReportReason,
			ReportTime = new DateTime(_1.ReportTime)
		};
	}

	public static ProChatReportEntry _0024Dyb(ChatReportEntry _1)
	{
		return new ProChatReportEntry
		{
			UserId = _1.UserId,
			ReportItem = _1.ReportItem,
			ReportReason = _1.ReportReason,
			ReportTime = _1.ReportTime.Ticks
		};
	}

	public static ProChatContentText _0024eyb(ChatContentText _1)
	{
		ProChatContentText proChatContentText = new ProChatContentText
		{
			Text = _1.m_text,
			StringId = _1.m_stringId
		};
		foreach (FormatStringParamInfo formatStrParam in _1.m_formatStrParamList)
		{
			proChatContentText.FormatStrParamList.Add(_0024DcB(formatStrParam));
		}
		return proChatContentText;
	}

	public static ChatContentText _0024Eyb(ProChatContentText _1)
	{
		ChatContentText chatContentText = new ChatContentText
		{
			m_text = _1.Text,
			m_stringId = _1.StringId
		};
		foreach (ProFormatStringParamInfo formatStrParam in _1.FormatStrParamList)
		{
			chatContentText.m_formatStrParamList.Add(_0024dcB(formatStrParam));
		}
		return chatContentText;
	}

	public static ProChatContentGuildDelegateMission _0024fyb(ChatContentGuildDelegateMission _1)
	{
		return new ProChatContentGuildDelegateMission
		{
			DelegateMissionId = _1.DelegateMissionId
		};
	}

	public static ChatContentGuildDelegateMission _0024Fyb(ProChatContentGuildDelegateMission _1)
	{
		return new ChatContentGuildDelegateMission
		{
			DelegateMissionId = _1.DelegateMissionId
		};
	}

	public static ProChatContentGuildHelpDelegateMission _0024gyb(ChatContentGuildHelpDelegateMission _1)
	{
		return new ProChatContentGuildHelpDelegateMission
		{
			DelegateMissionId = _1.DelegateMissionId,
			TargetName = _1.TargetName
		};
	}

	public static ChatContentGuildHelpDelegateMission _0024Gyb(ProChatContentGuildHelpDelegateMission _1)
	{
		return new ChatContentGuildHelpDelegateMission
		{
			DelegateMissionId = _1.DelegateMissionId,
			TargetName = _1.TargetName
		};
	}

	public static ProChatContentArenaSharedReport _0024hyb(ChatContentArenaSharedReport _1)
	{
		return new ProChatContentArenaSharedReport
		{
			TargetName = _1.TargetName,
			ReportInstanceId = _1.ReportInstanceId,
			RecordType = (int)_1.RecordType
		};
	}

	public static ChatContentArenaSharedReport _0024Hyb(ProChatContentArenaSharedReport _1)
	{
		return new ChatContentArenaSharedReport
		{
			TargetName = _1.TargetName,
			ReportInstanceId = _1.ReportInstanceId,
			RecordType = (BattleRecordType)_1.RecordType
		};
	}

	public static ProChatContentVoiceFile _0024iyb(ChatContentVoiceFile _1)
	{
		return new ProChatContentVoiceFile
		{
			Text = _1.m_text,
			FileUrl = _1.m_fileUrl,
			Duration = _1.m_duration
		};
	}

	public static ChatContentVoiceFile _0024Iyb(ProChatContentVoiceFile _1)
	{
		return new ChatContentVoiceFile
		{
			m_text = _1.Text,
			m_fileUrl = _1.FileUrl,
			m_duration = _1.Duration
		};
	}

	public static ProChatContentGuildRecruit _0024jyb(ChatContentGuildRecruit _1)
	{
		return new ProChatContentGuildRecruit
		{
			GuildId = _1.GuildId,
			GuildName = _1.GuildName
		};
	}

	public static ChatContentGuildRecruit _0024Jyb(ProChatContentGuildRecruit _1)
	{
		return new ChatContentGuildRecruit
		{
			GuildId = _1.GuildId,
			GuildName = _1.GuildName
		};
	}

	public static ProChatInfo _0024kyb(ChatInfo _1)
	{
		ChatContentType contentType = _1.m_contentType;
		ProChatInfo proChatInfo = new ProChatInfo
		{
			ChatContentType = (int)_1.m_contentType,
			ChatSrcType = (int)_1.m_srcType
		};
		proChatInfo.SendTime = _1.m_sendTime.Ticks;
		if (_1.m_playerInfo != null)
		{
			proChatInfo.ProPlayerInfo = _0024IZb(_1.m_playerInfo);
		}
		proChatInfo.Content = new ProChatCententInfo();
		switch (contentType)
		{
		case ChatContentType.Text:
			proChatInfo.Content.ChatContentText = _0024eyb(_1 as ChatContentText);
			break;
		case ChatContentType.GuildDelegateMission:
			proChatInfo.Content.ChatContentGuildDelegateMission = _0024fyb(_1 as ChatContentGuildDelegateMission);
			break;
		case ChatContentType.GuildHelpDelegateMission:
			proChatInfo.Content.ChatContentGuildHelpDelegateMission = _0024gyb(_1 as ChatContentGuildHelpDelegateMission);
			break;
		case ChatContentType.SharedArenaReport:
			proChatInfo.Content.ChatContentArenaSharedReport = _0024hyb(_1 as ChatContentArenaSharedReport);
			break;
		case ChatContentType.VoiceFile:
			proChatInfo.Content.ChatContentVoiceFile = _0024iyb(_1 as ChatContentVoiceFile);
			break;
		case ChatContentType.GuildRecruit:
			proChatInfo.Content.ChatContentGuildRecruit = _0024jyb(_1 as ChatContentGuildRecruit);
			break;
		case ChatContentType.SharedBattleReportCommon:
			proChatInfo.Content.ChatContentSharedBattleReportCommon = new ProChatContentSharedBattleReportCommon
			{
				Report = _0024wAB((_1 as ChatContentSharedBattleReportCommon).Report)
			};
			break;
		}
		return proChatInfo;
	}

	public static ChatInfo _0024Kyb(ProChatInfo _1)
	{
		ChatContentType chatContentType = (ChatContentType)_1.ChatContentType;
		ChatInfo chatInfo = null;
		switch (chatContentType)
		{
		case ChatContentType.Text:
			chatInfo = _0024Eyb(_1.Content.ChatContentText);
			break;
		case ChatContentType.GuildDelegateMission:
			chatInfo = _0024Fyb(_1.Content.ChatContentGuildDelegateMission);
			break;
		case ChatContentType.GuildHelpDelegateMission:
			chatInfo = _0024Gyb(_1.Content.ChatContentGuildHelpDelegateMission);
			break;
		case ChatContentType.SharedArenaReport:
			chatInfo = _0024Hyb(_1.Content.ChatContentArenaSharedReport);
			break;
		case ChatContentType.VoiceFile:
			chatInfo = _0024Iyb(_1.Content.ChatContentVoiceFile);
			break;
		case ChatContentType.GuildRecruit:
			chatInfo = _0024Jyb(_1.Content.ChatContentGuildRecruit);
			break;
		case ChatContentType.SharedBattleReportCommon:
			chatInfo = new ChatContentSharedBattleReportCommon
			{
				Report = _0024VAB(_1.Content.ChatContentSharedBattleReportCommon.Report)
			};
			break;
		}
		if (chatInfo != null)
		{
			chatInfo.m_contentType = chatContentType;
			chatInfo.m_srcType = (ChatSrcType)_1.ChatSrcType;
			chatInfo.m_sendTime = new DateTime(_1.SendTime);
			if (_1.ProPlayerInfo != null)
			{
				chatInfo.m_playerInfo = _0024jZb(_1.ProPlayerInfo);
			}
		}
		return chatInfo;
	}

	public static ProClimbTowerEventInfo _0024lyb(ClimbTowerEventInfo _1)
	{
		ProClimbTowerEventInfo proClimbTowerEventInfo = new ProClimbTowerEventInfo();
		proClimbTowerEventInfo.EventId = _1.EventId;
		proClimbTowerEventInfo.IsEventCompleted = _1.IsCompleted;
		proClimbTowerEventInfo.TreasureCardDropCards.AddRange(_1.TreasureCardDropCards);
		proClimbTowerEventInfo.TreasureCardStoreItems.AddRange(_1.TreasureCardStoreItems);
		proClimbTowerEventInfo.TreasureCardStoreItemsForSale.AddRange(_1.TreasureCardStoreItemsForSale);
		return proClimbTowerEventInfo;
	}

	public static ClimbTowerEventInfo _0024Lyb(ProClimbTowerEventInfo _1)
	{
		ClimbTowerEventInfo climbTowerEventInfo = new ClimbTowerEventInfo();
		climbTowerEventInfo.EventId = _1.EventId;
		climbTowerEventInfo.IsCompleted = _1.IsEventCompleted;
		climbTowerEventInfo.TreasureCardDropCards.AddRange(_1.TreasureCardDropCards);
		climbTowerEventInfo.TreasureCardStoreItems.AddRange(_1.TreasureCardStoreItems);
		climbTowerEventInfo.TreasureCardStoreItemsForSale.AddRange(_1.TreasureCardStoreItemsForSale);
		return climbTowerEventInfo;
	}

	public static ProClimbTowerWayPointInitInfo _0024myb(ClimbTowerWayPointInitInfo _1)
	{
		return new ProClimbTowerWayPointInitInfo
		{
			WayPointId = _1.WayPointId,
			InitEventId = _1.InitEventId
		};
	}

	public static ClimbTowerWayPointInitInfo _0024Myb(ProClimbTowerWayPointInitInfo _1)
	{
		return new ClimbTowerWayPointInitInfo
		{
			WayPointId = _1.WayPointId,
			InitEventId = _1.InitEventId
		};
	}

	public static ProClimbTowerTreasureCardInfo _0024nyb(ClimbTowerTreasureCardInfo _1)
	{
		return new ProClimbTowerTreasureCardInfo
		{
			TreasureId = _1.TreasureId,
			TreasureCount = _1.TreasureCount
		};
	}

	public static ClimbTowerTreasureCardInfo _0024Nyb(ProClimbTowerTreasureCardInfo _1)
	{
		return new ClimbTowerTreasureCardInfo
		{
			TreasureId = _1.TreasureId,
			TreasureCount = _1.TreasureCount
		};
	}

	public static ProClimbTowerSingleGameInfo _0024oyb(ClimbTowerSingleGameInfo _1)
	{
		ProClimbTowerSingleGameInfo proClimbTowerSingleGameInfo = new ProClimbTowerSingleGameInfo
		{
			TowerId = _1.TowerId
		};
		proClimbTowerSingleGameInfo.Difficulty = _1.Difficulty;
		proClimbTowerSingleGameInfo.CurrWayPointId = _1.CurrWayPointId;
		proClimbTowerSingleGameInfo.DeadCharIds.AddRange(_1.DeadCharIds);
		proClimbTowerSingleGameInfo.FormationCharIds.AddRange(_1.FormationCharIds);
		proClimbTowerSingleGameInfo.CompletedEventIds.AddRange(_1.CompletedEventIds);
		foreach (KeyValuePair<CurrencyType, int> currency in _1.Currencies)
		{
			proClimbTowerSingleGameInfo.Currencies.Add((int)currency.Key, currency.Value);
		}
		foreach (KeyValuePair<int, int> displayItem in _1.DisplayItems)
		{
			proClimbTowerSingleGameInfo.DisplayItems.Add(displayItem.Key, displayItem.Value);
		}
		foreach (ClimbTowerTreasureCardInfo treasureCardInfo in _1.TreasureCardInfos)
		{
			proClimbTowerSingleGameInfo.TreasureCardInfos.Add(_0024nyb(treasureCardInfo));
		}
		proClimbTowerSingleGameInfo.WayPointRoute.AddRange(_1.WayPointRoute);
		foreach (ClimbTowerWayPointInitInfo nextFloorWayPointInitInfo in _1.NextFloorWayPointInitInfos)
		{
			proClimbTowerSingleGameInfo.NextFloorWayPointInitInfos.Add(_0024myb(nextFloorWayPointInitInfo));
		}
		if (_1.CurrEventInfo != null)
		{
			proClimbTowerSingleGameInfo.CurrEventInfo = _0024lyb(_1.CurrEventInfo);
		}
		proClimbTowerSingleGameInfo.BattleCount = _1.BattleCount;
		proClimbTowerSingleGameInfo.UsedLimitators.AddRange(_1.UsedLimitators);
		proClimbTowerSingleGameInfo.TreasureCardDropRefreshCount = _1.TreasureCardDropRefreshCount;
		return proClimbTowerSingleGameInfo;
	}

	public static ClimbTowerSingleGameInfo _0024Oyb(ProClimbTowerSingleGameInfo _1)
	{
		ClimbTowerSingleGameInfo climbTowerSingleGameInfo = new ClimbTowerSingleGameInfo
		{
			TowerId = _1.TowerId
		};
		climbTowerSingleGameInfo.Difficulty = _1.Difficulty;
		climbTowerSingleGameInfo.CurrWayPointId = _1.CurrWayPointId;
		climbTowerSingleGameInfo.DeadCharIds.AddRange(_1.DeadCharIds);
		climbTowerSingleGameInfo.FormationCharIds.AddRange(_1.FormationCharIds);
		climbTowerSingleGameInfo.CompletedEventIds.AddRange(_1.CompletedEventIds);
		foreach (KeyValuePair<int, int> currency in _1.Currencies)
		{
			climbTowerSingleGameInfo.Currencies.Add((CurrencyType)currency.Key, currency.Value);
		}
		foreach (KeyValuePair<int, int> displayItem in _1.DisplayItems)
		{
			climbTowerSingleGameInfo.DisplayItems.Add(displayItem.Key, displayItem.Value);
		}
		foreach (ProClimbTowerTreasureCardInfo treasureCardInfo in _1.TreasureCardInfos)
		{
			climbTowerSingleGameInfo.TreasureCardInfos.Add(_0024Nyb(treasureCardInfo));
		}
		climbTowerSingleGameInfo.WayPointRoute.AddRange(_1.WayPointRoute);
		foreach (ProClimbTowerWayPointInitInfo nextFloorWayPointInitInfo in _1.NextFloorWayPointInitInfos)
		{
			climbTowerSingleGameInfo.NextFloorWayPointInitInfos.Add(_0024Myb(nextFloorWayPointInitInfo));
		}
		if (_1.CurrEventInfo != null)
		{
			climbTowerSingleGameInfo.CurrEventInfo = _0024Lyb(_1.CurrEventInfo);
		}
		climbTowerSingleGameInfo.BattleCount = _1.BattleCount;
		climbTowerSingleGameInfo.UsedLimitators.AddRange(_1.UsedLimitators);
		climbTowerSingleGameInfo.TreasureCardDropRefreshCount = _1.TreasureCardDropRefreshCount;
		return climbTowerSingleGameInfo;
	}

	public static ProClimbTowerBattleEventParam _0024pyb(ClimbTowerBattleEventParam _1)
	{
		ProClimbTowerBattleEventParam proClimbTowerBattleEventParam = new ProClimbTowerBattleEventParam();
		if (_1.BattleReport != null)
		{
			proClimbTowerBattleEventParam.BattleReport = _0024YVb(_1.BattleReport);
		}
		if (_1.StatisticsInfo != null)
		{
			proClimbTowerBattleEventParam.StatisticsInfo = _0024CWb(_1.StatisticsInfo);
		}
		return proClimbTowerBattleEventParam;
	}

	public static ClimbTowerBattleEventParam _0024Pyb(ProClimbTowerBattleEventParam _1)
	{
		ClimbTowerBattleEventParam climbTowerBattleEventParam = new ClimbTowerBattleEventParam();
		if (_1.BattleReport != null)
		{
			climbTowerBattleEventParam.BattleReport = _0024yVb(_1.BattleReport);
		}
		if (_1.StatisticsInfo != null)
		{
			climbTowerBattleEventParam.StatisticsInfo = _0024cWb(_1.StatisticsInfo);
		}
		return climbTowerBattleEventParam;
	}

	public static ProClimbTowerTreasureCardDropEventParam _0024qyb(ClimbTowerTreasureCardDropEventParam _1)
	{
		return new ProClimbTowerTreasureCardDropEventParam
		{
			TreasureCardId = _1.TreasureCardId
		};
	}

	public static ClimbTowerTreasureCardDropEventParam _0024Qyb(ProClimbTowerTreasureCardDropEventParam _1)
	{
		return new ClimbTowerTreasureCardDropEventParam
		{
			TreasureCardId = _1.TreasureCardId
		};
	}

	public static ProClimbTowerChooseEventParam _0024ryb(ClimbTowerChooseEventParam _1)
	{
		return new ProClimbTowerChooseEventParam
		{
			OptionIndex = _1.OptionIndex
		};
	}

	public static ClimbTowerBattleEventResult _0024Ryb(ProClimbTowerBattleEventResult _1)
	{
		ClimbTowerBattleEventResult climbTowerBattleEventResult = new ClimbTowerBattleEventResult();
		climbTowerBattleEventResult.IsWin = _1.IsWin;
		climbTowerBattleEventResult.CompletedRewards.AddRange(_0024NVb(_1.CompletedRewards));
		return climbTowerBattleEventResult;
	}

	public static ProClimbTowerBattleEventResult _0024syb(ClimbTowerBattleEventResult _1)
	{
		ProClimbTowerBattleEventResult proClimbTowerBattleEventResult = new ProClimbTowerBattleEventResult();
		proClimbTowerBattleEventResult.IsWin = _1.IsWin;
		proClimbTowerBattleEventResult.CompletedRewards.AddRange(_0024oVb(_1.CompletedRewards));
		return proClimbTowerBattleEventResult;
	}

	public static ClimbTowerChooseEventParam _0024Syb(ProClimbTowerChooseEventParam _1)
	{
		return new ClimbTowerChooseEventParam
		{
			OptionIndex = _1.OptionIndex
		};
	}

	public static ProClimbTowerChooseEventResult _0024tyb(ClimbTowerChooseEventResult _1)
	{
		return new ProClimbTowerChooseEventResult
		{
			OptionIndex = _1.OptionIndex,
			ReviveCharId = _1.ReviveCharId
		};
	}

	public static ClimbTowerChooseEventResult _0024Tyb(ProClimbTowerChooseEventResult _1)
	{
		return new ClimbTowerChooseEventResult
		{
			OptionIndex = _1.OptionIndex,
			ReviveCharId = _1.ReviveCharId
		};
	}

	public static ProClimbTowerTreaureBoxEventResult _0024uyb(ClimbTowerTreaureBoxEventResult _1)
	{
		ProClimbTowerTreaureBoxEventResult proClimbTowerTreaureBoxEventResult = new ProClimbTowerTreaureBoxEventResult();
		proClimbTowerTreaureBoxEventResult.CompletedRewards.AddRange(_0024oVb(_1.CompletedRewards));
		return proClimbTowerTreaureBoxEventResult;
	}

	public static ClimbTowerTreaureBoxEventResult _0024Uyb(ProClimbTowerTreaureBoxEventResult _1)
	{
		ClimbTowerTreaureBoxEventResult climbTowerTreaureBoxEventResult = new ClimbTowerTreaureBoxEventResult();
		climbTowerTreaureBoxEventResult.CompletedRewards.AddRange(_0024NVb(_1.CompletedRewards));
		return climbTowerTreaureBoxEventResult;
	}

	public static ProClimbTowerTreasureCardDropEventResult _0024vyb(ClimbTowerTreasureCardDropEventResult _1)
	{
		return new ProClimbTowerTreasureCardDropEventResult
		{
			TreasureCardId = _1.TreasureCardId
		};
	}

	public static ClimbTowerTreasureCardDropEventResult _0024Vyb(ProClimbTowerTreasureCardDropEventResult _1)
	{
		return new ClimbTowerTreasureCardDropEventResult
		{
			TreasureCardId = _1.TreasureCardId
		};
	}

	public static ProClimbTowerGlobalGameInfo _0024wyb(ClimbTowerGlobalGameInfo _1)
	{
		ProClimbTowerGlobalGameInfo proClimbTowerGlobalGameInfo = new ProClimbTowerGlobalGameInfo
		{
			TowerId = _1.TowerId,
			UnlockedDifficulty = _1.UnlockedDifficulty,
			DailyChallengeCount = _1.DailyChallengeCount,
			FinishCount = _1.FinishCount
		};
		foreach (KeyValuePair<int, int> item in _1.EventCompletedCountRecord)
		{
			proClimbTowerGlobalGameInfo.EventCompletedCountRecord.Add(item.Key, item.Value);
		}
		return proClimbTowerGlobalGameInfo;
	}

	public static ClimbTowerGlobalGameInfo _0024Wyb(ProClimbTowerGlobalGameInfo _1)
	{
		ClimbTowerGlobalGameInfo climbTowerGlobalGameInfo = new ClimbTowerGlobalGameInfo
		{
			TowerId = _1.TowerId,
			UnlockedDifficulty = _1.UnlockedDifficulty,
			DailyChallengeCount = _1.DailyChallengeCount,
			FinishCount = _1.FinishCount
		};
		foreach (KeyValuePair<int, int> item in _1.EventCompletedCountRecord)
		{
			climbTowerGlobalGameInfo.EventCompletedCountRecord.Add(item.Key, item.Value);
		}
		return climbTowerGlobalGameInfo;
	}

	public static ProClimbTowerTalentInfo _0024xyb(ClimbTowerTalentInfo _1)
	{
		ProClimbTowerTalentInfo proClimbTowerTalentInfo = new ProClimbTowerTalentInfo();
		proClimbTowerTalentInfo.TalentPoints = _1.TalentPoints;
		proClimbTowerTalentInfo.UsedTalentPoints = _1.UsedTalentPoints;
		proClimbTowerTalentInfo.UnlockedIds.AddRange(_1.UnlockedIds);
		return proClimbTowerTalentInfo;
	}

	public static ClimbTowerTalentInfo _0024Xyb(ProClimbTowerTalentInfo _1)
	{
		ClimbTowerTalentInfo climbTowerTalentInfo = new ClimbTowerTalentInfo
		{
			TalentPoints = _1.TalentPoints,
			UsedTalentPoints = _1.UsedTalentPoints
		};
		foreach (int unlockedId in _1.UnlockedIds)
		{
			climbTowerTalentInfo.UnlockedIds.Add(unlockedId);
		}
		return climbTowerTalentInfo;
	}

	public static CliqueChallengeEventInfo _0024yyb(ProCliqueChallengeEventInfo _1)
	{
		CliqueChallengeEventInfo cliqueChallengeEventInfo = new CliqueChallengeEventInfo();
		cliqueChallengeEventInfo.CliqueType = (CliqueChallengeCliqueType)_1.CliqueType;
		cliqueChallengeEventInfo.LevelId = _1.LevelId;
		cliqueChallengeEventInfo.IsComplete = _1.IsComplete;
		if (_1.CharIds != null)
		{
			cliqueChallengeEventInfo.CharIds.AddRange(_1.CharIds);
		}
		return cliqueChallengeEventInfo;
	}

	public static ProCliqueChallengeEventInfo _0024Yyb(CliqueChallengeEventInfo _1)
	{
		ProCliqueChallengeEventInfo proCliqueChallengeEventInfo = new ProCliqueChallengeEventInfo();
		proCliqueChallengeEventInfo.CliqueType = (int)_1.CliqueType;
		proCliqueChallengeEventInfo.LevelId = _1.LevelId;
		proCliqueChallengeEventInfo.IsComplete = _1.IsComplete;
		proCliqueChallengeEventInfo.CharIds.AddRange(_1.CharIds);
		return proCliqueChallengeEventInfo;
	}

	public static CliqueChallengeLevelInfo _0024zyb(ProCliqueChallengeLevelInfo _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024Pdb("ProCliqueChallengeLevelInfo is null");
			return null;
		}
		CliqueChallengeLevelInfo cliqueChallengeLevelInfo = new CliqueChallengeLevelInfo
		{
			Id = _1.Id,
			RoundNum = _1.RoundCount
		};
		foreach (ProCharSimpleInfo charInfo in _1.CharInfos)
		{
			cliqueChallengeLevelInfo.UsedCharSimpleInfos.Add(_0024iXb(charInfo));
		}
		return cliqueChallengeLevelInfo;
	}

	public static CliqueChallengeScoreInfoSummary _0024Zyb(ProCliqueChallengeScoreInfoSummary _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new CliqueChallengeScoreInfoSummary
		{
			HighestPassLevelId = _1.LastPassLevelId,
			AccumulateRoundCount = _1.AccumulateRoundCount
		};
	}

	public static CliqueChallengeScoreInfoFacade _0024aYb(ProCliqueChallengeScoreInfoFacade _1)
	{
		if (_1.SummaryScoreInfo.LastPassLevelId == 0)
		{
			return null;
		}
		CliqueChallengeScoreInfoFacade cliqueChallengeScoreInfoFacade = new CliqueChallengeScoreInfoFacade();
		cliqueChallengeScoreInfoFacade.Summary = _0024Zyb(_1.SummaryScoreInfo);
		foreach (ProCliqueChallengeLevelInfo levelInfo in _1.LevelInfos)
		{
			cliqueChallengeScoreInfoFacade.ChallengeHighestScoreLevelInfos.Add(_0024zyb(levelInfo));
		}
		return cliqueChallengeScoreInfoFacade;
	}

	public static ProCliqueChallengeScoreInfoSummary _0024AYb(CliqueChallengeScoreInfoSummary _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024Pdb("CliqueChallengeScoreInfoSummary is null");
			return null;
		}
		return new ProCliqueChallengeScoreInfoSummary
		{
			LastPassLevelId = _1.HighestPassLevelId,
			AccumulateRoundCount = _1.AccumulateRoundCount
		};
	}

	public static ProCliqueChallengeLevelInfo _0024bYb(CliqueChallengeLevelInfo _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024Pdb("CliqueChallengeLevelInfo is null");
			return null;
		}
		ProCliqueChallengeLevelInfo proCliqueChallengeLevelInfo = new ProCliqueChallengeLevelInfo
		{
			Id = _1.Id,
			RoundCount = _1.RoundNum
		};
		foreach (CharSimpleInfo usedCharSimpleInfo in _1.UsedCharSimpleInfos)
		{
			proCliqueChallengeLevelInfo.CharInfos.Add(_0024IXb(usedCharSimpleInfo));
		}
		return proCliqueChallengeLevelInfo;
	}

	public static ProCliqueChallengeScoreInfoFacade _0024BYb(CliqueChallengeScoreInfoFacade _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024Pdb("CliqueChallengeScoreInfoFacade is null");
			return null;
		}
		ProCliqueChallengeScoreInfoFacade proCliqueChallengeScoreInfoFacade = new ProCliqueChallengeScoreInfoFacade
		{
			SummaryScoreInfo = _0024AYb(_1.Summary)
		};
		foreach (CliqueChallengeLevelInfo challengeHighestScoreLevelInfo in _1.ChallengeHighestScoreLevelInfos)
		{
			proCliqueChallengeScoreInfoFacade.LevelInfos.Add(_0024bYb(challengeHighestScoreLevelInfo));
		}
		return proCliqueChallengeScoreInfoFacade;
	}

	public static ProCliqueChallengeEntryInfo _0024cYb(CliqueChallengeEntryInfo _1)
	{
		ProCliqueChallengeEntryInfo proCliqueChallengeEntryInfo = new ProCliqueChallengeEntryInfo();
		if (_1 == null)
		{
			DebugUtility._0024Pdb("CliqueChallengeEntryInfo is null");
			return proCliqueChallengeEntryInfo;
		}
		proCliqueChallengeEntryInfo.Id = _1.Id;
		proCliqueChallengeEntryInfo.BestResult = _0024BYb(_1.BestResult);
		proCliqueChallengeEntryInfo.EnergyBestResult = _0024BYb(_1.EnergyBestResult);
		List<ProCliqueChallengeLevelInfo> list = new List<ProCliqueChallengeLevelInfo>();
		foreach (KeyValuePair<int, CliqueChallengeLevelInfo> levelInfo in _1.LevelInfos)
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

	public static CliqueChallengeEntryInfo _0024CYb(ProCliqueChallengeEntryInfo _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024Pdb("ProCliqueChallengeEntryInfo is null");
			return null;
		}
		CliqueChallengeEntryInfo cliqueChallengeEntryInfo = new CliqueChallengeEntryInfo
		{
			Id = _1.Id,
			BestResult = _0024aYb(_1.BestResult),
			EnergyBestResult = _0024aYb(_1.EnergyBestResult)
		};
		foreach (ProCliqueChallengeLevelInfo levelInfo in _1.LevelInfos)
		{
			cliqueChallengeEntryInfo.LevelInfos.set_Item(levelInfo.Id, _0024zyb(levelInfo));
		}
		return cliqueChallengeEntryInfo;
	}

	public static CliqueChallengeSparringMatchInfo _0024dYb(ProCliqueChallengeSparringMatchInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		CliqueChallengeSparringMatchInfo cliqueChallengeSparringMatchInfo = new CliqueChallengeSparringMatchInfo();
		cliqueChallengeSparringMatchInfo.RacingRewardIndex = _1.RacingRewardIndex;
		cliqueChallengeSparringMatchInfo.RacingPassTime = new DateTime(_1.RacingPassTime);
		foreach (KeyValuePair<int, int> item in _1.RacingFastPassInfo)
		{
			cliqueChallengeSparringMatchInfo.RacingFastPassInfo.set_Item(item.Key, item.Value);
		}
		return cliqueChallengeSparringMatchInfo;
	}

	public static ProCliqueChallengeSparringMatchInfo _0024DYb(CliqueChallengeSparringMatchInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProCliqueChallengeSparringMatchInfo proCliqueChallengeSparringMatchInfo = new ProCliqueChallengeSparringMatchInfo();
		proCliqueChallengeSparringMatchInfo.RacingRewardIndex = _1.RacingRewardIndex;
		proCliqueChallengeSparringMatchInfo.RacingPassTime = _1.RacingPassTime.Ticks;
		foreach (KeyValuePair<int, int> item in _1.RacingFastPassInfo)
		{
			proCliqueChallengeSparringMatchInfo.RacingFastPassInfo.set_Item(item.Key, item.Value);
		}
		return proCliqueChallengeSparringMatchInfo;
	}

	public static CliqueChallengeSMatchChallengeInfo _0024eYb(ProCliqueChallengeSMatchChallengeInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		CliqueChallengeSMatchChallengeInfo cliqueChallengeSMatchChallengeInfo = new CliqueChallengeSMatchChallengeInfo();
		foreach (KeyValuePair<int, int> challengeReward in _1.ChallengeRewards)
		{
			cliqueChallengeSMatchChallengeInfo.ChallengeRewards.set_Item(challengeReward.Key, challengeReward.Value);
		}
		return cliqueChallengeSMatchChallengeInfo;
	}

	public static ProCliqueChallengeSMatchChallengeInfo _0024EYb(CliqueChallengeSMatchChallengeInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProCliqueChallengeSMatchChallengeInfo proCliqueChallengeSMatchChallengeInfo = new ProCliqueChallengeSMatchChallengeInfo();
		foreach (KeyValuePair<int, int> challengeReward in _1.ChallengeRewards)
		{
			proCliqueChallengeSMatchChallengeInfo.ChallengeRewards.set_Item(challengeReward.Key, challengeReward.Value);
		}
		return proCliqueChallengeSMatchChallengeInfo;
	}

	public static ProCliqueChallengeCollectLimitOpenInfo _0024fYb(CliqueChallengeCollectLimitOpenInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProCliqueChallengeCollectLimitOpenInfo
		{
			CliqueType = (int)_1.CliqueType,
			StartDate = _1.StartDate.Ticks,
			EndDate = _1.EndDate.Ticks,
			Source = _1.Source
		};
	}

	public static CliqueChallengeCollectLimitOpenInfo _0024FYb(ProCliqueChallengeCollectLimitOpenInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new CliqueChallengeCollectLimitOpenInfo((CliqueChallengeCliqueType)_1.CliqueType, new DateTime(_1.StartDate), new DateTime(_1.EndDate), _1.Source);
	}

	public static CliqueMissionInfo _0024gYb(ProCliqueMissionInfo _1)
	{
		return new CliqueMissionInfo(_1.Id, (CliqueMissionState)_1.State);
	}

	public static ProCliqueMissionInfo _0024GYb(CliqueMissionInfo _1)
	{
		return new ProCliqueMissionInfo
		{
			Id = _1.Id,
			State = (int)_1.State
		};
	}

	public static ProCloudGalleryEntryInfo _0024hYb(CloudGalleryEntryInfo _1)
	{
		ProCloudGalleryEntryInfo proCloudGalleryEntryInfo = new ProCloudGalleryEntryInfo();
		proCloudGalleryEntryInfo.EntryId = _1.EntryId;
		proCloudGalleryEntryInfo.DifficultyId = _1.DifficultyId;
		foreach (CloudGalleryLevelInfo levelInfo in _1.LevelInfoList)
		{
			ProCloudGalleryLevelInfo item = _0024iYb(levelInfo);
			proCloudGalleryEntryInfo.LevelInfoList.Add(item);
		}
		proCloudGalleryEntryInfo.CompletedDifficultyIdList.AddRange(_1.CompletedDifficultyIdList);
		proCloudGalleryEntryInfo.ClaimedTopScoreRewardId = _1.ClaimedTopScoreRewardId;
		proCloudGalleryEntryInfo.TotalScore = _1.TotalScore;
		return proCloudGalleryEntryInfo;
	}

	public static CloudGalleryEntryInfo _0024HYb(ProCloudGalleryEntryInfo _1)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = new CloudGalleryEntryInfo(_1.EntryId);
		cloudGalleryEntryInfo.DifficultyId = _1.DifficultyId;
		foreach (ProCloudGalleryLevelInfo levelInfo in _1.LevelInfoList)
		{
			CloudGalleryLevelInfo item = _0024IYb(levelInfo);
			cloudGalleryEntryInfo.LevelInfoList.Add(item);
		}
		cloudGalleryEntryInfo.CompletedDifficultyIdList.AddRange(_1.CompletedDifficultyIdList);
		cloudGalleryEntryInfo.ClaimedTopScoreRewardId = _1.ClaimedTopScoreRewardId;
		cloudGalleryEntryInfo.TotalScore = _1.TotalScore;
		return cloudGalleryEntryInfo;
	}

	public static ProCloudGalleryLevelInfo _0024iYb(CloudGalleryLevelInfo _1)
	{
		ProCloudGalleryLevelInfo proCloudGalleryLevelInfo = new ProCloudGalleryLevelInfo();
		proCloudGalleryLevelInfo.LevelId = _1.LevelId;
		proCloudGalleryLevelInfo.ObtainedScore = _1.ObtainedScore;
		proCloudGalleryLevelInfo.CompleteCharIdList.AddRange(_1.CompleteCharIdList);
		return proCloudGalleryLevelInfo;
	}

	public static CloudGalleryLevelInfo _0024IYb(ProCloudGalleryLevelInfo _1)
	{
		CloudGalleryLevelInfo cloudGalleryLevelInfo = new CloudGalleryLevelInfo(_1.LevelId);
		cloudGalleryLevelInfo.ObtainedScore = _1.ObtainedScore;
		cloudGalleryLevelInfo.CompleteCharIdList.AddRange(_1.CompleteCharIdList);
		return cloudGalleryLevelInfo;
	}

	public static CharCommentEntry _0024jYb(ProCharCommentEntry _1)
	{
		return new CharCommentEntry
		{
			InstanceId = _1.InstanceId,
			Content = _1.Content,
			UserId = _1.UserId,
			Name = _1.Name,
			Level = _1.Level,
			LikeNums = _1.LikeNums,
			CommentTime = new DateTime(_1.CommentTime)
		};
	}

	public static ProCharCommentEntry _0024JYb(CharCommentEntry _1)
	{
		return new ProCharCommentEntry
		{
			InstanceId = _1.InstanceId,
			Content = _1.Content,
			UserId = _1.UserId,
			Name = _1.Name,
			Level = _1.Level,
			LikeNums = _1.LikeNums,
			CommentTime = _1.CommentTime.Ticks
		};
	}

	public static ProDictionary _0024kYb(KeyValuePair<int, int> _1)
	{
		return new ProDictionary
		{
			Key = _1.Key,
			Value = _1.Value
		};
	}

	public static ProInt2BoolPair _0024KYb(KeyValuePair<int, bool> _1)
	{
		return new ProInt2BoolPair
		{
			Key = _1.Key,
			Value = _1.Value
		};
	}

	public static ProInt32List _0024lYb(List<int> _1)
	{
		ProInt32List proInt32List = new ProInt32List();
		proInt32List.Values.AddRange(_1);
		return proInt32List;
	}

	public static List<int> _0024LYb(ProInt32List _1)
	{
		List<int> list = new List<int>();
		list.AddRange(_1.Values);
		return list;
	}

	public static PlayerSimpleInfo _0024mYb(ProPlayerSimplestInfo _1)
	{
		return new PlayerSimpleInfo
		{
			UserId = _1.UserId,
			Name = _1.PlayerName,
			Level = _1.PlayerLevel,
			HeadIcon = _1.HeadIcon,
			EquipTitle = _1.EquipTitleId,
			BattleShowIcon = _1.BattleShowIcon
		};
	}

	public static void _0024MYb(ProPlayerSimplestInfo _1, PlayerSimpleInfo _1)
	{
		_1.UserId = _1.UserId;
		_1.Name = _1.PlayerName;
		_1.Level = _1.PlayerLevel;
		_1.HeadIcon = _1.HeadIcon;
		_1.EquipTitle = _1.EquipTitleId;
		_1.BattleShowIcon = _1.BattleShowIcon;
	}

	public static ProPlayerSimplestInfo _0024nYb(PlayerSimpleInfo _1)
	{
		return new ProPlayerSimplestInfo
		{
			UserId = _1.UserId,
			PlayerName = _1.Name,
			PlayerLevel = _1.Level,
			HeadIcon = _1.HeadIcon,
			EquipTitleId = _1.EquipTitle,
			BattleShowIcon = _1.BattleShowIcon
		};
	}

	public static AddCurrencyRule _0024NYb(ProAddCurrencyRule _1)
	{
		return new AddCurrencyRule
		{
			Currency = (CurrencyType)_1.Currency,
			CanExceedDailyLimit = _1.CanExceedDailyLimit
		};
	}

	public static ProAddCurrencyRule _0024oYb(AddCurrencyRule _1)
	{
		return new ProAddCurrencyRule
		{
			Currency = (int)_1.Currency,
			CanExceedDailyLimit = _1.CanExceedDailyLimit
		};
	}

	public static FriendAidRewardInfo _0024OYb(ProFriendAidRewardInfo _1)
	{
		return new FriendAidRewardInfo
		{
			Reputation = _1.Reputation,
			FriendUserId = _1.FriendUserId,
			FriendUserName = _1.FriendUserName,
			IsFriend = _1.IsFriend,
			CharId = _1.CharId,
			CharLevel = _1.CharLevel,
			HeadIcon = _1.HeadIcon
		};
	}

	public static ProFriendAidRewardInfo _0024pYb(FriendAidRewardInfo _1)
	{
		return new ProFriendAidRewardInfo
		{
			Reputation = _1.Reputation,
			FriendUserId = _1.FriendUserId,
			FriendUserName = _1.FriendUserName,
			IsFriend = _1.IsFriend,
			CharId = _1.CharId,
			CharLevel = _1.CharLevel,
			HeadIcon = _1.HeadIcon
		};
	}

	public static Dictionary<int, int> _0024PYb(MapField<int, int> _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> item in _1)
		{
			dictionary.Add(item.Key, item.Value);
		}
		return dictionary;
	}

	public static CustomizedCharacterInfo _0024qYb(ProCustomizedCharacterInfo _1)
	{
		CustomizedCharacterInfo customizedCharacterInfo = new CustomizedCharacterInfo
		{
			CharId = _1.CharId
		};
		if (_1.SelectedActiveSkillIds.Count > 0)
		{
			customizedCharacterInfo.SelectedActiveSkillIds.AddRange(_1.SelectedActiveSkillIds);
		}
		if (_1.SelectedPassiveSkillIds.Count > 0)
		{
			customizedCharacterInfo.SelectedPassiveSkillIds.AddRange(_1.SelectedPassiveSkillIds);
		}
		for (int i = 0; i < customizedCharacterInfo.SoulStoneInstanceIds.Length; i++)
		{
			if (i < _1.SoulStoneInstanceIds.Count)
			{
				customizedCharacterInfo.SoulStoneInstanceIds[i] = _1.SoulStoneInstanceIds.get_Item(i);
			}
		}
		foreach (ProCustomizedCharacterEquipInfo equipInfo in _1.EquipInfos)
		{
			customizedCharacterInfo.EquipInfos.set_Item((CharacterEquipType)equipInfo.EquipType, equipInfo.ScrollInstanceId);
		}
		return customizedCharacterInfo;
	}

	public static ProCustomizedCharacterInfo _0024QYb(CustomizedCharacterInfo _1)
	{
		ProCustomizedCharacterInfo proCustomizedCharacterInfo = new ProCustomizedCharacterInfo();
		proCustomizedCharacterInfo.CharId = _1.CharId;
		if (_1.SelectedActiveSkillIds.Count > 0)
		{
			proCustomizedCharacterInfo.SelectedActiveSkillIds.AddRange(_1.SelectedActiveSkillIds);
		}
		if (_1.SelectedPassiveSkillIds.Count > 0)
		{
			proCustomizedCharacterInfo.SelectedPassiveSkillIds.AddRange(_1.SelectedPassiveSkillIds);
		}
		proCustomizedCharacterInfo.SoulStoneInstanceIds.AddRange(_1.SoulStoneInstanceIds);
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in _1.EquipInfos)
		{
			ProCustomizedCharacterEquipInfo proCustomizedCharacterEquipInfo = new ProCustomizedCharacterEquipInfo();
			proCustomizedCharacterEquipInfo.EquipType = (int)equipInfo.Key;
			proCustomizedCharacterEquipInfo.ScrollInstanceId = equipInfo.Value;
			proCustomizedCharacterInfo.EquipInfos.Add(proCustomizedCharacterEquipInfo);
		}
		return proCustomizedCharacterInfo;
	}

	private static DanmakuEntry _0024rYb(ProDanmakuEntry _1)
	{
		return new DanmakuEntry
		{
			UserId = _1.UserId,
			Content = _1.Content
		};
	}

	private static ProDanmakuEntry _0024RYb(DanmakuEntry _1)
	{
		return new ProDanmakuEntry
		{
			UserId = _1.UserId,
			Content = _1.Content
		};
	}

	private static TurnDanmaku _0024sYb(ProTurnDanmaku _1)
	{
		TurnDanmaku turnDanmaku = new TurnDanmaku
		{
			Turn = _1.Turn
		};
		foreach (ProDanmakuEntry entry in _1.Entries)
		{
			DanmakuEntry value = _0024rYb(entry);
			turnDanmaku.Entries.AddLast(value);
		}
		return turnDanmaku;
	}

	private static ProTurnDanmaku _0024SYb(TurnDanmaku _1)
	{
		ProTurnDanmaku proTurnDanmaku = new ProTurnDanmaku
		{
			Turn = _1.Turn
		};
		foreach (DanmakuEntry entry in _1.Entries)
		{
			ProDanmakuEntry item = _0024RYb(entry);
			proTurnDanmaku.Entries.Add(item);
		}
		return proTurnDanmaku;
	}

	public static LevelDanmaku _0024tYb(ProLevelDanmaku _1)
	{
		LevelDanmaku levelDanmaku = new LevelDanmaku();
		foreach (ProTurnDanmaku turnDanmaku in _1.TurnDanmakus)
		{
			TurnDanmaku item = _0024sYb(turnDanmaku);
			levelDanmaku.TurnDanmakus.Add(item);
		}
		return levelDanmaku;
	}

	public static ProLevelDanmaku _0024TYb(LevelDanmaku _1)
	{
		ProLevelDanmaku proLevelDanmaku = new ProLevelDanmaku();
		foreach (TurnDanmaku turnDanmaku in _1.TurnDanmakus)
		{
			ProTurnDanmaku item = _0024SYb(turnDanmaku);
			proLevelDanmaku.TurnDanmakus.Add(item);
		}
		return proLevelDanmaku;
	}

	public static PostDanmakuEntry _0024uYb(ProPostDanmakuEntry _1)
	{
		return new PostDanmakuEntry
		{
			Turn = _1.Turn,
			Content = _1.Content
		};
	}

	public static ProPostDanmakuEntry _0024UYb(PostDanmakuEntry _1)
	{
		return new ProPostDanmakuEntry
		{
			Turn = _1.Turn,
			Content = _1.Content
		};
	}

	public static DelegateMissionGuildSharedInfo _0024vYb(ProDelegateMissionGuildSharedInfo _1)
	{
		DelegateMissionGuildSharedInfo delegateMissionGuildSharedInfo = new DelegateMissionGuildSharedInfo();
		delegateMissionGuildSharedInfo.Seq = _1.Seq;
		delegateMissionGuildSharedInfo.NextAskSharedTime = new DateTime(_1.NextAskSharedTime);
		delegateMissionGuildSharedInfo.SharedAssistUsers.AddRange(_1.SharedAssistUsers);
		return delegateMissionGuildSharedInfo;
	}

	public static ProDelegateMissionGuildSharedInfo _0024VYb(DelegateMissionGuildSharedInfo _1)
	{
		ProDelegateMissionGuildSharedInfo proDelegateMissionGuildSharedInfo = new ProDelegateMissionGuildSharedInfo();
		proDelegateMissionGuildSharedInfo.Seq = _1.Seq;
		proDelegateMissionGuildSharedInfo.NextAskSharedTime = _1.NextAskSharedTime.Ticks;
		proDelegateMissionGuildSharedInfo.SharedAssistUsers.AddRange(_1.SharedAssistUsers);
		return proDelegateMissionGuildSharedInfo;
	}

	public static DelegateMissionGuildCooperateInfo _0024wYb(ProDelegateMissionGuildCooperateInfo _1)
	{
		return new DelegateMissionGuildCooperateInfo
		{
			Seq = _1.Seq,
			CooperateAssistName = _1.CooperateAssistName
		};
	}

	public static ProDelegateMissionGuildCooperateInfo _0024WYb(DelegateMissionGuildCooperateInfo _1)
	{
		return new ProDelegateMissionGuildCooperateInfo
		{
			Seq = _1.Seq,
			CooperateAssistName = _1.CooperateAssistName
		};
	}

	public static PendingDelegateMissionInfo _0024xYb(ProPendingDelegateMissionInfo _1)
	{
		PendingDelegateMissionInfo pendingDelegateMissionInfo = new PendingDelegateMissionInfo
		{
			Id = _1.Id,
			ReduceTimeSecond = _1.ReduceTimeSecond
		};
		pendingDelegateMissionInfo.Characters.AddRange(_1.Characters);
		if (_1.GuildSharedInfo != null)
		{
			pendingDelegateMissionInfo.GuildSharedInfo = _0024vYb(_1.GuildSharedInfo);
		}
		return pendingDelegateMissionInfo;
	}

	public static ProPendingDelegateMissionInfo _0024XYb(PendingDelegateMissionInfo _1)
	{
		ProPendingDelegateMissionInfo proPendingDelegateMissionInfo = new ProPendingDelegateMissionInfo
		{
			Id = _1.Id,
			ReduceTimeSecond = _1.ReduceTimeSecond
		};
		proPendingDelegateMissionInfo.Characters.AddRange(_1.Characters);
		if (_1.GuildSharedInfo != null)
		{
			proPendingDelegateMissionInfo.GuildSharedInfo = _0024VYb(_1.GuildSharedInfo);
		}
		return proPendingDelegateMissionInfo;
	}

	public static ProcessingDelegateMissionInfo _0024yYb(ProProcessingDelegateMissionInfo _1)
	{
		ProcessingDelegateMissionInfo processingDelegateMissionInfo = new ProcessingDelegateMissionInfo
		{
			m_id = _1.Id,
			m_endTime = new DateTime(_1.EndTime),
			m_startTime = new DateTime(_1.StartTime),
			m_isCompleted = _1.IsCompleted,
			m_isPendingTransformed = _1.IsPendingTransformed
		};
		processingDelegateMissionInfo.m_characters.AddRange(_1.Characters);
		if (_1.GuildSharedInfo != null)
		{
			processingDelegateMissionInfo.m_guildSharedInfo = _0024vYb(_1.GuildSharedInfo);
		}
		if (_1.GuildCooperateInfo != null)
		{
			processingDelegateMissionInfo.m_guildCooperateInfo = _0024wYb(_1.GuildCooperateInfo);
		}
		return processingDelegateMissionInfo;
	}

	public static ProProcessingDelegateMissionInfo _0024YYb(ProcessingDelegateMissionInfo _1)
	{
		ProProcessingDelegateMissionInfo proProcessingDelegateMissionInfo = new ProProcessingDelegateMissionInfo
		{
			Id = _1.m_id,
			StartTime = _1.m_startTime.Ticks,
			EndTime = _1.m_endTime.Ticks,
			IsCompleted = _1.m_isCompleted,
			IsPendingTransformed = _1.m_isPendingTransformed
		};
		proProcessingDelegateMissionInfo.Characters.AddRange(_1.m_characters);
		if (_1.m_guildSharedInfo != null)
		{
			proProcessingDelegateMissionInfo.GuildSharedInfo = _0024VYb(_1.m_guildSharedInfo);
		}
		if (_1.m_guildCooperateInfo != null)
		{
			proProcessingDelegateMissionInfo.GuildCooperateInfo = _0024WYb(_1.m_guildCooperateInfo);
		}
		return proProcessingDelegateMissionInfo;
	}

	public static WaitCooperateDelegateMissionInfo _0024zYb(ProWaitCooperateDelegateMissionInfo _1)
	{
		WaitCooperateDelegateMissionInfo waitCooperateDelegateMissionInfo = new WaitCooperateDelegateMissionInfo();
		waitCooperateDelegateMissionInfo.m_id = _1.Id;
		waitCooperateDelegateMissionInfo.m_guildSeq = _1.GuildSeq;
		waitCooperateDelegateMissionInfo.m_characters.AddRange(_1.Characters);
		return waitCooperateDelegateMissionInfo;
	}

	public static ProWaitCooperateDelegateMissionInfo _0024ZYb(WaitCooperateDelegateMissionInfo _1)
	{
		ProWaitCooperateDelegateMissionInfo proWaitCooperateDelegateMissionInfo = new ProWaitCooperateDelegateMissionInfo();
		proWaitCooperateDelegateMissionInfo.Id = _1.m_id;
		proWaitCooperateDelegateMissionInfo.GuildSeq = _1.m_guildSeq;
		proWaitCooperateDelegateMissionInfo.Characters.AddRange(_1.m_characters);
		return proWaitCooperateDelegateMissionInfo;
	}

	public static ProDunHuangMuralInfo _0024azb(DunHuangMuralInfo _1)
	{
		ProDunHuangMuralInfo proDunHuangMuralInfo = new ProDunHuangMuralInfo();
		proDunHuangMuralInfo.UnlockedColors.AddRange(_1.UnlockedColors);
		foreach (DunHuangMuralRegionInfo paintRegionInfo in _1.PaintRegionInfos)
		{
			proDunHuangMuralInfo.PaintRegionInfos.Add(_0024bzb(paintRegionInfo));
		}
		proDunHuangMuralInfo.SharedMuralIds.AddRange(_1.SharedMuralIds);
		return proDunHuangMuralInfo;
	}

	public static DunHuangMuralInfo _0024Azb(ProDunHuangMuralInfo _1)
	{
		DunHuangMuralInfo dunHuangMuralInfo = new DunHuangMuralInfo();
		dunHuangMuralInfo.UnlockedColors.AddRange(_1.UnlockedColors);
		foreach (ProDunHuangMuralRegionInfo paintRegionInfo in _1.PaintRegionInfos)
		{
			dunHuangMuralInfo.PaintRegionInfos.Add(_0024Bzb(paintRegionInfo));
		}
		dunHuangMuralInfo.SharedMuralIds.AddRange(_1.SharedMuralIds);
		return dunHuangMuralInfo;
	}

	public static ProDunHuangMuralRegionInfo _0024bzb(DunHuangMuralRegionInfo _1)
	{
		return new ProDunHuangMuralRegionInfo
		{
			RegionId = _1.RegionId,
			SelectedColorId = _1.SelectedColorId,
			CurrentColor = _0024dzb(_1.CurrentColor)
		};
	}

	public static DunHuangMuralRegionInfo _0024Bzb(ProDunHuangMuralRegionInfo _1)
	{
		return new DunHuangMuralRegionInfo
		{
			RegionId = _1.RegionId,
			SelectedColorId = _1.SelectedColorId,
			CurrentColor = _0024Dzb(_1.CurrentColor)
		};
	}

	public static List<ProDunHuangMuralRegionInfo> _0024czb(IEnumerable<DunHuangMuralRegionInfo> _1)
	{
		List<ProDunHuangMuralRegionInfo> list = new List<ProDunHuangMuralRegionInfo>();
		foreach (DunHuangMuralRegionInfo item in _1)
		{
			list.Add(_0024bzb(item));
		}
		return list;
	}

	public static List<DunHuangMuralRegionInfo> _0024Czb(IEnumerable<ProDunHuangMuralRegionInfo> _1)
	{
		List<DunHuangMuralRegionInfo> list = new List<DunHuangMuralRegionInfo>();
		foreach (ProDunHuangMuralRegionInfo item in _1)
		{
			list.Add(_0024Bzb(item));
		}
		return list;
	}

	public static ProDunHuangPaintColorRGBInfo _0024dzb(DunHuangPaintColorRGBInfo _1)
	{
		return new ProDunHuangPaintColorRGBInfo
		{
			P1 = _1.P1,
			P2 = _1.P2,
			P3 = _1.P3,
			P4 = _1.P4
		};
	}

	public static DunHuangPaintColorRGBInfo _0024Dzb(ProDunHuangPaintColorRGBInfo _1)
	{
		return new DunHuangPaintColorRGBInfo
		{
			P1 = _1.P1,
			P2 = _1.P2,
			P3 = _1.P3,
			P4 = _1.P4
		};
	}

	public static EightDiagramFightRecord _0024ezb(ProEightDiagramFightRecord _1)
	{
		return new EightDiagramFightRecord
		{
			LevelId = _1.LevelId,
			UsedAssistId = _1.UsedAssistId
		};
	}

	public static ProEightDiagramFightRecord _0024Ezb(EightDiagramFightRecord _1)
	{
		return new ProEightDiagramFightRecord
		{
			LevelId = _1.LevelId,
			UsedAssistId = _1.UsedAssistId
		};
	}

	public static EightDiagramRewardInfo _0024fzb(ProEightDiagramRewardInfo _1)
	{
		return new EightDiagramRewardInfo
		{
			LevelId = _1.LevelId,
			GotNormalReward = _1.GotNormalReward,
			GotHardReward = _1.GotHardReward
		};
	}

	public static ProEightDiagramRewardInfo _0024Fzb(EightDiagramRewardInfo _1)
	{
		return new ProEightDiagramRewardInfo
		{
			LevelId = _1.LevelId,
			GotNormalReward = _1.GotNormalReward,
			GotHardReward = _1.GotHardReward
		};
	}

	public static EquipSeparatorEntityInfo _0024gzb(ProEquipSeparatorEntityInfo _1)
	{
		EquipSeparatorEntityInfo equipSeparatorEntityInfo = new EquipSeparatorEntityInfo((EquipSeparatorType)_1.ESType);
		equipSeparatorEntityInfo.NewCharacterIds.AddRange(_1.NewCharacterIds);
		foreach (ProEquipSeparatorCharacterInfo allCharacter in _1.AllCharacters)
		{
			EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024hzb(allCharacter);
			equipSeparatorEntityInfo.AllCharacters.set_Item(equipSeparatorCharacterInfo.CharId, equipSeparatorCharacterInfo);
		}
		return equipSeparatorEntityInfo;
	}

	public static ProEquipSeparatorEntityInfo _0024Gzb(EquipSeparatorEntityInfo _1)
	{
		ProEquipSeparatorEntityInfo proEquipSeparatorEntityInfo = new ProEquipSeparatorEntityInfo();
		proEquipSeparatorEntityInfo.ESType = (int)_1.ESType;
		proEquipSeparatorEntityInfo.NewCharacterIds.AddRange(_1.NewCharacterIds);
		foreach (EquipSeparatorCharacterInfo value in _1.AllCharacters.Values)
		{
			ProEquipSeparatorCharacterInfo item = _0024Hzb(value);
			proEquipSeparatorEntityInfo.AllCharacters.Add(item);
		}
		return proEquipSeparatorEntityInfo;
	}

	public static EquipSeparatorCharacterInfo _0024hzb(ProEquipSeparatorCharacterInfo _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = new EquipSeparatorCharacterInfo(_1.CharId);
		if (_1.ActiveSkillIds.Count > 0)
		{
			equipSeparatorCharacterInfo.ActiveSkillIds.AddRange(_1.ActiveSkillIds);
		}
		if (_1.PassiveSkillIds.Count > 0)
		{
			equipSeparatorCharacterInfo.PassiveSkillIds.AddRange(_1.PassiveSkillIds);
		}
		for (int i = 0; i < equipSeparatorCharacterInfo.SoulInstanceIds.Length; i++)
		{
			if (i < _1.SoulInstanceIds.Count)
			{
				equipSeparatorCharacterInfo.SoulInstanceIds[i] = _1.SoulInstanceIds.get_Item(i);
			}
		}
		foreach (ProEquipSeparatorEquipInfo equipInfo in _1.EquipInfos)
		{
			equipSeparatorCharacterInfo.EquipInfos.set_Item((CharacterEquipType)equipInfo.EquipType, equipInfo.ScrollInstanceId);
		}
		equipSeparatorCharacterInfo.EnhanceFabaoId = _1.EnhanceFabaoId;
		equipSeparatorCharacterInfo.EnhanceSlot = _1.EnhanceSlot;
		equipSeparatorCharacterInfo.BigStarStepId = _1.BigStarStepId;
		equipSeparatorCharacterInfo.GodDemonInfo = _0024zXb(_1.GodDemonInfo);
		return equipSeparatorCharacterInfo;
	}

	public static ProEquipSeparatorCharacterInfo _0024Hzb(EquipSeparatorCharacterInfo _1)
	{
		ProEquipSeparatorCharacterInfo proEquipSeparatorCharacterInfo = new ProEquipSeparatorCharacterInfo();
		proEquipSeparatorCharacterInfo.CharId = _1.CharId;
		if (_1.ActiveSkillIds.Count > 0)
		{
			proEquipSeparatorCharacterInfo.ActiveSkillIds.AddRange(_1.ActiveSkillIds);
		}
		if (_1.PassiveSkillIds.Count > 0)
		{
			proEquipSeparatorCharacterInfo.PassiveSkillIds.AddRange(_1.PassiveSkillIds);
		}
		proEquipSeparatorCharacterInfo.SoulInstanceIds.AddRange(_1.SoulInstanceIds);
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in _1.EquipInfos)
		{
			ProEquipSeparatorEquipInfo proEquipSeparatorEquipInfo = new ProEquipSeparatorEquipInfo();
			proEquipSeparatorEquipInfo.EquipType = (int)equipInfo.Key;
			proEquipSeparatorEquipInfo.ScrollInstanceId = equipInfo.Value;
			proEquipSeparatorCharacterInfo.EquipInfos.Add(proEquipSeparatorEquipInfo);
		}
		proEquipSeparatorCharacterInfo.EnhanceFabaoId = _1.EnhanceFabaoId;
		proEquipSeparatorCharacterInfo.EnhanceSlot = _1.EnhanceSlot;
		proEquipSeparatorCharacterInfo.BigStarStepId = _1.BigStarStepId;
		proEquipSeparatorCharacterInfo.GodDemonInfo = _0024ZXb(_1.GodDemonInfo);
		return proEquipSeparatorCharacterInfo;
	}

	public static ProExchangeStoreInfo _0024izb(ExchangeStore _1)
	{
		ProExchangeStoreInfo proExchangeStoreInfo = new ProExchangeStoreInfo();
		proExchangeStoreInfo.StoreId = _1._0024shb();
		foreach (ExchangeStoreItem item in _1._0024Shb())
		{
			proExchangeStoreInfo.ExchangeStoreItems.Add(_0024jzb(item));
		}
		return proExchangeStoreInfo;
	}

	public static ExchangeStore _0024Izb(ProExchangeStoreInfo _1)
	{
		ExchangeStore exchangeStore = new ExchangeStore(_1.StoreId);
		foreach (ProExchangeStoreItemInfo exchangeStoreItem2 in _1.ExchangeStoreItems)
		{
			ExchangeStoreItem exchangeStoreItem = _0024Jzb(exchangeStoreItem2);
			if (exchangeStoreItem != null)
			{
				exchangeStore._0024Rhb(exchangeStoreItem);
			}
		}
		return exchangeStore;
	}

	public static ProExchangeStoreItemInfo _0024jzb(ExchangeStoreItem _1)
	{
		return new ProExchangeStoreItemInfo
		{
			StoreItemId = _1._0024Ehb(),
			SellNum = _1._0024Ghb()
		};
	}

	public static ExchangeStoreItem _0024Jzb(ProExchangeStoreItemInfo _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataExchangeStoreItemInfo(_1.StoreItemId) != null)
		{
			return new ExchangeStoreItem(_1.StoreItemId, _1.SellNum);
		}
		return null;
	}

	public static FaBaoChallengeDifficultyInfo _0024kzb(ProFaBaoChallengeDifficultyInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new FaBaoChallengeDifficultyInfo
		{
			LevelDifficulty = _1.LevelDifficulty,
			HighestNumber = _1.HighestNumber,
			FaBaoLevel = _1.FaBaoLevel
		};
	}

	public static ProFaBaoChallengeDifficultyInfo _0024Kzb(FaBaoChallengeDifficultyInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProFaBaoChallengeDifficultyInfo
		{
			LevelDifficulty = _1.LevelDifficulty,
			HighestNumber = _1.HighestNumber,
			FaBaoLevel = _1.FaBaoLevel
		};
	}

	public static FaBaoInfo _0024lzb(ProFaBaoInfo _1)
	{
		FaBaoInfo faBaoInfo = new FaBaoInfo();
		faBaoInfo.FaBaoId = _1.FaBaoId;
		faBaoInfo.FaBaoUnLock = _1.UnLock;
		faBaoInfo.Points = _1.Points;
		if (_1.CurLevel != null)
		{
			faBaoInfo.CurLevel = _0024Mzb(_1.CurLevel);
		}
		if (_1.SoulSlotInfos != null && _1.SoulSlotInfos.Any())
		{
			Dictionary<int, FaBaoSoulSlotInfo> dictionary = (faBaoInfo.SoulSlotInfos = new Dictionary<int, FaBaoSoulSlotInfo>());
			foreach (ProFaBaoSoulSlotInfo soulSlotInfo in _1.SoulSlotInfos)
			{
				FaBaoSoulSlotInfo faBaoSoulSlotInfo = _0024Ozb(soulSlotInfo);
				dictionary.Add(faBaoSoulSlotInfo.SlotId, faBaoSoulSlotInfo);
			}
		}
		if (_1.EnchantSlotInfos != null && _1.EnchantSlotInfos.Any())
		{
			Dictionary<int, FaBaoEnchantSlotInfo> dictionary3 = (faBaoInfo.EnchantSlotInfos = new Dictionary<int, FaBaoEnchantSlotInfo>());
			foreach (ProFaBaoEnchantSlotInfo enchantSlotInfo in _1.EnchantSlotInfos)
			{
				FaBaoEnchantSlotInfo faBaoEnchantSlotInfo = _0024Pzb(enchantSlotInfo);
				dictionary3.Add(faBaoEnchantSlotInfo.SlotId, faBaoEnchantSlotInfo);
			}
		}
		return faBaoInfo;
	}

	public static List<FaBaoInfo> _0024Lzb(List<ProFaBaoInfo> _1)
	{
		List<FaBaoInfo> list = new List<FaBaoInfo>();
		foreach (ProFaBaoInfo item2 in _1)
		{
			FaBaoInfo item = _0024lzb(item2);
			list.Add(item);
		}
		return list;
	}

	public static ProFaBaoInfo _0024mzb(FaBaoInfo _1)
	{
		ProFaBaoInfo proFaBaoInfo = new ProFaBaoInfo();
		proFaBaoInfo.FaBaoId = _1.FaBaoId;
		proFaBaoInfo.UnLock = _1.FaBaoUnLock;
		proFaBaoInfo.Points = _1.Points;
		if (_1.CurLevel != null)
		{
			proFaBaoInfo.CurLevel = _0024nzb(_1.CurLevel);
		}
		if (_1.SoulSlotInfos != null)
		{
			foreach (FaBaoSoulSlotInfo value in _1.SoulSlotInfos.Values)
			{
				ProFaBaoSoulSlotInfo item = _0024pzb(value);
				proFaBaoInfo.SoulSlotInfos.Add(item);
			}
		}
		if (_1.EnchantSlotInfos != null)
		{
			foreach (FaBaoEnchantSlotInfo value2 in _1.EnchantSlotInfos.Values)
			{
				ProFaBaoEnchantSlotInfo item2 = _0024qzb(value2);
				proFaBaoInfo.EnchantSlotInfos.Add(item2);
			}
		}
		return proFaBaoInfo;
	}

	public static FaBaoLevelInfo _0024Mzb(ProFaBaoLevelInfo _1)
	{
		FaBaoLevelInfo faBaoLevelInfo = new FaBaoLevelInfo();
		faBaoLevelInfo.Level = _1.Level;
		Dictionary<int, FaBaoForgeSlotInfo> dictionary = (faBaoLevelInfo.ForgeSlotInfos = new Dictionary<int, FaBaoForgeSlotInfo>());
		if (_1.ForgeSlotInfos != null)
		{
			foreach (ProFaBaoForgeSlotInfo forgeSlotInfo in _1.ForgeSlotInfos)
			{
				FaBaoForgeSlotInfo faBaoForgeSlotInfo = _0024Nzb(forgeSlotInfo);
				dictionary.Add(faBaoForgeSlotInfo.SlotId, faBaoForgeSlotInfo);
			}
		}
		return faBaoLevelInfo;
	}

	public static ProFaBaoLevelInfo _0024nzb(FaBaoLevelInfo _1)
	{
		ProFaBaoLevelInfo proFaBaoLevelInfo = new ProFaBaoLevelInfo();
		proFaBaoLevelInfo.Level = _1.Level;
		if (_1.ForgeSlotInfos != null)
		{
			foreach (FaBaoForgeSlotInfo value in _1.ForgeSlotInfos.Values)
			{
				ProFaBaoForgeSlotInfo item = _0024ozb(value);
				proFaBaoLevelInfo.ForgeSlotInfos.Add(item);
			}
		}
		return proFaBaoLevelInfo;
	}

	public static FaBaoForgeSlotInfo _0024Nzb(ProFaBaoForgeSlotInfo _1)
	{
		return new FaBaoForgeSlotInfo
		{
			SlotId = _1.SlotId,
			Actived = _1.Actived
		};
	}

	public static ProFaBaoForgeSlotInfo _0024ozb(FaBaoForgeSlotInfo _1)
	{
		return new ProFaBaoForgeSlotInfo
		{
			SlotId = _1.SlotId,
			Actived = _1.Actived
		};
	}

	public static FaBaoSoulSlotInfo _0024Ozb(ProFaBaoSoulSlotInfo _1)
	{
		return new FaBaoSoulSlotInfo
		{
			SlotId = _1.SlotId,
			Unlock = _1.Unlock,
			LinbaoId = _1.LinbaoId,
			LinbaoHandBookId = _1.LinbaoHandBookId,
			PointLevel = _1.PointLevel
		};
	}

	public static ProFaBaoSoulSlotInfo _0024pzb(FaBaoSoulSlotInfo _1)
	{
		return new ProFaBaoSoulSlotInfo
		{
			SlotId = _1.SlotId,
			Unlock = _1.Unlock,
			LinbaoId = _1.LinbaoId,
			LinbaoHandBookId = _1.LinbaoHandBookId,
			PointLevel = _1.PointLevel
		};
	}

	public static FaBaoEnchantSlotInfo _0024Pzb(ProFaBaoEnchantSlotInfo _1)
	{
		return new FaBaoEnchantSlotInfo
		{
			SlotId = _1.SlotId,
			CharacterId = _1.CharacterId
		};
	}

	public static ProFaBaoEnchantSlotInfo _0024qzb(FaBaoEnchantSlotInfo _1)
	{
		return new ProFaBaoEnchantSlotInfo
		{
			SlotId = _1.SlotId,
			CharacterId = _1.CharacterId
		};
	}

	public static FaBaoLinbaoHandBookInfo _0024Qzb(ProFaBaoLinbaoHandbookInfo _1)
	{
		return new FaBaoLinbaoHandBookInfo(_1.LinbaoHandBookId, _1.LinbaoId)
		{
			FaBaoId = _1.FaBaoId
		};
	}

	public static ProFaBaoLinbaoHandbookInfo _0024rzb(FaBaoLinbaoHandBookInfo _1)
	{
		return new ProFaBaoLinbaoHandbookInfo
		{
			LinbaoHandBookId = _1.LinbaoHandBookId,
			LinbaoId = _1.LinbaoId,
			FaBaoId = _1.FaBaoId
		};
	}

	public static FaBaoCarryInfo _0024Rzb(ProFaBaoCarryInfo _1)
	{
		FaBaoCarryInfo faBaoCarryInfo = new FaBaoCarryInfo();
		faBaoCarryInfo.CarryId = _1.CarryId;
		faBaoCarryInfo.FaBaoIds.AddRange(_1.FaBaoIds);
		return faBaoCarryInfo;
	}

	public static ProFaBaoCarryInfo _0024szb(FaBaoCarryInfo _1)
	{
		ProFaBaoCarryInfo proFaBaoCarryInfo = new ProFaBaoCarryInfo();
		proFaBaoCarryInfo.CarryId = _1.CarryId;
		if (_1.FaBaoIds != null)
		{
			proFaBaoCarryInfo.FaBaoIds.AddRange(_1.FaBaoIds);
		}
		return proFaBaoCarryInfo;
	}

	public static FaBaoInstanceInfo _0024Szb(ProFaBaoInstanceInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		FaBaoInstanceInfo faBaoInstanceInfo = new FaBaoInstanceInfo
		{
			FaBaoId = _1.FaBaoId,
			Points = _1.Points
		};
		if (_1.CurLevel != null)
		{
			faBaoInstanceInfo.CurLevel = _0024Mzb(_1.CurLevel);
		}
		if (_1.SoulSlotInfos != null)
		{
			faBaoInstanceInfo.SoulSlotInfos = new Dictionary<int, FaBaoSoulSlotInfo>();
			foreach (ProFaBaoSoulSlotInfo soulSlotInfo in _1.SoulSlotInfos)
			{
				FaBaoSoulSlotInfo faBaoSoulSlotInfo = _0024Ozb(soulSlotInfo);
				faBaoInstanceInfo.SoulSlotInfos.Add(faBaoSoulSlotInfo.SlotId, faBaoSoulSlotInfo);
			}
		}
		if (_1.EnchantSlotInfos != null)
		{
			faBaoInstanceInfo.EnchantSlotInfos = new Dictionary<int, FaBaoEnchantSlotInfo>();
			foreach (ProFaBaoEnchantSlotInfo enchantSlotInfo in _1.EnchantSlotInfos)
			{
				FaBaoEnchantSlotInfo faBaoEnchantSlotInfo = _0024Pzb(enchantSlotInfo);
				faBaoInstanceInfo.EnchantSlotInfos.Add(faBaoEnchantSlotInfo.SlotId, faBaoEnchantSlotInfo);
			}
		}
		return faBaoInstanceInfo;
	}

	public static ProFaBaoInstanceInfo _0024tzb(FaBaoInstanceInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProFaBaoInstanceInfo proFaBaoInstanceInfo = new ProFaBaoInstanceInfo
		{
			FaBaoId = _1.FaBaoId,
			Points = _1.Points
		};
		if (_1.CurLevel != null)
		{
			proFaBaoInstanceInfo.CurLevel = _0024nzb(_1.CurLevel);
		}
		if (_1.SoulSlotInfos != null)
		{
			foreach (FaBaoSoulSlotInfo value in _1.SoulSlotInfos.Values)
			{
				proFaBaoInstanceInfo.SoulSlotInfos.Add(_0024pzb(value));
			}
		}
		if (_1.EnchantSlotInfos != null)
		{
			foreach (FaBaoEnchantSlotInfo value2 in _1.EnchantSlotInfos.Values)
			{
				proFaBaoInstanceInfo.EnchantSlotInfos.Add(_0024qzb(value2));
			}
		}
		return proFaBaoInstanceInfo;
	}

	public static FaBaoModeLimitOpenInfo _0024Tzb(ProFaBaoModeLimitOpenInfo _1)
	{
		return new FaBaoModeLimitOpenInfo(_1.LimitModeId, new DateTime(_1.StartDate), new DateTime(_1.EndDate), _1.SourceFrom);
	}

	public static ProFaBaoModeLimitOpenInfo _0024uzb(FaBaoModeLimitOpenInfo _1)
	{
		return new ProFaBaoModeLimitOpenInfo
		{
			LimitModeId = _1.LimitModeId,
			StartDate = _1.StartDate.Ticks,
			EndDate = _1.EndDate.Ticks,
			SourceFrom = _1.SourceFrom
		};
	}

	public static FengShenRoundInfo _0024Uzb(ProFengShenRoundInfo _1)
	{
		FengShenRoundInfo fengShenRoundInfo = new FengShenRoundInfo();
		fengShenRoundInfo.Round = _1.Round;
		fengShenRoundInfo.Loop = _1.Loop;
		fengShenRoundInfo.Schedule = _1.Schedule;
		fengShenRoundInfo.ChiefId = _1.ChiefId;
		fengShenRoundInfo.AssistId = _1.AssistId;
		fengShenRoundInfo.TeamLevel = _1.TeamLevel;
		fengShenRoundInfo.Exp = _1.Exp;
		fengShenRoundInfo.IsBattleWin = _1.IsBattleWin;
		foreach (ProFengShenActorInfo actor in _1.Actors)
		{
			FengShenActorInfo fengShenActorInfo = _0024Xzb(actor);
			fengShenRoundInfo.Actors.Add(fengShenActorInfo.CharId, fengShenActorInfo);
		}
		fengShenRoundInfo.SelectedFaBao.AddRange(_1.SelectedFaBao);
		foreach (int item in _1.GainedFaBao)
		{
			fengShenRoundInfo.GainedFaBao.Add(item);
		}
		foreach (int learnedPracticeNode in _1.LearnedPracticeNodes)
		{
			fengShenRoundInfo.LearnedPracticeNodes.Add(learnedPracticeNode);
		}
		fengShenRoundInfo.Gold = _1.Gold;
		fengShenRoundInfo.DailyExtraAddGoldInfos.AddRange(_0024Yzb(_1.DailyExtraAddGoldInfos));
		if (_1.TrainingInfo != null)
		{
			fengShenRoundInfo.TrainingInfo = _0024Wzb(_1.TrainingInfo);
		}
		fengShenRoundInfo.MapEvents.AddRange(_0024DZb(_1.MapEvents));
		foreach (ProFengShenBattleScheduleInfo battleScheduleEvent in _1.BattleScheduleEvents)
		{
			FengShenBattleScheduleInfo fengShenBattleScheduleInfo = _0024Vzb(battleScheduleEvent);
			if (fengShenBattleScheduleInfo != null)
			{
				fengShenRoundInfo.BattleScheduleEvents.Add(fengShenBattleScheduleInfo);
			}
		}
		fengShenRoundInfo.SelectedAssists.AddRange(_1.SelectedAssists);
		return fengShenRoundInfo;
	}

	public static ProFengShenRoundInfo _0024vzb(FengShenRoundInfo _1)
	{
		ProFengShenRoundInfo proFengShenRoundInfo = new ProFengShenRoundInfo();
		proFengShenRoundInfo.Round = _1.Round;
		proFengShenRoundInfo.Loop = _1.Loop;
		proFengShenRoundInfo.Schedule = _1.Schedule;
		proFengShenRoundInfo.ChiefId = _1.ChiefId;
		proFengShenRoundInfo.AssistId = _1.AssistId;
		proFengShenRoundInfo.TeamLevel = _1.TeamLevel;
		proFengShenRoundInfo.Exp = _1.Exp;
		proFengShenRoundInfo.IsBattleWin = _1.IsBattleWin;
		foreach (FengShenActorInfo value in _1.Actors.Values)
		{
			proFengShenRoundInfo.Actors.Add(_0024yzb(value));
		}
		proFengShenRoundInfo.SelectedFaBao.AddRange(_1.SelectedFaBao);
		foreach (int item in _1.GainedFaBao)
		{
			proFengShenRoundInfo.GainedFaBao.Add(item);
		}
		foreach (int learnedPracticeNode in _1.LearnedPracticeNodes)
		{
			proFengShenRoundInfo.LearnedPracticeNodes.Add(learnedPracticeNode);
		}
		proFengShenRoundInfo.Gold = _1.Gold;
		proFengShenRoundInfo.DailyExtraAddGoldInfos.AddRange(_0024zzb(_1.DailyExtraAddGoldInfos));
		if (_1.TrainingInfo != null)
		{
			proFengShenRoundInfo.TrainingInfo = _0024xzb(_1.TrainingInfo);
		}
		proFengShenRoundInfo.MapEvents.AddRange(_0024eZb(_1.MapEvents));
		foreach (FengShenBattleScheduleInfo battleScheduleEvent in _1.BattleScheduleEvents)
		{
			ProFengShenBattleScheduleInfo proFengShenBattleScheduleInfo = _0024wzb(battleScheduleEvent);
			if (proFengShenBattleScheduleInfo != null)
			{
				proFengShenRoundInfo.BattleScheduleEvents.Add(proFengShenBattleScheduleInfo);
			}
		}
		proFengShenRoundInfo.SelectedAssists.AddRange(_1.SelectedAssists);
		return proFengShenRoundInfo;
	}

	public static FengShenBattleScheduleInfo _0024Vzb(ProFengShenBattleScheduleInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new FengShenBattleScheduleInfo(_1.EffectId)
		{
			LifeTime = _1.LifeTime,
			EffectGroupId = _1.EffectGroupId
		};
	}

	public static ProFengShenBattleScheduleInfo _0024wzb(FengShenBattleScheduleInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProFengShenBattleScheduleInfo
		{
			EffectId = _1.EffectId,
			LifeTime = _1.LifeTime,
			EffectGroupId = _1.EffectGroupId
		};
	}

	public static FengShenTrainingInfo _0024Wzb(ProFengShenTrainingInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		FengShenTrainingInfo fengShenTrainingInfo = new FengShenTrainingInfo();
		foreach (KeyValuePair<int, int> property in _1.Properties)
		{
			fengShenTrainingInfo.Properties.Add((FengShenTrainingPropertyType)property.Key, property.Value);
		}
		foreach (KeyValuePair<int, int> item in _1.PropertiesDailyBase)
		{
			fengShenTrainingInfo.PropertiesDailyBase.Add((FengShenTrainingPropertyType)item.Key, item.Value);
		}
		foreach (ProFengShenTrainingInstructionInfo instructionInfo in _1.InstructionInfos)
		{
			fengShenTrainingInfo.InstructionInfos.Add(_0024Zzb(instructionInfo));
		}
		foreach (ProFengShenTrainingExecInstructionInfo execInstructionInfo in _1.ExecInstructionInfos)
		{
			fengShenTrainingInfo.ExecInstructionInfos.Add(_0024AZb(execInstructionInfo));
		}
		fengShenTrainingInfo.TrainingEventCD = _1.TrainingEventCD;
		fengShenTrainingInfo.TrainingSkillIds.AddRange(_1.TrainingBufIds);
		fengShenTrainingInfo.UsedTrainingSkillId = _1.UsedTrainingBufId;
		foreach (ProFengShenTrainingBufInfo eventBuf in _1.EventBufs)
		{
			fengShenTrainingInfo.EventEffectGroups.Add(_0024BZb(eventBuf));
		}
		return fengShenTrainingInfo;
	}

	public static ProFengShenTrainingInfo _0024xzb(FengShenTrainingInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProFengShenTrainingInfo proFengShenTrainingInfo = new ProFengShenTrainingInfo();
		foreach (KeyValuePair<FengShenTrainingPropertyType, int> property in _1.Properties)
		{
			proFengShenTrainingInfo.Properties.Add((int)property.Key, property.Value);
		}
		foreach (KeyValuePair<FengShenTrainingPropertyType, int> item in _1.PropertiesDailyBase)
		{
			proFengShenTrainingInfo.PropertiesDailyBase.Add((int)item.Key, item.Value);
		}
		foreach (FengShenTrainingInstructionInfo instructionInfo in _1.InstructionInfos)
		{
			proFengShenTrainingInfo.InstructionInfos.Add(_0024aZb(instructionInfo));
		}
		foreach (FengShenTrainingExecInstructionInfo execInstructionInfo in _1.ExecInstructionInfos)
		{
			proFengShenTrainingInfo.ExecInstructionInfos.Add(_0024bZb(execInstructionInfo));
		}
		proFengShenTrainingInfo.TrainingEventCD = _1.TrainingEventCD;
		proFengShenTrainingInfo.TrainingBufIds.AddRange(_1.TrainingSkillIds);
		proFengShenTrainingInfo.UsedTrainingBufId = _1.UsedTrainingSkillId;
		foreach (FengShenEffectGroupInfo eventEffectGroup in _1.EventEffectGroups)
		{
			proFengShenTrainingInfo.EventBufs.Add(_0024cZb(eventEffectGroup));
		}
		return proFengShenTrainingInfo;
	}

	public static FengShenActorInfo _0024Xzb(ProFengShenActorInfo _1)
	{
		FengShenActorInfo fengShenActorInfo = new FengShenActorInfo();
		fengShenActorInfo.CharId = _1.CharId;
		foreach (int skill in _1.Skills)
		{
			fengShenActorInfo.Skills.Add(skill);
		}
		foreach (int passiveSkill in _1.PassiveSkills)
		{
			fengShenActorInfo.PassiveSkills.Add(passiveSkill);
		}
		return fengShenActorInfo;
	}

	public static ProFengShenActorInfo _0024yzb(FengShenActorInfo _1)
	{
		ProFengShenActorInfo proFengShenActorInfo = new ProFengShenActorInfo();
		proFengShenActorInfo.CharId = _1.CharId;
		foreach (int skill in _1.Skills)
		{
			proFengShenActorInfo.Skills.Add(skill);
		}
		foreach (int passiveSkill in _1.PassiveSkills)
		{
			proFengShenActorInfo.PassiveSkills.Add(passiveSkill);
		}
		return proFengShenActorInfo;
	}

	public static IEnumerable<FengShenDailyExtraAddGoldEffectInfo> _0024Yzb(List<ProFengShenDailyExtraAddGoldEffectInfo> _1)
	{
		foreach (ProFengShenDailyExtraAddGoldEffectInfo item in _1)
		{
			FengShenDailyExtraAddGoldEffectInfo fengShenDailyExtraAddGoldEffectInfo = new FengShenDailyExtraAddGoldEffectInfo();
			fengShenDailyExtraAddGoldEffectInfo.Value = item.Value;
			fengShenDailyExtraAddGoldEffectInfo.LeftTime = item.LeftTime;
			yield return fengShenDailyExtraAddGoldEffectInfo;
		}
	}

	public static IEnumerable<ProFengShenDailyExtraAddGoldEffectInfo> _0024zzb(List<FengShenDailyExtraAddGoldEffectInfo> _1)
	{
		foreach (FengShenDailyExtraAddGoldEffectInfo item in _1)
		{
			ProFengShenDailyExtraAddGoldEffectInfo proFengShenDailyExtraAddGoldEffectInfo = new ProFengShenDailyExtraAddGoldEffectInfo();
			proFengShenDailyExtraAddGoldEffectInfo.Value = item.Value;
			proFengShenDailyExtraAddGoldEffectInfo.LeftTime = item.LeftTime;
			yield return proFengShenDailyExtraAddGoldEffectInfo;
		}
	}

	public static FengShenTrainingInstructionInfo _0024Zzb(ProFengShenTrainingInstructionInfo _1)
	{
		return new FengShenTrainingInstructionInfo
		{
			Id = _1.Id,
			LifeTime = _1.LifeTime
		};
	}

	public static ProFengShenTrainingInstructionInfo _0024aZb(FengShenTrainingInstructionInfo _1)
	{
		return new ProFengShenTrainingInstructionInfo
		{
			Id = _1.Id,
			LifeTime = _1.LifeTime
		};
	}

	public static FengShenTrainingExecInstructionInfo _0024AZb(ProFengShenTrainingExecInstructionInfo _1)
	{
		return new FengShenTrainingExecInstructionInfo
		{
			Id = _1.Id,
			Index = _1.Index,
			IsTrainingEvent = _1.IsTrainingEvent
		};
	}

	public static ProFengShenTrainingExecInstructionInfo _0024bZb(FengShenTrainingExecInstructionInfo _1)
	{
		return new ProFengShenTrainingExecInstructionInfo
		{
			Id = _1.Id,
			Index = _1.Index,
			IsTrainingEvent = _1.IsTrainingEvent
		};
	}

	public static FengShenEffectGroupInfo _0024BZb(ProFengShenTrainingBufInfo _1)
	{
		return new FengShenEffectGroupInfo
		{
			GroupId = _1.Id,
			LifeTime = _1.LifeTime
		};
	}

	public static ProFengShenTrainingBufInfo _0024cZb(FengShenEffectGroupInfo _1)
	{
		return new ProFengShenTrainingBufInfo
		{
			Id = _1.GroupId,
			LifeTime = _1.LifeTime
		};
	}

	public static FengShenMapEventInfo _0024CZb(ProFengShenMapEventInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new FengShenMapEventInfo
		{
			Id = _1.Id,
			Location = _1.Location,
			IsFinished = _1.IsFinished
		};
	}

	public static ProFengShenMapEventInfo _0024dZb(FengShenMapEventInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProFengShenMapEventInfo
		{
			Id = _1.Id,
			Location = _1.Location,
			IsFinished = _1.IsFinished
		};
	}

	public static IEnumerable<FengShenMapEventInfo> _0024DZb(IEnumerable<ProFengShenMapEventInfo> _1)
	{
		return _1?.Select((ProFengShenMapEventInfo proFengShenMapEventInfo) => (proFengShenMapEventInfo == null) ? null : new FengShenMapEventInfo
		{
			Id = proFengShenMapEventInfo.Id,
			Location = proFengShenMapEventInfo.Location,
			IsFinished = proFengShenMapEventInfo.IsFinished
		});
	}

	public static IEnumerable<ProFengShenMapEventInfo> _0024eZb(IEnumerable<FengShenMapEventInfo> _1)
	{
		return _1?.Select((FengShenMapEventInfo fengShenMapEventInfo) => (fengShenMapEventInfo == null) ? null : new ProFengShenMapEventInfo
		{
			Id = fengShenMapEventInfo.Id,
			Location = fengShenMapEventInfo.Location,
			IsFinished = fengShenMapEventInfo.IsFinished
		});
	}

	public static ProFixedStoreInfo _0024EZb(FixedStore _1)
	{
		ProFixedStoreInfo proFixedStoreInfo = new ProFixedStoreInfo();
		proFixedStoreInfo.StoreId = _1._0024hib();
		foreach (FixedStoreItem item in _1._0024Hib())
		{
			proFixedStoreInfo.FixedStoreItems.Add(_0024FZb(item));
		}
		return proFixedStoreInfo;
	}

	public static FixedStore _0024fZb(ProFixedStoreInfo _1)
	{
		FixedStore fixedStore = new FixedStore(_1.StoreId);
		foreach (ProFixedStoreItemInfo fixedStoreItem2 in _1.FixedStoreItems)
		{
			FixedStoreItem fixedStoreItem = _0024gZb(fixedStoreItem2);
			if (fixedStoreItem != null)
			{
				fixedStore._0024Gib(fixedStoreItem);
			}
		}
		return fixedStore;
	}

	public static ProFixedStoreItemInfo _0024FZb(FixedStoreItem _1)
	{
		return new ProFixedStoreItemInfo
		{
			StoreItemId = _1._0024JHb(),
			NextRefreshTime = _1._0024VHb().Ticks,
			SellNum = _1._0024rHb()
		};
	}

	public static FixedStoreItem _0024gZb(ProFixedStoreItemInfo _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataFixedStoreItemInfo(_1.StoreItemId) != null)
		{
			return new FixedStoreItem(_1.StoreItemId, _1.SellNum, new DateTime(_1.NextRefreshTime));
		}
		return null;
	}

	public static ProUserSocialRelationInfo _0024GZb(UserSocialRelationInfo _1)
	{
		ProUserSocialRelationInfo proUserSocialRelationInfo = new ProUserSocialRelationInfo();
		proUserSocialRelationInfo.Flag = (int)_1.Flag;
		foreach (UserSummary friend in _1.Friends)
		{
			proUserSocialRelationInfo.Friends.Add(_0024IZb(friend));
		}
		foreach (UserSummary block in _1.Blocks)
		{
			proUserSocialRelationInfo.Blacklist.Add(_0024IZb(block));
		}
		foreach (UserSummary invited in _1.Inviteds)
		{
			proUserSocialRelationInfo.Invited.Add(_0024IZb(invited));
		}
		return proUserSocialRelationInfo;
	}

	public static UserSocialRelationInfo _0024hZb(ProUserSocialRelationInfo _1)
	{
		UserSocialRelationInfo userSocialRelationInfo = new UserSocialRelationInfo();
		userSocialRelationInfo.Flag = (FriendSocialRelationFlag)_1.Flag;
		foreach (ProUserSummary friend in _1.Friends)
		{
			userSocialRelationInfo.Friends.Add(_0024jZb(friend));
		}
		foreach (ProUserSummary item in _1.Blacklist)
		{
			userSocialRelationInfo.Blocks.Add(_0024jZb(item));
		}
		foreach (ProUserSummary item2 in _1.Invited)
		{
			userSocialRelationInfo.Inviteds.Add(_0024jZb(item2));
		}
		return userSocialRelationInfo;
	}

	public static ProRawUserSocialRelationInfo _0024HZb(RawUserSocialRelationInfo _1)
	{
		ProRawUserSocialRelationInfo proRawUserSocialRelationInfo = new ProRawUserSocialRelationInfo();
		proRawUserSocialRelationInfo.Flag = (int)_1.Flag;
		foreach (string friend in _1.Friends)
		{
			proRawUserSocialRelationInfo.Friends.Add(friend);
		}
		foreach (string block in _1.Blocks)
		{
			proRawUserSocialRelationInfo.Blacklist.Add(block);
		}
		foreach (string invited in _1.Inviteds)
		{
			proRawUserSocialRelationInfo.Invited.Add(invited);
		}
		return proRawUserSocialRelationInfo;
	}

	public static RawUserSocialRelationInfo _0024iZb(ProRawUserSocialRelationInfo _1)
	{
		RawUserSocialRelationInfo rawUserSocialRelationInfo = new RawUserSocialRelationInfo();
		rawUserSocialRelationInfo.Flag = (FriendSocialRelationFlag)_1.Flag;
		foreach (string friend in _1.Friends)
		{
			rawUserSocialRelationInfo.Friends.Add(friend);
		}
		foreach (string item in _1.Blacklist)
		{
			rawUserSocialRelationInfo.Blocks.Add(item);
		}
		foreach (string item2 in _1.Invited)
		{
			rawUserSocialRelationInfo.Inviteds.Add(item2);
		}
		return rawUserSocialRelationInfo;
	}

	public static ProUserSummary _0024IZb(UserSummary _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProUserSummary proUserSummary = new ProUserSummary
		{
			UserId = _1.UserId,
			HeadIcon = _1.HeadIcon,
			Level = _1.Level,
			LogoutTime = _1.LogoutTime.Ticks,
			Name = _1.Name,
			Online = _1.Online,
			ChampionCharId = _1.ChampionCharId,
			AllCharBattlePower = _1.AllCharBattlePower,
			CurrChannelId = _1.CurrChannelId,
			GuildName = _1.GuildName,
			PeakArenaPlayOffRank = _1.PeakArenaPlayOffRank,
			EquipTitleId = _1.EquipTitleId,
			SBSectPlaqueStyleId = _1.SBSectPlaqueStyleId,
			BattleShowIcon = _1.BattleShowIcon
		};
		proUserSummary.PeakArenaFlag.AddRange(_1.PeakArenaFlag.Bits);
		foreach (KeyValuePair<CharacterShowSwitchType, bool> item in _1.CharacterShowSwitchState)
		{
			proUserSummary.CharacterShowSwitchStates.Add(new ProInt2BoolPair
			{
				Key = (int)item.Key,
				Value = item.Value
			});
		}
		return proUserSummary;
	}

	public static UserSummary _0024jZb(ProUserSummary _1)
	{
		if (_1 == null)
		{
			return null;
		}
		UserSummary userSummary = new UserSummary
		{
			UserId = _1.UserId,
			HeadIcon = _1.HeadIcon,
			Level = _1.Level,
			LogoutTime = new DateTime(_1.LogoutTime),
			Name = _1.Name,
			Online = _1.Online,
			ChampionCharId = _1.ChampionCharId,
			AllCharBattlePower = _1.AllCharBattlePower,
			CurrChannelId = _1.CurrChannelId,
			GuildName = _1.GuildName,
			PeakArenaPlayOffRank = _1.PeakArenaPlayOffRank,
			EquipTitleId = _1.EquipTitleId,
			SBSectPlaqueStyleId = _1.SBSectPlaqueStyleId,
			BattleShowIcon = _1.BattleShowIcon
		};
		userSummary.PeakArenaFlag.Bits.AddRange(_1.PeakArenaFlag);
		foreach (ProInt2BoolPair characterShowSwitchState in _1.CharacterShowSwitchStates)
		{
			userSummary.CharacterShowSwitchState.set_Item((CharacterShowSwitchType)characterShowSwitchState.Key, characterShowSwitchState.Value);
		}
		return userSummary;
	}

	public static ProTeamSummary _0024JZb(TeamSummary _1)
	{
		return new ProTeamSummary
		{
			Summary = _0024IZb(_1.Sumamry),
			ShowCharId = _1.ShowCharId,
			WeaponId = _1.WeaponId,
			WeaponGrade = _1.WeaponGrade,
			HaveSecretsBuff = _1.HaveSecretsBuff
		};
	}

	public static TeamSummary _0024kZb(ProTeamSummary _1)
	{
		return new TeamSummary
		{
			Sumamry = _0024jZb(_1.Summary),
			ShowCharId = _1.ShowCharId,
			WeaponId = _1.WeaponId,
			WeaponGrade = _1.WeaponGrade,
			HaveSecretsBuff = _1.HaveSecretsBuff
		};
	}

	public static ProBusinessCardInfoSet _0024KZb(BusinessCardInfoSet _1)
	{
		ProBusinessCardInfoSet proBusinessCardInfoSet = new ProBusinessCardInfoSet();
		proBusinessCardInfoSet.Desc = _1.Desc;
		foreach (KeyValuePair<BusinessCardDisPlayCharacterSite, int> item in _1.DisplayCharacterIdDic)
		{
			proBusinessCardInfoSet.Site2DisplayCharacterMap.Add((int)item.Key, item.Value);
		}
		return proBusinessCardInfoSet;
	}

	public static BusinessCardInfoSet _0024lZb(ProBusinessCardInfoSet _1)
	{
		BusinessCardInfoSet businessCardInfoSet = new BusinessCardInfoSet();
		businessCardInfoSet.Desc = _1.Desc;
		foreach (KeyValuePair<int, int> item in _1.Site2DisplayCharacterMap)
		{
			businessCardInfoSet.DisplayCharacterIdDic.Add((BusinessCardDisPlayCharacterSite)item.Key, item.Value);
		}
		return businessCardInfoSet;
	}

	public static ProPlayerDetailInfo _0024LZb(PlayerBusinessCardInfo _1)
	{
		ProPlayerDetailInfo proPlayerDetailInfo = new ProPlayerDetailInfo
		{
			BattlePower = _1.BattlePower,
			CardInfoSet = _0024KZb(_1.CardInfoSet),
			RiftStars = _1.RiftStars,
			RiftAchievementCount = _1.RiftAchievementCount,
			MissionAchievementCount = _1.MissionAchievementCount
		};
		foreach (CharSimplestInfo character in _1.Characters)
		{
			proPlayerDetailInfo.Characters.Add(_0024JXb(character));
		}
		foreach (KeyValuePair<BusinessCardDisPlayCharacterSite, CharSimplestInfo> item in _1.DisplayCharacterDic)
		{
			proPlayerDetailInfo.Site2DisplayCharacterMap.Add((int)item.Key, _0024JXb(item.Value));
		}
		foreach (PeakArenaInfo peakArenaInfo in _1.PeakArenaInfos)
		{
			proPlayerDetailInfo.PeakArenaInfos.Add(_0024mZb(peakArenaInfo));
		}
		proPlayerDetailInfo.SelectedPeakArenaIndex = _1.SelectedPeakArenaIndex;
		foreach (KeyValuePair<int, DateTime> equipBadge in _1.EquipBadges)
		{
			proPlayerDetailInfo.EquipBadgeIds.Add(equipBadge.Key);
			proPlayerDetailInfo.EquipBadgeGainTime.Add(equipBadge.Value.Ticks);
		}
		foreach (KeyValuePair<Rarity, int> item2 in _1.UnlockTrophiesRarityAndCount)
		{
			proPlayerDetailInfo.PrizeTypeAndCount.Add((int)item2.Key, item2.Value);
		}
		proPlayerDetailInfo.UnlockBadgeCount = _1.UnlockBadgeCount;
		return proPlayerDetailInfo;
	}

	public static ProPeakArenaInfo _0024mZb(PeakArenaInfo _1)
	{
		return new ProPeakArenaInfo
		{
			SeasonId = _1.SeasonId,
			Grade = _1.Grade,
			Score = _1.Score,
			Wins = _1.Wins,
			PlayOffRank = _1.PlayOffRank
		};
	}

	public static PeakArenaInfo _0024MZb(ProPeakArenaInfo _1)
	{
		return new PeakArenaInfo
		{
			SeasonId = _1.SeasonId,
			Grade = _1.Grade,
			Score = _1.Score,
			Wins = _1.Wins,
			PlayOffRank = _1.PlayOffRank
		};
	}

	public static PlayerBusinessCardInfo _0024nZb(ProPlayerDetailInfo _1)
	{
		PlayerBusinessCardInfo playerBusinessCardInfo = new PlayerBusinessCardInfo
		{
			BattlePower = _1.BattlePower,
			CardInfoSet = _0024lZb(_1.CardInfoSet),
			RiftStars = _1.RiftStars,
			RiftAchievementCount = _1.RiftAchievementCount,
			MissionAchievementCount = _1.MissionAchievementCount
		};
		foreach (ProCharSimplestInfo character in _1.Characters)
		{
			playerBusinessCardInfo.Characters.Add(_0024jXb(character));
		}
		foreach (KeyValuePair<int, ProCharSimplestInfo> item in _1.Site2DisplayCharacterMap)
		{
			playerBusinessCardInfo.DisplayCharacterDic.Add((BusinessCardDisPlayCharacterSite)item.Key, _0024jXb(item.Value));
		}
		foreach (ProPeakArenaInfo peakArenaInfo in _1.PeakArenaInfos)
		{
			playerBusinessCardInfo.PeakArenaInfos.Add(_0024MZb(peakArenaInfo));
		}
		playerBusinessCardInfo.SelectedPeakArenaIndex = _1.SelectedPeakArenaIndex;
		playerBusinessCardInfo.EquipBadges.Clear();
		for (int i = 0; i < Enumerable.Count(_1.EquipBadgeIds) && i < Enumerable.Count(_1.EquipBadgeGainTime); i++)
		{
			playerBusinessCardInfo.EquipBadges.Add(new KeyValuePair<int, DateTime>(_1.EquipBadgeIds.get_Item(i), new DateTime(_1.EquipBadgeGainTime.get_Item(i))));
		}
		playerBusinessCardInfo.UnlockTrophiesRarityAndCount = _1.PrizeTypeAndCount.ToDictionary((KeyValuePair<int, int> keyValuePair) => (Rarity)keyValuePair.Key, (KeyValuePair<int, int> keyValuePair) => keyValuePair.Value);
		playerBusinessCardInfo.UnlockBadgeCount = _1.UnlockBadgeCount;
		return playerBusinessCardInfo;
	}

	public static ProBusinessCard _0024NZb(BusinessCard _1)
	{
		return new ProBusinessCard
		{
			Summary = _0024IZb(_1.Summary),
			DetailInfo = _0024LZb(_1.CardInfo)
		};
	}

	public static BusinessCard _0024oZb(ProBusinessCard _1)
	{
		return new BusinessCard
		{
			Summary = _0024jZb(_1.Summary),
			CardInfo = _0024nZb(_1.DetailInfo)
		};
	}

	public static ProCoupletsInfo _0024OZb(CoupletsInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProCoupletsInfo proCoupletsInfo = new ProCoupletsInfo();
		proCoupletsInfo.CoupletsId = _1.m_coupletsId;
		proCoupletsInfo.IsReceiveReward = _1.m_isReceiveReward;
		foreach (KeyValuePair<CoupletsScrollType, List<int>> item in _1.m_scrollType2FillWordIndexsDic)
		{
			ProInt32List proInt32List = new ProInt32List();
			proInt32List.Values.AddRange(item.Value);
			proCoupletsInfo.ScrollType2FillWordIndexsMap.set_Item((int)item.Key, proInt32List);
		}
		return proCoupletsInfo;
	}

	public static CoupletsInfo _0024pZb(ProCoupletsInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		CoupletsInfo coupletsInfo = new CoupletsInfo();
		coupletsInfo.m_coupletsId = _1.CoupletsId;
		coupletsInfo.m_isReceiveReward = _1.IsReceiveReward;
		foreach (KeyValuePair<int, ProInt32List> item in _1.ScrollType2FillWordIndexsMap)
		{
			coupletsInfo.m_scrollType2FillWordIndexsDic.get_Item((CoupletsScrollType)item.Key).AddRange(item.Value.Values);
		}
		return coupletsInfo;
	}

	public static ProReceiveWordInfo _0024PZb(ReceiveWordInfo _1)
	{
		return new ProReceiveWordInfo
		{
			ReceiveWordSource = (int)_1.m_source,
			FriendUserId = _1.m_friendUserId,
			WordId = _1.m_wordId
		};
	}

	public static ReceiveWordInfo _0024qZb(ProReceiveWordInfo _1)
	{
		return new ReceiveWordInfo
		{
			m_wordId = _1.WordId,
			m_source = (ReceiveWordSource)_1.ReceiveWordSource,
			m_friendUserId = _1.FriendUserId
		};
	}

	public static ProAskWordInfo _0024QZb(AskWordInfo _1)
	{
		ProAskWordInfo proAskWordInfo = new ProAskWordInfo();
		proAskWordInfo.PlayerUserId = _1.m_playerUserId;
		proAskWordInfo.AskWordId = _1.m_askWordId;
		if (_1.m_userSummary != null)
		{
			proAskWordInfo.UserSummary = _0024IZb(_1.m_userSummary);
		}
		return proAskWordInfo;
	}

	public static AskWordInfo _0024rZb(ProAskWordInfo _1)
	{
		AskWordInfo askWordInfo = new AskWordInfo();
		askWordInfo.m_playerUserId = _1.PlayerUserId;
		askWordInfo.m_askWordId = _1.AskWordId;
		if (_1.UserSummary != null)
		{
			askWordInfo.m_userSummary = _0024jZb(_1.UserSummary);
		}
		return askWordInfo;
	}

	public static ProWordsAuspiciousInfo _0024RZb(WordsAuspiciousInfo _1)
	{
		ProWordsAuspiciousInfo proWordsAuspiciousInfo = new ProWordsAuspiciousInfo();
		foreach (KeyValuePair<int, int> item in _1.m_wordId2CountDic)
		{
			proWordsAuspiciousInfo.WordId2CountMap.Add(item.Key, item.Value);
		}
		proWordsAuspiciousInfo.ActivityId = _1.m_activityId;
		proWordsAuspiciousInfo.Friend4PlayerGiveWordList.AddRange(_1.m_friend4PlayerGiveWordList);
		proWordsAuspiciousInfo.ProcessingCoupletsInfo = _0024OZb(_1.m_processingCoupletsInfo);
		proWordsAuspiciousInfo.CompletedCoupletsList.AddRange(_1.m_completedCoupletsList);
		proWordsAuspiciousInfo.WordConfirmCount = _1.m_wordConfirmCount;
		proWordsAuspiciousInfo.ReceiveWordFromSystemList.AddRange(_1.m_receiveWordFromSystemList);
		return proWordsAuspiciousInfo;
	}

	public static WordsAuspiciousInfo _0024sZb(ProWordsAuspiciousInfo _1)
	{
		WordsAuspiciousInfo wordsAuspiciousInfo = new WordsAuspiciousInfo();
		if (_1.WordId2CountMap != null)
		{
			foreach (KeyValuePair<int, int> item in _1.WordId2CountMap)
			{
				wordsAuspiciousInfo.m_wordId2CountDic.set_Item(item.Key, item.Value);
			}
		}
		wordsAuspiciousInfo.m_activityId = _1.ActivityId;
		wordsAuspiciousInfo.m_processingCoupletsInfo = _0024pZb(_1.ProcessingCoupletsInfo);
		wordsAuspiciousInfo.m_completedCoupletsList.AddRange(_1.CompletedCoupletsList);
		wordsAuspiciousInfo.m_friend4PlayerGiveWordList.AddRange(_1.Friend4PlayerGiveWordList);
		wordsAuspiciousInfo.m_wordConfirmCount = _1.WordConfirmCount;
		wordsAuspiciousInfo.m_receiveWordFromSystemList.AddRange(_1.ReceiveWordFromSystemList);
		return wordsAuspiciousInfo;
	}

	public static ProFriendAidCharSimpleInfo _0024SZb(FriendAidCharSimpleInfo _1)
	{
		return new ProFriendAidCharSimpleInfo
		{
			UserId = _1.UserId,
			UserName = _1.UserName,
			IsFriend = _1.IsFriend,
			LogoutTime = _1.LogoutTime.Ticks,
			Online = _1.Online,
			CharSimpleInfo = _0024IXb(_1.CharSimpleInfo),
			EquipTitleId = _1.EquipTitleId
		};
	}

	public static FriendAidCharSimpleInfo _0024tZb(ProFriendAidCharSimpleInfo _1)
	{
		FriendAidCharSimpleInfo friendAidCharSimpleInfo = new FriendAidCharSimpleInfo
		{
			UserId = _1.UserId,
			UserName = _1.UserName,
			IsFriend = _1.IsFriend,
			LogoutTime = new DateTime(_1.LogoutTime),
			Online = _1.Online,
			CharSimpleInfo = _0024iXb(_1.CharSimpleInfo),
			EquipTitleId = _1.EquipTitleId
		};
		if (friendAidCharSimpleInfo.CharSimpleInfo != null)
		{
			friendAidCharSimpleInfo.CharId = friendAidCharSimpleInfo.CharSimpleInfo.CharId;
			friendAidCharSimpleInfo.BattlePower = friendAidCharSimpleInfo.CharSimpleInfo.BattlePower;
		}
		return friendAidCharSimpleInfo;
	}

	public static ProFundInfo _0024TZb(FundInfo _1)
	{
		ProFundInfo proFundInfo = new ProFundInfo();
		proFundInfo.Id = _1.Id;
		proFundInfo.IsActive = _1.IsActive;
		proFundInfo.SignDayCount = _1.SignDayCount;
		foreach (int alreadyGotRewardId in _1.AlreadyGotRewardIds)
		{
			proFundInfo.AlreadyGotRewardIds.Add(alreadyGotRewardId);
		}
		return proFundInfo;
	}

	public static FundInfo _0024uZb(ProFundInfo _1)
	{
		FundInfo fundInfo = new FundInfo();
		fundInfo.Id = _1.Id;
		fundInfo.IsActive = _1.IsActive;
		fundInfo.SignDayCount = _1.SignDayCount;
		foreach (int alreadyGotRewardId in _1.AlreadyGotRewardIds)
		{
			fundInfo.AlreadyGotRewardIds.Add(alreadyGotRewardId);
		}
		return fundInfo;
	}

	public static ProGDTribulationEntryInfo _0024UZb(GDTribulationEntryInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProGDTribulationEntryInfo proGDTribulationEntryInfo = new ProGDTribulationEntryInfo();
		proGDTribulationEntryInfo.Id = _1.Id;
		proGDTribulationEntryInfo.ResidentConverted = _1.ResidentConverted;
		foreach (KeyValuePair<int, GDTribulationLevelInfo> levelInfo in _1.LevelInfos)
		{
			ProGDTribulationLevelInfo proGDTribulationLevelInfo = _0024VZb(levelInfo.Value);
			if (proGDTribulationLevelInfo != null)
			{
				proGDTribulationEntryInfo.LevelInfos.Add(proGDTribulationLevelInfo);
			}
		}
		proGDTribulationEntryInfo.BossBattleTotleScoreMax = _1.BossBattleTotalScoreMax;
		proGDTribulationEntryInfo.BossBattleGetCreditStage = _1.BossBattleGetCreditStage;
		foreach (KeyValuePair<int, GDTribulationSPCharInfo> sPCharInfo in _1.SPCharInfos)
		{
			ProGDTribulationSPCharInfo proGDTribulationSPCharInfo = _0024WZb(sPCharInfo.Value);
			if (proGDTribulationSPCharInfo != null)
			{
				proGDTribulationEntryInfo.SPCharInfos.Add(proGDTribulationSPCharInfo);
			}
		}
		proGDTribulationEntryInfo.UnlockFaBaoSlotIds.AddRange(_1.UnlockFaBaoSlotIds);
		proGDTribulationEntryInfo.FaBaoPointTotal = _1.FaBaoPointTotal;
		proGDTribulationEntryInfo.FaBaoPointUsed = _1.FaBaoPointUsed;
		proGDTribulationEntryInfo.StartTime = _1.StartTime.Ticks;
		proGDTribulationEntryInfo.FaBaoPointLastFreshTime = _1.FaBaoPointLastFreshTime.Ticks;
		proGDTribulationEntryInfo.FaBaoPointGiveTimes = _1.FaBaoPointGiveTimes;
		proGDTribulationEntryInfo.FaBaoLevel = _1.FaBaoLevel;
		proGDTribulationEntryInfo.LeaderCharId = _1.LeaderCharId;
		foreach (KeyValuePair<int, int> strengthLevelInfo in _1.StrengthLevelInfos)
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

	public static GDTribulationEntryInfo _0024vZb(ProGDTribulationEntryInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = new GDTribulationEntryInfo(_1.Id);
		gDTribulationEntryInfo.ResidentConverted = _1.ResidentConverted;
		foreach (ProGDTribulationLevelInfo levelInfo in _1.LevelInfos)
		{
			GDTribulationLevelInfo gDTribulationLevelInfo = _0024wZb(levelInfo);
			if (gDTribulationLevelInfo != null)
			{
				gDTribulationEntryInfo.LevelInfos.set_Item(gDTribulationLevelInfo.LevelID, gDTribulationLevelInfo);
			}
		}
		gDTribulationEntryInfo.BossBattleTotalScoreMax = _1.BossBattleTotleScoreMax;
		gDTribulationEntryInfo.BossBattleGetCreditStage = _1.BossBattleGetCreditStage;
		foreach (ProGDTribulationSPCharInfo sPCharInfo in _1.SPCharInfos)
		{
			GDTribulationSPCharInfo gDTribulationSPCharInfo = _0024xZb(sPCharInfo);
			if (gDTribulationSPCharInfo != null)
			{
				gDTribulationEntryInfo.SPCharInfos.set_Item(gDTribulationSPCharInfo.CharId, gDTribulationSPCharInfo);
			}
		}
		gDTribulationEntryInfo.UnlockFaBaoSlotIds.AddRange(_1.UnlockFaBaoSlotIds);
		gDTribulationEntryInfo.FaBaoPointTotal = _1.FaBaoPointTotal;
		gDTribulationEntryInfo.FaBaoPointUsed = _1.FaBaoPointUsed;
		gDTribulationEntryInfo.StartTime = new DateTime(_1.StartTime);
		gDTribulationEntryInfo.FaBaoPointLastFreshTime = new DateTime(_1.FaBaoPointLastFreshTime);
		gDTribulationEntryInfo.FaBaoPointGiveTimes = _1.FaBaoPointGiveTimes;
		gDTribulationEntryInfo.FaBaoLevel = _1.FaBaoLevel;
		gDTribulationEntryInfo.LeaderCharId = _1.LeaderCharId;
		foreach (ProDictionary strengthLevelInfo in _1.StrengthLevelInfos)
		{
			gDTribulationEntryInfo.StrengthLevelInfos.set_Item(strengthLevelInfo.Key, strengthLevelInfo.Value);
		}
		return gDTribulationEntryInfo;
	}

	public static ProGDTribulationLevelInfo _0024VZb(GDTribulationLevelInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProGDTribulationLevelInfo proGDTribulationLevelInfo = new ProGDTribulationLevelInfo();
		proGDTribulationLevelInfo.LevelID = _1.LevelID;
		proGDTribulationLevelInfo.FirstPass = _1.FirstPass;
		foreach (KeyValuePair<int, bool> limitTreasureInfo in _1.LimitTreasureInfos)
		{
			ProInt2BoolPair proInt2BoolPair = new ProInt2BoolPair();
			proInt2BoolPair.Key = limitTreasureInfo.Key;
			proInt2BoolPair.Value = limitTreasureInfo.Value;
			proGDTribulationLevelInfo.LimitTreasureInfos.Add(proInt2BoolPair);
		}
		foreach (GDTribulationBattleRecordInfo battleRecordInfo in _1.BattleRecordInfos)
		{
			ProGDTribulationBattleRecordInfo proGDTribulationBattleRecordInfo = _0024XZb(battleRecordInfo);
			if (proGDTribulationBattleRecordInfo != null)
			{
				proGDTribulationLevelInfo.BattleRecordInfos.Add(proGDTribulationBattleRecordInfo);
			}
		}
		return proGDTribulationLevelInfo;
	}

	public static GDTribulationLevelInfo _0024wZb(ProGDTribulationLevelInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		GDTribulationLevelInfo gDTribulationLevelInfo = new GDTribulationLevelInfo(_1.LevelID);
		gDTribulationLevelInfo.FirstPass = _1.FirstPass;
		foreach (ProInt2BoolPair limitTreasureInfo in _1.LimitTreasureInfos)
		{
			gDTribulationLevelInfo.LimitTreasureInfos.set_Item(limitTreasureInfo.Key, limitTreasureInfo.Value);
		}
		foreach (ProGDTribulationBattleRecordInfo battleRecordInfo in _1.BattleRecordInfos)
		{
			GDTribulationBattleRecordInfo gDTribulationBattleRecordInfo = _0024yZb(battleRecordInfo);
			if (gDTribulationBattleRecordInfo != null)
			{
				gDTribulationLevelInfo.BattleRecordInfos.Add(gDTribulationBattleRecordInfo);
			}
		}
		return gDTribulationLevelInfo;
	}

	public static ProGDTribulationSPCharInfo _0024WZb(GDTribulationSPCharInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProGDTribulationSPCharInfo proGDTribulationSPCharInfo = new ProGDTribulationSPCharInfo();
		proGDTribulationSPCharInfo.CharId = _1.CharId;
		proGDTribulationSPCharInfo.UpInnerCosts = _1.UpInnerCosts;
		proGDTribulationSPCharInfo.Study3CActiveSkillIds.AddRange(_1.Study3CActiveSkillIds);
		proGDTribulationSPCharInfo.Study3CPassiveSkillIds.AddRange(_1.Study3CPassiveSkillIds);
		proGDTribulationSPCharInfo.TreasureIdEquiped = _1.TreasureIdEquiped;
		return proGDTribulationSPCharInfo;
	}

	public static GDTribulationSPCharInfo _0024xZb(ProGDTribulationSPCharInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		GDTribulationSPCharInfo gDTribulationSPCharInfo = new GDTribulationSPCharInfo(_1.CharId);
		gDTribulationSPCharInfo.UpInnerCosts = _1.UpInnerCosts;
		gDTribulationSPCharInfo.Study3CActiveSkillIds.AddRange(_1.Study3CActiveSkillIds);
		gDTribulationSPCharInfo.Study3CPassiveSkillIds.AddRange(_1.Study3CPassiveSkillIds);
		gDTribulationSPCharInfo.TreasureIdEquiped = _1.TreasureIdEquiped;
		return gDTribulationSPCharInfo;
	}

	public static ProGDTribulationBattleRecordInfo _0024XZb(GDTribulationBattleRecordInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProGDTribulationBattleRecordInfo proGDTribulationBattleRecordInfo = new ProGDTribulationBattleRecordInfo();
		foreach (CharSimpleInfo charInfo in _1.CharInfos)
		{
			ProCharSimpleInfo proCharSimpleInfo = _0024IXb(charInfo);
			if (proCharSimpleInfo != null)
			{
				proGDTribulationBattleRecordInfo.CharInfos.Add(proCharSimpleInfo);
			}
		}
		foreach (PlayerTeamBattleFormationInfo.ReInforceItem reInforceSkill in _1.ReInforceSkills)
		{
			ProPlayerTeamBattleFormationReInforceItem proPlayerTeamBattleFormationReInforceItem = _0024nwb(reInforceSkill);
			if (proPlayerTeamBattleFormationReInforceItem != null)
			{
				proGDTribulationBattleRecordInfo.ReInforceSkills.Add(proPlayerTeamBattleFormationReInforceItem);
			}
		}
		proGDTribulationBattleRecordInfo.Difficulty = _1.Difficulty;
		foreach (KeyValuePair<int, int> sPCharId in _1.SPCharIds)
		{
			ProDictionary proDictionary = new ProDictionary();
			proDictionary.Key = sPCharId.Key;
			proDictionary.Value = sPCharId.Value;
			proGDTribulationBattleRecordInfo.SPCharIds.Add(proDictionary);
		}
		proGDTribulationBattleRecordInfo.Score = _1.Score;
		proGDTribulationBattleRecordInfo.TurnCount = _1.TurnCount;
		proGDTribulationBattleRecordInfo.DiedCharNum = _1.DiedCharNum;
		return proGDTribulationBattleRecordInfo;
	}

	public static GDTribulationBattleRecordInfo _0024yZb(ProGDTribulationBattleRecordInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		GDTribulationBattleRecordInfo gDTribulationBattleRecordInfo = new GDTribulationBattleRecordInfo();
		foreach (ProCharSimpleInfo charInfo in _1.CharInfos)
		{
			CharSimpleInfo charSimpleInfo = _0024iXb(charInfo);
			if (charSimpleInfo != null)
			{
				gDTribulationBattleRecordInfo.CharInfos.Add(charSimpleInfo);
			}
		}
		foreach (ProPlayerTeamBattleFormationReInforceItem reInforceSkill in _1.ReInforceSkills)
		{
			PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem = _0024Mwb(reInforceSkill);
			if (reInforceItem != null)
			{
				gDTribulationBattleRecordInfo.ReInforceSkills.Add(reInforceItem);
			}
		}
		gDTribulationBattleRecordInfo.Difficulty = _1.Difficulty;
		foreach (ProDictionary sPCharId in _1.SPCharIds)
		{
			gDTribulationBattleRecordInfo.SPCharIds.set_Item(sPCharId.Key, sPCharId.Value);
		}
		gDTribulationBattleRecordInfo.Score = _1.Score;
		gDTribulationBattleRecordInfo.TurnCount = _1.TurnCount;
		gDTribulationBattleRecordInfo.DiedCharNum = _1.DiedCharNum;
		return gDTribulationBattleRecordInfo;
	}

	public static BattleRecordGDTribulationExtraInfo _0024YZb(ProBattleRecordGDTribulationExtraInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new BattleRecordGDTribulationExtraInfo
		{
			m_entryId = _1.EntryId,
			m_levelId = _1.LevelId,
			m_leaderCharId = _1.LeaderCharId
		};
	}

	public static ProBattleRecordGDTribulationExtraInfo _0024zZb(BattleRecordGDTribulationExtraInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProBattleRecordGDTribulationExtraInfo
		{
			EntryId = _1.m_entryId,
			LevelId = _1.m_levelId,
			LeaderCharId = _1.m_leaderCharId
		};
	}

	public static ProGDTribulationBossBattleCompletedInfo _0024ZZb(GDTribulationBossBattleCompletedInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProGDTribulationBossBattleCompletedInfo proGDTribulationBossBattleCompletedInfo = new ProGDTribulationBossBattleCompletedInfo();
		foreach (KeyValuePair<int, List<GDTribulationBattleRecordInfo>> levelRecordInfo in _1.LevelRecordInfos)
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
				ProGDTribulationBattleRecordInfo proGDTribulationBattleRecordInfo = _0024XZb(item);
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

	public static GDTribulationBossBattleCompletedInfo _0024aaB(ProGDTribulationBossBattleCompletedInfo _1, int _1, string _1)
	{
		if (_1 == null)
		{
			return null;
		}
		GDTribulationBossBattleCompletedInfo gDTribulationBossBattleCompletedInfo = new GDTribulationBossBattleCompletedInfo();
		gDTribulationBossBattleCompletedInfo.EntryId = _1;
		gDTribulationBossBattleCompletedInfo.UserId = _1;
		foreach (ProGDTribulationLevelSampleInfo levelRecordInfo in _1.LevelRecordInfos)
		{
			if (levelRecordInfo == null || levelRecordInfo.BattleRecordInfos.Count <= 0)
			{
				continue;
			}
			List<GDTribulationBattleRecordInfo> list = new List<GDTribulationBattleRecordInfo>();
			foreach (ProGDTribulationBattleRecordInfo battleRecordInfo in levelRecordInfo.BattleRecordInfos)
			{
				GDTribulationBattleRecordInfo gDTribulationBattleRecordInfo = _0024yZb(battleRecordInfo);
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

	public static GDTribulationChallengeActInfo _0024AaB(ProGDTribulationChallengeActInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new GDTribulationChallengeActInfo
		{
			RewardGet = _1.RewardGet,
			HisTurnCount = _1.HisTurnCount,
			PassOne = _1.PassOne
		};
	}

	public static ProGDTribulationChallengeActInfo _0024baB(GDTribulationChallengeActInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProGDTribulationChallengeActInfo
		{
			RewardGet = _1.RewardGet,
			HisTurnCount = _1.HisTurnCount,
			PassOne = _1.PassOne
		};
	}

	public static ProGameSessionInitInfo _0024BaB(GameSessionInitInfo _1, bool _1 = false)
	{
		ProGameSessionInitInfo proGameSessionInitInfo = new ProGameSessionInitInfo();
		proGameSessionInitInfo.BattleType = (int)_1.BattleType;
		proGameSessionInitInfo.BattleParams.AddRange(_1.BattleParams);
		proGameSessionInitInfo.BattleSceneId = _1.BattleSceneId;
		proGameSessionInitInfo.BattleRandomSeed = _1.BattleRandomSeed;
		proGameSessionInitInfo.FormationInfos.AddRange(_0024Fwb(_1.Formations));
		proGameSessionInitInfo.ControllerInfos.AddRange(_0024DaB(_1.ControllerInfos, _1));
		proGameSessionInitInfo.PublicBoxPlayerCount = _1.PublicBoxPlayerCount;
		foreach (PlayerEnvironmentInfo playerEnvInfo in _1.PlayerEnvInfos)
		{
			proGameSessionInitInfo.PlayerEnvInfos.Add(_0024wwb(playerEnvInfo));
		}
		proGameSessionInitInfo.TeamType = (int)_1.TeamType;
		proGameSessionInitInfo.TeamId = _1.TeamId;
		if (_1.AttackBattleAssistIds != null && _1.AttackBattleAssistIds.Count > 0)
		{
			proGameSessionInitInfo.AttackBattleAssistIds.AddRange(_1.AttackBattleAssistIds);
		}
		if (_1.DefendBattleAssistIds != null && _1.DefendBattleAssistIds.Count > 0)
		{
			proGameSessionInitInfo.DefendBattleAssistIds.AddRange(_1.DefendBattleAssistIds);
		}
		if (_1.BattleParamExts != null)
		{
			foreach (KeyValuePair<GameInitParamType, int> battleParamExt in _1.BattleParamExts)
			{
				proGameSessionInitInfo.BattleParamExts.set_Item((int)battleParamExt.Key, battleParamExt.Value);
			}
		}
		return proGameSessionInitInfo;
	}

	public static GameSessionInitInfo _0024caB(ProGameSessionInitInfo _1)
	{
		GameSessionInitInfo gameSessionInitInfo = new GameSessionInitInfo();
		gameSessionInitInfo.BattleType = (BattleType)_1.BattleType;
		gameSessionInitInfo.BattleParams.AddRange(_1.BattleParams);
		gameSessionInitInfo.BattleSceneId = _1.BattleSceneId;
		gameSessionInitInfo.BattleRandomSeed = _1.BattleRandomSeed;
		gameSessionInitInfo.Formations = _0024fwb(_1.FormationInfos);
		gameSessionInitInfo.ControllerInfos = _0024eaB(_1.ControllerInfos);
		gameSessionInitInfo.PlayerEnvInfos = new List<PlayerEnvironmentInfo>();
		foreach (ProPlayerEnvironmentInfo playerEnvInfo in _1.PlayerEnvInfos)
		{
			gameSessionInitInfo.PlayerEnvInfos.Add(_0024Wwb(playerEnvInfo));
		}
		gameSessionInitInfo.TeamType = (TeamType)_1.TeamType;
		gameSessionInitInfo.TeamId = _1.TeamId;
		gameSessionInitInfo.PublicBoxPlayerCount = _1.PublicBoxPlayerCount;
		if (_1.AttackBattleAssistIds != null && _1.AttackBattleAssistIds.Count > 0)
		{
			gameSessionInitInfo.AttackBattleAssistIds = new List<int>();
			gameSessionInitInfo.AttackBattleAssistIds.AddRange(_1.AttackBattleAssistIds);
		}
		if (_1.DefendBattleAssistIds != null && _1.DefendBattleAssistIds.Count > 0)
		{
			gameSessionInitInfo.DefendBattleAssistIds = new List<int>();
			gameSessionInitInfo.DefendBattleAssistIds.AddRange(_1.DefendBattleAssistIds);
		}
		foreach (KeyValuePair<int, int> battleParamExt in _1.BattleParamExts)
		{
			gameSessionInitInfo.BattleParamExts.set_Item((GameInitParamType)battleParamExt.Key, battleParamExt.Value);
		}
		return gameSessionInitInfo;
	}

	public static ProGameSessionControllerBasicInfo _0024CaB(GameSessionControllerBasicInfo _1)
	{
		return new ProGameSessionControllerBasicInfo
		{
			ControllerId = (int)_1.ControllerId,
			IsRobot = _1.IsRobot,
			HeadIcon = _1.HeadIcon,
			Level = _1.Level,
			Name = _1.Name,
			UserId = _1.UserId,
			EquipTitleId = _1.EquipTitleId,
			BattleShowIcon = _1.BattleShowIcon
		};
	}

	public static GameSessionControllerBasicInfo _0024daB(ProGameSessionControllerBasicInfo _1)
	{
		return new GameSessionControllerBasicInfo
		{
			ControllerId = (ControllerId)_1.ControllerId,
			IsRobot = _1.IsRobot,
			HeadIcon = _1.HeadIcon,
			Level = _1.Level,
			Name = _1.Name,
			UserId = _1.UserId,
			EquipTitleId = _1.EquipTitleId,
			BattleShowIcon = _1.BattleShowIcon
		};
	}

	public static IEnumerable<ProGameSessionControllerInfo> _0024DaB(IEnumerable<GameSessionControllerInfo> _1, bool _1)
	{
		List<ProGameSessionControllerInfo> list = new List<ProGameSessionControllerInfo>(_1.Count());
		foreach (GameSessionControllerInfo item in _1)
		{
			list.Add(_0024EaB(item, _1));
		}
		return list;
	}

	public static List<GameSessionControllerInfo> _0024eaB(IEnumerable<ProGameSessionControllerInfo> _1)
	{
		List<GameSessionControllerInfo> list = new List<GameSessionControllerInfo>(_1.Count());
		foreach (ProGameSessionControllerInfo item in _1)
		{
			list.Add(_0024faB(item));
		}
		return list;
	}

	public static ProGameSessionControllerInfo _0024EaB(GameSessionControllerInfo _1, bool _1)
	{
		ProGameSessionControllerInfo proGameSessionControllerInfo = new ProGameSessionControllerInfo();
		proGameSessionControllerInfo.BasicInfo = _0024CaB(_1.BasicInfo);
		proGameSessionControllerInfo.ExtraInfoType = _1.ExtraInfoType;
		if (_1.ExtraInfoType == 1)
		{
			RawPeakArenaExtraInfo rawPeakArenaExtraInfo = _1.ExtraInfo as RawPeakArenaExtraInfo;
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
			if (_1)
			{
				rawPeakArenaExtraInfo.SelfPlayerBox.ForEach((CharInstanceInfo charInstanceInfo) =>
				{
					proExtraInfo.SelfPlayerBox.Add(_0024pwb(charInstanceInfo));
				});
				rawPeakArenaExtraInfo.PublicPlayerBox.ForEach((CharInstanceInfo charInstanceInfo) =>
				{
					proExtraInfo.PublicPlayerBox.Add(_0024pwb(charInstanceInfo));
				});
				rawPeakArenaExtraInfo.PrepareTeamBox.ForEach((CharInstanceInfo charInstanceInfo) =>
				{
					proExtraInfo.PrepareTeamBox.Add(_0024pwb(charInstanceInfo));
				});
			}
			else
			{
				rawPeakArenaExtraInfo.SelfPlayerBox.ForEach((CharInstanceInfo charInstanceInfo) =>
				{
					proExtraInfo.SelfPlayerBox.Add(_0024Owb(charInstanceInfo));
				});
				rawPeakArenaExtraInfo.PublicPlayerBox.ForEach((CharInstanceInfo charInstanceInfo) =>
				{
					proExtraInfo.PublicPlayerBox.Add(_0024Owb(charInstanceInfo));
				});
				rawPeakArenaExtraInfo.PrepareTeamBox.ForEach((CharInstanceInfo charInstanceInfo) =>
				{
					proExtraInfo.PrepareTeamBox.Add(_0024Owb(charInstanceInfo));
				});
			}
			rawPeakArenaExtraInfo.AllPublicPlayerBox.ForEach((CharInstanceInfo charInstanceInfo) =>
			{
				proExtraInfo.AllPublicPlayerBox.Add(_0024Owb(charInstanceInfo));
			});
			proExtraInfo.InitSelfCharIds.AddRange(rawPeakArenaExtraInfo.InitSelfCharIds);
			proExtraInfo.InitPublicCharIds.AddRange(rawPeakArenaExtraInfo.InitPublicCharIds);
			proExtraInfo.InitPrepareCharIds.AddRange(rawPeakArenaExtraInfo.InitPrepareCharIds);
			proGameSessionControllerInfo.ExtraInfo = proExtraInfo.ToByteArray();
		}
		else if (_1.ExtraInfoType == 2)
		{
			RawPeakArenaLobbyExtraInfo rawPeakArenaLobbyExtraInfo = _1.ExtraInfo as RawPeakArenaLobbyExtraInfo;
			ProRawPeakArenaLobbyExtraInfo proExtraInfo2 = new ProRawPeakArenaLobbyExtraInfo();
			if (rawPeakArenaLobbyExtraInfo.AchieveTagIds != null)
			{
				proExtraInfo2.AchieveTagIds.AddRange(rawPeakArenaLobbyExtraInfo.AchieveTagIds);
			}
			proExtraInfo2.Grade = rawPeakArenaLobbyExtraInfo.Grade;
			proExtraInfo2.Score = rawPeakArenaLobbyExtraInfo.Score;
			proExtraInfo2.Star = rawPeakArenaLobbyExtraInfo.Star;
			if (_1)
			{
				rawPeakArenaLobbyExtraInfo.SelfPlayerBox.ForEach((CharInstanceInfo charInstanceInfo) =>
				{
					proExtraInfo2.SelfPlayerBox.Add(_0024pwb(charInstanceInfo));
				});
			}
			else
			{
				rawPeakArenaLobbyExtraInfo.SelfPlayerBox.ForEach((CharInstanceInfo charInstanceInfo) =>
				{
					proExtraInfo2.SelfPlayerBox.Add(_0024Owb(charInstanceInfo));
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

	public static GameSessionControllerInfo _0024faB(ProGameSessionControllerInfo _1)
	{
		GameSessionControllerInfo gameSessionControllerInfo = new GameSessionControllerInfo();
		gameSessionControllerInfo.BasicInfo = _0024daB(_1.BasicInfo);
		gameSessionControllerInfo.ExtraInfoType = _1.ExtraInfoType;
		if (gameSessionControllerInfo.ExtraInfoType == 1)
		{
			ProRawPeakArenaExtraInfo proRawPeakArenaExtraInfo = _0024VVb<ProRawPeakArenaExtraInfo>(_1.ExtraInfo);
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
			proRawPeakArenaExtraInfo.SelfPlayerBox.ForEach((ProCharInstanceInfo proCharInstanceInfo) =>
			{
				extraInfo.SelfPlayerBox.Add(_0024Pwb(proCharInstanceInfo));
			});
			proRawPeakArenaExtraInfo.PublicPlayerBox.ForEach((ProCharInstanceInfo proCharInstanceInfo) =>
			{
				extraInfo.PublicPlayerBox.Add(_0024Pwb(proCharInstanceInfo));
			});
			proRawPeakArenaExtraInfo.PrepareTeamBox.ForEach((ProCharInstanceInfo proCharInstanceInfo) =>
			{
				extraInfo.PrepareTeamBox.Add(_0024Pwb(proCharInstanceInfo));
			});
			proRawPeakArenaExtraInfo.AllPublicPlayerBox.ForEach((ProCharInstanceInfo proCharInstanceInfo) =>
			{
				extraInfo.AllPublicPlayerBox.Add(_0024Pwb(proCharInstanceInfo));
			});
			extraInfo.InitSelfCharIds.AddRange(proRawPeakArenaExtraInfo.InitSelfCharIds);
			extraInfo.InitPublicCharIds.AddRange(proRawPeakArenaExtraInfo.InitPublicCharIds);
			extraInfo.InitPrepareCharIds.AddRange(proRawPeakArenaExtraInfo.InitPrepareCharIds);
			gameSessionControllerInfo.ExtraInfo = extraInfo;
		}
		else if (gameSessionControllerInfo.ExtraInfoType == 2)
		{
			ProRawPeakArenaLobbyExtraInfo proRawPeakArenaLobbyExtraInfo = _0024VVb<ProRawPeakArenaLobbyExtraInfo>(_1.ExtraInfo);
			RawPeakArenaLobbyExtraInfo extraInfo2 = new RawPeakArenaLobbyExtraInfo();
			extraInfo2.AchieveTagIds.AddRange(proRawPeakArenaLobbyExtraInfo.AchieveTagIds);
			extraInfo2.Grade = proRawPeakArenaLobbyExtraInfo.Grade;
			extraInfo2.Score = proRawPeakArenaLobbyExtraInfo.Score;
			extraInfo2.Star = proRawPeakArenaLobbyExtraInfo.Star;
			extraInfo2.IgnoreCharIds.AddRange(proRawPeakArenaLobbyExtraInfo.IgnoreCharIds);
			proRawPeakArenaLobbyExtraInfo.SelfPlayerBox.ForEach((ProCharInstanceInfo proCharInstanceInfo) =>
			{
				extraInfo2.SelfPlayerBox.Add(_0024Pwb(proCharInstanceInfo));
			});
			gameSessionControllerInfo.ExtraInfo = extraInfo2;
		}
		return gameSessionControllerInfo;
	}

	public static ProGiftStoreItem _0024FaB(GiftStoreItem _1)
	{
		return new ProGiftStoreItem
		{
			BoughtNums = _1.BoughtNum,
			GoodsId = _1.Id,
			NextFlushTime = _1.NextRefreshTime.Ticks,
			BoughtTime = _1.BoughtTime.Ticks
		};
	}

	public static GiftStoreItem _0024gaB(ProGiftStoreItem _1)
	{
		return new GiftStoreItem
		{
			BoughtNum = _1.BoughtNums,
			Id = _1.GoodsId,
			NextRefreshTime = new DateTime(_1.NextFlushTime),
			BoughtTime = new DateTime(_1.BoughtTime)
		};
	}

	public static ProOrderReward _0024GaB(OrderReward _1)
	{
		ProOrderReward proOrderReward = new ProOrderReward();
		proOrderReward.OrderId = _1.Id;
		proOrderReward.Rewards.AddRange(_0024pVb(_1.Rewards));
		return proOrderReward;
	}

	public static OrderReward _0024haB(ProOrderReward _1)
	{
		OrderReward orderReward = new OrderReward
		{
			Id = _1.OrderId
		};
		foreach (ProItemInfo reward in _1.Rewards)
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

	public static GlobalMissionInfo _0024HaB(ProGlobalMissionInfo _1)
	{
		return new GlobalMissionInfo
		{
			Id = _1.Id,
			Progress = _1.Progress
		};
	}

	public static ProGlobalMissionInfo _0024iaB(GlobalMissionInfo _1)
	{
		return new ProGlobalMissionInfo
		{
			Id = _1.Id,
			Progress = _1.Progress
		};
	}

	public static GuildBattleEntityBasicInfo _0024IaB(ProGuildBattleEntityBasicInfo _1)
	{
		GuildBattleEntityBasicInfo guildBattleEntityBasicInfo = new GuildBattleEntityBasicInfo();
		guildBattleEntityBasicInfo.GuildInfo = _0024KdB(_1.GuildInfo);
		guildBattleEntityBasicInfo.GradeScore = _1.GradeScore;
		guildBattleEntityBasicInfo._0024lIb(_1.Version);
		return guildBattleEntityBasicInfo;
	}

	public static ProGuildBattleEntityBasicInfo _0024jaB(GuildBattleEntityBasicInfo _1)
	{
		return new ProGuildBattleEntityBasicInfo
		{
			Version = _1.Version,
			GuildInfo = _0024ldB(_1.GuildInfo),
			GradeScore = _1.GradeScore
		};
	}

	public static GuildBattleEntityApplyInfo _0024JaB(ProGuildBattleEntityApplyInfo _1)
	{
		GuildBattleEntityApplyInfo guildBattleEntityApplyInfo = new GuildBattleEntityApplyInfo();
		guildBattleEntityApplyInfo.IsApply = _1.IsApply;
		guildBattleEntityApplyInfo.IsAutoApply = _1.IsAutoApply;
		guildBattleEntityApplyInfo._0024lIb(_1.Version);
		return guildBattleEntityApplyInfo;
	}

	public static ProGuildBattleEntityApplyInfo _0024kaB(GuildBattleEntityApplyInfo _1)
	{
		return new ProGuildBattleEntityApplyInfo
		{
			IsApply = _1.IsApply,
			IsAutoApply = _1.IsAutoApply,
			Version = _1.Version
		};
	}

	public static GuildBattleEntityBalanceInfo _0024KaB(ProGuildBattleEntityBalanceInfo _1)
	{
		GuildBattleEntityBalanceInfo guildBattleEntityBalanceInfo = new GuildBattleEntityBalanceInfo();
		guildBattleEntityBalanceInfo.LastSeasonRank = _1.LastSeasonRank;
		guildBattleEntityBalanceInfo.LastSeasonGradeScore = _1.LastSeasonGradeScore;
		guildBattleEntityBalanceInfo.GetRewardState = (GuildBattleGetRewardState)_1.GetRewardState;
		guildBattleEntityBalanceInfo.GradeProtectUseTimes = _1.GradeProtectUseTimes;
		guildBattleEntityBalanceInfo._0024lIb(_1.Version);
		return guildBattleEntityBalanceInfo;
	}

	public static ProGuildBattleEntityBalanceInfo _0024laB(GuildBattleEntityBalanceInfo _1)
	{
		return new ProGuildBattleEntityBalanceInfo
		{
			Version = _1.Version,
			LastSeasonRank = _1.LastSeasonRank,
			LastSeasonGradeScore = _1.LastSeasonGradeScore,
			GetRewardState = (int)_1.GetRewardState,
			GradeProtectUseTimes = _1.GradeProtectUseTimes
		};
	}

	public static GuildBattleEntityStaticInfo _0024LaB(ProGuildBattleEntityStaticInfo _1)
	{
		GuildBattleEntityStaticInfo guildBattleEntityStaticInfo = new GuildBattleEntityStaticInfo();
		if (_1.BasicInfo != null)
		{
			guildBattleEntityStaticInfo.BasicInfo = _0024IaB(_1.BasicInfo);
		}
		if (_1.ApplyInfo != null)
		{
			guildBattleEntityStaticInfo.ApplyInfo = _0024JaB(_1.ApplyInfo);
		}
		if (_1.BalanceInfo != null)
		{
			guildBattleEntityStaticInfo.BalanceInfo = _0024KaB(_1.BalanceInfo);
		}
		return guildBattleEntityStaticInfo;
	}

	public static ProGuildBattleEntityStaticInfo _0024maB(GuildBattleEntityStaticInfo _1)
	{
		ProGuildBattleEntityStaticInfo proGuildBattleEntityStaticInfo = new ProGuildBattleEntityStaticInfo();
		if (_1.BasicInfo != null)
		{
			proGuildBattleEntityStaticInfo.BasicInfo = _0024jaB(_1.BasicInfo);
		}
		if (_1.ApplyInfo != null)
		{
			proGuildBattleEntityStaticInfo.ApplyInfo = _0024kaB(_1.ApplyInfo);
		}
		return proGuildBattleEntityStaticInfo;
	}

	public static GuildBattleEntitySeasonInfo _0024MaB(ProGuildBattleEntitySeasonInfo _1)
	{
		GuildBattleEntitySeasonInfo guildBattleEntitySeasonInfo = new GuildBattleEntitySeasonInfo();
		guildBattleEntitySeasonInfo.ConfigId = _1.ConfigId;
		guildBattleEntitySeasonInfo.Stage = (GuildBattleStage)_1.Stage;
		guildBattleEntitySeasonInfo._0024lIb(_1.Version);
		return guildBattleEntitySeasonInfo;
	}

	public static ProGuildBattleEntitySeasonInfo _0024naB(GuildBattleEntitySeasonInfo _1)
	{
		return new ProGuildBattleEntitySeasonInfo
		{
			Version = _1.Version,
			ConfigId = _1.ConfigId,
			Stage = (int)_1.Stage
		};
	}

	public static GuildBattleEntityScoreInfo _0024NaB(ProGuildBattleEntityScoreInfo _1)
	{
		GuildBattleEntityScoreInfo guildBattleEntityScoreInfo = new GuildBattleEntityScoreInfo();
		guildBattleEntityScoreInfo.Score = _1.Score;
		guildBattleEntityScoreInfo.Distance = _1.Distance;
		guildBattleEntityScoreInfo.LastScoreUpdateTime = new DateTime(_1.LastScoreUpdateTime);
		guildBattleEntityScoreInfo.ReachDestinationTime = new DateTime(_1.ReachDestinationTime);
		guildBattleEntityScoreInfo.LastBattleStageRank = _1.LastBattleStageRank;
		guildBattleEntityScoreInfo.LastBattleStageDistanceAddByFormation = _1.LastBattleStageDistanceAddByFormation;
		guildBattleEntityScoreInfo.SeasonTotalScore = _1.SeasonTotalScore;
		guildBattleEntityScoreInfo._0024lIb(_1.Version);
		return guildBattleEntityScoreInfo;
	}

	public static ProGuildBattleEntityScoreInfo _0024oaB(GuildBattleEntityScoreInfo _1)
	{
		return new ProGuildBattleEntityScoreInfo
		{
			Version = _1.Version,
			Score = _1.Score,
			Distance = _1.Distance,
			LastScoreUpdateTime = _1.LastScoreUpdateTime.Ticks,
			ReachDestinationTime = _1.ReachDestinationTime.Ticks,
			LastBattleStageRank = _1.LastBattleStageRank,
			LastBattleStageDistanceAddByFormation = _1.LastBattleStageDistanceAddByFormation,
			SeasonTotalScore = _1.SeasonTotalScore
		};
	}

	public static GuildBattleEntityGroupInfo.EntitySummary _0024OaB(ProGuildBattleEntitySummary _1)
	{
		return new GuildBattleEntityGroupInfo.EntitySummary
		{
			GuildInfo = _0024KdB(_1.GuildInfo),
			IsRobot = _1.IsRobot,
			GradeScore = _1.GradeScore,
			Score = _1.Score,
			Distance = _1.Distance,
			LastScoreUpdateTime = new DateTime(_1.LastScoreUpdateTime),
			ReachDestinationTime = new DateTime(_1.ReachDestinationTime),
			DefFormationIndexBreakCount = _1.DefFormationIndexBreakCount,
			SeasonTotalScore = _1.SeasonTotalScore
		};
	}

	public static GuildBattleEntityAttackInstructionInfo _0024paB(ProGuildBattleEntityAttackInstructionInfo _1)
	{
		GuildBattleEntityAttackInstructionInfo guildBattleEntityAttackInstructionInfo = new GuildBattleEntityAttackInstructionInfo();
		guildBattleEntityAttackInstructionInfo._0024lIb(_1.Version);
		foreach (KeyValuePair<ulong, int> instruction in _1.Instructions)
		{
			guildBattleEntityAttackInstructionInfo.Instructions.Add(instruction.Key, instruction.Value);
		}
		return guildBattleEntityAttackInstructionInfo;
	}

	public static ProGuildBattleEntityAttackInstructionInfo _0024PaB(GuildBattleEntityAttackInstructionInfo _1)
	{
		ProGuildBattleEntityAttackInstructionInfo proGuildBattleEntityAttackInstructionInfo = new ProGuildBattleEntityAttackInstructionInfo();
		proGuildBattleEntityAttackInstructionInfo.Version = _1.Version;
		foreach (KeyValuePair<ulong, int> instruction in _1.Instructions)
		{
			proGuildBattleEntityAttackInstructionInfo.Instructions.Add(instruction.Key, instruction.Value);
		}
		return proGuildBattleEntityAttackInstructionInfo;
	}

	public static GuildBattleDefFormationSimpleInfo _0024qaB(ProGuildBattleDefFormationSimpleInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		GuildBattleDefFormationSimpleInfo guildBattleDefFormationSimpleInfo = new GuildBattleDefFormationSimpleInfo();
		guildBattleDefFormationSimpleInfo.Index = _1.Index;
		guildBattleDefFormationSimpleInfo.DeployerSummary = _0024jZb(_1.DeployerSummary);
		guildBattleDefFormationSimpleInfo.BattlePower = _1.BattlePower;
		guildBattleDefFormationSimpleInfo.CharacterIds.AddRange(_1.CharacterIds);
		guildBattleDefFormationSimpleInfo.DefendTimes = _1.DefendTimes;
		return guildBattleDefFormationSimpleInfo;
	}

	public static ProGuildBattleDefFormationSimpleInfo _0024QaB(GuildBattleDefFormationSimpleInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProGuildBattleDefFormationSimpleInfo proGuildBattleDefFormationSimpleInfo = new ProGuildBattleDefFormationSimpleInfo();
		proGuildBattleDefFormationSimpleInfo.Index = _1.Index;
		proGuildBattleDefFormationSimpleInfo.DeployerSummary = _0024IZb(_1.DeployerSummary);
		proGuildBattleDefFormationSimpleInfo.BattlePower = _1.BattlePower;
		proGuildBattleDefFormationSimpleInfo.CharacterIds.AddRange(_1.CharacterIds);
		proGuildBattleDefFormationSimpleInfo.DefendTimes = _1.DefendTimes;
		return proGuildBattleDefFormationSimpleInfo;
	}

	public static List<GuildBattleDefFormationSimpleInfo> _0024raB(List<ProGuildBattleDefFormationSimpleInfo> _1)
	{
		List<GuildBattleDefFormationSimpleInfo> list = new List<GuildBattleDefFormationSimpleInfo>();
		int i = 0;
		foreach (ProGuildBattleDefFormationSimpleInfo item in _1)
		{
			GuildBattleDefFormationSimpleInfo guildBattleDefFormationSimpleInfo;
			for (guildBattleDefFormationSimpleInfo = _0024qaB(item); i < guildBattleDefFormationSimpleInfo.Index; i++)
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

	public static List<ProGuildBattleDefFormationSimpleInfo> _0024RaB(List<GuildBattleDefFormationSimpleInfo> _1)
	{
		List<ProGuildBattleDefFormationSimpleInfo> list = new List<ProGuildBattleDefFormationSimpleInfo>();
		foreach (GuildBattleDefFormationSimpleInfo item in _1)
		{
			if (item != null)
			{
				list.Add(_0024QaB(item));
			}
		}
		return list;
	}

	public static GuildBattleDefFormationDetailInfo _0024saB(ProGuildBattleDefFormationDetailInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		GuildBattleDefFormationDetailInfo guildBattleDefFormationDetailInfo = new GuildBattleDefFormationDetailInfo();
		if (_1.SimpleInfo != null)
		{
			guildBattleDefFormationDetailInfo.SimpleInfo = _0024qaB(_1.SimpleInfo);
		}
		guildBattleDefFormationDetailInfo.BattleAssistId = _1.BattleAssistId;
		foreach (ProPlayerTeamBattleFormationMember actorDetailInfo in _1.ActorDetailInfos)
		{
			guildBattleDefFormationDetailInfo.ActorDetailInfos.Add(_0024iwb(actorDetailInfo));
		}
		return guildBattleDefFormationDetailInfo;
	}

	public static ProGuildBattleDefFormationDetailInfo _0024SaB(GuildBattleDefFormationDetailInfo _1)
	{
		ProGuildBattleDefFormationDetailInfo proGuildBattleDefFormationDetailInfo = new ProGuildBattleDefFormationDetailInfo();
		if (_1 == null)
		{
			return proGuildBattleDefFormationDetailInfo;
		}
		if (_1.SimpleInfo != null)
		{
			proGuildBattleDefFormationDetailInfo.SimpleInfo = _0024QaB(_1.SimpleInfo);
		}
		proGuildBattleDefFormationDetailInfo.BattleAssistId = _1.BattleAssistId;
		foreach (PlayerTeamBattleFormationInfo.Item actorDetailInfo in _1.ActorDetailInfos)
		{
			if (actorDetailInfo != null)
			{
				proGuildBattleDefFormationDetailInfo.ActorDetailInfos.Add(_0024jwb(actorDetailInfo));
			}
		}
		return proGuildBattleDefFormationDetailInfo;
	}

	public static ProGuildBattleSetDefFormationActorInfo _0024taB(GuildBattleSetDefFormationActorInfo _1)
	{
		ProGuildBattleSetDefFormationActorInfo proGuildBattleSetDefFormationActorInfo = new ProGuildBattleSetDefFormationActorInfo();
		proGuildBattleSetDefFormationActorInfo.CharacterId = _1.CharacterId;
		proGuildBattleSetDefFormationActorInfo.ActionPositionIndex = _1.ActionPositionIndex;
		proGuildBattleSetDefFormationActorInfo.ActionValue = _1.ActionValue;
		proGuildBattleSetDefFormationActorInfo.SelectActiveSkills.AddRange(_1.SelectActiveSkills);
		proGuildBattleSetDefFormationActorInfo.SelectPassiveSkills.AddRange(_1.SelectPassiveSkills);
		return proGuildBattleSetDefFormationActorInfo;
	}

	public static GuildBattleSetDefFormationActorInfo _0024TaB(ProGuildBattleSetDefFormationActorInfo _1)
	{
		GuildBattleSetDefFormationActorInfo guildBattleSetDefFormationActorInfo = new GuildBattleSetDefFormationActorInfo();
		guildBattleSetDefFormationActorInfo.CharacterId = _1.CharacterId;
		guildBattleSetDefFormationActorInfo.ActionPositionIndex = _1.ActionPositionIndex;
		guildBattleSetDefFormationActorInfo.ActionValue = _1.ActionValue;
		guildBattleSetDefFormationActorInfo.SelectActiveSkills.AddRange(_1.SelectActiveSkills);
		guildBattleSetDefFormationActorInfo.SelectPassiveSkills.AddRange(_1.SelectPassiveSkills);
		return guildBattleSetDefFormationActorInfo;
	}

	public static ProGuildBattleSetDefFormationInfo _0024uaB(GuildBattleSetDefFormationInfo _1)
	{
		ProGuildBattleSetDefFormationInfo proGuildBattleSetDefFormationInfo = new ProGuildBattleSetDefFormationInfo();
		proGuildBattleSetDefFormationInfo.BattleAssistId = _1.BattleAssistId;
		if (_1.Actors != null)
		{
			foreach (GuildBattleSetDefFormationActorInfo actor in _1.Actors)
			{
				proGuildBattleSetDefFormationInfo.Actors.Add(_0024taB(actor));
			}
		}
		return proGuildBattleSetDefFormationInfo;
	}

	public static GuildBattleSetDefFormationInfo _0024UaB(ProGuildBattleSetDefFormationInfo _1)
	{
		GuildBattleSetDefFormationInfo guildBattleSetDefFormationInfo = new GuildBattleSetDefFormationInfo();
		guildBattleSetDefFormationInfo.BattleAssistId = _1.BattleAssistId;
		if (_1.Actors != null)
		{
			foreach (ProGuildBattleSetDefFormationActorInfo actor in _1.Actors)
			{
				guildBattleSetDefFormationInfo.Actors.Add(_0024TaB(actor));
			}
		}
		return guildBattleSetDefFormationInfo;
	}

	public static GuildBattleAttackIndexInfo _0024vaB(ProGuildBattleAttackIndexInfo _1)
	{
		GuildBattleAttackIndexInfo guildBattleAttackIndexInfo = new GuildBattleAttackIndexInfo();
		guildBattleAttackIndexInfo.AttackIdx = _1.AttackIdx;
		guildBattleAttackIndexInfo.AttackTimes = _1.AttackTimes;
		guildBattleAttackIndexInfo.AttackGuildId = _1.AttackGuildId;
		guildBattleAttackIndexInfo.AttackUserId = _1.AttackUserId;
		guildBattleAttackIndexInfo.AttackUserName = _1.AttackUserName;
		guildBattleAttackIndexInfo.LastRecordInstanceId = _1.LastRecordInstanceId;
		guildBattleAttackIndexInfo.AttackCrystalLostHpPercentList.Clear();
		guildBattleAttackIndexInfo.AttackCrystalLostHpPercentList.AddRange(_1.AttackCrystalLostHpPercentList);
		foreach (int item in _1.AttackCharacterKilledSet)
		{
			guildBattleAttackIndexInfo.AttackCharacterKilledSet.Add(item);
		}
		return guildBattleAttackIndexInfo;
	}

	public static ProGuildBattleAttackIndexInfo _0024VaB(GuildBattleAttackIndexInfo _1)
	{
		ProGuildBattleAttackIndexInfo proGuildBattleAttackIndexInfo = new ProGuildBattleAttackIndexInfo();
		proGuildBattleAttackIndexInfo.AttackIdx = _1.AttackIdx;
		proGuildBattleAttackIndexInfo.AttackTimes = _1.AttackTimes;
		proGuildBattleAttackIndexInfo.AttackGuildId = _1.AttackGuildId;
		proGuildBattleAttackIndexInfo.AttackUserId = _1.AttackUserId;
		proGuildBattleAttackIndexInfo.AttackUserName = _1.AttackUserName;
		proGuildBattleAttackIndexInfo.LastRecordInstanceId = _1.LastRecordInstanceId;
		proGuildBattleAttackIndexInfo.AttackCrystalLostHpPercentList.AddRange(_1.AttackCrystalLostHpPercentList);
		foreach (int item in _1.AttackCharacterKilledSet)
		{
			proGuildBattleAttackIndexInfo.AttackCharacterKilledSet.Add(item);
		}
		return proGuildBattleAttackIndexInfo;
	}

	public static GuildBattleEntityAttackInfo _0024waB(ProGuildBattleEntityAttackInfo _1)
	{
		GuildBattleEntityAttackInfo guildBattleEntityAttackInfo = new GuildBattleEntityAttackInfo();
		guildBattleEntityAttackInfo._0024lIb(_1.Version);
		guildBattleEntityAttackInfo.AttackIndexInfo = _0024vaB(_1.AttackIndexInfo);
		return guildBattleEntityAttackInfo;
	}

	public static ProGuildBattleEntityAttackInfo _0024WaB(GuildBattleEntityAttackInfo _1)
	{
		return new ProGuildBattleEntityAttackInfo
		{
			Version = _1.Version,
			AttackIndexInfo = _0024VaB(_1.AttackIndexInfo)
		};
	}

	public static GuildBattleAttackBattleInfo _0024xaB(ProGuildBattleAttackBattleInfo _1)
	{
		GuildBattleAttackBattleInfo guildBattleAttackBattleInfo = new GuildBattleAttackBattleInfo();
		guildBattleAttackBattleInfo.TargetGuildId = _1.TargetGuildId;
		guildBattleAttackBattleInfo.BattleExpiredTime = new DateTime(_1.BattleExpiredTime);
		guildBattleAttackBattleInfo.FormationInfo = _0024saB(_1.FormationInfo);
		guildBattleAttackBattleInfo.AttackIndexInfo = _0024vaB(_1.AttackIndexInfo);
		guildBattleAttackBattleInfo.TalentTriggers.AddRange(_1.TalentTriggers);
		guildBattleAttackBattleInfo.TalentExtraDropIds.AddRange(_1.TalentExtraDropIds);
		return guildBattleAttackBattleInfo;
	}

	public static ProGuildBattleAttackBattleInfo _0024XaB(GuildBattleAttackBattleInfo _1)
	{
		ProGuildBattleAttackBattleInfo proGuildBattleAttackBattleInfo = new ProGuildBattleAttackBattleInfo();
		proGuildBattleAttackBattleInfo.TargetGuildId = _1.TargetGuildId;
		proGuildBattleAttackBattleInfo.BattleExpiredTime = _1.BattleExpiredTime.Ticks;
		proGuildBattleAttackBattleInfo.FormationInfo = _0024SaB(_1.FormationInfo);
		proGuildBattleAttackBattleInfo.AttackIndexInfo = _0024VaB(_1.AttackIndexInfo);
		proGuildBattleAttackBattleInfo.TalentTriggers.AddRange(_1.TalentTriggers);
		proGuildBattleAttackBattleInfo.TalentExtraDropIds.AddRange(_1.TalentExtraDropIds);
		return proGuildBattleAttackBattleInfo;
	}

	public static GuildExpeditionTeamInfo _0024yaB(ProGuildMemberExpeditionTeamInfo _1)
	{
		GuildExpeditionTeamInfo guildExpeditionTeamInfo = new GuildExpeditionTeamInfo();
		guildExpeditionTeamInfo.ColdState = _1.ColdState;
		guildExpeditionTeamInfo.CharIds.AddRange(_1.CharIds);
		return guildExpeditionTeamInfo;
	}

	public static ProGuildMemberExpeditionTeamInfo _0024YaB(GuildExpeditionTeamInfo _1)
	{
		ProGuildMemberExpeditionTeamInfo proGuildMemberExpeditionTeamInfo = new ProGuildMemberExpeditionTeamInfo();
		proGuildMemberExpeditionTeamInfo.ColdState = _1.ColdState;
		proGuildMemberExpeditionTeamInfo.CharIds.AddRange(_1.CharIds);
		return proGuildMemberExpeditionTeamInfo;
	}

	public static GuildBattlePVEBattleInfo _0024zaB(ProGuildBattlePVEBattleInfo _1)
	{
		GuildBattlePVEBattleInfo guildBattlePVEBattleInfo = new GuildBattlePVEBattleInfo();
		guildBattlePVEBattleInfo.StartSeasonId = _1.StartSeasonId;
		guildBattlePVEBattleInfo.StartStage = _1.StartStage;
		guildBattlePVEBattleInfo.LibraryId = _1.LibraryId;
		guildBattlePVEBattleInfo.LevelGroupId = _1.LevelGroupId;
		guildBattlePVEBattleInfo.LevelId = _1.LevelId;
		guildBattlePVEBattleInfo.HeroInfoId = _1.HeroInfoId;
		foreach (ProPlayerTeamBattleFormationMember actorDetailInfo in _1.ActorDetailInfos)
		{
			if (actorDetailInfo != null)
			{
				guildBattlePVEBattleInfo.ActorDetailInfos.Add(_0024iwb(actorDetailInfo));
			}
		}
		guildBattlePVEBattleInfo.EnvBufIds.AddRange(_1.EnvBufIds);
		guildBattlePVEBattleInfo.TalentTriggers.AddRange(_1.TalentTriggers);
		guildBattlePVEBattleInfo.TalentExtraDropIds.AddRange(_1.TalentExtraDropIds);
		return guildBattlePVEBattleInfo;
	}

	public static ProGuildBattlePVEBattleInfo _0024ZaB(GuildBattlePVEBattleInfo _1)
	{
		ProGuildBattlePVEBattleInfo proGuildBattlePVEBattleInfo = new ProGuildBattlePVEBattleInfo();
		proGuildBattlePVEBattleInfo.StartSeasonId = _1.StartSeasonId;
		proGuildBattlePVEBattleInfo.StartStage = _1.StartStage;
		proGuildBattlePVEBattleInfo.LibraryId = _1.LibraryId;
		proGuildBattlePVEBattleInfo.LevelGroupId = _1.LevelGroupId;
		proGuildBattlePVEBattleInfo.LevelId = _1.LevelId;
		proGuildBattlePVEBattleInfo.HeroInfoId = _1.HeroInfoId;
		foreach (PlayerTeamBattleFormationInfo.Item actorDetailInfo in _1.ActorDetailInfos)
		{
			if (actorDetailInfo != null)
			{
				proGuildBattlePVEBattleInfo.ActorDetailInfos.Add(_0024jwb(actorDetailInfo));
			}
		}
		proGuildBattlePVEBattleInfo.EnvBufIds.AddRange(_1.EnvBufIds);
		proGuildBattlePVEBattleInfo.TalentTriggers.AddRange(_1.TalentTriggers);
		proGuildBattlePVEBattleInfo.TalentExtraDropIds.AddRange(_1.TalentExtraDropIds);
		return proGuildBattlePVEBattleInfo;
	}

	public static ProGuildBattlePveGlobalInfo _0024aAB(GuildBattlePveGlobalInfo _1)
	{
		ProGuildBattlePveGlobalInfo proGuildBattlePveGlobalInfo = new ProGuildBattlePveGlobalInfo();
		for (int i = 0; i < _1.Library1.Length; i++)
		{
			proGuildBattlePveGlobalInfo.LevelGroupInfo.Add(new ProGuildBattleLevelGroupInfo
			{
				LevelGroupId = _1.Library1[i].LevelGroupId,
				PveHeroCfgId = _1.Library1[i].PveHeroCfgId
			});
		}
		for (int j = 0; j < _1.Library2.Length; j++)
		{
			proGuildBattlePveGlobalInfo.LevelGroupInfo.Add(new ProGuildBattleLevelGroupInfo
			{
				LevelGroupId = _1.Library2[j].LevelGroupId,
				PveHeroCfgId = _1.Library2[j].PveHeroCfgId
			});
		}
		return proGuildBattlePveGlobalInfo;
	}

	public static GuildMemberInfo _0024AAB(ProGuildMemberInfo _1)
	{
		GuildMemberInfo guildMemberInfo = new GuildMemberInfo
		{
			EnergyConsume = _1.EnergyConsume,
			Title = (GuildTitle)_1.Title,
			UserId = _1.UserId,
			JoinTime = new DateTime(_1.JoinTime),
			WeekDonationCrystal = _1.WeekDonationCrystal,
			WeekDonationItem = _1.WeekDonationItem,
			GuildBattleWeekScore = _1.GuildBattleWeekScore,
			GuildBattleSeasonScore = _1.GuildBattleSeasonScore,
			GuildBattleStageBattleTimes = _1.GuildBattleStageBattleTimes,
			GuildBattleSeasonBattleTimes = _1.GuildBattleSeasonBattleTimes,
			IsJoinCurrentStage = _1.IsJoinCurrentStage,
			IsUrgeAttack = _1.IsUrgeAttack
		};
		if (_1.Summary != null)
		{
			guildMemberInfo.Summary = _0024jZb(_1.Summary);
		}
		return guildMemberInfo;
	}

	public static ProGuildMemberInfo _0024bAB(GuildMemberInfo _1)
	{
		ProGuildMemberInfo proGuildMemberInfo = new ProGuildMemberInfo
		{
			UserId = _1.UserId,
			EnergyConsume = _1.EnergyConsume,
			Title = (int)_1.Title,
			JoinTime = _1.JoinTime.Ticks,
			WeekDonationCrystal = _1.WeekDonationCrystal,
			WeekDonationItem = _1.WeekDonationItem,
			GuildBattleWeekScore = _1.GuildBattleWeekScore,
			GuildBattleSeasonScore = _1.GuildBattleSeasonScore,
			GuildBattleStageBattleTimes = _1.GuildBattleStageBattleTimes,
			GuildBattleSeasonBattleTimes = _1.GuildBattleSeasonBattleTimes,
			IsJoinCurrentStage = _1.IsJoinCurrentStage,
			IsUrgeAttack = _1.IsUrgeAttack
		};
		if (_1.Summary != null)
		{
			proGuildMemberInfo.Summary = _0024IZb(_1.Summary);
		}
		return proGuildMemberInfo;
	}

	public static GuildBasicInfo _0024BAB(ProGuildBasicInfo _1)
	{
		return new GuildBasicInfo
		{
			GuildId = _1.GuildId,
			GuildName = _1.GuildName,
			Announcement = _1.Announcement,
			IsInDemiseProcess = _1.IsInDemiseProcess,
			DemiseTargetUserId = _1.DemiseTargetUserId,
			NextDemiseTime = new DateTime(_1.NextDemiseTime),
			ApplyDemiseTime = new DateTime(_1.ApplyDemiseTime),
			IsInImpeachProcess = _1.IsInImpeachProcess,
			NextImpeachTime = new DateTime(_1.NextImpeachTime),
			ApplyImpeachTime = new DateTime(_1.ApplyImpeachTime),
			AutoJoin = _1.AutoJoin,
			TotalActivityPoint = _1.TotalActivityPoint,
			RecruitCount = _1.RecruitCount,
			NextRecruitTime = new DateTime(_1.NextRecruitTime),
			ChangeNameEndTime = new DateTime(_1.ChangeNameEndTime),
			LastWeekMemberActivity = _1.LastWeekMemberActivity,
			LastRecruitTime = new DateTime(_1.LastRecruitTime)
		};
	}

	public static ProGuildBasicInfo _0024cAB(GuildBasicInfo _1)
	{
		return new ProGuildBasicInfo
		{
			GuildId = _1.GuildId,
			GuildName = _1.GuildName,
			Announcement = _1.Announcement,
			IsInDemiseProcess = _1.IsInDemiseProcess,
			DemiseTargetUserId = _1.DemiseTargetUserId,
			NextDemiseTime = _1.NextDemiseTime.Ticks,
			ApplyDemiseTime = _1.ApplyDemiseTime.Ticks,
			IsInImpeachProcess = _1.IsInImpeachProcess,
			NextImpeachTime = _1.NextImpeachTime.Ticks,
			ApplyImpeachTime = _1.ApplyImpeachTime.Ticks,
			AutoJoin = _1.AutoJoin,
			TotalActivityPoint = _1.TotalActivityPoint,
			RecruitCount = _1.RecruitCount,
			NextRecruitTime = _1.NextRecruitTime.Ticks,
			ChangeNameEndTime = _1.ChangeNameEndTime.Ticks,
			LastWeekMemberActivity = _1.LastWeekMemberActivity,
			LastRecruitTime = _1.LastRecruitTime.Ticks
		};
	}

	public static GuildSummaryInfo _0024CAB(ProGuildSummaryInfo _1)
	{
		return new GuildSummaryInfo
		{
			GuildId = _1.GuildId,
			GuildName = _1.GuildName,
			Announcement = _1.Announcement,
			Chairman = _0024AAB(_1.Chairman),
			MemberCount = _1.MemberCount,
			AutoJoin = _1.AutoJoin,
			LastWeekActivities = _1.LastWeekActivities,
			Fight = _1.Fight,
			HaveSendJoinReq = _1.HaveSendJoinReq,
			IsMemberFlowFrequently = _1.IsMemberFlowFrequently,
			LastWeekMemberActivity = _1.LastWeekMemberActivity,
			LastRecruitTime = new DateTime(_1.LastRecruitTime),
			CompleteExpeditionCount = _1.CompleteExpeditionCount,
			GuildBattleGradeScore = _1.GuildBattleGradeScore
		};
	}

	public static ProGuildSummaryInfo _0024dAB(GuildSummaryInfo _1)
	{
		return new ProGuildSummaryInfo
		{
			GuildId = _1.GuildId,
			GuildName = _1.GuildName,
			Announcement = _1.Announcement,
			Chairman = _0024bAB(_1.Chairman),
			MemberCount = _1.MemberCount,
			AutoJoin = _1.AutoJoin,
			LastWeekActivities = _1.LastWeekActivities,
			Fight = _1.Fight,
			HaveSendJoinReq = _1.HaveSendJoinReq,
			IsMemberFlowFrequently = _1.IsMemberFlowFrequently,
			LastWeekMemberActivity = _1.LastWeekMemberActivity,
			LastRecruitTime = _1.LastRecruitTime.Ticks,
			CompleteExpeditionCount = _1.CompleteExpeditionCount,
			GuildBattleGradeScore = _1.GuildBattleGradeScore
		};
	}

	public static GuildMomentInfo _0024DAB(ProGuildMomentInfo _1)
	{
		GuildMomentInfo guildMomentInfo = null;
		if (_1.MomentType == 1)
		{
			ProMomentOfCooperateDelegateMission proMomentOfCooperateDelegateMission = _0024VVb<ProMomentOfCooperateDelegateMission>(_1.MomentInfo);
			guildMomentInfo = new MomentOfCooperateDelegateMission
			{
				DelegateMissionId = proMomentOfCooperateDelegateMission.DelegateMissionId,
				AssistUser = proMomentOfCooperateDelegateMission.AssistUser
			};
		}
		else if (_1.MomentType == 2)
		{
			ProMomentOfAssistDelegateMission proMomentOfAssistDelegateMission = _0024VVb<ProMomentOfAssistDelegateMission>(_1.MomentInfo);
			MomentOfAssistDelegateMission momentOfAssistDelegateMission = new MomentOfAssistDelegateMission();
			momentOfAssistDelegateMission.DelegateMissionId = proMomentOfAssistDelegateMission.DelegateMissionId;
			momentOfAssistDelegateMission.IsPending = proMomentOfAssistDelegateMission.IsPending;
			momentOfAssistDelegateMission.AssistMembers.AddRange(proMomentOfAssistDelegateMission.AssistMembers);
			guildMomentInfo = momentOfAssistDelegateMission;
		}
		else if (_1.MomentType == 4)
		{
			ProMomentOfSystemLog proMomentOfSystemLog = _0024VVb<ProMomentOfSystemLog>(_1.MomentInfo);
			guildMomentInfo = new MomentOfSystemLog
			{
				LogInfo = _0024FAB(proMomentOfSystemLog.LogInfo)
			};
		}
		else if (_1.MomentType == 3)
		{
			ProMomentOfSharedArenaBattle proMomentOfSharedArenaBattle = _0024VVb<ProMomentOfSharedArenaBattle>(_1.MomentInfo);
			guildMomentInfo = new MomentOfSharedArenaBattle
			{
				ReportInfo = _0024IVb(proMomentOfSharedArenaBattle.ReportInfo)
			};
		}
		else if (_1.MomentType == 5)
		{
			ProMomentOfSharedPeakArenaBattle proMomentOfSharedPeakArenaBattle = _0024VVb<ProMomentOfSharedPeakArenaBattle>(_1.MomentInfo);
			guildMomentInfo = new MomentOfSharedPeakArenaBattle
			{
				ReportInfo = _0024scB(proMomentOfSharedPeakArenaBattle.ReportInfo)
			};
		}
		else if (_1.MomentType == 6)
		{
			ProMomentOfSharedBattleReportCommon proMomentOfSharedBattleReportCommon = _0024VVb<ProMomentOfSharedBattleReportCommon>(_1.MomentInfo);
			guildMomentInfo = new MomentOfSharedBattleReportCommon
			{
				ReportInfo = _0024VAB(proMomentOfSharedBattleReportCommon.ReportInfo)
			};
		}
		guildMomentInfo.UserId = _1.UserId;
		guildMomentInfo.SendTime = new DateTime(_1.SendTime);
		guildMomentInfo.Seq = _1.Seq;
		guildMomentInfo.MomentType = (GuildMomentType)_1.MomentType;
		return guildMomentInfo;
	}

	public static ProGuildMomentInfo _0024eAB(GuildMomentInfo _1)
	{
		ProGuildMomentInfo proGuildMomentInfo = new ProGuildMomentInfo();
		proGuildMomentInfo.UserId = _1.UserId;
		proGuildMomentInfo.MomentType = (int)_1.MomentType;
		proGuildMomentInfo.SendTime = _1.SendTime.Ticks;
		proGuildMomentInfo.Seq = _1.Seq;
		proGuildMomentInfo.MomentType = (int)_1.MomentType;
		switch (_1.MomentType)
		{
		case GuildMomentType.CooperateDelegateMission:
		{
			MomentOfCooperateDelegateMission momentOfCooperateDelegateMission = _1 as MomentOfCooperateDelegateMission;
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
			MomentOfAssistDelegateMission momentOfAssistDelegateMission = _1 as MomentOfAssistDelegateMission;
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
			MomentOfSharedArenaBattle momentOfSharedArenaBattle = _1 as MomentOfSharedArenaBattle;
			ProMomentOfSharedArenaBattle message4 = new ProMomentOfSharedArenaBattle
			{
				ReportInfo = _0024jVb(momentOfSharedArenaBattle.ReportInfo)
			};
			proGuildMomentInfo.MomentInfo = message4.ToByteArray();
			break;
		}
		case GuildMomentType.SystemLog:
		{
			MomentOfSystemLog momentOfSystemLog = _1 as MomentOfSystemLog;
			ProMomentOfSystemLog message3 = new ProMomentOfSystemLog
			{
				LogInfo = _0024gAB(momentOfSystemLog.LogInfo)
			};
			proGuildMomentInfo.MomentInfo = message3.ToByteArray();
			break;
		}
		case GuildMomentType.PeakArenaBattleShared:
		{
			MomentOfSharedPeakArenaBattle momentOfSharedPeakArenaBattle = _1 as MomentOfSharedPeakArenaBattle;
			ProMomentOfSharedPeakArenaBattle message2 = new ProMomentOfSharedPeakArenaBattle
			{
				ReportInfo = _0024ScB(momentOfSharedPeakArenaBattle.ReportInfo)
			};
			proGuildMomentInfo.MomentInfo = message2.ToByteArray();
			break;
		}
		case GuildMomentType.CommonBattleReportShared:
		{
			MomentOfSharedBattleReportCommon momentOfSharedBattleReportCommon = _1 as MomentOfSharedBattleReportCommon;
			ProMomentOfSharedBattleReportCommon message = new ProMomentOfSharedBattleReportCommon
			{
				ReportInfo = _0024wAB(momentOfSharedBattleReportCommon.ReportInfo)
			};
			proGuildMomentInfo.MomentInfo = message.ToByteArray();
			break;
		}
		}
		return proGuildMomentInfo;
	}

	public static GuildMissionInfo _0024EAB(ProGuildMissionInfo _1)
	{
		GuildMissionInfo guildMissionInfo = new GuildMissionInfo();
		guildMissionInfo.MissionId = _1.MissionId;
		guildMissionInfo.EndTime = new DateTime(_1.EndTime);
		guildMissionInfo.IsCompleted = _1.IsCompleted;
		guildMissionInfo.FromScheduleId = _1.FromScheduleId;
		guildMissionInfo.CompleteCondProgress.AddRange(_1.CompleteCondProgress);
		guildMissionInfo.GetRewardMembers.AddRange(_1.GetRewardMembers);
		return guildMissionInfo;
	}

	public static ProGuildMissionInfo _0024fAB(GuildMissionInfo _1)
	{
		ProGuildMissionInfo proGuildMissionInfo = new ProGuildMissionInfo();
		proGuildMissionInfo.MissionId = _1.MissionId;
		proGuildMissionInfo.EndTime = _1.EndTime.Ticks;
		proGuildMissionInfo.IsCompleted = _1.IsCompleted;
		proGuildMissionInfo.FromScheduleId = _1.FromScheduleId;
		proGuildMissionInfo.CompleteCondProgress.AddRange(_1.CompleteCondProgress);
		proGuildMissionInfo.GetRewardMembers.AddRange(_1.GetRewardMembers);
		return proGuildMissionInfo;
	}

	public static GuildLogInfo _0024FAB(ProGuildLogInfo _1)
	{
		GuildLogInfo guildLogInfo = new GuildLogInfo();
		guildLogInfo.m_modeId = _1.ModeId;
		guildLogInfo.m_time = new DateTime(_1.Time);
		guildLogInfo.m_params.AddRange(_1.Params);
		return guildLogInfo;
	}

	public static ProGuildLogInfo _0024gAB(GuildLogInfo _1)
	{
		ProGuildLogInfo proGuildLogInfo = new ProGuildLogInfo();
		proGuildLogInfo.ModeId = _1.m_modeId;
		proGuildLogInfo.Time = _1.m_time.Ticks;
		proGuildLogInfo.Params.AddRange(_1.m_params);
		return proGuildLogInfo;
	}

	public static GuildExpeditionFightInfo _0024GAB(ProGuildExpeditionFightInfo _1)
	{
		GuildExpeditionFightInfo guildExpeditionFightInfo = new GuildExpeditionFightInfo();
		guildExpeditionFightInfo.Fight = _1.Fight;
		guildExpeditionFightInfo.UserId = _1.UserId;
		guildExpeditionFightInfo.Characters.AddRange(_1.Characters);
		return guildExpeditionFightInfo;
	}

	public static ProGuildExpeditionFightInfo _0024hAB(GuildExpeditionFightInfo _1)
	{
		ProGuildExpeditionFightInfo proGuildExpeditionFightInfo = new ProGuildExpeditionFightInfo();
		proGuildExpeditionFightInfo.Fight = _1.Fight;
		proGuildExpeditionFightInfo.UserId = _1.UserId;
		proGuildExpeditionFightInfo.Characters.AddRange(_1.Characters);
		return proGuildExpeditionFightInfo;
	}

	public static ExpeditionBossInfo _0024HAB(ProExpeditionInfo _1)
	{
		ExpeditionBossInfo expeditionBossInfo = new ExpeditionBossInfo
		{
			BossId = _1.BossId,
			Fight = _1.Fight,
			FightStartTime = new DateTime(_1.FightStartTime)
		};
		expeditionBossInfo.GetRewardMembers.AddRange(_1.GetRewardMembers);
		expeditionBossInfo.FightMemebers.AddRange(_1.FightMemebers);
		foreach (ProGuildExpeditionFightInfo item in _1.Record)
		{
			expeditionBossInfo.ExpeditionFightRecords.Add(_0024GAB(item));
		}
		return expeditionBossInfo;
	}

	public static ProExpeditionInfo _0024iAB(ExpeditionBossInfo _1)
	{
		ProExpeditionInfo proExpeditionInfo = new ProExpeditionInfo
		{
			BossId = _1.BossId,
			Fight = _1.Fight,
			FightStartTime = _1.FightStartTime.Ticks
		};
		proExpeditionInfo.GetRewardMembers.AddRange(_1.GetRewardMembers);
		proExpeditionInfo.FightMemebers.AddRange(_1.FightMemebers);
		foreach (GuildExpeditionFightInfo expeditionFightRecord in _1.ExpeditionFightRecords)
		{
			proExpeditionInfo.Record.Add(_0024hAB(expeditionFightRecord));
		}
		return proExpeditionInfo;
	}

	public static GuildExpeditionActivityInfo _0024IAB(ProGuildExpeditionActivityInfo _1)
	{
		GuildExpeditionActivityInfo guildExpeditionActivityInfo = new GuildExpeditionActivityInfo();
		foreach (ProExpeditionInfo expedtionInfo in _1.ExpedtionInfos)
		{
			guildExpeditionActivityInfo.ExpedtionInfos.Add(_0024HAB(expedtionInfo));
		}
		guildExpeditionActivityInfo.BossGroupId = _1.BossGroupId;
		guildExpeditionActivityInfo.BossLevelId = _1.BossLevelId;
		return guildExpeditionActivityInfo;
	}

	public static ProGuildExpeditionActivityInfo _0024jAB(GuildExpeditionActivityInfo _1)
	{
		ProGuildExpeditionActivityInfo proGuildExpeditionActivityInfo = new ProGuildExpeditionActivityInfo();
		foreach (ExpeditionBossInfo expedtionInfo in _1.ExpedtionInfos)
		{
			proGuildExpeditionActivityInfo.ExpedtionInfos.Add(_0024iAB(expedtionInfo));
		}
		proGuildExpeditionActivityInfo.BossGroupId = _1.BossGroupId;
		proGuildExpeditionActivityInfo.BossLevelId = _1.BossLevelId;
		return proGuildExpeditionActivityInfo;
	}

	public static GuildActivityInfo _0024JAB(ProGuildActivityInfo _1)
	{
		GuildActivityInfo guildActivityInfo = null;
		if (_1.ExpeditionInfo != null)
		{
			guildActivityInfo = _0024IAB(_1.ExpeditionInfo);
		}
		guildActivityInfo.ActivityId = _1.ActivityId;
		guildActivityInfo.StartTime = new DateTime(_1.StartTime);
		guildActivityInfo.EndTime = new DateTime(_1.EndTime);
		guildActivityInfo.ActivityType = (GuildActivityType)_1.ActivityType;
		guildActivityInfo.InstanceId = _1.InstanceId;
		return guildActivityInfo;
	}

	public static ProGuildActivityInfo _0024kAB(GuildActivityInfo _1)
	{
		ProGuildActivityInfo proGuildActivityInfo = new ProGuildActivityInfo();
		proGuildActivityInfo.ActivityType = (int)_1.ActivityType;
		proGuildActivityInfo.ActivityId = _1.ActivityId;
		proGuildActivityInfo.StartTime = _1.StartTime.Ticks;
		proGuildActivityInfo.EndTime = _1.EndTime.Ticks;
		proGuildActivityInfo.InstanceId = _1.InstanceId;
		if (_1.ActivityType == GuildActivityType.GuildActivityType_ExpeditionFight)
		{
			GuildExpeditionActivityInfo guildExpeditionActivityInfo = _1 as GuildExpeditionActivityInfo;
			proGuildActivityInfo.ExpeditionInfo = _0024jAB(guildExpeditionActivityInfo);
		}
		return proGuildActivityInfo;
	}

	public static GuildRedPointInfo _0024KAB(ProGuildRedPointInfo _1)
	{
		GuildRedPointInfo guildRedPointInfo = null;
		guildRedPointInfo = ((_1.RedPointType != 3) ? new GuildRedPointInfo() : _0024LAB(_1.MissionInfo));
		guildRedPointInfo.RedPointType = (GuildRedPointType)_1.RedPointType;
		guildRedPointInfo.DataSectionId = (GuildDataSectionId)_1.GuildDataSectionId;
		return guildRedPointInfo;
	}

	public static ProGuildRedPointInfo _0024lAB(GuildRedPointInfo _1)
	{
		ProGuildRedPointInfo proGuildRedPointInfo = new ProGuildRedPointInfo
		{
			RedPointType = (int)_1.RedPointType,
			GuildDataSectionId = (int)_1.DataSectionId
		};
		switch (_1.RedPointType)
		{
		case GuildRedPointType.PushlishDelegateMission:
			proGuildRedPointInfo.MissionInfo = _0024mAB(_1 as GuildRedPointPushlishDelegateMissionInfo);
			break;
		}
		return proGuildRedPointInfo;
	}

	public static GuildRedPointPushlishDelegateMissionInfo _0024LAB(ProGuildRedPointPushlishDelegateMissionInfo _1)
	{
		return new GuildRedPointPushlishDelegateMissionInfo
		{
			DelegateMissionId = _1.DelegateMissionId,
			PushlishUserId = _1.PushlishUserId
		};
	}

	public static ProGuildRedPointPushlishDelegateMissionInfo _0024mAB(GuildRedPointPushlishDelegateMissionInfo _1)
	{
		return new ProGuildRedPointPushlishDelegateMissionInfo
		{
			DelegateMissionId = _1.DelegateMissionId,
			PushlishUserId = _1.PushlishUserId
		};
	}

	public static GuildInviteInfo _0024MAB(ProGuildInviteInfo _1)
	{
		return new GuildInviteInfo
		{
			GuildId = _1.GuildId,
			ExpiredTime = new DateTime(_1.ExpiredTime)
		};
	}

	public static ProGuildInviteInfo _0024nAB(GuildInviteInfo _1)
	{
		return new ProGuildInviteInfo
		{
			GuildId = _1.GuildId,
			ExpiredTime = _1.ExpiredTime.Ticks
		};
	}

	public static GuildConveneOperationalActivityInfo _0024NAB(ProGuildConveneOperationalActivityInfo _1)
	{
		return new GuildConveneOperationalActivityInfo
		{
			ActivityId = _1.ActivityId,
			ActivityInsId = _1.ActivityInsId,
			Contribution = _1.Contribution
		};
	}

	public static ProGuildConveneOperationalActivityInfo _0024oAB(GuildConveneOperationalActivityInfo _1)
	{
		return new ProGuildConveneOperationalActivityInfo
		{
			ActivityId = _1.ActivityId,
			ActivityInsId = _1.ActivityInsId,
			Contribution = _1.Contribution
		};
	}

	public static GuildTalentStatusInfo _0024OAB(ProGuildTalentStatusInfo _1)
	{
		return new GuildTalentStatusInfo
		{
			m_talentId = _1.TalentID,
			m_level = _1.Level,
			m_experience = _1.Experience
		};
	}

	public static ProGuildTalentStatusInfo _0024pAB(GuildTalentStatusInfo _1)
	{
		return new ProGuildTalentStatusInfo
		{
			TalentID = _1.m_talentId,
			Level = _1.m_level,
			Experience = _1.m_experience
		};
	}

	public static GuildBattleReportAttackerInfo _0024PAB(ProGuildBattleReportAttackerInfo _1)
	{
		GuildBattleReportAttackerInfo guildBattleReportAttackerInfo = new GuildBattleReportAttackerInfo();
		_0024MYb(_1.SimpleInfo, guildBattleReportAttackerInfo);
		guildBattleReportAttackerInfo.Score = _1.Score;
		return guildBattleReportAttackerInfo;
	}

	public static ProGuildBattleReportAttackerInfo _0024qAB(GuildBattleReportAttackerInfo _1)
	{
		return new ProGuildBattleReportAttackerInfo
		{
			SimpleInfo = _0024nYb(_1),
			Score = _1.Score
		};
	}

	public static GuildBattleReportInfo _0024QAB(ProGuildBattleReportInfo _1)
	{
		return new GuildBattleReportInfo
		{
			InstanceId = _1.InstanceId,
			CreateTime = _1.CreateTime,
			BattleReportVersion = _1.BattleReportVersion,
			GuildId = _1.GuildId,
			BattleType = (GuildBattleReportBattleType)_1.BattleType,
			BattleSceneId = _1.BattleSceneId,
			AttackerInfo = _0024PAB(_1.AttackerInfo),
			DefenderName = _1.DefenderName,
			DefenderGuildName = _1.DefenderGuildName
		};
	}

	public static ProGuildBattleReportInfo _0024rAB(GuildBattleReportInfo _1)
	{
		return new ProGuildBattleReportInfo
		{
			InstanceId = _1.InstanceId,
			CreateTime = _1.CreateTime,
			BattleReportVersion = _1.BattleReportVersion,
			GuildId = _1.GuildId,
			BattleType = (int)_1.BattleType,
			BattleSceneId = _1.BattleSceneId,
			AttackerInfo = _0024qAB(_1.AttackerInfo),
			DefenderName = _1.DefenderName,
			DefenderGuildName = _1.DefenderGuildName
		};
	}

	public static GuildBattleSeasonRecordGuildInfo _0024RAB(ProGuildBattleSeasonRecordGuildInfo _1)
	{
		return new GuildBattleSeasonRecordGuildInfo
		{
			GuildId = _1.GuildId,
			GuildName = _1.GuildName,
			Distance = _1.Distance,
			Chairman = _0024mYb(_1.Chairman)
		};
	}

	public static ProGuildBattleSeasonRecordGuildInfo _0024sAB(GuildBattleSeasonRecordGuildInfo _1)
	{
		return new ProGuildBattleSeasonRecordGuildInfo
		{
			GuildId = _1.GuildId,
			GuildName = _1.GuildName,
			Distance = _1.Distance,
			Chairman = _0024nYb(_1.Chairman)
		};
	}

	public static GuildBattleSeasonRecord _0024SAB(ProGuildBattleSeasonRecord _1)
	{
		GuildBattleSeasonRecord guildBattleSeasonRecord = new GuildBattleSeasonRecord();
		guildBattleSeasonRecord.SeasonId = _1.SeasonId;
		guildBattleSeasonRecord.SeasonStartDate = _1.SeasonStartDate;
		foreach (ProGuildBattleSeasonRecordGuildInfo guildInfo in _1.GuildInfos)
		{
			guildBattleSeasonRecord.GuildInfos.Add(_0024RAB(guildInfo));
		}
		return guildBattleSeasonRecord;
	}

	public static ProGuildBattleSeasonRecord _0024tAB(GuildBattleSeasonRecord _1)
	{
		ProGuildBattleSeasonRecord proGuildBattleSeasonRecord = new ProGuildBattleSeasonRecord();
		proGuildBattleSeasonRecord.SeasonId = _1.SeasonId;
		proGuildBattleSeasonRecord.SeasonStartDate = _1.SeasonStartDate;
		foreach (GuildBattleSeasonRecordGuildInfo guildInfo in _1.GuildInfos)
		{
			proGuildBattleSeasonRecord.GuildInfos.Add(_0024sAB(guildInfo));
		}
		return proGuildBattleSeasonRecord;
	}

	public static GuildBattleStageRecordGuildInfo _0024TAB(ProGuildBattleStageRecordGuildInfo _1)
	{
		return new GuildBattleStageRecordGuildInfo
		{
			GuildId = _1.GuildId,
			GuildName = _1.GuildName,
			Chairman = _0024mYb(_1.Chairman),
			Score = _1.Score,
			Distance = _1.Distance,
			LastDistance = _1.LastDistance
		};
	}

	public static ProGuildBattleStageRecordGuildInfo _0024uAB(GuildBattleStageRecordGuildInfo _1)
	{
		return new ProGuildBattleStageRecordGuildInfo
		{
			GuildId = _1.GuildId,
			GuildName = _1.GuildName,
			Chairman = _0024nYb(_1.Chairman),
			Score = _1.Score,
			Distance = _1.Distance,
			LastDistance = _1.LastDistance
		};
	}

	public static GuildBattleStageRecordInfo _0024UAB(ProGuildBattleStageRecordInfo _1)
	{
		GuildBattleStageRecordInfo guildBattleStageRecordInfo = new GuildBattleStageRecordInfo();
		guildBattleStageRecordInfo.Stage = (GuildBattleStage)_1.Stage;
		foreach (ProGuildBattleStageRecordGuildInfo guildInfo in _1.GuildInfos)
		{
			guildBattleStageRecordInfo.GuildInfos.Add(_0024TAB(guildInfo));
		}
		return guildBattleStageRecordInfo;
	}

	public static ProGuildBattleStageRecordInfo _0024vAB(GuildBattleStageRecordInfo _1)
	{
		ProGuildBattleStageRecordInfo proGuildBattleStageRecordInfo = new ProGuildBattleStageRecordInfo();
		proGuildBattleStageRecordInfo.Stage = (int)_1.Stage;
		foreach (GuildBattleStageRecordGuildInfo guildInfo in _1.GuildInfos)
		{
			proGuildBattleStageRecordInfo.GuildInfos.Add(_0024uAB(guildInfo));
		}
		return proGuildBattleStageRecordInfo;
	}

	public static BattleReportSharedCommonInfo _0024VAB(ProBattleReportSharedCommonInfo _1)
	{
		return new BattleReportSharedCommonInfo
		{
			InstanceId = _1.InstanceId,
			CreateTime = _1.CreateTime,
			BattleReportVersion = _1.BattleReportVersion,
			AttackerInfo = _0024mYb(_1.AttackerInfo),
			DefenderInfo = _0024mYb(_1.DefenderInfo),
			BattleType = (BattleType)_1.BattleType,
			WinnerUserId = _1.WinnerUserId
		};
	}

	public static ProBattleReportSharedCommonInfo _0024wAB(BattleReportSharedCommonInfo _1)
	{
		return new ProBattleReportSharedCommonInfo
		{
			InstanceId = _1.InstanceId,
			CreateTime = _1.CreateTime,
			BattleReportVersion = _1.BattleReportVersion,
			AttackerInfo = _0024nYb(_1.AttackerInfo),
			DefenderInfo = _0024nYb(_1.DefenderInfo),
			BattleType = (int)_1.BattleType,
			WinnerUserId = _1.WinnerUserId
		};
	}

	private static T _0024WAB<T>(ProHomeBuilding _1) where T : HomeBuilding, new()
	{
		T val = new T();
		val.InitFromGenerics(_1.Id, _1.Level, new DateTime(_1.LevelUpEndTime));
		return val;
	}

	private static ProFlowerPoolInfo _0024xAB(FlowerPoolHomeBuilding _1)
	{
		ProFlowerPoolInfo proFlowerPoolInfo = new ProFlowerPoolInfo();
		proFlowerPoolInfo.ProcessingUnlockNode = _1.ProcessingUnlockNode;
		proFlowerPoolInfo.UnlockEndTime = _1.ProcessingUnlockNodeEndTime.Ticks;
		proFlowerPoolInfo.UnlockNodes.AddRange(_1.UnlockNodes);
		return proFlowerPoolInfo;
	}

	private static FlowerPoolHomeBuilding _0024XAB(ProHomeBuilding _1, ProFlowerPoolInfo _1)
	{
		FlowerPoolHomeBuilding flowerPoolHomeBuilding = new FlowerPoolHomeBuilding(_1.Id, _1.Level, new DateTime(_1.LevelUpEndTime));
		flowerPoolHomeBuilding.InitSelfData(_1.ProcessingUnlockNode, new DateTime(_1.UnlockEndTime), _1.UnlockNodes);
		return flowerPoolHomeBuilding;
	}

	private static ProCookingInfo _0024yAB(CookingHomeBuilding _1)
	{
		ProCookingInfo proCookingInfo = new ProCookingInfo();
		foreach (FoodInfo foodInfo in _1.FoodInfos)
		{
			ProFoodInfo proFoodInfo = new ProFoodInfo
			{
				Id = foodInfo.Id,
				KnackCount = foodInfo.KnackCount,
				IsPreviousUnlockedDelicious = foodInfo.IsPreviousUnlockedDelicious
			};
			foreach (HomeCookingSeasoningType correctSelectSeasoning in _1.GetCorrectSelectSeasonings(foodInfo.Id))
			{
				proFoodInfo.CorrectSelectSeasoningIds.Add((int)correctSelectSeasoning);
			}
			proCookingInfo.FoodInfos.Add(proFoodInfo);
		}
		proCookingInfo.UnlockFoodIds.AddRange(_1.UnlockFoodIds);
		foreach (HomeCookingSeasoningType item in _1.GetAllUnlockSeasoning())
		{
			proCookingInfo.UnlockSeasonings.Add((int)item);
		}
		proCookingInfo.DailyCookingDeliciousCount = _1.GetDailyCookingDeliciousCount();
		return proCookingInfo;
	}

	private static CookingHomeBuilding _0024YAB(ProHomeBuilding _1, ProCookingInfo _1)
	{
		CookingHomeBuilding cookingHomeBuilding = new CookingHomeBuilding(_1.Id, _1.Level, new DateTime(_1.LevelUpEndTime));
		List<FoodInfo> list = new List<FoodInfo>();
		List<HomeCookingSeasoningType> list2 = new List<HomeCookingSeasoningType>();
		foreach (ProFoodInfo foodInfo2 in _1.FoodInfos)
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
		_1.CookingInfo.UnlockSeasonings.ForEach((int item) =>
		{
			unlockSeasonings.Add((HomeCookingSeasoningType)item);
		});
		cookingHomeBuilding.InitSelfData(list, _1.UnlockFoodIds, unlockSeasonings, _1.DailyCookingDeliciousCount, DateTime.MaxValue);
		return cookingHomeBuilding;
	}

	private static ProHomeBuildingPlantInfo _0024zAB(PlantHomeBuilding _1)
	{
		ProHomeBuildingPlantInfo proHomeBuildingPlantInfo = new ProHomeBuildingPlantInfo();
		proHomeBuildingPlantInfo.PlantInfos.AddRange(_0024cbB(_1.GetPlants()));
		proHomeBuildingPlantInfo.SeedEvents.AddRange(_0024abB(_1.GetSeedEventInfos()));
		return proHomeBuildingPlantInfo;
	}

	private static PlantHomeBuilding _0024ZAB(ProHomeBuilding _1, ProHomeBuildingPlantInfo _1)
	{
		PlantHomeBuilding plantHomeBuilding = new PlantHomeBuilding(_1.Id, _1.Level, new DateTime(_1.LevelUpEndTime));
		plantHomeBuilding.InitPlantsData(_0024dbB(_1.PlantInfos));
		plantHomeBuilding.AddSeedEvent(_0024AbB(_1.SeedEvents));
		return plantHomeBuilding;
	}

	public static IEnumerable<ProHomePlantSeedEventInfo> _0024abB(IEnumerable<PlantSeedEventInfo> _1)
	{
		List<ProHomePlantSeedEventInfo> list = new List<ProHomePlantSeedEventInfo>();
		foreach (PlantSeedEventInfo item in _1)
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

	public static IEnumerable<PlantSeedEventInfo> _0024AbB(IEnumerable<ProHomePlantSeedEventInfo> _1)
	{
		List<PlantSeedEventInfo> list = new List<PlantSeedEventInfo>();
		foreach (ProHomePlantSeedEventInfo item in _1)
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

	public static ProHomeBuilding _0024bbB(HomeBuilding _1)
	{
		ProHomeBuilding proHomeBuilding = new ProHomeBuilding
		{
			Id = _1.Id,
			BuildingType = (int)_1.GetBuildingType(),
			Level = _1.Level,
			LevelUpEndTime = _1.LevelUpEndTime.Ticks
		};
		switch (_1.BuildingType)
		{
		case HomeBuildingType.HomeBuildingType_FlowerPool:
			proHomeBuilding.FlowerPoolInfo = _0024xAB(_1 as FlowerPoolHomeBuilding);
			break;
		case HomeBuildingType.HomeBuildingType_Plant:
			proHomeBuilding.PlantInfo = _0024zAB(_1 as PlantHomeBuilding);
			break;
		case HomeBuildingType.HomeBuildingType_Cook:
			proHomeBuilding.CookingInfo = _0024yAB(_1 as CookingHomeBuilding);
			break;
		case HomeBuildingType.HomeBuildingType_Travel:
			proHomeBuilding.TravelInfo = _0024GbB(_1 as TravelHomeBuilding);
			break;
		default:
			DebugUtility._0024Pdb("HomePBTransformer ToPB failed, type={0}, not found", _1.BuildingType);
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

	public static HomeBuilding _0024BbB(ProHomeBuilding _1)
	{
		HomeBuilding result = null;
		HomeBuildingType buildingType = (HomeBuildingType)_1.BuildingType;
		switch (buildingType)
		{
		case HomeBuildingType.HomeBuildingType_FlowerPool:
			result = _0024XAB(_1, _1.FlowerPoolInfo);
			break;
		case HomeBuildingType.HomeBuildingType_Plant:
			result = _0024ZAB(_1, _1.PlantInfo);
			break;
		case HomeBuildingType.HomeBuildingType_Cook:
			result = _0024YAB(_1, _1.CookingInfo);
			break;
		case HomeBuildingType.HomeBuildingType_WareHouse:
			result = _0024WAB<WareHouseHomeBuilding>(_1);
			break;
		case HomeBuildingType.HomeBuildingType_Store:
			result = _0024WAB<StoreHomeBuilding>(_1);
			break;
		case HomeBuildingType.HomeBuildingType_Regret:
			result = _0024WAB<RegretHomeBuilding>(_1);
			break;
		case HomeBuildingType.HomeBuildingType_SecretsDailySweep:
			result = _0024WAB<SecretsDailySweepHomeBuilding>(_1);
			break;
		case HomeBuildingType.HomeBuildingType_DelegateMission:
			result = _0024WAB<DelegateMissionHomeBuilding>(_1);
			break;
		case HomeBuildingType.HomeBuildingType_Prestige:
			result = _0024WAB<PrestigeHomeBuilding>(_1);
			break;
		case HomeBuildingType.HomeBuildingType_Mountain:
			result = _0024WAB<MountainHomeBuilding>(_1);
			break;
		case HomeBuildingType.HomeBuildingType_Travel:
			result = _0024hbB(_1, _1.TravelInfo);
			break;
		default:
			DebugUtility._0024Pdb("HomePBTransformer fromPB failed, type={0}, not found", buildingType);
			break;
		case HomeBuildingType.HomeBuildingType_None:
			break;
		}
		return result;
	}

	public static IEnumerable<ProHomePlantInfo> _0024cbB(IEnumerable<PlantInfo> _1)
	{
		List<ProHomePlantInfo> list = new List<ProHomePlantInfo>();
		foreach (PlantInfo item2 in _1)
		{
			ProHomePlantInfo item = _0024CbB(item2);
			list.Add(item);
		}
		return list;
	}

	public static ProHomePlantInfo _0024CbB(PlantInfo _1)
	{
		ProHomePlantInfo proHomePlantInfo = new ProHomePlantInfo();
		proHomePlantInfo.BuildingId = _1.BuildingId;
		proHomePlantInfo.Index = _1.Index;
		proHomePlantInfo.SeedId = _1.SeedId;
		proHomePlantInfo.StartTime = _1.StartTime;
		proHomePlantInfo.RipenTime = _1.RipenTime;
		proHomePlantInfo.AssistMembers.AddRange(_1.AssistMembers);
		return proHomePlantInfo;
	}

	public static List<PlantInfo> _0024dbB(List<ProHomePlantInfo> _1)
	{
		List<PlantInfo> list = new List<PlantInfo>();
		foreach (ProHomePlantInfo item in _1)
		{
			PlantInfo plantInfo = new PlantInfo(item.BuildingId, item.Index, item.SeedId, new DateTime(item.StartTime), new DateTime(item.RipenTime));
			plantInfo.AssistMembers.AddRange(item.AssistMembers);
			list.Add(plantInfo);
		}
		return list;
	}

	public static ProHomeSceneCustsomizeObjectInfo _0024DbB(HomeSceneCustsomizeObjectInfo _1)
	{
		return new ProHomeSceneCustsomizeObjectInfo
		{
			CustomizeObjectType = (int)_1.CustomizeObjectType,
			CustomizeObjectId = _1.CustomizeObjectId,
			HasGift = _1.HasGift
		};
	}

	public static HomeSceneCustsomizeObjectInfo _0024ebB(ProHomeSceneCustsomizeObjectInfo _1)
	{
		return new HomeSceneCustsomizeObjectInfo
		{
			CustomizeObjectType = (HomeSceneCustsomizeObjectType)_1.CustomizeObjectType,
			CustomizeObjectId = _1.CustomizeObjectId,
			HasGift = _1.HasGift
		};
	}

	public static ProMusicGameSongPlayResult _0024EbB(MusicGameSongPlayResult _1)
	{
		return new ProMusicGameSongPlayResult
		{
			SongConfId = _1.SongId,
			BatterCount = _1.BatterCount,
			BlowCount = _1.BlowCount,
			Evaluation = _1.Evaluation,
			Score = _1.Score
		};
	}

	public static MusicGameSongPlayResult _0024fbB(ProMusicGameSongPlayResult _1)
	{
		return new MusicGameSongPlayResult
		{
			SongId = _1.SongConfId,
			BatterCount = _1.BatterCount,
			BlowCount = _1.BlowCount,
			Evaluation = _1.Evaluation,
			Score = _1.Score
		};
	}

	public static ProMusicGameSongInfo _0024FbB(MusicGameSongInfo _1)
	{
		return new ProMusicGameSongInfo
		{
			SongId = _1.SongId,
			CurrScore = _1.CurrScore,
			HighestScore = _1.HighestScore
		};
	}

	public static MusicGameSongInfo _0024gbB(ProMusicGameSongInfo _1)
	{
		return new MusicGameSongInfo
		{
			SongId = _1.SongId,
			CurrScore = _1.CurrScore,
			HighestScore = _1.HighestScore
		};
	}

	public static ProHomeBuildingTravelInfo _0024GbB(TravelHomeBuilding _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProHomeBuildingTravelInfo proHomeBuildingTravelInfo = new ProHomeBuildingTravelInfo();
		foreach (HomeTravelInfo travelInfo in _1.GetTravelInfos())
		{
			proHomeBuildingTravelInfo.Travels.Add(_0024HbB(travelInfo));
		}
		proHomeBuildingTravelInfo.Characters.AddRange(_0024JbB(_1.GetCharacterInfos()));
		proHomeBuildingTravelInfo.Citys.AddRange(_0024KbB(_1.GetCityInfos()));
		proHomeBuildingTravelInfo.Notes.AddRange(_0024LbB(_1.GetNoteInfos()));
		proHomeBuildingTravelInfo.AchievementInfos.AddRange(_0024MbB(_1.GetAchievementInfos()));
		foreach (HomeTravelHistoryInfo travelHistory in _1.m_travelHistorys)
		{
			proHomeBuildingTravelInfo.TravelHistorys.Add(_0024NbB(travelHistory));
		}
		return proHomeBuildingTravelInfo;
	}

	public static TravelHomeBuilding _0024hbB(ProHomeBuilding _1, ProHomeBuildingTravelInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		TravelHomeBuilding travelHomeBuilding = new TravelHomeBuilding(_1.Id, _1.Level, new DateTime(_1.LevelUpEndTime));
		foreach (ProHomeTravelInfo travel in _1.Travels)
		{
			travelHomeBuilding.m_delegates.Add(_0024ibB(travel));
		}
		travelHomeBuilding.m_characters.AddRange(_0024kbB(_1.Characters));
		travelHomeBuilding.m_citys.AddRange(_0024lbB(_1.Citys));
		travelHomeBuilding.m_notes.AddRange(_0024mbB(_1.Notes));
		travelHomeBuilding.m_achievements.AddRange(_0024nbB(_1.AchievementInfos));
		foreach (ProHomeTravelHistoryInfo travelHistory in _1.TravelHistorys)
		{
			travelHomeBuilding.m_travelHistorys.Add(_0024obB(travelHistory));
		}
		return travelHomeBuilding;
	}

	public static ProHomeTravelInfo _0024HbB(HomeTravelInfo _1)
	{
		ProHomeTravelInfo proHomeTravelInfo = new ProHomeTravelInfo();
		proHomeTravelInfo.CityId = _1.CityId;
		proHomeTravelInfo.CharacterIds.AddRange(_1.CharacterIds);
		proHomeTravelInfo.StartTime = _1.StartTime.Ticks;
		proHomeTravelInfo.EndTime = _1.EndTime.Ticks;
		proHomeTravelInfo.EventIds.AddRange(_1.EventIds);
		proHomeTravelInfo.EventTextProcesses.AddRange(_0024IbB(_1.EventTextProcesses));
		foreach (KeyValuePair<int, bool> completeAchievementId in _1.CompleteAchievementIds)
		{
			proHomeTravelInfo.CompleteAchievementIds.Add(_0024KYb(completeAchievementId));
		}
		proHomeTravelInfo.CustomId = _1.CustomId;
		proHomeTravelInfo.FoodIds.AddRange(_1.FoodIds);
		return proHomeTravelInfo;
	}

	public static HomeTravelInfo _0024ibB(ProHomeTravelInfo _1)
	{
		HomeTravelInfo homeTravelInfo = new HomeTravelInfo();
		homeTravelInfo.CityId = _1.CityId;
		homeTravelInfo.CharacterIds.AddRange(_1.CharacterIds);
		homeTravelInfo.StartTime = new DateTime(_1.StartTime);
		homeTravelInfo.EndTime = new DateTime(_1.EndTime);
		homeTravelInfo.EventIds.AddRange(_1.EventIds);
		homeTravelInfo.EventTextProcesses.AddRange(_0024jbB(_1.EventTextProcesses));
		foreach (ProInt2BoolPair completeAchievementId in _1.CompleteAchievementIds)
		{
			homeTravelInfo.CompleteAchievementIds.Add(completeAchievementId.Key, completeAchievementId.Value);
		}
		homeTravelInfo.CustomId = _1.CustomId;
		homeTravelInfo.FoodIds.AddRange(_1.FoodIds);
		return homeTravelInfo;
	}

	public static IEnumerable<ProHomeTravelEventTextProcessInfo> _0024IbB(IEnumerable<HomeTravelEventTextProcess> _1)
	{
		List<ProHomeTravelEventTextProcessInfo> list = new List<ProHomeTravelEventTextProcessInfo>();
		foreach (HomeTravelEventTextProcess item in _1)
		{
			ProHomeTravelEventTextProcessInfo proHomeTravelEventTextProcessInfo = new ProHomeTravelEventTextProcessInfo();
			proHomeTravelEventTextProcessInfo.TextId = item.TextId;
			proHomeTravelEventTextProcessInfo.EndTime = item.EndTime.Ticks;
			proHomeTravelEventTextProcessInfo.IsCompleted = item.IsCompleted;
			list.Add(proHomeTravelEventTextProcessInfo);
		}
		return list;
	}

	public static IEnumerable<HomeTravelEventTextProcess> _0024jbB(IEnumerable<ProHomeTravelEventTextProcessInfo> _1)
	{
		List<HomeTravelEventTextProcess> list = new List<HomeTravelEventTextProcess>();
		foreach (ProHomeTravelEventTextProcessInfo item in _1)
		{
			HomeTravelEventTextProcess homeTravelEventTextProcess = new HomeTravelEventTextProcess();
			homeTravelEventTextProcess.TextId = item.TextId;
			homeTravelEventTextProcess.EndTime = new DateTime(item.EndTime);
			homeTravelEventTextProcess.IsCompleted = item.IsCompleted;
			list.Add(homeTravelEventTextProcess);
		}
		return list;
	}

	public static IEnumerable<ProHomeTravelCharacterInfo> _0024JbB(IEnumerable<HomeTravelCharacterInfo> _1)
	{
		List<ProHomeTravelCharacterInfo> list = new List<ProHomeTravelCharacterInfo>();
		foreach (HomeTravelCharacterInfo item in _1)
		{
			ProHomeTravelCharacterInfo proHomeTravelCharacterInfo = new ProHomeTravelCharacterInfo();
			proHomeTravelCharacterInfo.CharacterId = item.CharacterId;
			proHomeTravelCharacterInfo.Level = item.Level;
			proHomeTravelCharacterInfo.Exp = item.Exp;
			proHomeTravelCharacterInfo.DailyMission = item.DailyMission;
			proHomeTravelCharacterInfo.DailyReceivedGiftCount = item.DailyReceivedGiftCount;
			foreach (KeyValuePair<int, int> item2 in item.ReceivedGiftStatisticalInfo)
			{
				proHomeTravelCharacterInfo.ReceivedGiftStatisticalInfo.Add(_0024kYb(item2));
			}
			proHomeTravelCharacterInfo.ReceivedLevelRewards.AddRange(item.ReceivedLevelRewards);
			list.Add(proHomeTravelCharacterInfo);
		}
		return list;
	}

	public static IEnumerable<HomeTravelCharacterInfo> _0024kbB(IEnumerable<ProHomeTravelCharacterInfo> _1)
	{
		List<HomeTravelCharacterInfo> list = new List<HomeTravelCharacterInfo>();
		foreach (ProHomeTravelCharacterInfo item in _1)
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

	public static IEnumerable<ProHomeTravelCityInfo> _0024KbB(IEnumerable<HomeTravelCityInfo> _1)
	{
		List<ProHomeTravelCityInfo> list = new List<ProHomeTravelCityInfo>();
		foreach (HomeTravelCityInfo item in _1)
		{
			ProHomeTravelCityInfo proHomeTravelCityInfo = new ProHomeTravelCityInfo();
			proHomeTravelCityInfo.CityId = item.CityId;
			proHomeTravelCityInfo.Level = item.Level;
			proHomeTravelCityInfo.Exp = item.Exp;
			list.Add(proHomeTravelCityInfo);
		}
		return list;
	}

	public static IEnumerable<HomeTravelCityInfo> _0024lbB(IEnumerable<ProHomeTravelCityInfo> _1)
	{
		List<HomeTravelCityInfo> list = new List<HomeTravelCityInfo>();
		foreach (ProHomeTravelCityInfo item in _1)
		{
			HomeTravelCityInfo homeTravelCityInfo = new HomeTravelCityInfo();
			homeTravelCityInfo.CityId = item.CityId;
			homeTravelCityInfo.Level = item.Level;
			homeTravelCityInfo.Exp = item.Exp;
			list.Add(homeTravelCityInfo);
		}
		return list;
	}

	public static IEnumerable<ProHomeTravelNoteInfo> _0024LbB(IEnumerable<HomeTravelNoteInfo> _1)
	{
		List<ProHomeTravelNoteInfo> list = new List<ProHomeTravelNoteInfo>();
		foreach (HomeTravelNoteInfo item in _1)
		{
			ProHomeTravelNoteInfo proHomeTravelNoteInfo = new ProHomeTravelNoteInfo();
			proHomeTravelNoteInfo.NoteId = item.NoteId;
			proHomeTravelNoteInfo.IsReceiveReward = item.IsReceiveReward;
			list.Add(proHomeTravelNoteInfo);
		}
		return list;
	}

	public static IEnumerable<HomeTravelNoteInfo> _0024mbB(IEnumerable<ProHomeTravelNoteInfo> _1)
	{
		List<HomeTravelNoteInfo> list = new List<HomeTravelNoteInfo>();
		foreach (ProHomeTravelNoteInfo item in _1)
		{
			HomeTravelNoteInfo homeTravelNoteInfo = new HomeTravelNoteInfo();
			homeTravelNoteInfo.NoteId = item.NoteId;
			homeTravelNoteInfo.IsReceiveReward = item.IsReceiveReward;
			list.Add(homeTravelNoteInfo);
		}
		return list;
	}

	public static IEnumerable<ProHomeTravelNoteAchievementInfo> _0024MbB(IEnumerable<HomeTravelNoteAchievementInfo> _1)
	{
		List<ProHomeTravelNoteAchievementInfo> list = new List<ProHomeTravelNoteAchievementInfo>();
		foreach (HomeTravelNoteAchievementInfo item in _1)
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

	public static IEnumerable<HomeTravelNoteAchievementInfo> _0024nbB(IEnumerable<ProHomeTravelNoteAchievementInfo> _1)
	{
		List<HomeTravelNoteAchievementInfo> list = new List<HomeTravelNoteAchievementInfo>();
		foreach (ProHomeTravelNoteAchievementInfo item in _1)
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

	public static ProHomeTravelHistoryInfo _0024NbB(HomeTravelHistoryInfo _1)
	{
		ProHomeTravelHistoryInfo proHomeTravelHistoryInfo = new ProHomeTravelHistoryInfo();
		proHomeTravelHistoryInfo.CityId = _1.CityId;
		proHomeTravelHistoryInfo.StartTime = _1.StartTime.Ticks;
		proHomeTravelHistoryInfo.EndTime = _1.EndTime.Ticks;
		proHomeTravelHistoryInfo.CityExp = _1.CityExp;
		proHomeTravelHistoryInfo.CharacterExp = _1.CharacterExp;
		proHomeTravelHistoryInfo.CharacterIds.AddRange(_1.CharacterIds);
		proHomeTravelHistoryInfo.CityReward.AddRange(_0024pVb(_1.CityReward));
		proHomeTravelHistoryInfo.EventTextInfos.AddRange(_0024ObB(_1.EventTextInfos));
		proHomeTravelHistoryInfo.CitySpecialReward.AddRange(_0024pVb(_1.CitySpecialReward));
		proHomeTravelHistoryInfo.CustomId = _1.CustomId;
		proHomeTravelHistoryInfo.FoodIds.AddRange(_1.FoodIds);
		return proHomeTravelHistoryInfo;
	}

	public static HomeTravelHistoryInfo _0024obB(ProHomeTravelHistoryInfo _1)
	{
		HomeTravelHistoryInfo homeTravelHistoryInfo = new HomeTravelHistoryInfo();
		homeTravelHistoryInfo.CityId = _1.CityId;
		homeTravelHistoryInfo.StartTime = new DateTime(_1.StartTime);
		homeTravelHistoryInfo.EndTime = new DateTime(_1.EndTime);
		homeTravelHistoryInfo.CityExp = _1.CityExp;
		homeTravelHistoryInfo.CharacterExp = _1.CharacterExp;
		homeTravelHistoryInfo.CharacterIds.AddRange(_1.CharacterIds);
		homeTravelHistoryInfo.CityReward.AddRange(_0024qVb(_1.CityReward));
		homeTravelHistoryInfo.EventTextInfos.AddRange(_0024pbB(_1.EventTextInfos));
		homeTravelHistoryInfo.CitySpecialReward.AddRange(_0024qVb(_1.CitySpecialReward));
		homeTravelHistoryInfo.CustomId = _1.CustomId;
		homeTravelHistoryInfo.FoodIds.AddRange(_1.FoodIds);
		return homeTravelHistoryInfo;
	}

	public static IEnumerable<ProHomeTravelEventTextHistoryInfo> _0024ObB(IEnumerable<HomeTravelEventTextHistoryInfo> _1)
	{
		List<ProHomeTravelEventTextHistoryInfo> list = new List<ProHomeTravelEventTextHistoryInfo>();
		foreach (HomeTravelEventTextHistoryInfo item in _1)
		{
			ProHomeTravelEventTextHistoryInfo proHomeTravelEventTextHistoryInfo = new ProHomeTravelEventTextHistoryInfo();
			proHomeTravelEventTextHistoryInfo.TextId = item.TextId;
			proHomeTravelEventTextHistoryInfo.AchievementId = item.AchievementId;
			proHomeTravelEventTextHistoryInfo.IsNewAchievement = item.IsNewAchievement;
			proHomeTravelEventTextHistoryInfo.Reward.AddRange(_0024pVb(item.Reward));
			list.Add(proHomeTravelEventTextHistoryInfo);
		}
		return list;
	}

	public static IEnumerable<HomeTravelEventTextHistoryInfo> _0024pbB(IEnumerable<ProHomeTravelEventTextHistoryInfo> _1)
	{
		List<HomeTravelEventTextHistoryInfo> list = new List<HomeTravelEventTextHistoryInfo>();
		foreach (ProHomeTravelEventTextHistoryInfo item in _1)
		{
			HomeTravelEventTextHistoryInfo homeTravelEventTextHistoryInfo = new HomeTravelEventTextHistoryInfo();
			homeTravelEventTextHistoryInfo.TextId = item.TextId;
			homeTravelEventTextHistoryInfo.AchievementId = item.AchievementId;
			homeTravelEventTextHistoryInfo.IsNewAchievement = item.IsNewAchievement;
			homeTravelEventTextHistoryInfo.Reward.AddRange(_0024qVb(item.Reward));
			list.Add(homeTravelEventTextHistoryInfo);
		}
		return list;
	}

	public static ProHomeAutoTravelData _0024PbB(HomeAutoTravelData _1)
	{
		ProHomeAutoTravelData proHomeAutoTravelData = new ProHomeAutoTravelData();
		proHomeAutoTravelData.CityId = _1.CityId;
		proHomeAutoTravelData.CharacterIds.AddRange(_1.CharacterIds);
		return proHomeAutoTravelData;
	}

	public static HomeAutoTravelData _0024qbB(ProHomeAutoTravelData _1)
	{
		HomeAutoTravelData homeAutoTravelData = new HomeAutoTravelData();
		homeAutoTravelData.CityId = _1.CityId;
		homeAutoTravelData.CharacterIds.AddRange(_1.CharacterIds);
		return homeAutoTravelData;
	}

	public static ProHomeAutoData _0024QbB(HomeAutoData _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProHomeAutoData proHomeAutoData = new ProHomeAutoData();
		proHomeAutoData.IsAuto = _1.IsAuto;
		proHomeAutoData.StartTime = _1.StartTime.Ticks;
		proHomeAutoData.FoodId = _1.FoodId;
		foreach (HomeAutoTravelData travelData in _1.TravelDatas)
		{
			proHomeAutoData.TravelDatas.Add(_0024PbB(travelData));
		}
		return proHomeAutoData;
	}

	public static HomeAutoData _0024rbB(ProHomeAutoData _1)
	{
		if (_1 == null)
		{
			return null;
		}
		HomeAutoData homeAutoData = new HomeAutoData();
		homeAutoData.IsAuto = _1.IsAuto;
		homeAutoData.StartTime = new DateTime(_1.StartTime);
		homeAutoData.FoodId = _1.FoodId;
		foreach (ProHomeAutoTravelData travelData in _1.TravelDatas)
		{
			homeAutoData.TravelDatas.Add(_0024qbB(travelData));
		}
		return homeAutoData;
	}

	public static HotSpringRoleInfo _0024RbB(ProHotSpringRoleInfo _1)
	{
		HotSpringRoleInfo hotSpringRoleInfo = new HotSpringRoleInfo();
		hotSpringRoleInfo.RoleId = _1.RoleId;
		hotSpringRoleInfo.MeetCount = _1.MeetCount;
		hotSpringRoleInfo.HeartCount = _1.HeartCount;
		hotSpringRoleInfo.FinishWishCount = _1.FinishWishCount;
		hotSpringRoleInfo.FinishTimeLimitWishCount = _1.FinishTimeLimitWishCount;
		hotSpringRoleInfo.Feeling = _1.Feeling;
		foreach (int feelingRewardRecord in _1.FeelingRewardRecords)
		{
			hotSpringRoleInfo.FeelingRewardRecords.Add(feelingRewardRecord);
		}
		return hotSpringRoleInfo;
	}

	public static ProHotSpringRoleInfo _0024sbB(HotSpringRoleInfo _1)
	{
		ProHotSpringRoleInfo proHotSpringRoleInfo = new ProHotSpringRoleInfo();
		proHotSpringRoleInfo.RoleId = _1.RoleId;
		proHotSpringRoleInfo.MeetCount = _1.MeetCount;
		proHotSpringRoleInfo.HeartCount = _1.HeartCount;
		proHotSpringRoleInfo.FinishWishCount = _1.FinishWishCount;
		proHotSpringRoleInfo.FinishTimeLimitWishCount = _1.FinishTimeLimitWishCount;
		proHotSpringRoleInfo.Feeling = _1.Feeling;
		proHotSpringRoleInfo.FeelingRewardRecords.AddRange(_1.FeelingRewardRecords);
		return proHotSpringRoleInfo;
	}

	public static HotSpringRoleInteractInfo _0024SbB(ProHotSpringRoleInteractInfo _1)
	{
		return new HotSpringRoleInteractInfo
		{
			RoleId = _1.RoleId,
			HeartCount = _1.HeartCount,
			FinishWishCount = _1.FinishWishCount,
			FinishTimeLimitWishCount = _1.FinishTimeLimitWishCount,
			Feeling = _1.Feeling
		};
	}

	public static ProHotSpringRoleInteractInfo _0024tbB(HotSpringRoleInteractInfo _1)
	{
		return new ProHotSpringRoleInteractInfo
		{
			RoleId = _1.RoleId,
			HeartCount = _1.HeartCount,
			FinishWishCount = _1.FinishWishCount,
			FinishTimeLimitWishCount = _1.FinishTimeLimitWishCount,
			Feeling = _1.Feeling
		};
	}

	public static HotSpringGameStatisticInfo _0024TbB(ProHotSpringGameStatisticInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		HotSpringGameStatisticInfo hotSpringGameStatisticInfo = new HotSpringGameStatisticInfo();
		hotSpringGameStatisticInfo.Score = _1.Score;
		foreach (ProHotSpringRoleInteractInfo roleInfo in _1.RoleInfos)
		{
			if (roleInfo != null)
			{
				hotSpringGameStatisticInfo.RoleInfos.Add(_0024SbB(roleInfo));
			}
		}
		return hotSpringGameStatisticInfo;
	}

	public static ProHotSpringGameStatisticInfo _0024ubB(HotSpringGameStatisticInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProHotSpringGameStatisticInfo proHotSpringGameStatisticInfo = new ProHotSpringGameStatisticInfo();
		proHotSpringGameStatisticInfo.Score = _1.Score;
		foreach (HotSpringRoleInteractInfo roleInfo in _1.RoleInfos)
		{
			if (roleInfo != null)
			{
				proHotSpringGameStatisticInfo.RoleInfos.Add(_0024tbB(roleInfo));
			}
		}
		return proHotSpringGameStatisticInfo;
	}

	public static List<HotSpringBroadcastInfo> _0024UbB(List<ProHotSpringBroadcastInfo> _1)
	{
		List<HotSpringBroadcastInfo> list = new List<HotSpringBroadcastInfo>();
		foreach (ProHotSpringBroadcastInfo item2 in _1)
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

	public static IEnumerable<ProHotSpringBroadcastInfo> _0024vbB(List<HotSpringBroadcastInfo> _1)
	{
		foreach (HotSpringBroadcastInfo item in _1)
		{
			yield return new ProHotSpringBroadcastInfo
			{
				UserId = item.UserId,
				Name = item.Name,
				Score = item.Score
			};
		}
	}

	public static JewelryPlanInfo _0024VbB(ProJewelryPlanInfo _1)
	{
		return new JewelryPlanInfo
		{
			m_charId = _1.CharId,
			m_index = _1.Index,
			m_name = _1.Name,
			m_jewelryIds = _1.JewelryIds.ToArray()
		};
	}

	public static ProJewelryPlanInfo _0024wbB(JewelryPlanInfo _1)
	{
		ProJewelryPlanInfo proJewelryPlanInfo = new ProJewelryPlanInfo();
		proJewelryPlanInfo.CharId = _1.m_charId;
		proJewelryPlanInfo.Index = _1.m_index;
		proJewelryPlanInfo.Name = _1.m_name;
		proJewelryPlanInfo.JewelryIds.AddRange(_1.m_jewelryIds);
		return proJewelryPlanInfo;
	}

	public static ProJiuRuProEntryInfo _0024WbB(JiuRuProEntryInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProJiuRuProEntryInfo proJiuRuProEntryInfo = new ProJiuRuProEntryInfo();
		if (_1.SelectAffixIds != null)
		{
			foreach (int selectAffixId in _1.SelectAffixIds)
			{
				proJiuRuProEntryInfo.SelectAffixIds.Add(selectAffixId);
			}
		}
		proJiuRuProEntryInfo.EntryId = _1.EntryId;
		proJiuRuProEntryInfo.TopLevel = _1.TopLevel;
		proJiuRuProEntryInfo.BattleHeighLevel = _1.BattleHeighLevel;
		proJiuRuProEntryInfo.BattleHeighLevelRound = _1.BattleHeighLevelRound;
		proJiuRuProEntryInfo.TotalBattleNum = _1.TotalBattleNum;
		proJiuRuProEntryInfo.GetRankReward = _1.GetRankReward;
		proJiuRuProEntryInfo.StartTime = _1.StartTime.Ticks;
		proJiuRuProEntryInfo.EndTime = _1.EndTime.Ticks;
		return proJiuRuProEntryInfo;
	}

	public static JiuRuProEntryInfo _0024xbB(ProJiuRuProEntryInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		JiuRuProEntryInfo jiuRuProEntryInfo = new JiuRuProEntryInfo();
		if (_1.SelectAffixIds != null)
		{
			foreach (int selectAffixId in _1.SelectAffixIds)
			{
				jiuRuProEntryInfo.SelectAffixIds.Add(selectAffixId);
			}
		}
		jiuRuProEntryInfo.EntryId = _1.EntryId;
		jiuRuProEntryInfo.TopLevel = _1.TopLevel;
		jiuRuProEntryInfo.BattleHeighLevel = _1.BattleHeighLevel;
		jiuRuProEntryInfo.BattleHeighLevelRound = _1.BattleHeighLevelRound;
		jiuRuProEntryInfo.TotalBattleNum = _1.TotalBattleNum;
		jiuRuProEntryInfo.GetRankReward = _1.GetRankReward;
		jiuRuProEntryInfo.StartTime = new DateTime(_1.StartTime);
		jiuRuProEntryInfo.EndTime = new DateTime(_1.EndTime);
		return jiuRuProEntryInfo;
	}

	public static ProJiuRuProBattleCompletedInfo _0024XbB(JiuRuProBattleCompletedInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProJiuRuProBattleCompletedInfo proJiuRuProBattleCompletedInfo = new ProJiuRuProBattleCompletedInfo();
		if (_1.CharInfos != null)
		{
			foreach (CharSimpleInfo charInfo in _1.CharInfos)
			{
				proJiuRuProBattleCompletedInfo.CharInfos.Add(_0024IXb(charInfo));
			}
		}
		proJiuRuProBattleCompletedInfo.EntryId = _1.EntryId;
		return proJiuRuProBattleCompletedInfo;
	}

	public static JiuRuProBattleCompletedInfo _0024ybB(ProJiuRuProBattleCompletedInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		JiuRuProBattleCompletedInfo jiuRuProBattleCompletedInfo = new JiuRuProBattleCompletedInfo();
		if (_1.CharInfos != null)
		{
			foreach (ProCharSimpleInfo charInfo in _1.CharInfos)
			{
				jiuRuProBattleCompletedInfo.CharInfos.Add(_0024iXb(charInfo));
			}
		}
		jiuRuProBattleCompletedInfo.EntryId = _1.EntryId;
		return jiuRuProBattleCompletedInfo;
	}

	public static JiuruCompanionEnterInfo _0024YbB(ProJiuruCompanionEnterInfo _1)
	{
		return new JiuruCompanionEnterInfo
		{
			EnterType = _1.EnterType,
			Grade = _1.Grade,
			DifficultyLevel = _1.DifficultyLevel
		};
	}

	public static ProJiuruCompanionEnterInfo _0024zbB(JiuruCompanionEnterInfo _1)
	{
		return new ProJiuruCompanionEnterInfo
		{
			EnterType = _1.EnterType,
			Grade = _1.Grade,
			DifficultyLevel = _1.DifficultyLevel
		};
	}

	public static JiuruTowerFormationInfo _0024ZbB(ProJiuruTowerFormationInfo _1)
	{
		JiuruTowerFormationInfo jiuruTowerFormationInfo = new JiuruTowerFormationInfo(_1.SubLevelId);
		foreach (int formation in _1.Formations)
		{
			jiuruTowerFormationInfo.Formations.Add(formation);
		}
		return jiuruTowerFormationInfo;
	}

	public static ProJiuruTowerFormationInfo _0024aBB(JiuruTowerFormationInfo _1)
	{
		ProJiuruTowerFormationInfo proJiuruTowerFormationInfo = new ProJiuruTowerFormationInfo();
		proJiuruTowerFormationInfo.SubLevelId = _1.SubLevelId;
		proJiuruTowerFormationInfo.Formations.AddRange(_1.Formations);
		return proJiuruTowerFormationInfo;
	}

	public static LockGameFuncParam _0024ABB(ProLockGameFuncParam _1)
	{
		LockGameFuncParam lockGameFuncParam = new LockGameFuncParam();
		lockGameFuncParam.P1 = _1.P1;
		lockGameFuncParam.P2.AddRange(_1.P2);
		return lockGameFuncParam;
	}

	public static ProLockGameFuncParam _0024bBB(LockGameFuncParam _1)
	{
		ProLockGameFuncParam proLockGameFuncParam = new ProLockGameFuncParam();
		proLockGameFuncParam.P1 = _1.P1;
		proLockGameFuncParam.P2.AddRange(_1.P2);
		return proLockGameFuncParam;
	}

	public static ProMail _0024BBB(Mail _1)
	{
		ProMail pbMail = new ProMail();
		if (_1.MailType == MailType.MailType_Custom)
		{
			CustomMail customMail = _1 as CustomMail;
			pbMail.CustomInfo = new ProCustomMailInfo();
			pbMail.CustomInfo.ExpiredTime = customMail.ExpiredTime;
			pbMail.CustomInfo.ReadExpiredTime = customMail.ReadExpiredTime;
			pbMail.CustomInfo.Title = customMail.Title;
			pbMail.CustomInfo.Content = customMail.Content;
			pbMail.CustomInfo.GotDeleted = customMail.GotDeleted;
			pbMail.CustomInfo.JumpFuncType = (int)customMail.JumpFuncType;
			if (customMail.Attachments.Count > 0)
			{
				customMail.Attachments.ForEach((ItemInfo itemInfo) =>
				{
					pbMail.CustomInfo.Attachments.Add(_0024OVb(itemInfo));
				});
			}
		}
		else
		{
			TemplateMail templateMail = _1 as TemplateMail;
			pbMail.TemplateInfo = new ProTemplateMailInfo();
			pbMail.TemplateInfo.ContentParams.AddRange(templateMail.ContentParams);
			pbMail.TemplateInfo.TemplateId = templateMail.Config.ID;
		}
		pbMail.MailType = (int)_1.MailType;
		pbMail.InstanceId = _1.InstanceId;
		pbMail.Status = (int)_1.Status;
		pbMail.SendTime = _1.SendTime.Ticks;
		pbMail.ReadedOrGotAttachmentTime = _1.ReadTime.Ticks;
		pbMail.ExtParams = string.Copy(_1._0024Mjb());
		return pbMail;
	}

	public static List<ProMail> _0024cBB(List<Mail> _1)
	{
		List<ProMail> list = new List<ProMail>();
		foreach (Mail item in _1)
		{
			list.Add(_0024BBB(item));
		}
		return list;
	}

	public static Mail _0024CBB(ProMail _1)
	{
		Mail mail = null;
		if (_1.MailType == 1)
		{
			CustomMail info = new CustomMail();
			info.ExpiredTime = _1.CustomInfo.ExpiredTime;
			info.ReadExpiredTime = _1.CustomInfo.ReadExpiredTime;
			info.Title = _1.CustomInfo.Title;
			info.Content = _1.CustomInfo.Content;
			info.GotDeleted = _1.CustomInfo.GotDeleted;
			info.JumpFuncType = (GameFunctionType)_1.CustomInfo.JumpFuncType;
			if (_1.CustomInfo.Attachments.Count > 0)
			{
				_1.CustomInfo.Attachments.ForEach((ProItemInfo proItemInfo) =>
				{
					info.Attachments.Add(_0024PVb(proItemInfo));
				});
			}
			mail = info;
		}
		else
		{
			mail = new TemplateMail(_1.TemplateInfo.TemplateId, _1.TemplateInfo.ContentParams);
		}
		mail.MailType = (MailType)_1.MailType;
		mail.InstanceId = _1.InstanceId;
		mail.Status = (MailStatus)_1.Status;
		mail.SendTime = new DateTime(_1.SendTime);
		mail.ReadTime = new DateTime(_1.ReadedOrGotAttachmentTime);
		mail._0024mjb(_1.ExtParams);
		return mail;
	}

	public static List<Mail> _0024dBB(List<ProMail> _1)
	{
		List<Mail> list = new List<Mail>();
		foreach (ProMail item in _1)
		{
			list.Add(_0024CBB(item));
		}
		return list;
	}

	public static MailAttachmentInfo _0024DBB(ProMailAttachmentInfo _1)
	{
		MailAttachmentInfo mailAttachmentInfo = new MailAttachmentInfo();
		mailAttachmentInfo.InstanceId = _1.InstanceId;
		mailAttachmentInfo.Attachment = _0024NVb(_1.Attachment);
		foreach (ProAddCurrencyRule addCurrencyRule in _1.AddCurrencyRules)
		{
			mailAttachmentInfo.AddCurrencyRules.Add(_0024NYb(addCurrencyRule));
		}
		return mailAttachmentInfo;
	}

	public static ProMailAttachmentInfo _0024eBB(MailAttachmentInfo _1)
	{
		ProMailAttachmentInfo proMailAttachmentInfo = new ProMailAttachmentInfo();
		proMailAttachmentInfo.InstanceId = _1.InstanceId;
		proMailAttachmentInfo.Attachment.AddRange(_0024oVb(_1.Attachment));
		foreach (AddCurrencyRule addCurrencyRule in _1.AddCurrencyRules)
		{
			proMailAttachmentInfo.AddCurrencyRules.Add(_0024oYb(addCurrencyRule));
		}
		return proMailAttachmentInfo;
	}

	public static ProcessingMissionInfo _0024EBB(ProProcessingMissionInfo _1)
	{
		return new ProcessingMissionInfo
		{
			m_id = _1.Id,
			m_completedWaitConfirm = _1.CompletedWaitConfirm,
			m_progress = _1.Progress,
			m_rewardLockTime = new DateTime(_1.RewardLockTime)
		};
	}

	public static ProProcessingMissionInfo _0024fBB(ProcessingMissionInfo _1)
	{
		return new ProProcessingMissionInfo
		{
			Id = _1.m_id,
			CompletedWaitConfirm = _1.m_completedWaitConfirm,
			Progress = _1.m_progress,
			RewardLockTime = _1.m_rewardLockTime.Ticks
		};
	}

	public static NoviceMissionInfo _0024FBB(ProNoviceMissionInfo _1)
	{
		NoviceMissionInfo noviceMissionInfo = new NoviceMissionInfo
		{
			m_noviceScore = _1.NoviceScore,
			m_groupId = _1.GroupId
		};
		foreach (ProNoviceMissionInfo.Types.NoviceStageInfo item in _1.RewardStatus)
		{
			noviceMissionInfo.m_rewardStatus.Add(item.StageId, item.Status);
		}
		foreach (int extraReward in _1.ExtraRewards)
		{
			noviceMissionInfo.m_extraRewards.Add(extraReward);
		}
		return noviceMissionInfo;
	}

	public static ProNoviceMissionInfo _0024gBB(NoviceMissionInfo _1)
	{
		ProNoviceMissionInfo proNoviceMissionInfo = new ProNoviceMissionInfo
		{
			NoviceScore = _1.m_noviceScore,
			GroupId = _1.m_groupId
		};
		foreach (KeyValuePair<int, bool> item in _1.m_rewardStatus)
		{
			proNoviceMissionInfo.RewardStatus.Add(new ProNoviceMissionInfo.Types.NoviceStageInfo
			{
				StageId = item.Key,
				Status = item.Value
			});
		}
		proNoviceMissionInfo.ExtraRewards.AddRange(_1.m_extraRewards);
		return proNoviceMissionInfo;
	}

	public static NoviceLevelMissionInfo _0024GBB(ProNoviceLevelMissionInfo _1)
	{
		NoviceLevelMissionInfo noviceLevelMissionInfo = new NoviceLevelMissionInfo
		{
			Status = (NoviceLevelMissionStatus)_1.Status,
			IsCharged = _1.IsCharged,
			Score = _1.Score
		};
		noviceLevelMissionInfo.OpenTime = new DateTime(_1.OpenTime);
		foreach (int freeReward in _1.FreeRewards)
		{
			noviceLevelMissionInfo.FreeRewards.Add(freeReward);
		}
		foreach (int chargeReward in _1.ChargeRewards)
		{
			noviceLevelMissionInfo.ChargeRewards.Add(chargeReward);
		}
		return noviceLevelMissionInfo;
	}

	public static ProNoviceLevelMissionInfo _0024hBB(NoviceLevelMissionInfo _1)
	{
		ProNoviceLevelMissionInfo proNoviceLevelMissionInfo = new ProNoviceLevelMissionInfo();
		proNoviceLevelMissionInfo.Status = (int)_1.Status;
		proNoviceLevelMissionInfo.OpenTime = _1.OpenTime.Ticks;
		proNoviceLevelMissionInfo.IsCharged = _1.IsCharged;
		proNoviceLevelMissionInfo.Score = _1.Score;
		proNoviceLevelMissionInfo.FreeRewards.AddRange(_1.FreeRewards);
		proNoviceLevelMissionInfo.ChargeRewards.AddRange(_1.ChargeRewards);
		return proNoviceLevelMissionInfo;
	}

	public static MotseTheoryUnit _0024HBB(ProMotseTheoryUnit _1)
	{
		MotseTheoryUnit info = new MotseTheoryUnit();
		info.Id = _1.Id;
		info.GotHighestScore = _1.GotHighestScore;
		info.Complete2ScenarioId = _1.Complete2ScenarioId;
		info.DailyChallengeTimes = _1.DailyChallengeTimes;
		info.MissionScores = _1.MissionScores;
		_1.ReceivedRewardIds.ForEach((int item) =>
		{
			info.ReceivedRewardIds.Add(item);
		});
		_1.ReceivedMissionScoreRewardIds.ForEach((int item) =>
		{
			info.ReceivedMissionScoreRewardIds.Add(item);
		});
		return info;
	}

	public static ProMotseTheoryUnit _0024iBB(MotseTheoryUnit _1)
	{
		ProMotseTheoryUnit proMotseTheoryUnit = new ProMotseTheoryUnit();
		proMotseTheoryUnit.Id = _1.Id;
		proMotseTheoryUnit.GotHighestScore = _1.GotHighestScore;
		proMotseTheoryUnit.Complete2ScenarioId = _1.Complete2ScenarioId;
		proMotseTheoryUnit.DailyChallengeTimes = _1.DailyChallengeTimes;
		proMotseTheoryUnit.ReceivedRewardIds.AddRange(_1.ReceivedRewardIds);
		proMotseTheoryUnit.ReceivedMissionScoreRewardIds.AddRange(_1.ReceivedMissionScoreRewardIds);
		proMotseTheoryUnit.MissionScores = _1.MissionScores;
		return proMotseTheoryUnit;
	}

	public static MountainBattleNodeInfo _0024IBB(ProMountainBattleNodeInfo _1)
	{
		return new MountainBattleNodeInfo
		{
			NodeType = MountainNodeType.MountainNodeType_Battle,
			NodeId = _1.Node,
			BattleAssistId = _1.BattleAssistId,
			BattleId = _1.BattleId
		};
	}

	public static ProMountainBattleNodeInfo _0024jBB(MountainBattleNodeInfo _1)
	{
		return new ProMountainBattleNodeInfo
		{
			Node = _1.NodeId,
			BattleAssistId = _1.BattleAssistId,
			BattleId = _1.BattleId
		};
	}

	public static MountainEventNodeInfo _0024JBB(ProMountainEventNodeInfo _1)
	{
		MountainEventNodeInfo info = new MountainEventNodeInfo();
		info.NodeId = _1.Node;
		_1.EventInfos.ForEach((ProMountainEventInfo proMountainEventInfo) =>
		{
			info.EventInfos.Add(_0024KBB(proMountainEventInfo));
		});
		return info;
	}

	public static ProMountainEventNodeInfo _0024kBB(MountainEventNodeInfo _1)
	{
		ProMountainEventNodeInfo pbInfo = new ProMountainEventNodeInfo();
		pbInfo.Node = _1.NodeId;
		_1.EventInfos.ForEach((MountainEventInfo mountainEventInfo) =>
		{
			pbInfo.EventInfos.Add(_0024lBB(mountainEventInfo));
		});
		return pbInfo;
	}

	public static MountainEventInfo _0024KBB(ProMountainEventInfo _1)
	{
		MountainEventInfo info = new MountainEventInfo();
		info.EventType = (MountainEventNodeType)_1.EventType;
		info.EventId = _1.EventId;
		info.PrayBuffId = _1.PrayBuffId;
		info.ShopItemIndexes.AddRange(_1.ShopItemIndexes);
		_1.DialogRewardIndexes.ForEach((int num) =>
		{
			info.DialogRewardIndexes.Add((sbyte)num);
		});
		return info;
	}

	public static ProMountainEventInfo _0024lBB(MountainEventInfo _1)
	{
		ProMountainEventInfo pbInfo = new ProMountainEventInfo();
		pbInfo.EventType = (int)_1.EventType;
		pbInfo.EventId = _1.EventId;
		pbInfo.PrayBuffId = _1.PrayBuffId;
		pbInfo.ShopItemIndexes.AddRange(_1.ShopItemIndexes);
		_1.DialogRewardIndexes.ForEach((sbyte item) =>
		{
			pbInfo.DialogRewardIndexes.Add(item);
		});
		return pbInfo;
	}

	public static ProOldRegionCopyInfo _0024LBB(OldRegionCopyInfo _1)
	{
		return new ProOldRegionCopyInfo
		{
			Id = _1.Id,
			Score = _1.Score
		};
	}

	public static OldRegionCopyInfo _0024mBB(ProOldRegionCopyInfo _1)
	{
		return new OldRegionCopyInfo
		{
			Id = _1.Id,
			Score = _1.Score
		};
	}

	public static ProOldRegionLevelInfo _0024MBB(OldRegionLevelInfo _1)
	{
		return new ProOldRegionLevelInfo
		{
			Id = _1.Id,
			Score = _1.Score
		};
	}

	public static OldRegionLevelInfo _0024nBB(ProOldRegionLevelInfo _1)
	{
		return new OldRegionLevelInfo
		{
			Id = _1.Id,
			Score = _1.Score
		};
	}

	public static ProOldRegionHighestInfo _0024NBB(OldRegionHighestInfo _1)
	{
		ProOldRegionHighestInfo proOldRegionHighestInfo = new ProOldRegionHighestInfo();
		proOldRegionHighestInfo.Type = (int)_1.Type;
		proOldRegionHighestInfo.Score = _1.Score;
		proOldRegionHighestInfo.BattleAchievementIndexes.AddRange(_1.BattleAchievementIndexes);
		return proOldRegionHighestInfo;
	}

	public static OldRegionHighestInfo _0024oBB(ProOldRegionHighestInfo _1)
	{
		OldRegionHighestInfo oldRegionHighestInfo = new OldRegionHighestInfo((OldRegionCopyBattleType)_1.Type);
		oldRegionHighestInfo.Score = _1.Score;
		oldRegionHighestInfo.BattleAchievementIndexes.AddRange(_1.BattleAchievementIndexes);
		return oldRegionHighestInfo;
	}

	public static OperationalActivityEmbedMission _0024OBB(ProOperationalActivityEmbedMission _1)
	{
		return new OperationalActivityEmbedMission
		{
			Progress = _1.Progress,
			Status = (OperationalActivityMissionStatus)_1.Status
		};
	}

	public static ProOperationalActivityEmbedMission _0024pBB(OperationalActivityEmbedMission _1)
	{
		return new ProOperationalActivityEmbedMission
		{
			Progress = _1.Progress,
			Status = (int)_1.Status
		};
	}

	private static ProPrayerInfo _0024PBB(PrayerInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProPrayerInfo proPrayerInfo = new ProPrayerInfo
		{
			IsPrayerBoxRewarded = _1.IsPrayerBoxRewarded
		};
		foreach (KeyValuePair<int, List<int>> acceptedMission in _1.AcceptedMissions)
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

	private static ProDecorateHouseInfo _0024qBB(DecorateHouseInfo _1)
	{
		return new ProDecorateHouseInfo
		{
			FestiveValue = _1.FestiveValue,
			FestiveLevel = _1.FestiveLevel
		};
	}

	private static DecorateHouseInfo _0024QBB(ProDecorateHouseInfo _1)
	{
		return new DecorateHouseInfo
		{
			FestiveValue = _1.FestiveValue,
			FestiveLevel = _1.FestiveLevel
		};
	}

	private static ProLionDanceInfo _0024rBB(LionDanceInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProLionDanceInfo proLionDanceInfo = new ProLionDanceInfo
		{
			TodayPlayTimes = _1.TodayLionDanceTimes,
			AccumulateCompletedCount = _1.AccumulateCompletedCount
		};
		foreach (LionDanceSongInfo lionDanceSongInfo in _1.LionDanceSongInfos)
		{
			proLionDanceInfo.LionDanceSongs.Add(new ProLionDanceSongInfo
			{
				SongConfId = lionDanceSongInfo.SongConfId,
				HighestScore = lionDanceSongInfo.HighestScore
			});
		}
		return proLionDanceInfo;
	}

	private static LionDanceInfo _0024RBB(ProLionDanceInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		LionDanceInfo lionDanceInfo = new LionDanceInfo
		{
			AccumulateCompletedCount = _1.AccumulateCompletedCount,
			TodayLionDanceTimes = _1.TodayPlayTimes
		};
		foreach (ProLionDanceSongInfo lionDanceSong in _1.LionDanceSongs)
		{
			lionDanceInfo.LionDanceSongInfos.Add(new LionDanceSongInfo
			{
				HighestScore = lionDanceSong.HighestScore,
				SongConfId = lionDanceSong.SongConfId
			});
		}
		return lionDanceInfo;
	}

	private static ProMakeMoneyInfo _0024sBB(MakeMoneyInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProMakeMoneyInfo proMakeMoneyInfo = new ProMakeMoneyInfo
		{
			Exp = _1.Exp,
			Level = _1.Level,
			HighScore = _1.HighestScore,
			TodayPlayTimes = _1.TodayMakeMoneyTimes,
			AccumulateCompletedCount = _1.AccumulateCompletedCount
		};
		foreach (KeyValuePair<int, int> item in _1.AccumulateKillMonsterCount)
		{
			if (!proMakeMoneyInfo.AccumulateKillMonsterCount.ContainsKey(item.Key))
			{
				proMakeMoneyInfo.AccumulateKillMonsterCount.Add(item.Key, item.Value);
			}
		}
		return proMakeMoneyInfo;
	}

	private static PrayerInfo _0024SBB(ProPrayerInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		PrayerInfo prayerInfo = new PrayerInfo
		{
			IsPrayerBoxRewarded = _1.IsPrayerBoxRewarded
		};
		foreach (ProAcceptPrayerMapField allAcceptPrayerMissionId in _1.AllAcceptPrayerMissionIds)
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

	private static MakeMoneyInfo _0024tBB(ProMakeMoneyInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		MakeMoneyInfo makeMoneyInfo = new MakeMoneyInfo
		{
			Exp = _1.Exp,
			Level = _1.Level,
			HighestScore = _1.HighScore,
			TodayMakeMoneyTimes = _1.TodayPlayTimes,
			AccumulateCompletedCount = _1.AccumulateCompletedCount
		};
		foreach (KeyValuePair<int, int> item in _1.AccumulateKillMonsterCount)
		{
			if (!makeMoneyInfo.AccumulateKillMonsterCount.ContainsKey(item.Key))
			{
				makeMoneyInfo.AccumulateKillMonsterCount.Add(item.Key, item.Value);
			}
		}
		return makeMoneyInfo;
	}

	public static OperationalActivityInfoBase _0024TBB(ProOperationalActivityInfo _1)
	{
		OperationalActivityInfoBase operationalActivityInfoBase = null;
		if (_1.MissionInfo != null)
		{
			MissionOperationalActivityInfo missionOperationalActivityInfo = new MissionOperationalActivityInfo();
			foreach (ProOperationalActivityEmbedMission mission in _1.MissionInfo.Missions)
			{
				missionOperationalActivityInfo.Missions.Add(_0024OBB(mission));
			}
			operationalActivityInfoBase = missionOperationalActivityInfo;
		}
		else if (_1.ExchangeInfo != null)
		{
			operationalActivityInfoBase = new ExchangeOperationalActivityInfo
			{
				Test1 = _1.ExchangeInfo.Test1
			};
		}
		else if (_1.TurntableInfo != null)
		{
			TurntableOperationalActivityInfo turntableOperationalActivityInfo = new TurntableOperationalActivityInfo();
			turntableOperationalActivityInfo.AccLotteryTimes = _1.TurntableInfo.AccLotteryTimes;
			turntableOperationalActivityInfo.RewardIds.AddRange(_1.TurntableInfo.RewardIds);
			operationalActivityInfoBase = turntableOperationalActivityInfo;
		}
		else if (_1.ShowInfo != null)
		{
			operationalActivityInfoBase = new ShowOperationalActivityInfo();
		}
		else if (_1.RechargeBenefitInfo != null)
		{
			operationalActivityInfoBase = new RechargeBenefitOperationActivityInfo
			{
				LinkInfo = 
				{
					IsCanGet = _1.RechargeBenefitInfo.IsCanGet,
					RechargeMoneyCount = _1.RechargeBenefitInfo.RechargeMoneyCount,
					Rewards = _0024qVb(_1.RechargeBenefitInfo.Rewards)
				}
			};
		}
		else if (_1.ShareInfo != null)
		{
			operationalActivityInfoBase = new ShareOperationalActivityInfo
			{
				IsAlreadyShared = _1.ShareInfo.IsAlreadyShared
			};
		}
		else if (_1.BackFlowInfo != null)
		{
			BackFlowOperationalActivityInfo backFlowOperationalActivityInfo = new BackFlowOperationalActivityInfo();
			backFlowOperationalActivityInfo.BackFlowInfo.LastLoginDate = new DateTime(_1.BackFlowInfo.LastLoginTime);
			backFlowOperationalActivityInfo.BackFlowInfo.RewardClaim.AddRange(_1.BackFlowInfo.RewardClaims);
			backFlowOperationalActivityInfo.BackFlowInfo.ExtRewardClaim.AddRange(_1.BackFlowInfo.ExtRewardClaims);
			backFlowOperationalActivityInfo.BackFlowInfo.LoginDays = _1.BackFlowInfo.LoginDays;
			backFlowOperationalActivityInfo.BackFlowInfo.MissionScore = _1.BackFlowInfo.MissionScore;
			backFlowOperationalActivityInfo.BackFlowInfo.MissionRewardClaim.AddRange(_1.BackFlowInfo.MissionRewardClaims);
			backFlowOperationalActivityInfo.BackFlowInfo.OfflineDays = _1.BackFlowInfo.OfflineDays;
			operationalActivityInfoBase = backFlowOperationalActivityInfo;
		}
		else if (_1.SpringFestivalInfo != null)
		{
			ProSpringFestivalOperationalActivityInfo springFestivalInfo = _1.SpringFestivalInfo;
			operationalActivityInfoBase = new SpringFestivalActivityInfo
			{
				DecorateHouseInfo = _0024QBB(springFestivalInfo.DecorateHouse),
				PrayerInfo = _0024SBB(springFestivalInfo.PrayerInfo)
			};
		}
		else if (_1.MakeMoneyInfo != null)
		{
			operationalActivityInfoBase = _0024tBB(_1.MakeMoneyInfo);
		}
		else if (_1.LionDanceInfo != null)
		{
			operationalActivityInfoBase = _0024RBB(_1.LionDanceInfo);
		}
		else if (_1.EnchantmentScrollSelectInfo != null)
		{
			EnchantmentScrollSelectActivityInfo enchantmentScrollSelectActivityInfo = new EnchantmentScrollSelectActivityInfo();
			enchantmentScrollSelectActivityInfo.FreeTimes = _1.EnchantmentScrollSelectInfo.FreeTimes;
			enchantmentScrollSelectActivityInfo.SelectTimes = _1.EnchantmentScrollSelectInfo.SelectTimes;
			enchantmentScrollSelectActivityInfo.SelectTimesRewardIndexes.AddRange(_1.EnchantmentScrollSelectInfo.SelectTimesRewardIndexes);
			operationalActivityInfoBase = enchantmentScrollSelectActivityInfo;
		}
		else if (_1.ConveneInfo != null)
		{
			operationalActivityInfoBase = new ConveneOperationalActivityInfo
			{
				ReceiveRewardIndexes = _1.ConveneInfo.ReceiveRewardIndexes,
				PlayerContribution = _1.ConveneInfo.PlayerContribution
			};
		}
		else if (_1.FreeTenSelectInfo != null)
		{
			operationalActivityInfoBase = new FreeTenSelectOperationalActivityInfo
			{
				LastSelectDateTime = new DateTime(_1.FreeTenSelectInfo.LastSelectDateTime),
				SelectedTimes = _1.FreeTenSelectInfo.SelectedTimes
			};
		}
		else if (_1.RechargeSignInfo != null)
		{
			RechargeSignOperationalActivityInfo rechargeSignOperationalActivityInfo = new RechargeSignOperationalActivityInfo();
			foreach (ProRechargeSignActivityInfo signInfo in _1.RechargeSignInfo.SignInfos)
			{
				rechargeSignOperationalActivityInfo.SignInfos.Add(_0024XBB(signInfo));
			}
			operationalActivityInfoBase = rechargeSignOperationalActivityInfo;
		}
		else if (_1.LinearGiftInfo != null)
		{
			LinearGiftOperationalActivityInfo linearGiftOperationalActivityInfo = new LinearGiftOperationalActivityInfo();
			if (_1.LinearGiftInfo.BoughtItems != null)
			{
				linearGiftOperationalActivityInfo.BoughtItems.AddRange(_1.LinearGiftInfo.BoughtItems);
			}
			operationalActivityInfoBase = linearGiftOperationalActivityInfo;
		}
		else if (_1.AccumulateSelectCard != null)
		{
			AccumulateSelectCardActivityInfo accumulateSelectCardActivityInfo = new AccumulateSelectCardActivityInfo();
			foreach (ProAccumulateSelectCardPhaseInfo phaseInfo in _1.AccumulateSelectCard.PhaseInfos)
			{
				accumulateSelectCardActivityInfo.PhaseInfos.Add(_0024YBB(phaseInfo));
			}
			operationalActivityInfoBase = accumulateSelectCardActivityInfo;
		}
		else if (_1.SelectWishJewelryInfo != null)
		{
			operationalActivityInfoBase = new SelectWishJewelryActivityInfo
			{
				UsedExtSelectTime = _1.SelectWishJewelryInfo.UsedExtSelectTime,
				GiftItemsClaimed = _1.SelectWishJewelryInfo.GiftItemsClaimed
			};
		}
		else if (_1.CharacterSkinReClaimInfo != null)
		{
			operationalActivityInfoBase = new CharacterSkinReClaimActivityInfo
			{
				Claimed = _1.CharacterSkinReClaimInfo.Claimed
			};
		}
		operationalActivityInfoBase.ActivityId = _1.OperationalActivityBasInfo.ActivityId;
		operationalActivityInfoBase.InstanceId = _1.OperationalActivityBasInfo.InstanceId;
		operationalActivityInfoBase.OperationShowTime = new DateTime(_1.OperationalActivityBasInfo.OperationShowTime);
		operationalActivityInfoBase.OperationStartTime = new DateTime(_1.OperationalActivityBasInfo.OperationStartTime);
		operationalActivityInfoBase.OperationEndTime = new DateTime(_1.OperationalActivityBasInfo.OperationEndTime);
		operationalActivityInfoBase.GainRewardEndTime = new DateTime(_1.OperationalActivityBasInfo.GainRewardEndTime);
		operationalActivityInfoBase.IsGMTLock = _1.OperationalActivityBasInfo.IsGMTLock;
		operationalActivityInfoBase.IsOpen = _1.OperationalActivityBasInfo.IsOpen;
		operationalActivityInfoBase.TriggerStatus = (OperationalActivityEventTriggerStatus)_1.OperationalActivityBasInfo.TriggerStatus;
		return operationalActivityInfoBase;
	}

	public static RechargeBenefitLinkInfo _0024uBB(ProRechargeBenefitOperationalActivityInfo _1)
	{
		return new RechargeBenefitLinkInfo
		{
			IsCanGet = _1.IsCanGet,
			RechargeMoneyCount = _1.RechargeMoneyCount,
			Rewards = _0024qVb(_1.Rewards)
		};
	}

	public static ProOperationalActivityBasInfo _0024UBB(OperationalActivityInfoBase _1)
	{
		return new ProOperationalActivityBasInfo
		{
			ActivityId = _1.ActivityId,
			InstanceId = _1.InstanceId,
			OperationShowTime = _1.OperationShowTime.Ticks,
			OperationStartTime = _1.OperationStartTime.Ticks,
			OperationEndTime = _1.OperationEndTime.Ticks,
			GainRewardEndTime = _1.GainRewardEndTime.Ticks,
			IsGMTLock = _1.IsGMTLock,
			IsOpen = _1.IsOpen,
			TriggerStatus = (int)_1.TriggerStatus
		};
	}

	public static ProOperationalActivityInfo _0024vBB(OperationalActivityInfoBase _1)
	{
		ProOperationalActivityInfo proOperationalActivityInfo = new ProOperationalActivityInfo();
		proOperationalActivityInfo.OperationalActivityBasInfo = _0024UBB(_1);
		MissionOperationalActivityInfo missionOperationalActivityInfo = _1 as MissionOperationalActivityInfo;
		ExchangeOperationalActivityInfo exchangeOperationalActivityInfo = _1 as ExchangeOperationalActivityInfo;
		TurntableOperationalActivityInfo turntableOperationalActivityInfo = _1 as TurntableOperationalActivityInfo;
		ShowOperationalActivityInfo showOperationalActivityInfo = _1 as ShowOperationalActivityInfo;
		RechargeBenefitOperationActivityInfo rechargeBenefitOperationActivityInfo = _1 as RechargeBenefitOperationActivityInfo;
		ShareOperationalActivityInfo shareOperationalActivityInfo = _1 as ShareOperationalActivityInfo;
		BackFlowOperationalActivityInfo backFlowOperationalActivityInfo = _1 as BackFlowOperationalActivityInfo;
		SpringFestivalActivityInfo springFestivalActivityInfo = _1 as SpringFestivalActivityInfo;
		LionDanceInfo lionDanceInfo = _1 as LionDanceInfo;
		MakeMoneyInfo makeMoneyInfo = _1 as MakeMoneyInfo;
		EnchantmentScrollSelectActivityInfo enchantmentScrollSelectActivityInfo = _1 as EnchantmentScrollSelectActivityInfo;
		ConveneOperationalActivityInfo conveneOperationalActivityInfo = _1 as ConveneOperationalActivityInfo;
		FreeTenSelectOperationalActivityInfo freeTenSelectOperationalActivityInfo = _1 as FreeTenSelectOperationalActivityInfo;
		RechargeSignOperationalActivityInfo rechargeSignOperationalActivityInfo = _1 as RechargeSignOperationalActivityInfo;
		LinearGiftOperationalActivityInfo linearGiftOperationalActivityInfo = _1 as LinearGiftOperationalActivityInfo;
		AccumulateSelectCardActivityInfo accumulateSelectCardActivityInfo = _1 as AccumulateSelectCardActivityInfo;
		SelectWishJewelryActivityInfo selectWishJewelryActivityInfo = _1 as SelectWishJewelryActivityInfo;
		CharacterSkinReClaimActivityInfo characterSkinReClaimActivityInfo = _1 as CharacterSkinReClaimActivityInfo;
		if (missionOperationalActivityInfo != null)
		{
			proOperationalActivityInfo.MissionInfo = new ProMissionOperationalActivityInfo();
			foreach (OperationalActivityEmbedMission mission in missionOperationalActivityInfo.Missions)
			{
				proOperationalActivityInfo.MissionInfo.Missions.Add(_0024pBB(mission));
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
			proOperationalActivityInfo.RechargeBenefitInfo = _0024VBB(rechargeBenefitOperationActivityInfo.LinkInfo);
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
				DecorateHouse = _0024qBB(springFestivalActivityInfo.DecorateHouseInfo),
				PrayerInfo = _0024PBB(springFestivalActivityInfo.PrayerInfo)
			};
		}
		else if (lionDanceInfo != null)
		{
			proOperationalActivityInfo.LionDanceInfo = _0024rBB(lionDanceInfo);
		}
		else if (makeMoneyInfo != null)
		{
			proOperationalActivityInfo.MakeMoneyInfo = _0024sBB(makeMoneyInfo);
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
				ProRechargeSignActivityInfo proRechargeSignActivityInfo = _0024xBB(signInfo);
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
				proOperationalActivityInfo.AccumulateSelectCard.PhaseInfos.Add(_0024yBB(phaseInfo));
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

	public static ProRechargeBenefitOperationalActivityInfo _0024VBB(RechargeBenefitLinkInfo _1)
	{
		ProRechargeBenefitOperationalActivityInfo proRechargeBenefitOperationalActivityInfo = new ProRechargeBenefitOperationalActivityInfo();
		proRechargeBenefitOperationalActivityInfo.IsCanGet = _1.IsCanGet;
		proRechargeBenefitOperationalActivityInfo.RechargeMoneyCount = _1.RechargeMoneyCount;
		proRechargeBenefitOperationalActivityInfo.Rewards.AddRange(_0024pVb(_1.Rewards));
		return proRechargeBenefitOperationalActivityInfo;
	}

	public static ProWebInfoShowControl _0024wBB(WebInfoShowControl _1)
	{
		return new ProWebInfoShowControl
		{
			BeginTime = _1.BeginTime.Ticks,
			EndTime = _1.EndTime.Ticks
		};
	}

	public static WebInfoShowControl _0024WBB(ProWebInfoShowControl _1)
	{
		WebInfoShowControl webInfoShowControl = new WebInfoShowControl();
		DateTime beginTime = new DateTime(_1.BeginTime);
		DateTime endTime = new DateTime(_1.EndTime);
		webInfoShowControl.BeginTime = beginTime;
		webInfoShowControl.EndTime = endTime;
		return webInfoShowControl;
	}

	public static ProRechargeSignActivityInfo _0024xBB(RechargeSignActivityInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProRechargeSignActivityInfo proRechargeSignActivityInfo = new ProRechargeSignActivityInfo();
		proRechargeSignActivityInfo.Id = _1.Id;
		proRechargeSignActivityInfo.IsActive = _1.IsActive;
		proRechargeSignActivityInfo.ActiveTime = _1.ActiveTime.Ticks;
		proRechargeSignActivityInfo.SignedDays = _1.SignedDays;
		proRechargeSignActivityInfo.LastSignTime = _1.LastSignTime.Ticks;
		proRechargeSignActivityInfo.GetRewardsDays.AddRange(_1.GetRewardsDays);
		return proRechargeSignActivityInfo;
	}

	public static RechargeSignActivityInfo _0024XBB(ProRechargeSignActivityInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		RechargeSignActivityInfo rechargeSignActivityInfo = new RechargeSignActivityInfo();
		rechargeSignActivityInfo.Id = _1.Id;
		rechargeSignActivityInfo.IsActive = _1.IsActive;
		rechargeSignActivityInfo.ActiveTime = new DateTime(_1.ActiveTime);
		rechargeSignActivityInfo.SignedDays = _1.SignedDays;
		rechargeSignActivityInfo.LastSignTime = new DateTime(_1.LastSignTime);
		rechargeSignActivityInfo.GetRewardsDays.AddRange(_1.GetRewardsDays);
		return rechargeSignActivityInfo;
	}

	private static ProAccumulateSelectCardPhaseInfo _0024yBB(AccumulateSelectCardPhaseInfo _1)
	{
		ProAccumulateSelectCardPhaseInfo proAccumulateSelectCardPhaseInfo = new ProAccumulateSelectCardPhaseInfo();
		proAccumulateSelectCardPhaseInfo.PhaseId = _1.PhaseId;
		proAccumulateSelectCardPhaseInfo.PhaseCompleteTime = _1.PhaseLastSelectCardTime.Ticks;
		foreach (AccumulateSelectCardMilestoneInfo milestoneInfo in _1.MilestoneInfos)
		{
			proAccumulateSelectCardPhaseInfo.MilestoneInfos.Add(_0024zBB(milestoneInfo));
		}
		proAccumulateSelectCardPhaseInfo.PhaseSelectCardCount = _1.PhaseSelectCardCount;
		proAccumulateSelectCardPhaseInfo.HasClaimedPhaseReward = _1.HasClaimedPhaseReward;
		return proAccumulateSelectCardPhaseInfo;
	}

	public static AccumulateSelectCardPhaseInfo _0024YBB(ProAccumulateSelectCardPhaseInfo _1)
	{
		AccumulateSelectCardPhaseInfo accumulateSelectCardPhaseInfo = new AccumulateSelectCardPhaseInfo(_1.PhaseId);
		accumulateSelectCardPhaseInfo.PhaseLastSelectCardTime = new DateTime(_1.PhaseCompleteTime);
		foreach (ProAccumulateSelectCardMilestoneInfo milestoneInfo in _1.MilestoneInfos)
		{
			accumulateSelectCardPhaseInfo.MilestoneInfos.Add(_0024ZBB(milestoneInfo));
		}
		accumulateSelectCardPhaseInfo.PhaseSelectCardCount = _1.PhaseSelectCardCount;
		accumulateSelectCardPhaseInfo.HasClaimedPhaseReward = _1.HasClaimedPhaseReward;
		return accumulateSelectCardPhaseInfo;
	}

	public static ProAccumulateSelectCardMilestoneInfo _0024zBB(AccumulateSelectCardMilestoneInfo _1)
	{
		return new ProAccumulateSelectCardMilestoneInfo
		{
			MilestoneId = _1.MilestoneId,
			ClaimedTopRewardIndex = _1.ClaimedTopRewardIndex,
			HasClaimedMilestoneReward = _1.HasClaimedMilestoneReward
		};
	}

	public static AccumulateSelectCardMilestoneInfo _0024ZBB(ProAccumulateSelectCardMilestoneInfo _1)
	{
		return new AccumulateSelectCardMilestoneInfo(_1.MilestoneId)
		{
			ClaimedTopRewardIndex = _1.ClaimedTopRewardIndex,
			HasClaimedMilestoneReward = _1.HasClaimedMilestoneReward
		};
	}

	public static RiftChapterInfo _0024acB(ProRiftChapterInfo _1)
	{
		RiftChapterInfo riftChapterInfo = new RiftChapterInfo();
		riftChapterInfo.m_id = _1.ChapterId;
		riftChapterInfo.m_gainedRewardIndexes.AddRange(_1.GainedRewardIndexes);
		return riftChapterInfo;
	}

	public static ProRiftChapterInfo _0024AcB(RiftChapterInfo _1)
	{
		ProRiftChapterInfo proRiftChapterInfo = new ProRiftChapterInfo();
		proRiftChapterInfo.ChapterId = _1.m_id;
		proRiftChapterInfo.GainedRewardIndexes.AddRange(_1.m_gainedRewardIndexes);
		return proRiftChapterInfo;
	}

	public static RiftBattleLevelInfo _0024bcB(ProRiftSectionLevelInfo _1)
	{
		return new RiftBattleLevelInfo(_1.SeciontId)
		{
			m_grade = (RiftSectionGradeType)_1.Grade,
			m_challengeNums = _1.ChallengeNums
		};
	}

	public static ProRiftSectionLevelInfo _0024BcB(RiftBattleLevelInfo _1)
	{
		return new ProRiftSectionLevelInfo
		{
			SeciontId = _1.m_sectionId,
			Grade = (int)_1.m_grade,
			ChallengeNums = _1.m_challengeNums
		};
	}

	public static ProMarquee _0024ccB(Marquee _1)
	{
		return new ProMarquee
		{
			SendTime = _1.SendTime.Ticks,
			Title = _1.Title,
			Content = _1.Content
		};
	}

	public static Marquee _0024CcB(ProMarquee _1)
	{
		return new Marquee
		{
			SendTime = new DateTime(_1.SendTime),
			Title = _1.Title,
			Content = _1.Content
		};
	}

	public static FormatStringParamInfo _0024dcB(ProFormatStringParamInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new FormatStringParamInfo
		{
			Index = _1.Index,
			P1 = _1.P1,
			P2 = _1.P2,
			P3 = _1.P3
		};
	}

	public static ProFormatStringParamInfo _0024DcB(FormatStringParamInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProFormatStringParamInfo
		{
			Index = _1.Index,
			P1 = _1.P1,
			P2 = _1.P2,
			P3 = _1.P3
		};
	}

	public static PVPLobbyBattleReportInfo _0024ecB(ProPVPLobbyBattleReportInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		PVPLobbyBattleReportInfo pVPLobbyBattleReportInfo = new PVPLobbyBattleReportInfo();
		pVPLobbyBattleReportInfo.InstanceId = _1.InstanceId;
		pVPLobbyBattleReportInfo.BattleMode = (PVPLobbyBattleModeType)_1.BattleMode;
		pVPLobbyBattleReportInfo.ReportName = _1.ReportName;
		pVPLobbyBattleReportInfo.CreateTime = _1.CreateTime;
		pVPLobbyBattleReportInfo.AttackerInfo = _0024FcB(_1.AttackerInfo);
		pVPLobbyBattleReportInfo.DefenderInfo = _0024FcB(_1.DefenderInfo);
		pVPLobbyBattleReportInfo.BattleReportVersion = _1.BattleReportVersion;
		pVPLobbyBattleReportInfo.BattleLastMillisecond = _1.BattleLastMillisecond;
		pVPLobbyBattleReportInfo.WinUserId = _1.WinUserId;
		foreach (KeyValuePair<int, int> battleParamExt in _1.BattleParamExts)
		{
			pVPLobbyBattleReportInfo.BattleParamExt.set_Item((GameInitParamType)battleParamExt.Key, battleParamExt.Value);
		}
		return pVPLobbyBattleReportInfo;
	}

	public static ProPVPLobbyBattleReportInfo _0024EcB(PVPLobbyBattleReportInfo _1)
	{
		ProPVPLobbyBattleReportInfo proPVPLobbyBattleReportInfo = new ProPVPLobbyBattleReportInfo();
		proPVPLobbyBattleReportInfo.InstanceId = _1.InstanceId;
		proPVPLobbyBattleReportInfo.BattleMode = (int)_1.BattleMode;
		proPVPLobbyBattleReportInfo.ReportName = _1.ReportName;
		proPVPLobbyBattleReportInfo.CreateTime = _1.CreateTime;
		proPVPLobbyBattleReportInfo.AttackerInfo = _0024fcB(_1.AttackerInfo);
		proPVPLobbyBattleReportInfo.DefenderInfo = _0024fcB(_1.DefenderInfo);
		proPVPLobbyBattleReportInfo.BattleReportVersion = _1.BattleReportVersion;
		proPVPLobbyBattleReportInfo.BattleLastMillisecond = _1.BattleLastMillisecond;
		proPVPLobbyBattleReportInfo.WinUserId = _1.WinUserId;
		foreach (KeyValuePair<GameInitParamType, int> item in _1.BattleParamExt)
		{
			proPVPLobbyBattleReportInfo.BattleParamExts.set_Item((int)item.Key, item.Value);
		}
		return proPVPLobbyBattleReportInfo;
	}

	public static ProPVPLobbyPlayerSimpleInfo _0024fcB(PVPLobbyPlayerSimpleInfo _1)
	{
		ProPVPLobbyPlayerSimpleInfo proPVPLobbyPlayerSimpleInfo = new ProPVPLobbyPlayerSimpleInfo();
		proPVPLobbyPlayerSimpleInfo.SimpleInfo = new ProPlayerSimplestInfo();
		proPVPLobbyPlayerSimpleInfo.SimpleInfo.UserId = _1.UserId;
		proPVPLobbyPlayerSimpleInfo.SimpleInfo.PlayerName = _1.Name;
		proPVPLobbyPlayerSimpleInfo.SimpleInfo.HeadIcon = _1.HeadIcon;
		proPVPLobbyPlayerSimpleInfo.SimpleInfo.PlayerLevel = _1.Level;
		proPVPLobbyPlayerSimpleInfo.SimpleInfo.EquipTitleId = _1.EquipTitle;
		proPVPLobbyPlayerSimpleInfo.SimpleInfo.BattleShowIcon = _1.BattleShowIcon;
		proPVPLobbyPlayerSimpleInfo.Grade = _1.Grade;
		proPVPLobbyPlayerSimpleInfo.Score = _1.Score;
		proPVPLobbyPlayerSimpleInfo.Star = _1.Star;
		if (_1.AchieveTagIds != null)
		{
			proPVPLobbyPlayerSimpleInfo.AchieveTagIds.AddRange(_1.AchieveTagIds);
		}
		return proPVPLobbyPlayerSimpleInfo;
	}

	public static PVPLobbyPlayerSimpleInfo _0024FcB(ProPVPLobbyPlayerSimpleInfo _1)
	{
		PVPLobbyPlayerSimpleInfo pVPLobbyPlayerSimpleInfo = new PVPLobbyPlayerSimpleInfo();
		pVPLobbyPlayerSimpleInfo.UserId = _1.SimpleInfo.UserId;
		pVPLobbyPlayerSimpleInfo.Name = _1.SimpleInfo.PlayerName;
		pVPLobbyPlayerSimpleInfo.HeadIcon = _1.SimpleInfo.HeadIcon;
		pVPLobbyPlayerSimpleInfo.BattleShowIcon = _1.SimpleInfo.BattleShowIcon;
		pVPLobbyPlayerSimpleInfo.Level = _1.SimpleInfo.PlayerLevel;
		pVPLobbyPlayerSimpleInfo.EquipTitle = _1.SimpleInfo.EquipTitleId;
		pVPLobbyPlayerSimpleInfo.Grade = _1.Grade;
		pVPLobbyPlayerSimpleInfo.Score = _1.Score;
		pVPLobbyPlayerSimpleInfo.Star = _1.Star;
		pVPLobbyPlayerSimpleInfo.AchieveTagIds.AddRange(_1.AchieveTagIds);
		return pVPLobbyPlayerSimpleInfo;
	}

	public static ProPVPLobbyRoomInitInfo _0024gcB(PVPLobbyRoomInitInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProPVPLobbyRoomInitInfo proPVPLobbyRoomInitInfo = new ProPVPLobbyRoomInitInfo();
		if (_1.GameInitParams != null)
		{
			foreach (KeyValuePair<GameInitParamType, int> gameInitParam in _1.GameInitParams)
			{
				proPVPLobbyRoomInitInfo.GameInitParams.Add((int)gameInitParam.Key, gameInitParam.Value);
			}
		}
		if (_1.IgnoreCharIds != null)
		{
			foreach (int ignoreCharId in _1.IgnoreCharIds)
			{
				proPVPLobbyRoomInitInfo.IgnoreCharIds.Add(ignoreCharId);
			}
		}
		proPVPLobbyRoomInitInfo.RoomName = _1.RoomName;
		proPVPLobbyRoomInitInfo.RoomType = (int)_1.RoomType;
		proPVPLobbyRoomInitInfo.RoomPwd = _1.RoomPwd;
		proPVPLobbyRoomInitInfo.DanAtLeast = _1.DanAtLeast;
		proPVPLobbyRoomInitInfo.BattleSceneId = _1.BattleSceneId;
		return proPVPLobbyRoomInitInfo;
	}

	public static PVPLobbyRoomInitInfo _0024GcB(ProPVPLobbyRoomInitInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		PVPLobbyRoomInitInfo pVPLobbyRoomInitInfo = new PVPLobbyRoomInitInfo();
		if (_1.GameInitParams != null)
		{
			pVPLobbyRoomInitInfo.GameInitParams = new Dictionary<GameInitParamType, int>();
			foreach (KeyValuePair<int, int> gameInitParam in _1.GameInitParams)
			{
				pVPLobbyRoomInitInfo.GameInitParams.Add((GameInitParamType)gameInitParam.Key, gameInitParam.Value);
			}
		}
		if (_1.IgnoreCharIds != null)
		{
			pVPLobbyRoomInitInfo.IgnoreCharIds = new List<int>();
			foreach (int ignoreCharId in _1.IgnoreCharIds)
			{
				pVPLobbyRoomInitInfo.IgnoreCharIds.Add(ignoreCharId);
			}
		}
		pVPLobbyRoomInitInfo.RoomName = _1.RoomName;
		pVPLobbyRoomInitInfo.RoomType = (PVPLobbyRoomType)_1.RoomType;
		pVPLobbyRoomInitInfo.RoomPwd = _1.RoomPwd;
		pVPLobbyRoomInitInfo.DanAtLeast = _1.DanAtLeast;
		pVPLobbyRoomInitInfo.BattleSceneId = _1.BattleSceneId;
		return pVPLobbyRoomInitInfo;
	}

	public static ProPVPLobbyRoomBaseInfo _0024hcB(PVPLobbyRoomBaseInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProPVPLobbyRoomBaseInfo proPVPLobbyRoomBaseInfo = new ProPVPLobbyRoomBaseInfo();
		proPVPLobbyRoomBaseInfo.InitInfo = _0024gcB(_1.InitInfo);
		if (_1.PlayerInfos != null)
		{
			foreach (KeyValuePair<string, PVPLobbyRoomPlayerBaseInfo> playerInfo in _1.PlayerInfos)
			{
				proPVPLobbyRoomBaseInfo.PlayerInfos.Add(playerInfo.Key, _0024icB(playerInfo.Value));
			}
		}
		proPVPLobbyRoomBaseInfo.HostUserId = _1.HostUserId;
		foreach (KeyValuePair<string, bool> item in _1.PlayerState)
		{
			proPVPLobbyRoomBaseInfo.PlayerState.set_Item(item.Key, item.Value);
		}
		foreach (string disconnectUserId in _1.DisconnectUserIds)
		{
			proPVPLobbyRoomBaseInfo.DisconnectUserIds.Add(disconnectUserId);
		}
		proPVPLobbyRoomBaseInfo.RoomId = _1.RoomId;
		proPVPLobbyRoomBaseInfo.RoomSession = _1.RoomSession;
		proPVPLobbyRoomBaseInfo.GameSessionId = _1.GameSessionId;
		proPVPLobbyRoomBaseInfo.RoomState = (int)_1.RoomState;
		proPVPLobbyRoomBaseInfo.CreateTime = _1.CreateTime.Ticks;
		return proPVPLobbyRoomBaseInfo;
	}

	public static PVPLobbyRoomBaseInfo _0024HcB(ProPVPLobbyRoomBaseInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		PVPLobbyRoomBaseInfo pVPLobbyRoomBaseInfo = new PVPLobbyRoomBaseInfo();
		pVPLobbyRoomBaseInfo.InitInfo = _0024GcB(_1.InitInfo);
		if (_1.PlayerInfos != null)
		{
			pVPLobbyRoomBaseInfo.PlayerInfos = new Dictionary<string, PVPLobbyRoomPlayerBaseInfo>();
			foreach (KeyValuePair<string, ProPVPLobbyRoomPlayerBaseInfo> playerInfo in _1.PlayerInfos)
			{
				pVPLobbyRoomBaseInfo.PlayerInfos.Add(playerInfo.Key, _0024IcB(playerInfo.Value));
			}
		}
		pVPLobbyRoomBaseInfo.HostUserId = _1.HostUserId;
		foreach (KeyValuePair<string, bool> item in _1.PlayerState)
		{
			pVPLobbyRoomBaseInfo.PlayerState.set_Item(item.Key, item.Value);
		}
		foreach (string disconnectUserId in _1.DisconnectUserIds)
		{
			pVPLobbyRoomBaseInfo.DisconnectUserIds.Add(disconnectUserId);
		}
		pVPLobbyRoomBaseInfo.RoomId = _1.RoomId;
		pVPLobbyRoomBaseInfo.RoomSession = _1.RoomSession;
		pVPLobbyRoomBaseInfo.GameSessionId = _1.GameSessionId;
		pVPLobbyRoomBaseInfo.RoomState = (PVPLobbyRoomState)_1.RoomState;
		pVPLobbyRoomBaseInfo.CreateTime = new DateTime(_1.CreateTime);
		return pVPLobbyRoomBaseInfo;
	}

	public static ProPVPLobbyRoomPlayerBaseInfo _0024icB(PVPLobbyRoomPlayerBaseInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProPVPLobbyRoomPlayerBaseInfo proPVPLobbyRoomPlayerBaseInfo = new ProPVPLobbyRoomPlayerBaseInfo();
		if (_1.AchieveTagIds != null)
		{
			foreach (int achieveTagId in _1.AchieveTagIds)
			{
				proPVPLobbyRoomPlayerBaseInfo.AchieveTagIds.Add(achieveTagId);
			}
		}
		proPVPLobbyRoomPlayerBaseInfo.BaseInfo = _0024nYb(_1.BaseInfo);
		proPVPLobbyRoomPlayerBaseInfo.Grade = _1.Grade;
		proPVPLobbyRoomPlayerBaseInfo.Score = _1.Score;
		proPVPLobbyRoomPlayerBaseInfo.Star = _1.Star;
		return proPVPLobbyRoomPlayerBaseInfo;
	}

	public static PVPLobbyRoomPlayerBaseInfo _0024IcB(ProPVPLobbyRoomPlayerBaseInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		PVPLobbyRoomPlayerBaseInfo pVPLobbyRoomPlayerBaseInfo = new PVPLobbyRoomPlayerBaseInfo();
		if (_1.AchieveTagIds != null)
		{
			pVPLobbyRoomPlayerBaseInfo.AchieveTagIds = new List<int>();
			foreach (int achieveTagId in _1.AchieveTagIds)
			{
				pVPLobbyRoomPlayerBaseInfo.AchieveTagIds.Add(achieveTagId);
			}
		}
		pVPLobbyRoomPlayerBaseInfo.BaseInfo = _0024mYb(_1.BaseInfo);
		pVPLobbyRoomPlayerBaseInfo.Grade = _1.Grade;
		pVPLobbyRoomPlayerBaseInfo.Score = _1.Score;
		pVPLobbyRoomPlayerBaseInfo.Star = _1.Star;
		return pVPLobbyRoomPlayerBaseInfo;
	}

	public static ProGSPVPLobbyInfo _0024jcB(GSPVPLobbyInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProGSPVPLobbyInfo proGSPVPLobbyInfo = new ProGSPVPLobbyInfo();
		proGSPVPLobbyInfo.CurRoomInfo = _0024hcB(_1.CurRoomInfo);
		if (_1.TeamBoxInfos != null)
		{
			foreach (KeyValuePair<int, List<int>> teamBoxInfo in _1.TeamBoxInfos)
			{
				ProInt32List proInt32List = new ProInt32List();
				proInt32List.Values.AddRange(teamBoxInfo.Value);
				proGSPVPLobbyInfo.TeamBoxInfos.set_Item(teamBoxInfo.Key, proInt32List);
			}
		}
		if (_1.TeamBoxReInforceIds != null)
		{
			foreach (KeyValuePair<int, List<int>> teamBoxReInforceId in _1.TeamBoxReInforceIds)
			{
				ProInt32List proInt32List2 = new ProInt32List();
				proInt32List2.Values.AddRange(teamBoxReInforceId.Value);
				proGSPVPLobbyInfo.TeamBoxReInforceInfos.set_Item(teamBoxReInforceId.Key, proInt32List2);
			}
		}
		return proGSPVPLobbyInfo;
	}

	public static GSPVPLobbyInfo _0024JcB(ProGSPVPLobbyInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		GSPVPLobbyInfo gSPVPLobbyInfo = new GSPVPLobbyInfo();
		gSPVPLobbyInfo.CurRoomInfo = _0024HcB(_1.CurRoomInfo);
		foreach (KeyValuePair<int, ProInt32List> teamBoxInfo in _1.TeamBoxInfos)
		{
			List<int> list = new List<int>();
			list.AddRange(teamBoxInfo.Value.Values);
			if (list.Count > 0)
			{
				gSPVPLobbyInfo.TeamBoxInfos.set_Item(teamBoxInfo.Key, list);
			}
		}
		foreach (KeyValuePair<int, ProInt32List> teamBoxReInforceInfo in _1.TeamBoxReInforceInfos)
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

	public static ProPVPLobbyRoomUpdateState _0024kcB(PVPLobbyRoomUpdateState _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProPVPLobbyRoomUpdateState proPVPLobbyRoomUpdateState = new ProPVPLobbyRoomUpdateState();
		proPVPLobbyRoomUpdateState.RoomId = _1.RoomId;
		proPVPLobbyRoomUpdateState.RoomSession = _1.RoomSession;
		proPVPLobbyRoomUpdateState.RoomState = (int)_1.RoomState;
		proPVPLobbyRoomUpdateState.HostUserId = _1.HostUserId;
		proPVPLobbyRoomUpdateState.RoomClosed = _1.RoomClosed;
		if (_1.PlayerState != null)
		{
			foreach (KeyValuePair<string, bool> item in _1.PlayerState)
			{
				proPVPLobbyRoomUpdateState.PlayerState.Add(item.Key, item.Value);
			}
		}
		if (_1.DisconnectUserIds != null)
		{
			foreach (string disconnectUserId in _1.DisconnectUserIds)
			{
				proPVPLobbyRoomUpdateState.DisconnectUserIds.Add(disconnectUserId);
			}
		}
		proPVPLobbyRoomUpdateState.InitInfo = _0024gcB(_1.InitInfo);
		proPVPLobbyRoomUpdateState.RemoveUserId = _1.RemoveUserId;
		proPVPLobbyRoomUpdateState.AddUserInfo = _0024icB(_1.AddUserInfo);
		proPVPLobbyRoomUpdateState.GameSessionId = _1.GameSessionId;
		return proPVPLobbyRoomUpdateState;
	}

	public static PVPLobbyRoomUpdateState _0024KcB(ProPVPLobbyRoomUpdateState _1)
	{
		if (_1 == null)
		{
			return null;
		}
		PVPLobbyRoomUpdateState pVPLobbyRoomUpdateState = new PVPLobbyRoomUpdateState();
		pVPLobbyRoomUpdateState.RoomId = _1.RoomId;
		pVPLobbyRoomUpdateState.RoomSession = _1.RoomSession;
		pVPLobbyRoomUpdateState.RoomState = (PVPLobbyRoomState)_1.RoomState;
		pVPLobbyRoomUpdateState.HostUserId = _1.HostUserId;
		pVPLobbyRoomUpdateState.RoomClosed = _1.RoomClosed;
		if (_1.PlayerState != null && _1.PlayerState.Count > 0)
		{
			pVPLobbyRoomUpdateState.PlayerState = new Dictionary<string, bool>();
			foreach (KeyValuePair<string, bool> item in _1.PlayerState)
			{
				pVPLobbyRoomUpdateState.PlayerState.Add(item.Key, item.Value);
			}
		}
		if (_1.DisconnectUserIds != null && _1.DisconnectUserIds.Count > 0)
		{
			pVPLobbyRoomUpdateState.DisconnectUserIds = new List<string>();
			pVPLobbyRoomUpdateState.DisconnectUserIds.AddRange(_1.DisconnectUserIds);
		}
		pVPLobbyRoomUpdateState.InitInfo = _0024GcB(_1.InitInfo);
		pVPLobbyRoomUpdateState.RemoveUserId = _1.RemoveUserId;
		pVPLobbyRoomUpdateState.AddUserInfo = _0024IcB(_1.AddUserInfo);
		pVPLobbyRoomUpdateState.GameSessionId = _1.GameSessionId;
		return pVPLobbyRoomUpdateState;
	}

	public static PassLevelRecordCharInfo _0024lcB(ProPassLevelRecordCharInfo _1)
	{
		return new PassLevelRecordCharInfo
		{
			CharId = _1.CharId,
			Level = _1.Level,
			SkinId = _1.SkinId,
			Rarity = (Rarity)_1.Rarity
		};
	}

	public static ProPassLevelRecordCharInfo _0024LcB(PassLevelRecordCharInfo _1)
	{
		return new ProPassLevelRecordCharInfo
		{
			CharId = _1.CharId,
			Level = _1.Level,
			SkinId = _1.SkinId,
			Rarity = (int)_1.Rarity
		};
	}

	public static PassLevelRecordSummaryInfo _0024mcB(ProPassLevelRecordSummaryInfo _1)
	{
		PassLevelRecordSummaryInfo passLevelRecordSummaryInfo = new PassLevelRecordSummaryInfo
		{
			TurnCount = _1.TurnCount,
			BattlePower = _1.BattlePower,
			InstanceId = _1.InstanceId
		};
		foreach (ProPassLevelRecordCharInfo charInfo in _1.CharInfoList)
		{
			if (charInfo != null)
			{
				passLevelRecordSummaryInfo.CharInfoList.Add(_0024lcB(charInfo));
			}
		}
		return passLevelRecordSummaryInfo;
	}

	public static ProPassLevelRecordSummaryInfo _0024McB(PassLevelRecordSummaryInfo _1)
	{
		ProPassLevelRecordSummaryInfo proPassLevelRecordSummaryInfo = new ProPassLevelRecordSummaryInfo
		{
			TurnCount = _1.TurnCount,
			BattlePower = _1.BattlePower,
			InstanceId = _1.InstanceId
		};
		foreach (PassLevelRecordCharInfo charInfo in _1.CharInfoList)
		{
			if (charInfo != null)
			{
				proPassLevelRecordSummaryInfo.CharInfoList.Add(_0024LcB(charInfo));
			}
		}
		return proPassLevelRecordSummaryInfo;
	}

	public static PeakArenaMatchStats _0024ncB(ProPeakArenaMatchStats _1)
	{
		if (_1 == null)
		{
			return null;
		}
		PeakArenaMatchStats peakArenaMatchStats = new PeakArenaMatchStats();
		peakArenaMatchStats.Matches = _1.Matches;
		peakArenaMatchStats.RecentMatchResults.AddRange(_1.RecentMatchResults);
		peakArenaMatchStats.IgnorePlayers.AddRange(_1.IgnorePlayers);
		peakArenaMatchStats.ConsecutiveWins = _1.ConsecutiveWins;
		peakArenaMatchStats.Wins = _1.Wins;
		return peakArenaMatchStats;
	}

	public static ProPeakArenaMatchStats _0024NcB(PeakArenaMatchStats _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProPeakArenaMatchStats proPeakArenaMatchStats = new ProPeakArenaMatchStats();
		proPeakArenaMatchStats.Matches = _1.Matches;
		proPeakArenaMatchStats.RecentMatchResults.AddRange(_1.RecentMatchResults);
		proPeakArenaMatchStats.IgnorePlayers.AddRange(_1.IgnorePlayers);
		proPeakArenaMatchStats.ConsecutiveWins = _1.ConsecutiveWins;
		proPeakArenaMatchStats.Wins = _1.Wins;
		return proPeakArenaMatchStats;
	}

	public static PeakArenaSeasonInfo _0024ocB(ProPeakArenaSeasonInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		PeakArenaSeasonInfo peakArenaSeasonInfo = new PeakArenaSeasonInfo();
		peakArenaSeasonInfo.WeekFirstWinDate = new DateTime(_1.WeekFirstWinDate);
		peakArenaSeasonInfo.WeekFirstWinRewardStatus = _1.WeekFirstWinRewardStatus;
		peakArenaSeasonInfo.ReachGradeRewardAcquired.AddRange(_1.ReachGradeRewardAcquired);
		peakArenaSeasonInfo.WeekGradeRewardAcquired.AddRange(_1.WeekGradeRewardAcquired);
		peakArenaSeasonInfo.RankingMatch = _0024ncB(_1.RankingMatch);
		peakArenaSeasonInfo.LeisureMatch = _0024ncB(_1.LeisureMatch);
		foreach (ProDictionary historicalScoreInfo in _1.HistoricalScoreInfos)
		{
			peakArenaSeasonInfo.HistoricalScoreInfos.Add(historicalScoreInfo.Key, historicalScoreInfo.Value);
		}
		peakArenaSeasonInfo.BetInfo = _0024kCB(_1.BetInfo);
		peakArenaSeasonInfo.ProtectItemUseCount = _1.ProtectItemUseCount;
		return peakArenaSeasonInfo;
	}

	public static ProPeakArenaSeasonInfo _0024OcB(PeakArenaSeasonInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProPeakArenaSeasonInfo proPeakArenaSeasonInfo = new ProPeakArenaSeasonInfo();
		proPeakArenaSeasonInfo.WeekFirstWinRewardStatus = _1.WeekFirstWinRewardStatus;
		proPeakArenaSeasonInfo.WeekFirstWinDate = _1.WeekFirstWinDate.Ticks;
		proPeakArenaSeasonInfo.ReachGradeRewardAcquired.AddRange(_1.ReachGradeRewardAcquired);
		proPeakArenaSeasonInfo.WeekGradeRewardAcquired.AddRange(_1.WeekGradeRewardAcquired);
		proPeakArenaSeasonInfo.LeisureMatch = _0024NcB(_1.LeisureMatch);
		proPeakArenaSeasonInfo.RankingMatch = _0024NcB(_1.RankingMatch);
		foreach (KeyValuePair<int, int> historicalScoreInfo in _1.HistoricalScoreInfos)
		{
			proPeakArenaSeasonInfo.HistoricalScoreInfos.Add(_0024kYb(historicalScoreInfo));
		}
		proPeakArenaSeasonInfo.BetInfo = _0024KCB(_1.BetInfo);
		proPeakArenaSeasonInfo.ProtectItemUseCount = _1.ProtectItemUseCount;
		return proPeakArenaSeasonInfo;
	}

	public static PeakArenaPlayerInfo _0024pcB(ProPeakArenaPlayerInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		PeakArenaPlayerInfo info = new PeakArenaPlayerInfo();
		info.Score = _1.Score;
		info.PreRankingScore = _1.PreRankingScore;
		info.Grade = _1.Grade;
		info.Hot = _1.Hot;
		info.Star = _1.Star;
		info.TodaysQuickLeavingCount = _1.TodaysQuickLeavingCount;
		info.MatchmakingBannedTime = new DateTime(_1.MatchmakingBannedTime);
		info.SharedBattleRecordTimes = _1.SharedBattleRecordTimes;
		info.UseProtectItemType = _1.UseProtectItemType;
		info.ActivityProtectItemCount = _1.ActivityProtectItemCount;
		info.IsInherit = _1.IsInherit;
		if (_1.SelectedPublicBoxCharInfos.Count > 0)
		{
			info.SelectedPublicBoxCharInfos.AddRange(_1.SelectedPublicBoxCharInfos);
		}
		if (_1.SelectedSelfBoxCharInfos.Count > 0)
		{
			info.SelectedSelfBoxCharInfos.AddRange(_1.SelectedSelfBoxCharInfos);
		}
		if (_1.PublicBoxCharInfos.Count > 0)
		{
			_1.PublicBoxCharInfos.ForEach((ProPeakArenaSelectedPublicBoxCharacterInfo proPeakArenaSelectedPublicBoxCharacterInfo) =>
			{
				info.PublicBoxCharInfos.Add(_0024ucB(proPeakArenaSelectedPublicBoxCharacterInfo));
			});
		}
		if (_1.SelfPreparedCharInfos.Count > 0)
		{
			info.SelfPreparedCharInfos.AddRange(_1.SelfPreparedCharInfos);
		}
		if (_1.SelectedReInforceIds.Count > 0)
		{
			info.SelectedReInforceIds.AddRange(_1.SelectedReInforceIds);
		}
		if (_1.SelectedSelfBoxCharInfosOfPlus.Count > 0)
		{
			info.SelectedSelfBoxCharInfosOfPlus.AddRange(_1.SelectedSelfBoxCharInfosOfPlus);
		}
		if (_1.SelectedReInforceIdsOfPlus.Count > 0)
		{
			info.SelectedReInforceIdsOfPlus.AddRange(_1.SelectedReInforceIdsOfPlus);
		}
		if (_1.SelectedSelfBoxCharInfosOfOldWorld.Count > 0)
		{
			info.SelectedSelfBoxCharInfosOfOldWorld.AddRange(_1.SelectedSelfBoxCharInfosOfOldWorld);
		}
		if (_1.PublicBoxCharCustomInfos.Count > 0)
		{
			foreach (ProPeakArenaPublicBoxCharacterCustomInfo publicBoxCharCustomInfo in _1.PublicBoxCharCustomInfos)
			{
				PeakArenaPublicBoxCharacterCustomInfo peakArenaPublicBoxCharacterCustomInfo = _0024vcB(publicBoxCharCustomInfo);
				if (peakArenaPublicBoxCharacterCustomInfo != null)
				{
					info.PublicBoxCharCustomInfos.set_Item(peakArenaPublicBoxCharacterCustomInfo.CharId, peakArenaPublicBoxCharacterCustomInfo);
				}
			}
		}
		return info;
	}

	public static ProPeakArenaPlayerInfo _0024PcB(PeakArenaPlayerInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProPeakArenaPlayerInfo pbInfo = new ProPeakArenaPlayerInfo();
		pbInfo.Score = _1.Score;
		pbInfo.PreRankingScore = _1.PreRankingScore;
		pbInfo.Grade = _1.Grade;
		pbInfo.Hot = _1.Hot;
		pbInfo.Star = _1.Star;
		pbInfo.TodaysQuickLeavingCount = _1.TodaysQuickLeavingCount;
		pbInfo.MatchmakingBannedTime = _1.MatchmakingBannedTime.Ticks;
		pbInfo.SharedBattleRecordTimes = _1.SharedBattleRecordTimes;
		pbInfo.UseProtectItemType = _1.UseProtectItemType;
		pbInfo.ActivityProtectItemCount = _1.ActivityProtectItemCount;
		pbInfo.IsInherit = _1.IsInherit;
		if (_1.SelectedPublicBoxCharInfos.Count > 0)
		{
			pbInfo.SelectedPublicBoxCharInfos.AddRange(_1.SelectedPublicBoxCharInfos);
		}
		if (_1.SelectedSelfBoxCharInfos.Count > 0)
		{
			pbInfo.SelectedSelfBoxCharInfos.AddRange(_1.SelectedSelfBoxCharInfos);
		}
		if (_1.PublicBoxCharInfos.Count > 0)
		{
			_1.PublicBoxCharInfos.ForEach((PeakArenaSelectedPublicBoxCharacterInfo peakArenaSelectedPublicBoxCharacterInfo) =>
			{
				pbInfo.PublicBoxCharInfos.Add(_0024UcB(peakArenaSelectedPublicBoxCharacterInfo));
			});
		}
		if (_1.SelfPreparedCharInfos.Count > 0)
		{
			pbInfo.SelfPreparedCharInfos.AddRange(_1.SelfPreparedCharInfos);
		}
		if (_1.SelectedReInforceIds.Count > 0)
		{
			pbInfo.SelectedReInforceIds.AddRange(_1.SelectedReInforceIds);
		}
		if (_1.SelectedSelfBoxCharInfosOfPlus.Count > 0)
		{
			pbInfo.SelectedSelfBoxCharInfosOfPlus.AddRange(_1.SelectedSelfBoxCharInfosOfPlus);
		}
		if (_1.SelectedReInforceIdsOfPlus.Count > 0)
		{
			pbInfo.SelectedReInforceIdsOfPlus.AddRange(_1.SelectedReInforceIdsOfPlus);
		}
		if (_1.SelectedSelfBoxCharInfosOfOldWorld.Count > 0)
		{
			pbInfo.SelectedSelfBoxCharInfosOfOldWorld.AddRange(_1.SelectedSelfBoxCharInfosOfOldWorld);
		}
		foreach (KeyValuePair<int, PeakArenaPublicBoxCharacterCustomInfo> publicBoxCharCustomInfo in _1.PublicBoxCharCustomInfos)
		{
			ProPeakArenaPublicBoxCharacterCustomInfo proPeakArenaPublicBoxCharacterCustomInfo = _0024VcB(publicBoxCharCustomInfo.Value);
			if (proPeakArenaPublicBoxCharacterCustomInfo != null)
			{
				pbInfo.PublicBoxCharCustomInfos.Add(proPeakArenaPublicBoxCharacterCustomInfo);
			}
		}
		return pbInfo;
	}

	public static PeakArenaRankListPlayerInfo _0024qcB(ProPeakArenaRankListPlayerInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new PeakArenaRankListPlayerInfo
		{
			Grade = _1.Grade,
			HeadIcon = _1.HeadIcon,
			Name = _1.Name,
			Score = _1.Score,
			Star = _1.Star,
			Level = _1.Level
		};
	}

	public static ProPeakArenaRankListPlayerInfo _0024QcB(PeakArenaRankListPlayerInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProPeakArenaRankListPlayerInfo
		{
			Grade = _1.Grade,
			HeadIcon = _1.HeadIcon,
			Name = _1.Name,
			Score = _1.Score,
			Star = _1.Star,
			Level = _1.Level
		};
	}

	public static PeakArenaRankListUserSummary _0024rcB(ProPeakArenaRankListUserSummary _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new PeakArenaRankListUserSummary
		{
			UserSummary = _0024jZb(_1.UserSummary),
			Score = _1.Score,
			Star = _1.Star,
			Grade = _1.Grade
		};
	}

	public static ProPeakArenaRankListUserSummary _0024RcB(PeakArenaRankListUserSummary _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProPeakArenaRankListUserSummary
		{
			UserSummary = _0024IZb(_1.UserSummary),
			Score = _1.Score,
			Star = _1.Star,
			Grade = _1.Grade
		};
	}

	public static PeakArenaBattleReportInfo _0024scB(ProPeakArenaBattleReportInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new PeakArenaBattleReportInfo
		{
			InstanceId = _1.InstanceId,
			BattleMode = _1.BattleMode,
			BattleIndex = _1.BattleIndex,
			BattleType = _1.BattleType,
			ReportName = _1.ReportName,
			CreateTime = _1.CreateTime,
			AttackerInfo = _0024TcB(_1.AttackerInfo),
			DefenderInfo = _0024TcB(_1.DefenderInfo),
			BattleReportVersion = _1.BattleReportVersion,
			BattleLastMillisecond = _1.BattleLastMillisecond,
			WinUserId = _1.WinUserId
		};
	}

	public static ProPeakArenaBattleReportInfo _0024ScB(PeakArenaBattleReportInfo _1)
	{
		return new ProPeakArenaBattleReportInfo
		{
			InstanceId = _1.InstanceId,
			BattleMode = _1.BattleMode,
			BattleIndex = _1.BattleIndex,
			BattleType = _1.BattleType,
			ReportName = _1.ReportName,
			CreateTime = _1.CreateTime,
			AttackerInfo = _0024tcB(_1.AttackerInfo),
			DefenderInfo = _0024tcB(_1.DefenderInfo),
			BattleReportVersion = _1.BattleReportVersion,
			BattleLastMillisecond = _1.BattleLastMillisecond,
			WinUserId = _1.WinUserId
		};
	}

	public static ProPeakArenaReportPlayerSimpleInfo _0024tcB(PeakArenaPlayerSimpleInfo _1)
	{
		ProPeakArenaReportPlayerSimpleInfo proPeakArenaReportPlayerSimpleInfo = new ProPeakArenaReportPlayerSimpleInfo();
		proPeakArenaReportPlayerSimpleInfo.SimpleInfo = new ProPlayerSimplestInfo();
		proPeakArenaReportPlayerSimpleInfo.SimpleInfo.UserId = _1.UserId;
		proPeakArenaReportPlayerSimpleInfo.SimpleInfo.PlayerName = _1.Name;
		proPeakArenaReportPlayerSimpleInfo.SimpleInfo.HeadIcon = _1.HeadIcon;
		proPeakArenaReportPlayerSimpleInfo.SimpleInfo.PlayerLevel = _1.Level;
		proPeakArenaReportPlayerSimpleInfo.SimpleInfo.EquipTitleId = _1.EquipTitle;
		proPeakArenaReportPlayerSimpleInfo.SimpleInfo.BattleShowIcon = _1.BattleShowIcon;
		proPeakArenaReportPlayerSimpleInfo.Grade = _1.Grade;
		proPeakArenaReportPlayerSimpleInfo.Score = _1.Score;
		proPeakArenaReportPlayerSimpleInfo.TotalDamage = _1.TotalDamage;
		proPeakArenaReportPlayerSimpleInfo.Star = _1.Star;
		proPeakArenaReportPlayerSimpleInfo.MatchWinCount = _1.MatchWinCount;
		if (_1.AchieveTagIds != null)
		{
			proPeakArenaReportPlayerSimpleInfo.AchieveTagIds.AddRange(_1.AchieveTagIds);
		}
		return proPeakArenaReportPlayerSimpleInfo;
	}

	public static PeakArenaPlayerSimpleInfo _0024TcB(ProPeakArenaReportPlayerSimpleInfo _1)
	{
		PeakArenaPlayerSimpleInfo peakArenaPlayerSimpleInfo = new PeakArenaPlayerSimpleInfo();
		peakArenaPlayerSimpleInfo.UserId = _1.SimpleInfo.UserId;
		peakArenaPlayerSimpleInfo.Name = _1.SimpleInfo.PlayerName;
		peakArenaPlayerSimpleInfo.HeadIcon = _1.SimpleInfo.HeadIcon;
		peakArenaPlayerSimpleInfo.BattleShowIcon = _1.SimpleInfo.BattleShowIcon;
		peakArenaPlayerSimpleInfo.Level = _1.SimpleInfo.PlayerLevel;
		peakArenaPlayerSimpleInfo.EquipTitle = _1.SimpleInfo.EquipTitleId;
		peakArenaPlayerSimpleInfo.Grade = _1.Grade;
		peakArenaPlayerSimpleInfo.Score = _1.Score;
		peakArenaPlayerSimpleInfo.TotalDamage = _1.TotalDamage;
		peakArenaPlayerSimpleInfo.Star = _1.Star;
		peakArenaPlayerSimpleInfo.MatchWinCount = _1.MatchWinCount;
		peakArenaPlayerSimpleInfo.AchieveTagIds.AddRange(_1.AchieveTagIds);
		return peakArenaPlayerSimpleInfo;
	}

	public static PeakArenaSelectedPublicBoxCharacterInfo _0024ucB(ProPeakArenaSelectedPublicBoxCharacterInfo _1)
	{
		return new PeakArenaSelectedPublicBoxCharacterInfo
		{
			UserId = _1.UserId,
			CharInstance = _0024Pwb(_1.CharInstance)
		};
	}

	public static ProPeakArenaSelectedPublicBoxCharacterInfo _0024UcB(PeakArenaSelectedPublicBoxCharacterInfo _1)
	{
		return new ProPeakArenaSelectedPublicBoxCharacterInfo
		{
			UserId = _1.UserId,
			CharInstance = _0024Owb(_1.CharInstance)
		};
	}

	public static PeakArenaPublicBoxCharacterCustomInfo _0024vcB(ProPeakArenaPublicBoxCharacterCustomInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		PeakArenaPublicBoxCharacterCustomInfo peakArenaPublicBoxCharacterCustomInfo = new PeakArenaPublicBoxCharacterCustomInfo(_1.CharId);
		peakArenaPublicBoxCharacterCustomInfo.SelectedActiveSkillIds.AddRange(_1.SelectedActiveSkillIds);
		peakArenaPublicBoxCharacterCustomInfo.SelectedPassiveSkillIds.AddRange(_1.SelectedPassiveSkillIds);
		return peakArenaPublicBoxCharacterCustomInfo;
	}

	public static ProPeakArenaPublicBoxCharacterCustomInfo _0024VcB(PeakArenaPublicBoxCharacterCustomInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProPeakArenaPublicBoxCharacterCustomInfo proPeakArenaPublicBoxCharacterCustomInfo = new ProPeakArenaPublicBoxCharacterCustomInfo();
		proPeakArenaPublicBoxCharacterCustomInfo.CharId = _1.CharId;
		proPeakArenaPublicBoxCharacterCustomInfo.SelectedActiveSkillIds.AddRange(_1.SelectedActiveSkillIds);
		proPeakArenaPublicBoxCharacterCustomInfo.SelectedPassiveSkillIds.AddRange(_1.SelectedPassiveSkillIds);
		return proPeakArenaPublicBoxCharacterCustomInfo;
	}

	public static BanPickInfo _0024wcB(ProBanPickInfo _1)
	{
		BanPickInfo banPickInfo = new BanPickInfo();
		banPickInfo.m_playerCtxKey = _1.UserId;
		banPickInfo.m_banPickType = _1.BanPickType;
		banPickInfo.m_round = _1.Round;
		banPickInfo.m_targetIds.AddRange(_1.TargetIds);
		return banPickInfo;
	}

	public static ProBanPickInfo _0024WcB(BanPickInfo _1)
	{
		ProBanPickInfo proBanPickInfo = new ProBanPickInfo();
		proBanPickInfo.UserId = _1.m_playerCtxKey;
		proBanPickInfo.BanPickType = _1.m_banPickType;
		proBanPickInfo.Round = _1.m_round;
		proBanPickInfo.TargetIds.AddRange(_1.m_targetIds);
		return proBanPickInfo;
	}

	public static ProPeakArenaBattleTeam _0024xcB(PlayerPeakArenaBattleTeam _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProPeakArenaBattleTeam proPeakArenaBattleTeam = new ProPeakArenaBattleTeam();
		proPeakArenaBattleTeam.SelfCharIds.AddRange(_1.SelfCharIds);
		proPeakArenaBattleTeam.SelfPreparedCharIds.AddRange(_1.SelfPreparedCharIds);
		proPeakArenaBattleTeam.PublicBoxCharIds.AddRange(_1.PublicBoxCharIds);
		return proPeakArenaBattleTeam;
	}

	public static PlayerPeakArenaBattleTeam _0024XcB(ProPeakArenaBattleTeam _1)
	{
		if (_1 == null)
		{
			return null;
		}
		PlayerPeakArenaBattleTeam playerPeakArenaBattleTeam = new PlayerPeakArenaBattleTeam();
		playerPeakArenaBattleTeam.SelfCharIds.AddRange(_1.SelfCharIds);
		playerPeakArenaBattleTeam.SelfPreparedCharIds.AddRange(_1.SelfPreparedCharIds);
		playerPeakArenaBattleTeam.PublicBoxCharIds.AddRange(_1.PublicBoxCharIds);
		return playerPeakArenaBattleTeam;
	}

	public static ProPeakArenaPlayOffPlayerInfo _0024ycB(PeakArenaPlayOffPlayerInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProPeakArenaPlayOffPlayerInfo
		{
			UserId = _1.UserId,
			Jetton = _1.Jetton,
			BattleTeam = _0024xcB(_1.BattleTeam)
		};
	}

	public static PeakArenaPlayOffPlayerInfo _0024YcB(ProPeakArenaPlayOffPlayerInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new PeakArenaPlayOffPlayerInfo
		{
			UserId = _1.UserId,
			Jetton = _1.Jetton,
			BattleTeam = _0024XcB(_1.BattleTeam)
		};
	}

	public static ProPeakArenaPlayOffBattleInfo _0024zcB(PeakArenaPlayOffBattleInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProPeakArenaPlayOffBattleInfo
		{
			PlayerOnLeftReady = _1.PlayerOnLeftReady,
			PlayerOnRightReady = _1.PlayerOnRightReady,
			WinnerId = _1.WinnerId,
			BattleEndTime = _1.BattleEndTime.Ticks,
			BattleId = _1.BattleId,
			BattleReportId = _1.BattleReportId
		};
	}

	public static PeakArenaPlayOffBattleInfo _0024ZcB(ProPeakArenaPlayOffBattleInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new PeakArenaPlayOffBattleInfo
		{
			PlayerOnLeftReady = _1.PlayerOnLeftReady,
			PlayerOnRightReady = _1.PlayerOnRightReady,
			WinnerId = _1.WinnerId,
			BattleEndTime = new DateTime(_1.BattleEndTime),
			BattleId = _1.BattleId,
			BattleReportId = _1.BattleReportId
		};
	}

	public static ProPeakArenaPlayOffMatchupInfo _0024aCB(PeakArenaPlayOffMatchupInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProPeakArenaPlayOffMatchupInfo pbInfo = new ProPeakArenaPlayOffMatchupInfo
		{
			Round = _1.Round,
			MatchupId = _1.MatchupId,
			PlayerOnLeft = _0024ycB(_1.PlayerOnLeft),
			PlayerOnRight = _0024ycB(_1.PlayerOnRight),
			WinnerId = _1.WinnerId,
			NextMatchupId = _1.NextMatchupId,
			PrevLeftMatchupId = _1.PrevLeftMatchupId,
			PrevRightMatchupId = _1.PrevRightMatchupId
		};
		_1.BattleInfos.ForEach((PeakArenaPlayOffBattleInfo peakArenaPlayOffBattleInfo) =>
		{
			pbInfo.BattleInfos.Add(_0024zcB(peakArenaPlayOffBattleInfo));
		});
		return pbInfo;
	}

	public static PeakArenaPlayOffMatchupInfo _0024ACB(ProPeakArenaPlayOffMatchupInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		PeakArenaPlayOffMatchupInfo info = new PeakArenaPlayOffMatchupInfo
		{
			Round = _1.Round,
			MatchupId = _1.MatchupId,
			PlayerOnLeft = _0024YcB(_1.PlayerOnLeft),
			PlayerOnRight = _0024YcB(_1.PlayerOnRight),
			WinnerId = _1.WinnerId,
			NextMatchupId = _1.NextMatchupId,
			PrevLeftMatchupId = _1.PrevLeftMatchupId,
			PrevRightMatchupId = _1.PrevRightMatchupId
		};
		_1.BattleInfos.ForEach((ProPeakArenaPlayOffBattleInfo proPeakArenaPlayOffBattleInfo) =>
		{
			info.BattleInfos.Add(_0024ZcB(proPeakArenaPlayOffBattleInfo));
		});
		return info;
	}

	public static ProPeakArenaGlobalSeasonInfo _0024bCB(PeakArenaGlobalSeasonInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProPeakArenaGlobalSeasonInfo pbInfo = new ProPeakArenaGlobalSeasonInfo
		{
			Season = _1.Season,
			SeasonEndTime = _1.SeasonEndTime.Ticks
		};
		_1.MatchupInfos.ForEach((PeakArenaPlayOffMatchupInfo peakArenaPlayOffMatchupInfo) =>
		{
			pbInfo.MatchupInfos.Add(_0024aCB(peakArenaPlayOffMatchupInfo));
		});
		return pbInfo;
	}

	public static PeakArenaGlobalSeasonInfo _0024BCB(ProPeakArenaGlobalSeasonInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		PeakArenaGlobalSeasonInfo info = new PeakArenaGlobalSeasonInfo
		{
			Season = _1.Season,
			SeasonEndTime = new DateTime(_1.SeasonEndTime)
		};
		_1.MatchupInfos.ForEach((ProPeakArenaPlayOffMatchupInfo proPeakArenaPlayOffMatchupInfo) =>
		{
			info.MatchupInfos.Add(_0024ACB(proPeakArenaPlayOffMatchupInfo));
		});
		return info;
	}

	public static PeakArenaPlayerPlayOffInfo _0024cCB(ProPlayerPlayOffInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new PeakArenaPlayerPlayOffInfo
		{
			UserId = _1.UserId,
			UpdatePrepareTeamTime = _1.UpdatePrepareTeamTime,
			MatchupId = _1.MatchupId,
			IsSelectFirstAction = _1.IsSelectFirstAction
		};
	}

	public static ProPlayerPlayOffInfo _0024CCB(PeakArenaPlayerPlayOffInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProPlayerPlayOffInfo
		{
			UserId = _1.UserId,
			UpdatePrepareTeamTime = _1.UpdatePrepareTeamTime,
			MatchupId = _1.MatchupId,
			IsSelectFirstAction = _1.IsSelectFirstAction
		};
	}

	public static BanPickCmd _0024dCB(ProBanPickCmd _1)
	{
		BanPickCmd banPickCmd = new BanPickCmd();
		banPickCmd.m_cmdType = (BanPickCmdType)_1.CmdType;
		banPickCmd.m_controllerId = (ControllerId)_1.ControllerId;
		banPickCmd.m_paramList.AddRange(_1.ParamList);
		return banPickCmd;
	}

	public static ProBanPickCmd _0024DCB(BanPickCmd _1)
	{
		ProBanPickCmd proBanPickCmd = new ProBanPickCmd();
		proBanPickCmd.CmdType = (int)_1.m_cmdType;
		proBanPickCmd.ControllerId = (int)_1.m_controllerId;
		proBanPickCmd.ParamList.AddRange(_1.m_paramList);
		return proBanPickCmd;
	}

	public static BanPickSimpleCharInfo _0024eCB(ProBanPickSimpleCharInfo _1)
	{
		return new BanPickSimpleCharInfo
		{
			m_charType = (CharInstanceInfoType)_1.CharType,
			m_charId = _1.CharId,
			m_star = _1.Star,
			m_level = _1.Level,
			m_currentSkin = _1.CurrentSkin
		};
	}

	public static ProBanPickSimpleCharInfo _0024ECB(BanPickSimpleCharInfo _1)
	{
		return new ProBanPickSimpleCharInfo
		{
			CharType = (int)_1.m_charType,
			CharId = _1.m_charId,
			Star = _1.m_star,
			Level = _1.m_level,
			CurrentSkin = _1.m_currentSkin
		};
	}

	public static BiPVPRoudInfo _0024fCB(ProBiPVPRoudInfo _1)
	{
		return new BiPVPRoudInfo
		{
			Round = _1.Round,
			RoundTime = _1.RoundTime,
			RoundHurt = _1.RoundHurt,
			RoundDamage = _1.RoundDamage,
			AutoFight = _1.AutoFight,
			AutoTime = _1.AutoTime
		};
	}

	public static ProBiPVPRoudInfo _0024FCB(BiPVPRoudInfo _1)
	{
		return new ProBiPVPRoudInfo
		{
			Round = _1.Round,
			RoundTime = _1.RoundTime,
			RoundHurt = _1.RoundHurt,
			RoundDamage = _1.RoundDamage,
			AutoFight = _1.AutoFight,
			AutoTime = _1.AutoTime
		};
	}

	public static BiPVPGradeInfo _0024gCB(ProBiPVPGradeInfo _1)
	{
		BiPVPGradeInfo biPVPGradeInfo = new BiPVPGradeInfo();
		biPVPGradeInfo.Adjustment = _1.Adjustment;
		foreach (ProBiPVPRoudInfo biRoundInfo in _1.BiRoundInfos)
		{
			BiPVPRoudInfo item = _0024fCB(biRoundInfo);
			biPVPGradeInfo.BiRoundInfos.Add(item);
		}
		return biPVPGradeInfo;
	}

	public static ProBiPVPGradeInfo _0024GCB(BiPVPGradeInfo _1)
	{
		ProBiPVPGradeInfo proBiPVPGradeInfo = new ProBiPVPGradeInfo();
		proBiPVPGradeInfo.Adjustment = _1.Adjustment;
		foreach (BiPVPRoudInfo biRoundInfo in _1.BiRoundInfos)
		{
			proBiPVPGradeInfo.BiRoundInfos.Add(_0024FCB(biRoundInfo));
		}
		return proBiPVPGradeInfo;
	}

	public static BattleRecordPVPGradeExtraInfo _0024hCB(ProBattleRecordPVPGradeExtraInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BattleRecordPVPGradeExtraInfo battleRecordPVPGradeExtraInfo = new BattleRecordPVPGradeExtraInfo();
		foreach (ProBiPVPGradeInfo gradeInfo in _1.GradeInfos)
		{
			BiPVPGradeInfo value = _0024gCB(gradeInfo);
			battleRecordPVPGradeExtraInfo.PlayerBiGradeInfos.set_Item(gradeInfo.UserId, value);
		}
		return battleRecordPVPGradeExtraInfo;
	}

	public static ProBattleRecordPVPGradeExtraInfo _0024HCB(BattleRecordPVPGradeExtraInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProBattleRecordPVPGradeExtraInfo proBattleRecordPVPGradeExtraInfo = new ProBattleRecordPVPGradeExtraInfo();
		foreach (KeyValuePair<string, BiPVPGradeInfo> playerBiGradeInfo in _1.PlayerBiGradeInfos)
		{
			ProBiPVPGradeInfo proBiPVPGradeInfo = _0024GCB(playerBiGradeInfo.Value);
			proBiPVPGradeInfo.UserId = playerBiGradeInfo.Key;
			proBattleRecordPVPGradeExtraInfo.GradeInfos.Add(proBiPVPGradeInfo);
		}
		return proBattleRecordPVPGradeExtraInfo;
	}

	public static BattleRecordBanPickExtraInfo _0024iCB(ProBattleRecordBanPickExtraInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BattleRecordBanPickExtraInfo battleRecordBanPickExtraInfo = new BattleRecordBanPickExtraInfo();
		foreach (ProPlayerBanPickCharInfo playerCharInfo in _1.PlayerCharInfoList)
		{
			ControllerId controllerId = (ControllerId)playerCharInfo.ControllerId;
			List<BanPickSimpleCharInfo> charList = new List<BanPickSimpleCharInfo>();
			playerCharInfo.CharInfoList.ForEach((ProBanPickSimpleCharInfo proBanPickSimpleCharInfo) =>
			{
				charList.Add(_0024eCB(proBanPickSimpleCharInfo));
			});
			battleRecordBanPickExtraInfo.m_playerCharInfos.Add(controllerId, charList);
		}
		foreach (ProBanPickCmd banPickCmd in _1.BanPickCmdList)
		{
			battleRecordBanPickExtraInfo.m_banPickCmdList.Add(_0024dCB(banPickCmd));
		}
		if (_1.GradeInfos != null)
		{
			foreach (ProBiPVPGradeInfo gradeInfo in _1.GradeInfos)
			{
				BiPVPGradeInfo value = _0024gCB(gradeInfo);
				battleRecordBanPickExtraInfo.PlayerBiGradeInfos.set_Item(gradeInfo.UserId, value);
			}
		}
		return battleRecordBanPickExtraInfo;
	}

	public static ProBattleRecordBanPickExtraInfo _0024ICB(BattleRecordBanPickExtraInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProBattleRecordBanPickExtraInfo proBattleRecordBanPickExtraInfo = new ProBattleRecordBanPickExtraInfo();
		foreach (KeyValuePair<ControllerId, List<BanPickSimpleCharInfo>> playerCharInfo in _1.m_playerCharInfos)
		{
			ProPlayerBanPickCharInfo pbPlayerCharInfo = new ProPlayerBanPickCharInfo
			{
				ControllerId = (int)playerCharInfo.Key
			};
			playerCharInfo.Value.ForEach((BanPickSimpleCharInfo banPickSimpleCharInfo) =>
			{
				pbPlayerCharInfo.CharInfoList.Add(_0024ECB(banPickSimpleCharInfo));
			});
			proBattleRecordBanPickExtraInfo.PlayerCharInfoList.Add(pbPlayerCharInfo);
		}
		foreach (BanPickCmd banPickCmd in _1.m_banPickCmdList)
		{
			proBattleRecordBanPickExtraInfo.BanPickCmdList.Add(_0024DCB(banPickCmd));
		}
		foreach (KeyValuePair<string, BiPVPGradeInfo> playerBiGradeInfo in _1.PlayerBiGradeInfos)
		{
			ProBiPVPGradeInfo proBiPVPGradeInfo = _0024GCB(playerBiGradeInfo.Value);
			proBiPVPGradeInfo.UserId = playerBiGradeInfo.Key;
			proBattleRecordBanPickExtraInfo.GradeInfos.Add(proBiPVPGradeInfo);
		}
		return proBattleRecordBanPickExtraInfo;
	}

	public static PeakArenaMatchupBet _0024jCB(ProPeakArenaMatchupBet _1)
	{
		return new PeakArenaMatchupBet
		{
			MatchupId = _1.MatchupId,
			UserId = _1.UserId,
			Jetton = _1.Jetton,
			Settled = _1.Settled
		};
	}

	public static ProPeakArenaMatchupBet _0024JCB(PeakArenaMatchupBet _1)
	{
		return new ProPeakArenaMatchupBet
		{
			MatchupId = _1.MatchupId,
			UserId = _1.UserId,
			Jetton = _1.Jetton,
			Settled = _1.Settled
		};
	}

	public static PeakArenaBetInfo _0024kCB(ProPeakArenaBetInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		PeakArenaBetInfo peakArenaBetInfo = new PeakArenaBetInfo
		{
			SeasonId = _1.SeasonId,
			TodayBetJettonNums = _1.TodayBetJettonNums,
			TodayBuyJettonNums = _1.TodayBuyJettonNums
		};
		foreach (ProPeakArenaMatchupBet bet in _1.Bets)
		{
			peakArenaBetInfo.Bets.Add(_0024jCB(bet));
		}
		return peakArenaBetInfo;
	}

	public static ProPeakArenaBetInfo _0024KCB(PeakArenaBetInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProPeakArenaBetInfo proPeakArenaBetInfo = new ProPeakArenaBetInfo
		{
			SeasonId = _1.SeasonId,
			TodayBetJettonNums = _1.TodayBetJettonNums,
			TodayBuyJettonNums = _1.TodayBuyJettonNums
		};
		foreach (PeakArenaMatchupBet bet in _1.Bets)
		{
			proPeakArenaBetInfo.Bets.Add(_0024JCB(bet));
		}
		return proPeakArenaBetInfo;
	}

	public static ProPeakArenaPlayerSeasonInfo _0024lCB(PeakArenaPlayerSeasonInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProPeakArenaPlayerSeasonInfo proPeakArenaPlayerSeasonInfo = new ProPeakArenaPlayerSeasonInfo();
		if (_1.CharInfos != null)
		{
			foreach (KeyValuePair<int, PeakArenaCharacterSeasonInfo> charInfo in _1.CharInfos)
			{
				proPeakArenaPlayerSeasonInfo.CharInfos.Add(charInfo.Key, _0024mCB(charInfo.Value));
			}
		}
		if (_1.MapInfos != null)
		{
			foreach (KeyValuePair<int, PeakArenaBattleMapInfo> mapInfo in _1.MapInfos)
			{
				proPeakArenaPlayerSeasonInfo.MapInfos.Add(mapInfo.Key, _0024nCB(mapInfo.Value));
			}
		}
		proPeakArenaPlayerSeasonInfo.SeasonId = _1.SeasonId;
		proPeakArenaPlayerSeasonInfo.Grade = _1.Grade;
		proPeakArenaPlayerSeasonInfo.Score = _1.Score;
		proPeakArenaPlayerSeasonInfo.Wins = _1.Wins;
		proPeakArenaPlayerSeasonInfo.PlayOffRank = _1.PlayOffRank;
		proPeakArenaPlayerSeasonInfo.WinStreakMax = _1.WinStreakMax;
		proPeakArenaPlayerSeasonInfo.WinStreaks = _1.WinStreaks;
		proPeakArenaPlayerSeasonInfo.TotalBattles = _1.TotalBattles;
		return proPeakArenaPlayerSeasonInfo;
	}

	public static PeakArenaPlayerSeasonInfo _0024LCB(ProPeakArenaPlayerSeasonInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo = new PeakArenaPlayerSeasonInfo();
		if (_1.CharInfos != null)
		{
			peakArenaPlayerSeasonInfo.CharInfos = new Dictionary<int, PeakArenaCharacterSeasonInfo>();
			foreach (KeyValuePair<int, ProPeakArenaCharacterSeasonInfo> charInfo in _1.CharInfos)
			{
				peakArenaPlayerSeasonInfo.CharInfos.Add(charInfo.Key, _0024MCB(charInfo.Value));
			}
		}
		if (_1.MapInfos != null)
		{
			peakArenaPlayerSeasonInfo.MapInfos = new Dictionary<int, PeakArenaBattleMapInfo>();
			foreach (KeyValuePair<int, ProPeakArenaBattleMapInfo> mapInfo in _1.MapInfos)
			{
				peakArenaPlayerSeasonInfo.MapInfos.Add(mapInfo.Key, _0024NCB(mapInfo.Value));
			}
		}
		peakArenaPlayerSeasonInfo.SeasonId = _1.SeasonId;
		peakArenaPlayerSeasonInfo.Grade = _1.Grade;
		peakArenaPlayerSeasonInfo.Score = _1.Score;
		peakArenaPlayerSeasonInfo.Wins = _1.Wins;
		peakArenaPlayerSeasonInfo.PlayOffRank = _1.PlayOffRank;
		peakArenaPlayerSeasonInfo.WinStreakMax = _1.WinStreakMax;
		peakArenaPlayerSeasonInfo.WinStreaks = _1.WinStreaks;
		peakArenaPlayerSeasonInfo.TotalBattles = _1.TotalBattles;
		return peakArenaPlayerSeasonInfo;
	}

	public static ProPeakArenaCharacterSeasonInfo _0024mCB(PeakArenaCharacterSeasonInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProPeakArenaCharacterSeasonInfo proPeakArenaCharacterSeasonInfo = new ProPeakArenaCharacterSeasonInfo();
		if (_1.StatisticDatas != null)
		{
			foreach (KeyValuePair<PACharStatisticSeasonSaveType, int> statisticData in _1.StatisticDatas)
			{
				proPeakArenaCharacterSeasonInfo.StatisticDatas.Add((int)statisticData.Key, statisticData.Value);
			}
		}
		proPeakArenaCharacterSeasonInfo.CharId = _1.CharId;
		return proPeakArenaCharacterSeasonInfo;
	}

	public static PeakArenaCharacterSeasonInfo _0024MCB(ProPeakArenaCharacterSeasonInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		PeakArenaCharacterSeasonInfo peakArenaCharacterSeasonInfo = new PeakArenaCharacterSeasonInfo();
		if (_1.StatisticDatas != null)
		{
			peakArenaCharacterSeasonInfo.StatisticDatas = new Dictionary<PACharStatisticSeasonSaveType, int>();
			foreach (KeyValuePair<int, int> statisticData in _1.StatisticDatas)
			{
				peakArenaCharacterSeasonInfo.StatisticDatas.Add((PACharStatisticSeasonSaveType)statisticData.Key, statisticData.Value);
			}
		}
		peakArenaCharacterSeasonInfo.CharId = _1.CharId;
		return peakArenaCharacterSeasonInfo;
	}

	public static ProPeakArenaBattleMapInfo _0024nCB(PeakArenaBattleMapInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProPeakArenaBattleMapInfo
		{
			MapId = _1.MapId,
			BattleNum = _1.BattleNum,
			WinNum = _1.WinNum
		};
	}

	public static PeakArenaBattleMapInfo _0024NCB(ProPeakArenaBattleMapInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new PeakArenaBattleMapInfo
		{
			MapId = _1.MapId,
			BattleNum = _1.BattleNum,
			WinNum = _1.WinNum
		};
	}

	public static ProPeakArenaCharacterTotalInfo _0024oCB(PeakArenaCharacterTotalInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProPeakArenaCharacterTotalInfo proPeakArenaCharacterTotalInfo = new ProPeakArenaCharacterTotalInfo();
		if (_1.EliteStatisticDatas != null)
		{
			foreach (KeyValuePair<PACharStatisticTotalSaveType, int> eliteStatisticData in _1.EliteStatisticDatas)
			{
				proPeakArenaCharacterTotalInfo.EliteStatisticDatas.Add((int)eliteStatisticData.Key, eliteStatisticData.Value);
			}
		}
		if (_1.EliteTaskRewards != null)
		{
			foreach (KeyValuePair<int, int> eliteTaskReward in _1.EliteTaskRewards)
			{
				proPeakArenaCharacterTotalInfo.EliteTaskRewards.Add(eliteTaskReward.Key, eliteTaskReward.Value);
			}
		}
		proPeakArenaCharacterTotalInfo.UnlockBloodTitleId = _1.UnlockBloodTitleId;
		proPeakArenaCharacterTotalInfo.CharId = _1.CharId;
		proPeakArenaCharacterTotalInfo.ElitePoints = _1.ElitePoints;
		return proPeakArenaCharacterTotalInfo;
	}

	public static PeakArenaCharacterTotalInfo _0024OCB(ProPeakArenaCharacterTotalInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		PeakArenaCharacterTotalInfo peakArenaCharacterTotalInfo = new PeakArenaCharacterTotalInfo();
		if (_1.EliteStatisticDatas != null)
		{
			foreach (KeyValuePair<int, int> eliteStatisticData in _1.EliteStatisticDatas)
			{
				peakArenaCharacterTotalInfo.EliteStatisticDatas.Add((PACharStatisticTotalSaveType)eliteStatisticData.Key, eliteStatisticData.Value);
			}
		}
		if (_1.EliteTaskRewards != null)
		{
			foreach (KeyValuePair<int, int> eliteTaskReward in _1.EliteTaskRewards)
			{
				peakArenaCharacterTotalInfo.EliteTaskRewards.set_Item(eliteTaskReward.Key, eliteTaskReward.Value);
			}
		}
		peakArenaCharacterTotalInfo.UnlockBloodTitleId = _1.UnlockBloodTitleId;
		peakArenaCharacterTotalInfo.CharId = _1.CharId;
		peakArenaCharacterTotalInfo.ElitePoints = _1.ElitePoints;
		return peakArenaCharacterTotalInfo;
	}

	public static ProPeakArenaAchieveInfo _0024pCB(PeakArenaAchieveInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProPeakArenaAchieveInfo proPeakArenaAchieveInfo = new ProPeakArenaAchieveInfo();
		if (_1.UnlockAchIds != null)
		{
			foreach (int unlockAchId in _1.UnlockAchIds)
			{
				proPeakArenaAchieveInfo.UnlockAchIds.Add(unlockAchId);
			}
		}
		if (_1.AchieveTagIds != null)
		{
			foreach (int achieveTagId in _1.AchieveTagIds)
			{
				proPeakArenaAchieveInfo.AchieveTagIds.Add(achieveTagId);
			}
		}
		if (_1.GradeDatInfos != null)
		{
			foreach (KeyValuePair<int, PeakArenaAchieveGradeDataInfo> gradeDatInfo in _1.GradeDatInfos)
			{
				proPeakArenaAchieveInfo.GradeDatInfos.Add(gradeDatInfo.Key, _0024qCB(gradeDatInfo.Value));
			}
		}
		return proPeakArenaAchieveInfo;
	}

	public static PeakArenaAchieveInfo _0024PCB(ProPeakArenaAchieveInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		PeakArenaAchieveInfo peakArenaAchieveInfo = new PeakArenaAchieveInfo();
		if (_1.UnlockAchIds != null)
		{
			foreach (int unlockAchId in _1.UnlockAchIds)
			{
				peakArenaAchieveInfo.UnlockAchIds.Add(unlockAchId);
			}
		}
		if (_1.AchieveTagIds != null)
		{
			foreach (int achieveTagId in _1.AchieveTagIds)
			{
				peakArenaAchieveInfo.AchieveTagIds.Add(achieveTagId);
			}
		}
		if (_1.GradeDatInfos != null)
		{
			foreach (KeyValuePair<int, ProPeakArenaAchieveGradeDataInfo> gradeDatInfo in _1.GradeDatInfos)
			{
				peakArenaAchieveInfo.GradeDatInfos.Add(gradeDatInfo.Key, _0024QCB(gradeDatInfo.Value));
			}
		}
		return peakArenaAchieveInfo;
	}

	public static ProPeakArenaAchieveGradeDataInfo _0024qCB(PeakArenaAchieveGradeDataInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProPeakArenaAchieveGradeDataInfo
		{
			Grade = _1.Grade,
			WinStreak = _1.WinStreak,
			WinStreakMax = _1.WinStreakMax,
			FailStreak = _1.FailStreak,
			FailStreakMax = _1.FailStreakMax
		};
	}

	public static PeakArenaAchieveGradeDataInfo _0024QCB(ProPeakArenaAchieveGradeDataInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new PeakArenaAchieveGradeDataInfo
		{
			Grade = _1.Grade,
			WinStreak = _1.WinStreak,
			WinStreakMax = _1.WinStreakMax,
			FailStreak = _1.FailStreak,
			FailStreakMax = _1.FailStreakMax
		};
	}

	public static ProPeakArenaMvpInfo _0024rCB(PeakArenaMvpInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProPeakArenaMvpInfo proPeakArenaMvpInfo = new ProPeakArenaMvpInfo();
		proPeakArenaMvpInfo.UserId = ((!string.IsNullOrEmpty(_1.UserId)) ? _1.UserId : string.Empty);
		proPeakArenaMvpInfo.MvpCharId = _1.MvpCharId;
		proPeakArenaMvpInfo.MvpSkinId = _1.MvpSkinId;
		proPeakArenaMvpInfo.MvpType = (int)_1.MvpType;
		proPeakArenaMvpInfo.MvpScore = _1.MvpScore;
		proPeakArenaMvpInfo.DamageRatio = _1.DamageRatio;
		proPeakArenaMvpInfo.DefendRatio = _1.DefendRatio;
		proPeakArenaMvpInfo.KillNum = _1.KillNum;
		proPeakArenaMvpInfo.Star = _1.Star;
		proPeakArenaMvpInfo.UserName = ((!string.IsNullOrEmpty(_1.UserName)) ? _1.UserName : string.Empty);
		proPeakArenaMvpInfo.HeadIcon = _1.HeadIcon;
		proPeakArenaMvpInfo.Level = _1.Level;
		proPeakArenaMvpInfo.Nameplate = _1.Nameplate;
		if (_1.KilledCharIds != null)
		{
			proPeakArenaMvpInfo.KilledCharIds.AddRange(_1.KilledCharIds);
		}
		if (_1.AchievementIds != null)
		{
			proPeakArenaMvpInfo.AchievementIds.AddRange(_1.AchievementIds);
		}
		return proPeakArenaMvpInfo;
	}

	public static PeakArenaMvpInfo _0024RCB(ProPeakArenaMvpInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new PeakArenaMvpInfo
		{
			UserId = _1.UserId,
			MvpCharId = _1.MvpCharId,
			MvpSkinId = _1.MvpSkinId,
			MvpType = (PeakArenaMvpType)_1.MvpType,
			MvpScore = _1.MvpScore,
			DamageRatio = _1.DamageRatio,
			DefendRatio = _1.DefendRatio,
			KillNum = _1.KillNum,
			Star = _1.Star,
			UserName = _1.UserName,
			HeadIcon = _1.HeadIcon,
			Level = _1.Level,
			Nameplate = _1.Nameplate,
			KilledCharIds = new List<int>(_1.KilledCharIds),
			AchievementIds = new List<int>(_1.AchievementIds)
		};
	}

	public static ProPeakArenaTeamCharInfo _0024sCB(PeakArenaTeamCharInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProPeakArenaTeamCharInfo
		{
			CharId = _1.CharId,
			SkinId = _1.SkinId,
			KillNum = _1.KillNum,
			SpecialTag = (int)_1.SpecialTag
		};
	}

	public static PeakArenaTeamCharInfo _0024SCB(ProPeakArenaTeamCharInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new PeakArenaTeamCharInfo
		{
			CharId = _1.CharId,
			SkinId = _1.SkinId,
			KillNum = _1.KillNum,
			SpecialTag = (PeakArenaSpecialTag)_1.SpecialTag
		};
	}

	public static ProPeakArenaSideCharInfo _0024tCB(PeakArenaSideCharInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProPeakArenaSideCharInfo
		{
			CharId = _1.CharId,
			SkinId = _1.SkinId,
			Level = _1.Level,
			Star = _1.Star,
			Damage = _1.Damage,
			Heal = _1.Heal,
			DefendDamage = _1.DefendDamage,
			KillNum = _1.KillNum
		};
	}

	public static PeakArenaSideCharInfo _0024TCB(ProPeakArenaSideCharInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new PeakArenaSideCharInfo
		{
			CharId = _1.CharId,
			SkinId = _1.SkinId,
			Level = _1.Level,
			Star = _1.Star,
			Damage = _1.Damage,
			Heal = _1.Heal,
			DefendDamage = _1.DefendDamage,
			KillNum = _1.KillNum
		};
	}

	public static ProPeakArenaSideDetailInfo _0024uCB(PeakArenaSideDetailInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProPeakArenaSideDetailInfo proPeakArenaSideDetailInfo = new ProPeakArenaSideDetailInfo();
		proPeakArenaSideDetailInfo.UserId = ((!string.IsNullOrEmpty(_1.UserId)) ? _1.UserId : string.Empty);
		proPeakArenaSideDetailInfo.UserName = ((!string.IsNullOrEmpty(_1.UserName)) ? _1.UserName : string.Empty);
		proPeakArenaSideDetailInfo.HeadIcon = _1.HeadIcon;
		proPeakArenaSideDetailInfo.Level = _1.Level;
		proPeakArenaSideDetailInfo.Nameplate = _1.Nameplate;
		if (_1.CharInfos != null)
		{
			foreach (PeakArenaSideCharInfo charInfo in _1.CharInfos)
			{
				proPeakArenaSideDetailInfo.CharInfos.Add(_0024tCB(charInfo));
			}
		}
		return proPeakArenaSideDetailInfo;
	}

	public static PeakArenaSideDetailInfo _0024UCB(ProPeakArenaSideDetailInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		PeakArenaSideDetailInfo peakArenaSideDetailInfo = new PeakArenaSideDetailInfo();
		peakArenaSideDetailInfo.UserId = _1.UserId;
		peakArenaSideDetailInfo.UserName = _1.UserName;
		peakArenaSideDetailInfo.HeadIcon = _1.HeadIcon;
		peakArenaSideDetailInfo.Level = _1.Level;
		peakArenaSideDetailInfo.Nameplate = _1.Nameplate;
		foreach (ProPeakArenaSideCharInfo charInfo in _1.CharInfos)
		{
			peakArenaSideDetailInfo.CharInfos.Add(_0024TCB(charInfo));
		}
		return peakArenaSideDetailInfo;
	}

	public static ProPeakArenaBattleDataInfo _0024vCB(PeakArenaBattleDataInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProPeakArenaBattleDataInfo proPeakArenaBattleDataInfo = new ProPeakArenaBattleDataInfo();
		foreach (Dictionary<PeakArenaBattleCharStatisticType, int> charData in _1.CharDatas)
		{
			ProPeakArenaBattleDateItemInfo proPeakArenaBattleDateItemInfo = new ProPeakArenaBattleDateItemInfo();
			foreach (KeyValuePair<PeakArenaBattleCharStatisticType, int> item in charData)
			{
				proPeakArenaBattleDateItemInfo.Datas.Add((int)item.Key, item.Value);
			}
			proPeakArenaBattleDataInfo.CharDatas.Add(proPeakArenaBattleDateItemInfo);
		}
		proPeakArenaBattleDataInfo.ReportId = _1.ReportId;
		proPeakArenaBattleDataInfo.SeasonId = _1.SeasonId;
		proPeakArenaBattleDataInfo.IsWin = _1.IsWin;
		proPeakArenaBattleDataInfo.IsPlayOff = _1.IsPlayOff;
		proPeakArenaBattleDataInfo.MapId = _1.MapId;
		proPeakArenaBattleDataInfo.OldGrade = _1.OldGrade;
		proPeakArenaBattleDataInfo.TurnRound = _1.TurnRound;
		proPeakArenaBattleDataInfo.AliveChars = _1.AliveChars;
		if (_1.ArenaInfo != null)
		{
			proPeakArenaBattleDataInfo.ArenaInfo = _0024mZb(_1.ArenaInfo);
		}
		if (_1.MvpInfo != null)
		{
			proPeakArenaBattleDataInfo.MvpInfo = _0024rCB(_1.MvpInfo);
		}
		if (_1.TeamCharInfos != null)
		{
			foreach (PeakArenaTeamCharInfo teamCharInfo in _1.TeamCharInfos)
			{
				proPeakArenaBattleDataInfo.TeamCharInfos.Add(_0024sCB(teamCharInfo));
			}
		}
		if (_1.SideDetailInfos != null)
		{
			foreach (PeakArenaSideDetailInfo sideDetailInfo in _1.SideDetailInfos)
			{
				proPeakArenaBattleDataInfo.SideDetailInfos.Add(_0024uCB(sideDetailInfo));
			}
		}
		return proPeakArenaBattleDataInfo;
	}

	public static PeakArenaBattleDataInfo _0024VCB(ProPeakArenaBattleDataInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		PeakArenaBattleDataInfo peakArenaBattleDataInfo = new PeakArenaBattleDataInfo();
		foreach (ProPeakArenaBattleDateItemInfo charData in _1.CharDatas)
		{
			Dictionary<PeakArenaBattleCharStatisticType, int> dictionary = new Dictionary<PeakArenaBattleCharStatisticType, int>();
			foreach (KeyValuePair<int, int> data in charData.Datas)
			{
				dictionary.set_Item((PeakArenaBattleCharStatisticType)data.Key, data.Value);
			}
			peakArenaBattleDataInfo.CharDatas.Add(dictionary);
		}
		peakArenaBattleDataInfo.ReportId = _1.ReportId;
		peakArenaBattleDataInfo.SeasonId = _1.SeasonId;
		peakArenaBattleDataInfo.IsWin = _1.IsWin;
		peakArenaBattleDataInfo.IsPlayOff = _1.IsPlayOff;
		peakArenaBattleDataInfo.MapId = _1.MapId;
		peakArenaBattleDataInfo.OldGrade = _1.OldGrade;
		peakArenaBattleDataInfo.TurnRound = _1.TurnRound;
		peakArenaBattleDataInfo.AliveChars = _1.AliveChars;
		if (_1.ArenaInfo != null)
		{
			peakArenaBattleDataInfo.ArenaInfo = _0024MZb(_1.ArenaInfo);
		}
		if (_1.MvpInfo != null)
		{
			peakArenaBattleDataInfo.MvpInfo = _0024RCB(_1.MvpInfo);
		}
		foreach (ProPeakArenaTeamCharInfo teamCharInfo in _1.TeamCharInfos)
		{
			peakArenaBattleDataInfo.TeamCharInfos.Add(_0024SCB(teamCharInfo));
		}
		foreach (ProPeakArenaSideDetailInfo sideDetailInfo in _1.SideDetailInfos)
		{
			peakArenaBattleDataInfo.SideDetailInfos.Add(_0024UCB(sideDetailInfo));
		}
		return peakArenaBattleDataInfo;
	}

	public static NoviceSpeedBuffInfo _0024wCB(ProNoviceSpeedBuffInfo _1)
	{
		return new NoviceSpeedBuffInfo
		{
			SrcActivityId = _1.SrcActivityId,
			StartTime = new DateTime(_1.StartTime),
			EndTime = new DateTime(_1.EndTime)
		};
	}

	public static ProNoviceSpeedBuffInfo _0024WCB(NoviceSpeedBuffInfo _1)
	{
		return new ProNoviceSpeedBuffInfo
		{
			SrcActivityId = _1.SrcActivityId,
			StartTime = _1.StartTime.Ticks,
			EndTime = _1.EndTime.Ticks
		};
	}

	public static NoviceSpeedInfo _0024xCB(ProNoviceSpeedInfo _1)
	{
		NoviceSpeedInfo noviceSpeedInfo = new NoviceSpeedInfo();
		if (_1.CurrBuffInfo != null)
		{
			noviceSpeedInfo.CurrBuffInfo = _0024wCB(_1.CurrBuffInfo);
		}
		noviceSpeedInfo.HistoryBuffIds.AddRange(_1.HistoryBuffIds);
		return noviceSpeedInfo;
	}

	public static ProNoviceSpeedInfo _0024XCB(NoviceSpeedInfo _1)
	{
		ProNoviceSpeedInfo proNoviceSpeedInfo = new ProNoviceSpeedInfo();
		if (_1.CurrBuffInfo != null)
		{
			proNoviceSpeedInfo.CurrBuffInfo = _0024WCB(_1.CurrBuffInfo);
		}
		proNoviceSpeedInfo.HistoryBuffIds.AddRange(_1.HistoryBuffIds);
		return proNoviceSpeedInfo;
	}

	public static ProPlayerRedPointInfo _0024yCB(PlayerBasicRedPointInfo _1)
	{
		ProPlayerRedPointInfo proPlayerRedPointInfo = new ProPlayerRedPointInfo();
		proPlayerRedPointInfo.Inited = false;
		if (_1 == null)
		{
			return proPlayerRedPointInfo;
		}
		proPlayerRedPointInfo.Inited = _1.Inited;
		proPlayerRedPointInfo.RedPoints.AddRange(_1.RedPoints);
		return proPlayerRedPointInfo;
	}

	public static PlayerBasicRedPointInfo _0024YCB(ProPlayerRedPointInfo _1)
	{
		PlayerBasicRedPointInfo playerBasicRedPointInfo = new PlayerBasicRedPointInfo();
		if (_1 == null)
		{
			return playerBasicRedPointInfo;
		}
		playerBasicRedPointInfo.Inited = _1.Inited;
		foreach (int redPoint in _1.RedPoints)
		{
			playerBasicRedPointInfo.RedPoints.Add(redPoint);
		}
		return playerBasicRedPointInfo;
	}

	public static PlayerBasicInfo _0024zCB(ProPlayerBasicInfo _1)
	{
		PlayerBasicInfo _2 = new PlayerBasicInfo();
		_0024ZCB(_1, ref _2);
		return _2;
	}

	public static void _0024ZCB(ProPlayerBasicInfo _1, ref PlayerBasicInfo _1)
	{
		_1.UserId = _1.UserId;
		_1.PlayerName = _1.PlayerName;
		_1.BanNameChangeEndTime = new DateTime(_1.BanNameChangeEndTime);
		_1.Gender = _1.Gender;
		_1.Level = _1.PlayerLevel;
		_1.Exp = _1.Exp;
		_1.UnLockedHeadFrameIds.AddRange(_1.UnlockedHeadFrameIds);
		_1.HeadIcon = _1.HeadIcon;
		_1.HeadBattleShow = _1.HeadBattleShow;
		_1.UnlockedHeadIconIds.AddRange(_1.UnlockedHeadIconIds);
		_1.Energy = _1.Energy;
		_1.BoxEnergy = _1.BoxEnergy;
		_1.GuideCompleteFlag.Bits.Clear();
		_1.GuideCompleteFlag.Bits.AddRange(_1.GuideCompleteFlags);
		_1.BuyEnergyTimesDaily = _1.BuyEnergyTimesDaily;
		_1.EnergyFlushTime = new DateTime(_1.EnergyFlushTime);
		_1.BoxEnergyFlush = _1.BoxEnergyFlush;
		_1.BoxEnergyInit = _1.BoxEnergyInit;
		for (int i = 0; i < _1.Currencies.Count; i += 2)
		{
			_1.Currencies.Add((CurrencyType)_1.Currencies.get_Item(i), _1.Currencies.get_Item(i + 1));
		}
		_1.CreateTime = new DateTime(_1.CreateTime);
		_1.LogoutTime = new DateTime(_1.LogoutTime);
		_1.BackFlowTime = new DateTime(_1.BackFlowTime);
		_1.HasGuideChangeName = _1.HasGuideChangeName;
		_1.FuncOpenFlag.Bits.Clear();
		_1.FuncOpenFlag.Bits.AddRange(_1.FuncOpenFlags);
		_1.UnLockedPetIds.AddRange(_1.UnlockedPetIds);
		_1.PetId = _1.PetId;
		_1.RechargeRMBCount = _1.RechargeRMBCount;
		_1.ArenaBattleInvitationFlag = _1.ArenaBattleInvitationFlag;
		_1.UnlockedTitles.AddRange(_1.UnlockedTitleIds);
		if (_1.TimeoutTitleIds != null)
		{
			foreach (int timeoutTitleId in _1.TimeoutTitleIds)
			{
				_1.TimeoutTitles.Add(timeoutTitleId);
			}
		}
		_1.EquipedBadges.Clear();
		for (int j = 0; j < _1.EquipBadgeIds.Count && j < _1.EquipBadgeGainDateTimes.Count; j++)
		{
			_1.EquipedBadges.Add(new KeyValuePair<int, DateTime>(_1.EquipBadgeIds.get_Item(j), new DateTime(_1.EquipBadgeGainDateTimes.get_Item(j))));
		}
		foreach (KeyValuePair<int, int> item in _1.UnlockTrophyRarityAndCount)
		{
			_1.UnlockedTrophiesRarityAndCount.get_Item((Rarity)item.Key) += item.Value;
		}
		foreach (KeyValuePair<int, long> item2 in _1.UnlockedBadgeAndDateTime)
		{
			_1.UnlockedBadgeAndTime.Add(item2.Key, new DateTime(item2.Value));
		}
		for (int k = 0; k < _1.DailyGotLimitCurrencies.Count; k += 2)
		{
			_1.DailyGotLimitCurrencies.set_Item((CurrencyType)_1.DailyGotLimitCurrencies.get_Item(k), _1.DailyGotLimitCurrencies.get_Item(k + 1));
		}
		for (int l = 0; l < _1.WeeklyGotLimitCurrencies.Count; l += 2)
		{
			_1.WeeklyGotLimitCurrencies.set_Item((CurrencyType)_1.WeeklyGotLimitCurrencies.get_Item(l), _1.WeeklyGotLimitCurrencies.get_Item(l + 1));
		}
		_1.ServerCreateTime = new DateTime(_1.ServerCreateTime);
		if (_1.NoviceSpeedInfo != null)
		{
			_1.NoviceSpeedInfo = _0024xCB(_1.NoviceSpeedInfo);
		}
		_1.PeakArenaFlag.Bits.Clear();
		_1.PeakArenaFlag.Bits.AddRange(_1.PeakArenaFlag);
		_1.EquipTitleId = _1.EquipTitleId;
		_1.VoucherNum = _1.VoucherNum;
		if (_1.RetrievalInfo != null)
		{
			_1.RetrievalInfo.TriggerTime = new DateTime(_1.RetrievalInfo.TriggerTime);
			_1.RetrievalInfo.LostDayCount = _1.RetrievalInfo.LostDayCount;
			_1.RetrievalInfo.CommonRetrieval = _1.RetrievalInfo.CommonRetrieval;
			_1.RetrievalInfo.PaidRetrieval = _1.RetrievalInfo.PaidRetrieval;
		}
		if (_1.CharacterShowSwitchStates == null)
		{
			return;
		}
		foreach (ProInt2BoolPair characterShowSwitchState in _1.CharacterShowSwitchStates)
		{
			_1.CharacterShowSwitchStates.set_Item((CharacterShowSwitchType)characterShowSwitchState.Key, characterShowSwitchState.Value);
		}
	}

	public static ProPlayerBasicInfo _0024adB(PlayerBasicInfo _1)
	{
		ProPlayerBasicInfo proPlayerBasicInfo = new ProPlayerBasicInfo();
		proPlayerBasicInfo.UserId = _1.UserId;
		proPlayerBasicInfo.PlayerName = _1.PlayerName;
		proPlayerBasicInfo.BanNameChangeEndTime = _1.BanNameChangeEndTime.Ticks;
		proPlayerBasicInfo.Gender = _1.Gender;
		proPlayerBasicInfo.PlayerLevel = _1.Level;
		proPlayerBasicInfo.Exp = _1.Exp;
		proPlayerBasicInfo.UnlockedHeadFrameIds.AddRange(_1.UnLockedHeadFrameIds);
		proPlayerBasicInfo.UnlockedHeadIconIds.AddRange(_1.UnlockedHeadIconIds);
		proPlayerBasicInfo.HeadIcon = _1.HeadIcon;
		proPlayerBasicInfo.HeadBattleShow = _1.HeadBattleShow;
		proPlayerBasicInfo.Energy = _1.Energy;
		proPlayerBasicInfo.BoxEnergy = _1.BoxEnergy;
		proPlayerBasicInfo.BuyEnergyTimesDaily = _1.BuyEnergyTimesDaily;
		proPlayerBasicInfo.EnergyFlushTime = _1.EnergyFlushTime.Ticks;
		proPlayerBasicInfo.BoxEnergyFlush = _1.BoxEnergyFlush;
		proPlayerBasicInfo.BoxEnergyInit = _1.BoxEnergyInit;
		proPlayerBasicInfo.GuideCompleteFlags.AddRange(_1.GuideCompleteFlag.Bits);
		proPlayerBasicInfo.UnlockedTitleIds.AddRange(_1.UnlockedTitles);
		proPlayerBasicInfo.TimeoutTitleIds.AddRange(_1.TimeoutTitles);
		foreach (KeyValuePair<int, DateTime> item in _1.UnlockedBadgeAndTime)
		{
			proPlayerBasicInfo.UnlockedBadgeAndDateTime.Add(item.Key, item.Value.Ticks);
		}
		foreach (KeyValuePair<int, DateTime> equipedBadge in _1.EquipedBadges)
		{
			proPlayerBasicInfo.EquipBadgeIds.Add(equipedBadge.Key);
			proPlayerBasicInfo.EquipBadgeGainDateTimes.Add(equipedBadge.Value.Ticks);
		}
		foreach (KeyValuePair<Rarity, int> item2 in _1.UnlockedTrophiesRarityAndCount)
		{
			proPlayerBasicInfo.UnlockTrophyRarityAndCount.Add((int)item2.Key, item2.Value);
		}
		foreach (KeyValuePair<CurrencyType, long> currency in _1.Currencies)
		{
			proPlayerBasicInfo.Currencies.Add((long)currency.Key);
			proPlayerBasicInfo.Currencies.Add(currency.Value);
		}
		proPlayerBasicInfo.CreateTime = _1.CreateTime.Ticks;
		proPlayerBasicInfo.LogoutTime = _1.LogoutTime.Ticks;
		proPlayerBasicInfo.BackFlowTime = _1.BackFlowTime.Ticks;
		proPlayerBasicInfo.HasGuideChangeName = _1.HasGuideChangeName;
		proPlayerBasicInfo.FuncOpenFlags.AddRange(_1.FuncOpenFlag.Bits);
		proPlayerBasicInfo.UnlockedPetIds.AddRange(_1.UnLockedPetIds);
		proPlayerBasicInfo.PetId = _1.PetId;
		proPlayerBasicInfo.RechargeRMBCount = _1.RechargeRMBCount;
		proPlayerBasicInfo.ArenaBattleInvitationFlag = _1.ArenaBattleInvitationFlag;
		foreach (KeyValuePair<CurrencyType, long> dailyGotLimitCurrency in _1.DailyGotLimitCurrencies)
		{
			proPlayerBasicInfo.DailyGotLimitCurrencies.Add((long)dailyGotLimitCurrency.Key);
			proPlayerBasicInfo.DailyGotLimitCurrencies.Add(dailyGotLimitCurrency.Value);
		}
		foreach (KeyValuePair<CurrencyType, long> weeklyGotLimitCurrency in _1.WeeklyGotLimitCurrencies)
		{
			proPlayerBasicInfo.WeeklyGotLimitCurrencies.Add((long)weeklyGotLimitCurrency.Key);
			proPlayerBasicInfo.WeeklyGotLimitCurrencies.Add(weeklyGotLimitCurrency.Value);
		}
		proPlayerBasicInfo.ServerCreateTime = _1.ServerCreateTime.Ticks;
		if (_1.NoviceSpeedInfo != null)
		{
			proPlayerBasicInfo.NoviceSpeedInfo = _0024XCB(_1.NoviceSpeedInfo);
		}
		proPlayerBasicInfo.PeakArenaFlag.AddRange(_1.PeakArenaFlag.Bits);
		proPlayerBasicInfo.EquipTitleId = _1.EquipTitleId;
		proPlayerBasicInfo.VoucherNum = _1.VoucherNum;
		proPlayerBasicInfo.RetrievalInfo = new ProPlayerLostRewardRetrievalInfo();
		proPlayerBasicInfo.RetrievalInfo.TriggerTime = _1.RetrievalInfo.TriggerTime.Ticks;
		proPlayerBasicInfo.RetrievalInfo.LostDayCount = _1.RetrievalInfo.LostDayCount;
		proPlayerBasicInfo.RetrievalInfo.CommonRetrieval = _1.RetrievalInfo.CommonRetrieval;
		proPlayerBasicInfo.RetrievalInfo.PaidRetrieval = _1.RetrievalInfo.PaidRetrieval;
		foreach (KeyValuePair<CharacterShowSwitchType, bool> characterShowSwitchState in _1.CharacterShowSwitchStates)
		{
			proPlayerBasicInfo.CharacterShowSwitchStates.Add(new ProInt2BoolPair
			{
				Key = (int)characterShowSwitchState.Key,
				Value = characterShowSwitchState.Value
			});
		}
		return proPlayerBasicInfo;
	}

	public static DistrictPrestigeInfo _0024AdB(ProDistrictPrestigeInfo _1)
	{
		return new DistrictPrestigeInfo
		{
			m_districtType = (DistrictType)_1.DistrictType,
			m_exp = _1.Exp
		};
	}

	public static ProDistrictPrestigeInfo _0024bdB(DistrictPrestigeInfo _1)
	{
		return new ProDistrictPrestigeInfo
		{
			Exp = _1.m_exp,
			DistrictType = (int)_1.m_districtType
		};
	}

	public static ProgressRewardInfo _0024BdB(ProProgressRewardInfo _1)
	{
		ProgressRewardInfo progressRewardInfo = new ProgressRewardInfo();
		progressRewardInfo.Id = _1.Id;
		progressRewardInfo.ReceivedProgressList.AddRange(_1.ReceivedProgressList);
		return progressRewardInfo;
	}

	public static ProProgressRewardInfo _0024cdB(ProgressRewardInfo _1)
	{
		ProProgressRewardInfo proProgressRewardInfo = new ProProgressRewardInfo();
		proProgressRewardInfo.Id = _1.Id;
		proProgressRewardInfo.ReceivedProgressList.AddRange(_1.ReceivedProgressList);
		return proProgressRewardInfo;
	}

	public static ProMachinePrizePool _0024CdB(PinBallPrizePool _1)
	{
		ProMachinePrizePool proMachinePrizePool = new ProMachinePrizePool
		{
			Id = _1.Id
		};
		proMachinePrizePool.AlreadyGetGrandPrizeIdAndCount.Add(_1.AlreadyGetGrandPrizeIdAndCount);
		proMachinePrizePool.AlreadyGetNormalPrizeIdAndCount.Add(_1.AlreadyGetNormalPrizeIdAndCount);
		foreach (PrizeRecord prizeRecord in _1.PrizeRecords)
		{
			proMachinePrizePool.PrizeRecords.Add(new ProPrizeRecord
			{
				Id = prizeRecord.Id,
				GetTime = prizeRecord.GetTime.Ticks
			});
		}
		return proMachinePrizePool;
	}

	public static ProPinBallMachine _0024ddB(PinBallSlotMachine _1)
	{
		ProPinBallMachine pb = new ProPinBallMachine
		{
			Id = _1.MachineId,
			AffiliatedActivityId = _1.AffiliatedActivityId
		};
		_1.PinBallPrizePools.ForEach((PinBallPrizePool pinBallPrizePool) =>
		{
			pb.PrizePools.Add(_0024CdB(pinBallPrizePool));
		});
		return pb;
	}

	public static ProRaffle _0024DdB(Raffle _1)
	{
		ProRaffle pb = new ProRaffle();
		_1.PinBallSlotMachines.ForEach((PinBallSlotMachine pinBallSlotMachine) =>
		{
			pb.PinBallMachines.Add(_0024ddB(pinBallSlotMachine));
		});
		return pb;
	}

	public static PinBallPrizePool _0024edB(ProMachinePrizePool _1)
	{
		List<PrizeRecord> list = new List<PrizeRecord>();
		foreach (ProPrizeRecord prizeRecord in _1.PrizeRecords)
		{
			list.Add(new PrizeRecord
			{
				Id = prizeRecord.Id,
				GetTime = new DateTime(prizeRecord.GetTime)
			});
		}
		return new PinBallPrizePool(_1.Id, _1.AlreadyGetNormalPrizeIdAndCount, _1.AlreadyGetGrandPrizeIdAndCount, list);
	}

	public static PinBallSlotMachine _0024EdB(ProPinBallMachine _1)
	{
		List<PinBallPrizePool> prizePools = new List<PinBallPrizePool>();
		_1.PrizePools.ForEach((ProMachinePrizePool proMachinePrizePool) =>
		{
			prizePools.Add(_0024edB(proMachinePrizePool));
		});
		return new PinBallSlotMachine(_1.Id, _1.AffiliatedActivityId, prizePools);
	}

	public static Raffle _0024fdB(ProRaffle _1)
	{
		List<PinBallSlotMachine> machines = new List<PinBallSlotMachine>();
		_1.PinBallMachines.ForEach((ProPinBallMachine proPinBallMachine) =>
		{
			machines.Add(_0024EdB(proPinBallMachine));
		});
		return new Raffle(machines);
	}

	public static ProRandomStore _0024FdB(RandomStore _1)
	{
		ProRandomStore proRandomStore = new ProRandomStore
		{
			StoreId = _1.Id,
			NextRefreshTime = _1.NextRefreshTime.Ticks,
			ManualRefreshNums = _1.ManualRefreshNums
		};
		foreach (RandomStoreItem item in _1.Items)
		{
			proRandomStore.Items.Add(_0024HdB(item));
		}
		return proRandomStore;
	}

	public static List<ProRandomStore> _0024gdB(List<RandomStore> _1)
	{
		List<ProRandomStore> list = new List<ProRandomStore>();
		foreach (RandomStore item in _1)
		{
			list.Add(_0024FdB(item));
		}
		return list;
	}

	public static RandomStore _0024GdB(ProRandomStore _1)
	{
		RandomStore randomStore = new RandomStore
		{
			Id = _1.StoreId,
			NextRefreshTime = new DateTime(_1.NextRefreshTime),
			ManualRefreshNums = _1.ManualRefreshNums
		};
		foreach (ProRandomStoreItem item in _1.Items)
		{
			RandomStoreItem randomStoreItem = _0024idB(item);
			if (randomStoreItem != null)
			{
				randomStore.Items.Add(randomStoreItem);
			}
		}
		return randomStore;
	}

	public static List<RandomStore> _0024hdB(List<ProRandomStore> _1)
	{
		List<RandomStore> list = new List<RandomStore>();
		foreach (ProRandomStore item in _1)
		{
			list.Add(_0024GdB(item));
		}
		return list;
	}

	public static ProRandomStoreItem _0024HdB(RandomStoreItem _1)
	{
		return new ProRandomStoreItem
		{
			Id = _1.Id,
			Bought = _1.Bought
		};
	}

	public static RandomStoreItem _0024idB(ProRandomStoreItem _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataRandomStoreItemInfo(_1.Id) != null)
		{
			return new RandomStoreItem
			{
				Id = _1.Id,
				Bought = _1.Bought
			};
		}
		return null;
	}

	public static ProRankingListInfo _0024IdB(RankingListInfo _1)
	{
		ProRankingListInfo proRankingListInfo = new ProRankingListInfo
		{
			RankingListType = (int)_1.RankingListType,
			Score = _1.Score,
			CurrRank = _1.CurrRank,
			LastRank = _1.LastRank,
			P1 = _1.P1,
			RankCount = _1.RankCount
		};
		if (_1.PlayerList != null)
		{
			foreach (RankingListPlayerInfo player in _1.PlayerList)
			{
				proRankingListInfo.PlayerList.Add(_0024jdB(player));
			}
		}
		if (_1.GuildList != null)
		{
			foreach (GuildSimpleInfo guild in _1.GuildList)
			{
				proRankingListInfo.GuildList.Add(_0024ldB(guild));
			}
		}
		return proRankingListInfo;
	}

	private static ProRankingListPlayerInfo _0024jdB(RankingListPlayerInfo _1)
	{
		return new ProRankingListPlayerInfo
		{
			UserSummary = _0024IZb(_1.UserSummary),
			Score = _1.Score
		};
	}

	public static RankingListInfo _0024JdB(ProRankingListInfo _1)
	{
		RankingListInfo rankingListInfo = new RankingListInfo
		{
			RankingListType = (RankingListType)_1.RankingListType,
			Score = _1.Score,
			CurrRank = _1.CurrRank,
			LastRank = _1.LastRank,
			P1 = _1.P1,
			PlayerList = new List<RankingListPlayerInfo>(),
			GuildList = new List<GuildSimpleInfo>(),
			RankCount = _1.RankCount
		};
		foreach (ProRankingListPlayerInfo player in _1.PlayerList)
		{
			rankingListInfo.PlayerList.Add(_0024kdB(player));
		}
		foreach (ProGuildSimpleInfo guild in _1.GuildList)
		{
			rankingListInfo.GuildList.Add(_0024KdB(guild));
		}
		return rankingListInfo;
	}

	private static RankingListPlayerInfo _0024kdB(ProRankingListPlayerInfo _1)
	{
		return new RankingListPlayerInfo
		{
			UserSummary = _0024jZb(_1.UserSummary),
			Score = _1.Score
		};
	}

	public static GuildSimpleInfo _0024KdB(ProGuildSimpleInfo _1)
	{
		return new GuildSimpleInfo
		{
			GuildId = _1.GuildId,
			GuildName = _1.GuildName,
			Fight = _1.Fight,
			Chairman = _0024jZb(_1.Chairman)
		};
	}

	public static ProGuildSimpleInfo _0024ldB(GuildSimpleInfo _1)
	{
		return new ProGuildSimpleInfo
		{
			GuildId = _1.GuildId,
			GuildName = _1.GuildName,
			Fight = _1.Fight,
			Chairman = _0024IZb(_1.Chairman)
		};
	}

	public static ProRedPointCharSetUpInfo _0024LdB(RedPointCharSetUpInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProRedPointCharSetUpInfo proRedPointCharSetUpInfo = new ProRedPointCharSetUpInfo();
		proRedPointCharSetUpInfo.CloseAllCharsRedPoint = _1.CloseAllCharsRedPoint;
		if (_1.SpecialCharsRedPoint != null)
		{
			foreach (KeyValuePair<int, bool> item in _1.SpecialCharsRedPoint)
			{
				proRedPointCharSetUpInfo.SpecialCharsRedPoint.Add(item.Key, item.Value);
			}
		}
		if (_1.CharSetupInfo != null)
		{
			foreach (KeyValuePair<int, Dictionary<int, bool>> item2 in _1.CharSetupInfo)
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

	public static RedPointCharSetUpInfo _0024mdB(ProRedPointCharSetUpInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		RedPointCharSetUpInfo redPointCharSetUpInfo = new RedPointCharSetUpInfo();
		redPointCharSetUpInfo.CloseAllCharsRedPoint = _1.CloseAllCharsRedPoint;
		if (_1.SpecialCharsRedPoint != null)
		{
			foreach (KeyValuePair<int, bool> item in _1.SpecialCharsRedPoint)
			{
				redPointCharSetUpInfo.SpecialCharsRedPoint.Add(item.Key, item.Value);
			}
		}
		if (_1.CharSetupInfo != null)
		{
			foreach (KeyValuePair<int, ProInt2BoolInternalMap> item2 in _1.CharSetupInfo)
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

	public static ProRedPointSystemInfo _0024MdB(RedPointSystemInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProRedPointSystemInfo
		{
			CharsSetUpInfo = _0024LdB(_1.CharsSetUpInfo),
			CharSetupInited = _1.CharSetupInited
		};
	}

	public static RedPointSystemInfo _0024ndB(ProRedPointSystemInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new RedPointSystemInfo
		{
			CharsSetUpInfo = _0024mdB(_1.CharsSetUpInfo),
			CharSetupInited = _1.CharSetupInited
		};
	}

	public static ProRelicBattleEntryInfo _0024NdB(RelicBattleEntryInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProRelicBattleEntryInfo proRelicBattleEntryInfo = new ProRelicBattleEntryInfo();
		proRelicBattleEntryInfo.Id = _1.Id;
		foreach (KeyValuePair<int, RelicBattleLevelInfo> levelInfo in _1.LevelInfos)
		{
			ProRelicBattleLevelInfo proRelicBattleLevelInfo = _0024OdB(levelInfo.Value);
			if (proRelicBattleLevelInfo != null)
			{
				proRelicBattleEntryInfo.LevelInfos.Add(proRelicBattleLevelInfo);
			}
		}
		foreach (KeyValuePair<int, int> item4 in _1.HisTotalDamage)
		{
			ProDictionary item = new ProDictionary
			{
				Key = item4.Key,
				Value = item4.Value
			};
			proRelicBattleEntryInfo.HisTotalDamage.Add(item);
		}
		proRelicBattleEntryInfo.HisTotalDamageRank = _1.HisTotalDamageRank;
		foreach (KeyValuePair<int, int> item5 in _1.HisDamage)
		{
			ProDictionary item2 = new ProDictionary
			{
				Key = item5.Key,
				Value = item5.Value
			};
			proRelicBattleEntryInfo.HisDamage.Add(item2);
		}
		proRelicBattleEntryInfo.HisDamageRank = _1.HisDamageRank;
		proRelicBattleEntryInfo.HisDamageRankCharId = _1.HisDamageRankCharId;
		foreach (KeyValuePair<int, int> item6 in _1.HisSkillDamage)
		{
			ProDictionary item3 = new ProDictionary
			{
				Key = item6.Key,
				Value = item6.Value
			};
			proRelicBattleEntryInfo.HisSkillDamage.Add(item3);
		}
		proRelicBattleEntryInfo.HisSkillRank = _1.HisSkillRank;
		proRelicBattleEntryInfo.HisSkillRankCharId = _1.HisSkillRankCharId;
		proRelicBattleEntryInfo.StartTime = _1.StartTime.Ticks;
		proRelicBattleEntryInfo.EndTime = _1.EndTime.Ticks;
		return proRelicBattleEntryInfo;
	}

	public static RelicBattleEntryInfo _0024odB(ProRelicBattleEntryInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		RelicBattleEntryInfo relicBattleEntryInfo = new RelicBattleEntryInfo(_1.Id);
		foreach (ProRelicBattleLevelInfo levelInfo in _1.LevelInfos)
		{
			RelicBattleLevelInfo relicBattleLevelInfo = _0024pdB(levelInfo);
			if (relicBattleLevelInfo != null)
			{
				relicBattleEntryInfo.LevelInfos.set_Item(relicBattleLevelInfo.LevelId, relicBattleLevelInfo);
			}
		}
		foreach (ProDictionary item in _1.HisTotalDamage)
		{
			relicBattleEntryInfo.HisTotalDamage.set_Item(item.Key, item.Value);
		}
		relicBattleEntryInfo.HisTotalDamageRank = _1.HisTotalDamageRank;
		foreach (ProDictionary item2 in _1.HisDamage)
		{
			relicBattleEntryInfo.HisDamage.set_Item(item2.Key, item2.Value);
		}
		relicBattleEntryInfo.HisDamageRank = _1.HisDamageRank;
		relicBattleEntryInfo.HisDamageRankCharId = _1.HisDamageRankCharId;
		foreach (ProDictionary item3 in _1.HisSkillDamage)
		{
			relicBattleEntryInfo.HisSkillDamage.set_Item(item3.Key, item3.Value);
		}
		relicBattleEntryInfo.HisSkillRank = _1.HisSkillRank;
		relicBattleEntryInfo.HisSkillRankCharId = _1.HisSkillRankCharId;
		relicBattleEntryInfo.StartTime = new DateTime(_1.StartTime);
		relicBattleEntryInfo.EndTime = new DateTime(_1.EndTime);
		return relicBattleEntryInfo;
	}

	public static ProRelicBattleLevelInfo _0024OdB(RelicBattleLevelInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProRelicBattleLevelInfo proRelicBattleLevelInfo = new ProRelicBattleLevelInfo();
		proRelicBattleLevelInfo.LevelId = _1.LevelId;
		proRelicBattleLevelInfo.FirstPass = _1.FirstPass;
		if (_1.BattleRecordInfo != null)
		{
			ProRelicBattleLevelRecordInfo proRelicBattleLevelRecordInfo = _0024PdB(_1.BattleRecordInfo);
			if (proRelicBattleLevelRecordInfo != null)
			{
				proRelicBattleLevelInfo.BattleRecordInfo = proRelicBattleLevelRecordInfo;
			}
		}
		return proRelicBattleLevelInfo;
	}

	public static RelicBattleLevelInfo _0024pdB(ProRelicBattleLevelInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		RelicBattleLevelInfo relicBattleLevelInfo = new RelicBattleLevelInfo(_1.LevelId);
		relicBattleLevelInfo.FirstPass = _1.FirstPass;
		if (_1.BattleRecordInfo != null)
		{
			RelicBattleLevelRecordInfo relicBattleLevelRecordInfo = _0024qdB(_1.BattleRecordInfo);
			if (relicBattleLevelRecordInfo != null)
			{
				relicBattleLevelInfo.BattleRecordInfo = relicBattleLevelRecordInfo;
			}
		}
		return relicBattleLevelInfo;
	}

	public static ProRelicBattleLevelRecordInfo _0024PdB(RelicBattleLevelRecordInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProRelicBattleLevelRecordInfo proRelicBattleLevelRecordInfo = new ProRelicBattleLevelRecordInfo();
		proRelicBattleLevelRecordInfo.LevelId = _1.LevelId;
		foreach (CharSimpleInfo charInfo in _1.CharInfos)
		{
			ProCharSimpleInfo proCharSimpleInfo = _0024IXb(charInfo);
			if (proCharSimpleInfo != null)
			{
				proRelicBattleLevelRecordInfo.CharInfos.Add(proCharSimpleInfo);
			}
		}
		proRelicBattleLevelRecordInfo.RelicId = _1.RelicId;
		proRelicBattleLevelRecordInfo.RelicCharId = _1.RelicCharId;
		proRelicBattleLevelRecordInfo.Damage = _1.Damage;
		proRelicBattleLevelRecordInfo.SkillId = _1.SkillId;
		proRelicBattleLevelRecordInfo.SkillDamage = _1.SkillDamage;
		proRelicBattleLevelRecordInfo.CompleteAchIds.AddRange(_1.CompleteAchIds);
		return proRelicBattleLevelRecordInfo;
	}

	public static RelicBattleLevelRecordInfo _0024qdB(ProRelicBattleLevelRecordInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		RelicBattleLevelRecordInfo relicBattleLevelRecordInfo = new RelicBattleLevelRecordInfo(_1.LevelId);
		foreach (ProCharSimpleInfo charInfo in _1.CharInfos)
		{
			CharSimpleInfo charSimpleInfo = _0024iXb(charInfo);
			if (charSimpleInfo != null)
			{
				relicBattleLevelRecordInfo.CharInfos.Add(charSimpleInfo);
			}
		}
		relicBattleLevelRecordInfo.RelicId = _1.RelicId;
		relicBattleLevelRecordInfo.RelicCharId = _1.RelicCharId;
		relicBattleLevelRecordInfo.Damage = _1.Damage;
		relicBattleLevelRecordInfo.SkillId = _1.SkillId;
		relicBattleLevelRecordInfo.SkillDamage = _1.SkillDamage;
		relicBattleLevelRecordInfo.CompleteAchIds.AddRange(_1.CompleteAchIds);
		return relicBattleLevelRecordInfo;
	}

	public static ProRelicBattleCompletedInfo _0024QdB(RelicBattleCompletedInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProRelicBattleCompletedInfo proRelicBattleCompletedInfo = new ProRelicBattleCompletedInfo();
		proRelicBattleCompletedInfo.EntryId = _1.EntryId;
		proRelicBattleCompletedInfo.UserId = _1.UserId;
		if (_1.RecordInfos != null)
		{
			foreach (RelicBattleLevelRecordInfo recordInfo in _1.RecordInfos)
			{
				ProRelicBattleLevelRecordInfo proRelicBattleLevelRecordInfo = _0024PdB(recordInfo);
				if (proRelicBattleLevelRecordInfo != null)
				{
					proRelicBattleCompletedInfo.RecordInfos.Add(proRelicBattleLevelRecordInfo);
				}
			}
		}
		return proRelicBattleCompletedInfo;
	}

	public static RelicBattleCompletedInfo _0024rdB(ProRelicBattleCompletedInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		RelicBattleCompletedInfo relicBattleCompletedInfo = new RelicBattleCompletedInfo(_1.EntryId);
		relicBattleCompletedInfo.UserId = _1.UserId;
		if (_1.RecordInfos != null)
		{
			foreach (ProRelicBattleLevelRecordInfo recordInfo in _1.RecordInfos)
			{
				RelicBattleLevelRecordInfo relicBattleLevelRecordInfo = _0024qdB(recordInfo);
				if (relicBattleLevelRecordInfo != null)
				{
					relicBattleCompletedInfo.RecordInfos.Add(relicBattleLevelRecordInfo);
				}
			}
		}
		return relicBattleCompletedInfo;
	}

	public static BattleRecordRelicExtraInfo _0024RdB(ProBattleRecordRelicExtraInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new BattleRecordRelicExtraInfo
		{
			m_entryId = _1.EntryId,
			m_levelId = _1.LevelId,
			m_relicId = _1.RelicId
		};
	}

	public static ProBattleRecordRelicExtraInfo _0024sdB(BattleRecordRelicExtraInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProBattleRecordRelicExtraInfo
		{
			EntryId = _1.m_entryId,
			LevelId = _1.m_levelId,
			RelicId = _1.m_relicId
		};
	}

	public static RelicBattleEntryRankInfo _0024SdB(ProRelicBattleEntryRankInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new RelicBattleEntryRankInfo
		{
			EntryId = _1.EntryId,
			HisTotalDamageRank = _1.HisTotalDamageRank,
			HisDamageRank = _1.HisDamageRank,
			HisSkillRank = _1.HisSkillRank
		};
	}

	public static ProRelicBattleEntryRankInfo _0024tdB(RelicBattleEntryRankInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProRelicBattleEntryRankInfo
		{
			EntryId = _1.EntryId,
			HisTotalDamageRank = _1.HisTotalDamageRank,
			HisDamageRank = _1.HisDamageRank,
			HisSkillRank = _1.HisSkillRank
		};
	}

	public static ProMonthCard _0024TdB(MonthCard _1)
	{
		return new ProMonthCard
		{
			MonthCardId = _1.CardId,
			ExpiredTime = _1.ExpiredTime.Ticks
		};
	}

	public static MonthCard _0024udB(ProMonthCard _1)
	{
		return new MonthCard
		{
			CardId = _1.MonthCardId,
			ExpiredTime = new DateTime(_1.ExpiredTime)
		};
	}

	public static ProRiftReviewSectionInfo _0024UdB(RiftReviewSectionInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProRiftReviewSectionInfo proRiftReviewSectionInfo = new ProRiftReviewSectionInfo
		{
			SectionId = _1.m_sectionId
		};
		foreach (ItemInfo getReward in _1.m_getRewards)
		{
			proRiftReviewSectionInfo.GetRewards.Add(_0024OVb(getReward));
		}
		return proRiftReviewSectionInfo;
	}

	public static RiftReviewSectionInfo _0024vdB(ProRiftReviewSectionInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		RiftReviewSectionInfo riftReviewSectionInfo = new RiftReviewSectionInfo
		{
			m_sectionId = _1.SectionId
		};
		foreach (ProItemInfo getReward in _1.GetRewards)
		{
			riftReviewSectionInfo.m_getRewards.Add(_0024PVb(getReward));
		}
		return riftReviewSectionInfo;
	}

	public static List<ProRiftReviewSectionInfo> _0024VdB(IEnumerable<RiftReviewSectionInfo> _1)
	{
		List<ProRiftReviewSectionInfo> list = new List<ProRiftReviewSectionInfo>();
		foreach (RiftReviewSectionInfo item in _1)
		{
			list.Add(_0024UdB(item));
		}
		return list;
	}

	public static List<RiftReviewSectionInfo> _0024wdB(IEnumerable<ProRiftReviewSectionInfo> _1)
	{
		List<RiftReviewSectionInfo> list = new List<RiftReviewSectionInfo>();
		foreach (ProRiftReviewSectionInfo item in _1)
		{
			list.Add(_0024vdB(item));
		}
		return list;
	}

	public static ProRiftReviewAchievementDialogueInfo _0024WdB(RiftReviewAchievementDialogueInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProRiftReviewAchievementDialogueInfo proRiftReviewAchievementDialogueInfo = new ProRiftReviewAchievementDialogueInfo();
		proRiftReviewAchievementDialogueInfo.RiftReviewInfoId = _1.m_riftReviewInfoId;
		proRiftReviewAchievementDialogueInfo.AchievementDialogueIds.AddRange(_1.m_achievementDialogueIds);
		return proRiftReviewAchievementDialogueInfo;
	}

	public static RiftReviewAchievementDialogueInfo _0024xdB(ProRiftReviewAchievementDialogueInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		RiftReviewAchievementDialogueInfo riftReviewAchievementDialogueInfo = new RiftReviewAchievementDialogueInfo();
		riftReviewAchievementDialogueInfo.m_riftReviewInfoId = _1.RiftReviewInfoId;
		riftReviewAchievementDialogueInfo.m_achievementDialogueIds.AddRange(_1.AchievementDialogueIds);
		return riftReviewAchievementDialogueInfo;
	}

	public static List<ProRiftReviewAchievementDialogueInfo> _0024XdB(IEnumerable<RiftReviewAchievementDialogueInfo> _1)
	{
		List<ProRiftReviewAchievementDialogueInfo> list = new List<ProRiftReviewAchievementDialogueInfo>();
		foreach (RiftReviewAchievementDialogueInfo item in _1)
		{
			list.Add(_0024WdB(item));
		}
		return list;
	}

	public static List<RiftReviewAchievementDialogueInfo> _0024ydB(IEnumerable<ProRiftReviewAchievementDialogueInfo> _1)
	{
		List<RiftReviewAchievementDialogueInfo> list = new List<RiftReviewAchievementDialogueInfo>();
		foreach (ProRiftReviewAchievementDialogueInfo item in _1)
		{
			list.Add(_0024xdB(item));
		}
		return list;
	}

	public static ArrestWarrantInfo _0024YdB(ProArrestWarrantInfo _1)
	{
		ArrestWarrantInfo arrestWarrantInfo = new ArrestWarrantInfo();
		foreach (ProDictionary historyGold in _1.HistoryGolds)
		{
			arrestWarrantInfo.m_historyGoldNums.Add(historyGold.Key, historyGold.Value);
		}
		return arrestWarrantInfo;
	}

	public static ProArrestWarrantInfo _0024zdB(ArrestWarrantInfo _1)
	{
		ProArrestWarrantInfo proArrestWarrantInfo = new ProArrestWarrantInfo();
		foreach (KeyValuePair<int, int> historyGoldNum in _1.m_historyGoldNums)
		{
			proArrestWarrantInfo.HistoryGolds.Add(new ProDictionary
			{
				Key = historyGoldNum.Key,
				Value = historyGoldNum.Value
			});
		}
		return proArrestWarrantInfo;
	}

	public static SecretsDailyCopyInfo _0024ZdB(ProSecretsDailyCopyInfo _1)
	{
		SecretsDailyCopyInfo secretsDailyCopyInfo = new SecretsDailyCopyInfo
		{
			m_copyType = (SecretsCopyType)_1.CopyType,
			m_dailyRewardTimes = _1.DailyCompletedTimes,
			m_dailyChallengeTimes = _1.DailyChallengeTimes,
			m_dailyRewardTimesNeverExpires = _1.DailyRewardTimesNeverExpires
		};
		foreach (int completedSection in _1.CompletedSections)
		{
			secretsDailyCopyInfo.m_completedSections.Add(completedSection);
		}
		if (_1.ArrestWarrantInfo != null)
		{
			secretsDailyCopyInfo.m_arrestWarrantInfo = _0024YdB(_1.ArrestWarrantInfo);
		}
		return secretsDailyCopyInfo;
	}

	public static ProSecretsDailyCopyInfo _0024aDB(SecretsDailyCopyInfo _1)
	{
		ProSecretsDailyCopyInfo proSecretsDailyCopyInfo = new ProSecretsDailyCopyInfo
		{
			CopyType = (int)_1.m_copyType,
			DailyCompletedTimes = _1.m_dailyRewardTimes,
			DailyChallengeTimes = _1.m_dailyChallengeTimes,
			DailyRewardTimesNeverExpires = _1.m_dailyRewardTimesNeverExpires
		};
		foreach (int completedSection in _1.m_completedSections)
		{
			proSecretsDailyCopyInfo.CompletedSections.Add(completedSection);
		}
		if (_1.m_arrestWarrantInfo != null)
		{
			proSecretsDailyCopyInfo.ArrestWarrantInfo = _0024zdB(_1.m_arrestWarrantInfo);
		}
		return proSecretsDailyCopyInfo;
	}

	public static ProSelectedCardUnit _0024ADB(SelectedCardUnit _1)
	{
		ProSelectedCardUnit proSelectedCardUnit = new ProSelectedCardUnit();
		proSelectedCardUnit.PoolId = _1.m_cardPoolId;
		proSelectedCardUnit.Times = _1.m_times;
		proSelectedCardUnit.TenGuarantee = _1.m_isTenGuarantee;
		proSelectedCardUnit.SelectedGroupId = _1.m_selectedGroupId;
		proSelectedCardUnit.SelectCardItemsId = _1.m_selectedCardItemsId;
		foreach (KeyValuePair<int, int> groupId2Rate in _1.m_groupId2Rates)
		{
			proSelectedCardUnit.GroupId2Rates.Add(groupId2Rate.Key);
			proSelectedCardUnit.GroupId2Rates.Add(groupId2Rate.Value);
		}
		foreach (KeyValuePair<int, int> cardItemsId2Rate in _1.m_cardItemsId2Rates)
		{
			proSelectedCardUnit.CardItemsId2Rates.Add(cardItemsId2Rate.Key);
			proSelectedCardUnit.CardItemsId2Rates.Add(cardItemsId2Rate.Value);
		}
		return proSelectedCardUnit;
	}

	public static SelectedCardUnit _0024bDB(ProSelectedCardUnit _1)
	{
		SelectedCardUnit selectedCardUnit = new SelectedCardUnit(_1.PoolId);
		selectedCardUnit.m_times = _1.Times;
		selectedCardUnit.m_isTenGuarantee = _1.TenGuarantee;
		selectedCardUnit.m_selectedGroupId = _1.SelectedGroupId;
		selectedCardUnit.m_selectedCardItemsId = _1.SelectCardItemsId;
		for (int i = 0; i < _1.GroupId2Rates.Count; i += 2)
		{
			selectedCardUnit.m_groupId2Rates.set_Item(_1.GroupId2Rates.get_Item(i), _1.GroupId2Rates.get_Item(i + 1));
		}
		for (int j = 0; j < _1.CardItemsId2Rates.Count; j += 2)
		{
			selectedCardUnit.m_cardItemsId2Rates.set_Item(_1.CardItemsId2Rates.get_Item(j), _1.CardItemsId2Rates.get_Item(j + 1));
		}
		return selectedCardUnit;
	}

	public static ProSelectedPoolStatistics _0024BDB(SelectedPoolStatistics _1)
	{
		ProSelectedPoolStatistics proSelectedPoolStatistics = new ProSelectedPoolStatistics();
		proSelectedPoolStatistics.PoolId = _1.m_poolId;
		proSelectedPoolStatistics.TotalTimes = _1.m_times;
		foreach (KeyValuePair<int, int> groupId2Time in _1.m_groupId2Times)
		{
			proSelectedPoolStatistics.GroupId2Times.Add(groupId2Time.Key);
			proSelectedPoolStatistics.GroupId2Times.Add(groupId2Time.Value);
		}
		foreach (KeyValuePair<int, int> cardItemsId2Time in _1.m_cardItemsId2Times)
		{
			proSelectedPoolStatistics.CardItemsId2Times.Add(cardItemsId2Time.Key);
			proSelectedPoolStatistics.CardItemsId2Times.Add(cardItemsId2Time.Value);
		}
		return proSelectedPoolStatistics;
	}

	public static SelectedPoolStatistics _0024cDB(ProSelectedPoolStatistics _1)
	{
		SelectedPoolStatistics selectedPoolStatistics = new SelectedPoolStatistics(_1.PoolId);
		selectedPoolStatistics.m_times = _1.TotalTimes;
		for (int i = 0; i < _1.GroupId2Times.Count; i += 2)
		{
			selectedPoolStatistics.m_groupId2Times.set_Item(_1.GroupId2Times.get_Item(i), _1.GroupId2Times.get_Item(i + 1));
		}
		for (int j = 0; j < _1.CardItemsId2Times.Count; j += 2)
		{
			selectedPoolStatistics.m_cardItemsId2Times.set_Item(_1.CardItemsId2Times.get_Item(j), _1.CardItemsId2Times.get_Item(j + 1));
		}
		return selectedPoolStatistics;
	}

	public static ProCardPoolInfo _0024CDB(CardPoolInfo _1)
	{
		ProCardPoolInfo proCardPoolInfo = new ProCardPoolInfo();
		proCardPoolInfo.PoolId = _1.Id;
		proCardPoolInfo.SingleSeletedTimes = _1.SingleSelectedTimes;
		proCardPoolInfo.TenSelectedTimes = _1.TenSelectedTimes;
		proCardPoolInfo.IsSummonRareCharacter = _1.IsSummonRareCharacter;
		proCardPoolInfo.NoExchangeSelectTimesInCurOpen = _1.NoExchangeSelectTimesInCurOpen;
		proCardPoolInfo.LastSelectTime = _1.LastSelectTime.Ticks;
		foreach (KeyValuePair<int, int> exchangeId2Time in _1.ExchangeId2Times)
		{
			proCardPoolInfo.ExchangeId2Times.Add(new ProDictionary
			{
				Key = exchangeId2Time.Key,
				Value = exchangeId2Time.Value
			});
		}
		proCardPoolInfo.CustomCardIds.AddRange(_1.CustomCardIds);
		proCardPoolInfo.CustomResetTimes = _1.CustomResetTimes;
		foreach (SelectCardExchangeInfo newExchangeTime in _1.NewExchangeTimes)
		{
			ProSelectCardExchangeInfo proSelectCardExchangeInfo = _0024GDB(newExchangeTime);
			if (proSelectCardExchangeInfo != null)
			{
				proCardPoolInfo.NewExchangeTimes.Add(proSelectCardExchangeInfo);
			}
		}
		return proCardPoolInfo;
	}

	public static CardPoolInfo _0024dDB(ProCardPoolInfo _1)
	{
		CardPoolInfo cardPoolInfo = new CardPoolInfo(_1.PoolId);
		cardPoolInfo.SingleSelectedTimes = _1.SingleSeletedTimes;
		cardPoolInfo.TenSelectedTimes = _1.TenSelectedTimes;
		cardPoolInfo.IsSummonRareCharacter = _1.IsSummonRareCharacter;
		cardPoolInfo.NoExchangeSelectTimesInCurOpen = _1.NoExchangeSelectTimesInCurOpen;
		cardPoolInfo.LastSelectTime = new DateTime(_1.LastSelectTime);
		foreach (ProDictionary exchangeId2Time in _1.ExchangeId2Times)
		{
			cardPoolInfo.ExchangeId2Times.set_Item(exchangeId2Time.Key, exchangeId2Time.Value);
		}
		cardPoolInfo.CustomCardIds.AddRange(_1.CustomCardIds);
		cardPoolInfo.CustomResetTimes = _1.CustomResetTimes;
		foreach (ProSelectCardExchangeInfo newExchangeTime in _1.NewExchangeTimes)
		{
			SelectCardExchangeInfo selectCardExchangeInfo = _0024hDB(newExchangeTime);
			if (selectCardExchangeInfo != null)
			{
				cardPoolInfo.NewExchangeTimes.Add(selectCardExchangeInfo);
			}
		}
		return cardPoolInfo;
	}

	public static CardGuaranteeTimesInfo _0024DDB(ProCardGuaranteeTimesInfo _1)
	{
		return new CardGuaranteeTimesInfo
		{
			GuaranteedId = _1.GuaranteeTimesId,
			GuaranteedTimes = _1.GuaranteedTimes,
			LoopTimes = _1.LoopTimes,
			CurSelectedTimes = _1.CurSelectedTimes
		};
	}

	public static ProCardGuaranteeTimesInfo _0024eDB(CardGuaranteeTimesInfo _1)
	{
		return new ProCardGuaranteeTimesInfo
		{
			GuaranteeTimesId = _1.GuaranteedId,
			GuaranteedTimes = _1.GuaranteedTimes,
			LoopTimes = _1.LoopTimes,
			CurSelectedTimes = _1.CurSelectedTimes
		};
	}

	public static SelectCardCostTypeResult _0024EDB(ProSelectCardCostTypeResultInfo _1)
	{
		return new SelectCardCostTypeResult
		{
			CanSelect = _1.CanSelect,
			CostType = (SelectCardCostType)_1.CostType,
			GiftId = _1.GiftId,
			SpecialTicketId = _1.SpecialTicketId,
			LeftFreeTimes = _1.LeftFreeTimes
		};
	}

	public static ProSelectCardCostTypeResultInfo _0024fDB(SelectCardCostTypeResult _1)
	{
		return new ProSelectCardCostTypeResultInfo
		{
			CanSelect = _1.CanSelect,
			CostType = (int)_1.CostType,
			GiftId = _1.GiftId,
			SpecialTicketId = _1.SpecialTicketId,
			LeftFreeTimes = _1.LeftFreeTimes
		};
	}

	public static CondCardPoolUnlockInfo _0024FDB(ProCondCardPoolUnlockInfo _1)
	{
		if (_1 == null)
		{
			return new CondCardPoolUnlockInfo();
		}
		return new CondCardPoolUnlockInfo
		{
			StartTime = new DateTime(_1.StartTime),
			EndTime = new DateTime(_1.EndTime)
		};
	}

	public static ProCondCardPoolUnlockInfo _0024gDB(CondCardPoolUnlockInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProCondCardPoolUnlockInfo
		{
			StartTime = _1.StartTime.Ticks,
			EndTime = _1.EndTime.Ticks
		};
	}

	public static ProSelectCardExchangeInfo _0024GDB(SelectCardExchangeInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProSelectCardExchangeInfo
		{
			ExchangeId = _1.ExchangeId,
			FromId = _1.FromId,
			ToId = _1.ToId,
			Times = _1.Times
		};
	}

	public static SelectCardExchangeInfo _0024hDB(ProSelectCardExchangeInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new SelectCardExchangeInfo
		{
			ExchangeId = _1.ExchangeId,
			FromId = _1.FromId,
			ToId = _1.ToId,
			Times = _1.Times
		};
	}

	public static WishJewelrySelectResultInfo _0024HDB(ProWishJewelrySelectResultInfo _1, int _1, int _1, bool _1, int _1)
	{
		WishJewelrySelectResultInfo wishJewelrySelectResultInfo = new WishJewelrySelectResultInfo(_1, _1, _1, _1);
		if (_1 == null)
		{
			return wishJewelrySelectResultInfo;
		}
		wishJewelrySelectResultInfo.CurGuaranteedTimes = _1.CurGuaranteedTimes;
		wishJewelrySelectResultInfo.DoneGetTrackTimes = _1.DoneGetTrackTimes;
		wishJewelrySelectResultInfo.CurTrackSSRTimes = _1.CurTrackSSRTimes;
		wishJewelrySelectResultInfo.IncSelectedCoreItemIds.AddRange(_1.IncSelectedCoreItemIds);
		wishJewelrySelectResultInfo.IncSelectedTrackItemIds.AddRange(_1.IncSelectedTrackItemIds);
		wishJewelrySelectResultInfo.IncSelectedFillItemIds.AddRange(_1.IncSelectedFillItemIds);
		foreach (ProWishJewelrySelectRecordInfo incSelectedRecordInfo in _1.IncSelectedRecordInfos)
		{
			WishJewelrySelectRecordInfo wishJewelrySelectRecordInfo = _0024JDB(incSelectedRecordInfo);
			if (wishJewelrySelectRecordInfo != null)
			{
				wishJewelrySelectResultInfo.IncSelectedRecordInfos.Add(wishJewelrySelectRecordInfo);
			}
		}
		wishJewelrySelectResultInfo.IsClosed = _1.IsClosed;
		wishJewelrySelectResultInfo.LastSelectedTime = new DateTime(_1.LastSelectedTime);
		foreach (ProBagItemInfo getItem in _1.GetItems)
		{
			BagItem bagItem = _0024MVb(getItem);
			if (bagItem != null)
			{
				wishJewelrySelectResultInfo.GetItems.Add(bagItem);
			}
		}
		return wishJewelrySelectResultInfo;
	}

	public static ProWishJewelrySelectResultInfo _0024iDB(WishJewelrySelectResultInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProWishJewelrySelectResultInfo proWishJewelrySelectResultInfo = new ProWishJewelrySelectResultInfo();
		proWishJewelrySelectResultInfo.CurGuaranteedTimes = _1.CurGuaranteedTimes;
		proWishJewelrySelectResultInfo.DoneGetTrackTimes = _1.DoneGetTrackTimes;
		proWishJewelrySelectResultInfo.CurTrackSSRTimes = _1.CurTrackSSRTimes;
		proWishJewelrySelectResultInfo.IncSelectedCoreItemIds.AddRange(_1.IncSelectedCoreItemIds);
		proWishJewelrySelectResultInfo.IncSelectedTrackItemIds.AddRange(_1.IncSelectedTrackItemIds);
		proWishJewelrySelectResultInfo.IncSelectedFillItemIds.AddRange(_1.IncSelectedFillItemIds);
		foreach (WishJewelrySelectRecordInfo incSelectedRecordInfo in _1.IncSelectedRecordInfos)
		{
			ProWishJewelrySelectRecordInfo proWishJewelrySelectRecordInfo = _0024kDB(incSelectedRecordInfo);
			if (proWishJewelrySelectRecordInfo != null)
			{
				proWishJewelrySelectResultInfo.IncSelectedRecordInfos.Add(proWishJewelrySelectRecordInfo);
			}
		}
		proWishJewelrySelectResultInfo.IsClosed = _1.IsClosed;
		proWishJewelrySelectResultInfo.LastSelectedTime = _1.LastSelectedTime.Ticks;
		foreach (BagItem getItem in _1.GetItems)
		{
			ProBagItemInfo proBagItemInfo = _0024nVb(getItem);
			if (proBagItemInfo != null)
			{
				proWishJewelrySelectResultInfo.GetItems.Add(proBagItemInfo);
			}
		}
		return proWishJewelrySelectResultInfo;
	}

	public static WishJewelryPoolInfo _0024IDB(ProWishJewelryPoolInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		WishJewelryPoolInfo wishJewelryPoolInfo = new WishJewelryPoolInfo(_1.Id);
		wishJewelryPoolInfo.SingleSelectedTimes = _1.SingleSelectedTimes;
		wishJewelryPoolInfo.FiveSelectedTimes = _1.FiveSelectedTimes;
		wishJewelryPoolInfo.CurGuaranteedTimes = _1.CurGuaranteedTimes;
		wishJewelryPoolInfo.DoneGetTrackTimes = _1.DoneGetTrackTimes;
		wishJewelryPoolInfo.CurTrackItemId = _1.CurTrackItemId;
		wishJewelryPoolInfo.CurTrackSSRTimes = _1.CurTrackSSRTimes;
		wishJewelryPoolInfo.SelectedCoreItemIds.AddRange(_1.SelectedCoreItemIds);
		wishJewelryPoolInfo.SelectedTrackItemIds.AddRange(_1.SelectedTrackItemIds);
		foreach (ProWishJewelrySelectRecordInfo selectedRecordInfo in _1.SelectedRecordInfos)
		{
			WishJewelrySelectRecordInfo wishJewelrySelectRecordInfo = _0024JDB(selectedRecordInfo);
			if (wishJewelrySelectRecordInfo != null)
			{
				wishJewelryPoolInfo.SelectedRecordInfos.Add(wishJewelrySelectRecordInfo);
			}
		}
		wishJewelryPoolInfo.LastSelectedTime = new DateTime(_1.LastSelectedTime);
		wishJewelryPoolInfo.IsClosed = wishJewelryPoolInfo.IsClosed;
		return wishJewelryPoolInfo;
	}

	public static ProWishJewelryPoolInfo _0024jDB(WishJewelryPoolInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProWishJewelryPoolInfo proWishJewelryPoolInfo = new ProWishJewelryPoolInfo();
		proWishJewelryPoolInfo.Id = _1.Id;
		proWishJewelryPoolInfo.SingleSelectedTimes = _1.SingleSelectedTimes;
		proWishJewelryPoolInfo.FiveSelectedTimes = _1.FiveSelectedTimes;
		proWishJewelryPoolInfo.CurGuaranteedTimes = _1.CurGuaranteedTimes;
		proWishJewelryPoolInfo.DoneGetTrackTimes = _1.DoneGetTrackTimes;
		proWishJewelryPoolInfo.CurTrackItemId = _1.CurTrackItemId;
		proWishJewelryPoolInfo.CurTrackSSRTimes = _1.CurTrackSSRTimes;
		if (_1.SelectedCoreItemIds != null)
		{
			proWishJewelryPoolInfo.SelectedCoreItemIds.AddRange(_1.SelectedCoreItemIds);
		}
		if (_1.SelectedTrackItemIds != null)
		{
			proWishJewelryPoolInfo.SelectedTrackItemIds.AddRange(_1.SelectedTrackItemIds);
		}
		if (_1.SelectedRecordInfos != null)
		{
			foreach (WishJewelrySelectRecordInfo selectedRecordInfo in _1.SelectedRecordInfos)
			{
				ProWishJewelrySelectRecordInfo proWishJewelrySelectRecordInfo = _0024kDB(selectedRecordInfo);
				if (proWishJewelrySelectRecordInfo != null)
				{
					proWishJewelryPoolInfo.SelectedRecordInfos.Add(proWishJewelrySelectRecordInfo);
				}
			}
		}
		proWishJewelryPoolInfo.LastSelectedTime = _1.LastSelectedTime.Ticks;
		proWishJewelryPoolInfo.IsClosed = _1.IsClosed;
		return proWishJewelryPoolInfo;
	}

	public static WishJewelrySelectRecordInfo _0024JDB(ProWishJewelrySelectRecordInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new WishJewelrySelectRecordInfo
		{
			WishJewelryItemId = _1.WishJewelryItemId,
			GroupId = _1.GroupId,
			SelectedTime = new DateTime(_1.SelectedTime)
		};
	}

	public static ProWishJewelrySelectRecordInfo _0024kDB(WishJewelrySelectRecordInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProWishJewelrySelectRecordInfo
		{
			WishJewelryItemId = _1.WishJewelryItemId,
			GroupId = _1.GroupId,
			SelectedTime = _1.SelectedTime.Ticks
		};
	}

	public static SBSectCustomizedActorInfo _0024KDB(ProSBSectCustomizedActorInfo _1)
	{
		SBSectCustomizedActorInfo sBSectCustomizedActorInfo = new SBSectCustomizedActorInfo();
		sBSectCustomizedActorInfo.Level = _1.Level;
		sBSectCustomizedActorInfo.Star = _1.Star;
		sBSectCustomizedActorInfo.WeaponLevel = _1.WeaponLevel;
		sBSectCustomizedActorInfo.WeaponGradeLevel = _1.WeaponGradeLevel;
		sBSectCustomizedActorInfo.InnerMainLevel = _1.InnerMainLevel;
		sBSectCustomizedActorInfo.InnerForcePoint = _1.InnerForcePoint;
		sBSectCustomizedActorInfo.EquipSectionLevel = _1.EquipSectionLevel;
		sBSectCustomizedActorInfo.StargazingLevel = _1.StargazingLevel;
		sBSectCustomizedActorInfo.DivineWeaponLevel = _1.DivineWeaponLevel;
		foreach (ProDictionary item in _1.DivineWeapon)
		{
			sBSectCustomizedActorInfo.DivineWeapon.Add((DivineWeaponEnhanceGroupType)item.Key, item.Value);
		}
		if (_1.StarCrystal.Count > 0)
		{
			for (int i = 0; i < _1.StarCrystal.Count && i < sBSectCustomizedActorInfo.StarCrystal.Length; i++)
			{
				sBSectCustomizedActorInfo.StarCrystal[i] = _1.StarCrystal.get_Item(i);
			}
		}
		foreach (ProDictionary item2 in _1.InnerForceRefined)
		{
			sBSectCustomizedActorInfo.InnerForceRefined.Add((PropertiesId)item2.Key, item2.Value);
		}
		if (_1.InnerArcaneSkills.Count > 0)
		{
			sBSectCustomizedActorInfo.InnerArcaneSkills.AddRange(_1.InnerArcaneSkills);
		}
		return sBSectCustomizedActorInfo;
	}

	public static ProSBSectCustomizedActorInfo _0024lDB(SBSectCustomizedActorInfo _1)
	{
		ProSBSectCustomizedActorInfo proSBSectCustomizedActorInfo = new ProSBSectCustomizedActorInfo();
		proSBSectCustomizedActorInfo.Level = _1.Level;
		proSBSectCustomizedActorInfo.Star = _1.Star;
		proSBSectCustomizedActorInfo.WeaponLevel = _1.WeaponLevel;
		proSBSectCustomizedActorInfo.WeaponGradeLevel = _1.WeaponGradeLevel;
		proSBSectCustomizedActorInfo.InnerMainLevel = _1.InnerMainLevel;
		proSBSectCustomizedActorInfo.InnerForcePoint = _1.InnerForcePoint;
		proSBSectCustomizedActorInfo.EquipSectionLevel = _1.EquipSectionLevel;
		proSBSectCustomizedActorInfo.StargazingLevel = _1.StargazingLevel;
		proSBSectCustomizedActorInfo.DivineWeaponLevel = _1.DivineWeaponLevel;
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, int> item in _1.DivineWeapon)
		{
			ProDictionary proDictionary = new ProDictionary();
			proDictionary.Key = (int)item.Key;
			proDictionary.Value = item.Value;
			proSBSectCustomizedActorInfo.DivineWeapon.Add(proDictionary);
		}
		proSBSectCustomizedActorInfo.StarCrystal.AddRange(_1.StarCrystal);
		foreach (KeyValuePair<PropertiesId, int> item2 in _1.InnerForceRefined)
		{
			ProDictionary proDictionary2 = new ProDictionary();
			proDictionary2.Key = (int)item2.Key;
			proDictionary2.Value = item2.Value;
			proSBSectCustomizedActorInfo.InnerForceRefined.Add(proDictionary2);
		}
		if (_1.InnerArcaneSkills.Count > 0)
		{
			proSBSectCustomizedActorInfo.InnerArcaneSkills.AddRange(_1.InnerArcaneSkills);
		}
		return proSBSectCustomizedActorInfo;
	}

	public static SBSectCharacterInfo _0024LDB(ProSBSectCharacterInfo _1)
	{
		SBSectCharacterInfo sBSectCharacterInfo = new SBSectCharacterInfo
		{
			CharId = _1.CharId
		};
		if (_1.SelectedActiveSkillIds.Count > 0)
		{
			sBSectCharacterInfo.SelectedActiveSkillIds.AddRange(_1.SelectedActiveSkillIds);
		}
		if (_1.SelectedPassiveSkillIds.Count > 0)
		{
			sBSectCharacterInfo.SelectedPassiveSkillIds.AddRange(_1.SelectedPassiveSkillIds);
		}
		for (int i = 0; i < sBSectCharacterInfo.SoulStoneInstanceIds.Length; i++)
		{
			if (i < _1.SoulStoneInstanceIds.Count)
			{
				sBSectCharacterInfo.SoulStoneInstanceIds[i] = _1.SoulStoneInstanceIds.get_Item(i);
			}
		}
		foreach (ProSBSectCharacterEquipInfo equipInfo in _1.EquipInfos)
		{
			sBSectCharacterInfo.EquipInfos.set_Item((CharacterEquipType)equipInfo.EquipType, equipInfo.ScrollInstanceId);
		}
		return sBSectCharacterInfo;
	}

	public static ProSBSectCharacterInfo _0024mDB(SBSectCharacterInfo _1)
	{
		ProSBSectCharacterInfo proSBSectCharacterInfo = new ProSBSectCharacterInfo();
		proSBSectCharacterInfo.CharId = _1.CharId;
		if (_1.SelectedActiveSkillIds.Count > 0)
		{
			proSBSectCharacterInfo.SelectedActiveSkillIds.AddRange(_1.SelectedActiveSkillIds);
		}
		if (_1.SelectedPassiveSkillIds.Count > 0)
		{
			proSBSectCharacterInfo.SelectedPassiveSkillIds.AddRange(_1.SelectedPassiveSkillIds);
		}
		proSBSectCharacterInfo.SoulStoneInstanceIds.AddRange(_1.SoulStoneInstanceIds);
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in _1.EquipInfos)
		{
			ProSBSectCharacterEquipInfo proSBSectCharacterEquipInfo = new ProSBSectCharacterEquipInfo();
			proSBSectCharacterEquipInfo.EquipType = (int)equipInfo.Key;
			proSBSectCharacterEquipInfo.ScrollInstanceId = equipInfo.Value;
			proSBSectCharacterInfo.EquipInfos.Add(proSBSectCharacterEquipInfo);
		}
		return proSBSectCharacterInfo;
	}

	public static ProSBSectSeasonInfo _0024MDB(SBSectSeasonInfo _1)
	{
		ProSBSectSeasonInfo proSBSectSeasonInfo = new ProSBSectSeasonInfo();
		proSBSectSeasonInfo.SeasonId = _1.SeasonId;
		proSBSectSeasonInfo.IsJoinSeason = _1.IsJoinSeason;
		_ = _1.JoinSeasonDate;
		proSBSectSeasonInfo.JoinSeasonDate = _1.JoinSeasonDate.Ticks;
		proSBSectSeasonInfo.CurChallengeNum = _1.CurChallengeNum;
		_ = _1.ChallengeRestoreDay;
		proSBSectSeasonInfo.ChallengeRestoreDay = _1.ChallengeRestoreDay.Ticks;
		proSBSectSeasonInfo.GiveUpChallengeNum = _1.GiveUpChallengeNum;
		_ = _1.ChallengeCoolDownEnd;
		proSBSectSeasonInfo.ChallengeCoolDownEnd = _1.ChallengeCoolDownEnd.Ticks;
		foreach (SBSectCityInfo value in _1.CityInfos.Values)
		{
			proSBSectSeasonInfo.CityInfos.Add(_0024oDB(value));
		}
		proSBSectSeasonInfo.HasGotDefenceReward = _1.HasGotDefenceReward;
		if (_1.FormationCharacters.Count > 0)
		{
			foreach (KeyValuePair<int, int> formationCharacter in _1.FormationCharacters)
			{
				ProDictionary item = new ProDictionary
				{
					Key = formationCharacter.Key,
					Value = formationCharacter.Value
				};
				proSBSectSeasonInfo.FormationCharacters.Add(item);
			}
		}
		if (_1.DefenceInfo != null)
		{
			proSBSectSeasonInfo.DefenceInfo = _0024xDB(_1.DefenceInfo);
		}
		proSBSectSeasonInfo.FirstMatch = _1.FirstMatch;
		proSBSectSeasonInfo.ForceReachMatchRobotNum = _1.ForceReachMatchRobotNum;
		proSBSectSeasonInfo.ForceBattleFailRobotNum = _1.ForceBattleFailRobotNum;
		proSBSectSeasonInfo.BattleFailForceRange = _1.BattleFailForceRange;
		proSBSectSeasonInfo.BattleFailNumOfForceRange = _1.BattleFailNumOfForceRange;
		if (_1.RepeatMatchIgnore != null && _1.RepeatMatchIgnore.Count > 0)
		{
			foreach (KeyValuePair<string, int> item2 in _1.RepeatMatchIgnore)
			{
				ProStr2IntPair proStr2IntPair = new ProStr2IntPair();
				proStr2IntPair.Key = item2.Key;
				proStr2IntPair.Value = item2.Value;
				proSBSectSeasonInfo.RepeatMatchIgnore.Add(proStr2IntPair);
			}
		}
		if (_1.RepeatBattleIgnore != null && _1.RepeatBattleIgnore.Count > 0)
		{
			foreach (KeyValuePair<string, int> item3 in _1.RepeatBattleIgnore)
			{
				ProStr2IntPair proStr2IntPair2 = new ProStr2IntPair();
				proStr2IntPair2.Key = item3.Key;
				proStr2IntPair2.Value = item3.Value;
				proSBSectSeasonInfo.RepeatBattleIgnore.Add(proStr2IntPair2);
			}
		}
		if (_1.ChallengeInfo != null)
		{
			proSBSectSeasonInfo.ChallengeInfo = _0024zDB(_1.ChallengeInfo);
		}
		if (_1.HuanShouSeasonInfo != null)
		{
			proSBSectSeasonInfo.HuanShouSeasonInfo = _0024MeB(_1.HuanShouSeasonInfo);
		}
		proSBSectSeasonInfo.ReportIds.AddRange(_1.ReportIds);
		proSBSectSeasonInfo.LastReportUpdateTime = _1.LastReportUpdateTime.Ticks;
		proSBSectSeasonInfo.ReportTodaySharedNum = _1.ReportTodaySharedNum;
		return proSBSectSeasonInfo;
	}

	public static SBSectSeasonInfo _0024nDB(ProSBSectSeasonInfo _1)
	{
		SBSectSeasonInfo sBSectSeasonInfo = new SBSectSeasonInfo();
		sBSectSeasonInfo.SeasonId = _1.SeasonId;
		sBSectSeasonInfo.IsJoinSeason = _1.IsJoinSeason;
		if (_1.JoinSeasonDate > 0)
		{
			sBSectSeasonInfo.JoinSeasonDate = new DateTime(_1.JoinSeasonDate);
		}
		sBSectSeasonInfo.CurChallengeNum = _1.CurChallengeNum;
		if (_1.ChallengeRestoreDay > 0)
		{
			sBSectSeasonInfo.ChallengeRestoreDay = new DateTime(_1.ChallengeRestoreDay);
		}
		sBSectSeasonInfo.GiveUpChallengeNum = _1.GiveUpChallengeNum;
		if (_1.ChallengeCoolDownEnd > 0)
		{
			sBSectSeasonInfo.ChallengeCoolDownEnd = new DateTime(_1.ChallengeCoolDownEnd);
		}
		foreach (ProSBSectCityInfo cityInfo in _1.CityInfos)
		{
			SBSectCityInfo sBSectCityInfo = _0024NDB(cityInfo);
			sBSectSeasonInfo.CityInfos.Add(sBSectCityInfo.Id, sBSectCityInfo);
		}
		sBSectSeasonInfo.HasGotDefenceReward = _1.HasGotDefenceReward;
		foreach (ProDictionary formationCharacter in _1.FormationCharacters)
		{
			sBSectSeasonInfo.FormationCharacters.Add(formationCharacter.Key, formationCharacter.Value);
		}
		if (_1.DefenceInfo != null)
		{
			sBSectSeasonInfo.DefenceInfo = _0024WDB(_1.DefenceInfo);
		}
		sBSectSeasonInfo.FirstMatch = _1.FirstMatch;
		sBSectSeasonInfo.ForceReachMatchRobotNum = _1.ForceReachMatchRobotNum;
		sBSectSeasonInfo.ForceBattleFailRobotNum = _1.ForceBattleFailRobotNum;
		sBSectSeasonInfo.BattleFailForceRange = _1.BattleFailForceRange;
		sBSectSeasonInfo.BattleFailNumOfForceRange = _1.BattleFailNumOfForceRange;
		if (_1.RepeatMatchIgnore != null && _1.RepeatMatchIgnore.Count > 0)
		{
			if (sBSectSeasonInfo.RepeatMatchIgnore == null)
			{
				sBSectSeasonInfo.RepeatMatchIgnore = new Dictionary<string, int>();
			}
			foreach (ProStr2IntPair item in _1.RepeatMatchIgnore)
			{
				sBSectSeasonInfo.RepeatMatchIgnore.set_Item(item.Key, item.Value);
			}
		}
		if (_1.RepeatBattleIgnore != null && _1.RepeatBattleIgnore.Count > 0)
		{
			if (sBSectSeasonInfo.RepeatBattleIgnore == null)
			{
				sBSectSeasonInfo.RepeatBattleIgnore = new Dictionary<string, int>();
			}
			foreach (ProStr2IntPair item2 in _1.RepeatBattleIgnore)
			{
				sBSectSeasonInfo.RepeatBattleIgnore.set_Item(item2.Key, item2.Value);
			}
		}
		if (_1.ChallengeInfo != null)
		{
			sBSectSeasonInfo.ChallengeInfo = _0024YDB(_1.ChallengeInfo);
		}
		if (_1.HuanShouSeasonInfo != null)
		{
			sBSectSeasonInfo.HuanShouSeasonInfo = _0024meB(_1.HuanShouSeasonInfo);
		}
		sBSectSeasonInfo.ReportIds.AddRange(_1.ReportIds);
		sBSectSeasonInfo.LastReportUpdateTime = new DateTime(_1.LastReportUpdateTime);
		sBSectSeasonInfo.ReportTodaySharedNum = _1.ReportTodaySharedNum;
		return sBSectSeasonInfo;
	}

	public static SBSectCityInfo _0024NDB(ProSBSectCityInfo _1)
	{
		return new SBSectCityInfo
		{
			Id = _1.Id,
			Level = _1.Level
		};
	}

	public static ProSBSectCityInfo _0024oDB(SBSectCityInfo _1)
	{
		return new ProSBSectCityInfo
		{
			Id = _1.Id,
			Level = _1.Level
		};
	}

	public static SBSectDefencePlayerInfo _0024ODB(ProSBSectDefencePlayerInfo _1)
	{
		return new SBSectDefencePlayerInfo
		{
			UserId = _1.UserId,
			IsRobot = _1.IsRobot,
			ChiefId = _1.ChiefId,
			ChiefSkinId = _1.ChiefSkinId,
			HomeStyleId = _1.HomeStyleId,
			PlaqueStyleId = _1.PlaqueStyleId,
			Force = _1.Force
		};
	}

	public static ProSBSectDefencePlayerInfo _0024pDB(SBSectDefencePlayerInfo _1)
	{
		return new ProSBSectDefencePlayerInfo
		{
			UserId = _1.UserId,
			IsRobot = _1.IsRobot,
			ChiefId = _1.ChiefId,
			ChiefSkinId = _1.ChiefSkinId,
			HomeStyleId = _1.HomeStyleId,
			PlaqueStyleId = _1.PlaqueStyleId,
			Force = _1.Force
		};
	}

	public static SBSectDefencePlayerSummaryInfo _0024PDB(ProSBSectDefencePlayerSummaryInfo _1)
	{
		return new SBSectDefencePlayerSummaryInfo
		{
			Name = _1.Name,
			Level = _1.Level,
			HeadIcon = _1.HeadIcon,
			EquipTitleId = _1.EquipTitleId,
			BattleShowIcon = _1.BattleShowIcon
		};
	}

	public static ProSBSectDefencePlayerSummaryInfo _0024qDB(SBSectDefencePlayerSummaryInfo _1)
	{
		return new ProSBSectDefencePlayerSummaryInfo
		{
			Name = _1.Name,
			Level = _1.Level,
			HeadIcon = _1.HeadIcon,
			EquipTitleId = _1.EquipTitleId,
			BattleShowIcon = _1.BattleShowIcon
		};
	}

	public static SBSectDefenceCharInfo _0024QDB(ProSBSectDefenceCharInfo _1)
	{
		SBSectDefenceCharInfo sBSectDefenceCharInfo = new SBSectDefenceCharInfo();
		if (_1.InstanceInfo != null)
		{
			sBSectDefenceCharInfo.InstanceInfo = _0024Pwb(_1.InstanceInfo);
		}
		sBSectDefenceCharInfo.Position = ((_1.Position == null) ? Grid2D.Null : _0024ewb(_1.Position));
		sBSectDefenceCharInfo.ActionValue = _1.ActionValue;
		sBSectDefenceCharInfo.AiTacticId = _1.AiTacticId;
		return sBSectDefenceCharInfo;
	}

	public static ProSBSectDefenceCharInfo _0024rDB(SBSectDefenceCharInfo _1)
	{
		ProSBSectDefenceCharInfo proSBSectDefenceCharInfo = new ProSBSectDefenceCharInfo();
		if (_1.InstanceInfo != null)
		{
			proSBSectDefenceCharInfo.InstanceInfo = _0024Owb(_1.InstanceInfo);
		}
		if (Grid2D._0024afb(_1.Position, Grid2D.Null))
		{
			proSBSectDefenceCharInfo.Position = _0024Ewb(_1.Position);
		}
		proSBSectDefenceCharInfo.ActionValue = _1.ActionValue;
		proSBSectDefenceCharInfo.AiTacticId = _1.AiTacticId;
		return proSBSectDefenceCharInfo;
	}

	public static SBSectDefenceCharSimpleInfo _0024RDB(ProSBSectDefenceCharSimpleInfo _1)
	{
		return new SBSectDefenceCharSimpleInfo
		{
			CharId = _1.CharId,
			Position = ((_1.Position == null) ? Grid2D.Null : _0024ewb(_1.Position)),
			ActionValue = _1.ActionValue,
			AiTacticId = _1.AiTacticId
		};
	}

	public static ProSBSectDefenceCharSimpleInfo _0024sDB(SBSectDefenceCharSimpleInfo _1)
	{
		ProSBSectDefenceCharSimpleInfo proSBSectDefenceCharSimpleInfo = new ProSBSectDefenceCharSimpleInfo();
		proSBSectDefenceCharSimpleInfo.CharId = _1.CharId;
		if (Grid2D._0024afb(_1.Position, Grid2D.Null))
		{
			proSBSectDefenceCharSimpleInfo.Position = _0024Ewb(_1.Position);
		}
		proSBSectDefenceCharSimpleInfo.ActionValue = _1.ActionValue;
		proSBSectDefenceCharSimpleInfo.AiTacticId = _1.AiTacticId;
		return proSBSectDefenceCharSimpleInfo;
	}

	public static SBSectDefenceOrganInfo _0024SDB(ProSBSectDefenceOrganInfo _1)
	{
		return new SBSectDefenceOrganInfo
		{
			Id = _1.Id,
			Level = _1.Level,
			Position = ((_1.Position == null) ? Grid2D.Null : _0024ewb(_1.Position)),
			ActorId = _1.ActorId
		};
	}

	public static ProSBSectDefenceOrganInfo _0024tDB(SBSectDefenceOrganInfo _1)
	{
		ProSBSectDefenceOrganInfo proSBSectDefenceOrganInfo = new ProSBSectDefenceOrganInfo();
		proSBSectDefenceOrganInfo.Id = _1.Id;
		proSBSectDefenceOrganInfo.Level = _1.Level;
		if (Grid2D._0024afb(_1.Position, Grid2D.Null))
		{
			proSBSectDefenceOrganInfo.Position = _0024Ewb(_1.Position);
		}
		proSBSectDefenceOrganInfo.ActorId = _1.ActorId;
		return proSBSectDefenceOrganInfo;
	}

	public static SBSectDefenceOrganSimpleInfo _0024TDB(ProSBSectDefenceOrganSimpleInfo _1)
	{
		return new SBSectDefenceOrganSimpleInfo
		{
			Id = _1.Id,
			Position = ((_1.Position == null) ? Grid2D.Null : _0024ewb(_1.Position))
		};
	}

	public static ProSBSectDefenceOrganSimpleInfo _0024uDB(SBSectDefenceOrganSimpleInfo _1)
	{
		ProSBSectDefenceOrganSimpleInfo proSBSectDefenceOrganSimpleInfo = new ProSBSectDefenceOrganSimpleInfo();
		proSBSectDefenceOrganSimpleInfo.Id = _1.Id;
		if (Grid2D._0024afb(_1.Position, Grid2D.Null))
		{
			proSBSectDefenceOrganSimpleInfo.Position = _0024Ewb(_1.Position);
		}
		return proSBSectDefenceOrganSimpleInfo;
	}

	public static SBSectCityDefenceInfo _0024UDB(ProSBSectCityDefenceInfo _1)
	{
		SBSectCityDefenceInfo sBSectCityDefenceInfo = new SBSectCityDefenceInfo();
		sBSectCityDefenceInfo.Id = _1.Id;
		sBSectCityDefenceInfo.Level = _1.Level;
		sBSectCityDefenceInfo.Strategy = _1.Strategy;
		sBSectCityDefenceInfo.BattleAssistId = _1.BattleAssistId;
		foreach (ProSBSectDefenceCharInfo charInfo in _1.CharInfos)
		{
			SBSectDefenceCharInfo sBSectDefenceCharInfo = _0024QDB(charInfo);
			if (sBSectDefenceCharInfo.InstanceInfo != null)
			{
				sBSectCityDefenceInfo.CharInfos.Add(sBSectDefenceCharInfo);
			}
		}
		foreach (ProSBSectDefenceOrganInfo organInfo in _1.OrganInfos)
		{
			sBSectCityDefenceInfo.OrganInfos.Add(_0024SDB(organInfo));
		}
		return sBSectCityDefenceInfo;
	}

	public static ProSBSectCityDefenceInfo _0024vDB(SBSectCityDefenceInfo _1)
	{
		ProSBSectCityDefenceInfo proSBSectCityDefenceInfo = new ProSBSectCityDefenceInfo();
		proSBSectCityDefenceInfo.Id = _1.Id;
		proSBSectCityDefenceInfo.Level = _1.Level;
		proSBSectCityDefenceInfo.Strategy = _1.Strategy;
		proSBSectCityDefenceInfo.BattleAssistId = _1.BattleAssistId;
		foreach (SBSectDefenceCharInfo charInfo in _1.CharInfos)
		{
			proSBSectCityDefenceInfo.CharInfos.Add(_0024rDB(charInfo));
		}
		foreach (SBSectDefenceOrganInfo organInfo in _1.OrganInfos)
		{
			proSBSectCityDefenceInfo.OrganInfos.Add(_0024tDB(organInfo));
		}
		return proSBSectCityDefenceInfo;
	}

	public static SBSectCityDefenceSimpleInfo _0024VDB(ProSBSectCityDefenceSimpleInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		SBSectCityDefenceSimpleInfo sBSectCityDefenceSimpleInfo = new SBSectCityDefenceSimpleInfo();
		sBSectCityDefenceSimpleInfo.Id = _1.Id;
		sBSectCityDefenceSimpleInfo.Strategy = _1.Strategy;
		sBSectCityDefenceSimpleInfo.BattleAssistId = _1.BattleAssistId;
		foreach (ProSBSectDefenceCharSimpleInfo charSimpleInfo in _1.CharSimpleInfos)
		{
			sBSectCityDefenceSimpleInfo.CharSimpleInfos.Add(_0024RDB(charSimpleInfo));
		}
		foreach (ProSBSectDefenceOrganSimpleInfo organSimpleInfo in _1.OrganSimpleInfos)
		{
			sBSectCityDefenceSimpleInfo.OrganSimpleInfos.Add(_0024TDB(organSimpleInfo));
		}
		return sBSectCityDefenceSimpleInfo;
	}

	public static ProSBSectCityDefenceSimpleInfo _0024wDB(SBSectCityDefenceSimpleInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProSBSectCityDefenceSimpleInfo proSBSectCityDefenceSimpleInfo = new ProSBSectCityDefenceSimpleInfo();
		proSBSectCityDefenceSimpleInfo.Id = _1.Id;
		proSBSectCityDefenceSimpleInfo.Strategy = _1.Strategy;
		proSBSectCityDefenceSimpleInfo.BattleAssistId = _1.BattleAssistId;
		foreach (SBSectDefenceCharSimpleInfo charSimpleInfo in _1.CharSimpleInfos)
		{
			proSBSectCityDefenceSimpleInfo.CharSimpleInfos.Add(_0024sDB(charSimpleInfo));
		}
		foreach (SBSectDefenceOrganSimpleInfo organSimpleInfo in _1.OrganSimpleInfos)
		{
			proSBSectCityDefenceSimpleInfo.OrganSimpleInfos.Add(_0024uDB(organSimpleInfo));
		}
		return proSBSectCityDefenceSimpleInfo;
	}

	public static SBSectDefenceInfo _0024WDB(ProSBSectDefenceInfo _1)
	{
		SBSectDefenceInfo sBSectDefenceInfo = new SBSectDefenceInfo();
		if (_1.PlayerInfo != null)
		{
			sBSectDefenceInfo.PlayerInfo = _0024ODB(_1.PlayerInfo);
		}
		foreach (ProSBSectCityDefenceInfo cityDefenceInfo in _1.CityDefenceInfos)
		{
			SBSectCityDefenceInfo sBSectCityDefenceInfo = _0024UDB(cityDefenceInfo);
			sBSectDefenceInfo.CityDefenceInfos.Add(sBSectCityDefenceInfo.Id, sBSectCityDefenceInfo);
		}
		return sBSectDefenceInfo;
	}

	public static ProSBSectDefenceInfo _0024xDB(SBSectDefenceInfo _1)
	{
		ProSBSectDefenceInfo proSBSectDefenceInfo = new ProSBSectDefenceInfo();
		if (_1.PlayerInfo != null)
		{
			proSBSectDefenceInfo.PlayerInfo = _0024pDB(_1.PlayerInfo);
		}
		foreach (SBSectCityDefenceInfo value in _1.CityDefenceInfos.Values)
		{
			proSBSectDefenceInfo.CityDefenceInfos.Add(_0024vDB(value));
		}
		return proSBSectDefenceInfo;
	}

	public static SBSectCityChallengeInfo _0024XDB(ProSBSectCityChallengeInfo _1)
	{
		SBSectCityChallengeInfo sBSectCityChallengeInfo = new SBSectCityChallengeInfo();
		sBSectCityChallengeInfo.Id = _1.Id;
		sBSectCityChallengeInfo.Status = (SBSectCityChallengeStatus)_1.Status;
		sBSectCityChallengeInfo.Reputation = _1.Reputation;
		foreach (int gainAchievement in _1.GainAchievements)
		{
			sBSectCityChallengeInfo.GainAchievements.Add(gainAchievement);
		}
		return sBSectCityChallengeInfo;
	}

	public static ProSBSectCityChallengeInfo _0024yDB(SBSectCityChallengeInfo _1)
	{
		ProSBSectCityChallengeInfo proSBSectCityChallengeInfo = new ProSBSectCityChallengeInfo();
		proSBSectCityChallengeInfo.Id = _1.Id;
		proSBSectCityChallengeInfo.Status = (int)_1.Status;
		proSBSectCityChallengeInfo.Reputation = _1.Reputation;
		proSBSectCityChallengeInfo.GainAchievements.AddRange(_1.GainAchievements);
		return proSBSectCityChallengeInfo;
	}

	public static SBSectChallengeInfo _0024YDB(ProSBSectChallengeInfo _1)
	{
		SBSectChallengeInfo sBSectChallengeInfo = new SBSectChallengeInfo();
		sBSectChallengeInfo.InstanceId = _1.InstanceId;
		if (_1.DefenderInfo != null)
		{
			sBSectChallengeInfo.DefenderInfo = _0024WDB(_1.DefenderInfo);
		}
		if (_1.DefenderSummaryInfo != null)
		{
			sBSectChallengeInfo.DefenderSummaryInfo = _0024PDB(_1.DefenderSummaryInfo);
		}
		sBSectChallengeInfo.Status = (SBSectChallengeStatus)_1.Status;
		sBSectChallengeInfo.StatusTimeoutTime = new DateTime(_1.StatusTimeoutTime);
		sBSectChallengeInfo.MyForce = _1.MyForce;
		sBSectChallengeInfo.OtherForce = _1.OtherForce;
		sBSectChallengeInfo.FromRevengeId = _1.FromRevengeId;
		sBSectChallengeInfo.BattleTimes = _1.BattleTimes;
		sBSectChallengeInfo.GetTotalMorale = _1.GetTotalMorale;
		sBSectChallengeInfo.GetTotalReputation = _1.GetTotalReputation;
		foreach (int deadCharId in _1.DeadCharIds)
		{
			sBSectChallengeInfo.DeadCharIds.Add(deadCharId);
		}
		foreach (ProSBSectCityChallengeInfo cityChallengeInfo in _1.CityChallengeInfos)
		{
			SBSectCityChallengeInfo sBSectCityChallengeInfo = _0024XDB(cityChallengeInfo);
			sBSectChallengeInfo.CityChallengeInfos.Add(sBSectCityChallengeInfo.Id, sBSectCityChallengeInfo);
		}
		foreach (ProBagItemInfo rewardRecord in _1.RewardRecords)
		{
			sBSectChallengeInfo.RewardRecords.Add(_0024MVb(rewardRecord));
		}
		return sBSectChallengeInfo;
	}

	public static ProSBSectChallengeInfo _0024zDB(SBSectChallengeInfo _1)
	{
		ProSBSectChallengeInfo proSBSectChallengeInfo = new ProSBSectChallengeInfo();
		proSBSectChallengeInfo.InstanceId = _1.InstanceId;
		if (_1.DefenderInfo != null)
		{
			proSBSectChallengeInfo.DefenderInfo = _0024xDB(_1.DefenderInfo);
		}
		if (_1.DefenderSummaryInfo != null)
		{
			proSBSectChallengeInfo.DefenderSummaryInfo = _0024qDB(_1.DefenderSummaryInfo);
		}
		proSBSectChallengeInfo.Status = (int)_1.Status;
		proSBSectChallengeInfo.StatusTimeoutTime = _1.StatusTimeoutTime.Ticks;
		proSBSectChallengeInfo.MyForce = _1.MyForce;
		proSBSectChallengeInfo.OtherForce = _1.OtherForce;
		proSBSectChallengeInfo.FromRevengeId = _1.FromRevengeId;
		proSBSectChallengeInfo.BattleTimes = _1.BattleTimes;
		proSBSectChallengeInfo.GetTotalMorale = _1.GetTotalMorale;
		proSBSectChallengeInfo.GetTotalReputation = _1.GetTotalReputation;
		proSBSectChallengeInfo.DeadCharIds.AddRange(_1.DeadCharIds);
		foreach (SBSectCityChallengeInfo value in _1.CityChallengeInfos.Values)
		{
			proSBSectChallengeInfo.CityChallengeInfos.Add(_0024yDB(value));
		}
		foreach (BagItem rewardRecord in _1.RewardRecords)
		{
			proSBSectChallengeInfo.RewardRecords.Add(_0024nVb(rewardRecord));
		}
		return proSBSectChallengeInfo;
	}

	public static SBSectAttackCityBattleResult _0024ZDB(ProSBSectAttackCityBattleResult _1)
	{
		return new SBSectAttackCityBattleResult
		{
			IsWin = _1.IsWin,
			IsTimeout = _1.IsTimeout,
			AddMorale = _1.AddMorale,
			AddReputation = _1.AddReputation,
			GetReputation = _1.GetReputation,
			Rewards = _0024NVb(_1.Rewards)
		};
	}

	public static ProSBSectAttackCityBattleResult _0024aeB(SBSectAttackCityBattleResult _1)
	{
		ProSBSectAttackCityBattleResult proSBSectAttackCityBattleResult = new ProSBSectAttackCityBattleResult();
		proSBSectAttackCityBattleResult.IsWin = _1.IsWin;
		proSBSectAttackCityBattleResult.IsTimeout = _1.IsTimeout;
		proSBSectAttackCityBattleResult.AddMorale = _1.AddMorale;
		proSBSectAttackCityBattleResult.AddReputation = _1.AddReputation;
		proSBSectAttackCityBattleResult.GetReputation = _1.GetReputation;
		if (_1.Rewards != null)
		{
			proSBSectAttackCityBattleResult.Rewards.AddRange(_0024oVb(_1.Rewards));
		}
		return proSBSectAttackCityBattleResult;
	}

	public static SBSectOrganSurgeryInfo _0024AeB(ProSBSectOrganSurgeryInfo _1)
	{
		return new SBSectOrganSurgeryInfo
		{
			Id = _1.Id,
			State = (SBSectOrganSurgeryState)_1.State
		};
	}

	public static ProSBSectOrganSurgeryInfo _0024beB(SBSectOrganSurgeryInfo _1)
	{
		return new ProSBSectOrganSurgeryInfo
		{
			Id = _1.Id,
			State = (int)_1.State
		};
	}

	public static SBSectOrganInfo _0024BeB(ProSBSectOrganInfo _1)
	{
		return new SBSectOrganInfo
		{
			Id = _1.Id,
			Level = _1.Level
		};
	}

	public static ProSBSectOrganInfo _0024ceB(SBSectOrganInfo _1)
	{
		return new ProSBSectOrganInfo
		{
			Id = _1.Id,
			Level = _1.Level
		};
	}

	public static List<SBSectRankListUserSummaryInfo> _0024CeB(IEnumerable<ProSBSectRankListUserSummary> _1)
	{
		List<SBSectRankListUserSummaryInfo> list = new List<SBSectRankListUserSummaryInfo>();
		foreach (ProSBSectRankListUserSummary item2 in _1)
		{
			SBSectRankListUserSummaryInfo item = new SBSectRankListUserSummaryInfo
			{
				Force = item2.Force,
				UserSummary = _0024jZb(item2.UserSummary)
			};
			list.Add(item);
		}
		return list;
	}

	public static SBSectDefenceInfo4Export _0024deB(ProSBSectDefenceInfo4Export _1)
	{
		SBSectDefenceInfo4Export sBSectDefenceInfo4Export = new SBSectDefenceInfo4Export();
		sBSectDefenceInfo4Export.SeasonId = _1.SeasonId;
		sBSectDefenceInfo4Export.CityId = _1.CityId;
		sBSectDefenceInfo4Export.BattleAssistId = _1.BattleAssistId;
		sBSectDefenceInfo4Export.StrategyId = _1.StrategyId;
		foreach (ProSBSectDenfenseCharInfo4Export charExportInfo in _1.CharExportInfos)
		{
			SBSectDenfenseCharInfo4Export sBSectDenfenseCharInfo4Export = new SBSectDenfenseCharInfo4Export();
			sBSectDenfenseCharInfo4Export.CharId = charExportInfo.CharId;
			sBSectDenfenseCharInfo4Export.Level = charExportInfo.Level;
			sBSectDenfenseCharInfo4Export.Star = charExportInfo.Star;
			sBSectDenfenseCharInfo4Export.Position = _0024ewb(charExportInfo.Position);
			sBSectDenfenseCharInfo4Export.ActionValue = charExportInfo.ActionValue;
			sBSectDenfenseCharInfo4Export.TacticId = charExportInfo.TacticId;
			sBSectDefenceInfo4Export.CharExportInfos.Add(sBSectDenfenseCharInfo4Export);
		}
		foreach (ProSBSectDenfenseOrganInfo4Export organExportInfo in _1.OrganExportInfos)
		{
			SBSectDenfenseOrganInfo4Export sBSectDenfenseOrganInfo4Export = new SBSectDenfenseOrganInfo4Export();
			sBSectDenfenseOrganInfo4Export.Id = organExportInfo.Id;
			sBSectDenfenseOrganInfo4Export.Position = _0024ewb(organExportInfo.Position);
			sBSectDenfenseOrganInfo4Export.Level = organExportInfo.Level;
			sBSectDefenceInfo4Export.OrganExportInfos.Add(sBSectDenfenseOrganInfo4Export);
		}
		return sBSectDefenceInfo4Export;
	}

	public static ProSBSectDefenceInfo4Export _0024DeB(SBSectDefenceInfo4Export _1)
	{
		ProSBSectDefenceInfo4Export proSBSectDefenceInfo4Export = new ProSBSectDefenceInfo4Export();
		proSBSectDefenceInfo4Export.SeasonId = _1.SeasonId;
		proSBSectDefenceInfo4Export.CityId = _1.CityId;
		proSBSectDefenceInfo4Export.BattleAssistId = _1.BattleAssistId;
		proSBSectDefenceInfo4Export.StrategyId = _1.StrategyId;
		foreach (SBSectDenfenseCharInfo4Export charExportInfo in _1.CharExportInfos)
		{
			ProSBSectDenfenseCharInfo4Export proSBSectDenfenseCharInfo4Export = new ProSBSectDenfenseCharInfo4Export();
			proSBSectDenfenseCharInfo4Export.CharId = charExportInfo.CharId;
			proSBSectDenfenseCharInfo4Export.Level = charExportInfo.Level;
			proSBSectDenfenseCharInfo4Export.Star = charExportInfo.Star;
			proSBSectDenfenseCharInfo4Export.Position = _0024Ewb(charExportInfo.Position);
			proSBSectDenfenseCharInfo4Export.ActionValue = charExportInfo.ActionValue;
			proSBSectDenfenseCharInfo4Export.TacticId = charExportInfo.TacticId;
			proSBSectDefenceInfo4Export.CharExportInfos.Add(proSBSectDenfenseCharInfo4Export);
		}
		foreach (SBSectDenfenseOrganInfo4Export organExportInfo in _1.OrganExportInfos)
		{
			ProSBSectDenfenseOrganInfo4Export proSBSectDenfenseOrganInfo4Export = new ProSBSectDenfenseOrganInfo4Export();
			proSBSectDenfenseOrganInfo4Export.Id = organExportInfo.Id;
			proSBSectDenfenseOrganInfo4Export.Position = _0024Ewb(organExportInfo.Position);
			proSBSectDenfenseOrganInfo4Export.Level = organExportInfo.Level;
			proSBSectDefenceInfo4Export.OrganExportInfos.Add(proSBSectDenfenseOrganInfo4Export);
		}
		return proSBSectDefenceInfo4Export;
	}

	public static SBSectChallengeReportInfo _0024eeB(ProSBSectChallengeReportInfo _1)
	{
		SBSectChallengeReportInfo sBSectChallengeReportInfo = new SBSectChallengeReportInfo();
		sBSectChallengeReportInfo.Id = _1.InstanceId;
		sBSectChallengeReportInfo.ChallengeId = _1.ChallengeId;
		sBSectChallengeReportInfo.SeasonId = _1.SeasonId;
		sBSectChallengeReportInfo.AttackPlayer = _0024geB(_1.AttackPlayer);
		sBSectChallengeReportInfo.DefencePlayer = _0024geB(_1.DefencePlayer);
		sBSectChallengeReportInfo.IsRobot = _1.IsRobot;
		sBSectChallengeReportInfo.BeginTime = new DateTime(_1.BeginTime);
		sBSectChallengeReportInfo.EndTime = new DateTime(_1.EndTime);
		sBSectChallengeReportInfo.IsWin = _1.IsWin;
		sBSectChallengeReportInfo.ChangeForce = _1.ChangeForce;
		sBSectChallengeReportInfo.IsRevenged = _1.IsRevenged;
		sBSectChallengeReportInfo.FromRevengeId = _1.FromRevengeId;
		if (_1.CityReports.Count > 0)
		{
			sBSectChallengeReportInfo.CityReports = new List<SBSectChallengeReportCityInfo>();
			foreach (ProSBSectChallengeReportCityInfo cityReport in _1.CityReports)
			{
				sBSectChallengeReportInfo.CityReports.Add(_0024feB(cityReport));
			}
		}
		return sBSectChallengeReportInfo;
	}

	public static ProSBSectChallengeReportInfo _0024EeB(SBSectChallengeReportInfo _1)
	{
		ProSBSectChallengeReportInfo proSBSectChallengeReportInfo = new ProSBSectChallengeReportInfo();
		proSBSectChallengeReportInfo.InstanceId = _1.Id;
		proSBSectChallengeReportInfo.ChallengeId = _1.ChallengeId;
		proSBSectChallengeReportInfo.SeasonId = _1.SeasonId;
		proSBSectChallengeReportInfo.AttackPlayer = _0024GeB(_1.AttackPlayer);
		proSBSectChallengeReportInfo.DefencePlayer = _0024GeB(_1.DefencePlayer);
		proSBSectChallengeReportInfo.IsRobot = _1.IsRobot;
		proSBSectChallengeReportInfo.BeginTime = _1.BeginTime.Ticks;
		proSBSectChallengeReportInfo.EndTime = _1.EndTime.Ticks;
		proSBSectChallengeReportInfo.IsWin = _1.IsWin;
		proSBSectChallengeReportInfo.ChangeForce = _1.ChangeForce;
		proSBSectChallengeReportInfo.IsRevenged = _1.IsRevenged;
		proSBSectChallengeReportInfo.FromRevengeId = _1.FromRevengeId;
		if (_1.CityReports != null && _1.CityReports.Count > 0)
		{
			foreach (SBSectChallengeReportCityInfo cityReport in _1.CityReports)
			{
				proSBSectChallengeReportInfo.CityReports.Add(_0024FeB(cityReport));
			}
		}
		return proSBSectChallengeReportInfo;
	}

	public static SBSectChallengeReportCityInfo _0024feB(ProSBSectChallengeReportCityInfo _1)
	{
		return new SBSectChallengeReportCityInfo
		{
			CityId = _1.CityId,
			IsWin = _1.IsWin,
			BattleReportId = _1.BattleReportId
		};
	}

	public static ProSBSectChallengeReportCityInfo _0024FeB(SBSectChallengeReportCityInfo _1)
	{
		return new ProSBSectChallengeReportCityInfo
		{
			CityId = _1.CityId,
			IsWin = _1.IsWin,
			BattleReportId = _1.BattleReportId
		};
	}

	public static SBSectPlayerSimpleInfo _0024geB(ProSBSectPlayerSimpleInfo _1)
	{
		SBSectPlayerSimpleInfo sBSectPlayerSimpleInfo = new SBSectPlayerSimpleInfo();
		_0024MYb(_1.SimpeInfo, sBSectPlayerSimpleInfo);
		sBSectPlayerSimpleInfo.PlaqueStyleId = _1.PlaqueStyleId;
		return sBSectPlayerSimpleInfo;
	}

	public static ProSBSectPlayerSimpleInfo _0024GeB(SBSectPlayerSimpleInfo _1)
	{
		return new ProSBSectPlayerSimpleInfo
		{
			SimpeInfo = _0024nYb(_1),
			PlaqueStyleId = _1.PlaqueStyleId
		};
	}

	public static SBSectHuanShouCrystalTermInfo _0024heB(ProSBSectHuanShouCrystalTermInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new SBSectHuanShouCrystalTermInfo
		{
			SlotIdx = _1.SlotIdx,
			TermType = _1.TermType,
			Rarity = (SBSectHuanShouCrystalTermRarity)_1.Rarity,
			CachedValue = _1.CachedValue
		};
	}

	public static ProSBSectHuanShouCrystalTermInfo _0024HeB(SBSectHuanShouCrystalTermInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProSBSectHuanShouCrystalTermInfo
		{
			SlotIdx = _1.SlotIdx,
			TermType = _1.TermType,
			Rarity = (int)_1.Rarity,
			CachedValue = _1.CachedValue
		};
	}

	public static SBSectHuanShouCrystalPlanInfo _0024ieB(ProSBSectHuanShouCrystalPlanInfo _1)
	{
		SBSectHuanShouCrystalPlanInfo sBSectHuanShouCrystalPlanInfo = new SBSectHuanShouCrystalPlanInfo();
		sBSectHuanShouCrystalPlanInfo.PlanIdx = _1.PlanIdx;
		sBSectHuanShouCrystalPlanInfo.Name = _1.Name;
		sBSectHuanShouCrystalPlanInfo.PlateId = _1.CrystalPlateId;
		sBSectHuanShouCrystalPlanInfo.SlotCrystalIdList.AddRange(_1.SlotCrystalIds);
		return sBSectHuanShouCrystalPlanInfo;
	}

	public static ProSBSectHuanShouCrystalPlanInfo _0024IeB(SBSectHuanShouCrystalPlanInfo _1)
	{
		ProSBSectHuanShouCrystalPlanInfo proSBSectHuanShouCrystalPlanInfo = new ProSBSectHuanShouCrystalPlanInfo();
		proSBSectHuanShouCrystalPlanInfo.PlanIdx = _1.PlanIdx;
		proSBSectHuanShouCrystalPlanInfo.Name = _1.Name;
		proSBSectHuanShouCrystalPlanInfo.CrystalPlateId = _1.PlateId;
		proSBSectHuanShouCrystalPlanInfo.SlotCrystalIds.AddRange(_1.SlotCrystalIdList);
		return proSBSectHuanShouCrystalPlanInfo;
	}

	public static SBSectHuanShouCrystalInfo _0024jeB(ProSBSectHuanShouCrystalInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		SBSectHuanShouCrystalInfo sBSectHuanShouCrystalInfo = new SBSectHuanShouCrystalInfo();
		sBSectHuanShouCrystalInfo.CrystalId = _1.CrystalId;
		sBSectHuanShouCrystalInfo.TotalExp = _1.TotalExp;
		sBSectHuanShouCrystalInfo.IsReset = _1.IsReset;
		sBSectHuanShouCrystalInfo.EvolveTimes = _1.EvolveTimes;
		sBSectHuanShouCrystalInfo.OriginElement = (ActorSign)_1.OriginElem;
		foreach (ProSBSectHuanShouCrystalTermInfo term in _1.Terms)
		{
			SBSectHuanShouCrystalTermInfo item = _0024heB(term);
			sBSectHuanShouCrystalInfo.TermList.Add(item);
		}
		sBSectHuanShouCrystalInfo.ReforgeTerm = _0024heB(_1.ReforgeTerm);
		sBSectHuanShouCrystalInfo.RemovedTermTypes.AddRange(_1.RemovedTermTypes);
		return sBSectHuanShouCrystalInfo;
	}

	public static ProSBSectHuanShouCrystalInfo _0024JeB(SBSectHuanShouCrystalInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProSBSectHuanShouCrystalInfo proSBSectHuanShouCrystalInfo = new ProSBSectHuanShouCrystalInfo();
		proSBSectHuanShouCrystalInfo.CrystalId = _1.CrystalId;
		proSBSectHuanShouCrystalInfo.TotalExp = _1.TotalExp;
		proSBSectHuanShouCrystalInfo.IsReset = _1.IsReset;
		proSBSectHuanShouCrystalInfo.EvolveTimes = _1.EvolveTimes;
		proSBSectHuanShouCrystalInfo.OriginElem = (int)_1.OriginElement;
		foreach (SBSectHuanShouCrystalTermInfo term in _1.TermList)
		{
			ProSBSectHuanShouCrystalTermInfo proSBSectHuanShouCrystalTermInfo = _0024HeB(term);
			if (proSBSectHuanShouCrystalTermInfo != null)
			{
				proSBSectHuanShouCrystalInfo.Terms.Add(proSBSectHuanShouCrystalTermInfo);
			}
		}
		proSBSectHuanShouCrystalInfo.ReforgeTerm = _0024HeB(_1.ReforgeTerm);
		proSBSectHuanShouCrystalInfo.RemovedTermTypes.AddRange(_1.RemovedTermTypes);
		return proSBSectHuanShouCrystalInfo;
	}

	public static SBSectHuanShouPrefabInfo _0024keB(ProSBSectHuanShouPrefabInfo _1)
	{
		return new SBSectHuanShouPrefabInfo(_1.PrefabIdx)
		{
			PrefabName = _1.Name,
			HuanShouId = _1.HuanShouId,
			CrystalPlanIdx = _1.CrystalPlanIdx,
			IsSavedAsPrefab = _1.IsSavedAsPrefab
		};
	}

	public static ProSBSectHuanShouPrefabInfo _0024KeB(SBSectHuanShouPrefabInfo _1)
	{
		return new ProSBSectHuanShouPrefabInfo
		{
			PrefabIdx = _1.PrefabIdx,
			Name = _1.PrefabName,
			HuanShouId = _1.HuanShouId,
			CrystalPlanIdx = _1.CrystalPlanIdx,
			IsSavedAsPrefab = _1.IsSavedAsPrefab
		};
	}

	public static SBSectHuanShouSnapshotInfo _0024leB(ProSBSectHuanShouSnapshotInfo _1)
	{
		SBSectHuanShouSnapshotInfo sBSectHuanShouSnapshotInfo = new SBSectHuanShouSnapshotInfo();
		sBSectHuanShouSnapshotInfo.CrystalPlateId = _1.CrystalPlateId;
		sBSectHuanShouSnapshotInfo.HuanShouId = _1.HuanShouId;
		sBSectHuanShouSnapshotInfo.SavedSeason = _1.SavedSeason;
		foreach (ProSBSectHuanShouCrystalSlotInfo crystalSlotSnapshot in _1.CrystalSlotSnapshots)
		{
			SBSectHuanShouCrystalInfo value = _0024jeB(crystalSlotSnapshot.CrystalInfo);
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

	public static ProSBSectHuanShouSnapshotInfo _0024LeB(SBSectHuanShouSnapshotInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProSBSectHuanShouSnapshotInfo proSBSectHuanShouSnapshotInfo = new ProSBSectHuanShouSnapshotInfo();
		proSBSectHuanShouSnapshotInfo.CrystalPlateId = _1.CrystalPlateId;
		proSBSectHuanShouSnapshotInfo.HuanShouId = _1.HuanShouId;
		proSBSectHuanShouSnapshotInfo.SavedSeason = _1.SavedSeason;
		for (int i = 0; i < _1.CrystalSlotSnapshots.Count; i++)
		{
			ProSBSectHuanShouCrystalInfo crystalInfo = _0024JeB(_1.CrystalSlotSnapshots.get_Item(i));
			proSBSectHuanShouSnapshotInfo.CrystalSlotSnapshots.Add(new ProSBSectHuanShouCrystalSlotInfo
			{
				SlotIdx = i,
				CrystalInfo = crystalInfo
			});
		}
		return proSBSectHuanShouSnapshotInfo;
	}

	public static SBSectHuanShouSeasonInfo _0024meB(ProSBSectHuanShouSeasonInfo _1)
	{
		SBSectHuanShouSeasonInfo sBSectHuanShouSeasonInfo = new SBSectHuanShouSeasonInfo();
		if (_1.CrystalPlanList != null)
		{
			foreach (ProSBSectHuanShouCrystalPlanInfo crystalPlan in _1.CrystalPlanList)
			{
				if (crystalPlan != null)
				{
					sBSectHuanShouSeasonInfo.CrystalPlanInfoSlots.set_Item(crystalPlan.PlanIdx, _0024ieB(crystalPlan));
				}
			}
		}
		if (_1.HuanShouPrefabList != null)
		{
			for (int i = 0; i < _1.HuanShouPrefabList.Count; i++)
			{
				sBSectHuanShouSeasonInfo.HuanShouPrefabInfoSlots.set_Item(_1.HuanShouPrefabList.get_Item(i).PrefabIdx, _0024keB(_1.HuanShouPrefabList.get_Item(i)));
			}
		}
		if (_1.ResourcePointStartProduceTsInfos != null)
		{
			for (int j = 0; j < _1.ResourcePointStartProduceTsInfos.Count; j++)
			{
				sBSectHuanShouSeasonInfo.ResourcePointProduceStartTs.set_Item(_1.ResourcePointStartProduceTsInfos.get_Item(j).Key, new DateTime(_1.ResourcePointStartProduceTsInfos.get_Item(j).Value));
			}
		}
		sBSectHuanShouSeasonInfo.DailyPrayTime = _1.DailyPrayTime;
		sBSectHuanShouSeasonInfo.FormationPrefabIndex = _1.FormationPrefabIndex;
		return sBSectHuanShouSeasonInfo;
	}

	public static ProSBSectHuanShouSeasonInfo _0024MeB(SBSectHuanShouSeasonInfo _1)
	{
		ProSBSectHuanShouSeasonInfo proSBSectHuanShouSeasonInfo = new ProSBSectHuanShouSeasonInfo();
		if (_1.CrystalPlanInfoSlots != null)
		{
			foreach (KeyValuePair<int, SBSectHuanShouCrystalPlanInfo> crystalPlanInfoSlot in _1.CrystalPlanInfoSlots)
			{
				proSBSectHuanShouSeasonInfo.CrystalPlanList.Add(_0024IeB(crystalPlanInfoSlot.Value));
			}
		}
		if (_1.HuanShouPrefabInfoSlots != null)
		{
			foreach (KeyValuePair<int, SBSectHuanShouPrefabInfo> huanShouPrefabInfoSlot in _1.HuanShouPrefabInfoSlots)
			{
				proSBSectHuanShouSeasonInfo.HuanShouPrefabList.Add(_0024KeB(huanShouPrefabInfoSlot.Value));
			}
		}
		if (_1.ResourcePointProduceStartTs != null)
		{
			foreach (KeyValuePair<int, DateTime> resourcePointProduceStartT in _1.ResourcePointProduceStartTs)
			{
				proSBSectHuanShouSeasonInfo.ResourcePointStartProduceTsInfos.Add(new ProInt2LongPair
				{
					Key = resourcePointProduceStartT.Key,
					Value = resourcePointProduceStartT.Value.Ticks
				});
			}
		}
		proSBSectHuanShouSeasonInfo.DailyPrayTime = _1.DailyPrayTime;
		proSBSectHuanShouSeasonInfo.FormationPrefabIndex = _1.FormationPrefabIndex;
		return proSBSectHuanShouSeasonInfo;
	}

	public static SBSectHuanShouCommonInfo _0024neB(ProSBSectHuanShouCommonInfo _1)
	{
		SBSectHuanShouCommonInfo sBSectHuanShouCommonInfo = new SBSectHuanShouCommonInfo();
		if (_1.HuanShouSnapshotList != null)
		{
			foreach (ProSBSectHuanShouSnapshotInfo huanShouSnapshot in _1.HuanShouSnapshotList)
			{
				SBSectHuanShouSnapshotInfo value = _0024leB(huanShouSnapshot);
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
		if (_1.GainedFragRewardList != null)
		{
			sBSectHuanShouCommonInfo.GainedFragRewardList.AddRange(_1.GainedFragRewardList);
		}
		return sBSectHuanShouCommonInfo;
	}

	public static ProSBSectHuanShouCommonInfo _0024NeB(SBSectHuanShouCommonInfo _1)
	{
		ProSBSectHuanShouCommonInfo proSBSectHuanShouCommonInfo = new ProSBSectHuanShouCommonInfo();
		if (_1.SnapshotList != null)
		{
			for (int i = 0; i < _1.SnapshotList.Count; i++)
			{
				ProSBSectHuanShouSnapshotInfo proSBSectHuanShouSnapshotInfo = _0024LeB(_1.SnapshotList.get_Item(i));
				if (proSBSectHuanShouSnapshotInfo != null)
				{
					proSBSectHuanShouSnapshotInfo.SnapshotIdx = i;
					proSBSectHuanShouCommonInfo.HuanShouSnapshotList.Add(proSBSectHuanShouSnapshotInfo);
				}
			}
		}
		if (_1.GainedFragRewardList != null)
		{
			proSBSectHuanShouCommonInfo.GainedFragRewardList.AddRange(_1.GainedFragRewardList);
		}
		return proSBSectHuanShouCommonInfo;
	}

	public static SBSectHuanShouBattleInstanceInfo _0024oeB(ProSBSectHuanShouBattleInstanceInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		SBSectHuanShouBattleInstanceInfo sBSectHuanShouBattleInstanceInfo = new SBSectHuanShouBattleInstanceInfo
		{
			HuanShouId = _1.HuanShouId,
			Level = _1.Level
		};
		foreach (ProDictionary item in _1.PropertyInfo)
		{
			sBSectHuanShouBattleInstanceInfo.PropertyInfo.Add((PropertiesId)item.Key, new Fix64(item.Value));
		}
		foreach (ProDictionary item2 in _1.ElementInfo)
		{
			sBSectHuanShouBattleInstanceInfo.ElementInfo.Add((ActorSign)item2.Key, item2.Value);
		}
		sBSectHuanShouBattleInstanceInfo.CrystalTermBuffList.AddRange(_1.CrystalTermBuffList);
		sBSectHuanShouBattleInstanceInfo.CrystalPlateBuffList.AddRange(_1.CrystalPlateBuffList);
		return sBSectHuanShouBattleInstanceInfo;
	}

	public static ProSBSectHuanShouBattleInstanceInfo _0024OeB(SBSectHuanShouBattleInstanceInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProSBSectHuanShouBattleInstanceInfo proSBSectHuanShouBattleInstanceInfo = new ProSBSectHuanShouBattleInstanceInfo
		{
			HuanShouId = _1.HuanShouId,
			Level = _1.Level
		};
		foreach (KeyValuePair<PropertiesId, Fix64> item in _1.PropertyInfo)
		{
			proSBSectHuanShouBattleInstanceInfo.PropertyInfo.Add(new ProDictionary
			{
				Key = (int)item.Key,
				Value = (int)(long)item.Value
			});
		}
		foreach (KeyValuePair<ActorSign, int> item2 in _1.ElementInfo)
		{
			proSBSectHuanShouBattleInstanceInfo.ElementInfo.Add(new ProDictionary
			{
				Key = (int)item2.Key,
				Value = item2.Value
			});
		}
		proSBSectHuanShouBattleInstanceInfo.CrystalTermBuffList.AddRange(_1.CrystalTermBuffList);
		proSBSectHuanShouBattleInstanceInfo.CrystalPlateBuffList.AddRange(_1.CrystalPlateBuffList);
		return proSBSectHuanShouBattleInstanceInfo;
	}

	public static ProSimulationGameTuneTitleInfo _0024peB(SimulationGameTuneTitleInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProSimulationGameTuneTitleInfo proSimulationGameTuneTitleInfo = new ProSimulationGameTuneTitleInfo();
		proSimulationGameTuneTitleInfo.TuneTitleId = _1.TuneTitleId;
		if (_1.JoinActorIds != null)
		{
			foreach (int joinActorId in _1.JoinActorIds)
			{
				proSimulationGameTuneTitleInfo.JoinActorIds.Add(joinActorId);
			}
		}
		proSimulationGameTuneTitleInfo.PlayCount = _1.PlayCount;
		return proSimulationGameTuneTitleInfo;
	}

	public static SimulationGameTuneTitleInfo _0024PeB(ProSimulationGameTuneTitleInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		SimulationGameTuneTitleInfo simulationGameTuneTitleInfo = new SimulationGameTuneTitleInfo(_1.TuneTitleId);
		if (_1.JoinActorIds != null)
		{
			foreach (int joinActorId in _1.JoinActorIds)
			{
				simulationGameTuneTitleInfo.JoinActorIds.Add(joinActorId);
			}
		}
		simulationGameTuneTitleInfo.PlayCount = _1.PlayCount;
		return simulationGameTuneTitleInfo;
	}

	public static ProSimulationGameHallTechInfo _0024qeB(SimulationGameHallTechInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProSimulationGameHallTechInfo
		{
			TechId = _1.TechId,
			CurTech = _1.CurTech
		};
	}

	public static SimulationGameHallTechInfo _0024QeB(ProSimulationGameHallTechInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new SimulationGameHallTechInfo(_1.CurTech);
	}

	public static ProSimulationGameInfo _0024reB(SimulationGameInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProSimulationGameInfo proSimulationGameInfo = new ProSimulationGameInfo();
		proSimulationGameInfo.EntryId = _1.EntryId;
		if (_1.HallTechs != null)
		{
			foreach (KeyValuePair<int, SimulationGameHallTechInfo> hallTech in _1.HallTechs)
			{
				proSimulationGameInfo.HallTechs.Add(hallTech.Key, _0024qeB(hallTech.Value));
			}
		}
		if (_1.UnlockedTuneTitles != null)
		{
			foreach (KeyValuePair<int, SimulationGameTuneTitleInfo> unlockedTuneTitle in _1.UnlockedTuneTitles)
			{
				proSimulationGameInfo.UnlockedTuneTitles.Add(unlockedTuneTitle.Key, _0024peB(unlockedTuneTitle.Value));
			}
		}
		if (_1.UnlockedActorIds != null)
		{
			foreach (int unlockedActorId in _1.UnlockedActorIds)
			{
				proSimulationGameInfo.UnlockedActorIds.Add(unlockedActorId);
			}
		}
		if (_1.RecuritActorIds != null)
		{
			foreach (int recuritActorId in _1.RecuritActorIds)
			{
				proSimulationGameInfo.RecuritActorIds.Add(recuritActorId);
			}
		}
		if (_1.UnlockComments != null)
		{
			foreach (KeyValuePair<int, bool> unlockComment in _1.UnlockComments)
			{
				proSimulationGameInfo.UnlockComments.Add(unlockComment.Key, unlockComment.Value);
			}
		}
		proSimulationGameInfo.CurFameInfo = _1.CurFameInfo;
		proSimulationGameInfo.CurDay = _1.CurDay;
		proSimulationGameInfo.CurFamePoints = _1.CurFamePoints;
		proSimulationGameInfo.CurInComes = _1.CurInComes;
		return proSimulationGameInfo;
	}

	public static SimulationGameInfo _0024ReB(ProSimulationGameInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		SimulationGameInfo simulationGameInfo = new SimulationGameInfo(_1.EntryId);
		if (_1.HallTechs != null)
		{
			foreach (KeyValuePair<int, ProSimulationGameHallTechInfo> hallTech in _1.HallTechs)
			{
				simulationGameInfo.HallTechs.Add(hallTech.Key, _0024QeB(hallTech.Value));
			}
		}
		if (_1.UnlockedTuneTitles != null)
		{
			foreach (KeyValuePair<int, ProSimulationGameTuneTitleInfo> unlockedTuneTitle in _1.UnlockedTuneTitles)
			{
				simulationGameInfo.UnlockedTuneTitles.Add(unlockedTuneTitle.Key, _0024PeB(unlockedTuneTitle.Value));
			}
		}
		if (_1.UnlockedActorIds != null)
		{
			foreach (int unlockedActorId in _1.UnlockedActorIds)
			{
				simulationGameInfo.UnlockedActorIds.Add(unlockedActorId);
			}
		}
		if (_1.RecuritActorIds != null)
		{
			foreach (int recuritActorId in _1.RecuritActorIds)
			{
				simulationGameInfo.RecuritActorIds.Add(recuritActorId);
			}
		}
		if (_1.UnlockComments != null)
		{
			foreach (KeyValuePair<int, bool> unlockComment in _1.UnlockComments)
			{
				simulationGameInfo.UnlockComments.Add(unlockComment.Key, unlockComment.Value);
			}
		}
		simulationGameInfo.CurFameInfo = _1.CurFameInfo;
		simulationGameInfo.CurDay = _1.CurDay;
		simulationGameInfo.CurFamePoints = _1.CurFamePoints;
		simulationGameInfo.CurInComes = _1.CurInComes;
		return simulationGameInfo;
	}

	public static ProSimulationGameOperateInfo _0024seB(SimulationGameOperateInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProSimulationGameOperateInfo proSimulationGameOperateInfo = new ProSimulationGameOperateInfo();
		proSimulationGameOperateInfo.CurDays = _1.CurDays;
		proSimulationGameOperateInfo.ToFameInfo = _1.ToFameInfo;
		proSimulationGameOperateInfo.IncFamePoints = _1.IncFamePoints;
		proSimulationGameOperateInfo.InComeFromFame = _1.InComeFromFame;
		if (_1.GiftInComes != null)
		{
			foreach (int giftInCome in _1.GiftInComes)
			{
				proSimulationGameOperateInfo.GiftInComes.Add(giftInCome);
			}
		}
		if (_1.NewUnlockActorIds != null)
		{
			foreach (int newUnlockActorId in _1.NewUnlockActorIds)
			{
				proSimulationGameOperateInfo.NewUnlockActorIds.Add(newUnlockActorId);
			}
		}
		if (_1.NewTuneTitles != null)
		{
			foreach (KeyValuePair<int, SimulationGameTuneTitleInfo> newTuneTitle in _1.NewTuneTitles)
			{
				proSimulationGameOperateInfo.NewTuneTitles.Add(newTuneTitle.Key, _0024peB(newTuneTitle.Value));
			}
		}
		if (_1.NewUnlockCommentIds != null)
		{
			foreach (int newUnlockCommentId in _1.NewUnlockCommentIds)
			{
				proSimulationGameOperateInfo.NewUnlockCommentIds.Add(newUnlockCommentId);
			}
		}
		if (_1.PlayedTuneTitleIds != null)
		{
			foreach (int playedTuneTitleId in _1.PlayedTuneTitleIds)
			{
				proSimulationGameOperateInfo.PlayedTuneTitleIds.Add(playedTuneTitleId);
			}
		}
		return proSimulationGameOperateInfo;
	}

	public static SimulationGameOperateInfo _0024SeB(ProSimulationGameOperateInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		SimulationGameOperateInfo simulationGameOperateInfo = new SimulationGameOperateInfo();
		simulationGameOperateInfo.CurDays = _1.CurDays;
		simulationGameOperateInfo.ToFameInfo = _1.ToFameInfo;
		simulationGameOperateInfo.IncFamePoints = _1.IncFamePoints;
		simulationGameOperateInfo.InComeFromFame = _1.InComeFromFame;
		if (_1.GiftInComes != null)
		{
			foreach (int giftInCome in _1.GiftInComes)
			{
				simulationGameOperateInfo.GiftInComes.Add(giftInCome);
			}
		}
		if (_1.NewUnlockActorIds != null)
		{
			foreach (int newUnlockActorId in _1.NewUnlockActorIds)
			{
				simulationGameOperateInfo.NewUnlockActorIds.Add(newUnlockActorId);
			}
		}
		if (_1.NewTuneTitles != null)
		{
			foreach (KeyValuePair<int, ProSimulationGameTuneTitleInfo> newTuneTitle in _1.NewTuneTitles)
			{
				simulationGameOperateInfo.NewTuneTitles.Add(newTuneTitle.Key, _0024PeB(newTuneTitle.Value));
			}
		}
		if (_1.NewUnlockCommentIds != null)
		{
			foreach (int newUnlockCommentId in _1.NewUnlockCommentIds)
			{
				simulationGameOperateInfo.NewUnlockCommentIds.Add(newUnlockCommentId);
			}
		}
		if (_1.PlayedTuneTitleIds != null)
		{
			foreach (int playedTuneTitleId in _1.PlayedTuneTitleIds)
			{
				simulationGameOperateInfo.PlayedTuneTitleIds.Add(playedTuneTitleId);
			}
		}
		return simulationGameOperateInfo;
	}

	public static ProSixXuanXuEntryInfo _0024teB(SixXuanXuEntryInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProSixXuanXuEntryInfo proSixXuanXuEntryInfo = new ProSixXuanXuEntryInfo();
		proSixXuanXuEntryInfo.EntryId = _1.EntryId;
		proSixXuanXuEntryInfo.CompletedLevelIds.AddRange(_1.CompletedLevelIds);
		proSixXuanXuEntryInfo.UnlockedTalismanIds.AddRange(_1.UnlockedTalismanIds);
		proSixXuanXuEntryInfo.EquippedTalismanIds.AddRange(_1.EquippedTalismanIds);
		proSixXuanXuEntryInfo.ClaimedDamageRewardStageIds.AddRange(_1.ClaimedDamageRewardStageIds);
		proSixXuanXuEntryInfo.LastRankScore = _1.LastRankScore;
		foreach (SixXuanXuLevelRecordInfo value in _1.LevelRecords.Values)
		{
			proSixXuanXuEntryInfo.LevelRecords.Add(_0024veB(value));
		}
		return proSixXuanXuEntryInfo;
	}

	public static SixXuanXuEntryInfo _0024TeB(ProSixXuanXuEntryInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		SixXuanXuEntryInfo sixXuanXuEntryInfo = new SixXuanXuEntryInfo();
		sixXuanXuEntryInfo.EntryId = _1.EntryId;
		sixXuanXuEntryInfo.LastRankScore = _1.LastRankScore;
		foreach (int completedLevelId in _1.CompletedLevelIds)
		{
			sixXuanXuEntryInfo.CompletedLevelIds.Add(completedLevelId);
		}
		foreach (int unlockedTalismanId in _1.UnlockedTalismanIds)
		{
			sixXuanXuEntryInfo.UnlockedTalismanIds.Add(unlockedTalismanId);
		}
		foreach (int equippedTalismanId in _1.EquippedTalismanIds)
		{
			sixXuanXuEntryInfo.EquippedTalismanIds.Add(equippedTalismanId);
		}
		foreach (int claimedDamageRewardStageId in _1.ClaimedDamageRewardStageIds)
		{
			sixXuanXuEntryInfo.ClaimedDamageRewardStageIds.Add(claimedDamageRewardStageId);
		}
		foreach (ProSixXuanXuLevelRecordInfo levelRecord in _1.LevelRecords)
		{
			SixXuanXuLevelRecordInfo sixXuanXuLevelRecordInfo = _0024VeB(levelRecord);
			if (sixXuanXuLevelRecordInfo != null)
			{
				sixXuanXuEntryInfo.LevelRecords.set_Item(sixXuanXuLevelRecordInfo.LevelId, sixXuanXuLevelRecordInfo);
			}
		}
		return sixXuanXuEntryInfo;
	}

	public static ProSixXuanXuChallengeRecordInfo _0024ueB(SixXuanXuChallengeRecordInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProSixXuanXuChallengeRecordInfo proSixXuanXuChallengeRecordInfo = new ProSixXuanXuChallengeRecordInfo();
		proSixXuanXuChallengeRecordInfo.Damage = _1.Damage;
		foreach (CharSimpleInfo charInfo in _1.CharInfos)
		{
			proSixXuanXuChallengeRecordInfo.CharInfos.Add(_0024IXb(charInfo));
		}
		proSixXuanXuChallengeRecordInfo.EquippedTalismanIds.AddRange(_1.EquippedTalismanIds);
		return proSixXuanXuChallengeRecordInfo;
	}

	public static SixXuanXuChallengeRecordInfo _0024UeB(ProSixXuanXuChallengeRecordInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		SixXuanXuChallengeRecordInfo sixXuanXuChallengeRecordInfo = new SixXuanXuChallengeRecordInfo();
		sixXuanXuChallengeRecordInfo.Damage = _1.Damage;
		foreach (ProCharSimpleInfo charInfo in _1.CharInfos)
		{
			sixXuanXuChallengeRecordInfo.CharInfos.Add(_0024iXb(charInfo));
		}
		foreach (int equippedTalismanId in _1.EquippedTalismanIds)
		{
			sixXuanXuChallengeRecordInfo.EquippedTalismanIds.Add(equippedTalismanId);
		}
		return sixXuanXuChallengeRecordInfo;
	}

	public static ProSixXuanXuLevelRecordInfo _0024veB(SixXuanXuLevelRecordInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProSixXuanXuLevelRecordInfo
		{
			LevelId = _1.LevelId,
			Completed = _1.Completed,
			ChallengeRecord = _0024ueB(_1.ChallengeRecord)
		};
	}

	public static SixXuanXuLevelRecordInfo _0024VeB(ProSixXuanXuLevelRecordInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new SixXuanXuLevelRecordInfo
		{
			LevelId = _1.LevelId,
			Completed = _1.Completed,
			ChallengeRecord = _0024UeB(_1.ChallengeRecord)
		};
	}

	public static ProSixXuanXuRankDetailInfo _0024weB(SixXuanXuRankDetailInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProSixXuanXuRankDetailInfo proSixXuanXuRankDetailInfo = new ProSixXuanXuRankDetailInfo();
		proSixXuanXuRankDetailInfo.EntryId = _1.EntryId;
		proSixXuanXuRankDetailInfo.UserId = _1.UserId;
		proSixXuanXuRankDetailInfo.TotalDamage = _1.TotalDamage;
		foreach (KeyValuePair<int, SixXuanXuChallengeRecordInfo> challengeRecord in _1.ChallengeRecords)
		{
			proSixXuanXuRankDetailInfo.ChallengeRecords.Add(new ProSixXuanXuChallengeRecordItem
			{
				LevelId = challengeRecord.Key,
				Record = _0024ueB(challengeRecord.Value)
			});
		}
		return proSixXuanXuRankDetailInfo;
	}

	public static SixXuanXuRankDetailInfo _0024WeB(ProSixXuanXuRankDetailInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		SixXuanXuRankDetailInfo sixXuanXuRankDetailInfo = new SixXuanXuRankDetailInfo();
		sixXuanXuRankDetailInfo.EntryId = _1.EntryId;
		sixXuanXuRankDetailInfo.UserId = _1.UserId;
		sixXuanXuRankDetailInfo.TotalDamage = _1.TotalDamage;
		foreach (ProSixXuanXuChallengeRecordItem challengeRecord in _1.ChallengeRecords)
		{
			if (challengeRecord != null)
			{
				sixXuanXuRankDetailInfo.ChallengeRecords.set_Item(challengeRecord.LevelId, _0024UeB(challengeRecord.Record));
			}
		}
		return sixXuanXuRankDetailInfo;
	}

	public static SixXuanXuBattleFinishResult _0024xeB(SixXuanXuBattleFinishAck _1)
	{
		if (_1 == null)
		{
			return null;
		}
		SixXuanXuBattleFinishResult sixXuanXuBattleFinishResult = new SixXuanXuBattleFinishResult();
		sixXuanXuBattleFinishResult.ErrCode = _1.Result;
		sixXuanXuBattleFinishResult.EntryId = _1.EntryId;
		sixXuanXuBattleFinishResult.LevelId = _1.LevelId;
		sixXuanXuBattleFinishResult.IsFirstComplete = _1.IsFirstComplete;
		sixXuanXuBattleFinishResult.IsRecordUpdated = _1.IsRecordUpdated;
		sixXuanXuBattleFinishResult.RankScore = _1.RankScore;
		sixXuanXuBattleFinishResult.Rewards.AddRange(_0024NVb(_1.Rewards));
		sixXuanXuBattleFinishResult.UnlockedTalismanIds.AddRange(_1.UnlockedTalismanIds);
		sixXuanXuBattleFinishResult.ClaimedDamageRewardStageIds.AddRange(_1.ClaimedDamageRewardStageIds);
		sixXuanXuBattleFinishResult.UpdatedLevelRecord = _0024VeB(_1.LevelRecord);
		return sixXuanXuBattleFinishResult;
	}

	public static SouShenSelectCardInfo _0024XeB(ProSouShenSelectCardInfo _1)
	{
		SouShenSelectCardInfo souShenSelectCardInfo = new SouShenSelectCardInfo();
		foreach (ProSouShenCardPoolInfo cardPool in _1.CardPools)
		{
			SouShenCardPoolInfo souShenCardPoolInfo = _0024YeB(cardPool);
			souShenSelectCardInfo.CardPools.set_Item(souShenCardPoolInfo.Id, souShenCardPoolInfo);
		}
		foreach (ProDictionary item in _1.ContinuousSelectTimesWithoutRare)
		{
			souShenSelectCardInfo.ContinuousSelectTimesWithoutRare.set_Item((SouShenSelectCardPoolType)item.Key, item.Value);
		}
		return souShenSelectCardInfo;
	}

	public static ProSouShenSelectCardInfo _0024yeB(SouShenSelectCardInfo _1)
	{
		ProSouShenSelectCardInfo proSouShenSelectCardInfo = new ProSouShenSelectCardInfo();
		foreach (KeyValuePair<int, SouShenCardPoolInfo> cardPool in _1.CardPools)
		{
			ProSouShenCardPoolInfo item = _0024zeB(cardPool.Value);
			proSouShenSelectCardInfo.CardPools.Add(item);
		}
		foreach (KeyValuePair<SouShenSelectCardPoolType, int> item2 in _1.ContinuousSelectTimesWithoutRare)
		{
			ProDictionary proDictionary = new ProDictionary();
			proDictionary.Key = (int)item2.Key;
			proDictionary.Value = item2.Value;
			proSouShenSelectCardInfo.ContinuousSelectTimesWithoutRare.Add(proDictionary);
		}
		return proSouShenSelectCardInfo;
	}

	public static SouShenCardPoolInfo _0024YeB(ProSouShenCardPoolInfo _1)
	{
		return new SouShenCardPoolInfo(_1.PoolId)
		{
			SelectedTimes = _1.SelectedTimes,
			IsRareSelected = _1.IsRareSelected,
			LastSelectTime = new DateTime(_1.LastSelectTime)
		};
	}

	public static ProSouShenCardPoolInfo _0024zeB(SouShenCardPoolInfo _1)
	{
		return new ProSouShenCardPoolInfo
		{
			PoolId = _1.Id,
			SelectedTimes = _1.SelectedTimes,
			IsRareSelected = _1.IsRareSelected,
			LastSelectTime = _1.LastSelectTime.Ticks
		};
	}

	public static SouShenActiveTaskInfo _0024ZeB(ProSouShenActiveTaskInfo _1)
	{
		return new SouShenActiveTaskInfo
		{
			GetActiveTaskTime = new DateTime(_1.GetActiveTaskTime),
			ActiveNumWhenGetReward = _1.ActiveNumWhenGetReward
		};
	}

	public static ProSouShenActiveTaskInfo _0024aEB(SouShenActiveTaskInfo _1)
	{
		return new ProSouShenActiveTaskInfo
		{
			GetActiveTaskTime = _1.GetActiveTaskTime.Ticks,
			ActiveNumWhenGetReward = _1.ActiveNumWhenGetReward
		};
	}

	public static SouShenGuildHallInfo _0024AEB(ProSouShenGuildHallInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		SouShenGuildHallInfo souShenGuildHallInfo = new SouShenGuildHallInfo();
		souShenGuildHallInfo.ResourceInited = _1.ResourceInited;
		if (_1.DLCTime > 0)
		{
			souShenGuildHallInfo.DLCTime = new SouShenTimeInfo(_1.DLCTime);
		}
		foreach (ProDictionary monsterCardId in _1.MonsterCardIds)
		{
			souShenGuildHallInfo.MonsterCardIds.set_Item(monsterCardId.Key, monsterCardId.Value);
		}
		foreach (ProDictionary spellCardId in _1.SpellCardIds)
		{
			souShenGuildHallInfo.SpellCardIds.set_Item(spellCardId.Key, spellCardId.Value);
		}
		foreach (ProSouShenCardGroupInfo cardGroup in _1.CardGroups)
		{
			SouShenCardGroupInfo souShenCardGroupInfo = _0024BEB(cardGroup);
			souShenGuildHallInfo.CardGroups.set_Item(souShenCardGroupInfo.GroupId, souShenCardGroupInfo);
		}
		foreach (ProSouShenGuildHallMonsterRefinerInfo onlinedMonsterRefiner in _1.OnlinedMonsterRefiners)
		{
			SouShenGuildHallMonsterRefinerInfo souShenGuildHallMonsterRefinerInfo = _0024EEB(onlinedMonsterRefiner);
			souShenGuildHallInfo.OnlinedMonsterRefiners.set_Item(souShenGuildHallMonsterRefinerInfo.ID, souShenGuildHallMonsterRefinerInfo);
		}
		foreach (ProSouShenGuildHallMonsterRefinerInfo canOnlinedMonsterRefiner in _1.CanOnlinedMonsterRefiners)
		{
			SouShenGuildHallMonsterRefinerInfo souShenGuildHallMonsterRefinerInfo2 = _0024EEB(canOnlinedMonsterRefiner);
			souShenGuildHallInfo.WaitOnlinedMonsterRefiners.set_Item(souShenGuildHallMonsterRefinerInfo2.ID, souShenGuildHallMonsterRefinerInfo2);
		}
		souShenGuildHallInfo.GuildHallMonsterRefinerLastFresh = new DateTime(_1.GuildHallMonsterRefinerLastFresh);
		foreach (ProSouShenBossChallengeInfo bossChallenge in _1.BossChallenges)
		{
			SouShenBossChallengeInfo souShenBossChallengeInfo = _0024FEB(bossChallenge);
			souShenGuildHallInfo.BossChallenges.set_Item(souShenBossChallengeInfo.Id, souShenBossChallengeInfo);
		}
		foreach (ProSouShenMissionNPCInfo missionNPC in _1.MissionNPCs)
		{
			SouShenMissionNPCInfo souShenMissionNPCInfo = _0024GEB(missionNPC);
			souShenGuildHallInfo.MissionNPCs.set_Item(souShenMissionNPCInfo.ID, souShenMissionNPCInfo);
		}
		souShenGuildHallInfo.BattleSelectCardGroupId = _1.BattleSelectCardGroupId;
		if (_1.PVPInfo != null)
		{
			souShenGuildHallInfo.PVPInfo.WeekFirstWinState = _1.PVPInfo.WeekFirstWinState;
			souShenGuildHallInfo.PVPInfo.WeekFirstWinDate = new DateTime(_1.PVPInfo.WeekFirstWinDate);
			foreach (ProSouShenPVPBattleReportInfo battleReport in _1.PVPInfo.BattleReports)
			{
				SouShenPVPBattleReportInfo item = _0024OEB(battleReport);
				souShenGuildHallInfo.PVPInfo.BattleReports.Add(item);
			}
		}
		return souShenGuildHallInfo;
	}

	public static ProSouShenGuildHallInfo _0024bEB(SouShenGuildHallInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProSouShenGuildHallInfo proSouShenGuildHallInfo = new ProSouShenGuildHallInfo();
		proSouShenGuildHallInfo.ResourceInited = _1.ResourceInited;
		if (_1.DLCTime != null)
		{
			proSouShenGuildHallInfo.DLCTime = _1.DLCTime._0024ylb();
		}
		foreach (KeyValuePair<int, int> monsterCardId in _1.MonsterCardIds)
		{
			ProDictionary item = new ProDictionary
			{
				Key = monsterCardId.Key,
				Value = monsterCardId.Value
			};
			proSouShenGuildHallInfo.MonsterCardIds.Add(item);
		}
		foreach (KeyValuePair<int, int> spellCardId in _1.SpellCardIds)
		{
			ProDictionary item2 = new ProDictionary
			{
				Key = spellCardId.Key,
				Value = spellCardId.Value
			};
			proSouShenGuildHallInfo.SpellCardIds.Add(item2);
		}
		foreach (KeyValuePair<int, SouShenCardGroupInfo> cardGroup in _1.CardGroups)
		{
			ProSouShenCardGroupInfo item3 = _0024cEB(cardGroup.Value);
			proSouShenGuildHallInfo.CardGroups.Add(item3);
		}
		foreach (KeyValuePair<int, SouShenGuildHallMonsterRefinerInfo> onlinedMonsterRefiner in _1.OnlinedMonsterRefiners)
		{
			ProSouShenGuildHallMonsterRefinerInfo item4 = _0024fEB(onlinedMonsterRefiner.Value);
			proSouShenGuildHallInfo.OnlinedMonsterRefiners.Add(item4);
		}
		foreach (KeyValuePair<int, SouShenGuildHallMonsterRefinerInfo> waitOnlinedMonsterRefiner in _1.WaitOnlinedMonsterRefiners)
		{
			ProSouShenGuildHallMonsterRefinerInfo item5 = _0024fEB(waitOnlinedMonsterRefiner.Value);
			proSouShenGuildHallInfo.CanOnlinedMonsterRefiners.Add(item5);
		}
		proSouShenGuildHallInfo.GuildHallMonsterRefinerLastFresh = _1.GuildHallMonsterRefinerLastFresh.Ticks;
		foreach (KeyValuePair<int, SouShenBossChallengeInfo> bossChallenge in _1.BossChallenges)
		{
			ProSouShenBossChallengeInfo item6 = _0024gEB(bossChallenge.Value);
			proSouShenGuildHallInfo.BossChallenges.Add(item6);
		}
		foreach (KeyValuePair<int, SouShenMissionNPCInfo> missionNPC in _1.MissionNPCs)
		{
			ProSouShenMissionNPCInfo item7 = _0024hEB(missionNPC.Value);
			proSouShenGuildHallInfo.MissionNPCs.Add(item7);
		}
		proSouShenGuildHallInfo.BattleSelectCardGroupId = _1.BattleSelectCardGroupId;
		if (_1.PVPInfo != null)
		{
			if (proSouShenGuildHallInfo.PVPInfo == null)
			{
				proSouShenGuildHallInfo.PVPInfo = new ProSouShenPVPInfo();
			}
			proSouShenGuildHallInfo.PVPInfo.WeekFirstWinState = _1.PVPInfo.WeekFirstWinState;
			proSouShenGuildHallInfo.PVPInfo.WeekFirstWinDate = _1.PVPInfo.WeekFirstWinDate.Ticks;
			foreach (SouShenPVPBattleReportInfo battleReport in _1.PVPInfo.BattleReports)
			{
				ProSouShenPVPBattleReportInfo item8 = _0024pEB(battleReport);
				proSouShenGuildHallInfo.PVPInfo.BattleReports.Add(item8);
			}
		}
		return proSouShenGuildHallInfo;
	}

	public static SouShenCardGroupInfo _0024BEB(ProSouShenCardGroupInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = new SouShenCardGroupInfo();
		souShenCardGroupInfo.GroupId = _1.GroupId;
		souShenCardGroupInfo.GroupName = _1.GroupName;
		souShenCardGroupInfo.SortId = _1.SortId;
		souShenCardGroupInfo.MonsterRefinerId = _1.MonsterRefinerId;
		souShenCardGroupInfo.ReplaceMonsterRefinerId = _1.ReplaceMonsterRefinerId;
		souShenCardGroupInfo.MonsterRefinerSkinId = _1.MonsterRefinerSkinId;
		souShenCardGroupInfo.MonsterRefinerSkillIds.AddRange(_1.MonsterRefinerSkillIds);
		souShenCardGroupInfo.IsFixedCardSequence = _1.IsFixedCardSequence;
		foreach (ProSouShenCardGroupCharacterInfo characterCard in _1.CharacterCards)
		{
			SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = _0024CEB(characterCard);
			souShenCardGroupInfo.CharacterCards.set_Item(souShenCardGroupCharacterInfo.Id, souShenCardGroupCharacterInfo);
		}
		foreach (ProDictionary monsterCardId in _1.MonsterCardIds)
		{
			souShenCardGroupInfo.MonsterCardIds.set_Item(monsterCardId.Key, monsterCardId.Value);
		}
		foreach (ProDictionary spellCardId in _1.SpellCardIds)
		{
			souShenCardGroupInfo.SpellCardIds.set_Item(spellCardId.Key, spellCardId.Value);
		}
		return souShenCardGroupInfo;
	}

	public static ProSouShenCardGroupInfo _0024cEB(SouShenCardGroupInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProSouShenCardGroupInfo proSouShenCardGroupInfo = new ProSouShenCardGroupInfo();
		proSouShenCardGroupInfo.GroupId = _1.GroupId;
		proSouShenCardGroupInfo.GroupName = _1.GroupName;
		proSouShenCardGroupInfo.SortId = _1.SortId;
		proSouShenCardGroupInfo.MonsterRefinerId = _1.MonsterRefinerId;
		proSouShenCardGroupInfo.ReplaceMonsterRefinerId = _1.ReplaceMonsterRefinerId;
		proSouShenCardGroupInfo.MonsterRefinerSkillIds.AddRange(_1.MonsterRefinerSkillIds);
		proSouShenCardGroupInfo.MonsterRefinerSkinId = _1.MonsterRefinerSkinId;
		proSouShenCardGroupInfo.IsFixedCardSequence = _1.IsFixedCardSequence;
		foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in _1.CharacterCards)
		{
			ProSouShenCardGroupCharacterInfo item = _0024dEB(characterCard.Value);
			proSouShenCardGroupInfo.CharacterCards.Add(item);
		}
		foreach (KeyValuePair<int, int> monsterCardId in _1.MonsterCardIds)
		{
			ProDictionary item2 = new ProDictionary
			{
				Key = monsterCardId.Key,
				Value = monsterCardId.Value
			};
			proSouShenCardGroupInfo.MonsterCardIds.Add(item2);
		}
		foreach (KeyValuePair<int, int> spellCardId in _1.SpellCardIds)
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

	public static SouShenCardGroupCharacterInfo _0024CEB(ProSouShenCardGroupCharacterInfo _1)
	{
		SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = new SouShenCardGroupCharacterInfo();
		souShenCardGroupCharacterInfo.Id = _1.Id;
		souShenCardGroupCharacterInfo.ActiveSkillIds.AddRange(_1.ActiveSkillIds);
		souShenCardGroupCharacterInfo.PassiveSkillIds.AddRange(_1.PassiveSkillIds);
		souShenCardGroupCharacterInfo.SkinId = _1.SkinId;
		return souShenCardGroupCharacterInfo;
	}

	public static ProSouShenCardGroupCharacterInfo _0024dEB(SouShenCardGroupCharacterInfo _1)
	{
		ProSouShenCardGroupCharacterInfo proSouShenCardGroupCharacterInfo = new ProSouShenCardGroupCharacterInfo();
		proSouShenCardGroupCharacterInfo.Id = _1.Id;
		proSouShenCardGroupCharacterInfo.ActiveSkillIds.AddRange(_1.ActiveSkillIds);
		proSouShenCardGroupCharacterInfo.PassiveSkillIds.AddRange(_1.PassiveSkillIds);
		proSouShenCardGroupCharacterInfo.SkinId = _1.SkinId;
		return proSouShenCardGroupCharacterInfo;
	}

	public static SouShenCardGroupExportInfo _0024DEB(ProSouShenCardGroupExportInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		SouShenCardGroupExportInfo souShenCardGroupExportInfo = new SouShenCardGroupExportInfo();
		souShenCardGroupExportInfo.MonsterRefinerId = _1.MonsterRefinerId;
		souShenCardGroupExportInfo.MonsterRefinerSkillIds.AddRange(_1.MonsterRefinerSkillIds);
		foreach (ProSouShenCardGroupCharacterInfo characterCard in _1.CharacterCards)
		{
			SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = _0024CEB(characterCard);
			souShenCardGroupExportInfo.CharacterCards.set_Item(souShenCardGroupCharacterInfo.Id, souShenCardGroupCharacterInfo);
		}
		foreach (ProDictionary monsterCardId in _1.MonsterCardIds)
		{
			souShenCardGroupExportInfo.MonsterCardIds.set_Item(monsterCardId.Key, monsterCardId.Value);
		}
		foreach (ProDictionary spellCardId in _1.SpellCardIds)
		{
			souShenCardGroupExportInfo.SpellCardIds.set_Item(spellCardId.Key, spellCardId.Value);
		}
		return souShenCardGroupExportInfo;
	}

	public static ProSouShenCardGroupExportInfo _0024eEB(SouShenCardGroupExportInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProSouShenCardGroupExportInfo proSouShenCardGroupExportInfo = new ProSouShenCardGroupExportInfo();
		proSouShenCardGroupExportInfo.MonsterRefinerId = _1.MonsterRefinerId;
		proSouShenCardGroupExportInfo.MonsterRefinerSkillIds.AddRange(_1.MonsterRefinerSkillIds);
		foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in _1.CharacterCards)
		{
			ProSouShenCardGroupCharacterInfo item = _0024dEB(characterCard.Value);
			proSouShenCardGroupExportInfo.CharacterCards.Add(item);
		}
		foreach (KeyValuePair<int, int> monsterCardId in _1.MonsterCardIds)
		{
			ProDictionary item2 = new ProDictionary
			{
				Key = monsterCardId.Key,
				Value = monsterCardId.Value
			};
			proSouShenCardGroupExportInfo.MonsterCardIds.Add(item2);
		}
		foreach (KeyValuePair<int, int> spellCardId in _1.SpellCardIds)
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

	public static SouShenGuildHallMonsterRefinerInfo _0024EEB(ProSouShenGuildHallMonsterRefinerInfo _1)
	{
		DateTime value = new DateTime(_1.WeightRestoreTime);
		SouShenGuildHallMonsterRefinerInfo souShenGuildHallMonsterRefinerInfo = new SouShenGuildHallMonsterRefinerInfo(_1.Id, _1.RolledCardIds, value);
		if (souShenGuildHallMonsterRefinerInfo.GuildHallMonsterRefinerConf == null)
		{
			return null;
		}
		return souShenGuildHallMonsterRefinerInfo;
	}

	public static ProSouShenGuildHallMonsterRefinerInfo _0024fEB(SouShenGuildHallMonsterRefinerInfo _1)
	{
		ProSouShenGuildHallMonsterRefinerInfo proSouShenGuildHallMonsterRefinerInfo = new ProSouShenGuildHallMonsterRefinerInfo();
		proSouShenGuildHallMonsterRefinerInfo.Id = _1.ID;
		proSouShenGuildHallMonsterRefinerInfo.RolledCardIds.AddRange(_1.RolledCardIds);
		proSouShenGuildHallMonsterRefinerInfo.WeightRestoreTime = _1.WeightRestoreTime.Ticks;
		return proSouShenGuildHallMonsterRefinerInfo;
	}

	public static SouShenBossChallengeInfo _0024FEB(ProSouShenBossChallengeInfo _1)
	{
		SouShenBossChallengeInfo souShenBossChallengeInfo = new SouShenBossChallengeInfo(_1.Id, _1.Unlocked, _1.DamageMax);
		if (souShenBossChallengeInfo.BossChallengeInfoConf == null)
		{
			return null;
		}
		return souShenBossChallengeInfo;
	}

	public static ProSouShenBossChallengeInfo _0024gEB(SouShenBossChallengeInfo _1)
	{
		return new ProSouShenBossChallengeInfo
		{
			Id = _1.Id,
			Unlocked = _1.Unlocked,
			DamageMax = _1.DamageMax
		};
	}

	public static SouShenMissionNPCInfo _0024GEB(ProSouShenMissionNPCInfo _1)
	{
		return new SouShenMissionNPCInfo(_1.Id)
		{
			UnLocked = _1.Unlocked,
			Completed = _1.Completed
		};
	}

	public static ProSouShenMissionNPCInfo _0024hEB(SouShenMissionNPCInfo _1)
	{
		return new ProSouShenMissionNPCInfo
		{
			Id = _1.ID,
			Unlocked = _1.UnLocked,
			Completed = _1.Completed
		};
	}

	public static SouShenBattleResultInfo _0024HEB(ProSouShenBattleResultInfo _1)
	{
		SouShenBattleResultInfo souShenBattleResultInfo = new SouShenBattleResultInfo();
		souShenBattleResultInfo.FromGuildHall = _1.FromGuildHall;
		souShenBattleResultInfo.Param1 = _1.Param1;
		souShenBattleResultInfo.Param2 = _1.Param2;
		souShenBattleResultInfo.IsWin = _1.IsWin;
		souShenBattleResultInfo.BattleDamage = _1.BattleDamage;
		if (_1.DamageRewards.Count > 0)
		{
			souShenBattleResultInfo.DamageRewards.AddRange(_1.DamageRewards);
		}
		foreach (ProBagItemInfo reward in _1.Rewards)
		{
			BagItem bagItem = _0024MVb(reward);
			if (bagItem != null)
			{
				souShenBattleResultInfo.Rewards.Add(bagItem);
			}
		}
		if (_1.RollCardIds.Count > 0)
		{
			souShenBattleResultInfo.RollCardIds.AddRange(_1.RollCardIds);
		}
		if (_1.GainAchievementIds.Count > 0)
		{
			souShenBattleResultInfo.GainAchievementIds.AddRange(_1.GainAchievementIds);
		}
		return souShenBattleResultInfo;
	}

	public static ProSouShenBattleResultInfo _0024iEB(SouShenBattleResultInfo _1)
	{
		ProSouShenBattleResultInfo proSouShenBattleResultInfo = new ProSouShenBattleResultInfo();
		proSouShenBattleResultInfo.FromGuildHall = _1.FromGuildHall;
		proSouShenBattleResultInfo.Param1 = _1.Param1;
		proSouShenBattleResultInfo.Param2 = _1.Param2;
		proSouShenBattleResultInfo.IsWin = _1.IsWin;
		proSouShenBattleResultInfo.BattleDamage = _1.BattleDamage;
		if (_1.DamageRewards.Count > 0)
		{
			proSouShenBattleResultInfo.DamageRewards.AddRange(_1.DamageRewards);
		}
		foreach (BagItem reward in _1.Rewards)
		{
			ProBagItemInfo proBagItemInfo = _0024nVb(reward);
			if (proBagItemInfo != null)
			{
				proSouShenBattleResultInfo.Rewards.Add(proBagItemInfo);
			}
		}
		if (_1.RollCardIds.Count > 0)
		{
			proSouShenBattleResultInfo.RollCardIds.AddRange(_1.RollCardIds);
		}
		if (_1.GainAchievementIds.Count > 0)
		{
			proSouShenBattleResultInfo.GainAchievementIds.AddRange(_1.GainAchievementIds);
		}
		return proSouShenBattleResultInfo;
	}

	public static BattleRecordSouShenCardExtraInfo _0024IEB(ProBattleRecordSouShenCardExtraInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BattleRecordSouShenCardExtraInfo battleRecordSouShenCardExtraInfo = new BattleRecordSouShenCardExtraInfo();
		foreach (ProSouShenCardRecord playerCardRecord in _1.PlayerCardRecords)
		{
			battleRecordSouShenCardExtraInfo.m_playerCardRecords.Add(_0024JEB(playerCardRecord));
		}
		return battleRecordSouShenCardExtraInfo;
	}

	public static ProBattleRecordSouShenCardExtraInfo _0024jEB(BattleRecordSouShenCardExtraInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProBattleRecordSouShenCardExtraInfo proBattleRecordSouShenCardExtraInfo = new ProBattleRecordSouShenCardExtraInfo();
		foreach (BattleRecordSouShenCardExtraInfo.SouShenCardRecord playerCardRecord in _1.m_playerCardRecords)
		{
			proBattleRecordSouShenCardExtraInfo.PlayerCardRecords.Add(_0024kEB(playerCardRecord));
		}
		return proBattleRecordSouShenCardExtraInfo;
	}

	public static BattleRecordSouShenCardExtraInfo.SouShenCardRecord _0024JEB(ProSouShenCardRecord _1)
	{
		BattleRecordSouShenCardExtraInfo.SouShenCardRecord souShenCardRecord = new BattleRecordSouShenCardExtraInfo.SouShenCardRecord();
		souShenCardRecord.ControllerId = (ControllerId)_1.ControllerId;
		souShenCardRecord.ExchangeCardList.AddRange(_1.ExchangeCardList);
		souShenCardRecord.InitHandCardList.AddRange(_1.InitHandCardList);
		souShenCardRecord.AfterExchangeHandCardList.AddRange(_1.AfterExchangeHandCardList);
		foreach (ProSouShenCardTurnRecord eachTurnCardRecord in _1.EachTurnCardRecordList)
		{
			souShenCardRecord.EachTurnCardRecordList.Add(_0024KEB(eachTurnCardRecord));
		}
		return souShenCardRecord;
	}

	public static ProSouShenCardRecord _0024kEB(BattleRecordSouShenCardExtraInfo.SouShenCardRecord _1)
	{
		ProSouShenCardRecord proSouShenCardRecord = new ProSouShenCardRecord();
		proSouShenCardRecord.ControllerId = (int)_1.ControllerId;
		proSouShenCardRecord.ExchangeCardList.AddRange(_1.ExchangeCardList);
		proSouShenCardRecord.InitHandCardList.AddRange(_1.InitHandCardList);
		proSouShenCardRecord.AfterExchangeHandCardList.AddRange(_1.AfterExchangeHandCardList);
		foreach (BattleRecordSouShenCardExtraInfo.SouShenCardTurnRecord eachTurnCardRecord in _1.EachTurnCardRecordList)
		{
			proSouShenCardRecord.EachTurnCardRecordList.Add(_0024lEB(eachTurnCardRecord));
		}
		return proSouShenCardRecord;
	}

	public static BattleRecordSouShenCardExtraInfo.SouShenCardTurnRecord _0024KEB(ProSouShenCardTurnRecord _1)
	{
		BattleRecordSouShenCardExtraInfo.SouShenCardTurnRecord souShenCardTurnRecord = new BattleRecordSouShenCardExtraInfo.SouShenCardTurnRecord();
		souShenCardTurnRecord.Turn = _1.Turn;
		souShenCardTurnRecord.RemainMana = _1.RemainMana;
		souShenCardTurnRecord.GetCards.AddRange(_1.GetCards);
		souShenCardTurnRecord.PlayCards.AddRange(_1.PlayCards);
		return souShenCardTurnRecord;
	}

	public static ProSouShenCardTurnRecord _0024lEB(BattleRecordSouShenCardExtraInfo.SouShenCardTurnRecord _1)
	{
		ProSouShenCardTurnRecord proSouShenCardTurnRecord = new ProSouShenCardTurnRecord();
		proSouShenCardTurnRecord.Turn = _1.Turn;
		proSouShenCardTurnRecord.RemainMana = _1.RemainMana;
		proSouShenCardTurnRecord.GetCards.AddRange(_1.GetCards);
		proSouShenCardTurnRecord.PlayCards.AddRange(_1.PlayCards);
		return proSouShenCardTurnRecord;
	}

	public static SouShenAchievementTypeInfo _0024LEB(ProSouShenAchieveTypeInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new SouShenAchievementTypeInfo
		{
			AchievementType = (SouShenAchieveType)_1.AchieveType,
			AchievementPoint = _1.AchievementPoint,
			IsRewardGained = _1.IsRewardGained
		};
	}

	public static ProSouShenAchieveTypeInfo _0024mEB(SouShenAchievementTypeInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProSouShenAchieveTypeInfo
		{
			AchieveType = (int)_1.AchievementType,
			AchievementPoint = _1.AchievementPoint,
			IsRewardGained = _1.IsRewardGained
		};
	}

	public static SouShenExploreClientData _0024MEB(ProSouShenExploreClientData _1)
	{
		return new SouShenExploreClientData
		{
			AreaId = _1.AreaId,
			PlaceId = _1.PlaceId,
			X = _1.X,
			Y = _1.Y,
			Z = _1.Z,
			Time = _1.Time
		};
	}

	public static ProSouShenExploreClientData _0024nEB(SouShenExploreClientData _1)
	{
		return new ProSouShenExploreClientData
		{
			AreaId = _1.AreaId,
			PlaceId = _1.PlaceId,
			X = _1.X,
			Y = _1.Y,
			Z = _1.Z,
			Time = _1.Time
		};
	}

	public static SouShenPVPAlterEffectInfo _0024NEB(ProSouShenPVPAlterEffectInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		DateTime value = new DateTime(_1.EndTime);
		return new SouShenPVPAlterEffectInfo(_1.Id, value);
	}

	public static ProSouShenPVPAlterEffectInfo _0024oEB(SouShenPVPAlterEffectInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProSouShenPVPAlterEffectInfo
		{
			Id = _1.EffectId,
			EndTime = _1.EndDate.Ticks
		};
	}

	public static SouShenPVPBattleReportInfo _0024OEB(ProSouShenPVPBattleReportInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new SouShenPVPBattleReportInfo
		{
			InstanceId = _1.InstanceId,
			CreateTime = _1.CreateTime,
			BattleReportVersion = _1.BattleReportVersion,
			BattleType = (BattleType)_1.BattleType,
			AttackerInfo = _0024qEB(_1.AttackerInfo),
			DefenderInfo = _0024qEB(_1.DefenderInfo),
			WinUserId = _1.WinUserId,
			BattleSceneId = _1.BattleSceneId
		};
	}

	public static ProSouShenPVPBattleReportInfo _0024pEB(SouShenPVPBattleReportInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProSouShenPVPBattleReportInfo
		{
			InstanceId = _1.InstanceId,
			CreateTime = _1.CreateTime,
			BattleReportVersion = _1.BattleReportVersion,
			BattleType = (int)_1.BattleType,
			AttackerInfo = _0024PEB(_1.AttackerInfo),
			DefenderInfo = _0024PEB(_1.DefenderInfo),
			WinUserId = _1.WinUserId,
			BattleSceneId = _1.BattleSceneId
		};
	}

	public static ProSouShenPVPPlayerSimpleInfo _0024PEB(SouShenPVPPlayerSimpleInfo _1)
	{
		ProSouShenPVPPlayerSimpleInfo proSouShenPVPPlayerSimpleInfo = new ProSouShenPVPPlayerSimpleInfo();
		proSouShenPVPPlayerSimpleInfo.SimpleInfo = new ProPlayerSimplestInfo();
		proSouShenPVPPlayerSimpleInfo.SimpleInfo.UserId = _1.UserId;
		proSouShenPVPPlayerSimpleInfo.SimpleInfo.PlayerName = _1.Name;
		proSouShenPVPPlayerSimpleInfo.SimpleInfo.HeadIcon = _1.HeadIcon;
		proSouShenPVPPlayerSimpleInfo.SimpleInfo.BattleShowIcon = _1.BattleShowIcon;
		proSouShenPVPPlayerSimpleInfo.SimpleInfo.PlayerLevel = _1.Level;
		proSouShenPVPPlayerSimpleInfo.SimpleInfo.EquipTitleId = _1.EquipTitle;
		return proSouShenPVPPlayerSimpleInfo;
	}

	public static SouShenPVPPlayerSimpleInfo _0024qEB(ProSouShenPVPPlayerSimpleInfo _1)
	{
		return new SouShenPVPPlayerSimpleInfo
		{
			UserId = _1.SimpleInfo.UserId,
			Name = _1.SimpleInfo.PlayerName,
			HeadIcon = _1.SimpleInfo.HeadIcon,
			BattleShowIcon = _1.SimpleInfo.BattleShowIcon,
			Level = _1.SimpleInfo.PlayerLevel,
			EquipTitle = _1.SimpleInfo.EquipTitleId
		};
	}

	public static SoulPlanInfo _0024QEB(ProSoulPlanInfo _1)
	{
		SoulPlanInfo soulPlanInfo = new SoulPlanInfo();
		soulPlanInfo.m_instanceId = _1.InstanceId;
		soulPlanInfo.m_name = _1.Name;
		for (int i = 0; i < soulPlanInfo.m_soulInstanceIds.Length && i < _1.SoulInstanceIds.Count; i++)
		{
			soulPlanInfo.m_soulInstanceIds[i] = _1.SoulInstanceIds.get_Item(i);
		}
		soulPlanInfo.m_soulInstanceIds = _1.SoulInstanceIds.ToArray();
		soulPlanInfo.m_isTop = _1.IsTop;
		return soulPlanInfo;
	}

	public static ProSoulPlanInfo _0024rEB(SoulPlanInfo _1)
	{
		ProSoulPlanInfo proSoulPlanInfo = new ProSoulPlanInfo();
		proSoulPlanInfo.InstanceId = _1.m_instanceId;
		proSoulPlanInfo.Name = _1.m_name;
		proSoulPlanInfo.SoulInstanceIds.AddRange(_1.m_soulInstanceIds);
		proSoulPlanInfo.IsTop = _1.m_isTop;
		return proSoulPlanInfo;
	}

	public static SoulFilterPlanInfo _0024REB(ProSoulFilterPlanInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		SoulFilterPlanInfo soulFilterPlanInfo = new SoulFilterPlanInfo();
		soulFilterPlanInfo.Name = ((_1.Name != null) ? _1.Name.Trim() : null);
		soulFilterPlanInfo.NameIds.AddRange(_1.NameIds.Distinct());
		foreach (KeyValuePair<uint, int> filterInfo in _1.FilterInfos)
		{
			soulFilterPlanInfo.FilterInfos.Add(filterInfo.Key, (byte)filterInfo.Value);
		}
		return soulFilterPlanInfo;
	}

	public static ProSoulFilterPlanInfo _0024sEB(SoulFilterPlanInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProSoulFilterPlanInfo proSoulFilterPlanInfo = new ProSoulFilterPlanInfo();
		proSoulFilterPlanInfo.Name = _1.Name;
		proSoulFilterPlanInfo.NameIds.AddRange(_1.NameIds);
		foreach (KeyValuePair<uint, byte> filterInfo in _1.FilterInfos)
		{
			proSoulFilterPlanInfo.FilterInfos.Add(filterInfo.Key, filterInfo.Value);
		}
		return proSoulFilterPlanInfo;
	}

	public static ActorSignCultivateInfo _0024SEB(ProActorSignCultivateInfo _1)
	{
		ActorSignCultivateInfo.Builder builder = new ActorSignCultivateInfo.Builder(_1.ActorSign);
		builder._0024kmb(_1.Level)._0024Kmb(_1.WeaponLevel)._0024lmb(_1.WeaponGrade)
			._0024Lmb(_1.InnerPowerInfos)
			._0024mmb(_1.EquipInfos)
			._0024Mmb(_1.StargazingInfos)
			._0024nmb(_1.BigStarStepInfos);
		return builder.ActorSignCultivateInfo;
	}

	public static ProActorSignCultivateInfo _0024tEB(ActorSignCultivateInfo _1)
	{
		ProActorSignCultivateInfo proActorSignCultivateInfo = new ProActorSignCultivateInfo();
		proActorSignCultivateInfo.ActorSign = _1.ActorSign;
		proActorSignCultivateInfo.Level = _1.Level;
		proActorSignCultivateInfo.WeaponLevel = _1.WeaponLevel;
		proActorSignCultivateInfo.WeaponGrade = _1.WeaponGrade;
		foreach (KeyValuePair<int, int> innerPowerInfo in _1.InnerPowerInfos)
		{
			proActorSignCultivateInfo.InnerPowerInfos.Add(innerPowerInfo.Key, innerPowerInfo.Value);
		}
		foreach (KeyValuePair<int, int> equipInfo in _1.EquipInfos)
		{
			proActorSignCultivateInfo.EquipInfos.Add(equipInfo.Key, equipInfo.Value);
		}
		proActorSignCultivateInfo.StargazingInfos.AddRange(_1.StargazingInfos);
		proActorSignCultivateInfo.BigStarStepInfos.AddRange(_1.BigStarStepInfos);
		return proActorSignCultivateInfo;
	}

	public static ProStorySummarySpecialItemInfo _0024TEB(StorySummarySpecialItemInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProStorySummarySpecialItemInfo
		{
			ItemId = _1.ItemId,
			TotalNums = _1.TotalNums,
			GotNums = _1.GotNums
		};
	}

	public static StorySummarySpecialItemInfo _0024uEB(ProStorySummarySpecialItemInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new StorySummarySpecialItemInfo
		{
			ItemId = _1.ItemId,
			TotalNums = _1.TotalNums,
			GotNums = _1.GotNums
		};
	}

	public static ProStorySummaryItemOfClientInfo _0024UEB(StorySummaryItemOfClientInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProStorySummaryItemOfClientInfo proStorySummaryItemOfClientInfo = new ProStorySummaryItemOfClientInfo();
		proStorySummaryItemOfClientInfo.ItemId = _1.ItemId;
		if (_1.SpecialItemInfos != null)
		{
			foreach (KeyValuePair<int, StorySummarySpecialItemInfo> specialItemInfo in _1.SpecialItemInfos)
			{
				ProStorySummarySpecialItemInfo proStorySummarySpecialItemInfo = _0024TEB(specialItemInfo.Value);
				if (proStorySummarySpecialItemInfo != null)
				{
					proStorySummaryItemOfClientInfo.SpecialItemInfos.Add(proStorySummarySpecialItemInfo);
				}
			}
		}
		proStorySummaryItemOfClientInfo.LevelTotals = _1.LevelTotals;
		proStorySummaryItemOfClientInfo.CompleteLevels = _1.CompleteLevels;
		return proStorySummaryItemOfClientInfo;
	}

	public static StorySummaryItemOfClientInfo _0024vEB(ProStorySummaryItemOfClientInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		StorySummaryItemOfClientInfo storySummaryItemOfClientInfo = new StorySummaryItemOfClientInfo(_1.ItemId);
		if (_1.SpecialItemInfos != null)
		{
			foreach (ProStorySummarySpecialItemInfo specialItemInfo in _1.SpecialItemInfos)
			{
				StorySummarySpecialItemInfo storySummarySpecialItemInfo = _0024uEB(specialItemInfo);
				if (storySummarySpecialItemInfo != null)
				{
					storySummaryItemOfClientInfo.SpecialItemInfos.set_Item(storySummarySpecialItemInfo.ItemId, storySummarySpecialItemInfo);
				}
			}
		}
		storySummaryItemOfClientInfo.LevelTotals = _1.LevelTotals;
		storySummaryItemOfClientInfo.CompleteLevels = _1.CompleteLevels;
		return storySummaryItemOfClientInfo;
	}

	public static Survey _0024VEB(ProSurvey _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new Survey
		{
			Id = _1.Id,
			Status = (SurveyStatus)_1.Status,
			StartTime = new DateTime(_1.StartTime),
			EndTime = new DateTime(_1.EndTime),
			StartLevel = _1.StartLevel,
			EndLevel = _1.EndLevel,
			IsHide = _1.IsHide
		};
	}

	public static ProSurvey _0024wEB(Survey _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProSurvey
		{
			Id = _1.Id,
			Status = (int)_1.Status,
			StartTime = _1.StartTime.Ticks,
			EndTime = _1.EndTime.Ticks,
			StartLevel = _1.StartLevel,
			EndLevel = _1.EndLevel,
			IsHide = _1.IsHide
		};
	}

	public static SwordCompetitionChapterInfo _0024WEB(ProSwordCompetitionChapterInfo _1)
	{
		SwordCompetitionChapterInfo swordCompetitionChapterInfo = new SwordCompetitionChapterInfo();
		swordCompetitionChapterInfo.ChapterId = _1.ChapterId;
		swordCompetitionChapterInfo.FinishedPointIds.AddRange(_1.FinishedPointIds);
		return swordCompetitionChapterInfo;
	}

	public static ProSwordCompetitionChapterInfo _0024xEB(SwordCompetitionChapterInfo _1)
	{
		ProSwordCompetitionChapterInfo proSwordCompetitionChapterInfo = new ProSwordCompetitionChapterInfo();
		proSwordCompetitionChapterInfo.ChapterId = _1.ChapterId;
		proSwordCompetitionChapterInfo.FinishedPointIds.AddRange(_1.FinishedPointIds);
		return proSwordCompetitionChapterInfo;
	}

	public static ProTaiWuXiShuaiEntryInfo _0024XEB(TaiWuXiShuaiEntryInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProTaiWuXiShuaiEntryInfo proTaiWuXiShuaiEntryInfo = new ProTaiWuXiShuaiEntryInfo();
		proTaiWuXiShuaiEntryInfo.EntryId = _1.EntryId;
		proTaiWuXiShuaiEntryInfo.CricketLuck = _1.CricketLuck;
		proTaiWuXiShuaiEntryInfo.CricketUidSeed = _1.CricketUidSeed;
		proTaiWuXiShuaiEntryInfo.HandbookRewardOfNum = _1.HandbookRewardOfNum;
		foreach (TaiWuXiShuaiCatchNodeState value in _1.CatchNodeStates.Values)
		{
			proTaiWuXiShuaiEntryInfo.CatchNodeStates.Add(_0024ZEB(value));
		}
		foreach (TaiWuXiShuaiCricketInfo value2 in _1.CricketInfos.Values)
		{
			proTaiWuXiShuaiEntryInfo.CricketInfos.Add(_0024AfB(value2));
		}
		proTaiWuXiShuaiEntryInfo.CommonCricketUids.AddRange(_1.CommonCricketUids);
		foreach (TaiWuXiShuaiHandbookInfo handbookInfo in _1.HandbookInfos)
		{
			proTaiWuXiShuaiEntryInfo.HandbookInfos.Add(_0024BfB(handbookInfo));
		}
		foreach (KeyValuePair<int, int> toolInfo in _1.ToolInfos)
		{
			if (toolInfo.Key > 0 && toolInfo.Value > 0)
			{
				proTaiWuXiShuaiEntryInfo.ToolInfos.Add(_0024CfB(toolInfo.Key, toolInfo.Value));
			}
		}
		foreach (KeyValuePair<int, bool> passedMasterNodeId in _1.PassedMasterNodeIds)
		{
			proTaiWuXiShuaiEntryInfo.PassedMasterNodeIds.Add(new ProTaiWuXiShuaiMasterNodeState
			{
				MasterNodeId = passedMasterNodeId.Key,
				Passed = passedMasterNodeId.Value
			});
		}
		proTaiWuXiShuaiEntryInfo.ReceivedTreasureNodeIds.AddRange(_1.ReceivedTreasureNodeIds);
		proTaiWuXiShuaiEntryInfo.CurCaptureSeason = _0024YEB(_1.CurCaptureSeason);
		return proTaiWuXiShuaiEntryInfo;
	}

	public static TaiWuXiShuaiEntryInfo _0024yEB(ProTaiWuXiShuaiEntryInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = new TaiWuXiShuaiEntryInfo();
		taiWuXiShuaiEntryInfo.EntryId = _1.EntryId;
		taiWuXiShuaiEntryInfo.CricketLuck = _1.CricketLuck;
		taiWuXiShuaiEntryInfo.CricketUidSeed = _1.CricketUidSeed;
		taiWuXiShuaiEntryInfo.HandbookRewardOfNum = _1.HandbookRewardOfNum;
		foreach (ProTaiWuXiShuaiCatchNodeState catchNodeState in _1.CatchNodeStates)
		{
			TaiWuXiShuaiCatchNodeState taiWuXiShuaiCatchNodeState = _0024afB(catchNodeState);
			if (taiWuXiShuaiCatchNodeState != null)
			{
				taiWuXiShuaiEntryInfo.CatchNodeStates.set_Item(taiWuXiShuaiCatchNodeState.CatchNodeId, taiWuXiShuaiCatchNodeState);
			}
		}
		foreach (ProTaiWuXiShuaiCricketInfo cricketInfo in _1.CricketInfos)
		{
			TaiWuXiShuaiCricketInfo taiWuXiShuaiCricketInfo = _0024bfB(cricketInfo);
			if (taiWuXiShuaiCricketInfo != null)
			{
				taiWuXiShuaiEntryInfo.CricketInfos.set_Item(taiWuXiShuaiCricketInfo.CricketUid, taiWuXiShuaiCricketInfo);
			}
		}
		taiWuXiShuaiEntryInfo.CommonCricketUids.Clear();
		taiWuXiShuaiEntryInfo.CommonCricketUids.AddRange(_1.CommonCricketUids);
		foreach (ProTaiWuXiShuaiHandbookInfo handbookInfo in _1.HandbookInfos)
		{
			taiWuXiShuaiEntryInfo.HandbookInfos.Add(_0024cfB(handbookInfo));
		}
		foreach (ProTaiWuXiShuaiToolInfo toolInfo in _1.ToolInfos)
		{
			if (toolInfo != null && toolInfo.ToolId > 0 && toolInfo.Count > 0)
			{
				taiWuXiShuaiEntryInfo.ToolInfos.set_Item(toolInfo.ToolId, toolInfo.Count);
			}
		}
		foreach (ProTaiWuXiShuaiMasterNodeState passedMasterNodeId in _1.PassedMasterNodeIds)
		{
			if (passedMasterNodeId != null && passedMasterNodeId.MasterNodeId > 0)
			{
				taiWuXiShuaiEntryInfo.PassedMasterNodeIds.set_Item(passedMasterNodeId.MasterNodeId, passedMasterNodeId.Passed);
			}
		}
		foreach (int receivedTreasureNodeId in _1.ReceivedTreasureNodeIds)
		{
			taiWuXiShuaiEntryInfo.ReceivedTreasureNodeIds.Add(receivedTreasureNodeId);
		}
		taiWuXiShuaiEntryInfo.CurCaptureSeason = _0024zEB(_1.CurCaptureSeason);
		return taiWuXiShuaiEntryInfo;
	}

	public static ProTaiWuXiShuaiCaptureSessionInfo _0024YEB(TaiWuXiShuaiCaptureSessionInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProTaiWuXiShuaiCaptureSessionInfo proTaiWuXiShuaiCaptureSessionInfo = new ProTaiWuXiShuaiCaptureSessionInfo
		{
			SessionId = _1.SessionId,
			EntryId = _1.EntryId,
			MapId = _1.MapId,
			CatchNodeId = _1.CatchNodeId,
			StartTime = _1.StartTime,
			EndTime = _1.EndTime,
			State = (int)_1.State,
			SettledGridIndex = _1.SettledGridIndex
		};
		if (_1.GridInfos != null)
		{
			foreach (TaiWuXiShuaiCaptureGridInfo gridInfo in _1.GridInfos)
			{
				proTaiWuXiShuaiCaptureSessionInfo.GridInfos.Add(_0024dfB(gridInfo));
			}
		}
		if (_1.UsedToolCounts != null)
		{
			foreach (KeyValuePair<int, int> usedToolCount in _1.UsedToolCounts)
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

	public static TaiWuXiShuaiCaptureSessionInfo _0024zEB(ProTaiWuXiShuaiCaptureSessionInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		TaiWuXiShuaiCaptureSessionInfo taiWuXiShuaiCaptureSessionInfo = new TaiWuXiShuaiCaptureSessionInfo
		{
			SessionId = _1.SessionId,
			EntryId = _1.EntryId,
			MapId = _1.MapId,
			CatchNodeId = _1.CatchNodeId,
			StartTime = _1.StartTime,
			EndTime = _1.EndTime,
			State = (TaiWuXiShuaiCaptureSessionState)_1.State,
			SettledGridIndex = _1.SettledGridIndex
		};
		foreach (ProTaiWuXiShuaiCaptureGridInfo gridInfo in _1.GridInfos)
		{
			TaiWuXiShuaiCaptureGridInfo taiWuXiShuaiCaptureGridInfo = _0024DfB(gridInfo);
			if (taiWuXiShuaiCaptureGridInfo != null)
			{
				taiWuXiShuaiCaptureSessionInfo.GridInfos.Add(taiWuXiShuaiCaptureGridInfo);
			}
		}
		foreach (ProTaiWuXiShuaiCaptureToolUseInfo usedToolInfo in _1.UsedToolInfos)
		{
			if (usedToolInfo != null && usedToolInfo.ToolId > 0 && usedToolInfo.Count > 0)
			{
				taiWuXiShuaiCaptureSessionInfo.UsedToolCounts.set_Item(usedToolInfo.ToolId, usedToolInfo.Count);
			}
		}
		return taiWuXiShuaiCaptureSessionInfo;
	}

	public static ProTaiWuXiShuaiCatchNodeState _0024ZEB(TaiWuXiShuaiCatchNodeState _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProTaiWuXiShuaiCatchNodeState
		{
			CatchNodeId = _1.CatchNodeId,
			CurrentCount = _1.CurrentCount,
			LastRecoverTime = _1.LastRecoverTime
		};
	}

	public static TaiWuXiShuaiCatchNodeState _0024afB(ProTaiWuXiShuaiCatchNodeState _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new TaiWuXiShuaiCatchNodeState
		{
			CatchNodeId = _1.CatchNodeId,
			CurrentCount = _1.CurrentCount,
			LastRecoverTime = _1.LastRecoverTime
		};
	}

	public static ProTaiWuXiShuaiCricketInfo _0024AfB(TaiWuXiShuaiCricketInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProTaiWuXiShuaiCricketInfo
		{
			CricketUid = _1.CricketUid,
			CricketType = (int)_1.CricketType,
			ColorId = _1.ColorId,
			PartId = _1.PartId,
			SpecialId = _1.SpecialId,
			Grade = _1.Grade,
			Identified = _1.Identified,
			GotTime = _0024hfB(_1.GotTime),
			FromCatchNodeId = _1.FromCatchNodeId,
			FromCatchPointId = _1.FromCatchPointId
		};
	}

	public static TaiWuXiShuaiCricketInfo _0024bfB(ProTaiWuXiShuaiCricketInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new TaiWuXiShuaiCricketInfo
		{
			CricketUid = _1.CricketUid,
			CricketType = (TaiWuXiShuaiCricketType)_1.CricketType,
			ColorId = _1.ColorId,
			PartId = _1.PartId,
			SpecialId = _1.SpecialId,
			Grade = _1.Grade,
			Identified = _1.Identified,
			GotTime = _0024HfB(_1.GotTime),
			FromCatchNodeId = _1.FromCatchNodeId,
			FromCatchPointId = _1.FromCatchPointId
		};
	}

	public static ProTaiWuXiShuaiHandbookInfo _0024BfB(TaiWuXiShuaiHandbookInfo _1)
	{
		return new ProTaiWuXiShuaiHandbookInfo
		{
			CricketType = (int)_1.CricketType,
			ColorId = _1.ColorId,
			PartId = _1.PartId,
			SpecialId = _1.SpecialId,
			Count = _1.Count,
			Grade = _1.Grade,
			FirstGotTime = _1.FirstGotTime
		};
	}

	public static TaiWuXiShuaiHandbookInfo _0024cfB(ProTaiWuXiShuaiHandbookInfo _1)
	{
		if (_1 == null)
		{
			return default;
		}
		return new TaiWuXiShuaiHandbookInfo
		{
			CricketType = (TaiWuXiShuaiCricketType)_1.CricketType,
			ColorId = _1.ColorId,
			PartId = _1.PartId,
			SpecialId = _1.SpecialId,
			Count = _1.Count,
			Grade = _1.Grade,
			FirstGotTime = _1.FirstGotTime
		};
	}

	private static ProTaiWuXiShuaiToolInfo _0024CfB(int _1, int _1)
	{
		return new ProTaiWuXiShuaiToolInfo
		{
			ToolId = _1,
			Count = _1
		};
	}

	public static ProTaiWuXiShuaiCaptureGridInfo _0024dfB(TaiWuXiShuaiCaptureGridInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProTaiWuXiShuaiCaptureGridInfo
		{
			GridIndex = _1.GridIndex,
			CatchPointId = _1.CatchPointId,
			IsKingGrid = _1.IsKingGrid,
			CricketInfo = _0024AfB(_1.CricketInfo),
			ColorRevealed = _1.ColorRevealed,
			BestRevealed = _1.BestRevealed
		};
	}

	public static TaiWuXiShuaiCaptureGridInfo _0024DfB(ProTaiWuXiShuaiCaptureGridInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new TaiWuXiShuaiCaptureGridInfo
		{
			GridIndex = _1.GridIndex,
			CatchPointId = _1.CatchPointId,
			IsKingGrid = _1.IsKingGrid,
			CricketInfo = _0024bfB(_1.CricketInfo),
			ColorRevealed = _1.ColorRevealed,
			BestRevealed = _1.BestRevealed
		};
	}

	public static ProTaiWuXiShuaiBattleSettlementResult _0024efB(TaiWuXiShuaiBattleSettlementResult _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProTaiWuXiShuaiBattleSettlementResult proTaiWuXiShuaiBattleSettlementResult = new ProTaiWuXiShuaiBattleSettlementResult
		{
			IsWin = _1.IsWin,
			SelfWinCount = _1.SelfWinCount,
			EnemyWinCount = _1.EnemyWinCount,
			CompletedMatchCount = _1.CompletedMatchCount
		};
		foreach (TaiWuXiShuaiBattleSettlementMatchInfo matchInfo in _1.MatchInfos)
		{
			proTaiWuXiShuaiBattleSettlementResult.MatchInfos.Add(_0024EfB(matchInfo));
		}
		return proTaiWuXiShuaiBattleSettlementResult;
	}

	public static ProTaiWuXiShuaiBattleSettlementMatchInfo _0024EfB(TaiWuXiShuaiBattleSettlementMatchInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProTaiWuXiShuaiBattleSettlementMatchInfo
		{
			MatchIndex = _1.MatchIndex,
			SelfCricketUid = _1.SelfCricketUid,
			EnemyCricketIndex = _1.EnemyCricketIndex,
			IsSelfWin = _1.IsSelfWin,
			EndReason = (int)_1.EndReason
		};
	}

	public static TaiWuXiShuaiBattleSettlementResult _0024ffB(ProTaiWuXiShuaiBattleSettlementResult _1)
	{
		if (_1 == null)
		{
			return null;
		}
		TaiWuXiShuaiBattleSettlementResult taiWuXiShuaiBattleSettlementResult = new TaiWuXiShuaiBattleSettlementResult
		{
			IsWin = _1.IsWin,
			SelfWinCount = _1.SelfWinCount,
			EnemyWinCount = _1.EnemyWinCount,
			CompletedMatchCount = _1.CompletedMatchCount
		};
		foreach (ProTaiWuXiShuaiBattleSettlementMatchInfo matchInfo in _1.MatchInfos)
		{
			taiWuXiShuaiBattleSettlementResult.MatchInfos.Add(_0024FfB(matchInfo));
		}
		return taiWuXiShuaiBattleSettlementResult;
	}

	public static TaiWuXiShuaiBattleSettlementMatchInfo _0024FfB(ProTaiWuXiShuaiBattleSettlementMatchInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new TaiWuXiShuaiBattleSettlementMatchInfo
		{
			MatchIndex = _1.MatchIndex,
			SelfCricketUid = _1.SelfCricketUid,
			EnemyCricketIndex = _1.EnemyCricketIndex,
			IsSelfWin = _1.IsSelfWin,
			EndReason = (TaiWuXiShuaiBattleEndReason)_1.EndReason
		};
	}

	public static ProTaiWuXiShuaiBattleCalcResult _0024gfB(TaiWuXiShuaiBattleCalcResult _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProTaiWuXiShuaiBattleCalcResult proTaiWuXiShuaiBattleCalcResult = new ProTaiWuXiShuaiBattleCalcResult();
		if (_1.SettlementResult != null)
		{
			proTaiWuXiShuaiBattleCalcResult.SettlementResult = _0024efB(_1.SettlementResult);
		}
		if (_1.ReplayResult != null && _1.ReplayResult.SelfCrickets != null)
		{
			foreach (TaiWuXiShuaiBattleCricketSnapshot selfCricket in _1.ReplayResult.SelfCrickets)
			{
				if (selfCricket != null)
				{
					proTaiWuXiShuaiBattleCalcResult.SelfCricketUids.Add(selfCricket.CricketUid);
				}
			}
		}
		return proTaiWuXiShuaiBattleCalcResult;
	}

	public static TaiWuXiShuaiBattleCalcResult _0024GfB(ProTaiWuXiShuaiBattleCalcResult _1)
	{
		if (_1 == null)
		{
			return null;
		}
		TaiWuXiShuaiBattleCalcResult taiWuXiShuaiBattleCalcResult = new TaiWuXiShuaiBattleCalcResult
		{
			SettlementResult = _0024ffB(_1.SettlementResult)
		};
		foreach (long selfCricketUid in _1.SelfCricketUids)
		{
			taiWuXiShuaiBattleCalcResult.ReplayResult.SelfCrickets.Add(new TaiWuXiShuaiBattleCricketSnapshot
			{
				CricketUid = selfCricketUid
			});
		}
		return taiWuXiShuaiBattleCalcResult;
	}

	private static int _0024hfB(DateTime _1)
	{
		if (_1 == default(DateTime))
		{
			return 0;
		}
		return (int)(((_1.Kind == DateTimeKind.Utc) ? _1 : _1.ToUniversalTime()) - _0024oab).TotalSeconds;
	}

	private static DateTime _0024HfB(int _1)
	{
		if (_1 > 0)
		{
			return _0024oab.AddSeconds(_1);
		}
		return default;
	}

	public static TeamSetting _0024ifB(ProTeamSetting _1)
	{
		return new TeamSetting
		{
			JoinMaxLevel = _1.JoinMaxLevel,
			JoinMinLevel = _1.JoinMinLevel,
			Authority = (TeamAuthority)_1.Authority,
			GuildId = _1.GuildId
		};
	}

	public static ProTeamSetting _0024IfB(TeamSetting _1)
	{
		return new ProTeamSetting
		{
			JoinMaxLevel = _1.JoinMaxLevel,
			JoinMinLevel = _1.JoinMinLevel,
			Authority = (int)_1.Authority,
			GuildId = _1.GuildId
		};
	}

	public static JoinTeamInfo _0024jfB(ProJoinTeamInfo _1)
	{
		JoinTeamInfo joinTeamInfo = new JoinTeamInfo();
		joinTeamInfo.GuildId = _1.GuildId;
		joinTeamInfo.PlayerLevel = _1.PlayerLevel;
		joinTeamInfo.FriendList.AddRange(_1.Friends);
		return joinTeamInfo;
	}

	public static ProJoinTeamInfo _0024JfB(JoinTeamInfo _1)
	{
		ProJoinTeamInfo proJoinTeamInfo = new ProJoinTeamInfo();
		proJoinTeamInfo.GuildId = _1.GuildId;
		proJoinTeamInfo.PlayerLevel = _1.PlayerLevel;
		proJoinTeamInfo.Friends.AddRange(_1.FriendList);
		return proJoinTeamInfo;
	}

	public static SectionTeamMember _0024kfB(ProTeamMember _1)
	{
		return new SectionTeamMember
		{
			Summary = _0024kZb(_1.Summary),
			Position = _1.Position,
			IsReady = _1.IsReady
		};
	}

	public static ProTeamMember _0024KfB(ISectionTeamMember _1)
	{
		return new ProTeamMember
		{
			Summary = _0024JZb(_1.Summary),
			Position = _1.Position,
			IsReady = _1.IsReady
		};
	}

	public static TeamMemberPositionInfo _0024lfB(ProTeamMemberPositionInfo _1)
	{
		return new TeamMemberPositionInfo
		{
			Position = _1.Position,
			UserId = _1.UserId
		};
	}

	public static ProTeamMemberPositionInfo _0024LfB(TeamMemberPositionInfo _1)
	{
		return new ProTeamMemberPositionInfo
		{
			Position = _1.Position,
			UserId = _1.UserId
		};
	}

	public static TeamInviteInfo _0024mfB(ProTeamInviteInfo _1)
	{
		return new TeamInviteInfo
		{
			Inviter = _0024kfB(_1.Inviter),
			SectionId = _1.SectionId,
			TeamInstanceId = _1.TeamInstanceId,
			GameFunctionType = (GameFunctionType)_1.GameFunctionType,
			TimeOut = new DateTime(_1.TimeOut)
		};
	}

	public static ProTeamInviteInfo _0024MfB(TeamInviteInfo _1)
	{
		return new ProTeamInviteInfo
		{
			Inviter = _0024KfB(_1.Inviter),
			SectionId = _1.SectionId,
			TeamInstanceId = _1.TeamInstanceId,
			GameFunctionType = (int)_1.GameFunctionType,
			TimeOut = _1.TimeOut.Ticks
		};
	}

	public static SectionTeam _0024nfB(ProTeam _1)
	{
		int num = 3;
		SectionTeam sectionTeam = new SectionTeam(_1.TeamInstanceId, num, (GameFunctionType)_1.GameFunctionType, _1.SectionId);
		foreach (ProTeamMember member in _1.Members)
		{
			sectionTeam._0024xdd(_0024kfB(member));
		}
		sectionTeam.Setting = _0024ifB(_1.Setting);
		sectionTeam._0024hDd(_1.LeaderUserId, _1: false);
		sectionTeam.LeaderKickOutTime = new DateTime(_1.LeaderKickOutTime);
		return sectionTeam;
	}

	public static ProTeam _0024NfB(ISectionTeam _1)
	{
		ProTeam proTeam = new ProTeam
		{
			GameFunctionType = (int)_1.FunctionType,
			SectionId = _1.SectionId,
			TeamInstanceId = _1.InstanceId,
			LeaderUserId = _1._0024HDd().UserId,
			LeaderKickOutTime = _1.LeaderKickOutTime.Ticks
		};
		proTeam.Setting = _0024IfB(_1.Setting);
		foreach (ISectionTeamMember item in _1._0024Zdd())
		{
			proTeam.Members.Add(_0024KfB(item as SectionTeamMember));
		}
		return proTeam;
	}

	public static TearlessGateGameInfo _0024ofB(ProTearlessGateGameInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		TearlessGateGameInfo tearlessGateGameInfo = new TearlessGateGameInfo
		{
			GameConfId = _1.GameConfId,
			CurLevelIndex = _1.CurLevelIndex,
			Level = _1.Level,
			TotalLevel = _1.TotalLevel,
			FatigueValue = _1.FatigueValue,
			MaxFatigueValue = _1.MaxFatigueValue,
			StatInfo = _0024pfB(_1.StatInfo),
			ResidentShopInfo = _0024rfB(_1.ResidentShopInfo),
			FabaoEnergy = _1.FabaoEnergy
		};
		if (_1.LevelInfos != null && _1.LevelInfos.Count > 0)
		{
			foreach (ProTearlessGateLevelInfo levelInfo in _1.LevelInfos)
			{
				if (levelInfo == null)
				{
					break;
				}
				tearlessGateGameInfo.LevelInfos.Add(_0024qfB(levelInfo));
			}
		}
		foreach (int deadCharId in _1.DeadCharIds)
		{
			tearlessGateGameInfo.DeadCharIds.Add(deadCharId);
		}
		tearlessGateGameInfo.UsedBattleActiveItems.AddRange(_1.UsedBattleActiveItems);
		foreach (KeyValuePair<int, ProTearlessGateStatInfo> item in _1.LevelStatInfo)
		{
			if (item.Value != null)
			{
				tearlessGateGameInfo.LevelStatInfo.Add(item.Key, _0024pfB(item.Value));
			}
		}
		tearlessGateGameInfo.UsedFaBaoList.AddRange(_1.UsedFaBaoList);
		return tearlessGateGameInfo;
	}

	public static ProTearlessGateGameInfo _0024OfB(TearlessGateGameInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProTearlessGateGameInfo proTearlessGateGameInfo = new ProTearlessGateGameInfo
		{
			GameConfId = _1.GameConfId,
			CurLevelIndex = _1.CurLevelIndex,
			Level = _1.Level,
			TotalLevel = _1.TotalLevel,
			FatigueValue = _1.FatigueValue,
			MaxFatigueValue = _1.MaxFatigueValue,
			StatInfo = _0024PfB(_1.StatInfo),
			ResidentShopInfo = _0024RfB(_1.ResidentShopInfo),
			FabaoEnergy = _1.FabaoEnergy
		};
		if (_1.LevelInfos != null && _1.LevelInfos.Count > 0)
		{
			foreach (TearlessGateLevelInfo levelInfo in _1.LevelInfos)
			{
				if (levelInfo == null)
				{
					break;
				}
				proTearlessGateGameInfo.LevelInfos.Add(_0024QfB(levelInfo));
			}
		}
		proTearlessGateGameInfo.DeadCharIds.AddRange(_1.DeadCharIds);
		proTearlessGateGameInfo.UsedBattleActiveItems.AddRange(_1.UsedBattleActiveItems);
		foreach (KeyValuePair<int, TearlessGateStatInfo> item in _1.LevelStatInfo)
		{
			if (item.Value != null)
			{
				proTearlessGateGameInfo.LevelStatInfo.Add(item.Key, _0024PfB(item.Value));
			}
		}
		proTearlessGateGameInfo.UsedFaBaoList.AddRange(_1.UsedFaBaoList);
		return proTearlessGateGameInfo;
	}

	public static TearlessGateStatInfo _0024pfB(ProTearlessGateStatInfo _1)
	{
		if (_1 == null)
		{
			return new TearlessGateStatInfo();
		}
		TearlessGateStatInfo tearlessGateStatInfo = new TearlessGateStatInfo();
		if (_1.SingleData != null)
		{
			foreach (KeyValuePair<int, int> singleDatum in _1.SingleData)
			{
				tearlessGateStatInfo.SingleData.Add((TearlessGateStatType)singleDatum.Key, singleDatum.Value);
			}
		}
		if (_1.KeyValueData != null)
		{
			foreach (KeyValuePair<int, ProTearlessGateStatDictionary> keyValueDatum in _1.KeyValueData)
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

	public static ProTearlessGateStatInfo _0024PfB(TearlessGateStatInfo _1)
	{
		if (_1 == null)
		{
			return new ProTearlessGateStatInfo();
		}
		ProTearlessGateStatInfo proTearlessGateStatInfo = new ProTearlessGateStatInfo();
		if (_1.SingleData != null)
		{
			foreach (KeyValuePair<TearlessGateStatType, int> singleDatum in _1.SingleData)
			{
				proTearlessGateStatInfo.SingleData.Add((int)singleDatum.Key, singleDatum.Value);
			}
		}
		if (_1.KeyValueData != null)
		{
			foreach (KeyValuePair<TearlessGateStatType, Dictionary<int, int>> keyValueDatum in _1.KeyValueData)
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

	public static TearlessGateLevelInfo _0024qfB(ProTearlessGateLevelInfo _1)
	{
		ConfigDataTearlessGateLevelGenInfo configDataTearlessGateLevelGenInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateLevelGenInfo(_1.LevelGenConfId);
		if (configDataTearlessGateLevelGenInfo == null)
		{
			return null;
		}
		ConfigDataTearlessGateLevelGroundInfo configDataTearlessGateLevelGroundInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateLevelGroundInfo(configDataTearlessGateLevelGenInfo.GroundId);
		if (((configDataTearlessGateLevelGroundInfo != null && configDataTearlessGateLevelGroundInfo.RowCount * configDataTearlessGateLevelGroundInfo.ColumnCount != 0) ? 1 : 0) <= (false ? 1 : 0))
		{
			return null;
		}
		TearlessGateLevelInfo tearlessGateLevelInfo = new TearlessGateLevelInfo(_1.LevelConfId, _1.LevelGenConfId, configDataTearlessGateLevelGroundInfo.RowCount, configDataTearlessGateLevelGroundInfo.ColumnCount);
		foreach (ProTearlessGateGridInfo grid in _1.Grids)
		{
			if (grid != null && grid.Pos != null)
			{
				tearlessGateLevelInfo.GridInfos[grid.Pos.X, grid.Pos.Y] = _0024sfB(grid);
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
		tearlessGateLevelInfo.BufIds.AddRange(_1.BufIds);
		return tearlessGateLevelInfo;
	}

	public static ProTearlessGateLevelInfo _0024QfB(TearlessGateLevelInfo _1)
	{
		ProTearlessGateLevelInfo proTearlessGateLevelInfo = new ProTearlessGateLevelInfo
		{
			LevelConfId = _1.LevelConfId,
			LevelGenConfId = _1.GenConfId
		};
		TearlessGateGridInfo[,] gridInfos = _1.GridInfos;
		foreach (TearlessGateGridInfo tearlessGateGridInfo in gridInfos)
		{
			if (tearlessGateGridInfo != null && tearlessGateGridInfo.GridState >= TearlessGateGridState.Reveal)
			{
				proTearlessGateLevelInfo.Grids.Add(_0024SfB(tearlessGateGridInfo));
			}
		}
		proTearlessGateLevelInfo.BufIds.AddRange(_1.BufIds);
		return proTearlessGateLevelInfo;
	}

	public static TearlessGateResidentShopInfo _0024rfB(ProTearlessGateResidentShopInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		TearlessGateResidentShopInfo tearlessGateResidentShopInfo = new TearlessGateResidentShopInfo
		{
			RandomRuleId = _1.RandomRuleId,
			RefreshNum = _1.RefreshNum
		};
		if (_1.StoreItems != null)
		{
			foreach (ProTearlessGateStoreItemInfo storeItem in _1.StoreItems)
			{
				tearlessGateResidentShopInfo.StoreItems.Add(_0024iFB(storeItem));
			}
		}
		return tearlessGateResidentShopInfo;
	}

	public static ProTearlessGateResidentShopInfo _0024RfB(TearlessGateResidentShopInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProTearlessGateResidentShopInfo proTearlessGateResidentShopInfo = new ProTearlessGateResidentShopInfo
		{
			RandomRuleId = _1.RandomRuleId,
			RefreshNum = _1.RefreshNum
		};
		if (_1.StoreItems != null)
		{
			foreach (TearlessGateStoreItem storeItem in _1.StoreItems)
			{
				proTearlessGateResidentShopInfo.StoreItems.Add(_0024IFB(storeItem));
			}
		}
		return proTearlessGateResidentShopInfo;
	}

	public static TearlessGateGridInfo _0024sfB(ProTearlessGateGridInfo _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo;
		if (_1.BattleGridInfo == null)
		{
			if (_1.ShopGridInfo != null)
			{
				tearlessGateGridInfo = _0024hFB(_1.ShopGridInfo);
			}
			else
			{
				tearlessGateGridInfo = ((_1.ChooseGridInfo == null) ? new TearlessGateGridInfo() : new TearlessGateChooseGridInfo
				{
					ChosenIdx = _1.ChooseGridInfo.ChosenIdx
				});
			}
		}
		else
		{
			TearlessGateBattleGridInfo tearlessGateBattleGridInfo = new TearlessGateBattleGridInfo();
			tearlessGateBattleGridInfo.MonsterId = _1.BattleGridInfo.MonsterId;
			tearlessGateBattleGridInfo.MaxHp = _1.BattleGridInfo.MaxHp;
			tearlessGateBattleGridInfo.Hp = _1.BattleGridInfo.Hp;
			tearlessGateBattleGridInfo.BufIds.AddRange(_1.BattleGridInfo.BufIds);
			tearlessGateGridInfo = tearlessGateBattleGridInfo;
		}
		tearlessGateGridInfo.Pos = ((_1.Pos == null) ? Grid2D.Null : _0024ewb(_1.Pos));
		tearlessGateGridInfo.EventId = _1.EventId;
		tearlessGateGridInfo.GridState = (TearlessGateGridState)_1.GridState;
		tearlessGateGridInfo.StateParam = _1.StateParam;
		tearlessGateGridInfo.GridType = (TearlessGateGridType)_1.GridType;
		tearlessGateGridInfo.GridFlag = (TearlessGateGridFlag)_1.GridFlag;
		return tearlessGateGridInfo;
	}

	public static ProTearlessGateGridInfo _0024SfB(TearlessGateGridInfo _1)
	{
		ProTearlessGateGridInfo proTearlessGateGridInfo = new ProTearlessGateGridInfo
		{
			Pos = _0024Ewb(_1.Pos),
			EventId = _1.EventId,
			GridState = (int)_1.GridState,
			StateParam = _1.StateParam,
			GridType = (int)_1.GridType,
			GridFlag = (int)_1.GridFlag
		};
		if (_1 is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
		{
			proTearlessGateGridInfo.BattleGridInfo = new ProTearlessGateBattleGridInfo
			{
				MonsterId = tearlessGateBattleGridInfo.MonsterId,
				MaxHp = tearlessGateBattleGridInfo.MaxHp,
				Hp = tearlessGateBattleGridInfo.Hp
			};
			proTearlessGateGridInfo.BattleGridInfo.BufIds.AddRange(tearlessGateBattleGridInfo.BufIds);
		}
		if (_1 is TearlessGateRandomShopGridInfo tearlessGateRandomShopGridInfo)
		{
			proTearlessGateGridInfo.ShopGridInfo = _0024HFB(tearlessGateRandomShopGridInfo);
		}
		if (_1 is TearlessGateChooseGridInfo tearlessGateChooseGridInfo)
		{
			proTearlessGateGridInfo.ChooseGridInfo = new ProTearlessGateChooseGridInfo
			{
				ChosenIdx = tearlessGateChooseGridInfo.ChosenIdx
			};
		}
		return proTearlessGateGridInfo;
	}

	public static TearlessGateResultInfo _0024tfB(ProTearlessGateResultInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		Grid2D grid2D = ((_1.Pos == null) ? Grid2D.Null : _0024ewb(_1.Pos));
		return new TearlessGateResultInfo((TearlessGateResultType)_1.ResultType, grid2D);
	}

	public static ProTearlessGateResultInfo _0024TfB(TearlessGateResultInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProTearlessGateResultInfo
		{
			ResultType = (int)_1.ResultType,
			Pos = _0024Ewb(_1.Pos)
		};
	}

	public static TearlessGateEventResultInfo _0024ufB(ProTearlessGateEventResultInfo _1)
	{
		if (_1 == null || _1.BasicResultInfo == null)
		{
			return null;
		}
		Grid2D grid2D = ((_1.BasicResultInfo.Pos == null) ? Grid2D.Null : _0024ewb(_1.BasicResultInfo.Pos));
		return new TearlessGateEventResultInfo((TearlessGateResultType)_1.BasicResultInfo.ResultType, grid2D, _1.EventId);
	}

	public static ProTearlessGateEventResultInfo _0024UfB(TearlessGateEventResultInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProTearlessGateEventResultInfo
		{
			EventId = _1.EventId,
			BasicResultInfo = _0024TfB(_1)
		};
	}

	public static TearlessGateDestinationEventResultInfo _0024vfB(ProTearlessGateDestinationEventResultInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		TearlessGateEventResultInfo tearlessGateEventResultInfo = _0024ufB(_1.BasicEventResultInfo);
		return new TearlessGateDestinationEventResultInfo(tearlessGateEventResultInfo.Pos, tearlessGateEventResultInfo.EventId, _1.NextLevelGroupConfId, (_1.NextLevelInfo == null) ? null : _0024qfB(_1.NextLevelInfo), _0024rfB(_1.ResidentShopInfo));
	}

	public static ProTearlessGateDestinationEventResultInfo _0024VfB(TearlessGateDestinationEventResultInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProTearlessGateDestinationEventResultInfo
		{
			BasicEventResultInfo = _0024UfB(_1),
			NextLevelGroupConfId = _1.NextLevelGroupConfId,
			NextLevelInfo = ((_1.NextLevelInfo == null) ? null : _0024QfB(_1.NextLevelInfo)),
			ResidentShopInfo = _0024RfB(_1.ResidentShopInfo)
		};
	}

	public static TearlessGateDropEventResultInfo _0024wfB(ProTearlessGateDropEventResultInfo _1)
	{
		if (_1 == null || _1.BasicEventResultInfo == null)
		{
			return null;
		}
		TearlessGateEventResultInfo tearlessGateEventResultInfo = _0024ufB(_1.BasicEventResultInfo);
		TearlessGateDropEventResultInfo tearlessGateDropEventResultInfo = new TearlessGateDropEventResultInfo(tearlessGateEventResultInfo.Pos, tearlessGateEventResultInfo.EventId);
		foreach (ProBagItemInfo dropItem in _1.DropItems)
		{
			if (dropItem != null)
			{
				tearlessGateDropEventResultInfo.DropItems.Add(_0024MVb(dropItem));
			}
		}
		return tearlessGateDropEventResultInfo;
	}

	public static ProTearlessGateDropEventResultInfo _0024WfB(TearlessGateDropEventResultInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProTearlessGateDropEventResultInfo proTearlessGateDropEventResultInfo = new ProTearlessGateDropEventResultInfo
		{
			BasicEventResultInfo = _0024UfB(_1)
		};
		foreach (BagItem dropItem in _1.DropItems)
		{
			if (dropItem != null)
			{
				proTearlessGateDropEventResultInfo.DropItems.Add(_0024nVb(dropItem));
			}
		}
		return proTearlessGateDropEventResultInfo;
	}

	public static TearlessGateRevealGridEventResultInfo _0024xfB(ProTearlessGateRevealGridEventResultInfo _1)
	{
		if (_1 == null || _1.BasicEventResultInfo == null)
		{
			return null;
		}
		TearlessGateEventResultInfo tearlessGateEventResultInfo = _0024ufB(_1.BasicEventResultInfo);
		TearlessGateRevealGridEventResultInfo tearlessGateRevealGridEventResultInfo = new TearlessGateRevealGridEventResultInfo(tearlessGateEventResultInfo.Pos, tearlessGateEventResultInfo.EventId);
		foreach (ProTearlessGateGridInfo revealedGridInfo in _1.RevealedGridInfos)
		{
			if (revealedGridInfo != null)
			{
				tearlessGateRevealGridEventResultInfo.RevealedGridInfos.Add(_0024sfB(revealedGridInfo));
			}
		}
		return tearlessGateRevealGridEventResultInfo;
	}

	public static ProTearlessGateRevealGridEventResultInfo _0024XfB(TearlessGateRevealGridEventResultInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProTearlessGateRevealGridEventResultInfo proTearlessGateRevealGridEventResultInfo = new ProTearlessGateRevealGridEventResultInfo
		{
			BasicEventResultInfo = _0024UfB(_1)
		};
		foreach (TearlessGateGridInfo revealedGridInfo in _1.RevealedGridInfos)
		{
			if (revealedGridInfo != null)
			{
				proTearlessGateRevealGridEventResultInfo.RevealedGridInfos.Add(_0024SfB(revealedGridInfo));
			}
		}
		return proTearlessGateRevealGridEventResultInfo;
	}

	public static TearlessGatePerfectExplorationEventResultInfo _0024yfB(ProTearlessGatePerfectExplorationEventResultInfo _1)
	{
		if (_1 == null || _1.BasicEventResultInfo == null)
		{
			return null;
		}
		TearlessGateEventResultInfo tearlessGateEventResultInfo = _0024ufB(_1.BasicEventResultInfo);
		TearlessGatePerfectExplorationEventResultInfo tearlessGatePerfectExplorationEventResultInfo = new TearlessGatePerfectExplorationEventResultInfo(tearlessGateEventResultInfo.Pos, tearlessGateEventResultInfo.EventId);
		foreach (ProTearlessGateGridInfo revealedGridInfo in _1.RevealedGridInfos)
		{
			if (revealedGridInfo != null)
			{
				tearlessGatePerfectExplorationEventResultInfo.RevealedGridInfos.Add(_0024sfB(revealedGridInfo));
			}
		}
		foreach (ProBagItemInfo rewardItem in _1.RewardItems)
		{
			if (rewardItem != null)
			{
				tearlessGatePerfectExplorationEventResultInfo.RewardItems.Add(_0024MVb(rewardItem));
			}
		}
		return tearlessGatePerfectExplorationEventResultInfo;
	}

	public static ProTearlessGatePerfectExplorationEventResultInfo _0024YfB(TearlessGatePerfectExplorationEventResultInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProTearlessGatePerfectExplorationEventResultInfo proTearlessGatePerfectExplorationEventResultInfo = new ProTearlessGatePerfectExplorationEventResultInfo
		{
			BasicEventResultInfo = _0024UfB(_1)
		};
		foreach (TearlessGateGridInfo revealedGridInfo in _1.RevealedGridInfos)
		{
			if (revealedGridInfo != null)
			{
				proTearlessGatePerfectExplorationEventResultInfo.RevealedGridInfos.Add(_0024SfB(revealedGridInfo));
			}
		}
		foreach (BagItem rewardItem in _1.RewardItems)
		{
			if (rewardItem != null)
			{
				proTearlessGatePerfectExplorationEventResultInfo.RewardItems.Add(_0024nVb(rewardItem));
			}
		}
		return proTearlessGatePerfectExplorationEventResultInfo;
	}

	public static TearlessGateReviveCharacterEventResultInfo _0024zfB(ProTearlessGateReviveCharacterEventResultInfo _1)
	{
		if (_1 == null || _1.BasicEventResultInfo == null)
		{
			return null;
		}
		TearlessGateEventResultInfo tearlessGateEventResultInfo = _0024ufB(_1.BasicEventResultInfo);
		TearlessGateReviveCharacterEventResultInfo tearlessGateReviveCharacterEventResultInfo = new TearlessGateReviveCharacterEventResultInfo(tearlessGateEventResultInfo.Pos, tearlessGateEventResultInfo.EventId);
		if (_1.ReviveCharIdList != null)
		{
			tearlessGateReviveCharacterEventResultInfo.ReviveCharIdList.AddRange(_1.ReviveCharIdList);
		}
		return tearlessGateReviveCharacterEventResultInfo;
	}

	public static ProTearlessGateReviveCharacterEventResultInfo _0024ZfB(TearlessGateReviveCharacterEventResultInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProTearlessGateReviveCharacterEventResultInfo proTearlessGateReviveCharacterEventResultInfo = new ProTearlessGateReviveCharacterEventResultInfo
		{
			BasicEventResultInfo = _0024UfB(_1)
		};
		if (_1.ReviveCharIdList != null)
		{
			proTearlessGateReviveCharacterEventResultInfo.ReviveCharIdList.AddRange(_1.ReviveCharIdList);
		}
		return proTearlessGateReviveCharacterEventResultInfo;
	}

	public static TearlessGateBattleEventResultInfo _0024aFB(ProTearlessGateBattleEventResultInfo _1)
	{
		if (_1 == null || _1.BasicEventResultInfo == null)
		{
			return null;
		}
		TearlessGateEventResultInfo tearlessGateEventResultInfo = _0024ufB(_1.BasicEventResultInfo);
		TearlessGateBattleEventResultInfo tearlessGateBattleEventResultInfo = new TearlessGateBattleEventResultInfo(tearlessGateEventResultInfo.Pos, tearlessGateEventResultInfo.EventId);
		foreach (ProBagItemInfo rewardItem in _1.RewardItems)
		{
			if (rewardItem != null)
			{
				tearlessGateBattleEventResultInfo.RewardItems.Add(_0024MVb(rewardItem));
			}
		}
		return tearlessGateBattleEventResultInfo;
	}

	public static ProTearlessGateBattleEventResultInfo _0024AFB(TearlessGateBattleEventResultInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProTearlessGateBattleEventResultInfo proTearlessGateBattleEventResultInfo = new ProTearlessGateBattleEventResultInfo
		{
			BasicEventResultInfo = _0024UfB(_1)
		};
		foreach (BagItem rewardItem in _1.RewardItems)
		{
			if (rewardItem != null)
			{
				proTearlessGateBattleEventResultInfo.RewardItems.Add(_0024nVb(rewardItem));
			}
		}
		return proTearlessGateBattleEventResultInfo;
	}

	public static TearlessGatePlaceEventEventResultInfo _0024bFB(ProTearlessGatePlaceEventEventResultInfo _1)
	{
		if (_1 == null || _1.BasicEventResultInfo == null)
		{
			return null;
		}
		TearlessGateEventResultInfo tearlessGateEventResultInfo = _0024ufB(_1.BasicEventResultInfo);
		TearlessGateGridInfo tearlessGateGridInfo = ((_1.PlacedGridInfo == null) ? null : _0024sfB(_1.PlacedGridInfo));
		return new TearlessGatePlaceEventEventResultInfo(tearlessGateEventResultInfo.Pos, tearlessGateEventResultInfo.EventId, tearlessGateGridInfo);
	}

	public static ProTearlessGatePlaceEventEventResultInfo _0024BFB(TearlessGatePlaceEventEventResultInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProTearlessGatePlaceEventEventResultInfo proTearlessGatePlaceEventEventResultInfo = new ProTearlessGatePlaceEventEventResultInfo
		{
			BasicEventResultInfo = _0024UfB(_1)
		};
		if (_1.PlacedGridInfo != null)
		{
			proTearlessGatePlaceEventEventResultInfo.PlacedGridInfo = _0024SfB(_1.PlacedGridInfo);
		}
		return proTearlessGatePlaceEventEventResultInfo;
	}

	public static TearlessGateChangeItemRarityEventResultInfo _0024cFB(ProTearlessGateChangeItemRarityEventResultInfo _1)
	{
		if (_1 == null || _1.BasicEventResultInfo == null)
		{
			return null;
		}
		TearlessGateEventResultInfo tearlessGateEventResultInfo = _0024ufB(_1.BasicEventResultInfo);
		TearlessGateChangeItemRarityEventResultInfo tearlessGateChangeItemRarityEventResultInfo = new TearlessGateChangeItemRarityEventResultInfo(tearlessGateEventResultInfo.Pos, tearlessGateEventResultInfo.EventId);
		tearlessGateChangeItemRarityEventResultInfo.FromItemIdList.AddRange(_1.FromItemIdList);
		tearlessGateChangeItemRarityEventResultInfo.ToItemList.AddRange(_0024NVb(_1.ToItemList));
		return tearlessGateChangeItemRarityEventResultInfo;
	}

	public static ProTearlessGateChangeItemRarityEventResultInfo _0024CFB(TearlessGateChangeItemRarityEventResultInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProTearlessGateChangeItemRarityEventResultInfo proTearlessGateChangeItemRarityEventResultInfo = new ProTearlessGateChangeItemRarityEventResultInfo();
		proTearlessGateChangeItemRarityEventResultInfo.BasicEventResultInfo = _0024UfB(_1);
		proTearlessGateChangeItemRarityEventResultInfo.FromItemIdList.AddRange(_1.FromItemIdList);
		proTearlessGateChangeItemRarityEventResultInfo.ToItemList.AddRange(_0024oVb(_1.ToItemList));
		return proTearlessGateChangeItemRarityEventResultInfo;
	}

	public static TearlessGateGameStartResultInfo _0024dFB(ProTearlessGateGameStartResultInfo _1)
	{
		if (_1 == null || _1.GameInfo == null)
		{
			return null;
		}
		return new TearlessGateGameStartResultInfo(_0024ofB(_1.GameInfo));
	}

	public static ProTearlessGateGameStartResultInfo _0024DFB(TearlessGateGameStartResultInfo _1)
	{
		if (_1 == null || _1.GameInfo == null)
		{
			return null;
		}
		return new ProTearlessGateGameStartResultInfo
		{
			GameInfo = _0024OfB(_1.GameInfo)
		};
	}

	public static TearlessGateEnterHiddenLevelResultInfo _0024eFB(ProTearlessGateEnterHiddenLevelResultInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new TearlessGateEnterHiddenLevelResultInfo((_1.LevelInfo == null) ? null : _0024qfB(_1.LevelInfo));
	}

	public static ProTearlessGateEnterHiddenLevelResultInfo _0024EFB(TearlessGateEnterHiddenLevelResultInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProTearlessGateEnterHiddenLevelResultInfo proTearlessGateEnterHiddenLevelResultInfo = new ProTearlessGateEnterHiddenLevelResultInfo();
		if (_1.LevelInfo != null)
		{
			proTearlessGateEnterHiddenLevelResultInfo.LevelInfo = _0024QfB(_1.LevelInfo);
		}
		return proTearlessGateEnterHiddenLevelResultInfo;
	}

	public static TearlessGateReplaceGridResultInfo _0024fFB(ProTearlessGateReplaceGridResultInfo _1)
	{
		if (_1 == null || _1.BasicResultInfo == null)
		{
			return null;
		}
		TearlessGateResultInfo tearlessGateResultInfo = _0024tfB(_1.BasicResultInfo);
		TearlessGateGridInfo tearlessGateGridInfo = ((_1.GridInfo == null) ? null : _0024sfB(_1.GridInfo));
		return new TearlessGateReplaceGridResultInfo(tearlessGateResultInfo.Pos, tearlessGateGridInfo);
	}

	public static ProTearlessGateReplaceGridResultInfo _0024FFB(TearlessGateReplaceGridResultInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProTearlessGateReplaceGridResultInfo
		{
			BasicResultInfo = _0024TfB(_1),
			GridInfo = ((_1.GridInfo == null) ? null : _0024SfB(_1.GridInfo))
		};
	}

	public static TearlessGateResultInfo _0024gFB(ProTearlessGateCommonResultInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		TearlessGateResultInfo result = null;
		if (_1.CommonResultInfo != null)
		{
			result = _0024tfB(_1.CommonResultInfo);
		}
		else if (_1.CommonEventResultInfo != null)
		{
			result = _0024ufB(_1.CommonEventResultInfo);
		}
		else if (_1.DestinationResultInfo != null)
		{
			result = _0024vfB(_1.DestinationResultInfo);
		}
		else if (_1.DropResultInfo != null)
		{
			result = _0024wfB(_1.DropResultInfo);
		}
		else if (_1.RevealGridResultInfo != null)
		{
			result = _0024xfB(_1.RevealGridResultInfo);
		}
		else if (_1.ReviveCharacterEventResultInfo != null)
		{
			result = _0024zfB(_1.ReviveCharacterEventResultInfo);
		}
		else if (_1.PerfectExplorationResultInfo != null)
		{
			result = _0024yfB(_1.PerfectExplorationResultInfo);
		}
		else if (_1.BattleEventResultInfo != null)
		{
			result = _0024aFB(_1.BattleEventResultInfo);
		}
		else if (_1.PlaceEventEventResultInfo != null)
		{
			result = _0024bFB(_1.PlaceEventEventResultInfo);
		}
		else if (_1.ReplaceGridResultInfo != null)
		{
			result = _0024fFB(_1.ReplaceGridResultInfo);
		}
		else if (_1.DamageUnitResultInfo != null)
		{
			result = _0024kFB(_1.DamageUnitResultInfo);
		}
		else if (_1.HealResultInfo != null)
		{
			result = _0024nFB(_1.HealResultInfo);
		}
		else if (_1.GameStartResultInfo != null)
		{
			result = _0024dFB(_1.GameStartResultInfo);
		}
		else if (_1.EnterHiddenLevelResultInfo != null)
		{
			result = _0024eFB(_1.EnterHiddenLevelResultInfo);
		}
		else if (_1.MonsterBufChangeResultInfo != null)
		{
			result = _0024qFB(_1.MonsterBufChangeResultInfo);
		}
		else if (_1.CurLevelBufChangeResultInfo != null)
		{
			result = _0024rFB(_1.CurLevelBufChangeResultInfo);
		}
		else if (_1.ChangeItemRarityEventResultInfo != null)
		{
			result = _0024cFB(_1.ChangeItemRarityEventResultInfo);
		}
		return result;
	}

	public static ProTearlessGateCommonResultInfo _0024GFB(TearlessGateResultInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProTearlessGateCommonResultInfo proTearlessGateCommonResultInfo = new ProTearlessGateCommonResultInfo();
		switch (_1.ResultType)
		{
		case TearlessGateResultType.Destination:
			proTearlessGateCommonResultInfo.DestinationResultInfo = _0024VfB(_1 as TearlessGateDestinationEventResultInfo);
			break;
		case TearlessGateResultType.Drop:
			proTearlessGateCommonResultInfo.DropResultInfo = _0024WfB(_1 as TearlessGateDropEventResultInfo);
			break;
		case TearlessGateResultType.RevealGrid:
			proTearlessGateCommonResultInfo.RevealGridResultInfo = _0024XfB(_1 as TearlessGateRevealGridEventResultInfo);
			break;
		case TearlessGateResultType.ReviveCharacter:
			proTearlessGateCommonResultInfo.ReviveCharacterEventResultInfo = _0024ZfB(_1 as TearlessGateReviveCharacterEventResultInfo);
			break;
		case TearlessGateResultType.PerfectExploration:
			proTearlessGateCommonResultInfo.PerfectExplorationResultInfo = _0024YfB(_1 as TearlessGatePerfectExplorationEventResultInfo);
			break;
		case TearlessGateResultType.ReplaceGrid:
			proTearlessGateCommonResultInfo.ReplaceGridResultInfo = _0024FFB(_1 as TearlessGateReplaceGridResultInfo);
			break;
		case TearlessGateResultType.Damage:
			proTearlessGateCommonResultInfo.DamageUnitResultInfo = _0024KFB(_1 as TearlessGateDamageUnitResultInfo);
			break;
		case TearlessGateResultType.Heal:
			proTearlessGateCommonResultInfo.HealResultInfo = _0024NFB(_1 as TearlessGateHealResultInfo);
			break;
		case TearlessGateResultType.Battle:
			proTearlessGateCommonResultInfo.BattleEventResultInfo = _0024AFB(_1 as TearlessGateBattleEventResultInfo);
			break;
		case TearlessGateResultType.PlaceEvent:
			proTearlessGateCommonResultInfo.PlaceEventEventResultInfo = _0024BFB(_1 as TearlessGatePlaceEventEventResultInfo);
			break;
		case TearlessGateResultType.GameStart:
			proTearlessGateCommonResultInfo.GameStartResultInfo = _0024DFB(_1 as TearlessGateGameStartResultInfo);
			break;
		case TearlessGateResultType.EnterHiddenLevel:
			proTearlessGateCommonResultInfo.EnterHiddenLevelResultInfo = _0024EFB(_1 as TearlessGateEnterHiddenLevelResultInfo);
			break;
		case TearlessGateResultType.MonsterBuf:
			proTearlessGateCommonResultInfo.MonsterBufChangeResultInfo = _0024QFB(_1 as TearlessGateMonsterBufChangeResultInfo);
			break;
		case TearlessGateResultType.CurLevelBuf:
			proTearlessGateCommonResultInfo.CurLevelBufChangeResultInfo = _0024RFB(_1 as TearlessGateCurLevelBufChangeResultInfo);
			break;
		case TearlessGateResultType.ChangeItemRarity:
			proTearlessGateCommonResultInfo.ChangeItemRarityEventResultInfo = _0024CFB(_1 as TearlessGateChangeItemRarityEventResultInfo);
			break;
		case TearlessGateResultType.Dialog:
		case TearlessGateResultType.Shop:
		case TearlessGateResultType.Choose:
		case TearlessGateResultType.Cost:
		case TearlessGateResultType.ChangeFatigue:
		case TearlessGateResultType.KillMonster:
		case TearlessGateResultType.Chain:
		case TearlessGateResultType.ChangeFabaoEnergy:
			proTearlessGateCommonResultInfo.CommonEventResultInfo = _0024UfB(_1 as TearlessGateEventResultInfo);
			break;
		default:
			return null;
		}
		return proTearlessGateCommonResultInfo;
	}

	public static TearlessGateRandomShopGridInfo _0024hFB(ProTearlessGateRandomShopGridInfo _1)
	{
		TearlessGateRandomShopGridInfo tearlessGateRandomShopGridInfo = new TearlessGateRandomShopGridInfo
		{
			RandomRuleId = _1.RandomRuleId
		};
		foreach (ProTearlessGateStoreItemInfo storeItem in _1.StoreItems)
		{
			tearlessGateRandomShopGridInfo.StoreItems.Add(_0024iFB(storeItem));
		}
		return tearlessGateRandomShopGridInfo;
	}

	public static ProTearlessGateRandomShopGridInfo _0024HFB(TearlessGateRandomShopGridInfo _1)
	{
		ProTearlessGateRandomShopGridInfo proTearlessGateRandomShopGridInfo = new ProTearlessGateRandomShopGridInfo();
		proTearlessGateRandomShopGridInfo.RandomRuleId = _1.RandomRuleId;
		foreach (TearlessGateStoreItem storeItem in _1.StoreItems)
		{
			ProTearlessGateStoreItemInfo item = _0024IFB(storeItem);
			proTearlessGateRandomShopGridInfo.StoreItems.Add(item);
		}
		return proTearlessGateRandomShopGridInfo;
	}

	public static TearlessGateStoreItem _0024iFB(ProTearlessGateStoreItemInfo _1)
	{
		return new TearlessGateStoreItem
		{
			Id = _1.Id,
			StoreId = _1.StoreItemId,
			SellNum = _1.SellNum
		};
	}

	public static ProTearlessGateStoreItemInfo _0024IFB(TearlessGateStoreItem _1)
	{
		return new ProTearlessGateStoreItemInfo
		{
			Id = _1.Id,
			StoreItemId = _1.StoreId,
			SellNum = _1.SellNum
		};
	}

	public static TearlessGateDamageInfo _0024jFB(ProTearlessGateDamageInfo _1)
	{
		return new TearlessGateDamageInfo
		{
			Damage = _1.Damage,
			ReduceMaxHp = _1.ReduceMaxHp,
			Target = _0024ewb(_1.Target),
			DamageFlag = _1.DamageFlag
		};
	}

	public static ProTearlessGateDamageInfo _0024JFB(TearlessGateDamageInfo _1)
	{
		return new ProTearlessGateDamageInfo
		{
			Damage = _1.Damage,
			ReduceMaxHp = _1.ReduceMaxHp,
			Target = _0024Ewb(_1.Target),
			DamageFlag = _1.DamageFlag
		};
	}

	public static TearlessGateDamageUnitResultInfo _0024kFB(ProTearlessGateDamageUnitResultInfo _1)
	{
		TearlessGateDamageUnitResultInfo tearlessGateDamageUnitResultInfo = new TearlessGateDamageUnitResultInfo();
		tearlessGateDamageUnitResultInfo.ResultType = (TearlessGateResultType)_1.BasicResultInfo.ResultType;
		tearlessGateDamageUnitResultInfo.Pos = _0024ewb(_1.BasicResultInfo.Pos);
		tearlessGateDamageUnitResultInfo.DamageId = _1.DamageId;
		foreach (ProTearlessGateDamageViewInfo damageViewInfo in _1.DamageViewInfos)
		{
			tearlessGateDamageUnitResultInfo.DamageViewInfos.Add(_0024lFB(damageViewInfo));
		}
		return tearlessGateDamageUnitResultInfo;
	}

	public static ProTearlessGateDamageUnitResultInfo _0024KFB(TearlessGateDamageUnitResultInfo _1)
	{
		ProTearlessGateDamageUnitResultInfo proTearlessGateDamageUnitResultInfo = new ProTearlessGateDamageUnitResultInfo();
		proTearlessGateDamageUnitResultInfo.BasicResultInfo = _0024TfB(_1);
		proTearlessGateDamageUnitResultInfo.DamageId = _1.DamageId;
		foreach (TearlessGateDamageViewInfo damageViewInfo in _1.DamageViewInfos)
		{
			proTearlessGateDamageUnitResultInfo.DamageViewInfos.Add(_0024LFB(damageViewInfo));
		}
		return proTearlessGateDamageUnitResultInfo;
	}

	public static TearlessGateDamageViewInfo _0024lFB(ProTearlessGateDamageViewInfo _1)
	{
		return new TearlessGateDamageViewInfo
		{
			Damage = _0024jFB(_1.Damage),
			CurrHp = _1.CurrHp,
			MaxHp = _1.MaxHp
		};
	}

	public static ProTearlessGateDamageViewInfo _0024LFB(TearlessGateDamageViewInfo _1)
	{
		return new ProTearlessGateDamageViewInfo
		{
			Damage = _0024JFB(_1.Damage),
			CurrHp = _1.CurrHp,
			MaxHp = _1.MaxHp
		};
	}

	public static TearlessGateHealInfo _0024mFB(ProTearlessGateHealInfo _1)
	{
		return new TearlessGateHealInfo
		{
			HealHp = _1.HealHp,
			HealMaxHp = _1.HealMaxHp,
			SrcGrid = _0024ewb(_1.SrcGrid),
			DestGrid = _0024ewb(_1.DestGrid)
		};
	}

	public static ProTearlessGateHealInfo _0024MFB(TearlessGateHealInfo _1)
	{
		return new ProTearlessGateHealInfo
		{
			HealHp = _1.HealHp,
			HealMaxHp = _1.HealMaxHp,
			SrcGrid = _0024Ewb(_1.SrcGrid),
			DestGrid = _0024Ewb(_1.DestGrid)
		};
	}

	public static TearlessGateHealResultInfo _0024nFB(ProTearlessGateHealResultInfo _1)
	{
		TearlessGateHealResultInfo tearlessGateHealResultInfo = new TearlessGateHealResultInfo();
		tearlessGateHealResultInfo.ResultType = (TearlessGateResultType)_1.BasicResultInfo.ResultType;
		tearlessGateHealResultInfo.Pos = _0024ewb(_1.BasicResultInfo.Pos);
		foreach (ProTearlessGateHealViewInfo healViewInfo in _1.HealViewInfos)
		{
			tearlessGateHealResultInfo.HealViewInfos.Add(_0024oFB(healViewInfo));
		}
		return tearlessGateHealResultInfo;
	}

	public static ProTearlessGateHealResultInfo _0024NFB(TearlessGateHealResultInfo _1)
	{
		ProTearlessGateHealResultInfo proTearlessGateHealResultInfo = new ProTearlessGateHealResultInfo();
		proTearlessGateHealResultInfo.BasicResultInfo = _0024TfB(_1);
		foreach (TearlessGateHealViewInfo healViewInfo in _1.HealViewInfos)
		{
			proTearlessGateHealResultInfo.HealViewInfos.Add(_0024OFB(healViewInfo));
		}
		return proTearlessGateHealResultInfo;
	}

	public static TearlessGateHealViewInfo _0024oFB(ProTearlessGateHealViewInfo _1)
	{
		return new TearlessGateHealViewInfo
		{
			HealInfo = _0024mFB(_1.HealInfo),
			Hp = _1.Hp,
			MaxHp = _1.MaxHp
		};
	}

	public static ProTearlessGateHealViewInfo _0024OFB(TearlessGateHealViewInfo _1)
	{
		return new ProTearlessGateHealViewInfo
		{
			HealInfo = _0024MFB(_1.HealInfo),
			Hp = _1.Hp,
			MaxHp = _1.MaxHp
		};
	}

	public static TearlessGateFinishStatInfo _0024pFB(ProTearlessGateFinishStatInfo _1)
	{
		return new TearlessGateFinishStatInfo
		{
			TotalScore = _1.TotalScore,
			HighestLevelScore = _1.HighestLevelScore,
			KillMonsterScore = _1.KillMonsterScore,
			KillBossScore = _1.KillBossScore,
			CompleteEventScore = _1.CompleteEventScore,
			GotCurrencyScore = _1.GotCurrencyScore
		};
	}

	public static ProTearlessGateFinishStatInfo _0024PFB(TearlessGateFinishStatInfo _1)
	{
		return new ProTearlessGateFinishStatInfo
		{
			TotalScore = _1.TotalScore,
			HighestLevelScore = _1.HighestLevelScore,
			KillMonsterScore = _1.KillMonsterScore,
			KillBossScore = _1.KillBossScore,
			CompleteEventScore = _1.CompleteEventScore,
			GotCurrencyScore = _1.GotCurrencyScore
		};
	}

	public static TearlessGateMonsterBufChangeResultInfo _0024qFB(ProTearlessGateMonsterBufChangeResultInfo _1)
	{
		return new TearlessGateMonsterBufChangeResultInfo(_0024ewb(_1.BasicResultInfo.Pos))
		{
			IsAdd = _1.IsAdd,
			BufId = _1.BufId
		};
	}

	public static ProTearlessGateMonsterBufChangeResultInfo _0024QFB(TearlessGateMonsterBufChangeResultInfo _1)
	{
		return new ProTearlessGateMonsterBufChangeResultInfo
		{
			BasicResultInfo = _0024TfB(_1),
			IsAdd = _1.IsAdd,
			BufId = _1.BufId
		};
	}

	public static TearlessGateCurLevelBufChangeResultInfo _0024rFB(ProTearlessGateCurLevelBufChangeResultInfo _1)
	{
		return new TearlessGateCurLevelBufChangeResultInfo
		{
			IsAdd = _1.IsAdd,
			BufId = _1.BufId
		};
	}

	public static ProTearlessGateCurLevelBufChangeResultInfo _0024RFB(TearlessGateCurLevelBufChangeResultInfo _1)
	{
		return new ProTearlessGateCurLevelBufChangeResultInfo
		{
			IsAdd = _1.IsAdd,
			BufId = _1.BufId
		};
	}

	public static TianDiJourneyMilestoneItem _0024sFB(ProTianDiJourneyMilestoneItemInfo _1)
	{
		TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = null;
		switch (_1.MilestoneItemType)
		{
		case 2:
		{
			ProTianDiJourneyMilestoneOfArena proTianDiJourneyMilestoneOfArena = _0024VVb<ProTianDiJourneyMilestoneOfArena>(_1.ExtraInfo);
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
			ProTianDiJourneyMilestoneOfPeakArenaRank proTianDiJourneyMilestoneOfPeakArenaRank = _0024VVb<ProTianDiJourneyMilestoneOfPeakArenaRank>(_1.ExtraInfo);
			tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem_PeakArenaRank
			{
				Grade = proTianDiJourneyMilestoneOfPeakArenaRank.Grade,
				Score = proTianDiJourneyMilestoneOfPeakArenaRank.Score
			};
			break;
		}
		case 6:
		{
			ProTianDiJourneyMilestoneOfPeakArenaPlayoff proTianDiJourneyMilestoneOfPeakArenaPlayoff = _0024VVb<ProTianDiJourneyMilestoneOfPeakArenaPlayoff>(_1.ExtraInfo);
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
			ProTianDiJourneyMilestoneOfColloect proTianDiJourneyMilestoneOfColloect = _0024VVb<ProTianDiJourneyMilestoneOfColloect>(_1.ExtraInfo);
			tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem_Collect
			{
				CollectCount = proTianDiJourneyMilestoneOfColloect.CollectCount
			};
			break;
		}
		case 18:
		{
			ProTianDiJourneyMilestoneOfCliqueChallenge proTianDiJourneyMilestoneOfCliqueChallenge = _0024VVb<ProTianDiJourneyMilestoneOfCliqueChallenge>(_1.ExtraInfo);
			tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem_CliqueChallenge
			{
				CliqueType = proTianDiJourneyMilestoneOfCliqueChallenge.CliqueType,
				Mode = proTianDiJourneyMilestoneOfCliqueChallenge.Mode
			};
			break;
		}
		case 35:
		{
			ProTianDiJourneyMilestoneOfBotGame proTianDiJourneyMilestoneOfBotGame = _0024VVb<ProTianDiJourneyMilestoneOfBotGame>(_1.ExtraInfo);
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
		tianDiJourneyMilestoneItem.MilestoneItemType = (TianDiJourneyMilestoneType)_1.MilestoneItemType;
		tianDiJourneyMilestoneItem.ReachTime = new DateTime(_1.ReachTime);
		tianDiJourneyMilestoneItem.KeyId = _1.KeyId;
		tianDiJourneyMilestoneItem.Value = _1.Value;
		return tianDiJourneyMilestoneItem;
	}

	public static ProTianDiJourneyMilestoneItemInfo _0024SFB(TianDiJourneyMilestoneItem _1)
	{
		ProTianDiJourneyMilestoneItemInfo proTianDiJourneyMilestoneItemInfo = new ProTianDiJourneyMilestoneItemInfo();
		proTianDiJourneyMilestoneItemInfo.MilestoneItemType = (int)_1.MilestoneItemType;
		proTianDiJourneyMilestoneItemInfo.ReachTime = _1.ReachTime.Ticks;
		proTianDiJourneyMilestoneItemInfo.KeyId = _1.KeyId;
		proTianDiJourneyMilestoneItemInfo.Value = _1.Value;
		switch (_1.MilestoneItemType)
		{
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Arena_SeasonRecord:
		{
			TianDiJourneyMilestoneItem_ArenaRecord tianDiJourneyMilestoneItem_ArenaRecord = (TianDiJourneyMilestoneItem_ArenaRecord)_1;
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
			TianDiJourneyMilestoneItem_PeakArenaRank tianDiJourneyMilestoneItem_PeakArenaRank = (TianDiJourneyMilestoneItem_PeakArenaRank)_1;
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
			TianDiJourneyMilestoneItem_PeakArenaPlayOff tianDiJourneyMilestoneItem_PeakArenaPlayOff = (TianDiJourneyMilestoneItem_PeakArenaPlayOff)_1;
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
			TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = (TianDiJourneyMilestoneItem_Collect)_1;
			ProTianDiJourneyMilestoneOfColloect message3 = new ProTianDiJourneyMilestoneOfColloect
			{
				CollectCount = tianDiJourneyMilestoneItem_Collect.CollectCount
			};
			proTianDiJourneyMilestoneItemInfo.ExtraInfo = message3.ToByteArray();
			break;
		}
		case TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GamePlay_Clique:
		{
			TianDiJourneyMilestoneItem_CliqueChallenge tianDiJourneyMilestoneItem_CliqueChallenge = (TianDiJourneyMilestoneItem_CliqueChallenge)_1;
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
			TianDiJourneyMilestoneItem_BotGameSeason tianDiJourneyMilestoneItem_BotGameSeason = (TianDiJourneyMilestoneItem_BotGameSeason)_1;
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

	public static TianDiJourneyMilestoneRankQueryItem _0024tFB(ProTianDiJourneyMilestoneRankQueryItem _1)
	{
		return new TianDiJourneyMilestoneRankQueryItem
		{
			RankingListType = _1.RankingListType,
			KeyList = _1.KeyList,
			RetList = _1.RetList
		};
	}

	public static ProTianDiJourneyMilestoneRankQueryItem _0024TFB(TianDiJourneyMilestoneRankQueryItem _1)
	{
		return new ProTianDiJourneyMilestoneRankQueryItem
		{
			RankingListType = _1.RankingListType,
			KeyList = _1.KeyList,
			RetList = _1.RetList
		};
	}

	public static TianDiJourneyOperationalActivityHistory _0024uFB(ProTianDiJourneyActivityHistory _1)
	{
		return new TianDiJourneyOperationalActivityHistory
		{
			ActivityId = _1.ActivityId,
			StartTime = new DateTime(_1.StartTime),
			EndTime = new DateTime(_1.EndTime)
		};
	}

	public static ProTianDiJourneyActivityHistory _0024UFB(TianDiJourneyOperationalActivityHistory _1)
	{
		return new ProTianDiJourneyActivityHistory
		{
			ActivityId = _1.ActivityId,
			StartTime = _1.StartTime.Ticks,
			EndTime = _1.EndTime.Ticks
		};
	}

	public static TianDiJourneyClimbTowerRecord _0024vFB(ProTianDiJourneyClimbTowerRecord _1)
	{
		return new TianDiJourneyClimbTowerRecord
		{
			TowerId = _1.TowerId,
			MaxDifficulty = _1.MaxDifficulty
		};
	}

	public static ProTianDiJourneyClimbTowerRecord _0024VFB(TianDiJourneyClimbTowerRecord _1)
	{
		return new ProTianDiJourneyClimbTowerRecord
		{
			TowerId = _1.TowerId,
			MaxDifficulty = _1.MaxDifficulty
		};
	}

	public static TianDiJourneyAbyssChallengeHardItem _0024wFB(ProTianDiJourneyAbyssChallengeHardItem _1)
	{
		return new TianDiJourneyAbyssChallengeHardItem
		{
			IsNewHard = _1.IsNewHard,
			Round = _1.Round,
			LevelId = _1.LevelId,
			StartTime = new DateTime(_1.StartTime),
			EndTime = new DateTime(_1.EndTime),
			Score = _1.Score,
			Rank = _1.Rank
		};
	}

	public static ProTianDiJourneyAbyssChallengeHardItem _0024WFB(TianDiJourneyAbyssChallengeHardItem _1)
	{
		return new ProTianDiJourneyAbyssChallengeHardItem
		{
			IsNewHard = _1.IsNewHard,
			Round = _1.Round,
			LevelId = _1.LevelId,
			StartTime = _1.StartTime.Ticks,
			EndTime = _1.EndTime.Ticks,
			Score = _1.Score,
			Rank = _1.Rank
		};
	}

	public static TianDiJourneySBSectSeasonRecord _0024xFB(ProTianDiJourneySBSectSeasonRecord _1)
	{
		return new TianDiJourneySBSectSeasonRecord
		{
			Force = _1.Force,
			Rank = _1.Rank
		};
	}

	public static ProTianDiJourneySBSectSeasonRecord _0024XFB(TianDiJourneySBSectSeasonRecord _1)
	{
		return new ProTianDiJourneySBSectSeasonRecord
		{
			Force = _1.Force,
			Rank = _1.Rank
		};
	}

	public static TianDiJourneyGDTribulationBossRecord _0024yFB(ProTianDiJourneyGDTribulationBossRecord _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new TianDiJourneyGDTribulationBossRecord
		{
			EntryId = _1.EntryId,
			Score = _1.Score,
			Rank = _1.Rank,
			StartTime = new DateTime(_1.StartTime),
			EndTime = new DateTime(_1.EndTime)
		};
	}

	public static ProTianDiJourneyGDTribulationBossRecord _0024YFB(TianDiJourneyGDTribulationBossRecord _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProTianDiJourneyGDTribulationBossRecord
		{
			EntryId = _1.EntryId,
			Score = _1.Score,
			Rank = _1.Rank,
			StartTime = _1.StartTime.Ticks,
			EndTime = _1.EndTime.Ticks
		};
	}

	public static ProTianDiZhanJiEntryInfo _0024zFB(TianDiZhanJiEntryInfo _1)
	{
		return new ProTianDiZhanJiEntryInfo
		{
			Id = _1.Id,
			HistoryMaxScore = _1.HistoryMaxScore
		};
	}

	public static TianDiZhanJiEntryInfo _0024ZFB(ProTianDiZhanJiEntryInfo _1)
	{
		return new TianDiZhanJiEntryInfo
		{
			Id = _1.Id,
			HistoryMaxScore = _1.HistoryMaxScore
		};
	}

	public static ProTianDiZhanJiChallengeLevelInfo _0024agB(TianDiZhanJiChallengeLevelInfo _1)
	{
		ProTianDiZhanJiChallengeLevelInfo proTianDiZhanJiChallengeLevelInfo = new ProTianDiZhanJiChallengeLevelInfo();
		proTianDiZhanJiChallengeLevelInfo.Id = _1.Id;
		proTianDiZhanJiChallengeLevelInfo.Score = _1.Score;
		foreach (int affixId in _1.AffixIds)
		{
			proTianDiZhanJiChallengeLevelInfo.PickAffixIds.Add(affixId);
		}
		proTianDiZhanJiChallengeLevelInfo.BattleSceneLevel = _1.BattleSceneLevel;
		proTianDiZhanJiChallengeLevelInfo.DetailScoreInfo = _0024cgB(_1.DetailScoreInfo);
		return proTianDiZhanJiChallengeLevelInfo;
	}

	public static TianDiZhanJiChallengeLevelInfo _0024AgB(ProTianDiZhanJiChallengeLevelInfo _1)
	{
		TianDiZhanJiChallengeLevelInfo tianDiZhanJiChallengeLevelInfo = new TianDiZhanJiChallengeLevelInfo();
		tianDiZhanJiChallengeLevelInfo.Id = _1.Id;
		tianDiZhanJiChallengeLevelInfo.Score = _1.Score;
		foreach (int pickAffixId in _1.PickAffixIds)
		{
			tianDiZhanJiChallengeLevelInfo.AffixIds.Add(pickAffixId);
		}
		tianDiZhanJiChallengeLevelInfo.BattleSceneLevel = _1.BattleSceneLevel;
		tianDiZhanJiChallengeLevelInfo.DetailScoreInfo = _0024CgB(_1.DetailScoreInfo);
		return tianDiZhanJiChallengeLevelInfo;
	}

	public static ProTianDiZhanJiChallengeLevelCharacterScoreInfo _0024bgB(TianDiZhanJiChallengeLevelCharacterScoreInfo _1)
	{
		return new ProTianDiZhanJiChallengeLevelCharacterScoreInfo
		{
			CharacterId = _1.CharacterId,
			Turn = _1.Turn,
			Score = _1.Score
		};
	}

	public static TianDiZhanJiChallengeLevelCharacterScoreInfo _0024BgB(ProTianDiZhanJiChallengeLevelCharacterScoreInfo _1)
	{
		return new TianDiZhanJiChallengeLevelCharacterScoreInfo
		{
			CharacterId = _1.CharacterId,
			Turn = _1.Turn,
			Score = _1.Score
		};
	}

	public static ProTianDiZhanJiChallengeLevelDetailScoreInfo _0024cgB(TianDiZhanJiChallengeLevelDetailScoreInfo _1)
	{
		ProTianDiZhanJiChallengeLevelDetailScoreInfo proTianDiZhanJiChallengeLevelDetailScoreInfo = new ProTianDiZhanJiChallengeLevelDetailScoreInfo();
		foreach (TianDiZhanJiChallengeLevelCharacterScoreInfo characterScoreInfo in _1.CharacterScoreInfos)
		{
			proTianDiZhanJiChallengeLevelDetailScoreInfo.CharacterScoreInfos.Add(_0024bgB(characterScoreInfo));
		}
		proTianDiZhanJiChallengeLevelDetailScoreInfo.KillMonsterScore = _1.KillMonsterScore;
		proTianDiZhanJiChallengeLevelDetailScoreInfo.PickUpItemScore = _1.PickUpItemScore;
		return proTianDiZhanJiChallengeLevelDetailScoreInfo;
	}

	public static TianDiZhanJiChallengeLevelDetailScoreInfo _0024CgB(ProTianDiZhanJiChallengeLevelDetailScoreInfo _1)
	{
		TianDiZhanJiChallengeLevelDetailScoreInfo tianDiZhanJiChallengeLevelDetailScoreInfo = new TianDiZhanJiChallengeLevelDetailScoreInfo();
		foreach (ProTianDiZhanJiChallengeLevelCharacterScoreInfo characterScoreInfo in _1.CharacterScoreInfos)
		{
			tianDiZhanJiChallengeLevelDetailScoreInfo.CharacterScoreInfos.Add(_0024BgB(characterScoreInfo));
		}
		tianDiZhanJiChallengeLevelDetailScoreInfo.KillMonsterScore = _1.KillMonsterScore;
		tianDiZhanJiChallengeLevelDetailScoreInfo.PickUpItemScore = _1.PickUpItemScore;
		return tianDiZhanJiChallengeLevelDetailScoreInfo;
	}

	public static ULRBoxInfo _0024dgB(ProULRBoxInfo _1)
	{
		DateTime dateTime = new DateTime(_1.UnlockDate);
		return new ULRBoxInfo(_1.BoxId, dateTime, _1.ULRVersion);
	}

	public static ProULRBoxInfo _0024DgB(ULRBoxInfo _1)
	{
		return new ProULRBoxInfo
		{
			BoxId = _1.BoxId,
			UnlockDate = _1.UnlockDate.Ticks,
			ULRVersion = _1.ULRVersion
		};
	}

	public static ProVoteEntryInfo _0024egB(VoteEntryInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProVoteEntryInfo
		{
			Id = _1.Id,
			HasVotePoint = _1.HasVotePoint,
			VoteTime = _1.VoteTime
		};
	}

	public static VoteEntryInfo _0024EgB(ProVoteEntryInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new VoteEntryInfo
		{
			Id = _1.Id,
			HasVotePoint = _1.HasVotePoint,
			VoteTime = _1.VoteTime
		};
	}

	public static ProVoteResultInfo _0024fgB(VoteResultInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProVoteResultInfo proVoteResultInfo = new ProVoteResultInfo();
		if (_1.Options != null)
		{
			foreach (KeyValuePair<int, int> option in _1.Options)
			{
				proVoteResultInfo.Tions.Add(option.Key, option.Value);
			}
		}
		proVoteResultInfo.VoteId = _1.VoteId;
		return proVoteResultInfo;
	}

	public static VoteResultInfo _0024FgB(ProVoteResultInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		VoteResultInfo voteResultInfo = new VoteResultInfo();
		if (_1.Tions != null)
		{
			voteResultInfo.Options = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> tion in _1.Tions)
			{
				voteResultInfo.Options.Add(tion.Key, tion.Value);
			}
		}
		voteResultInfo.VoteId = _1.VoteId;
		return voteResultInfo;
	}

	public static RandomEvent _0024ggB(ProRandomEvent _1)
	{
		return new RandomEvent(_1.EventId)
		{
			WayPointId = _1.WayPointId,
			ExpiredTime = _1.ExpiredTime
		};
	}

	public static ProRandomEvent _0024GgB(RandomEvent _1)
	{
		return new ProRandomEvent
		{
			EventId = _1.EventId,
			WayPointId = _1.WayPointId,
			ExpiredTime = _1.ExpiredTime
		};
	}

	public static ProWorldInfo _0024hgB(WorldInfo _1)
	{
		return new ProWorldInfo
		{
			Id = _1.m_id,
			PlayerStayWayPointId = _1.m_playerStayWayPointId
		};
	}

	public static WorldInfo _0024HgB(ProWorldInfo _1)
	{
		return new WorldInfo(_1.Id)
		{
			m_playerStayWayPointId = _1.PlayerStayWayPointId
		};
	}

	public static WayPointChapterInfo _0024igB(ProWayPointChapterInfo _1)
	{
		return new WayPointChapterInfo
		{
			ChapterId = _1.ChapterId,
			IsCompleted = _1.IsCompleted,
			IsRewardReceived = _1.IsRewardReceived,
			OnceUnlock = _1.OnceUnlock
		};
	}

	public static ProWayPointChapterInfo _0024IgB(WayPointChapterInfo _1)
	{
		return new ProWayPointChapterInfo
		{
			ChapterId = _1.ChapterId,
			IsCompleted = _1.IsCompleted,
			IsRewardReceived = _1.IsRewardReceived,
			OnceUnlock = _1.OnceUnlock
		};
	}

	public static WorldWayPointEventInfo _0024jgB(ProWorldWayPointEventInfo _1)
	{
		return new WorldWayPointEventInfo(_1.EventId)
		{
			LastSelectIndex = (byte)_1.LastSelectIndex,
			SelectIndexMask = (byte)_1.SelectIndexMask,
			TotalCompletedTimes = _1.TotalCompletedTimes,
			DailyCompleteTimes = _1.DailyCompletesTimes,
			LastCompleteTime = new DateTime(_1.LastCompleteTime)
		};
	}

	public static ProWorldWayPointEventInfo _0024JgB(WorldWayPointEventInfo _1)
	{
		return new ProWorldWayPointEventInfo
		{
			EventId = _1.EventId,
			LastSelectIndex = _1.LastSelectIndex,
			SelectIndexMask = _1.SelectIndexMask,
			TotalCompletedTimes = _1.TotalCompletedTimes,
			DailyCompletesTimes = _1.DailyCompleteTimes,
			LastCompleteTime = _1.LastCompleteTime.Ticks
		};
	}

	public static WuDaoCupSectPassRecord _0024kgB(ProWuDaoCupSectPassRecord _1)
	{
		return new WuDaoCupSectPassRecord
		{
			SectId = _1.SectId,
			Difficulty = _1.Difficulty,
			ProsperityLevel = _1.ProsperityLevel
		};
	}

	public static ProWuDaoCupSectPassRecord _0024KgB(WuDaoCupSectPassRecord _1)
	{
		return new ProWuDaoCupSectPassRecord
		{
			SectId = _1.SectId,
			Difficulty = _1.Difficulty,
			ProsperityLevel = _1.ProsperityLevel
		};
	}

	public static RewardSlotKey _0024lgB(ProWuDaoCupRewardSlot _1)
	{
		return new RewardSlotKey
		{
			Difficulty = _1.Difficulty,
			ProsperityId = _1.ProsperityId
		};
	}

	public static ProWuDaoCupRewardSlot _0024LgB(RewardSlotKey _1)
	{
		return new ProWuDaoCupRewardSlot
		{
			Difficulty = _1.Difficulty,
			ProsperityId = _1.ProsperityId
		};
	}

	public static XiyouEventInfo _0024mgB(ProXiyouCommonEventInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		XiyouEventInfo result = null;
		switch ((XiyouEventType)_1.EventType)
		{
		case XiyouEventType.XiyouEventType_Choose:
		{
			ProXiyouChooseEventInfo chooseEventInfo = _1.ChooseEventInfo;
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
					Relic = _0024XgB(effectExtraInfo2.Relic)
				};
				effectExtraInfo.IntParams.AddRange(effectExtraInfo2.IntParams);
				xiyouChooseEventInfo.EffectExtraInfos.Add(effectExtraInfo);
			}
			result = xiyouChooseEventInfo;
			break;
		}
		case XiyouEventType.XiyouEventType_Shop:
		{
			ProXiyouShopEventInfo shopEventInfo = _1.ShopEventInfo;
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
					Relic = _0024XgB(shopItem.Relic)
				});
			}
			result = xiyouShopEventInfo;
			break;
		}
		case XiyouEventType.XiyouEventType_Reward:
		{
			ProXiyouRewardEventInfo rewardEventInfo = _1.RewardEventInfo;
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
					rewardItem.Relics.Add(_0024XgB(relic));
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
			ProXiyouBattleEventInfo battleEventInfo = _1.BattleEventInfo;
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

	public static ProXiyouCommonEventInfo _0024MgB(XiyouEventInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProXiyouCommonEventInfo proXiyouCommonEventInfo = new ProXiyouCommonEventInfo
		{
			EventType = (int)_1.EventType
		};
		ProXiyouEventInfo baseInfo = new ProXiyouEventInfo
		{
			EventId = _1.EventId,
			EventType = (int)_1.EventType
		};
		switch (_1.EventType)
		{
		case XiyouEventType.XiyouEventType_NormalBattle:
		case XiyouEventType.XiyouEventType_EliteBattle:
		case XiyouEventType.XiyouEventType_BossBattle:
			if (_1 is XiyouBattleEventInfo xiyouBattleEventInfo)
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
			if (!(_1 is XiyouChooseEventInfo xiyouChooseEventInfo))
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
					Relic = _0024xgB(effectExtraInfo.Relic)
				};
				proXiyouChooseEffectExtraInfo.IntParams.AddRange(effectExtraInfo.IntParams);
				proXiyouCommonEventInfo.ChooseEventInfo.EffectExtraInfos.Add(proXiyouChooseEffectExtraInfo);
			}
			break;
		case XiyouEventType.XiyouEventType_Shop:
			if (!(_1 is XiyouShopEventInfo xiyouShopEventInfo))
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
					Relic = _0024xgB(shopItem.Relic)
				});
			}
			break;
		case XiyouEventType.XiyouEventType_Reward:
			if (!(_1 is XiyouRewardEventInfo xiyouRewardEventInfo))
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
					proXiyouRewardEventItemInfo.Relics.Add(_0024xgB(relic));
				}
				proXiyouCommonEventInfo.RewardEventInfo.RewardItems.Add(proXiyouRewardEventItemInfo);
			}
			break;
		}
		return proXiyouCommonEventInfo;
	}

	public static XiyouWayPointInfo _0024ngB(ProXiyouWayPointInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new XiyouWayPointInfo
		{
			ConfId = _1.ConfId,
			Index = _1.Index,
			Type = (XiyouWayPointType)_1.Type,
			IsLevelPostEventComplete = _1.IsLevelPostEventComplete,
			EventInfo = _0024mgB(_1.CommonEventInfo)
		};
	}

	public static ProXiyouWayPointInfo _0024NgB(XiyouWayPointInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new ProXiyouWayPointInfo
		{
			ConfId = _1.ConfId,
			Index = _1.Index,
			Type = (int)_1.Type,
			IsLevelPostEventComplete = _1.IsLevelPostEventComplete,
			CommonEventInfo = _0024MgB(_1.EventInfo)
		};
	}

	public static XiyouMapInfo _0024ogB(ProXiyouMapInfo _1)
	{
		XiyouMapInfo xiyouMapInfo = new XiyouMapInfo();
		foreach (ProInt32List linkInfo in _1.LinkInfoList)
		{
			xiyouMapInfo.LinkInfoList.Add(_0024LYb(linkInfo));
		}
		foreach (ProInt32List wayPointGroupConfId in _1.WayPointGroupConfIdList)
		{
			xiyouMapInfo.WayPointGroupConfIdList.Add(_0024LYb(wayPointGroupConfId));
		}
		return xiyouMapInfo;
	}

	public static ProXiyouMapInfo _0024OgB(XiyouMapInfo _1)
	{
		ProXiyouMapInfo proXiyouMapInfo = new ProXiyouMapInfo();
		foreach (List<int> linkInfo in _1.LinkInfoList)
		{
			proXiyouMapInfo.LinkInfoList.Add(_0024lYb(linkInfo));
		}
		foreach (List<int> wayPointGroupConfId in _1.WayPointGroupConfIdList)
		{
			proXiyouMapInfo.WayPointGroupConfIdList.Add(_0024lYb(wayPointGroupConfId));
		}
		return proXiyouMapInfo;
	}

	public static XiyouCardShopInfo _0024pgB(ProXiyouCardShopInfo _1)
	{
		XiyouCardShopInfo xiyouCardShopInfo = new XiyouCardShopInfo
		{
			OpenedPackInfo = _0024rgB(_1.OpenedPackInfo),
			PackCoinCount = _1.PackCoinCount,
			CustomizeCardTimes = _1.CustomizeCardTimes
		};
		foreach (KeyValuePair<int, int> item in _1.PackId2Count)
		{
			xiyouCardShopInfo.PackId2Count.Add(item.Key, item.Value);
		}
		return xiyouCardShopInfo;
	}

	public static ProXiyouCardShopInfo _0024PgB(XiyouCardShopInfo _1)
	{
		ProXiyouCardShopInfo proXiyouCardShopInfo = new ProXiyouCardShopInfo
		{
			OpenedPackInfo = _0024RgB(_1.OpenedPackInfo),
			PackCoinCount = _1.PackCoinCount,
			CustomizeCardTimes = _1.CustomizeCardTimes
		};
		foreach (KeyValuePair<int, int> item in _1.PackId2Count)
		{
			proXiyouCardShopInfo.PackId2Count.Add(item.Key, item.Value);
		}
		return proXiyouCardShopInfo;
	}

	public static XiyouGameInfo _0024qgB(ProXiyouGameInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		XiyouGameInfo xiyouGameInfo = new XiyouGameInfo
		{
			GameConfId = _1.GameConfId,
			DifficultyConfId = _1.DifficultyConfId,
			Level = _1.Level,
			Gold = _1.Gold,
			IsFinish = _1.IsFinish,
			MonsterRefinerId = _1.MonsterRefinerId,
			CardGroupInfo = _0024BEB(_1.CardGroupInfo),
			CurWayPoint = _0024ngB(_1.CurWayPoint),
			MapInfo = _0024ogB(_1.MapInfo),
			CardShopInfo = _0024pgB(_1.CardShopInfo),
			RandomSeed = _1.RandomSeed,
			MosterRefinerCurHp = _1.MosterRefinerCurHp,
			MosterRefinerHpMax = _1.MosterRefinerHpMax
		};
		foreach (ProXiyouRelicInfo relicInfo in _1.RelicInfos)
		{
			xiyouGameInfo.RelicInfos.Add(_0024XgB(relicInfo));
		}
		xiyouGameInfo.FacultyIds.AddRange(_1.FacultyIds);
		xiyouGameInfo.SelectedWayPointIdxList.AddRange(_1.SelectedWayPointIdxList);
		xiyouGameInfo.CompletedWayPointIdList.AddRange(_1.CompletedWayPointIdList);
		foreach (int completeEventId in _1.CompleteEventIds)
		{
			xiyouGameInfo.CompleteEventIds.Add(completeEventId);
		}
		return xiyouGameInfo;
	}

	public static ProXiyouGameInfo _0024QgB(XiyouGameInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProXiyouGameInfo proXiyouGameInfo = new ProXiyouGameInfo
		{
			GameConfId = _1.GameConfId,
			DifficultyConfId = _1.DifficultyConfId,
			Level = _1.Level,
			Gold = _1.Gold,
			IsFinish = _1.IsFinish,
			MonsterRefinerId = _1.MonsterRefinerId,
			CardGroupInfo = _0024cEB(_1.CardGroupInfo),
			CurWayPoint = _0024NgB(_1.CurWayPoint),
			MapInfo = _0024OgB(_1.MapInfo),
			CardShopInfo = _0024PgB(_1.CardShopInfo),
			RandomSeed = _1.RandomSeed,
			MosterRefinerCurHp = _1.MosterRefinerCurHp,
			MosterRefinerHpMax = _1.MosterRefinerHpMax
		};
		foreach (XiyouRelicInfo relicInfo in _1.RelicInfos)
		{
			proXiyouGameInfo.RelicInfos.Add(_0024xgB(relicInfo));
		}
		proXiyouGameInfo.FacultyIds.AddRange(_1.FacultyIds);
		proXiyouGameInfo.SelectedWayPointIdxList.AddRange(_1.SelectedWayPointIdxList);
		proXiyouGameInfo.CompletedWayPointIdList.AddRange(_1.CompletedWayPointIdList);
		foreach (int completeEventId in _1.CompleteEventIds)
		{
			proXiyouGameInfo.CompleteEventIds.Add(completeEventId);
		}
		return proXiyouGameInfo;
	}

	public static XiyouOpenedCardPackInfo _0024rgB(ProXiyouOpenedCardPackInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		XiyouOpenedCardPackInfo xiyouOpenedCardPackInfo = new XiyouOpenedCardPackInfo();
		xiyouOpenedCardPackInfo.PackId = _1.PackId;
		xiyouOpenedCardPackInfo.SelectCount = _1.SelectCount;
		xiyouOpenedCardPackInfo.IsLucky = _1.IsLucky;
		xiyouOpenedCardPackInfo.PackCards.AddRange(_1.PackCards);
		return xiyouOpenedCardPackInfo;
	}

	public static ProXiyouOpenedCardPackInfo _0024RgB(XiyouOpenedCardPackInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProXiyouOpenedCardPackInfo proXiyouOpenedCardPackInfo = new ProXiyouOpenedCardPackInfo();
		proXiyouOpenedCardPackInfo.PackId = _1.PackId;
		proXiyouOpenedCardPackInfo.SelectCount = _1.SelectCount;
		proXiyouOpenedCardPackInfo.IsLucky = _1.IsLucky;
		proXiyouOpenedCardPackInfo.PackCards.AddRange(_1.PackCards);
		return proXiyouOpenedCardPackInfo;
	}

	public static ProXiyouWayPointBattleResultInfo _0024sgB(XiyouWayPointBattleResultInfo _1)
	{
		ProXiyouWayPointBattleResultInfo proXiyouWayPointBattleResultInfo = new ProXiyouWayPointBattleResultInfo();
		proXiyouWayPointBattleResultInfo.EventId = _1.EventId;
		proXiyouWayPointBattleResultInfo.IsWin = _1.IsWin;
		proXiyouWayPointBattleResultInfo.Rewards.AddRange(_0024oVb(_1.Rewards));
		proXiyouWayPointBattleResultInfo.AchievementIds.AddRange(_1.AchievementIds);
		proXiyouWayPointBattleResultInfo.MosterRefinerCurHp = _1.MosterRefinerCurHp;
		return proXiyouWayPointBattleResultInfo;
	}

	public static XiyouWayPointBattleResultInfo _0024SgB(ProXiyouWayPointBattleResultInfo _1)
	{
		XiyouWayPointBattleResultInfo xiyouWayPointBattleResultInfo = new XiyouWayPointBattleResultInfo();
		xiyouWayPointBattleResultInfo.EventId = _1.EventId;
		xiyouWayPointBattleResultInfo.IsWin = _1.IsWin;
		xiyouWayPointBattleResultInfo.Rewards.AddRange(_0024NVb(_1.Rewards));
		xiyouWayPointBattleResultInfo.AchievementIds.AddRange(_1.AchievementIds);
		xiyouWayPointBattleResultInfo.MosterRefinerCurHp = _1.MosterRefinerCurHp;
		return xiyouWayPointBattleResultInfo;
	}

	public static ProXiyouBossBattleResultInfo _0024tgB(XiyouBossBattleResultInfo _1)
	{
		ProXiyouBossBattleResultInfo proXiyouBossBattleResultInfo = new ProXiyouBossBattleResultInfo();
		proXiyouBossBattleResultInfo.GameRecordId = _1.GameRecordId;
		proXiyouBossBattleResultInfo.IsWin = _1.IsWin;
		proXiyouBossBattleResultInfo.Rewards.AddRange(_0024oVb(_1.Rewards));
		proXiyouBossBattleResultInfo.BattleDamage = _1.BattleDamage;
		proXiyouBossBattleResultInfo.DamageRewardId.AddRange(_1.DamageRewards);
		proXiyouBossBattleResultInfo.AchievementIds.AddRange(_1.AchievementIds);
		return proXiyouBossBattleResultInfo;
	}

	public static XiyouBossBattleResultInfo _0024TgB(ProXiyouBossBattleResultInfo _1)
	{
		XiyouBossBattleResultInfo xiyouBossBattleResultInfo = new XiyouBossBattleResultInfo();
		xiyouBossBattleResultInfo.GameRecordId = _1.GameRecordId;
		xiyouBossBattleResultInfo.IsWin = _1.IsWin;
		xiyouBossBattleResultInfo.Rewards.AddRange(_0024NVb(_1.Rewards));
		xiyouBossBattleResultInfo.BattleDamage = _1.BattleDamage;
		xiyouBossBattleResultInfo.DamageRewards.AddRange(_1.DamageRewardId);
		xiyouBossBattleResultInfo.AchievementIds.AddRange(_1.AchievementIds);
		return xiyouBossBattleResultInfo;
	}

	public static ProXiyouBossBattleInfo _0024ugB(XiyouBossBattleInfo _1)
	{
		return new ProXiyouBossBattleInfo
		{
			Id = _1.Id,
			DamageMax = _1.DamageMax
		};
	}

	public static XiyouBossBattleInfo _0024UgB(ProXiyouBossBattleInfo _1)
	{
		return new XiyouBossBattleInfo(_1.Id, _1.DamageMax);
	}

	public static ProXiyouBossInfo _0024vgB(XiyouBossInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProXiyouBossInfo proXiyouBossInfo = new ProXiyouBossInfo();
		proXiyouBossInfo.UnlockTime = _1.UnlockTime.Ticks;
		foreach (XiyouBossBattleInfo value in _1.BossBattleInfos.Values)
		{
			ProXiyouBossBattleInfo item = _0024ugB(value);
			proXiyouBossInfo.BossBattleInfos.Add(item);
		}
		return proXiyouBossInfo;
	}

	public static XiyouBossInfo _0024VgB(ProXiyouBossInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		XiyouBossInfo xiyouBossInfo = new XiyouBossInfo();
		xiyouBossInfo.UnlockTime = new DateTime(_1.UnlockTime);
		foreach (ProXiyouBossBattleInfo bossBattleInfo in _1.BossBattleInfos)
		{
			XiyouBossBattleInfo xiyouBossBattleInfo = _0024UgB(bossBattleInfo);
			xiyouBossInfo.BossBattleInfos.set_Item(xiyouBossBattleInfo.Id, xiyouBossBattleInfo);
		}
		return xiyouBossInfo;
	}

	public static ProXiyouGameRecordSaveInfo _0024wgB(XiyouGameRecordInfo _1)
	{
		ProXiyouGameRecordSaveInfo proXiyouGameRecordSaveInfo = new ProXiyouGameRecordSaveInfo();
		proXiyouGameRecordSaveInfo.DifficultyConfId = _1.DifficultyConfId;
		proXiyouGameRecordSaveInfo.GameConfId = _1.GameConfId;
		proXiyouGameRecordSaveInfo.CardGroup = _0024cEB(_1.CardGroupInfo);
		foreach (XiyouRelicInfo relicInfo in _1.RelicInfos)
		{
			proXiyouGameRecordSaveInfo.RelicInfos.Add(_0024xgB(relicInfo));
		}
		return proXiyouGameRecordSaveInfo;
	}

	public static XiyouGameRecordInfo _0024WgB(ProXiyouGameRecordSaveInfo _1)
	{
		XiyouGameRecordInfo xiyouGameRecordInfo = new XiyouGameRecordInfo(_0024BEB(_1.CardGroup));
		xiyouGameRecordInfo.DifficultyConfId = _1.DifficultyConfId;
		xiyouGameRecordInfo.GameConfId = _1.GameConfId;
		foreach (ProXiyouRelicInfo relicInfo in _1.RelicInfos)
		{
			xiyouGameRecordInfo.RelicInfos.Add(_0024XgB(relicInfo));
		}
		return xiyouGameRecordInfo;
	}

	public static ProXiyouRelicInfo _0024xgB(XiyouRelicInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProXiyouRelicInfo proXiyouRelicInfo = new ProXiyouRelicInfo();
		proXiyouRelicInfo.Id = _1.m_id;
		proXiyouRelicInfo.InsId = _1.m_insId;
		proXiyouRelicInfo.ParamsInt.AddRange(_1.m_paramsInt);
		return proXiyouRelicInfo;
	}

	public static XiyouRelicInfo _0024XgB(ProXiyouRelicInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		XiyouRelicInfo xiyouRelicInfo = new XiyouRelicInfo(_1.Id, _1.InsId);
		xiyouRelicInfo.m_paramsInt.AddRange(_1.ParamsInt);
		return xiyouRelicInfo;
	}

	public static XiyouGlobalInfo _0024ygB(ProXiyouGlobalInfo _1)
	{
		XiyouGlobalInfo xiyouGlobalInfo = new XiyouGlobalInfo();
		xiyouGlobalInfo.GameConfId = _1.GameConfId;
		xiyouGlobalInfo.HighestPassedLevel = _1.HighestPassedLevel;
		xiyouGlobalInfo.UnlockedInitRelicIds.AddRange(_1.UnlockedInitRelicIds);
		xiyouGlobalInfo.UnlockedInitMonsterRefinerIds.AddRange(_1.UnlockedInitMonsterRefinerIds);
		xiyouGlobalInfo.UnlockedCanByCardPackIds.AddRange(_1.UnlockedCanByCardPackIds);
		return xiyouGlobalInfo;
	}

	public static ProXiyouGlobalInfo _0024YgB(XiyouGlobalInfo _1)
	{
		ProXiyouGlobalInfo proXiyouGlobalInfo = new ProXiyouGlobalInfo();
		proXiyouGlobalInfo.GameConfId = _1.GameConfId;
		proXiyouGlobalInfo.HighestPassedLevel = _1.HighestPassedLevel;
		proXiyouGlobalInfo.UnlockedInitRelicIds.AddRange(_1.UnlockedInitRelicIds);
		proXiyouGlobalInfo.UnlockedInitMonsterRefinerIds.AddRange(_1.UnlockedInitMonsterRefinerIds);
		proXiyouGlobalInfo.UnlockedCanByCardPackIds.AddRange(_1.UnlockedCanByCardPackIds);
		return proXiyouGlobalInfo;
	}

	public static ProYunShanEntryInfo _0024zgB(YunShanEntryInfo _1)
	{
		ProYunShanEntryInfo proYunShanEntryInfo = new ProYunShanEntryInfo();
		proYunShanEntryInfo.Id = _1.Id;
		proYunShanEntryInfo.Level = _1.Level;
		proYunShanEntryInfo.Exp = _1.Exp;
		proYunShanEntryInfo.InstanceGeneratorId = _1.InstanceGeneratorId;
		proYunShanEntryInfo.ReceivedRewardAreas.AddRange(_1.ReceivedRewardAreas);
		foreach (KeyValuePair<int, YunShanActorInfo> actor in _1.Actors)
		{
			proYunShanEntryInfo.Actors.Add(_0024aGB(actor.Value));
		}
		foreach (KeyValuePair<int, YunShanGuardInfo> guard in _1.Guards)
		{
			proYunShanEntryInfo.Guards.Add(_0024bGB(guard.Value));
		}
		proYunShanEntryInfo.FinishedEvents.AddRange(_1.FinishedEvents);
		proYunShanEntryInfo.FinishedRepeats.AddRange(_1.FinishedRepeats);
		proYunShanEntryInfo.RefineDemonInfo = _0024eGB(_1.RefineDemonInfo);
		proYunShanEntryInfo.ClientData = _0024gGB(_1.ClientData);
		return proYunShanEntryInfo;
	}

	public static YunShanEntryInfo _0024ZgB(ProYunShanEntryInfo _1)
	{
		YunShanEntryInfo yunShanEntryInfo = new YunShanEntryInfo();
		yunShanEntryInfo.Id = _1.Id;
		yunShanEntryInfo.Level = _1.Level;
		yunShanEntryInfo.Exp = _1.Exp;
		yunShanEntryInfo.InstanceGeneratorId = _1.InstanceGeneratorId;
		foreach (int receivedRewardArea in _1.ReceivedRewardAreas)
		{
			yunShanEntryInfo.ReceivedRewardAreas.Add(receivedRewardArea);
		}
		foreach (ProYunShanActorInfo actor in _1.Actors)
		{
			YunShanActorInfo yunShanActorInfo = _0024AGB(actor);
			yunShanEntryInfo.Actors.Add(yunShanActorInfo.CharId, yunShanActorInfo);
		}
		foreach (ProYunShanGuardInfo guard in _1.Guards)
		{
			YunShanGuardInfo yunShanGuardInfo = _0024BGB(guard);
			yunShanEntryInfo.Guards.Add(yunShanGuardInfo.InstanceId, yunShanGuardInfo);
		}
		foreach (int finishedEvent in _1.FinishedEvents)
		{
			yunShanEntryInfo.FinishedEvents.Add(finishedEvent);
		}
		foreach (int finishedRepeat in _1.FinishedRepeats)
		{
			yunShanEntryInfo.FinishedRepeats.Add(finishedRepeat);
		}
		if (_1.RefineDemonInfo != null)
		{
			yunShanEntryInfo.RefineDemonInfo = _0024EGB(_1.RefineDemonInfo);
		}
		if (_1.ClientData != null)
		{
			yunShanEntryInfo.ClientData = _0024GGB(_1.ClientData);
		}
		return yunShanEntryInfo;
	}

	public static ProYunShanActorInfo _0024aGB(YunShanActorInfo _1)
	{
		ProYunShanActorInfo proYunShanActorInfo = new ProYunShanActorInfo();
		proYunShanActorInfo.CharId = _1.CharId;
		proYunShanActorInfo.CanUse = _1.CanUse;
		proYunShanActorInfo.Skills.AddRange(_1.Skills);
		proYunShanActorInfo.PassiveSkills.AddRange(_1.PassiveSkills);
		proYunShanActorInfo.Guards.AddRange(_1._0024snb());
		return proYunShanActorInfo;
	}

	public static YunShanActorInfo _0024AGB(ProYunShanActorInfo _1)
	{
		YunShanActorInfo yunShanActorInfo = new YunShanActorInfo();
		yunShanActorInfo.CharId = _1.CharId;
		yunShanActorInfo.CanUse = _1.CanUse;
		yunShanActorInfo.Skills.AddRange(_1.Skills);
		yunShanActorInfo.PassiveSkills.AddRange(_1.PassiveSkills);
		yunShanActorInfo._0024Rnb(_1.Guards);
		return yunShanActorInfo;
	}

	public static ProYunShanGuardInfo _0024bGB(YunShanGuardInfo _1)
	{
		return new ProYunShanGuardInfo
		{
			InstanceId = _1.InstanceId,
			ItemId = _1.ItemId
		};
	}

	public static YunShanGuardInfo _0024BGB(ProYunShanGuardInfo _1)
	{
		return new YunShanGuardInfo
		{
			InstanceId = _1.InstanceId,
			ItemId = _1.ItemId
		};
	}

	public static ProYunShanEventBattleParam _0024cGB(YunShanEventBattleParam _1)
	{
		return new ProYunShanEventBattleParam
		{
			Record = _0024YVb(_1.Record),
			StatisticsInfo = _0024CWb(_1.StatisticsInfo)
		};
	}

	public static YunShanEventBattleParam _0024CGB(ProYunShanEventBattleParam _1)
	{
		return new YunShanEventBattleParam
		{
			Record = _0024yVb(_1.Record),
			StatisticsInfo = _0024cWb(_1.StatisticsInfo)
		};
	}

	public static ProYunShanEventBattleResult _0024dGB(YunShanEventBattleResult _1)
	{
		return new ProYunShanEventBattleResult
		{
			IsWin = _1.IsWin
		};
	}

	public static YunShanEventBattleResult _0024DGB(ProYunShanEventBattleResult _1)
	{
		return new YunShanEventBattleResult
		{
			IsWin = _1.IsWin
		};
	}

	public static ProYunShanRefineDemonInfo _0024eGB(YunShanRefineDemonInfo _1)
	{
		ProYunShanRefineDemonInfo proYunShanRefineDemonInfo = new ProYunShanRefineDemonInfo();
		proYunShanRefineDemonInfo.BestRecordScore = _1.BestRecordScore;
		if (_1.CompletedFixOrders != null)
		{
			foreach (int completedFixOrder in _1.CompletedFixOrders)
			{
				proYunShanRefineDemonInfo.CompletedFixOrders.Add(completedFixOrder);
			}
		}
		return proYunShanRefineDemonInfo;
	}

	public static YunShanRefineDemonInfo _0024EGB(ProYunShanRefineDemonInfo _1)
	{
		YunShanRefineDemonInfo yunShanRefineDemonInfo = new YunShanRefineDemonInfo();
		yunShanRefineDemonInfo.BestRecordScore = _1.BestRecordScore;
		if (_1.CompletedFixOrders != null)
		{
			foreach (int completedFixOrder in _1.CompletedFixOrders)
			{
				yunShanRefineDemonInfo.CompletedFixOrders.Add(completedFixOrder);
			}
		}
		return yunShanRefineDemonInfo;
	}

	public static ProYunShanRefineDemonSingleGameStatistic _0024fGB(YunShanRefineDemonSingleGameStatistic _1)
	{
		if (_1 == null)
		{
			return null;
		}
		ProYunShanRefineDemonSingleGameStatistic proYunShanRefineDemonSingleGameStatistic = new ProYunShanRefineDemonSingleGameStatistic();
		proYunShanRefineDemonSingleGameStatistic.Score = _1.Score;
		proYunShanRefineDemonSingleGameStatistic.BonusOrderCount = _1.BonusOrderCount;
		proYunShanRefineDemonSingleGameStatistic.RandomOrderCount = _1.RandomOrderCount;
		if (_1.FixOrderList != null)
		{
			proYunShanRefineDemonSingleGameStatistic.CompleteFixOrders.AddRange(_1.FixOrderList);
		}
		return proYunShanRefineDemonSingleGameStatistic;
	}

	public static YunShanRefineDemonSingleGameStatistic _0024FGB(ProYunShanRefineDemonSingleGameStatistic _1)
	{
		if (_1 == null)
		{
			return null;
		}
		YunShanRefineDemonSingleGameStatistic yunShanRefineDemonSingleGameStatistic = new YunShanRefineDemonSingleGameStatistic();
		yunShanRefineDemonSingleGameStatistic.Score = _1.Score;
		yunShanRefineDemonSingleGameStatistic.BonusOrderCount = _1.BonusOrderCount;
		yunShanRefineDemonSingleGameStatistic.RandomOrderCount = _1.RandomOrderCount;
		if (_1.CompleteFixOrders != null)
		{
			yunShanRefineDemonSingleGameStatistic.FixOrderList.AddRange(_1.CompleteFixOrders);
		}
		return yunShanRefineDemonSingleGameStatistic;
	}

	public static ProYunShanClientData _0024gGB(YunShanClientData _1)
	{
		ProYunShanClientData proYunShanClientData = new ProYunShanClientData();
		proYunShanClientData.TeamLevel = _1.TeamLevel;
		proYunShanClientData.TeamExp = _1.TeamExp;
		proYunShanClientData.TeamMemberList.AddRange(_1.TeamMemberList);
		return proYunShanClientData;
	}

	public static YunShanClientData _0024GGB(ProYunShanClientData _1)
	{
		if (_1 == null)
		{
			return null;
		}
		YunShanClientData yunShanClientData = new YunShanClientData();
		yunShanClientData.TeamLevel = _1.TeamLevel;
		yunShanClientData.TeamExp = _1.TeamExp;
		yunShanClientData.TeamMemberList.AddRange(_1.TeamMemberList);
		return yunShanClientData;
	}
}
