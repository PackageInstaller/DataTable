using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class EquipSeparatorDataSectionBase : DataSection
{
	protected readonly EquipSeparatorEntityInfoUpdateCache m_allEntityCache = new EquipSeparatorEntityInfoUpdateCache();

	protected Dictionary<EquipSeparatorType, int> m_id2CacheIndex = new Dictionary<EquipSeparatorType, int>(EqualityComparer.s_equipSeparatorTypeComparer);

	protected List<EquipSeparatorType> m_incESTypes = new List<EquipSeparatorType>();

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_EquipSeparator;
	}

	public override void ClearInitedData()
	{
		m_allEntityCache._0024bnb();
		m_id2CacheIndex.Clear();
		m_incESTypes.Clear();
	}

	public override void _0024Scd()
	{
		base._0024Scd();
		m_incESTypes.Clear();
		foreach (UpdateCache<EquipSeparatorEntityInfo> item in m_allEntityCache._0024dnb())
		{
			item.Dirty = false;
		}
	}

	public void _0024aQc(EquipSeparatorEntityInfo _1)
	{
		int value = m_allEntityCache._0024xMb(_1);
		m_id2CacheIndex.Add(_1.ESType, value);
	}

	public void _0024AQc(EquipSeparatorEntityInfo _1)
	{
		int value = m_allEntityCache._0024yMb(_1);
		m_id2CacheIndex.Add(_1.ESType, value);
		m_incESTypes.Add(_1.ESType);
		_0024scd();
	}

	public void _0024bQc(EquipSeparatorType _1)
	{
		int num = _0024dQc(_1);
		m_allEntityCache._0024zMb(num);
		m_id2CacheIndex.Remove(_1);
		m_incESTypes.Add(_1);
		_0024scd();
	}

	public EquipSeparatorEntityInfo _0024BQc(EquipSeparatorType _1)
	{
		if (m_id2CacheIndex.TryGetValue(_1, out var value))
		{
			return m_allEntityCache._0024Anb(value).Data;
		}
		return null;
	}

	public IEnumerable<EquipSeparatorEntityInfo> _0024cQc()
	{
		return m_allEntityCache._0024cnb();
	}

	public void _0024CQc(EquipSeparatorEntityInfo _1)
	{
		int num = _0024dQc(_1.ESType);
		m_allEntityCache._0024Anb(num).Dirty = true;
		_0024scd();
	}

	private int _0024dQc(EquipSeparatorType _1)
	{
		int value = 0;
		if (m_id2CacheIndex.TryGetValue(_1, out value))
		{
			return value;
		}
		DebugUtility._0024Pdb("Cant find EquipSeparator cache index");
		return -1;
	}

	public bool _0024DQc()
	{
		if (!_0024Lcb())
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
