using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("旋转vector", 0)]
[Category("世界/通用/工具/数学")]
[Description("将向量绕旋转一定角度")]
[ContextDefinedOutputs(new Type[]
{
	typeof(Vector3),
	typeof(float)
})]
public class RotateVector : WorldFlowNode
{
	private ValueInput<Vector3> vector;

	private ValueInput<float> angle;

	private ValueInput<Vector3> axis;

	public override string name => "旋转向量";

	protected override void RegisterPorts()
	{
		vector = AddValueInput<Vector3>("vector");
		angle = AddValueInput<float>("angle").SetDefaultAndSerializedValue(30f);
		axis = AddValueInput<Vector3>("axis").SetDefaultAndSerializedValue(Vector3.up);
		AddValueOutput("result", () => Quaternion.AngleAxis(angle.value, axis.value) * vector.value);
	}
}
