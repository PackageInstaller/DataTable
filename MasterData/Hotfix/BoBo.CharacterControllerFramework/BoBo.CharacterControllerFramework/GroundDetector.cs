using System;
using BoBo.CharacterControllerFramework.Internal;
using UnityEngine;

namespace BoBo.CharacterControllerFramework;

public class GroundDetector : MonoBehaviour
{
	[SerializeField]
	[Min(0f)]
	[Tooltip("Small tolerance distance so that ground is detected even if the capsule is not directly touching it but just close enough.")]
	private float tolerance = 0.05f;

	private CharacterCapsule capsule;

	private CharacterMovementComponent movementComponent;

	private LayerMask collisionMask;

	private Collider collider;

	private Vector3 upDirection;

	private float capsuleRadius;

	private float contactOffset;

	private float minFloorUp;

	private void Start()
	{
		capsule = GetComponent<CharacterCapsule>();
		movementComponent = GetComponent<CharacterMovementComponent>();
	}

	public bool DetectGround(out GroundInfo groundInfo)
	{
		UpdateCachedValues();
		Vector3 lowerHemisphereCenter = capsule.LowerHemisphereCenter;
		Vector3 center = lowerHemisphereCenter;
		Vector3 descentDirection = -upDirection;
		float descentLenght = tolerance;
		SweepTestsWithPadding.SweepTestSphere(center, capsuleRadius, descentDirection, descentLenght, contactOffset, collisionMask, collider, out var result);
		if (!result.hasHit)
		{
			groundInfo = default;
			return false;
		}
		ref RaycastHit hit = ref result.hit;
		if (CheckFloorOnPoint(hit.point, hit.normal, out var floorNormal))
		{
			groundInfo = new GroundInfo(hit.point, floorNormal, hit.normal, hit.collider, isOnFloor: true);
			return true;
		}
		float num = tolerance - result.safeDistance;
		if (num < 1E-10f)
		{
			groundInfo = new GroundInfo(hit.point, hit.normal, hit.normal, hit.collider, isOnFloor: false);
			return true;
		}
		center -= result.safeDistance * upDirection;
		MathUtils.CalculateSteepestDescentVector(hit.normal, num, upDirection, out descentDirection, out descentLenght);
		SweepTestsWithPadding.SweepTestSphere(center, capsuleRadius, descentDirection, descentLenght, contactOffset, collisionMask, collider, out var result2);
		if (!result2.hasHit)
		{
			groundInfo = new GroundInfo(hit.point, hit.normal, hit.normal, hit.collider, isOnFloor: false);
			return true;
		}
		ref RaycastHit hit2 = ref result2.hit;
		if (!MathUtils.IsPointWithinDistanceFromLine(hit2.point, lowerHemisphereCenter, upDirection, capsuleRadius))
		{
			groundInfo = new GroundInfo(hit.point, hit.normal, hit.normal, hit.collider, isOnFloor: false);
			return true;
		}
		if (CheckFloorOnPoint(hit2.point, hit2.normal, out floorNormal))
		{
			groundInfo = new GroundInfo(hit2.point, floorNormal, hit2.normal, hit2.collider, isOnFloor: true);
			return true;
		}
		groundInfo = new GroundInfo(hit.point, hit.normal, hit.normal, hit.collider, isOnFloor: false);
		return true;
	}

	private void UpdateCachedValues()
	{
		collider = capsule.Collider;
		collisionMask = capsule.CollisionMask;
		upDirection = capsule.UpDirection;
		capsuleRadius = capsule.Radius;
		contactOffset = capsule.contactOffset;
		minFloorUp = Mathf.Cos(MathF.PI / 180f * movementComponent.maxFloorAngle);
	}

	private bool CheckFloorOnPoint(Vector3 position, Vector3 normal, out Vector3 floorNormal)
	{
		if (BoBo.CharacterControllerFramework.Internal.Math.Dot(normal, upDirection) < 0f)
		{
			floorNormal = default;
			return false;
		}
		bool flag = StepDetectionUtils.CheckFloorAbovePoint(position, capsuleRadius, minFloorUp, upDirection, collisionMask, collider, out var floorHit);
		if (MovementSurfaceUtils.GetMovementSurface(normal, upDirection, minFloorUp) == MovementSurface.Floor)
		{
			if (flag)
			{
				floorNormal = ((BoBo.CharacterControllerFramework.Internal.Math.Dot(floorHit.normal - normal, upDirection) > 0f) ? floorHit.normal : normal);
			}
			else
			{
				floorNormal = normal;
			}
			return true;
		}
		if (flag)
		{
			floorNormal = floorHit.normal;
			return true;
		}
		floorNormal = default;
		return false;
	}
}
