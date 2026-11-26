using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[Category("Events")]
[Color("ff5c5c")]
[ContextDefinedOutputs(new Type[] { typeof(Flow) })]
[ExecutionPriority(1)]
public abstract class EventNode : FlowNode
{
	public override string name => $"➥ {base.name.ToUpper()}";
}
[ContextDefinedOutputs(new Type[] { typeof(Wild) })]
public abstract class EventNode<T> : EventNode where T : Component
{
	public BBParameter<T> target;

	public override string name => string.Format("{0} ({1})", base.name.ToUpper(), (!target.useBlackboard && target.value == null) ? "Self" : target.ToString());

	public override void OnPostGraphStarted()
	{
		ResolveSelf();
	}

	protected void ResolveSelf()
	{
		if (!target.useBlackboard && target.value == null)
		{
			target.value = graphAgent.GetComponent<T>();
		}
	}
}
