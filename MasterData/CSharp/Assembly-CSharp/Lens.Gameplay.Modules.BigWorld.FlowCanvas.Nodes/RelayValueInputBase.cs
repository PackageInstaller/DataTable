using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Name("Set Internal Var", 0)]
[Description("Can be used to set an internal variable, to later be retrieved with a 'Get Internal Var' node. If you do not call 'Set', then the input value will work as a relay instead.")]
[Category("Variables/Internal")]
[Color("866693")]
[ContextDefinedInputs(new Type[] { typeof(Wild) })]
[ExposeAsDefinition]
public abstract class RelayValueInputBase : FlowNode
{
	public abstract Type relayType { get; }
}
