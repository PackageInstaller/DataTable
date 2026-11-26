using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Operators/Integers")]
[Description("Integer Round value to closest of interval ( round(value / interval) * interval )")]
public class IntegerSnap : PureFunctionNode<int, int, int>
{
	public override int Invoke(int value, int interval)
	{
		return (int)Mathf.Round(value / interval) * interval;
	}
}
