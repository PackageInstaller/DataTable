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
		private ItemType _0024pFb;

		[CompilerGenerated]
		private int _0024PFb;

		[CompilerGenerated]
		private Action<BagItem> _0024qFb;

		private ItemType _0024a
		{
			[CompilerGenerated]
			get
			{
				return _0024pFb;
			}
			[CompilerGenerated]
			set
			{
				_0024pFb = value;
			}
		}

		public int ItemId
		{
			[CompilerGenerated]
			get
			{
				return _0024PFb;
			}
			[CompilerGenerated]
			set
			{
				_0024PFb = value;
			}
		}

		public event Action<BagItem> EventOnChange
		{
			[CompilerGenerated]
			add
			{
				Action<BagItem> action = _0024qFb;
				Action<BagItem> action2;
				do
				{
					action2 = action;
					Action<BagItem> value2 = (Action<BagItem>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref _0024qFb, value2, action2);
				}
				while ((object)action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<BagItem> action = _0024qFb;
				Action<BagItem> action2;
				do
				{
					action2 = action;
					Action<BagItem> value2 = (Action<BagItem>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref _0024qFb, value2, action2);
				}
				while ((object)action != action2);
			}
		}

		public ItemEventUnit(ItemType _1, int _1)
		{
			_0024a = _1;
			ItemId = _1;
		}

		public void _0024fKB(BagItem _1)
		{
			if (_0024qFb != null)
			{
				_0024qFb(_1);
			}
		}
	}

	private readonly Dictionary<ItemType, Dictionary<int, ItemEventUnit>> _0024NFb = new Dictionary<ItemType, Dictionary<int, ItemEventUnit>>();

	private Dictionary<ItemType, Dictionary<int, ItemEventUnit>> _0024oFb = new Dictionary<ItemType, Dictionary<int, ItemEventUnit>>();

	private const int _0024OFb = 0;

	public void _0024CKB(ItemType _1, Action<BagItem> _1, int _1 = 0)
	{
		if (!_0024NFb.ContainsKey(_1))
		{
			_0024NFb.set_Item(_1, new Dictionary<int, ItemEventUnit>());
		}
		if (!_0024NFb.get_Item(_1).ContainsKey(_1))
		{
			_0024NFb.get_Item(_1).set_Item(_1, new ItemEventUnit(_1, _1));
		}
		_0024NFb.get_Item(_1).get_Item(_1).EventOnChange += _1;
	}

	public void _0024dKB(ItemType _1, Action<BagItem> _1, int _1 = 0)
	{
		if (_0024NFb.ContainsKey(_1) && _0024NFb.get_Item(_1).ContainsKey(_1))
		{
			_0024NFb.get_Item(_1).get_Item(_1).EventOnChange -= _1;
		}
	}

	public void _0024DKB(ItemType _1, int _1, int _1)
	{
		if (_0024NFb.ContainsKey(_1))
		{
			_0024eKB(new BagItem
			{
				m_type = _1,
				m_itemId = _1,
				m_count = _1
			});
		}
	}

	public void _0024eKB(BagItem _1)
	{
		if (_1 != null && _1.m_count != 0 && _0024NFb.ContainsKey(_1.m_type))
		{
			if (_0024NFb.get_Item(_1.m_type).ContainsKey(0))
			{
				_0024NFb.get_Item(_1.m_type).get_Item(0)._0024fKB(_1);
			}
			if (_0024NFb.get_Item(_1.m_type).ContainsKey(_1.m_itemId))
			{
				_0024NFb.get_Item(_1.m_type).get_Item(_1.m_itemId)._0024fKB(_1);
			}
		}
	}

	public void _0024EKB(List<BagItem> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		foreach (BagItem item in _1)
		{
			_0024eKB(item);
		}
	}
}
