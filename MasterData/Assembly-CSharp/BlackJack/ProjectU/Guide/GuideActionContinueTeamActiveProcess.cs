using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ContinueTeamActiveProcess)]
public class GuideActionContinueTeamActiveProcess : GuideAction
{
	protected override void OnHandle()
	{
		Debug.Log("StartGuide: ContinueTeamActiveProcess");
		Singleton<EventManager>.Instance._0024sNb(EventID.Battle_EndWaitAfterTeamActive, MainBattleState.ETurnBlockType.Guide);
		End();
	}
}
