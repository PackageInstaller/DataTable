using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class HomeTravelCancelNetTask : NetWorkTaskBase
{
	private int m_cityId;

	public HomeTravelHistoryInfo RespHistoryInfo { get; private set; }

	public HomeTravelCancelNetTask(int p1)
	{
		m_cityId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnHomeTravelCancelAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHomeTravelCancelAck -= OnAck;
		}
	}

	protected void OnAck(int p1, HomeTravelHistoryInfo p2)
	{
		Result = p1;
		RespHistoryInfo = p2;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendHomeTravelCancelReq(m_cityId);
	}
}
