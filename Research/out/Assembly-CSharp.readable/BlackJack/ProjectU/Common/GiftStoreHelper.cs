using System;
using System.Collections.Generic;
using System.Threading;
using BlackJack.ConfigData;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public static class GiftStoreHelper
{
	private static int _0024mHA;

	public static int _0024kjb(int p1, List<int> p2, List<ItemInfo> p3)
	{
		ConfigDataCollectionParamInfo configDataCollectionParamInfo = ConfigDataLoader.Instance.GetConfigDataCollectionParamInfo(p1);
		if (configDataCollectionParamInfo == null)
		{
			return 7116;
		}
		if (p2.Count != configDataCollectionParamInfo.AllChoices.Count)
		{
			return 7119;
		}
		for (int i = 0; i < p2.Count; i++)
		{
			int num = p2.get_Item(i);
			List<ItemInfo> list = configDataCollectionParamInfo.AllChoices.get_Item(i);
			if (num < 0 || num >= list.Count)
			{
				return 7118;
			}
			p3?.Add(list.get_Item(num));
		}
		return 0;
	}

	public static int _0024Kjb(int p1, string p2, out GiftStoreCollectionItemCustomParams p3, List<ItemInfo> p4 = null)
	{
		p3 = null;
		try
		{
			p3 = JsonConvert.DeserializeObject<GiftStoreCollectionItemCustomParams>(p2);
		}
		catch (Exception)
		{
			return 7117;
		}
		if (p3 == null || string.IsNullOrEmpty(p3.chargeId))
		{
			return 7117;
		}
		return _0024kjb(p1, p3.SelectIndexes, p4);
	}

	public static long _0024ljb()
	{
		return _0024Ljb(Interlocked.Increment(ref _0024mHA));
	}

	private static long _0024Ljb(int p1)
	{
		uint num = Convert.ToUInt32(p1);
		return (long)((((Convert.ToUInt64(DateTime.Now.Ticks) >> 24) & 0xFFFFFFFFFFFFL) << 17) | (num & 0x1FFFF));
	}
}
