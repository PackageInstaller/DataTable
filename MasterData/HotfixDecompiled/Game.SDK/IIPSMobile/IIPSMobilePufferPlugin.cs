namespace IIPSMobile
{
	public class IIPSMobilePufferPlugin : IIPSMobilePufferInterface
	{
		private IntPtr mCppPufferMgr = IntPtr.Zero;

		private IIPSPufferPluginCallBack mCallback;

		private byte[] mMd5Buf = new byte[256];

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern IntPtr CreatePufferManager();

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern void DestoryPufferManager(IntPtr pufferMgr);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern bool InitPufferManager(IntPtr pufferMgr, IntPtr callback, uint bufferSize, IntPtr configBuffer);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern void UninitPufferManager(IntPtr pufferMgr);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern void PufferManagerUpdate(IntPtr pufferMgr);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern ulong PufferManagerGetFileId(IntPtr pufferMgr, [MarshalAs(UnmanagedType.LPStr)] string szFileName);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern bool PufferManagerIsFileReady(IntPtr pufferMgr, ulong fileID);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern ulong PufferManagerGetFileSizeCompressed(IntPtr pufferMgr, ulong fileId);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern ulong PufferManagerGetFileSizeDownloaded(IntPtr pufferMgr, ulong fileId);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern ulong PufferManagerDownloadFile(IntPtr pufferMgr, ulong fileID, bool forceSync, uint priority);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern ulong PufferManagerStartRestoreFiles(IntPtr pufferMgr, uint priority);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern bool PufferManagerRemoveTask(IntPtr pufferMgr, ulong taskID);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern bool PufferManagerSetImmDLMaxSpeed(IntPtr pufferMgr, ulong maxSpeed);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern bool PufferManagerSetImmDLMaxTask(IntPtr pufferMgr, uint maxTask);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern bool PufferManagerSetImmDLMaxDownloadsPerTask(IntPtr pufferMgr, uint maxDownloadsPerTask);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern bool PufferManagerSetImmDLPollingTime(IntPtr pufferMgr, uint uDLPollingTime);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern bool PufferManagerSetImmDLGapSize(IntPtr pufferMgr, uint gapSize);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern bool PufferManagerSetTaskPriority(IntPtr pufferMgr, ulong taskId, uint priority);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern double PufferManagerGetCurrentSpeed(IntPtr pufferMgr);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern bool PufferManagerGetBatchDirFileCount(IntPtr pufferMgr, string dir, bool blSubDir, ref uint nTotal);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern ulong PufferManagerDownloadBatchDir(IntPtr pufferMgr, string dir, bool blSubDir, bool forceSync, uint priority);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern void PufferManagerPrepare4DownloadBatchList(IntPtr pufferMgr);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern bool PufferManagerAddBatchListItem(IntPtr pufferMgr, ulong fileID);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern ulong PufferManagerDownloadBatchList(IntPtr pufferMgr, bool forceSync, uint priority);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern bool PufferManagerPauseTask(IntPtr pufferMgr, ulong taskID);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern bool PufferManagerResumeTask(IntPtr pufferMgr, ulong taskID);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern void PufferManagerSetIOSBGDownloadPufferSettings(IntPtr pufferMgr, bool bEnableCellularAccess, bool bEnableResumeData, uint nSessionTimeout, uint nRetry, uint nMinFileSize, uint nMaxTasks);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern ulong PufferManagerGetBatchDirSizeCompressed(IntPtr pufferMgr, string dir, bool blSubDir);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern ulong PufferManagerGetBatchDirSizeDownloaded(IntPtr pufferMgr, string dir, bool blSubDir);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern bool PufferManagerIsBatchDirReady(IntPtr pufferMgr, string dir, bool blSubDir, ref uint nTotal, ref uint nReady, ref uint nNotReady);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern bool PufferManagerGetFileMd5(IntPtr pufferMgr, ulong fileID, uint bufferSize, IntPtr md5Buffer);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern bool PufferManagerRemoveFile(IntPtr pufferMgr, ulong fileID, uint removeType);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern bool PufferManagerSetFileStatus(IntPtr pufferMgr, ulong fileID, uint status, [MarshalAs(UnmanagedType.LPStr)] string szMd5);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern bool PufferManagerDynamicAdjustSystemParameter(IntPtr pufferMgr, int key, string value);

		public void CreateCppPufferMgr()
		{
			mCppPufferMgr = CreatePufferManager();
		}

		public void DestoryCppPufferMgr()
		{
			DestoryPufferManager(mCppPufferMgr);
		}

		public bool PufferPluginInit(IIPSMobilePufferCallbackInterface cb, string config)
		{
			mCallback = new IIPSPufferPluginCallBack(cb);
			mCallback.CreateCppPufferCallBack();
			if (mCppPufferMgr == IntPtr.Zero)
			{
				return false;
			}
			byte[] bytes = Encoding.UTF8.GetBytes(config);
			GCHandle gCHandle = GCHandle.Alloc(bytes, GCHandleType.Pinned);
			IntPtr configBuffer = gCHandle.AddrOfPinnedObject();
			gCHandle.Free();
			return InitPufferManager(mCppPufferMgr, mCallback.mCallBack, (uint)bytes.Length, configBuffer);
		}

		public void PufferPluginUninit()
		{
			if (!(mCppPufferMgr == IntPtr.Zero))
			{
				UninitPufferManager(mCppPufferMgr);
				if (mCallback != null)
				{
					mCallback.DeleteCppVersionCallBack();
					mCallback = null;
				}
			}
		}

		public void PufferPluginUpdate()
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				PufferManagerUpdate(mCppPufferMgr);
			}
		}

		public ulong PufferPluginGetFileId(string filepath)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerGetFileId(mCppPufferMgr, filepath);
			}
			return ulong.MaxValue;
		}

		public bool PufferPluginIsFileReady(ulong fileId)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerIsFileReady(mCppPufferMgr, fileId);
			}
			return false;
		}

		public ulong PufferPluginGetFileSizeCompressed(ulong fileId)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerGetFileSizeCompressed(mCppPufferMgr, fileId);
			}
			return 0uL;
		}

		public ulong PufferPluginGetFileSizeDownloaded(ulong fileId)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerGetFileSizeDownloaded(mCppPufferMgr, fileId);
			}
			return 0uL;
		}

		public ulong PufferPluginDownloadFile(ulong fileId, bool forceSync, uint priority)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerDownloadFile(mCppPufferMgr, fileId, forceSync, priority);
			}
			return ulong.MaxValue;
		}

		public ulong PufferPluginStartRestoreFiles(uint priority)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerStartRestoreFiles(mCppPufferMgr, priority);
			}
			return ulong.MaxValue;
		}

		public bool PufferPluginRemoveTask(ulong taskId)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerRemoveTask(mCppPufferMgr, taskId);
			}
			return false;
		}

		public bool PufferPluginSetImmDLMaxSpeed(ulong maxSpeed)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerSetImmDLMaxSpeed(mCppPufferMgr, maxSpeed);
			}
			return false;
		}

		public bool PufferPluginSetImmDLMaxTask(uint maxTask)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerSetImmDLMaxTask(mCppPufferMgr, maxTask);
			}
			return false;
		}

		public bool PufferPluginSetImmDLPollingTime(uint pollingTime)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerSetImmDLPollingTime(mCppPufferMgr, pollingTime);
			}
			return false;
		}

		public bool PufferPluginSetImmDLMaxDownloadsPerTask(uint maxDownloadsPerTask)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerSetImmDLMaxDownloadsPerTask(mCppPufferMgr, maxDownloadsPerTask);
			}
			return false;
		}

		public bool PufferPluginSetImmDLGapSize(uint gapSize)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerSetImmDLGapSize(mCppPufferMgr, gapSize);
			}
			return false;
		}

		public bool PufferPluginSetTaskPriority(ulong taskId, uint priority)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerSetTaskPriority(mCppPufferMgr, taskId, priority);
			}
			return false;
		}

		public double PufferPluginGetCurrentSpeed()
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerGetCurrentSpeed(mCppPufferMgr);
			}
			return 0.0;
		}

		public bool PufferPluginGetBatchDirFileCount(string dir, bool blSubDir, ref uint nTotal)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerGetBatchDirFileCount(mCppPufferMgr, dir, blSubDir, ref nTotal);
			}
			return false;
		}

		public ulong PufferPluginDownloadBatchDir(string dir, bool blSubDir, bool forceSync, uint priority)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerDownloadBatchDir(mCppPufferMgr, dir, blSubDir, forceSync, priority);
			}
			return ulong.MaxValue;
		}

		public void PufferPluginPrepare4DownloadBatchList()
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				PufferManagerPrepare4DownloadBatchList(mCppPufferMgr);
			}
		}

		public bool PufferPluginAddBatchListItem(ulong fileID)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerAddBatchListItem(mCppPufferMgr, fileID);
			}
			return false;
		}

		public ulong PufferPluginDownloadBatchList(bool forceSync, uint priority)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerDownloadBatchList(mCppPufferMgr, forceSync, priority);
			}
			return ulong.MaxValue;
		}

		public bool PufferPluginPauseTask(ulong taskId)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerPauseTask(mCppPufferMgr, taskId);
			}
			return false;
		}

		public bool PufferPluginResumeTask(ulong taskId)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerResumeTask(mCppPufferMgr, taskId);
			}
			return false;
		}

		public void PufferPluginSetIOSBGDownloadPufferSettings(bool bEnableCellularAccess, bool bEnableResumeData, uint nSessionTimeout, uint nRetry, uint nMinFileSize, uint nMaxTasks)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				PufferManagerSetIOSBGDownloadPufferSettings(mCppPufferMgr, bEnableCellularAccess, bEnableResumeData, nSessionTimeout, nRetry, nMinFileSize, nMaxTasks);
			}
		}

		public ulong PufferPluginGetBatchDirSizeCompressed(string dir, bool blSubDir)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerGetBatchDirSizeCompressed(mCppPufferMgr, dir, blSubDir);
			}
			return 0uL;
		}

		public ulong PufferPluginGetBatchDirSizeDownloaded(string dir, bool blSubDir)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerGetBatchDirSizeDownloaded(mCppPufferMgr, dir, blSubDir);
			}
			return 0uL;
		}

		public bool PufferPluginIsBatchDirReady(string dir, bool blSubDir, ref uint nTotal, ref uint nReady, ref uint nNotReady)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerIsBatchDirReady(mCppPufferMgr, dir, blSubDir, ref nTotal, ref nReady, ref nNotReady);
			}
			return false;
		}

		public string PufferPluginGetFileMd5(ulong fileId)
		{
			string result = "";
			if (mCppPufferMgr != IntPtr.Zero)
			{
				uint bufferSize = (uint)mMd5Buf.Length;
				Array.Clear(mMd5Buf, 0, mMd5Buf.Length);
				GCHandle gCHandle = GCHandle.Alloc(mMd5Buf, GCHandleType.Pinned);
				IntPtr md5Buffer = gCHandle.AddrOfPinnedObject();
				gCHandle.Free();
				if (PufferManagerGetFileMd5(mCppPufferMgr, fileId, bufferSize, md5Buffer))
				{
					result = Encoding.Default.GetString(mMd5Buf).TrimEnd('\0');
				}
			}
			return result;
		}

		public bool PufferPluginRemoveFile(ulong fileId, uint removeType)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerRemoveFile(mCppPufferMgr, fileId, removeType);
			}
			return false;
		}

		public bool PufferPluginSetFileStatus(ulong fileId, uint status, string md5)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				return PufferManagerSetFileStatus(mCppPufferMgr, fileId, status, md5);
			}
			return false;
		}

		public void PufferPluginDynamicAdjustSystemParameter(int key, string value)
		{
			if (mCppPufferMgr != IntPtr.Zero)
			{
				PufferManagerDynamicAdjustSystemParameter(mCppPufferMgr, key, value);
			}
		}
	}
}
