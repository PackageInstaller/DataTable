using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoPassport : FuncGoto
{
	private int _page;

	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Passport);
	}

	public GotoPassport(string path)
	{
		string[] array = path.Split(";");
		if (array.Length != 0)
		{
			int.TryParse(array[0], out _page);
		}
	}

	public void GotoPage()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Passport });
		if (_page > 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Passport_JumpToPage>()?.Invoke(_page);
		}
	}

	public void Dispose()
	{
	}
}
