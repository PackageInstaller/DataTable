using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public static class LGAKJCFHAAN
{
	private static List<WaterSystem> LABMEANJIIN;

	private static WaterSystem NBDOEKFDBHJ;

	private static ScriptableRenderContext DJFDLPLAELN;

	public static int FBDPGFDKFGN = 2;

	private static List<KW_InteractWithWater> GOBAAHFBJFD = new List<KW_InteractWithWater>(FBDPGFDKFGN);

	private static KW_InteractWithWater[] PAGIGNMBFBG = new KW_InteractWithWater[FBDPGFDKFGN];

	public static int FADHNGFNFJO = 2;

	private static List<KW_Buoyancy> JEIDOKLDJBD = new List<KW_Buoyancy>(FADHNGFNFJO);

	private static List<Light> HNKFDGCGMAF = new List<Light>();

	public static List<KW_Buoyancy> AEMJENBJECK()
	{
		return JEIDOKLDJBD;
	}

	public static void HGNNHPILGDJ(Light AKGFJPOGHIF)
	{
		if (HNKFDGCGMAF.Contains(AKGFJPOGHIF))
		{
			HNKFDGCGMAF.Remove(AKGFJPOGHIF);
		}
	}

	public static WaterSystem DBDKDPLJKEF()
	{
		if (LABMEANJIIN != null)
		{
			LABMEANJIIN.RemoveAll((WaterSystem x) =>
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < 99)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			});
			for (int num = 0; num < LABMEANJIIN.Count; num++)
			{
				if (LABMEANJIIN.get_Item(num).waterMeshGO != null && LABMEANJIIN.get_Item(num).waterMeshGO != null && LABMEANJIIN.get_Item(num).waterMeshGO.activeSelf)
				{
					NBDOEKFDBHJ = LABMEANJIIN.get_Item(num);
				}
			}
		}
		return NBDOEKFDBHJ;
	}

	public static void KKBHOLKPOBE(KW_Buoyancy KPKKMPAMODP)
	{
		if (!JEIDOKLDJBD.Contains(KPKKMPAMODP))
		{
			JEIDOKLDJBD.Add(KPKKMPAMODP);
		}
	}

	public static ScriptableRenderContext GACICCFIKJK()
	{
		return DJFDLPLAELN;
	}

	public static void PAJACMEPDOE(WaterSystem DEKKIBKMMJJ)
	{
		if (LABMEANJIIN == null)
		{
			LABMEANJIIN = new List<WaterSystem>();
		}
		NBDOEKFDBHJ = DEKKIBKMMJJ;
		if (!LABMEANJIIN.Contains(DEKKIBKMMJJ))
		{
			LABMEANJIIN.Add(DEKKIBKMMJJ);
		}
	}

	public static void OGCOPCEHBKN(Light AKGFJPOGHIF)
	{
		if (!HNKFDGCGMAF.Contains(AKGFJPOGHIF))
		{
			HNKFDGCGMAF.Add(AKGFJPOGHIF);
		}
	}

	public static void LHJFDEJLGEG(KW_InteractWithWater KPKKMPAMODP)
	{
		if (!GOBAAHFBJFD.Contains(KPKKMPAMODP))
		{
			GOBAAHFBJFD.Add(KPKKMPAMODP);
		}
	}

	public static void OCHHGFBEOBB(KW_InteractWithWater KPKKMPAMODP)
	{
		if (GOBAAHFBJFD.Contains(KPKKMPAMODP))
		{
			GOBAAHFBJFD.Remove(KPKKMPAMODP);
		}
	}

	public static void CKCADCJIOJL(ScriptableRenderContext LBAGFFMFJLC)
	{
		DJFDLPLAELN = LBAGFFMFJLC;
	}

	public static void JLANPAJKNEK(KW_Buoyancy KPKKMPAMODP)
	{
		if (JEIDOKLDJBD.Contains(KPKKMPAMODP))
		{
			JEIDOKLDJBD.Remove(KPKKMPAMODP);
		}
	}

	public static bool LCFIJBODNFP()
	{
		return JEIDOKLDJBD.Count > 0;
	}

	public static KW_InteractWithWater[] HGJDOBDLING(Vector3 JPGHDHOOJFF, int AEIPCNLMLBC, out int FBFAILHLMGA)
	{
		if (GOBAAHFBJFD.Count > PAGIGNMBFBG.Length)
		{
			Array.Resize(ref PAGIGNMBFBG, (int)((float)GOBAAHFBJFD.Count * 1.5f));
		}
		int num = 0;
		foreach (KW_InteractWithWater item in GOBAAHFBJFD)
		{
			if (Vector3.Distance(item.GIANBBJADPH.position, JPGHDHOOJFF) < (float)AEIPCNLMLBC)
			{
				PAGIGNMBFBG[num] = item;
				num++;
			}
		}
		FBFAILHLMGA = num;
		return PAGIGNMBFBG;
	}
}
