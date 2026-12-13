using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class EquipSeparatorDataSectionBase : DataSection
{
	protected readonly EquipSeparatorEntityInfoUpdateCache m_allEntityCache = new EquipSeparatorEntityInfoUpdateCache();

	protected Dictionary<EquipSeparatorType, int> m_id2CacheIndex = new Dictionary<EquipSeparatorType, int>(EqualityComparer.s_equipSeparatorTypeComparer);

	protected List<EquipSeparatorType> m_incESTypes = new List<EquipSeparatorType>();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_EquipSeparator;
	}

	public override void ClearInitedData()
	{
		m_allEntityCache._0024Enb();
		m_id2CacheIndex.Clear();
		m_incESTypes.Clear();
	}

	public override void _0024UGd()
	{
		base._0024UGd();
		m_incESTypes.Clear();
		foreach (UpdateCache<EquipSeparatorEntityInfo> item in m_allEntityCache._0024Gnb())
		{
			item.Dirty = false;
		}
	}

	public void _0024vUc(EquipSeparatorEntityInfo _1)
	{
		int value = m_allEntityCache._0024Anb(_1);
		m_id2CacheIndex.Add(_1.ESType, value);
	}

	public void _0024VUc(EquipSeparatorEntityInfo _1)
	{
		int value = m_allEntityCache._0024Bnb(_1);
		m_id2CacheIndex.Add(_1.ESType, value);
		m_incESTypes.Add(_1.ESType);
		_0024uGd();
	}

	public void _0024wUc(EquipSeparatorType _1)
	{
		int num = _0024yUc(_1);
		m_allEntityCache._0024Cnb(num);
		m_id2CacheIndex.Remove(_1);
		m_incESTypes.Add(_1);
		_0024uGd();
	}

	public EquipSeparatorEntityInfo _0024WUc(EquipSeparatorType _1)
	{
		if (m_id2CacheIndex.TryGetValue(_1, out var value))
		{
			return m_allEntityCache._0024enb(value).Data;
		}
		return null;
	}

	public IEnumerable<EquipSeparatorEntityInfo> _0024xUc()
	{
		return m_allEntityCache._0024Fnb();
	}

	public void _0024XUc(EquipSeparatorEntityInfo _1)
	{
		int num = _0024yUc(_1.ESType);
		m_allEntityCache._0024enb(num).Dirty = true;
		_0024uGd();
	}

	private int _0024yUc(EquipSeparatorType _1)
	{
		int value = 0;
		if (m_id2CacheIndex.TryGetValue(_1, out value))
		{
			return value;
		}
		DebugUtility._0024rdb("Cant find EquipSeparator cache index");
		return -1;
	}

	public bool _0024YUc()
	{
		if (!_0024ncb())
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
