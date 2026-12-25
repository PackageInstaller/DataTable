using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class EnScrollDrawOnceNetTask : NetWorkTaskBase
{
	public List<BagItem> rewardItems { get; private set; }

	public EnScrollDrawOnceNetTask()
	{
		m_autoRetry = false;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendEnchantmentScrollSelectReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnEnchantmentScrollSelectAck += OnReceiveAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnEnchantmentScrollSelectAck -= OnReceiveAck;
	}

	private void OnReceiveAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		rewardItems = p2;
		OnTransactionComplete();
	}
}
