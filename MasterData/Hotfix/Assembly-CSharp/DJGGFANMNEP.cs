using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DJGGFANMNEP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint BBADBPKMNDA;

	private List<OLGLAEAJENM> CFHFDPAOPNH = new List<OLGLAEAJENM>();

	private List<AGOFPLGPKPD> GBLGNOBFEOG = new List<AGOFPLGPKPD>();

	private int MPCJCJHCFDP;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild IIDOLMCHOHF;

	private Button GDAFPBPJKPG;

	private ScrollRect INOAGEMGOAL;

	private RectTransform DFKHKPJCBEP;

	private ScrollListChild FAALMOIFKAC;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		Singleton<EFEPLNMFCBB>.Instance.GPAMHOCGJKH(BBADBPKMNDA);
	}

	[CompilerGenerated]
	private void NKDNKJPEONN(GameObject BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		DFCLAJHAKPH();
	}

	public DJGGFANMNEP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			BBADBPKMNDA = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
		}
	}

	private void JANJCJEIHJC(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < GBLGNOBFEOG.Count)
		{
			if (MPCJCJHCFDP >= 0 && MPCJCJHCFDP < GBLGNOBFEOG.Count)
			{
				GBLGNOBFEOG.get_Item(MPCJCJHCFDP)?.FDCCAGAIPBJ(GFDABLKFBKG: false);
			}
			MPCJCJHCFDP = JFDBEBMJNEE;
			GBLGNOBFEOG.get_Item(MPCJCJHCFDP)?.FDCCAGAIPBJ(GFDABLKFBKG: true);
			KMGKOBJIBMH(JFDBEBMJNEE == 0);
		}
	}

	private void KMGKOBJIBMH(bool FJAMDOLBJOC)
	{
		HMGNKIMGGFL hMGNKIMGGFL = Singleton<EFEPLNMFCBB>.Instance.FEDCHJEMBIF(BBADBPKMNDA);
		if (hMGNKIMGGFL == null)
		{
			return;
		}
		uint num = Singleton<EFEPLNMFCBB>.Instance.EEBOBBCFABK(BBADBPKMNDA);
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return;
		}
		uint num2 = dataById.CIJCPACCDMD.KBPCOLMMOPB();
		if (LKPKEOCIFAI.OICNMJGBONB.GetDataById(num2) == null)
		{
			return;
		}
		OLHHEFFNOKP dataById2 = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(num);
		if (dataById2 == null)
		{
			return;
		}
		HNOIJIAPLAD dataById3 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById2.GICFPAGICGE);
		if (dataById3 == null || LKPKEOCIFAI.EKAILJAPOFG.GetDataById(dataById3.EBIJGBFLIBJ) == null)
		{
			return;
		}
		foreach (OLGLAEAJENM item in CFHFDPAOPNH)
		{
			item?.MHEEICBDOEE();
		}
		CFHFDPAOPNH.Clear();
		if (hMGNKIMGGFL.KNGCLOMJAEB == null || hMGNKIMGGFL.KNGCLOMJAEB.MPLAEMJPPCL == null)
		{
			return;
		}
		RepeatedField<AKDHKEJHJKH> CJMNKOPNMGO = hMGNKIMGGFL.KNGCLOMJAEB.MPLAEMJPPCL;
		if (FJAMDOLBJOC)
		{
			OLGLAEAJENM oLGLAEAJENM = new OLGLAEAJENM(FAALMOIFKAC.GHHMGPGKEBD());
			List<AKDHKEJHJKH> bJEKMCDEGKJ = MPLCJOBBPON(0u, ref CJMNKOPNMGO);
			oLGLAEAJENM.PKBKGFGNFBL(GIGHGOAAPFN: true, dataById3.BJHIGAPDGBP, bJEKMCDEGKJ, dataById2.EKJOBFFGEPF, dataById2.INBEPFFJIJG, 0);
			CFHFDPAOPNH.Add(oLGLAEAJENM);
			return;
		}
		for (int i = 0; i < dataById3.FEFGJIJLBMB.Count; i++)
		{
			uint num3 = (uint)dataById3.FEFGJIJLBMB[i];
			if (num3 != 0)
			{
				OLGLAEAJENM oLGLAEAJENM2 = new OLGLAEAJENM(FAALMOIFKAC.GHHMGPGKEBD());
				List<AKDHKEJHJKH> bJEKMCDEGKJ2 = MPLCJOBBPON((uint)(i + 1), ref CJMNKOPNMGO);
				oLGLAEAJENM2.PKBKGFGNFBL(GIGHGOAAPFN: false, num3, bJEKMCDEGKJ2, dataById2.EKJOBFFGEPF, dataById2.INBEPFFJIJG, i + 1);
				CFHFDPAOPNH.Add(oLGLAEAJENM2);
			}
		}
	}

	public static List<AKDHKEJHJKH> MPLCJOBBPON(uint JFDBEBMJNEE, ref RepeatedField<AKDHKEJHJKH> CJMNKOPNMGO)
	{
		List<AKDHKEJHJKH> list = new List<AKDHKEJHJKH>();
		foreach (AKDHKEJHJKH item in CJMNKOPNMGO)
		{
			if (item != null && item.ODMAPFKNDAO == JFDBEBMJNEE && item.FNLEFMLEHNK != 0)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		IIDOLMCHOHF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScroll_TabRoot");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		INOAGEMGOAL = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScroll_Item");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtn_BgClose");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	private void DFCLAJHAKPH()
	{
		foreach (AGOFPLGPKPD item3 in GBLGNOBFEOG)
		{
			item3?.MHEEICBDOEE();
		}
		GBLGNOBFEOG?.Clear();
		AGOFPLGPKPD item = new AGOFPLGPKPD(IIDOLMCHOHF.GHHMGPGKEBD(), new FADFLBJMJCN
		{
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(597032),
			BPNKIHNBAED = JANJCJEIHJC,
			JGHOMMNALCB = 0
		});
		GBLGNOBFEOG.Add(item);
		AGOFPLGPKPD item2 = new AGOFPLGPKPD(IIDOLMCHOHF.GHHMGPGKEBD(), new FADFLBJMJCN
		{
			MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(597033),
			BPNKIHNBAED = JANJCJEIHJC,
			JGHOMMNALCB = 1
		});
		GBLGNOBFEOG.Add(item2);
		JANJCJEIHJC(0);
		if (Singleton<EFEPLNMFCBB>.Instance.FEDCHJEMBIF(BBADBPKMNDA) == null)
		{
			return;
		}
		uint num = Singleton<EFEPLNMFCBB>.Instance.EEBOBBCFABK(BBADBPKMNDA);
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return;
		}
		uint num2 = dataById.CIJCPACCDMD.KBPCOLMMOPB();
		if (LKPKEOCIFAI.OICNMJGBONB.GetDataById(num2) == null)
		{
			return;
		}
		OLHHEFFNOKP dataById2 = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(num);
		if (dataById2 == null)
		{
			return;
		}
		HNOIJIAPLAD dataById3 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById2.GICFPAGICGE);
		if (dataById3 != null)
		{
			if (dataById3.FEFGJIJLBMB == null || dataById3.FEFGJIJLBMB.Count == 0)
			{
				IIDOLMCHOHF.transform.EJIOKCJNFOL(JMIBAFKJDJF: false);
			}
			else
			{
				IIDOLMCHOHF.transform.EJIOKCJNFOL(JMIBAFKJDJF: true);
			}
		}
	}

	protected override void FALCDMCOLAO()
	{
		foreach (OLGLAEAJENM item in CFHFDPAOPNH)
		{
			item?.MHEEICBDOEE();
		}
		CFHFDPAOPNH.Clear();
		foreach (AGOFPLGPKPD item2 in GBLGNOBFEOG)
		{
			item2?.MHEEICBDOEE();
		}
		GBLGNOBFEOG?.Clear();
		base.FALCDMCOLAO();
	}
}
