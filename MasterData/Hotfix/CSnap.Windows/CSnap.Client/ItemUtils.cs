using System.Collections.Generic;
using System.Linq;
using Google.Protobuf.Collections;
using Model;

namespace CSnap.Client;

public class ItemUtils
{
	public static List<RewardData> SCItemMap2RewardDataList(MapField<int, long> itemMap, bool isGet = false)
	{
		Dictionary<int, RewardData> dictionary = new Dictionary<int, RewardData>();
		foreach (KeyValuePair<int, long> item in itemMap)
		{
			int num = item.Key;
			long value = item.Value;
			if (num == 99)
			{
				num = 2;
			}
			if (!dictionary.ContainsKey(num))
			{
				dictionary.Add(num, new RewardData((uint)num, value, isGet));
				continue;
			}
			RewardData value2 = dictionary.get_Item(num);
			value2.count += value;
			dictionary.set_Item(num, value2);
		}
		return dictionary.Values.ToList();
	}

	public static List<RewardData> SCItemMap2RewardDataList(MapField<uint, uint> itemMap, bool isGet = false)
	{
		Dictionary<uint, RewardData> dictionary = new Dictionary<uint, RewardData>();
		foreach (KeyValuePair<uint, uint> item in itemMap)
		{
			uint num = item.Key;
			long num2 = item.Value;
			if (num == 99)
			{
				num = 2u;
			}
			if (!dictionary.ContainsKey(num))
			{
				dictionary.Add(num, new RewardData(num, num2, isGet));
				continue;
			}
			RewardData value = dictionary.get_Item(num);
			value.count += num2;
			dictionary.set_Item(num, value);
		}
		return dictionary.Values.ToList();
	}

	public static List<ItemInfo> ItemInfoCheck(List<ItemInfo> originalList)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		long num = 0L;
		long num2 = 0L;
		for (int i = 0; i < originalList.Count; i++)
		{
			switch ((EItemSpId)originalList.get_Item(i).id)
			{
			case EItemSpId.PaidDiamondId:
				num += originalList.get_Item(i).count;
				break;
			case EItemSpId.FreeDiamondId:
				num2 += originalList.get_Item(i).count;
				break;
			default:
				list.Add(originalList.get_Item(i));
				break;
			}
		}
		if (num > 0 || num2 > 0)
		{
			ItemInfo itemInfo = new ItemInfo();
			itemInfo.id = 2u;
			itemInfo.count = num + num2;
			itemInfo.itemBase = PbConfigManager.GetTables().TbItemsBase.Get((int)itemInfo.id);
			list.Add(itemInfo);
		}
		return list;
	}
}
