using System;
using ParadoxNotion.Design;

namespace FlowCanvas.Nodes;

[DoNotList]
[Description("Returns the selected and previously set Internal Variable's input value.")]
[Color("866693")]
[ContextDefinedOutputs(new Type[] { typeof(Wild) })]
public abstract class RelayValueOutputBase : FlowNode
{
	public abstract void SetSource(RelayValueInputBase source);
}
