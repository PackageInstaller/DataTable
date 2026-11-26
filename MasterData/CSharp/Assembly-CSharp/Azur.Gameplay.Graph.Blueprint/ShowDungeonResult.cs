using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("显示结束界面", 0)]
[Category("世界/副本")]
[Description("显示副本胜利失败界面")]
public class ShowDungeonResult : WorldFlowNode
{
	[Name("副本结果", 0)]
	public BBParameter<bool> dungeonResult;

	protected override void RegisterPorts()
	{
		AddFlowOutput("Out");
		AddFlowInput("In", (Flow f) =>
		{
		});
	}
}
