namespace Apollo.IIPSMobile
{
	public class VersionMgr : IIPSMobileVersionMgrInterface
	{
		private IntPtr mVersionMgr = IntPtr.Zero;

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern IntPtr GZEUSCreateVersionManager();

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern void GZEUSReleaseVersionManager(IntPtr versionMgr);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern void GZEUSDynamicAdjustDolphinSystemParameter(IntPtr versionMgr, int key, uint bufferSize, IntPtr configBuffer);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte GZEUSAddPackageInfo(IntPtr versionMgr, byte enable, ulong id, [MarshalAs(UnmanagedType.LPStr)] string version);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte GZEUSInitVersionMgr(IntPtr versionMgr, IntPtr callback, uint bufferSize, IntPtr configBuffer);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte GZEUSUnitVersionMgr(IntPtr versionMgr);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte GZEUSSetNextStage(IntPtr versionMgr, byte goonWork);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern void GZEUSSetEnablePcdnP2p(IntPtr versionManager, byte b);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte GZEUSCheckAppUpdate(IntPtr versionMgr);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern void GZEUSCancelUpdate(IntPtr versionMgr);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern short GZEUSGetCurDataVersion(IntPtr versionMgr);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern uint GZEUSGetVersionMgrLastError(IntPtr versionMgr);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern ulong GZEUSGetMemorySize(IntPtr versionMgr);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern uint GZEUSGetActionDownloadSpeed(IntPtr versionMgr);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte GZEUSGetSubpatchNewVesion(IntPtr versionMgr, uint subid, string version, ref ulong filesize);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern void GZEUSPoolVersionManager(IntPtr versionMgr);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern void GZEUSVersionManagerSetIOSBGDownloadAttribute(IntPtr versionMgr, byte enableCellularAccess, byte enableResumeData, uint nSessionTimeout, uint nRetry);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte GZEUSGetProgressDetail(IntPtr versionMgr, ref uint curStage, ref uint file_info, ref ulong totalSize, ref ulong nowSize);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern void GZEUSClearPackageInfo(IntPtr versionMgr);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern void GZEUSReInit(IntPtr versionMgr);

		public VersionMgr()
		{
			mVersionMgr = IntPtr.Zero;
		}

		public void Reset(List<IIPSMobileVersionCallBack.PackageInfo> infos)
		{
			if (!(mVersionMgr != IntPtr.Zero))
			{
				return;
			}
			GZEUSClearPackageInfo(mVersionMgr);
			if (infos != null)
			{
				for (int i = 0; i < infos.Count; i++)
				{
					GZEUSAddPackageInfo(mVersionMgr, infos[i].enable, infos[i].id, infos[i].version);
				}
			}
			GZEUSReInit(mVersionMgr);
		}

		public void CreateCppVersionManager()
		{
			mVersionMgr = GZEUSCreateVersionManager();
		}

		public void DeleteCppVersionManager()
		{
			if (mVersionMgr != IntPtr.Zero)
			{
				GZEUSReleaseVersionManager(mVersionMgr);
				mVersionMgr = IntPtr.Zero;
			}
		}

		public void MgrDynamicAdjustDolphinSystemParameter(SystemParameterKey key, string value)
		{
			if (!(mVersionMgr == IntPtr.Zero))
			{
				byte[] bytes = Encoding.UTF8.GetBytes(value);
				GCHandle gCHandle = GCHandle.Alloc(bytes, GCHandleType.Pinned);
				IntPtr configBuffer = gCHandle.AddrOfPinnedObject();
				gCHandle.Free();
				GZEUSDynamicAdjustDolphinSystemParameter(mVersionMgr, (int)key, (uint)bytes.Length, configBuffer);
			}
		}

		~VersionMgr()
		{
			mVersionMgr = IntPtr.Zero;
		}

		public void MgrAddPackageInfo(byte enable, ulong id, string version)
		{
			if (!(mVersionMgr == IntPtr.Zero))
			{
				GZEUSAddPackageInfo(mVersionMgr, enable, id, version);
			}
		}

		public bool MgrInitVersionManager(IIPSMobileVersionCallBack callBack, uint bufferSize, byte[] configBuffer)
		{
			if (mVersionMgr == IntPtr.Zero)
			{
				return false;
			}
			GCHandle gCHandle = GCHandle.Alloc(configBuffer, GCHandleType.Pinned);
			IntPtr configBuffer2 = gCHandle.AddrOfPinnedObject();
			gCHandle.Free();
			return GZEUSInitVersionMgr(mVersionMgr, callBack.mCallBack, bufferSize, configBuffer2) > 0;
		}

