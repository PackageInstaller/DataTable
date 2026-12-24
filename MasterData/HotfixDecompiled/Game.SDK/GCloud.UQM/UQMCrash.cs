namespace GCloud.UQM
{
	public static class UQMCrash
	{
		private static AndroidJavaClass _gameAgentClass = null;

		private static bool _isLoadedSo = false;

		private static int _gameType = 0;

		private static readonly string GAME_AGENT_CLASS = "com.uqm.crashsight.core.api.CrashSightPlatform";

		public static AndroidJavaClass CrashSightPlatform
		{
			get
			{
				if (_gameAgentClass == null)
				{
					_gameAgentClass = new AndroidJavaClass(GAME_AGENT_CLASS);
				}
				return _gameAgentClass;
			}
		}

		public static event OnUQMStringRetEventHandler<int> CrashBaseRetEvent;

		public static event OnUQMStringRetSetLogPathEventHandler<int> CrashSetLogPathRetEvent;

		public static event OnUQMRetLogUploadEventHandler<int> CrashLogUploadRetEvent;

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_configAutoReportLogLevelAdapter(int level);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_configGameTypeAdapter(int gameType);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_configCallbackTypeAdapter(int callbackType);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_configDefaultAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string version, [MarshalAs(UnmanagedType.LPStr)] string user, long delay);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_configCrashServerUrlAdapter([MarshalAs(UnmanagedType.LPStr)] string serverUrl);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_configDebugModeAdapter(bool enable);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_initWithAppIdAdapter([MarshalAs(UnmanagedType.LPStr)] string appId);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_logRecordAdapter(int level, [MarshalAs(UnmanagedType.LPStr)] string message);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_addSceneDataAdapter([MarshalAs(UnmanagedType.LPStr)] string k, [MarshalAs(UnmanagedType.LPStr)] string v);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_reportExceptionAdapter(int type, [MarshalAs(UnmanagedType.LPStr)] string exceptionName, [MarshalAs(UnmanagedType.LPStr)] string exceptionMsg, [MarshalAs(UnmanagedType.LPStr)] string exceptionStack, [MarshalAs(UnmanagedType.LPStr)] string extras, [MarshalAs(UnmanagedType.LPStr)] string paramsJson, bool quitProgram, int dumpNativeType, [MarshalAs(UnmanagedType.LPStr)] string errorAttachmentPath);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_setUserIdAdapter([MarshalAs(UnmanagedType.LPStr)] string userId);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_setSceneAdapter([MarshalAs(UnmanagedType.LPStr)] string sceneId, bool upload);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_unityCrashCallback();

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_unregisterUnityCrashCallback();

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_unityCrashLogCallback();

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_reRegistAllMonitorsAdapter();

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_closeAllMonitorsAdapter();

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_reportLogInfo([MarshalAs(UnmanagedType.LPStr)] string msgType, [MarshalAs(UnmanagedType.LPStr)] string msg);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_setAppVersionAdapter([MarshalAs(UnmanagedType.LPStr)] string appVersion);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_setDeviceIdAdapter([MarshalAs(UnmanagedType.LPStr)] string deviceId);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_setCustomizedDeviceIDAdapter([MarshalAs(UnmanagedType.LPStr)] string deviceId);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern IntPtr cs_getSDKDefinedDeviceIDAdapter();

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_setCustomizedMatchIDAdapter([MarshalAs(UnmanagedType.LPStr)] string matchId);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern IntPtr cs_getSDKSessionIDAdapter();

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern IntPtr cs_getCrashUuidAdapter();

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_setDeviceModelAdapter([MarshalAs(UnmanagedType.LPStr)] string deviceModel);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_setLogPathAdapter([MarshalAs(UnmanagedType.LPStr)] string logPath);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_testOomCrashAdapter();

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_testJavaCrashAdapter();

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_testOcCrashAdapter();

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_testNativeCrashAdapter();

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_testANRAdapter();

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern long cs_getCrashThreadId();

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_setLogcatBufferSize(int size);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_setCallbackMsgAdapter([MarshalAs(UnmanagedType.LPStr)] string deviceModel);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_startDumpRoutine(int dumpMode, int startTimeMode, long startTime, long dumpInterval, int dumpTimes, bool saveLocal, [MarshalAs(UnmanagedType.LPStr)] string savePath);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_startMonitorFdCount(int interval, int limit, int dumpType);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern int cs_getExceptionType(string name);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_testUseAfterFreeAdapter();

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_setEnableGetPackageInfo(bool enable);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_setServerEnv([MarshalAs(UnmanagedType.LPStr)] string serverEnv);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_setEngineInfo([MarshalAs(UnmanagedType.LPStr)] string version, [MarshalAs(UnmanagedType.LPStr)] string buildConfig, [MarshalAs(UnmanagedType.LPStr)] string language, [MarshalAs(UnmanagedType.LPStr)] string locale);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_setGpuInfo([MarshalAs(UnmanagedType.LPStr)] string version, [MarshalAs(UnmanagedType.LPStr)] string vendor, [MarshalAs(UnmanagedType.LPStr)] string renderer);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_setCatchMultiSignal(bool enable);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_enableDetailedPageTracing(bool enable);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_useSavedUserId(bool enable);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool cs_isLastSessionCrash();

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern IntPtr cs_getLastSessionUserId();

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool cs_checkFdCount(int limit, int dumpType, bool upload);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_setOomLogPath([MarshalAs(UnmanagedType.LPStr)] string logPath);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_reportJank(int type, [MarshalAs(UnmanagedType.LPStr)] string exceptionName, [MarshalAs(UnmanagedType.LPStr)] string exceptionMsg, [MarshalAs(UnmanagedType.LPStr)] string exceptionStack, [MarshalAs(UnmanagedType.LPStr)] string paramsJson, int reportInfoOption, [MarshalAs(UnmanagedType.LPStr)] string jankAttachmentPath);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_processEngineAnr(int type);

		[DllImport("CrashSight", CallingConvention = CallingConvention.Cdecl)]
		private static extern void cs_setEngineMainThread();

		private static void LoadCrashSightCoreSo()
		{
			if (_isLoadedSo)
			{
				return;
			}
			try
			{
				CrashSightPlatform.CallStatic<bool>("loadCrashSightCoreSo", Array.Empty<object>());
				_isLoadedSo = true;
			}
			catch (Exception ex)
			{
				UQMLog.LogError("loadSo with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void ConfigCallbackType(int callbackType)
		{
			try
			{
				UQMLog.Log("ConfigCallbackType  callbackType=" + callbackType);
				LoadCrashSightCoreSo();
				cs_configCallbackTypeAdapter(callbackType);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("ConfigCallbackType with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void ConfigGameType(int gameType)
		{
			try
			{
				UQMLog.Log("SetGameType gameType=" + gameType);
				_gameType = gameType;
				LoadCrashSightCoreSo();
				cs_configGameTypeAdapter(gameType);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetGameType with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void ConfigAutoReportLogLevel(int level)
		{
			try
			{
				UQMLog.Log("ConfigAutoReportLogLevel  level=" + level);
				LoadCrashSightCoreSo();
				cs_configAutoReportLogLevelAdapter(level);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("ConfigAutoReportLogLevel with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void ConfigCrashServerUrl(string serverUrl)
		{
			try
			{
				UQMLog.Log("ConfigCrashServerUrl  serverUrl=" + serverUrl);
				LoadCrashSightCoreSo();
				cs_configCrashServerUrlAdapter(serverUrl);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("ConfigCrashServerUrl with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void ConfigDebugMode(bool enable)
		{
			try
			{
				if (enable)
				{
					UQMLog.SetLevel(UQMLog.Level.Log);
				}
				LoadCrashSightCoreSo();
				UQMLog.Log("ConfigDebugMode  enable=" + enable);
				cs_configDebugModeAdapter(enable);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("ConfigDebugMode with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void ConfigDefault(string channel, string version, string user, long delay)
		{
			try
			{
				UQMLog.Log("ConfigDefault  channel=" + channel + " version=" + version + " user=" + user + " delay=" + delay);
				LoadCrashSightCoreSo();
				cs_configDefaultAdapter(channel, version, user, delay);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("ConfigDefault with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void InitWithAppId(string appId)
		{
			try
			{
				UQMLog.Log("InitWithAppId appId = " + appId);
				LoadCrashSightCoreSo();
				if (_gameType == 0)
				{
					ConfigGameType(2);
				}
				string graphicsDeviceVendor = SystemInfo.graphicsDeviceVendor;
				string graphicsDeviceName = SystemInfo.graphicsDeviceName;
				cs_setGpuInfo(SystemInfo.graphicsDeviceVersion, graphicsDeviceVendor, graphicsDeviceName);
				cs_initWithAppIdAdapter(appId);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("InitWithAppId with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void InitContext(string userId, string version, string key)
		{
			try
			{
				UQMLog.Log("InitContext user_id = " + userId);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("InitWithAppId with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void LogRecord(int level, string message)
		{
			try
			{
				UQMLog.Log("LogRecord  level=" + level + " message=" + message);
				LoadCrashSightCoreSo();
				cs_logRecordAdapter(level, message);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("LogRecord with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void AddSceneData(string k, string v)
		{
			try
			{
				UQMLog.Log("AddSceneData  key=" + k + " value=" + v);
				LoadCrashSightCoreSo();
				cs_addSceneDataAdapter(k, v);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("AddSceneData with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void ReportException(int type, string name, string message, string stackTrace, string extras, bool quitProgram)
		{
			try
			{
				UQMLog.Log("ReportException  name=" + name + " quitProgram=" + quitProgram);
				LoadCrashSightCoreSo();
				cs_reportExceptionAdapter(type, name, message, stackTrace, extras, null, quitProgram, 0, null);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("ReportException with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void ReportException(int type, string exceptionName, string exceptionMsg, string exceptionStack, Dictionary<string, string> extInfo, int dumpNativeType = 0, string errorAttachmentPath = "")
		{
			try
			{
				UQMLog.Log($"ReportException exceptionName={exceptionName} exceptionMsg={exceptionMsg} dumpNativeType={dumpNativeType}");
				LoadCrashSightCoreSo();
				string paramsJson = global::GCloud.UQM.MiniJSON.Json.Serialize(extInfo);
				cs_reportExceptionAdapter(type, exceptionName, exceptionMsg, exceptionStack, null, paramsJson, quitProgram: false, dumpNativeType, errorAttachmentPath);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("ReportException with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetUserId(string userId)
		{
			try
			{
				UQMLog.Log("SetUserId userId = " + userId);
				LoadCrashSightCoreSo();
				cs_setUserIdAdapter(userId);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetUserId with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetScene(string sceneId, bool upload)
		{
			try
			{
				UQMLog.Log("SetScene sceneId = " + sceneId + ", upload = " + upload);
				LoadCrashSightCoreSo();
				cs_setSceneAdapter(sceneId, upload);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetScene with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void ReRegistAllMonitors()
		{
			try
			{
				UQMLog.Log("ReRegistAllMonitors");
				LoadCrashSightCoreSo();
				cs_reRegistAllMonitorsAdapter();
			}
			catch (Exception ex)
			{
				UQMLog.LogError("ReRegistAllMonitors with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void CloseAllMonitors()
		{
			try
			{
				UQMLog.Log("CloseAllMonitors");
				LoadCrashSightCoreSo();
				cs_closeAllMonitorsAdapter();
			}
			catch (Exception ex)
			{
				UQMLog.LogError("CloseAllMonitors with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void ReportLogInfo(string msgType, string msg)
		{
			try
			{
				UQMLog.Log("ReportLogInfo");
				LoadCrashSightCoreSo();
				cs_reportLogInfo(msgType, msg);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("ReportLogInfo with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetAppVersion(string appVersion)
		{
			try
			{
				UQMLog.Log("SetAppVersion appVersion = " + appVersion);
				LoadCrashSightCoreSo();
				cs_setAppVersionAdapter(appVersion);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetAppVersion with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetDeviceId(string deviceId)
		{
			try
			{
				UQMLog.Log("SetDeviceId deviceId = " + deviceId);
				LoadCrashSightCoreSo();
				cs_setDeviceIdAdapter(deviceId);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetDeviceId with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetCustomizedDeviceID(string deviceId)
		{
			try
			{
				UQMLog.Log("SetCustomizedDeviceID deviceId = " + deviceId);
				LoadCrashSightCoreSo();
				cs_setCustomizedDeviceIDAdapter(deviceId);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetCustomizedDeviceID with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static string GetSDKDefinedDeviceID()
		{
			try
			{
				UQMLog.Log("GetSDKDefinedDeviceID");
				LoadCrashSightCoreSo();
				return Marshal.PtrToStringAnsi(cs_getSDKDefinedDeviceIDAdapter());
			}
			catch (Exception ex)
			{
				UQMLog.LogError("GetSDKDefinedDeviceID with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
			return "";
		}

		public static void SetCustomizedMatchID(string matchId)
		{
			try
			{
				UQMLog.Log("SetCustomizedMatchID matchId = " + matchId);
				LoadCrashSightCoreSo();
				cs_setCustomizedMatchIDAdapter(matchId);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetCustomizedMatchID with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static string GetSDKSessionID()
		{
			try
			{
				UQMLog.Log("GetSDKSessionID");
				LoadCrashSightCoreSo();
				return Marshal.PtrToStringAnsi(cs_getSDKSessionIDAdapter());
			}
			catch (Exception ex)
			{
				UQMLog.LogError("GetSDKSessionID with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
			return "";
		}

		public static string GetCrashUuid()
		{
			try
			{
				UQMLog.Log("GetCrashUuid");
				LoadCrashSightCoreSo();
				return Marshal.PtrToStringAnsi(cs_getCrashUuidAdapter());
			}
			catch (Exception ex)
			{
				UQMLog.LogError("GetCrashUuid with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
			return "";
		}

		public static void SetDeviceModel(string deviceModel)
		{
			try
			{
				UQMLog.Log("SetDeviceModel deviceModel = " + deviceModel);
				LoadCrashSightCoreSo();
				cs_setDeviceModelAdapter(deviceModel);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetDeviceModel with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetLogPath(string logPath)
		{
			try
			{
				UQMLog.Log("SetLogPath logPath = " + logPath);
				LoadCrashSightCoreSo();
				cs_setLogPathAdapter(logPath);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetLogPath with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetCrashCallback()
		{
			try
			{
				UQMLog.Log("SetCrashCallback");
				cs_unityCrashCallback();
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetCrashCallback with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void UnsetCrashCallback()
		{
			try
			{
				UQMLog.Log("UnsetCrashCallback");
				cs_unregisterUnityCrashCallback();
			}
			catch (Exception ex)
			{
				UQMLog.LogError("UnsetCrashCallback with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetCrashLogCallback()
		{
			try
			{
				UQMLog.Log("SetCrashLogCallback");
				cs_unityCrashLogCallback();
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetCrashLogCallback with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		internal static string OnCrashCallbackMessage(int methodId, int crashType)
		{
			UQMLog.Log("OnCrashCallbackMessage  methodId= " + methodId + " crashType=" + crashType);
			if (CrashBaseRetEvent != null)
			{
				try
				{
					return CrashBaseRetEvent(methodId, crashType);
				}
				catch (Exception ex)
				{
					UQMLog.LogError(ex.StackTrace);
				}
			}
			else
			{
				UQMLog.LogError("No callback for OnCrashCallbackMessage !");
			}
			return "";
		}

		internal static string OnCrashCallbackData(int methodId, int crashType)
		{
			UQMLog.Log("OnCrashCallbackData  methodId= " + methodId + " crashType=" + crashType);
			if (CrashBaseRetEvent != null)
			{
				try
				{
					return CrashBaseRetEvent(methodId, crashType);
				}
				catch (Exception ex)
				{
					UQMLog.LogError(ex.StackTrace);
				}
			}
			else
			{
				UQMLog.LogError("No callback for OnCrashCallbackData !");
			}
			return "";
		}

		internal static string OnCrashSetLogPathMessage(int methodId, int crashType)
		{
			UQMLog.Log("OnCrashSetLogPathMessage  methodId= " + methodId + " crashType=" + crashType);
			if (CrashSetLogPathRetEvent != null)
			{
				try
				{
					return CrashSetLogPathRetEvent(methodId, crashType);
				}
				catch (Exception ex)
				{
					UQMLog.LogError(ex.StackTrace);
				}
			}
			else
			{
				UQMLog.LogError("No callback for OnCrashSetLogPathMessage !");
			}
			return "";
		}

		internal static string OnCrashLogUploadMessage(int methodId, int crashType, int result)
		{
			UQMLog.Log("OnCrashLogUploadMessage  methodId= " + methodId + " crashType=" + crashType);
			if (CrashLogUploadRetEvent != null)
			{
				try
				{
					CrashLogUploadRetEvent(methodId, crashType, result);
				}
				catch (Exception ex)
				{
					UQMLog.LogError(ex.StackTrace);
				}
			}
			else
			{
				UQMLog.LogError("No callback for OnCrashLogUploadMessage !");
			}
			return "";
		}

		internal static string OnCrashCallbackNoRet(int methodId, int crashType)
		{
			UQMLog.Log("OnCrashCallbackNoRet  methodId= " + methodId + " crashType=" + crashType);
			if (CrashBaseRetEvent != null)
			{
				try
				{
					return CrashBaseRetEvent(methodId, crashType);
				}
				catch (Exception ex)
				{
					UQMLog.LogError(ex.StackTrace);
				}
			}
			else
			{
				UQMLog.LogError("No callback for OnCrashCallbackNoRet !");
			}
			return "";
		}

		public static void ConfigCallBack()
		{
			SetCrashCallback();
			UQMMessageCenter.Instance.Init();
		}

		public static void UnregisterCallBack()
		{
			UnsetCrashCallback();
			UQMMessageCenter.Instance.Uninit();
		}

		public static void ConfigLogCallBack()
		{
			SetCrashLogCallback();
			UQMMessageCenter.Instance.Init();
		}

		public static void TestOomCrash()
		{
			try
			{
				UQMLog.Log("TestOomCrash");
				LoadCrashSightCoreSo();
				cs_testOomCrashAdapter();
			}
			catch (Exception ex)
			{
				UQMLog.LogError("TestOomCrash with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void TestJavaCrash()
		{
			try
			{
				UQMLog.Log("TestJavaCrash");
				LoadCrashSightCoreSo();
				cs_testJavaCrashAdapter();
			}
			catch (Exception ex)
			{
				UQMLog.LogError("TestJavaCrash with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void TestOcCrash()
		{
			try
			{
				UQMLog.Log("TestOcCrash");
				LoadCrashSightCoreSo();
				cs_testOcCrashAdapter();
			}
			catch (Exception ex)
			{
				UQMLog.LogError("TestOcCrash with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void TestNativeCrash()
		{
			try
			{
				UQMLog.Log("TestNativeCrash");
				LoadCrashSightCoreSo();
				cs_testNativeCrashAdapter();
			}
			catch (Exception ex)
			{
				UQMLog.LogError("TestNativeCrash with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void TestANR()
		{
			try
			{
				UQMLog.Log("TestANR");
				LoadCrashSightCoreSo();
				cs_testANRAdapter();
			}
			catch (Exception ex)
			{
				UQMLog.LogError("TestANR with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static long GetCrashThreadId()
		{
			long result = -1L;
			try
			{
				UQMLog.Log("GetCrashThreadId");
				result = cs_getCrashThreadId();
			}
			catch (Exception ex)
			{
				UQMLog.LogError("GetCrashThreadId with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
			return result;
		}

		public static void SetLogcatBufferSize(int size)
		{
			try
			{
				UQMLog.Log("SetLogcatBufferSize:" + size);
				cs_setLogcatBufferSize(size);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetLogcatBufferSize with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetCallbackMsg(string data)
		{
			try
			{
				UQMLog.Log("SetCallBackMsg SetCallBackMsg = " + data);
				LoadCrashSightCoreSo();
				cs_setCallbackMsgAdapter(data);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetDeviceModel with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void StartDumpRoutine(int dumpMode, int startTimeMode, long startTime, long dumpInterval, int dumpTimes, bool saveLocal, string savePath)
		{
			try
			{
				UQMLog.Log("StartDumpRoutine dumpMode = " + dumpMode + ", startTimeMode = " + startTimeMode + ", startTime = " + startTime + ", dumpInterval = " + dumpInterval + ", dumpTimes = " + dumpTimes + ", saveLocal = " + saveLocal + ", savePath = " + savePath);
				LoadCrashSightCoreSo();
				cs_startDumpRoutine(dumpMode, startTimeMode, startTime, dumpInterval, dumpTimes, saveLocal, savePath);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("StartDumpRoutine with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void StartMonitorFdCount(int interval, int limit, int dumpType)
		{
			try
			{
				UQMLog.Log("StartMonitorFdCount interval = " + interval + ", limit = " + limit + ", dumpType = " + dumpType);
				LoadCrashSightCoreSo();
				cs_startMonitorFdCount(interval, limit, dumpType);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("StartMonitorFdCount with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static int getExceptionType(string name)
		{
			int result = 0;
			try
			{
				UQMLog.Log("getExceptionType name = " + name);
				LoadCrashSightCoreSo();
				result = cs_getExceptionType(name);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("getExceptionType with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
			return result;
		}

		public static void TestUseAfterFree()
		{
			try
			{
				UQMLog.Log("TestUseAfterFree");
				LoadCrashSightCoreSo();
				cs_testUseAfterFreeAdapter();
			}
			catch (Exception ex)
			{
				UQMLog.LogError("TestUseAfterFree with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetServerEnv(string serverEnv)
		{
			try
			{
				UQMLog.Log("SetServerEnv serverEnv = " + serverEnv);
				LoadCrashSightCoreSo();
				cs_setServerEnv(serverEnv);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetServerEnv with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetVehEnable(bool enable)
		{
			try
			{
				UQMLog.Log("SetVehEnable:" + enable);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetVehEnable with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void ReportCrash()
		{
			try
			{
				UQMLog.Log("ReportCrash");
			}
			catch (Exception ex)
			{
				UQMLog.LogError("ReportCrash with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void ReportDump(string dump_path, bool is_async)
		{
			try
			{
				UQMLog.Log("ReportDump:" + dump_path + ", is_async:" + is_async);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("ReportDump with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetExtraHandler(bool extra_handle_enable)
		{
			try
			{
				UQMLog.Log("SetExtraHandler:" + extra_handle_enable);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetExtraHandler with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void UploadGivenPathDump(string dump_dir, bool is_extra_check)
		{
			try
			{
				UQMLog.Log("UploadGivenPathDump:" + dump_dir + ", is_extra_check:" + is_extra_check);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("UploadGivenPathDump with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetErrorUploadInterval(int interval)
		{
			try
			{
				UQMLog.Log("SetErrorUploadInterval:" + interval);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetErrorUploadInterval with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetErrorUploadEnable(bool enable)
		{
			try
			{
				UQMLog.Log("SetErrorUploadEnable:" + enable);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetErrorUploadEnable with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetRecordFileDir(string record_dir)
		{
			try
			{
				UQMLog.Log("SetRecordFileDir:" + record_dir);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetRecordFileDir with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void Init(string app_id, string app_key, string app_version)
		{
			try
			{
				UQMLog.Log("Init:" + app_id + ", app_key:" + app_key + ", app_version:" + app_version);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("Init with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void setEnableGetPackageInfo(bool enable)
		{
			try
			{
				LoadCrashSightCoreSo();
				UQMLog.Log("setEnableGetPackageInfo  enable=" + enable);
				cs_setEnableGetPackageInfo(enable);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("setEnableGetPackageInfo with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetDumpType(int dump_type)
		{
			try
			{
				UQMLog.Log("SetDumpType  dump_type=" + dump_type);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetDumpType with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void AddValidExpCode(ulong exp_code)
		{
			try
			{
				UQMLog.Log("AddValidExpCode  exp_code=" + exp_code);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("AddValidExpCode with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void UploadCrashWithGuid(string guid)
		{
			try
			{
				UQMLog.Log("UploadCrashWithGuid  guid=" + guid);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("UploadCrashWithGuid with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetCrashUploadEnable(bool enable)
		{
			try
			{
				UQMLog.Log("SetCrashUploadEnable  enable=" + enable);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetCrashUploadEnable with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetWorkSpace(string workspace)
		{
			try
			{
				UQMLog.Log("SetWorkSpace  workspace=" + workspace);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetWorkSpace with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetEngineInfo(string version, string buildConfig, string language, string locale)
		{
			try
			{
				UQMLog.Log("SetEngineInfo version = " + version + ", buildConfig = " + buildConfig + ", language = " + language + ", locale = " + locale);
				LoadCrashSightCoreSo();
				cs_setEngineInfo(version, buildConfig, language, locale);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetEngineInfo with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void setCatchMultiSignal(bool enable)
		{
			try
			{
				LoadCrashSightCoreSo();
				UQMLog.Log("setCatchMultiSignal  enable=" + enable);
				cs_setCatchMultiSignal(enable);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("setCatchMultiSignal with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void enableDetailedPageTracing(bool enable)
		{
			try
			{
				LoadCrashSightCoreSo();
				UQMLog.Log("enableDetailedPageTracing  enable=" + enable);
				cs_enableDetailedPageTracing(enable);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("enableDetailedPageTracing with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void useSavedUserId(bool enable)
		{
			try
			{
				LoadCrashSightCoreSo();
				UQMLog.Log("useSavedUserId  enable=" + enable);
				cs_useSavedUserId(enable);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("useSavedUserId with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetCustomAttachDir(string path)
		{
		}

		public static bool IsLastSessionCrash()
		{
			bool result = false;
			try
			{
				UQMLog.Log("IsLastSessionCrash");
				result = cs_isLastSessionCrash();
			}
			catch (Exception ex)
			{
				UQMLog.LogError("IsLastSessionCrash with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
			return result;
		}

		public static string GetLastSessionUserId()
		{
			try
			{
				UQMLog.Log("GetLastSessionUserId");
				LoadCrashSightCoreSo();
				return Marshal.PtrToStringAnsi(cs_getLastSessionUserId());
			}
			catch (Exception ex)
			{
				UQMLog.LogError("GetLastSessionUserId with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
			return "";
		}

		public static bool CheckFdCount(int limit, int dumpType, bool upload)
		{
			try
			{
				UQMLog.Log("CheckFdCount limit = " + limit + ", dumpType = " + dumpType + ", upload = " + upload);
				LoadCrashSightCoreSo();
				return cs_checkFdCount(limit, dumpType, upload);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("CheckFdCount with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
			return false;
		}

		public static void SetOomLogPath(string logPath)
		{
			try
			{
				UQMLog.Log("SetOomLogPath logPath = " + logPath);
				LoadCrashSightCoreSo();
				cs_setOomLogPath(logPath);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetOomLogPath with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void ReportJank(int type, string exceptionName, string exceptionMsg, string exceptionStack, string paramsJson, int reportInfoOption, string jankAttachmentPath)
		{
			try
			{
				UQMLog.Log("ReportJank  type=" + type + ", exceptionName=" + exceptionName + ", exceptionMsg=" + exceptionMsg + ", exceptionStack=" + exceptionStack + ", paramsJson=" + paramsJson + ", reportInfoOption=" + reportInfoOption + ", jankAttachmentPath=" + jankAttachmentPath);
				LoadCrashSightCoreSo();
				cs_reportJank(type, exceptionName, exceptionMsg, exceptionStack, paramsJson, reportInfoOption, jankAttachmentPath);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("ReportJank with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void ProcessEngineAnr(int type)
		{
			try
			{
				UQMLog.Log("ProcessEngineAnr type = " + type);
				LoadCrashSightCoreSo();
				cs_processEngineAnr(type);
			}
			catch (Exception ex)
			{
				UQMLog.LogError("ProcessEngineAnr with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetEngineMainThread()
		{
			try
			{
				UQMLog.Log("SetEngineMainThread");
				LoadCrashSightCoreSo();
				cs_setEngineMainThread();
			}
			catch (Exception ex)
			{
				UQMLog.LogError("SetEngineMainThread with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}
	}
}
