using Framework.Helper;
using Framework.Signal;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Controller;

public class Ctrl_GM : UIController<GMModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI_OpenGMSubPage>(CallBack_OpenSubPage);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI_OpenGMSubPage>(CallBack_OpenSubPage);
	}

	public void RP_RequestData()
	{
		FlushData_RefreshMain();
	}

	public void RP_OpenGM()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_GM });
	}

	public void RP_CloseGM()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_GM });
	}

	private void FlushData_RefreshMain()
	{
	}

	private void CallBack_OpenSubPage(GMType type)
	{
	}
}
