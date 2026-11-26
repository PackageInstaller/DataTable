using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Pool;
using UnityEngine;

namespace Lens.Framework.UI;

public static class BoundGameObject
{
	public static void Destroy(Object obj, bool byUIBind = false)
	{
		if (byUIBind)
		{
			UnbindByUIBinding(obj as GameObject);
		}
		else
		{
			Unbind(obj as GameObject);
		}
		PrefabManager.Instance.RecycleByLoader(obj as GameObject);
	}

	public static void DestroyImmediate(Object obj, bool byUIBind = false)
	{
		if (byUIBind)
		{
			UnbindByUIBinding(obj as GameObject);
		}
		else
		{
			Unbind(obj as GameObject);
		}
		PrefabManager.Instance.RecycleByLoader(obj as GameObject, destroyImmediate: true);
	}

	public static void UnbindByUIBinding(GameObject gameObject)
	{
		if (gameObject == null)
		{
			return;
		}
		List<UIBinding> value;
		using (AzurCollectionPool<List<UIBinding>, UIBinding>.Get(out value))
		{
			gameObject.GetComponentsInChildren(includeInactive: true, value);
			foreach (UIBinding item in value)
			{
				item.RemoveAllBindings();
			}
		}
	}

	public static void Unbind(GameObject gameObject)
	{
		if (gameObject == null)
		{
			return;
		}
		List<IUnbindable> value;
		using (AzurCollectionPool<List<IUnbindable>, IUnbindable>.Get(out value))
		{
			gameObject.GetComponentsInChildren(includeInactive: true, value);
			foreach (IUnbindable item in value)
			{
				item.ClearBindings();
			}
		}
	}
}
