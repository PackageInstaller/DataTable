using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoCircuitActivity : FuncGoto
{
	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.ActivityEntrance);
	}

	public GotoCircuitActivity(string path)
	{
	}

	public void GotoPage()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CircuitActivity });
	}

	public void Dispose()
	{
	}
}
