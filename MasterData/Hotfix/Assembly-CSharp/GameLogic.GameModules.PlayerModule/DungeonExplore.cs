using System;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.UI;
using GameLogic.WorldModule;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonExplore : Dungeon
{
	public override void Init(int dungeonId)
	{
		base.Init(dungeonId);
		if (_nowDungeonContext != null)
		{
			_nowDungeonContext.Dispose();
		}
		_nowDungeonContext = new DungeonContext(_data, EnumDungeonType.Explore);
	}

	public override void DungeonAgain(Action success, Action fail)
	{
		EnterDungeon(success, fail);
	}

	protected override void EnterProcess(Action success, Action fail)
	{
		base.EnterProcess(success, fail);
		if (_data != null)
		{
			MonoSingleton<WorldSceneMgr>.Get().LoadWorld(_data.worldId);
			success?.Invoke();
			MonoSingleton<UIMgr>.Get().SetEnterBefore(BeforeWorldDungeon.Explore);
		}
		else
		{
			fail?.Invoke();
		}
	}

	public override void EndDungeon(Action success, Action fail)
	{
		base.EndDungeon(success, fail);
		_ = _nowDungeonContext.IsWin;
		_ = _nowDungeonContext.DungeonId;
		MonoSingleton<UIMgr>.Get().SetEnterBefore(BeforeWorldDungeon.Explore);
		success?.Invoke();
	}

	protected override bool CheckEnter()
	{
		if (_data == null)
		{
			return false;
		}
		GameData_DungeonGeneralActivity data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneralActivity>(_dungeonId);
		if (data == null)
		{
			return false;
		}
		bool result = true;
		if (data.preDungeon > 0 && !Singleton<DungeonDataManager>.Get().IsDungeonPassed(data.preDungeon))
		{
			result = false;
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			int preDungeon = data.preDungeon;
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.LevelPre,
				Singleton<DungeonDataManager>.Get().GetDungeonName(Convert.ToInt32(preDungeon))
			});
		}
		return result;
	}
}
