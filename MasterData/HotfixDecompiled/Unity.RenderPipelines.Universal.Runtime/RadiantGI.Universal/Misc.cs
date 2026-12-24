namespace RadiantGI.Universal
{
	public class Misc
	{
		public static T FindObjectOfType<T>(bool includeInactive = false) where T : UnityEngine.Object
		{
			return UnityEngine.Object.FindObjectOfType<T>(includeInactive);
		}

		public static UnityEngine.Object[] FindObjectsOfType(Type type, bool includeInactive = false)
		{
			if (WrappersManagerImpl.IsPatched(3010))
			{
				return WrappersManagerImpl.GetPatch(3010).__Gen_Wrap_965(type, includeInactive);
			}
			return UnityEngine.Object.FindObjectsOfType(type, includeInactive);
		}

		public static T[] FindObjectsOfType<T>(bool includeInactive = false) where T : UnityEngine.Object
		{
			return UnityEngine.Object.FindObjectsOfType<T>(includeInactive);
		}
	}
}
