using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class TravelHomeBuilding : HomeBuilding, ITravelHomeBuilding, IHomeBuilding
{
	public List<HomeTravelInfo> m_delegates = new List<HomeTravelInfo>();

	public List<HomeTravelCharacterInfo> m_characters = new List<HomeTravelCharacterInfo>();

	public List<HomeTravelCityInfo> m_citys = new List<HomeTravelCityInfo>();

	public List<HomeTravelNoteInfo> m_notes = new List<HomeTravelNoteInfo>();

	public List<HomeTravelNoteAchievementInfo> m_achievements = new List<HomeTravelNoteAchievementInfo>();

	public List<HomeTravelHistoryInfo> m_travelHistorys = new List<HomeTravelHistoryInfo>();

	public int m_travelCount;

	public TravelHomeBuilding()
	{
	}

	public TravelHomeBuilding(int _1, int _1, DateTime _1)
		: base(_1, _1, _1)
	{
	}

	public override void InitFromConfig(HomeBuildingType _1, params object[] _1)
	{
		base.InitFromConfig(_1);
		List<int> list = null;
		if (_1.Length == 1)
		{
			list = _1[0] as List<int>;
		}
		InitAdditionData(list);
	}

	public void InitAdditionData(List<int> _1)
	{
		bool flag = false;
		if (_1 != null && _1.Count > 0)
		{
			foreach (int item3 in _1)
			{
				if (GetCharacterInfo(item3) == null)
				{
					HomeTravelCharacterInfo homeTravelCharacterInfo = HomeTravelCharacterInfo.CreateDefault(item3);
					AddCharacter(homeTravelCharacterInfo);
					flag = true;
				}
			}
		}
		foreach (KeyValuePair<int, ConfigDataHomeTravelCityInfo> item4 in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelCityInfo())
		{
			if (GetCityInfo(item4.Key) == null)
			{
				HomeTravelCityInfo item = new HomeTravelCityInfo
				{
					CityId = item4.Key,
					Level = 1
				};
				m_citys.Add(item);
				flag = true;
			}
		}
		foreach (KeyValuePair<int, ConfigDataHomeTravelNoteInfo> item5 in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelNoteInfo())
		{
			if (GetNote(item5.Key) == null)
			{
				HomeTravelNoteInfo item2 = new HomeTravelNoteInfo
				{
					NoteId = item5.Key,
					IsReceiveReward = false
				};
				m_notes.Add(item2);
				flag = true;
			}
		}
		if (flag)
		{
			SetDirty();
		}
	}

	public HomeTravelInfo GetTravelInfo(int _1)
	{
		return m_delegates.Find((HomeTravelInfo homeTravelInfo) => homeTravelInfo.CityId == _1);
	}

	public IEnumerable<HomeTravelInfo> GetTravelInfos()
	{
		return m_delegates;
	}

	public bool IsCharacterInTravel(int _1)
	{
		GetCharacterInfo(_1);
		foreach (HomeTravelInfo @delegate in m_delegates)
		{
			if (@delegate.CharacterIds.Contains(_1))
			{
				return true;
			}
		}
		return false;
	}

	public void AddTravelInfo(HomeTravelInfo _1)
	{
		m_delegates.Add(_1);
		m_travelCount++;
		SetDirty();
	}

	public void RemoveTravelInfo(HomeTravelInfo _1)
	{
		m_delegates.Remove(_1);
		SetDirty();
	}

	public bool IsCharacterLevelMax(int _1)
	{
		HomeTravelCharacterInfo characterInfo = GetCharacterInfo(_1);
		if (characterInfo.Level >= GetCharacterLevelLimit())
		{
			return true;
		}
		return (ConfigDataLoader.Instance.GetConfigDataHomeTravelCharacterLevelInfo(characterInfo.Level)?.NextLevelNeedExp ?? 0) == 0;
	}

	public void AddCityExp(int _1, int _1)
	{
		HomeTravelCityInfo cityInfo = GetCityInfo(_1);
		_1 += cityInfo.Exp;
		cityInfo.Exp = 0;
		while (!IsCityLevelMax(_1))
		{
			ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(_1, cityInfo.Level);
			if (homeTravelCityLevelConf == null)
			{
				break;
			}
			if (_1 >= homeTravelCityLevelConf.NextLevelNeedExp)
			{
				int level = cityInfo.Level + 1;
				cityInfo.Level = level;
				_1 -= homeTravelCityLevelConf.NextLevelNeedExp;
				continue;
			}
			cityInfo.Exp = _1;
			break;
		}
		SetDirty();
	}

	public HomeTravelNoteInfo GetNote(int _1)
	{
		return m_notes.Find((HomeTravelNoteInfo homeTravelNoteInfo) => homeTravelNoteInfo.NoteId == _1);
	}

	public void ReceiveNoteReward(int _1)
	{
		GetNote(_1).IsReceiveReward = true;
		SetDirty();
	}

	public IEnumerable<HomeTravelCharacterInfo> GetCharacterInfos()
	{
		return m_characters;
	}

	public IEnumerable<HomeTravelCityInfo> GetCityInfos()
	{
		return m_citys;
	}

	public IEnumerable<HomeTravelNoteInfo> GetNoteInfos()
	{
		return m_notes;
	}

	public void AddCharacter(HomeTravelCharacterInfo _1)
	{
		if (GetCharacterInfo(_1.CharacterId) == null)
		{
			m_characters.Add(_1);
			SetDirty();
		}
	}

	public int GetCharacterLevelLimit()
	{
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataHomeTravelCharacterLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelCharacterLevelInfo())
		{
			if (num < item.Key)
			{
				num = item.Key;
			}
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_HomeTravelCharacterLevelLimit);
		return Math.Min(num, configDataConfigableConstInt);
	}

	public void CompleteAchievement(int _1, int _1, int _1, DateTime _1)
	{
		bool flag = false;
		HomeTravelNoteAchievementInfo homeTravelNoteAchievementInfo = GetAchievementInfo(_1);
		if (homeTravelNoteAchievementInfo == null)
		{
			flag = true;
			homeTravelNoteAchievementInfo = new HomeTravelNoteAchievementInfo
			{
				AchievementId = _1
			};
			m_achievements.Add(homeTravelNoteAchievementInfo);
		}
		else if (!homeTravelNoteAchievementInfo.IsComplete)
		{
			flag = true;
		}
		if (flag)
		{
			homeTravelNoteAchievementInfo.CharacterId = _1;
			homeTravelNoteAchievementInfo.CompleteTime = _1;
			homeTravelNoteAchievementInfo.IsComplete = true;
		}
		HomeTravelInfo travelInfo = GetTravelInfo(_1);
		if (travelInfo != null && !travelInfo.CompleteAchievementIds.ContainsKey(_1))
		{
			travelInfo.CompleteAchievementIds.Add(_1, flag);
		}
		SetDirty();
	}

	public void ReceiveAchievementReward(int _1)
	{
		foreach (HomeTravelNoteAchievementInfo achievement in m_achievements)
		{
			if (achievement.AchievementId == _1)
			{
				achievement.IsReceiveReward = true;
				SetDirty();
				break;
			}
		}
	}

	public HomeTravelNoteAchievementInfo GetAchievementInfo(int _1)
	{
		return m_achievements.Find((HomeTravelNoteAchievementInfo homeTravelNoteAchievementInfo) => homeTravelNoteAchievementInfo.AchievementId == _1);
	}

	public IEnumerable<HomeTravelNoteAchievementInfo> GetAchievementInfos()
	{
		return m_achievements;
	}

	public List<HomeTravelNoteAchievementInfo> GetAchievementInfosByNoteId(int _1)
	{
		List<HomeTravelNoteAchievementInfo> list = new List<HomeTravelNoteAchievementInfo>();
		ConfigDataHomeTravelNoteInfo configDataHomeTravelNoteInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelNoteInfo(_1);
		if (configDataHomeTravelNoteInfo == null)
		{
			return list;
		}
		foreach (int achievement in configDataHomeTravelNoteInfo.Achievements)
		{
			HomeTravelNoteAchievementInfo achievementInfo = GetAchievementInfo(achievement);
			if (achievementInfo != null && achievementInfo.IsComplete)
			{
				list.Add(achievementInfo);
			}
		}
		return list;
	}

	public void AddTravelHistoryInfo(HomeTravelHistoryInfo _1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_HomeTravelHistoryCountLimit);
		if (m_travelHistorys.Count >= configDataConfigableConstInt)
		{
			m_travelHistorys.RemoveRange(0, m_travelHistorys.Count - configDataConfigableConstInt + 1);
		}
		m_travelHistorys.Add(_1);
		SetDirty();
	}

	public IEnumerable<HomeTravelHistoryInfo> GetTravelHistoryInfos()
	{
		return m_travelHistorys;
	}

	public void SetEventTextComplete(int _1, int _1)
	{
		HomeTravelInfo travelInfo = GetTravelInfo(_1);
		if (travelInfo != null)
		{
			HomeTravelEventTextProcess homeTravelEventTextProcess = travelInfo.EventTextProcesses.Find((HomeTravelEventTextProcess homeTravelEventTextProcess2) => homeTravelEventTextProcess2.TextId == _1);
			if (homeTravelEventTextProcess != null)
			{
				homeTravelEventTextProcess.IsCompleted = true;
				SetDirty();
			}
		}
	}

	public int GetCurrTravelCharacterCount()
	{
		int num = 0;
		foreach (HomeTravelInfo @delegate in m_delegates)
		{
			num += @delegate.CharacterIds.Count;
		}
		return num;
	}

	public int GetTravelCount()
	{
		return m_travelCount;
	}

	public void AddCharactersExp(int _1, int _1)
	{
		HomeTravelCharacterInfo characterInfo = GetCharacterInfo(_1);
		if (characterInfo == null || IsCharacterLevelMax(_1))
		{
			return;
		}
		_1 += characterInfo.Exp;
		characterInfo.Exp = 0;
		while (!IsCharacterLevelMax(_1))
		{
			ConfigDataHomeTravelCharacterLevelInfo configDataHomeTravelCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelCharacterLevelInfo(characterInfo.Level);
			if (configDataHomeTravelCharacterLevelInfo == null)
			{
				break;
			}
			if (_1 >= configDataHomeTravelCharacterLevelInfo.NextLevelNeedExp)
			{
				int level = characterInfo.Level + 1;
				characterInfo.Level = level;
				_1 -= configDataHomeTravelCharacterLevelInfo.NextLevelNeedExp;
				continue;
			}
			characterInfo.Exp = _1;
			break;
		}
		SetDirty();
	}

	public HomeTravelCharacterInfo GetCharacterInfo(int _1)
	{
		return m_characters.Find((HomeTravelCharacterInfo homeTravelCharacterInfo) => homeTravelCharacterInfo.CharacterId == _1);
	}

	public int GetNumInDelegate()
	{
		return m_delegates.Count;
	}

	public bool IsCityLevelMax(int _1)
	{
		HomeTravelCityInfo cityInfo = GetCityInfo(_1);
		return (ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(_1, cityInfo.Level)?.NextLevelNeedExp ?? 0) == 0;
	}

	public HomeTravelCityInfo GetCityInfo(int _1)
	{
		return m_citys.Find((HomeTravelCityInfo homeTravelCityInfo) => homeTravelCityInfo.CityId == _1);
	}

	public void UpdateCharacterDailyMission(int _1, int _1)
	{
		HomeTravelCharacterInfo characterInfo = GetCharacterInfo(_1);
		if (characterInfo != null)
		{
			characterInfo.DailyMission = _1;
			SetDirty();
		}
	}

	public void GiveGift(int _1, int _1, int _1)
	{
		HomeTravelCharacterInfo characterInfo = GetCharacterInfo(_1);
		if (characterInfo != null)
		{
			if (characterInfo.ReceivedGiftStatisticalInfo.TryGetValue(_1, out var value))
			{
				characterInfo.ReceivedGiftStatisticalInfo.set_Item(_1, value + _1);
			}
			else
			{
				characterInfo.ReceivedGiftStatisticalInfo.Add(_1, _1);
			}
			characterInfo.DailyReceivedGiftCount += _1;
			SetDirty();
		}
	}

	public void ReceiveCharacterLevelReward(int _1, int _1)
	{
		HomeTravelCharacterInfo characterInfo = GetCharacterInfo(_1);
		if (characterInfo != null)
		{
			characterInfo.ReceivedLevelRewards.Add(_1);
			SetDirty();
		}
	}

	public void UpdateCharacterDailyReceivedGiftCount(int _1, int _1)
	{
		HomeTravelCharacterInfo characterInfo = GetCharacterInfo(_1);
		if (characterInfo != null)
		{
			characterInfo.DailyReceivedGiftCount = _1;
			SetDirty();
		}
	}

	protected bool IsTravelAchievementComplete(int _1)
	{
		foreach (HomeTravelNoteAchievementInfo achievement in m_achievements)
		{
			if (achievement.AchievementId == _1)
			{
				return achievement.IsComplete;
			}
		}
		return false;
	}

	public void GmSetCharacterLevel(int _1, int _1)
	{
		HomeTravelCharacterInfo characterInfo = GetCharacterInfo(_1);
		if (characterInfo != null)
		{
			_1 = Math.Max(0, _1);
			_1 = Math.Min(GetCharacterLevelLimit(), _1);
			characterInfo.Level = _1;
			SetDirty();
		}
	}

	public void GmSetCityLevel(int _1, int _1)
	{
		HomeTravelCityInfo cityInfo = GetCityInfo(_1);
		if (cityInfo == null)
		{
			return;
		}
		_1 = Math.Max(0, _1);
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataHomeTravelCityLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelCityLevelInfo())
		{
			if (item.Value.CityId == _1 && num < item.Value.Level)
			{
				num = item.Value.Level;
			}
		}
		_1 = Math.Min(num, _1);
		cityInfo.Level = _1;
		SetDirty();
	}

	public void GmSetTravelStartTime(int _1, DateTime _1)
	{
		GetTravelInfo(_1).StartTime = _1;
		SetDirty();
	}
}
