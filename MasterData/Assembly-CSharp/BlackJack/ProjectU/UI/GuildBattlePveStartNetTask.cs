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

	public GuildBattlePveStartNetTask(int _1, int _1)
	{
		m_libraryId = _1;
		m_teamIndex = _1;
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
			GuildBattleEntityDynamicInfo guildBattleEntityDynamicInfo = projectUPlayerContext.GamePlayer._0024mxd().GetGuildBattleEntityDynamicInfo();
			return projectUPlayerContext.SendGuildBattlePveStartReq(m_libraryId, m_teamIndex, guildBattleEntityDynamicInfo.SeasonInfo.ConfigId, guildBattleEntityDynamicInfo.SeasonInfo.Stage);
		}
		return true;
	}

	private void OnRestAck(int _1, int _1, GuildBattlePVEBattleInfo _1)
	{
		Result = _1;
		m_teamIndex = _1;
		m_battleInfo = _1;
		Stop();
	}
}
