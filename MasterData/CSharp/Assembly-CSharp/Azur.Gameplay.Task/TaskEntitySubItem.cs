using System.Collections.Generic;

namespace Azur.Gameplay.Task;

public class TaskEntitySubItem : TaskEntitySubItemBase
{
	public override TaskInfoData GetProgress()
	{
		TaskInfoData progress = base.GetProgress();
		TaskCondSubItemData contentData = GetContentData<TaskCondSubItemData>();
		progress.maxValue = (int)SumCount(contentData);
		return progress;
	}

	private static long SumCount(TaskCondSubItemData data)
	{
		long num = 0L;
		foreach (TaskSubItemData itemData in data.itemDatas)
		{
			num += itemData.count;
		}
		return num;
	}

	protected override void InitSubmitEventData(TaskSubmitEventData eventData)
	{
		eventData.itemDatas = new List<TaskSubItemData>();
		eventData.itemIds = new List<int>();
		TaskCondSubItemData contentData = GetContentData<TaskCondSubItemData>();
		foreach (TaskSubItemData itemData in contentData.itemDatas)
		{
			eventData.itemDatas.Add(new TaskSubItemData
			{
				itemId = itemData.itemId,
				count = itemData.count
			});
			eventData.itemIds.Add(itemData.itemId);
		}
		eventData.itemCount = (int)SumCount(contentData);
	}
}
