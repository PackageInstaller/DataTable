using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ChangeWinCondAndDescProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		Singleton<EventManager>.Instance._0024vNb(EventID.BattleWinConditionChange);
		End();
	}
}
