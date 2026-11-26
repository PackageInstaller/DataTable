using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Operators/Vector3")]
[Name("≠", 0)]
[Description("Vector3 Not Equal To")]
public class Vector3NotEqual : PureFunctionNode<bool, Vector3, Vector3>
{
	public override bool Invoke(Vector3 a, Vector3 b)
	{
		return a != b;
	}
}
