namespace ShinySSRR
{
	public class Misc
	{
		public static T FindObjectOfType<T>(bool includeInactive = false) where T : UnityEngine.Object
		{
			return UnityEngine.Object.FindObjectOfType<T>(includeInactive);
		}

		public static UnityEngine.Object[] FindObjectsOfType(Type type, bool includeInactive = false)
		{
			return UnityEngine.Object.FindObjectsOfType((Type)(type), ((includeInactive ? ((byte)1) : ((byte)0))) != 0);
		}

		public static T[] FindObjectsOfType<T>(bool includeInactive = false) where T : UnityEngine.Object
		{
			return UnityEngine.Object.FindObjectsOfType<T>(includeInactive);
		}
	}
}
