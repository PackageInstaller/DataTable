using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Services;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas.Nodes;

[ContextDefinedOutputs(new Type[] { typeof(Wild) })]
public abstract class RouterEventNode<T> : EventNode where T : Component
{
	public enum TargetMode
	{
		SingleTarget,
		MultipleTargets
	}

	public TargetMode targetMode;

	[ShowIf("targetMode", 0, false)]
	public BBParameter<T> target;

	[ShowIf("targetMode", 1, false)]
	public BBParameter<List<T>> targets;

	public override string name
	{
		get
		{
			string empty = string.Empty;
			return string.Format(arg1: (targetMode != TargetMode.SingleTarget) ? targets.ToString() : ((!target.useBlackboard && target.value == null) ? "Self" : target.ToString()), format: "{0} ({1})", arg0: base.name.ToUpper());
		}
	}

	protected abstract void Subscribe(EventRouter router);

	protected abstract void UnSubscribe(EventRouter router);

	public override void OnPostGraphStarted()
	{
		if (targetMode == TargetMode.SingleTarget)
		{
			if (!target.useBlackboard && target.value == null)
			{
				target.value = graphAgent.GetComponent<T>();
			}
			T value = target.value;
			if (value == null)
			{
				Fail($"Target is missing component of type '{typeof(T).Name}'");
				return;
			}
			Subscribe(value.gameObject.GetAddComponent<EventRouter>());
		}
		if (targetMode != TargetMode.MultipleTargets)
		{
			return;
		}
		List<T> value2 = targets.value;
		if (value2 == null || value2.Count == 0)
		{
			Fail("No Targets specified");
			return;
		}
		foreach (T item in value2)
		{
			if (item != null)
			{
				Subscribe(item.gameObject.GetAddComponent<EventRouter>());
			}
		}
	}

	public override void OnGraphStoped()
	{
		if (targetMode == TargetMode.SingleTarget && target.value != null)
		{
			EventRouter component = target.value.gameObject.GetComponent<EventRouter>();
			if (component != null)
			{
				UnSubscribe(component);
			}
		}
		if (targetMode != TargetMode.MultipleTargets || targets.value == null)
		{
			return;
		}
		foreach (T item in targets.value)
		{
			if (item != null)
			{
				EventRouter component2 = item.gameObject.GetComponent<EventRouter>();
				if (component2 != null)
				{
					UnSubscribe(component2);
				}
			}
		}
	}

	protected T ResolveReceiver(GameObject receiver)
	{
		if (receiver == null)
		{
			return null;
		}
		if (targetMode == TargetMode.SingleTarget)
		{
			T value = target.value;
			if (!(value != null) || !(value.gameObject == receiver))
			{
				return null;
			}
			return value;
		}
		List<T> value2 = targets.value;
		for (int i = 0; i < value2.Count; i++)
		{
			T val = value2.get_Item(i);
			if (val != null && val.gameObject == receiver)
			{
				return val;
			}
		}
		return null;
	}
}
