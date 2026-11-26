using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

public class RelayValueInput<T> : RelayValueInputBase, IEditorMenuCallbackReceiver
{
	[DelayedField]
	[Tooltip("The identifier name of the internal var")]
	public string identifier = "MyInternalVarName";

	public ValueInput<T> port { get; private set; }

	public bool cached { get; private set; }

	public T cachedValue { get; private set; }

	public override Type relayType => typeof(T);

	public override string name => $"@ {identifier}";

	protected override void RegisterPorts()
	{
		FlowOutput fOut = AddFlowOutput(" ");
		AddFlowInput("Set", (Flow f) =>
		{
			cached = true;
			cachedValue = port.value;
			fOut.Call(f);
		});
		port = AddValueInput<T>("Value");
	}
}
