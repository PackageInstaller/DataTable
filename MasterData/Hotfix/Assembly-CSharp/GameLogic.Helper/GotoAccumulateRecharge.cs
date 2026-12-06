using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoAccumulateRecharge : FuncGoto
{
	private string itemCsvId;

	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Mall);
	}

	public GotoAccumulateRecharge(string path)
	{
		itemCsvId = path;
	}

	public void GotoPage()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_AddUpRecharge });
	}

	public void Dispose()
	{
	}
}
