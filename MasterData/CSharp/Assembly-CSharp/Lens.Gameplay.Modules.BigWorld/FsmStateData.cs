using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class FsmStateData : FsmBaseStateData
{
	public List<MovementControlData> movementDirectionData = new List<MovementControlData>();

	public EFsmStateType stateType;

	public EPoseLogicType poseLogicType;

	public List<long> forceStates;

	public EFsmStateTagType fsmStateTag;

	public override string stateName => stateType.ToString();

	public static FsmStateData New(NewFsmConfig fsmConfig)
	{
		FsmStateData fsmStateData = new FsmStateData();
		fsmStateData.id = FsmBaseData.GenId();
		fsmStateData.stateType = EFsmStateType.None;
		fsmStateData.poseLogicType = EPoseLogicType.Default;
		fsmStateData.fsmStateTag = EFsmStateTagType.None;
		fsmStateData.forceStates = new List<long>();
		fsmStateData.transitionIds = new List<long>();
		fsmStateData.movementDirectionData = new List<MovementControlData>();
		fsmStateData.movementDirectionData.Add(new MovementControlData());
		return fsmStateData;
	}

	public override FsmBaseData Paste(NewFsmConfig fsmConfig, long parentId)
	{
		FsmStateData fsmStateData = New(fsmConfig);
		fsmStateData.parentId = parentId;
		fsmStateData.position = position;
		fsmStateData.stateType = stateType;
		fsmStateData.poseLogicType = poseLogicType;
		fsmStateData.fsmStateTag = fsmStateTag;
		fsmStateData.transitionIds = new List<long>(transitionIds.Count);
		fsmStateData.forceStates = new List<long>();
		fsmStateData.movementDirectionData = new List<MovementControlData>(movementDirectionData.Count);
		foreach (MovementControlData movementDirectionDatum in movementDirectionData)
		{
			fsmStateData.movementDirectionData.Add(new MovementControlData
			{
				movementDirectionTypeFlags = movementDirectionDatum.movementDirectionTypeFlags,
				calculationVelocityType = movementDirectionDatum.calculationVelocityType,
				rotationModeType = movementDirectionDatum.rotationModeType
			});
		}
		foreach (long transitionId in transitionIds)
		{
			FsmTransitionData fsmTransitionData = fsmConfig.GetTransitionData(transitionId).Paste(fsmConfig, parentId) as FsmTransitionData;
			fsmTransitionData.fromStateId = fsmStateData.id;
			fsmStateData.transitionIds.Add(fsmTransitionData.id);
		}
		foreach (long forceState in forceStates)
		{
			fsmStateData.forceStates.Add(forceState);
		}
		fsmConfig.GetStateMachineData(parentId).states.Add(fsmStateData.id);
		fsmConfig.states.Add(fsmStateData);
		return fsmStateData;
	}

	public static FsmStateData NewAnyState(NewFsmConfig fsmConfig)
	{
		FsmStateData fsmStateData = New(fsmConfig);
		fsmStateData.position = new Vector2(50f, 200f);
		fsmStateData.stateType = EFsmStateType.NewAnyState;
		return fsmStateData;
	}

	public static FsmStateData NewExitState(NewFsmConfig fsmConfig)
	{
		FsmStateData fsmStateData = New(fsmConfig);
		fsmStateData.position = new Vector2(500f, 400f);
		fsmStateData.stateType = EFsmStateType.NewExit;
		return fsmStateData;
	}

	public static FsmStateData NewEntryState(NewFsmConfig fsmConfig)
	{
		FsmStateData fsmStateData = New(fsmConfig);
		fsmStateData.position = new Vector2(50f, 400f);
		fsmStateData.stateType = EFsmStateType.NewEntry;
		return fsmStateData;
	}

	public bool MatchState(EFsmStateType stateType)
	{
		return this.stateType == stateType;
	}

	public override void Delete(NewFsmConfig fsmConfig)
	{
		DeleteTransitions(fsmConfig);
		if (fsmConfig.defaultStateId == id)
		{
			fsmConfig.defaultStateId = 0L;
		}
		switch (stateType)
		{
		case EFsmStateType.NewEntry:
			fsmConfig.entryStates.Remove(this);
			break;
		case EFsmStateType.NewAnyState:
			fsmConfig.anyStates.Remove(this);
			break;
		case EFsmStateType.NewExit:
			fsmConfig.exitStates.Remove(this);
			break;
		default:
			fsmConfig.GetStateMachineData(parentId).states.Remove(id);
			fsmConfig.states.Remove(this);
			break;
		}
	}
}
