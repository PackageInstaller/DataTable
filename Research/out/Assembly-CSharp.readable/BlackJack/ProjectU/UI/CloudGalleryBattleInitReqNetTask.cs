using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CloudGalleryBattleInitReqNetTask : NetWorkTaskBase<CloudGalleryBattleInitReqNetTask>
{
	public int m_difficultyId;

	public CloudGalleryBattleInitReqNetTask(int p1)
	{
		m_difficultyId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnCloudGalleryBattleInitAck += OnNetWorkAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnCloudGalleryBattleInitAck -= OnNetWorkAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendCloudGalleryBattleInitReq(m_difficultyId);
	}

	protected void OnNetWorkAck(int p1, int p2)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
