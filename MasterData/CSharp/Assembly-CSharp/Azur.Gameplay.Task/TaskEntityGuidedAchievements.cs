using System;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskEntityGuidedAchievements : TaskEntityBase
{
	private int m_achievId;

	public override void Creat()
	{
		base.Creat();
	}

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
		TaskCondGuidedAchievementsData contentData2 = GetContentData<TaskCondGuidedAchievementsData>();
		m_achievId = contentData2.achievId;
		AzurWorld.TaskMgr.SetTaskSpecialId(m_taskId, m_nodeId, index, contentData2.achievId);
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
		TDTaskCondition data = TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetData(GetContentData<TaskCondGuidedAchievementsData>().achievId);
		int num = ((data.id <= 0) ? 1 : data.GetMaxValueParam());
		int entityComplateValue = m_taskStore.GetEntityComplateValue(m_taskId, m_nodeId, index);
		m_isComplate = num <= entityComplateValue;
		return m_isComplate;
	}

	public override TaskInfoData GetProgress()
	{
		TaskInfoData progress = base.GetProgress();
		TaskCondGuidedAchievementsData contentData = GetContentData<TaskCondGuidedAchievementsData>();
		TDTaskCondition data = TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetData(contentData.achievId);
		progress.isHasSpecial = true;
		progress.maxValue = ((data.id <= 0) ? 1 : data.param);
		progress.specialGuidId = contentData.achievId;
		progress.nowValue = (progress.isComplate ? progress.maxValue : progress.nowValue);
		if (m_taskStore.GetTaskNodeIsFinish(m_taskId, m_nodeId) || (progress.maxValue != 0 && progress.maxValue == progress.nowValue))
		{
			progress.isComplate = true;
		}
		return progress;
	}

	public override void Complate()
	{
		base.Complate();
		AzurWorld.TaskMgr.RemoveTaskSpecialId(m_taskId, m_nodeId, index, m_achievId);
	}

	public override void Delete()
	{
		AzurWorld.TaskMgr.RemoveTaskSpecialId(m_taskId, m_nodeId, index, m_achievId);
		base.Delete();
	}
}
