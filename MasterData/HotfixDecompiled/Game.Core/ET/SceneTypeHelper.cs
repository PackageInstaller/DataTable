namespace ET
{
	public static class SceneTypeHelper
	{
		public static bool HasSameFlag(this SceneType a, SceneType b)
		{
			if (WrappersManagerImpl.IsPatched(254))
			{
				return WrappersManagerImpl.GetPatch(254).__Gen_Wrap_108(a, b);
			}
			if (((ulong)a & (ulong)b) == 0L)
			{
				return false;
			}
			return true;
		}
	}
}
