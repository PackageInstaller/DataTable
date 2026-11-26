using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.Constructors;

[Category("Variables/Construct")]
[Name("Constructor (Vector3)", 0)]
[Description("构建Vector3")]
public class Vector3Constructor : FlowNode
{
	private ValueOutput vector3;

	private ValueInput<float> x;

	private ValueInput<float> y;

	private ValueInput<float> z;

	protected override void RegisterPorts()
	{
		x = AddValueInput<float>("X");
		y = AddValueInput<float>("Y");
		z = AddValueInput<float>("Z");
		vector3 = AddValueOutput("Vector3", () => new Vector3(x.value, y.value, z.value));
	}
}
