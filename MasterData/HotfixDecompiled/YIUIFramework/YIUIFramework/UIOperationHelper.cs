namespace YIUIFramework
{
	public static class UIOperationHelper
	{
		public static bool IsPlaying()
		{
			if (WrappersManagerImpl.IsPatched(2416))
			{
				return WrappersManagerImpl.GetPatch(2416).__Gen_Wrap_451();
			}
			if (Application.isPlaying)
			{
				if (SingletonMgr.IsQuitting)
				{
					return false;
				}
				return true;
			}
			return false;
		}

		public static bool RunTimeCheckIsPlaying(bool log = true)
		{
			if (WrappersManagerImpl.IsPatched(2418))
			{
				return WrappersManagerImpl.GetPatch(2418).__Gen_Wrap_365(log);
			}
			if (IsPlaying())
			{
				if (log)
				{
					UnityEngine.Debug.LogError("当前正在运行时 请不要在运行时使用");
				}
				return false;
			}
			return true;
		}
	}
}
