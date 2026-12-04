using UnityEngine;

public class RenderersGroup : MonoBehaviour
{
	public int team;

	public ConvertMaterialsComponent[] ConvertMaterialsList;

	private void OnEnable()
	{
		GetConvertMaterialsComponents();
	}

	private void Start()
	{
		ReSetRendererLightMapIndex();
	}

	private void OnDisable()
	{
	}

	private void GetConvertMaterialsComponents()
	{
		ConvertMaterialsList = transform.GetComponentsInChildren<ConvertMaterialsComponent>();
	}

	private void ReSetRendererLightMapIndex()
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(includeInactive: true);
		int num = LightmapSettings.lightmaps.Length / 2;
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			if (renderer.lightmapIndex != -1)
			{
				renderer.lightmapIndex %= num;
			}
		}
	}

	private string GetHierarchyPath(Transform target)
	{
		if (target == null)
		{
			return "";
		}
		if (target.parent == null)
		{
			return target.name;
		}
		return GetHierarchyPath(target.parent) + "/" + target.name;
	}

	public void ChangeMaterials(int id)
	{
		for (int i = 0; i < ConvertMaterialsList.Length; i++)
		{
			ConvertMaterialsComponent convertMaterialsComponent = ConvertMaterialsList[i];
			switch (id)
			{
			case 0:
				convertMaterialsComponent.ChangeMaterials(convertMaterialsComponent.group0Materials);
				break;
			case 1:
				convertMaterialsComponent.ChangeMaterials(convertMaterialsComponent.group1Materials);
				break;
			}
		}
	}

	[ContextMenu("Change Materials 0")]
	public void ChangeMaterials0()
	{
		ChangeMaterials(0);
	}

	[ContextMenu("Change Materials 1")]
	public void ChangeMaterials1()
	{
		ChangeMaterials(1);
	}
}
