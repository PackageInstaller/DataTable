using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class UnrealSeaAnniversaryNewFinishNetTask : NetWorkTaskBase<UnrealSeaAnniversaryNewFinishNetTask>
{
	private int m_activityId;

	private int m_newsId;

	public UnrealSeaAnniversaryNewFinishNetTask(int p1, int p2)
	{
		m_autoRetry = false;
		m_activityId = p1;
		m_newsId = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnUnrealSeaAnniversaryNewFinishAck += OnUnrealSeaAnniversaryNewFinishAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnUnrealSeaAnniversaryNewFinishAck -= OnUnrealSeaAnniversaryNewFinishAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendUnrealSeaAnniversaryNewFinishReq(m_activityId, m_newsId);
	}

	private void OnUnrealSeaAnniversaryNewFinishAck(int p1, int p2)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
