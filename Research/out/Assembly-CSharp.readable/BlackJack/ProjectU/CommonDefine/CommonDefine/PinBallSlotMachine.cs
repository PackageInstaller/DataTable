using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public sealed class PinBallSlotMachine : IReadOnlyPinBallSlotMachine, IRaffleCapabilities
{
	public List<PinBallPrizePool> PinBallPrizePools { get; set; }

	public int MachineId { get; set; }

	public int AffiliatedActivityId { get; private set; }

	private ConfigDataPinballSlotMachineInfo ConfInfo { get; }

	public PinBallSlotMachine(int p1, int p2, IEnumerable<PinBallPrizePool> p3)
	{
		MachineId = p1;
		PinBallPrizePools = new List<PinBallPrizePool>(p3);
		AffiliatedActivityId = p2;
		ConfInfo = ConfigDataLoader.Instance.GetConfigDataPinballSlotMachineInfo(MachineId);
	}

	public PinBallSlotMachine(int p1, int p2)
	{
		MachineId = p1;
		AffiliatedActivityId = p2;
		List<PinBallPrizePool> list = new List<PinBallPrizePool>();
		foreach (int item in ConfigDataLoader.Instance.GetAllPrizePoolConfIdsByPinBallConfId(MachineId))
		{
			list.Add(new PinBallPrizePool(item));
		}
		PinBallPrizePools = new List<PinBallPrizePool>(list);
		ConfInfo = ConfigDataLoader.Instance.GetConfigDataPinballSlotMachineInfo(MachineId);
	}

	public int GetMachineId()
	{
		return MachineId;
	}

	public int GetAffiliatedActivityId()
	{
		return AffiliatedActivityId;
	}

	public int GetPrizePoolLeftPrizeCount(int p1)
	{
		return PinBallPrizePools.Find((PinBallPrizePool pinBallPrizePool) => pinBallPrizePool.Id == p1)?.GetAllLeftPrizeIds().Count() ?? (-1);
	}

	public IEnumerable<int> GetPrizePoolLeftPrizeIds(int p1)
	{
		PinBallPrizePool pinBallPrizePool = PinBallPrizePools.Find((PinBallPrizePool pinBallPrizePool2) => pinBallPrizePool2.Id == p1);
		if (pinBallPrizePool == null)
		{
			return Enumerable.Empty<int>();
		}
		return pinBallPrizePool.GetLeftGrandPrizeIds().Concat(pinBallPrizePool.GetLeftNormalPrizeIds());
	}

	public bool CanDrawPinBallWithCountInPrizePool(int p1, int p2)
	{
		return GetPrizePoolLeftPrizeCount(p2) >= p1;
	}

	public IReadyOnlyPinBallPrizePool GetReadyOnlyPinBallPrizePoolById(int p1)
	{
		return PinBallPrizePools.Find((PinBallPrizePool pinBallPrizePool) => pinBallPrizePool.Id == p1);
	}

	public bool IsPrizePoolOpen(DateTime p1, DateTime p2, int p3)
	{
		PinBallPrizePool pinBallPrizePool = PinBallPrizePools.Find((PinBallPrizePool pinBallPrizePool2) => pinBallPrizePool2.Id == p3);
		if (pinBallPrizePool == null)
		{
			return false;
		}
		return p2.AddSeconds(pinBallPrizePool.GetStartTimeOffset()) <= p1;
	}

	public IEnumerable<ItemInfo> GetDrawWithCountNeedMaterials(int p1)
	{
		int drawUnitCount = ConfigDataLoader.Instance.GetConfigDataPinballSlotMachineInfo(MachineId).SignalRaffleMaxCout;
		foreach (ItemInfo material in ConfInfo.Materials)
		{
			ItemInfo itemInfo = material.Copy();
			itemInfo.Count *= p1 / drawUnitCount;
			yield return itemInfo;
		}
	}

	public bool IsPrizePoolUnlocked(int p1)
	{
		return GetAllUnlockedPrizePoolIds().Contains(p1);
	}

	public IList<int> GetAllUnlockedPrizePoolIds()
	{
		int startPrizePoolId = ConfInfo.StartPrizePoolId;
		List<int> list = new List<int> { startPrizePoolId };
		foreach (int prizePoolId in ConfigDataLoader.Instance.GetAllPrizePoolConfIdsByPinBallConfId(MachineId))
		{
			if (prizePoolId != startPrizePoolId)
			{
				PinBallPrizePool pinBallPrizePool = PinBallPrizePools.Find((PinBallPrizePool p1) => p1.ConfInfo.NextPrizePoolId == prizePoolId);
				if (pinBallPrizePool != null && pinBallPrizePool.CanUnlockNextPrizePool())
				{
					list.Add(prizePoolId);
				}
			}
		}
		return list;
	}

	public void OnDrawWithCountCompleted(IDictionary<int, int> p1, IEnumerable<PrizeRecord> p2, int p3)
	{
		PinBallPrizePool pinBallPrizePool = PinBallPrizePools.Find((PinBallPrizePool pinBallPrizePool2) => pinBallPrizePool2.Id == p3);
		Dictionary<int, int> alreadyGetGrandPrizeIdAndCount = pinBallPrizePool.AlreadyGetGrandPrizeIdAndCount;
		Dictionary<int, int> alreadyGetNormalPrizeIdAndCount = pinBallPrizePool.AlreadyGetNormalPrizeIdAndCount;
		foreach (KeyValuePair<int, int> item in p1)
		{
			int key = item.Key;
			int value = item.Value;
			if (alreadyGetGrandPrizeIdAndCount.ContainsKey(key))
			{
				alreadyGetGrandPrizeIdAndCount.get_Item(key) += value;
			}
			else if (alreadyGetNormalPrizeIdAndCount.ContainsKey(key))
			{
				alreadyGetNormalPrizeIdAndCount.get_Item(key) += value;
			}
			else if (ConfigDataLoader.Instance.GetConfigDataPrizeInfo(key).IsGrandPrize)
			{
				alreadyGetGrandPrizeIdAndCount.Add(key, value);
			}
			else
			{
				alreadyGetNormalPrizeIdAndCount.Add(key, value);
			}
		}
		pinBallPrizePool.PrizeRecords.AddRange(p2);
	}

	public IEnumerable<ItemInfo> DrawWithCount(int p1, Random p2, out IDictionary<int, int> p3, out IEnumerable<PrizeRecord> p4, DateTime p5, int p6)
	{
		return PinBallPrizePools.Find((PinBallPrizePool pinBallPrizePool) => pinBallPrizePool.Id == p6).DrawWithCount(p1, p2, out p3, out p4, p5);
	}
}
