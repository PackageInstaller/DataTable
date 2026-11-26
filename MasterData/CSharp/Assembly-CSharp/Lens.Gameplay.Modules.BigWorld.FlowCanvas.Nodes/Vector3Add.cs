using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Operators/Vector3")]
[Name("+", 0)]
[Description("Vector3 Add")]
public class Vector3Add : PureFunctionNode<Vector3, Vector3, Vector3>
{
	public override Vector3 Invoke(Vector3 a, Vector3 b)
	{
		return a + b;
	}
}
