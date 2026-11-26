using UnityEngine;

[RequireComponent(typeof(MeshRenderer), typeof(MeshFilter))]
public class TerrainLayerMeshGenerate : MonoBehaviour
{
	private MeshRenderer meshRenderer;

	private MeshFilter meshFilter;

	private void OnEnable()
	{
		Init();
	}

	public void SetMesh(Mesh mesh)
	{
		Init();
		if (meshFilter.sharedMesh != null)
		{
			Object.DestroyImmediate(meshFilter.sharedMesh);
		}
		meshFilter.sharedMesh = mesh;
	}

	public void Init()
	{
		if (meshRenderer == null)
		{
			TryGetComponent<MeshRenderer>(out meshRenderer);
		}
		if (meshFilter == null)
		{
			TryGetComponent<MeshFilter>(out meshFilter);
		}
	}
}
