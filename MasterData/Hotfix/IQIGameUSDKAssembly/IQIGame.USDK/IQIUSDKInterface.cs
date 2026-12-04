using System.Collections.Generic;

namespace IQIGame.USDK;

public interface IQIUSDKInterface
{
	void init();

	void login();

	void logout();

	void exit();

	void switchAccount();

	bool isSupportExitDialog();

	bool isSupportSwitchAccount();

	void pay(PaymentParameters orderInfo, RoleInfo roleInfo);

	void extraFunc(ExtraFuncType type, string jsonData);

	void setAgreeProtocol();

	void enterGame(RoleInfo roleInfo);

	void createNewRole(RoleInfo roleInfo);

	void roleLevelUp(RoleInfo roleInfo);

	void roleSelectServer(RoleInfo roleInfo);

	void roleExitGame(RoleInfo roleInfo);

	void roleReport(RoleInfo roleInfo);

	void logEvent(int type, string eventName, string eventData);

	void track(Dictionary<string, object> data);

	int getChannelId();

	string getChannelName();

	int getImgId();

	string getCpsId();

	string getChannelSDKVersion();

	string getUSDKVersion();

	string getCustomParams(string key);

	string getUniqueId();

	string getTraceID();
}
