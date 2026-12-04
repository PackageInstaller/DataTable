using System;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

public struct OBBRect
{
	public Vector3 center { get; private set; }

	public double rotation { get; private set; }

	public Vector2 halfSize { get; private set; }

	public Vector2 axissX { get; private set; }

	public Vector2 axissZ { get; private set; }

	public OBBRect(Vector3 center, Vector3 size, float yRotation)
	{
		this.center = center;
		halfSize = new Vector2(size.x / 2f, size.z / 2f);
		rotation = (double)yRotation * Math.PI / 180.0;
		axissX = new Vector2((float)Math.Cos(rotation), 0f - (float)Math.Sin(rotation));
		axissZ = new Vector2(0f - axissX.y, axissX.x);
	}

	public float Dot(Vector2 a, Vector2 b)
	{
		return Mathf.Abs(a.x * b.x + a.y * b.y);
	}

	public float GetProjectionRadius(Vector2 axis)
	{
		return halfSize.x * Dot(axissX, axis) + halfSize.y * Dot(axissZ, axis);
	}

	private bool CheckProjection(ref OBBRect other, ref Vector2 curVector2, ref Vector2 distanceVector)
	{
		if (GetProjectionRadius(curVector2) + other.GetProjectionRadius(curVector2) <= Dot(distanceVector, curVector2))
		{
			return true;
		}
		return false;
	}

	public bool IsIntersecting(OBBRect other)
	{
		Vector2 distanceVector = new Vector2(center.x - other.center.x, center.z - other.center.z);
		Vector2 curVector = axissX;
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
}
