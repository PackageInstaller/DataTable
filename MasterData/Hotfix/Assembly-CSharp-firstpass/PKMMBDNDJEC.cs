using System;
using UnityEngine;

public static class PKMMBDNDJEC
{
	[Serializable]
	public enum BoneType
	{
		Unassigned,
		Spine,
		Head,
		Arm,
		Leg,
		Tail,
		Eye
	}

	[Serializable]
	public enum BoneSide
	{
		Center,
		Left,
		Right
	}

	public static string[] ABKPENMEIJA = new string[9] { " L ", "_L_", "-L-", " l ", "_l_", "-l-", "Left", "left", "CATRigL" };

	public static string[] ENKHPECJMLN = new string[9] { " R ", "_R_", "-R-", " r ", "_r_", "-r-", "Right", "right", "CATRigR" };

	public static string[] GEJIEOMFKHL = new string[16]
	{
		"Spine", "spine", "Pelvis", "pelvis", "Root", "root", "Torso", "torso", "Body", "body",
		"Hips", "hips", "Neck", "neck", "Chest", "chest"
	};

	public static string[] CLCIOHDCJCJ = new string[2] { "Head", "head" };

	public static string[] JNMBCMDKJED = new string[10] { "Arm", "arm", "Hand", "hand", "Wrist", "Wrist", "Elbow", "elbow", "Palm", "palm" };

	public static string[] JKFFKNHGLHD = new string[16]
	{
		"Leg", "leg", "Thigh", "thigh", "Calf", "calf", "Femur", "femur", "Knee", "knee",
		"Foot", "foot", "Ankle", "ankle", "Hip", "hip"
	};

	public static string[] DENCHHEMEHJ = new string[2] { "Tail", "tail" };

	public static string[] LEBBMPAPANA = new string[2] { "Eye", "eye" };

	public static string[] MKJOMFAKBGG = new string[6] { "Nub", "Dummy", "dummy", "Tip", "IK", "Mesh" };

	public static string[] BHKLFFKADPA = new string[2] { "Head", "head" };

	public static string[] INDGICFJNGD = new string[2] { "Top", "End" };

	public static string[] AGMADAOCAAD = new string[19]
	{
		"Collar", "collar", "Clavicle", "clavicle", "Finger", "finger", "Index", "index", "Mid", "mid",
		"Pinky", "pinky", "Ring", "Thumb", "thumb", "Adjust", "adjust", "Twist", "twist"
	};

	public static string[] IDHLDDKEGFA = new string[7] { "Toe", "toe", "Platform", "Adjust", "adjust", "Twist", "twist" };

	public static string[] GINAMGHBGGG = new string[0];

	public static string[] OIIOJOAGHHC = new string[6] { "Lid", "lid", "Brow", "brow", "Lash", "lash" };

	public static string[] EEGEHJJIGOL = new string[4] { "Pelvis", "pelvis", "Hip", "hip" };

	public static string[] MFCBCEADHPJ = new string[6] { "Hand", "hand", "Wrist", "wrist", "Palm", "palm" };

	public static string[] EPHLMOAEEOJ = new string[4] { "Foot", "foot", "Ankle", "ankle" };

	private static bool CNIKPLACIKF(string KKNFIACAEKE, string NKEOHDPNEPN)
	{
		return KKNFIACAEKE.Substring(KKNFIACAEKE.Length - 1, 1) == NKEOHDPNEPN;
	}

	private static bool OMJNNHLFLEA(string KKNFIACAEKE)
	{
		if (LPKJLDIEBII(KKNFIACAEKE, DENCHHEMEHJ))
		{
			return !AELOOBJFMAK(KKNFIACAEKE, GINAMGHBGGG);
		}
		return false;
	}

	private static bool GHOKPLLLMCH(string KKNFIACAEKE)
	{
		if (LPKJLDIEBII(KKNFIACAEKE, JKFFKNHGLHD))
		{
			return !AELOOBJFMAK(KKNFIACAEKE, IDHLDDKEGFA);
		}
		return false;
	}

	private static bool OCIDBBHAIGP(string KKNFIACAEKE)
	{
		if (!LPKJLDIEBII(KKNFIACAEKE, ABKPENMEIJA) && !(AFGGAONLFBE(KKNFIACAEKE) == "L"))
		{
			return NBFOAFEONCE(KKNFIACAEKE) == "L";
		}
		return true;
	}

	private static bool PFNODBGJABP(string KKNFIACAEKE)
	{
		if (LPKJLDIEBII(KKNFIACAEKE, CLCIOHDCJCJ))
		{
			return !AELOOBJFMAK(KKNFIACAEKE, INDGICFJNGD);
		}
		return false;
	}

	private static bool MDEKDDLDHPE(string KKNFIACAEKE, string[] MNMFBNJGJFC)
	{
		foreach (string nKEOHDPNEPN in MNMFBNJGJFC)
		{
			if (CNIKPLACIKF(KKNFIACAEKE, nKEOHDPNEPN))
			{
				return true;
			}
		}
		return false;
	}

	private static bool LPKJLDIEBII(string KKNFIACAEKE, string[] MNMFBNJGJFC)
	{
		if (AELOOBJFMAK(KKNFIACAEKE, MKJOMFAKBGG))
		{
			return false;
		}
		foreach (string value in MNMFBNJGJFC)
		{
			if (KKNFIACAEKE.Contains(value))
			{
				return true;
			}
		}
		return false;
	}

	private static bool FMMBNIDCIAG(string KKNFIACAEKE)
	{
		if (!LPKJLDIEBII(KKNFIACAEKE, ENKHPECJMLN) && !(AFGGAONLFBE(KKNFIACAEKE) == "R"))
		{
			return NBFOAFEONCE(KKNFIACAEKE) == "R";
		}
		return true;
	}

