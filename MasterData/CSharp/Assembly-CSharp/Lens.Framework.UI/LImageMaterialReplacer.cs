using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[ExecuteAlways]
public class LImageMaterialReplacer : MonoBehaviour
{
	[SerializeField]
	public List<Material> materials = new List<Material>();

	[SerializeField]
	private List<Transform> _exceptList = new List<Transform>();

	public void SetMaterialByIndex(int index)
	{
		if (index >= 0 && index < materials.Count)
		{
			SetMaterialToChildrenImage(materials.get_Item(index));
		}
	}

	public void SetFirstMaterial()
	{
		SetMaterialByIndex(0);
	}

	public void SetDefaultMaterial()
	{
		SetMaterialToChildrenImage(null);
	}

	private void SetMaterialToChildrenImage(Material material)
	{
		Image[] componentsInChildren = transform.GetComponentsInChildren<Image>();
		foreach (Image image in componentsInChildren)
		{
			if (image != null && !IsInExceptNodes(image.transform, _exceptList))
			{
				image.material = material;
			}
		}
	}

	private bool IsInExceptNodes(Transform node, List<Transform> exceptNodes)
	{
		if (node == null)
		{
			return false;
		}
		foreach (Transform exceptNode in exceptNodes)
		{
			if (node == exceptNode || node.IsChildOf(exceptNode))
			{
				return true;
			}
		}
		return false;
	}
}
