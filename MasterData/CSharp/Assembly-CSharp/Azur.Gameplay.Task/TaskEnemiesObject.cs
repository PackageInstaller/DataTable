using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Task;

public class TaskEnemiesObject : TaskBaseObject
{
	private EnemyGroupUnit m_Group;

	private List<int> m_VisibleEnemies = new List<int>();

	private int m_enemyGroupId;

	public TaskEnemiesOverrideData taskNpcData => TryGetOverrideData<TaskEnemiesOverrideData>();

	public int enemyGroupId => m_enemyGroupId;

	public EnemyGroupUnit group
	{
		get
		{
			if (m_Group == null)
			{
				return null;
			}
			return m_Group;
		}
	}

	public override void InitTaskObjectInfor(TaskBaseOverrideData data, int taskId, TaskCore taskCore = null)
	{
		base.InitTaskObjectInfor(data, taskId, taskCore);
		m_enemyGroupId = taskNpcData.enemiesGroupId;
		ToCreateNpc();
	}

	public override void CreateObject()
	{
		base.CreateObject();
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSceneLoadStart, OnSceneLoadStart);
	}

	public override bool TryDeleteEntity()
	{
		base.TryDeleteEntity();
		return true;
	}

	public override bool DestroyObject(bool forceDelete = false)
	{
		base.DestroyObject(forceDelete);
		if (forceDelete)
		{
			RemoveTaskEnemyGroup();
		}
		else if (IsDeleted())
		{
			RemoveTaskEnemyGroup();
		}
		return true;
	}

	public override void SetVisableObject(bool isShow = false, EEntityHideSource source = EEntityHideSource.TaskCreateEnemy)
	{
		SetGroupEntityActive(isShow, source);
	}

	public override void OnReset()
	{
		base.OnReset();
		m_enemyGroupId = 0;
		if (m_Group != null)
		{
			RemoveTaskEnemyGroup();
		}
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSceneLoadStart, OnSceneLoadStart);
	}

	private bool OnNpcCreateCheck()
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (AzurWorld.TaskMgr.IsFinishTask(taskId))
		{
			return false;
		}
		if (taskNpcData == null)
		{
			return false;
		}
		if (taskNpcData.sceneId != curWorldId)
		{
			return false;
		}
		if (!CheckTrackOperate(limitToFirst: false))
		{
			return false;
		}
		if (!m_taskStore.CheckTaskEnemiesIsCreate(taskId, taskNpcData.createNpcId))
		{
			return false;
		}
		return true;
	}

	private void SetGroupEntityActive(bool isActive, EEntityHideSource source)
	{
		if (m_Group == null)
		{
			return;
		}
		for (int i = 0; i < group.MaxEnemyCount; i++)
		{
			EntityHandle entity = EntityManager.GetEntity(group.GetEntityIDByEnemyIndex(i));
			if (entity != null && entity.entity is MonsterEntity)
			{
				EntityManager.SetEntityHide(entity, source, !isActive);
			}
		}
	}

	private bool IsDeleted(bool forceDelete = false)
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (taskNpcData.sceneId != curWorldId)
		{
			return true;
		}
		if (m_taskStore.IsFinishTask(taskId))
		{
			return true;
		}
		return false;
	}

	private void OnEndFunction()
	{
		RemoveTaskEnemyGroup();
	}

	private void CreateEnemyGroup()
	{
		if (!IsCachedEnemyGroupValid())
		{
			m_enemyGroupId = taskNpcData?.enemiesGroupId ?? 0;
			m_Group = TaskHelper.CreateEnemyGroup(taskId, taskNpcData, m_VisibleEnemies);
		}
	}

	private bool IsCachedEnemyGroupValid()
	{
		if (m_Group == null)
		{
			return false;
		}
		if (taskNpcData != null && m_Group.UUID != 0L && m_Group.ObjID == TaskDerivedIdUtility.ToLegacyIntId(taskNpcData.createNpcId) && m_Group.GroupID == taskNpcData?.enemiesGroupId && AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(m_Group.UUID) == m_Group)
		{
			return true;
		}
		m_Group = null;
		m_VisibleEnemies.Clear();
		return false;
	}

	private void RemoveTaskEnemyGroup()
	{
		if (m_Group != null)
		{
			long num = taskNpcData?.createNpcId ?? m_Group.ObjID;
			if (m_Group.MaxEnemyCount > 0 && m_Group.IsAllEnemyEntityRemovedOrDead())
			{
				AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskEnemiesAllRemoved, new VarList() < taskId < num);
			}
			AzurWorld.EnemyGroupMgr.RemoveEnemyGroupUnit(m_Group);
			m_VisibleEnemies.Clear();
			m_Group = null;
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

	private void OnSceneLoadStart(EWorldEvent id, VarList args)
	{
		RemoveTaskEnemyGroup();
	}

	private void CreateCheckData()
	{
		bool flag = IsCachedEnemyGroupValid();
		if (OnNpcCreateCheck())
		{
			if (!flag)
			{
				CreateEnemyGroup();
			}
		}
		else if (m_Group != null)
		{
			RemoveTaskEnemyGroup();
		}
	}

	public override void ClearRuntimeForFullReconnect()
	{
		if (m_Group != null)
		{
			RemoveTaskEnemyGroup();
		}
	}
}
