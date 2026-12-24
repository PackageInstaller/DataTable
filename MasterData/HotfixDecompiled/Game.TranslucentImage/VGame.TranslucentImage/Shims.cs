namespace VGame.TranslucentImage
{
	public static class Shims
	{
		[MethodImpl((MethodImplOptions)256)]
		public static T FindObjectOfType<T>(bool includeInactive = false, bool sorted = true) where T : UnityEngine.Object
		{
			return UnityEngine.Object.FindObjectOfType<T>(includeInactive);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static T[] FindObjectsOfType<T>(bool includeInactive = false) where T : UnityEngine.Object
		{
			return UnityEngine.Object.FindObjectsOfType<T>(includeInactive);
		}
	}
}
