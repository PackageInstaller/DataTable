using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class TearlessGateExitHiddenLevelNetTask : NetWorkTaskBase
{
	public Grid2D m_pos;

	public TearlessGateExitHiddenLevelNetTask(Grid2D _1)
	{
		m_pos = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateExitHiddenLevelAck += OnTearlessGateEnterHiddenLevelAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateExitHiddenLevelAck -= OnTearlessGateEnterHiddenLevelAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendTearlessGateExitHiddenLevelReq(m_pos);
	}

	private void OnTearlessGateEnterHiddenLevelAck(int _1, Grid2D _1)
	{
		Result = _1;
		m_pos = _1;
		OnTransactionComplete();
	}
}
