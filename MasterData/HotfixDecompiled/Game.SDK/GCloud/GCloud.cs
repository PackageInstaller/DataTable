namespace GCloud
{
	public class GCloud : IGCloud
	{
		private byte[] mBuf = new byte[256];

		private event LogHandler logEvent;

		[MonoPInvokeCallback(typeof(LogDelegate))]
		private static void OnApolloLogDelegate(LogPriority pri, IntPtr msg)
		{
			GCloud gCloud = IGCloud.Instance as GCloud;
			if (gCloud.logEvent != null)
			{
				gCloud.logEvent(pri, Marshal.PtrToStringAnsi(msg));
			}
		}

		public override void SetLogger(LogPriority pri, LogHandler callback)
		{
			switch (pri)
			{
			case LogPriority.None:
				ADebug.Level = ADebug.LogPriority.None;
				break;
			case LogPriority.Event:
				ADebug.Level = ADebug.LogPriority.Event;
				break;
			case LogPriority.Error:
				ADebug.Level = ADebug.LogPriority.Error;
				break;
			default:
				ADebug.Level = ADebug.LogPriority.Info;
				break;
			}
			logEvent = callback;
			gcloud_setApolloLogger(pri, OnApolloLogDelegate);
		}

		public GCloud()
		{
			GCloudTarget.Instance.Initialize();
			setEnginePluginPath();
		}

		~GCloud()
		{
		}

		public override Result Initialize(InitializeInfo initInfo)
		{
			GCloudCommon.InitializeInfo = initInfo;
			if (initInfo == null)
			{
				throw new Exception("ApolloInfo could not be null!!");
			}
			if (!initInfo.Encode(out var buffer))
			{
				return new Result(ErrorCode.InnerError);
			}
			return new Result((ErrorCode)gcloud_init(buffer, buffer.Length));
		}

		public override bool SwitchPlugin(string pluginName)
		{
			return gcloud_switchplugin(pluginName);
		}

		public override IConnector CreateConnector(ConnectorType type, bool manualUpdate, bool autoReconnect, bool autoLogin)
		{
			return null;
		}

		public override IConnector CreateConnector(ConnectorType type, bool manualUpdate, bool autoReconnect, int msgMask)
		{
			if (GCloudCommon.InitializeInfo == null)
			{
				throw new Exception("IGCloud.Instance.Initialize must be called first!");
			}
			int threadMode = (manualUpdate ? 1 : 0);
			return new GCloudConnector(type, threadMode, autoReconnect, msgMask);
		}

		public override IConnector CreateConnector(ConnectorType type, int threadMode, bool autoReconnect, int msgMask)
		{
			if (GCloudCommon.InitializeInfo == null)
			{
				throw new Exception("IGCloud.Instance.Initialize must be called first!");
			}
			return new GCloudConnector(type, threadMode, autoReconnect, msgMask);
		}

		public override void DestroyConnector(IConnector connector)
		{
			if (connector != null && connector is GCloudConnector gCloudConnector)
			{
				gCloudConnector.Destroy();
			}
		}

		public override IG6Connector CreateG6Connector(bool manualUpdate)
		{
			if (GCloudCommon.InitializeInfo == null)
			{
				throw new Exception("IGCloud.Instance.Initialize must be called first!");
			}
			return new GCloudG6Connector(manualUpdate);
		}

		public override void DestroyG6Connector(IG6Connector connector)
		{
			if (connector != null && connector is GCloudG6Connector gCloudG6Connector)
			{
				gCloudG6Connector.Destroy();
			}
		}

		public override void SetUserInfo(UserInfo userInfo)
		{
			if (userInfo != null && userInfo.Encode(out var buffer))
			{
				gcloud_setUserInfo(buffer, buffer.Length);
			}
		}

		public override void SetPropertyInfo(GCloudPropertyInfo propertyInfo)
		{
			if (propertyInfo != null && propertyInfo.Encode(out var buffer))
			{
				gcloud_setProperty(buffer, buffer.Length);
			}
		}

		public override string GetInstanceId()
		{
			string result = "";
			uint bufferSize = (uint)mBuf.Length;
			Array.Clear(mBuf, 0, mBuf.Length);
			GCHandle gCHandle = GCHandle.Alloc(mBuf, GCHandleType.Pinned);
			IntPtr buffer = gCHandle.AddrOfPinnedObject();
			gCHandle.Free();
			if (gcloud_getInstanceId(buffer, bufferSize))
			{
				result = Encoding.Default.GetString(mBuf).TrimEnd('\0');
			}
			return result;
		}

		private void setEnginePluginPath()
		{
		}

		public static long Plugin_GetGCloudPlugin()
		{
			return GetGCloudPlugin();
		}

		public static bool Plugin_RegGCloudPluginToABasePluginManager(long pluginPtr)
		{
			return RegGCloudPluginToABasePluginManager(pluginPtr);
		}

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern long GetGCloudPlugin();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool RegGCloudPluginToABasePluginManager(long pluginPtr);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_setLogLevel(LogPriority pri);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern int gcloud_init(byte[] data, int len);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_switchplugin([MarshalAs(UnmanagedType.LPStr)] string pluginName);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_setApolloLogger(LogPriority pri, [MarshalAs(UnmanagedType.FunctionPtr)] LogDelegate callback);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_setUserInfo(byte[] data, int len);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_setProperty(byte[] data, int len);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloud_getInstanceId(IntPtr buffer, uint bufferSize);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_set_engine_plugin_path(byte[] path, int len);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		public static extern int gcloud_get_metavoice_netshareeq_apiversion();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		public static extern void gcloud_set_metavoice_netshareeq_instance(IntPtr pInstance);
	}
}
