using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeStartNetTask : NetWorkTaskBase
{
	private int m_levelId;

	public NewBossChallengeStartNetTask(int p1)
	{
		m_levelId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnBossChallengeExBattleStartAck += OnOldRegionBattleStartAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBossChallengeExBattleStartAck -= OnOldRegionBattleStartAck;
		}
	}

	protected void OnOldRegionBattleStartAck(int p1, int p2)
	{
		Result = p1;
		m_levelId = p2;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendBossChallengeExBattleStartReq(m_levelId);
	}
}
