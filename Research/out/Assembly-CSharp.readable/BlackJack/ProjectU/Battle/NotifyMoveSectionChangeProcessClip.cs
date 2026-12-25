using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class NotifyMoveSectionChangeProcessClip : ProcessClip
{
	public bool isBegin;

	public int actorId;

	protected override void OnStartClip()
	{
		if (BattleStaticVar.isInMainBattleState)
		{
			Singleton<EventManager>.Instance._0024BOb(isBegin ? EventID.CombatFlow_OnMoveSectionBegin : EventID.CombatFlow_OnMoveSectionEnd, actorId);
		}
		End();
	}
}
