using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class EightDiagramStartBattleNetTask : NetWorkTaskBase
{
	public int m_levelId;

	public bool m_isHard;

	public EightDiagramStartBattleNetTask(int p1, bool p2)
	{
		m_levelId = p1;
		m_isHard = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnEightDiagramBattleStartAck += OnEightDiagramBattleStartAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnEightDiagramBattleStartAck -= OnEightDiagramBattleStartAck;
		}
	}

	protected void OnEightDiagramBattleStartAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendEightDiagramBattleStartReq(m_levelId, m_isHard);
	}
}
