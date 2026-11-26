using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskEntityCompletePlayable : TaskEntityBase
{
	private int m_InteractSId;

	private PlayableUnit m_PlayableUnit;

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
		StepOver();
	}

	private void TriggerOver()
	{
		TryToExecute();
	}

	public void SuccessCallBack(bool isSuccess)
	{
		StepOver();
		if (isSuccess)
		{
			TaskCondCompletePlayableData contentData = GetContentData<TaskCondCompletePlayableData>();
			m_taskStore.ReqDoTaskStep(contentData.conditionId, 1, m_taskId);
			m_InteractSId = 0;
			Complate();
		}
	}

	public override bool IsComplate()
	{
		return base.IsComplate();
	}

	public override void Complate()
	{
		RemovePlayable();
		base.Complate();
		SetGuidePointVisible(visible: true);
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnPlayableStopped, OnPlayableStopped);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPlayableStateChanged, OnPlayableStateChanged);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
	}

	public override void Delete()
	{
		SetGuidePointVisible(visible: true);
		RemovePlayable();
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnPlayableStopped, OnPlayableStopped);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPlayableStateChanged, OnPlayableStateChanged);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		base.Delete();
	}

	private void SetTaskContent()
	{
		TaskCondCompletePlayableData contentData = GetContentData<TaskCondCompletePlayableData>();
		if (contentData != null && contentData.playableData != null)
		{
			m_taskCore.GetBaseHandle<TaskObjectControlHandler>().CreateTaskPlayable(contentData.playableData, m_taskId);
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPlayableStateChanged, OnPlayableStateChanged);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnPlayableStateChanged, OnPlayableStateChanged);
			AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnPlayableStopped, OnPlayableStopped);
			AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnPlayableStopped, OnPlayableStopped);
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		}
	}

	private void OnPlayableStopped(EPlayableEvent id, VarList args)
	{
		int num = args.GetInt(0);
		TaskCondCompletePlayableData contentData = GetContentData<TaskCondCompletePlayableData>();
		if (contentData.playableData != null && num == contentData.playableData.createNpcId)
		{
			SetGuidePointVisible(visible: true);
		}
	}

	private void RemovePlayable()
	{
		TaskCondCompletePlayableData contentData = GetContentData<TaskCondCompletePlayableData>();
		m_InteractSId = 0;
		if (contentData.playableData != null)
		{
			m_taskCore.GetBaseHandle<TaskObjectControlHandler>().RemoveTaskPlayable(contentData.playableData, m_taskId);
		}
	}

	protected override void TryToExecute()
	{
		SetTaskContent();
	}

	private void OnPlayableStateChanged(EWorldEvent tEvent, VarList args)
	{
		int num = args.GetInt(0);
		WorldConst.EPlayableState ePlayableState = (WorldConst.EPlayableState)args.GetInt(1);
		TaskCondCompletePlayableData contentData = GetContentData<TaskCondCompletePlayableData>();
		if (contentData.playableData != null && num == contentData.playableData.createNpcId)
		{
			if (ePlayableState != WorldConst.EPlayableState.Running)
			{
				SetGuidePointVisible(visible: true);
			}
			else
			{
				SetGuidePointVisible(visible: false);
			}
		}
	}

	public void SetGuidePointVisible(bool visible)
	{
		if (GetContentData<TaskCondCompletePlayableData>().hideGuidePointDuringPlayable)
		{
			if (visible)
			{
				AzurWorld.TaskMgr.SetBlockTraceInfo(this, val: false);
				AzurWorld.TaskMgr.RefreshTaskTraceUI(forceStopAnim: true);
			}
			else
			{
				AzurWorld.TaskMgr.SetBlockTraceInfo(this, val: true);
				AzurWorld.TaskMgr.RefreshTaskTraceUI(forceStopAnim: true);
			}
		}
	}

	private void OnCutWorldEnd(EGameFlowEvent id, VarList args)
	{
		TaskCondCompletePlayableData contentData = GetContentData<TaskCondCompletePlayableData>();
		if (contentData.playableData != null)
		{
			if (AzurWorld.Instance.CurWorldId == contentData.playableData.sceneId)
			{
				base.RegisterLinstener(TriggerOver);
				return;
			}
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPlayableStateChanged, OnPlayableStateChanged);
			SetGuidePointVisible(visible: true);
		}
	}
}
