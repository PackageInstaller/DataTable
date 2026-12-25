using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleAttackStartNetTask : NetWorkTaskBase
{
	private ulong m_targetGuildId;

	private int m_teamId;

	private int m_attackIndex;

	public GuildBattleAttackStartNetTask(ulong p1, int p2, int p3)
	{
		m_teamId = p2;
		m_targetGuildId = p1;
		m_attackIndex = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleAttackFormationStartAck += OnGetInfoAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleAttackFormationStartAck -= OnGetInfoAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			GuildBattleEntityDynamicInfo guildBattleEntityDynamicInfo = projectUPlayerContext.GamePlayer._0024oyd().GetGuildBattleEntityDynamicInfo();
			return projectUPlayerContext.SendGuildBattleAttackFormationStartReq(m_targetGuildId, m_teamId, guildBattleEntityDynamicInfo.SeasonInfo.ConfigId, guildBattleEntityDynamicInfo.SeasonInfo.Stage, m_attackIndex);
		}
		return true;
	}

	private void OnGetInfoAck(int p1, ulong p2, int p3)
	{
		Result = p1;
		Stop();
	}
}
