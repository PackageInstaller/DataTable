using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Filter;

public class SpawnerIdFilterTargetLogic : BaseFilterTargetLogic
{
	public int spawerId { private get; set; }

	public override bool CheckTarget(EntityHandle entityHandle)
	{
		WorldEntity entity = entityHandle.GetEntity<WorldEntity>();
		if (entity == null)
		{
			return false;
		}
		if (BaseFilterTargetLogic.IsOccupied(entity))
		{
			return false;
		}
		if (entity.worldData.worldType == EWorldObjectType.BreakableItem && (!(AzurWorld.worldUnitMgr.GetWorldUnit(entity.worldData.worldUnitId) is BreakableItem breakableItem) || !breakableItem.IsAlive()))
		{
			return false;
		}
		return entity.worldData.spawnerId == spawerId;
	}
}
