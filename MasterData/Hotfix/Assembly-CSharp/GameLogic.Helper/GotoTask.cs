using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoTask : FuncGoto
{
	private TaskPageType _page;

	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Task);
	}

	public GotoTask(string path)
	{
		int.TryParse(path, out var result);
		_page = (TaskPageType)(result - 1);
	}

	public void GotoPage()
	{
		TaskPageType page = _page;
		Action action = () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_Task_GotoPage>()?.Invoke(page);
		};
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
		{
			UIOpenOption.Complete,
			action,
			new string[1] { Name_UI.UI_Task }
		});
	}

	public void Dispose()
	{
		_page = TaskPageType.TaskNewPlayer;
	}
}
