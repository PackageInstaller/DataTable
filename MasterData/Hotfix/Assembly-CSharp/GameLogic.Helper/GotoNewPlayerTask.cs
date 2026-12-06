using Framework.Helper;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoNewPlayerTask : FuncGoto
{
	public bool CheckOpen()
	{
		return MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Task>().IsNewPlayerOpen();
	}

	public void GotoPage()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
		{
			UIOpenOption.Complete,
			null,
			new string[1] { Name_UI.UI_Task }
		});
	}

	public void Dispose()
	{
	}
}
