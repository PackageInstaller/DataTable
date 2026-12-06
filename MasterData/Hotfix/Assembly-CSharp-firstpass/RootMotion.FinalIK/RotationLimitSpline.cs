using UnityEngine;

namespace RootMotion.FinalIK;

[HelpURL("http://www.root-motion.com/finalikdox/html/page14.html")]
[AddComponentMenu("Scripts/RootMotion.FinalIK/Rotation Limits/Rotation Limit Spline")]
public class RotationLimitSpline : RotationLimit
{
	[Range(0f, 180f)]
	public float twistLimit = 180f;

	[HideInInspector]
	public AnimationCurve spline;

	public Quaternion DLEMKEOMNHO(Quaternion LLKOLAIIBDB)
	{
		if (axis == Vector3.zero)
		{
			return LLKOLAIIBDB;
		}
		if (LLKOLAIIBDB == Quaternion.identity)
		{
			return LLKOLAIIBDB;
		}
		Vector3 vector = LLKOLAIIBDB * axis;
		float num = RotationLimit.BIJLLOHFEIA(vector, MONPOEJPDME, axis);
		if (Vector3.Dot(vector, CBEDJOKDOFH) < 0f)
		{
			num = 180f + (180f - num);
		}
		float maxDegreesDelta = spline.Evaluate(num);
		Quaternion to = Quaternion.FromToRotation(axis, vector);
		Quaternion quaternion = Quaternion.RotateTowards(Quaternion.identity, to, maxDegreesDelta);
		return Quaternion.FromToRotation(vector, quaternion * axis) * LLKOLAIIBDB;
	}

	protected override Quaternion GBPMELDOJDO(Quaternion LLKOLAIIBDB)
	{
		return RotationLimit.BDJNGNCGBAF(DLEMKEOMNHO(LLKOLAIIBDB), axis, MONPOEJPDME, twistLimit);
	}

	public void CADJKNDEIBB(Keyframe[] JMAFPFLOEDO)
	{
		spline.keys = JMAFPFLOEDO;
	}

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

	private void NBIJGMAGKOP()
	{
		Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_rotation_limit_spline.html");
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
}
