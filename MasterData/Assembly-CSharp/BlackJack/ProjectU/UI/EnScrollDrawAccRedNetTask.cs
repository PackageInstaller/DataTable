using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class EnScrollDrawAccRedNetTask : NetWorkTaskBase
{
	private int mIdx;

	public List<BagItem> rewardItems { get; private set; }

	public EnScrollDrawAccRedNetTask(int _1)
	{
		mIdx = _1;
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

	private void OnReceiveAck(int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		rewardItems = _1;
		OnTransactionComplete();
	}
}
