using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoShop : FuncGoto
{
	private int _type = 1;

	private int _page = 1;

	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Shop);
	}

	public GotoShop(string path)
	{
		string[] array = path.Split(';');
		if (array.Length != 0)
		{
			int.TryParse(array[0], out _type);
		}
		if (array.Length > 1)
		{
			int.TryParse(array[1], out _page);
		}
	}

	public void GotoPage()
	{
		Action action = () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_Shop__SwitchPage>()?.Invoke(_type, _page);
		};
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
		{
			UIOpenOption.Complete,
			action,
			new string[1] { Name_UI.UI_Shop }
		});
	}

	public void Dispose()
	{
		_page = 1;
	}
}
