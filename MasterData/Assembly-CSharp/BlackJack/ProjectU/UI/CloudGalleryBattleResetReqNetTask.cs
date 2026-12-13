using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CloudGalleryBattleResetReqNetTask : NetWorkTaskBase<CloudGalleryBattleResetReqNetTask>
{
	public int m_entryId;

	public CloudGalleryBattleResetReqNetTask(int _1)
	{
		m_entryId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnCloudGalleryBattleResetAck += OnNetWorkAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnCloudGalleryBattleResetAck -= OnNetWorkAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendCloudGalleryBattleResetReq(m_entryId);
	}

	protected void OnNetWorkAck(int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
