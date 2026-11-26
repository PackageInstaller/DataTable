using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("Graph Variable", 99)]
[Category("Variables/New")]
[Description("Returns a constant or linked variable value.\nYou can alter between constant or linked at any time using the radio button.")]
[ContextDefinedOutputs(new Type[] { typeof(Wild) })]
public class GetVariable<T> : ParameterVariableNode
{
	public BBParameter<T> value;

	public override BBParameter parameter => value;

	protected override void RegisterPorts()
	{
		AddValueOutput("Value", () => value.value);
	}
}
