namespace TDM
{
	public abstract class ITDataMaster
	{
		public const int TDM_REPORT_PRIVACY_KV_URL = 0;

		public const int TDM_REPORT_COMMON_KV_URL = 1;

		public const uint TDM_REPORT_DEVICE_INFO_NONE = 0u;

		public const uint TDM_REPORT_DEVICE_INFO_ALL = uint.MaxValue;

		public const uint TDM_REPORT_DEVICE_INFO_QIMEI = 1u;

		public const uint TDM_REPORT_DEVICE_INFO_IDFA = 2u;

		public const uint TDM_REPORT_DEVICE_INFO_IDFV = 4u;

		public const uint TDM_REPORT_DEVICE_INFO_TGTOKEN = 8u;

		public const uint TDM_REPORT_DEVICE_INFO_ANDROIDID = 16u;

		public const uint TDM_REPORT_DEVICE_INFO_OAID = 32u;

		public const uint TDM_REPORT_DEVICE_INFO_XID = 64u;

		public static readonly ITDataMaster Instance = new TDataMaster();

		public abstract void ReleaseInstance();

		public abstract string GetTDMUID();

		public abstract bool Initialize(string appId, string appChannel, bool isTest = false);

		public abstract bool InitializeV2(string appId, string appChannel, string appKey, bool isTest = false);

		public abstract void EnableReport(bool enable);

		public abstract void EnableDeviceInfo(bool enable);

		public abstract void EnableHTTPProxy(bool enable);

		public abstract void SetLogLevel(TLogPriority level);

		public abstract void ReportEvent(int srcId, string eventName, CustomInfo eventInfo);

		public abstract void ReportAppleASAEvent();

		public abstract int RealTimeReportEvent(int srcId, string eventName, CustomInfo eventInfo, bool goOffline = true);

		public abstract void ReportBinary(int srcId, string eventName, byte[] data, int len);

		public abstract int RealTimeReportBinary(int srcId, string eventName, byte[] data, int len, bool goOffline = true);

		public abstract void UploadFile(int srcID, string eventName, byte[] data, int len, string dstFileName, bool forceSaveCOS = true);

		public abstract int UploadFileByCOS(int srcID, string eventName, string fileName, string filePath, ITDataMasterObserver observer);

		public abstract int UploadBinaryByCOS(int srcID, string eventName, string fileName, byte[] data, long length, ITDataMasterObserver observer);

		public abstract string GetSessionID();

		public abstract string GetSDKVersion();

		public abstract void SetRouterAddress(bool isTest, string url);

		public abstract void ReportLogin(int platform, string openid);

		public abstract void ReportLoginV2(int platform, string openid, CustomInfo dataInfo);

		public abstract string GetStringDeviceInfo(string key);

		public abstract long GetLongDeviceInfo(string key);

		public abstract bool GetBoolDeviceInfo(string key);

		public abstract int SetStringDeviceInfo(string key, string value);

		public abstract int SetStringDeviceInfo(string key, long value);

		public abstract int SetStringDeviceInfo(string key, bool value);

		public abstract int SetUserAgentInfo(string value);

		public abstract int EnableDeviceInfoCollect(string key, bool enable);

		public abstract int ReportEventV2(int srcID, string eventName, CustomInfo eventInfo, int hostID, uint devOpt);

		public abstract void FlushCacheData();

		public abstract void AgileReport(bool agile);

		public abstract bool IsEventEmpty();

		public abstract long Plugin_GetTDataMasterPlugin();
	}
}
