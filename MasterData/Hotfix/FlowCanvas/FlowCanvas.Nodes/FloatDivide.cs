using ParadoxNotion.Design;

namespace FlowCanvas.Nodes;

[Category("Operators/Floats")]
[Name("÷", 0)]
[Description("Float Divide")]
public class FloatDivide : PureFunctionNode<float, float, float>
{
	public override float Invoke(float a, float b)
	{
		return a / b;
	}
}
