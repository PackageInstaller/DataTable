using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("Random Float", 0)]
[Category("Variables/Random")]
[Description("生成一个随机Float")]
[ContextDefinedOutputs(new Type[] { typeof(float) })]
[ContextDefinedInputs(new Type[] { typeof(float) })]
public class RandomFloat : FlowNode
{
	private ValueInput<float> min;

	private ValueInput<float> max;

	private ValueOutput<float> output;

	protected override void RegisterPorts()
	{
		min = AddValueInput<float>("min");
		max = AddValueInput<float>("max");
		output = AddValueOutput("Value", () => UnityEngine.Random.Range(min.value, max.value));
	}
}
