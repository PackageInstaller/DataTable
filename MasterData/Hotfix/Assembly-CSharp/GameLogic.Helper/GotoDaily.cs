using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoDaily : FuncGoto
{
	private int _page;

	private int _index;

	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.DailyDungeon);
	}

	public GotoDaily(string path)
	{
		string[] array = path.Split(';');
		if (array.Length != 0)
		{
			int.TryParse(array[0], out _page);
		}
		if (array.Length > 1)
		{
			int.TryParse(array[1], out _index);
		}
	}

	public void GotoPage()
	{
		int page = _page;
		if (page == 4)
		{
			page = 5;
		}
		if (page > 0)
		{
			if (MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_DailyDungeon, ignoreInvisible: true))
			{
				Singleton<SignalManager>.Get().Find<Signal_DailyDungeon_EnterActivity>()?.Invoke(page);
				if (_index > 0)
				{
					Singleton<SignalManager>.Get().Find<Signal_DailyDungeon_SelectDungeon>()?.Invoke(_index);
				}
				return;
			}
			Action action = () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_DailyDungeon_EnterActivity>()?.Invoke(page);
				if (MonoSingleton<UIMgr>.Get().GetUI<UI_DailyDungeonEntrance>(Name_UI.UI_DailyDungeonEntrance) != null)
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUIAndSkipAnim>(new object[1] { Name_UI.UI_DailyDungeon });
				}
				if (_index > 0)
				{
					Singleton<SignalManager>.Get().Find<Signal_DailyDungeon_SelectDungeon>()?.Invoke(_index);
				}
			};
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
			{
				UIOpenOption.NoAnim,
				action,
				new string[1] { Name_UI.UI_DailyDungeon }
			});
		}
		else
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DailyDungeon });
		}
	}

	public void Dispose()
	{
		_page = 0;
	}
}
