using System;
using System.Runtime.CompilerServices;
using UI.GFUIHelper;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ICGBLIANLLB
{
	[CompilerGenerated]
	private sealed class KLFGIEAECJE
	{
		public Action action;

		public KLFGIEAECJE()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void OJNOIAKLBJE()
		{
			action?.Invoke();
		}
	}

	private JNMCHPJEOPN ACCLHNGPNIK;

	private IPLKCKKPEBM DNLEJIFNGKH;

	private CCLIEPEBJPB EFFHJMDBPBN;

	private int FBOMHPBLHKI;

	private PACDLCIAFCK HGCCOLKLDEG;

	private Text HEKKHOILICA;

	private GFButton LBDDINODIFP;

	private RectTransform DKNCOCIEIEI;

	private Image LIPEHOILKHA;

	private Image CEOLLKLLGNE;

	private Image MDBJLJABBEO;

	private Image MFBICIPMDEN;

	private GFUIGroupList EOJOLKMHOBD;

	private RectTransform BDHDDMHEBCN;

	private Animator CGKJPMCLBGP;

	private TextImgColorList CELDOOBBKFM;

	private Image BKOIDJAIBMC;

	private RectTransform HCFLFMGKMPP;

	private RectTransform JKLEBCMANNL;

	private RectTransform MFJOEJEKIKN;

	private Transform BDPENFDOCPE;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		BDPENFDOCPE.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void BIAOPJMJOEO(Action EKKHGACDHMG)
	{
		KLFGIEAECJE CS_0024_003C_003E8__locals2 = new KLFGIEAECJE();
		CS_0024_003C_003E8__locals2.action = EKKHGACDHMG;
		LBDDINODIFP.LIBEDOBEFKF();
		LBDDINODIFP.onClick.AddListener(() =>
		{
			CS_0024_003C_003E8__locals2.action?.Invoke();
		});
	}

	public void EGIIBBHLJFA(bool HAGLNLAFGNA)
	{
		LBDDINODIFP.enabled = HAGLNLAFGNA;
		EOJOLKMHOBD.DMHJACHPEIC("OVLine", HAGLNLAFGNA);
	}

	public CCLIEPEBJPB KBJMGAJIPNB()
	{
		return EFFHJMDBPBN;
	}

	public ICGBLIANLLB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void FOJPKBGKIKO(PACDLCIAFCK JJMOIGJDDKD)
	{
		HGCCOLKLDEG = JJMOIGJDDKD;
		HEKKHOILICA.text = ACCLHNGPNIK.MOLMKCBPIAH.EFBNCCHMFCE;
		CEOLLKLLGNE.sprite = APCFNMEIDEM.FBMOGCADFJD(ACCLHNGPNIK.HJANMMINPGN, LEMLBJJJKHP: false);
		if (HGCCOLKLDEG == null)
		{
			CGKJPMCLBGP.SetBool("Equiped", value: false);
		}
		else
		{
			CGKJPMCLBGP.SetBool("Equiped", value: true);
		}
		MDBJLJABBEO.KJKHOEOBEPE(JLDANEKNAAH: false);
		MFBICIPMDEN.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void AAGFMMFHJIJ(uint EHIPLEEDKKK)
	{
		ACCLHNGPNIK = LKPKEOCIFAI.PDEIPPJCCJH.GetDataById(EHIPLEEDKKK);
	}

	public void PEFPIKNIMCM()
	{
		ACCLHNGPNIK = null;
		DNLEJIFNGKH = null;
		EFFHJMDBPBN = null;
		FBOMHPBLHKI = -1;
	}

	public void MHEEICBDOEE()
	{
	}

	public void CGMELDAPOIG()
	{
		if (EFFHJMDBPBN != null)
		{
			uint num = EFFHJMDBPBN.NDKENKKMGNK[FBOMHPBLHKI];
			bool flag = num != 0;
			MFJOEJEKIKN.gameObject.SetActive(flag);
			DNLEJIFNGKH = LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(num, ignoreEmpty: true);
			if (flag)
			{
				HEKKHOILICA.text = DNLEJIFNGKH.LOFOELMBDBM.EFBNCCHMFCE;
			}
			else
			{
				HEKKHOILICA.text = PGHELPOPBDP.KKIELGCOKND(EFFHJMDBPBN.NLCEOGLCJCH, FBOMHPBLHKI + 1);
			}
		}
	}

	public void DGGALJNAFIL(CCLIEPEBJPB GCJKPDLBMCJ, int MFKPKHGPOCK)
	{
		EFFHJMDBPBN = GCJKPDLBMCJ;
		FBOMHPBLHKI = MFKPKHGPOCK;
		LBDDINODIFP.enabled = true;
		JKLEBCMANNL.gameObject.SetActive(value: false);
		HCFLFMGKMPP.gameObject.SetActive(value: true);
		uint num = GCJKPDLBMCJ.NPJEHAPJPDG(MFKPKHGPOCK);
		ACCLHNGPNIK = LKPKEOCIFAI.PDEIPPJCCJH.GetDataById(num);
		CEOLLKLLGNE.sprite = APCFNMEIDEM.FBMOGCADFJD(ACCLHNGPNIK.HJANMMINPGN, LEMLBJJJKHP: false);
		uint num2 = GCJKPDLBMCJ.NDKENKKMGNK[MFKPKHGPOCK];
		bool flag = num2 != 0;
		MFJOEJEKIKN.gameObject.SetActive(flag);
		DNLEJIFNGKH = LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(num2, ignoreEmpty: true);
		if (flag)
		{
			HEKKHOILICA.text = DNLEJIFNGKH.LOFOELMBDBM.EFBNCCHMFCE;
		}
		else
		{
			HEKKHOILICA.text = PGHELPOPBDP.KKIELGCOKND(GCJKPDLBMCJ.NLCEOGLCJCH, MFKPKHGPOCK + 1);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		BDPENFDOCPE = IIHMKDNGOAA;
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HEKKHOILICA = component.GMBACJEEACH<Text>("mText_Name");
		LBDDINODIFP = component.GMBACJEEACH<GFButton>("mBtn_ChrPolarityItem");
		DKNCOCIEIEI = component.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		LIPEHOILKHA = component.GMBACJEEACH<Image>("mImg_Bg");
		CEOLLKLLGNE = component.GMBACJEEACH<Image>("mImg_PartsIcon");
		MDBJLJABBEO = component.GMBACJEEACH<Image>("mImg_Unlighted");
		MFBICIPMDEN = component.GMBACJEEACH<Image>("mTrans_Lighted");
		EOJOLKMHOBD = component.GMBACJEEACH<GFUIGroupList>("mGFUIGroupList_ChrPolarityItem");
		BDHDDMHEBCN = component.GMBACJEEACH<RectTransform>("mObj_ChrPolarityItem");
		CGKJPMCLBGP = component.GMBACJEEACH<Animator>("mAnimator_ChrPolarityItem");
		CELDOOBBKFM = component.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Icon");
		BKOIDJAIBMC = component.GMBACJEEACH<Image>("mImg_Icon");
		HCFLFMGKMPP = component.GMBACJEEACH<RectTransform>("mTrans_BtnFrame");
		JKLEBCMANNL = component.GMBACJEEACH<RectTransform>("mTrans_Polarity");
		MFJOEJEKIKN = component.GMBACJEEACH<RectTransform>("mTrans_Skin");
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		LBDDINODIFP.interactable = !AEGBDPPNNHC;
	}
}
