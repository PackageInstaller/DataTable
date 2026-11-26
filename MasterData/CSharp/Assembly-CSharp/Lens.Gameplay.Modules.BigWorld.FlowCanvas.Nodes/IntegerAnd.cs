using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Operators/Integers")]
[Name("&", 0)]
[Description("Integer And")]
public class IntegerAnd : PureFunctionNode<int, int, int>
{
	public override int Invoke(int value, int mod)
	{
		return value & mod;
	}
}
