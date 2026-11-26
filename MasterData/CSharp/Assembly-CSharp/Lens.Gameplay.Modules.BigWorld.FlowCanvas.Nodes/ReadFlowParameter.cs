using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("Read Flow Param", 0)]
[Category("Variables/Flow")]
[Description("Reads a named parameter from the incomming Flow and returns it's value.\nFlow parameters can be set with a WriteFlowParameter node.\nFlow parameters are temporary variables that exist only in the context of the same Flow.")]
[ContextDefinedOutputs(new Type[] { typeof(Wild) })]
public class ReadFlowParameter<T> : FlowControlNode
{
	private T flowValue;

	protected override void RegisterPorts()
	{
		FlowOutput o = AddFlowOutput("Out");
		ValueInput<string> pName = AddValueInput<string>("Name");
		AddValueOutput("Value", () => flowValue);
		AddFlowInput("In", (Flow f) =>
		{
			flowValue = f.ReadParameter<T>(pName.value);
			o.Call(f);
		});
	}
}
