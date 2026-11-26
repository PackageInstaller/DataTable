using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Operators/Floats")]
[Name("%", 0)]
[Description("Float Modulo")]
public class FloatModulo : PureFunctionNode<float, float, float>
{
	public override float Invoke(float value, float mod)
	{
		return value % mod;
	}
}
