using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

[RequireComponent(typeof(LODGroup))]
public class LODForScene : MonoBehaviour
{
	public enum HGDCJICIAPJ
	{
		GameObject,
		Mesh
	}

	[Serializable]
	public struct SceneLODStruct
	{
		public HGDCJICIAPJ meshTypes;

		public MeshFilter meshFilters;

		public string lodMeshPaths;

		public string lodMeshName;

		public int lodIndex;
	}

	public List<SceneLODStruct> pcSceneLODs;

	public List<SceneLODStruct> mbSceneLODs;

	private List<UnityEngine.Object> NKGMHPHGADF;

	private List<string> JLKBKANHPDM;

	public LODForScene()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void HJMDAPJKNHI(bool IHODFFPEPLG)
	{
		JLKBKANHPDM = new List<string>();
		NKGMHPHGADF = new List<UnityEngine.Object>();
		if (pcSceneLODs == null || pcSceneLODs.Count == 0)
		{
			return;
		}
		List<SceneLODStruct> list = pcSceneLODs;
		if (!IHODFFPEPLG)
		{
			if (mbSceneLODs == null || mbSceneLODs.Count == 0)
			{
				return;
			}
			list = mbSceneLODs;
		}
		foreach (SceneLODStruct item in list)
		{
			if (item.meshTypes == HGDCJICIAPJ.GameObject)
			{
				if (JLKBKANHPDM.Contains(item.lodMeshPaths))
				{
					int index = JLKBKANHPDM.IndexOf(item.lodMeshPaths);
					MeshFilter[] componentsInChildren = (NKGMHPHGADF.get_Item(index) as GameObject).GetComponentsInChildren<MeshFilter>();
					foreach (MeshFilter meshFilter in componentsInChildren)
					{
						if (meshFilter.sharedMesh.name == item.lodMeshName)
						{
							MNKHEOLMHLE(item, meshFilter.sharedMesh);
							break;
						}
					}
				}
				else if (Application.isPlaying)
				{
					Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<GameObject>(item.lodMeshPaths, PNFACGLNHHA, item);
				}
			}
			else if (JLKBKANHPDM.Contains(item.lodMeshPaths))
			{
				int index2 = JLKBKANHPDM.IndexOf(item.lodMeshPaths);
				Mesh cEMFPDKCEDH = NKGMHPHGADF.get_Item(index2) as Mesh;
				MNKHEOLMHLE(item, cEMFPDKCEDH);
			}
			else if (Application.isPlaying)
			{
				Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<Mesh>(item.lodMeshPaths, PNFACGLNHHA, item);
			}
		}
	}

	private void OnDestroy()
	{
		if (NKGMHPHGADF == null || !Application.isPlaying)
		{
			return;
		}
		foreach (UnityEngine.Object item in NKGMHPHGADF)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item);
		}
	}

	private void MNKHEOLMHLE(SceneLODStruct NFPBFCGAFBO, Mesh CEMFPDKCEDH)
	{
		if (!(CEMFPDKCEDH == null))
		{
			MeshFilter meshFilters = NFPBFCGAFBO.meshFilters;
			if (!(meshFilters == null))
			{
				meshFilters.sharedMesh = CEMFPDKCEDH;
			}
		}
	}

	private void PNFACGLNHHA(string EFBNCCHMFCE, UnityEngine.Object BPNAMLNEDMJ, object DMLAAAJAFLL)
	{
		if (!BPNAMLNEDMJ)
		{
			return;
		}
		SceneLODStruct nFPBFCGAFBO = (SceneLODStruct)DMLAAAJAFLL;
		NKGMHPHGADF.Add(BPNAMLNEDMJ);
		JLKBKANHPDM.Add(nFPBFCGAFBO.lodMeshPaths);
		if (nFPBFCGAFBO.meshTypes == HGDCJICIAPJ.GameObject)
		{
			MeshFilter[] componentsInChildren = (BPNAMLNEDMJ as GameObject).GetComponentsInChildren<MeshFilter>();
			foreach (MeshFilter meshFilter in componentsInChildren)
			{
				if (meshFilter.sharedMesh.name == nFPBFCGAFBO.lodMeshName)
				{
					MNKHEOLMHLE(nFPBFCGAFBO, meshFilter.sharedMesh);
					break;
				}
			}
		}
		else if (nFPBFCGAFBO.meshTypes == HGDCJICIAPJ.Mesh)
		{
			MNKHEOLMHLE(nFPBFCGAFBO, BPNAMLNEDMJ as Mesh);
		}
	}

	private void Awake()
	{
		HJMDAPJKNHI(IHODFFPEPLG: true);
	}
}
