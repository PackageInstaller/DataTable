using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JGCIEFGEANI
{
	private List<MKEFCPKJJKB> BCDIOKHDCHC = new List<MKEFCPKJJKB>();

	private MKEFCPKJJKB PPJOFLFLOEE;

	private List<GFPGADKMNJM> GPJBOFOMLCH = new List<GFPGADKMNJM>();

	private List<GCGJNPADCOE> EIMAMGPCFFA = new List<GCGJNPADCOE>();

	private List<GHHIHIICCFP> NPKKHFDJMJP = new List<GHHIHIICCFP>();

	private bool ILHDFNIFFHD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text BALPIFAECBK;

	private ScrollListChild KAJIADBBMCL;

	private Text ALECGJNLLNK;

	private SmoothMask JIOGBBNINNP;

	private ScrollListChild OLNKONPOCHL;

	private ScrollListChild APICMEGEKCA;

	private Image GBPKIOJKBPO;

	private RectTransform FELIPJKPKEE;

	public void JIPOGAIAIOF(MKEFCPKJJKB OIAPNLFMIFI, bool CPFCNFKCNOA)
	{
		if (OIAPNLFMIFI.FNLGCMJABCJ)
		{
			PPJOFLFLOEE?.NKKEJDKGIKJ(GFDABLKFBKG: false);
			PPJOFLFLOEE = OIAPNLFMIFI;
			PPJOFLFLOEE.NKKEJDKGIKJ(GFDABLKFBKG: true);
			DBBPPHOCLEC();
			if (CPFCNFKCNOA)
			{
				IIOABMACGMK.GetComponentInChildren<Animator>()?.SetTrigger("Switch");
			}
		}
	}

	public void MHEEICBDOEE()
	{
		ILHDFNIFFHD = true;
	}

	private void DBBPPHOCLEC()
	{
		if (ILHDFNIFFHD || PPJOFLFLOEE == null)
		{
			return;
		}
		HLFHJEOKGDE dataById = LKPKEOCIFAI.DJINGMJOLJH.GetDataById(PPJOFLFLOEE.JPCDKDEOKMG.AKLDKDNDKIP);
		DCLHIBHKHKB.text = ((dataById != null) ? dataById.LOFOELMBDBM.EFBNCCHMFCE : "");
		BALPIFAECBK.text = JPKBLHJDOAI.MEKONCAOKFG(PPJOFLFLOEE.JPCDKDEOKMG.CKDEHPPKOEB);
		GBPKIOJKBPO.sprite = APCFNMEIDEM.CJNGONEAOEM("Handbook", PPJOFLFLOEE.JPCDKDEOKMG.OFCGONAHHGK);
		uint num = Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP;
		uint num2 = Singleton<MHJIIPMGNOD>.Instance.HFNKKMCJFON;
		FELIPJKPKEE.gameObject.JMHGAPHAOEO(num < num2 && Singleton<MHJIIPMGNOD>.Instance.AEJFFPJNPCN(PPJOFLFLOEE.JPCDKDEOKMG.AKLDKDNDKIP, num) != Singleton<MHJIIPMGNOD>.Instance.AEJFFPJNPCN(PPJOFLFLOEE.JPCDKDEOKMG.AKLDKDNDKIP, num2));
		GPJBOFOMLCH.Clear();
		foreach (GFPGADKMNJM item in LKPKEOCIFAI.HIDHLEPJIGK.GetList())
		{
			if (Singleton<MHJIIPMGNOD>.Instance.KFAHNIHDHOB(PPJOFLFLOEE.JPCDKDEOKMG.AKLDKDNDKIP, item.IHCHOJFOAAJ, num) != 0)
			{
				GPJBOFOMLCH.Add(item);
			}
		}
		GPJBOFOMLCH.Sort((GFPGADKMNJM x, GFPGADKMNJM y) => x.HDLBLNMJEIF.CompareTo(y.HDLBLNMJEIF));
		foreach (GCGJNPADCOE item2 in EIMAMGPCFFA)
		{
			item2.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int num3 = 0; num3 < GPJBOFOMLCH.Count; num3++)
		{
			GCGJNPADCOE gCGJNPADCOE;
			if (num3 < EIMAMGPCFFA.Count)
			{
				gCGJNPADCOE = EIMAMGPCFFA.get_Item(num3);
			}
			else
			{
				gCGJNPADCOE = new GCGJNPADCOE(KAJIADBBMCL.GHHMGPGKEBD());
				EIMAMGPCFFA.Add(gCGJNPADCOE);
			}
			gCGJNPADCOE.AGHHMENBCAK(IDJOLHPECMD: true);
			gCGJNPADCOE.PKBKGFGNFBL(PPJOFLFLOEE.JPCDKDEOKMG.AKLDKDNDKIP, num, GPJBOFOMLCH.get_Item(num3));
		}
		uint num4 = 0u;
		uint num5 = 0u;
		foreach (GFPGADKMNJM item3 in LKPKEOCIFAI.HIDHLEPJIGK.GetList())
		{
			uint num6 = Singleton<MHJIIPMGNOD>.Instance.GDHBEAKCFOL(PPJOFLFLOEE.JPCDKDEOKMG.AKLDKDNDKIP, item3.IHCHOJFOAAJ);
			num4 += num6 * item3.CFPDINLKEEA;
			uint num7 = Singleton<MHJIIPMGNOD>.Instance.KFAHNIHDHOB(PPJOFLFLOEE.JPCDKDEOKMG.AKLDKDNDKIP, item3.IHCHOJFOAAJ, num2);
			num5 += num7 * item3.CFPDINLKEEA;
		}
		uint num8 = ((num5 != 0) ? ((num4 * 100 + num5 - 1) / num5) : 0u);
		ALECGJNLLNK.text = $"{num8}%";
		JIOGBBNINNP.FillAmount = Mathf.Clamp01((float)num8 / 100f);
		foreach (GHHIHIICCFP item4 in NPKKHFDJMJP)
		{
			item4.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		CEOGPBEHIGH dataById2 = LKPKEOCIFAI.EDGCJJOPEAB.GetDataById(PPJOFLFLOEE.JPCDKDEOKMG.AKLDKDNDKIP);
		if (dataById2 == null)
		{
			return;
		}
		for (int num9 = 0; num9 < dataById2.BJHIGAPDGBP.Count; num9++)
		{
			GHHIHIICCFP gHHIHIICCFP;
			if (num9 < NPKKHFDJMJP.Count)
			{
				gHHIHIICCFP = NPKKHFDJMJP.get_Item(num9);
			}
			else
			{
				gHHIHIICCFP = new GHHIHIICCFP(OLNKONPOCHL.GHHMGPGKEBD());
				NPKKHFDJMJP.Add(gHHIHIICCFP);
			}
			gHHIHIICCFP.AGHHMENBCAK(IDJOLHPECMD: true);
			gHHIHIICCFP.PKBKGFGNFBL(dataById2.BJHIGAPDGBP[num9], dataById2.BJHIGAPDGBP[dataById2.BJHIGAPDGBP.Length - 1], KIHGKFNPLJI);
		}
	}

	public void FOHKHIIMKMK()
	{
		List<GGKNNFIEMNN> list = LKPKEOCIFAI.CAIBGPKMLNG.GetList();
		foreach (MKEFCPKJJKB item in BCDIOKHDCHC)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		PPJOFLFLOEE?.NKKEJDKGIKJ(GFDABLKFBKG: false);
		PPJOFLFLOEE = null;
		int num = -1;
		for (int i = 0; i < list.Count; i++)
		{
			if (Singleton<MHJIIPMGNOD>.Instance.JJMPEJPHEAC(list.get_Item(i).AKLDKDNDKIP))
			{
				if (num < 0)
				{
					num = i;
				}
				if (BGPGPEKEEBA(list.get_Item(i)))
				{
					num = i;
					break;
				}
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			MKEFCPKJJKB mKEFCPKJJKB;
			if (j < BCDIOKHDCHC.Count)
			{
				mKEFCPKJJKB = BCDIOKHDCHC.get_Item(j);
			}
			else
			{
				mKEFCPKJJKB = new MKEFCPKJJKB(APICMEGEKCA.GHHMGPGKEBD());
				BCDIOKHDCHC.Add(mKEFCPKJJKB);
			}
			mKEFCPKJJKB.AGHHMENBCAK(IDJOLHPECMD: true);
			mKEFCPKJJKB.PKBKGFGNFBL(list.get_Item(j), JIPOGAIAIOF);
			if (j == num)
			{
				JIPOGAIAIOF(mKEFCPKJJKB, CPFCNFKCNOA: false);
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		JIOGBBNINNP = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_GrpBar");
		OLNKONPOCHL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpRewardList");
		APICMEGEKCA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpMap");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		FELIPJKPKEE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_HintLv");
	}

	[CompilerGenerated]
	private void EHBAGPEMIPA(int JDDALMNFPKL)
	{
		if (!ILHDFNIFFHD && JDDALMNFPKL == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(null, DBBPPHOCLEC));
		}
	}

	private bool BGPGPEKEEBA(GGKNNFIEMNN KGKDMPAAENL)
	{
		CEOGPBEHIGH dataById = LKPKEOCIFAI.EDGCJJOPEAB.GetDataById(KGKDMPAAENL.AKLDKDNDKIP);
		if (dataById == null)
		{
			return false;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			if (Singleton<MHJIIPMGNOD>.Instance.HKHOPHKBBJC(item) == PNJFNFMIEAA.CanReceive)
			{
				return true;
			}
		}
		return false;
	}

	private void KIHGKFNPLJI(GHHIHIICCFP OIAPNLFMIFI)
	{
		if (Singleton<MHJIIPMGNOD>.Instance.HKHOPHKBBJC(OIAPNLFMIFI.IHPKLGJAFHC) == PNJFNFMIEAA.CanReceive)
		{
			if (CPCHHGOFGPK.NADKMOPHAHO())
			{
				return;
			}
			CPCHHGOFGPK.HLOBHDPCLOL();
			Singleton<MHJIIPMGNOD>.Instance.IBANJKIKMJL(PPJOFLFLOEE.JPCDKDEOKMG.AKLDKDNDKIP, (int JDDALMNFPKL) =>
			{
				if (!ILHDFNIFFHD && JDDALMNFPKL == -1000001)
				{
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(null, DBBPPHOCLEC));
				}
			});
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESHandbookProgressDialog, PPJOFLFLOEE.JPCDKDEOKMG.AKLDKDNDKIP);
		}
	}

	public JGCIEFGEANI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
