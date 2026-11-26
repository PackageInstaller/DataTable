using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Name("怪物归巢行为结束", 0)]
[Description("这是个比较专的节点，用于归巢结束后通知怪物组转换状态")]
public class TryEndGroupLosePatience : EntityOneBaseAction
{
	protected override string info => "怪物归巢行为结束";

	protected override bool OnPlay()
	{
		if (entity.entity is MonsterEntity { data: not null } monsterEntity)
		{
			monsterEntity.data.gameplayTagContainer.RemoveTag("Monster.LosePatience");
		}
		return true;
	}
}
