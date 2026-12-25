using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueFinishBattleNetTask : NetWorkTaskBase
{
	public int m_beforeBattleHp;

	private BattleRecord m_battleRecord;

	public XiYouRogueFinishBattleNetTask(BattleRecord p1)
	{
		m_battleRecord = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendXiyouWayPointBattleFinishReq(m_battleRecord);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnXiYouWayPointBattleFinishAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnXiYouWayPointBattleFinishAck -= OnAck;
	}

	private void OnAck(int p1, int p2)
	{
		Result = p1;
		m_beforeBattleHp = p2;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
