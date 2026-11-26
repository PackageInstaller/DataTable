using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.PlayerModule;

public class PlayerTransformKiBo
{
	public ulong guid;

	public int configId;

	public int level;

	public bool useServerHpLogic;

	public int entityId;

	public EntityCreateStatus entityCreateStatus;

	public void Clear()
	{
		guid = 0uL;
		configId = 0;
		level = 0;
		useServerHpLogic = false;
		ClearEntity();
	}

	public EntityHandle GetEntity()
	{
		if (entityId != 0 && entityCreateStatus == EntityCreateStatus.Completed)
		{
			EntityHandle entity = EntityManager.GetEntity(entityId);
			if (entity != null)
			{
				return entity;
			}
		}
		return null;
	}

	public void ClearEntity()
	{
		if (entityId != 0)
		{
			LuaShitManager.GetTable("L_PlayerManager").DoAction("disposeCsEntityEnd", entityId);
			AzurWorld.positionMgr.CleanupTrackedEntity(entityId);
			EntityManager.RemoveEntityWithEntityId(entityId);
			entityId = 0;
		}
		if (guid != 0L || configId != 0)
		{
			entityCreateStatus = EntityCreateStatus.Waiting;
		}
		else
		{
			entityCreateStatus = EntityCreateStatus.Completed;
		}
	}
}
