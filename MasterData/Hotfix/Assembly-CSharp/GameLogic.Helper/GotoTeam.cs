using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoTeam : FuncGoto
{
	private int _dungeonId;

	private EnumDungeonType _dungeonType;

	private int _stay;

	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Team);
	}

	public GotoTeam(string path)
	{
		string[] array = path.Split(';');
		if (array.Length != 0)
		{
			int.TryParse(array[0], out _dungeonId);
		}
		if (array.Length > 1)
		{
			int.TryParse(array[1], out var result);
			_dungeonType = (EnumDungeonType)result;
		}
		if (array.Length > 2)
		{
			int.TryParse(array[2], out _stay);
		}
	}

	public void GotoPage()
	{
		int dungeonId = _dungeonId;
		EnumDungeonType dungeonType = _dungeonType;
		TeamModel model = Singleton<DataModelManager>.Get().GetModel<TeamModel>();
		if (dungeonId == 0)
		{
			model.InitData(0, EnumDungeonType.Main);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Team });
			return;
		}
		model.InitData(dungeonId, dungeonType);
		if (_stay == 1)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Team });
			return;
		}
		Action action = () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_UI__AdjustTeam>()?.Invoke(direct: true);
		};
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
		{
			UIOpenOption.Complete,
			action,
			new string[1] { Name_UI.UI_Team }
		});
	}

	public void Dispose()
	{
		_dungeonId = 0;
		_dungeonType = EnumDungeonType.Main;
	}
}
