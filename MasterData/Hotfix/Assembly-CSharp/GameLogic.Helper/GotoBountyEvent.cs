using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoBountyEvent : FuncGoto
{
	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.BountyEvent);
	}

	public GotoBountyEvent(string path)
	{
	}

	public void GotoPage()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_BountyEvent });
	}

	public void Dispose()
	{
	}
}
