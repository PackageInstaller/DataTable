using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ShowDianCangUnlockTask)]
public class GuideActionShowDianCangUnlockTask : GuideAction
{
	protected override List<int> CreateEnableInputList()
	{
		return new List<int> { 0 };
	}

	protected override void OnHandle()
	{
		ULRCollectUtils.ShowUnLockTask(End);
	}
}
