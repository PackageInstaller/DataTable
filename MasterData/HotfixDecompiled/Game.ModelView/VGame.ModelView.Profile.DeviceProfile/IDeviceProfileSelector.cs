namespace VGame.ModelView.Profile.DeviceProfile
{
	public interface IDeviceProfileSelector
	{
		string GetGPUFamily();

		string GetGLVersion();

		string GetDeviceModel();

		string GetDeviceMake();

		string GetOSVersion();

		int GetMemorySizeInGB();

		int GetCPUNumCores();

		int GetCPUMaxFreq();

		void InitData();

		ETCQualityGrade GetDeviceGrade();

		bool IsInBlackList();
	}
}
