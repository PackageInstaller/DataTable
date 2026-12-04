using UnityEngine;

[ExecuteAlways]
public class FaceShadowParameter : MonoBehaviour
{
	public Transform faceMesh;

	public Material mat;

	public void TryInit()
	{
		if (faceMesh == null || !faceMesh.TryGetComponent<SkinnedMeshRenderer>(out var component))
		{
			return;
		}
		Material[] sharedMaterials = component.sharedMaterials;
		Material[] array = sharedMaterials;
		foreach (Material material in array)
		{
			if (material.name.Contains("_F_"))
			{
				mat = material;
				break;
			}
		}
		if (mat == null && sharedMaterials != null && sharedMaterials.Length != 0)
		{
			mat = sharedMaterials[0];
		}
	}

	private void OnEnable()
	{
		if (!(null != faceMesh) || !faceMesh.TryGetComponent<SkinnedMeshRenderer>(out var component))
		{
			return;
		}
		Material[] sharedMaterials = component.sharedMaterials;
		foreach (Material material in sharedMaterials)
		{
			if (material.name.Contains("_F_"))
			{
				mat = material;
				break;
			}
		}
		if (mat == null)
		{
			mat = faceMesh.GetComponent<SkinnedMeshRenderer>().sharedMaterials[0];
		}
	}
}
