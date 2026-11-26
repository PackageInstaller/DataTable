using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskEntityTransferBase : TaskEntityBase
{
	private bool m_IsTransferPending;

	private bool m_IsTransferWaiting;

	private int m_TaskTransferGuardStartWorldId;

	private int m_TaskTransferGuardTargetWorldId;

	private int m_sessionVersion;

	private bool m_needRetryTransfer;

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
		m_IsTransferPending = true;
		base.RegisterLinstener(TryExecute);
	}

	public void TryExecute()
	{
		if (!m_IsTransferPending)
		{
			return;
		}
		base.Execute();
		GetContentData<TaskTransferBaseData>();
		if (GameFlow.inLoading || AzurWorld.proxyCenter.curWorldId <= 0)
		{
			if (ChechkNeedChange())
			{
				GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldComplete, OnFlowOver);
				GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneComplete, OnFlowOver);
			}
			else
			{
				TransferOver();
			}
		}
		else
		{
			ToTransferNextPos();
		}
	}

	private void OnFlowOver(EGameFlowEvent id, VarList args)
	{
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldComplete, OnFlowOver);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.TransferSceneComplete, OnFlowOver);
		TryTransferNextPosAfterWait();
	}

	private void OnTransferComplete(EGameFlowEvent id, VarList args)
	{
		if (m_IsTransferWaiting)
		{
			m_IsTransferWaiting = false;
			TransferOver();
		}
	}

	private void ToTransferNextPos()
	{
		if (m_IsTransferWaiting)
		{
			return;
		}
		if (!TryGetTransferData(out var borthpos, out var transferPointId, out var showType, out var fadeInTime, out var fadeOutTime, out var isContinuous))
		{
			TransferOver();
			return;
		}
		if (AzurWorld.StoryMgr.IsPlaying)
		{
			AzurWorld.StoryMgr.controller.ForceCloseEndMask();
		}
		int curWorldId = AzurWorld.proxyCenter.curWorldId;
		bool flag = curWorldId != borthpos.cityId;
		EGameFlowEvent eventEnum = (flag ? EGameFlowEvent.CutWorldEnd : EGameFlowEvent.TransferSceneEnd);
		GameFlow.flowEvent.RegisterEvent(eventEnum, OnTransferComplete);
		m_IsTransferPending = false;
		m_IsTransferWaiting = true;
		if (flag)
		{
			AzurWorld.proxyCenter.BeginTaskCrossWorldTransferGuard(curWorldId, borthpos.cityId);
			m_TaskTransferGuardStartWorldId = curWorldId;
			m_TaskTransferGuardTargetWorldId = borthpos.cityId;
		}
		int sessionVersion = ++m_sessionVersion;
		OnNetMsgCallback callback = (int errorCode, object msgData) =>
		{
			if (sessionVersion == m_sessionVersion)
			{
				OnNetMsgCallback(errorCode, msgData);
			}
		};
		AzurWorld.proxyCenter.SetPendingNearTransferMaskParams(fadeInTime, fadeOutTime, isContinuous, closeKiboLoading: false);
		AzurWorld.proxyCenter.RequestTransfer(borthpos.cityId, transferPointId, showType, isStuck: false, isKeepPlayable: false, m_taskId, m_nodeId, callback);
	}

	private bool ChechkNeedChange()
	{
		if (!TryGetTransferData(out var borthpos, out var _, out var _, out var _, out var _, out var _))
		{
			return false;
		}
		if (AzurWorld.proxyCenter.curWorldId != borthpos.cityId)
		{
			return true;
		}
		Vector3 playerBirthPos = AzurWorld.playerMgr.myPlayerData.playerBirthPos;
		if ((borthpos.borthPoint.ToVec3() - playerBirthPos).sqrMagnitude > 100f)
		{
			return true;
		}
		return false;
	}

	private void TryTransferNextPosAfterWait()
	{
		if (!CanContinueDelayedTransfer())
		{
			GetCurrentExecutingNodeInfo(out var _, out var _);
			ClearTransferWaitEvents();
		}
		else if (ChechkNeedChange())
		{
			ToTransferNextPos();
		}
		else
		{
			TransferOver();
		}
	}

	private bool CanContinueDelayedTransfer()
	{
		if ((!GetState() && !m_IsTransferPending) || IsComplate() || IsStepOver())
		{
			return false;
		}
		GetCurrentExecutingNodeInfo(out var taskId, out var nodeId);
		if (taskId == m_taskId)
		{
			return nodeId == m_nodeId;
		}
		return false;
	}

	private void GetCurrentExecutingNodeInfo(out int taskId, out int nodeId)
	{
		taskId = 0;
		nodeId = 0;
		TaskNodeBase taskNodeBase = (m_taskCore?.GetBaseHandle<TaskExecuteContentHandler>())?.CurrentNode;
		if (taskNodeBase != null)
		{
			taskId = taskNodeBase.taskId;
			nodeId = taskNodeBase.nodeId;
		}
	}

	private bool TryGetTransferData(out TDWorldBorthpos borthpos, out int transferPointId, out ETranslateLoadingType showType, out float fadeInTime, out float fadeOutTime, out bool isContinuous)
	{
		borthpos = default;
		transferPointId = 0;
		showType = ETranslateLoadingType.Default;
		fadeInTime = 0f;
		fadeOutTime = 0f;
		isContinuous = false;
		TaskTransferBaseData contentData = GetContentData<TaskTransferBaseData>();
		if (contentData == null)
		{
			return false;
		}
		transferPointId = (int)contentData.transferPointId;
		showType = (ETranslateLoadingType)contentData.showType;
		fadeInTime = contentData.fadeInTime;
		fadeOutTime = contentData.fadeOutTime;
		isContinuous = contentData.isContinuous;
		borthpos = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(transferPointId);
		if (borthpos.rowOffset == 0)
		{
			return false;
		}
		return true;
	}

	private void ClearTransferWaitEvents()
	{
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldComplete, OnFlowOver);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneComplete, OnFlowOver);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnTransferComplete);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnTransferComplete);
		AzurWorld.proxyCenter.ClearTaskCrossWorldTransferGuard(m_TaskTransferGuardStartWorldId, m_TaskTransferGuardTargetWorldId);
		m_TaskTransferGuardStartWorldId = 0;
		m_TaskTransferGuardTargetWorldId = 0;
		m_IsTransferPending = false;
		m_IsTransferWaiting = false;
		m_sessionVersion++;
		m_needRetryTransfer = false;
	}

	private void TransferOver()
	{
		ClearTransferWaitEvents();
		StepOver();
		Complate();
	}

	public override void Complate()
	{
		base.Complate();
	}

	public override void Delete()
	{
		base.Delete();
		ClearTransferWaitEvents();
	}

	private void OnNetMsgCallback(int errorCode, object msgData)
	{
		if (errorCode != 0)
		{
			ClearTransferWaitEvents();
			if (errorCode != 12016)
			{
				MJLog.LogError("[TaskExec][Transfer] 服务端拒绝传送，任务ID：{0}，节点ID:{1}，错误码：{2}", m_taskId, m_nodeId, errorCode, ELogModule.ModuleTask);
				return;
			}
			m_needRetryTransfer = true;
			AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskRecoveryRegister, VarList.Get() < this);
		}
	}

	public override void Refresh()
	{
		base.Refresh();
		if (m_needRetryTransfer)
		{
			m_needRetryTransfer = false;
			if (!ChechkNeedChange())
			{
				TransferOver();
			}
			else
			{
				ToTransferNextPos();
			}
		}
	}
}
