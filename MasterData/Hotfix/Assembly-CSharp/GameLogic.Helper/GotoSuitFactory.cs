using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoSuitFactory : FuncGoto
{
	private int _type;

	private int _index;

	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Explore);
	}

	public GotoSuitFactory(string path)
	{
		string[] array = path.Split(";");
		if (array.Length != 0)
		{
			int.TryParse(array[0], out _type);
		}
		_type--;
		if (array.Length > 1)
		{
			int.TryParse(array[1], out _index);
		}
		_index--;
	}

	public void GotoPage()
	{
		if (_type == -1)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DailyBoss });
			return;
		}
		if (MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_DailyBoss, ignoreInvisible: true))
		{
			Singleton<SignalManager>.Get().Find<Signal_DialyBoss_EnterType>()?.Invoke(_type + 6);
			if (_index >= 0)
			{
				Singleton<SignalManager>.Get().Find<Signal_DialyBoss_Enter>()?.Invoke(_type + 6, _index);
			}
			return;
		}
		Action action = () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_DialyBoss_EnterType>()?.Invoke(_type + 6);
			if (_index >= 0)
			{
				Singleton<SignalManager>.Get().Find<Signal_DialyBoss_Enter>()?.Invoke(_type + 6, _index);
			}
		};
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
		{
			UIOpenOption.NoAnim,
			action,
			new string[1] { Name_UI.UI_DailyBoss }
		});
	}

	public void Dispose()
	{
		_type = 0;
	}
}
