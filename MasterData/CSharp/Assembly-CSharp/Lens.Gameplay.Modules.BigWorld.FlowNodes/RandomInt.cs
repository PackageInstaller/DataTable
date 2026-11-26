using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("Random Int", 0)]
[Category("Variables/Random")]
[Description("生成一个随机Int，不包含最大值")]
[ContextDefinedOutputs(new Type[] { typeof(int) })]
[ContextDefinedInputs(new Type[] { typeof(int) })]
public class RandomInt : FlowNode
{
	private ValueInput<int> min;

	private ValueInput<int> max;

	private ValueOutput<int> output;

	protected override void RegisterPorts()
	{
		min = AddValueInput<int>("min");
		max = AddValueInput<int>("max");
		output = AddValueOutput("Value", () => UnityEngine.Random.Range(min.value, max.value));
	}
}
