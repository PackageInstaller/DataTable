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

	public TearlessGateCompleteEventNetTask(Grid2D _1, int _1, int _1)
	{
		m_pos = _1;
		m_eventId = _1;
		m_intParam = _1;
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

	private void OnTearlessGateCompleteEventAck(int _1, Grid2D _1, int _1, List<TearlessGateResultInfo> _1)
	{
		Result = _1;
		m_eventId = _1;
		m_resultInfos = _1;
		OnTransactionComplete();
	}
}
