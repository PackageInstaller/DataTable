using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueSelectWayPointNetTask : NetWorkTaskBase
{
	private int m_index;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public XiYouRogueSelectWayPointNetTask(int p1)
	{
		m_index = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendXiyouSelectWayPointReq(m_index);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnXiyouSelectWayPointAck += OnNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnXiyouSelectWayPointAck -= OnNetAck;
	}

	private void OnNetAck(int p1, XiyouWayPointInfo p2)
	{
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
