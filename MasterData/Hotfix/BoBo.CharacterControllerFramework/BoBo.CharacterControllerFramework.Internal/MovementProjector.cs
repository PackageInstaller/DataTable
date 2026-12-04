using UnityEngine;

namespace BoBo.CharacterControllerFramework.Internal;

public struct MovementProjector(Vector3 upDirection, float minFloorUp, bool preventMovingUpSteepSlope)
{
	private const float minCrossSqrMagnitude = 0.0001f;

	private Vector3 upDirection = upDirection;

	private float minFloorUp = minFloorUp;

	private bool preventMovingUpSteepSlope = preventMovingUpSteepSlope;

	public Vector3 ProjectOnSurface(Vector3 movement, Vector3 normal)
	{
		Vector3 vector;
		switch (MovementSurfaceUtils.GetMovementSurface(normal, upDirection, minFloorUp))
		{
		case MovementSurface.Floor:
			vector = Math.ProjectOnPlane(movement, normal, upDirection);
			break;
		case MovementSurface.SteepSlope:
		case MovementSurface.Wall:
			vector = Math.ProjectOnPlane(movement, normal);
			if (preventMovingUpSteepSlope && Math.Dot(vector, upDirection) > 0f)
			{
				vector = Math.ProjectOnVector(movement, Math.Cross(normal, upDirection));
			}
			break;
		default:
			vector = Math.ProjectOnPlane(movement, normal);
			break;
		}
		return vector;
	}

	public bool TryProjectOnSurfacesIntersection(Vector3 movement, Vector3 normal1, Vector3 normal2, out Vector3 projectedVector)
	{
		Vector3 v = Math.Cross(normal1, normal2);
		if (v.sqrMagnitude < 0.0001f)
		{
			projectedVector = default;
			return false;
		}
		v = Math.Normalized(v);
		MovementSurface movementSurface = MovementSurfaceUtils.GetMovementSurface(normal1, upDirection, minFloorUp);
		MovementSurface movementSurface2 = MovementSurfaceUtils.GetMovementSurface(normal2, upDirection, minFloorUp);
		if (movementSurface == MovementSurface.Floor || movementSurface2 == MovementSurface.Floor)
		{
			projectedVector = Math.ProjectOnDirection(Math.ProjectOnPlane(movement, upDirection), v);
		}
		else if (movementSurface == MovementSurface.SteepSlope || movementSurface2 == MovementSurface.SteepSlope || movementSurface == MovementSurface.Wall || movementSurface2 == MovementSurface.Wall)
		{
			projectedVector = Math.ProjectOnDirection(movement, v);
			if (preventMovingUpSteepSlope && Math.Dot(projectedVector, upDirection) > 0f)
			{
				projectedVector = new Vector3(0f, 0f, 0f);
			}
		}
		else
		{
			projectedVector = Math.ProjectOnDirection(movement, v);
		}
		return true;
	}
}
