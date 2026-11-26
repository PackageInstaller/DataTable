using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("曲线采样", 0)]
[Category("Functions/Tweening")]
[Description("根据曲线采样")]
[ContextDefinedOutputs(new Type[] { typeof(EntityHandle) })]
public class SampleCurve : FlowNode
{
	private ValueInput<float> from;

	private ValueInput<float> to;

	private ValueInput<AnimationCurve> curve;

	private ValueInput<float> t;

	private ValueOutput<float> value;

	protected override void RegisterPorts()
	{
		from = AddValueInput<float>("From").SetDefaultAndSerializedValue(0f);
		to = AddValueInput<float>("To").SetDefaultAndSerializedValue(1f);
		curve = AddValueInput<AnimationCurve>("Curve").SetDefaultAndSerializedValue(AnimationCurve.Linear(0f, 0f, 1f, 1f));
		t = AddValueInput<float>("T").SetDefaultAndSerializedValue(0f);
		value = AddValueOutput("Value", () => curve.value.Evaluate(t.value) * (to.value - from.value) + from.value);
	}
}
