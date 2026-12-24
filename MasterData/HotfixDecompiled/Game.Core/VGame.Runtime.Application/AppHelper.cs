namespace VGame.Runtime.Application
{
	public static class AppHelper
	{
		public static void Quit(int exitCode = 0)
		{
			if (WrappersManagerImpl.IsPatched(80))
			{
				WrappersManagerImpl.GetPatch(80).__Gen_Wrap_43(exitCode);
			}
			else
			{
				UnityEngine.Application.Quit(exitCode);
			}
		}
	}
}
