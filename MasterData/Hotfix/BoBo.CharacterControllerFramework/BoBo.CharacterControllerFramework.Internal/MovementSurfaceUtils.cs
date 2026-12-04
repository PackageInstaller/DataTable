using UnityEngine;

namespace BoBo.CharacterControllerFramework.Internal;

public static class MovementSurfaceUtils
{
	private const float minSteepSlopeUp = 0.173f;

	private const float minWallUp = -0.173f;

	private const float minSlopedCeilingUp = -0.99f;

	public static MovementSurface GetMovementSurface(Vector3 normal, Vector3 upDirection, float minFloorUp)
	{
		float num = Math.Dot(normal, upDirection);
		if (num > minFloorUp)
		{
			return MovementSurface.Floor;
		}
		if (num > 0.173f)
		{
			return MovementSurface.SteepSlope;
		}
		if (num > -0.173f)
		{
			return MovementSurface.Wall;
		}
		if (num > -0.99f)
		{
			return MovementSurface.SlopedCeiling;
		}
		return MovementSurface.FlatCeiling;
	}
}
