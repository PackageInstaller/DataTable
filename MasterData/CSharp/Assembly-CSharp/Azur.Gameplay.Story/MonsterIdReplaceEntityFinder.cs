using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Story;

public class MonsterIdReplaceEntityFinder : StoryReplaceAliveEntityFinder
{
	public int monsterId;

	public override EntityHandle GetReplaceTargetEntity()
	{
		MonsterEntity monsterEntity = null;
		foreach (EntityHandle allMonster in EntityManager.GetAllMonsters())
		{
			MonsterEntity entity = allMonster.GetEntity<MonsterEntity>();
			if (entity.data.config.id == monsterId && !entity.IsDisappearing)
			{
				monsterEntity = entity;
				break;
			}
		}
		if (monsterEntity == null)
		{
			return null;
		}
		EntityHandle entity2 = EntityManager.GetEntity(monsterEntity.data.entityId);
		if (!StoryReplaceAliveEntityFinder.IsTargetVisible(entity2))
		{
			return null;
		}
		return entity2;
	}
}
