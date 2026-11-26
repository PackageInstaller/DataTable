using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;

[Name("Input Button Pressed", 0)]
[Category("Events/Input")]
[Description("目标Event事件按住时触发")]
public class InputButtonPressedEvent : EventNode, IUpdatable, IGraphElement
{
	[ExposeField]
	public EInputEventType inputEventType;

	private FlowOutput o;

	public override string name => $"➥按住{inputEventType}时";

	protected override void RegisterPorts()
	{
		o = AddFlowOutput("Pressed");
	}

	public void Update()
	{
	}
}
