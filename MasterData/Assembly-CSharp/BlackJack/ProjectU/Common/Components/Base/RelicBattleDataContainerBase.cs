using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class RelicBattleDataContainerBase : IRelicBattleDataContainerBase
{
	private RelicBattleDataSectionBase _0024FPb;

	public virtual void _0024XZd(RelicBattleDataSectionBase _1)
	{
		_0024FPb = _1;
	}

	public IEnumerable<RelicBattleEntryInfo> _0024hye()
	{
		foreach (KeyValuePair<int, RelicBattleEntryInfo> entryInfo in _0024FPb.m_entryInfos)
		{
			yield return entryInfo.Value;
		}
	}

	public RelicBattleEntryInfo _0024Hye(int _1)
	{
		if (_0024FPb.m_entryInfos.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	public void _0024iye(int _1)
	{
		if (_0024FPb.m_entryInfos.Remove(_1))
		{
			_0024FPb._0024scd();
		}
	}

	public RelicBattleEntryInfo _0024Iye(int _1, DateTime _1, DateTime _1)
	{
		RelicBattleEntryInfo relicBattleEntryInfo = _0024Hye(_1);
		if (relicBattleEntryInfo != null)
		{
			return relicBattleEntryInfo;
		}
		relicBattleEntryInfo = new RelicBattleEntryInfo(_1);
		relicBattleEntryInfo.StartTime = _1;
		relicBattleEntryInfo.EndTime = _1;
		_0024FPb.m_entryInfos.set_Item(_1, relicBattleEntryInfo);
		_0024FPb._0024scd();
		return relicBattleEntryInfo;
	}

	public RelicBattleEntryInfo _0024jye(int _1, DateTime _1, DateTime _1)
	{
		RelicBattleEntryInfo relicBattleEntryInfo = _0024Hye(_1);
		if (relicBattleEntryInfo != null)
		{
			return relicBattleEntryInfo;
		}
		relicBattleEntryInfo = new RelicBattleEntryInfo(_1);
		relicBattleEntryInfo.StartTime = _1;
		relicBattleEntryInfo.EndTime = _1;
		relicBattleEntryInfo.HisTotalDamageRank = 0;
		relicBattleEntryInfo.HisDamageRank = 0;
		relicBattleEntryInfo.HisSkillRank = 0;
		_0024FPb.m_entryInfos.set_Item(_1, relicBattleEntryInfo);
		_0024FPb._0024scd();
		return relicBattleEntryInfo;
	}

	public RelicBattleLevelInfo _0024Jye(int _1, int _1, bool _1 = true)
	{
		RelicBattleEntryInfo relicBattleEntryInfo = _0024Hye(_1);
		if (relicBattleEntryInfo == null)
		{
			return null;
		}
		RelicBattleLevelInfo value = null;
		if (!relicBattleEntryInfo.LevelInfos.TryGetValue(_1, out value) && _1)
		{
			value = new RelicBattleLevelInfo(_1);
			relicBattleEntryInfo.LevelInfos.set_Item(value.LevelId, value);
			_0024FPb._0024scd();
		}
		return value;
	}

	public void _0024kye(int _1, RelicBattleLevelRecordInfo _1)
	{
		if (_1 != null)
		{
			RelicBattleLevelInfo relicBattleLevelInfo = _0024Jye(_1, _1.LevelId);
			if (!relicBattleLevelInfo.FirstPass)
			{
				relicBattleLevelInfo.FirstPass = true;
			}
			relicBattleLevelInfo.BattleRecordInfo = _1;
			_0024FPb._0024scd();
		}
	}

	public void _0024Kye(int _1, int _1)
	{
		RelicBattleLevelInfo relicBattleLevelInfo = _0024Jye(_1, _1);
		if (!relicBattleLevelInfo.FirstPass)
		{
			relicBattleLevelInfo.FirstPass = true;
			_0024FPb._0024scd();
		}
	}

	public void _0024lye(int _1, int _1)
	{
		RelicBattleLevelInfo relicBattleLevelInfo = _0024Jye(_1, _1, _1: false);
		if (relicBattleLevelInfo != null && relicBattleLevelInfo.BattleRecordInfo != null)
		{
			relicBattleLevelInfo.BattleRecordInfo = null;
			_0024FPb._0024scd();
		}
	}

	public void _0024Lye(int _1, int _1, int _1)
	{
		if (_1 > 0)
		{
			RelicBattleEntryInfo relicBattleEntryInfo = _0024Hye(_1);
			if (relicBattleEntryInfo != null)
			{
				relicBattleEntryInfo.HisTotalDamage.set_Item(_1, _1);
				_0024FPb._0024scd();
			}
		}
	}

	public void _0024mye(int _1, int _1, int _1)
	{
		if (_1 > 0)
		{
			RelicBattleEntryInfo relicBattleEntryInfo = _0024Hye(_1);
			if (relicBattleEntryInfo != null)
			{
				relicBattleEntryInfo.HisDamage.set_Item(_1, _1);
				_0024FPb._0024scd();
			}
		}
	}

	public void _0024Mye(int _1, int _1)
	{
		if (_1 > 0)
		{
			RelicBattleEntryInfo relicBattleEntryInfo = _0024Hye(_1);
			if (relicBattleEntryInfo != null)
			{
				relicBattleEntryInfo.HisDamageRankCharId = _1;
				_0024FPb._0024scd();
			}
		}
	}

	public void _0024nye(int _1, int _1, int _1)
	{
		if (_1 > 0)
		{
			RelicBattleEntryInfo relicBattleEntryInfo = _0024Hye(_1);
			if (relicBattleEntryInfo != null)
			{
				relicBattleEntryInfo.HisSkillDamage.set_Item(_1, _1);
				_0024FPb._0024scd();
			}
		}
	}

	public void _0024Nye(int _1, int _1)
	{
		if (_1 > 0)
		{
			RelicBattleEntryInfo relicBattleEntryInfo = _0024Hye(_1);
			if (relicBattleEntryInfo != null)
			{
				relicBattleEntryInfo.HisSkillRankCharId = _1;
				_0024FPb._0024scd();
			}
		}
	}

	public void _0024oye(List<RelicBattleEntryRankInfo> _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (RelicBattleEntryRankInfo item in _1)
		{
			RelicBattleEntryInfo relicBattleEntryInfo = _0024Hye(item.EntryId);
			if (relicBattleEntryInfo != null)
			{
				relicBattleEntryInfo.HisTotalDamageRank = item.HisTotalDamageRank;
				relicBattleEntryInfo.HisDamageRank = item.HisDamageRank;
				relicBattleEntryInfo.HisSkillRank = item.HisSkillRank;
			}
		}
		_0024FPb._0024scd();
	}
}
