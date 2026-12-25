using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class EquipSeparatorDataSectionBase : DataSection
{
	protected readonly EquipSeparatorEntityInfoUpdateCache m_allEntityCache = new EquipSeparatorEntityInfoUpdateCache();

	protected Dictionary<EquipSeparatorType, int> m_id2CacheIndex = new Dictionary<EquipSeparatorType, int>(EqualityComparer.s_equipSeparatorTypeComparer);

	protected List<EquipSeparatorType> m_incESTypes = new List<EquipSeparatorType>();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_EquipSeparator;
	}

	public override void ClearInitedData()
	{
		m_allEntityCache._0024KNb();
		m_id2CacheIndex.Clear();
		m_incESTypes.Clear();
	}

	public override void _0024WHd()
	{
		base._0024WHd();
		m_incESTypes.Clear();
		foreach (UpdateCache<EquipSeparatorEntityInfo> item in m_allEntityCache._0024MNb())
		{
			item.Dirty = false;
		}
	}

	public void _0024qVc(EquipSeparatorEntityInfo p1)
	{
		int value = m_allEntityCache._0024GNb(p1);
		m_id2CacheIndex.Add(p1.ESType, value);
	}

	public void _0024QVc(EquipSeparatorEntityInfo p1)
	{
		int value = m_allEntityCache._0024HNb(p1);
		m_id2CacheIndex.Add(p1.ESType, value);
		m_incESTypes.Add(p1.ESType);
		_0024wHd();
	}

	public void _0024rVc(EquipSeparatorType p1)
	{
		int p2 = _0024tVc(p1);
		m_allEntityCache._0024INb(p2);
		m_id2CacheIndex.Remove(p1);
		m_incESTypes.Add(p1);
		_0024wHd();
	}

	public EquipSeparatorEntityInfo _0024RVc(EquipSeparatorType p1)
	{
		if (m_id2CacheIndex.TryGetValue(p1, out var value))
		{
			return m_allEntityCache._0024kNb(value).Data;
		}
		return null;
	}

	public IEnumerable<EquipSeparatorEntityInfo> _0024sVc()
	{
		return m_allEntityCache._0024LNb();
	}

	public void _0024SVc(EquipSeparatorEntityInfo p1)
	{
		int p2 = _0024tVc(p1.ESType);
		m_allEntityCache._0024kNb(p2).Dirty = true;
		_0024wHd();
	}

	private int _0024tVc(EquipSeparatorType p1)
	{
		int value = 0;
		if (m_id2CacheIndex.TryGetValue(p1, out value))
		{
			return value;
		}
		DebugUtility._0024WDb("Cant find EquipSeparator cache index");
		return -1;
	}

	public bool _0024TVc()
	{
		if (!_0024sCb())
		{
			return false;
		}
		if (m_incESTypes.Count == 0)
		{
			return false;
		}
		return true;
	}
}
