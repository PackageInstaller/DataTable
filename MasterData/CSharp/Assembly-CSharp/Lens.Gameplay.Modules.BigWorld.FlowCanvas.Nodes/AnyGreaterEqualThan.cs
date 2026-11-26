using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Operators/Any")]
[Name("≥", 0)]
[Description("Any Greater Or Equal Than")]
public class AnyGreaterEqualThan : PureFunctionNode<bool, IComparable, IComparable>
{
	public override bool Invoke(IComparable a, IComparable b)
	{
		if (a.CompareTo(b) != 1)
		{
			return object.Equals(a, b);
		}
		return true;
	}
}
