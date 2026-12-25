using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class RelicBattleDataContainerBase : IRelicBattleDataContainerBase
{
	private RelicBattleDataSectionBase _0024YSb;

	public virtual void _0024xFD(RelicBattleDataSectionBase p1)
	{
		_0024YSb = p1;
	}

	public IEnumerable<RelicBattleEntryInfo> _0024ggE()
	{
		foreach (KeyValuePair<int, RelicBattleEntryInfo> entryInfo in _0024YSb.m_entryInfos)
		{
			yield return entryInfo.Value;
		}
	}

	public RelicBattleEntryInfo _0024GgE(int p1)
	{
		if (_0024YSb.m_entryInfos.TryGetValue(p1, out var value))
		{
			return value;
		}
		return null;
	}

	public void _0024hgE(int p1)
	{
		if (_0024YSb.m_entryInfos.Remove(p1))
		{
			_0024YSb._0024wHd();
		}
	}

	public RelicBattleEntryInfo _0024HgE(int p1, DateTime p2, DateTime p3)
	{
		RelicBattleEntryInfo relicBattleEntryInfo = _0024GgE(p1);
		if (relicBattleEntryInfo != null)
		{
			return relicBattleEntryInfo;
		}
		relicBattleEntryInfo = new RelicBattleEntryInfo(p1);
		relicBattleEntryInfo.StartTime = p2;
		relicBattleEntryInfo.EndTime = p3;
		_0024YSb.m_entryInfos.set_Item(p1, relicBattleEntryInfo);
		_0024YSb._0024wHd();
		return relicBattleEntryInfo;
	}

	public RelicBattleEntryInfo _0024igE(int p1, DateTime p2, DateTime p3)
	{
		RelicBattleEntryInfo relicBattleEntryInfo = _0024GgE(p1);
		if (relicBattleEntryInfo != null)
		{
			return relicBattleEntryInfo;
		}
		relicBattleEntryInfo = new RelicBattleEntryInfo(p1);
		relicBattleEntryInfo.StartTime = p2;
		relicBattleEntryInfo.EndTime = p3;
		relicBattleEntryInfo.HisTotalDamageRank = 0;
		relicBattleEntryInfo.HisDamageRank = 0;
		relicBattleEntryInfo.HisSkillRank = 0;
		_0024YSb.m_entryInfos.set_Item(p1, relicBattleEntryInfo);
		_0024YSb._0024wHd();
		return relicBattleEntryInfo;
	}

	public RelicBattleLevelInfo _0024IgE(int p1, int p2, bool p3 = true)
	{
		RelicBattleEntryInfo relicBattleEntryInfo = _0024GgE(p1);
		if (relicBattleEntryInfo == null)
		{
			return null;
		}
		RelicBattleLevelInfo value = null;
		if (!relicBattleEntryInfo.LevelInfos.TryGetValue(p2, out value) && p3)
		{
			value = new RelicBattleLevelInfo(p2);
			relicBattleEntryInfo.LevelInfos.set_Item(value.LevelId, value);
			_0024YSb._0024wHd();
		}
		return value;
	}

	public void _0024jgE(int p1, RelicBattleLevelRecordInfo p2)
	{
		if (p2 != null)
		{
			RelicBattleLevelInfo relicBattleLevelInfo = _0024IgE(p1, p2.LevelId);
			if (!relicBattleLevelInfo.FirstPass)
			{
				relicBattleLevelInfo.FirstPass = true;
			}
			relicBattleLevelInfo.BattleRecordInfo = p2;
			_0024YSb._0024wHd();
		}
	}

	public void _0024JgE(int p1, int p2)
	{
		RelicBattleLevelInfo relicBattleLevelInfo = _0024IgE(p1, p2);
		if (!relicBattleLevelInfo.FirstPass)
		{
			relicBattleLevelInfo.FirstPass = true;
			_0024YSb._0024wHd();
		}
	}

	public void _0024kgE(int p1, int p2)
	{
		RelicBattleLevelInfo relicBattleLevelInfo = _0024IgE(p1, p2, p3: false);
		if (relicBattleLevelInfo != null && relicBattleLevelInfo.BattleRecordInfo != null)
		{
			relicBattleLevelInfo.BattleRecordInfo = null;
			_0024YSb._0024wHd();
		}
	}

	public void _0024KgE(int p1, int p2, int p3)
	{
		if (p3 > 0)
		{
			RelicBattleEntryInfo relicBattleEntryInfo = _0024GgE(p1);
			if (relicBattleEntryInfo != null)
			{
				relicBattleEntryInfo.HisTotalDamage.set_Item(p2, p3);
				_0024YSb._0024wHd();
			}
		}
	}

	public void _0024lgE(int p1, int p2, int p3)
	{
		if (p3 > 0)
		{
			RelicBattleEntryInfo relicBattleEntryInfo = _0024GgE(p1);
			if (relicBattleEntryInfo != null)
			{
				relicBattleEntryInfo.HisDamage.set_Item(p2, p3);
				_0024YSb._0024wHd();
			}
		}
	}

	public void _0024LgE(int p1, int p2)
	{
		if (p2 > 0)
		{
			RelicBattleEntryInfo relicBattleEntryInfo = _0024GgE(p1);
			if (relicBattleEntryInfo != null)
			{
				relicBattleEntryInfo.HisDamageRankCharId = p2;
				_0024YSb._0024wHd();
			}
		}
	}

	public void _0024mgE(int p1, int p2, int p3)
	{
		if (p3 > 0)
		{
			RelicBattleEntryInfo relicBattleEntryInfo = _0024GgE(p1);
			if (relicBattleEntryInfo != null)
			{
				relicBattleEntryInfo.HisSkillDamage.set_Item(p2, p3);
				_0024YSb._0024wHd();
			}
		}
	}

	public void _0024MgE(int p1, int p2)
	{
		if (p2 > 0)
		{
			RelicBattleEntryInfo relicBattleEntryInfo = _0024GgE(p1);
			if (relicBattleEntryInfo != null)
			{
				relicBattleEntryInfo.HisSkillRankCharId = p2;
				_0024YSb._0024wHd();
			}
		}
	}

	public void _0024ngE(List<RelicBattleEntryRankInfo> p1)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (RelicBattleEntryRankInfo item in p1)
		{
			RelicBattleEntryInfo relicBattleEntryInfo = _0024GgE(item.EntryId);
			if (relicBattleEntryInfo != null)
			{
				relicBattleEntryInfo.HisTotalDamageRank = item.HisTotalDamageRank;
				relicBattleEntryInfo.HisDamageRank = item.HisDamageRank;
				relicBattleEntryInfo.HisSkillRank = item.HisSkillRank;
			}
		}
		_0024YSb._0024wHd();
	}
}
