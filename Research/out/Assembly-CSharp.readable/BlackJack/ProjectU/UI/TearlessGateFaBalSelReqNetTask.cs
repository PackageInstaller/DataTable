using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class TearlessGateFaBalSelReqNetTask : NetWorkTaskBase
{
	public List<int> m_selIds = new List<int>();

	public TearlessGateFaBalSelReqNetTask(List<int> p1)
	{
		m_selIds = p1;
	}

	protected override bool StartNetWorking()
	{
		return true;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnTearlessGateHandbookSeriesRewardReceiveAck += OnReqSeriesRewardAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnTearlessGateHandbookSeriesRewardReceiveAck -= OnReqSeriesRewardAck;
	}

	private void OnReqSeriesRewardAck(int p1, int p2, List<BagItem> p3)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
