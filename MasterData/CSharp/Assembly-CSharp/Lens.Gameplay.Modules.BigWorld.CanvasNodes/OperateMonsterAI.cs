using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("激活monsterAI(废弃)")]
[Name("激活monsterAI(废弃)", 0)]
public class OperateMonsterAI : ActionTask
{
	protected override string info => "激活monsterAI(废弃)";

	protected override void OnExecute()
	{
		EndAction(success: true);
	}

	private void OnRevertSceneEnd(BaseDriveArgs args)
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
