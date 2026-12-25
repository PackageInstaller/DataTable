using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BagDataContainerBase : IBagDataContainerBase
{
	protected BagDataSectionBase m_dsBase;

	protected Dictionary<long, int> m_soulInsId2CharId = new Dictionary<long, int>();

	protected Dictionary<long, int> m_scrollInstanceId2CharId = new Dictionary<long, int>();

	public virtual void _0024NUe(BagDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public Dictionary<long, int> _0024dUe()
	{
		return m_scrollInstanceId2CharId;
	}

	public void _0024DUe()
	{
		m_scrollInstanceId2CharId.Clear();
	}

	public void _0024eUe(long p1, bool p2)
	{
		BagItem bagItem = _0024Xue<BagItem>(p1);
		if (bagItem != null)
		{
			_0024EUe(bagItem);
			bagItem.IsLocked = p2;
			m_dsBase._0024wHd();
		}
	}

	public void _0024aUe(long p1, int p2)
	{
		m_soulInsId2CharId.set_Item(p1, p2);
	}

	public void _0024AUe(long p1)
	{
		if (m_soulInsId2CharId.ContainsKey(p1))
		{
			m_soulInsId2CharId.Remove(p1);
		}
	}

	public Dictionary<long, int> _0024bUe()
	{
		return m_soulInsId2CharId;
	}

	public void _0024BUe()
	{
		m_soulInsId2CharId.Clear();
	}

	public void _0024cUe(long p1, int p2)
	{
		m_scrollInstanceId2CharId.set_Item(p1, p2);
	}

	public void _0024CUe(long p1)
	{
		if (m_scrollInstanceId2CharId.ContainsKey(p1))
		{
			m_scrollInstanceId2CharId.Remove(p1);
		}
	}

	public void _0024EUe(BagItem p1)
	{
		_0024rtc(p1).Dirty = true;
		m_dsBase._0024wHd();
	}

	public void _0024Yue(ItemType p1, int p2, int p3)
	{
		BagItem bagItem = _0024xue<BagItem>(p1, p2);
		if (bagItem == null)
		{
			foreach (BagItem item in BagItemHelper._0024omB(p1, p2, p3))
			{
				int value = m_dsBase.m_bagUpdateCache._0024HNb(item);
				m_dsBase.m_instanceId2CacheIndex.Add(item.InstanceId, value);
			}
			m_dsBase._0024wHd();
		}
		else
		{
			UpdateCache<BagItem> updateCache = _0024rtc(bagItem);
			updateCache.Data.m_count += p3;
			updateCache.Dirty = true;
			m_dsBase._0024wHd();
		}
	}

	public void _0024zue(BagItem p1)
	{
		UpdateCache<BagItem> updateCache = _0024rtc(p1);
		if (updateCache == null)
		{
			int value = m_dsBase.m_bagUpdateCache._0024HNb(p1);
			m_dsBase.m_instanceId2CacheIndex.Add(p1.InstanceId, value);
			m_dsBase._0024wHd();
		}
		else
		{
			updateCache.Data.m_count += p1.m_count;
			updateCache.Dirty = true;
			m_dsBase._0024wHd();
		}
	}

	public void _0024Zue(long p1, int p2)
	{
		BagItem bagItem = _0024Xue<BagItem>(p1);
		if (bagItem == null)
		{
			return;
		}
		UpdateCache<BagItem> updateCache = _0024rtc(bagItem);
		if (updateCache != null && updateCache.Data != null)
		{
			updateCache.Data.m_count -= p2;
			if (updateCache.Data.m_count <= 0)
			{
				int p3 = _0024Rtc(bagItem);
				m_dsBase.m_bagUpdateCache._0024INb(p3);
				m_dsBase.m_instanceId2CacheIndex.Remove(bagItem.InstanceId);
			}
			else
			{
				updateCache.Dirty = true;
			}
			m_dsBase._0024wHd();
		}
	}

	public IEnumerable<T> _0024Wue<T>(ItemType p1) where T : BagItem
	{
		foreach (BagItem item in m_dsBase.m_bagUpdateCache._0024LNb())
		{
			if (item is T val && val.m_type == p1)
			{
				yield return val;
			}
		}
	}

	public T _0024xue<T>(ItemType p1, int p2, Predicate<T> p3 = null) where T : BagItem
	{
		if (!BagItemHelper._0024xmB(p1))
		{
			long p4 = BagItem._0024AEb(p1, p2);
			return _0024Xue<T>(p4);
		}
		foreach (BagItem item in m_dsBase.m_bagUpdateCache._0024LNb())
		{
			if (item is T val && val.m_type == p1 && val.m_itemId == p2)
			{
				if (p3 == null)
				{
					return val;
				}
				if (p3(val))
				{
					return val;
				}
			}
		}
		return null;
	}

	public T _0024Xue<T>(long p1) where T : BagItem
	{
		if (m_dsBase.m_instanceId2CacheIndex.TryGetValue(p1, out var value))
		{
			UpdateCache<BagItem> updateCache = m_dsBase.m_bagUpdateCache._0024kNb(value);
			if (updateCache != null)
			{
				return updateCache.Data as T;
			}
		}
		return null;
	}

	public IEnumerable<T> _0024yue<T>() where T : BagItem
	{
		foreach (BagItem item in m_dsBase.m_bagUpdateCache._0024LNb())
		{
			if (item is T val)
			{
				yield return val;
			}
		}
	}

	private UpdateCache<BagItem> _0024rtc(BagItem p1)
	{
		int p2 = _0024Rtc(p1);
		return m_dsBase.m_bagUpdateCache._0024kNb(p2);
	}

	private int _0024Rtc(BagItem p1)
	{
		if (!m_dsBase.m_instanceId2CacheIndex.TryGetValue(p1.InstanceId, out var value))
		{
			return int.MinValue;
		}
		return value;
	}

	public int _0024fUe()
	{
		return m_dsBase.m_instanceId2CacheIndex.Count;
	}

	public void _0024FUe(long p1, bool p2)
	{
		SoulItemInfo soulItemInfo = _0024Xue<SoulItemInfo>(p1);
		if (soulItemInfo != null)
		{
			soulItemInfo.PreDiscard = p2;
			m_dsBase._0024wHd();
			_0024EUe(soulItemInfo);
		}
	}

	public void _0024gUe(List<SoulRemakeWaitSelectItemInfo> p1)
	{
		m_dsBase.m_soulRemakeWaitSelectItems.Clear();
		m_dsBase.m_soulRemakeWaitSelectItems.AddRange(p1);
		m_dsBase._0024wHd();
	}

	public IEnumerable<SoulRemakeWaitSelectItemInfo> _0024GUe()
	{
		return m_dsBase.m_soulRemakeWaitSelectItems;
	}

	public void _0024hUe()
	{
		m_dsBase.m_soulRemakeWaitSelectItems.Clear();
		m_dsBase._0024wHd();
	}

	public void _0024HUe(long p1, int p2)
	{
		SoulItemInfo soulItemInfo = _0024Xue<SoulItemInfo>(p1);
		soulItemInfo.m_redefineLockPropertyId = p2;
		_0024EUe(soulItemInfo);
	}

	public int _0024iUe()
	{
		return m_dsBase.m_soulRefineLuckValue;
	}

	public void _0024IUe(long p1)
	{
		SoulItemInfo soulItemInfo = _0024Xue<SoulItemInfo>(p1);
		PropertiesId propertyId = (PropertiesId)soulItemInfo.m_redefineLockPropertyId;
		soulItemInfo.AdvanceProperties.Find((CommonPropertyInfo commonPropertyInfo) => commonPropertyInfo.Id == propertyId).Value += 100;
		_0024EUe(soulItemInfo);
	}

	public void _0024jUe(int p1)
	{
		m_dsBase.m_soulRefineLuckValue = p1;
		m_dsBase._0024wHd();
	}

	public int _0024JUe()
	{
		return m_dsBase.m_handbook.Count;
	}

	public DateTime _0024kUe(int p1)
	{
		if (m_dsBase.m_handbook.TryGetValue(p1, out var value))
		{
			return value;
		}
		return DateTime.MinValue;
	}

	public IEnumerable<KeyValuePair<int, DateTime>> _0024KUe()
	{
		return m_dsBase.m_handbook;
	}

	public void _0024lUe(int p1, DateTime p2)
	{
		if (!m_dsBase.m_handbook.ContainsKey(p1))
		{
			m_dsBase.m_handbook.Add(p1, p2);
			m_dsBase._0024wHd();
		}
	}

	public int _0024LUe()
	{
		return m_dsBase.m_soulExtraCapacity;
	}

	public void _0024mUe(int p1, bool p2)
	{
		if (p2)
		{
			if (m_dsBase.LockedFragmentIds.Add(p1))
			{
				m_dsBase._0024wHd();
			}
		}
		else if (m_dsBase.LockedFragmentIds.Remove(p1))
		{
			m_dsBase._0024wHd();
		}
	}

	public IEnumerable<int> _0024MUe()
	{
		return m_dsBase.LockedFragmentIds;
	}

	public bool _0024nUe(int p1)
	{
		return m_dsBase.LockedFragmentIds.Contains(p1);
	}
}
