using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class TestDrawMeshInstance : MonoBehaviour
{
	public Renderer renderer;

	private Mesh mesh;

	private List<Material> materials = new List<Material>();

	private Matrix4x4[] matrices = new Matrix4x4[1];

	private void Start()
	{
		matrices[0] = renderer.transform.localToWorldMatrix;
		mesh = renderer.GetComponent<MeshFilter>().sharedMesh;
		Material[] sharedMaterials = renderer.GetComponent<MeshRenderer>().sharedMaterials;
		for (int i = 0; i < sharedMaterials.Length; i++)
		{
			Material material = Object.Instantiate(sharedMaterials[i]);
			material.enableInstancing = true;
			materials.Add(material);
		}
		renderer.gameObject.SetActive(value: false);
	}

	private void Update()
	{
		for (int i = 0; i < materials.Count; i++)
		{
			Graphics.DrawMeshInstanced(mesh, i, materials.get_Item(i), matrices, 1, null, ShadowCastingMode.On, receiveShadows: true, 0);
		}
	}
}
