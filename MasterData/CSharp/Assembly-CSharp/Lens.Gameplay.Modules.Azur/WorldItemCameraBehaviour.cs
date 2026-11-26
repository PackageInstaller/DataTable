using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemCameraBehaviour : WorldItemBehaviourBaseV2<WorldItemCameraPerformance>
{
	private bool m_CameraActive;

	protected override void OnPlay(WorldItemCameraPerformance perform)
	{
		if (AzurWorld.WorldCameraMgr != null)
		{
			m_PassTime = 0f;
			m_Duration = Mathf.Max(0.01f, perform.blendTime + perform.duration);
			m_CameraActive = true;
			AzurWorld.WorldCameraMgr.ChangeToCamera(transform, perform.configId, perform.blendTime);
		}
	}

	protected override void OnTick(float deltaTime)
	{
		m_PassTime += deltaTime;
		if (m_PassTime >= m_Duration)
		{
			ExitCameraInternal();
		}
	}

	protected override void OnStop(string performName)
	{
		if (m_CameraActive)
		{
			ExitCameraInternal();
		}
	}

	public override void StopAll()
	{
		ExitCameraInternal();
		m_CurrentPerformName = string.Empty;
	}

	private void ExitCameraInternal()
	{
		m_IsPlaying = false;
		if (m_CameraActive)
		{
			m_CameraActive = false;
			if (TryGetPerform(m_CurrentPerformName, out var perform))
			{
				AzurWorld.WorldCameraMgr.ExitCamera(perform.exitBlendTime);
			}
			else
			{
				AzurWorld.WorldCameraMgr.ExitCamera(0f);
			}
		}
	}

	public override void Dispose()
	{
		ExitCameraInternal();
		base.Dispose();
	}
}
