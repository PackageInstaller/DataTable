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

	public GuildBattlePveFinishNetTask(int _1, int _1, BattleRecord _1)
	{
		m_libraryId = _1;
		m_teamIndex = _1;
		m_battleRecord = _1;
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

	private void OnRestAck(int _1, GuildBattlePVEFinishInterfaceInfo _1)
	{
		Result = _1;
		m_interfaceInfo = _1;
		Stop();
	}
}
