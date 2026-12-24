namespace Apollo.IIPSMobile
{
	public class IIPSMobileVersionCallBack
	{
		public struct PROGRAMMEVERSION
		{
			public ushort MajorVersion_Number;

			public ushort MinorVersion_Number;

			public ushort Revision_Number;
		}

		public struct PackageInfo
		{
			public byte enable;

			public ulong id;

			public string version;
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

			public byte canGrayUpdate;

			public byte canPreUpdate;

			public APPVERSION newAppVersion;

			public ulong needDownloadSize;

			public ulong totalDownloadSize;

			public APPVERSION preAppVersion;

			public long subidFilesizePtr;

			public int arraySize;

			public int patchStartIndex;
		}

		public struct DOWNLOADFILEINFO
		{
			public string fromver;

			public string tover;

			public int subid;

			private bool is_change;
		}

		public enum NOTICEACTIONTYPE
		{
			NoticeExtractCompletedType = 1,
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
			VS_DiffUpdata = 8,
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
			VS_SourceUpdateCures = 90,
			VS_SourceUpdateDownloadList = 91,
			VS_SourcePrepareUpdate = 92,
			VS_SourceAnalyseDiff = 93,
			VS_SourceExpandCures = 94,
			VS_SourceDownload = 95,
			VS_SourceExtract = 96,
			VS_SourceCheckMD5 = 97,
			VS_SourceExtractAfterDownload = 98,
			VS_Success = 99,
			VS_Fail = 100
		}

		internal delegate byte OnGetNewVersionInfoFunc(IntPtr callback, IntPtr newVersionInfo, [MarshalAs(UnmanagedType.LPStr)] string fileinfo);

		internal delegate void OnProgressFunc(IntPtr callback, VERSIONSTAGE curVersionStage, ulong totalSize, ulong nowSize);

		internal delegate void OnProgressDetailFunc(IntPtr callback, VERSIONSTAGE curVersionStage, int fileinfo, ulong totalSize, ulong nowSize);

		internal delegate void OnErrorFunc(IntPtr callback, VERSIONSTAGE curVersionStage, uint errorCode, [MarshalAs(UnmanagedType.LPStr)] string errorId);

		internal delegate void OnSuccessFunc(IntPtr callback);

		internal delegate byte OnNoticeInstallApkFunc(IntPtr callback, [MarshalAs(UnmanagedType.LPStr)] string url);

		internal delegate byte OnActionMsgFunc(IntPtr callback, [MarshalAs(UnmanagedType.LPStr)] string url);

		internal delegate byte OnNoticeNextActionFunc(int actionType, IntPtr callback);

		private OnGetNewVersionInfoFunc versionFunc;

		private OnProgressFunc progressFunc;

		private OnErrorFunc errFunc;

		private OnSuccessFunc succFUnc;

		private OnNoticeInstallApkFunc installApk;

		private OnActionMsgFunc actionMsg;

		private OnNoticeNextActionFunc noticeNextAction;

		private OnProgressDetailFunc progressDetail;

		public IntPtr mCallBack = IntPtr.Zero;

		private IntPtr pManagedObject = IntPtr.Zero;

		private static IIPSMobileVersionCallBackInterface mImpCB;

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern IntPtr GZEUSCreateVersionInfoCallBack(OnGetNewVersionInfoFunc onGetNewVersionInfoFunc, OnProgressFunc onProgressFunc, OnProgressDetailFunc onProgressDetailFunc, OnErrorFunc onErrorFunc, OnSuccessFunc onSuccessFunc, OnNoticeInstallApkFunc noticeInstallApk, OnActionMsgFunc msg, OnNoticeNextActionFunc noticeNextActionFunc, IntPtr callback);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern void GZEUSDestroyVersionInfoCallBack(IntPtr callback);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern IntPtr GZEUSGetCallBackGCHandle(IntPtr callback);

		public IIPSMobileVersionCallBack(IIPSMobileVersionCallBackInterface imp)
		{
			pManagedObject = GCHandle.ToIntPtr(GCHandle.Alloc(imp, GCHandleType.Normal));
			versionFunc = OnGetNewVersionInfo;
			progressFunc = OnProgress;
			errFunc = OnError;
			succFUnc = OnSuccess;
			installApk = OnNoticeInstallApk;
			actionMsg = OnActionMsg;
			noticeNextAction = OnNoticeNextAction;
			progressDetail = OnProgressDetail;
		}

		~IIPSMobileVersionCallBack()
		{
			if (mCallBack != IntPtr.Zero)
			{
				GCHandle.FromIntPtr(GZEUSGetCallBackGCHandle(mCallBack)).Free();
				GZEUSDestroyVersionInfoCallBack(mCallBack);
				mCallBack = IntPtr.Zero;
			}
		}

		public void CreateCppVersionInfoCallBack()
		{
			mCallBack = GZEUSCreateVersionInfoCallBack(OnGetNewVersionInfo, OnProgress, OnProgressDetail, OnError, OnSuccess, OnNoticeInstallApk, OnActionMsg, OnNoticeNextAction, pManagedObject);
		}

		public void DeleteCppVersionCallBack()
		{
			if (mCallBack != IntPtr.Zero)
			{
				GCHandle.FromIntPtr(GZEUSGetCallBackGCHandle(mCallBack)).Free();
				GZEUSDestroyVersionInfoCallBack(mCallBack);
				mCallBack = IntPtr.Zero;
			}
		}

		[MonoPInvokeCallback(typeof(OnGetNewVersionInfoFunc))]
		public static byte OnGetNewVersionInfo(IntPtr callback, IntPtr newVersionInfo, [MarshalAs(UnmanagedType.LPStr)] string fileinfo)
		{
			mImpCB = (IIPSMobileVersionCallBackInterface)GCHandle.FromIntPtr(callback).Target;
			VERSIONINFO newVersionInfo2 = (VERSIONINFO)Marshal.PtrToStructure(newVersionInfo, typeof(VERSIONINFO));
			return mImpCB.OnGetNewVersionInfo(newVersionInfo2, fileinfo);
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
		public static void OnError(IntPtr callback, VERSIONSTAGE curVersionStage, uint errorCode, [MarshalAs(UnmanagedType.LPStr)] string errorID)
		{
			mImpCB = (IIPSMobileVersionCallBackInterface)GCHandle.FromIntPtr(callback).Target;
			mImpCB.OnError(curVersionStage, errorCode, errorID);
		}

		[MonoPInvokeCallback(typeof(OnSuccessFunc))]
		public static void OnSuccess(IntPtr callback)
		{
			mImpCB = (IIPSMobileVersionCallBackInterface)GCHandle.FromIntPtr(callback).Target;
			mImpCB.OnSuccess();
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
