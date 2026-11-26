using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/Common/Action")]
[Description("设置战斗流程Id")]
[Name("设置战斗流程Id", 0)]
public class SetBattleId : ActionTask
{
	[Name("战斗流程Id", 0)]
	public int battleId;

	[Name("设置战斗流程Id", 0)]
	public BBParameter<int> boradBattleId;

	protected override string info => "设置战斗流程Id";

	protected override void OnExecute()
	{
		boradBattleId.value = battleId;
		EndAction();
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
