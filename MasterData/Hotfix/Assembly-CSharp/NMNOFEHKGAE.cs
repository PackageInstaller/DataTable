using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using Framework.Model;
using SkillTimeline;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class NMNOFEHKGAE : Singleton<NMNOFEHKGAE>
{
	private uint IAILEOGEMGE;

	private uint EICKOKPLAJM;

	private OOEDOMCFFAM OKOHJMONMDH;

	private GameObject LJMIIGNOPLL;

	private GameObject DODPJEMCNOO;

	private GameObject JFBLHAEAFBO;

	private PlayableDirector MICELBGCGHP;

	private LHJGFCDLCFA APNGHMGDBKA;

	private PlayableDirector EFNDAKEGJKM;

	public PJOKNCHLJOE DFIHEDGHOIM;

	private Action LJFHMADOJIK;

	private Scene FLKNNILHGJI;

	private GameObject LGGLHIJIIMP;

	private List<Light> EJGPOMIEEPH = new List<Light>();

	private CinemachineBrain DEGCKALHDMN;

	private bool AJFOPBEKJPA;

	private bool LGBFONBAFJA;

	private Camera.GateFitMode ONFOENHPHAL;

	private Camera AABEEMMEOOG;

	private List<Camera> LLIPFCLDALM = new List<Camera>();

	public bool GCKEKIHDCJN
	{
		get
		{
			if (!AJFOPBEKJPA)
			{
				return EFNDAKEGJKM != null;
			}
			return true;
		}
	}

	public void CBFJKKCOHHG(uint IAILEOGEMGE, uint EICKOKPLAJM, Action JBCIKPBJPNI = null)
	{
		if (!AJFOPBEKJPA && !(EFNDAKEGJKM != null))
		{
			OKOHJMONMDH = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(IAILEOGEMGE);
			if (OKOHJMONMDH != null)
			{
				AJFOPBEKJPA = true;
				this.IAILEOGEMGE = IAILEOGEMGE;
				this.EICKOKPLAJM = EICKOKPLAJM;
				Singleton<MBHDLHCPHHN>.Instance.GNMKNEAOFMB(FMDHHEJLPML: true);
				LJFHMADOJIK = JBCIKPBJPNI;
				BIFOPKDGOEP();
				KFPNBOONLLI();
			}
		}
	}

	[CompilerGenerated]
	private void KLEJFLBJFAP()
	{
		FLKNNILHGJI = SceneManager.GetActiveScene();
		List<GameObject> list = new List<GameObject>();
		FLKNNILHGJI.GetRootGameObjects(list);
		EJGPOMIEEPH.Clear();
		LGGLHIJIIMP = null;
		foreach (GameObject item in list)
		{
			if (LGGLHIJIIMP == null && item.name == "_LightSetting")
			{
				LGGLHIJIIMP = item;
				LGGLHIJIIMP.SetActive(value: false);
			}
			Light[] componentsInChildren = item.GetComponentsInChildren<Light>(includeInactive: false);
			if (componentsInChildren == null)
			{
				continue;
			}
			Light[] array = componentsInChildren;
			foreach (Light light in array)
			{
				if (light.enabled)
				{
					light.enabled = false;
					EJGPOMIEEPH.Add(light);
				}
			}
		}
		DFIHEDGHOIM.OFFNLDOBFGP(new Vector3(0f, -1000f, 0f));
		DFIHEDGHOIM.MHHAIEKFFEC(NMBFAHLNFFF: true);
		DFIHEDGHOIM.LOGDAMAAPGK = OKOHJMONMDH.DHHOFLAJEIH;
		DFIHEDGHOIM.HKAHLGJKLJF();
		uint num = OKOHJMONMDH.DHHOFLAJEIH;
		HBNAENDIDKG hBNAENDIDKG = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(num).HBEGGIDJPLC;
		uint mFEDIPDEJIO = JJIHCAPFEHO.NJGGFEKFFDH(Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(OKOHJMONMDH.AHIMLLJCLLP)?.MIGNINMBJFH ?? 0);
		LJMIIGNOPLL = Singleton<GLMEJIBLAKL>.Instance.MGHBIHNFAHG(hBNAENDIDKG.BJHIGAPDGBP, EICKOKPLAJM, 0u, BPPFPFPHPLB: true, OKOHJMONMDH, 0u, EHPOKFBPGMB: true, (int)mFEDIPDEJIO);
		HAFCFMEDFKB fJOHFBDLKDH = new HAFCFMEDFKB
		{
			NLCJHAFHLMG = IAILEOGEMGE
		};
		JFBLHAEAFBO = Singleton<BPKKMBMFOFD>.Instance.FMIIAEFOBBB(fJOHFBDLKDH, FFCKJDNJJJE: false, 0L);
		if (JFBLHAEAFBO != null)
		{
			JFBLHAEAFBO.SetActive(value: false);
			EFNDAKEGJKM = JFBLHAEAFBO.GetComponentInChildren<PlayableDirector>(includeInactive: true);
			if (EFNDAKEGJKM != null)
			{
				SkillTimelineBehaviour.DPBACHHFKKE(EFNDAKEGJKM.gameObject, LJMIIGNOPLL);
			}
			string eEOJANDGDGI = JJIHCAPFEHO.GMIIOPPJHPB(IAILEOGEMGE, num);
			FEBFGMODJPK.PIENFOLEJNE(EFNDAKEGJKM, INMDNCGCLFP, eEOJANDGDGI, GLHCPBIHJAF: true, OKOHJMONMDH.AHIMLLJCLLP, hBNAENDIDKG.EHEMNOHPNOM);
		}
	}

	private void BIFOPKDGOEP()
	{
		DODPJEMCNOO = Singleton<JIHMNDGPNMF>.Instance.LLFCEAMCMLE("UltraSkillMaskTimeline");
		if (DODPJEMCNOO != null)
		{
			MICELBGCGHP = DODPJEMCNOO.GetComponent<PlayableDirector>();
			APNGHMGDBKA = new LHJGFCDLCFA(MICELBGCGHP);
			APNGHMGDBKA.FPNPPHIPMGF(NMBFAHLNFFF: true);
			DODPJEMCNOO.GGIKAPJFCNL<GFGamepadUltraSkillMaskTimeline>();
		}
	}

	private void INMDNCGCLFP()
	{
		Animator component = LJMIIGNOPLL.GetComponent<Animator>();
		if (component != null && !FEBFGMODJPK.MBGPIAIBCJA(EFNDAKEGJKM, component, "Character_Unique"))
		{
			Debug.LogError("演出Timeline" + EFNDAKEGJKM.gameObject.name + "里没有找到名为Character_Unique的轨道！", EFNDAKEGJKM);
		}
		ModelLgpBehaviour componentInChildren = LJMIIGNOPLL.GetComponentInChildren<ModelLgpBehaviour>(includeInactive: true);
		if (componentInChildren != null)
		{
			FEBFGMODJPK.MBGPIAIBCJA(EFNDAKEGJKM, componentInChildren);
		}
		FEBFGMODJPK.MBAGHKDEMIK(EFNDAKEGJKM, component.gameObject);
		GFAimIK component2 = LJMIIGNOPLL.GetComponent<GFAimIK>();
		if (component2 != null)
		{
			component2.enabled = false;
		}
		Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.Default).MBGOMCFGBGF(0f);
		GMGBEMGBALK.EAOPHKOBHBM lCHDHKPOFMB = new GMGBEMGBALK.EAOPHKOBHBM(GMGBEMGBALK.AGFDCMAILDC.CloseUpPerformance, () =>
		{
			MICELBGCGHP.time = EFNDAKEGJKM.duration;
			MICELBGCGHP.Evaluate();
			EFNDAKEGJKM.Stop();
			CGBMGEDJEOK.GIHGGCIHBLK(30122);
		});
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGachaSkipPanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		RandomEmotionCtrl componentInChildren2 = LJMIIGNOPLL.GetComponentInChildren<RandomEmotionCtrl>();
		if (componentInChildren2 != null)
		{
			componentInChildren2.FANBMNGPLKC();
		}
		JFBLHAEAFBO.SetActive(value: true);
		EFNDAKEGJKM.Play();
		EFNDAKEGJKM.stopped += JIGDBMDDGGP;
		AABEEMMEOOG = JFBLHAEAFBO.GetComponentInChildren<Camera>();
		if ((bool)AABEEMMEOOG)
		{
			LGBFONBAFJA = AABEEMMEOOG.usePhysicalProperties;
			ONFOENHPHAL = AABEEMMEOOG.gateFit;
			AABEEMMEOOG.usePhysicalProperties = true;
			AABEEMMEOOG.gateFit = Camera.GateFitMode.Horizontal;
		}
		CBECJCMFHIB(APNGHMGDBKA, EFNDAKEGJKM.duration + 0.699999988079071);
		APNGHMGDBKA.FPNPPHIPMGF(NMBFAHLNFFF: true);
		APNGHMGDBKA.PADJHECFOCO();
		APNGHMGDBKA.NNANHFAGKBI(0.0001f);
		MICELBGCGHP.stopped += JFPBGAGALMJ;
		Vector3 position = new Vector3(0f, (float)LKPKEOCIFAI.CAHFMCNKGKL.NBONCABLKHG, 0f);
		LJMIIGNOPLL.transform.position = position;
		LJMIIGNOPLL.transform.forward = Vector3.forward;
		Transform transform = EFNDAKEGJKM.transform;
		transform.position = position;
		transform.forward = Vector3.forward;
		Camera componentInChildren3 = JFBLHAEAFBO.GetComponentInChildren<Camera>();
		LLIPFCLDALM.Clear();
		GameObject[] array = GameObject.FindGameObjectsWithTag("MainCamera");
		for (int num = 0; num < array.Length; num++)
		{
			Camera component3 = array[num].GetComponent<Camera>();
			if (component3 != null && component3 != componentInChildren3 && component3.enabled)
			{
				component3.enabled = false;
				LLIPFCLDALM.Add(component3);
			}
		}
		componentInChildren3.enabled = true;
		UniversalAdditionalCameraData component4 = componentInChildren3.GetComponent<UniversalAdditionalCameraData>();
		if (component4 != null)
		{
			component4.SetRenderer(2);
		}
		CinemachineVirtualCamera component5 = componentInChildren3.gameObject.GetComponent<CinemachineVirtualCamera>();
		if (component5 != null)
		{
			component5.enabled = false;
		}
	}

	private void CBECJCMFHIB(DPKOBKNGIFK DGHDEHALJAN, double MKLGCENPBKL)
	{
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (2 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0013: Stack underflow*/ > 7)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0014: Stack underflow*/% /*Error near IL_0014: Stack underflow*/;
		/*Error near IL_0014: Unknown opcode: 0xFE6F*/;
	}

	private void JFPBGAGALMJ(PlayableDirector BPNAMLNEDMJ)
	{
		Singleton<MBHDLHCPHHN>.Instance.GNMKNEAOFMB(FMDHHEJLPML: true);
		Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.Default).MBGOMCFGBGF(1f);
		NCLIFGJMABN.HEKEEKLOMHG();
		MICELBGCGHP.stopped -= JFPBGAGALMJ;
		APNGHMGDBKA.FPNPPHIPMGF(NMBFAHLNFFF: false);
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(DODPJEMCNOO);
		MICELBGCGHP = null;
		APNGHMGDBKA = null;
		DODPJEMCNOO = null;
		Singleton<MBHDLHCPHHN>.Instance.GNMKNEAOFMB(FMDHHEJLPML: true);
		AJFOPBEKJPA = false;
	}

	[CompilerGenerated]
	private void ONIDLBBAFJK()
	{
		MICELBGCGHP.time = EFNDAKEGJKM.duration;
		MICELBGCGHP.Evaluate();
		EFNDAKEGJKM.Stop();
		CGBMGEDJEOK.GIHGGCIHBLK(30122);
	}

	private void JIGDBMDDGGP(PlayableDirector BPNAMLNEDMJ)
	{
		foreach (Camera item in LLIPFCLDALM)
		{
			item.enabled = true;
		}
		LLIPFCLDALM.Clear();
		if ((bool)AABEEMMEOOG)
		{
			AABEEMMEOOG.usePhysicalProperties = LGBFONBAFJA;
			AABEEMMEOOG.gateFit = ONFOENHPHAL;
		}
		Singleton<MBHDLHCPHHN>.Instance.GNMKNEAOFMB(FMDHHEJLPML: false);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGachaSkipPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		Singleton<GLMEJIBLAKL>.Instance.GENJAPLEAPK(LJMIIGNOPLL);
		EFNDAKEGJKM.stopped -= JIGDBMDDGGP;
		JFBLHAEAFBO.SetActive(value: false);
		Singleton<BPKKMBMFOFD>.Instance.NPLJHENCKBG(JFBLHAEAFBO);
		EFNDAKEGJKM = null;
		if (LGGLHIJIIMP != null)
		{
			LGGLHIJIIMP.SetActive(value: true);
			LGGLHIJIIMP = null;
		}
		foreach (Light item2 in EJGPOMIEEPH)
		{
			item2.enabled = true;
		}
		if (DFIHEDGHOIM != null)
		{
			DFIHEDGHOIM.JPJHAGAMBLF();
			DFIHEDGHOIM.GCOIBHGFMOC();
			SceneManager.SetActiveScene(FLKNNILHGJI);
			DFIHEDGHOIM = null;
		}
		if (DEGCKALHDMN != null)
		{
			DEGCKALHDMN.enabled = true;
			DEGCKALHDMN = null;
		}
		if (LJFHMADOJIK != null)
		{
			LJFHMADOJIK();
			LJFHMADOJIK = null;
		}
	}

	private void KFPNBOONLLI()
	{
		if (DFIHEDGHOIM != null)
		{
			return;
		}
		DFIHEDGHOIM = new PJOKNCHLJOE("Assets/ArtsResource/Scene/Aimo/04Aimo_Special_Void/04Aimo_Special_Void.unity", OHFDBPPNDNM: true);
		DFIHEDGHOIM.IBCFINMOFJL(() =>
		{
			FLKNNILHGJI = SceneManager.GetActiveScene();
			List<GameObject> list = new List<GameObject>();
			FLKNNILHGJI.GetRootGameObjects(list);
			EJGPOMIEEPH.Clear();
			LGGLHIJIIMP = null;
			foreach (GameObject item in list)
			{
				if (LGGLHIJIIMP == null && item.name == "_LightSetting")
				{
					LGGLHIJIIMP = item;
					LGGLHIJIIMP.SetActive(value: false);
				}
				Light[] componentsInChildren = item.GetComponentsInChildren<Light>(includeInactive: false);
				if (componentsInChildren != null)
				{
					Light[] array = componentsInChildren;
					foreach (Light light in array)
					{
						if (light.enabled)
						{
							light.enabled = false;
							EJGPOMIEEPH.Add(light);
						}
					}
				}
			}
			DFIHEDGHOIM.OFFNLDOBFGP(new Vector3(0f, -1000f, 0f));
			DFIHEDGHOIM.MHHAIEKFFEC(NMBFAHLNFFF: true);
			DFIHEDGHOIM.LOGDAMAAPGK = OKOHJMONMDH.DHHOFLAJEIH;
			DFIHEDGHOIM.HKAHLGJKLJF();
			uint num = OKOHJMONMDH.DHHOFLAJEIH;
			HBNAENDIDKG hBNAENDIDKG = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(num).HBEGGIDJPLC;
			uint mFEDIPDEJIO = JJIHCAPFEHO.NJGGFEKFFDH(Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(OKOHJMONMDH.AHIMLLJCLLP)?.MIGNINMBJFH ?? 0);
			LJMIIGNOPLL = Singleton<GLMEJIBLAKL>.Instance.MGHBIHNFAHG(hBNAENDIDKG.BJHIGAPDGBP, EICKOKPLAJM, 0u, BPPFPFPHPLB: true, OKOHJMONMDH, 0u, EHPOKFBPGMB: true, (int)mFEDIPDEJIO);
			HAFCFMEDFKB fJOHFBDLKDH = new HAFCFMEDFKB
			{
				NLCJHAFHLMG = IAILEOGEMGE
			};
			JFBLHAEAFBO = Singleton<BPKKMBMFOFD>.Instance.FMIIAEFOBBB(fJOHFBDLKDH, FFCKJDNJJJE: false, 0L);
			if (JFBLHAEAFBO != null)
			{
				JFBLHAEAFBO.SetActive(value: false);
				EFNDAKEGJKM = JFBLHAEAFBO.GetComponentInChildren<PlayableDirector>(includeInactive: true);
				if (EFNDAKEGJKM != null)
				{
					SkillTimelineBehaviour.DPBACHHFKKE(EFNDAKEGJKM.gameObject, LJMIIGNOPLL);
				}
				string eEOJANDGDGI = JJIHCAPFEHO.GMIIOPPJHPB(IAILEOGEMGE, num);
				FEBFGMODJPK.PIENFOLEJNE(EFNDAKEGJKM, INMDNCGCLFP, eEOJANDGDGI, GLHCPBIHJAF: true, OKOHJMONMDH.AHIMLLJCLLP, hBNAENDIDKG.EHEMNOHPNOM);
			}
		});
	}
}
