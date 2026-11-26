using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Flow Controllers")]
[Color("bf7fff")]
[ContextDefinedInputs(new Type[] { typeof(Flow) })]
[ContextDefinedOutputs(new Type[] { typeof(Flow) })]
public abstract class FlowControlNode : FlowNode
{
}
