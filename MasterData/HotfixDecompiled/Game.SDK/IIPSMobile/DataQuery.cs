namespace IIPSMobile
{
	public class DataQuery : IIPSMobileDataQueryInterface
	{
		public struct IIPS_FIND_FILE_INFO
		{
			public uint fileId;

			public uint fileSize;

			public byte isDirectory;
		}

		public struct IIPS_PACKAGE_INFO
		{
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 260)]
			public byte[] szPackageName;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 260)]
			public byte[] szPackageFilePath;

			public ulong currentSize;

			public ulong totalSize;
		}

		public IntPtr mDataQuery = IntPtr.Zero;

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern IntPtr GetIFileName(IntPtr dataQuery, uint fileId);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern uint GetIFileId(IntPtr dataQuery, [MarshalAs(UnmanagedType.LPStr)] string szFileName);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern uint GetIFileSize(IntPtr dataQuery, uint fileId);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte IsIFileReady(IntPtr dataQuery, uint fileId);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte IsIFileDir(IntPtr dataQuery, uint fileId);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern uint IIPSFindFirstFile(IntPtr dataQuery, uint fileId, ref IIPS_FIND_FILE_INFO pInfo);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte IIPSFindNextFile(IntPtr dataQuery, uint findHandle, ref IIPS_FIND_FILE_INFO pInfo);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern byte IIPSFindClose(IntPtr dataQuery, uint findHandle);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern uint GetIfsPackagesInfo(IntPtr dataQuery, ref IIPS_PACKAGE_INFO pInfo, uint count);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern uint GetLastDataQueryError(IntPtr dataQuery);

		public DataQuery(IntPtr Query)
		{
			mDataQuery = Query;
		}

		public string GetFileName(uint fileId)
		{
			if (mDataQuery == IntPtr.Zero)
			{
				return null;
			}
			return Marshal.PtrToStringAnsi(GetIFileName(mDataQuery, fileId));
		}

		public uint GetFileId(string fileName)
		{
			if (mDataQuery == IntPtr.Zero)
			{
				return 0u;
			}
			return GetIFileId(mDataQuery, fileName);
		}

		public uint GetFileSize(uint fileId)
		{
			if (mDataQuery == IntPtr.Zero)
			{
				return 0u;
			}
			return GetIFileSize(mDataQuery, fileId);
		}

		public bool IsFileReady(uint fileId)
		{
			if (mDataQuery == IntPtr.Zero)
			{
				return false;
			}
			return IsIFileReady(mDataQuery, fileId) > 0;
		}

		public bool IsDirectory(uint fileId)
		{
			if (mDataQuery == IntPtr.Zero)
			{
				return false;
			}
			return IsIFileDir(mDataQuery, fileId) > 0;
		}

		public uint IIPSFindFirstFile(uint fileId, ref IIPS_FIND_FILE_INFO pInfo)
		{
			if (mDataQuery == IntPtr.Zero)
			{
				return 0u;
			}
			return IIPSFindFirstFile(mDataQuery, fileId, ref pInfo);
		}

		public bool IIPSFindNextFile(uint findHandle, ref IIPS_FIND_FILE_INFO pInfo)
		{
			if (mDataQuery == IntPtr.Zero)
			{
				return false;
			}
			return IIPSFindNextFile(mDataQuery, findHandle, ref pInfo) > 0;
		}

		public bool IIPSFindClose(uint findHandle)
		{
			if (mDataQuery == IntPtr.Zero)
			{
				return false;
			}
			return IIPSFindClose(mDataQuery, findHandle) > 0;
		}

		public uint GetIfsPackagesInfo(ref IIPS_PACKAGE_INFO pInfo, uint count)
		{
			if (mDataQuery == IntPtr.Zero)
			{
				return 0u;
			}
			return GetIfsPackagesInfo(mDataQuery, ref pInfo, count);
		}

		public uint GetLastDataQueryError()
		{
			if (mDataQuery == IntPtr.Zero)
			{
				return 0u;
			}
			return GetLastDataQueryError(mDataQuery);
		}
	}
}
