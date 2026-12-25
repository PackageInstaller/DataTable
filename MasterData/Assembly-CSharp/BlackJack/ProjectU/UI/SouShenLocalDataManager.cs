using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

internal class SouShenLocalDataManager : SingletonLocalDataManager<SouShenLocalDataManager, SouShenLocalData>
{
	private const string LocalSaveKey = "SouShen_{0}";

	private const float FlushIntervalTime = 1f;

	private float m_lastFlushTime;

	public bool InHall
	{
		get
		{
			return m_localData.m_inHall;
		}
		set
		{
			m_localData.m_inHall = value;
			Save();
		}
	}

	public bool PvpReturnToCamp
	{
		get
		{
			return m_localData.m_pvpReturnToCamp;
		}
		set
		{
			m_localData.m_pvpReturnToCamp = value;
			Save(p1: true);
		}
	}

	public int LastEnterAreaId => m_localData.m_lastEnterArea;

	protected override string GetRealPrefKey()
	{
		string arg = GameStaticVar.gamePlayer._0024qkD();
		return $"SouShen_{arg}";
	}

	protected override void Init()
	{
		base.Init();
		m_localData.m_area2InfoDic.Clear();
		Debug.Log("SouShenLocalDataManager Init");
	}

	public static void CleanData()
	{
		Singleton<SouShenLocalDataManager>.DestroyInstance();
	}

	public bool GetPositionByAreaId(int p1, out SouShenAreaSaveData p2)
	{
		return m_localData.m_area2InfoDic.TryGetValue(p1, out p2);
	}

	public void SavePositionByAreaId(int p1, Vector3 p2, long p3, int p4)
	{
		m_localData.m_lastEnterArea = p1;
		if (!GetPositionByAreaId(p1, out var p5))
		{
			p5 = new SouShenAreaSaveData();
		}
		p5.m_position = p2;
		p5.m_time = p3;
		p5.m_placeId = p4;
		m_localData.m_area2InfoDic.set_Item(p1, p5);
		Save();
	}

	public void SaveRandomValueByEventId(int p1, int p2, int p3)
	{
		m_localData.m_eventId2RandomValue.set_Item(p1, p2 | (p3 << 16));
		Save();
	}

	public bool GetRandomValueByEventId(int p1, out int p2, out int p3)
	{
		if (m_localData.m_eventId2RandomValue.TryGetValue(p1, out p3))
		{
			p2 = p3 & 0xFFFF;
			p3 >>= 16;
			return true;
		}
		p2 = 0;
		p3 = 0;
		return false;
	}

	public void RemoveRandomValueByEventId(int p1)
	{
		if (m_localData.m_eventId2RandomValue.ContainsKey(p1))
		{
			m_localData.m_eventId2RandomValue.Remove(p1);
			Save();
		}
	}

	public int GetDayPeriod()
	{
		return m_localData.m_dayPeriod;
	}

	public void SaveDayPeriod(int p1)
	{
		m_localData.m_dayPeriod = p1;
		Save();
	}

	public int GetPvpSelectedMatchGroupId(SouShenPVPCardGroupSelectType p1)
	{
		if (m_localData.m_pvpSelectedMatchGroupIdDic.ContainsKey(p1))
		{
			return m_localData.m_pvpSelectedMatchGroupIdDic.get_Item(p1);
		}
		return 0;
	}

	public void SavePvpSelectedMatchGroupId(SouShenPVPCardGroupSelectType p1, int p2)
	{
		m_localData.m_pvpSelectedMatchGroupIdDic.set_Item(p1, p2);
		Save(p1: true);
	}

	public void SaveLocalCharCardSkill(int p1, List<int> p2)
	{
		m_localData.m_characterCardSelectSkillLockDic.set_Item(p1, p2);
		Save(p1: true);
	}

	public List<int> GetLocalCharCardSkill(int p1)
	{
		if (m_localData.m_characterCardSelectSkillLockDic.ContainsKey(p1))
		{
			return m_localData.m_characterCardSelectSkillLockDic.get_Item(p1);
		}
		return new List<int>();
	}

	public void SetNextPuzzleFreezeTime(int p1, int p2)
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		DateTime value = currServerTime.AddSeconds(p2);
		Dictionary<int, DateTime> puzzleFreezeTime = m_localData.m_puzzleFreezeTime;
		m_localData.m_puzzleFreezeTime.Clear();
		foreach (KeyValuePair<int, DateTime> item in puzzleFreezeTime)
		{
			if (item.Value >= currServerTime)
			{
				m_localData.m_puzzleFreezeTime.set_Item(item.Key, item.Value);
			}
		}
		m_localData.m_puzzleFreezeTime.set_Item(p1, value);
		Save(p1: true);
	}

	public DateTime GetPuzzleFreezeTime(int p1)
	{
		if (m_localData.m_puzzleFreezeTime.ContainsKey(p1))
		{
			return m_localData.m_puzzleFreezeTime.get_Item(p1);
		}
		return DateTime.MinValue;
	}

	public void Tick()
	{
		if (m_lastFlushTime + 1f < Time.realtimeSinceStartup)
		{
			m_lastFlushTime = Time.realtimeSinceStartup;
			FlushSave();
		}
	}
}
