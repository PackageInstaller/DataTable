namespace YIUIFramework
{
	public static class ComponentExtensions
	{
		public static UnityEngine.Component GetOrAddComponent(this UnityEngine.Component obj, Type type)
		{
			if (WrappersManagerImpl.IsPatched(2365))
			{
				return WrappersManagerImpl.GetPatch(2365).__Gen_Wrap_225(obj, type);
			}
			UnityEngine.Component component = obj.GetComponent(type);
			if (component == null)
			{
				component = obj.gameObject.AddComponent(type);
			}
			return component;
		}

		public static T GetOrAddComponent<T>(this UnityEngine.Component obj) where T : UnityEngine.Component
		{
			T val = obj.GetComponent<T>();
			if (val == null)
			{
				val = obj.gameObject.AddComponent<T>();
			}
			return val;
		}

		public static T GetOrAddComponentDontSave<T>(this UnityEngine.Component obj) where T : UnityEngine.Component
		{
			T val = obj.GetComponent<T>();
			if (val == null)
			{
				val = obj.gameObject.AddComponent<T>();
				val.hideFlags = HideFlags.DontSave;
			}
			return val;
		}

		public static bool HasComponent(this UnityEngine.Component obj, Type type)
		{
			if (WrappersManagerImpl.IsPatched(2366))
			{
				return WrappersManagerImpl.GetPatch(2366).__Gen_Wrap_226(obj, type);
			}
			return obj.GetComponent(type) != null;
		}

		public static bool HasComponent<T>(this UnityEngine.Component obj) where T : UnityEngine.Component
		{
			return obj.GetComponent<T>() != null;
		}

		public static T GetComponentInParentHard<T>(this UnityEngine.Component obj) where T : UnityEngine.Component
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
