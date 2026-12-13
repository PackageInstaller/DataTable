using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class UnrealSeaAnniversaryActionFinishNetTask : NetWorkTaskBase<UnrealSeaAnniversaryActionFinishNetTask>
{
	private int m_activityId;

	private int m_actionId;

	public UnrealSeaAnniversaryActionFinishNetTask(int _1, int _1)
	{
		m_autoRetry = false;
		m_activityId = _1;
		m_actionId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnUnrealSeaAnniversaryActionFinishAck += OnUnrealSeaAnniversaryActionFinishAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnUnrealSeaAnniversaryActionFinishAck -= OnUnrealSeaAnniversaryActionFinishAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendUnrealSeaAnniversaryActionFinishReq(m_activityId, m_actionId);
	}

	private void OnUnrealSeaAnniversaryActionFinishAck(int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
