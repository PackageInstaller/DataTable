namespace GCloud.MSDK
{
	public class MSDKLogin
	{
		public static event OnMSDKRetEventHandler<MSDKBaseRet> LoginBaseRetEvent;

		public static event OnMSDKRetEventHandler<MSDKLoginRet> LoginRetEvent;

		public static event OnMSDKRetEventHandler<MSDKLoginRet> ConnectRetEvent;

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void loginAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string permissions, [MarshalAs(UnmanagedType.LPStr)] string subChannel, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void qrLoginAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string permissions, [MarshalAs(UnmanagedType.LPStr)] string subChannel, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void channelPermissionAuthAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string permissions, [MarshalAs(UnmanagedType.LPStr)] string subChannel, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void logoutAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string subChannel, bool channelOnly);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern string getLoginRetAdapter();

		[DllImport("MSDKUnityAdapter")]
		private static extern void autoLoginAdapter();

		[DllImport("MSDKUnityAdapter")]
		private static extern void bindAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string permissions, [MarshalAs(UnmanagedType.LPStr)] string subChannel, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter")]
		private static extern void canBindAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string channelInfo, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter")]
		private static extern void loginWithConfirmcodeAdapter(int actionType, [MarshalAs(UnmanagedType.LPStr)] string confirmcode, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void checkUniversalLinkAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string subChannel, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter")]
		private static extern void queryUserInfoAdapter();

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void connectAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string permissions, [MarshalAs(UnmanagedType.LPStr)] string subChannel, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter")]
		private static extern void unconnectAdapter([MarshalAs(UnmanagedType.LPStr)] string channel);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern string getConnectRetAdapter();

		[DllImport("MSDKUnityAdapter")]
		private static extern bool switchUserAdapter(bool useLaunchUser);

		[DllImport("MSDKUnityAdapter")]
		private static extern void resetGuestAdapter();

		[DllImport("MSDKUnityAdapter")]
		private static extern void bindUIAdapter([MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter")]
		private static extern void loginUIAdapter([MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter")]
		private static extern void checkAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string permissions, [MarshalAs(UnmanagedType.LPStr)] string subChannel, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter")]
		private static extern void checkLoginAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string permissions, [MarshalAs(UnmanagedType.LPStr)] string subChannel, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter")]
		private static extern void bindWithConfirmCodeAdapter([MarshalAs(UnmanagedType.LPStr)] string confirmCode, int channelID, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter")]
		private static extern void loginWithPrivacyAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string permissions, [MarshalAs(UnmanagedType.LPStr)] string subChannel, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		public virtual void onLoginBaseRetEvent(MSDKBaseRet ret)
		{
			LoginBaseRetEvent(ret);
		}

		public virtual void onLoginRetEvent(MSDKLoginRet ret)
		{
			LoginRetEvent(ret);
		}

		public virtual void onConnectRetEvent(MSDKLoginRet ret)
		{
			ConnectRetEvent(ret);
		}

		public static void Login(string channel, string permissions = "", string subChannel = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("login channel= " + channel + " permissions=" + permissions + " subChannel=" + subChannel + " extraJson=" + extraJson);
				loginAdapter(channel, permissions, subChannel, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("Login with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void QRLogin(string channel, string permissions = "", string subChannel = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("qrLogin channel= " + channel + " permissions=" + permissions + " subChannel=" + subChannel + " extraJson=" + extraJson);
				qrLoginAdapter(channel, permissions, subChannel, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("QRLogin error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void ChannelPermissionAuth(string channel, string permissions = "", string subChannel = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("channelPermissionAuth channel= " + channel + " permissions=" + permissions + " subChannel=" + subChannel + " extraJson=" + extraJson);
				channelPermissionAuthAdapter(channel, permissions, subChannel, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("VideoChannelAuth with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void CheckUniversalLink(string channel, string subChannel = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("CheckUniversalLink channel= " + channel + " subChannel=" + subChannel + " extraJson=" + extraJson);
				checkUniversalLinkAdapter(channel, subChannel, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("CheckUniversalLink unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void Logout(string channel = "", string subChannel = "", bool channelOnly = false)
		{
			try
			{
				MSDKLog.Log("Logout channel=" + channel + " subChannel=" + subChannel + " channelOnly=" + channelOnly);
				logoutAdapter(channel, subChannel, channelOnly);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("Logout with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void Bind(string channel, string permissions = "", string subChannel = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("Bind channel=" + channel + " permissions=" + permissions + " subChannel=" + subChannel + " extraJson=" + extraJson);
				bindAdapter(channel, permissions, subChannel, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("Bind with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void CanBind(string channel, string channelInfo, string extraJson = "")
		{
			try
			{
				MSDKLog.Log("CanBind channel=" + channel + " channelInfo=" + channelInfo + " extraJson=" + extraJson);
				canBindAdapter(channel, channelInfo, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("CanBind with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void Connect(string channel, string permissions = "", string subChannel = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("connect channel= " + channel + " permissions=" + permissions + " subChannel=" + subChannel + " extraJson=" + extraJson);
				connectAdapter(channel, permissions, subChannel, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("Connect with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void Unconnect(string channel)
		{
			try
			{
				MSDKLog.Log("unconnect channel= " + channel);
				unconnectAdapter(channel);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("unconnect with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static MSDKLoginRet GetConnectRet()
		{
			try
			{
				string connectRetAdapter = getConnectRetAdapter();
				MSDKLog.Log("GetConnectRet retJson= " + connectRetAdapter);
				if (!string.IsNullOrEmpty(connectRetAdapter))
				{
					return new MSDKLoginRet(connectRetAdapter);
				}
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("GetConnectRet with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
			return null;
		}

		public static MSDKLoginRet GetLoginRet()
		{
			try
			{
				string loginRetAdapter = getLoginRetAdapter();
				MSDKLog.Log("GetLoginRet retJson= " + loginRetAdapter);
				if (!string.IsNullOrEmpty(loginRetAdapter))
				{
					return new MSDKLoginRet(loginRetAdapter);
				}
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("GetLoginRet with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
			return null;
		}

		public static void AutoLogin()
		{
			try
			{
				MSDKLog.Log("AutoLogin");
				autoLoginAdapter();
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("AutoLogin with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static bool SwitchUser(bool useLaunchUser)
		{
			try
			{
				MSDKLog.Log("SwitchUser useLaunchUser=" + useLaunchUser);
				return switchUserAdapter(useLaunchUser);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("SwitchUser with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
			return false;
		}

		public static void QueryUserInfo()
		{
			try
			{
				MSDKLog.Log("QueryUserInfo");
				queryUserInfoAdapter();
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("QueryUserInfo with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void LoginWithConfirmCode(int actionType = 0, string confirmcode = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("LoginWithConfirmCode confirmcode= " + confirmcode + " actionType" + actionType + " extraJson" + extraJson);
				loginWithConfirmcodeAdapter(actionType, confirmcode, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("LoginWithConfirmCode with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void ResetGuest()
		{
			try
			{
				MSDKLog.Log("ResetGuest Account");
				resetGuestAdapter();
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("LoginWithConfirmCode with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void LoginUI(string extraJson = "")
		{
			try
			{
				MSDKLog.Log("LoginUI");
				loginUIAdapter(extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("LoginWithConfirmCode with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void BindUI(string extraJson = "")
		{
			try
			{
				MSDKLog.Log("BindUI");
				bindUIAdapter(extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("LoginWithConfirmCode with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		private static void UnityEditorLogin(MSDKMethodNameID methodId, string channel = "", string subChannel = "")
		{
		}

		private static void UnityEditorConnect(MSDKMethodNameID methodId, string channel = "", string subChannel = "")
		{
		}

		private static void UnityEditorLogout()
		{
		}

		internal static void OnLoginBaseRet(string json)
		{
			MSDKLog.Log("OnLoginBaseRet json= " + json);
			if (LoginBaseRetEvent != null)
			{
				MSDKBaseRet ret = new MSDKBaseRet(json);
				try
				{
					LoginBaseRetEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for LoginBaseRetEvent !");
		}

		internal static void OnLoginRet(string json)
		{
			MSDKLog.Log("OnLoginRet json= " + json);
			if (LoginRetEvent != null)
			{
				MSDKLoginRet ret = new MSDKLoginRet(json);
				try
				{
					LoginRetEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for LoginRetEvent !");
		}

		internal static void OnConnectRet(string json)
		{
			MSDKLog.Log("OnConnectRet json= " + json);
			if (ConnectRetEvent != null)
			{
				MSDKLoginRet ret = new MSDKLoginRet(json);
				try
				{
					ConnectRetEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for ConnectRetEvent !");
		}

		public static MSDKLoginRet GetWakeUpLoginRet()
		{
			return MSDKMessageCenter.Instance.GetWakeUpLoginRet();
		}

		public static void ClearWakeUpLoginRet()
		{
			MSDKMessageCenter.Instance.ClearWakeUpLoginRet();
		}

		public static void Check(string channel, string permissions = "", string subChannel = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("Check");
				checkAdapter(channel, permissions, subChannel, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("Check with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void CheckLogin(string channel, string permissions = "", string subChannel = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("CheckLogin");
				checkLoginAdapter(channel, permissions, subChannel, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("CheckLogin with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void BindWithConfirmCode(string confirmCode, int channelID, string extraJson)
		{
			try
			{
				MSDKLog.Log("BindWithConfirmCode");
				bindWithConfirmCodeAdapter(confirmCode, channelID, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("BindWithConfirmCode with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void LoginWithPrivacy(string channel, string permissions = "", string subChannel = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("loginWithPrivacy channel= " + channel + " permissions=" + permissions + " subChannel=" + subChannel + " extraJson=" + extraJson);
				loginWithPrivacyAdapter(channel, permissions, subChannel, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("loginWithPrivacy with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}
	}
}
