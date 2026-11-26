using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("恢复大世界编队(禁用)")]
[Name("恢复大世界编队(禁用)", 0)]
public class RevertWorldTeam : ActionTask
{
	protected override string info => "恢复大世界编队(禁用)";

	protected override void OnExecute()
	{
		EndAction(success: true);
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
