using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.UI;

public class CloudGalleryBattleFinishReqNetTask : NetWorkTaskBase<CloudGalleryBattleFinishReqNetTask>
{
	public int m_levelId;

	public BattleRecord m_battleRecord;

	public CloudGalleryBattleFinishAck m_ack;

	public CloudGalleryBattleFinishReqNetTask(int _1, BattleRecord _1)
	{
		m_levelId = _1;
		m_battleRecord = _1;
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

	protected void OnNetWorkAck(int _1, int _1, CloudGalleryBattleFinishAck _1)
	{
		Result = _1;
		m_ack = _1;
		OnTransactionComplete();
	}
}
