using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_SendEnd)]
public class GuideActionSendEnd : GuideAction
{
	protected override void OnHandle()
	{
		Debug.Log("StartGuide: SendEnd");
		Singleton<EventManager>.Instance._0024sNb(EventID.GuideSendEnd, m_groupId);
		End();
	}
}
