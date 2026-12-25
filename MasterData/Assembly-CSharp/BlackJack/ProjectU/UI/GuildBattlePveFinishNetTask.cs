using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattlePveFinishNetTask : NetWorkTaskBase
{
	private GuildBattlePVEFinishInterfaceInfo m_interfaceInfo;

	private int m_teamIndex;

	private int m_libraryId;

	private BattleRecord m_battleRecord;

	public List<BagItem> CompletedRewardList
	{
		get
		{
			if (m_interfaceInfo != null)
			{
				return m_interfaceInfo.CompletedRewards;
			}
			return null;
		}
	}

	public GuildBattlePveFinishNetTask(int p1, int p2, BattleRecord p3)
	{
		m_libraryId = p1;
		m_teamIndex = p2;
		m_battleRecord = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattlePveFinishAck += OnRestAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattlePveFinishAck -= OnRestAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendGuildBattlePveFinishReq(m_libraryId, m_teamIndex, m_battleRecord);
		}
		return true;
	}

	private void OnRestAck(int p1, GuildBattlePVEFinishInterfaceInfo p2)
	{
		Result = p1;
		m_interfaceInfo = p2;
		Stop();
	}
}
