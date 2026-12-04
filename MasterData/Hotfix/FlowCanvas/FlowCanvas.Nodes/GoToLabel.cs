using System;
using ParadoxNotion.Design;
using UnityEngine;

namespace FlowCanvas.Nodes;

[Name("GOTO Label Definition", 1)]
[Description("A Flow Control Label definition. Can be called with the GOTO node.")]
[Category("Flow Controllers/GOTO")]
[Color("ff5c5c")]
[ContextDefinedOutputs(new Type[] { typeof(Flow) })]
public class GoToLabel : FlowControlNode, IEditorMenuCallbackReceiver
{
	[DelayedField]
	[Tooltip("The identifier name of the label")]
	public string identifier = "MY_LABEL";

	[HideInInspector]
	public FlowOutput port { get; private set; }

	public override string name => $"[ {identifier.ToUpper()} ]";

	protected override void RegisterPorts()
	{
		port = AddFlowOutput(" ");
	}
}
