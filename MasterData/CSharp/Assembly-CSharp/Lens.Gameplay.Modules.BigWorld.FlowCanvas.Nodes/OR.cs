using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Operators/Boolean")]
[Description("True if A or B is true")]
public class OR : PureFunctionNode<bool>
{
	private ValueInput<bool> a;

	private ValueInput<bool> b;

	public override bool Invoke()
	{
		if (!a.GetValue())
		{
			return b.GetValue();
		}
		return true;
	}

	protected override void OnRegisterExtraPorts(FlowNode node)
	{
		a = node.AddValueInput<bool>("a");
		b = node.AddValueInput<bool>("b");
	}
}
