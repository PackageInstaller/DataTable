using System;
using System.Collections.Generic;
using System.Linq;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.StateMachines;

[GraphInfo(packageName = "NodeCanvas", docsURL = "https://nodecanvas.paradoxnotion.com/documentation/", resourcesURL = "https://nodecanvas.paradoxnotion.com/downloads/", forumsURL = "https://nodecanvas.paradoxnotion.com/forums-page/")]
[CreateAssetMenu(menuName = "CreateCustomAsset/NodeCanvas/FSM Asset")]
public class FSM : Graph
{
	public enum TransitionCallMode
	{
		Normal,
		Stacked,
		Clean
	}

	private List<IUpdatable> updatableNodes;

	private IStateCallbackReceiver[] callbackReceivers;

	private Stack<FSMState> stateStack;

	private bool enterStartStateFlag;

	private string DebugStop;

	private string DebugEnterPrime;

	private string DebugUpdate;

	private string DebugExecute;

	private string DebugUpdatable;

	private string DebugEnterState;

	public FSMState currentState { get; private set; }

	public FSMState previousState { get; private set; }

	public string currentStateName
	{
		get
		{
			if (currentState == null)
			{
				return null;
			}
			return currentState.name;
		}
	}

	public string previousStateName
	{
		get
		{
			if (previousState == null)
			{
				return null;
			}
			return previousState.name;
		}
	}

	public override Type baseNodeType => typeof(FSMNode);

	public override bool requiresAgent => true;

	public override bool requiresPrimeNode => true;

	public override bool isTree => false;

	public override bool allowBlackboardOverrides => true;

	public sealed override bool canAcceptVariableDrops => false;

	public sealed override PlanarDirection flowDirection => PlanarDirection.Auto;

	public event Action<IState> onStateEnter;

	public event Action<IState> onStateUpdate;

	public event Action<IState> onStateExit;

	public event Action<IState> onStateTransition;

	protected override void OnGraphInitialize()
	{
		ThreadSafeInitCall(GatherCallbackReceivers);
		updatableNodes = new List<IUpdatable>();
		for (int i = 0; i < allNodes.Count; i++)
		{
			if (allNodes.get_Item(i) is IUpdatable)
			{
				updatableNodes.Add((IUpdatable)allNodes.get_Item(i));
			}
		}
	}

	protected override void OnReturnToPool()
	{
		currentState = null;
		previousState = null;
		stateStack = null;
		enterStartStateFlag = false;
		DebugStop = null;
		DebugEnterPrime = null;
		DebugUpdate = null;
		DebugExecute = null;
		DebugUpdatable = null;
		DebugEnterState = null;
		onStateEnter = null;
		onStateUpdate = null;
		onStateExit = null;
		onStateTransition = null;
		callbackReceivers = null;
		updatableNodes = null;
		base.OnReturnToPool();
	}

	protected override void OnGraphStarted()
	{
		stateStack = new Stack<FSMState>();
		enterStartStateFlag = true;
		DebugStop = "GraphFSM.Stop " + name;
		DebugEnterState = "GraphFSM.EnterState.Stack " + name;
		DebugEnterPrime = "GraphFSM.EnterState.Prime " + name;
		DebugUpdate = "GraphFSM.OnStateUpdate " + name;
		DebugUpdatable = "GraphFSM.UpdatableNodes " + name;
	}

	protected override void OnGraphUpdate()
	{
		if (enterStartStateFlag)
		{
			enterStartStateFlag = false;
			EnterState((FSMState)primeNode, TransitionCallMode.Normal);
		}
		if (currentState != null)
		{
			for (int i = 0; i < updatableNodes.Count; i++)
			{
				updatableNodes.get_Item(i).Update();
			}
			if (currentState == null)
			{
				Stop(success: false);
				return;
			}
			currentState.Execute(agent, blackboard);
			if (currentState == null)
			{
				Stop(success: false);
				return;
			}
			if (onStateUpdate != null && currentState.status == Status.Running)
			{
				onStateUpdate(currentState);
			}
			if (currentState == null)
			{
				Stop(success: false);
				return;
			}
			if (currentState.status != Status.Running && currentState.outConnections.Count == 0)
			{
				if (stateStack.Count > 0)
				{
					FSMState newState = stateStack.Pop();
					EnterState(newState, TransitionCallMode.Normal);
					return;
				}
				if (!updatableNodes.Any((IUpdatable n) => n.status == Status.Running))
				{
					Stop();
					return;
				}
			}
		}
		if (currentState == null)
		{
			Stop(success: false);
		}
	}

	protected override void OnGraphStoped()
	{
		if (currentState != null && onStateExit != null)
		{
			onStateExit(currentState);
		}
		previousState = null;
		currentState = null;
		stateStack = null;
	}

	public bool EnterState(FSMState newState, TransitionCallMode callMode)
	{
		if (!isRunning)
		{
			return false;
		}
		if (newState == null)
		{
			return false;
		}
		if (currentState != null)
		{
			if (onStateExit != null)
			{
				onStateExit(currentState);
			}
			currentState.Reset(recursively: false);
			if (callMode == TransitionCallMode.Stacked)
			{
				stateStack.Push(currentState);
				_ = stateStack.Count;
				_ = 5;
			}
		}
		if (callMode == TransitionCallMode.Clean)
		{
			stateStack.Clear();
		}
		previousState = currentState;
		currentState = newState;
		if (onStateTransition != null)
		{
			onStateTransition(currentState);
		}
		if (onStateEnter != null)
		{
			onStateEnter(currentState);
		}
		DebugExecute = "GraphFSM.Execute " + name + " " + currentState.name;
		currentState.Execute(agent, blackboard);
		return true;
	}

	public FSMState TriggerState(string stateName, TransitionCallMode callMode)
	{
		FSMState stateWithName = GetStateWithName(stateName);
		if (stateWithName != null)
		{
			EnterState(stateWithName, callMode);
			return stateWithName;
		}
		return null;
	}

	public string[] GetStateNames()
	{
		return (from n in allNodes
			where n is FSMState
			select n.name).ToArray();
	}

	public FSMState GetStateWithName(string name)
	{
		return (FSMState)allNodes.Find((Node n) => n is FSMState && n.name == name);
	}

	private void GatherCallbackReceivers()
	{
		if (agent == null)
		{
			return;
		}
		callbackReceivers = agent.gameObject.GetComponents<IStateCallbackReceiver>();
		if (callbackReceivers.Length == 0)
		{
			return;
		}
		onStateEnter += (IState x) =>
		{
			IStateCallbackReceiver[] array = callbackReceivers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnStateEnter(x);
			}
		};
		onStateUpdate += (IState x) =>
		{
			IStateCallbackReceiver[] array = callbackReceivers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnStateUpdate(x);
			}
		};
		onStateExit += (IState x) =>
		{
			IStateCallbackReceiver[] array = callbackReceivers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnStateExit(x);
			}
		};
	}

	public FSMState PeekStack()
	{
		if (stateStack == null || stateStack.Count <= 0)
		{
			return null;
		}
		return stateStack.Peek();
	}
}
