using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[DoNotList]
[Name("名称", 0)]
[Category("Functions/子类别")]
[Description("PLACE_HOLDER")]
[ContextDefinedOutputs(new Type[] { typeof(EntityHandle) })]
public class ExampleFunctionNode : FlowNode
{
	public override string name => "<size=20>名称</size>";

	protected override void RegisterPorts()
	{
		AddValueOutput("Value", () => graph.entity);
	}
}
