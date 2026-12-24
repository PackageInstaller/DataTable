namespace GUA
{
	public static class UnionAdapterAPI
	{
		private static ISDKService SdkService;

		public static void Init()
		{
			SdkService = SDKService.Instance;
			SdkService.Init();
		}

		public static bool IsDebug()
		{
			return SDKService.Instance.IsDebug();
		}

		public static void SetDebug(bool isdebug)
		{
			SDKService.Instance.SetDebug(isdebug);
		}

		public static IAccountService GetAccountService()
		{
			return SdkService.GetAccountService();
		}

		public static IFriendService GetFriendService()
		{
			return SdkService.GetFriendService();
		}

		public static IExtendService GetExtendService()
		{
			return SdkService.GetExtendService();
		}

		public static ICrashService GetCrashService()
		{
			return SdkService.GetCrashService();
		}

		public static INoticeService GetNoticeService()
		{
			return SdkService.GetNoticeService();
		}

		public static IPushService GetPushService()
		{
			return SdkService.GetPushService();
		}

		public static IReportService GetReportService()
		{
			return SdkService.GetReportService();
		}

		public static IToolsService GetToolsService()
		{
			return SdkService.GetToolsService();
		}

		public static IWebViewService GetWebViewService()
		{
			return SdkService.GetWebViewService();
		}

		public static void UnInstall()
		{
			SdkService.UnInstall();
		}

		public static void UpdateSDK()
		{
			SdkService.UpdateSDK();
		}

		public static void SetDefaultUserStorage(string dir)
		{
			SdkService.SetDefaultUserStorage(dir);
		}

		public static void SetDefaultSharedStorage(string dir)
		{
			SdkService.SetDefaultSharedStorage(dir);
		}
	}
}
