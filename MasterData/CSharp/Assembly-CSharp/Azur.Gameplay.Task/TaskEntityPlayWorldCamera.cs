using System;
using System.Collections;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskEntityPlayWorldCamera : TaskEntityBase
{
	private enum TargetType
	{
		NPC,
		MainPlayer
	}

	private int m_CurIndex;

	private bool m_IsPlayingCamera;

	private bool m_IsForbidInput;

	private bool m_HoldInputUntilAutoExit;

	private int m_SoftLockSessionVersion = -1;

	private bool m_ForceStepOvered;

	private HashSet<string> m_PausePages = new HashSet<string>();

	private bool m_HasPersistentCamera;

	private bool m_IsDeleted;

	private Action m_CameraAnimEndCallback;

	private Action m_CameraExitCallback;

	private long m_CameraTimeoutCoroutine = -1L;

	public override void Execute()
	{
		StopCameraTimeout();
		m_IsDeleted = false;
		if (m_CameraAnimEndCallback == null)
		{
			m_CameraAnimEndCallback = OnPlayCurrentCameraAnimEnd;
		}
		if (m_CameraExitCallback == null)
		{
			m_CameraExitCallback = OnPlayExitCameraAnimEnd;
		}
		base.Execute();
		EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.StoryStart, OnStoryStart);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnCutSceneProxy, OnCutSceneProxy);
		UIManager.RegisterEvent(EUIStatus.Opened, OnPageOpened);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageClosed);
		m_CurIndex = 0;
		m_HasPersistentCamera = false;
		m_HoldInputUntilAutoExit = false;
		m_SoftLockSessionVersion = -1;
		RegisterLinstener(TriggerOver);
	}

	private void OnStoryStart(EStoryEvent id, VarList args)
	{
		if (!m_IsDeleted && !AzurWorld.TaskMgr.IsFullReconnectPending)
		{
			TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(args.GetInt(0));
			if (data != null && data.storyType != 2)
			{
				ForceFinishCamera();
			}
		}
	}

	private void OnCutSceneProxy(EWorldEvent id, VarList args)
	{
		if (!m_IsDeleted && !AzurWorld.TaskMgr.IsFullReconnectPending)
		{
			ForceFinishCamera();
		}
	}

	private void OnPageOpened(EUIStatus id, VarList args)
	{
		string text = args.GetString(0);
		if (UIManager.GetPageConfig(text).group != EUIGroup.Freedom && m_IsPlayingCamera)
		{
			if (m_PausePages.Count == 0)
			{
				AzurWorld.WorldCameraMgr.PauseCamera();
			}
			m_PausePages.Add(text);
		}
	}

	private void OnPageClosed(EUIStatus id, VarList args)
	{
		string item = args.GetString(0);
		if (m_PausePages.Contains(item))
		{
			m_PausePages.Remove(item);
		}
		if (m_PausePages.Count == 0)
		{
			AzurWorld.WorldCameraMgr.ResumeCamera();
		}
	}

	private void TriggerOver()
	{
		if (m_IsDeleted || AzurWorld.TaskMgr.IsFullReconnectPending)
		{
			return;
		}
		TaskPlayWorldCameraData contentData = GetContentData<TaskPlayWorldCameraData>();
		if (contentData != null)
		{
			if (contentData.autoExitCamera && m_CameraTimeoutCoroutine < 0)
			{
				float cameraTimeout = GetCameraTimeout(contentData);
				m_CameraTimeoutCoroutine = CoroutineManager.Start(WaitCameraTimeout(cameraTimeout));
			}
			if (contentData.itemDatas != null && contentData.itemDatas.Count > 0)
			{
				PlayCurrentCameraAnim();
			}
			else
			{
				PlayExitCameraAnim(m_CameraExitCallback);
			}
		}
	}

	private static float GetCameraTimeout(TaskPlayWorldCameraData data)
	{
		float num = Mathf.Max(0f, data.exitCameraBlendTime);
		if (data.itemDatas != null)
		{
			foreach (TaskPlayWorldCameraItemData itemData in data.itemDatas)
			{
				num += Mathf.Max(0f, itemData.blendTime) + Mathf.Max(0f, data.autoExitDuration);
				TDWorldCamera data2 = TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetData(itemData.cfgId);
				if (!(data2 == null) && data2.rowOffset > 0)
				{
					num += SumCameraTimes(data2.enterBlendTime) + SumCameraTimes(data2.exitBlendTime) + SumCameraTimes(data2.waitTime);
				}
			}
		}
		return num + 2f;
	}

	private static float SumCameraTimes(List<float> times)
	{
		float num = 0f;
		if (times != null)
		{
			foreach (float time in times)
			{
				num += Mathf.Max(0f, time);
			}
		}
		return num;
	}

	private IEnumerator WaitCameraTimeout(float timeout)
	{
		float elapsed = 0f;
		while (elapsed < timeout)
		{
			yield return null;
			if (m_IsDeleted || m_isStepOver || m_isComplate || AzurWorld.TaskMgr.IsFullReconnectPending)
			{
				m_CameraTimeoutCoroutine = -1L;
				yield break;
			}
			if (m_PausePages.Count <= 0 && !GameFlow.inLoading && !TimeManager.pause)
			{
				elapsed += Mathf.Clamp(TimeManager.globalDeltaTime * TimeManager.cameraTimeFactor, 0f, 1f);
			}
		}
		m_CameraTimeoutCoroutine = -1L;
		TaskPlayWorldCameraData contentData = GetContentData<TaskPlayWorldCameraData>();
		int configId = 0;
		if (contentData?.itemDatas != null && contentData.itemDatas.Count > 0)
		{
			configId = contentData.itemDatas.get_Item(Mathf.Min(m_CurIndex, contentData.itemDatas.Count - 1)).cfgId;
		}
		int num = version;
		AzurWorld.WorldCameraMgr.CancelCameraCallback(m_CameraAnimEndCallback);
		AzurWorld.WorldCameraMgr.CancelCameraCallback(m_CameraExitCallback);
		if (m_IsPlayingCamera)
		{
			AzurWorld.WorldCameraMgr.ExitCamera(0f, null, WorldCameraConst.EBlendStyle.EaseInOut, configId);
		}
		if (!m_IsDeleted && version == num && !AzurWorld.TaskMgr.IsFullReconnectPending)
		{
			m_ForceStepOvered = false;
			OnCameraSequenceClosed(releaseInput: true);
		}
	}

	private void StopCameraTimeout()
	{
		if (CoroutineManager.IsRunning(m_CameraTimeoutCoroutine))
		{
			CoroutineManager.Stop(m_CameraTimeoutCoroutine);
		}
		m_CameraTimeoutCoroutine = -1L;
	}

	private void PlayCurrentCameraAnim()
	{
		if (m_IsDeleted || AzurWorld.TaskMgr.IsFullReconnectPending || (m_isStepOver && !m_ForceStepOvered))
		{
			return;
		}
		TaskPlayWorldCameraData contentData = GetContentData<TaskPlayWorldCameraData>();
		if (contentData == null)
		{
			MJLog.LogError("[TaskExec][Action][PlayWorldCamera] 镜头动画 TaskPlayWorldCameraData is null", ELogModule.ModuleTask);
		}
		else
		{
			if (m_CurIndex < 0 || contentData.itemDatas == null)
			{
				return;
			}
			while (m_CurIndex < contentData.itemDatas.Count && !NpcCreatedCheck(contentData.itemDatas.get_Item(m_CurIndex)))
			{
				m_CurIndex++;
			}
			if (m_CurIndex >= contentData.itemDatas.Count)
			{
				if (m_IsPlayingCamera)
				{
					PlayExitCameraAnim(m_CameraExitCallback);
				}
				else
				{
					OnPlayExitCameraAnimEnd();
				}
				return;
			}
			TaskPlayWorldCameraItemData taskPlayWorldCameraItemData = contentData.itemDatas.get_Item(m_CurIndex);
			Transform transform = ResolveCameraTarget(taskPlayWorldCameraItemData);
			if (AzurWorld.WorldCameraMgr.IsSoftLockCamera(taskPlayWorldCameraItemData.cfgId) && HasSoftLockRangeTrigger())
			{
				AzurWorld.WorldCameraMgr.ArmSoftLockFromTask(taskPlayWorldCameraItemData.cfgId, EntityManager.ControllingEntity?.entity?.transform?.GetRawTransform(), transform, SoftLockCameraTacticsManager.EFollowTargetType.MainControl, GetEffectiveAutoExitDuration(contentData), contentData.exitCameraBlendTime, contentData.isForbidInput);
				m_CurIndex++;
				StepOver();
				Complate();
				return;
			}
			m_IsPlayingCamera = true;
			m_HasPersistentCamera = !ShouldExitOnSequenceEnd(contentData);
			m_HoldInputUntilAutoExit = IsDurationControlledExit(contentData);
			if (contentData.isForbidInput)
			{
				m_IsForbidInput = true;
				InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.TaskPlayCamera);
			}
			if (AzurWorld.WorldCameraMgr.IsSoftLockCamera(taskPlayWorldCameraItemData.cfgId))
			{
				Transform followTarget = EntityManager.ControllingEntity?.entity?.transform?.GetRawTransform();
				AzurWorld.WorldCameraMgr.ChangeToCamera(taskPlayWorldCameraItemData.cfgId, followTarget, transform, SoftLockCameraTacticsManager.EFollowTargetType.MainControl, m_CameraAnimEndCallback, GetEffectiveAutoExitDuration(contentData), contentData.exitCameraBlendTime, WorldCameraConst.EBlendStyle.Linear);
				m_SoftLockSessionVersion = (CameraManager.GetTactics(ECameraType.SoftLock) as SoftLockCameraTacticsManager)?.SessionVersion ?? (-1);
			}
			else
			{
				AzurWorld.WorldCameraMgr.ChangeToCamera(transform, taskPlayWorldCameraItemData.cfgId, taskPlayWorldCameraItemData.blendTime, m_CameraAnimEndCallback, null, GetEffectiveAutoExitDuration(contentData), contentData.exitCameraBlendTime);
				m_SoftLockSessionVersion = -1;
			}
			if (contentData.isForbidInput && AzurWorld.WorldCameraMgr.IsSoftLockCamera(taskPlayWorldCameraItemData.cfgId))
			{
				(CameraManager.GetTactics(ECameraType.SoftLock) as SoftLockCameraTacticsManager)?.SetInputForbidden(forbidden: true);
			}
			if (contentData.stepOverIndex >= 0 && m_CurIndex >= contentData.stepOverIndex)
			{
				m_ForceStepOvered = true;
				StepOver();
				Complate();
			}
		}
	}

	private void PlayExitCameraAnim(Action onComplete)
	{
		if (!m_isStepOver || m_ForceStepOvered)
		{
			TaskPlayWorldCameraData contentData = GetContentData<TaskPlayWorldCameraData>();
			if (contentData == null)
			{
				onComplete?.Invoke();
			}
			else if (ShouldExitOnSequenceEnd(contentData))
			{
				AzurWorld.WorldCameraMgr.ExitCamera(contentData.exitCameraBlendTime, onComplete);
				m_ForceStepOvered = false;
			}
			else if (IsDurationControlledExit(contentData))
			{
				m_ForceStepOvered = false;
				OnCameraSequenceClosed(releaseInput: false);
			}
			else
			{
				m_ForceStepOvered = false;
				onComplete?.Invoke();
			}
		}
	}

	private static bool IsDurationControlledExit(TaskPlayWorldCameraData data)
	{
		if (data != null && data.autoExitCamera)
		{
			return data.autoExitDuration > 0f;
		}
		return false;
	}

	private static float GetEffectiveAutoExitDuration(TaskPlayWorldCameraData data)
	{
		if (!IsDurationControlledExit(data))
		{
			return 0f;
		}
		return data.autoExitDuration;
	}

	private static bool ShouldExitOnSequenceEnd(TaskPlayWorldCameraData data)
	{
		if (data != null && data.autoExitCamera)
		{
			return !IsDurationControlledExit(data);
		}
		return false;
	}

	private void OnPlayCurrentCameraAnimEnd()
	{
		if (!m_IsDeleted && !AzurWorld.TaskMgr.IsFullReconnectPending)
		{
			m_CurIndex++;
			PlayCurrentCameraAnim();
		}
	}

	private void OnPlayExitCameraAnimEnd()
	{
		OnCameraSequenceClosed(releaseInput: true);
	}

	private void OnCameraSequenceClosed(bool releaseInput)
	{
		StopCameraTimeout();
		if (!m_IsDeleted && !AzurWorld.TaskMgr.IsFullReconnectPending)
		{
			m_IsPlayingCamera = false;
			TaskPlayWorldCameraData contentData = GetContentData<TaskPlayWorldCameraData>();
			if (contentData == null || ShouldExitOnSequenceEnd(contentData))
			{
				m_HasPersistentCamera = false;
			}
			if (releaseInput && m_IsForbidInput)
			{
				m_IsForbidInput = false;
				InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.TaskPlayCamera);
				RestoreSoftLockInput();
			}
			StepOver();
			Complate();
		}
	}

	private void ForceFinishCamera()
	{
		if (m_IsPlayingCamera)
		{
			AzurWorld.WorldCameraMgr.ExitCamera(0f);
			m_ForceStepOvered = false;
			OnPlayExitCameraAnimEnd();
		}
	}

	private bool NpcCreatedCheck(TaskPlayWorldCameraItemData itemData)
	{
		AliveEntity alive;
		if (itemData != null && itemData.targetType == 0)
		{
			return TaskCameraGazeLookAtResolver.TryResolveAliveEntity(itemData.targetNpcData, m_taskId, m_taskCore, requireValidHandle: true, out alive);
		}
		return true;
	}

	private void RestoreSoftLockInput()
	{
		(CameraManager.GetTactics(ECameraType.SoftLock) as SoftLockCameraTacticsManager)?.SetInputForbidden(forbidden: false);
	}

	private bool IsAutoExitTimerStillPending()
	{
		if (CameraManager.GetTactics(ECameraType.SoftLock) is SoftLockCameraTacticsManager softLockCameraTacticsManager && softLockCameraTacticsManager.cineMachineCamera != null && softLockCameraTacticsManager.cineMachineCamera.enabled && softLockCameraTacticsManager.SessionVersion == m_SoftLockSessionVersion && softLockCameraTacticsManager.IsAutoExitTimerActive)
		{
			return true;
		}
		return AzurWorld.WorldCameraMgr.IsCameraAutoExitTimerActive;
	}

	private Transform ResolveCameraTarget(TaskPlayWorldCameraItemData itemData)
	{
		if (itemData == null)
		{
			return null;
		}
		if (itemData.targetType == 0)
		{
			if (!TaskCameraGazeLookAtResolver.TryResolveAliveEntity(itemData.targetNpcData, m_taskId, m_taskCore, requireValidHandle: true, out var alive))
			{
				return null;
			}
			return alive.transform.GetRawTransform();
		}
		if (itemData.targetType == 1)
		{
			return EntityManager.ControllingHeroEntity?.entity?.transform?.GetRawTransform();
		}
		return null;
	}

	private bool HasSoftLockRangeTrigger()
	{
		List<TaskContentBaseData> list = ((m_taskCore?.GetBaseHandle<TaskDataHandler>())?.GetTaskLoadData(m_taskId, isCreat: false)?.GetTaskNodeMetaData(m_nodeId) as TaskConditionNodeData)?.conditionList;
		if (list == null)
		{
			return false;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) is TaskCondRangeTriggerData { softLockNotify: not 0 })
			{
				return true;
			}
		}
		return false;
	}

	public override void Delete()
	{
		if (m_IsDeleted)
		{
			return;
		}
		m_IsDeleted = true;
		StopCameraTimeout();
		bool num = m_IsPlayingCamera || (AzurWorld.TaskMgr.IsFullReconnectPending && m_HasPersistentCamera);
		m_IsPlayingCamera = false;
		m_HasPersistentCamera = false;
		AzurWorld.WorldCameraMgr.CancelCameraCallback(m_CameraAnimEndCallback);
		AzurWorld.WorldCameraMgr.CancelCameraCallback(m_CameraExitCallback);
		if (num)
		{
			AzurWorld.WorldCameraMgr.ExitCamera(0f);
		}
		if (m_IsForbidInput)
		{
			m_IsForbidInput = false;
			if (!m_HoldInputUntilAutoExit || AzurWorld.TaskMgr.IsFullReconnectPending || !IsAutoExitTimerStillPending())
			{
				InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.TaskPlayCamera);
				RestoreSoftLockInput();
			}
		}
		m_HoldInputUntilAutoExit = false;
		m_SoftLockSessionVersion = -1;
		m_CurIndex = 0;
		m_ForceStepOvered = false;
		if (m_PausePages.Count > 0)
		{
			AzurWorld.WorldCameraMgr.ResumeCamera();
			m_PausePages.Clear();
		}
		EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.StoryStart, OnStoryStart);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnCutSceneProxy, OnCutSceneProxy);
		UIManager.UnregisterEvent(EUIStatus.Opened, OnPageOpened);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
		base.Delete();
	}
}
