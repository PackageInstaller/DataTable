namespace Game.Core
{
	public static class PCWindowController
	{
		public const int DesignWidth = 2560;

		public const int DesignHeight = 1182;

		public static Func<Vector2Int> FullscreenSizeProvider { get; set; }

		public static void Install()
		{
			if (WrappersManagerImpl.IsPatched(61))
			{
				WrappersManagerImpl.GetPatch(61).__Gen_Wrap_28();
			}
		}
	}
}
