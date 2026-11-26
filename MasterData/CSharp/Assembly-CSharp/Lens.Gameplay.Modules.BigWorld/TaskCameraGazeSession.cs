using System;
using Azur.Gameplay.Task;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class TaskCameraGazeSession
{
	public TaskCameraGazeData gazeData;

	public Vector3 lookAtWorld;

	public int taskId;

	public TaskCore taskCore;

	public TaskCameraGazePhase phase;

	public float phaseElapsed;

	public Action onFinished;

	public Transform mainTransform;

	public Vector3 fixedPlayerRelativeOffset;

	public bool hasFixedPlayerRelativeOffset;

	public TaskCameraGazeProtectState protect;

	public Transform followTarget;

	public float followHeightOffset;

	public bool hasFollowTarget;

	public bool hasEnterFromPose;

	public Vector3 enterFromPosition;

	public Quaternion enterFromRotation = Quaternion.identity;

	public void Reset()
	{
		gazeData = null;
		lookAtWorld = default;
		taskId = 0;
		taskCore = null;
		phase = TaskCameraGazePhase.Idle;
		phaseElapsed = 0f;
		onFinished = null;
		mainTransform = null;
		fixedPlayerRelativeOffset = default;
		hasFixedPlayerRelativeOffset = false;
		hasEnterFromPose = false;
		enterFromPosition = default;
		enterFromRotation = Quaternion.identity;
		protect.Reset();
		ClearFollowTargetCache();
	}

	public void ClearFollowTargetCache()
	{
		followTarget = null;
		followHeightOffset = 0f;
		hasFollowTarget = false;
	}

	public bool TryRefreshMainTransform(Transform newMainTransform)
	{
		if (newMainTransform == null || newMainTransform == mainTransform)
		{
			return false;
		}
		mainTransform = newMainTransform;
		hasFixedPlayerRelativeOffset = false;
		return true;
	}

	public Action TickPhase()
	{
		switch (phase)
		{
		case TaskCameraGazePhase.Enter:
			if (phaseElapsed >= Mathf.Max(0f, gazeData.enterDuration))
			{
				phase = TaskCameraGazePhase.Sustain;
				phaseElapsed = 0f;
				hasEnterFromPose = false;
			}
			break;
		case TaskCameraGazePhase.Sustain:
			if (phaseElapsed >= Mathf.Max(0f, gazeData.sustainDuration))
			{
				return TakeFinishCallback();
			}
			break;
		}
		return null;
	}

	private Action TakeFinishCallback()
	{
		Action result = onFinished;
		onFinished = null;
		phase = TaskCameraGazePhase.Idle;
		phaseElapsed = 0f;
		return result;
	}
}
