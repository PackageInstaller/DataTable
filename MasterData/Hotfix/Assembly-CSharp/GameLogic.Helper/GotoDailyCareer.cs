using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoDailyCareer : FuncGoto
{
	private int _page;

	private int _index;

	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.CareerDungeon);
	}

	public GotoDailyCareer(string path)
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
		if (page > 0)
		{
			if (MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_DailyDungeon>().CheckCareerDungeonOpen(page))
			{
				DailyDungeonModel model = Singleton<DataModelManager>.Get().GetModel<DailyDungeonModel>();
				model.SetDataGroupType(4);
				model.SetDungeonCareer(page);
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DailyDungeonEntrance });
				if (_index > 0)
				{
					Singleton<SignalManager>.Get().Find<Signal_DailyDungeon_SelectDungeon>()?.Invoke(_index);
				}
			}
		}
		else
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CareerDungeon });
		}
	}

	public void Dispose()
	{
		_page = 0;
	}
}
