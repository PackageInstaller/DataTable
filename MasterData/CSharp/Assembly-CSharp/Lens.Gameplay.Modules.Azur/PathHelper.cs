using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public static class PathHelper
{
	private const float ZERO_SEGMENT_CHECK_SQR_THRESHOLD = 1E-06f;

	private const float POINT_SEGMENT_DIST_SQR_THRESHOLD = 0.01f;

	public static int DetermineStartIndex(List<Vector3> path, Vector3 currentPos, Vector3 currentForward)
	{
		if (path.Count <= 1)
		{
			return 0;
		}
		Vector3 vector = currentPos;
		vector.y = 0f;
		int num = 0;
		Vector3 vector2 = path.get_Item(num);
		vector2.y = 0f;
		int num2 = num + 1;
		Vector3 rhs = Vector3.zero;
		float num3 = (vector - vector2).sqrMagnitude;
		while (num2 < path.Count)
		{
			Vector3 vector3 = path.get_Item(num2);
			vector3.y = 0f;
			Vector3 vector4 = vector2;
			Vector3 vector5 = vector3 - vector2;
			float sqrMagnitude = vector5.sqrMagnitude;
			if (sqrMagnitude > 1E-06f)
			{
				float num4 = Vector3.Dot(vector - vector2, vector5) / sqrMagnitude;
				if (num4 < 0f)
				{
					break;
				}
				num4 = Mathf.Min(num4, 1f);
				vector4 = vector2 + num4 * vector5;
			}
			float sqrMagnitude2 = (vector - vector4).sqrMagnitude;
			if (sqrMagnitude2 > num3)
			{
				break;
			}
			num++;
			num2 = num + 1;
			vector2 = vector3;
			rhs = vector5;
			num3 = sqrMagnitude2;
		}
		if (num3 < 0.01f)
		{
			return num;
		}
		Vector3 lhs = currentForward;
		lhs.y = 0f;
		if (Vector3.Dot(lhs, rhs) > 0f)
		{
			return num;
		}
		return 0;
	}
}
