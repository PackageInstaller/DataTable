using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UI.GFUIHelper;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KCDMAMEOMKH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class NBLICLCCCJK
	{
		public ulong EICKOKPLAJM;

		public BELKMBONICL EDAIHHBPMAL;

		public IBNLLLOGGOM KNJHLACGNEB;

		public bool PIDNNPAJLMD;

		public bool MGJCCLKOJLI;

		public bool PCFOFONMFKO = true;

		public bool EKHKGNPAPCN;
	}

	public enum BELKMBONICL
	{
		Repository = 0,
		Barrack = 1,
		GachaPreview = 5
	}

	public enum NKGJNDBPCJO
	{
		None = int.MaxValue,
		Weapon = 0,
		WeaponPart = 1,
		WeaponSkin = 2
	}

	[CompilerGenerated]
	private sealed class HBHHDIIMNAG
	{
		public int index;

		public CIBOBNJGBJM tabItem;

		public KCDMAMEOMKH _003C_003E4__this;

		internal void JGLINFCMBLM()
		{
			_003C_003E4__this.BIOACNIEHNH((NKGJNDBPCJO)(index - 1));
			Singleton<MessageSystemEx>.Instance.SendMessage(301083u, LODPNJFOIBN.UIChrWeaponPanelV4, tabItem.BNMGLCDJFAD());
		}

		public HBHHDIIMNAG()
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
	}

	[CompilerGenerated]
	private sealed class EOKFFDEMMJG
	{
		public KCDMAMEOMKH _003C_003E4__this;

		public NKGJNDBPCJO contentType;

		public EOKFFDEMMJG()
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

		internal void PFOGDLIGEEN()
		{
			_003C_003E4__this.LOGBAKNKMNM(_003C_003E4__this.GIEGOAAIPBO, DOPNDNCHIAB: false);
			_003C_003E4__this.GIEGOAAIPBO = contentType;
			_003C_003E4__this.LOGBAKNKMNM(_003C_003E4__this.GIEGOAAIPBO, DOPNDNCHIAB: true);
			_003C_003E4__this.GNLMPLONGEA(HAGLNLAFGNA: false);
		}
	}

	[CompilerGenerated]
	private sealed class JMOFDFMEBPC
	{
		public KCDMAMEOMKH _003C_003E4__this;

		public bool isOn;

		internal void OELHJHAIJGJ(int ret)
		{
			if (ret == -1000001)
			{
				_003C_003E4__this.GCJKPDLBMCJ = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(_003C_003E4__this.GCJKPDLBMCJ.IHCHOJFOAAJ);
				if (isOn)
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(220007));
				}
				else
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(220008));
				}
				_003C_003E4__this.MHLLFPIHDHF();
			}
		}

		public JMOFDFMEBPC()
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
	}

	internal EOICOPLMKAL HFFBNOLPGEK;

	private CCLIEPEBJPB GCJKPDLBMCJ;

	private Transform ENLHMKDOGFD;

	internal bool PIDNNPAJLMD;

	private List<CIBOBNJGBJM> HBGEGDEBLMF = new List<CIBOBNJGBJM>();

	private Image DAJLMFKMLJK;

	private Animator LDJDINKFDBL;

	private GKBPAFKGDHI PNLCKKLILMJ;

	internal bool FHBNAJACMLP;

	private bool OMIHKDFHLGH;

	private bool MGJCCLKOJLI = true;

	internal IBNLLLOGGOM KNJHLACGNEB;

	internal BELKMBONICL EDAIHHBPMAL;

	private List<KKHHKPCKKKO> ENNLKKNAMON = new List<KKHHKPCKKKO>();

	private KKHHKPCKKKO PEPPCLHCOKF;

	private NKGJNDBPCJO GIEGOAAIPBO = NKGJNDBPCJO.None;

	private static NKGJNDBPCJO IFMNBCFNAOB = NKGJNDBPCJO.None;

	private static ulong INFIEBHHLKL = 0uL;

	private Dictionary<int, int> LJOFGMNKIMP = new Dictionary<int, int>
	{
		{ 1, 220055 },
		{ 2, 220056 }
	};

	private NBLICLCCCJK PMPAIBDPJIO;

	private static readonly int JFDGPGHLCKL = Animator.StringToHash("FadeOut");

	private static readonly int EKPALGJNNIE = Animator.StringToHash("FadeIn");

	private static readonly int KLCGMMOJFGE = Animator.StringToHash("Visual");

	private static readonly int FAAEIHDAFEN = Animator.StringToHash("WeaponList_FadeOut");

	private static readonly int AOEPCHOKLDP = Animator.StringToHash("WeaponList_FadeIn");

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform DGNLMNNEDDP;

	private RectTransform ADOPCLIPKNA;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Button CNIINIAEBBJ;

	private ScrollListChild PGDGAFBNIPD;

	private CanvasGroup PAFEGIPLCBN;

	private RectTransform FKNLEMMBBID;

	internal Animator KNLOEPNJDIK;

	private CanvasGroup AIDHPPNDHJN;

	internal Animator NIKIOBLDAHG;

	private CanvasGroup JPIOJJDEKPC;

	private GFUIGroupList KENPAFGDKJK;

	private Text ALECGJNLLNK;

	private RectTransform FPKBBHPOEKB;

	private RectTransform ENLPNNPLEDJ;

	private RectTransform DGFCKADBGDL;

	private RectTransform JKOHDPMFACP;

	private RectTransform NIJKCOOEHPG;

	private Text DCLHIBHKHKB;

	private Image JOHIBGPDAMP;

	private GFToggle FAMPNCHFEBC;

	private RectTransform HNGPCDBALEO;

	private RectTransform HMFCJOEIOIM;

	private RectTransform BCEBKKHGGBI;

	private GFButton HEJGHLDLOGI;

	internal RectTransform JNHEGMLCEEO;

	internal Image PFLMIFILLCD;

	internal Image JMIFMGJCBAB;

	private RectTransform BPAGCIHBBMJ;

	private RectTransform CFCEFBJPPAE;

	private RectTransform EGAKNCMKJKC;

	private HIDInputBindPage GLDMABMFNIJ;

	private BarrackCameraManager JPLAOKPLEJF
	{
		get
		{
			_ = PMPAIBDPJIO.EKHKGNPAPCN;
			return BarrackHelper.JPLAOKPLEJF;
		}
	}

	private KPAPOJAFCEN JNODPEICECO
	{
		get
		{
			if (!PMPAIBDPJIO.EKHKGNPAPCN)
			{
				return BarrackHelper.JNODPEICECO;
			}
			return null;
		}
	}

	private void FPGAOOJCGCC()
	{
		if (HBGEGDEBLMF == null || HBGEGDEBLMF.Count == 0)
		{
			return;
		}
		foreach (CIBOBNJGBJM item in HBGEGDEBLMF)
		{
			item.ABDJHMBFMBN(NMBFAHLNFFF: true);
			item.MKODDEKHALE();
			if (item.DDMOBNCIEBJ == PIMBOIHDNAI.GundetailWeaponpart)
			{
				item.ABDJHMBFMBN(GCJKPDLBMCJ.DIAIBMNDGEB);
			}
			else if (item.DDMOBNCIEBJ == PIMBOIHDNAI.WeaponSkin)
			{
				item.ABDJHMBFMBN(CCLIEPEBJPB.KGAPDNJNAKC);
			}
			if (item.DDMOBNCIEBJ == PIMBOIHDNAI.GundetailWeapon)
			{
				item.KOABEMLGAEJ(HAGLNLAFGNA: true);
			}
		}
	}

	private void NKMKAMAAGBN()
	{
		if (HBGEGDEBLMF.Count <= 0)
		{
			_ = PGDGAFBNIPD.transform;
			PGDGAFBNIPD.GCOIBHGFMOC();
			HBGEGDEBLMF.Clear();
			EPJAMCPAGBE(1, PIMBOIHDNAI.GundetailWeapon, LJOFGMNKIMP.get_Item(1), 41u);
			EPJAMCPAGBE(2, PIMBOIHDNAI.GundetailWeaponpart, LJOFGMNKIMP.get_Item(2), 42u);
		}
	}

	internal void AIFJJKOPINP(bool EALCPMALNGP = false)
	{
		bool dNAJHFILKBI = EDAIHHBPMAL == BELKMBONICL.GachaPreview;
		CCLIEPEBJPB cCLIEPEBJPB = ((GCJKPDLBMCJ.LNFLJEKNLOI == null) ? new CCLIEPEBJPB(GCJKPDLBMCJ.HGMCBKNLAEM) : new CCLIEPEBJPB(GCJKPDLBMCJ.LNFLJEKNLOI));
		if (GIEGOAAIPBO == NKGJNDBPCJO.WeaponPart)
		{
			cCLIEPEBJPB.NCMMGGJODLD(HOLJOACHMPG: false);
		}
		Singleton<KELJMBAIJAC>.Instance.KBPEOFBDIHK(cCLIEPEBJPB, EALCPMALNGP, dNAJHFILKBI, MGJCCLKOJLI);
		Singleton<KELJMBAIJAC>.Instance.NLIDFNEFLLB(DOPNDNCHIAB: true);
		if (PMPAIBDPJIO.PCFOFONMFKO)
		{
			Singleton<KELJMBAIJAC>.Instance.CBMCAILKABF();
		}
		else
		{
			Singleton<KELJMBAIJAC>.Instance.JFLLFOBKDNC();
		}
	}

	protected override void BLCJCOKPOPD()
	{
		base.BLCJCOKPOPD();
		IFMNBCFNAOB = GIEGOAAIPBO;
		INFIEBHHLKL = GCJKPDLBMCJ.IHCHOJFOAAJ;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DGNLMNNEDDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Overview");
		ADOPCLIPKNA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponParts");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		CNIINIAEBBJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Description");
		PGDGAFBNIPD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TopRightBtn");
		PAFEGIPLCBN = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Root");
		FKNLEMMBBID = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Top");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		AIDHPPNDHJN = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Top");
		NIKIOBLDAHG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_WeaponInfo");
		JPIOJJDEKPC = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_WeaponInfo");
		KENPAFGDKJK = EBPOFLJGDIC.GMBACJEEACH<GFUIGroupList>("mGFUIGroupList_ChrWeaponPanelV4");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FPKBBHPOEKB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TouchPad");
		ENLPNNPLEDJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PartsVolume");
		DGFCKADBGDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_Arrow");
		JKOHDPMFACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Arrow");
		NIJKCOOEHPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Equiped");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JOHIBGPDAMP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ChrHead");
		FAMPNCHFEBC = EBPOFLJGDIC.GMBACJEEACH<GFToggle>("mToggle_Locked");
		HNGPCDBALEO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LockState");
		HMFCJOEIOIM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Mask");
		BCEBKKHGGBI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Polarity");
		HEJGHLDLOGI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrChange");
		JNHEGMLCEEO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ExpBar");
		PFLMIFILLCD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBarAfter");
		JMIFMGJCBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBarBefore");
		BPAGCIHBBMJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponSkin");
		CFCEFBJPPAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Exclusive");
		EGAKNCMKJKC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PSRoot");
		GLDMABMFNIJ = EBPOFLJGDIC.GMBACJEEACH<HIDInputBindPage>("mBindPage_root");
	}

	private void HJAANLFOKAJ(bool HAGLNLAFGNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEE*/;
	}

	internal void HGPHAOJIIHC()
	{
		EPAFJOANMOK();
		JPLAOKPLEJF.CPOEAPPAFAB();
		GCJKPDLBMCJ.NPNGOPHPGGO();
		DAJLMFKMLJK.sprite = Singleton<JIHMNDGPNMF>.Instance.CMOFDBMNOHJ("Img_Weapon_Bg");
		LDJDINKFDBL = DAJLMFKMLJK.gameObject.GetComponent<Animator>();
		PJOKPBJCEIJ.FIIGFMKMLMK(BBBNMHJHDJO.Weapon, HPMKKJHLDFO: false);
		Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF.JMALAHJDJCK(DOPNDNCHIAB: true);
		AIFJJKOPINP();
		if (EDAIHHBPMAL != BELKMBONICL.GachaPreview)
		{
			MAIFJPCNBGP();
		}
		PNLCKKLILMJ.FPNPPHIPMGF(ECACABAAFDJ: true);
		FAMPNCHFEBC.NPHPGCCJMMO(EDAIHHBPMAL != BELKMBONICL.GachaPreview);
		HNGPCDBALEO.KJKHOEOBEPE(EDAIHHBPMAL != BELKMBONICL.GachaPreview);
		MHLLFPIHDHF();
		NIJKCOOEHPG.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (GCJKPDLBMCJ != null && GCJKPDLBMCJ.LNFLJEKNLOI != null && GCJKPDLBMCJ.KOPEKKOAHAD != 0L)
		{
			NIJKCOOEHPG.KJKHOEOBEPE(JLDANEKNAAH: true);
			long id = GCJKPDLBMCJ.KOPEKKOAHAD;
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(id);
			DCLHIBHKHKB.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
			JOHIBGPDAMP.sprite = APCFNMEIDEM.OKMCHAGLNJF("Avatar", dataById.IHCHOJFOAAJ);
		}
	}

	internal void MAIFJPCNBGP()
	{
		if (GCJKPDLBMCJ != null && HBGEGDEBLMF != null && HBGEGDEBLMF.Count >= 2 && ENNLKKNAMON != null && ENNLKKNAMON.Count >= 2)
		{
			int num = 0;
			ENNLKKNAMON.get_Item(0).MAIFJPCNBGP();
			num = GCJKPDLBMCJ.NLDIHLEBACJ();
			num += ENNLKKNAMON.get_Item(0).JIHMFFKGFAF;
			HBGEGDEBLMF.get_Item(0).MKOJKNBKGLE(num > 0);
			num = GCJKPDLBMCJ.ELOHFPJBFPL();
			HBGEGDEBLMF.get_Item(1).MKOJKNBKGLE(num > 0);
		}
	}

	private void POCAFNCGCLH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		bool hAGLNLAFGNA = (bool)DKMPBDOFJNA.PGLIFEADPLM;
		IEKJLCKDBMH(hAGLNLAFGNA);
	}

	private void GGBBCPFEIKD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		bool flag = (bool)DKMPBDOFJNA.PGLIFEADPLM;
		GNLMPLONGEA(flag);
		DLODMMBEMDK(!flag);
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		HGPHAOJIIHC();
		Singleton<KELJMBAIJAC>.Instance.MKHFMGPDJBH(null, GCJKPDLBMCJ.HGMCBKNLAEM);
		OEEGIHNKBGK(HAGLNLAFGNA: false);
		if (GIEGOAAIPBO != NKGJNDBPCJO.None && ENNLKKNAMON != null && ENNLKKNAMON.Count > 0 && ENNLKKNAMON.get_Item((int)GIEGOAAIPBO) != null)
		{
			ENNLKKNAMON.get_Item((int)GIEGOAAIPBO).CADMIGPKNIM();
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void LOGBAKNKMNM(NKGJNDBPCJO BAHMLNBGDEE, bool DOPNDNCHIAB)
	{
		KENPAFGDKJK.DMHJACHPEIC("partsclose", BAHMLNBGDEE != NKGJNDBPCJO.WeaponPart);
		ENNLKKNAMON.get_Item((int)BAHMLNBGDEE).FJCKNDEFDKB(DOPNDNCHIAB);
		AKNLCFNFIKP();
		if (DOPNDNCHIAB)
		{
			ENNLKKNAMON.get_Item((int)BAHMLNBGDEE).HEIOIBOCHLK();
			ENNLKKNAMON.get_Item((int)BAHMLNBGDEE).HOODHEPCCMM.gameObject.SetActive(value: true);
		}
		else
		{
			ENNLKKNAMON.get_Item((int)BAHMLNBGDEE).IAADGMJOODK();
			ENNLKKNAMON.get_Item((int)BAHMLNBGDEE).HOODHEPCCMM.gameObject.SetActive(value: false);
		}
		IIHCAGNHGKF();
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}

	private void BIOACNIEHNH(NKGJNDBPCJO BAHMLNBGDEE)
	{
		EOKFFDEMMJG CS_0024_003C_003E8__locals15 = new EOKFFDEMMJG();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		CS_0024_003C_003E8__locals15.contentType = BAHMLNBGDEE;
		if (CS_0024_003C_003E8__locals15.contentType == NKGJNDBPCJO.None)
		{
			return;
		}
		BODNOMAIKPC(CS_0024_003C_003E8__locals15.contentType);
		if (GIEGOAAIPBO == NKGJNDBPCJO.None)
		{
			GIEGOAAIPBO = CS_0024_003C_003E8__locals15.contentType;
			LOGBAKNKMNM(GIEGOAAIPBO, DOPNDNCHIAB: true);
			BLJFJJDBHPC(CS_0024_003C_003E8__locals15.contentType, DOPNDNCHIAB: true);
			if (HBGEGDEBLMF != null && HBGEGDEBLMF.Count > (int)GIEGOAAIPBO)
			{
				HBGEGDEBLMF.get_Item((int)GIEGOAAIPBO).APHONHMEMJG(GFDABLKFBKG: true);
			}
		}
		else if (GIEGOAAIPBO != CS_0024_003C_003E8__locals15.contentType)
		{
			GNLMPLONGEA(HAGLNLAFGNA: true);
			ENNLKKNAMON.get_Item((int)GIEGOAAIPBO).CBNHIAGIGNK();
			BLJFJJDBHPC(GIEGOAAIPBO, DOPNDNCHIAB: false);
			BLJFJJDBHPC(CS_0024_003C_003E8__locals15.contentType, DOPNDNCHIAB: true);
			MMJCJHGDHGJ.OGPIICAKBGP(ENNLKKNAMON.get_Item((int)GIEGOAAIPBO).HOODHEPCCMM.transform, () =>
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.LOGBAKNKMNM(CS_0024_003C_003E8__locals15._003C_003E4__this.GIEGOAAIPBO, DOPNDNCHIAB: false);
				CS_0024_003C_003E8__locals15._003C_003E4__this.GIEGOAAIPBO = CS_0024_003C_003E8__locals15.contentType;
				CS_0024_003C_003E8__locals15._003C_003E4__this.LOGBAKNKMNM(CS_0024_003C_003E8__locals15._003C_003E4__this.GIEGOAAIPBO, DOPNDNCHIAB: true);
				CS_0024_003C_003E8__locals15._003C_003E4__this.GNLMPLONGEA(HAGLNLAFGNA: false);
			});
		}
	}

	private void HKPHEAFJOEA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		bool hAGLNLAFGNA = (bool)DKMPBDOFJNA.PGLIFEADPLM;
		HKPHEAFJOEA(hAGLNLAFGNA);
	}

	private void CLGBFIFMNIM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		if (num == 0 || (GCJKPDLBMCJ != null && GCJKPDLBMCJ.IHCHOJFOAAJ == num))
		{
			return;
		}
		GCJKPDLBMCJ = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(num);
		if (ENNLKKNAMON != null && GCJKPDLBMCJ != null && ENNLKKNAMON.Count > 0)
		{
			for (int i = 0; i < ENNLKKNAMON.Count; i++)
			{
				ENNLKKNAMON.get_Item(i).CLGBFIFMNIM(GCJKPDLBMCJ, GIEGOAAIPBO == (NKGJNDBPCJO)i);
			}
		}
		HGPHAOJIIHC();
	}

	private void ONFDKPKNMEL(bool JLDANEKNAAH)
	{
		//IL_0008: Invalid comparison between Unknown and F4
		if ((nuint)4u == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_000a: Stack underflow*/ == (float)/*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void FGJBANIBOHB()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(29005u, CLGBFIFMNIM);
		Singleton<MessageSystemEx>.Instance.AddListener(29010u, MMCJBMMFKIF);
		Singleton<MessageSystemEx>.Instance.AddListener(29011u, FJMJCCFPOGI);
		Singleton<MessageSystemEx>.Instance.AddListener(29012u, KJIEGOHHDNN);
		Singleton<MessageSystemEx>.Instance.AddListener(29013u, GGBBCPFEIKD);
		Singleton<MessageSystemEx>.Instance.AddListener(29014u, POCAFNCGCLH);
		Singleton<MessageSystemEx>.Instance.AddListener(29015u, HHEMCNNHOOP);
		Singleton<MessageSystemEx>.Instance.AddListener(29016u, ECLMJDJHMPD);
		Singleton<MessageSystemEx>.Instance.AddListener(29017u, OGOLEJANHKI);
		Singleton<MessageSystemEx>.Instance.AddListener(29018u, LCHFFIHBICE);
		Singleton<MessageSystemEx>.Instance.AddListener(29020u, HKPHEAFJOEA);
		Singleton<MessageSystemEx>.Instance.AddListener(29026u, PLPMHJKECPH);
		Singleton<MessageSystemEx>.Instance.AddListener(29027u, MDOPHLFOLJI);
		foreach (KKHHKPCKKKO item in ENNLKKNAMON)
		{
			item.BKLNOBHICGJ();
		}
	}

	[CompilerGenerated]
	private void AEAAIFEFBOM()
	{
		OMIHKDFHLGH = false;
		HHEMCNNHOOP(HAGLNLAFGNA: true);
		HJAANLFOKAJ(HAGLNLAFGNA: true);
	}

	[CompilerGenerated]
	private void LGJLPMGNMEG()
	{
		MGOPHNFALDN(GNNMPHMIFFF: false);
	}

	private void JPNOPOCODEK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(29005u, CLGBFIFMNIM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(29010u, MMCJBMMFKIF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(29011u, FJMJCCFPOGI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(29012u, KJIEGOHHDNN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(29013u, GGBBCPFEIKD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(29014u, POCAFNCGCLH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(29015u, HHEMCNNHOOP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(29016u, ECLMJDJHMPD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(29017u, OGOLEJANHKI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(29018u, LCHFFIHBICE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(29020u, HKPHEAFJOEA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(29026u, PLPMHJKECPH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(29027u, MDOPHLFOLJI);
		foreach (KKHHKPCKKKO item in ENNLKKNAMON)
		{
			item.MODICEEOPPK();
		}
	}

	public void ECLMJDJHMPD(bool HAGLNLAFGNA)
	{
		EBPOFLJGDIC.MANDOPDKCMK(HAGLNLAFGNA);
		EBPOFLJGDIC.DGMIHEGPOFM(HAGLNLAFGNA);
		KNLOEPNJDIK.SetBool(KLCGMMOJFGE, HAGLNLAFGNA);
		EGAKNCMKJKC.KJKHOEOBEPE(!HAGLNLAFGNA);
	}

	private void BLJFJJDBHPC(NKGJNDBPCJO BAHMLNBGDEE, bool DOPNDNCHIAB)
	{
		if (HBGEGDEBLMF != null && HBGEGDEBLMF.Count > (int)BAHMLNBGDEE)
		{
			HBGEGDEBLMF.get_Item((int)BAHMLNBGDEE).APHONHMEMJG(DOPNDNCHIAB);
		}
		if (ENNLKKNAMON != null && ENNLKKNAMON.Count > (int)BAHMLNBGDEE)
		{
			ENNLKKNAMON.get_Item((int)BAHMLNBGDEE).BLJFJJDBHPC(DOPNDNCHIAB);
		}
		IIHCAGNHGKF();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		DAJLMFKMLJK = JPLAOKPLEJF.JIOEMOJHACM.transform.Find("Panel").GetComponent<Image>();
		BBBBICONPAP();
		OEEGIHNKBGK(HAGLNLAFGNA: false);
		JPLAOKPLEJF.PKMCADKMLAF(BBBNMHJHDJO.Weapon);
		BIOACNIEHNH(NKGJNDBPCJO.Weapon);
		HGPHAOJIIHC();
	}

	[CompilerGenerated]
	private void HGDDFDDDDHG(bool JNFINIOCLBP)
	{
		PFOEHPGCBIO(JNFINIOCLBP);
	}

	private void EPAFJOANMOK()
	{
		if (EDAIHHBPMAL == BELKMBONICL.Repository || EDAIHHBPMAL == BELKMBONICL.Barrack)
		{
			Singleton<KELJMBAIJAC>.Instance.FEDEDFMBJCN();
			ABPOCOJAGIE(GCJKPDLBMCJ.IHCHOJFOAAJ);
			if (GIEGOAAIPBO == NKGJNDBPCJO.WeaponPart)
			{
				GCJKPDLBMCJ.NCMMGGJODLD(HOLJOACHMPG: false);
			}
		}
	}

	public void AKNLCFNFIKP()
	{
		CFCEFBJPPAE.KJKHOEOBEPE(GIEGOAAIPBO != NKGJNDBPCJO.WeaponPart && GCJKPDLBMCJ.NOLGKKHIFOJ.OCGNCPMIPCM != 0 && GCJKPDLBMCJ.FFHKAFDGNAD != null);
	}

	[CompilerGenerated]
	private void LLOGIELGKLJ(GameObject PJIBLJBPEAO)
	{
		OMIHKDFHLGH = true;
		HJAANLFOKAJ(HAGLNLAFGNA: false);
		HHEMCNNHOOP(HAGLNLAFGNA: false);
		IEKPCMJLEBL.DCBELKKKNFM lCHDHKPOFMB = new IEKPCMJLEBL.DCBELKKKNFM
		{
			FBDKOJGOHLN = (uint)HFFBNOLPGEK.IHCHOJFOAAJ,
			GABHIJJKEOE = () =>
			{
				OMIHKDFHLGH = false;
				HHEMCNNHOOP(HAGLNLAFGNA: true);
				HJAANLFOKAJ(HAGLNLAFGNA: true);
			}
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrWeaponChangeEquipedChrDialog, lCHDHKPOFMB);
	}

	[CompilerGenerated]
	private void KBFMAGDADOO()
	{
		MGOPHNFALDN();
	}

	private void ECLMJDJHMPD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		bool flag = (bool)DKMPBDOFJNA.PGLIFEADPLM;
		ECLMJDJHMPD(flag);
		if (flag)
		{
			Singleton<KELJMBAIJAC>.Instance.AFFHLFMDIDP();
		}
		else if (GIEGOAAIPBO == NKGJNDBPCJO.WeaponSkin)
		{
			PGHELPOPBDP pGHELPOPBDP = ENNLKKNAMON.get_Item(2) as PGHELPOPBDP;
			if (pGHELPOPBDP.OGIDGAKKEEA())
			{
				Singleton<KELJMBAIJAC>.Instance.NHKOIFHOFLB(pGHELPOPBDP.BDOGBGNKEDO(), GCJKPDLBMCJ);
				Singleton<KELJMBAIJAC>.Instance.MFKHGEONMMO();
			}
		}
	}

	public void IEKJLCKDBMH(bool HAGLNLAFGNA)
	{
		if (HAGLNLAFGNA)
		{
			KNLOEPNJDIK.ResetTrigger(EKPALGJNNIE);
			KNLOEPNJDIK.SetTrigger(JFDGPGHLCKL);
			BIOACNIEHNH(NKGJNDBPCJO.WeaponSkin);
		}
		else
		{
			KNLOEPNJDIK.ResetTrigger(JFDGPGHLCKL);
			KNLOEPNJDIK.SetTrigger(EKPALGJNNIE);
			BIOACNIEHNH(NKGJNDBPCJO.Weapon);
		}
	}

	public KCDMAMEOMKH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			PMPAIBDPJIO = BLBAOLKJKLI.CEGOMBCLFEM as NBLICLCCCJK;
		}
	}

	internal void IIHCAGNHGKF()
	{
		FPKBBHPOEKB.gameObject.KJKHOEOBEPE(GIEGOAAIPBO == NKGJNDBPCJO.Weapon || GIEGOAAIPBO == NKGJNDBPCJO.WeaponSkin);
	}

	internal void GNLMPLONGEA(bool HAGLNLAFGNA)
	{
		ONFDKPKNMEL(!HAGLNLAFGNA);
		if (null != HMFCJOEIOIM)
		{
			HMFCJOEIOIM.KJKHOEOBEPE(HAGLNLAFGNA);
		}
	}

	private void MDOPHLFOLJI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (GIEGOAAIPBO != NKGJNDBPCJO.None && ENNLKKNAMON.get_Item((int)GIEGOAAIPBO) != null)
		{
			ENNLKKNAMON.get_Item((int)GIEGOAAIPBO).CADMIGPKNIM();
		}
		HGPHAOJIIHC();
	}

	private void HHEMCNNHOOP(bool HAGLNLAFGNA)
	{
		if (KNJHLACGNEB != null)
		{
			AGGPLIJGEEJ(HAGLNLAFGNA: true);
			return;
		}
		KKHHKPCKKKO kKHHKPCKKKO = ENNLKKNAMON.get_Item((int)GIEGOAAIPBO);
		bool flag = true;
		if (kKHHKPCKKKO != null)
		{
			flag = kKHHKPCKKKO.MDIFGNFNICJ();
		}
		JKOHDPMFACP.KJKHOEOBEPE(((HAGLNLAFGNA && PIDNNPAJLMD) & flag) && OMIHKDFHLGH);
	}

	protected override void CGECMKLPJAO()
	{
		base.CGECMKLPJAO();
		if (GIEGOAAIPBO != NKGJNDBPCJO.None && ENNLKKNAMON.get_Item((int)GIEGOAAIPBO) != null)
		{
			ENNLKKNAMON.get_Item((int)GIEGOAAIPBO).CGECMKLPJAO();
		}
	}

	internal void MEKKNPHAJBP(bool DOPNDNCHIAB, Button ILBHDFODPJI = null)
	{
		if (DOPNDNCHIAB)
		{
			if (ILBHDFODPJI == null)
			{
				ILBHDFODPJI = OMBLGEKENFA;
			}
			HBOFFMCBFLO(KeyCode.Escape);
			CPABNECANMF(KeyCode.Escape, ILBHDFODPJI);
		}
		else
		{
			HBOFFMCBFLO(KeyCode.Escape);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GLDMABMFNIJ.JHPBPHNNDNB();
		NKMKAMAAGBN();
		CIBHKKGJLFC();
		MPCNKJNKGOL();
		PCPANOLKFGF();
	}

	[CompilerGenerated]
	private void EPJAMCPAGBE(int JFDBEBMJNEE, PIMBOIHDNAI DDMOBNCIEBJ, int KFHKDLHKMLC, uint FDALOPCPACA)
	{
		HBHHDIIMNAG CS_0024_003C_003E8__locals9 = new HBHHDIIMNAG();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.index = JFDBEBMJNEE;
		CS_0024_003C_003E8__locals9.tabItem = new CIBOBNJGBJM();
		CS_0024_003C_003E8__locals9.tabItem.BIPHEMFGAFD(PGDGAFBNIPD, DDMOBNCIEBJ, KFHKDLHKMLC, null, FDALOPCPACA);
		CS_0024_003C_003E8__locals9.tabItem.NBKKGGLJIID(() =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.BIOACNIEHNH((NKGJNDBPCJO)(CS_0024_003C_003E8__locals9.index - 1));
			Singleton<MessageSystemEx>.Instance.SendMessage(301083u, LODPNJFOIBN.UIChrWeaponPanelV4, CS_0024_003C_003E8__locals9.tabItem.BNMGLCDJFAD());
		});
		HBGEGDEBLMF.Add(CS_0024_003C_003E8__locals9.tabItem);
	}

	private void LCHFFIHBICE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		bool hAGLNLAFGNA = (bool)DKMPBDOFJNA.PGLIFEADPLM;
		LCHFFIHBICE(hAGLNLAFGNA);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		FPGAOOJCGCC();
	}

	internal void ABPOCOJAGIE(ulong EICKOKPLAJM)
	{
		if (EDAIHHBPMAL == BELKMBONICL.Repository || EDAIHHBPMAL == BELKMBONICL.Barrack)
		{
			CCLIEPEBJPB gCJKPDLBMCJ = new CCLIEPEBJPB(Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(EICKOKPLAJM).LNFLJEKNLOI);
			GCJKPDLBMCJ = gCJKPDLBMCJ;
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void AKPGDDINLKP()
	{
		PNLCKKLILMJ = new GKBPAFKGDHI();
		PNLCKKLILMJ.GIDNNCFDGLB(FAMPNCHFEBC, HNGPCDBALEO);
		PNLCKKLILMJ.KFEHMMKEJLO((bool JNFINIOCLBP) =>
		{
			PFOEHPGCBIO(JNFINIOCLBP);
		});
	}

	private void PFOEHPGCBIO(bool JNFINIOCLBP)
	{
		JMOFDFMEBPC CS_0024_003C_003E8__locals7 = new JMOFDFMEBPC();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.isOn = JNFINIOCLBP;
		CCLIEPEBJPB gCJKPDLBMCJ = GCJKPDLBMCJ;
		if (gCJKPDLBMCJ == null || CS_0024_003C_003E8__locals7.isOn == gCJKPDLBMCJ.OCPCPAPOHFG)
		{
			return;
		}
		Singleton<KOBBPNOHLFJ>.Instance.NAGGGFLLAGE(gCJKPDLBMCJ.IHCHOJFOAAJ, (int ret) =>
		{
			if (ret == -1000001)
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.GCJKPDLBMCJ = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(CS_0024_003C_003E8__locals7._003C_003E4__this.GCJKPDLBMCJ.IHCHOJFOAAJ);
				if (CS_0024_003C_003E8__locals7.isOn)
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(220007));
				}
				else
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(220008));
				}
				CS_0024_003C_003E8__locals7._003C_003E4__this.MHLLFPIHDHF();
			}
		});
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		DAJLMFKMLJK = JPLAOKPLEJF.JIOEMOJHACM.transform.Find("Panel").GetComponent<Image>();
		BBBBICONPAP();
		OEEGIHNKBGK(HAGLNLAFGNA: false);
		JPLAOKPLEJF.PKMCADKMLAF(BBBNMHJHDJO.Weapon);
		if (INFIEBHHLKL != 0L)
		{
			GCJKPDLBMCJ = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(INFIEBHHLKL);
			HFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GCJKPDLBMCJ.KOPEKKOAHAD);
		}
		INFIEBHHLKL = 0uL;
		HGPHAOJIIHC();
		foreach (KKHHKPCKKKO item in ENNLKKNAMON)
		{
			item.IMMBAAMFMKB(GCJKPDLBMCJ);
		}
		if (IFMNBCFNAOB == NKGJNDBPCJO.None)
		{
			IFMNBCFNAOB = NKGJNDBPCJO.Weapon;
		}
		BIOACNIEHNH(IFMNBCFNAOB);
		IFMNBCFNAOB = NKGJNDBPCJO.None;
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		if (GIEGOAAIPBO != NKGJNDBPCJO.None && ENNLKKNAMON.get_Item((int)GIEGOAAIPBO) != null && GIEGOAAIPBO == NKGJNDBPCJO.WeaponSkin)
		{
			ENNLKKNAMON.get_Item((int)GIEGOAAIPBO).HEKGDJBHLCE();
			MAIFJPCNBGP();
			return;
		}
		if (EDAIHHBPMAL != BELKMBONICL.GachaPreview)
		{
			HGPHAOJIIHC();
		}
		if (GIEGOAAIPBO != NKGJNDBPCJO.None && ENNLKKNAMON.get_Item((int)GIEGOAAIPBO) != null)
		{
			ENNLKKNAMON.get_Item((int)GIEGOAAIPBO).HEKGDJBHLCE();
		}
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(OMBLGEKENFA.gameObject).onClick = (GameObject go) =>
		{
			KOHOOBALENF.LAGECMBEDNN(HAGLNLAFGNA: true);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrWeaponPanelV4);
		};
		MEKKNPHAJBP(DOPNDNCHIAB: true);
		ButtonEventTriggerListener.GMBACJEEACH(EOEFCKDNDBN.gameObject).onClick = (GameObject go) =>
		{
			//IL_0008: Invalid comparison between Unknown and I4
			_003F val = /*Error: Stack underflow*/;
			_003F val2 = /*Error near IL_0001: ldloc 93 (out-of-bounds)*/;
			if (!float.IsFinite(val2))
			{
				throw new ArithmeticException();
			}
			if (val < val2)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000a: Stack underflow*/ <= -29)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000c: Unknown opcode: 0xBC*/;
		};
		CNIINIAEBBJ.transform.parent.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
		LuaBindingNew component = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		component.GMBACJEEACH<GFButton>("mBtn_PreGun").ABKMCKCGHPF(() =>
		{
			MGOPHNFALDN(GNNMPHMIFFF: false);
		});
		component.GMBACJEEACH<GFButton>("mBtn_NextGun").ABKMCKCGHPF(() =>
		{
			MGOPHNFALDN();
		});
		component.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LT, component.GMBACJEEACH<RectTransform>("mPs_ArrowLeft"));
		component.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RT, component.GMBACJEEACH<RectTransform>("mPs_ArrowRight"));
		ButtonEventTriggerListener.GMBACJEEACH(HEJGHLDLOGI.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			OMIHKDFHLGH = true;
			HJAANLFOKAJ(HAGLNLAFGNA: false);
			HHEMCNNHOOP(HAGLNLAFGNA: false);
			IEKPCMJLEBL.DCBELKKKNFM lCHDHKPOFMB = new IEKPCMJLEBL.DCBELKKKNFM
			{
				FBDKOJGOHLN = (uint)HFFBNOLPGEK.IHCHOJFOAAJ,
				GABHIJJKEOE = () =>
				{
					OMIHKDFHLGH = false;
					HHEMCNNHOOP(HAGLNLAFGNA: true);
					HJAANLFOKAJ(HAGLNLAFGNA: true);
				}
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrWeaponChangeEquipedChrDialog, lCHDHKPOFMB);
		};
		FGJBANIBOHB();
		AKPGDDINLKP();
		foreach (KKHHKPCKKKO item in ENNLKKNAMON)
		{
			item.FAGHHFMMNLH(GCJKPDLBMCJ);
		}
	}

	private bool GGGMCFKOGMM(bool GNNMPHMIFFF)
	{
		if (KNJHLACGNEB == null)
		{
			return false;
		}
		CCLIEPEBJPB aJLDEOBPEMB = (GCJKPDLBMCJ = KNJHLACGNEB.MGOPHNFALDN(GNNMPHMIFFF));
		if (ENNLKKNAMON != null && ENNLKKNAMON.get_Item(0) != null)
		{
			ENNLKKNAMON.get_Item(0).PDNCHHDFOHC(aJLDEOBPEMB);
		}
		return true;
	}

	internal void AGGPLIJGEEJ(bool HAGLNLAFGNA)
	{
		JKOHDPMFACP.KJKHOEOBEPE(HAGLNLAFGNA);
	}

	private void BBBBICONPAP()
	{
		Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(LLODOHKONNJ.NPFPMHCCFCH);
	}

	private void BODNOMAIKPC(NKGJNDBPCJO BAHMLNBGDEE)
	{
		ABPOCOJAGIE(GCJKPDLBMCJ.IHCHOJFOAAJ);
		if (GIEGOAAIPBO == NKGJNDBPCJO.WeaponPart && BAHMLNBGDEE == NKGJNDBPCJO.Weapon)
		{
			Singleton<KELJMBAIJAC>.Instance.NBLAFNNFLCN(GCJKPDLBMCJ.HGMCBKNLAEM, HOLJOACHMPG: true);
		}
		else if (GIEGOAAIPBO == NKGJNDBPCJO.Weapon && BAHMLNBGDEE == NKGJNDBPCJO.WeaponPart)
		{
			Singleton<KELJMBAIJAC>.Instance.NBLAFNNFLCN(GCJKPDLBMCJ.HGMCBKNLAEM, HOLJOACHMPG: false);
		}
	}

	private void KJIEGOHHDNN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Button iLBHDFODPJI = DKMPBDOFJNA.PGLIFEADPLM as Button;
		MEKKNPHAJBP(DOPNDNCHIAB: true, iLBHDFODPJI);
	}

	private void MPCNKJNKGOL()
	{
		ulong eICKOKPLAJM = PMPAIBDPJIO.EICKOKPLAJM;
		PIDNNPAJLMD = PMPAIBDPJIO.PIDNNPAJLMD;
		MGJCCLKOJLI = PMPAIBDPJIO.MGJCCLKOJLI;
		PGDGAFBNIPD.KJKHOEOBEPE(JLDANEKNAAH: true);
		EDAIHHBPMAL = PMPAIBDPJIO.EDAIHHBPMAL;
		switch (EDAIHHBPMAL)
		{
		case BELKMBONICL.GachaPreview:
			GCJKPDLBMCJ = Singleton<KOBBPNOHLFJ>.Instance.NJBJFGMJPPJ((uint)eICKOKPLAJM, ELNBJLMGBIP: false);
			PGDGAFBNIPD.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case BELKMBONICL.Repository:
		case BELKMBONICL.Barrack:
			GCJKPDLBMCJ = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(eICKOKPLAJM);
			break;
		}
		KNJHLACGNEB = PMPAIBDPJIO.KNJHLACGNEB;
		AGGPLIJGEEJ(KNJHLACGNEB != null);
		if (GCJKPDLBMCJ.KOPEKKOAHAD != 0L)
		{
			HFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.DLHPIHMPJFI((uint)GCJKPDLBMCJ.KOPEKKOAHAD);
		}
	}

	private void MMCJBMMFKIF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint cMJCEJMNODO = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		HFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.DLHPIHMPJFI(cMJCEJMNODO);
		GCJKPDLBMCJ = HFFBNOLPGEK.GOOJKACKHMK;
		if (ENNLKKNAMON != null && GCJKPDLBMCJ != null && ENNLKKNAMON.Count > 0)
		{
			for (int i = 0; i < ENNLKKNAMON.Count; i++)
			{
				ENNLKKNAMON.get_Item(i).MGOPHNFALDN(HFFBNOLPGEK, i == (int)GIEGOAAIPBO);
			}
		}
	}

	private void FJMJCCFPOGI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((bool)DKMPBDOFJNA.PGLIFEADPLM)
		{
			KNLOEPNJDIK.ResetTrigger(JFDGPGHLCKL);
			KNLOEPNJDIK.SetTrigger(EKPALGJNNIE);
		}
		else
		{
			KNLOEPNJDIK.ResetTrigger(EKPALGJNNIE);
			KNLOEPNJDIK.SetTrigger(JFDGPGHLCKL);
		}
	}

	private void OGOLEJANHKI(bool HAGLNLAFGNA)
	{
		if (HAGLNLAFGNA)
		{
			NIKIOBLDAHG.ResetTrigger(FAAEIHDAFEN);
			NIKIOBLDAHG.SetTrigger(AOEPCHOKLDP);
		}
		else
		{
			NIKIOBLDAHG.ResetTrigger(AOEPCHOKLDP);
			NIKIOBLDAHG.SetTrigger(FAAEIHDAFEN);
		}
	}

	private void OEEGIHNKBGK(bool HAGLNLAFGNA)
	{
		JNODPEICECO?.OEEGIHNKBGK(HAGLNLAFGNA);
	}

	private void CIBHKKGJLFC()
	{
		if (ENNLKKNAMON.Count <= 0)
		{
			PEPPCLHCOKF = null;
			ENNLKKNAMON = new List<KKHHKPCKKKO>();
			ENNLKKNAMON.Add(new FEFHOCFMNHB(DGNLMNNEDDP, this));
			ENNLKKNAMON.Add(new ADJHEIBJGEC(ADOPCLIPKNA, this));
			ENNLKKNAMON.Add(new PGHELPOPBDP(BPAGCIHBBMJ, this));
		}
	}

	private void OGOLEJANHKI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		bool hAGLNLAFGNA = (bool)DKMPBDOFJNA.PGLIFEADPLM;
		OGOLEJANHKI(hAGLNLAFGNA);
	}

	private void PLPMHJKECPH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((bool)DKMPBDOFJNA.PGLIFEADPLM)
		{
			GLDMABMFNIJ.JHPBPHNNDNB();
		}
		else
		{
			GLDMABMFNIJ.ILLIIPANEOH();
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (KOHOOBALENF.PMCLEDPIICK() || GIEGOAAIPBO == NKGJNDBPCJO.WeaponSkin)
		{
			KOHOOBALENF.LDKOOJIPNPH();
			KOHOOBALENF.EIAALJAAIPM();
			OEEGIHNKBGK(HAGLNLAFGNA: true);
		}
		PJOKPBJCEIJ.FIIGFMKMLMK(BBBNMHJHDJO.Base, HPMKKJHLDFO: false);
		if (GIEGOAAIPBO != NKGJNDBPCJO.None)
		{
			if (ENNLKKNAMON.get_Item((int)GIEGOAAIPBO) != null)
			{
				ENNLKKNAMON.get_Item((int)GIEGOAAIPBO).FJCKNDEFDKB(FMDHHEJLPML: false);
			}
			if (HBGEGDEBLMF != null && HBGEGDEBLMF.Count > (int)GIEGOAAIPBO && HBGEGDEBLMF.get_Item((int)GIEGOAAIPBO) != null)
			{
				HBGEGDEBLMF.get_Item((int)GIEGOAAIPBO).APHONHMEMJG(GFDABLKFBKG: false);
			}
			if (GIEGOAAIPBO == NKGJNDBPCJO.WeaponSkin)
			{
				LOGBAKNKMNM(GIEGOAAIPBO, DOPNDNCHIAB: false);
			}
		}
		if (EDAIHHBPMAL == BELKMBONICL.GachaPreview)
		{
			Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Gacha);
		}
		GIEGOAAIPBO = NKGJNDBPCJO.Weapon;
		OMIHKDFHLGH = false;
		ONFDKPKNMEL(JLDANEKNAAH: true);
		JPNOPOCODEK();
		foreach (KKHHKPCKKKO item in ENNLKKNAMON)
		{
			item.MHEEICBDOEE();
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void HKPHEAFJOEA(bool HAGLNLAFGNA)
	{
		if (ENNLKKNAMON != null && ENNLKKNAMON.get_Item(0) != null)
		{
			ENNLKKNAMON.get_Item(0).PEJACNKMKPN(HAGLNLAFGNA);
		}
	}

	private void MGOPHNFALDN(bool GNNMPHMIFFF = true)
	{
		if (!GGGMCFKOGMM(GNNMPHMIFFF))
		{
			if (GNNMPHMIFFF)
			{
				JNODPEICECO?.KEGMCEPFHGI();
			}
			else
			{
				JNODPEICECO?.HIBNODEEAMA();
			}
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.DFGCLCEBKAC(GCJKPDLBMCJ.KOPEKKOAHAD, GNNMPHMIFFF);
			GCJKPDLBMCJ = eOICOPLMKAL.GOOJKACKHMK;
			if (GCJKPDLBMCJ.KOPEKKOAHAD != 0L)
			{
				HFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.DLHPIHMPJFI((uint)GCJKPDLBMCJ.KOPEKKOAHAD);
			}
			HGPHAOJIIHC();
			Singleton<MessageSystemEx>.Instance.SendMessage(29010u, eOICOPLMKAL.OMPKIALFHKL);
		}
	}

	private void HHEMCNNHOOP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		bool hAGLNLAFGNA = (bool)DKMPBDOFJNA.PGLIFEADPLM;
		HHEMCNNHOOP(hAGLNLAFGNA);
	}

	private void MHLLFPIHDHF()
	{
		CCLIEPEBJPB gCJKPDLBMCJ = GCJKPDLBMCJ;
		if (GCJKPDLBMCJ == null)
		{
			gCJKPDLBMCJ = GCJKPDLBMCJ;
		}
		PNLCKKLILMJ.NEKENOLFAJM(gCJKPDLBMCJ?.OCPCPAPOHFG ?? false);
	}

	internal void LCHFFIHBICE(bool HAGLNLAFGNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEE*/;
	}
}
