using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;

namespace Azur.Gameplay.Graph.BevTree;

[Category("World")]
[Name("检测状态机是否可移动", 0)]
[Description("判断该Entity状态机是否可移动")]
public class CheckEntityFSMCanDo : BaseConditionTask
{
	protected override bool OnCondition()
	{
		return LogicSetter.StateMachinesCanDo(entity?.GetEntity<AliveEntity>());
	}
}
