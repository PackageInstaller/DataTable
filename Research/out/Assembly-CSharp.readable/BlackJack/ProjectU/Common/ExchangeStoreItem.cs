using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ExchangeStoreItem
{
	private readonly ConfigDataExchangeStoreItemInfo _0024cfA;

	private readonly int _0024CfA;

	private int _0024dfA;

	private StoreItemUnlockType _0024DfA;

	private bool _0024efA = true;

	public ExchangeStoreItem(int p1, int p2)
	{
		_0024CfA = p1;
		_0024dfA = p2;
		_0024DfA = StoreItemUnlockType.StoreItemUnlockType_None;
		_0024cfA = ConfigDataLoader.Instance.GetConfigDataExchangeStoreItemInfo(p1);
	}

	public int _0024nHb()
	{
		return _0024CfA;
	}

	public ConfigDataExchangeStoreItemInfo _0024NHb()
	{
		return _0024cfA;
	}

	public ItemInfo _0024oHb()
	{
		return _0024cfA.ItemInfo;
	}

	public IEnumerable<ItemInfo> _0024OHb()
	{
		return _0024cfA.NeedItems;
	}

	public int _0024pHb()
	{
		return _0024dfA;
	}

	public int _0024PHb()
	{
		return _0024cfA.SellNumMax;
	}

	public int _0024qHb()
	{
		return _0024cfA.BatchSellMax;
	}

	public void _0024QHb()
	{
		_0024dfA = 0;
	}

	private bool _0024rHb()
	{
		return _0024cfA.SellNumMax != 0;
	}

	public bool _0024RHb()
	{
		if (!_0024rHb())
		{
			return false;
		}
		return _0024pHb() >= _0024PHb();
	}

	private bool _0024sHb(int p1)
	{
		if (!_0024rHb())
		{
			return true;
		}
		return _0024pHb() + p1 <= _0024PHb();
	}

	public void _0024SHb(int p1 = 1)
	{
		_0024dfA += p1;
	}

	public StoreItemUnlockType _0024tHb()
	{
		return _0024cfA.StoreItemUnlockType;
	}

	public int _0024THb()
	{
		return _0024cfA.StoreItemUnlockParam1;
	}

	public StoreItemUnlockType _0024uHb()
	{
		return _0024DfA;
	}

	public int _0024UHb()
	{
		return _0024cfA.StoreItemUnlockParam2;
	}

	public void _0024vHb()
	{
		_0024DfA = StoreItemUnlockType.StoreItemUnlockType_None;
	}

	public void _0024VHb(StoreItemUnlockType p1)
	{
		_0024DfA = p1;
	}

	private bool _0024wHb()
	{
		return _0024DfA != StoreItemUnlockType.StoreItemUnlockType_None;
	}

	public StoreItemShowType _0024WHb()
	{
		return _0024cfA.StoreItemShowType;
	}

	public int _0024xHb()
	{
		return _0024cfA.StoreItemShowParam1;
	}

	public int _0024XHb()
	{
		return _0024cfA.StoreItemShowParam2;
	}

	public bool _0024yHb()
	{
		if (_0024RHb() && !_0024cfA.SoldOutShow)
		{
			return false;
		}
		return _0024efA;
	}

	public void _0024YHb()
	{
		_0024efA = false;
	}

	public void _0024zHb()
	{
		_0024efA = true;
	}

	public bool _0024ZHb(int p1, int p2, out int p3)
	{
		if (p1 < _0024cfA.PlayerBuyMinLevel)
		{
			p3 = 2006;
			return false;
		}
		if (p2 < 1 || (_0024qHb() == 0 && p2 != 1) || (_0024qHb() > 0 && p2 > _0024qHb()))
		{
			p3 = 5006;
			return false;
		}
		if (_0024RHb())
		{
			p3 = 5003;
			return false;
		}
		if (!_0024sHb(p2))
		{
			p3 = 5007;
			return false;
		}
		if (_0024wHb())
		{
			p3 = 5005;
			return false;
		}
		if (!_0024yHb())
		{
			p3 = 5001;
			return false;
		}
		p3 = 0;
		return true;
	}
}
