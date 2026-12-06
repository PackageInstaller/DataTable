using System;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DefaultNamespace;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PLDJEJPNAMB : NNKPNGPMLDC
{
	public enum KEFDPJLHFCE
	{
		Barrack,
		DarkZoneTeam,
		Support
	}

	[CompilerGenerated]
	private bool HGDNKENPPHI__BackingField;

	[CompilerGenerated]
	private Scene AFFFFNJLBNO__BackingField;

	private GameObject GCMJDPMOHGA;

	private GameObject MHHHJGPHONL;

	public Light PKNAHFFHCKO;

	[CompilerGenerated]
	private GameObject OCBALNKNFCE__BackingField;

	[CompilerGenerated]
	private GameObject JHIOBAACMKL__BackingField;

	[CompilerGenerated]
	private GameObject DNCLCAAMDME__BackingField;

	[CompilerGenerated]
	private SerializedLightProbes JCBBLDAGNGL__BackingField;

	private GameObject JKEGFOKPFEG;

	private CriSimpleVideoPlayer NHLEHOOEBII;

	private EGGCINDOCOF APEBFMFLNMH;

	private SceneGaussianBlur JDCGLENBKDM;

	private GameObject IAMFIMKNFHI;

	[CompilerGenerated]
	private Volume IINGMJBLHHL__BackingField;

	private GameObject OCMIBPIHLPM;

	private bool MHFBJAOGDHC;

	[CompilerGenerated]
	private PJOKNCHLJOE CNAGKCPFEFE__BackingField;

	[CompilerGenerated]
	private GameObject BANEFKLJCII__BackingField;

	[CompilerGenerated]
	private GameObject LHDNHEICBLP__BackingField;

	private int KDEGLMCLHJP;

	public KEFDPJLHFCE JKABFCMMLNO;

	private bool JHLKLMPEMBJ;

	private long NFCEANKJCJA;

	private LightProbes PDJJJLJLLLC;

	private static readonly int JIFEBAJMEEG = Animator.StringToHash("Tips");

	public GameObject EGAPBFEBONE;

	public Transform BCAOCAAKPIF;

	public Animator JDGEMDKBJJO;

	public Collider CNHLNJNMCAF;

	public GFButton HGGFHMAPNLB;

	public bool BJNHAFEBGFD;

	public bool NFPCBJLKFBL
	{
		[CompilerGenerated]
		get
		{
			return HGDNKENPPHI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HGDNKENPPHI__BackingField = value;
		}
	}

	public Scene GAIJCGKOOKH
	{
		[CompilerGenerated]
		get
		{
			return AFFFFNJLBNO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AFFFFNJLBNO__BackingField = value;
		}
	}

	public GameObject LCPGMEELPBN
	{
		[CompilerGenerated]
		get
		{
			return OCBALNKNFCE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OCBALNKNFCE__BackingField = value;
		}
	}

	public GameObject FLKDNHBDBIH
	{
		[CompilerGenerated]
		get
		{
			return JHIOBAACMKL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JHIOBAACMKL__BackingField = value;
		}
	}

	public GameObject JCPAMBBMAHG
	{
		[CompilerGenerated]
		get
		{
			return DNCLCAAMDME__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DNCLCAAMDME__BackingField = value;
		}
	}

	public SerializedLightProbes MEELODAOFLK
	{
		[CompilerGenerated]
		get
		{
			return JCBBLDAGNGL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JCBBLDAGNGL__BackingField = value;
		}
	}

	public Volume EHMDIDANIGG
	{
		[CompilerGenerated]
		get
		{
			return IINGMJBLHHL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IINGMJBLHHL__BackingField = value;
		}
	}

	public PJOKNCHLJOE NDILDICDOMC
	{
		[CompilerGenerated]
		get
		{
			return CNAGKCPFEFE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CNAGKCPFEFE__BackingField = value;
		}
	}

	public GameObject KFONEAKIICM
	{
		[CompilerGenerated]
		get
		{
			return BANEFKLJCII__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BANEFKLJCII__BackingField = value;
		}
	}

	public GameObject CKPAJNGHFNH
	{
		[CompilerGenerated]
		get
		{
			return LHDNHEICBLP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LHDNHEICBLP__BackingField = value;
		}
	}

	public void BLEDBPMJELC(bool DOPNDNCHIAB)
	{
		if (!(null == MHHHJGPHONL) && (!DOPNDNCHIAB || Singleton<FBMILMFLJFI>.Instance.OIFHJLCBDCL == OPAIOHOAACK.Barrack))
		{
			MHHHJGPHONL.SetActive(DOPNDNCHIAB);
		}
	}

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		JHLKLMPEMBJ = false;
		if (NFPCBJLKFBL.Equals(KGLHBNLBMMA))
		{
			if (KGLHBNLBMMA)
			{
				SceneManager.SetActiveScene(GAIJCGKOOKH);
			}
			BarrackHelper.JPLAOKPLEJF.INOFPJEPAJG(KGLHBNLBMMA);
			return;
		}
		NFPCBJLKFBL = KGLHBNLBMMA;
		if (KGLHBNLBMMA)
		{
			SceneManager.SetActiveScene(GAIJCGKOOKH);
		}
		else
		{
			CGBMGEDJEOK.GIHGGCIHBLK(30123);
			if (JKABFCMMLNO == KEFDPJLHFCE.Barrack)
			{
				BarrackHelper.JNODPEICECO.AGFOPPBGIAP();
			}
			else
			{
				CGBMGEDJEOK.GIHGGCIHBLK(30124);
			}
			BarrackHelper.JPLAOKPLEJF.DEJNBOGKFLG();
			DNOLCAHMFGJ();
		}
		GameObject[] rootGameObjects = GAIJCGKOOKH.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			if (null != gameObject)
			{
				gameObject.SetActive(KGLHBNLBMMA);
			}
			if (!KGLHBNLBMMA || !(gameObject.name == "_LightSetting"))
			{
				continue;
			}
			BarrackCharacterCameraCtrl barrackCharacterCameraCtrl = BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF;
			Light[] componentsInChildren = gameObject.GetComponentsInChildren<Light>();
			foreach (Light light in componentsInChildren)
			{
				if (light.name == "main_light")
				{
					if (barrackCharacterCameraCtrl != null)
					{
						barrackCharacterCameraCtrl.POICMICFKOE = light;
					}
					if (!MHFBJAOGDHC)
					{
						light.gameObject.GGIKAPJFCNL<RotationConstraint>();
						BarrackCharacterCameraCtrl.FGCKBAEJHIM = light.transform.eulerAngles;
						MHFBJAOGDHC = true;
					}
					break;
				}
			}
		}
		LKBIJJBKMIJ(KGLHBNLBMMA);
	}

	public void AGPHNBMJMLH()
	{
		if (NDILDICDOMC == null)
		{
			NNBNHLNDGJO();
		}
	}

	public override int CNPBKPOBKKB()
	{
		switch (KDEGLMCLHJP)
		{
		case 0:
			EEAFIPGBCNG();
			return 50;
		case 1:
		{
			bool flag = Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM == Singleton<AOBGNMCNGKP>.Instance.ICJHOLGBLHI;
			bool flag2 = Singleton<FBMILMFLJFI>.Instance.OIFHJLCBDCL == OPAIOHOAACK.Barrack;
			if (flag & flag2)
			{
				uint num = Singleton<AOBGNMCNGKP>.Instance.NPGNMGGGMNG();
				EOICOPLMKAL hFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
				BarrackHelper.JNODPEICECO.CDODJDILIDJ(hFFBNOLPGEK, (PAKFDMOIIFN BPHHALPPCME) =>
				{
					BPHHALPPCME.FJCKNDEFDKB(KGLHBNLBMMA: true);
					Singleton<AOBGNMCNGKP>.Instance.FPOLHIKDPCK();
					KDEGLMCLHJP++;
				});
			}
			else
			{
				KDEGLMCLHJP++;
			}
			return 70;
		}
		default:
			KDEGLMCLHJP = 0;
			return base.CNPBKPOBKKB();
		}
	}

	private void OOCBEOLMJNA()
	{
		if (NDILDICDOMC == null)
		{
			NDILDICDOMC = new PJOKNCHLJOE("Assets/ArtsResource/Scene/Aimo/04Aimo_Special_Void/04Aimo_Special_Void.unity", OHFDBPPNDNM: true);
			NDILDICDOMC.IBCFINMOFJL();
		}
		if (NDILDICDOMC.EJDNGDNKGOK())
		{
			NDILDICDOMC.OFFNLDOBFGP(new Vector3(0f, -1000f, 0f));
			KDEGLMCLHJP++;
		}
	}

	private void OKMHALBLPBJ(bool BPNAMLNEDMJ)
	{
		if (JHLKLMPEMBJ)
		{
			Singleton<AOBGNMCNGKP>.Instance.FPOLHIKDPCK();
		}
	}

	private void LKBIJJBKMIJ(bool KGLHBNLBMMA)
	{
		BarrackHelper.JPLAOKPLEJF.INOFPJEPAJG(KGLHBNLBMMA);
		BarrackHelper.JPLAOKPLEJF.LCHLCMBHFBA(KGLHBNLBMMA);
		BarrackHelper.JNODPEICECO.OEEGIHNKBGK(KGLHBNLBMMA);
		if (KGLHBNLBMMA)
		{
			HNPFEEOGIDC hNPFEEOGIDC = Singleton<KPAPOJAFCEN>.Instance.HNPFEEOGIDC;
			if (hNPFEEOGIDC == null)
			{
				Singleton<KPAPOJAFCEN>.Instance.KJBHIMGBIDN();
			}
			hNPFEEOGIDC?.ENGADFKMDHK();
			BarrackHelper.JNODPEICECO.INBOGLABGPL(OKMHALBLPBJ);
		}
		else
		{
			KAHFMCOGNKG(KGLHBNLBMMA: false);
		}
	}

	private void EEAFIPGBCNG()
	{
		if (null != JKEGFOKPFEG)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JKEGFOKPFEG);
		}
		KDEGLMCLHJP++;
	}

	public override void IDDOJLJBHFE()
	{
		base.IDDOJLJBHFE();
		EABKBIGJMEO(JDCGLENBKDM);
	}

	public void AJIIJPEMKEM(bool NMBFAHLNFFF)
	{
		NDILDICDOMC?.MHHAIEKFFEC(NMBFAHLNFFF);
		if (NMBFAHLNFFF)
		{
			if (NDILDICDOMC != null)
			{
				NDILDICDOMC.LOGDAMAAPGK = NFCEANKJCJA;
			}
			NDILDICDOMC?.HKAHLGJKLJF();
		}
		else
		{
			SceneManager.SetActiveScene(GAIJCGKOOKH);
			NDILDICDOMC?.JPJHAGAMBLF();
		}
	}

	public void NNBNHLNDGJO(Action JJKNCOLEFOO = null)
	{
		if (NDILDICDOMC == null)
		{
			NDILDICDOMC = new PJOKNCHLJOE("Assets/ArtsResource/Scene/Aimo/04Aimo_Special_Void/04Aimo_Special_Void.unity", OHFDBPPNDNM: true);
			NDILDICDOMC.IBCFINMOFJL(JJKNCOLEFOO);
		}
		else if (NDILDICDOMC.EJDNGDNKGOK())
		{
			JJKNCOLEFOO?.Invoke();
		}
		else if (NDILDICDOMC.CEGLHPJPGDC())
		{
			NDILDICDOMC.AAJAKPIHOGM(JJKNCOLEFOO);
		}
	}

	[CompilerGenerated]
	private void OEBANJAPHLA(PAKFDMOIIFN BPHHALPPCME)
	{
		BPHHALPPCME.FJCKNDEFDKB(KGLHBNLBMMA: true);
		Singleton<AOBGNMCNGKP>.Instance.FPOLHIKDPCK();
		KDEGLMCLHJP++;
	}

	public void DNOLCAHMFGJ()
	{
		NDILDICDOMC?.GCOIBHGFMOC();
		NDILDICDOMC = null;
	}

	protected override void GDFIIIIBNKO()
	{
		string name = DMLAAAJAFLL.IGCJFEMAFAG.Split(FOLNGIKNDAM.NPALCHGPCEG).FirstOrDefault();
		GAIJCGKOOKH = SceneManager.GetSceneByName(name);
		Scene activeScene = SceneManager.GetActiveScene();
		SceneManager.SetActiveScene(GAIJCGKOOKH);
		KFONEAKIICM = new GameObject("[BarrackModel Pool]");
		CKPAJNGHFNH = new GameObject("[Support]");
		new GameObject("[BarrackHelper]").AddComponent<BarrackHelper>();
		CKPAJNGHFNH.transform.eulerAngles = new Vector3(0f, 180f, 0f);
		OCMIBPIHLPM = Singleton<JIHMNDGPNMF>.Instance.ODLEAPGENCK("04aimo_Line_01");
		SceneManager.SetActiveScene(activeScene);
		GameObject[] rootGameObjects = GAIJCGKOOKH.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			switch (gameObject.name)
			{
			case "_ArtNode":
				GCMJDPMOHGA = gameObject;
				MEELODAOFLK = GCMJDPMOHGA.GetComponent<SerializedLightProbes>();
				if (MEELODAOFLK != null)
				{
					MEELODAOFLK.BBEBLHDCPCN(IMHJBDDPHGM);
					MEELODAOFLK.BBEBLHDCPCN(OPAIOHOAACK.BattlePass);
				}
				break;
			case "_LightSetting":
			{
				MHHHJGPHONL = gameObject;
				Transform transform = MHHHJGPHONL.transform.Find("_PostEffect");
				if (!(transform != null))
				{
					break;
				}
				IAMFIMKNFHI = transform.gameObject;
				Volume volume = (EHMDIDANIGG = IAMFIMKNFHI.GetComponent<Volume>());
				if (!(volume != null))
				{
					break;
				}
				foreach (VolumeComponent component2 in volume.profile.components)
				{
					if (component2 is SceneGaussianBlur jDCGLENBKDM)
					{
						JDCGLENBKDM = jDCGLENBKDM;
					}
				}
				break;
			}
			}
		}
		if (MHHHJGPHONL != null)
		{
			LCPGMEELPBN = MHHHJGPHONL.transform.Find("Rotate_Light/lgt_zhuangbeishi/Fog_Position_zhengbeishi").gameObject;
			FLKDNHBDBIH = MHHHJGPHONL.transform.Find("Rotate_Light/lgt_anquanbiandui_bunengshan/Fog_Position_anqubiandui").gameObject;
			PKNAHFFHCKO = MHHHJGPHONL.transform.Find("Rotate_Light/main_light").GetComponent<Light>();
			JCPAMBBMAHG = MHHHJGPHONL.transform.Find("Rotate_Light/fog_Point Light").gameObject;
		}
		KAHFMCOGNKG(KGLHBNLBMMA: false);
		NFPCBJLKFBL = true;
		DHEEPDDFIEI(KGLHBNLBMMA: false);
	}

	public void LLPEKMCICAJ(bool NMBFAHLNFFF)
	{
		MHHHJGPHONL?.SetActive(NMBFAHLNFFF);
	}

	public override void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		FCHGPGONDMM(KGLHBNLBMMA, KEFDPJLHFCE.Barrack);
	}

	public override void IEHELNOGDLE(uint OFCGONAHHGK = 0u)
	{
		base.IEHELNOGDLE(OFCGONAHHGK);
		SceneManager.SetActiveScene(GAIJCGKOOKH);
		BarrackHelper.JPDJAOLLJPE.JGILMGLBKIK(HBEMDBMDAOB: true);
		uint gLMHFKJLMDP = Singleton<AOBGNMCNGKP>.Instance.NPGNMGGGMNG();
		Singleton<EBENCENPCAO>.Instance.PCOBCCKECOO(gLMHFKJLMDP);
		EGAPBFEBONE.KJKHOEOBEPE(JLDANEKNAAH: false);
		Singleton<GGMNGOPDEGJ>.Instance.ODPBIIOOGJG(IMHJBDDPHGM);
		BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.JMALAHJDJCK(DOPNDNCHIAB: false);
		BarrackHelper.JNODPEICECO.NEAKPCGMBJB();
	}

	public void KAHFMCOGNKG(bool KGLHBNLBMMA)
	{
		if ((bool)OCMIBPIHLPM)
		{
			OCMIBPIHLPM.gameObject.SetActive(KGLHBNLBMMA);
		}
	}

	public void PICFINAEPOI(KEFDPJLHFCE IHDOLLGDFEG)
	{
		GameObject gameObject = null;
		switch (IHDOLLGDFEG)
		{
		case KEFDPJLHFCE.Barrack:
			gameObject = LCPGMEELPBN;
			break;
		case KEFDPJLHFCE.DarkZoneTeam:
			gameObject = FLKDNHBDBIH;
			break;
		}
		if (gameObject != null)
		{
			JCPAMBBMAHG.transform.position = gameObject.transform.position;
		}
	}

	public void CKOAPLCJGHH(long EFGNEKBGPIA)
	{
		NFCEANKJCJA = EFGNEKBGPIA;
	}

	public override void DKJLAHHEPNA(float IMBDBDFDNLH)
	{
		base.DKJLAHHEPNA(IMBDBDFDNLH);
		NADNHMPLMBJ(JDCGLENBKDM, IAMFIMKNFHI, IMBDBDFDNLH);
	}

	public void PHBFCOPIAIJ()
	{
		if (null == KFONEAKIICM)
		{
			return;
		}
		BCAOCAAKPIF = KFONEAKIICM.transform.Find("ChrPowerUpPanelV3_Visual_Mesh(Clone)");
		if (!(null == BCAOCAAKPIF))
		{
			GameObject gameObject = BCAOCAAKPIF.Find("GrpEffectNum/Root").gameObject;
			JDGEMDKBJJO = gameObject.GetComponent<Animator>();
			BJNHAFEBGFD = true;
			if (gameObject.GetComponent<BoxCollider>().enabled)
			{
				JDGEMDKBJJO.ResetTrigger(JIFEBAJMEEG);
				JDGEMDKBJJO.SetTrigger(JIFEBAJMEEG);
			}
		}
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(OCMIBPIHLPM);
		if (null != JKEGFOKPFEG)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JKEGFOKPFEG);
		}
		NDILDICDOMC?.GCOIBHGFMOC();
		NDILDICDOMC = null;
		BarrackHelper.JNODPEICECO?.MOKMENFIJFE();
		BarrackHelper.IMEHFOJFKKB.GCOIBHGFMOC();
		Singleton<KELJMBAIJAC>.Instance.GCOIBHGFMOC();
		MHFBJAOGDHC = false;
	}

	public GameObject LDHEOCEAGAL()
	{
		return JKEGFOKPFEG;
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA, KEFDPJLHFCE JKABFCMMLNO)
	{
		BarrackHelper.JNODPEICECO.ALFGLEAFFCL(KGLHBNLBMMA && JKABFCMMLNO == KEFDPJLHFCE.Barrack);
		base.FCHGPGONDMM(KGLHBNLBMMA);
		this.JKABFCMMLNO = JKABFCMMLNO;
		if (NFPCBJLKFBL)
		{
			JPNOPJHMLHB jPNOPJHMLHB = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB as JPNOPJHMLHB;
			BarrackHelper.GMOEDEAPDJM.KFONEAKIICM.SetActive(JKABFCMMLNO == KEFDPJLHFCE.Barrack);
			BarrackHelper.GMOEDEAPDJM.CKPAJNGHFNH.SetActive(JKABFCMMLNO == KEFDPJLHFCE.Support);
			switch (JKABFCMMLNO)
			{
			case KEFDPJLHFCE.Barrack:
				if (Singleton<FBMILMFLJFI>.Instance.OIFHJLCBDCL == OPAIOHOAACK.HallScene)
				{
					jPNOPJHMLHB?.IEHELNOGDLE();
				}
				break;
			default:
				jPNOPJHMLHB?.IEHELNOGDLE();
				jPNOPJHMLHB?.FCHGPGONDMM(KGLHBNLBMMA: false);
				jPNOPJHMLHB?.EBMGPLEJGEA(NMBFAHLNFFF: false);
				BarrackHelper.JPLAOKPLEJF.INOFPJEPAJG(NMBFAHLNFFF: false);
				BarrackHelper.GMOEDEAPDJM.MEELODAOFLK?.BBEBLHDCPCN(OPAIOHOAACK.Barrack);
				break;
			case KEFDPJLHFCE.Support:
				break;
			}
			BarrackHelper.GMOEDEAPDJM.PICFINAEPOI(JKABFCMMLNO);
		}
		Singleton<KOOODOBOGBA>.Instance.OLDLEGJCIOM(KGLHBNLBMMA && JKABFCMMLNO == KEFDPJLHFCE.DarkZoneTeam);
	}

	protected override void JBPBAPGOBFD(bool NECKPKCEBJM)
	{
		if (NECKPKCEBJM)
		{
			BarrackHelper.JNODPEICECO.ALFGLEAFFCL(DOPNDNCHIAB: false);
			JHLKLMPEMBJ = true;
			Singleton<AOBGNMCNGKP>.Instance.FPOLHIKDPCK();
		}
	}
}
