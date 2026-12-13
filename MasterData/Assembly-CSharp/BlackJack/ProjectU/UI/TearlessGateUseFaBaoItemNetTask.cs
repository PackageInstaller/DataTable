using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class TearlessGateUseFaBaoItemNetTask : NetWorkTaskBase
{
	public List<TearlessGateResultInfo> m_resultInfo;

	public int m_faBaoId;

	public Grid2D m_pos;

	public TearlessGateUseFaBaoItemNetTask(int _1, Grid2D _1)
	{
		m_faBaoId = _1;
		m_pos = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateUseFaBaoItemAck += OnTearlessGateUseItemAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateUseFaBaoItemAck -= OnTearlessGateUseItemAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendTearlessGateUseFaBaoItemReq(m_faBaoId, m_pos);
	}

	private void OnTearlessGateUseItemAck(int _1, int _1, Grid2D _1, List<TearlessGateResultInfo> _1)
	{
		Result = _1;
		m_pos = _1;
		m_resultInfo = _1;
		OnTransactionComplete();
	}
}
