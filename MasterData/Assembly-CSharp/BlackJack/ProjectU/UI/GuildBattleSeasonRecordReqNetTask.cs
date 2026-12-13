using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleSeasonRecordReqNetTask : NetWorkTaskBase
{
	public List<GuildBattleSeasonRecord> m_rankRecords;

	public GuildBattleSeasonRecordReqNetTask()
		: base(10f, true, false)
	{
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGuildBattleGetSeasonRecordReq();
		}
		return flag;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleGetSeasonRecordAck += OnGuildBattleGetSeasonRecordAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleGetSeasonRecordAck -= OnGuildBattleGetSeasonRecordAck;
		}
	}

	private void OnGuildBattleGetSeasonRecordAck(int _1, List<GuildBattleSeasonRecord> _1)
	{
		Result = _1;
		m_rankRecords = _1;
		OnTransactionComplete();
	}
}
