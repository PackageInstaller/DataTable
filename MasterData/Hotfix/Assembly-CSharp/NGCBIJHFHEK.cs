using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

internal static class NGCBIJHFHEK
{
	private const string CFCAJDPCFMD = "Assets/ArtsResource/Scene/ES/{0}/Common/Nav.prefab";

	private static readonly List<GameObject> FMENEIKLGBI = new List<GameObject>();

	public static bool NHLEPCDEINI = false;

	public static GameObject NEGDMPAIGFG(string IGCJFEMAFAG, string LDDGKDEBKFM)
	{
		EHDKGNOMCPN();
		DCLGEFCAING(IGCJFEMAFAG, LDDGKDEBKFM);
		string text = $"Assets/ArtsResource/Scene/ES/{IGCJFEMAFAG}/Common/Nav.prefab";
		GameObject gameObject = CKABOMNFOLJ.EOOJPPCBNLE<GameObject>(text);
		if (null == gameObject)
		{
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Nav))
			{
				Debug.Log("[" + LDDGKDEBKFM + "] 场景 \"" + IGCJFEMAFAG + "\" 不存在 Nav 数据，跳过加载。路径: " + text);
			}
			return null;
		}
		GameObject gameObject2 = Object.Instantiate(gameObject, Vector3.zero, Quaternion.identity);
		gameObject2.name = "Nav";
		return gameObject2;
	}

	private static void EHDKGNOMCPN()
	{
		FMENEIKLGBI.Clear();
		for (int i = 0; i < SceneManager.sceneCount; i++)
		{
			Scene sceneAt = SceneManager.GetSceneAt(i);
			if (sceneAt.isLoaded)
			{
				GameObject[] rootGameObjects = sceneAt.GetRootGameObjects();
				for (int j = 0; j < rootGameObjects.Length; j++)
				{
					JAHJOPOIFJO(rootGameObjects[j].transform);
				}
			}
		}
		for (int k = 0; k < FMENEIKLGBI.Count; k++)
		{
			GameObject gameObject = FMENEIKLGBI.get_Item(k);
			if (!(gameObject == null) && !HCFBCNMLBII(gameObject.transform))
			{
				gameObject.SetActive(value: false);
				Object.Destroy(gameObject);
			}
		}
		FMENEIKLGBI.Clear();
	}

	private static void JAHJOPOIFJO(Transform IIHMKDNGOAA)
	{
		Transform[] componentsInChildren = IIHMKDNGOAA.GetComponentsInChildren<Transform>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			GameObject gameObject = componentsInChildren[i].gameObject;
			if (GMOIDMOOGIP(gameObject))
			{
				FMENEIKLGBI.Add(gameObject);
			}
		}
	}

	private static void DCLGEFCAING(string IGCJFEMAFAG, string LDDGKDEBKFM)
	{
		if (NHLEPCDEINI)
		{
			if (JDAJLIHKGHG.DNKICOCLBHA(IGCJFEMAFAG) == null)
			{
				Debug.LogWarning("[" + LDDGKDEBKFM + "] 场景 \"" + IGCJFEMAFAG + "\" 无 Recast 数据,维持 Unity NavMesh");
			}
			else
			{
				BBENFPHBMDF.CLHPKCEFGDK(MAIDCLLFHKM.Recast);
			}
		}
	}

	private static bool HCFBCNMLBII(Transform PPJGFEAOAKE)
	{
		Transform parent = PPJGFEAOAKE.parent;
		while (parent != null)
		{
			if (FMENEIKLGBI.Contains(parent.gameObject))
			{
				return true;
			}
			parent = parent.parent;
		}
		return false;
	}

	private static bool GMOIDMOOGIP(GameObject LLJMDMEOLKJ)
	{
		if (LLJMDMEOLKJ == null || (LLJMDMEOLKJ.name != "Nav" && LLJMDMEOLKJ.name != "Nav(Clone)"))
		{
			return false;
		}
		if (!(LLJMDMEOLKJ.transform.parent == null))
		{
			return LLJMDMEOLKJ.GetComponentInChildren<NavMeshSurface>(includeInactive: true) != null;
		}
		return true;
	}
}
