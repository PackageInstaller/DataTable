using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class BagItem
{
	[CompilerGenerated]
	private long _0024XY;

	public ItemType m_type;

	public int m_itemId;

	public int m_count;

	[CompilerGenerated]
	private bool _0024yY;

	[JsonIgnore]
	public ConfigDataItemInfo m_cfg;

	public long InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024XY;
		}
		[CompilerGenerated]
		set
		{
			_0024XY = value;
		}
	}

	[JsonIgnore]
	public bool IsLocked
	{
		[CompilerGenerated]
		get
		{
			return _0024yY;
		}
		[CompilerGenerated]
		set
		{
			_0024yY = value;
		}
	}

	[JsonIgnore]
	public ConfigDataItemInfo ItemConfig
	{
		get
		{
			if (m_cfg == null)
			{
				m_cfg = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_itemId);
			}
			return m_cfg;
		}
	}

	public BagItem()
	{
	}

	public BagItem(ItemType _1, int _1)
	{
		m_type = _1;
		m_itemId = _1;
		m_count = 1;
		_0024TDb();
	}

	public BagItem(ItemType _1, int _1, int _1)
	{
		m_type = _1;
		m_itemId = _1;
		m_count = _1;
		_0024TDb();
	}

	public BagItem(BagItem _1)
	{
		m_type = _1.m_type;
		m_itemId = _1.m_itemId;
		m_count = _1.m_count;
		_0024TDb();
	}

	private void _0024TDb()
	{
		InstanceId = _0024vDb(m_type, m_itemId);
	}

	public bool _0024uDb()
	{
		return this is InstanceBagItem;
	}

	public override string ToString()
	{
		return "Type:" + m_type.ToString() + " Id:" + m_itemId + " Count:" + m_count + " instanceId:" + InstanceId + " IsLock:" + IsLocked;
	}

	public static int _0024UDb(BagItem _1, BagItem _1)
	{
		return _1.m_itemId.CompareTo(_1.m_itemId);
	}

	public virtual BagItem _0024dhd()
	{
		return new BagItem(m_type, m_itemId, m_count)
		{
			IsLocked = IsLocked
		};
	}

	public static long _0024vDb(ItemType _1, int _1)
	{
		return ((long)_1 << 32) | (uint)_1;
	}
}
