using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoMainline : FuncGoto
{
	private int _chapter;

	private int _degree;

	private int _dungeonId;

	public bool CheckOpen()
	{
		if (_degree != 0)
		{
			return false;
		}
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.DramaDungeon);
	}

	public GotoMainline(string path)
	{
		string[] array = path.Split(';');
		if (array.Length != 0)
		{
			int.TryParse(array[0], out _chapter);
		}
		if (array.Length > 1)
		{
			int.TryParse(array[1], out _degree);
		}
		if (array.Length > 2)
		{
			int.TryParse(array[2], out _dungeonId);
		}
	}

	public void GotoPage()
	{
		if (_degree != 0)
		{
			return;
		}
		ChapterModel model = Singleton<DataModelManager>.Get().GetModel<ChapterModel>();
		model.GotoCurrent(_chapter, _degree);
		bool flag = GLMisc.CheckChapterLock(model.Current.Chapter);
		if ((_chapter == 0) | flag)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
			{
				UIOpenOption.NoAnim,
				null,
				new string[1] { Name_UI.UI_ChapterChoose }
			});
			Singleton<SignalManager>.Get().Find<Signal_Flush_Chapter_EnterChapter>()?.Invoke(model.Current);
			return;
		}
		if (_chapter == 999)
		{
			Singleton<DataModelManager>.Get().GetModel<ChapterModel>().Reset();
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_ChapterChoose });
			return;
		}
		DungeonEntranceModel model2 = Singleton<DataModelManager>.Get().GetModel<DungeonEntranceModel>();
		model2.RefreshChapterData(model.Current);
		if (_dungeonId != 0)
		{
			GameData_DungeonDrama data = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(_dungeonId);
			model2.SetCurrent(data);
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
		{
			UIOpenOption.NoAnim,
			null,
			new string[1] { Name_UI.UI_DungeonEntrance }
		});
	}

	public void Dispose()
	{
		_chapter = 0;
		_degree = 0;
	}
}
