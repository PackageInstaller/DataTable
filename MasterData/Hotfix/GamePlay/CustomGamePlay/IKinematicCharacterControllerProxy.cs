using CSnap.Math;
using UnityEngine;

namespace CustomGamePlay;

public interface IKinematicCharacterControllerProxy : ICharacterControllerProxy
{
	void ForceUnGround(float time = 0.1f);

	void SetGroundSolvingActivation(bool active);

	Collider GetGroundCollider();

	bool GetIsGrounded();

	float3 GetActualVelocity();

	float3 GetBaseVelocity();

	float3 GetActualAdditiveVelocity();

	void SetMovementSolveActive(bool enable);

	void TryProbeGround();

	void SetCapsuleCollisionsActivation(bool enable);

	object GetKinematicCharacterMotorState();

	void ApplyState(object state, bool bypassInterpolation = true);

	void PauseKccMode();

	void ActiveKccMode();

	void GetKccBounds(out float3 center, out float3 size);
}
