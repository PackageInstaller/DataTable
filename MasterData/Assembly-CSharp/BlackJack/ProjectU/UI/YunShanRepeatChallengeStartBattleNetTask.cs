using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class YunShanRepeatChallengeStartBattleNetTask : NetWorkTaskBase
{
	private int m_levelId;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public YunShanRepeatChallengeStartBattleNetTask(int _1)
	{
		m_levelId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendYunShanRepeatBattleStartReq(m_levelId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnYunShanRepeatBattleStartAck += OnBattleStartAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnYunShanRepeatBattleStartAck -= OnBattleStartAck;
	}

	private void OnBattleStartAck(int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
