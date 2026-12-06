using UnityEngine;

public class ABNIHCPIOEC
{
	public enum MJHDGBMEOKK
	{
		Part_Spine2,
		Part_Right_Muzzle,
		Part_Left_Muzzle,
		Part_Right_Hand,
		Part_Left_Hand,
		Part_UBody,
		Part_LookPoint,
		Part_IKAimPoint,
		Part_Head,
		Part_Camera_Target,
		Part_ShootPoint,
		Part_HitPoint,
		Part_Left_Weapon,
		Part_Right_Weapon,
		Part_Clip
	}

	public enum MKKOIKKCGML
	{
		Part_Right_Muzzle,
		Part_Gun,
		Part_Left_Muzzle,
		Part_Main_Muzzle,
		Part_Right_Hand,
		Part_Left_Hand,
		Part_UBody,
		Part_LookPoint,
		Part_Head,
		Part_Camera_Target,
		Part_ShootPoint,
		Part_HitPoint,
		Part_Leg_LeftForward,
		Part_Leg_LeftBack,
		Part_Leg_RightForward,
		Part_Leg_RightBack
	}

	public static string NBCJELKONNP = "_Root";

	public static string EOCOOCHBGJJ = "_RD";

	public static string GEJDNPPIBNH = "_weapon_l";

	public static string ODDDJJIADCN = "_weapon_r";

	public static string NDOBGMGHLLI = "Bip001";

	public static string MFDJBALKEIK = "Bip001 Pelvis";

	public static string OHCEJDCDMDL = "Bip001 Spine";

	public static string MFKKDHFONDP = "lgp_hand";

	public static string OPBBFJHPPKF = "lgp_muzzle";

	public static string KENMHCPPLBA = "lgp_muzzle";

	public static string LHFFCAAGDFE = "LookAtPoint";

	public static string PFBKANGDJHL = "IK_Aim";

	public ABNIHCPIOEC()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static Transform OPEBDNBGOKO(string BDIOPKFABNP, GameObject GFEOHPDLAHC, MJHDGBMEOKK IFDAPDNCKEJ, int GBFDGLCHEBG = 0)
	{
		string n = string.Empty;
		switch (IFDAPDNCKEJ)
		{
		case MJHDGBMEOKK.Part_Right_Hand:
			n = BDIOPKFABNP + NBCJELKONNP + "/Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Spine2/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm/Bip001 R Hand/lgp_hand_R";
			break;
		case MJHDGBMEOKK.Part_Left_Hand:
			n = BDIOPKFABNP + NBCJELKONNP + "/Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Spine2/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm/Bip001 L Hand/lgp_hand_L";
			break;
		case MJHDGBMEOKK.Part_Right_Muzzle:
			n = OPBBFJHPPKF;
			break;
		case MJHDGBMEOKK.Part_Left_Muzzle:
			n = KENMHCPPLBA;
			break;
		case MJHDGBMEOKK.Part_UBody:
			n = BDIOPKFABNP + NBCJELKONNP + "/" + NDOBGMGHLLI + "/" + MFDJBALKEIK + "/" + OHCEJDCDMDL;
			break;
		case MJHDGBMEOKK.Part_LookPoint:
			n = LHFFCAAGDFE;
			break;
		case MJHDGBMEOKK.Part_IKAimPoint:
			n = PFBKANGDJHL;
			break;
		case MJHDGBMEOKK.Part_Camera_Target:
			n = "CameraPoint";
			break;
		case MJHDGBMEOKK.Part_Head:
			n = BDIOPKFABNP + NBCJELKONNP + "/" + NDOBGMGHLLI + "/" + MFDJBALKEIK + "/" + OHCEJDCDMDL + "/Bip001 Spine1/Bip001 Spine2/Bip001 Neck/Bip001 Head";
			break;
		case MJHDGBMEOKK.Part_ShootPoint:
			n = "ShootPoints/ShootPoint";
			break;
		case MJHDGBMEOKK.Part_HitPoint:
			n = "HitPoints/HitPoint_" + GBFDGLCHEBG;
			break;
		case MJHDGBMEOKK.Part_Left_Weapon:
			n = BDIOPKFABNP + NBCJELKONNP + "/Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Spine2/Bip001 L Clavicle/Bip001 L UpperArm/Bip001 L Forearm/Bip001 L Hand/lgp_hand_L/" + BDIOPKFABNP + GEJDNPPIBNH;
			break;
		case MJHDGBMEOKK.Part_Right_Weapon:
			n = BDIOPKFABNP + NBCJELKONNP + "/Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Spine2/Bip001 R Clavicle/Bip001 R UpperArm/Bip001 R Forearm/Bip001 R Hand/lgp_hand_R/" + BDIOPKFABNP + ODDDJJIADCN;
			break;
		case MJHDGBMEOKK.Part_Spine2:
			n = BDIOPKFABNP + NBCJELKONNP + "/Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Spine2";
			break;
		}
		return GFEOHPDLAHC.transform.Find(n);
	}

	public static Transform GMCFBEEBGEF(string BDIOPKFABNP, GameObject GFEOHPDLAHC, MKKOIKKCGML IFDAPDNCKEJ)
	{
		string text = string.Empty;
		switch (IFDAPDNCKEJ)
		{
		case MKKOIKKCGML.Part_Right_Muzzle:
			text = "Root/body_control/body/body1/head/muzzle/lgp_muzzle";
			break;
		case MKKOIKKCGML.Part_Head:
			text = "Root/body_control/body/body1";
			break;
		case MKKOIKKCGML.Part_UBody:
			text = "Root/body_control/body";
			break;
		case MKKOIKKCGML.Part_Leg_LeftForward:
			text = "Root/body_control/body/frontshoulder_L1/frontleg_L1/frontleg_L2/frontleg_L3";
			break;
		case MKKOIKKCGML.Part_Camera_Target:
			text = "CameraPoint";
			break;
		case MKKOIKKCGML.Part_Leg_LeftBack:
			text = "Root/body_control/body/backshoulder_L1/backleg_L1/backleg_L2/backleg_L3";
			break;
		case MKKOIKKCGML.Part_Leg_RightForward:
			text = "Root/body_control/body/frontshoulder_R1/frontleg_R1/frontleg_R2/frontleg_R3";
			break;
		case MKKOIKKCGML.Part_Leg_RightBack:
			text = "Root/body_control/body/backshoulder_R1/backleg_R1/backleg_R2/backleg_R3";
			break;
		case MKKOIKKCGML.Part_ShootPoint:
			text = "lgp_Root";
			break;
		}
		Transform transform = GFEOHPDLAHC.transform.Find(text);
		if (transform == null)
		{
			Debug.LogError("Can not find transform [" + GFEOHPDLAHC.name + "] , The path is : " + text);
		}
		return transform;
	}
}
