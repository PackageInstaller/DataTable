using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ExchangeStoreItem
{
	private readonly ConfigDataExchangeStoreItemInfo _0024kEA;

	private readonly int _0024KEA;

	private int _0024lEA;

	private StoreItemUnlockType _0024LEA;

	private bool _0024mEA = true;

	public ExchangeStoreItem(int _1, int _1)
	{
		_0024KEA = _1;
		_0024lEA = _1;
		_0024LEA = StoreItemUnlockType.StoreItemUnlockType_None;
		_0024kEA = ConfigDataLoader.Instance.GetConfigDataExchangeStoreItemInfo(_1);
	}

	public int _0024hhb()
	{
		return _0024KEA;
	}

	public ConfigDataExchangeStoreItemInfo _0024Hhb()
	{
		return _0024kEA;
	}

	public ItemInfo _0024ihb()
	{
		return _0024kEA.ItemInfo;
	}

	public IEnumerable<ItemInfo> _0024Ihb()
	{
		return _0024kEA.NeedItems;
	}

	public int _0024jhb()
	{
		return _0024lEA;
	}

	public int _0024Jhb()
	{
		return _0024kEA.SellNumMax;
	}

	public int _0024khb()
	{
		return _0024kEA.BatchSellMax;
	}

	public void _0024Khb()
	{
		_0024lEA = 0;
	}

	private bool _0024lhb()
	{
		return _0024kEA.SellNumMax != 0;
	}

	public bool _0024Lhb()
	{
		if (!_0024lhb())
		{
			return false;
		}
		return _0024jhb() >= _0024Jhb();
	}

	private bool _0024mhb(int _1)
	{
		if (!_0024lhb())
		{
			return true;
		}
		return _0024jhb() + _1 <= _0024Jhb();
	}

	public void _0024Mhb(int _1 = 1)
	{
		_0024lEA += _1;
	}

	public StoreItemUnlockType _0024nhb()
	{
		return _0024kEA.StoreItemUnlockType;
	}

	public int _0024Nhb()
	{
		return _0024kEA.StoreItemUnlockParam1;
	}

	public StoreItemUnlockType _0024ohb()
	{
		return _0024LEA;
	}

	public int _0024Ohb()
	{
		return _0024kEA.StoreItemUnlockParam2;
	}

	public void _0024phb()
	{
		_0024LEA = StoreItemUnlockType.StoreItemUnlockType_None;
	}

	public void _0024Phb(StoreItemUnlockType _1)
	{
		_0024LEA = _1;
	}

	private bool _0024qhb()
	{
		return _0024LEA != StoreItemUnlockType.StoreItemUnlockType_None;
	}

	public StoreItemShowType _0024Qhb()
	{
		return _0024kEA.StoreItemShowType;
	}

	public int _0024rhb()
	{
		return _0024kEA.StoreItemShowParam1;
	}

	public int _0024Rhb()
	{
		return _0024kEA.StoreItemShowParam2;
	}

	public bool _0024shb()
	{
		if (_0024Lhb() && !_0024kEA.SoldOutShow)
		{
			return false;
		}
		return _0024mEA;
	}

	public void _0024Shb()
	{
		_0024mEA = false;
	}

	public void _0024thb()
	{
		_0024mEA = true;
	}

	public bool _0024Thb(int _1, int _1, out int _1)
	{
		if (_1 < _0024kEA.PlayerBuyMinLevel)
		{
			_1 = 2006;
			return false;
		}
		if (_1 < 1 || (_0024khb() == 0 && _1 != 1) || (_0024khb() > 0 && _1 > _0024khb()))
		{
			_1 = 5006;
			return false;
		}
		if (_0024Lhb())
		{
			_1 = 5003;
			return false;
		}
		if (!_0024mhb(_1))
		{
			_1 = 5007;
			return false;
		}
		if (_0024qhb())
		{
			_1 = 5005;
			return false;
		}
		if (!_0024shb())
		{
			_1 = 5001;
			return false;
		}
		_1 = 0;
		return true;
	}
}
