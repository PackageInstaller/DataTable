using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapStateMachine : EasyStateMachine
{
	private WorldMapTaskBase m_mapTask;

	private WorldMapChangeState m_changeMapState;

	private WorldMapPlayerStandState m_playStandState;

	private WorldMapMovePathState m_movePathState;

	private WorldMapMonsterShowState m_monsterShowState;

	private WorldMapStageDialogEventState m_dialogEventState;

	private WorldMapGroundOutState m_groundOutState;

	private WorldMapHappenState m_happenedState;

	private WorldMapMirrorState m_mirrorState;

	private WayPointInfo m_wayPointInfo;

	private WayPointInfo m_preWayPointInfo;

	private WorldMapStageController m_stageCtrl => m_mapTask.MapStageController;

	private ConfigDataWayPointEventInfo CurWayPointEventConf
	{
		get
		{
			ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(m_wayPointInfo.m_id);
			int happeningEventIdOnWayPoint = WorldMapUtil.GetHappeningEventIdOnWayPoint(m_wayPointInfo.m_id);
			if (configDataWayPointInfo == null || happeningEventIdOnWayPoint <= 0)
			{
				return null;
			}
			return ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(happeningEventIdOnWayPoint);
		}
	}

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public void Initialize(WorldMapTaskBase p1)
	{
		m_mapTask = p1;
		m_playStandState = CreateState(E_WorldMap_STATE.E_PLAYER_STAND) as WorldMapPlayerStandState;
		m_movePathState = CreateState(E_WorldMap_STATE.E_PLAYER_MOVE_PATH) as WorldMapMovePathState;
		m_monsterShowState = CreateState(E_WorldMap_STATE.E_STAGE_MONSTER_SHOW) as WorldMapMonsterShowState;
		m_dialogEventState = CreateState(E_WorldMap_STATE.E_DIALOG_EVENT) as WorldMapStageDialogEventState;
		m_groundOutState = CreateState(E_WorldMap_STATE.E_STAGE_GROUND_OUT) as WorldMapGroundOutState;
		m_happenedState = CreateState(E_WorldMap_STATE.E_WORLD_HAPPENED) as WorldMapHappenState;
		m_changeMapState = CreateState(E_WorldMap_STATE.E_WORLD_CHANGE_MAP) as WorldMapChangeState;
		m_mirrorState = CreateState(E_WorldMap_STATE.E_WORLD_MIRROR) as WorldMapMirrorState;
		RegisterEvent();
		ChangeStateTo(m_playStandState);
	}

	public void UpdateToDefault()
	{
		if (CurrentState == m_playStandState)
		{
			MonoSingleton<WorldMapCameraManager>.Instance.LockCamera(p1: false);
			m_stageCtrl.SetPlayerStandState();
		}
		else
		{
			ChangeStateTo(m_playStandState);
		}
	}

	public void ChangeToMirrorState()
	{
		ChangeStateTo(m_mirrorState);
	}

	public void StageEventEnd()
	{
		if (m_stageCtrl != null)
		{
			m_stageCtrl.StageEventEnd();
		}
		ChangeStateTo(m_playStandState);
	}

	public void RegisterEvent()
	{
	}

	public void UnRegiseterEvent()
	{
	}

	private WorldMapHappenStateBase CreateState(E_WorldMap_STATE p1)
	{
		WorldMapHappenStateBase worldMapHappenStateBase = null;
		switch (p1)
		{
		case E_WorldMap_STATE.E_PLAYER_STAND:
			worldMapHappenStateBase = new WorldMapPlayerStandState();
			worldMapHappenStateBase.Initlize(this, m_mapTask);
			break;
		case E_WorldMap_STATE.E_PLAYER_MOVE_PATH:
			worldMapHappenStateBase = new WorldMapMovePathState();
			worldMapHappenStateBase.Initlize(this, m_mapTask);
			break;
		case E_WorldMap_STATE.E_STAGE_MONSTER_SHOW:
			worldMapHappenStateBase = new WorldMapMonsterShowState();
			worldMapHappenStateBase.Initlize(this, m_mapTask);
			break;
		case E_WorldMap_STATE.E_DIALOG_EVENT:
			worldMapHappenStateBase = new WorldMapStageDialogEventState();
			worldMapHappenStateBase.Initlize(this, m_mapTask);
			break;
		case E_WorldMap_STATE.E_STAGE_GROUND_OUT:
			worldMapHappenStateBase = new WorldMapGroundOutState();
			worldMapHappenStateBase.Initlize(this, m_mapTask);
			break;
		case E_WorldMap_STATE.E_WORLD_HAPPENED:
			worldMapHappenStateBase = new WorldMapHappenState();
			worldMapHappenStateBase.Initlize(this, m_mapTask);
			break;
		case E_WorldMap_STATE.E_WORLD_CHANGE_MAP:
			worldMapHappenStateBase = new WorldMapChangeState();
			worldMapHappenStateBase.Initlize(this, m_mapTask);
			break;
		case E_WorldMap_STATE.E_WORLD_MIRROR:
			worldMapHappenStateBase = new WorldMapMirrorState();
			worldMapHappenStateBase.Initlize(this, m_mapTask);
			break;
		default:
			worldMapHappenStateBase = new WorldMapHappenStateBase();
			worldMapHappenStateBase.Initlize(this, m_mapTask);
			break;
		}
		return worldMapHappenStateBase;
	}

	public void ChangeGroundState()
	{
		ChangeStateTo(m_groundOutState);
	}

	public void ChangeDialogEventState()
	{
		ChangeStateTo(m_dialogEventState);
	}

	public void ChangeHappenState()
	{
		ChangeStateTo(m_happenedState);
	}

	public void ChangeMapChange(int p1, WorldMapPipeType p2 = WorldMapPipeType.MapChange, int p3 = 0, Action p4 = null)
	{
		m_changeMapState.SetChangeMapParam(p1, p2, p3, p4);
		ChangeStateTo(m_changeMapState);
	}

	public void PlayerStartMove(WayPointInfo p1, WayPointInfo p2, List<int> p3, int p4)
	{
		m_wayPointInfo = p1;
		m_preWayPointInfo = p2;
		m_movePathState.SetShowStayPoint(p3, p4);
		m_movePathState.SetWayPointInfo(p1, p2);
		ChangeStateTo(m_movePathState);
	}

	public void PlayerArrivedDescPath(WayPointInfo p1, WayPointInfo p2)
	{
		m_wayPointInfo = p1;
		m_preWayPointInfo = p2;
		m_stageCtrl.OnPlayerState_ArrivedEnd(p1.m_id);
		m_dialogEventState.SetWayPointInfo(m_wayPointInfo, m_preWayPointInfo);
		m_groundOutState.SetWayPointInfo(m_wayPointInfo, m_preWayPointInfo);
		m_monsterShowState.SetWayPointInfo(m_wayPointInfo, m_preWayPointInfo);
		m_happenedState.SetWayPointInfo(m_wayPointInfo, m_preWayPointInfo);
		m_mirrorState.SetWayPointInfo(p1, m_preWayPointInfo);
		IPointNode p3 = m_playerContext.GamePlayer._0024lXD(p1.m_id);
		WorldMapUtil.GetHappeningEventCountOnWayPoint(p1.m_id);
		Singleton<HappeningManager>.Instance.Happening.m_preWayPointInfo = p2;
		if (p1.Config.WayPointType == WayPointType.WayPointType_Mirror && CurWayPointEventConf != null)
		{
			ChangeStateTo(m_monsterShowState);
		}
		else if (CanShowEventList(p1))
		{
			IPointNode p4 = m_playerContext.GamePlayer._0024lXD(p2.m_id);
			UpdateToDefault();
			WorldMapEventListUITask.StartTask(p3, p4);
		}
		else if (CurWayPointEventConf != null)
		{
			ChangeStateTo(m_monsterShowState);
		}
		else
		{
			UpdateToDefault();
		}
	}

	private bool CanShowEventList(WayPointInfo p1)
	{
		if (WorldMapUtil.GetHappeningEventCountOnWayPoint(p1.m_id) > 1)
		{
			return true;
		}
		IPointNode pointNode = m_playerContext.GamePlayer._0024lXD(p1.m_id);
		if (pointNode == null)
		{
			return false;
		}
		foreach (IPointEvent item in pointNode._0024NoE())
		{
			ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(item._0024doE().EventId);
			if (configDataWayPointEventLogicFuncInfo != null && configDataWayPointEventLogicFuncInfo.IsSweep && item._0024AoE(out var _))
			{
				return true;
			}
		}
		return false;
	}
}
