using Cinemachine;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public sealed class KiboCatchAdsorbExtension : CinemachineExtension
{
	private KiboCatchCameraTacticsManager m_owner;

	private int m_lastAdsorbUpdateFrame = -1;

	public void Bind(KiboCatchCameraTacticsManager owner)
	{
		m_owner = owner;
		m_lastAdsorbUpdateFrame = -1;
	}

	protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
	{
		if (stage == CinemachineCore.Stage.Body && m_owner != null)
		{
			if (m_lastAdsorbUpdateFrame != Time.frameCount)
			{
				m_lastAdsorbUpdateFrame = Time.frameCount;
				m_owner.UpdateAdsorbAfterBody(state.RawPosition, deltaTime);
			}
			if (m_owner.HasAdsorbCameraTarget)
			{
				state.RawOrientation = m_owner.GetAdsorbPovOrientation(state.ReferenceUp);
			}
		}
	}
}
