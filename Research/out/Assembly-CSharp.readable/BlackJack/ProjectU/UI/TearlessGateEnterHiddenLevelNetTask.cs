using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class TearlessGateEnterHiddenLevelNetTask : NetWorkTaskBase
{
	public Grid2D m_pos;

	public List<TearlessGateResultInfo> m_resultInfos = new List<TearlessGateResultInfo>();

	public TearlessGateEnterHiddenLevelNetTask(Grid2D p1)
	{
		m_pos = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateEnterHiddenLevelAck += OnTearlessGateEnterHiddenLevelAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateEnterHiddenLevelAck -= OnTearlessGateEnterHiddenLevelAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendTearlessGateEnterHiddenLevelReq(m_pos);
	}

	private void OnTearlessGateEnterHiddenLevelAck(int p1, Grid2D p2, List<TearlessGateResultInfo> p3)
	{
		Result = p1;
		m_pos = p2;
		m_resultInfos = p3;
		OnTransactionComplete();
	}
}
