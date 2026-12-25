using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using UnityEngine;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ClickJinaghuPoint)]
public class GuideActionClickJianghuPoint : GuideActionClickBase
{
	protected override void RegisterListener()
	{
		Singleton<EventManager>.Instance._0024wob(EventID.GuideCenterBtnClicked, OnBtnClicked);
	}

	protected override void UnRegisterListener()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.GuideCenterBtnClicked, OnBtnClicked);
	}

	private void OnBtnClicked()
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.GuideTouchMaskHide);
		End();
	}

	protected override void OnTickAction(float p1)
	{
		int param = GetParam<int>(0);
		JianghuPracticeStoryUITask jianghuPracticeStoryUITask = UIManager.Instance.FindUITaskWithName(typeof(JianghuPracticeStoryUITask).Name) as JianghuPracticeStoryUITask;
		if (jianghuPracticeStoryUITask == null || jianghuPracticeStoryUITask.State != Task.TaskState.Running || jianghuPracticeStoryUITask.GetPathPoint(param) == null)
		{
			jianghuPracticeStoryUITask = UIManager.Instance.FindUITaskWithName(typeof(JianghuPracticeStoryExUITask).Name) as JianghuPracticeStoryUITask;
			if (jianghuPracticeStoryUITask == null)
			{
				return;
			}
		}
		if (jianghuPracticeStoryUITask.State == Task.TaskState.Running)
		{
			RectTransform pathPoint = jianghuPracticeStoryUITask.GetPathPoint(param);
			if (!(pathPoint == null))
			{
				CheckAndHandleButtonEx(pathPoint);
				HandleCommonParamsFrom(1);
				Singleton<EventManager>.Instance._0024BOb(EventID.GuideTouchMaskShowByRect, pathPoint);
			}
		}
	}
}
