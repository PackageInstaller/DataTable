using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KAGKHJCJOCC : GLMODAAAOHM
{
	private class IEGNIJKNNPP
	{
		private Transform IIHMKDNGOAA;

		private Image AGOPLNCGBPO;

		private RectTransform KKCPBDLFOPM;

		private RectTransform CFKDCNOBEIF;

		private RectTransform HFEKFDIMKJD;

		private RectTransform HINEEKINJNA;

		private RectTransform EILNDFMBFMI;

		private RectTransform HCJJBCOPCJE;

		public void BODIFNDGEAL(bool IDJOLHPECMD)
		{
			IIHMKDNGOAA.KJKHOEOBEPE(IDJOLHPECMD);
		}

		public void BGJCJKNJGBE(bool JNFINIOCLBP)
		{
			MHCKECCEIAH.DGGKOILCEBJ(AGOPLNCGBPO, JNFINIOCLBP ? 1f : 0.5f);
			KKCPBDLFOPM.gameObject.SetActive(JNFINIOCLBP);
		}

		public IEGNIJKNNPP(Transform IIHMKDNGOAA)
		{
			if (IIHMKDNGOAA != null)
			{
				this.IIHMKDNGOAA = IIHMKDNGOAA;
				AGOPLNCGBPO = IIHMKDNGOAA.GetComponent<Image>();
				CFKDCNOBEIF = MHCKECCEIAH.LBDMPBPAJNK(IIHMKDNGOAA.Find("Star_Off"));
				KKCPBDLFOPM = MHCKECCEIAH.LBDMPBPAJNK(IIHMKDNGOAA.Find("Star_On"));
				HINEEKINJNA = MHCKECCEIAH.LBDMPBPAJNK(CFKDCNOBEIF.Find("Icon"));
				HCJJBCOPCJE = MHCKECCEIAH.LBDMPBPAJNK(CFKDCNOBEIF.Find("IconHero"));
				HFEKFDIMKJD = MHCKECCEIAH.LBDMPBPAJNK(KKCPBDLFOPM.Find("Icon"));
				EILNDFMBFMI = MHCKECCEIAH.LBDMPBPAJNK(KKCPBDLFOPM.Find("IconHero"));
			}
		}

		public void LJHMCCKCGPB()
		{
			HFEKFDIMKJD.KJKHOEOBEPE(JLDANEKNAAH: false);
			HINEEKINJNA.KJKHOEOBEPE(JLDANEKNAAH: false);
			EILNDFMBFMI.KJKHOEOBEPE(JLDANEKNAAH: true);
			HCJJBCOPCJE.KJKHOEOBEPE(JLDANEKNAAH: true);
		}

		public void EACJHAHBHAD()
		{
			HFEKFDIMKJD.KJKHOEOBEPE(JLDANEKNAAH: true);
			HINEEKINJNA.KJKHOEOBEPE(JLDANEKNAAH: true);
			EILNDFMBFMI.KJKHOEOBEPE(JLDANEKNAAH: false);
			HCJJBCOPCJE.KJKHOEOBEPE(JLDANEKNAAH: false);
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

	private List<uint> PAPDPMADJAK;

	private IEGNIJKNNPP[] AEHKDNBEEOF;

	private Action<GLMODAAAOHM, bool, bool> BIFACKGDONA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform BPFNKINGNGB;

	private RectTransform GNJMGPEPKGP;

	private RectTransform NGAHDLCHJLE;

	private RectTransform GKDDENBLEGI;

	private Text NGKBJFMIKIF;

	private Text MDPHBEDHNFI;

	private Text IAAMABEKAKF;

	private GFButton DHKLBHIPFII;

	private Animator EOBHELMIIEL;

	private RectTransform DDKJEHBNIIB;

	private RectTransform DMIDJJKJPLJ;

	private RectTransform NGJHFEDNLDB;

	private RectTransform OFNLOJEPNMG;

	private RectTransform LOGBFHNEBLP;

	private RectTransform DDLIPIAEIGP;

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

	public void ELJEJGBLLNI()
	{
	}

	public void BDMCJKAAOCL(double LNMBPJHDCHD)
	{
		if (DLMPLBKPLHF != null)
		{
			BPFNKINGNGB.anchoredPosition = new Vector2((float)((double)DLMPLBKPLHF.GKMELDANOLP.x + LNMBPJHDCHD), DLMPLBKPLHF.GKMELDANOLP.y);
		}
	}

	public void NKICCIJLMBM(Vector3 IELCECJECBE, Vector3 LLMIPOFIFOC)
	{
		if (IPOHCNEOJCO != null)
		{
			IPOHCNEOJCO.NKICCIJLMBM(IELCECJECBE, LLMIPOFIFOC);
		}
		EDCPAHMMPKP(IGEOKNILOCF: false);
	}

	private void LOIJMEEHCHN(GameObject PJIBLJBPEAO)
	{
		BIFACKGDONA?.Invoke(this, arg2: true, arg3: false);
	}

	private void CHNFOHPBLIC()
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
		bool flag2 = hNOIJIAPLAD.KNGIGMINNKK != 0;
		if (flag2)
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC((int)hNOIJIAPLAD.KNGIGMINNKK);
		}
		MDPHBEDHNFI.transform.parent.gameObject.SetActive(flag2);
		IAAMABEKAKF.text = DLMPLBKPLHF.GIJKEOCDPIN;
		IGEOKNILOCF = Singleton<ANLAMDLLMCM>.Instance.EGPBMIHPMAH(DLMPLBKPLHF.IHCHOJFOAAJ);
		EOBHELMIIEL.SetBool("Locked", !IGEOKNILOCF);
		if (!IGEOKNILOCF)
		{
			EOBHELMIIEL.enabled = true;
			EOBHELMIIEL.Play("T", 1, 1f);
		}
		GNJMGPEPKGP.gameObject.SetActive(value: false);
		DMIDJJKJPLJ.gameObject.SetActive(DLMPLBKPLHF.PAPJDGEPNMB != 5 && DLMPLBKPLHF.PAPJDGEPNMB != 6 && hNOIJIAPLAD.EODFAJBFABI.Count > 0);
		DDLIPIAEIGP.gameObject.SetActive(DLMPLBKPLHF.PAPJDGEPNMB == 6);
		if (IGEOKNILOCF)
		{
			if (oJKLJBHFLLF != null)
			{
				if (DLMPLBKPLHF.PAPJDGEPNMB == 6 || DLMPLBKPLHF.PAPJDGEPNMB == 5)
				{
					GKDDENBLEGI.gameObject.SetActive(oJKLJBHFLLF.IGAHIEELFOG > 0);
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
		else
		{
			GKDDENBLEGI.gameObject.SetActive(value: false);
		}
		LOGBFHNEBLP.gameObject.SetActive(DLMPLBKPLHF.LPJGALKPCOI != "" && (oJKLJBHFLLF == null || !oJKLJBHFLLF.OHMNDODHFJE));
		bool flag3 = Singleton<ANLAMDLLMCM>.Instance.IPBECCCBJOO(HLGOBEKGCCA);
		for (int i = 0; i < AEHKDNBEEOF.Length; i++)
		{
			if (flag3)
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

	public void KCKMOHCANIL(Vector3 IELCECJECBE, Vector3 LLMIPOFIFOC)
	{
		if (JAEFHOENKDA != null)
		{
			JAEFHOENKDA.PDHGAEEHAEC(IELCECJECBE, LLMIPOFIFOC);
		}
		EDCPAHMMPKP(IGEOKNILOCF: false);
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
		IAAMABEKAKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BranchName");
		DHKLBHIPFII = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Stage");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		DMIDJJKJPLJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Star");
		NGJHFEDNLDB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RewardIcon");
		OFNLOJEPNMG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardIcon");
		LOGBFHNEBLP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Treasure");
		DDLIPIAEIGP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tutorial");
		MBODFKLICHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAudio");
	}

	public void MHEEICBDOEE()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(OHFHGEIBEFP.gameObject);
	}

	private void AFAJKNONLJO(OJKLJBHFLLF AODHMFGGAJN)
	{
		bool flag = Singleton<ANLAMDLLMCM>.Instance.IPBECCCBJOO(HLGOBEKGCCA);
		HNOIJIAPLAD hNOIJIAPLAD = HOMJKCMHFCE.AFEFBLCNOHI(DLMPLBKPLHF.AKLDKDNDKIP);
		if (AODHMFGGAJN != null)
		{
			for (int i = 0; i < AEHKDNBEEOF.Length; i++)
			{
				AEHKDNBEEOF[i].BGJCJKNJGBE((flag ? AODHMFGGAJN.MHNFEKEJHOA : AODHMFGGAJN.IFLDLMDLHID) > i);
				AEHKDNBEEOF[i].BODIFNDGEAL(i < hNOIJIAPLAD.IIHDGNAOLPM.Count);
			}
		}
		else
		{
			for (int j = 0; j < AEHKDNBEEOF.Length; j++)
			{
				AEHKDNBEEOF[j].BGJCJKNJGBE(JNFINIOCLBP: false);
				AEHKDNBEEOF[j].BODIFNDGEAL(j < hNOIJIAPLAD.IIHDGNAOLPM.Count);
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public KAGKHJCJOCC(Transform NMMILDIJDLE)
	{
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("story/Btn_BranchChapterListItem.prefab");
		MHCKECCEIAH.CDGBJPIFIIN(gameObject, NMMILDIJDLE.gameObject);
		CABFAEFNFJI(gameObject.transform);
		BIPHEMFGAFD();
		NGKBJFMIKIF.text = HLKODPCMKNO.IKGGLHFGFJJ();
		OHFHGEIBEFP = IIOABMACGMK;
		EOBHELMIIEL.keepAnimatorControllerStateOnDisable = true;
	}

	public int FPLIFNMAFGC(uint IPOPMAMCKGL)
	{
		if (PAPDPMADJAK != null && PAPDPMADJAK.Count > 0)
		{
			for (int i = 0; i < PAPDPMADJAK.Count; i++)
			{
				if (PAPDPMADJAK.get_Item(i) == IPOPMAMCKGL)
				{
					return i;
				}
			}
		}
		return -1;
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		DHKLBHIPFII.interactable = !AEGBDPPNNHC;
	}

	public void PCHJACLDKCP()
	{
		CHNFOHPBLIC();
		PAPDPMADJAK = Singleton<ANLAMDLLMCM>.Instance.PADNPPOPOLM(DLMPLBKPLHF.IHCHOJFOAAJ);
	}

	public void FKMOPLFDHKC(Action<GLMODAAAOHM, bool, bool> EKKHGACDHMG)
	{
		BIFACKGDONA = EKKHGACDHMG;
	}

	private void BIPHEMFGAFD()
	{
		AEHKDNBEEOF = new IEGNIJKNNPP[HLKODPCMKNO.OGJEJOEIJCB];
		for (int i = 0; i < HLKODPCMKNO.OGJEJOEIJCB; i++)
		{
			IEGNIJKNNPP iEGNIJKNNPP = new IEGNIJKNNPP(MHCKECCEIAH.LBDMPBPAJNK(IIOABMACGMK.Find("Root/GrpStar/Star_" + (i + 1))));
			AEHKDNBEEOF[i] = iEGNIJKNNPP;
		}
		MHCKECCEIAH.DCCGIKDBLPO(DHKLBHIPFII).onClick = LOIJMEEHCHN;
	}

	public void EDCPAHMMPKP(bool IGEOKNILOCF)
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

	public void FAIEKDFJKHM()
	{
		if (DLMPLBKPLHF != null)
		{
			CHNFOHPBLIC();
		}
	}

	public void PKBKGFGNFBL(uint JBNLGMDCFFI, CNIHEGJDDHA DMLAAAJAFLL)
	{
		HLGOBEKGCCA = JBNLGMDCFFI;
		DLMPLBKPLHF = DMLAAAJAFLL;
		if (DMLAAAJAFLL != null)
		{
			if (DLMPLBKPLHF.PAPJDGEPNMB == 3)
			{
				bool flag = Singleton<ANLAMDLLMCM>.Instance.KOJKIPNHJLC(HLGOBEKGCCA);
				if (!flag)
				{
					EOBHELMIIEL.SetBool("Locked", value: false);
				}
				IIOABMACGMK.gameObject.JMHGAPHAOEO(flag);
			}
			else
			{
				IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			PCHJACLDKCP();
			return;
		}
		JOFACNGGJHI = null;
		ABNHPANKMDI = null;
		LFGLKOPNHPI = null;
		if (!(EOBHELMIIEL == null))
		{
			EOBHELMIIEL.SetBool("Locked", value: false);
		}
		if (!IGEOKNILOCF && !(EOBHELMIIEL == null))
		{
			EOBHELMIIEL.enabled = true;
			EOBHELMIIEL.Play("T", 1, 1f);
		}
		IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
	}

	public void HHMMGKMILOG()
	{
		if (DLMPLBKPLHF != null)
		{
			bool jLDANEKNAAH = Singleton<ANLAMDLLMCM>.Instance.GMAAANMFEGG(DLMPLBKPLHF.AKLDKDNDKIP);
			MBODFKLICHK.KJKHOEOBEPE(jLDANEKNAAH);
		}
	}
}
