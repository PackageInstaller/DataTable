using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class StoreSweepNetTask : NetWorkTaskBase
{
	private int m_storeId;

	public List<BagItem> Rewards { get; private set; }

	public StoreSweepNetTask(int p1)
	{
		m_storeId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnSweepAck += OnSweepAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		GameStaticVar.playerContext.EventOnSweepAck -= OnSweepAck;
		base.UnregisterNetworkEvent();
	}

	protected override bool StartNetWorking()
	{
		return GameStaticVar.playerContext.SendStoreSweepReq(m_storeId);
	}

	private void OnSweepAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		Rewards = p2;
		OnTransactionComplete();
	}
}
