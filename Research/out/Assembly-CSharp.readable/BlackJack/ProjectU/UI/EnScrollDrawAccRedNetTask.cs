using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class EnScrollDrawAccRedNetTask : NetWorkTaskBase
{
	private int mIdx;

	public List<BagItem> rewardItems { get; private set; }

	public EnScrollDrawAccRedNetTask(int p1)
	{
		mIdx = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendEnchantmentScrollSelectReceiveRewardReq(mIdx);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnEnchantmentScrollSelectReceiveRewardAck += OnReceiveAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnEnchantmentScrollSelectReceiveRewardAck -= OnReceiveAck;
	}

	private void OnReceiveAck(int p1, int p2, List<BagItem> p3)
	{
		Result = p1;
		rewardItems = p3;
		OnTransactionComplete();
	}
}
