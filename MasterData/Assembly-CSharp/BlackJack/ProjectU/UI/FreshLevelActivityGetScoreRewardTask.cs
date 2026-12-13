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

	public FreshLevelActivityGetScoreRewardTask(int _1, bool _1)
	{
		m_score = _1;
		m_isFree = _1;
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

	protected void OnAck(int _1, int _1, bool _1, List<BagItem> _1)
	{
		Result = _1;
		m_rewadItems = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendNoviceLevelMissionGetScoreRewardReq(m_score, m_isFree);
	}
}
