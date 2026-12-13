using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SouShenBossChallengeStartBattleNetTask : NetWorkTaskBase
{
	private int m_levelId;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public SouShenBossChallengeStartBattleNetTask(int _1)
	{
		m_levelId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSouShenBattleStartReq(_1: true, 1, m_levelId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSouShenBattleStartAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSouShenBattleStartAck -= OnAck;
	}

	private void OnAck(int _1, bool _1, int _1, int _1)
	{
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
