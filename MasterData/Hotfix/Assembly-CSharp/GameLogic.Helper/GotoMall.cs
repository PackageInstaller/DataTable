using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoMall : FuncGoto
{
	private int _type;

	private int _page;

	public GotoMall(string path)
	{
		string[] array = path.Split(";");
		if (array.Length != 0)
		{
			int.TryParse(array[0], out _type);
		}
		if (array.Length > 1)
		{
			int.TryParse(array[1], out _page);
		}
	}

	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Mall);
	}

	public void GotoPage()
	{
		Action action = ((_type > 0) ? ((Action)(() =>
		{
			Singleton<SignalManager>.Get().Find<Signal_Mall__SwitchPage>()?.Invoke(_type, _page);
		})) : null);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
		{
			UIOpenOption.Complete,
			action,
			new string[1] { Name_UI.UI_Mall }
		});
	}

	public void Dispose()
	{
	}
}
