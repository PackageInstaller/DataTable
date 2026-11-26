using System;
using System.Collections;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.Flows;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.BlackMask;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskEntityInScene : TaskEntityBase
{
	private bool m_IsEventRegistered;

	private bool m_IsWorldCheckPending;

	private bool m_HasReported;

	private long m_WorldCheckRegId;

	private Action m_WorldCheckCallback;

	private BlackMaskHandle m_EarlyBlackHandle;

	private long m_EarlyBlackCloseCoroutineId = -1L;

	private bool m_EarlyBlackStarted;

	private TaskCondInSceneData triggerData => GetContentData<TaskCondInSceneData>();

	public override void Execute()
	{
		base.Execute();
		EnsureEventRegistered();
		RequestWorldCheck();
		StepOver();
	}

	public override void Refresh()
	{
		base.Refresh();
		EnsureEventRegistered();
		RequestWorldCheck();
	}

	private void EnsureEventRegistered()
	{
		if (!m_IsEventRegistered)
		{
			GameFlow.flowEvent.Listen(EGameFlowEvent.ScenePrepared, ScenePrepared);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, ScenePrepared);
			m_IsEventRegistered = true;
		}
	}

	private void RequestWorldCheck()
	{
		if (m_IsEventRegistered && !m_IsWorldCheckPending && !AzurWorld.TaskMgr.IsFullReconnectPending)
		{
			if (m_WorldCheckCallback == null)
			{
				m_WorldCheckCallback = OnWorldCheckEnd;
			}
			m_IsWorldCheckPending = true;
			long num = m_taskCore.GetBaseHandle<TaskRegisterEventHandler>().RegProcedureListener(m_taskId, m_nodeId, index, m_WorldCheckCallback);
			if (num != 0L)
			{
				m_WorldCheckRegId = num;
			}
		}
	}

	private void OnWorldCheckEnd()
	{
		m_IsWorldCheckPending = false;
		m_WorldCheckRegId = 0L;
		if (m_IsEventRegistered)
		{
			CheckScenePrepared();
		}
	}

	public override void Delete()
	{
		if (m_IsEventRegistered)
		{
			GameFlow.flowEvent.Cancel(EGameFlowEvent.ScenePrepared, ScenePrepared);
			GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, ScenePrepared);
			m_IsEventRegistered = false;
		}
		m_taskCore?.TryGetBaseHandle<TaskRegisterEventHandler>()?.UnregEventListener(m_WorldCheckRegId, m_WorldCheckCallback);
		m_WorldCheckRegId = 0L;
		m_IsWorldCheckPending = false;
		if (m_EarlyBlackCloseCoroutineId != -1)
		{
			CoroutineManager.Stop(m_EarlyBlackCloseCoroutineId);
			m_EarlyBlackCloseCoroutineId = -1L;
		}
		m_EarlyBlackHandle?.Close("TaskInScene.Delete");
		m_EarlyBlackHandle = null;
		m_EarlyBlackStarted = false;
		m_HasReported = false;
		base.Delete();
	}

	private void ScenePrepared(EGameFlowEvent id, VarList args)
	{
		if (m_IsEventRegistered && !AzurWorld.TaskMgr.IsFullReconnectPending)
		{
			if (id == EGameFlowEvent.CutWorldEnd)
			{
				StartEarlyBlackCloseCountdown();
			}
			CheckScenePrepared();
		}
	}

	private void CheckScenePrepared()
	{
		if (AzurWorld.Instance.CurWorldId == triggerData.sceneId)
		{
			ShowEarlyBlack();
			SendServerMsgCompelete();
		}
	}

	private void ShowEarlyBlack()
	{
		if (!(triggerData.earlyBlackSeconds <= 0f) && !m_EarlyBlackStarted && !AzurWorld.TaskMgr.IsFullReconnectPending)
		{
			m_EarlyBlackStarted = true;
			BlackMaskRequest request = BlackMaskHelper.CreateTaskBlack(isWhite: false, 0f, 0f, 0f, isContinuous: true, isSkipFadeIn: true);
			m_EarlyBlackHandle = BlackMaskManager.Instance.Play(request);
			if (!GameFlow.inLoading)
			{
				StartEarlyBlackCloseCountdown();
			}
		}
	}

	private void StartEarlyBlackCloseCountdown()
	{
		if (m_EarlyBlackHandle != null && m_EarlyBlackCloseCoroutineId == -1)
		{
			m_EarlyBlackCloseCoroutineId = CoroutineManager.Start(CloseEarlyBlackAfter(triggerData.earlyBlackSeconds, m_EarlyBlackHandle));
		}
	}

	private IEnumerator CloseEarlyBlackAfter(float seconds, BlackMaskHandle handle)
	{
		yield return new WaitForSecondsRealtime(seconds);
		m_EarlyBlackCloseCoroutineId = -1L;
		if (handle == m_EarlyBlackHandle)
		{
			m_EarlyBlackHandle = null;
			handle.Close("TaskInScene.EarlyBlackDuration");
		}
	}

	private void SendServerMsgCompelete()
	{
		if (!m_HasReported && m_IsEventRegistered && !AzurWorld.TaskMgr.IsFullReconnectPending)
		{
			m_HasReported = true;
			int callbackVersion = version;
			m_taskStore.ReqDoTaskIndexStep(triggerData.conditionId, triggerData.sceneId, m_taskId, m_nodeId, index, (int errorcode, object msgdata) =>
			{
				OnExecuteOver(callbackVersion, errorcode, msgdata);
			});
		}
	}

	private void OnExecuteOver(int callbackVersion, int errorcode, object msgdata)
	{
		if (callbackVersion == version && m_IsEventRegistered && !AzurWorld.TaskMgr.IsFullReconnectPending && errorcode != 0)
		{
			m_HasReported = false;
		}
	}
}
