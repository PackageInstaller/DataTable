using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapMonsterShowState : WorldMapHappenStateBase
{
	private float m_monsterDelayTime = 1.8f;

	private float m_monsterPlayerStopTime = 0.8f;

	public WorldMapMonsterShowState()
	{
		m_state = E_WorldMap_STATE.E_STAGE_MONSTER_SHOW;
	}

	public override void OnEnter()
	{
		m_monsterDelayTime = 1.8f;
		m_monsterPlayerStopTime = 0.8f;
		if (m_mapTask != null)
		{
			m_stageCtrl.OnMonsterShow_StateEnter(m_wayPointInfo.m_id);
			if (CurWayPointEventId <= 0)
			{
				OnMonsterShowEnd();
			}
			m_mapTask.EnableUIInput(_1: false);
		}
		base.OnEnter();
	}

	public override void OnUpdate()
	{
		m_monsterDelayTime -= Time.deltaTime;
		m_monsterPlayerStopTime -= Time.deltaTime;
		if (m_monsterDelayTime <= 0f && CurWayPointEventId != 0)
		{
			OnMonsterShowEnd();
		}
		if (m_monsterPlayerStopTime <= 0f && CurWayPointEventId > 0)
		{
			m_stageCtrl.SetPlayerState(StageActorState.Idle, CurWayPointEventId);
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(CurWayPointEventId);
			if (configDataWayPointEventInfo != null)
			{
				m_stageCtrl.ShowCharacterSign(configDataWayPointEventInfo.FuncType);
				if (configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_TreasureBox && configDataWayPointEventInfo.DialogEvent <= 0)
				{
					m_stageCtrl.MonsterPlayOpenAni();
					m_monsterDelayTime += 0.8f;
				}
			}
			m_monsterPlayerStopTime = float.MaxValue;
		}
		base.OnUpdate();
	}

	public override void OnExit()
	{
		m_mapTask.EnableUIInput(_1: true);
		base.OnExit();
	}

	private void OnMonsterShowEnd()
	{
		int curWayPointEventId = CurWayPointEventId;
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(curWayPointEventId);
		if (configDataWayPointEventInfo == null || configDataWayPointEventInfo.DialogEvent <= 0)
		{
			if (configDataWayPointEventInfo == null)
			{
				m_stageCtrl.SetPlayerState(StageActorState.Walk);
			}
			m_stateMachine.ChangeGroundState();
		}
		else if (configDataWayPointEventInfo.DialogEvent > 0)
		{
			m_stateMachine.ChangeDialogEventState();
		}
	}
}
