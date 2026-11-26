using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("Clamp", 0)]
[Category("世界/通用/工具/数学")]
[Description("将Value值限制在一个范围内")]
[ContextDefinedOutputs(new Type[] { typeof(float) })]
public class Clamp : WorldFlowNode
{
	private ValueInput<float> Value;

	private ValueInput<float> Min;

	private ValueInput<float> Max;

	protected override void RegisterPorts()
	{
		Value = AddValueInput<float>("Value");
		Min = AddValueInput<float>("Min").SetDefaultAndSerializedValue(0f);
		Max = AddValueInput<float>("Max").SetDefaultAndSerializedValue(1f);
		AddValueOutput("Result", () => Mathf.Clamp(Value.value, Min.value, Max.value));
	}
}
