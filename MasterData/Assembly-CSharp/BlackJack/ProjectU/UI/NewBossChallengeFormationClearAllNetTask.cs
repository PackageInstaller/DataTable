using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeFormationClearAllNetTask : NetWorkTaskBase
{
	private int m_entryId;

	public NewBossChallengeFormationClearAllNetTask(int p1)
	{
		m_entryId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnBossChallengeExFormationResetAck += OnBossChallengeExFormationResetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBossChallengeExFormationResetAck -= OnBossChallengeExFormationResetAck;
		}
	}

	protected void OnBossChallengeExFormationResetAck(int p1, int p2)
	{
		Result = p1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendBossChallengeExFormationResetReq(m_entryId);
	}
}
