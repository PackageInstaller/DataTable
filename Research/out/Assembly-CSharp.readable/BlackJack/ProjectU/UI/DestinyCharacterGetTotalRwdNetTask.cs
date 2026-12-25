using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class DestinyCharacterGetTotalRwdNetTask : NetWorkTaskBase
{
	public Action<int, int, int, List<BagItem>> EventOnGetCharacterRwdTotalLvRewardAck;

	private int m_ChrID;

	private int m_RwdTotalLvID;

	public DestinyCharacterGetTotalRwdNetTask(int p1, int p2)
	{
		m_ChrID = p1;
		m_RwdTotalLvID = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnGetCharacterStargazingLevelRewardAck += OnCharacterTotalLevelRewardAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetCharacterStargazingLevelRewardAck -= OnCharacterTotalLevelRewardAck;
		}
	}

	private void OnCharacterTotalLevelRewardAck(int p1, int p2, int p3, List<BagItem> p4)
	{
		if (EventOnGetCharacterRwdTotalLvRewardAck != null)
		{
			EventOnGetCharacterRwdTotalLvRewardAck(p1, p2, p3, p4);
		}
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGetCharacterStargazingLevelRewardReq(m_ChrID, m_RwdTotalLvID);
	}
}
