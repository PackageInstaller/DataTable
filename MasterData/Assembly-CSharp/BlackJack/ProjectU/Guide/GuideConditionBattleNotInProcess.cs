using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_BattleNotInProcess)]
public class GuideConditionBattleNotInProcess : GuideCondition
{
	protected override bool OnCheck()
	{
		if (Singleton<BattleManager>.HasInstance)
		{
			return !Singleton<BattleManager>.Instance.IsStateMachineRunning;
		}
		return true;
	}
}
