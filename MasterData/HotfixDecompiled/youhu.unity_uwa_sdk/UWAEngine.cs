public class UWAEngine
{
	public enum DumpType
	{
		ManagedHeap = 1,
		Lua = 2,
		Resources = 4,
		Overdraw = 8
	}

	public enum Mode
	{
		Overview = 0,
		Mono = 1,
		[Obsolete("'Assets' mode is now renamed as 'Resources' mode.")]
		Assets = 2,
		Resources = Assets,
		Lua = 3,
		Gpu = 4,
		Unset = 5
	}

	public enum SdkMemType
	{
		Lua,
		Wwise
	}

	public static Action OnStart;

	public static Action OnStop;

	public static int FrameId;

	public static bool AutoLaunch => false;

	[Conditional("ENABLE_UWA_SDK")]
	public static void AutoStart()
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void StaticInit(bool poco = false)
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void Start(Mode mode)
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void Stop()
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void PushSample(string sampleName)
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void PopSample()
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void LogValue(string valueName, float value)
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void LogValue(string valueName, Vector3 value)
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void LogValue(string valueName, int value)
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void LogValue(string valueName, bool value)
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void AddMarker(string valueName)
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void SetMemoryKB(SdkMemType type, int memory)
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void SetOverrideLuaLib(string luaLib)
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void SetOverrideLuaState(object luaState)
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void Upload(Action<bool, string> callback, string user, string password, string projectName, int timeLimitS)
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void Upload(Action<bool, string> callback, string user, string password, int projectId, int timeLimitS)
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void Tag(string tag)
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void Note(string note)
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void AddMeta(string key, string value)
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void SetUIActive(bool active)
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void SetLogTrack(bool active)
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void Dump(DumpType t)
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void SetOverrideAndroidActivity(object activity)
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void SetConfig(string startConfig)
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void SetUWAToolsIP(string ip, bool usePipeline = false)
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void RegisterUnityProfilerRecorderProvider(object provider)
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void UnregisterUnityProfilerRecorderProvider(object provider)
	{
	}

	[Conditional("ENABLE_UWA_SDK")]
	public static void SetBundleVersion(string version)
	{
	}
}
