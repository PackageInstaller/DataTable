using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Controller;

public class Ctrl_FlashScreen : UIController<FlashScreenModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_FlashScreen_NeedDownload>(CallBack_CheckNeedDownload);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_FlashScreen_NeedDownload>(CallBack_CheckNeedDownload);
	}

	public void RP_StartBoot()
	{
		MonoSingleton<VGMain>.Get().LoadBootMgr();
	}

	public void RP_Continue()
	{
		if (Model.NeedDownload)
		{
			MonoSingleton<UITransitionMgr>.Get().ShowFadeOut(0.6f, () =>
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Download });
				MonoSingleton<UITransitionMgr>.Get().ShowFadeIn(0.6f, () =>
				{
					string title = Localization.Get("Code_System_Tips__Title01");
					string empty = string.Empty;
					string arg = (Model.Size / 1048576f).ToString("f2");
					if (!Model.CanFixed)
					{
						empty = Localization.Get("Code_System_Tips__Content02");
						CommonUI.ShowConfirmTips(empty, title, Model.Confirm);
					}
					else if (Model.Size == 0f)
					{
						empty = Localization.Get("Code_System_Tips__Content03");
						CommonUI.ShowConfirmTips(empty, title, Model.Confirm);
					}
					else
					{
						empty = ((!MonoSingleton<VGMain>.Get().IsWifi) ? string.Format(Localization.Get("Code_System_Tips__Content13"), arg) : string.Format(Localization.Get("Code_System_Tips__Content12"), arg));
						CommonUI.ShowCommonTips(empty, title, Model.Confirm, Model.Cancel, clickSpace: false);
					}
				});
			});
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_FlashScreen });
	}

	private void CallBack_CheckNeedDownload(bool need, bool fix, float size, Action confirm, Action cancel)
	{
		Model.NeedDownload = need;
		Model.CanFixed = fix;
		Model.Size = size;
		Model.Confirm = confirm;
		Model.Cancel = cancel;
		Singleton<SignalManager>.Get().Find<Signal_Flush_FlashScreen_CheckComplete>()?.Invoke();
	}
}
