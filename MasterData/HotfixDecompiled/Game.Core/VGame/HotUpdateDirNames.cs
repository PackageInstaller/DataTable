namespace VGame
{
	public static class HotUpdateDirNames
	{
		public const string ResUpdate = "ResUpdate";

		public const string ResPuffer = "ResPuffer";

		public static string PlatformDir
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(68))
				{
					return WrappersManagerImpl.GetPatch(68).__Gen_Wrap_9();
				}
				return "Android";
			}
		}
	}
}
