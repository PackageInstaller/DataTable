using System;
using System.Runtime.CompilerServices;
using GF2.Audio.Component;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KFLIAGEDAPH
{
	public enum DKDIPDDKKCJ
	{
		None = 0,
		Ice = 1,
		Hot = 2,
		Water = 101,
		Milk = 102,
		Coffee = 103,
		Tea = 104,
		Coconut = 105,
		Chocolate = 106,
		Ginger = 107,
		Rice = 108,
		Bluberry = 201,
		Orange = 202,
		Strberry = 203,
		Mint = 204,
		Lemon = 205,
		Berry = 206,
		Butterfly = 207,
		Pepper = 208,
		Cream = 301,
		Caramel = 302,
		Cotton = 303,
		Icecream = 304,
		Cheese = 305,
		Nuts = 306,
		Pudding = 307,
		Cake1 = 901,
		Cake2 = 902,
		Cake3 = 903
	}

	public class CPPPNCCHCKH
	{
		public DKDIPDDKKCJ PKBPNAFKLBE;

		public CPPPNCCHCKH ACKJCOFDDDO;

		public CPPPNCCHCKH OGIMJEELNCK;

		public bool EMANDELGDIL;

		public void MNFKBOIPJDD(CPPPNCCHCKH ACDNNEEIEIK)
		{
			OGIMJEELNCK = ACDNNEEIEIK;
			ACDNNEEIEIK.ACKJCOFDDDO = this;
		}

		public CPPPNCCHCKH(DKDIPDDKKCJ KGKPNEBOKHH)
		{
			PKBPNAFKLBE = KGKPNEBOKHH;
		}
	}

	[CompilerGenerated]
	private sealed class MNLIDAFEJAI
	{
		public Action clickFinish;

		public MNLIDAFEJAI()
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

		internal void BKCCEEPOPLL()
		{
			clickFinish?.Invoke();
		}
	}

	private float JLEMCJBJHPC = 0.3f;

	public CPPPNCCHCKH OGOOGHMEKOL;

	public int JNIPAPEOHNI;

	private bool HAENMFJIAKD;

	private bool GJFLLICLFFK;

	private bool PEGCJKDEGMO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton GJPKIPBFFGJ;

	private Animator EPJJGONKGCH;

	private RectTransform IKFMMKMENJF;

	private Image KGKLGBKFGCK;

	private Image EBBEDNAPNEP;

	private Image EKHNIAAGJPH;

	private Image INMLHGBPCED;

	private Image NLDODFNNCNP;

	private Image DNBEAJGCJLP;

	private Image NNCCJBPGELA;

	private Image EEENOEKBGBL;

	private Image OGGFEPMLOFA;

	private RectTransform DEDAGLMCLKE;

	private RectTransform JIDEJOHNBPH;

	private Image BBICMHMOLDI;

	private RectTransform FFPIKCANNJA;

	private Image DFCCJIHOJON;

	private RectTransform CDJGOMODJAB;

	private RectTransform KNGHAAHBILL;

	private RectTransform PPNIPPPCMKD;

	private RectTransform ILAFPDADPPH;

	private RectTransform HMFMPBAGDDF;

	private Image DODLFGBJMCD;

	private Image HGAIKMCLBKM;

	private RectTransform MPCCOLPFOFM;

	private Image APEEEPBCFIM;

	private RectTransform BACHHHEEHGO;

	private RectTransform ENJEFCCDDJH;

	private RectTransform KLBMDBHLBKA;

	private RectTransform MEOGHIEAJDM;

	private RectTransform JIHIAEGJHFH;

	private Image OPKPKNCFOEF;

	public float BJFKDDOMHPH => JLEMCJBJHPC;

	public bool PEEELGHGIJH
	{
		get
		{
			return HAENMFJIAKD;
		}
		set
		{
			HAENMFJIAKD = value;
		}
	}

	public bool HHLEPFPLBFC
	{
		get
		{
			return GJFLLICLFFK;
		}
		set
		{
			GJFLLICLFFK = value;
		}
	}

	public Animator JODIKCJCEIP => EPJJGONKGCH;

	public RectTransform OIHJAFAMGCI => FFPIKCANNJA;

	public bool FLLFKCOCOMG => PEGCJKDEGMO;

	public void HJHNNCMCBGH(bool DJKBBMOMJNC = false)
	{
		if (!DJKBBMOMJNC && JNIPAPEOHNI < 3)
		{
			HCACLDKOOCC();
			return;
		}
		JFKGNNBHFLA(CEDIIINDDMP: false);
		JODIKCJCEIP.SetTrigger("Finish");
		GHFBIPNAGJM(HAGLNLAFGNA: false);
	}

	private Color FMLJKAEHIMN(uint GOMKOMPJOHG)
	{
		return OGHFECDKBND.JPDCCPKBBJJ(LKPKEOCIFAI.PJFJFJJAGON.GetDataById(GOMKOMPJOHG).FMOLJFPHPLF);
	}

	private DKDIPDDKKCJ KPNKHEJMHIP(CPPPNCCHCKH NMHIDLMLBHE)
	{
		if (NMHIDLMLBHE == null || NMHIDLMLBHE.ACKJCOFDDDO == null)
		{
			return DKDIPDDKKCJ.None;
		}
		if (NMHIDLMLBHE.ACKJCOFDDDO.PKBPNAFKLBE != DKDIPDDKKCJ.Water && NMHIDLMLBHE.ACKJCOFDDDO.PKBPNAFKLBE != DKDIPDDKKCJ.Ice && NMHIDLMLBHE.ACKJCOFDDDO.PKBPNAFKLBE != DKDIPDDKKCJ.Hot)
		{
			return NMHIDLMLBHE.ACKJCOFDDDO.PKBPNAFKLBE;
		}
		return KPNKHEJMHIP(NMHIDLMLBHE.ACKJCOFDDDO);
	}

	private void BNGOBNIBFBI(DKDIPDDKKCJ KBDANJBLDEE)
	{
		LFKBMPGDHPL(KBDANJBLDEE);
		PEGCJKDEGMO = true;
		BBICMHMOLDI.KJKHOEOBEPE(KBDANJBLDEE == DKDIPDDKKCJ.Cream);
		KNGHAAHBILL.KJKHOEOBEPE(KBDANJBLDEE == DKDIPDDKKCJ.Caramel);
		PPNIPPPCMKD.KJKHOEOBEPE(KBDANJBLDEE == DKDIPDDKKCJ.Cotton);
		ILAFPDADPPH.KJKHOEOBEPE(KBDANJBLDEE == DKDIPDDKKCJ.Icecream);
		DODLFGBJMCD.KJKHOEOBEPE(KBDANJBLDEE == DKDIPDDKKCJ.Cheese);
		HGAIKMCLBKM.KJKHOEOBEPE(KBDANJBLDEE == DKDIPDDKKCJ.Nuts);
		OPKPKNCFOEF.KJKHOEOBEPE(KBDANJBLDEE == DKDIPDDKKCJ.Pudding);
	}

	public void PKPCMANKACH()
	{
		CPPPNCCHCKH cPPPNCCHCKH = new CPPPNCCHCKH(DKDIPDDKKCJ.Hot);
		JODIKCJCEIP.ResetTrigger("HotFadeIn");
		JODIKCJCEIP.ResetTrigger("HotFadeOut");
		JODIKCJCEIP.SetTrigger("HotFadeIn");
		OGOOGHMEKOL.MNFKBOIPJDD(cPPPNCCHCKH);
		OGOOGHMEKOL = cPPPNCCHCKH;
		FFPIKCANNJA.KJKHOEOBEPE(JLDANEKNAAH: false);
		GJFLLICLFFK = true;
	}

	public int OCIMBHLMHIA()
	{
		if (HAENMFJIAKD)
		{
			JODIKCJCEIP.ResetTrigger("IconFadeIn");
			JODIKCJCEIP.ResetTrigger("IconFadeOut");
			if (JNIPAPEOHNI == 0)
			{
				JODIKCJCEIP.SetTrigger("IconFadeOut");
			}
			FFPIKCANNJA.KJKHOEOBEPE(JLDANEKNAAH: false);
			HAENMFJIAKD = false;
			return 2;
		}
		if (GJFLLICLFFK)
		{
			return 3;
		}
		PKPCMANKACH();
		return 3;
	}

	public int BBJMMLFGDGI()
	{
		if (HAENMFJIAKD)
		{
			return 1;
		}
		if (GJFLLICLFFK)
		{
			JODIKCJCEIP.ResetTrigger("HotFadeIn");
			JODIKCJCEIP.ResetTrigger("HotFadeOut");
			JODIKCJCEIP.SetTrigger("HotFadeOut");
			GJFLLICLFFK = false;
			return 2;
		}
		MLGONMOAPGH();
		return 1;
	}

	private void HKAMINGMEIO(Color DEMILDDLMBN)
	{
		INMLHGBPCED.color = DEMILDDLMBN;
		NLDODFNNCNP.color = DEMILDDLMBN;
		DNBEAJGCJLP.color = DEMILDDLMBN;
	}

	public void EKPALGJNNIE()
	{
		GGMBBFPLMHH();
		JODIKCJCEIP.SetTrigger("FadeIn");
	}

	private void KAAIIHBHMJH(GameObject LLJMDMEOLKJ)
	{
		AudioComponent component = LLJMDMEOLKJ.GetComponent<AudioComponent>();
		if (component != null)
		{
			component.PADJHECFOCO();
		}
	}

	private void JMNLCNOIGDC(Color DEMILDDLMBN)
	{
		KGKLGBKFGCK.color = DEMILDDLMBN;
		EBBEDNAPNEP.color = DEMILDDLMBN;
		EKHNIAAGJPH.color = DEMILDDLMBN;
	}

	private void GHFBIPNAGJM(bool HAGLNLAFGNA)
	{
		GJPKIPBFFGJ.interactable = HAGLNLAFGNA;
	}

	private void DBPCEJDAFPF(CPPPNCCHCKH NMHIDLMLBHE, DKDIPDDKKCJ KGKPNEBOKHH, int JKGKBGCPPDN)
	{
		if (JKGKBGCPPDN < 2 || JKGKBGCPPDN > 3 || NMHIDLMLBHE.EMANDELGDIL)
		{
			return;
		}
		if (NMHIDLMLBHE.PKBPNAFKLBE == DKDIPDDKKCJ.Ice)
		{
			DBPCEJDAFPF(NMHIDLMLBHE.ACKJCOFDDDO, KGKPNEBOKHH, JKGKBGCPPDN);
		}
		else if (NMHIDLMLBHE.PKBPNAFKLBE == DKDIPDDKKCJ.Hot)
		{
			DBPCEJDAFPF(NMHIDLMLBHE.ACKJCOFDDDO, KGKPNEBOKHH, JKGKBGCPPDN);
		}
		else if (KGKPNEBOKHH != DKDIPDDKKCJ.Water && NMHIDLMLBHE.PKBPNAFKLBE == DKDIPDDKKCJ.Water)
		{
			NMHIDLMLBHE.EMANDELGDIL = true;
			NMHIDLMLBHE.PKBPNAFKLBE = KGKPNEBOKHH;
			switch (JKGKBGCPPDN)
			{
			case 2:
				JMNLCNOIGDC(FMLJKAEHIMN((uint)KGKPNEBOKHH));
				break;
			case 3:
				HKAMINGMEIO(FMLJKAEHIMN((uint)KGKPNEBOKHH));
				break;
			}
			DBPCEJDAFPF(NMHIDLMLBHE.ACKJCOFDDDO, KGKPNEBOKHH, JKGKBGCPPDN - 1);
		}
	}

	private void LFKBMPGDHPL(DKDIPDDKKCJ KBDANJBLDEE)
	{
		switch (KBDANJBLDEE)
		{
		case DKDIPDDKKCJ.Cream:
			if (BBICMHMOLDI.gameObject.activeSelf)
			{
				KAAIIHBHMJH(BBICMHMOLDI.gameObject);
			}
			break;
		case DKDIPDDKKCJ.Caramel:
			if (KNGHAAHBILL.gameObject.activeSelf)
			{
				KAAIIHBHMJH(KNGHAAHBILL.gameObject);
			}
			break;
		case DKDIPDDKKCJ.Cotton:
			if (PPNIPPPCMKD.gameObject.activeSelf)
			{
				KAAIIHBHMJH(PPNIPPPCMKD.gameObject);
			}
			break;
		case DKDIPDDKKCJ.Icecream:
			if (ILAFPDADPPH.gameObject.activeSelf)
			{
				KAAIIHBHMJH(ILAFPDADPPH.gameObject);
			}
			break;
		case DKDIPDDKKCJ.Cheese:
			if (DODLFGBJMCD.gameObject.activeSelf)
			{
				KAAIIHBHMJH(DODLFGBJMCD.gameObject);
			}
			break;
		case DKDIPDDKKCJ.Nuts:
			if (HGAIKMCLBKM.gameObject.activeSelf)
			{
				KAAIIHBHMJH(HGAIKMCLBKM.gameObject);
			}
			break;
		case DKDIPDDKKCJ.Pudding:
			if (OPKPKNCFOEF.gameObject.activeSelf)
			{
				KAAIIHBHMJH(OPKPKNCFOEF.gameObject);
			}
			break;
		}
	}

	public void NEKOBFKCFPP(DKDIPDDKKCJ KGKPNEBOKHH)
	{
		if (JNIPAPEOHNI >= 3)
		{
			return;
		}
		CPPPNCCHCKH cPPPNCCHCKH = new CPPPNCCHCKH(KGKPNEBOKHH);
		OGOOGHMEKOL.MNFKBOIPJDD(cPPPNCCHCKH);
		OGOOGHMEKOL = cPPPNCCHCKH;
		JNIPAPEOHNI++;
		DKDIPDDKKCJ dKDIPDDKKCJ = KPNKHEJMHIP(OGOOGHMEKOL);
		if (KGKPNEBOKHH == DKDIPDDKKCJ.Water && dKDIPDDKKCJ != DKDIPDDKKCJ.None)
		{
			KGKPNEBOKHH = dKDIPDDKKCJ;
			OGOOGHMEKOL.PKBPNAFKLBE = KGKPNEBOKHH;
			OGOOGHMEKOL.EMANDELGDIL = true;
		}
		switch (JNIPAPEOHNI)
		{
		case 1:
			if (HAENMFJIAKD)
			{
				JODIKCJCEIP.ResetTrigger("IconFadeIn");
				JODIKCJCEIP.ResetTrigger("IconFadeOut");
				JODIKCJCEIP.SetTrigger("IconFadeOut");
			}
			JMNLCNOIGDC(FMLJKAEHIMN((uint)KGKPNEBOKHH));
			break;
		case 2:
			HKAMINGMEIO(FMLJKAEHIMN((uint)KGKPNEBOKHH));
			break;
		case 3:
			POGJAMPNLNE(FMLJKAEHIMN((uint)KGKPNEBOKHH));
			break;
		}
		DBPCEJDAFPF(OGOOGHMEKOL.ACKJCOFDDDO, KGKPNEBOKHH, JNIPAPEOHNI);
		PBFGIGBFFEL(KGKPNEBOKHH);
		JODIKCJCEIP.SetInteger("Make", JNIPAPEOHNI);
	}

	private void KFKHFGKGNPC()
	{
		JODIKCJCEIP.ResetTrigger("FadeIn");
		JODIKCJCEIP.ResetTrigger("Fail");
		JODIKCJCEIP.ResetTrigger("Finish");
		JODIKCJCEIP.ResetTrigger("IconFadeIn");
		JODIKCJCEIP.ResetTrigger("IconFadeOut");
		JODIKCJCEIP.SetTrigger("IconFadeOut");
		JODIKCJCEIP.ResetTrigger("Shake");
		JODIKCJCEIP.ResetTrigger("HotFadeIn");
		JODIKCJCEIP.ResetTrigger("HotFadeOut");
		JODIKCJCEIP.SetTrigger("HotFadeOut");
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	private void PBFGIGBFFEL(DKDIPDDKKCJ KGKPNEBOKHH)
	{
		if (!DEDAGLMCLKE.gameObject.activeSelf)
		{
			DEDAGLMCLKE.KJKHOEOBEPE(KGKPNEBOKHH == DKDIPDDKKCJ.Orange);
		}
		if (!JIDEJOHNBPH.gameObject.activeSelf)
		{
			JIDEJOHNBPH.KJKHOEOBEPE(KGKPNEBOKHH == DKDIPDDKKCJ.Strberry);
		}
		if (!MPCCOLPFOFM.gameObject.activeSelf)
		{
			MPCCOLPFOFM.KJKHOEOBEPE(KGKPNEBOKHH == DKDIPDDKKCJ.Mint);
		}
		if (!APEEEPBCFIM.gameObject.activeSelf)
		{
			APEEEPBCFIM.KJKHOEOBEPE(KGKPNEBOKHH == DKDIPDDKKCJ.Bluberry);
		}
		if (!ENJEFCCDDJH.gameObject.activeSelf)
		{
			ENJEFCCDDJH.KJKHOEOBEPE(KGKPNEBOKHH == DKDIPDDKKCJ.Pepper);
		}
		if (!KLBMDBHLBKA.gameObject.activeSelf)
		{
			KLBMDBHLBKA.KJKHOEOBEPE(KGKPNEBOKHH == DKDIPDDKKCJ.Lemon);
		}
		if (!MEOGHIEAJDM.gameObject.activeSelf)
		{
			MEOGHIEAJDM.KJKHOEOBEPE(KGKPNEBOKHH == DKDIPDDKKCJ.Butterfly);
		}
		if (!JIHIAEGJHFH.gameObject.activeSelf)
		{
			JIHIAEGJHFH.KJKHOEOBEPE(KGKPNEBOKHH == DKDIPDDKKCJ.Berry);
		}
		HMFMPBAGDDF.KJKHOEOBEPE(DEDAGLMCLKE.gameObject.activeSelf || JIDEJOHNBPH.gameObject.activeSelf || MPCCOLPFOFM.gameObject.activeSelf || APEEEPBCFIM.gameObject.activeSelf || ENJEFCCDDJH.gameObject.activeSelf || KLBMDBHLBKA.gameObject.activeSelf || MEOGHIEAJDM.gameObject.activeSelf || JIHIAEGJHFH.gameObject.activeSelf);
	}

	private void POGJAMPNLNE(Color DEMILDDLMBN)
	{
		NNCCJBPGELA.color = DEMILDDLMBN;
		EEENOEKBGBL.color = DEMILDDLMBN;
		OGGFEPMLOFA.color = DEMILDDLMBN;
		DFCCJIHOJON.color = DEMILDDLMBN;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GJPKIPBFFGJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Action");
		EPJJGONKGCH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_KittyCafeCupItem");
		IKFMMKMENJF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgFood");
		KGKLGBKFGCK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Liquid1");
		EBBEDNAPNEP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LiquidBottom1");
		EKHNIAAGJPH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LiquidTop1");
		INMLHGBPCED = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Liquid2");
		NLDODFNNCNP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LiquidBottom2");
		DNBEAJGCJLP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LiquidTop2");
		NNCCJBPGELA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Liquid3");
		EEENOEKBGBL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LiquidBottom3");
		OGGFEPMLOFA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LiquidTop3");
		DEDAGLMCLKE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgOrange");
		JIDEJOHNBPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgStrawberry");
		BBICMHMOLDI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Cream");
		FFPIKCANNJA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgIceTop");
		DFCCJIHOJON = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_liudong");
		CDJGOMODJAB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tip");
		KNGHAAHBILL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgCaramel");
		PPNIPPPCMKD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgCotton");
		ILAFPDADPPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgIcecream");
		HMFMPBAGDDF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Food");
		DODLFGBJMCD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgCheese ");
		HGAIKMCLBKM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNuts");
		MPCCOLPFOFM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgMint");
		APEEEPBCFIM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBluberry");
		BACHHHEEHGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHot");
		ENJEFCCDDJH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgPepper");
		KLBMDBHLBKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLemon");
		MEOGHIEAJDM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgButterfly");
		JIHIAEGJHFH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBerry");
		OPKPKNCFOEF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgPudding");
	}

	public void JJBDLICIGLL()
	{
		JFKGNNBHFLA(CEDIIINDDMP: false);
		JODIKCJCEIP.SetTrigger("Finish");
		GHFBIPNAGJM(HAGLNLAFGNA: false);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MLGONMOAPGH()
	{
		CPPPNCCHCKH cPPPNCCHCKH = new CPPPNCCHCKH(DKDIPDDKKCJ.Ice);
		JODIKCJCEIP.ResetTrigger("IconFadeIn");
		JODIKCJCEIP.ResetTrigger("IconFadeOut");
		if (JNIPAPEOHNI == 0)
		{
			JODIKCJCEIP.SetTrigger("IconFadeIn");
		}
		OGOOGHMEKOL.MNFKBOIPJDD(cPPPNCCHCKH);
		OGOOGHMEKOL = cPPPNCCHCKH;
		FFPIKCANNJA.KJKHOEOBEPE(JLDANEKNAAH: true);
		HAENMFJIAKD = true;
	}

	public void LOGPPKGGLKH(DKDIPDDKKCJ KGKPNEBOKHH)
	{
		if (JNIPAPEOHNI >= 3 && OGOOGHMEKOL.PKBPNAFKLBE != KGKPNEBOKHH)
		{
			CPPPNCCHCKH cPPPNCCHCKH = new CPPPNCCHCKH(KGKPNEBOKHH);
			OGOOGHMEKOL.MNFKBOIPJDD(cPPPNCCHCKH);
			OGOOGHMEKOL = cPPPNCCHCKH;
			JNIPAPEOHNI++;
			BNGOBNIBFBI(KGKPNEBOKHH);
			JODIKCJCEIP.SetInteger("Make", JNIPAPEOHNI);
		}
	}

	public void JHMKOHKHPFB()
	{
		OGOOGHMEKOL.ACKJCOFDDDO = null;
		JODIKCJCEIP.SetTrigger("Fail");
		GHFBIPNAGJM(HAGLNLAFGNA: false);
	}

	public void GGMBBFPLMHH()
	{
		KFKHFGKGNPC();
		JODIKCJCEIP.SetInteger("Make", 0);
		DEDAGLMCLKE.KJKHOEOBEPE(JLDANEKNAAH: false);
		JIDEJOHNBPH.KJKHOEOBEPE(JLDANEKNAAH: false);
		MPCCOLPFOFM.KJKHOEOBEPE(JLDANEKNAAH: false);
		APEEEPBCFIM.KJKHOEOBEPE(JLDANEKNAAH: false);
		ENJEFCCDDJH.KJKHOEOBEPE(JLDANEKNAAH: false);
		KLBMDBHLBKA.KJKHOEOBEPE(JLDANEKNAAH: false);
		MEOGHIEAJDM.KJKHOEOBEPE(JLDANEKNAAH: false);
		JIHIAEGJHFH.KJKHOEOBEPE(JLDANEKNAAH: false);
		BBICMHMOLDI.KJKHOEOBEPE(JLDANEKNAAH: false);
		FFPIKCANNJA.KJKHOEOBEPE(JLDANEKNAAH: false);
		OGOOGHMEKOL = new CPPPNCCHCKH(DKDIPDDKKCJ.None);
		JNIPAPEOHNI = 0;
		GHFBIPNAGJM(HAGLNLAFGNA: true);
		HAENMFJIAKD = false;
		GJFLLICLFFK = false;
		PEGCJKDEGMO = false;
		JFKGNNBHFLA(CEDIIINDDMP: false);
	}

	public KFLIAGEDAPH(Transform IIHMKDNGOAA, Action PGEDDBEBBAO)
	{
		MNLIDAFEJAI CS_0024_003C_003E8__locals2 = new MNLIDAFEJAI();
		CS_0024_003C_003E8__locals2.clickFinish = PGEDDBEBBAO;
		base._002Ector();
		CABFAEFNFJI(IIHMKDNGOAA);
		GJPKIPBFFGJ.ABKMCKCGHPF(() =>
		{
			CS_0024_003C_003E8__locals2.clickFinish?.Invoke();
		});
		GGMBBFPLMHH();
	}

	public void HCACLDKOOCC()
	{
		JODIKCJCEIP.ResetTrigger("Shake");
		JODIKCJCEIP.SetTrigger("Shake");
	}

	public void JFKGNNBHFLA(bool CEDIIINDDMP)
	{
		CDJGOMODJAB.KJKHOEOBEPE(CEDIIINDDMP);
	}
}
