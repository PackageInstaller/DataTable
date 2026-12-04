using System;
using ParadoxNotion.Design;

namespace FlowCanvas.Nodes;

[Category("Operators/Flags")]
[Name("Invert", 0)]
[Description("Bitwise complement ~ operator")]
public class BitwiseInvert<T> : PureFunctionNode<T, T> where T : Enum
{
	public override T Invoke(T a)
	{
		return (T)(object)(~(int)(object)a);
	}
}
