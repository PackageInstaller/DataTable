using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FreshLevelActivityGetScoreRewardTask : NetWorkTaskBase
{
	public List<BagItem> m_rewadItems;

	private int m_score;

	private bool m_isFree;

	public FreshLevelActivityGetScoreRewardTask(int p1, bool p2)
	{
		m_score = p1;
		m_isFree = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnNoviceLevelMissionGetScoreRewardAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnNoviceLevelMissionGetScoreRewardAck -= OnAck;
		}
	}

	protected void OnAck(int p1, int p2, bool p3, List<BagItem> p4)
	{
		Result = p1;
		m_rewadItems = p4;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendNoviceLevelMissionGetScoreRewardReq(m_score, m_isFree);
	}
}
