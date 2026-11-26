using System;
using UnityEngine;

namespace Wonderm.VegetationNs;

[Serializable]
public class LayerData
{
	public string name;

	public int nameHash;

	public string sourceGUID;

	public Vector3 modelScale = Vector3.one;

	[Range(0.375f, 2f)]
	public float minSpace = 0.5f;

	[Range(0f, 1f)]
	public float offset;

	public bool offsetWithMinSpace = true;

	public Vector4 disOffset = new Vector4(32f, 48f, -2f, 0f);

	[Header("LOD")]
	public Vector4 lod;

	public MeshData lod_0;

	public MeshData lod_1;

	public MeshData lod_2;

	[Header("Collider")]
	public bool collider;

	public Collider[] colliders;

	public float XZOffset => offset * (offsetWithMinSpace ? minSpace : 1f);

	public Vector3Int saveGrid => PatchData.PATCH_GRID_SIZE;

	public GameObject prefab { get; set; }

	public void InitPrefab()
	{
	}

	public void Init()
	{
		InitPrefab();
		if (prefab == null)
		{
			return;
		}
		if (name != null)
		{
			nameHash = name.GetHashCode();
			return;
		}
		name = prefab.name;
		nameHash = name.GetHashCode();
		LODGroup component = prefab.GetComponent<LODGroup>();
		if (component != null)
		{
			LOD[] lODs = component.GetLODs();
			if (lod_0.mats == null)
			{
				lod_0.mats = lODs[0].renderers[0].sharedMaterials;
			}
			lod_0.mesh = lODs[0].renderers[0].GetComponent<MeshFilter>().sharedMesh;
			if (lod_1.mats == null)
			{
				lod_1.mats = lODs[1].renderers[0].sharedMaterials;
			}
			lod_1.mesh = lODs[1].renderers[0].GetComponent<MeshFilter>().sharedMesh;
			if (lod_2.mats == null)
			{
				lod_2.mats = lODs[2].renderers[0].sharedMaterials;
			}
			lod_2.mesh = lODs[2].renderers[0].GetComponent<MeshFilter>().sharedMesh;
			return;
		}
		MeshFilter componentInChildren = prefab.GetComponentInChildren<MeshFilter>();
		if (componentInChildren != null)
		{
			lod_0.mesh = componentInChildren.sharedMesh;
		}
		MeshRenderer[] componentsInChildren = prefab.GetComponentsInChildren<MeshRenderer>();
		lod_0.mats = new Material[componentsInChildren.Length];
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (lod_0.mats[i] == null)
			{
				lod_0.mats[i] = componentsInChildren[i].sharedMaterial;
			}
		}
		Collider[] componentsInChildren2 = prefab.GetComponentsInChildren<Collider>();
		colliders = componentsInChildren2;
		disOffset = new Vector4(32f, 64f, -1f, 0f);
		minSpace = 0.5f;
		modelScale = Vector3.one;
	}
}
