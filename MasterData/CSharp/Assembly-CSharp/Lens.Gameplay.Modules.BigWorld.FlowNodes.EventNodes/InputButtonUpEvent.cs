using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;

[Name("Input Button Up", 0)]
[Category("Events/Input")]
[Description("目标Event事件松开时触发")]
public class InputButtonUpEvent : EventNode, IUpdatable, IGraphElement
{
	[ExposeField]
	public EInputEventType inputEventType;

	private FlowOutput o;

	public override string name => $"➥松开{inputEventType}时";

	protected override void RegisterPorts()
	{
		o = AddFlowOutput("Up");
	}

	public void Update()
	{
	}
}
