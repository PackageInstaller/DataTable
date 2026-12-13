using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BossChallengeResetNetTask : NetWorkTaskBase
{
	private int m_copyId;

	public BossChallengeResetNetTask(int _1)
	{
		m_copyId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnBossChallengeResetNodeInfoAck += OnBossChallengeRese;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBossChallengeResetNodeInfoAck -= OnBossChallengeRese;
		}
	}

	protected void OnBossChallengeRese(int _1, int _1)
	{
		Result = _1;
		m_copyId = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendBossChallengeResetNodeInfoReq(m_copyId);
	}
}
