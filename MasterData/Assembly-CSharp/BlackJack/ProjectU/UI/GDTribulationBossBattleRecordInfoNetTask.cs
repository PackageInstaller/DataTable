using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class GDTribulationBossBattleRecordInfoNetTask : NetWorkTaskBase<GDTribulationBossBattleRecordInfoNetTask>
{
	private int m_entryId;

	private List<string> m_userIds;

	private int m_challengeLevelId;

	public List<GDTribulationBossBattleCompletedInfo> CompletRecords { get; private set; }

	public GDTribulationBossBattleRecordInfoNetTask(int _1, List<string> _1, int _1 = 0)
	{
		m_entryId = _1;
		m_userIds = _1;
		m_challengeLevelId = _1;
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

	private void OnGDTribulationBossBattleRecordInfoAck(int _1, List<GDTribulationBossBattleCompletedInfo> _1)
	{
		Result = _1;
		CompletRecords = _1;
		OnTransactionComplete();
	}
}
