using System;

namespace BlackJack.ProjectU.Common.Components.Base.HotSpringGame;

[Serializable]
public class StartGameCommand : Command
{
	public override void _0024JFE(GameInstance _1)
	{
		if (_1.GameState != GameState.NotStart)
		{
			DebugUtility._0024Pdb("游戏状态异常 gameState: {0}", _1.GameState);
		}
		else
		{
			_1.GameState = GameState.Running;
			_1._0024psc();
			_1._0024gsc(new GameStartEvent());
		}
	}
}
