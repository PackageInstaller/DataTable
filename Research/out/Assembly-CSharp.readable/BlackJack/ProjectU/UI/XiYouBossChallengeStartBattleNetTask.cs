using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class XiYouBossChallengeStartBattleNetTask : NetWorkTaskBase
{
	private int m_gameRecordId;

	private int m_bossId;

	public XiYouBossChallengeStartBattleNetTask(int p1, int p2)
	{
		m_gameRecordId = p1;
		m_bossId = p2;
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

	private void OnAck(int p1, int p2, int p3)
	{
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
