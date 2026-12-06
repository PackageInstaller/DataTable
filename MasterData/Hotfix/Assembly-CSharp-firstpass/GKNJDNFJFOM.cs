using RootMotion;
using UnityEngine;

public class GKNJDNFJFOM
{
	public static Vector3 DABFGEAIMIC(Axis AINAKKLMPEA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Invalid branch target*/;
	}

	public static Axis LHDIOLOGBCI(Transform GIANBBJADPH, Vector3 NMKNAJPAIIM)
	{
		Vector3 vector = KFMCCLDMGFN(GIANBBJADPH, NMKNAJPAIIM);
		if (vector == Vector3.right)
		{
			return Axis.X;
		}
		if (vector == Vector3.up)
		{
			return Axis.Y;
		}
		return Axis.Z;
	}

	public static Axis INGHFJLGLBJ(Vector3 NECKPKCEBJM)
	{
		float num = Mathf.Abs(NECKPKCEBJM.x);
		float num2 = Mathf.Abs(NECKPKCEBJM.y);
		float num3 = Mathf.Abs(NECKPKCEBJM.z);
		Axis result = Axis.X;
		if (num2 > num && num2 > num3)
		{
			result = Axis.Y;
		}
		if (num3 > num && num3 > num2)
		{
			result = Axis.Z;
		}
		return result;
	}

	public static Vector3 FGEIKKHLOJJ(Quaternion JEOBKKJDPFE, Vector3 MAFGBGEHLBJ)
	{
		MAFGBGEHLBJ = MAFGBGEHLBJ.normalized;
		Vector3 result = Vector3.right;
		float num = Mathf.Abs(Vector3.Dot(Vector3.Normalize(JEOBKKJDPFE * Vector3.right), MAFGBGEHLBJ));
		float num2 = Mathf.Abs(Vector3.Dot(Vector3.Normalize(JEOBKKJDPFE * Vector3.up), MAFGBGEHLBJ));
		if (num2 > num)
		{
			result = Vector3.up;
		}
		float num3 = Mathf.Abs(Vector3.Dot(Vector3.Normalize(JEOBKKJDPFE * Vector3.forward), MAFGBGEHLBJ));
		if (num3 > num && num3 > num2)
		{
			result = Vector3.forward;
		}
		return result;
	}

	public static Vector3 FGEIKKHLOJJ(Transform GIANBBJADPH, Vector3 MAFGBGEHLBJ)
	{
		return FGEIKKHLOJJ(GIANBBJADPH.rotation, MAFGBGEHLBJ);
	}

	public GKNJDNFJFOM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	public static Vector3 KFMCCLDMGFN(Transform GIANBBJADPH, Vector3 NMKNAJPAIIM)
	{
		return FGEIKKHLOJJ(GIANBBJADPH, NMKNAJPAIIM - GIANBBJADPH.position);
	}

	public static Axis FFGAMBKKKMK(Transform GIANBBJADPH, Vector3 MAFGBGEHLBJ)
	{
		Vector3 vector = FGEIKKHLOJJ(GIANBBJADPH, MAFGBGEHLBJ);
		if (vector == Vector3.right)
		{
			return Axis.X;
		}
		if (vector == Vector3.up)
		{
			return Axis.Y;
		}
		return Axis.Z;
	}
}
