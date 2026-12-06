using UnityEngine;

namespace RootMotion.FinalIK;

[AddComponentMenu("Scripts/RootMotion.FinalIK/Rotation Limits/Rotation Limit Hinge")]
[HelpURL("http://www.root-motion.com/finalikdox/html/page14.html")]
public class RotationLimitHinge : RotationLimit
{
	public bool useLimits = true;

	public float min = -45f;

	public float max = 90f;

	[HideInInspector]
	public float zeroAxisDisplayOffset;

	private float LNMKCJNHPID;

	private void IAJOOEPBCPK()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 108 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private void NBIJGMAGKOP()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_rotation_limit_hinge.html");
	}

	protected override Quaternion GBPMELDOJDO(Quaternion LLKOLAIIBDB)
	{
		return ODEMGGDDGBH(LLKOLAIIBDB);
	}

	private void MHLDOJEEPEP()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 108 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private Quaternion ODEMGGDDGBH(Quaternion LLKOLAIIBDB)
	{
		if (min == 0f && max == 0f && useLimits)
		{
			return Quaternion.AngleAxis(0f, axis);
		}
		Quaternion quaternion = RotationLimit.GOIPKOLGAKJ(LLKOLAIIBDB, axis);
		if (!useLimits)
		{
			return quaternion;
		}
		Vector3 vector = Quaternion.Inverse(Quaternion.AngleAxis(LNMKCJNHPID, axis) * Quaternion.LookRotation(MONPOEJPDME, axis)) * quaternion * MONPOEJPDME;
		float num = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
		LNMKCJNHPID = Mathf.Clamp(LNMKCJNHPID + num, min, max);
		return Quaternion.AngleAxis(LNMKCJNHPID, axis);
	}

	private void HGMJLKIPJEB()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: starg 108 (out-of-bounds)*/;
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}
}
