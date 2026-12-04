using System;
using ParadoxNotion.Design;

namespace FlowCanvas.Nodes;

[Category("Operators/Flags")]
[Name("AND", 0)]
[Description("Bitwise logical AND & operator")]
public class BitwiseAnd<T> : PureFunctionNode<T, T, T> where T : Enum
{
	public override T Invoke(T a, T b)
	{
		return (T)(object)((int)(object)a & (int)(object)b);
	}
}
