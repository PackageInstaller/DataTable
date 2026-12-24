namespace IIPSMobile
{
	public class DownloadCallBack
	{
		internal delegate void OnDownloadErrorFunc(IntPtr callback, uint taskId, uint errorCode);

		internal delegate void OnDownloadSuccessFunc(IntPtr callback, uint taskId);

		internal delegate void OnDownloadProgressFunc(IntPtr callback, uint taskId, DataDownloader.DownloadInfo info);

		private OnDownloadErrorFunc errFunc;

		private OnDownloadSuccessFunc succFunc;

		private OnDownloadProgressFunc progressFunc;

		public static IIPSMobileDownloadCallbackInterface mCBImp;

		public IntPtr mCallBack = IntPtr.Zero;

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern IntPtr CreateDownlaodMgrCallBack(OnDownloadErrorFunc onDownloadError, OnDownloadSuccessFunc onDownloadSuccess, OnDownloadProgressFunc onDownloadProgress, IntPtr callback);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern void DestroyDownlaodMgrCallBack(IntPtr callback);

		[DllImport("gcloud", ExactSpelling = true)]
		private static extern IntPtr GetDownloadCallbackGCHandle(IntPtr callback);

		public DownloadCallBack(IIPSMobileDownloadCallbackInterface CBImp)
		{
			IntPtr callback = GCHandle.ToIntPtr(GCHandle.Alloc(CBImp, GCHandleType.Normal));
			errFunc = OnDownloadError;
			succFunc = OnDownloadSuccess;
			progressFunc = OnDownloadProgress;
			mCallBack = CreateDownlaodMgrCallBack(errFunc, succFunc, progressFunc, callback);
		}

		~DownloadCallBack()
		{
			if (mCallBack != IntPtr.Zero)
			{
				GCHandle.FromIntPtr(GetDownloadCallbackGCHandle(mCallBack)).Free();
				DestroyDownlaodMgrCallBack(mCallBack);
			}
		}

		[MonoPInvokeCallback(typeof(OnDownloadErrorFunc))]
		public static void OnDownloadError(IntPtr callback, uint taskId, uint errorCode)
		{
			mCBImp = (IIPSMobileDownloadCallbackInterface)GCHandle.FromIntPtr(callback).Target;
			mCBImp.OnDownloadError(taskId, errorCode);
		}

		[MonoPInvokeCallback(typeof(OnDownloadProgressFunc))]
		public static void OnDownloadProgress(IntPtr callback, uint taskId, DataDownloader.DownloadInfo info)
		{
			mCBImp = (IIPSMobileDownloadCallbackInterface)GCHandle.FromIntPtr(callback).Target;
			mCBImp.OnDownloadProgress(taskId, info);
		}

		[MonoPInvokeCallback(typeof(OnDownloadSuccessFunc))]
		public static void OnDownloadSuccess(IntPtr callback, uint taskId)
		{
			mCBImp = (IIPSMobileDownloadCallbackInterface)GCHandle.FromIntPtr(callback).Target;
			mCBImp.OnDownloadSuccess(taskId);
		}
	}
}
