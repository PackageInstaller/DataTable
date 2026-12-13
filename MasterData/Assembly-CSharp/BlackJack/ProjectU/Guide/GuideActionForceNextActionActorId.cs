using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ForceNextActionActorId)]
public class GuideActionForceNextActionActorId : GuideAction
{
	protected override void OnHandle()
	{
		int param = GetParam<int>(0);
		Debug.Log("StartGuide: ForceNextActionActorId " + param);
		BattleStaticVar.forceNextActionActorId = param;
		End();
	}
}
