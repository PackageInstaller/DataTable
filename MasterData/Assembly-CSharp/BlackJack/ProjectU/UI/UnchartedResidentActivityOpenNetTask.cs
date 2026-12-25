using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class UnchartedResidentActivityOpenNetTask : NetWorkTaskBase
{
	private int m_activityId;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public UnchartedResidentActivityOpenNetTask(int p1)
	{
		m_activityId = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendResidentOperationalActivityOpenReq(m_activityId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnResidentActivityOpenAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnResidentActivityOpenAck -= OnAck;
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
