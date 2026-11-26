using Cinemachine;
using Lens.Framework.Managers;
using UnityEngine;

namespace AzurEngine.QualityOverride;

public class FarClipSink : IQualityParamSink
{
	private const float kNearPad = 1f;

	private CinemachineVirtualCamera m_liveVcam;

	public string ParamName => "far";

	public float BaseValue
	{
		get
		{
			CinemachineVirtualCamera live = GetLive();
			if (!Alive(live))
			{
				return 0f;
			}
			return live.m_Lens.FarClipPlane;
		}
	}

	public float CurrentValue
	{
		get
		{
			Camera mainCamera = CameraManager.mainCamera;
			if (!(mainCamera != null))
			{
				return BaseValue;
			}
			return mainCamera.farClipPlane;
		}
	}

	public FarClipSink()
	{
		CinemachineCore.CameraUpdatedEvent.AddListener(OnCameraUpdated);
	}

	public void Apply(float finalValue)
	{
	}

	public void Restore()
	{
	}

	public bool PollRebind()
	{
		CinemachineVirtualCamera live = GetLive();
		if (live == m_liveVcam)
		{
			return false;
		}
		m_liveVcam = live;
		return true;
	}

	public void Shutdown()
	{
		CinemachineCore.CameraUpdatedEvent.RemoveListener(OnCameraUpdated);
		m_liveVcam = null;
	}

	private void OnCameraUpdated(CinemachineBrain brain)
	{
		if (brain == null)
		{
			return;
		}
		Camera mainCamera = CameraManager.mainCamera;
		Camera outputCamera = brain.OutputCamera;
		if (!(mainCamera == null) && !(outputCamera != mainCamera) && (brain.CurrentCameraState.BlendHint & CameraState.BlendHintValue.NoLens) == 0)
		{
			float effectiveMultiplier = QualityParamOverride.GetEffectiveMultiplier(ParamName);
			if (!Mathf.Approximately(effectiveMultiplier, 1f))
			{
				outputCamera.farClipPlane = Mathf.Max(outputCamera.farClipPlane * effectiveMultiplier, outputCamera.nearClipPlane + 1f);
			}
		}
	}

	private static CinemachineVirtualCamera GetLive()
	{
		return CameraManager.GetCurrentCamera() as CinemachineVirtualCamera;
	}

	private static bool Alive(CinemachineVirtualCamera vcam)
	{
		if (vcam != null)
		{
			return !vcam.Equals(null);
		}
		return false;
	}
}
