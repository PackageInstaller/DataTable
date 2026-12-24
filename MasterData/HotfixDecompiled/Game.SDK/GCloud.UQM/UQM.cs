namespace GCloud.UQM
{
	public class UQM
	{
		public const string LibName = "CrashSight";

		private static bool initialized;

		public static bool isDebug = true;

		public static void Init()
		{
			if (!initialized)
			{
				initialized = true;
				if (isDebug)
				{
					UQMLog.SetLevel(UQMLog.Level.Log);
				}
				else
				{
					UQMLog.SetLevel(UQMLog.Level.Error);
				}
				UQMLog.Log("UQM initialed !");
			}
		}
	}
}
