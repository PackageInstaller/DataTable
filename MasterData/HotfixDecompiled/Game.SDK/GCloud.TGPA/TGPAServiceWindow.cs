namespace GCloud.TGPA
{
	public class TGPAServiceWindow : ITGPAService
	{
		private static TGPAServiceWindow mInstance;

		private static object _lock = new object();

		public static TGPAServiceWindow GetInstance()
		{
			if (mInstance == null)
			{
				lock (_lock)
				{
					if (mInstance == null)
					{
						mInstance = new TGPAServiceWindow();
					}
				}
			}
			return mInstance;
		}

		public int GetVersionCode()
		{
			return 0;
		}

		public string GetVersionName()
		{
			return "1.0.0";
		}

		public void EnableLog(bool enable)
		{
		}

		public void EnableDebugMode()
		{
		}

		public void Init()
		{
		}

		public void RegisterCallback(ITGPACallback callback)
		{
		}

		public void UpdateGameFps(float value)
		{
		}

		public void UpdateGameLatency(float latency)
		{
		}

		public void UpdateGameInfo(GameDataKey key, string value)
		{
			UpdateGameInfo((int)key, value);
		}

		public void UpdateGameInfo(int key, string value)
		{
		}

		public void UpdateGameInfo(int key, int value)
		{
		}

		public void UpdateGameInfo(int key, float value)
		{
		}

		public void UpdateGameInfo(GameDataKey key, int value)
		{
			UpdateGameInfo((int)key, value);
		}

		public void UpdateGameInfo(Dictionary<GameDataKey, string> dict)
		{
		}

		public void UpdateGameInfo(string key, string value)
		{
		}

		public void UpdateGameInfo(string key, Dictionary<string, string> dict)
		{
		}

		public string GetDataFromTGPA(string key, string value)
		{
			return "-1";
		}

		public string CheckDeviceIsReal()
		{
			return "-1";
		}

		public string GetOptCfgStr()
		{
			return "-1";
		}

		public int GetCurrentThreadTid()
		{
			return -1;
		}

		public void ReportUserInfo(Dictionary<string, string> dict)
		{
		}

		public void ReportAllFPSInMatch(List<float> fpsData)
		{
		}

		public int CheckHapticPlayerSupport(HapticPlayerType playerType)
		{
			return -1;
		}

		public int CheckHapticAmplitudeSupport()
		{
			return -1;
		}

		public void SetCurrentHapticPlayerType(HapticPlayerType playerType)
		{
		}

		public void HapticPlay(string heJson, int loop, int interval, int amplitude)
		{
		}

		public void HapticPlayWithFile(string heFilePath, int loop, int interval, int amplitude)
		{
		}

		public void HapticStop()
		{
		}
	}
}
