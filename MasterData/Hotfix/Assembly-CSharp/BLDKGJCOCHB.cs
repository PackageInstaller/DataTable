using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BLDKGJCOCHB
{
	private uint LNELHJPOFHG;

	private MGIJNOJKAHI NEEBPPIPBBP;

	private uint GBFDGLCHEBG;

	private Action<uint> LCFOKDFLPPJ;

	private List<MGIJNOJKAHI> IEFDINPMIME;

	private AJKNCHEJGEA DAJCDMAMFBD;

	private bool LGIMLACNINC;

	private EFJHPPEOBGH DPPMIHHGGCD;

	private List<BGJJKCMKKCN> PMMNDPDNDFD = new List<BGJJKCMKKCN>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform MICBBPBGOPF;

	private ScrollListChild ENKMFBNBBND;

	private LayoutElement NPNEACNHJFJ;

	private RectTransform KNMEJKAOFLD;

	private VerticalLayoutGroup IIHNHIMNHFE;

	public void MAEPBBCAGMK()
	{
		RectTransform kNMEJKAOFLD = KNMEJKAOFLD;
		List<MGIJNOJKAHI> iEFDINPMIME = IEFDINPMIME;
		HNPDKPBBNJF.EJIOKCJNFOL(kNMEJKAOFLD, iEFDINPMIME != null && iEFDINPMIME.Count > 0);
	}

	public BLDKGJCOCHB(Transform IIHMKDNGOAA, uint BBADBPKMNDA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LNELHJPOFHG = BBADBPKMNDA;
		CPBPLPALKHJ();
	}

	private uint JGLFNEIKHEO()
	{
		return LKPKEOCIFAI.PMHGDGJBHCI.GetDataById(LNELHJPOFHG)?.DLFAELDIDAA ?? 0;
	}

	public void OOBMAFNFHCM(bool NFPEGJCGIIF)
	{
		if (NEEBPPIPBBP == null)
		{
			return;
		}
		if (DPPMIHHGGCD == null)
		{
			DPPMIHHGGCD = new EFJHPPEOBGH(MICBBPBGOPF, LNELHJPOFHG);
			DPPMIHHGGCD.FEGJNFHOALM(MAEPBBCAGMK);
			DPPMIHHGGCD.BBIBCCAEIBA(CPBPLPALKHJ);
		}
		if (LGIMLACNINC)
		{
			DPPMIHHGGCD.PKBKGFGNFBL(GBFDGLCHEBG, NEEBPPIPBBP, LCFOKDFLPPJ, MNKDPLBGIAP: true);
			for (int i = 0; i < PMMNDPDNDFD.Count; i++)
			{
				PMMNDPDNDFD.get_Item(i).BNMIMODLHDJ();
			}
		}
		else
		{
			DPPMIHHGGCD.PKBKGFGNFBL(GBFDGLCHEBG, NEEBPPIPBBP, LCFOKDFLPPJ, MNKDPLBGIAP: false);
			IEFDINPMIME = KDJMJEKJLIP();
			int j;
			for (j = 0; j < IEFDINPMIME.Count; j++)
			{
				BGJJKCMKKCN bGJJKCMKKCN;
				if (j >= PMMNDPDNDFD.Count)
				{
					bGJJKCMKKCN = new BGJJKCMKKCN(ENKMFBNBBND.GHHMGPGKEBD());
					PMMNDPDNDFD.Add(bGJJKCMKKCN);
				}
				else
				{
					bGJJKCMKKCN = PMMNDPDNDFD.get_Item(j);
				}
				bGJJKCMKKCN.FJCKNDEFDKB();
				bGJJKCMKKCN.PKBKGFGNFBL((uint)j, IEFDINPMIME.get_Item(j), LCFOKDFLPPJ);
			}
			for (int k = j; k < PMMNDPDNDFD.Count; k++)
			{
				PMMNDPDNDFD.get_Item(k).BNMIMODLHDJ();
			}
		}
		if (NFPEGJCGIIF)
		{
			DPPMIHHGGCD.CPBPLPALKHJ();
		}
		else
		{
			DPPMIHHGGCD.MAEPBBCAGMK();
		}
	}

	public uint CMHGEDJMCAC()
	{
		return GBFDGLCHEBG;
	}

	public void CLABKPOANCK(uint AMBEGJFIDFJ)
	{
		MGIJNOJKAHI nEEBPPIPBBP = NEEBPPIPBBP;
		if (nEEBPPIPBBP != null && nEEBPPIPBBP.IHCHOJFOAAJ == AMBEGJFIDFJ)
		{
			DPPMIHHGGCD?.CLABKPOANCK();
		}
		else
		{
			if (IEFDINPMIME == null)
			{
				return;
			}
			foreach (BGJJKCMKKCN item in PMMNDPDNDFD)
			{
				if (item.KFFFBLGILKI() == AMBEGJFIDFJ)
				{
					item.CLABKPOANCK();
					break;
				}
			}
		}
	}

	public RectTransform IGPGPFPFPKL()
	{
		return IIOABMACGMK as RectTransform;
	}

	public void MHEEICBDOEE()
	{
		DPPMIHHGGCD?.MHEEICBDOEE();
		foreach (BGJJKCMKKCN item in PMMNDPDNDFD)
		{
			item.MHEEICBDOEE();
		}
		if ((bool)IIOABMACGMK)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public bool IFJABGMAMOB(uint AMBEGJFIDFJ)
	{
		MGIJNOJKAHI nEEBPPIPBBP = NEEBPPIPBBP;
		if (nEEBPPIPBBP != null && nEEBPPIPBBP.IHCHOJFOAAJ == AMBEGJFIDFJ)
		{
			return true;
		}
		if (IEFDINPMIME == null)
		{
			return false;
		}
		foreach (MGIJNOJKAHI item in IEFDINPMIME)
		{
			if (item.IHCHOJFOAAJ == AMBEGJFIDFJ)
			{
				return true;
			}
		}
		return false;
	}

	public void BNMIMODLHDJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (ulong)/*Error near IL_0003: Stack underflow*/;
		}
	}

	private List<MGIJNOJKAHI> KDJMJEKJLIP()
	{
		List<MGIJNOJKAHI> list = new List<MGIJNOJKAHI>();
		uint num = JGLFNEIKHEO();
		foreach (uint item in LKPKEOCIFAI.KFJEFNGEJHB.GetDataById(num).BJHIGAPDGBP)
		{
			MGIJNOJKAHI dataById = LKPKEOCIFAI.FAPJEDJJJEP.GetDataById(item);
			if (dataById.EIHBLNKMIKN == NEEBPPIPBBP.IHCHOJFOAAJ)
			{
				list.Add(dataById);
			}
		}
		list.Sort((MGIJNOJKAHI a, MGIJNOJKAHI b) =>
		{
			//IL_0003: Invalid comparison between F8 and I8
			//IL_003d: Invalid comparison between Unknown and I4
			//IL_0042: Invalid comparison between I4 and Unknown
			//IL_0009: Invalid comparison between Unknown and I4
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Invalid comparison between Unknown and F4
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Invalid comparison between Unknown and I4
			//IL_0034: Invalid comparison between Unknown and I4
			//IL_003d: Invalid comparison between Unknown and I4
			//IL_0042: Invalid comparison between I4 and Unknown
			long num2 = default;
			if (4.0 > (double)num2)
			{
				if ((int)/*Error near IL_003f: Stack underflow*/ < 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (6 != (int)/*Error near IL_0040: ldarga 54 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((sbyte[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/] = (sbyte)/*Error near IL_0008: Stack underflow*/;
			if ((int)/*Error near IL_000b: Stack underflow*/ < checked((int)/*Error near IL_0009: Stack underflow*/))
			{
				if (/*Error near IL_0040: Stack underflow*/ != /*Error near IL_0040: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0044: Stack underflow*/ != /*Error near IL_0040: ldarga 54 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
			if ((float)/*Error near IL_0010: Stack underflow*/ <= (float)(/*Error near IL_000c: Stack underflow*/ / /*Error near IL_000c: Stack underflow*/))
			{
				if (/*Error near IL_0043: Stack underflow*/ <= /*Error near IL_0043: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0044: Stack underflow*/ > /*Error near IL_0044: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
			if ((int)/*Error near IL_0015: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001a: Stack underflow*/ <= /*Error near IL_001a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_001c: Stack underflow*/ < /*Error near IL_001c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				if (/*Error near IL_0021: Stack underflow*/ > (/*Error near IL_001f: Stack underflow*/ ^ (sbyte)unchecked(/*Error near IL_001d: Stack underflow*/ + /*Error near IL_001d: Stack underflow*/)))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0023: Stack underflow*/ < /*Error near IL_0023: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0025: Stack underflow*/ <= /*Error near IL_0025: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (6 != 37)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_002f: Stack underflow*/ >= /*Error near IL_002f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
			}
			if ((int)/*Error near IL_0032: Stack underflow*/ >= 8)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0036: Stack underflow*/ < checked((int)((byte[])/*Error near IL_0033: Stack underflow*/)[/*Error near IL_0033: Stack underflow*/]))
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_003b: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			((sbyte[])/*Error near IL_003c: Stack underflow*/)[/*Error near IL_003c: Stack underflow*/] = (sbyte)/*Error near IL_003c: Stack underflow*/;
			if ((int)/*Error near IL_003f: Stack underflow*/ < checked((int)/*Error near IL_003d: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (6 != (int)/*Error near IL_0040: ldarga 54 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
		return list;
	}

	public void CPBPLPALKHJ()
	{
		HNPDKPBBNJF.EJIOKCJNFOL(KNMEJKAOFLD, JLDANEKNAAH: false);
	}

	public uint KFFFBLGILKI()
	{
		return NEEBPPIPBBP?.IHCHOJFOAAJ ?? 0;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MICBBPBGOPF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSupportItem");
		ENKMFBNBBND = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_SubItemContainer");
		NPNEACNHJFJ = EBPOFLJGDIC.GMBACJEEACH<LayoutElement>("mLayoutElement_Main");
		KNMEJKAOFLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChildRoot");
		IIHNHIMNHFE = EBPOFLJGDIC.GMBACJEEACH<VerticalLayoutGroup>("mVerticalLayoutGroup_SubItemContainer");
	}

	public float OLPCJBFGPNI(uint AMBEGJFIDFJ)
	{
		MGIJNOJKAHI nEEBPPIPBBP = NEEBPPIPBBP;
		if (nEEBPPIPBBP != null && nEEBPPIPBBP.IHCHOJFOAAJ == AMBEGJFIDFJ)
		{
			return 0f;
		}
		float num = NPNEACNHJFJ.preferredHeight;
		if (IEFDINPMIME != null)
		{
			foreach (BGJJKCMKKCN item in PMMNDPDNDFD)
			{
				MGIJNOJKAHI mGIJNOJKAHI = item.GHMPEKMPECH();
				if (mGIJNOJKAHI != null && mGIJNOJKAHI.IHCHOJFOAAJ == AMBEGJFIDFJ)
				{
					return num;
				}
				num += item.IGPGPFPFPKL().rect.height + IIHNHIMNHFE.spacing;
			}
		}
		return 0f;
	}

	public void PKBKGFGNFBL(uint JFDBEBMJNEE, MGIJNOJKAHI DMLAAAJAFLL, Action<uint> JJKNCOLEFOO, bool NFPEGJCGIIF)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
		NEEBPPIPBBP = DMLAAAJAFLL;
		IEFDINPMIME = null;
		LCFOKDFLPPJ = JJKNCOLEFOO;
		LGIMLACNINC = NEEBPPIPBBP != null && !IPEAKAMJFIH.OKOBCKHLBCM(NEEBPPIPBBP.IHCHOJFOAAJ);
		OOBMAFNFHCM(NFPEGJCGIIF);
	}

	public void FJCKNDEFDKB()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (ulong)/*Error near IL_0003: Stack underflow*/;
		}
	}
}
