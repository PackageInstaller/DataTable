namespace GCloud.MSDK
{
	public class MSDKPush
	{
		public static event OnMSDKRetEventHandler<MSDKBaseRet> PushBaseRetEvent;

		public static event OnMSDKRetEventHandler<MSDKPushRet> PushNotificationEvent;

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void registerPushAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string account);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void unregisterPushAdapter([MarshalAs(UnmanagedType.LPStr)] string channel);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void setTagAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string tag);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void setAccountAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string account);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void deleteAccountAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string account);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void deleteTagAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string tag);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void addLocalNotificationAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string localNotificationJson);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void clearLocalNotificationsAdapter([MarshalAs(UnmanagedType.LPStr)] string channel);

		public static void RegisterPush(string channel, string account = "")
		{
			try
			{
				MSDKLog.Log("RegisterPush channel=" + channel + " account=" + account);
				registerPushAdapter(channel, account);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("RegisterPush with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void UnregisterPush(string channel)
		{
			try
			{
				MSDKLog.Log("UnregisterPush channel=" + channel);
				unregisterPushAdapter(channel);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("UnregisterPush with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetTag(string channel, string tag)
		{
			try
			{
				MSDKLog.Log("SetTag channel=" + channel + " tag=" + tag);
				setTagAdapter(channel, tag);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("SetTag with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void DeleteTag(string channel, string tag)
		{
			try
			{
				MSDKLog.Log("DeleteTag channel=" + channel + " tag=" + tag);
				deleteTagAdapter(channel, tag);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("DeleteTag with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetAccount(string channel, string account)
		{
			try
			{
				MSDKLog.Log("SetAccount channel=" + channel + " account=" + account);
				setAccountAdapter(channel, account);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("SetAccount with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void DeleteAccount(string channel, string account)
		{
			try
			{
				MSDKLog.Log("DeleteAccount channel=" + channel + " account=" + account);
				deleteAccountAdapter(channel, account);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("DeleteAccount with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void AddLocalNotification(string channel, MSDKLocalNotification localNotification)
		{
			try
			{
				string text = localNotification.ToString();
				MSDKLog.Log("AddLocalNotification channel=" + channel + " localNotificationJson=" + text);
				addLocalNotificationAdapter(channel, text);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("AddLocalNotification with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void ClearLocalNotifications(string channel)
		{
			try
			{
				MSDKLog.Log("ClearLocalNotifications channel=" + channel);
				clearLocalNotificationsAdapter(channel);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("ClearLocalNotifications with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		internal static void OnPushBaseRet(string json)
		{
			MSDKLog.Log("OnPushBaseRet json= " + json);
			MSDKBaseRet ret = new MSDKBaseRet(json);
			if (PushBaseRetEvent != null)
			{
				try
				{
					PushBaseRetEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for PushBaseRetEvent !");
		}

		internal static void OnPushRet(string json)
		{
			MSDKLog.Log("OnPushRet json= " + json);
			if (PushNotificationEvent != null)
			{
				MSDKPushRet ret = new MSDKPushRet(json);
				try
				{
					PushNotificationEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for PushNotificationEvent !");
		}
	}
}
