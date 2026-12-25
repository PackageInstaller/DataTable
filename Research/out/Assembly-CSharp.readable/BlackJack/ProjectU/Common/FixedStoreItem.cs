using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FixedStoreItem
{
	private ConfigDataFixedStoreItemInfo _0024wFA;

	private int _0024WFA;

	private DateTime _0024xFA;

	private int _0024XFA;

	private StoreItemUnlockType _0024yFA;

	private bool _0024YFA = true;

	private int _0024zFA;

	public ConfigDataFixedStoreItemInfo Cfg => _0024wFA;

	public DateTime ShowEndTime
	{
		get
		{
			if (string.IsNullOrEmpty(_0024wFA.ShowEndTimeStr))
			{
				return DateTime.MaxValue;
			}
			if (DateTime.TryParse(_0024wFA.ShowEndTimeStr, out var result))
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
			if (string.IsNullOrEmpty(_0024wFA.ShowStartTimeStr))
			{
				return DateTime.MinValue;
			}
			if (DateTime.TryParse(_0024wFA.ShowStartTimeStr, out var result))
			{
				return result;
			}
			return DateTime.MinValue;
		}
	}

	public StoreItemRefreshType RefreshType => _0024wFA.StoreItemRefreshType;

	public int ResetParam => _0024wFA.StoreItemResetParam;

	public StoreItemUnlockType LockType => _0024yFA;

	public FixedStoreItem(int p1, int p2, DateTime p3)
	{
		_0024WFA = p1;
		_0024XFA = p2;
		_0024xFA = p3;
		_0024yFA = StoreItemUnlockType.StoreItemUnlockType_None;
		_0024wFA = ConfigDataLoader.Instance.GetConfigDataFixedStoreItemInfo(p1);
		_0024zFA = 0;
	}

	public int _0024sib()
	{
		return _0024WFA;
	}

	public ItemInfo _0024Sib()
	{
		return _0024wFA.ItemInfo;
	}

	public CurrencyType _0024tib()
	{
		return _0024wFA.CurrencyType;
	}

	public int _0024Tib(DateTime p1)
	{
		int num = 0;
		if (_0024gIb() && _0024Zib() == 0)
		{
			return _0024hIb();
		}
		if (_0024wib())
		{
			return _0024Wib();
		}
		if (_0024Vib(p1))
		{
			return _0024HIb();
		}
		return _0024zib();
	}

	public int _0024uib(int p1, DateTime p2)
	{
		int num = 0;
		for (int i = 0; i < p1; i++)
		{
			if (i == 0 && _0024gIb() && _0024Zib() == 0)
			{
				num += _0024hIb();
			}
			else if (_0024wib())
			{
				num += _0024Wib();
			}
			else
			{
				num = ((!_0024Vib(p2)) ? (num + _0024zib()) : (num + _0024HIb()));
			}
		}
		return num;
	}

	public bool _0024Uib()
	{
		if (_0024wib())
		{
			return true;
		}
		return false;
	}

	public int _0024vib()
	{
		int result = 0;
		if (_0024wib())
		{
			result = _0024xib();
		}
		return result;
	}

	public bool _0024Vib(DateTime p1)
	{
		if (p1 >= _0024wFA.DiscountStartTime)
		{
			return p1 < _0024wFA.DiscountEndTime;
		}
		return false;
	}

	private bool _0024wib()
	{
		bool flag = false;
		if (_0024wFA.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_FixedTime || _0024wFA.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_WeekTime || _0024wFA.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_MonthTime || _0024wFA.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_Forever)
		{
			flag = true;
		}
		if (flag && _0024wFA.IncrementalPrices.Count > 0)
		{
			return true;
		}
		return false;
	}

	private int _0024Wib()
	{
		int count = _0024wFA.IncrementalPrices.Count;
		if (count == 0)
		{
			return 0;
		}
		if (_0024XFA >= count)
		{
			return _0024wFA.IncrementalPrices.get_Item(count - 1);
		}
		return _0024wFA.IncrementalPrices.get_Item(_0024XFA);
	}

	private int _0024xib()
	{
		int count = _0024wFA.IncrementalPrices.Count;
		if (count == 0)
		{
			return 0;
		}
		int num = _0024XFA + 1;
		if (num >= count)
		{
			return _0024wFA.IncrementalPrices.get_Item(count - 1);
		}
		return _0024wFA.IncrementalPrices.get_Item(num);
	}

	public int _0024Xib()
	{
		return _0024wFA.PlayerBuyMinLevel;
	}

	public List<ItemInfo> _0024yib()
	{
		return _0024wFA.NeedItems;
	}

	public IEnumerable<ItemInfo> _0024Yib(int p1)
	{
		foreach (ItemInfo needItem in _0024wFA.NeedItems)
		{
			yield return needItem * p1;
		}
	}

	public int _0024zib()
	{
		return _0024wFA.NormalPrice;
	}

	public int _0024Zib()
	{
		return _0024XFA;
	}

	public int _0024aIb()
	{
		if (_0024wFA.SellNumMax == 0)
		{
			return 0;
		}
		return _0024wFA.SellNumMax + _0024zFA;
	}

	public int _0024AIb()
	{
		return _0024wFA.BatchSellMax;
	}

	public void _0024bIb()
	{
		_0024XFA = 0;
	}

	public bool _0024BIb()
	{
		return _0024wFA.SellNumMax != 0;
	}

	public bool _0024cIb()
	{
		if (!_0024BIb())
		{
			return false;
		}
		return _0024Zib() >= _0024aIb();
	}

	public bool _0024CIb(int p1)
	{
		if (!_0024BIb())
		{
			return true;
		}
		return _0024Zib() + p1 <= _0024aIb();
	}

	public void _0024dIb(int p1 = 1)
	{
		_0024XFA += p1;
	}

	public bool _0024DIb()
	{
		return _0024wFA.StoreItemRefreshType != StoreItemRefreshType.StoreItemRefreshType_Forever;
	}

	public DateTime _0024eIb()
	{
		if (!_0024DIb())
		{
			return DateTime.MaxValue;
		}
		return _0024xFA;
	}

	public void _0024EIb(DateTime p1)
	{
		if (_0024DIb())
		{
			_0024xFA = p1;
		}
	}

	public bool _0024fIb(DateTime p1)
	{
		if (_0024FIb(p1))
		{
			_0024XFA = 0;
			return true;
		}
		return false;
	}

	private bool _0024FIb(DateTime p1)
	{
		if (!_0024DIb())
		{
			return false;
		}
		if (_0024xFA > p1)
		{
			return false;
		}
		DateTime maxValue = DateTime.MaxValue;
		int storeItemResetParam = _0024wFA.StoreItemResetParam;
		switch (_0024wFA.StoreItemRefreshType)
		{
		case StoreItemRefreshType.StoreItemRefreshType_FixedTime:
		{
			if (storeItemResetParam <= 0)
			{
				_0024xFA = DateTime.MaxValue;
			}
			if (_0024xFA == DateTime.MinValue)
			{
				maxValue = UnnaturalTimeCalculator._0024bNb(p1).AddDays(storeItemResetParam);
				break;
			}
			int num = (int)(p1 - _0024xFA).TotalHours / 24 / storeItemResetParam + 1;
			int num2 = storeItemResetParam * num;
			maxValue = UnnaturalTimeCalculator._0024bNb(_0024xFA).AddDays(num2);
			break;
		}
		case StoreItemRefreshType.StoreItemRefreshType_WeekTime:
			maxValue = UnnaturalTimeCalculator._0024dNb(p1);
			break;
		case StoreItemRefreshType.StoreItemRefreshType_MonthTime:
			maxValue = UnnaturalTimeCalculator._0024DNb(p1);
			break;
		case StoreItemRefreshType.StoreItemRefreshType_DiscontinuousFixedTime:
			maxValue = UnnaturalTimeCalculator._0024bNb(p1).AddDays(storeItemResetParam);
			break;
		default:
			maxValue = DateTime.MaxValue;
			break;
		}
		if (maxValue != _0024xFA)
		{
			_0024xFA = maxValue;
			return true;
		}
		return false;
	}

	public bool _0024gIb()
	{
		return _0024wFA.FirstPrice != 0;
	}

	public IEnumerable<ItemInfo> _0024GIb()
	{
		return _0024wFA.FirstReward;
	}

	public int _0024hIb()
	{
		return _0024wFA.FirstPrice;
	}

	public int _0024HIb()
	{
		return _0024wFA.DiscountPrice;
	}

	public List<ItemInfo> _0024iIb()
	{
		return _0024wFA.FirstReward;
	}

	public StoreItemUnlockType _0024IIb()
	{
		return _0024wFA.StoreItemUnlockType;
	}

	public int _0024jIb()
	{
		return _0024wFA.StoreItemUnlockParam1;
	}

	public int _0024JIb()
	{
		return _0024wFA.StoreItemUnlockParam2;
	}

	public void _0024kIb()
	{
		_0024yFA = StoreItemUnlockType.StoreItemUnlockType_None;
	}

	public void _0024KIb(StoreItemUnlockType p1)
	{
		_0024yFA = p1;
	}

	public StoreItemShowType _0024lIb()
	{
		return _0024wFA.StoreItemShowType;
	}

	public int _0024LIb()
	{
		return _0024wFA.StoreItemShowParam1;
	}

	public int _0024mIb()
	{
		return _0024wFA.StoreItemShowParam2;
	}

	public bool _0024MIb(int p1 = 0)
	{
		if (_0024cIb() && !_0024wFA.SoldOutShow)
		{
			return false;
		}
		return _0024YFA;
	}

	public void _0024nIb()
	{
		_0024YFA = false;
	}

	public void _0024NIb()
	{
		_0024YFA = true;
	}

	public void _0024oIb(int p1)
	{
		_0024zFA = p1;
	}
}
