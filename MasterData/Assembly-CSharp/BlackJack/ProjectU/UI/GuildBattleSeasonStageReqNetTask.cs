using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleSeasonStageReqNetTask : NetWorkTaskBase
{
	public List<GuildBattleStageRecordInfo> m_stageRecords;

	public GuildBattleSeasonStageReqNetTask()
		: base(10f, true, false)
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

	private void OnGuildBattleGetStageRecordAck(int _1, List<GuildBattleStageRecordInfo> _1)
	{
		Result = _1;
		m_stageRecords = _1;
		OnTransactionComplete();
	}
}
