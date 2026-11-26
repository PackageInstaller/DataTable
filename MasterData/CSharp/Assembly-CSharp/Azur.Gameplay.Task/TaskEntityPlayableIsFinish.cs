using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Task;

public class TaskEntityPlayableIsFinish : TaskEntityBase
{
	private TaskCondPlayableIsFinishData triggerData => GetContentData<TaskCondPlayableIsFinishData>();

	public override void Creat()
	{
		base.Creat();
	}

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
	}

	public override void Execute()
	{
		base.Execute();
		base.RegisterLinstener(TriggerOver);
		StepOver();
	}

	public void TriggerOver()
	{
		PlayableUnit unit = AzurWorld.PlayableUnitMgr.GetUnit(triggerData.playableID);
		if (AzurWorld.Instance.CurWorldId == triggerData.sceneID)
		{
			if (unit != null && unit.IsFinish())
			{
				SendServerMsgCompelete();
				Complate();
				return;
			}
			PlayableStore store = StoreManager.GetStore<PlayableStore>();
			if (store != null && store.CheckIsFinish((uint)triggerData.playableID))
			{
				SendServerMsgCompelete();
				Complate();
				return;
			}
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnPlayableStateChanged, OnPlayableStateChanged);
			if (AzurWorld.PlayableUnitMgr.IsPlayableRunning(triggerData.playableID))
			{
				SetGuidePointVisible(visible: false);
			}
		}
		else
		{
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		}
	}

	private void OnCutWorldEnd(EGameFlowEvent id, VarList args)
	{
		if (AzurWorld.Instance.CurWorldId == triggerData.sceneID)
		{
			base.RegisterLinstener(TriggerOver);
			return;
		}
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPlayableStateChanged, OnPlayableStateChanged);
		SetGuidePointVisible(visible: true);
	}

	private void OnPlayableStateChanged(EWorldEvent tEvent, VarList args)
	{
		int num = args.GetInt(0);
		WorldConst.EPlayableState ePlayableState = (WorldConst.EPlayableState)args.GetInt(1);
		if (num != triggerData.playableID)
		{
			return;
		}
		if (ePlayableState != WorldConst.EPlayableState.Running)
		{
			SetGuidePointVisible(visible: true);
			if (ePlayableState == WorldConst.EPlayableState.Finish)
			{
				SendServerMsgCompelete();
				Complate();
			}
		}
		else
		{
			SetGuidePointVisible(visible: false);
		}
	}

	public override void Complate()
	{
		base.Complate();
		SetGuidePointVisible(visible: true);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPlayableStateChanged, OnPlayableStateChanged);
	}

	public override void Delete()
	{
		SetGuidePointVisible(visible: true);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPlayableStateChanged, OnPlayableStateChanged);
		base.Delete();
	}

	private void SendServerMsgCompelete()
	{
		m_taskStore.ReqDoTaskIndexStep(triggerData.conditionId, triggerData.playableID, m_taskId, m_nodeId, index, OnTaskCompelete);
	}

	private void OnTaskCompelete(int errorcode, object msgdata)
	{
	}

	private void IsNetConnected(EGameConnectStatus id, VarList args)
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPlayableStateChanged, OnPlayableStateChanged);
		TriggerOver();
	}

	public void SetGuidePointVisible(bool visible)
	{
		if (triggerData.hideTraceInfoDuringPlayable)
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
}
