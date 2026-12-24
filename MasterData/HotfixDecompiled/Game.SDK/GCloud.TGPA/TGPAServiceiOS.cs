namespace GCloud.TGPA
{
	public class TGPAServiceiOS : ITGPAService
	{
		private static TGPAServiceiOS mInstance;

		private static object _lock = new object();

		public static TGPAServiceiOS GetInstance()
		{
			if (mInstance == null)
			{
				lock (_lock)
				{
					if (mInstance == null)
					{
						mInstance = new TGPAServiceiOS();
					}
				}
			}
			return mInstance;
		}

		private TGPAServiceiOS()
		{
		}

		public int GetVersionCode()
		{
			return 0;
		}

		public string GetVersionName()
		{
			return "0.0.0";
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

		private bool checkGameDataNeedSend(GameDataKey key)
		{
			switch (key)
			{
			case GameDataKey.OpenID:
			case GameDataKey.FrameMiss:
			case GameDataKey.Recording:
			case GameDataKey.ServerIP:
			case GameDataKey.LoadTrunk:
			case GameDataKey.BloomArea:
			case GameDataKey.MTR:
			case GameDataKey.KillReport:
			case GameDataKey.HeavyThreadTid:
				return false;
			default:
				return true;
			}
		}

		public void UpdateGameInfo(GameDataKey key, string value)
		{
		}

		public void UpdateGameInfo(Dictionary<GameDataKey, string> dict)
		{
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

		public void UpdateGameInfo(string key, string value)
		{
		}

		public void UpdateGameInfo(GameDataKey key, int value)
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
			return "{\"result\": 0}";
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
			return 0;
		}

		public int CheckHapticAmplitudeSupport()
		{
			return 0;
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

		private string convertDict2JsonStr(Dictionary<GameDataKey, string> dict)
		{
			string text = "{";
			foreach (KeyValuePair<GameDataKey, string> item in dict)
			{
				text += $"\"{(int)item.Key}\":\"{item.Value}\",";
			}
			return text.TrimEnd(',') + "}";
		}

		private string convertDict2JsonStr(Dictionary<string, string> dict)
		{
			string text = "{";
			foreach (KeyValuePair<string, string> item in dict)
			{
				text += $"\"{item.Key}\":\"{item.Value}\",";
			}
			return text.TrimEnd(',') + "}";
		}
	}
}
