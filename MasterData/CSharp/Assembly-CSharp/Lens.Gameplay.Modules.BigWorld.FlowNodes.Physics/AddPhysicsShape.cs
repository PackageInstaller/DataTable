using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.Physics;

[ContextDefinedInputs(new Type[] { typeof(Flow) })]
public abstract class AddPhysicsShape : FlowNode
{
	[ExposeField]
	protected bool isTrigger = true;

	private FlowInput _in;

	private FlowOutput _out;

	protected override void RegisterPorts()
	{
		_in = AddFlowInput(" ", OnIn);
		_out = AddFlowOutput(" ");
	}

	private void OnIn(Flow f)
	{
		EntityHandle entityHandle = graph.entity;
		CreateShape(entityHandle.GetEntity<AliveEntity>().model as ICollider, isTrigger);
		f.Call(_out);
	}

	protected abstract Collider CreateShape(ICollider modelCollider, bool isTrigger);
}
