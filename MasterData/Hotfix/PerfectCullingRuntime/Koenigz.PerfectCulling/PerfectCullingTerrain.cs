using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Koenigz.PerfectCulling;

[RequireComponent(typeof(Terrain))]
public class PerfectCullingTerrain : PerfectCullingMonoGroup
{
	[Range(16f, 2048f)]
	public int MeshResolutionX = 512;

	[Range(16f, 2048f)]
	public int MeshResolutionZ = 512;

	[Header("Creates double-sided mesh to make it not see-through from the other side.")]
	public bool DoubleSided = true;

	[HideInInspector]
	public Renderer terrainMeshRenderer;

	[HideInInspector]
	public MeshFilter terrainMeshFilter;

	public override List<Renderer> Renderers => new List<Renderer>(1);

	public override List<Behaviour> UnityBehaviours => new List<Behaviour> { GetComponent<Terrain>() };

	public override void PreBake(PerfectCullingBakingBehaviour bakingBehaviour)
	{
		UpdateRenderer();
		Terrain component = GetComponent<Terrain>();
		Renderer[] renderers = new Renderer[1] { terrainMeshRenderer };
		PerfectCullingBakeGroup[] bakeGroups = bakingBehaviour.bakeGroups;
		foreach (PerfectCullingBakeGroup perfectCullingBakeGroup in bakeGroups)
		{
			if (perfectCullingBakeGroup.unityBehaviours.Contains(component))
			{
				perfectCullingBakeGroup.renderers = renderers;
			}
		}
	}

	public override void PreSceneSave(PerfectCullingBakingBehaviour bakingBehaviour)
	{
	}

	public override void PostBake(PerfectCullingBakingBehaviour bakingBehaviour)
	{
		Terrain component = GetComponent<Terrain>();
		PerfectCullingBakeGroup[] bakeGroups = bakingBehaviour.bakeGroups;
		foreach (PerfectCullingBakeGroup perfectCullingBakeGroup in bakeGroups)
		{
			if (perfectCullingBakeGroup.unityBehaviours.Contains(component))
			{
				perfectCullingBakeGroup.renderers = Array.Empty<Renderer>();
			}
		}
	}

	private void UpdateRenderer()
	{
		Terrain component = GetComponent<Terrain>();
		Mesh mesh = TerrainToMeshUtility.CreateMesh(component, MeshResolutionX, MeshResolutionZ, DoubleSided);
		if (terrainMeshRenderer == null)
		{
			GameObject gameObject = new GameObject("Terrain Bake Mesh [EditorOnly]");
			terrainMeshRenderer = gameObject.AddComponent<MeshRenderer>();
			terrainMeshRenderer.sharedMaterials = new Material[mesh.subMeshCount];
		}
		if (terrainMeshFilter == null)
		{
			terrainMeshFilter = terrainMeshRenderer.gameObject.AddComponent<MeshFilter>();
		}
		terrainMeshFilter.sharedMesh = mesh;
		terrainMeshRenderer.transform.SetPositionAndRotation(component.transform.position, Quaternion.identity);
		terrainMeshRenderer.transform.parent = transform;
		terrainMeshRenderer.gameObject.layer = 30;
		terrainMeshRenderer.tag = "EditorOnly";
	}

	public Renderer CreatePreview()
	{
		UpdateRenderer();
		return terrainMeshRenderer;
	}

	public Renderer GetPreview()
	{
		return terrainMeshRenderer;
	}

	public void DestroyPreview()
	{
		UnityEngine.Object.DestroyImmediate(terrainMeshRenderer.gameObject);
	}
}
