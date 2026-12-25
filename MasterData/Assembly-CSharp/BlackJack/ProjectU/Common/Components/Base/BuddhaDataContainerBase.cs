using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BuddhaDataContainerBase : IBuddhaDataContainerBase
{
	private BuddhaDataSectionBase _0024isb;

	public virtual void _0024BFD(BuddhaDataSectionBase p1)
	{
		_0024isb = p1;
	}

	public BuddhaLevelInfo _0024NVe(int p1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		int buddhaId = configDataBuddhaAffixLevelInfo.BuddhaId;
		if (!_0024isb.m_buddhaId2Infos.ContainsKey(buddhaId))
		{
			return null;
		}
		return _0024isb.m_buddhaId2Infos.get_Item(buddhaId)._0024Hgb(configDataBuddhaAffixLevelInfo.Group, p1);
	}

	public BuddhaUnitInfo _0024oVe(int p1)
	{
		if (_0024isb.m_buddhaId2Infos.ContainsKey(p1))
		{
			return _0024isb.m_buddhaId2Infos.get_Item(p1);
		}
		return null;
	}

	public Dictionary<int, BuddhaUnitInfo> _0024OVe()
	{
		return _0024isb.m_buddhaId2Infos;
	}

	public void _0024FVe(int p1, int p2)
	{
		_0024vtc(p1);
		_0024NVe(p1).HighestDifficulty = p2;
		_0024isb._0024wHd();
	}

	public int _0024gVe(int p1)
	{
		return _0024NVe(p1)?.HighestDifficulty ?? 0;
	}

	public void _0024GVe(int p1, int p2)
	{
		_0024vtc(p1);
		_0024NVe(p1).Score = p2;
		_0024isb._0024wHd();
	}

	public int _0024hVe(int p1)
	{
		return _0024NVe(p1)?.Score ?? 0;
	}

	public List<int> _0024HVe(int p1)
	{
		return _0024NVe(p1)?.CurSelectedOurAffixIds;
	}

	public void _0024iVe(int p1, List<int> p2)
	{
		_0024vtc(p1);
		BuddhaLevelInfo buddhaLevelInfo = _0024NVe(p1);
		buddhaLevelInfo.CurSelectedOurAffixIds.Clear();
		buddhaLevelInfo.CurSelectedOurAffixIds.AddRange(p2);
		_0024isb._0024wHd();
	}

	public List<int> _0024IVe(int p1)
	{
		return _0024NVe(p1)?.CurSelectedEnemyAffixIds;
	}

	public void _0024jVe(int p1, List<int> p2)
	{
		_0024vtc(p1);
		BuddhaLevelInfo buddhaLevelInfo = _0024NVe(p1);
		buddhaLevelInfo.CurSelectedEnemyAffixIds.Clear();
		buddhaLevelInfo.CurSelectedEnemyAffixIds.AddRange(p2);
		_0024isb._0024wHd();
	}

	public void _0024JVe(int p1, int p2)
	{
		_0024Vtc(p1);
		_0024isb.m_buddhaId2Infos.get_Item(p1).BoughtAffixIds.Add(p2);
		_0024isb._0024wHd();
	}

	public List<int> _0024kVe(int p1)
	{
		if (_0024isb.m_buddhaId2Infos.ContainsKey(p1))
		{
			return _0024isb.m_buddhaId2Infos.get_Item(p1).BoughtAffixIds;
		}
		return null;
	}

	public int _0024KVe(int p1)
	{
		if (_0024isb.m_buddhaId2Infos.ContainsKey(p1))
		{
			return _0024isb.m_buddhaId2Infos.get_Item(p1).SupportPoint;
		}
		return 0;
	}

	public void _0024lVe(int p1, int p2)
	{
		_0024Vtc(p1);
		_0024isb.m_buddhaId2Infos.get_Item(p1).SupportPoint = p2;
		_0024isb._0024wHd();
	}

	public DateTime _0024LVe(int p1)
	{
		if (_0024isb.m_buddhaId2Infos.TryGetValue(p1, out var value))
		{
			return value.NextRefreshTime;
		}
		return DateTime.MinValue;
	}

	public void _0024mVe(int p1, DateTime p2)
	{
		_0024Vtc(p1);
		_0024isb.m_buddhaId2Infos.get_Item(p1).NextRefreshTime = p2;
		_0024isb._0024wHd();
	}

	public int _0024MVe(int p1)
	{
		if (_0024isb.m_buddhaId2Infos.ContainsKey(p1))
		{
			return _0024isb.m_buddhaId2Infos.get_Item(p1).TodayDailyLevelId;
		}
		return -1;
	}

	public void _0024nVe(int p1, int p2)
	{
		_0024Vtc(p1);
		_0024isb.m_buddhaId2Infos.get_Item(p1).TodayDailyLevelId = p2;
		_0024isb._0024wHd();
	}

	protected void _0024vtc(int p1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		int buddhaId = configDataBuddhaAffixLevelInfo.BuddhaId;
		_0024Vtc(buddhaId);
		BuddhaUnitInfo buddhaUnitInfo = _0024isb.m_buddhaId2Infos.get_Item(buddhaId);
		if (!buddhaUnitInfo.LevelGroupId2Infos.ContainsKey(configDataBuddhaAffixLevelInfo.Group))
		{
			buddhaUnitInfo.LevelGroupId2Infos.set_Item(configDataBuddhaAffixLevelInfo.Group, new BuddhaLevelGroupInfo(configDataBuddhaAffixLevelInfo.Group));
		}
		BuddhaLevelGroupInfo buddhaLevelGroupInfo = buddhaUnitInfo.LevelGroupId2Infos.get_Item(configDataBuddhaAffixLevelInfo.Group);
		if (!buddhaLevelGroupInfo.LevelId2Infos.ContainsKey(p1))
		{
			buddhaLevelGroupInfo.LevelId2Infos.set_Item(p1, new BuddhaLevelInfo(p1));
		}
	}

	protected void _0024Vtc(int p1)
	{
		if (!_0024isb.m_buddhaId2Infos.ContainsKey(p1))
		{
			_0024isb.m_buddhaId2Infos.set_Item(p1, new BuddhaUnitInfo(p1));
		}
	}

	public void _0024pVe()
	{
		_0024isb.m_buddhaHighestInfos.Clear();
		_0024isb._0024wHd();
	}

	public BuddhaHighestInfo _0024PVe(OldRegionCopyBattleType p1)
	{
		return _0024isb.m_buddhaHighestInfos.Find((BuddhaHighestInfo buddhaHighestInfo) => buddhaHighestInfo.Type == p1);
	}

	public void _0024qVe(OldRegionCopyBattleType p1, int p2)
	{
		_0024wtc(p1);
		_0024PVe(p1).Difficulty = p2;
		_0024isb._0024wHd();
	}

	public void _0024QVe(OldRegionCopyBattleType p1, IEnumerable<int> p2)
	{
		_0024wtc(p1);
		bool flag = false;
		BuddhaHighestInfo buddhaHighestInfo = _0024PVe(p1);
		foreach (int item in p2)
		{
			if (!buddhaHighestInfo.BattleAchievementIndexes.Contains(item))
			{
				buddhaHighestInfo.BattleAchievementIndexes.Add(item);
				flag = true;
			}
		}
		if (flag)
		{
			_0024isb._0024wHd();
		}
	}

	public void _0024rVe(OldRegionCopyBattleType p1, IEnumerable<int> p2)
	{
		_0024wtc(p1);
		bool flag = false;
		BuddhaHighestInfo buddhaHighestInfo = _0024PVe(p1);
		foreach (int item in p2)
		{
			if (!buddhaHighestInfo.MissionIndexes.Contains(item))
			{
				buddhaHighestInfo.MissionIndexes.Add(item);
				flag = true;
			}
		}
		if (flag)
		{
			_0024isb._0024wHd();
		}
	}

	protected void _0024wtc(OldRegionCopyBattleType p1)
	{
		if (_0024PVe(p1) == null)
		{
			_0024isb.m_buddhaHighestInfos.Add(new BuddhaHighestInfo(p1));
			_0024isb._0024wHd();
		}
	}

	public bool _0024RVe()
	{
		return _0024isb.m_isHighestInfosInit;
	}

	public void _0024sVe(bool p1)
	{
		_0024isb.m_isHighestInfosInit = p1;
		_0024isb._0024wHd();
	}
}
