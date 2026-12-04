using UnityEngine;

public class ConvertMaterialsComponent : MonoBehaviour
{
	private Material[] m_OriginalMaterials;

	public Material[] group0Materials;

	public Material[] group1Materials;

	private void OnEnable()
	{
		if (TryGetComponent<MeshRenderer>(out var component))
		{
			m_OriginalMaterials = component.sharedMaterials;
		}
	}

	private void OnDisable()
	{
		if (TryGetComponent<MeshRenderer>(out var component))
		{
			component.sharedMaterials = m_OriginalMaterials;
		}
	}

	public void ChangeMaterials(Material[] targetGroupMaterials)
	{
		if (TryGetComponent<MeshRenderer>(out var component))
		{
			component.sharedMaterials = targetGroupMaterials;
		}
	}
}
