using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class EightDiagramResetNetTask : NetWorkTaskBase
{
	public int m_levelId;

	public EightDiagramResetNetTask(int p1)
	{
		m_levelId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnEightDiagramLevelResetAck += OnEightDiagramLevelResetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnEightDiagramLevelResetAck -= OnEightDiagramLevelResetAck;
		}
	}

	protected void OnEightDiagramLevelResetAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendEightDiagramLevelResetReq(m_levelId);
	}
}
