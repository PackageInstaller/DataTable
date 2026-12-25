using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattlePveStartNetTask : NetWorkTaskBase
{
	private int m_teamIndex;

	private int m_libraryId;

	private GuildBattlePVEBattleInfo m_battleInfo;

	public int TeamIndex => m_teamIndex;

	public int LevelId => m_battleInfo.LevelId;

	public GuildBattlePveStartNetTask(int p1, int p2)
	{
		m_libraryId = p1;
		m_teamIndex = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattlePveStartAck += OnRestAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattlePveStartAck -= OnRestAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			GuildBattleEntityDynamicInfo guildBattleEntityDynamicInfo = projectUPlayerContext.GamePlayer._0024oyd().GetGuildBattleEntityDynamicInfo();
			return projectUPlayerContext.SendGuildBattlePveStartReq(m_libraryId, m_teamIndex, guildBattleEntityDynamicInfo.SeasonInfo.ConfigId, guildBattleEntityDynamicInfo.SeasonInfo.Stage);
		}
		return true;
	}

	private void OnRestAck(int p1, int p2, GuildBattlePVEBattleInfo p3)
	{
		Result = p1;
		m_teamIndex = p2;
		m_battleInfo = p3;
		Stop();
	}
}
