using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class XiYouBossChallengeStartBattleNetTask : NetWorkTaskBase
{
	private int m_gameRecordId;

	private int m_bossId;

	public XiYouBossChallengeStartBattleNetTask(int _1, int _1)
	{
		m_gameRecordId = _1;
		m_bossId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendXiyouBossBattleStartReq(m_gameRecordId, m_bossId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnXiYouBossBattleStartAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnXiYouBossBattleStartAck -= OnAck;
	}

	private void OnAck(int _1, int _1, int _1)
	{
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
