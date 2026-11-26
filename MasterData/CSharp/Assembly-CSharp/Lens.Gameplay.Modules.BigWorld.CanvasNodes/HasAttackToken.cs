using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity")]
[Name("持有进攻Token", 0)]
[Description("检查单位是否持有进攻Token")]
public class HasAttackToken : ConditionTask
{
	protected override bool OnCheck()
	{
		return entity.GetEntity<AliveEntity>().data.aiProperty.hasAttackToken;
	}
}
