using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Task;

public class TaskAOINPC : TaskAOIObject
{
	public TaskNpcOverrideData npdData => m_BaseData as TaskNpcOverrideData;

	public override void CreateEntity()
	{
		base.CreateEntity();
		if (m_entityId == 0 || m_TaskEntity == null)
		{
			m_CreateData.callback = OnNpcCreated;
			m_CreateData.entityType = (EEntityType)m_BaseData.entityType;
			m_entityId = EntityManager.CreateWorldEntity(m_CreateData);
		}
	}

	public override void OnNpcCreated(EntityHandle entity)
	{
		if (entity != null)
		{
			AzurWorld.Instance.SetEntityAttachToNode(entity, "[Node-TaskTarget]");
			m_TaskEntity = entity;
			AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskNpcCreateOver, VarList.Get() < taskId < npdData.createNpcId);
		}
	}

	public override void SetShowOrHide(bool isShow)
	{
		if (m_TaskEntity.entity is AliveEntity)
		{
			EntityManager.SetEntityHide(m_TaskEntity, EEntityHideSource.TaskCreateNpc, !isShow);
		}
	}

	public bool IsEntityCreated()
	{
		return m_TaskEntity != null;
	}
}
