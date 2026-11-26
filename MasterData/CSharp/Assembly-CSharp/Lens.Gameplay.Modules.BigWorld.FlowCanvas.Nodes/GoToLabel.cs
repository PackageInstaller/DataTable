using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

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

	[NonSerialized]
	private List<GoToStatement> _referencingStatements;

	[HideInInspector]
	public FlowOutput port { get; private set; }

	public override string name => $"[ {identifier.ToUpper()} ]";

	protected override void RegisterPorts()
	{
		port = AddFlowOutput(" ");
	}

	internal void RegisterStatement(GoToStatement stmt)
	{
		if (_referencingStatements == null)
		{
			_referencingStatements = new List<GoToStatement>();
		}
		if (!_referencingStatements.Contains(stmt))
		{
			_referencingStatements.Add(stmt);
		}
	}

	internal void UnregisterStatement(GoToStatement stmt)
	{
		_referencingStatements?.Remove(stmt);
	}
}
