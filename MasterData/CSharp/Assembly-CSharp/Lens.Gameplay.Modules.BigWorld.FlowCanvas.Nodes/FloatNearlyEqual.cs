using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Operators/Floats")]
[Name("Nearly Equal", 0)]
[Description("Float Nearly Equal To")]
public class FloatNearlyEqual : PureFunctionNode<bool, float, float>
{
	[Name("偏差值", 0)]
	public float Epsilon = 0.0001f;

	public override bool Invoke(float a, float b)
	{
		return Mathf.Abs(a - b) < Epsilon;
	}
}
