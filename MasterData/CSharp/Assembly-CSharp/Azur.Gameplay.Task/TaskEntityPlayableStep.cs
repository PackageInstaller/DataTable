using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Task;

public class TaskEntityPlayableStep : TaskEntityBase
{
	private TaskCondPlayableStepData triggerData => GetContentData<TaskCondPlayableStepData>();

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
			if (unit != null && unit.stateStep >= triggerData.step)
			{
				SendServerMsgCompelete();
				Complate();
			}
			PlayableStore store = StoreManager.GetStore<PlayableStore>();
			if (store != null && store.CheckIsFinish((uint)triggerData.playableID))
			{
				SendServerMsgCompelete();
				Complate();
			}
			else
			{
				AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnPlayableStepChanged, OnPlayableStepChanged);
			}
		}
		else
		{
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		}
	}

	private void OnCutWorldEnd(EGameFlowEvent id, VarList args)
	{
		if (AzurWorld.Instance.CurWorldId == triggerData.sceneID)
		{
			base.RegisterLinstener(TriggerOver);
		}
		else
		{
			AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnPlayableStepChanged, OnPlayableStepChanged);
		}
	}

	private void OnPlayableStepChanged(EPlayableEvent id, VarList args)
	{
		int num = args.GetInt(0);
		args.GetInt(1);
		int num2 = args.GetInt(2);
		if (num != triggerData.playableID)
		{
			return;
		}
		PlayableUnit unit = AzurWorld.PlayableUnitMgr.GetUnit(num);
		if (unit != null)
		{
			if (num2 == triggerData.step || unit.IsFinish())
			{
				SendServerMsgCompelete();
				Complate();
			}
		}
		else
		{
			MJLog.LogError("[TaskExec][Condition][PlayableStep] playable unit is null, id: {0}", num);
		}
	}

	public override void Complate()
	{
		base.Complate();
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnPlayableStepChanged, OnPlayableStepChanged);
	}

	private void SendServerMsgCompelete()
	{
		m_taskStore.ReqDoTaskIndexStep(triggerData.conditionId, triggerData.playableID, m_taskId, m_nodeId, index, OnTaskCompelete);
	}

	private void OnTaskCompelete(int errorcode, object msgdata)
	{
	}

	public override void Delete()
	{
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnPlayableStepChanged, OnPlayableStepChanged);
		base.Delete();
	}

	private void IsNetConnected(EGameConnectStatus id, VarList args)
	{
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnPlayableStepChanged, OnPlayableStepChanged);
		TriggerOver();
	}
}
