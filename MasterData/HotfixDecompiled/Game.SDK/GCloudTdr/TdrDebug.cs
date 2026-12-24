namespace GCloudTdr
{
	public class TdrDebug
	{
		public static void tdrTrace()
		{
			StackTrace stackTrace = new StackTrace(fNeedFileInfo: true);
			for (int i = 1; i < stackTrace.FrameCount; i++)
			{
				if (stackTrace.GetFrame(i).GetFileName() != null)
				{
					Console.WriteLine("TSF4G_TRACE:  " + stackTrace.GetFrame(i).ToString());
				}
			}
		}
	}
}
