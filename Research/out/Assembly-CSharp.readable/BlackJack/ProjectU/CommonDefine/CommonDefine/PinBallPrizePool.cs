using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public sealed class PinBallPrizePool : IReadyOnlyPinBallPrizePool
{
	public int Id { get; }

	public ConfigDataPrizePoolInfo ConfInfo { get; }

	public Dictionary<int, int> AlreadyGetNormalPrizeIdAndCount { get; }

	public Dictionary<int, int> AlreadyGetGrandPrizeIdAndCount { get; }

	public List<PrizeRecord> PrizeRecords { get; }

	public PinBallPrizePool()
	{
		AlreadyGetGrandPrizeIdAndCount = new Dictionary<int, int>();
		AlreadyGetNormalPrizeIdAndCount = new Dictionary<int, int>();
		PrizeRecords = new List<PrizeRecord>();
	}

	public PinBallPrizePool(int p1)
	{
		Id = p1;
		AlreadyGetGrandPrizeIdAndCount = new Dictionary<int, int>();
		AlreadyGetNormalPrizeIdAndCount = new Dictionary<int, int>();
		PrizeRecords = new List<PrizeRecord>();
		ConfInfo = ConfigDataLoader.Instance.GetConfigDataPrizePoolInfo(p1);
	}

	public PinBallPrizePool(int p1, IDictionary<int, int> p2, IDictionary<int, int> p3, IEnumerable<PrizeRecord> p4)
	{
		Id = p1;
		ConfInfo = ConfigDataLoader.Instance.GetConfigDataPrizePoolInfo(p1);
		AlreadyGetGrandPrizeIdAndCount = new Dictionary<int, int>(p3);
		AlreadyGetNormalPrizeIdAndCount = new Dictionary<int, int>(p2);
		PrizeRecords = new List<PrizeRecord>(p4);
	}

	public void ResetUnlimitedRaffleReward()
	{
		if (ConfInfo.IsUnlimitPool)
		{
			AlreadyGetGrandPrizeIdAndCount.Clear();
			AlreadyGetNormalPrizeIdAndCount.Clear();
		}
	}

	public IEnumerable<ItemInfo> DrawWithCount(int p1, Random p2, out IDictionary<int, int> p3, out IEnumerable<PrizeRecord> p4, DateTime p5)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		List<PrizeRecord> list2 = new List<PrizeRecord>();
		List<int> list3 = CombineAllLeftPrizeIdsToList();
		Dictionary<int, int> allPrizeLeftRestrictionAppearCountInCurrentStatus = GetAllPrizeLeftRestrictionAppearCountInCurrentStatus();
		foreach (int prizeId in allPrizeLeftRestrictionAppearCountInCurrentStatus.Keys)
		{
			list3.RemoveAll((int num4) => num4 == prizeId);
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		int num = 0;
		List<int> list4 = new List<int>();
		while (p1 > 0)
		{
			num++;
			foreach (KeyValuePair<int, int> item in allPrizeLeftRestrictionAppearCountInCurrentStatus)
			{
				if (item.Value <= num)
				{
					ConfigDataPrizeInfo configDataPrizeInfo = ConfigDataLoader.Instance.GetConfigDataPrizeInfo(item.Key);
					list4.AddRange(Enumerable.Repeat(item.Key, configDataPrizeInfo.PrizeItemCout));
				}
			}
			foreach (int item2 in list4.Distinct())
			{
				allPrizeLeftRestrictionAppearCountInCurrentStatus.Remove(item2);
			}
			list3.AddRange(list4);
			list4.Clear();
			Dictionary<int, int> dictionary3 = new Dictionary<int, int>();
			List<int> list5 = list3.Distinct().ToList();
			foreach (int prizeId2 in list5)
			{
				int num2 = Enumerable.Count(list3, (int num4) => num4 == prizeId2);
				int weight = ConfigDataLoader.Instance.GetConfigDataPrizeInfo(prizeId2).Weight;
				dictionary3.Add(prizeId2, weight * num2);
			}
			p2.ShuffleWithWeight(list5, dictionary3.Values.ToList());
			int num3 = list5.First();
			ConfigDataPrizeInfo configDataPrizeInfo2 = ConfigDataLoader.Instance.GetConfigDataPrizeInfo(num3);
			list.AddRange(configDataPrizeInfo2.PrizeItem);
			list2.Add(new PrizeRecord
			{
				Id = num3,
				GetTime = p5
			});
			if (configDataPrizeInfo2.IsGrandPrize)
			{
				if (dictionary.ContainsKey(configDataPrizeInfo2.ID))
				{
					dictionary.get_Item(configDataPrizeInfo2.ID)++;
				}
				else
				{
					dictionary.Add(configDataPrizeInfo2.ID, 1);
				}
			}
			else if (dictionary2.ContainsKey(configDataPrizeInfo2.ID))
			{
				dictionary2.get_Item(configDataPrizeInfo2.ID)++;
			}
			else
			{
				dictionary2.Add(configDataPrizeInfo2.ID, 1);
			}
			list3.Remove(num3);
			p1--;
		}
		p3 = new Dictionary<int, int>(dictionary2);
		foreach (KeyValuePair<int, int> item3 in dictionary)
		{
			p3.Add(item3.Key, item3.Value);
		}
		p4 = list2;
		return list;
	}

	public int GetId()
	{
		return Id;
	}

	public int GetStartTimeOffset()
	{
		return ConfInfo.StartTimeOffset;
	}

	public IEnumerable<int> GetLeftNormalPrizeIds()
	{
		return CombineLeftNormalPrizeIdsToList();
	}

	public IEnumerable<int> GetLeftGrandPrizeIds()
	{
		return CombineLeftGrandPrizeIdsToList().Distinct();
	}

	public IEnumerable<int> GetAllLeftPrizeIds()
	{
		return CombineAllLeftPrizeIdsToList();
	}

	public bool CanUnlockNextPrizePool()
	{
		int grandPrizeCount = ConfInfo.GrandPrizeCount;
		if (grandPrizeCount == 0)
		{
			return true;
		}
		int num = 0;
		foreach (KeyValuePair<int, int> item in AlreadyGetGrandPrizeIdAndCount)
		{
			num += item.Value;
		}
		return num >= grandPrizeCount;
	}

	public IDictionary<int, int> GetAlreadyGetPrizeIdAndCountByPrizeType(PinBallMachinePrizeType p1)
	{
		return p1 switch
		{
			PinBallMachinePrizeType.Normal => (IDictionary<int, int>)AlreadyGetNormalPrizeIdAndCount, 
			PinBallMachinePrizeType.Grand => AlreadyGetGrandPrizeIdAndCount, 
			_ => null, 
		};
	}

	public IEnumerable<PrizeRecord> GetPrizeRecords()
	{
		return PrizeRecords;
	}

	private Dictionary<int, int> GetAllPrizeLeftRestrictionAppearCountInCurrentStatus()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int num = AlreadyGetNormalPrizeIdAndCount.Sum((KeyValuePair<int, int> p1) => p1.Value) + AlreadyGetGrandPrizeIdAndCount.Sum((KeyValuePair<int, int> p1) => p1.Value);
		foreach (KeyValuePair<int, int> item in ConfigDataLoader.Instance.GetPrizePoolPrizeIdAndCountByPrizePoolId(Id))
		{
			int key = item.Key;
			int num2 = ConfigDataLoader.Instance.GetConfigDataPrizeInfo(key).AccSelectTimes - num;
			if (num2 > 0)
			{
				dictionary.Add(key, num2);
			}
		}
		return dictionary;
	}

	private List<int> CombineAllLeftPrizeIdsToList()
	{
		List<int> list = new List<int>();
		IDictionary<int, int> prizePoolPrizeIdAndCountByPrizePoolId = ConfigDataLoader.Instance.GetPrizePoolPrizeIdAndCountByPrizePoolId(Id);
		Dictionary<int, int>.KeyCollection keys = AlreadyGetGrandPrizeIdAndCount.Keys;
		Dictionary<int, int>.KeyCollection keys2 = AlreadyGetNormalPrizeIdAndCount.Keys;
		IEnumerable<int> second = keys.Concat(keys2);
		foreach (int item in prizePoolPrizeIdAndCountByPrizePoolId.Keys.Except(second))
		{
			list.AddRange(Enumerable.Repeat(item, prizePoolPrizeIdAndCountByPrizePoolId.get_Item(item)));
		}
		foreach (int item2 in keys)
		{
			int count = prizePoolPrizeIdAndCountByPrizePoolId.get_Item(item2) - AlreadyGetGrandPrizeIdAndCount.get_Item(item2);
			list.AddRange(Enumerable.Repeat(item2, count));
		}
		foreach (int item3 in keys2)
		{
			int count2 = prizePoolPrizeIdAndCountByPrizePoolId.get_Item(item3) - AlreadyGetNormalPrizeIdAndCount.get_Item(item3);
			list.AddRange(Enumerable.Repeat(item3, count2));
		}
		DebugUtility._0024VDb("CombineAllLeftPrizeToList prizePool left prize ids is {0}", list.ToString());
		return list;
	}

	private List<int> CombineLeftGrandPrizeIdsToList()
	{
		List<int> list = new List<int>();
		IDictionary<int, int> prizePoolPrizeIdAndCountByPrizePoolId = ConfigDataLoader.Instance.GetPrizePoolPrizeIdAndCountByPrizePoolId(Id);
		Dictionary<int, int>.KeyCollection keys = AlreadyGetGrandPrizeIdAndCount.Keys;
		foreach (int item in prizePoolPrizeIdAndCountByPrizePoolId.Keys.Except(keys))
		{
			if (ConfigDataLoader.Instance.GetConfigDataPrizeInfo(item).IsGrandPrize)
			{
				list.AddRange(Enumerable.Repeat(item, prizePoolPrizeIdAndCountByPrizePoolId.get_Item(item)));
			}
		}
		foreach (int item2 in keys)
		{
			int count = prizePoolPrizeIdAndCountByPrizePoolId.get_Item(item2) - AlreadyGetGrandPrizeIdAndCount.get_Item(item2);
			list.AddRange(Enumerable.Repeat(item2, count));
		}
		return list;
	}

	private List<int> CombineLeftNormalPrizeIdsToList()
	{
		List<int> list = new List<int>();
		IDictionary<int, int> prizePoolPrizeIdAndCountByPrizePoolId = ConfigDataLoader.Instance.GetPrizePoolPrizeIdAndCountByPrizePoolId(Id);
		Dictionary<int, int>.KeyCollection keys = AlreadyGetNormalPrizeIdAndCount.Keys;
		foreach (int item in prizePoolPrizeIdAndCountByPrizePoolId.Keys.Except(keys))
		{
			if (!ConfigDataLoader.Instance.GetConfigDataPrizeInfo(item).IsGrandPrize)
			{
				list.AddRange(Enumerable.Repeat(item, prizePoolPrizeIdAndCountByPrizePoolId.get_Item(item)));
			}
		}
		foreach (int item2 in keys)
		{
			int count = prizePoolPrizeIdAndCountByPrizePoolId.get_Item(item2) - AlreadyGetNormalPrizeIdAndCount.get_Item(item2);
			list.AddRange(Enumerable.Repeat(item2, count));
		}
		return list;
	}
}
