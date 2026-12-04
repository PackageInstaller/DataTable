using UnityEngine;

namespace CSnap.Client;

public static class GameObjectExtension
{
	public static Transform RecursiveFindChild(this Transform parent, string childName)
	{
		foreach (Transform item in parent)
		{
			if (item.name == childName)
			{
				return item;
			}
			Transform transform2 = item.RecursiveFindChild(childName);
			if (transform2 != null)
			{
				return transform2;
			}
		}
		return null;
	}

	public static void SetLayerRecursively(this GameObject obj, int newLayer)
	{
		if (null == obj)
		{
			return;
		}
		obj.layer = newLayer;
		foreach (Transform item in obj.transform)
		{
			if (!(null == item))
			{
				item.gameObject.SetLayerRecursively(newLayer);
			}
		}
	}
}
