using System;
using UnityEngine;

public static class EffectFitUtility
{
	public static void DoFitCollisionMove(GameObject go, RaycastHit hit, bool fitColMoveRot, float fitColAngleLimit, bool fitColMovePos, float fitColMovePosHeight)
	{
		Vector3 normal = hit.normal;
		normal.y = Mathf.Abs(normal.y);
		if (fitColMoveRot)
		{
			if (Vector3.Angle(go.transform.up, normal) <= fitColAngleLimit)
			{
				RotateTowards(go, normal);
			}
			else
			{
				RotateTowards(go, Vector3.RotateTowards(go.transform.up, normal, MathF.PI / 180f * fitColAngleLimit, 0f));
			}
		}
		if (fitColMovePos)
		{
			Vector3 position = hit.point + normal * fitColMovePosHeight;
			go.transform.position = position;
		}
	}

	public static void RotateTowards(GameObject go, Vector3 newUp)
	{
		Quaternion rotation = Quaternion.FromToRotation(go.transform.up, newUp) * go.transform.rotation;
		go.transform.rotation = rotation;
	}

	public static bool IsGamePlaying()
	{
		return Application.isPlaying;
	}
}
