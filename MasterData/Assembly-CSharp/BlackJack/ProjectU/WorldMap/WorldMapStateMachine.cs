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

	public void Initialize(WorldMapTaskBase _1)
	{
		m_mapTask = _1;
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
			MonoSingleton<WorldMapCameraManager>.Instance.LockCamera(_1: false);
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

	private WorldMapHappenStateBase CreateState(E_WorldMap_STATE _1)
	{
		WorldMapHappenStateBase worldMapHappenStateBase = null;
		switch (_1)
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

	public void ChangeMapChange(int _1, WorldMapPipeType _1 = WorldMapPipeType.MapChange, int _1 = 0, Action _1 = null)
	{
		m_changeMapState.SetChangeMapParam(_1, _1, _1, _1);
		ChangeStateTo(m_changeMapState);
	}

	public void PlayerStartMove(WayPointInfo _1, WayPointInfo _1, List<int> _1, int _1)
	{
		m_wayPointInfo = _1;
		m_preWayPointInfo = _1;
		m_movePathState.SetShowStayPoint(_1, _1);
		m_movePathState.SetWayPointInfo(_1, _1);
		ChangeStateTo(m_movePathState);
	}

	public void PlayerArrivedDescPath(WayPointInfo _1, WayPointInfo _1)
	{
		m_wayPointInfo = _1;
		m_preWayPointInfo = _1;
		m_stageCtrl.OnPlayerState_ArrivedEnd(_1.m_id);
		m_dialogEventState.SetWayPointInfo(m_wayPointInfo, m_preWayPointInfo);
		m_groundOutState.SetWayPointInfo(m_wayPointInfo, m_preWayPointInfo);
		m_monsterShowState.SetWayPointInfo(m_wayPointInfo, m_preWayPointInfo);
		m_happenedState.SetWayPointInfo(m_wayPointInfo, m_preWayPointInfo);
		m_mirrorState.SetWayPointInfo(_1, m_preWayPointInfo);
		IPointNode pointNode = m_playerContext.GamePlayer._0024RrD(_1.m_id);
		WorldMapUtil.GetHappeningEventCountOnWayPoint(_1.m_id);
		Singleton<HappeningManager>.Instance.Happening.m_preWayPointInfo = _1;
		if (_1.Config.WayPointType == WayPointType.WayPointType_Mirror && CurWayPointEventConf != null)
		{
			ChangeStateTo(m_monsterShowState);
		}
		else if (CanShowEventList(_1))
		{
			IPointNode pointNode2 = m_playerContext.GamePlayer._0024RrD(_1.m_id);
			UpdateToDefault();
			WorldMapEventListUITask.StartTask(pointNode, pointNode2);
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

	private bool CanShowEventList(WayPointInfo _1)
	{
		if (WorldMapUtil.GetHappeningEventCountOnWayPoint(_1.m_id) > 1)
		{
			return true;
		}
		IPointNode pointNode = m_playerContext.GamePlayer._0024RrD(_1.m_id);
		if (pointNode == null)
		{
			return false;
		}
		foreach (IPointEvent item in pointNode._0024FFE())
		{
			ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(item._0024vfE().EventId);
			if (configDataWayPointEventLogicFuncInfo != null && configDataWayPointEventLogicFuncInfo.IsSweep && item._0024SfE(out var _))
			{
				return true;
			}
		}
		return false;
	}
}
