using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class TearlessGateHandbookGetItemRewardReqNetTask : PeakArenaNetTaskBase<TearlessGateHandbookGetItemRewardReqNetTask>
{
	public int itemId { get; private set; }

	public List<BagItem> rewards { get; private set; }

	public TearlessGateHandbookGetItemRewardReqNetTask(int p1)
	{
		itemId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendTearlessGateHandbookItemRewardReceiveReq(itemId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnTearlessGateHandbookItemRewardReceiveAck += OnReqItemRewardAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnTearlessGateHandbookItemRewardReceiveAck -= OnReqItemRewardAck;
	}

	private void OnReqItemRewardAck(int p1, int p2, List<BagItem> p3)
	{
		Result = p1;
		rewards = p3;
		OnTransactionComplete();
	}
}
