using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.StateMachines;

[AddComponentMenu("NodeCanvas/FSM Owner")]
public class FSMOwner : GraphOwner<FSM>
{
	public string currentRootStateName
	{
		get
		{
			if (!(behaviour != null))
			{
				return null;
			}
			return behaviour.currentStateName;
		}
	}

	public string previousRootStateName
	{
		get
		{
			if (!(behaviour != null))
			{
				return null;
			}
			return behaviour.previousStateName;
		}
	}

	public string currentDeepStateName => GetCurrentState()?.name;

	public string previousDeepStateName => GetPreviousState()?.name;

	public IState GetCurrentState(bool includeSubFSMs = true)
	{
		if (behaviour == null)
		{
			return null;
		}
		FSMState fSMState = behaviour.currentState;
		if (includeSubFSMs)
		{
			while (fSMState is NestedFSMState)
			{
				NestedFSMState nestedFSMState = (NestedFSMState)fSMState;
				fSMState = ((nestedFSMState.currentInstance != null) ? nestedFSMState.currentInstance.currentState : null);
			}
		}
		return fSMState;
	}

	public IState GetPreviousState(bool includeSubFSMs = true)
	{
		if (behaviour == null)
		{
			return null;
		}
		FSMState fSMState = behaviour.currentState;
		FSMState result = behaviour.previousState;
		if (includeSubFSMs)
		{
			while (fSMState is NestedFSMState)
			{
				NestedFSMState nestedFSMState = (NestedFSMState)fSMState;
				fSMState = ((nestedFSMState.currentInstance != null) ? nestedFSMState.currentInstance.currentState : null);
				result = ((nestedFSMState.currentInstance != null) ? nestedFSMState.currentInstance.previousState : null);
			}
		}
		return result;
	}

	public IState TriggerState(string stateName)
	{
		return TriggerState(stateName, FSM.TransitionCallMode.Normal);
	}

	public IState TriggerState(string stateName, FSM.TransitionCallMode callMode)
	{
		if (behaviour != null)
		{
			return behaviour.TriggerState(stateName, callMode);
		}
		return null;
	}

	public string[] GetStateNames()
	{
		if (behaviour != null)
		{
			return behaviour.GetStateNames();
		}
		return null;
	}
}
