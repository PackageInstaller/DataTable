using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class PutOffHomeSceneCustomizeObjectNetTask : NetWorkTaskBase
{
	private HomeSceneCustsomizePosType m_homePosType;

	public PutOffHomeSceneCustomizeObjectNetTask(HomeSceneCustsomizePosType _1)
	{
		m_homePosType = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPutOffHomeSceneCustomizeObjectAck += OnPutOffHomeSceneCustomizeObjectAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPutOffHomeSceneCustomizeObjectAck -= OnPutOffHomeSceneCustomizeObjectAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendPutOffHomeSceneCustomizeObjectReq(m_homePosType);
	}

	private void OnPutOffHomeSceneCustomizeObjectAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
