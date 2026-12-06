using System;
using System.IO;
using CommonFrameWork;
using PlanarReflections3;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ECNKFEBCKHB
{
	private bool NJGKICPJIHN;

	private int OJHILHMHLLK;

	private int HHLJCEGGCKD;

	public const string PHOLDCIJJOO = "_LevelNode.prefab";

	private GameObject GBIGBOCAAGN;

	private GameObject AHIAGIHHOCG;

	private string GFFDHHCPLLG = "";

	private LightingScenarioData DAJPKDLBAOO;

	public const string FAPBHHNGOJI = "_ArtNode";

	public GameObject OAKCLNHAKFA => GBIGBOCAAGN;

	public float KFEPOFHDMJA
	{
		get
		{
			if (HHLJCEGGCKD == 0)
			{
				return 1f;
			}
			return (float)OJHILHMHLLK * 1f / (float)HHLJCEGGCKD;
		}
	}

	private void GHCPMAFPGOI(string AJHOHMNKFJH, UnityEngine.Object MHKAFCPGLBK, object KBPOAHCNKOE)
	{
		OJHILHMHLLK++;
	}

	private void AFPFFJBFNPA(HNOIJIAPLAD PLIAKPIMEOB)
	{
		GBIGBOCAAGN = GameObject.Find("_ArtNode");
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(PLIAKPIMEOB.FMCFBLNOGLF + "/_LevelNode.prefab", EEGJJBNPJNB);
	}

	private void NJCPBMHNMGN(HNOIJIAPLAD PLIAKPIMEOB)
	{
		GFFDHHCPLLG = KAOFLFGGEPF.GJOCNFJFGFM(PLIAKPIMEOB);
		if (Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(GFFDHHCPLLG))
		{
			Singleton<AHLDGDCHIPA>.Instance.IGPEACJJBBH(GFFDHHCPLLG, LoadSceneMode.Additive, PLIAKPIMEOB, null, LGKIEPPIJJA);
		}
		else
		{
			LGKIEPPIJJA(PLIAKPIMEOB);
		}
	}

	private void EEGJJBNPJNB(string AJHOHMNKFJH, UnityEngine.Object MHKAFCPGLBK, object KBPOAHCNKOE)
	{
		AHIAGIHHOCG = MHKAFCPGLBK as GameObject;
		GHCPMAFPGOI(AJHOHMNKFJH, MHKAFCPGLBK, KBPOAHCNKOE);
		PlanarReflectionsRenderer planarReflectionsRenderer = UnityEngine.Object.FindObjectOfType<PlanarReflectionsRenderer>();
		if (planarReflectionsRenderer != null)
		{
			planarReflectionsRenderer.enabled = true;
		}
		GFForSkyboxPanoramic gFForSkyboxPanoramic = UnityEngine.Object.FindObjectOfType<GFForSkyboxPanoramic>();
		if (gFForSkyboxPanoramic != null)
		{
			gFForSkyboxPanoramic.MNEKCHKEIJP();
		}
		IEHIIOADCIO();
	}

	public bool EJDNGDNKGOK()
	{
		return NJGKICPJIHN;
	}

	private void LGKIEPPIJJA(object BPNAMLNEDMJ)
	{
		int sceneCount = SceneManager.sceneCount;
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(GFFDHHCPLLG);
		for (int i = 0; i < sceneCount; i++)
		{
			Scene sceneAt = SceneManager.GetSceneAt(i);
			if (!sceneAt.name.Contains(fileNameWithoutExtension, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			if (sceneAt.IsValid())
			{
				SceneManager.SetActiveScene(sceneAt);
				string lJOKKHADJFE = GFFDHHCPLLG.Replace(".unity", ".asset");
				if (Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(lJOKKHADJFE))
				{
					DAJPKDLBAOO = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<LightingScenarioData>(lJOKKHADJFE);
					AGDDBEONNHC.HIBNCCMADNM(DAJPKDLBAOO);
				}
				Singleton<PCBKJGCNMHO>.Instance.GMFGCLDBHOH(sceneAt.name);
			}
			break;
		}
		AFPFFJBFNPA(BPNAMLNEDMJ as HNOIJIAPLAD);
	}

	public void GCOIBHGFMOC()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AHIAGIHHOCG);
		AHIAGIHHOCG = null;
		if (Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(GFFDHHCPLLG))
		{
			Singleton<AHLDGDCHIPA>.Instance.CEFACMAMGJM(GFFDHHCPLLG);
		}
		if (DAJPKDLBAOO != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(DAJPKDLBAOO);
		}
	}

	private void IEHIIOADCIO()
	{
		Transform transform = AHIAGIHHOCG?.transform.Find("Canvas");
		if (transform != null)
		{
			transform.gameObject.SetActive(value: false);
		}
		Transform transform2 = AHIAGIHHOCG?.transform.Find("_Camera");
		if (transform2 != null)
		{
			transform2.transform.Find("UIMainCamera")?.gameObject?.SetActive(value: false);
			transform2.transform.Find("3DUICamera")?.gameObject?.SetActive(value: false);
		}
	}

	public void Update()
	{
		if (KFEPOFHDMJA > 0.99f)
		{
			NJGKICPJIHN = true;
		}
	}

	public void KLFODEDKOKK()
	{
		GBIGBOCAAGN?.SetActive(value: false);
		AHIAGIHHOCG?.SetActive(value: false);
	}

	public ECNKFEBCKHB(HNOIJIAPLAD PLIAKPIMEOB)
	{
		NJGKICPJIHN = false;
		HHLJCEGGCKD = 1;
		OJHILHMHLLK = 0;
		NJCPBMHNMGN(PLIAKPIMEOB);
	}

	private void IJMMFEJLKHJ(AsyncOperation CLPGOAABPAG)
	{
		Singleton<AHLDGDCHIPA>.Instance.CEFACMAMGJM(GFFDHHCPLLG);
		CLPGOAABPAG.completed -= IJMMFEJLKHJ;
	}
}
