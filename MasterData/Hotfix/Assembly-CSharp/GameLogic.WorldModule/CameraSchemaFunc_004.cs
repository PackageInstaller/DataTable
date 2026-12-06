using UnityEngine;

namespace GameLogic.WorldModule;

public class CameraSchemaFunc_004 : CameraSchemaFunc
{
	public override void CalcPhase2(Transform target, float pathLag, Vector3 rotation, Vector3 offset, Vector3 pos, Vector3 dir, ref Vector3 dest, ref Quaternion rot)
	{
		dest = pos + offset - dir * pathLag;
		Quaternion quaternion = Quaternion.Euler(rotation);
		Vector3 forward = target.position - dest;
		forward.y = 0f;
		rot = Quaternion.LookRotation(forward) * quaternion;
	}
}
