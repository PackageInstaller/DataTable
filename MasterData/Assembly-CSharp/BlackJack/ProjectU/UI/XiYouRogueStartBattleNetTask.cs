using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueStartBattleNetTask : NetWorkTaskBase
{
	private int m_wayPointId;

	public XiYouRogueStartBattleNetTask(int p1)
	{
		m_wayPointId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendXiyouWayPointBattleStartReq(m_wayPointId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnXiYouWayPointBattleStartAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnXiYouWayPointBattleStartAck -= OnAck;
	}

	private void OnAck(int p1, int p2)
	{
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
