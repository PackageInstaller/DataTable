using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AEDLOBEDANH : JBLDELIMJME.GDKALPLFHLC
{
	public static int COJDHBLMICH;

	private List<DMNPBELOJGN> CFINLCIMMAA = new List<DMNPBELOJGN>();

	private INHJLCAAIPN[][] GFNCIPGKHEC;

	private List<uint> MKBBMJOLNHO = new List<uint>();

	private JBLDELIMJME NENGOOHEDMN;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild MILEOAKACOD;

	private ScrollListChild PPOCIDJDMMH;

	private GFPSNavigableGrid NGGKNLHLKEK;

	private Button APBINKHAEAK;

	private void MPCNKJNKGOL()
	{
		CFINLCIMMAA.Clear();
		MKBBMJOLNHO = Singleton<MGPGAIFINMN>.Instance.IMJILODPJOC();
		GFNCIPGKHEC = new INHJLCAAIPN[MKBBMJOLNHO.Count][];
	}

	public void FJCKNDEFDKB()
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		LANGPACDPED();
	}

	public void BNMIMODLHDJ()
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	private void CKEGBCEIMFK()
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.UniteBattle))
		{
			Singleton<KILGDGPEMBF>.Instance.EGAAOGADCGG((int DNKLMJLIBHG) =>
			{
				BKDCFHLJKHC();
			});
		}
		else
		{
			BKDCFHLJKHC();
		}
	}

	[CompilerGenerated]
	private void NNGIHBMCFCF()
	{
		NENGOOHEDMN?.DPOGBMIGHCB(ECACABAAFDJ: false);
	}

	public void MHEEICBDOEE()
	{
		for (int i = 0; i < CFINLCIMMAA.Count; i++)
		{
			CFINLCIMMAA.get_Item(i).MHEEICBDOEE();
		}
		CFINLCIMMAA.Clear();
		for (int j = 0; j < GFNCIPGKHEC.Length; j++)
		{
			for (int k = 0; k < GFNCIPGKHEC[j].Length; k++)
			{
				GFNCIPGKHEC[j][k].MHEEICBDOEE();
			}
		}
		GFNCIPGKHEC = null;
		MKBBMJOLNHO.Clear();
	}

	public uint LFKPMFPILNF()
	{
		/*Error: Invalid branch target*/;
	}

	public AEDLOBEDANH(Transform IIHMKDNGOAA, JBLDELIMJME NENGOOHEDMN)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() != 0)
		{
			Singleton<BGOLELMCJCK>.Instance.MLJBPCKPDEN();
			Singleton<BGOLELMCJCK>.Instance.OBJBBGKJJOA();
			Singleton<BGOLELMCJCK>.Instance.BJHBBDCNAGG();
			Singleton<BGOLELMCJCK>.Instance.PHAJIFJJHCG((int CLPIBAHMDDP) =>
			{
				CKEGBCEIMFK();
			});
		}
		else
		{
			CKEGBCEIMFK();
		}
		this.NENGOOHEDMN = NENGOOHEDMN;
		if (NGGKNLHLKEK != null)
		{
			EBPOFLJGDIC.BBHACHIMJDN(NGGKNLHLKEK.transform, () =>
			{
				this.NENGOOHEDMN?.DPOGBMIGHCB(ECACABAAFDJ: false);
			});
			EBPOFLJGDIC.LPFGCBMGACF(NGGKNLHLKEK.transform, () =>
			{
				this.NENGOOHEDMN?.DPOGBMIGHCB(ECACABAAFDJ: true);
			});
		}
	}

	[CompilerGenerated]
	private void GANEDFLGDCF(int CLPIBAHMDDP)
	{
		CKEGBCEIMFK();
	}

	public void LCLBPPALKCI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private void LANGPACDPED()
	{
		if (MKBBMJOLNHO.Count > 0 && COJDHBLMICH < MKBBMJOLNHO.Count)
		{
			for (int i = 0; i < MKBBMJOLNHO.Count; i++)
			{
				CFINLCIMMAA.get_Item(i).LANGPACDPED();
			}
			NCBFPONBAHG(COJDHBLMICH, MKBBMJOLNHO.get_Item(COJDHBLMICH));
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MILEOAKACOD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_LeftTab");
		PPOCIDJDMMH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Content");
		NGGKNLHLKEK = EBPOFLJGDIC.GMBACJEEACH<GFPSNavigableGrid>("mNav_Content");
		APBINKHAEAK = EBPOFLJGDIC.GMBACJEEACH<Button>("mHintContainer_GoTo");
	}

	public void PCDNAMDGCKH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private void BECGLGNGOJH()
	{
		for (int i = 0; i < MKBBMJOLNHO.Count; i++)
		{
			DMNPBELOJGN dMNPBELOJGN = new DMNPBELOJGN(MILEOAKACOD.GHHMGPGKEBD());
			dMNPBELOJGN.PKBKGFGNFBL(i, MKBBMJOLNHO.get_Item(i), NCBFPONBAHG);
			CFINLCIMMAA.Add(dMNPBELOJGN);
		}
		if (COJDHBLMICH >= MKBBMJOLNHO.Count)
		{
			COJDHBLMICH = 0;
		}
		NCBFPONBAHG(COJDHBLMICH, MKBBMJOLNHO.get_Item(COJDHBLMICH));
	}

	private void BKDCFHLJKHC()
	{
		MBPOGPIEFMJ();
	}

	private void MBPOGPIEFMJ()
	{
		MPCNKJNKGOL();
		BECGLGNGOJH();
	}

	private void NCBFPONBAHG(int JFDBEBMJNEE, uint IHCHOJFOAAJ)
	{
		if (GFNCIPGKHEC[JFDBEBMJNEE] == null)
		{
			if (IHCHOJFOAAJ == 6 && PNOCAGFGFKB.BHJMNHPMLHE(MNOMJJDIJKA: true))
			{
				GFNCIPGKHEC[JFDBEBMJNEE] = new INHJLCAAIPN[2]
				{
					new INHJLCAAIPN(PPOCIDJDMMH.GHHMGPGKEBD()),
					new INHJLCAAIPN(PPOCIDJDMMH.GHHMGPGKEBD())
				};
			}
			else if (IHCHOJFOAAJ == 3 && Singleton<LMKIDGKIIJK>.Instance.EKFAAIENOBO())
			{
				GFNCIPGKHEC[JFDBEBMJNEE] = new INHJLCAAIPN[2]
				{
					new INHJLCAAIPN(PPOCIDJDMMH.GHHMGPGKEBD()),
					new INHJLCAAIPN(PPOCIDJDMMH.GHHMGPGKEBD())
				};
			}
			else
			{
				GFNCIPGKHEC[JFDBEBMJNEE] = new INHJLCAAIPN[1]
				{
					new INHJLCAAIPN(PPOCIDJDMMH.GHHMGPGKEBD())
				};
			}
		}
		for (int i = 0; i < GFNCIPGKHEC[COJDHBLMICH].Length; i++)
		{
			GFNCIPGKHEC[COJDHBLMICH][i].AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int j = 0; j < GFNCIPGKHEC[JFDBEBMJNEE].Length; j++)
		{
			GFNCIPGKHEC[JFDBEBMJNEE][j].PKBKGFGNFBL(IHCHOJFOAAJ, j, APBINKHAEAK.transform.Find("Trans_RedPoint"));
			if (IHCHOJFOAAJ == 3 && j == 1)
			{
				GFNCIPGKHEC[JFDBEBMJNEE][j].AGHHMENBCAK(Singleton<LMKIDGKIIJK>.Instance.EKFAAIENOBO());
			}
			else
			{
				GFNCIPGKHEC[JFDBEBMJNEE][j].AGHHMENBCAK(IDJOLHPECMD: true);
			}
		}
		CFINLCIMMAA.get_Item(COJDHBLMICH).GHFBIPNAGJM(NECKPKCEBJM: true);
		CFINLCIMMAA.get_Item(JFDBEBMJNEE).GHFBIPNAGJM(NECKPKCEBJM: false);
		CFINLCIMMAA.get_Item(JFDBEBMJNEE).LANGPACDPED();
		COJDHBLMICH = JFDBEBMJNEE;
		MILEOAKACOD.GetComponent<MonoScrollerFadeManager>().enabled = false;
		MILEOAKACOD.GetComponent<MonoScrollerFadeManager>().enabled = true;
	}

	public bool HCDKEKMLENA()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void GCOIBHGFMOC()
	{
		for (int i = 0; i < CFINLCIMMAA.Count; i++)
		{
			CFINLCIMMAA.get_Item(i).MHEEICBDOEE();
		}
		CFINLCIMMAA.Clear();
		MKBBMJOLNHO.Clear();
		COJDHBLMICH = 0;
	}

	[CompilerGenerated]
	private void FODHDPNOLEH(int DNKLMJLIBHG)
	{
		BKDCFHLJKHC();
	}

	[CompilerGenerated]
	private void APGCLGALGJA()
	{
		NENGOOHEDMN?.DPOGBMIGHCB(ECACABAAFDJ: true);
	}
}
