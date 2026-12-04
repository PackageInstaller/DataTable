using System;
using UnityEngine;

namespace KinematicCharacterController;

[Serializable]
public struct KinematicCharacterMotorState
{
	public Vector3 Position;

	public Quaternion Rotation;

	public Vector3 BaseVelocity;

	public Vector3 AdditiveVelocity;

	public bool MustUnground;

	public float MustUngroundTime;

	public bool LastMovementIterationFoundAnyGround;

	public CharacterTransientGroundingReport GroundingStatus;

	public Rigidbody AttachedRigidbody;

	public Vector3 AttachedRigidbodyVelocity;
}
