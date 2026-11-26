using System;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;

namespace Azur.Gameplay.Task;

public class TaskEntityComplateStory : TaskEntityBase
{
	private int m_executeSession;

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
		TaskCondComplateStoryData contentData = GetContentData<TaskCondComplateStoryData>();
		TaskNodeParamHandler baseHandle = m_taskCore.GetBaseHandle<TaskNodeParamHandler>();
		if (contentData.index == 0)
		{
			base.RegisterLinstener(TryToExecute);
		}
		else
		{
			baseHandle.SetTaskNodeParamTagCallBack(m_taskId, m_nodeId, contentData.storyTag, index);
			Complate();
		}
		StepOver();
	}

	public override bool IsComplate()
	{
		return base.IsComplate();
	}

	protected override void TryToExecute()
	{
		TaskCondComplateStoryData contentData = GetContentData<TaskCondComplateStoryData>();
		PlayOriginalStory(contentData);
	}

	private void PlayOriginalStory(TaskCondComplateStoryData data)
	{
		int executeSession = ++m_executeSession;
		m_taskCore.GetBaseHandle<TaskNodeParamHandler>().SetTaskNodeParamTagCallBack(m_taskId, m_nodeId, data.storyTag, index);
		AzurWorld.StoryMgr.GetHandler<WaitFlowPlayStoryHandler>().PlayStory(playParam: new StoryCallPlayParam(), storyId: data.storyId.ToString(), isContinuous: false, loadCompleteCb: null, playBeginCallback: null, playEndCallback: (StoryReturnParam param) =>
		{
			PlayStoryOver(executeSession, param);
		}, storyStartCallback: null, canStartCallback: () => executeSession == m_executeSession && GetState() && !IsComplate() && !AzurWorld.TaskMgr.IsFullReconnectPending);
	}

	private void PlayStoryOver(int executeSession, StoryReturnParam param)
	{
		if (executeSession == m_executeSession && GetState() && !IsComplate() && !AzurWorld.TaskMgr.IsFullReconnectPending)
		{
			TaskNodeParamHandler baseHandle = m_taskCore.GetBaseHandle<TaskNodeParamHandler>();
			baseHandle.CheckTaskNodeParamTag(m_taskId, m_nodeId, param.EndTag);
			GetContentData<TaskCondComplateStoryData>();
			StepOver();
			Complate();
			baseHandle.RemoveTaskNodeParamTag(m_taskId, m_nodeId);
		}
	}

	public override void Delete()
	{
		m_executeSession++;
		base.Delete();
	}
}
