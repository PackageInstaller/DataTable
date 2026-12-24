namespace Patch
{
	public static class PatchVersions
	{
		public static string ProgramVersion
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(708))
				{
					return WrappersManagerImpl.GetPatch(708).__Gen_Wrap_19();
				}
				return VersionManager.AppVersion;
			}
		}

		public static string PufferResVersion
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(709))
				{
					return WrappersManagerImpl.GetPatch(709).__Gen_Wrap_19();
				}
				return VersionManager.Instance.ResVersion;
			}
		}
	}
}
