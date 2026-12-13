using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class EightDiagramStartBattleNetTask : NetWorkTaskBase
{
	public int m_levelId;

	public bool m_isHard;

	public EightDiagramStartBattleNetTask(int _1, bool _1)
	{
		m_levelId = _1;
		m_isHard = _1;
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

	protected void OnEightDiagramBattleStartAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendEightDiagramBattleStartReq(m_levelId, m_isHard);
	}
}
