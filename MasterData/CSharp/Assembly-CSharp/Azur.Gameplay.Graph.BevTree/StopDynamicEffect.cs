using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Category("Effect")]
[Name("销毁特效", 0)]
[Description("通过唯一id销毁特效")]
public class StopDynamicEffect : ActionTask
{
	[Name("特效唯一id", 0)]
	public BBParameter<int> effectRid;

	protected override void OnExecute()
	{
		MJLog.LogError("lua 特效模块已去除，请修改此行为树节点");
		EndAction();
	}
}
