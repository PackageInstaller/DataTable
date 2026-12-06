using System.Collections.Generic;
using UnityEngine;

public class WireframeRenderer : MonoBehaviour
{
	public Material wireframeMaterial;

	private SkinnedMeshRenderer[] GKLBCLKKKPB;

	private MeshFilter[] CPGMHOIPEDP;

	private List<Mesh> PPGOGFKMGNE = new List<Mesh>();

	private static Mesh JDGBIJKOHON(Mesh CEMFPDKCEDH)
	{
		Mesh mesh = new Mesh();
		mesh.vertices = CEMFPDKCEDH.vertices;
		mesh.normals = CEMFPDKCEDH.normals;
		int[] triangles = CEMFPDKCEDH.triangles;
		int[] array = new int[triangles.Length * 2];
		for (int i = 0; i < triangles.Length / 3; i++)
		{
			int num = triangles[3 * i];
			int num2 = triangles[3 * i + 1];
			int num3 = triangles[3 * i + 2];
			array[6 * i] = num;
			array[6 * i + 1] = num2;
			array[6 * i + 2] = num2;
			array[6 * i + 3] = num3;
			array[6 * i + 4] = num3;
			array[6 * i + 5] = num;
		}
		mesh.SetIndices(array, MeshTopology.Lines, 0);
		return mesh;
	}

	private void OnEnable()
	{
		PPGOGFKMGNE = new List<Mesh>();
		CPGMHOIPEDP = GetComponentsInChildren<MeshFilter>();
		MeshFilter[] cPGMHOIPEDP = CPGMHOIPEDP;
		foreach (MeshFilter meshFilter in cPGMHOIPEDP)
		{
			Mesh mesh = JDGBIJKOHON(meshFilter.mesh);
			GameObject gameObject = new GameObject(meshFilter.name + "_Wireframe");
			Transform transform = gameObject.transform;
			transform.parent = meshFilter.transform;
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
			gameObject.AddComponent<MeshFilter>().mesh = mesh;
			gameObject.AddComponent<MeshRenderer>().material = wireframeMaterial;
			meshFilter.GetComponent<MeshRenderer>().enabled = false;
		}
		GKLBCLKKKPB = GetComponentsInChildren<SkinnedMeshRenderer>();
		SkinnedMeshRenderer[] gKLBCLKKKPB = GKLBCLKKKPB;
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in gKLBCLKKKPB)
		{
			Mesh mesh2 = JDGBIJKOHON(skinnedMeshRenderer.sharedMesh);
			Transform transform2 = new GameObject(skinnedMeshRenderer.name + "_Wireframe").transform;
			transform2.parent = skinnedMeshRenderer.transform;
			transform2.localPosition = Vector3.zero;
			transform2.localRotation = Quaternion.identity;
			transform2.localScale = Vector3.one;
			skinnedMeshRenderer.gameObject.AddComponent<MeshFilter>().mesh = mesh2;
			skinnedMeshRenderer.gameObject.AddComponent<MeshRenderer>().material = wireframeMaterial;
			skinnedMeshRenderer.enabled = false;
		}
	}
}
