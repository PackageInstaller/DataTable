namespace GCloud.TGPA
{
	public class TGPAServiceAndroid : ITGPAService
	{
		private static TGPAServiceAndroid mInstance;

		private static object _lock = new object();

		private bool IsOK;

		private const int FpsMaxCount = 5;

		private float[] fpsArr = new float[5];

		private float lastFps;

		private int fpsCount;

		private const int LatencyMaxCount = 10;

		private float[] latencyArr = new float[10];

		private float lastLatency;

		private int latencyCount;

		public static TGPAServiceAndroid GetInstance()
		{
			if (mInstance == null)
			{
				lock (_lock)
				{
					if (mInstance == null)
					{
						mInstance = new TGPAServiceAndroid();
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
			int num = _HapticSupport();
			switch (playerType)
			{
			case HapticPlayerType.AndroidPatternPlayer:
				switch (num)
				{
				case 1:
				case 3:
					return 1;
				case -1:
					return -1;
				default:
					return 0;
				}
			case HapticPlayerType.StandardHapticPlayer:
				return num switch
				{
					1 => 0, 
					-1 => -1, 
					_ => 0, 
				};
			default:
				return 0;
			}
		}

		public int CheckHapticAmplitudeSupport()
		{
			return _HapticAmplitudeSupport();
		}

		public void SetCurrentHapticPlayerType(HapticPlayerType playerType)
		{
			if (playerType == HapticPlayerType.AndroidPatternPlayer)
			{
				UpdateGameInfo("UseNonRichTap", "1");
			}
			else
			{
				UpdateGameInfo("UseNonRichTap", "0");
			}
		}

		public void HapticPlay(string heJson, int loop, int interval, int amplitude)
		{
			_HapticPlay(heJson, loop, interval, amplitude);
		}

		public void HapticPlayWithFile(string heFilePath, int loop, int interval, int amplitude)
		{
			_HapticPlayWithFile(heFilePath, loop, interval, amplitude);
		}

		public void HapticStop()
		{
			_HapticStop();
		}

		private TGPAServiceAndroid()
		{
			IsOK = TGPA_CanWork();
		}

		private int _GetVersionCode()
		{
			if (IsOK)
			{
				return TGPA_GetVersionCode();
			}
			return 0;
		}

		private string _GetVersionName()
		{
			if (IsOK)
			{
				return TGPA_GetVersionName();
			}
			return "0.0.0";
		}

		private void _EnableLog(bool enable)
		{
			if (IsOK)
			{
				TGPA_EnableLog(enable);
			}
		}

		private void _EnableDebugMode()
		{
			if (IsOK)
			{
				TGPA_EnableDebugMode();
			}
		}

		private void _InitSdk()
		{
			if (IsOK)
			{
				TGPA_UpdateGameInfoSS("GPU", SystemInfo.graphicsDeviceName);
				TGPA_InitUnity();
			}
		}

		private void _RegisterCallback(ITGPACallback callback)
		{
			if (IsOK)
			{
				TGPAGameComponent.Instance.SetGameCallback(callback);
				TGPA_RegisterCallback();
			}
		}

		private void _UpdateGameFps(float fps)
		{
			if (IsOK)
			{
				if (checkFpsLevel(fps))
				{
					TGPA_UpdateGameInfoII(5, (int)fps);
				}
				fpsCount++;
				fpsArr[fpsCount - 1] = fps;
				if (fpsCount == 5)
				{
					TGPA_UpdateGameInfoIFL(5, fpsArr, 5);
					fpsCount = 0;
				}
			}
		}

		private void _UpdateGameLatency(float latency)
		{
			if (IsOK)
			{
				latencyCount++;
				latencyArr[latencyCount - 1] = latency;
				if (latencyCount == 10)
				{
					TGPA_UpdateGameInfoIFL(12, latencyArr, 10);
					latencyCount = 0;
				}
			}
		}

		private void _UpdateGameInfo(int key, string value)
		{
			if (IsOK)
			{
				TGPA_UpdateGameInfoIS(key, value);
			}
		}

		private void _UpdateGameInfo(int key, int value)
		{
			if (IsOK)
			{
				TGPA_UpdateGameInfoII(key, value);
			}
		}

		private void _UpdateGameInfo(int key, float value)
		{
			if (IsOK)
			{
				TGPA_UpdateGameInfoIF(key, value);
			}
		}

		private void _UpdateGameInfo(int key, float[] value)
		{
			if (IsOK)
			{
				TGPA_UpdateGameInfoIFL(key, value, value.Length);
			}
		}

		private void _UpdateGameInfo(string key, string value)
		{
			if (IsOK)
			{
				TGPA_UpdateGameInfoSS(key, value);
			}
		}

		private void _UpdateGameInfo(string key, Dictionary<string, string> dict)
		{
			if (IsOK && dict != null && dict.Count > 0)
			{
				string value = convertDict2JsonStr(dict);
				_UpdateGameInfo(key, value);
			}
		}

		private string _GetDataFromTGPA(string key, string value)
		{
			if (IsOK)
			{
				return TGPA_GetDataFromTGPA(key, value);
			}
			return "-1";
		}

		private int _HapticSupport()
		{
			if (IsOK)
			{
				return TGPA_HapticSupport();
			}
			return -1;
		}

		private int _HapticAmplitudeSupport()
		{
			if (IsOK)
			{
				return TGPA_HapticAmplitudeSupport();
			}
			return -1;
		}

		private void _HapticPlay(string heJson, int loop, int interval, int amplitude)
		{
			if (IsOK)
			{
				TGPA_HapticPlay(heJson, loop, interval, amplitude);
			}
		}

		private void _HapticPlayWithFile(string heFilePath, int loop, int interval, int amplitude)
		{
			if (IsOK)
			{
				TGPA_HapticPlayWithFile(heFilePath, loop, interval, amplitude);
			}
		}

		private void _HapticStop()
		{
			if (IsOK)
			{
				TGPA_HapticStop();
			}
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

		private bool checkFpsLevel(float fps)
		{
			bool result = false;
			if (Math.Abs(fps - lastFps) >= 5f)
			{
				result = true;
			}
			lastFps = fps;
			return result;
		}

		[DllImport("tgpa", ExactSpelling = true)]
		private static extern bool TGPA_CanWork();

		[DllImport("tgpa", ExactSpelling = true)]
		private static extern void TGPA_InitUnity();

		[DllImport("tgpa", ExactSpelling = true)]
		private static extern void TGPA_RegisterCallback();

		[DllImport("tgpa", ExactSpelling = true)]
		private static extern int TGPA_GetVersionCode();

		[DllImport("tgpa", ExactSpelling = true)]
		private static extern void TGPA_EnableLog(bool enable);

		[DllImport("tgpa", ExactSpelling = true)]
		private static extern void TGPA_EnableDebugMode();

		[DllImport("tgpa", ExactSpelling = true)]
		private static extern void TGPA_UpdateGameInfoII(int key, int value);

		[DllImport("tgpa", ExactSpelling = true)]
		private static extern void TGPA_UpdateGameInfoIF(int key, float value);

		[DllImport("tgpa", ExactSpelling = true)]
		private static extern void TGPA_UpdateGameInfoIFL(int key, float[] value, int len);

		[DllImport("tgpa", ExactSpelling = true)]
		private static extern void TGPA_UpdateGameInfoIS(int key, string value);

		[DllImport("tgpa", ExactSpelling = true)]
		private static extern void TGPA_UpdateGameInfoSS(string key, string value);

		[DllImport("tgpa", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, ExactSpelling = true)]
		private static extern string TGPA_GetVersionName();

		[DllImport("tgpa", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, ExactSpelling = true)]
		private static extern string TGPA_GetDataFromTGPA(string key, string value);

		[DllImport("tgpa", ExactSpelling = true)]
		private static extern int TGPA_HapticSupport();

		[DllImport("tgpa", ExactSpelling = true)]
		private static extern int TGPA_HapticAmplitudeSupport();

		[DllImport("tgpa", ExactSpelling = true)]
		private static extern void TGPA_HapticPlay(string heJson, int loop, int interval, int amplitude);

		[DllImport("tgpa", ExactSpelling = true)]
		private static extern void TGPA_HapticPlayWithFile(string heFilePath, int loop, int interval, int amplitude);

		[DllImport("tgpa", ExactSpelling = true)]
		private static extern void TGPA_HapticStop();
	}
}
