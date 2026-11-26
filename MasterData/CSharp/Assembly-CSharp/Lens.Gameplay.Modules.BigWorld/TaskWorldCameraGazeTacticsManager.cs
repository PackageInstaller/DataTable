using System;
using Azur.Gameplay.Task;
using Cinemachine;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class TaskWorldCameraGazeTacticsManager : NewCameraTacticsBase
{
	private readonly TaskCameraGazeSession m_Session = new TaskCameraGazeSession();

	private TaskCameraGazePoseApplier m_PoseApplier;

	private bool m_ClockPaused;

	public bool IsGazeClockPaused => m_ClockPaused;

	private TaskCameraGazePoseApplier PoseApplier => m_PoseApplier ?? (m_PoseApplier = CreatePoseApplier());

	private TaskCameraGazePoseApplier CreatePoseApplier()
	{
		Transform anchorParent = ((cinemachineCameraPrefab != null) ? cinemachineCameraPrefab.transform.parent : null);
		return new TaskCameraGazePoseApplier(cineMachineCamera, anchorParent, pov, transposer, collider);
	}

	public void ApplyExitBlendDefinition(float exitDuration, CinemachineBlendDefinition.Style exitStyle)
	{
		blendDefinitionCustom = new BlendDefinitionCustom
		{
			m_Style = exitStyle,
			m_Time = Mathf.Max(0f, exitDuration),
			IsValid = true
		};
	}

	public void ApplyResumeCutBlend()
	{
		blendDefinitionCustom = new BlendDefinitionCustom
		{
			m_Style = CinemachineBlendDefinition.Style.Cut,
			m_Time = 0f,
			IsValid = true
		};
	}

	public bool IsGazeVirtualCameraEnabled()
	{
		if (cineMachineCamera != null)
		{
			return cineMachineCamera.enabled;
		}
		return false;
	}

	public void BeginGazeSession(TaskCameraGazeData gazeData, Vector3 lookAtWorld, Transform mainTransform, int taskId, TaskCore taskCore, Action onFinished)
	{
		m_Session.gazeData = gazeData;
		m_Session.lookAtWorld = lookAtWorld;
		m_Session.mainTransform = mainTransform;
		m_Session.taskId = taskId;
		m_Session.taskCore = taskCore;
		m_Session.onFinished = onFinished;
		m_Session.phase = TaskCameraGazePhase.Enter;
		m_Session.phaseElapsed = 0f;
		blendDefinitionCustom = new BlendDefinitionCustom
		{
			m_Style = (CinemachineBlendDefinition.Style)gazeData.enterBlendStyle,
			m_Time = Mathf.Max(0f, gazeData.enterDuration),
			IsValid = true
		};
		m_Session.protect.Reset();
		m_Session.ClearFollowTargetCache();
		m_ClockPaused = false;
		PoseApplier.PrepareSessionStart(m_Session);
	}

	public void SetGazeClockPaused(bool paused)
	{
		m_ClockPaused = paused;
	}

	public void EndGazeAndDeactivate()
	{
		ForceEndGazeSession();
		SetEnabled(isEnable: false);
	}

	public void ForceEndGazeSession()
	{
		m_ClockPaused = false;
		m_Session.Reset();
		m_PoseApplier?.EndSession();
	}

	public override void LateUpdate()
	{
		base.LateUpdate();
		if (!m_ClockPaused && m_Session.phase != TaskCameraGazePhase.Idle && m_Session.gazeData != null)
		{
			float num = (TimeManager.pause ? 0f : (TimeManager.globalDeltaTime * TimeManager.cameraTimeFactor));
			if (m_Session.mainTransform != null)
			{
				PoseApplier.Apply(m_Session, num);
			}
			m_Session.phaseElapsed += num;
			m_Session.TickPhase()?.Invoke();
		}
	}

	public override void OnSwitchEnter()
	{
		base.OnSwitchEnter();
		PoseApplier.OnSwitchEnter();
	}

	public TaskCameraGazeData GetActiveGazeData()
	{
		return m_Session.gazeData;
	}

	public void RefreshMainTransformFromControllingEntity()
	{
		if (m_Session.phase != TaskCameraGazePhase.Idle && m_Session.gazeData != null && TaskCameraGazeSnapshotHelper.TryGetControllingMainTransform(out var mainTransform))
		{
			m_Session.TryRefreshMainTransform(mainTransform);
		}
	}

	public bool PreserveCurrentViewToNewWorldCamera()
	{
		return TaskCameraGazeSnapshotHelper.PreserveGazeViewToNewWorld(cineMachineCamera);
	}

	public override void OnReset()
	{
		ForceEndGazeSession();
		m_PoseApplier = null;
		base.OnReset();
	}
}
