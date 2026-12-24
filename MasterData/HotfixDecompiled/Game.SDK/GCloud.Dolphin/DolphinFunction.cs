namespace GCloud.Dolphin
{
	internal class DolphinFunction
	{
		public static string GetCurrentVersionApkPath()
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			if (androidJavaClass == null)
			{
				return null;
			}
			AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			if (androidJavaObject == null)
			{
				return null;
			}
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getApplicationContext", Array.Empty<object>());
			if (androidJavaObject2 == null)
			{
				return null;
			}
			AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.tencent.gcloud.dolphin.CuIIPSMobile");
			if (androidJavaClass2 == null)
			{
				return null;
			}
			string text = androidJavaClass2.CallStatic<string>("GetApkAbsPath", new object[1] { androidJavaObject2 });
			if (text == "error")
			{
				return null;
			}
			return text;
		}

		public static string GetCurrentVersionObbPath()
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			if (androidJavaClass == null)
			{
				return null;
			}
			AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			if (androidJavaObject == null)
			{
				return null;
			}
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getApplicationContext", Array.Empty<object>());
			if (androidJavaObject2 == null)
			{
				return null;
			}
			AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.tencent.gcloud.dolphin.CuIIPSMobile");
			if (androidJavaClass2 == null)
			{
				return null;
			}
			string text = androidJavaClass2.CallStatic<string>("GetObbAbsPath", new object[1] { androidJavaObject2 });
			if (text == "error")
			{
				return null;
			}
			return text;
		}

		public static string GetCurrentVersionCode()
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			if (androidJavaClass == null)
			{
				return null;
			}
			AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			if (androidJavaObject == null)
			{
				return null;
			}
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getApplicationContext", Array.Empty<object>());
			if (androidJavaObject2 == null)
			{
				return null;
			}
			AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.tencent.gcloud.dolphin.CuIIPSMobile");
			if (androidJavaClass2 == null)
			{
				return null;
			}
			string text = androidJavaClass2.CallStatic<string>("getVersionCode", new object[1] { androidJavaObject2 });
			if (text == "error")
			{
				return null;
			}
			return text;
		}

		public static string GetCurrentBundleId()
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			if (androidJavaClass == null)
			{
				return null;
			}
			AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			if (androidJavaObject == null)
			{
				return null;
			}
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getApplicationContext", Array.Empty<object>());
			if (androidJavaObject2 == null)
			{
				return null;
			}
			AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.tencent.gcloud.dolphin.CuIIPSMobile");
			if (androidJavaClass2 == null)
			{
				return null;
			}
			string text = androidJavaClass2.CallStatic<string>("getBundleId", new object[1] { androidJavaObject2 });
			if (text == "error")
			{
				return null;
			}
			return text;
		}

		public static string GetFirstExtractIfsPath(bool bFirst_source_in_apk, bool bObb_type)
		{
			string text = null;
			if (bFirst_source_in_apk)
			{
				text = GetCurrentVersionApkPath();
			}
			else
			{
				string currentVersionCode = GetCurrentVersionCode();
				string currentBundleId = GetCurrentBundleId();
				if (currentVersionCode == null || currentBundleId == null)
				{
					return null;
				}
				text = GetCurrentVersionObbPath() + (bObb_type ? "/main." : "/patch.") + currentVersionCode + "." + currentBundleId + ".obb";
			}
			if (text == null)
			{
				return null;
			}
			return "apk://" + text + "?assets/first_source.png";
		}

		public static string GetCurrentSDCardPath()
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.tencent.gcloud.dolphin.CuIIPSMobile");
			if (androidJavaClass == null)
			{
				return null;
			}
			string text = androidJavaClass.CallStatic<string>("GetSDCardPath", Array.Empty<object>());
			if (text == "error")
			{
				return null;
			}
			return text;
		}
	}
}
