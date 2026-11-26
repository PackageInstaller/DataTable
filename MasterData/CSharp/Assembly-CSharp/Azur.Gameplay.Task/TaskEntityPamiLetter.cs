namespace Azur.Gameplay.Task;

public class TaskEntityPamiLetter : TaskEntityBase
{
	public override void Execute()
	{
		base.Execute();
		StepOver();
	}

	public override bool IsComplate()
	{
		TaskCondPamiLetterData contentData = GetContentData<TaskCondPamiLetterData>();
		int entityComplateValue = m_taskStore.GetEntityComplateValue(m_taskId, m_nodeId, index);
		m_isComplate = contentData.count <= entityComplateValue;
		return m_isComplate;
	}

	public override TaskInfoData GetProgress()
	{
		TaskInfoData progress = base.GetProgress();
		TaskCondPamiLetterData contentData = GetContentData<TaskCondPamiLetterData>();
		progress.maxValue = contentData.count;
		return progress;
	}
}
