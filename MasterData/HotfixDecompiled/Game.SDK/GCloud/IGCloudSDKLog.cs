namespace GCloud
{
	public interface IGCloudSDKLog
	{
		void SetLogLevel(string sdkName, ALogPriority logLevel);

		void SetAllLogLevel(ALogPriority logLevel);
	}
}
