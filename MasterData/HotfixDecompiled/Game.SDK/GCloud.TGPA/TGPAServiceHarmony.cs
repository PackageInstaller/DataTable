namespace GCloud.TGPA
{
	public class TGPAServiceHarmony : ITGPAService
	{
		private static TGPAServiceHarmony mInstance;

		private static object _lock = new object();

		public static TGPAServiceHarmony GetInstance()
		{
			if (mInstance == null)
			{
				lock (_lock)
				{
					if (mInstance == null)
					{
						mInstance = new TGPAServiceHarmony();
					}
				}
			}
			return mInstance;
		}

		public int GetVersionCode()
		{
			return _GetVersionCode();
		}

		public string GetVersionName()
		{
			return _GetVersionName();
		}

		public void EnableLog(bool enable)
		{
			_EnableLog(enable);
		}

		public void EnableDebugMode()
		{
			_EnableDebugMode();
		}

		public void Init()
		{
			_InitSdk();
		}

		public void RegisterCallback(ITGPACallback callback)
		{
			_RegisterCallback(callback);
		}

		public void UpdateGameFps(float value)
		{
			_UpdateGameFps(value);
		}

		public void UpdateGameLatency(float value)
		{
			_UpdateGameLatency(value);
		}

		public void UpdateGameInfo(GameDataKey key, string value)
		{
			UpdateGameInfo((int)key, value);
		}

		public void UpdateGameInfo(int key, string value)
		{
			_UpdateGameInfo(key, value);
		}

		public void UpdateGameInfo(int key, int value)
		{
			_UpdateGameInfo(key, value);
		}

		public void UpdateGameInfo(int key, float value)
		{
			_UpdateGameInfo(key, value);
		}

		public void UpdateGameInfo(GameDataKey key, int value)
		{
			UpdateGameInfo((int)key, value);
		}

		public void UpdateGameInfo(string key, string value)
		{
			_UpdateGameInfo(key, value);
		}

		public void UpdateGameInfo(Dictionary<GameDataKey, string> dict)
		{
			if (dict != null && dict.Count > 0)
			{
				string value = convertDict2JsonStr(dict);
				UpdateGameInfo("MultiGameData", value);
			}
		}

		public void UpdateGameInfo(string key, Dictionary<string, string> dict)
		{
			_UpdateGameInfo(key, dict);
		}

		public string GetDataFromTGPA(string key, string value)
		{
			return _GetDataFromTGPA(key, value);
		}

		public string GetOptCfgStr()
		{
			return GetDataFromTGPA("GetOptCfg", "");
		}

		public string CheckDeviceIsReal()
		{
			return GetDataFromTGPA("CheckDevice", "");
		}

		public int GetCurrentThreadTid()
		{
			int result = -1;
			try
			{
				result = int.Parse(GetDataFromTGPA("GetTid", ""));
			}
			catch (FormatException)
			{
			}
			return result;
		}

		public void ReportUserInfo(Dictionary<string, string> dict)
		{
			UpdateGameInfo("DeviceBind", dict);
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

		private TGPAServiceHarmony()
		{
		}

		private int _GetVersionCode()
		{
			return 0;
		}

		private string _GetVersionName()
		{
			return "0.0.0";
		}

		private void _EnableLog(bool enable)
		{
		}

		private void _EnableDebugMode()
		{
		}

		private void _InitSdk()
		{
		}

		public void _RegisterCallback(ITGPACallback callback)
		{
		}

		private void _UpdateGameFps(float fps)
		{
		}

		private void _UpdateGameLatency(float latency)
		{
		}

		private void _UpdateGameInfo(int key, string value)
		{
		}

		private void _UpdateGameInfo(int key, int value)
		{
		}

		private void _UpdateGameInfo(int key, float value)
		{
		}

		private void _UpdateGameInfo(int key, float[] value)
		{
		}

		private void _UpdateGameInfo(string key, string value)
		{
		}

		private void _UpdateGameInfo(string key, Dictionary<string, string> dict)
		{
		}

		private string _GetDataFromTGPA(string key, string value)
		{
			return "-1";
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
