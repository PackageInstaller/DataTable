using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;

[Name("Input Axis", 0)]
[Category("Events/Input")]
[Description("当目标输入事件的Axis不为0或上一帧不为0时触发")]
public class InputAxisEvent : EventNode, IUpdatable, IGraphElement
{
	[ExposeField]
	public EInputEventType inputEventType;

	private FlowOutput o;

	private float axis;

	private bool calledLastFrame;

	protected override void RegisterPorts()
	{
		o = AddFlowOutput("Out");
		AddValueOutput("Axis", () => axis);
	}

	public void Update()
	{
		if (axis != 0f)
		{
			o.Call(default);
			calledLastFrame = true;
		}
		if (axis == 0f && calledLastFrame)
		{
			o.Call(default);
			calledLastFrame = false;
		}
	}
}
