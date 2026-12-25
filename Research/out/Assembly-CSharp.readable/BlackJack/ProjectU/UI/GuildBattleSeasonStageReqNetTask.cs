using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleSeasonStageReqNetTask : NetWorkTaskBase
{
	public List<GuildBattleStageRecordInfo> m_stageRecords;

	public GuildBattleSeasonStageReqNetTask()
		: base(10f, p2: true, p3: false)
	{
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGuildBattleGetStageRecordReq();
		}
		return flag;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleGetStageRecordAck += OnGuildBattleGetStageRecordAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleGetStageRecordAck -= OnGuildBattleGetStageRecordAck;
		}
	}

	private void OnGuildBattleGetStageRecordAck(int p1, List<GuildBattleStageRecordInfo> p2)
	{
		Result = p1;
		m_stageRecords = p2;
		OnTransactionComplete();
	}
}
