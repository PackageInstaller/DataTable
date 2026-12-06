using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using PlanarReflections3;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GKHFEFCCHHP
{
	private string BJGGKNGPEKD = "Sfx_Remoulding_Pattern_Scene_Defense_Born.prefab";

	private string FLFBENDCOAH = "Sfx_Remoulding_Pattern_Scene_Defense_Die.prefab";

	private string GDNNOFGKCKB = "Sfx_Remoulding_Pattern_Scene_Pioneer_Born.prefab";

	private string POKINAPBMIB = "Sfx_Remoulding_Pattern_Scene_Pioneer_Die.prefab";

	private string NMOJAILKDKL = "Sfx_Remoulding_Pattern_Scene_Support_Born.prefab";

	private string KBJDDAAHMNJ = "Sfx_Remoulding_Pattern_Scene_Support_Die.prefab";

	private string HDNIAJEMHDK = "Sfx_Remoulding_Pattern_Scene_Power_Born.prefab";

	private string DMIEMGPAPOC = "Sfx_Remoulding_Pattern_Scene_Power_Die.prefab";

	private const string JFLGENJKDEF = "Assets/ArtsResource/Effect/Effect_sum/Scene/";

	private Dictionary<(uint, bool), GameObject> FFBLHFJALAK = new Dictionary<(uint, bool), GameObject>();

	private Scene CJEJHGMDPPD;

	private List<GameObject> IABJFEHMKOB = new List<GameObject>();

	private GameObject GBIGBOCAAGN;

	private GameObject HFMIBCDLNOE;

	private GameObject MJAGMMMCNLI;

	private PlanarReflectionsRenderer BCMCOGEPNHL;

	private PlanarReflectionsCaster DEFAPOEDHLB;

	private bool NJGKICPJIHN;

	private bool MFKJPPDANFP;

	private BMPEMEFFIAJ OECNAIJNGDM;

	private Action OAMAANHCCLD;

	private bool CPACJJKDDPK;

	private Animator IGKFJFBOECO;

	private LightProbes PDJJJLJLLLC;

	private float PEFFAIJILAG = -1f;

	private GameObject MEHMPLALCNH;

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
		SceneManager.SetActiveScene(CJEJHGMDPPD);
		PEFFAIJILAG = FAACJNEEKPB.FGPAGJDCKDG();
		FAACJNEEKPB.EJEGKPANDLI(20f);
	}

	public bool CEGLHPJPGDC()
	{
		return MFKJPPDANFP;
	}

	public void IBCFINMOFJL(Action JJKNCOLEFOO = null)
	{
		MFKJPPDANFP = true;
		OAMAANHCCLD = JJKNCOLEFOO;
		KKOJCGCFJPP(OECNAIJNGDM);
	}

	public void AAJAKPIHOGM(Action PJOEPJLIBJB)
	{
		OAMAANHCCLD = (Action)Delegate.Combine(OAMAANHCCLD, PJOEPJLIBJB);
	}

	private void CEFACMAMGJM()
	{
		if (NJGKICPJIHN)
		{
			SceneManager.UnloadSceneAsync(CJEJHGMDPPD);
			if (Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(OECNAIJNGDM.JFALKJFCCDE))
			{
				Singleton<AHLDGDCHIPA>.Instance.CEFACMAMGJM(OECNAIJNGDM.JFALKJFCCDE);
			}
		}
	}

	public void ONGDFAJJECC(uint PAPJDGEPNMB, uint GMNBFGOKNLO)
	{
		if (MEHMPLALCNH != null)
		{
			MEHMPLALCNH.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		FFBLHFJALAK.TryGetValue((PAPJDGEPNMB, true), out var value);
		if (value == null)
		{
			switch (PAPJDGEPNMB)
			{
			case 1u:
				value = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/ArtsResource/Effect/Effect_sum/Scene/" + BJGGKNGPEKD, GBIGBOCAAGN.transform);
				break;
			case 2u:
				value = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/ArtsResource/Effect/Effect_sum/Scene/" + GDNNOFGKCKB, GBIGBOCAAGN.transform);
				break;
			case 3u:
				value = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/ArtsResource/Effect/Effect_sum/Scene/" + NMOJAILKDKL, GBIGBOCAAGN.transform);
				break;
			case 4u:
				value = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/ArtsResource/Effect/Effect_sum/Scene/" + HDNIAJEMHDK, GBIGBOCAAGN.transform);
				break;
			}
			FFBLHFJALAK.set_Item((PAPJDGEPNMB, true), value);
		}
		LAGPCGHMOKH dataById = LKPKEOCIFAI.FKADMBBJEEB.GetDataById(GMNBFGOKNLO);
		if (dataById != null)
		{
			Sprite sprite = APCFNMEIDEM.CBCCOEEJCOB(dataById.KHBLLOBIMPO);
			value.LMJLCJPLEBA("yuanhuan/UI_tb").GetComponent<ParticleSystem>().GetComponent<Renderer>()
				.material.SetTexture("_MainTex", sprite.texture);
			value.LMJLCJPLEBA("yuanhuan/UI_tb_2").GetComponent<ParticleSystem>().GetComponent<Renderer>()
				.material.SetTexture("_MainTex", sprite.texture);
		}
		value.KJKHOEOBEPE(JLDANEKNAAH: true);
		MEHMPLALCNH = value;
	}

	private void LGKIEPPIJJA(object BPNAMLNEDMJ)
	{
		NJGKICPJIHN = true;
		MFKJPPDANFP = false;
		string name = OECNAIJNGDM.JFALKJFCCDE.Split(FOLNGIKNDAM.CKOIMEADDLI).Last().Split(FOLNGIKNDAM.NPALCHGPCEG)
			.FirstOrDefault();
		CJEJHGMDPPD = SceneManager.GetSceneByName(name);
		if (CPACJJKDDPK)
		{
			CEFACMAMGJM();
			return;
		}
		_ = CJEJHGMDPPD;
		GameObject[] rootGameObjects = CJEJHGMDPPD.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			switch (gameObject.name)
			{
			case "_ArtNode":
				GBIGBOCAAGN = gameObject;
				break;
			case "VFX":
				IGKFJFBOECO = gameObject.LMJLCJPLEBA("Sfx_Remoulding_Pattern_Scene_Common_1")?.GetComponent<Animator>();
				break;
			case "_LightSetting":
				HFMIBCDLNOE = gameObject;
				break;
			default:
				IABJFEHMKOB.Add(gameObject);
				break;
			}
		}
		if (GBIGBOCAAGN != null)
		{
			BCMCOGEPNHL = GBIGBOCAAGN.GetComponentInChildren<PlanarReflectionsRenderer>();
			DEFAPOEDHLB = GBIGBOCAAGN.GetComponentInChildren<PlanarReflectionsCaster>();
			GBIGBOCAAGN.transform.position = new Vector3(0f, (float)LKPKEOCIFAI.CAHFMCNKGKL.NBONCABLKHG, 0f);
		}
		MHHAIEKFFEC(NMBFAHLNFFF: true);
		OAMAANHCCLD?.Invoke();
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
		NJGKICPJIHN = false;
		if (Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(ODIPPHPCNNO.JFALKJFCCDE))
		{
			Singleton<AHLDGDCHIPA>.Instance.IGPEACJJBBH(ODIPPHPCNNO.JFALKJFCCDE, LoadSceneMode.Additive, ODIPPHPCNNO, null, LGKIEPPIJJA);
		}
		else
		{
			LGKIEPPIJJA(ODIPPHPCNNO);
		}
	}

	public bool EJDNGDNKGOK()
	{
		return NJGKICPJIHN;
	}

	public void OFFNLDOBFGP(Vector3 HIBJHKBGELE)
	{
	}

	public void GCOIBHGFMOC()
	{
		CEFACMAMGJM();
		if (PDJJJLJLLLC != null)
		{
			UnityEngine.Object.Destroy(PDJJJLJLLLC);
		}
		foreach (KeyValuePair<(uint, bool), GameObject> item in FFBLHFJALAK)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value);
		}
		CPACJJKDDPK = true;
	}

	public void JPJHAGAMBLF()
	{
		if (PDJJJLJLLLC != null)
		{
			LightmapSettings.lightProbes = PDJJJLJLLLC;
		}
		else
		{
			LightmapSettings.lightProbes = null;
		}
		if (PEFFAIJILAG != -1f)
		{
			FAACJNEEKPB.EJEGKPANDLI(PEFFAIJILAG);
		}
	}

	public GKHFEFCCHHP(string KBHLJDGLNMJ, bool OHFDBPPNDNM = false)
	{
		OECNAIJNGDM = new BMPEMEFFIAJ(KBHLJDGLNMJ, GetType(), OHFDBPPNDNM);
		CPACJJKDDPK = false;
	}

	public void AKPGFBCHOBE()
	{
		if (IGKFJFBOECO != null)
		{
			IGKFJFBOECO.SetTrigger("FadeOut");
		}
	}
}
