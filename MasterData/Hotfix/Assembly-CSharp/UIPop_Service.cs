using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

public class UIPop_Service : UIBase
{
	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public void CB_AppWeb()
	{
		ChannelSDKBridge.OpenURL(GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_TW_SERVICE_URL));
	}

	public void CB_ServiceMail()
	{
		ChannelSDKBridge.OpenURL(GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_TW_SERVICE_MAIL));
	}

	public void CB_Discord()
	{
		ChannelSDKBridge.OpenURL(GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_TW_SERVICE_DISCORD));
	}
}
