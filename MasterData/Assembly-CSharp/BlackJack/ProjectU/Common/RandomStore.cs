using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class RandomStore
{
	[CompilerGenerated]
	private int _0024aOA;

	[CompilerGenerated]
	private DateTime _0024AOA;

	[CompilerGenerated]
	private int _0024bOA;

	public List<RandomStoreItem> Items = new List<RandomStoreItem>();

	private ConfigDataRandomStoreInfo _0024BOA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024aOA;
		}
		[CompilerGenerated]
		set
		{
			_0024aOA = value;
		}
	}

	public DateTime NextRefreshTime
	{
		[CompilerGenerated]
		get
		{
			return _0024AOA;
		}
		[CompilerGenerated]
		set
		{
			_0024AOA = value;
		}
	}

	public int ManualRefreshNums
	{
		[CompilerGenerated]
		get
		{
			return _0024bOA;
		}
		[CompilerGenerated]
		set
		{
			_0024bOA = value;
		}
	}

	public CurrencyType _0024YKb()
	{
		return _0024blb().CurrencyType;
	}

	public int _0024zKb()
	{
		return _0024blb().Price;
	}

	public RandomStoreItem _0024ZKb(int p1)
	{
		if (Items.Count > p1 && p1 >= 0)
		{
			return Items.get_Item(p1);
		}
		return null;
	}

	public int _0024alb(int p1)
	{
		return Items.FindIndex((RandomStoreItem randomStoreItem) => randomStoreItem.Id == p1);
	}

	public RandomStoreRefreshType _0024Alb()
	{
		return _0024blb().RefreshType;
	}

	public ConfigDataRandomStoreInfo _0024blb()
	{
		if (_0024BOA == null)
		{
			_0024BOA = ConfigDataLoader.Instance.GetConfigDataRandomStoreInfo(Id);
		}
		return _0024BOA;
	}

	public void _0024Blb(int p1, Random p2)
	{
		Items.Clear();
		RandomStoreItemDataKey key = new RandomStoreItemDataKey(Id, p1);
		if (!RandomStoreDataHelper.Stores.TryGetValue(key, out var value))
		{
			DebugUtility._0024WDb("RandomStore::GenerateItems key not found storeId={0}, levelZoneId={1}", Id, p1);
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
			int randomNumberByWeight = p2.GetRandomNumberByWeight(dictionary, num);
			RandomStoreItem item = new RandomStoreItem
			{
				Id = value.get_Item(randomNumberByWeight).Id
			};
			list.Add(item);
		}
		Items.AddRange(list);
	}
}
