using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_StartUITask)]
public class GuideActionStartUITask : GuideAction
{
	protected override void OnHandle()
	{
		string param = GetParam<string>(0);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, param);
		UIManager.Instance.StartUITask(uIIntentReturnable, true);
		End();
	}
}
