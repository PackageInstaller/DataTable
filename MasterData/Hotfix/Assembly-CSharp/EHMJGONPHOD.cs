using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EHMJGONPHOD
{
	private BBKEDJFEDDH HJDHALBFJAJ;

	private KEKJOAGEEFA OKPMIFLCKBH;

	private List<MJHJCPICCOD> OEGEFIMONFI = new List<MJHJCPICCOD>();

	private bool CICLGHOOBPG;

	private uint IHCHOJFOAAJ;

	private Action<int> HINLOFFLLGO;

	private IgnoreAutoScrollFade PCDLNBJGFNA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Button NMLEDDFACCG;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform BPANIINPJPH;

	private RectTransform GMJGMENDLDL;

	public void MHEEICBDOEE()
	{
		for (int i = 0; i < OEGEFIMONFI.Count; i++)
		{
			OEGEFIMONFI.get_Item(i).MHEEICBDOEE();
		}
		OEGEFIMONFI.Clear();
		HNPDKPBBNJF.BGEOHDGJPOC(IIOABMACGMK.gameObject);
	}

	[CompilerGenerated]
	private void HFMAKKJJNMN(int BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		throw /*Error near IL_0003: Stack underflow*/;
	}

	public EHMJGONPHOD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = MJOIPNPBIKH;
	}

	public void DFCHGIHMNLD(bool LHAKAMMMCHM)
	{
		if (!(PCDLNBJGFNA == null))
		{
			PCDLNBJGFNA.enabled = LHAKAMMMCHM;
		}
	}

	public void PKBKGFGNFBL(BBKEDJFEDDH ECOFMJGEDOD, Action<int> PDKHPNJPKJH)
	{
		HINLOFFLLGO = PDKHPNJPKJH;
		ALECGJNLLNK.text = ECOFMJGEDOD.CFPDINLKEEA.ToString();
		bool flag = Singleton<BGOLELMCJCK>.Instance.GICPGENGDIP >= ECOFMJGEDOD.CFPDINLKEEA;
		bool flag2 = Singleton<BGOLELMCJCK>.Instance.JCLNOOOAGEN.Contains(ECOFMJGEDOD.BJHIGAPDGBP);
		GMJGMENDLDL.KJKHOEOBEPE(flag2);
		BPANIINPJPH.KJKHOEOBEPE(!flag2);
		NMLEDDFACCG.KJKHOEOBEPE(flag && !flag2);
		IHCHOJFOAAJ = ECOFMJGEDOD.IHCHOJFOAAJ;
		PCHJACLDKCP(ECOFMJGEDOD.NLDIEBOKMDP, flag2);
		CICLGHOOBPG = false;
	}

	[CompilerGenerated]
	private void NIMCGAOHBJP(int BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		throw /*Error near IL_0003: Stack underflow*/;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		BPANIINPJPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinish");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
	}

	public void PKBKGFGNFBL(KEKJOAGEEFA ECOFMJGEDOD, Action<int> PDKHPNJPKJH)
	{
		HINLOFFLLGO = PDKHPNJPKJH;
		ALECGJNLLNK.text = ECOFMJGEDOD.CFPDINLKEEA.ToString();
		bool flag = Singleton<BGOLELMCJCK>.Instance.LBPLNFOLKLG >= ECOFMJGEDOD.CFPDINLKEEA;
		bool flag2 = Singleton<BGOLELMCJCK>.Instance.GLCKCPJGNOE.Contains(ECOFMJGEDOD.IHCHOJFOAAJ);
		IHCHOJFOAAJ = ECOFMJGEDOD.IHCHOJFOAAJ;
		NMLEDDFACCG.KJKHOEOBEPE(flag && !flag2);
		GMJGMENDLDL.KJKHOEOBEPE(flag2);
		BPANIINPJPH.KJKHOEOBEPE(!flag2);
		PCHJACLDKCP(ECOFMJGEDOD.NLDIEBOKMDP, flag2);
		CICLGHOOBPG = true;
	}

	private void PCHJACLDKCP(JHCFGJPMEPJ DEPFNNKNHEN, bool OPMPBOJOIKJ)
	{
		for (int i = 0; i < DEPFNNKNHEN.OMLJOLDNBOE.Count; i++)
		{
			MJHJCPICCOD mJHJCPICCOD = null;
			if (i >= OEGEFIMONFI.Count)
			{
				mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
				OEGEFIMONFI.Add(mJHJCPICCOD);
			}
			else
			{
				mJHJCPICCOD = OEGEFIMONFI.get_Item(i);
			}
			mJHJCPICCOD.OEFDOBHINHI(DEPFNNKNHEN.OMLJOLDNBOE[i], (int)DEPFNNKNHEN.DNKINNAGKKE[i], 0L);
			mJHJCPICCOD.FJMNGEOGJKF(OPMPBOJOIKJ);
			mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
		}
		for (int j = DEPFNNKNHEN.OMLJOLDNBOE.Count; j < OEGEFIMONFI.Count; j++)
		{
			OEGEFIMONFI.get_Item(j).FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
	}

	public void IBJBMHICOHK()
	{
		PCDLNBJGFNA = IIOABMACGMK.gameObject.AddComponent<IgnoreAutoScrollFade>();
	}

	private void MJOIPNPBIKH(GameObject PJIBLJBPEAO)
	{
		if (CICLGHOOBPG)
		{
			Singleton<BGOLELMCJCK>.Instance.HMEHIPBNNLL(IHCHOJFOAAJ, (int BPHHALPPCME) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				throw /*Error near IL_0003: Stack underflow*/;
			});
			return;
		}
		Singleton<BGOLELMCJCK>.Instance.CMLPCLLJGDN(IHCHOJFOAAJ, HEJGACGKEBN: false, (int BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			throw /*Error near IL_0003: Stack underflow*/;
		});
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
