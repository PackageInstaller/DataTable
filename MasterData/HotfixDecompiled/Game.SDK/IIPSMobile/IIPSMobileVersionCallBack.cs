namespace IIPSMobile
{
	public class IIPSMobileVersionCallBack
	{
		public struct PROGRAMMEVERSION
		{
			public ushort MajorVersion_Number;

			public ushort MinorVersion_Number;

			public ushort Revision_Number;
		}

		public struct DATAVERSION
		{
			public ushort DataVersion;
		}

		public struct APPVERSION
		{
			public PROGRAMMEVERSION programmeVersion;

			public DATAVERSION dataVersion;
		}

		public struct VERSIONINFO
		{
			public byte isAppUpdating;

			public byte isNeedUpdating;

			public byte isForcedUpdating;

			public byte isApkDiffUpdating;

			public byte canGrayUpdate;

			public byte canPreUpdate;

			public APPVERSION newAppVersion;

			public ulong needDownloadSize;

			public ulong totalDownloadSize;

			public ulong fullApkSize;

			public APPVERSION preAppVersion;

			public byte isAuditVersion;

			public byte isGrayVersion;

			public byte isNormalVersion;

			public int productId;

			public int updateType;
		}

		public enum NOTICEACTIONTYPE
		{
			NoticeReadyExtractType,
			NoticeExtractCompletedType,
			NoticeWholeUpdateCompletedType
		}

		public enum VERSIONSTAGE
		{
			VS_Start = 0,
			VS_SelfDataCheck = 1,
			VS_SelfDataRepair = 2,
			VS_GetVersionInfo = 3,
			VS_GetDownloadVersion = 4,
			VS_DownloadData = 5,
			VS_MergeData = 6,
			VS_ExtractData = 7,
			VS_DiffUpdate = 8,
			VS_FullUpdate = 9,
			VS_FirstExtract = 10,
			VS_FullUpdate_Extract = 11,
			VS_FullUpdate_GetFileList = 12,
			VS_FullUpdate_GetMetaFile = 13,
			VS_FullUpdate_CompareMetaFile = 14,
			VS_DownApkConfig = 15,
			VS_CreateApk = 16,
			VS_CheckApkMd5 = 17,
			VS_FullUpdate_CreateTask = 18,
			VS_RestoreIFS = 19,
			VS_MergeIFS = 20,
			VS_DownPackage = 21,
			VS_FileDiff = 22,
			VS_FileDiff_DownConfig = 23,
			VS_FileDiff_DownDiff = 24,
			VS_FileDiff_CheckLocalFile = 25,
			VS_FileDiff_MergeDiff = 26,
			VS_FileDiff_RetoreFullIfs = 27,
			VS_FileDiff_DownFullIfs = 28,
			VS_FileDiff_ExtractFullFile = 29,
			VS_FileDiff_CreateTask = 30,
			VS_Filelist_Check = 31,
			VS_Dolphin_Version = 69,
			VS_ApkUpdate = 70,
			VS_ApkUpdateDownConfig = 71,
			VS_ApkUpdateDownDiffFile = 72,
			VS_ApkUpdateDownFullApk = 73,
			VS_ApkUpdateCheckCompletedApk = 74,
			VS_ApkUpdateCheckLocalApk = 75,
			VS_ApkUpdateCheckConfig = 76,
			VS_ApkUpdateCheckDiff = 77,
			VS_ApkUpdateMergeDiff = 78,
			VS_ApkUpdateCheckFull = 79,
			VS_ApkUpdateCheckPredownloadApk = 80,
			VS_SourceUpdateCures = 90,
			VS_SourceUpdateDownloadList = 91,
			VS_SourcePrepareUpdate = 92,
			VS_SourceAnalyseDiff = 93,
			VS_SourceDownload = 94,
			VS_SourceExtract = 95,
			VS_SourceDownload4IOSBGDownload = 96,
			VS_SourceCheckPredownloadPatch = 97,
			VS_SourceExtractPredownloadPatch = 98,
			VS_Success = 99,
			VS_Fail = 100,
			VS_SourcePrepareUpdate_QTCVFSDB = 200,
			VS_SourceAnalyseDiff_QTCVFSDB = 201,
			VS_SourceDownload_QTCVFSDB = 202,
			VS_SourceExtract_QTCVFSDB = 203,
			VS_SourceUpdate_QTCVFSDB = 204
		}

		internal delegate byte OnGetNewVersionInfoFunc(IntPtr callback, IntPtr newVersionInfo, [MarshalAs(UnmanagedType.LPStr)] string fileInfo);

		internal delegate void OnProgressFunc(IntPtr callback, VERSIONSTAGE curVersionStage, ulong totalSize, ulong nowSize);

		internal delegate void OnProgressDetailFunc(IntPtr callback, VERSIONSTAGE curVersionStage, int fileinfo, ulong totalSize, ulong nowSize);

		internal delegate void OnErrorFunc(IntPtr callback, VERSIONSTAGE curVersionStage, uint errorCode);

		internal delegate void OnSuccessFunc(IntPtr callback);

		internal delegate void SaveConfigFunc(IntPtr callback, uint bufferSize, IntPtr configBuffer);

		internal delegate byte OnNoticeInstallApkFunc(IntPtr callback, [MarshalAs(UnmanagedType.LPStr)] string url);

		internal delegate byte OnActionMsgFunc(IntPtr callback, [MarshalAs(UnmanagedType.LPStr)] string url);

		internal delegate byte OnNoticeSourceExtractFunc(IntPtr callback);

		internal delegate byte OnNoticeNextActionFunc(int actionType, IntPtr callback);

		internal delegate void OnDolphinIOSBGDownloadDoneFunc(IntPtr callback);

		public IntPtr mCallBack = IntPtr.Zero;

		private IntPtr pManagedObject = IntPtr.Zero;

		private static IIPSMobileVersionCallBackInterface mImpCB;

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern IntPtr CreateVersionInfoCallBack(OnGetNewVersionInfoFunc onGetNewVersionInfoFunc, OnProgressFunc onProgressFunc, OnProgressDetailFunc onProgressDetailFunc, OnErrorFunc onErrorFunc, OnSuccessFunc onSuccessFunc, OnNoticeInstallApkFunc noticeInstallApk, OnActionMsgFunc msg, OnNoticeSourceExtractFunc onNoticeExtract, OnNoticeNextActionFunc noticeNextActionFunc, IntPtr callback);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern void DestroyVersionInfoCallBack(IntPtr callback);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern IntPtr GetCallBackGCHandle(IntPtr callback);

		public IIPSMobileVersionCallBack(IIPSMobileVersionCallBackInterface imp)
		{
			pManagedObject = GCHandle.ToIntPtr(GCHandle.Alloc(imp, GCHandleType.Normal));
		}

		~IIPSMobileVersionCallBack()
		{
			if (mCallBack != IntPtr.Zero)
			{
				GCHandle.FromIntPtr(GetCallBackGCHandle(mCallBack)).Free();
				DestroyVersionInfoCallBack(mCallBack);
				mCallBack = IntPtr.Zero;
			}
		}

		public void CreateCppVersionInfoCallBack()
		{
			mCallBack = CreateVersionInfoCallBack(OnGetNewVersionInfo, OnProgress, OnProgressDetail, OnError, OnSuccess, OnNoticeInstallApk, OnActionMsg, OnNoticeSourceExtract, OnNoticeNextAction, pManagedObject);
		}

		public void DeleteCppVersionCallBack()
		{
			if (mCallBack != IntPtr.Zero)
			{
				GCHandle.FromIntPtr(GetCallBackGCHandle(mCallBack)).Free();
				DestroyVersionInfoCallBack(mCallBack);
				mCallBack = IntPtr.Zero;
			}
		}

		[MonoPInvokeCallback(typeof(OnGetNewVersionInfoFunc))]
		public static byte OnGetNewVersionInfo(IntPtr callback, IntPtr newVersionInfo, [MarshalAs(UnmanagedType.LPStr)] string fileInfo)
		{
			mImpCB = (IIPSMobileVersionCallBackInterface)GCHandle.FromIntPtr(callback).Target;
			VERSIONINFO newVersionInfo2 = (VERSIONINFO)Marshal.PtrToStructure(newVersionInfo, typeof(VERSIONINFO));
			return mImpCB.OnGetNewVersionInfo(newVersionInfo2, fileInfo);
		}

		[MonoPInvokeCallback(typeof(OnNoticeInstallApkFunc))]
		public static byte OnNoticeInstallApk(IntPtr callback, [MarshalAs(UnmanagedType.LPStr)] string url)
		{
			mImpCB = (IIPSMobileVersionCallBackInterface)GCHandle.FromIntPtr(callback).Target;
			return mImpCB.OnNoticeInstallApk(url);
		}

		[MonoPInvokeCallback(typeof(OnActionMsgFunc))]
		public static byte OnActionMsg(IntPtr callback, [MarshalAs(UnmanagedType.LPStr)] string url)
		{
			mImpCB = (IIPSMobileVersionCallBackInterface)GCHandle.FromIntPtr(callback).Target;
			return mImpCB.OnActionMsg(url);
		}

		[MonoPInvokeCallback(typeof(OnProgressFunc))]
		public static void OnProgress(IntPtr callback, VERSIONSTAGE curVersionStage, ulong totalSize, ulong nowSize)
		{
			mImpCB = (IIPSMobileVersionCallBackInterface)GCHandle.FromIntPtr(callback).Target;
			mImpCB.OnProgress(curVersionStage, totalSize, nowSize);
		}

		[MonoPInvokeCallback(typeof(OnErrorFunc))]
		public static void OnError(IntPtr callback, VERSIONSTAGE curVersionStage, uint errorCode)
		{
			mImpCB = (IIPSMobileVersionCallBackInterface)GCHandle.FromIntPtr(callback).Target;
			mImpCB.OnError(curVersionStage, errorCode);
		}

		[MonoPInvokeCallback(typeof(OnSuccessFunc))]
		public static void OnSuccess(IntPtr callback)
		{
			mImpCB = (IIPSMobileVersionCallBackInterface)GCHandle.FromIntPtr(callback).Target;
			mImpCB.OnSuccess();
		}

		[MonoPInvokeCallback(typeof(OnNoticeSourceExtractFunc))]
		public static byte OnNoticeSourceExtract(IntPtr callback)
		{
			mImpCB = (IIPSMobileVersionCallBackInterface)GCHandle.FromIntPtr(callback).Target;
			return mImpCB.OnNoticeSourceExtract();
		}

		[MonoPInvokeCallback(typeof(OnNoticeNextActionFunc))]
		public static byte OnNoticeNextAction(int actionType, IntPtr callback)
		{
			mImpCB = (IIPSMobileVersionCallBackInterface)GCHandle.FromIntPtr(callback).Target;
			return mImpCB.OnNoticeNextAction((NOTICEACTIONTYPE)actionType);
		}

		[MonoPInvokeCallback(typeof(OnProgressDetailFunc))]
		public static void OnProgressDetail(IntPtr callback, VERSIONSTAGE curVersionStage, int file_info, ulong totalSize, ulong nowSize)
		{
			mImpCB = (IIPSMobileVersionCallBackInterface)GCHandle.FromIntPtr(callback).Target;
			mImpCB.OnProgressDetail(curVersionStage, file_info, totalSize, nowSize);
		}
	}
}
