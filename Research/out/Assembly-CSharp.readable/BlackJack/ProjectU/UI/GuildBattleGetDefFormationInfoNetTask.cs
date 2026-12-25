using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleGetDefFormationInfoNetTask : NetWorkTaskBase
{
	private ulong m_targetGuildId;

	public GuildBattleGetDefFormationInfoNetTask(ulong p1)
	{
		m_targetGuildId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleViewDefFormationInfoAck += OnGetInfoAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleViewDefFormationInfoAck -= OnGetInfoAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendGuildBattleViewDefFormationInfoReq(m_targetGuildId);
		}
		return true;
	}

	private void OnGetInfoAck(int p1, ulong p2, GuildBattleAttackIndexInfo p3, List<GuildBattleDefFormationSimpleInfo> p4)
	{
		Result = p1;
		Stop();
	}
}
