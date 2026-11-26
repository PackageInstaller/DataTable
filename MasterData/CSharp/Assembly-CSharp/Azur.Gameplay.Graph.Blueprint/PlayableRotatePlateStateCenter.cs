using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("03fcfc")]
[Name("龙人转盘 状态中心", 0)]
[Category("WorldNodes/Functions/通用玩法")]
[Description("状态控制")]
public class PlayableRotatePlateStateCenter : FlowNode
{
	[Name("玩法状态", 0)]
	public BBParameter<RotatePlateData> rotatePlateData;

	protected override void RegisterPorts()
	{
		ValueInput<bool> isFlowing = AddValueInput<bool>("isFlowing");
		FlowOutput o = AddFlowOutput("out");
		AddFlowInput("In", (Flow f) =>
		{
			rotatePlateData.value.isFlowing = isFlowing.value;
			o.Call(f);
		});
	}
}
