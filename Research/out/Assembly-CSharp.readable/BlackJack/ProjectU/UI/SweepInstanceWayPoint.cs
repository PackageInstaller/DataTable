using System;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SweepInstanceWayPoint : SweepInstanceBase
{
	private int m_wayPointId;

	private int m_wayPointEventId;

	public SweepInstanceWayPoint(int p1, int p2, ItemGetApproachData p3)
		: base(p3)
	{
		m_wayPointId = p1;
		m_wayPointEventId = p2;
	}

	protected override void SendSingleSweepNetTask(BattleResultDataCollection p1, Action<int> p2)
	{
		if (!GameStaticVar.gamePlayer._0024nXD(m_wayPointId, m_wayPointEventId, 0, out var p3))
		{
			if (p2 != null)
			{
				p2(p3);
			}
			return;
		}
		WayPointEventSweepNetTask wayPointEventSweepNetTask = new WayPointEventSweepNetTask(m_wayPointId, m_wayPointEventId);
		wayPointEventSweepNetTask.EventOnStop += (Task task) =>
		{
			WayPointEventSweepNetTask wayPointEventSweepNetTask2 = task as WayPointEventSweepNetTask;
			if (wayPointEventSweepNetTask2.Result == 0 && p1 != null)
			{
				p1.CollectFromTaskAfterReceive(wayPointEventSweepNetTask2);
				p1.AddGoldItem();
			}
			if (p2 != null)
			{
				p2(wayPointEventSweepNetTask2.Result);
			}
		};
		wayPointEventSweepNetTask.Start();
	}

	protected override int GetSweepDailyLimitLeft()
	{
		ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(m_wayPointEventId);
		if (configDataWayPointEventLogicFuncInfo == null)
		{
			return base.GetSweepDailyLimitLeft();
		}
		return GameStaticVar.gamePlayer._0024Sud(configDataWayPointEventLogicFuncInfo.ItemId, ItemType.ItemType_Item);
	}

	protected override bool CanSweepSpecifiedTimes(int p1, out int p2, out string p3)
	{
		ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(m_wayPointEventId);
		if (configDataWayPointEventLogicFuncInfo == null)
		{
			return base.CanSweepSpecifiedTimes(p1, out p2, out p3);
		}
		p2 = 0;
		p3 = string.Empty;
		if (p1 > GameStaticVar.gamePlayer._0024Sud(configDataWayPointEventLogicFuncInfo.ItemId, ItemType.ItemType_Item))
		{
			p3 = string.Format(StringTableId.StringTableId_ContinuousSweepNoSweepItem.GetString(), GetSweepTicketName());
			return false;
		}
		return true;
	}

	public override int GetTotalEnergyNeeded(int p1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(m_wayPointEventId);
		if (configDataWayPointEventInfo == null)
		{
			return int.MaxValue;
		}
		return configDataWayPointEventInfo.EnergySuccess * p1;
	}
}
