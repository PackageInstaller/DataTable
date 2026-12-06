using System;
using System.Reflection;
using UnityEngine;

public class ABAFGIKHOGL
{
	public static HumanBodyBones ENBBIMPKEEO(AvatarIKGoal AEHIDABFPCH)
	{
		HumanBodyBones result = HumanBodyBones.LastBone;
		switch (AEHIDABFPCH)
		{
		case AvatarIKGoal.LeftFoot:
			result = HumanBodyBones.LeftFoot;
			break;
		case AvatarIKGoal.RightFoot:
			result = HumanBodyBones.RightFoot;
			break;
		case AvatarIKGoal.LeftHand:
			result = HumanBodyBones.LeftHand;
			break;
		case AvatarIKGoal.RightHand:
			result = HumanBodyBones.RightHand;
			break;
		}
		return result;
	}

	public static Quaternion IBPBKIIFEDD(Avatar AFMGAJCPLGL, AvatarIKGoal AEHIDABFPCH)
	{
		int num = (int)ENBBIMPKEEO(AEHIDABFPCH);
		if (num == 55)
		{
			throw new InvalidOperationException("Invalid human id.");
		}
		MethodInfo method = typeof(Avatar).GetMethod("GetPostRotation", BindingFlags.Instance | BindingFlags.NonPublic);
		if (method == null)
		{
			throw new InvalidOperationException("Cannot find GetPostRotation method.");
		}
		return (Quaternion)method.Invoke(AFMGAJCPLGL, new object[1] { num });
	}

	public static JDHPHCEGJEB KPKCAKJGFLE(Avatar AFMGAJCPLGL, float JKGHMEHMEOG, AvatarIKGoal AEHIDABFPCH, JDHPHCEGJEB GJOLAHBLHMD, JDHPHCEGJEB FANBKGCOFNO)
	{
		int num = (int)ENBBIMPKEEO(AEHIDABFPCH);
		if (num == 55)
		{
			throw new InvalidOperationException("Invalid human id.");
		}
		MethodInfo method = typeof(Avatar).GetMethod("GetAxisLength", BindingFlags.Instance | BindingFlags.NonPublic);
		if (method == null)
		{
			throw new InvalidOperationException("Cannot find GetAxisLength method.");
		}
		MethodInfo method2 = typeof(Avatar).GetMethod("GetPostRotation", BindingFlags.Instance | BindingFlags.NonPublic);
		if (method2 == null)
		{
			throw new InvalidOperationException("Cannot find GetPostRotation method.");
		}
		Quaternion quaternion = (Quaternion)method2.Invoke(AFMGAJCPLGL, new object[1] { num });
		JDHPHCEGJEB jDHPHCEGJEB = new JDHPHCEGJEB(FANBKGCOFNO.GIANBBJADPH, FANBKGCOFNO.HFPNIAIPPMH * quaternion);
		if (AEHIDABFPCH == AvatarIKGoal.LeftFoot || AEHIDABFPCH == AvatarIKGoal.RightFoot)
		{
			float x = (float)method.Invoke(AFMGAJCPLGL, new object[1] { num });
			Vector3 vector = new Vector3(x, 0f, 0f);
			jDHPHCEGJEB.GIANBBJADPH += jDHPHCEGJEB.HFPNIAIPPMH * vector;
		}
		Quaternion quaternion2 = Quaternion.Inverse(GJOLAHBLHMD.HFPNIAIPPMH);
		jDHPHCEGJEB.GIANBBJADPH = quaternion2 * (jDHPHCEGJEB.GIANBBJADPH - GJOLAHBLHMD.GIANBBJADPH);
		jDHPHCEGJEB.HFPNIAIPPMH = quaternion2 * jDHPHCEGJEB.HFPNIAIPPMH;
		jDHPHCEGJEB.GIANBBJADPH /= JKGHMEHMEOG;
		jDHPHCEGJEB.HFPNIAIPPMH = Quaternion.LookRotation(jDHPHCEGJEB.HFPNIAIPPMH * Vector3.forward, jDHPHCEGJEB.HFPNIAIPPMH * Vector3.up);
		return jDHPHCEGJEB;
	}

	public ABAFGIKHOGL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}
}
