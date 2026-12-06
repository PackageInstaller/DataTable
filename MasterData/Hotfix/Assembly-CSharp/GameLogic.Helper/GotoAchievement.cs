using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoAchievement : FuncGoto
{
	private AchieveType _page;

	private int _index;

	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Achievement);
	}

	public GotoAchievement(string path)
	{
		string[] array = path.Split(";");
		if (array.Length != 0)
		{
			int.TryParse(array[0], out var result);
			_page = (AchieveType)(result - 1);
		}
		if (array.Length > 1)
		{
			int.TryParse(array[1], out _index);
		}
	}

	public void GotoPage()
	{
		AchieveType page = _page;
		if (page >= AchieveType.GrowUp)
		{
			Action action = () =>
			{
				Singleton<AchieveManager>.Get().OpenAchieveListPanel(page);
				if (_index > 0)
				{
					Singleton<SignalManager>.Get().Find<Signal_AchieveList_SwitchPage>()?.Invoke(_index);
				}
			};
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
			{
				UIOpenOption.NoAnim,
				action,
				new string[1] { Name_UI.UI_Achieve }
			});
		}
		else
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Achieve });
		}
	}

	public void Dispose()
	{
	}
}
