using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class TearlessGateCompleteEventNetTask : NetWorkTaskBase
{
	public Grid2D m_pos;

	public int m_eventId;

	public int m_intParam;

	public List<TearlessGateResultInfo> m_resultInfos;

	public TearlessGateCompleteEventNetTask(Grid2D p1, int p2, int p3)
	{
		m_pos = p1;
		m_eventId = p2;
		m_intParam = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateCompleteEventAck += OnTearlessGateCompleteEventAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateCompleteEventAck -= OnTearlessGateCompleteEventAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendTearlessGateCompleteEventReq(m_pos, m_eventId, m_intParam);
	}

	private void OnTearlessGateCompleteEventAck(int p1, Grid2D p2, int p3, List<TearlessGateResultInfo> p4)
	{
		Result = p1;
		m_eventId = p3;
		m_resultInfos = p4;
		OnTransactionComplete();
	}
}
