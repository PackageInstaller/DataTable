namespace GCloud.HttpDns
{
	public class HttpDns
	{
		private const string kPluginNameGameDefault = "GameDefault";

		private static int timeoutMills_ = 2000;

		private static Thread mMainThread = Thread.CurrentThread;

		private static AndroidJavaObject mHttpDnsObj = null;

		private static bool mIsMainThread => Thread.CurrentThread == mMainThread;

		public static void Init(string appId, bool debug, int timeout)
		{
			timeoutMills_ = timeout;
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			if (androidJavaClass == null)
			{
				UnityEngine.Debug.Log("unityPlayerClass == null");
				return;
			}
			AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			if (androidJavaObject == null)
			{
				UnityEngine.Debug.Log("currentActivityObj == null");
				return;
			}
			mHttpDnsObj = new AndroidJavaObject("com.tencent.gcloud.httpdns.HttpDnsService");
			if (mHttpDnsObj == null)
			{
				UnityEngine.Debug.Log("mHttpDnsObj == null");
				return;
			}
			mHttpDnsObj.Call("init", androidJavaObject, appId, debug, timeout);
		}

		public static bool SetOpenId(string openId)
		{
			return mHttpDnsObj.Call<bool>("setOpenId", new object[1] { openId });
		}

		public static string GetAddrByName(string domain)
		{
			if (!mIsMainThread && AndroidJNI.AttachCurrentThread() != 0)
			{
				return null;
			}
			string result = mHttpDnsObj.Call<string>("getAddrByName", new object[1] { domain });
			if (!mIsMainThread)
			{
				AndroidJNI.DetachCurrentThread();
			}
			return result;
		}

		public static string GetAddrByNameInChannel(string domain, string netChannel)
		{
			if (!mIsMainThread && AndroidJNI.AttachCurrentThread() != 0)
			{
				return null;
			}
			string result = mHttpDnsObj.Call<string>("getAddrByName", new object[2] { domain, netChannel });
			if (!mIsMainThread)
			{
				AndroidJNI.DetachCurrentThread();
			}
			return result;
		}

		public static int SetRecursiveToken(string token)
		{
			if (!mIsMainThread && AndroidJNI.AttachCurrentThread() != 0)
			{
				return -10;
			}
			int result = mHttpDnsObj.Call<int>("setRecursiveToken", new object[1] { token });
			if (!mIsMainThread)
			{
				AndroidJNI.DetachCurrentThread();
			}
			return result;
		}

		public static string GetAddrByNameRecursive(string domain)
		{
			if (!mIsMainThread && AndroidJNI.AttachCurrentThread() != 0)
			{
				return null;
			}
			string result = mHttpDnsObj.Call<string>("getHostByNameRecursive", new object[3] { "GameDefault", domain, timeoutMills_ });
			if (!mIsMainThread)
			{
				AndroidJNI.DetachCurrentThread();
			}
			return result;
		}
	}
}
