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

	public TearlessGateUseFaBaoItemNetTask(int p1, Grid2D p2)
	{
		m_faBaoId = p1;
		m_pos = p2;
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

	private void OnTearlessGateUseItemAck(int p1, int p2, Grid2D p3, List<TearlessGateResultInfo> p4)
	{
		Result = p1;
		m_pos = p3;
		m_resultInfo = p4;
		OnTransactionComplete();
	}
}
