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

	public GuildBattlePveSweepNetTask(int p1, int p2)
	{
		m_libraryId = p1;
		m_teamIndex = p2;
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
			GuildBattleEntityDynamicInfo guildBattleEntityDynamicInfo = projectUPlayerContext.GamePlayer._0024oyd().GetGuildBattleEntityDynamicInfo();
			return projectUPlayerContext.SendGuildBattlePveSweepReq(m_libraryId, m_teamIndex, guildBattleEntityDynamicInfo.SeasonInfo.ConfigId, guildBattleEntityDynamicInfo.SeasonInfo.Stage);
		}
		return true;
	}

	private void OnRestAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		CompletedRewardList = p2;
		Stop();
	}
}
