using Framework.Helper;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoMessage : FuncGoto
{
	public bool CheckOpen()
	{
		return true;
	}

	public void GotoPage()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Message });
	}

	public void Dispose()
	{
	}
}
