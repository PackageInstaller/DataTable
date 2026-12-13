using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BattlePracticeAcceptNetTask : NetWorkTaskBase
{
	private string m_targetUserId;

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnArenaBattleAcceptAck += OnBattlePracticeAcceptAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnArenaBattleAcceptAck -= OnBattlePracticeAcceptAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendArenaBattleAcceptReq();
	}

	protected void OnBattlePracticeAcceptAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
