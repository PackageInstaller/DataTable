using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class WayPointEventSweepNetTask : NetWorkTaskBase
{
	private int m_wayPointId;

	private int m_wayPointEventId;

	public List<BagItem> m_rewardItems = new List<BagItem>();

	public int WorldMapId => m_wayPointEventId;

	public WayPointEventSweepNetTask(int _1, int _1)
	{
		m_wayPointId = _1;
		m_wayPointEventId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnWayPointEventSweep += OnEventOnChangeWorld;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnWayPointEventSweep -= OnEventOnChangeWorld;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendWayPointEventSweepReq(m_wayPointId, m_wayPointEventId);
	}

	private void OnEventOnChangeWorld(int _1, List<BagItem> _1)
	{
		Result = _1;
		m_rewardItems = _1;
		Stop();
	}
}
