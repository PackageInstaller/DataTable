using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class TearlessGateHandbookGetSeriesRewardReqNetTask : PeakArenaNetTaskBase<TearlessGateHandbookGetSeriesRewardReqNetTask>
{
	public int seriesId { get; private set; }

	public List<BagItem> reward { get; private set; }

	public TearlessGateHandbookGetSeriesRewardReqNetTask(int p1)
	{
		seriesId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendTearlessGateHandbookSeriesRewardReceiveReq(seriesId);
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
		reward = p3;
		OnTransactionComplete();
	}
}
