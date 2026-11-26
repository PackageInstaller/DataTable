using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("怪物归巢行为开始", 0)]
[Description("这是个比较专的节点，用于归巢开始时做些特殊处理")]
public class TryStartGroupLosePatience : EntityOneBaseAction
{
	[Name("元素ID", 0)]
	public BBParameter<int> elementId;

	protected override string info => $"怪物归巢行为开始[元素ID:{elementId}]";

	protected override bool OnPlay()
	{
		if (entity.entity is MonsterEntity { data: not null } monsterEntity && monsterEntity.data.BelongUnit != null)
		{
			monsterEntity.data.BelongUnit.AddLosePatienceBackElement(elementId.value);
		}
		return true;
	}
}
