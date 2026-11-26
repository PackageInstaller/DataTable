using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskBaseObject : IClass, ITaskBaseObject
{
	private TaskBaseOverrideData m_baseSaveData;

	protected TaskCore m_TaskCore;

	public virtual uint objIndex { get; set; }

	public int version { get; set; }

	public int taskId { get; private set; }

	protected TaskStore m_taskStore => StoreManager.GetStore<TaskStore>();

	public int sceneId
	{
		get
		{
			if (m_baseSaveData != null)
			{
				return m_baseSaveData.sceneId;
			}
			return 0;
		}
	}

	public int spawnerId
	{
		get
		{
			if (m_baseSaveData != null)
			{
				return m_baseSaveData.spawnerId;
			}
			return 0;
		}
	}

	public long createNpcId
	{
		get
		{
			if (m_baseSaveData != null)
			{
				return m_baseSaveData.createNpcId;
			}
			return 0L;
		}
	}

	public virtual long GetUniqueKey()
	{
		if (m_baseSaveData == null)
		{
			return -1L;
		}
		return m_baseSaveData.createNpcId;
	}

	public virtual void CreateObject()
	{
	}

	public virtual void CreateObjectEntity()
	{
	}

	public virtual bool TryDeleteEntity()
	{
		return true;
	}

	public virtual bool DestroyObject(bool forceDelete = false)
	{
		return true;
	}

	public virtual void ClearRuntimeForFullReconnect()
	{
	}

	public virtual void ClearRuntimeForWorldTeardown()
	{
	}

	public virtual void SetVisableObject(bool isShow = false, EEntityHideSource source = EEntityHideSource.TaskCreateNpc)
	{
	}

	public virtual void InitTaskObjectInfor(TaskBaseOverrideData data, int taskId, TaskCore taskCore = null)
	{
		this.taskId = taskId;
		m_baseSaveData = data;
		m_TaskCore = taskCore;
	}

	public virtual void OnReset()
	{
		m_baseSaveData = null;
		taskId = 0;
	}

	public virtual void RefreshObject()
	{
	}

	public virtual void RefreshAfterWorldReady()
	{
	}

	public virtual void UpdateObject()
	{
	}

	public virtual ulong GetCreateOnlyKey()
	{
		return 0uL;
	}

	protected bool CheckTrackOperate(bool limitToFirst = true)
	{
		if (m_baseSaveData == null)
		{
			return false;
		}
		if (m_TaskCore != null)
		{
			TaskObjectMutexHandler baseHandle = m_TaskCore.GetBaseHandle<TaskObjectMutexHandler>();
			if (baseHandle != null && baseHandle.CheckTaskNodeMutexOccupiedByOther(taskId))
			{
				return false;
			}
		}
		if (limitToFirst)
		{
			if (m_taskStore.highestPriorityTraceTask != taskId && !m_baseSaveData.isAllTask && !m_baseSaveData.isFront)
			{
				return false;
			}
		}
		else if (!m_taskStore.GetIsTraceTask(taskId) && !m_baseSaveData.isAllTask && !m_baseSaveData.isFront)
		{
			return false;
		}
		return true;
	}

	protected T TryGetOverrideData<T>() where T : class
	{
		if (m_baseSaveData is T)
		{
			return m_baseSaveData as T;
		}
		return null;
	}

	protected WorldUnitCreateData GetWorldUnitData(out EWorldBasicType type)
	{
		type = EWorldBasicType.None;
		WorldUnitCreateData worldUnitCreateData = WorldUnitCreateData.Get();
		worldUnitCreateData.worldmapId = 0;
		worldUnitCreateData.worldmapTemplateId = m_baseSaveData.npcId;
		int num = (worldUnitCreateData.spawnerId = TaskObjectResourceResolver.GetSpawnerId(m_baseSaveData));
		if (m_baseSaveData is TaskNpcOverrideData && num == 0)
		{
			MJLog.LogError("[TaskExec][BaseObject] 普通任务NPC无法从WorldMap表或旧配置解析SpawnerId worldMapId:{0} sceneId:{1} taskId:{2} createNpcId:{3}", m_baseSaveData.npcId, m_baseSaveData.sceneId, taskId, m_baseSaveData.createNpcId, ELogModule.Task);
		}
		worldUnitCreateData.pos = m_baseSaveData.vecPos;
		worldUnitCreateData.rot = Quaternion.Euler(m_baseSaveData.vecRot);
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(num);
		if (data.id != 0)
		{
			type = (EWorldBasicType)data.basicType;
			if (!WorldHelper.SingleEquals(data.scale, 1f))
			{
				worldUnitCreateData.scale = Vector3.one * data.scale;
			}
			else
			{
				worldUnitCreateData.scale = Vector3.one * 1f;
			}
		}
		else
		{
			worldUnitCreateData.scale = Vector3.one * 1f;
		}
		worldUnitCreateData.initAction = m_baseSaveData.initAction;
		worldUnitCreateData.aiId = m_baseSaveData.overrideAI;
		worldUnitCreateData.blueprintId = m_baseSaveData.overrideBP;
		worldUnitCreateData.alwaysShow = false;
		worldUnitCreateData.isTaskCreate = true;
		return worldUnitCreateData;
	}
}
