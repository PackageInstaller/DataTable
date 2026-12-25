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

	public WayPointEventBattleFinishedNetTask(int p1, int p2, BattleRecord p3, bool p4 = false)
	{
		m_record = p3;
		m_wayPointId = p1;
		m_eventId = p2;
		m_autoRetry = true;
		m_useWorldRiftTicket = p4;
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

	private void OnWayPointEventBattleFinishAck(int p1, int p2, int p3, List<int> p4, List<int> p5, List<BagItem> p6, List<BagItem> p7, List<BagItem> p8, ProFriendAidRewardInfo p9)
	{
		m_result = p1;
		WayPointId = p2;
		m_eventId = p3;
		Achievements = p4;
		TreasureBoxIds = p5;
		Rewards = p6;
		TreasureRewards = p7;
		AchievementRewards = AchievementRewards;
		FriendAidRewardInfo = p9;
		Stop();
	}
}
