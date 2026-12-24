namespace IIPSMobile
{
	public class IIPSMobileDataManager : IIPSMobileDataMgrInterface
	{
		protected IntPtr mDataManager = IntPtr.Zero;

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern IntPtr CreateDataManager();

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern void ReleaseDataManager(IntPtr dataManager);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte InitDataManager(IntPtr dataManager, uint bufferSize, IntPtr configBuffer);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte DataMgrPollCallback(IntPtr dataManager);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte UnitDataManager(IntPtr dataManager);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern IntPtr GetDataReader(IntPtr dataManager);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern IntPtr GetDataDownloader(IntPtr dataManager, byte openProgressCallBack);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern IntPtr GetDataQuery(IntPtr dataManager);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern uint GetLastDataMgrError(IntPtr dataManager);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern ulong GetDataMgrMemorySize(IntPtr dataManager);

		public IIPSMobileDataManager()
		{
			mDataManager = CreateDataManager();
		}

		~IIPSMobileDataManager()
		{
			if (mDataManager != IntPtr.Zero)
			{
				ReleaseDataManager(mDataManager);
				mDataManager = IntPtr.Zero;
			}
		}

		public bool Init(uint bufferSize, byte[] configBuffer)
		{
			if (mDataManager == IntPtr.Zero)
			{
				return false;
			}
			GCHandle gCHandle = GCHandle.Alloc(configBuffer, GCHandleType.Pinned);
			IntPtr configBuffer2 = gCHandle.AddrOfPinnedObject();
			gCHandle.Free();
			return InitDataManager(mDataManager, bufferSize, configBuffer2) > 0;
		}

		public bool PollCallBack()
		{
			if (mDataManager == IntPtr.Zero)
			{
				return false;
			}
			return DataMgrPollCallback(mDataManager) > 0;
		}

		public bool Uninit()
		{
			if (mDataManager == IntPtr.Zero)
			{
				return false;
			}
			return UnitDataManager(mDataManager) > 0;
		}

		public IIPSMobileDataReaderInterface GetDataReader()
		{
			if (mDataManager == IntPtr.Zero)
			{
				return null;
			}
			return new DataReader(GetDataReader(mDataManager));
		}

		public IIPSMobileDownloaderInterface GetDataDownloader(bool openProgressCallBack = false)
		{
			if (mDataManager == IntPtr.Zero)
			{
				return null;
			}
			byte openProgressCallBack2 = 0;
			if (openProgressCallBack)
			{
				openProgressCallBack2 = 1;
			}
			return new DataDownloader(GetDataDownloader(mDataManager, openProgressCallBack2));
		}

		public IIPSMobileDataQueryInterface GetDataQuery()
		{
			if (mDataManager == IntPtr.Zero)
			{
				return null;
			}
			return new DataQuery(GetDataQuery(mDataManager));
		}

		public uint MgrGetDataMgrLastError()
		{
			if (mDataManager == IntPtr.Zero)
			{
				return 0u;
			}
			return GetLastDataMgrError(mDataManager);
		}

		public ulong MgrGetMemorySize()
		{
			if (mDataManager == IntPtr.Zero)
			{
				return 0uL;
			}
			return GetDataMgrMemorySize(mDataManager);
		}
	}
}
