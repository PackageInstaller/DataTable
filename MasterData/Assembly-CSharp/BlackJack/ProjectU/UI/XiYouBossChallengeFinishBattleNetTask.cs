using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class XiYouBossChallengeFinishBattleNetTask : NetWorkTaskBase
{
	private BattleRecord m_battleRecord;

	public XiyouBossBattleResultInfo BattleResultInfo { get; private set; }

	public XiYouBossChallengeFinishBattleNetTask(BattleRecord _1)
	{
		m_battleRecord = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendXiyouBossBattleFinishReq(m_battleRecord);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnXiYouBossBattleFinishAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnXiYouBossBattleFinishAck -= OnAck;
	}

	private void OnAck(int _1, XiyouBossBattleResultInfo _1)
	{
		Result = _1;
		BattleResultInfo = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
