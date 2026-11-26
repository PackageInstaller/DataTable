using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Story;

public class MainControlReplaceEntityFinder : StoryReplaceAliveEntityFinder
{
	public override EntityHandle GetReplaceTargetEntity()
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || !controllingHeroEntity.IsValid())
		{
			return null;
		}
		return EntityManager.GetEntity(controllingHeroEntity.entity.data.entityId);
	}
}
