using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Filter;

public class AnyEnemyFilterTargetLogic : BaseFilterTargetLogic
{
	public override bool CheckTarget(EntityHandle entityHandle)
	{
		MonsterEntity entity = entityHandle.GetEntity<MonsterEntity>();
		if (entity == null)
		{
			return false;
		}
		if (BaseFilterTargetLogic.IsOccupied(entity))
		{
			return false;
		}
		return true;
	}
}
