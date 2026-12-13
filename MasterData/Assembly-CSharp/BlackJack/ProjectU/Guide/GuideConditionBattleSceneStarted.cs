using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.Guide;

[GuideConditionAttibute(UserGuideTriggerConditionType.UserGuideTriggerConditionType_BattleSceneStarted)]
public class GuideConditionBattleSceneStarted : GuideCondition
{
	protected override bool OnCheck()
	{
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null)
		{
			return Singleton<BattleManager>.Instance.mainBattle._0024gdd().ID == GetParam<int>(0);
		}
		return false;
	}
}
