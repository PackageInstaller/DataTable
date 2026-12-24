namespace GUA
{
	public interface ISDKService
	{
		void Init();

		bool IsDebug();

		void SetDebug(bool isdebug);

		IAccountService GetAccountService();

		IFriendService GetFriendService();

		IExtendService GetExtendService();

		ICrashService GetCrashService();

		INoticeService GetNoticeService();

		IPushService GetPushService();

		IReportService GetReportService();

		IToolsService GetToolsService();

		IWebViewService GetWebViewService();

		void UnInstall();

		void UpdateSDK();

		void SetDefaultUserStorage(string dir);

		void SetDefaultSharedStorage(string dir);
	}
}
