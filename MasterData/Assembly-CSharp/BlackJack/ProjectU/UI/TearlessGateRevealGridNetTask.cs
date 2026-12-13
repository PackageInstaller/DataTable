using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class TearlessGateRevealGridNetTask : NetWorkTaskBase
{
	private Grid2D m_pos;

	public TearlessGateRevealGridNetTask(Grid2D _1)
	{
		m_pos = _1;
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

	private void OnTearlessGateRevealGridAck(int _1, Grid2D _1, List<TearlessGateResultInfo> _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
