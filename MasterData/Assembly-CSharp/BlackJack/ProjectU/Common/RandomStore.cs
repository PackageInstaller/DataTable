using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class RandomStore
{
	[CompilerGenerated]
	private int _0024WnA;

	[CompilerGenerated]
	private DateTime _0024xnA;

	[CompilerGenerated]
	private int _0024XnA;

	public List<RandomStoreItem> Items = new List<RandomStoreItem>();

	private ConfigDataRandomStoreInfo _0024ynA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024WnA;
		}
		[CompilerGenerated]
		set
		{
			_0024WnA = value;
		}
	}

	public DateTime NextRefreshTime
	{
		[CompilerGenerated]
		get
		{
			return _0024xnA;
		}
		[CompilerGenerated]
		set
		{
			_0024xnA = value;
		}
	}

	public int ManualRefreshNums
	{
		[CompilerGenerated]
		get
		{
			return _0024XnA;
		}
		[CompilerGenerated]
		set
		{
			_0024XnA = value;
		}
	}

	public CurrencyType _0024pkb()
	{
		return _0024Rkb().CurrencyType;
	}

	public int _0024Pkb()
	{
		return _0024Rkb().Price;
	}

	public RandomStoreItem _0024qkb(int _1)
	{
		if (Items.Count > _1 && _1 >= 0)
		{
			return Items.get_Item(_1);
		}
		return null;
	}

	public int _0024Qkb(int _1)
	{
		return Items.FindIndex((RandomStoreItem randomStoreItem) => randomStoreItem.Id == _1);
	}

	public RandomStoreRefreshType _0024rkb()
	{
		return _0024Rkb().RefreshType;
	}

	public ConfigDataRandomStoreInfo _0024Rkb()
	{
		if (_0024ynA == null)
		{
			_0024ynA = ConfigDataLoader.Instance.GetConfigDataRandomStoreInfo(Id);
		}
		return _0024ynA;
	}

	public void _0024skb(int _1, Random _1)
	{
		Items.Clear();
		RandomStoreItemDataKey key = new RandomStoreItemDataKey(Id, _1);
		if (!RandomStoreDataHelper.Stores.TryGetValue(key, out var value))
		{
			DebugUtility._0024Pdb("RandomStore::GenerateItems key not found storeId={0}, levelZoneId={1}", Id, _1);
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
