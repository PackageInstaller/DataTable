using System;

namespace Azur.Gameplay.Task;

public class TaskEntityPetLevel : TaskEntityBase
{
	public override void Creat()
	{
		base.Creat();
	}

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
	}

	public override void Update()
	{
		base.Update();
	}

	public override void Execute()
	{
		base.Execute();
		StepOver();
	}

	public override bool IsComplate()
	{
		TaskCondPetLevelData contentData = GetContentData<TaskCondPetLevelData>();
		int entityComplateValue = m_taskStore.GetEntityComplateValue(m_taskId, m_nodeId, index);
		m_isComplate = contentData.count <= entityComplateValue;
		return m_isComplate;
	}

	public override void Complate()
	{
		base.Complate();
	}

	public override void Delete()
	{
		base.Delete();
	}
}
