namespace GUA.MSDK
{
	public class MSDKAccountService : IAccountService
	{
		public static readonly MSDKAccountService Instance = new MSDKAccountService();

		public event OnResultHandler<GUALoginResult> LoginResultEvents;

		public event OnResultHandler<GUABaseResult> LoginBaseResultEvents;

		public event OnResultHandler<GUALoginResult> ConnectRetEvents;

		public event OnResultHandler<GUAAccountResult> AccountEvents;

		public event OnResultHandler<GUAIDTokenResult> IDTokenEvents;

		public event OnResultHandler<GUAQrCodeResult> QrCodeRetEvents;

		private MSDKAccountService()
		{
			MSDKLogin.LoginBaseRetEvent += OnGUALoginBaseRet;
			MSDKLogin.LoginRetEvent += OnGUALoginRet;
			MSDKLogin.ConnectRetEvent += OnGUAConnectRet;
			MSDKAccount.AccountEvent += OnGUAAccountRet;
		}

		private void OnGUALoginBaseRet(MSDKBaseRet msdkRet)
		{
			GUABaseResult gUABaseResult = DataConverter.ConvertToGUA(msdkRet);
			MSDKLog.Log("OnGUALoginBaseRet json= " + gUABaseResult);
			if (LoginBaseResultEvents != null)
			{
				try
				{
					LoginBaseResultEvents(gUABaseResult);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for GUALoginBaseRetEvent !");
		}

		private void OnGUALoginRet(MSDKLoginRet msdkRet)
		{
			GUALoginResult gUALoginResult = DataConverter.ConvertToGUA(msdkRet);
			MSDKLog.Log("OnGUALoginRet json= " + gUALoginResult);
			if (LoginResultEvents != null)
			{
				try
				{
					LoginResultEvents(gUALoginResult);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for GUALoginRetEvent !");
		}

		private void OnGUAConnectRet(MSDKLoginRet msdkRet)
		{
			GUALoginResult gUALoginResult = DataConverter.ConvertToGUA(msdkRet);
			MSDKLog.Log("nGUAConnectRet json= " + gUALoginResult);
			if (ConnectRetEvents != null)
			{
				try
				{
					ConnectRetEvents(gUALoginResult);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for GUAConnectRetEvent !");
		}

		private void OnGUAAccountRet(MSDKAccountRet msdkRet)
		{
			GUAAccountResult gUAAccountResult = DataConverter.ConvertToGUA(msdkRet);
			MSDKLog.Log("OnGUAAccountRet json = " + gUAAccountResult);
			if (AccountEvents != null)
			{
				try
				{
					AccountEvents(gUAAccountResult);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for GUAAccountEvent!");
		}

		public void Login(string channel, string permissions = "", string subChannel = "", string extraJson = "")
		{
			MSDKLogin.Login(channel, permissions, subChannel, extraJson);
		}

		public void Logout(string channel = "", string subChannel = "", bool channelOnly = false)
		{
			MSDKLogin.Logout(channel, subChannel, channelOnly);
		}

		public void Bind(string channel, string permissions = "", string subChannel = "", string extraJson = "")
		{
			MSDKLogin.Bind(channel, permissions, subChannel, extraJson);
		}

		public GUALoginResult GetAccountResult()
		{
			return DataConverter.ConvertToGUA(MSDKLogin.GetLoginRet());
		}

		public void AutoLogin()
		{
			MSDKLogin.AutoLogin();
		}

		public bool SwitchUser(bool useLaunchUser)
		{
			return MSDKLogin.SwitchUser(useLaunchUser);
		}

		public void QueryUserInfo()
		{
			MSDKLogin.QueryUserInfo();
		}

		public void LoginWithConfirmCode(int actionType = 0, string confirmcode = "", string extraJson = "")
		{
			MSDKLogin.LoginWithConfirmCode(actionType, confirmcode, extraJson);
		}

		public void ResetGuest()
		{
			MSDKLogin.ResetGuest();
		}

		public void LaunchAccountUI(int type, string extraJson)
		{
			MSDKLogin.LoginUI(extraJson);
		}

		public void QueryVerifyCodeStatus(string account, string verifyCode, int codeType, string areaCode, string extraJson, string channel, string langType)
		{
			int accountType = GetAccountType(account);
			MSDKAccount.GetVerifyCodeStatus(channel, account, accountType, int.Parse(verifyCode), codeType, langType, areaCode, extraJson);
		}

		public void QueryRegisterStatus(string channel, string account, string langType, string areaCode, string extraJson)
		{
			int accountType = GetAccountType(account);
			MSDKAccount.GetRegisterStatus(channel, account, accountType, langType, areaCode, extraJson);
		}

		public void QueryReceiveEmail(string channel, string account, string langType, string areaCode, string extraJson)
		{
			int accountType = GetAccountType(account);
			MSDKAccount.GetReceiveEmail(channel, account, accountType, langType, areaCode, extraJson);
		}

		public void ModifyAccountWithPassword(string oldAccount, string oldPhoneAreaCode, string password, string newAccount, string newAccountVerifyCode, string newPhoneAreaCode, string channel, string langType, string extraJson = "{}")
		{
			int accountType = GetAccountType(oldAccount);
			int accountType2 = GetAccountType(newAccount);
			MSDKAccount.Modify(channel, 2, oldAccount, accountType, int.Parse(""), int.Parse(newAccountVerifyCode), password, newAccount, accountType2, newPhoneAreaCode, langType, oldPhoneAreaCode, extraJson);
		}

		public void ModifyAccountWithVerifyCode(string oldAccount, string oldAccountVerifyCode, string oldPhoneAreaCode, string newAccount, string newAccountVerifyCode, string newPhoneAreaCode, string channel, string langType, string extraJson = "{}")
		{
			int accountType = GetAccountType(oldAccount);
			int accountType2 = GetAccountType(newAccount);
			MSDKAccount.Modify(channel, 1, oldAccount, accountType, int.Parse(oldAccountVerifyCode), int.Parse(newAccountVerifyCode), "", newAccount, accountType2, newPhoneAreaCode, langType, oldPhoneAreaCode, extraJson);
		}

		public void RequestVerifyCode(string account, int codeType, string areaCode, string extraJson, string channel, string langType = "")
		{
			int accountType = GetAccountType(account);
			MSDKAccount.RequestVerifyCode(channel, account, codeType, accountType, langType, areaCode, extraJson);
		}

		public void ResetPasswordWithOldPassword(string account, string oldPassword, string phoneAreaCode, string newPassword, string channel, string langType, string extraJson = "{}")
		{
			int accountType = GetAccountType(account);
			MSDKAccount.ResetPassword(channel, 2, account, newPassword, oldPassword, accountType, -1, langType, phoneAreaCode, extraJson);
		}

		public void ResetPasswordWithVerifyCode(string account, string verifyCode, string phoneAreaCode, string newPassword, string channel, string langType, string extraJson = "{}")
		{
			int accountType = GetAccountType(account);
			MSDKAccount.ResetPassword(channel, 1, account, newPassword, "", accountType, int.Parse(verifyCode), langType, phoneAreaCode, extraJson);
		}

		public void CanBind(string channel, string channelInfo, string extraJson = "{}")
		{
			MSDKLogin.CanBind(channel, channelInfo, extraJson);
		}

		public void Connect(string channel, string permissions = "", string subChannel = "", string extraJson = "")
		{
			MSDKLogin.Connect(channel, permissions, subChannel, extraJson);
		}

		public void Unconnect(string channel)
		{
			MSDKLogin.Unconnect(channel);
		}

		public GUALoginResult GetConnectRet()
		{
			return DataConverter.ConvertToGUA(MSDKLogin.GetConnectRet());
		}

		public void BindUI(string extraJson = "")
		{
			MSDKLogin.BindUI(extraJson);
		}

		public GUALoginResult GetWakeUpAccountRet()
		{
			return DataConverter.ConvertToGUA(MSDKLogin.GetWakeUpLoginRet());
		}

		public void ClearWakeUpAccountRet()
		{
			MSDKLogin.ClearWakeUpLoginRet();
		}

		public void Check(string channel, string permissions = "", string subChannel = "", string extraJson = "")
		{
			MSDKLogin.Check(channel, permissions, subChannel, extraJson);
		}

		public void CheckLogin(string channel, string permissions = "", string subChannel = "", string extraJson = "")
		{
			MSDKLogin.CheckLogin(channel, permissions, subChannel, extraJson);
		}

		public void BindWithConfirmCode(string confirmCode, int channelID, string extraJson)
		{
			MSDKLogin.BindWithConfirmCode(confirmCode, channelID, extraJson);
		}

		public void CheckUniversalLink(string channel, string subChannel = "", string extraJson = "")
		{
			MSDKLogin.CheckUniversalLink(channel, subChannel, extraJson);
		}

		public void ChannelPermissionAuth(string channel, string permissions = "", string subChannel = "", string extraJson = "")
		{
			MSDKLogin.ChannelPermissionAuth(channel, permissions, subChannel, extraJson);
		}

		public void SetInstallChannel(string channel)
		{
		}

		public void UnInstall()
		{
		}

		public void QueryCanBind(int channelid, int accountPlatType, string account, string phoneAreaCode, string extraJson = "{}")
		{
			MSDKLog.Log("Waring : function not support");
			if (AccountEvents != null)
			{
				GUAAccountResult gUAAccountResult = new GUAAccountResult();
				gUAAccountResult.MethodId = 10112;
				gUAAccountResult.RetCode = 7;
				gUAAccountResult.RetMsg = "IAccountService.QueryCanBind is not support";
				AccountEvents(gUAAccountResult);
			}
		}

		public void QueryBindInfo()
		{
			MSDKLog.Log("Waring : function not support");
			if (AccountEvents != null)
			{
				GUAAccountResult gUAAccountResult = new GUAAccountResult();
				gUAAccountResult.MethodId = 10140;
				gUAAccountResult.RetCode = 7;
				gUAAccountResult.RetMsg = "IAccountService.QueryBindInfo is not support";
				AccountEvents(gUAAccountResult);
			}
		}

		public void QueryAccountProfile()
		{
			MSDKLog.Log("Waring : function not support");
			if (AccountEvents != null)
			{
				GUAAccountResult gUAAccountResult = new GUAAccountResult();
				gUAAccountResult.MethodId = 10136;
				gUAAccountResult.RetCode = 7;
				gUAAccountResult.RetMsg = "IAccountService.QueryAccountProfile is not support";
				AccountEvents(gUAAccountResult);
			}
		}

		public void SetAccountInfo(string channel, int channelId, string langType, int accountPlatType, string extraJson)
		{
			MSDKLog.Log("Waring : function not support");
		}

		public void Register(string account, string password, string verifyCode, string phoneAreaCode, GUAAccountProfile userProfile, string extraJson)
		{
			MSDKLog.Log("Waring : function not support");
			if (LoginResultEvents != null)
			{
				GUALoginResult gUALoginResult = new GUALoginResult();
				gUALoginResult.MethodId = 10124;
				gUALoginResult.RetCode = 7;
				gUALoginResult.RetMsg = "IAccountService.Register is not support";
				LoginResultEvents(gUALoginResult);
			}
		}

		public void ModifyProfile(GUAAccountProfile profileJson)
		{
			MSDKLog.Log("Waring : function not support");
			if (AccountEvents != null)
			{
				GUAAccountResult gUAAccountResult = new GUAAccountResult();
				gUAAccountResult.MethodId = 10125;
				gUAAccountResult.RetCode = 7;
				gUAAccountResult.RetMsg = "IAccountService.ModifyProfile is not support";
				AccountEvents(gUAAccountResult);
			}
		}

		public void QueryDataProtectionAcceptance()
		{
			MSDKLog.Log("Waring : function not support");
			if (AccountEvents != null)
			{
				GUAAccountResult gUAAccountResult = new GUAAccountResult();
				gUAAccountResult.MethodId = 10134;
				gUAAccountResult.RetCode = 7;
				gUAAccountResult.RetMsg = "IAccountService.QueryDataProtectionAcceptance is not support";
				AccountEvents(gUAAccountResult);
			}
		}

		public void ModifyDataProtectionAcceptance(string tos_ver, string pp_ver)
		{
			MSDKLog.Log("Waring : function not support");
			if (AccountEvents != null)
			{
				GUAAccountResult gUAAccountResult = new GUAAccountResult();
				gUAAccountResult.MethodId = 10135;
				gUAAccountResult.RetCode = 7;
				gUAAccountResult.RetMsg = "IAccountService.ModifyDataProtectionAcceptance is not support";
				AccountEvents(gUAAccountResult);
			}
		}

		public void QueryIDToken()
		{
			MSDKLog.Log("Waring : function not support");
			if (IDTokenEvents != null)
			{
				GUAIDTokenResult gUAIDTokenResult = new GUAIDTokenResult();
				gUAIDTokenResult.MethodId = 10130;
				gUAIDTokenResult.RetCode = 7;
				gUAIDTokenResult.RetMsg = "IAccountService.QueryIDToken is not support";
				IDTokenEvents(gUAIDTokenResult);
			}
		}

		public GUAIDTokenResult GetIDTokenResult()
		{
			MSDKLog.Log("Waring : function not support");
			return null;
		}

		public void QueryUserNameStatus(string userName)
		{
			MSDKLog.Log("Waring : function not support");
			if (AccountEvents != null)
			{
				GUAAccountResult gUAAccountResult = new GUAAccountResult();
				gUAAccountResult.MethodId = 10133;
				gUAAccountResult.RetCode = 7;
				gUAAccountResult.RetMsg = "IAccountService.QueryUserNameStatus is not support";
				AccountEvents(gUAAccountResult);
			}
		}

		public void LoginWithMappedChannel(string channel, string permission, string extraJson)
		{
			MSDKLog.Log("Waring : function not support");
			if (LoginResultEvents != null)
			{
				GUALoginResult gUALoginResult = new GUALoginResult();
				gUALoginResult.MethodId = 10128;
				gUALoginResult.RetCode = 7;
				gUALoginResult.RetMsg = "IAccountService.LoginWithMappedChannel is not support";
				LoginResultEvents(gUALoginResult);
			}
		}

		public void BuildMapWithLoggedinChannel()
		{
			MSDKLog.Log("Waring : function not support");
			if (LoginResultEvents != null)
			{
				GUALoginResult gUALoginResult = new GUALoginResult();
				gUALoginResult.MethodId = 10129;
				gUALoginResult.RetCode = 7;
				gUALoginResult.RetMsg = "IAccountService.BuildMapWithLoggedinChannel is not support";
				LoginResultEvents(gUALoginResult);
			}
		}

		public void QueryLegalDocumentsAcceptedVersion()
		{
			MSDKLog.Log("Waring : function not support");
			if (LoginResultEvents != null)
			{
				GUALoginResult gUALoginResult = new GUALoginResult();
				gUALoginResult.MethodId = 10138;
				gUALoginResult.RetCode = 7;
				gUALoginResult.RetMsg = "IAccountService.QueryLegalDocumentsAcceptedVersion is not support";
				LoginResultEvents(gUALoginResult);
			}
		}

		public void ModifyLegalDocumentsAcceptedVersion(string version)
		{
			MSDKLog.Log("Waring : function not support");
			if (LoginBaseResultEvents != null)
			{
				GUABaseResult gUABaseResult = new GUABaseResult();
				gUABaseResult.MethodId = 10139;
				gUABaseResult.RetCode = 7;
				gUABaseResult.RetMsg = "IAccountService.ModifyLegalDocumentsAcceptedVersion is not support";
				LoginBaseResultEvents(gUABaseResult);
			}
		}

		public void Unbind(int channelId, string uid = "", string extraJson = "{}")
		{
			MSDKLog.Log("Waring : function not support");
			if (LoginBaseResultEvents != null)
			{
				GUABaseResult gUABaseResult = new GUABaseResult();
				gUABaseResult.MethodId = 10132;
				gUABaseResult.RetCode = 7;
				gUABaseResult.RetMsg = "IAccountService.Unbind is not support";
				LoginBaseResultEvents(gUABaseResult);
			}
		}

		public void LoginWithPassword(string channel, string account, string password, string phoneAreaCode, string permissionList = "", int supportCaptcha = 0, int machineCheckType = 0, string tencentResponse = "", string googleResponse = "")
		{
			MSDKLog.Log("Waring : function not support");
			if (LoginResultEvents != null)
			{
				GUALoginResult gUALoginResult = new GUALoginResult();
				gUALoginResult.MethodId = 10102;
				gUALoginResult.RetCode = 7;
				gUALoginResult.RetMsg = "IAccountService.LoginWithPassword is not support";
				LoginResultEvents(gUALoginResult);
			}
		}

		public void LoginWithVerifyCode(string channel, string account, string password, string verifyCode, string phoneAreaCode, string permissionList = "")
		{
			MSDKLog.Log("Waring : function not support");
			if (LoginResultEvents != null)
			{
				GUALoginResult gUALoginResult = new GUALoginResult();
				gUALoginResult.MethodId = 10102;
				gUALoginResult.RetCode = 7;
				gUALoginResult.RetMsg = "IAccountService.LoginWithVerifyCode is not support";
				LoginResultEvents(gUALoginResult);
			}
		}

		public void RevokeChannelToken()
		{
			MSDKLog.Log("Waring : function not support");
		}

		public void CancelAccountDeletion()
		{
			MSDKLog.Log("Waring : function not support");
			if (LoginBaseResultEvents != null)
			{
				GUABaseResult gUABaseResult = new GUABaseResult();
				gUABaseResult.MethodId = 10154;
				gUABaseResult.RetCode = 7;
				gUABaseResult.RetMsg = "IAccountService.CancelAccountDeletion is not support";
				LoginBaseResultEvents(gUABaseResult);
			}
		}

		public void ModifyAccountWithLoginState(string oldPhoneAreaCode, string newAccount, string newAccountVerifyCode, string newPhoneAreaCode, string extraJson = "{}")
		{
			MSDKLog.Log("Waring : function not support");
			if (AccountEvents != null)
			{
				GUAAccountResult gUAAccountResult = new GUAAccountResult();
				gUAAccountResult.MethodId = 10119;
				gUAAccountResult.RetCode = 7;
				gUAAccountResult.RetMsg = "IAccountService.ModifyAccountWithLoginState is not support";
				AccountEvents(gUAAccountResult);
			}
		}

		public void GenerateTransferCode(string password)
		{
			MSDKLog.Log("Waring : function not support");
			if (LoginResultEvents != null)
			{
				GUALoginResult gUALoginResult = new GUALoginResult();
				gUALoginResult.MethodId = 10155;
				gUALoginResult.RetCode = 7;
				gUALoginResult.RetMsg = "IAccountService.GenerateTransferCode is not support";
				LoginResultEvents(gUALoginResult);
			}
		}

		public void QueryTransferCode()
		{
			MSDKLog.Log("Waring : function not support");
			if (LoginResultEvents != null)
			{
				GUALoginResult gUALoginResult = new GUALoginResult();
				gUALoginResult.MethodId = 10156;
				gUALoginResult.RetCode = 7;
				gUALoginResult.RetMsg = "IAccountService.QueryTransferCode is not support";
				LoginResultEvents(gUALoginResult);
			}
		}

		public void TransferAccount(string transferCode, string password)
		{
			MSDKLog.Log("Waring : function not support");
			if (LoginBaseResultEvents != null)
			{
				GUABaseResult gUABaseResult = new GUABaseResult();
				gUABaseResult.MethodId = 10157;
				gUABaseResult.RetCode = 7;
				gUABaseResult.RetMsg = "IAccountService.TransferAccount is not support";
				LoginBaseResultEvents(gUABaseResult);
			}
		}

		public void LoginWithConfirmCodeForMail(string channel = "", string confirmcode = "", string extraJson = "{}")
		{
			MSDKLog.Log("Waring : function not support");
		}

		public void RequestAccountInfo(string extraJson = "{}")
		{
			MSDKLog.Log("Waring : function not support");
		}

		public void RequestBindDataForAccount(string uid = "=", string token = "=", string extraJson = "{}")
		{
			MSDKLog.Log("Waring : function not support");
		}

		public void RequestGetRecentLoginDays(string recentDay = "", string extraJson = "{}")
		{
			MSDKLog.Log("Waring : function not support");
		}

		public static int GetAccountType(string account)
		{
			int num = 1;
			if (account.Contains("@"))
			{
				return 1;
			}
			return 2;
		}
	}
}
