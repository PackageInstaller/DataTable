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

	public TravelHomeBuilding(int p1, int p2, DateTime p3)
		: base(p1, p2, p3)
	{
	}

	public override void InitFromConfig(HomeBuildingType p1, params object[] p2)
	{
		base.InitFromConfig(p1);
		List<int> p3 = null;
		if (p2.Length == 1)
		{
			p3 = p2[0] as List<int>;
		}
		InitAdditionData(p3);
	}

	public void InitAdditionData(List<int> p1)
	{
		bool flag = false;
		if (p1 != null && p1.Count > 0)
		{
			foreach (int item3 in p1)
			{
				if (GetCharacterInfo(item3) == null)
				{
					HomeTravelCharacterInfo p2 = HomeTravelCharacterInfo.CreateDefault(item3);
					AddCharacter(p2);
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

	public HomeTravelInfo GetTravelInfo(int p1)
	{
		return m_delegates.Find((HomeTravelInfo homeTravelInfo) => homeTravelInfo.CityId == p1);
	}

	public IEnumerable<HomeTravelInfo> GetTravelInfos()
	{
		return m_delegates;
	}

	public bool IsCharacterInTravel(int p1)
	{
		GetCharacterInfo(p1);
		foreach (HomeTravelInfo @delegate in m_delegates)
		{
			if (@delegate.CharacterIds.Contains(p1))
			{
				return true;
			}
		}
		return false;
	}

	public void AddTravelInfo(HomeTravelInfo p1)
	{
		m_delegates.Add(p1);
		m_travelCount++;
		SetDirty();
	}

	public void RemoveTravelInfo(HomeTravelInfo p1)
	{
		m_delegates.Remove(p1);
		SetDirty();
	}

	public bool IsCharacterLevelMax(int p1)
	{
		HomeTravelCharacterInfo characterInfo = GetCharacterInfo(p1);
		if (characterInfo.Level >= GetCharacterLevelLimit())
		{
			return true;
		}
		return (ConfigDataLoader.Instance.GetConfigDataHomeTravelCharacterLevelInfo(characterInfo.Level)?.NextLevelNeedExp ?? 0) == 0;
	}

	public void AddCityExp(int p1, int p2)
	{
		HomeTravelCityInfo cityInfo = GetCityInfo(p1);
		p2 += cityInfo.Exp;
		cityInfo.Exp = 0;
		while (!IsCityLevelMax(p1))
		{
			ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(p1, cityInfo.Level);
			if (homeTravelCityLevelConf == null)
			{
				break;
			}
			if (p2 >= homeTravelCityLevelConf.NextLevelNeedExp)
			{
				int level = cityInfo.Level + 1;
				cityInfo.Level = level;
				p2 -= homeTravelCityLevelConf.NextLevelNeedExp;
				continue;
			}
			cityInfo.Exp = p2;
			break;
		}
		SetDirty();
	}

	public HomeTravelNoteInfo GetNote(int p1)
	{
		return m_notes.Find((HomeTravelNoteInfo homeTravelNoteInfo) => homeTravelNoteInfo.NoteId == p1);
	}

	public void ReceiveNoteReward(int p1)
	{
		GetNote(p1).IsReceiveReward = true;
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

	public void AddCharacter(HomeTravelCharacterInfo p1)
	{
		if (GetCharacterInfo(p1.CharacterId) == null)
		{
			m_characters.Add(p1);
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

	public void CompleteAchievement(int p1, int p2, int p3, DateTime p4)
	{
		bool flag = false;
		HomeTravelNoteAchievementInfo homeTravelNoteAchievementInfo = GetAchievementInfo(p2);
		if (homeTravelNoteAchievementInfo == null)
		{
			flag = true;
			homeTravelNoteAchievementInfo = new HomeTravelNoteAchievementInfo
			{
				AchievementId = p2
			};
			m_achievements.Add(homeTravelNoteAchievementInfo);
		}
		else if (!homeTravelNoteAchievementInfo.IsComplete)
		{
			flag = true;
		}
		if (flag)
		{
			homeTravelNoteAchievementInfo.CharacterId = p3;
			homeTravelNoteAchievementInfo.CompleteTime = p4;
			homeTravelNoteAchievementInfo.IsComplete = true;
		}
		HomeTravelInfo travelInfo = GetTravelInfo(p1);
		if (travelInfo != null && !travelInfo.CompleteAchievementIds.ContainsKey(p2))
		{
			travelInfo.CompleteAchievementIds.Add(p2, flag);
		}
		SetDirty();
	}

	public void ReceiveAchievementReward(int p1)
	{
		foreach (HomeTravelNoteAchievementInfo achievement in m_achievements)
		{
			if (achievement.AchievementId == p1)
			{
				achievement.IsReceiveReward = true;
				SetDirty();
				break;
			}
		}
	}

	public HomeTravelNoteAchievementInfo GetAchievementInfo(int p1)
	{
		return m_achievements.Find((HomeTravelNoteAchievementInfo homeTravelNoteAchievementInfo) => homeTravelNoteAchievementInfo.AchievementId == p1);
	}

	public IEnumerable<HomeTravelNoteAchievementInfo> GetAchievementInfos()
	{
		return m_achievements;
	}

	public List<HomeTravelNoteAchievementInfo> GetAchievementInfosByNoteId(int p1)
	{
		List<HomeTravelNoteAchievementInfo> list = new List<HomeTravelNoteAchievementInfo>();
		ConfigDataHomeTravelNoteInfo configDataHomeTravelNoteInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelNoteInfo(p1);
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

	public void AddTravelHistoryInfo(HomeTravelHistoryInfo p1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_HomeTravelHistoryCountLimit);
		if (m_travelHistorys.Count >= configDataConfigableConstInt)
		{
			m_travelHistorys.RemoveRange(0, m_travelHistorys.Count - configDataConfigableConstInt + 1);
		}
		m_travelHistorys.Add(p1);
		SetDirty();
	}

	public IEnumerable<HomeTravelHistoryInfo> GetTravelHistoryInfos()
	{
		return m_travelHistorys;
	}

	public void SetEventTextComplete(int p1, int p2)
	{
		HomeTravelInfo travelInfo = GetTravelInfo(p1);
		if (travelInfo != null)
		{
			HomeTravelEventTextProcess homeTravelEventTextProcess = travelInfo.EventTextProcesses.Find((HomeTravelEventTextProcess homeTravelEventTextProcess2) => homeTravelEventTextProcess2.TextId == p2);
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

	public void AddCharactersExp(int p1, int p2)
	{
		HomeTravelCharacterInfo characterInfo = GetCharacterInfo(p1);
		if (characterInfo == null || IsCharacterLevelMax(p1))
		{
			return;
		}
		p2 += characterInfo.Exp;
		characterInfo.Exp = 0;
		while (!IsCharacterLevelMax(p1))
		{
			ConfigDataHomeTravelCharacterLevelInfo configDataHomeTravelCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelCharacterLevelInfo(characterInfo.Level);
			if (configDataHomeTravelCharacterLevelInfo == null)
			{
				break;
			}
			if (p2 >= configDataHomeTravelCharacterLevelInfo.NextLevelNeedExp)
			{
				int level = characterInfo.Level + 1;
				characterInfo.Level = level;
				p2 -= configDataHomeTravelCharacterLevelInfo.NextLevelNeedExp;
				continue;
			}
			characterInfo.Exp = p2;
			break;
		}
		SetDirty();
	}

	public HomeTravelCharacterInfo GetCharacterInfo(int p1)
	{
		return m_characters.Find((HomeTravelCharacterInfo homeTravelCharacterInfo) => homeTravelCharacterInfo.CharacterId == p1);
	}

	public int GetNumInDelegate()
	{
		return m_delegates.Count;
	}

	public bool IsCityLevelMax(int p1)
	{
		HomeTravelCityInfo cityInfo = GetCityInfo(p1);
		return (ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(p1, cityInfo.Level)?.NextLevelNeedExp ?? 0) == 0;
	}

	public HomeTravelCityInfo GetCityInfo(int p1)
	{
		return m_citys.Find((HomeTravelCityInfo homeTravelCityInfo) => homeTravelCityInfo.CityId == p1);
	}

	public void UpdateCharacterDailyMission(int p1, int p2)
	{
		HomeTravelCharacterInfo characterInfo = GetCharacterInfo(p1);
		if (characterInfo != null)
		{
			characterInfo.DailyMission = p2;
			SetDirty();
		}
	}

	public void GiveGift(int p1, int p2, int p3)
	{
		HomeTravelCharacterInfo characterInfo = GetCharacterInfo(p1);
		if (characterInfo != null)
		{
			if (characterInfo.ReceivedGiftStatisticalInfo.TryGetValue(p2, out var value))
			{
				characterInfo.ReceivedGiftStatisticalInfo.set_Item(p2, value + p3);
			}
			else
			{
				characterInfo.ReceivedGiftStatisticalInfo.Add(p2, p3);
			}
			characterInfo.DailyReceivedGiftCount += p3;
			SetDirty();
		}
	}

	public void ReceiveCharacterLevelReward(int p1, int p2)
	{
		HomeTravelCharacterInfo characterInfo = GetCharacterInfo(p1);
		if (characterInfo != null)
		{
			characterInfo.ReceivedLevelRewards.Add(p2);
			SetDirty();
		}
	}

	public void UpdateCharacterDailyReceivedGiftCount(int p1, int p2)
	{
		HomeTravelCharacterInfo characterInfo = GetCharacterInfo(p1);
		if (characterInfo != null)
		{
			characterInfo.DailyReceivedGiftCount = p2;
			SetDirty();
		}
	}

	protected bool IsTravelAchievementComplete(int p1)
	{
		foreach (HomeTravelNoteAchievementInfo achievement in m_achievements)
		{
			if (achievement.AchievementId == p1)
			{
				return achievement.IsComplete;
			}
		}
		return false;
	}

	public void GmSetCharacterLevel(int p1, int p2)
	{
		HomeTravelCharacterInfo characterInfo = GetCharacterInfo(p1);
		if (characterInfo != null)
		{
			p2 = Math.Max(0, p2);
			p2 = Math.Min(GetCharacterLevelLimit(), p2);
			characterInfo.Level = p2;
			SetDirty();
		}
	}

	public void GmSetCityLevel(int p1, int p2)
	{
		HomeTravelCityInfo cityInfo = GetCityInfo(p1);
		if (cityInfo == null)
		{
			return;
		}
		p2 = Math.Max(0, p2);
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataHomeTravelCityLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelCityLevelInfo())
		{
			if (item.Value.CityId == p1 && num < item.Value.Level)
			{
				num = item.Value.Level;
			}
		}
		p2 = Math.Min(num, p2);
		cityInfo.Level = p2;
		SetDirty();
	}

	public void GmSetTravelStartTime(int p1, DateTime p2)
	{
		GetTravelInfo(p1).StartTime = p2;
		SetDirty();
	}
}
