namespace UnityEngine.Rendering
{
	public static class XRGraphicsAutomatedTests
	{
		public static bool running = false;

		private static bool activatedFromCommandLine
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1826))
				{
					return WrappersManagerImpl.GetPatch(1826).__Gen_Wrap_15();
				}
				return false;
			}
		}

		public static bool enabled { get; } = activatedFromCommandLine;

		internal static void OverrideLayout(XRLayout layout, Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(84))
			{
				WrappersManagerImpl.GetPatch(84).__Gen_Wrap_7(layout, camera);
			}
		}
	}
}
