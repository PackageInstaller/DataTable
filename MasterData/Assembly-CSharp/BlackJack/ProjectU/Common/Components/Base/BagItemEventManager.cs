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
		private ItemType _0024OHb;

		[CompilerGenerated]
		private int _0024pHb;

		[CompilerGenerated]
		private Action<BagItem> _0024PHb;

		private ItemType _0024a
		{
			[CompilerGenerated]
			get
			{
				return _0024OHb;
			}
			[CompilerGenerated]
			set
			{
				_0024OHb = value;
			}
		}

		public int ItemId
		{
			[CompilerGenerated]
			get
			{
				return _0024pHb;
			}
			[CompilerGenerated]
			set
			{
				_0024pHb = value;
			}
		}

		public event Action<BagItem> EventOnChange
		{
			[CompilerGenerated]
			add
			{
				Action<BagItem> action = _0024PHb;
				Action<BagItem> action2;
				do
				{
					action2 = action;
					Action<BagItem> value2 = (Action<BagItem>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref _0024PHb, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<BagItem> action = _0024PHb;
				Action<BagItem> action2;
				do
				{
					action2 = action;
					Action<BagItem> value2 = (Action<BagItem>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref _0024PHb, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public ItemEventUnit(ItemType _1, int _1)
		{
			_0024a = _1;
			ItemId = _1;
		}

		public void _0024eLB(BagItem _1)
		{
			if (_0024PHb != null)
			{
				_0024PHb(_1);
			}
		}
	}

	private readonly Dictionary<ItemType, Dictionary<int, ItemEventUnit>> _0024nHb = new Dictionary<ItemType, Dictionary<int, ItemEventUnit>>();

	private Dictionary<ItemType, Dictionary<int, ItemEventUnit>> _0024NHb = new Dictionary<ItemType, Dictionary<int, ItemEventUnit>>();

	private const int _0024oHb = 0;

	public void _0024BLB(ItemType _1, Action<BagItem> _1, int _1 = 0)
	{
		if (!_0024nHb.ContainsKey(_1))
		{
			_0024nHb.set_Item(_1, new Dictionary<int, ItemEventUnit>());
		}
		if (!_0024nHb.get_Item(_1).ContainsKey(_1))
		{
			_0024nHb.get_Item(_1).set_Item(_1, new ItemEventUnit(_1, _1));
		}
		_0024nHb.get_Item(_1).get_Item(_1).EventOnChange += _1;
	}

	public void _0024cLB(ItemType _1, Action<BagItem> _1, int _1 = 0)
	{
		if (_0024nHb.ContainsKey(_1) && _0024nHb.get_Item(_1).ContainsKey(_1))
		{
			_0024nHb.get_Item(_1).get_Item(_1).EventOnChange -= _1;
		}
	}

	public void _0024CLB(ItemType _1, int _1, int _1)
	{
		if (_0024nHb.ContainsKey(_1))
		{
			_0024dLB(new BagItem
			{
				m_type = _1,
				m_itemId = _1,
				m_count = _1
			});
		}
	}

	public void _0024dLB(BagItem _1)
	{
		if (_1 != null && _1.m_count != 0 && _0024nHb.ContainsKey(_1.m_type))
		{
			if (_0024nHb.get_Item(_1.m_type).ContainsKey(0))
			{
				_0024nHb.get_Item(_1.m_type).get_Item(0)._0024eLB(_1);
			}
			if (_0024nHb.get_Item(_1.m_type).ContainsKey(_1.m_itemId))
			{
				_0024nHb.get_Item(_1.m_type).get_Item(_1.m_itemId)._0024eLB(_1);
			}
		}
	}

	public void _0024DLB(List<BagItem> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		foreach (BagItem item in _1)
		{
			_0024dLB(item);
		}
	}
}
