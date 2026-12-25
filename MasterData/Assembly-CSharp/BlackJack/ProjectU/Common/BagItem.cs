using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class BagItem
{
	[CompilerGenerated]
	private long _0024oz;

	public ItemType m_type;

	public int m_itemId;

	public int m_count;

	[CompilerGenerated]
	private bool _0024Oz;

	[JsonIgnore]
	public ConfigDataItemInfo m_cfg;

	public long InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024oz;
		}
		[CompilerGenerated]
		set
		{
			_0024oz = value;
		}
	}

	[JsonIgnore]
	public bool IsLocked
	{
		[CompilerGenerated]
		get
		{
			return _0024Oz;
		}
		[CompilerGenerated]
		set
		{
			_0024Oz = value;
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

	public BagItem(ItemType p1, int p2)
	{
		m_type = p1;
		m_itemId = p2;
		m_count = 1;
		_0024zeb();
	}

	public BagItem(ItemType p1, int p2, int p3)
	{
		m_type = p1;
		m_itemId = p2;
		m_count = p3;
		_0024zeb();
	}

	public BagItem(BagItem p1)
	{
		m_type = p1.m_type;
		m_itemId = p1.m_itemId;
		m_count = p1.m_count;
		_0024zeb();
	}

	private void _0024zeb()
	{
		InstanceId = _0024AEb(m_type, m_itemId);
	}

	public bool _0024Zeb()
	{
		return this is InstanceBagItem;
	}

	public override string ToString()
	{
		return "Type:" + m_type.ToString() + " Id:" + m_itemId + " Count:" + m_count + " instanceId:" + InstanceId + " IsLock:" + IsLocked;
	}

	public static int _0024aEb(BagItem p1, BagItem p2)
	{
		return p1.m_itemId.CompareTo(p2.m_itemId);
	}

	public virtual BagItem _0024fid()
	{
		return new BagItem(m_type, m_itemId, m_count)
		{
			IsLocked = IsLocked
		};
	}

	public static long _0024AEb(ItemType p1, int p2)
	{
		return ((long)p1 << 32) | (uint)p2;
	}
}
