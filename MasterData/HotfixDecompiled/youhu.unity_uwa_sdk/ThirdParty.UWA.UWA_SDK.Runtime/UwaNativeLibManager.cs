namespace ThirdParty.UWA.UWA_SDK.Runtime
{
	public static class UwaNativeLibManager
	{
		private static bool _isLoaded;

		public static void LoadUwaLibrary()
		{
			if (_isLoaded || Application.platform != RuntimePlatform.Android)
			{
				return;
			}
			try
			{
				using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("java.lang.System"))
				{
					androidJavaClass.CallStatic("loadLibrary", "uwa");
				}
				_isLoaded = true;
				UnityEngine.Debug.Log("[UwaNativeLibManager] libuwa.so loaded successfully via System.loadLibrary");
			}
			catch (Exception arg)
			{
				UnityEngine.Debug.LogError($"[UwaNativeLibManager] Failed to load libuwa.so: {arg}");
			}
		}
	}
}
