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

	public DestinyCharacterGetTotalRwdNetTask(int _1, int _1)
	{
		m_ChrID = _1;
		m_RwdTotalLvID = _1;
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

	private void OnCharacterTotalLevelRewardAck(int _1, int _1, int _1, List<BagItem> _1)
	{
		if (EventOnGetCharacterRwdTotalLvRewardAck != null)
		{
			EventOnGetCharacterRwdTotalLvRewardAck(_1, _1, _1, _1);
		}
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGetCharacterStargazingLevelRewardReq(m_ChrID, m_RwdTotalLvID);
	}
}
