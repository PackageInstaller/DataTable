namespace GCloud
{
	public class RemoteConfig : IRemoteConfig
	{
		public static readonly IRemoteConfig Instance = new RemoteConfig();

		public static event OnConfigureRefreshedStrDelegate RemoteConfigRefreshedEvent;

		private RemoteConfig()
		{
			abase_remoteconfig_SetCallback(OnConfigureRefreshed);
		}

		public long GetLong(string key, long defaultValue)
		{
			return abase_remoteconfig_GetLong(key, defaultValue);
		}

		public string GetString(string key, string defaultValue)
		{
			StringBuilder stringBuilder = new StringBuilder(1280);
			bool flag = abase_remoteconfig_GetString(key, stringBuilder, 1280, defaultValue);
			string text = stringBuilder.ToString();
			if (flag && text.Length > 0)
			{
				return text;
			}
			return "";
		}

		public bool GetBool(string key, bool defaultValue)
		{
			return abase_remoteconfig_GetBool(key, defaultValue);
		}

		public int GetInt(string key, int defaultValue)
		{
			return abase_remoteconfig_GetInt(key, defaultValue);
		}

		public double GetDouble(string key, double defaultValue)
		{
			return abase_remoteconfig_GetDouble(key, defaultValue);
		}

		[MonoPInvokeCallback(typeof(OnConfigureRefreshedDelegate))]
		public static void OnConfigureRefreshed(IntPtr intPtr)
		{
			string text = Marshal.PtrToStringAnsi(intPtr);
			UnityEngine.Debug.Log("OnConfigureRefreshed KeyList : " + text);
			if (RemoteConfigRefreshedEvent != null)
			{
				RemoteConfigRefreshedEvent(text);
			}
		}

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern void abase_remoteconfig_SetCallback([MarshalAs(UnmanagedType.FunctionPtr)] OnConfigureRefreshedDelegate callback);

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern long abase_remoteconfig_GetLong(string key, long defaultValue);

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
		private static extern bool abase_remoteconfig_GetString(string key, [MarshalAs(UnmanagedType.LPStr)] StringBuilder value, int len, string defaultValue);

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool abase_remoteconfig_GetBool(string key, bool defaultValue);

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern int abase_remoteconfig_GetInt(string key, int defaultValue);

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern double abase_remoteconfig_GetDouble(string key, double defaultValue);
	}
}
