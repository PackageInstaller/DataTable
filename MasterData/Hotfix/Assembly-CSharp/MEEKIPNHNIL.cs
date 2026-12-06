using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MEEKIPNHNIL : GLMODAAAOHM
{
	[CompilerGenerated]
	private uint NGFILBGAAPC__BackingField;

	[CompilerGenerated]
	private CNIHEGJDDHA BLCMGJHDGFB__BackingField;

	[CompilerGenerated]
	private GLMODAAAOHM HFKJFKKKDGG__BackingField;

	[CompilerGenerated]
	private GLMODAAAOHM AHLJCIOHDCD__BackingField;

	[CompilerGenerated]
	private GLMODAAAOHM NHPKKLHPPME__BackingField;

	[CompilerGenerated]
	private Transform NPBGBFBJFAG__BackingField;

	[CompilerGenerated]
	private bool KFDBOGAIKNA__BackingField;

	[CompilerGenerated]
	private AMNCOLGCLID HAMBCJDBNHJ__BackingField;

	[CompilerGenerated]
	private AMNCOLGCLID HOEBIODDAJK__BackingField;

	private List<uint> PAPDPMADJAK;

	private Action<GLMODAAAOHM, bool, bool> BIFACKGDONA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform BPFNKINGNGB;

	private RectTransform GNJMGPEPKGP;

	private Component NGAHDLCHJLE;

	private Text MDPHBEDHNFI;

	private Text LACNGGCMDIO;

	private GFButton DHKLBHIPFII;

	private Animator EOBHELMIIEL;

	private RectTransform DDKJEHBNIIB;

	private RectTransform GKDDENBLEGI;

	private RectTransform NGJHFEDNLDB;

	private RectTransform OFNLOJEPNMG;

	private RectTransform MBODFKLICHK;

	public uint HLGOBEKGCCA
	{
		[CompilerGenerated]
		get
		{
			return NGFILBGAAPC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NGFILBGAAPC__BackingField = value;
		}
	}

	public CNIHEGJDDHA DLMPLBKPLHF
	{
		[CompilerGenerated]
		get
		{
			return BLCMGJHDGFB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BLCMGJHDGFB__BackingField = value;
		}
	}

	public GLMODAAAOHM JOFACNGGJHI
	{
		[CompilerGenerated]
		get
		{
			return HFKJFKKKDGG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HFKJFKKKDGG__BackingField = value;
		}
	}

	public GLMODAAAOHM LFGLKOPNHPI
	{
		[CompilerGenerated]
		get
		{
			return AHLJCIOHDCD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AHLJCIOHDCD__BackingField = value;
		}
	}

	public GLMODAAAOHM ABNHPANKMDI
	{
		[CompilerGenerated]
		get
		{
			return NHPKKLHPPME__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NHPKKLHPPME__BackingField = value;
		}
	}

	public Transform OHFHGEIBEFP
	{
		[CompilerGenerated]
		get
		{
			return NPBGBFBJFAG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NPBGBFBJFAG__BackingField = value;
		}
	}

	public bool IGEOKNILOCF
	{
		[CompilerGenerated]
		get
		{
			return KFDBOGAIKNA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KFDBOGAIKNA__BackingField = value;
		}
	}

	public AMNCOLGCLID JAEFHOENKDA
	{
		[CompilerGenerated]
		get
		{
			return HAMBCJDBNHJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HAMBCJDBNHJ__BackingField = value;
		}
	}

	public AMNCOLGCLID IPOHCNEOJCO
	{
		[CompilerGenerated]
		get
		{
			return HOEBIODDAJK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HOEBIODDAJK__BackingField = value;
		}
	}

	public void HHMMGKMILOG()
	{
		if (DLMPLBKPLHF != null)
		{
			bool jLDANEKNAAH = Singleton<ANLAMDLLMCM>.Instance.GMAAANMFEGG(DLMPLBKPLHF.AKLDKDNDKIP);
			MBODFKLICHK.KJKHOEOBEPE(jLDANEKNAAH);
		}
	}

	private void LOIJMEEHCHN(GameObject PJIBLJBPEAO)
	{
		BIFACKGDONA?.Invoke(this, arg2: true, arg3: false);
	}

	public void BDMCJKAAOCL(double LNMBPJHDCHD)
	{
		if (DLMPLBKPLHF != null)
		{
			BPFNKINGNGB.anchoredPosition = new Vector2((float)((double)DLMPLBKPLHF.GKMELDANOLP.x + LNMBPJHDCHD), DLMPLBKPLHF.GKMELDANOLP.y);
		}
	}

	public void EDCPAHMMPKP(bool MLAEJJNBIAI)
	{
		if (JAEFHOENKDA != null && ABNHPANKMDI != null)
		{
			JAEFHOENKDA.LBLLFFKDNPH(ABNHPANKMDI.IGEOKNILOCF);
		}
		if (IPOHCNEOJCO != null && LFGLKOPNHPI != null)
		{
			IPOHCNEOJCO.LBLLFFKDNPH(LFGLKOPNHPI.IGEOKNILOCF);
		}
	}

	public void FKMOPLFDHKC(Action<GLMODAAAOHM, bool, bool> EKKHGACDHMG)
	{
		BIFACKGDONA = EKKHGACDHMG;
	}

	public void KCKMOHCANIL(Vector3 IELCECJECBE, Vector3 LLMIPOFIFOC)
	{
		if (JAEFHOENKDA != null)
		{
			JAEFHOENKDA.PDHGAEEHAEC(IELCECJECBE, LLMIPOFIFOC);
		}
		EDCPAHMMPKP(MLAEJJNBIAI: false);
	}

	public MEEKIPNHNIL(Transform NMMILDIJDLE)
	{
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("story/Btn_StoryChapterPlotListItem.prefab");
		MHCKECCEIAH.CDGBJPIFIIN(gameObject, NMMILDIJDLE.gameObject);
		CABFAEFNFJI(gameObject.transform);
		BIPHEMFGAFD();
		OHFHGEIBEFP = IIOABMACGMK;
		EOBHELMIIEL.keepAnimatorControllerStateOnDisable = true;
	}

	public void PCHJACLDKCP()
	{
		GFIMHFKECCB();
		PAPDPMADJAK = Singleton<ANLAMDLLMCM>.Instance.PADNPPOPOLM(DLMPLBKPLHF.IHCHOJFOAAJ);
	}

	private void BIPHEMFGAFD()
	{
		MHCKECCEIAH.DCCGIKDBLPO(DHKLBHIPFII).onClick = LOIJMEEHCHN;
	}

	private void GFIMHFKECCB()
	{
		HNOIJIAPLAD hNOIJIAPLAD = HOMJKCMHFCE.AFEFBLCNOHI(DLMPLBKPLHF.AKLDKDNDKIP);
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<ANLAMDLLMCM>.Instance.CJFEDHMKPEP(DLMPLBKPLHF.IHCHOJFOAAJ);
		bool flag = oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0;
		if (hNOIJIAPLAD != null)
		{
			OFNLOJEPNMG.gameObject.SetActive((hNOIJIAPLAD.BJCLDOAMCNB != 0) & flag);
			if (hNOIJIAPLAD.BJCLDOAMCNB != 0)
			{
				DOMCOHIKOFC dOMCOHIKOFC = new DOMCOHIKOFC();
				dOMCOHIKOFC.HHAHKCHBOLM(NGJHFEDNLDB.gameObject);
				dOMCOHIKOFC.PKBKGFGNFBL(hNOIJIAPLAD.BJCLDOAMCNB);
			}
			LACNGGCMDIO.text = DLMPLBKPLHF.GIJKEOCDPIN;
			IGEOKNILOCF = Singleton<ANLAMDLLMCM>.Instance.EGPBMIHPMAH(DLMPLBKPLHF.IHCHOJFOAAJ);
			bool flag2 = hNOIJIAPLAD.KNGIGMINNKK != 0;
			if (flag2)
			{
				MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC((int)hNOIJIAPLAD.KNGIGMINNKK);
			}
			MDPHBEDHNFI.transform.parent.gameObject.SetActive(flag2);
			EOBHELMIIEL.SetBool("Locked", !IGEOKNILOCF);
			if (!IGEOKNILOCF)
			{
				EOBHELMIIEL.enabled = true;
				EOBHELMIIEL.Play("T", 1, 1f);
			}
			GNJMGPEPKGP.gameObject.SetActive(flag && IGEOKNILOCF);
			if (IGEOKNILOCF)
			{
				GKDDENBLEGI.gameObject.JMHGAPHAOEO(oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG > 0);
			}
			else
			{
				GKDDENBLEGI.gameObject.SetActive(value: false);
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BPFNKINGNGB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Self");
		GNJMGPEPKGP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NowProgress");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_Locked");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		LACNGGCMDIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StoryName");
		DHKLBHIPFII = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Stage");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
		NGJHFEDNLDB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RewardIcon");
		OFNLOJEPNMG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardIcon");
		MBODFKLICHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAudio");
	}

	public void MHEEICBDOEE()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(OHFHGEIBEFP.gameObject);
	}

	public void NKICCIJLMBM(Vector3 IELCECJECBE, Vector3 LLMIPOFIFOC)
	{
		if (IPOHCNEOJCO != null)
		{
			IPOHCNEOJCO.NKICCIJLMBM(IELCECJECBE, LLMIPOFIFOC);
		}
		EDCPAHMMPKP(MLAEJJNBIAI: false);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(uint JBNLGMDCFFI, CNIHEGJDDHA DMLAAAJAFLL)
	{
		HLGOBEKGCCA = JBNLGMDCFFI;
		DLMPLBKPLHF = DMLAAAJAFLL;
		if (DMLAAAJAFLL != null)
		{
			IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			PCHJACLDKCP();
			return;
		}
		IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		JOFACNGGJHI = null;
		ABNHPANKMDI = null;
		LFGLKOPNHPI = null;
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		DHKLBHIPFII.interactable = !AEGBDPPNNHC;
	}
}
