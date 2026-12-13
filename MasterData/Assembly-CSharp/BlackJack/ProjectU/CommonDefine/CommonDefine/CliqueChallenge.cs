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

		public CliqueChallengeBuilder BuildPassedNormalLevelInfos(Dictionary<CliqueChallengeCliqueType, int> _1)
		{
			m_cliqueChallenge.AlreadyPassNormalLevelInfos = new Dictionary<CliqueChallengeCliqueType, int>(_1);
			return this;
		}

		public CliqueChallengeBuilder BuildPassedChallengeLevelInfos(Dictionary<CliqueChallengeCliqueType, int> _1)
		{
			m_cliqueChallenge.AlreadyPassChallengeLevelInfos = new Dictionary<CliqueChallengeCliqueType, int>(_1);
			return this;
		}

		public CliqueChallengeBuilder BuildLevelId2Events(Dictionary<int, CliqueChallengeEventInfo> _1)
		{
			m_cliqueChallenge.LevelId2Events = new Dictionary<int, CliqueChallengeEventInfo>(_1);
			return this;
		}

		public CliqueChallengeBuilder BuildTodayUsedSweepTimes(int _1)
		{
			m_cliqueChallenge.TodayUsedSweepTimes = _1;
			return this;
		}

		public CliqueChallengeBuilder BuildTodayUsedCollectTimes(int _1)
		{
			m_cliqueChallenge.TodayUsedCollectTimes = _1;
			return this;
		}

		public CliqueChallengeBuilder BuildLeftSweepTimes(int _1)
		{
			m_cliqueChallenge.LeftSweepTimes = _1;
			return this;
		}

		public CliqueChallengeBuilder BuildLeftCollectTimes(int _1)
		{
			m_cliqueChallenge.LeftCollectTimes = _1;
			return this;
		}

		public CliqueChallengeBuilder BuildCurWeekEventEditTimes(int _1)
		{
			m_cliqueChallenge.CurWeekEventEditTimes = _1;
			return this;
		}

		public CliqueChallengeBuilder BuildChallengeHighestScore(Dictionary<CliqueChallengeCliqueType, int> _1)
		{
			m_cliqueChallenge.HighestScore = new Dictionary<CliqueChallengeCliqueType, int>(_1);
			return this;
		}

		public CliqueChallengeBuilder BuildEntryInfo(IDictionary<CliqueChallengeCliqueType, CliqueChallengeEntryInfo> _1)
		{
			m_cliqueChallenge.EntryInfos = new Dictionary<CliqueChallengeCliqueType, CliqueChallengeEntryInfo>(_1);
			return this;
		}

		public CliqueChallengeBuilder BuildAccumulateSweepTimes(int _1)
		{
			m_cliqueChallenge.AccumulateSweepTimes = _1;
			return this;
		}

		public CliqueChallengeBuilder BuildAccumulateCollectTimes(int _1)
		{
			m_cliqueChallenge.AccumulateCollectTimes = _1;
			return this;
		}

		public CliqueChallengeBuilder BuildSendNormalFirstRewardIds(List<int> _1)
		{
			m_cliqueChallenge.SendNormalFirstRewardIds = new HashSet<int>(_1);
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

	public bool CanNormalSweepTriggerRarityDrop(Random _1, int _1)
	{
		int sweapRareDropRate = GetCurrentLevelConfInfoByCliqueType((CliqueChallengeCliqueType)_1).SweapRareDropRate;
		return _1.Next(1, 10001) <= sweapRareDropRate;
	}

	public int GetNormalSweepRarityDropId(int _1)
	{
		return GetCurrentLevelConfInfoByCliqueType((CliqueChallengeCliqueType)_1).SweapRareDropId;
	}

	public ConfigDataCliqueChallengeLevelInfo GetCurLevelInfo(CliqueChallengeCliqueType _1, CliqueChallengeMode _1)
	{
		Dictionary<CliqueChallengeCliqueType, int> passDictByMode = GetPassDictByMode(_1);
		if (passDictByMode == null)
		{
			return null;
		}
		if (!passDictByMode.ContainsKey(_1))
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(passDictByMode.get_Item(_1));
	}

	public ConfigDataCliqueChallengeLevelInfo GetNextLevelInfo(CliqueChallengeCliqueType _1, CliqueChallengeMode _1)
	{
		Dictionary<CliqueChallengeCliqueType, int> passDictByMode = GetPassDictByMode(_1);
		if (passDictByMode == null)
		{
			return null;
		}
		if (!passDictByMode.ContainsKey(_1))
		{
			return ConfigDataLoader.Instance.GetCliqueChallengeNextLevelInfo(_1, _1, 0);
		}
		return ConfigDataLoader.Instance.GetCliqueChallengeNextLevelInfo(_1, _1, passDictByMode.get_Item(_1));
	}

	public bool IsEventComplete(int _1)
	{
		if (!LevelId2Events.TryGetValue(_1, out var value))
		{
			return false;
		}
		return value.IsComplete;
	}

	public HashSet<int> GetOccupiedCharIds(CliqueChallengeCliqueType _1, HashSet<int> _1 = null)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, CliqueChallengeEventInfo> levelId2Event in LevelId2Events)
		{
			CliqueChallengeEventInfo value = levelId2Event.Value;
			if (value == null || value.CliqueType != _1 || (_1 != null && _1.Contains(levelId2Event.Key)))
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

	public bool IsNormalSweepMaterialContainerIdxValid(int _1, int _1)
	{
		if (_1 < 0)
		{
			return false;
		}
		return GetCurrentLevelConfInfoByCliqueType((CliqueChallengeCliqueType)_1).SweepDropList.Count > _1;
	}

	public int GetNormalSweepDropIdByCliqueType(int _1, int _1)
	{
		return GetCurrentLevelConfInfoByCliqueType((CliqueChallengeCliqueType)_1).SweepDropList.get_Item(_1);
	}

	public int GetSweepNormalLevelNeedEnergy(int _1)
	{
		ConfigDataCliqueChallengeLevelInfo currentLevelConfInfoByCliqueType = GetCurrentLevelConfInfoByCliqueType((CliqueChallengeCliqueType)_1);
		Debug.Assert(currentLevelConfInfoByCliqueType != null, "confInfo == null, type " + _1);
		return currentLevelConfInfoByCliqueType.SweepEnergyCost;
	}

	public bool CheckCharIdsValid(CliqueChallengeCliqueType _1, List<int> _1)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, CliqueChallengeEventInfo> levelId2Event in LevelId2Events)
		{
			CliqueChallengeEventInfo value = levelId2Event.Value;
			if (value == null || value.CliqueType != _1)
			{
				continue;
			}
			foreach (int charId in value.CharIds)
			{
				hashSet.Add(charId);
			}
		}
		foreach (int item in _1)
		{
			if (hashSet.Contains(item))
			{
				return false;
			}
			hashSet.Add(item);
		}
		return true;
	}

	public List<int> GetCliqueChallengeBannedCharIds(CliqueChallengeCliqueType _1)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, CliqueChallengeEventInfo> levelId2Event in LevelId2Events)
		{
			CliqueChallengeEventInfo value = levelId2Event.Value;
			if (value != null && value.CliqueType == _1)
			{
				list.AddRange(value.CharIds);
			}
		}
		return list;
	}

	public int GetCliqueChallengeHighestScoreByCliqueType(CliqueChallengeCliqueType _1, bool _1)
	{
		CliqueChallengeEntryInfo value = null;
		if (!EntryInfos.TryGetValue(_1, out value))
		{
			return 0;
		}
		CliqueChallengeScoreInfoFacade cliqueChallengeScoreInfoFacade = null;
		cliqueChallengeScoreInfoFacade = ((!_1) ? value.BestResult : value.EnergyBestResult);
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

	public Dictionary<CliqueChallengeCliqueType, int> GetPassDictByMode(CliqueChallengeMode _1)
	{
		return _1 switch
		{
			CliqueChallengeMode.CliqueChallengeMode_Normal => AlreadyPassNormalLevelInfos, 
			CliqueChallengeMode.CliqueChallengeMode_Challenge => AlreadyPassChallengeLevelInfos, 
			_ => null, 
		};
	}

	public int GetPassOrSweepLevelNeedEnergyValByLevelConfId(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1)?.EnergyCost ?? 0;
	}

	public CliqueChallengeEventInfo GetCliqueChallengeEventInfo(int _1)
	{
		if (!LevelId2Events.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public bool IsLevelValid(int _1, out bool _1)
	{
		_1 = false;
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1);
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
				_1 = true;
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
		_1 = configDataCliqueChallengeLevelInfo.Level == configDataCliqueChallengeLevelInfo2.Level + 1;
		return true;
	}

	public bool IsUnlockChallengeMode(CliqueChallengeCliqueType _1)
	{
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo((int)_1);
		if (configDataCliqueChallengeCliqueInfo == null)
		{
			return false;
		}
		if (!AlreadyPassNormalLevelInfos.ContainsKey(_1))
		{
			return configDataCliqueChallengeCliqueInfo.ChallengeModeUnlockLevelId <= 0;
		}
		return AlreadyPassNormalLevelInfos.get_Item(_1) >= configDataCliqueChallengeCliqueInfo.ChallengeModeUnlockLevelId;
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

	public bool IsLevelAlreayFirstPass(int _1)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1);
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

	public void GmUnlockChallengeLevel(int _1)
	{
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(_1);
		if (AlreadyPassNormalLevelInfos.ContainsKey((CliqueChallengeCliqueType)_1))
		{
			AlreadyPassNormalLevelInfos.set_Item((CliqueChallengeCliqueType)_1, configDataCliqueChallengeCliqueInfo.ChallengeModeUnlockLevelId);
		}
		else
		{
			AlreadyPassNormalLevelInfos.Add((CliqueChallengeCliqueType)_1, configDataCliqueChallengeCliqueInfo.ChallengeModeUnlockLevelId);
		}
		SetDirty();
	}

	public void GmSetAccumulateSweepTimes(int _1)
	{
		AccumulateSweepTimes = _1;
		SetDirty();
	}

	public void GmSetAccumulateCollectTimes(int _1)
	{
		AccumulateCollectTimes = _1;
		SetDirty();
	}

	public void GmSetCollectTimes(int _1)
	{
		LeftCollectTimes = _1;
		SetDirty();
	}

	public void GmSetSweepTimes(int _1)
	{
		LeftSweepTimes = _1;
		SetDirty();
	}

	public void GmUnlockAllEventLevels(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataCliqueChallengeLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeLevelInfo())
		{
			if (item.Value.LevelType == CliqueChallengeLevelType.CliqueChallengeLevelType_NormalEvent && item.Value.CliqueType == (CliqueChallengeCliqueType)_1 && !LevelId2Events.ContainsKey(item.Key))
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

	public void GmSetLevel(CliqueChallengeMode _1, CliqueChallengeCliqueType _1, int _1)
	{
		Dictionary<CliqueChallengeCliqueType, int> passDictByMode = GetPassDictByMode(_1);
		if (passDictByMode == null)
		{
			return;
		}
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1);
		if (configDataCliqueChallengeLevelInfo != null && configDataCliqueChallengeLevelInfo.CliqueType == _1 && _1 == CliqueChallengeHelper.GetModeByLevelType(configDataCliqueChallengeLevelInfo.LevelType))
		{
			if (!passDictByMode.ContainsKey(_1))
			{
				passDictByMode.Add(_1, _1);
			}
			else
			{
				passDictByMode.set_Item(_1, _1);
			}
			SetDirty();
		}
	}

	public void GmSetEventEditTimes(int _1)
	{
		CurWeekEventEditTimes = _1;
		SetDirty();
	}

	public void RegEventOnUpdate(Action _1)
	{
		m_onUpdate = (Action)Delegate.Combine(m_onUpdate, _1);
	}

	public void RegEventOnLeaderboardUpdate(Action<CliqueChallengeCliqueType> _1)
	{
		m_onLeaderboardUpdate = (Action<CliqueChallengeCliqueType>)Delegate.Combine(m_onLeaderboardUpdate, _1);
	}

	public void ResetSweepAndCollectTimes(int _1, int _1)
	{
		LeftSweepTimes = _1;
		LeftCollectTimes = _1;
		TodayUsedSweepTimes = int.MinValue;
		TodayUsedCollectTimes = int.MinValue;
		SetDirty();
	}

	public void ResetCollectTimes(int _1)
	{
		LeftCollectTimes = _1;
		TodayUsedCollectTimes = int.MinValue;
		SetDirty();
	}

	public int IncCollectTimesByActivity(int _1)
	{
		LeftCollectTimes += _1;
		SetDirty();
		return LeftCollectTimes;
	}

	public void OnDailyRefresh(int _1, int _1)
	{
		LeftSweepTimes += _1;
		LeftCollectTimes += _1;
		SetDirty();
	}

	public void ResetWeeklyLimitStatus()
	{
		CurWeekEventEditTimes = 0;
		SetDirty();
	}

	public void AfterFirstPass(CliqueChallengeMode _1, CliqueChallengeCliqueType _1, int _1)
	{
		Dictionary<CliqueChallengeCliqueType, int> passDictByMode = GetPassDictByMode(_1);
		if (passDictByMode != null)
		{
			if (!passDictByMode.ContainsKey(_1))
			{
				passDictByMode.Add(_1, _1);
			}
			else
			{
				passDictByMode.set_Item(_1, _1);
			}
		}
		SetDirty();
	}

	public void TryUpdateChallengeScore(int _1, int _1, IEnumerable<CharSimpleInfo> _1, bool _1)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1);
		if (configDataCliqueChallengeLevelInfo == null || configDataCliqueChallengeLevelInfo.LevelType != CliqueChallengeLevelType.CliqueChallengeLevelType_ChallengeBattle)
		{
			return;
		}
		CliqueChallengeCliqueType cliqueType = configDataCliqueChallengeLevelInfo.CliqueType;
		CliqueChallengeLevelInfo cliqueChallengeLevelInfo = new CliqueChallengeLevelInfo
		{
			RoundNum = _1,
			Id = _1
		};
		cliqueChallengeLevelInfo.UsedCharSimpleInfos.AddRange(_1);
		CliqueChallengeScoreInfoFacade cliqueChallengeScoreInfoFacade = null;
		if (EntryInfos.ContainsKey(cliqueType))
		{
			cliqueChallengeScoreInfoFacade = (_1 ? EntryInfos.get_Item(cliqueType).EnergyBestResult : EntryInfos.get_Item(cliqueType).BestResult);
			List<CliqueChallengeLevelInfo> challengeHighestScoreLevelInfos = cliqueChallengeScoreInfoFacade.ChallengeHighestScoreLevelInfos;
			CliqueChallengeLevelInfo cliqueChallengeLevelInfo2 = challengeHighestScoreLevelInfos.Find((CliqueChallengeLevelInfo cliqueChallengeLevelInfo3) => cliqueChallengeLevelInfo3.Id == _1);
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
				summary.HighestPassLevelId = _1;
			}
			else if (configDataCliqueChallengeLevelInfo2.Level < cliqueChallengeLevelInfo.ConfLevelInfo.Level)
			{
				summary.HighestPassLevelId = _1;
			}
			if (EntryInfos.get_Item(cliqueType).LevelInfos.TryGetValue(_1, out var value))
			{
				if (value.ConfLevelInfo == null || value.ConfLevelInfo.Level < cliqueChallengeLevelInfo.ConfLevelInfo.Level)
				{
					EntryInfos.get_Item(cliqueType).LevelInfos.set_Item(_1, cliqueChallengeLevelInfo);
				}
			}
			else
			{
				EntryInfos.get_Item(cliqueType).LevelInfos.set_Item(_1, cliqueChallengeLevelInfo);
			}
		}
		else
		{
			EntryInfos.set_Item(cliqueType, new CliqueChallengeEntryInfo());
			cliqueChallengeScoreInfoFacade = (_1 ? EntryInfos.get_Item(cliqueType).EnergyBestResult : EntryInfos.get_Item(cliqueType).BestResult);
			CliqueChallengeScoreInfoSummary summary2 = cliqueChallengeScoreInfoFacade.Summary;
			summary2.AccumulateRoundCount += cliqueChallengeLevelInfo.RoundNum;
			summary2.HighestPassLevelId = _1;
			cliqueChallengeScoreInfoFacade.ChallengeHighestScoreLevelInfos.Add(cliqueChallengeLevelInfo);
			EntryInfos.get_Item(cliqueType).LevelInfos.set_Item(_1, cliqueChallengeLevelInfo);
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

	public void AfterCompleteEvent(CliqueChallengeEventInfo _1)
	{
		if (!LevelId2Events.ContainsKey(_1.LevelId))
		{
			LevelId2Events.Add(_1.LevelId, _1);
		}
		else
		{
			LevelId2Events.set_Item(_1.LevelId, _1);
		}
		if (!AlreadyPassNormalLevelInfos.ContainsKey(_1.CliqueType))
		{
			AlreadyPassNormalLevelInfos.Add(_1.CliqueType, _1.LevelId);
		}
		else
		{
			AlreadyPassNormalLevelInfos.set_Item(_1.CliqueType, _1.LevelId);
		}
		SetDirty();
	}

	public void AfterUpdateEvents(List<CliqueChallengeEventInfo> _1)
	{
		foreach (CliqueChallengeEventInfo item in _1)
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

	public void AfterSweep(bool _1)
	{
		LeftSweepTimes--;
		if (_1)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CliqueAccumulateSweepRewardTimes);
			AccumulateSweepTimes++;
			AccumulateSweepTimes %= configDataConfigableConstInt;
		}
		SetDirty();
	}

	public void AfterCollect(bool _1)
	{
		LeftCollectTimes--;
		if (_1)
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

	public void AddSweepTimes(int _1)
	{
		LeftSweepTimes += _1;
		SetDirty();
	}

	public void AddCollectTimes(int _1)
	{
		LeftCollectTimes += _1;
		SetDirty();
	}

	public ConfigDataCliqueChallengeLevelInfo GetCurrentLevelConfInfoByCliqueType(CliqueChallengeCliqueType _1)
	{
		if (AlreadyPassNormalLevelInfos.TryGetValue(_1, out var value))
		{
			return ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(value);
		}
		ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo((int)_1);
		if (configDataCliqueChallengeCliqueInfo == null || !configDataCliqueChallengeCliqueInfo.CanPassFirstLevel)
		{
			return null;
		}
		ConfigDataCliqueChallengeLevelInfo cliqueChallengeNextLevelInfo = ConfigDataLoader.Instance.GetCliqueChallengeNextLevelInfo(CliqueChallengeMode.CliqueChallengeMode_Normal, _1, 0);
		if (cliqueChallengeNextLevelInfo != null && cliqueChallengeNextLevelInfo.Level == 1)
		{
			return cliqueChallengeNextLevelInfo;
		}
		return null;
	}

	public void SendNormalFirstReward(int _1)
	{
		if (SendNormalFirstRewardIds.Add(_1))
		{
			SetDirty();
		}
	}

	private void SetLeaderboardDirty(CliqueChallengeCliqueType _1)
	{
		if (m_onLeaderboardUpdate != null)
		{
			m_onLeaderboardUpdate(_1);
		}
	}
}
