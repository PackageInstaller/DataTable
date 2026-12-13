using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class RealTimePVPGetTopPlayersNetTask : NetWorkTaskBase
{
	private int m_battleType;

	public List<PeakArenaRankListUserSummary> mPlayerInfos = new List<PeakArenaRankListUserSummary>();

	public int mCurrentRank;

	public RealTimePVPGetTopPlayersNetTask(int _1)
	{
		m_battleType = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventPeakArenaRankingListAck += OnRealTimePVPGetTopPlayersAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventPeakArenaRankingListAck -= OnRealTimePVPGetTopPlayersAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendPeakArenaRankingListReq(m_battleType);
	}

	protected void OnRealTimePVPGetTopPlayersAck(int _1, int _1, List<PeakArenaRankListUserSummary> _1)
	{
		Result = _1;
		mPlayerInfos.Clear();
		mCurrentRank = _1;
		if (_1 != null)
		{
			mPlayerInfos.AddRange(_1);
		}
		OnTransactionComplete();
	}
}
