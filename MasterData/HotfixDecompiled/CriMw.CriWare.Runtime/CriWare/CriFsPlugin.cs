namespace CriWare
{
	public static class CriFsPlugin
	{
		private static int initializationCount = 0;

		private static bool isConfigured = false;

		public static int defaultInstallBufferSize = 4194304;

		public static int installBufferSize = defaultInstallBufferSize;

		public static bool isInitialized => initializationCount > 0;

		public static void SetConfigParameters(int num_loaders, int num_binders, int num_installers, int argInstallBufferSize, int max_path, bool minimize_file_descriptor_usage, bool enable_crc_check)
		{
			CRIWARE0F3477B0(num_loaders, num_binders, num_installers, max_path, minimize_file_descriptor_usage, enable_crc_check);
			installBufferSize = argInstallBufferSize;
			isConfigured = true;
		}

		public static void SetReadDeviceEnabled(int deviceId, bool enabled)
		{
			if (deviceId == 0 && !enabled)
			{
				UnityEngine.Debug.LogError("[CRIWARE] Read Device 0 should never be disabled.");
			}
			else
			{
				criFs_SetReadDeviceEnabled(deviceId, enabled);
			}
		}

		public static void SetConfigAdditionalParameters_EDITOR(int additionalLoaders)
		{
		}

		public static void SetConfigAdditionalParameters_ANDROID(int device_read_bps)
		{
			criFsUnity_SetConfigAdditionalParameters_ANDROID(device_read_bps);
		}

		public static void SetMemoryFileSystemThreadPriorityExperimentalAndroid(int prio)
		{
			criFsUnity_SetMemoryFileSystemThreadPriority_ANDROID(prio);
		}

		public static void SetDataDecompressionThreadPriorityExperimentalAndroid(int prio)
		{
			criFsUnity_SetDataDecompressionThreadPriority_ANDROID(prio);
		}

		public static void InitializeLibrary()
		{
			Common.CheckBinaryVersionCompatibility();
			initializationCount++;
			if (initializationCount != 1)
			{
				return;
			}
			if (IsLibraryInitialized())
			{
				FinalizeLibrary();
				initializationCount = 1;
			}
			if (!isConfigured)
			{
				UnityEngine.Debug.Log("[CRIWARE] FileSystem initialization parameters are not configured. Initializes FileSystem by default parameters.");
			}
			CRIWAREEF46D040();
			using AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			IntPtr rawObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity").GetRawObject();
			criFs_EnableAssetsAccess_ANDROID(IntPtr.Zero, rawObject);
		}

		public static bool IsLibraryInitialized()
		{
			return CRIWARECDE5A1FA();
		}

		public static void FinalizeLibrary()
		{
			initializationCount--;
			if (initializationCount < 0)
			{
				initializationCount = 0;
				if (!IsLibraryInitialized())
				{
					return;
				}
			}
			if (initializationCount == 0)
			{
				CriFsServer.DestroyInstance();
				installBufferSize = defaultInstallBufferSize;
				CriDisposableObjectManager.CallOnModuleFinalization(CriDisposableObjectManager.ModuleType.Fs);
				CRIWARE891C65F4();
				criFs_DisableAssetsAccess_ANDROID();
			}
		}

		[DllImport("cri_ware_unity")]
		private static extern void CRIWARE0F3477B0(int num_loaders, int num_binders, int num_installers, int max_path, bool minimize_file_descriptor_usage, bool enable_crc_check);

		[DllImport("cri_ware_unity")]
		private static extern void CRIWAREEF46D040();

		[DllImport("cri_ware_unity")]
		public static extern bool CRIWARECDE5A1FA();

		[DllImport("cri_ware_unity")]
		private static extern void CRIWARE891C65F4();

		[DllImport("cri_ware_unity")]
		public static extern uint CRIWARE25390A90();

		[DllImport("cri_ware_unity")]
		public static extern uint criFsLoader_GetRetryCount();

		[DllImport("cri_ware_unity")]
		private static extern int criFs_SetReadDeviceEnabled(int device_id, bool enabled);

		[DllImport("cri_ware_unity")]
		private static extern void criFsUnity_SetConfigAdditionalParameters_ANDROID(int device_read_bps);

		[DllImport("cri_ware_unity")]
		public static extern void criFsUnity_SetMemoryFileSystemThreadPriority_ANDROID(int prio);

		[DllImport("cri_ware_unity")]
		public static extern void criFsUnity_SetDataDecompressionThreadPriority_ANDROID(int prio);

		[DllImport("cri_ware_unity")]
		private static extern void criFs_EnableAssetsAccess_ANDROID(IntPtr javaVM, IntPtr staticActivityContext);

		[DllImport("cri_ware_unity")]
		private static extern void criFs_DisableAssetsAccess_ANDROID();
	}
}
