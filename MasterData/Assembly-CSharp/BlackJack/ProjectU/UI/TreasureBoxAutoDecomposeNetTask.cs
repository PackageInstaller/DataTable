using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class TreasureBoxAutoDecomposeNetTask : NetWorkTaskBase<TreasureBoxAutoDecomposeNetTask>
{
	public List<BagItem> RewardItems { get; private set; }

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendItemTreasureBoxAutoDecomposeReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnTreasureBoxAutoDecomposeAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnTreasureBoxAutoDecomposeAck -= OnAck;
	}

	private void OnAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		RewardItems = p2;
		OnTransactionComplete();
	}
}
