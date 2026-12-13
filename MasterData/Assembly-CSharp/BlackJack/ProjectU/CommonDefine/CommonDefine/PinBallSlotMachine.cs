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

	public PinBallSlotMachine(int _1, int _1, IEnumerable<PinBallPrizePool> _1)
	{
		MachineId = _1;
		PinBallPrizePools = new List<PinBallPrizePool>(_1);
		AffiliatedActivityId = _1;
		ConfInfo = ConfigDataLoader.Instance.GetConfigDataPinballSlotMachineInfo(MachineId);
	}

	public PinBallSlotMachine(int _1, int _1)
	{
		MachineId = _1;
		AffiliatedActivityId = _1;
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

	public int GetPrizePoolLeftPrizeCount(int _1)
	{
		return PinBallPrizePools.Find((PinBallPrizePool pinBallPrizePool) => pinBallPrizePool.Id == _1)?.GetAllLeftPrizeIds().Count() ?? (-1);
	}

	public IEnumerable<int> GetPrizePoolLeftPrizeIds(int _1)
	{
		PinBallPrizePool pinBallPrizePool = PinBallPrizePools.Find((PinBallPrizePool pinBallPrizePool2) => pinBallPrizePool2.Id == _1);
		if (pinBallPrizePool == null)
		{
			return Enumerable.Empty<int>();
		}
		return pinBallPrizePool.GetLeftGrandPrizeIds().Concat(pinBallPrizePool.GetLeftNormalPrizeIds());
	}

	public bool CanDrawPinBallWithCountInPrizePool(int _1, int _1)
	{
		return GetPrizePoolLeftPrizeCount(_1) >= _1;
	}

	public IReadyOnlyPinBallPrizePool GetReadyOnlyPinBallPrizePoolById(int _1)
	{
		return PinBallPrizePools.Find((PinBallPrizePool pinBallPrizePool) => pinBallPrizePool.Id == _1);
	}

	public bool IsPrizePoolOpen(DateTime _1, DateTime _1, int _1)
	{
		PinBallPrizePool pinBallPrizePool = PinBallPrizePools.Find((PinBallPrizePool pinBallPrizePool2) => pinBallPrizePool2.Id == _1);
		if (pinBallPrizePool == null)
		{
			return false;
		}
		return _1.AddSeconds(pinBallPrizePool.GetStartTimeOffset()) <= _1;
	}

	public IEnumerable<ItemInfo> GetDrawWithCountNeedMaterials(int _1)
	{
		int drawUnitCount = ConfigDataLoader.Instance.GetConfigDataPinballSlotMachineInfo(MachineId).SignalRaffleMaxCout;
		foreach (ItemInfo material in ConfInfo.Materials)
		{
			ItemInfo itemInfo = material.Copy();
			itemInfo.Count *= _1 / drawUnitCount;
			yield return itemInfo;
		}
	}

	public bool IsPrizePoolUnlocked(int _1)
	{
		return GetAllUnlockedPrizePoolIds().Contains(_1);
	}

	public IList<int> GetAllUnlockedPrizePoolIds()
	{
		int startPrizePoolId = ConfInfo.StartPrizePoolId;
		List<int> list = new List<int> { startPrizePoolId };
		foreach (int prizePoolId in ConfigDataLoader.Instance.GetAllPrizePoolConfIdsByPinBallConfId(MachineId))
		{
			if (prizePoolId != startPrizePoolId)
			{
				PinBallPrizePool pinBallPrizePool = PinBallPrizePools.Find((PinBallPrizePool pinBallPrizePool2) => pinBallPrizePool2.ConfInfo.NextPrizePoolId == prizePoolId);
				if (pinBallPrizePool != null && pinBallPrizePool.CanUnlockNextPrizePool())
				{
					list.Add(prizePoolId);
				}
			}
		}
		return list;
	}

	public void OnDrawWithCountCompleted(IDictionary<int, int> _1, IEnumerable<PrizeRecord> _1, int _1)
	{
		PinBallPrizePool pinBallPrizePool = PinBallPrizePools.Find((PinBallPrizePool pinBallPrizePool2) => pinBallPrizePool2.Id == _1);
		Dictionary<int, int> alreadyGetGrandPrizeIdAndCount = pinBallPrizePool.AlreadyGetGrandPrizeIdAndCount;
		Dictionary<int, int> alreadyGetNormalPrizeIdAndCount = pinBallPrizePool.AlreadyGetNormalPrizeIdAndCount;
		foreach (KeyValuePair<int, int> item in _1)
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
		pinBallPrizePool.PrizeRecords.AddRange(_1);
	}

	public IEnumerable<ItemInfo> DrawWithCount(int _1, Random _1, out IDictionary<int, int> _1, out IEnumerable<PrizeRecord> _1, DateTime _1, int _1)
	{
		return PinBallPrizePools.Find((PinBallPrizePool pinBallPrizePool) => pinBallPrizePool.Id == _1).DrawWithCount(_1, _1, out _1, out _1, _1);
	}
}
