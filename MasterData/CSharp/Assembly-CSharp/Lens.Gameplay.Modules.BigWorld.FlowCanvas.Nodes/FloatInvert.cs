using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Operators/Floats")]
[Name("Invert", 0)]
[Description("Float Invert the input ( value = value * -1 )")]
public class FloatInvert : PureFunctionNode<float, float>
{
	public override float Invoke(float value)
	{
		return value * -1f;
	}
}
