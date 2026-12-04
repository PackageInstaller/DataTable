using System;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.Logic;

public struct FixedOBBRect
{
	public Vector3Logic center { get; private set; }

	public float rotationRad { get; private set; }

	public Vector2Logic halfSize { get; private set; }

	public Vector2Logic axissX { get; private set; }

	public Vector2Logic axissZ { get; private set; }

	public FixedOBBRect(Vector3Logic center, Vector3Logic size, float yRotation)
	{
		this.center = center;
		halfSize = new Vector2Logic(size.x / 2f, size.z / 2f);
		rotationRad = yRotation * MathLogic.Deg2Rad;
		axissX = new Vector2Logic((float)Math.Cos(rotationRad), 0f - (float)Math.Sin(rotationRad));
		axissZ = new Vector2Logic(0f - axissX.y, axissX.x);
	}

	public float Dot(Vector2Logic a, Vector2Logic b)
	{
		return Math.Abs(a.x * b.x + a.y * b.y);
	}

	public float GetProjectionRadius(Vector2Logic axis)
	{
		return halfSize.x * Dot(axissX, axis) + halfSize.y * Dot(axissZ, axis);
	}

	private bool CheckProjection(ref FixedOBBRect other, ref Vector2Logic curVector2, ref Vector2Logic distanceVector)
	{
		if (GetProjectionRadius(curVector2) + other.GetProjectionRadius(curVector2) <= Dot(distanceVector, curVector2))
		{
			return true;
		}
		return false;
	}

	public bool IsIntersecting(FixedOBBRect other)
	{
		Vector2Logic distanceVector = new Vector2Logic(center.x - other.center.x, center.z - other.center.z);
		Vector2Logic curVector = axissX;
		if (CheckProjection(ref other, ref curVector, ref distanceVector))
		{
			return false;
		}
		curVector = axissZ;
		if (CheckProjection(ref other, ref curVector, ref distanceVector))
		{
			return false;
		}
		curVector = other.axissX;
		if (CheckProjection(ref other, ref curVector, ref distanceVector))
		{
			return false;
		}
		curVector = other.axissZ;
		if (CheckProjection(ref other, ref curVector, ref distanceVector))
		{
			return false;
		}
		return true;
	}

	public bool Contains(Vector2Logic point)
	{
		Vector2Logic vector2Logic = point - new Vector2Logic(center.x, center.z);
		float value = vector2Logic.x * axissX.x + vector2Logic.y * axissX.y;
		float value2 = vector2Logic.x * axissZ.x + vector2Logic.y * axissZ.y;
		if (Math.Abs(value) <= halfSize.x)
		{
			return Math.Abs(value2) <= halfSize.y;
		}
		return false;
	}
}
