using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Name("宝箱怪恢复拟态", 0)]
[Description("宝箱怪恢复拟态")]
public class ChestEnemyMimic : CommonOneBaseAction
{
	protected override bool OnPlay()
	{
		if (entity.entity is MonsterEntity monsterEntity)
		{
			if (monsterEntity == null || monsterEntity.data == null || monsterEntity.data.BelongGroup == null)
			{
				return false;
			}
			monsterEntity.data.BelongGroup.ChestEnemyMimic();
		}
		return true;
	}
}
