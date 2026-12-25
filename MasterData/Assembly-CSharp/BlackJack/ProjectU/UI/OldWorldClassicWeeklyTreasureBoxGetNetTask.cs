using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class OldWorldClassicWeeklyTreasureBoxGetNetTask : NetWorkTaskBase<OldWorldClassicWeeklyTreasureBoxGetNetTask>
{
	private readonly GameFunctionType m_functionType;

	public List<BagItem> Reward { get; private set; }

	public OldWorldClassicWeeklyTreasureBoxGetNetTask(GameFunctionType p1)
	{
		m_functionType = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendOldWorldClassisWeeklyTreasureBoxGetReq(m_functionType);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnOldWorldClassisWeeklyTreasureBoxGetAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnOldWorldClassisWeeklyTreasureBoxGetAck -= OnAck;
	}

	private void OnAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		Reward = p2;
		OnTransactionComplete();
	}
}
