using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Runtime;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IFsmState : IClass
{
	StateDataType stateDataType { get; }

	float time { get; set; }

	FsmBaseStateData config { get; set; }

	FsmGlobalData blackBoard { get; set; }

	FsmStateRuntimeData runtimeData { get; set; }

	EFsmCharacterVelocityType calculationVelocityType { get; set; }

	EFsmRotationModeType rotationModeType { get; set; }

	EFsmStateTagType fsmStateTag { get; set; }

	List<long> forceStates { get; set; }

	EPoseLogicType poseLogicType { get; set; }

	float transitionDuration { get; set; }

	bool enableTransition { get; set; }

	AnimationCurve velocityWeightCurve { get; set; }

	void Initialize(EntityHandle entityHandle);

	bool CanEnter(long stateId);

	void Enter(IFsmArgs args);

	void OnUpdate();

	void OnUpdateStateTime();

	void OnLateUpdate();

	void OnFixedUpdate();

	void LateFixedUpdate();

	bool CanLeave(long toStateId);

	bool InternalCanLeave(long toStateId);

	void Leave(long toStateId);

	void Translate(Vector3 velocity, bool accumulatedVelocity, float deltaTime);

	Vector3 TranslateTransform(Vector3 velocity, bool accumulatedVelocity, float deltaTime, bool applyToTransform = true);

	void Rotation();

	void HandlePlayerInput();

	void UpdateStateParameter();

	void UpdateMovementDirectionType();

	void UpdateCalculationVelocityType();

	void UpdateRotationModeType();
}
