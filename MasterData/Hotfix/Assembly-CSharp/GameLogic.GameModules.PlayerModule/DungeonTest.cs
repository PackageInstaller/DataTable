using System;
using Framework.Helper;
using GameLogic.WorldModule;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonTest : Dungeon
{
	public override void Init(int dungeonId)
	{
		base.Init(dungeonId);
		if (_nowDungeonContext != null)
		{
			_nowDungeonContext.Dispose();
		}
		_nowDungeonContext = new DungeonContext(_data, EnumDungeonType.Test);
	}

	public override void DungeonAgain(Action success, Action fail)
	{
		EnterDungeon(success, fail);
	}

	protected override void EnterProcess(Action success, Action fail)
	{
		base.EnterProcess(success, fail);
		MonoSingleton<WorldSceneMgr>.Get().LoadWorld(_data.worldId);
		success?.Invoke();
	}

	public override void EndDungeon(Action success, Action fail)
	{
		base.EndDungeon(null, null);
	}

	protected override bool CheckEnter()
	{
		if (_data == null)
		{
			return false;
		}
		return true;
	}
}
