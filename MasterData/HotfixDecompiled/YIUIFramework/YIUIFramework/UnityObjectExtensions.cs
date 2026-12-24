namespace YIUIFramework
{
	public static class UnityObjectExtensions
	{
		public static void SafeDestroySelf(this UnityEngine.Object obj)
		{
			if (WrappersManagerImpl.IsPatched(1217))
			{
				WrappersManagerImpl.GetPatch(1217).__Gen_Wrap_11(obj);
			}
			else if (!(obj == null))
			{
				UnityEngine.Object.Destroy(obj);
			}
		}
	}
}
