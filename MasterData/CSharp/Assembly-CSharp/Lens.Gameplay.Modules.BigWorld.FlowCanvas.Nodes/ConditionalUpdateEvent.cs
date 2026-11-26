using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("Conditional Event", 0)]
[Category("Events/Other")]
[Description("Checks the condition boolean input per frame and calls outputs when the value has changed")]
public class ConditionalUpdateEvent : EventNode, IUpdatable, IGraphElement
{
	private FlowOutput becameTrue;

	private FlowOutput becameFalse;

	private ValueInput<bool> condition;

	private bool lastState;

	protected override void RegisterPorts()
	{
		becameTrue = AddFlowOutput("Became True");
		becameFalse = AddFlowOutput("Became False");
		condition = AddValueInput<bool>("Condition");
	}

	public void Update()
	{
		if (!condition.value)
		{
			if (lastState)
			{
				becameFalse.Call(default);
				lastState = false;
			}
		}
		else if (!lastState)
		{
			becameTrue.Call(default);
			lastState = true;
		}
	}
}
