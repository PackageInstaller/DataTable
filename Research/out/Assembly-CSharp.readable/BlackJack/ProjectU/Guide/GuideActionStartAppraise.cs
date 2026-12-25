using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_StartAppraise)]
public class GuideActionStartAppraise : GuideAction
{
	protected override List<int> CreateEnableInputList()
	{
		return new List<int> { 0 };
	}

	protected override void OnHandle()
	{
		End();
	}

	protected override void OnAbort()
	{
		TaskManager.Instance.PauseTaskWithTaskName(typeof(PlatformAppraiseUITask).Name);
	}
}
