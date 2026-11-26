using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Filter;

public class GameplaytagFilterTargetLogic : BaseFilterTargetLogic
{
	public GameplayTag gameplayTag { private get; set; }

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
		return entity.data.config.GetConfigGameplayTag().HasTag(gameplayTag);
	}
}
