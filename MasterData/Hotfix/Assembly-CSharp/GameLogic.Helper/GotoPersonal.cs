using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoPersonal : FuncGoto
{
	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.PlayerInfo);
	}

	public void GotoPage()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
		{
			UIOpenOption.Complete,
			null,
			new string[1] { Name_UI.UI_PlayerInfo }
		});
	}

	public void Dispose()
	{
	}
}
