using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GJPCFOPJDBJ
{
	public bool MLAEJJNBIAI;

	public bool HOELENKDIFN;

	private static readonly int JFDGPGHLCKL = Animator.StringToHash("FadeOut");

	public AMHABFANAKA JPCDKDEOKMG;

	private uint KCKNMAHHCEI;

	private static readonly int EKPALGJNNIE = Animator.StringToHash("FadeIn");

	private uint JLKDLIHAMEH;

	private bool? DGABGJBHDME;

	private uint OEKDMEBLHHE;

	private long OBDCJJGFLDA;

	[CompilerGenerated]
	private bool NPPBNHOMCIK__BackingField;

	[CompilerGenerated]
	private uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private bool DNOEIDFFNBO__BackingField;

	[CompilerGenerated]
	private bool FLECOGLOFKL__BackingField;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton JECGPFJCAMB;

	private Text APCGOKGBMKG;

	private Button KNINCJKMALP;

	private Text FPMFBFFAOIG;

	private Animator KNLOEPNJDIK;

	private RectTransform MGPEOMKHJAA;

	private RectTransform BPHFDKHMCAP;

	private Image KOOCLOOAHJL;

	private Animator ININMEPFEIL;

	private RectTransform HDNOCBKKKCH;

	public bool OLPLGBLGLOI
	{
		[CompilerGenerated]
		get
		{
			return NPPBNHOMCIK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NPPBNHOMCIK__BackingField = value;
		}
	}

	public uint BJHIGAPDGBP
	{
		[CompilerGenerated]
		get
		{
			return EEHILFMHHOH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EEHILFMHHOH__BackingField = value;
		}
	}

	public bool FODBJDFHHJC
	{
		[CompilerGenerated]
		get
		{
			return DNOEIDFFNBO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DNOEIDFFNBO__BackingField = value;
		}
	}

	public bool IFNELIBFAFL
	{
		[CompilerGenerated]
		get
		{
			return FLECOGLOFKL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FLECOGLOFKL__BackingField = value;
		}
	}

	public AMHABFANAKA GHMPEKMPECH()
	{
		return JPCDKDEOKMG;
	}

	public void HHJFKIFEALP(bool PNPKGJGDIMB)
	{
		if (DGABGJBHDME != PNPKGJGDIMB)
		{
			DGABGJBHDME = PNPKGJGDIMB;
			string arg = "T";
			if (DGABGJBHDME == false)
			{
				arg = "F";
			}
			arg = $"Img_SimComBatHard_Photo{KCKNMAHHCEI}-{arg}";
			KOOCLOOAHJL.sprite = APCFNMEIDEM.AHPLGKIEBKA("SimComBatHard", arg);
		}
		OLPLGBLGLOI = PNPKGJGDIMB;
		PEACGHJOLNL();
	}

	public void MPHBCDMLDIK(uint IHAFEAOFLHC)
	{
		JLKDLIHAMEH = IHAFEAOFLHC;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JECGPFJCAMB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Level");
		APCGOKGBMKG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StageName");
		KNINCJKMALP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Raid");
		FPMFBFFAOIG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StageNum");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		MGPEOMKHJAA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgNowArrow");
		BPHFDKHMCAP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgDot");
		KOOCLOOAHJL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg2");
		ININMEPFEIL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_NowArrow");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	public Component NKMCDPPKOMH()
	{
		return JECGPFJCAMB;
	}

	public string LHABAMLPKKE()
	{
		return JPKBLHJDOAI.MEKONCAOKFG(JPCDKDEOKMG.PGDJCAMPOBP);
	}

	private void PEACGHJOLNL()
	{
		bool flag = JPCDKDEOKMG.EMKNHDBOBFL == 1;
		if (flag)
		{
			OEKDMEBLHHE = ((JPCDKDEOKMG.CHINLKKNLIF != 0) ? JPCDKDEOKMG.CHINLKKNLIF : 99u);
			int num = Singleton<KILGDGPEMBF>.Instance.ACLPLDLDCEM(JPCDKDEOKMG.IHCHOJFOAAJ);
			OBDCJJGFLDA = OEKDMEBLHHE;
			if (num >= 0 && JPCDKDEOKMG.CHINLKKNLIF != 0)
			{
				OBDCJJGFLDA = OEKDMEBLHHE - num;
			}
			string text = string.Empty;
			if (OLPLGBLGLOI)
			{
				text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(112016), OBDCJJGFLDA, OEKDMEBLHHE);
			}
			KNINCJKMALP.transform.Find("Text_Num").GetComponent<Text>().text = text;
			KNINCJKMALP.transform.Find("Text_Num").gameObject.SetActive(JPCDKDEOKMG.CHINLKKNLIF != 0);
		}
		KNINCJKMALP.transform.parent.gameObject.SetActive(flag);
	}

	public void PKBKGFGNFBL(AMHABFANAKA DMLAAAJAFLL)
	{
		JPCDKDEOKMG = DMLAAAJAFLL;
		if (DMLAAAJAFLL == null)
		{
			ININMEPFEIL.SetTrigger(JFDGPGHLCKL);
		}
		if (DMLAAAJAFLL != null)
		{
			IIOABMACGMK.gameObject.SetActive(value: true);
			MLAEJJNBIAI = true;
			for (int i = 0; i < DMLAAAJAFLL.AKJFLNJEBCF.Count; i++)
			{
				if (!Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(DMLAAAJAFLL.AKJFLNJEBCF[i]))
				{
					MLAEJJNBIAI = false;
				}
			}
			HOELENKDIFN = Singleton<AccountNetCmdHandler>.Instance.GetLevel() >= DMLAAAJAFLL.JJDBINEHHEK;
			FODBJDFHHJC = !Singleton<AccountNetCmdHandler>.Instance.CMPGHPJCHDL(DMLAAAJAFLL.IHCHOJFOAAJ);
			bool flag = Singleton<ANLAMDLLMCM>.Instance.IFFCBAACGOF(DMLAAAJAFLL.IHCHOJFOAAJ) != 0;
			bool flag2 = Singleton<KILGDGPEMBF>.Instance.PMNKEIMHDFI(DMLAAAJAFLL.IHCHOJFOAAJ);
			IFNELIBFAFL = Singleton<ANLAMDLLMCM>.Instance.NDALCOLCBHF(DMLAAAJAFLL.IHCHOJFOAAJ);
			HDNOCBKKKCH.gameObject.SetActive(((flag | flag2) || IFNELIBFAFL) && MLAEJJNBIAI && HOELENKDIFN);
			KIGKAHLINPF();
		}
		else
		{
			IIOABMACGMK.gameObject.SetActive(value: false);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void KIGKAHLINPF()
	{
		KCKNMAHHCEI = ((JPCDKDEOKMG.IHCHOJFOAAJ > 100) ? (JPCDKDEOKMG.IHCHOJFOAAJ % 100) : JPCDKDEOKMG.IHCHOJFOAAJ);
		FPMFBFFAOIG.text = ((KCKNMAHHCEI < 10) ? $"0{KCKNMAHHCEI}" : KCKNMAHHCEI.ToString());
		APCGOKGBMKG.text = JPCDKDEOKMG.LOFOELMBDBM.EFBNCCHMFCE;
	}

	public void EPPIPHOEEOE()
	{
		bool num = !MLAEJJNBIAI || !HOELENKDIFN;
		bool flag = Singleton<KILGDGPEMBF>.Instance.HPCAGCJFPHN(JPCDKDEOKMG.IHCHOJFOAAJ);
		int value = 0;
		if (!num)
		{
			value = 1;
			if (flag)
			{
				value = 2;
			}
		}
		KNLOEPNJDIK.SetInteger("Switch", value);
	}

	public GJPCFOPJDBJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		KNLOEPNJDIK.keepAnimatorControllerStateOnDisable = true;
		ININMEPFEIL.keepAnimatorControllerStateOnDisable = true;
	}

	public void LMPIBIKGHIH(bool AEGBDPPNNHC)
	{
		ININMEPFEIL.SetTrigger(AEGBDPPNNHC ? EKPALGJNNIE : JFDGPGHLCKL);
	}

	public Component KBPDDCHCABL()
	{
		return KNINCJKMALP;
	}

	public Animator HLAGFBCMFPI()
	{
		return KNLOEPNJDIK;
	}

	public long OENJFOPDLBM()
	{
		return JPCDKDEOKMG.BBFLKCKKNBP;
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}
}
