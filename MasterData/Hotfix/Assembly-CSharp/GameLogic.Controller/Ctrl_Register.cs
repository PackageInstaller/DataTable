using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Controller;

public class Ctrl_Register : UIController<RegisterModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Register_SetName>(CallBack_SetName);
		Singleton<SignalManager>.Get().Subscribe<Signal_Register_CancelName>(CallBack_CancelName);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Register_SetName>(CallBack_SetName);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Register_CancelName>(CallBack_CancelName);
	}

	public void RP_RequestGender()
	{
		Singleton<SignalManager>.Get().Find<Signal_Register_RefreshGender>()?.Invoke(Model.Gender);
	}

	public void RP_SetGender(int gender)
	{
		Model.Gender = gender;
		Singleton<SignalManager>.Get().Find<Signal_Register_RefreshGender>()?.Invoke(Model.Gender);
	}

	public void RP_OpenSetName()
	{
		SSReport.choose_sex(Model.Gender);
		Model.ResetName();
		if (MonoSingleton<UIMgr>.Valid())
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_CreatePlayer });
			Singleton<SignalManager>.Get().Find<Signal_Register_RefreshName>()?.Invoke(Model.Name);
		}
	}

	public void RP_RegisterEnd()
	{
		Singleton<RegisterManager>.Get().FinishRegister();
	}

	private void CallBack_SetName(string name)
	{
		Model.Name = name;
		if (!GLMisc.TextCheck(name, GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_NAME_LENGTH_MAX), GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_NAME_LENGTH_MIN)))
		{
			return;
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UIPop_CreatePlayer });
		Singleton<SignalManager>.Get().Find<Signal_Register_SendName>()?.Invoke();
		Singleton<RegisterManager>.Get().ConfirmRegister(Model.Name, Model.Gender, () =>
		{
			if (MonoSingleton<UIMgr>.Valid())
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UIPop_CreatePlayer });
			}
		}, () =>
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_CreatePlayer });
			Singleton<SignalManager>.Get().Find<Signal_Register_RefreshName>()?.Invoke(Model.Name);
		});
	}

	private void CallBack_CancelName()
	{
	}
}
