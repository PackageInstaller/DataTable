namespace NativeGalleryNamespace
{
	public class NGPermissionCallbackAndroid : AndroidJavaProxy
	{
		private readonly NativeGallery.PermissionCallback callback;

		private readonly NGCallbackHelper callbackHelper;

		public NGPermissionCallbackAndroid(NativeGallery.PermissionCallback callback)
			: base("com.yasirkula.unity.NativeGalleryPermissionReceiver")
		{
			this.callback = callback;
			callbackHelper = NGCallbackHelper.Create(autoDestroyWithCallback: true);
		}

		[Preserve]
		public void OnPermissionResult(int result)
		{
			callbackHelper.CallOnMainThread(() =>
			{
				callback((NativeGallery.Permission)result);
			});
		}
	}
}
