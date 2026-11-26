using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskAirWallObject : TaskBaseObject
{
	private WorldUnit m_AirUnit;

	private bool m_CanDelete;

	public TaskNpcOverrideData taskNpcData => TryGetOverrideData<TaskNpcOverrideData>();

	public Vector3 npcPos => taskNpcData.vecPos;

	public long npcId => taskNpcData.createNpcId;

	public override void CreateObject()
	{
		base.CreateObject();
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskChangeTraceTask, OnChangeTraceTask);
	}

	public override void InitTaskObjectInfor(TaskBaseOverrideData npcData, int taskId, TaskCore taskCore = null)
	{
		base.InitTaskObjectInfor(npcData, taskId, taskCore);
		ToCreateNpc();
	}

	public override bool TryDeleteEntity()
	{
		return true;
	}

	public override bool DestroyObject(bool forceDelete = false)
	{
		if (m_AirUnit != null)
		{
			AzurWorld.worldUnitMgr.DestroyWorldUnit(m_AirUnit);
			m_AirUnit = null;
		}
		return IsDeleted(forceDelete);
	}

	public override void OnReset()
	{
		base.OnReset();
		if (m_AirUnit != null)
		{
			AzurWorld.worldUnitMgr.DestroyWorldUnit(m_AirUnit);
			m_AirUnit = null;
		}
		m_CanDelete = false;
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskChangeTraceTask, OnChangeTraceTask);
	}

	public override void SetVisableObject(bool isShow = false, EEntityHideSource source = EEntityHideSource.TaskAirWallNpc)
	{
		if (m_AirUnit == null)
		{
			return;
		}
		if (m_AirUnit is CollisionAirWall collisionAirWall)
		{
			if (collisionAirWall.worldInstance != null && collisionAirWall.worldInstance.gameObject != null)
			{
				collisionAirWall.worldInstance.gameObject.SetActive(isShow);
			}
		}
		else if (m_AirUnit is CommonAirWall commonAirWall && commonAirWall.worldInstance != null && commonAirWall.worldInstance.gameObject != null)
		{
			commonAirWall.worldInstance.gameObject.SetActive(isShow);
		}
	}

	private bool OnNpcCreateCheck()
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (AzurWorld.TaskMgr.IsFinishTask(taskId))
		{
			m_CanDelete = true;
			return false;
		}
		if (taskNpcData == null)
		{
			m_CanDelete = true;
			return false;
		}
		if (taskNpcData.sceneId != curWorldId)
		{
			return false;
		}
		if (!CheckTrackOperate())
		{
			return false;
		}
		bool flag = false;
		if (taskNpcData.overrideNodeIds == null || taskNpcData.overrideNodeIds.Length == 0)
		{
			flag = true;
		}
		else
		{
			for (int i = 0; i < taskNpcData.overrideNodeIds.Length; i++)
			{
				if (AzurWorld.TaskMgr.CheckTaskNodeIsExecuting(taskId, taskNpcData.overrideNodeIds[i]))
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			m_CanDelete = true;
			return false;
		}
		return true;
	}

	private bool IsDeleted(bool forceDelete = false)
	{
		return true;
	}

	private void OnChangeTraceTask(ETaskEvent id, VarList args)
	{
		if (CheckTrackOperate())
		{
			SetVisableObject(isShow: true, EEntityHideSource.TaskAirWallNpc);
		}
		else
		{
			SetVisableObject(isShow: false, EEntityHideSource.TaskAirWallNpc);
		}
	}

	private void ToCreateNpc()
	{
		if (WorldSceneManager.IsLoadingComplete(null))
		{
			CreateCheckData();
		}
	}

	public override void RefreshAfterWorldReady()
	{
		ToCreateNpc();
	}

	private void CreateCheckData()
	{
		if (OnNpcCreateCheck())
		{
			if (m_AirUnit != null)
			{
				SetVisableObject(isShow: true, EEntityHideSource.TaskAirWallNpc);
			}
			else
			{
				CreateAirWallNPC();
			}
		}
		else if (m_CanDelete)
		{
			SetVisableObject(isShow: false, EEntityHideSource.TaskAirWallNpc);
			if (m_AirUnit != null)
			{
				AzurWorld.worldUnitMgr.DestroyWorldUnit(m_AirUnit);
				m_AirUnit = null;
			}
		}
		else
		{
			SetVisableObject(isShow: false, EEntityHideSource.TaskAirWallNpc);
		}
	}

	private void CreateAirWallNPC()
	{
		WorldUnitCreateData worldUnitData = GetWorldUnitData(out var _);
		worldUnitData.alwaysShow = true;
		m_AirUnit = AzurWorld.worldUnitMgr.CreateWorldUnit(worldUnitData);
	}

	public void OnNpcCreated(Entity entity)
	{
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskNpcCreateOver, VarList.Get() < taskId < taskNpcData.createNpcId);
	}

	public override void ClearRuntimeForFullReconnect()
	{
		DestroyObject();
	}
}
