using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoRotationActivity : FuncGoto
{
	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.ActivityEntrance);
	}

	public GotoRotationActivity(string path)
	{
	}

	public void GotoPage()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_RotateActivity });
	}

	public void Dispose()
	{
	}
}
