using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ChapterShow)]
public class GuideActionChapterShow : GuideAction
{
	protected override List<int> CreateEnableInputList()
	{
		return new List<int> { 0 };
	}

	protected override void OnHandle()
	{
		WorldMapUITask.Instance?.SetMapUIActive(WorldMapUITask.MapUIActiveType.EnterScenario, _1: false);
		Singleton<EventManager>.Instance._0024VNb(EventID.EnterScenario_Show, _1: false);
		WorldMapEnterScenarioUITask.StartTask(GetParam<int>(0), End);
	}

	protected override void OnEnd()
	{
		WorldMapUITask.Instance?.SetMapUIActive(WorldMapUITask.MapUIActiveType.EnterScenario, _1: true);
		base.OnEnd();
	}

	protected override void OnAbort()
	{
		TaskManager.Instance.PauseTaskWithTaskName(typeof(WorldMapEnterScenarioUITask).Name);
	}
}
