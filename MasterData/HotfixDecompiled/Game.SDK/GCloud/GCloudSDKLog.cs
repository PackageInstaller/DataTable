namespace GCloud
{
	public class GCloudSDKLog : IGCloudSDKLog
	{
		public static readonly GCloudSDKLog Instance = new GCloudSDKLog();

		private GCloudSDKLog()
		{
		}

		public void SetLogLevel(string sdkName, ALogPriority logLevel)
		{
			GCloudSDKLog_setLogLevel(sdkName, (int)logLevel);
		}

		public void SetAllLogLevel(ALogPriority logLevel)
		{
			GCloudSDKLog_setAllLogLevel((int)logLevel);
		}

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern void GCloudSDKLog_setLogLevel(string sdkName, int logLevel);

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern void GCloudSDKLog_setAllLogLevel(int logLevel);
	}
}
