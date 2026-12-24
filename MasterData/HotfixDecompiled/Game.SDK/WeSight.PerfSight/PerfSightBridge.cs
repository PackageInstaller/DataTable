namespace WeSight.PerfSight
{
	public class PerfSightBridge
	{
		private enum PostValueType
		{
			kNone,
			kInt,
			kIntInt,
			kIntIntInt,
			kFloat,
			kFloatFloat,
			kFloatFloatFloat
		}

		public static int InitContext(string appId, bool debug)
		{
			return 0;
		}

		public static void MarkLevelLoad(string sceneId)
		{
		}

		public static void MarkLevelLoadCompleted()
		{
		}

		public static void MarkLevelFin()
		{
		}

		public static void SetOpenId(string openId)
		{
		}

		public static void SetAppVersion(string appVersion)
		{
		}

		public static void SetQuality(int quality)
		{
		}

		public static void SetDefinedDeviceClass(int deviceClass)
		{
		}

		public static void SetVersionName(string versionName)
		{
		}

		public static void SetStrategy(Strategy strategy)
		{
		}

		public static void SetStrategyById(StrategyId strategy_id, int strategy_value)
		{
		}

		public static void SetServerUrl(string url)
		{
		}

		public static void BeginTupleWrap(string tupleName)
		{
		}

		public static void EndTupleWrap()
		{
		}

		public static void PostValueF(string category, string key, float a, uint frameIdx)
		{
		}

		public static void PostValueF(string category, string key, float a, float b, uint frameIdx)
		{
		}

		public static void PostValueF(string category, string key, float a, float b, float c, uint frameIdx)
		{
		}

		public static void PostValueI(string category, string key, int a, uint frameIdx)
		{
		}

		public static void PostValueI(string category, string key, int a, int b, uint frameIdx)
		{
		}

		public static void PostValueI(string category, string key, int a, int b, int c, uint frameIdx)
		{
		}

		public static void PostValueS(string category, string key, string value, uint frameIdx)
		{
		}

		public static void PostEvent(int key, string value)
		{
		}

		public static void PostFrame(float delta_time, uint frameIdx)
		{
		}

		public static void PostNetworkLatency(int latency, string customValue, string serverInfo)
		{
		}

		public static void PostStepEvent(string category, int step_id, int status, int code, string msg, string ext_defined_key, bool authorize, bool finish)
		{
		}

		public static void LinkLastSession(bool enable)
		{
		}

		public static void BeginTag(string tag_name)
		{
		}

		public static void EndTag()
		{
		}

		public static void BeginExtTag(string tag_name)
		{
		}

		public static void EndExtTag(string tag_name)
		{
		}

		public static void BeginExclude()
		{
		}

		public static void EndExclude()
		{
		}

		public static void SetMatchId(string matchId)
		{
		}

		public static void SetTargetFrameRate(int framerate)
		{
		}

		public static void SetPostValueStrMaxLen(int length)
		{
		}

		public static int CheckDCLSByString(string config, string json)
		{
			return 0;
		}

		public static int CheckDCLSByQcc(string config, string path)
		{
			return 0;
		}

		public static void SetResourceVersion(string version)
		{
		}

		public static bool ISKVMsgQueueFull()
		{
			return false;
		}

		public static void SetDeviceInfoInitSuccessCallBack(WindowsDeviceInfoInitCallBack callback)
		{
		}

		public static string GetDeviceInfo(int type)
		{
			return "";
		}

		public static int GetDeviceRamInMb()
		{
			return 0;
		}

		public static void SetDefaultQuality(int quality)
		{
		}

		public static void ReportDataInTime(byte[] data, int size)
		{
		}
	}
}
