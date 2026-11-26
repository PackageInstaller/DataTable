using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Category("Events")]
[Color("ff5c5c")]
[ContextDefinedOutputs(new Type[] { typeof(Flow) })]
[ExecutionPriority(1)]
public abstract class WorldUpdatableEventNode : WorldUpdatableFlowNode
{
	public override string name => $"➥ {base.name.ToUpper()}";
}
