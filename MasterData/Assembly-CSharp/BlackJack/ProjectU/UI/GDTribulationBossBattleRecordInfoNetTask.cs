using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class GDTribulationBossBattleRecordInfoNetTask : NetWorkTaskBase<GDTribulationBossBattleRecordInfoNetTask>
{
	private int m_entryId;

	private List<string> m_userIds;

	private int m_challengeLevelId;

	public List<GDTribulationBossBattleCompletedInfo> CompletRecords { get; private set; }

	public GDTribulationBossBattleRecordInfoNetTask(int p1, List<string> p2, int p3 = 0)
	{
		m_entryId = p1;
		m_userIds = p2;
		m_challengeLevelId = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnGDTribulationBossBattleRecordInfoAck += OnGDTribulationBossBattleRecordInfoAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnGDTribulationBossBattleRecordInfoAck -= OnGDTribulationBossBattleRecordInfoAck;
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		return GameStaticVar.playerContext.SendGDTribulationBossBattleRecordInfoReq(m_entryId, m_userIds, m_challengeLevelId) & flag;
	}

	private void OnGDTribulationBossBattleRecordInfoAck(int p1, List<GDTribulationBossBattleCompletedInfo> p2)
	{
		Result = p1;
		CompletRecords = p2;
		OnTransactionComplete();
	}
}
