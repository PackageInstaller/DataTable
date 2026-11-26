using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas.Macros;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowCanvas;

[Serializable]
[GraphInfo(packageName = "FlowCanvas", docsURL = "https://flowcanvas.Lens.Gameplay.Modules.BigWorld.CanvasCore.com/documentation/", resourcesURL = "https://flowcanvas.Lens.Gameplay.Modules.BigWorld.CanvasCore.com/downloads/", forumsURL = "https://flowcanvas.Lens.Gameplay.Modules.BigWorld.CanvasCore.com/forums-page/")]
public abstract class FlowGraph : Graph
{
	private List<IUpdatable> updatableNodes;

	private List<IRunning> runningNodes;

	private List<MacroNodeWrapper> macroWrappers;

	private Dictionary<string, IInvokable> functions;

	private Dictionary<Type, Component> cachedAgentComponents;

	public override Type baseNodeType => typeof(FlowNode);

	public override bool allowBlackboardOverrides => true;

	public override bool requiresAgent => false;

	public override bool requiresPrimeNode => false;

	public override bool isTree => false;

	public override bool canAcceptVariableDrops => true;

	public override PlanarDirection flowDirection => PlanarDirection.Horizontal;

	public T CallFunction<T>(string name, params object[] args)
	{
		return (T)CallFunction(name, args);
	}

	public object CallFunction(string name, params object[] args)
	{
		IInvokable value = null;
		if (functions.TryGetValue(name, out value))
		{
			return value.Invoke(args);
		}
		return null;
	}

	public void CallFunctionAsync(string name, Action<object> callback, params object[] args)
	{
		IInvokable value = null;
		if (functions.TryGetValue(name, out value))
		{
			value.InvokeAsync(callback, args);
		}
	}

	public UnityEngine.Object GetAgentComponent(Type type)
	{
		if (agent == null)
		{
			return null;
		}
		if (type == typeof(GameObject))
		{
			return agent.gameObject;
		}
		if (type == typeof(Transform))
		{
			return agent.transform;
		}
		if (type == typeof(Component))
		{
			return agent;
		}
		if (cachedAgentComponents == null)
		{
			cachedAgentComponents = new Dictionary<Type, Component>();
		}
		Component value = null;
		if (cachedAgentComponents.TryGetValue(type, out value))
		{
			return value;
		}
		if (typeof(Component).RTIsAssignableFrom(type) || type.RTIsInterface())
		{
			value = agent.GetComponent(type);
		}
		Component result;
		cachedAgentComponents.set_Item(type, result = value);
		return result;
	}

	public void StartRunning(IRunning node)
	{
		runningNodes.Add(node);
		if (node is FlowNode flowNode)
		{
			flowNode.SetStatus(Status.Running);
		}
		node.isRunning = true;
	}

	public void StopRunning(IRunning node)
	{
		if (node.isRunning)
		{
			runningNodes.Remove(node);
			if (node is FlowNode flowNode)
			{
				flowNode.SetStatus(Status.Resting);
			}
			node.isRunning = false;
		}
	}

	protected override void OnGraphInitialize()
	{
		updatableNodes = new List<IUpdatable>();
		runningNodes = new List<IRunning>();
		macroWrappers = new List<MacroNodeWrapper>();
		functions = new Dictionary<string, IInvokable>(StringComparer.Ordinal);
		for (int i = 0; i < allNodes.Count; i++)
		{
			Node node = allNodes.get_Item(i);
			if (node is MacroNodeWrapper)
			{
				MacroNodeWrapper macroNodeWrapper = (MacroNodeWrapper)node;
				if (macroNodeWrapper.macro != null)
				{
					macroWrappers.Add(macroNodeWrapper);
					ThreadSafeInitCall(macroNodeWrapper.MakeInstance);
				}
			}
			if (node is IUpdatable)
			{
				updatableNodes.Add((IUpdatable)node);
			}
			if (node is IInvokable)
			{
				IInvokable invokable = (IInvokable)node;
				functions.set_Item(invokable.GetInvocationID(), invokable);
			}
		}
		ThreadSafeInitCall(InitSecondPass);
	}

	private void InitSecondPass()
	{
		for (int i = 0; i < allNodes.Count; i++)
		{
			if (allNodes.get_Item(i) is FlowNode)
			{
				FlowNode flowNode = (FlowNode)allNodes.get_Item(i);
				flowNode.BindPorts();
				flowNode.AssignSelfInstancePort();
			}
		}
	}

	protected override void OnReturnToPool()
	{
		cachedAgentComponents = null;
		updatableNodes = null;
		runningNodes = null;
		macroWrappers = null;
		functions = null;
		base.OnReturnToPool();
	}

	protected override void OnGraphStarted()
	{
		for (int i = 0; i < macroWrappers.Count; i++)
		{
			MacroNodeWrapper macroNodeWrapper = macroWrappers.get_Item(i);
			if (macroNodeWrapper.macro != null)
			{
				macroNodeWrapper.macro.StartGraph(agent, blackboard.parent, UpdateMode.Manual);
			}
		}
	}

	protected override void OnGraphUpdate()
	{
		if (updatableNodes != null && updatableNodes.Count > 0)
		{
			for (int i = 0; i < updatableNodes.Count; i++)
			{
				updatableNodes.get_Item(i).Update();
			}
		}
		if (runningNodes != null && runningNodes.Count > 0)
		{
			for (int j = 0; j < runningNodes.Count; j++)
			{
				runningNodes.get_Item(j).Running();
			}
		}
	}

	protected override void OnGraphStoped()
	{
		for (int i = 0; i < allNodes.Count; i++)
		{
			Node node = allNodes.get_Item(i);
			if (node is MacroNodeWrapper)
			{
				MacroNodeWrapper macroNodeWrapper = (MacroNodeWrapper)node;
				if (macroNodeWrapper.macro != null)
				{
					macroNodeWrapper.macro.Stop();
				}
			}
		}
	}
}
