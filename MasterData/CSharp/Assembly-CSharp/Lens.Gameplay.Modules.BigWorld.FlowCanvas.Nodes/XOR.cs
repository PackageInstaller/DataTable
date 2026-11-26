using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Operators/Boolean")]
[Description("True if A or B is true, but not both")]
public class XOR : PureFunctionNode<bool>
{
	private ValueInput<bool> a;

	private ValueInput<bool> b;

	public override bool Invoke()
	{
		bool value = a.GetValue();
		bool value2 = b.GetValue();
		if (value | value2)
		{
			return value != value2;
		}
		return false;
	}

	protected override void OnRegisterExtraPorts(FlowNode node)
	{
		a = node.AddValueInput<bool>("a");
		b = node.AddValueInput<bool>("b");
	}
}
