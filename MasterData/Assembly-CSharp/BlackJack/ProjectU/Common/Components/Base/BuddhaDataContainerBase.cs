using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BuddhaDataContainerBase : IBuddhaDataContainerBase
{
	private BuddhaDataSectionBase _0024pOb;

	public virtual void _0024cZd(BuddhaDataSectionBase _1)
	{
		_0024pOb = _1;
	}

	public BuddhaLevelInfo _0024Eoe(int _1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		int buddhaId = configDataBuddhaAffixLevelInfo.BuddhaId;
		if (!_0024pOb.m_buddhaId2Infos.ContainsKey(buddhaId))
		{
			return null;
		}
		return _0024pOb.m_buddhaId2Infos.get_Item(buddhaId)._0024aFb(configDataBuddhaAffixLevelInfo.Group, _1);
	}

	public BuddhaUnitInfo _0024foe(int _1)
	{
		if (_0024pOb.m_buddhaId2Infos.ContainsKey(_1))
		{
			return _0024pOb.m_buddhaId2Infos.get_Item(_1);
		}
		return null;
	}

	public Dictionary<int, BuddhaUnitInfo> _0024Foe()
	{
		return _0024pOb.m_buddhaId2Infos;
	}

	public void _0024WNe(int _1, int _1)
	{
		_0024jOc(_1);
		_0024Eoe(_1).HighestDifficulty = _1;
		_0024pOb._0024scd();
	}

	public int _0024xNe(int _1)
	{
		return _0024Eoe(_1)?.HighestDifficulty ?? 0;
	}

	public void _0024XNe(int _1, int _1)
	{
		_0024jOc(_1);
		_0024Eoe(_1).Score = _1;
		_0024pOb._0024scd();
	}

	public int _0024yNe(int _1)
	{
		return _0024Eoe(_1)?.Score ?? 0;
	}

	public List<int> _0024YNe(int _1)
	{
		return _0024Eoe(_1)?.CurSelectedOurAffixIds;
	}

	public void _0024zNe(int _1, List<int> _1)
	{
		_0024jOc(_1);
		BuddhaLevelInfo buddhaLevelInfo = _0024Eoe(_1);
		buddhaLevelInfo.CurSelectedOurAffixIds.Clear();
		buddhaLevelInfo.CurSelectedOurAffixIds.AddRange(_1);
		_0024pOb._0024scd();
	}

	public List<int> _0024ZNe(int _1)
	{
		return _0024Eoe(_1)?.CurSelectedEnemyAffixIds;
	}

	public void _0024aoe(int _1, List<int> _1)
	{
		_0024jOc(_1);
		BuddhaLevelInfo buddhaLevelInfo = _0024Eoe(_1);
		buddhaLevelInfo.CurSelectedEnemyAffixIds.Clear();
		buddhaLevelInfo.CurSelectedEnemyAffixIds.AddRange(_1);
		_0024pOb._0024scd();
	}

	public void _0024Aoe(int _1, int _1)
	{
		_0024JOc(_1);
		_0024pOb.m_buddhaId2Infos.get_Item(_1).BoughtAffixIds.Add(_1);
		_0024pOb._0024scd();
	}

	public List<int> _0024boe(int _1)
	{
		if (_0024pOb.m_buddhaId2Infos.ContainsKey(_1))
		{
			return _0024pOb.m_buddhaId2Infos.get_Item(_1).BoughtAffixIds;
		}
		return null;
	}

	public int _0024Boe(int _1)
	{
		if (_0024pOb.m_buddhaId2Infos.ContainsKey(_1))
		{
			return _0024pOb.m_buddhaId2Infos.get_Item(_1).SupportPoint;
		}
		return 0;
	}

	public void _0024coe(int _1, int _1)
	{
		_0024JOc(_1);
		_0024pOb.m_buddhaId2Infos.get_Item(_1).SupportPoint = _1;
		_0024pOb._0024scd();
	}

	public DateTime _0024Coe(int _1)
	{
		if (_0024pOb.m_buddhaId2Infos.TryGetValue(_1, out var value))
		{
			return value.NextRefreshTime;
		}
		return DateTime.MinValue;
	}

	public void _0024doe(int _1, DateTime _1)
	{
		_0024JOc(_1);
		_0024pOb.m_buddhaId2Infos.get_Item(_1).NextRefreshTime = _1;
		_0024pOb._0024scd();
	}

	public int _0024Doe(int _1)
	{
		if (_0024pOb.m_buddhaId2Infos.ContainsKey(_1))
		{
			return _0024pOb.m_buddhaId2Infos.get_Item(_1).TodayDailyLevelId;
		}
		return -1;
	}

	public void _0024eoe(int _1, int _1)
	{
		_0024JOc(_1);
		_0024pOb.m_buddhaId2Infos.get_Item(_1).TodayDailyLevelId = _1;
		_0024pOb._0024scd();
	}

	protected void _0024jOc(int _1)
	{
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		int buddhaId = configDataBuddhaAffixLevelInfo.BuddhaId;
		_0024JOc(buddhaId);
		BuddhaUnitInfo buddhaUnitInfo = _0024pOb.m_buddhaId2Infos.get_Item(buddhaId);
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

	protected void _0024JOc(int _1)
	{
		if (!_0024pOb.m_buddhaId2Infos.ContainsKey(_1))
		{
			_0024pOb.m_buddhaId2Infos.set_Item(_1, new BuddhaUnitInfo(_1));
		}
	}

	public void _0024goe()
	{
		_0024pOb.m_buddhaHighestInfos.Clear();
		_0024pOb._0024scd();
	}

	public BuddhaHighestInfo _0024Goe(OldRegionCopyBattleType _1)
	{
		return _0024pOb.m_buddhaHighestInfos.Find((BuddhaHighestInfo buddhaHighestInfo) => buddhaHighestInfo.Type == _1);
	}

	public void _0024hoe(OldRegionCopyBattleType _1, int _1)
	{
		_0024kOc(_1);
		_0024Goe(_1).Difficulty = _1;
		_0024pOb._0024scd();
	}

	public void _0024Hoe(OldRegionCopyBattleType _1, IEnumerable<int> _1)
	{
		_0024kOc(_1);
		bool flag = false;
		BuddhaHighestInfo buddhaHighestInfo = _0024Goe(_1);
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
			_0024pOb._0024scd();
		}
	}

	public void _0024ioe(OldRegionCopyBattleType _1, IEnumerable<int> _1)
	{
		_0024kOc(_1);
		bool flag = false;
		BuddhaHighestInfo buddhaHighestInfo = _0024Goe(_1);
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
			_0024pOb._0024scd();
		}
	}

	protected void _0024kOc(OldRegionCopyBattleType _1)
	{
		if (_0024Goe(_1) == null)
		{
			_0024pOb.m_buddhaHighestInfos.Add(new BuddhaHighestInfo(_1));
			_0024pOb._0024scd();
		}
	}

	public bool _0024Ioe()
	{
		return _0024pOb.m_isHighestInfosInit;
	}

	public void _0024joe(bool _1)
	{
		_0024pOb.m_isHighestInfosInit = _1;
		_0024pOb._0024scd();
	}
}
