using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_XianJianChapter)]
public class GuideActionXianJianChapterShow : GuideAction
{
	protected override List<int> CreateEnableInputList()
	{
		return new List<int> { 0 };
	}

	protected override void OnHandle()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(XianJianMapUITask).Name) is XianJianMapUITask xianJianMapUITask)
		{
			xianJianMapUITask.SetMapUIActive(XianJianMapUITask.XianJianUIActiveType.ShowPeotry, _1: false);
		}
		Singleton<EventManager>.Instance._0024VNb(EventID.EnterScenario_Show, _1: false);
		XianJianPeotryUITask.StartUITask(GetParam<string>(0), End);
	}

	protected override void OnEnd()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(XianJianMapUITask).Name) is XianJianMapUITask xianJianMapUITask)
		{
			xianJianMapUITask.SetMapUIActive(XianJianMapUITask.XianJianUIActiveType.ShowPeotry, _1: true);
		}
		base.OnEnd();
	}

	protected override void OnAbort()
	{
		TaskManager.Instance.StopTaskWithTaskName(typeof(XianJianMapUITask).Name);
	}
}
