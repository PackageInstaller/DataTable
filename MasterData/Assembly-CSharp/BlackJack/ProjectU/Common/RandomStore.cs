using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class RandomStore
{
	[CompilerGenerated]
	private int _0024hoA;

	[CompilerGenerated]
	private DateTime _0024HoA;

	[CompilerGenerated]
	private int _0024ioA;

	public List<RandomStoreItem> Items = new List<RandomStoreItem>();

	private ConfigDataRandomStoreInfo _0024IoA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024hoA;
		}
		[CompilerGenerated]
		set
		{
			_0024hoA = value;
		}
	}

	public DateTime NextRefreshTime
	{
		[CompilerGenerated]
		get
		{
			return _0024HoA;
		}
		[CompilerGenerated]
		set
		{
			_0024HoA = value;
		}
	}

	public int ManualRefreshNums
	{
		[CompilerGenerated]
		get
		{
			return _0024ioA;
		}
		[CompilerGenerated]
		set
		{
			_0024ioA = value;
		}
	}

	public CurrencyType _0024Skb()
	{
		return _0024vkb().CurrencyType;
	}

	public int _0024tkb()
	{
		return _0024vkb().Price;
	}

	public RandomStoreItem _0024Tkb(int _1)
	{
		if (Items.Count > _1 && _1 >= 0)
		{
			return Items.get_Item(_1);
		}
		return null;
	}

	public int _0024ukb(int _1)
	{
		return Items.FindIndex((RandomStoreItem randomStoreItem) => randomStoreItem.Id == _1);
	}

	public RandomStoreRefreshType _0024Ukb()
	{
		return _0024vkb().RefreshType;
	}

	public ConfigDataRandomStoreInfo _0024vkb()
	{
		if (_0024IoA == null)
		{
			_0024IoA = ConfigDataLoader.Instance.GetConfigDataRandomStoreInfo(Id);
		}
		return _0024IoA;
	}

	public void _0024Vkb(int _1, Random _1)
	{
		Items.Clear();
		RandomStoreItemDataKey key = new RandomStoreItemDataKey(Id, _1);
		if (!RandomStoreDataHelper.Stores.TryGetValue(key, out var value))
		{
			DebugUtility._0024rdb("RandomStore::GenerateItems key not found storeId={0}, levelZoneId={1}", Id, _1);
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int num = 0;
		if (value != null)
		{
			for (int i = 0; i < value.Count; i++)
			{
				int weight = value.get_Item(i).Weight;
				num += weight;
				dictionary.Add(i, weight);
			}
		}
		ConfigDataRandomStoreInfo configDataRandomStoreInfo = ConfigDataLoader.Instance.GetConfigDataRandomStoreInfo(Id);
		List<RandomStoreItem> list = new List<RandomStoreItem>();
		for (int j = 0; j < configDataRandomStoreInfo.ItemCount; j++)
		{
			int randomNumberByWeight = _1.GetRandomNumberByWeight(dictionary, num);
			RandomStoreItem item = new RandomStoreItem
			{
				Id = value.get_Item(randomNumberByWeight).Id
			};
			list.Add(item);
		}
		Items.AddRange(list);
	}
}
