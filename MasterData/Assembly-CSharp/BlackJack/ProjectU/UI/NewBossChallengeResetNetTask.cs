using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeResetNetTask : NetWorkTaskBase
{
	private int m_copyId;

	public NewBossChallengeResetNetTask(int p1)
	{
		m_copyId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnBossChallengeExResetLevelInfoAck += OnBossChallengeRese;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBossChallengeExResetLevelInfoAck -= OnBossChallengeRese;
		}
	}

	protected void OnBossChallengeRese(int p1, int p2)
	{
		Result = p1;
		m_copyId = p2;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendBossChallengeExResetLevelInfoReq(m_copyId);
	}
}
