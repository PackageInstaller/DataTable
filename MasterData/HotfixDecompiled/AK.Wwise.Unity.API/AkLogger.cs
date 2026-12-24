public class AkLogger
{
	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	public delegate void ErrorLoggerInteropDelegate([MarshalAs(UnmanagedType.LPStr)] string message);

	private static AkLogger ms_Instance = new AkLogger();

	private ErrorLoggerInteropDelegate errorLoggerDelegate = WwiseInternalLogError;

	public static AkLogger Instance => ms_Instance;

	private AkLogger()
	{
		if (ms_Instance == null)
		{
			ms_Instance = this;
			AkSoundEngine.SetErrorLogger(errorLoggerDelegate);
		}
	}

	~AkLogger()
	{
		if (ms_Instance == this)
		{
			ms_Instance = null;
			errorLoggerDelegate = null;
			AkSoundEngine.SetErrorLogger();
		}
	}

	public void Init()
	{
	}

	[MonoPInvokeCallback(typeof(ErrorLoggerInteropDelegate))]
	public static void WwiseInternalLogError(string message)
	{
		UnityEngine.Debug.LogErrorFormat("Wwise: {0}", message);
	}

	public static void Message(string message)
	{
		UnityEngine.Debug.LogFormat("WwiseUnity: {0}", message);
	}

	public static void Warning(string message)
	{
		UnityEngine.Debug.LogWarningFormat("WwiseUnity: {0}", message);
	}

	public static void Error(string message)
	{
		UnityEngine.Debug.LogErrorFormat("WwiseUnity: {0}", message);
	}
}
