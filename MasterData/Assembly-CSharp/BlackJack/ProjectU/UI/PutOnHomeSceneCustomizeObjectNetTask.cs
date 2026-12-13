using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class PutOnHomeSceneCustomizeObjectNetTask : NetWorkTaskBase
{
	private HomeSceneCustsomizePosType m_homePosType;

	private HomeSceneCustsomizeObjectType m_homeObjType;

	private long m_objId;

	public PutOnHomeSceneCustomizeObjectNetTask(HomeSceneCustsomizePosType _1, HomeSceneCustsomizeObjectType _1, long _1)
	{
		m_homePosType = _1;
		m_homeObjType = _1;
		m_objId = _1;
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

	private void OnPutOnHomeSceneCustomizeObjectAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
