using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class FsmStateMachineData : FsmBaseStateData
{
	public Vector2 parentPosition = new Vector2(500f, 200f);

	public string stateMachineStateName;

	public long anyStateId;

	public long exitStateId;

	public long entryStateId;

	public List<long> states;

	public List<long> stateMachines;

	public override string stateName => stateMachineStateName;

	public static FsmStateMachineData New(NewFsmConfig fsmConfig)
	{
		FsmStateMachineData fsmStateMachineData = new FsmStateMachineData();
		FsmStateData fsmStateData = FsmStateData.NewAnyState(fsmConfig);
		FsmStateData fsmStateData2 = FsmStateData.NewExitState(fsmConfig);
		FsmStateData fsmStateData3 = FsmStateData.NewEntryState(fsmConfig);
		fsmConfig.anyStates.Add(fsmStateData);
		fsmConfig.exitStates.Add(fsmStateData2);
		fsmConfig.entryStates.Add(fsmStateData3);
		fsmStateMachineData.id = FsmBaseData.GenId();
		fsmStateData.parentId = fsmStateMachineData.id;
		fsmStateData2.parentId = fsmStateMachineData.id;
		fsmStateData3.parentId = fsmStateMachineData.id;
		fsmStateMachineData.stateMachineStateName = "New MachineState";
		fsmStateMachineData.anyStateId = fsmStateData.id;
		fsmStateMachineData.exitStateId = fsmStateData2.id;
		fsmStateMachineData.entryStateId = fsmStateData3.id;
		fsmStateMachineData.transitionIds = new List<long>();
		fsmStateMachineData.states = new List<long>();
		fsmStateMachineData.stateMachines = new List<long>();
		return fsmStateMachineData;
	}

	public override FsmBaseData Paste(NewFsmConfig fsmConfig, long parentId)
	{
		FsmStateMachineData fsmStateMachineData = New(fsmConfig);
		fsmStateMachineData.parentId = parentId;
		fsmStateMachineData.position = position;
		fsmStateMachineData.stateMachineStateName = stateMachineStateName;
		foreach (long state in states)
		{
			FsmBaseData fsmBaseData = fsmConfig.GetFsmStateData(state).Paste(fsmConfig, parentId);
			fsmStateMachineData.states.Add(fsmBaseData.id);
		}
		foreach (long stateMachine in stateMachines)
		{
			FsmBaseData fsmBaseData2 = fsmConfig.GetStateMachineData(stateMachine).Paste(fsmConfig, parentId);
			fsmStateMachineData.stateMachines.Add(fsmBaseData2.id);
		}
		foreach (long transitionId in transitionIds)
		{
			FsmBaseData fsmBaseData3 = fsmConfig.GetTransitionData(transitionId).Paste(fsmConfig, parentId);
			fsmStateMachineData.transitionIds.Add(fsmBaseData3.id);
		}
		FsmBaseData fsmBaseData4 = fsmConfig.GetFsmAnyStateData(anyStateId).Paste(fsmConfig, parentId);
		fsmStateMachineData.anyStateId = fsmBaseData4.id;
		fsmBaseData4.parentId = fsmStateMachineData.id;
		FsmBaseData fsmBaseData5 = fsmConfig.GetFsmExitStateData(exitStateId).Paste(fsmConfig, parentId);
		fsmStateMachineData.exitStateId = fsmBaseData5.id;
		fsmBaseData5.parentId = fsmStateMachineData.id;
		FsmBaseData fsmBaseData6 = fsmConfig.GetFsmEntryStateData(entryStateId).Paste(fsmConfig, parentId);
		fsmStateMachineData.entryStateId = fsmBaseData6.id;
		fsmBaseData6.parentId = fsmStateMachineData.id;
		fsmConfig.GetStateMachineData(parentId).states.Add(fsmStateMachineData.id);
		fsmConfig.stateMachines.Add(fsmStateMachineData);
		return fsmStateMachineData;
	}

	public override void Delete(NewFsmConfig fsmConfig)
	{
		DeleteTransitions(fsmConfig);
		for (int num = states.Count - 1; num >= 0; num--)
		{
			fsmConfig.GetFsmStateData(states.get_Item(num)).Delete(fsmConfig);
		}
		for (int num2 = stateMachines.Count - 1; num2 >= 0; num2--)
		{
			fsmConfig.GetStateMachineData(stateMachines.get_Item(num2)).Delete(fsmConfig);
		}
		fsmConfig.GetFsmAnyStateData(anyStateId).Delete(fsmConfig);
		fsmConfig.GetFsmEntryStateData(entryStateId).Delete(fsmConfig);
		fsmConfig.GetFsmExitStateData(exitStateId).Delete(fsmConfig);
		fsmConfig.GetStateMachineData(parentId).stateMachines.Remove(id);
		fsmConfig.stateMachines.Remove(this);
	}
}
