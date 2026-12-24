public sealed class CrashSightAgent
{
	public delegate void LogCallbackDelegate(string condition, string stackTrace, LogType type);

	private static string crashUploadUrl = string.Empty;

	public static List<int> callbackThreads = new List<int>();

	public static object callbackThreadsLock = new object();

	private static bool _isInitialized = false;

	private static LogType _autoReportLogLevel = LogType.Error;

	private static bool _debugMode = false;

	private static bool _autoQuitApplicationAfterReport = false;

	private static Func<Dictionary<string, string>> _LogCallbackExtrasHandler;

	private static bool _uncaughtAutoReportOnce = false;

	public static bool AutoQuitApplicationAfterReport => _autoQuitApplicationAfterReport;

	public static bool IsInitialized => _isInitialized;

	private static event LogCallbackDelegate _LogCallbackEventHandler;

	public static void InitWithAppId(string appId)
	{
		if (IsInitialized)
		{
			DebugLog(null, "CrashSightAgent has already been initialized.");
		}
		else if (!string.IsNullOrEmpty(appId))
		{
			UQMCrash.InitWithAppId(appId);
			DebugLog(null, "Initialized with app id: " + appId + " crashUploadUrl: " + crashUploadUrl);
			_RegisterExceptionHandler();
		}
	}

	public static void ReportException(Exception e, string message)
	{
		if (IsInitialized)
		{
			DebugLog(null, "Report exception: " + message + "\n------------\n" + e?.ToString() + "\n------------");
			_HandleException(e, message, uncaught: false);
		}
	}

	public static void ReportException(string name, string message, string stackTrace)
	{
		if (IsInitialized)
		{
			DebugLog(null, "Report exception: " + name + " " + message + " \n" + stackTrace);
			_HandleException(LogType.Exception, name, message, stackTrace, uncaught: false, CSReportType.InterfaceReport);
		}
	}

	public static void ReportException(int type, string exceptionName, string exceptionMsg, string exceptionStack, Dictionary<string, string> extInfo, int dumpNativeType = 0, string errorAttachmentPath = "")
	{
		if (IsInitialized)
		{
			UQMCrash.ReportException(type, exceptionName, exceptionMsg, exceptionStack, extInfo, dumpNativeType, errorAttachmentPath);
		}
	}

	public static void SetUserId(string userId)
	{
		if (IsInitialized)
		{
			DebugLog(null, "Set user id: " + userId);
			UQMCrash.SetUserId(userId);
		}
	}

	public static void AddSceneData(string key, string value)
	{
		if (IsInitialized)
		{
			DebugLog(null, "Add scene data: [" + key + ", " + value + "]");
			UQMCrash.AddSceneData(key, value);
		}
	}

	public static void SetUserValue(string key, int value)
	{
		AddSceneData("I#" + key, value.ToString() ?? "");
	}

	public static void SetUserValue(string key, string value)
	{
		AddSceneData("K#" + key, value);
	}

	public static void SetUserValue(string key, string[] value)
	{
		string value2 = string.Join("#", value);
		AddSceneData("S#" + key, value2);
	}

	public static void SetAppVersion(string appVersion)
	{
		DebugLog(null, "Set app version: " + appVersion);
		UQMCrash.SetAppVersion(appVersion);
	}

	public static void ConfigCrashServerUrl(string crashServerUrl)
	{
		DebugLog(null, "Config crashServerUrl:" + crashServerUrl);
		UQMCrash.ConfigCrashServerUrl(crashServerUrl);
	}

	public static void SetLogPath(string logPath)
	{
		UQMCrash.SetLogPath(logPath);
	}

	public static void ConfigDebugMode(bool enable)
	{
		_debugMode = enable;
		UQMCrash.ConfigDebugMode(enable);
		DebugLog(null, (enable ? "Enable" : "Disable") + " the log message print to console");
	}

	public static void SetDeviceId(string deviceId)
	{
		UQMCrash.SetDeviceId(deviceId);
	}

	public static void ConfigCrashReporter(int logLevel)
	{
		UQMCrash.ConfigAutoReportLogLevel(logLevel);
	}

	public static void ConfigCrashReporter(CSLogSeverity logLevel)
	{
		UQMCrash.ConfigAutoReportLogLevel((int)logLevel);
	}

	public static void PrintLog(CSLogSeverity level, string format, params object[] args)
	{
		if (!string.IsNullOrEmpty(format))
		{
			if (args == null || args.Length == 0)
			{
				UQMCrash.LogRecord((int)level, format);
			}
			else
			{
				UQMCrash.LogRecord((int)level, string.Format(format, args));
			}
		}
	}

	public static void TestNativeCrash()
	{
		if (IsInitialized)
		{
			DebugLog(null, "test native crash");
			UQMCrash.TestNativeCrash();
		}
	}

	public static void SetEnvironmentName(string serverEnv)
	{
		UQMCrash.SetServerEnv(serverEnv);
	}

	public static void EnableAnrMonitor(int timeoutMs = 5000)
	{
		CrashSightAnrMonitor.Start(timeoutMs);
	}

	public static void DisableAnrMonitor()
	{
		CrashSightAnrMonitor.Stop();
	}

	public static void RegisterCrashCallback(CrashSightCallback callback)
	{
		if (callback != null)
		{
			UQMCrash.CrashBaseRetEvent += callback.OnCrashBaseRetEvent;
			UQMCrash.ConfigCallBack();
		}
		else
		{
			DebugLog(null, "RegisterCallback failed: callback is null.");
		}
	}

	public static void UnregisterCrashCallback()
	{
		UQMCrash.UnregisterCallBack();
	}

	public static void RegisterCrashLogCallback(CrashSightLogCallback callback)
	{
		if (callback != null)
		{
			UQMCrash.CrashSetLogPathRetEvent += callback.OnSetLogPathEvent;
			UQMCrash.CrashLogUploadRetEvent += callback.OnLogUploadResultEvent;
			UQMCrash.ConfigLogCallBack();
		}
		else
		{
			DebugLog(null, "RegisterCallback failed: callback is null.");
		}
	}

	public static void EnableExceptionHandler()
	{
		if (IsInitialized)
		{
			DebugLog(null, "CrashSightAgent has already been initialized.");
			return;
		}
		DebugLog(null, "Only enable the exception handler, please make sure you has initialized the sdk in the native code in associated Android or iOS project.");
		_RegisterExceptionHandler();
	}

	public static void RegisterLogCallback(LogCallbackDelegate handler)
	{
		if (handler != null)
		{
			DebugLog(null, "Add log callback handler: " + handler);
			_LogCallbackEventHandler += handler;
		}
	}

	public static void UnregisterLogCallback(LogCallbackDelegate handler)
	{
		if (handler != null)
		{
			DebugLog(null, "Remove log callback handler");
			_LogCallbackEventHandler -= handler;
		}
	}

	public static void SetLogCallbackExtrasHandler(Func<Dictionary<string, string>> handler)
	{
		if (handler != null)
		{
			_LogCallbackExtrasHandler = handler;
			DebugLog(null, "Add log callback extra data handler : " + handler);
		}
	}

	public static void ConfigAutoQuitApplication(bool autoQuit)
	{
		_autoQuitApplicationAfterReport = autoQuit;
	}

	public static void DebugLog(string tag, string format)
	{
		if (_debugMode && !string.IsNullOrEmpty(format))
		{
			UQMLog.Log($"{tag}:{format}");
		}
	}

	public static void _RegisterExceptionHandler()
	{
		try
		{
			Application.logMessageReceived += _OnLogCallbackHandlerMain;
			Application.logMessageReceivedThreaded += _OnLogCallbackHandlerThreaded;
			AppDomain.CurrentDomain.UnhandledException += _OnUncaughtExceptionHandler;
			string unityVersion = Application.unityVersion;
			string buildConfig = "release";
			SystemLanguage systemLanguage = Application.systemLanguage;
			UQMCrash.SetEngineInfo(locale: CultureInfo.CurrentCulture.ToString(), version: unityVersion, buildConfig: buildConfig, language: systemLanguage.ToString());
			_isInitialized = true;
			DebugLog(null, "Register the log callback in Unity " + Application.unityVersion);
		}
		catch
		{
		}
	}

	public static void _UnregisterExceptionHandler()
	{
		try
		{
			Application.logMessageReceived -= _OnLogCallbackHandlerMain;
			Application.logMessageReceivedThreaded -= _OnLogCallbackHandlerThreaded;
			AppDomain.CurrentDomain.UnhandledException -= _OnUncaughtExceptionHandler;
			DebugLog(null, "Unregister the log callback in unity " + Application.unityVersion);
		}
		catch
		{
		}
	}

	public static void SetCrashSightStackTraceEnable(bool enable)
	{
		CrashSightStackTrace.setEnable(enable);
	}

	public static void ConfigCallbackType(int callbackType)
	{
		UQMCrash.ConfigCallbackType(callbackType);
	}

	public static void SetDeviceModel(string deviceModel)
	{
		UQMCrash.SetDeviceModel(deviceModel);
	}

	public static void ReportLogInfo(string msgType, string msg)
	{
		UQMCrash.ReportLogInfo(msgType, msg);
	}

	public static void SetScene(string sceneId, bool upload = false)
	{
		if (IsInitialized)
		{
			DebugLog(null, "Set scene: " + sceneId + ", upload:" + upload);
			UQMCrash.SetScene(sceneId, upload);
		}
	}

	public static void SetScene(int sceneId, bool upload = false)
	{
		SetScene(sceneId.ToString(), upload);
	}

	public static long GetCrashThreadId()
	{
		if (!IsInitialized)
		{
			return -1L;
		}
		DebugLog(null, "GetCrashThreadId");
		return UQMCrash.GetCrashThreadId();
	}

	public static void SetCustomizedDeviceID(string deviceId)
	{
		UQMCrash.SetCustomizedDeviceID(deviceId);
	}

	public static string GetSDKDefinedDeviceID()
	{
		return UQMCrash.GetSDKDefinedDeviceID();
	}

	public static void SetCustomizedMatchID(string matchId)
	{
		UQMCrash.SetCustomizedMatchID(matchId);
	}

	public static string GetSDKSessionID()
	{
		return UQMCrash.GetSDKSessionID();
	}

	public static void TestOomCrash()
	{
		if (IsInitialized)
		{
			DebugLog(null, "test oom crash");
			UQMCrash.TestOomCrash();
		}
	}

	public static void TestJavaCrash()
	{
		if (IsInitialized)
		{
			DebugLog(null, "test java crash");
			UQMCrash.TestJavaCrash();
		}
	}

	public static void TestANR()
	{
		if (IsInitialized)
		{
			DebugLog(null, "test ANR");
			UQMCrash.TestANR();
		}
	}

	public static string GetCrashUuid()
	{
		return UQMCrash.GetCrashUuid();
	}

	public static void SetLogcatBufferSize(int size)
	{
		UQMCrash.SetLogcatBufferSize(size);
	}

	public static void TestOcCrash()
	{
		if (IsInitialized)
		{
			DebugLog(null, "test oc crash");
			UQMCrash.TestOcCrash();
		}
	}

	public static void StartDumpRoutine(int dumpMode, int startTimeMode, long startTime, long dumpInterval, int dumpTimes, bool saveLocal, string savePath)
	{
		if (IsInitialized)
		{
			UQMCrash.StartDumpRoutine(dumpMode, startTimeMode, startTime, dumpInterval, dumpTimes, saveLocal, savePath);
		}
	}

	public static void StartMonitorFdCount(int interval, int limit, int dumpType)
	{
		if (IsInitialized)
		{
			UQMCrash.StartMonitorFdCount(interval, limit, dumpType);
		}
	}

	public static int getExceptionType(string name)
	{
		if (!IsInitialized)
		{
			return 0;
		}
		return UQMCrash.getExceptionType(name);
	}

	public static void TestUseAfterFree()
	{
		if (IsInitialized)
		{
			DebugLog(null, "test UseAfterFree");
			UQMCrash.TestUseAfterFree();
		}
	}

	public static void ReRegistAllMonitors()
	{
		_isInitialized = true;
		UQMCrash.ReRegistAllMonitors();
		DebugLog(null, "ReRegistAllMonitors");
	}

	public static void CloseAllMonitors()
	{
		UQMCrash.CloseAllMonitors();
		DebugLog(null, "CloseAllMonitors");
	}

	public static void setEnableGetPackageInfo(bool enable)
	{
		DebugLog(null, "setEnableGetPackageInfo: " + enable);
		UQMCrash.setEnableGetPackageInfo(enable);
	}

	public static void setCatchMultiSignal(bool enable)
	{
		DebugLog(null, "setCatchMultiSignal: " + enable);
		UQMCrash.setCatchMultiSignal(enable);
	}

	public static void enableDetailedPageTracing(bool enable)
	{
		DebugLog(null, "enableDetailedPageTracing: " + enable);
		UQMCrash.enableDetailedPageTracing(enable);
	}

	public static bool IsLastSessionCrash()
	{
		if (!IsInitialized)
		{
			return false;
		}
		DebugLog(null, "IsLastSessionCrash");
		return UQMCrash.IsLastSessionCrash();
	}

	public static string GetLastSessionUserId()
	{
		if (!IsInitialized)
		{
			return "";
		}
		DebugLog(null, "GetLastSessionUserId");
		return UQMCrash.GetLastSessionUserId();
	}

	public static bool CheckFdCount(int limit, int dumpType, bool upload)
	{
		if (!IsInitialized)
		{
			return false;
		}
		return UQMCrash.CheckFdCount(limit, dumpType, upload);
	}

	public static void SetOomLogPath(string logPath)
	{
		UQMCrash.SetOomLogPath(logPath);
	}

	public static void ReportJank(int type, string exceptionName, string exceptionMsg, string exceptionStack, string paramsJson, int reportInfoOption, string jankAttachmentPath)
	{
		UQMCrash.ReportJank(type, exceptionName, exceptionMsg, exceptionStack, paramsJson, reportInfoOption, jankAttachmentPath);
	}

	public static void SetVehEnable(bool enable)
	{
		UQMCrash.SetVehEnable(enable);
		DebugLog(null, "SetVehEnable");
	}

	public static void ReportCrash()
	{
		UQMCrash.ReportCrash();
		DebugLog(null, "ReportCrash");
	}

	public static void ReportDump(string dump_path, bool is_async)
	{
		UQMCrash.ReportDump(dump_path, is_async);
		DebugLog(null, "ReportDump");
	}

	public static void SetExtraHandler(bool extra_handle_enable)
	{
		UQMCrash.SetExtraHandler(extra_handle_enable);
		DebugLog(null, "SetExtraHandler");
	}

	public static void UploadGivenPathDump(string dump_dir, bool is_extra_check)
	{
		UQMCrash.UploadGivenPathDump(dump_dir, is_extra_check);
		DebugLog(null, "UploadGivenPathDump");
	}

	public static void SetDumpType(int dump_type)
	{
		UQMCrash.SetDumpType(dump_type);
	}

	public static void AddValidExpCode(ulong exp_code)
	{
		UQMCrash.AddValidExpCode(exp_code);
	}

	public static void UploadCrashWithGuid(string guid)
	{
		UQMCrash.UploadCrashWithGuid(guid);
	}

	public static void SetCrashUploadEnable(bool enable)
	{
		UQMCrash.SetCrashUploadEnable(enable);
	}

	public static void SetWorkSpace(string workspace)
	{
		UQMCrash.SetWorkSpace(workspace);
	}

	public static void SetCustomAttachDir(string path)
	{
		UQMCrash.SetCustomAttachDir(path);
	}

	public static void SetErrorUploadInterval(int interval)
	{
		UQMCrash.SetErrorUploadInterval(interval);
		DebugLog(null, "SetErrorUploadInterval");
	}

	public static void SetErrorUploadEnable(bool enable)
	{
		UQMCrash.SetErrorUploadEnable(enable);
		DebugLog(null, "SetErrorUploadEnable");
	}

	public static void SetRecordFileDir(string record_dir)
	{
		UQMCrash.SetRecordFileDir(record_dir);
		DebugLog(null, "SetRecordFileDir");
	}

	[Obsolete("该接口已废弃，请使用 InitWithAppId 进行初始化")]
	public static void InitContext(string userId, string version, string key)
	{
		if (IsInitialized)
		{
			DebugLog(null, "CrashSightAgent has already been initialized.");
		}
		else if (userId != null && !string.IsNullOrEmpty(version) && !string.IsNullOrEmpty(key))
		{
			_isInitialized = true;
			UQMCrash.InitContext(userId, version, key);
			DebugLog(null, "Initialized with userId: " + userId + " version: " + version + " key: " + key);
			_RegisterExceptionHandler();
		}
	}

	[Obsolete("该接口已废弃，请使用 InitWithAppId 进行初始化")]
	public static void Init(string app_id, string app_key, string app_version)
	{
		if (IsInitialized)
		{
			DebugLog(null, "CrashSightAgent has already been initialized.");
		}
		else if (!string.IsNullOrEmpty(app_id) && !string.IsNullOrEmpty(app_key) && !string.IsNullOrEmpty(app_version))
		{
			_isInitialized = true;
			UQMCrash.Init(app_id, app_key, app_version);
			DebugLog(null, "Initialized with app_id: " + app_id + " app_key: " + app_key + " app_version: " + app_version);
			_RegisterExceptionHandler();
		}
	}

	[Obsolete("该接口已废弃")]
	public static void ConfigDefault(string channel, string version, string user, long delay)
	{
		DebugLog(null, "Config default channel:" + channel + ", version:" + version + ", user:" + user + ", delay:" + delay);
		UQMCrash.ConfigDefault(channel, version, user, delay);
	}

	private static void _OnLogCallbackHandlerMain(string condition, string stackTrace, LogType type)
	{
		_OnLogCallbackHandler(condition, stackTrace, type, CSReportType.LogCallback);
	}

	private static void _OnLogCallbackHandlerThreaded(string condition, string stackTrace, LogType type)
	{
		_OnLogCallbackHandler(condition, stackTrace, type, CSReportType.LogCallbackThreaded);
	}

	private static void _OnLogCallbackHandler(string condition, string stackTrace, LogType type, CSReportType rType)
	{
		if (_LogCallbackEventHandler != null)
		{
			_LogCallbackEventHandler(condition, stackTrace, type);
		}
		if (IsInitialized && (string.IsNullOrEmpty(condition) || !condition.Contains("[CrashSightAgent] <Log>")) && !_uncaughtAutoReportOnce && !callbackThreads.Contains(Thread.CurrentThread.ManagedThreadId))
		{
			_HandleException(type, null, condition, stackTrace, uncaught: true, rType);
		}
	}

	private static void _OnUncaughtExceptionHandler(object sender, UnhandledExceptionEventArgs args)
	{
		if (args == null || args.ExceptionObject == null)
		{
			return;
		}
		try
		{
			if (args.ExceptionObject.GetType() != typeof(Exception))
			{
				return;
			}
		}
		catch
		{
			if (UnityEngine.Debug.isDebugBuild)
			{
				UnityEngine.Debug.Log("CrashSightAgent: Failed to report uncaught exception");
			}
			return;
		}
		if (IsInitialized && !_uncaughtAutoReportOnce)
		{
			_HandleException((Exception)args.ExceptionObject, null, uncaught: true);
		}
	}

	private static void _HandleException(Exception e, string message, bool uncaught)
	{
		if (e == null || !IsInitialized)
		{
			return;
		}
		string name = e.GetType().Name;
		string text = e.Message;
		if (!string.IsNullOrEmpty(message))
		{
			text = $"{text}{Environment.NewLine}***{message}";
		}
		StringBuilder stringBuilder = new StringBuilder(512);
		StackTrace stackTrace = new StackTrace(e, fNeedFileInfo: true);
		int frameCount = stackTrace.FrameCount;
		for (int i = 0; i < frameCount; i++)
		{
			StackFrame frame = stackTrace.GetFrame(i);
			stringBuilder.AppendFormat("{0}.{1}", frame.GetMethod().DeclaringType.Name, frame.GetMethod().Name);
			ParameterInfo[] parameters = frame.GetMethod().GetParameters();
			if (parameters == null || parameters.Length == 0)
			{
				stringBuilder.Append(" () ");
			}
			else
			{
				stringBuilder.Append(" (");
				int num = parameters.Length;
				ParameterInfo parameterInfo = null;
				for (int j = 0; j < num; j++)
				{
					parameterInfo = parameters[j];
					stringBuilder.AppendFormat("{0} {1}", parameterInfo.ParameterType.Name, parameterInfo.Name);
					if (j != num - 1)
					{
						stringBuilder.Append(", ");
					}
				}
				parameterInfo = null;
				stringBuilder.Append(") ");
			}
			string fileName = frame.GetFileName();
			if (!string.IsNullOrEmpty(fileName) && !fileName.ToLower().Equals("unknown"))
			{
				fileName = fileName.Replace("\\", "/");
				int num2 = fileName.ToLower().IndexOf("/assets/");
				if (num2 < 0)
				{
					num2 = fileName.ToLower().IndexOf("assets/");
				}
				if (num2 > 0)
				{
					fileName = fileName.Substring(num2);
				}
				stringBuilder.AppendFormat("(at {0}:{1})", fileName, frame.GetFileLineNumber());
			}
			stringBuilder.AppendLine();
		}
		_reportException(uncaught, name, text, stringBuilder.ToString());
	}

	private static bool ShouldSkipFrame(string frame)
	{
		string[] array = new string[3] { "System.Collections.Generic.", "ShimEnumerator", "CrashSight" };
		foreach (string value in array)
		{
			if (frame.StartsWith(value, StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	private static void _reportException(bool uncaught, string name, string reason, string stackTrace)
	{
		if (string.IsNullOrEmpty(name))
		{
			return;
		}
		if (string.IsNullOrEmpty(stackTrace))
		{
			stackTrace = StackTraceUtility.ExtractStackTrace();
		}
		if (string.IsNullOrEmpty(stackTrace))
		{
			stackTrace = "Empty";
		}
		else
		{
			try
			{
				string[] array = stackTrace.Split('\n');
				if (array != null && array.Length != 0)
				{
					StringBuilder stringBuilder = new StringBuilder(512);
					string text = null;
					int num = array.Length;
					for (int i = 0; i < num; i++)
					{
						text = array[i];
						if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text.Trim()))
						{
							continue;
						}
						text = text.Trim();
						if (!string.IsNullOrEmpty(text) && !ShouldSkipFrame(text) && !text.Contains("..ctor"))
						{
							int num2 = -1;
							int num3 = -1;
							if (text.Contains("(at") && text.Contains("/assets/"))
							{
								num2 = text.IndexOf("(at", StringComparison.OrdinalIgnoreCase);
								num3 = text.IndexOf("/assets/", StringComparison.OrdinalIgnoreCase);
							}
							if (num2 > 0 && num3 > 0)
							{
								stringBuilder.AppendFormat("{0}(at {1}", text.Substring(0, num2).Replace(":", "."), text.Substring(num3));
							}
							else
							{
								stringBuilder.Append(text.Replace(":", "."));
							}
							stringBuilder.AppendLine();
						}
					}
					stackTrace = stringBuilder.ToString();
				}
			}
			catch
			{
				PrintLog(CSLogSeverity.LogWarning, "{0}", "Error to parse the stack trace");
			}
		}
		_uncaughtAutoReportOnce = uncaught && _autoQuitApplicationAfterReport;
		string extras = string.Empty;
		Dictionary<string, string> dictionary = null;
		if (_LogCallbackExtrasHandler != null)
		{
			dictionary = _LogCallbackExtrasHandler();
		}
		if (dictionary != null && dictionary.Count > 0)
		{
			StringBuilder stringBuilder2 = new StringBuilder(128);
			foreach (KeyValuePair<string, string> item in dictionary)
			{
				stringBuilder2.AppendFormat("\"{0}\" : \"{1}\", ", item.Key, item.Value);
			}
			stringBuilder2.Length -= 2;
			extras = "{" + stringBuilder2.ToString() + "}";
		}
		UQMCrash.ReportException(4, name, reason, stackTrace, extras, uncaught && AutoQuitApplicationAfterReport);
	}

	private static int valueOf(LogType logLevel)
	{
		return logLevel switch
		{
			LogType.Exception => 1, 
			LogType.Error => 2, 
			LogType.Assert => 3, 
			LogType.Warning => 4, 
			LogType.Log => 5, 
			_ => 6, 
		};
	}

	private static bool isEnableAutoReport(LogType logLevel)
	{
		return valueOf(logLevel) <= valueOf(_autoReportLogLevel);
	}

	private static void _HandleException(LogType logLevel, string name, string message, string stackTrace, bool uncaught, CSReportType rType)
	{
		if (!IsInitialized)
		{
			DebugLog(null, "It has not been initialized.");
			return;
		}
		if (uncaught && !isEnableAutoReport(logLevel))
		{
			DebugLog(null, "Not report exception for level " + logLevel);
			return;
		}
		string text = null;
		string text2 = "";
		if (!string.IsNullOrEmpty(message))
		{
			try
			{
				if (LogType.Exception == logLevel && message.Contains("Exception"))
				{
					Match match = new Regex("^(?<errorType>\\S+):\\s*(?<errorMessage>.*)", RegexOptions.Singleline).Match(message);
					if (match.Success)
					{
						if (stackTrace.Contains("UnityEngine.Debug:LogException"))
						{
							if (rType == CSReportType.LogCallback)
							{
								return;
							}
						}
						else if (rType == CSReportType.LogCallbackThreaded)
						{
							return;
						}
						text = match.Groups["errorType"].Value.Trim();
						text2 = match.Groups["errorMessage"].Value.Trim();
					}
					else if (rType == CSReportType.LogCallback)
					{
						return;
					}
				}
				else if (logLevel == LogType.Error && message.StartsWith("Unhandled Exception:", StringComparison.Ordinal))
				{
					Match match2 = new Regex("^Unhandled\\s+Exception:\\s*(?<exceptionName>\\S+):\\s*(?<exceptionDetail>.*)", RegexOptions.Singleline).Match(message);
					if (match2.Success)
					{
						if (rType == CSReportType.LogCallbackThreaded)
						{
							return;
						}
						string text3 = match2.Groups["exceptionName"].Value.Trim();
						string text4 = match2.Groups["exceptionDetail"].Value.Trim();
						int num = text3.LastIndexOf(".");
						text = ((num <= 0 || num == text3.Length) ? text3 : text3.Substring(num + 1));
						int num2 = text4.IndexOf(" at ");
						if (num2 > 0)
						{
							text2 = text4.Substring(0, num2);
							string text5 = text4.Substring(num2 + 3).Replace(" at ", "\n").Replace("in <filename unknown>:0", string.Empty)
								.Replace("[0x00000]", string.Empty);
							stackTrace = stackTrace + "\n" + text5.Trim();
						}
						else
						{
							text2 = text4;
						}
						if (text.Equals("LuaScriptException") && text4.Contains(".lua") && text4.Contains("stack traceback:"))
						{
							num2 = text4.IndexOf("stack traceback:");
							if (num2 > 0)
							{
								text2 = text4.Substring(0, num2);
								string text6 = text4.Substring(num2 + 16).Replace(" [", " \n[");
								stackTrace = stackTrace + "\n" + text6.Trim();
							}
						}
					}
					else if (rType == CSReportType.LogCallback)
					{
						return;
					}
				}
				else if (rType == CSReportType.LogCallback)
				{
					return;
				}
			}
			catch
			{
			}
			if (string.IsNullOrEmpty(text2))
			{
				text2 = message;
			}
		}
		if (string.IsNullOrEmpty(name))
		{
			if (string.IsNullOrEmpty(text))
			{
				string text7 = "Log";
				switch (logLevel)
				{
				case LogType.Log:
					text7 = "Log";
					break;
				case LogType.Warning:
					text7 = "LogWarning";
					break;
				case LogType.Assert:
					text7 = "LogAssert";
					break;
				case LogType.Error:
					text7 = "LogError";
					break;
				case LogType.Exception:
					text7 = "LogException";
					break;
				}
				text = "Unity" + text7;
				if (CrashSightStackTrace.enable)
				{
					try
					{
						stackTrace = CrashSightStackTrace.ExtractStackTrace();
						if (stackTrace.Contains("CrashSightAgent:_HandleException(LogType, String, String, String, Boolean)") && stackTrace.Contains("CrashSightAgent:_OnLogCallbackHandler(String, String, LogType)") && stackTrace.Contains("UnityEngine.Application:CallLogCallback(String, String, LogType, Boolean)"))
						{
							int num3 = stackTrace.IndexOf("\n");
							num3 = stackTrace.IndexOf("\n", num3 + 1);
							num3 = stackTrace.IndexOf("\n", num3 + 1);
							stackTrace = stackTrace.Substring(num3 + 1);
						}
					}
					catch
					{
					}
				}
			}
		}
		else
		{
			text = name;
		}
		_reportException(uncaught, text, text2, stackTrace);
	}
}
