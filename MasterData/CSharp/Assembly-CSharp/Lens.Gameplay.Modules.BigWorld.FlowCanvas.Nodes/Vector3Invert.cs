using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Operators/Vector3")]
[Name("Invert", 0)]
[Description("Vector3 Invert the input ( value = value * -1 )")]
public class Vector3Invert : PureFunctionNode<Vector3, Vector3>
{
	public override Vector3 Invoke(Vector3 value)
	{
		return value * -1f;
	}
}
