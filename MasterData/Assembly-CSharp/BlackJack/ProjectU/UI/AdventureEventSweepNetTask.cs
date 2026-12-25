using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class AdventureEventSweepNetTask : NetWorkTaskBase
{
	private Dictionary<int, int> m_wayPointIdAndEventIds;

	public List<BagItem> Rewards { get; private set; }

	public AdventureEventSweepNetTask(Dictionary<int, int> p1)
	{
		m_wayPointIdAndEventIds = p1;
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

	protected void OnSweepFinishAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		Rewards = p2;
		OnTransactionComplete();
	}
}
