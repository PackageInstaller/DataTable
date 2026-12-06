using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GraphSettings;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OFFJEHPJNCP : IMHOCDOPHBO
{
	public enum IMJFJHFFABC
	{
		normal = 0,
		story = 1,
		pvp = 2,
		darkZone = 5,
		OnlyPreset = 10
	}

	protected ECNKFEBCKHB HPLPHEHDAKC;

	private const float IOMAKNNIKAK = 0.3f;

	private const int HKNNICMALIC = 59;

	private const float NPGJANEMLDK = 0.3f;

	protected int LEIODANPHIJ;

	[CompilerGenerated]
	private PJOKNCHLJOE JGKKEIMDNMF__BackingField;

	private Scene PKMBCPEFLOL;

	private GameObject MMGKNBAOKEO;

	private GameObject IAMFIMKNFHI;

	[CompilerGenerated]
	private DAAOGHHFBKM NGMENPPHALC__BackingField;

	private JEFNCBOFMMD DLBPFOFAKEA = new JEFNCBOFMMD();

	public override long JFMDIEFNDGG => KPLPHLOODND.MFPJNGCFPMA;

	public PJOKNCHLJOE EGBBMMOANGH
	{
		[CompilerGenerated]
		get
		{
			return JGKKEIMDNMF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JGKKEIMDNMF__BackingField = value;
		}
	}

	public DAAOGHHFBKM FLEDIFPILMP
	{
		[CompilerGenerated]
		get
		{
			return NGMENPPHALC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NGMENPPHALC__BackingField = value;
		}
	}

	public void IDPALMDJFBC(bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF)
		{
			LLPEKMCICAJ(NMBFAHLNFFF: false);
			PKMBCPEFLOL = SceneManager.GetActiveScene();
		}
		else
		{
			SceneManager.SetActiveScene(PKMBCPEFLOL);
			LLPEKMCICAJ(NMBFAHLNFFF: true);
		}
	}

	private void HFKCJAJCHGO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		CGBMGEDJEOK.HPLABDHEMHP = true;
	}

	public override void IKNFNDBELAF()
	{
		NMOGIDBJLGC?.PPBPGJPKPJB();
	}

	public void GAJDPLDFJCA()
	{
		ECDEJEAACCO();
		EGBBMMOANGH?.MHHAIEKFFEC(NMBFAHLNFFF: false);
		FLEDIFPILMP?.FPNPPHIPMGF();
	}

	public override void OGOCLLGKOKB()
	{
		NMOGIDBJLGC?.OGOCLLGKOKB();
		NIBHGEFHCMD();
	}

	private void ECDEJEAACCO()
	{
		JPAPDACHEFJ = DMLAAAJAFLL.CBPPBBIJIFP<HNOIJIAPLAD>("StageData");
		GameObject[] rootGameObjects = SceneManager.GetSceneByName(KAOFLFGGEPF.GJOCNFJFGFM(JPAPDACHEFJ).Split(FOLNGIKNDAM.CKOIMEADDLI).Last()
			.Split(FOLNGIKNDAM.NPALCHGPCEG)
			.FirstOrDefault()).GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			rootGameObjects[i].SetActive(value: false);
		}
		rootGameObjects = SceneManager.GetSceneByName(DMLAAAJAFLL.IGCJFEMAFAG.Split(FOLNGIKNDAM.CKOIMEADDLI).Last().Split(FOLNGIKNDAM.NPALCHGPCEG)
			.FirstOrDefault()).GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			rootGameObjects[i].SetActive(value: false);
		}
	}

	protected override void IFEOEGOLKAI()
	{
		base.IFEOEGOLKAI();
		NMOGIDBJLGC?.KBIEPEIGKDF();
	}

	private void LLPEKMCICAJ(bool NMBFAHLNFFF)
	{
		MMGKNBAOKEO?.SetActive(NMBFAHLNFFF);
		IAMFIMKNFHI?.SetActive(NMBFAHLNFFF);
	}

	protected override void GDFIIIIBNKO()
	{
		try
		{
			JFPHANECBIP.DINPBADKNJN();
			base.GDFIIIIBNKO();
			LEIODANPHIJ = 0;
			JPAPDACHEFJ = DMLAAAJAFLL.CBPPBBIJIFP<HNOIJIAPLAD>("StageData");
			HPLPHEHDAKC = new ECNKFEBCKHB(JPAPDACHEFJ);
			Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.Default | KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
		catch (Exception arg)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"BattleScene. has occured exception:{arg}");
		}
	}

	protected override void MHEEICBDOEE()
	{
		ICIFKLCECDC.KCPAECCGIFG();
		if (NMOGIDBJLGC != null)
		{
			NMOGIDBJLGC.GCOIBHGFMOC();
			NMOGIDBJLGC = null;
			JPAPDACHEFJ = null;
		}
		HPLPHEHDAKC?.GCOIBHGFMOC();
		Singleton<EAFCGEBEOOI>.Instance.GCOIBHGFMOC();
		CAJEPGAMAHD();
		base.MHEEICBDOEE();
		EGBBMMOANGH?.GCOIBHGFMOC();
		EGBBMMOANGH = null;
		MMGKNBAOKEO = null;
		IAMFIMKNFHI = null;
		Singleton<KOLEMNJJNGK>.Instance.HHDHEEPJKHB();
		FLEDIFPILMP?.GCOIBHGFMOC();
		FDAPANAOIEM(NJHOOKGFIDN: false);
		DLBPFOFAKEA = null;
	}

	private void KGFJINMFIJB()
	{
		if (FLEDIFPILMP == null)
		{
			FLEDIFPILMP = new DAAOGHHFBKM();
			FLEDIFPILMP.IBCFINMOFJL();
		}
		if (FLEDIFPILMP.EJDNGDNKGOK())
		{
			LEIODANPHIJ = 5;
		}
	}

	private bool APCOCCJBBGD()
	{
		if (JPAPDACHEFJ.IHCHOJFOAAJ == LKPKEOCIFAI.NFHGNKKDPII.LKMHABAAAAG)
		{
			return true;
		}
		return false;
	}

	private void OOCBEOLMJNA()
	{
		if (EGBBMMOANGH == null)
		{
			EGBBMMOANGH = new PJOKNCHLJOE("Assets/ArtsResource/Scene/Aimo/04Aimo_Special_Void/04Aimo_Special_Void.unity", OHFDBPPNDNM: true);
			EGBBMMOANGH.IBCFINMOFJL();
		}
		if (EGBBMMOANGH.EJDNGDNKGOK())
		{
			EGBBMMOANGH.OFFNLDOBFGP(new Vector3(0f, -1000f, 0f));
			if (APCOCCJBBGD())
			{
				LEIODANPHIJ = 4;
			}
			else
			{
				LEIODANPHIJ = 5;
			}
		}
	}

	private void FDAPANAOIEM(bool NJHOOKGFIDN)
	{
		if (NJHOOKGFIDN)
		{
			Singleton<MessageSystemEx>.Instance.AddListener(642u, HFKCJAJCHGO);
			Singleton<MessageSystemEx>.Instance.AddListener(610u, MEPNJFINMAO);
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(642u, HFKCJAJCHGO);
			Singleton<MessageSystemEx>.Instance.RemoveListener(610u, MEPNJFINMAO);
		}
	}

	private void MEPNJFINMAO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		CGBMGEDJEOK.HPLABDHEMHP = false;
	}

	public override int CNPBKPOBKKB()
	{
		switch (LEIODANPHIJ)
		{
		case 0:
			if (!HPLPHEHDAKC.EJDNGDNKGOK())
			{
				HPLPHEHDAKC.Update();
				return Mathf.RoundToInt(HPLPHEHDAKC.KFEPOFHDMJA * 0.3f * 100f);
			}
			LEIODANPHIJ = 1;
			return Mathf.RoundToInt(30.000002f);
		case 1:
			JKMDBAEPMDK();
			LEIODANPHIJ = 2;
			return 59;
		case 2:
		{
			int num = NMOGIDBJLGC.CNPBKPOBKKB();
			if (num >= 100)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(301086u, null, JPAPDACHEFJ.BJHIGAPDGBP);
				LEIODANPHIJ = 3;
			}
			return Mathf.FloorToInt((float)num * 0.3f + 59f);
		}
		case 3:
			OOCBEOLMJNA();
			return 98;
		case 4:
			KGFJINMFIJB();
			return 99;
		default:
			return 100;
		}
	}

	private void JKMDBAEPMDK()
	{
		DOIAAKIFOEE.KBPGKHCOKII();
		GameObject gameObject = GameObject.Find("MainCamera");
		if (gameObject == null)
		{
			Debug.LogException(new NullReferenceException("当前关卡战斗场景找不到MainCamera,请确认是否存在MainCamera且未被隐藏!"));
		}
		Camera component = gameObject.GetComponent<Camera>();
		if (component.GetComponent<CameraProfileData>() == null)
		{
			component.gameObject.AddComponent<CameraProfileData>();
		}
		Singleton<KCKFAOPPOGK>.Instance.DEMGDPBGADO();
		JEDDCELOEPH.CEHCBAIKIII();
		Singleton<KOLEMNJJNGK>.Instance.CKJMPBMDOBD();
		AIFHJFOPFIN aIFHJFOPFIN = DMLAAAJAFLL.JOKJKBCBJAG("PvpStageParam") as AIFHJFOPFIN;
		bool hNJKEKDFFLG = aIFHJFOPFIN?.AJIGAMFJKFN ?? false;
		IMJFJHFFABC fHHHHHIMABG = (IMJFJHFFABC)JPAPDACHEFJ.OECMNJCCHKC;
		int hDMMNIIHPBN = JPAPDACHEFJ.NLCEOGLCJCH;
		bool num = ((bool?)DMLAAAJAFLL.JOKJKBCBJAG("TestMode")) ?? false;
		bool flag = ((bool?)DMLAAAJAFLL.JOKJKBCBJAG("TestModeWithNormalStage")) ?? false;
		if (num && !flag && EIDNMJOFNFF.PCBDPMJFDGN(JPAPDACHEFJ))
		{
			hDMMNIIHPBN = 0;
		}
		if (DMLAAAJAFLL.JOKJKBCBJAG("CoverageConfig") != null)
		{
			NMOGIDBJLGC = new ANOOKNFPLCN(component, JPAPDACHEFJ, DMLAAAJAFLL);
		}
		else
		{
			NMOGIDBJLGC = PHNKPIEFNDK(hNJKEKDFFLG, component, fHHHHHIMABG, hDMMNIIHPBN, aIFHJFOPFIN);
		}
		NMOGIDBJLGC?.KOFOEHPFELD();
		Singleton<HPBJMNKEBKL>.Instance.CIHNNFLNKFJ(NMOGIDBJLGC);
		FDAPANAOIEM(NJHOOKGFIDN: true);
	}

	public void HKGNPFGDEPK(bool NMBFAHLNFFF)
	{
		HPLPHEHDAKC.OAKCLNHAKFA.SetActive(NMBFAHLNFFF);
	}

	public override void HPCHMDFEKKL()
	{
		NMOGIDBJLGC?.GLLPCMMAMDM();
	}

	protected override void PAEMALJELEO()
	{
		base.PAEMALJELEO();
		NMOGIDBJLGC?.HPKAAMFOCCB();
	}

	private DDGJKDGNNNK PHNKPIEFNDK(bool HNJKEKDFFLG, Camera NBKOHMKKJII, IMJFJHFFABC FHHHHHIMABG, int HDMMNIIHPBN, AIFHJFOPFIN OCPDFDDANLC)
	{
		if (HNJKEKDFFLG)
		{
			return new FIKEIAGFHKJ(NBKOHMKKJII, JPAPDACHEFJ, DMLAAAJAFLL);
		}
		switch (FHHHHHIMABG)
		{
		case IMJFJHFFABC.story:
			return HDMMNIIHPBN switch
			{
				54 => (DDGJKDGNNNK)new IGMFKDGBGND(NBKOHMKKJII, JPAPDACHEFJ, DMLAAAJAFLL), 
				55 => new JAMGAJBMFHB(NBKOHMKKJII, JPAPDACHEFJ, DMLAAAJAFLL), 
				_ => new NIEPFPNHMBO(NBKOHMKKJII, JPAPDACHEFJ, DMLAAAJAFLL), 
			};
		case IMJFJHFFABC.pvp:
		{
			long pHOPOONHANL = OCPDFDDANLC?.PHOPOONHANL ?? 0;
			HCHCFPLAALL nAKLENJIEGC = HCHCFPLAALL.Challenge;
			List<PMLJBCEJODO> mJBCLIGOCKL = (List<PMLJBCEJODO>)DMLAAAJAFLL.JOKJKBCBJAG("PvpDefendGunList");
			return new MGANEMELNOE(NBKOHMKKJII, JPAPDACHEFJ, DMLAAAJAFLL, pHOPOONHANL, mJBCLIGOCKL, nAKLENJIEGC);
		}
		default:
			switch (HDMMNIIHPBN)
			{
			case 25:
				return new JGMDPBACENB(NBKOHMKKJII, JPAPDACHEFJ, DMLAAAJAFLL);
			case 28:
				return new GGGMADCGMDE(NBKOHMKKJII, JPAPDACHEFJ, DMLAAAJAFLL);
			case 24:
				return new CEGMFEDDFFH(NBKOHMKKJII, JPAPDACHEFJ, DMLAAAJAFLL);
			case 34:
				return new LABFHGFDPHC(NBKOHMKKJII, JPAPDACHEFJ, DMLAAAJAFLL);
			case 50:
				return new BOMIGPKFMMI(NBKOHMKKJII, JPAPDACHEFJ, DMLAAAJAFLL);
			case 64:
				return new FHGGJCMAKPP(NBKOHMKKJII, JPAPDACHEFJ, DMLAAAJAFLL);
			case 51:
				return new PDGJKNFBLCF(NBKOHMKKJII, JPAPDACHEFJ, DMLAAAJAFLL);
			case 53:
				return new IOPFGAFMMPO(NBKOHMKKJII, JPAPDACHEFJ, DMLAAAJAFLL);
			case 43:
			case 44:
				return new OLJANPKCLOM(NBKOHMKKJII, JPAPDACHEFJ, DMLAAAJAFLL);
			case 71:
				return new CGOKCIFPBHK(NBKOHMKKJII, JPAPDACHEFJ, DMLAAAJAFLL);
			case 72:
				return new CFFGDJPMLCG(NBKOHMKKJII, JPAPDACHEFJ, DMLAAAJAFLL);
			case 73:
				return new FKMDMJMFIOE(NBKOHMKKJII, JPAPDACHEFJ, DMLAAAJAFLL);
			case 57:
				return new CPHEOFDFNFI(NBKOHMKKJII, JPAPDACHEFJ, DMLAAAJAFLL);
			case 70:
				return new HILDLPDJJJN(NBKOHMKKJII, JPAPDACHEFJ, DMLAAAJAFLL);
			default:
				return new NPJHBDMNFLC(NBKOHMKKJII, JPAPDACHEFJ, DMLAAAJAFLL);
			}
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		NMOGIDBJLGC?.Update();
	}

	private void NIBHGEFHCMD()
	{
		GameObject[] rootGameObjects = SceneManager.GetSceneByName(KAOFLFGGEPF.GJOCNFJFGFM(JPAPDACHEFJ).Split(FOLNGIKNDAM.CKOIMEADDLI).Last()
			.Split(FOLNGIKNDAM.NPALCHGPCEG)
			.FirstOrDefault()).GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			string name = gameObject.name;
			if (!(name == "_PostEffect"))
			{
				if (name == "_LightSetting")
				{
					MMGKNBAOKEO = gameObject;
				}
			}
			else
			{
				IAMFIMKNFHI = gameObject;
			}
		}
	}

	public void HPADCELJDOF(bool NMBFAHLNFFF, long BLPBJHPMNPB = 0L)
	{
		EGBBMMOANGH?.MHHAIEKFFEC(NMBFAHLNFFF);
		if (NMBFAHLNFFF)
		{
			LLPEKMCICAJ(NMBFAHLNFFF: false);
			PKMBCPEFLOL = SceneManager.GetActiveScene();
			if (EGBBMMOANGH != null)
			{
				EGBBMMOANGH.LOGDAMAAPGK = BLPBJHPMNPB;
			}
			EGBBMMOANGH?.HKAHLGJKLJF();
		}
		else
		{
			SceneManager.SetActiveScene(PKMBCPEFLOL);
			LLPEKMCICAJ(NMBFAHLNFFF: true);
			EGBBMMOANGH?.JPJHAGAMBLF();
		}
	}
}
