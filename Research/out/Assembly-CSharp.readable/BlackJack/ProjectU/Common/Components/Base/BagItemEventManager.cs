using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BagItemEventManager
{
	private class ItemEventUnit
	{
		[CompilerGenerated]
		private ItemType _0024mib;

		[CompilerGenerated]
		private int _0024Mib;

		[CompilerGenerated]
		private Action<BagItem> _0024nib;

		private ItemType _0024a
		{
			[CompilerGenerated]
			get
			{
				return _0024mib;
			}
			[CompilerGenerated]
			set
			{
				_0024mib = value;
			}
		}

		public int ItemId
		{
			[CompilerGenerated]
			get
			{
				return _0024Mib;
			}
			[CompilerGenerated]
			set
			{
				_0024Mib = value;
			}
		}

		public event Action<BagItem> EventOnChange
		{
			[CompilerGenerated]
			add
			{
				Action<BagItem> action = _0024nib;
				Action<BagItem> action2;
				do
				{
					action2 = action;
					Action<BagItem> value2 = (Action<BagItem>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref _0024nib, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<BagItem> action = _0024nib;
				Action<BagItem> action2;
				do
				{
					action2 = action;
					Action<BagItem> value2 = (Action<BagItem>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref _0024nib, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public ItemEventUnit(ItemType p1, int p2)
		{
			_0024a = p1;
			ItemId = p2;
		}

		public void _0024MmB(BagItem p1)
		{
			if (_0024nib != null)
			{
				_0024nib(p1);
			}
		}
	}

	private readonly Dictionary<ItemType, Dictionary<int, ItemEventUnit>> _0024Kib = new Dictionary<ItemType, Dictionary<int, ItemEventUnit>>();

	private Dictionary<ItemType, Dictionary<int, ItemEventUnit>> _0024lib = new Dictionary<ItemType, Dictionary<int, ItemEventUnit>>();

	private const int _0024Lib = 0;

	public void _0024kmB(ItemType p1, Action<BagItem> p2, int p3 = 0)
	{
		if (!_0024Kib.ContainsKey(p1))
		{
			_0024Kib.set_Item(p1, new Dictionary<int, ItemEventUnit>());
		}
		if (!_0024Kib.get_Item(p1).ContainsKey(p3))
		{
			_0024Kib.get_Item(p1).set_Item(p3, new ItemEventUnit(p1, p3));
		}
		_0024Kib.get_Item(p1).get_Item(p3).EventOnChange += p2;
	}

	public void _0024KmB(ItemType p1, Action<BagItem> p2, int p3 = 0)
	{
		if (_0024Kib.ContainsKey(p1) && _0024Kib.get_Item(p1).ContainsKey(p3))
		{
			_0024Kib.get_Item(p1).get_Item(p3).EventOnChange -= p2;
		}
	}

	public void _0024lmB(ItemType p1, int p2, int p3)
	{
		if (_0024Kib.ContainsKey(p1))
		{
			_0024LmB(new BagItem
			{
				m_type = p1,
				m_itemId = p2,
				m_count = p3
			});
		}
	}

	public void _0024LmB(BagItem p1)
	{
		if (p1 != null && p1.m_count != 0 && _0024Kib.ContainsKey(p1.m_type))
		{
			if (_0024Kib.get_Item(p1.m_type).ContainsKey(0))
			{
				_0024Kib.get_Item(p1.m_type).get_Item(0)._0024MmB(p1);
			}
			if (_0024Kib.get_Item(p1.m_type).ContainsKey(p1.m_itemId))
			{
				_0024Kib.get_Item(p1.m_type).get_Item(p1.m_itemId)._0024MmB(p1);
			}
		}
	}

	public void _0024mmB(List<BagItem> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return;
		}
		foreach (BagItem item in p1)
		{
			_0024LmB(item);
		}
	}
}
