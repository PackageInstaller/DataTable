using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("DeltaTime", 0)]
[Category("Variables")]
[Description("DeltaTime")]
[ContextDefinedOutputs(new Type[] { typeof(float) })]
[ContextDefinedInputs(new Type[] { typeof(float) })]
public class DeltaTime : FlowNode
{
	private ValueOutput<float> output;

	protected override void RegisterPorts()
	{
		output = AddValueOutput("Value", () => entity.entity.deltaTimeFrame);
	}
}
