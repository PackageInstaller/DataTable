using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoPlay : FuncGoto
{
	private EnumDungeonPlay _play;

	private int _param;

	public bool CheckOpen()
	{
		bool flag = HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Play);
		if (_play == EnumDungeonPlay.SuitBoss)
		{
			flag &= HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Explore);
		}
		else if (_play == EnumDungeonPlay.Avg)
		{
			flag &= HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Avg);
		}
		else if (_play == EnumDungeonPlay.Tower)
		{
			flag &= HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Infinite);
		}
		else if (_play == EnumDungeonPlay.Rogue)
		{
			flag &= HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Rogue);
		}
		return flag;
	}

	public GotoPlay(string path)
	{
		string[] array = path.Split(';');
		if (array.Length != 0)
		{
			int.TryParse(array[0], out var result);
			_play = (EnumDungeonPlay)result;
		}
		if (array.Length > 1)
		{
			int.TryParse(array[1], out _param);
		}
	}

	public void GotoPage()
	{
		EnumDungeonPlay play = _play;
		int param = _param;
		switch (play)
		{
		case EnumDungeonPlay.SuitBoss:
			if (param > 0)
			{
				Action action = () =>
				{
					Singleton<SignalManager>.Get().Find<Signal_DialyBoss_EnterType>()?.Invoke(param + 5);
				};
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
				{
					UIOpenOption.Complete,
					action,
					new string[1] { Name_UI.UI_DailyBoss }
				});
			}
			else
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DailyBoss });
			}
			return;
		case EnumDungeonPlay.Tower:
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Tower });
			return;
		case EnumDungeonPlay.Rogue:
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Rogue });
			return;
		case EnumDungeonPlay.Avg:
			return;
		}
		if (MonoSingleton<UIMgr>.Valid())
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_BackHome>(Array.Empty<object>());
			UI_Main uI = MonoSingleton<UIMgr>.Get().GetUI<UI_Main>(Name_UI.UI_Main);
			if (uI != null && uI.CurrentPage != 1)
			{
				uI.CB_GotoStreetPage();
			}
		}
	}

	public void Dispose()
	{
		_play = EnumDungeonPlay.None;
		_param = 0;
	}
}
