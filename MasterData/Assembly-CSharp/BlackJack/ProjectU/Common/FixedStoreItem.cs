using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FixedStoreItem
{
	private ConfigDataFixedStoreItemInfo _0024bFA;

	private int _0024BFA;

	private DateTime _0024cFA;

	private int _0024CFA;

	private StoreItemUnlockType _0024dFA;

	private bool _0024DFA = true;

	private int _0024eFA;

	public ConfigDataFixedStoreItemInfo Cfg => _0024bFA;

	public DateTime ShowEndTime
	{
		get
		{
			if (string.IsNullOrEmpty(_0024bFA.ShowEndTimeStr))
			{
				return DateTime.MaxValue;
			}
			if (DateTime.TryParse(_0024bFA.ShowEndTimeStr, out var result))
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
			if (string.IsNullOrEmpty(_0024bFA.ShowStartTimeStr))
			{
				return DateTime.MinValue;
			}
			if (DateTime.TryParse(_0024bFA.ShowStartTimeStr, out var result))
			{
				return result;
			}
			return DateTime.MinValue;
		}
	}

	public StoreItemRefreshType RefreshType => _0024bFA.StoreItemRefreshType;

	public int ResetParam => _0024bFA.StoreItemResetParam;

	public StoreItemUnlockType LockType => _0024dFA;

	public FixedStoreItem(int _1, int _1, DateTime _1)
	{
		_0024BFA = _1;
		_0024CFA = _1;
		_0024cFA = _1;
		_0024dFA = StoreItemUnlockType.StoreItemUnlockType_None;
		_0024bFA = ConfigDataLoader.Instance.GetConfigDataFixedStoreItemInfo(_1);
		_0024eFA = 0;
	}

	public int _0024JHb()
	{
		return _0024BFA;
	}

	public ItemInfo _0024kHb()
	{
		return _0024bFA.ItemInfo;
	}

	public CurrencyType _0024KHb()
	{
		return _0024bFA.CurrencyType;
	}

	public int _0024lHb(DateTime _1)
	{
		int num = 0;
		if (_0024XHb() && _0024rHb() == 0)
		{
			return _0024YHb();
		}
		if (_0024NHb())
		{
			return _0024oHb();
		}
		if (_0024nHb(_1))
		{
			return _0024zHb();
		}
		return _0024QHb();
	}

	public int _0024LHb(int _1, DateTime _1)
	{
		int num = 0;
		for (int i = 0; i < _1; i++)
		{
			if (i == 0 && _0024XHb() && _0024rHb() == 0)
			{
				num += _0024YHb();
			}
			else if (_0024NHb())
			{
				num += _0024oHb();
			}
			else
			{
				num = ((!_0024nHb(_1)) ? (num + _0024QHb()) : (num + _0024zHb()));
			}
		}
		return num;
	}

	public bool _0024mHb()
	{
		if (_0024NHb())
		{
			return true;
		}
		return false;
	}

	public int _0024MHb()
	{
		int result = 0;
		if (_0024NHb())
		{
			result = _0024OHb();
		}
		return result;
	}

	public bool _0024nHb(DateTime _1)
	{
		if (_1 >= _0024bFA.DiscountStartTime)
		{
			return _1 < _0024bFA.DiscountEndTime;
		}
		return false;
	}

	private bool _0024NHb()
	{
		bool flag = false;
		if (_0024bFA.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_FixedTime || _0024bFA.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_WeekTime || _0024bFA.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_MonthTime || _0024bFA.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_Forever)
		{
			flag = true;
		}
		if (flag && _0024bFA.IncrementalPrices.Count > 0)
		{
			return true;
		}
		return false;
	}

	private int _0024oHb()
	{
		int count = _0024bFA.IncrementalPrices.Count;
		if (count == 0)
		{
			return 0;
		}
		if (_0024CFA >= count)
		{
			return _0024bFA.IncrementalPrices.get_Item(count - 1);
		}
		return _0024bFA.IncrementalPrices.get_Item(_0024CFA);
	}

	private int _0024OHb()
	{
		int count = _0024bFA.IncrementalPrices.Count;
		if (count == 0)
		{
			return 0;
		}
		int num = _0024CFA + 1;
		if (num >= count)
		{
			return _0024bFA.IncrementalPrices.get_Item(count - 1);
		}
		return _0024bFA.IncrementalPrices.get_Item(num);
	}

	public int _0024pHb()
	{
		return _0024bFA.PlayerBuyMinLevel;
	}

	public List<ItemInfo> _0024PHb()
	{
		return _0024bFA.NeedItems;
	}

	public IEnumerable<ItemInfo> _0024qHb(int _1)
	{
		foreach (ItemInfo needItem in _0024bFA.NeedItems)
		{
			yield return needItem * _1;
		}
	}

	public int _0024QHb()
	{
		return _0024bFA.NormalPrice;
	}

	public int _0024rHb()
	{
		return _0024CFA;
	}

	public int _0024RHb()
	{
		if (_0024bFA.SellNumMax == 0)
		{
			return 0;
		}
		return _0024bFA.SellNumMax + _0024eFA;
	}

	public int _0024sHb()
	{
		return _0024bFA.BatchSellMax;
	}

	public void _0024SHb()
	{
		_0024CFA = 0;
	}

	public bool _0024tHb()
	{
		return _0024bFA.SellNumMax != 0;
	}

	public bool _0024THb()
	{
		if (!_0024tHb())
		{
			return false;
		}
		return _0024rHb() >= _0024RHb();
	}

	public bool _0024uHb(int _1)
	{
		if (!_0024tHb())
		{
			return true;
		}
		return _0024rHb() + _1 <= _0024RHb();
	}

	public void _0024UHb(int _1 = 1)
	{
		_0024CFA += _1;
	}

	public bool _0024vHb()
	{
		return _0024bFA.StoreItemRefreshType != StoreItemRefreshType.StoreItemRefreshType_Forever;
	}

	public DateTime _0024VHb()
	{
		if (!_0024vHb())
		{
			return DateTime.MaxValue;
		}
		return _0024cFA;
	}

	public void _0024wHb(DateTime _1)
	{
		if (_0024vHb())
		{
			_0024cFA = _1;
		}
	}

	public bool _0024WHb(DateTime _1)
	{
		if (_0024xHb(_1))
		{
			_0024CFA = 0;
			return true;
		}
		return false;
	}

	private bool _0024xHb(DateTime _1)
	{
		if (!_0024vHb())
		{
			return false;
		}
		if (_0024cFA > _1)
		{
			return false;
		}
		DateTime maxValue = DateTime.MaxValue;
		int storeItemResetParam = _0024bFA.StoreItemResetParam;
		switch (_0024bFA.StoreItemRefreshType)
		{
		case StoreItemRefreshType.StoreItemRefreshType_FixedTime:
		{
			if (storeItemResetParam <= 0)
			{
				_0024cFA = DateTime.MaxValue;
			}
			if (_0024cFA == DateTime.MinValue)
			{
				maxValue = UnnaturalTimeCalculator._0024RMb(_1).AddDays(storeItemResetParam);
				break;
			}
			int num = (int)(_1 - _0024cFA).TotalHours / 24 / storeItemResetParam + 1;
			int num2 = storeItemResetParam * num;
			maxValue = UnnaturalTimeCalculator._0024RMb(_0024cFA).AddDays(num2);
			break;
		}
		case StoreItemRefreshType.StoreItemRefreshType_WeekTime:
			maxValue = UnnaturalTimeCalculator._0024TMb(_1);
			break;
		case StoreItemRefreshType.StoreItemRefreshType_MonthTime:
			maxValue = UnnaturalTimeCalculator._0024uMb(_1);
			break;
		case StoreItemRefreshType.StoreItemRefreshType_DiscontinuousFixedTime:
			maxValue = UnnaturalTimeCalculator._0024RMb(_1).AddDays(storeItemResetParam);
			break;
		default:
			maxValue = DateTime.MaxValue;
			break;
		}
		if (maxValue != _0024cFA)
		{
			_0024cFA = maxValue;
			return true;
		}
		return false;
	}

	public bool _0024XHb()
	{
		return _0024bFA.FirstPrice != 0;
	}

	public IEnumerable<ItemInfo> _0024yHb()
	{
		return _0024bFA.FirstReward;
	}

	public int _0024YHb()
	{
		return _0024bFA.FirstPrice;
	}

	public int _0024zHb()
	{
		return _0024bFA.DiscountPrice;
	}

	public List<ItemInfo> _0024ZHb()
	{
		return _0024bFA.FirstReward;
	}

	public StoreItemUnlockType _0024aib()
	{
		return _0024bFA.StoreItemUnlockType;
	}

	public int _0024Aib()
	{
		return _0024bFA.StoreItemUnlockParam1;
	}

	public int _0024bib()
	{
		return _0024bFA.StoreItemUnlockParam2;
	}

	public void _0024Bib()
	{
		_0024dFA = StoreItemUnlockType.StoreItemUnlockType_None;
	}

	public void _0024cib(StoreItemUnlockType _1)
	{
		_0024dFA = _1;
	}

	public StoreItemShowType _0024Cib()
	{
		return _0024bFA.StoreItemShowType;
	}

	public int _0024dib()
	{
		return _0024bFA.StoreItemShowParam1;
	}

	public int _0024Dib()
	{
		return _0024bFA.StoreItemShowParam2;
	}

	public bool _0024eib(int _1 = 0)
	{
		if (_0024THb() && !_0024bFA.SoldOutShow)
		{
			return false;
		}
		return _0024DFA;
	}

	public void _0024Eib()
	{
		_0024DFA = false;
	}

	public void _0024fib()
	{
		_0024DFA = true;
	}

	public void _0024Fib(int _1)
	{
		_0024eFA = _1;
	}
}
