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

	public SweepInstanceWayPoint(int _1, int _1, ItemGetApproachData _1)
		: base(_1)
	{
		m_wayPointId = _1;
		m_wayPointEventId = _1;
	}

	protected override void SendSingleSweepNetTask(BattleResultDataCollection _1, Action<int> _1)
	{
		if (!GameStaticVar.gamePlayer._0024lWD(m_wayPointId, m_wayPointEventId, 0, out var _2))
		{
			if (_1 != null)
			{
				_1(_2);
			}
			return;
		}
		WayPointEventSweepNetTask wayPointEventSweepNetTask = new WayPointEventSweepNetTask(m_wayPointId, m_wayPointEventId);
		wayPointEventSweepNetTask.EventOnStop += (Task task) =>
		{
			WayPointEventSweepNetTask wayPointEventSweepNetTask2 = task as WayPointEventSweepNetTask;
			if (wayPointEventSweepNetTask2.Result == 0 && _1 != null)
			{
				_1.CollectFromTaskAfterReceive(wayPointEventSweepNetTask2);
				_1.AddGoldItem();
			}
			if (_1 != null)
			{
				_1(wayPointEventSweepNetTask2.Result);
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
		return GameStaticVar.gamePlayer._0024Qtd(configDataWayPointEventLogicFuncInfo.ItemId, ItemType.ItemType_Item);
	}

	protected override bool CanSweepSpecifiedTimes(int _1, out int _1, out string _1)
	{
		ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(m_wayPointEventId);
		if (configDataWayPointEventLogicFuncInfo == null)
		{
			return base.CanSweepSpecifiedTimes(_1, out _1, out _1);
		}
		_1 = 0;
		_1 = string.Empty;
		if (_1 > GameStaticVar.gamePlayer._0024Qtd(configDataWayPointEventLogicFuncInfo.ItemId, ItemType.ItemType_Item))
		{
			_1 = string.Format(StringTableId.StringTableId_ContinuousSweepNoSweepItem.GetString(), GetSweepTicketName());
			return false;
		}
		return true;
	}

	public override int GetTotalEnergyNeeded(int _1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(m_wayPointEventId);
		if (configDataWayPointEventInfo == null)
		{
			return int.MaxValue;
		}
		return configDataWayPointEventInfo.EnergySuccess * _1;
	}
}
