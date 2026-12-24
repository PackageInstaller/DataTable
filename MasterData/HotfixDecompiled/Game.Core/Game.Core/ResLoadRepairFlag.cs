namespace Game.Core
{
	public static class ResLoadRepairFlag
	{
		private const string Key = "ResLoadFailedFlag";

		public static void SetResLoadFailed()
		{
			if (WrappersManagerImpl.IsPatched(51))
			{
				WrappersManagerImpl.GetPatch(51).__Gen_Wrap_28();
				return;
			}
			PlayerPrefs.SetInt("ResLoadFailedFlag", 1);
			PlayerPrefs.Save();
		}

		public static bool IsResLoadFailed()
		{
			if (WrappersManagerImpl.IsPatched(52))
			{
				return WrappersManagerImpl.GetPatch(52).__Gen_Wrap_32();
			}
			return PlayerPrefs.GetInt("ResLoadFailedFlag", 0) == 1;
		}

		public static void ClearResLoadFailed()
		{
			if (WrappersManagerImpl.IsPatched(53))
			{
				WrappersManagerImpl.GetPatch(53).__Gen_Wrap_28();
				return;
			}
			PlayerPrefs.DeleteKey("ResLoadFailedFlag");
			PlayerPrefs.Save();
		}
	}
}
