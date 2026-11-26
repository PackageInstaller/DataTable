using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using XLua;

namespace Azur.Gameplay.PlayerModule;

public class SandTableComponent : MyPlayerComponent
{
	private Dictionary<int, int> m_entityIdDic = new Dictionary<int, int>();

	private int m_MainControlIndex;

	private PetManager m_PetMgr => AzurWorld.petMgr;

	private HeroManager m_HeroMgr => AzurWorld.heroMgr;

	protected override void OnDispose()
	{
		foreach (KeyValuePair<int, int> item in m_entityIdDic)
		{
			AzurWorld.positionMgr.CleanupTrackedEntity(item.Value);
			AzurWorld.positionMgr.CleanupTrackedEntity(item.Key);
			EntityManager.RemoveEntityWithEntityId(item.Value);
			EntityManager.RemoveEntityWithEntityId(item.Key);
		}
		m_entityIdDic.Clear();
		base.OnDispose();
	}

	public int CreateHeroEntity(HeroCreateData createData, Action<EntityHandle> callback)
	{
		return m_HeroMgr.CreateHeroEntity(createData, (EntityHandle handle) =>
		{
			Entity entity = handle.entity;
			if (m_PlayerUnit == null)
			{
				LuaTable table = LuaShitManager.GetTable("L_PlayerManager");
				if (entity != null)
				{
					table.DoAction("disposeCsEntityEnd", entity.data.entityId);
					AzurWorld.positionMgr.CleanupTrackedEntity(entity.data.entityId);
					EntityManager.RemoveEntityWithEntityId(entity.data.entityId);
				}
				callback?.Invoke(null);
			}
			else
			{
				entity.state.ChangeState(EFsmStateType.Idle);
				AzurWorld.Instance.SetEntityAttachToNode(handle, "[Node-Player]");
				m_PlayerData.playerEntity.GetEntity<PlayerEntity>().AddChild(handle);
				EntityManager.CreatePetData createData2 = default;
				if (createData.petGuid != 0L)
				{
					createData2 = PlayerHelper.GetPetCreateDataByGuid(createData.petGuid, createData.position, createData.rotation);
				}
				else if (createData.petConfigId != 0)
				{
					createData2 = PlayerHelper.GetPetCreateDataByConfigId(createData.petConfigId, createData.position, createData.rotation);
					createData2.heroId = createData.heroConfigId;
				}
				m_entityIdDic.TryAdd(entity.data.entityId, 0);
				LuaShitManager.GetTable("L_PlayerManager").DoAction("createCsEntityEnd", entity.data.entityId, 1);
				if (createData.petGuid == 0L && createData.petConfigId == 0)
				{
					callback?.Invoke(handle);
				}
				else
				{
					CreatePetEntity(createData2, (EntityHandle petEntityHandle) =>
					{
						m_entityIdDic.TryAdd(entity.data.entityId, petEntityHandle.entity.data.entityId);
						HeroEntity entity2 = handle.GetEntity<HeroEntity>();
						PetEntity entity3 = petEntityHandle.GetEntity<PetEntity>();
						entity2.data.SetPetEntity(petEntityHandle);
						entity3.SetHeroEntity(handle);
						callback?.Invoke(handle);
					});
				}
			}
		});
	}

	public int CreatePetEntity(EntityManager.CreatePetData createData, Action<EntityHandle> callback)
	{
		return m_PetMgr.CreatePetEntity(createData, (EntityHandle petEntity) =>
		{
			AzurWorld.Instance.SetEntityAttachToNode(petEntity, "[World-PlayerPetNode]");
			callback?.Invoke(petEntity);
			LuaShitManager.GetTable("L_PlayerManager").DoAction("createCsEntityEnd", petEntity.entity.data.entityId, 2);
		});
	}

	public void SetEntityMainControl(int entityId)
	{
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(entityId);
		if (aliveEntity != null)
		{
			if (aliveEntity.entity.data.entityType == EEntityType.Pet)
			{
				EntityManager.MainPlayer.GetEntity<PlayerEntity>().AddControllable(aliveEntity);
				aliveEntity.GetEntity<PlayerEntity>().data.controlProperty.SetMovementDirectionType(EMovementDirectionType.Rocker);
				aliveEntity.GetEntity<PlayerEntity>().RemoveAI();
			}
			m_PlayerData.mainControlType = EPlayerMainControlType.SandTable;
			m_PlayerData.mainControlEntityId = entityId;
		}
	}

	public void SetEntityVisible(int entityId, bool isShow)
	{
		AzurWorld.visbleMgr.SetEntityVisible(isShow, entityId, EEntityHideSource.PlayerUnit);
		m_entityIdDic.TryGetValue(entityId, out var value);
		if (value > 0)
		{
			AzurWorld.visbleMgr.SetEntityVisible(isShow, entityId, EEntityHideSource.PlayerUnit);
		}
	}

	public void RemoveHeroEntity(int entityId)
	{
		if (m_entityIdDic.TryGetValue(entityId, out var value))
		{
			LuaShitManager.GetTable("L_PlayerManager").DoAction("disposeCsEntityEnd", entityId);
			EntityManager.RemoveEntityWithEntityId(entityId);
			if (value > 0)
			{
				EntityManager.RemoveEntityWithEntityId(value);
			}
		}
	}
}
