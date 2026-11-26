using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.Story;

public class MonsterGroupReplaceEntityFinder : StoryReplaceAliveEntityFinder
{
	public int worldmapId;

	public int monsterGroupIndex;

	public override EntityHandle GetReplaceTargetEntity()
	{
		EnemyGroupUnit enemyGroupUnit = null;
		if (worldmapId != 0)
		{
			enemyGroupUnit = AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(FightObjType.FOMonster, worldmapId);
		}
		return enemyGroupUnit?.GetEnemyUnitByEnemyIndex(monsterGroupIndex)?.Entity;
	}
}
