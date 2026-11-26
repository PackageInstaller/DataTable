using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.Extractors;

[Category("Variables/Extract")]
[Name("Extract (Vector3)", 0)]
[Description("展开Vector3")]
public class Vector3Extractor : FlowNode
{
	private ValueInput<Vector3> vector3;

	private ValueOutput<float> x;

	private ValueOutput<float> y;

	private ValueOutput<float> z;

	protected override void RegisterPorts()
	{
		vector3 = AddValueInput<Vector3>("Vector3");
		x = AddValueOutput("X", () => vector3.value.x);
		y = AddValueOutput("Y", () => vector3.value.y);
		z = AddValueOutput("Z", () => vector3.value.z);
	}
}
