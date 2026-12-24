namespace Patch
{
	public static class NetUtils
	{
		public static bool IsWifi()
		{
			if (WrappersManagerImpl.IsPatched(344))
			{
				return WrappersManagerImpl.GetPatch(344).__Gen_Wrap_34();
			}
			return Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork;
		}

		public static bool IsAvailable()
		{
			if (WrappersManagerImpl.IsPatched(345))
			{
				return WrappersManagerImpl.GetPatch(345).__Gen_Wrap_34();
			}
			return Application.internetReachability != NetworkReachability.NotReachable;
		}
	}
}
