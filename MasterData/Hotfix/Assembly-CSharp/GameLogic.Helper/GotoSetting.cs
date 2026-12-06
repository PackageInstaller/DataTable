using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoSetting : FuncGoto
{
	private int _page;

	public bool CheckOpen()
	{
		return true;
	}

	public GotoSetting(string path)
	{
		int.TryParse(path, out _page);
		if (_page < 1)
		{
			_page = 1;
		}
	}

	public void GotoPage()
	{
		Action action = () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_Set_SwitchPage>()?.Invoke(_page);
		};
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
		{
			UIOpenOption.Complete,
			action,
			new string[1] { Name_UI.UIPop_Set }
		});
	}

	public void Dispose()
	{
		_page = 0;
	}
}
