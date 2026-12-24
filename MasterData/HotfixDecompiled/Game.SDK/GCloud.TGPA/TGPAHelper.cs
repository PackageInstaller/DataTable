namespace GCloud.TGPA
{
	public class TGPAHelper
	{
		public const int DefaultLoop = 1;

		public const int DefaultInterval = 50;

		public const int DefaultAmplitude = 255;

		private static ITGPAService getPlatformService()
		{
			return TGPAServiceAndroid.GetInstance();
		}

		public static int GetVersionCode()
		{
			return getPlatformService().GetVersionCode();
		}

		public static string GetVersionName()
		{
			return getPlatformService().GetVersionName();
		}

		public static void EnableLog(bool enable)
		{
			getPlatformService().EnableLog(enable);
		}

		public static void EnableDebugMode()
		{
			getPlatformService().EnableDebugMode();
		}

		public static void Init()
		{
			getPlatformService().Init();
		}

		public static void RegisterCallback(ITGPACallback callback)
		{
			getPlatformService().RegisterCallback(callback);
		}

		public static void UpdateGameFps(float value)
		{
			getPlatformService().UpdateGameFps(value);
		}

		public static void UpdateGameLatency(float value)
		{
			getPlatformService().UpdateGameLatency(value);
		}

		public static void UpdateGameInfo(GameDataKey key, string value)
		{
			getPlatformService().UpdateGameInfo(key, value);
		}

		public static void UpdateGameInfo(int key, string value)
		{
			getPlatformService().UpdateGameInfo(key, value);
		}

		public static void UpdateGameInfo(int key, int value)
		{
			getPlatformService().UpdateGameInfo(key, value);
		}

		public static void UpdateGameInfo(int key, float value)
		{
			getPlatformService().UpdateGameInfo(key, value);
		}

		public static void UpdateGameInfo(string key, string value)
		{
			getPlatformService().UpdateGameInfo(key, value);
		}

		public static void UpdateGameInfo(Dictionary<GameDataKey, string> dict)
		{
			getPlatformService().UpdateGameInfo(dict);
		}

		public static void UpdateGameInfo(GameDataKey key, int value)
		{
			getPlatformService().UpdateGameInfo(key, value);
		}

		public static void UpdateGameInfo(string key, Dictionary<string, string> dict)
		{
			getPlatformService().UpdateGameInfo(key, dict);
		}

		public static string GetOptCfgStr()
		{
			return getPlatformService().GetOptCfgStr();
		}

		public static string GetDataFromTGPA(string key, string value)
		{
			return getPlatformService().GetDataFromTGPA(key, value);
		}

		public static string CheckDeviceIsReal()
		{
			return getPlatformService().CheckDeviceIsReal();
		}

		public static void ReportUserInfo(Dictionary<string, string> dict)
		{
			getPlatformService().ReportUserInfo(dict);
		}

		[Obsolete("Deprecated since 3.0.2")]
		public static void ReportAllFPSInMatch(List<float> fpsData)
		{
			getPlatformService().ReportAllFPSInMatch(fpsData);
		}

		public static int GetCurrentThreadTid()
		{
			return getPlatformService().GetCurrentThreadTid();
		}

		public static int CheckHapticPlayerSupport(HapticPlayerType playerType)
		{
			return getPlatformService().CheckHapticPlayerSupport(playerType);
		}

		public int CheckHapticAmplitudeSupport()
		{
			return getPlatformService().CheckHapticAmplitudeSupport();
		}

		public static void SetCurrentHapticPlayerType(HapticPlayerType playerType)
		{
			getPlatformService().SetCurrentHapticPlayerType(playerType);
		}

		public static void HapticPlay(string heJson)
		{
			HapticPlay(heJson, 1, 50, 255);
		}

		public static void HapticPlay(string heJson, int loop, int interval, int amplitude)
		{
			getPlatformService().HapticPlay(heJson, loop, interval, amplitude);
		}

		public static void HapticPlayWithFile(string heFilePath)
		{
			HapticPlayWithFile(heFilePath, 1, 50, 255);
		}

		public static void HapticPlayWithFile(string heFilePath, int loop, int interval, int amplitude)
		{
			getPlatformService().HapticPlayWithFile(heFilePath, loop, interval, amplitude);
		}

		public static void HapticStop()
		{
			getPlatformService().HapticStop();
		}
	}
}
