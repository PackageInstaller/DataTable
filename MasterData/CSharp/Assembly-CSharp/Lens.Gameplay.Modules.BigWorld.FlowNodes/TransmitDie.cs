using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("发送死亡事件", 0)]
[Description("发送死亡事件")]
public class TransmitDie : FlowControlNode
{
	protected override void RegisterPorts()
	{
		AddFlowInput("In", (Flow f) =>
		{
			flowGraph.Stop();
			aliveEntity.data.summonProperty.summonAgent.DieWithBluePrint();
		});
	}
}
