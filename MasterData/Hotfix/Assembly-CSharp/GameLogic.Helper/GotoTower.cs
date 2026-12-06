using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoTower : FuncGoto
{
	private int _type;

	public GotoTower(string path)
	{
		int.TryParse(path.Split(";")[0], out _type);
	}

	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Infinite);
	}

	public void GotoPage()
	{
		Action action = () =>
		{
			if (_type > 0)
			{
				Singleton<SignalManager>.Get().Find<Signal_Tower_Open_Train>()?.Invoke(_type);
			}
		};
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
		{
			UIOpenOption.NoAnim,
			action,
			new string[1] { Name_UI.UI_Tower }
		});
	}

	public void Dispose()
	{
	}
}
