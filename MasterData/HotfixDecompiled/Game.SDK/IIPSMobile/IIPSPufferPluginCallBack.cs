namespace IIPSMobile
{
	public class IIPSPufferPluginCallBack
	{
		public struct VERSIONINFO
		{
			public ushort MajorVersion_Number;

			public ushort MinorVersion_Number;

			public ushort Revision_Number;

			public ushort DataVersion;
		}

		internal delegate void OnInitReturnFunc(IntPtr callback, bool isSuccess, uint errorCode);

		internal delegate void OnInitProgresFunc(IntPtr callback, uint stage, ulong nowSize, ulong totalSize);

		internal delegate void OnDownloadReturnFunc(IntPtr callback, ulong taskId, ulong fileid, bool isSuccess, uint errorCode);

		internal delegate void OnDownloadProgressFunc(IntPtr callback, ulong taskId, ulong nowSize, ulong totalSize);

		internal delegate void OnRestoreReturnFunc(IntPtr callback, bool isSuccess, uint errorCode);

		internal delegate void OnRestoreProgresFunc(IntPtr callback, uint stage, ulong nowSize, ulong totalSize);

		internal delegate void OnDownloadBatchReturnFunc(IntPtr callback, ulong batchTaskId, ulong fileid, bool isSuccess, uint errorCode, uint batchType, [MarshalAs(UnmanagedType.LPStr)] string strRet);

		internal delegate void OnDownloadBatchProgressFunc(IntPtr callback, ulong batchTaskId, ulong nowSize, ulong totalSize);

		internal delegate void OnDownloadIOSBackgroundDoneFunc(IntPtr callback);

		internal delegate void OnPufferFileListItemFunc(IntPtr callback, [MarshalAs(UnmanagedType.LPStr)] string strFileName, uint fileStatus);

		internal delegate void OnExtractProgressFunc(IntPtr callback, ulong taskId, ulong nowSize, ulong totalSize);

		internal delegate void OnVersionInfoFunc(IntPtr callback, IntPtr versionInfo, [MarshalAs(UnmanagedType.LPStr)] string customStr, [MarshalAs(UnmanagedType.LPStr)] string desc);

		public IntPtr mCallBack = IntPtr.Zero;

		private IntPtr pManagedObject = IntPtr.Zero;

		private static IIPSMobilePufferCallbackInterface mImpCB;

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern IntPtr CreatePufferCallBack(OnInitReturnFunc onInitReturnFunc, OnInitProgresFunc onInitProgresFunc, OnDownloadReturnFunc onDownloadReturnFunc, OnDownloadProgressFunc onDownloadProgressFunc, OnRestoreReturnFunc onRestoreReturnFunc, OnRestoreProgresFunc onRestoreProgresFunc, OnDownloadBatchReturnFunc onDownloadBatchReturnFunc, OnDownloadBatchProgressFunc onDownloadBatchProgressFunc, OnDownloadIOSBackgroundDoneFunc onDownloadIOSBackgroundDoneFunc, OnPufferFileListItemFunc onPufferFileListItemFunc, OnExtractProgressFunc onExtractProgressFunc, OnVersionInfoFunc onVersionInfoFunc, IntPtr callback);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern void DestroyPufferCallBack(IntPtr callback);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern IntPtr GetPufferCallBackGCHandle(IntPtr callback);

		public IIPSPufferPluginCallBack(IIPSMobilePufferCallbackInterface imp)
		{
			pManagedObject = GCHandle.ToIntPtr(GCHandle.Alloc(imp, GCHandleType.Normal));
		}

		public void CreateCppPufferCallBack()
		{
			mCallBack = CreatePufferCallBack(OnInitReturn, OnInitProgress, OnDownloadReturn, OnDownloadProgress, OnRestoreReturn, OnRestoreProgress, OnDownloadBatchReturn, OnDownloadBatchProgress, OnDownloadIOSBackgroundDone, OnPufferFileListItem, OnExtractProgress, OnVersionInfo, pManagedObject);
		}

		public void DeleteCppVersionCallBack()
		{
			if (mCallBack != IntPtr.Zero)
			{
				GCHandle.FromIntPtr(GetPufferCallBackGCHandle(mCallBack)).Free();
				DestroyPufferCallBack(mCallBack);
				mCallBack = IntPtr.Zero;
			}
		}

		[MonoPInvokeCallback(typeof(OnInitReturnFunc))]
		public static void OnInitReturn(IntPtr callback, bool isSuccess, uint errorCode)
		{
			mImpCB = (IIPSMobilePufferCallbackInterface)GCHandle.FromIntPtr(callback).Target;
			mImpCB.OnPufferInitReturn(isSuccess, errorCode);
		}

		[MonoPInvokeCallback(typeof(OnInitProgresFunc))]
		public static void OnInitProgress(IntPtr callback, uint stage, ulong nowSize, ulong totalSize)
		{
			mImpCB = (IIPSMobilePufferCallbackInterface)GCHandle.FromIntPtr(callback).Target;
			mImpCB.OnPufferInitProgress(stage, nowSize, totalSize);
		}

		[MonoPInvokeCallback(typeof(OnDownloadReturnFunc))]
		public static void OnDownloadReturn(IntPtr callback, ulong taskId, ulong fileid, bool isSuccess, uint errorCode)
		{
			mImpCB = (IIPSMobilePufferCallbackInterface)GCHandle.FromIntPtr(callback).Target;
			mImpCB.OnPufferDownloadReturn(taskId, fileid, isSuccess, errorCode);
		}

		[MonoPInvokeCallback(typeof(OnDownloadProgressFunc))]
		public static void OnDownloadProgress(IntPtr callback, ulong taskId, ulong nowSize, ulong totalSize)
		{
			mImpCB = (IIPSMobilePufferCallbackInterface)GCHandle.FromIntPtr(callback).Target;
			mImpCB.OnPufferDownloadProgress(taskId, nowSize, totalSize);
		}

		[MonoPInvokeCallback(typeof(OnRestoreReturnFunc))]
		public static void OnRestoreReturn(IntPtr callback, bool isSuccess, uint errorCode)
		{
			mImpCB = (IIPSMobilePufferCallbackInterface)GCHandle.FromIntPtr(callback).Target;
			mImpCB.OnPufferRestoreReturn(isSuccess, errorCode);
		}

		[MonoPInvokeCallback(typeof(OnRestoreProgresFunc))]
		public static void OnRestoreProgress(IntPtr callback, uint stage, ulong nowSize, ulong totalSize)
		{
			mImpCB = (IIPSMobilePufferCallbackInterface)GCHandle.FromIntPtr(callback).Target;
			mImpCB.OnPufferRestoreProgress(stage, nowSize, totalSize);
		}

		[MonoPInvokeCallback(typeof(OnDownloadBatchReturnFunc))]
		public static void OnDownloadBatchReturn(IntPtr callback, ulong batchTaskId, ulong fileid, bool isSuccess, uint errorCode, uint batchType, [MarshalAs(UnmanagedType.LPStr)] string strRet)
		{
			mImpCB = (IIPSMobilePufferCallbackInterface)GCHandle.FromIntPtr(callback).Target;
			mImpCB.OnPufferDownloadBatchReturn(batchTaskId, fileid, isSuccess, errorCode, batchType, strRet);
		}

		[MonoPInvokeCallback(typeof(OnDownloadBatchProgressFunc))]
		public static void OnDownloadBatchProgress(IntPtr callback, ulong batchTaskId, ulong nowSize, ulong totalSize)
		{
			mImpCB = (IIPSMobilePufferCallbackInterface)GCHandle.FromIntPtr(callback).Target;
			mImpCB.OnPufferDownloadBatchProgress(batchTaskId, nowSize, totalSize);
		}

		[MonoPInvokeCallback(typeof(OnDownloadIOSBackgroundDoneFunc))]
		public static void OnDownloadIOSBackgroundDone(IntPtr callback)
		{
			mImpCB = (IIPSMobilePufferCallbackInterface)GCHandle.FromIntPtr(callback).Target;
			mImpCB.OnPufferDownloadIOSBackgroundDone();
		}

		[MonoPInvokeCallback(typeof(OnPufferFileListItemFunc))]
		public static void OnPufferFileListItem(IntPtr callback, [MarshalAs(UnmanagedType.LPStr)] string strFileName, uint fileStatus)
		{
			mImpCB = (IIPSMobilePufferCallbackInterface)GCHandle.FromIntPtr(callback).Target;
			mImpCB.OnPufferFileListItem(strFileName, fileStatus);
		}

		[MonoPInvokeCallback(typeof(OnExtractProgressFunc))]
		public static void OnExtractProgress(IntPtr callback, ulong taskId, ulong nowSize, ulong totalSize)
		{
			mImpCB = (IIPSMobilePufferCallbackInterface)GCHandle.FromIntPtr(callback).Target;
			mImpCB.OnPufferExtractProgress(taskId, nowSize, totalSize);
		}

		[MonoPInvokeCallback(typeof(OnVersionInfoFunc))]
		public static void OnVersionInfo(IntPtr callback, IntPtr versionInfo, [MarshalAs(UnmanagedType.LPStr)] string customStr, [MarshalAs(UnmanagedType.LPStr)] string desc)
		{
			mImpCB = (IIPSMobilePufferCallbackInterface)GCHandle.FromIntPtr(callback).Target;
			VERSIONINFO versionInfo2 = (VERSIONINFO)Marshal.PtrToStructure(versionInfo, typeof(VERSIONINFO));
			mImpCB.OnPufferVersionInfo(versionInfo2, customStr, desc);
		}
	}
}
