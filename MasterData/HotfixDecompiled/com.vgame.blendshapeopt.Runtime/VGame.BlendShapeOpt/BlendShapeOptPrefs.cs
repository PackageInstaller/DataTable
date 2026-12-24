namespace VGame.BlendShapeOpt
{
	public static class BlendShapeOptPrefs
	{
		public const string EditModeAutoBootstrapKey = "VGame.BlendShape.EditModeAutoBootstrap";

		public const string VerboseLoggingKey = "VGame.BlendShape.VerboseLogging";

		public static bool EditModeAutoBootstrap
		{
			get
			{
				return PlayerPrefs.GetInt("VGame.BlendShape.EditModeAutoBootstrap", 0) != 0;
			}
			set
			{
				PlayerPrefs.SetInt("VGame.BlendShape.EditModeAutoBootstrap", value ? 1 : 0);
				PlayerPrefs.Save();
			}
		}

		public static bool VerboseLogging
		{
			get
			{
				return PlayerPrefs.GetInt("VGame.BlendShape.VerboseLogging", 0) != 0;
			}
			set
			{
				PlayerPrefs.SetInt("VGame.BlendShape.VerboseLogging", value ? 1 : 0);
				PlayerPrefs.Save();
			}
		}
	}
}
