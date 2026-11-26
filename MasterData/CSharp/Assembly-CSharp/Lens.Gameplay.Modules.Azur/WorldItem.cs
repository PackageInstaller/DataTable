using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.World.Service.Map;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItem : WorldObject
{
	private EntityHandle m_EntityHandle;

	private int _entityId;

	public WorldItemEntity ItemEntity => m_EntityHandle.GetEntity<WorldItemEntity>();

	protected override bool AttachDefaultEntity()
	{
		WorldEntityCreationData defaultEntityCreationData = GetDefaultEntityCreationData();
		EEntityType eEntityType = WorldHelper.GetEntityTypeByWorldType(ObjectType);
		if (eEntityType == EEntityType.None)
		{
			eEntityType = EEntityType.WorldItem;
		}
		defaultEntityCreationData.entityType = eEntityType;
		defaultEntityCreationData.callback = OnItemEntityCreated;
		_entityId = EntityManager.CreateWorldEntity(defaultEntityCreationData);
		return true;
	}

	protected override void DetachEntity()
	{
		if (_entityId != 0)
		{
			m_EntityHandle = null;
			EntityManager.RemoveEntityWithEntityId(_entityId);
			_entityId = 0;
		}
	}

	protected virtual void OnItemEntityCreated(EntityHandle entityHandle)
	{
		m_EntityHandle = entityHandle;
		AzurWorld.Instance.SetEntityAttachToNode(m_EntityHandle, "[Node-Item]");
		VarList varList = VarList.Get();
		varList.AddInt(WorldId);
		varList.AddInt((int)ObjectType);
		varList.AddObject(m_EntityHandle);
		EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.DefaultEntityCreated, varList);
		AzurWorld.InteractMgr.TryAddModelTipsAction(m_EntityHandle);
	}

	public override AliveEntity GetDefaultEntity()
	{
		return ItemEntity;
	}

	public override Vector3 GetCurrentPos()
	{
		if (ItemEntity != null)
		{
			return ItemEntity.transform.position;
		}
		return base.GetCurrentPos();
	}

	public override void RefreshStateData(ObjectServerData serverData)
	{
		base.RefreshStateData(serverData);
		if (serverData.complete)
		{
			OnItemComplete();
		}
	}

	protected override void SyncStateData(ObjectServerData serverData)
	{
		base.SyncStateData(serverData);
		if (serverData.complete)
		{
			OnItemComplete();
		}
	}

	protected virtual void OnItemComplete()
	{
		AzurWorld.InteractMgr.TryRemoveWorldInteractComponent(m_EntityHandle);
	}

	public override int GetEntityId()
	{
		return _entityId;
	}
}
