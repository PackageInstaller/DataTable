namespace YIUIFramework
{
	public static class GameObjectExtensions
	{
		public static UnityEngine.Component GetOrAddComponent(this GameObject obj, Type type)
		{
			if (WrappersManagerImpl.IsPatched(2367))
			{
				return WrappersManagerImpl.GetPatch(2367).__Gen_Wrap_225(obj, type);
			}
			UnityEngine.Component component = obj.GetComponent(type);
			if (component == null)
			{
				component = obj.gameObject.AddComponent(type);
			}
			return component;
		}

		public static T GetOrAddComponent<T>(this GameObject obj) where T : UnityEngine.Component
		{
			T val = obj.GetComponent<T>();
			if (val == null)
			{
				val = obj.gameObject.AddComponent<T>();
			}
			return val;
		}

		public static bool HasComponent(this GameObject obj, Type type)
		{
			if (WrappersManagerImpl.IsPatched(2368))
			{
				return WrappersManagerImpl.GetPatch(2368).__Gen_Wrap_226(obj, type);
			}
			return obj.GetComponent(type) != null;
		}

		public static bool HasComponent<T>(this GameObject obj) where T : UnityEngine.Component
		{
			return obj.GetComponent<T>() != null;
		}

		public static void SetLayerRecursively(this GameObject obj, int layer)
		{
			if (WrappersManagerImpl.IsPatched(2369))
			{
				WrappersManagerImpl.GetPatch(2369).__Gen_Wrap_18(obj, layer);
				return;
			}
			obj.layer = layer;
			foreach (Transform item in obj.transform)
			{
				item.gameObject.SetLayerRecursively(layer);
			}
		}

		public static T GetComponentInParentHard<T>(this GameObject obj) where T : UnityEngine.Component
		{
			Transform transform = obj.transform;
			while (transform != null)
			{
				T component = transform.GetComponent<T>();
				if (component != null)
				{
					return component;
				}
				transform = transform.parent;
			}
			return null;
		}
	}
}
