using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.UI;

public class PrizePoolInfo
{
	public readonly IReadyOnlyPinBallPrizePool PinBallPrizePool;

	public readonly IEnumerable<CatBoxRewardItem> RewardItems;

	private IReadOnlyPinBallSlotMachine m_pinBallSlotMachine;

	private Dictionary<int, CatBoxRewardItem> m_rewardDict;

	private List<PrizeHistoryInfo> m_recordList = new List<PrizeHistoryInfo>();

	public int PoolId => PinBallPrizePool.GetId();

	public ConfigDataPrizePoolInfo ConfigDataPrizePoolInfo => ConfigDataLoader.Instance.GetConfigDataPrizePoolInfo(PinBallPrizePool.GetId());

	public PrizePoolInfo Next
	{
		get
		{
			if (Node.Next == null)
			{
				return null;
			}
			return Node.Next.Value;
		}
	}

	public PrizePoolInfo Prev
	{
		get
		{
			if (Node.Previous == null)
			{
				return null;
			}
			return Node.Previous.Value;
		}
	}

	public bool NextPoolUnlock
	{
		get
		{
			if (Next != null)
			{
				return PinBallPrizePool.CanUnlockNextPrizePool();
			}
			return false;
		}
	}

	public LinkedListNode<PrizePoolInfo> Node { get; private set; }

	public bool IsOpened
	{
		get
		{
			if (m_pinBallSlotMachine == null)
			{
				return false;
			}
			int affiliatedActivityId = m_pinBallSlotMachine.GetAffiliatedActivityId();
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VYD(affiliatedActivityId);
			if (iLBOperationalActivityBase == null)
			{
				return false;
			}
			DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
			return m_pinBallSlotMachine.IsPrizePoolOpen(currServerTime, iLBOperationalActivityBase._0024RIe(), PoolId);
		}
	}

	public bool IsUnlocked
	{
		get
		{
			if (m_pinBallSlotMachine != null)
			{
				return m_pinBallSlotMachine.IsPrizePoolUnlocked(PoolId);
			}
			return false;
		}
	}

	public IEnumerable<CatBoxRewardItem> BigRewardItems => RewardItems.Where((CatBoxRewardItem catBoxRewardItem) => catBoxRewardItem.IsGrandPrize || catBoxRewardItem.IsSecondPrize);

	public IEnumerable<PrizeHistoryInfo> PoolRewardRecords
	{
		get
		{
			IEnumerable<PrizeRecord> prizeRecords = PinBallPrizePool.GetPrizeRecords();
			for (int i = m_recordList.Count; i < prizeRecords.Count(); i++)
			{
				PrizeRecord prizeRecord = prizeRecords.ElementAt(i);
				m_recordList.Add(new PrizeHistoryInfo
				{
					PrizeInfoId = prizeRecord.Id,
					RewardId = m_rewardDict.get_Item(prizeRecord.Id).RewardBagItem.m_itemId,
					RewardType = m_rewardDict.get_Item(prizeRecord.Id).RewardBagItem.m_type,
					RewardTime = prizeRecord.GetTime.Ticks,
					RewardCount = m_rewardDict.get_Item(prizeRecord.Id).RewardBagItem.m_count
				});
			}
			return m_recordList;
		}
	}

	public int RemainPrizeAmount
	{
		get
		{
			if (PinBallPrizePool == null)
			{
				return 0;
			}
			return PinBallPrizePool.GetAllLeftPrizeIds().Count();
		}
	}

	public int RemainLittlePrizeAmount
	{
		get
		{
			if (PinBallPrizePool == null)
			{
				return 0;
			}
			return PinBallPrizePool.GetAllLeftPrizeIds().Count((int key) => m_rewardDict.ContainsKey(key) && !m_rewardDict.get_Item(key).IsGrandPrize && !m_rewardDict.get_Item(key).IsSecondPrize);
		}
	}

	public PrizePoolInfo(IReadyOnlyPinBallPrizePool _1, IReadOnlyPinBallSlotMachine _1)
	{
		PinBallPrizePool = _1;
		m_pinBallSlotMachine = _1;
		m_rewardDict = new Dictionary<int, CatBoxRewardItem>();
		IEnumerable<int> allPrizesConfIdByPrizePoolConfId = ConfigDataLoader.Instance.GetAllPrizesConfIdByPrizePoolConfId(_1.GetId());
		List<CatBoxRewardItem> list = new List<CatBoxRewardItem>();
		foreach (int item in allPrizesConfIdByPrizePoolConfId)
		{
			CatBoxRewardItem catBoxRewardItem = new CatBoxRewardItem(item);
			list.Add(catBoxRewardItem);
			m_rewardDict.Add(item, catBoxRewardItem);
		}
		RewardItems = list;
	}

	public void SetSelfNode(LinkedListNode<PrizePoolInfo> _1)
	{
		Node = _1;
	}

	public List<BagItem> GetSplitItemsByDrawHistory(int _1)
	{
		List<BagItem> list = new List<BagItem>();
		if (PoolRewardRecords.Count() - _1 < 0)
		{
			Debug.LogError("PoolRewardRecords.Count() - drawCount < 0");
			return list;
		}
		foreach (PrizeHistoryInfo item in PoolRewardRecords.Skip(PoolRewardRecords.Count() - _1))
		{
			if (m_rewardDict.TryGetValue(item.PrizeInfoId, out var value))
			{
				list.Add(value.RewardBagItem);
			}
		}
		return list;
	}
}
