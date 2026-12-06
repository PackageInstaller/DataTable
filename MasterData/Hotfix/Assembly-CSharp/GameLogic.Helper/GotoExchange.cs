using Framework.Helper;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoExchange : FuncGoto
{
	public bool CheckOpen()
	{
		return true;
	}

	public void GotoPage()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_ExchangeStamina });
	}

	public void Dispose()
	{
	}
}
