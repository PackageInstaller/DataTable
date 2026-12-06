using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public static class CKGOHEAIACG
{
	public enum BJBLGBNBDKL
	{
		GunEmoji = 1,
		Rectangle,
		SpecialEmoji
	}

	[CompilerGenerated]
	private sealed class OBKPHAFEKJB
	{
		public Func<bool> shouldShow;

		public int gridCount;

		public Action callback;

		public OBKPHAFEKJB()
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
	}

	[CompilerGenerated]
	private sealed class PBPJEMCEGJF
	{
		public float posX;

		public float posY;

		public int j1;

		public int i1;

		public OBKPHAFEKJB CS_0024_003C_003E8__locals1;

		public PBPJEMCEGJF()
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

		internal void BEOGPMNADHK(string s, UnityEngine.Object o, object arg3)
		{
			GameObject obj = o as GameObject;
			obj.transform.localPosition = new Vector3(posX, posY, 0.1f);
			obj.transform.SetAsFirstSibling();
			obj.GetComponentInChildren<Animator>(includeInactive: true).SetInteger("Action", 1);
			obj.KJKHOEOBEPE(CS_0024_003C_003E8__locals1.shouldShow == null || CS_0024_003C_003E8__locals1.shouldShow());
			obj.name = $"{j1}_{i1}";
			obj.transform.localScale = Vector3.one * 1.11f;
			int num = CS_0024_003C_003E8__locals1.gridCount;
			CS_0024_003C_003E8__locals1.gridCount = num - 1;
			if (CS_0024_003C_003E8__locals1.gridCount == 0)
			{
				CS_0024_003C_003E8__locals1.callback?.Invoke();
			}
		}
	}

	public const float CIHNNPMKNKA = 100f;

	private const string MKOAPFHOOAG = "Assets/_UI/Handmade/HandmadeBoxItem.prefab";

	public static float JDDFCHBNJGK(Vector2 OEKBDIEELED, Vector2 CONEILLICCH, Vector2 JCECOLIPJCB)
	{
		Vector2 to = CONEILLICCH - OEKBDIEELED;
		return Vector2.SignedAngle(JCECOLIPJCB - OEKBDIEELED, to) / 3f;
	}

	public static ushort POALKEHOKEK(uint OKLMMJLPKMO)
	{
		return (ushort)((OKLMMJLPKMO >> 17) & 0x7FFF);
	}

	public static Sprite CAGECACGKCK(uint HDJGMLMGAGK)
	{
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Sprite>("");
	}

	public static void MJMJHCMAOGF(Vector4 FEHOCNAHJDJ, Transform NMMILDIJDLE, int FGCMPAFPBJP)
	{
		for (float num = FEHOCNAHJDJ.x; num <= FEHOCNAHJDJ.z; num++)
		{
			for (float num2 = FEHOCNAHJDJ.y; num2 <= FEHOCNAHJDJ.w; num2++)
			{
				int num3 = (int)(num - 1f) * FGCMPAFPBJP + (int)(num2 - 1f);
				if (num3 < NMMILDIJDLE.childCount)
				{
					NMMILDIJDLE.GetChild(num3).gameObject.SetActive(value: false);
				}
			}
		}
	}

	public static ushort AJDEBIJLBLE(uint OKLMMJLPKMO)
	{
		ushort num = POALKEHOKEK(OKLMMJLPKMO);
		IHLIMPKMAMA dataById = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(num);
		uint num2 = OKLMMJLPKMO & 0x7F;
		if (dataById.PAPJDGEPNMB == 2)
		{
			num2 -= num2 % 30;
		}
		return (ushort)num2;
	}

	private static (uint, uint) GAKOAHDAFHJ(uint EONIHPAHOFP, uint IONCOBPBIIK, bool KFKFBMIJCDI)
	{
		if (KFKFBMIJCDI)
		{
			return (3u, 3u);
		}
		IHLIMPKMAMA dataById = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(EONIHPAHOFP);
		if (dataById.PAPJDGEPNMB == 1 || dataById.PAPJDGEPNMB == 3)
		{
			return (dataById.LGANBHGNEGN, dataById.LGANBHGNEGN);
		}
		if (dataById.PAPJDGEPNMB == 2)
		{
			if ((float)IONCOBPBIIK * 3f % 180f != 0f)
			{
				return (dataById.IBMHMOOPJKL[1], dataById.IBMHMOOPJKL[0]);
			}
			return (dataById.IBMHMOOPJKL[0], dataById.IBMHMOOPJKL[1]);
		}
		return (3u, 3u);
	}

	public static void ALBLIHMLBJJ(int HKBKMKOIBMD, int KLCPEBDGJAM, Vector2 IBAGNFOHOND, Vector2 BIOCKGJNEOP, Transform NMMILDIJDLE, Action JJKNCOLEFOO, Func<bool> CHFFEEOPFGE = null)
	{
		OBKPHAFEKJB oBKPHAFEKJB = new OBKPHAFEKJB();
		oBKPHAFEKJB.shouldShow = CHFFEEOPFGE;
		oBKPHAFEKJB.callback = JJKNCOLEFOO;
		float num = ((float)HKBKMKOIBMD * (BIOCKGJNEOP.x + IBAGNFOHOND.x) - BIOCKGJNEOP.x) / 100f;
		float num2 = ((float)KLCPEBDGJAM * (BIOCKGJNEOP.y + IBAGNFOHOND.y) - BIOCKGJNEOP.y) / 100f;
		oBKPHAFEKJB.gridCount = HKBKMKOIBMD * KLCPEBDGJAM;
		for (int i = 0; i < KLCPEBDGJAM; i++)
		{
			for (int j = 0; j < HKBKMKOIBMD; j++)
			{
				PBPJEMCEGJF CS_0024_003C_003E8__locals15 = new PBPJEMCEGJF();
				CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1 = oBKPHAFEKJB;
				CS_0024_003C_003E8__locals15.posX = (float)j * IBAGNFOHOND.x / 100f + BIOCKGJNEOP.x * (float)j / 100f - num / 2f + IBAGNFOHOND.x / 100f / 2f;
				CS_0024_003C_003E8__locals15.posY = (float)i * IBAGNFOHOND.y / 100f + BIOCKGJNEOP.y * (float)i / 100f - num2 / 2f + IBAGNFOHOND.y / 100f / 2f;
				CS_0024_003C_003E8__locals15.i1 = HKBKMKOIBMD - j;
				CS_0024_003C_003E8__locals15.j1 = KLCPEBDGJAM - i;
				Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG("Assets/_UI/Handmade/HandmadeBoxItem.prefab", (string s, UnityEngine.Object o, object arg3) =>
				{
					GameObject obj = o as GameObject;
					obj.transform.localPosition = new Vector3(CS_0024_003C_003E8__locals15.posX, CS_0024_003C_003E8__locals15.posY, 0.1f);
					obj.transform.SetAsFirstSibling();
					obj.GetComponentInChildren<Animator>(includeInactive: true).SetInteger("Action", 1);
					obj.KJKHOEOBEPE(CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.shouldShow == null || CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.shouldShow());
					obj.name = $"{CS_0024_003C_003E8__locals15.j1}_{CS_0024_003C_003E8__locals15.i1}";
					obj.transform.localScale = Vector3.one * 1.11f;
					int num3 = CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.gridCount;
					CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.gridCount = num3 - 1;
					if (CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.gridCount == 0)
					{
						CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.callback?.Invoke();
					}
				}, null, NMMILDIJDLE);
			}
		}
	}

	public static int FAECAPLECFI(uint FGGOFDJBDKM, uint HDJGMLMGAGK, bool BJAHLDECLLD = true)
	{
		IHLIMPKMAMA dataById = LKPKEOCIFAI.JHDPPJJBEMI.GetDataById(HDJGMLMGAGK);
		if (dataById == null)
		{
			return 0;
		}
		uint num = dataById.PAPJDGEPNMB;
		bool flag = dataById.GBPGEPLGCIK;
		switch (num)
		{
		case 2u:
		{
			uint num5 = dataById.IGODHGLMPKI;
			if (num5 == 0)
			{
				return 0;
			}
			int num6 = 0;
			num6 = ((!flag) ? Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num5, 0L) : Singleton<EFGLCGLPMEC>.Instance.JLOKCDPKBPA(num5));
			if (BJAHLDECLLD)
			{
				int num7 = Singleton<ELCLECKEIGP>.Instance.KNCGPGMHKHL(FGGOFDJBDKM, num5, BAPPCCJPBMM: true);
				return num6 - num7;
			}
			return num6;
		}
		case 3u:
		{
			uint num2 = dataById.CICBJAGANKJ;
			if (num2 == 0)
			{
				return 0;
			}
			int num3 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num2, 0L);
			if (BJAHLDECLLD)
			{
				int num4 = Singleton<ELCLECKEIGP>.Instance.HFCCHMMHIBA(FGGOFDJBDKM, HDJGMLMGAGK, BAPPCCJPBMM: true);
				return num3 - num4;
			}
			return num3;
		}
		default:
			return 0;
		}
	}

	public static bool FFFFOCIJAFN(uint PHJKLBOLCNI)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ >= 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 5;
		/*Error near IL_0009: Read out of bounds.*/;
	}

	public static int HDEIANKJOOA(uint PHJKLBOLCNI)
	{
		if (PHJKLBOLCNI != 3)
		{
			return 801828;
		}
		return 810186;
	}

	public static bool CMDOKBJCAHA(uint OKLMMJLPKMO)
	{
		return ((OKLMMJLPKMO >> 7) & 1) == 1;
	}

	public static void OHPNPCKCCGG(uint OKLMMJLPKMO, int PFBGGHFAFKE, bool KFKFBMIJCDI, ref List<int> JPFCMHEDDEJ)
	{
		JPFCMHEDDEJ.Clear();
		ushort eONIHPAHOFP = POALKEHOKEK(OKLMMJLPKMO);
		ushort iONCOBPBIIK = AJDEBIJLBLE(OKLMMJLPKMO);
		(uint, uint) tuple = GAKOAHDAFHJ(eONIHPAHOFP, iONCOBPBIIK, KFKFBMIJCDI);
		int num = (int)((OKLMMJLPKMO >> 8) & 0x1FF);
		for (int i = 0; i < tuple.Item2; i++)
		{
			for (int j = 0; j < tuple.Item1; j++)
			{
				JPFCMHEDDEJ.Add(num - 1 + i * PFBGGHFAFKE + j);
			}
		}
	}

	public static uint PGEKHOOALDI(ushort HDJGMLMGAGK, ushort IELCECJECBE, bool GOHFOOOKGFM, ushort LLKOLAIIBDB)
	{
		HDJGMLMGAGK &= 0x7FFF;
		IELCECJECBE &= 0x1FF;
		LLKOLAIIBDB &= 0x7F;
		return (uint)((HDJGMLMGAGK << 17) | (IELCECJECBE << 8) | (GOHFOOOKGFM ? 128 : 0) | LLKOLAIIBDB);
	}

	public static bool GJLCODJPKPJ(uint PHJKLBOLCNI, uint HNFLFHNFOIF, bool JMHBHFFAFPO = false)
	{
		if (HNFLFHNFOIF == 0)
		{
			return false;
		}
		switch (PHJKLBOLCNI)
		{
		case 1u:
			if (HNFLFHNFOIF != 1)
			{
				return Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(HNFLFHNFOIF) != null;
			}
			return true;
		case 2u:
			if (JMHBHFFAFPO)
			{
				return Singleton<EFGLCGLPMEC>.Instance.JLOKCDPKBPA(HNFLFHNFOIF) > 0;
			}
			return Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(HNFLFHNFOIF, 0L) > 0;
		case 3u:
			return Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(HNFLFHNFOIF, 0L) > 0;
		default:
			return false;
		}
	}
}
