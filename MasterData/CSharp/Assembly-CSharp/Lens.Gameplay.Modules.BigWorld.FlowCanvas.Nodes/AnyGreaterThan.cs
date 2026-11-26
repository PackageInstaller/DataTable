using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Operators/Any")]
[Name(">", 0)]
[Description("Any Greater Than")]
public class AnyGreaterThan : PureFunctionNode<bool, IComparable, IComparable>
{
	public override bool Invoke(IComparable a, IComparable b)
	{
		return a.CompareTo(b) == 1;
	}
}
