using Framework.Helper;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoMenu : FuncGoto
{
	public bool CheckOpen()
	{
		return true;
	}

	public void GotoPage()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
		{
			UIOpenOption.Complete,
			null,
			new string[1] { Name_UI.UIPop_Menu_CN }
		});
	}

	public void Dispose()
	{
	}
}
