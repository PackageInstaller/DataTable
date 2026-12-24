namespace GCloud.GPM
{
	public class GPMAgent
	{
		public delegate void GPMOnMarkLevelLoadObserver(string sceneId);

		public delegate void GPMQualityObserver(string quality);

		public delegate void GPMLogObserver(int errCode, string errMsg, string extMsg);

		public delegate uint PostFrameCallback();

		public delegate void ResolutionFunc();

		public delegate void DeviceInfoInitCallBack();

		public delegate void ThermalStateChangeCallBack(int state);

		public delegate void PostValueFullCallBack();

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

		private enum QualityType
		{
			kUserQuality,
			kDefaultQuality
		}

		public enum ApmInfoType
		{
			Unknown = 0,
			Pss = 1,
			CurrentNow = 2,
			Voltage = 3,
			Status = 4,
			BatteryTemperature = 5,
			CpuTemperature = 262,
			IOSThermalState = 7,
			WifiFreqEnable5G = 8,
			Swap = 9,
			MonoReserved = 266,
			CpuUsage = 267,
			NetState = 268,
			VpnState = 269,
			GPURenderer = 14,
			GPUDevice = 271,
			GPUTiler = 16,
			NetSignalStrength = 17
		}

		public enum DeviceInfoType
		{
			DEVICE_NONE,
			OS_VERSION,
			DISK_TYPE,
			APP_ARCH,
			DEVICE_ARCH,
			GPU_VENDOR,
			GPU_RENDERER,
			GPU_VERSION,
			CPU_NAME,
			MAC_ADDRESS,
			MODEL_NAME,
			ROM
		}

		public enum NetStateType
		{
			NETWORK_NONE,
			NETWORK_WIFI,
			NETWORK_2G,
			NETWORK_3G,
			NETWORK_4G,
			NETWORK_MOBILE,
			NETWORK_5G
		}

		private static GameObject sCallbackGameObject = null;

		private static bool inited = false;

		private static bool inLevelState = false;

		private static bool enablePcFrame = true;

		private static PostFrameCallback postFrameCallback = DefaultCallback;

		private const int apmInfoByNativeMark = 256;

		private const int apmInfoCpuFreqIdx = 512;

		private const int apmInfoMaxCpuFreqIdx = 1024;

		private static AndroidJavaObject sGPMObj = null;

		private static AndroidJavaClass sGPMPlatformClass = null;

		private static event GPMOnMarkLevelLoadObserver sMarkLevelLoadNotifyEvent;

		private static event GPMQualityObserver sQualityNotifyEvent;

		private static event GPMLogObserver sLogNotifyEvent;

		private static event PostValueFullCallBack sPostValueFullEvent;

		private static uint DefaultCallback()
		{
			return 0u;
		}

		public static bool IsInLevelState()
		{
			return inLevelState;
		}

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativePostFrame(int frametime, uint frameIdx);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativePostCoordinate(float x, float y, float z, float pitch, float yaw, float roll);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativePostNTL(int latency, string customParams, string serverInfo);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativePostVFloat(int type, string category, string key, float a, float b, float c, uint frameIdx);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativePostVInt(int type, string category, string key, int a, int b, int c, uint frameIdx);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativePostV1S(string category, string key, string value, uint frameIdx);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativePostValueCoordinate(string category, string key, float x, float y, float z, float pitch, float yaw, float roll, uint frameIdx);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool tapmNativeSetPostValueQueueLength(int length);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativeBeginTupleWrap(string key);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativeEndTupleWrap();

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool tapmNativeIsKvMsgFull();

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativePostCpuTime(int x, int y);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern int tapmNativeGetPostCpuFlag();

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern int tapmNativeGetPostGpuFlag();

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativeSetAppPauseState(int flag);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativeGetCpuAffinity();

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern int tapmNativeGetInfo(int type, bool cache);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativeSetMatchId(string matchId);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativeSetCustomizedDeviceID(string deviceId);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativeAddTraceThread(string threadName);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativeRemoveTraceThread(string threadName);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativeBeginExclude();

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativeEndExclude();

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativeTraceRoute(string ipAddress);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativePing(string ipAddress);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativeSendUdp(string ipAddress, int port);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativeSendTcp(string ipAddress, int port);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativePostResolution(int width, int height, int percentage);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativeSetResolutionFunc(ResolutionFunc resolutionFunc);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativeFlushData();

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativePostValueBinary(string category, string key, byte[] data, int length, bool local_cache);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativeSetVersionIden(string value);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativePostEvent(int key, string value);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativeSetTargetFramerate(int targetFrameRate);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tapmNativeSetDeviceClass(int deviceClass);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gpm_setPostValueStrMaxLen(int len);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gpm_AssignPerfSightThreadToLittleCore(int mask);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gpm_setGameLogPath(string path);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gpm_setThermalStateChangeCallBack(ThermalStateChangeCallBack callback);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern int gpm_getDeviceMemInMB();

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern IntPtr gpm_getDeviceInfo(int type);

		[DllImport("GPM", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gpm_reportData(byte[] data, int size);

		public static void EnableRegularlyDumpThreadBacktrace(bool enable)
		{
		}

		public static void SetRegularlyDumpThreadBacktraceInterval(int interval)
		{
		}

		public static void EnableCheckJankByPostFrameTime(bool enable)
		{
		}

		public static void SetCheckJankByPostFrameTimeThresholdAndPrecision(int threshold, int precision)
		{
		}

		public static void SetGameLogPath(string logPath)
		{
			gpm_setGameLogPath(logPath);
		}

		public static string GetSDKVersion()
		{
			if (sGPMObj == null)
			{
				return "error";
			}
			return sGPMObj.Call<string>("getSDKVersion", Array.Empty<object>());
		}

		public static int InitContext(string appId, bool debug, int disable = 4)
		{
			TGPAHelper.EnableLog(debug);
			TGPAHelper.Init();
			if (inited)
			{
				return -1;
			}
			inited = true;
			int result = 0;
			AndroidJNI.ExceptionClear();
			if (sGPMObj != null)
			{
				return -1;
			}
			sGPMObj = new AndroidJavaObject("com.tencent.gcloud.gpm.portal.GPMAgent");
			if (sGPMObj == null)
			{
				return -2;
			}
			AndroidJavaObject androidJavaObject = null;
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			{
				androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			}
			if (androidJavaObject == null)
			{
				return -3;
			}
			PostEngineMetaInfo();
			sGPMObj.Call<int>("initContext", new object[5] { androidJavaObject, appId, "unity", debug, disable });
			GameObject gameObject = new GameObject("TApmGameObject");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			gameObject.AddComponent<GPMFrameProcessor>();
			tapmNativeSetResolutionFunc(GetResolution);
			return result;
		}

		private static void PostEngineMetaInfo()
		{
			string graphicsDeviceVendor = SystemInfo.graphicsDeviceVendor;
			string graphicsDeviceName = SystemInfo.graphicsDeviceName;
			string graphicsDeviceVersion = SystemInfo.graphicsDeviceVersion;
			int num = 1;
			string unityVersion = Application.unityVersion;
			int graphicsDeviceType = (int)SystemInfo.graphicsDeviceType;
			int graphicsMemorySize = SystemInfo.graphicsMemorySize;
			int num2 = (SystemInfo.graphicsMultiThreaded ? 1 : 0);
			int supportedRenderTargetCount = SystemInfo.supportedRenderTargetCount;
			bool flag = GraphicsDeviceType.OpenGLES3 == SystemInfo.graphicsDeviceType || GraphicsDeviceType.OpenGLES2 == SystemInfo.graphicsDeviceType;
			int num3 = (UnityEngine.Debug.isDebugBuild ? 1 : 4);
			if (sGPMObj == null)
			{
				return;
			}
			try
			{
				sGPMObj.Call("setEngineMetaInfo", num, unityVersion, graphicsDeviceType, graphicsDeviceVendor, graphicsDeviceName, graphicsDeviceVersion, graphicsMemorySize, num2, supportedRenderTargetCount, flag ? 1 : 0, num3);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError(ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SyncServerTime(uint time)
		{
			if (sGPMObj != null)
			{
				sGPMObj.Call("syncServerTime", (long)time);
			}
		}

		public static void DisableDomCDNDomain()
		{
			if (sGPMObj != null)
			{
				sGPMObj.Call("disableDomCDNDomain");
			}
		}

		public static void SetOpenId(string openId)
		{
			if (sGPMObj != null)
			{
				sGPMObj.Call("setOpenId", openId);
			}
		}

		public static void SetAppVersion(string appVersion)
		{
		}

		public static void SetStrategyById(StrategyId strategy_id, int strategy_value)
		{
		}

		public static void SetServerUrl(string url)
		{
			AndroidJavaClass androidJavaClass = null;
			new AndroidJavaClass("com.tencent.gcloud.gpm.portal.GPMAgent")?.CallStatic("SetPerfSightUploadURL", url);
		}

		public static void EnablePcPostFrame()
		{
			enablePcFrame = true;
		}

		public static void DisablePcPostFrame()
		{
			enablePcFrame = false;
		}

		public static void SetResourceVersion(string version)
		{
			tapmNativeSetVersionIden(version);
		}

		public static void MarkLevelLoad(string sceneName)
		{
			inLevelState = true;
			if (sCallbackGameObject == null)
			{
				sCallbackGameObject = new GameObject("UnityGPMCallBackGameObejct");
				sCallbackGameObject.AddComponent<GPMCallBackComponent>();
				UnityEngine.Object.DontDestroyOnLoad(sCallbackGameObject);
			}
			if (sGPMObj != null)
			{
				sGPMObj.Call("markLevelLoad", sceneName);
			}
		}

		public static void MarkLevelLoadCompleted()
		{
			if (sGPMObj != null)
			{
				sGPMObj.Call("markLevelLoadCompleted");
			}
		}

		public static void MarkLevelFin()
		{
			inLevelState = false;
			if (sGPMObj != null)
			{
				string graphicsDeviceName = SystemInfo.graphicsDeviceName;
				sGPMObj.Call("saveGpuInfo", graphicsDeviceName);
				sGPMObj.Call("markLevelFin");
			}
		}

		public static void SetServerInfo(string zoneId, string roomIp)
		{
			if (sGPMObj != null)
			{
				sGPMObj.Call("setServerInfo", zoneId, roomIp);
			}
		}

		public static void BeginExtTag(string tagName)
		{
			if (sGPMObj != null)
			{
				sGPMObj.Call("beginExtTag", tagName);
			}
		}

		public static void EndExtTag(string tagName)
		{
			if (sGPMObj != null)
			{
				sGPMObj.Call("endExtTag", tagName);
			}
		}

		public static void BeginTag(string tagName)
		{
			if (sGPMObj != null)
			{
				sGPMObj.Call("beginTag", tagName);
			}
		}

		public static void EndTag()
		{
			if (sGPMObj != null)
			{
				sGPMObj.Call("endTag");
			}
		}

		public static void InvokeCpuAffinity()
		{
			if (sGPMObj != null)
			{
				tapmNativeGetCpuAffinity();
			}
		}

		public static void PostFrame()
		{
			uint frameIdx = postFrameCallback();
			if (sGPMObj != null)
			{
				tapmNativePostFrame((int)(Time.deltaTime * 1000f), frameIdx);
			}
		}

		public static void SetPostFrameCallback(PostFrameCallback callback)
		{
			postFrameCallback = callback;
		}

		public static void PostEvent(int key, string value)
		{
			if (sGPMObj != null)
			{
				tapmNativePostEvent(key, value);
			}
		}

		public static void PostCoordinates(float x, float y, float z, float pitch, float yaw, float roll)
		{
			if (sGPMObj != null)
			{
				tapmNativePostCoordinate(x, y, z, pitch, yaw, roll);
			}
		}

		public static void ReportEvent(string eventName, Dictionary<string, string> eventList)
		{
			StringBuilder stringBuilder = new StringBuilder("{");
			foreach (KeyValuePair<string, string> @event in eventList)
			{
				if (!@event.Equals(default(KeyValuePair<string, string>)))
				{
					stringBuilder.Append('"').Append(@event.Key ?? "null").Append('"')
						.Append(':')
						.Append('"')
						.Append(@event.Value ?? "null")
						.Append('"')
						.Append(',');
				}
			}
			if (1 < stringBuilder.Length)
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			stringBuilder.Append('}');
			string text = stringBuilder.ToString();
			if (sGPMObj != null && eventList != null && eventName != null)
			{
				AndroidJNI.ExceptionClear();
				sGPMObj.Call("postEvent", eventName, text);
			}
		}

		public static int CheckDeviceClass(string domainName)
		{
			if (sGPMObj == null)
			{
				return -2;
			}
			string graphicsDeviceVendor = SystemInfo.graphicsDeviceVendor;
			string graphicsDeviceName = SystemInfo.graphicsDeviceName;
			return sGPMObj.Call<int>("checkDCLSByQcc", new object[3] { domainName, graphicsDeviceVendor, graphicsDeviceName });
		}

		public static int CheckDeviceClassByString(string domainName, string json)
		{
			if (sGPMObj == null)
			{
				return -2;
			}
			string graphicsDeviceVendor = SystemInfo.graphicsDeviceVendor;
			string graphicsDeviceName = SystemInfo.graphicsDeviceName;
			return sGPMObj.Call<int>("checkDCLSByString", new object[4] { domainName, graphicsDeviceVendor, graphicsDeviceName, json });
		}

		public static void CheckDeviceClassAsync(string domainName, GPMDeviceLevelEventHandle handler)
		{
			string vendor = SystemInfo.graphicsDeviceVendor;
			string renderer = SystemInfo.graphicsDeviceName;
			if (sGPMObj == null)
			{
				return;
			}
			new Thread(() =>
			{
				if (AndroidJNI.AttachCurrentThread() >= 0)
				{
					int deviceclass = sGPMObj.Call<int>("checkDCLSByQccSync", new object[3] { domainName, vendor, renderer });
					handler(deviceclass);
					AndroidJNI.DetachCurrentThread();
				}
			}).Start();
		}

		public static void BeginExclude()
		{
			tapmNativeBeginExclude();
		}

		public static void EndExclude()
		{
			tapmNativeEndExclude();
		}

		public static void SetSceneQuality(int sceneQuality)
		{
			if (sGPMObj != null)
			{
				sGPMObj.Call("setQulaity", sceneQuality, 0);
			}
		}

		public static void SetDefaultQuality(int sceneQuality)
		{
			if (sGPMObj != null)
			{
				sGPMObj.Call("setQulaity", sceneQuality, 1);
			}
		}

		public static void SetTargetFramerate(int target)
		{
			tapmNativeSetTargetFramerate(target);
		}

		public static void SetDeviceLevel(int deviceLevel)
		{
			tapmNativeSetDeviceClass(deviceLevel);
		}

		public static void MarkMainFunctionExecute(int executeTime = 0)
		{
		}

		public static void MarkStartUpFinish()
		{
			AndroidJavaClass androidJavaClass = null;
			new AndroidJavaClass("com.tencent.gcloud.gpm.portal.GPMAgent")?.CallStatic("startUpFinish");
		}

		public static int GetDiskStorageAvailableSizeInKiB()
		{
			if (sGPMObj == null)
			{
				return -1;
			}
			return sGPMObj.Call<int>("getDiskStorageAvailableSizeInKiB", Array.Empty<object>());
		}

		public static int GetApmInfo(ApmInfoType type, bool useAPMCache = true)
		{
			if (sGPMObj == null)
			{
				return -1;
			}
			if ((type & (ApmInfoType)0x100) != 0)
			{
				return tapmNativeGetInfo((int)type, useAPMCache);
			}
			return sGPMObj.Call<int>("getApmInfo", new object[2]
			{
				(int)type,
				useAPMCache
			});
		}

		public static void AssignPerfSightThreadToLittleCore(int core_mask = -1)
		{
			if (sGPMObj != null)
			{
				gpm_AssignPerfSightThreadToLittleCore(core_mask);
			}
		}

		public static int GetCpuFreq(int core, bool useAPMCache = true)
		{
			if (core > 32 || core < 0)
			{
				return -1;
			}
			return tapmNativeGetInfo(512 + core, useAPMCache);
		}

		public static int GetCpuMaxFreq(int core)
		{
			if (core > 32 || core < 0)
			{
				return -1;
			}
			return tapmNativeGetInfo(1024 + core, cache: false);
		}

		public static void SetMatchId(string matchId)
		{
			tapmNativeSetMatchId(matchId);
		}

		public static void SetCustomizedDeviceID(string deviceId)
		{
			tapmNativeSetCustomizedDeviceID(deviceId);
		}

		public static string GetSDKDefinedDeviceID()
		{
			string result = "NA";
			if (sGPMObj != null)
			{
				result = sGPMObj.Call<string>("getSDKDefinedDeviceID", Array.Empty<object>());
			}
			return result;
		}

		public static void DetectInTimeout()
		{
			if (sGPMObj != null)
			{
				sGPMObj.Call("detectInTimeout");
			}
		}

		public static void PostNetworkLatency(int mills, string customParams = "", string serverInfo = "")
		{
			tapmNativePostNTL(mills, customParams, serverInfo);
		}

		public static void TraceRoute(string ipAddress)
		{
			tapmNativeTraceRoute(ipAddress);
		}

		public static void DoPing(string ipAddress)
		{
			tapmNativePing(ipAddress);
		}

		public static void SendTcp(string ipAddress, int port)
		{
			tapmNativeSendTcp(ipAddress, port);
		}

		public static void SendUdp(string ipAddress, int port)
		{
			tapmNativeSendUdp(ipAddress, port);
		}

		public static void ScanWifiDetail()
		{
			if (sGPMObj != null)
			{
				sGPMObj.Call("scanWifiInfo");
			}
		}

		public static void PostCpuTime(int x, int y)
		{
			if (IsInLevelState())
			{
				tapmNativePostCpuTime(x, y);
			}
		}

		[AOT.MonoPInvokeCallback(typeof(ResolutionFunc))]
		private static void GetResolution()
		{
			tapmNativePostResolution(Screen.currentResolution.width, Screen.currentResolution.height, 0);
		}

		public static int GetPostCpuFlag()
		{
			return tapmNativeGetPostCpuFlag();
		}

		public static int GetPostGpuFlag()
		{
			return tapmNativeGetPostGpuFlag();
		}

		public static void SetAppPauseState(int flag)
		{
			if (IsInLevelState())
			{
				tapmNativeSetAppPauseState(flag);
			}
		}

		public static void FlushPerfSightData()
		{
			tapmNativeFlushData();
		}

		public static void PostValueBinary(string category, string key, byte[] data, int size, bool local_cache = false)
		{
			tapmNativePostValueBinary(category, key, data, size, local_cache);
		}

		private static void CheckPostValue()
		{
			if (tapmNativeIsKvMsgFull() && sPostValueFullEvent != null)
			{
				sPostValueFullEvent();
			}
		}

		public static void SetPostValueFullCallBack(PostValueFullCallBack callback)
		{
			sPostValueFullEvent += callback;
		}

		public static void BeginTupleWrap(string tupleName)
		{
			CheckPostValue();
			tapmNativeBeginTupleWrap(tupleName);
		}

		public static void EndTupleWrap()
		{
			CheckPostValue();
			tapmNativeEndTupleWrap();
		}

		public static void PostValueF(string category, string key, float a, uint frameIdx = 0u)
		{
			CheckPostValue();
			tapmNativePostVFloat(4, category, key, a, 0f, 0f, frameIdx);
		}

		public static void PostValueF(string category, string key, float a, float b, uint frameIdx = 0u)
		{
			CheckPostValue();
			tapmNativePostVFloat(5, category, key, a, b, 0f, frameIdx);
		}

		public static void PostValueF(string category, string key, float a, float b, float c, uint frameIdx = 0u)
		{
			CheckPostValue();
			tapmNativePostVFloat(6, category, key, a, b, c, frameIdx);
		}

		public static void PostValueI(string category, string key, int a, uint frameIdx = 0u)
		{
			CheckPostValue();
			tapmNativePostVInt(1, category, key, a, 0, 0, frameIdx);
		}

		public static void PostValueI(string category, string key, int a, int b, uint frameIdx = 0u)
		{
			CheckPostValue();
			tapmNativePostVInt(2, category, key, a, b, 0, frameIdx);
		}

		public static void PostValueI(string category, string key, int a, int b, int c, uint frameIdx = 0u)
		{
			CheckPostValue();
			tapmNativePostVInt(3, category, key, a, b, c, frameIdx);
		}

		public static void PostValueS(string category, string key, string value, uint frameIdx = 0u)
		{
			CheckPostValue();
			tapmNativePostV1S(category, key, value, frameIdx);
		}

		public static void SetPostValueStrMaxLen(int length)
		{
			gpm_setPostValueStrMaxLen(length);
		}

		public static void PostValueCoordinate(string category, string key, float x, float y, float z, float pitch, float yaw, float roll, uint frameIdx = 0u)
		{
			CheckPostValue();
			tapmNativePostValueCoordinate(category, key, x, y, z, pitch, yaw, roll, frameIdx);
		}

		public static bool SetPostValueQueueLength(int length)
		{
			return tapmNativeSetPostValueQueueLength(length);
		}

		public static void AddTraceThread(string threadName)
		{
			tapmNativeAddTraceThread(threadName);
		}

		public static void RemoveTraceThread(string threadName)
		{
			tapmNativeRemoveTraceThread(threadName);
		}

		public static void EnablePerfSightStepEvent()
		{
			if (sGPMObj != null)
			{
				sGPMObj.Call("enableApmStepEvent");
			}
		}

		public static void SetDeviceInfoInitCallBack(DeviceInfoInitCallBack callback)
		{
		}

		public static string GetDeviceInfo(DeviceInfoType type)
		{
			string result = "";
			IntPtr intPtr = gpm_getDeviceInfo((int)type);
			if (intPtr != IntPtr.Zero)
			{
				result = Marshal.PtrToStringAnsi(intPtr);
			}
			return result;
		}

		public static int GetDeviceRamInMb()
		{
			return gpm_getDeviceMemInMB();
		}

		public static void RegisterThermalStateChangeCallBack(ThermalStateChangeCallBack callback)
		{
			gpm_setThermalStateChangeCallBack(callback);
		}

		public static NetStateType GetNetState()
		{
			return (NetStateType)GetApmInfo(ApmInfoType.NetState);
		}

		public static void ReportDataInTime(byte[] data, int size)
		{
			gpm_reportData(data, size);
		}

		public static void PostStepEvent(string category, int stepId, int status, int code, string msg, string extraKey, bool authorize, bool finish)
		{
			if (sGPMObj != null)
			{
				sGPMObj.Call("postStepEvent", category, stepId, status, code, msg, extraKey, authorize, finish);
			}
		}

		public static void LinkLastSession(bool enable)
		{
		}

		public static void LinkLastStepEventSession(string category)
		{
			if (sGPMObj != null)
			{
				sGPMObj.Call("linkStepEventSession", category);
			}
		}

		public static void InitStepEventContext()
		{
		}

		public static void ReleaseStepEventContext()
		{
		}

		public static void addCustomParamsInGame(Dictionary<string, string> paramsList)
		{
			StringBuilder stringBuilder = new StringBuilder("{");
			foreach (KeyValuePair<string, string> @params in paramsList)
			{
				if (!@params.Equals(default(KeyValuePair<string, string>)))
				{
					stringBuilder.Append('"').Append(@params.Key ?? "null").Append('"')
						.Append(':')
						.Append('"')
						.Append(@params.Value ?? "null")
						.Append('"')
						.Append(',');
				}
			}
			if (1 < stringBuilder.Length)
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			stringBuilder.Append('}');
			string text = stringBuilder.ToString();
			if (sGPMObj != null && paramsList != null)
			{
				AndroidJNI.ExceptionClear();
				sGPMObj.Call("addCustomParamsInGame", text);
			}
		}

		public static void addCustomParamsInStepEvent(string category, Dictionary<string, string> paramsList)
		{
			StringBuilder stringBuilder = new StringBuilder("{");
			foreach (KeyValuePair<string, string> @params in paramsList)
			{
				if (!@params.Equals(default(KeyValuePair<string, string>)))
				{
					stringBuilder.Append('"').Append(@params.Key ?? "null").Append('"')
						.Append(':')
						.Append('"')
						.Append(@params.Value ?? "null")
						.Append('"')
						.Append(',');
				}
			}
			if (1 < stringBuilder.Length)
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			stringBuilder.Append('}');
			string text = stringBuilder.ToString();
			if (sGPMObj != null && paramsList != null)
			{
				AndroidJNI.ExceptionClear();
				sGPMObj.Call("addCustomParamsInStepEvent", category, text);
			}
		}

		public static void RegisterCallback(ITGPACallback callback)
		{
			TGPAHelper.RegisterCallback(callback);
		}

		public static void UpdateGameInfo(GameDataKey key, string value)
		{
			TGPAHelper.UpdateGameInfo(key, value);
		}

		public static void UpdateGameInfo(string key, string value)
		{
			TGPAHelper.UpdateGameInfo(key, value);
		}

		public static void UpdateGameInfo(Dictionary<GameDataKey, string> dict)
		{
			TGPAHelper.UpdateGameInfo(dict);
		}

		public static void UpdateGameInfo(GameDataKey key, int value)
		{
			TGPAHelper.UpdateGameInfo(key, value);
		}

		public static void UpdateGameInfo(string key, Dictionary<string, string> dict)
		{
			TGPAHelper.UpdateGameInfo(key, dict);
		}

		public static string GetOptCfgStr()
		{
			return TGPAHelper.GetOptCfgStr();
		}

		public static string GetDataFromTGPA(string key, string value)
		{
			return TGPAHelper.GetDataFromTGPA(key, value);
		}

		public static string CheckDeviceIsReal()
		{
			return TGPAHelper.CheckDeviceIsReal();
		}

		public static void ReportUserInfo(Dictionary<string, string> dict)
		{
			TGPAHelper.ReportUserInfo(dict);
		}

		public static int GetCurrentThreadTid()
		{
			return TGPAHelper.GetCurrentThreadTid();
		}

		public static void SetOnMarkLevelLoadObserver(GPMOnMarkLevelLoadObserver observer)
		{
			if (sCallbackGameObject == null)
			{
				sCallbackGameObject = new GameObject("UnityGPMCallBackGameObejct");
				sCallbackGameObject.AddComponent<GPMCallBackComponent>();
				UnityEngine.Object.DontDestroyOnLoad(sCallbackGameObject);
			}
			sMarkLevelLoadNotifyEvent += observer;
		}

		internal static void OnMarkLevelLoadNotify(string sceneId)
		{
			UnityEngine.Debug.Log("gpmlog callee in GPMAgent::OnMarkLevelLoadNotify " + sceneId);
			if (sMarkLevelLoadNotifyEvent != null)
			{
				sMarkLevelLoadNotifyEvent(sceneId);
			}
		}

		public static void SetOnSetQualityObserver(GPMQualityObserver observer)
		{
			if (sCallbackGameObject == null)
			{
				sCallbackGameObject = new GameObject("UnityGPMCallBackGameObejct");
				sCallbackGameObject.AddComponent<GPMCallBackComponent>();
				UnityEngine.Object.DontDestroyOnLoad(sCallbackGameObject);
			}
			sQualityNotifyEvent += observer;
		}

		internal static void OnQualityNotify(string quality)
		{
			UnityEngine.Debug.Log("gpmlog callee in GPMAgent::OnQualityNotify " + quality);
			if (sQualityNotifyEvent != null)
			{
				sQualityNotifyEvent(quality);
			}
		}

		public static void SetOnLogObserver(GPMLogObserver observer)
		{
			if (sCallbackGameObject == null)
			{
				sCallbackGameObject = new GameObject("UnityGPMCallBackGameObejct");
				sCallbackGameObject.AddComponent<GPMCallBackComponent>();
				UnityEngine.Object.DontDestroyOnLoad(sCallbackGameObject);
			}
			sLogNotifyEvent += observer;
		}

		internal static void OnLogNotify(int errCode, string errMsg, string extMsg)
		{
			UnityEngine.Debug.Log("gpmlog callee in GPMAgent::OnLogNotify " + extMsg);
			if (sLogNotifyEvent != null)
			{
				sLogNotifyEvent(errCode, errMsg, extMsg);
			}
		}
	}
}
