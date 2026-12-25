using System;

namespace BlackJack.ProjectU.Common.Components.Base.HotSpringGame;

[Serializable]
public class StartGameCommand : Command
{
	public override void _0024RoE(GameInstance p1)
	{
		if (p1.GameState != GameState.NotStart)
		{
			DebugUtility._0024WDb("游戏状态异常 gameState: {0}", p1.GameState);
		}
		else
		{
			p1.GameState = GameState.Running;
			p1._0024gXc();
			p1._0024xxc(new GameStartEvent());
		}
	}
}
