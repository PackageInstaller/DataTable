using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Operators/Integers")]
[Name("-", 0)]
[Description("Integer Subtract")]
public class IntegerSubtract : PureFunctionNode<int, int, int>
{
	public override int Invoke(int a, int b)
	{
		return a - b;
	}
}
