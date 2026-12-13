using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FixedStoreItem
{
	private ConfigDataFixedStoreItemInfo _0024eFA;

	private int _0024EFA;

	private DateTime _0024fFA;

	private int _0024FFA;

	private StoreItemUnlockType _0024gFA;

	private bool _0024GFA = true;

	private int _0024hFA;

	public ConfigDataFixedStoreItemInfo Cfg => _0024eFA;

	public DateTime ShowEndTime
	{
		get
		{
			if (string.IsNullOrEmpty(_0024eFA.ShowEndTimeStr))
			{
				return DateTime.MaxValue;
			}
			if (DateTime.TryParse(_0024eFA.ShowEndTimeStr, out var result))
			{
				return result;
			}
			return DateTime.MaxValue;
		}
	}

	public DateTime ShowStartTime
	{
		get
		{
			if (string.IsNullOrEmpty(_0024eFA.ShowStartTimeStr))
			{
				return DateTime.MinValue;
			}
			if (DateTime.TryParse(_0024eFA.ShowStartTimeStr, out var result))
			{
				return result;
			}
			return DateTime.MinValue;
		}
	}

	public StoreItemRefreshType RefreshType => _0024eFA.StoreItemRefreshType;

	public int ResetParam => _0024eFA.StoreItemResetParam;

	public StoreItemUnlockType LockType => _0024gFA;

	public FixedStoreItem(int _1, int _1, DateTime _1)
	{
		_0024EFA = _1;
		_0024FFA = _1;
		_0024fFA = _1;
		_0024gFA = StoreItemUnlockType.StoreItemUnlockType_None;
		_0024eFA = ConfigDataLoader.Instance.GetConfigDataFixedStoreItemInfo(_1);
		_0024hFA = 0;
	}

	public int _0024mHb()
	{
		return _0024EFA;
	}

	public ItemInfo _0024MHb()
	{
		return _0024eFA.ItemInfo;
	}

	public CurrencyType _0024nHb()
	{
		return _0024eFA.CurrencyType;
	}

	public int _0024NHb(DateTime _1)
	{
		int num = 0;
		if (_0024aib() && _0024THb() == 0)
		{
			return _0024bib();
		}
		if (_0024qHb())
		{
			return _0024QHb();
		}
		if (_0024PHb(_1))
		{
			return _0024Bib();
		}
		return _0024tHb();
	}

	public int _0024oHb(int _1, DateTime _1)
	{
		int num = 0;
		for (int i = 0; i < _1; i++)
		{
			if (i == 0 && _0024aib() && _0024THb() == 0)
			{
				num += _0024bib();
			}
			else if (_0024qHb())
			{
				num += _0024QHb();
			}
			else
			{
				num = ((!_0024PHb(_1)) ? (num + _0024tHb()) : (num + _0024Bib()));
			}
		}
		return num;
	}

	public bool _0024OHb()
	{
		if (_0024qHb())
		{
			return true;
		}
		return false;
	}

	public int _0024pHb()
	{
		int result = 0;
		if (_0024qHb())
		{
			result = _0024rHb();
		}
		return result;
	}

	public bool _0024PHb(DateTime _1)
	{
		if (_1 >= _0024eFA.DiscountStartTime)
		{
			return _1 < _0024eFA.DiscountEndTime;
		}
		return false;
	}

	private bool _0024qHb()
	{
		bool flag = false;
		if (_0024eFA.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_FixedTime || _0024eFA.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_WeekTime || _0024eFA.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_MonthTime || _0024eFA.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_Forever)
		{
			flag = true;
		}
		if (flag && _0024eFA.IncrementalPrices.Count > 0)
		{
			return true;
		}
		return false;
	}

	private int _0024QHb()
	{
		int count = _0024eFA.IncrementalPrices.Count;
		if (count == 0)
		{
			return 0;
		}
		if (_0024FFA >= count)
		{
			return _0024eFA.IncrementalPrices.get_Item(count - 1);
		}
		return _0024eFA.IncrementalPrices.get_Item(_0024FFA);
	}

	private int _0024rHb()
	{
		int count = _0024eFA.IncrementalPrices.Count;
		if (count == 0)
		{
			return 0;
		}
		int num = _0024FFA + 1;
		if (num >= count)
		{
			return _0024eFA.IncrementalPrices.get_Item(count - 1);
		}
		return _0024eFA.IncrementalPrices.get_Item(num);
	}

	public int _0024RHb()
	{
		return _0024eFA.PlayerBuyMinLevel;
	}

	public List<ItemInfo> _0024sHb()
	{
		return _0024eFA.NeedItems;
	}

	public IEnumerable<ItemInfo> _0024SHb(int _1)
	{
		foreach (ItemInfo needItem in _0024eFA.NeedItems)
		{
			yield return needItem * _1;
		}
	}

	public int _0024tHb()
	{
		return _0024eFA.NormalPrice;
	}

	public int _0024THb()
	{
		return _0024FFA;
	}

	public int _0024uHb()
	{
		if (_0024eFA.SellNumMax == 0)
		{
			return 0;
		}
		return _0024eFA.SellNumMax + _0024hFA;
	}

	public int _0024UHb()
	{
		return _0024eFA.BatchSellMax;
	}

	public void _0024vHb()
	{
		_0024FFA = 0;
	}

	public bool _0024VHb()
	{
		return _0024eFA.SellNumMax != 0;
	}

	public bool _0024wHb()
	{
		if (!_0024VHb())
		{
			return false;
		}
		return _0024THb() >= _0024uHb();
	}

	public bool _0024WHb(int _1)
	{
		if (!_0024VHb())
		{
			return true;
		}
		return _0024THb() + _1 <= _0024uHb();
	}

	public void _0024xHb(int _1 = 1)
	{
		_0024FFA += _1;
	}

	public bool _0024XHb()
	{
		return _0024eFA.StoreItemRefreshType != StoreItemRefreshType.StoreItemRefreshType_Forever;
	}

	public DateTime _0024yHb()
	{
		if (!_0024XHb())
		{
			return DateTime.MaxValue;
		}
		return _0024fFA;
	}

	public void _0024YHb(DateTime _1)
	{
		if (_0024XHb())
		{
			_0024fFA = _1;
		}
	}

	public bool _0024zHb(DateTime _1)
	{
		if (_0024ZHb(_1))
		{
			_0024FFA = 0;
			return true;
		}
		return false;
	}

	private bool _0024ZHb(DateTime _1)
	{
		if (!_0024XHb())
		{
			return false;
		}
		if (_0024fFA > _1)
		{
			return false;
		}
		DateTime maxValue = DateTime.MaxValue;
		int storeItemResetParam = _0024eFA.StoreItemResetParam;
		switch (_0024eFA.StoreItemRefreshType)
		{
		case StoreItemRefreshType.StoreItemRefreshType_FixedTime:
		{
			if (storeItemResetParam <= 0)
			{
				_0024fFA = DateTime.MaxValue;
			}
			if (_0024fFA == DateTime.MinValue)
			{
				maxValue = UnnaturalTimeCalculator._0024vMb(_1).AddDays(storeItemResetParam);
				break;
			}
			int num = (int)(_1 - _0024fFA).TotalHours / 24 / storeItemResetParam + 1;
			int num2 = storeItemResetParam * num;
			maxValue = UnnaturalTimeCalculator._0024vMb(_0024fFA).AddDays(num2);
			break;
		}
		case StoreItemRefreshType.StoreItemRefreshType_WeekTime:
			maxValue = UnnaturalTimeCalculator._0024xMb(_1);
			break;
		case StoreItemRefreshType.StoreItemRefreshType_MonthTime:
			maxValue = UnnaturalTimeCalculator._0024XMb(_1);
			break;
		case StoreItemRefreshType.StoreItemRefreshType_DiscontinuousFixedTime:
			maxValue = UnnaturalTimeCalculator._0024vMb(_1).AddDays(storeItemResetParam);
			break;
		default:
			maxValue = DateTime.MaxValue;
			break;
		}
		if (maxValue != _0024fFA)
		{
			_0024fFA = maxValue;
			return true;
		}
		return false;
	}

	public bool _0024aib()
	{
		return _0024eFA.FirstPrice != 0;
	}

	public IEnumerable<ItemInfo> _0024Aib()
	{
		return _0024eFA.FirstReward;
	}

	public int _0024bib()
	{
		return _0024eFA.FirstPrice;
	}

	public int _0024Bib()
	{
		return _0024eFA.DiscountPrice;
	}

	public List<ItemInfo> _0024cib()
	{
		return _0024eFA.FirstReward;
	}

	public StoreItemUnlockType _0024Cib()
	{
		return _0024eFA.StoreItemUnlockType;
	}

	public int _0024dib()
	{
		return _0024eFA.StoreItemUnlockParam1;
	}

	public int _0024Dib()
	{
		return _0024eFA.StoreItemUnlockParam2;
	}

	public void _0024eib()
	{
		_0024gFA = StoreItemUnlockType.StoreItemUnlockType_None;
	}

	public void _0024Eib(StoreItemUnlockType _1)
	{
		_0024gFA = _1;
	}

	public StoreItemShowType _0024fib()
	{
		return _0024eFA.StoreItemShowType;
	}

	public int _0024Fib()
	{
		return _0024eFA.StoreItemShowParam1;
	}

	public int _0024gib()
	{
		return _0024eFA.StoreItemShowParam2;
	}

	public bool _0024Gib(int _1 = 0)
	{
		if (_0024wHb() && !_0024eFA.SoldOutShow)
		{
			return false;
		}
		return _0024GFA;
	}

	public void _0024hib()
	{
		_0024GFA = false;
	}

	public void _0024Hib()
	{
		_0024GFA = true;
	}

	public void _0024iib(int _1)
	{
		_0024hFA = _1;
	}
}
