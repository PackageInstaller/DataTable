using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapGroundOutState : WorldMapHappenStateBase
{
	private float m_groundOutTime = 1f;

	public WorldMapGroundOutState()
	{
		m_state = E_WorldMap_STATE.E_STAGE_GROUND_OUT;
	}

	public override void OnEnter()
	{
		if (m_mapTask != null)
		{
			m_stageCtrl.OnGroundOut_OnEnterState(m_wayPointInfo.m_id);
			if (CurWayPointEventId <= 0)
			{
				m_stateMachine.ChangeHappenState();
			}
			m_groundOutTime = 1f;
		}
		base.OnEnter();
	}

	public override void OnUpdate()
	{
		m_groundOutTime -= Time.deltaTime;
		if (m_groundOutTime <= 0f && CurWayPointEventId != 0)
		{
			m_stateMachine.ChangeHappenState();
		}
		base.OnUpdate();
	}

	public override void OnExit()
	{
		base.OnExit();
	}
}