		public bool MgrUnitVersionManager()
		{
			if (mVersionMgr == IntPtr.Zero)
			{
				return false;
			}
			return GZEUSUnitVersionMgr(mVersionMgr) > 0;
		}

		public bool MgrSetNextStage(bool goonWork)
		{
			if (mVersionMgr == IntPtr.Zero)
			{
				return false;
			}
			byte goonWork2 = 0;
			if (goonWork)
			{
				goonWork2 = 1;
			}
			return GZEUSSetNextStage(mVersionMgr, goonWork2) > 0;
		}

		public void MgrSetEnableP2p(bool enablePcdnP2p)
		{
			if (!(mVersionMgr == IntPtr.Zero))
			{
				byte b = 0;
				if (enablePcdnP2p)
				{
					b = 1;
				}
				GZEUSSetEnablePcdnP2p(mVersionMgr, b);
			}
		}

		public bool MgrPoll()
		{
			if (mVersionMgr == IntPtr.Zero)
			{
				return false;
			}
			GZEUSPoolVersionManager(mVersionMgr);
			return true;
		}

		public bool MgrCheckAppUpdate()
		{
			if (mVersionMgr == IntPtr.Zero)
			{
				return false;
			}
			return GZEUSCheckAppUpdate(mVersionMgr) > 0;
		}

		public void MgrCancelUpdate()
		{
			if (!(mVersionMgr == IntPtr.Zero))
			{
				GZEUSCancelUpdate(mVersionMgr);
			}
		}

		public short MgrGetCurDataVersion()
		{
			if (mVersionMgr == IntPtr.Zero)
			{
				return 0;
			}
			return GZEUSGetCurDataVersion(mVersionMgr);
		}

		public uint MgrGetVersionMgrLastError()
		{
			if (mVersionMgr == IntPtr.Zero)
			{
				return 1u;
			}
			return GZEUSGetVersionMgrLastError(mVersionMgr);
		}

		public ulong MgrGetMemorySize()
		{
			if (mVersionMgr == IntPtr.Zero)
			{
				return 0uL;
			}
			return GZEUSGetMemorySize(mVersionMgr);
		}

		public bool MgrGetSubpatchNewVesion(uint subid, string version, ref ulong filesize)
		{
			if (mVersionMgr == IntPtr.Zero)
			{
				return false;
			}
			return GZEUSGetSubpatchNewVesion(mVersionMgr, subid, version, ref filesize) > 0;
		}

		public uint MgrGetActionDownloadSpeed()
		{
			if (mVersionMgr == IntPtr.Zero)
			{
				return 0u;
			}
			return GZEUSGetActionDownloadSpeed(mVersionMgr);
		}

		public void MgrSetIOSBGDownloadAttribute(bool bEnableCellularAccess, bool bEnableResumeData, uint nSessionTimeout, uint nRetry)
		{
			if (!(mVersionMgr == IntPtr.Zero))
			{
				byte enableCellularAccess = 0;
				if (bEnableCellularAccess)
				{
					enableCellularAccess = 1;
				}
				byte enableResumeData = 0;
				if (bEnableResumeData)
				{
					enableResumeData = 1;
				}
				GZEUSVersionManagerSetIOSBGDownloadAttribute(mVersionMgr, enableCellularAccess, enableResumeData, nSessionTimeout, nRetry);
			}
		}

		public bool MgrGetProgressDetail(ref uint curStage, ref uint file_info, ref ulong totalSize, ref ulong nowSize)
		{
			if (mVersionMgr == IntPtr.Zero)
			{
				return false;
			}
			return GZEUSGetProgressDetail(mVersionMgr, ref curStage, ref file_info, ref totalSize, ref nowSize) > 0;
		}

		public bool InstallApk(string path)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			if (androidJavaClass == null)
			{
				return false;
			}
			AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			if (androidJavaObject == null)
			{
				return false;
			}
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getApplicationContext", Array.Empty<object>());
			if (androidJavaObject2 == null)
			{
				return false;
			}
			AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.tencent.gcloud.dolphin.CuIIPSMobile");
			if (androidJavaClass2 == null)
			{
				return false;
			}
			if (androidJavaClass2.CallStatic<int>("installAPK", new object[2] { path, androidJavaObject2 }) != 0)
			{
				return false;
			}
			return true;
		}
	}
}
