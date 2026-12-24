namespace GCloud
{
	public class GCloudCore
	{
		private static GCloudCore instance;

		public static bool hasInit;

		public static GCloudCore Instance
		{
			get
			{
				if (instance == null)
				{
					instance = new GCloudCore();
				}
				return instance;
			}
		}

		private GCloudCore()
		{
		}

		public int Initialize()
		{
			if (hasInit)
			{
				return 0;
			}
			int result = gcloudcore_init(null, 0);
			hasInit = true;
			return result;
		}

		public void SetLogLevel(int level)
		{
			GCloudCore_SetABaseLogLevel(level);
		}

		public void SetLogMode(int mode)
		{
			GCloudCore_SetABaseLogMode(mode);
		}

		public bool SetRemoteConfigUrl(string url)
		{
			return gcloudcore_configure_seturl(url);
		}

		public bool ClearRemoteConfigCache()
		{
			return gcloudcore_configure_clear();
		}

		public void SetUserInfo(string channelid, string openid)
		{
			gcloudcore_setUserInfo(channelid, openid);
		}

		public void OnApplicationQuit()
		{
			UnityEngine.Debug.Log("GCloudCore OnApplicationQuit");
			gcloudcore_releaseInstance();
		}

		public void SetSPID(string spid)
		{
			gcloudcore_set_spid(spid);
		}

		public void SetConfig(string section, string key, string setvalue)
		{
			gcloudcore_set_config(section, key, setvalue);
		}

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern int gcloudcore_init(byte[] buff, int size);

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern void GCloudCore_SetABaseLogLevel(int level);

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern void GCloudCore_SetABaseLogMode(int mode);

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloudcore_releaseInstance();

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloudcore_configure_seturl([MarshalAs(UnmanagedType.LPStr)] string url);

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool gcloudcore_configure_clear();

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloudcore_setUserInfo([MarshalAs(UnmanagedType.LPStr)] string channelid, [MarshalAs(UnmanagedType.LPStr)] string openid);

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloudcore_set_spid([MarshalAs(UnmanagedType.LPStr)] string spid);

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloudcore_set_config([MarshalAs(UnmanagedType.LPStr)] string section, [MarshalAs(UnmanagedType.LPStr)] string key, [MarshalAs(UnmanagedType.LPStr)] string setvalue);
	}
}
