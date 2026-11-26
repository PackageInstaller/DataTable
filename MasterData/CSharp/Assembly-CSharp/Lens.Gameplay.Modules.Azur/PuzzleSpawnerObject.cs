using System;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class PuzzleSpawnerObject : IClass, IGraphTarget, IDynamicContent, IWorldInstanceCreatedCallback
{
	public bool isWorldGoItem;

	public int instanceId;

	private Transform m_Parent;

	private Action<PuzzleSpawnerObject> m_Callback;

	private IWorldInstanceCreatedCallback m_UpstreamCreatedCallback;

	public int id { get; private set; }

	public int ContainerObjId { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public EntityHandle entity { get; private set; }

	public int entityId { get; private set; }

	public void Create(int spawnerId, int containerId, WorldInstanceCreationData creationData, Transform parent, Action<PuzzleSpawnerObject> callback = null)
	{
		if (entityId == 0 && !(TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId) == null))
		{
			id = spawnerId;
			ContainerObjId = containerId;
			m_Parent = parent;
			m_Callback = callback;
			creationData.dynamic = true;
			creationData.disableGraphAutoStart = true;
			m_UpstreamCreatedCallback = creationData.callback;
			creationData.callback = this;
			if (!isWorldGoItem)
			{
				entityId = EntityManager.CreateWorldEntity(creationData);
			}
			else
			{
				AzurWorld.WorldInstanceMgr.TryReusePooledInstance<WorldInstance>(creationData, out instanceId);
			}
		}
	}

	public void OnReset()
	{
		if (entityId != 0)
		{
			EntityManager.RemoveEntityWithEntityId(entityId);
			entityId = 0;
		}
		if (instanceId > 0)
		{
			AzurWorld.WorldInstanceMgr.DestroyInstance(instanceId);
		}
		entity = null;
		id = 0;
		instanceId = 0;
		m_UpstreamCreatedCallback = null;
		ContainerObjId = 0;
		isWorldGoItem = false;
		m_Parent = null;
		m_Callback = null;
	}

	void IWorldInstanceCreatedCallback.OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		m_UpstreamCreatedCallback?.OnWorldInstanceCreated(worldInstance);
		OnEntityCreated(worldInstance);
	}

	private void OnEntityCreated(IWorldInstance worldInstance)
	{
		if (worldInstance is WorldInstance worldInstance2)
		{
			if (worldInstance2.worldInstanceId != instanceId)
			{
				return;
			}
			worldInstance2.transform.name = StringTool.Format("{0}-{1}", worldInstance2.transform.name, id);
			worldInstance2.transform.SetParent(m_Parent);
		}
		else
		{
			if (worldInstance is WorldItemEntity worldItemEntity)
			{
				entity = EntityManager.GetEntity(worldItemEntity.data.entityId);
			}
			if (entity == null)
			{
				return;
			}
			entity.entity.transform.name = StringTool.Format("{0}-{1}", entity.entity.transform.name, id);
			entity.entity.transform.SetParent(m_Parent);
			using BindGraphTargetArgs bindGraphTargetArgs = ClassManager.Get<BindGraphTargetArgs>();
			bindGraphTargetArgs.target = this;
			entity.entity.Transmit(ETransmitType.BindGraphTarget, bindGraphTargetArgs);
			GraphOwnerOperateData graphOwnerOperateData = ClassManager.Get<GraphOwnerOperateData>();
			graphOwnerOperateData.operateType = GraphOwnerOperateData.OperateType.Start;
			graphOwnerOperateData.graphOwnerType = GraphOwnerOperateData.GraphOwnerType.flow;
			entity.entity.Transmit(ETransmitType.GraphOwnerOperate, graphOwnerOperateData);
			ClassManager.Free(graphOwnerOperateData);
			graphOwnerOperateData = ClassManager.Get<GraphOwnerOperateData>();
			graphOwnerOperateData.operateType = GraphOwnerOperateData.OperateType.Start;
			graphOwnerOperateData.graphOwnerType = GraphOwnerOperateData.GraphOwnerType.behaviourTree;
			entity.entity.Transmit(ETransmitType.GraphOwnerOperate, graphOwnerOperateData);
			ClassManager.Free(graphOwnerOperateData);
			if (!entity.entity.data.transform.gameObject.activeSelf)
			{
				entity.entity.data.transform.gameObject.SetActive(value: true);
			}
		}
		m_Callback?.Invoke(this);
	}

	public WorldInstance GetWorldInstance()
	{
		AzurWorld.WorldInstanceMgr.TryGetWorldInstance<WorldInstance>(instanceId, out var instanceComp);
		return instanceComp;
	}

	public WorldItemEntity GetWorldItemEntity()
	{
		return entity.GetEntity<WorldItemEntity>();
	}

	public T GetTarget<T>() where T : class, IGraphTarget
	{
		return this as T;
	}

	public bool IsValid()
	{
		if (id != 0)
		{
			if (entityId <= 0)
			{
				return instanceId > 0;
			}
			return true;
		}
		return false;
	}

	public bool TryRecycleInstanceToPool()
	{
		if (instanceId > 0 && isWorldGoItem && AzurWorld.WorldInstanceMgr.RecycleInstance(instanceId))
		{
			instanceId = 0;
			return true;
		}
		return false;
	}

	public override string ToString()
	{
		if (!IsValid())
		{
			return "[INVALID]";
		}
		return $"PuzzleSpawnerObject {id}-{entityId}";
	}
}
