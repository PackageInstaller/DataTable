namespace VGame.SDK.FoldScreen
{
	public static class AndroidAppWindow
	{
		private static int s_sdk = -1;

		private static bool s_loggedFailure;

		public static bool TryGet(out int width, out int height)
		{
			width = 0;
			height = 0;
			try
			{
				if (s_sdk < 0)
				{
					using AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.os.Build$VERSION");
					s_sdk = androidJavaClass.GetStatic<int>("SDK_INT");
				}
				if (s_sdk < 30)
				{
					return false;
				}
				using AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
				using AndroidJavaObject androidJavaObject = androidJavaClass2.GetStatic<AndroidJavaObject>("currentActivity");
				using AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getWindowManager", Array.Empty<object>());
				using AndroidJavaObject androidJavaObject3 = androidJavaObject2.Call<AndroidJavaObject>("getCurrentWindowMetrics", Array.Empty<object>());
				using AndroidJavaObject androidJavaObject4 = androidJavaObject3.Call<AndroidJavaObject>("getBounds", Array.Empty<object>());
				width = androidJavaObject4.Call<int>("width", Array.Empty<object>());
				height = androidJavaObject4.Call<int>("height", Array.Empty<object>());
				return width > 0 && height > 0;
			}
			catch (Exception ex)
			{
				if (!s_loggedFailure)
				{
					s_loggedFailure = true;
					UnityEngine.Debug.LogWarning("[FoldScreen] read app window failed: " + ex.Message);
				}
				return false;
			}
		}
	}
}
