namespace GUA
{
	public interface IAccountService
	{
		event OnResultHandler<GUALoginResult> LoginResultEvents;

		event OnResultHandler<GUABaseResult> LoginBaseResultEvents;

		event OnResultHandler<GUAAccountResult> AccountEvents;

		event OnResultHandler<GUALoginResult> ConnectRetEvents;

		event OnResultHandler<GUAQrCodeResult> QrCodeRetEvents;

		event OnResultHandler<GUAIDTokenResult> IDTokenEvents;

		void Login(string channel, string permissions = "", string subChannel = "", string extraJson = "{}");

		void Logout(string channel = "", string subChannel = "", bool channelOnly = false);

		void Bind(string channel, string permissions = "", string subChannel = "", string extraJson = "{}");

		GUALoginResult GetAccountResult();

		void AutoLogin();

		bool SwitchUser(bool useLaunchUser);

		void QueryUserInfo();

		void LoginWithConfirmCode(int actionType = 0, string confirmcode = "", string extraJson = "{}");

		void ResetGuest();

		void LaunchAccountUI(int type, string extraJson);

		void QueryVerifyCodeStatus(string account, string verifyCode, int codeType, string areaCode, string extraJson = "{}", string channel = "Self", string langType = "en_US");

		void QueryRegisterStatus(string account, string areaCode, string extraJson = "{}", string channel = "Self", string langType = "en_US");

		void QueryReceiveEmail(string account, string areaCode, string extraJson = "{}", string channel = "Self", string langType = "en_US");

		void ModifyAccountWithPassword(string oldAccount, string oldPhoneAreaCode, string password, string newAccount, string newAccountVerifyCode, string newPhoneAreaCode, string channel = "Self", string langType = "en_US", string extraJson = "{}");

		void ModifyAccountWithVerifyCode(string oldAccount, string oldAccountVerifyCode, string oldPhoneAreaCode, string newAccount, string newAccountVerifyCode, string newPhoneAreaCode, string channel = "Self", string langType = "en_US", string extraJson = "{}");

		void RequestVerifyCode(string account, int codeType, string areaCode = "86", string extraJson = "{}", string channel = "Self", string langType = "en_US");

		void ResetPasswordWithOldPassword(string account, string oldPassword, string phoneAreaCode, string newPassword, string channel = "Self", string langType = "en_US", string extraJson = "{}");

		void ResetPasswordWithVerifyCode(string account, string verifyCode, string phoneAreaCode, string newPassword, string channel = "Self", string langType = "en_US", string extraJson = "{}");

		void QueryCanBind(int channelid, int accountPlatType, string account, string phoneAreaCode, string extraJson = "{}");

		void QueryBindInfo();

		void QueryAccountProfile();

		void SetAccountInfo(string channel, int channelId, string langType, int accountPlatType, string extraJson = "{}");

		void Register(string account, string password, string verifyCode, string phoneAreaCode, GUAAccountProfile userProfile, string extraJson = "{}");

		void ModifyProfile(GUAAccountProfile profileJson);

		void QueryDataProtectionAcceptance();

		void ModifyDataProtectionAcceptance(string tos_ver, string pp_ver);

		void QueryIDToken();

		GUAIDTokenResult GetIDTokenResult();

		void QueryUserNameStatus(string userName);

		void LoginWithMappedChannel(string channel, string permission, string extraJson);

		void BuildMapWithLoggedinChannel();

		void QueryLegalDocumentsAcceptedVersion();

		void ModifyLegalDocumentsAcceptedVersion(string version);

		void Unbind(int channelId, string uid = "", string extraJson = "{}");

		void LoginWithPassword(string channel, string account, string password, string phoneAreaCode, string permissionList = "", int supportCaptcha = 0, int machineCheckType = 0, string tencentResponse = "", string googleResponse = "");

		void LoginWithVerifyCode(string channel, string account, string password, string verifyCode, string phoneAreaCode, string permissionList = "");

		void RevokeChannelToken();

		void CancelAccountDeletion();

		void ModifyAccountWithLoginState(string oldPhoneAreaCode, string newAccount, string newAccountVerifyCode, string newPhoneAreaCode, string extraJson = "{}");

		void GenerateTransferCode(string password);

		void QueryTransferCode();

		void TransferAccount(string transferCode, string password);

		void LoginWithConfirmCodeForMail(string channel = "", string confirmcode = "", string extraJson = "{}");

		void RequestAccountInfo(string extraJson = "{}");

		void RequestBindDataForAccount(string uid = "=", string token = "=", string extraJson = "{}");

		void RequestGetRecentLoginDays(string recentDay = "", string extraJson = "{}");

		void CanBind(string channel, string channelInfo, string extraJson = "{}");

		void Connect(string channel, string permissions = "", string subChannel = "", string extraJson = "");

		void Unconnect(string channel);

		GUALoginResult GetConnectRet();

		void BindUI(string extraJson = "");

		GUALoginResult GetWakeUpAccountRet();

		void ClearWakeUpAccountRet();

		void Check(string channel, string permissions = "", string subChannel = "", string extraJson = "");

		void CheckLogin(string channel, string permissions = "", string subChannel = "", string extraJson = "");

		void BindWithConfirmCode(string confirmCode, int channelID, string extraJson);

		void CheckUniversalLink(string channel, string subChannel = "", string extraJson = "");

		void ChannelPermissionAuth(string channel, string permissions = "", string subChannel = "", string extraJson = "");

		void SetInstallChannel(string channel);

		void UnInstall();
	}
}
