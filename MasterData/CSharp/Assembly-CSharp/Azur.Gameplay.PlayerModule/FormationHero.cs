using Azur.Gameplay.Core;
using Lens.Framework;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.PlayerModule;

public class FormationHero
{
	public int heroEntityId;

	public int petEntityId;

	public EntityCreateStatus heroEntityCreateStatus;

	public EntityCreateStatus petEntityCreateStatus;

	public HeroCreateData createData = ClassManager.Get<HeroCreateData>();

	public EFormationHeroSwitchStatus heroSwitchStatus;

	public EFormationHeroSwitchStatus petSwitchStatus;

	public bool disable;

	public int index { get; private set; }

	public FormationHero(int index)
	{
		this.index = index;
	}

	public void SetCreateData(HeroCreateData data)
	{
		ClassManager.Free(createData);
		createData = data;
	}

	public void Clear()
	{
		ClearPetEntity();
		ClearHeroEntity();
	}

	public void Dispose()
	{
		ClearPetEntity();
		ClearHeroEntity();
		ClassManager.Free(createData);
		createData = null;
		disable = false;
	}

	internal EntityHandle GetHeroEntity()
	{
		if (heroEntityId != 0 && heroEntityCreateStatus == EntityCreateStatus.Completed)
		{
			EntityHandle entity = EntityManager.GetEntity(heroEntityId);
			if (entity != null && entity.IsValid() && !entity.entity.IsWaitDelete())
			{
				return entity;
			}
		}
		return null;
	}

	internal EntityHandle GetPetEntity()
	{
		if (petEntityId != 0 && petEntityCreateStatus == EntityCreateStatus.Completed)
		{
			EntityHandle entity = EntityManager.GetEntity(petEntityId);
			if (entity != null && entity.IsValid() && !entity.entity.IsWaitDelete())
			{
				return entity;
			}
		}
		return null;
	}

	public void ClearHeroEntity()
	{
		if (heroEntityId != 0)
		{
			LuaShitManager.GetTable("L_PlayerManager").DoAction("disposeCsEntityEnd", heroEntityId);
			AzurWorld.playerMgr.Dispatch(EPlayerEvent.EPlayerOwnedEntityToClear, VarList.Get() < heroEntityId);
			HeroEntity heroEntity = EntityManager.GetEntity(heroEntityId)?.entity as HeroEntity;
			using TransmitTriggerParams transmitTriggerParams = ClassManager.Get<TransmitTriggerParams>();
			transmitTriggerParams.UUID = heroEntity?.data.UUID ?? 0;
			SmartTriggerManager.Trigger(ETriggerType.ExitTeam, transmitTriggerParams);
			EntityManager.RemoveEntityWithEntityId(heroEntityId);
			heroEntityId = 0;
		}
		if (createData == null)
		{
			heroEntityCreateStatus = EntityCreateStatus.Completed;
		}
		else if (createData.heroGuid != 0L || createData.heroConfigId != 0)
		{
			heroEntityCreateStatus = EntityCreateStatus.Waiting;
		}
		else
		{
			heroEntityCreateStatus = EntityCreateStatus.Completed;
		}
		heroSwitchStatus = EFormationHeroSwitchStatus.None;
	}

	public void ClearPetEntity()
	{
		if (petEntityId != 0)
		{
			LuaShitManager.GetTable("L_PlayerManager").DoAction("disposeCsEntityEnd", petEntityId);
			AzurWorld.playerMgr.Dispatch(EPlayerEvent.EPlayerOwnedEntityToClear, VarList.Get() < petEntityId);
			HeroEntity obj = EntityManager.GetEntity(heroEntityId)?.entity as HeroEntity;
			EntityHandle entity = EntityManager.GetEntity(petEntityId);
			obj?.RemovePet(entity);
			using TransmitTriggerParams transmitTriggerParams = ClassManager.Get<TransmitTriggerParams>();
			transmitTriggerParams.UUID = (entity?.GetEntity<PetEntity>())?.data.UUID ?? 0;
			SmartTriggerManager.Trigger(ETriggerType.ExitTeam, transmitTriggerParams);
			EntityManager.RemoveEntityWithEntityId(petEntityId);
			petEntityId = 0;
		}
		if (createData == null)
		{
			petEntityCreateStatus = EntityCreateStatus.Completed;
		}
		else if (createData.petGuid != 0L || createData.petConfigId != 0)
		{
			petEntityCreateStatus = EntityCreateStatus.Waiting;
		}
		else
		{
			petEntityCreateStatus = EntityCreateStatus.Completed;
		}
		petSwitchStatus = EFormationHeroSwitchStatus.None;
	}
}
