namespace GUA
{
	public class SDKService : ISDKService
	{
		private static bool initialized;

		public static readonly SDKService Instance = new SDKService();

		public bool IsDebug()
		{
			return GCloud.MSDK.MSDK.isDebug;
		}

		public void SetDebug(bool isdebug)
		{
			GCloud.MSDK.MSDK.isDebug = isdebug;
		}

		public void Init()
		{
			if (!initialized)
			{
				initialized = true;
				if (GCloud.MSDK.MSDK.isDebug)
				{
					MSDKLog.SetLevel(MSDKLog.Level.Log);
				}
				else
				{
					MSDKLog.SetLevel(MSDKLog.Level.Error);
				}
				MSDKMessageCenter.Instance.Init();
				MSDKCrashService.Instance.InitCrash();
				MSDKLog.Log("MSDK initialed !");
			}
		}

		public IAccountService GetAccountService()
		{
			return MSDKAccountService.Instance;
		}

		public IFriendService GetFriendService()
		{
			return MSDKFriendService.Instance;
		}

		public IExtendService GetExtendService()
		{
			return MSDKExtendService.Instance;
		}

		public ICrashService GetCrashService()
		{
			return MSDKCrashService.Instance;
		}

		public INoticeService GetNoticeService()
		{
			return MSDKNoticeService.Instance;
		}

		public IPushService GetPushService()
		{
			return MSDKPushService.Instance;
		}

		public IReportService GetReportService()
		{
			return MSDKReportService.Instance;
		}

		public IToolsService GetToolsService()
		{
			return MSDKToolsService.Instance;
		}

		public IWebViewService GetWebViewService()
		{
			return MSDKWebViewService.Instance;
		}

		public void UnInstall()
		{
		}

		public void UpdateSDK()
		{
			MSDKLog.Log("Waring : function not support");
		}

		public void SetDefaultUserStorage(string dir)
		{
			MSDKLog.Log("Waring : function not support");
		}

		public void SetDefaultSharedStorage(string dir)
		{
			MSDKLog.Log("Waring : function not support");
		}
	}
}
