using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Runtime;
using UnityEngine;

namespace Gameplay.Modules.BigWorld.Entity.Common.State;

public class BaseStateMachine : IFsmState, IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public StateDataType stateDataType => StateDataType.StateMachine;

	public float time { get; set; }

	public FsmBaseStateData config { get; set; }

	public FsmGlobalData blackBoard { get; set; }

	public FsmStateRuntimeData runtimeData { get; set; }

	public EFsmCharacterVelocityType calculationVelocityType { get; set; }

	public EFsmRotationModeType rotationModeType { get; set; }

	public EFsmStateTagType fsmStateTag { get; set; }

	public List<long> forceStates { get; set; }

	public EPoseLogicType poseLogicType { get; set; }

	public float transitionDuration { get; set; }

	public bool enableTransition { get; set; }

	public AnimationCurve velocityWeightCurve { get; set; }

	public void OnReset()
	{
		velocityWeightCurve = null;
		blackBoard = null;
		config = null;
		if (runtimeData != null)
		{
			ClassManager.Free(runtimeData);
			runtimeData = null;
		}
	}

	public void Initialize(EntityHandle entity)
	{
		if (runtimeData == null)
		{
			runtimeData = ClassManager.Get<FsmStateRuntimeData>();
			runtimeData.Initialize(this, entity.entity.state);
		}
	}

	public bool CanEnter(long stateId)
	{
		return true;
	}

	public void Enter(IFsmArgs args)
	{
	}

	public void OnUpdate()
	{
	}

	public void OnUpdateStateTime()
	{
	}

	public void OnLateUpdate()
	{
	}

	public void OnFixedUpdate()
	{
	}

	public void LateFixedUpdate()
	{
	}

	public bool CanLeave(long toStateId)
	{
		return true;
	}

	public bool InternalCanLeave(long toStateId)
	{
		return true;
	}

	public void Leave(long toStateId)
	{
	}

	public void Translate(Vector3 velocity, bool accumulatedVelocity, float deltaTime)
	{
	}

	public Vector3 TranslateTransform(Vector3 velocity, bool accumulatedVelocity, float deltaTime, bool applyToTransform = true)
	{
		return Vector3.zero;
	}

	public void TranslateTransform(Vector3 velocity, bool accumulatedVelocity, float deltaTime)
	{
	}

	public void Rotation()
	{
	}

	public void HandlePlayerInput()
	{
	}

	public void UpdateStateParameter()
	{
	}

	public void UpdateMovementDirectionType()
	{
	}

	public void UpdateCalculationVelocityType()
	{
	}

	public void UpdateRotationModeType()
	{
	}
}
