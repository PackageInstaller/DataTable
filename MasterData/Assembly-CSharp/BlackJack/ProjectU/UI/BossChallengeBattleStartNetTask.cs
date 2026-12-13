using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BossChallengeBattleStartNetTask : NetWorkTaskBase
{
	private int m_levelId;

	public BossChallengeBattleStartNetTask(int _1)
	{
		m_levelId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnBossChallengeBattleStartAck += OnBossChallengeBattleStartAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBossChallengeBattleStartAck -= OnBossChallengeBattleStartAck;
		}
	}

	protected void OnBossChallengeBattleStartAck(int _1, int _1)
	{
		Result = _1;
		m_levelId = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendBossChallengeBattleStartReq(m_levelId);
	}
}
