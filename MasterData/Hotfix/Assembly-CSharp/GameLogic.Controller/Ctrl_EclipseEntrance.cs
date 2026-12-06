using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.Controller;

public class Ctrl_EclipseEntrance : ControlBase
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon__Result>(CallBack_DungeonResult);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon__Result>(CallBack_DungeonResult);
	}

	public override void ResetModel()
	{
	}

	protected override void BindModel()
	{
	}

	protected override void DisposeModel()
	{
	}

	public void RequestPrepareBattle()
	{
		int currentDungeonId = EclipseRuntime.GetCurrentDungeonId();
		if (currentDungeonId > 0)
		{
			EclipseRuntime.RequestPrepareBattle(currentDungeonId, EnumDungeonType.Main);
		}
	}

	private void CallBack_DungeonResult(bool win, int dungeonId, int beHit, int rank)
	{
		EclipseRuntime.HandleDungeonResult(dungeonId, win);
	}
}
