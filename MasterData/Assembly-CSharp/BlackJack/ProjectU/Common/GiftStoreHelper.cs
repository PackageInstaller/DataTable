using System;
using System.Collections.Generic;
using System.Threading;
using BlackJack.ConfigData;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public static class GiftStoreHelper
{
	private static int _0024uhA;

	public static int _0024eIb(int _1, List<int> _1, List<ItemInfo> _1)
	{
		ConfigDataCollectionParamInfo configDataCollectionParamInfo = ConfigDataLoader.Instance.GetConfigDataCollectionParamInfo(_1);
		if (configDataCollectionParamInfo == null)
		{
			return 7116;
		}
		if (_1.Count != configDataCollectionParamInfo.AllChoices.Count)
		{
			return 7119;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			int num = _1.get_Item(i);
			List<ItemInfo> list = configDataCollectionParamInfo.AllChoices.get_Item(i);
			if (num < 0 || num >= list.Count)
			{
				return 7118;
			}
			_1?.Add(list.get_Item(num));
		}
		return 0;
	}

	public static int _0024EIb(int _1, string _1, out GiftStoreCollectionItemCustomParams _1, List<ItemInfo> _1 = null)
	{
		_1 = null;
		try
		{
			_1 = JsonConvert.DeserializeObject<GiftStoreCollectionItemCustomParams>(_1);
		}
		catch (Exception)
		{
			return 7117;
		}
		if (_1 == null || string.IsNullOrEmpty(_1.chargeId))
		{
			return 7117;
		}
		return _0024eIb(_1, _1.SelectIndexes, _1);
	}

	public static long _0024fIb()
	{
		return _0024FIb(Interlocked.Increment(ref _0024uhA));
	}

	private static long _0024FIb(int _1)
	{
		uint num = Convert.ToUInt32(_1);
		return (long)((((Convert.ToUInt64(DateTime.Now.Ticks) >> 24) & 0xFFFFFFFFFFFFL) << 17) | (num & 0x1FFFF));
	}
}
