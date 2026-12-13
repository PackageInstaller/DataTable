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
			Save(_1: true);
		}
	}

	public int LastEnterAreaId => m_localData.m_lastEnterArea;

	protected override string GetRealPrefKey()
	{
		string arg = GameStaticVar.gamePlayer._0024ojD();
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

	public bool GetPositionByAreaId(int _1, out SouShenAreaSaveData _1)
	{
		return m_localData.m_area2InfoDic.TryGetValue(_1, out _1);
	}

	public void SavePositionByAreaId(int _1, Vector3 _1, long _1, int _1)
	{
		m_localData.m_lastEnterArea = _1;
		if (!GetPositionByAreaId(_1, out var _2))
		{
			_2 = new SouShenAreaSaveData();
		}
		_2.m_position = _1;
		_2.m_time = _1;
		_2.m_placeId = _1;
		m_localData.m_area2InfoDic.set_Item(_1, _2);
		Save();
	}

	public void SaveRandomValueByEventId(int _1, int _1, int _1)
	{
		m_localData.m_eventId2RandomValue.set_Item(_1, _1 | (_1 << 16));
		Save();
	}

	public bool GetRandomValueByEventId(int _1, out int _1, out int _1)
	{
		if (m_localData.m_eventId2RandomValue.TryGetValue(_1, out _1))
		{
			_1 &= 0xFFFF;
			_1 >>= 16;
			return true;
		}
		_1 = 0;
		_1 = 0;
		return false;
	}

	public void RemoveRandomValueByEventId(int _1)
	{
		if (m_localData.m_eventId2RandomValue.ContainsKey(_1))
		{
			m_localData.m_eventId2RandomValue.Remove(_1);
			Save();
		}
	}

	public int GetDayPeriod()
	{
		return m_localData.m_dayPeriod;
	}

	public void SaveDayPeriod(int _1)
	{
		m_localData.m_dayPeriod = _1;
		Save();
	}

	public int GetPvpSelectedMatchGroupId(SouShenPVPCardGroupSelectType _1)
	{
		if (m_localData.m_pvpSelectedMatchGroupIdDic.ContainsKey(_1))
		{
			return m_localData.m_pvpSelectedMatchGroupIdDic.get_Item(_1);
		}
		return 0;
	}

	public void SavePvpSelectedMatchGroupId(SouShenPVPCardGroupSelectType _1, int _1)
	{
		m_localData.m_pvpSelectedMatchGroupIdDic.set_Item(_1, _1);
		Save(_1: true);
	}

	public void SaveLocalCharCardSkill(int _1, List<int> _1)
	{
		m_localData.m_characterCardSelectSkillLockDic.set_Item(_1, _1);
		Save(_1: true);
	}

	public List<int> GetLocalCharCardSkill(int _1)
	{
		if (m_localData.m_characterCardSelectSkillLockDic.ContainsKey(_1))
		{
			return m_localData.m_characterCardSelectSkillLockDic.get_Item(_1);
		}
		return new List<int>();
	}

	public void SetNextPuzzleFreezeTime(int _1, int _1)
	{
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		DateTime value = currServerTime.AddSeconds(_1);
		Dictionary<int, DateTime> puzzleFreezeTime = m_localData.m_puzzleFreezeTime;
		m_localData.m_puzzleFreezeTime.Clear();
		foreach (KeyValuePair<int, DateTime> item in puzzleFreezeTime)
		{
			if (item.Value >= currServerTime)
			{
				m_localData.m_puzzleFreezeTime.set_Item(item.Key, item.Value);
			}
		}
		m_localData.m_puzzleFreezeTime.set_Item(_1, value);
		Save(_1: true);
	}

	public DateTime GetPuzzleFreezeTime(int _1)
	{
		if (m_localData.m_puzzleFreezeTime.ContainsKey(_1))
		{
			return m_localData.m_puzzleFreezeTime.get_Item(_1);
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
