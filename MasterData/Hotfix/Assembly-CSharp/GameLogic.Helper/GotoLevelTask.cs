using Framework.Helper;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoLevelTask : FuncGoto
{
	public bool CheckOpen()
	{
		return MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().IsActivitySubTypeOpen(EnumActivitySubType.Level);
	}

	public void GotoPage()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
		{
			UIOpenOption.Complete,
			null,
			new string[1] { Name_UI.UI_LevelTask }
		});
	}

	public void Dispose()
	{
	}
}
