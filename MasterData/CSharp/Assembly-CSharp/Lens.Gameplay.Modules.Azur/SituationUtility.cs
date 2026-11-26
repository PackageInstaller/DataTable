using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public static class SituationUtility
{
	public static void CreateCollider(GameObject go)
	{
		Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>();
		Collider[] componentsInChildren2 = go.GetComponentsInChildren<Collider>();
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			componentsInChildren2[i].enabled = false;
		}
		Transform transform = go.transform;
		if (componentsInChildren.Length != 0)
		{
			Bounds bounds = componentsInChildren[0].bounds;
			for (int j = 1; j < componentsInChildren.Length; j++)
			{
				bounds.Encapsulate(componentsInChildren[j].bounds);
			}
			Vector3 center = transform.InverseTransformPoint(bounds.center);
			Vector3 size = transform.InverseTransformVector(bounds.size);
			BoxCollider boxCollider = go.GetComponent<BoxCollider>();
			if (!boxCollider)
			{
				boxCollider = go.AddComponent<BoxCollider>();
			}
			boxCollider.isTrigger = true;
			boxCollider.center = center;
			boxCollider.size = size;
		}
	}
}
