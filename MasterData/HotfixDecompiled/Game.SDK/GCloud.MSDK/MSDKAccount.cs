namespace GCloud.MSDK
{
	public class MSDKAccount
	{
		public static event OnMSDKRetEventHandler<MSDKAccountRet> AccountEvent;

		public virtual void onAccountEvent(MSDKAccountRet ret)
		{
			AccountEvent(ret);
		}

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void requestVerifyCodeAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string account, int codeType, int accountType, [MarshalAs(UnmanagedType.LPStr)] string langType, [MarshalAs(UnmanagedType.LPStr)] string areaCode, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void resetPasswordAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, int verifyType, [MarshalAs(UnmanagedType.LPStr)] string account, [MarshalAs(UnmanagedType.LPStr)] string password, [MarshalAs(UnmanagedType.LPStr)] string oldPassword, int accountType, int verifyCode, [MarshalAs(UnmanagedType.LPStr)] string langType, [MarshalAs(UnmanagedType.LPStr)] string areaCode, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void modifyAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, int verifyType, [MarshalAs(UnmanagedType.LPStr)] string account, int accountType, int verifyCode, int verifyCodeModify, [MarshalAs(UnmanagedType.LPStr)] string password, [MarshalAs(UnmanagedType.LPStr)] string accountModify, int accountTypeModify, [MarshalAs(UnmanagedType.LPStr)] string areaCodeModify, [MarshalAs(UnmanagedType.LPStr)] string langType, [MarshalAs(UnmanagedType.LPStr)] string areaCode, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void getRegisterStatusAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string account, int accountType, [MarshalAs(UnmanagedType.LPStr)] string langType, [MarshalAs(UnmanagedType.LPStr)] string areaCode, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void getReceiveEmailAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string account, int accountType, [MarshalAs(UnmanagedType.LPStr)] string langType, [MarshalAs(UnmanagedType.LPStr)] string areaCode, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void getVerifyCodeStatusAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string account, int accountType, int verifyCode, int codeType, [MarshalAs(UnmanagedType.LPStr)] string langType, [MarshalAs(UnmanagedType.LPStr)] string areaCode, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void verifyPasswordAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string account, [MarshalAs(UnmanagedType.LPStr)] string password, int accountType, [MarshalAs(UnmanagedType.LPStr)] string langType, [MarshalAs(UnmanagedType.LPStr)] string areaCode, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		public static void GetVerifyCodeStatus(string channel, string account, int accountType, int verifyCode, int codeType, string langType, string areaCode, string extraJson)
		{
			try
			{
				MSDKLog.Log("GetVerifyCodeStatusAdapter channel= " + channel);
				getVerifyCodeStatusAdapter(channel, account, accountType, verifyCode, codeType, langType, areaCode, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("GetVerifyCodeStatusAdapter with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void GetRegisterStatus(string channel, string account, int accountType, string langType, string areaCode, string extraJson)
		{
			try
			{
				MSDKLog.Log("GetRegisterStatus channel= " + channel);
				getRegisterStatusAdapter(channel, account, accountType, langType, areaCode, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("GetRegisterStatus with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void GetReceiveEmail(string channel, string account, int accountType, string langType, string areaCode, string extraJson)
		{
			try
			{
				MSDKLog.Log("GetReceiveEmail channel= " + channel);
				getReceiveEmailAdapter(channel, account, accountType, langType, areaCode, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("GetReceiveEmail with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void Modify(string channel, int verifyType, string account, int accountType, int verifyCode, int verifyCodeModify, string password, string accountModify, int accountTypeModify, string areaCodeModify, string langType, string areaCode, string extraJson)
		{
			try
			{
				MSDKLog.Log("Modify channel= " + channel);
				modifyAdapter(channel, verifyType, account, accountType, verifyCode, verifyCodeModify, password, accountModify, accountTypeModify, areaCodeModify, langType, areaCode, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("Modify with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void RequestVerifyCode(string channel, string account, int codeType, int accountType, string langType, string areaCode = "86", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("RequestVerifyCode channel= " + channel);
				requestVerifyCodeAdapter(channel, account, codeType, accountType, langType, areaCode, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("RequestVerifyCode with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void ResetPassword(string channel, int verifyType, string account, string password, string oldPassword, int accountType, int verifyCode, string langType, string areaCode = "86", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("ResetPassword channel= " + channel);
				resetPasswordAdapter(channel, verifyType, account, password, oldPassword, accountType, verifyCode, langType, areaCode, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("ResetPassword with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void VerifyPassword(string channel, string account, string password, int accountType, string langType, string areaCode = "86", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("VerifyPassword channel= " + channel);
				verifyPasswordAdapter(channel, account, password, accountType, langType, areaCode, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("VerifyPassword with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		internal static void OnAccountRet(string json)
		{
			MSDKLog.Log("OnAccountRet json= " + json);
			if (AccountEvent != null)
			{
				MSDKAccountRet ret = new MSDKAccountRet(json);
				try
				{
					AccountEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for AccountEvent!");
		}
	}
}
