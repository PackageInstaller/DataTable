namespace GCloud.TGPA
{
	public interface ITGPAService
	{
		int GetVersionCode();

		string GetVersionName();

		void EnableLog(bool enable);

		void EnableDebugMode();

		void Init();

		void RegisterCallback(ITGPACallback callback);

		void UpdateGameFps(float value);

		void UpdateGameLatency(float value);

		void UpdateGameInfo(GameDataKey key, string value);

		void UpdateGameInfo(int key, string value);

		void UpdateGameInfo(int key, int value);

		void UpdateGameInfo(int key, float value);

		void UpdateGameInfo(GameDataKey key, int value);

		void UpdateGameInfo(Dictionary<GameDataKey, string> dict);

		void UpdateGameInfo(string key, string value);

		void UpdateGameInfo(string key, Dictionary<string, string> dict);

		string GetDataFromTGPA(string key, string value);

		string CheckDeviceIsReal();

		int GetCurrentThreadTid();

		string GetOptCfgStr();

		void ReportUserInfo(Dictionary<string, string> dict);

		void ReportAllFPSInMatch(List<float> fpsData);

		int CheckHapticPlayerSupport(HapticPlayerType playerType);

		int CheckHapticAmplitudeSupport();

		void SetCurrentHapticPlayerType(HapticPlayerType playerType);

		void HapticPlay(string heJson, int loop, int interval, int amplitude);

		void HapticPlayWithFile(string heFilePath, int loop, int interval, int amplitude);

		void HapticStop();
	}
}
