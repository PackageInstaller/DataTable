using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class PutOnHomeSceneCustomizeObjectNetTask : NetWorkTaskBase
{
	private HomeSceneCustsomizePosType m_homePosType;

	private HomeSceneCustsomizeObjectType m_homeObjType;

	private long m_objId;

	public PutOnHomeSceneCustomizeObjectNetTask(HomeSceneCustsomizePosType p1, HomeSceneCustsomizeObjectType p2, long p3)
	{
		m_homePosType = p1;
		m_homeObjType = p2;
		m_objId = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPutOnHomeSceneCustomizeObjectAck += OnPutOnHomeSceneCustomizeObjectAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPutOnHomeSceneCustomizeObjectAck -= OnPutOnHomeSceneCustomizeObjectAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendPutOnHomeSceneCustomizeObjectReq(m_homePosType, m_homeObjType, m_objId);
	}

	private void OnPutOnHomeSceneCustomizeObjectAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
