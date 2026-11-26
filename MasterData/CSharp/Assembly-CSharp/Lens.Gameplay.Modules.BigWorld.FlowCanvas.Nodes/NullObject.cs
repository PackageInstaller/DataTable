using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("Null", 0)]
[Category("Variables")]
[Description("Simply returns a NULL")]
[ContextDefinedOutputs(new Type[] { typeof(Wild) })]
public class NullObject : FlowNode
{
	protected override void RegisterPorts()
	{
		AddValueOutput("Value", () => (object)null);
	}
}
