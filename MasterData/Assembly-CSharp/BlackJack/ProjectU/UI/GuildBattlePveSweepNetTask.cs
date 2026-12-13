using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattlePveSweepNetTask : NetWorkTaskBase
{
	private GuildBattlePVEFinishInterfaceInfo m_interfaceInfo;

	public List<BagItem> CompletedRewardList;

	private int m_teamIndex;

	private int m_libraryId;

	public GuildBattlePveSweepNetTask(int _1, int _1)
	{
		m_libraryId = _1;
		m_teamIndex = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattlePveSweepAck += OnRestAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattlePveSweepAck -= OnRestAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			GuildBattleEntityDynamicInfo guildBattleEntityDynamicInfo = projectUPlayerContext.GamePlayer._0024mxd().GetGuildBattleEntityDynamicInfo();
			return projectUPlayerContext.SendGuildBattlePveSweepReq(m_libraryId, m_teamIndex, guildBattleEntityDynamicInfo.SeasonInfo.ConfigId, guildBattleEntityDynamicInfo.SeasonInfo.Stage);
		}
		return true;
	}

	private void OnRestAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		CompletedRewardList = _1;
		Stop();
	}
}
