using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.PlayerModule;

public class OtherPlayerFormationHero
{
	public uint playerId;

	public ulong heroGuid;

	public int heroEntityId;

	public int petEntityId;

	public EntityCreateStatus heroEntityCreateStatus;

	public EntityCreateStatus petEntityCreateStatus;

	public HeroCreateData createData = new HeroCreateData();

	public InjectData.ChampionFormationData champData;

	public ulong HeroGuid;

	public ulong PetGuid;

	public bool IsLoading;

	public bool Backstage;

	public OtherPlayerFormationHero(uint pid, ulong heroGuid)
	{
		playerId = pid;
		this.heroGuid = heroGuid;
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
		createData.OnReset();
		createData = null;
	}

	public void ClearHeroEntity()
	{
		if (heroEntityId != 0)
		{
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
	}

	public void ClearPetEntity()
	{
		if (petEntityId != 0)
		{
			HeroEntity obj = EntityManager.GetEntity(heroEntityId)?.entity as HeroEntity;
			EntityHandle entity = EntityManager.GetEntity(petEntityId);
			obj?.RemovePet(entity);
			entity?.GetEntity<PetEntity>();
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
}
