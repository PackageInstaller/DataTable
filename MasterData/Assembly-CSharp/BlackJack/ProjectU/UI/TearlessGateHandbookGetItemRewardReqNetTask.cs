using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class TearlessGateHandbookGetItemRewardReqNetTask : PeakArenaNetTaskBase<TearlessGateHandbookGetItemRewardReqNetTask>
{
	public int itemId { get; private set; }

	public List<BagItem> rewards { get; private set; }

	public TearlessGateHandbookGetItemRewardReqNetTask(int _1)
	{
		itemId = _1;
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

	private void OnReqItemRewardAck(int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		rewards = _1;
		OnTransactionComplete();
	}
}
