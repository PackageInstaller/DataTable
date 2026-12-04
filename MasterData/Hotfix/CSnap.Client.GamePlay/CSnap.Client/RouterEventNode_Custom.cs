using FlowCanvas.Nodes;
using ParadoxNotion.Services;
using UnityEngine;

namespace CSnap.Client;

public class RouterEventNode_Custom<T> : RouterEventNode<T> where T : Component
{
	protected override void RegisterPorts()
	{
	}

	protected override void Subscribe(EventRouter router)
	{
	}

	protected override void UnSubscribe(EventRouter router)
	{
	}
}
