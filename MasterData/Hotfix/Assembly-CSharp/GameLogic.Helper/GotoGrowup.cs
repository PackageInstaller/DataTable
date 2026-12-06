using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoGrowup : FuncGoto
{
	private int _page;

	public bool CheckOpen()
	{
		int num = _page - 1;
		bool flag = HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Growup);
		switch (num)
		{
		case 1:
			flag &= HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.GrowUP_Train);
			break;
		case 2:
			flag &= HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.GrowUp_Core);
			break;
		case 3:
			flag &= HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.GrowUP_Suit);
			break;
		}
		return flag;
	}

	public GotoGrowup(string path)
	{
		int.TryParse(path, out _page);
	}

	public void GotoPage()
	{
		int page = _page;
		Action action = () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_SwitchPage>()?.Invoke(page);
		};
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
		{
			UIOpenOption.NoAnim,
			action,
			new string[1] { Name_UI.UI_GrowUp }
		});
	}

	public void Dispose()
	{
		_page = 0;
	}
}
