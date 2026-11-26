using System;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("获取自身单位", 100)]
[Category("世界/通用/entity")]
[Description("返回自身")]
[ContextDefinedOutputs(new Type[] { typeof(EntityHandle) })]
public class OwnerVariable : WorldFlowNode
{
	protected override void RegisterPorts()
	{
		AddValueOutput("Self", () => graph.entity);
		AddValueOutput("Self Entity ID", () => graph.entity.entity.data.entityId);
	}
}
