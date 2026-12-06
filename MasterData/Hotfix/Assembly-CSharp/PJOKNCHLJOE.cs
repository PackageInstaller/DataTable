using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using PlanarReflections3;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class PJOKNCHLJOE
{
	private static Dictionary<Scene, int> PBNMKOCAMFO = new Dictionary<Scene, int>();

	private Scene GMOCPJGDIFN;

	private List<GameObject> IABJFEHMKOB = new List<GameObject>();

	private GameObject GBIGBOCAAGN;

	private GameObject HFMIBCDLNOE;

	private GameObject MJAGMMMCNLI;

	private PlanarReflectionsRenderer BCMCOGEPNHL;

	private PlanarReflectionsCaster DEFAPOEDHLB;

	private bool NJGKICPJIHN;

	private bool MFKJPPDANFP;

	private bool CPACJJKDDPK;

	private BMPEMEFFIAJ OECNAIJNGDM;

	private Action OAMAANHCCLD;

	private string IGCJFEMAFAG;

	[CompilerGenerated]
	private long OBNBCOJEHOD__BackingField;

	private LightProbes PDJJJLJLLLC;

	private float PEFFAIJILAG = -1f;

	private int DEPEHDBBGGK = -2;

	public long LOGDAMAAPGK
	{
		[CompilerGenerated]
		get
		{
			return OBNBCOJEHOD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OBNBCOJEHOD__BackingField = value;
		}
	}

	public bool CEGLHPJPGDC()
	{
		return MFKJPPDANFP;
	}

	private void KJOOGGDPLKI()
	{
		GameObject[] rootGameObjects = GMOCPJGDIFN.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			string name = gameObject.name;
			if (!(name == "_ArtNode"))
			{
				if (name == "_LightSetting")
				{
					HFMIBCDLNOE = gameObject;
				}
				else
				{
					IABJFEHMKOB.Add(gameObject);
				}
			}
			else
			{
				GBIGBOCAAGN = gameObject;
			}
		}
		if (GBIGBOCAAGN != null)
		{
			BCMCOGEPNHL = GBIGBOCAAGN.GetComponentInChildren<PlanarReflectionsRenderer>();
			DEFAPOEDHLB = GBIGBOCAAGN.GetComponentInChildren<PlanarReflectionsCaster>();
		}
		MHHAIEKFFEC(NMBFAHLNFFF: false);
	}

	public bool EJDNGDNKGOK()
	{
		return NJGKICPJIHN;
	}

	public void JPJHAGAMBLF()
	{
		if (PDJJJLJLLLC != null)
		{
			LightmapSettings.lightProbes = PDJJJLJLLLC;
		}
		if (PEFFAIJILAG != -1f)
		{
			FAACJNEEKPB.EJEGKPANDLI(PEFFAIJILAG);
		}
		UniversalAdditionalCameraData universalAdditionalCameraData = Camera.main?.GetComponent<UniversalAdditionalCameraData>();
		if (universalAdditionalCameraData != null && DEPEHDBBGGK >= -1)
		{
			universalAdditionalCameraData.SetRenderer(DEPEHDBBGGK);
		}
		LOGDAMAAPGK = 0L;
	}

	public void AAJAKPIHOGM(Action PJOEPJLIBJB)
	{
		OAMAANHCCLD = (Action)Delegate.Combine(OAMAANHCCLD, PJOEPJLIBJB);
	}

	public void IBCFINMOFJL(Action JJKNCOLEFOO = null)
	{
		MFKJPPDANFP = true;
		NJGKICPJIHN = false;
		CPACJJKDDPK = false;
		OAMAANHCCLD = JJKNCOLEFOO;
		KKOJCGCFJPP(OECNAIJNGDM);
	}

	private void LGKIEPPIJJA()
	{
		NJGKICPJIHN = true;
		MFKJPPDANFP = false;
		if (!(GMOCPJGDIFN == default(Scene)))
		{
			if (PBNMKOCAMFO.ContainsKey(GMOCPJGDIFN))
			{
				PBNMKOCAMFO.get_Item(GMOCPJGDIFN)++;
			}
			else
			{
				PBNMKOCAMFO.Add(GMOCPJGDIFN, 1);
			}
			if (CPACJJKDDPK)
			{
				GCOIBHGFMOC();
				return;
			}
			KJOOGGDPLKI();
			OAMAANHCCLD?.Invoke();
		}
	}

	public void HKAHLGJKLJF()
	{
		LightProbes pDJJJLJLLLC = PDJJJLJLLLC;
		if (LightmapSettings.lightProbes != null)
		{
			PDJJJLJLLLC = UnityEngine.Object.Instantiate(LightmapSettings.lightProbes);
			LightmapSettings.lightProbes = null;
		}
		if (pDJJJLJLLLC != null)
		{
			UnityEngine.Object.Destroy(pDJJJLJLLLC);
		}
		SceneManager.SetActiveScene(GMOCPJGDIFN);
		PEFFAIJILAG = FAACJNEEKPB.FGPAGJDCKDG();
		uint num = 20u;
		if (LOGDAMAAPGK != 0L)
		{
			HBNAENDIDKG dataById = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(LOGDAMAAPGK);
			if (dataById != null)
			{
				uint num2 = dataById.JPDPPELEEBB;
				if (num2 != 0)
				{
					num = num2;
				}
			}
		}
		FAACJNEEKPB.EJEGKPANDLI(num);
		UniversalAdditionalCameraData universalAdditionalCameraData = Camera.main?.GetComponent<UniversalAdditionalCameraData>();
		if (universalAdditionalCameraData != null)
		{
			DEPEHDBBGGK = universalAdditionalCameraData.GetRenderer();
			universalAdditionalCameraData.SetRenderer(2);
		}
	}

	public void GCOIBHGFMOC()
	{
		CPACJJKDDPK = true;
		if (GMOCPJGDIFN == default(Scene))
		{
			return;
		}
		if (PBNMKOCAMFO.ContainsKey(GMOCPJGDIFN))
		{
			PBNMKOCAMFO.get_Item(GMOCPJGDIFN)--;
			if (PBNMKOCAMFO.get_Item(GMOCPJGDIFN) > 0)
			{
				MHHAIEKFFEC(NMBFAHLNFFF: false);
				return;
			}
			PBNMKOCAMFO.Remove(GMOCPJGDIFN);
		}
		if (PDJJJLJLLLC != null)
		{
			UnityEngine.Object.Destroy(PDJJJLJLLLC);
		}
		SceneManager.UnloadSceneAsync(GMOCPJGDIFN);
		if (Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(OECNAIJNGDM.JFALKJFCCDE))
		{
			Singleton<AHLDGDCHIPA>.Instance.CEFACMAMGJM(OECNAIJNGDM.JFALKJFCCDE);
		}
		LOGDAMAAPGK = 0L;
	}

	public void OFFNLDOBFGP(Vector3 HIBJHKBGELE)
	{
	}

	[CompilerGenerated]
	private void KGANJAICEDB(object BPNAMLNEDMJ)
	{
		GMOCPJGDIFN = SceneManager.GetSceneByName(IGCJFEMAFAG);
		LGKIEPPIJJA();
	}

	public PJOKNCHLJOE(string KBHLJDGLNMJ, bool OHFDBPPNDNM = false)
	{
		OECNAIJNGDM = new BMPEMEFFIAJ(KBHLJDGLNMJ, GetType(), OHFDBPPNDNM);
	}

	public void MHHAIEKFFEC(bool NMBFAHLNFFF)
	{
		foreach (GameObject item in IABJFEHMKOB)
		{
			item.SetActive(NMBFAHLNFFF);
		}
		GBIGBOCAAGN?.SetActive(NMBFAHLNFFF);
		HFMIBCDLNOE?.SetActive(NMBFAHLNFFF);
		if (BCMCOGEPNHL != null)
		{
			BCMCOGEPNHL.enabled = NMBFAHLNFFF;
		}
		if (DEFAPOEDHLB != null)
		{
			DEFAPOEDHLB.enabled = NMBFAHLNFFF;
		}
	}

	private void KKOJCGCFJPP(BMPEMEFFIAJ ODIPPHPCNNO)
	{
		IGCJFEMAFAG = OECNAIJNGDM.JFALKJFCCDE.Split(FOLNGIKNDAM.CKOIMEADDLI).Last().Split(FOLNGIKNDAM.NPALCHGPCEG)
			.FirstOrDefault();
		GMOCPJGDIFN = SceneManager.GetSceneByName(IGCJFEMAFAG);
		if (GMOCPJGDIFN == default(Scene))
		{
			Singleton<AHLDGDCHIPA>.Instance.IGPEACJJBBH(ODIPPHPCNNO.JFALKJFCCDE, LoadSceneMode.Additive, ODIPPHPCNNO, null, (object BPNAMLNEDMJ) =>
			{
				GMOCPJGDIFN = SceneManager.GetSceneByName(IGCJFEMAFAG);
				LGKIEPPIJJA();
			});
		}
		else
		{
			LGKIEPPIJJA();
		}
	}
}
