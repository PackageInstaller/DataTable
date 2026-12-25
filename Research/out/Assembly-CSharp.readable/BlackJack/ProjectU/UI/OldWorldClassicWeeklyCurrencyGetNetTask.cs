using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class OldWorldClassicWeeklyCurrencyGetNetTask : NetWorkTaskBase<OldWorldClassicWeeklyCurrencyGetNetTask>
{
	public List<BagItem> Reward { get; private set; }

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendOldWorldClassisWeeklyCurrencyGetReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnOldWorldClassisWeeklyCurrencyGetAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnOldWorldClassisWeeklyCurrencyGetAck -= OnAck;
	}

	private void OnAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		Reward = p2;
		OnTransactionComplete();
	}
}
