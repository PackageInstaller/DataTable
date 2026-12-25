using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.UI;

public class PrizePoolManager
{
	public readonly LinkedList<PrizePoolInfo> LinkedPoolInfos;

	private BagItem m_emptyCostItem;

	private ItemInfo m_costItemInfo;

	private LinkedListNode<PrizePoolInfo> m_currentNode;

	private IReadOnlyPinBallSlotMachine m_pinBallSlotMachine;

	private readonly Dictionary<int, PrizePoolInfo> m_poolInfoMapping;

	public int PinballSlotMachineId { get; private set; }

	public bool HasValidPool
	{
		get
		{
			if (m_pinBallSlotMachine != null)
			{
				return LinkedPoolInfos.Find((PrizePoolInfo p1) => m_pinBallSlotMachine.IsPrizePoolUnlocked(p1.PoolId)) != null;
			}
			return false;
		}
	}

	public BagItem CostItem
	{
		get
		{
			BagItem bagItem = GameStaticVar.gamePlayer._0024liD<BagItem>(m_costItemInfo.ItemType, m_costItemInfo.ItemId);
			if (bagItem == null)
			{
				return m_emptyCostItem;
			}
			return bagItem;
		}
	}

	public PrizePoolInfo CurrentPoolInfo => m_currentNode.Value;

	public int RemainPrizeAmount => CurrentPoolInfo.RemainPrizeAmount;

	public int MaxDrawTimesOnce => ConfigDataLoader.Instance.GetConfigDataPinballSlotMachineInfo(PinballSlotMachineId).SignalRaffleMaxCout;

	public PrizePoolManager(int p1)
	{
		PinballSlotMachineId = p1;
		m_poolInfoMapping = new Dictionary<int, PrizePoolInfo>();
		ConfigDataPinballSlotMachineInfo configDataPinballSlotMachineInfo = ConfigDataLoader.Instance.GetConfigDataPinballSlotMachineInfo(p1);
		m_costItemInfo = configDataPinballSlotMachineInfo.Materials.get_Item(0);
		m_emptyCostItem = new BagItem(m_costItemInfo.ItemType, m_costItemInfo.ItemId, 0);
		IReadOnlyRaffle readOnlyRaffle = GameStaticVar.gamePlayer.GetReadOnlyRaffle();
		m_pinBallSlotMachine = readOnlyRaffle.GetReadOnlyPinBallSlotMachineById(p1);
		if (m_pinBallSlotMachine == null)
		{
			return;
		}
		LinkedPoolInfos = new LinkedList<PrizePoolInfo>();
		IEnumerable<int> allPrizePoolConfIdsByPinBallConfId = ConfigDataLoader.Instance.GetAllPrizePoolConfIdsByPinBallConfId(p1);
		for (int i = 0; i < allPrizePoolConfIdsByPinBallConfId.Count(); i++)
		{
			int num = allPrizePoolConfIdsByPinBallConfId.ElementAt(i);
			PrizePoolInfo prizePoolInfo = new PrizePoolInfo(m_pinBallSlotMachine.GetReadyOnlyPinBallPrizePoolById(num), m_pinBallSlotMachine);
			m_poolInfoMapping.Add(num, prizePoolInfo);
			LinkedListNode<PrizePoolInfo> selfNode = LinkedPoolInfos.AddLast(prizePoolInfo);
			prizePoolInfo.SetSelfNode(selfNode);
			if (m_pinBallSlotMachine.IsPrizePoolUnlocked(num))
			{
				UpdateRemainAmount(num);
			}
		}
		m_currentNode = LinkedPoolInfos.First;
		while (m_currentNode.Value.RemainPrizeAmount <= 0 && m_currentNode.Next != null)
		{
			m_currentNode = m_currentNode.Next;
		}
	}

	public void UpdateRemainAmount(int p1)
	{
		if (!m_poolInfoMapping.TryGetValue(p1, out var value))
		{
			Debug.LogWarning("Invalid poolId: ", p1);
			return;
		}
		IReadyOnlyPinBallPrizePool readyOnlyPinBallPrizePoolById = m_pinBallSlotMachine.GetReadyOnlyPinBallPrizePoolById(p1);
		IDictionary<int, int> alreadyGetPrizeIdAndCountByPrizeType = readyOnlyPinBallPrizePoolById.GetAlreadyGetPrizeIdAndCountByPrizeType(PinBallMachinePrizeType.Normal);
		IDictionary<int, int> alreadyGetPrizeIdAndCountByPrizeType2 = readyOnlyPinBallPrizePoolById.GetAlreadyGetPrizeIdAndCountByPrizeType(PinBallMachinePrizeType.Grand);
		foreach (CatBoxRewardItem rewardItem in value.RewardItems)
		{
			if (alreadyGetPrizeIdAndCountByPrizeType.ContainsKey(rewardItem.PrizeInfoId))
			{
				rewardItem.UpdateAlreadyGetAmount(alreadyGetPrizeIdAndCountByPrizeType.get_Item(rewardItem.PrizeInfoId));
			}
			else if (alreadyGetPrizeIdAndCountByPrizeType2.ContainsKey(rewardItem.PrizeInfoId))
			{
				rewardItem.UpdateAlreadyGetAmount(alreadyGetPrizeIdAndCountByPrizeType2.get_Item(rewardItem.PrizeInfoId));
			}
		}
	}

	public bool ChangeCurrentPrizePool(int p1)
	{
		for (LinkedListNode<PrizePoolInfo> linkedListNode = LinkedPoolInfos.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			if (linkedListNode.Value.PoolId == p1)
			{
				m_currentNode = linkedListNode;
				return true;
			}
		}
		return false;
	}

	public PrizePoolInfo GetNavigatePoolInfo(int p1, NavigateType p2)
	{
		if (m_poolInfoMapping.TryGetValue(p1, out var value))
		{
			return GetNavigatePoolInfo(value, p2);
		}
		return null;
	}

	public PrizePoolInfo GetNavigatePoolInfo(PrizePoolInfo p1, NavigateType p2)
	{
		return p2 switch
		{
			NavigateType.Prev => p1.Prev, 
			NavigateType.Next => p1.Next, 
			NavigateType.Curr => p1, 
			_ => null, 
		};
	}
}
