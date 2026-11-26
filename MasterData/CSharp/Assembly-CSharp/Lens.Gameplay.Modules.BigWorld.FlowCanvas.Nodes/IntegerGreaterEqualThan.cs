using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Operators/Integers")]
[Name("≥", 0)]
[Description("Integer Greater Or Equal Than")]
public class IntegerGreaterEqualThan : PureFunctionNode<bool, int, int>
{
	public override bool Invoke(int a, int b)
	{
		return a >= b;
	}
}
