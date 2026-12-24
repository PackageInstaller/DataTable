namespace Game.Base.Runtime.Config
{
	public static class RuntimeSettings
	{
		public static bool HideJumpText = (byte)(0) != 0;

		public static bool HideEditor = (byte)(0) != 0;

		public static bool UseAnimStream = (byte)(0) != 0;

		public static bool DisablePreload = (byte)(0) != 0;

		public static bool DeepProfileMode = (byte)(0) != 0;

		public static bool EnableAssetCacheWarningPopup = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public static bool NewbieGuideEnable = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
	}
}
