using ParadoxNotion.Design;

namespace FlowCanvas.Nodes;

[Category("Operators/Floats")]
[Name("<", 0)]
[Description("Float Less Than")]
public class FloatLessThan : PureFunctionNode<bool, float, float>
{
	public override bool Invoke(float a, float b)
	{
		return a < b;
	}
}
