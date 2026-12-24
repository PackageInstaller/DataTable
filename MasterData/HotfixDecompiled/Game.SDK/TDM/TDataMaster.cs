namespace TDM
{
	internal class TDataMaster : ITDataMaster
	{
		private TBufferWriter mWriter = new TBufferWriter();

		private object mLocker = new object();

		internal const string LibName = "TDataMaster";

		public override bool Initialize(string appId, string appChannel, bool isTest = false)
		{
			return tdm_initialize(appId, appChannel, isTest);
		}

		public override bool InitializeV2(string appId, string appChannel, string appKey, bool isTest = false)
		{
			return tdm_initialize_v2(appId, appChannel, isTest, appKey);
		}

		public override void EnableReport(bool enable)
		{
			tdm_enable_report(enable);
		}

		public override void EnableDeviceInfo(bool enable)
		{
			tdm_enable_device_info(enable);
		}

		public override void EnableHTTPProxy(bool enable)
		{
			tdm_enable_http_proxy(enable);
		}

		public override void ReleaseInstance()
		{
			tdm_release_instance();
		}

		public override string GetTDMUID()
		{
			return tdm_get_uid().ToString();
		}

		public override void SetLogLevel(TLogPriority level)
		{
			TLog.Level = level;
			tdm_set_log((int)level);
		}

		public override void ReportEvent(int srcId, string eventName, CustomInfo eventInfo)
		{
			if (eventInfo == null)
			{
				return;
			}
			lock (mLocker)
			{
				mWriter.Reset();
				if (eventInfo.Encode(mWriter))
				{
					byte[] bufferData = mWriter.GetBufferData();
					if (bufferData != null && bufferData.Length != 0)
					{
						tdm_report_event(srcId, eventName, bufferData, bufferData.Length, isBinary: false);
					}
				}
			}
		}

		public override void ReportAppleASAEvent()
		{
			tdm_report_apple_asa_event();
		}

		public override int RealTimeReportEvent(int srcId, string eventName, CustomInfo eventInfo, bool goOffline = true)
		{
			if (eventInfo != null)
			{
				lock (mLocker)
				{
					mWriter.Reset();
					if (eventInfo.Encode(mWriter))
					{
						byte[] bufferData = mWriter.GetBufferData();
						if (bufferData != null && bufferData.Length != 0)
						{
							return tdm_real_time_report_kv_event(srcId, eventName, bufferData, bufferData.Length);
						}
					}
				}
			}
			return -1;
		}

		public override void ReportBinary(int srcId, string eventName, byte[] data, int len)
		{
			if (data != null)
			{
				tdm_report_event(srcId, eventName, data, len, isBinary: true);
			}
		}

		public override int RealTimeReportBinary(int srcId, string eventName, byte[] data, int len, bool goOffline = true)
		{
			if (data != null)
			{
				return tdm_real_time_report_bin_event(srcId, eventName, data, len);
			}
			return -1;
		}

		public override void UploadFile(int srcID, string eventName, byte[] data, int len, string dstFileName, bool forceSaveCOS = true)
		{
			if (data != null)
			{
				tdm_upload_file(srcID, eventName, data, len, dstFileName, forceSaveCOS);
			}
		}

		public override int UploadFileByCOS(int srcID, string eventName, string fileName, string filePath, ITDataMasterObserver observer)
		{
			if (srcID <= 0 || string.IsNullOrEmpty(eventName) || string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(filePath))
			{
				return -1;
			}
			if (!File.Exists(filePath))
			{
				return -1;
			}
			TDataMasterOberverManager.GetInstance().Add(srcID, eventName, fileName, observer);
			int num = tdm_upload_file_by_cos(srcID, eventName, fileName, filePath);
			if (num != 0)
			{
				TDataMasterOberverManager.GetInstance().NotifyUploadResult(srcID, eventName, fileName, num);
				return -1;
			}
			return 0;
		}

		public override int UploadBinaryByCOS(int srcID, string eventName, string fileName, byte[] data, long length, ITDataMasterObserver observer)
		{
			if (srcID <= 0 || string.IsNullOrEmpty(eventName) || string.IsNullOrEmpty(fileName) || data == null || length <= 0)
			{
				return -1;
			}
			TDataMasterOberverManager.GetInstance().Add(srcID, eventName, fileName, observer);
			int num = tdm_upload_binary_by_cos(srcID, eventName, fileName, data, length);
			if (num != 0)
			{
				TDataMasterOberverManager.GetInstance().NotifyUploadResult(srcID, eventName, fileName, num);
				return -1;
			}
			return 0;
		}

		public static string GetUploadFileResult()
		{
			IntPtr intPtr = tdm_get_upload_file_result();
			if (intPtr == IntPtr.Zero)
			{
				return null;
			}
			int num = Marshal.ReadInt32(intPtr, 0);
			if (num == 0)
			{
				tdm_free_upload_file_result(intPtr);
				return null;
			}
			IntPtr zero = IntPtr.Zero;
			if (IntPtr.Size == 8)
			{
				zero = new IntPtr(Marshal.ReadInt64(intPtr, 4));
			}
			else
			{
				if (IntPtr.Size != 4)
				{
					tdm_free_upload_file_result(intPtr);
					return null;
				}
				zero = new IntPtr(Marshal.ReadInt32(intPtr, 4));
			}
			byte[] array = new byte[num];
			Marshal.Copy(zero, array, 0, num);
			if (array.Length != num)
			{
				return null;
			}
			string result = Encoding.Default.GetString(array);
			tdm_free_upload_file_result(intPtr);
			return result;
		}

		public override string GetSessionID()
		{
			return tdm_get_session_id();
		}

		public override string GetSDKVersion()
		{
			return tdm_get_sdk_version();
		}

		public override void SetRouterAddress(bool isTest, string url)
		{
			tdm_set_router_address(isTest, url);
		}

		public override void ReportLogin(int platform, string openid)
		{
			tdm_report_login(platform, openid);
		}

		public override void ReportLoginV2(int platform, string openid, CustomInfo dataInfo)
		{
			if (dataInfo != null)
			{
				lock (mLocker)
				{
					mWriter.Reset();
					if (dataInfo.Encode(mWriter))
					{
						byte[] bufferData = mWriter.GetBufferData();
						if (bufferData != null && bufferData.Length != 0)
						{
							tdm_report_loginV2(platform, openid, bufferData, bufferData.Length);
						}
					}
					return;
				}
			}
			tdm_report_login(platform, openid);
		}

		public override string GetStringDeviceInfo(string key)
		{
			return tdm_get_string_device_info(key);
		}

		public override long GetLongDeviceInfo(string key)
		{
			return tdm_get_long_device_info(key);
		}

		public override bool GetBoolDeviceInfo(string key)
		{
			return tdm_get_bool_device_info(key);
		}

		public override int SetStringDeviceInfo(string key, string value)
		{
			return tdm_set_string_device_info(key, value);
		}

		public override int SetStringDeviceInfo(string key, long value)
		{
			return tdm_set_long_device_info(key, value);
		}

		public override int SetStringDeviceInfo(string key, bool value)
		{
			return tdm_set_bool_device_info(key, value);
		}

		public override int SetUserAgentInfo(string value)
		{
			return tdm_set_user_agent_info(value);
		}

		public override int EnableDeviceInfoCollect(string key, bool enable)
		{
			return tdm_enable_device_info_collect(key, enable);
		}

		public override int ReportEventV2(int srcID, string eventName, CustomInfo eventInfo, int hostID, uint devOpt)
		{
			if (eventInfo == null)
			{
				return -1;
			}
			TBufferWriter tBufferWriter = new TBufferWriter();
			if (!eventInfo.Encode(tBufferWriter))
			{
				return -1;
			}
			byte[] bufferData = tBufferWriter.GetBufferData();
			if (bufferData == null || bufferData.Length == 0)
			{
				return -1;
			}
			return tdm_report_event_v2(srcID, eventName, bufferData, bufferData.Length, hostID, devOpt);
		}

		public override void FlushCacheData()
		{
			tdm_flush_cache_data();
		}

		public override void AgileReport(bool agile)
		{
			tdm_agile_report(agile);
		}

		public override bool IsEventEmpty()
		{
			return tdm_is_event_empty();
		}

		public override long Plugin_GetTDataMasterPlugin()
		{
			return tdm_get_tdatamaster_sdk_plugin();
		}

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool tdm_initialize([MarshalAs(UnmanagedType.LPStr)] string appID, [MarshalAs(UnmanagedType.LPStr)] string appChannel, bool test);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool tdm_initialize_v2([MarshalAs(UnmanagedType.LPStr)] string appID, [MarshalAs(UnmanagedType.LPStr)] string appChannel, bool test, [MarshalAs(UnmanagedType.LPStr)] string appKey);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tdm_enable_report(bool enable);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tdm_enable_device_info(bool enable);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tdm_enable_http_proxy(bool enable);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern IntPtr tdm_get_uid();

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tdm_set_log(int level);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tdm_report_event(int srcId, [MarshalAs(UnmanagedType.LPStr)] string eventName, byte[] data, int len, bool isBinary);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern int tdm_real_time_report_kv_event(int srcId, [MarshalAs(UnmanagedType.LPStr)] string eventName, byte[] data, int len, bool goOffline = true);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tdm_report_apple_asa_event();

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern int tdm_real_time_report_bin_event(int srcId, [MarshalAs(UnmanagedType.LPStr)] string eventName, byte[] data, int len, bool goOffline = true);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tdm_upload_file(int srcID, [MarshalAs(UnmanagedType.LPStr)] string eventName, byte[] data, int len, [MarshalAs(UnmanagedType.LPStr)] string dstFileName, bool forceSaveCOS = true);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern int tdm_upload_file_by_cos(int srcID, [MarshalAs(UnmanagedType.LPStr)] string eventName, [MarshalAs(UnmanagedType.LPStr)] string fileName, [MarshalAs(UnmanagedType.LPStr)] string filePath);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern int tdm_upload_binary_by_cos(int srcID, [MarshalAs(UnmanagedType.LPStr)] string eventName, [MarshalAs(UnmanagedType.LPStr)] string fileName, byte[] data, long length);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern IntPtr tdm_get_upload_file_result();

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tdm_free_upload_file_result(IntPtr info);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tdm_release_instance();

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern string tdm_get_session_id();

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern string tdm_get_sdk_version();

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tdm_set_router_address(bool isTest, [MarshalAs(UnmanagedType.LPStr)] string url);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tdm_report_login(int platform, [MarshalAs(UnmanagedType.LPStr)] string openid);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tdm_report_loginV2(int platform, [MarshalAs(UnmanagedType.LPStr)] string openid, byte[] data, int len);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern string tdm_get_string_device_info([MarshalAs(UnmanagedType.LPStr)] string key);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern long tdm_get_long_device_info([MarshalAs(UnmanagedType.LPStr)] string key);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool tdm_get_bool_device_info([MarshalAs(UnmanagedType.LPStr)] string key);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern int tdm_set_string_device_info([MarshalAs(UnmanagedType.LPStr)] string key, [MarshalAs(UnmanagedType.LPStr)] string value);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern int tdm_set_long_device_info([MarshalAs(UnmanagedType.LPStr)] string key, long value);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern int tdm_set_bool_device_info([MarshalAs(UnmanagedType.LPStr)] string key, bool value);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern int tdm_set_user_agent_info([MarshalAs(UnmanagedType.LPStr)] string value);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern int tdm_enable_device_info_collect([MarshalAs(UnmanagedType.LPStr)] string value, bool enable);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern int tdm_report_event_v2(int srcID, [MarshalAs(UnmanagedType.LPStr)] string eventName, byte[] data, int len, int hostID, uint devOpt);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tdm_flush_cache_data();

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern void tdm_agile_report(bool agile);

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool tdm_is_event_empty();

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern long tdm_get_tdatamaster_sdk_plugin();
	}
}
