using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/Common/Action")]
[Description("设置战斗状态机状态")]
[Name("设置战斗状态机状态", 0)]
public class SetBattleFieldFsmState : ActionTask
{
	[Name("设置状态", 0)]
	public EBattleFieldState state;

	protected override string info => "设置战斗状态机状态";

	protected override void OnExecute()
	{
		(entity.GetEntity<AliveEntity>() as IFieldState).SetFieldState(state);
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
