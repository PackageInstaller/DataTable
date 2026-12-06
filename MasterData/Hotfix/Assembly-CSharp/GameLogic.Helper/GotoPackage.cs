using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoPackage : FuncGoto
{
	private int _page;

	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Package);
	}

	public GotoPackage(string path)
	{
		int.TryParse(path, out _page);
		_page--;
		if (_page < 0)
		{
			_page = 0;
		}
	}

	public void GotoPage()
	{
		int page = _page;
		Action action = () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_BackPack_SwitchPage>()?.Invoke(page);
		};
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
		{
			UIOpenOption.Complete,
			action,
			new string[1] { Name_UI.UI_BackPack }
		});
	}

	public void Dispose()
	{
		_page = 0;
	}
}
