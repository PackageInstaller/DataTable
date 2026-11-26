using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class FsmStateData2
{
	public Vector2 position;

	public EFsmStateType stateType;

	public EFsmCharacterVelocityType calculationVelocityType;

	public EFsmRotationModeType rotationModeType = EFsmRotationModeType.OrientToMovement;

	public List<FsmTransitionConfig2> transitionsConfig;

	public EPoseLogicType poseLogicType;

	public EFsmStateTagType fsmStateTag;

	public List<EFsmStateType> forceStates;

	public FsmStateData2 Copy()
	{
		FsmStateData2 fsmStateData = new FsmStateData2
		{
			position = position,
			stateType = stateType,
			calculationVelocityType = calculationVelocityType,
			rotationModeType = rotationModeType,
			poseLogicType = poseLogicType,
			transitionsConfig = new List<FsmTransitionConfig2>(transitionsConfig.Count),
			forceStates = new List<EFsmStateType>()
		};
		foreach (FsmTransitionConfig2 item in transitionsConfig)
		{
			fsmStateData.transitionsConfig.Add(item.Copy());
		}
		foreach (EFsmStateType forceState in forceStates)
		{
			fsmStateData.forceStates.Add(forceState);
		}
		return fsmStateData;
	}
}
