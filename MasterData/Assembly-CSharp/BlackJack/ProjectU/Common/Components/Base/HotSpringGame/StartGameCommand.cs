using System;

namespace BlackJack.ProjectU.Common.Components.Base.HotSpringGame;

[Serializable]
public class StartGameCommand : Command
{
	public override void _0024anE(GameInstance _1)
	{
		if (_1.GameState != GameState.NotStart)
		{
			DebugUtility._0024rdb("游戏状态异常 gameState: {0}", _1.GameState);
		}
		else
		{
			_1.GameState = GameState.Running;
			_1._0024lWc();
			_1._0024cWc(new GameStartEvent());
		}
	}
}
