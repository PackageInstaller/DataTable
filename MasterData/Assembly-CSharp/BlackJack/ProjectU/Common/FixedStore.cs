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
	private Action _0024hFA;

	private int _0024HFA;

	private List<FixedStoreItem> _0024iFA = new List<FixedStoreItem>();

	private event Action _0024a
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024hFA;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024hFA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024hFA;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024hFA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public FixedStore(int _1)
	{
		_0024HFA = _1;
	}

	public void _0024Gib(FixedStoreItem _1)
	{
		_0024iFA.Add(_1);
	}

	public FixedStore(int _1, IEnumerable<FixedStoreItem> _1, out bool _1)
	{
		_0024HFA = _1;
		_1 = false;
		IEnumerable<ConfigDataFixedStoreItemInfo> allFixedStoreItemConfs = ConfigDataFixedStoreHelper.GetConfigDataFixedStoreItemInfos(_1);
		if (_1.All((FixedStoreItem fixedStoreItem2) => allFixedStoreItemConfs.Any((ConfigDataFixedStoreItemInfo configDataFixedStoreItemInfo) => configDataFixedStoreItemInfo.ID == fixedStoreItem2._0024JHb())))
		{
			_1 = true;
		}
		foreach (ConfigDataFixedStoreItemInfo fixedStoreItemConf in allFixedStoreItemConfs)
		{
			if (fixedStoreItemConf.StoreID == (StoreId)_1)
			{
				FixedStoreItem fixedStoreItem = _1.FirstOrDefault((FixedStoreItem fixedStoreItem2) => fixedStoreItem2._0024JHb() == fixedStoreItemConf.ID);
				if (fixedStoreItem != null)
				{
					_0024iFA.Add(fixedStoreItem);
					continue;
				}
				fixedStoreItem = new FixedStoreItem(fixedStoreItemConf.ID, 0, DateTime.MinValue);
				_0024iFA.Add(fixedStoreItem);
				_1 = true;
			}
		}
	}

	public int _0024hib()
	{
		return _0024HFA;
	}

	public IEnumerable<FixedStoreItem> _0024Hib()
	{
		return _0024iFA;
	}

	public bool _0024iib(FixedStoreItem _1, int _1, out int _1)
	{
		if (_1._0024THb())
		{
			_1 = 5003;
			return false;
		}
		if (!_1._0024uHb(_1))
		{
			_1 = 5007;
			return false;
		}
		_1 = 0;
		return true;
	}

	public FixedStoreItem _0024Iib(int _1)
	{
		return _0024iFA.Find((FixedStoreItem fixedStoreItem) => fixedStoreItem._0024JHb() == _1);
	}

	public void _0024jib(FixedStoreItem _1, int _1)
	{
		_1._0024UHb(_1);
		_0024lib();
	}

	public void _0024Jib()
	{
		foreach (FixedStoreItem item in _0024iFA)
		{
			item._0024SHb();
		}
		_0024lib();
	}

	public void _0024kib(DateTime _1)
	{
		foreach (FixedStoreItem item in _0024iFA)
		{
			if (item._0024WHb(_1))
			{
				_0024lib();
			}
		}
	}

	public void _0024Kib(FixedStoreItem _1, DateTime _1)
	{
		if (_1._0024WHb(_1))
		{
			_0024lib();
		}
	}

	public void _0024lib()
	{
		if (_0024hFA != null)
		{
			_0024hFA();
		}
	}

	public void _0024Lib(Action _1)
	{
		_0024a += _1;
	}
}
