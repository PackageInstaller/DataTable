using UnityEngine;

namespace Azur.Gameplay.UI;

public class UISceneModelTool : MonoBehaviour
{
	public void SetCharacterBounds()
	{
		SkinnedMeshRenderer[] componentsInChildren = transform.GetComponentsInChildren<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer obj in componentsInChildren)
		{
			Bounds bounds = obj.bounds;
			bounds.extents = new Vector3(5f, 5f, 5f);
			obj.bounds = bounds;
		}
	}
}
