using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class JianghuStartBattleNetTask : NetWorkTaskBase
{
	private int m_levelId;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public JianghuStartBattleNetTask(int _1)
	{
		m_levelId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCliqueChallengeBattleStartReq(m_levelId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCliqueChallengeBattleStartAck += OnBattleStartAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCliqueChallengeBattleStartAck -= OnBattleStartAck;
	}

	private void OnBattleStartAck(int _1, int _1, bool _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
