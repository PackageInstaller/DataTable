using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Operators/Floats")]
[Name("-", 0)]
[Description("Float Subtract")]
public class FloatSubtract : PureFunctionNode<float, float, float>
{
	public override float Invoke(float a, float b)
	{
		return a - b;
	}
}
