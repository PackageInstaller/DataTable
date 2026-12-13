using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class TearlessGateEnterHiddenLevelNetTask : NetWorkTaskBase
{
	public Grid2D m_pos;

	public List<TearlessGateResultInfo> m_resultInfos = new List<TearlessGateResultInfo>();

	public TearlessGateEnterHiddenLevelNetTask(Grid2D _1)
	{
		m_pos = _1;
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

	private void OnTearlessGateEnterHiddenLevelAck(int _1, Grid2D _1, List<TearlessGateResultInfo> _1)
	{
		Result = _1;
		m_pos = _1;
		m_resultInfos = _1;
		OnTransactionComplete();
	}
}
