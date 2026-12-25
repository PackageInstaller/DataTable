using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapStageDialogEventState : WorldMapHappenStateBase
{
	private bool m_isDiaogEnd;

	private float m_dialogTime = 2f;

	public WorldMapTask WorldMapTask => m_mapTask as WorldMapTask;

	public WorldMapStageDialogEventState()
	{
		m_state = E_WorldMap_STATE.E_DIALOG_EVENT;
	}

	public override void OnEnter()
	{
		m_isDiaogEnd = false;
		ConfigDataWayPointEventInfo curWayPointEventConf = CurWayPointEventConf;
		if (curWayPointEventConf != null)
		{
			m_mapTask.ShowUIState(WorldUIShowState.WorldMapOut, null, p3: true, p4: false);
			m_stageCtrl.SetActorAndGroundSpeed(p1: false, p2: true);
			Singleton<EventManager>.Instance._0024bOb(EventID.WorldMapStepDialogBeforeStart);
			DialogUITask.StartDialogUITask(curWayPointEventConf.DialogEvent, DialogCallType.Normal, DialogEvent_OnDialogFinished);
		}
		base.OnEnter();
	}

	private void DialogEvent_OnDialogFinished(int p1)
	{
		m_isDiaogEnd = true;
		Singleton<EventManager>.Instance._0024bOb(EventID.WorldMapStepDialogBeforeEnd);
		if (CurWayPointEventConf != null && CurWayPointEventConf.FuncType == WayPointEventFuncType.WayPointEventFuncType_TreasureBox)
		{
			m_stageCtrl.MonsterPlayOpenAni();
			m_dialogTime = 2f;
		}
		else
		{
			m_stateMachine.ChangeGroundState();
		}
	}

	public override void OnUpdate()
	{
		if (m_isDiaogEnd)
		{
			m_dialogTime -= Time.deltaTime;
			if (m_dialogTime <= 0f && CurWayPointEventId != 0)
			{
				m_stateMachine.ChangeGroundState();
				m_dialogTime = float.MaxValue;
			}
		}
		base.OnUpdate();
	}

	public override void OnExit()
	{
		base.OnExit();
	}
}
