namespace UnityEngine.Rendering.Universal
{
	internal static class PlatformAutoDetect
	{
		internal static bool isXRMobile { get; private set; }

		internal static void Initialize()
		{
			if (WrappersManagerImpl.IsPatched(2824))
			{
				WrappersManagerImpl.GetPatch(2824).__Gen_Wrap_262();
			}
			else
			{
				isXRMobile = false;
			}
		}
	}
}
