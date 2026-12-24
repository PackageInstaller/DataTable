namespace GCloud
{
	public class GCloudGameLog
	{
		public static readonly GCloudGameLog Instance = new GCloudGameLog();

		private GCloudGameLog()
		{
		}

		public void SetLogLevel(ALogPriority logLevel)
		{
			gcloud_log_set_loglevel((int)logLevel);
		}

		public ALogPriority GetLogLevel()
		{
			return (ALogPriority)gcloud_log_get_loglevel();
		}

		public void SetOption(string key, int value)
		{
			gcloud_log_set_option_int(key, value);
		}

		public void SetOption(string key, string value)
		{
			gcloud_log_set_option_str(key, value);
		}

		public void Init()
		{
			gcloud_log_init();
		}

		public void Log(ALogPriority pri, string log, string file = "", int line = 0, string function = "", string tag = "")
		{
			gcloud_log_logx((int)pri, log, file, line, function, tag);
		}

		public void RemoveLogFile(int hoursAgo, int logFileNumLimit)
		{
			gcloud_log_remove_logfile(hoursAgo, logFileNumLimit);
		}

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_log_set_loglevel(int logLevel);

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern int gcloud_log_get_loglevel();

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_log_set_option_int(string key, int value);

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_log_set_option_str(string key, string value);

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_log_init();

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_log_logx(int pri, string log, string file, int line, string function, string tag);

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_log_remove_logfile(int hoursAgo, int logFileNumLimit);
	}
}
