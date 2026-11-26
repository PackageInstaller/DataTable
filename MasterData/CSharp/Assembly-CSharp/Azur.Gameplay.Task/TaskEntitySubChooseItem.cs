using System.Collections.Generic;

namespace Azur.Gameplay.Task;

public class TaskEntitySubChooseItem : TaskEntitySubItemBase
{
	public override TaskInfoData GetProgress()
	{
		TaskInfoData progress = base.GetProgress();
		TaskCondSubChooseItemData contentData = GetContentData<TaskCondSubChooseItemData>();
		progress.maxValue = (int)contentData.itemCount;
		return progress;
	}

	protected override void InitSubmitEventData(TaskSubmitEventData eventData)
	{
		eventData.itemIds = new List<int>();
		TaskCondSubChooseItemData contentData = GetContentData<TaskCondSubChooseItemData>();
		eventData.itemIds.AddRange(contentData.itemIds);
		eventData.itemCount = (int)contentData.itemCount;
	}
}
