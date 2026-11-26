using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Internal;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.Tasks.Conditions;

[Category("✫ Utility")]
[Description("Invoke a defined Signal with agent as the target and optionally global.")]
public class InvokeSignal : ActionTask<Transform>
{
	public BBParameter<SignalDefinition> signalDefinition;

	public bool global;

	[SerializeField]
	private Dictionary<string, BBObjectParameter> argumentsMap = new Dictionary<string, BBObjectParameter>();

	private object[] args;

	protected override string info => signalDefinition.ToString();

	protected override string OnInit()
	{
		if (signalDefinition.isNoneOrNull)
		{
			return "Missing Definition";
		}
		args = new object[argumentsMap.Count];
		return null;
	}

	protected override void OnExecute()
	{
		SignalDefinition value = signalDefinition.value;
		for (int i = 0; i < value.parameters.Count; i++)
		{
			args[i] = argumentsMap.get_Item(value.parameters.get_Item(i).ID).value;
		}
		value.Invoke(agent, agent, global, args);
		EndAction();
	}
}
