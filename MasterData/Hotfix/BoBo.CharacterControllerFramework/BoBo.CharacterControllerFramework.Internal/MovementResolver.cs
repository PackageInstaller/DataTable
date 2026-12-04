using UnityEngine;

namespace BoBo.CharacterControllerFramework.Internal;

public struct MovementResolver(Vector3 upDirection, float minFloorUp)
{
	private Vector3 upDirection = upDirection;

	private float minFloorUp = minFloorUp;

	public Vector3 GetMovementOneSurface(Vector3 movement, Vector3 normal, bool canClimbSteepSlope, bool forceFloorProjection)
	{
		MovementProjector movementProjector = new MovementProjector(upDirection, minFloorUp, !canClimbSteepSlope);
		if ((forceFloorProjection && MovementSurfaceUtils.GetMovementSurface(normal, upDirection, minFloorUp) == MovementSurface.Floor) || Math.Dot(movement, normal) < 0f)
		{
			return movementProjector.ProjectOnSurface(movement, normal);
		}
		return movement;
	}

	public Vector3 GetMovementTwoSurfaces(Vector3 movement, Vector3 normal1, Vector3 normal2, bool canClimbSteepSlope, bool forceFloorProjection)
	{
		MovementProjector movementProjector = new MovementProjector(upDirection, minFloorUp, !canClimbSteepSlope);
		Vector3 projectedVector;
		if (forceFloorProjection && IsThereAnyFloor(normal1, normal2, out var isFloor, out var isFloor2))
		{
			if (isFloor)
			{
				projectedVector = movementProjector.ProjectOnSurface(movement, normal1);
				if (Math.Dot(projectedVector, normal2) >= 0f)
				{
					return projectedVector;
				}
			}
			if (isFloor2)
			{
				projectedVector = movementProjector.ProjectOnSurface(movement, normal2);
				if (Math.Dot(projectedVector, normal1) >= 0f)
				{
					return projectedVector;
				}
			}
		}
		else
		{
			float num = Math.Dot(movement, normal1);
			float num2 = Math.Dot(movement, normal2);
			if (num >= 0f && num2 >= 0f)
			{
				return movement;
			}
			if (num < 0f)
			{
				projectedVector = movementProjector.ProjectOnSurface(movement, normal1);
				if (Math.Dot(projectedVector, normal2) >= 0f)
				{
					return projectedVector;
				}
			}
			if (num2 < 0f)
			{
				projectedVector = movementProjector.ProjectOnSurface(movement, normal2);
				if (Math.Dot(projectedVector, normal1) >= 0f)
				{
					return projectedVector;
				}
			}
		}
		if (movementProjector.TryProjectOnSurfacesIntersection(movement, normal1, normal2, out projectedVector))
		{
			return projectedVector;
		}
		return new Vector3(0f, 0f, 0f);
	}

	private bool IsThereAnyFloor(Vector3 normal1, Vector3 normal2, out bool isFloor1, out bool isFloor2)
	{
		isFloor1 = MovementSurfaceUtils.GetMovementSurface(normal1, upDirection, minFloorUp) == MovementSurface.Floor;
		isFloor2 = MovementSurfaceUtils.GetMovementSurface(normal2, upDirection, minFloorUp) == MovementSurface.Floor;
		return isFloor1 | isFloor2;
	}
}
