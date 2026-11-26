using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskAOIObject : IClass
{
	protected int m_entityId;

	protected EntityHandle m_TaskEntity;

	protected Vector3 m_AOICachePos;

	protected WorldEntityCreationData m_CreateData;

	protected TaskBaseOverrideData m_BaseData;

	public int taskId { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void OnReset()
	{
		EntityManager.RemoveEntityWithEntityId(m_entityId);
		m_entityId = 0;
		m_AOICachePos = Vector3.zero;
		m_CreateData = default;
		m_BaseData = null;
		taskId = 0;
	}

	public virtual int GetEntityId()
	{
		return m_entityId;
	}

	public void SetCreationData(TaskBaseOverrideData baseData, WorldEntityCreationData data)
	{
		m_CreateData = data;
		m_BaseData = baseData;
	}

	public virtual void CreateEntity()
	{
	}

	public virtual void DestroyEntity()
	{
		EntityManager.RemoveEntityWithEntityId(m_entityId);
		m_TaskEntity = null;
		m_entityId = 0;
	}

	public virtual void OnNpcCreated(EntityHandle entity)
	{
	}

	public virtual void SetShowOrHide(bool isShow)
	{
	}
}
