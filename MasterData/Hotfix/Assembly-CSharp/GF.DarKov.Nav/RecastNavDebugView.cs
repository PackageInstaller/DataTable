using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GF.DarKov.Nav;

public class RecastNavDebugView : MonoBehaviour
{
	private static RecastNavDebugView HIBKCGELMJI;

	private readonly List<GameObject> LLFLBCJLBAD = new List<GameObject>();

	private List<Mesh> OIFMGFLOAPN;

	private Material JFHODMIFPNM;

	private string CEJLNDAGFPK;

	private bool MDHKHJMLLIM;

	public static void IBPDCPJCJML()
	{
		RecastNavDebugView recastNavDebugView = DGNOIAMIIEE();
		recastNavDebugView.FCHGPGONDMM(!recastNavDebugView.MDHKHJMLLIM);
	}

	public static void BNMIMODLHDJ()
	{
		DGNOIAMIIEE().FCHGPGONDMM(KGLHBNLBMMA: false);
	}

	private void OnDestroy()
	{
		GCOIBHGFMOC();
		if (HIBKCGELMJI == this)
		{
			HIBKCGELMJI = null;
		}
	}

	public static void FJCKNDEFDKB()
	{
		DGNOIAMIIEE().FCHGPGONDMM(KGLHBNLBMMA: true);
	}

	private void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		MDHKHJMLLIM = KGLHBNLBMMA;
		if (KGLHBNLBMMA)
		{
			ELMNKGIHNAF();
		}
		foreach (GameObject item in LLFLBCJLBAD)
		{
			if (item != null)
			{
				item.SetActive(KGLHBNLBMMA);
			}
		}
	}

	private static RecastNavDebugView DGNOIAMIIEE()
	{
		if (HIBKCGELMJI == null)
		{
			GameObject gameObject = new GameObject("RecastNavDebugView");
			Object.DontDestroyOnLoad(gameObject);
			HIBKCGELMJI = gameObject.AddComponent<RecastNavDebugView>();
		}
		return HIBKCGELMJI;
	}

	private void ELMNKGIHNAF()
	{
		RecastNavData recastNavData = JDAJLIHKGHG.FABMMKGEBPG();
		if (recastNavData == null || recastNavData.navmeshData == null)
		{
			Debug.LogWarning("[RecastNav] 场景没有 Recast 数据,无可视化内容");
		}
		else
		{
			if (CEJLNDAGFPK == recastNavData.sourceHash && LLFLBCJLBAD.Count > 0)
			{
				return;
			}
			GCOIBHGFMOC();
			byte[] bytes = recastNavData.navmeshData.bytes;
			using (MGLMJCEGIAO fCNGLBJAKCO = MGLMJCEGIAO.HCNACLAIJAB(bytes, bytes.Length))
			{
				OIFMGFLOAPN = BCOMPNJKOBF.LCDPGLOIAGK(fCNGLBJAKCO, NavAreaMapping.Default);
			}
			JFHODMIFPNM = new Material(Shader.Find("Sprites/Default"));
			foreach (Mesh item in OIFMGFLOAPN)
			{
				GameObject gameObject = new GameObject("chunk_" + LLFLBCJLBAD.Count);
				gameObject.transform.SetParent(transform, worldPositionStays: false);
				gameObject.transform.position = Vector3.up * 0.05f;
				gameObject.AddComponent<MeshFilter>().sharedMesh = item;
				MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
				meshRenderer.sharedMaterial = JFHODMIFPNM;
				meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
				meshRenderer.receiveShadows = false;
				gameObject.SetActive(value: false);
				LLFLBCJLBAD.Add(gameObject);
			}
			CEJLNDAGFPK = recastNavData.sourceHash;
			Debug.Log($"[RecastNav] 可视化网格构建完成: {LLFLBCJLBAD.Count} 块(常驻,显隐零成本)");
		}
	}

	private void GCOIBHGFMOC()
	{
		foreach (GameObject item in LLFLBCJLBAD)
		{
			if (item != null)
			{
				Object.Destroy(item);
			}
		}
		LLFLBCJLBAD.Clear();
		BCOMPNJKOBF.BGEOHDGJPOC(OIFMGFLOAPN);
		OIFMGFLOAPN = null;
		if (JFHODMIFPNM != null)
		{
			Object.Destroy(JFHODMIFPNM);
			JFHODMIFPNM = null;
		}
		CEJLNDAGFPK = null;
	}
}
