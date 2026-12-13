using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ExchangeStoreItem
{
	private readonly ConfigDataExchangeStoreItemInfo _0024hEA;

	private readonly int _0024HEA;

	private int _0024iEA;

	private StoreItemUnlockType _0024IEA;

	private bool _0024jEA = true;

	public ExchangeStoreItem(int _1, int _1)
	{
		_0024HEA = _1;
		_0024iEA = _1;
		_0024IEA = StoreItemUnlockType.StoreItemUnlockType_None;
		_0024hEA = ConfigDataLoader.Instance.GetConfigDataExchangeStoreItemInfo(_1);
	}

	public int _0024Ehb()
	{
		return _0024HEA;
	}

	public ConfigDataExchangeStoreItemInfo _0024fhb()
	{
		return _0024hEA;
	}

	public ItemInfo _0024Fhb()
	{
		return _0024hEA.ItemInfo;
	}

	public IEnumerable<ItemInfo> _0024ghb()
	{
		return _0024hEA.NeedItems;
	}

	public int _0024Ghb()
	{
		return _0024iEA;
	}

	public int _0024hhb()
	{
		return _0024hEA.SellNumMax;
	}

	public int _0024Hhb()
	{
		return _0024hEA.BatchSellMax;
	}

	public void _0024ihb()
	{
		_0024iEA = 0;
	}

	private bool _0024Ihb()
	{
		return _0024hEA.SellNumMax != 0;
	}

	public bool _0024jhb()
	{
		if (!_0024Ihb())
		{
			return false;
		}
		return _0024Ghb() >= _0024hhb();
	}

	private bool _0024Jhb(int _1)
	{
		if (!_0024Ihb())
		{
			return true;
		}
		return _0024Ghb() + _1 <= _0024hhb();
	}

	public void _0024khb(int _1 = 1)
	{
		_0024iEA += _1;
	}

	public StoreItemUnlockType _0024Khb()
	{
		return _0024hEA.StoreItemUnlockType;
	}

	public int _0024lhb()
	{
		return _0024hEA.StoreItemUnlockParam1;
	}

	public StoreItemUnlockType _0024Lhb()
	{
		return _0024IEA;
	}

	public int _0024mhb()
	{
		return _0024hEA.StoreItemUnlockParam2;
	}

	public void _0024Mhb()
	{
		_0024IEA = StoreItemUnlockType.StoreItemUnlockType_None;
	}

	public void _0024nhb(StoreItemUnlockType _1)
	{
		_0024IEA = _1;
	}

	private bool _0024Nhb()
	{
		return _0024IEA != StoreItemUnlockType.StoreItemUnlockType_None;
	}

	public StoreItemShowType _0024ohb()
	{
		return _0024hEA.StoreItemShowType;
	}

	public int _0024Ohb()
	{
		return _0024hEA.StoreItemShowParam1;
	}

	public int _0024phb()
	{
		return _0024hEA.StoreItemShowParam2;
	}

	public bool _0024Phb()
	{
		if (_0024jhb() && !_0024hEA.SoldOutShow)
		{
			return false;
		}
		return _0024jEA;
	}

	public void _0024qhb()
	{
		_0024jEA = false;
	}

	public void _0024Qhb()
	{
		_0024jEA = true;
	}

	public bool _0024rhb(int _1, int _1, out int _1)
	{
		if (_1 < _0024hEA.PlayerBuyMinLevel)
		{
			_1 = 2006;
			return false;
		}
		if (_1 < 1 || (_0024Hhb() == 0 && _1 != 1) || (_0024Hhb() > 0 && _1 > _0024Hhb()))
		{
			_1 = 5006;
			return false;
		}
		if (_0024jhb())
		{
			_1 = 5003;
			return false;
		}
		if (!_0024Jhb(_1))
		{
			_1 = 5007;
			return false;
		}
		if (_0024Nhb())
		{
			_1 = 5005;
			return false;
		}
		if (!_0024Phb())
		{
			_1 = 5001;
			return false;
		}
		_1 = 0;
		return true;
	}
}
