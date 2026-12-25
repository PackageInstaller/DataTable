using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FixedStore
{
	[CompilerGenerated]
	private Action _0024cgA;

	private int _0024CgA;

	private List<FixedStoreItem> _0024dgA = new List<FixedStoreItem>();

	private event Action _0024a
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024cgA;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024cgA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024cgA;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024cgA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public FixedStore(int p1)
	{
		_0024CgA = p1;
	}

	public void _0024pIb(FixedStoreItem p1)
	{
		_0024dgA.Add(p1);
	}

	public FixedStore(int p1, IEnumerable<FixedStoreItem> p2, out bool p3)
	{
		_0024CgA = p1;
		p3 = false;
		IEnumerable<ConfigDataFixedStoreItemInfo> allFixedStoreItemConfs = ConfigDataFixedStoreHelper.GetConfigDataFixedStoreItemInfos(p1);
		if (p2.All((FixedStoreItem fixedStoreItem2) => allFixedStoreItemConfs.Any((ConfigDataFixedStoreItemInfo configDataFixedStoreItemInfo) => configDataFixedStoreItemInfo.ID == fixedStoreItem2._0024sib())))
		{
			p3 = true;
		}
		foreach (ConfigDataFixedStoreItemInfo fixedStoreItemConf in allFixedStoreItemConfs)
		{
			if (fixedStoreItemConf.StoreID == (StoreId)p1)
			{
				FixedStoreItem fixedStoreItem = p2.FirstOrDefault((FixedStoreItem fixedStoreItem2) => fixedStoreItem2._0024sib() == fixedStoreItemConf.ID);
				if (fixedStoreItem != null)
				{
					_0024dgA.Add(fixedStoreItem);
					continue;
				}
				fixedStoreItem = new FixedStoreItem(fixedStoreItemConf.ID, 0, DateTime.MinValue);
				_0024dgA.Add(fixedStoreItem);
				p3 = true;
			}
		}
	}

	public int _0024PIb()
	{
		return _0024CgA;
	}

	public IEnumerable<FixedStoreItem> _0024qIb()
	{
		return _0024dgA;
	}

	public bool _0024QIb(FixedStoreItem p1, int p2, out int p3)
	{
		if (p1._0024cIb())
		{
			p3 = 5003;
			return false;
		}
		if (!p1._0024CIb(p2))
		{
			p3 = 5007;
			return false;
		}
		p3 = 0;
		return true;
	}

	public FixedStoreItem _0024rIb(int p1)
	{
		return _0024dgA.Find((FixedStoreItem fixedStoreItem) => fixedStoreItem._0024sib() == p1);
	}

	public void _0024RIb(FixedStoreItem p1, int p2)
	{
		p1._0024dIb(p2);
		_0024TIb();
	}

	public void _0024sIb()
	{
		foreach (FixedStoreItem item in _0024dgA)
		{
			item._0024bIb();
		}
		_0024TIb();
	}

	public void _0024SIb(DateTime p1)
	{
		foreach (FixedStoreItem item in _0024dgA)
		{
			if (item._0024fIb(p1))
			{
				_0024TIb();
			}
		}
	}

	public void _0024tIb(FixedStoreItem p1, DateTime p2)
	{
		if (p1._0024fIb(p2))
		{
			_0024TIb();
		}
	}

	public void _0024TIb()
	{
		if (_0024cgA != null)
		{
			_0024cgA();
		}
	}

	public void _0024uIb(Action p1)
	{
		_0024a += p1;
	}
}
