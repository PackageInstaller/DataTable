using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class WayPointEventStartNetTask : NetWorkTaskBase
{
	private int m_wayPointId;

	private int m_eventId;

	private List<BagItem> m_rewards;

	private int m_selectIndex;

	public int WayPointId => m_wayPointId;

	public int EventId => m_eventId;

	public List<BagItem> Reward => m_rewards;

	public WayPointEventStartNetTask(int _1, int _1, int _1 = 0)
	{
		m_wayPointId = _1;
		m_eventId = _1;
		m_selectIndex = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnWayPointEventStartAck += OnWayPointScenarioStartAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnWayPointEventStartAck -= OnWayPointScenarioStartAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendWayPointEventStart(m_wayPointId, m_eventId, m_selectIndex);
	}

	private void OnWayPointScenarioStartAck(int _1, int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		m_wayPointId = _1;
		m_eventId = _1;
		m_rewards = _1;
		Stop();
	}
}
