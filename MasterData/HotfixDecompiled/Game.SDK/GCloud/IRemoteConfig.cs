namespace GCloud
{
	public interface IRemoteConfig
	{
		int GetInt(string key, int defaultValue);

		long GetLong(string key, long defaultValue);

		string GetString(string key, string defaultValue);

		bool GetBool(string key, bool defaultValue);

		double GetDouble(string key, double defaultValue);
	}
}
