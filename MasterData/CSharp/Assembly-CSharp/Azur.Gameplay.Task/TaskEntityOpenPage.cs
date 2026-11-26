using System;
using Azur.Gameplay.Core.Event;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Task;

public class TaskEntityOpenPage : TaskEntityBase
{
	private string m_pageName;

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
		base.RegisterLinstener(TriggerOver);
	}

	public void TriggerOver()
	{
		TaskOpenPageData contentData = GetContentData<TaskOpenPageData>();
		m_pageName = contentData.pageName;
		WorldAdapter.TaskOpenPage(contentData.pageName, m_taskId, m_nodeId, index, isOver: false, StartTaskCallBack, OpenEventCallBack);
	}

	private void StartTaskCallBack()
	{
		GetContentData<TaskOpenPageData>();
		if (!AzurWorld.HomeMgr.isInHome)
		{
			EventAdapter<AliveVoiceManager.VoiceType>.instance.Dispatch(AliveVoiceManager.VoiceType.EVoiceMissionAccept);
		}
		StepOver();
		Complate();
		UnRegisterCallback();
	}

	private void OpenEventCallBack(string pageName)
	{
		if (m_pageName == pageName)
		{
			GetContentData<TaskOpenPageData>();
			StepOver();
			Complate();
			UnRegisterCallback();
		}
	}

	public override void Complate()
	{
		base.Complate();
	}

	public override void Delete()
	{
		UnRegisterCallback();
		base.Delete();
	}

	private void UnRegisterCallback()
	{
		WorldAdapter.UnRegisterParamCallBack(m_taskId, m_nodeId, index);
	}
}
