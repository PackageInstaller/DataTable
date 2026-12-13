using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_BlockTeamActiveProcess)]
public class GuideActionBlockTeamActiveProcess : GuideAction
{
	protected override void OnHandle()
	{
		Debug.Log("StartGuide: BlockTeamActiveProcess");
		Singleton<EventManager>.Instance._0024sNb(EventID.Battle_StartWaitAfterTeamActive, MainBattleState.ETurnBlockType.Guide);
		End();
	}
}
