using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Story;

public class MountReplaceEntityFinder : StoryReplaceAliveEntityFinder
{
	public override EntityHandle GetReplaceTargetEntity()
	{
		EntityHandle entityHandle = EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data?.mountEntity;
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return null;
		}
		return EntityManager.GetEntity(entityHandle.entity.data.entityId);
	}
}
