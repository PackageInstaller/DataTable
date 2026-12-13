using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class AdventureEventSweepNetTask : NetWorkTaskBase
{
	private Dictionary<int, int> m_wayPointIdAndEventIds;

	public List<BagItem> Rewards { get; private set; }

	public AdventureEventSweepNetTask(Dictionary<int, int> _1)
	{
		m_wayPointIdAndEventIds = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnSweepFortuitousWayPoints += OnSweepFinishAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnSweepFortuitousWayPoints -= OnSweepFinishAck;
		}
	}

	protected override bool StartNetWorking()
	{
		return GameStaticVar.playerContext.SendSweepFortuitousWayPointsReq(m_wayPointIdAndEventIds);
	}

	protected void OnSweepFinishAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		Rewards = _1;
		OnTransactionComplete();
	}
}
