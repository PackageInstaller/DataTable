using System;
using ParadoxNotion.Design;

namespace FlowCanvas.Nodes;

[Category("Operators/Flags")]
[Name("OR", 0)]
[Description("Bitwise logical OR | operator")]
public class BitwiseOr<T> : PureFunctionNode<T, T, T> where T : Enum
{
	public override T Invoke(T a, T b)
	{
		return (T)(object)((int)(object)a | (int)(object)b);
	}
}