	public static Transform AIJDBFHKCBJ(Transform[] NINHNGHMLKN, BoneType KCHNFGCFAOM, BoneSide JGPDCOODGFP = BoneSide.Center, params string[][] FBPBJOLOAEI)
	{
		return KDEJGFEIAAP(OPACFNDLHHA(KCHNFGCFAOM, JGPDCOODGFP, NINHNGHMLKN), FBPBJOLOAEI);
	}

	private static bool LFKELIGLLAD(string KKNFIACAEKE)
	{
		if (LPKJLDIEBII(KKNFIACAEKE, JNMBCMDKJED))
		{
			return !AELOOBJFMAK(KKNFIACAEKE, AGMADAOCAAD);
		}
		return false;
	}

	public static Transform[] OPACFNDLHHA(BoneType KCHNFGCFAOM, BoneSide JGPDCOODGFP, Transform[] MNDEJEILIJC)
	{
		Transform[] mNDEJEILIJC = HJDJBHJDOHN(KCHNFGCFAOM, MNDEJEILIJC);
		return JOGJPFOJDCA(JGPDCOODGFP, mNDEJEILIJC);
	}

	private static bool AELOOBJFMAK(string KKNFIACAEKE, string[] MNMFBNJGJFC)
	{
		foreach (string value in MNMFBNJGJFC)
		{
			if (KKNFIACAEKE.Contains(value))
			{
				return true;
			}
		}
		return false;
	}

	public static Transform FECJICFICLM(BoneType KCHNFGCFAOM, BoneSide JGPDCOODGFP, Transform[] MNDEJEILIJC)
	{
		Transform[] array = OPACFNDLHHA(KCHNFGCFAOM, JGPDCOODGFP, MNDEJEILIJC);
		if (array.Length == 0)
		{
			return null;
		}
		return array[0];
	}

	private static bool EEEIAGHNMPD(string KKNFIACAEKE)
	{
		if (LPKJLDIEBII(KKNFIACAEKE, GEJIEOMFKHL))
		{
			return !AELOOBJFMAK(KKNFIACAEKE, BHKLFFKADPA);
		}
		return false;
	}

	public static Transform[] JOGJPFOJDCA(BoneSide JGPDCOODGFP, Transform[] MNDEJEILIJC)
	{
		Transform[] array = new Transform[0];
		foreach (Transform transform in MNDEJEILIJC)
		{
			if (transform != null && BMGJFFMPLHL(transform.name) == JGPDCOODGFP)
			{
				Array.Resize(ref array, array.Length + 1);
				array[array.Length - 1] = transform;
			}
		}
		return array;
	}

	public static Transform KDEJGFEIAAP(Transform[] NINHNGHMLKN, params string[][] FBPBJOLOAEI)
	{
		foreach (Transform transform in NINHNGHMLKN)
		{
			bool flag = true;
			foreach (string[] mNMFBNJGJFC in FBPBJOLOAEI)
			{
				if (!LPKJLDIEBII(transform.name, mNMFBNJGJFC))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return transform;
			}
		}
		return null;
	}

	private static string NBFOAFEONCE(string KKNFIACAEKE)
	{
		if (KKNFIACAEKE.Length > 0)
		{
			return KKNFIACAEKE.Substring(0, 1);
		}
		return "";
	}

	private static string AFGGAONLFBE(string KKNFIACAEKE)
	{
		if (KKNFIACAEKE.Length > 0)
		{
			return KKNFIACAEKE.Substring(KKNFIACAEKE.Length - 1, 1);
		}
		return "";
	}

	public static BoneSide BMGJFFMPLHL(string KKNFIACAEKE)
	{
		if (OCIDBBHAIGP(KKNFIACAEKE))
		{
			return BoneSide.Left;
		}
		if (FMMBNIDCIAG(KKNFIACAEKE))
		{
			return BoneSide.Right;
		}
		return BoneSide.Center;
	}

	private static bool NDBLNGNACFF(string KKNFIACAEKE)
	{
		return LPKJLDIEBII(KKNFIACAEKE, MKJOMFAKBGG);
	}

	public static Transform[] HJDJBHJDOHN(BoneType KCHNFGCFAOM, Transform[] MNDEJEILIJC)
	{
		Transform[] array = new Transform[0];
		foreach (Transform transform in MNDEJEILIJC)
		{
			if (transform != null && MAHHEPLMMOM(transform.name) == KCHNFGCFAOM)
			{
				Array.Resize(ref array, array.Length + 1);
				array[array.Length - 1] = transform;
			}
		}
		return array;
	}

	public static BoneType MAHHEPLMMOM(string KKNFIACAEKE)
	{
		if (EEEIAGHNMPD(KKNFIACAEKE))
		{
			return BoneType.Spine;
		}
		if (PFNODBGJABP(KKNFIACAEKE))
		{
			return BoneType.Head;
		}
		if (LFKELIGLLAD(KKNFIACAEKE))
		{
			return BoneType.Arm;
		}
		if (GHOKPLLLMCH(KKNFIACAEKE))
		{
			return BoneType.Leg;
		}
		if (OMJNNHLFLEA(KKNFIACAEKE))
		{
			return BoneType.Tail;
		}
		if (GGIOGBCAKGD(KKNFIACAEKE))
		{
			return BoneType.Eye;
		}
		return BoneType.Unassigned;
	}

	private static bool GGIOGBCAKGD(string KKNFIACAEKE)
	{
		if (LPKJLDIEBII(KKNFIACAEKE, LEBBMPAPANA))
		{
			return !AELOOBJFMAK(KKNFIACAEKE, OIIOJOAGHHC);
		}
		return false;
	}
}
