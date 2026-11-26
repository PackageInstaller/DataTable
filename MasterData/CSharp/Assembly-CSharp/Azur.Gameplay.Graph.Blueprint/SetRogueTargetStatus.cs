using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("肉鸽目标状态", 0)]
[Category("世界/肉鸽")]
[Description("修改肉鸽内目标状态")]
public class SetRogueTargetStatus : WorldFlowNode
{
	[Name("目标索引", 0)]
	public BBParameter<int> index;

	[Name("目标状态", 0)]
	public EChallengeState state;

	protected override void RegisterPorts()
	{
		FlowOutput o = AddFlowOutput("Out");
		AddFlowInput("In", (Flow f) =>
		{
			o.Call(f);
		});
	}
}
