namespace GUA
{
	public interface ICrashService
	{
		event OnStringRetEventHandler<GUABaseResult> CrashBaseRetEvents;

		void LogInfo(int level, string tag, string log);

		void SetUserValue(string k, string v);

		void SetUserId(string userId);

		void SetCrashCallback();

		void InitCrash();

		void SetAutoReportLogLevel(int level);

		void ReportException(int type, string exceptionName, string exceptionMsg, string exceptionStack, Dictionary<string, string> extInfo);

		void CloseCrashReport();
	}
}
