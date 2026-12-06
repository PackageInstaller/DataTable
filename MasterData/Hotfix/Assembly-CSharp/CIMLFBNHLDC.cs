using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CIMLFBNHLDC : GLMODAAAOHM
{
	private class DNKACLOODKL
	{
		private Image AGOPLNCGBPO;

		private RectTransform KKCPBDLFOPM;

		private RectTransform CFKDCNOBEIF;

		private RectTransform HFEKFDIMKJD;

		private RectTransform HINEEKINJNA;

		private RectTransform EILNDFMBFMI;

		private RectTransform HCJJBCOPCJE;

		public void LJHMCCKCGPB()
		{
			HFEKFDIMKJD.KJKHOEOBEPE(JLDANEKNAAH: false);
			HINEEKINJNA.KJKHOEOBEPE(JLDANEKNAAH: false);
			EILNDFMBFMI.KJKHOEOBEPE(JLDANEKNAAH: true);
			HCJJBCOPCJE.KJKHOEOBEPE(JLDANEKNAAH: true);
		}

		public DNKACLOODKL(Transform IIHMKDNGOAA)
		{
			if (IIHMKDNGOAA != null)
			{
				AGOPLNCGBPO = IIHMKDNGOAA.GetComponent<Image>();
				CFKDCNOBEIF = MHCKECCEIAH.LBDMPBPAJNK(IIHMKDNGOAA.Find("Star_Off"));
				KKCPBDLFOPM = MHCKECCEIAH.LBDMPBPAJNK(IIHMKDNGOAA.Find("Star_On"));
				HINEEKINJNA = MHCKECCEIAH.LBDMPBPAJNK(CFKDCNOBEIF.Find("Icon"));
				HCJJBCOPCJE = MHCKECCEIAH.LBDMPBPAJNK(CFKDCNOBEIF.Find("IconHero"));
				HFEKFDIMKJD = MHCKECCEIAH.LBDMPBPAJNK(KKCPBDLFOPM.Find("Icon"));
				EILNDFMBFMI = MHCKECCEIAH.LBDMPBPAJNK(KKCPBDLFOPM.Find("IconHero"));
			}
		}

		public void EACJHAHBHAD()
		{
			HFEKFDIMKJD.KJKHOEOBEPE(JLDANEKNAAH: true);
			HINEEKINJNA.KJKHOEOBEPE(JLDANEKNAAH: true);
			EILNDFMBFMI.KJKHOEOBEPE(JLDANEKNAAH: false);
			HCJJBCOPCJE.KJKHOEOBEPE(JLDANEKNAAH: false);
		}

		public void BGJCJKNJGBE(bool JNFINIOCLBP)
		{
			MHCKECCEIAH.DGGKOILCEBJ(AGOPLNCGBPO, JNFINIOCLBP ? 1f : 0.5f);
			KKCPBDLFOPM.gameObject.SetActive(JNFINIOCLBP);
		}
	}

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

	private DNKACLOODKL[] AEHKDNBEEOF;

	private List<uint> PAPDPMADJAK;

	private Action<GLMODAAAOHM, bool, bool> BIFACKGDONA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform BPFNKINGNGB;

	private RectTransform GNJMGPEPKGP;

	private RectTransform NGAHDLCHJLE;

	private RectTransform GKDDENBLEGI;

	private Text NGKBJFMIKIF;

	private Text MDPHBEDHNFI;

	private Text APCGOKGBMKG;

	private Text ALECGJNLLNK;

	private GFButton DHKLBHIPFII;

	private Animator EOBHELMIIEL;

	private RectTransform DDKJEHBNIIB;

	private RectTransform DMIDJJKJPLJ;

	private RectTransform NJGEGOILODI;

	private RectTransform NGJHFEDNLDB;

	private RectTransform OFNLOJEPNMG;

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

	private void LOIJMEEHCHN(GameObject PJIBLJBPEAO)
	{
		BIFACKGDONA?.Invoke(this, arg2: true, arg3: false);
	}

	public void MHEEICBDOEE()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(OHFHGEIBEFP.gameObject);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void KCKMOHCANIL(Vector3 IELCECJECBE, Vector3 LLMIPOFIFOC)
	{
		if (JAEFHOENKDA != null)
		{
			JAEFHOENKDA.PDHGAEEHAEC(IELCECJECBE, LLMIPOFIFOC);
		}
		EDCPAHMMPKP(MLAEJJNBIAI: false);
	}

	public void BDMCJKAAOCL(double LNMBPJHDCHD)
	{
		if (DLMPLBKPLHF != null)
		{
			BPFNKINGNGB.anchoredPosition = new Vector2((float)((double)DLMPLBKPLHF.GKMELDANOLP.x + LNMBPJHDCHD), DLMPLBKPLHF.GKMELDANOLP.y);
		}
	}

	public void FKMOPLFDHKC(Action<GLMODAAAOHM, bool, bool> EKKHGACDHMG)
	{
		BIFACKGDONA = EKKHGACDHMG;
	}

	public void HHMMGKMILOG()
	{
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		DHKLBHIPFII.interactable = !AEGBDPPNNHC;
	}

	private void AFAJKNONLJO(OJKLJBHFLLF AODHMFGGAJN)
	{
		bool flag = Singleton<ANLAMDLLMCM>.Instance.IPBECCCBJOO(HLGOBEKGCCA);
		if (AODHMFGGAJN != null)
		{
			for (int i = 0; i < AEHKDNBEEOF.Length; i++)
			{
				AEHKDNBEEOF[i].BGJCJKNJGBE((flag ? AODHMFGGAJN.MHNFEKEJHOA : AODHMFGGAJN.IFLDLMDLHID) > i);
			}
		}
		else
		{
			for (int j = 0; j < AEHKDNBEEOF.Length; j++)
			{
				AEHKDNBEEOF[j].BGJCJKNJGBE(JNFINIOCLBP: false);
			}
		}
	}

	public void PCHJACLDKCP()
	{
		MCJNLPJANPB();
		PAPDPMADJAK = Singleton<ANLAMDLLMCM>.Instance.PADNPPOPOLM(DLMPLBKPLHF.IHCHOJFOAAJ);
	}

	private void MCJNLPJANPB()
	{
		HNOIJIAPLAD hNOIJIAPLAD = HOMJKCMHFCE.AFEFBLCNOHI(DLMPLBKPLHF.AKLDKDNDKIP);
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<ANLAMDLLMCM>.Instance.CJFEDHMKPEP(DLMPLBKPLHF.IHCHOJFOAAJ);
		bool flag = oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0;
		if (hNOIJIAPLAD == null)
		{
			return;
		}
		OFNLOJEPNMG.gameObject.SetActive((hNOIJIAPLAD.BJCLDOAMCNB != 0) & flag);
		if (hNOIJIAPLAD.BJCLDOAMCNB != 0)
		{
			DOMCOHIKOFC dOMCOHIKOFC = new DOMCOHIKOFC();
			dOMCOHIKOFC.HHAHKCHBOLM(NGJHFEDNLDB.gameObject);
			dOMCOHIKOFC.PKBKGFGNFBL(hNOIJIAPLAD.BJCLDOAMCNB);
		}
		APCGOKGBMKG.text = DLMPLBKPLHF.GIJKEOCDPIN;
		IGEOKNILOCF = Singleton<ANLAMDLLMCM>.Instance.EGPBMIHPMAH(DLMPLBKPLHF.IHCHOJFOAAJ);
		NGAHDLCHJLE.gameObject.SetActive(IGEOKNILOCF);
		int num = (int)(DLMPLBKPLHF.ABJHPHDOJHB - Singleton<ANLAMDLLMCM>.Instance.MCOPGGAFGHL(DLMPLBKPLHF.IHCHOJFOAAJ));
		if (num > 0)
		{
			ALECGJNLLNK.text = num + "/" + DLMPLBKPLHF.ABJHPHDOJHB;
		}
		else
		{
			ALECGJNLLNK.text = "<color=#FF5E41>" + num + "</color>/" + DLMPLBKPLHF.ABJHPHDOJHB;
		}
		NJGEGOILODI.gameObject.SetActive(DLMPLBKPLHF.ABJHPHDOJHB != 0);
		GNJMGPEPKGP.gameObject.SetActive(flag && IGEOKNILOCF);
		DMIDJJKJPLJ.gameObject.SetActive(DLMPLBKPLHF.PAPJDGEPNMB != 5 && hNOIJIAPLAD.EODFAJBFABI.Count > 0);
		EOBHELMIIEL.SetBool("Locked", !IGEOKNILOCF);
		if (!IGEOKNILOCF)
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(900009);
			EOBHELMIIEL.enabled = true;
			EOBHELMIIEL.Play("T", 1, 1f);
			GKDDENBLEGI.gameObject.SetActive(value: false);
		}
		else
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(28);
			if (oJKLJBHFLLF != null)
			{
				if (DLMPLBKPLHF.PAPJDGEPNMB == 5)
				{
					GKDDENBLEGI.gameObject.SetActive(value: true);
				}
				else
				{
					GKDDENBLEGI.gameObject.SetActive((Singleton<ANLAMDLLMCM>.Instance.IPBECCCBJOO(HLGOBEKGCCA) ? oJKLJBHFLLF.MHNFEKEJHOA : oJKLJBHFLLF.IFLDLMDLHID) >= HLKODPCMKNO.OGJEJOEIJCB);
				}
			}
			else
			{
				GKDDENBLEGI.gameObject.SetActive(value: false);
			}
		}
		bool flag2 = Singleton<ANLAMDLLMCM>.Instance.IPBECCCBJOO(HLGOBEKGCCA);
		for (int i = 0; i < AEHKDNBEEOF.Length; i++)
		{
			if (flag2)
			{
				AEHKDNBEEOF[i].LJHMCCKCGPB();
			}
			else
			{
				AEHKDNBEEOF[i].EACJHAHBHAD();
			}
		}
		AFAJKNONLJO(oJKLJBHFLLF);
	}

	public void NKICCIJLMBM(Vector3 IELCECJECBE, Vector3 LLMIPOFIFOC)
	{
		if (IPOHCNEOJCO != null)
		{
			IPOHCNEOJCO.NKICCIJLMBM(IELCECJECBE, LLMIPOFIFOC);
		}
		EDCPAHMMPKP(MLAEJJNBIAI: false);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BPFNKINGNGB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Self");
		GNJMGPEPKGP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NowProgress");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
		NGKBJFMIKIF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RandomNum");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		APCGOKGBMKG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StageName");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DHKLBHIPFII = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Stage");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		DMIDJJKJPLJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Star");
		NJGEGOILODI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextNum");
		NGJHFEDNLDB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RewardIcon");
		OFNLOJEPNMG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardIcon");
	}

	private void BIPHEMFGAFD()
	{
		AEHKDNBEEOF = new DNKACLOODKL[HLKODPCMKNO.OGJEJOEIJCB];
		for (int i = 0; i < HLKODPCMKNO.OGJEJOEIJCB; i++)
		{
			DNKACLOODKL dNKACLOODKL = new DNKACLOODKL(MHCKECCEIAH.LBDMPBPAJNK(IIOABMACGMK.Find("Root/GrpStar/Star_" + (i + 1))));
			AEHKDNBEEOF[i] = dNKACLOODKL;
		}
		MHCKECCEIAH.DCCGIKDBLPO(DHKLBHIPFII).onClick = LOIJMEEHCHN;
	}

	public CIMLFBNHLDC(Transform NMMILDIJDLE)
	{
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("story/Btn_HardChapterListItem.prefab");
		MHCKECCEIAH.CDGBJPIFIIN(gameObject, NMMILDIJDLE.gameObject);
		CABFAEFNFJI(gameObject.transform);
		BIPHEMFGAFD();
		NGKBJFMIKIF.text = HLKODPCMKNO.IKGGLHFGFJJ();
		OHFHGEIBEFP = IIOABMACGMK;
		EOBHELMIIEL.keepAnimatorControllerStateOnDisable = true;
	}

	public void EDCPAHMMPKP(bool MLAEJJNBIAI)
	{
		if (JAEFHOENKDA != null && ABNHPANKMDI != null)
		{
			JAEFHOENKDA.LBLLFFKDNPH(ABNHPANKMDI.IGEOKNILOCF);
		}
		if (IPOHCNEOJCO != null && JOFACNGGJHI != null)
		{
			if (JOFACNGGJHI.LFGLKOPNHPI != null)
			{
				IPOHCNEOJCO.LBLLFFKDNPH(JOFACNGGJHI.LFGLKOPNHPI.IGEOKNILOCF);
			}
			else
			{
				IPOHCNEOJCO.LBLLFFKDNPH(JOFACNGGJHI.IGEOKNILOCF);
			}
		}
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
		JOFACNGGJHI = null;
		ABNHPANKMDI = null;
		LFGLKOPNHPI = null;
		IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
	}
}
