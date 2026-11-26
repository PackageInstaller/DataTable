using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class NewFsmConfig : ScriptableObject
{
	public long baseStateMachineId;

	public long defaultStateId;

	public List<FsmStateData> states = new List<FsmStateData>();

	public List<FsmStateMachineData> stateMachines = new List<FsmStateMachineData>();

	public List<FsmStateData> anyStates = new List<FsmStateData>();

	public List<FsmStateData> entryStates = new List<FsmStateData>();

	public List<FsmStateData> exitStates = new List<FsmStateData>();

	public List<FsmTransitionData> transitions = new List<FsmTransitionData>();

	public List<GlobalParameter> globalParameters = new List<GlobalParameter>();

	public FsmStateMachineData GetBaseStateMachineData()
	{
		return GetStateMachineData(baseStateMachineId);
	}

	public FsmStateData GetDefaultState()
	{
		return GetFsmStateData(defaultStateId);
	}

	public EFsmStateType GetDefaultStateType()
	{
		return GetFsmStateData(defaultStateId)?.stateType ?? EFsmStateType.None;
	}

	public void SetDefaultState(long id)
	{
		defaultStateId = id;
	}

	public FsmStateData GetFsmStateData(long id)
	{
		foreach (FsmStateData state in states)
		{
			if (state.id == id)
			{
				return state;
			}
		}
		return null;
	}

	public FsmStateData GetFsmAnyStateData(long id)
	{
		foreach (FsmStateData anyState in anyStates)
		{
			if (anyState.id == id)
			{
				return anyState;
			}
		}
		return null;
	}

	public FsmStateData GetFsmExitStateData(long id)
	{
		foreach (FsmStateData exitState in exitStates)
		{
			if (exitState.id == id)
			{
				return exitState;
			}
		}
		return null;
	}

	public FsmStateData GetFsmEntryStateData(long id)
	{
		foreach (FsmStateData entryState in entryStates)
		{
			if (entryState.id == id)
			{
				return entryState;
			}
		}
		return null;
	}

	public EFsmStateType GetFsmAllStateConfig(long id)
	{
		return GetFsmStateData(id)?.stateType ?? GetFsmAnyStateData(id)?.stateType ?? GetFsmEntryStateData(id)?.stateType ?? GetFsmExitStateData(id)?.stateType ?? EFsmStateType.None;
	}

	public FsmStateData GetFsmStateData(EFsmStateType stateType)
	{
		foreach (FsmStateData state in states)
		{
			if (state.stateType == stateType)
			{
				return state;
			}
		}
		return null;
	}

	public FsmBaseStateData GetFsmAllStateData(long id)
	{
		FsmStateData fsmAnyStateData = GetFsmAnyStateData(id);
		if (fsmAnyStateData != null)
		{
			return fsmAnyStateData;
		}
		FsmStateData fsmEntryStateData = GetFsmEntryStateData(id);
		if (fsmEntryStateData != null)
		{
			return fsmEntryStateData;
		}
		FsmStateData fsmExitStateData = GetFsmExitStateData(id);
		if (fsmExitStateData != null)
		{
			return fsmExitStateData;
		}
		FsmStateMachineData stateMachineData = GetStateMachineData(id);
		if (stateMachineData != null)
		{
			return stateMachineData;
		}
		FsmStateData fsmStateData = GetFsmStateData(id);
		if (fsmStateData != null)
		{
			return fsmStateData;
		}
		return null;
	}

	public FsmStateMachineData GetStateMachineData(long id)
	{
		foreach (FsmStateMachineData stateMachine in stateMachines)
		{
			if (stateMachine.id == id)
			{
				return stateMachine;
			}
		}
		return null;
	}

	public FsmTransitionData GetTransitionData(long id)
	{
		foreach (FsmTransitionData transition in transitions)
		{
			if (transition.id == id)
			{
				return transition;
			}
		}
		return null;
	}

	public FsmTransitionData AddTransitionData(long fromStateId, long toStateId)
	{
		FsmTransitionData fsmTransitionData = FsmTransitionData.New(this);
		fsmTransitionData.fromStateId = fromStateId;
		fsmTransitionData.toStateId = toStateId;
		transitions.Add(fsmTransitionData);
		return fsmTransitionData;
	}

	public List<FsmTransitionData> GetTransitions(List<long> transitionIds)
	{
		List<FsmTransitionData> list = new List<FsmTransitionData>(transitionIds.Count);
		foreach (long transitionId in transitionIds)
		{
			FsmTransitionData transitionData = GetTransitionData(transitionId);
			if (transitionData != null)
			{
				list.Add(transitionData);
			}
		}
		return list;
	}
}
