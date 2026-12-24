namespace VGame.RenderCore
{
	[Preserve]
	public static class RenderCoreRuntimeInitialization
	{
		private static bool s_Initialized;

		[Preserve]
		public static void Initialize()
		{
			if (!s_Initialized)
			{
				switch (0)
				{
				}
				SeparateUIFeature.ResetRuntimeState();
				DynamicSmearRuntime.UninstallLoop();
				s_Initialized = (byte)(1) != 0;
			}
		}
	}
}
