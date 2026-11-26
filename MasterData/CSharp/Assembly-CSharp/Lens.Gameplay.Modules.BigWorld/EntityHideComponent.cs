using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.World.Service.Map;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class EntityHideComponent : IEntityHide, IEntityManagerComponent
{
	private IEntityHideDataOperate m_DataOperate;

	private HashSet<int> m_HidingEntitySet = new HashSet<int>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public EEntityManagerComponentType GetComponentType()
	{
		return EEntityManagerComponentType.EntityHide;
	}

	public void OnReset()
	{
		Stop();
	}

	public void Init(IEntityDataManager data)
	{
		IDataOperate dataOperate = data.GetDataOperate<EntityHideData>();
		if (dataOperate is IEntityHideDataOperate)
		{
			m_DataOperate = dataOperate as IEntityHideDataOperate;
		}
		AddEvent();
	}

	private void AddEvent()
	{
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.DefaultEntityCreated, OnEntityCreate);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.OnGroupMonsterCreated, OnMonsterEntityCreate);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.ServerDataSync, OnEntityServerDataSync);
		EntityManager.AddOnEntityDeadHandler(EntityDead);
		EntityManager.AddEntityOnRemoveHandler(EntityRemove);
	}

	private void RemoveEvent()
	{
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.DefaultEntityCreated, OnEntityCreate);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.OnGroupMonsterCreated, OnMonsterEntityCreate);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.ServerDataSync, OnEntityServerDataSync);
		EntityManager.RemoveOnEntityDeadHandler(EntityDead);
		EntityManager.RemoveEntityOnRemoveHandler(EntityRemove);
	}

	public void Start()
	{
	}

	public void Update(float deltaTime)
	{
	}

	public void Stop()
	{
		m_DataOperate = null;
		RemoveEvent();
	}

	public bool IsEntityHide(EntityHandle entity)
	{
		if (entity == null)
		{
			return false;
		}
		if (!(entity.entity is WorldEntity worldEntity))
		{
			return m_DataOperate.GetAliveEntityHide(entity.entity.data.entityId) != 0;
		}
		if (entity.entity is MonsterEntity monsterEntity)
		{
			return m_DataOperate.GetMonsterHide(monsterEntity.worldData.worldId, monsterEntity.data.UUID) != 0;
		}
		return m_DataOperate.GetWorldMapHide(worldEntity.worldData.worldId, worldEntity.worldData.worldMapId) != 0;
	}

	public void SetEntityHide(EntityHandle entity, EEntityHideSource source, bool hide, float duration = 0f)
	{
		if (entity.IsValid())
		{
			if (source == EEntityHideSource.TaskCreateNpc || source == EEntityHideSource.TaskAirWallNpc || source == EEntityHideSource.TaskAzurWorldNode)
			{
				SetTypeEntityHide(entity, source, hide, duration);
				return;
			}
			if (!(entity.entity is WorldEntity worldEntity))
			{
				SetAliveEntityHide(entity, source, hide, duration);
				return;
			}
			if (entity.entity is MonsterEntity)
			{
				SetMonsterEntityHide(entity, source, hide, duration);
				return;
			}
			int worldId = worldEntity.worldData.worldId;
			int worldMapId = worldEntity.worldData.worldMapId;
			int worldMapHide = m_DataOperate.GetWorldMapHide(worldId, worldMapId);
			int num = 1 << (int)source;
			worldMapHide = ((!hide) ? (worldMapHide & ~num) : (worldMapHide | num));
			m_DataOperate.SetWorldMapHide(worldId, worldMapId, worldMapHide);
			InteralSetEntityActive(entity, worldMapHide == 0, duration);
		}
	}

	public bool GetEntityHide(EntityHandle entity)
	{
		if (entity == null)
		{
			return false;
		}
		if (!(entity.entity is WorldEntity worldEntity))
		{
			return false;
		}
		int cityId = worldEntity.worldData.GetWorldObjConfig().cityId;
		int id = worldEntity.worldData.GetWorldObjConfig().id;
		return m_DataOperate.GetWorldMapHide(cityId, id) != 0;
	}

	public void ClearEntityHide(EntityHandle entity)
	{
		if (entity != null && entity.entity is WorldEntity worldEntity)
		{
			int cityId = worldEntity.worldData.GetWorldObjConfig().cityId;
			int id = worldEntity.worldData.GetWorldObjConfig().id;
			m_DataOperate.SetWorldMapHide(cityId, id, 0);
		}
	}

	public void ClearEntityHideToMapIdAndWorldMapId(int mapId, int worldMapId)
	{
		m_DataOperate.SetWorldMapHide(mapId, worldMapId, 0);
	}

	private void OnEntityCreate(EWorldObjectEvent id, VarList args)
	{
		if (args.GetObject(2) is EntityHandle entityHandle)
		{
			int cityId = entityHandle.GetEntity<WorldEntity>().worldData.GetWorldObjConfig().cityId;
			int id2 = entityHandle.GetEntity<WorldEntity>().worldData.GetWorldObjConfig().id;
			int worldMapHide = m_DataOperate.GetWorldMapHide(cityId, id2);
			InteralSetEntityActive(entityHandle, worldMapHide == 0);
		}
	}

	private void OnMonsterEntityCreate(EWorldObjectEvent id, VarList args)
	{
		EntityHandle entity = EntityManager.GetEntity(args.GetInt(1));
		if (entity != null)
		{
			EnemyGroupUnit belongGroup = entity.GetEntity<MonsterEntity>().data.BelongGroup;
			if (belongGroup != null)
			{
				int worldID = belongGroup.WorldID;
				ulong uUID = entity.GetEntity<WorldEntity>().data.UUID;
				int monsterHide = m_DataOperate.GetMonsterHide(worldID, uUID);
				InteralSetEntityActive(entity, monsterHide == 0);
			}
		}
	}

	private void OnEntityServerDataSync(EWorldObjectEvent id, VarList args)
	{
		int worldMapId = args.GetInt(0);
		if (args.GetObject(1) is ObjectServerData { active: false } objectServerData)
		{
			m_DataOperate.SetWorldMapHide(objectServerData.mapId, worldMapId, 0);
		}
	}

	public bool GetMonsterEntityHide(EntityHandle entity)
	{
		if (!(entity.entity is MonsterEntity monsterEntity))
		{
			return false;
		}
		ulong uUID = monsterEntity.data.UUID;
		int worldId = monsterEntity.worldData.worldId;
		return m_DataOperate.GetMonsterHide(worldId, uUID) != 0;
	}

	public void SetMonsterEntityHide(EntityHandle entity, EEntityHideSource source, bool hide, float duration = 0f)
	{
		if (entity.entity is MonsterEntity monsterEntity)
		{
			ulong uUID = monsterEntity.data.UUID;
			int worldId = monsterEntity.worldData.worldId;
			int monsterHide = m_DataOperate.GetMonsterHide(worldId, uUID);
			int num = 1 << (int)source;
			monsterHide = ((!hide) ? (monsterHide & ~num) : (monsterHide | num));
			m_DataOperate.SetMonsterHide(worldId, uUID, monsterHide);
			InteralSetEntityActive(entity, monsterHide == 0, duration);
		}
	}

	public void SetTypeEntityHide(EntityHandle entity, EEntityHideSource source, bool hide, float duration = 0f)
	{
		int aliveEntityHide = m_DataOperate.GetAliveEntityHide(entity.entity.data.entityId);
		int num = 1 << (int)source;
		aliveEntityHide = ((!hide) ? (aliveEntityHide & ~num) : (aliveEntityHide | num));
		m_DataOperate.SetAliveEntityHide(entity.entity.data.entityId, aliveEntityHide);
		InteralSetEntityActive(entity, aliveEntityHide == 0, duration);
	}

	public void SetAliveEntityHide(EntityHandle entity, EEntityHideSource source, bool hide, float duration = 0f)
	{
	}

	public void ClearMonsterEntityHide(EntityHandle entity)
	{
		if (entity.entity is MonsterEntity monsterEntity)
		{
			ulong uUID = monsterEntity.data.UUID;
			int worldId = monsterEntity.worldData.worldId;
			m_DataOperate.SetMonsterHide(worldId, uUID, 0);
		}
	}

	private void EntityDead(EntityHandle entity)
	{
		if (entity.IsValid())
		{
			m_DataOperate.SetAliveEntityHide(entity.entity.data.entityId, 0);
			m_HidingEntitySet.Remove(entity.entity.data.entityId);
			if (entity.entity is MonsterEntity monsterEntity)
			{
				ulong uUID = monsterEntity.data.UUID;
				int worldId = monsterEntity.worldData.worldId;
				m_DataOperate.SetMonsterHide(worldId, uUID, 0);
			}
		}
	}

	private void EntityRemove(EntityHandle entity)
	{
		if (entity != null)
		{
			m_DataOperate.SetAliveEntityHide(entity.entity.data.entityId, 0);
			m_HidingEntitySet.Remove(entity.entity.data.entityId);
		}
	}

	private void InteralSetEntityActive(EntityHandle entity, bool isActive, float duration = 0f)
	{
	}
}
