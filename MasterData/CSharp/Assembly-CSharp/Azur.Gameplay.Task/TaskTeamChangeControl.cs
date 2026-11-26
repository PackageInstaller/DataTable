using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskTeamChangeControl : TaskBaseCommonControl
{
	public bool isInRange;

	public bool isTaskTeam;

	private const float M_REFAREA_COUNT = 5f;

	private float m_RefTime = 5f;

	private AreaCheckData m_SaveArea;

	private int m_TeamMid = int.MinValue;

	private CircleRangeChecker m_circleChecker;

	public override uint objIndex { get; set; }

	private TaskTeamController taskTeamData => TryGetControllerData<TaskTeamController>();

	protected override void OnCreateObject(TaskBaseCommonController controller, int taskId)
	{
		base.OnCreateObject(controller, taskId);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
		if (m_circleChecker == null)
		{
			m_circleChecker = ClassManager.Get<CircleRangeChecker>();
		}
		RefreshTeamState();
	}

	private void OnSceneLoaded(EWorldEvent id, VarList args)
	{
		isTaskTeam = false;
		RefreshTeamState();
	}

	public override void UpdateObject()
	{
		if (m_RefTime > 0f)
		{
			m_RefTime -= Time.deltaTime;
			return;
		}
		m_RefTime = 5f;
		RefreshTeamState();
	}

	public override void RefreshObject()
	{
	}

	public override void ResetObject()
	{
		base.ResetObject();
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
		if (m_TeamMid > 0)
		{
			AzurWorld.formationMgr.RemoveTemporaryFormation(m_TeamMid);
			isTaskTeam = false;
			m_TeamMid = 0;
		}
		ClassManager.Free(m_circleChecker);
		m_circleChecker = null;
		m_SaveArea = null;
		m_TeamMid = int.MinValue;
	}

	public override bool IsStopObject()
	{
		return false;
	}

	public override bool IsCanDelete()
	{
		return CheckStateIsFinished();
	}

	public override void OnReset()
	{
		base.OnReset();
		ResetObject();
	}

	public override bool CheckStateIsAlive()
	{
		bool result = true;
		if (!base.CheckStateIsAlive())
		{
			return false;
		}
		if (!CheckNowTransTask())
		{
			return false;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (taskTeamData.stateScene != null && !taskTeamData.stateScene.Contains(curWorldId))
		{
			return false;
		}
		if (m_SaveArea != null)
		{
			Vector3 zero = Vector3.zero;
			zero = EntityManager.ControllingEntity.GetEntity<AliveEntity>()?.transform.position ?? AzurWorld.playerMgr.myPlayerData.mapData.GetPlayerPosition();
			if (zero == Vector3.zero)
			{
				m_RefTime = -1f;
				return false;
			}
			if (m_circleChecker.IsInRange(zero))
			{
				result = true;
			}
			else
			{
				m_SaveArea = null;
			}
		}
		if (m_SaveArea == null && taskTeamData.areaDatas != null && taskTeamData.areaDatas.Count > 0)
		{
			for (int i = 0; i < taskTeamData.areaDatas.Count; i++)
			{
				AreaCheckData areaCheckData = taskTeamData.areaDatas.get_Item(i);
				m_circleChecker.Init(areaCheckData.checkLength);
				m_circleChecker.Refresh(areaCheckData.vecPos);
				if (areaCheckData.checkLength >= 20)
				{
					Vector3 zero2 = Vector3.zero;
					zero2 = EntityManager.ControllingEntity.GetEntity<AliveEntity>()?.transform.position ?? AzurWorld.playerMgr.myPlayerData.mapData.GetPlayerPosition();
					if (zero2 == Vector3.zero)
					{
						m_RefTime = -1f;
						return false;
					}
					if (m_circleChecker.IsInRange(zero2))
					{
						m_SaveArea = areaCheckData;
						result = true;
						break;
					}
				}
			}
		}
		return result;
	}

	private void RefreshTeamState()
	{
		if (CheckStateIsAlive())
		{
			if (isTaskTeam)
			{
				return;
			}
			if (taskTeamData.trialsId <= 0)
			{
				isTaskTeam = true;
				return;
			}
			if (m_TeamMid <= 0)
			{
				TemporaryFormation temporaryFormation = TemporaryFormation.Get();
				temporaryFormation.trialsId = taskTeamData.trialsId;
				m_TeamMid = AzurWorld.formationMgr.InsertTemporaryFormation(temporaryFormation);
			}
			else
			{
				AzurWorld.formationMgr.ChangeTemporaryFormation(m_TeamMid);
			}
			isTaskTeam = true;
		}
		else if (m_TeamMid > 0)
		{
			AzurWorld.formationMgr.RemoveTemporaryFormation(m_TeamMid);
			m_TeamMid = int.MinValue;
			isTaskTeam = false;
		}
	}
}
