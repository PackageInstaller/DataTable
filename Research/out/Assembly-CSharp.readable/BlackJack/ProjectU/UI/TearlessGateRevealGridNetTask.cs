using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class TearlessGateRevealGridNetTask : NetWorkTaskBase
{
	private Grid2D m_pos;

	public TearlessGateRevealGridNetTask(Grid2D p1)
	{
		m_pos = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateRevealGridAck += OnTearlessGateRevealGridAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateRevealGridAck -= OnTearlessGateRevealGridAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendTearlessGateRevealGridReq(m_pos);
	}

	private void OnTearlessGateRevealGridAck(int p1, Grid2D p2, List<TearlessGateResultInfo> p3)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
