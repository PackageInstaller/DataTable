namespace IIPSMobile
{
	public class DataDownloader : IIPSMobileDownloaderInterface
	{
		public struct DownloadInfo
		{
			public ulong needDownloadSize;

			public ulong downloadSize;

			public ulong fileSize;
		}

		public IntPtr mDownloader = IntPtr.Zero;

		private DownloadCallBack mCallback;

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte InitDataDownloader(IntPtr dataDownloader, IntPtr callback);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte StartDownload(IntPtr dataDownloader);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte PauseDownload(IntPtr dataDownloader);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte ResumeDonload(IntPtr dataDownloader);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern uint GetDownloadSpeed(IntPtr dataDownloader);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte SetDownloadSpeed(IntPtr dataDownloader, uint downloadSpeed);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte DownloadIfsData(IntPtr dataDownloader, uint fileId, byte priority, ref uint taskId);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte DownloadLocalData(IntPtr dataDownloader, [MarshalAs(UnmanagedType.LPStr)] string downloadurl, [MarshalAs(UnmanagedType.LPStr)] string filepath, byte priority, ref uint TaskID, byte bDoBrokenResume);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte GetDownloadTaskInfo(IntPtr dataDownloader, uint taskId, ref DownloadInfo downloadInfo);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern uint GetLastDownloaderError(IntPtr dataDownloader);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte CancelDownload(IntPtr dataDownloader, uint taskId);

		public DataDownloader(IntPtr downloader)
		{
			mDownloader = downloader;
		}

		public bool Init(IIPSMobileDownloadCallbackInterface callback)
		{
			if (mDownloader == IntPtr.Zero)
			{
				return false;
			}
			mCallback = new DownloadCallBack(callback);
			return InitDataDownloader(mDownloader, mCallback.mCallBack) > 0;
		}

		public bool StartDownload()
		{
			if (mDownloader == IntPtr.Zero)
			{
				return false;
			}
			return StartDownload(mDownloader) > 0;
		}

		public bool PauseDownload()
		{
			if (mDownloader == IntPtr.Zero)
			{
				return false;
			}
			return PauseDownload(mDownloader) > 0;
		}

		public bool ResumeDownload()
		{
			if (mDownloader == IntPtr.Zero)
			{
				return false;
			}
			return ResumeDonload(mDownloader) > 0;
		}

		public bool CancelDownload(uint taskId)
		{
			if (mDownloader == IntPtr.Zero)
			{
				return false;
			}
			return CancelDownload(mDownloader, taskId) > 0;
		}

		public uint GetDownloadSpeed()
		{
			if (mDownloader == IntPtr.Zero)
			{
				return 0u;
			}
			return GetDownloadSpeed(mDownloader);
		}

		public bool SetDownloadSpeed(uint downloadSpeed)
		{
			if (mDownloader == IntPtr.Zero)
			{
				return false;
			}
			return SetDownloadSpeed(mDownloader, downloadSpeed) > 0;
		}

		public bool DownloadIfsData(uint fileId, byte priority, ref uint taskId)
		{
			if (mDownloader == IntPtr.Zero)
			{
				return false;
			}
			return DownloadIfsData(mDownloader, fileId, priority, ref taskId) > 0;
		}

		public bool GetDownloadTaskInfo(uint taskId, ref DownloadInfo downloadInfo)
		{
			if (mDownloader == IntPtr.Zero)
			{
				return false;
			}
			return GetDownloadTaskInfo(mDownloader, taskId, ref downloadInfo) > 0;
		}

		public uint GetLastError()
		{
			if (mDownloader == IntPtr.Zero)
			{
				return 0u;
			}
			return GetLastDownloaderError(mDownloader);
		}

		public bool DownloadLocalData(string downloadUrl, string savePath, byte priority, ref uint taskID, bool bDoBrokenResume)
		{
			if (mDownloader == IntPtr.Zero)
			{
				return false;
			}
			byte bDoBrokenResume2 = 0;
			if (bDoBrokenResume)
			{
				bDoBrokenResume2 = 1;
			}
			return DownloadLocalData(mDownloader, downloadUrl, savePath, priority, ref taskID, bDoBrokenResume2) > 0;
		}
	}
}
