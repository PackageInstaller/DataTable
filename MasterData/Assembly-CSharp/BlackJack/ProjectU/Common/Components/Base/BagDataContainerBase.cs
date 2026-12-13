using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BagDataContainerBase : IBagDataContainerBase
{
	protected BagDataSectionBase m_dsBase;

	protected Dictionary<long, int> m_soulInsId2CharId = new Dictionary<long, int>();

	protected Dictionary<long, int> m_scrollInstanceId2CharId = new Dictionary<long, int>();

	public virtual void _0024Ene(BagDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public Dictionary<long, int> _0024uMe()
	{
		return m_scrollInstanceId2CharId;
	}

	public void _0024UMe()
	{
		m_scrollInstanceId2CharId.Clear();
	}

	public void _0024vMe(long _1, bool _1)
	{
		BagItem bagItem = _0024OMe<BagItem>(_1);
		if (bagItem != null)
		{
			_0024VMe(bagItem);
			bagItem.IsLocked = _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024rMe(long _1, int _1)
	{
		m_soulInsId2CharId.set_Item(_1, _1);
	}

	public void _0024RMe(long _1)
	{
		if (m_soulInsId2CharId.ContainsKey(_1))
		{
			m_soulInsId2CharId.Remove(_1);
		}
	}

	public Dictionary<long, int> _0024sMe()
	{
		return m_soulInsId2CharId;
	}

	public void _0024SMe()
	{
		m_soulInsId2CharId.Clear();
	}

	public void _0024tMe(long _1, int _1)
	{
		m_scrollInstanceId2CharId.set_Item(_1, _1);
	}

	public void _0024TMe(long _1)
	{
		if (m_scrollInstanceId2CharId.ContainsKey(_1))
		{
			m_scrollInstanceId2CharId.Remove(_1);
		}
	}

	public void _0024VMe(BagItem _1)
	{
		_0024fOc(_1).Dirty = true;
		m_dsBase._0024scd();
	}

	public void _0024PMe(ItemType _1, int _1, int _1)
	{
		BagItem bagItem = _0024oMe<BagItem>(_1, _1);
		if (bagItem == null)
		{
			foreach (BagItem item in BagItemHelper._0024GKB(_1, _1, _1))
			{
				int value = m_dsBase.m_bagUpdateCache._0024yMb(item);
				m_dsBase.m_instanceId2CacheIndex.Add(item.InstanceId, value);
			}
			m_dsBase._0024scd();
		}
		else
		{
			UpdateCache<BagItem> updateCache = _0024fOc(bagItem);
			updateCache.Data.m_count += _1;
			updateCache.Dirty = true;
			m_dsBase._0024scd();
		}
	}

	public void _0024qMe(BagItem _1)
	{
		UpdateCache<BagItem> updateCache = _0024fOc(_1);
		if (updateCache == null)
		{
			int value = m_dsBase.m_bagUpdateCache._0024yMb(_1);
			m_dsBase.m_instanceId2CacheIndex.Add(_1.InstanceId, value);
			m_dsBase._0024scd();
		}
		else
		{
			updateCache.Data.m_count += _1.m_count;
			updateCache.Dirty = true;
			m_dsBase._0024scd();
		}
	}

	public void _0024QMe(long _1, int _1)
	{
		BagItem bagItem = _0024OMe<BagItem>(_1);
		if (bagItem == null)
		{
			return;
		}
		UpdateCache<BagItem> updateCache = _0024fOc(bagItem);
		if (updateCache != null && updateCache.Data != null)
		{
			updateCache.Data.m_count -= _1;
			if (updateCache.Data.m_count <= 0)
			{
				int num = _0024FOc(bagItem);
				m_dsBase.m_bagUpdateCache._0024zMb(num);
				m_dsBase.m_instanceId2CacheIndex.Remove(bagItem.InstanceId);
			}
			else
			{
				updateCache.Dirty = true;
			}
			m_dsBase._0024scd();
		}
	}

	public IEnumerable<T> _0024NMe<T>(ItemType _1) where T : BagItem
	{
		foreach (BagItem item in m_dsBase.m_bagUpdateCache._0024cnb())
		{
			if (item is T val && val.m_type == _1)
			{
				yield return val;
			}
		}
	}

	public T _0024oMe<T>(ItemType _1, int _1, Predicate<T> _1 = null) where T : BagItem
	{
		if (!BagItemHelper._0024PKB(_1))
		{
			long num = BagItem._0024TDb(_1, _1);
			return _0024OMe<T>(num);
		}
		foreach (BagItem item in m_dsBase.m_bagUpdateCache._0024cnb())
		{
			if (item is T val && val.m_type == _1 && val.m_itemId == _1)
			{
				if (_1 == null)
				{
					return val;
				}
				if (_1(val))
				{
					return val;
				}
			}
		}
		return null;
	}

	public T _0024OMe<T>(long _1) where T : BagItem
	{
		if (m_dsBase.m_instanceId2CacheIndex.TryGetValue(_1, out var value))
		{
			UpdateCache<BagItem> updateCache = m_dsBase.m_bagUpdateCache._0024Anb(value);
			if (updateCache != null)
			{
				return updateCache.Data as T;
			}
		}
		return null;
	}

	public IEnumerable<T> _0024pMe<T>() where T : BagItem
	{
		foreach (BagItem item in m_dsBase.m_bagUpdateCache._0024cnb())
		{
			if (item is T val)
			{
				yield return val;
			}
		}
	}

	private UpdateCache<BagItem> _0024fOc(BagItem _1)
	{
		int num = _0024FOc(_1);
		return m_dsBase.m_bagUpdateCache._0024Anb(num);
	}

	private int _0024FOc(BagItem _1)
	{
		if (!m_dsBase.m_instanceId2CacheIndex.TryGetValue(_1.InstanceId, out var value))
		{
			return int.MinValue;
		}
		return value;
	}

	public int _0024wMe()
	{
		return m_dsBase.m_instanceId2CacheIndex.Count;
	}

	public void _0024WMe(long _1, bool _1)
	{
		SoulItemInfo soulItemInfo = _0024OMe<SoulItemInfo>(_1);
		if (soulItemInfo != null)
		{
			soulItemInfo.PreDiscard = _1;
			m_dsBase._0024scd();
			_0024VMe(soulItemInfo);
		}
	}

	public void _0024xMe(List<SoulRemakeWaitSelectItemInfo> _1)
	{
		m_dsBase.m_soulRemakeWaitSelectItems.Clear();
		m_dsBase.m_soulRemakeWaitSelectItems.AddRange(_1);
		m_dsBase._0024scd();
	}

	public IEnumerable<SoulRemakeWaitSelectItemInfo> _0024XMe()
	{
		return m_dsBase.m_soulRemakeWaitSelectItems;
	}

	public void _0024yMe()
	{
		m_dsBase.m_soulRemakeWaitSelectItems.Clear();
		m_dsBase._0024scd();
	}

	public void _0024YMe(long _1, int _1)
	{
		SoulItemInfo soulItemInfo = _0024OMe<SoulItemInfo>(_1);
		soulItemInfo.m_redefineLockPropertyId = _1;
		_0024VMe(soulItemInfo);
	}

	public int _0024zMe()
	{
		return m_dsBase.m_soulRefineLuckValue;
	}

	public void _0024ZMe(long _1)
	{
		SoulItemInfo soulItemInfo = _0024OMe<SoulItemInfo>(_1);
		PropertiesId propertyId = (PropertiesId)soulItemInfo.m_redefineLockPropertyId;
		soulItemInfo.AdvanceProperties.Find((CommonPropertyInfo commonPropertyInfo) => commonPropertyInfo.Id == propertyId).Value += 100;
		_0024VMe(soulItemInfo);
	}

	public void _0024ane(int _1)
	{
		m_dsBase.m_soulRefineLuckValue = _1;
		m_dsBase._0024scd();
	}

	public int _0024Ane()
	{
		return m_dsBase.m_handbook.Count;
	}

	public DateTime _0024bne(int _1)
	{
		if (m_dsBase.m_handbook.TryGetValue(_1, out var value))
		{
			return value;
		}
		return DateTime.MinValue;
	}

	public IEnumerable<KeyValuePair<int, DateTime>> _0024Bne()
	{
		return m_dsBase.m_handbook;
	}

	public void _0024cne(int _1, DateTime _1)
	{
		if (!m_dsBase.m_handbook.ContainsKey(_1))
		{
			m_dsBase.m_handbook.Add(_1, _1);
			m_dsBase._0024scd();
		}
	}

	public int _0024Cne()
	{
		return m_dsBase.m_soulExtraCapacity;
	}

	public void _0024dne(int _1, bool _1)
	{
		if (_1)
		{
			if (m_dsBase.LockedFragmentIds.Add(_1))
			{
				m_dsBase._0024scd();
			}
		}
		else if (m_dsBase.LockedFragmentIds.Remove(_1))
		{
			m_dsBase._0024scd();
		}
	}

	public IEnumerable<int> _0024Dne()
	{
		return m_dsBase.LockedFragmentIds;
	}

	public bool _0024ene(int _1)
	{
		return m_dsBase.LockedFragmentIds.Contains(_1);
	}
}
