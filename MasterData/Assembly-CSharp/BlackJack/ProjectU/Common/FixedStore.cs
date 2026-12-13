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
	private Action _0024kFA;

	private int _0024KFA;

	private List<FixedStoreItem> _0024lFA = new List<FixedStoreItem>();

	private event Action _0024a
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024kFA;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024kFA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024kFA;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024kFA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public FixedStore(int _1)
	{
		_0024KFA = _1;
	}

	public void _0024jib(FixedStoreItem _1)
	{
		_0024lFA.Add(_1);
	}

	public FixedStore(int _1, IEnumerable<FixedStoreItem> _1, out bool _1)
	{
		_0024KFA = _1;
		_1 = false;
		IEnumerable<ConfigDataFixedStoreItemInfo> allFixedStoreItemConfs = ConfigDataFixedStoreHelper.GetConfigDataFixedStoreItemInfos(_1);
		if (_1.All((FixedStoreItem fixedStoreItem2) => allFixedStoreItemConfs.Any((ConfigDataFixedStoreItemInfo configDataFixedStoreItemInfo) => configDataFixedStoreItemInfo.ID == fixedStoreItem2._0024mHb())))
		{
			_1 = true;
		}
		foreach (ConfigDataFixedStoreItemInfo fixedStoreItemConf in allFixedStoreItemConfs)
		{
			if (fixedStoreItemConf.StoreID == (StoreId)_1)
			{
				FixedStoreItem fixedStoreItem = _1.FirstOrDefault((FixedStoreItem fixedStoreItem2) => fixedStoreItem2._0024mHb() == fixedStoreItemConf.ID);
				if (fixedStoreItem != null)
				{
					_0024lFA.Add(fixedStoreItem);
					continue;
				}
				fixedStoreItem = new FixedStoreItem(fixedStoreItemConf.ID, 0, DateTime.MinValue);
				_0024lFA.Add(fixedStoreItem);
				_1 = true;
			}
		}
	}

	public int _0024Jib()
	{
		return _0024KFA;
	}

	public IEnumerable<FixedStoreItem> _0024kib()
	{
		return _0024lFA;
	}

	public bool _0024Kib(FixedStoreItem _1, int _1, out int _1)
	{
		if (_1._0024wHb())
		{
			_1 = 5003;
			return false;
		}
		if (!_1._0024WHb(_1))
		{
			_1 = 5007;
			return false;
		}
		_1 = 0;
		return true;
	}

	public FixedStoreItem _0024lib(int _1)
	{
		return _0024lFA.Find((FixedStoreItem fixedStoreItem) => fixedStoreItem._0024mHb() == _1);
	}

	public void _0024Lib(FixedStoreItem _1, int _1)
	{
		_1._0024xHb(_1);
		_0024Nib();
	}

	public void _0024mib()
	{
		foreach (FixedStoreItem item in _0024lFA)
		{
			item._0024vHb();
		}
		_0024Nib();
	}

	public void _0024Mib(DateTime _1)
	{
		foreach (FixedStoreItem item in _0024lFA)
		{
			if (item._0024zHb(_1))
			{
				_0024Nib();
			}
		}
	}

	public void _0024nib(FixedStoreItem _1, DateTime _1)
	{
		if (_1._0024zHb(_1))
		{
			_0024Nib();
		}
	}

	public void _0024Nib()
	{
		if (_0024kFA != null)
		{
			_0024kFA();
		}
	}

	public void _0024oib(Action _1)
	{
		_0024a += _1;
	}
}
