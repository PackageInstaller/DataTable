using UnityEngine;

namespace CSnap.Client;

public class RadarCircleMapModifier : IMapModifier
{
	private float Radius = 120f;

	public void Init(Transform mask)
	{
	}

	public void SetRoomSize(Vector2 roomSize)
	{
	}

	public bool CheckInBounds(Vector2 hudPosition, float radius = 0f)
	{
		float magnitude = hudPosition.magnitude;
		float num = Radius + radius;
		return magnitude < num;
	}

	public Vector2 KeepInBounds(Vector2 hudPosition, out bool outOfBounds)
	{
		outOfBounds = false;
		float magnitude = hudPosition.magnitude;
		float radius = Radius;
		outOfBounds = magnitude >= radius;
		if (outOfBounds)
		{
			hudPosition = hudPosition.normalized * Radius;
		}
		return hudPosition;
	}

	public void ModifierMapState(ref bool lockRotation, ref bool keepCenter)
	{
		lockRotation = true;
		keepCenter = true;
	}

	public Vector2 KeepInBounds(Vector2 hudPosition, out bool outOfBounds, float radius = 0f)
	{
		outOfBounds = false;
		float magnitude = hudPosition.magnitude;
		float num = Radius + radius;
		outOfBounds = magnitude >= num;
		if (outOfBounds)
		{
			hudPosition = hudPosition.normalized * Radius;
		}
		return hudPosition;
	}
}
