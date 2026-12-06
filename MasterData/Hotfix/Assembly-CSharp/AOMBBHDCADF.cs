using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AOMBBHDCADF
{
	private Action<int, int> OFIKNMJGGJL;

	private uint DAMDDNBNJMP;

	private int CPGLHPAPHPA;

	private long IAKGCPIIGDE;

	private int JCDBLMIBHEM;

	private int CHGFNOKENMI;

	private uint EBKPNLBAJBI;

	private uint IJDMCOIKEBN;

	private int GHOLFLPHOCB;

	private uint AIBILHGIDKH;

	private bool BGFIBLPAGKG;

	protected Navigation.Mode NJGHPMDJBDI = Navigation.Mode.Automatic;

	protected Selectable MFLFJKPDBGP;

	protected Selectable KCHJNOGFDAB;

	private Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JNCNEOCNGBC;

	private GFButton DIBDGEGFAOA;

	private RectTransform HCCCMKBBEIF;

	private RectTransform LAAGFNKOABN;

	private RectTransform JJEJKFNIGBK;

	private RectTransform AMLBPPMBDJG;

	private Animator EOBHELMIIEL;

	private Text NGKBJFMIKIF;

	private Image MEIPBAHEKKJ;

	private Image KEHPMLHFLLG;

	private CanvasGroup KPBFJPDCEGC;

	private CanvasGroup BDPECGHJMPP;

	private CanvasGroup BJDCMNJBOCL;

	private CanvasGroup AJLCENGBIPE;

	private CanvasGroup AIDFPKGCCDP;

	private Text GBFINNMBOBH;

	private RectTransform DLKGNKNFGEA;

	private RectTransform LBJAMBJGDIO;

	private RectTransform ABDALNLHEPI;

	private RectTransform KCLJHJBGHGG;

	private RectTransform BDJJHOEHKGM;

	private RectTransform ABFJBFIIGFE;

	private RectTransform BOEJPKGECMD;

	private Component EGPKPHOIFCI;

	private RectTransform BFAKNELDPNP;

	private RectTransform DBDPBNLKFNA;

	private RectTransform FMMONPKNOOE;

	private RectTransform HIDAHLPOPDI;

	private RectTransform MGGKAMAIHOO;

	public void DDAHMDJLEBF()
	{
		DIBDGEGFAOA.interactable = true;
	}

	public uint FBNJHBCLCKI()
	{
		return DAMDDNBNJMP;
	}

	public float JGICLMBDCEH(string EFGBOBEHCGC)
	{
		return CPCHHGOFGPK.CPEEOCNICLP(EOBHELMIIEL, EFGBOBEHCGC);
	}

	public long CIILIDMFNII()
	{
		return IAKGCPIIGDE;
	}

	private void JHLCHFDPPJE()
	{
		if (DAMDDNBNJMP != 0)
		{
			Singleton<IPOOJMGOLIE>.Instance.PICNKOGKPLE(DAMDDNBNJMP, IAKGCPIIGDE);
			if (OFIKNMJGGJL != null)
			{
				OFIKNMJGGJL(JCDBLMIBHEM, CHGFNOKENMI);
			}
		}
	}

	private void FHCEEMPCHAK(string NFCLCLPLPEB, Component EIKBPCDDPBM, bool ECACABAAFDJ)
	{
		if (EIKBPCDDPBM == null)
		{
			LoggerHelper.Error("设置component对象为空 compName: " + NFCLCLPLPEB);
		}
		else
		{
			HNPDKPBBNJF.EJIOKCJNFOL(EIKBPCDDPBM, ECACABAAFDJ);
		}
	}

	public void DGGKOILCEBJ(float IMBDBDFDNLH)
	{
		KPBFJPDCEGC.alpha = IMBDBDFDNLH;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JNCNEOCNGBC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SequenceNum");
		DIBDGEGFAOA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrTalentItemV3");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		LAAGFNKOABN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpComItem");
		JJEJKFNIGBK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSkillItem");
		AMLBPPMBDJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTab");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		NGKBJFMIKIF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RandomNum");
		MEIPBAHEKKJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_SkillItemIcon");
		KEHPMLHFLLG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_PropertyIcon");
		KPBFJPDCEGC = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup");
		BDPECGHJMPP = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mGroupCanvas_GrpTab");
		BJDCMNJBOCL = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mGroupCanvas_GrpSkillItem");
		AJLCENGBIPE = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mGroupCanvas_GrpComItem");
		AIDFPKGCCDP = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mGroupCanvas_RedPoint");
		GBFINNMBOBH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkillSequenceNum");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		LBJAMBJGDIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		KCLJHJBGHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSel");
		BDJJHOEHKGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Activated");
		ABFJBFIIGFE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLocked");
		BOEJPKGECMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Cast");
		EGPKPHOIFCI = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_Audio");
		BFAKNELDPNP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgConnectLineB");
		DBDPBNLKFNA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgConnectLineT");
		FMMONPKNOOE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgActivatedLineT");
		HIDAHLPOPDI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgActivatedLineB");
		MGGKAMAIHOO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpComItemImgLine");
	}

	public void KOHOEEHOPDP(uint DJNFPLOFLIE, Image HOLIGFLIEDK)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ > (int)checked((uint)((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/]))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ == /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error near IL_0009: Unknown opcode: 0xAF*/;
	}

	public void OOBMAFNFHCM()
	{
		if (DAMDDNBNJMP == 0)
		{
			FHCEEMPCHAK("mTrans_Empty", ABDALNLHEPI, ECACABAAFDJ: true);
			FHCEEMPCHAK("mTrans_GrpComItem", LAAGFNKOABN, ECACABAAFDJ: false);
			FHCEEMPCHAK("mTrans_GrpSkillItem", JJEJKFNIGBK, ECACABAAFDJ: false);
			FHCEEMPCHAK("mTrans_GrpTab", AMLBPPMBDJG, ECACABAAFDJ: false);
			FHCEEMPCHAK("mObj_RedPoint", HCCCMKBBEIF, ECACABAAFDJ: false);
			FHCEEMPCHAK("mTrans_Lock", DLKGNKNFGEA, ECACABAAFDJ: false);
			FHCEEMPCHAK("mTrans_ImgLine", LBJAMBJGDIO, ECACABAAFDJ: false);
			FHCEEMPCHAK("mTrans_GrpSel", KCLJHJBGHGG, ECACABAAFDJ: false);
			FHCEEMPCHAK("mTrans_Activated", BDJJHOEHKGM, ECACABAAFDJ: false);
			FHCEEMPCHAK("mTrans_GrpLocked", ABFJBFIIGFE, ECACABAAFDJ: false);
			FHCEEMPCHAK("mTrans_Cast", BOEJPKGECMD, ECACABAAFDJ: false);
			PFNENICKMJN(JNFINIOCLBP: false);
			return;
		}
		PFNENICKMJN(JNFINIOCLBP: true);
		FHCEEMPCHAK("mTrans_ImgConnectLineB", BFAKNELDPNP, ECACABAAFDJ: false);
		FHCEEMPCHAK("mTrans_ImgActivatedLineB", HIDAHLPOPDI, ECACABAAFDJ: false);
		FHCEEMPCHAK("mTrans_ImgConnectLineT", DBDPBNLKFNA, ECACABAAFDJ: false);
		FHCEEMPCHAK("mTrans_ImgActivatedLineT", FMMONPKNOOE, ECACABAAFDJ: false);
		FHCEEMPCHAK("mTrans_Empty", ABDALNLHEPI, ECACABAAFDJ: false);
		if (CHGFNOKENMI == 1)
		{
			FHCEEMPCHAK("mTrans_ImgConnectLineB", BFAKNELDPNP, ECACABAAFDJ: true);
			FHCEEMPCHAK("mTrans_ImgActivatedLineB", HIDAHLPOPDI, ECACABAAFDJ: true);
		}
		else if (CHGFNOKENMI == 3)
		{
			FHCEEMPCHAK("mTrans_ImgConnectLineT", DBDPBNLKFNA, ECACABAAFDJ: true);
			FHCEEMPCHAK("mTrans_ImgActivatedLineT", FMMONPKNOOE, ECACABAAFDJ: true);
		}
		IJDMCOIKEBN = Singleton<IPOOJMGOLIE>.Instance.IIKKJHLJJKB(DAMDDNBNJMP, IAKGCPIIGDE);
		GHOLFLPHOCB = Singleton<IPOOJMGOLIE>.Instance.IIBFPBKIGIH(DAMDDNBNJMP, IAKGCPIIGDE);
		AIBILHGIDKH = LKPKEOCIFAI.MACLPPJGCGI.GetDataById(IAKGCPIIGDE).AFCKCGOPEPP;
		FHCEEMPCHAK("mTrans_Lock", DLKGNKNFGEA, GHOLFLPHOCB == 0 || GHOLFLPHOCB == 1);
		if (IJDMCOIKEBN == 1 && IJDMCOIKEBN > EBKPNLBAJBI)
		{
			if (AIBILHGIDKH == 1 || AIBILHGIDKH == 2 || AIBILHGIDKH == 5)
			{
				EOBHELMIIEL.SetTrigger("ComItem_Fx");
			}
			else if (AIBILHGIDKH == 3 || AIBILHGIDKH == 4)
			{
				EOBHELMIIEL.SetTrigger("SkillItem_Fx");
			}
			EBKPNLBAJBI = IJDMCOIKEBN;
		}
		string text = "";
		text = ((CHGFNOKENMI >= 10) ? CHGFNOKENMI.ToString() : ("0" + CHGFNOKENMI));
		JNCNEOCNGBC.text = JCDBLMIBHEM + "-" + text;
		GBFINNMBOBH.text = JCDBLMIBHEM + "-" + text;
		EOBHELMIIEL.SetBool("Bool", GHOLFLPHOCB > 2);
		JANPHCABLFB jANPHCABLFB = Singleton<IPOOJMGOLIE>.Instance.IICGPKODGJF(IAKGCPIIGDE, IJDMCOIKEBN);
		if (AIBILHGIDKH == 1)
		{
			EOBHELMIIEL.SetInteger("State", 0);
			if (GHOLFLPHOCB == 3)
			{
				AJLCENGBIPE.alpha = 1f;
			}
			else
			{
				AJLCENGBIPE.alpha = 0.3f;
			}
			BDPECGHJMPP.alpha = 0f;
			BJDCMNJBOCL.alpha = 0f;
			KOHOEEHOPDP(jANPHCABLFB.NJAPFKJDJBP, KEHPMLHFLLG);
		}
		else if (AIBILHGIDKH == 2)
		{
			EOBHELMIIEL.SetInteger("State", 1);
			if (GHOLFLPHOCB == 3 && !BGFIBLPAGKG)
			{
				AJLCENGBIPE.alpha = 1f;
			}
			else
			{
				AJLCENGBIPE.alpha = 0.3f;
			}
			BDPECGHJMPP.alpha = 0f;
			BJDCMNJBOCL.alpha = 0f;
			KOHOEEHOPDP(jANPHCABLFB.NJAPFKJDJBP, KEHPMLHFLLG);
		}
		else if (AIBILHGIDKH == 3)
		{
			if (GHOLFLPHOCB > 2)
			{
				BDPECGHJMPP.alpha = 1f;
			}
			BJDCMNJBOCL.alpha = 1f;
			AJLCENGBIPE.alpha = 0f;
			APCFNMEIDEM.KCDPEBICDPI((int)jANPHCABLFB.HFECNFHCGGM, MEIPBAHEKKJ);
		}
		else if (AIBILHGIDKH == 4)
		{
			if (GHOLFLPHOCB > 2)
			{
				BDPECGHJMPP.alpha = 1f;
			}
			BJDCMNJBOCL.alpha = 1f;
			AJLCENGBIPE.alpha = 0f;
			APCFNMEIDEM.KCDPEBICDPI((int)jANPHCABLFB.HFECNFHCGGM, MEIPBAHEKKJ);
		}
		else if (AIBILHGIDKH == 5)
		{
			EOBHELMIIEL.SetInteger("State", 1);
			if (GHOLFLPHOCB == 3)
			{
				AJLCENGBIPE.alpha = 1f;
			}
			else
			{
				AJLCENGBIPE.alpha = 0.3f;
			}
			BDPECGHJMPP.alpha = 0f;
			BJDCMNJBOCL.alpha = 0f;
			KOHOEEHOPDP(jANPHCABLFB.NJAPFKJDJBP, KEHPMLHFLLG);
			int count = LKPKEOCIFAI.MACLPPJGCGI.GetDataById(IAKGCPIIGDE).KBEHADKODKE.Count;
			FHCEEMPCHAK("mTrans_GrpComItemImgLine", MGGKAMAIHOO, count != 0);
			FHCEEMPCHAK("mTrans_Activated", BDJJHOEHKGM, count != 0);
		}
		if (Singleton<IPOOJMGOLIE>.Instance.IGCCDKOCOOP(DAMDDNBNJMP, (uint)IAKGCPIIGDE))
		{
			AIDFPKGCCDP.alpha = 1f;
		}
		else
		{
			AIDFPKGCCDP.alpha = 0f;
		}
	}

	public void MPCNKJNKGOL(uint GLMHFKJLMDP, int EJGDIJCKIIA, long DONIJOKCEHD, int NEGDFCHNILB, int MFKPKHGPOCK, bool HOMPIEKPIOP = false)
	{
		DAMDDNBNJMP = GLMHFKJLMDP;
		CPGLHPAPHPA = EJGDIJCKIIA;
		IAKGCPIIGDE = DONIJOKCEHD;
		JCDBLMIBHEM = NEGDFCHNILB;
		CHGFNOKENMI = MFKPKHGPOCK;
		BGFIBLPAGKG = HOMPIEKPIOP;
		EBKPNLBAJBI = Singleton<IPOOJMGOLIE>.Instance.IIKKJHLJJKB(DAMDDNBNJMP, IAKGCPIIGDE);
		DDAHMDJLEBF();
	}

	public Selectable AKMNJHPEAMM()
	{
		return DIBDGEGFAOA;
	}

	private void PFNENICKMJN(bool JNFINIOCLBP)
	{
		Navigation.Mode mode = (JNFINIOCLBP ? NJGHPMDJBDI : Navigation.Mode.None);
		Navigation HHFNAKJPBIA = DIBDGEGFAOA.navigation;
		if (HHFNAKJPBIA.mode != mode)
		{
			HHFNAKJPBIA.mode = mode;
			DFOCAOCFPNG(ref HHFNAKJPBIA);
			DIBDGEGFAOA.navigation = HHFNAKJPBIA;
		}
	}

	public uint EHDNNEELLOF()
	{
		return AIBILHGIDKH;
	}

	public int ABDPMACHPCG()
	{
		return CHGFNOKENMI;
	}

	public int JJJALFFELEN()
	{
		return GHOLFLPHOCB;
	}

	public void MHEEICBDOEE(bool HBBIHLOGEDB)
	{
		DAMDDNBNJMP = 0u;
		IAKGCPIIGDE = 0L;
		JCDBLMIBHEM = 0;
		CHGFNOKENMI = 0;
		OFIKNMJGGJL = null;
		CPGLHPAPHPA = 0;
		IJDMCOIKEBN = 0u;
		AIBILHGIDKH = 0u;
		DIBDGEGFAOA.onClick.RemoveAllListeners();
	}

	public Transform IGPGPFPFPKL()
	{
		return IIOABMACGMK;
	}

	protected void DFOCAOCFPNG(ref Navigation HHFNAKJPBIA)
	{
		HHFNAKJPBIA.selectOnUp = null;
		HHFNAKJPBIA.selectOnDown = null;
		HHFNAKJPBIA.selectOnLeft = ((HHFNAKJPBIA.mode == Navigation.Mode.Explicit) ? MFLFJKPDBGP : null);
		HHFNAKJPBIA.selectOnRight = ((HHFNAKJPBIA.mode == Navigation.Mode.Explicit) ? KCHJNOGFDAB : null);
		DIBDGEGFAOA.navigation = HHFNAKJPBIA;
	}

	public uint ELDHIKJAECJ()
	{
		return IJDMCOIKEBN;
	}

	public void OHFINPJHGHO()
	{
		EOBHELMIIEL.SetTrigger("FadeIn");
	}

	public void BHKOIFOOOLB()
	{
		DIBDGEGFAOA.interactable = false;
	}

	public int MABJBPNMPLK()
	{
		return CPGLHPAPHPA;
	}

	public void JJIOOHMLKLG(Selectable NLAPLMOGJLC, Selectable GCJPMPHCKAN)
	{
		Navigation HHFNAKJPBIA = DIBDGEGFAOA.navigation;
		HHFNAKJPBIA.mode = Navigation.Mode.Explicit;
		NJGHPMDJBDI = HHFNAKJPBIA.mode;
		MFLFJKPDBGP = NLAPLMOGJLC;
		KCHJNOGFDAB = GCJPMPHCKAN;
		DFOCAOCFPNG(ref HHFNAKJPBIA);
		DIBDGEGFAOA.navigation = HHFNAKJPBIA;
	}

	public void CBNHIAGIGNK()
	{
	}

	public int NCJHPCFLKJP()
	{
		return JCDBLMIBHEM;
	}

	public Sprite ANNGHGALANK(uint DJNFPLOFLIE)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			((int[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (int)/*Error near IL_0003: Stack underflow*/;
			if ((nint)/*Error near IL_0006: Stack underflow*/ < checked((nint)/*Error near IL_0004: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 3;
			/*Error near IL_0009: Unknown opcode: 0xA9*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ != checked(/*Error near IL_0014: Stack underflow*/ * /*Error near IL_0014: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void BDBJPOHAMNL()
	{
		JHLCHFDPPJE();
	}

	public AOMBBHDCADF(Transform IIHMKDNGOAA, Action<int, int> DALNIJFAHFB)
	{
		if (!(IIHMKDNGOAA == null))
		{
			CABFAEFNFJI(IIHMKDNGOAA);
			OFIKNMJGGJL = DALNIJFAHFB;
			DIBDGEGFAOA.onClick.AddListener(() =>
			{
				JHLCHFDPPJE();
			});
			NGKBJFMIKIF.text = $"00：{UnityEngine.Random.Range(1, 20009):D5}";
		}
	}

	public bool IDGJGFOCDPD()
	{
		return ELDHIKJAECJ() == 1;
	}
}
