namespace IIPSMobile
{
	public class VersionMgr : IIPSMobileVersionMgrInterface
	{
		private IntPtr mVersionMgr = IntPtr.Zero;

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern IntPtr CreateVersionManager();

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern void ReleaseVersionManager(IntPtr versionMgr);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte InitVersionMgr(IntPtr versionMgr, IntPtr callback, uint bufferSize, IntPtr configBuffer);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte UnitVersionMgr(IntPtr versionMgr);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte SetNextStage(IntPtr versionMgr, byte goonWork);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte CheckAppUpdate(IntPtr versionMgr);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern void CancelUpdate(IntPtr versionMgr);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern short GetCurDataVersion(IntPtr versionMgr);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern uint GetVersionMgrLastError(IntPtr versionMgr);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern ulong GetMemorySize(IntPtr versionMgr);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern uint GetActionDownloadSpeed(IntPtr versionMgr);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern void DynamicAdjustDolphinSystemParameter(IntPtr versionMgr, int key, uint bufferSize, IntPtr configBuffer);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern void PoolVersionManager(IntPtr versionMgr);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern void VersionManagerSetIOSBGDownloadAttribute(IntPtr versionMgr, byte enableCellularAccess, byte enableResumeData, uint nSessionTimeout, uint nRetry);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte GetSubpatchNewVesion(IntPtr versionMgr, uint subid, string version, ref ulong filesize);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte GetProgressDetail(IntPtr versionMgr, ref uint curStage, ref uint file_info, ref ulong totalSize, ref ulong nowSize);

		public VersionMgr()
		{
			mVersionMgr = IntPtr.Zero;
		}

		public void CreateCppVersionManager()
		{
			mVersionMgr = CreateVersionManager();
		}

		public void DeleteCppVersionManager()
		{
			if (mVersionMgr != IntPtr.Zero)
			{
				ReleaseVersionManager(mVersionMgr);
				mVersionMgr = IntPtr.Zero;
			}
		}

		~VersionMgr()
		{
			mVersionMgr = IntPtr.Zero;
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
			return InitVersionMgr(mVersionMgr, callBack.mCallBack, bufferSize, configBuffer2) > 0;
		}

		public bool MgrUnitVersionManager()
		{
			if (mVersionMgr == IntPtr.Zero)
			{
				return false;
			}
			return UnitVersionMgr(mVersionMgr) > 0;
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
			return SetNextStage(mVersionMgr, goonWork2) > 0;
		}

		public bool MgrPoll()
		{
			if (mVersionMgr == IntPtr.Zero)
			{
				return false;
			}
			PoolVersionManager(mVersionMgr);
			return true;
		}

		public bool MgrCheckAppUpdate()
		{
			if (mVersionMgr == IntPtr.Zero)
			{
				return false;
			}
			return CheckAppUpdate(mVersionMgr) > 0;
		}

		public void MgrCancelUpdate()
		{
			if (!(mVersionMgr == IntPtr.Zero))
			{
				CancelUpdate(mVersionMgr);
			}
		}

		public short MgrGetCurDataVersion()
		{
			if (mVersionMgr == IntPtr.Zero)
			{
				return 0;
			}
			return GetCurDataVersion(mVersionMgr);
		}

		public uint MgrGetVersionMgrLastError()
		{
			if (mVersionMgr == IntPtr.Zero)
			{
				return 1u;
			}
			return GetVersionMgrLastError(mVersionMgr);
		}

		public ulong MgrGetMemorySize()
		{
			if (mVersionMgr == IntPtr.Zero)
			{
				return 0uL;
			}
			return GetMemorySize(mVersionMgr);
		}

		public uint MgrGetActionDownloadSpeed()
		{
			if (mVersionMgr == IntPtr.Zero)
			{
				return 0u;
			}
			return GetActionDownloadSpeed(mVersionMgr);
		}

		public void MgrDynamicAdjustDolphinSystemParameter(int key, uint bufferSize, byte[] configBuffer)
		{
			if (!(mVersionMgr == IntPtr.Zero))
			{
				GCHandle gCHandle = GCHandle.Alloc(configBuffer, GCHandleType.Pinned);
				IntPtr configBuffer2 = gCHandle.AddrOfPinnedObject();
				gCHandle.Free();
				DynamicAdjustDolphinSystemParameter(mVersionMgr, key, bufferSize, configBuffer2);
			}
		}

		public bool MgrGetSubpatchNewVesion(uint subid, string version, ref ulong filesize)
		{
			if (mVersionMgr == IntPtr.Zero)
			{
				return false;
			}
			return GetSubpatchNewVesion(mVersionMgr, subid, version, ref filesize) > 0;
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
				VersionManagerSetIOSBGDownloadAttribute(mVersionMgr, enableCellularAccess, enableResumeData, nSessionTimeout, nRetry);
			}
		}

		public bool MgrGetProgressDetail(ref uint curStage, ref uint file_info, ref ulong totalSize, ref ulong nowSize)
		{
			if (mVersionMgr == IntPtr.Zero)
			{
				return false;
			}
			return GetProgressDetail(mVersionMgr, ref curStage, ref file_info, ref totalSize, ref nowSize) > 0;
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
