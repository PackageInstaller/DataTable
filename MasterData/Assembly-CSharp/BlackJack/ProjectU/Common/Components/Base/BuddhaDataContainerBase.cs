using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BuddhaDataContainerBase : IBuddhaDataContainerBase
{
	private BuddhaDataSectionBase _0024LRb;

	public virtual void _0024ZeD(BuddhaDataSectionBase _1)
	{
		_0024LRb = _1;
	}

	public BuddhaLevelInfo _0024Yue(int _1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		int buddhaId = configDataBuddhaAffixLevelInfo.BuddhaId;
		if (!_0024LRb.m_buddhaId2Infos.ContainsKey(buddhaId))
		{
			return null;
		}
		return _0024LRb.m_buddhaId2Infos.get_Item(buddhaId)._0024BFb(configDataBuddhaAffixLevelInfo.Group, _1);
	}

	public BuddhaUnitInfo _0024zue(int _1)
	{
		if (_0024LRb.m_buddhaId2Infos.ContainsKey(_1))
		{
			return _0024LRb.m_buddhaId2Infos.get_Item(_1);
		}
		return null;
	}

	public Dictionary<int, BuddhaUnitInfo> _0024Zue()
	{
		return _0024LRb.m_buddhaId2Infos;
	}

	public void _0024Que(int _1, int _1)
	{
		_0024bSc(_1);
		_0024Yue(_1).HighestDifficulty = _1;
		_0024LRb._0024uGd();
	}

	public int _0024rue(int _1)
	{
		return _0024Yue(_1)?.HighestDifficulty ?? 0;
	}

	public void _0024Rue(int _1, int _1)
	{
		_0024bSc(_1);
		_0024Yue(_1).Score = _1;
		_0024LRb._0024uGd();
	}

	public int _0024sue(int _1)
	{
		return _0024Yue(_1)?.Score ?? 0;
	}

	public List<int> _0024Sue(int _1)
	{
		return _0024Yue(_1)?.CurSelectedOurAffixIds;
	}

	public void _0024tue(int _1, List<int> _1)
	{
		_0024bSc(_1);
		BuddhaLevelInfo buddhaLevelInfo = _0024Yue(_1);
		buddhaLevelInfo.CurSelectedOurAffixIds.Clear();
		buddhaLevelInfo.CurSelectedOurAffixIds.AddRange(_1);
		_0024LRb._0024uGd();
	}

	public List<int> _0024Tue(int _1)
	{
		return _0024Yue(_1)?.CurSelectedEnemyAffixIds;
	}

	public void _0024uue(int _1, List<int> _1)
	{
		_0024bSc(_1);
		BuddhaLevelInfo buddhaLevelInfo = _0024Yue(_1);
		buddhaLevelInfo.CurSelectedEnemyAffixIds.Clear();
		buddhaLevelInfo.CurSelectedEnemyAffixIds.AddRange(_1);
		_0024LRb._0024uGd();
	}

	public void _0024Uue(int _1, int _1)
	{
		_0024BSc(_1);
		_0024LRb.m_buddhaId2Infos.get_Item(_1).BoughtAffixIds.Add(_1);
		_0024LRb._0024uGd();
	}

	public List<int> _0024vue(int _1)
	{
		if (_0024LRb.m_buddhaId2Infos.ContainsKey(_1))
		{
			return _0024LRb.m_buddhaId2Infos.get_Item(_1).BoughtAffixIds;
		}
		return null;
	}

	public int _0024Vue(int _1)
	{
		if (_0024LRb.m_buddhaId2Infos.ContainsKey(_1))
		{
			return _0024LRb.m_buddhaId2Infos.get_Item(_1).SupportPoint;
		}
		return 0;
	}

	public void _0024wue(int _1, int _1)
	{
		_0024BSc(_1);
		_0024LRb.m_buddhaId2Infos.get_Item(_1).SupportPoint = _1;
		_0024LRb._0024uGd();
	}

	public DateTime _0024Wue(int _1)
	{
		if (_0024LRb.m_buddhaId2Infos.TryGetValue(_1, out var value))
		{
			return value.NextRefreshTime;
		}
		return DateTime.MinValue;
	}

	public void _0024xue(int _1, DateTime _1)
	{
		_0024BSc(_1);
		_0024LRb.m_buddhaId2Infos.get_Item(_1).NextRefreshTime = _1;
		_0024LRb._0024uGd();
	}

	public int _0024Xue(int _1)
	{
		if (_0024LRb.m_buddhaId2Infos.ContainsKey(_1))
		{
			return _0024LRb.m_buddhaId2Infos.get_Item(_1).TodayDailyLevelId;
		}
		return -1;
	}

	public void _0024yue(int _1, int _1)
	{
		_0024BSc(_1);
		_0024LRb.m_buddhaId2Infos.get_Item(_1).TodayDailyLevelId = _1;
		_0024LRb._0024uGd();
	}

	protected void _0024bSc(int _1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		int buddhaId = configDataBuddhaAffixLevelInfo.BuddhaId;
		_0024BSc(buddhaId);
		BuddhaUnitInfo buddhaUnitInfo = _0024LRb.m_buddhaId2Infos.get_Item(buddhaId);
		if (!buddhaUnitInfo.LevelGroupId2Infos.ContainsKey(configDataBuddhaAffixLevelInfo.Group))
		{
			buddhaUnitInfo.LevelGroupId2Infos.set_Item(configDataBuddhaAffixLevelInfo.Group, new BuddhaLevelGroupInfo(configDataBuddhaAffixLevelInfo.Group));
		}
		BuddhaLevelGroupInfo buddhaLevelGroupInfo = buddhaUnitInfo.LevelGroupId2Infos.get_Item(configDataBuddhaAffixLevelInfo.Group);
		if (!buddhaLevelGroupInfo.LevelId2Infos.ContainsKey(_1))
		{
			buddhaLevelGroupInfo.LevelId2Infos.set_Item(_1, new BuddhaLevelInfo(_1));
		}
	}

	protected void _0024BSc(int _1)
	{
		if (!_0024LRb.m_buddhaId2Infos.ContainsKey(_1))
		{
			_0024LRb.m_buddhaId2Infos.set_Item(_1, new BuddhaUnitInfo(_1));
		}
	}

	public void _0024aUe()
	{
		_0024LRb.m_buddhaHighestInfos.Clear();
		_0024LRb._0024uGd();
	}

	public BuddhaHighestInfo _0024AUe(OldRegionCopyBattleType _1)
	{
		return _0024LRb.m_buddhaHighestInfos.Find((BuddhaHighestInfo buddhaHighestInfo) => buddhaHighestInfo.Type == _1);
	}

	public void _0024bUe(OldRegionCopyBattleType _1, int _1)
	{
		_0024cSc(_1);
		_0024AUe(_1).Difficulty = _1;
		_0024LRb._0024uGd();
	}

	public void _0024BUe(OldRegionCopyBattleType _1, IEnumerable<int> _1)
	{
		_0024cSc(_1);
		bool flag = false;
		BuddhaHighestInfo buddhaHighestInfo = _0024AUe(_1);
		foreach (int item in _1)
		{
			if (!buddhaHighestInfo.BattleAchievementIndexes.Contains(item))
			{
				buddhaHighestInfo.BattleAchievementIndexes.Add(item);
				flag = true;
			}
		}
		if (flag)
		{
			_0024LRb._0024uGd();
		}
	}

	public void _0024cUe(OldRegionCopyBattleType _1, IEnumerable<int> _1)
	{
		_0024cSc(_1);
		bool flag = false;
		BuddhaHighestInfo buddhaHighestInfo = _0024AUe(_1);
		foreach (int item in _1)
		{
			if (!buddhaHighestInfo.MissionIndexes.Contains(item))
			{
				buddhaHighestInfo.MissionIndexes.Add(item);
				flag = true;
			}
		}
		if (flag)
		{
			_0024LRb._0024uGd();
		}
	}

	protected void _0024cSc(OldRegionCopyBattleType _1)
	{
		if (_0024AUe(_1) == null)
		{
			_0024LRb.m_buddhaHighestInfos.Add(new BuddhaHighestInfo(_1));
			_0024LRb._0024uGd();
		}
	}

	public bool _0024CUe()
	{
		return _0024LRb.m_isHighestInfosInit;
	}

	public void _0024dUe(bool _1)
	{
		_0024LRb.m_isHighestInfosInit = _1;
		_0024LRb._0024uGd();
	}
}
