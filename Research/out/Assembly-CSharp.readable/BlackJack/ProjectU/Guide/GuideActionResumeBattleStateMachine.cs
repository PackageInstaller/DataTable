using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ResumeBattleStateMachine)]
public class GuideActionResumeBattleStateMachine : GuideAction
{
	protected override void OnHandle()
	{
		if (Singleton<BattleManager>.HasInstance)
		{
			Singleton<BattleManager>.Instance.ResumeBattleStateMachine(BattleStateMachine.PauseType.Guide);
		}
		End();
	}
}
