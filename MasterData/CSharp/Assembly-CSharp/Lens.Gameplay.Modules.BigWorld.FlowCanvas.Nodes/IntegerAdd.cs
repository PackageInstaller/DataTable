using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Operators/Integers")]
[Name("+", 0)]
[Description("Integer Add")]
public class IntegerAdd : PureFunctionNode<int, int, int>
{
	public override int Invoke(int a, int b)
	{
		return a + b;
	}
}
