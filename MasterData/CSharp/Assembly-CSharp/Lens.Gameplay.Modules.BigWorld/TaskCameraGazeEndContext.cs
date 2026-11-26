using System;
using Azur.Gameplay.Task;
using Cinemachine;
using Lens.Framework.Managers;

namespace Lens.Gameplay.Modules.BigWorld;

public class TaskCameraGazeEndContext
{
	public const int HoldFrameCount = 15;

	public bool IsEnding { get; set; }

	public bool SwitchStateListening { get; set; }

	public Action PendingComplete { get; set; }

	public Action GazeFlowComplete { get; set; }

	public bool HoldActive { get; set; }

	public int HoldFramesRemaining { get; set; }

	public bool ChainAnchorValid { get; set; }

	public TaskCameraGazeNewWorldSnapshot ChainAnchor { get; set; }

	public TaskCameraGazeData PendingGazeData { get; set; }

	public bool HasSavedBrainDefaultBlend { get; private set; }

	public CinemachineBlendDefinition.Style SavedBrainDefaultBlendStyle { get; private set; }

	public float SavedBrainDefaultBlendTime { get; private set; }

	public void CancelHold()
	{
		HoldActive = false;
		HoldFramesRemaining = 0;
	}

	public void BeginHold(Action onComplete)
	{
		HoldActive = true;
		HoldFramesRemaining = 15;
		onComplete?.Invoke();
	}

	public bool TickHold(bool pause, out bool holdExpired)
	{
		holdExpired = false;
		if (!HoldActive | pause)
		{
			return false;
		}
		HoldFramesRemaining--;
		if (HoldFramesRemaining > 0)
		{
			return true;
		}
		CancelHold();
		holdExpired = true;
		return false;
	}

	public void EnsureChainAnchor()
	{
		if (!ChainAnchorValid && TaskCameraGazeSnapshotHelper.TryCaptureNewWorldSnapshot(out var snapshot))
		{
			ChainAnchor = snapshot;
			ChainAnchorValid = true;
		}
	}

	public void ClearChainAnchor()
	{
		ChainAnchorValid = false;
		ChainAnchor = default;
	}

	public void RestoreChainAnchor()
	{
		if (ChainAnchorValid)
		{
			TaskCameraGazeSnapshotHelper.ApplyNewWorldSnapshot(ChainAnchor);
		}
	}

	public void AppendPendingComplete(Action cb)
	{
		if (cb != null)
		{
			PendingComplete = (Action)Delegate.Combine(PendingComplete, cb);
		}
	}

	public Action TakePendingComplete()
	{
		Action pendingComplete = PendingComplete;
		PendingComplete = null;
		return pendingComplete;
	}

	public void PrepareForBegin()
	{
		CancelHold();
		IsEnding = false;
		PendingComplete = null;
		GazeFlowComplete = null;
		PendingGazeData = null;
		ClearChainAnchor();
		ClearSavedBrainDefaultBlend();
	}

	public void ResetFlow()
	{
		CancelHold();
		IsEnding = false;
		PendingComplete = null;
		GazeFlowComplete = null;
		PendingGazeData = null;
		ClearChainAnchor();
		ClearSavedBrainDefaultBlend();
	}

	public void SaveBrainDefaultBlendBeforeGaze()
	{
		CinemachineBrain mainCameraBrain = CameraManager.GetMainCameraBrain();
		if (mainCameraBrain == null)
		{
			ClearSavedBrainDefaultBlend();
			return;
		}
		CinemachineBlendDefinition defaultBlend = mainCameraBrain.m_DefaultBlend;
		SavedBrainDefaultBlendStyle = defaultBlend.m_Style;
		SavedBrainDefaultBlendTime = defaultBlend.m_Time;
		HasSavedBrainDefaultBlend = true;
	}

	public void ApplySavedBrainDefaultBlend()
	{
		if (HasSavedBrainDefaultBlend)
		{
			CameraManager.SetBrainBlendStyle(SavedBrainDefaultBlendStyle);
			CameraManager.SetBrainBlendTime(SavedBrainDefaultBlendTime);
		}
	}

	public void RestoreBrainDefaultBlendAfterGaze()
	{
		ApplySavedBrainDefaultBlend();
		ClearSavedBrainDefaultBlend();
	}

	private void ClearSavedBrainDefaultBlend()
	{
		HasSavedBrainDefaultBlend = false;
		SavedBrainDefaultBlendStyle = CinemachineBlendDefinition.Style.Cut;
		SavedBrainDefaultBlendTime = 0f;
	}

	public static void ApplyExitBlend(float exitDuration, CinemachineBlendDefinition.Style exitBlendStyle)
	{
		if (exitDuration > 0f)
		{
			CameraManager.SetBrainBlendStyle(exitBlendStyle);
			CameraManager.SetBrainBlendTime(exitDuration);
		}
		else
		{
			CameraManager.SetBrainBlendStyle(CinemachineBlendDefinition.Style.Cut);
		}
	}

	public static bool ShouldWaitForExitBlend(float exitBlendTime, NewCameraTacticsBase tactics, bool gazeWasLive)
	{
		if (!(exitBlendTime > 0f) || !((CameraManager.GetTactics() == tactics) | gazeWasLive))
		{
			return false;
		}
		CinemachineBrain mainCameraBrain = CameraManager.GetMainCameraBrain();
		if (mainCameraBrain != null)
		{
			return mainCameraBrain.IsBlending;
		}
		return false;
	}
}
