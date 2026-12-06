using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoNotice : FuncGoto
{
	private int _page;

	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Notice);
	}

	public GotoNotice(string path)
	{
		int.TryParse(path, out _page);
	}

	public void GotoPage()
	{
		Action action = () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_Notice_SwitchPage>()?.Invoke(_page);
		};
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
		{
			UIOpenOption.Complete,
			action,
			new string[1] { Name_UI.UI_Notice }
		});
	}

	public void Dispose()
	{
		_page = 0;
	}
}
