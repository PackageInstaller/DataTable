using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("宠物解谜技能按钮是否已激活", 0)]
[Category("世界/解谜")]
[Description("判断宠物解谜技能按钮是否已激活")]
public class CheckPuzzleCanTrigger : WorldFlowNode
{
	private ValueOutput<bool> result;

	protected override void RegisterPorts()
	{
		AddValueOutput("Result", "Value", () => AzurWorld.PuzzleMgr.IsTriggerPuzzle(entity));
	}
}
