using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("预加载战斗数据")]
[Name("进入战斗", 0)]
public class PreloadBattle : ActionTask
{
	protected override string info => "刚进入战斗，还没开始战斗";

	protected override void OnExecute()
	{
		EndAction(success: true);
	}

	private void OnPreloadEnd()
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
