using CSnap.Math;
using UnityEngine;
using UnityEngine.AI;

namespace CSnap.Core;

public static class MathExtend
{
	public static bool GetSimpleGroundHeight(Vector3 pos, out float height, out Vector3 normal, int areaMask = 1)
	{
		Vector3 zero = Vector3.zero;
		zero.x = pos.x;
		zero.y = pos.y;
		zero.z = pos.z - 9999.9f;
		height = -1f;
		normal = Vector3.zero;
		if (NavMesh.Raycast(pos, zero, out var hit, areaMask))
		{
			normal = hit.normal;
			height = hit.position.z;
			return true;
		}
		return false;
	}

	public static bool GetSimpleGroundHeightWithFloor(Vector3 pos, out float height, out Vector3 normal, int areaMask = 1)
	{
		if (GetSimpleGroundHeight(pos, out height, out normal, areaMask))
		{
			height = math.max(pos.z, height);
			return true;
		}
		return false;
	}
}
