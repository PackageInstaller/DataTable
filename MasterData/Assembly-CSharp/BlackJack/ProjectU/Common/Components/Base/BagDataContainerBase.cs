using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BagDataContainerBase : IBagDataContainerBase
{
	protected BagDataSectionBase m_dsBase;

	protected Dictionary<long, int> m_soulInsId2CharId = new Dictionary<long, int>();

	protected Dictionary<long, int> m_scrollInstanceId2CharId = new Dictionary<long, int>();

	public virtual void _0024Yte(BagDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public Dictionary<long, int> _0024ote()
	{
		return m_scrollInstanceId2CharId;
	}

	public void _0024Ote()
	{
		m_scrollInstanceId2CharId.Clear();
	}

	public void _0024pte(long _1, bool _1)
	{
		BagItem bagItem = _0024Ite<BagItem>(_1);
		if (bagItem != null)
		{
			_0024Pte(bagItem);
			bagItem.IsLocked = _1;
			m_dsBase._0024uGd();
		}
	}

	public void _0024lte(long _1, int _1)
	{
		m_soulInsId2CharId.set_Item(_1, _1);
	}

	public void _0024Lte(long _1)
	{
		if (m_soulInsId2CharId.ContainsKey(_1))
		{
			m_soulInsId2CharId.Remove(_1);
		}
	}

	public Dictionary<long, int> _0024mte()
	{
		return m_soulInsId2CharId;
	}

	public void _0024Mte()
	{
		m_soulInsId2CharId.Clear();
	}

	public void _0024nte(long _1, int _1)
	{
		m_scrollInstanceId2CharId.set_Item(_1, _1);
	}

	public void _0024Nte(long _1)
	{
		if (m_scrollInstanceId2CharId.ContainsKey(_1))
		{
			m_scrollInstanceId2CharId.Remove(_1);
		}
	}

	public void _0024Pte(BagItem _1)
	{
		_0024xsc(_1).Dirty = true;
		m_dsBase._0024uGd();
	}

	public void _0024Jte(ItemType _1, int _1, int _1)
	{
		BagItem bagItem = _0024ite<BagItem>(_1, _1);
		if (bagItem == null)
		{
			foreach (BagItem item in BagItemHelper._0024FLB(_1, _1, _1))
			{
				int value = m_dsBase.m_bagUpdateCache._0024Bnb(item);
				m_dsBase.m_instanceId2CacheIndex.Add(item.InstanceId, value);
			}
			m_dsBase._0024uGd();
		}
		else
		{
			UpdateCache<BagItem> updateCache = _0024xsc(bagItem);
			updateCache.Data.m_count += _1;
			updateCache.Dirty = true;
			m_dsBase._0024uGd();
		}
	}

	public void _0024kte(BagItem _1)
	{
		UpdateCache<BagItem> updateCache = _0024xsc(_1);
		if (updateCache == null)
		{
			int value = m_dsBase.m_bagUpdateCache._0024Bnb(_1);
			m_dsBase.m_instanceId2CacheIndex.Add(_1.InstanceId, value);
			m_dsBase._0024uGd();
		}
		else
		{
			updateCache.Data.m_count += _1.m_count;
			updateCache.Dirty = true;
			m_dsBase._0024uGd();
		}
	}

	public void _0024Kte(long _1, int _1)
	{
		BagItem bagItem = _0024Ite<BagItem>(_1);
		if (bagItem == null)
		{
			return;
		}
		UpdateCache<BagItem> updateCache = _0024xsc(bagItem);
		if (updateCache != null && updateCache.Data != null)
		{
			updateCache.Data.m_count -= _1;
			if (updateCache.Data.m_count <= 0)
			{
				int num = _0024Xsc(bagItem);
				m_dsBase.m_bagUpdateCache._0024Cnb(num);
				m_dsBase.m_instanceId2CacheIndex.Remove(bagItem.InstanceId);
			}
			else
			{
				updateCache.Dirty = true;
			}
			m_dsBase._0024uGd();
		}
	}

	public IEnumerable<T> _0024Hte<T>(ItemType _1) where T : BagItem
	{
		foreach (BagItem item in m_dsBase.m_bagUpdateCache._0024Fnb())
		{
			if (item is T val && val.m_type == _1)
			{
				yield return val;
			}
		}
	}

	public T _0024ite<T>(ItemType _1, int _1, Predicate<T> _1 = null) where T : BagItem
	{
		if (!BagItemHelper._0024OLB(_1))
		{
			long num = BagItem._0024vDb(_1, _1);
			return _0024Ite<T>(num);
		}
		foreach (BagItem item in m_dsBase.m_bagUpdateCache._0024Fnb())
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

	public T _0024Ite<T>(long _1) where T : BagItem
	{
		if (m_dsBase.m_instanceId2CacheIndex.TryGetValue(_1, out var value))
		{
			UpdateCache<BagItem> updateCache = m_dsBase.m_bagUpdateCache._0024enb(value);
			if (updateCache != null)
			{
				return updateCache.Data as T;
			}
		}
		return null;
	}

	public IEnumerable<T> _0024jte<T>() where T : BagItem
	{
		foreach (BagItem item in m_dsBase.m_bagUpdateCache._0024Fnb())
		{
			if (item is T val)
			{
				yield return val;
			}
		}
	}

	private UpdateCache<BagItem> _0024xsc(BagItem _1)
	{
		int num = _0024Xsc(_1);
		return m_dsBase.m_bagUpdateCache._0024enb(num);
	}

	private int _0024Xsc(BagItem _1)
	{
		if (!m_dsBase.m_instanceId2CacheIndex.TryGetValue(_1.InstanceId, out var value))
		{
			return int.MinValue;
		}
		return value;
	}

	public int _0024qte()
	{
		return m_dsBase.m_instanceId2CacheIndex.Count;
	}

	public void _0024Qte(long _1, bool _1)
	{
		SoulItemInfo soulItemInfo = _0024Ite<SoulItemInfo>(_1);
		if (soulItemInfo != null)
		{
			soulItemInfo.PreDiscard = _1;
			m_dsBase._0024uGd();
			_0024Pte(soulItemInfo);
		}
	}

	public void _0024rte(List<SoulRemakeWaitSelectItemInfo> _1)
	{
		m_dsBase.m_soulRemakeWaitSelectItems.Clear();
		m_dsBase.m_soulRemakeWaitSelectItems.AddRange(_1);
		m_dsBase._0024uGd();
	}

	public IEnumerable<SoulRemakeWaitSelectItemInfo> _0024Rte()
	{
		return m_dsBase.m_soulRemakeWaitSelectItems;
	}

	public void _0024ste()
	{
		m_dsBase.m_soulRemakeWaitSelectItems.Clear();
		m_dsBase._0024uGd();
	}

	public void _0024Ste(long _1, int _1)
	{
		SoulItemInfo soulItemInfo = _0024Ite<SoulItemInfo>(_1);
		soulItemInfo.m_redefineLockPropertyId = _1;
		_0024Pte(soulItemInfo);
	}

	public int _0024tte()
	{
		return m_dsBase.m_soulRefineLuckValue;
	}

	public void _0024Tte(long _1)
	{
		SoulItemInfo soulItemInfo = _0024Ite<SoulItemInfo>(_1);
		PropertiesId propertyId = (PropertiesId)soulItemInfo.m_redefineLockPropertyId;
		soulItemInfo.AdvanceProperties.Find((CommonPropertyInfo commonPropertyInfo) => commonPropertyInfo.Id == propertyId).Value += 100;
		_0024Pte(soulItemInfo);
	}

	public void _0024ute(int _1)
	{
		m_dsBase.m_soulRefineLuckValue = _1;
		m_dsBase._0024uGd();
	}

	public int _0024Ute()
	{
		return m_dsBase.m_handbook.Count;
	}

	public DateTime _0024vte(int _1)
	{
		if (m_dsBase.m_handbook.TryGetValue(_1, out var value))
		{
			return value;
		}
		return DateTime.MinValue;
	}

	public IEnumerable<KeyValuePair<int, DateTime>> _0024Vte()
	{
		return m_dsBase.m_handbook;
	}

	public void _0024wte(int _1, DateTime _1)
	{
		if (!m_dsBase.m_handbook.ContainsKey(_1))
		{
			m_dsBase.m_handbook.Add(_1, _1);
			m_dsBase._0024uGd();
		}
	}

	public int _0024Wte()
	{
		return m_dsBase.m_soulExtraCapacity;
	}

	public void _0024xte(int _1, bool _1)
	{
		if (_1)
		{
			if (m_dsBase.LockedFragmentIds.Add(_1))
			{
				m_dsBase._0024uGd();
			}
		}
		else if (m_dsBase.LockedFragmentIds.Remove(_1))
		{
			m_dsBase._0024uGd();
		}
	}

	public IEnumerable<int> _0024Xte()
	{
		return m_dsBase.LockedFragmentIds;
	}

	public bool _0024yte(int _1)
	{
		return m_dsBase.LockedFragmentIds.Contains(_1);
	}
}
