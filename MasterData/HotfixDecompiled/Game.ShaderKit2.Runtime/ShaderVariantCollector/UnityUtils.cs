namespace ShaderVariantCollector
{
	public static class UnityUtils
	{
		public static T RequireComponent<T>(GameObject go, out bool isNew) where T : UnityEngine.Component
		{
			T val = go.GetComponent<T>();
			if (val == null)
			{
				isNew = true;
				val = go.AddComponent<T>();
			}
			else
			{
				isNew = false;
			}
			return val;
		}
	}
}
