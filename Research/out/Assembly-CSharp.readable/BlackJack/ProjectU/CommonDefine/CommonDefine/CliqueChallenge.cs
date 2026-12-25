using System;
using System.Collections.Generic;
using System.ComponentModel;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class CliqueChallenge : ICliqueChallenge
{
	public class CliqueChallengeBuilder
	{
		private readonly CliqueChallenge m_cliqueChallenge;

		public CliqueChallengeBuilder()
		{
			m_cliqueChallenge = new CliqueChallenge();
		}

		public CliqueChallenge BuildDefault()
		{
			m_cliqueChallenge.EntryInfos = new Dictionary<CliqueChallengeCliqueType, CliqueChallengeEntryInfo>();
			m_cliqueChallenge.HighestScore = new Dictionary<CliqueChallengeCliqueType, int>();
			m_cliqueChallenge.AlreadyPassNormalLevelInfos = new Dictionary<CliqueChallengeCliqueType, int>();
			m_cliqueChallenge.AlreadyPassChallengeLevelInfos = new Dictionary<CliqueChallengeCliqueType, int>();
			m_cliqueChallenge.LevelId2Events = new Dictionary<int, CliqueChallengeEventInfo>();
			m_cliqueChallenge.SendNormalFirstRewardIds = new HashSet<int>();
			return m_cliqueChallenge;
		}

		public CliqueChallengeBuilder BuildPassedNormalLevelInfos(Dictionary<CliqueChallengeCliqueType, int> p1)
		{
			m_cliqueChallenge.AlreadyPassNormalLevelInfos = new Dictionary<CliqueChallengeCliqueType, int>(p1);
			return this;
		}

		public CliqueChallengeBuilder BuildPassedChallengeLevelInfos(Dictionary<CliqueChallengeCliqueType, int> p1)
		{
			m_cliqueChallenge.AlreadyPassChallengeLevelInfos = new Dictionary<CliqueChallengeCliqueType, int>(p1);
			return this;
		}

		public CliqueChallengeBuilder BuildLevelId2Events(Dictionary<int, CliqueChallengeEventInfo> p1)
		{
			m_cliqueChallenge.LevelId2Events = new Dictionary<int, CliqueChallengeEventInfo>(p1);
			return this;
		}

		public CliqueChallengeBuilder BuildTodayUsedSweepTimes(int p1)
		{
			m_cliqueChallenge.TodayUsedSweepTimes = p1;
			return this;
		}

		public CliqueChallengeBuilder BuildTodayUsedCollectTimes(int p1)
		{
			m_cliqueChallenge.TodayUsedCollectTimes = p1;
			return this;
		}

		public CliqueChallengeBuilder BuildLeftSweepTimes(int p1)
		{
			m_cliqueChallenge.LeftSweepTimes = p1;
			return this;
		}

		public CliqueChallengeBuilder BuildLeftCollectTimes(int p1)
		{
			m_cliqueChallenge.LeftCollectTimes = p1;
			return this;
		}

		public CliqueChallengeBuilder BuildCurWeekEventEditTimes(int p1)
		{
			m_cliqueChallenge.CurWeekEventEditTimes = p1;
			return this;
		}

		public CliqueChallengeBuilder BuildChallengeHighestScore(Dictionary<CliqueChallengeCliqueType, int> p1)
		{
			m_cliqueChallenge.HighestScore = new Dictionary<CliqueChallengeCliqueType, int>(p1);
			return this;
		}

		public CliqueChallengeBuilder BuildEntryInfo(IDictionary<CliqueChallengeCliqueType, CliqueChallengeEntryInfo> p1)
		{
			m_cliqueChallenge.EntryInfos = new Dictionary<CliqueChallengeCliqueType, CliqueChallengeEntryInfo>(p1);
			return this;
		}

		public CliqueChallengeBuilder BuildAccumulateSweepTimes(int p1)
		{
			m_cliqueChallenge.AccumulateSweepTimes = p1;
			return this;
		}

		public CliqueChallengeBuilder BuildAccumulateCollectTimes(int p1)
		{
			m_cliqueChallenge.AccumulateCollectTimes = p1;
			return this;
		}

		public CliqueChallengeBuilder BuildSendNormalFirstRewardIds(List<int> p1)
		{
			m_cliqueChallenge.SendNormalFirstRewardIds = new HashSet<int>(p1);
			return this;
		}

		public CliqueChallenge FinalBuild()
		{
			return m_cliqueChallenge;
		}
	}

	private Action m_onUpdate;

	private Action<CliqueChallengeCliqueType> m_onLeaderboardUpdate;

	public Dictionary<CliqueChallengeCliqueType, int> AlreadyPassNormalLevelInfos { get; private set; }

	public Dictionary<CliqueChallengeCliqueType, int> AlreadyPassChallengeLevelInfos { get; private set; }

	public Dictionary<int, CliqueChallengeEventInfo> LevelId2Events { get; private set; }

	public Dictionary<CliqueChallengeCliqueType, int> HighestScore { get; private set; }

	public Dictionary<CliqueChallengeCliqueType, CliqueChallengeEntryInfo> EntryInfos { get; private set; }

	[DefaultValue(0)]
	public int AccumulateSweepTimes { get; private set; }

	[DefaultValue(0)]
	public int TodayUsedSweepTimes { get; private set; }

	public int LeftSweepTimes { get; private set; }

	[DefaultValue(0)]
	public int AccumulateCollectTimes { get; private set; }

	[DefaultValue(0)]
	public int TodayUsedCollectTimes { get; private set; }

	public int LeftCollectTimes { get; private set; }

	[DefaultValue(0)]
	public int CurWeekEventEditTimes { get; private set; }

	public HashSet<int> SendNormalFirstRewardIds { get; private set; }

	private CliqueChallenge()
	{
	}

	public int GetCurWeekLeftEventEditTimes()
	{
		return GetEventEditTimesWeeklyLimitCount() - CurWeekEventEditTimes;
	}

	public int GetEventEditTimesWeeklyLimitCount()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CliqueChallengeEventEditTimesWeeklyLimit);
	}

	public bool CanNormalSweepTriggerRarityDrop(Random p1, int p2)
	{
		int sweapRareDropRate = GetCurrentLevelConfInfoByCliqueType((CliqueChallengeCliqueType)p2).SweapRareDropRate;
		return p1.Next(1, 10001) <= sweapRareDropRate;
	}

	public int GetNormalSweepRarityDropId(int p1)
	{
		return GetCurrentLevelConfInfoByCliqueType((CliqueChallengeCliqueType)p1).SweapRareDropId;
	}

	public ConfigDataCliqueChallengeLevelInfo GetCurLevelInfo(CliqueChallengeCliqueType p1, CliqueChallengeMode p2)
	{
		Dictionary<CliqueChallengeCliqueType, int> passDictByMode = GetPassDictByMode(p2);
		if (passDictByMode == null)
		{
			return null;
		}
		if (!passDictByMode.ContainsKey(p1))
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(passDictByMode.get_Item(p1));
	}

	public ConfigDataCliqueChallengeLevelInfo GetNextLevelInfo(CliqueChallengeCliqueType p1, CliqueChallengeMode p2)
	{
		Dictionary<CliqueChallengeCliqueType, int> passDictByMode = GetPassDictByMode(p2);
		if (passDictByMode == null)
		{
			return null;
		}
		if (!passDictByMode.ContainsKey(p1))
		{
			return ConfigDataLoader.Instance.GetCliqueChallengeNextLevelInfo(p2, p1, 0);
		}
		return ConfigDataLoader.Instance.GetCliqueChallengeNextLevelInfo(p2, p1, passDictByMode.get_Item(p1));
	}

	public bool IsEventComplete(int p1)
	{
		if (!LevelId2Events.TryGetValue(p1, out var value))
		{
			return false;
		}
		return value.IsComplete;
	}

	public HashSet<int> GetOccupiedCharIds(CliqueChallengeCliqueType p1, HashSet<int> p2 = null)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, CliqueChallengeEventInfo> levelId2Event in LevelId2Events)
		{
			CliqueChallengeEventInfo value = levelId2Event.Value;
			if (value == null || value.CliqueType != p1 || (p2 != null && p2.Contains(levelId2Event.Key)))
			{
				continue;
			}
			foreach (int charId in value.CharIds)
			{
				hashSet.Add(charId);
			}
		}
		return hashSet;
	}

	public bool IsNormalSweepMaterialContainerIdxValid(int p1, int p2)
	{
		if (p2 < 0)
		{
			return false;
		}
		return GetCurrentLevelConfInfoByCliqueType((CliqueChallengeCliqueType)p1).SweepDropList.Count > p2;
	}

	public int GetNormalSweepDropIdByCliqueType(int p1, int p2)
	{
		return GetCurrentLevelConfInfoByCliqueType((CliqueChallengeCliqueType)p1).SweepDropList.get_Item(p2);
	}

	public int GetSweepNormalLevelNeedEnergy(int p1)
	{
		ConfigDataCliqueChallengeLevelInfo currentLevelConfInfoByCliqueType = GetCurrentLevelConfInfoByCliqueType((CliqueChallengeCliqueType)p1);
		Debug.Assert(currentLevelConfInfoByCliqueType != null, "confInfo == null, type " + p1);
		return currentLevelConfInfoByCliqueType.SweepEnergyCost;
	}

	public bool CheckCharIdsValid(CliqueChallengeCliqueType p1, List<int> p2)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, CliqueChallengeEventInfo> levelId2Event in LevelId2Events)
		{
			CliqueChallengeEventInfo value = levelId2Event.Value;
			if (value == null || value.CliqueType != p1)
			{
				continue;
			}
			foreach (int charId in value.CharIds)
			{
				hashSet.Add(charId);
			}
		}
		foreach (int item in p2)
		{
			if (hashSet.Contains(item))
			{
				return false;
			}
			hashSet.Add(item);
		}
		return true;
	}

	public List<int> GetCliqueChallengeBannedCharIds(CliqueChallengeCliqueType p1)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, CliqueChallengeEventInfo> levelId2Event in LevelId2Events)
		{
			CliqueChallengeEventInfo value = levelId2Event.Value;
			if (value != null && value.CliqueType == p1)
			{
				list.AddRange(value.CharIds);
			}
		}
		return list;
	}

	public int GetCliqueChallengeHighestScoreByCliqueType(CliqueChallengeCliqueType p1, bool p2)
	{
		CliqueChallengeEntryInfo value = null;
		if (!EntryInfos.TryGetValue(p1, out value))
		{
			return 0;
		}
		CliqueChallengeScoreInfoFacade cliqueChallengeScoreInfoFacade = null;
		cliqueChallengeScoreInfoFacade = ((!p2) ? value.BestResult : value.EnergyBestResult);
		if (cliqueChallengeScoreInfoFacade == null)
		{
			return 0;
		}
		if (cliqueChallengeScoreInfoFacade.Summary == null)
		{
			return 0;
		}
		return cliqueChallengeScoreInfoFacade.Summary.Score(cliqueChallengeScoreInfoFacade.ChallengeHighestScoreLevelInfos.Count);
	}

	public Dictionary<CliqueChallengeCliqueType, int> GetPassDictByMode(CliqueChallengeMode p1)
	{
		return p1 switch
		{
			CliqueChallengeMode.CliqueChallengeMode_Normal => AlreadyPassNormalLevelInfos, 
			CliqueChallengeMode.CliqueChallengeMode_Challenge => AlreadyPassChallengeLevelInfos, 
			_ => null, 
		};
	}

	public int GetPassOrSweepLevelNeedEnergyValByLevelConfId(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p1)?.EnergyCost ?? 0;
	}

	public CliqueChallengeEventInfo GetCliqueChallengeEventInfo(int p1)
	{
		if (!LevelId2Events.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	public bool IsLevelValid(int p1, out bool p2)
	{
		p2 = false;
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p1);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			return false;
		}
		Dictionary<CliqueChallengeCliqueType, int> passDictByMode = GetPassDictByMode(CliqueChallengeHelper.GetModeByLevelType(configDataCliqueChallengeLevelInfo.LevelType));
		if (passDictByMode == null)
		{
			return false;
		}
		if (!passDictByMode.ContainsKey(configDataCliqueChallengeLevelInfo.CliqueType))
		{
			if (configDataCliqueChallengeLevelInfo.Level == 1)
			{
				p2 = true;
				return true;
			}
			return false;
		}
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(passDictByMode.get_Item(configDataCliqueChallengeLevelInfo.CliqueType));
		if (configDataCliqueChallengeLevelInfo2 == null)
		{
			return false;
		}
		if (configDataCliqueChallengeLevelInfo.Level > configDataCliqueChallengeLevelInfo2.Level + 1)
		{
			return false;
		}
		p2 = configDataCliqueChallengeLevelInfo.Level == configDataCliqueChallengeLevelInfo2.Level + 1;
		return true;
	}

	public bool IsUnlockChallengeMode(CliqueChallengeCliqueType p1)
	{
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo((int)p1);
		if (configDataCliqueChallengeCliqueInfo == null)
		{
			return false;
		}
		if (!AlreadyPassNormalLevelInfos.ContainsKey(p1))
		{
			return configDataCliqueChallengeCliqueInfo.ChallengeModeUnlockLevelId <= 0;
		}
		return AlreadyPassNormalLevelInfos.get_Item(p1) >= configDataCliqueChallengeCliqueInfo.ChallengeModeUnlockLevelId;
	}

	public List<int> GetAllCompleteEventIds()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, CliqueChallengeEventInfo> levelId2Event in LevelId2Events)
		{
			CliqueChallengeEventInfo value = levelId2Event.Value;
			if (value != null && value.IsComplete)
			{
				ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(value.LevelId);
				if (configDataCliqueChallengeLevelInfo != null)
				{
					list.Add(configDataCliqueChallengeLevelInfo.EventId);
				}
			}
		}
		return list;
	}

	public bool IsLevelAlreayFirstPass(int p1)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p1);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			return false;
		}
		Dictionary<CliqueChallengeCliqueType, int> passDictByMode = GetPassDictByMode(CliqueChallengeHelper.GetModeByLevelType(configDataCliqueChallengeLevelInfo.LevelType));
		if (passDictByMode == null)
		{
			return false;
		}
		if (!passDictByMode.ContainsKey(configDataCliqueChallengeLevelInfo.CliqueType))
		{
			return false;
		}
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(passDictByMode.get_Item(configDataCliqueChallengeLevelInfo.CliqueType));
		if (configDataCliqueChallengeLevelInfo2 == null)
		{
			return false;
		}
		return configDataCliqueChallengeLevelInfo.Level <= configDataCliqueChallengeLevelInfo2.Level;
	}

	public void GmUnlockChallengeLevel(int p1)
	{
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(p1);
		if (AlreadyPassNormalLevelInfos.ContainsKey((CliqueChallengeCliqueType)p1))
		{
			AlreadyPassNormalLevelInfos.set_Item((CliqueChallengeCliqueType)p1, configDataCliqueChallengeCliqueInfo.ChallengeModeUnlockLevelId);
		}
		else
		{
			AlreadyPassNormalLevelInfos.Add((CliqueChallengeCliqueType)p1, configDataCliqueChallengeCliqueInfo.ChallengeModeUnlockLevelId);
		}
		SetDirty();
	}

	public void GmSetAccumulateSweepTimes(int p1)
	{
		AccumulateSweepTimes = p1;
		SetDirty();
	}

	public void GmSetAccumulateCollectTimes(int p1)
	{
		AccumulateCollectTimes = p1;
		SetDirty();
	}

	public void GmSetCollectTimes(int p1)
	{
		LeftCollectTimes = p1;
		SetDirty();
	}

	public void GmSetSweepTimes(int p1)
	{
		LeftSweepTimes = p1;
		SetDirty();
	}

	public void GmUnlockAllEventLevels(int p1)
	{
		foreach (KeyValuePair<int, ConfigDataCliqueChallengeLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeLevelInfo())
		{
			if (item.Value.LevelType == CliqueChallengeLevelType.CliqueChallengeLevelType_NormalEvent && item.Value.CliqueType == (CliqueChallengeCliqueType)p1 && !LevelId2Events.ContainsKey(item.Key))
			{
				LevelId2Events.Add(item.Key, new CliqueChallengeEventInfo
				{
					CliqueType = item.Value.CliqueType,
					LevelId = item.Key
				});
			}
		}
		SetDirty();
	}

	public void GmSetLevel(CliqueChallengeMode p1, CliqueChallengeCliqueType p2, int p3)
	{
		Dictionary<CliqueChallengeCliqueType, int> passDictByMode = GetPassDictByMode(p1);
		if (passDictByMode == null)
		{
			return;
		}
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p3);
		if (configDataCliqueChallengeLevelInfo != null && configDataCliqueChallengeLevelInfo.CliqueType == p2 && p1 == CliqueChallengeHelper.GetModeByLevelType(configDataCliqueChallengeLevelInfo.LevelType))
		{
			if (!passDictByMode.ContainsKey(p2))
			{
				passDictByMode.Add(p2, p3);
			}
			else
			{
				passDictByMode.set_Item(p2, p3);
			}
			SetDirty();
		}
	}

	public void GmSetEventEditTimes(int p1)
	{
		CurWeekEventEditTimes = p1;
		SetDirty();
	}

	public void RegEventOnUpdate(Action p1)
	{
		m_onUpdate = (Action)Delegate.Combine(m_onUpdate, p1);
	}

	public void RegEventOnLeaderboardUpdate(Action<CliqueChallengeCliqueType> p1)
	{
		m_onLeaderboardUpdate = (Action<CliqueChallengeCliqueType>)Delegate.Combine(m_onLeaderboardUpdate, p1);
	}

	public void ResetSweepAndCollectTimes(int p1, int p2)
	{
		LeftSweepTimes = p1;
		LeftCollectTimes = p2;
		TodayUsedSweepTimes = int.MinValue;
		TodayUsedCollectTimes = int.MinValue;
		SetDirty();
	}

	public void ResetCollectTimes(int p1)
	{
		LeftCollectTimes = p1;
		TodayUsedCollectTimes = int.MinValue;
		SetDirty();
	}

	public int IncCollectTimesByActivity(int p1)
	{
		LeftCollectTimes += p1;
		SetDirty();
		return LeftCollectTimes;
	}

	public void OnDailyRefresh(int p1, int p2)
	{
		LeftSweepTimes += p1;
		LeftCollectTimes += p2;
		SetDirty();
	}

	public void ResetWeeklyLimitStatus()
	{
		CurWeekEventEditTimes = 0;
		SetDirty();
	}

	public void AfterFirstPass(CliqueChallengeMode p1, CliqueChallengeCliqueType p2, int p3)
	{
		Dictionary<CliqueChallengeCliqueType, int> passDictByMode = GetPassDictByMode(p1);
		if (passDictByMode != null)
		{
			if (!passDictByMode.ContainsKey(p2))
			{
				passDictByMode.Add(p2, p3);
			}
			else
			{
				passDictByMode.set_Item(p2, p3);
			}
		}
		SetDirty();
	}

	public void TryUpdateChallengeScore(int p1, int p2, IEnumerable<CharSimpleInfo> p3, bool p4)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p1);
		if (configDataCliqueChallengeLevelInfo == null || configDataCliqueChallengeLevelInfo.LevelType != CliqueChallengeLevelType.CliqueChallengeLevelType_ChallengeBattle)
		{
			return;
		}
		CliqueChallengeCliqueType cliqueType = configDataCliqueChallengeLevelInfo.CliqueType;
		CliqueChallengeLevelInfo cliqueChallengeLevelInfo = new CliqueChallengeLevelInfo
		{
			RoundNum = p2,
			Id = p1
		};
		cliqueChallengeLevelInfo.UsedCharSimpleInfos.AddRange(p3);
		CliqueChallengeScoreInfoFacade cliqueChallengeScoreInfoFacade = null;
		if (EntryInfos.ContainsKey(cliqueType))
		{
			cliqueChallengeScoreInfoFacade = (p4 ? EntryInfos.get_Item(cliqueType).EnergyBestResult : EntryInfos.get_Item(cliqueType).BestResult);
			List<CliqueChallengeLevelInfo> challengeHighestScoreLevelInfos = cliqueChallengeScoreInfoFacade.ChallengeHighestScoreLevelInfos;
			CliqueChallengeLevelInfo cliqueChallengeLevelInfo2 = challengeHighestScoreLevelInfos.Find((CliqueChallengeLevelInfo cliqueChallengeLevelInfo3) => cliqueChallengeLevelInfo3.Id == p1);
			int num = 0;
			int num2 = 0;
			if (cliqueChallengeLevelInfo2 != null)
			{
				if (cliqueChallengeLevelInfo2.RoundNum > cliqueChallengeLevelInfo.RoundNum)
				{
					num = cliqueChallengeLevelInfo2.RoundNum;
					cliqueChallengeLevelInfo2.RoundNum = cliqueChallengeLevelInfo.RoundNum;
					cliqueChallengeLevelInfo2.UsedCharSimpleInfos = cliqueChallengeLevelInfo.UsedCharSimpleInfos;
					num2 = cliqueChallengeLevelInfo.RoundNum;
				}
			}
			else
			{
				challengeHighestScoreLevelInfos.Add(cliqueChallengeLevelInfo);
				num2 = cliqueChallengeLevelInfo.RoundNum;
			}
			CliqueChallengeScoreInfoSummary summary = cliqueChallengeScoreInfoFacade.Summary;
			summary.AccumulateRoundCount -= num;
			summary.AccumulateRoundCount += num2;
			ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(summary.HighestPassLevelId);
			if (configDataCliqueChallengeLevelInfo2 == null)
			{
				summary.HighestPassLevelId = p1;
			}
			else if (configDataCliqueChallengeLevelInfo2.Level < cliqueChallengeLevelInfo.ConfLevelInfo.Level)
			{
				summary.HighestPassLevelId = p1;
			}
			if (EntryInfos.get_Item(cliqueType).LevelInfos.TryGetValue(p1, out var value))
			{
				if (value.ConfLevelInfo == null || value.ConfLevelInfo.Level < cliqueChallengeLevelInfo.ConfLevelInfo.Level)
				{
					EntryInfos.get_Item(cliqueType).LevelInfos.set_Item(p1, cliqueChallengeLevelInfo);
				}
			}
			else
			{
				EntryInfos.get_Item(cliqueType).LevelInfos.set_Item(p1, cliqueChallengeLevelInfo);
			}
		}
		else
		{
			EntryInfos.set_Item(cliqueType, new CliqueChallengeEntryInfo());
			cliqueChallengeScoreInfoFacade = (p4 ? EntryInfos.get_Item(cliqueType).EnergyBestResult : EntryInfos.get_Item(cliqueType).BestResult);
			CliqueChallengeScoreInfoSummary summary2 = cliqueChallengeScoreInfoFacade.Summary;
			summary2.AccumulateRoundCount += cliqueChallengeLevelInfo.RoundNum;
			summary2.HighestPassLevelId = p1;
			cliqueChallengeScoreInfoFacade.ChallengeHighestScoreLevelInfos.Add(cliqueChallengeLevelInfo);
			EntryInfos.get_Item(cliqueType).LevelInfos.set_Item(p1, cliqueChallengeLevelInfo);
		}
		cliqueChallengeScoreInfoFacade.ChallengeHighestScoreLevelInfos.Sort((CliqueChallengeLevelInfo cliqueChallengeLevelInfo3, CliqueChallengeLevelInfo cliqueChallengeLevelInfo4) =>
		{
			ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo3 = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(cliqueChallengeLevelInfo3.Id);
			ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo4 = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(cliqueChallengeLevelInfo4.Id);
			return configDataCliqueChallengeLevelInfo3.Level - configDataCliqueChallengeLevelInfo4.Level;
		});
		SetDirty();
		SetLeaderboardDirty(cliqueType);
	}

	public void AfterCompleteEvent(CliqueChallengeEventInfo p1)
	{
		if (!LevelId2Events.ContainsKey(p1.LevelId))
		{
			LevelId2Events.Add(p1.LevelId, p1);
		}
		else
		{
			LevelId2Events.set_Item(p1.LevelId, p1);
		}
		if (!AlreadyPassNormalLevelInfos.ContainsKey(p1.CliqueType))
		{
			AlreadyPassNormalLevelInfos.Add(p1.CliqueType, p1.LevelId);
		}
		else
		{
			AlreadyPassNormalLevelInfos.set_Item(p1.CliqueType, p1.LevelId);
		}
		SetDirty();
	}

	public void AfterUpdateEvents(List<CliqueChallengeEventInfo> p1)
	{
		foreach (CliqueChallengeEventInfo item in p1)
		{
			if (!LevelId2Events.ContainsKey(item.LevelId))
			{
				LevelId2Events.Add(item.LevelId, item);
			}
			else
			{
				LevelId2Events.set_Item(item.LevelId, item);
			}
		}
		CurWeekEventEditTimes++;
		SetDirty();
	}

	public void AfterSweep(bool p1)
	{
		LeftSweepTimes--;
		if (p1)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CliqueAccumulateSweepRewardTimes);
			AccumulateSweepTimes++;
			AccumulateSweepTimes %= configDataConfigableConstInt;
		}
		SetDirty();
	}

	public void AfterCollect(bool p1)
	{
		LeftCollectTimes--;
		if (p1)
		{
			AccumulateCollectTimes++;
			AccumulateCollectTimes %= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CliqueAccumulateCollectRewardTimes);
		}
		SetDirty();
	}

	public void SetDirty()
	{
		if (m_onUpdate != null)
		{
			m_onUpdate();
		}
	}

	public void AddSweepTimes(int p1)
	{
		LeftSweepTimes += p1;
		SetDirty();
	}

	public void AddCollectTimes(int p1)
	{
		LeftCollectTimes += p1;
		SetDirty();
	}

	public ConfigDataCliqueChallengeLevelInfo GetCurrentLevelConfInfoByCliqueType(CliqueChallengeCliqueType p1)
	{
		if (AlreadyPassNormalLevelInfos.TryGetValue(p1, out var value))
		{
			return ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(value);
		}
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo((int)p1);
		if (configDataCliqueChallengeCliqueInfo == null || !configDataCliqueChallengeCliqueInfo.CanPassFirstLevel)
		{
			return null;
		}
		ConfigDataCliqueChallengeLevelInfo cliqueChallengeNextLevelInfo = ConfigDataLoader.Instance.GetCliqueChallengeNextLevelInfo(CliqueChallengeMode.CliqueChallengeMode_Normal, p1, 0);
		if (cliqueChallengeNextLevelInfo != null && cliqueChallengeNextLevelInfo.Level == 1)
		{
			return cliqueChallengeNextLevelInfo;
		}
		return null;
	}

	public void SendNormalFirstReward(int p1)
	{
		if (SendNormalFirstRewardIds.Add(p1))
		{
			SetDirty();
		}
	}

	private void SetLeaderboardDirty(CliqueChallengeCliqueType p1)
	{
		if (m_onLeaderboardUpdate != null)
		{
			m_onLeaderboardUpdate(p1);
		}
	}
}
