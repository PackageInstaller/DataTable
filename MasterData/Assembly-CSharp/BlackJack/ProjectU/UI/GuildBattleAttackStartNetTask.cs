using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleAttackStartNetTask : NetWorkTaskBase
{
	private ulong m_targetGuildId;

	private int m_teamId;

	private int m_attackIndex;

	public GuildBattleAttackStartNetTask(ulong _1, int _1, int _1)
	{
		m_teamId = _1;
		m_targetGuildId = _1;
		m_attackIndex = _1;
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
			GuildBattleEntityDynamicInfo guildBattleEntityDynamicInfo = projectUPlayerContext.GamePlayer._0024HSd().GetGuildBattleEntityDynamicInfo();
			return projectUPlayerContext.SendGuildBattleAttackFormationStartReq(m_targetGuildId, m_teamId, guildBattleEntityDynamicInfo.SeasonInfo.ConfigId, guildBattleEntityDynamicInfo.SeasonInfo.Stage, m_attackIndex);
		}
		return true;
	}

	private void OnGetInfoAck(int _1, ulong _1, int _1)
	{
		Result = _1;
		Stop();
	}
}
