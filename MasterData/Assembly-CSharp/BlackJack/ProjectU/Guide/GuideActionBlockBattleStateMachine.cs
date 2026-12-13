using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_BlockBattleStateMachine)]
public class GuideActionBlockBattleStateMachine : GuideAction
{
	protected override void OnHandle()
	{
		if (Singleton<BattleManager>.HasInstance)
		{
			Singleton<BattleManager>.Instance.PauseBattleStateMachine(BattleStateMachine.PauseType.Guide);
		}
		End();
	}
}
