using Framework.Helper;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.Helper;

public class GotoAbyss : FuncGoto
{
	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Abyss);
	}

	public void GotoPage()
	{
		Singleton<AbyssManager>.Get().EnterAbyss();
	}

	public void Dispose()
	{
	}
}
