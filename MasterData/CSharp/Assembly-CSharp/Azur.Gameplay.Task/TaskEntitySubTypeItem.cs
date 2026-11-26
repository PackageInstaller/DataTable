namespace Azur.Gameplay.Task;

public class TaskEntitySubTypeItem : TaskEntitySubItemBase
{
	public override TaskInfoData GetProgress()
	{
		TaskInfoData progress = base.GetProgress();
		TaskCondSubTypeItemData contentData = GetContentData<TaskCondSubTypeItemData>();
		progress.maxValue = (int)contentData.itemCount;
		return progress;
	}

	protected override void InitSubmitEventData(TaskSubmitEventData eventData)
	{
		TaskCondSubTypeItemData contentData = GetContentData<TaskCondSubTypeItemData>();
		eventData.itemCount = (int)contentData.itemCount;
		eventData.itemSmallType = contentData.itemType;
	}
}
