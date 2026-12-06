using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BHADAKEFHCE
{
	private LEAELEJNANN DMLAAAJAFLL;

	private Action<LEAELEJNANN> LKABPMLEGBO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	private Image GBPKIOJKBPO;

	private RectTransform BPHOHGJFFDP;

	private Text HOCBFALEKIO;

	private RectTransform KPLMBLGFGHB;

	private Text MCKDIJJNMLD;

	private Image CAGNEEPNOLB;

	private Image BLMABJNOCHH;

	private RectTransform HDNOCBKKKCH;

	public LEAELEJNANN MDOEPDEILIN => DMLAAAJAFLL;

	private void BLJINOLLEEE(LEAELEJNANN DMLAAAJAFLL)
	{
		KFGDGGJOILA dataById = LKPKEOCIFAI.NDMJCNPBPLN.GetDataById(DMLAAAJAFLL.IHCHOJFOAAJ);
		MKMCNLGKGJO mKMCNLGKGJO = Singleton<KILGDGPEMBF>.Instance.AHJKCLKLJCJ(EAOCDGOHLLM.PlanFunctionBattlepass);
		if (mKMCNLGKGJO != null)
		{
			long num = mKMCNLGKGJO.ONICPOLHFEP - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			string text = Singleton<OILGONAIODM>.Instance.GOEHHCNAMDM(TimeSpan.FromSeconds(num));
			string text2 = HOMJKCMHFCE.OEFJKLGKDEC(450042, text);
			GBPKIOJKBPO.sprite = APCFNMEIDEM.DJPIJMGCPPB("Store/Recommend", dataById.IFNONMEJKOE);
			BPHOHGJFFDP.KJKHOEOBEPE(JLDANEKNAAH: true);
			HOCBFALEKIO.text = text2;
			CAGNEEPNOLB.KJKHOEOBEPE(JLDANEKNAAH: false);
			BLMABJNOCHH.KJKHOEOBEPE(JLDANEKNAAH: true);
			KPLMBLGFGHB.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public void PKBKGFGNFBL(LEAELEJNANN DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL != null)
		{
			this.DMLAAAJAFLL = DMLAAAJAFLL;
			switch (DMLAAAJAFLL.OKAGOAJHNHE)
			{
			case KGIEJEOCKOK.Package:
				FPHMOCDBAPH(DMLAAAJAFLL);
				break;
			case KGIEJEOCKOK.MonthCard:
				NHBKBKLIIFL(DMLAAAJAFLL);
				break;
			case KGIEJEOCKOK.BattlePass:
				BLJINOLLEEE(DMLAAAJAFLL);
				break;
			}
			JMIMJLGFKGJ();
		}
	}

	public void JMIMJLGFKGJ()
	{
		KGIEJEOCKOK oKAGOAJHNHE = DMLAAAJAFLL.OKAGOAJHNHE;
		if (oKAGOAJHNHE == KGIEJEOCKOK.MonthCard)
		{
			HDNOCBKKKCH.KJKHOEOBEPE(Singleton<OILGONAIODM>.Instance.DIAEGGLNEGO());
		}
		else
		{
			HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void NHBKBKLIIFL(LEAELEJNANN DMLAAAJAFLL)
	{
		BBFGIKPHNGL dataById = LKPKEOCIFAI.DMKHIKOGBAO.GetDataById(DMLAAAJAFLL.IHCHOJFOAAJ);
		string text = null;
		uint iMJMMNPMIEH = (uint)Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(dataById.FPLAAHCJOOB).HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH;
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		KDPAGOKLCAH kDPAGOKLCAH = Singleton<AccountNetCmdHandler>.Instance.BMCMJCACAKM(iMJMMNPMIEH);
		if (kDPAGOKLCAH != null && kDPAGOKLCAH.CDBNNOBMGMK > num)
		{
			int num2 = NJLJGIPKOMP.NKENDDOBFLL(kDPAGOKLCAH.CDBNNOBMGMK - num);
			if (num2 < dataById.CIFOEEDKKJG)
			{
				text = HOMJKCMHFCE.OEFJKLGKDEC(450041, num2);
			}
		}
		uint DLDPNDMADOL = 0u;
		string LEBJHIMKNPG = "";
		string GMNFCNHJOBE = "";
		string PAOAJDJKOGJ = "";
		BEKDKGOAJID(dataById.FPLAAHCJOOB, dataById.MOKDIAIEGHG, ref DLDPNDMADOL, ref LEBJHIMKNPG, ref GMNFCNHJOBE, ref PAOAJDJKOGJ);
		GBPKIOJKBPO.sprite = APCFNMEIDEM.DJPIJMGCPPB("Store/Recommend", dataById.IFNONMEJKOE);
		if (text == null)
		{
			BPHOHGJFFDP.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			BPHOHGJFFDP.KJKHOEOBEPE(JLDANEKNAAH: true);
			HOCBFALEKIO.text = text;
			CAGNEEPNOLB.KJKHOEOBEPE(JLDANEKNAAH: true);
			BLMABJNOCHH.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (DLDPNDMADOL == 0)
		{
			KPLMBLGFGHB.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			KPLMBLGFGHB.KJKHOEOBEPE(JLDANEKNAAH: true);
			MCKDIJJNMLD.text = $"-{DLDPNDMADOL}%";
		}
		KPLMBLGFGHB.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void CFHIPHDPNFF(GameObject ILBHDFODPJI)
	{
		LKABPMLEGBO?.Invoke(DMLAAAJAFLL);
	}

	public void MHEEICBDOEE()
	{
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject).onClick = null;
		LKABPMLEGBO = null;
	}

	private void BEKDKGOAJID(uint KMAEHLLIODO, uint LHKCFALLELM, ref uint DLDPNDMADOL, ref string LEBJHIMKNPG, ref string GMNFCNHJOBE, ref string PAOAJDJKOGJ)
	{
		//Discarded unreachable code: IL_00b1
		//IL_0003: Invalid comparison between I4 and Unknown
		//IL_0043->IL0043: Incompatible stack heights: 1 vs 0
		if (3 <= (int)/*Error near IL_0001: ldloca 60 (out-of-bounds)*/)
		{
			if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
			{
				/*Error near IL_004b: Invalid branch target*/;
			}
			if (/*Error near IL_000e: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/)
			{
				if (/*Error near IL_0010: Stack underflow*/ >= /*Error near IL_0010: Stack underflow*/)
				{
					/*Error near IL_0010: Unknown opcode: 0xFF*/;
				}
				/*Error near IL_0069: Metadata token must be either a methoddef, memberref or methodspec*/;
			}
			_ = 1;
		}
		if (/*Error near IL_0048: Stack underflow*/ > /*Error near IL_0048: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0048: Unknown opcode: 0xC1*/;
	}

	public void BIAOPJMJOEO(Action<LEAELEJNANN> JJKNCOLEFOO)
	{
		LKABPMLEGBO = JJKNCOLEFOO;
	}

	private void FPHMOCDBAPH(LEAELEJNANN DMLAAAJAFLL)
	{
		ENLCOFFJOPA dataById = LKPKEOCIFAI.OBKNHJKNENL.GetDataById(DMLAAAJAFLL.IHCHOJFOAAJ);
		GBPKIOJKBPO.sprite = APCFNMEIDEM.DJPIJMGCPPB("Store/Recommend", dataById.IFNONMEJKOE);
		BPHOHGJFFDP.KJKHOEOBEPE(JLDANEKNAAH: false);
		CAGNEEPNOLB.KJKHOEOBEPE(JLDANEKNAAH: false);
		BLMABJNOCHH.KJKHOEOBEPE(JLDANEKNAAH: false);
		KPLMBLGFGHB.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public BHADAKEFHCE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ.gameObject).onClick = CFHIPHDPNFF;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		BPHOHGJFFDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Hint");
		HOCBFALEKIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hint");
		KPLMBLGFGHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Discount");
		MCKDIJJNMLD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Discount");
		CAGNEEPNOLB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_HintCard");
		BLMABJNOCHH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_HintTime");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void NKKEJDKGIKJ(bool AEGBDPPNNHC)
	{
		FFMKONOGMHJ.interactable = !AEGBDPPNNHC;
	}
}
