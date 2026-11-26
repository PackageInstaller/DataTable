using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Operators/Vector3")]
[Name("÷", 0)]
[Description("Vectro3 Divide")]
public class Vector3Divide : PureFunctionNode<Vector3, Vector3, float>
{
	public override Vector3 Invoke(Vector3 a, float b)
	{
		return a / b;
	}
}
