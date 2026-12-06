using System;
using System.Collections.Generic;
using GF2.FixedMath;
using UnityEngine;

[BEHBPPGFFJE]
public static class KEGKMFKDOFH
{
	public class CMNCPOPPCFA
	{
		public string CNLGPONEHIG;

		public Dictionary<char, string[]> LDNFMPIJLOE;

		public CMNCPOPPCFA()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}
	}

	public class MEMPJJMLFJE
	{
		public string CNLGPONEHIG;

		public Dictionary<char, int[]> LDNFMPIJLOE;

		public MEMPJJMLFJE()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}
	}

	[ThreadStatic]
	private static Dictionary<string, CMNCPOPPCFA> FECHJHHPNFJ;

	[ThreadStatic]
	private static Dictionary<string, MEMPJJMLFJE> FJLLHIIBMAO;

	public static bool IFJABGMAMOB(this ulong[] GNCIPBELLEF, ulong OIAPNLFMIFI)
	{
		for (int i = 0; i < GNCIPBELLEF.Length; i++)
		{
			if (GNCIPBELLEF[i] == OIAPNLFMIFI)
			{
				return true;
			}
		}
		return false;
	}

	public static Vector3 DCLAJKEOCMC(this Vector3 OMFJJHKHKNC, fix64 OIPEAMAPEDE)
	{
		fix64 mDLJCPCEJCM = fix64.EPKDOJLJKKD(OIPEAMAPEDE, fix64.Deg2Rad);
		fix64 jNMGEKPDOCF = fix64.EPKHNKHGELH(mDLJCPCEJCM);
		fix64 fix65 = fix64.GKIGLBAEGCI(mDLJCPCEJCM);
		fix64 iMBDBDFDNLH = fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(OMFJJHKHKNC.x), jNMGEKPDOCF), fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(OMFJJHKHKNC.z), fix65));
		fix64 iMBDBDFDNLH2 = fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(OMFJJHKHKNC.x), fix64.NJFMLNBGHCA(fix65)), fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(OMFJJHKHKNC.z), jNMGEKPDOCF));
		return new Vector3
		{
			x = fix64.KPIDMNAKHIJ(iMBDBDFDNLH),
			y = OMFJJHKHKNC.y,
			z = fix64.KPIDMNAKHIJ(iMBDBDFDNLH2)
		};
	}

	public static Vector3 DABFGEAIMIC(this string EFBNCCHMFCE)
	{
		string[] array = EFBNCCHMFCE.Trim(FOLNGIKNDAM.JOMOOKOFHBB).Split(FOLNGIKNDAM.DLOCGCPIOLD);
		Vector3 zero = Vector3.zero;
		if (array.Length != 0)
		{
			zero.x = float.Parse(array[0]);
		}
		if (array.Length > 1)
		{
			zero.y = float.Parse(array[1]);
		}
		if (array.Length > 2)
		{
			zero.z = float.Parse(array[2]);
		}
		return zero;
	}

	public static int[] MNPKAMFPDKC(this string OIHININCKKB, char[] NKJBDMKINDN, Func<bool, int> MODJLNFBHEH = null)
	{
		if (FJLLHIIBMAO == null)
		{
			FJLLHIIBMAO = new Dictionary<string, MEMPJJMLFJE>();
		}
		Dictionary<string, MEMPJJMLFJE> fJLLHIIBMAO = FJLLHIIBMAO;
		int[] array2;
		if (fJLLHIIBMAO.TryGetValue(OIHININCKKB, out var value))
		{
			if (value.LDNFMPIJLOE.TryGetValue(NKJBDMKINDN[0], out var value2))
			{
				return value2;
			}
			string[] array = OIHININCKKB.Split(NKJBDMKINDN);
			array2 = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result))
				{
					array2[i] = result;
				}
			}
			value.LDNFMPIJLOE.Add(NKJBDMKINDN[0], array2);
		}
		else
		{
			string[] array3 = OIHININCKKB.Split(NKJBDMKINDN);
			array2 = new int[array3.Length];
			for (int j = 0; j < array3.Length; j++)
			{
				if (int.TryParse(array3[j], out var result2))
				{
					array2[j] = result2;
				}
			}
			fJLLHIIBMAO.Add(OIHININCKKB, new MEMPJJMLFJE
			{
				CNLGPONEHIG = OIHININCKKB,
				LDNFMPIJLOE = new Dictionary<char, int[]> { 
				{
					NKJBDMKINDN[0],
					array2
				} }
			});
		}
		int[] array4 = new int[array2.Length];
		for (int k = 0; k < array2.Length; k++)
		{
			array4[k] = array2[k];
		}
		return array4;
	}

	public static bool DMILCPDEDKK(this string EFBNCCHMFCE, string GGAFHIGFCIB)
	{
		if (EFBNCCHMFCE.Length < GGAFHIGFCIB.Length)
		{
			return false;
		}
		for (int i = 0; i < GGAFHIGFCIB.Length; i++)
		{
			if (EFBNCCHMFCE.get_Chars(i) != GGAFHIGFCIB.get_Chars(i))
			{
				return false;
			}
		}
		return true;
	}

	public static string[] DJBJBDBOEHC(this string OIHININCKKB, char[] NKJBDMKINDN)
	{
		if (FECHJHHPNFJ == null)
		{
			FECHJHHPNFJ = new Dictionary<string, CMNCPOPPCFA>();
		}
		Dictionary<string, CMNCPOPPCFA> fECHJHHPNFJ = FECHJHHPNFJ;
		string[] array;
		if (fECHJHHPNFJ.TryGetValue(OIHININCKKB, out var value))
		{
			if (value.LDNFMPIJLOE.TryGetValue(NKJBDMKINDN[0], out var value2))
			{
				return value2;
			}
			array = OIHININCKKB.Split(NKJBDMKINDN);
			value.LDNFMPIJLOE.Add(NKJBDMKINDN[0], array);
		}
		else
		{
			array = OIHININCKKB.Split(NKJBDMKINDN);
			fECHJHHPNFJ.Add(OIHININCKKB, new CMNCPOPPCFA
			{
				CNLGPONEHIG = OIHININCKKB,
				LDNFMPIJLOE = new Dictionary<char, string[]> { 
				{
					NKJBDMKINDN[0],
					array
				} }
			});
		}
		return array;
	}

	public static bool IFJABGMAMOB(this uint[] GNCIPBELLEF, uint OIAPNLFMIFI)
	{
		for (int i = 0; i < GNCIPBELLEF.Length; i++)
		{
			if (GNCIPBELLEF[i] == OIAPNLFMIFI)
			{
				return true;
			}
		}
		return false;
	}

	public static Vector3[] KPDMECPHHBE(this string EFBNCCHMFCE)
	{
		string[] array = EFBNCCHMFCE.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		Vector3[] array2 = new Vector3[array.Length];
		int i = 0;
		for (int num = array.Length; i < num; i++)
		{
			string eFBNCCHMFCE = array[i];
			array2[i] = eFBNCCHMFCE.DABFGEAIMIC();
		}
		return array2;
	}

	public static bool IFJABGMAMOB(this long[] GNCIPBELLEF, long OIAPNLFMIFI)
	{
		for (int i = 0; i < GNCIPBELLEF.Length; i++)
		{
			if (GNCIPBELLEF[i] == OIAPNLFMIFI)
			{
				return true;
			}
		}
		return false;
	}

	public static bool DIANHIPDKNF(this string EFBNCCHMFCE, string FMLNELIBOEA)
	{
		if (EFBNCCHMFCE.Length < FMLNELIBOEA.Length)
		{
			return false;
		}
		for (int i = 0; i < FMLNELIBOEA.Length; i++)
		{
			if (EFBNCCHMFCE.get_Chars(EFBNCCHMFCE.Length - (1 + i)) != FMLNELIBOEA.get_Chars(FMLNELIBOEA.Length - (1 + i)))
			{
				return false;
			}
		}
		return true;
	}

	public static void LDLOOKIHCMO<T>(this ref (T, T, T, T, T, T, T) DADLCNHJNMP, int JFDBEBMJNEE, T IMBDBDFDNLH)
	{
		if (JFDBEBMJNEE < 7)
		{
			switch (JFDBEBMJNEE)
			{
			case 0:
				DADLCNHJNMP = (IMBDBDFDNLH, DADLCNHJNMP.Item2, DADLCNHJNMP.Item3, DADLCNHJNMP.Item4, DADLCNHJNMP.Item5, DADLCNHJNMP.Item6, DADLCNHJNMP.Item7);
				break;
			case 1:
				DADLCNHJNMP = (DADLCNHJNMP.Item1, IMBDBDFDNLH, DADLCNHJNMP.Item3, DADLCNHJNMP.Item4, DADLCNHJNMP.Item5, DADLCNHJNMP.Item6, DADLCNHJNMP.Item7);
				break;
			case 2:
				DADLCNHJNMP = (DADLCNHJNMP.Item1, DADLCNHJNMP.Item2, IMBDBDFDNLH, DADLCNHJNMP.Item4, DADLCNHJNMP.Item5, DADLCNHJNMP.Item6, DADLCNHJNMP.Item7);
				break;
			case 3:
				DADLCNHJNMP = (DADLCNHJNMP.Item1, DADLCNHJNMP.Item2, DADLCNHJNMP.Item3, IMBDBDFDNLH, DADLCNHJNMP.Item5, DADLCNHJNMP.Item6, DADLCNHJNMP.Item7);
				break;
			case 4:
				DADLCNHJNMP = (DADLCNHJNMP.Item1, DADLCNHJNMP.Item2, DADLCNHJNMP.Item3, DADLCNHJNMP.Item4, IMBDBDFDNLH, DADLCNHJNMP.Item6, DADLCNHJNMP.Item7);
				break;
			case 5:
				DADLCNHJNMP = (DADLCNHJNMP.Item1, DADLCNHJNMP.Item2, DADLCNHJNMP.Item3, DADLCNHJNMP.Item4, DADLCNHJNMP.Item5, IMBDBDFDNLH, DADLCNHJNMP.Item7);
				break;
			case 6:
				DADLCNHJNMP = (DADLCNHJNMP.Item1, DADLCNHJNMP.Item2, DADLCNHJNMP.Item3, DADLCNHJNMP.Item4, DADLCNHJNMP.Item5, DADLCNHJNMP.Item6, IMBDBDFDNLH);
				break;
			default:
				throw new IndexOutOfRangeException();
			}
		}
	}

	public static string AOGICOKKCMM<T>(this T LJCHFGIIJJP) where T : Enum
	{
		return global::CMGGOFEDIIJ<T>.AOGICOKKCMM(LJCHFGIIJJP);
	}

	public static bool IFJABGMAMOB(this int[] GNCIPBELLEF, int OIAPNLFMIFI)
	{
		for (int i = 0; i < GNCIPBELLEF.Length; i++)
		{
			if (GNCIPBELLEF[i] == OIAPNLFMIFI)
			{
				return true;
			}
		}
		return false;
	}
}
