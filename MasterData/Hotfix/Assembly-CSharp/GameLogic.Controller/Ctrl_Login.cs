using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using UnityEngine;

namespace GameLogic.Controller;

public class Ctrl_Login : UIController<LoginModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void RP_GoogleChannel()
	{
		Singleton<SignalManager>.Get().Find<Signal_Login__beginSdkLogin>()?.Invoke(GLMisc.NAME_CHANNEL_GOOGLE);
	}

	public void RP_FacebookChannel()
	{
		Singleton<SignalManager>.Get().Find<Signal_Login__beginSdkLogin>()?.Invoke(GLMisc.NAME_CHANNEL_FACEBOOK);
	}

	public void RP_QuickGame()
	{
		Singleton<SignalManager>.Get().Find<Signal_Login__beginSdkLogin>()?.Invoke(GLMisc.NAME_CHANNEL_GUEST);
	}

	public void RP_SdkLogin()
	{
		if (!string.IsNullOrEmpty(SDKBridge.Login_CHANNEL))
		{
			Singleton<SignalManager>.Get().Find<Signal_Login__beginSdkLogin>()?.Invoke(SDKBridge.Login_CHANNEL);
		}
	}

	public void RP_EnterGame()
	{
		Singleton<SignalManager>.Get().Find<Signal_Login__EnterGame>()?.Invoke();
	}

	public void RP_ShowNotice()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Notice });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Notice_EnableToggle>()?.Invoke(enabled: false);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Notice_ShowSystemNotice>()?.Invoke();
	}

	public void RP_Show12Plus()
	{
		TextAsset textAsset = Singleton<AssetsManager>.Get().Load<TextAsset>("Profiles/AgeAppropriate");
		if (textAsset != null)
		{
			CommonUI.ShowCommonLongText(textAsset.text, Localization.Get("Code_System_Tips__Title03"), null);
		}
	}

	public void RP_ShowProto()
	{
		TextAsset textAsset = Singleton<AssetsManager>.Get().Load<TextAsset>("Profiles/Protocol");
		if (textAsset != null)
		{
			CommonUI.ShowCommonLongText(textAsset.text, Localization.Get("Code_System_Tips__Title04"), null);
		}
	}

	public void RP_LoginOut()
	{
		CommonUI.ShowCommonTips(Localization.Get("Code_System_Tips__Content07"), Localization.Get("Code_System_Tips__Title02"), () =>
		{
			if (MonoSingleton<VGMain>.Valid())
			{
				GLMisc.LoginInfo_clear();
				TitleMainMgr.SdkRelogin = true;
				MonoSingleton<VGMain>.Get().Restart();
			}
		});
	}

	public void RP_Quit()
	{
		CommonUI.ShowCommonTips(Localization.Get("Code_System_Tips__Content14"), Localization.Get("Code_System_Tips__Title02"), () =>
		{
			if (MonoSingleton<VGMain>.Valid())
			{
				MonoSingleton<VGMain>.Get().gameObject.SafeAddComponent<ChannelSDKBridge>().Quit();
			}
		});
	}

	public void RP_Setting()
	{
	}

	public void RP_CleanUp()
	{
		CommonUI.ShowCommonTips(Localization.Get("UI_ChooseServer_clearCacheTips"), Localization.Get("Code_System_Tips__Title02"), () =>
		{
			Singleton<PlayerDataCacheManager>.Get().ClearCache();
			Singleton<AssetsManager>.Get().ClearCache();
			GLMisc.QuitGame();
		});
	}
}
