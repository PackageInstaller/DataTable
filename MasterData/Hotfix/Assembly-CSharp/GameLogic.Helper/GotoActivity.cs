using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoActivity : FuncGoto
{
	private int _subType;

	private int _page;

	public bool CheckOpen()
	{
		bool flag = HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.ActivityEntrance);
		if (_subType == 4)
		{
			flag &= HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.LevelTask);
		}
		else if (_subType == 5)
		{
			flag &= HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Task);
		}
		else if (_subType == 6)
		{
			flag &= HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.SevenDaySign);
		}
		else if (_subType == 2)
		{
			flag &= HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Infinite);
		}
		else if (_subType == 3)
		{
			flag &= HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Rogue);
		}
		return flag;
	}

	public GotoActivity(string path)
	{
		string[] array = path.Split(';');
		if (array.Length != 0)
		{
			int.TryParse(array[0], out _subType);
		}
		if (array.Length > 1)
		{
			int.TryParse(array[1], out _page);
		}
	}

	public void GotoPage()
	{
		if (_subType == 4)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_LevelTask });
		}
		else if (_subType == 5)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Task });
		}
		else if (_subType == 6)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SignSevenDay });
		}
		else if (_subType == 2)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_ActivityTaskTower });
		}
		else if (_subType == 3)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_ActivityTaskRogue });
		}
		else if (_subType == 8)
		{
			HelperGotoUI.Go("8;4");
		}
		else if (_subType == 13)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_ActivitySign + _page });
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivitySignIn_ShowPanel>()?.Invoke(_page);
		}
	}

	public void Dispose()
	{
		_subType = 0;
		_page = 0;
	}
}
