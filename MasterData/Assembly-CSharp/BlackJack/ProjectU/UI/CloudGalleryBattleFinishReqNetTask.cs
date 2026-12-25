using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.UI;

public class CloudGalleryBattleFinishReqNetTask : NetWorkTaskBase<CloudGalleryBattleFinishReqNetTask>
{
	public int m_levelId;

	public BattleRecord m_battleRecord;

	public CloudGalleryBattleFinishAck m_ack;

	public CloudGalleryBattleFinishReqNetTask(int p1, BattleRecord p2)
	{
		m_levelId = p1;
		m_battleRecord = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnCloudGalleryBattleFinishAck += OnNetWorkAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnCloudGalleryBattleFinishAck -= OnNetWorkAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendCloudGalleryBattleFinishReq(m_levelId, m_battleRecord);
	}

	protected void OnNetWorkAck(int p1, int p2, CloudGalleryBattleFinishAck p3)
	{
		Result = p1;
		m_ack = p3;
		OnTransactionComplete();
	}
}
