using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapStepActionMoveToWaypoint : WorldMapStepActionBase
{
	public WorldMapStepActionMoveToWaypoint()
	{
		m_setp = HappeningStep.MoveToWaypoint;
	}

	protected override void OnStart()
	{
		WayPointEventInfo classParam = GetClassParam<WayPointEventInfo>("WayPointEvent");
		GetClassParam<WayPointInfo>("WayPointInfo");
		if (classParam != null)
		{
			WayPointEventFuncType funcType = classParam.m_eventConfInfo.FuncType;
			if (funcType == WayPointEventFuncType.WayPointEventFuncType_TreasureBox || funcType == WayPointEventFuncType.WayPointEventFuncType_Dialog)
			{
				int wayPointId = classParam.m_wayPointInfo.m_id;
				int eventId = classParam.m_eventConfInfo.ID;
				int num = 0;
				if (funcType == WayPointEventFuncType.WayPointEventFuncType_Dialog)
				{
					num = m_happeningManager.Happening.m_dialogBeforeIndex;
				}
				m_happeningManager.StartWayPointEventStartNetTask(wayPointId, eventId, num, (WayPointEventStartNetTask wayPointEventStartNetTask) =>
				{
					if (wayPointEventStartNetTask.Reward != null && wayPointEventStartNetTask.Reward.Count > 0)
					{
						ShowTreaxBox(wayPointEventStartNetTask.Reward, wayPointId, () =>
						{
							MoveToEnd();
							Singleton<EventManager>.Instance._0024VNb(EventID.WprldMap_OnTreasureBoxOrEvent, eventId);
							CommonUtility.FireWorldMapEnterEnd();
						});
					}
					else
					{
						MoveToEnd();
						Singleton<EventManager>.Instance._0024VNb(EventID.WprldMap_OnTreasureBoxOrEvent, eventId);
						CommonUtility.FireWorldMapEnterEnd();
					}
					UpdateWayPoint(eventId);
				});
			}
			else
			{
				MoveToEnd();
				UpdateWayPoint();
			}
		}
		else
		{
			MoveToEnd();
		}
	}

	private void MoveToEnd()
	{
		m_happeningManager.CheckBattleEnd();
		Singleton<EventManager>.Instance._0024vNb(EventID.WorldMap_OnMoveToWayPointEnd);
		m_happeningManager.NextHappeningStep();
		End();
	}

	private void ShowTreaxBox(List<BagItem> _1, int _1, Action _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			ShowRewardUITask.StartUITask(_1, _1: false, _1);
		}
	}

	private void UpdateWayPoint(int _1 = 0)
	{
		Singleton<EventManager>.Instance._0024vNb(EventID.WorldMap_OnWayPointAndEventUpdate);
		if (WorldMapUtil.GetCurMapInfo() == null || WorldMapUtil.GetCurMapInfo().Type != WorldMapType.WorldMapType_StrangeMaze)
		{
			return;
		}
		ConfigDataStrangeMazeInfo strangeMazeConf = StrangeMazeUtil.GetStrangeMazeConf();
		if (strangeMazeConf == null || strangeMazeConf.UnLockedEvents.Count <= 0)
		{
			return;
		}
		bool flag = false;
		foreach (IntPair unLockedEvent in strangeMazeConf.UnLockedEvents)
		{
			if (unLockedEvent.Key == _1)
			{
				flag = true;
			}
		}
		if (flag)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_StriangeMazeTip3);
		}
	}
}
