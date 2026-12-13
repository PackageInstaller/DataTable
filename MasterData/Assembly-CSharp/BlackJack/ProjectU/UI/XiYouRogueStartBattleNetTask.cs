using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueStartBattleNetTask : NetWorkTaskBase
{
	private int m_wayPointId;

	public XiYouRogueStartBattleNetTask(int _1)
	{
		m_wayPointId = _1;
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

	private void OnAck(int _1, int _1)
	{
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
