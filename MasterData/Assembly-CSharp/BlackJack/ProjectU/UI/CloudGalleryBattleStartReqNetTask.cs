using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CloudGalleryBattleStartReqNetTask : NetWorkTaskBase<CloudGalleryBattleStartReqNetTask>
{
	public int m_levelId;

	public CloudGalleryBattleStartReqNetTask(int _1)
	{
		m_levelId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnCloudGalleryBattleStartAck += OnNetWorkAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnCloudGalleryBattleStartAck -= OnNetWorkAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendCloudGalleryBattleStartReq(m_levelId);
	}

	protected void OnNetWorkAck(int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
