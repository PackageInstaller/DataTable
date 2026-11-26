namespace Azur.Gameplay.Task;

public class TaskEntityCookItem : TaskEntityBase
{
	public override void Execute()
	{
		base.Execute();
		StepOver();
	}

	public override bool IsComplate()
	{
		TaskCondCookItemData contentData = GetContentData<TaskCondCookItemData>();
		int entityComplateValue = m_taskStore.GetEntityComplateValue(m_taskId, m_nodeId, index);
		m_isComplate = contentData.cookCount <= entityComplateValue;
		return m_isComplate;
	}

	public override TaskInfoData GetProgress()
	{
		TaskInfoData progress = base.GetProgress();
		TaskCondCookItemData contentData = GetContentData<TaskCondCookItemData>();
		progress.maxValue = contentData.cookCount;
		return progress;
	}
}
