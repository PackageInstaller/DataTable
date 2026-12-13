using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ShowCampEventMarkActive)]
public class GuideActionShowCampEventMarkActive : GuideAction
{
	protected override void OnHandle()
	{
		int param = GetParam<int>(0);
		bool param2 = GetParam<bool>(1);
		if (CampMapTask.Instance == null)
		{
			Debug.LogError("ClickCampActor 营地没有初始化");
			return;
		}
		CampCharacter campCharacter = CampMapTask.Instance.FindCharacter(param);
		if (campCharacter == null)
		{
			Debug.LogError("ClickCampActor 营地中没有该角色 " + param);
		}
		else
		{
			campCharacter.Hud.SetActiveSafely(param2);
		}
	}
}
