using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using GF2.Data;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OBLGJKLAMBI
{
	[CompilerGenerated]
	private GameObject BNCHIOJPNOP__BackingField;

	public GFButton AGGKCFOLOFB;

	private Animator KDCDCHKBIPJ;

	private Image MCAFGLGBOJH;

	private Text HCHEPBPMIOI;

	private Text HFLINILCCPL;

	private GameObject DALLHNBNKPG;

	private GameObject BJGKPHLIIDD;

	private Transform GLDHLLOCJBA;

	private Transform OHEKGAFMJHN;

	private Transform OMIABFDHPGN;

	private Transform ICKGLAGKIGH;

	private Image ENGHDBJFGDG;

	private Transform DIGBPCBMPEL;

	private Image INODHEDAEHC;

	private Text ILNMLJKEPOM;

	private Transform HJCBDAMFABO;

	protected Transform MNMAHCPEILI;

	protected Transform JCAEFIMHANC;

	protected Transform HPGLJNPCEIH;

	protected Transform DAFIMBGFBOH;

	private Transform BKJMKLPOBOA;

	private Transform HPHKKNKOJBP;

	public GNLCCGDLPFK FAPMMFAGJFE;

	private CanvasGroup OAOIDEBGAFB;

	private int GBFDGLCHEBG;

	private EventTriggerListener CNOFNOAIEAB;

	private bool MAFEOOFCDJD;

	private bool KBGOHCGEIPG;

	private bool OBNGHGJPNGB;

	private bool JPBJFMCOAAL;

	private LuaBindingNew NMKEGBHPFGC;

	private CanvasGroup DOBGCNIGHBB;

	[CompilerGenerated]
	private HKGPJAKNMDP FPCMJBJFIBF__BackingField;

	[CompilerGenerated]
	private HOOKCBGHHLC ILJBBNLCHBM__BackingField;

	public bool EEFJKBEBDDK;

	private GEDOJPFMCMG GBKBEDJIIPO;

	private List<OICEEAPNEFF> PDKPGOIGJNG = new List<OICEEAPNEFF>(5);

	public Func<int> APHEPKINBHH;

	private Transform FKOKJLGEIEB;

	private Transform LEENBCGMMKL;

	private ScrollListChild IPJFKJGIFAI;

	private readonly List<OICEEAPNEFF> PPHDBMCCOJN = new List<OICEEAPNEFF>(6);

	private int EJAAAAIKEPO;

	private long JKHPPGBOAKE;

	private bool BLJOMKONOKJ;

	private bool OKNPAGOFPDH;

	private string AHPGNGGENPH;

	public GameObject LLJMDMEOLKJ
	{
		[CompilerGenerated]
		get
		{
			return BNCHIOJPNOP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BNCHIOJPNOP__BackingField = value;
		}
	}

	public bool AAHLILILMKP => OBNGHGJPNGB;

	public bool ACJDJIODMMN => JPBJFMCOAAL;

	public HKGPJAKNMDP PAICNDDONKG
	{
		[CompilerGenerated]
		get
		{
			return FPCMJBJFIBF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FPCMJBJFIBF__BackingField = value;
		}
	}

	public HOOKCBGHHLC LKALAAJENMF
	{
		[CompilerGenerated]
		get
		{
			return ILJBBNLCHBM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ILJBBNLCHBM__BackingField = value;
		}
	}

	private bool JEKOMBGIAOB()
	{
		return EJAAAAIKEPO > 0;
	}

	private void NPFHKNNLPLN(HKGPJAKNMDP PAICNDDONKG)
	{
		Singleton<OGNDAJIEOHA>.Instance.LJPIBCIJCKJ();
	}

	public void GMDGMPDOMJM(int HJIEKEMOAPE, long PJPIGKLLPGK, bool OMPANABKGMA, bool IFALHHAAHON, string HJANMMINPGN)
	{
		EJAAAAIKEPO = HJIEKEMOAPE;
		JKHPPGBOAKE = PJPIGKLLPGK;
		BLJOMKONOKJ = OMPANABKGMA;
		OKNPAGOFPDH = IFALHHAAHON;
		AHPGNGGENPH = HJANMMINPGN;
	}

	private void MNFNKLJLILK(HKGPJAKNMDP PAICNDDONKG)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(5001232u, this);
	}

	private void JKELMDHPBIN(HKGPJAKNMDP PAICNDDONKG)
	{
		PDOCNHDPILG.CBBIHBMBHCF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6023L).EIMFKKINHMG));
	}

	public void MKFILCAHEFO(GEDOJPFMCMG IOJPEFJHEJM, HKGPJAKNMDP PAICNDDONKG, int JFDBEBMJNEE, Transform IIHMKDNGOAA)
	{
		this.PAICNDDONKG = PAICNDDONKG;
		GBFDGLCHEBG = JFDBEBMJNEE;
		LLJMDMEOLKJ.transform.SetParent(IIHMKDNGOAA, worldPositionStays: false);
		LKALAAJENMF = PAICNDDONKG.OHJJNCNJCCN;
		EEFJKBEBDDK = false;
		ILNMLJKEPOM.text = $"{JFDBEBMJNEE + 1}";
		Update();
		bool flag = false;
		HNOIJIAPLAD hNOIJIAPLAD = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB;
		if (hNOIJIAPLAD != null)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(hNOIJIAPLAD.BJHIGAPDGBP, NOFFPLPFIDD: false);
			flag = oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0;
		}
		bool? flag2 = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB?.IBNFNEBOHML;
		bool flag3 = !flag2.HasValue || !flag2.Value;
		bool flag4 = GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC && IOJPEFJHEJM != null && IOJPEFJHEJM is IMIPKEGHHMP && IOJPEFJHEJM.HPMLIOLJFFH == StageSide.Player1 && (flag3 || (!flag3 && !flag));
		HJCBDAMFABO.gameObject.SetActive(flag4 && MAFEOOFCDJD);
		BKJMKLPOBOA.gameObject.SetActive(value: false);
		if (IOJPEFJHEJM is HPHKNEEAIHA { HHKDFLPHHAJ: not null } hPHKNEEAIHA && hPHKNEEAIHA.HHKDFLPHHAJ.IHEGMBKHFLJ != null)
		{
			foreach (uint item in hPHKNEEAIHA.HHKDFLPHHAJ.IHEGMBKHFLJ)
			{
				if (item == PAICNDDONKG.IMMLAELBCLA)
				{
					BKJMKLPOBOA.gameObject.SetActive(value: true);
				}
			}
		}
		MDMACFBNGBP();
	}

	private void DFNDGJOCJPO(HKGPJAKNMDP PAICNDDONKG)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(5001204u, PAICNDDONKG, GBFDGLCHEBG);
	}

	private void FBDBFEKKMLF(GameObject BPNAMLNEDMJ)
	{
		if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC && LLJMDMEOLKJ.activeSelf)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(5001208u, null);
		}
	}

	private void IABMEGMKBPA(GameObject BPNAMLNEDMJ)
	{
		if (LLJMDMEOLKJ.activeSelf)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(5001207u, PAICNDDONKG, GBFDGLCHEBG);
			KBGOHCGEIPG = true;
		}
	}

	private void HKAFOJABBPO(HKGPJAKNMDP PAICNDDONKG)
	{
		if (!KBGOHCGEIPG)
		{
			PDOCNHDPILG.CBBIHBMBHCF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6002L).EIMFKKINHMG));
		}
	}

	private void KHGDJAKBHFN(HKGPJAKNMDP PAICNDDONKG)
	{
		if (MAFEOOFCDJD)
		{
			PDOCNHDPILG.CBBIHBMBHCF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(80123L).EIMFKKINHMG));
		}
	}

	private void PHLAJNCDCJE(HKGPJAKNMDP PAICNDDONKG)
	{
		PDOCNHDPILG.CBBIHBMBHCF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6003L).EIMFKKINHMG));
	}

	private bool EGPLDDAEHHI(bool HLJGNKPCKMM, bool JBBINENHEMD)
	{
		HOOKCBGHHLC hOOKCBGHHLC = Singleton<OGNDAJIEOHA>.Instance.HFCNFLKKPKL;
		if (hOOKCBGHHLC == null || LKALAAJENMF.IHCHOJFOAAJ != hOOKCBGHHLC.IHCHOJFOAAJ)
		{
			return false;
		}
		if (HLJGNKPCKMM)
		{
			if (!JBBINENHEMD)
			{
				return false;
			}
			if (APHEPKINBHH != null && APHEPKINBHH() != GBFDGLCHEBG)
			{
				return false;
			}
		}
		return true;
	}

	public void FFPGDKDNKDL()
	{
		DOBGCNIGHBB.alpha = 0.7f;
	}

	private void FGDIMELLGOH(HKGPJAKNMDP PAICNDDONKG)
	{
		if (!KBGOHCGEIPG)
		{
			PDOCNHDPILG.CBBIHBMBHCF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6100L).EIMFKKINHMG));
		}
	}

	private unsafe void FHNKKIGHNGO(GameObject BPNAMLNEDMJ)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)/*Error near IL_0006: Stack underflow*/ > (int)checked((uint)((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/]))
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0007: Stack underflow*/ = /*Error near IL_0007: Stack underflow*/;
			/*Error near IL_0007: Unknown opcode: 0xF7*/;
		}
		if (/*Error near IL_0018: Stack underflow*/ >= /*Error near IL_0018: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001a: Stack underflow*/ < /*Error near IL_001a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_001f: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_001f: Invalid branch target*/;
	}

	public void DEHGFGAHFOJ(bool LHAKAMMMCHM)
	{
		if (KDCDCHKBIPJ != null)
		{
			KDCDCHKBIPJ.enabled = !LHAKAMMMCHM;
		}
		OAOIDEBGAFB.alpha = (LHAKAMMMCHM ? 1 : 0);
	}

	private void ALJCKBAILJI(HKGPJAKNMDP PAICNDDONKG)
	{
		PDOCNHDPILG.CBBIHBMBHCF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6004L).EIMFKKINHMG));
	}

	public void Update()
	{
		FAPMMFAGJFE = null;
		OMIABFDHPGN.gameObject.SetActive(EEFJKBEBDDK);
		AGGKCFOLOFB.gameObject.SetActive(!EEFJKBEBDDK);
		if (EEFJKBEBDDK)
		{
			return;
		}
		GBKBEDJIIPO = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(PAICNDDONKG.GIHKAGKCKEL.GPNEDNDNELJ);
		if (GBKBEDJIIPO == null)
		{
			return;
		}
		AGGKCFOLOFB.onClick.RemoveAllListeners();
		int fHHHHHIMABG = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.NLCEOGLCJCH;
		FKMFKJHEBJL.LJFFMCFOPHK(GBKBEDJIIPO, out var EJPEBFLLLEB);
		HOOKCBGHHLC.EFINDNGGCDC jJHIEGJDPCP = new HOOKCBGHHLC.EFINDNGGCDC(fHHHHHIMABG, 0, EJPEBFLLLEB);
		new StringBuilder().Append(LKALAAJENMF.OOIALDOLBOF(jJHIEGJDPCP));
		AGGKCFOLOFB.interactable = true;
		Sprite sprite = APCFNMEIDEM.CJBCCEIKJMB(LKALAAJENMF.OOIALDOLBOF(jJHIEGJDPCP), 0u);
		string text = ((sprite == null) ? LKALAAJENMF.OOIALDOLBOF(jJHIEGJDPCP) : sprite.name);
		MCAFGLGBOJH.sprite = APCFNMEIDEM.FJJMIHIFIEA(text);
		if (CABDKIHGEDP.NKFPKIKGMLE && MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			MCAFGLGBOJH.sprite = APCFNMEIDEM.FJJMIHIFIEA("Skill_MechaMelee_Active_1");
		}
		HPHKKNKOJBP.KJKHOEOBEPE(PAICNDDONKG.OHJJNCNJCCN.FKMENEFHHNM);
		bool flag = PAICNDDONKG.KHBLCDOGNLL();
		bool flag2 = GBKBEDJIIPO.NFOLIDFJLEO;
		bool flag3 = GBKBEDJIIPO.OHAAPMNAEPF && !flag2;
		bool flag4 = !GBKBEDJIIPO.OHAAPMNAEPF;
		bool flag5 = PAICNDDONKG.JOEMPOBOODG();
		bool flag6 = PAICNDDONKG.NACCAODAPJO();
		bool flag7 = !PAICNDDONKG.OHJJNCNJCCN.EBDCHBBIBIG || MDANAANPKGG(PAICNDDONKG, GBKBEDJIIPO);
		bool dKBBKNGKPNN = FKMFKJHEBJL.JIFHKCGOLCH(GBKBEDJIIPO, PAICNDDONKG);
		FDDGDLIEKEG();
		IAEFPGLLNDB();
		bool flag8 = false;
		MAFEOOFCDJD = !LKALAAJENMF.MIPELPHMBBM;
		if (GBKBEDJIIPO.HPMLIOLJFFH == Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM)
		{
			IGMHLIFDEIE(flag5, flag, dKBBKNGKPNN, flag3, flag4, flag8, flag2, flag6, flag7);
		}
		bool flag9 = GBKBEDJIIPO.CEOFEPLGJKH(PAICNDDONKG.IMMLAELBCLA);
		DALLHNBNKPG.gameObject.SetActive(flag9 | flag6);
		DAFIMBGFBOH.gameObject.SetActive(!LKALAAJENMF.MIPELPHMBBM);
		if (flag)
		{
			HCHEPBPMIOI.gameObject.SetActive(value: true);
			HCHEPBPMIOI.text = PAICNDDONKG.GJONFKHDAMJ.ToString();
		}
		else
		{
			HCHEPBPMIOI.gameObject.SetActive(value: false);
		}
		bool flag10 = PAICNDDONKG.BKCAPDHCHBC();
		bool flag11 = (((!flag & flag3) && !flag4) & flag5) && !flag8;
		bool flag12 = false;
		if (!flag10)
		{
			if (!PAICNDDONKG.OHJJNCNJCCN.MIPELPHMBBM)
			{
				switch (PAICNDDONKG.OHJJNCNJCCN.GEGFPOOFMCO.JBJDBOFCEPH)
				{
				case 1u:
					flag12 = false;
					DAFIMBGFBOH.KJKHOEOBEPE(JLDANEKNAAH: false);
					break;
				case 2u:
					flag12 = true;
					DAFIMBGFBOH.KJKHOEOBEPE(JLDANEKNAAH: false);
					break;
				default:
					flag12 = true;
					break;
				}
			}
			else
			{
				flag12 = true;
			}
		}
		if ((((flag9 | flag6) || !flag7) | flag4 | flag) || !flag11)
		{
			flag12 = true;
		}
		bool flag13 = JEKOMBGIAOB();
		bool flag14 = MENGOLNKMEH();
		if ((!flag12 & flag13) && !flag14)
		{
			flag12 = true;
		}
		BJGKPHLIIDD.SetActive(flag12);
		bool active = EGPLDDAEHHI(flag13, flag14);
		GLDHLLOCJBA.gameObject.SetActive(active);
		OHEKGAFMJHN.gameObject.SetActive(active);
		int num = FKMFKJHEBJL.LHLJLJLLGLG(LKALAAJENMF.BJHIGAPDGBP, GBKBEDJIIPO);
		ICKGLAGKIGH.gameObject.SetActive(num != 0);
		if (num > 0)
		{
			MDMJDHJHNHF dataById = LKPKEOCIFAI.GJCANLMIECC.GetDataById(num);
			ENGHDBJFGDG.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById.HJANMMINPGN + "_Weakpoint");
		}
		int num2 = FKMFKJHEBJL.CBKEMCLAKBG(LKALAAJENMF.IHCHOJFOAAJ, GBKBEDJIIPO);
		DIGBPCBMPEL.gameObject.SetActive(num2 != 0);
		if (num2 > 0)
		{
			GCHJFNAHLGD dataById2 = LKPKEOCIFAI.CGCALBCGELM.GetDataById(num2);
			INODHEDAEHC.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById2.HJANMMINPGN + "_Weakpoint");
		}
	}

	public void MHEEICBDOEE()
	{
		FAPMMFAGJFE = null;
		if (LLJMDMEOLKJ != null)
		{
			UnityEngine.Object.Destroy(LLJMDMEOLKJ);
			LLJMDMEOLKJ = null;
		}
	}

	private void MKMIJJANEFJ(HKGPJAKNMDP PAICNDDONKG)
	{
		PDOCNHDPILG.CBBIHBMBHCF(PAICNDDONKG.OHJJNCNJCCN.AEFCDAOLMNB.EFBNCCHMFCE);
	}

	private void GDFIIIIBNKO(GameObject BPNAMLNEDMJ)
	{
		if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC && LLJMDMEOLKJ.activeSelf)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(5001207u, PAICNDDONKG, GBFDGLCHEBG);
		}
	}

	private void CBEOMABCMNE(GameObject BPNAMLNEDMJ)
	{
		KBGOHCGEIPG = false;
	}

	[CompilerGenerated]
	private void NODJJONBEDA(object BPHHALPPCME)
	{
		HJCBDAMFABO.gameObject.SetActive(value: false);
	}

	public void FEMPONFPHLM()
	{
		EJAAAAIKEPO = 0;
		JKHPPGBOAKE = 0L;
		BLJOMKONOKJ = false;
		OKNPAGOFPDH = false;
		AHPGNGGENPH = null;
	}

	private static bool MDANAANPKGG(HKGPJAKNMDP PAICNDDONKG, GEDOJPFMCMG IOJPEFJHEJM)
	{
		int num = PAICNDDONKG.OHJJNCNJCCN.GNJALFFJDMC;
		if (num <= 0)
		{
			return true;
		}
		return IOJPEFJHEJM.JMJGDAGECHD(DevelopProperty.SpecialEnergy) >= num;
	}

	public void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		if (LLJMDMEOLKJ.activeSelf != ECACABAAFDJ)
		{
			LLJMDMEOLKJ.SetActive(ECACABAAFDJ);
		}
	}

	private void IAEFPGLLNDB()
	{
		int num = PAICNDDONKG.OHJJNCNJCCN.GNJALFFJDMC;
		bool flag = num != 0;
		if (IPJFKJGIFAI != null)
		{
			IPJFKJGIFAI.gameObject.SetActive(flag);
		}
		if (!flag)
		{
			return;
		}
		int num2 = PPHDBMCCOJN.Count;
		while (PPHDBMCCOJN.Count < num)
		{
			Transform transform = IPJFKJGIFAI.GHHMGPGKEBD(IPJFKJGIFAI.transform);
			transform.KJKHOEOBEPE(JLDANEKNAAH: true);
			OICEEAPNEFF oICEEAPNEFF = new OICEEAPNEFF(transform.gameObject);
			oICEEAPNEFF.OGAOEEICHJE();
			oICEEAPNEFF.CILJCHFKLKB(1);
			PPHDBMCCOJN.Add(oICEEAPNEFF);
			num2++;
		}
		for (num2 = 0; num2 < PPHDBMCCOJN.Count; num2++)
		{
			if (num2 < num)
			{
				PPHDBMCCOJN.get_Item(num2).FPNPPHIPMGF(ECACABAAFDJ: true);
			}
			else
			{
				PPHDBMCCOJN.get_Item(num2).FPNPPHIPMGF(ECACABAAFDJ: false);
			}
		}
	}

	private bool MENGOLNKMEH()
	{
		return JKHPPGBOAKE > 0;
	}

	private void MDMACFBNGBP()
	{
		if (JEKOMBGIAOB())
		{
			FKOKJLGEIEB.gameObject.SetActive(BLJOMKONOKJ);
			LEENBCGMMKL.gameObject.SetActive(OKNPAGOFPDH);
		}
		else
		{
			FKOKJLGEIEB.gameObject.SetActive(value: false);
			LEENBCGMMKL.gameObject.SetActive(value: false);
		}
	}

	public OBLGJKLAMBI(Transform NMMILDIJDLE, int JFDBEBMJNEE)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
		Transform transform = Singleton<KACKDCBAFGE>.Instance.LPDINHOOIPE<GameObject>("Combat/BtnComBatSkillItem.prefab", NMMILDIJDLE).transform;
		LLJMDMEOLKJ = transform.gameObject;
		NMKEGBHPFGC = transform.GetComponent<LuaBindingNew>();
		AGGKCFOLOFB = NMKEGBHPFGC.GMBACJEEACH<GFButton>("SkillBtn");
		DOBGCNIGHBB = NMKEGBHPFGC.GMBACJEEACH<CanvasGroup>("SkillCanvasGroup");
		MCAFGLGBOJH = NMKEGBHPFGC.GMBACJEEACH<Image>("BaseSkillImg");
		HCHEPBPMIOI = NMKEGBHPFGC.GMBACJEEACH<Text>("SkillCDText");
		BJGKPHLIIDD = NMKEGBHPFGC.GMBACJEEACH<RectTransform>("CantUseMask").gameObject;
		DALLHNBNKPG = NMKEGBHPFGC.GMBACJEEACH<RectTransform>("Trans_GrpSilent").gameObject;
		HJCBDAMFABO = NMKEGBHPFGC.GMBACJEEACH<RectTransform>("PCKey");
		KDCDCHKBIPJ = AGGKCFOLOFB.GetComponent<Animator>();
		GLDHLLOCJBA = NMKEGBHPFGC.GMBACJEEACH<RectTransform>("TransSel");
		OHEKGAFMJHN = NMKEGBHPFGC.GMBACJEEACH<RectTransform>("mTrans_SelArrow");
		OMIABFDHPGN = NMKEGBHPFGC.GMBACJEEACH<RectTransform>("TransNone");
		ICKGLAGKIGH = NMKEGBHPFGC.GMBACJEEACH<Transform>("TransElement");
		ENGHDBJFGDG = NMKEGBHPFGC.GMBACJEEACH<Image>("ImgElement");
		DIGBPCBMPEL = NMKEGBHPFGC.GMBACJEEACH<Transform>("TransElementWeapon");
		INODHEDAEHC = NMKEGBHPFGC.GMBACJEEACH<Image>("ImgElementWeapon");
		HPHKKNKOJBP = NMKEGBHPFGC.GMBACJEEACH<Transform>("mIconExtra");
		DAFIMBGFBOH = NMKEGBHPFGC.GMBACJEEACH<Transform>("mPassiveSkillFrame");
		BKJMKLPOBOA = NMKEGBHPFGC.GMBACJEEACH<Transform>("mTransUniteUp");
		OAOIDEBGAFB = NMKEGBHPFGC.GMBACJEEACH<CanvasGroup>("mSelHl");
		FKOKJLGEIEB = NMKEGBHPFGC.GMBACJEEACH<Transform>("mTrans_Min");
		LEENBCGMMKL = NMKEGBHPFGC.GMBACJEEACH<Transform>("mTrans_Max");
		IPJFKJGIFAI = NMKEGBHPFGC.GMBACJEEACH<ScrollListChild>("mTransSword");
		ILNMLJKEPOM = MHCKECCEIAH.HHLHDJKKDAG(HJCBDAMFABO);
		HJCBDAMFABO.gameObject.SetActive(value: false);
		bool flag = false;
		HNOIJIAPLAD hNOIJIAPLAD = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB;
		if (hNOIJIAPLAD != null)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(hNOIJIAPLAD.BJHIGAPDGBP, NOFFPLPFIDD: false);
			flag = oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0;
		}
		bool? flag2 = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB?.IBNFNEBOHML;
		bool flag3 = !flag2.HasValue || !flag2.Value;
		bool active = (flag3 || (!flag3 && !flag)) && GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC;
		HJCBDAMFABO.gameObject.SetActive(active);
		JCAEFIMHANC = NMKEGBHPFGC.GMBACJEEACH<Transform>("mTransDeep");
		EventTriggerListener.GMBACJEEACH(AGGKCFOLOFB.gameObject).onDown = CBEOMABCMNE;
		CNOFNOAIEAB = EventTriggerListener.GMBACJEEACH(AGGKCFOLOFB.gameObject);
		CNOFNOAIEAB.onPress = IABMEGMKBPA;
		EventTriggerListener.GMBACJEEACH(AGGKCFOLOFB.gameObject).onUp = FHNKKIGHNGO;
		EventTriggerListener.GMBACJEEACH(AGGKCFOLOFB.gameObject).onClick = LFOBCGNGCPB;
		EventTriggerListener.GMBACJEEACH(AGGKCFOLOFB.gameObject).onEnter = GDFIIIIBNKO;
		EventTriggerListener.GMBACJEEACH(AGGKCFOLOFB.gameObject).onExit = FBDBFEKKMLF;
		ILNMLJKEPOM.text = $"{JFDBEBMJNEE + 1}";
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
		{
			HJCBDAMFABO.gameObject.SetActive(value: false);
		});
	}

	private void IGMHLIFDEIE(bool GAFPIMMBMBB, bool JAHLMBJJPHD, bool DKBBKNGKPNN, bool CCCBOJGCKFC, bool FLBCADDDENG, bool JNLFAFNPHCI, bool KCOLBHBPOMK, bool JMOAAEAIOKO = false, bool ILHOBNKLNMK = true)
	{
		GBKBEDJIIPO = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(PAICNDDONKG.GIHKAGKCKEL.GPNEDNDNELJ);
		bool flag = false;
		bool flag2 = GBKBEDJIIPO.CEOFEPLGJKH(PAICNDDONKG.IMMLAELBCLA);
		DKBBKNGKPNN = !MAFEOOFCDJD | DKBBKNGKPNN;
		OBNGHGJPNGB = false;
		JPBJFMCOAAL = false;
		if (!EIDNMJOFNFF.APBLNLHFMCG(GBKBEDJIIPO) && Singleton<OGNDAJIEOHA>.Instance.CMJMHIBLKGH && Singleton<OGNDAJIEOHA>.Instance.IMHKCEKGNAG != GBKBEDJIIPO.GPNEDNDNELJ)
		{
			JPBJFMCOAAL = true;
			FAPMMFAGJFE = MNFNKLJLILK;
		}
		else if (JMOAAEAIOKO)
		{
			FAPMMFAGJFE = FGDIMELLGOH;
		}
		else if ((((!JAHLMBJJPHD & CCCBOJGCKFC) && !FLBCADDDENG) & DKBBKNGKPNN & GAFPIMMBMBB & ILHOBNKLNMK) && PAICNDDONKG.BKCAPDHCHBC() && !JNLFAFNPHCI && (!flag2 || !MAFEOOFCDJD))
		{
			OBNGHGJPNGB = true;
			if (MAFEOOFCDJD)
			{
				if (!JNLFAFNPHCI)
				{
					if (!flag2 && MAFEOOFCDJD)
					{
						FAPMMFAGJFE = PEDKHNHMPBC;
					}
					else
					{
						FAPMMFAGJFE = null;
					}
				}
			}
			else if (LKALAAJENMF.MIPELPHMBBM)
			{
				if (!flag)
				{
					FAPMMFAGJFE = null;
				}
				else
				{
					FAPMMFAGJFE = KHGDJAKBHFN;
				}
			}
			if (Singleton<OGNDAJIEOHA>.Instance.LJPIBCIJCKJ(HLMFEMPKOEP: false) != OGNDAJIEOHA.NNBHOMELDPG.Nothing)
			{
				FAPMMFAGJFE = NPFHKNNLPLN;
			}
		}
		else if (Singleton<OGNDAJIEOHA>.Instance.LJPIBCIJCKJ(HLMFEMPKOEP: false) != OGNDAJIEOHA.NNBHOMELDPG.Nothing)
		{
			FAPMMFAGJFE = NPFHKNNLPLN;
		}
		else if (FLBCADDDENG)
		{
			FAPMMFAGJFE = ALJCKBAILJI;
		}
		else if (KCOLBHBPOMK)
		{
			FAPMMFAGJFE = DEIEPEOCDPB;
		}
		else if (flag2)
		{
			FAPMMFAGJFE = null;
		}
		else if (!MAFEOOFCDJD && !flag)
		{
			FAPMMFAGJFE = null;
		}
		else if (!CCCBOJGCKFC)
		{
			FAPMMFAGJFE = JJBDOEGBODA;
		}
		else if (JAHLMBJJPHD)
		{
			FAPMMFAGJFE = IJIEECECEBO;
		}
		else if (!PAICNDDONKG.BKCAPDHCHBC())
		{
			FAPMMFAGJFE = MKMIJJANEFJ;
		}
		else if (JNLFAFNPHCI)
		{
			FAPMMFAGJFE = HKAFOJABBPO;
		}
		else if (!ILHOBNKLNMK)
		{
			FAPMMFAGJFE = HDACEAMOHMC;
		}
		else if (!GAFPIMMBMBB)
		{
			FAPMMFAGJFE = JKELMDHPBIN;
		}
		else if (!DKBBKNGKPNN && GAFPIMMBMBB)
		{
			OBNGHGJPNGB = true;
			FAPMMFAGJFE = DFNDGJOCJPO;
		}
	}

	private void LFOBCGNGCPB(GameObject BPNAMLNEDMJ)
	{
		if (LLJMDMEOLKJ.activeSelf && PAICNDDONKG != null)
		{
			FAPMMFAGJFE?.Invoke(PAICNDDONKG);
		}
	}

	private void HDACEAMOHMC(HKGPJAKNMDP PAICNDDONKG)
	{
		if (!KBGOHCGEIPG)
		{
			PDOCNHDPILG.CBBIHBMBHCF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6099L).EIMFKKINHMG));
		}
	}

	private void PEDKHNHMPBC(HKGPJAKNMDP PAICNDDONKG)
	{
		if (!Singleton<OGNDAJIEOHA>.Instance.KGHLEPGFPFG && (!Singleton<OGNDAJIEOHA>.Instance.ABFJIIMHKGB(out var JALDDFCLHIK, out var _) || JALDDFCLHIK.Contains((int)PAICNDDONKG.IMMLAELBCLA)) && PAICNDDONKG.ECEIJDOKKNF(out var _))
		{
			if (GLDHLLOCJBA.gameObject.activeSelf)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(5001211u, this);
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(5001204u, PAICNDDONKG, GBFDGLCHEBG);
			}
		}
	}

	public void PIHNOMNGOOD(bool JCKLKPMBLED)
	{
		if (EEFJKBEBDDK != JCKLKPMBLED)
		{
			EEFJKBEBDDK = JCKLKPMBLED;
			Update();
		}
	}

	public unsafe void MKIBMFGPFHB()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)/*Error near IL_0006: Stack underflow*/ > (int)checked((uint)((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/]))
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0007: Stack underflow*/ = /*Error near IL_0007: Stack underflow*/;
			/*Error near IL_0007: Unknown opcode: 0xF7*/;
		}
		if (/*Error near IL_0018: Stack underflow*/ >= /*Error near IL_0018: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001a: Stack underflow*/ < /*Error near IL_001a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_001f: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_001f: Invalid branch target*/;
	}

	private void FDDGDLIEKEG()
	{
		int num = PAICNDDONKG.ECNCPPGFFAC;
		string iPNFNHOJNCN = null;
		bool flag = JEKOMBGIAOB();
		if (flag)
		{
			num = EJAAAAIKEPO;
			iPNFNHOJNCN = AHPGNGGENPH;
		}
		bool flag2 = num != 0 && (GBKBEDJIIPO.HPMLIOLJFFH == StageSide.Player1 || CABDKIHGEDP.NKFPKIKGMLE);
		if (MNMAHCPEILI != null)
		{
			MNMAHCPEILI.gameObject.SetActive(flag2);
		}
		if (!flag2)
		{
			return;
		}
		if (MNMAHCPEILI == null)
		{
			ScrollListChild component = JCAEFIMHANC.GetComponent<ScrollListChild>();
			MNMAHCPEILI = UnityEngine.Object.Instantiate(component.childItem, JCAEFIMHANC);
			LuaBindingNew component2 = MNMAHCPEILI.GetComponent<LuaBindingNew>();
			HPGLJNPCEIH = component2.GMBACJEEACH<Transform>("mTran_DeepChild");
			HPGLJNPCEIH.gameObject.SetActive(value: false);
		}
		int num2 = PDKPGOIGJNG.Count;
		while (PDKPGOIGJNG.Count < num)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(HPGLJNPCEIH.gameObject, HPGLJNPCEIH.parent, worldPositionStays: false);
			gameObject.SetActive(value: true);
			OICEEAPNEFF oICEEAPNEFF = new OICEEAPNEFF(gameObject);
			oICEEAPNEFF.OGAOEEICHJE();
			oICEEAPNEFF.CILJCHFKLKB((!flag) ? 1 : 2);
			PDKPGOIGJNG.Add(oICEEAPNEFF);
			num2++;
		}
		for (num2 = 0; num2 < PDKPGOIGJNG.Count; num2++)
		{
			OICEEAPNEFF oICEEAPNEFF2 = PDKPGOIGJNG.get_Item(num2);
			oICEEAPNEFF2.FBENHIABNON(iPNFNHOJNCN);
			if (num2 < num)
			{
				oICEEAPNEFF2.FPNPPHIPMGF(ECACABAAFDJ: true);
			}
			else
			{
				oICEEAPNEFF2.FPNPPHIPMGF(ECACABAAFDJ: false);
			}
		}
	}

	private void IJIEECECEBO(HKGPJAKNMDP PAICNDDONKG)
	{
		if (!KBGOHCGEIPG)
		{
			PDOCNHDPILG.CBBIHBMBHCF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6001L).EIMFKKINHMG));
		}
	}

	private void DEIEPEOCDPB(HKGPJAKNMDP PAICNDDONKG)
	{
		PDOCNHDPILG.CBBIHBMBHCF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(80350L).EIMFKKINHMG));
	}

	private void JJBDOEGBODA(HKGPJAKNMDP PAICNDDONKG)
	{
		PDOCNHDPILG.CBBIHBMBHCF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6008L).EIMFKKINHMG));
	}
}
