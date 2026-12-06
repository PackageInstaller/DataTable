using System;
using UnityEngine;

namespace RootMotion.FinalIK;

public class AimPoser : MonoBehaviour
{
	[Serializable]
	public class Pose
	{
		public bool visualize = true;

		public string name;

		public Vector3 direction;

		public float yaw = 75f;

		public float pitch = 45f;

		private float angleBuffer;

		public void FOFAGMKJEOC(float IMBDBDFDNLH)
		{
			angleBuffer = IMBDBDFDNLH;
		}

		public bool EFLOKNPOFHD(Vector3 GLMFLEDLPEK)
		{
			if (direction == Vector3.zero)
			{
				return false;
			}
			if (yaw <= 0f || pitch <= 0f)
			{
				return false;
			}
			if (yaw < 180f)
			{
				Vector3 vector = new Vector3(direction.x, 0f, direction.z);
				if (vector == Vector3.zero)
				{
					vector = Vector3.forward;
				}
				if (Vector3.Angle(new Vector3(GLMFLEDLPEK.x, 0f, GLMFLEDLPEK.z), vector) > yaw + angleBuffer)
				{
					return false;
				}
			}
			if (pitch >= 180f)
			{
				return true;
			}
			float num = Vector3.Angle(Vector3.up, direction);
			return Mathf.Abs(Vector3.Angle(Vector3.up, GLMFLEDLPEK) - num) < pitch + angleBuffer;
		}
	}

	public float angleBuffer = 5f;

	public Pose[] poses = new Pose[0];

	public void MKHNAILOMPB(Pose HOCIPHHIENE)
	{
		for (int i = 0; i < poses.Length; i++)
		{
			poses[i].FOFAGMKJEOC((poses[i] == HOCIPHHIENE) ? angleBuffer : 0f);
		}
	}

	public Pose JLFEJCKPBAK(Vector3 OPEOLLLGCAL)
	{
		if (poses.Length == 0)
		{
			return null;
		}
		for (int i = 0; i < poses.Length - 1; i++)
		{
			if (poses[i].EFLOKNPOFHD(OPEOLLLGCAL))
			{
				return poses[i];
			}
		}
		return poses[poses.Length - 1];
	}
}
