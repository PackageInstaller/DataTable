using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Battle;

public class WayPointEventBattleFinishedNetTask : BattleFinishedNetTask
{
	private readonly BattleRecord m_record;

	private readonly int m_wayPointId;

	private int m_eventId;

	private bool m_useWorldRiftTicket;

	public int WayPointId { get; private set; }

	public int EventId => m_eventId;

	public List<int> Achievements { get; private set; }

	public List<int> TreasureBoxIds { get; private set; }

	public List<BagItem> Rewards { get; private set; }

	public List<BagItem> TreasureRewards { get; private set; }

	public List<BagItem> AchievementRewards { get; private set; }

	public ProFriendAidRewardInfo FriendAidRewardInfo { get; private set; }

	public WayPointEventBattleFinishedNetTask(int _1, int _1, BattleRecord _1, bool _1 = false)
	{
		m_record = _1;
		m_wayPointId = _1;
		m_eventId = _1;
		m_autoRetry = true;
		m_useWorldRiftTicket = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnWayPointEventBattleFinishedAck += OnWayPointEventBattleFinishAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnWayPointEventBattleFinishedAck -= OnWayPointEventBattleFinishAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendWayPointEventBattleFinishedReq(m_wayPointId, m_eventId, m_record, 0, m_useWorldRiftTicket);
		}
		return false;
	}

	private void OnWayPointEventBattleFinishAck(int _1, int _1, int _1, List<int> _1, List<int> _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1, ProFriendAidRewardInfo _1)
	{
		m_result = _1;
		WayPointId = _1;
		m_eventId = _1;
		Achievements = _1;
		TreasureBoxIds = _1;
		Rewards = _1;
		TreasureRewards = _1;
		AchievementRewards = AchievementRewards;
		FriendAidRewardInfo = _1;
		Stop();
	}
}
